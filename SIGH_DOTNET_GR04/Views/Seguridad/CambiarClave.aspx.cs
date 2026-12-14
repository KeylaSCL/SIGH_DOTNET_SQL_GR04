using System;
using SIGH_GR04.Util;

namespace SIGH_GR04
{
    /// <summary>
    /// Seguridad / Cambiar contraseña (opción CPW). Página en blanco, lista para desarrollarse.
    /// El permiso CPW lo exige PaginaBase a partir de la ruta (App_Start/RouteConfig.cs).
    /// </summary>
    public partial class CambiarClave : PaginaBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            UsarEstiloGestion();
        }
    }
}
