<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ABMMediosPago.aspx.vb" Inherits="Pages_ABMMediosPago" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>ABM Medios de Pago - Centro Recreativo</title>
    <link href="../css/styles.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        <!-- Header -->
        <div class="header">
            <h1>Centro Recreativo - Turismo</h1>
            <span class="subtitle">Administracion de Medios de Pago</span>
        </div>

        <!-- Menu de Navegacion -->
        <nav class="nav-menu">
            <ul>
                <li><a href="../Default.aspx">Inicio</a></li>
                <li><a href="Transacciones.aspx">Nueva Transaccion</a></li>
                <li><a href="Reportes.aspx">Reportes</a></li>
                <li><a href="ABMTarifas.aspx">Tarifas</a></li>
                <li><a href="ABMMediosPago.aspx" class="active">Medios de Pago</a></li>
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
                    <asp:Label ID="lblTituloFormulario" runat="server" Text="Nuevo Medio de Pago"></asp:Label>
                </div>
                <div class="panel-body">
                    <asp:HiddenField ID="hfIdMedio" runat="server" Value="0" />

                    <div class="form-row">
                        <div class="form-col">
                            <div class="form-group">
                                <label for="txtDescripcion" class="required">Descripcion:</label>
                                <asp:TextBox ID="txtDescripcion" runat="server" CssClass="form-control"
                                    MaxLength="100"></asp:TextBox>
                            </div>
                        </div>
                        <div class="form-col">
                            <div class="form-group">
                                <label for="ddlTarjeta">Tipo de Tarjeta (si aplica):</label>
                                <asp:DropDownList ID="ddlTarjeta" runat="server" CssClass="form-control">
                                </asp:DropDownList>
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

            <!-- Listado de Medios de Pago -->
            <div class="panel">
                <div class="panel-header">
                    Medios de Pago Registrados
                </div>
                <div class="panel-body">
                    <asp:GridView ID="gvMediosPago" runat="server" AutoGenerateColumns="false"
                        CssClass="grid-view" EmptyDataText="No hay medios de pago registrados"
                        DataKeyNames="IdMedio" OnRowCommand="gvMediosPago_RowCommand">
                        <Columns>
                            <asp:BoundField DataField="IdMedio" HeaderText="ID" />
                            <asp:BoundField DataField="Descripcion" HeaderText="Descripcion" />
                            <asp:BoundField DataField="DescripcionTarjeta" HeaderText="Tipo Tarjeta" NullDisplayText="-" />
                            <asp:TemplateField HeaderText="Estado">
                                <ItemTemplate>
                                    <%# If(CBool(Eval("Activo")), "<span class='text-success'>Activo</span>", "<span class='text-danger'>Inactivo</span>") %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Acciones">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkEditar" runat="server" Text="Editar"
                                        CssClass="btn btn-primary btn-sm" CommandName="Editar"
                                        CommandArgument='<%# Eval("IdMedio") %>' />
                                    <asp:LinkButton ID="lnkEliminar" runat="server" Text="Eliminar"
                                        CssClass="btn btn-danger btn-sm" CommandName="Eliminar"
                                        CommandArgument='<%# Eval("IdMedio") %>'
                                        OnClientClick="return confirm('¿Eliminar este medio de pago?');" />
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
