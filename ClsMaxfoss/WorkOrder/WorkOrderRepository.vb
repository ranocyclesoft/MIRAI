Imports Dapper

Public Class WorkOrderRepository
    Inherits MaxfosContext

    Public Function RetrieveWorkOrderDatas(searchCriteria As WorkOrderPopUpSearchModel, byref strErrorMessage As String) _
        As List(Of WorkOrderPopUpModel)
        Try
            Dim query As String = "WorkOrderPopUp_RetrieveAll"
            Dim param As New DynamicParameters
            param.Add("@searchValue", searchCriteria.SearchValue)
            param.Add("@sortColumn", searchCriteria.SortColumn)
            param.Add("@sortOrder", searchCriteria.SortOrder)

            Using db As IDbConnection = Connection
                Return db.Query (Of WorkOrderPopUpModel)(query, param, commandType := CommandType.StoredProcedure)
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("RetrieveWorkOrderDatas", ex)
            strErrorMessage = ex.Message & "<br/>" & ex.StackTrace
            Return New List(Of WorkOrderPopUpModel)
        End Try
    End Function

    Public Function RetrieveWorkOrderHeaderById(id As Long) As TrWorkOrderHeader
        Try
            Dim query As String = "SELECT * FROM Tr_WorkOrderHeader WHERE Pk_TrWorkOrderHeader = @id"
            Dim param As New DynamicParameters
            param.Add("@id", id)

            Using db As IDbConnection = Connection
                Return db.Query (Of TrWorkOrderHeader)(query, param, commandType := CommandType.Text).FirstOrDefault()
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("RetrieveWorkOrderHeaderById", ex)
            Return New TrWorkOrderHeader
        End Try
    End Function

    Public Function RetrieveWorkOrderDetailByWoHeaderId(pkWOHeaderId As Long) As List(Of TrWorkOrderDetail)
        Try
            Dim query As String = "SELECT * FROM Tr_WorkOrderDetail WHERE Fk_TrWorkOrderHeader = @pkWOHeaderId"
            Dim param As New DynamicParameters
            param.Add("@pkWOHeaderId", pkWOHeaderId)

            Using db As IDbConnection = Connection
                Return db.Query(Of TrWorkOrderDetail)(query, param, commandType:=CommandType.Text).ToList()
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("RetrieveWorkOrderHeaderById", ex)
            Return New List(Of TrWorkOrderDetail)
        End Try
    End Function


    Public Sub Insert_WorkOrder(WorkOrderCode As String, ByRef strErrorMessage As String)
        Try
            Dim query As String = "Insert_WorkOrder"
            Dim param As New DynamicParameters
            param.Add("@fkPlant", WorkOrderCode)

            Using db As IDbConnection = Connection
                db.ExecuteScalar(query, param, commandType:=CommandType.StoredProcedure)
            End Using
        Catch ex As Exception
            ApplicationLogger.Error("Insert Work Order", ex)
            strErrorMessage = ex.Message & "<br/>" & ex.StackTrace
        End Try
    End Sub


End Class