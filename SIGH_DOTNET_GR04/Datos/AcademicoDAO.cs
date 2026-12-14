using System.Collections.Generic;
using System.Data.SqlClient;
using SIGH_GR04.Models;

namespace SIGH_GR04.Datos
{
    public class AcademicoDAO
    {
        public List<Academico> Listar(int pacienteCodigo)
        {
            const string sql = "SELECT GHACA_CODIGO, GHPAC_CODIGO, GHACA_NIVEL, GHACA_INSTIT, GHACA_TITULO "
                             + "FROM GHACA_ACADE WHERE GHPAC_CODIGO = @codigo ORDER BY GHACA_CODIGO";
            var lista = new List<Academico>();
            using (var cn = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@codigo", pacienteCodigo);
                using (var rs = cmd.ExecuteReader())
                {
                    while (rs.Read())
                    {
                        lista.Add(new Academico
                        {
                            Codigo = rs.GetInt32(0),
                            PacienteCodigo = rs.GetInt32(1),
                            Nivel = rs.GetString(2),
                            Institucion = rs.GetString(3),
                            Titulo = rs.GetString(4)
                        });
                    }
                }
            }
            return lista;
        }

        public void Insertar(Academico a)
        {
            const string sql = "INSERT INTO GHACA_ACADE (GHPAC_CODIGO, GHACA_NIVEL, GHACA_INSTIT, GHACA_TITULO) "
                             + "VALUES (@pac, @nivel, @instit, @titulo)";
            using (var cn = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@pac", a.PacienteCodigo);
                cmd.Parameters.AddWithValue("@nivel", a.Nivel);
                cmd.Parameters.AddWithValue("@instit", a.Institucion);
                cmd.Parameters.AddWithValue("@titulo", a.Titulo);
                cmd.ExecuteNonQuery();
            }
        }

        public int Actualizar(Academico a)
        {
            const string sql = "UPDATE GHACA_ACADE SET GHACA_NIVEL = @nivel, GHACA_INSTIT = @instit, GHACA_TITULO = @titulo "
                             + "WHERE GHACA_CODIGO = @codigo AND GHPAC_CODIGO = @pac";
            using (var cn = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@nivel", a.Nivel);
                cmd.Parameters.AddWithValue("@instit", a.Institucion);
                cmd.Parameters.AddWithValue("@titulo", a.Titulo);
                cmd.Parameters.AddWithValue("@codigo", a.Codigo);
                cmd.Parameters.AddWithValue("@pac", a.PacienteCodigo);
                return cmd.ExecuteNonQuery();
            }
        }

        public int Eliminar(int codigo, int pacienteCodigo)
        {
            const string sql = "DELETE FROM GHACA_ACADE WHERE GHACA_CODIGO = @codigo AND GHPAC_CODIGO = @pac";
            using (var cn = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@codigo", codigo);
                cmd.Parameters.AddWithValue("@pac", pacienteCodigo);
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
