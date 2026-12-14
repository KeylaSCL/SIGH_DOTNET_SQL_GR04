using System;
using SIGH_GR04.Controllers;
using SIGH_GR04.Util;

namespace SIGH_GR04
{
    /// <summary>Panel principal (HomeController del taller). El acceso lo protege Web.config (deny users="?").</summary>
    public partial class Inicio : PaginaBase
    {
        /// <summary>Descripción del perfil activo del usuario (guardada en la sesión al iniciar).</summary>
        protected string PerfilActual = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                PerfilActual = MenuController.PerfilNombre(Context);
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error al leer el perfil: " + ex);
                PerfilActual = "No disponible";
            }
        }
    }
}
