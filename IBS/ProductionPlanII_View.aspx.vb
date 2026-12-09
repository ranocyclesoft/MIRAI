Imports System.Web.Services
Imports System.Windows.Forms
Imports ClsMaxfoss
Imports Dapper

Public Class ProductionPlanII_View
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub
    <WebMethod()>
    Public Async Function GetDataSearch2(ByVal StartDate As DateTime?, ByVal EndDate As DateTime?, ByVal SOCode As String, ByVal MachineCode As String) As Threading.Tasks.Task(Of List(Of E_ProductionPlan))
        Dim prodPlanRepo As New ProductionPlanRepository
        Dim C As New CDapper

        Try

            Dim Param As New DynamicParameters
            Param.Add("@StartDate", StartDate, DbType.String, ParameterDirection.Input, Nothing, Nothing, Nothing)
            Param.Add("@EndDate", EndDate, DbType.String, ParameterDirection.Input, Nothing, Nothing, Nothing)
            Param.Add("@SalesOrderCode", SOCode, DbType.String, ParameterDirection.Input, Nothing, Nothing, Nothing)
            Param.Add("@MachineCode", MachineCode, DbType.String, ParameterDirection.Input, Nothing, Nothing, Nothing)

            Dim Result = Await C.DynamicParamQueryAsync(Of E_ProductionPlan)("ProductionPlan_RetrieveBySearch", Param, True)
            If String.IsNullOrEmpty(Result.Item2) Then
            Else
                Throw New Exception(Result.Item2)
            End If

        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Function
End Class