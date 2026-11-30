namespace CEIBIO.Entidades
{
    public class Comprobante
    {
        public int IdComprobante { get; set; }
        public string Numero { get; set; } = string.Empty;
        public int IdAtencion { get; set; }
        public string NumeroAtencion { get; set; } = string.Empty;
        public string NombrePaciente { get; set; } = string.Empty;
        public string Dni { get; set; } = string.Empty;
        public string Modalidad { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Descuento { get; set; }
        public decimal Total { get; set; }
        public string Estado { get; set; } = EstadoComprobante.Emitido;
        public string? MotivoAnulacion { get; set; }
        public string MedioPago { get; set; } = string.Empty;
        public decimal? MontoRecibido { get; set; }
        public decimal? Vuelto { get; set; }
        public string? NumeroOperacion { get; set; }
        public int? NumeroTurno { get; set; }
        public string? Convenio { get; set; }
        public string EstadoAtencion { get; set; } = string.Empty;
        public List<AtencionExamen> Detalle { get; set; } = new();
    }
}
