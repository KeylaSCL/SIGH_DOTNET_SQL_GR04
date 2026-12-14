using System.Web;
using System.Web.Routing;
using SIGH_GR04.Controllers;

namespace SIGH_GR04
{
    /// <summary>
    /// Rutas de la aplicación (como RouteConfig de ASP.NET MVC): las URL son limpias
    /// (/Personal/Departamentos) y apuntan a las vistas .aspx de la carpeta Views.
    /// Las páginas del menú se registran automáticamente desde MenuController.
    /// </summary>
    public static class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            // Inicio y cuenta
            routes.MapPageRoute("Inicio", "", "~/Views/Home/Inicio.aspx");
            routes.MapPageRoute("InicioNombre", "Inicio", "~/Views/Home/Inicio.aspx");
            routes.MapPageRoute("Login", "Login", "~/Views/Account/Login.aspx");

            // Páginas que no están en el menú
            routes.MapPageRoute("FichaPaciente", "GestionHospitalaria/Pacientes/Ficha", "~/Views/GestionHospitalaria/PacienteDetalle.aspx", false,
                new RouteValueDictionary { { "opcion", "PAC" } });

            // Controladores que devuelven archivos (PDF y fotos)
            routes.Add("ReportePDF", new Route("Reportes/PDF", new RutaHandler<ReporteController>()));
            routes.Add("Foto", new Route("Foto", new RutaHandler<FotoController>()));

            // Una ruta por cada página del menú dinámico (código de opción = nombre de la ruta)
            foreach (var item in MenuController.Paginas)
            {
                routes.MapPageRoute(item.Codigo, item.Ruta.Substring(2), item.Vista, false,
                    new RouteValueDictionary { { "opcion", item.Codigo } });
            }
        }
    }

    /// <summary>Permite que una ruta ejecute un controlador IHttpHandler (PDF, fotos).</summary>
    public class RutaHandler<T> : IRouteHandler where T : IHttpHandler, new()
    {
        public IHttpHandler GetHttpHandler(RequestContext requestContext)
        {
            return new T();
        }
    }
}
