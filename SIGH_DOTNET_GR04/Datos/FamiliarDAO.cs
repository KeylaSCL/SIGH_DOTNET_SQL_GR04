using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using SIGH_GR04.Models;
using SIGH_GR04.Util;

namespace SIGH_GR04.Datos
{
    /// <summary>Trabaja sobre la tabla original GHCON_CONTA.</summary>
    public class FamiliarDAO
    {
        public List<Familiar> Listar(int pacienteCodigo)
        {
            const string sql = "SELECT GHCON_CODIGO, GHPAC_CODIGO, GHCON_NOMBRE, GHCON_PARENT, GHCON_TELEFO "
                             + "FROM GHCON_CONTA WHERE GHPAC_CODIGO = @codigo ORDER BY GHCON_CODIGO";
            var lista = new List<Familiar>();
            using (var cn = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@codigo", pacienteCodigo);
                using (var rs = cmd.ExecuteReader())
                {
                    while (rs.Read())
                    {
                        lista.Add(new Familiar
                        {
                            Codigo = rs.GetInt32(0),
                            PacienteCodigo = rs.GetInt32(1),
                            Nombre = rs.GetString(2),
                            Parentesco = rs.GetString(3),
                            Telefono = rs.GetString(4)
                        });
                    }
                }
            }
            return lista;
        }

        public void Insertar(Familiar f)
        {
            const string sql = "INSERT INTO GHCON_CONTA (GHCON_CODIGO, GHPAC_CODIGO, GHCON_NOMBRE, GHCON_PARENT, GHCON_TELEFO) "
                             + "VALUES (@codigo, @pac, @nombre, @parent, @telefo)";
            using (var cn = ConexionBD.ObtenerConexion())
            using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
            {
                int codigo = SecuenciaUtil.Siguiente(cn, tx, "GHCON_CONTA", "GHCON_CODIGO");
                using (var cmd = new SqlCommand(sql, cn, tx))
                {
                    cmd.Parameters.AddWithValue("@codigo", codigo);
                    cmd.Parameters.AddWithValue("@pac", f.PacienteCodigo);
                    cmd.Parameters.AddWithValue("@nombre", f.Nombre);
                    cmd.Parameters.AddWithValue("@parent", f.Parentesco);
                    cmd.Parameters.AddWithValue("@telefo", f.Telefono);
                    cmd.ExecuteNonQuery();
                }
                tx.Commit();
                f.Codigo = codigo;
            }
        }

        public int Actualizar(Familiar f)
        {
            const string sql = "UPDATE GHCON_CONTA SET GHCON_NOMBRE = @nombre, GHCON_PARENT = @parent, GHCON_TELEFO = @telefo "
                             + "WHERE GHCON_CODIGO = @codigo AND GHPAC_CODIGO = @pac";
            using (var cn = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@nombre", f.Nombre);
                cmd.Parameters.AddWithValue("@parent", f.Parentesco);
                cmd.Parameters.AddWithValue("@telefo", f.Telefono);
                cmd.Parameters.AddWithValue("@codigo", f.Codigo);
                cmd.Parameters.AddWithValue("@pac", f.PacienteCodigo);
                return cmd.ExecuteNonQuery();
            }
        }

        public int Eliminar(int codigo, int pacienteCodigo)
        {
            const string sql = "DELETE FROM GHCON_CONTA WHERE GHCON_CODIGO = @codigo AND GHPAC_CODIGO = @pac";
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
