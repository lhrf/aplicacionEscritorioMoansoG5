namespace CEIBIO.Entidades
{
    public class Muestra
    {
        public int IdMuestra { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public int IdAtencion { get; set; }
        public string NumeroAtencion { get; set; } = string.Empty;
        public string NombrePaciente { get; set; } = string.Empty;
        public string Dni { get; set; } = string.Empty;
        public string Modalidad { get; set; } = string.Empty;
        public DateTime FechaGeneracion { get; set; }
        public DateTime? HoraExtraccion { get; set; }
        public DateTime? FechaRecepcion { get; set; }
        public string? EstadoConservacion { get; set; }
        public int? MinutosCentrifugacion { get; set; }
        public string Estado { get; set; } = EstadoMuestra.Generada;
        public string Examenes { get; set; } = string.Empty;
        public int ExamenesTotal { get; set; }
        public int ExamenesEnviados { get; set; }
        public string Avance => ExamenesEnviados + " de " + ExamenesTotal;
    }

    public class TuboRequerido
    {
        public int IdTubo { get; set; }
        public string Tubo { get; set; } = string.Empty;
        public string ColorTapa { get; set; } = string.Empty;
        public int MinutosCentrifugacion { get; set; }
        public string Examenes { get; set; } = string.Empty;
    }

    public class RechazoMuestra
    {
        public int IdMuestra { get; set; }
        public string Etapa { get; set; } = string.Empty;
        public string Motivo { get; set; } = string.Empty;
        public string? Observacion { get; set; }
    }

    public class Resultado
    {
        public int IdResultado { get; set; }
        public int IdAtencion { get; set; }
        public int IdParametro { get; set; }
        public int IdExamen { get; set; }
        public string NombreExamen { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
        public string Parametro { get; set; } = string.Empty;
        public string? Unidad { get; set; }
        public decimal? MinimoHombre { get; set; }
        public decimal? MaximoHombre { get; set; }
        public decimal? MinimoMujer { get; set; }
        public decimal? MaximoMujer { get; set; }
        public string? ReferenciaTexto { get; set; }
        public int Orden { get; set; }
        public string? Valor { get; set; }
        public bool FueraDeRango { get; set; }
        public string Estado { get; set; } = string.Empty;
        public string? MotivoRepeticion { get; set; }
        public string Sexo { get; set; } = string.Empty;
        public bool EsNumerico => !string.IsNullOrWhiteSpace(Unidad);
        public bool EsMujer => Sexo == "Femenino";
        public decimal? Minimo => EsMujer ? MinimoMujer : MinimoHombre;
        public decimal? Maximo => EsMujer ? MaximoMujer : MaximoHombre;
        public string Referencia => Rango.Texto(Minimo, Maximo, ReferenciaTexto);
        public string FueraTexto => FueraDeRango ? "Sí" : string.Empty;
    }

    public class Reporte
    {
        public int IdReporte { get; set; }
        public int IdAtencion { get; set; }
        public string NumeroAtencion { get; set; } = string.Empty;
        public string NombrePaciente { get; set; } = string.Empty;
        public string Dni { get; set; } = string.Empty;
        public string Contenido { get; set; } = string.Empty;
        public DateTime FechaGeneracion { get; set; }
        public string Estado { get; set; } = EstadoReporte.ListoParaEntrega;
        public string? NumeroComprobante { get; set; }
        public string Examenes { get; set; } = string.Empty;
        public DateTime? FechaEntrega { get; set; }
        public string? NombreRecibe { get; set; }
        public string? Relacion { get; set; }
    }

    public class Entrega
    {
        public int IdReporte { get; set; }
        public string NombreRecibe { get; set; } = string.Empty;
        public string DniRecibe { get; set; } = string.Empty;
        public string Relacion { get; set; } = string.Empty;
    }
}
