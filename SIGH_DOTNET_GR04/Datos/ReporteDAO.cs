using System.Data;
using System.Data.SqlClient;

namespace SIGH_GR04.Datos
{
    /// <summary>
    /// Consultas de los reportes RDLC (carpeta Reportes). Cada método devuelve un DataTable
    /// cuyo nombre de columnas coincide con los campos (Fields) del DataSet del .rdlc.
    /// </summary>
    public class ReporteDAO
    {
        // ------------------------------------------------------------------ Departamentos
        public DataTable Departamentos()
        {
            return Consultar(
                "SELECT d.PEDEP_CODIGO, d.PEDEP_DESCRI, COUNT(c.PECAR_CODIGO) AS TOTAL_CARGOS "
              + "FROM PEDEP_DEPAR d "
              + "LEFT JOIN PECAR_CARGO c ON c.PEDEP_CODIGO = d.PEDEP_CODIGO "
              + "GROUP BY d.PEDEP_CODIGO, d.PEDEP_DESCRI "
              + "ORDER BY d.PEDEP_CODIGO");
        }

        // ------------------------------------------------------------------ Cargos
        public DataTable Cargos()
        {
            return Consultar(
                "SELECT c.PECAR_CODIGO, c.PECAR_DESCRI, d.PEDEP_CODIGO, d.PEDEP_DESCRI "
              + "FROM PECAR_CARGO c "
              + "INNER JOIN PEDEP_DEPAR d ON d.PEDEP_CODIGO = c.PEDEP_CODIGO "
              + "ORDER BY d.PEDEP_DESCRI, c.PECAR_CODIGO");
        }

        public DataTable CargosPorDepartamento()
        {
            return Consultar(
                "SELECT d.PEDEP_DESCRI AS DEPARTAMENTO, COUNT(c.PECAR_CODIGO) AS TOTAL "
              + "FROM PEDEP_DEPAR d "
              + "LEFT JOIN PECAR_CARGO c ON c.PEDEP_CODIGO = d.PEDEP_CODIGO "
              + "GROUP BY d.PEDEP_CODIGO, d.PEDEP_DESCRI "
              + "ORDER BY TOTAL DESC, d.PEDEP_DESCRI");
        }

        // ------------------------------------------------------------------ Pacientes
        // Edad exacta en años (DATEDIFF(YEAR) solo resta años; se corrige si aún no cumple años).
        private const string DESDE_PACIENTES =
              "FROM GHPAC_PACIE p "
            + "LEFT JOIN GHDGE_DATGE dg ON dg.GHPAC_CODIGO = p.GHPAC_CODIGO "
            + "LEFT JOIN PEGEN_GENER g ON g.PEGEN_CODIGO = dg.PEGEN_CODIGO "
            + "LEFT JOIN PEESC_ESTCI e ON e.PEESC_CODIGO = dg.PEESC_CODIGO "
            + "CROSS APPLY (SELECT CASE WHEN p.GHPAC_FECNAC IS NULL THEN NULL "
            + "    ELSE DATEDIFF(YEAR, p.GHPAC_FECNAC, CAST(GETDATE() AS date)) "
            + "       - CASE WHEN DATEADD(YEAR, DATEDIFF(YEAR, p.GHPAC_FECNAC, CAST(GETDATE() AS date)), p.GHPAC_FECNAC) "
            + "                   > CAST(GETDATE() AS date) THEN 1 ELSE 0 END END AS EDAD) x "
            + "WHERE (@estado IS NULL OR p.GHPAC_ESTREG = @estado) "
            + "  AND (@genero IS NULL OR dg.PEGEN_CODIGO = @genero) ";

        /// <summary>Listado de pacientes. estado: A / I / null; genero: MAS / FEM / OTR / null.</summary>
        public DataTable Pacientes(string estado, string genero)
        {
            return ConsultarPacientes(
                "SELECT p.GHPAC_IDHOSP, p.GHPAC_TIPDOC, p.GHPAC_NUMDOC, p.GHPAC_NOMBRE, p.GHPAC_APELLI, "
              + "       p.GHPAC_TELEFO, p.GHPAC_FECREG, p.GHPAC_ESTREG, x.EDAD, "
              + "       DATEDIFF(DAY, p.GHPAC_FECREG, GETDATE()) AS DIAS_REGISTRO, "
              + "       g.PEGEN_DESCRI AS GENERO, e.PEESC_DESCRI AS ESTADO_CIVIL, dg.GHDGE_TIPSAN AS TIPO_SANGRE, "
              + "       (SELECT COUNT(*) FROM GHCON_CONTA c WHERE c.GHPAC_CODIGO = p.GHPAC_CODIGO) AS CONTACTOS "
              + DESDE_PACIENTES
              + "ORDER BY p.GHPAC_APELLI, p.GHPAC_NOMBRE", estado, genero);
        }

        public DataTable PacientesPorGenero(string estado, string genero)
        {
            return ConsultarPacientes(
                "SELECT COALESCE(g.PEGEN_DESCRI, N'Sin registrar') AS ETIQUETA, 0 AS ORDEN, COUNT(*) AS TOTAL "
              + DESDE_PACIENTES
              + "GROUP BY COALESCE(g.PEGEN_DESCRI, N'Sin registrar') ORDER BY TOTAL DESC", estado, genero);
        }

        public DataTable PacientesPorRangoEdad(string estado, string genero)
        {
            return ConsultarPacientes(
                "SELECT r.ETIQUETA, r.ORDEN, COUNT(*) AS TOTAL "
              + DESDE_PACIENTES.Replace("WHERE", "CROSS APPLY (SELECT CASE "
              + "    WHEN x.EDAD IS NULL THEN 'Sin fecha' WHEN x.EDAD < 13 THEN '0-12' WHEN x.EDAD < 18 THEN '13-17' "
              + "    WHEN x.EDAD < 30 THEN '18-29' WHEN x.EDAD < 45 THEN '30-44' WHEN x.EDAD < 60 THEN '45-59' ELSE '60+' END AS ETIQUETA, "
              + "  CASE WHEN x.EDAD IS NULL THEN 9 WHEN x.EDAD < 13 THEN 1 WHEN x.EDAD < 18 THEN 2 WHEN x.EDAD < 30 THEN 3 "
              + "    WHEN x.EDAD < 45 THEN 4 WHEN x.EDAD < 60 THEN 5 ELSE 6 END AS ORDEN) r WHERE")
              + "GROUP BY r.ETIQUETA, r.ORDEN ORDER BY r.ORDEN", estado, genero);
        }

        public DataTable PacientesPorEstadoCivil(string estado, string genero)
        {
            return ConsultarPacientes(
                "SELECT COALESCE(e.PEESC_DESCRI, N'Sin registrar') AS ETIQUETA, 0 AS ORDEN, COUNT(*) AS TOTAL "
              + DESDE_PACIENTES
              + "GROUP BY COALESCE(e.PEESC_DESCRI, N'Sin registrar') ORDER BY TOTAL DESC", estado, genero);
        }

        public DataTable PacientesPorTipoSangre(string estado, string genero)
        {
            return ConsultarPacientes(
                "SELECT COALESCE(NULLIF(LTRIM(RTRIM(dg.GHDGE_TIPSAN)), ''), 'N/R') AS ETIQUETA, 0 AS ORDEN, COUNT(*) AS TOTAL "
              + DESDE_PACIENTES
              + "GROUP BY COALESCE(NULLIF(LTRIM(RTRIM(dg.GHDGE_TIPSAN)), ''), 'N/R') ORDER BY ETIQUETA", estado, genero);
        }

        // ------------------------------------------------------------------ Utilidades
        private static DataTable ConsultarPacientes(string sql, string estado, string genero)
        {
            using (var cn = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.Add("@estado", SqlDbType.Char, 1).Value = ConexionBD.Valor(estado);
                cmd.Parameters.Add("@genero", SqlDbType.Char, 3).Value = ConexionBD.Valor(genero);
                return Llenar(cmd);
            }
        }

        private static DataTable Consultar(string sql)
        {
            using (var cn = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, cn))
            {
                return Llenar(cmd);
            }
        }

        private static DataTable Llenar(SqlCommand cmd)
        {
            var tabla = new DataTable();
            using (var da = new SqlDataAdapter(cmd))
            {
                da.Fill(tabla);
            }
            // CHAR(n) llega con espacios a la derecha: se recortan para mostrarlos limpios.
            foreach (DataRow fila in tabla.Rows)
            {
                foreach (DataColumn col in tabla.Columns)
                {
                    if (col.DataType == typeof(string) && fila[col] is string s)
                    {
                        fila[col] = s.TrimEnd();
                    }
                }
            }
            return tabla;
        }
    }
}
