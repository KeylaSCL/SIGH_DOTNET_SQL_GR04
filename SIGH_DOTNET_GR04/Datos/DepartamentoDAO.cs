using System.Collections.Generic;
using System.Data.SqlClient;
using SIGH_GR04.Models;

namespace SIGH_GR04.Datos
{
    public class DepartamentoDAO
    {
        public List<Departamento> Listar()
        {
            const string sql = "SELECT PEDEP_CODIGO, PEDEP_DESCRI FROM PEDEP_DEPAR ORDER BY PEDEP_CODIGO";
            var lista = new List<Departamento>();
            using (var cn = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            using (var rs = cmd.ExecuteReader())
            {
                while (rs.Read())
                {
                    lista.Add(new Departamento(rs.GetString(0).Trim(), rs.GetString(1)));
                }
            }
            return lista;
        }

        public bool Existe(string codigo)
        {
            // En SQL Server, CHAR(3) ignora los espacios finales al comparar.
            const string sql = "SELECT 1 FROM PEDEP_DEPAR WHERE PEDEP_CODIGO = @codigo";
            using (var cn = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@codigo", (codigo ?? "").Trim());
                return cmd.ExecuteScalar() != null;
            }
        }

        public void Insertar(Departamento d)
        {
            const string sql = "INSERT INTO PEDEP_DEPAR (PEDEP_CODIGO, PEDEP_DESCRI) VALUES (@codigo, @descri)";
            using (var cn = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@codigo", d.Codigo);
                cmd.Parameters.AddWithValue("@descri", d.Descripcion);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Modifica solamente la descripción. Devuelve el número de filas afectadas.</summary>
        public int Actualizar(Departamento d)
        {
            const string sql = "UPDATE PEDEP_DEPAR SET PEDEP_DESCRI = @descri WHERE PEDEP_CODIGO = @codigo";
            using (var cn = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@descri", d.Descripcion);
                cmd.Parameters.AddWithValue("@codigo", (d.Codigo ?? "").Trim());
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Elimina SOLO el departamento solicitado.</summary>
        public int Eliminar(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
            {
                return 0;
            }
            const string sql = "DELETE FROM PEDEP_DEPAR WHERE PEDEP_CODIGO = @codigo";
            using (var cn = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@codigo", codigo.Trim());
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
