using System;

namespace SIGH_GR04.Models
{
    /// <summary>Tabla PEDEP_DEPAR.</summary>
    [Serializable]
    public class Departamento
    {
        public Departamento() { }
        public Departamento(string codigo, string descripcion)
        {
            Codigo = codigo;
            Descripcion = descripcion;
        }

        public string Codigo { get; set; }       // PEDEP_CODIGO
        public string Descripcion { get; set; }  // PEDEP_DESCRI
    }
}
