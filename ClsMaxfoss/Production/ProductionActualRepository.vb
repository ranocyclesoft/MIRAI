Imports Dapper

Public Class ProductionActualRepository
    Inherits MaxfosContext

    Public Sub Save(trWoHeader As TrWorkOrderHeader, userId as Long,
                    byref strErrorMessage As String)
        Try
            dim id as Long = 0

            'Insert Production Actual Header first
            dim query as string = "ProductionActualHeader_Insert"
            Dim param As New DynamicParameters
            param.Add("@wOCode", trWoHeader.WorkOrderCode)
            param.Add("@userId", userId)

            Using db As IDbConnection = Connection
                id = db.ExecuteScalar(query, param, commandType := CommandType.StoredProcedure)
            End Using

            'Insert Production Actual Detail
            query = "ProductionActualDetail_Insert"
            param = New DynamicParameters()
            param.Add("@pkProdActualHeaderId", id)
            param.Add("@pkWorkOrderHeaderId", trWoHeader.Pk_TrWorkOrderHeader)

            Using db as IDbConnection = Connection
                db.Execute(query, param, commandType := CommandType.StoredProcedure)
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("GetProductionActual", ex)
            strErrorMessage = ex.Message & "<br/>" & ex.StackTrace
        End Try
    End Sub

    Public Function RetrieveProductionActualList(searchCriteria As ProductionActualSearchCriteria,
                                                 strErrorMessage As String) As List(Of ProductionActualModel)
        Try
            Dim filter As String = searchCriteria.GetXmlFilter()

            Dim query As String = "ProductionActual_RetrieveAll"
            Dim param As New DynamicParameters
            param.Add("@SearchTerm", filter)
            param.Add("@currentPage", searchCriteria.CurrentPage)
            param.Add("@sortColumn", searchCriteria.SortColumn)
            param.Add("@sortOrder", searchCriteria.SortOrder)
            param.Add("@creatorUserId", searchCriteria.FkCreatorUserId)

            Using db As IDbConnection = Connection
                Return db.Query (Of ProductionActualModel)(query, param, commandType := CommandType.StoredProcedure)
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("RetrieveProductionActualList", ex)
            Return New List(Of ProductionActualModel)
        End Try
    End Function

    Public Function GetProductionActualDetailByPkId(prodActHeaderId As Long) As List(Of TrProductionActualDetail)
        Try
            dim query as string = "SELECT * FROM Tr_ProductionActualDetail WHERE Fk_TrProductionActualHeader = @PkId"
            dim param as new DynamicParameters
            param.Add("@Pkid", prodActHeaderId)

            using db as IdbConnection = Connection
                return db.Query (of TrProductionActualDetail)(query, param, commandType := CommandType.Text)
            End Using
        Catch ex As Exception
            ApplicationLogger.Error("GetProductionActualDetailByPkId", ex)
            Return New List(Of TrProductionActualDetail)
        End Try
    End Function
    Public Sub UpdateProdActualHeader(prodActHeaderId As Long, remarks As String, userId As Long)
        Try
            Dim query As String = "ProductionActualHeader_Edit"
            Dim param As New DynamicParameters
            param.Add("@Pk", prodActHeaderId)
            param.Add("@remarks", remarks)
            param.Add("@Pic", userId)

            Using db As IDbConnection = Connection
                db.Execute(query, param, commandType:=CommandType.StoredProcedure)
            End Using
        Catch ex As Exception
            ApplicationLogger.Error("UpdateProdActualHeader", ex)
        End Try
    End Sub

    Public Sub UpdateProdActualHeaderStatus(prodActHeaderId As Long, status As String, remark as string, userId as long)
        Try
            dim query as string = "ProductionActualHeader_EditStatus"
            dim param as new DynamicParameters
            param.Add("@Pk", prodActHeaderId)
            param.Add("@status", status)
            param.Add("@remarks", remark)
            param.Add("@Pic", userId)

            using db as IdbConnection = Connection
                db.Execute(query, param, commandType := CommandType.StoredProcedure)
            End Using
        Catch ex As Exception
            ApplicationLogger.Error("UpdateProdActualHeaderStatus", ex)
        End Try
    End Sub

    Public Function GetProductionActualHeaderByPkId(pkTrProductionActualHeader As Long?) As TrProductionActualHeader
        Try
            dim query as string = "SELECT * FROM Tr_ProductionActualHeader WHERE Pk_TrProductionActualHeader = @PkId"
            dim param as new DynamicParameters
            param.Add("@Pkid", pkTrProductionActualHeader)

            using db as IdbConnection = Connection
                return _
                    db.Query (of TrProductionActualHeader)(query, param, commandType := CommandType.Text).FirstOrDefault()
            End Using
        Catch ex As Exception
            ApplicationLogger.Error("GetProductionActualHeaderByPkId", ex)
            Return New TrProductionActualHeader
        End Try
    End Function

    Public Function GetProductionActualDetailById(prodActDetailId As Long) As TrProductionActualDetail
        Try
            dim query as string = "SELECT * FROM Tr_ProductionActualDetail WHERE Pk_TrProductionActualDetail = @PkId"
            dim param as new DynamicParameters
            param.Add("@Pkid", prodActDetailId)

            using db as IdbConnection = Connection
                return _
                    db.Query (of TrProductionActualDetail)(query, param, commandType := CommandType.Text).FirstOrDefault()
            End Using
        Catch ex As Exception
            ApplicationLogger.Error("GetProductionActualDetailById", ex)
            Return New TrProductionActualDetail
        End Try
    End Function

    Public Sub UpdateProdActualDetail(objToUpdate As TrProductionActualDetail, userId as Long)
        Try
            dim query as string = "ProductionActualDetail_Edit"
            dim param as new DynamicParameters
            param.Add("@PkId", objToUpdate.Pk_TrProductionActualDetail)
            param.Add("@Fk_TrProductionActualHeader", objToUpdate.Fk_TrProductionActualHeader)
            param.Add("@ProductionActualProcess", objToUpdate.ProductionActualProcess)
            param.Add("@Cavity", objToUpdate.Cavity)
            param.Add("@CycleTime", objToUpdate.CycleTime)
            param.Add("@DurationStartDateTime", objToUpdate.DurationStartDateTime)
            param.Add("@DurationFinishDateTime", objToUpdate.DurationFinishDateTime)
            param.Add("@TotalTime", objToUpdate.TotalTime)
            param.Add("@ProdResultCounterStart", objToUpdate.ProdResultCounterStart)
            param.Add("@ProdResultCounterFinish", objToUpdate.ProdResultCounterFinish)
            param.Add("@ProdResultNG", objToUpdate.ProdResultNG)
            param.Add("@ProdResultFG", objToUpdate.ProdResultFG)
            param.Add("@UserId", userId)

            using db as IdbConnection = Connection
                db.Execute(query, param, commandType := CommandType.StoredProcedure)
            End Using
        Catch ex As Exception
            ApplicationLogger.Error("UpdateProdActualDetail", ex)
        End Try
    End Sub
End Class
