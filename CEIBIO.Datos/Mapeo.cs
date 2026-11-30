using CEIBIO.Entidades;
using Microsoft.Data.SqlClient;

namespace CEIBIO.Datos
{
    internal static class Mapeo
    {
        public static Paciente MapearPaciente(SqlDataReader r) => new Paciente
        {
            IdPaciente = Leer.Entero(r, "IdPaciente"),
            Dni = Leer.Texto(r, "Dni"),
            Nombres = Leer.Texto(r, "Nombres"),
            Apellidos = Leer.Texto(r, "Apellidos"),
            FechaNacimiento = Leer.Fecha(r, "FechaNacimiento"),
            Sexo = Leer.Texto(r, "Sexo"),
            Direccion = Leer.TextoNulo(r, "Direccion"),
            Telefono = Leer.TextoNulo(r, "Telefono"),
            FechaRegistro = Leer.Fecha(r, "FechaRegistro"),
            Habilitado = Leer.Booleano(r, "Habilitado")
        };

        public static Tubo MapearTubo(SqlDataReader r) => new Tubo
        {
            IdTubo = Leer.Entero(r, "IdTubo"),
            Nombre = Leer.Texto(r, "Nombre"),
            ColorTapa = Leer.Texto(r, "ColorTapa"),
            Aditivo = Leer.TextoNulo(r, "Aditivo"),
            MinutosCentrifugacion = Leer.Entero(r, "MinutosCentrifugacion"),
            Habilitado = Leer.Booleano(r, "Habilitado")
        };

        public static Examen MapearExamen(SqlDataReader r) => new Examen
        {
            IdExamen = Leer.Entero(r, "IdExamen"),
            Codigo = Leer.Texto(r, "Codigo"),
            Nombre = Leer.Texto(r, "Nombre"),
            Area = Leer.Texto(r, "Area"),
            TipoMuestra = Leer.Texto(r, "TipoMuestra"),
            Tarifa = Leer.Decimal(r, "Tarifa"),
            HorasAyuno = Leer.Entero(r, "HorasAyuno"),
            Indicaciones = Leer.TextoNulo(r, "Indicaciones"),
            Habilitado = Leer.Booleano(r, "Habilitado"),
            Tubos = Leer.Texto(r, "Tubos"),
            Equipos = Leer.Texto(r, "Equipos"),
            Parametros = Leer.Entero(r, "Parametros")
        };

        public static Parametro MapearParametro(SqlDataReader r) => new Parametro
        {
            IdParametro = Leer.Entero(r, "IdParametro"),
            IdExamen = Leer.Entero(r, "IdExamen"),
            NombreExamen = Leer.Texto(r, "NombreExamen"),
            Nombre = Leer.Texto(r, "Nombre"),
            Unidad = Leer.TextoNulo(r, "Unidad"),
            MinimoHombre = Leer.DecimalNulo(r, "MinimoHombre"),
            MaximoHombre = Leer.DecimalNulo(r, "MaximoHombre"),
            MinimoMujer = Leer.DecimalNulo(r, "MinimoMujer"),
            MaximoMujer = Leer.DecimalNulo(r, "MaximoMujer"),
            ReferenciaTexto = Leer.TextoNulo(r, "ReferenciaTexto"),
            Orden = Leer.Entero(r, "Orden"),
            Habilitado = Leer.Booleano(r, "Habilitado")
        };

        public static Convenio MapearConvenio(SqlDataReader r) => new Convenio
        {
            IdConvenio = Leer.Entero(r, "IdConvenio"),
            Institucion = Leer.Texto(r, "Institucion"),
            PorcentajeDescuento = Leer.Decimal(r, "PorcentajeDescuento"),
            FechaInicio = Leer.Fecha(r, "FechaInicio"),
            FechaFin = Leer.Fecha(r, "FechaFin"),
            Habilitado = Leer.Booleano(r, "Habilitado")
        };

        public static MedioPago MapearMedioPago(SqlDataReader r) => new MedioPago
        {
            IdMedioPago = Leer.Entero(r, "IdMedioPago"),
            Nombre = Leer.Texto(r, "Nombre"),
            RequiereOperacion = Leer.Booleano(r, "RequiereOperacion"),
            Habilitado = Leer.Booleano(r, "Habilitado")
        };

        public static Equipo MapearEquipo(SqlDataReader r) => new Equipo
        {
            IdEquipo = Leer.Entero(r, "IdEquipo"),
            Codigo = Leer.Texto(r, "Codigo"),
            Nombre = Leer.Texto(r, "Nombre"),
            Marca = Leer.TextoNulo(r, "Marca"),
            Modelo = Leer.TextoNulo(r, "Modelo"),
            Habilitado = Leer.Booleano(r, "Habilitado")
        };

        public static Atencion MapearAtencion(SqlDataReader r) => new Atencion
        {
            IdAtencion = Leer.Entero(r, "IdAtencion"),
            NumeroAtencion = Leer.Texto(r, "NumeroAtencion"),
            IdPaciente = Leer.Entero(r, "IdPaciente"),
            Dni = Leer.Texto(r, "Dni"),
            NombrePaciente = Leer.Texto(r, "NombrePaciente"),
            Sexo = Leer.Texto(r, "Sexo"),
            FechaNacimiento = Leer.Fecha(r, "FechaNacimiento"),
            FechaRegistro = Leer.Fecha(r, "FechaRegistro"),
            Modalidad = Leer.Texto(r, "Modalidad"),
            IdConvenio = Leer.EnteroNulo(r, "IdConvenio"),
            Convenio = Leer.TextoNulo(r, "Convenio"),
            Subtotal = Leer.Decimal(r, "Subtotal"),
            Descuento = Leer.Decimal(r, "Descuento"),
            Total = Leer.Decimal(r, "Total"),
            HorasAyuno = Leer.EnteroNulo(r, "HorasAyuno"),
            Medicamentos = Leer.TextoNulo(r, "Medicamentos"),
            Estado = Leer.Texto(r, "Estado"),
            NumeroTurno = Leer.EnteroNulo(r, "NumeroTurno"),
            FechaTurno = Leer.FechaNula(r, "FechaTurno"),
            MotivoAnulacion = Leer.TextoNulo(r, "MotivoAnulacion"),
            Examenes = Leer.Texto(r, "Examenes")
        };

        public static AtencionExamen MapearAtencionExamen(SqlDataReader r) => new AtencionExamen
        {
            IdAtencion = Leer.Entero(r, "IdAtencion"),
            IdExamen = Leer.Entero(r, "IdExamen"),
            Codigo = Leer.Texto(r, "Codigo"),
            NombreExamen = Leer.Texto(r, "NombreExamen"),
            Area = Leer.Texto(r, "Area"),
            Tarifa = Leer.Decimal(r, "Tarifa"),
            Estado = Leer.Texto(r, "Estado"),
            IdEquipo = Leer.EnteroNulo(r, "IdEquipo"),
            Equipo = Leer.TextoNulo(r, "Equipo"),
            Observacion = Leer.TextoNulo(r, "Observacion")
        };

        public static VisitaDomiciliaria MapearVisita(SqlDataReader r) => new VisitaDomiciliaria
        {
            IdVisita = Leer.Entero(r, "IdVisita"),
            IdAtencion = Leer.Entero(r, "IdAtencion"),
            NumeroAtencion = Leer.Texto(r, "NumeroAtencion"),
            NombrePaciente = Leer.Texto(r, "NombrePaciente"),
            Dni = Leer.Texto(r, "Dni"),
            Direccion = Leer.Texto(r, "Direccion"),
            Referencia = Leer.TextoNulo(r, "Referencia"),
            Telefono = Leer.Texto(r, "Telefono"),
            FechaProgramada = Leer.Fecha(r, "FechaProgramada"),
            Estado = Leer.Texto(r, "Estado"),
            Motivo = Leer.TextoNulo(r, "Motivo"),
            EstadoAtencion = Leer.Texto(r, "EstadoAtencion"),
            Examenes = Leer.Texto(r, "Examenes")
        };

        public static Comprobante MapearComprobante(SqlDataReader r) => new Comprobante
        {
            IdComprobante = Leer.Entero(r, "IdComprobante"),
            Numero = Leer.Texto(r, "Numero"),
            IdAtencion = Leer.Entero(r, "IdAtencion"),
            NumeroAtencion = Leer.Texto(r, "NumeroAtencion"),
            NombrePaciente = Leer.Texto(r, "NombrePaciente"),
            Dni = Leer.Texto(r, "Dni"),
            Modalidad = Leer.Texto(r, "Modalidad"),
            Fecha = Leer.Fecha(r, "Fecha"),
            Subtotal = Leer.Decimal(r, "Subtotal"),
            Descuento = Leer.Decimal(r, "Descuento"),
            Total = Leer.Decimal(r, "Total"),
            Estado = Leer.Texto(r, "Estado"),
            MotivoAnulacion = Leer.TextoNulo(r, "MotivoAnulacion"),
            MedioPago = Leer.Texto(r, "MedioPago"),
            MontoRecibido = Leer.DecimalNulo(r, "MontoRecibido"),
            Vuelto = Leer.DecimalNulo(r, "Vuelto"),
            NumeroOperacion = Leer.TextoNulo(r, "NumeroOperacion"),
            NumeroTurno = Leer.EnteroNulo(r, "NumeroTurno"),
            Convenio = Leer.TextoNulo(r, "Convenio"),
            EstadoAtencion = Leer.Texto(r, "EstadoAtencion")
        };

        public static Muestra MapearMuestra(SqlDataReader r) => new Muestra
        {
            IdMuestra = Leer.Entero(r, "IdMuestra"),
            Codigo = Leer.Texto(r, "Codigo"),
            IdAtencion = Leer.Entero(r, "IdAtencion"),
            NumeroAtencion = Leer.Texto(r, "NumeroAtencion"),
            NombrePaciente = Leer.Texto(r, "NombrePaciente"),
            Dni = Leer.Texto(r, "Dni"),
            Modalidad = Leer.Texto(r, "Modalidad"),
            FechaGeneracion = Leer.Fecha(r, "FechaGeneracion"),
            HoraExtraccion = Leer.FechaNula(r, "HoraExtraccion"),
            FechaRecepcion = Leer.FechaNula(r, "FechaRecepcion"),
            EstadoConservacion = Leer.TextoNulo(r, "EstadoConservacion"),
            MinutosCentrifugacion = Leer.EnteroNulo(r, "MinutosCentrifugacion"),
            Estado = Leer.Texto(r, "Estado"),
            Examenes = Leer.Texto(r, "Examenes"),
            ExamenesTotal = Leer.Entero(r, "ExamenesTotal"),
            ExamenesEnviados = Leer.Entero(r, "ExamenesEnviados")
        };

        public static TuboRequerido MapearTuboRequerido(SqlDataReader r) => new TuboRequerido
        {
            IdTubo = Leer.Entero(r, "IdTubo"),
            Tubo = Leer.Texto(r, "Tubo"),
            ColorTapa = Leer.Texto(r, "ColorTapa"),
            MinutosCentrifugacion = Leer.Entero(r, "MinutosCentrifugacion"),
            Examenes = Leer.Texto(r, "Examenes")
        };

        public static Resultado MapearResultado(SqlDataReader r) => new Resultado
        {
            IdResultado = Leer.Entero(r, "IdResultado"),
            IdAtencion = Leer.Entero(r, "IdAtencion"),
            IdParametro = Leer.Entero(r, "IdParametro"),
            IdExamen = Leer.Entero(r, "IdExamen"),
            NombreExamen = Leer.Texto(r, "NombreExamen"),
            Area = Leer.Texto(r, "Area"),
            Parametro = Leer.Texto(r, "Parametro"),
            Unidad = Leer.TextoNulo(r, "Unidad"),
            MinimoHombre = Leer.DecimalNulo(r, "MinimoHombre"),
            MaximoHombre = Leer.DecimalNulo(r, "MaximoHombre"),
            MinimoMujer = Leer.DecimalNulo(r, "MinimoMujer"),
            MaximoMujer = Leer.DecimalNulo(r, "MaximoMujer"),
            ReferenciaTexto = Leer.TextoNulo(r, "ReferenciaTexto"),
            Orden = Leer.Entero(r, "Orden"),
            Valor = Leer.TextoNulo(r, "Valor"),
            FueraDeRango = Leer.Booleano(r, "FueraDeRango"),
            Estado = Leer.Texto(r, "Estado"),
            MotivoRepeticion = Leer.TextoNulo(r, "MotivoRepeticion"),
            Sexo = Leer.Texto(r, "Sexo")
        };

        public static Reporte MapearReporte(SqlDataReader r) => new Reporte
        {
            IdReporte = Leer.Entero(r, "IdReporte"),
            IdAtencion = Leer.Entero(r, "IdAtencion"),
            NumeroAtencion = Leer.Texto(r, "NumeroAtencion"),
            NombrePaciente = Leer.Texto(r, "NombrePaciente"),
            Dni = Leer.Texto(r, "Dni"),
            Contenido = Leer.Texto(r, "Contenido"),
            FechaGeneracion = Leer.Fecha(r, "FechaGeneracion"),
            Estado = Leer.Texto(r, "Estado"),
            NumeroComprobante = Leer.TextoNulo(r, "NumeroComprobante"),
            Examenes = Leer.Texto(r, "Examenes"),
            FechaEntrega = Leer.FechaNula(r, "FechaEntrega"),
            NombreRecibe = Leer.TextoNulo(r, "NombreRecibe"),
            Relacion = Leer.TextoNulo(r, "Relacion")
        };
    }
}
