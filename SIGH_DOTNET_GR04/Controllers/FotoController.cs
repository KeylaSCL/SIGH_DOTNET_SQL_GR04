using System.IO;
using System.Web;
using System.Web.SessionState;
using SIGH_GR04.Util;

namespace SIGH_GR04.Controllers
{
    /// <summary>
    /// Entrega las fotos de los pacientes (equivale a FotoServlet /foto/* del proyecto Java).
    /// Uso: ~/Foto?archivo=pac_1_1700000000000.jpg (ruta registrada en App_Start/RouteConfig.cs)
    /// </summary>
    public class FotoController : IHttpHandler, IRequiresSessionState
    {
        public bool IsReusable
        {
            get { return true; }
        }

        public void ProcessRequest(HttpContext context)
        {
            if (!context.Request.IsAuthenticated)
            {
                context.Response.StatusCode = 401;
                return;
            }
            if (!Permisos.Tiene(context, Permisos.PACIENTES))
            {
                context.Response.StatusCode = 403;
                return;
            }
            string ruta = FotoUtil.Resolver(context.Request.QueryString["archivo"]);
            if (ruta == null)
            {
                context.Response.StatusCode = 404;
                return;
            }
            context.Response.ContentType = FotoUtil.TipoMime(ruta);
            context.Response.AddHeader("Content-Length", new FileInfo(ruta).Length.ToString());
            context.Response.Cache.SetCacheability(HttpCacheability.Private);
            context.Response.Cache.SetMaxAge(System.TimeSpan.FromDays(1));
            context.Response.TransmitFile(ruta);
        }
    }
}
