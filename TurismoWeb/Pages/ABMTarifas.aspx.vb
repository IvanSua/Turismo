Imports System.Data

Partial Class Pages_ABMTarifas
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            CargarMotivos()
            CargarTarifas()
            LimpiarFormulario()
        End If
    End Sub

    Private Sub CargarMotivos()
        Try
            Dim motivos = CatalogosDAL.ListarMotivos()
            ddlMotivo.DataSource = motivos
            ddlMotivo.DataTextField = "Descripcion"
            ddlMotivo.DataValueField = "IdMotivo"
            ddlMotivo.DataBind()
            ddlMotivo.Items.Insert(0, New ListItem("-- Seleccione --", ""))
        Catch ex As Exception
            MostrarMensaje("Error al cargar motivos: " & ex.Message, "danger")
        End Try
    End Sub

    Private Sub CargarTarifas()
        Try
            Dim tarifas = CatalogosDAL.ListarTarifas()
            gvTarifas.DataSource = tarifas
            gvTarifas.DataBind()
        Catch ex As Exception
            MostrarMensaje("Error al cargar tarifas: " & ex.Message, "danger")
        End Try
    End Sub

    Protected Sub btnGuardar_Click(sender As Object, e As EventArgs)
        ' Validaciones
        If String.IsNullOrEmpty(ddlMotivo.SelectedValue) Then
            MostrarMensaje("Seleccione un motivo.", "warning")
            Return
        End If

        Dim monto As Decimal
        If Not Decimal.TryParse(txtMonto.Text, monto) OrElse monto <= 0 Then
            MostrarMensaje("Ingrese un monto valido.", "warning")
            Return
        End If

        Dim desde As DateTime
        Dim hasta As DateTime
        If Not DateTime.TryParse(txtDesde.Text, desde) OrElse Not DateTime.TryParse(txtHasta.Text, hasta) Then
            MostrarMensaje("Ingrese fechas validas.", "warning")
            Return
        End If

        If desde > hasta Then
            MostrarMensaje("La fecha desde no puede ser mayor a la fecha hasta.", "warning")
            Return
        End If

        Try
            Dim idTarifa As Integer = Integer.Parse(hfIdTarifa.Value)
            Dim idMotivo As Integer = Integer.Parse(ddlMotivo.SelectedValue)

            If idTarifa = 0 Then
                ' Insertar nueva tarifa
                CatalogosDAL.InsertarTarifa(idMotivo, monto, desde, hasta)
                MostrarMensaje("Tarifa creada correctamente.", "success")
            Else
                ' Actualizar tarifa existente
                CatalogosDAL.ActualizarTarifa(idTarifa, idMotivo, monto, desde, hasta, chkActivo.Checked)
                MostrarMensaje("Tarifa actualizada correctamente.", "success")
            End If

            LimpiarFormulario()
            CargarTarifas()

        Catch ex As Exception
            MostrarMensaje("Error al guardar tarifa: " & ex.Message, "danger")
        End Try
    End Sub

    Protected Sub btnCancelar_Click(sender As Object, e As EventArgs)
        LimpiarFormulario()
    End Sub

    Protected Sub gvTarifas_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        Dim idTarifa As Integer = Integer.Parse(e.CommandArgument.ToString())

        If e.CommandName = "Editar" Then
            CargarTarifaParaEdicion(idTarifa)
        ElseIf e.CommandName = "Eliminar" Then
            EliminarTarifa(idTarifa)
        End If
    End Sub

    Private Sub CargarTarifaParaEdicion(idTarifa As Integer)
        Try
            Dim tarifas = CatalogosDAL.ListarTarifas()
            Dim tarifa = tarifas.FirstOrDefault(Function(t) t.IdTarifa = idTarifa)

            If tarifa IsNot Nothing Then
                hfIdTarifa.Value = tarifa.IdTarifa.ToString()
                ddlMotivo.SelectedValue = tarifa.IdMotivo.ToString()
                txtMonto.Text = tarifa.Monto.ToString()
                txtDesde.Text = tarifa.Desde.ToString("yyyy-MM-dd")
                txtHasta.Text = tarifa.Hasta.ToString("yyyy-MM-dd")
                chkActivo.Checked = tarifa.Activo

                lblTituloFormulario.Text = "Editar Tarifa"
                pnlActivo.Visible = True
            End If

        Catch ex As Exception
            MostrarMensaje("Error al cargar tarifa: " & ex.Message, "danger")
        End Try
    End Sub

    Private Sub EliminarTarifa(idTarifa As Integer)
        Try
            CatalogosDAL.EliminarTarifa(idTarifa)
            MostrarMensaje("Tarifa eliminada correctamente.", "success")
            CargarTarifas()
        Catch ex As Exception
            MostrarMensaje("Error al eliminar tarifa: " & ex.Message, "danger")
        End Try
    End Sub

    Private Sub LimpiarFormulario()
        hfIdTarifa.Value = "0"
        ddlMotivo.SelectedIndex = 0
        txtMonto.Text = ""
        txtDesde.Text = ""
        txtHasta.Text = ""
        chkActivo.Checked = True
        lblTituloFormulario.Text = "Nueva Tarifa"
        pnlActivo.Visible = False
    End Sub

    Private Sub MostrarMensaje(mensaje As String, tipo As String)
        pnlMensaje.CssClass = "alert alert-" & tipo
        lblMensaje.Text = mensaje
        pnlMensaje.Visible = True
    End Sub

End Class
