using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SIGH_GR04.Datos;

namespace SIGH_GR04.Controllers
{
    /// <summary>Módulo (hoja) del menú: una opción de XEOPC_OPCIO con su ruta.</summary>
    public class ItemMenu
    {
        public string Codigo { get; set; }      // XEOPC_CODIGO
        public string Titulo { get; set; }
        public string Ruta { get; set; }        // URL de la ruta (~/Personal/Departamentos)
        public string Vista { get; set; }       // página .aspx dentro de Views (null = no es una página)
        public bool EsReporte { get; set; }     // se abre en una pestaña nueva (PDF)
        public string Grupo { get; set; }
        public string Categoria { get; set; }
    }

    /// <summary>Categoría dentro de un grupo (Mantenimiento, Procesos, Reportes). Null = módulos directos.</summary>
    public class CategoriaMenu
    {
        public string Nombre { get; set; }
        public List<ItemMenu> Items { get; set; } = new List<ItemMenu>();
    }

    /// <summary>Grupo principal del menú (XESIS_SISTE): Archivo, Personal, Finanzas…</summary>
    public class GrupoMenu
    {
        public string Codigo { get; set; }      // XESIS_CODIGO
        public string Nombre { get; set; }
        public List<CategoriaMenu> Categorias { get; set; } = new List<CategoriaMenu>();

        public IEnumerable<ItemMenu> Items
        {
            get { return Categorias.SelectMany(c => c.Items); }
        }
    }

    /// <summary>
    /// Menú dinámico (equivale a HomeController + el helper tieneOpcion() del taller de MVC).
    /// - La estructura Grupo -> Categoría -> Módulo se define aquí una sola vez.
    /// - Las opciones del usuario se leen de Session["opcionesUsuario"], que LoginController
    ///   llena al iniciar sesión (solo asignaciones y permisos vigentes, FECRET IS NULL).
    /// - La vista Views/Shared/Menu.ascx muestra un grupo o un módulo solo si TieneOpcion() lo permite.
    /// </summary>
    public static class MenuController
    {
        public const string SESION_OPCIONES = "opcionesUsuario";
        public const string SESION_USUARIO = "codigoUsuario";
        public const string SESION_PERFIL = "perfilUsuario";
        public const string SESION_PERFIL_NOMBRE = "perfilNombre";

        public static readonly List<GrupoMenu> Menu = Construir();

        private static List<GrupoMenu> Construir()
        {
            var grupos = new List<GrupoMenu>();
            GrupoMenu g = null;
            CategoriaMenu c = null;
            Action<string, string> grupo = (cod, nombre) => { g = new GrupoMenu { Codigo = cod, Nombre = nombre }; grupos.Add(g); c = null; };
            Action<string> categoria = nombre => { c = new CategoriaMenu { Nombre = nombre }; g.Categorias.Add(c); };
            Action<string, string, string, string> pagina = (cod, titulo, ruta, vista) =>
            {
                if (c == null) categoria(null);
                c.Items.Add(new ItemMenu { Codigo = cod, Titulo = titulo, Ruta = ruta, Vista = vista, Grupo = g.Nombre, Categoria = c.Nombre });
            };
            Action<string, string, string> reporte = (cod, titulo, tipo) =>
            {
                if (c == null) categoria(null);
                c.Items.Add(new ItemMenu { Codigo = cod, Titulo = titulo, Ruta = "~/Reportes/PDF?tipo=" + tipo, EsReporte = true, Grupo = g.Nombre, Categoria = c.Nombre });
            };

            grupo("A", "Archivo");
            pagina("CON", "Conectar / Desconectar", "~/Archivo/Conectar", "~/Views/Archivo/Conectar.aspx");
            pagina("IMP", "Importar / Exportar Datos", "~/Archivo/ImportarExportar", "~/Views/Archivo/ImportarExportar.aspx");
            pagina("SAL", "Salir", "~/Archivo/Salir", "~/Views/Archivo/Salir.aspx");

            grupo("P", "Personal");
            categoria("Mantenimiento");
            pagina("DEP", "Departamentos", "~/Personal/Departamentos", "~/Views/Personal/Departamentos.aspx");
            pagina("CAR", "Cargos", "~/Personal/Cargos", "~/Views/Personal/Cargos.aspx");
            pagina("PRS", "Personas", "~/Personal/Personas", "~/Views/Personal/Personas.aspx");
            pagina("TPE", "Tipo de Persona", "~/Personal/TipoPersona", "~/Views/Personal/TipoPersona.aspx");
            categoria("Procesos");
            pagina("ROL", "Rol de Pago", "~/Personal/RolPago", "~/Views/Personal/RolPago.aspx");
            pagina("FAC", "Factura", "~/Personal/Factura", "~/Views/Personal/Factura.aspx");
            categoria("Reportes");
            reporte("RDE", "Rep. Departamentos", "departamentos");
            reporte("RCA", "Rep. Cargos", "cargos");

            grupo("F", "Finanzas");
            categoria("Mantenimiento");
            pagina("BAN", "Bancos", "~/Finanzas/Bancos", "~/Views/Finanzas/Bancos.aspx");
            pagina("CTA", "Cuentas", "~/Finanzas/Cuentas", "~/Views/Finanzas/Cuentas.aspx");
            categoria("Procesos");
            pagina("DFA", "Detalle de Facturas", "~/Finanzas/DetalleFacturas", "~/Views/Finanzas/DetalleFacturas.aspx");

            grupo("S", "Seguridad");
            categoria("Mantenimiento");
            pagina("SIS", "Sistemas", "~/Seguridad/Sistemas", "~/Views/Seguridad/Sistemas.aspx");
            pagina("USU", "Usuarios", "~/Seguridad/Usuarios", "~/Views/Seguridad/Usuarios.aspx");
            pagina("POP", "Perfiles Opciones", "~/Seguridad/PerfilesOpciones", "~/Views/Seguridad/PerfilesOpciones.aspx");
            categoria("Procesos");
            pagina("CPW", "Cambiar contraseña", "~/Seguridad/CambiarClave", "~/Views/Seguridad/CambiarClave.aspx");
            pagina("PER", "Asignar Usuarios Perfil", "~/Seguridad/AsignarUsuariosPerfil", "~/Views/Seguridad/Perfiles.aspx");
            pagina("AOP", "Asignar Opción Perfil", "~/Seguridad/AsignarOpcionPerfil", "~/Views/Seguridad/Perfiles.aspx");

            grupo("G", "Gestión hospitalaria");
            categoria("Mantenimiento");
            pagina("HOS", "Hospital", "~/GestionHospitalaria/Hospital", "~/Views/GestionHospitalaria/Hospital.aspx");
            pagina("ESP", "Especialidades", "~/GestionHospitalaria/Especialidades", "~/Views/GestionHospitalaria/Especialidades.aspx");
            pagina("PAC", "Pacientes", "~/GestionHospitalaria/Pacientes", "~/Views/GestionHospitalaria/Pacientes.aspx");
            categoria("Procesos");
            pagina("CIT", "Agendar Citas", "~/GestionHospitalaria/Citas", "~/Views/GestionHospitalaria/Citas.aspx");
            pagina("HCL", "Historia clínica", "~/GestionHospitalaria/HistoriaClinica", "~/Views/GestionHospitalaria/HistoriaClinica.aspx");
            categoria("Reportes");
            reporte("RPA", "Rep. Pacientes", "pacientes");

            grupo("Y", "Ayuda");
            pagina("ACE", "Acerca de", "~/Ayuda/AcercaDe", "~/Views/Ayuda/AcercaDe.aspx");
            pagina("AYL", "Ayuda en línea", "~/Ayuda/AyudaEnLinea", "~/Views/Ayuda/AyudaEnLinea.aspx");

            return grupos;
        }

        /// <summary>Todas las páginas del menú (para registrar sus rutas).</summary>
        public static IEnumerable<ItemMenu> Paginas
        {
            get { return Menu.SelectMany(g => g.Items).Where(i => i.Vista != null); }
        }

        public static ItemMenu Buscar(string codigo)
        {
            return Menu.SelectMany(g => g.Items).FirstOrDefault(i => i.Codigo == codigo);
        }

        // ------------------------------------------------------------ opciones del usuario (Session)
        /// <summary>
        /// Códigos de opción vigentes del usuario. Se guardan en Session["opcionesUsuario"] al iniciar
        /// sesión; si la sesión expiró pero la autenticación sigue vigente, se vuelven a consultar.
        /// </summary>
        public static List<string> OpcionesUsuario(HttpContext contexto)
        {
            if (contexto == null || !contexto.Request.IsAuthenticated)
            {
                return new List<string>();
            }
            var sesion = contexto.Session;
            var opciones = sesion != null ? sesion[SESION_OPCIONES] as List<string> : null;
            if (opciones == null)
            {
                opciones = CargarSesion(contexto, contexto.User.Identity.Name);
            }
            return opciones;
        }

        /// <summary>Equivale al helper tieneOpcion() de la vista Razor del taller.</summary>
        public static bool TieneOpcion(HttpContext contexto, string codigo)
        {
            return OpcionesUsuario(contexto).Contains(codigo);
        }

        /// <summary>¿El usuario tiene al menos un módulo del grupo? (equivale a tienePersonal en el taller).</summary>
        public static bool TieneGrupo(HttpContext contexto, GrupoMenu grupo)
        {
            var opciones = OpcionesUsuario(contexto);
            return grupo.Items.Any(i => opciones.Contains(i.Codigo));
        }

        /// <summary>Consulta las opciones y el perfil vigentes y los guarda en la sesión.</summary>
        public static List<string> CargarSesion(HttpContext contexto, string usuario)
        {
            var dao = new SeguridadDAO();
            var opciones = dao.OpcionesDeUsuario(usuario).OrderBy(o => o).ToList();
            string perfil = dao.PerfilDeUsuario(usuario);
            var datos = dao.ListarPerfiles().Find(p => p.Codigo == perfil);
            if (contexto.Session != null)
            {
                contexto.Session[SESION_USUARIO] = usuario;
                contexto.Session[SESION_OPCIONES] = opciones;
                contexto.Session[SESION_PERFIL] = perfil;
                contexto.Session[SESION_PERFIL_NOMBRE] = datos != null ? datos.Descripcion : perfil;
            }
            return opciones;
        }

        public static string PerfilNombre(HttpContext contexto)
        {
            OpcionesUsuario(contexto);
            return contexto.Session != null ? contexto.Session[SESION_PERFIL_NOMBRE] as string ?? "" : "";
        }

        public static string PerfilCodigo(HttpContext contexto)
        {
            OpcionesUsuario(contexto);
            return contexto.Session != null ? contexto.Session[SESION_PERFIL] as string ?? "" : "";
        }
    }
}
