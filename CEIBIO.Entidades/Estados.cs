namespace CEIBIO.Entidades
{
    public static class EstadoAtencion
    {
        public const string PendientePago = "Pendiente de pago";
        public const string EnEsperaToma = "En espera de toma";
        public const string VisitaProgramada = "Visita programada";
        public const string MuestraTomada = "Muestra tomada";
        public const string EnAnalisis = "En análisis";
        public const string PendienteValidacion = "Pendiente de validación";
        public const string ResultadoListo = "Resultado listo";
        public const string Entregada = "Entregada";
        public const string Anulada = "Anulada";

        public static readonly string[] Todos =
        {
            PendientePago, EnEsperaToma, VisitaProgramada, MuestraTomada, EnAnalisis,
            PendienteValidacion, ResultadoListo, Entregada, Anulada
        };
    }

    public static class Modalidad
    {
        public const string EnSede = "En sede";
        public const string ADomicilio = "A domicilio";
    }

    public static class EstadoVisita
    {
        public const string Programada = "Programada";
        public const string PorReprogramar = "Por reprogramar";
        public const string Realizada = "Realizada";

        public static readonly string[] Todos = { Programada, PorReprogramar, Realizada };
    }

    public static class EstadoMuestra
    {
        public const string Generada = "Generada";
        public const string Tomada = "Tomada";
        public const string Recibida = "Recibida";
        public const string Rechazada = "Rechazada";
    }

    public static class EstadoExamen
    {
        public const string Pendiente = "Pendiente";
        public const string Enviado = "Enviado";
        public const string Aprobado = "Aprobado";
    }

    public static class EstadoResultado
    {
        public const string Registrado = "Registrado";
        public const string Enviado = "Enviado";
        public const string Repetir = "Repetir";
        public const string Aprobado = "Aprobado";
    }

    public static class EstadoComprobante
    {
        public const string Emitido = "Emitido";
        public const string Anulado = "Anulado";
    }

    public static class EstadoReporte
    {
        public const string ListoParaEntrega = "Listo para entrega";
        public const string Entregado = "Entregado";

        public static readonly string[] Todos = { ListoParaEntrega, Entregado };
    }

    public static class Catalogo
    {
        public static readonly string[] Sexos = { "Femenino", "Masculino" };
        public static readonly string[] Relaciones = { "Paciente", "Familiar", "Representante" };
        public static readonly string[] Conservacion = { "Adecuado", "No adecuado" };
        public static readonly string[] MotivosRechazoToma = { "Hemólisis", "Volumen insuficiente", "Coagulada", "Tubo mal rotulado", "Otro" };
        public static readonly string[] MotivosRechazoLaboratorio = { "Hemólisis", "Muestra coagulada", "Volumen insuficiente", "Recipiente roto o derramado", "Código ilegible", "Otro" };
        public static readonly string[] TiposMuestra = { "Sangre", "Orina", "Heces", "Secreción", "Semen", "Raspado de piel", "Hisopado perianal" };
        public static readonly string[] Areas =
        {
            "Hematología", "Bioquímica", "Inmunología", "Microbiología", "Cultivos", "Uroanálisis",
            "Parasitología", "Perfiles", "Hormonas", "Marcadores tumorales", "Marcadores cardíacos", "Otros análisis"
        };
    }
}
