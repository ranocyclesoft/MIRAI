Imports Dapper

Public Class CustomerRepository
    Inherits MaxfosContext

    Public Shared Function GetCustomerIdByCustomerCode(custCode As String) As Long
        Try
            Dim query As String = "SELECT mc.Pk_MsCustomer FROM Ms_Customer mc WHERE mc.CustCode = @CustCode"

            Dim param As New DynamicParameters
            param.Add("@CustCode", custCode)

            Using db As IDbConnection = Connection
                Return db.Query(Of Long)(query, param, commandType:=CommandType.Text).FirstOrDefault()
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("GetCustomerIdByCustomerCode", ex)
            Return 0
        End Try
    End Function

    Public Shared Function GetCustomerIdByCustomerName(custName As String) As String
        Try
            Dim query As String = "SELECT mc.CustCode FROM Ms_Customer mc WHERE mc.CustName = @CustName"

            Dim param As New DynamicParameters
            param.Add("@CustName", custName)

            Using db As IDbConnection = Connection
                Return db.Query(Of String)(query, param, commandType:=CommandType.Text).FirstOrDefault()
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("GetCustomerIdByCustomerName", ex)
            Return 0
        End Try
    End Function

End Class
