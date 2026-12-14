using System;
using SIGH_GR04.Util;

namespace SIGH_GR04
{
    /// <summary>
    /// Finanzas / Bancos (opción BAN). Página en blanco, lista para desarrollarse.
    /// El permiso BAN lo exige PaginaBase a partir de la ruta (App_Start/RouteConfig.cs).
    /// </summary>
    public partial class Bancos : PaginaBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            UsarEstiloGestion();
        }
    }
}
