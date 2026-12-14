using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using SIGH_GR04.Models;
using SIGH_GR04.Util;

namespace SIGH_GR04.Datos
{
    public class PacienteDAO
    {
        private const string COLUMNAS =
            "GHPAC_CODIGO, GHPAC_IDHOSP, GHPAC_TIPDOC, GHPAC_NUMDOC, GHPAC_NOMBRE, GHPAC_APELLI, "
          + "GHPAC_FECNAC, GHPAC_TELEFO, GHPAC_EMAIL, GHPAC_DIRECC, GHPAC_FECREG, GHPAC_ESTREG";

        public List<Paciente> Listar()
        {
            string sql = "SELECT " + COLUMNAS + " FROM GHPAC_PACIE ORDER BY GHPAC_APELLI, GHPAC_NOMBRE";
            var lista = new List<Paciente>();
            using (var cn = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            using (var rs = cmd.ExecuteReader())
            {
                while (rs.Read())
                {
                    lista.Add(Mapear(rs));
                }
            }
            return lista;
        }

        public Paciente BuscarPorCodigo(int codigo)
        {
            string sql = "SELECT " + COLUMNAS + " FROM GHPAC_PACIE WHERE GHPAC_CODIGO = @codigo";
            using (var cn = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@codigo", codigo);
                using (var rs = cmd.ExecuteReader())
                {
                    return rs.Read() ? Mapear(rs) : null;
                }
            }
        }

        /// <summary>excluir = código del paciente que se está editando (o null al registrar).</summary>
        public bool ExisteDocumento(string tipo, string numero, int? excluir)
        {
            string sql = "SELECT 1 FROM GHPAC_PACIE WHERE GHPAC_TIPDOC = @tipo AND GHPAC_NUMDOC = @numero"
                       + (excluir.HasValue ? " AND GHPAC_CODIGO <> @excluir" : "");
            using (var cn = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@tipo", tipo);
                cmd.Parameters.AddWithValue("@numero", numero);
                if (excluir.HasValue)
                {
                    cmd.Parameters.AddWithValue("@excluir", excluir.Value);
                }
                return cmd.ExecuteScalar() != null;
            }
        }

        /// <summary>Genera código e identificador hospitalario (PAC-000001) y los deja en el objeto.</summary>
        public int Insertar(Paciente p)
        {
            string sql = "INSERT INTO GHPAC_PACIE (" + COLUMNAS + ") VALUES "
                       + "(@codigo, @idhosp, @tipdoc, @numdoc, @nombre, @apelli, @fecnac, @telefo, @email, @direcc, @fecreg, @estreg)";
            using (var cn = ConexionBD.ObtenerConexion())
            using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
            {
                // El bloqueo UPDLOCK/HOLDLOCK de SecuenciaUtil evita que dos usuarios obtengan el mismo código.
                int codigo = SecuenciaUtil.Siguiente(cn, tx, "GHPAC_PACIE", "GHPAC_CODIGO");
                string idHosp = string.Format("PAC-{0:000000}", codigo);
                using (var cmd = new SqlCommand(sql, cn, tx))
                {
                    cmd.Parameters.AddWithValue("@codigo", codigo);
                    cmd.Parameters.AddWithValue("@idhosp", idHosp);
                    cmd.Parameters.Add("@tipdoc", SqlDbType.Char, 3).Value = ConexionBD.Valor(p.TipoDocumento);
                    cmd.Parameters.Add("@numdoc", SqlDbType.VarChar, 20).Value = ConexionBD.Valor(p.NumeroDocumento);
                    cmd.Parameters.AddWithValue("@nombre", p.Nombres);
                    cmd.Parameters.AddWithValue("@apelli", p.Apellidos);
                    cmd.Parameters.Add("@fecnac", SqlDbType.Date).Value = ConexionBD.Valor(p.FechaNacimiento);
                    cmd.Parameters.AddWithValue("@telefo", ConexionBD.Valor(p.Telefono));
                    cmd.Parameters.AddWithValue("@email", ConexionBD.Valor(p.Email));
                    cmd.Parameters.AddWithValue("@direcc", ConexionBD.Valor(p.Direccion));
                    cmd.Parameters.Add("@fecreg", SqlDbType.DateTime2).Value = p.FechaRegistro ?? DateTime.Now;
                    cmd.Parameters.AddWithValue("@estreg", p.Estado);
                    cmd.ExecuteNonQuery();
                }
                tx.Commit();
                p.Codigo = codigo;
                p.IdHospitalario = idHosp;
                return codigo;
            }
        }

        public int Actualizar(Paciente p)
        {
            const string sql = "UPDATE GHPAC_PACIE SET GHPAC_TIPDOC = @tipdoc, GHPAC_NUMDOC = @numdoc, "
                             + "GHPAC_NOMBRE = @nombre, GHPAC_APELLI = @apelli, GHPAC_FECNAC = @fecnac, "
                             + "GHPAC_TELEFO = @telefo, GHPAC_EMAIL = @email, GHPAC_DIRECC = @direcc, "
                             + "GHPAC_ESTREG = @estreg WHERE GHPAC_CODIGO = @codigo";
            using (var cn = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.Add("@tipdoc", SqlDbType.Char, 3).Value = ConexionBD.Valor(p.TipoDocumento);
                cmd.Parameters.Add("@numdoc", SqlDbType.VarChar, 20).Value = ConexionBD.Valor(p.NumeroDocumento);
                cmd.Parameters.AddWithValue("@nombre", p.Nombres);
                cmd.Parameters.AddWithValue("@apelli", p.Apellidos);
                cmd.Parameters.Add("@fecnac", SqlDbType.Date).Value = ConexionBD.Valor(p.FechaNacimiento);
                cmd.Parameters.AddWithValue("@telefo", ConexionBD.Valor(p.Telefono));
                cmd.Parameters.AddWithValue("@email", ConexionBD.Valor(p.Email));
                cmd.Parameters.AddWithValue("@direcc", ConexionBD.Valor(p.Direccion));
                cmd.Parameters.AddWithValue("@estreg", p.Estado);
                cmd.Parameters.AddWithValue("@codigo", p.Codigo);
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Borra el paciente junto con sus datos generales, académicos y familiares, en una sola
        /// transacción. Si otra tabla lo referencia, se deshace todo (error 547).
        /// </summary>
        public int Eliminar(int codigo)
        {
            using (var cn = ConexionBD.ObtenerConexion())
            using (var tx = cn.BeginTransaction())
            {
                try
                {
                    Borrar(cn, tx, "DELETE FROM GHCON_CONTA WHERE GHPAC_CODIGO = @codigo", codigo);
                    Borrar(cn, tx, "DELETE FROM GHACA_ACADE WHERE GHPAC_CODIGO = @codigo", codigo);
                    Borrar(cn, tx, "DELETE FROM GHDGE_DATGE WHERE GHPAC_CODIGO = @codigo", codigo);
                    int filas = Borrar(cn, tx, "DELETE FROM GHPAC_PACIE WHERE GHPAC_CODIGO = @codigo", codigo);
                    tx.Commit();
                    return filas;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        private static int Borrar(SqlConnection cn, SqlTransaction tx, string sql, int codigo)
        {
            using (var cmd = new SqlCommand(sql, cn, tx))
            {
                cmd.Parameters.AddWithValue("@codigo", codigo);
                return cmd.ExecuteNonQuery();
            }
        }

        private static Paciente Mapear(SqlDataReader rs)
        {
            return new Paciente
            {
                Codigo = rs.GetInt32(0),
                IdHospitalario = rs.GetString(1),
                TipoDocumento = rs.IsDBNull(2) ? null : rs.GetString(2).Trim(),   // documento opcional
                NumeroDocumento = rs.IsDBNull(3) ? null : rs.GetString(3),
                Nombres = rs.GetString(4),
                Apellidos = rs.GetString(5),
                FechaNacimiento = rs.IsDBNull(6) ? (DateTime?)null : rs.GetDateTime(6),
                Telefono = rs.IsDBNull(7) ? null : rs.GetString(7),
                Email = rs.IsDBNull(8) ? null : rs.GetString(8),
                Direccion = rs.IsDBNull(9) ? null : rs.GetString(9),
                FechaRegistro = rs.IsDBNull(10) ? (DateTime?)null : rs.GetDateTime(10),
                Estado = rs.GetString(11)
            };
        }
    }
}
