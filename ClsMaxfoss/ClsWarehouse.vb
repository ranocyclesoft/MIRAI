Imports System.Data.SqlClient
Imports System.Configuration

Public Class ClsWarehouse
    Dim _IBSConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString()
    Dim _Pk As Int64
    Dim _SearchTerm As String
    Dim _CurrentPage As Integer
    Dim _Result As Integer
    Dim _OrderTerm As String
    Dim _strSearch1 As String
    Dim _strSearch2 As String
    Dim _dtDetail As DataTable
    Dim _Warehousename As String
    Dim _WarehouseCode As String
    Dim _IpAddress As String
    Dim _FkDriverGroup As Int64
    Dim _FailedAttempt As Integer
    Dim _PICBranch As Int64
    Dim _PICDate As DateTime
    Dim _isActive As Boolean
    Dim _SearchCount As Integer
    Dim _intSearch1 As Int64
    Dim _intSearch2 As Int64
    Dim _intSearch3 As Int64
    Dim _CodeDriverGroup As String
    Dim _NameDriverGroup As String
    Dim _Description As String
    Dim _Code As String
    Dim _Name As String
    Dim _dtMenu As DataTable
    Dim _dtGroupAccess As DataTable
    Dim _PkIdTransaksi As Int64
    Dim _TransTableName As String
    Dim _ParentCode As String
    Dim _SubParentCode As String
    Dim _Fk_Branch As Int64
    Dim _Type As String
    Dim _Page As String
    Dim _dtSearch1 As String
    Dim _dtSearch2 As String
    Dim _volume As Int64
    Dim _Fk_Approval_Type As Int64
    Dim _Fk_Transaksi As Int64
    Dim _TransactionCode As String
    Dim _TransactionDate As DateTime
    Dim _LevelApproval As Int64
    Dim _EmpNo As Int64
    Dim _ActionDate As DateTime
    Dim _Remarks As String
    Dim _StatusApproval As Int64
    Dim _LastUpdated As DateTime
    Dim _FlagIsRequiredApprovalDone As Int64
    Dim _PICBy As Int64
    Dim _PICByMutationInHeader As Int64
    Dim _PkMutationInHeader As Int64
    Dim _QuantityMutationIn As Integer
    Dim _RemarkMutationIn As String
    Dim _FkTrMutationInHeader As Int64
    Dim _FkMsItemsMutataionIn As Int64
    Dim _PkMutationInDetail As Int64
    Dim _SearchTermMutationInHeader As String
    Dim _CurrentPageMutationInHeader As Integer
    Dim _ResultMutationInHeader As Integer
    Dim _OrderTermMutationInHeader As String
    Dim _strSearch1MutationInHeader As String
    Dim _strSearch2MutationInHeader As String
    Dim _PICDateMutationInHeader As DateTime
    Dim _MutationInCode As String
    Dim _MutationInName As String
    Dim _FkMsSourceWarehouse As Int64
    Dim _FkMsDestinationWarehouse As Int64

    Public Property SearchTerm() As String
        Get
            SearchTerm = _SearchTerm
        End Get
        Set(ByVal value As String)
            _SearchTerm = value
        End Set
    End Property
    Public Property PkMutationInDetail() As Int64
        Get
            PkMutationInDetail = _PkMutationInDetail
        End Get
        Set(ByVal value As Int64)
            _PkMutationInDetail = value
        End Set
    End Property
    Public Property FkTrMutationInHeader() As Int64
        Get
            FkTrMutationInHeader = _FkTrMutationInHeader
        End Get
        Set(ByVal value As Int64)
            _FkTrMutationInHeader = value
        End Set
    End Property
    Public Property FkMsItemsMutataionIn() As Int64
        Get
            FkMsItemsMutataionIn = _FkMsItemsMutataionIn
        End Get
        Set(ByVal value As Int64)
            _FkMsItemsMutataionIn = value
        End Set
    End Property
    Public Property FkMsSourceWarehouse() As Int64
        Get
            FkMsSourceWarehouse = _FkMsSourceWarehouse
        End Get
        Set(ByVal value As Int64)
            _FkMsSourceWarehouse = value
        End Set
    End Property
    Public Property FkMsDestinationWarehouse() As Int64
        Get
            FkMsDestinationWarehouse = _FkMsDestinationWarehouse
        End Get
        Set(ByVal value As Int64)
            _FkMsDestinationWarehouse = value
        End Set
    End Property
    Public Property MutationInCode() As String
        Get
            MutationInCode = _MutationInCode
        End Get
        Set(ByVal value As String)
            _MutationInCode = value
        End Set
    End Property
    Public Property RemarkMutationIn() As String
        Get
            RemarkMutationIn = _RemarkMutationIn
        End Get
        Set(ByVal value As String)
            _RemarkMutationIn = value
        End Set
    End Property
    Public Property MutationInName() As String
        Get
            MutationInName = _MutationInName
        End Get
        Set(ByVal value As String)
            _MutationInName = value
        End Set
    End Property
    Public Property SearchTermMutationInHeader() As String
        Get
            SearchTermMutationInHeader = _SearchTermMutationInHeader
        End Get
        Set(ByVal value As String)
            _SearchTermMutationInHeader = value
        End Set
    End Property
    Public Property CurrentPage() As Integer
        Get
            CurrentPage = _CurrentPage
        End Get
        Set(ByVal value As Integer)
            _CurrentPage = value
        End Set
    End Property
    Public Property QuantityMutationIn() As Integer
        Get
            QuantityMutationIn = _QuantityMutationIn
        End Get
        Set(ByVal value As Integer)
            _QuantityMutationIn = value
        End Set
    End Property
    Public Property CurrentPageMutationInHeader() As Integer
        Get
            CurrentPageMutationInHeader = _CurrentPageMutationInHeader
        End Get
        Set(ByVal value As Integer)
            _CurrentPageMutationInHeader = value
        End Set
    End Property
    Public ReadOnly Property Result() As Integer
        Get
            Result = _Result
        End Get
    End Property
    Public ReadOnly Property ResultMutationInHeader() As Integer
        Get
            ResultMutationInHeader = _ResultMutationInHeader
        End Get
    End Property
    Public Property OrderTerm() As String
        Get
            OrderTerm = _OrderTerm
        End Get
        Set(ByVal value As String)
            _OrderTerm = value
        End Set
    End Property
    Public Property OrderTermMutationInHeader() As String
        Get
            OrderTermMutationInHeader = _OrderTermMutationInHeader
        End Get
        Set(ByVal value As String)
            _OrderTermMutationInHeader = value
        End Set
    End Property
    Public Property strSearch1() As String
        Get
            strSearch1 = _strSearch1
        End Get
        Set(ByVal value As String)
            _strSearch1 = value
        End Set
    End Property
    Public Property strSearch1MutationInHeader() As String
        Get
            strSearch1MutationInHeader = _strSearch1MutationInHeader
        End Get
        Set(ByVal value As String)
            _strSearch1MutationInHeader = value
        End Set
    End Property

    Public Property strSearch2() As String
        Get
            strSearch2 = _strSearch2
        End Get
        Set(ByVal value As String)
            _strSearch2 = value
        End Set
    End Property
    Public Property strSearch2MutationInHeader() As String
        Get
            strSearch2MutationInHeader = _strSearch2MutationInHeader
        End Get
        Set(ByVal value As String)
            _strSearch2MutationInHeader = value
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
    Public Property PICByMutationInHeader() As Int64
        Get
            PICByMutationInHeader = _PICByMutationInHeader
        End Get
        Set(ByVal value As Int64)
            _PICByMutationInHeader = value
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
    Public Property PICDateMutationInHeader() As DateTime
        Get
            PICDateMutationInHeader = _PICDateMutationInHeader
        End Get
        Set(ByVal value As DateTime)
            _PICDateMutationInHeader = value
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
    Public Property Page() As String
        Get
            Page = _Page
        End Get
        Set(ByVal value As String)
            _Page = value
        End Set
    End Property
    Public Property WarehouseCode() As String
        Get
            WarehouseCode = _WarehouseCode
        End Get
        Set(ByVal value As String)
            _WarehouseCode = value
        End Set
    End Property
    Public Property WarehouseName() As String
        Get
            WarehouseName = _Warehousename
        End Get
        Set(ByVal value As String)
            _Warehousename = value
        End Set
    End Property
    Public Property Fk_Branch() As Int64
        Get
            Fk_Branch = _Fk_Branch
        End Get
        Set(ByVal value As Int64)
            _Fk_Branch = value
        End Set
    End Property
    Public Property Type() As String
        Get
            Type = _Type
        End Get
        Set(ByVal value As String)
            _Type = value
        End Set
    End Property
    Public Property Pk() As Int64
        Get
            Pk = _Pk
        End Get
        Set(ByVal value As Int64)
            _Pk = value
        End Set
    End Property
    Public Property PkMutationInHeader() As Int64
        Get
            PkMutationInHeader = _PkMutationInHeader
        End Get
        Set(ByVal value As Int64)
            _PkMutationInHeader = value
        End Set
    End Property
#Region "Retrieve"
    Public Function RetrieveWarehouse(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Warehouse_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveWarehouseSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@WarehouseCode", SqlDbType.VarChar, 10).Value = _strSearch1
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Warehouse_RetrieveBySearch @WarehouseCode, @SearchTerm, @CurrentPage, @OrderTerm"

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

    Public Function RetrieveMutationIns(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            If _MutationInCode <> "" Then
                SqlCmd.Parameters.Add("@MutationInCode", SqlDbType.VarChar, 10).Value = _MutationInCode
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "MutationIn_SearchByCode @MutationInCode"
            Else
                SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
                SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
                SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "MutationIn_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            End If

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
    Public Function RetrieveMutationInSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@MutationInCode", SqlDbType.VarChar, 10).Value = _strSearch1MutationInHeader
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermMutationInHeader
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageMutationInHeader
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermMutationInHeader
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "MutationIn_RetrieveBySearch @MutationInCode, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function CheckWarehouse(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@WarehouseCode", SqlDbType.VarChar, 10).Value = _WarehouseCode
            SqlCmd.Parameters.Add("@WareHouseName", SqlDbType.VarChar, 50).Value = _Warehousename
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _Description
            SqlCmd.Parameters.Add("@Fk_Branch", SqlDbType.BigInt).Value = _Fk_Branch
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Warehouse_Check @WarehouseCode,@WarehouseName,@Fk_Branch,@Description"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Result = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveWarehouseGroupSearchPopUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _strSearch2
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Warehouse_Search @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveWarehouseViewSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _strSearch2
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Warehouse_RetrieveBySearch @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveWarehouseGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "WarehousePopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
#Region "Audit Trial"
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
#Region "insert"
    Public Function CreateWarehouse(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@WarehouseCode", SqlDbType.VarChar, 10).Value = _WarehouseCode
            SqlCmd.Parameters.Add("@WarehouseName", SqlDbType.VarChar, 50).Value = _Warehousename
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _Description
            SqlCmd.Parameters.Add("@Fk_Branch", SqlDbType.BigInt).Value = _Fk_Branch
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Warehouse_Insert @WarehouseCode, @WarehouseName,@Fk_Branch,@Description, @PIC" ', @PICBranch, @PICPosition"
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
    Public Function RemoveRack(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Warehouse_Delete @Pk, @PIC" ', @PICBranch, @PICPosition"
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
    Public Function EditRack(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@WarehouseCode", SqlDbType.VarChar, 10).Value = _WarehouseCode
            SqlCmd.Parameters.Add("@WarehouseName", SqlDbType.VarChar, 50).Value = _Warehousename
            SqlCmd.Parameters.Add("@Fk_Branch", SqlDbType.BigInt).Value = _Fk_Branch
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _Description
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Warehouse_Edit @WarehouseCode,@WarehouseName,@Fk_Branch,@Description,@PIC"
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
