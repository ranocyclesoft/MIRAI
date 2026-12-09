Imports System.Data.SqlClient
Imports System.Configuration
Public Class ClsServiceAC
    Dim _IBSConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString()
    Dim _PkAC As Int64
    Dim _PICByAC As Int64
    Dim _PageAC As String
    Dim _TypeAC As String
    Dim _SearchTermAC As String
    Dim _CurrentPageAC As Integer
    Dim _ResultAC As Integer
    Dim _OrderTermAC As String
    Dim _strSearch1AC As String
    Dim _strSearch2AC As String
    Dim _ruangan As String
    Dim _PICDateAC As DateTime
    Dim _Tanggal As DateTime
    Dim _DescriptionAC As String
    Dim _Departement As String
    Dim _FkDepartement As Int64
    Dim _Jumlah As Int64
    Dim _dtGroupAccess As DataTable
    Dim _Code As String
    Dim _Indoor As Boolean
    Dim _Outdoor As Boolean
    Public Property PageAC As String
        Get
            PageAC = _PageAC
        End Get
        Set(ByVal value As String)
            _PageAC = value
        End Set
    End Property
    Public Property Code As String
        Get
            Code = _Code
        End Get
        Set(ByVal value As String)
            _Code = value
        End Set
    End Property
    Public Property Ruangan() As String
        Get
            Ruangan = _ruangan
        End Get
        Set(ByVal value As String)
            _ruangan = value
        End Set
    End Property

    Public Property Tanggal() As DateTime
        Get
            Tanggal = _Tanggal
        End Get
        Set(ByVal value As DateTime)
            _Tanggal = value
        End Set
    End Property

    Public Property PICByAC() As Int64
        Get
            PICByAC = _PICByAC
        End Get
        Set(ByVal value As Int64)
            _PICByAC = value
        End Set
    End Property

    Public Property DescriptionAC() As String
        Get
            DescriptionAC = _DescriptionAC
        End Get
        Set(ByVal value As String)
            _DescriptionAC = value
        End Set
    End Property
    Public Property dtGroupAccess As DataTable
        Get
            dtGroupAccess = _dtGroupAccess
        End Get
        Set(ByVal value As DataTable)
            _dtGroupAccess = value
        End Set
    End Property
    Public Property PICDateAC() As DateTime
        Get
            PICDateAC = _PICDateAC
        End Get
        Set(ByVal value As DateTime)
            _PICDateAC = value
        End Set
    End Property

    Public Property strSearch1AC() As String
        Get
            strSearch1AC = _strSearch1AC
        End Get
        Set(ByVal value As String)
            _strSearch1AC = value
        End Set
    End Property

    Public Property TypeAC As String
        Get
            TypeAC = _TypeAC
        End Get
        Set(ByVal value As String)
            _TypeAC = value
        End Set
    End Property

    Public Property strSearch2AC() As String
        Get
            strSearch2AC = _strSearch2AC
        End Get
        Set(ByVal value As String)
            _strSearch2AC = value
        End Set
    End Property

    Public Property SearchTermAC() As String
        Get
            SearchTermAC = _SearchTermAC
        End Get
        Set(ByVal value As String)
            _SearchTermAC = value
        End Set
    End Property

    Public Property CurrentPageAC() As Integer
        Get
            CurrentPageAC = _CurrentPageAC
        End Get
        Set(ByVal value As Integer)
            _CurrentPageAC = value
        End Set
    End Property

    Public ReadOnly Property ResultAC() As Integer
        Get
            ResultAC = _ResultAC
        End Get
    End Property

    Public Property OrderTermAC() As String
        Get
            OrderTermAC = _OrderTermAC
        End Get
        Set(ByVal value As String)
            _OrderTermAC = value
        End Set
    End Property
    Public Property Departement() As String
        Get
            Departement = _Departement
        End Get
        Set(ByVal value As String)
            _Departement = value
        End Set
    End Property
    Public Property FkDepartement() As Int64
        Get
            FkDepartement = _FkDepartement
        End Get
        Set(ByVal value As Int64)
            _FkDepartement = value
        End Set
    End Property
    Public Property Jumlah() As Int64
        Get
            Jumlah = _Jumlah
        End Get
        Set(ByVal value As Int64)
            _Jumlah = value
        End Set
    End Property
    Public Property Pk_MsAC() As Int64
        Get
            Pk_MsAC = _PkAC
        End Get
        Set(ByVal value As Int64)
            _PkAC = value
        End Set
    End Property
    Public Property Indoor() As Boolean
        Get
            Indoor = _Indoor
        End Get
        Set(ByVal value As Boolean)
            _Indoor = value
        End Set
    End Property
    Public Property Outdoor() As Boolean
        Get
            Outdoor = _Outdoor
        End Get
        Set(ByVal value As Boolean)
            _Outdoor = value
        End Set
    End Property
#Region "Retrieve"
    Public Function RetrieveACSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 20).Value = _strSearch1AC
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _strSearch2AC
            'SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.VarChar, 50).Value = _strSearch2

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermAC
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageAC
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermAC
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "ServiceAC_RetrieveBySearch @Code,@Name, @SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveAC(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermAC
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageAC
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermAC
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ServiceAC_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"


            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveACXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermAC
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageAC
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermAC
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ServiceAC_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"


            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CheckAC(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.VarChar, 20).Value = _Code
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ServiceAC_Check @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultAC = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveACs(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkAC
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ServiceAC_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("ServiceCode")) Then _Code = dr("ServiceCode")
                If Not IsDBNull(dr("RoomName")) Then _ruangan = dr("RoomName")
                If Not IsDBNull(dr("Date")) Then _Tanggal = dr("Date")
                If Not IsDBNull(dr("Fk_Department")) Then _FkDepartement = dr("Fk_Department")
                If Not IsDBNull(dr("DepartmentName")) Then _Departement = dr("DepartmentName")
                If Not IsDBNull(dr("Qty")) Then _Jumlah = dr("Qty")
                If Not IsDBNull(dr("Indoor")) Then _Indoor = dr("Indoor")
                If Not IsDBNull(dr("Outdoor")) Then _Outdoor = dr("Outdoor")
                If Not IsDBNull(dr("Description")) Then _DescriptionAC = dr("Description")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveDetilAC(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            'SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkAC
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ServiceAC_RetrieveAllMenu"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveMenuAC(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            'SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkAC
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ServiceACMenu_RetrieveAll"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
#End Region
#Region "Create"
    Public Function CreateAC(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            'SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkAC
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 10).Value = _Code
            SqlCmd.Parameters.Add("@Room", SqlDbType.VarChar, 100).Value = _ruangan
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _Tanggal
            SqlCmd.Parameters.Add("@Departement", SqlDbType.BigInt).Value = _FkDepartement
            SqlCmd.Parameters.Add("@jml", SqlDbType.BigInt).Value = _Jumlah
            SqlCmd.Parameters.Add("@in", SqlDbType.Bit).Value = _Indoor
            SqlCmd.Parameters.Add("@out", SqlDbType.Bit).Value = _Outdoor
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionAC
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByAC
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ServiceAC_Insert @Code,@Room,@Date,@Departement,@jml,@in,@out,@Description, @PIC"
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
#End Region
#Region "Update"
    Public Function EditAC(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@pk", SqlDbType.BigInt).Value = _PkAC
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 10).Value = _Code
            SqlCmd.Parameters.Add("@Room", SqlDbType.VarChar, 100).Value = _ruangan
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _Tanggal
            SqlCmd.Parameters.Add("@Departement", SqlDbType.BigInt).Value = _FkDepartement
            SqlCmd.Parameters.Add("@jml", SqlDbType.BigInt).Value = _Jumlah
            SqlCmd.Parameters.Add("@in", SqlDbType.Bit).Value = _Indoor
            SqlCmd.Parameters.Add("@out", SqlDbType.Bit).Value = _Outdoor
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionAC
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByAC
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ServiceAC_Edit @pk,@Code,@Room,@Date,@Departement,@jml,@in,@out,@Description, @PIC"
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
#End Region
#Region "Delete"
    Public Function RemoveAC(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkAC
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByAC
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ServiceAC_Delete @Pk, @PIC"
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
#End Region
#Region "Audit Trail"
    Public Function CreateAccessTrailAC(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByAC
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateAC
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageAC
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionAC
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailAccess_Insert @Page,@Type,@PIC,@PICDate, @Description"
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

    Public Function CreateActionTrailAC(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageAC
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeAC
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByAC
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateAC
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionAC
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailTransaction_Insert @Page, @Type, @PIC, @PICDate, @Description"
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
#End Region
End Class
