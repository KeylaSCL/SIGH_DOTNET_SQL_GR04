using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;
using SIGH_GR04.Datos;
using SIGH_GR04.Models;
using SIGH_GR04.Util;

namespace SIGH_GR04
{
    /// <summary>CRUD de pacientes (equivale a PacienteController del proyecto Java).</summary>
    public partial class Pacientes : PaginaBase
    {
        /// <summary>Opción del menú que exige esta página (ver Asignar perfiles).</summary>
        protected override string OpcionRequerida
        {
            get { return Permisos.PACIENTES; }
        }

        private static readonly Regex EMAIL = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        private static readonly Regex TELEFONO = new Regex(@"^[0-9+() -]{7,15}$");
        private static readonly Regex NOMBRE = new Regex(@"^\p{L}[\p{L} .'-]*$");
        private static readonly Regex CEDULA = new Regex(@"^\d{10}$");
        private static readonly Regex PASAPORTE = new Regex(@"^[A-Z0-9]{5,20}$");

        public static readonly List<Catalogo> TiposDocumento = new List<Catalogo>
        {
            new Catalogo("CED", "Cédula"), new Catalogo("PAS", "Pasaporte")
        };
        public static readonly List<Catalogo> Estados = new List<Catalogo>
        {
            new Catalogo("A", "Activo"), new Catalogo("I", "Inactivo")
        };

        private readonly PacienteDAO dao = new PacienteDAO();
        private readonly DatoGeneralDAO datoDao = new DatoGeneralDAO();

        protected List<Paciente> Lista = new List<Paciente>();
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
                // El documento es opcional: la primera opción permite guardar sin documento.
                Llenar(tipoDocNuevo, TiposDocumento, "-- Sin documento --");
                Llenar(tipoDocEdicion, TiposDocumento, "-- Sin documento --");
                Llenar(estadoEdicion, Estados, null);
                LimpiarFormulario();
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
            modalHost.Visible = Editando;
        }

        private static void Llenar(DropDownList lista, IEnumerable<Catalogo> items, string vacio)
        {
            lista.Items.Clear();
            if (vacio != null)
            {
                lista.Items.Add(new ListItem(vacio, ""));
            }
            foreach (var c in items)
            {
                lista.Items.Add(new ListItem(c.Descripcion, c.Codigo));
            }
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
                System.Diagnostics.Trace.TraceError("Error al cargar pacientes: " + ex);
                Lista = new List<Paciente>();
                Error("No se pudo cargar la lista de pacientes.");
            }
            tablaPacientes.DataSource = Lista;
            tablaPacientes.DataBind();
        }

        // ---------------- REGISTRAR ----------------
        protected void Registrar(object sender, EventArgs e)
        {
            var p = new Paciente
            {
                TipoDocumento = tipoDocNuevo.SelectedValue,
                NumeroDocumento = numDocNuevo.Text,
                Nombres = nombresNuevo.Text,
                Apellidos = apellidosNuevo.Text,
                FechaNacimiento = LeerFecha(fechaNacNuevo.Text),
                Telefono = telefonoNuevo.Text,
                Email = emailNuevo.Text,
                Direccion = direccionNuevo.Text
            };
            Normalizar(p);
            if (!Validar(p, false, fechaNacNuevo.Text))
            {
                return;
            }
            try
            {
                if (p.NumeroDocumento != null && dao.ExisteDocumento(p.TipoDocumento, p.NumeroDocumento, null))
                {
                    Error("Ya existe un paciente con el documento " + p.NumeroDocumento + ".");
                    return;
                }
                p.Estado = "A";
                p.FechaRegistro = DateTime.Now;
                dao.Insertar(p);
                Info("Paciente registrado con el código " + p.IdHospitalario + ".");
                LimpiarFormulario();
                Cargar();
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error SQL al registrar paciente: " + ex);
                Error(ConexionBD.EsDuplicado(ex)
                    ? "Ya existe un paciente con ese documento."
                    : "No se pudo registrar el paciente.");
            }
        }

        protected void Limpiar(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            tipoDocNuevo.SelectedValue = "CED";
            numDocNuevo.Text = nombresNuevo.Text = apellidosNuevo.Text = "";
            fechaNacNuevo.Text = telefonoNuevo.Text = emailNuevo.Text = direccionNuevo.Text = "";
        }

        // ---------------- EDITAR / ELIMINAR ----------------
        protected void AccionFila(object source, RepeaterCommandEventArgs e)
        {
            int codigo;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out codigo))
            {
                return;
            }
            if (e.CommandName == "Editar")
            {
                Editar(codigo);
            }
            else if (e.CommandName == "Eliminar")
            {
                Eliminar(codigo);
            }
        }

        private void Editar(int codigo)
        {
            try
            {
                Paciente p = dao.BuscarPorCodigo(codigo);
                if (p == null)
                {
                    Error("No se encontró el paciente. Actualice el listado.");
                    return;
                }
                codigoPacienteEdicion.Value = p.Codigo.ToString(CultureInfo.InvariantCulture);
                codigoEdicion.Text = p.IdHospitalario;
                estadoEdicion.SelectedValue = p.Estado;
                tipoDocEdicion.SelectedValue = p.TipoDocumento ?? "";
                numDocEdicion.Text = p.NumeroDocumento ?? "";
                nombresEdicion.Text = p.Nombres;
                apellidosEdicion.Text = p.Apellidos;
                fechaNacEdicion.Text = p.FechaNacimiento.HasValue ? p.FechaNacimiento.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : "";
                telefonoEdicion.Text = p.Telefono;
                emailEdicion.Text = p.Email;
                direccionEdicion.Text = p.Direccion;
                Editando = true;
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error al abrir la edición del paciente: " + ex);
                Error("No se pudo cargar el paciente.");
            }
        }

        protected void Actualizar(object sender, EventArgs e)
        {
            int codigo;
            if (!int.TryParse(codigoPacienteEdicion.Value, out codigo))
            {
                Error("No se pudo identificar el paciente.");
                return;
            }
            var p = new Paciente
            {
                Codigo = codigo,
                IdHospitalario = codigoEdicion.Text,
                Estado = estadoEdicion.SelectedValue,
                TipoDocumento = tipoDocEdicion.SelectedValue,
                NumeroDocumento = numDocEdicion.Text,
                Nombres = nombresEdicion.Text,
                Apellidos = apellidosEdicion.Text,
                FechaNacimiento = LeerFecha(fechaNacEdicion.Text),
                Telefono = telefonoEdicion.Text,
                Email = emailEdicion.Text,
                Direccion = direccionEdicion.Text
            };
            Normalizar(p);
            if (!Validar(p, true, fechaNacEdicion.Text))
            {
                return;
            }
            try
            {
                if (p.NumeroDocumento != null && dao.ExisteDocumento(p.TipoDocumento, p.NumeroDocumento, p.Codigo))
                {
                    Error("Ya existe otro paciente con el documento " + p.NumeroDocumento + ".");
                    return;
                }
                int filas = dao.Actualizar(p);
                if (filas == 0 && dao.BuscarPorCodigo(p.Codigo) == null)
                {
                    Error("No se encontró el paciente. Actualice el listado.");
                    return;
                }
                Info("Paciente " + p.IdHospitalario + " actualizado correctamente.");
                CerrarEdicion();
                Cargar();
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error SQL al actualizar paciente: " + ex);
                Error(ConexionBD.EsDuplicado(ex)
                    ? "Ya existe otro paciente con ese documento."
                    : "No se pudo actualizar el paciente. Revise el registro de la aplicación.");
            }
        }

        protected void CancelarEdicion(object sender, EventArgs e)
        {
            CerrarEdicion();
        }

        private void CerrarEdicion()
        {
            Editando = false;
            codigoPacienteEdicion.Value = "";
        }

        private void Eliminar(int codigo)
        {
            try
            {
                Paciente p = dao.BuscarPorCodigo(codigo);
                string id = p != null ? p.IdHospitalario : "con código " + codigo;
                DatoGeneral datos = null;
                try
                {
                    datos = datoDao.Buscar(codigo);
                }
                catch (SqlException)
                {
                    // Solo sirve para borrar la foto; no impide eliminar.
                }
                int filas = dao.Eliminar(codigo);
                if (filas == 0)
                {
                    Error("El paciente " + id + " ya no existe. Actualice el listado.");
                }
                else
                {
                    if (datos != null)
                    {
                        FotoUtil.Eliminar(datos.Foto);
                    }
                    Info("Paciente " + id + " eliminado correctamente.");
                }
                Cargar();
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error SQL al eliminar paciente: " + ex);
                Error(ex.Number == ConexionBD.ERROR_REFERENCIA
                    ? "No se puede eliminar: el paciente tiene información clínica o administrativa asociada."
                    : "No se pudo eliminar el paciente.");
            }
        }

        // ---------------- UTILIDADES ----------------
        private static DateTime? LeerFecha(string texto)
        {
            DateTime f;
            return DateTime.TryParseExact((texto ?? "").Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out f)
                ? f : (DateTime?)null;
        }

        private static void Normalizar(Paciente p)
        {
            // Documento opcional: sin número no se guarda ni tipo ni número.
            p.NumeroDocumento = VacioANulo(p.NumeroDocumento);
            if (p.NumeroDocumento == null)
            {
                p.TipoDocumento = null;
            }
            else
            {
                p.NumeroDocumento = p.NumeroDocumento.ToUpperInvariant();
                p.TipoDocumento = VacioANulo(p.TipoDocumento);
            }
            p.Nombres = Texto(p.Nombres);
            p.Apellidos = Texto(p.Apellidos);
            p.Telefono = VacioANulo(p.Telefono);
            p.Email = VacioANulo(p.Email);
            p.Direccion = VacioANulo(p.Direccion);
        }

        private bool Validar(Paciente p, bool edicion, string fechaTexto)
        {
            bool ok = true;
            string tipo = p.TipoDocumento;
            string num = p.NumeroDocumento;

            // El documento es opcional; si se escribe un número se valida según su tipo.
            if (num != null)
            {
                if (string.IsNullOrEmpty(tipo) || TiposDocumento.All(t => t.Codigo != tipo))
                {
                    Error("Seleccione el tipo de documento (Cédula o Pasaporte)."); ok = false;
                }
                else if (tipo == "CED" && !CEDULA.IsMatch(num))
                {
                    Error("La cédula debe tener exactamente 10 dígitos."); ok = false;
                }
                else if (tipo == "PAS" && !PASAPORTE.IsMatch(num))
                {
                    Error("El pasaporte debe tener entre 5 y 20 letras o números, sin espacios."); ok = false;
                }
            }
            if (p.Nombres.Length == 0 || p.Nombres.Length > 80 || !NOMBRE.IsMatch(p.Nombres))
            {
                Error("Ingrese los nombres (solo letras, máximo 80 caracteres)."); ok = false;
            }
            if (p.Apellidos.Length == 0 || p.Apellidos.Length > 80 || !NOMBRE.IsMatch(p.Apellidos))
            {
                Error("Ingrese los apellidos (solo letras, máximo 80 caracteres)."); ok = false;
            }
            DateTime? fn = p.FechaNacimiento;
            if (fn == null)
            {
                Error(string.IsNullOrWhiteSpace(fechaTexto)
                    ? "Ingrese la fecha de nacimiento."
                    : "La fecha de nacimiento no es válida."); ok = false;
            }
            else if (fn.Value.Date > DateTime.Today || fn.Value < new DateTime(1900, 1, 1))
            {
                Error("La fecha de nacimiento no es válida."); ok = false;
            }
            if (p.Telefono != null && !TELEFONO.IsMatch(p.Telefono))
            {
                Error("El teléfono debe tener entre 7 y 15 caracteres (números, +, espacios o guiones)."); ok = false;
            }
            if (p.Email != null && (p.Email.Length > 80 || !EMAIL.IsMatch(p.Email)))
            {
                Error("Ingrese un correo electrónico válido."); ok = false;
            }
            if (p.Direccion != null && p.Direccion.Length > 150)
            {
                Error("La dirección no puede superar 150 caracteres."); ok = false;
            }
            if (edicion && Estados.All(x => x.Codigo != p.Estado))
            {
                Error("Seleccione el estado del paciente."); ok = false;
            }
            return ok;
        }
    }
}
