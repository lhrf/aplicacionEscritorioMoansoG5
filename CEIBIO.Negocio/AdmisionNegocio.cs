using CEIBIO.Datos;
using CEIBIO.Entidades;

namespace CEIBIO.Negocio
{
    public record Costo(decimal Subtotal, decimal Descuento, decimal Total);

    public class PacienteNegocio
    {
        private readonly PacienteDatos datos = new();

        public Paciente? BuscarPorDni(string dni) => Validacion.EsDni(dni) ? datos.BuscarPorDni(dni.Trim()) : null;
        public Paciente? ObtenerPorId(int id) => datos.ObtenerPorId(id);
        public List<Atencion> ListarAtenciones(int idPaciente) => datos.ListarAtenciones(idPaciente);
        public List<Paciente> Listar(string filtro) => datos.Listar(filtro?.Trim() ?? "");
        public Respuesta Inhabilitar(int id) => Respuesta.Intentar(() => { datos.CambiarEstado(id, false); return Respuesta.Ok("Paciente inhabilitado."); });
        public Respuesta Habilitar(int id) => Respuesta.Intentar(() => { datos.CambiarEstado(id, true); return Respuesta.Ok("Paciente habilitado."); });

        public Respuesta Guardar(Paciente p) => Respuesta.Intentar(() =>
        {
            p.Dni = p.Dni.Trim();
            p.Nombres = p.Nombres.Trim();
            p.Apellidos = p.Apellidos.Trim();
            p.Direccion = Validacion.TextoONulo(p.Direccion);
            p.Telefono = Validacion.TextoONulo(p.Telefono);
            if (!Validacion.EsDni(p.Dni)) return Respuesta.Error("El DNI debe tener 8 dígitos.");
            if (Validacion.Vacio(p.Nombres)) return Respuesta.Error("Ingrese los nombres del paciente.");
            if (Validacion.Vacio(p.Apellidos)) return Respuesta.Error("Ingrese los apellidos del paciente.");
            if (Validacion.Excede(p.Nombres, 80) || Validacion.Excede(p.Apellidos, 80)) return Respuesta.Error("Los nombres y los apellidos pueden tener como máximo 80 caracteres cada uno.");
            if (Validacion.Excede(p.Direccion, 150)) return Respuesta.Error("La dirección puede tener como máximo 150 caracteres.");
            if (p.FechaNacimiento.Date > DateTime.Today) return Respuesta.Error("La fecha de nacimiento no puede ser futura.");
            if (p.FechaNacimiento.Date < DateTime.Today.AddYears(-120)) return Respuesta.Error("Revise la fecha de nacimiento.");
            if (!Catalogo.Sexos.Contains(p.Sexo)) return Respuesta.Error("Seleccione el sexo del paciente.");
            if (p.Telefono != null && !Validacion.EsTelefono(p.Telefono)) return Respuesta.Error("El teléfono debe tener entre 7 y 9 dígitos.");
            if (p.IdPaciente == 0)
            {
                if (datos.BuscarPorDni(p.Dni) != null) return Respuesta.Error("Ya existe un paciente con ese DNI.");
                int id = datos.Insertar(p);
                return Respuesta.Ok("Paciente registrado.", id);
            }
            datos.Actualizar(p);
            return Respuesta.Ok("Datos del paciente actualizados.", p.IdPaciente);
        });
    }

    public class AtencionNegocio
    {
        private readonly AtencionDatos datos = new();
        private readonly ExamenDatos examenes = new();
        private readonly ConvenioDatos convenios = new();

        public List<Convenio> ListarConvenios() => convenios.ListarVigentes(DateTime.Today);
        public List<Examen> BuscarExamenes(string texto) => Validacion.Vacio(texto) ? new List<Examen>() : examenes.Buscar(texto.Trim());
        public Atencion? ObtenerPorId(int id) => datos.ObtenerPorId(id);
        public List<AtencionExamen> ListarExamenes(int idAtencion) => datos.ListarExamenes(idAtencion);
        public List<Atencion> Consultar(DateTime desde, DateTime hasta, string? estado, string? dni) =>
            datos.Consultar(desde, hasta, Validacion.TextoONulo(estado), Validacion.TextoONulo(dni));

        public static Costo Calcular(IEnumerable<Examen> lista, Convenio? convenio)
        {
            decimal subtotal = lista.Sum(e => e.Tarifa);
            decimal porcentaje = convenio != null && convenio.IdConvenio > 0 ? convenio.PorcentajeDescuento : 0;
            decimal descuento = Math.Round(subtotal * porcentaje / 100m, 2, MidpointRounding.AwayFromZero);
            return new Costo(subtotal, descuento, subtotal - descuento);
        }

        public static int AyunoRequerido(IEnumerable<Examen> lista) => lista.Select(e => e.HorasAyuno).DefaultIfEmpty(0).Max();

        public Respuesta Registrar(Paciente? paciente, string modalidad, Convenio? convenio, List<Examen> lista, int? horasAyuno, string? medicamentos, VisitaDomiciliaria? visita) =>
            Respuesta.Intentar(() =>
            {
                if (paciente == null || paciente.IdPaciente == 0) return Respuesta.Error("Busque o registre primero al paciente.");
                if (!paciente.Habilitado) return Respuesta.Error("El paciente está inhabilitado. Habilítelo en el mantenedor de pacientes para registrarle una atención.");
                if (modalidad != Modalidad.EnSede && modalidad != Modalidad.ADomicilio) return Respuesta.Error("Seleccione la modalidad de atención.");
                if (lista.Count == 0) return Respuesta.Error("Agregue al menos un examen.");
                if (lista.Select(e => e.IdExamen).Distinct().Count() != lista.Count) return Respuesta.Error("Hay exámenes repetidos.");
                var sinParametros = lista.FirstOrDefault(e => e.Parametros == 0);
                if (sinParametros != null)
                    return Respuesta.Error("El examen " + sinParametros.Nombre + " todavía no tiene parámetros de resultado configurados. Quítelo o pida al Administrador que los registre.");
                if (convenio != null && convenio.IdConvenio > 0 && !convenio.VigenteEn(DateTime.Today))
                    return Respuesta.Error("El convenio elegido ya no está vigente. Elija otro o registre la atención sin convenio.");
                if (Validacion.Excede(medicamentos, 200)) return Respuesta.Error("Los medicamentos pueden tener como máximo 200 caracteres.");

                int requerido = AyunoRequerido(lista);
                if (modalidad == Modalidad.EnSede)
                {
                    if (horasAyuno == null) return Respuesta.Error("Ingrese las horas de ayuno del paciente.");
                    if (horasAyuno < 0 || horasAyuno > 72) return Respuesta.Error("Revise las horas de ayuno.");
                    if (horasAyuno < requerido)
                        return Respuesta.Error("El paciente no cumple el ayuno: los exámenes elegidos requieren " + requerido +
                                               " horas y solo tiene " + horasAyuno + ". Indíquele que regrese en ayunas.");
                    visita = null;
                }
                else
                {
                    if (visita == null) return Respuesta.Error("Ingrese los datos de la visita domiciliaria.");
                    visita.Direccion = visita.Direccion.Trim();
                    visita.Referencia = Validacion.TextoONulo(visita.Referencia);
                    visita.Telefono = visita.Telefono.Trim();
                    if (Validacion.Vacio(visita.Direccion)) return Respuesta.Error("Ingrese la dirección de la visita.");
                    if (Validacion.Excede(visita.Direccion, 150) || Validacion.Excede(visita.Referencia, 150)) return Respuesta.Error("La dirección y la referencia pueden tener como máximo 150 caracteres.");
                    if (!Validacion.EsTelefono(visita.Telefono)) return Respuesta.Error("Ingrese un teléfono de contacto válido (7 a 9 dígitos).");
                    if (visita.FechaProgramada.Date < DateTime.Today) return Respuesta.Error("La fecha de la visita no puede ser anterior a hoy.");
                    if (visita.FechaProgramada.Date > DateTime.Today.AddDays(60)) return Respuesta.Error("La visita debe programarse dentro de los próximos 60 días.");
                    horasAyuno = null;
                }

                var a = new Atencion
                {
                    IdPaciente = paciente.IdPaciente,
                    Modalidad = modalidad,
                    IdConvenio = convenio != null && convenio.IdConvenio > 0 ? convenio.IdConvenio : null,
                    HorasAyuno = horasAyuno,
                    Medicamentos = Validacion.TextoONulo(medicamentos)
                };
                int id = datos.Registrar(a, lista.Select(e => e.IdExamen), visita);
                var registrada = datos.ObtenerPorId(id);
                return Respuesta.Ok("Atención " + registrada?.NumeroAtencion + " registrada. El paciente debe pasar a Caja.", id, registrada?.NumeroAtencion ?? "");
            });

        public Respuesta Anular(int idAtencion, string motivo) => Respuesta.Intentar(() =>
        {
            if (Validacion.Vacio(motivo)) return Respuesta.Error("Ingrese el motivo de la anulación.");
            if (Validacion.Excede(motivo, 200)) return Respuesta.Error("El motivo puede tener como máximo 200 caracteres.");
            var a = datos.ObtenerPorId(idAtencion);
            if (a == null) return Respuesta.Error("Seleccione una atención.");
            if (a.Estado != EstadoAtencion.PendientePago) return Respuesta.Error("Solo se puede anular una atención que todavía no fue pagada. Si ya pagó, el Cajero debe anular el comprobante.");
            datos.Anular(idAtencion, motivo.Trim());
            return Respuesta.Ok("Atención " + a.NumeroAtencion + " anulada.", idAtencion);
        });

        public static string TextoIndicaciones(IEnumerable<Examen> lista)
        {
            var lineas = new List<string>();
            int ayuno = AyunoRequerido(lista);
            if (ayuno > 0) lineas.Add("Ayuno mínimo de " + ayuno + " horas.");
            lineas.AddRange(lista.Where(e => !Validacion.Vacio(e.Indicaciones)).Select(e => e.Nombre + ": " + e.Indicaciones));
            return lineas.Count == 0 ? "Los exámenes elegidos no tienen condiciones previas." : string.Join(Environment.NewLine, lineas);
        }
    }

    public class VisitaNegocio
    {
        private readonly VisitaDatos datos = new();

        public List<VisitaDomiciliaria> Listar(DateTime desde, DateTime hasta, string? estado) => datos.Listar(desde, hasta, Validacion.TextoONulo(estado));
        public VisitaDomiciliaria? ObtenerPorAtencion(int idAtencion) => datos.ObtenerPorAtencion(idAtencion);

        public Respuesta Reprogramar(VisitaDomiciliaria v) => Respuesta.Intentar(() =>
        {
            if (v.IdVisita == 0) return Respuesta.Error("Seleccione una visita.");
            if (v.Estado == EstadoVisita.Realizada) return Respuesta.Error("La visita ya fue realizada.");
            if (v.EstadoAtencion != EstadoAtencion.PendientePago && v.EstadoAtencion != EstadoAtencion.VisitaProgramada)
                return Respuesta.Error("La atención está en estado \"" + v.EstadoAtencion + "\"; su visita ya no se puede reprogramar.");
            v.Direccion = v.Direccion.Trim();
            v.Referencia = Validacion.TextoONulo(v.Referencia);
            v.Telefono = v.Telefono.Trim();
            v.Motivo = Validacion.TextoONulo(v.Motivo);
            if (Validacion.Vacio(v.Direccion)) return Respuesta.Error("Ingrese la dirección de la visita.");
            if (Validacion.Excede(v.Direccion, 150) || Validacion.Excede(v.Referencia, 150)) return Respuesta.Error("La dirección y la referencia pueden tener como máximo 150 caracteres.");
            if (!Validacion.EsTelefono(v.Telefono)) return Respuesta.Error("Ingrese un teléfono de contacto válido (7 a 9 dígitos).");
            if (v.FechaProgramada.Date < DateTime.Today) return Respuesta.Error("La nueva fecha no puede ser anterior a hoy.");
            if (v.FechaProgramada.Date > DateTime.Today.AddDays(60)) return Respuesta.Error("La visita debe programarse dentro de los próximos 60 días.");
            if (v.Motivo == null) return Respuesta.Error("Ingrese el motivo de la reprogramación.");
            if (Validacion.Excede(v.Motivo, 200)) return Respuesta.Error("El motivo puede tener como máximo 200 caracteres.");
            datos.Reprogramar(v);
            return Respuesta.Ok("Visita de " + v.NombrePaciente + " programada para el " + v.FechaProgramada.ToString("dd/MM/yyyy") + ".", v.IdVisita);
        });
    }
}
