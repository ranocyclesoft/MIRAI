Imports System.Configuration
Imports System.Data.SqlClient

Public Class QuotationRepository

    Dim _IBSConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString()

#Region "Quotation View - by Search"

    Public Property QStartDate As String

    Public Property QEndDate As String

    Public Property FkItemCode As Long

    Public Property FkItemName As String

    Public Property QuotationCode As String

    Public Property CustomerId As String

    Public Property hfCustomer As String


    Public Property SearchTermQuotation As String

    Public Property CurrentPageQuotation As Integer

    Public Property OrderTermQuotation As String

    Public Function RetrieveQuotationSearch(dataSet As DataSet, strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SQStartDate", SqlDbType.VarChar, 50).Value = QStartDate
            SqlCmd.Parameters.Add("@SQEndDate", SqlDbType.VarChar, 50).Value = QEndDate
            SqlCmd.Parameters.Add("@FkItemCode", SqlDbType.BigInt).Value = FkItemCode
            SqlCmd.Parameters.Add("@FkItemName", SqlDbType.BigInt).Value = FkItemName
            SqlCmd.Parameters.Add("@SQCode", SqlDbType.VarChar, 50).Value = QuotationCode
            SqlCmd.Parameters.Add("@FkCustomer", SqlDbType.VarChar, 50).Value = CustomerId

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermQuotation
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageQuotation
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermQuotation
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "SalesQuotation_RetrieveBySearch @SQStartDate,@SQEndDate,@FkItemCode,@FkItemName,@SQCode,@FkCustomer,@SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dataSet)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

#End Region

End Class
