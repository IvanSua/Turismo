<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ABMTarifas.aspx.vb" Inherits="Pages_ABMTarifas" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>ABM Tarifas - Centro Recreativo</title>
    <link href="../css/styles.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        <!-- Header -->
        <div class="header">
            <h1>Centro Recreativo - Turismo</h1>
            <span class="subtitle">Administracion de Tarifas</span>
        </div>

        <!-- Menu de Navegacion -->
        <nav class="nav-menu">
            <ul>
                <li><a href="../Default.aspx">Inicio</a></li>
                <li><a href="Transacciones.aspx">Nueva Transaccion</a></li>
                <li><a href="Reportes.aspx">Reportes</a></li>
                <li><a href="ABMTarifas.aspx" class="active">Tarifas</a></li>
                <li><a href="ABMMediosPago.aspx">Medios de Pago</a></li>
                <li><a href="ABMMotivos.aspx">Motivos</a></li>
            </ul>
        </nav>

        <div class="container">
            <!-- Mensaje de estado -->
            <asp:Panel ID="pnlMensaje" runat="server" Visible="false">
                <asp:Label ID="lblMensaje" runat="server"></asp:Label>
            </asp:Panel>

            <!-- Formulario de Alta/Edicion -->
            <div class="panel">
                <div class="panel-header">
                    <asp:Label ID="lblTituloFormulario" runat="server" Text="Nueva Tarifa"></asp:Label>
                </div>
                <div class="panel-body">
                    <asp:HiddenField ID="hfIdTarifa" runat="server" Value="0" />

                    <div class="form-row">
                        <div class="form-col">
                            <div class="form-group">
                                <label for="ddlMotivo" class="required">Motivo:</label>
                                <asp:DropDownList ID="ddlMotivo" runat="server" CssClass="form-control">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="form-col">
                            <div class="form-group">
                                <label for="txtMonto" class="required">Monto:</label>
                                <asp:TextBox ID="txtMonto" runat="server" CssClass="form-control"
                                    TextMode="Number" step="0.01" min="0"></asp:TextBox>
                            </div>
                        </div>
                    </div>

                    <div class="form-row">
                        <div class="form-col">
                            <div class="form-group">
                                <label for="txtDesde" class="required">Vigencia Desde:</label>
                                <asp:TextBox ID="txtDesde" runat="server" CssClass="form-control"
                                    TextMode="Date"></asp:TextBox>
                            </div>
                        </div>
                        <div class="form-col">
                            <div class="form-group">
                                <label for="txtHasta" class="required">Vigencia Hasta:</label>
                                <asp:TextBox ID="txtHasta" runat="server" CssClass="form-control"
                                    TextMode="Date"></asp:TextBox>
                            </div>
                        </div>
                    </div>

                    <asp:Panel ID="pnlActivo" runat="server" Visible="false">
                        <div class="form-group">
                            <asp:CheckBox ID="chkActivo" runat="server" Text=" Activo" Checked="true" />
                        </div>
                    </asp:Panel>

                    <div class="form-group mt-2">
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="btn btn-success"
                            OnClick="btnGuardar_Click" />
                        <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="btn btn-secondary"
                            OnClick="btnCancelar_Click" CausesValidation="false" />
                    </div>
                </div>
            </div>

            <!-- Listado de Tarifas -->
            <div class="panel">
                <div class="panel-header">
                    Tarifas Registradas
                </div>
                <div class="panel-body">
                    <asp:GridView ID="gvTarifas" runat="server" AutoGenerateColumns="false"
                        CssClass="grid-view" EmptyDataText="No hay tarifas registradas"
                        DataKeyNames="IdTarifa" OnRowCommand="gvTarifas_RowCommand">
                        <Columns>
                            <asp:BoundField DataField="IdTarifa" HeaderText="ID" />
                            <asp:BoundField DataField="MotivoDescripcion" HeaderText="Motivo" />
                            <asp:BoundField DataField="Monto" HeaderText="Monto" DataFormatString="{0:C2}" />
                            <asp:BoundField DataField="Desde" HeaderText="Desde" DataFormatString="{0:dd/MM/yyyy}" />
                            <asp:BoundField DataField="Hasta" HeaderText="Hasta" DataFormatString="{0:dd/MM/yyyy}" />
                            <asp:TemplateField HeaderText="Estado">
                                <ItemTemplate>
                                    <%# If(CBool(Eval("Activo")), "<span class='text-success'>Activo</span>", "<span class='text-danger'>Inactivo</span>") %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Acciones">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkEditar" runat="server" Text="Editar"
                                        CssClass="btn btn-primary btn-sm" CommandName="Editar"
                                        CommandArgument='<%# Eval("IdTarifa") %>' />
                                    <asp:LinkButton ID="lnkEliminar" runat="server" Text="Eliminar"
                                        CssClass="btn btn-danger btn-sm" CommandName="Eliminar"
                                        CommandArgument='<%# Eval("IdTarifa") %>'
                                        OnClientClick="return confirm('¿Eliminar esta tarifa?');" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </form>

    <script src="../js/scripts.js" type="text/javascript"></script>
</body>
</html>
