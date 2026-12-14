<%@ Page Title="Asignar perfiles | SIGH" Language="C#" MasterPageFile="~/Views/Shared/Site.Master" AutoEventWireup="true" CodeBehind="Perfiles.aspx.cs" Inherits="SIGH_GR04.Perfiles" MaintainScrollPositionOnPostback="true" %>

<asp:Content ContentPlaceHolderID="Estilos" runat="server">
    <link rel="stylesheet" href="<%= ResolveUrl("~/Content/css/departamentos.css?v=4") %>" />
    <link rel="stylesheet" href="<%= ResolveUrl("~/Content/css/pacientes.css?v=4") %>" />
    <link rel="stylesheet" href="<%= ResolveUrl("~/Content/css/perfiles.css?v=2") %>" />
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
                    <h1>Asignación de perfiles</h1>
                    <p>Seleccione un perfil para asignarle usuarios y definir qué opciones del menú podrán ver. Cada usuario tiene un solo perfil activo.</p>
                </div>
                <div class="dep-counter" aria-label="Número de perfiles">
                    <span class="dep-counter-num"><%= Lista.Count %></span>
                    <span class="dep-counter-caption">Perfiles<br />configurados</span>
                </div>
            </div>

            <div id="mensajesHost"><%= MensajesHtml() %></div>

            <!-- 01. PERFIL A CONFIGURAR -->
            <section class="dep-card dep-card-crear per-selector" aria-labelledby="tituloPerfil">
                <div class="dep-card-heading">
                    <span class="dep-step">01</span>
                    <div>
                        <h2 id="tituloPerfil">Perfil a configurar</h2>
                        <p>Elija el perfil; debajo aparecerán sus usuarios y sus opciones del menú.</p>
                    </div>
                </div>
                <div class="dep-form per-selector-fila">
                    <div class="dep-field">
                        <asp:Label runat="server" AssociatedControlID="cboPerfil" Text="Perfil" />
                        <asp:DropDownList ID="cboPerfil" runat="server" AutoPostBack="true" OnSelectedIndexChanged="CambiarPerfil" />
                    </div>
                    <% if (PerfilSeleccionado != null) { %>
                    <div class="per-resumen">
                        <span class="pac-codigo-chip"><%= Html.Texto(PerfilSeleccionado.Codigo) %></span>
                        <span class="dep-count-chip"><%= Asignados.Count %> <%= Asignados.Count == 1 ? "usuario" : "usuarios" %></span>
                        <span class="dep-count-chip"><%= OpcionesActivas %> <%= OpcionesActivas == 1 ? "opción" : "opciones" %></span>
                        <% if (!string.IsNullOrWhiteSpace(PerfilSeleccionado.Observacion)) { %>
                        <small><%= Html.Texto(PerfilSeleccionado.Observacion) %></small>
                        <% } %>
                    </div>
                    <% } %>
                </div>
            </section>

            <asp:PlaceHolder ID="phGestion" runat="server">
                <!-- PESTAÑAS -->
                <nav class="pac-tabs" role="tablist" aria-label="Secciones del perfil">
                    <%-- Cada pestaña es una opción del menú con su propia ruta: PER (usuarios) y AOP (opciones) --%>
                    <asp:HyperLink ID="tabUsuarios" runat="server" />
                    <asp:HyperLink ID="tabOpciones" runat="server" />
                </nav>

                <!-- ========== TAB 1: ASIGNAR USUARIOS ========== -->
                <asp:PlaceHolder ID="phUsuarios" runat="server">
                    <section class="dep-card dep-card-lista">
                        <div class="dep-card-heading dep-list-heading">
                            <div class="dep-title-inline">
                                <span class="dep-step">02</span>
                                <div>
                                    <h2>Asignar usuarios</h2>
                                    <p>Marque usuarios y use las flechas para asignarlos o retirarlos del perfil.</p>
                                </div>
                            </div>
                        </div>

                        <div class="per-transfer">
                            <!-- DISPONIBLES -->
                            <div class="per-panel">
                                <div class="per-panel-cabecera">
                                    <h3>Disponibles</h3>
                                    <label class="per-check-todos"><input type="checkbox" data-grupo="disp" /> Seleccionar todo</label>
                                </div>
                                <div class="per-lista">
                                    <asp:Repeater ID="rptDisponibles" runat="server">
                                        <HeaderTemplate><table class="tabla dep-table per-tabla"><tbody></HeaderTemplate>
                                        <ItemTemplate>
                                            <tr>
                                                <td class="per-col-check"><input type="checkbox" name="disp" value="<%# Html.Texto(Eval("Usuario")) %>" id="disp_<%# Container.ItemIndex %>" /></td>
                                                <td><label for="disp_<%# Container.ItemIndex %>" class="dep-code"><%# Html.Texto(Eval("Usuario")) %></label></td>
                                                <td class="per-col-perfil"><span class="per-chip"><%# Html.Texto(Eval("PerfilActual") ?? "SIN PERFIL") %></span></td>
                                            </tr>
                                        </ItemTemplate>
                                        <FooterTemplate></tbody></table></FooterTemplate>
                                    </asp:Repeater>
                                    <% if (Disponibles.Count == 0) { %>
                                    <p class="per-vacia">No hay usuarios disponibles.</p>
                                    <% } %>
                                </div>
                            </div>

                            <!-- BOTONES -->
                            <div class="per-acciones">
                                <asp:Button ID="btnAsignar" runat="server" Text="Asignar »" CssClass="dep-btn dep-btn-primary per-btn"
                                            ToolTip="Asignar los usuarios marcados a este perfil" OnClick="AsignarSeleccionados" />
                                <asp:Button ID="btnRetirar" runat="server" Text="« Retirar" CssClass="dep-btn dep-btn-outline per-btn"
                                            ToolTip="Retirar los usuarios marcados (pasan a Invitado / Por asignar)" OnClick="RetirarSeleccionados" />
                            </div>

                            <!-- ASIGNADOS -->
                            <div class="per-panel per-panel-asignados">
                                <div class="per-panel-cabecera">
                                    <h3>Asignados al perfil</h3>
                                    <label class="per-check-todos"><input type="checkbox" data-grupo="asig" /> Seleccionar todo</label>
                                </div>
                                <div class="per-lista">
                                    <asp:Repeater ID="rptAsignados" runat="server">
                                        <HeaderTemplate><table class="tabla dep-table per-tabla"><tbody></HeaderTemplate>
                                        <ItemTemplate>
                                            <tr>
                                                <td class="per-col-check"><input type="checkbox" name="asig" value="<%# Html.Texto(Eval("Usuario")) %>" id="asig_<%# Container.ItemIndex %>" /></td>
                                                <td><label for="asig_<%# Container.ItemIndex %>" class="dep-code"><%# Html.Texto(Eval("Usuario")) %></label></td>
                                                <td class="per-col-perfil"><span class="dep-estado dep-estado-<%# (bool)Eval("Activo") ? "A" : "I" %>"><%# (bool)Eval("Activo") ? "Activo" : "Inactivo" %></span></td>
                                            </tr>
                                        </ItemTemplate>
                                        <FooterTemplate></tbody></table></FooterTemplate>
                                    </asp:Repeater>
                                    <% if (Asignados.Count == 0) { %>
                                    <p class="per-vacia">Aún no hay usuarios con este perfil.</p>
                                    <% } %>
                                </div>
                            </div>
                        </div>
                        <p class="dep-table-note">Al asignar, el usuario deja su perfil anterior. Al retirar, pasa a "Invitado / Por asignar" y no verá ningún módulo. Los cambios quedan con fecha en el historial.</p>
                    </section>
                </asp:PlaceHolder>

                <!-- ========== TAB 2: OPCIONES DEL MENÚ ========== -->
                <asp:PlaceHolder ID="phOpciones" runat="server">
                    <section class="dep-card dep-card-lista">
                        <div class="dep-card-heading dep-list-heading">
                            <div class="dep-title-inline">
                                <span class="dep-step">02</span>
                                <div>
                                    <h2>Opciones del menú</h2>
                                    <p>Marque las opciones que este perfil podrá ver en el sistema.</p>
                                </div>
                            </div>
                            <asp:Button ID="btnGuardarPermisos" runat="server" Text="Guardar permisos"
                                        CssClass="dep-btn dep-btn-primary" OnClick="GuardarPermisos" />
                        </div>

                        <div class="per-arbol">
                            <asp:Repeater ID="rptSistemas" runat="server">
                                <ItemTemplate>
                                    <fieldset class="pac-seccion per-sistema">
                                        <legend><%# Html.Texto(Eval("Nombre")) %></legend>
                                        <asp:Repeater ID="rptOpciones" runat="server" DataSource='<%# Eval("Opciones") %>'>
                                            <ItemTemplate>
                                                <label class="per-opcion<%# Bloqueada(Eval("Codigo")) ? " per-opcion-fija" : "" %>">
                                                    <input type="checkbox" name="opcion" value="<%# Html.Texto(Eval("Codigo")) %>"
                                                           <%# (bool)Eval("Activo") || Bloqueada(Eval("Codigo")) ? "checked=\"checked\"" : "" %>
                                                           <%# Bloqueada(Eval("Codigo")) ? "disabled=\"disabled\"" : "" %> />
                                                    <span class="per-opcion-nombre"><%# Html.Texto(Eval("Nombre")) %></span>
                                                    <span class="per-opcion-codigo"><%# Html.Texto(Eval("Codigo")) %></span>
                                                </label>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </fieldset>
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>
                        <% if (PerfilSeleccionado != null && PerfilSeleccionado.Codigo == "ADM") { %>
                        <p class="dep-table-note">El perfil Administrador conserva siempre "Asignar Usuarios Perfil" y "Asignar Opción Perfil" para que el sistema no quede sin quien administre la seguridad.</p>
                        <% } %>
                    </section>
                </asp:PlaceHolder>
            </asp:PlaceHolder>
        </div>
    </main>
</asp:Content>

<asp:Content ContentPlaceHolderID="Scripts" runat="server">
    <script>
        // "Seleccionar todo" de cada lista (Disponibles / Asignados)
        document.addEventListener('change', function (e) {
            var grupo = e.target.getAttribute && e.target.getAttribute('data-grupo');
            if (!grupo) { return; }
            document.querySelectorAll('input[name="' + grupo + '"]').forEach(function (c) { c.checked = e.target.checked; });
        });
    </script>
</asp:Content>
