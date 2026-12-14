using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using SIGH_GR04.Models;

namespace SIGH_GR04.Datos
{
    /// <summary>
    /// Asignación de usuarios a perfiles y de opciones del menú a perfiles
    /// (equivale a CD_Seguridad + CD_Permisos del proyecto de referencia).
    /// Una asignación activa es la que tiene la fecha de retiro (FECRET) en NULL.
    /// </summary>
    public class SeguridadDAO
    {
        /// <summary>Perfil por defecto de quien no tiene perfil (no ve ningún módulo).</summary>
        public const string PERFIL_INVITADO = "INV";
        /// <summary>Perfil administrador: siempre conserva la opción de asignar perfiles.</summary>
        public const string PERFIL_ADMIN = "ADM";
        public const string OPCION_PERFILES = "PER";
        public const string OPCION_OPCIONES = "AOP";
        /// <summary>Opciones que el Administrador nunca pierde (para no quedar sin quien administre la seguridad).</summary>
        public static readonly string[] OPCIONES_SEGURIDAD = { OPCION_PERFILES, OPCION_OPCIONES };

        // ------------------------------------------------------------ PERFILES
        public List<Perfil> ListarPerfiles()
        {
            const string sql =
                "SELECT p.XEPER_CODIGO, p.XEPER_DESCRI, p.XEPER_OBSER, "
              + "       (SELECT COUNT(*) FROM XEUXP_USUPE x WHERE x.XEPER_CODIGO = p.XEPER_CODIGO AND x.XEUXP_FECRET IS NULL), "
              + "       (SELECT COUNT(*) FROM XEOXP_OPCPE o WHERE o.XEPER_CODIGO = p.XEPER_CODIGO AND o.XEOXP_FECRET IS NULL) "
              + "FROM XEPER_PERFI p ORDER BY CASE WHEN p.XEPER_CODIGO = 'INV' THEN 1 ELSE 0 END, p.XEPER_DESCRI";
            var lista = new List<Perfil>();
            using (var cn = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            using (var rs = cmd.ExecuteReader())
            {
                while (rs.Read())
                {
                    lista.Add(new Perfil
                    {
                        Codigo = rs.GetString(0).Trim(),
                        Descripcion = rs.GetString(1),
                        Observacion = rs.IsDBNull(2) ? null : rs.GetString(2),
                        TotalUsuarios = rs.GetInt32(3),
                        TotalOpciones = rs.GetInt32(4)
                    });
                }
            }
            return lista;
        }

        public static readonly string[] OPCIONES_COMUNES = { "CON", "SAL", "CPW", "ACE", "AYL" };

        public bool ExistePerfil(string codigo)
        {
            const string sql = "SELECT 1 FROM XEPER_PERFI WHERE XEPER_CODIGO = @codigo";
            using (var cn = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.Add("@codigo", SqlDbType.Char, 8).Value = (codigo ?? "").Trim();
                return cmd.ExecuteScalar() != null;
            }
        }

        /// <summary>Crea el perfil y le asigna las opciones comunes en una transacción.</summary>
        public void InsertarPerfil(Perfil p)
        {
            const string sqlPerfil =
                "INSERT INTO XEPER_PERFI (XEPER_CODIGO, XEPER_DESCRI, XEPER_OBSER) VALUES (@codigo, @descri, @obser)";
            const string sqlOpcion =
                "INSERT INTO XEOXP_OPCPE (XEOPC_CODIGO, XEPER_CODIGO, XEOXP_FECASI) "
              + "SELECT XEOPC_CODIGO, @perfil, GETDATE() FROM XEOPC_OPCIO WHERE XEOPC_CODIGO = @opc";
            using (var cn = ConexionBD.ObtenerConexion())
            using (var tx = cn.BeginTransaction())
            {
                try
                {
                    using (var cmd = new SqlCommand(sqlPerfil, cn, tx))
                    {
                        cmd.Parameters.Add("@codigo", SqlDbType.Char, 8).Value = p.Codigo;
                        cmd.Parameters.AddWithValue("@descri", p.Descripcion);
                        cmd.Parameters.AddWithValue("@obser", ConexionBD.Valor(p.Observacion));
                        cmd.ExecuteNonQuery();
                    }
                    foreach (string opcion in OPCIONES_COMUNES)
                    {
                        using (var cmdOpc = new SqlCommand(sqlOpcion, cn, tx))
                        {
                            cmdOpc.Parameters.Add("@perfil", SqlDbType.Char, 8).Value = p.Codigo;
                            cmdOpc.Parameters.Add("@opc", SqlDbType.Char, 3).Value = opcion;
                            cmdOpc.ExecuteNonQuery();
                        }
                    }
                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public int ActualizarPerfil(Perfil p)
        {
            const string sql = "UPDATE XEPER_PERFI SET XEPER_DESCRI = @descri, XEPER_OBSER = @obser WHERE XEPER_CODIGO = @codigo";
            using (var cn = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@descri", p.Descripcion);
                cmd.Parameters.AddWithValue("@obser", ConexionBD.Valor(p.Observacion));
                cmd.Parameters.Add("@codigo", SqlDbType.Char, 8).Value = (p.Codigo ?? "").Trim();
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Perfil activo del usuario; INV si no tiene ninguno.</summary>
        public string PerfilDeUsuario(string usuario)
        {
            const string sql = "SELECT XEPER_CODIGO FROM XEUXP_USUPE WHERE XEUSU_CODIGO = @usu AND XEUXP_FECRET IS NULL";
            using (var cn = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@usu", usuario ?? "");
                object r = cmd.ExecuteScalar();
                return r == null ? PERFIL_INVITADO : ((string)r).Trim();
            }
        }

        /// <summary>Códigos de opción que el usuario puede usar (según su perfil activo).</summary>
        public HashSet<string> OpcionesDeUsuario(string usuario)
        {
            // Igual que ObtenerOpcionesUsuario() del taller: INNER JOIN usuario-perfil / perfil-opción,
            // solo relaciones vigentes (FECRET IS NULL) y DISTINCT para no repetir opciones.
            const string sql =
                "SELECT DISTINCT o.XEOPC_CODIGO "
              + "FROM XEUXP_USUPE u "
              + "INNER JOIN XEOXP_OPCPE o ON o.XEPER_CODIGO = u.XEPER_CODIGO "
              + "WHERE u.XEUSU_CODIGO = @usu "
              + "  AND u.XEUXP_FECRET IS NULL "
              + "  AND o.XEOXP_FECRET IS NULL";
            var opciones = new HashSet<string>();
            using (var cn = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@usu", usuario ?? "");
                using (var rs = cmd.ExecuteReader())
                {
                    while (rs.Read())
                    {
                        opciones.Add(rs.GetString(0).Trim());
                    }
                }
            }
            return opciones;
        }

        // ------------------------------------------------------------ USUARIOS (pestaña 1)
        /// <summary>Usuarios con el perfil activo (lista derecha "Asignados").</summary>
        public List<UsuarioPerfil> ObtenerAsignados(string perfil)
        {
            return ListarUsuarios(perfil, true);
        }

        /// <summary>Usuarios activos que NO tienen este perfil (lista izquierda "Disponibles").</summary>
        public List<UsuarioPerfil> ObtenerNoAsignados(string perfil)
        {
            return ListarUsuarios(perfil, false);
        }

        private static List<UsuarioPerfil> ListarUsuarios(string perfil, bool asignados)
        {
            string sql =
                "SELECT u.XEUSU_CODIGO, p.XEPER_DESCRI, u.XEEST_CODIGO "
              + "FROM XEUSU_USUAR u "
              + "LEFT JOIN XEUXP_USUPE x ON x.XEUSU_CODIGO = u.XEUSU_CODIGO AND x.XEUXP_FECRET IS NULL "
              + "LEFT JOIN XEPER_PERFI p ON p.XEPER_CODIGO = x.XEPER_CODIGO "
              + (asignados
                    ? "WHERE x.XEPER_CODIGO = @perfil "
                    : "WHERE (x.XEPER_CODIGO IS NULL OR x.XEPER_CODIGO <> @perfil) AND u.XEEST_CODIGO = 'A' ")
              + "ORDER BY u.XEUSU_CODIGO";
            var lista = new List<UsuarioPerfil>();
            using (var cn = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.Add("@perfil", SqlDbType.Char, 8).Value = perfil;
                using (var rs = cmd.ExecuteReader())
                {
                    while (rs.Read())
                    {
                        lista.Add(new UsuarioPerfil
                        {
                            Usuario = rs.GetString(0),
                            PerfilActual = rs.IsDBNull(1) ? null : rs.GetString(1),
                            Activo = rs.GetString(2) == "A"
                        });
                    }
                }
            }
            return lista;
        }

        /// <summary>
        /// Asigna el perfil a los usuarios. Cada usuario tiene un solo perfil activo:
        /// el anterior se retira (XEUXP_FECRET = ahora) y se inserta el nuevo, en una transacción.
        /// </summary>
        public int Asignar(IEnumerable<string> usuarios, string perfil)
        {
            const string retirar =
                "UPDATE XEUXP_USUPE SET XEUXP_FECRET = GETDATE() "
              + "WHERE XEUSU_CODIGO = @usu AND XEUXP_FECRET IS NULL AND XEPER_CODIGO <> @perfil";
            const string insertar =
                "IF NOT EXISTS (SELECT 1 FROM XEUXP_USUPE WHERE XEUSU_CODIGO = @usu AND XEUXP_FECRET IS NULL) "
              + "INSERT INTO XEUXP_USUPE (XEUSU_CODIGO, XEPER_CODIGO, XEUXP_FECASI) VALUES (@usu, @perfil, GETDATE())";
            int total = 0;
            using (var cn = ConexionBD.ObtenerConexion())
            using (var tx = cn.BeginTransaction())
            {
                try
                {
                    foreach (string usuario in usuarios.Distinct())
                    {
                        using (var cmd = new SqlCommand(retirar + "; " + insertar, cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@usu", usuario);
                            cmd.Parameters.Add("@perfil", SqlDbType.Char, 8).Value = perfil;
                            cmd.ExecuteNonQuery();
                            total++;
                        }
                    }
                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
            return total;
        }

        /// <summary>Retirar del perfil = pasar a "Invitado / Por asignar" (igual que DesasignarRol).</summary>
        public int Desasignar(IEnumerable<string> usuarios)
        {
            return Asignar(usuarios, PERFIL_INVITADO);
        }

        // ------------------------------------------------------------ OPCIONES DEL MENÚ (pestaña 2)
        /// <summary>Árbol Sistema -> Opciones, marcando las que el perfil tiene activas.</summary>
        public List<SistemaMenu> ObtenerArbol(string perfil)
        {
            const string sql =
                "SELECT s.XESIS_CODIGO, s.XESIS_DESCRI, o.XEOPC_CODIGO, o.XEOPC_DESCRI, "
              + "       CASE WHEN EXISTS (SELECT 1 FROM XEOXP_OPCPE x WHERE x.XEOPC_CODIGO = o.XEOPC_CODIGO "
              + "                         AND x.XEPER_CODIGO = @perfil AND x.XEOXP_FECRET IS NULL) THEN 1 ELSE 0 END "
              + "FROM XESIS_SISTE s JOIN XEOPC_OPCIO o ON o.XESIS_CODIGO = s.XESIS_CODIGO "
              + "ORDER BY s.XESIS_ORDEN, s.XESIS_CODIGO, o.XEOPC_ORDEN, o.XEOPC_DESCRI";
            var arbol = new List<SistemaMenu>();
            using (var cn = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.Add("@perfil", SqlDbType.Char, 8).Value = perfil;
                using (var rs = cmd.ExecuteReader())
                {
                    SistemaMenu actual = null;
                    while (rs.Read())
                    {
                        string sis = rs.GetString(0).Trim();
                        if (actual == null || actual.Codigo != sis)
                        {
                            actual = new SistemaMenu { Codigo = sis, Nombre = rs.GetString(1) };
                            arbol.Add(actual);
                        }
                        actual.Opciones.Add(new OpcionMenu
                        {
                            Codigo = rs.GetString(2).Trim(),
                            Nombre = rs.GetString(3),
                            Activo = rs.GetInt32(4) == 1
                        });
                    }
                }
            }
            return arbol;
        }

        /// <summary>
        /// Guarda los permisos del perfil: retira (XEOXP_FECRET = ahora) los que ya no están marcados
        /// e inserta los nuevos. Igual que GuardarPermisos del proyecto de referencia.
        /// </summary>
        public void GuardarPermisos(string perfil, ICollection<string> opciones)
        {
            using (var cn = ConexionBD.ObtenerConexion())
            using (var tx = cn.BeginTransaction())
            {
                try
                {
                    var actuales = new HashSet<string>();
                    using (var cmd = new SqlCommand(
                        "SELECT XEOPC_CODIGO FROM XEOXP_OPCPE WHERE XEPER_CODIGO = @perfil AND XEOXP_FECRET IS NULL", cn, tx))
                    {
                        cmd.Parameters.Add("@perfil", SqlDbType.Char, 8).Value = perfil;
                        using (var rs = cmd.ExecuteReader())
                        {
                            while (rs.Read())
                            {
                                actuales.Add(rs.GetString(0).Trim());
                            }
                        }
                    }

                    // A. Retirar los que ya no están marcados (borrado lógico)
                    foreach (string codigo in actuales.Where(c => !opciones.Contains(c)))
                    {
                        using (var cmd = new SqlCommand(
                            "UPDATE XEOXP_OPCPE SET XEOXP_FECRET = GETDATE() "
                          + "WHERE XEPER_CODIGO = @perfil AND XEOPC_CODIGO = @opc AND XEOXP_FECRET IS NULL", cn, tx))
                        {
                            cmd.Parameters.Add("@perfil", SqlDbType.Char, 8).Value = perfil;
                            cmd.Parameters.Add("@opc", SqlDbType.Char, 3).Value = codigo;
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // B. Insertar los nuevos marcados
                    foreach (string codigo in opciones.Where(c => !actuales.Contains(c)))
                    {
                        using (var cmd = new SqlCommand(
                            "INSERT INTO XEOXP_OPCPE (XEOPC_CODIGO, XEPER_CODIGO, XEOXP_FECASI) VALUES (@opc, @perfil, GETDATE())", cn, tx))
                        {
                            cmd.Parameters.Add("@perfil", SqlDbType.Char, 8).Value = perfil;
                            cmd.Parameters.Add("@opc", SqlDbType.Char, 3).Value = codigo;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }
    }
}
