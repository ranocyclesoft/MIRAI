Imports System.Data.SqlClient
Imports System.Configuration
Public Class clsAuditTrail
    Dim _IBSConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString()
    Dim _PICBy As Int64
    Dim _Page As String
    Dim _Type As String
    Dim _Description As String
    Dim _PICDate As DateTime

    Public Property Page As String
        Get
            Page = _Page
        End Get
        Set(ByVal value As String)
            _Page = value
        End Set
    End Property

    Public Property PICBy() As Int64
        Get
            PICBy = _PICBy
        End Get
        Set(ByVal value As Int64)
            _PICBy = value
        End Set
    End Property


    Public Property PICDate() As DateTime
        Get
            PICDate = _PICDate
        End Get
        Set(ByVal value As DateTime)
            _PICDate = value
        End Set
    End Property


    Public Property Type As String
        Get
            Type = _Type
        End Get
        Set(ByVal value As String)
            _Type = value
        End Set
    End Property

    Public Property Description() As String
        Get
            Description = _Description
        End Get
        Set(ByVal value As String)
            _Description = value
        End Set
    End Property
    Public Function CreateActionTrail(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _Page
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _Type
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBy
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDate
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailTransaction_Insert @Page, @Type, @PIC, @PICDate,@Description"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CreateAccessTrail(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBy
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDate
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _Page
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailAccess_Insert @Page,@Type,@PIC,@PICDate,@Description"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
End Class
