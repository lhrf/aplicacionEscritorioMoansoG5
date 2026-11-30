namespace CEIBIO.Entidades
{
    public class Paciente
    {
        public int IdPaciente { get; set; }
        public string Dni { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; } = DateTime.Today.AddYears(-30);
        public string Sexo { get; set; } = string.Empty;
        public string? Direccion { get; set; }
        public string? Telefono { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool Habilitado { get; set; } = true;
        public string NombreCompleto => Apellidos + ", " + Nombres;
        public string EstadoTexto => Habilitado ? "Habilitado" : "Inhabilitado";
        public int Edad => EdadEn(DateTime.Today);

        public int EdadEn(DateTime fecha)
        {
            int edad = fecha.Year - FechaNacimiento.Year;
            if (fecha.Date < FechaNacimiento.Date.AddYears(edad)) edad--;
            return Math.Max(0, edad);
        }
    }

    public class Atencion
    {
        public int IdAtencion { get; set; }
        public string NumeroAtencion { get; set; } = string.Empty;
        public int IdPaciente { get; set; }
        public string Dni { get; set; } = string.Empty;
        public string NombrePaciente { get; set; } = string.Empty;
        public string Sexo { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string Modalidad { get; set; } = Entidades.Modalidad.EnSede;
        public int? IdConvenio { get; set; }
        public string? Convenio { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Descuento { get; set; }
        public decimal Total { get; set; }
        public int? HorasAyuno { get; set; }
        public string? Medicamentos { get; set; }
        public string Estado { get; set; } = EstadoAtencion.PendientePago;
        public int? NumeroTurno { get; set; }
        public DateTime? FechaTurno { get; set; }
        public string? MotivoAnulacion { get; set; }
        public string Examenes { get; set; } = string.Empty;
        public string TurnoTexto => NumeroTurno.HasValue ? NumeroTurno.Value.ToString("000") : string.Empty;
        public bool EsDomicilio => Modalidad == Entidades.Modalidad.ADomicilio;
    }

    public class AtencionExamen
    {
        public int IdAtencion { get; set; }
        public int IdExamen { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string NombreExamen { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
        public decimal Tarifa { get; set; }
        public string Estado { get; set; } = EstadoExamen.Pendiente;
        public int? IdEquipo { get; set; }
        public string? Equipo { get; set; }
        public string? Observacion { get; set; }
        public override string ToString() => NombreExamen + " (" + Estado + ")";
    }

    public class VisitaDomiciliaria
    {
        public int IdVisita { get; set; }
        public int IdAtencion { get; set; }
        public string NumeroAtencion { get; set; } = string.Empty;
        public string NombrePaciente { get; set; } = string.Empty;
        public string Dni { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string? Referencia { get; set; }
        public string Telefono { get; set; } = string.Empty;
        public DateTime FechaProgramada { get; set; } = DateTime.Today;
        public string Estado { get; set; } = EstadoVisita.Programada;
        public string? Motivo { get; set; }
        public string EstadoAtencion { get; set; } = string.Empty;
        public string Examenes { get; set; } = string.Empty;
    }
}
