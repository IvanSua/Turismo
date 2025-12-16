Imports System.Data

Partial Class _Default
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            CargarResumenDia()
        End If
    End Sub

    Private Sub CargarResumenDia()
        Try
            ' Mostrar fecha actual
            lblFechaHoy.Text = DateTime.Now.ToString("dd/MM/yyyy")

            ' Obtener resumen del dia
            Dim transacciones = ReportesDAL.ListarTransaccionesPorFecha(DateTime.Today, DateTime.Today)
            lblTotalTransacciones.Text = transacciones.Count.ToString()

            Dim totalRecaudacion As Decimal = ReportesDAL.ObtenerTotalGeneral(DateTime.Today, DateTime.Today)
            lblRecaudacionDia.Text = String.Format("$ {0:N2}", totalRecaudacion)

        Catch ex As Exception
            ' En caso de error (ej: base de datos no disponible), mostrar valores por defecto
            lblFechaHoy.Text = DateTime.Now.ToString("dd/MM/yyyy")
            lblTotalTransacciones.Text = "0"
            lblRecaudacionDia.Text = "$ 0,00"
        End Try
    End Sub

End Class
