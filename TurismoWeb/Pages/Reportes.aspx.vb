Imports System.Data
Imports System.IO
Imports System.Text

Partial Class Pages_Reportes
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            ' Establecer fechas por defecto (hoy)
            txtFechaDesde.Text = DateTime.Today.ToString("yyyy-MM-dd")
            txtFechaHasta.Text = DateTime.Today.ToString("yyyy-MM-dd")

            ' Cargar reporte inicial
            CargarReporte()
        End If
    End Sub

    Protected Sub btnBuscar_Click(sender As Object, e As EventArgs)
        CargarReporte()
    End Sub

    Private Sub CargarReporte()
        Try
            ' Validar fechas
            Dim fechaDesde As DateTime
            Dim fechaHasta As DateTime

            If Not DateTime.TryParse(txtFechaDesde.Text, fechaDesde) Then
                MostrarMensaje("Ingrese una fecha desde valida.", "warning")
                Return
            End If

            If Not DateTime.TryParse(txtFechaHasta.Text, fechaHasta) Then
                MostrarMensaje("Ingrese una fecha hasta valida.", "warning")
                Return
            End If

            If fechaDesde > fechaHasta Then
                MostrarMensaje("La fecha desde no puede ser mayor a la fecha hasta.", "warning")
                Return
            End If

            ' Obtener transacciones
            Dim transacciones = ReportesDAL.ListarTransaccionesPorFecha(fechaDesde, fechaHasta)

            If transacciones.Count > 0 Then
                ' Cargar grilla de transacciones
                gvTransacciones.DataSource = transacciones
                gvTransacciones.DataBind()

                ' Cargar resumen por medio de pago
                Dim resumen = ReportesDAL.ObtenerResumenPorMedioPago(fechaDesde, fechaHasta)
                gvResumen.DataSource = resumen
                gvResumen.DataBind()

                ' Obtener total general
                Dim totalGeneral As Decimal = ReportesDAL.ObtenerTotalGeneral(fechaDesde, fechaHasta)
                lblTotalGeneral.Text = String.Format("$ {0:N2}", totalGeneral)

                ' Actualizar contadores
                lblTotalRegistros.Text = transacciones.Count.ToString()

                ' Mostrar encabezado de reporte
                lblPeriodo.Text = String.Format("{0:dd/MM/yyyy} al {1:dd/MM/yyyy}", fechaDesde, fechaHasta)
                lblFechaGeneracion.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm")

                pnlResultados.Visible = True
                pnlSinDatos.Visible = False
                pnlReporteHeader.Visible = True
            Else
                pnlResultados.Visible = False
                pnlSinDatos.Visible = True
                pnlReporteHeader.Visible = False
            End If

            pnlMensaje.Visible = False

        Catch ex As Exception
            MostrarMensaje("Error al cargar reporte: " & ex.Message, "danger")
            pnlResultados.Visible = False
            pnlSinDatos.Visible = False
        End Try
    End Sub

    Protected Sub btnExportarPDF_Click(sender As Object, e As EventArgs)
        Try
            ' Validar fechas
            Dim fechaDesde As DateTime = DateTime.Parse(txtFechaDesde.Text)
            Dim fechaHasta As DateTime = DateTime.Parse(txtFechaHasta.Text)

            ' Obtener datos
            Dim transacciones = ReportesDAL.ListarTransaccionesPorFecha(fechaDesde, fechaHasta)
            Dim resumen = ReportesDAL.ObtenerResumenPorMedioPago(fechaDesde, fechaHasta)
            Dim totalGeneral As Decimal = ReportesDAL.ObtenerTotalGeneral(fechaDesde, fechaHasta)

            If transacciones.Count = 0 Then
                MostrarMensaje("No hay datos para exportar.", "warning")
                Return
            End If

            ' Generar HTML para PDF
            Dim html As New StringBuilder()

            html.AppendLine("<!DOCTYPE html>")
            html.AppendLine("<html>")
            html.AppendLine("<head>")
            html.AppendLine("<meta charset='utf-8'>")
            html.AppendLine("<title>Reporte de Transacciones</title>")
            html.AppendLine("<style>")
            html.AppendLine("body { font-family: Arial, sans-serif; font-size: 12px; }")
            html.AppendLine("h1 { text-align: center; font-size: 18px; }")
            html.AppendLine("h2 { font-size: 14px; margin-top: 20px; }")
            html.AppendLine(".info { text-align: center; margin-bottom: 20px; }")
            html.AppendLine("table { width: 100%; border-collapse: collapse; margin-bottom: 20px; }")
            html.AppendLine("th, td { border: 1px solid #333; padding: 6px 8px; text-align: left; }")
            html.AppendLine("th { background-color: #f0f0f0; }")
            html.AppendLine(".text-right { text-align: right; }")
            html.AppendLine(".total { font-weight: bold; background-color: #333; color: white; padding: 10px; text-align: right; }")
            html.AppendLine("</style>")
            html.AppendLine("</head>")
            html.AppendLine("<body>")

            ' Encabezado
            html.AppendLine("<h1>Centro Recreativo - Listado de Transacciones</h1>")
            html.AppendLine("<div class='info'>")
            html.AppendFormat("<p>Periodo: {0:dd/MM/yyyy} al {1:dd/MM/yyyy}</p>", fechaDesde, fechaHasta)
            html.AppendFormat("<p>Generado: {0:dd/MM/yyyy HH:mm}</p>", DateTime.Now)
            html.AppendLine("</div>")

            ' Tabla de transacciones
            html.AppendLine("<h2>Detalle de Transacciones</h2>")
            html.AppendLine("<table>")
            html.AppendLine("<thead>")
            html.AppendLine("<tr>")
            html.AppendLine("<th>Nro. Trans.</th>")
            html.AppendLine("<th>Nombre y Apellido</th>")
            html.AppendLine("<th>Motivo</th>")
            html.AppendLine("<th>Medio de Pago</th>")
            html.AppendLine("<th class='text-right'>Importe</th>")
            html.AppendLine("<th>Nro. Cupon</th>")
            html.AppendLine("</tr>")
            html.AppendLine("</thead>")
            html.AppendLine("<tbody>")

            For Each trans In transacciones
                html.AppendLine("<tr>")
                html.AppendFormat("<td>{0}</td>", trans.NroTransaccion)
                html.AppendFormat("<td>{0}</td>", trans.NombreApellido)
                html.AppendFormat("<td>{0}</td>", trans.MotivoPago)
                html.AppendFormat("<td>{0}</td>", trans.MedioPago)
                html.AppendFormat("<td class='text-right'>$ {0:N2}</td>", trans.Importe)
                html.AppendFormat("<td>{0}</td>", If(String.IsNullOrEmpty(trans.NroCupon), "-", trans.NroCupon))
                html.AppendLine("</tr>")
            Next

            html.AppendLine("</tbody>")
            html.AppendLine("</table>")

            ' Resumen por medio de pago
            html.AppendLine("<h2>Resumen por Medio de Pago</h2>")
            html.AppendLine("<table>")
            html.AppendLine("<thead>")
            html.AppendLine("<tr>")
            html.AppendLine("<th>Medio de Pago</th>")
            html.AppendLine("<th class='text-right'>Cantidad</th>")
            html.AppendLine("<th class='text-right'>Subtotal</th>")
            html.AppendLine("</tr>")
            html.AppendLine("</thead>")
            html.AppendLine("<tbody>")

            For Each res In resumen
                html.AppendLine("<tr>")
                html.AppendFormat("<td>{0}</td>", res.MedioPago)
                html.AppendFormat("<td class='text-right'>{0}</td>", res.CantidadTransacciones)
                html.AppendFormat("<td class='text-right'>$ {0:N2}</td>", res.Subtotal)
                html.AppendLine("</tr>")
            Next

            html.AppendLine("</tbody>")
            html.AppendLine("</table>")

            ' Total general
            html.AppendFormat("<div class='total'>TOTAL GENERAL: $ {0:N2}</div>", totalGeneral)

            html.AppendLine("</body>")
            html.AppendLine("</html>")

            ' Enviar como archivo HTML (puede ser abierto en el navegador e impreso como PDF)
            Response.Clear()
            Response.ContentType = "text/html"
            Response.AddHeader("Content-Disposition", String.Format("attachment; filename=Reporte_Transacciones_{0:yyyyMMdd}.html", DateTime.Now))
            Response.Write(html.ToString())
            Response.End()

        Catch ex As Exception
            MostrarMensaje("Error al exportar: " & ex.Message, "danger")
        End Try
    End Sub

    Private Sub MostrarMensaje(mensaje As String, tipo As String)
        pnlMensaje.CssClass = "alert alert-" & tipo
        lblMensaje.Text = mensaje
        pnlMensaje.Visible = True
    End Sub

End Class
