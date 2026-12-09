Imports Dapper

Public Class SalesOrderRepository
    Inherits MaxfosContext

    Public Shared Function GetSalesOrderDetailById(sodId As Long) As TrSalesOrderDetail
        Try
            Dim query As String = "GetUOMPlan @Id"

            Dim param As New DynamicParameters
            param.Add("@Id", sodId)

            Using db As IDbConnection = Connection
                Return db.Query(Of TrSalesOrderDetail)(query, param, commandType:=CommandType.Text).FirstOrDefault()
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("GetSalesOrderDetailById", ex)
            Return Nothing
        End Try
    End Function
    Public Shared Function GetSalesOrderItemById(sodId As Long) As TrSalesOrderDetail
        Try
            Dim query As String = "GetItemParentSO @Id"

            Dim param As New DynamicParameters
            param.Add("@Id", sodId)

            Using db As IDbConnection = Connection
                Return db.Query(Of TrSalesOrderDetail)(query, param, commandType:=CommandType.Text).FirstOrDefault()
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("GetSalesOrderItemById", ex)
            Return Nothing
        End Try
    End Function
    Public Shared Function GetSalesOrderHeaderBySOCode(soCode As String) As TrSalesOrderHeader
        Try
            Dim query As String = "SELECT *
                                    FROM Tr_SalesOrderHeader
                                    WHERE SalesOrderCode = @soCode"

            Dim param As New DynamicParameters
            param.Add("@soCode", soCode)

            Using db As IDbConnection = Connection
                Return db.Query(Of TrSalesOrderHeader)(query, param, commandType:=CommandType.Text).FirstOrDefault()
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("GetSalesOrderHeaderBySOCode", ex)
            Return Nothing
        End Try
    End Function
    Public Function GetStockWH(soCode As String) As TrSalesOrderHeader
        Try
            Dim query As String = "GetStockWH @soCode"

            Dim param As New DynamicParameters
            param.Add("@soCode", soCode)

            Using db As IDbConnection = Connection
                Return db.Query(Of TrSalesOrderHeader)(query, param, commandType:=CommandType.Text).FirstOrDefault()
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("GetStockWH", ex)
            Return Nothing
        End Try
    End Function
End Class
