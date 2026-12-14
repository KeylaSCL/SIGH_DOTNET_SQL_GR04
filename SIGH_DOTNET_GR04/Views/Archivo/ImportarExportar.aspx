<%@ Page Title="Importar / Exportar Datos | SIGH" Language="C#" MasterPageFile="~/Views/Shared/Site.Master" AutoEventWireup="true" CodeBehind="ImportarExportar.aspx.cs" Inherits="SIGH_GR04.ImportarExportar" %>
<%-- Opción del menú: IMP (Archivo / Importar / Exportar Datos). Página reservada: se completará en próximas entregas. --%>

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
                    <span class="dep-eyebrow">ARCHIVO</span>
                    <h1>Importar / Exportar Datos</h1>
                    <p>Carga masiva de información desde archivos y exportación de datos del sistema.</p>
                </div>
            </div>

            <%-- CONTENIDO DEL MÓDULO: reemplazar esta tarjeta cuando se desarrolle la página. --%>
            <section class="dep-card pagina-vacia" aria-label="Módulo en construcción">
                <div class="pagina-vacia-icono" aria-hidden="true">…</div>
                <h2>Módulo en construcción</h2>
                <p>Esta página ya forma parte del menú dinámico y respeta los permisos del perfil.
                    Su contenido se completará en las próximas entregas.</p>
                <span class="pac-codigo-chip">IMP</span>
            </section>
        </div>
    </main>
</asp:Content>
