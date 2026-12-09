Imports System.Net
Imports System.Web.Http
Imports ClsMaxfoss
Imports Dapper

Public Class API_ProductionPlanController
    Inherits ApiController

    'Public Async Function GetDataSearch(ByVal StartDate As DateTime?, ByVal EndDate As DateTime?, ByVal SOCode As String, ByVal MachineCode As String) As Threading.Tasks.Task(Of List(Of E_ProductionPlan))
    <HttpPost()>
    Public Async Function GetDataSearch(<FromBody> ByVal Filter As E_ProductionPlan.Filter) As Threading.Tasks.Task(Of List(Of E_ProductionPlan.Result))

        Dim prodPlanRepo As New ProductionPlanRepository
        Dim C As New CDapper

        Try

            Dim Param As New DynamicParameters
            Param.Add("@StartDate", Filter.StartDate.GetValueOrDefault(), DbType.String, ParameterDirection.Input, Nothing, Nothing, Nothing)
            Param.Add("@EndDate", Filter.EndDate.GetValueOrDefault(), DbType.String, ParameterDirection.Input, Nothing, Nothing, Nothing)
            Param.Add("@SalesOrderCode", Filter.SOCode, DbType.String, ParameterDirection.Input, Nothing, Nothing, Nothing)
            Param.Add("@MachineCode", Filter.MachineCode, DbType.String, ParameterDirection.Input, Nothing, Nothing, Nothing)

            Dim Result = Await C.DynamicParamQueryAsync(Of E_ProductionPlan.Result)("ProductionPlan_RetrieveBySearch", Param, True)
            If String.IsNullOrEmpty(Result.Item2) Then
                Return Result.Item1
            Else
                Throw New Exception(Result.Item2)
            End If

        Catch ex As Exception
            Throw New HttpResponseException(ex.Message)
        End Try
    End Function

    <HttpGet()>
    Public Function GetValue(ByVal id As Integer) As String
        Return "value"
    End Function

    ' POST api/<controller>
    Public Sub PostValue(<FromBody()> ByVal value As String)

    End Sub

    ' PUT api/<controller>/5
    Public Sub PutValue(ByVal id As Integer, <FromBody()> ByVal value As String)

    End Sub

    ' DELETE api/<controller>/5
    Public Sub DeleteValue(ByVal id As Integer)

    End Sub
End Class
