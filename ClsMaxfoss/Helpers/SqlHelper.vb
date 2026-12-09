Imports System.Configuration
Imports System.Data.SqlClient

Namespace Helpers

    Public Enum ESimpleQueryParam
        CustomerDeliveryAddress
    End Enum

    Public Class SqlHelper

        Shared _IBSConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString()

        Public Shared Function DataSetHelperSimple(sqlQuery As String, ByRef strErrorMessage As String) As DataSet
            Dim dsData As New DataSet

            Dim SqlConn As New SqlConnection(_IBSConnectionString)
            Dim SqlCmd As New SqlCommand
            Try
                SqlConn.Open()
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = sqlQuery
                SqlCmd.Connection = SqlConn
                Dim SqlDa As New SqlDataAdapter(SqlCmd)
                SqlDa.Fill(dsData)

                Return dsData
            Catch ex As Exception
                strErrorMessage = ex.Message
            Finally
                SqlConn.Close()
            End Try
            Return dsData
        End Function

        Public Shared Function DataSetHelper(eSimpleQueryParam As ESimpleQueryParam, filterToSearch As String, columnToGet As String, ByRef strErrorMessage As String) As String

            Dim SqlConn As New SqlConnection(_IBSConnectionString)
            Dim SqlCmd As New SqlCommand
            Dim dsData As New DataSet

            Dim strReturnData As String

            Select Case eSimpleQueryParam
                Case ESimpleQueryParam.CustomerDeliveryAddress
                    Try
                        SqlConn.Open()
                        SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = "AND isActive = 1 and b.Fk_MsCustomer = " & filterToSearch
                        SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = 0
                        SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = "b.Pk_MsCustomerAddressDelivery asc"
                        SqlCmd.CommandType = CommandType.Text
                        SqlCmd.CommandText = "CustomerDelivery_RetrieveAllPop @SearchTerm, @CurrentPage, @OrderTerm"
                        SqlCmd.Connection = SqlConn
                        Dim SqlDa As New SqlDataAdapter(SqlCmd)
                        SqlDa.Fill(dsData)

                        If dsData.Tables(0).Rows.Count > 0 Then
                            strReturnData = dsData.Tables(0).Rows(0)(columnToGet)
                        End If
                    Catch ex As Exception
                        strErrorMessage = ex.Message
                    Finally
                        SqlConn.Close()
                    End Try
            End Select

            Return strReturnData
        End Function
    End Class
End Namespace