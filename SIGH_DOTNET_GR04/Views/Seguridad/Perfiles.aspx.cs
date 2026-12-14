using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI.WebControls;
using SIGH_GR04.Datos;
using SIGH_GR04.Models;
using SIGH_GR04.Util;

namespace SIGH_GR04
{
    /// <summary>
    /// Asignación de usuarios a perfiles y de opciones del menú a perfiles
    /// (equivale a SeguridadController.AsignarRol del proyecto de referencia).
    /// </summary>
    public partial class Perfiles : PaginaBase
    {
        private const string TAB_USUARIOS = "usuarios";
        private const string TAB_OPCIONES = "opciones";

        private readonly SeguridadDAO dao = new SeguridadDAO();

        protected List<Perfil> Lista = new List<Perfil>();
        protected Perfil PerfilSeleccionado;
        protected List<UsuarioPerfil> Disponibles = new List<UsuarioPerfil>();
        protected List<UsuarioPerfil> Asignados = new List<UsuarioPerfil>();
        protected int OpcionesActivas;

        /// <summary>
        /// La misma vista atiende dos opciones del menú: "Asignar Usuarios Perfil" (PER) y
        /// "Asignar Opción Perfil" (AOP). Cada una tiene su ruta y su permiso (RouteConfig).
        /// </summary>
        protected override string OpcionRequerida
        {
            get { return RouteData.Values["opcion"] as string ?? Permisos.PERFILES; }
        }

        /// <summary>Pestaña según la ruta: PER = usuarios, AOP = opciones del menú.</summary>
        protected string Tab
        {
            get { return OpcionRequerida == Permisos.OPCIONES_PERFIL ? TAB_OPCIONES : TAB_USUARIOS; }
        }

        private string CodigoPerfil
        {
            get { return cboPerfil.SelectedValue; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            UsarEstiloGestion();
            if (!IsPostBack)
            {
                try
                {
                    cboPerfil.Items.Clear();
                    cboPerfil.Items.Add(new ListItem("-- Seleccione un perfil --", ""));
                    foreach (var p in dao.ListarPerfiles())
                    {
                        cboPerfil.Items.Add(new ListItem(p.Descripcion + " (" + p.Codigo + ")", p.Codigo));
                    }
                    // Permite abrir directamente un perfil: ~/Seguridad/AsignarUsuariosPerfil?perfil=MED
                    string inicial = Request.QueryString["perfil"];
                    if (inicial != null && cboPerfil.Items.FindByValue(inicial) != null)
                    {
                        cboPerfil.SelectedValue = inicial;
                    }
                }
                catch (SqlException ex)
                {
                    System.Diagnostics.Trace.TraceError("Error al cargar perfiles: " + ex);
                    Error("No se pudo cargar la lista de perfiles. ¿Se ejecutó sql/03_PERFILES_SQLServer.sql?");
                }
            }
        }

        /// <summary>Después de procesar los botones se leen los datos actualizados y se dibuja la página.</summary>
        protected void Page_PreRender(object sender, EventArgs e)
        {
            try
            {
                Lista = dao.ListarPerfiles();
                PerfilSeleccionado = Lista.Find(p => p.Codigo == CodigoPerfil);
                if (PerfilSeleccionado != null)
                {
                    Disponibles = dao.ObtenerNoAsignados(PerfilSeleccionado.Codigo);
                    Asignados = dao.ObtenerAsignados(PerfilSeleccionado.Codigo);
                    var arbol = dao.ObtenerArbol(PerfilSeleccionado.Codigo);
                    OpcionesActivas = arbol.Sum(s => s.Opciones.Count(o => o.Activo));
                    rptSistemas.DataSource = arbol;
                    rptSistemas.DataBind();
                }
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error al cargar la configuración del perfil: " + ex);
                Error("No se pudo cargar la información del perfil.");
            }
            rptDisponibles.DataSource = Disponibles;
            rptDisponibles.DataBind();
            rptAsignados.DataSource = Asignados;
            rptAsignados.DataBind();

            phGestion.Visible = PerfilSeleccionado != null;
            phUsuarios.Visible = Tab == TAB_USUARIOS;
            phOpciones.Visible = Tab == TAB_OPCIONES;
            string perfilQs = string.IsNullOrEmpty(CodigoPerfil) ? "" : "?perfil=" + Server.UrlEncode(CodigoPerfil);
            tabUsuarios.NavigateUrl = "~/Seguridad/AsignarUsuariosPerfil" + perfilQs;
            tabOpciones.NavigateUrl = "~/Seguridad/AsignarOpcionPerfil" + perfilQs;
            tabUsuarios.Visible = TienePermiso(Permisos.PERFILES);
            tabOpciones.Visible = TienePermiso(Permisos.OPCIONES_PERFIL);
            tabUsuarios.CssClass = "pac-tab" + (Tab == TAB_USUARIOS ? " pac-tab-activa" : "");
            tabUsuarios.Text = "Asignar usuarios <span class=\"pac-tab-num\">" + Asignados.Count + "</span>";
            tabOpciones.CssClass = "pac-tab" + (Tab == TAB_OPCIONES ? " pac-tab-activa" : "");
            tabOpciones.Text = "Opciones del menú <span class=\"pac-tab-num\">" + OpcionesActivas + "</span>";
            btnRetirar.Enabled = PerfilSeleccionado != null && PerfilSeleccionado.Codigo != SeguridadDAO.PERFIL_INVITADO;
        }

        protected void CambiarPerfil(object sender, EventArgs e)
        {
            // Los datos del perfil elegido se cargan en Page_PreRender.
        }

        /// <summary>Opción que no se puede quitar: "Asignar perfiles" en el perfil Administrador.</summary>
        protected bool Bloqueada(object codigoOpcion)
        {
            return CodigoPerfil == SeguridadDAO.PERFIL_ADMIN && SeguridadDAO.OPCIONES_SEGURIDAD.Contains(Convert.ToString(codigoOpcion));
        }

        // ---------------- PESTAÑA 1: USUARIOS ----------------
        protected void AsignarSeleccionados(object sender, EventArgs e)
        {
            var usuarios = Seleccionados("disp");
            if (!ValidarSeleccion(usuarios))
            {
                return;
            }
            try
            {
                int n = dao.Asignar(usuarios, CodigoPerfil);
                Info(n + (n == 1 ? " usuario asignado" : " usuarios asignados") + " al perfil " + NombrePerfil() + ".");
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error al asignar perfil: " + ex);
                Error("No se pudo asignar el perfil.");
            }
        }

        protected void RetirarSeleccionados(object sender, EventArgs e)
        {
            var usuarios = Seleccionados("asig");
            if (!ValidarSeleccion(usuarios))
            {
                return;
            }
            try
            {
                int n = dao.Desasignar(usuarios);
                Info(n + (n == 1 ? " usuario retirado" : " usuarios retirados") + " del perfil " + NombrePerfil()
                     + ". Quedan como Invitado / Por asignar.");
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error al retirar perfil: " + ex);
                Error("No se pudo retirar el perfil.");
            }
        }

        private List<string> Seleccionados(string campo)
        {
            return (Request.Form.GetValues(campo) ?? new string[0])
                .Select(s => s.Trim()).Where(s => s.Length > 0).Distinct().ToList();
        }

        private bool ValidarSeleccion(List<string> usuarios)
        {
            if (string.IsNullOrEmpty(CodigoPerfil))
            {
                Error("Seleccione primero un perfil.");
                return false;
            }
            if (usuarios.Count == 0)
            {
                Error("Marque al menos un usuario de la lista.");
                return false;
            }
            // Evita que el administrador se quite a sí mismo el acceso a esta pantalla.
            if (usuarios.Any(u => string.Equals(u, UsuarioActual, StringComparison.OrdinalIgnoreCase)))
            {
                Error("No puede cambiar su propio perfil. Pida a otro administrador que lo haga.");
                return false;
            }
            return true;
        }

        // ---------------- PESTAÑA 2: OPCIONES DEL MENÚ ----------------
        protected void GuardarPermisos(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(CodigoPerfil))
            {
                Error("Seleccione primero un perfil.");
                return;
            }
            var opciones = new HashSet<string>(Seleccionados("opcion"));
            if (CodigoPerfil == SeguridadDAO.PERFIL_ADMIN)
            {
                opciones.UnionWith(SeguridadDAO.OPCIONES_SEGURIDAD); // los checkbox deshabilitados no se envían
            }
            try
            {
                // Solo se aceptan códigos que existen en XEOPC_OPCIO
                var validos = new HashSet<string>(dao.ObtenerArbol(CodigoPerfil).SelectMany(s => s.Opciones).Select(o => o.Codigo));
                opciones.IntersectWith(validos);
                dao.GuardarPermisos(CodigoPerfil, opciones);
                Info("Permisos del perfil " + NombrePerfil() + " guardados correctamente.");
                // Si es el perfil del usuario actual, se recarga Session["opcionesUsuario"] (menú dinámico).
                if (CodigoPerfil == Controllers.MenuController.PerfilCodigo(Context))
                {
                    Controllers.MenuController.CargarSesion(Context, UsuarioActual);
                }
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error al guardar permisos: " + ex);
                Error("No se pudieron guardar los permisos.");
            }
        }

        private string NombrePerfil()
        {
            var item = cboPerfil.SelectedItem;
            return item != null ? item.Text : CodigoPerfil;
        }
    }
}
