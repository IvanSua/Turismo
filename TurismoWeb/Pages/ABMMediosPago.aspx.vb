Imports System.Data

Partial Class Pages_ABMMediosPago
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            CargarTiposTarjeta()
            CargarMediosPago()
            LimpiarFormulario()
        End If
    End Sub

    Private Sub CargarTiposTarjeta()
        Try
            Dim tarjetas = CatalogosDAL.ListarTiposTarjeta()
            ddlTarjeta.DataSource = tarjetas
            ddlTarjeta.DataTextField = "Descripcion"
            ddlTarjeta.DataValueField = "IdTarjeta"
            ddlTarjeta.DataBind()
            ddlTarjeta.Items.Insert(0, New ListItem("-- Ninguno --", ""))
        Catch ex As Exception
            MostrarMensaje("Error al cargar tipos de tarjeta: " & ex.Message, "danger")
        End Try
    End Sub

    Private Sub CargarMediosPago()
        Try
            Dim medios = CatalogosDAL.ListarMediosPagoCompleto()
            gvMediosPago.DataSource = medios
            gvMediosPago.DataBind()
        Catch ex As Exception
            MostrarMensaje("Error al cargar medios de pago: " & ex.Message, "danger")
        End Try
    End Sub

    Protected Sub btnGuardar_Click(sender As Object, e As EventArgs)
        ' Validaciones
        If String.IsNullOrEmpty(txtDescripcion.Text.Trim()) Then
            MostrarMensaje("Ingrese una descripcion.", "warning")
            Return
        End If

        Try
            Dim idMedio As Integer = Integer.Parse(hfIdMedio.Value)
            Dim descripcion As String = txtDescripcion.Text.Trim()
            Dim idTarjeta As Integer? = Nothing

            If Not String.IsNullOrEmpty(ddlTarjeta.SelectedValue) Then
                idTarjeta = Integer.Parse(ddlTarjeta.SelectedValue)
            End If

            If idMedio = 0 Then
                ' Insertar nuevo medio de pago
                CatalogosDAL.InsertarMedioPago(descripcion, idTarjeta)
                MostrarMensaje("Medio de pago creado correctamente.", "success")
            Else
                ' Actualizar medio de pago existente
                CatalogosDAL.ActualizarMedioPago(idMedio, descripcion, idTarjeta, chkActivo.Checked)
                MostrarMensaje("Medio de pago actualizado correctamente.", "success")
            End If

            LimpiarFormulario()
            CargarMediosPago()

        Catch ex As Exception
            MostrarMensaje("Error al guardar medio de pago: " & ex.Message, "danger")
        End Try
    End Sub

    Protected Sub btnCancelar_Click(sender As Object, e As EventArgs)
        LimpiarFormulario()
    End Sub

    Protected Sub gvMediosPago_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        Dim idMedio As Integer = Integer.Parse(e.CommandArgument.ToString())

        If e.CommandName = "Editar" Then
            CargarMedioPagoParaEdicion(idMedio)
        ElseIf e.CommandName = "Eliminar" Then
            EliminarMedioPago(idMedio)
        End If
    End Sub

    Private Sub CargarMedioPagoParaEdicion(idMedio As Integer)
        Try
            Dim medios = CatalogosDAL.ListarMediosPagoCompleto()
            Dim medio = medios.FirstOrDefault(Function(m) m.IdMedio = idMedio)

            If medio IsNot Nothing Then
                hfIdMedio.Value = medio.IdMedio.ToString()
                txtDescripcion.Text = medio.Descripcion

                If medio.IdTarjeta.HasValue Then
                    ddlTarjeta.SelectedValue = medio.IdTarjeta.Value.ToString()
                Else
                    ddlTarjeta.SelectedIndex = 0
                End If

                chkActivo.Checked = medio.Activo

                lblTituloFormulario.Text = "Editar Medio de Pago"
                pnlActivo.Visible = True
            End If

        Catch ex As Exception
            MostrarMensaje("Error al cargar medio de pago: " & ex.Message, "danger")
        End Try
    End Sub

    Private Sub EliminarMedioPago(idMedio As Integer)
        Try
            CatalogosDAL.EliminarMedioPago(idMedio)
            MostrarMensaje("Medio de pago eliminado correctamente.", "success")
            CargarMediosPago()
        Catch ex As Exception
            MostrarMensaje("Error al eliminar medio de pago: " & ex.Message, "danger")
        End Try
    End Sub

    Private Sub LimpiarFormulario()
        hfIdMedio.Value = "0"
        txtDescripcion.Text = ""
        ddlTarjeta.SelectedIndex = 0
        chkActivo.Checked = True
        lblTituloFormulario.Text = "Nuevo Medio de Pago"
        pnlActivo.Visible = False
    End Sub

    Private Sub MostrarMensaje(mensaje As String, tipo As String)
        pnlMensaje.CssClass = "alert alert-" & tipo
        lblMensaje.Text = mensaje
        pnlMensaje.Visible = True
    End Sub

End Class
