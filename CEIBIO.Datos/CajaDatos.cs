using CEIBIO.Entidades;
using static CEIBIO.Datos.Db;

namespace CEIBIO.Datos
{
    public class CajaDatos
    {
        public int Cobrar(int idAtencion, int idMedioPago, decimal? montoRecibido, string? numeroOperacion) => Entero("usp_Caja_Cobrar",
            P("@IdAtencion", idAtencion), P("@IdMedioPago", idMedioPago), P("@MontoRecibido", montoRecibido), P("@NumeroOperacion", numeroOperacion));

        public Comprobante? ObtenerComprobante(int idComprobante)
        {
            var c = Obtener("usp_Comprobante_ObtenerPorId", Mapeo.MapearComprobante, P("@IdComprobante", idComprobante));
            if (c != null) c.Detalle = new AtencionDatos().ListarExamenes(c.IdAtencion);
            return c;
        }

        public List<Comprobante> ConsultarComprobantes(DateTime desde, DateTime hasta, string? dni) => Db.Listar("usp_Comprobante_Consultar", Mapeo.MapearComprobante,
            P("@Desde", desde.Date), P("@Hasta", hasta.Date), P("@Dni", dni));

        public void AnularComprobante(int idComprobante, string motivo) => Ejecutar("usp_Comprobante_Anular", P("@IdComprobante", idComprobante), P("@Motivo", motivo));

        public List<Comprobante> Recaudacion(DateTime fecha) => Db.Listar("usp_Caja_Recaudacion", Mapeo.MapearComprobante, P("@Fecha", fecha.Date));
    }
}
