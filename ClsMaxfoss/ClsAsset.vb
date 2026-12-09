Imports System.Data.SqlClient
Imports System.Configuration


Public Class ClsAsset

    Dim _IBSConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString()

    'Asset Registration'
    Dim _Pk_TrAssetRegistration As Int64
    Dim _AssetRegistrationCode As String
    Dim _AssetRegistrationName As String
    Dim _AssetRegistrationDate As DateTime
    Dim _AssetRegistrationYear As Integer
    Dim _Fk_MsPlantAssetRegistration As Int64
    Dim _PlantCodeAssetRegistration As String
    Dim _PlantNameAssetRegistration As String
    Dim _AssetRegistrationCategory As String
    Dim _AssetRegistrationPrice As Decimal
    Dim _AssetRegistrationDurability As Integer
    Dim _AssetRegistrationUser As String
    Dim _AssetRegistrationStatus As String
    Dim _AssetRegistrationModifiedStatus As String
    Dim _AssetRegistrationDescription As String
    Dim _PICByAssetRegistration As Int64
    Dim _PICDateAssetRegistration As DateTime
    Dim _PageAssetRegistration As String
    Dim _TypeAssetRegistration As String
    Dim _DescriptionAssetRegistration As String
    Dim _SearchTermAssetRegistration As String
    Dim _CurrentPageAssetRegistration As Integer
    Dim _ResultAssetRegistration As Integer
    Dim _OrderTermAssetRegistration As String
    Dim _strSearch1AssetRegistration As String
    Dim _strSearch2AssetRegistration As String

    'Asset Mutation'
    Dim _Pk_TrAssetMutation As Int64
    Dim _Code_AssetMutation As String
    Dim _Date_AssetMutation As DateTime
    Dim _Fk_TrAssetRegistrationMutation As Int64
    Dim _Code_FixedAssetMutation As String
    Dim _Name_FixedAssetMutation As String
    Dim _Fk_MsPlantAssetMutation As Int64
    Dim _Plant_FixedAssetMutation As String
    Dim _DestinationUser_AssetMutation As String
    Dim _DestinationPlant_AssetMutation As Int64
    Dim _DestinationPlantName_AssetMutation As String
    Dim _SendDate_AssetMutation As DateTime
    Dim _SendRemarks_AssetMutation As String
    Dim _ReceiveDate_AssetMutation As DateTime
    Dim _ReceiveRemarks_AssetMutation As String
    Dim _Status_AssetMutation As String
    Dim _Description_AssetMutation As String
    Dim _ApprovalStatus_AssetMutation As String
    Dim _ApprovalLevel_AssetMutation As Integer
    Dim _ApproverPosition_AssetMutation As Int64
    Dim _AlternatePosition_AssetMutation As Int64
    Dim _ApprovalRemarks_AssetMutation As String
    Dim _PICByAssetMutation As Int64
    Dim _PICCreateByAssetMutation As String
    Dim _PICApproveByAssetMutation As Int64
    Dim _PICNameApproveAssetMutation As String
    Dim _PICDateApproveAssetMutation As DateTime
    Dim _PICPositionAssetMutation As Int64
    Dim _PICDateAssetMutation As DateTime
    Dim _PageAssetMutation As String
    Dim _TypeAssetMutation As String
    Dim _DescriptionAssetMutation As String
    Dim _SearchTermAssetMutation As String
    Dim _CurrentPageAssetMutation As Integer
    Dim _ResultAssetMutation As Integer
    Dim _OrderTermAssetMutation As String
    Dim _strSearch1AssetMutation As String
    Dim _strSearch2AssetMutation As String
    Dim _strSearch3AssetMutation As String

    'Intangible Asset'

    Dim _Pk_TrIntangibleAsset As Int64
    Dim _IntangibleAssetCode As String
    Dim _IntangibleAssetDate As DateTime
    Dim _IntangibleAssetName As String
    Dim _IntangibleAssetValue As Decimal
    Dim _IntangibleAssetMonth As Integer
    Dim _IntangibleAssetDescription As String
    Dim _dtIntangibleAsset As DataTable
    Dim _IntangibleAssetClosing As Boolean
    Dim _IntangibleAssetClosingDetail As String
    Dim _PICByIntangibleAsset As Int64
    Dim _PICDateIntangibleAsset As DateTime
    Dim _PageIntangibleAsset As String
    Dim _TypeIntangibleAsset As String
    Dim _DescriptionIntangibleAsset As String
    Dim _SearchTermIntangibleAsset As String
    Dim _CurrentPageIntangibleAsset As Integer
    Dim _ResultIntangibleAsset As Integer
    Dim _OrderTermIntangibleAsset As String
    Dim _strSearch1IntangibleAsset As String
    Dim _strSearch2IntangibleAsset As String

    'Asset Write Off'
    Dim _Pk_TrAssetWriteOff As Int64
    Dim _Code_WriteOff As String
    Dim _Date_WriteOff As DateTime
    Dim _Type_WriteOff As String
    Dim _Fk_MsEmployeeDisposal As Int64
    Dim _EmployeeCodeDisposal As String
    Dim _User_AssetDisposal As String
    Dim _Description_AssetDisposal As String
    Dim _Fk_TrAssetDisposal As Int64
    Dim _dtDisposal As DataTable
    Dim _Fk_MsSupplier As Int64
    Dim _SupplierName As String
    Dim _Fk_MsEmployeeTrade As Int64
    Dim _EmployeeCodeTrade As String
    Dim _User_AssetTrade As String
    Dim _Fk_MsCOAAssetTrade As Int64
    Dim _COACodeAssetTrade As String
    Dim _COANameAssetTrade As String
    Dim _TotalAssetTradeOutPrice As Decimal
    Dim _TotalAssetTradeOutResidueValue As Decimal
    Dim _TotalAssetTradeOutBookValue As Decimal
    Dim _TotalAssetTradeInPrice As Decimal
    Dim _Description_AssetTrade As String
    Dim _Fk_TrAssetTrade As Int64
    Dim _dtTradeIn As DataTable
    Dim _dtTradeOut As DataTable
    Dim _Fk_MsEmployeeSales As Int64
    Dim _EmployeeCodeSales As String
    Dim _User_AssetSales As String
    Dim _Fk_MsCOAAssetSales As Int64
    Dim _COACodeAssetSales As String
    Dim _COANameAssetSales As String
    Dim _Fk_MsCustomerSales As String
    Dim _CustomerCodeSales As String
    Dim _Buyer_AssetSales As String
    Dim _Fk_MsCustomerContactSales As Int64
    Dim _ContactNameSales As String
    Dim _NoTelp_AssetSales As String
    Dim _Description_AssetSales As String
    Dim _Fk_TrAssetSales As Int64
    Dim _dtSales As DataTable
    Dim _ApprovalStatus_WriteOff As String
    Dim _ApprovalLevel_WriteOff As Integer
    Dim _ApproverPosition_WriteOff As Int64
    Dim _AlternatePosition_WriteOff As Int64
    Dim _ApprovalRemarks_WriteOff As String
    Dim _PICByAssetWriteOff As Int64
    Dim _PICCreateByAssetWriteOff As String
    Dim _PICPositionAssetWriteOff As Int64
    Dim _PICApproveByAssetWriteOff As Int64
    Dim _PICNameApproveAssetWriteOff As String
    Dim _PICDateApproveAssetWriteOff As DateTime
    Dim _PICDateAssetWriteOff As DateTime
    Dim _PageAssetWriteOff As String
    Dim _TypeAssetWriteOff As String
    Dim _DescriptionAssetWriteOff As String
    Dim _SearchTermAssetWriteOff As String
    Dim _CurrentPageAssetWriteOff As Integer
    Dim _ResultAssetWriteOff As Integer
    Dim _OrderTermAssetWriteOff As String
    Dim _strSearch1AssetWriteOff As String
    Dim _strSearch2AssetWriteOff As String
    Dim _strSearch3AssetWriteOff As String
    Dim _strSearch4AssetWriteOff As String
    Dim _ResidueValueWriteOff As Decimal
    Dim _BookValueWriteOff As Decimal

    'Construction In Progress'

    Dim _Pk_TrCIP As Int64
    Dim _CIPCode As String
    Dim _CIPDate As DateTime
    Dim _CIPName As String
    Dim _CIPValue As Decimal
    Dim _CIPMonth As Integer
    Dim _CIPDescription As String
    Dim _dtCIP As DataTable
    Dim _CIPClosing As Boolean
    Dim _CIPClosingDetail As String
    Dim _PICByCIP As Int64
    Dim _PICDateCIP As DateTime
    Dim _PageCIP As String
    Dim _TypeCIP As String
    Dim _DescriptionCIP As String
    Dim _SearchTermCIP As String
    Dim _CurrentPageCIP As Integer
    Dim _ResultCIP As Integer
    Dim _OrderTermCIP As String
    Dim _strSearch1CIP As String
    Dim _strSearch2CIP As String
    Dim _Pk_TrGoodReceiveCIP As Int64
    Dim _GoodReceiveCodeCIP As String
    Dim _PurchasePartNameCIP As String
    Dim _QuantityCIP As Integer
    Dim _Fk_UomQuantityCIP As Int64
    Dim _UomQuantityCIP As String

#Region "Property"
    'Asset Registration'
    Public Property Pk_TrAssetRegistration As Int64
        Get
            Pk_TrAssetRegistration = _Pk_TrAssetRegistration
        End Get
        Set(ByVal value As Int64)
            _Pk_TrAssetRegistration = value
        End Set
    End Property
    Public Property AssetRegistrationCode As String
        Get
            AssetRegistrationCode = _AssetRegistrationCode
        End Get
        Set(ByVal value As String)
            _AssetRegistrationCode = value
        End Set
    End Property
    Public Property AssetRegistrationName As String
        Get
            AssetRegistrationName = _AssetRegistrationName
        End Get
        Set(ByVal value As String)
            _AssetRegistrationName = value
        End Set
    End Property
    Public Property AssetRegistrationYear As Integer
        Get
            AssetRegistrationYear = _AssetRegistrationYear
        End Get
        Set(ByVal value As Integer)
            _AssetRegistrationYear = value
        End Set
    End Property
    Public Property AssetRegistrationDate As DateTime
        Get
            AssetRegistrationDate = _AssetRegistrationDate
        End Get
        Set(ByVal value As DateTime)
            _AssetRegistrationDate = value
        End Set
    End Property
    Public Property fk_MsPlantAssetRegistration As Int64
        Get
            fk_MsPlantAssetRegistration = _Fk_MsPlantAssetRegistration
        End Get
        Set(ByVal value As Int64)
            _Fk_MsPlantAssetRegistration = value
        End Set
    End Property
    Public Property PlantCodeAssetRegistration As String
        Get
            PlantCodeAssetRegistration = _PlantCodeAssetRegistration
        End Get
        Set(ByVal value As String)
            _PlantCodeAssetRegistration = value
        End Set
    End Property
    Public Property PlantNameAssetRegistration As String
        Get
            PlantNameAssetRegistration = _PlantNameAssetRegistration
        End Get
        Set(ByVal value As String)
            _PlantNameAssetRegistration = value
        End Set
    End Property
    Public Property AssetRegistrationCategory As String
        Get
            AssetRegistrationCategory = _AssetRegistrationCategory
        End Get
        Set(ByVal value As String)
            _AssetRegistrationCategory = value
        End Set
    End Property
    Public Property AssetRegistrationUser As String
        Get
            AssetRegistrationUser = _AssetRegistrationUser
        End Get
        Set(ByVal value As String)
            _AssetRegistrationUser = value
        End Set
    End Property
    Public Property AssetRegistrationStatus As String
        Get
            AssetRegistrationStatus = _AssetRegistrationStatus
        End Get
        Set(ByVal value As String)
            _AssetRegistrationStatus = value
        End Set
    End Property
    Public Property AssetRegistrationModifiedStatus As String
        Get
            AssetRegistrationModifiedStatus = _AssetRegistrationModifiedStatus
        End Get
        Set(ByVal value As String)
            _AssetRegistrationModifiedStatus = value
        End Set
    End Property
    Public Property AssetRegistrationPrice As Decimal
        Get
            AssetRegistrationPrice = _AssetRegistrationPrice
        End Get
        Set(ByVal value As Decimal)
            _AssetRegistrationPrice = value
        End Set
    End Property
    Public Property AssetRegistrationDurability As Integer
        Get
            AssetRegistrationDurability = _AssetRegistrationDurability
        End Get
        Set(ByVal value As Integer)
            _AssetRegistrationDurability = value
        End Set
    End Property
    Public Property AssetRegistrationDescription As String
        Get
            AssetRegistrationDescription = _AssetRegistrationDescription
        End Get
        Set(ByVal value As String)
            _AssetRegistrationDescription = value
        End Set
    End Property

    Public Property PICByAssetRegistration As Int64
        Get
            PICByAssetRegistration = _PICByAssetRegistration
        End Get
        Set(ByVal value As Int64)
            _PICByAssetRegistration = value
        End Set
    End Property

    Public Property PICDateAssetRegistration As DateTime
        Get
            PICDateAssetRegistration = _PICDateAssetRegistration
        End Get
        Set(ByVal value As DateTime)
            _PICDateAssetRegistration = value
        End Set
    End Property
    Public Property PageAssetRegistration As String
        Get
            PageAssetRegistration = _PageAssetRegistration
        End Get
        Set(ByVal value As String)
            _PageAssetRegistration = value
        End Set
    End Property
    Public Property TypeAssetRegistration As String
        Get
            TypeAssetRegistration = _TypeAssetRegistration
        End Get
        Set(ByVal value As String)
            _TypeAssetRegistration = value
        End Set
    End Property
    Public Property DescriptionAssetRegistration As String
        Get
            DescriptionAssetRegistration = _DescriptionAssetRegistration
        End Get
        Set(ByVal value As String)
            _DescriptionAssetRegistration = value
        End Set
    End Property
    Public Property SearchTermAssetRegistration As String
        Get
            SearchTermAssetRegistration = _SearchTermAssetRegistration
        End Get
        Set(ByVal value As String)
            _SearchTermAssetRegistration = value
        End Set
    End Property
    Public Property CurrentPageAssetRegistration As Integer
        Get
            CurrentPageAssetRegistration = _CurrentPageAssetRegistration
        End Get
        Set(ByVal value As Integer)
            _CurrentPageAssetRegistration = value
        End Set
    End Property
    Public ReadOnly Property ResultAssetRegistration() As Integer
        Get
            ResultAssetRegistration = _ResultAssetRegistration
        End Get
    End Property
    Public Property OrderTermAssetRegistration As String
        Get
            OrderTermAssetRegistration = _OrderTermAssetRegistration
        End Get
        Set(ByVal value As String)
            _OrderTermAssetRegistration = value
        End Set
    End Property
    Public Property strSearch1AssetRegistration As String
        Get
            strSearch1AssetRegistration = _strSearch1AssetRegistration
        End Get
        Set(ByVal value As String)
            _strSearch1AssetRegistration = value
        End Set
    End Property
    Public Property strSearch2AssetRegistration As String
        Get
            strSearch2AssetRegistration = _strSearch2AssetRegistration
        End Get
        Set(ByVal value As String)
            _strSearch2AssetRegistration = value
        End Set
    End Property

    'Asset Mutation'

    Public Property Pk_TrAssetMutation As Int64
        Get
            Pk_TrAssetMutation = _Pk_TrAssetMutation
        End Get
        Set(ByVal value As Int64)
            _Pk_TrAssetMutation = value
        End Set
    End Property
    Public Property Code_AssetMutation As String
        Get
            Code_AssetMutation = _Code_AssetMutation
        End Get
        Set(ByVal value As String)
            _Code_AssetMutation = value
        End Set
    End Property
    Public Property Date_AssetMutation As DateTime
        Get
            Date_AssetMutation = _Date_AssetMutation
        End Get
        Set(ByVal value As DateTime)
            _Date_AssetMutation = value
        End Set
    End Property
    Public Property Fk_TrAssetRegistrationMutation As Int64
        Get
            Fk_TrAssetRegistrationMutation = _Fk_TrAssetRegistrationMutation
        End Get
        Set(ByVal value As Int64)
            _Fk_TrAssetRegistrationMutation = value
        End Set
    End Property
    Public Property Code_FixedAssetMutation As String
        Get
            Code_FixedAssetMutation = _Code_FixedAssetMutation
        End Get
        Set(ByVal value As String)
            _Code_FixedAssetMutation = value
        End Set
    End Property
    Public Property Name_FixedAssetMutation As String
        Get
            Name_FixedAssetMutation = _Name_FixedAssetMutation
        End Get
        Set(ByVal value As String)
            _Name_FixedAssetMutation = value
        End Set
    End Property
    Public Property fk_MsPlantAssetMutation As Int64
        Get
            fk_MsPlantAssetMutation = _Fk_MsPlantAssetMutation
        End Get
        Set(ByVal value As Int64)
            _Fk_MsPlantAssetMutation = value
        End Set
    End Property
    Public Property Plant_FixedAssetMutation As String
        Get
            Plant_FixedAssetMutation = _Plant_FixedAssetMutation
        End Get
        Set(ByVal value As String)
            _Plant_FixedAssetMutation = value
        End Set
    End Property

    Public Property DestinationUser_AssetMutation As String
        Get
            DestinationUser_AssetMutation = _DestinationUser_AssetMutation
        End Get
        Set(ByVal value As String)
            _DestinationUser_AssetMutation = value
        End Set
    End Property
    Public Property DestinationPlant_AssetMutation As Int64
        Get
            DestinationPlant_AssetMutation = _DestinationPlant_AssetMutation
        End Get
        Set(ByVal value As Int64)
            _DestinationPlant_AssetMutation = value
        End Set
    End Property
    Public Property DestinationPlantName_AssetMutation As String
        Get
            DestinationPlantName_AssetMutation = _DestinationPlantName_AssetMutation
        End Get
        Set(ByVal value As String)
            _DestinationPlantName_AssetMutation = value
        End Set
    End Property
    Public Property SendDate_AssetMutation As DateTime
        Get
            SendDate_AssetMutation = _SendDate_AssetMutation
        End Get
        Set(ByVal value As DateTime)
            _SendDate_AssetMutation = value
        End Set
    End Property
    Public Property SendRemarks_AssetMutation As String
        Get
            SendRemarks_AssetMutation = _SendRemarks_AssetMutation
        End Get
        Set(ByVal value As String)
            _SendRemarks_AssetMutation = value
        End Set
    End Property
    Public Property ReceiveDate_AssetMutation As DateTime
        Get
            ReceiveDate_AssetMutation = _ReceiveDate_AssetMutation
        End Get
        Set(ByVal value As DateTime)
            _ReceiveDate_AssetMutation = value
        End Set
    End Property
    Public Property ReceiveRemarks_AssetMutation As String
        Get
            ReceiveRemarks_AssetMutation = _ReceiveRemarks_AssetMutation
        End Get
        Set(ByVal value As String)
            _ReceiveRemarks_AssetMutation = value
        End Set
    End Property
    Public Property Status_AssetMutation As String
        Get
            Status_AssetMutation = _Status_AssetMutation
        End Get
        Set(ByVal value As String)
            _Status_AssetMutation = value
        End Set
    End Property
    Public Property Description_AssetMutation As String
        Get
            Description_AssetMutation = _Description_AssetMutation
        End Get
        Set(ByVal value As String)
            _Description_AssetMutation = value
        End Set
    End Property

    Public Property ApprovalStatus_AssetMutation As String
        Get
            ApprovalStatus_AssetMutation = _ApprovalStatus_AssetMutation
        End Get
        Set(ByVal value As String)
            _ApprovalStatus_AssetMutation = value
        End Set
    End Property
    Public Property ApprovalLevel_AssetMutation As Integer
        Get
            ApprovalLevel_AssetMutation = _ApprovalLevel_AssetMutation
        End Get
        Set(ByVal value As Integer)
            _ApprovalLevel_AssetMutation = value
        End Set
    End Property
    Public Property ApproverPosition_AssetMutation As Int64
        Get
            ApproverPosition_AssetMutation = _ApproverPosition_AssetMutation
        End Get
        Set(ByVal value As Int64)
            _ApproverPosition_AssetMutation = value
        End Set
    End Property
    Public Property AlternatePosition_AssetMutation As Int64
        Get
            AlternatePosition_AssetMutation = _AlternatePosition_AssetMutation
        End Get
        Set(ByVal value As Int64)
            _AlternatePosition_AssetMutation = value
        End Set
    End Property
    Public Property ApprovalRemarks_AssetMutation As String
        Get
            ApprovalRemarks_AssetMutation = _ApprovalRemarks_AssetMutation
        End Get
        Set(ByVal value As String)
            _ApprovalRemarks_AssetMutation = value
        End Set
    End Property
    Public Property PICByAssetMutation As Int64
        Get
            PICByAssetMutation = _PICByAssetMutation
        End Get
        Set(ByVal value As Int64)
            _PICByAssetMutation = value
        End Set
    End Property
    Public Property PICPositionAssetMutation As Int64
        Get
            PICPositionAssetMutation = _PICPositionAssetMutation
        End Get
        Set(ByVal value As Int64)
            _PICPositionAssetMutation = value
        End Set
    End Property
    Public Property PICDateAssetMutation As DateTime
        Get
            PICDateAssetMutation = _PICDateAssetMutation
        End Get
        Set(ByVal value As DateTime)
            _PICDateAssetMutation = value
        End Set
    End Property
    Public Property PageAssetMutation As String
        Get
            PageAssetMutation = _PageAssetMutation
        End Get
        Set(ByVal value As String)
            _PageAssetMutation = value
        End Set
    End Property
    Public Property TypeAssetMutation As String
        Get
            TypeAssetMutation = _TypeAssetMutation
        End Get
        Set(ByVal value As String)
            _TypeAssetMutation = value
        End Set
    End Property
    Public Property DescriptionAssetMutation As String
        Get
            DescriptionAssetMutation = _DescriptionAssetMutation
        End Get
        Set(ByVal value As String)
            _DescriptionAssetMutation = value
        End Set
    End Property
    Public Property SearchTermAssetMutation As String
        Get
            SearchTermAssetMutation = _SearchTermAssetMutation
        End Get
        Set(ByVal value As String)
            _SearchTermAssetMutation = value
        End Set
    End Property
    Public Property CurrentPageAssetMutation As Integer
        Get
            CurrentPageAssetMutation = _CurrentPageAssetMutation
        End Get
        Set(ByVal value As Integer)
            _CurrentPageAssetMutation = value
        End Set
    End Property
    Public ReadOnly Property ResultAssetMutation() As Integer
        Get
            ResultAssetMutation = _ResultAssetMutation
        End Get
    End Property
    Public Property OrderTermAssetMutation As String
        Get
            OrderTermAssetMutation = _OrderTermAssetMutation
        End Get
        Set(ByVal value As String)
            _OrderTermAssetMutation = value
        End Set
    End Property
    Public Property strSearch1AssetMutation As String
        Get
            strSearch1AssetMutation = _strSearch1AssetMutation
        End Get
        Set(ByVal value As String)
            _strSearch1AssetMutation = value
        End Set
    End Property
    Public Property strSearch2AssetMutation As String
        Get
            strSearch2AssetMutation = _strSearch2AssetMutation
        End Get
        Set(ByVal value As String)
            _strSearch2AssetMutation = value
        End Set
    End Property
    Public Property strSearch3AssetMutation As String
        Get
            strSearch3AssetMutation = _strSearch3AssetMutation
        End Get
        Set(ByVal value As String)
            _strSearch3AssetMutation = value
        End Set
    End Property
    Public Property PICCreateByAssetMutation As String
        Get
            PICCreateByAssetMutation = _PICCreateByAssetMutation
        End Get
        Set(ByVal value As String)
            _PICCreateByAssetMutation = value
        End Set
    End Property
    Public Property PICApproveByAssetMutation As Int64
        Get
            PICApproveByAssetMutation = _PICApproveByAssetMutation
        End Get
        Set(ByVal value As Int64)
            _PICApproveByAssetMutation = value
        End Set
    End Property
    Public Property PICNameApproveAssetMutation As String
        Get
            PICNameApproveAssetMutation = _PICNameApproveAssetMutation
        End Get
        Set(ByVal value As String)
            _PICNameApproveAssetMutation = value
        End Set
    End Property
    Public Property PICDateApproveAssetMutation As DateTime
        Get
            PICDateApproveAssetMutation = _PICDateApproveAssetMutation
        End Get
        Set(ByVal value As DateTime)
            _PICDateApproveAssetMutation = value
        End Set
    End Property

    'Intangible Asset'
    Public Property Pk_TrIntangibleAsset() As Int64
        Get
            Pk_TrIntangibleAsset = _Pk_TrIntangibleAsset
        End Get
        Set(ByVal value As Int64)
            _Pk_TrIntangibleAsset = value
        End Set
    End Property

    Public Property PageIntangibleAsset As String
        Get
            PageIntangibleAsset = _PageIntangibleAsset
        End Get
        Set(ByVal value As String)
            _PageIntangibleAsset = value
        End Set
    End Property

    Public Property IntangibleAssetCode() As String
        Get
            IntangibleAssetCode = _IntangibleAssetCode
        End Get
        Set(ByVal value As String)
            _IntangibleAssetCode = value
        End Set
    End Property
    Public Property IntangibleAssetDate() As DateTime
        Get
            IntangibleAssetDate = _IntangibleAssetDate
        End Get
        Set(ByVal value As DateTime)
            _IntangibleAssetDate = value
        End Set
    End Property

    Public Property IntangibleAssetName() As String
        Get
            IntangibleAssetName = _IntangibleAssetName
        End Get
        Set(ByVal value As String)
            _IntangibleAssetName = value
        End Set
    End Property
    Public Property IntangibleAssetValue() As Decimal
        Get
            IntangibleAssetValue = _IntangibleAssetValue
        End Get
        Set(ByVal value As Decimal)
            _IntangibleAssetValue = value
        End Set
    End Property
    Public Property IntangibleAssetMonth() As Integer
        Get
            IntangibleAssetMonth = _IntangibleAssetMonth
        End Get
        Set(ByVal value As Integer)
            _IntangibleAssetMonth = value
        End Set
    End Property

    Public Property PICByIntangibleAsset() As Int64
        Get
            PICByIntangibleAsset = _PICByIntangibleAsset
        End Get
        Set(ByVal value As Int64)
            _PICByIntangibleAsset = value
        End Set
    End Property
    Public Property IntangibleAssetDescription() As String
        Get
            IntangibleAssetDescription = _IntangibleAssetDescription
        End Get
        Set(ByVal value As String)
            _IntangibleAssetDescription = value
        End Set
    End Property

    Public Property dtIntangibleAsset() As DataTable
        Get
            dtIntangibleAsset = _dtIntangibleAsset
        End Get
        Set(ByVal value As DataTable)
            _dtIntangibleAsset = value
        End Set
    End Property
    Public Property IntangibleAssetClosing() As Boolean
        Get
            IntangibleAssetClosing = _IntangibleAssetClosing
        End Get
        Set(ByVal value As Boolean)
            _IntangibleAssetClosing = value
        End Set
    End Property
    Public Property IntangibleAssetClosingDetail() As String
        Get
            IntangibleAssetClosingDetail = _IntangibleAssetClosingDetail
        End Get
        Set(ByVal value As String)
            _IntangibleAssetClosingDetail = value
        End Set
    End Property
    Public Property DescriptionIntangibleAsset() As String
        Get
            DescriptionIntangibleAsset = _DescriptionIntangibleAsset
        End Get
        Set(ByVal value As String)
            _DescriptionIntangibleAsset = value
        End Set
    End Property

    Public Property PICDateIntangibleAsset() As DateTime
        Get
            PICDateIntangibleAsset = _PICDateIntangibleAsset
        End Get
        Set(ByVal value As DateTime)
            _PICDateIntangibleAsset = value
        End Set
    End Property

    Public Property strSearch1IntangibleAsset() As String
        Get
            strSearch1IntangibleAsset = _strSearch1IntangibleAsset
        End Get
        Set(ByVal value As String)
            _strSearch1IntangibleAsset = value
        End Set
    End Property

    Public Property TypeIntangibleAsset As String
        Get
            TypeIntangibleAsset = _TypeIntangibleAsset
        End Get
        Set(ByVal value As String)
            _TypeIntangibleAsset = value
        End Set
    End Property

    Public Property strSearch2IntangibleAsset() As String
        Get
            strSearch2IntangibleAsset = _strSearch2IntangibleAsset
        End Get
        Set(ByVal value As String)
            _strSearch2IntangibleAsset = value
        End Set
    End Property

    Public Property SearchTermIntangibleAsset() As String
        Get
            SearchTermIntangibleAsset = _SearchTermIntangibleAsset
        End Get
        Set(ByVal value As String)
            _SearchTermIntangibleAsset = value
        End Set
    End Property

    Public Property CurrentPageIntangibleAsset() As Integer
        Get
            CurrentPageIntangibleAsset = _CurrentPageIntangibleAsset
        End Get
        Set(ByVal value As Integer)
            _CurrentPageIntangibleAsset = value
        End Set
    End Property

    Public ReadOnly Property ResultIntangibleAsset() As Integer
        Get
            ResultIntangibleAsset = _ResultIntangibleAsset
        End Get
    End Property

    Public Property OrderTermIntangibleAsset() As String
        Get
            OrderTermIntangibleAsset = _OrderTermIntangibleAsset
        End Get
        Set(ByVal value As String)
            _OrderTermIntangibleAsset = value
        End Set
    End Property

    'Asset Write Off'
    Public Property Pk_TrAssetWriteOff As Int64
        Get
            Pk_TrAssetWriteOff = _Pk_TrAssetWriteOff
        End Get
        Set(ByVal value As Int64)
            _Pk_TrAssetWriteOff = value
        End Set
    End Property
    Public Property Code_WriteOff As String
        Get
            Code_WriteOff = _Code_WriteOff
        End Get
        Set(ByVal value As String)
            _Code_WriteOff = value
        End Set
    End Property
    Public Property Date_WriteOff As DateTime
        Get
            Date_WriteOff = _Date_WriteOff
        End Get
        Set(ByVal value As DateTime)
            _Date_WriteOff = value
        End Set
    End Property
    Public Property Type_WriteOff As String
        Get
            Type_WriteOff = _Type_WriteOff
        End Get
        Set(ByVal value As String)
            _Type_WriteOff = value
        End Set
    End Property
    Public Property Fk_MsEmployeeDisposal As Int64
        Get
            Fk_MsEmployeeDisposal = _Fk_MsEmployeeDisposal
        End Get
        Set(ByVal value As Int64)
            _Fk_MsEmployeeDisposal = value
        End Set
    End Property
    Public Property EmployeeCodeDisposal As String
        Get
            EmployeeCodeDisposal = _EmployeeCodeDisposal
        End Get
        Set(ByVal value As String)
            _EmployeeCodeDisposal = value
        End Set
    End Property
    Public Property User_AssetDisposal As String
        Get
            User_AssetDisposal = _User_AssetDisposal
        End Get
        Set(ByVal value As String)
            _User_AssetDisposal = value
        End Set
    End Property
    Public Property Description_AssetDisposal As String
        Get
            Description_AssetDisposal = _Description_AssetDisposal
        End Get
        Set(ByVal value As String)
            _Description_AssetDisposal = value
        End Set
    End Property
    Public Property Fk_TrAssetDisposal As Int64
        Get
            Fk_TrAssetDisposal = _Fk_TrAssetDisposal
        End Get
        Set(ByVal value As Int64)
            _Fk_TrAssetDisposal = value
        End Set
    End Property
    Public Property dtDisposal As DataTable
        Get
            dtDisposal = _dtDisposal
        End Get
        Set(ByVal value As DataTable)
            _dtDisposal = value
        End Set
    End Property
    Public Property Fk_MsEmployeeTrade As Int64
        Get
            Fk_MsEmployeeTrade = _Fk_MsEmployeeTrade
        End Get
        Set(ByVal value As Int64)
            _Fk_MsEmployeeTrade = value
        End Set
    End Property
    Public Property EmployeeCodeTrade As String
        Get
            EmployeeCodeTrade = _EmployeeCodeTrade
        End Get
        Set(ByVal value As String)
            _EmployeeCodeTrade = value
        End Set
    End Property
    Public Property User_AssetTrade As String
        Get
            User_AssetTrade = _User_AssetTrade
        End Get
        Set(ByVal value As String)
            _User_AssetTrade = value
        End Set
    End Property
    Public Property Fk_MsCOAAssetTrade As Int64
        Get
            Fk_MsCOAAssetTrade = _Fk_MsCOAAssetTrade
        End Get
        Set(ByVal value As Int64)
            _Fk_MsCOAAssetTrade = value
        End Set
    End Property
    Public Property COACodeAssetTrade As String
        Get
            COACodeAssetTrade = _COACodeAssetTrade
        End Get
        Set(ByVal value As String)
            _COACodeAssetTrade = value
        End Set
    End Property
    Public Property COANameAssetTrade As String
        Get
            COANameAssetTrade = _COANameAssetTrade
        End Get
        Set(ByVal value As String)
            _COANameAssetTrade = value
        End Set
    End Property

    Public Property Fk_MsSupplier As Int64
        Get
            Fk_MsSupplier = _Fk_MsSupplier
        End Get
        Set(ByVal value As Int64)
            _Fk_MsSupplier = value
        End Set
    End Property
    Public Property SupplierName As String
        Get
            SupplierName = _SupplierName
        End Get
        Set(ByVal value As String)
            _SupplierName = value
        End Set
    End Property
    Public Property TotalAssetTradeOutPrice As Decimal
        Get
            TotalAssetTradeOutPrice = _TotalAssetTradeOutPrice
        End Get
        Set(ByVal value As Decimal)
            _TotalAssetTradeOutPrice = value
        End Set
    End Property
    Public Property TotalAssetTradeOutResidueValue As Decimal
        Get
            TotalAssetTradeOutResidueValue = _TotalAssetTradeOutResidueValue
        End Get
        Set(ByVal value As Decimal)
            _TotalAssetTradeOutResidueValue = value
        End Set
    End Property
    Public Property TotalAssetTradeOutBookValue As Decimal
        Get
            TotalAssetTradeOutBookValue = _TotalAssetTradeOutBookValue
        End Get
        Set(ByVal value As Decimal)
            _TotalAssetTradeOutBookValue = value
        End Set
    End Property
    Public Property TotalAssetTradeInPrice As Decimal
        Get
            TotalAssetTradeInPrice = _TotalAssetTradeInPrice
        End Get
        Set(ByVal value As Decimal)
            _TotalAssetTradeInPrice = value
        End Set
    End Property
    Public Property Description_AssetTrade As String
        Get
            Description_AssetTrade = _Description_AssetTrade
        End Get
        Set(ByVal value As String)
            _Description_AssetTrade = value
        End Set
    End Property
    Public Property Fk_TrAssetTrade As Int64
        Get
            Fk_TrAssetTrade = _Fk_TrAssetTrade
        End Get
        Set(ByVal value As Int64)
            _Fk_TrAssetTrade = value
        End Set
    End Property
    Public Property dtTradeIn As DataTable
        Get
            dtTradeIn = _dtTradeIn
        End Get
        Set(ByVal value As DataTable)
            _dtTradeIn = value
        End Set
    End Property
    Public Property dtTradeOut As DataTable
        Get
            dtTradeOut = _dtTradeOut
        End Get
        Set(ByVal value As DataTable)
            _dtTradeOut = value
        End Set
    End Property
    Public Property Fk_MsEmployeeSales As Int64
        Get
            Fk_MsEmployeeSales = _Fk_MsEmployeeSales
        End Get
        Set(ByVal value As Int64)
            _Fk_MsEmployeeSales = value
        End Set
    End Property
    Public Property EmployeeCodeSales As String
        Get
            EmployeeCodeSales = _EmployeeCodeSales
        End Get
        Set(ByVal value As String)
            _EmployeeCodeSales = value
        End Set
    End Property
    Public Property User_AssetSales As String
        Get
            User_AssetSales = _User_AssetSales
        End Get
        Set(ByVal value As String)
            _User_AssetSales = value
        End Set
    End Property
    Public Property Fk_MsCOAAssetSales As Int64
        Get
            Fk_MsCOAAssetSales = _Fk_MsCOAAssetSales
        End Get
        Set(ByVal value As Int64)
            _Fk_MsCOAAssetSales = value
        End Set
    End Property
    Public Property COACodeAssetSales As String
        Get
            COACodeAssetSales = _COACodeAssetSales
        End Get
        Set(ByVal value As String)
            _COACodeAssetSales = value
        End Set
    End Property
    Public Property COANameAssetSales As String
        Get
            COANameAssetSales = _COANameAssetSales
        End Get
        Set(ByVal value As String)
            _COANameAssetSales = value
        End Set
    End Property
    Public Property Fk_MsCustomerSales As Int64
        Get
            Fk_MsCustomerSales = _Fk_MsCustomerSales
        End Get
        Set(ByVal value As Int64)
            _Fk_MsCustomerSales = value
        End Set
    End Property
    Public Property CustomerCodeSales As String
        Get
            CustomerCodeSales = _CustomerCodeSales
        End Get
        Set(ByVal value As String)
            _CustomerCodeSales = value
        End Set
    End Property
    Public Property Buyer_AssetSales As String
        Get
            Buyer_AssetSales = _Buyer_AssetSales
        End Get
        Set(ByVal value As String)
            _Buyer_AssetSales = value
        End Set
    End Property
    Public Property Fk_MsCustomerContactSales As Int64
        Get
            Fk_MsCustomerContactSales = _Fk_MsCustomerContactSales
        End Get
        Set(ByVal value As Int64)
            _Fk_MsCustomerContactSales = value
        End Set
    End Property
    Public Property ContactNameSales As String
        Get
            ContactNameSales = _ContactNameSales
        End Get
        Set(ByVal value As String)
            _ContactNameSales = value
        End Set
    End Property
    Public Property NoTelp_AssetSales As String
        Get
            NoTelp_AssetSales = _NoTelp_AssetSales
        End Get
        Set(ByVal value As String)
            _NoTelp_AssetSales = value
        End Set
    End Property

    Public Property Fk_TrAssetSales As Int64
        Get
            Fk_TrAssetSales = _Fk_TrAssetSales
        End Get
        Set(ByVal value As Int64)
            _Fk_TrAssetSales = value
        End Set
    End Property
    Public Property dtSales As DataTable
        Get
            dtSales = _dtSales
        End Get
        Set(ByVal value As DataTable)
            _dtSales = value
        End Set
    End Property
    Public Property Description_AssetSales As String
        Get
            Description_AssetSales = _Description_AssetSales
        End Get
        Set(ByVal value As String)
            _Description_AssetSales = value
        End Set
    End Property
    Public Property ApprovalStatus_WriteOff As String
        Get
            ApprovalStatus_WriteOff = _ApprovalStatus_WriteOff
        End Get
        Set(ByVal value As String)
            _ApprovalStatus_WriteOff = value
        End Set
    End Property
    Public Property ApprovalLevel_WriteOff As Integer
        Get
            ApprovalLevel_WriteOff = _ApprovalLevel_WriteOff
        End Get
        Set(ByVal value As Integer)
            _ApprovalLevel_WriteOff = value
        End Set
    End Property

    Public Property ApproverPosition_WriteOff As Int64
        Get
            ApproverPosition_WriteOff = _ApproverPosition_WriteOff
        End Get
        Set(ByVal value As Int64)
            _ApproverPosition_WriteOff = value
        End Set
    End Property
    Public Property AlternatePosition_WriteOff As Int64
        Get
            AlternatePosition_WriteOff = _AlternatePosition_WriteOff
        End Get
        Set(ByVal value As Int64)
            _AlternatePosition_WriteOff = value
        End Set
    End Property

    Public Property ApprovalRemarks_WriteOff As String
        Get
            ApprovalRemarks_WriteOff = _ApprovalRemarks_WriteOff
        End Get
        Set(ByVal value As String)
            _ApprovalRemarks_WriteOff = value
        End Set
    End Property
    Public Property PICByAssetWriteOff As Int64
        Get
            PICByAssetWriteOff = _PICByAssetWriteOff
        End Get
        Set(ByVal value As Int64)
            _PICByAssetWriteOff = value
        End Set
    End Property
    Public Property PICCreateByAssetWriteOff As String
        Get
            PICCreateByAssetWriteOff = _PICCreateByAssetWriteOff
        End Get
        Set(ByVal value As String)
            _PICCreateByAssetWriteOff = value
        End Set
    End Property
    Public Property PICPositionAssetWriteOff As Int64
        Get
            PICPositionAssetWriteOff = _PICPositionAssetWriteOff
        End Get
        Set(ByVal value As Int64)
            _PICPositionAssetWriteOff = value
        End Set
    End Property
    Public Property PICDateAssetWriteOff As DateTime
        Get
            PICDateAssetWriteOff = _PICDateAssetWriteOff
        End Get
        Set(ByVal value As DateTime)
            _PICDateAssetWriteOff = value
        End Set
    End Property
    Public Property PICApproveByAssetWriteOff As Int64
        Get
            PICApproveByAssetWriteOff = _PICApproveByAssetWriteOff
        End Get
        Set(ByVal value As Int64)
            _PICApproveByAssetWriteOff = value
        End Set
    End Property
    Public Property PICNameApproveAssetWriteOff As String
        Get
            PICNameApproveAssetWriteOff = _PICNameApproveAssetWriteOff
        End Get
        Set(ByVal value As String)
            _PICNameApproveAssetWriteOff = value
        End Set
    End Property
    Public Property PICDateApproveAssetWriteOff As DateTime
        Get
            PICDateApproveAssetWriteOff = _PICDateApproveAssetWriteOff
        End Get
        Set(ByVal value As DateTime)
            _PICDateApproveAssetWriteOff = value
        End Set
    End Property
    Public Property PageAssetWriteOff As String
        Get
            PageAssetWriteOff = _PageAssetWriteOff
        End Get
        Set(ByVal value As String)
            _PageAssetWriteOff = value
        End Set
    End Property
    Public Property TypeAssetWriteOff As String
        Get
            TypeAssetWriteOff = _TypeAssetWriteOff
        End Get
        Set(ByVal value As String)
            _TypeAssetWriteOff = value
        End Set
    End Property
    Public Property DescriptionAssetWriteOff As String
        Get
            DescriptionAssetWriteOff = _DescriptionAssetWriteOff
        End Get
        Set(ByVal value As String)
            _DescriptionAssetWriteOff = value
        End Set
    End Property
    Public Property SearchTermAssetWriteOff As String
        Get
            SearchTermAssetWriteOff = _SearchTermAssetWriteOff
        End Get
        Set(ByVal value As String)
            _SearchTermAssetWriteOff = value
        End Set
    End Property
    Public Property CurrentPageAssetWriteOff As Integer
        Get
            CurrentPageAssetWriteOff = _CurrentPageAssetWriteOff
        End Get
        Set(ByVal value As Integer)
            _CurrentPageAssetWriteOff = value
        End Set
    End Property
    Public ReadOnly Property ResultAssetWriteOff() As Integer
        Get
            ResultAssetWriteOff = _ResultAssetWriteOff
        End Get
    End Property
    Public Property OrderTermAssetWriteOff As String
        Get
            OrderTermAssetWriteOff = _OrderTermAssetWriteOff
        End Get
        Set(ByVal value As String)
            _OrderTermAssetWriteOff = value
        End Set
    End Property
    Public Property strSearch1AssetWriteOff As String
        Get
            strSearch1AssetWriteOff = _strSearch1AssetWriteOff
        End Get
        Set(ByVal value As String)
            _strSearch1AssetWriteOff = value
        End Set
    End Property
    Public Property strSearch2AssetWriteOff As String
        Get
            strSearch2AssetWriteOff = _strSearch2AssetWriteOff
        End Get
        Set(ByVal value As String)
            _strSearch2AssetWriteOff = value
        End Set
    End Property
    Public Property strSearch3AssetWriteOff As String
        Get
            strSearch3AssetWriteOff = _strSearch3AssetWriteOff
        End Get
        Set(ByVal value As String)
            _strSearch3AssetWriteOff = value
        End Set
    End Property
    Public Property strSearch4AssetWriteOff As String
        Get
            strSearch4AssetWriteOff = _strSearch4AssetWriteOff
        End Get
        Set(ByVal value As String)
            _strSearch4AssetWriteOff = value
        End Set
    End Property
    Public Property ResidueValueWriteOff As Decimal
        Get
            ResidueValueWriteOff = _ResidueValueWriteOff
        End Get
        Set(ByVal value As Decimal)
            _ResidueValueWriteOff = value
        End Set
    End Property
    Public Property BookValueWriteOff As Decimal
        Get
            BookValueWriteOff = _BookValueWriteOff
        End Get
        Set(ByVal value As Decimal)
            _BookValueWriteOff = value
        End Set
    End Property


    'Construction In Progress'
    Public Property Pk_TrCIP() As Int64
        Get
            Pk_TrCIP = _Pk_TrCIP
        End Get
        Set(ByVal value As Int64)
            _Pk_TrCIP = value
        End Set
    End Property
    Public Property CIPCode() As String
        Get
            CIPCode = _CIPCode
        End Get
        Set(ByVal value As String)
            _CIPCode = value
        End Set
    End Property
    Public Property CIPDate() As DateTime
        Get
            CIPDate = _CIPDate
        End Get
        Set(ByVal value As DateTime)
            _CIPDate = value
        End Set
    End Property
    Public Property CIPName() As String
        Get
            CIPName = _CIPName
        End Get
        Set(ByVal value As String)
            _CIPName = value
        End Set
    End Property

    Public Property CIPValue() As Decimal
        Get
            CIPValue = _CIPValue
        End Get
        Set(ByVal value As Decimal)
            _CIPValue = value
        End Set
    End Property
    Public Property CIPMonth() As Integer
        Get
            CIPMonth = _CIPMonth
        End Get
        Set(ByVal value As Integer)
            _CIPMonth = value
        End Set
    End Property

    Public Property PICByCIP() As Int64
        Get
            PICByCIP = _PICByCIP
        End Get
        Set(ByVal value As Int64)
            _PICByCIP = value
        End Set
    End Property
    Public Property CIPDescription() As String
        Get
            CIPDescription = _CIPDescription
        End Get
        Set(ByVal value As String)
            _CIPDescription = value
        End Set
    End Property

    Public Property dtCIP() As DataTable
        Get
            dtCIP = _dtCIP
        End Get
        Set(ByVal value As DataTable)
            _dtCIP = value
        End Set
    End Property
    Public Property CIPClosing() As Boolean
        Get
            CIPClosing = _CIPClosing
        End Get
        Set(ByVal value As Boolean)
            _CIPClosing = value
        End Set
    End Property
    Public Property CIPClosingDetail() As String
        Get
            CIPClosingDetail = _CIPClosingDetail
        End Get
        Set(ByVal value As String)
            _CIPClosingDetail = value
        End Set
    End Property
    Public Property DescriptionCIP() As String
        Get
            DescriptionCIP = _DescriptionCIP
        End Get
        Set(ByVal value As String)
            _DescriptionCIP = value
        End Set
    End Property

    Public Property PICDateCIP() As DateTime
        Get
            PICDateCIP = _PICDateCIP
        End Get
        Set(ByVal value As DateTime)
            _PICDateCIP = value
        End Set
    End Property

    Public Property strSearch1CIP() As String
        Get
            strSearch1CIP = _strSearch1CIP
        End Get
        Set(ByVal value As String)
            _strSearch1CIP = value
        End Set
    End Property

    Public Property TypeCIP As String
        Get
            TypeCIP = _TypeCIP
        End Get
        Set(ByVal value As String)
            _TypeCIP = value
        End Set
    End Property
    Public Property PageCIP As String
        Get
            PageCIP = _PageCIP
        End Get
        Set(ByVal value As String)
            _PageCIP = value
        End Set
    End Property

    Public Property strSearch2CIP() As String
        Get
            strSearch2CIP = _strSearch2CIP
        End Get
        Set(ByVal value As String)
            _strSearch2CIP = value
        End Set
    End Property

    Public Property SearchTermCIP() As String
        Get
            SearchTermCIP = _SearchTermCIP
        End Get
        Set(ByVal value As String)
            _SearchTermCIP = value
        End Set
    End Property

    Public Property CurrentPageCIP() As Integer
        Get
            CurrentPageCIP = _CurrentPageCIP
        End Get
        Set(ByVal value As Integer)
            _CurrentPageCIP = value
        End Set
    End Property

    Public ReadOnly Property ResultCIP() As Integer
        Get
            ResultCIP = _ResultCIP
        End Get
    End Property
    Public Property OrderTermCIP() As String
        Get
            OrderTermCIP = _OrderTermCIP
        End Get
        Set(ByVal value As String)
            _OrderTermCIP = value
        End Set
    End Property
    Public Property Pk_TrGoodReceiveCIP() As Int64
        Get
            Pk_TrGoodReceiveCIP = _Pk_TrGoodReceiveCIP
        End Get
        Set(ByVal value As Int64)
            _Pk_TrGoodReceiveCIP = value
        End Set
    End Property

    Public Property GoodReceiveCodeCIP() As String
        Get
            GoodReceiveCodeCIP = _GoodReceiveCodeCIP
        End Get
        Set(ByVal value As String)
            _GoodReceiveCodeCIP = value
        End Set
    End Property
    Public Property PurchasePartNameCIP() As String
        Get
            PurchasePartNameCIP = _PurchasePartNameCIP
        End Get
        Set(ByVal value As String)
            _PurchasePartNameCIP = value
        End Set
    End Property
    Public Property QuantityCIP() As String
        Get
            QuantityCIP = _QuantityCIP
        End Get
        Set(ByVal value As String)
            _QuantityCIP = value
        End Set
    End Property
    Public Property Fk_UomQuantityCIP() As Int64
        Get
            Fk_UomQuantityCIP = _Fk_UomQuantityCIP
        End Get
        Set(ByVal value As Int64)
            _Fk_UomQuantityCIP = value
        End Set
    End Property
    Public Property UomQuantityCIP() As String
        Get
            UomQuantityCIP = _UomQuantityCIP
        End Get
        Set(ByVal value As String)
            _UomQuantityCIP = value
        End Set
    End Property
#End Region

#Region "Retrieve"
    'Asset Registration'
    Public Function RetrieveAssetRegistrationSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@AssetRegistrationCode", SqlDbType.VarChar, 50).Value = _strSearch1AssetRegistration
            SqlCmd.Parameters.Add("@AssetRegistrationName", SqlDbType.VarChar, 50).Value = _strSearch2AssetRegistration
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermAssetRegistration
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageAssetRegistration
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermAssetRegistration
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "AssetRegistration_RetrieveBySearch @AssetRegistrationCode,@AssetRegistrationName, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveAssetRegistrationGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermAssetRegistration
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageAssetRegistration
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermAssetRegistration
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetRegistrationPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveAssetRegistrationGroupSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@AssetRegistrationCode", SqlDbType.VarChar, 50).Value = _strSearch1AssetRegistration
            SqlCmd.Parameters.Add("@AssetRegistrationName", SqlDbType.VarChar, 50).Value = _strSearch2AssetRegistration
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermAssetRegistration
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageAssetRegistration
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermAssetRegistration
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "AssetRegistrationPopUpAll_RetrieveSearch @AssetRegistrationCode,@AssetRegistrationName, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveAssetRegistrationWOGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermAssetRegistration
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageAssetRegistration
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermAssetRegistration
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetRegistrationWOPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveAssetRegistrationGroupWOSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@AssetRegistrationCode", SqlDbType.VarChar, 50).Value = _strSearch1AssetRegistration
            SqlCmd.Parameters.Add("@AssetRegistrationName", SqlDbType.VarChar, 50).Value = _strSearch2AssetRegistration
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermAssetRegistration
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageAssetRegistration
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermAssetRegistration
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "AssetRegistrationWOPopUpAll_RetrieveSearch @AssetRegistrationCode,@AssetRegistrationName, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveAssetRegistration(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermAssetRegistration
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageAssetRegistration
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermAssetRegistration
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetRegistration_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveAssetRegistrationbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrAssetRegistration
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetRegistration_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("AssetRegistrationCode")) Then _AssetRegistrationCode = SqlDr("AssetRegistrationCode")
                If Not IsDBNull(SqlDr("AssetRegistrationName")) Then _AssetRegistrationName = SqlDr("AssetRegistrationName")
                If Not IsDBNull(SqlDr("AssetRegistrationDate")) Then _AssetRegistrationDate = SqlDr("AssetRegistrationDate")
                If Not IsDBNull(SqlDr("Fk_MsPlant")) Then _Fk_MsPlantAssetRegistration = SqlDr("Fk_MsPlant")
                If Not IsDBNull(SqlDr("BranchCode")) Then _PlantCodeAssetRegistration = SqlDr("BranchCode")
                If Not IsDBNull(SqlDr("BranchName")) Then _PlantNameAssetRegistration = SqlDr("BranchName")
                If Not IsDBNull(SqlDr("Category")) Then _AssetRegistrationCategory = SqlDr("Category")
                If Not IsDBNull(SqlDr("Price")) Then _AssetRegistrationPrice = SqlDr("Price")
                If Not IsDBNull(SqlDr("Durability")) Then _AssetRegistrationDurability = SqlDr("Durability")
                If Not IsDBNull(SqlDr("AssetRegistrationUser")) Then _AssetRegistrationUser = SqlDr("AssetRegistrationUser")
                If Not IsDBNull(SqlDr("AssetRegistrationStatus")) Then _AssetRegistrationStatus = SqlDr("AssetRegistrationStatus")
                If Not IsDBNull(SqlDr("ModifiedStatus")) Then _AssetRegistrationModifiedStatus = SqlDr("ModifiedStatus")
                If Not IsDBNull(SqlDr("Description")) Then _AssetRegistrationDescription = SqlDr("Description")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveAssetRegistrationMachinebypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrAssetRegistration
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetRegistrationMachine_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("AssetRegistrationCode")) Then _AssetRegistrationCode = SqlDr("AssetRegistrationCode")
                If Not IsDBNull(SqlDr("AssetRegistrationName")) Then _AssetRegistrationName = SqlDr("AssetRegistrationName")
                If Not IsDBNull(SqlDr("Year")) Then _AssetRegistrationYear = SqlDr("Year")
                If Not IsDBNull(SqlDr("AssetRegistrationDate")) Then _AssetRegistrationDate = SqlDr("AssetRegistrationDate")
                If Not IsDBNull(SqlDr("Fk_MsPlant")) Then _Fk_MsPlantAssetRegistration = SqlDr("Fk_MsPlant")
                If Not IsDBNull(SqlDr("BranchCode")) Then _PlantCodeAssetRegistration = SqlDr("BranchCode")
                If Not IsDBNull(SqlDr("BranchName")) Then _PlantNameAssetRegistration = SqlDr("BranchName")
                If Not IsDBNull(SqlDr("Category")) Then _AssetRegistrationCategory = SqlDr("Category")
                If Not IsDBNull(SqlDr("Price")) Then _AssetRegistrationPrice = SqlDr("Price")
                If Not IsDBNull(SqlDr("Durability")) Then _AssetRegistrationDurability = SqlDr("Durability")
                If Not IsDBNull(SqlDr("AssetRegistrationUser")) Then _AssetRegistrationUser = SqlDr("AssetRegistrationUser")
                If Not IsDBNull(SqlDr("AssetRegistrationStatus")) Then _AssetRegistrationStatus = SqlDr("AssetRegistrationStatus")
                If Not IsDBNull(SqlDr("ModifiedStatus")) Then _AssetRegistrationModifiedStatus = SqlDr("ModifiedStatus")
                If Not IsDBNull(SqlDr("Description")) Then _AssetRegistrationDescription = SqlDr("Description")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveAssetManagementbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrAssetRegistration
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetManagement_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("AssetRegistrationCode")) Then _AssetRegistrationCode = SqlDr("AssetRegistrationCode")
                If Not IsDBNull(SqlDr("AssetRegistrationName")) Then _AssetRegistrationName = SqlDr("AssetRegistrationName")
                If Not IsDBNull(SqlDr("AssetRegistrationDate")) Then _AssetRegistrationDate = SqlDr("AssetRegistrationDate")
                If Not IsDBNull(SqlDr("Fk_MsPlant")) Then _Fk_MsPlantAssetRegistration = SqlDr("Fk_MsPlant")
                If Not IsDBNull(SqlDr("BranchName")) Then _PlantNameAssetRegistration = SqlDr("BranchName")
                If Not IsDBNull(SqlDr("Price")) Then _AssetRegistrationPrice = SqlDr("Price")
                If Not IsDBNull(SqlDr("Durability")) Then _AssetRegistrationDurability = SqlDr("Durability")
                If Not IsDBNull(SqlDr("AssetRegistrationUser")) Then _AssetRegistrationUser = SqlDr("AssetRegistrationUser")
                If Not IsDBNull(SqlDr("AssetRegistrationStatus")) Then _AssetRegistrationStatus = SqlDr("AssetRegistrationStatus")
                If Not IsDBNull(SqlDr("ModifiedStatus")) Then _AssetRegistrationModifiedStatus = SqlDr("ModifiedStatus")
                If Not IsDBNull(SqlDr("Description")) Then _AssetRegistrationDescription = SqlDr("Description")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function


    'Asset Mutation'

    Public Function RetrieveAssetMutationSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@AssetMutationCode", SqlDbType.VarChar, 50).Value = _strSearch1AssetMutation
            SqlCmd.Parameters.Add("@DateStart", SqlDbType.VarChar, 50).Value = _strSearch2AssetMutation
            SqlCmd.Parameters.Add("@DateEnd", SqlDbType.VarChar, 50).Value = _strSearch3AssetMutation
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermAssetMutation
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageAssetMutation
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermAssetMutation
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "AssetMutation_RetrieveBySearch @AssetMutationCode,@DateStart,@DateEnd, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveAssetMutationGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermAssetMutation
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageAssetMutation
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermAssetMutation
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetMutationPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveAssetMutation(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermAssetMutation
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageAssetMutation
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermAssetMutation
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetMutation_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveAssetMutationbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrAssetMutation
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetMutation_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("Code_AssetMutation")) Then _Code_AssetMutation = SqlDr("Code_AssetMutation")
                If Not IsDBNull(SqlDr("Date_AssetMutation")) Then _Date_AssetMutation = SqlDr("Date_AssetMutation")
                If Not IsDBNull(SqlDr("Fk_TrAssetRegistration")) Then _Fk_TrAssetRegistrationMutation = SqlDr("Fk_TrAssetRegistration")
                If Not IsDBNull(SqlDr("AssetRegistrationCode")) Then _Code_FixedAssetMutation = SqlDr("AssetRegistrationCode")
                If Not IsDBNull(SqlDr("AssetRegistrationName")) Then _Name_FixedAssetMutation = SqlDr("AssetRegistrationName")
                If Not IsDBNull(SqlDr("SourcePlant_AssetMutation")) Then _Fk_MsPlantAssetMutation = SqlDr("SourcePlant_AssetMutation")
                If Not IsDBNull(SqlDr("SourcePlant")) Then _Plant_FixedAssetMutation = SqlDr("SourcePlant")
                If Not IsDBNull(SqlDr("DestinationUser_AssetMutation")) Then _DestinationUser_AssetMutation = SqlDr("DestinationUser_AssetMutation")
                If Not IsDBNull(SqlDr("DestinationPlant_AssetMutation")) Then _DestinationPlant_AssetMutation = SqlDr("DestinationPlant_AssetMutation")
                If Not IsDBNull(SqlDr("DestinationPlant")) Then _DestinationPlantName_AssetMutation = SqlDr("DestinationPlant")
                If Not IsDBNull(SqlDr("Description_AssetMutation")) Then _Description_AssetMutation = SqlDr("Description_AssetMutation")

                If Not IsDBNull(SqlDr("SendDate_AssetMutation")) Then _SendDate_AssetMutation = SqlDr("SendDate_AssetMutation")
                If Not IsDBNull(SqlDr("SendRemarks_AssetMutation")) Then _SendRemarks_AssetMutation = SqlDr("SendRemarks_AssetMutation")
                If Not IsDBNull(SqlDr("ReceiveDate_AssetMutation")) Then _ReceiveDate_AssetMutation = SqlDr("ReceiveDate_AssetMutation")
                If Not IsDBNull(SqlDr("ReceiveRemarks_AssetMutation")) Then _ReceiveRemarks_AssetMutation = SqlDr("ReceiveRemarks_AssetMutation")
                If Not IsDBNull(SqlDr("Status_AssetMutation")) Then _Status_AssetMutation = SqlDr("Status_AssetMutation")


                If Not IsDBNull(SqlDr("CreatedBy")) Then _PICCreateByAssetMutation = SqlDr("CreatedBy")
                If Not IsDBNull(SqlDr("LastApprovedBy")) Then _PICNameApproveAssetMutation = SqlDr("LastApprovedBy")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _PICDateApproveAssetMutation = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("ApprovalRemarks_AssetMutation")) Then _ApprovalRemarks_AssetMutation = SqlDr("ApprovalRemarks_AssetMutation")
                If Not IsDBNull(SqlDr("ApprovalStatus_AssetMutation")) Then _ApprovalStatus_AssetMutation = SqlDr("ApprovalStatus_AssetMutation")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function


    'Intangible Asset'
    Public Function RetrieveIntangibleAssetSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@IntangibleAssetCode", SqlDbType.VarChar, 50).Value = _strSearch1IntangibleAsset
            SqlCmd.Parameters.Add("@IntangibleAssetName", SqlDbType.VarChar, 50).Value = _strSearch2IntangibleAsset
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermIntangibleAsset
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageIntangibleAsset
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermIntangibleAsset
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "IntangibleAssetHeader_RetrieveBySearch @IntangibleAssetCode,@IntangibleAssetName, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveIntangibleAssetGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermIntangibleAsset
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageIntangibleAsset
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermIntangibleAsset
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "IntangibleAssetHeaderPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveIntangibleAsset(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermIntangibleAsset
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageIntangibleAsset
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermIntangibleAsset
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "IntangibleAssetHeader_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveIntangibleAssetbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrIntangibleAsset
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "IntangibleAssetHeader_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("IntangibleAssetCode")) Then _IntangibleAssetCode = SqlDr("IntangibleAssetCode")
                If Not IsDBNull(SqlDr("IntangibleAssetDate")) Then _IntangibleAssetDate = SqlDr("IntangibleAssetDate")
                If Not IsDBNull(SqlDr("IntangibleAssetName")) Then _IntangibleAssetName = SqlDr("IntangibleAssetName")
                If Not IsDBNull(SqlDr("IntangibleAssetValue")) Then _IntangibleAssetValue = SqlDr("IntangibleAssetValue")
                If Not IsDBNull(SqlDr("IntangibleAssetMonth")) Then _IntangibleAssetMonth = SqlDr("IntangibleAssetMonth")
                If Not IsDBNull(SqlDr("Description")) Then _IntangibleAssetDescription = SqlDr("Description")
                If Not IsDBNull(SqlDr("IntangibleAssetClosing")) Then _IntangibleAssetClosingDetail = SqlDr("IntangibleAssetClosing")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveIntangibleAssetDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkIntangibleAssetHeader", SqlDbType.BigInt).Value = _Pk_TrIntangibleAsset
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "IntangibleAssetDetail_RetrievebyPk @FkIntangibleAssetHeader"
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

    'Asset Write Off'
    Public Function RetrieveAssetWriteOffSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@AssetWriteOffCode", SqlDbType.VarChar, 50).Value = _strSearch1AssetWriteOff
            SqlCmd.Parameters.Add("@DateStart", SqlDbType.VarChar, 50).Value = _strSearch2AssetWriteOff
            SqlCmd.Parameters.Add("@DateEnd", SqlDbType.VarChar, 50).Value = _strSearch3AssetWriteOff
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermAssetWriteOff
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageAssetWriteOff
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermAssetWriteOff
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "AssetWriteOff_RetrieveBySearch @AssetWriteOffCode,@DateStart,@DateEnd,@SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveAssetWriteOffGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermAssetWriteOff
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageAssetWriteOff
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermAssetWriteOff
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetWriteOffPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveAssetWriteOff(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermAssetWriteOff
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageAssetWriteOff
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermAssetWriteOff
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetWriteOff_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveAssetWriteOffbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrAssetWriteOff
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetWriteOff_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("Code_WriteOff")) Then _Code_WriteOff = SqlDr("Code_WriteOff")
                If Not IsDBNull(SqlDr("Date_WriteOff")) Then _Date_WriteOff = SqlDr("Date_WriteOff")
                If Not IsDBNull(SqlDr("Type_WriteOff")) Then _Type_WriteOff = SqlDr("Type_WriteOff")

                If Not IsDBNull(SqlDr("Fk_CreatorUser")) Then _PICByAssetWriteOff = SqlDr("Fk_CreatorUser")
                If Not IsDBNull(SqlDr("Username_User")) Then _PICCreateByAssetWriteOff = SqlDr("Username_User")
                If Not IsDBNull(SqlDr("Fk_EditorUser")) Then _PICApproveByAssetWriteOff = SqlDr("Fk_EditorUser")
                If Not IsDBNull(SqlDr("Approver")) Then _PICNameApproveAssetWriteOff = SqlDr("Approver")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _PICDateApproveAssetWriteOff = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("ApprovalRemarks_WriteOff")) Then _ApprovalRemarks_WriteOff = SqlDr("ApprovalRemarks_WriteOff")
                If Not IsDBNull(SqlDr("ApprovalStatus_WriteOff")) Then _ApprovalStatus_WriteOff = SqlDr("ApprovalStatus_WriteOff")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveAssetDisposalbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrAssetWriteOff
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetDisposal_RetrieveDisposal @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Fk_MsEmployee")) Then _Fk_MsEmployeeDisposal = SqlDr("Fk_MsEmployee")
                If Not IsDBNull(SqlDr("EmployeeCode")) Then _EmployeeCodeDisposal = SqlDr("EmployeeCode")
                If Not IsDBNull(SqlDr("EmployeeName")) Then _User_AssetDisposal = SqlDr("EmployeeName")
                If Not IsDBNull(SqlDr("Description_AssetDisposal")) Then _Description_AssetDisposal = SqlDr("Description_AssetDisposal")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveAssetTradebypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrAssetWriteOff
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetTrade_RetrieveTrade @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("Fk_MsEmployee")) Then _Fk_MsEmployeeTrade = SqlDr("Fk_MsEmployee")
                If Not IsDBNull(SqlDr("EmployeeCode")) Then _EmployeeCodeTrade = SqlDr("EmployeeCode")
                If Not IsDBNull(SqlDr("EmployeeName")) Then _User_AssetTrade = SqlDr("EmployeeName")
                If Not IsDBNull(SqlDr("Fk_MsCOA")) Then _Fk_MsCOAAssetTrade = SqlDr("Fk_MsCOA")
                If Not IsDBNull(SqlDr("COACode")) Then _COACodeAssetTrade = SqlDr("COACode")
                If Not IsDBNull(SqlDr("COAName")) Then _COANameAssetTrade = SqlDr("COAName")
                If Not IsDBNull(SqlDr("Fk_MsSupplier")) Then _Fk_MsSupplier = SqlDr("Fk_MsSupplier")
                If Not IsDBNull(SqlDr("SupplierName")) Then _SupplierName = SqlDr("SupplierName")
                If Not IsDBNull(SqlDr("TotalAssetTradeOutValue")) Then _TotalAssetTradeOutPrice = SqlDr("TotalAssetTradeOutValue")
                If Not IsDBNull(SqlDr("TotalAssetTradeOutResidueValue")) Then _TotalAssetTradeOutResidueValue = SqlDr("TotalAssetTradeOutResidueValue")
                If Not IsDBNull(SqlDr("TotalAssetTradeOutBookValue")) Then _TotalAssetTradeOutBookValue = SqlDr("TotalAssetTradeOutBookValue")
                If Not IsDBNull(SqlDr("TotalAssetTradeInValue")) Then _TotalAssetTradeInPrice = SqlDr("TotalAssetTradeInValue")
                If Not IsDBNull(SqlDr("Description_AssetTrade")) Then _Description_AssetTrade = SqlDr("Description_AssetTrade")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveAssetSalesbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrAssetWriteOff
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetSales_RetrieveSales @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("Fk_MsEmployee")) Then _Fk_MsEmployeeSales = SqlDr("Fk_MsEmployee")
                If Not IsDBNull(SqlDr("EmployeeCode")) Then _EmployeeCodeSales = SqlDr("EmployeeCode")
                If Not IsDBNull(SqlDr("EmployeeName")) Then _User_AssetSales = SqlDr("EmployeeName")
                If Not IsDBNull(SqlDr("Fk_MsCOA")) Then _Fk_MsCOAAssetSales = SqlDr("Fk_MsCOA")
                If Not IsDBNull(SqlDr("COACode")) Then _COACodeAssetSales = SqlDr("COACode")
                If Not IsDBNull(SqlDr("COAName")) Then _COANameAssetSales = SqlDr("COAName")
                If Not IsDBNull(SqlDr("Fk_MsCustomer")) Then _Fk_MsCustomerSales = SqlDr("Fk_MsCustomer")
                If Not IsDBNull(SqlDr("CustCode")) Then _CustomerCodeSales = SqlDr("CustCode")
                If Not IsDBNull(SqlDr("CustName")) Then _Buyer_AssetSales = SqlDr("CustName")
                If Not IsDBNull(SqlDr("Fk_MsCustomerContact")) Then _Fk_MsCustomerContactSales = SqlDr("Fk_MsCustomerContact")
                If Not IsDBNull(SqlDr("ContactName")) Then _ContactNameSales = SqlDr("ContactName")
                If Not IsDBNull(SqlDr("Mobile")) Then _NoTelp_AssetSales = SqlDr("Mobile")
                If Not IsDBNull(SqlDr("Description_AssetSales")) Then _Description_AssetSales = SqlDr("Description_AssetSales")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrievePopFixedAssetWObypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrAssetRegistration
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetRegistrationWOPopUpAll_RetrievebyPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("AssetRegistrationCode")) Then _AssetRegistrationCode = SqlDr("AssetRegistrationCode")
                If Not IsDBNull(SqlDr("AssetRegistrationName")) Then _AssetRegistrationName = SqlDr("AssetRegistrationName")
                If Not IsDBNull(SqlDr("AssetRegistrationDate")) Then _AssetRegistrationDate = SqlDr("AssetRegistrationDate")
                If Not IsDBNull(SqlDr("Fk_MsPlant")) Then _Fk_MsPlantAssetRegistration = SqlDr("Fk_MsPlant")
                If Not IsDBNull(SqlDr("BranchCode")) Then _PlantCodeAssetRegistration = SqlDr("BranchCode")
                If Not IsDBNull(SqlDr("BranchName")) Then _PlantNameAssetRegistration = SqlDr("BranchName")
                If Not IsDBNull(SqlDr("Category")) Then _AssetRegistrationCategory = SqlDr("Category")
                If Not IsDBNull(SqlDr("Price")) Then _AssetRegistrationPrice = SqlDr("Price")
                If Not IsDBNull(SqlDr("Durability")) Then _AssetRegistrationDurability = SqlDr("Durability")
                If Not IsDBNull(SqlDr("AssetRegistrationUser")) Then _AssetRegistrationUser = SqlDr("AssetRegistrationUser")
                If Not IsDBNull(SqlDr("AssetRegistrationStatus")) Then _AssetRegistrationStatus = SqlDr("AssetRegistrationStatus")
                If Not IsDBNull(SqlDr("ModifiedStatus")) Then _AssetRegistrationModifiedStatus = SqlDr("ModifiedStatus")
                If Not IsDBNull(SqlDr("Description")) Then _AssetRegistrationDescription = SqlDr("Description")
                If Not IsDBNull(SqlDr("ResidueValue_AssetDepreciationHeader")) Then _ResidueValueWriteOff = SqlDr("ResidueValue_AssetDepreciationHeader")
                If Not IsDBNull(SqlDr("BookValue")) Then _BookValueWriteOff = SqlDr("BookValue")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveAssetDisposal(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkAssetWriteOff", SqlDbType.BigInt).Value = _Pk_TrAssetWriteOff
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetDisposal_RetrieveDisposal @FkAssetWriteOff"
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
    Public Function RetrieveAssetDisposalDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkWriteOff", SqlDbType.BigInt).Value = _Pk_TrAssetWriteOff
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetDisposalDetail_Retrieve @FkWriteOff"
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
    Public Function RetrieveAssetTradeIn(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkWriteOff", SqlDbType.BigInt).Value = _Pk_TrAssetWriteOff
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetTradeIn_RetrieveTrade @FkWriteOff"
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
    Public Function RetrieveAssetTradeOut(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkWriteOff", SqlDbType.BigInt).Value = _Pk_TrAssetWriteOff
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetTradeOut_RetrieveTrade @FkWriteOff"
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

    Public Function RetrieveAssetSales(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkAssetWriteOff", SqlDbType.BigInt).Value = _Pk_TrAssetWriteOff
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetSales_RetrieveSales @FkAssetWriteOff"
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
    Public Function RetrieveAssetSalesDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkWriteOff", SqlDbType.BigInt).Value = _Pk_TrAssetWriteOff
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetSalesDetail_Retrieve @FkWriteOff"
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

    'Construction in Progress'

    Public Function RetrieveCIPSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@CIPCode", SqlDbType.VarChar, 50).Value = _strSearch1CIP
            SqlCmd.Parameters.Add("@CIPName", SqlDbType.VarChar, 50).Value = _strSearch2CIP
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCIP
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCIP
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCIP
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "CIPHeader_RetrieveBySearch @CIPCode,@CIPName, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveCIP(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCIP
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCIP
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCIP
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CIPHeader_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveGoodReceiveCIPGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCIP
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCIP
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCIP
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "GoodReceivePopCIP_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveGoodReceiveCIPGroupSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@GRCode", SqlDbType.VarChar, 50).Value = _strSearch1CIP
            SqlCmd.Parameters.Add("@PurchasePart", SqlDbType.VarChar, 50).Value = _strSearch2CIP
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCIP
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCIP
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCIP
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "GoodReceivePopCIP_RetrieveSearch @GRCode,@PurchasePart, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveCIPbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrCIP
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CIPHeader_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("CIPCode")) Then _CIPCode = SqlDr("CIPCode")
                If Not IsDBNull(SqlDr("CIPDate")) Then _CIPDate = SqlDr("CIPDate")
                If Not IsDBNull(SqlDr("CIPName")) Then _CIPName = SqlDr("CIPName")
                If Not IsDBNull(SqlDr("CIPValue")) Then _CIPValue = SqlDr("CIPValue")
                If Not IsDBNull(SqlDr("CIPMonth")) Then _CIPMonth = SqlDr("CIPMonth")
                If Not IsDBNull(SqlDr("Description")) Then _CIPDescription = SqlDr("Description")
                If Not IsDBNull(SqlDr("CIPClosing")) Then _CIPClosingDetail = SqlDr("CIPClosing")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveCIPDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkCIP", SqlDbType.BigInt).Value = _Pk_TrCIP
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CIPDetail_RetrievebyPk @FkCIP"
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
    Public Function RetrieveGoodReceivePopCIPbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrGoodReceiveCIP
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "GoodReceivePopCIP_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("GoodReceiveCode")) Then _GoodReceiveCodeCIP = SqlDr("GoodReceiveCode")
                If Not IsDBNull(SqlDr("PurchasePartName")) Then _PurchasePartNameCIP = SqlDr("PurchasePartName")
                If Not IsDBNull(SqlDr("QuantityGR")) Then _QuantityCIP = SqlDr("QuantityGR")
                If Not IsDBNull(SqlDr("FkUOM")) Then _Fk_UomQuantityCIP = SqlDr("FkUOM")
                If Not IsDBNull(SqlDr("UOMQuantity")) Then _UomQuantityCIP = SqlDr("UOMQuantity")
            End While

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

    'Asset Registration'
    Public Function CreateAccessTrailAssetRegistration(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByAssetRegistration
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateAssetRegistration
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageAssetRegistration
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionAssetRegistration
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
    Public Function CreateActionTrailAssetRegistration(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageAssetRegistration
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeAssetRegistration
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByAssetRegistration
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateAssetRegistration
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionAssetRegistration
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
    'Asset Mutation'
    Public Function CreateAccessTrailAssetMutation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByAssetMutation
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateAssetMutation
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageAssetMutation
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionAssetMutation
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


    Public Function CreateActionTrailAssetMutation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageAssetMutation
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeAssetMutation
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByAssetMutation
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateAssetMutation
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionAssetMutation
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

    'Intangible Asset'
    Public Function CreateAccessTrailIntangibleAsset(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByIntangibleAsset
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateIntangibleAsset
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageIntangibleAsset
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionIntangibleAsset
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


    Public Function CreateActionTrailIntangibleAsset(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageIntangibleAsset
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeIntangibleAsset
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByIntangibleAsset
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateIntangibleAsset
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionIntangibleAsset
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
    'Asset Write Off'
    Public Function CreateAccessTrailAssetWriteOff(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByAssetWriteOff
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateAssetWriteOff
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageAssetWriteOff
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionAssetWriteOff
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


    Public Function CreateActionTrailAssetWriteOff(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageAssetWriteOff
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeAssetWriteOff
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByAssetWriteOff
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateAssetWriteOff
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionAssetWriteOff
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

    'Construction in Progress'
    Public Function CreateAccessTrailCIP(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByCIP
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateCIP
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageCIP
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionCIP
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


    Public Function CreateActionTrailCIP(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageCIP
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeCIP
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByCIP
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateCIP
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionCIP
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

#Region "Insert"
    'Asset Mutation'
    Public Function CreateAssetMutation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Dim Sqldr As SqlDataReader

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@AssetMutationCode", SqlDbType.VarChar, 50).Value = _Code_AssetMutation
            SqlCmd.Parameters.Add("@AssetMutationDate", SqlDbType.DateTime).Value = _Date_AssetMutation
            SqlCmd.Parameters.Add("@FixedAsset", SqlDbType.BigInt).Value = _Fk_TrAssetRegistrationMutation
            SqlCmd.Parameters.Add("@SourcePlant", SqlDbType.BigInt).Value = _Fk_MsPlantAssetMutation
            SqlCmd.Parameters.Add("@DestinationUser", SqlDbType.VarChar, 50).Value = _DestinationUser_AssetMutation
            SqlCmd.Parameters.Add("@DestinationPlant", SqlDbType.BigInt).Value = _DestinationPlant_AssetMutation
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description_AssetMutation
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionAssetMutation
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByAssetMutation
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetMutation_Insert @AssetMutationCode,@AssetMutationDate,@FixedAsset,@SourcePlant,@DestinationUser,@DestinationPlant,@Description,@PICPosition,@PIC"
            SqlCmd.Connection = SqlConn
            Sqldr = SqlCmd.ExecuteReader

            While Sqldr.Read
                If Not IsDBNull(Sqldr("Result")) Then _Pk_TrAssetMutation = Convert.ToInt32(Sqldr("Result"))
            End While
            Sqldr.Close()

            If _Pk_TrAssetMutation = 0 Then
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

    'Intangible Asset'
    Public Function CreateIntangibleAsset(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim Sqldr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@IntangibleAssetCode", SqlDbType.VarChar, 20).Value = _IntangibleAssetCode
            SqlCmd.Parameters.Add("@IntangibleAssetDate", SqlDbType.DateTime).Value = _IntangibleAssetDate
            SqlCmd.Parameters.Add("@IntangibleAssetName", SqlDbType.VarChar, 50).Value = _IntangibleAssetName
            SqlCmd.Parameters.Add("@IntangibleAssetValue", SqlDbType.Decimal).Value = _IntangibleAssetValue
            SqlCmd.Parameters.Add("@IntangibleAssetMonth", SqlDbType.Int).Value = _IntangibleAssetMonth
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _IntangibleAssetDescription
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByIntangibleAsset
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "IntangibleAssetHeader_Insert @IntangibleAssetCode,@IntangibleAssetDate,@IntangibleAssetName,@IntangibleAssetValue,@IntangibleAssetMonth,@Description,@PIC"
            SqlCmd.Connection = SqlConn
            Sqldr = SqlCmd.ExecuteReader()

            Sqldr.Read()
            _Pk_TrIntangibleAsset = Sqldr("Result").ToString()
            Sqldr.Close()

            For i As Integer = 0 To _dtIntangibleAsset.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@IntangibleAssetHeader", SqlDbType.BigInt).Value = _Pk_TrIntangibleAsset
                SqlCmd.Parameters.Add("@IntangibleAssetDetailName", SqlDbType.VarChar, 50).Value = _dtIntangibleAsset.Rows(i).Item("IntangibleAssetDetailName").ToString()
                SqlCmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = _dtIntangibleAsset.Rows(i).Item("Quantity").ToString()
                SqlCmd.Parameters.Add("@UomQuantity", SqlDbType.BigInt).Value = _dtIntangibleAsset.Rows(i).Item("Fk_UomQuantity")
                SqlCmd.Parameters.Add("@COA", SqlDbType.BigInt).Value = _dtIntangibleAsset.Rows(i).Item("Fk_MsCOA").ToString()
                SqlCmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = _dtIntangibleAsset.Rows(i).Item("Price")
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "IntangibleAssetDetail_Insert @IntangibleAssetHeader,@IntangibleAssetDetailName,@Quantity,@UomQuantity,@COA,@Price"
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

    'Asset Write Off'

    Public Function CreateAssetWriteOff(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Dim Sqldr As SqlDataReader

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            'SqlCmd.Parameters.Add("@FkPurchaseReceive", SqlDbType.BigInt).Value = _Fk_TrPurchaseReceive
            SqlCmd.Parameters.Add("@AssetWriteOffCode", SqlDbType.VarChar, 50).Value = _Code_WriteOff
            SqlCmd.Parameters.Add("@AssetWriteOffDate", SqlDbType.DateTime).Value = _Date_WriteOff
            SqlCmd.Parameters.Add("@AssetWriteOffType", SqlDbType.VarChar, 50).Value = _Type_WriteOff
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionAssetMutation
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByAssetWriteOff
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetWriteOff_Insert @AssetWriteOffCode,@AssetWriteOffDate,@AssetWriteOffType,@PICPosition,@PIC" ', @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            Sqldr = SqlCmd.ExecuteReader
            'SqlCmd.ExecuteNonQuery()

            While Sqldr.Read
                If Not IsDBNull(Sqldr("Result")) Then _Pk_TrAssetWriteOff = Convert.ToInt32(Sqldr("Result"))
            End While
            Sqldr.Close()

            If _Pk_TrAssetWriteOff = 0 Then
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
    Public Function CreateAssetDisposal(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Dim Sqldr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkAssetWriteOff", SqlDbType.BigInt).Value = _Pk_TrAssetWriteOff
            SqlCmd.Parameters.Add("@Employee", SqlDbType.BigInt).Value = _Fk_MsEmployeeDisposal
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description_AssetDisposal
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetDisposal_Insert @FkAssetWriteOff,@Employee,@Description"
            SqlCmd.Connection = SqlConn
            Sqldr = SqlCmd.ExecuteReader()

            Sqldr.Read()
            _Fk_TrAssetDisposal = Sqldr("Result").ToString()
            Sqldr.Close()

            For i As Integer = 0 To _dtDisposal.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@FkAssetDisposal", SqlDbType.BigInt).Value = _Fk_TrAssetDisposal
                SqlCmd.Parameters.Add("@AssetDisposal", SqlDbType.BigInt).Value = _dtDisposal.Rows(i).Item("Fk_TrAssetRegistration").ToString()
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "AssetDisposalDetail_Insert @FkAssetDisposal,@AssetDisposal"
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
    Public Function CreateAssetTrade(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Dim Sqldr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkAssetWriteOff", SqlDbType.BigInt).Value = _Pk_TrAssetWriteOff
            SqlCmd.Parameters.Add("@Employee", SqlDbType.BigInt).Value = _Fk_MsEmployeeTrade
            SqlCmd.Parameters.Add("@COA", SqlDbType.BigInt).Value = _Fk_MsCOAAssetTrade
            SqlCmd.Parameters.Add("@Supplier", SqlDbType.BigInt).Value = _Fk_MsSupplier
            SqlCmd.Parameters.Add("@TotalAssetTradeOutValue", SqlDbType.Decimal).Value = _TotalAssetTradeOutPrice
            SqlCmd.Parameters.Add("@TotalAssetTradeOutResidueValue", SqlDbType.Decimal).Value = _TotalAssetTradeOutResidueValue
            SqlCmd.Parameters.Add("@TotalAssetTradeOutBookValue", SqlDbType.Decimal).Value = _TotalAssetTradeOutBookValue
            SqlCmd.Parameters.Add("@TotalAssetTradeInValue", SqlDbType.Decimal).Value = _TotalAssetTradeInPrice
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description_AssetTrade
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetTrade_Insert @FkAssetWriteOff,@Employee,@COA,@Supplier,@TotalAssetTradeOutValue,@TotalAssetTradeOutResidueValue,@TotalAssetTradeOutBookValue,@TotalAssetTradeInValue,@Description"
            SqlCmd.Connection = SqlConn
            Sqldr = SqlCmd.ExecuteReader()

            Sqldr.Read()
            _Fk_TrAssetTrade = Sqldr("Result").ToString()
            Sqldr.Close()

            For i As Integer = 0 To _dtTradeOut.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@FkAssetTrade", SqlDbType.BigInt).Value = _Fk_TrAssetTrade
                SqlCmd.Parameters.Add("@AssetOut", SqlDbType.BigInt).Value = _dtTradeOut.Rows(i).Item("Fk_TrAssetRegistration").ToString()
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "AssetTradeOut_Insert @FkAssetTrade,@AssetOut"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            For i As Integer = 0 To _dtTradeIn.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@FkAssetTrade", SqlDbType.BigInt).Value = _Fk_TrAssetTrade
                SqlCmd.Parameters.Add("@AssetTradeName", SqlDbType.VarChar, 50).Value = _dtTradeIn.Rows(i).Item("AssetTradeInName").ToString()
                SqlCmd.Parameters.Add("@AssetTradeDate", SqlDbType.DateTime).Value = _dtTradeIn.Rows(i).Item("AssetTradeiNDate").ToString()
                SqlCmd.Parameters.Add("@Plant", SqlDbType.BigInt).Value = _dtTradeIn.Rows(i).Item("Fk_MsPlant").ToString()
                SqlCmd.Parameters.Add("@Category", SqlDbType.VarChar, 50).Value = _dtTradeIn.Rows(i).Item("AssetTradeInCategory").ToString()
                SqlCmd.Parameters.Add("@AssetTradePrice", SqlDbType.Decimal).Value = _dtTradeIn.Rows(i).Item("AssetTradeInPrice").ToString()
                SqlCmd.Parameters.Add("@AssetTradeDurability", SqlDbType.Int).Value = _dtTradeIn.Rows(i).Item("AssetTradeInDurability").ToString()
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "AssetTradeIn_Insert @FkAssetTrade,@AssetTradeName,@AssetTradeDate,@Plant,@Category,@AssetTradePrice,@AssetTradeDurability"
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
    Public Function CreateAssetSales(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Dim Sqldr As SqlDataReader

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkAssetWriteOff", SqlDbType.BigInt).Value = _Pk_TrAssetWriteOff
            SqlCmd.Parameters.Add("@Employee", SqlDbType.BigInt).Value = _Fk_MsEmployeeSales
            SqlCmd.Parameters.Add("@COA", SqlDbType.BigInt).Value = _Fk_MsCOAAssetSales
            SqlCmd.Parameters.Add("@Customer", SqlDbType.BigInt).Value = _Fk_MsCustomerSales
            SqlCmd.Parameters.Add("@CustomerContact", SqlDbType.BigInt).Value = _Fk_MsCustomerContactSales
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description_AssetSales
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetSales_Insert @FkAssetWriteOff,@Employee,@COA,@Customer,@CustomerContact,@Description"
            SqlCmd.Connection = SqlConn
            Sqldr = SqlCmd.ExecuteReader()

            Sqldr.Read()
            _Fk_TrAssetSales = Sqldr("Result").ToString()
            Sqldr.Close()

            For i As Integer = 0 To _dtSales.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@FkAssetSales", SqlDbType.BigInt).Value = _Fk_TrAssetSales
                SqlCmd.Parameters.Add("@AssetSales", SqlDbType.BigInt).Value = _dtSales.Rows(i).Item("Fk_TrAssetRegistration").ToString()
                SqlCmd.Parameters.Add("@Subtotal", SqlDbType.Decimal).Value = _dtSales.Rows(i).Item("Subtotal_AssetSales").ToString()
                SqlCmd.Parameters.Add("@PPN", SqlDbType.Int).Value = _dtSales.Rows(i).Item("PPN_AssetSales").ToString()
                SqlCmd.Parameters.Add("@GrandTotal", SqlDbType.Decimal).Value = _dtSales.Rows(i).Item("GrandTotal_AssetSales").ToString()
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "AssetSalesDetail_Insert @FkAssetSales,@AssetSales,@Subtotal,@PPN,@GrandTotal"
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

    'Construction is Progress'
    Public Function CreateCIP(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim Sqldr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@CIPCode", SqlDbType.VarChar, 20).Value = _CIPCode
            SqlCmd.Parameters.Add("@CIPDate", SqlDbType.DateTime).Value = _CIPDate
            SqlCmd.Parameters.Add("@CIPName", SqlDbType.VarChar, 50).Value = _CIPName
            SqlCmd.Parameters.Add("@CIPValue", SqlDbType.Decimal).Value = _CIPValue
            SqlCmd.Parameters.Add("@CIPMonth", SqlDbType.Int).Value = _CIPMonth
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _CIPDescription
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByCIP
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CIPHeader_Insert @CIPCode,@CIPDate,@CIPName,@CIPValue,@CIPMonth,@Description,@PIC"
            SqlCmd.Connection = SqlConn
            Sqldr = SqlCmd.ExecuteReader()

            Sqldr.Read()
            _Pk_TrCIP = Sqldr("Result").ToString()
            Sqldr.Close()

            For i As Integer = 0 To _dtCIP.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@CIPHeader", SqlDbType.BigInt).Value = _Pk_TrCIP
                SqlCmd.Parameters.Add("@GR", SqlDbType.BigInt).Value = _dtCIP.Rows(i).Item("Fk_TrGoodReceive").ToString()
                SqlCmd.Parameters.Add("@CIPDetailName", SqlDbType.VarChar, 50).Value = _dtCIP.Rows(i).Item("CIPDetailName").ToString()
                SqlCmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = _dtCIP.Rows(i).Item("Quantity").ToString()
                SqlCmd.Parameters.Add("@UomQuantity", SqlDbType.BigInt).Value = _dtCIP.Rows(i).Item("Fk_UomQuantity")
                SqlCmd.Parameters.Add("@COA", SqlDbType.BigInt).Value = _dtCIP.Rows(i).Item("Fk_MsCOA").ToString()
                SqlCmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = _dtCIP.Rows(i).Item("Price").ToString()
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "CIPDetail_Insert @CIPHeader,@GR,@CIPDetailName,@Quantity,@UomQuantity,@COA,@Price"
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

#Region "Edit"
    'Asset Management'
    Public Function EditAssetManagement(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.VarChar, 10).Value = _Pk_TrAssetRegistration
            SqlCmd.Parameters.Add("@User", SqlDbType.VarChar, 50).Value = _AssetRegistrationUser
            SqlCmd.Parameters.Add("@ModifiedStatus", SqlDbType.VarChar, 50).Value = _AssetRegistrationModifiedStatus
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByAssetRegistration
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = _AssetRegistrationDescription
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetManagement_Edit @Pk, @User, @ModifiedStatus, @PIC, @Description"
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
    'Asset Mutation'
    Public Function EditAssetMutation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.VarChar, 10).Value = _Pk_TrAssetMutation
            SqlCmd.Parameters.Add("@FixedAsset", SqlDbType.BigInt).Value = _Fk_TrAssetRegistrationMutation
            SqlCmd.Parameters.Add("@SourcePlant", SqlDbType.BigInt).Value = _Fk_MsPlantAssetMutation
            SqlCmd.Parameters.Add("@DestinationUser", SqlDbType.VarChar, 50).Value = _DestinationUser_AssetMutation
            SqlCmd.Parameters.Add("@DestinationPlant", SqlDbType.BigInt).Value = _DestinationPlant_AssetMutation
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description_AssetMutation
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionAssetMutation
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByAssetMutation
            SqlCmd.Parameters.Add("@ApprovalStatus", SqlDbType.VarChar, 50).Value = _ApprovalStatus_AssetMutation

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetMutation_Edit @Pk,@FixedAsset,@SourcePlant,@DestinationUser,@DestinationPlant,@Description,@PICPosition,@PIC,@ApprovalStatus"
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

    'Intangible Asset'
    'Public Function EditIntangibleAsset(ByRef strErrorMessage As String) As Boolean
    '    Dim SqlConn As New SqlConnection(_IBSConnectionString)
    '    Dim SqlTransc As SqlTransaction
    '    Dim SqlCmd As New SqlCommand
    '    Dim dsData As New DataSet
    '    Dim dr As SqlDataReader
    '    Try
    '        SqlConn.Open()
    '        SqlTransc = SqlConn.BeginTransaction
    '        SqlCmd.Transaction = SqlTransc
    '        SqlCmd.Parameters.Add("@Pk", SqlDbType.VarChar, 10).Value = _Pk_TrIntangibleAsset
    '        SqlCmd.Parameters.Add("@IntangibleAssetName", SqlDbType.VarChar, 50).Value = _IntangibleAssetName
    '        SqlCmd.Parameters.Add("@IntangibleAssetValue", SqlDbType.Decimal).Value = _IntangibleAssetValue
    '        SqlCmd.Parameters.Add("@IntangibleAssetMonth", SqlDbType.Int).Value = _IntangibleAssetMonth
    '        SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _IntangibleAssetDescription
    '        SqlCmd.Parameters.Add("@Close", SqlDbType.Bit).Value = _IntangibleAssetClosing
    '        SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByIntangibleAsset
    '        SqlCmd.CommandType = CommandType.Text
    '        SqlCmd.CommandText = "IntangibleAssetHeader_Edit @Pk,@IntangibleAssetName,@IntangibleAssetValue,@IntangibleAssetMonth,@Description,@Close,@PIC"
    '        SqlCmd.Connection = SqlConn
    '        dr = SqlCmd.ExecuteReader()

    '        While Dr.Read
    '            If Not IsDBNull(dr("Result")) Then _Pk_TrIntangibleAsset = dr("Result")
    '        End While

    '        Dr.Close()

    '        SqlCmd.Parameters.Clear()
    '        SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrIntangibleAsset
    '        SqlCmd.CommandType = CommandType.Text
    '        SqlCmd.CommandText = "IntangibleAssetDetail_Delete @Pk"
    '        SqlCmd.Connection = SqlConn
    '        SqlCmd.ExecuteNonQuery()

    '        For i As Integer = 0 To _dtIntangibleAsset.Rows.Count - 1
    '            SqlCmd.Parameters.Clear()
    '            SqlCmd.Parameters.Add("@IntangibleAssetHeader", SqlDbType.BigInt).Value = _Pk_TrIntangibleAsset
    '            SqlCmd.Parameters.Add("@IntangibleAssetDetailName", SqlDbType.VarChar, 50).Value = _dtIntangibleAsset.Rows(i).Item("IntangibleAssetDetailName").ToString()
    '            SqlCmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = _dtIntangibleAsset.Rows(i).Item("Quantity").ToString()
    '            SqlCmd.Parameters.Add("@UomQuantity", SqlDbType.BigInt).Value = _dtIntangibleAsset.Rows(i).Item("Fk_UomQuantity")
    '            SqlCmd.Parameters.Add("@COA", SqlDbType.BigInt).Value = _dtIntangibleAsset.Rows(i).Item("Fk_MsCOA").ToString()
    '            SqlCmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = _dtIntangibleAsset.Rows(i).Item("Price")
    '            SqlCmd.CommandType = CommandType.Text
    '            SqlCmd.CommandText = "IntangibleAssetDetail_Insert @IntangibleAssetHeader,@IntangibleAssetDetailName,@Quantity,@UomQuantity,@COA,@Price"
    '            SqlCmd.Connection = SqlConn
    '            SqlCmd.ExecuteNonQuery()
    '        Next

    '        SqlTransc.Commit()
    '        Return True
    '    Catch ex As Exception
    '        strErrorMessage = ex.Message
    '        Return False
    '    Finally
    '        SqlConn.Close()
    '    End Try
    'End Function
    Public Function EditIntangibleAsset(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.VarChar, 10).Value = _Pk_TrIntangibleAsset
            SqlCmd.Parameters.Add("@IntangibleAssetName", SqlDbType.VarChar, 50).Value = _IntangibleAssetName
            SqlCmd.Parameters.Add("@IntangibleAssetValue", SqlDbType.Decimal).Value = _IntangibleAssetValue
            SqlCmd.Parameters.Add("@IntangibleAssetMonth", SqlDbType.Int).Value = _IntangibleAssetMonth
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _IntangibleAssetDescription
            SqlCmd.Parameters.Add("@Close", SqlDbType.Bit).Value = _IntangibleAssetClosing
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByIntangibleAsset
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "IntangibleAssetHeader_Edit @Pk,@IntangibleAssetName,@IntangibleAssetValue,@IntangibleAssetMonth,@Description,@Close,@PIC"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader()

            While dr.Read
                If Not IsDBNull(dr("Result")) Then _Pk_TrIntangibleAsset = dr("Result")
            End While

            dr.Close()

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrIntangibleAsset
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "IntangibleAssetDetail_Delete @Pk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtIntangibleAsset.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@IntangibleAssetHeader", SqlDbType.BigInt).Value = _Pk_TrIntangibleAsset
                SqlCmd.Parameters.Add("@IntangibleAssetDetailName", SqlDbType.VarChar, 50).Value = _dtIntangibleAsset.Rows(i).Item("IntangibleAssetDetailName").ToString()
                SqlCmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = _dtIntangibleAsset.Rows(i).Item("Quantity").ToString()
                SqlCmd.Parameters.Add("@UomQuantity", SqlDbType.BigInt).Value = _dtIntangibleAsset.Rows(i).Item("Fk_UomQuantity")
                SqlCmd.Parameters.Add("@COA", SqlDbType.BigInt).Value = _dtIntangibleAsset.Rows(i).Item("Fk_MsCOA").ToString()
                SqlCmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = _dtIntangibleAsset.Rows(i).Item("Price")
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "IntangibleAssetDetail_Insert @IntangibleAssetHeader,@IntangibleAssetDetailName,@Quantity,@UomQuantity,@COA,@Price"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrIntangibleAsset
            SqlCmd.Parameters.Add("@Close", SqlDbType.BigInt).Value = _IntangibleAssetClosing
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "IntagibleAssetHeader_Close @Pk,@Close"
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
    'Asset Write Off'
    Public Function EditAssetWriteOff(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrAssetWriteOff
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionAssetWriteOff
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByAssetWriteOff
            SqlCmd.Parameters.Add("@ApprovalStatus", SqlDbType.VarChar, 50).Value = _ApprovalStatus_WriteOff
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetWriteOff_Edit @Pk,@PICPosition,@PIC,@ApprovalStatus"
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
    Public Function EditAssetDisposal(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Dim Sqldr As SqlDataReader

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrAssetWriteOff
            SqlCmd.Parameters.Add("@User", SqlDbType.VarChar, 50).Value = _User_AssetDisposal
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description_AssetDisposal
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetDisposal_Edit @Pk,@User,@Description"
            SqlCmd.Connection = SqlConn
            Sqldr = SqlCmd.ExecuteReader()

            While SqlDr.Read
                If Not IsDBNull(Sqldr("Result")) Then _Fk_TrAssetDisposal = Sqldr("Result")
            End While
            Sqldr.Close()

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Fk_TrAssetDisposal
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetDisposalDetail_Delete @Pk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtDisposal.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@FkAssetDisposal", SqlDbType.BigInt).Value = _Fk_TrAssetDisposal
                SqlCmd.Parameters.Add("@AssetDisposal", SqlDbType.BigInt).Value = _dtDisposal.Rows(i).Item("Fk_TrAssetRegistration").ToString()
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "AssetDisposalDetail_Insert @FkAssetDisposal,@AssetDisposal"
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
    Public Function EditAssetTrade(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Dim Sqldr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrAssetWriteOff
            SqlCmd.Parameters.Add("@Employee", SqlDbType.BigInt).Value = _Fk_MsEmployeeTrade
            SqlCmd.Parameters.Add("@COA", SqlDbType.BigInt).Value = _Fk_MsCOAAssetTrade
            SqlCmd.Parameters.Add("@Supplier", SqlDbType.BigInt).Value = _Fk_MsSupplier
            SqlCmd.Parameters.Add("@TotalAssetTradeOutValue", SqlDbType.Decimal).Value = _TotalAssetTradeOutPrice
            SqlCmd.Parameters.Add("@TotalAssetTradeOutResidueValue", SqlDbType.Decimal).Value = _TotalAssetTradeOutResidueValue
            SqlCmd.Parameters.Add("@TotalAssetTradeOutBookValue", SqlDbType.Decimal).Value = _TotalAssetTradeOutBookValue
            SqlCmd.Parameters.Add("@TotalAssetTradeInValue", SqlDbType.Decimal).Value = _TotalAssetTradeInPrice
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description_AssetTrade
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetTrade_Edit @Pk,@Employee,@COA,@Supplier,@TotalAssetTradeOutValue,@TotalAssetTradeOutResidueValue,@TotalAssetTradeOutBookValue,@TotalAssetTradeInValue,@Description"
            SqlCmd.Connection = SqlConn
            Sqldr = SqlCmd.ExecuteReader()

            While SqlDr.Read
                If Not IsDBNull(Sqldr("Result")) Then _Fk_TrAssetTrade = Sqldr("Result")
            End While
            Sqldr.Close()

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Fk_TrAssetTrade
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetTradeOut_Delete @Pk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtTradeOut.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@FkAssetTrade", SqlDbType.BigInt).Value = _Fk_TrAssetTrade
                SqlCmd.Parameters.Add("@AssetOut", SqlDbType.BigInt).Value = _dtTradeOut.Rows(i).Item("Fk_TrAssetRegistration").ToString()
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "AssetTradeOut_Insert @FkAssetTrade,@AssetOut"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Fk_TrAssetTrade
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetTradeIn_Delete @Pk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtTradeIn.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@FkAssetTrade", SqlDbType.BigInt).Value = _Fk_TrAssetTrade
                SqlCmd.Parameters.Add("@AssetTradeName", SqlDbType.VarChar, 50).Value = _dtTradeIn.Rows(i).Item("AssetTradeInName").ToString()
                SqlCmd.Parameters.Add("@AssetTradeDate", SqlDbType.DateTime).Value = _dtTradeIn.Rows(i).Item("AssetTradeiNDate").ToString()
                SqlCmd.Parameters.Add("@Plant", SqlDbType.BigInt).Value = _dtTradeIn.Rows(i).Item("Fk_MsPlant").ToString()
                SqlCmd.Parameters.Add("@Category", SqlDbType.VarChar, 50).Value = _dtTradeIn.Rows(i).Item("AssetTradeInCategory").ToString()
                SqlCmd.Parameters.Add("@AssetTradePrice", SqlDbType.Decimal).Value = _dtTradeIn.Rows(i).Item("AssetTradeInPrice").ToString()
                SqlCmd.Parameters.Add("@AssetTradeDurability", SqlDbType.Int).Value = _dtTradeIn.Rows(i).Item("AssetTradeInDurability").ToString()
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "AssetTradeIn_Insert @FkAssetTrade,@AssetTradeName,@AssetTradeDate,@Plant,@Category,@AssetTradePrice,@AssetTradeDurability"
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
    Public Function EditAssetSales(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Dim Sqldr As SqlDataReader

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkAssetWriteOff", SqlDbType.BigInt).Value = _Pk_TrAssetWriteOff
            SqlCmd.Parameters.Add("@Employee", SqlDbType.BigInt).Value = _Fk_MsEmployeeSales
            SqlCmd.Parameters.Add("@COA", SqlDbType.BigInt).Value = _Fk_MsCOAAssetSales
            SqlCmd.Parameters.Add("@Customer", SqlDbType.BigInt).Value = _Fk_MsCustomerSales
            SqlCmd.Parameters.Add("@CustomerContact", SqlDbType.BigInt).Value = _Fk_MsCustomerContactSales
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description_AssetSales
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetSales_Edit @FkAssetWriteOff,@Employee,@COA,@Customer,@CustomerContact,@Description"
            SqlCmd.Connection = SqlConn
            Sqldr = SqlCmd.ExecuteReader()

            Sqldr.Read()
            _Fk_TrAssetSales = Sqldr("Result").ToString()
            Sqldr.Close()

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Fk_TrAssetSales
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetSalesDetail_Delete @Pk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtSales.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@FkAssetSales", SqlDbType.BigInt).Value = _Fk_TrAssetSales
                SqlCmd.Parameters.Add("@AssetSales", SqlDbType.BigInt).Value = _dtSales.Rows(i).Item("Fk_TrAssetRegistration").ToString()
                SqlCmd.Parameters.Add("@Subtotal", SqlDbType.Decimal).Value = _dtSales.Rows(i).Item("Subtotal_AssetSales").ToString()
                SqlCmd.Parameters.Add("@PPN", SqlDbType.Int).Value = _dtSales.Rows(i).Item("PPN_AssetSales").ToString()
                SqlCmd.Parameters.Add("@GrandTotal", SqlDbType.Decimal).Value = _dtSales.Rows(i).Item("GrandTotal_AssetSales").ToString()
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "AssetSalesDetail_Insert @FkAssetSales,@AssetSales,@Subtotal,@PPN,@GrandTotal"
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

    'Construction in Progress'
    Public Function EditCIP(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.VarChar, 10).Value = _Pk_TrCIP
            SqlCmd.Parameters.Add("@CIPName", SqlDbType.VarChar, 50).Value = _CIPName
            SqlCmd.Parameters.Add("@CIPValue", SqlDbType.Decimal).Value = _CIPValue
            SqlCmd.Parameters.Add("@CIPMonth", SqlDbType.Int).Value = _CIPMonth
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _CIPDescription
            SqlCmd.Parameters.Add("@Close", SqlDbType.Bit).Value = _CIPClosing
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByCIP
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CIPHeader_Edit @Pk,@CIPName,@CIPValue,@CIPMonth,@Description,@Close,@PIC"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader()

            While dr.Read
                If Not IsDBNull(dr("Result")) Then _Pk_TrCIP = dr("Result")
            End While

            dr.Close()

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrCIP
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CIPDetail_Delete @Pk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtCIP.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@CIPHeader", SqlDbType.BigInt).Value = _Pk_TrCIP
                SqlCmd.Parameters.Add("@GR", SqlDbType.BigInt).Value = _dtCIP.Rows(i).Item("Fk_TrGoodReceive").ToString()
                SqlCmd.Parameters.Add("@CIPDetailName", SqlDbType.VarChar, 50).Value = _dtCIP.Rows(i).Item("CIPDetailName").ToString()
                SqlCmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = _dtCIP.Rows(i).Item("Quantity").ToString()
                SqlCmd.Parameters.Add("@UomQuantity", SqlDbType.BigInt).Value = _dtCIP.Rows(i).Item("Fk_UomQuantity")
                SqlCmd.Parameters.Add("@COA", SqlDbType.BigInt).Value = _dtCIP.Rows(i).Item("Fk_MsCOA").ToString()
                SqlCmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = _dtCIP.Rows(i).Item("Price")
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "CIPDetail_Insert @CIPHeader,@GR,@CIPDetailName,@Quantity,@UomQuantity,@COA,@Price"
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
    'Asset Mutation'
    Public Function RemoveAssetMutation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrAssetMutation
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByAssetMutation
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.VarChar, 50).Value = _PICPositionAssetMutation

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetMutation_Delete @Pk, @PIC, @PICPosition" ', @PICBranch, @PICPosition"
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

    'Intangible Asset'
    Public Function RemoveIntangibleAsset(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrIntangibleAsset
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByIntangibleAsset

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "IntangibleAssetHeader_Delete @Pk, @PIC" ', @PICBranch, @PICPosition"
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

    'Asset Write Off'
    Public Function RemoveAssetWriteOff(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrAssetWriteOff
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByAssetWriteOff
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.VarChar, 50).Value = _PICPositionAssetWriteOff

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetWriteOff_Delete @Pk, @PIC, @PICPosition" ', @PICBranch, @PICPosition"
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

    'Construction in Progress'
    Public Function RemoveCIP(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrCIP
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByCIP

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CIPHeader_Delete @Pk, @PIC" ', @PICBranch, @PICPosition"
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
    'Asset Mutation'
    Public Function ApproveAssetMutation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrAssetMutation
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByAssetMutation
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionAssetMutation
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarks_AssetMutation
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetMutation_Approve @Pk, @PIC, @PICPosition, @ApprovalRemarks"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_TrAssetMutation = SqlDr("Result")
            End While
            SqlDr.Close()

            If _Pk_TrAssetMutation = 0 Then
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

    Public Function PendingAssetMutation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrAssetMutation
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByAssetMutation
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionAssetMutation
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarks_AssetMutation
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetMutation_Pending @Pk, @PIC, @PICPosition, @ApprovalRemarks"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_TrAssetMutation = SqlDr("Result")
            End While
            SqlDr.Close()

            If _Pk_TrAssetMutation = 0 Then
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

    Public Function RejectAssetMutation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrAssetMutation
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByAssetMutation
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionAssetMutation
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarks_AssetMutation
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetMutation_Reject @Pk, @PIC, @PICPosition, @ApprovalRemarks"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_TrAssetMutation = SqlDr("Result")
            End While
            SqlDr.Close()

            If _Pk_TrAssetMutation = 0 Then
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

    Public Function SendAssetMutation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrAssetMutation
            SqlCmd.Parameters.Add("@SendDate", SqlDbType.DateTime).Value = _SendDate_AssetMutation
            SqlCmd.Parameters.Add("@SendRemarks", SqlDbType.VarChar, -1).Value = _SendRemarks_AssetMutation
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetMutation_Send @Pk, @SendDate, @SendRemarks"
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

    Public Function ReceiveAssetMutation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrAssetMutation
            SqlCmd.Parameters.Add("@ReceiveDate", SqlDbType.DateTime).Value = _ReceiveDate_AssetMutation
            SqlCmd.Parameters.Add("@ReceiveRemarks", SqlDbType.VarChar, 250).Value = _ReceiveRemarks_AssetMutation
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetMutation_Receive @Pk, @ReceiveDate, @ReceiveRemarks"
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

    'Asset Write Off'
    Public Function ApproveAssetWriteOff(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrAssetWriteOff
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByAssetWriteOff
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionAssetWriteOff
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarks_WriteOff
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetWriteOff_Approve @Pk, @PIC, @PICPosition, @ApprovalRemarks"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_TrAssetWriteOff = SqlDr("Result")
            End While
            SqlDr.Close()

            If _Pk_TrAssetWriteOff = 0 Then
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

    Public Function PendingAssetWriteOff(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrAssetWriteOff
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByAssetWriteOff
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionAssetWriteOff
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarks_WriteOff
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetWriteOff_Pending @Pk, @PIC, @PICPosition, @ApprovalRemarks"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_TrAssetWriteOff = SqlDr("Result")
            End While
            SqlDr.Close()

            If _Pk_TrAssetWriteOff = 0 Then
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

    Public Function RejectAssetWriteOff(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrAssetWriteOff
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByAssetWriteOff
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionAssetWriteOff
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarks_WriteOff
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetWriteOff_Reject @Pk, @PIC, @PICPosition, @ApprovalRemarks"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_TrAssetWriteOff = SqlDr("Result")
            End While
            SqlDr.Close()

            If _Pk_TrAssetWriteOff = 0 Then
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
End Class
