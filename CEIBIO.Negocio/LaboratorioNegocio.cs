using System.Globalization;
using System.Text;
using System.Text.Json;
using CEIBIO.Datos;
using CEIBIO.Entidades;

namespace CEIBIO.Negocio
{
    public class MuestraNegocio
    {
        private readonly MuestraDatos datos = new();
        private readonly VisitaDatos visitas = new();
        private readonly AtencionDatos atenciones = new();

        public List<Atencion> ColaSede() => datos.ColaSede();
        public List<VisitaDomiciliaria> VisitasPendientes() => visitas.ListarDelDia(DateTime.Today);
        public List<TuboRequerido> ListarTubos(int idAtencion) => datos.ListarTubos(idAtencion);
        public Muestra? ObtenerActual(int idAtencion) => datos.ObtenerActual(idAtencion);
        public Atencion? ObtenerAtencion(int idAtencion) => atenciones.ObtenerPorId(idAtencion);
        public List<Muestra> ListarPorRecibir() => datos.ListarPorRecibir();
        public List<Muestra> ListarEnAnalisis() => datos.ListarEnAnalisis();

        public Muestra? BuscarPorCodigo(string codigo)
        {
            if (Validacion.Vacio(codigo)) return null;
            string c = codigo.Trim().ToUpperInvariant();
            if (int.TryParse(c, out int n)) c = "M-" + n.ToString("000000");
            return datos.BuscarPorCodigo(c);
        }

        public Respuesta Iniciar(int idAtencion) => Respuesta.Intentar(() =>
        {
            var a = atenciones.ObtenerPorId(idAtencion);
            if (a == null) return Respuesta.Error("Seleccione al paciente.");
            if (a.Estado != EstadoAtencion.EnEsperaToma && a.Estado != EstadoAtencion.VisitaProgramada)
                return Respuesta.Error("La atención no está esperando la toma de muestra.");
            int id = datos.Iniciar(idAtencion);
            var m = datos.ObtenerPorId(id);
            return Respuesta.Ok("Muestra " + m?.Codigo + " generada. Imprima las etiquetas y rotule los tubos.", id, m?.Codigo ?? "");
        });

        public Respuesta RechazarEnToma(Muestra? m, string motivo, string? observacion) => Respuesta.Intentar(() =>
        {
            if (m == null) return Respuesta.Error("Primero inicie la toma para generar el código de la muestra.");
            if (m.Estado != EstadoMuestra.Generada) return Respuesta.Error("La toma ya fue confirmada.");
            if (!Catalogo.MotivosRechazoToma.Contains(motivo)) return Respuesta.Error("Seleccione el motivo del rechazo.");
            observacion = Validacion.TextoONulo(observacion);
            if (motivo == "Otro" && observacion == null) return Respuesta.Error("Describa el motivo en la observación.");
            datos.RegistrarRechazo(new RechazoMuestra { IdMuestra = m.IdMuestra, Etapa = "Toma", Motivo = motivo, Observacion = observacion });
            return Respuesta.Ok("Rechazo registrado. Vuelva a extraer la muestra en un tubo nuevo con la misma etiqueta.", m.IdMuestra);
        });

        public Respuesta ConfirmarToma(Muestra? m, DateTime horaExtraccion) => Respuesta.Intentar(() =>
        {
            if (m == null) return Respuesta.Error("Primero inicie la toma para generar el código de la muestra.");
            if (m.Estado != EstadoMuestra.Generada) return Respuesta.Error("La toma ya fue confirmada.");
            if (horaExtraccion > DateTime.Now.AddMinutes(1)) return Respuesta.Error("La hora de extracción no puede ser posterior a la hora actual.");
            if (horaExtraccion < m.FechaGeneracion.AddMinutes(-1)) return Respuesta.Error("La hora de extracción no puede ser anterior al inicio de la toma.");
            datos.ConfirmarToma(m.IdMuestra, horaExtraccion);
            return Respuesta.Ok("Toma de la muestra " + m.Codigo + " registrada. Envíe los tubos al laboratorio.", m.IdMuestra);
        });

        public Respuesta VisitaNoRealizada(VisitaDomiciliaria? v, string motivo) => Respuesta.Intentar(() =>
        {
            if (v == null) return Respuesta.Error("Seleccione una visita.");
            if (v.Estado != EstadoVisita.Programada || v.EstadoAtencion != EstadoAtencion.VisitaProgramada)
                return Respuesta.Error("Solo se puede marcar como no realizada una visita programada y pagada.");
            var actual = datos.ObtenerActual(v.IdAtencion);
            if (actual != null && actual.Estado != EstadoMuestra.Generada) return Respuesta.Error("La muestra de esta visita ya fue tomada.");
            if (Validacion.Vacio(motivo)) return Respuesta.Error("Ingrese por qué no se realizó la visita.");
            if (Validacion.Excede(motivo, 200)) return Respuesta.Error("El motivo puede tener como máximo 200 caracteres.");
            visitas.MarcarNoRealizada(v.IdVisita, motivo.Trim());
            return Respuesta.Ok("Visita marcada como no realizada. El Asesor de Admisión debe reprogramarla.", v.IdVisita);
        });

        public Respuesta Recibir(Muestra? m, string conservacion, int minutos) => Respuesta.Intentar(() =>
        {
            if (m == null) return Respuesta.Error("Busque la muestra por su código.");
            if (m.Estado != EstadoMuestra.Tomada) return Respuesta.Error("La muestra no está pendiente de recepción (estado: " + m.Estado + ").");
            if (conservacion != "Adecuado") return Respuesta.Error("Si la muestra no está en condiciones adecuadas, use Rechazar muestra.");
            if (minutos < 0 || minutos > 60) return Respuesta.Error("Los minutos de centrifugación deben estar entre 0 y 60.");
            datos.Recibir(m.IdMuestra, conservacion, minutos == 0 ? null : minutos);
            return Respuesta.Ok("Muestra " + m.Codigo + " recibida. Ya puede registrar sus resultados.", m.IdMuestra);
        });

        public Respuesta RechazarEnLaboratorio(Muestra? m, string motivo, string? observacion) => Respuesta.Intentar(() =>
        {
            if (m == null) return Respuesta.Error("Busque la muestra por su código.");
            if (m.Estado != EstadoMuestra.Tomada && m.Estado != EstadoMuestra.Recibida) return Respuesta.Error("La muestra no se puede rechazar en su estado actual.");
            if (!Catalogo.MotivosRechazoLaboratorio.Contains(motivo)) return Respuesta.Error("Seleccione el motivo del rechazo.");
            observacion = Validacion.TextoONulo(observacion);
            if (motivo == "Otro" && observacion == null) return Respuesta.Error("Describa el motivo en la observación.");
            datos.RechazarEnLaboratorio(new RechazoMuestra { IdMuestra = m.IdMuestra, Etapa = "Laboratorio", Motivo = motivo, Observacion = observacion });
            string siguiente = m.Modalidad == Modalidad.ADomicilio
                ? "La visita queda por reprogramar para tomar una nueva muestra."
                : "El paciente vuelve a la cola de toma de muestras.";
            return Respuesta.Ok("Muestra " + m.Codigo + " rechazada. " + siguiente, m.IdMuestra);
        });

        public static string TextoEtiquetas(Muestra m, IEnumerable<TuboRequerido> tubos)
        {
            var sb = new StringBuilder();
            foreach (var t in tubos)
            {
                sb.AppendLine("+" + new string('-', 44) + "+");
                sb.AppendLine("| " + m.Codigo.PadRight(43) + "|");
                sb.AppendLine("| " + Recortar(m.NombrePaciente, 43).PadRight(43) + "|");
                sb.AppendLine("| " + Recortar(t.Tubo + " - tapa " + t.ColorTapa, 43).PadRight(43) + "|");
                sb.AppendLine("| " + Recortar(t.Examenes, 43).PadRight(43) + "|");
                sb.AppendLine("| " + DateTime.Now.ToString("dd/MM/yyyy HH:mm").PadRight(43) + "|");
                sb.AppendLine("+" + new string('-', 44) + "+");
                sb.AppendLine();
            }
            return sb.ToString();
        }

        private static string Recortar(string texto, int largo) => texto.Length <= largo ? texto : texto.Substring(0, largo);
    }

    public class ResultadoNegocio
    {
        private readonly ResultadoDatos datos = new();
        private readonly AtencionDatos atenciones = new();
        private readonly EquipoDatos equipos = new();

        public List<AtencionExamen> ListarExamenes(int idAtencion) => atenciones.ListarExamenes(idAtencion);
        public List<Equipo> ListarEquipos(int idExamen) => equipos.ListarPorExamen(idExamen);
        public List<Resultado> ListarParaRegistro(int idAtencion, int idExamen) => datos.ListarParaRegistro(idAtencion, idExamen);
        public List<Resultado> ListarPorAtencion(int idAtencion) => datos.ListarPorAtencion(idAtencion);
        public List<Atencion> ListarPendientesValidacion() => atenciones.ListarPorEstado(EstadoAtencion.PendienteValidacion);
        public Atencion? ObtenerAtencion(int idAtencion) => atenciones.ObtenerPorId(idAtencion);

        public Respuesta Guardar(int idAtencion, AtencionExamen? examen, int? idEquipo, string? observacion, List<Resultado> valores) => Respuesta.Intentar(() =>
        {
            if (examen == null) return Respuesta.Error("Seleccione el examen.");
            if (examen.Estado != EstadoExamen.Pendiente) return Respuesta.Error("Los resultados de este examen ya fueron enviados a validación.");
            if (Validacion.Excede(observacion, 300)) return Respuesta.Error("La observación puede tener como máximo 300 caracteres.");
            if (idEquipo.HasValue && !equipos.ListarPorExamen(examen.IdExamen).Any(q => q.IdEquipo == idEquipo.Value))
                return Respuesta.Error("El equipo elegido no corresponde a " + examen.NombreExamen + ".");
            foreach (var v in valores)
            {
                v.Valor = Validacion.TextoONulo(v.Valor);
                v.FueraDeRango = false;
                if (Validacion.Excede(v.Valor, 100)) return Respuesta.Error("El resultado de " + v.Parametro + " puede tener como máximo 100 caracteres.");
                if (v.Valor == null || !v.EsNumerico) continue;
                if (!Validacion.EsNumero(v.Valor, out decimal numero))
                    return Respuesta.Error("El resultado de " + v.Parametro + " debe ser un número (use punto decimal).");
                v.Valor = numero.ToString(CultureInfo.InvariantCulture);
                v.FueraDeRango = Rango.Fuera(numero, v.Minimo, v.Maximo);
            }
            if (valores.All(v => v.Valor == null) && Validacion.Vacio(observacion)) return Respuesta.Error("Ingrese al menos un resultado.");
            string json = JsonSerializer.Serialize(valores.Select(v => new { v.IdParametro, v.Valor, v.FueraDeRango }));
            datos.Guardar(idAtencion, examen.IdExamen, idEquipo, Validacion.TextoONulo(observacion), json);
            int fuera = valores.Count(v => v.FueraDeRango);
            return Respuesta.Ok("Resultados de " + examen.NombreExamen + " guardados." + (fuera > 0 ? " Hay " + fuera + " valor(es) fuera del rango de referencia." : ""), idAtencion);
        });

        public Respuesta Enviar(int idAtencion, AtencionExamen? examen) => Respuesta.Intentar(() =>
        {
            if (examen == null) return Respuesta.Error("Seleccione el examen.");
            var guardado = atenciones.ListarExamenes(idAtencion).FirstOrDefault(x => x.IdExamen == examen.IdExamen);
            if (guardado == null) return Respuesta.Error("El examen no pertenece a la atención.");
            if (guardado.Estado != EstadoExamen.Pendiente) return Respuesta.Error("Los resultados de este examen ya fueron enviados a validación.");
            if (guardado.IdEquipo == null)
                return Respuesta.Error("Seleccione el equipo con el que se procesó " + examen.NombreExamen + ".");
            if (!equipos.ListarPorExamen(examen.IdExamen).Any(q => q.IdEquipo == guardado.IdEquipo))
                return Respuesta.Error("El equipo guardado no corresponde a " + examen.NombreExamen + " o está inhabilitado. Elija otro y guarde antes de enviar.");
            var lista = datos.ListarParaRegistro(idAtencion, examen.IdExamen);
            if (lista.Count == 0) return Respuesta.Error("El examen no tiene parámetros de resultado configurados.");
            var faltan = lista.Where(r => Validacion.Vacio(r.Valor)).Select(r => r.Parametro).ToList();
            if (faltan.Count > 0) return Respuesta.Error("Faltan resultados de: " + string.Join(", ", faltan) + ". Guárdelos antes de enviar.");
            datos.Enviar(idAtencion, examen.IdExamen);
            var pendientes = atenciones.ListarExamenes(idAtencion).Where(x => x.Estado == EstadoExamen.Pendiente).Select(x => x.NombreExamen).ToList();
            string extra = pendientes.Count == 0
                ? " La atención completa pasó al Responsable del Laboratorio."
                : " Falta enviar: " + string.Join(", ", pendientes) + ". La atención pasará a validación cuando envíe todos sus exámenes.";
            return Respuesta.Ok("Resultados de " + examen.NombreExamen + " enviados a validación." + extra, idAtencion, pendientes.Count.ToString());
        });

        public Respuesta Aprobar(int idAtencion) => Respuesta.Intentar(() =>
        {
            var a = atenciones.ObtenerPorId(idAtencion);
            if (a == null) return Respuesta.Error("Seleccione una atención.");
            if (a.Estado != EstadoAtencion.PendienteValidacion) return Respuesta.Error("La atención no está pendiente de validación.");
            var examenes = atenciones.ListarExamenes(idAtencion);
            if (examenes.Count == 0 || examenes.Any(x => x.Estado != EstadoExamen.Enviado))
                return Respuesta.Error("Todos los exámenes de la atención deben estar enviados a validación.");
            var resultados = datos.ListarPorAtencion(idAtencion);
            if (resultados.Count == 0 || resultados.Any(r => Validacion.Vacio(r.Valor))) return Respuesta.Error("La atención tiene resultados incompletos.");
            string contenido = ReporteNegocio.Construir(a, resultados, DateTime.Now);
            datos.Aprobar(idAtencion, contenido);
            return Respuesta.Ok("Resultados aprobados. El reporte de " + a.NumeroAtencion + " quedó listo para entregar.", idAtencion);
        });

        public Respuesta Repetir(int idAtencion, int idExamen, string nombreExamen, string motivo) => Respuesta.Intentar(() =>
        {
            if (idExamen == 0) return Respuesta.Error("Seleccione el examen que se debe repetir.");
            if (Validacion.Vacio(motivo)) return Respuesta.Error("Indique por qué se debe repetir el análisis.");
            if (Validacion.Excede(motivo, 200)) return Respuesta.Error("El motivo puede tener como máximo 200 caracteres.");
            var a = atenciones.ObtenerPorId(idAtencion);
            if (a == null || a.Estado != EstadoAtencion.PendienteValidacion) return Respuesta.Error("La atención no está pendiente de validación.");
            var examen = atenciones.ListarExamenes(idAtencion).FirstOrDefault(x => x.IdExamen == idExamen);
            if (examen == null || examen.Estado != EstadoExamen.Enviado) return Respuesta.Error("Solo se puede pedir que se repita un examen enviado a validación.");
            datos.Repetir(idAtencion, idExamen, motivo.Trim());
            return Respuesta.Ok("Se pidió repetir " + nombreExamen + ". El Tecnólogo Médico verá el examen pendiente otra vez.", idAtencion);
        });
    }

    public class ReporteNegocio
    {
        private readonly ReporteDatos datos = new();

        public Reporte? ObtenerPorId(int id) => datos.ObtenerPorId(id);
        public Reporte? ObtenerPorAtencion(int idAtencion) => datos.ObtenerPorAtencion(idAtencion);
        public List<Reporte> Consultar(DateTime desde, DateTime hasta, string? dni, string? estado) => datos.Consultar(desde, hasta, Validacion.TextoONulo(dni), Validacion.TextoONulo(estado));

        public List<Reporte> BuscarParaEntrega(string texto)
        {
            if (Validacion.Vacio(texto)) return new List<Reporte>();
            string t = texto.Trim().ToUpperInvariant();
            if (t.StartsWith("AT")) t = Validacion.NumeroAtencion(t);
            return datos.BuscarParaEntrega(t);
        }

        public Respuesta Entregar(Reporte? r, string relacion, string nombre, string dni) => Respuesta.Intentar(() =>
        {
            if (r == null) return Respuesta.Error("Busque y seleccione el reporte que va a entregar.");
            if (r.Estado != EstadoReporte.ListoParaEntrega) return Respuesta.Error("El reporte no está disponible para entrega.");
            if (!Catalogo.Relaciones.Contains(relacion)) return Respuesta.Error("Seleccione quién recoge el resultado.");
            if (Validacion.Vacio(nombre)) return Respuesta.Error("Ingrese el nombre de quien recoge.");
            if (Validacion.Excede(nombre, 150)) return Respuesta.Error("El nombre de quien recoge puede tener como máximo 150 caracteres.");
            if (!Validacion.EsDni(dni)) return Respuesta.Error("El DNI de quien recoge debe tener 8 dígitos.");
            if (relacion == "Paciente" && dni.Trim() != r.Dni) return Respuesta.Error("El DNI no coincide con el del paciente. Si lo recoge otra persona, elija Familiar o Representante.");
            if (relacion != "Paciente" && dni.Trim() == r.Dni) return Respuesta.Error("Ese DNI es del propio paciente: elija Paciente en Quién recoge.");
            datos.RegistrarEntrega(new Entrega { IdReporte = r.IdReporte, NombreRecibe = nombre.Trim(), DniRecibe = dni.Trim(), Relacion = relacion });
            return Respuesta.Ok("Resultado entregado. La atención " + r.NumeroAtencion + " quedó terminada.", r.IdReporte);
        });

        public static string Construir(Atencion a, List<Resultado> resultados, DateTime fecha)
        {
            var sb = new StringBuilder();
            int edad = Edad(a.FechaNacimiento, fecha);
            sb.AppendLine("LABORATORIO CLÍNICO CEIBIO S.A.C.");
            sb.AppendLine("Jr. Santo Toribio N° 1339 - Rioja, San Martín   Teléf. 042 340592");
            sb.AppendLine("REPORTE DE RESULTADOS - Atención " + a.NumeroAtencion);
            sb.AppendLine(new string('=', 78));
            sb.AppendLine("Paciente : " + a.NombrePaciente);
            sb.AppendLine("DNI      : " + a.Dni + "     Sexo: " + a.Sexo + "     Edad: " + edad + " años");
            sb.AppendLine("Atención : " + a.FechaRegistro.ToString("dd/MM/yyyy") + "     Emisión: " + fecha.ToString("dd/MM/yyyy HH:mm"));
            foreach (var area in resultados.GroupBy(r => r.Area))
            {
                sb.AppendLine();
                sb.AppendLine("==== " + area.Key.ToUpperInvariant() + " ====");
                foreach (var examen in area.GroupBy(r => r.NombreExamen))
                {
                    sb.AppendLine(examen.Key);
                    sb.AppendLine("  " + "Parámetro".PadRight(30) + "Resultado".PadRight(16) + "Unidad".PadRight(12) + "Referencia");
                    foreach (var r in examen.OrderBy(x => x.Orden))
                    {
                        string valor = (r.Valor ?? "") + (r.FueraDeRango ? " *" : "");
                        sb.AppendLine("  " + r.Parametro.PadRight(30) + valor.PadRight(16) + (r.Unidad ?? "").PadRight(12) + r.Referencia);
                    }
                    sb.AppendLine();
                }
            }
            sb.AppendLine("(*) Valor fuera del rango de referencia.");
            sb.AppendLine("Resultados revisados y aprobados por el Responsable del Laboratorio.");
            sb.AppendLine("Consulte estos resultados con su médico tratante.");
            return sb.ToString();
        }

        private static int Edad(DateTime nacimiento, DateTime fecha)
        {
            int edad = fecha.Year - nacimiento.Year;
            if (fecha.Date < nacimiento.Date.AddYears(edad)) edad--;
            return Math.Max(0, edad);
        }
    }
}
