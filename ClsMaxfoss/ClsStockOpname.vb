Imports System.Data.SqlClient
Imports System.Configuration
Public Class ClsStockOpname
    Dim _IBSConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString()

    Dim _Pk_TrStockOpnameHeader As Int64
    Dim _StockOpnameCode As String
    Dim _StockOpnameDate As DateTime
    Dim _FkWarehouse As Int64
    Dim _WarehouseName As String
    Dim _PICByStockOpname As Int64
    Dim _PICPositionStockOpname As Int64
    Dim _PICDateStockOpname As DateTime
    Dim _PageStockOpname As String
    Dim _TypeStockOpname As String
    Dim _DescriptionStockOpname As String
    Dim _SearchTermStockOpname As String
    Dim _CurrentPageStockOpname As Integer
    Dim _OrderTermStockOpname As String
    Dim _strSearch1StockOpname As String
    Dim _strSearch2StockOpname As String
    Dim _strSearch3StockOpname As String
    Dim _CreatorByOpname As String
    Dim _LastEditorByOpname As String
    Dim _LastEditorDate As DateTime
    Dim _ApprovalRemaksopname As String
    Dim _ApprovalStatusopname As String
    Dim _FkPICByEditorOpname As Int64
    Dim _EditorPositionOpname As Int64
    Dim _dtStockOpname As DataTable


#Region "Property"
    Public Property Pk_TrStockOpnameHeader As Int64
        Get
            Pk_TrStockOpnameHeader = _Pk_TrStockOpnameHeader
        End Get
        Set(ByVal value As Int64)
            _Pk_TrStockOpnameHeader = value
        End Set
    End Property
    Public Property FkWarehouse() As Int64
        Get
            FkWarehouse = _FkWarehouse
        End Get
        Set(ByVal value As Int64)
            _FkWarehouse = value
        End Set
    End Property
    Public Property WarehouseName As String
        Get
            WarehouseName = _WarehouseName
        End Get
        Set(ByVal value As String)
            _WarehouseName = value
        End Set
    End Property
    Public Property EditorPositionOpname As Int64
        Get
            EditorPositionOpname = _EditorPositionOpname
        End Get
        Set(ByVal value As Int64)
            _EditorPositionOpname = value
        End Set
    End Property
    Public Property FkPICByEditorOpname() As Int64
        Get
            FkPICByEditorOpname = _FkPICByEditorOpname
        End Get
        Set(ByVal value As Int64)
            _FkPICByEditorOpname = value
        End Set
    End Property
    Public Property CreatorByOpname As String
        Get
            CreatorByOpname = _CreatorByOpname
        End Get
        Set(ByVal value As String)
            _CreatorByOpname = value
        End Set
    End Property
    Public Property LastEditorByOpname As String
        Get
            LastEditorByOpname = _LastEditorByOpname
        End Get
        Set(ByVal value As String)
            _LastEditorByOpname = value
        End Set
    End Property
    Public Property ApprovalRemaksopname As String
        Get
            ApprovalRemaksopname = _ApprovalRemaksopname
        End Get
        Set(ByVal value As String)
            _ApprovalRemaksopname = value
        End Set
    End Property
    Public Property ApprovalStatusopname As String
        Get
            ApprovalStatusopname = _ApprovalStatusopname
        End Get
        Set(ByVal value As String)
            _ApprovalStatusopname = value
        End Set
    End Property
    Public Property StockOpnameCode As String
        Get
            StockOpnameCode = _StockOpnameCode
        End Get
        Set(ByVal value As String)
            _StockOpnameCode = value
        End Set
    End Property
    Public Property StockOpnameDate As DateTime
        Get
            StockOpnameDate = _StockOpnameDate
        End Get
        Set(ByVal value As DateTime)
            _StockOpnameDate = value
        End Set
    End Property
    Public Property PICByStockOpname As Int64
        Get
            PICByStockOpname = _PICByStockOpname
        End Get
        Set(ByVal value As Int64)
            _PICByStockOpname = value
        End Set
    End Property

    Public Property PICPositionStockOpname() As Int64
        Get
            PICPositionStockOpname = _PICPositionStockOpname
        End Get
        Set(ByVal value As Int64)
            _PICPositionStockOpname = value
        End Set
    End Property
    Public Property LastEditorDate As DateTime
        Get
            LastEditorDate = _LastEditorDate
        End Get
        Set(ByVal value As DateTime)
            _LastEditorDate = value
        End Set
    End Property
    Public Property PICDateStockOpname As DateTime
        Get
            PICDateStockOpname = _PICDateStockOpname
        End Get
        Set(ByVal value As DateTime)
            _PICDateStockOpname = value
        End Set
    End Property
    Public Property PageStockOpname As String
        Get
            PageStockOpname = _PageStockOpname
        End Get
        Set(ByVal value As String)
            _PageStockOpname = value
        End Set
    End Property
    Public Property TypeStockOpname As String
        Get
            TypeStockOpname = _TypeStockOpname
        End Get
        Set(ByVal value As String)
            _TypeStockOpname = value
        End Set
    End Property
    Public Property SearchTermStockOpname As String
        Get
            SearchTermStockOpname = _SearchTermStockOpname
        End Get
        Set(ByVal value As String)
            _SearchTermStockOpname = value
        End Set
    End Property
    Public Property CurrentPageStockOpname As Integer
        Get
            CurrentPageStockOpname = _CurrentPageStockOpname
        End Get
        Set(ByVal value As Integer)
            _CurrentPageStockOpname = value
        End Set
    End Property
    Public Property DescriptionStockOpname As String
        Get
            DescriptionStockOpname = _DescriptionStockOpname
        End Get
        Set(ByVal value As String)
            _DescriptionStockOpname = value
        End Set
    End Property
    Public Property OrderTermStockOpname As String
        Get
            OrderTermStockOpname = _OrderTermStockOpname
        End Get
        Set(ByVal value As String)
            _OrderTermStockOpname = value
        End Set
    End Property
    Public Property strSearch1StockOpname As String
        Get
            strSearch1StockOpname = _strSearch1StockOpname
        End Get
        Set(ByVal value As String)
            _strSearch1StockOpname = value
        End Set
    End Property
    Public Property strSearch2StockOpname As String
        Get
            strSearch2StockOpname = _strSearch2StockOpname
        End Get
        Set(ByVal value As String)
            _strSearch2StockOpname = value
        End Set
    End Property
    Public Property strSearch3StockOpname As String
        Get
            strSearch3StockOpname = _strSearch3StockOpname
        End Get
        Set(ByVal value As String)
            _strSearch3StockOpname = value
        End Set
    End Property
    Public Property dtStockOpname As DataTable
        Get
            dtStockOpname = _dtStockOpname
        End Get
        Set(ByVal value As DataTable)
            _dtStockOpname = value
        End Set
    End Property
#End Region

#Region "Audit Trail"
    Public Function CreateAccessTrailStockOpname(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByStockOpname
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateStockOpname
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageStockOpname
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionStockOpname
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

    Public Function CreateActionTrailStockOpname(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageStockOpname
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeStockOpname
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByStockOpname
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateStockOpname
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionStockOpname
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
#End Region

#Region "Retrieve"
    Public Function RetrieveStockOpnameSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1StockOpname
            SqlCmd.Parameters.Add("@DateStart", SqlDbType.VarChar, 50).Value = _strSearch2StockOpname
            SqlCmd.Parameters.Add("@DateEnd", SqlDbType.VarChar, 50).Value = _strSearch3StockOpname
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermStockOpname
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageStockOpname
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermStockOpname
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "StockOpnameHeader_RetrieveBySearch @Code,@DateStart,@DateEnd,@SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveStockOpnamePopSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1StockOpname
            SqlCmd.Parameters.Add("@Warehouse", SqlDbType.VarChar, 50).Value = _strSearch2StockOpname
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermStockOpname
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageStockOpname
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermStockOpname
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "StockOpnameHeaderPop_RetrieveBySearch @Code,@Warehouse,@SearchTerm, @CurrentPage, @OrderTerm"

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

    Public Function RetrieveStockOpname(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermStockOpname
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageStockOpname
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermStockOpname
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StockOpnameHeader_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveStockOpnamebypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrStockOpnameHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StockOpnameHeader_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("StockOpnameCode")) Then _StockOpnameCode = SqlDr("StockOpnameCode")
                If Not IsDBNull(SqlDr("StockOpnameDate")) Then _StockOpnameDate = SqlDr("StockOpnameDate")
                If Not IsDBNull(SqlDr("Fk_MsWarehouse")) Then _FkWarehouse = SqlDr("Fk_MsWarehouse")
                If Not IsDBNull(SqlDr("WarehouseName")) Then _WarehouseName = SqlDr("WarehouseName")
                If Not IsDBNull(SqlDr("CreatedBySOP")) Then _CreatorByOpname = SqlDr("CreatedBySOP")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDate = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("LastApprovedBySOP")) Then _LastEditorByOpname = SqlDr("LastApprovedBySOP")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDate = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("ApprovalStatus_SOP")) Then _ApprovalStatusopname = SqlDr("ApprovalStatus_SOP")
                If Not IsDBNull(SqlDr("ApprovalRemarks_SOP")) Then _ApprovalRemaksopname = SqlDr("ApprovalRemarks_SOP")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveStockOpnameDetailDataSet(ByRef dtset As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Warehouse", SqlDbType.BigInt).Value = _FkWarehouse
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StockOpnameDetail_RetrieveRemains @Warehouse"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dtset)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveStockOpnameDetail(ByRef dtset As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk", SqlDbType.BigInt).Value = _Pk_TrStockOpnameHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StockOpnameDetail_Retrieve @Fk"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dtset)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
#End Region

#Region "Insert"
    Public Function CreateStockOpname(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@StockOpnameCode", SqlDbType.VarChar, 50).Value = _StockOpnameCode
            SqlCmd.Parameters.Add("@StockOpnameDate", SqlDbType.DateTime).Value = _StockOpnameDate
            SqlCmd.Parameters.Add("@FkWarehouse", SqlDbType.BigInt).Value = _FkWarehouse
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByStockOpname
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionStockOpname

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StockOpnameHeader_Insert @StockOpnameCode,@StockOpnameDate,@FkWarehouse,@PIC,@PICPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_TrStockOpnameHeader = Convert.ToInt64(SqlDr("Result"))
            End While

            SqlDr.Close()

            If _Pk_TrStockOpnameHeader = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            For i As Integer = 0 To _dtStockOpname.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkStockOpnameHeader", SqlDbType.BigInt).Value = _Pk_TrStockOpnameHeader
                SqlCmd.Parameters.Add("@FkWarehouseStock", SqlDbType.BigInt).Value = _dtStockOpname.Rows(i).Item("Pk_WarehouseStock").ToString
                SqlCmd.Parameters.Add("@Stock", SqlDbType.Int).Value = _dtStockOpname.Rows(i).Item("Stock").ToString
                SqlCmd.Parameters.Add("@ActualStock", SqlDbType.Int).Value = _dtStockOpname.Rows(i).Item("ActualStock").ToString '_Qty
                SqlCmd.Parameters.Add("@Difference", SqlDbType.Int).Value = _dtStockOpname.Rows(i).Item("Difference").ToString

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "StockOpnameDetail_Insert @FkStockOpnameHeader, @FkWarehouseStock, @Stock, @ActualStock, @Difference"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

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
    Public Function EditStockOpname(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrStockOpnameHeader
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByStockOpname
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionStockOpname

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StockOpnameHeader_Edit @Pk,@PIC,@PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_TrStockOpnameHeader = Convert.ToInt64(SqlDr("Result"))
            End While

            SqlDr.Close()

            If _Pk_TrStockOpnameHeader = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkStockOpnameHeader", SqlDbType.BigInt).Value = _Pk_TrStockOpnameHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StockOpnameDetail_Delete @FkStockOpnameHeader"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtStockOpname.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkStockOpnameHeader", SqlDbType.BigInt).Value = _Pk_TrStockOpnameHeader
                SqlCmd.Parameters.Add("@FkWarehouseStock", SqlDbType.BigInt).Value = _dtStockOpname.Rows(i).Item("Fk_TrWarehouseStock").ToString
                SqlCmd.Parameters.Add("@Stock", SqlDbType.Int).Value = _dtStockOpname.Rows(i).Item("Stock").ToString
                SqlCmd.Parameters.Add("@ActualStock", SqlDbType.Int).Value = _dtStockOpname.Rows(i).Item("ActualStock").ToString '_Qty
                SqlCmd.Parameters.Add("@Difference", SqlDbType.Int).Value = _dtStockOpname.Rows(i).Item("Difference").ToString

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "StockOpnameDetail_Insert @FkStockOpnameHeader, @FkWarehouseStock, @Stock, @ActualStock, @Difference"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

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

#Region "Approval"
    Public Function ApproveOpname(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrStockOpnameHeader
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorOpname
            'SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionOpname
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemaksopname
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StockOpnameHeader_Approve @Pk, @PIC, @PICPosition, @ApprovalRemarks"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_TrStockOpnameHeader = SqlDr("Result")
            End While
            SqlDr.Close()

            If _Pk_TrStockOpnameHeader = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function PendingOpname(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrStockOpnameHeader
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorOpname
            'SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionOpname
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemaksopname
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StockOpnameHeader_Pending @Pk, @PIC, @PICPosition, @ApprovalRemarks"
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

    Public Function RejectOpname(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrStockOpnameHeader
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorOpname
            'SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionOpname
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemaksopname
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StockOpnameHeader_Reject @Pk, @PIC, @PICPosition, @ApprovalRemarks"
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
    Public Function RemoveStockOpname(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrStockOpnameHeader
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByStockOpname
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StockOpnameHeader_Delete @Pk, @PIC"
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
