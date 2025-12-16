<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ABMMotivos.aspx.vb" Inherits="Pages_ABMMotivos" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>ABM Motivos - Centro Recreativo</title>
    <link href="../css/styles.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        <!-- Header -->
        <div class="header">
            <h1>Centro Recreativo - Turismo</h1>
            <span class="subtitle">Administracion de Motivos de Pago</span>
        </div>

        <!-- Menu de Navegacion -->
        <nav class="nav-menu">
            <ul>
                <li><a href="../Default.aspx">Inicio</a></li>
                <li><a href="Transacciones.aspx">Nueva Transaccion</a></li>
                <li><a href="Reportes.aspx">Reportes</a></li>
                <li><a href="ABMTarifas.aspx">Tarifas</a></li>
                <li><a href="ABMMediosPago.aspx">Medios de Pago</a></li>
                <li><a href="ABMMotivos.aspx" class="active">Motivos</a></li>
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
                    <asp:Label ID="lblTituloFormulario" runat="server" Text="Nuevo Motivo"></asp:Label>
                </div>
                <div class="panel-body">
                    <asp:HiddenField ID="hfIdMotivo" runat="server" Value="0" />

                    <div class="form-row">
                        <div class="form-col-2">
                            <div class="form-group">
                                <label for="txtDescripcion" class="required">Descripcion:</label>
                                <asp:TextBox ID="txtDescripcion" runat="server" CssClass="form-control"
                                    MaxLength="100" placeholder="Ej: Entrada, Pileta, Alquiler de Salones..."></asp:TextBox>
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

            <!-- Listado de Motivos -->
            <div class="panel">
                <div class="panel-header">
                    Motivos Registrados
                </div>
                <div class="panel-body">
                    <asp:GridView ID="gvMotivos" runat="server" AutoGenerateColumns="false"
                        CssClass="grid-view" EmptyDataText="No hay motivos registrados"
                        DataKeyNames="IdMotivo" OnRowCommand="gvMotivos_RowCommand">
                        <Columns>
                            <asp:BoundField DataField="IdMotivo" HeaderText="ID" />
                            <asp:BoundField DataField="Descripcion" HeaderText="Descripcion" />
                            <asp:TemplateField HeaderText="Estado">
                                <ItemTemplate>
                                    <%# If(CBool(Eval("Activo")), "<span class='text-success'>Activo</span>", "<span class='text-danger'>Inactivo</span>") %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Acciones">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkEditar" runat="server" Text="Editar"
                                        CssClass="btn btn-primary btn-sm" CommandName="Editar"
                                        CommandArgument='<%# Eval("IdMotivo") %>' />
                                    <asp:LinkButton ID="lnkEliminar" runat="server" Text="Eliminar"
                                        CssClass="btn btn-danger btn-sm" CommandName="Eliminar"
                                        CommandArgument='<%# Eval("IdMotivo") %>'
                                        OnClientClick="return confirm('¿Eliminar este motivo?');" />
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
