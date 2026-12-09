Imports System.Data.SqlClient
Imports System.Configuration
'DM
Public Class ClsMutationInOut
    Dim _IBSConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString()

    Dim _Pk_TrMutationInOutHeader As Int64
    Dim _MutationInOutCode As String
    Dim _MutationInOutDate As DateTime
    Dim _Fk_MsPlant As Int64
    Dim _PlantName As String
    Dim _Fk_MsSourceWarehouse As Int64
    Dim _SourceWarehouse As String
    Dim _Fk_MsDestinationWarehouse As Int64
    Dim _DestinationWarehouse As String
    Dim _Fk_MsRack As Int64
    Dim _RackName As String
    Dim _MutationInOutDescription As String
    Dim _SendDate_MutationInOut As DateTime
    Dim _SendRemarks_MutationInOut As String
    Dim _ReceiveDate_MutationInOut As DateTime
    Dim _ReceiveRemarks_MutationInOut As String
    Dim _Status_MutationInOut As String
    Dim _ApprovalStatus_MutationInOut As String
    Dim _ApprovalLevel_MutationInOut As Integer
    Dim _ApproverPosition_MutationInOut As Int64
    Dim _AlternatePosition_MutationInOut As Int64
    Dim _ApprovalRemarks_MutationInOut As String
    Dim _PICByPositionMutationInOut As Int64
    Dim _PICByMutationInOut As Int64
    Dim _PICCreateBy As String
    Dim _PICApproveByMutationInOut As Int64
    Dim _PICNameApprove As String
    Dim _PICDateApprove As DateTime
    Dim _PICDateMutationInOut As DateTime
    Dim _PageMutationInOut As String
    Dim _TypeMutationInOut As String
    Dim _DescriptionMutationInOut As String
    Dim _SearchTermMutationInOut As String
    Dim _CurrentPageMutationInOut As Integer
    Dim _ResultMutationInOut As Integer
    Dim _OrderTermMutationInOut As String
    Dim _strSearch1MutationInOut As String
    Dim _strSearch2MutationInOut As String
    Dim _strSearch3MutationInOut As String
    Dim _dtMutationInOut As DataTable
    Dim _Pk_WarehouseStock As Int64
    Dim _Fk_MsPurchasePart As Int64
    Dim _Fk_MsItem As Int64
    Dim _WarehouseName As String
    Dim _WarehouseStockName As String
    Dim _QuantityStock As Integer
    Dim _Fk_MsUOM As Int64
    Dim _UomName As String
    Dim _Density As Integer
    Dim _Value As Decimal

#Region "Property"
    Public Property Pk_TrMutationInOutHeader As Int64
        Get
            Pk_TrMutationInOutHeader = _Pk_TrMutationInOutHeader
        End Get
        Set(ByVal value As Int64)
            _Pk_TrMutationInOutHeader = value
        End Set
    End Property
    Public Property MutationInOutCode As String
        Get
            MutationInOutCode = _MutationInOutCode
        End Get
        Set(ByVal value As String)
            _MutationInOutCode = value
        End Set
    End Property
    Public Property MutationInOutDate As DateTime
        Get
            MutationInOutDate = _MutationInOutDate
        End Get
        Set(ByVal value As DateTime)
            _MutationInOutDate = value
        End Set
    End Property
    Public Property Fk_MsPlant As Int64
        Get
            Fk_MsPlant = _Fk_MsPlant
        End Get
        Set(ByVal value As Int64)
            _Fk_MsPlant = value
        End Set
    End Property
    Public Property PlantName As String
        Get
            PlantName = _PlantName
        End Get
        Set(ByVal value As String)
            _PlantName = value
        End Set
    End Property

    Public Property Fk_MsSourceWarehouse As Int64
        Get
            Fk_MsSourceWarehouse = _Fk_MsSourceWarehouse
        End Get
        Set(ByVal value As Int64)
            _Fk_MsSourceWarehouse = value
        End Set
    End Property
    Public Property SourceWarehouse As String
        Get
            SourceWarehouse = _SourceWarehouse
        End Get
        Set(ByVal value As String)
            _SourceWarehouse = value
        End Set
    End Property
    Public Property Fk_MsDestinationWarehouse As Int64
        Get
            Fk_MsDestinationWarehouse = _Fk_MsDestinationWarehouse
        End Get
        Set(ByVal value As Int64)
            _Fk_MsDestinationWarehouse = value
        End Set
    End Property
    Public Property DestinationWarehouse As String
        Get
            DestinationWarehouse = _DestinationWarehouse
        End Get
        Set(ByVal value As String)
            _DestinationWarehouse = value
        End Set
    End Property
    Public Property Fk_MsRack As Int64
        Get
            Fk_MsRack = _Fk_MsRack
        End Get
        Set(ByVal value As Int64)
            _Fk_MsRack = value
        End Set
    End Property
    Public Property RackName As String
        Get
            RackName = _RackName
        End Get
        Set(ByVal value As String)
            _RackName = value
        End Set
    End Property
    Public Property MutationInOutDescription As String
        Get
            MutationInOutDescription = _MutationInOutDescription
        End Get
        Set(ByVal value As String)
            _MutationInOutDescription = value
        End Set
    End Property
    Public Property SendDate_MutationInOut As DateTime
        Get
            SendDate_MutationInOut = _SendDate_MutationInOut
        End Get
        Set(ByVal value As DateTime)
            _SendDate_MutationInOut = value
        End Set
    End Property
    Public Property SendRemarks_MutationInOut As String
        Get
            SendRemarks_MutationInOut = _SendRemarks_MutationInOut
        End Get
        Set(ByVal value As String)
            _SendRemarks_MutationInOut = value
        End Set
    End Property
    Public Property ReceiveDate_MutationInOut As DateTime
        Get
            ReceiveDate_MutationInOut = _ReceiveDate_MutationInOut
        End Get
        Set(ByVal value As DateTime)
            _ReceiveDate_MutationInOut = value
        End Set
    End Property
    Public Property ReceiveRemarks_MutationInOut As String
        Get
            ReceiveRemarks_MutationInOut = _ReceiveRemarks_MutationInOut
        End Get
        Set(ByVal value As String)
            _ReceiveRemarks_MutationInOut = value
        End Set
    End Property
    Public Property Status_MutationInOut As String
        Get
            Status_MutationInOut = _Status_MutationInOut
        End Get
        Set(ByVal value As String)
            _Status_MutationInOut = value
        End Set
    End Property
    Public Property ApprovalStatus_MutationInOut As String
        Get
            ApprovalStatus_MutationInOut = _ApprovalStatus_MutationInOut
        End Get
        Set(ByVal value As String)
            _ApprovalStatus_MutationInOut = value
        End Set
    End Property
    Public Property ApprovalLevel_MutationInOut As Integer
        Get
            ApprovalLevel_MutationInOut = _ApprovalLevel_MutationInOut
        End Get
        Set(ByVal value As Integer)
            _ApprovalLevel_MutationInOut = value
        End Set
    End Property
    Public Property ApproverPosition_MutationInOut As Int64
        Get
            ApproverPosition_MutationInOut = _ApproverPosition_MutationInOut
        End Get
        Set(ByVal value As Int64)
            _ApproverPosition_MutationInOut = value
        End Set
    End Property
    Public Property AlternatePosition_MutationInOut As Int64
        Get
            AlternatePosition_MutationInOut = _AlternatePosition_MutationInOut
        End Get
        Set(ByVal value As Int64)
            _AlternatePosition_MutationInOut = value
        End Set
    End Property
    Public Property ApprovalRemarks_MutationInOut As String
        Get
            ApprovalRemarks_MutationInOut = _ApprovalRemarks_MutationInOut
        End Get
        Set(ByVal value As String)
            _ApprovalRemarks_MutationInOut = value
        End Set
    End Property
    Public Property PICByPositionMutationInOut As Int64
        Get
            PICByPositionMutationInOut = _PICByPositionMutationInOut
        End Get
        Set(ByVal value As Int64)
            _PICByPositionMutationInOut = value
        End Set
    End Property
    Public Property PICByMutationInOut As Int64
        Get
            PICByMutationInOut = _PICByMutationInOut
        End Get
        Set(ByVal value As Int64)
            _PICByMutationInOut = value
        End Set
    End Property
    Public Property PICCreateBy As String
        Get
            PICCreateBy = _PICCreateBy
        End Get
        Set(ByVal value As String)
            _PICCreateBy = value
        End Set
    End Property
    Public Property PICApproveByMutationInOut As Int64
        Get
            PICApproveByMutationInOut = _PICApproveByMutationInOut
        End Get
        Set(ByVal value As Int64)
            _PICApproveByMutationInOut = value
        End Set
    End Property
    Public Property PICNameApprove As String
        Get
            PICNameApprove = _PICNameApprove
        End Get
        Set(ByVal value As String)
            _PICNameApprove = value
        End Set
    End Property
    Public Property PICDateApprove As DateTime
        Get
            PICDateApprove = _PICDateApprove
        End Get
        Set(ByVal value As DateTime)
            _PICDateApprove = value
        End Set
    End Property
    Public Property PICDateMutationInOut As DateTime
        Get
            PICDateMutationInOut = _PICDateMutationInOut
        End Get
        Set(ByVal value As DateTime)
            _PICDateMutationInOut = value
        End Set
    End Property
    Public Property PageMutationInOut As String
        Get
            PageMutationInOut = _PageMutationInOut
        End Get
        Set(ByVal value As String)
            _PageMutationInOut = value
        End Set
    End Property
    Public Property TypeMutationInOut As String
        Get
            TypeMutationInOut = _TypeMutationInOut
        End Get
        Set(ByVal value As String)
            _TypeMutationInOut = value
        End Set
    End Property
    Public Property DescriptionMutationInOut As String
        Get
            DescriptionMutationInOut = _DescriptionMutationInOut
        End Get
        Set(ByVal value As String)
            _DescriptionMutationInOut = value
        End Set
    End Property
    Public Property SearchTermMutationInOut As String
        Get
            SearchTermMutationInOut = _SearchTermMutationInOut
        End Get
        Set(ByVal value As String)
            _SearchTermMutationInOut = value
        End Set
    End Property
    Public Property CurrentPageMutationInOut As Integer
        Get
            CurrentPageMutationInOut = _CurrentPageMutationInOut
        End Get
        Set(ByVal value As Integer)
            _CurrentPageMutationInOut = value
        End Set
    End Property
    Public Property ResultMutationInOut As Integer
        Get
            ResultMutationInOut = _ResultMutationInOut
        End Get
        Set(ByVal value As Integer)
            _ResultMutationInOut = value
        End Set
    End Property
    Public Property OrderTermMutationInOut As String
        Get
            OrderTermMutationInOut = _OrderTermMutationInOut
        End Get
        Set(ByVal value As String)
            _OrderTermMutationInOut = value
        End Set
    End Property
    Public Property strSearch1MutationInOut As String
        Get
            strSearch1MutationInOut = _strSearch1MutationInOut
        End Get
        Set(ByVal value As String)
            _strSearch1MutationInOut = value
        End Set
    End Property
    Public Property strSearch2MutationInOut As String
        Get
            strSearch2MutationInOut = _strSearch2MutationInOut
        End Get
        Set(ByVal value As String)
            _strSearch2MutationInOut = value
        End Set
    End Property
    Public Property strSearch3MutationInOut As String
        Get
            strSearch3MutationInOut = _strSearch3MutationInOut
        End Get
        Set(ByVal value As String)
            _strSearch3MutationInOut = value
        End Set
    End Property
    Public Property dtMutationInOut As DataTable
        Get
            dtMutationInOut = _dtMutationInOut
        End Get
        Set(ByVal value As DataTable)
            _dtMutationInOut = value
        End Set
    End Property
    Public Property Pk_WarehouseStock As Int64
        Get
            Pk_WarehouseStock = _Pk_WarehouseStock
        End Get
        Set(ByVal value As Int64)
            _Pk_WarehouseStock = value
        End Set
    End Property
    Public Property Fk_MsPurchasePart As Int64
        Get
            Fk_MsPurchasePart = _Fk_MsPurchasePart
        End Get
        Set(ByVal value As Int64)
            _Fk_MsPurchasePart = value
        End Set
    End Property
    Public Property Fk_MsItem As Int64
        Get
            Fk_MsItem = _Fk_MsItem
        End Get
        Set(ByVal value As Int64)
            _Fk_MsItem = value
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
    Public Property WarehouseStockName As String
        Get
            WarehouseStockName = _WarehouseStockName
        End Get
        Set(ByVal value As String)
            _WarehouseStockName = value
        End Set
    End Property
    Public Property QuantityStock As Integer
        Get
            QuantityStock = _QuantityStock
        End Get
        Set(ByVal value As Integer)
            _QuantityStock = value
        End Set
    End Property
    Public Property Fk_MsUOM As Int64
        Get
            Fk_MsUOM = _Fk_MsUOM
        End Get
        Set(ByVal value As Int64)
            _Fk_MsUOM = value
        End Set
    End Property
    Public Property UomName As String
        Get
            UomName = _UomName
        End Get
        Set(ByVal value As String)
            _UomName = value
        End Set
    End Property
    Public Property Density As Decimal
        Get
            Density = _Density
        End Get
        Set(ByVal value As Decimal)
            _Density = value
        End Set
    End Property
    Public Property Value As Decimal
        Get
            Value = _Value
        End Get
        Set(ByVal value As Decimal)
            _Value = value
        End Set
    End Property
#End Region

#Region "Audit Trail"
    Public Function CreateAccessTrailMutationInOut(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByMutationInOut
            SqlCmd.Parameters.Add("@PICDate ", SqlDbType.DateTime).Value = _PICDateMutationInOut
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageMutationInOut
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionMutationInOut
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
    Public Function CreateActionTrailMutationInOut(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageMutationInOut
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeMutationInOut
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByMutationInOut
            SqlCmd.Parameters.Add("@PICDate ", SqlDbType.DateTime).Value = _PICDateMutationInOut
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionMutationInOut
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

#Region "Retrieve"
    Public Function RetrieveMutationInOutSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 20).Value = _strSearch1MutationInOut
            SqlCmd.Parameters.Add("@StartDate", SqlDbType.VarChar, 50).Value = _strSearch2MutationInOut
            SqlCmd.Parameters.Add("@EndDate", SqlDbType.VarChar, 50).Value = _strSearch3MutationInOut
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermMutationInOut
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageMutationInOut
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermMutationInOut
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "MutationInOutHeader_RetrieveBySearch @Code,@StartDate,@EndDate, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveMutationInOut(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermMutationInOut
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageMutationInOut
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermMutationInOut
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MutationInOutHeader_RetrieveAll  @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveMutationInOutDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkMutationInOutHeader", SqlDbType.BigInt).Value = _Pk_TrMutationInOutHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MutationInOutDetail_RetrievebyPk @FkMutationInOutHeader"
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
    Public Function RetrieveMutationInOutByPk(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrMutationInOutHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MutationInOutHeader_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader
            If dr.HasRows = True Then
                While dr.Read
                    If Not IsDBNull(dr("MutationInOutCode")) Then _MutationInOutCode = dr("MutationInOutCode")
                    If Not IsDBNull(dr("MutationInOutDate")) Then _MutationInOutDate = dr("MutationInOutDate")
                    If Not IsDBNull(dr("Fk_MsPlant")) Then _Fk_MsPlant = dr("Fk_MsPlant")
                    If Not IsDBNull(dr("BranchName")) Then _PlantName = dr("BranchName")
                    If Not IsDBNull(dr("Fk_MsSourceWarehouse")) Then _Fk_MsSourceWarehouse = dr("Fk_MsSourceWarehouse")
                    If Not IsDBNull(dr("SourceWarehouse")) Then _SourceWarehouse = dr("SourceWarehouse")
                    If Not IsDBNull(dr("Fk_MsDestinationWarehouse")) Then _Fk_MsDestinationWarehouse = dr("Fk_MsDestinationWarehouse")
                    If Not IsDBNull(dr("DestinationWarehouse")) Then _DestinationWarehouse = dr("DestinationWarehouse")
                    If Not IsDBNull(dr("Fk_MsRack")) Then _Fk_MsRack = dr("Fk_MsRack")
                    If Not IsDBNull(dr("RackName")) Then _RackName = dr("RackName")
                    If Not IsDBNull(dr("Description")) Then _MutationInOutDescription = dr("Description")
                    If Not IsDBNull(dr("CreatedBy")) Then _PICCreateBy = dr("CreatedBy")
                    If Not IsDBNull(dr("LastApprovedBy")) Then _PICNameApprove = dr("LastApprovedBy")
                    If Not IsDBNull(dr("LastEditorDate")) Then _PICDateApprove = dr("LastEditorDate")
                    If Not IsDBNull(dr("ApprovalRemarks_MutationInOut")) Then _ApprovalRemarks_MutationInOut = dr("ApprovalRemarks_MutationInOut")
                    If Not IsDBNull(dr("ApprovalStatus_MutationInOut")) Then _ApprovalStatus_MutationInOut = dr("ApprovalStatus_MutationInOut")
                    If Not IsDBNull(dr("Status_MutationInOut")) Then _Status_MutationInOut = dr("Status_MutationInOut")
                    If Not IsDBNull(dr("SendDate_MutationInOut")) Then _SendDate_MutationInOut = dr("SendDate_MutationInOut")
                    If Not IsDBNull(dr("SendRemarks_MutationInOut")) Then _SendRemarks_MutationInOut = dr("SendRemarks_MutationInOut")
                    If Not IsDBNull(dr("ReceiveDate_MutationInOut")) Then _ReceiveDate_MutationInOut = dr("ReceiveDate_MutationInOut")
                    If Not IsDBNull(dr("ReceiveRemarks_MutationInOut")) Then _ReceiveRemarks_MutationInOut = dr("ReceiveRemarks_MutationInOut")

                End While
            End If
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveWarehouseStockByPk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_WarehouseStock
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "WarehouseStock_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("WarehouseName")) Then _SourceWarehouse = dr("WarehouseName")
                If Not IsDBNull(dr("WarehouseStockName")) Then _WarehouseStockName = dr("WarehouseStockName")
                If Not IsDBNull(dr("QuantityStock")) Then _QuantityStock = dr("QuantityStock")
                If Not IsDBNull(dr("Fk_MsUOM")) Then _Fk_MsUOM = dr("Fk_MsUOM")
                If Not IsDBNull(dr("UomName")) Then _UomName = dr("UomName")
                If Not IsDBNull(dr("Density")) Then _Density = dr("Density")
                If Not IsDBNull(dr("Value")) Then _Value = dr("Value")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveWarehouseMutationInOutSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@WarehouseStockCode", SqlDbType.VarChar, 20).Value = _strSearch1MutationInOut
            SqlCmd.Parameters.Add("@WarehouseStockName", SqlDbType.VarChar, 20).Value = _strSearch2MutationInOut
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermMutationInOut
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageMutationInOut
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermMutationInOut
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "WarehouseStock_RetrieveBySearchPopUp @WarehouseStockCode, @WarehouseStockName, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveWarehouseMutationInOut(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermMutationInOut
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageMutationInOut
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermMutationInOut
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "WarehouseStock_RetrieveAll  @SearchTerm, @CurrentPage, @OrderTerm"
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

#Region "Insert"
    Public Function CreateMutationInOut(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim Sqldr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@MutationInOutCode", SqlDbType.VarChar, 50).Value = _MutationInOutCode
            SqlCmd.Parameters.Add("@MutationInOutDate", SqlDbType.DateTime).Value = _MutationInOutDate
            SqlCmd.Parameters.Add("@Plant", SqlDbType.BigInt).Value = _Fk_MsPlant
            SqlCmd.Parameters.Add("@SourceWarehouse", SqlDbType.BigInt).Value = _Fk_MsSourceWarehouse
            SqlCmd.Parameters.Add("@DestinationWarehouse", SqlDbType.BigInt).Value = _Fk_MsDestinationWarehouse
            SqlCmd.Parameters.Add("@Rack", SqlDbType.BigInt).Value = _Fk_MsRack
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _MutationInOutDescription
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICByPositionMutationInOut
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByMutationInOut
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MutationInOutHeader_Insert @MutationInOutCode,@MutationInOutDate,@Plant,@SourceWarehouse,@DestinationWarehouse,@Rack,@Description,@PICPosition,@PIC"
            SqlCmd.Connection = SqlConn
            Sqldr = SqlCmd.ExecuteReader()

            While Sqldr.Read
                If Not IsDBNull(Sqldr("Result")) Then _Pk_TrMutationInOutHeader = Convert.ToInt32(Sqldr("Result"))
            End While
            Sqldr.Close()

            If _Pk_TrMutationInOutHeader = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            For i As Integer = 0 To _dtMutationInOut.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@MutationInOutHeader", SqlDbType.BigInt).Value = _Pk_TrMutationInOutHeader
                SqlCmd.Parameters.Add("@WarehouseStock", SqlDbType.BigInt).Value = _dtMutationInOut.Rows(i).Item("Fk_TrWarehouseStock")
                SqlCmd.Parameters.Add("@Value", SqlDbType.Decimal).Value = _dtMutationInOut.Rows(i).Item("Value")
                SqlCmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = _dtMutationInOut.Rows(i).Item("Quantity")
                SqlCmd.Parameters.Add("@UomQuantity", SqlDbType.BigInt).Value = _dtMutationInOut.Rows(i).Item("Fk_UomQuantity")
                SqlCmd.Parameters.Add("@Density", SqlDbType.Int).Value = _dtMutationInOut.Rows(i).Item("Density")
                SqlCmd.Parameters.Add("@TotalValue", SqlDbType.Decimal).Value = _dtMutationInOut.Rows(i).Item("TotalValue")
                SqlCmd.Parameters.Add("@Remarks", SqlDbType.VarChar, 255).Value = _dtMutationInOut.Rows(i).Item("Remarks").ToString()
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "MutationInOutDetail_Insert @MutationInOutHeader,@WarehouseStock,@Value,@Quantity,@UomQuantity,@Density,@TotalValue,@Remarks"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            'For i As Integer = 0 To _dtMutationInOut.Rows.Count - 1
            '    SqlCmd.Parameters.Clear()
            '    SqlCmd.Parameters.Add("@MutationInOutHeader", SqlDbType.BigInt).Value = _Pk_TrMutationInOutHeader
            '    SqlCmd.Parameters.Add("@MutationInOutHistoryDate", SqlDbType.DateTime).Value = _MutationInOutDate
            '    SqlCmd.Parameters.Add("@DestinationWarehouse", SqlDbType.BigInt).Value = _Fk_MsDestinationWarehouseMutationInOut
            '    SqlCmd.Parameters.Add("@MaterialCode", SqlDbType.VarChar, 50).Value = _dtMutationInOut.Rows(i).Item("MaterialCode").ToString()
            '    SqlCmd.Parameters.Add("@MaterialName", SqlDbType.VarChar, 50).Value = _dtMutationInOut.Rows(i).Item("MaterialName").ToString()
            '    SqlCmd.Parameters.Add("@CurrentAmount", SqlDbType.Int).Value = _dtMutationInOut.Rows(i).Item("CurrentAmount").ToString()
            '    SqlCmd.Parameters.Add("@MutationInOut", SqlDbType.Int).Value = _dtMutationInOut.Rows(i).Item("Quantity").ToString()
            '    SqlCmd.Parameters.Add("@TotalAmount", SqlDbType.Int).Value = _dtMutationInOut.Rows(i).Item("TotalAmount").ToString()
            '    SqlCmd.CommandType = CommandType.Text
            '    SqlCmd.CommandText = "MutationInOutHistory_Insert @MutationInOutHeader,@MutationInOutHistoryDate,@DestinationWarehouse,@MaterialCode,@MaterialName,@CurrentAmount,@MutationInOut,@TotalAmount"
            '    SqlCmd.Connection = SqlConn
            '    SqlCmd.ExecuteNonQuery()
            'Next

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
    Public Function EditMutationInOut(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsdata As New DataSet
        Dim Dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrMutationInOutHeader
            SqlCmd.Parameters.Add("@Plant", SqlDbType.BigInt).Value = _Fk_MsPlant
            SqlCmd.Parameters.Add("@SourceWarehouse", SqlDbType.BigInt).Value = _Fk_MsSourceWarehouse
            SqlCmd.Parameters.Add("@DestinationWarehouse", SqlDbType.BigInt).Value = _Fk_MsDestinationWarehouse
            SqlCmd.Parameters.Add("@Rack", SqlDbType.BigInt).Value = _Fk_MsRack
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _MutationInOutDescription
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICByPositionMutationInOut
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByMutationInOut
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MutationInOutHeader_Edit @Pk,@Plant,@SourceWarehouse,@DestinationWarehouse,@Rack,@Description,@PICPosition,@PIC"
            SqlCmd.Connection = SqlConn
            Dr = SqlCmd.ExecuteReader

            While Dr.Read
                If Not IsDBNull(Dr("Result")) Then _Pk_TrMutationInOutHeader = Dr("Result")
            End While

            Dr.Close()

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrMutationInOutHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MutationInOutDetail_Delete @Pk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtMutationInOut.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@MutationInOutHeader", SqlDbType.BigInt).Value = _Pk_TrMutationInOutHeader
                SqlCmd.Parameters.Add("@WarehouseStock", SqlDbType.BigInt).Value = _dtMutationInOut.Rows(i).Item("Fk_TrWarehouseStock")
                SqlCmd.Parameters.Add("@Value", SqlDbType.Decimal).Value = _dtMutationInOut.Rows(i).Item("Value")
                SqlCmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = _dtMutationInOut.Rows(i).Item("Quantity")
                SqlCmd.Parameters.Add("@UomQuantity", SqlDbType.BigInt).Value = _dtMutationInOut.Rows(i).Item("Fk_UomQuantity")
                SqlCmd.Parameters.Add("@Density", SqlDbType.Int).Value = _dtMutationInOut.Rows(i).Item("Density")
                SqlCmd.Parameters.Add("@TotalValue", SqlDbType.Decimal).Value = _dtMutationInOut.Rows(i).Item("TotalValue")
                SqlCmd.Parameters.Add("@Remarks", SqlDbType.VarChar, 255).Value = _dtMutationInOut.Rows(i).Item("Remarks").ToString()
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "MutationInOutDetail_Insert @MutationInOutHeader,@WarehouseStock,@Value,@Quantity,@UomQuantity,@Density,@TotalValue,@Remarks"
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

#Region "Delete"
    Public Function RemoveMutationInOut(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrMutationInOutHeader
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByMutationInOut
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MutationInOutHeader_Delete @Pk, @PIC"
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

#Region "Approval"
    Public Function ApproveMutationInOut(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrMutationInOutHeader
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByMutationInOut
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICByPositionMutationInOut
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarks_MutationInOut
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MutationInOutHeader_Approve @Pk, @PIC, @PICPosition, @ApprovalRemarks"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_TrMutationInOutHeader = SqlDr("Result")
            End While
            SqlDr.Close()

            If _Pk_TrMutationInOutHeader = 0 Then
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

    Public Function PendingMutationInOut(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrMutationInOutHeader
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByMutationInOut
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICByPositionMutationInOut
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarks_MutationInOut
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MutationInOutHeader_Pending @Pk, @PIC, @PICPosition, @ApprovalRemarks"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_TrMutationInOutHeader = SqlDr("Result")
            End While
            SqlDr.Close()

            If _Pk_TrMutationInOutHeader = 0 Then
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

    Public Function RejectMutationInOut(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrMutationInOutHeader
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByMutationInOut
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICByPositionMutationInOut
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarks_MutationInOut
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MutationInOutHeader_Reject @Pk, @PIC, @PICPosition, @ApprovalRemarks"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_TrMutationInOutHeader = SqlDr("Result")
            End While
            SqlDr.Close()

            If _Pk_TrMutationInOutHeader = 0 Then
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
#End Region

#Region "Send Receive"
    Public Function SendMutationInOut(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrMutationInOutHeader
            SqlCmd.Parameters.Add("@SendDate", SqlDbType.DateTime).Value = _SendDate_MutationInOut
            SqlCmd.Parameters.Add("@SendRemarks", SqlDbType.VarChar, 250).Value = _SendRemarks_MutationInOut
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MutationInOutHeader_Send @Pk, @SendDate,@SendRemarks"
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

    Public Function ReceiveMutationInOut(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrMutationInOutHeader
            SqlCmd.Parameters.Add("@ReceiveDate", SqlDbType.DateTime).Value = _ReceiveDate_MutationInOut
            SqlCmd.Parameters.Add("@ReceiveRemarks", SqlDbType.VarChar, 250).Value = _ReceiveRemarks_MutationInOut
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MutationInOutHeader_Receive @Pk, @ReceiveDate,@ReceiveRemarks"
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
