using System;
using System.Data.SqlClient;
using SIGH_GR04.Controllers;
using SIGH_GR04.Util;

namespace SIGH_GR04
{
    /// <summary>
    /// Vista de inicio de sesión. La autenticación y la creación de la sesión (con las opciones del
    /// menú dinámico) las hace LoginController, como en el taller de MVC.
    /// </summary>
    public partial class Login : PaginaBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Inicio", false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        protected void IniciarSesion(object sender, EventArgs e)
        {
            string usuarioIngresado = codigo.Text;
            string contrasena = clave.Text;

            if (string.IsNullOrWhiteSpace(usuarioIngresado))
            {
                Error("Ingrese su usuario.");
            }
            if (string.IsNullOrEmpty(contrasena))
            {
                Error("Ingrese su contraseña.");
            }
            if (HayMensajes)
            {
                return;
            }

            try
            {
                string mensaje;
                var usuario = LoginController.Autenticar(usuarioIngresado, contrasena, out mensaje);
                if (usuario == null)
                {
                    Error(mensaje);
                    return;
                }
                // Cookie de autenticación + Session["opcionesUsuario"] para el menú dinámico.
                LoginController.IniciarSesion(Context, usuario);
                Response.Redirect("~/Inicio", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error al consultar el usuario: " + ex);
                Error("No se pudo procesar el inicio de sesión.");
            }
        }
    }
}
