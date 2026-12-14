using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using SIGH_GR04.Datos;
using SIGH_GR04.Models;
using SIGH_GR04.Util;

namespace SIGH_GR04
{
    /// <summary>CRUD de cargos (equivale a CargoController del proyecto Java).</summary>
    public partial class Cargos : PaginaBase
    {
        /// <summary>Opción del menú que exige esta página (ver Asignar perfiles).</summary>
        protected override string OpcionRequerida
        {
            get { return Permisos.CARGOS; }
        }

        private readonly CargoDAO cargoDao = new CargoDAO();
        private readonly DepartamentoDAO departamentoDao = new DepartamentoDAO();

        protected List<Cargo> Lista = new List<Cargo>();
        private List<Departamento> departamentos = new List<Departamento>();
        private bool recargado;

        protected bool Editando
        {
            get { return ViewState["Editando"] as bool? ?? false; }
            set { ViewState["Editando"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            UsarEstiloGestion();
            if (!IsPostBack)
            {
                CargarDepartamentos();
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            if (!recargado)
            {
                Cargar();
            }
            phListado.Visible = Lista.Count > 0;
            phVacio.Visible = Lista.Count == 0;
            phSinDepartamentos.Visible = departamentoNuevo.Items.Count <= 1;
            btnRegistrar.Enabled = departamentoNuevo.Items.Count > 1;
            modalHost.Visible = Editando;
        }

        private void Cargar()
        {
            recargado = true;
            try
            {
                Lista = cargoDao.Listar();
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error al cargar cargos: " + ex);
                Lista = new List<Cargo>();
                Error("No se pudo cargar la lista de cargos.");
            }
            tablaCargos.DataSource = Lista;
            tablaCargos.DataBind();
        }

        /// <summary>Llena las listas desplegables conservando lo que estaba seleccionado.</summary>
        private void CargarDepartamentos()
        {
            try
            {
                departamentos = departamentoDao.Listar();
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error al cargar departamentos: " + ex);
                departamentos = new List<Departamento>();
                Error("No se pudo cargar la lista de departamentos.");
            }
            Llenar(departamentoNuevo, true);
            Llenar(departamentoEdicion, false);
        }

        private void Llenar(DropDownList lista, bool conOpcionVacia)
        {
            string seleccionado = lista.SelectedValue;
            lista.Items.Clear();
            if (conOpcionVacia)
            {
                lista.Items.Add(new ListItem("-- Seleccione un departamento --", ""));
            }
            foreach (var d in departamentos)
            {
                lista.Items.Add(new ListItem(d.Codigo + " - " + d.Descripcion, d.Codigo));
            }
            if (lista.Items.FindByValue(seleccionado ?? "") != null)
            {
                lista.SelectedValue = seleccionado;
            }
        }

        // ---------------- REGISTRAR ----------------
        protected void Registrar(object sender, EventArgs e)
        {
            string codigo = LimpiarCodigo(codigoNuevo.Text);
            string descripcion = Texto(descripcionNuevo.Text);
            string depCodigo = Texto(departamentoNuevo.SelectedValue);

            if (codigo.Length == 0)
            {
                Error("Ingrese el código del cargo.");
                return;
            }
            if (!Validar(codigo, descripcion, depCodigo, true))
            {
                return;
            }

            try
            {
                if (!departamentoDao.Existe(depCodigo))
                {
                    Error("El departamento seleccionado ya no existe. Se actualizó la lista.");
                    CargarDepartamentos();
                    return;
                }
                if (cargoDao.Existe(codigo))
                {
                    Error("Ya existe un cargo con el código " + codigo + ".");
                    return;
                }
                cargoDao.Insertar(new Cargo(codigo, descripcion, depCodigo, null));
                Info("Cargo " + codigo + " registrado correctamente.");
                LimpiarFormulario();
                Cargar();
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error SQL al registrar cargo " + codigo + ": " + ex);
                if (ConexionBD.EsDuplicado(ex))
                {
                    Error("Ya existe un cargo con el código " + codigo + ".");
                }
                else if (ex.Number == ConexionBD.ERROR_REFERENCIA)
                {
                    Error("El departamento seleccionado no es válido.");
                }
                else
                {
                    Error("No se pudo registrar el cargo.");
                }
            }
        }

        protected void Limpiar(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            codigoNuevo.Text = "";
            descripcionNuevo.Text = "";
            departamentoNuevo.SelectedIndex = 0;
        }

        // ---------------- EDITAR / ELIMINAR ----------------
        protected void AccionFila(object source, RepeaterCommandEventArgs e)
        {
            string codigo = Convert.ToString(e.CommandArgument);
            if (e.CommandName == "Editar")
            {
                Editar(codigo);
            }
            else if (e.CommandName == "Eliminar")
            {
                Eliminar(codigo);
            }
        }

        private void Editar(string codigo)
        {
            try
            {
                Cargo c = cargoDao.Listar().Find(x => x.Codigo == codigo);
                if (c == null)
                {
                    Error("No se encontró el cargo. Actualice el listado y vuelva a intentar.");
                    return;
                }
                CargarDepartamentos();
                codigoEdicion.Text = c.Codigo;
                descripcionEdicion.Text = c.Descripcion;
                if (departamentoEdicion.Items.FindByValue(c.DepartamentoCodigo) != null)
                {
                    departamentoEdicion.SelectedValue = c.DepartamentoCodigo;
                }
                Editando = true;
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error al abrir la edición: " + ex);
                Error("No se pudo cargar el cargo.");
            }
        }

        protected void Actualizar(object sender, EventArgs e)
        {
            string codigo = codigoEdicion.Text;
            string descripcion = Texto(descripcionEdicion.Text);
            string depCodigo = Texto(departamentoEdicion.SelectedValue);

            if (!Validar(codigo, descripcion, depCodigo, false))
            {
                return;
            }

            try
            {
                int filas = cargoDao.Actualizar(new Cargo(codigo, descripcion, depCodigo, null));
                if (filas == 0)
                {
                    if (cargoDao.Existe(codigo))
                    {
                        Info("El cargo " + codigo + " no tenía cambios.");
                        CerrarEdicion();
                        Cargar();
                    }
                    else
                    {
                        Error("No se encontró el cargo. Actualice el listado y vuelva a intentar.");
                    }
                    return;
                }
                Info("Cargo " + codigo + " actualizado correctamente.");
                CerrarEdicion();
                Cargar();
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error SQL al actualizar cargo " + codigo + ": " + ex);
                if (ex.Number == ConexionBD.ERROR_REFERENCIA)
                {
                    Error("El departamento seleccionado no es válido.");
                }
                else if (ex.Number == ConexionBD.ERROR_PERMISO)
                {
                    Error("La cuenta de SQL Server no tiene permiso UPDATE sobre PECAR_CARGO.");
                }
                else
                {
                    Error("No se pudo actualizar el cargo. Revise el registro de la aplicación.");
                }
            }
        }

        protected void CancelarEdicion(object sender, EventArgs e)
        {
            CerrarEdicion();
        }

        private void CerrarEdicion()
        {
            Editando = false;
            codigoEdicion.Text = "";
            descripcionEdicion.Text = "";
        }

        private void Eliminar(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
            {
                Error("No se pudo identificar el cargo a eliminar.");
                return;
            }
            codigo = codigo.Trim();
            try
            {
                int filas = cargoDao.Eliminar(codigo);
                if (filas == 0)
                {
                    Error("El cargo " + codigo + " ya no existe. Actualice el listado.");
                }
                else
                {
                    Info("Cargo " + codigo + " eliminado correctamente.");
                }
                Cargar();
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error SQL al eliminar cargo " + codigo + ": " + ex);
                if (ex.Number == ConexionBD.ERROR_PERMISO)
                {
                    Error("La cuenta de SQL Server no tiene permiso DELETE sobre PECAR_CARGO.");
                }
                else if (ex.Number == ConexionBD.ERROR_REFERENCIA)
                {
                    Error("No se puede eliminar: el cargo tiene registros asociados.");
                }
                else
                {
                    Error("No se pudo eliminar el cargo (" + ex.Message + ").");
                }
            }
        }

        // ---------------- UTILIDADES ----------------
        private bool Validar(string codigo, string descripcion, string depCodigo, bool validarCodigo)
        {
            if (validarCodigo && codigo.Length != 3)
            {
                Error("El código debe tener exactamente 3 caracteres.");
                return false;
            }
            if (depCodigo.Length == 0)
            {
                Error("Seleccione un departamento de la lista.");
                return false;
            }
            if (descripcion.Length == 0)
            {
                Error("Ingrese la descripción del cargo.");
                return false;
            }
            if (descripcion.Length > 50)
            {
                Error("La descripción no puede superar 50 caracteres.");
                return false;
            }
            return true;
        }

        private static string LimpiarCodigo(string s)
        {
            return s == null ? "" : s.Trim().ToUpperInvariant();
        }
    }
}
