using System.Web;

namespace SIGH_GR04.Util
{
    /// <summary>Codificación HTML para los valores que se escriben en las páginas.</summary>
    public static class Html
    {
        public static string Texto(object valor)
        {
            return HttpUtility.HtmlEncode(valor == null ? "" : valor.ToString());
        }

        /// <summary>
        /// Texto seguro dentro de un literal JavaScript (OnClientClick). ASP.NET ya codifica el atributo
        /// HTML al renderizar el botón, por eso aquí solo se escapa para JavaScript.
        /// </summary>
        public static string Js(object valor)
        {
            return HttpUtility.JavaScriptStringEncode(valor == null ? "" : valor.ToString());
        }
    }
}
