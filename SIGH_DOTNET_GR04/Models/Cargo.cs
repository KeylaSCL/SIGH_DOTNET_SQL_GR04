using System;

namespace SIGH_GR04.Models
{
    /// <summary>Tabla PECAR_CARGO (con la descripción de su departamento).</summary>
    [Serializable]
    public class Cargo
    {
        public Cargo() { }
        public Cargo(string codigo, string descripcion, string departamentoCodigo, string departamentoDescripcion)
        {
            Codigo = codigo;
            Descripcion = descripcion;
            DepartamentoCodigo = departamentoCodigo;
            DepartamentoDescripcion = departamentoDescripcion;
        }

        public string Codigo { get; set; }                   // PECAR_CODIGO
        public string Descripcion { get; set; }              // PECAR_DESCRI
        public string DepartamentoCodigo { get; set; }       // PEDEP_CODIGO
        public string DepartamentoDescripcion { get; set; }  // PEDEP_DESCRI
    }
}
