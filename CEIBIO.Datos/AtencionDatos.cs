using CEIBIO.Entidades;
using static CEIBIO.Datos.Db;

namespace CEIBIO.Datos
{
    public class PacienteDatos
    {
        public Paciente? BuscarPorDni(string dni) => Obtener("usp_Paciente_BuscarPorDni", Mapeo.MapearPaciente, P("@Dni", dni));
        public Paciente? ObtenerPorId(int id) => Obtener("usp_Paciente_ObtenerPorId", Mapeo.MapearPaciente, P("@IdPaciente", id));

        public int Insertar(Paciente p) => Entero("usp_Paciente_Insertar", P("@Dni", p.Dni), P("@Nombres", p.Nombres), P("@Apellidos", p.Apellidos),
            P("@FechaNacimiento", p.FechaNacimiento.Date), P("@Sexo", p.Sexo), P("@Direccion", p.Direccion), P("@Telefono", p.Telefono));

        public void Actualizar(Paciente p) => Ejecutar("usp_Paciente_Actualizar", P("@IdPaciente", p.IdPaciente), P("@Nombres", p.Nombres), P("@Apellidos", p.Apellidos),
            P("@FechaNacimiento", p.FechaNacimiento.Date), P("@Sexo", p.Sexo), P("@Direccion", p.Direccion), P("@Telefono", p.Telefono));

        public List<Atencion> ListarAtenciones(int idPaciente) => Db.Listar("usp_Paciente_ListarAtenciones", Mapeo.MapearAtencion, P("@IdPaciente", idPaciente));
        public List<Paciente> Listar(string filtro) => Db.Listar("usp_Paciente_Listar", Mapeo.MapearPaciente, P("@Filtro", filtro));
        public void CambiarEstado(int id, bool habilitado) => Ejecutar("usp_Paciente_CambiarEstado", P("@IdPaciente", id), P("@Habilitado", habilitado));
    }

    public class AtencionDatos
    {
        public int Registrar(Atencion a, IEnumerable<int> idExamenes, VisitaDomiciliaria? v) => Entero("usp_Atencion_Registrar",
            P("@IdPaciente", a.IdPaciente), P("@Modalidad", a.Modalidad), P("@IdConvenio", a.IdConvenio), P("@IdExamenes", Lista(idExamenes)),
            P("@HorasAyuno", a.HorasAyuno), P("@Medicamentos", a.Medicamentos),
            P("@Direccion", v?.Direccion), P("@Referencia", v?.Referencia), P("@Telefono", v?.Telefono), P("@FechaProgramada", v?.FechaProgramada.Date));

        public Atencion? ObtenerPorId(int id) => Obtener("usp_Atencion_ObtenerPorId", Mapeo.MapearAtencion, P("@IdAtencion", id));
        public List<AtencionExamen> ListarExamenes(int idAtencion) => Db.Listar("usp_Atencion_ListarExamenes", Mapeo.MapearAtencionExamen, P("@IdAtencion", idAtencion));
        public List<Atencion> ListarPorEstado(string estado) => Db.Listar("usp_Atencion_ListarPorEstado", Mapeo.MapearAtencion, P("@Estado", estado));

        public List<Atencion> Consultar(DateTime desde, DateTime hasta, string? estado, string? dni) => Db.Listar("usp_Atencion_Consultar", Mapeo.MapearAtencion,
            P("@Desde", desde.Date), P("@Hasta", hasta.Date), P("@Estado", estado), P("@Dni", dni));

        public void Anular(int idAtencion, string motivo) => Ejecutar("usp_Atencion_Anular", P("@IdAtencion", idAtencion), P("@Motivo", motivo));
    }

    public class VisitaDatos
    {
        public List<VisitaDomiciliaria> Listar(DateTime desde, DateTime hasta, string? estado) => Db.Listar("usp_Visita_Listar", Mapeo.MapearVisita,
            P("@Desde", desde.Date), P("@Hasta", hasta.Date), P("@Estado", estado));

        public List<VisitaDomiciliaria> ListarDelDia(DateTime fecha) => Db.Listar("usp_Visita_ListarDelDia", Mapeo.MapearVisita, P("@Fecha", fecha.Date));
        public VisitaDomiciliaria? ObtenerPorAtencion(int idAtencion) => Obtener("usp_Visita_ObtenerPorAtencion", Mapeo.MapearVisita, P("@IdAtencion", idAtencion));

        public void Reprogramar(VisitaDomiciliaria v) => Ejecutar("usp_Visita_Reprogramar", P("@IdVisita", v.IdVisita), P("@Direccion", v.Direccion),
            P("@Referencia", v.Referencia), P("@Telefono", v.Telefono), P("@FechaProgramada", v.FechaProgramada.Date), P("@Motivo", v.Motivo));

        public void MarcarNoRealizada(int idVisita, string motivo) => Ejecutar("usp_Visita_NoRealizada", P("@IdVisita", idVisita), P("@Motivo", motivo));
    }
}
