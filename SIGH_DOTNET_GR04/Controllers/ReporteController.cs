using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Web;
using Microsoft.Reporting.WebForms;
using System.Web.SessionState;
using SIGH_GR04.Datos;

namespace SIGH_GR04.Controllers
{
    /// <summary>
    /// Genera reportes PDF con RDLC (ReportViewer), equivalente a ReportePDFServlet + JasperReports.
    ///
    /// Uso:
    ///   ~/Reportes/PDF?tipo=departamentos
    ///   ~/Reportes/PDF?tipo=cargos
    ///   ~/Reportes/PDF?tipo=pacientes[&amp;estado=A|I][&amp;genero=MAS|FEM|OTR]
    /// La ruta se registra en App_Start/RouteConfig.cs.
    ///
    /// Los diseños están en la carpeta Reportes (*.rdlc) y se pueden abrir en Visual Studio
    /// con la extensión "Microsoft RDLC Report Designer".
    /// </summary>
    public class ReporteController : IHttpHandler, IRequiresSessionState
    {
        /// <summary>tipo de reporte -> archivo .rdlc (sin extensión).</summary>
        private static readonly Dictionary<string, string> REPORTES = new Dictionary<string, string>
        {
            { "departamentos", "ReporteDepartamentos" },
            { "cargos", "ReporteCargos" },
            { "pacientes", "ReportePacientes" }
        };

        /// <summary>tipo de reporte -> opción del menú que debe tener el perfil (XEOPC_OPCIO).</summary>
        private static readonly Dictionary<string, string> PERMISOS = new Dictionary<string, string>
        {
            { "departamentos", Util.Permisos.REPORTE_DEPARTAMENTOS },
            { "cargos", Util.Permisos.REPORTE_CARGOS },
            { "pacientes", Util.Permisos.REPORTE_PACIENTES }
        };

        /// <summary>Valores permitidos para los filtros del reporte de pacientes.</summary>
        private static readonly HashSet<string> ESTADOS = new HashSet<string> { "A", "I" };
        private static readonly HashSet<string> GENEROS = new HashSet<string> { "MAS", "FEM", "OTR" };

        public bool IsReusable
        {
            get { return true; }
        }

        public void ProcessRequest(HttpContext context)
        {
            HttpRequest request = context.Request;
            HttpResponse response = context.Response;

            // 1. Solo usuarios autenticados (Web.config ya lo exige; se revisa también aquí)
            if (!request.IsAuthenticated)
            {
                response.Redirect("~/Login", false);
                return;
            }

            // 2. Validar el tipo de reporte solicitado
            string tipo = (request.QueryString["tipo"] ?? "departamentos").Trim().ToLowerInvariant();
            string nombreReporte;
            if (!REPORTES.TryGetValue(tipo, out nombreReporte))
            {
                response.StatusCode = 400;
                response.ContentType = "text/plain";
                response.Write("Tipo de reporte no válido: " + tipo);
                return;
            }

            // 2b. El perfil del usuario debe tener la opción del reporte (Asignar perfiles)
            if (!Util.Permisos.Tiene(context, PERMISOS[tipo]))
            {
                response.StatusCode = 403;
                response.ContentType = "text/plain";
                response.Write("Su perfil no tiene acceso a este reporte.");
                return;
            }

            try
            {
                // 3. Diseño del reporte (carpeta Reportes)
                var reporte = new LocalReport
                {
                    ReportPath = context.Server.MapPath("~/Reportes/" + nombreReporte + ".rdlc")
                };

                // 4. Datos y parámetros
                var dao = new ReporteDAO();
                var parametros = new List<ReportParameter>
                {
                    new ReportParameter("USUARIO", context.User.Identity.Name)
                };

                switch (tipo)
                {
                    case "departamentos":
                        reporte.DataSources.Add(new ReportDataSource("Departamentos", dao.Departamentos()));
                        break;
                    case "cargos":
                        reporte.DataSources.Add(new ReportDataSource("Cargos", dao.Cargos()));
                        reporte.DataSources.Add(new ReportDataSource("CargosPorDepartamento", dao.CargosPorDepartamento()));
                        break;
                    case "pacientes":
                        // Filtros opcionales; null = todos
                        string estado = Filtro(request.QueryString["estado"], ESTADOS);
                        string genero = Filtro(request.QueryString["genero"], GENEROS);
                        reporte.DataSources.Add(new ReportDataSource("Pacientes", dao.Pacientes(estado, genero)));
                        reporte.DataSources.Add(new ReportDataSource("PorGenero", dao.PacientesPorGenero(estado, genero)));
                        reporte.DataSources.Add(new ReportDataSource("PorRangoEdad", dao.PacientesPorRangoEdad(estado, genero)));
                        reporte.DataSources.Add(new ReportDataSource("PorEstadoCivil", dao.PacientesPorEstadoCivil(estado, genero)));
                        reporte.DataSources.Add(new ReportDataSource("PorTipoSangre", dao.PacientesPorTipoSangre(estado, genero)));
                        parametros.Add(new ReportParameter("ESTADO", estado));
                        parametros.Add(new ReportParameter("GENERO", genero));
                        break;
                }
                reporte.SetParameters(parametros);

                // 5. Exportar a PDF en memoria y enviarlo al navegador
                string mime, codificacion, extension;
                string[] flujos;
                Warning[] avisos;
                byte[] pdf = reporte.Render("PDF", null, out mime, out codificacion, out extension, out flujos, out avisos);

                response.Clear();
                response.ContentType = "application/pdf";
                response.AddHeader("Content-Disposition", "inline; filename=\"" + nombreReporte + ".pdf\"");
                response.Cache.SetCacheability(HttpCacheability.NoCache);
                response.Cache.SetNoStore();
                response.BinaryWrite(pdf);
            }
            catch (Exception ex)
            {
                Trace.TraceError("Error al generar el reporte " + nombreReporte + ": " + ex);
                response.Clear();
                response.StatusCode = 500;
                response.ContentType = "text/plain";
                response.Write("Error al generar el reporte PDF: " + ex.Message);
            }
        }

        /// <summary>Devuelve el valor en mayúsculas si está permitido; si no, null (= todos).</summary>
        private static string Filtro(string valor, HashSet<string> permitidos)
        {
            if (valor == null)
            {
                return null;
            }
            string v = valor.Trim().ToUpperInvariant();
            return permitidos.Contains(v) ? v : null;
        }
    }
}
