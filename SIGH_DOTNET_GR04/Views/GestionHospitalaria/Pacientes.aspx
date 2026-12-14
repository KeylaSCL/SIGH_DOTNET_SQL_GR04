<%@ Page Title="Gestión de pacientes | SIGH" Language="C#" MasterPageFile="~/Views/Shared/Site.Master" AutoEventWireup="true" CodeBehind="Pacientes.aspx.cs" Inherits="SIGH_GR04.Pacientes" MaintainScrollPositionOnPostback="true" %>

<asp:Content ContentPlaceHolderID="Estilos" runat="server">
    <link rel="stylesheet" href="<%= ResolveUrl("~/Content/css/departamentos.css?v=4") %>" />
    <link rel="stylesheet" href="<%= ResolveUrl("~/Content/css/pacientes.css?v=4") %>" />
</asp:Content>

<asp:Content ContentPlaceHolderID="EtiquetaEncabezado" runat="server">
    <span class="dep-header-label">Administración hospitalaria</span>
</asp:Content>

<asp:Content ContentPlaceHolderID="Franja" runat="server">
    <input type="button" value="Volver al inicio" class="boton boton-franja" onclick="location.href='<%= ResolveUrl("~/Inicio") %>'" />
</asp:Content>

<asp:Content ContentPlaceHolderID="Principal" runat="server">
    <main class="dep-main">
        <div class="dep-shell">
            <div class="dep-introduccion">
                <div class="dep-intro-copy">
                    <span class="dep-eyebrow">MÓDULO DE PACIENTES</span>
                    <h1>Gestión de pacientes</h1>
                    <p>Registre pacientes, búsquelos por documento o nombre y abra su ficha con el botón Ver para completar sus datos generales, académicos y familiares.</p>
                </div>
                <div class="dep-counter" aria-label="Número de pacientes registrados">
                    <span class="dep-counter-num"><%= Lista.Count %></span>
                    <span class="dep-counter-caption">Pacientes<br />registrados</span>
                </div>
            </div>

            <div id="mensajesHost"><%= MensajesHtml(!Editando) %></div>

            <div class="dep-grid dep-grid-apilada">
              
                <!-- LISTADO -->
                <section class="dep-card dep-card-lista" aria-labelledby="tituloListado">
                    <div class="dep-card-heading dep-list-heading">
                        <div class="dep-title-inline">
                            <span class="dep-step">01</span>
                            <div>
                                <h2 id="tituloListado">Pacientes registrados</h2>
                                <p>Busque un paciente y use Ver para abrir su ficha completa.</p>
                            </div>
                        </div>
                        <div class="dep-heading-actions">
                            <span class="dep-count-chip"><%= Lista.Count %> en total</span>
                            <!-- REPORTE GENERAL: PDF con indicadores, gráficas y listado de todos los pacientes.
                                 Los filtros se envían a ~/Reportes/PDF (ReporteController) y el PDF se abre en una pestaña nueva. -->
                            <% if (TienePermiso(Permisos.REPORTE_PACIENTES)) { %>
                            <div class="dep-report-form">
                                <label for="repEstado" class="dep-sr-only">Estado</label>
                                <select id="repEstado" title="Filtrar por estado">
                                    <option value="">Todos los estados</option>
                                    <option value="A">Activos</option>
                                    <option value="I">Inactivos</option>
                                </select>
                                <label for="repGenero" class="dep-sr-only">Género</label>
                                <select id="repGenero" title="Filtrar por género">
                                    <option value="">Todos los géneros</option>
                                    <option value="MAS">Masculino</option>
                                    <option value="FEM">Femenino</option>
                                    <option value="OTR">Otro</option>
                                </select>
                                <button type="button" id="btnReportePacientes" class="dep-btn dep-btn-primary dep-btn-reporte"
                                        title="Generar reporte general de pacientes en PDF">Generar reporte PDF</button>
                            </div>
                            <% } %>
                        </div>
                    </div>

                    <asp:PlaceHolder ID="phListado" runat="server">
                        <div class="dep-toolbar">
                            <div class="dep-search-wrap">
                                <label for="buscadorDepartamentos">Buscar paciente</label>
                                <div class="dep-search-controls">
                                    <input id="buscadorDepartamentos" type="search"
                                           placeholder="Código, documento, nombres o apellidos" autocomplete="off" />
                                    <button type="button" id="btnLimpiarBusqueda" class="dep-btn-search-clear">Limpiar</button>
                                </div>
                            </div>
                            <span id="contadorDepartamentos" class="dep-results-count" aria-live="polite"></span>
                        </div>

                        <div class="dep-table-scroll">
                            <asp:Repeater ID="tablaPacientes" runat="server" OnItemCommand="AccionFila">
                                <HeaderTemplate>
                                    <table id="tablaPacientes" class="tabla dep-table tabla-pacientes">
                                        <thead><tr><th scope="col">Código</th><th scope="col">Paciente</th><th scope="col">Documento</th><th scope="col">Estado</th><th scope="col">Acciones</th></tr></thead>
                                        <tbody>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <tr>
                                        <td class="col-codigo"><span class="dep-code"><%# Html.Texto(Eval("IdHospitalario")) %></span></td>
                                        <td class="col-desc"><%# Html.Texto(Eval("Apellidos") + " " + Eval("Nombres")) %></td>
                                        <td class="col-depto"><%# Eval("NumeroDocumento") == null ? "<span class=\"pac-vacio\">Sin documento</span>" : Html.Texto(Eval("TipoDocumento") + " " + Eval("NumeroDocumento")) %></td>
                                        <td class="col-extra"><span class="dep-estado dep-estado-<%# Html.Texto(Eval("Estado")) %>"><%# Html.Texto(Eval("EstadoTexto")) %></span></td>
                                        <td class="col-acciones col-acciones-3">
                                            <div class="dep-row-actions">
                                                <a class="dep-row-btn dep-row-btn-view" href="<%# ResolveUrl("~/GestionHospitalaria/Pacientes/Ficha") %>?id=<%# Eval("Codigo") %>">Ver</a>
                                                <asp:Button runat="server" Text="Editar" CssClass="dep-row-btn dep-row-btn-edit"
                                                            CommandName="Editar" CommandArgument='<%# Eval("Codigo") %>' />
                                                <asp:Button runat="server" Text="Eliminar" CssClass="dep-row-btn dep-row-btn-delete"
                                                            CommandName="Eliminar" CommandArgument='<%# Eval("Codigo") %>'
                                                            OnClientClick='<%# "return confirm(\"¿Eliminar al paciente " + Html.Js(Eval("IdHospitalario")) + "? Se borrarán también sus datos generales, académicos y familiares. Esta acción no se puede deshacer.\");" %>' />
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
                        <div id="sinResultados" class="dep-filter-empty oculto" role="status">
                            No se encontraron pacientes que coincidan con la búsqueda.
                        </div>
                        <p class="dep-table-note">Ver abre la ficha del paciente. Editar cambia sus datos básicos. Eliminar lo quita junto con sus datos generales, académicos y familiares.</p>
                    </asp:PlaceHolder>

                    <asp:PlaceHolder ID="phVacio" runat="server">
                        <div class="dep-empty">
                            <div class="dep-empty-icon" aria-hidden="true">+</div>
                            <h3>Aún no hay pacientes</h3>
                            <p>Comience registrando el primero en el formulario de arriba.</p>
                        </div>
                    </asp:PlaceHolder>
                </section>

                 <!-- CREAR -->
 <section class="dep-card dep-card-crear" aria-labelledby="tituloCrear">
     <div class="dep-card-heading">
         <span class="dep-step">02</span>
         <div>
             <h2 id="tituloCrear">Nuevo paciente</h2>
             <p>Complete los datos básicos. El código hospitalario se asigna automáticamente.</p>
         </div>
     </div>

     <asp:Panel ID="formNuevo" runat="server" CssClass="dep-form" DefaultButton="btnRegistrar">
         <fieldset class="pac-seccion">
             <legend>Identificación</legend>
             <div class="dep-form-grid">
                 <div class="dep-field">
                     <asp:Label runat="server" AssociatedControlID="tipoDocNuevo" Text="Tipo de documento" />
                     <asp:DropDownList ID="tipoDocNuevo" runat="server" />
                 </div>
                 <div class="dep-field">
                     <asp:Label runat="server" AssociatedControlID="numDocNuevo" Text="Número de documento" />
                     <asp:TextBox ID="numDocNuevo" runat="server" MaxLength="20" />
                     <small>Opcional. Cédula: 10 dígitos · Pasaporte: 5 a 20 letras o números.</small>
                 </div>
             </div>
         </fieldset>
         <fieldset class="pac-seccion">
             <legend>Datos personales</legend>
             <div class="dep-form-grid">
                 <div class="dep-field">
                     <asp:Label runat="server" AssociatedControlID="nombresNuevo" Text="Nombres" />
                     <asp:TextBox ID="nombresNuevo" runat="server" MaxLength="80" />
                 </div>
                 <div class="dep-field">
                     <asp:Label runat="server" AssociatedControlID="apellidosNuevo" Text="Apellidos" />
                     <asp:TextBox ID="apellidosNuevo" runat="server" MaxLength="80" />
                 </div>
                 <div class="dep-field">
                     <asp:Label runat="server" AssociatedControlID="fechaNacNuevo" Text="Fecha de nacimiento" />
                     <asp:TextBox ID="fechaNacNuevo" runat="server" TextMode="Date" />
                 </div>
             </div>
         </fieldset>
         <fieldset class="pac-seccion">
             <legend>Contacto (opcional)</legend>
             <div class="dep-form-grid">
                 <div class="dep-field">
                     <asp:Label runat="server" AssociatedControlID="telefonoNuevo" Text="Teléfono" />
                     <asp:TextBox ID="telefonoNuevo" runat="server" MaxLength="15" />
                 </div>
                 <div class="dep-field">
                     <asp:Label runat="server" AssociatedControlID="emailNuevo" Text="Correo electrónico" />
                     <asp:TextBox ID="emailNuevo" runat="server" MaxLength="80" />
                 </div>
                 <div class="dep-field dep-field-full">
                     <asp:Label runat="server" AssociatedControlID="direccionNuevo" Text="Dirección" />
                     <asp:TextBox ID="direccionNuevo" runat="server" MaxLength="150" />
                 </div>
             </div>
         </fieldset>

         <div class="pac-acciones">
             <asp:Button ID="btnRegistrar" runat="server" Text="Registrar paciente"
                         CssClass="dep-btn dep-btn-primary" OnClick="Registrar" />
             <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar formulario"
                         CssClass="dep-btn dep-btn-outline" OnClick="Limpiar" />
         </div>
     </asp:Panel>
 </section>
            </div>
        </div>
    </main>

    <!-- MODIFICAR -->
    <asp:Panel ID="modalHost" runat="server" CssClass="dep-modal-backdrop" DefaultButton="btnGuardar">
        <section class="dep-dialog dep-dialog-ancho" role="dialog" aria-modal="true" aria-labelledby="depDialogTitulo">
            <div class="dep-dialog-header">
                <span class="dep-eyebrow">EDITAR REGISTRO</span>
                <h2 id="depDialogTitulo">Modificar paciente</h2>
                <p>Revise la información y guarde los cambios.</p>
            </div>

            <%= MensajesHtml(Editando) %>

            <div id="formEditar" class="dep-form">
                <asp:HiddenField ID="codigoPacienteEdicion" runat="server" />
                <div class="dep-form-grid">
                    <div class="dep-field">
                        <asp:Label runat="server" AssociatedControlID="codigoEdicion" Text="Código (no editable)" />
                        <asp:TextBox ID="codigoEdicion" runat="server" ReadOnly="true" CssClass="dep-readonly" />
                    </div>
                    <div class="dep-field">
                        <asp:Label runat="server" AssociatedControlID="estadoEdicion" Text="Estado" />
                        <asp:DropDownList ID="estadoEdicion" runat="server" />
                    </div>
                    <div class="dep-field">
                        <asp:Label runat="server" AssociatedControlID="tipoDocEdicion" Text="Tipo de documento" />
                        <asp:DropDownList ID="tipoDocEdicion" runat="server" />
                    </div>
                    <div class="dep-field">
                        <asp:Label runat="server" AssociatedControlID="numDocEdicion" Text="Número de documento (opcional)" />
                        <asp:TextBox ID="numDocEdicion" runat="server" MaxLength="20" />
                    </div>
                    <div class="dep-field">
                        <asp:Label runat="server" AssociatedControlID="nombresEdicion" Text="Nombres" />
                        <asp:TextBox ID="nombresEdicion" runat="server" MaxLength="80" />
                    </div>
                    <div class="dep-field">
                        <asp:Label runat="server" AssociatedControlID="apellidosEdicion" Text="Apellidos" />
                        <asp:TextBox ID="apellidosEdicion" runat="server" MaxLength="80" />
                    </div>
                    <div class="dep-field">
                        <asp:Label runat="server" AssociatedControlID="fechaNacEdicion" Text="Fecha de nacimiento" />
                        <asp:TextBox ID="fechaNacEdicion" runat="server" TextMode="Date" />
                    </div>
                    <div class="dep-field">
                        <asp:Label runat="server" AssociatedControlID="telefonoEdicion" Text="Teléfono (opcional)" />
                        <asp:TextBox ID="telefonoEdicion" runat="server" MaxLength="15" />
                    </div>
                    <div class="dep-field dep-field-full">
                        <asp:Label runat="server" AssociatedControlID="emailEdicion" Text="Correo electrónico (opcional)" />
                        <asp:TextBox ID="emailEdicion" runat="server" MaxLength="80" />
                    </div>
                    <div class="dep-field dep-field-full">
                        <asp:Label runat="server" AssociatedControlID="direccionEdicion" Text="Dirección (opcional)" />
                        <asp:TextBox ID="direccionEdicion" runat="server" MaxLength="150" />
                    </div>
                </div>

                <div class="dep-dialog-actions">
                    <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="dep-btn dep-btn-outline" OnClick="CancelarEdicion" />
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar cambios" CssClass="dep-btn dep-btn-primary" OnClick="Actualizar" />
                </div>
            </div>
        </section>
    </asp:Panel>
</asp:Content>

<asp:Content ContentPlaceHolderID="Scripts" runat="server">
    <script src="<%= ResolveUrl("~/Scripts/buscador.js") %>?v=4"></script>
    <script>
        // Abre el reporte general de pacientes con los filtros elegidos (equivale al formulario GET del proyecto Java).
        var btnReporte = document.getElementById('btnReportePacientes');
        if (btnReporte) btnReporte.addEventListener('click', function () {
            var params = new URLSearchParams({ tipo: 'pacientes' });
            var estado = document.getElementById('repEstado').value;
            var genero = document.getElementById('repGenero').value;
            if (estado) { params.set('estado', estado); }
            if (genero) { params.set('genero', genero); }
            window.open('<%= ResolveUrl("~/Reportes/PDF") %>?' + params.toString(), '_blank', 'noopener');
        });
    </script>
</asp:Content>
