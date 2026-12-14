using System;
using SIGH_GR04.Util;

namespace SIGH_GR04
{
    /// <summary>
    /// Personal / Tipo de Persona (opción TPE). Página en blanco, lista para desarrollarse.
    /// El permiso TPE lo exige PaginaBase a partir de la ruta (App_Start/RouteConfig.cs).
    /// </summary>
    public partial class TipoPersona : PaginaBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            UsarEstiloGestion();
        }
    }
}
