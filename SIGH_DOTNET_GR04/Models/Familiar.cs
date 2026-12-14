using System;

namespace SIGH_GR04.Models
{
    /// <summary>Tabla GHCON_CONTA (familiares / contactos de emergencia).</summary>
    [Serializable]
    public class Familiar
    {
        public int Codigo { get; set; }          // GHCON_CODIGO
        public int PacienteCodigo { get; set; }  // GHPAC_CODIGO
        public string Nombre { get; set; }       // GHCON_NOMBRE
        public string Parentesco { get; set; }   // GHCON_PARENT
        public string Telefono { get; set; }     // GHCON_TELEFO
    }
}
