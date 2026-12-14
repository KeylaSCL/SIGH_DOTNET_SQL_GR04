namespace SIGH_GR04.Models
{
    /// <summary>Tabla XEUSU_USUAR.</summary>
    public class Usuario
    {
        public string Codigo { get; set; }                // XEUSU_CODIGO
        public string CodigoPersona { get; set; }         // PEPER_CODIGO
        public string CodigoEstado { get; set; }          // XEEST_CODIGO
        public string ContrasenaAlmacenada { get; set; }  // XEUSU_PASWD
        public int IntentosFallidos { get; set; }         // XEUSU_INTFAL
    }
}
