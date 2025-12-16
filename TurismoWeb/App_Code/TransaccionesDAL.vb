Imports System.Data
Imports System.Data.SqlClient

''' <summary>
''' Enumeracion para tipos de persona
''' </summary>
Public Enum TipoPersonaEnum
    Afiliado = 1
    Invitado = 2
    Externo = 3
End Enum

''' <summary>
''' Clase para representar una linea de transaccion
''' </summary>
Public Class LineaTransaccion
    Public Property IdPersona As Integer
    Public Property TipoPersona As TipoPersonaEnum
    Public Property NombreCompleto As String
    Public Property DNI As String
    Public Property IdMotivo As Integer
    Public Property MotivoDescripcion As String
    Public Property IdMedio As Integer
    Public Property MedioDescripcion As String
    Public Property IdTarifa As Integer
    Public Property Monto As Decimal
End Class

''' <summary>
''' Clase para representar una transaccion completa
''' </summary>
Public Class Transaccion
    Public Property IdTransaccion As Integer
    Public Property Fecha As DateTime
    Public Property NroCupon As String
    Public Property Observaciones As String
    Public Property Lineas As New List(Of LineaTransaccion)

    Public ReadOnly Property Total As Decimal
        Get
            Return Lineas.Sum(Function(l) l.Monto)
        End Get
    End Property
End Class

''' <summary>
''' Data Access Layer para Transacciones
''' </summary>
Public Class TransaccionesDAL

    ''' <summary>
    ''' Obtiene un nuevo numero de transaccion
    ''' </summary>
    Public Shared Function ObtenerNuevoNumeroTransaccion() As Integer
        Try
            Dim outputParam As New SqlParameter("@NuevoNumero", SqlDbType.Int)
            outputParam.Direction = ParameterDirection.Output

            Dim params As SqlParameter() = {outputParam}

            Dim nuevoNumero As Integer = Convert.ToInt32(DatabaseHelper.ExecuteWithOutputParameter(
                DatabaseHelper.TurismoConnectionString,
                "sp_ObtenerNuevoNumeroTransaccion",
                "@NuevoNumero",
                params))

            Return nuevoNumero

        Catch ex As Exception
            Throw New Exception("Error al obtener numero de transaccion: " & ex.Message, ex)
        End Try
    End Function

    ''' <summary>
    ''' Guarda una transaccion completa con todas sus lineas
    ''' </summary>
    Public Shared Function GuardarTransaccion(transaccion As Transaccion, usuario As String) As Integer
        Dim idTransaccion As Integer = ObtenerNuevoNumeroTransaccion()

        Try
            Using conn As New SqlConnection(DatabaseHelper.TurismoConnectionString)
                conn.Open()

                Using trans As SqlTransaction = conn.BeginTransaction()
                    Try
                        For Each linea As LineaTransaccion In transaccion.Lineas
                            Using cmd As New SqlCommand("sp_InsertarTransaccion", conn, trans)
                                cmd.CommandType = CommandType.StoredProcedure

                                cmd.Parameters.AddWithValue("@IdTransaccion", idTransaccion)
                                cmd.Parameters.AddWithValue("@IdPersona", linea.IdPersona)
                                cmd.Parameters.AddWithValue("@TipoPersona", CInt(linea.TipoPersona))
                                cmd.Parameters.AddWithValue("@IdMotivo", linea.IdMotivo)
                                cmd.Parameters.AddWithValue("@IdMedio", linea.IdMedio)

                                If String.IsNullOrEmpty(transaccion.NroCupon) Then
                                    cmd.Parameters.AddWithValue("@NroCupon", DBNull.Value)
                                Else
                                    cmd.Parameters.AddWithValue("@NroCupon", transaccion.NroCupon)
                                End If

                                cmd.Parameters.AddWithValue("@IdTarifa", linea.IdTarifa)
                                cmd.Parameters.AddWithValue("@Fecha", transaccion.Fecha)

                                If String.IsNullOrEmpty(transaccion.Observaciones) Then
                                    cmd.Parameters.AddWithValue("@Observa", DBNull.Value)
                                Else
                                    cmd.Parameters.AddWithValue("@Observa", transaccion.Observaciones)
                                End If

                                cmd.Parameters.AddWithValue("@Usuario", usuario)

                                cmd.ExecuteNonQuery()
                            End Using
                        Next

                        trans.Commit()

                    Catch ex As Exception
                        trans.Rollback()
                        Throw
                    End Try
                End Using
            End Using

        Catch ex As Exception
            Throw New Exception("Error al guardar transaccion: " & ex.Message, ex)
        End Try

        Return idTransaccion
    End Function

    ''' <summary>
    ''' Valida si se puede agregar un invitado mas para el afiliado
    ''' </summary>
    Public Shared Function PuedeAgregarInvitado(idAfiliado As Integer, invitadosActuales As Integer) As Boolean
        Dim maxInvitados As Integer = DatabaseHelper.MaxInvitadosPorAfiliado
        Dim invitadosRegistrados As Integer = AfiliadosDAL.ContarInvitadosPorAfiliado(idAfiliado, DateTime.Today)

        Return (invitadosActuales + invitadosRegistrados) < maxInvitados
    End Function

    ''' <summary>
    ''' Determina el tipo de persona segun la cantidad de invitados
    ''' </summary>
    Public Shared Function DeterminarTipoPersona(idAfiliado As Integer, invitadosActuales As Integer) As TipoPersonaEnum
        If PuedeAgregarInvitado(idAfiliado, invitadosActuales) Then
            Return TipoPersonaEnum.Invitado
        Else
            Return TipoPersonaEnum.Externo
        End If
    End Function

End Class
