using System.Data.SqlClient;

namespace SIGH_GR04.Util
{
    public static class SecuenciaUtil
    {
        /// <summary>
        /// Siguiente código = MAX + 1. Los nombres de tabla y columna vienen de constantes
        /// del DAO, nunca del usuario.
        /// </summary>
        public static int Siguiente(SqlConnection cn, SqlTransaction tx, string tabla, string columna)
        {
            string sql = "SELECT COALESCE(MAX(" + columna + "), 0) + 1 FROM " + tabla + " WITH (UPDLOCK, HOLDLOCK)";
            using (var cmd = new SqlCommand(sql, cn, tx))
            {
                return (int)cmd.ExecuteScalar();
            }
        }
    }
}
