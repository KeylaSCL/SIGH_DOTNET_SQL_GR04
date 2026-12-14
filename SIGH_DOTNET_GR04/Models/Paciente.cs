using System;

namespace SIGH_GR04.Models
{
    /// <summary>Tabla GHPAC_PACIE.</summary>
    [Serializable]
    public class Paciente
    {
        public int Codigo { get; set; }                 // GHPAC_CODIGO
        public string IdHospitalario { get; set; }      // GHPAC_IDHOSP
        public string TipoDocumento { get; set; }       // GHPAC_TIPDOC (CED / PAS, opcional)
        public string NumeroDocumento { get; set; }     // GHPAC_NUMDOC (opcional)
        public string Nombres { get; set; }             // GHPAC_NOMBRE
        public string Apellidos { get; set; }           // GHPAC_APELLI
        public DateTime? FechaNacimiento { get; set; }  // GHPAC_FECNAC
        public string Telefono { get; set; }            // GHPAC_TELEFO
        public string Email { get; set; }               // GHPAC_EMAIL
        public string Direccion { get; set; }           // GHPAC_DIRECC
        public DateTime? FechaRegistro { get; set; }    // GHPAC_FECREG
        public string Estado { get; set; }              // GHPAC_ESTREG

        public Paciente Copiar()
        {
            return (Paciente)MemberwiseClone();
        }

        public string Iniciales
        {
            get
            {
                string a = !string.IsNullOrEmpty(Nombres) ? Nombres.Substring(0, 1) : "";
                string b = !string.IsNullOrEmpty(Apellidos) ? Apellidos.Substring(0, 1) : "";
                return (a + b).ToUpperInvariant();
            }
        }

        public string EstadoTexto
        {
            get { return Estado == "A" ? "Activo" : "Inactivo"; }
        }
    }
}
