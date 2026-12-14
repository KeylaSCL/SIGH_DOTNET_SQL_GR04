using System;
using SIGH_GR04.Util;

namespace SIGH_GR04
{
    /// <summary>
    /// Archivo / Importar / Exportar Datos (opción IMP). Página en blanco, lista para desarrollarse.
    /// El permiso IMP lo exige PaginaBase a partir de la ruta (App_Start/RouteConfig.cs).
    /// </summary>
    public partial class ImportarExportar : PaginaBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            UsarEstiloGestion();
        }
    }
}
