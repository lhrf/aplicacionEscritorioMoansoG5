using CEIBIO.Entidades;
using static CEIBIO.Datos.Db;

namespace CEIBIO.Datos
{
    public class MuestraDatos
    {
        public List<Atencion> ColaSede() => Db.Listar("usp_Muestra_ColaSede", Mapeo.MapearAtencion);
        public List<TuboRequerido> ListarTubos(int idAtencion) => Db.Listar("usp_Muestra_TubosRequeridos", Mapeo.MapearTuboRequerido, P("@IdAtencion", idAtencion));
        public int Iniciar(int idAtencion) => Entero("usp_Muestra_Iniciar", P("@IdAtencion", idAtencion));
        public Muestra? ObtenerPorId(int id) => Obtener("usp_Muestra_ObtenerPorId", Mapeo.MapearMuestra, P("@IdMuestra", id));
        public Muestra? BuscarPorCodigo(string codigo) => Obtener("usp_Muestra_BuscarPorCodigo", Mapeo.MapearMuestra, P("@Codigo", codigo));
        public Muestra? ObtenerActual(int idAtencion) => Obtener("usp_Muestra_ObtenerActual", Mapeo.MapearMuestra, P("@IdAtencion", idAtencion));

        public void RegistrarRechazo(RechazoMuestra r) => Ejecutar("usp_Muestra_RegistrarRechazo", P("@IdMuestra", r.IdMuestra), P("@Etapa", r.Etapa),
            P("@Motivo", r.Motivo), P("@Observacion", r.Observacion));

        public void ConfirmarToma(int idMuestra, DateTime horaExtraccion) => Ejecutar("usp_Muestra_ConfirmarToma", P("@IdMuestra", idMuestra), P("@HoraExtraccion", horaExtraccion));
        public List<Muestra> ListarPorRecibir() => Db.Listar("usp_Muestra_ListarPorRecibir", Mapeo.MapearMuestra);
        public List<Muestra> ListarEnAnalisis() => Db.Listar("usp_Muestra_ListarEnAnalisis", Mapeo.MapearMuestra);

        public void Recibir(int idMuestra, string conservacion, int? minutos) => Ejecutar("usp_Muestra_Recibir", P("@IdMuestra", idMuestra),
            P("@EstadoConservacion", conservacion), P("@MinutosCentrifugacion", minutos));

        public void RechazarEnLaboratorio(RechazoMuestra r) => Ejecutar("usp_Muestra_RechazarLaboratorio", P("@IdMuestra", r.IdMuestra), P("@Motivo", r.Motivo), P("@Observacion", r.Observacion));
    }

    public class ResultadoDatos
    {
        public List<Resultado> ListarParaRegistro(int idAtencion, int idExamen) => Db.Listar("usp_Resultado_ListarParaRegistro", Mapeo.MapearResultado,
            P("@IdAtencion", idAtencion), P("@IdExamen", idExamen));

        public List<Resultado> ListarPorAtencion(int idAtencion) => Db.Listar("usp_Resultado_ListarPorAtencion", Mapeo.MapearResultado, P("@IdAtencion", idAtencion));

        public void Guardar(int idAtencion, int idExamen, int? idEquipo, string? observacion, string valoresJson) => Ejecutar("usp_Resultado_Guardar",
            P("@IdAtencion", idAtencion), P("@IdExamen", idExamen), P("@IdEquipo", idEquipo), P("@Observacion", observacion), P("@Valores", valoresJson));

        public void Enviar(int idAtencion, int idExamen) => Ejecutar("usp_Resultado_Enviar", P("@IdAtencion", idAtencion), P("@IdExamen", idExamen));
        public void Aprobar(int idAtencion, string contenido) => Ejecutar("usp_Resultado_Aprobar", P("@IdAtencion", idAtencion), P("@Contenido", contenido));
        public void Repetir(int idAtencion, int idExamen, string motivo) => Ejecutar("usp_Resultado_Repetir", P("@IdAtencion", idAtencion), P("@IdExamen", idExamen), P("@Motivo", motivo));
    }

    public class ReporteDatos
    {
        public Reporte? ObtenerPorId(int id) => Obtener("usp_Reporte_ObtenerPorId", Mapeo.MapearReporte, P("@IdReporte", id));
        public Reporte? ObtenerPorAtencion(int idAtencion) => Obtener("usp_Reporte_ObtenerPorAtencion", Mapeo.MapearReporte, P("@IdAtencion", idAtencion));
        public List<Reporte> BuscarParaEntrega(string texto) => Db.Listar("usp_Reporte_BuscarParaEntrega", Mapeo.MapearReporte, P("@Texto", texto));

        public List<Reporte> Consultar(DateTime desde, DateTime hasta, string? dni, string? estado) => Db.Listar("usp_Reporte_Consultar", Mapeo.MapearReporte,
            P("@Desde", desde.Date), P("@Hasta", hasta.Date), P("@Dni", dni), P("@Estado", estado));

        public void RegistrarEntrega(Entrega e) => Ejecutar("usp_Entrega_Registrar", P("@IdReporte", e.IdReporte), P("@NombreRecibe", e.NombreRecibe),
            P("@DniRecibe", e.DniRecibe), P("@Relacion", e.Relacion));
    }
}
