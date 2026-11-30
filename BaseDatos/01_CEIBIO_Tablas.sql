USE master;
GO
IF DB_ID('CEIBIO_DB') IS NOT NULL
BEGIN
    ALTER DATABASE CEIBIO_DB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE CEIBIO_DB;
END
GO
CREATE DATABASE CEIBIO_DB;
GO
USE CEIBIO_DB;
GO

CREATE TABLE Correlativo (
    Tipo        VARCHAR(20) NOT NULL PRIMARY KEY,
    Serie       VARCHAR(10) NOT NULL,
    Ultimo      INT NOT NULL DEFAULT 0
);

CREATE TABLE Paciente (
    IdPaciente      INT IDENTITY(1,1) PRIMARY KEY,
    Dni             CHAR(8) NOT NULL UNIQUE,
    Nombres         NVARCHAR(80) NOT NULL,
    Apellidos       NVARCHAR(80) NOT NULL,
    FechaNacimiento DATE NOT NULL,
    Sexo            NVARCHAR(10) NOT NULL CHECK (Sexo IN (N'Femenino', N'Masculino')),
    Direccion       NVARCHAR(150) NULL,
    Telefono        VARCHAR(9) NULL,
    FechaRegistro   DATETIME NOT NULL DEFAULT GETDATE(),
    Habilitado      BIT NOT NULL CONSTRAINT DF_Paciente_Habilitado DEFAULT 1,
    CONSTRAINT CK_Paciente_Dni CHECK (Dni NOT LIKE '%[^0-9]%')
);

CREATE TABLE Tubo (
    IdTubo                INT IDENTITY(1,1) PRIMARY KEY,
    Nombre                NVARCHAR(60) NOT NULL UNIQUE,
    ColorTapa             NVARCHAR(30) NOT NULL,
    Aditivo               NVARCHAR(60) NULL,
    MinutosCentrifugacion INT NOT NULL DEFAULT 0 CHECK (MinutosCentrifugacion BETWEEN 0 AND 60),
    Habilitado            BIT NOT NULL DEFAULT 1
);

CREATE TABLE Examen (
    IdExamen     INT IDENTITY(1,1) PRIMARY KEY,
    Codigo       VARCHAR(10) NOT NULL UNIQUE,
    Nombre       NVARCHAR(100) NOT NULL,
    Area         NVARCHAR(40) NOT NULL,
    TipoMuestra  NVARCHAR(20) NOT NULL,
    Tarifa       DECIMAL(10,2) NOT NULL CHECK (Tarifa > 0),
    HorasAyuno   INT NOT NULL DEFAULT 0 CHECK (HorasAyuno BETWEEN 0 AND 24),
    Indicaciones NVARCHAR(200) NULL,
    Habilitado   BIT NOT NULL DEFAULT 1
);

CREATE TABLE ExamenTubo (
    IdExamen INT NOT NULL REFERENCES Examen(IdExamen),
    IdTubo   INT NOT NULL REFERENCES Tubo(IdTubo),
    PRIMARY KEY (IdExamen, IdTubo)
);

CREATE TABLE Parametro (
    IdParametro     INT IDENTITY(1,1) PRIMARY KEY,
    IdExamen        INT NOT NULL REFERENCES Examen(IdExamen),
    Nombre          NVARCHAR(100) NOT NULL,
    Unidad          NVARCHAR(20) NULL,
    MinimoHombre    DECIMAL(12,3) NULL,
    MaximoHombre    DECIMAL(12,3) NULL,
    MinimoMujer     DECIMAL(12,3) NULL,
    MaximoMujer     DECIMAL(12,3) NULL,
    ReferenciaTexto NVARCHAR(100) NULL,
    Orden           INT NOT NULL DEFAULT 1,
    Habilitado      BIT NOT NULL DEFAULT 1,
    CONSTRAINT UQ_Parametro UNIQUE (IdExamen, Nombre),
    CONSTRAINT CK_Parametro_Hombre CHECK (MinimoHombre IS NULL OR MaximoHombre IS NULL OR MinimoHombre < MaximoHombre),
    CONSTRAINT CK_Parametro_Mujer CHECK (MinimoMujer IS NULL OR MaximoMujer IS NULL OR MinimoMujer < MaximoMujer)
);

CREATE TABLE Convenio (
    IdConvenio          INT IDENTITY(1,1) PRIMARY KEY,
    Institucion         NVARCHAR(120) NOT NULL UNIQUE,
    PorcentajeDescuento DECIMAL(5,2) NOT NULL CHECK (PorcentajeDescuento > 0 AND PorcentajeDescuento <= 100),
    FechaInicio         DATE NOT NULL,
    FechaFin            DATE NOT NULL,
    Habilitado          BIT NOT NULL DEFAULT 1,
    CONSTRAINT CK_Convenio_Fechas CHECK (FechaFin >= FechaInicio)
);

CREATE TABLE MedioPago (
    IdMedioPago      INT IDENTITY(1,1) PRIMARY KEY,
    Nombre           NVARCHAR(40) NOT NULL UNIQUE,
    RequiereOperacion BIT NOT NULL DEFAULT 0,
    Habilitado       BIT NOT NULL DEFAULT 1
);

CREATE TABLE Equipo (
    IdEquipo   INT IDENTITY(1,1) PRIMARY KEY,
    Codigo     VARCHAR(10) NOT NULL UNIQUE,
    Nombre     NVARCHAR(100) NOT NULL,
    Marca      NVARCHAR(60) NULL,
    Modelo     NVARCHAR(60) NULL,
    Habilitado BIT NOT NULL DEFAULT 1
);

CREATE TABLE ExamenEquipo (
    IdExamen INT NOT NULL REFERENCES Examen(IdExamen),
    IdEquipo INT NOT NULL REFERENCES Equipo(IdEquipo),
    PRIMARY KEY (IdExamen, IdEquipo)
);

CREATE TABLE Atencion (
    IdAtencion     INT IDENTITY(1,1) PRIMARY KEY,
    NumeroAtencion AS ('AT-' + RIGHT('000000' + CAST(IdAtencion AS VARCHAR(10)), 6)) PERSISTED,
    IdPaciente     INT NOT NULL REFERENCES Paciente(IdPaciente),
    FechaRegistro  DATETIME NOT NULL DEFAULT GETDATE(),
    Modalidad      NVARCHAR(15) NOT NULL CHECK (Modalidad IN (N'En sede', N'A domicilio')),
    IdConvenio     INT NULL REFERENCES Convenio(IdConvenio),
    Subtotal       DECIMAL(10,2) NOT NULL,
    Descuento      DECIMAL(10,2) NOT NULL DEFAULT 0,
    Total          DECIMAL(10,2) NOT NULL,
    HorasAyuno     INT NULL,
    Medicamentos   NVARCHAR(200) NULL,
    Estado         NVARCHAR(30) NOT NULL,
    NumeroTurno    INT NULL,
    FechaTurno     DATE NULL,
    MotivoAnulacion NVARCHAR(200) NULL,
    CONSTRAINT CK_Atencion_Estado CHECK (Estado IN (N'Pendiente de pago', N'En espera de toma', N'Visita programada', N'Muestra tomada',
        N'En análisis', N'Pendiente de validación', N'Resultado listo', N'Entregada', N'Anulada'))
);

CREATE TABLE AtencionExamen (
    IdAtencion    INT NOT NULL REFERENCES Atencion(IdAtencion),
    IdExamen      INT NOT NULL REFERENCES Examen(IdExamen),
    Tarifa        DECIMAL(10,2) NOT NULL,
    Estado        NVARCHAR(20) NOT NULL DEFAULT N'Pendiente' CHECK (Estado IN (N'Pendiente', N'Enviado', N'Aprobado')),
    IdEquipo      INT NULL REFERENCES Equipo(IdEquipo),
    Observacion   NVARCHAR(300) NULL,
    FechaEnvio    DATETIME NULL,
    PRIMARY KEY (IdAtencion, IdExamen)
);

CREATE TABLE VisitaDomiciliaria (
    IdVisita        INT IDENTITY(1,1) PRIMARY KEY,
    IdAtencion      INT NOT NULL UNIQUE REFERENCES Atencion(IdAtencion),
    Direccion       NVARCHAR(150) NOT NULL,
    Referencia      NVARCHAR(150) NULL,
    Telefono        VARCHAR(9) NOT NULL,
    FechaProgramada DATE NOT NULL,
    Estado          NVARCHAR(20) NOT NULL DEFAULT N'Programada' CHECK (Estado IN (N'Programada', N'Por reprogramar', N'Realizada')),
    Motivo          NVARCHAR(200) NULL
);

CREATE TABLE Pago (
    IdPago          INT IDENTITY(1,1) PRIMARY KEY,
    IdAtencion      INT NOT NULL UNIQUE REFERENCES Atencion(IdAtencion),
    IdMedioPago     INT NOT NULL REFERENCES MedioPago(IdMedioPago),
    Importe         DECIMAL(10,2) NOT NULL,
    MontoRecibido   DECIMAL(10,2) NULL,
    Vuelto          DECIMAL(10,2) NULL,
    NumeroOperacion VARCHAR(30) NULL,
    Fecha           DATETIME NOT NULL DEFAULT GETDATE()
);

CREATE TABLE Comprobante (
    IdComprobante   INT IDENTITY(1,1) PRIMARY KEY,
    Numero          VARCHAR(15) NOT NULL UNIQUE,
    IdAtencion      INT NOT NULL REFERENCES Atencion(IdAtencion),
    IdPago          INT NOT NULL REFERENCES Pago(IdPago),
    Fecha           DATETIME NOT NULL DEFAULT GETDATE(),
    Subtotal        DECIMAL(10,2) NOT NULL,
    Descuento       DECIMAL(10,2) NOT NULL,
    Total           DECIMAL(10,2) NOT NULL,
    Estado          NVARCHAR(10) NOT NULL DEFAULT N'Emitido' CHECK (Estado IN (N'Emitido', N'Anulado')),
    MotivoAnulacion NVARCHAR(200) NULL
);

CREATE TABLE Muestra (
    IdMuestra             INT IDENTITY(1,1) PRIMARY KEY,
    Codigo                VARCHAR(12) NOT NULL UNIQUE,
    IdAtencion            INT NOT NULL REFERENCES Atencion(IdAtencion),
    FechaGeneracion       DATETIME NOT NULL DEFAULT GETDATE(),
    HoraExtraccion        DATETIME NULL,
    FechaRecepcion        DATETIME NULL,
    EstadoConservacion    NVARCHAR(20) NULL,
    MinutosCentrifugacion INT NULL,
    Estado                NVARCHAR(15) NOT NULL DEFAULT N'Generada' CHECK (Estado IN (N'Generada', N'Tomada', N'Recibida', N'Rechazada'))
);

CREATE TABLE RechazoMuestra (
    IdRechazo   INT IDENTITY(1,1) PRIMARY KEY,
    IdMuestra   INT NOT NULL REFERENCES Muestra(IdMuestra),
    Etapa       NVARCHAR(15) NOT NULL CHECK (Etapa IN (N'Toma', N'Laboratorio')),
    Motivo      NVARCHAR(60) NOT NULL,
    Observacion NVARCHAR(200) NULL,
    Fecha       DATETIME NOT NULL DEFAULT GETDATE()
);

CREATE TABLE Resultado (
    IdResultado   INT IDENTITY(1,1) PRIMARY KEY,
    IdAtencion    INT NOT NULL REFERENCES Atencion(IdAtencion),
    IdParametro   INT NOT NULL REFERENCES Parametro(IdParametro),
    Valor         NVARCHAR(100) NULL,
    FueraDeRango  BIT NOT NULL DEFAULT 0,
    Estado        NVARCHAR(15) NOT NULL DEFAULT N'Registrado' CHECK (Estado IN (N'Registrado', N'Enviado', N'Repetir', N'Aprobado')),
    MotivoRepeticion NVARCHAR(200) NULL,
    FechaRegistro DATETIME NOT NULL DEFAULT GETDATE(),
    FechaAprobacion DATETIME NULL,
    CONSTRAINT UQ_Resultado UNIQUE (IdAtencion, IdParametro)
);

CREATE TABLE Reporte (
    IdReporte       INT IDENTITY(1,1) PRIMARY KEY,
    IdAtencion      INT NOT NULL UNIQUE REFERENCES Atencion(IdAtencion),
    Contenido       NVARCHAR(MAX) NOT NULL,
    FechaGeneracion DATETIME NOT NULL DEFAULT GETDATE(),
    Estado          NVARCHAR(20) NOT NULL DEFAULT N'Listo para entrega' CHECK (Estado IN (N'Listo para entrega', N'Entregado'))
);

CREATE TABLE Entrega (
    IdEntrega    INT IDENTITY(1,1) PRIMARY KEY,
    IdReporte    INT NOT NULL UNIQUE REFERENCES Reporte(IdReporte),
    NombreRecibe NVARCHAR(150) NOT NULL,
    DniRecibe    CHAR(8) NOT NULL,
    Relacion     NVARCHAR(20) NOT NULL CHECK (Relacion IN (N'Paciente', N'Familiar', N'Representante')),
    Fecha        DATETIME NOT NULL DEFAULT GETDATE()
);
GO

CREATE INDEX IX_Atencion_Estado ON Atencion(Estado);
CREATE INDEX IX_Atencion_Fecha ON Atencion(FechaRegistro);
CREATE INDEX IX_Muestra_Atencion ON Muestra(IdAtencion);
CREATE INDEX IX_Resultado_Atencion ON Resultado(IdAtencion);
GO

INSERT INTO Correlativo (Tipo, Serie, Ultimo) VALUES ('COMPROBANTE', 'B001', 0), ('MUESTRA', 'M', 0);

INSERT INTO MedioPago (Nombre, RequiereOperacion) VALUES
 (N'Efectivo', 0), (N'Tarjeta', 0), (N'Yape', 1), (N'Transferencia', 1);

INSERT INTO Convenio (Institucion, PorcentajeDescuento, FechaInicio, FechaFin) VALUES
 (N'Colegio de Ingenieros del Perú', 10, '2026-01-01', '2026-12-31'),
 (N'Asociación de Docentes UPN', 15, '2026-01-01', '2027-06-30');

INSERT INTO Equipo (Codigo, Nombre, Marca, Modelo) VALUES
 ('EQ01', N'Analizador hematológico', N'Sysmex', N'XN-550'),
 ('EQ02', N'Analizador bioquímico', N'Mindray', N'BS-240'),
 ('EQ03', N'Analizador de inmunoensayo', N'Mindray', N'CL-900i'),
 ('EQ04', N'Coagulómetro', N'Stago', N'STart Max'),
 ('EQ05', N'Microscopio binocular', N'Olympus', N'CX23'),
 ('EQ06', N'Técnica manual', NULL, NULL);
GO
