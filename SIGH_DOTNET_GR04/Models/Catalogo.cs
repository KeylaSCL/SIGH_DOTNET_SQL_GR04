using System;

namespace SIGH_GR04.Models
{
    /// <summary>Par código / descripción para listas desplegables.</summary>
    [Serializable]
    public class Catalogo
    {
        public Catalogo() { }
        public Catalogo(string codigo, string descripcion)
        {
            Codigo = codigo;
            Descripcion = descripcion;
        }

        public string Codigo { get; set; }
        public string Descripcion { get; set; }
    }
}
