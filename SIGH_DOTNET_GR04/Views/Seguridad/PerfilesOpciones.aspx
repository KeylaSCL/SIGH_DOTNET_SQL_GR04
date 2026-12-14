<%@ Page Title="Perfiles | SIGH" Language="C#" MasterPageFile="~/Views/Shared/Site.Master" AutoEventWireup="true" CodeBehind="PerfilesOpciones.aspx.cs" Inherits="SIGH_GR04.PerfilesOpciones" MaintainScrollPositionOnPostback="true" %>
<%-- Seguridad -> Adm. tablas básicas -> Perfiles Opciones (opción POP del menú dinámico) --%>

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
                    <span class="dep-eyebrow">MÓDULO DE SEGURIDAD</span>
                    <h1>Perfiles del sistema</h1>
                    <p>Cree los perfiles de la clínica. Después, en Seguridad → Procesos, asígnele usuarios (Asignar Usuarios Perfil) y las opciones del menú que podrá ver (Asignar Opción Perfil).</p>
                </div>
                <div class="dep-counter" aria-label="Número de perfiles registrados">
                    <span class="dep-counter-num"><%= Lista.Count %></span>
                    <span class="dep-counter-caption">Perfiles<br />registrados</span>
                </div>
            </div>

            <div id="mensajesHost"><%= MensajesHtml(!Editando) %></div>

            <div class="dep-grid">
                <!-- CREAR -->
                <section class="dep-card dep-card-crear" aria-labelledby="tituloCrear">
                    <div class="dep-card-heading">
                        <span class="dep-step">01</span>
                        <div>
                            <h2 id="tituloCrear">Nuevo perfil</h2>
                            <p>Complete los datos para crear un perfil.</p>
                        </div>
                    </div>

                    <asp:Panel ID="formNuevo" runat="server" CssClass="dep-form" DefaultButton="btnRegistrar">
                        <div class="dep-field">
                            <asp:Label runat="server" AssociatedControlID="codigoNuevo" Text="Código del perfil" />
                            <asp:TextBox ID="codigoNuevo" runat="server" MaxLength="8" />
                            <small>De 2 a 8 letras o números. Ejemplo: ENF</small>
                        </div>
                        <div class="dep-field">
                            <asp:Label runat="server" AssociatedControlID="descripcionNuevo" Text="Nombre del perfil" />
                            <asp:TextBox ID="descripcionNuevo" runat="server" MaxLength="100" />
                            <small>Por ejemplo: Enfermería.</small>
                        </div>
                        <div class="dep-field">
                            <asp:Label runat="server" AssociatedControlID="observacionNuevo" Text="Observación (opcional)" />
                            <asp:TextBox ID="observacionNuevo" runat="server" MaxLength="250" />
                            <small>Para qué sirve el perfil.</small>
                        </div>
                        <div class="dep-form-actions">
                            <asp:Button ID="btnRegistrar" runat="server" Text="Crear perfil"
                                        CssClass="dep-btn dep-btn-primary" OnClick="Registrar" />
                            <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar campos"
                                        CssClass="dep-btn dep-btn-outline" OnClick="Limpiar" />
                        </div>
                    </asp:Panel>
                    <div class="dep-hint">
                        <strong>Consejo</strong>
                        <span>Un perfil nuevo empieza solo con las opciones comunes (Conectar / Desconectar, Salir, Cambiar contraseña y Ayuda). El código no se puede cambiar después.</span>
                    </div>
                </section>

                <!-- CONSULTAR / MODIFICAR -->
                <section class="dep-card dep-card-lista" aria-labelledby="tituloListado">
                    <div class="dep-card-heading dep-list-heading">
                        <div class="dep-title-inline">
                            <span class="dep-step">02</span>
                            <div>
                                <h2 id="tituloListado">Perfiles registrados</h2>
                                <p>Edite un perfil o vaya a asignarle usuarios y opciones.</p>
                            </div>
                        </div>
                        <div class="dep-heading-actions">
                            <span class="dep-count-chip"><%= Lista.Count %> en total</span>
                        </div>
                    </div>

                    <asp:PlaceHolder ID="phListado" runat="server">
                        <div class="dep-toolbar">
                            <div class="dep-search-wrap">
                                <label for="buscadorDepartamentos">Buscar perfil</label>
                                <div class="dep-search-controls">
                                    <input id="buscadorDepartamentos" type="search"
                                           placeholder="Código o nombre del perfil" autocomplete="off" />
                                    <button type="button" id="btnLimpiarBusqueda" class="dep-btn-search-clear">Limpiar</button>
                                </div>
                            </div>
                            <span id="contadorDepartamentos" class="dep-results-count" aria-live="polite"></span>
                        </div>

                        <div class="dep-table-scroll">
                            <asp:Repeater ID="tablaPerfiles" runat="server" OnItemCommand="AccionFila">
                                <HeaderTemplate>
                                    <table id="tablaPerfiles" class="tabla dep-table">
                                        <thead>
                                            <tr>
                                                <th scope="col">Código</th>
                                                <th scope="col">Perfil</th>
                                                <th scope="col">Usuarios</th>
                                                <th scope="col">Opciones</th>
                                                <th scope="col">Acciones</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <tr>
                                        <td class="col-codigo"><span class="dep-code"><%# Html.Texto(Eval("Codigo")) %></span></td>
                                        <td class="col-desc">
                                            <strong><%# Html.Texto(Eval("Descripcion")) %></strong><br />
                                            <small><%# Html.Texto(Eval("Observacion")) %></small>
                                        </td>
                                        <td class="col-codigo"><%# Eval("TotalUsuarios") %></td>
                                        <td class="col-codigo"><%# Eval("TotalOpciones") %></td>
                                        <td class="col-acciones">
                                            <div class="dep-row-actions">
                                                <asp:Button runat="server" Text="Editar" CssClass="dep-row-btn dep-row-btn-edit"
                                                            CommandName="Editar" CommandArgument='<%# Eval("Codigo") %>' />
                                                <% if (TienePermiso(Permisos.PERFILES)) { %>
                                                <a class="dep-row-btn dep-row-btn-edit"
                                                   href='<%# ResolveUrl("~/Seguridad/AsignarUsuariosPerfil") + "?perfil=" + Server.UrlEncode(Convert.ToString(Eval("Codigo"))) %>'
                                                   title="Asignar Usuarios Perfil">Usuarios</a>
                                                <% } %>
                                                <% if (TienePermiso(Permisos.OPCIONES_PERFIL)) { %>
                                                <a class="dep-row-btn dep-row-btn-edit"
                                                   href='<%# ResolveUrl("~/Seguridad/AsignarOpcionPerfil") + "?perfil=" + Server.UrlEncode(Convert.ToString(Eval("Codigo"))) %>'
                                                   title="Asignar Opción Perfil">Opciones</a>
                                                <% } %>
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
                            No se encontraron perfiles que coincidan con la búsqueda.
                        </div>
                        <p class="dep-table-note">Usuarios y Opciones abren Asignar Usuarios Perfil y Asignar Opción Perfil con el perfil ya elegido.</p>
                    </asp:PlaceHolder>

                    <asp:PlaceHolder ID="phVacio" runat="server">
                        <div class="dep-empty">
                            <div class="dep-empty-icon" aria-hidden="true">+</div>
                            <h3>Aún no hay perfiles</h3>
                            <p>Comience registrando el primero en el formulario de la izquierda.</p>
                        </div>
                    </asp:PlaceHolder>
                </section>
            </div>
        </div>
    </main>

    <!-- MODIFICAR -->
    <asp:Panel ID="modalHost" runat="server" CssClass="dep-modal-backdrop" DefaultButton="btnGuardar"
               style="position:fixed;inset:0;z-index:2000;display:flex;align-items:center;justify-content:center;padding:20px;background:rgba(30,35,46,.55);overflow-y:auto;">
        <section class="dep-dialog" role="dialog" aria-modal="true" aria-labelledby="depDialogTitulo"
                 style="width:100%;max-width:480px;max-height:calc(100vh - 40px);overflow-y:auto;background:white;border-top:5px solid #db7f56;border-radius:18px;padding:28px;box-shadow:0 26px 72px rgba(22,26,34,.25);">
            <div class="dep-dialog-header">
                <span class="dep-eyebrow">EDITAR REGISTRO</span>
                <h2 id="depDialogTitulo">Modificar perfil</h2>
                <p>Revise el nombre y la observación del perfil.</p>
            </div>

            <%= MensajesHtml(Editando) %>

            <div id="formEditar" class="dep-form">
                <div class="dep-field">
                    <asp:Label runat="server" AssociatedControlID="codigoEdicion" Text="Código (no editable)" />
                    <asp:TextBox ID="codigoEdicion" runat="server" ReadOnly="true" CssClass="dep-readonly" />
                </div>
                <div class="dep-field">
                    <asp:Label runat="server" AssociatedControlID="descripcionEdicion" Text="Nombre del perfil" />
                    <asp:TextBox ID="descripcionEdicion" runat="server" MaxLength="100" />
                </div>
                <div class="dep-field">
                    <asp:Label runat="server" AssociatedControlID="observacionEdicion" Text="Observación (opcional)" />
                    <asp:TextBox ID="observacionEdicion" runat="server" MaxLength="250" />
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
    <script src="<%= ResolveUrl("~/Scripts/buscador.js") %>?v=5"></script>
</asp:Content>
