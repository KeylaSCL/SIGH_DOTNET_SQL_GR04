using System.Collections.Generic;
using System.Web;
using SIGH_GR04.Controllers;

namespace SIGH_GR04.Util
{
    /// <summary>
    /// Códigos de las opciones del menú (XEOPC_OPCIO) y verificación de permisos del usuario.
    /// Las opciones vigentes se toman de Session["opcionesUsuario"] (ver MenuController),
    /// que se llena al iniciar sesión, como en el taller de menú dinámico con MVC.
    /// </summary>
    public static class Permisos
    {
        // Archivo
        public const string CONECTAR = "CON";
        public const string IMPORTAR_EXPORTAR = "IMP";
        public const string SALIR = "SAL";
        // Personal
        public const string DEPARTAMENTOS = "DEP";
        public const string CARGOS = "CAR";
        public const string PERSONAS = "PRS";
        public const string TIPO_PERSONA = "TPE";
        public const string ROL_PAGO = "ROL";
        public const string FACTURA = "FAC";
        public const string REPORTE_DEPARTAMENTOS = "RDE";
        public const string REPORTE_CARGOS = "RCA";
        // Finanzas
        public const string BANCOS = "BAN";
        public const string CUENTAS = "CTA";
        public const string DETALLE_FACTURAS = "DFA";
        // Seguridad
        public const string SISTEMAS = "SIS";
        public const string USUARIOS = "USU";
        public const string PERFILES_OPCIONES = "POP";
        public const string CAMBIAR_CLAVE = "CPW";
        public const string PERFILES = "PER";                 // Asignar Usuarios Perfil
        public const string OPCIONES_PERFIL = "AOP";          // Asignar Opción Perfil
        // Gestión hospitalaria
        public const string HOSPITAL = "HOS";
        public const string ESPECIALIDADES = "ESP";
        public const string PACIENTES = "PAC";
        public const string CITAS = "CIT";
        public const string HISTORIA_CLINICA = "HCL";
        public const string REPORTE_PACIENTES = "RPA";
        // Ayuda
        public const string ACERCA_DE = "ACE";
        public const string AYUDA_EN_LINEA = "AYL";

        public static bool Tiene(HttpContext contexto, string opcion)
        {
            return MenuController.TieneOpcion(contexto, opcion);
        }

        public static List<string> Opciones(HttpContext contexto)
        {
            return MenuController.OpcionesUsuario(contexto);
        }
    }
}
