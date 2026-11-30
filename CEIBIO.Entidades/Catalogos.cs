namespace CEIBIO.Entidades
{
    public class Tubo
    {
        public int IdTubo { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string ColorTapa { get; set; } = string.Empty;
        public string? Aditivo { get; set; }
        public int MinutosCentrifugacion { get; set; }
        public bool Habilitado { get; set; } = true;
        public string Descripcion => Nombre + " (" + ColorTapa + ")";
        public string EstadoTexto => Habilitado ? "Habilitado" : "Inhabilitado";
        public override string ToString() => Descripcion;
    }

    public class Examen
    {
        public int IdExamen { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
        public string TipoMuestra { get; set; } = string.Empty;
        public decimal Tarifa { get; set; }
        public int HorasAyuno { get; set; }
        public string? Indicaciones { get; set; }
        public bool Habilitado { get; set; } = true;
        public string Tubos { get; set; } = string.Empty;
        public string Equipos { get; set; } = string.Empty;
        public int Parametros { get; set; }
        public List<int> IdTubos { get; set; } = new();
        public List<int> IdEquipos { get; set; } = new();
        public string EstadoTexto => Habilitado ? "Habilitado" : "Inhabilitado";
        public string AyunoTexto => HorasAyuno > 0 ? HorasAyuno + " horas" : "No requiere";
        public override string ToString() => Codigo + " - " + Nombre;
    }

    public class Parametro
    {
        public int IdParametro { get; set; }
        public int IdExamen { get; set; }
        public string NombreExamen { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string? Unidad { get; set; }
        public decimal? MinimoHombre { get; set; }
        public decimal? MaximoHombre { get; set; }
        public decimal? MinimoMujer { get; set; }
        public decimal? MaximoMujer { get; set; }
        public string? ReferenciaTexto { get; set; }
        public int Orden { get; set; } = 1;
        public bool Habilitado { get; set; } = true;
        public bool EsNumerico => !string.IsNullOrWhiteSpace(Unidad);
        public string EstadoTexto => Habilitado ? "Habilitado" : "Inhabilitado";
        public string ReferenciaHombre => Rango.Texto(MinimoHombre, MaximoHombre, ReferenciaTexto);
        public string ReferenciaMujer => Rango.Texto(MinimoMujer, MaximoMujer, ReferenciaTexto);
    }

    public static class Rango
    {
        public static string Numero(decimal v) => v.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);

        public static string Texto(decimal? minimo, decimal? maximo, string? texto)
        {
            if (minimo.HasValue && maximo.HasValue) return Numero(minimo.Value) + " - " + Numero(maximo.Value);
            if (maximo.HasValue) return "≤ " + Numero(maximo.Value);
            if (minimo.HasValue) return "≥ " + Numero(minimo.Value);
            return texto ?? string.Empty;
        }

        public static bool Fuera(decimal valor, decimal? minimo, decimal? maximo) =>
            (minimo.HasValue && valor < minimo.Value) || (maximo.HasValue && valor > maximo.Value);
    }

    public class Convenio
    {
        public int IdConvenio { get; set; }
        public string Institucion { get; set; } = string.Empty;
        public decimal PorcentajeDescuento { get; set; }
        public DateTime FechaInicio { get; set; } = DateTime.Today;
        public DateTime FechaFin { get; set; } = DateTime.Today.AddYears(1);
        public bool Habilitado { get; set; } = true;
        public bool VigenteEn(DateTime fecha) => Habilitado && fecha.Date >= FechaInicio.Date && fecha.Date <= FechaFin.Date;
        public string EstadoTexto => !Habilitado ? "Inhabilitado" : VigenteEn(DateTime.Today) ? "Vigente" : "No vigente";
        public string Descripcion => IdConvenio == 0 ? Institucion : Institucion + " (" + PorcentajeDescuento.ToString("0.##") + " %)";
        public override string ToString() => Descripcion;
    }

    public class MedioPago
    {
        public int IdMedioPago { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public bool RequiereOperacion { get; set; }
        public bool Habilitado { get; set; } = true;
        public bool EsEfectivo => string.Equals(Nombre, "Efectivo", StringComparison.OrdinalIgnoreCase);
        public string EstadoTexto => Habilitado ? "Habilitado" : "Inhabilitado";
        public override string ToString() => Nombre;
    }

    public class Equipo
    {
        public int IdEquipo { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string? Marca { get; set; }
        public string? Modelo { get; set; }
        public bool Habilitado { get; set; } = true;
        public string EstadoTexto => Habilitado ? "Habilitado" : "Inhabilitado";
        public override string ToString() => Nombre;
    }
}
