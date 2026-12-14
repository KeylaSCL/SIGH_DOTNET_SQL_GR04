using System;
using System.Configuration;
using System.Data.SqlClient;

namespace SIGH_GR04.Datos
{
    /// <summary>Abre conexiones a SQL Server usando la cadena "SIGH" de Web.config.</summary>
    public static class ConexionBD
    {
        // Códigos de error de SQL Server usados por las páginas
        public const int ERROR_DUPLICADO = 2627;        // violación de PRIMARY KEY / UNIQUE
        public const int ERROR_DUPLICADO_INDICE = 2601; // índice único duplicado
        public const int ERROR_REFERENCIA = 547;        // violación de FOREIGN KEY
        public const int ERROR_PERMISO = 229;           // permiso denegado sobre el objeto

        public static SqlConnection ObtenerConexion()
        {
            string cadena = ConfigurationManager.ConnectionStrings["SIGH"].ConnectionString;
            var cn = new SqlConnection(cadena);
            cn.Open();
            return cn;
        }

        public static bool EsDuplicado(SqlException e)
        {
            return e.Number == ERROR_DUPLICADO || e.Number == ERROR_DUPLICADO_INDICE;
        }

        /// <summary>Convierte null en DBNull para los parámetros.</summary>
        public static object Valor(object v)
        {
            return v ?? DBNull.Value;
        }
    }
}
