<%@ Page Title="Historia clínica | SIGH" Language="C#" MasterPageFile="~/Views/Shared/Site.Master" AutoEventWireup="true" CodeBehind="HistoriaClinica.aspx.cs" Inherits="SIGH_GR04.HistoriaClinica" %>
<%-- Opción del menú: HCL (Gestión hospitalaria / Historia clínica). Página reservada: se completará en próximas entregas. --%>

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
                    <span class="dep-eyebrow">GESTIÓN HOSPITALARIA</span>
                    <h1>Historia clínica</h1>
                    <p>Registro de la historia clínica de cada paciente.</p>
                </div>
            </div>

            <%-- CONTENIDO DEL MÓDULO: reemplazar esta tarjeta cuando se desarrolle la página. --%>
            <section class="dep-card pagina-vacia" aria-label="Módulo en construcción">
                <div class="pagina-vacia-icono" aria-hidden="true">…</div>
                <h2>Módulo en construcción</h2>
                <p>Esta página ya forma parte del menú dinámico y respeta los permisos del perfil.
                    Su contenido se completará en las próximas entregas.</p>
                <span class="pac-codigo-chip">HCL</span>
            </section>
        </div>
    </main>
</asp:Content>
