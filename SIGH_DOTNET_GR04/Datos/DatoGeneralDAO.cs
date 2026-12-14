using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using SIGH_GR04.Models;

namespace SIGH_GR04.Datos
{
    public class DatoGeneralDAO
    {
        public List<Catalogo> ListarGeneros()
        {
            return ListarCatalogo("SELECT PEGEN_CODIGO, PEGEN_DESCRI FROM PEGEN_GENER ORDER BY PEGEN_DESCRI");
        }

        public List<Catalogo> ListarEstadosCiviles()
        {
            return ListarCatalogo("SELECT PEESC_CODIGO, PEESC_DESCRI FROM PEESC_ESTCI ORDER BY PEESC_DESCRI");
        }

        private static List<Catalogo> ListarCatalogo(string sql)
        {
            var lista = new List<Catalogo>();
            using (var cn = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            using (var rs = cmd.ExecuteReader())
            {
                while (rs.Read())
                {
                    lista.Add(new Catalogo(rs.GetString(0).Trim(), rs.GetString(1)));
                }
            }
            return lista;
        }

        /// <summary>Devuelve null si el paciente aún no tiene datos generales.</summary>
        public DatoGeneral Buscar(int pacienteCodigo)
        {
            const string sql = "SELECT PEGEN_CODIGO, PEESC_CODIGO, GHDGE_PESO, GHDGE_ESTATU, GHDGE_TIPSAN, GHDGE_FOTO "
                             + "FROM GHDGE_DATGE WHERE GHPAC_CODIGO = @codigo";
            using (var cn = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@codigo", pacienteCodigo);
                using (var rs = cmd.ExecuteReader())
                {
                    if (!rs.Read())
                    {
                        return null;
                    }
                    return new DatoGeneral
                    {
                        PacienteCodigo = pacienteCodigo,
                        GeneroCodigo = rs.IsDBNull(0) ? null : rs.GetString(0).Trim(),
                        EstadoCivilCodigo = rs.IsDBNull(1) ? null : rs.GetString(1).Trim(),
                        Peso = rs.IsDBNull(2) ? (decimal?)null : rs.GetDecimal(2),
                        Estatura = rs.IsDBNull(3) ? (decimal?)null : rs.GetDecimal(3),
                        TipoSangre = rs.IsDBNull(4) ? null : rs.GetString(4),
                        Foto = rs.IsDBNull(5) ? null : rs.GetString(5)
                    };
                }
            }
        }

        /// <summary>Inserta o actualiza (no modifica la foto). Equivale a ON DUPLICATE KEY UPDATE de MariaDB.</summary>
        public void Guardar(DatoGeneral d)
        {
            const string sql =
                "UPDATE GHDGE_DATGE SET PEGEN_CODIGO = @gen, PEESC_CODIGO = @esc, GHDGE_PESO = @peso, "
              + "GHDGE_ESTATU = @estatu, GHDGE_TIPSAN = @tipsan WHERE GHPAC_CODIGO = @codigo; "
              + "IF @@ROWCOUNT = 0 "
              + "INSERT INTO GHDGE_DATGE (GHPAC_CODIGO, PEGEN_CODIGO, PEESC_CODIGO, GHDGE_PESO, GHDGE_ESTATU, GHDGE_TIPSAN) "
              + "VALUES (@codigo, @gen, @esc, @peso, @estatu, @tipsan);";
            using (var cn = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@codigo", d.PacienteCodigo);
                cmd.Parameters.AddWithValue("@gen", ConexionBD.Valor(d.GeneroCodigo));
                cmd.Parameters.AddWithValue("@esc", ConexionBD.Valor(d.EstadoCivilCodigo));
                AsignarDecimal(cmd, "@peso", d.Peso);
                AsignarDecimal(cmd, "@estatu", d.Estatura);
                cmd.Parameters.AddWithValue("@tipsan", ConexionBD.Valor(d.TipoSangre));
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>nombreArchivo = null quita la foto.</summary>
        public void ActualizarFoto(int pacienteCodigo, string nombreArchivo)
        {
            const string sql =
                "UPDATE GHDGE_DATGE SET GHDGE_FOTO = @foto WHERE GHPAC_CODIGO = @codigo; "
              + "IF @@ROWCOUNT = 0 "
              + "INSERT INTO GHDGE_DATGE (GHPAC_CODIGO, GHDGE_FOTO) VALUES (@codigo, @foto);";
            using (var cn = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@codigo", pacienteCodigo);
                cmd.Parameters.Add("@foto", SqlDbType.VarChar, 100).Value = ConexionBD.Valor(nombreArchivo);
                cmd.ExecuteNonQuery();
            }
        }

        private static void AsignarDecimal(SqlCommand cmd, string nombre, decimal? valor)
        {
            var p = cmd.Parameters.Add(nombre, SqlDbType.Decimal);
            p.Precision = 5;
            p.Scale = 2;
            p.Value = ConexionBD.Valor(valor);
        }
    }
}
