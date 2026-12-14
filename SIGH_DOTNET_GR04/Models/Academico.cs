using System;

namespace SIGH_GR04.Models
{
    /// <summary>Tabla GHACA_ACADE.</summary>
    [Serializable]
    public class Academico
    {
        public int Codigo { get; set; }          // GHACA_CODIGO
        public int PacienteCodigo { get; set; }  // GHPAC_CODIGO
        public string Nivel { get; set; }        // GHACA_NIVEL
        public string Institucion { get; set; }  // GHACA_INSTIT
        public string Titulo { get; set; }       // GHACA_TITULO
    }
}
