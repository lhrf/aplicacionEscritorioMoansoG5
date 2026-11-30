using System.Text;
using CEIBIO.Datos;
using CEIBIO.Entidades;

namespace CEIBIO.Negocio
{
    public class CajaNegocio
    {
        private readonly CajaDatos datos = new();
        private readonly AtencionDatos atenciones = new();
        private readonly MedioPagoDatos medios = new();

        public List<Atencion> ListarPendientes() => atenciones.ListarPorEstado(EstadoAtencion.PendientePago);
        public List<AtencionExamen> ListarDetalle(int idAtencion) => atenciones.ListarExamenes(idAtencion);
        public List<MedioPago> ListarMedios() => medios.ListarHabilitados();
        public Comprobante? ObtenerComprobante(int id) => datos.ObtenerComprobante(id);
        public List<Comprobante> Consultar(DateTime desde, DateTime hasta, string? dni) => datos.ConsultarComprobantes(desde, hasta, Validacion.TextoONulo(dni));
        public List<Comprobante> Recaudacion(DateTime fecha) => datos.Recaudacion(fecha);

        public Respuesta Cobrar(Atencion? a, MedioPago? medio, decimal montoRecibido, string? numeroOperacion) => Respuesta.Intentar(() =>
        {
            if (a == null) return Respuesta.Error("Seleccione la atención que va a cobrar.");
            if (medio == null) return Respuesta.Error("Seleccione el medio de pago.");
            if (!medio.Habilitado) return Respuesta.Error("El medio de pago está inhabilitado.");
            var actual = atenciones.ObtenerPorId(a.IdAtencion);
            if (actual == null || actual.Estado != EstadoAtencion.PendientePago) return Respuesta.Error("La atención ya no está pendiente de pago.");
            decimal? recibido = null;
            numeroOperacion = Validacion.TextoONulo(numeroOperacion);
            if (medio.EsEfectivo)
            {
                if (montoRecibido < actual.Total) return Respuesta.Error("El monto recibido es menor que el total a pagar (S/ " + actual.Total.ToString("0.00") + ").");
                recibido = montoRecibido;
                numeroOperacion = null;
            }
            else if (medio.RequiereOperacion)
            {
                if (numeroOperacion == null) return Respuesta.Error("Ingrese el número de operación que aparece en el comprobante de " + medio.Nombre + ".");
                if (numeroOperacion.Length > 30) return Respuesta.Error("El número de operación es demasiado largo.");
            }
            else numeroOperacion = null;

            int id = datos.Cobrar(actual.IdAtencion, medio.IdMedioPago, recibido, numeroOperacion);
            var c = datos.ObtenerComprobante(id);
            return Respuesta.Ok("Pago registrado. Comprobante " + c?.Numero + ".", id, c?.Numero ?? "");
        });

        public Respuesta Anular(Comprobante? c, string motivo) => Respuesta.Intentar(() =>
        {
            if (c == null) return Respuesta.Error("Seleccione un comprobante.");
            if (c.Estado == EstadoComprobante.Anulado) return Respuesta.Error("El comprobante ya está anulado.");
            if (c.EstadoAtencion != EstadoAtencion.EnEsperaToma && c.EstadoAtencion != EstadoAtencion.VisitaProgramada)
                return Respuesta.Error("No se puede anular: ya se tomó la muestra del paciente. Solo se anula la boleta mientras la atención está En espera de toma o Visita programada.");
            if (Validacion.Vacio(motivo)) return Respuesta.Error("Ingrese el motivo de la anulación.");
            if (Validacion.Excede(motivo, 200)) return Respuesta.Error("El motivo puede tener como máximo 200 caracteres.");
            datos.AnularComprobante(c.IdComprobante, motivo.Trim());
            return Respuesta.Ok("Comprobante " + c.Numero + " anulado. Devuelva el importe al paciente.", c.IdComprobante);
        });

        public static string TextoComprobante(Comprobante c)
        {
            var sb = new StringBuilder();
            sb.AppendLine("LABORATORIO CLÍNICO CEIBIO S.A.C.");
            sb.AppendLine("Jr. Santo Toribio N° 1339 - Rioja, San Martín");
            sb.AppendLine("BOLETA DE VENTA ELECTRÓNICA");
            sb.AppendLine("N.° " + c.Numero + (c.Estado == EstadoComprobante.Anulado ? "   (ANULADA)" : ""));
            sb.AppendLine(new string('-', 48));
            sb.AppendLine("Fecha    : " + c.Fecha.ToString("dd/MM/yyyy HH:mm"));
            sb.AppendLine("Paciente : " + c.NombrePaciente);
            sb.AppendLine("DNI      : " + c.Dni);
            sb.AppendLine("Atención : " + c.NumeroAtencion + " (" + c.Modalidad + ")");
            sb.AppendLine(new string('-', 48));
            foreach (var d in c.Detalle)
                sb.AppendLine(Recortar(d.NombreExamen, 36).PadRight(37) + d.Tarifa.ToString("0.00").PadLeft(11));
            sb.AppendLine(new string('-', 48));
            sb.AppendLine("Subtotal".PadRight(37) + c.Subtotal.ToString("0.00").PadLeft(11));
            if (c.Descuento > 0) sb.AppendLine(("Descuento " + (c.Convenio ?? "")).PadRight(37).Substring(0, 37) + ("-" + c.Descuento.ToString("0.00")).PadLeft(11));
            sb.AppendLine("TOTAL S/".PadRight(37) + c.Total.ToString("0.00").PadLeft(11));
            sb.AppendLine("Medio de pago: " + c.MedioPago + (c.NumeroOperacion != null ? " - Op. " + c.NumeroOperacion : ""));
            if (c.MontoRecibido.HasValue) sb.AppendLine("Recibido: S/ " + c.MontoRecibido.Value.ToString("0.00") + "   Vuelto: S/ " + (c.Vuelto ?? 0).ToString("0.00"));
            sb.AppendLine();
            sb.AppendLine("Conserve esta boleta: la necesitará para recoger sus resultados.");
            if (c.NumeroTurno.HasValue && c.Modalidad == Modalidad.EnSede)
            {
                sb.AppendLine();
                sb.AppendLine(new string('=', 48));
                sb.AppendLine("TICKET DE TURNO");
                sb.AppendLine("TURNO N.° " + c.NumeroTurno.Value.ToString("000"));
                sb.AppendLine("Paciente: " + c.NombrePaciente);
                sb.AppendLine("Espere su llamado en la sala de toma de muestras.");
                sb.AppendLine(new string('=', 48));
            }
            else if (c.Modalidad == Modalidad.ADomicilio)
            {
                sb.AppendLine("Un técnico lo visitará en la fecha programada para tomar la muestra.");
            }
            return sb.ToString();
        }

        public static string TextoRecaudacion(DateTime fecha, List<Comprobante> lista)
        {
            var emitidos = lista.Where(c => c.Estado == EstadoComprobante.Emitido).ToList();
            var sb = new StringBuilder();
            sb.AppendLine("LABORATORIO CLÍNICO CEIBIO S.A.C.");
            sb.AppendLine("RECAUDACIÓN DEL DÍA " + fecha.ToString("dd/MM/yyyy"));
            sb.AppendLine(new string('-', 72));
            sb.AppendLine("Comprobante".PadRight(14) + "Paciente".PadRight(30) + "Medio".PadRight(15) + "Importe".PadLeft(10) + "  Estado");
            foreach (var c in lista)
                sb.AppendLine(c.Numero.PadRight(14) + Recortar(c.NombrePaciente, 29).PadRight(30) + Recortar(c.MedioPago, 14).PadRight(15) +
                              c.Total.ToString("0.00").PadLeft(10) + "  " + c.Estado);
            sb.AppendLine(new string('-', 72));
            foreach (var g in emitidos.GroupBy(c => c.MedioPago))
                sb.AppendLine(("Total " + g.Key).PadRight(59) + g.Sum(c => c.Total).ToString("0.00").PadLeft(10));
            sb.AppendLine(("TOTAL DEL DÍA (" + emitidos.Count + " comprobantes)").PadRight(59) + emitidos.Sum(c => c.Total).ToString("0.00").PadLeft(10));
            return sb.ToString();
        }

        private static string Recortar(string? texto, int largo)
        {
            texto ??= "";
            return texto.Length <= largo ? texto : texto.Substring(0, largo);
        }
    }
}
