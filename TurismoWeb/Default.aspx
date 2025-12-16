<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Default.aspx.vb" Inherits="_Default" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Modulo Web Ordenes de Ingreso - Centro Recreativo</title>
    <link href="css/styles.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        <!-- Header -->
        <div class="header">
            <h1>Centro Recreativo - Turismo</h1>
            <span class="subtitle">Modulo Web Ordenes de Ingreso</span>
        </div>

        <!-- Menu de Navegacion -->
        <nav class="nav-menu no-print">
            <ul>
                <li><a href="Default.aspx" class="active">Inicio</a></li>
                <li><a href="Pages/Transacciones.aspx">Nueva Transaccion</a></li>
                <li><a href="Pages/Reportes.aspx">Reportes</a></li>
                <li><a href="Pages/ABMTarifas.aspx">Tarifas</a></li>
                <li><a href="Pages/ABMMediosPago.aspx">Medios de Pago</a></li>
                <li><a href="Pages/ABMMotivos.aspx">Motivos</a></li>
            </ul>
        </nav>

        <div class="container">
            <!-- Panel de Bienvenida -->
            <div class="panel">
                <div class="panel-header">
                    Bienvenido al Sistema
                </div>
                <div class="panel-body">
                    <p>Seleccione una opcion del menu para comenzar:</p>

                    <div class="form-row mt-2">
                        <div class="form-col">
                            <div class="panel">
                                <div class="panel-header success">
                                    Nueva Transaccion
                                </div>
                                <div class="panel-body">
                                    <p>Registrar ordenes de ingreso para afiliados, invitados y externos.</p>
                                    <a href="Pages/Transacciones.aspx" class="btn btn-success mt-1">Ir a Transacciones</a>
                                </div>
                            </div>
                        </div>

                        <div class="form-col">
                            <div class="panel">
                                <div class="panel-header">
                                    Reportes
                                </div>
                                <div class="panel-body">
                                    <p>Consultar listado diario de transacciones y generar reportes en PDF.</p>
                                    <a href="Pages/Reportes.aspx" class="btn btn-primary mt-1">Ir a Reportes</a>
                                </div>
                            </div>
                        </div>

                        <div class="form-col">
                            <div class="panel">
                                <div class="panel-header secondary">
                                    Administracion
                                </div>
                                <div class="panel-body">
                                    <p>Gestionar tarifas, medios de pago y motivos.</p>
                                    <a href="Pages/ABMTarifas.aspx" class="btn btn-secondary mt-1">Ir a ABM</a>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <!-- Resumen del Dia -->
            <div class="panel">
                <div class="panel-header">
                    Resumen del Dia - <asp:Label ID="lblFechaHoy" runat="server"></asp:Label>
                </div>
                <div class="panel-body">
                    <div class="form-row">
                        <div class="form-col">
                            <div class="afiliado-info">
                                <div class="info-item">
                                    <span class="info-label">Total Transacciones</span>
                                    <span class="info-value"><asp:Label ID="lblTotalTransacciones" runat="server" Text="0"></asp:Label></span>
                                </div>
                            </div>
                        </div>
                        <div class="form-col">
                            <div class="afiliado-info">
                                <div class="info-item">
                                    <span class="info-label">Recaudacion del Dia</span>
                                    <span class="info-value"><asp:Label ID="lblRecaudacionDia" runat="server" Text="$ 0,00"></asp:Label></span>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Footer -->
        <div class="container">
            <p class="text-muted text-center">
                Sistema de Turismo - Centro Recreativo &copy; <%= DateTime.Now.Year %>
            </p>
        </div>
    </form>

    <script src="js/scripts.js" type="text/javascript"></script>
</body>
</html>
