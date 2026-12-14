using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;
using SIGH_GR04.Datos;
using SIGH_GR04.Models;
using SIGH_GR04.Util;

namespace SIGH_GR04
{
    /// <summary>Ficha del paciente (equivale a PacienteDetalleController del proyecto Java).</summary>
    public partial class PacienteDetalle : PaginaBase
    {
        /// <summary>Opción del menú que exige esta página (ver Asignar perfiles).</summary>
        protected override string OpcionRequerida
        {
            get { return Permisos.PACIENTES; }
        }

        public const string TAB_GENERAL = "general";
        public const string TAB_ACADEMICO = "academico";
        public const string TAB_FAMILIAR = "familiar";

        private static readonly Regex TELEFONO = new Regex(@"^[0-9+() -]{7,15}$");
        private static readonly List<string> TIPOS_SANGRE = new List<string> { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" };
        private static readonly List<string> NIVELES = new List<string> { "Educación básica", "Bachillerato",
            "Técnico/Tecnológico", "Tercer nivel (grado)", "Cuarto nivel (posgrado)" };
        private static readonly List<string> PARENTESCOS = new List<string> { "Padre", "Madre", "Hermano/a",
            "Cónyuge", "Hijo/a", "Abuelo/a", "Tío/a", "Primo/a", "Otro" };

        private readonly PacienteDAO pacienteDao = new PacienteDAO();
        private readonly DatoGeneralDAO datoDao = new DatoGeneralDAO();
        private readonly AcademicoDAO academicoDao = new AcademicoDAO();
        private readonly FamiliarDAO familiarDao = new FamiliarDAO();

        private int id;                                    // parámetro ?id=
        protected Paciente Paciente;
        protected DatoGeneral Datos = new DatoGeneral();
        protected List<Academico> Academicos = new List<Academico>();
        protected List<Familiar> Familiares = new List<Familiar>();

        protected string Tab
        {
            get { return ViewState["Tab"] as string ?? TAB_GENERAL; }
            set { ViewState["Tab"] = value; }
        }

        protected bool EditandoAcademico
        {
            get { return ViewState["EditAca"] as bool? ?? false; }
            set { ViewState["EditAca"] = value; }
        }

        protected bool EditandoFamiliar
        {
            get { return ViewState["EditFam"] as bool? ?? false; }
            set { ViewState["EditFam"] = value; }
        }

        protected bool TieneFoto
        {
            get { return !string.IsNullOrEmpty(Datos.Foto); }
        }

        // ---------------- CARGA ----------------
        protected void Page_Load(object sender, EventArgs e)
        {
            UsarEstiloGestion();
            ((Site)Master).MigaExtra = "Ficha";
            if (!int.TryParse(Request.QueryString["id"], out id))
            {
                NoEncontrado();
                return;
            }
            try
            {
                Paciente = pacienteDao.BuscarPorCodigo(id);
                if (Paciente == null)
                {
                    NoEncontrado();
                    return;
                }
                Datos = datoDao.Buscar(id) ?? new DatoGeneral { PacienteCodigo = id };

                if (!IsPostBack)
                {
                    LlenarListas();
                    MostrarDatosGenerales();
                }
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error al cargar la ficha del paciente: " + ex);
                Error("No se pudo cargar la información del paciente.");
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            if (Paciente == null)
            {
                return;
            }
            try
            {
                Academicos = academicoDao.Listar(id);
                Familiares = familiarDao.Listar(id);
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error al cargar los datos de la ficha: " + ex);
                Error("No se pudo cargar la información del paciente.");
            }
            tablaAcademicos.DataSource = Academicos;
            tablaAcademicos.DataBind();
            tablaFamiliares.DataSource = Familiares;
            tablaFamiliares.DataBind();

            tabGeneral.CssClass = ClaseTab(TAB_GENERAL);
            tabGeneral.Text = "Datos generales";
            tabAcademico.CssClass = ClaseTab(TAB_ACADEMICO);
            tabAcademico.Text = "Datos académicos <span class=\"pac-tab-num\">" + Academicos.Count + "</span>";
            tabFamiliar.CssClass = ClaseTab(TAB_FAMILIAR);
            tabFamiliar.Text = "Datos familiares <span class=\"pac-tab-num\">" + Familiares.Count + "</span>";

            phGeneral.Visible = Tab == TAB_GENERAL;
            phAcademico.Visible = Tab == TAB_ACADEMICO;
            phFamiliar.Visible = Tab == TAB_FAMILIAR;
            phAcademicosLista.Visible = Academicos.Count > 0;
            phAcademicosVacio.Visible = Academicos.Count == 0;
            phFamiliaresLista.Visible = Familiares.Count > 0;
            phFamiliaresVacio.Visible = Familiares.Count == 0;
            modalAcademico.Visible = EditandoAcademico;
            modalFamiliar.Visible = EditandoFamiliar;
            modalQuitarFoto.Visible = TieneFoto;
        }

        private string ClaseTab(string nombre)
        {
            return "pac-tab" + (Tab == nombre ? " pac-tab-activa" : "");
        }

        private void NoEncontrado()
        {
            Paciente = null;
            Error("No se encontró el paciente solicitado.");
            RedirigirConMensajes("~/GestionHospitalaria/Pacientes");
        }

        private void LlenarListas()
        {
            Llenar(sexo, datoDao.ListarGeneros(), "-- Seleccione --");
            Llenar(estadoCivil, datoDao.ListarEstadosCiviles(), "-- Seleccione --");
            Llenar(tipoSangre, TIPOS_SANGRE, "-- Seleccione --");
            Llenar(nivelNuevo, NIVELES, "-- Seleccione un nivel --");
            Llenar(nivelEdit, NIVELES, null);
            Llenar(parentescoNuevo, PARENTESCOS, "-- Seleccione --");
            Llenar(parentescoEdit, PARENTESCOS, null);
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

        private static void Llenar(DropDownList lista, IEnumerable<string> items, string vacio)
        {
            lista.Items.Clear();
            if (vacio != null)
            {
                lista.Items.Add(new ListItem(vacio, ""));
            }
            foreach (var s in items)
            {
                lista.Items.Add(new ListItem(s, s));
            }
        }

        private static void Seleccionar(DropDownList lista, string valor)
        {
            lista.ClearSelection();
            var item = lista.Items.FindByValue(valor ?? "");
            if (item != null)
            {
                item.Selected = true;
            }
        }

        private void MostrarDatosGenerales()
        {
            Seleccionar(sexo, Datos.GeneroCodigo);
            Seleccionar(estadoCivil, Datos.EstadoCivilCodigo);
            Seleccionar(tipoSangre, Datos.TipoSangre);
            peso.Text = Datos.Peso.HasValue ? Datos.Peso.Value.ToString("0.##", CultureInfo.InvariantCulture) : "";
            estatura.Text = Datos.Estatura.HasValue ? Datos.Estatura.Value.ToString("0.##", CultureInfo.InvariantCulture) : "";
        }

        /// <summary>Valor o la etiqueta gris "Sin registrar".</summary>
        protected static string DatoOVacio(string valor)
        {
            return string.IsNullOrWhiteSpace(valor)
                ? "<span class=\"pac-vacio\">Sin registrar</span>"
                : Html.Texto(valor);
        }

        // ---------------- PESTAÑAS ----------------
        protected void SeleccionarTab(object sender, CommandEventArgs e)
        {
            Tab = Convert.ToString(e.CommandArgument);
            EditandoAcademico = false;
            EditandoFamiliar = false;
        }

        // ---------------- FOTO ----------------
        protected void SubirFoto(object sender, EventArgs e)
        {
            if (Paciente == null)
            {
                return;
            }
            try
            {
                string nuevo = FotoUtil.Guardar(archivoFoto.HasFile ? archivoFoto.PostedFile : null, id);
                string anterior = Datos.Foto;
                datoDao.ActualizarFoto(id, nuevo);
                Datos.Foto = nuevo;
                FotoUtil.Eliminar(anterior);
                Info("Foto actualizada correctamente.");
            }
            catch (ArgumentException ex)
            {
                Error(ex.Message);
            }
            catch (Exception ex) when (ex is IOException || ex is SqlException || ex is UnauthorizedAccessException)
            {
                System.Diagnostics.Trace.TraceError("Error al guardar la foto: " + ex);
                Error("No se pudo guardar la foto.");
            }
            RecargarFicha();
        }

        protected void QuitarFoto(object sender, EventArgs e)
        {
            if (Paciente == null)
            {
                return;
            }
            try
            {
                string anterior = Datos.Foto;
                datoDao.ActualizarFoto(id, null);
                Datos.Foto = null;
                FotoUtil.Eliminar(anterior);
                Info("Foto eliminada.");
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error al quitar la foto: " + ex);
                Error("No se pudo quitar la foto.");
            }
            RecargarFicha();
        }

        /// <summary>Vuelve a la ficha con su ?id= (patrón POST-redirect-GET) conservando los mensajes.</summary>
        private void RecargarFicha()
        {
            RedirigirConMensajes("~/GestionHospitalaria/Pacientes/Ficha?id=" + id);
        }

        // ---------------- DATOS GENERALES ----------------
        protected void GuardarDatos(object sender, EventArgs e)
        {
            if (Paciente == null)
            {
                return;
            }
            Datos.PacienteCodigo = id;
            Datos.GeneroCodigo = VacioANulo(sexo.SelectedValue);
            Datos.EstadoCivilCodigo = VacioANulo(estadoCivil.SelectedValue);
            Datos.TipoSangre = VacioANulo(tipoSangre.SelectedValue);

            bool ok = true;
            decimal? valorPeso, valorEstatura;
            if (!LeerDecimal(peso.Text, out valorPeso))
            {
                Error("Ingrese un peso válido (use punto para decimales)."); ok = false;
            }
            else if (valorPeso.HasValue && (valorPeso < 0.5m || valorPeso > 500m))
            {
                Error("El peso debe estar entre 0.5 y 500 kg."); ok = false;
            }
            if (!LeerDecimal(estatura.Text, out valorEstatura))
            {
                Error("Ingrese una estatura válida (use punto para decimales)."); ok = false;
            }
            else if (valorEstatura.HasValue && (valorEstatura < 20m || valorEstatura > 260m))
            {
                Error("La estatura debe estar entre 20 y 260 cm."); ok = false;
            }
            if (Datos.TipoSangre != null && !TIPOS_SANGRE.Contains(Datos.TipoSangre))
            {
                Error("Seleccione un tipo de sangre válido."); ok = false;
            }
            if (!ok)
            {
                return;
            }
            Datos.Peso = valorPeso.HasValue ? Math.Round(valorPeso.Value, 2, MidpointRounding.AwayFromZero) : (decimal?)null;
            Datos.Estatura = valorEstatura.HasValue ? Math.Round(valorEstatura.Value, 2, MidpointRounding.AwayFromZero) : (decimal?)null;
            try
            {
                datoDao.Guardar(Datos);
                Info("Datos generales guardados correctamente.");
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error SQL al guardar datos generales: " + ex);
                Error(ex.Number == ConexionBD.ERROR_REFERENCIA
                    ? "El sexo o el estado civil seleccionado no es válido."
                    : "No se pudieron guardar los datos generales.");
            }
        }

        /// <summary>Vacío = null. Acepta punto (o coma) como separador decimal.</summary>
        private static bool LeerDecimal(string texto, out decimal? valor)
        {
            valor = null;
            string t = (texto ?? "").Trim().Replace(',', '.');
            if (t.Length == 0)
            {
                return true;
            }
            decimal d;
            if (decimal.TryParse(t, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out d))
            {
                valor = d;
                return true;
            }
            return false;
        }

        // ---------------- ACADÉMICOS ----------------
        protected void RegistrarAcademico(object sender, EventArgs e)
        {
            var a = new Academico
            {
                PacienteCodigo = id,
                Nivel = Texto(nivelNuevo.SelectedValue),
                Institucion = Texto(institucionNueva.Text),
                Titulo = Texto(tituloNuevo.Text)
            };
            if (!ValidarAcademico(a))
            {
                return;
            }
            try
            {
                academicoDao.Insertar(a);
                Info("Registro académico agregado correctamente.");
                LimpiarAcademico(null, EventArgs.Empty);
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error SQL al registrar dato académico: " + ex);
                Error("No se pudo registrar el dato académico.");
            }
        }

        protected void LimpiarAcademico(object sender, EventArgs e)
        {
            nivelNuevo.SelectedIndex = 0;
            institucionNueva.Text = "";
            tituloNuevo.Text = "";
        }

        protected void AccionAcademico(object source, RepeaterCommandEventArgs e)
        {
            int codigo;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out codigo))
            {
                return;
            }
            if (e.CommandName == "Editar")
            {
                Academico a = academicoDao.Listar(id).Find(x => x.Codigo == codigo);
                if (a == null)
                {
                    Error("El registro ya no existe.");
                    return;
                }
                codigoAcademicoEdit.Value = a.Codigo.ToString(CultureInfo.InvariantCulture);
                Seleccionar(nivelEdit, a.Nivel);
                institucionEdit.Text = a.Institucion;
                tituloEdit.Text = a.Titulo;
                EditandoAcademico = true;
            }
            else if (e.CommandName == "Eliminar")
            {
                try
                {
                    int filas = academicoDao.Eliminar(codigo, id);
                    if (filas == 0)
                    {
                        Error("El registro ya no existe.");
                    }
                    else
                    {
                        Info("Registro académico eliminado correctamente.");
                    }
                }
                catch (SqlException ex)
                {
                    System.Diagnostics.Trace.TraceError("Error SQL al eliminar dato académico: " + ex);
                    Error("No se pudo eliminar el registro académico.");
                }
            }
        }

        protected void ActualizarAcademico(object sender, EventArgs e)
        {
            int codigo;
            int.TryParse(codigoAcademicoEdit.Value, out codigo);
            var a = new Academico
            {
                Codigo = codigo,
                PacienteCodigo = id,
                Nivel = Texto(nivelEdit.SelectedValue),
                Institucion = Texto(institucionEdit.Text),
                Titulo = Texto(tituloEdit.Text)
            };
            if (!ValidarAcademico(a))
            {
                return;
            }
            try
            {
                academicoDao.Actualizar(a);
                Info("Registro académico actualizado correctamente.");
                EditandoAcademico = false;
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error SQL al actualizar dato académico: " + ex);
                Error("No se pudo actualizar el dato académico.");
            }
        }

        protected void CancelarEdicionAcademico(object sender, EventArgs e)
        {
            EditandoAcademico = false;
        }

        private bool ValidarAcademico(Academico a)
        {
            bool ok = true;
            if (!NIVELES.Contains(a.Nivel))
            {
                Error("Seleccione el nivel de estudios."); ok = false;
            }
            if (a.Institucion.Length == 0 || a.Institucion.Length > 100)
            {
                Error("Ingrese la institución (máximo 100 caracteres)."); ok = false;
            }
            if (a.Titulo.Length == 0 || a.Titulo.Length > 100)
            {
                Error("Ingrese el título obtenido (máximo 100 caracteres)."); ok = false;
            }
            return ok;
        }

        // ---------------- FAMILIARES (GHCON_CONTA) ----------------
        protected void RegistrarFamiliar(object sender, EventArgs e)
        {
            var f = new Familiar
            {
                PacienteCodigo = id,
                Nombre = Texto(nombreFamNuevo.Text),
                Parentesco = Texto(parentescoNuevo.SelectedValue),
                Telefono = Texto(telefonoFamNuevo.Text)
            };
            if (!ValidarFamiliar(f))
            {
                return;
            }
            try
            {
                familiarDao.Insertar(f);
                Info("Familiar agregado correctamente.");
                LimpiarFamiliar(null, EventArgs.Empty);
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error SQL al registrar familiar: " + ex);
                Error("No se pudo registrar el familiar.");
            }
        }

        protected void LimpiarFamiliar(object sender, EventArgs e)
        {
            nombreFamNuevo.Text = "";
            parentescoNuevo.SelectedIndex = 0;
            telefonoFamNuevo.Text = "";
        }

        protected void AccionFamiliar(object source, RepeaterCommandEventArgs e)
        {
            int codigo;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out codigo))
            {
                return;
            }
            if (e.CommandName == "Editar")
            {
                Familiar f = familiarDao.Listar(id).Find(x => x.Codigo == codigo);
                if (f == null)
                {
                    Error("El registro ya no existe.");
                    return;
                }
                codigoFamiliarEdit.Value = f.Codigo.ToString(CultureInfo.InvariantCulture);
                nombreFamEdit.Text = f.Nombre;
                Seleccionar(parentescoEdit, f.Parentesco);
                telefonoFamEdit.Text = f.Telefono;
                EditandoFamiliar = true;
            }
            else if (e.CommandName == "Eliminar")
            {
                try
                {
                    int filas = familiarDao.Eliminar(codigo, id);
                    if (filas == 0)
                    {
                        Error("El registro ya no existe.");
                    }
                    else
                    {
                        Info("Familiar eliminado correctamente.");
                    }
                }
                catch (SqlException ex)
                {
                    System.Diagnostics.Trace.TraceError("Error SQL al eliminar familiar: " + ex);
                    Error("No se pudo eliminar el familiar.");
                }
            }
        }

        protected void ActualizarFamiliar(object sender, EventArgs e)
        {
            int codigo;
            int.TryParse(codigoFamiliarEdit.Value, out codigo);
            var f = new Familiar
            {
                Codigo = codigo,
                PacienteCodigo = id,
                Nombre = Texto(nombreFamEdit.Text),
                Parentesco = Texto(parentescoEdit.SelectedValue),
                Telefono = Texto(telefonoFamEdit.Text)
            };
            if (!ValidarFamiliar(f))
            {
                return;
            }
            try
            {
                familiarDao.Actualizar(f);
                Info("Familiar actualizado correctamente.");
                EditandoFamiliar = false;
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Error SQL al actualizar familiar: " + ex);
                Error("No se pudo actualizar el familiar.");
            }
        }

        protected void CancelarEdicionFamiliar(object sender, EventArgs e)
        {
            EditandoFamiliar = false;
        }

        private bool ValidarFamiliar(Familiar f)
        {
            bool ok = true;
            if (f.Nombre.Length == 0 || f.Nombre.Length > 100)
            {
                Error("Ingrese el nombre del familiar (máximo 100 caracteres)."); ok = false;
            }
            if (!PARENTESCOS.Contains(f.Parentesco))
            {
                Error("Seleccione el parentesco."); ok = false;
            }
            if (!TELEFONO.IsMatch(f.Telefono))
            {
                Error("El teléfono debe tener entre 7 y 15 caracteres (números, +, espacios o guiones)."); ok = false;
            }
            return ok;
        }
    }
}
