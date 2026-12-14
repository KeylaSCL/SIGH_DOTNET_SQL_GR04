<%@ Page Title="Gestión de cargos | SIGH" Language="C#" MasterPageFile="~/Views/Shared/Site.Master" AutoEventWireup="true" CodeBehind="Cargos.aspx.cs" Inherits="SIGH_GR04.Cargos" MaintainScrollPositionOnPostback="true" %>

<asp:Content ContentPlaceHolderID="Estilos" runat="server">
    <link rel="stylesheet" href="<%= ResolveUrl("~/Content/css/departamentos.css?v=4") %>" />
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
                    <span class="dep-eyebrow">MÓDULO DE DATOS</span>
                    <h1>Gestión de cargos</h1>
                    <p>Registre los cargos del hospital y asígnelos a un departamento. Puede buscar, editar o eliminar registros de forma sencilla.</p>
                </div>
                <div class="dep-counter" aria-label="Número de cargos registrados">
                    <span class="dep-counter-num"><%= Lista.Count %></span>
                    <span class="dep-counter-caption">Cargos<br />registrados</span>
                </div>
            </div>

            <div id="mensajesHost"><%= MensajesHtml(!Editando) %></div>

            <div class="dep-grid">
                <!-- CREAR -->
                <section class="dep-card dep-card-crear" aria-labelledby="tituloCrear">
                    <div class="dep-card-heading">
                        <span class="dep-step">01</span>
                        <div>
                            <h2 id="tituloCrear">Nuevo cargo</h2>
                            <p>Complete los datos para registrar un cargo nuevo.</p>
                        </div>
                    </div>

                    <asp:Panel ID="formNuevo" runat="server" CssClass="dep-form" DefaultButton="btnRegistrar">
                        <div class="dep-field">
                            <asp:Label runat="server" AssociatedControlID="codigoNuevo" Text="Código del cargo" />
                            <asp:TextBox ID="codigoNuevo" runat="server" MaxLength="3" />
                            <small>Exactamente 3 caracteres. Ejemplo: C01</small>
                        </div>
                        <div class="dep-field">
                            <asp:Label runat="server" AssociatedControlID="descripcionNuevo" Text="Nombre o descripción" />
                            <asp:TextBox ID="descripcionNuevo" runat="server" MaxLength="50" />
                            <small>Nombre reconocible, por ejemplo: Médico residente.</small>
                        </div>

                        <!-- LISTA DE DEPARTAMENTOS -->
                        <div class="dep-field">
                            <asp:Label runat="server" AssociatedControlID="departamentoNuevo" Text="Departamento" />
                            <asp:DropDownList ID="departamentoNuevo" runat="server" />
                            <small>Seleccione el departamento al que pertenece el cargo.</small>
                        </div>

                        <asp:PlaceHolder ID="phSinDepartamentos" runat="server">
                            <div class="dep-warning">
                                Aún no hay departamentos. Registre uno primero en el módulo de Departamentos.
                            </div>
                        </asp:PlaceHolder>

                        <div class="dep-form-actions">
                            <asp:Button ID="btnRegistrar" runat="server" Text="Registrar cargo"
                                        CssClass="dep-btn dep-btn-primary" OnClick="Registrar" />
                            <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar campos"
                                        CssClass="dep-btn dep-btn-outline" OnClick="Limpiar" />
                        </div>
                    </asp:Panel>
                    <div class="dep-hint">
                        <strong>Consejo</strong>
                        <span>El código identifica cada cargo y no podrá modificarse después. Compruébelo antes de guardar.</span>
                    </div>
                </section>

                <!-- CONSULTAR / MODIFICAR / ELIMINAR -->
                <section class="dep-card dep-card-lista" aria-labelledby="tituloListado">
                    <div class="dep-card-heading dep-list-heading">
                        <div class="dep-title-inline">
                            <span class="dep-step">02</span>
                            <div>
                                <h2 id="tituloListado">Cargos registrados</h2>
                                <p>Encuentre un cargo y seleccione la acción que necesita.</p>
                            </div>
                        </div>
                        <div class="dep-heading-actions">
                            <span class="dep-count-chip"><%= Lista.Count %> en total</span>
                            <!-- REPORTE: abre el PDF generado con RDLC en una pestaña nueva -->
                            <% if (TienePermiso(Permisos.REPORTE_CARGOS)) { %>
                            <a href="<%= ResolveUrl("~/Reportes/PDF") %>?tipo=cargos" target="_blank" rel="noopener"
                               class="dep-btn dep-btn-primary dep-btn-reporte"
                               title="Generar reporte PDF de cargos por departamento">Generar reporte PDF</a>
                            <% } %>
                        </div>
                    </div>

                    <asp:PlaceHolder ID="phListado" runat="server">
                        <div class="dep-toolbar">
                            <div class="dep-search-wrap">
                                <label for="buscadorDepartamentos">Buscar cargo</label>
                                <div class="dep-search-controls">
                                    <!-- Se mantienen los mismos id para reutilizar buscador.js -->
                                    <input id="buscadorDepartamentos" type="search"
                                           placeholder="Código, cargo o departamento" autocomplete="off" />
                                    <button type="button" id="btnLimpiarBusqueda" class="dep-btn-search-clear">Limpiar</button>
                                </div>
                            </div>
                            <span id="contadorDepartamentos" class="dep-results-count" aria-live="polite"></span>
                        </div>

                        <div class="dep-table-scroll">
                            <asp:Repeater ID="tablaCargos" runat="server" OnItemCommand="AccionFila">
                                <HeaderTemplate>
                                    <table id="tablaCargos" class="tabla dep-table">
                                        <thead><tr><th scope="col">Código</th><th scope="col">Cargo</th><th scope="col">Departamento</th><th scope="col">Acciones</th></tr></thead>
                                        <tbody>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <tr>
                                        <td class="col-codigo"><span class="dep-code"><%# Html.Texto(Eval("Codigo")) %></span></td>
                                        <td class="col-desc"><%# Html.Texto(Eval("Descripcion")) %></td>
                                        <td class="col-depto"><%# Html.Texto(Eval("DepartamentoCodigo") + " - " + Eval("DepartamentoDescripcion")) %></td>
                                        <td class="col-acciones">
                                            <div class="dep-row-actions">
                                                <asp:Button runat="server" Text="Editar" CssClass="dep-row-btn dep-row-btn-edit"
                                                            CommandName="Editar" CommandArgument='<%# Eval("Codigo") %>' />
                                                <asp:Button runat="server" Text="Eliminar" CssClass="dep-row-btn dep-row-btn-delete"
                                                            CommandName="Eliminar" CommandArgument='<%# Eval("Codigo") %>'
                                                            OnClientClick='<%# "return confirm(\"¿Eliminar el cargo " + Html.Js(Eval("Codigo")) + "? Esta acción no se puede deshacer.\");" %>' />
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
                            No se encontraron cargos que coincidan con la búsqueda.
                        </div>
                        <p class="dep-table-note">Editar permite cambiar el nombre y el departamento. Eliminar quita el cargo seleccionado de forma definitiva.</p>
                    </asp:PlaceHolder>

                    <asp:PlaceHolder ID="phVacio" runat="server">
                        <div class="dep-empty">
                            <div class="dep-empty-icon" aria-hidden="true">+</div>
                            <h3>Aún no hay cargos</h3>
                            <p>Comience registrando el primero en el formulario de la izquierda.</p>
                        </div>
                    </asp:PlaceHolder>
                </section>
            </div>
        </div>
    </main>

    <!-- MODIFICAR: ventana centrada -->
    <asp:Panel ID="modalHost" runat="server" CssClass="dep-modal-backdrop" DefaultButton="btnGuardar"
               style="position:fixed;inset:0;z-index:2000;display:flex;align-items:center;justify-content:center;padding:20px;background:rgba(30,35,46,.55);overflow-y:auto;">
        <section class="dep-dialog" role="dialog" aria-modal="true" aria-labelledby="depDialogTitulo"
                 style="width:100%;max-width:480px;max-height:calc(100vh - 40px);overflow-y:auto;background:white;border-top:5px solid #db7f56;border-radius:18px;padding:28px;box-shadow:0 26px 72px rgba(22,26,34,.25);">
            <div class="dep-dialog-header">
                <span class="dep-eyebrow">EDITAR REGISTRO</span>
                <h2 id="depDialogTitulo">Modificar cargo</h2>
                <p>Revise la información y guarde los cambios.</p>
            </div>

            <%= MensajesHtml(Editando) %>

            <div id="formEditar" class="dep-form">
                <div class="dep-field">
                    <asp:Label runat="server" AssociatedControlID="codigoEdicion" Text="Código (no editable)" />
                    <asp:TextBox ID="codigoEdicion" runat="server" ReadOnly="true" CssClass="dep-readonly" />
                </div>
                <div class="dep-field">
                    <asp:Label runat="server" AssociatedControlID="descripcionEdicion" Text="Nombre o descripción" />
                    <asp:TextBox ID="descripcionEdicion" runat="server" MaxLength="50" />
                    <small>Puede escribir hasta 50 caracteres.</small>
                </div>
                <div class="dep-field">
                    <asp:Label runat="server" AssociatedControlID="departamentoEdicion" Text="Departamento" />
                    <asp:DropDownList ID="departamentoEdicion" runat="server" />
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
</asp:Content>
