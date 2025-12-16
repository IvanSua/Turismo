Imports System.Data
Imports System.Data.SqlClient

''' <summary>
''' Clase para representar una linea de reporte de transacciones
''' </summary>
Public Class TransaccionReporte
    Public Property NroTransaccion As Integer
    Public Property TipoPersona As String
    Public Property NombreApellido As String
    Public Property MotivoPago As String
    Public Property MedioPago As String
    Public Property Importe As Decimal
    Public Property NroCupon As String
    Public Property Fecha As DateTime
    Public Property Observaciones As String
End Class

''' <summary>
''' Clase para representar un resumen por medio de pago
''' </summary>
Public Class ResumenMedioPago
    Public Property MedioPago As String
    Public Property CantidadTransacciones As Integer
    Public Property Subtotal As Decimal
End Class

''' <summary>
''' Data Access Layer para Reportes
''' </summary>
Public Class ReportesDAL

    ''' <summary>
    ''' Lista las transacciones por rango de fechas
    ''' </summary>
    Public Shared Function ListarTransaccionesPorFecha(fechaDesde As DateTime, fechaHasta As DateTime) As List(Of TransaccionReporte)
        Dim lista As New List(Of TransaccionReporte)

        Try
            Dim params As SqlParameter() = {
                New SqlParameter("@FechaDesde", fechaDesde.Date),
                New SqlParameter("@FechaHasta", fechaHasta.Date)
            }

            Dim dt As DataTable = DatabaseHelper.ExecuteStoredProcedure(
                DatabaseHelper.TurismoConnectionString,
                "sp_ListarTransaccionesPorFecha",
                params)

            For Each row As DataRow In dt.Rows
                Dim trans As New TransaccionReporte()
                trans.NroTransaccion = Convert.ToInt32(row("NroTransaccion"))
                trans.TipoPersona = row("TipoPersona").ToString()
                trans.NombreApellido = row("NombreApellido").ToString()
                trans.MotivoPago = row("MotivoPago").ToString()
                trans.MedioPago = row("MedioPago").ToString()
                trans.Importe = Convert.ToDecimal(row("Importe"))

                If Not IsDBNull(row("NroCupon")) Then
                    trans.NroCupon = row("NroCupon").ToString()
                End If

                trans.Fecha = Convert.ToDateTime(row("Fecha"))

                If Not IsDBNull(row("Observaciones")) Then
                    trans.Observaciones = row("Observaciones").ToString()
                End If

                lista.Add(trans)
            Next

        Catch ex As Exception
            Throw New Exception("Error al listar transacciones: " & ex.Message, ex)
        End Try

        Return lista
    End Function

    ''' <summary>
    ''' Obtiene el resumen de transacciones por medio de pago
    ''' </summary>
    Public Shared Function ObtenerResumenPorMedioPago(fechaDesde As DateTime, fechaHasta As DateTime) As List(Of ResumenMedioPago)
        Dim lista As New List(Of ResumenMedioPago)

        Try
            Dim params As SqlParameter() = {
                New SqlParameter("@FechaDesde", fechaDesde.Date),
                New SqlParameter("@FechaHasta", fechaHasta.Date)
            }

            Using conn As New SqlConnection(DatabaseHelper.TurismoConnectionString)
                Using cmd As New SqlCommand("sp_ResumenTransaccionesPorMedioPago", conn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddRange(params)

                    conn.Open()

                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        ' Primer resultset: resumen por medio de pago
                        While reader.Read()
                            Dim resumen As New ResumenMedioPago()
                            resumen.MedioPago = reader("MedioPago").ToString()
                            resumen.CantidadTransacciones = Convert.ToInt32(reader("CantidadTransacciones"))
                            resumen.Subtotal = Convert.ToDecimal(reader("Subtotal"))
                            lista.Add(resumen)
                        End While
                    End Using
                End Using
            End Using

        Catch ex As Exception
            Throw New Exception("Error al obtener resumen por medio de pago: " & ex.Message, ex)
        End Try

        Return lista
    End Function

    ''' <summary>
    ''' Obtiene el total general de transacciones
    ''' </summary>
    Public Shared Function ObtenerTotalGeneral(fechaDesde As DateTime, fechaHasta As DateTime) As Decimal
        Dim total As Decimal = 0

        Try
            Dim query As String = "
                SELECT ISNULL(SUM(tar.monto), 0) as TotalGeneral
                FROM Transacciones t
                INNER JOIN Tarifas tar ON t.id_tarifa = tar.id_tarifa
                WHERE CAST(t.fecha AS DATE) BETWEEN @FechaDesde AND @FechaHasta"

            Using conn As New SqlConnection(DatabaseHelper.TurismoConnectionString)
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@FechaDesde", fechaDesde.Date)
                    cmd.Parameters.AddWithValue("@FechaHasta", fechaHasta.Date)

                    conn.Open()
                    Dim result As Object = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                        total = Convert.ToDecimal(result)
                    End If
                End Using
            End Using

        Catch ex As Exception
            Throw New Exception("Error al obtener total general: " & ex.Message, ex)
        End Try

        Return total
    End Function

    ''' <summary>
    ''' Genera los datos para el reporte en formato DataTable (para exportar a PDF)
    ''' </summary>
    Public Shared Function GenerarDataTableReporte(fechaDesde As DateTime, fechaHasta As DateTime) As DataTable
        Dim dt As New DataTable("Transacciones")

        ' Definir columnas
        dt.Columns.Add("NroTransaccion", GetType(Integer))
        dt.Columns.Add("NombreApellido", GetType(String))
        dt.Columns.Add("MotivoPago", GetType(String))
        dt.Columns.Add("MedioPago", GetType(String))
        dt.Columns.Add("Importe", GetType(Decimal))
        dt.Columns.Add("NroCupon", GetType(String))

        Try
            Dim transacciones As List(Of TransaccionReporte) = ListarTransaccionesPorFecha(fechaDesde, fechaHasta)

            For Each trans As TransaccionReporte In transacciones
                Dim row As DataRow = dt.NewRow()
                row("NroTransaccion") = trans.NroTransaccion
                row("NombreApellido") = trans.NombreApellido
                row("MotivoPago") = trans.MotivoPago
                row("MedioPago") = trans.MedioPago
                row("Importe") = trans.Importe
                row("NroCupon") = If(String.IsNullOrEmpty(trans.NroCupon), "-", trans.NroCupon)
                dt.Rows.Add(row)
            Next

        Catch ex As Exception
            Throw New Exception("Error al generar DataTable de reporte: " & ex.Message, ex)
        End Try

        Return dt
    End Function

End Class
