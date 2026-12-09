Imports System.Data
Imports System.Data.SqlClient
Imports System.Threading.Tasks
Imports Dapper

Public Class CDapper
    Private Property DCon As New SqlConnection(Configuration.ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString())
    Public Function DynamicParamQuery(Of T As Class)(ByVal query As String, ByVal Optional param As DynamicParameters = Nothing, ByVal Optional ConTimeOut As Integer = 30000, ByVal Optional isStoredProcedure As Boolean = True) As (List(Of T), String)
        Try
            ConTimeOut = IIf(ConTimeOut <= 0, 30000, ConTimeOut)
            If DCon.State = ConnectionState.Open Then
            Else
                DCon.Open()
            End If
            Dim _a = DCon.Query(Of T)(sql:=query, param:=param, commandTimeout:=ConTimeOut, commandType:=If(isStoredProcedure, CommandType.StoredProcedure, CommandType.Text))
            Return (_a.ToList(), String.Empty)
        Catch ex As Exception
            Return (Nothing, ex.Message)
        Finally
            DCon.Close()
        End Try
    End Function

    Public Async Function DynamicParamQueryAsync(Of T As Class)(ByVal query As String, ByVal Optional param As DynamicParameters = Nothing, ByVal Optional ConTimeOut As Integer = -1, ByVal Optional isStoredProcedure As Boolean = True) As Task(Of (List(Of T), String))
        Try
            ConTimeOut = IIf(ConTimeOut <= 0, 30000, ConTimeOut)
            If DCon.State = ConnectionState.Open Then
            Else
                DCon.Open()
            End If
            Dim _a = Await DCon.QueryAsync(Of T)(sql:=query, param:=param, commandTimeout:=ConTimeOut, commandType:=If(isStoredProcedure, CommandType.StoredProcedure, CommandType.Text))
            Return (_a.ToList, String.Empty)
        Catch ex As Exception
            Return (Nothing, ex.Message)
        Finally
            DCon.Close()
        End Try
    End Function

    Public Function GetPropertyFromClass(Of T As Class)() As Dictionary(Of String, String)
        Dim value = New Dictionary(Of String, String)()
        Try

            Dim typeParameterType = GetType(T)
            Dim c = typeParameterType.GetProperties()

            Dim i As Long = 0
            For Each item In c

                value.Add(item.Name, item.PropertyType.Name)
                i += 1
            Next
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
        Return value
    End Function
End Class
