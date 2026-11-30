using System.Data;
using Microsoft.Data.SqlClient;

namespace CEIBIO.Datos
{
    public class ReglaException : Exception
    {
        public ReglaException(string mensaje, Exception interna) : base(mensaje, interna)
        {
        }
    }

    internal static class Db
    {
        public static SqlParameter P(string nombre, object? valor) => new SqlParameter(nombre, valor ?? DBNull.Value);

        public static List<T> Listar<T>(string procedimiento, Func<SqlDataReader, T> mapear, params SqlParameter[] parametros) => Seguro(() =>
        {
            using var cn = Conexion.Abrir();
            using var cmd = Comando(cn, procedimiento, parametros);
            using var dr = cmd.ExecuteReader();
            var lista = new List<T>();
            while (dr.Read()) lista.Add(mapear(dr));
            return lista;
        });

        public static T? Obtener<T>(string procedimiento, Func<SqlDataReader, T> mapear, params SqlParameter[] parametros) where T : class
        {
            return Listar(procedimiento, mapear, parametros).FirstOrDefault();
        }

        public static void Ejecutar(string procedimiento, params SqlParameter[] parametros) => Seguro(() =>
        {
            using var cn = Conexion.Abrir();
            using var cmd = Comando(cn, procedimiento, parametros);
            cmd.ExecuteNonQuery();
            return 0;
        });

        public static int Entero(string procedimiento, params SqlParameter[] parametros) => Seguro(() =>
        {
            using var cn = Conexion.Abrir();
            using var cmd = Comando(cn, procedimiento, parametros);
            var valor = cmd.ExecuteScalar();
            return valor == null || valor is DBNull ? 0 : Convert.ToInt32(valor);
        });

        public static string Texto(string procedimiento, params SqlParameter[] parametros) => Seguro(() =>
        {
            using var cn = Conexion.Abrir();
            using var cmd = Comando(cn, procedimiento, parametros);
            var valor = cmd.ExecuteScalar();
            return valor == null || valor is DBNull ? string.Empty : Convert.ToString(valor) ?? string.Empty;
        });

        public static string Lista(IEnumerable<int> ids) => string.Join(",", ids.Distinct());

        private static T Seguro<T>(Func<T> accion)
        {
            try
            {
                return accion();
            }
            catch (SqlException ex)
            {
                throw Traducir(ex);
            }
        }

        private static Exception Traducir(SqlException ex)
        {
            if (ex.Number >= 50000) return new ReglaException(ex.Message, ex);
            return ex.Number switch
            {
                2627 or 2601 => new ReglaException("Ya existe un registro con esos datos (DNI, código o nombre repetido).", ex),
                2628 or 8152 => new ReglaException("Uno de los textos ingresados es demasiado largo.", ex),
                547 => new ReglaException("Los datos no cumplen una regla de la base de datos o están relacionados con otros registros.", ex),
                2812 or 207 or 208 => new ReglaException("Falta actualizar la base de datos: ejecute de nuevo 02_CEIBIO_Procedimientos.sql en SQL Server Management Studio.", ex),
                -2 or -1 or 2 or 53 or 4060 or 18456 => new ReglaException("No se pudo conectar con la base de datos CEIBIO_DB. Revise que SQL Server esté encendido y la cadena de conexión en Conexion.cs.", ex),
                _ => ex
            };
        }

        private static SqlCommand Comando(SqlConnection cn, string procedimiento, SqlParameter[] parametros)
        {
            var cmd = new SqlCommand(procedimiento, cn) { CommandType = CommandType.StoredProcedure };
            foreach (var p in parametros) cmd.Parameters.Add(p);
            return cmd;
        }
    }
}
