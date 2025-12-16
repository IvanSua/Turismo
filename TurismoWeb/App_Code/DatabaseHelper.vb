Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration

''' <summary>
''' Clase auxiliar para conexiones a base de datos
''' </summary>
Public Class DatabaseHelper

    ''' <summary>
    ''' Obtiene la cadena de conexion para la base de datos de Turismo
    ''' </summary>
    Public Shared ReadOnly Property TurismoConnectionString As String
        Get
            Return ConfigurationManager.ConnectionStrings("TurismoConnection").ConnectionString
        End Get
    End Property

    ''' <summary>
    ''' Obtiene la cadena de conexion para la base de datos de Afiliados
    ''' </summary>
    Public Shared ReadOnly Property AfiliadosConnectionString As String
        Get
            Return ConfigurationManager.ConnectionStrings("AfiliadosConnection").ConnectionString
        End Get
    End Property

    ''' <summary>
    ''' Crea y abre una conexion a la base de datos de Turismo
    ''' </summary>
    Public Shared Function GetTurismoConnection() As SqlConnection
        Dim conn As New SqlConnection(TurismoConnectionString)
        conn.Open()
        Return conn
    End Function

    ''' <summary>
    ''' Crea y abre una conexion a la base de datos de Afiliados
    ''' </summary>
    Public Shared Function GetAfiliadosConnection() As SqlConnection
        Dim conn As New SqlConnection(AfiliadosConnectionString)
        conn.Open()
        Return conn
    End Function

    ''' <summary>
    ''' Ejecuta un stored procedure y retorna un DataTable
    ''' </summary>
    Public Shared Function ExecuteStoredProcedure(connectionString As String, storedProcedure As String, Optional parameters As SqlParameter() = Nothing) As DataTable
        Dim dt As New DataTable()

        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(storedProcedure, conn)
                cmd.CommandType = CommandType.StoredProcedure

                If parameters IsNot Nothing Then
                    cmd.Parameters.AddRange(parameters)
                End If

                conn.Open()
                Using adapter As New SqlDataAdapter(cmd)
                    adapter.Fill(dt)
                End Using
            End Using
        End Using

        Return dt
    End Function

    ''' <summary>
    ''' Ejecuta un stored procedure y retorna un valor escalar
    ''' </summary>
    Public Shared Function ExecuteScalar(connectionString As String, storedProcedure As String, Optional parameters As SqlParameter() = Nothing) As Object
        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(storedProcedure, conn)
                cmd.CommandType = CommandType.StoredProcedure

                If parameters IsNot Nothing Then
                    cmd.Parameters.AddRange(parameters)
                End If

                conn.Open()
                Return cmd.ExecuteScalar()
            End Using
        End Using
    End Function

    ''' <summary>
    ''' Ejecuta un stored procedure sin retorno
    ''' </summary>
    Public Shared Function ExecuteNonQuery(connectionString As String, storedProcedure As String, Optional parameters As SqlParameter() = Nothing) As Integer
        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(storedProcedure, conn)
                cmd.CommandType = CommandType.StoredProcedure

                If parameters IsNot Nothing Then
                    cmd.Parameters.AddRange(parameters)
                End If

                conn.Open()
                Return cmd.ExecuteNonQuery()
            End Using
        End Using
    End Function

    ''' <summary>
    ''' Ejecuta un stored procedure con parametro de salida
    ''' </summary>
    Public Shared Function ExecuteWithOutputParameter(connectionString As String, storedProcedure As String, outputParamName As String, parameters As SqlParameter()) As Object
        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(storedProcedure, conn)
                cmd.CommandType = CommandType.StoredProcedure

                If parameters IsNot Nothing Then
                    cmd.Parameters.AddRange(parameters)
                End If

                conn.Open()
                cmd.ExecuteNonQuery()

                Return cmd.Parameters(outputParamName).Value
            End Using
        End Using
    End Function

    ''' <summary>
    ''' Obtiene el maximo de invitados por afiliado desde la configuracion
    ''' </summary>
    Public Shared ReadOnly Property MaxInvitadosPorAfiliado As Integer
        Get
            Dim valor As String = ConfigurationManager.AppSettings("MaxInvitadosPorAfiliado")
            If String.IsNullOrEmpty(valor) Then Return 3
            Return Integer.Parse(valor)
        End Get
    End Property

End Class
