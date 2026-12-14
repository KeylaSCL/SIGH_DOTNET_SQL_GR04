using System.Data.SqlClient;
using SIGH_GR04.Models;

namespace SIGH_GR04.Datos
{
    public class UsuarioDAO
    {
        public Usuario BuscarPorCodigo(string codigo)
        {
            const string sql = "SELECT XEUSU_CODIGO, PEPER_CODIGO, XEEST_CODIGO, XEUSU_PASWD, XEUSU_INTFAL "
                             + "FROM XEUSU_USUAR WHERE XEUSU_CODIGO = @codigo";
            using (var cn = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@codigo", codigo);
                using (var rs = cmd.ExecuteReader())
                {
                    if (!rs.Read())
                    {
                        return null;
                    }
                    return new Usuario
                    {
                        Codigo = rs.GetString(0),
                        CodigoPersona = rs.IsDBNull(1) ? null : rs.GetString(1),
                        CodigoEstado = rs.GetString(2),
                        ContrasenaAlmacenada = rs.GetString(3),
                        IntentosFallidos = rs.GetInt32(4)
                    };
                }
            }
        }
    }
}
