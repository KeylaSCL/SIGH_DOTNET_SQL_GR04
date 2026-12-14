using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using SIGH_GR04.Datos;
using SIGH_GR04.Models;
using SIGH_GR04.Util;

namespace SIGH_GR04
{
    /// <summary>CRUD de departamentos (equivale a DepartamentoController del proyecto Java).</summary>
    public partial class Departamentos : PaginaBase
    {
        /// <summary>Opción del menú que exige esta página (ver Asignar perfiles).</summary>
        protected override string OpcionRequerida
        {
            get { return Permisos.DEPARTAMENTOS; }
        }

        private readonly DepartamentoDAO dao = new DepartamentoDAO();

        protected List<Departamento> Lista = new List<Departamento>();

        /// <summary>Ventana de modificación abierta (se conserva entre postbacks como el @ViewScoped de JSF).</summary>
        protected bool Editando
        {
            get { return ViewState["Editando"] as bool? ?? false; }
            set { ViewState["Editando"] = value; }
        }

        private bool recargado;

        protected void Page_Load(object sender, EventArgs e)
        {
            UsarEstiloGestion();
        }

        /// <summary>Después de procesar los botones, se lee la lista actualizada y se dibuja la página.</summary>
        protected void Page_PreRender(object sender, EventArgs e)
        {
            if (!recargado)
            {
                Cargar();
            }
            phListado.Visible = Lista.Count > 0;
            phVacio.Visible = Lista.Count == 0;
            modalHost.Visible = Editando;
        }

        private void Cargar()
        {
            recargado = true;
            try
            {
                Lista = dao.Listar();
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error al cargar departamentos: " + ex);
                Lista = new List<Departamento>();
                Error("No se pudo cargar la lista de departamentos.");
            }
            tablaDepartamentos.DataSource = Lista;
            tablaDepartamentos.DataBind();
        }

        // ---------------- REGISTRAR ----------------
        protected void Registrar(object sender, EventArgs e)
        {
            string codigo = LimpiarCodigo(codigoNuevo.Text);
            string descripcion = Texto(descripcionNuevo.Text);

            if (codigo.Length == 0)
            {
                Error("Ingrese el código del departamento.");
                return;
            }
            if (!Validar(codigo, descripcion, true))
            {
                return;
            }

            try
            {
                if (dao.Existe(codigo))
                {
                    Error("Ya existe un departamento con el código " + codigo + ".");
                    return;
                }
                dao.Insertar(new Departamento(codigo, descripcion));
                Info("Departamento " + codigo + " registrado correctamente.");
                LimpiarFormulario();
                Cargar();
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error SQL al registrar departamento " + codigo + ": " + ex);
                Error(ConexionBD.EsDuplicado(ex)
                    ? "Ya existe un departamento con el código " + codigo + "."
                    : "No se pudo registrar el departamento.");
            }
        }

        protected void Limpiar(object sender, EventArgs e)
        {
            LimpiarFormulario();
            CerrarEdicion();
        }

        private void LimpiarFormulario()
        {
            codigoNuevo.Text = "";
            descripcionNuevo.Text = "";
        }

        // ---------------- EDITAR / ELIMINAR (botones de cada fila) ----------------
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

        /// <summary>Abre la ventana de modificación con una copia del registro elegido.</summary>
        private void Editar(string codigo)
        {
            try
            {
                Departamento d = dao.Listar().Find(x => x.Codigo == codigo);
                if (d == null)
                {
                    Error("No se encontró el departamento. Actualice el listado y vuelva a intentar.");
                    Cargar();
                    return;
                }
                codigoEdicion.Text = d.Codigo;
                descripcionEdicion.Text = d.Descripcion;
                Editando = true;
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error al abrir la edición: " + ex);
                Error("No se pudo cargar el departamento.");
            }
        }

        protected void Actualizar(object sender, EventArgs e)
        {
            string codigo = codigoEdicion.Text;
            string descripcion = Texto(descripcionEdicion.Text);

            if (!Validar(codigo, descripcion, false))
            {
                return;
            }

            try
            {
                int filas = dao.Actualizar(new Departamento(codigo, descripcion));
                if (filas == 0)
                {
                    if (dao.Existe(codigo))
                    {
                        Info("La descripcion del departamento " + codigo + " no tenia cambios.");
                        CerrarEdicion();
                        Cargar();
                    }
                    else
                    {
                        Error("No se encontro el departamento. Actualice el listado y vuelva a intentar.");
                    }
                    return;
                }
                Info("Departamento " + codigo + " actualizado correctamente.");
                CerrarEdicion();
                Cargar();
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error SQL al actualizar departamento " + codigo + ": " + ex);
                Error(ex.Number == ConexionBD.ERROR_PERMISO
                    ? "La cuenta de SQL Server no tiene permiso UPDATE sobre PEDEP_DEPAR."
                    : "No se pudo actualizar el departamento. Revise el registro de la aplicación.");
            }
        }

        protected void CancelarEdicion(object sender, EventArgs e)
        {
            CerrarEdicion();
            LimpiarFormulario();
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
                Error("No se pudo identificar el departamento a eliminar.");
                return;
            }
            codigo = codigo.Trim();
            try
            {
                int filas = dao.Eliminar(codigo);
                if (filas == 0)
                {
                    Error(!dao.Existe(codigo)
                        ? "El departamento " + codigo + " ya no existe. Actualice el listado."
                        : "No se pudo eliminar el departamento " + codigo + ".");
                }
                else
                {
                    Info("Departamento " + codigo + " eliminado correctamente.");
                }
                Cargar();
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error SQL al eliminar departamento " + codigo + ": " + ex);
                if (ex.Number == ConexionBD.ERROR_PERMISO)
                {
                    Error("La cuenta de SQL Server no tiene permiso DELETE sobre PEDEP_DEPAR.");
                }
                else if (ex.Number == ConexionBD.ERROR_REFERENCIA)
                {
                    Error("No se puede eliminar: el departamento tiene registros asociados protegidos por la base de datos.");
                }
                else
                {
                    Error("No se pudo eliminar el departamento (" + ex.Message + ").");
                }
            }
        }

        // ---------------- UTILIDADES ----------------
        private bool Validar(string codigo, string descripcion, bool validarCodigo)
        {
            if (validarCodigo && codigo.Length != 3)
            {
                Error("El código debe tener exactamente 3 caracteres.");
                return false;
            }
            if (descripcion.Length == 0)
            {
                Error("Ingrese la descripción del departamento.");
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
