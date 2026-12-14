using System.Collections.Generic;
using System.Data.SqlClient;
using SIGH_GR04.Models;

namespace SIGH_GR04.Datos
{
    public class CargoDAO
    {
        /// <summary>Lista los cargos junto con la descripción de su departamento.</summary>
        public List<Cargo> Listar()
        {
            const string sql = "SELECT c.PECAR_CODIGO, c.PECAR_DESCRI, c.PEDEP_CODIGO, d.PEDEP_DESCRI "
                             + "FROM PECAR_CARGO c "
                             + "INNER JOIN PEDEP_DEPAR d ON d.PEDEP_CODIGO = c.PEDEP_CODIGO "
                             + "ORDER BY c.PECAR_CODIGO";
            var lista = new List<Cargo>();
            using (var cn = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            using (var rs = cmd.ExecuteReader())
            {
                while (rs.Read())
                {
                    lista.Add(new Cargo(rs.GetString(0).Trim(), rs.GetString(1),
                                        rs.GetString(2).Trim(), rs.GetString(3)));
                }
            }
            return lista;
        }

        public bool Existe(string codigo)
        {
            const string sql = "SELECT 1 FROM PECAR_CARGO WHERE PECAR_CODIGO = @codigo";
            using (var cn = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@codigo", (codigo ?? "").Trim());
                return cmd.ExecuteScalar() != null;
            }
        }

        public void Insertar(Cargo c)
        {
            const string sql = "INSERT INTO PECAR_CARGO (PECAR_CODIGO, PEDEP_CODIGO, PECAR_DESCRI) "
                             + "VALUES (@codigo, @dep, @descri)";
            using (var cn = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@codigo", c.Codigo);
                cmd.Parameters.AddWithValue("@dep", c.DepartamentoCodigo);
                cmd.Parameters.AddWithValue("@descri", c.Descripcion);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Modifica descripción y departamento. El código no cambia.</summary>
        public int Actualizar(Cargo c)
        {
            const string sql = "UPDATE PECAR_CARGO SET PEDEP_CODIGO = @dep, PECAR_DESCRI = @descri "
                             + "WHERE PECAR_CODIGO = @codigo";
            using (var cn = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@dep", c.DepartamentoCodigo);
                cmd.Parameters.AddWithValue("@descri", c.Descripcion);
                cmd.Parameters.AddWithValue("@codigo", c.Codigo.Trim());
                return cmd.ExecuteNonQuery();
            }
        }

        public int Eliminar(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
            {
                return 0;
            }
            const string sql = "DELETE FROM PECAR_CARGO WHERE PECAR_CODIGO = @codigo";
            using (var cn = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@codigo", codigo.Trim());
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
