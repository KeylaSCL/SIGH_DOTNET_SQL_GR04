<%@ Page Title="Inicio - SIGH" Language="C#" MasterPageFile="~/Views/Shared/Site.Master" AutoEventWireup="true" CodeBehind="Inicio.aspx.cs" Inherits="SIGH_GR04.Inicio" %>
<%@ Register TagPrefix="sigh" TagName="Mascota" Src="~/Views/Shared/Mascota.ascx" %>

<asp:Content ContentPlaceHolderID="Franja" runat="server">

</asp:Content>

<asp:Content ContentPlaceHolderID="Principal" runat="server">
    <div class="contenido">
        <div class="tarjeta tarjeta-ancha tarjeta-mascota">
            <div class="mascota-flotante"><sigh:Mascota runat="server" /></div>

            <h1>Bienvenido al Sistema Hospitalario SIGH</h1>

            <div class="usuario-activo">
                <span class="etiqueta">Usuario autenticado: </span>
                <span class="valor"><%= Html.Texto(UsuarioActual) %></span>
            </div>

            <div class="usuario-activo">
                <span class="etiqueta">Perfil: </span>
                <span class="valor"><%= Html.Texto(PerfilActual) %></span>
            </div>

            <p class="inicio-ayuda">Use el menú de la izquierda para abrir los módulos de su perfil.</p>

            <%= MensajesHtml(true, "mensajes") %>
            <% if (Permisos.Opciones(Context).Count == 0) { %>
            <ul class="mensajes"><li class="msg-info">Su usuario aún no tiene un perfil con opciones asignadas. Solicite acceso al administrador.</li></ul>
            <% } %>
        </div>
    </div>
</asp:Content>
