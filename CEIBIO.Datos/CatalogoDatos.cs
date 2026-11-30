using CEIBIO.Entidades;
using static CEIBIO.Datos.Db;

namespace CEIBIO.Datos
{
    public class TuboDatos
    {
        public List<Tubo> Listar(string filtro) => Db.Listar("usp_Tubo_Listar", Mapeo.MapearTubo, P("@Filtro", filtro));
        public List<Tubo> ListarHabilitados() => Db.Listar("usp_Tubo_ListarHabilitados", Mapeo.MapearTubo);
        public Tubo? ObtenerPorId(int id) => Obtener("usp_Tubo_ObtenerPorId", Mapeo.MapearTubo, P("@IdTubo", id));
        public bool ExisteNombre(string nombre, int idExcluir) => Entero("usp_Tubo_ExisteNombre", P("@Nombre", nombre), P("@IdExcluir", idExcluir)) > 0;
        public int Insertar(Tubo t) => Entero("usp_Tubo_Insertar", P("@Nombre", t.Nombre), P("@ColorTapa", t.ColorTapa), P("@Aditivo", t.Aditivo), P("@MinutosCentrifugacion", t.MinutosCentrifugacion));
        public void Actualizar(Tubo t) => Ejecutar("usp_Tubo_Actualizar", P("@IdTubo", t.IdTubo), P("@Nombre", t.Nombre), P("@ColorTapa", t.ColorTapa), P("@Aditivo", t.Aditivo), P("@MinutosCentrifugacion", t.MinutosCentrifugacion));
        public void CambiarEstado(int id, bool habilitado) => Ejecutar("usp_Tubo_CambiarEstado", P("@IdTubo", id), P("@Habilitado", habilitado));
    }

    public class ExamenDatos
    {
        public List<Examen> Listar(string filtro) => Db.Listar("usp_Examen_Listar", Mapeo.MapearExamen, P("@Filtro", filtro));
        public List<Examen> ListarHabilitados() => Db.Listar("usp_Examen_ListarHabilitados", Mapeo.MapearExamen);
        public List<Examen> Buscar(string texto) => Db.Listar("usp_Examen_Buscar", Mapeo.MapearExamen, P("@Texto", texto));

        public Examen? ObtenerPorId(int id)
        {
            var e = Obtener("usp_Examen_ObtenerPorId", Mapeo.MapearExamen, P("@IdExamen", id));
            if (e != null)
            {
                e.IdTubos = Db.Listar("usp_Examen_ListarTubos", r => Leer.Entero(r, "IdTubo"), P("@IdExamen", id));
                e.IdEquipos = Db.Listar("usp_Examen_ListarEquipos", r => Leer.Entero(r, "IdEquipo"), P("@IdExamen", id));
            }
            return e;
        }

        public bool ExisteCodigo(string codigo, int idExcluir) => Entero("usp_Examen_ExisteCodigo", P("@Codigo", codigo), P("@IdExcluir", idExcluir)) > 0;
        public bool ExisteNombre(string nombre, int idExcluir) => Entero("usp_Examen_ExisteNombre", P("@Nombre", nombre), P("@IdExcluir", idExcluir)) > 0;

        public int Insertar(Examen e) => Entero("usp_Examen_Insertar", P("@Codigo", e.Codigo), P("@Nombre", e.Nombre), P("@Area", e.Area), P("@TipoMuestra", e.TipoMuestra),
            P("@Tarifa", e.Tarifa), P("@HorasAyuno", e.HorasAyuno), P("@Indicaciones", e.Indicaciones), P("@IdTubos", Lista(e.IdTubos)), P("@IdEquipos", Lista(e.IdEquipos)));

        public void Actualizar(Examen e) => Ejecutar("usp_Examen_Actualizar", P("@IdExamen", e.IdExamen), P("@Codigo", e.Codigo), P("@Nombre", e.Nombre), P("@Area", e.Area),
            P("@TipoMuestra", e.TipoMuestra), P("@Tarifa", e.Tarifa), P("@HorasAyuno", e.HorasAyuno), P("@Indicaciones", e.Indicaciones), P("@IdTubos", Lista(e.IdTubos)), P("@IdEquipos", Lista(e.IdEquipos)));

        public void CambiarEstado(int id, bool habilitado) => Ejecutar("usp_Examen_CambiarEstado", P("@IdExamen", id), P("@Habilitado", habilitado));
    }

    public class ParametroDatos
    {
        public List<Parametro> Listar(string filtro) => Db.Listar("usp_Parametro_Listar", Mapeo.MapearParametro, P("@Filtro", filtro));
        public List<Parametro> ListarPorExamen(int idExamen) => Db.Listar("usp_Parametro_ListarPorExamen", Mapeo.MapearParametro, P("@IdExamen", idExamen));
        public Parametro? ObtenerPorId(int id) => Obtener("usp_Parametro_ObtenerPorId", Mapeo.MapearParametro, P("@IdParametro", id));
        public bool ExisteNombre(int idExamen, string nombre, int idExcluir) => Entero("usp_Parametro_ExisteNombre", P("@IdExamen", idExamen), P("@Nombre", nombre), P("@IdExcluir", idExcluir)) > 0;

        public int Insertar(Parametro p) => Entero("usp_Parametro_Insertar", P("@IdExamen", p.IdExamen), P("@Nombre", p.Nombre), P("@Unidad", p.Unidad),
            P("@MinimoHombre", p.MinimoHombre), P("@MaximoHombre", p.MaximoHombre), P("@MinimoMujer", p.MinimoMujer), P("@MaximoMujer", p.MaximoMujer),
            P("@ReferenciaTexto", p.ReferenciaTexto), P("@Orden", p.Orden));

        public void Actualizar(Parametro p) => Ejecutar("usp_Parametro_Actualizar", P("@IdParametro", p.IdParametro), P("@IdExamen", p.IdExamen), P("@Nombre", p.Nombre), P("@Unidad", p.Unidad),
            P("@MinimoHombre", p.MinimoHombre), P("@MaximoHombre", p.MaximoHombre), P("@MinimoMujer", p.MinimoMujer), P("@MaximoMujer", p.MaximoMujer),
            P("@ReferenciaTexto", p.ReferenciaTexto), P("@Orden", p.Orden));

        public void CambiarEstado(int id, bool habilitado) => Ejecutar("usp_Parametro_CambiarEstado", P("@IdParametro", id), P("@Habilitado", habilitado));
    }

    public class ConvenioDatos
    {
        public List<Convenio> Listar(string filtro) => Db.Listar("usp_Convenio_Listar", Mapeo.MapearConvenio, P("@Filtro", filtro));
        public List<Convenio> ListarVigentes(DateTime fecha) => Db.Listar("usp_Convenio_ListarVigentes", Mapeo.MapearConvenio, P("@Fecha", fecha.Date));
        public Convenio? ObtenerPorId(int id) => Obtener("usp_Convenio_ObtenerPorId", Mapeo.MapearConvenio, P("@IdConvenio", id));
        public bool ExisteInstitucion(string institucion, int idExcluir) => Entero("usp_Convenio_ExisteInstitucion", P("@Institucion", institucion), P("@IdExcluir", idExcluir)) > 0;
        public int Insertar(Convenio c) => Entero("usp_Convenio_Insertar", P("@Institucion", c.Institucion), P("@PorcentajeDescuento", c.PorcentajeDescuento), P("@FechaInicio", c.FechaInicio.Date), P("@FechaFin", c.FechaFin.Date));
        public void Actualizar(Convenio c) => Ejecutar("usp_Convenio_Actualizar", P("@IdConvenio", c.IdConvenio), P("@Institucion", c.Institucion), P("@PorcentajeDescuento", c.PorcentajeDescuento), P("@FechaInicio", c.FechaInicio.Date), P("@FechaFin", c.FechaFin.Date));
        public void CambiarEstado(int id, bool habilitado) => Ejecutar("usp_Convenio_CambiarEstado", P("@IdConvenio", id), P("@Habilitado", habilitado));
    }

    public class MedioPagoDatos
    {
        public List<MedioPago> Listar(string filtro) => Db.Listar("usp_MedioPago_Listar", Mapeo.MapearMedioPago, P("@Filtro", filtro));
        public List<MedioPago> ListarHabilitados() => Db.Listar("usp_MedioPago_ListarHabilitados", Mapeo.MapearMedioPago);
        public MedioPago? ObtenerPorId(int id) => Obtener("usp_MedioPago_ObtenerPorId", Mapeo.MapearMedioPago, P("@IdMedioPago", id));
        public bool ExisteNombre(string nombre, int idExcluir) => Entero("usp_MedioPago_ExisteNombre", P("@Nombre", nombre), P("@IdExcluir", idExcluir)) > 0;
        public int Insertar(MedioPago m) => Entero("usp_MedioPago_Insertar", P("@Nombre", m.Nombre), P("@RequiereOperacion", m.RequiereOperacion));
        public void Actualizar(MedioPago m) => Ejecutar("usp_MedioPago_Actualizar", P("@IdMedioPago", m.IdMedioPago), P("@Nombre", m.Nombre), P("@RequiereOperacion", m.RequiereOperacion));
        public void CambiarEstado(int id, bool habilitado) => Ejecutar("usp_MedioPago_CambiarEstado", P("@IdMedioPago", id), P("@Habilitado", habilitado));
    }

    public class EquipoDatos
    {
        public List<Equipo> Listar(string filtro) => Db.Listar("usp_Equipo_Listar", Mapeo.MapearEquipo, P("@Filtro", filtro));
        public List<Equipo> ListarHabilitados() => Db.Listar("usp_Equipo_ListarHabilitados", Mapeo.MapearEquipo);
        public List<Equipo> ListarPorExamen(int idExamen) => Db.Listar("usp_Equipo_ListarPorExamen", Mapeo.MapearEquipo, P("@IdExamen", idExamen));
        public Equipo? ObtenerPorId(int id) => Obtener("usp_Equipo_ObtenerPorId", Mapeo.MapearEquipo, P("@IdEquipo", id));
        public bool ExisteCodigo(string codigo, int idExcluir) => Entero("usp_Equipo_ExisteCodigo", P("@Codigo", codigo), P("@IdExcluir", idExcluir)) > 0;
        public int Insertar(Equipo e) => Entero("usp_Equipo_Insertar", P("@Codigo", e.Codigo), P("@Nombre", e.Nombre), P("@Marca", e.Marca), P("@Modelo", e.Modelo));
        public void Actualizar(Equipo e) => Ejecutar("usp_Equipo_Actualizar", P("@IdEquipo", e.IdEquipo), P("@Codigo", e.Codigo), P("@Nombre", e.Nombre), P("@Marca", e.Marca), P("@Modelo", e.Modelo));
        public void CambiarEstado(int id, bool habilitado) => Ejecutar("usp_Equipo_CambiarEstado", P("@IdEquipo", id), P("@Habilitado", habilitado));
    }
}
