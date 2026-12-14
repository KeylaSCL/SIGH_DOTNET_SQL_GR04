using System;
using System.Security.Cryptography;
using System.Text;

namespace SIGH_GR04.Util
{
    /// <summary>
    /// Hash de contraseñas con PBKDF2-HMAC-SHA256, mismo formato que el proyecto Java:
    ///   pbkdf2_sha256$iteraciones$sal(Base64)$hash(Base64)
    /// Por eso los usuarios creados en Java (p. ej. ADMIN) funcionan aquí sin cambios.
    /// </summary>
    public static class PasswordUtil
    {
        private const int ITERACIONES = 600000;
        private const int TAMANO_SAL = 16;
        private const int TAMANO_HASH = 32;

        public static string GenerarHash(string contrasena)
        {
            if (string.IsNullOrEmpty(contrasena))
            {
                throw new ArgumentException("Contraseña vacía");
            }
            byte[] sal = new byte[TAMANO_SAL];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(sal);
            }
            byte[] hash = Derivar(contrasena, sal, ITERACIONES);
            return "pbkdf2_sha256$" + ITERACIONES + "$"
                 + Convert.ToBase64String(sal) + "$"
                 + Convert.ToBase64String(hash);
        }

        public static bool Verificar(string contrasena, string almacenado)
        {
            if (contrasena == null || almacenado == null)
            {
                return false;
            }
            string[] partes = almacenado.Split('$');
            if (partes.Length != 4 || partes[0] != "pbkdf2_sha256")
            {
                return false;
            }
            try
            {
                int iteraciones = int.Parse(partes[1]);
                if (iteraciones < 100000 || iteraciones > 2000000)
                {
                    return false;
                }
                byte[] sal = Convert.FromBase64String(partes[2]);
                byte[] hashAlmacenado = Convert.FromBase64String(partes[3]);
                if (sal.Length != TAMANO_SAL || hashAlmacenado.Length != TAMANO_HASH)
                {
                    return false;
                }
                byte[] hashCalculado = Derivar(contrasena, sal, iteraciones);
                return IgualesEnTiempoConstante(hashCalculado, hashAlmacenado);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static byte[] Derivar(string contrasena, byte[] sal, int iteraciones)
        {
            // Java (PBEKeySpec) codifica la contraseña en UTF-8: se hace lo mismo aquí.
            byte[] clave = Encoding.UTF8.GetBytes(contrasena);
            try
            {
                using (var kdf = new Rfc2898DeriveBytes(clave, sal, iteraciones, HashAlgorithmName.SHA256))
                {
                    return kdf.GetBytes(TAMANO_HASH);
                }
            }
            finally
            {
                Array.Clear(clave, 0, clave.Length);
            }
        }

        private static bool IgualesEnTiempoConstante(byte[] a, byte[] b)
        {
            if (a.Length != b.Length)
            {
                return false;
            }
            int diferencia = 0;
            for (int i = 0; i < a.Length; i++)
            {
                diferencia |= a[i] ^ b[i];
            }
            return diferencia == 0;
        }
    }
}
