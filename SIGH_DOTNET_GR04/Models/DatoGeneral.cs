using System;

namespace SIGH_GR04.Models
{
    /// <summary>Tabla GHDGE_DATGE (1 a 1 con el paciente).</summary>
    [Serializable]
    public class DatoGeneral
    {
        public int PacienteCodigo { get; set; }        // GHPAC_CODIGO
        public string GeneroCodigo { get; set; }       // PEGEN_CODIGO
        public string EstadoCivilCodigo { get; set; }  // PEESC_CODIGO
        public decimal? Peso { get; set; }             // GHDGE_PESO (kg)
        public decimal? Estatura { get; set; }         // GHDGE_ESTATU (cm)
        public string TipoSangre { get; set; }         // GHDGE_TIPSAN
        public string Foto { get; set; }               // GHDGE_FOTO
    }
}
