using System.Web;
using System.Web.Security;
using SIGH_GR04.Datos;
using SIGH_GR04.Models;
using SIGH_GR04.Util;

namespace SIGH_GR04.Controllers
{
    /// <summary>
    /// Inicio y cierre de sesión (equivale a LoginController del taller de MVC).
    /// Después de autenticar crea la sesión: usuario, perfil y Session["opcionesUsuario"].
    /// </summary>
    public static class LoginController
    {
        // Confirmar este código con los estados reales de SIGHO.
        private const string ESTADO_ACTIVO = "A";

        /// <summary>Valida credenciales y estado de la cuenta. Devuelve null y el mensaje si no se puede entrar.</summary>
        public static Usuario Autenticar(string codigo, string clave, out string mensaje)
        {
            mensaje = null;
            var usuario = new UsuarioDAO().BuscarPorCodigo((codigo ?? "").Trim());
            if (usuario == null
                    || !PasswordUtil.Verificar(clave, usuario.ContrasenaAlmacenada)
                    || usuario.CodigoEstado != ESTADO_ACTIVO)
            {
                mensaje = "Credenciales incorrectas o cuenta no habilitada.";
                return null;
            }
            return usuario;
        }

        /// <summary>Crea la cookie de autenticación y la sesión con las opciones del menú.</summary>
        public static void IniciarSesion(HttpContext contexto, Usuario usuario)
        {
            // Sesión nueva en cada inicio de sesión (equivale a request.changeSessionId() del proyecto Java).
            contexto.Session.Clear();
            FormsAuthentication.SetAuthCookie(usuario.Codigo, false);
            MenuController.CargarSesion(contexto, usuario.Codigo);
        }

        public static void CerrarSesion(HttpContext contexto)
        {
            contexto.Session.Clear();
            contexto.Session.Abandon();
            FormsAuthentication.SignOut();
        }
    }
}
