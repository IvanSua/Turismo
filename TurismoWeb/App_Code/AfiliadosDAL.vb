Imports System.Data
Imports System.Data.SqlClient

''' <summary>
''' Clase para representar un Afiliado
''' </summary>
Public Class Afiliado
    Public Property IdAfiliado As Integer
    Public Property NumeroAfiliado As String
    Public Property DNI As String
    Public Property Nombre As String
    Public Property Apellido As String
    Public Property FechaBaja As DateTime?
    Public Property EstaDeBaja As Boolean

    Public ReadOnly Property NombreCompleto As String
        Get
            Return String.Format("{0} {1}", Apellido, Nombre).Trim()
        End Get
    End Property
End Class

''' <summary>
''' Clase para representar un Externo/Invitado
''' </summary>
Public Class Externo
    Public Property IdExterno As Integer
    Public Property DNI As String
    Public Property Nombre As String
    Public Property Apellido As String
    Public Property FechaRegistro As DateTime

    Public ReadOnly Property NombreCompleto As String
        Get
            Return String.Format("{0} {1}", Apellido, Nombre).Trim()
        End Get
    End Property
End Class

''' <summary>
''' Data Access Layer para Afiliados y Externos
''' </summary>
Public Class AfiliadosDAL

    ''' <summary>
    ''' Busca un afiliado por DNI o numero de afiliado
    ''' </summary>
    Public Shared Function BuscarAfiliado(criterio As String) As Afiliado
        ' Nota: Este metodo debe conectarse a AFILIADOS.dbo.Afil_Samaeafi
        ' La implementacion depende de la estructura real de esa tabla

        Dim afiliado As Afiliado = Nothing

        Try
            Dim params As SqlParameter() = {
                New SqlParameter("@Criterio", criterio)
            }

            Dim dt As DataTable = DatabaseHelper.ExecuteStoredProcedure(
                DatabaseHelper.TurismoConnectionString,
                "sp_BuscarAfiliado",
                params)

            If dt.Rows.Count > 0 Then
                Dim row As DataRow = dt.Rows(0)
                afiliado = New Afiliado()
                afiliado.IdAfiliado = Convert.ToInt32(row("id_afiliado"))
                afiliado.NumeroAfiliado = row("numero_afiliado").ToString()
                afiliado.DNI = row("dni").ToString()
                afiliado.Nombre = row("nombre").ToString()
                afiliado.Apellido = row("apellido").ToString()

                If Not IsDBNull(row("fecha_baja")) Then
                    afiliado.FechaBaja = Convert.ToDateTime(row("fecha_baja"))
                End If

                afiliado.EstaDeBaja = Convert.ToBoolean(row("esta_baja"))
            End If

        Catch ex As Exception
            Throw New Exception("Error al buscar afiliado: " & ex.Message, ex)
        End Try

        Return afiliado
    End Function

    ''' <summary>
    ''' Busca un afiliado directamente en la tabla de Afiliados (AFILIADOS.dbo.Afil_Samaeafi)
    ''' </summary>
    Public Shared Function BuscarAfiliadoDirecto(criterio As String) As Afiliado
        Dim afiliado As Afiliado = Nothing

        Try
            ' Consulta directa a la tabla de afiliados
            ' NOTA: Ajustar nombres de campos segun estructura real de Afil_Samaeafi
            Dim query As String = "
                SELECT TOP 1
                    a.id_afiliado,
                    ISNULL(a.numero_afiliado, '') as numero_afiliado,
                    ISNULL(a.dni, '') as dni,
                    ISNULL(a.nombre, '') as nombre,
                    ISNULL(a.apellido, '') as apellido,
                    a.fecha_baja,
                    CASE WHEN a.fecha_baja IS NOT NULL THEN 1 ELSE 0 END as esta_baja
                FROM Afil_Samaeafi a
                WHERE a.dni = @Criterio OR a.numero_afiliado = @Criterio"

            Using conn As New SqlConnection(DatabaseHelper.AfiliadosConnectionString)
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Criterio", criterio)
                    conn.Open()

                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            afiliado = New Afiliado()
                            afiliado.IdAfiliado = reader.GetInt32(0)
                            afiliado.NumeroAfiliado = reader.GetString(1)
                            afiliado.DNI = reader.GetString(2)
                            afiliado.Nombre = reader.GetString(3)
                            afiliado.Apellido = reader.GetString(4)

                            If Not reader.IsDBNull(5) Then
                                afiliado.FechaBaja = reader.GetDateTime(5)
                            End If

                            afiliado.EstaDeBaja = reader.GetBoolean(6)
                        End If
                    End Using
                End Using
            End Using

        Catch ex As Exception
            Throw New Exception("Error al buscar afiliado en base de Afiliados: " & ex.Message, ex)
        End Try

        Return afiliado
    End Function

    ''' <summary>
    ''' Inserta o actualiza un externo/invitado
    ''' </summary>
    Public Shared Function InsertarExterno(dni As String, nombre As String, apellido As String) As Integer
        Dim idExterno As Integer = 0

        Try
            Dim outputParam As New SqlParameter("@IdExterno", SqlDbType.Int)
            outputParam.Direction = ParameterDirection.Output

            Dim params As SqlParameter() = {
                New SqlParameter("@DNI", dni),
                New SqlParameter("@Nombre", nombre),
                New SqlParameter("@Apellido", apellido),
                outputParam
            }

            idExterno = Convert.ToInt32(DatabaseHelper.ExecuteWithOutputParameter(
                DatabaseHelper.TurismoConnectionString,
                "sp_InsertarExterno",
                "@IdExterno",
                params))

        Catch ex As Exception
            Throw New Exception("Error al insertar externo: " & ex.Message, ex)
        End Try

        Return idExterno
    End Function

    ''' <summary>
    ''' Busca un externo por DNI
    ''' </summary>
    Public Shared Function BuscarExternoPorDNI(dni As String) As Externo
        Dim externo As Externo = Nothing

        Try
            Dim query As String = "SELECT id_externo, dni, nombre, apellido, fecha_registro FROM Externos WHERE dni = @DNI AND activo = 1"

            Using conn As New SqlConnection(DatabaseHelper.TurismoConnectionString)
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@DNI", dni)
                    conn.Open()

                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            externo = New Externo()
                            externo.IdExterno = reader.GetInt32(0)
                            externo.DNI = reader.GetString(1)
                            externo.Nombre = reader.GetString(2)
                            externo.Apellido = reader.GetString(3)
                            externo.FechaRegistro = reader.GetDateTime(4)
                        End If
                    End Using
                End Using
            End Using

        Catch ex As Exception
            Throw New Exception("Error al buscar externo: " & ex.Message, ex)
        End Try

        Return externo
    End Function

    ''' <summary>
    ''' Cuenta los invitados registrados para un afiliado en una fecha
    ''' </summary>
    Public Shared Function ContarInvitadosPorAfiliado(idAfiliado As Integer, fecha As DateTime) As Integer
        Dim cantidad As Integer = 0

        Try
            Dim params As SqlParameter() = {
                New SqlParameter("@IdAfiliado", idAfiliado),
                New SqlParameter("@Fecha", fecha.Date)
            }

            Dim dt As DataTable = DatabaseHelper.ExecuteStoredProcedure(
                DatabaseHelper.TurismoConnectionString,
                "sp_ContarInvitadosPorAfiliado",
                params)

            If dt.Rows.Count > 0 Then
                cantidad = Convert.ToInt32(dt.Rows(0)("CantidadInvitados"))
            End If

        Catch ex As Exception
            Throw New Exception("Error al contar invitados: " & ex.Message, ex)
        End Try

        Return cantidad
    End Function

End Class
