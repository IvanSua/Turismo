Imports System.Data

Partial Class Pages_Transacciones
    Inherits System.Web.UI.Page

    ' Clase para almacenar personas en session
    <Serializable>
    Public Class PersonaTransaccion
        Public Property IdPersona As Integer
        Public Property TipoPersona As TipoPersonaEnum
        Public Property TipoPersonaDescripcion As String
        Public Property NombreCompleto As String
        Public Property DNI As String
        Public Property IdMotivo As Integer
        Public Property MotivoDescripcion As String
        Public Property IdTarifa As Integer
        Public Property Monto As Decimal
    End Class

    ' Propiedad para lista de personas en session
    Private Property ListaPersonas As List(Of PersonaTransaccion)
        Get
            If Session("ListaPersonas") Is Nothing Then
                Session("ListaPersonas") = New List(Of PersonaTransaccion)
            End If
            Return CType(Session("ListaPersonas"), List(Of PersonaTransaccion))
        End Get
        Set(value As List(Of PersonaTransaccion))
            Session("ListaPersonas") = value
        End Set
    End Property

    ' ID del afiliado principal
    Private Property IdAfiliadoPrincipal As Integer
        Get
            If Session("IdAfiliadoPrincipal") Is Nothing Then Return 0
            Return CInt(Session("IdAfiliadoPrincipal"))
        End Get
        Set(value As Integer)
            Session("IdAfiliadoPrincipal") = value
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            CargarMotivos()
            CargarMediosPago()
            CargarTiposTarjeta()
            LimpiarFormulario()
        End If
    End Sub

#Region "Carga de Datos"

    Private Sub CargarMotivos()
        Try
            Dim motivos = CatalogosDAL.ListarMotivos()
            rblMotivo.DataSource = motivos
            rblMotivo.DataTextField = "Descripcion"
            rblMotivo.DataValueField = "IdMotivo"
            rblMotivo.DataBind()
        Catch ex As Exception
            MostrarMensaje("Error al cargar motivos: " & ex.Message, "danger")
        End Try
    End Sub

    Private Sub CargarMediosPago()
        Try
            ' Cargar solo medios unicos (Efectivo y Debito)
            rblMedioPago.Items.Clear()
            rblMedioPago.Items.Add(New ListItem("Efectivo", "1"))
            rblMedioPago.Items.Add(New ListItem("Debito", "2"))
        Catch ex As Exception
            MostrarMensaje("Error al cargar medios de pago: " & ex.Message, "danger")
        End Try
    End Sub

    Private Sub CargarTiposTarjeta()
        Try
            Dim tarjetas = CatalogosDAL.ListarTiposTarjeta()
            rblTarjeta.DataSource = tarjetas
            rblTarjeta.DataTextField = "Descripcion"
            rblTarjeta.DataValueField = "IdTarjeta"
            rblTarjeta.DataBind()
        Catch ex As Exception
            MostrarMensaje("Error al cargar tipos de tarjeta: " & ex.Message, "danger")
        End Try
    End Sub

#End Region

#Region "Busqueda de Afiliado"

    Protected Sub btnBuscarAfiliado_Click(sender As Object, e As EventArgs)
        Dim criterio As String = txtBuscarAfiliado.Text.Trim()

        If String.IsNullOrEmpty(criterio) Then
            MostrarMensaje("Ingrese un DNI o numero de afiliado.", "warning")
            Return
        End If

        Try
            ' Intentar buscar en la base de afiliados
            Dim afiliado As Afiliado = AfiliadosDAL.BuscarAfiliadoDirecto(criterio)

            If afiliado IsNot Nothing Then
                ' Mostrar datos del afiliado
                lblNroAfiliado.Text = afiliado.NumeroAfiliado
                lblDNIAfiliado.Text = afiliado.DNI
                lblNombreAfiliado.Text = afiliado.NombreCompleto
                hfIdAfiliado.Value = afiliado.IdAfiliado.ToString()

                pnlAfiliado.Visible = True
                pnlAfiliadoBaja.Visible = afiliado.EstaDeBaja

                ' Deshabilitar boton si esta de baja
                btnAgregarAfiliado.Enabled = Not afiliado.EstaDeBaja
            Else
                MostrarMensaje("No se encontro ningun afiliado con ese criterio.", "warning")
                pnlAfiliado.Visible = False
            End If

        Catch ex As Exception
            MostrarMensaje("Error al buscar afiliado: " & ex.Message, "danger")
        End Try
    End Sub

    Protected Sub btnAgregarAfiliado_Click(sender As Object, e As EventArgs)
        Try
            ' Verificar que no este ya agregado
            If ListaPersonas.Any(Function(p) p.TipoPersona = TipoPersonaEnum.Afiliado) Then
                MostrarMensaje("Ya hay un afiliado agregado a la transaccion.", "warning")
                Return
            End If

            Dim persona As New PersonaTransaccion()
            persona.IdPersona = Integer.Parse(hfIdAfiliado.Value)
            persona.TipoPersona = TipoPersonaEnum.Afiliado
            persona.TipoPersonaDescripcion = "Afiliado"
            persona.NombreCompleto = lblNombreAfiliado.Text
            persona.DNI = lblDNIAfiliado.Text

            ListaPersonas.Add(persona)
            IdAfiliadoPrincipal = persona.IdPersona

            ActualizarGrillaPersonas()
            MostrarPaneles()

            MostrarMensaje("Afiliado agregado correctamente.", "success")

        Catch ex As Exception
            MostrarMensaje("Error al agregar afiliado: " & ex.Message, "danger")
        End Try
    End Sub

#End Region

#Region "Invitados y Externos"

    Protected Sub btnAgregarInvitado_Click(sender As Object, e As EventArgs)
        ' Validar campos
        If String.IsNullOrEmpty(txtDNIInvitado.Text.Trim()) OrElse
           String.IsNullOrEmpty(txtNombreInvitado.Text.Trim()) OrElse
           String.IsNullOrEmpty(txtApellidoInvitado.Text.Trim()) Then
            MostrarMensaje("Complete todos los campos del invitado.", "warning")
            Return
        End If

        Try
            ' Verificar si ya esta agregado
            Dim dniIngresado As String = txtDNIInvitado.Text.Trim()
            If ListaPersonas.Any(Function(p) p.DNI = dniIngresado) Then
                MostrarMensaje("Esta persona ya esta agregada a la transaccion.", "warning")
                Return
            End If

            ' Determinar si es invitado o externo
            Dim cantidadInvitados As Integer = ListaPersonas.Count(Function(p) p.TipoPersona = TipoPersonaEnum.Invitado)
            Dim tipoPersona As TipoPersonaEnum

            If cantidadInvitados < DatabaseHelper.MaxInvitadosPorAfiliado Then
                tipoPersona = TipoPersonaEnum.Invitado
            Else
                tipoPersona = TipoPersonaEnum.Externo
            End If

            ' Insertar o obtener externo de la base de datos
            Dim idExterno As Integer = AfiliadosDAL.InsertarExterno(
                txtDNIInvitado.Text.Trim(),
                txtNombreInvitado.Text.Trim(),
                txtApellidoInvitado.Text.Trim())

            Dim persona As New PersonaTransaccion()
            persona.IdPersona = idExterno
            persona.TipoPersona = tipoPersona
            persona.TipoPersonaDescripcion = If(tipoPersona = TipoPersonaEnum.Invitado, "Invitado", "Externo")
            persona.NombreCompleto = txtApellidoInvitado.Text.Trim() & " " & txtNombreInvitado.Text.Trim()
            persona.DNI = txtDNIInvitado.Text.Trim()

            ListaPersonas.Add(persona)

            ' Limpiar campos
            txtDNIInvitado.Text = ""
            txtNombreInvitado.Text = ""
            txtApellidoInvitado.Text = ""

            ActualizarGrillaPersonas()
            ActualizarContadorInvitados()

            MostrarMensaje(persona.TipoPersonaDescripcion & " agregado correctamente.", "success")

        Catch ex As Exception
            MostrarMensaje("Error al agregar invitado/externo: " & ex.Message, "danger")
        End Try
    End Sub

    Protected Sub lnkEliminarPersona_Click(sender As Object, e As EventArgs)
        Try
            Dim lnk As LinkButton = CType(sender, LinkButton)
            Dim index As Integer = Integer.Parse(lnk.CommandArgument)

            If index >= 0 AndAlso index < ListaPersonas.Count Then
                Dim persona = ListaPersonas(index)

                ' Si es el afiliado principal, limpiar todo
                If persona.TipoPersona = TipoPersonaEnum.Afiliado Then
                    ListaPersonas.Clear()
                    IdAfiliadoPrincipal = 0
                    OcultarPaneles()
                    MostrarMensaje("Afiliado eliminado. Debe agregar un nuevo afiliado.", "info")
                Else
                    ListaPersonas.RemoveAt(index)
                    ActualizarContadorInvitados()
                    MostrarMensaje("Persona eliminada.", "info")
                End If

                ActualizarGrillaPersonas()
            End If

        Catch ex As Exception
            MostrarMensaje("Error al eliminar persona: " & ex.Message, "danger")
        End Try
    End Sub

    Private Sub ActualizarContadorInvitados()
        Dim cantidad As Integer = ListaPersonas.Count(Function(p) p.TipoPersona = TipoPersonaEnum.Invitado)
        lblCantidadInvitados.Text = cantidad.ToString()
    End Sub

#End Region

#Region "Motivo y Tarifa"

    Protected Sub rblMotivo_SelectedIndexChanged(sender As Object, e As EventArgs)
        If String.IsNullOrEmpty(rblMotivo.SelectedValue) Then
            pnlTarifaInfo.Visible = False
            Return
        End If

        Try
            Dim idMotivo As Integer = Integer.Parse(rblMotivo.SelectedValue)
            Dim tarifa As Tarifa = CatalogosDAL.ObtenerTarifaVigente(idMotivo)

            If tarifa IsNot Nothing Then
                lblTarifaVigente.Text = String.Format("$ {0:N2}", tarifa.Monto)
                hfIdTarifa.Value = tarifa.IdTarifa.ToString()
                pnlTarifaInfo.Visible = True

                ' Actualizar montos en la lista de personas
                For Each persona In ListaPersonas
                    persona.IdMotivo = idMotivo
                    persona.MotivoDescripcion = rblMotivo.SelectedItem.Text
                    persona.IdTarifa = tarifa.IdTarifa
                    persona.Monto = tarifa.Monto
                Next

                ActualizarResumen()
            Else
                lblTarifaVigente.Text = "No hay tarifa vigente para este motivo"
                hfIdTarifa.Value = ""
                pnlTarifaInfo.Visible = True
            End If

        Catch ex As Exception
            MostrarMensaje("Error al obtener tarifa: " & ex.Message, "danger")
        End Try
    End Sub

#End Region

#Region "Medio de Pago"

    Protected Sub rblMedioPago_SelectedIndexChanged(sender As Object, e As EventArgs)
        Dim esDebito As Boolean = rblMedioPago.SelectedValue = "2"

        pnlTarjetas.Visible = esDebito
        pnlCupon.Visible = esDebito
        rfvNroCupon.Enabled = esDebito

        If Not esDebito Then
            rblTarjeta.ClearSelection()
            txtNroCupon.Text = ""
        End If
    End Sub

#End Region

#Region "Guardar Transaccion"

    Protected Sub btnGuardar_Click(sender As Object, e As EventArgs)
        ' Validaciones
        If ListaPersonas.Count = 0 Then
            MostrarMensaje("Debe agregar al menos una persona.", "warning")
            Return
        End If

        If String.IsNullOrEmpty(rblMotivo.SelectedValue) Then
            MostrarMensaje("Seleccione un motivo de pago.", "warning")
            Return
        End If

        If String.IsNullOrEmpty(rblMedioPago.SelectedValue) Then
            MostrarMensaje("Seleccione un medio de pago.", "warning")
            Return
        End If

        If String.IsNullOrEmpty(hfIdTarifa.Value) Then
            MostrarMensaje("No hay tarifa vigente para el motivo seleccionado.", "warning")
            Return
        End If

        ' Validar debito
        Dim esDebito As Boolean = rblMedioPago.SelectedValue = "2"
        If esDebito Then
            If String.IsNullOrEmpty(rblTarjeta.SelectedValue) Then
                MostrarMensaje("Seleccione una tarjeta de debito.", "warning")
                Return
            End If

            If String.IsNullOrEmpty(txtNroCupon.Text.Trim()) Then
                MostrarMensaje("Ingrese el numero de cupon.", "warning")
                Return
            End If
        End If

        Try
            ' Determinar id_medio segun tarjeta seleccionada
            Dim idMedio As Integer = 1 ' Efectivo por defecto
            If esDebito Then
                ' id_medio: 2=Visa, 3=Maestro, 4=Cabal
                idMedio = Integer.Parse(rblTarjeta.SelectedValue) + 1
            End If

            ' Crear transaccion
            Dim transaccion As New Transaccion()
            transaccion.Fecha = DateTime.Now
            transaccion.NroCupon = If(esDebito, txtNroCupon.Text.Trim(), Nothing)
            transaccion.Observaciones = txtObservaciones.Text.Trim()

            ' Agregar lineas
            For Each persona In ListaPersonas
                Dim linea As New LineaTransaccion()
                linea.IdPersona = persona.IdPersona
                linea.TipoPersona = persona.TipoPersona
                linea.NombreCompleto = persona.NombreCompleto
                linea.DNI = persona.DNI
                linea.IdMotivo = Integer.Parse(rblMotivo.SelectedValue)
                linea.IdMedio = idMedio
                linea.IdTarifa = Integer.Parse(hfIdTarifa.Value)
                linea.Monto = persona.Monto

                transaccion.Lineas.Add(linea)
            Next

            ' Guardar
            Dim nroTransaccion As Integer = TransaccionesDAL.GuardarTransaccion(transaccion, "WebUser")

            ' Mostrar confirmacion
            lblNroTransaccion.Text = nroTransaccion.ToString()
            OcultarTodosPaneles()
            pnlConfirmacion.Visible = True

        Catch ex As Exception
            MostrarMensaje("Error al guardar transaccion: " & ex.Message, "danger")
        End Try
    End Sub

#End Region

#Region "Botones de Accion"

    Protected Sub btnCancelar_Click(sender As Object, e As EventArgs)
        LimpiarFormulario()
    End Sub

    Protected Sub btnNuevaTransaccion_Click(sender As Object, e As EventArgs)
        LimpiarFormulario()
    End Sub

    Protected Sub btnLimpiar_Click(sender As Object, e As EventArgs)
        txtBuscarAfiliado.Text = ""
        pnlAfiliado.Visible = False
    End Sub

#End Region

#Region "Metodos Auxiliares"

    Private Sub LimpiarFormulario()
        ListaPersonas = New List(Of PersonaTransaccion)
        IdAfiliadoPrincipal = 0

        txtBuscarAfiliado.Text = ""
        txtDNIInvitado.Text = ""
        txtNombreInvitado.Text = ""
        txtApellidoInvitado.Text = ""
        txtNroCupon.Text = ""
        txtObservaciones.Text = ""

        rblMotivo.ClearSelection()
        rblMedioPago.ClearSelection()
        rblTarjeta.ClearSelection()

        OcultarTodosPaneles()
        pnlMensaje.Visible = False
    End Sub

    Private Sub MostrarPaneles()
        pnlInvitados.Visible = True
        pnlPersonas.Visible = True
        pnlMotivo.Visible = True
        pnlMedioPago.Visible = True
        pnlObservaciones.Visible = True
        pnlResumen.Visible = True
    End Sub

    Private Sub OcultarPaneles()
        pnlInvitados.Visible = False
        pnlPersonas.Visible = False
        pnlMotivo.Visible = False
        pnlMedioPago.Visible = False
        pnlObservaciones.Visible = False
        pnlResumen.Visible = False
        pnlTarifaInfo.Visible = False
        pnlTarjetas.Visible = False
        pnlCupon.Visible = False
    End Sub

    Private Sub OcultarTodosPaneles()
        pnlAfiliado.Visible = False
        OcultarPaneles()
        pnlConfirmacion.Visible = False
    End Sub

    Private Sub ActualizarGrillaPersonas()
        gvPersonas.DataSource = ListaPersonas
        gvPersonas.DataBind()
        pnlPersonas.Visible = ListaPersonas.Count > 0
    End Sub

    Private Sub ActualizarResumen()
        rptResumen.DataSource = ListaPersonas
        rptResumen.DataBind()

        Dim total As Decimal = ListaPersonas.Sum(Function(p) p.Monto)
        lblTotalPagar.Text = String.Format("$ {0:N2}", total)
    End Sub

    Private Sub MostrarMensaje(mensaje As String, tipo As String)
        pnlMensaje.CssClass = "alert alert-" & tipo
        lblMensaje.Text = mensaje
        pnlMensaje.Visible = True
    End Sub

#End Region

End Class
