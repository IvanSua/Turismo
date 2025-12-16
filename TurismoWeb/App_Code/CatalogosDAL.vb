Imports System.Data
Imports System.Data.SqlClient

''' <summary>
''' Clase para representar un Motivo de Pago
''' </summary>
Public Class Motivo
    Public Property IdMotivo As Integer
    Public Property Descripcion As String
    Public Property Activo As Boolean
End Class

''' <summary>
''' Clase para representar un Medio de Pago
''' </summary>
Public Class MedioPago
    Public Property IdMedio As Integer
    Public Property Descripcion As String
    Public Property IdTarjeta As Integer?
    Public Property DescripcionTarjeta As String
    Public Property Activo As Boolean

    Public ReadOnly Property DescripcionCompleta As String
        Get
            If String.IsNullOrEmpty(DescripcionTarjeta) Then
                Return Descripcion
            Else
                Return String.Format("{0} - {1}", Descripcion, DescripcionTarjeta)
            End If
        End Get
    End Property
End Class

''' <summary>
''' Clase para representar un Tipo de Tarjeta
''' </summary>
Public Class TipoTarjeta
    Public Property IdTarjeta As Integer
    Public Property Descripcion As String
End Class

''' <summary>
''' Clase para representar una Tarifa
''' </summary>
Public Class Tarifa
    Public Property IdTarifa As Integer
    Public Property IdMotivo As Integer
    Public Property MotivoDescripcion As String
    Public Property Monto As Decimal
    Public Property Desde As DateTime
    Public Property Hasta As DateTime
    Public Property Activo As Boolean
End Class

''' <summary>
''' Data Access Layer para Catalogos (Motivos, Medios de Pago, Tarifas, etc.)
''' </summary>
Public Class CatalogosDAL

#Region "Motivos"

    ''' <summary>
    ''' Lista todos los motivos activos
    ''' </summary>
    Public Shared Function ListarMotivos() As List(Of Motivo)
        Dim lista As New List(Of Motivo)

        Try
            Dim dt As DataTable = DatabaseHelper.ExecuteStoredProcedure(
                DatabaseHelper.TurismoConnectionString,
                "sp_ListarMotivos")

            For Each row As DataRow In dt.Rows
                Dim motivo As New Motivo()
                motivo.IdMotivo = Convert.ToInt32(row("id_motivo"))
                motivo.Descripcion = row("descripcion").ToString()
                motivo.Activo = True
                lista.Add(motivo)
            Next

        Catch ex As Exception
            Throw New Exception("Error al listar motivos: " & ex.Message, ex)
        End Try

        Return lista
    End Function

    ''' <summary>
    ''' Lista todos los motivos (activos e inactivos) para ABM
    ''' </summary>
    Public Shared Function ListarMotivosCompleto() As List(Of Motivo)
        Dim lista As New List(Of Motivo)

        Try
            Dim dt As DataTable = DatabaseHelper.ExecuteStoredProcedure(
                DatabaseHelper.TurismoConnectionString,
                "sp_ListarMotivosCompleto")

            For Each row As DataRow In dt.Rows
                Dim motivo As New Motivo()
                motivo.IdMotivo = Convert.ToInt32(row("id_motivo"))
                motivo.Descripcion = row("descripcion").ToString()
                motivo.Activo = Convert.ToBoolean(row("activo"))
                lista.Add(motivo)
            Next

        Catch ex As Exception
            Throw New Exception("Error al listar motivos: " & ex.Message, ex)
        End Try

        Return lista
    End Function

    ''' <summary>
    ''' Inserta un nuevo motivo
    ''' </summary>
    Public Shared Function InsertarMotivo(descripcion As String) As Integer
        Try
            Dim params As SqlParameter() = {
                New SqlParameter("@Descripcion", descripcion)
            }

            Dim result As Object = DatabaseHelper.ExecuteScalar(
                DatabaseHelper.TurismoConnectionString,
                "sp_InsertarMotivo",
                params)

            Return Convert.ToInt32(result)

        Catch ex As Exception
            Throw New Exception("Error al insertar motivo: " & ex.Message, ex)
        End Try
    End Function

    ''' <summary>
    ''' Actualiza un motivo existente
    ''' </summary>
    Public Shared Sub ActualizarMotivo(idMotivo As Integer, descripcion As String, activo As Boolean)
        Try
            Dim params As SqlParameter() = {
                New SqlParameter("@IdMotivo", idMotivo),
                New SqlParameter("@Descripcion", descripcion),
                New SqlParameter("@Activo", activo)
            }

            DatabaseHelper.ExecuteNonQuery(
                DatabaseHelper.TurismoConnectionString,
                "sp_ActualizarMotivo",
                params)

        Catch ex As Exception
            Throw New Exception("Error al actualizar motivo: " & ex.Message, ex)
        End Try
    End Sub

    ''' <summary>
    ''' Elimina (baja logica) un motivo
    ''' </summary>
    Public Shared Sub EliminarMotivo(idMotivo As Integer)
        Try
            Dim params As SqlParameter() = {
                New SqlParameter("@IdMotivo", idMotivo)
            }

            DatabaseHelper.ExecuteNonQuery(
                DatabaseHelper.TurismoConnectionString,
                "sp_EliminarMotivo",
                params)

        Catch ex As Exception
            Throw New Exception("Error al eliminar motivo: " & ex.Message, ex)
        End Try
    End Sub

#End Region

#Region "Medios de Pago"

    ''' <summary>
    ''' Lista todos los medios de pago activos
    ''' </summary>
    Public Shared Function ListarMediosPago() As List(Of MedioPago)
        Dim lista As New List(Of MedioPago)

        Try
            Dim dt As DataTable = DatabaseHelper.ExecuteStoredProcedure(
                DatabaseHelper.TurismoConnectionString,
                "sp_ListarMediosPago")

            For Each row As DataRow In dt.Rows
                Dim medio As New MedioPago()
                medio.IdMedio = Convert.ToInt32(row("id_medio"))
                medio.Descripcion = row("descripcion").ToString()

                If Not IsDBNull(row("id_tarjeta")) Then
                    medio.IdTarjeta = Convert.ToInt32(row("id_tarjeta"))
                End If

                If Not IsDBNull(row("descripcion_tarjeta")) Then
                    medio.DescripcionTarjeta = row("descripcion_tarjeta").ToString()
                End If

                medio.Activo = True
                lista.Add(medio)
            Next

        Catch ex As Exception
            Throw New Exception("Error al listar medios de pago: " & ex.Message, ex)
        End Try

        Return lista
    End Function

    ''' <summary>
    ''' Lista todos los medios de pago (activos e inactivos) para ABM
    ''' </summary>
    Public Shared Function ListarMediosPagoCompleto() As List(Of MedioPago)
        Dim lista As New List(Of MedioPago)

        Try
            Dim dt As DataTable = DatabaseHelper.ExecuteStoredProcedure(
                DatabaseHelper.TurismoConnectionString,
                "sp_ListarMediosPagoCompleto")

            For Each row As DataRow In dt.Rows
                Dim medio As New MedioPago()
                medio.IdMedio = Convert.ToInt32(row("id_medio"))
                medio.Descripcion = row("descripcion").ToString()

                If Not IsDBNull(row("id_tarjeta")) Then
                    medio.IdTarjeta = Convert.ToInt32(row("id_tarjeta"))
                End If

                If Not IsDBNull(row("descripcion_tarjeta")) Then
                    medio.DescripcionTarjeta = row("descripcion_tarjeta").ToString()
                End If

                medio.Activo = Convert.ToBoolean(row("activo"))
                lista.Add(medio)
            Next

        Catch ex As Exception
            Throw New Exception("Error al listar medios de pago: " & ex.Message, ex)
        End Try

        Return lista
    End Function

    ''' <summary>
    ''' Inserta un nuevo medio de pago
    ''' </summary>
    Public Shared Function InsertarMedioPago(descripcion As String, idTarjeta As Integer?) As Integer
        Try
            Dim params As SqlParameter() = {
                New SqlParameter("@Descripcion", descripcion),
                New SqlParameter("@IdTarjeta", If(idTarjeta.HasValue, CObj(idTarjeta.Value), DBNull.Value))
            }

            Dim result As Object = DatabaseHelper.ExecuteScalar(
                DatabaseHelper.TurismoConnectionString,
                "sp_InsertarMedioPago",
                params)

            Return Convert.ToInt32(result)

        Catch ex As Exception
            Throw New Exception("Error al insertar medio de pago: " & ex.Message, ex)
        End Try
    End Function

    ''' <summary>
    ''' Actualiza un medio de pago existente
    ''' </summary>
    Public Shared Sub ActualizarMedioPago(idMedio As Integer, descripcion As String, idTarjeta As Integer?, activo As Boolean)
        Try
            Dim params As SqlParameter() = {
                New SqlParameter("@IdMedio", idMedio),
                New SqlParameter("@Descripcion", descripcion),
                New SqlParameter("@IdTarjeta", If(idTarjeta.HasValue, CObj(idTarjeta.Value), DBNull.Value)),
                New SqlParameter("@Activo", activo)
            }

            DatabaseHelper.ExecuteNonQuery(
                DatabaseHelper.TurismoConnectionString,
                "sp_ActualizarMedioPago",
                params)

        Catch ex As Exception
            Throw New Exception("Error al actualizar medio de pago: " & ex.Message, ex)
        End Try
    End Sub

    ''' <summary>
    ''' Elimina (baja logica) un medio de pago
    ''' </summary>
    Public Shared Sub EliminarMedioPago(idMedio As Integer)
        Try
            Dim params As SqlParameter() = {
                New SqlParameter("@IdMedio", idMedio)
            }

            DatabaseHelper.ExecuteNonQuery(
                DatabaseHelper.TurismoConnectionString,
                "sp_EliminarMedioPago",
                params)

        Catch ex As Exception
            Throw New Exception("Error al eliminar medio de pago: " & ex.Message, ex)
        End Try
    End Sub

#End Region

#Region "Tipos de Tarjeta"

    ''' <summary>
    ''' Lista todos los tipos de tarjeta
    ''' </summary>
    Public Shared Function ListarTiposTarjeta() As List(Of TipoTarjeta)
        Dim lista As New List(Of TipoTarjeta)

        Try
            Dim dt As DataTable = DatabaseHelper.ExecuteStoredProcedure(
                DatabaseHelper.TurismoConnectionString,
                "sp_ListarTiposTarjeta")

            For Each row As DataRow In dt.Rows
                Dim tipo As New TipoTarjeta()
                tipo.IdTarjeta = Convert.ToInt32(row("id_tarjeta"))
                tipo.Descripcion = row("descripcion").ToString()
                lista.Add(tipo)
            Next

        Catch ex As Exception
            Throw New Exception("Error al listar tipos de tarjeta: " & ex.Message, ex)
        End Try

        Return lista
    End Function

#End Region

#Region "Tarifas"

    ''' <summary>
    ''' Lista todas las tarifas
    ''' </summary>
    Public Shared Function ListarTarifas() As List(Of Tarifa)
        Dim lista As New List(Of Tarifa)

        Try
            Dim dt As DataTable = DatabaseHelper.ExecuteStoredProcedure(
                DatabaseHelper.TurismoConnectionString,
                "sp_ListarTarifas")

            For Each row As DataRow In dt.Rows
                Dim tarifa As New Tarifa()
                tarifa.IdTarifa = Convert.ToInt32(row("id_tarifa"))
                tarifa.IdMotivo = Convert.ToInt32(row("id_motivo"))
                tarifa.MotivoDescripcion = row("motivo_descripcion").ToString()
                tarifa.Monto = Convert.ToDecimal(row("monto"))
                tarifa.Desde = Convert.ToDateTime(row("desde"))
                tarifa.Hasta = Convert.ToDateTime(row("hasta"))
                tarifa.Activo = Convert.ToBoolean(row("activo"))
                lista.Add(tarifa)
            Next

        Catch ex As Exception
            Throw New Exception("Error al listar tarifas: " & ex.Message, ex)
        End Try

        Return lista
    End Function

    ''' <summary>
    ''' Obtiene la tarifa vigente para un motivo
    ''' </summary>
    Public Shared Function ObtenerTarifaVigente(idMotivo As Integer, Optional fecha As DateTime? = Nothing) As Tarifa
        Dim tarifa As Tarifa = Nothing

        Try
            Dim params As SqlParameter() = {
                New SqlParameter("@IdMotivo", idMotivo),
                New SqlParameter("@Fecha", If(fecha.HasValue, CObj(fecha.Value), DBNull.Value))
            }

            Dim dt As DataTable = DatabaseHelper.ExecuteStoredProcedure(
                DatabaseHelper.TurismoConnectionString,
                "sp_ObtenerTarifaVigente",
                params)

            If dt.Rows.Count > 0 Then
                Dim row As DataRow = dt.Rows(0)
                tarifa = New Tarifa()
                tarifa.IdTarifa = Convert.ToInt32(row("id_tarifa"))
                tarifa.IdMotivo = Convert.ToInt32(row("id_motivo"))
                tarifa.Monto = Convert.ToDecimal(row("monto"))
                tarifa.Desde = Convert.ToDateTime(row("desde"))
                tarifa.Hasta = Convert.ToDateTime(row("hasta"))
            End If

        Catch ex As Exception
            Throw New Exception("Error al obtener tarifa vigente: " & ex.Message, ex)
        End Try

        Return tarifa
    End Function

    ''' <summary>
    ''' Inserta una nueva tarifa
    ''' </summary>
    Public Shared Function InsertarTarifa(idMotivo As Integer, monto As Decimal, desde As DateTime, hasta As DateTime) As Integer
        Try
            Dim params As SqlParameter() = {
                New SqlParameter("@IdMotivo", idMotivo),
                New SqlParameter("@Monto", monto),
                New SqlParameter("@Desde", desde),
                New SqlParameter("@Hasta", hasta)
            }

            Dim result As Object = DatabaseHelper.ExecuteScalar(
                DatabaseHelper.TurismoConnectionString,
                "sp_InsertarTarifa",
                params)

            Return Convert.ToInt32(result)

        Catch ex As Exception
            Throw New Exception("Error al insertar tarifa: " & ex.Message, ex)
        End Try
    End Function

    ''' <summary>
    ''' Actualiza una tarifa existente
    ''' </summary>
    Public Shared Sub ActualizarTarifa(idTarifa As Integer, idMotivo As Integer, monto As Decimal, desde As DateTime, hasta As DateTime, activo As Boolean)
        Try
            Dim params As SqlParameter() = {
                New SqlParameter("@IdTarifa", idTarifa),
                New SqlParameter("@IdMotivo", idMotivo),
                New SqlParameter("@Monto", monto),
                New SqlParameter("@Desde", desde),
                New SqlParameter("@Hasta", hasta),
                New SqlParameter("@Activo", activo)
            }

            DatabaseHelper.ExecuteNonQuery(
                DatabaseHelper.TurismoConnectionString,
                "sp_ActualizarTarifa",
                params)

        Catch ex As Exception
            Throw New Exception("Error al actualizar tarifa: " & ex.Message, ex)
        End Try
    End Sub

    ''' <summary>
    ''' Elimina (baja logica) una tarifa
    ''' </summary>
    Public Shared Sub EliminarTarifa(idTarifa As Integer)
        Try
            Dim params As SqlParameter() = {
                New SqlParameter("@IdTarifa", idTarifa)
            }

            DatabaseHelper.ExecuteNonQuery(
                DatabaseHelper.TurismoConnectionString,
                "sp_EliminarTarifa",
                params)

        Catch ex As Exception
            Throw New Exception("Error al eliminar tarifa: " & ex.Message, ex)
        End Try
    End Sub

#End Region

End Class
