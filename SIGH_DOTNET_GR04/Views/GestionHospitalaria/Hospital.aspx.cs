using System;
using SIGH_GR04.Util;

namespace SIGH_GR04
{
    /// <summary>
    /// Gestión hospitalaria / Hospital (opción HOS). Página en blanco, lista para desarrollarse.
    /// El permiso HOS lo exige PaginaBase a partir de la ruta (App_Start/RouteConfig.cs).
    /// </summary>
    public partial class Hospital : PaginaBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            UsarEstiloGestion();
        }
    }
}
