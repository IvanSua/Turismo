Imports System.Data

Partial Class Pages_ABMMotivos
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            CargarMotivos()
            LimpiarFormulario()
        End If
    End Sub

    Private Sub CargarMotivos()
        Try
            Dim motivos = CatalogosDAL.ListarMotivosCompleto()
            gvMotivos.DataSource = motivos
            gvMotivos.DataBind()
        Catch ex As Exception
            MostrarMensaje("Error al cargar motivos: " & ex.Message, "danger")
        End Try
    End Sub

    Protected Sub btnGuardar_Click(sender As Object, e As EventArgs)
        ' Validaciones
        If String.IsNullOrEmpty(txtDescripcion.Text.Trim()) Then
            MostrarMensaje("Ingrese una descripcion.", "warning")
            Return
        End If

        Try
            Dim idMotivo As Integer = Integer.Parse(hfIdMotivo.Value)
            Dim descripcion As String = txtDescripcion.Text.Trim()

            If idMotivo = 0 Then
                ' Insertar nuevo motivo
                CatalogosDAL.InsertarMotivo(descripcion)
                MostrarMensaje("Motivo creado correctamente.", "success")
            Else
                ' Actualizar motivo existente
                CatalogosDAL.ActualizarMotivo(idMotivo, descripcion, chkActivo.Checked)
                MostrarMensaje("Motivo actualizado correctamente.", "success")
            End If

            LimpiarFormulario()
            CargarMotivos()

        Catch ex As Exception
            MostrarMensaje("Error al guardar motivo: " & ex.Message, "danger")
        End Try
    End Sub

    Protected Sub btnCancelar_Click(sender As Object, e As EventArgs)
        LimpiarFormulario()
    End Sub

    Protected Sub gvMotivos_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        Dim idMotivo As Integer = Integer.Parse(e.CommandArgument.ToString())

        If e.CommandName = "Editar" Then
            CargarMotivoParaEdicion(idMotivo)
        ElseIf e.CommandName = "Eliminar" Then
            EliminarMotivo(idMotivo)
        End If
    End Sub

    Private Sub CargarMotivoParaEdicion(idMotivo As Integer)
        Try
            Dim motivos = CatalogosDAL.ListarMotivosCompleto()
            Dim motivo = motivos.FirstOrDefault(Function(m) m.IdMotivo = idMotivo)

            If motivo IsNot Nothing Then
                hfIdMotivo.Value = motivo.IdMotivo.ToString()
                txtDescripcion.Text = motivo.Descripcion
                chkActivo.Checked = motivo.Activo

                lblTituloFormulario.Text = "Editar Motivo"
                pnlActivo.Visible = True
            End If

        Catch ex As Exception
            MostrarMensaje("Error al cargar motivo: " & ex.Message, "danger")
        End Try
    End Sub

    Private Sub EliminarMotivo(idMotivo As Integer)
        Try
            CatalogosDAL.EliminarMotivo(idMotivo)
            MostrarMensaje("Motivo eliminado correctamente.", "success")
            CargarMotivos()
        Catch ex As Exception
            MostrarMensaje("Error al eliminar motivo: " & ex.Message, "danger")
        End Try
    End Sub

    Private Sub LimpiarFormulario()
        hfIdMotivo.Value = "0"
        txtDescripcion.Text = ""
        chkActivo.Checked = True
        lblTituloFormulario.Text = "Nuevo Motivo"
        pnlActivo.Visible = False
    End Sub

    Private Sub MostrarMensaje(mensaje As String, tipo As String)
        pnlMensaje.CssClass = "alert alert-" & tipo
        lblMensaje.Text = mensaje
        pnlMensaje.Visible = True
    End Sub

End Class
