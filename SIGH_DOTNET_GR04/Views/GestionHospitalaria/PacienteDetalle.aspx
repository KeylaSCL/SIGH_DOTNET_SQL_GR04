<%@ Page Title="Ficha del paciente | SIGH" Language="C#" MasterPageFile="~/Views/Shared/Site.Master" AutoEventWireup="true" CodeBehind="PacienteDetalle.aspx.cs" Inherits="SIGH_GR04.PacienteDetalle" MaintainScrollPositionOnPostback="true" %>

<asp:Content ContentPlaceHolderID="Estilos" runat="server">
    <link rel="stylesheet" href="<%= ResolveUrl("~/Content/css/departamentos.css?v=4") %>" />
    <link rel="stylesheet" href="<%= ResolveUrl("~/Content/css/pacientes.css?v=4") %>" />
</asp:Content>

<asp:Content ContentPlaceHolderID="EtiquetaEncabezado" runat="server">
    <span class="dep-header-label">Administración hospitalaria</span>
</asp:Content>

<asp:Content ContentPlaceHolderID="Franja" runat="server">
    <input type="button" value="Volver a pacientes" class="boton boton-franja" onclick="location.href='<%= ResolveUrl("~/GestionHospitalaria/Pacientes") %>'" />
</asp:Content>

<asp:Content ContentPlaceHolderID="Principal" runat="server">
    <main class="dep-main">
        <div class="dep-shell">

            <!-- CABECERA: tarjeta de perfil con foto y datos básicos -->
            <section class="pac-perfil" aria-label="Resumen del paciente">
                <div class="pac-foto-form">
                    <div class="pac-foto-marco">
                        <% if (TieneFoto) { %>
                            <img class="pac-foto pac-foto-actual" alt="Foto del paciente"
                                 src="<%= ResolveUrl("~/Foto") %>?archivo=<%= Server.UrlEncode(Datos.Foto) %>" />
                        <% } else { %>
                            <div class="pac-avatar pac-foto-actual" aria-hidden="true"><%= Html.Texto(Paciente.Iniciales) %></div>
                        <% } %>
                        <img class="pac-foto pac-foto-preview" alt="Vista previa de la nueva foto" src="data:," />
                        <label for="archivoFoto" class="pac-foto-cambiar" title="Elegir una foto">
                            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"
                                 stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                                <path d="M23 19a2 2 0 0 1-2 2H3a2 2 0 0 1-2-2V8a2 2 0 0 1 2-2h4l2-3h6l2 3h4a2 2 0 0 1 2 2z" />
                                <circle cx="12" cy="13" r="4" />
                            </svg>
                            <span class="pac-oculto">Elegir foto</span>
                        </label>
                    </div>

                    <asp:FileUpload ID="archivoFoto" runat="server" CssClass="pac-file-input" accept="image/png,image/jpeg" />

                    <div class="pac-foto-controles">
                        <span class="pac-foto-ayuda" data-texto="JPG o PNG · máximo 2 MB">JPG o PNG · máximo 2 MB</span>
                        <div class="pac-foto-botones">
                            <label for="archivoFoto" class="dep-btn dep-btn-outline pac-btn-sm pac-elegir pac-sin-preview">
                                <%= TieneFoto ? "Cambiar foto" : "Elegir foto" %>
                            </label>
                            <asp:Button ID="btnGuardarFoto" runat="server" Text="Guardar foto"
                                        CssClass="dep-btn dep-btn-primary pac-btn-sm pac-solo-preview pac-oculto"
                                        OnClick="SubirFoto" />
                            <button type="button" class="dep-btn dep-btn-outline pac-btn-sm pac-cancelar-foto pac-solo-preview pac-oculto">Cancelar</button>
                        </div>
                        <% if (TieneFoto) { %>
                            <button type="button" class="pac-btn-texto pac-btn-peligro pac-sin-preview pac-abrir-quitar">
                                Quitar foto
                            </button>
                        <% } %>
                    </div>

                    <!-- Confirmación propia (no depende del confirm() del navegador) -->
                    <asp:Panel ID="modalQuitarFoto" runat="server" CssClass="dep-modal-backdrop pac-oculto pac-modal-quitar">
                        <section class="dep-dialog pac-dialog-quitar" role="alertdialog" aria-modal="true"
                                 aria-labelledby="tituloQuitarFoto">
                            <div class="pac-dialog-icono" aria-hidden="true">!</div>
                            <h2 id="tituloQuitarFoto">¿Quitar la foto del paciente?</h2>
                            <p>La foto actual se eliminará y se mostrarán las iniciales del paciente.
                                Puede subir otra cuando quiera.</p>
                            <div class="dep-dialog-actions">
                                <button type="button" class="dep-btn dep-btn-outline pac-cerrar-quitar">Cancelar</button>
                                <asp:Button ID="btnQuitarFoto" runat="server" Text="Sí, quitar foto"
                                            CssClass="dep-btn pac-btn-rojo" OnClick="QuitarFoto" />
                            </div>
                        </section>
                    </asp:Panel>
                </div>

                <div class="pac-info">
                    <div class="pac-info-top">
                        <span class="pac-codigo-chip"><%= Html.Texto(Paciente.IdHospitalario) %></span>
                        <span class="dep-estado dep-estado-<%= Html.Texto(Paciente.Estado) %>"><%= Html.Texto(Paciente.EstadoTexto) %></span>
                    </div>
                    <h1 class="pac-nombre"><%= Html.Texto(Paciente.Nombres + " " + Paciente.Apellidos) %></h1>

                    <dl class="pac-datos">
                        <div>
                            <dt>Documento</dt>
                            <dd><%= DatoOVacio(Paciente.NumeroDocumento == null ? null : Paciente.TipoDocumento + " · " + Paciente.NumeroDocumento) %></dd>
                        </div>
                        <div>
                            <dt>Fecha de nacimiento</dt>
                            <dd><%= DatoOVacio(Paciente.FechaNacimiento.HasValue ? Paciente.FechaNacimiento.Value.ToString("dd/MM/yyyy") : null) %></dd>
                        </div>
                        <div>
                            <dt>Teléfono</dt>
                            <dd><%= DatoOVacio(Paciente.Telefono) %></dd>
                        </div>
                        <div>
                            <dt>Correo electrónico</dt>
                            <dd><%= DatoOVacio(Paciente.Email) %></dd>
                        </div>
                    </dl>
                </div>
            </section>

            <!-- PESTAÑAS -->
            <div id="tabsHost">
                <nav class="pac-tabs" role="tablist" aria-label="Secciones de la ficha">
                    <asp:LinkButton ID="tabGeneral" runat="server" CommandArgument="general" OnCommand="SeleccionarTab" />
                    <asp:LinkButton ID="tabAcademico" runat="server" CommandArgument="academico" OnCommand="SeleccionarTab" />
                    <asp:LinkButton ID="tabFamiliar" runat="server" CommandArgument="familiar" OnCommand="SeleccionarTab" />
                </nav>

                <%= MensajesHtml(!EditandoAcademico && !EditandoFamiliar) %>

                <!-- ========== TAB 1: DATOS GENERALES ========== -->
                <asp:PlaceHolder ID="phGeneral" runat="server">
                    <section class="dep-card dep-card-crear">
                        <div class="dep-card-heading">
                            <span class="dep-step">01</span>
                            <div>
                                <h2>Datos generales</h2>
                                <p>Información física y personal básica del paciente.</p>
                            </div>
                        </div>

                        <asp:Panel ID="formGeneral" runat="server" CssClass="dep-form" DefaultButton="btnGuardarDatos">
                            <div class="dep-form-grid">
                                <div class="dep-field">
                                    <asp:Label runat="server" AssociatedControlID="sexo" Text="Sexo" />
                                    <asp:DropDownList ID="sexo" runat="server" />
                                </div>
                                <div class="dep-field">
                                    <asp:Label runat="server" AssociatedControlID="estadoCivil" Text="Estado civil" />
                                    <asp:DropDownList ID="estadoCivil" runat="server" />
                                </div>
                                <div class="dep-field">
                                    <asp:Label runat="server" AssociatedControlID="peso" Text="Peso (kg)" />
                                    <asp:TextBox ID="peso" runat="server" MaxLength="7" />
                                    <small>Ejemplo: 68.5</small>
                                </div>
                                <div class="dep-field">
                                    <asp:Label runat="server" AssociatedControlID="estatura" Text="Estatura (cm)" />
                                    <asp:TextBox ID="estatura" runat="server" MaxLength="6" />
                                    <small>Ejemplo: 170</small>
                                </div>
                                <div class="dep-field">
                                    <asp:Label runat="server" AssociatedControlID="tipoSangre" Text="Tipo de sangre" />
                                    <asp:DropDownList ID="tipoSangre" runat="server" />
                                </div>
                            </div>

                            <div class="pac-acciones">
                                <asp:Button ID="btnGuardarDatos" runat="server" Text="Guardar datos generales"
                                            CssClass="dep-btn dep-btn-primary" OnClick="GuardarDatos" />
                            </div>
                        </asp:Panel>
                    </section>
                </asp:PlaceHolder>

                <!-- ========== TAB 2: DATOS ACADÉMICOS ========== -->
                <asp:PlaceHolder ID="phAcademico" runat="server">
                    <div class="dep-grid">
                        <section class="dep-card dep-card-crear">
                            <div class="dep-card-heading">
                                <span class="dep-step">01</span>
                                <div>
                                    <h2>Nuevo registro académico</h2>
                                    <p>Agregue un nivel de estudios con su institución y título.</p>
                                </div>
                            </div>

                            <asp:Panel ID="formAcademico" runat="server" CssClass="dep-form" DefaultButton="btnAgregarAcademico">
                                <div class="dep-field">
                                    <asp:Label runat="server" AssociatedControlID="nivelNuevo" Text="Nivel" />
                                    <asp:DropDownList ID="nivelNuevo" runat="server" />
                                </div>
                                <div class="dep-field">
                                    <asp:Label runat="server" AssociatedControlID="institucionNueva" Text="Institución" />
                                    <asp:TextBox ID="institucionNueva" runat="server" MaxLength="100" />
                                </div>
                                <div class="dep-field">
                                    <asp:Label runat="server" AssociatedControlID="tituloNuevo" Text="Título" />
                                    <asp:TextBox ID="tituloNuevo" runat="server" MaxLength="100" />
                                </div>
                                <div class="dep-form-actions">
                                    <asp:Button ID="btnAgregarAcademico" runat="server" Text="Agregar registro"
                                                CssClass="dep-btn dep-btn-primary" OnClick="RegistrarAcademico" />
                                    <asp:Button ID="btnLimpiarAcademico" runat="server" Text="Limpiar formulario"
                                                CssClass="dep-btn dep-btn-outline" OnClick="LimpiarAcademico" />
                                </div>
                            </asp:Panel>
                        </section>

                        <section class="dep-card dep-card-lista">
                            <div class="dep-card-heading dep-list-heading">
                                <div class="dep-title-inline">
                                    <span class="dep-step">02</span>
                                    <div>
                                        <h2>Formación registrada</h2>
                                        <p>Niveles de estudio, instituciones y títulos.</p>
                                    </div>
                                </div>
                                <span class="dep-count-chip"><%= Academicos.Count %> en total</span>
                            </div>

                            <asp:PlaceHolder ID="phAcademicosLista" runat="server">
                                <div class="dep-table-scroll">
                                    <asp:Repeater ID="tablaAcademicos" runat="server" OnItemCommand="AccionAcademico">
                                        <HeaderTemplate>
                                            <table class="tabla dep-table tabla-simple">
                                                <thead><tr><th scope="col">Nivel</th><th scope="col">Institución</th><th scope="col">Título</th><th scope="col">Acciones</th></tr></thead>
                                                <tbody>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <tr>
                                                <td class="col-desc"><span class="dep-code"><%# Html.Texto(Eval("Nivel")) %></span></td>
                                                <td class="col-desc"><%# Html.Texto(Eval("Institucion")) %></td>
                                                <td class="col-desc"><%# Html.Texto(Eval("Titulo")) %></td>
                                                <td class="col-acciones">
                                                    <div class="dep-row-actions">
                                                        <asp:Button runat="server" Text="Editar" CssClass="dep-row-btn dep-row-btn-edit"
                                                                    CommandName="Editar" CommandArgument='<%# Eval("Codigo") %>' />
                                                        <asp:Button runat="server" Text="Eliminar" CssClass="dep-row-btn dep-row-btn-delete"
                                                                    CommandName="Eliminar" CommandArgument='<%# Eval("Codigo") %>'
                                                                    OnClientClick="return confirm('¿Eliminar este registro académico?');" />
                                                    </div>
                                                </td>
                                            </tr>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                                </tbody>
                                            </table>
                                        </FooterTemplate>
                                    </asp:Repeater>
                                </div>
                            </asp:PlaceHolder>

                            <asp:PlaceHolder ID="phAcademicosVacio" runat="server">
                                <div class="dep-empty">
                                    <div class="dep-empty-icon" aria-hidden="true">+</div>
                                    <h3>Aún no hay datos académicos</h3>
                                    <p>Agregue el primer registro en el formulario de la izquierda.</p>
                                </div>
                            </asp:PlaceHolder>
                        </section>
                    </div>
                </asp:PlaceHolder>

                <!-- ========== TAB 3: DATOS FAMILIARES ========== -->
                <asp:PlaceHolder ID="phFamiliar" runat="server">
                    <div class="dep-grid">
                        <section class="dep-card dep-card-crear">
                            <div class="dep-card-heading">
                                <span class="dep-step">01</span>
                                <div>
                                    <h2>Nuevo familiar</h2>
                                    <p>Familiares o contactos de emergencia del paciente.</p>
                                </div>
                            </div>

                            <asp:Panel ID="formFamiliar" runat="server" CssClass="dep-form" DefaultButton="btnAgregarFamiliar">
                                <div class="dep-field">
                                    <asp:Label runat="server" AssociatedControlID="nombreFamNuevo" Text="Nombre completo" />
                                    <asp:TextBox ID="nombreFamNuevo" runat="server" MaxLength="100" />
                                </div>
                                <div class="dep-field">
                                    <asp:Label runat="server" AssociatedControlID="parentescoNuevo" Text="Parentesco" />
                                    <asp:DropDownList ID="parentescoNuevo" runat="server" />
                                </div>
                                <div class="dep-field">
                                    <asp:Label runat="server" AssociatedControlID="telefonoFamNuevo" Text="Teléfono" />
                                    <asp:TextBox ID="telefonoFamNuevo" runat="server" MaxLength="15" />
                                </div>
                                <div class="dep-form-actions">
                                    <asp:Button ID="btnAgregarFamiliar" runat="server" Text="Agregar familiar"
                                                CssClass="dep-btn dep-btn-primary" OnClick="RegistrarFamiliar" />
                                    <asp:Button ID="btnLimpiarFamiliar" runat="server" Text="Limpiar formulario"
                                                CssClass="dep-btn dep-btn-outline" OnClick="LimpiarFamiliar" />
                                </div>
                            </asp:Panel>
                        </section>

                        <section class="dep-card dep-card-lista">
                            <div class="dep-card-heading dep-list-heading">
                                <div class="dep-title-inline">
                                    <span class="dep-step">02</span>
                                    <div>
                                        <h2>Familiares registrados</h2>
                                        <p>Nombre, parentesco y teléfono de contacto.</p>
                                    </div>
                                </div>
                                <span class="dep-count-chip"><%= Familiares.Count %> en total</span>
                            </div>

                            <asp:PlaceHolder ID="phFamiliaresLista" runat="server">
                                <div class="dep-table-scroll">
                                    <asp:Repeater ID="tablaFamiliares" runat="server" OnItemCommand="AccionFamiliar">
                                        <HeaderTemplate>
                                            <table class="tabla dep-table tabla-simple">
                                                <thead><tr><th scope="col">Nombre</th><th scope="col">Parentesco</th><th scope="col">Teléfono</th><th scope="col">Acciones</th></tr></thead>
                                                <tbody>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <tr>
                                                <td class="col-desc"><%# Html.Texto(Eval("Nombre")) %></td>
                                                <td class="col-desc"><span class="dep-code"><%# Html.Texto(Eval("Parentesco")) %></span></td>
                                                <td class="col-desc"><%# Html.Texto(Eval("Telefono")) %></td>
                                                <td class="col-acciones">
                                                    <div class="dep-row-actions">
                                                        <asp:Button runat="server" Text="Editar" CssClass="dep-row-btn dep-row-btn-edit"
                                                                    CommandName="Editar" CommandArgument='<%# Eval("Codigo") %>' />
                                                        <asp:Button runat="server" Text="Eliminar" CssClass="dep-row-btn dep-row-btn-delete"
                                                                    CommandName="Eliminar" CommandArgument='<%# Eval("Codigo") %>'
                                                                    OnClientClick="return confirm('¿Eliminar este familiar?');" />
                                                    </div>
                                                </td>
                                            </tr>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                                </tbody>
                                            </table>
                                        </FooterTemplate>
                                    </asp:Repeater>
                                </div>
                            </asp:PlaceHolder>

                            <asp:PlaceHolder ID="phFamiliaresVacio" runat="server">
                                <div class="dep-empty">
                                    <div class="dep-empty-icon" aria-hidden="true">+</div>
                                    <h3>Aún no hay familiares</h3>
                                    <p>Agregue el primero en el formulario de la izquierda.</p>
                                </div>
                            </asp:PlaceHolder>
                        </section>
                    </div>
                </asp:PlaceHolder>

                <!-- ========== MODAL: EDITAR ACADÉMICO ========== -->
                <asp:Panel ID="modalAcademico" runat="server" CssClass="dep-modal-backdrop" DefaultButton="btnGuardarAcademico">
                    <section class="dep-dialog" role="dialog" aria-modal="true">
                        <div class="dep-dialog-header">
                            <span class="dep-eyebrow">EDITAR REGISTRO</span>
                            <h2>Modificar dato académico</h2>
                            <p>Revise la información y guarde los cambios.</p>
                        </div>

                        <%= MensajesHtml(EditandoAcademico) %>

                        <div class="dep-form">
                            <asp:HiddenField ID="codigoAcademicoEdit" runat="server" />
                            <div class="dep-field">
                                <asp:Label runat="server" AssociatedControlID="nivelEdit" Text="Nivel" />
                                <asp:DropDownList ID="nivelEdit" runat="server" />
                            </div>
                            <div class="dep-field">
                                <asp:Label runat="server" AssociatedControlID="institucionEdit" Text="Institución" />
                                <asp:TextBox ID="institucionEdit" runat="server" MaxLength="100" />
                            </div>
                            <div class="dep-field">
                                <asp:Label runat="server" AssociatedControlID="tituloEdit" Text="Título" />
                                <asp:TextBox ID="tituloEdit" runat="server" MaxLength="100" />
                            </div>
                            <div class="dep-dialog-actions">
                                <asp:Button ID="btnCancelarAcademico" runat="server" Text="Cancelar" CssClass="dep-btn dep-btn-outline" OnClick="CancelarEdicionAcademico" />
                                <asp:Button ID="btnGuardarAcademico" runat="server" Text="Guardar cambios" CssClass="dep-btn dep-btn-primary" OnClick="ActualizarAcademico" />
                            </div>
                        </div>
                    </section>
                </asp:Panel>

                <!-- ========== MODAL: EDITAR FAMILIAR ========== -->
                <asp:Panel ID="modalFamiliar" runat="server" CssClass="dep-modal-backdrop" DefaultButton="btnGuardarFamiliar">
                    <section class="dep-dialog" role="dialog" aria-modal="true">
                        <div class="dep-dialog-header">
                            <span class="dep-eyebrow">EDITAR REGISTRO</span>
                            <h2>Modificar familiar</h2>
                            <p>Revise la información y guarde los cambios.</p>
                        </div>

                        <%= MensajesHtml(EditandoFamiliar) %>

                        <div class="dep-form">
                            <asp:HiddenField ID="codigoFamiliarEdit" runat="server" />
                            <div class="dep-field">
                                <asp:Label runat="server" AssociatedControlID="nombreFamEdit" Text="Nombre completo" />
                                <asp:TextBox ID="nombreFamEdit" runat="server" MaxLength="100" />
                            </div>
                            <div class="dep-field">
                                <asp:Label runat="server" AssociatedControlID="parentescoEdit" Text="Parentesco" />
                                <asp:DropDownList ID="parentescoEdit" runat="server" />
                            </div>
                            <div class="dep-field">
                                <asp:Label runat="server" AssociatedControlID="telefonoFamEdit" Text="Teléfono" />
                                <asp:TextBox ID="telefonoFamEdit" runat="server" MaxLength="15" />
                            </div>
                            <div class="dep-dialog-actions">
                                <asp:Button ID="btnCancelarFamiliar" runat="server" Text="Cancelar" CssClass="dep-btn dep-btn-outline" OnClick="CancelarEdicionFamiliar" />
                                <asp:Button ID="btnGuardarFamiliar" runat="server" Text="Guardar cambios" CssClass="dep-btn dep-btn-primary" OnClick="ActualizarFamiliar" />
                            </div>
                        </div>
                    </section>
                </asp:Panel>
            </div>
        </div>
    </main>
</asp:Content>

<asp:Content ContentPlaceHolderID="Scripts" runat="server">
    <script src="<%= ResolveUrl("~/Scripts/pacientes.js") %>?v=4" defer="defer"></script>
</asp:Content>
