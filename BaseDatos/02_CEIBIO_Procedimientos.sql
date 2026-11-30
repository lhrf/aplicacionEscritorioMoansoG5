USE CEIBIO_DB;
GO

IF COL_LENGTH(N'dbo.Paciente', N'Habilitado') IS NULL
    ALTER TABLE Paciente ADD Habilitado BIT NOT NULL CONSTRAINT DF_Paciente_Habilitado DEFAULT 1;
GO

IF OBJECT_ID(N'dbo.ExamenEquipo', N'U') IS NULL
    CREATE TABLE ExamenEquipo (
        IdExamen INT NOT NULL REFERENCES Examen(IdExamen),
        IdEquipo INT NOT NULL REFERENCES Equipo(IdEquipo),
        PRIMARY KEY (IdExamen, IdEquipo)
    );
GO

CREATE OR ALTER VIEW vw_Atencion AS
SELECT a.IdAtencion, a.NumeroAtencion, a.IdPaciente, p.Dni, p.Apellidos + N', ' + p.Nombres AS NombrePaciente, p.Sexo, p.FechaNacimiento,
       a.FechaRegistro, a.Modalidad, a.IdConvenio, c.Institucion AS Convenio, a.Subtotal, a.Descuento, a.Total,
       a.HorasAyuno, a.Medicamentos, a.Estado, a.NumeroTurno, a.FechaTurno, a.MotivoAnulacion,
       ISNULL((SELECT STRING_AGG(e.Nombre, N', ') FROM AtencionExamen ae INNER JOIN Examen e ON e.IdExamen = ae.IdExamen
               WHERE ae.IdAtencion = a.IdAtencion), N'') AS Examenes
FROM Atencion a
INNER JOIN Paciente p ON p.IdPaciente = a.IdPaciente
LEFT JOIN Convenio c ON c.IdConvenio = a.IdConvenio;
GO

CREATE OR ALTER VIEW vw_Examen AS
SELECT e.IdExamen, e.Codigo, e.Nombre, e.Area, e.TipoMuestra, e.Tarifa, e.HorasAyuno, e.Indicaciones, e.Habilitado,
       ISNULL((SELECT STRING_AGG(t.Nombre, N', ') FROM ExamenTubo et INNER JOIN Tubo t ON t.IdTubo = et.IdTubo
               WHERE et.IdExamen = e.IdExamen), N'') AS Tubos,
       ISNULL((SELECT STRING_AGG(q.Nombre, N', ') FROM ExamenEquipo ee INNER JOIN Equipo q ON q.IdEquipo = ee.IdEquipo
               WHERE ee.IdExamen = e.IdExamen), N'') AS Equipos,
       (SELECT COUNT(*) FROM Parametro pa WHERE pa.IdExamen = e.IdExamen AND pa.Habilitado = 1) AS Parametros
FROM Examen e;
GO

CREATE OR ALTER VIEW vw_Visita AS
SELECT v.IdVisita, v.IdAtencion, a.NumeroAtencion, a.NombrePaciente, a.Dni, v.Direccion, v.Referencia, v.Telefono,
       v.FechaProgramada, v.Estado, v.Motivo, a.Estado AS EstadoAtencion, a.Examenes
FROM VisitaDomiciliaria v
INNER JOIN vw_Atencion a ON a.IdAtencion = v.IdAtencion;
GO

CREATE OR ALTER VIEW vw_Comprobante AS
SELECT c.IdComprobante, c.Numero, c.IdAtencion, a.NumeroAtencion, a.NombrePaciente, a.Dni, a.Modalidad, c.Fecha,
       c.Subtotal, c.Descuento, c.Total, c.Estado, c.MotivoAnulacion, m.Nombre AS MedioPago, pg.MontoRecibido, pg.Vuelto,
       pg.NumeroOperacion, a.NumeroTurno, a.Convenio, a.Estado AS EstadoAtencion
FROM Comprobante c
INNER JOIN vw_Atencion a ON a.IdAtencion = c.IdAtencion
INNER JOIN Pago pg ON pg.IdPago = c.IdPago
INNER JOIN MedioPago m ON m.IdMedioPago = pg.IdMedioPago;
GO

CREATE OR ALTER VIEW vw_Muestra AS
SELECT m.IdMuestra, m.Codigo, m.IdAtencion, a.NumeroAtencion, a.NombrePaciente, a.Dni, a.Modalidad, m.FechaGeneracion,
       m.HoraExtraccion, m.FechaRecepcion, m.EstadoConservacion, m.MinutosCentrifugacion, m.Estado, a.Examenes,
       (SELECT COUNT(*) FROM AtencionExamen ae WHERE ae.IdAtencion = m.IdAtencion) AS ExamenesTotal,
       (SELECT COUNT(*) FROM AtencionExamen ae WHERE ae.IdAtencion = m.IdAtencion AND ae.Estado <> N'Pendiente') AS ExamenesEnviados
FROM Muestra m
INNER JOIN vw_Atencion a ON a.IdAtencion = m.IdAtencion;
GO

CREATE OR ALTER VIEW vw_Resultado AS
SELECT ISNULL(r.IdResultado, 0) AS IdResultado, ae.IdAtencion, pa.IdParametro, e.IdExamen, e.Nombre AS NombreExamen, e.Area,
       pa.Nombre AS Parametro, pa.Unidad, pa.MinimoHombre, pa.MaximoHombre, pa.MinimoMujer, pa.MaximoMujer, pa.ReferenciaTexto,
       pa.Orden, r.Valor, ISNULL(r.FueraDeRango, 0) AS FueraDeRango, ISNULL(r.Estado, N'') AS Estado, r.MotivoRepeticion, p.Sexo
FROM AtencionExamen ae
INNER JOIN Atencion a ON a.IdAtencion = ae.IdAtencion
INNER JOIN Paciente p ON p.IdPaciente = a.IdPaciente
INNER JOIN Examen e ON e.IdExamen = ae.IdExamen
INNER JOIN Parametro pa ON pa.IdExamen = e.IdExamen
LEFT JOIN Resultado r ON r.IdAtencion = ae.IdAtencion AND r.IdParametro = pa.IdParametro
WHERE pa.Habilitado = 1 OR r.IdResultado IS NOT NULL;
GO

CREATE OR ALTER VIEW vw_Reporte AS
SELECT r.IdReporte, r.IdAtencion, a.NumeroAtencion, a.NombrePaciente, a.Dni, r.Contenido, r.FechaGeneracion, r.Estado,
       (SELECT TOP 1 c.Numero FROM Comprobante c WHERE c.IdAtencion = r.IdAtencion AND c.Estado = N'Emitido' ORDER BY c.IdComprobante DESC) AS NumeroComprobante,
       a.Examenes, en.Fecha AS FechaEntrega, en.NombreRecibe, en.Relacion
FROM Reporte r
INNER JOIN vw_Atencion a ON a.IdAtencion = r.IdAtencion
LEFT JOIN Entrega en ON en.IdReporte = r.IdReporte;
GO

CREATE OR ALTER PROCEDURE usp_Tubo_Listar @Filtro NVARCHAR(100) = NULL AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdTubo, Nombre, ColorTapa, Aditivo, MinutosCentrifugacion, Habilitado FROM Tubo
    WHERE ISNULL(@Filtro, N'') = N'' OR Nombre LIKE N'%' + @Filtro + N'%' OR ColorTapa LIKE N'%' + @Filtro + N'%'
    ORDER BY Nombre;
END
GO

CREATE OR ALTER PROCEDURE usp_Tubo_ListarHabilitados AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdTubo, Nombre, ColorTapa, Aditivo, MinutosCentrifugacion, Habilitado FROM Tubo WHERE Habilitado = 1 ORDER BY Nombre;
END
GO

CREATE OR ALTER PROCEDURE usp_Tubo_ObtenerPorId @IdTubo INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdTubo, Nombre, ColorTapa, Aditivo, MinutosCentrifugacion, Habilitado FROM Tubo WHERE IdTubo = @IdTubo;
END
GO

CREATE OR ALTER PROCEDURE usp_Tubo_ExisteNombre @Nombre NVARCHAR(60), @IdExcluir INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) FROM Tubo WHERE Nombre = @Nombre AND IdTubo <> @IdExcluir;
END
GO

CREATE OR ALTER PROCEDURE usp_Tubo_Insertar @Nombre NVARCHAR(60), @ColorTapa NVARCHAR(30), @Aditivo NVARCHAR(60), @MinutosCentrifugacion INT AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM Tubo WHERE Nombre = @Nombre)
            THROW 50200, N'Ya existe un tubo con ese nombre.', 1;
        INSERT INTO Tubo (Nombre, ColorTapa, Aditivo, MinutosCentrifugacion) VALUES (@Nombre, @ColorTapa, @Aditivo, @MinutosCentrifugacion);
        SELECT CAST(SCOPE_IDENTITY() AS INT);
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_Tubo_Actualizar @IdTubo INT, @Nombre NVARCHAR(60), @ColorTapa NVARCHAR(30), @Aditivo NVARCHAR(60), @MinutosCentrifugacion INT AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM Tubo WHERE Nombre = @Nombre AND IdTubo <> @IdTubo)
            THROW 50200, N'Ya existe un tubo con ese nombre.', 1;
        UPDATE Tubo SET Nombre = @Nombre, ColorTapa = @ColorTapa, Aditivo = @Aditivo, MinutosCentrifugacion = @MinutosCentrifugacion WHERE IdTubo = @IdTubo;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_Tubo_CambiarEstado @IdTubo INT, @Habilitado BIT AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF @Habilitado = 0 AND EXISTS (SELECT 1 FROM ExamenTubo et INNER JOIN Examen e ON e.IdExamen = et.IdExamen
                                       WHERE et.IdTubo = @IdTubo AND e.Habilitado = 1)
        BEGIN
            DECLARE @Lista NVARCHAR(400) = (SELECT STRING_AGG(CAST(x.Codigo AS NVARCHAR(10)), N', ') FROM (SELECT TOP 5 e.Codigo FROM ExamenTubo et
                INNER JOIN Examen e ON e.IdExamen = et.IdExamen WHERE et.IdTubo = @IdTubo AND e.Habilitado = 1 ORDER BY e.Codigo) x);
            DECLARE @Msg NVARCHAR(500) = N'No se puede inhabilitar: lo usan exámenes habilitados (' + @Lista + N'). Quite el tubo de esos exámenes o inhabilítelos primero.';
            THROW 50201, @Msg, 1;
        END
        UPDATE Tubo SET Habilitado = @Habilitado WHERE IdTubo = @IdTubo;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_Examen_Listar @Filtro NVARCHAR(100) = NULL AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdExamen, Codigo, Nombre, Area, TipoMuestra, Tarifa, HorasAyuno, Indicaciones, Habilitado, Tubos, Equipos, Parametros FROM vw_Examen
    WHERE ISNULL(@Filtro, N'') = N'' OR Codigo LIKE N'%' + @Filtro + N'%' OR Nombre LIKE N'%' + @Filtro + N'%' OR Area LIKE N'%' + @Filtro + N'%'
    ORDER BY Area, Nombre;
END
GO

CREATE OR ALTER PROCEDURE usp_Examen_ListarHabilitados AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdExamen, Codigo, Nombre, Area, TipoMuestra, Tarifa, HorasAyuno, Indicaciones, Habilitado, Tubos, Equipos, Parametros FROM vw_Examen
    WHERE Habilitado = 1 ORDER BY Nombre;
END
GO

CREATE OR ALTER PROCEDURE usp_Examen_Buscar @Texto NVARCHAR(100) AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdExamen, Codigo, Nombre, Area, TipoMuestra, Tarifa, HorasAyuno, Indicaciones, Habilitado, Tubos, Equipos, Parametros FROM vw_Examen
    WHERE Habilitado = 1 AND (Codigo = @Texto OR Nombre LIKE N'%' + @Texto + N'%')
    ORDER BY CASE WHEN Codigo = @Texto OR Nombre = @Texto THEN 0 ELSE 1 END, Nombre;
END
GO

CREATE OR ALTER PROCEDURE usp_Examen_ObtenerPorId @IdExamen INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdExamen, Codigo, Nombre, Area, TipoMuestra, Tarifa, HorasAyuno, Indicaciones, Habilitado, Tubos, Equipos, Parametros FROM vw_Examen WHERE IdExamen = @IdExamen;
END
GO

CREATE OR ALTER PROCEDURE usp_Examen_ListarTubos @IdExamen INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdTubo FROM ExamenTubo WHERE IdExamen = @IdExamen;
END
GO

CREATE OR ALTER PROCEDURE usp_Examen_ListarEquipos @IdExamen INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdEquipo FROM ExamenEquipo WHERE IdExamen = @IdExamen;
END
GO

CREATE OR ALTER PROCEDURE usp_Examen_ExisteCodigo @Codigo VARCHAR(10), @IdExcluir INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) FROM Examen WHERE Codigo = @Codigo AND IdExamen <> @IdExcluir;
END
GO

CREATE OR ALTER PROCEDURE usp_Examen_ExisteNombre @Nombre NVARCHAR(100), @IdExcluir INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) FROM Examen WHERE Nombre = @Nombre AND IdExamen <> @IdExcluir;
END
GO

CREATE OR ALTER PROCEDURE usp_Examen_Insertar @Codigo VARCHAR(10), @Nombre NVARCHAR(100), @Area NVARCHAR(40), @TipoMuestra NVARCHAR(20),
    @Tarifa DECIMAL(10,2), @HorasAyuno INT, @Indicaciones NVARCHAR(200), @IdTubos VARCHAR(MAX), @IdEquipos VARCHAR(MAX) AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRAN;
        IF EXISTS (SELECT 1 FROM Examen WHERE Codigo = @Codigo)
            THROW 50210, N'Ya existe un examen con ese código.', 1;
        IF EXISTS (SELECT 1 FROM Examen WHERE Nombre = @Nombre)
            THROW 50211, N'Ya existe un examen con ese nombre.', 1;
        IF NOT EXISTS (SELECT 1 FROM STRING_SPLIT(@IdTubos, ',') WHERE LTRIM(value) <> '')
            THROW 50212, N'Marque al menos un tubo o recipiente para el examen.', 1;
        IF NOT EXISTS (SELECT 1 FROM STRING_SPLIT(@IdEquipos, ',') WHERE LTRIM(value) <> '')
            THROW 50213, N'Marque al menos un equipo con el que se procesa el examen.', 1;
        IF EXISTS (SELECT 1 FROM STRING_SPLIT(@IdEquipos, ',') s LEFT JOIN Equipo q ON q.IdEquipo = TRY_CAST(s.value AS INT)
                   WHERE LTRIM(s.value) <> '' AND q.IdEquipo IS NULL)
            THROW 50214, N'Uno de los equipos marcados no existe.', 1;
        INSERT INTO Examen (Codigo, Nombre, Area, TipoMuestra, Tarifa, HorasAyuno, Indicaciones)
        VALUES (@Codigo, @Nombre, @Area, @TipoMuestra, @Tarifa, @HorasAyuno, @Indicaciones);
        DECLARE @Id INT = SCOPE_IDENTITY();
        INSERT INTO ExamenTubo (IdExamen, IdTubo)
        SELECT DISTINCT @Id, CAST(value AS INT) FROM STRING_SPLIT(@IdTubos, ',') WHERE LTRIM(value) <> '';
        INSERT INTO ExamenEquipo (IdExamen, IdEquipo)
        SELECT DISTINCT @Id, CAST(value AS INT) FROM STRING_SPLIT(@IdEquipos, ',') WHERE LTRIM(value) <> '';
        COMMIT;
        SELECT @Id;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_Examen_Actualizar @IdExamen INT, @Codigo VARCHAR(10), @Nombre NVARCHAR(100), @Area NVARCHAR(40), @TipoMuestra NVARCHAR(20),
    @Tarifa DECIMAL(10,2), @HorasAyuno INT, @Indicaciones NVARCHAR(200), @IdTubos VARCHAR(MAX), @IdEquipos VARCHAR(MAX) AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRAN;
        IF EXISTS (SELECT 1 FROM Examen WHERE Codigo = @Codigo AND IdExamen <> @IdExamen)
            THROW 50210, N'Ya existe un examen con ese código.', 1;
        IF EXISTS (SELECT 1 FROM Examen WHERE Nombre = @Nombre AND IdExamen <> @IdExamen)
            THROW 50211, N'Ya existe un examen con ese nombre.', 1;
        IF NOT EXISTS (SELECT 1 FROM STRING_SPLIT(@IdTubos, ',') WHERE LTRIM(value) <> '')
            THROW 50212, N'Marque al menos un tubo o recipiente para el examen.', 1;
        IF NOT EXISTS (SELECT 1 FROM STRING_SPLIT(@IdEquipos, ',') WHERE LTRIM(value) <> '')
            THROW 50213, N'Marque al menos un equipo con el que se procesa el examen.', 1;
        IF EXISTS (SELECT 1 FROM STRING_SPLIT(@IdEquipos, ',') s LEFT JOIN Equipo q ON q.IdEquipo = TRY_CAST(s.value AS INT)
                   WHERE LTRIM(s.value) <> '' AND q.IdEquipo IS NULL)
            THROW 50214, N'Uno de los equipos marcados no existe.', 1;
        UPDATE Examen SET Codigo = @Codigo, Nombre = @Nombre, Area = @Area, TipoMuestra = @TipoMuestra, Tarifa = @Tarifa,
               HorasAyuno = @HorasAyuno, Indicaciones = @Indicaciones
        WHERE IdExamen = @IdExamen;
        DELETE FROM ExamenTubo WHERE IdExamen = @IdExamen;
        INSERT INTO ExamenTubo (IdExamen, IdTubo)
        SELECT DISTINCT @IdExamen, CAST(value AS INT) FROM STRING_SPLIT(@IdTubos, ',') WHERE LTRIM(value) <> '';
        DELETE FROM ExamenEquipo WHERE IdExamen = @IdExamen;
        INSERT INTO ExamenEquipo (IdExamen, IdEquipo)
        SELECT DISTINCT @IdExamen, CAST(value AS INT) FROM STRING_SPLIT(@IdEquipos, ',') WHERE LTRIM(value) <> '';
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_Examen_CambiarEstado @IdExamen INT, @Habilitado BIT AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Examen SET Habilitado = @Habilitado WHERE IdExamen = @IdExamen;
END
GO

CREATE OR ALTER PROCEDURE usp_Parametro_Listar @Filtro NVARCHAR(100) = NULL AS
BEGIN
    SET NOCOUNT ON;
    SELECT pa.IdParametro, pa.IdExamen, e.Nombre AS NombreExamen, pa.Nombre, pa.Unidad, pa.MinimoHombre, pa.MaximoHombre,
           pa.MinimoMujer, pa.MaximoMujer, pa.ReferenciaTexto, pa.Orden, pa.Habilitado
    FROM Parametro pa INNER JOIN Examen e ON e.IdExamen = pa.IdExamen
    WHERE ISNULL(@Filtro, N'') = N'' OR pa.Nombre LIKE N'%' + @Filtro + N'%' OR e.Nombre LIKE N'%' + @Filtro + N'%' OR e.Codigo = @Filtro
    ORDER BY e.Nombre, pa.Orden, pa.Nombre;
END
GO

CREATE OR ALTER PROCEDURE usp_Parametro_ListarPorExamen @IdExamen INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT pa.IdParametro, pa.IdExamen, e.Nombre AS NombreExamen, pa.Nombre, pa.Unidad, pa.MinimoHombre, pa.MaximoHombre,
           pa.MinimoMujer, pa.MaximoMujer, pa.ReferenciaTexto, pa.Orden, pa.Habilitado
    FROM Parametro pa INNER JOIN Examen e ON e.IdExamen = pa.IdExamen
    WHERE pa.IdExamen = @IdExamen
    ORDER BY pa.Orden, pa.Nombre;
END
GO

CREATE OR ALTER PROCEDURE usp_Parametro_ObtenerPorId @IdParametro INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT pa.IdParametro, pa.IdExamen, e.Nombre AS NombreExamen, pa.Nombre, pa.Unidad, pa.MinimoHombre, pa.MaximoHombre,
           pa.MinimoMujer, pa.MaximoMujer, pa.ReferenciaTexto, pa.Orden, pa.Habilitado
    FROM Parametro pa INNER JOIN Examen e ON e.IdExamen = pa.IdExamen
    WHERE pa.IdParametro = @IdParametro;
END
GO

CREATE OR ALTER PROCEDURE usp_Parametro_ExisteNombre @IdExamen INT, @Nombre NVARCHAR(100), @IdExcluir INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) FROM Parametro WHERE IdExamen = @IdExamen AND Nombre = @Nombre AND IdParametro <> @IdExcluir;
END
GO

CREATE OR ALTER PROCEDURE usp_Parametro_Insertar @IdExamen INT, @Nombre NVARCHAR(100), @Unidad NVARCHAR(20), @MinimoHombre DECIMAL(12,3),
    @MaximoHombre DECIMAL(12,3), @MinimoMujer DECIMAL(12,3), @MaximoMujer DECIMAL(12,3), @ReferenciaTexto NVARCHAR(100), @Orden INT AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM Parametro WHERE IdExamen = @IdExamen AND Nombre = @Nombre)
            THROW 50220, N'El examen ya tiene un parámetro con ese nombre.', 1;
        INSERT INTO Parametro (IdExamen, Nombre, Unidad, MinimoHombre, MaximoHombre, MinimoMujer, MaximoMujer, ReferenciaTexto, Orden)
        VALUES (@IdExamen, @Nombre, @Unidad, @MinimoHombre, @MaximoHombre, @MinimoMujer, @MaximoMujer, @ReferenciaTexto, @Orden);
        SELECT CAST(SCOPE_IDENTITY() AS INT);
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_Parametro_Actualizar @IdParametro INT, @IdExamen INT, @Nombre NVARCHAR(100), @Unidad NVARCHAR(20), @MinimoHombre DECIMAL(12,3),
    @MaximoHombre DECIMAL(12,3), @MinimoMujer DECIMAL(12,3), @MaximoMujer DECIMAL(12,3), @ReferenciaTexto NVARCHAR(100), @Orden INT AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM Parametro WHERE IdExamen = @IdExamen AND Nombre = @Nombre AND IdParametro <> @IdParametro)
            THROW 50220, N'El examen ya tiene un parámetro con ese nombre.', 1;
        IF EXISTS (SELECT 1 FROM Parametro WHERE IdParametro = @IdParametro AND IdExamen <> @IdExamen)
           AND EXISTS (SELECT 1 FROM Resultado WHERE IdParametro = @IdParametro)
            THROW 50221, N'No se puede pasar el parámetro a otro examen porque ya tiene resultados registrados.', 1;
        UPDATE Parametro SET IdExamen = @IdExamen, Nombre = @Nombre, Unidad = @Unidad, MinimoHombre = @MinimoHombre, MaximoHombre = @MaximoHombre,
               MinimoMujer = @MinimoMujer, MaximoMujer = @MaximoMujer, ReferenciaTexto = @ReferenciaTexto, Orden = @Orden
        WHERE IdParametro = @IdParametro;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_Parametro_CambiarEstado @IdParametro INT, @Habilitado BIT AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF @Habilitado = 0 AND EXISTS (SELECT 1 FROM Parametro p INNER JOIN Examen e ON e.IdExamen = p.IdExamen
                                       WHERE p.IdParametro = @IdParametro AND e.Habilitado = 1)
           AND NOT EXISTS (SELECT 1 FROM Parametro p INNER JOIN Parametro o ON o.IdExamen = p.IdExamen
                           WHERE p.IdParametro = @IdParametro AND o.IdParametro <> p.IdParametro AND o.Habilitado = 1)
            THROW 50222, N'No se puede inhabilitar el único parámetro habilitado de un examen habilitado: el examen quedaría sin resultados que registrar.', 1;
        UPDATE Parametro SET Habilitado = @Habilitado WHERE IdParametro = @IdParametro;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_Convenio_Listar @Filtro NVARCHAR(100) = NULL AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdConvenio, Institucion, PorcentajeDescuento, FechaInicio, FechaFin, Habilitado FROM Convenio
    WHERE ISNULL(@Filtro, N'') = N'' OR Institucion LIKE N'%' + @Filtro + N'%'
    ORDER BY Institucion;
END
GO

CREATE OR ALTER PROCEDURE usp_Convenio_ListarVigentes @Fecha DATE AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdConvenio, Institucion, PorcentajeDescuento, FechaInicio, FechaFin, Habilitado FROM Convenio
    WHERE Habilitado = 1 AND @Fecha BETWEEN FechaInicio AND FechaFin
    ORDER BY Institucion;
END
GO

CREATE OR ALTER PROCEDURE usp_Convenio_ObtenerPorId @IdConvenio INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdConvenio, Institucion, PorcentajeDescuento, FechaInicio, FechaFin, Habilitado FROM Convenio WHERE IdConvenio = @IdConvenio;
END
GO

CREATE OR ALTER PROCEDURE usp_Convenio_ExisteInstitucion @Institucion NVARCHAR(120), @IdExcluir INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) FROM Convenio WHERE Institucion = @Institucion AND IdConvenio <> @IdExcluir;
END
GO

CREATE OR ALTER PROCEDURE usp_Convenio_Insertar @Institucion NVARCHAR(120), @PorcentajeDescuento DECIMAL(5,2), @FechaInicio DATE, @FechaFin DATE AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM Convenio WHERE Institucion = @Institucion)
            THROW 50230, N'Ya existe un convenio con esa institución.', 1;
        INSERT INTO Convenio (Institucion, PorcentajeDescuento, FechaInicio, FechaFin) VALUES (@Institucion, @PorcentajeDescuento, @FechaInicio, @FechaFin);
        SELECT CAST(SCOPE_IDENTITY() AS INT);
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_Convenio_Actualizar @IdConvenio INT, @Institucion NVARCHAR(120), @PorcentajeDescuento DECIMAL(5,2), @FechaInicio DATE, @FechaFin DATE AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM Convenio WHERE Institucion = @Institucion AND IdConvenio <> @IdConvenio)
            THROW 50230, N'Ya existe un convenio con esa institución.', 1;
        UPDATE Convenio SET Institucion = @Institucion, PorcentajeDescuento = @PorcentajeDescuento, FechaInicio = @FechaInicio, FechaFin = @FechaFin
        WHERE IdConvenio = @IdConvenio;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_Convenio_CambiarEstado @IdConvenio INT, @Habilitado BIT AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Convenio SET Habilitado = @Habilitado WHERE IdConvenio = @IdConvenio;
END
GO

CREATE OR ALTER PROCEDURE usp_MedioPago_Listar @Filtro NVARCHAR(100) = NULL AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdMedioPago, Nombre, RequiereOperacion, Habilitado FROM MedioPago
    WHERE ISNULL(@Filtro, N'') = N'' OR Nombre LIKE N'%' + @Filtro + N'%'
    ORDER BY IdMedioPago;
END
GO

CREATE OR ALTER PROCEDURE usp_MedioPago_ListarHabilitados AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdMedioPago, Nombre, RequiereOperacion, Habilitado FROM MedioPago WHERE Habilitado = 1 ORDER BY IdMedioPago;
END
GO

CREATE OR ALTER PROCEDURE usp_MedioPago_ObtenerPorId @IdMedioPago INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdMedioPago, Nombre, RequiereOperacion, Habilitado FROM MedioPago WHERE IdMedioPago = @IdMedioPago;
END
GO

CREATE OR ALTER PROCEDURE usp_MedioPago_ExisteNombre @Nombre NVARCHAR(40), @IdExcluir INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) FROM MedioPago WHERE Nombre = @Nombre AND IdMedioPago <> @IdExcluir;
END
GO

CREATE OR ALTER PROCEDURE usp_MedioPago_Insertar @Nombre NVARCHAR(40), @RequiereOperacion BIT AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM MedioPago WHERE Nombre = @Nombre)
            THROW 50240, N'Ya existe un medio de pago con ese nombre.', 1;
        INSERT INTO MedioPago (Nombre, RequiereOperacion) VALUES (@Nombre, @RequiereOperacion);
        SELECT CAST(SCOPE_IDENTITY() AS INT);
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_MedioPago_Actualizar @IdMedioPago INT, @Nombre NVARCHAR(40), @RequiereOperacion BIT AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM MedioPago WHERE Nombre = @Nombre AND IdMedioPago <> @IdMedioPago)
            THROW 50240, N'Ya existe un medio de pago con ese nombre.', 1;
        IF EXISTS (SELECT 1 FROM MedioPago WHERE IdMedioPago = @IdMedioPago AND Nombre = N'Efectivo') AND @Nombre <> N'Efectivo'
            THROW 50241, N'El medio Efectivo no se puede renombrar: Caja lo usa para calcular el vuelto.', 1;
        UPDATE MedioPago SET Nombre = @Nombre, RequiereOperacion = @RequiereOperacion WHERE IdMedioPago = @IdMedioPago;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_MedioPago_CambiarEstado @IdMedioPago INT, @Habilitado BIT AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF @Habilitado = 0 AND NOT EXISTS (SELECT 1 FROM MedioPago WHERE IdMedioPago <> @IdMedioPago AND Habilitado = 1)
            THROW 50242, N'No se puede inhabilitar el único medio de pago habilitado: Caja no podría cobrar.', 1;
        UPDATE MedioPago SET Habilitado = @Habilitado WHERE IdMedioPago = @IdMedioPago;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_Equipo_Listar @Filtro NVARCHAR(100) = NULL AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdEquipo, Codigo, Nombre, Marca, Modelo, Habilitado FROM Equipo
    WHERE ISNULL(@Filtro, N'') = N'' OR Codigo LIKE N'%' + @Filtro + N'%' OR Nombre LIKE N'%' + @Filtro + N'%'
    ORDER BY Codigo;
END
GO

CREATE OR ALTER PROCEDURE usp_Equipo_ListarHabilitados AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdEquipo, Codigo, Nombre, Marca, Modelo, Habilitado FROM Equipo WHERE Habilitado = 1 ORDER BY Nombre;
END
GO

CREATE OR ALTER PROCEDURE usp_Equipo_ListarPorExamen @IdExamen INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT q.IdEquipo, q.Codigo, q.Nombre, q.Marca, q.Modelo, q.Habilitado
    FROM ExamenEquipo ee INNER JOIN Equipo q ON q.IdEquipo = ee.IdEquipo
    WHERE ee.IdExamen = @IdExamen AND q.Habilitado = 1
    ORDER BY q.Nombre;
END
GO

CREATE OR ALTER PROCEDURE usp_Equipo_ObtenerPorId @IdEquipo INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdEquipo, Codigo, Nombre, Marca, Modelo, Habilitado FROM Equipo WHERE IdEquipo = @IdEquipo;
END
GO

CREATE OR ALTER PROCEDURE usp_Equipo_ExisteCodigo @Codigo VARCHAR(10), @IdExcluir INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) FROM Equipo WHERE Codigo = @Codigo AND IdEquipo <> @IdExcluir;
END
GO

CREATE OR ALTER PROCEDURE usp_Equipo_Insertar @Codigo VARCHAR(10), @Nombre NVARCHAR(100), @Marca NVARCHAR(60), @Modelo NVARCHAR(60) AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM Equipo WHERE Codigo = @Codigo)
            THROW 50250, N'Ya existe un equipo con ese código.', 1;
        INSERT INTO Equipo (Codigo, Nombre, Marca, Modelo) VALUES (@Codigo, @Nombre, @Marca, @Modelo);
        SELECT CAST(SCOPE_IDENTITY() AS INT);
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_Equipo_Actualizar @IdEquipo INT, @Codigo VARCHAR(10), @Nombre NVARCHAR(100), @Marca NVARCHAR(60), @Modelo NVARCHAR(60) AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM Equipo WHERE Codigo = @Codigo AND IdEquipo <> @IdEquipo)
            THROW 50250, N'Ya existe un equipo con ese código.', 1;
        UPDATE Equipo SET Codigo = @Codigo, Nombre = @Nombre, Marca = @Marca, Modelo = @Modelo WHERE IdEquipo = @IdEquipo;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_Equipo_CambiarEstado @IdEquipo INT, @Habilitado BIT AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF @Habilitado = 0 AND EXISTS (SELECT 1 FROM ExamenEquipo ee INNER JOIN Examen e ON e.IdExamen = ee.IdExamen
                                       WHERE ee.IdEquipo = @IdEquipo AND e.Habilitado = 1
                                         AND NOT EXISTS (SELECT 1 FROM ExamenEquipo o INNER JOIN Equipo q ON q.IdEquipo = o.IdEquipo
                                                         WHERE o.IdExamen = ee.IdExamen AND o.IdEquipo <> @IdEquipo AND q.Habilitado = 1))
        BEGIN
            DECLARE @Lista NVARCHAR(400) = (SELECT STRING_AGG(CAST(x.Codigo AS NVARCHAR(10)), N', ') FROM (SELECT TOP 5 e.Codigo FROM ExamenEquipo ee
                INNER JOIN Examen e ON e.IdExamen = ee.IdExamen
                WHERE ee.IdEquipo = @IdEquipo AND e.Habilitado = 1
                  AND NOT EXISTS (SELECT 1 FROM ExamenEquipo o INNER JOIN Equipo q ON q.IdEquipo = o.IdEquipo
                                  WHERE o.IdExamen = ee.IdExamen AND o.IdEquipo <> @IdEquipo AND q.Habilitado = 1)
                ORDER BY e.Codigo) x);
            DECLARE @Msg NVARCHAR(500) = N'No se puede inhabilitar: es el único equipo de exámenes habilitados (' + @Lista + N'). Asígneles otro equipo en Exámenes primero.';
            THROW 50251, @Msg, 1;
        END
        UPDATE Equipo SET Habilitado = @Habilitado WHERE IdEquipo = @IdEquipo;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_Paciente_BuscarPorDni @Dni CHAR(8) AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdPaciente, Dni, Nombres, Apellidos, FechaNacimiento, Sexo, Direccion, Telefono, FechaRegistro, Habilitado FROM Paciente WHERE Dni = @Dni;
END
GO

CREATE OR ALTER PROCEDURE usp_Paciente_ObtenerPorId @IdPaciente INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdPaciente, Dni, Nombres, Apellidos, FechaNacimiento, Sexo, Direccion, Telefono, FechaRegistro, Habilitado FROM Paciente WHERE IdPaciente = @IdPaciente;
END
GO

CREATE OR ALTER PROCEDURE usp_Paciente_Insertar @Dni CHAR(8), @Nombres NVARCHAR(80), @Apellidos NVARCHAR(80), @FechaNacimiento DATE,
    @Sexo NVARCHAR(10), @Direccion NVARCHAR(150), @Telefono VARCHAR(9) AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM Paciente WHERE Dni = @Dni)
            THROW 50001, N'Ya existe un paciente con ese DNI.', 1;
        INSERT INTO Paciente (Dni, Nombres, Apellidos, FechaNacimiento, Sexo, Direccion, Telefono)
        VALUES (@Dni, @Nombres, @Apellidos, @FechaNacimiento, @Sexo, @Direccion, @Telefono);
        SELECT CAST(SCOPE_IDENTITY() AS INT);
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_Paciente_Actualizar @IdPaciente INT, @Nombres NVARCHAR(80), @Apellidos NVARCHAR(80), @FechaNacimiento DATE,
    @Sexo NVARCHAR(10), @Direccion NVARCHAR(150), @Telefono VARCHAR(9) AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        UPDATE Paciente SET Nombres = @Nombres, Apellidos = @Apellidos, FechaNacimiento = @FechaNacimiento, Sexo = @Sexo,
               Direccion = @Direccion, Telefono = @Telefono
        WHERE IdPaciente = @IdPaciente;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_Paciente_Listar @Filtro NVARCHAR(100) = NULL AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdPaciente, Dni, Nombres, Apellidos, FechaNacimiento, Sexo, Direccion, Telefono, FechaRegistro, Habilitado FROM Paciente
    WHERE ISNULL(@Filtro, N'') = N'' OR Dni LIKE @Filtro + N'%' OR Nombres LIKE N'%' + @Filtro + N'%' OR Apellidos LIKE N'%' + @Filtro + N'%'
       OR (Apellidos + N', ' + Nombres) LIKE N'%' + @Filtro + N'%'
    ORDER BY Apellidos, Nombres;
END
GO

CREATE OR ALTER PROCEDURE usp_Paciente_CambiarEstado @IdPaciente INT, @Habilitado BIT AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Paciente SET Habilitado = @Habilitado WHERE IdPaciente = @IdPaciente;
END
GO

CREATE OR ALTER PROCEDURE usp_Paciente_ListarAtenciones @IdPaciente INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_Atencion WHERE IdPaciente = @IdPaciente ORDER BY FechaRegistro DESC;
END
GO

CREATE OR ALTER PROCEDURE usp_Atencion_Registrar @IdPaciente INT, @Modalidad NVARCHAR(15), @IdConvenio INT, @IdExamenes VARCHAR(MAX),
    @HorasAyuno INT, @Medicamentos NVARCHAR(200), @Direccion NVARCHAR(150), @Referencia NVARCHAR(150), @Telefono VARCHAR(9), @FechaProgramada DATE AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRAN;
        DECLARE @Examenes TABLE (IdExamen INT PRIMARY KEY);
        INSERT INTO @Examenes (IdExamen)
        SELECT DISTINCT CAST(value AS INT) FROM STRING_SPLIT(@IdExamenes, ',') WHERE LTRIM(value) <> '';

        IF NOT EXISTS (SELECT 1 FROM Paciente WHERE IdPaciente = @IdPaciente AND Habilitado = 1)
            THROW 50009, N'El paciente no existe o está inhabilitado.', 1;
        IF NOT EXISTS (SELECT 1 FROM @Examenes)
            THROW 50010, N'Agregue al menos un examen.', 1;
        IF EXISTS (SELECT 1 FROM @Examenes x LEFT JOIN Examen e ON e.IdExamen = x.IdExamen WHERE e.IdExamen IS NULL OR e.Habilitado = 0)
            THROW 50011, N'Uno de los exámenes no existe o está inhabilitado.', 1;
        IF EXISTS (SELECT 1 FROM @Examenes x WHERE NOT EXISTS (SELECT 1 FROM Parametro p WHERE p.IdExamen = x.IdExamen AND p.Habilitado = 1))
            THROW 50012, N'Uno de los exámenes todavía no tiene parámetros de resultado configurados.', 1;
        IF @Modalidad NOT IN (N'En sede', N'A domicilio')
            THROW 50013, N'Seleccione la modalidad de atención.', 1;
        IF @Modalidad = N'En sede'
        BEGIN
            DECLARE @Requerido INT = (SELECT MAX(e.HorasAyuno) FROM @Examenes x INNER JOIN Examen e ON e.IdExamen = x.IdExamen);
            IF @HorasAyuno IS NULL OR @HorasAyuno < 0 OR @HorasAyuno > 72
                THROW 50014, N'Ingrese las horas de ayuno del paciente (de 0 a 72).', 1;
            IF @HorasAyuno < @Requerido
                THROW 50015, N'El paciente no cumple el ayuno que piden los exámenes elegidos.', 1;
        END
        ELSE
        BEGIN
            IF LTRIM(RTRIM(ISNULL(@Direccion, N''))) = N'' OR ISNULL(@Telefono, '') NOT LIKE '[0-9][0-9][0-9][0-9][0-9][0-9][0-9]%'
               OR @Telefono LIKE '%[^0-9]%'
                THROW 50016, N'Ingrese la dirección y un teléfono de contacto válido para la visita.', 1;
            IF @FechaProgramada IS NULL OR @FechaProgramada < CAST(GETDATE() AS DATE) OR @FechaProgramada > DATEADD(DAY, 60, CAST(GETDATE() AS DATE))
                THROW 50017, N'La visita debe programarse desde hoy y dentro de los próximos 60 días.', 1;
            SET @HorasAyuno = NULL;
        END

        DECLARE @Subtotal DECIMAL(10,2) = (SELECT SUM(e.Tarifa) FROM @Examenes x INNER JOIN Examen e ON e.IdExamen = x.IdExamen);
        DECLARE @Porcentaje DECIMAL(5,2) = 0;
        IF @IdConvenio IS NOT NULL
        BEGIN
            SELECT @Porcentaje = PorcentajeDescuento FROM Convenio
            WHERE IdConvenio = @IdConvenio AND Habilitado = 1 AND CAST(GETDATE() AS DATE) BETWEEN FechaInicio AND FechaFin;
            IF @Porcentaje = 0
                THROW 50018, N'El convenio elegido ya no está vigente. Vuelva a abrir la pantalla y elija otro.', 1;
        END
        DECLARE @Descuento DECIMAL(10,2) = ROUND(@Subtotal * @Porcentaje / 100, 2);

        INSERT INTO Atencion (IdPaciente, Modalidad, IdConvenio, Subtotal, Descuento, Total, HorasAyuno, Medicamentos, Estado)
        VALUES (@IdPaciente, @Modalidad, @IdConvenio, @Subtotal, @Descuento, @Subtotal - @Descuento, @HorasAyuno, @Medicamentos, N'Pendiente de pago');
        DECLARE @IdAtencion INT = SCOPE_IDENTITY();

        INSERT INTO AtencionExamen (IdAtencion, IdExamen, Tarifa)
        SELECT @IdAtencion, e.IdExamen, e.Tarifa FROM @Examenes x INNER JOIN Examen e ON e.IdExamen = x.IdExamen;

        IF @Modalidad = N'A domicilio'
            INSERT INTO VisitaDomiciliaria (IdAtencion, Direccion, Referencia, Telefono, FechaProgramada)
            VALUES (@IdAtencion, @Direccion, @Referencia, @Telefono, @FechaProgramada);

        COMMIT;
        SELECT @IdAtencion;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_Atencion_ObtenerPorId @IdAtencion INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_Atencion WHERE IdAtencion = @IdAtencion;
END
GO

CREATE OR ALTER PROCEDURE usp_Atencion_ListarExamenes @IdAtencion INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT ae.IdAtencion, ae.IdExamen, e.Codigo, e.Nombre AS NombreExamen, e.Area, ae.Tarifa, ae.Estado, ae.IdEquipo,
           eq.Nombre AS Equipo, ae.Observacion
    FROM AtencionExamen ae
    INNER JOIN Examen e ON e.IdExamen = ae.IdExamen
    LEFT JOIN Equipo eq ON eq.IdEquipo = ae.IdEquipo
    WHERE ae.IdAtencion = @IdAtencion
    ORDER BY e.Area, e.Nombre;
END
GO

CREATE OR ALTER PROCEDURE usp_Atencion_ListarPorEstado @Estado NVARCHAR(30) AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_Atencion WHERE Estado = @Estado ORDER BY FechaRegistro;
END
GO

CREATE OR ALTER PROCEDURE usp_Atencion_Consultar @Desde DATE, @Hasta DATE, @Estado NVARCHAR(30), @Dni CHAR(8) AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_Atencion
    WHERE CAST(FechaRegistro AS DATE) BETWEEN @Desde AND @Hasta
      AND (ISNULL(@Estado, N'') = N'' OR Estado = @Estado)
      AND (ISNULL(@Dni, '') = '' OR Dni = @Dni)
    ORDER BY FechaRegistro DESC;
END
GO

CREATE OR ALTER PROCEDURE usp_Atencion_Anular @IdAtencion INT, @Motivo NVARCHAR(200) AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM Atencion WHERE IdAtencion = @IdAtencion AND Estado = N'Pendiente de pago')
            THROW 50020, N'Solo se puede anular una atención que todavía no fue pagada. Si ya pagó, el Cajero debe anular el comprobante.', 1;
        IF LTRIM(RTRIM(ISNULL(@Motivo, N''))) = N''
            THROW 50021, N'Ingrese el motivo de la anulación.', 1;
        UPDATE Atencion SET Estado = N'Anulada', MotivoAnulacion = @Motivo WHERE IdAtencion = @IdAtencion AND Estado = N'Pendiente de pago';
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_Visita_Listar @Desde DATE, @Hasta DATE, @Estado NVARCHAR(20) AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_Visita
    WHERE FechaProgramada BETWEEN @Desde AND @Hasta
      AND (ISNULL(@Estado, N'') = N'' OR Estado = @Estado)
      AND EstadoAtencion <> N'Anulada'
    ORDER BY FechaProgramada, NumeroAtencion;
END
GO

CREATE OR ALTER PROCEDURE usp_Visita_ListarDelDia @Fecha DATE AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_Visita
    WHERE FechaProgramada <= @Fecha AND Estado = N'Programada' AND EstadoAtencion = N'Visita programada'
    ORDER BY FechaProgramada, NumeroAtencion;
END
GO

CREATE OR ALTER PROCEDURE usp_Visita_ObtenerPorAtencion @IdAtencion INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_Visita WHERE IdAtencion = @IdAtencion;
END
GO

CREATE OR ALTER PROCEDURE usp_Visita_Reprogramar @IdVisita INT, @Direccion NVARCHAR(150), @Referencia NVARCHAR(150), @Telefono VARCHAR(9),
    @FechaProgramada DATE, @Motivo NVARCHAR(200) AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM VisitaDomiciliaria WHERE IdVisita = @IdVisita)
            THROW 50032, N'Seleccione una visita.', 1;
        IF EXISTS (SELECT 1 FROM VisitaDomiciliaria WHERE IdVisita = @IdVisita AND Estado = N'Realizada')
            THROW 50030, N'La visita ya fue realizada.', 1;
        IF @FechaProgramada IS NULL OR @FechaProgramada < CAST(GETDATE() AS DATE) OR @FechaProgramada > DATEADD(DAY, 60, CAST(GETDATE() AS DATE))
            THROW 50033, N'La nueva fecha debe ser desde hoy y dentro de los próximos 60 días.', 1;
        IF LTRIM(RTRIM(ISNULL(@Direccion, N''))) = N'' OR LTRIM(RTRIM(ISNULL(@Motivo, N''))) = N''
            THROW 50034, N'Ingrese la dirección y el motivo de la reprogramación.', 1;
        IF EXISTS (SELECT 1 FROM VisitaDomiciliaria v INNER JOIN Atencion a ON a.IdAtencion = v.IdAtencion
                   WHERE v.IdVisita = @IdVisita AND a.Estado NOT IN (N'Pendiente de pago', N'Visita programada'))
            THROW 50031, N'La atención de esta visita ya no permite reprogramarla.', 1;
        IF EXISTS (SELECT 1 FROM Muestra m INNER JOIN VisitaDomiciliaria v ON v.IdAtencion = m.IdAtencion
                   WHERE v.IdVisita = @IdVisita AND m.Estado IN (N'Tomada', N'Recibida'))
            THROW 50035, N'La muestra de esta visita ya fue tomada.', 1;
        UPDATE VisitaDomiciliaria SET Direccion = @Direccion, Referencia = @Referencia, Telefono = @Telefono,
               FechaProgramada = @FechaProgramada, Motivo = @Motivo, Estado = N'Programada'
        WHERE IdVisita = @IdVisita;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_Visita_NoRealizada @IdVisita INT, @Motivo NVARCHAR(200) AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF LTRIM(RTRIM(ISNULL(@Motivo, N''))) = N''
            THROW 50036, N'Ingrese por qué no se realizó la visita.', 1;
        IF NOT EXISTS (SELECT 1 FROM VisitaDomiciliaria v INNER JOIN Atencion a ON a.IdAtencion = v.IdAtencion
                       WHERE v.IdVisita = @IdVisita AND v.Estado = N'Programada' AND a.Estado = N'Visita programada')
            THROW 50037, N'Solo se puede marcar como no realizada una visita programada y pagada.', 1;
        IF EXISTS (SELECT 1 FROM Muestra m INNER JOIN VisitaDomiciliaria v ON v.IdAtencion = m.IdAtencion
                   WHERE v.IdVisita = @IdVisita AND m.Estado IN (N'Tomada', N'Recibida'))
            THROW 50035, N'La muestra de esta visita ya fue tomada.', 1;
        UPDATE VisitaDomiciliaria SET Estado = N'Por reprogramar', Motivo = @Motivo WHERE IdVisita = @IdVisita AND Estado = N'Programada';
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_Caja_Cobrar @IdAtencion INT, @IdMedioPago INT, @MontoRecibido DECIMAL(10,2), @NumeroOperacion VARCHAR(30) AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRAN;
        DECLARE @Total DECIMAL(10,2), @Subtotal DECIMAL(10,2), @Descuento DECIMAL(10,2), @Modalidad NVARCHAR(15);
        SELECT @Total = Total, @Subtotal = Subtotal, @Descuento = Descuento, @Modalidad = Modalidad
        FROM Atencion WITH (UPDLOCK) WHERE IdAtencion = @IdAtencion AND Estado = N'Pendiente de pago';
        IF @Total IS NULL
            THROW 50040, N'La atención ya no está pendiente de pago.', 1;
        DECLARE @Medio NVARCHAR(40), @RequiereOperacion BIT;
        SELECT @Medio = Nombre, @RequiereOperacion = RequiereOperacion FROM MedioPago WHERE IdMedioPago = @IdMedioPago AND Habilitado = 1;
        IF @Medio IS NULL
            THROW 50041, N'Seleccione un medio de pago habilitado.', 1;
        IF @Medio = N'Efectivo'
        BEGIN
            IF @MontoRecibido IS NULL OR @MontoRecibido < @Total
                THROW 50042, N'El monto recibido es menor que el total a pagar.', 1;
            SET @NumeroOperacion = NULL;
        END
        ELSE
        BEGIN
            SET @MontoRecibido = NULL;
            IF @RequiereOperacion = 1 AND LTRIM(RTRIM(ISNULL(@NumeroOperacion, ''))) = ''
                THROW 50043, N'Ingrese el número de operación del pago.', 1;
            IF @RequiereOperacion = 0 SET @NumeroOperacion = NULL;
        END

        INSERT INTO Pago (IdAtencion, IdMedioPago, Importe, MontoRecibido, Vuelto, NumeroOperacion)
        VALUES (@IdAtencion, @IdMedioPago, @Total, @MontoRecibido,
                CASE WHEN @MontoRecibido IS NULL THEN NULL ELSE @MontoRecibido - @Total END, @NumeroOperacion);
        DECLARE @IdPago INT = SCOPE_IDENTITY();

        DECLARE @c TABLE (Serie VARCHAR(10), Ultimo INT);
        UPDATE Correlativo SET Ultimo = Ultimo + 1 OUTPUT inserted.Serie, inserted.Ultimo INTO @c WHERE Tipo = 'COMPROBANTE';
        DECLARE @Numero VARCHAR(15) = (SELECT Serie + '-' + RIGHT('000000' + CAST(Ultimo AS VARCHAR(10)), 6) FROM @c);

        INSERT INTO Comprobante (Numero, IdAtencion, IdPago, Subtotal, Descuento, Total)
        VALUES (@Numero, @IdAtencion, @IdPago, @Subtotal, @Descuento, @Total);
        DECLARE @IdComprobante INT = SCOPE_IDENTITY();

        IF @Modalidad = N'En sede'
        BEGIN
            DECLARE @Hoy DATE = CAST(GETDATE() AS DATE);
            DECLARE @Turno INT = (SELECT ISNULL(MAX(NumeroTurno), 0) + 1 FROM Atencion WITH (UPDLOCK, HOLDLOCK) WHERE FechaTurno = @Hoy);
            UPDATE Atencion SET Estado = N'En espera de toma', NumeroTurno = @Turno, FechaTurno = @Hoy WHERE IdAtencion = @IdAtencion;
        END
        ELSE
            UPDATE Atencion SET Estado = N'Visita programada' WHERE IdAtencion = @IdAtencion;

        COMMIT;
        SELECT @IdComprobante;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_Comprobante_ObtenerPorId @IdComprobante INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_Comprobante WHERE IdComprobante = @IdComprobante;
END
GO

CREATE OR ALTER PROCEDURE usp_Comprobante_Consultar @Desde DATE, @Hasta DATE, @Dni CHAR(8) AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_Comprobante
    WHERE CAST(Fecha AS DATE) BETWEEN @Desde AND @Hasta AND (ISNULL(@Dni, '') = '' OR Dni = @Dni)
    ORDER BY Fecha DESC;
END
GO

CREATE OR ALTER PROCEDURE usp_Comprobante_Anular @IdComprobante INT, @Motivo NVARCHAR(200) AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRAN;
        DECLARE @IdAtencion INT = (SELECT IdAtencion FROM Comprobante WITH (UPDLOCK) WHERE IdComprobante = @IdComprobante AND Estado = N'Emitido');
        IF @IdAtencion IS NULL
            THROW 50050, N'El comprobante no existe o ya está anulado.', 1;
        IF LTRIM(RTRIM(ISNULL(@Motivo, N''))) = N''
            THROW 50052, N'Ingrese el motivo de la anulación.', 1;
        IF NOT EXISTS (SELECT 1 FROM Atencion WHERE IdAtencion = @IdAtencion AND Estado IN (N'En espera de toma', N'Visita programada'))
            OR EXISTS (SELECT 1 FROM Muestra WHERE IdAtencion = @IdAtencion AND Estado IN (N'Tomada', N'Recibida'))
            THROW 50051, N'No se puede anular: ya se tomó la muestra del paciente. Solo se anula la boleta mientras la atención está En espera de toma o Visita programada.', 1;
        UPDATE Comprobante SET Estado = N'Anulado', MotivoAnulacion = @Motivo WHERE IdComprobante = @IdComprobante;
        UPDATE Atencion SET Estado = N'Anulada', MotivoAnulacion = @Motivo WHERE IdAtencion = @IdAtencion;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_Caja_Recaudacion @Fecha DATE AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_Comprobante WHERE CAST(Fecha AS DATE) = @Fecha ORDER BY Fecha;
END
GO

CREATE OR ALTER PROCEDURE usp_Muestra_ColaSede AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_Atencion
    WHERE Estado = N'En espera de toma' AND Modalidad = N'En sede'
    ORDER BY FechaTurno, NumeroTurno;
END
GO

CREATE OR ALTER PROCEDURE usp_Muestra_TubosRequeridos @IdAtencion INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT t.IdTubo, t.Nombre AS Tubo, t.ColorTapa, t.MinutosCentrifugacion, STRING_AGG(e.Nombre, N', ') AS Examenes
    FROM AtencionExamen ae
    INNER JOIN Examen e ON e.IdExamen = ae.IdExamen
    INNER JOIN ExamenTubo et ON et.IdExamen = e.IdExamen
    INNER JOIN Tubo t ON t.IdTubo = et.IdTubo
    WHERE ae.IdAtencion = @IdAtencion
    GROUP BY t.IdTubo, t.Nombre, t.ColorTapa, t.MinutosCentrifugacion
    ORDER BY t.Nombre;
END
GO

CREATE OR ALTER PROCEDURE usp_Muestra_Iniciar @IdAtencion INT AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRAN;
        IF NOT EXISTS (SELECT 1 FROM Atencion WITH (UPDLOCK) WHERE IdAtencion = @IdAtencion AND Estado IN (N'En espera de toma', N'Visita programada'))
            THROW 50060, N'La atención no está esperando la toma de muestra.', 1;
        IF EXISTS (SELECT 1 FROM Atencion WHERE IdAtencion = @IdAtencion AND Modalidad = N'A domicilio')
           AND NOT EXISTS (SELECT 1 FROM VisitaDomiciliaria WHERE IdAtencion = @IdAtencion AND Estado = N'Programada' AND FechaProgramada <= CAST(GETDATE() AS DATE))
            THROW 50061, N'La visita de esta atención no está programada para hoy. Admisión debe reprogramarla.', 1;
        IF EXISTS (SELECT 1 FROM Muestra WHERE IdAtencion = @IdAtencion AND Estado IN (N'Tomada', N'Recibida'))
            THROW 50062, N'La atención ya tiene una muestra tomada.', 1;
        DECLARE @IdMuestra INT = (SELECT TOP 1 IdMuestra FROM Muestra WHERE IdAtencion = @IdAtencion AND Estado = N'Generada' ORDER BY IdMuestra DESC);
        IF @IdMuestra IS NULL
        BEGIN
            DECLARE @c TABLE (Serie VARCHAR(10), Ultimo INT);
            UPDATE Correlativo SET Ultimo = Ultimo + 1 OUTPUT inserted.Serie, inserted.Ultimo INTO @c WHERE Tipo = 'MUESTRA';
            INSERT INTO Muestra (Codigo, IdAtencion)
            SELECT Serie + '-' + RIGHT('000000' + CAST(Ultimo AS VARCHAR(10)), 6), @IdAtencion FROM @c;
            SET @IdMuestra = SCOPE_IDENTITY();
        END
        COMMIT;
        SELECT @IdMuestra;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_Muestra_ObtenerPorId @IdMuestra INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_Muestra WHERE IdMuestra = @IdMuestra;
END
GO

CREATE OR ALTER PROCEDURE usp_Muestra_BuscarPorCodigo @Codigo VARCHAR(12) AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_Muestra WHERE Codigo = @Codigo;
END
GO

CREATE OR ALTER PROCEDURE usp_Muestra_ObtenerActual @IdAtencion INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 1 * FROM vw_Muestra WHERE IdAtencion = @IdAtencion AND Estado <> N'Rechazada' ORDER BY IdMuestra DESC;
END
GO

CREATE OR ALTER PROCEDURE usp_Muestra_RegistrarRechazo @IdMuestra INT, @Etapa NVARCHAR(15), @Motivo NVARCHAR(60), @Observacion NVARCHAR(200) AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF @Etapa <> N'Toma'
            THROW 50063, N'Este rechazo solo se usa durante la toma de muestra.', 1;
        IF NOT EXISTS (SELECT 1 FROM Muestra m INNER JOIN Atencion a ON a.IdAtencion = m.IdAtencion
                       WHERE m.IdMuestra = @IdMuestra AND m.Estado = N'Generada' AND a.Estado IN (N'En espera de toma', N'Visita programada'))
            THROW 50064, N'La toma ya fue confirmada o la atención ya no espera la toma.', 1;
        IF LTRIM(RTRIM(ISNULL(@Motivo, N''))) = N''
            THROW 50065, N'Seleccione el motivo del rechazo.', 1;
        INSERT INTO RechazoMuestra (IdMuestra, Etapa, Motivo, Observacion) VALUES (@IdMuestra, @Etapa, @Motivo, @Observacion);
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_Muestra_ConfirmarToma @IdMuestra INT, @HoraExtraccion DATETIME AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRAN;
        DECLARE @IdAtencion INT = (SELECT IdAtencion FROM Muestra WITH (UPDLOCK) WHERE IdMuestra = @IdMuestra AND Estado = N'Generada');
        IF @IdAtencion IS NULL
            THROW 50070, N'La muestra no está pendiente de toma.', 1;
        IF NOT EXISTS (SELECT 1 FROM Atencion WHERE IdAtencion = @IdAtencion AND Estado IN (N'En espera de toma', N'Visita programada'))
            THROW 50071, N'La atención ya no espera la toma de muestra (puede haber sido anulada).', 1;
        IF @HoraExtraccion IS NULL OR @HoraExtraccion > DATEADD(MINUTE, 1, GETDATE())
            OR @HoraExtraccion < DATEADD(MINUTE, -1, (SELECT FechaGeneracion FROM Muestra WHERE IdMuestra = @IdMuestra))
            THROW 50072, N'La hora de extracción debe estar entre el inicio de la toma y la hora actual.', 1;
        UPDATE Muestra SET Estado = N'Tomada', HoraExtraccion = @HoraExtraccion WHERE IdMuestra = @IdMuestra;
        UPDATE Atencion SET Estado = N'Muestra tomada' WHERE IdAtencion = @IdAtencion;
        UPDATE VisitaDomiciliaria SET Estado = N'Realizada' WHERE IdAtencion = @IdAtencion;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_Muestra_ListarPorRecibir AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_Muestra WHERE Estado = N'Tomada' ORDER BY HoraExtraccion;
END
GO

CREATE OR ALTER PROCEDURE usp_Muestra_ListarEnAnalisis AS
BEGIN
    SET NOCOUNT ON;
    SELECT m.* FROM vw_Muestra m INNER JOIN Atencion a ON a.IdAtencion = m.IdAtencion
    WHERE m.Estado = N'Recibida' AND a.Estado = N'En análisis'
    ORDER BY m.FechaRecepcion;
END
GO

CREATE OR ALTER PROCEDURE usp_Muestra_Recibir @IdMuestra INT, @EstadoConservacion NVARCHAR(20), @MinutosCentrifugacion INT AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRAN;
        DECLARE @IdAtencion INT = (SELECT IdAtencion FROM Muestra WITH (UPDLOCK) WHERE IdMuestra = @IdMuestra AND Estado = N'Tomada');
        IF @IdAtencion IS NULL
            THROW 50080, N'La muestra no está pendiente de recepción.', 1;
        IF ISNULL(@EstadoConservacion, N'') <> N'Adecuado'
            THROW 50081, N'Si la muestra no está en condiciones adecuadas, use Rechazar muestra.', 1;
        IF @MinutosCentrifugacion IS NOT NULL AND (@MinutosCentrifugacion < 0 OR @MinutosCentrifugacion > 60)
            THROW 50082, N'Los minutos de centrifugación deben estar entre 0 y 60.', 1;
        UPDATE Muestra SET Estado = N'Recibida', FechaRecepcion = GETDATE(), EstadoConservacion = @EstadoConservacion,
               MinutosCentrifugacion = @MinutosCentrifugacion
        WHERE IdMuestra = @IdMuestra;
        UPDATE Atencion SET Estado = N'En análisis' WHERE IdAtencion = @IdAtencion;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_Muestra_RechazarLaboratorio @IdMuestra INT, @Motivo NVARCHAR(60), @Observacion NVARCHAR(200) AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRAN;
        DECLARE @IdAtencion INT = (SELECT IdAtencion FROM Muestra WITH (UPDLOCK) WHERE IdMuestra = @IdMuestra AND Estado IN (N'Tomada', N'Recibida'));
        IF @IdAtencion IS NULL
            THROW 50090, N'La muestra no se puede rechazar en su estado actual.', 1;
        IF LTRIM(RTRIM(ISNULL(@Motivo, N''))) = N''
            THROW 50092, N'Seleccione el motivo del rechazo.', 1;
        IF EXISTS (SELECT 1 FROM Resultado WHERE IdAtencion = @IdAtencion AND Estado IN (N'Enviado', N'Aprobado'))
            THROW 50091, N'No se puede rechazar: la atención ya tiene exámenes enviados a validación.', 1;
        INSERT INTO RechazoMuestra (IdMuestra, Etapa, Motivo, Observacion) VALUES (@IdMuestra, N'Laboratorio', @Motivo, @Observacion);
        UPDATE Muestra SET Estado = N'Rechazada' WHERE IdMuestra = @IdMuestra;
        DELETE FROM Resultado WHERE IdAtencion = @IdAtencion;
        UPDATE AtencionExamen SET Estado = N'Pendiente', IdEquipo = NULL, Observacion = NULL, FechaEnvio = NULL WHERE IdAtencion = @IdAtencion;
        IF EXISTS (SELECT 1 FROM Atencion WHERE IdAtencion = @IdAtencion AND Modalidad = N'A domicilio')
        BEGIN
            UPDATE Atencion SET Estado = N'Visita programada' WHERE IdAtencion = @IdAtencion;
            UPDATE VisitaDomiciliaria SET Estado = N'Por reprogramar', Motivo = N'Nueva toma: muestra rechazada en laboratorio (' + @Motivo + N')'
            WHERE IdAtencion = @IdAtencion;
        END
        ELSE
            UPDATE Atencion SET Estado = N'En espera de toma' WHERE IdAtencion = @IdAtencion;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_Resultado_ListarParaRegistro @IdAtencion INT, @IdExamen INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_Resultado WHERE IdAtencion = @IdAtencion AND IdExamen = @IdExamen ORDER BY Orden, Parametro;
END
GO

CREATE OR ALTER PROCEDURE usp_Resultado_ListarPorAtencion @IdAtencion INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_Resultado WHERE IdAtencion = @IdAtencion ORDER BY Area, NombreExamen, Orden, Parametro;
END
GO

CREATE OR ALTER PROCEDURE usp_Resultado_Guardar @IdAtencion INT, @IdExamen INT, @IdEquipo INT, @Observacion NVARCHAR(300), @Valores NVARCHAR(MAX) AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRAN;
        IF NOT EXISTS (SELECT 1 FROM Atencion WHERE IdAtencion = @IdAtencion AND Estado = N'En análisis')
            THROW 50100, N'La atención no está en análisis.', 1;
        IF NOT EXISTS (SELECT 1 FROM AtencionExamen WHERE IdAtencion = @IdAtencion AND IdExamen = @IdExamen AND Estado = N'Pendiente')
            THROW 50101, N'Los resultados de este examen ya fueron enviados a validación.', 1;
        IF @IdEquipo IS NOT NULL AND NOT EXISTS (SELECT 1 FROM Equipo WHERE IdEquipo = @IdEquipo AND Habilitado = 1)
            THROW 50102, N'El equipo elegido no existe o está inhabilitado.', 1;
        IF @IdEquipo IS NOT NULL AND NOT EXISTS (SELECT 1 FROM ExamenEquipo WHERE IdExamen = @IdExamen AND IdEquipo = @IdEquipo)
            THROW 50104, N'El equipo elegido no corresponde a este examen.', 1;
        IF EXISTS (SELECT 1 FROM OPENJSON(@Valores) WITH (Valor NVARCHAR(MAX) '$.Valor') j WHERE LEN(j.Valor) > 100)
            THROW 50103, N'Cada resultado puede tener como máximo 100 caracteres.', 1;

        DECLARE @v TABLE (IdParametro INT PRIMARY KEY, Valor NVARCHAR(100), FueraDeRango BIT);
        INSERT INTO @v (IdParametro, Valor, FueraDeRango)
        SELECT j.IdParametro, NULLIF(LTRIM(RTRIM(j.Valor)), N''), ISNULL(j.FueraDeRango, 0)
        FROM OPENJSON(@Valores) WITH (IdParametro INT '$.IdParametro', Valor NVARCHAR(100) '$.Valor', FueraDeRango BIT '$.FueraDeRango') j
        INNER JOIN Parametro p ON p.IdParametro = j.IdParametro AND p.IdExamen = @IdExamen;

        UPDATE r SET Valor = v.Valor, FueraDeRango = v.FueraDeRango, Estado = N'Registrado', FechaRegistro = GETDATE()
        FROM Resultado r INNER JOIN @v v ON v.IdParametro = r.IdParametro
        WHERE r.IdAtencion = @IdAtencion;

        INSERT INTO Resultado (IdAtencion, IdParametro, Valor, FueraDeRango)
        SELECT @IdAtencion, v.IdParametro, v.Valor, v.FueraDeRango FROM @v v
        WHERE NOT EXISTS (SELECT 1 FROM Resultado r WHERE r.IdAtencion = @IdAtencion AND r.IdParametro = v.IdParametro);

        UPDATE AtencionExamen SET IdEquipo = @IdEquipo, Observacion = @Observacion WHERE IdAtencion = @IdAtencion AND IdExamen = @IdExamen;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_Resultado_Enviar @IdAtencion INT, @IdExamen INT AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRAN;
        IF NOT EXISTS (SELECT 1 FROM Atencion WITH (UPDLOCK) WHERE IdAtencion = @IdAtencion AND Estado = N'En análisis')
            THROW 50100, N'La atención no está en análisis.', 1;
        IF NOT EXISTS (SELECT 1 FROM AtencionExamen WHERE IdAtencion = @IdAtencion AND IdExamen = @IdExamen AND Estado = N'Pendiente')
            THROW 50101, N'Los resultados de este examen ya fueron enviados a validación.', 1;
        IF NOT EXISTS (SELECT 1 FROM Parametro WHERE IdExamen = @IdExamen AND Habilitado = 1)
            THROW 50112, N'El examen no tiene parámetros de resultado configurados.', 1;
        IF EXISTS (SELECT 1 FROM Parametro p
                   LEFT JOIN Resultado r ON r.IdParametro = p.IdParametro AND r.IdAtencion = @IdAtencion
                   WHERE p.IdExamen = @IdExamen AND p.Habilitado = 1 AND (r.Valor IS NULL))
            THROW 50110, N'Faltan resultados por registrar en este examen.', 1;
        IF EXISTS (SELECT 1 FROM AtencionExamen WHERE IdAtencion = @IdAtencion AND IdExamen = @IdExamen AND IdEquipo IS NULL)
            THROW 50111, N'Indique el equipo con el que se procesó el examen antes de enviarlo.', 1;
        IF EXISTS (SELECT 1 FROM AtencionExamen ae WHERE ae.IdAtencion = @IdAtencion AND ae.IdExamen = @IdExamen
                   AND NOT EXISTS (SELECT 1 FROM ExamenEquipo ee INNER JOIN Equipo q ON q.IdEquipo = ee.IdEquipo
                                   WHERE ee.IdExamen = ae.IdExamen AND ee.IdEquipo = ae.IdEquipo AND q.Habilitado = 1))
            THROW 50113, N'El equipo guardado no corresponde a este examen o está inhabilitado. Elija otro y guarde antes de enviar.', 1;
        UPDATE r SET Estado = N'Enviado', MotivoRepeticion = NULL
        FROM Resultado r INNER JOIN Parametro p ON p.IdParametro = r.IdParametro
        WHERE r.IdAtencion = @IdAtencion AND p.IdExamen = @IdExamen;
        UPDATE AtencionExamen SET Estado = N'Enviado', FechaEnvio = GETDATE() WHERE IdAtencion = @IdAtencion AND IdExamen = @IdExamen;
        IF NOT EXISTS (SELECT 1 FROM AtencionExamen WHERE IdAtencion = @IdAtencion AND Estado = N'Pendiente')
            UPDATE Atencion SET Estado = N'Pendiente de validación' WHERE IdAtencion = @IdAtencion;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_Resultado_Aprobar @IdAtencion INT, @Contenido NVARCHAR(MAX) AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRAN;
        IF NOT EXISTS (SELECT 1 FROM Atencion WITH (UPDLOCK) WHERE IdAtencion = @IdAtencion AND Estado = N'Pendiente de validación')
            THROW 50120, N'La atención no está pendiente de validación.', 1;
        IF NOT EXISTS (SELECT 1 FROM AtencionExamen WHERE IdAtencion = @IdAtencion)
            OR EXISTS (SELECT 1 FROM AtencionExamen WHERE IdAtencion = @IdAtencion AND Estado <> N'Enviado')
            THROW 50121, N'Todos los exámenes de la atención deben estar enviados a validación.', 1;
        IF EXISTS (SELECT 1 FROM AtencionExamen ae INNER JOIN Parametro p ON p.IdExamen = ae.IdExamen AND p.Habilitado = 1
                   LEFT JOIN Resultado r ON r.IdAtencion = ae.IdAtencion AND r.IdParametro = p.IdParametro
                   WHERE ae.IdAtencion = @IdAtencion AND (r.Valor IS NULL OR r.Estado <> N'Enviado'))
            THROW 50122, N'La atención tiene resultados incompletos.', 1;
        IF EXISTS (SELECT 1 FROM Reporte WHERE IdAtencion = @IdAtencion)
            THROW 50123, N'La atención ya tiene un reporte generado.', 1;
        IF LTRIM(RTRIM(ISNULL(@Contenido, N''))) = N''
            THROW 50124, N'El contenido del reporte está vacío.', 1;
        UPDATE Resultado SET Estado = N'Aprobado', FechaAprobacion = GETDATE() WHERE IdAtencion = @IdAtencion;
        UPDATE AtencionExamen SET Estado = N'Aprobado' WHERE IdAtencion = @IdAtencion;
        INSERT INTO Reporte (IdAtencion, Contenido) VALUES (@IdAtencion, @Contenido);
        UPDATE Atencion SET Estado = N'Resultado listo' WHERE IdAtencion = @IdAtencion;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_Resultado_Repetir @IdAtencion INT, @IdExamen INT, @Motivo NVARCHAR(200) AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRAN;
        IF NOT EXISTS (SELECT 1 FROM Atencion WITH (UPDLOCK) WHERE IdAtencion = @IdAtencion AND Estado = N'Pendiente de validación')
            THROW 50130, N'La atención no está pendiente de validación.', 1;
        IF NOT EXISTS (SELECT 1 FROM AtencionExamen WHERE IdAtencion = @IdAtencion AND IdExamen = @IdExamen AND Estado = N'Enviado')
            THROW 50131, N'Solo se puede pedir que se repita un examen enviado a validación.', 1;
        IF LTRIM(RTRIM(ISNULL(@Motivo, N''))) = N''
            THROW 50132, N'Indique por qué se debe repetir el análisis.', 1;
        UPDATE r SET Estado = N'Repetir', MotivoRepeticion = @Motivo
        FROM Resultado r INNER JOIN Parametro p ON p.IdParametro = r.IdParametro
        WHERE r.IdAtencion = @IdAtencion AND p.IdExamen = @IdExamen;
        UPDATE AtencionExamen SET Estado = N'Pendiente', FechaEnvio = NULL WHERE IdAtencion = @IdAtencion AND IdExamen = @IdExamen;
        UPDATE Atencion SET Estado = N'En análisis' WHERE IdAtencion = @IdAtencion;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_Reporte_ObtenerPorId @IdReporte INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_Reporte WHERE IdReporte = @IdReporte;
END
GO

CREATE OR ALTER PROCEDURE usp_Reporte_ObtenerPorAtencion @IdAtencion INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_Reporte WHERE IdAtencion = @IdAtencion;
END
GO

CREATE OR ALTER PROCEDURE usp_Reporte_BuscarParaEntrega @Texto VARCHAR(15) AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_Reporte
    WHERE Estado = N'Listo para entrega' AND (Dni = @Texto OR NumeroComprobante = @Texto OR NumeroAtencion = @Texto)
    ORDER BY FechaGeneracion;
END
GO

CREATE OR ALTER PROCEDURE usp_Reporte_Consultar @Desde DATE, @Hasta DATE, @Dni CHAR(8), @Estado NVARCHAR(20) AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_Reporte
    WHERE CAST(FechaGeneracion AS DATE) BETWEEN @Desde AND @Hasta
      AND (ISNULL(@Dni, '') = '' OR Dni = @Dni)
      AND (ISNULL(@Estado, N'') = N'' OR Estado = @Estado)
    ORDER BY FechaGeneracion DESC;
END
GO

CREATE OR ALTER PROCEDURE usp_Entrega_Registrar @IdReporte INT, @NombreRecibe NVARCHAR(150), @DniRecibe CHAR(8), @Relacion NVARCHAR(20) AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRAN;
        DECLARE @IdAtencion INT = (SELECT IdAtencion FROM Reporte WITH (UPDLOCK) WHERE IdReporte = @IdReporte AND Estado = N'Listo para entrega');
        IF @IdAtencion IS NULL
            THROW 50140, N'El reporte no está disponible para entrega.', 1;
        IF NOT EXISTS (SELECT 1 FROM Atencion WHERE IdAtencion = @IdAtencion AND Estado = N'Resultado listo')
            THROW 50141, N'La atención no tiene el resultado listo.', 1;
        IF @Relacion NOT IN (N'Paciente', N'Familiar', N'Representante')
            THROW 50142, N'Seleccione quién recoge el resultado.', 1;
        IF LTRIM(RTRIM(ISNULL(@NombreRecibe, N''))) = N'' OR ISNULL(@DniRecibe, '') LIKE '%[^0-9]%' OR LEN(ISNULL(@DniRecibe, '')) <> 8
            THROW 50143, N'Ingrese el nombre y el DNI (8 dígitos) de quien recoge.', 1;
        DECLARE @DniPaciente CHAR(8) = (SELECT p.Dni FROM Atencion a INNER JOIN Paciente p ON p.IdPaciente = a.IdPaciente WHERE a.IdAtencion = @IdAtencion);
        IF @Relacion = N'Paciente' AND @DniRecibe <> @DniPaciente
            THROW 50144, N'El DNI no coincide con el del paciente. Si lo recoge otra persona, elija Familiar o Representante.', 1;
        IF @Relacion <> N'Paciente' AND @DniRecibe = @DniPaciente
            THROW 50145, N'Ese DNI es del propio paciente: elija Paciente en Quién recoge.', 1;
        INSERT INTO Entrega (IdReporte, NombreRecibe, DniRecibe, Relacion) VALUES (@IdReporte, @NombreRecibe, @DniRecibe, @Relacion);
        UPDATE Reporte SET Estado = N'Entregado' WHERE IdReporte = @IdReporte;
        UPDATE Atencion SET Estado = N'Entregada' WHERE IdAtencion = @IdAtencion;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO
