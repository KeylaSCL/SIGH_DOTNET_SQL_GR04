using System;
using SIGH_GR04.Controllers;
using SIGH_GR04.Util;

namespace SIGH_GR04
{
    /// <summary>Archivo / Salir (opción SAL): cierra la sesión con LoginController.</summary>
    public partial class Salir : PaginaBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            LoginController.CerrarSesion(Context);
            Response.Redirect("~/Login", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
