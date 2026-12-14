<%@ Control Language="C#" %>
<%@ Import Namespace="System.Linq" %>
<%@ Import Namespace="SIGH_GR04.Controllers" %>
<%--
    MENÚ DINÁMICO SUPERIOR (equivale a WEB-INF/includes/menu.xhtml del proyecto Java).
    Grupo -> Categoría -> Módulo. Cada grupo y módulo se dibuja solo si el perfil del usuario lo tiene.
--%>
<%
    string actual = Page.RouteData.Values["opcion"] as string;
    Func<string, bool> tieneOpcion = cod => MenuController.TieneOpcion(Context, cod);
%>
<a class="menu-item<%= actual == null ? " menu-activo" : "" %>" href="<%= ResolveUrl("~/Inicio") %>">Inicio</a>

<% foreach (var grupo in MenuController.Menu) {
       if (!MenuController.TieneGrupo(Context, grupo)) { continue; }
       bool grupoActivo = actual != null && grupo.Items.Any(i => i.Codigo == actual); %>
<div class="menu-grupo<%= grupoActivo ? " menu-activo" : "" %>">
    <button type="button" class="menu-item menu-titulo" aria-haspopup="true" aria-expanded="false">
        <span><%= SIGH_GR04.Util.Html.Texto(grupo.Nombre) %></span>
        <span class="menu-flecha" aria-hidden="true">▾</span>
    </button>
    <div class="menu-lista" role="menu">
        <% foreach (var categoria in grupo.Categorias) {
               var items = categoria.Items.Where(i => tieneOpcion(i.Codigo)).ToList();
               if (items.Count == 0) { continue; } %>
        <div class="menu-seccion">
            <% if (categoria.Nombre != null) { %>
            <span class="menu-seccion-titulo"><%= SIGH_GR04.Util.Html.Texto(categoria.Nombre) %></span>
            <% } %>
            <% foreach (var item in items) { %>
            <a class="menu-opcion<%= item.Codigo == actual ? " menu-opcion-activa" : "" %>"
               href="<%= ResolveUrl(item.Ruta) %>"<%= item.EsReporte ? " target=\"_blank\" rel=\"noopener\"" : "" %>
               role="menuitem"
               title="<%= SIGH_GR04.Util.Html.Texto(item.Titulo) %> (<%= item.Codigo %>)">
                <span class="menu-opcion-nombre"><%= SIGH_GR04.Util.Html.Texto(item.Titulo) %></span>
                <span class="menu-opcion-codigo"><%= item.EsReporte ? "PDF" : item.Codigo %></span>
            </a>
            <% } %>
        </div>
        <% } %>
    </div>
</div>
<% } %>
