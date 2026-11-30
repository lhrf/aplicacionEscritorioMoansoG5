using CEIBIO.Datos;
using CEIBIO.Entidades;

namespace CEIBIO.Negocio
{
    public class TuboNegocio
    {
        private readonly TuboDatos datos = new();

        public List<Tubo> Listar(string filtro) => datos.Listar(filtro?.Trim() ?? "");
        public List<Tubo> ListarHabilitados() => datos.ListarHabilitados();
        public Tubo? ObtenerPorId(int id) => datos.ObtenerPorId(id);

        public Respuesta Guardar(Tubo t) => Respuesta.Intentar(() =>
        {
            t.Nombre = t.Nombre.Trim();
            t.ColorTapa = t.ColorTapa.Trim();
            t.Aditivo = Validacion.TextoONulo(t.Aditivo);
            if (Validacion.Vacio(t.Nombre)) return Respuesta.Error("Ingrese el nombre del tubo o recipiente.");
            if (Validacion.Vacio(t.ColorTapa)) return Respuesta.Error("Ingrese el color de la tapa.");
            if (Validacion.Excede(t.Nombre, 60) || Validacion.Excede(t.Aditivo, 60) || Validacion.Excede(t.ColorTapa, 30))
                return Respuesta.Error("El nombre y el aditivo pueden tener como máximo 60 caracteres, y el color 30.");
            if (t.MinutosCentrifugacion < 0 || t.MinutosCentrifugacion > 60) return Respuesta.Error("Los minutos de centrifugación deben estar entre 0 y 60.");
            if (datos.ExisteNombre(t.Nombre, t.IdTubo)) return Respuesta.Error("Ya existe un tubo con ese nombre.");
            if (t.IdTubo == 0) return Respuesta.Ok("Tubo registrado.", datos.Insertar(t));
            datos.Actualizar(t);
            return Respuesta.Ok("Tubo actualizado.", t.IdTubo);
        });

        public Respuesta Inhabilitar(int id) => Respuesta.Intentar(() => { datos.CambiarEstado(id, false); return Respuesta.Ok("Tubo inhabilitado."); });
        public Respuesta Habilitar(int id) => Respuesta.Intentar(() => { datos.CambiarEstado(id, true); return Respuesta.Ok("Tubo habilitado."); });
    }

    public class ExamenNegocio
    {
        private readonly ExamenDatos datos = new();

        public List<Examen> Listar(string filtro) => datos.Listar(filtro?.Trim() ?? "");
        public List<Examen> ListarHabilitados() => datos.ListarHabilitados();
        public Examen? ObtenerPorId(int id) => datos.ObtenerPorId(id);

        public Respuesta Guardar(Examen e) => Respuesta.Intentar(() =>
        {
            e.Codigo = e.Codigo.Trim().ToUpperInvariant();
            e.Nombre = e.Nombre.Trim();
            e.Indicaciones = Validacion.TextoONulo(e.Indicaciones);
            if (Validacion.Vacio(e.Codigo)) return Respuesta.Error("Ingrese el código del examen.");
            if (e.Codigo.Length > 10) return Respuesta.Error("El código no puede tener más de 10 caracteres.");
            if (Validacion.Vacio(e.Nombre)) return Respuesta.Error("Ingrese el nombre del examen.");
            if (Validacion.Excede(e.Nombre, 100)) return Respuesta.Error("El nombre puede tener como máximo 100 caracteres.");
            if (Validacion.Excede(e.Indicaciones, 200)) return Respuesta.Error("Las indicaciones pueden tener como máximo 200 caracteres.");
            if (!Catalogo.Areas.Contains(e.Area)) return Respuesta.Error("Seleccione el área del examen.");
            if (!Catalogo.TiposMuestra.Contains(e.TipoMuestra)) return Respuesta.Error("Seleccione el tipo de muestra.");
            if (e.Tarifa <= 0) return Respuesta.Error("La tarifa debe ser mayor que cero.");
            if (e.HorasAyuno < 0 || e.HorasAyuno > 24) return Respuesta.Error("Las horas de ayuno deben estar entre 0 y 24.");
            if (e.IdTubos.Count == 0) return Respuesta.Error("Marque al menos un tubo o recipiente para el examen.");
            if (e.IdEquipos.Count == 0) return Respuesta.Error("Marque al menos un equipo con el que se procesa el examen.");
            if (datos.ExisteCodigo(e.Codigo, e.IdExamen)) return Respuesta.Error("Ya existe un examen con ese código.");
            if (datos.ExisteNombre(e.Nombre, e.IdExamen)) return Respuesta.Error("Ya existe un examen con ese nombre.");
            if (e.IdExamen == 0) return Respuesta.Ok("Examen registrado.", datos.Insertar(e));
            datos.Actualizar(e);
            return Respuesta.Ok("Examen actualizado.", e.IdExamen);
        });

        public Respuesta Inhabilitar(int id) => Respuesta.Intentar(() => { datos.CambiarEstado(id, false); return Respuesta.Ok("Examen inhabilitado."); });
        public Respuesta Habilitar(int id) => Respuesta.Intentar(() => { datos.CambiarEstado(id, true); return Respuesta.Ok("Examen habilitado."); });
    }

    public class ParametroNegocio
    {
        private readonly ParametroDatos datos = new();

        public List<Parametro> Listar(string filtro) => datos.Listar(filtro?.Trim() ?? "");
        public List<Parametro> ListarPorExamen(int idExamen) => datos.ListarPorExamen(idExamen);
        public Parametro? ObtenerPorId(int id) => datos.ObtenerPorId(id);

        public Respuesta Guardar(Parametro p) => Respuesta.Intentar(() =>
        {
            p.Nombre = p.Nombre.Trim();
            p.Unidad = Validacion.TextoONulo(p.Unidad);
            p.ReferenciaTexto = Validacion.TextoONulo(p.ReferenciaTexto);
            if (p.IdExamen == 0) return Respuesta.Error("Seleccione el examen.");
            if (Validacion.Vacio(p.Nombre)) return Respuesta.Error("Ingrese el nombre del parámetro.");
            if (Validacion.Excede(p.Nombre, 100) || Validacion.Excede(p.ReferenciaTexto, 100) || Validacion.Excede(p.Unidad, 20))
                return Respuesta.Error("El nombre y la referencia pueden tener como máximo 100 caracteres, y la unidad 20.");
            if (new[] { p.MinimoHombre, p.MaximoHombre, p.MinimoMujer, p.MaximoMujer }.Any(v => v.HasValue && Math.Abs(v.Value) > 999999999m))
                return Respuesta.Error("Los valores de referencia son demasiado grandes.");
            if (p.Unidad == null && (p.MinimoHombre.HasValue || p.MaximoHombre.HasValue || p.MinimoMujer.HasValue || p.MaximoMujer.HasValue))
                return Respuesta.Error("Un parámetro con valores numéricos de referencia debe tener unidad.");
            if (p.MinimoHombre.HasValue && p.MaximoHombre.HasValue && p.MinimoHombre >= p.MaximoHombre)
                return Respuesta.Error("En hombres, el valor mínimo debe ser menor que el máximo.");
            if (p.MinimoMujer.HasValue && p.MaximoMujer.HasValue && p.MinimoMujer >= p.MaximoMujer)
                return Respuesta.Error("En mujeres, el valor mínimo debe ser menor que el máximo.");
            if (p.Orden < 1) p.Orden = 1;
            if (datos.ExisteNombre(p.IdExamen, p.Nombre, p.IdParametro)) return Respuesta.Error("El examen ya tiene un parámetro con ese nombre.");
            if (p.IdParametro == 0) return Respuesta.Ok("Parámetro registrado.", datos.Insertar(p));
            datos.Actualizar(p);
            return Respuesta.Ok("Parámetro actualizado.", p.IdParametro);
        });

        public Respuesta Inhabilitar(int id) => Respuesta.Intentar(() => { datos.CambiarEstado(id, false); return Respuesta.Ok("Parámetro inhabilitado."); });
        public Respuesta Habilitar(int id) => Respuesta.Intentar(() => { datos.CambiarEstado(id, true); return Respuesta.Ok("Parámetro habilitado."); });
    }

    public class ConvenioNegocio
    {
        private readonly ConvenioDatos datos = new();

        public List<Convenio> Listar(string filtro) => datos.Listar(filtro?.Trim() ?? "");
        public List<Convenio> ListarVigentes() => datos.ListarVigentes(DateTime.Today);
        public Convenio? ObtenerPorId(int id) => datos.ObtenerPorId(id);

        public Respuesta Guardar(Convenio c) => Respuesta.Intentar(() =>
        {
            c.Institucion = c.Institucion.Trim();
            if (Validacion.Vacio(c.Institucion)) return Respuesta.Error("Ingrese la institución.");
            if (Validacion.Excede(c.Institucion, 120)) return Respuesta.Error("La institución puede tener como máximo 120 caracteres.");
            if (c.PorcentajeDescuento <= 0 || c.PorcentajeDescuento > 100) return Respuesta.Error("El descuento debe ser mayor que 0 y como máximo 100 %.");
            if (c.FechaFin.Date < c.FechaInicio.Date) return Respuesta.Error("La fecha de fin no puede ser anterior a la de inicio.");
            if (datos.ExisteInstitucion(c.Institucion, c.IdConvenio)) return Respuesta.Error("Ya existe un convenio con esa institución.");
            if (c.IdConvenio == 0) return Respuesta.Ok("Convenio registrado.", datos.Insertar(c));
            datos.Actualizar(c);
            return Respuesta.Ok("Convenio actualizado.", c.IdConvenio);
        });

        public Respuesta Inhabilitar(int id) => Respuesta.Intentar(() => { datos.CambiarEstado(id, false); return Respuesta.Ok("Convenio inhabilitado."); });
        public Respuesta Habilitar(int id) => Respuesta.Intentar(() => { datos.CambiarEstado(id, true); return Respuesta.Ok("Convenio habilitado."); });
    }

    public class MedioPagoNegocio
    {
        private readonly MedioPagoDatos datos = new();

        public List<MedioPago> Listar(string filtro) => datos.Listar(filtro?.Trim() ?? "");
        public List<MedioPago> ListarHabilitados() => datos.ListarHabilitados();
        public MedioPago? ObtenerPorId(int id) => datos.ObtenerPorId(id);

        public Respuesta Guardar(MedioPago m) => Respuesta.Intentar(() =>
        {
            m.Nombre = m.Nombre.Trim();
            if (Validacion.Vacio(m.Nombre)) return Respuesta.Error("Ingrese el nombre del medio de pago.");
            if (Validacion.Excede(m.Nombre, 40)) return Respuesta.Error("El nombre puede tener como máximo 40 caracteres.");
            if (datos.ExisteNombre(m.Nombre, m.IdMedioPago)) return Respuesta.Error("Ya existe un medio de pago con ese nombre.");
            if (m.IdMedioPago > 0 && datos.ObtenerPorId(m.IdMedioPago)?.EsEfectivo == true && !m.EsEfectivo)
                return Respuesta.Error("El medio Efectivo no se puede renombrar: Caja lo usa para calcular el vuelto.");
            if (m.IdMedioPago == 0) return Respuesta.Ok("Medio de pago registrado.", datos.Insertar(m));
            datos.Actualizar(m);
            return Respuesta.Ok("Medio de pago actualizado.", m.IdMedioPago);
        });

        public Respuesta Inhabilitar(int id) => Respuesta.Intentar(() => { datos.CambiarEstado(id, false); return Respuesta.Ok("Medio de pago inhabilitado."); });
        public Respuesta Habilitar(int id) => Respuesta.Intentar(() => { datos.CambiarEstado(id, true); return Respuesta.Ok("Medio de pago habilitado."); });
    }

    public class EquipoNegocio
    {
        private readonly EquipoDatos datos = new();

        public List<Equipo> Listar(string filtro) => datos.Listar(filtro?.Trim() ?? "");
        public List<Equipo> ListarHabilitados() => datos.ListarHabilitados();
        public Equipo? ObtenerPorId(int id) => datos.ObtenerPorId(id);

        public Respuesta Guardar(Equipo e) => Respuesta.Intentar(() =>
        {
            e.Codigo = e.Codigo.Trim().ToUpperInvariant();
            e.Nombre = e.Nombre.Trim();
            e.Marca = Validacion.TextoONulo(e.Marca);
            e.Modelo = Validacion.TextoONulo(e.Modelo);
            if (Validacion.Vacio(e.Codigo)) return Respuesta.Error("Ingrese el código del equipo.");
            if (e.Codigo.Length > 10) return Respuesta.Error("El código no puede tener más de 10 caracteres.");
            if (Validacion.Vacio(e.Nombre)) return Respuesta.Error("Ingrese el nombre del equipo.");
            if (Validacion.Excede(e.Nombre, 100) || Validacion.Excede(e.Marca, 60) || Validacion.Excede(e.Modelo, 60))
                return Respuesta.Error("El nombre puede tener como máximo 100 caracteres, y la marca y el modelo 60.");
            if (datos.ExisteCodigo(e.Codigo, e.IdEquipo)) return Respuesta.Error("Ya existe un equipo con ese código.");
            if (e.IdEquipo == 0) return Respuesta.Ok("Equipo registrado.", datos.Insertar(e));
            datos.Actualizar(e);
            return Respuesta.Ok("Equipo actualizado.", e.IdEquipo);
        });

        public Respuesta Inhabilitar(int id) => Respuesta.Intentar(() => { datos.CambiarEstado(id, false); return Respuesta.Ok("Equipo inhabilitado."); });
        public Respuesta Habilitar(int id) => Respuesta.Intentar(() => { datos.CambiarEstado(id, true); return Respuesta.Ok("Equipo habilitado."); });
    }
}
