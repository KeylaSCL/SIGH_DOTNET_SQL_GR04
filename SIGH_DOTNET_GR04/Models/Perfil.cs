using System;
using System.Collections.Generic;

namespace SIGH_GR04.Models
{
    /// <summary>Tabla XEPER_PERFI.</summary>
    [Serializable]
    public class Perfil
    {
        public string Codigo { get; set; }        // XEPER_CODIGO
        public string Descripcion { get; set; }   // XEPER_DESCRI
        public string Observacion { get; set; }   // XEPER_OBSER
        public int TotalUsuarios { get; set; }    // usuarios con el perfil activo
        public int TotalOpciones { get; set; }    // opciones con permiso activo
    }

    /// <summary>Usuario mostrado en las listas Disponibles / Asignados (equivale a PerfilUsuarioDTO).</summary>
    [Serializable]
    public class UsuarioPerfil
    {
        public string Usuario { get; set; }       // XEUSU_CODIGO
        public string PerfilActual { get; set; }  // descripción del perfil activo (o null)
        public bool Activo { get; set; }          // XEEST_CODIGO = 'A'
    }

    /// <summary>Grupo del menú (XESIS_SISTE) con sus opciones (equivale a SistemaMenuDTO).</summary>
    [Serializable]
    public class SistemaMenu
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public List<OpcionMenu> Opciones { get; set; } = new List<OpcionMenu>();
    }

    /// <summary>Opción del menú (XEOPC_OPCIO) marcada si el perfil la tiene activa (equivale a OpcionMenuDTO).</summary>
    [Serializable]
    public class OpcionMenu
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public bool Activo { get; set; }
    }
}
