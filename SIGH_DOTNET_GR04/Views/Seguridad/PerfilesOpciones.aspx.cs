using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;
using SIGH_GR04.Datos;
using SIGH_GR04.Models;
using SIGH_GR04.Util;

namespace SIGH_GR04
{
    /// <summary>
    /// Seguridad -> Adm. tablas básicas -> "Perfiles Opciones" (POP):
    /// crear y modificar perfiles (XEPER_PERFI). Equivale a PerfilCatalogoController del proyecto Java.
    /// </summary>
    public partial class PerfilesOpciones : PaginaBase
    {
        protected override string OpcionRequerida
        {
            get { return Permisos.PERFILES_OPCIONES; }
        }

        private readonly SeguridadDAO dao = new SeguridadDAO();

        protected List<Perfil> Lista = new List<Perfil>();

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
                Lista = dao.ListarPerfiles();
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error al cargar perfiles: " + ex);
                Lista = new List<Perfil>();
                Error("No se pudo cargar la lista de perfiles.");
            }
            tablaPerfiles.DataSource = Lista;
            tablaPerfiles.DataBind();
        }

        // ---------------- REGISTRAR ----------------
        protected void Registrar(object sender, EventArgs e)
        {
            string codigo = Texto(codigoNuevo.Text).ToUpperInvariant();
            string descripcion = Texto(descripcionNuevo.Text);
            string observacion = VacioANulo(observacionNuevo.Text);

            if (!Validar(codigo, descripcion, observacion, true))
            {
                return;
            }

            try
            {
                if (dao.ExistePerfil(codigo))
                {
                    Error("Ya existe un perfil con el código " + codigo + ".");
                    return;
                }
                var perfil = new Perfil
                {
                    Codigo = codigo,
                    Descripcion = descripcion,
                    Observacion = observacion
                };
                dao.InsertarPerfil(perfil);
                Info("Se creó el perfil " + descripcion + " (" + codigo + "). Ahora asígnele usuarios y opciones en Seguridad → Procesos.");
                LimpiarFormulario();
                Cargar();
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error SQL al crear perfil " + codigo + ": " + ex);
                Error(ConexionBD.EsDuplicado(ex)
                    ? "Ya existe un perfil con el código " + codigo + "."
                    : "No se pudo crear el perfil.");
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
            observacionNuevo.Text = "";
        }

        // ---------------- EDITAR ----------------
        protected void AccionFila(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Editar")
            {
                Editar(Convert.ToString(e.CommandArgument));
            }
        }

        private void Editar(string codigo)
        {
            try
            {
                Perfil p = dao.ListarPerfiles().Find(x => x.Codigo == (codigo ?? "").Trim());
                if (p == null)
                {
                    Error("El perfil ya no existe. Actualice el listado.");
                    Cargar();
                    return;
                }
                codigoEdicion.Text = p.Codigo;
                descripcionEdicion.Text = p.Descripcion;
                observacionEdicion.Text = p.Observacion ?? "";
                Editando = true;
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error al cargar el perfil para editar: " + ex);
                Error("No se pudo cargar el perfil.");
            }
        }

        protected void Actualizar(object sender, EventArgs e)
        {
            string codigo = Texto(codigoEdicion.Text).ToUpperInvariant();
            string descripcion = Texto(descripcionEdicion.Text);
            string observacion = VacioANulo(observacionEdicion.Text);

            if (!Validar(codigo, descripcion, observacion, false))
            {
                return;
            }

            try
            {
                int filas = dao.ActualizarPerfil(new Perfil
                {
                    Codigo = codigo,
                    Descripcion = descripcion,
                    Observacion = observacion
                });
                if (filas == 0)
                {
                    Error("El perfil ya no existe. Actualice el listado.");
                }
                else
                {
                    Info("Perfil " + codigo + " actualizado correctamente.");
                }
                CerrarEdicion();
                Cargar();
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error SQL al actualizar perfil " + codigo + ": " + ex);
                Error("No se pudo actualizar el perfil.");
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
            observacionEdicion.Text = "";
        }

        private bool Validar(string codigo, string descripcion, string observacion, bool nuevo)
        {
            bool ok = true;
            if (nuevo && !Regex.IsMatch(codigo, "^[A-Z0-9]{2,8}$"))
            {
                Error("El código debe tener de 2 a 8 letras o números, sin espacios. Ejemplo: ENF.");
                ok = false;
            }
            if (descripcion.Length == 0 || descripcion.Length > 100)
            {
                Error("Ingrese el nombre del perfil (máximo 100 caracteres).");
                ok = false;
            }
            if (observacion != null && observacion.Length > 250)
            {
                Error("La observación no puede superar 250 caracteres.");
                ok = false;
            }
            return ok;
        }
    }
}
