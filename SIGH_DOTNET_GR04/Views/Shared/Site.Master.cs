using System;
using System.Collections.Generic;
using System.Web.UI;
using SIGH_GR04.Controllers;
using SIGH_GR04.Util;

namespace SIGH_GR04
{
    /// <summary>
    /// Página maestra (layout): encabezado, menú dinámico lateral, migas y pie comunes a todas las vistas.
    /// </summary>
    public partial class Site : MasterPage
    {
        /// <summary>Clase CSS del &lt;body&gt; (las páginas de gestión usan "crud-premium").</summary>
        public string ClaseBody { get; set; }

        /// <summary>Texto que se agrega al final de las migas (p. ej. "Ficha" en la ficha del paciente).</summary>
        public string MigaExtra { get; set; }

        /// <summary>El menú lateral se muestra cuando hay un usuario autenticado (no en el login).</summary>
        public bool MostrarMenu
        {
            get { return Page.User != null && Page.User.Identity.IsAuthenticated; }
        }

        protected string PerfilNombre
        {
            get { return MenuController.PerfilNombre(Context); }
        }

        /// <summary>Código de la opción de la ruta actual (DEP, PAC…); null en Inicio.</summary>
        public string OpcionActual
        {
            get { return Page.RouteData.Values["opcion"] as string; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Las páginas privadas no deben quedar en la caché del navegador después de cerrar sesión.
            Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            phMenu.Visible = MostrarMenu;
            phSesion.Visible = MostrarMenu;
        }

        /// <summary>Migas: Grupo / Categoría / Módulo, tomadas de la definición del menú.</summary>
        protected string MigasHtml
        {
            get
            {
                var partes = new List<string>();
                var item = OpcionActual != null ? MenuController.Buscar(OpcionActual) : null;
                if (item == null)
                {
                    partes.Add("Inicio");
                }
                else
                {
                    partes.Add(item.Grupo);
                    if (item.Categoria != null) partes.Add(item.Categoria);
                    partes.Add(item.Titulo);
                }
                if (!string.IsNullOrEmpty(MigaExtra)) partes.Add(MigaExtra);
                var html = new List<string>();
                for (int i = 0; i < partes.Count; i++)
                {
                    html.Add(i == partes.Count - 1
                        ? "<strong>" + Html.Texto(partes[i]) + "</strong>"
                        : "<span>" + Html.Texto(partes[i]) + "</span>");
                }
                return string.Join("<span class=\"migas-sep\">/</span>", html);
            }
        }

        protected void CerrarSesion(object sender, EventArgs e)
        {
            LoginController.CerrarSesion(Context);
            Response.Redirect("~/Login", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
