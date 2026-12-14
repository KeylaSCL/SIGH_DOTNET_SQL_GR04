using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Web;

namespace SIGH_GR04.Util
{
    /// <summary>Guarda las fotos en ~/App_Data/fotos (no en la base de datos).</summary>
    public static class FotoUtil
    {
        public const long MAX_BYTES = 2L * 1024 * 1024;
        private static readonly Regex NOMBRE_VALIDO = new Regex(@"^pac_\d+_\d+\.(jpg|png)$", RegexOptions.Compiled);

        private static string Directorio
        {
            get { return HttpContext.Current.Server.MapPath("~/App_Data/fotos"); }
        }

        /// <summary>Valida (JPG/PNG, máx. 2 MB), guarda y devuelve el nombre del archivo.</summary>
        public static string Guardar(HttpPostedFile archivo, int pacienteCodigo)
        {
            if (archivo == null || archivo.ContentLength <= 0)
            {
                throw new ArgumentException("Seleccione una imagen para subir.");
            }
            if (archivo.ContentLength > MAX_BYTES)
            {
                throw new ArgumentException("La imagen supera los 2 MB.");
            }
            byte[] datos;
            using (var ms = new MemoryStream())
            {
                archivo.InputStream.CopyTo(ms);
                datos = ms.ToArray();
            }
            if (datos.Length > MAX_BYTES)
            {
                throw new ArgumentException("La imagen supera los 2 MB.");
            }

            // Se revisa la firma real del archivo, no la extensión que envía el navegador.
            string extension;
            if (datos.Length > 3 && datos[0] == 0xFF && datos[1] == 0xD8 && datos[2] == 0xFF)
            {
                extension = "jpg";
            }
            else if (datos.Length > 4 && datos[0] == 0x89 && datos[1] == (byte)'P' && datos[2] == (byte)'N' && datos[3] == (byte)'G')
            {
                extension = "png";
            }
            else
            {
                throw new ArgumentException("Solo se permiten imágenes JPG o PNG.");
            }

            Directory.CreateDirectory(Directorio);
            long marca = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            string nombre = "pac_" + pacienteCodigo + "_" + marca + "." + extension;
            File.WriteAllBytes(Path.Combine(Directorio, nombre), datos);
            return nombre;
        }

        public static void Eliminar(string nombre)
        {
            string ruta = Resolver(nombre);
            if (ruta != null)
            {
                try
                {
                    File.Delete(ruta);
                }
                catch (IOException)
                {
                    // Si no se puede borrar, solo queda un archivo huérfano.
                }
            }
        }

        /// <summary>Devuelve la ruta solo si el nombre es válido y el archivo existe.</summary>
        public static string Resolver(string nombre)
        {
            if (nombre == null || !NOMBRE_VALIDO.IsMatch(nombre))
            {
                return null;
            }
            string baseDir = Path.GetFullPath(Directorio);
            string ruta = Path.GetFullPath(Path.Combine(baseDir, nombre));
            return ruta.StartsWith(baseDir, StringComparison.OrdinalIgnoreCase) && File.Exists(ruta) ? ruta : null;
        }

        public static string TipoMime(string nombre)
        {
            return nombre.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ? "image/png" : "image/jpeg";
        }
    }
}
