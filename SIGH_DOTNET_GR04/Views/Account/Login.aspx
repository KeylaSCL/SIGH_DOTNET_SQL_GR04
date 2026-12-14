<%@ Page Title="Login - SIGH" Language="C#" MasterPageFile="~/Views/Shared/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="SIGH_GR04.Login" %>
<%@ Register TagPrefix="sigh" TagName="Mascota" Src="~/Views/Shared/Mascota.ascx" %>

<asp:Content ContentPlaceHolderID="Franja" runat="server">
    <span>Acceso seguro para el personal autorizado</span>
</asp:Content>

<asp:Content ContentPlaceHolderID="Principal" runat="server">
    <div class="contenido">
        <div class="tarjeta tarjeta-mascota">
            <div class="mascota-flotante"><sigh:Mascota runat="server" /></div>

            <h1>Sistema Integral de Gestión Hospitalaria</h1>
            <h2>Inicio de sesión</h2>

            <asp:Panel ID="formLogin" runat="server" DefaultButton="btnIniciar">
                <%= MensajesHtml(true, "mensajes") %>

                <div class="campo">
                    <asp:Label runat="server" AssociatedControlID="codigo" Text="Usuario" />
                    <asp:TextBox ID="codigo" runat="server" MaxLength="20" autocomplete="username" />
                </div>

                <div class="campo">
                    <asp:Label runat="server" AssociatedControlID="clave" Text="Contraseña" />
                    <asp:TextBox ID="clave" runat="server" TextMode="Password" autocomplete="current-password" />
                </div>

                <asp:Button ID="btnIniciar" runat="server" Text="Iniciar sesión" CssClass="boton" OnClick="IniciarSesion" />
            </asp:Panel>
        </div>
    </div>
</asp:Content>
