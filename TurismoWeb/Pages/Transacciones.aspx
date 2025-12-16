<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Transacciones.aspx.vb" Inherits="Pages_Transacciones" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Nueva Transaccion - Centro Recreativo</title>
    <link href="../css/styles.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

        <!-- Header -->
        <div class="header">
            <h1>Centro Recreativo - Turismo</h1>
            <span class="subtitle">Nueva Transaccion</span>
        </div>

        <!-- Menu de Navegacion -->
        <nav class="nav-menu no-print">
            <ul>
                <li><a href="../Default.aspx">Inicio</a></li>
                <li><a href="Transacciones.aspx" class="active">Nueva Transaccion</a></li>
                <li><a href="Reportes.aspx">Reportes</a></li>
                <li><a href="ABMTarifas.aspx">Tarifas</a></li>
                <li><a href="ABMMediosPago.aspx">Medios de Pago</a></li>
                <li><a href="ABMMotivos.aspx">Motivos</a></li>
            </ul>
        </nav>

        <div class="container">
            <!-- Mensaje de estado -->
            <div id="messageContainer">
                <asp:Panel ID="pnlMensaje" runat="server" Visible="false">
                    <asp:Label ID="lblMensaje" runat="server"></asp:Label>
                </asp:Panel>
            </div>

            <!-- Panel de Busqueda de Afiliado -->
            <div class="panel">
                <div class="panel-header">
                    1. Buscar Afiliado
                </div>
                <div class="panel-body">
                    <div class="search-section">
                        <div class="form-row">
                            <div class="form-col">
                                <div class="form-group">
                                    <label for="txtBuscarAfiliado">DNI o Numero de Afiliado:</label>
                                    <asp:TextBox ID="txtBuscarAfiliado" runat="server" CssClass="form-control"
                                        placeholder="Ingrese DNI o Nro. Afiliado"></asp:TextBox>
                                </div>
                            </div>
                            <div class="form-col">
                                <div class="form-group">
                                    <label>&nbsp;</label>
                                    <asp:Button ID="btnBuscarAfiliado" runat="server" Text="Buscar"
                                        CssClass="btn btn-primary" OnClick="btnBuscarAfiliado_Click" />
                                    <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar"
                                        CssClass="btn btn-secondary" OnClick="btnLimpiar_Click" />
                                </div>
                            </div>
                        </div>
                    </div>

                    <!-- Datos del Afiliado Encontrado -->
                    <asp:Panel ID="pnlAfiliado" runat="server" Visible="false">
                        <asp:Panel ID="pnlAfiliadoBaja" runat="server" CssClass="alert alert-danger" Visible="false">
                            <strong>ATENCION:</strong> Este afiliado se encuentra dado de BAJA.
                        </asp:Panel>

                        <div class="afiliado-info">
                            <div class="info-item">
                                <span class="info-label">Nro. Afiliado</span>
                                <span class="info-value"><asp:Label ID="lblNroAfiliado" runat="server"></asp:Label></span>
                            </div>
                            <div class="info-item">
                                <span class="info-label">DNI</span>
                                <span class="info-value"><asp:Label ID="lblDNIAfiliado" runat="server"></asp:Label></span>
                            </div>
                            <div class="info-item">
                                <span class="info-label">Nombre y Apellido</span>
                                <span class="info-value"><asp:Label ID="lblNombreAfiliado" runat="server"></asp:Label></span>
                            </div>
                        </div>

                        <asp:HiddenField ID="hfIdAfiliado" runat="server" />

                        <div class="mt-1">
                            <asp:Button ID="btnAgregarAfiliado" runat="server" Text="Agregar Afiliado a la Transaccion"
                                CssClass="btn btn-success" OnClick="btnAgregarAfiliado_Click" />
                        </div>
                    </asp:Panel>
                </div>
            </div>

            <!-- Panel de Invitados/Externos -->
            <asp:Panel ID="pnlInvitados" runat="server" Visible="false">
                <div class="panel">
                    <div class="panel-header secondary">
                        2. Agregar Invitados o Externos
                    </div>
                    <div class="panel-body">
                        <div class="alert alert-info">
                            <strong>Nota:</strong> Se permiten hasta 3 invitados por afiliado.
                            Si hay mas, se registran como externos.
                            <br />
                            Invitados actuales: <asp:Label ID="lblCantidadInvitados" runat="server" Text="0"></asp:Label> / 3
                        </div>

                        <div class="form-row">
                            <div class="form-col">
                                <div class="form-group">
                                    <label for="txtDNIInvitado" class="required">DNI:</label>
                                    <asp:TextBox ID="txtDNIInvitado" runat="server" CssClass="form-control"
                                        MaxLength="8" placeholder="12345678"></asp:TextBox>
                                </div>
                            </div>
                            <div class="form-col">
                                <div class="form-group">
                                    <label for="txtNombreInvitado" class="required">Nombre:</label>
                                    <asp:TextBox ID="txtNombreInvitado" runat="server" CssClass="form-control"
                                        MaxLength="100"></asp:TextBox>
                                </div>
                            </div>
                            <div class="form-col">
                                <div class="form-group">
                                    <label for="txtApellidoInvitado" class="required">Apellido:</label>
                                    <asp:TextBox ID="txtApellidoInvitado" runat="server" CssClass="form-control"
                                        MaxLength="100"></asp:TextBox>
                                </div>
                            </div>
                            <div class="form-col">
                                <div class="form-group">
                                    <label>&nbsp;</label>
                                    <asp:Button ID="btnAgregarInvitado" runat="server" Text="Agregar"
                                        CssClass="btn btn-warning" OnClick="btnAgregarInvitado_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <!-- Panel de Personas en la Transaccion -->
            <asp:Panel ID="pnlPersonas" runat="server" Visible="false">
                <div class="panel">
                    <div class="panel-header success">
                        3. Personas en la Transaccion
                    </div>
                    <div class="panel-body">
                        <asp:GridView ID="gvPersonas" runat="server" AutoGenerateColumns="false"
                            CssClass="grid-view" EmptyDataText="No hay personas agregadas">
                            <Columns>
                                <asp:BoundField DataField="TipoPersonaDescripcion" HeaderText="Tipo" />
                                <asp:BoundField DataField="NombreCompleto" HeaderText="Nombre y Apellido" />
                                <asp:BoundField DataField="DNI" HeaderText="DNI" />
                                <asp:TemplateField HeaderText="Acciones">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkEliminar" runat="server" Text="Eliminar"
                                            CssClass="btn btn-danger btn-sm" CommandName="Eliminar"
                                            CommandArgument='<%# Container.DataItemIndex %>'
                                            OnClick="lnkEliminarPersona_Click"
                                            OnClientClick="return confirm('¿Eliminar esta persona?');">
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </asp:Panel>

            <!-- Panel de Motivo de Pago -->
            <asp:Panel ID="pnlMotivo" runat="server" Visible="false">
                <div class="panel">
                    <div class="panel-header">
                        4. Motivo del Pago
                    </div>
                    <div class="panel-body">
                        <div class="radio-group">
                            <asp:RadioButtonList ID="rblMotivo" runat="server" RepeatDirection="Horizontal"
                                RepeatLayout="Flow" CssClass="radio-group" AutoPostBack="true"
                                OnSelectedIndexChanged="rblMotivo_SelectedIndexChanged">
                            </asp:RadioButtonList>
                        </div>

                        <asp:Panel ID="pnlTarifaInfo" runat="server" Visible="false" CssClass="mt-1">
                            <div class="alert alert-info">
                                Tarifa vigente: <strong><asp:Label ID="lblTarifaVigente" runat="server"></asp:Label></strong>
                                <asp:HiddenField ID="hfIdTarifa" runat="server" />
                            </div>
                        </asp:Panel>
                    </div>
                </div>
            </asp:Panel>

            <!-- Panel de Medio de Pago -->
            <asp:Panel ID="pnlMedioPago" runat="server" Visible="false">
                <div class="panel">
                    <div class="panel-header">
                        5. Medio de Pago
                    </div>
                    <div class="panel-body">
                        <div class="form-group">
                            <label>Seleccione el medio de pago:</label>
                            <div class="radio-group">
                                <asp:RadioButtonList ID="rblMedioPago" runat="server" RepeatDirection="Horizontal"
                                    RepeatLayout="Flow" CssClass="radio-group" AutoPostBack="true"
                                    OnSelectedIndexChanged="rblMedioPago_SelectedIndexChanged">
                                </asp:RadioButtonList>
                            </div>
                        </div>

                        <!-- Seleccion de Tarjeta (solo para Debito) -->
                        <asp:Panel ID="pnlTarjetas" runat="server" Visible="false" CssClass="mt-1">
                            <div class="form-group">
                                <label class="required">Seleccione la tarjeta de debito:</label>
                                <div class="radio-group">
                                    <asp:RadioButtonList ID="rblTarjeta" runat="server" RepeatDirection="Horizontal"
                                        RepeatLayout="Flow" CssClass="radio-group">
                                    </asp:RadioButtonList>
                                </div>
                            </div>
                        </asp:Panel>

                        <!-- Numero de Cupon (solo para Debito) -->
                        <asp:Panel ID="pnlCupon" runat="server" Visible="false" CssClass="mt-1">
                            <div class="form-group">
                                <label for="txtNroCupon" class="required">Numero de Cupon:</label>
                                <asp:TextBox ID="txtNroCupon" runat="server" CssClass="form-control"
                                    MaxLength="50" style="max-width: 300px;"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvNroCupon" runat="server"
                                    ControlToValidate="txtNroCupon" ErrorMessage="Ingrese el numero de cupon"
                                    CssClass="text-danger" Display="Dynamic" Enabled="false">
                                </asp:RequiredFieldValidator>
                            </div>
                        </asp:Panel>
                    </div>
                </div>
            </asp:Panel>

            <!-- Panel de Observaciones -->
            <asp:Panel ID="pnlObservaciones" runat="server" Visible="false">
                <div class="panel">
                    <div class="panel-header secondary">
                        6. Observaciones
                    </div>
                    <div class="panel-body">
                        <div class="form-group">
                            <asp:TextBox ID="txtObservaciones" runat="server" CssClass="form-control"
                                TextMode="MultiLine" Rows="3" MaxLength="500"
                                placeholder="Ingrese observaciones (opcional)"></asp:TextBox>
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <!-- Panel de Resumen y Total -->
            <asp:Panel ID="pnlResumen" runat="server" Visible="false">
                <div class="panel">
                    <div class="panel-header success">
                        Resumen de la Transaccion
                    </div>
                    <div class="panel-body">
                        <table class="table">
                            <thead>
                                <tr>
                                    <th>Persona</th>
                                    <th>Tipo</th>
                                    <th>Motivo</th>
                                    <th class="text-right">Importe</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptResumen" runat="server">
                                    <ItemTemplate>
                                        <tr>
                                            <td><%# Eval("NombreCompleto") %></td>
                                            <td><%# Eval("TipoPersonaDescripcion") %></td>
                                            <td><%# Eval("MotivoDescripcion") %></td>
                                            <td class="text-right">$ <%# Eval("Monto", "{0:N2}") %></td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>

                        <div class="totales-section">
                            <div class="total-row total-general">
                                <span>TOTAL A PAGAR:</span>
                                <span id="totalGeneral"><asp:Label ID="lblTotalPagar" runat="server"></asp:Label></span>
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Botones de Accion -->
                <div class="form-row mt-2">
                    <div class="form-col">
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar Transaccion"
                            CssClass="btn btn-success btn-lg" OnClick="btnGuardar_Click" />
                        <asp:Button ID="btnCancelar" runat="server" Text="Cancelar"
                            CssClass="btn btn-danger btn-lg" OnClick="btnCancelar_Click"
                            OnClientClick="return confirm('¿Cancelar la transaccion actual?');"
                            CausesValidation="false" />
                    </div>
                </div>
            </asp:Panel>

            <!-- Panel de Confirmacion -->
            <asp:Panel ID="pnlConfirmacion" runat="server" Visible="false">
                <div class="panel">
                    <div class="panel-header success">
                        Transaccion Guardada Exitosamente
                    </div>
                    <div class="panel-body">
                        <div class="alert alert-success">
                            <strong>Transaccion Nro. <asp:Label ID="lblNroTransaccion" runat="server"></asp:Label></strong>
                            <br />
                            La transaccion ha sido registrada correctamente.
                        </div>

                        <asp:Button ID="btnNuevaTransaccion" runat="server" Text="Nueva Transaccion"
                            CssClass="btn btn-primary" OnClick="btnNuevaTransaccion_Click" />
                        <a href="Reportes.aspx" class="btn btn-secondary">Ir a Reportes</a>
                    </div>
                </div>
            </asp:Panel>
        </div>
    </form>

    <script src="../js/scripts.js" type="text/javascript"></script>
</body>
</html>
