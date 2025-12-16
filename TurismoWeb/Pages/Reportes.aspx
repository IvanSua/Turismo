<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Reportes.aspx.vb" Inherits="Pages_Reportes" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Reportes - Centro Recreativo</title>
    <link href="../css/styles.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        @media print {
            .no-print { display: none !important; }
            .container { max-width: 100%; padding: 0; }
            .panel { box-shadow: none; page-break-inside: avoid; }
            .grid-view { font-size: 11px; }
            .grid-view th, .grid-view td { padding: 5px 8px; }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <!-- Header -->
        <div class="header">
            <h1>Centro Recreativo - Turismo</h1>
            <span class="subtitle">Listado Diario de Transacciones</span>
        </div>

        <!-- Menu de Navegacion -->
        <nav class="nav-menu no-print">
            <ul>
                <li><a href="../Default.aspx">Inicio</a></li>
                <li><a href="Transacciones.aspx">Nueva Transaccion</a></li>
                <li><a href="Reportes.aspx" class="active">Reportes</a></li>
                <li><a href="ABMTarifas.aspx">Tarifas</a></li>
                <li><a href="ABMMediosPago.aspx">Medios de Pago</a></li>
                <li><a href="ABMMotivos.aspx">Motivos</a></li>
            </ul>
        </nav>

        <div class="container">
            <!-- Filtros -->
            <div class="panel no-print">
                <div class="panel-header">
                    Filtros de Busqueda
                </div>
                <div class="panel-body">
                    <div class="form-row">
                        <div class="form-col">
                            <div class="form-group">
                                <label for="txtFechaDesde">Fecha Desde:</label>
                                <asp:TextBox ID="txtFechaDesde" runat="server" CssClass="form-control"
                                    TextMode="Date"></asp:TextBox>
                            </div>
                        </div>
                        <div class="form-col">
                            <div class="form-group">
                                <label for="txtFechaHasta">Fecha Hasta:</label>
                                <asp:TextBox ID="txtFechaHasta" runat="server" CssClass="form-control"
                                    TextMode="Date"></asp:TextBox>
                            </div>
                        </div>
                        <div class="form-col">
                            <div class="form-group">
                                <label>&nbsp;</label>
                                <asp:Button ID="btnBuscar" runat="server" Text="Buscar"
                                    CssClass="btn btn-primary" OnClick="btnBuscar_Click" />
                                <asp:Button ID="btnImprimir" runat="server" Text="Imprimir"
                                    CssClass="btn btn-secondary" OnClientClick="window.print(); return false;" />
                                <asp:Button ID="btnExportarPDF" runat="server" Text="Exportar PDF"
                                    CssClass="btn btn-warning" OnClick="btnExportarPDF_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <!-- Mensaje de estado -->
            <asp:Panel ID="pnlMensaje" runat="server" Visible="false" CssClass="no-print">
                <asp:Label ID="lblMensaje" runat="server"></asp:Label>
            </asp:Panel>

            <!-- Encabezado del Reporte (solo para impresion) -->
            <div class="panel" id="pnlReporteHeader" runat="server" visible="false">
                <div class="panel-body" style="text-align: center; border-bottom: 2px solid #333;">
                    <h2>Centro Recreativo - Listado de Transacciones</h2>
                    <p>
                        Periodo: <asp:Label ID="lblPeriodo" runat="server"></asp:Label>
                        <br />
                        Generado: <asp:Label ID="lblFechaGeneracion" runat="server"></asp:Label>
                    </p>
                </div>
            </div>

            <!-- Grilla de Transacciones -->
            <asp:Panel ID="pnlResultados" runat="server" Visible="false">
                <div class="panel">
                    <div class="panel-header">
                        Transacciones Encontradas: <asp:Label ID="lblTotalRegistros" runat="server"></asp:Label>
                    </div>
                    <div class="panel-body">
                        <asp:GridView ID="gvTransacciones" runat="server" AutoGenerateColumns="false"
                            CssClass="grid-view" EmptyDataText="No se encontraron transacciones">
                            <Columns>
                                <asp:BoundField DataField="NroTransaccion" HeaderText="Nro. Trans." />
                                <asp:BoundField DataField="NombreApellido" HeaderText="Nombre y Apellido" />
                                <asp:BoundField DataField="MotivoPago" HeaderText="Motivo" />
                                <asp:BoundField DataField="MedioPago" HeaderText="Medio de Pago" />
                                <asp:BoundField DataField="Importe" HeaderText="Importe" DataFormatString="{0:C2}"
                                    ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right" />
                                <asp:BoundField DataField="NroCupon" HeaderText="Nro. Cupon" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>

                <!-- Resumen por Medio de Pago -->
                <div class="panel">
                    <div class="panel-header secondary">
                        Resumen por Medio de Pago
                    </div>
                    <div class="panel-body">
                        <asp:GridView ID="gvResumen" runat="server" AutoGenerateColumns="false"
                            CssClass="grid-view" ShowFooter="true">
                            <Columns>
                                <asp:BoundField DataField="MedioPago" HeaderText="Medio de Pago" />
                                <asp:BoundField DataField="CantidadTransacciones" HeaderText="Cantidad"
                                    ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" />
                                <asp:BoundField DataField="Subtotal" HeaderText="Subtotal" DataFormatString="{0:C2}"
                                    ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right" />
                            </Columns>
                        </asp:GridView>

                        <div class="totales-section mt-2">
                            <div class="total-row total-general">
                                <span>TOTAL GENERAL:</span>
                                <span><asp:Label ID="lblTotalGeneral" runat="server"></asp:Label></span>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <!-- Mensaje cuando no hay datos -->
            <asp:Panel ID="pnlSinDatos" runat="server" Visible="false">
                <div class="panel">
                    <div class="panel-body">
                        <div class="alert alert-info">
                            No se encontraron transacciones para el periodo seleccionado.
                        </div>
                    </div>
                </div>
            </asp:Panel>
        </div>
    </form>

    <script src="../js/scripts.js" type="text/javascript"></script>
</body>
</html>
