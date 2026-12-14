using System;
using System.Collections.Generic;
using System.Text;
using System.Web.UI;

namespace SIGH_GR04.Util
{
    /// <summary>
    /// Página base de la aplicación. Reemplaza a FacesContext.addMessage + h:messages del proyecto JSF:
    /// las páginas llaman a Info()/Error() y el marcado muestra MensajesHtml().
    /// </summary>
    public abstract class PaginaBase : Page
    {
        private const string CLAVE_FLASH = "SIGH_MENSAJES_FLASH";

        [Serializable]
        private sealed class Mensaje
        {
            public bool EsError;
            public string Texto;
        }

        private readonly List<Mensaje> mensajes = new List<Mensaje>();

        protected override void OnLoad(EventArgs e)
        {
            // Recupera los mensajes guardados antes de un Response.Redirect (equivale al Flash de JSF).
            var flash = Session[CLAVE_FLASH] as List<Mensaje>;
            if (flash != null)
            {
                mensajes.AddRange(flash);
                Session.Remove(CLAVE_FLASH);
            }

            // Control de acceso por perfil: la página exige una opción del menú (XEOPC_OPCIO).
            if (OpcionRequerida != null && !TienePermiso(OpcionRequerida))
            {
                Error("Su perfil no tiene acceso a esta opción. Solicite el permiso al administrador.");
                RedirigirConMensajes("~/Inicio");
                return;
            }
            base.OnLoad(e);
        }

        /// <summary>
        /// Opción del menú que necesita la página (null = cualquier usuario autenticado).
        /// Por defecto es la opción de la ruta (App_Start/RouteConfig.cs registra cada página
        /// del menú con su código), así una página nueva queda protegida sin escribir código.
        /// </summary>
        protected virtual string OpcionRequerida
        {
            get { return RouteData.Values["opcion"] as string; }
        }

        /// <summary>¿El perfil del usuario actual tiene la opción? Equivale al helper tieneOpcion() del taller.</summary>
        protected bool TienePermiso(string opcion)
        {
            return Permisos.Tiene(Context, opcion);
        }

        protected void Info(string texto)
        {
            mensajes.Add(new Mensaje { EsError = false, Texto = texto });
        }

        // "new": oculta a propósito el evento TemplateControl.Error, que esta aplicación no usa.
        protected new void Error(string texto)
        {
            mensajes.Add(new Mensaje { EsError = true, Texto = texto });
        }

        protected bool HayMensajes
        {
            get { return mensajes.Count > 0; }
        }

        private bool redirigiendo;

        /// <summary>Redirige conservando los mensajes (patrón POST-redirect-GET).</summary>
        protected void RedirigirConMensajes(string url)
        {
            Session[CLAVE_FLASH] = new List<Mensaje>(mensajes);
            redirigiendo = true;
            Response.Redirect(url, false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected override void RaisePostBackEvent(System.Web.UI.IPostBackEventHandler sourceControl, string eventArgument)
        {
            // Si la página ya decidió redirigir (p. ej. paciente inexistente), no se procesan los botones.
            if (!redirigiendo)
            {
                base.RaisePostBackEvent(sourceControl, eventArgument);
            }
        }

        protected override void OnPreRender(EventArgs e)
        {
            if (!redirigiendo)
            {
                base.OnPreRender(e);
            }
        }

        protected override void Render(HtmlTextWriter writer)
        {
            // Tras un Response.Redirect no se dibuja la página.
            if (!redirigiendo)
            {
                base.Render(writer);
            }
        }

        /// <summary>Mismo HTML que h:messages styleClass="mensajes dep-mensajes".</summary>
        protected string MensajesHtml(bool mostrar = true, string clase = "mensajes dep-mensajes")
        {
            if (!mostrar || mensajes.Count == 0)
            {
                return string.Empty;
            }
            var sb = new StringBuilder();
            sb.Append("<ul class=\"").Append(clase).Append("\">");
            foreach (var m in mensajes)
            {
                sb.Append("<li class=\"").Append(m.EsError ? "msg-error" : "msg-info").Append("\">")
                  .Append(Html.Texto(m.Texto)).Append("</li>");
            }
            sb.Append("</ul>");
            return sb.ToString();
        }

        protected static string Texto(string s)
        {
            return s == null ? "" : s.Trim();
        }

        protected static string VacioANulo(string s)
        {
            return string.IsNullOrWhiteSpace(s) ? null : s.Trim();
        }

        /// <summary>Aplica el diseño de las pantallas de gestión (clase "crud-premium" en el body).</summary>
        protected void UsarEstiloGestion()
        {
            ((Site)Master).ClaseBody = "crud-premium";
        }

        /// <summary>Nombre del usuario autenticado (equivale a sessionScope.usuarioAutenticado).</summary>
        protected string UsuarioActual
        {
            get { return User != null && User.Identity.IsAuthenticated ? User.Identity.Name : ""; }
        }
    }
}
