using System;
using System.Web;
using System.Web.Routing;

namespace SIGH_GR04
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            // Rutas estilo MVC: /Personal/Departamentos -> ~/Views/Personal/Departamentos.aspx
            RouteConfig.RegisterRoutes(RouteTable.Routes);
        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            // Como en MVC, las vistas no se abren por su ruta física: solo a través de las rutas.
            string ruta = Request.AppRelativeCurrentExecutionFilePath ?? "";
            if (ruta.StartsWith("~/Views/", StringComparison.OrdinalIgnoreCase))
            {
                Response.StatusCode = 404;
                CompleteRequest();
            }
        }

        protected void Application_PreSendRequestHeaders(object sender, EventArgs e)
        {
            // No revelar la versión del servidor en las cabeceras.
            HttpContext.Current?.Response.Headers.Remove("Server");
            HttpContext.Current?.Response.Headers.Remove("X-AspNet-Version");
        }
    }
}
