Imports System.Data.SqlClient
Imports System.Configuration

Public Class clsPurchasing
    'Supplier'
    Dim _IBSConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString()
    Dim _Pk As Int64
    Dim _PICBy As Int64
    Dim _Page As String
    Dim _Type As String
    Dim _SearchTerm As String
    Dim _CurrentPage As Integer
    Dim _Result As Integer
    Dim _Result1 As String
    Dim _OrderTerm As String
    Dim _strSearch1 As String
    Dim _strSearch2 As String
    Dim _SupplierName As String
    Dim _PICDate As DateTime
    Dim _SupplierCode As String
    Dim _Description As String
    Dim Pk_MsSupplier As Int64
    Dim _TypeSupplier As String
    Dim _AddressSupplier As String
    Dim _PhoneSupplier As String
    Dim _FaxSupplier As String
    Dim _WebsiteSupplier As String
    Dim _emailSupplier As String
    Dim _NPWPNo As String
    Dim _NPWPName As String
    Dim _NPWPAddress As String
    Dim _SearchTermSupplier As String
    Dim _CurrentPageSupplier As String
    Dim _ResultSupplier As Integer
    Dim _OrderTermSupplier As String
    Dim _strSearch1Supplier As String
    Dim _strSearch2Supplier As String
    Dim _PICSupplier As Int64
    Dim _PICDateSupplier As DateTime
    Dim _isActiveSupplier As Boolean
    Dim _DescriptionSupplier As String
    Dim _PageSupplier As String
    Dim _PICBySupplier As Int64
    Dim _dtDetailSupplier As DataTable
    Dim _dtContact As DataTable
    Dim _dtAccount As DataTable
    Dim _dtDelivery As DataTable
    Dim _FkBank As Int64
    Dim _FkCurrency As Int64
    Dim _Name As String
    Dim _Bank As String
    Dim _PlantName As Int64
    Dim _AddressPlant As String
    Dim _Code As String
    Dim _PhonePlant As String
    Dim _FkPosition As Int64
    Dim _NikSupplier As String
    Dim _PaymentTerm As String
    Dim _Days As Integer
    Dim _RT As String
    Dim _RW As String
    Dim _FkCreatorUserSupplier As Int64
    Dim _FkCOASupplier As Int64
    Dim _COASupplier As String

    Dim _SearchTermContact As String
    Dim _CurrentPageContact As Integer
    Dim _OrderTermContact As String
    Dim _strSearch1Contact As String
    Dim _strSearch2Contact As String

    'Purchase Part'

    Dim _Pk_MsPurchasingPart As Int64
    Dim _PurchasePartCode As String
    Dim _PurchasePartName As String
    Dim _Fk_MsBrand As Int64
    Dim _BrandName As String
    Dim _TypePurchaseParts As String
    Dim _Durability As Integer
    Dim _Fk_UomDurability As Int64
    Dim _UomDurability As String
    Dim _DescriptionPurchasePart As String
    Dim _UomPurchasePart As String
    Dim _Fk_MsUom As Int64
    Dim _Category As String
    Dim _SubCategory As String
    Dim _PICByPurchasePart As Int64
    Dim _PICDatePurchasePart As DateTime
    Dim _PagePurchasePart As String
    Dim _TypePurchasePart As String
    Dim _SearchTermPurchasePart As String
    Dim _CurrentPagePurchasePart As Integer
    Dim _ResultPurchasePart As Integer
    Dim _OrderTermPurchasePart As String
    Dim _strSearch1PurchasePart As String
    Dim _strSearch2PurchasePart As String
    Dim _ResultPurchasePartAuto As String
    Dim _Fk_CreatorUserPurchasePart As Int64


    'Purchase Request'

    Dim _Pk_MsPurchaseRequest As Int64
    Dim _FkPurchasePart As Int64

    Dim _PurchaseRequestCode As String
    Dim _PurchaseRequestDate As DateTime
    Dim _FkEmployee As Int64

    Dim _DescriptionPurchaseRequest As String
    Dim _FkDepartment As Int64
    Dim _dtHeader As DataTable

    Dim _PICByPurchaseRequest As Int64
    Dim _PICDatePurchaseRequest As DateTime
    Dim _PagePurchaseRequest As String
    Dim _TypePurchaseRequest As String
    Dim _SearchTermPurchaseRequest As String
    Dim _CurrentPagePurchaseRequest As Integer
    Dim _ResultPurchaseRequest As Integer
    Dim _OrderTermPurchaseRequest As String

    Dim _strSearch1PurchaseRequest As String
    Dim _strSearch2PurchaseRequest As String
    Dim _strSearch3PurchaseRequest As Int64
    Dim _strSearch4PurchaseRequest As Int64
    Dim _strSearch5PurchaseRequest As String
    Dim _strSearch6PurchaseRequest As String
    Dim _strSearch3PP As String

    Dim _DescriptionPR As String
    Dim _EmployeeName As String
    Dim _DepartmentName As String
    Dim _CreatedByPR As String
    Dim _LastApprovedByPR As String
    Dim _ApprovalRemarksPR As String
    Dim _ApprovalStatusPR As String
    Dim _LastEditorDate As DateTime

    Dim _PICPositionPR As Int64
    Dim _FkPICByEditorPR As Int64
    Dim _EditorPositionPR As Int64


    Dim _ResultPurchaseRequestAuto As String
    Dim _Fk_CreatorUserPurchaseRequest As Int64
    Dim _ClosingReasonPR As String



    'Purchase Order'

    Dim _Pk_MsPurchaseOrder As Int64
    Dim _PurchaseOrderCode As String
    Dim _PurchaseOrderDate As DateTime
    Dim _isAllReceived As Boolean

    Dim _DescriptionPurchaseOrder As String

    Dim _PICByPurchaseOrder As Int64
    Dim _PICDatePurchaseOrder As DateTime
    Dim _PagePurchaseOrder As String
    Dim _TypePurchaseOrder As String
    Dim _SearchTermPurchaseOrder As String
    Dim _CurrentPagePurchaseOrder As Integer
    Dim _ResultPurchaseOrder As Integer
    Dim _OrderTermPurchaseOrder As String
    Dim _isTermin As Boolean

    Dim _strSearch1PurchaseOrder As String
    Dim _strSearch2PurchaseOrder As String
    Dim _strSearch3PurchaseOrder As Int64
    Dim _strSearch4PurchaseOrder As Int64
    Dim _strSearch5PurchaseOrder As String
    Dim _strSearch6PurchaseOrder As Int64
    Dim _strSearch7PurchaseOrder As Decimal
    Dim _strSearch8PurchaseOrder As Decimal

    Dim _DescriptionPO As String
    Dim _CreatedByPO As String
    Dim _LastApprovedByPO As String
    Dim _ApprovalRemarksPO As String
    Dim _ApprovalStatusPO As String
    Dim _LastEditorDatePO As DateTime

    Dim _PICPositionPO As Int64
    Dim _FkPICByEditorPO As Int64
    Dim _EditorPositionPO As Int64


    Dim _ResultPurchaseOrderAuto As String
    Dim _Fk_CreatorUserPurchaseOrder As Int64
    Dim _ClosingReasonPO As String
    Dim _CancelReasonPO As String

    Dim _QuotationPO As String
    Dim _PaymentTermPO As String
    Dim _TermDaysPO As Integer
    Dim _DeliveryDatePO As DateTime
    Dim _FkPlant As Int64
    Dim _DeliveryAddressPO As String
    Dim _FKSupplier As Int64
    Dim _PhonePO As String
    Dim _FaxPO As String
    Dim _EmailPO As String
    Dim _FkAttentionPO As Int64
    Dim _FkCurrencyPO As Int64
    Dim _dtItem As DataTable
    Dim _dtInventoryDocumentDetail As DataTable
    Dim _dtTerm As DataTable
    Dim _dtHeaderPO As DataTable
    Dim _SubtotalPO As Decimal
    Dim _PPNPO As Decimal
    Dim _PPHPO As Decimal
    Dim _GrandTotalPO As Decimal
    Dim _PPNPOValue As Decimal
    Dim _PPHPOValue As Decimal
    Dim _AttentionName As String
    Dim _PlantNamePO As String
    Dim _CurrencyName As String
    Dim _SupplierNamePO As String
    Dim _PlantCodePO As String


    'Goods Receive'

    Dim _Pk_MsGoodsReceive As Int64
    Dim _GoodsReceiveCode As String
    Dim _GoodsReceiveDate As DateTime
    Dim _FkPurchaseOrderGR As Int64

    Dim _DescriptionGoodsReceive As String
    Dim _SenderGR As String
    Dim _PurchaseOrderGR As String
    Dim _SupplierNameGR As String
    Dim _Rack As Int64
    Dim _Rackname As String
    Dim _PICByGoodsReceive As Int64
    Dim _PICDateGoodsReceive As DateTime
    Dim _PageGoodsReceive As String
    Dim _TypeGoodsReceive As String
    Dim _SearchTermGoodsReceive As String
    Dim _CurrentPageGoodsReceive As Integer
    Dim _ResultGoodsReceive As Integer
    Dim _OrderTermGoodsReceive As String

    Dim _strSearch1GoodsReceive As String
    Dim _strSearch2GoodsReceive As String
    Dim _strSearch3GoodsReceive As Int64
    Dim _strSearch4GoodsReceive As Int64
    Public _strSearch5GoodsReceive As String
    Dim _strSearch6GoodsReceive As Int64

    Dim _DescriptionGR As String

    Dim _CreatedByGR As String
    Dim _LastApprovedByGR As String
    Dim _LastEditorDateGR As Date
    Dim _ApprovalRemarksGR As String
    Dim _ApprovalStatusGR As String


    Dim _PICPositionGR As Int64
    Dim _FkPICByEditorGR As Int64
    Dim _EditorPositionGR As Int64


    Dim _ResultGoodsReceiveAuto As String
    Dim _Fk_CreatorUserGoodsReceive As Int64
    Dim _FkSupplierGR As Int64
    Dim _FkWarehouseGR As Int64
    Dim _WarehouseGR As String

    Dim _SJFakturGR As String
    Dim _dtItemGR As DataTable



#Region "Property"

    'Goods Receive' 

    Public Property PurchaseOrderGR() As String
        Get
            PurchaseOrderGR = _PurchaseOrderGR
        End Get
        Set(ByVal value As String)
            _PurchaseOrderGR = value
        End Set
    End Property


    Public Property SupplierNameGR() As String
        Get
            SupplierNameGR = _SupplierNameGR
        End Get
        Set(ByVal value As String)
            _SupplierNameGR = value
        End Set
    End Property

    Public Property SenderGR() As String
        Get
            SenderGR = _SenderGR
        End Get
        Set(ByVal value As String)
            _SenderGR = value
        End Set
    End Property

    Public Property dtItemGR() As DataTable
        Get
            dtItemGR = _dtItemGR
        End Get
        Set(ByVal value As DataTable)
            _dtItemGR = value
        End Set
    End Property
    Public Property SJFakturGR() As String
        Get
            SJFakturGR = _SJFakturGR
        End Get
        Set(ByVal value As String)
            _SJFakturGR = value
        End Set
    End Property

    Public Property FKSupplierGR() As Int64
        Get
            FKSupplierGR = _FkSupplierGR
        End Get
        Set(ByVal value As Int64)
            _FkSupplierGR = value
        End Set
    End Property


    Public Property Rack() As Int64
        Get
            Rack = _Rack
        End Get
        Set(ByVal value As Int64)
            _Rack = value
        End Set
    End Property
    Public Property FKWarehouseGR() As Int64
        Get
            FKWarehouseGR = _FkWarehouseGR
        End Get
        Set(ByVal value As Int64)
            _FkWarehouseGR = value
        End Set
    End Property

    Public Property WarehouseGR() As String
        Get
            WarehouseGR = _WarehouseGR
        End Get
        Set(ByVal value As String)
            _WarehouseGR = value
        End Set
    End Property

    Public Property Rackname() As String
        Get
            Rackname = _Rackname
        End Get
        Set(ByVal value As String)
            _Rackname = value
        End Set
    End Property

    Public Property FkPurchaseOrderGR() As Int64
        Get
            FkPurchaseOrderGR = _FkPurchaseOrderGR
        End Get
        Set(ByVal value As Int64)
            _FkPurchaseOrderGR = value
        End Set
    End Property

    Public Property FkPICByEditorGR() As Int64
        Get
            FkPICByEditorGR = _FkPICByEditorGR
        End Get
        Set(ByVal value As Int64)
            _FkPICByEditorGR = value
        End Set
    End Property

    Public Property EditorPositionGR() As Int64
        Get
            EditorPositionGR = _EditorPositionGR
        End Get
        Set(ByVal value As Int64)
            _EditorPositionGR = value
        End Set
    End Property


    Public Property Pk_MsGoodsReceive() As Int64
        Get
            Pk_MsGoodsReceive = _Pk_MsGoodsReceive
        End Get
        Set(ByVal value As Int64)
            _Pk_MsGoodsReceive = value
        End Set
    End Property
    Public Property GoodsReceiveCode() As String
        Get
            GoodsReceiveCode = _GoodsReceiveCode
        End Get
        Set(ByVal value As String)
            _GoodsReceiveCode = value
        End Set
    End Property

    Public Property CreatedByGR() As String
        Get
            CreatedByGR = _CreatedByGR
        End Get
        Set(ByVal value As String)
            _CreatedByGR = value
        End Set
    End Property
    Public Property LastApprovedByGR() As String
        Get
            LastApprovedByGR = _LastApprovedByGR
        End Get
        Set(ByVal value As String)
            _LastApprovedByGR = value
        End Set
    End Property
    Public Property LastEditorDateGR() As Date
        Get
            LastEditorDateGR = _LastEditorDateGR
        End Get
        Set(ByVal value As Date)
            _LastEditorDateGR = value
        End Set
    End Property
    Public Property ApprovalRemarksGR() As String
        Get
            ApprovalRemarksGR = _ApprovalRemarksGR
        End Get
        Set(ByVal value As String)
            _ApprovalRemarksGR = value
        End Set
    End Property
    Public Property ApprovalStatusGR() As String
        Get
            ApprovalStatusGR = _ApprovalStatusGR
        End Get
        Set(ByVal value As String)
            _ApprovalStatusGR = value
        End Set
    End Property


    Public Property GoodsReceiveDate() As DateTime
        Get
            GoodsReceiveDate = _GoodsReceiveDate
        End Get
        Set(ByVal value As DateTime)
            _GoodsReceiveDate = value
        End Set
    End Property


    Public Property DescriptionGoodsReceive() As String
        Get
            DescriptionGoodsReceive = _DescriptionGoodsReceive
        End Get
        Set(ByVal value As String)
            _DescriptionGoodsReceive = value
        End Set
    End Property

    Public Property PICByGoodsReceive() As Int64
        Get
            PICByGoodsReceive = _PICByGoodsReceive
        End Get
        Set(ByVal value As Int64)
            _PICByGoodsReceive = value
        End Set
    End Property

    Public Property PICDateGoodsReceive() As DateTime
        Get
            PICDateGoodsReceive = _PICDateGoodsReceive
        End Get
        Set(ByVal value As DateTime)
            _PICDateGoodsReceive = value
        End Set
    End Property

    Public Property strSearch1GoodsReceive() As String
        Get
            strSearch1GoodsReceive = _strSearch1GoodsReceive
        End Get
        Set(ByVal value As String)
            _strSearch1GoodsReceive = value
        End Set
    End Property
    Public Property strSearch3GoodsReceive() As Int64
        Get
            strSearch3GoodsReceive = _strSearch3GoodsReceive
        End Get
        Set(ByVal value As Int64)
            _strSearch3GoodsReceive = value
        End Set
    End Property

    Public Property strSearch4GoodsReceive() As Int64
        Get
            strSearch4GoodsReceive = _strSearch4GoodsReceive
        End Get
        Set(ByVal value As Int64)
            _strSearch4GoodsReceive = value
        End Set
    End Property
    Public Property strSearch5GoodsReceive() As String
        Get
            strSearch5GoodsReceive = _strSearch5GoodsReceive
        End Get
        Set(ByVal value As String)
            _strSearch5GoodsReceive = value
        End Set
    End Property
    Public Property strSearch6GoodsReceive() As Int64
        Get
            strSearch6GoodsReceive = _strSearch6GoodsReceive
        End Get
        Set(ByVal value As Int64)
            _strSearch6GoodsReceive = value
        End Set
    End Property
    Public Property DescriptionGR() As String
        Get
            DescriptionGR = _DescriptionGR
        End Get
        Set(ByVal value As String)
            _DescriptionGR = value
        End Set
    End Property

    Public Property PICPositionGR() As String
        Get
            PICPositionGR = _PICPositionGR
        End Get
        Set(ByVal value As String)
            _PICPositionGR = value
        End Set
    End Property
    Public Property isAllReceived() As Boolean
        Get
            isAllReceived = _isAllReceived
        End Get
        Set(ByVal value As Boolean)
            _isAllReceived = value
        End Set
    End Property
    Public Property TypeGoodsReceive As String
        Get
            TypeGoodsReceive = _TypeGoodsReceive
        End Get
        Set(ByVal value As String)
            _TypeGoodsReceive = value
        End Set
    End Property

    Public Property strSearch2GoodsReceive() As String
        Get
            strSearch2GoodsReceive = _strSearch2GoodsReceive
        End Get
        Set(ByVal value As String)
            _strSearch2GoodsReceive = value
        End Set
    End Property

    Public Property SearchTermGoodsReceive() As String
        Get
            SearchTermGoodsReceive = _SearchTermGoodsReceive
        End Get
        Set(ByVal value As String)
            _SearchTermGoodsReceive = value
        End Set
    End Property

    Public Property CurrentPageGoodsReceive() As Integer
        Get
            CurrentPageGoodsReceive = _CurrentPageGoodsReceive
        End Get
        Set(ByVal value As Integer)
            _CurrentPageGoodsReceive = value
        End Set
    End Property

    Public ReadOnly Property ResultGoodsReceive() As Integer
        Get
            ResultGoodsReceive = _ResultGoodsReceive
        End Get
    End Property

    Public Property OrderTermGoodsReceive() As String
        Get
            OrderTermGoodsReceive = _OrderTermGoodsReceive
        End Get
        Set(ByVal value As String)
            _OrderTermGoodsReceive = value
        End Set
    End Property
    Public Property PageGoodsReceive() As String
        Get
            PageGoodsReceive = _PageGoodsReceive
        End Get
        Set(ByVal value As String)
            _PageGoodsReceive = value
        End Set
    End Property
    Public Property Fk_CreatorUserGoodsReceive() As Int64
        Get
            Fk_CreatorUserGoodsReceive = _Fk_CreatorUserGoodsReceive
        End Get
        Set(ByVal value As Int64)
            _Fk_CreatorUserGoodsReceive = value
        End Set
    End Property
    Public ReadOnly Property ResultGoodsReceiveAuto() As String
        Get
            ResultGoodsReceiveAuto = _ResultGoodsReceiveAuto
        End Get
    End Property



    'Supplier'
    Public Property Page As String
        Get
            Page = _Page
        End Get
        Set(ByVal value As String)
            _Page = value
        End Set
    End Property
    Public Property PhonePlant As String
        Get
            PhonePlant = _PhonePlant
        End Get
        Set(ByVal value As String)
            _PhonePlant = value
        End Set
    End Property
    Public Property SupplierAddress() As String
        Get
            SupplierAddress = _AddressSupplier
        End Get
        Set(ByVal value As String)
            _AddressSupplier = value
        End Set
    End Property
    Public Property RT() As String
        Get
            RT = _RT
        End Get
        Set(ByVal value As String)
            _RT = value
        End Set
    End Property
    Public Property FkCreatorUserSupplier() As Int64
        Get
            FkCreatorUserSupplier = _FkCreatorUserSupplier
        End Get
        Set(ByVal value As Int64)
            _FkCreatorUserSupplier = value
        End Set
    End Property
    Public Property RW() As String
        Get
            RW = _RW
        End Get
        Set(ByVal value As String)
            _RW = value
        End Set
    End Property
    Public Property PlantName() As Int64
        Get
            PlantName = _PlantName
        End Get
        Set(ByVal value As Int64)
            _PlantName = value
        End Set
    End Property
    Public Property Code() As String
        Get
            Code = _Code
        End Get
        Set(ByVal value As String)
            _Code = value
        End Set
    End Property
    Public Property PlantAddress() As String
        Get
            PlantAddress = _AddressPlant
        End Get
        Set(ByVal value As String)
            _AddressPlant = value
        End Set
    End Property
    Public Property SupplierPhone() As String
        Get
            SupplierPhone = _PhoneSupplier
        End Get
        Set(ByVal value As String)
            _PhoneSupplier = value
        End Set
    End Property
    Public Property SupplierFax() As String
        Get
            SupplierFax = _FaxSupplier
        End Get
        Set(ByVal value As String)
            _FaxSupplier = value
        End Set
    End Property
    Public Property SupplierWebsite() As String
        Get
            SupplierWebsite = _WebsiteSupplier
        End Get
        Set(ByVal value As String)
            _WebsiteSupplier = value
        End Set
    End Property
    Public Property Email() As String
        Get
            Email = _emailSupplier
        End Get
        Set(ByVal value As String)
            _emailSupplier = value
        End Set
    End Property
    Public Property NIK() As String
        Get
            NIK = _NikSupplier
        End Get
        Set(ByVal value As String)
            _NikSupplier = value
        End Set
    End Property
    Public Property Days() As Integer
        Get
            Days = _Days
        End Get
        Set(ByVal value As Integer)
            _Days = value
        End Set
    End Property
    Public Property PaymentTerm() As String
        Get
            PaymentTerm = _PaymentTerm
        End Get
        Set(ByVal value As String)
            _PaymentTerm = value
        End Set
    End Property
    Public Property NPWPNo() As String
        Get
            NPWPNo = _NPWPNo
        End Get
        Set(ByVal value As String)
            _NPWPNo = value
        End Set
    End Property
    Public Property NPWPName() As String
        Get
            NPWPName = _NPWPName
        End Get
        Set(ByVal value As String)
            _NPWPName = value
        End Set
    End Property
    Public Property NPWPAddress() As String
        Get
            NPWPAddress = _NPWPAddress
        End Get
        Set(ByVal value As String)
            _NPWPAddress = value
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

    Public Property Description() As String
        Get
            Description = _Description
        End Get
        Set(ByVal value As String)
            _Description = value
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

    Public Property strSearch1() As String
        Get
            strSearch1 = _strSearch1
        End Get
        Set(ByVal value As String)
            _strSearch1 = value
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

    Public Property strSearch2() As String
        Get
            strSearch2 = _strSearch2
        End Get
        Set(ByVal value As String)
            _strSearch2 = value
        End Set
    End Property

    Public Property SearchTerm() As String
        Get
            SearchTerm = _SearchTerm
        End Get
        Set(ByVal value As String)
            _SearchTerm = value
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

    Public ReadOnly Property Result() As Integer
        Get
            Result = _Result
        End Get
    End Property
    Public ReadOnly Property Result1() As String
        Get
            Result1 = _Result1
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
    Public Property PkMsSupplier() As Int64
        Get
            PkMsSupplier = _Pk
        End Get
        Set(ByVal value As Int64)
            _Pk = value
        End Set
    End Property
    Public Property FkBank() As Int64
        Get
            FkBank = _FkBank
        End Get
        Set(ByVal value As Int64)
            _FkBank = value
        End Set
    End Property
    Public Property FkPosition() As Int64
        Get
            FkPosition = _FkPosition
        End Get
        Set(ByVal value As Int64)
            _FkPosition = value
        End Set
    End Property
    Public Property FkCurrency() As Int64
        Get
            FkCurrency = _FkCurrency
        End Get
        Set(ByVal value As Int64)
            _FkCurrency = value
        End Set
    End Property
    Public Property FkCOASupplier() As Int64
        Get
            FkCOASupplier = _FkCOASupplier
        End Get
        Set(ByVal value As Int64)
            _FkCOASupplier = value
        End Set
    End Property
    Public Property COASupplier() As String
        Get
            COASupplier = _COASupplier
        End Get
        Set(ByVal value As String)
            _COASupplier = value
        End Set
    End Property

    Public Property SearchTermSupplier() As String
        Get
            SearchTermSupplier = _SearchTermSupplier
        End Get
        Set(ByVal value As String)
            _SearchTermSupplier = value
        End Set
    End Property

    Public Property SearchTermContact() As String
        Get
            SearchTermContact = _SearchTermContact
        End Get
        Set(ByVal value As String)
            _SearchTermContact = value
        End Set
    End Property

    Public Property CurrentPageSupplier() As Integer
        Get
            CurrentPageSupplier = _CurrentPageSupplier
        End Get
        Set(ByVal value As Integer)
            _CurrentPageSupplier = value
        End Set
    End Property

    Public Property CurrentPageContact() As Integer
        Get
            CurrentPageContact = _CurrentPageContact
        End Get
        Set(ByVal value As Integer)
            _CurrentPageContact = value
        End Set
    End Property

    Public ReadOnly Property ResultSupplier() As Integer
        Get
            ResultSupplier = _ResultSupplier
        End Get
    End Property

    Public Property OrderTermSupplier() As String
        Get
            OrderTermSupplier = _OrderTermSupplier
        End Get
        Set(ByVal value As String)
            _OrderTermSupplier = value
        End Set
    End Property

    Public Property OrderTermContact() As String
        Get
            OrderTermContact = _OrderTermContact
        End Get
        Set(ByVal value As String)
            _OrderTermContact = value
        End Set
    End Property
    Public Property strSearch1Supplier() As String
        Get
            strSearch1Supplier = _strSearch1Supplier
        End Get
        Set(ByVal value As String)
            _strSearch1Supplier = value
        End Set
    End Property
    Public Property strSearch1Contact() As String
        Get
            strSearch1Contact = _strSearch1Contact
        End Get
        Set(ByVal value As String)
            _strSearch1Contact = value
        End Set
    End Property

    Public Property strSearch2Supplier() As String
        Get
            strSearch2Supplier = _strSearch2Supplier
        End Get
        Set(ByVal value As String)
            _strSearch2Supplier = value
        End Set
    End Property
    Public Property strSearch2Contact() As String
        Get
            strSearch2Contact = _strSearch2Contact
        End Get
        Set(ByVal value As String)
            _strSearch2Contact = value
        End Set
    End Property

    Public Property PICBySupplier() As Int64
        Get
            PICBySupplier = _PICBySupplier
        End Get
        Set(ByVal value As Int64)
            _PICBySupplier = value
        End Set
    End Property

    Public Property PICDateSupplier() As DateTime
        Get
            PICDateSupplier = _PICDateSupplier
        End Get
        Set(ByVal value As DateTime)
            _PICDateSupplier = value
        End Set
    End Property

    Public Property DescriptionSupplier() As String
        Get
            DescriptionSupplier = _DescriptionSupplier
        End Get
        Set(ByVal value As String)
            _DescriptionSupplier = value
        End Set
    End Property

    Public Property PageSupplier() As String
        Get
            PageSupplier = _PageSupplier
        End Get
        Set(ByVal value As String)
            _PageSupplier = value
        End Set
    End Property

    Public Property SupplierCode() As String
        Get
            SupplierCode = _SupplierCode
        End Get
        Set(ByVal value As String)
            _SupplierCode = value
        End Set
    End Property

    Public Property SupplierName() As String
        Get
            SupplierName = _SupplierName
        End Get
        Set(ByVal value As String)
            _SupplierName = value
        End Set
    End Property

    Public Property TypeSupplier() As String
        Get
            TypeSupplier = _TypeSupplier
        End Get
        Set(ByVal value As String)
            _TypeSupplier = value
        End Set
    End Property
    Public Property dtDetailsupplier() As DataTable
        Get
            dtDetailsupplier = _dtDetailSupplier
        End Get
        Set(ByVal value As DataTable)
            _dtDetailSupplier = value
        End Set
    End Property

    Public Property dtContact() As DataTable
        Get
            dtContact = _dtContact
        End Get
        Set(ByVal value As DataTable)
            _dtContact = value
        End Set
    End Property
    Public Property dtDelivery() As DataTable
        Get
            dtDelivery = _dtDelivery
        End Get
        Set(ByVal value As DataTable)
            _dtDelivery = value
        End Set
    End Property
    Public Property dtAccount() As DataTable
        Get
            dtAccount = _dtAccount
        End Get
        Set(ByVal value As DataTable)
            _dtAccount = value
        End Set
    End Property
    Public Property Name() As String
        Get
            Name = _Name
        End Get
        Set(ByVal value As String)
            _Name = value
        End Set
    End Property

    Public Property Bank() As String
        Get
            Bank = _Bank
        End Get
        Set(ByVal value As String)
            _Bank = value
        End Set
    End Property

    'Purchase Part' 

    Public Property Pk_MsPurchasingPart() As Int64
        Get
            Pk_MsPurchasingPart = _Pk_MsPurchasingPart
        End Get
        Set(ByVal value As Int64)
            _Pk_MsPurchasingPart = value
        End Set
    End Property
    Public Property PurchasePartCode() As String
        Get
            PurchasePartCode = _PurchasePartCode
        End Get
        Set(ByVal value As String)
            _PurchasePartCode = value
        End Set
    End Property
    Public Property PurchasePartName() As String
        Get
            PurchasePartName = _PurchasePartName
        End Get
        Set(ByVal value As String)
            _PurchasePartName = value
        End Set
    End Property
    Public Property Fk_MsBrand() As Int64
        Get
            Fk_MsBrand = _Fk_MsBrand
        End Get
        Set(ByVal value As Int64)
            _Fk_MsBrand = value
        End Set
    End Property
    Public Property BrandName() As String
        Get
            BrandName = _BrandName
        End Get
        Set(ByVal value As String)
            _BrandName = value
        End Set
    End Property

    Public Property Durability() As Integer
        Get
            Durability = _Durability
        End Get
        Set(ByVal value As Integer)
            _Durability = value
        End Set
    End Property
    Public Property Fk_UOMDurability() As Int64
        Get
            Fk_UOMDurability = _Fk_UomDurability
        End Get
        Set(ByVal value As Int64)
            _Fk_UomDurability = value
        End Set
    End Property
    Public Property UomDurability() As String
        Get
            UomDurability = _UomDurability
        End Get
        Set(ByVal value As String)
            _UomDurability = value
        End Set
    End Property
    Public Property TypePurchaseParts() As String
        Get
            TypePurchaseParts = _TypePurchaseParts
        End Get
        Set(ByVal value As String)
            _TypePurchaseParts = value
        End Set
    End Property
    Public Property DescriptionPurchasePart() As String
        Get
            DescriptionPurchasePart = _DescriptionPurchasePart
        End Get
        Set(ByVal value As String)
            _DescriptionPurchasePart = value
        End Set
    End Property
    Public Property UomPurchasePart() As String
        Get
            UomPurchasePart = _UomPurchasePart
        End Get
        Set(ByVal value As String)
            _UomPurchasePart = value
        End Set
    End Property
    Public Property Fk_MsUom() As Int64
        Get
            Fk_MsUom = _Fk_MsUom
        End Get
        Set(ByVal value As Int64)
            _Fk_MsUom = value
        End Set
    End Property
    Public Property Category() As String
        Get
            Category = _Category
        End Get
        Set(ByVal value As String)
            _Category = value
        End Set
    End Property
    Public Property SubCategory() As String
        Get
            SubCategory = _SubCategory
        End Get
        Set(ByVal value As String)
            _SubCategory = value
        End Set
    End Property
    Public Property PICByPurchasePart() As Int64
        Get
            PICByPurchasePart = _PICByPurchasePart
        End Get
        Set(ByVal value As Int64)
            _PICByPurchasePart = value
        End Set
    End Property

    Public Property PICDatePurchasePart() As DateTime
        Get
            PICDatePurchasePart = _PICDatePurchasePart
        End Get
        Set(ByVal value As DateTime)
            _PICDatePurchasePart = value
        End Set
    End Property

    Public Property strSearch1PurchasePart() As String
        Get
            strSearch1PurchasePart = _strSearch1PurchasePart
        End Get
        Set(ByVal value As String)
            _strSearch1PurchasePart = value
        End Set
    End Property

    Public Property TypePurchasePart As String
        Get
            TypePurchasePart = _TypePurchasePart
        End Get
        Set(ByVal value As String)
            _TypePurchasePart = value
        End Set
    End Property

    Public Property strSearch2PurchasePart() As String
        Get
            strSearch2PurchasePart = _strSearch2PurchasePart
        End Get
        Set(ByVal value As String)
            _strSearch2PurchasePart = value
        End Set
    End Property

    Public Property SearchTermPurchasePart() As String
        Get
            SearchTermPurchasePart = _SearchTermPurchasePart
        End Get
        Set(ByVal value As String)
            _SearchTermPurchasePart = value
        End Set
    End Property

    Public Property CurrentPagePurchasePart() As Integer
        Get
            CurrentPagePurchasePart = _CurrentPagePurchasePart
        End Get
        Set(ByVal value As Integer)
            _CurrentPagePurchasePart = value
        End Set
    End Property

    Public ReadOnly Property ResultPurchasePart() As Integer
        Get
            ResultPurchasePart = _ResultPurchasePart
        End Get
    End Property

    Public Property OrderTermPurchasePart() As String
        Get
            OrderTermPurchasePart = _OrderTermPurchasePart
        End Get
        Set(ByVal value As String)
            _OrderTermPurchasePart = value
        End Set
    End Property
    Public Property PagePurchasePart() As String
        Get
            PagePurchasePart = _PagePurchasePart
        End Get
        Set(ByVal value As String)
            _PagePurchasePart = value
        End Set
    End Property
    Public Property Fk_CreatorUserPurchasePart() As Int64
        Get
            Fk_CreatorUserPurchasePart = _Fk_CreatorUserPurchasePart
        End Get
        Set(ByVal value As Int64)
            _Fk_CreatorUserPurchasePart = value
        End Set
    End Property
    Public ReadOnly Property ResultPurchasePartAuto() As String
        Get
            ResultPurchasePartAuto = _ResultPurchasePartAuto
        End Get
    End Property


    'Purchase Request' 

    Public Property FkPICByEditorPR() As Int64
        Get
            FkPICByEditorPR = _FkPICByEditorPR
        End Get
        Set(ByVal value As Int64)
            _FkPICByEditorPR = value
        End Set
    End Property

    Public Property EditorPositionPR() As Int64
        Get
            EditorPositionPR = _EditorPositionPR
        End Get
        Set(ByVal value As Int64)
            _EditorPositionPR = value
        End Set
    End Property


    Public Property Pk_MsPurchaseRequest() As Int64
        Get
            Pk_MsPurchaseRequest = _Pk_MsPurchaseRequest
        End Get
        Set(ByVal value As Int64)
            _Pk_MsPurchaseRequest = value
        End Set
    End Property
    Public Property FkPurchasePart() As Int64
        Get
            FkPurchasePart = _FkPurchasePart
        End Get
        Set(ByVal value As Int64)
            _FkPurchasePart = value
        End Set
    End Property
    Public Property PurchaseRequestCode() As String
        Get
            PurchaseRequestCode = _PurchaseRequestCode
        End Get
        Set(ByVal value As String)
            _PurchaseRequestCode = value
        End Set
    End Property
    Public Property ClosingReasonPR() As String
        Get
            ClosingReasonPR = _ClosingReasonPR
        End Get
        Set(ByVal value As String)
            _ClosingReasonPR = value
        End Set
    End Property
    Public Property CreatedByPR() As String
        Get
            CreatedByPR = _CreatedByPR
        End Get
        Set(ByVal value As String)
            _CreatedByPR = value
        End Set
    End Property
    Public Property LastApprovedByPR() As String
        Get
            LastApprovedByPR = _LastApprovedByPR
        End Get
        Set(ByVal value As String)
            _LastApprovedByPR = value
        End Set
    End Property
    Public Property ApprovalRemarksPR() As String
        Get
            ApprovalRemarksPR = _ApprovalRemarksPR
        End Get
        Set(ByVal value As String)
            _ApprovalRemarksPR = value
        End Set
    End Property
    Public Property ApprovalStatusPR() As String
        Get
            ApprovalStatusPR = _ApprovalStatusPR
        End Get
        Set(ByVal value As String)
            _ApprovalStatusPR = value
        End Set
    End Property
    Public Property LastEditorDate() As DateTime
        Get
            LastEditorDate = _LastEditorDate
        End Get
        Set(ByVal value As DateTime)
            _LastEditorDate = value
        End Set
    End Property
    Public Property EmployeeName() As String
        Get
            EmployeeName = _EmployeeName
        End Get
        Set(ByVal value As String)
            _EmployeeName = value
        End Set
    End Property
    Public Property DepartmentName() As String
        Get
            DepartmentName = _DepartmentName
        End Get
        Set(ByVal value As String)
            _DepartmentName = value
        End Set
    End Property
    Public Property PurchaseRequestDate() As DateTime
        Get
            PurchaseRequestDate = _PurchaseRequestDate
        End Get
        Set(ByVal value As DateTime)
            _PurchaseRequestDate = value
        End Set
    End Property

    Public Property FkEmployee() As Int64
        Get
            FkEmployee = _FkEmployee
        End Get
        Set(ByVal value As Int64)
            _FkEmployee = value
        End Set
    End Property
    Public Property DescriptionPurchaseRequest() As String
        Get
            DescriptionPurchaseRequest = _DescriptionPurchaseRequest
        End Get
        Set(ByVal value As String)
            _DescriptionPurchaseRequest = value
        End Set
    End Property
    Public Property FkDepartment() As Int64
        Get
            FkDepartment = _FkDepartment
        End Get
        Set(ByVal value As Int64)
            _FkDepartment = value
        End Set
    End Property
    Public Property dtHeader() As DataTable
        Get
            dtHeader = _dtHeader
        End Get
        Set(ByVal value As DataTable)
            _dtHeader = value
        End Set
    End Property
    Public Property PICByPurchaseRequest() As Int64
        Get
            PICByPurchaseRequest = _PICByPurchaseRequest
        End Get
        Set(ByVal value As Int64)
            _PICByPurchaseRequest = value
        End Set
    End Property

    Public Property PICDatePurchaseRequest() As DateTime
        Get
            PICDatePurchaseRequest = _PICDatePurchaseRequest
        End Get
        Set(ByVal value As DateTime)
            _PICDatePurchaseRequest = value
        End Set
    End Property

    Public Property strSearch1PurchaseRequest() As String
        Get
            strSearch1PurchaseRequest = _strSearch1PurchaseRequest
        End Get
        Set(ByVal value As String)
            _strSearch1PurchaseRequest = value
        End Set
    End Property
    Public Property strSearch3PurchaseRequest() As Int64
        Get
            strSearch3PurchaseRequest = _strSearch3PurchaseRequest
        End Get
        Set(ByVal value As Int64)
            _strSearch3PurchaseRequest = value
        End Set
    End Property

    Public Property strSearch4PurchaseRequest() As Int64
        Get
            strSearch4PurchaseRequest = _strSearch4PurchaseRequest
        End Get
        Set(ByVal value As Int64)
            _strSearch4PurchaseRequest = value
        End Set
    End Property
    Public Property strSearch5PurchaseRequest() As String
        Get
            strSearch5PurchaseRequest = _strSearch5PurchaseRequest
        End Get
        Set(ByVal value As String)
            _strSearch5PurchaseRequest = value
        End Set
    End Property
    Public Property strSearch3PP() As String
        Get
            strSearch3PP = _strSearch3PP
        End Get
        Set(ByVal value As String)
            _strSearch3PP = value
        End Set
    End Property
    Public Property strSearch6PurchaseRequest() As String
        Get
            strSearch6PurchaseRequest = _strSearch6PurchaseRequest
        End Get
        Set(ByVal value As String)
            _strSearch6PurchaseRequest = value
        End Set
    End Property
    Public Property DescriptionPR() As String
        Get
            DescriptionPR = _DescriptionPR
        End Get
        Set(ByVal value As String)
            _DescriptionPR = value
        End Set
    End Property

    Public Property PICPositionPR() As String
        Get
            PICPositionPR = _PICPositionPR
        End Get
        Set(ByVal value As String)
            _PICPositionPR = value
        End Set
    End Property

    Public Property TypePurchaseRequest As String
        Get
            TypePurchaseRequest = _TypePurchaseRequest
        End Get
        Set(ByVal value As String)
            _TypePurchaseRequest = value
        End Set
    End Property

    Public Property strSearch2PurchaseRequest() As String
        Get
            strSearch2PurchaseRequest = _strSearch2PurchaseRequest
        End Get
        Set(ByVal value As String)
            _strSearch2PurchaseRequest = value
        End Set
    End Property

    Public Property SearchTermPurchaseRequest() As String
        Get
            SearchTermPurchaseRequest = _SearchTermPurchaseRequest
        End Get
        Set(ByVal value As String)
            _SearchTermPurchaseRequest = value
        End Set
    End Property

    Public Property CurrentPagePurchaseRequest() As Integer
        Get
            CurrentPagePurchaseRequest = _CurrentPagePurchaseRequest
        End Get
        Set(ByVal value As Integer)
            _CurrentPagePurchaseRequest = value
        End Set
    End Property

    Public ReadOnly Property ResultPurchaseRequest() As Integer
        Get
            ResultPurchaseRequest = _ResultPurchaseRequest
        End Get
    End Property

    Public Property OrderTermPurchaseRequest() As String
        Get
            OrderTermPurchaseRequest = _OrderTermPurchaseRequest
        End Get
        Set(ByVal value As String)
            _OrderTermPurchaseRequest = value
        End Set
    End Property
    Public Property PagePurchaseRequest() As String
        Get
            PagePurchaseRequest = _PagePurchaseRequest
        End Get
        Set(ByVal value As String)
            _PagePurchaseRequest = value
        End Set
    End Property
    Public Property Fk_CreatorUserPurchaseRequest() As Int64
        Get
            Fk_CreatorUserPurchaseRequest = _Fk_CreatorUserPurchaseRequest
        End Get
        Set(ByVal value As Int64)
            _Fk_CreatorUserPurchaseRequest = value
        End Set
    End Property
    Public ReadOnly Property ResultPurchaseRequestAuto() As String
        Get
            ResultPurchaseRequestAuto = _ResultPurchaseRequestAuto
        End Get
    End Property



    'Purchase Order' 


    Public Property PlantCodePO() As String
        Get
            PlantCodePO = _PlantCodePO
        End Get
        Set(ByVal value As String)
            _PlantCodePO = value
        End Set
    End Property

    Public Property AttentionName() As String
        Get
            AttentionName = _AttentionName
        End Get
        Set(ByVal value As String)
            _AttentionName = value
        End Set
    End Property


    Public Property CurrencyName() As String
        Get
            CurrencyName = _CurrencyName
        End Get
        Set(ByVal value As String)
            _CurrencyName = value
        End Set
    End Property


    Public Property PlantNamePO() As String
        Get
            PlantNamePO = _PlantNamePO
        End Get
        Set(ByVal value As String)
            _PlantNamePO = value
        End Set
    End Property

    Public Property SupplierNamePO() As String
        Get
            SupplierNamePO = _SupplierNamePO
        End Get
        Set(ByVal value As String)
            _SupplierNamePO = value
        End Set
    End Property



    Public Property PPHPOValue() As Decimal
        Get
            PPHPOValue = _PPHPOValue
        End Get
        Set(ByVal value As Decimal)
            _PPHPOValue = value
        End Set
    End Property
    Public Property PPNPOValue() As Decimal
        Get
            PPNPOValue = _PPNPOValue
        End Get
        Set(ByVal value As Decimal)
            _PPNPOValue = value
        End Set
    End Property

    Public Property GrandTotalPO() As Decimal
        Get
            GrandTotalPO = _GrandTotalPO
        End Get
        Set(ByVal value As Decimal)
            _GrandTotalPO = value
        End Set
    End Property


    Public Property PPHPO() As Decimal
        Get
            PPHPO = _PPHPO
        End Get
        Set(ByVal value As Decimal)
            _PPHPO = value
        End Set
    End Property
    Public Property PPNPO() As Decimal
        Get
            PPNPO = _PPNPO
        End Get
        Set(ByVal value As Decimal)
            _PPNPO = value
        End Set
    End Property

    Public Property SubtotalPO() As Decimal
        Get
            SubtotalPO = _SubtotalPO
        End Get
        Set(ByVal value As Decimal)
            _SubtotalPO = value
        End Set
    End Property

    Public Property DeliveryDatePO() As DateTime
        Get
            DeliveryDatePO = _DeliveryDatePO
        End Get
        Set(ByVal value As DateTime)
            _DeliveryDatePO = value
        End Set
    End Property

    Public Property dtHeaderPO() As DataTable
        Get
            dtHeaderPO = _dtHeaderPO
        End Get
        Set(ByVal value As DataTable)
            _dtHeaderPO = value
        End Set
    End Property

    Public Property dtTerm() As DataTable
        Get
            dtTerm = _dtTerm
        End Get
        Set(ByVal value As DataTable)
            _dtTerm = value
        End Set
    End Property
    Public Property dtInventoryDocumentDetail() As DataTable
        Get
            dtInventoryDocumentDetail = _dtInventoryDocumentDetail
        End Get
        Set(ByVal value As DataTable)
            _dtInventoryDocumentDetail = value
        End Set
    End Property

    Public Property dtItem() As DataTable
        Get
            dtItem = _dtItem
        End Get
        Set(ByVal value As DataTable)
            _dtItem = value
        End Set
    End Property



    Public Property FKCurrencyPO() As Int64
        Get
            FKCurrencyPO = _FkCurrencyPO
        End Get
        Set(ByVal value As Int64)
            _FkCurrencyPO = value
        End Set
    End Property

    Public Property FKAttentionPO() As Int64
        Get
            FKAttentionPO = _FkAttentionPO
        End Get
        Set(ByVal value As Int64)
            _FkAttentionPO = value
        End Set
    End Property


    Public Property EmailPO() As String
        Get
            EmailPO = _EmailPO
        End Get
        Set(ByVal value As String)
            _EmailPO = value
        End Set
    End Property


    Public Property FaxPO() As String
        Get
            FaxPO = _FaxPO
        End Get
        Set(ByVal value As String)
            _FaxPO = value
        End Set
    End Property


    Public Property PhonePO() As String
        Get
            PhonePO = _PhonePO
        End Get
        Set(ByVal value As String)
            _PhonePO = value
        End Set
    End Property


    Public Property FKSupplier() As Int64
        Get
            FKSupplier = _FKSupplier
        End Get
        Set(ByVal value As Int64)
            _FKSupplier = value
        End Set
    End Property

    Public Property DeliveryAddressPO() As String
        Get
            DeliveryAddressPO = _DeliveryAddressPO
        End Get
        Set(ByVal value As String)
            _DeliveryAddressPO = value
        End Set
    End Property

    Public Property FkPlant() As Int64
        Get
            FkPlant = _FkPlant
        End Get
        Set(ByVal value As Int64)
            _FkPlant = value
        End Set
    End Property

    Public Property TermDaysPO() As Integer
        Get
            TermDaysPO = _TermDaysPO
        End Get
        Set(ByVal value As Integer)
            _TermDaysPO = value
        End Set
    End Property

    Public Property QuotationPO() As String
        Get
            QuotationPO = _QuotationPO
        End Get
        Set(ByVal value As String)
            _QuotationPO = value
        End Set
    End Property

    Public Property PaymentTermPO() As String
        Get
            PaymentTermPO = _PaymentTermPO
        End Get
        Set(ByVal value As String)
            _PaymentTermPO = value
        End Set
    End Property

    Public Property FkPICByEditorPO() As Int64
        Get
            FkPICByEditorPO = _FkPICByEditorPO
        End Get
        Set(ByVal value As Int64)
            _FkPICByEditorPO = value
        End Set
    End Property

    Public Property EditorPositionPO() As Int64
        Get
            EditorPositionPO = _EditorPositionPO
        End Get
        Set(ByVal value As Int64)
            _EditorPositionPO = value
        End Set
    End Property


    Public Property Pk_MsPurchaseOrder() As Int64
        Get
            Pk_MsPurchaseOrder = _Pk_MsPurchaseOrder
        End Get
        Set(ByVal value As Int64)
            _Pk_MsPurchaseOrder = value
        End Set
    End Property
    Public Property PurchaseOrderCode() As String
        Get
            PurchaseOrderCode = _PurchaseOrderCode
        End Get
        Set(ByVal value As String)
            _PurchaseOrderCode = value
        End Set
    End Property
    Public Property ClosingReasonPO() As String
        Get
            ClosingReasonPO = _ClosingReasonPO
        End Get
        Set(ByVal value As String)
            _ClosingReasonPO = value
        End Set
    End Property
    Public Property CancelReasonPO() As String
        Get
            CancelReasonPO = _CancelReasonPO
        End Get
        Set(ByVal value As String)
            _CancelReasonPO = value
        End Set
    End Property
    Public Property CreatedByPO() As String
        Get
            CreatedByPO = _CreatedByPO
        End Get
        Set(ByVal value As String)
            _CreatedByPO = value
        End Set
    End Property
    Public Property LastApprovedByPO() As String
        Get
            LastApprovedByPO = _LastApprovedByPO
        End Get
        Set(ByVal value As String)
            _LastApprovedByPO = value
        End Set
    End Property
    Public Property ApprovalRemarksPO() As String
        Get
            ApprovalRemarksPO = _ApprovalRemarksPO
        End Get
        Set(ByVal value As String)
            _ApprovalRemarksPO = value
        End Set
    End Property
    Public Property ApprovalStatusPO() As String
        Get
            ApprovalStatusPO = _ApprovalStatusPO
        End Get
        Set(ByVal value As String)
            _ApprovalStatusPO = value
        End Set
    End Property
    Public Property LastEditorDatePO() As DateTime
        Get
            LastEditorDatePO = _LastEditorDatePO
        End Get
        Set(ByVal value As DateTime)
            _LastEditorDatePO = value
        End Set
    End Property


    Public Property PurchaseOrderDate() As DateTime
        Get
            PurchaseOrderDate = _PurchaseOrderDate
        End Get
        Set(ByVal value As DateTime)
            _PurchaseOrderDate = value
        End Set
    End Property


    Public Property DescriptionPurchaseOrder() As String
        Get
            DescriptionPurchaseOrder = _DescriptionPurchaseOrder
        End Get
        Set(ByVal value As String)
            _DescriptionPurchaseOrder = value
        End Set
    End Property

    Public Property PICByPurchaseOrder() As Int64
        Get
            PICByPurchaseOrder = _PICByPurchaseOrder
        End Get
        Set(ByVal value As Int64)
            _PICByPurchaseOrder = value
        End Set
    End Property

    Public Property PICDatePurchaseOrder() As DateTime
        Get
            PICDatePurchaseOrder = _PICDatePurchaseOrder
        End Get
        Set(ByVal value As DateTime)
            _PICDatePurchaseOrder = value
        End Set
    End Property

    Public Property strSearch1PurchaseOrder() As String
        Get
            strSearch1PurchaseOrder = _strSearch1PurchaseOrder
        End Get
        Set(ByVal value As String)
            _strSearch1PurchaseOrder = value
        End Set
    End Property
    Public Property strSearch3PurchaseOrder() As Int64
        Get
            strSearch3PurchaseOrder = _strSearch3PurchaseOrder
        End Get
        Set(ByVal value As Int64)
            _strSearch3PurchaseOrder = value
        End Set
    End Property

    Public Property strSearch4PurchaseOrder() As Int64
        Get
            strSearch4PurchaseOrder = _strSearch4PurchaseOrder
        End Get
        Set(ByVal value As Int64)
            _strSearch4PurchaseOrder = value
        End Set
    End Property
    Public Property strSearch5PurchaseOrder() As String
        Get
            strSearch5PurchaseOrder = _strSearch5PurchaseOrder
        End Get
        Set(ByVal value As String)
            _strSearch5PurchaseOrder = value
        End Set
    End Property
    Public Property strSearch6PurchaseOrder() As Int64
        Get
            strSearch6PurchaseOrder = _strSearch6PurchaseOrder
        End Get
        Set(ByVal value As Int64)
            _strSearch6PurchaseOrder = value
        End Set
    End Property
    Public Property strSearch7PurchaseOrder() As Decimal
        Get
            strSearch7PurchaseOrder = _strSearch7PurchaseOrder
        End Get
        Set(ByVal value As Decimal)
            _strSearch7PurchaseOrder = value
        End Set
    End Property
    Public Property strSearch8PurchaseOrder() As Decimal
        Get
            strSearch8PurchaseOrder = _strSearch8PurchaseOrder
        End Get
        Set(ByVal value As Decimal)
            _strSearch8PurchaseOrder = value
        End Set
    End Property
    Public Property DescriptionPO() As String
        Get
            DescriptionPO = _DescriptionPO
        End Get
        Set(ByVal value As String)
            _DescriptionPO = value
        End Set
    End Property
    Public Property isTermIn() As Boolean
        Get
            isTermIn = _isTermin
        End Get
        Set(ByVal value As Boolean)
            _isTermin = value
        End Set
    End Property
    Public Property PICPositionPO() As String
        Get
            PICPositionPO = _PICPositionPO
        End Get
        Set(ByVal value As String)
            _PICPositionPO = value
        End Set
    End Property

    Public Property TypePurchaseOrder As String
        Get
            TypePurchaseOrder = _TypePurchaseOrder
        End Get
        Set(ByVal value As String)
            _TypePurchaseOrder = value
        End Set
    End Property

    Public Property strSearch2PurchaseOrder() As String
        Get
            strSearch2PurchaseOrder = _strSearch2PurchaseOrder
        End Get
        Set(ByVal value As String)
            _strSearch2PurchaseOrder = value
        End Set
    End Property

    Public Property SearchTermPurchaseOrder() As String
        Get
            SearchTermPurchaseOrder = _SearchTermPurchaseOrder
        End Get
        Set(ByVal value As String)
            _SearchTermPurchaseOrder = value
        End Set
    End Property

    Public Property CurrentPagePurchaseOrder() As Integer
        Get
            CurrentPagePurchaseOrder = _CurrentPagePurchaseOrder
        End Get
        Set(ByVal value As Integer)
            _CurrentPagePurchaseOrder = value
        End Set
    End Property

    Public ReadOnly Property ResultPurchaseOrder() As Integer
        Get
            ResultPurchaseOrder = _ResultPurchaseOrder
        End Get
    End Property

    Public Property OrderTermPurchaseOrder() As String
        Get
            OrderTermPurchaseOrder = _OrderTermPurchaseOrder
        End Get
        Set(ByVal value As String)
            _OrderTermPurchaseOrder = value
        End Set
    End Property
    Public Property PagePurchaseOrder() As String
        Get
            PagePurchaseOrder = _PagePurchaseOrder
        End Get
        Set(ByVal value As String)
            _PagePurchaseOrder = value
        End Set
    End Property
    Public Property Fk_CreatorUserPurchaseOrder() As Int64
        Get
            Fk_CreatorUserPurchaseOrder = _Fk_CreatorUserPurchaseOrder
        End Get
        Set(ByVal value As Int64)
            _Fk_CreatorUserPurchaseOrder = value
        End Set
    End Property
    Public ReadOnly Property ResultPurchaseOrderAuto() As String
        Get
            ResultPurchaseOrderAuto = _ResultPurchaseOrderAuto
        End Get
    End Property

#End Region
#Region "Retrieve"
    'Supplier'
    Public Function Supplier_GetLastRunningNumber(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SupplierForm", SqlDbType.VarChar, 10).Value = _FkCreatorUserSupplier
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Supplier_GetLastRunningNumber @SupplierForm"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Result1 = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CheckSupplier(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SupplierCode", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Supplier_Check @SupplierCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_MsSupplier")) Then _Result = SqlDr("Pk_MsSupplier")
                _Pk = SqlDr("Pk_MsSupplier")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CheckSupplierUpdate(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PK", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@SSupplierCode", SqlDbType.VarChar, 20).Value = _SupplierCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SupplierUpdate_Check @PK, @SSupplierCode"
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
    Public Function RetrieveSuppliers(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Supplier_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("SupplierCode")) Then _SupplierCode = dr("SupplierCode")
                If Not IsDBNull(dr("SupplierName")) Then _SupplierName = dr("SupplierName")
                If Not IsDBNull(dr("SupplierAddress")) Then _AddressSupplier = dr("SupplierAddress")
                If Not IsDBNull(dr("RT")) Then _RT = dr("RT")
                If Not IsDBNull(dr("RW")) Then _RW = dr("RW")
                If Not IsDBNull(dr("Phone")) Then _PhoneSupplier = dr("Phone")
                If Not IsDBNull(dr("Fax")) Then _FaxSupplier = dr("Fax")
                If Not IsDBNull(dr("Website")) Then _WebsiteSupplier = dr("Website")
                If Not IsDBNull(dr("Email")) Then _emailSupplier = dr("Email")
                If Not IsDBNull(dr("NPWPNo")) Then _NPWPNo = dr("NPWPNo")
                If Not IsDBNull(dr("NPWPName")) Then _NPWPName = dr("NPWPName")
                If Not IsDBNull(dr("NPWPAddress")) Then _NPWPAddress = dr("NPWPAddress")
                If Not IsDBNull(dr("Description")) Then _DescriptionSupplier = dr("Description")
                If Not IsDBNull(dr("PaymentTerm")) Then _PaymentTerm = dr("PaymentTerm")
                If Not IsDBNull(dr("Days")) Then _Days = dr("Days")
                If Not IsDBNull(dr("Fk_COASupplier")) Then _FkCOASupplier = dr("Fk_COASupplier")
                'If Not IsDBNull(dr("COACode")) Then _COASupplier = dr("COACode")
                If Not IsDBNull(dr("COAName")) Then _COASupplier = dr("COAName")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrievePlantCode(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 5).Value = _Code
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SupplierDelivery_RetrieveByCode @Code"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("TableName")) Then _PlantName = SqlDr("TableName")
                If Not IsDBNull(SqlDr("AddressPlant")) Then _AddressPlant = SqlDr("AddressPlant")
                'If Not IsDBNull(SqlDr("Phone")) Then _PhonePlant = SqlDr("Phone")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try

    End Function
    Public Function RetrievePlantSupplier(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SupplierPlant_RetrieveAll"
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
    'Purchase Part'

    Public Function RetrievePurchasePartSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PurchasePartCode", SqlDbType.VarChar, 50).Value = _strSearch1PurchasePart
            SqlCmd.Parameters.Add("@PurchasePartName", SqlDbType.VarChar, 50).Value = _strSearch2PurchasePart
            'SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.VarChar, 50).Value = _strSearch2

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPurchasePart
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePurchasePart
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPurchasePart
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "PurchasePart_RetrieveBySearch @PurchasePartCode,@PurchasePartName, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrievePurchasePartSearchTypeBrand(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PurchasePartCode", SqlDbType.VarChar, 50).Value = _strSearch1PurchasePart
            SqlCmd.Parameters.Add("@PurchasePartName", SqlDbType.VarChar, 50).Value = _strSearch2PurchasePart
            'SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.VarChar, 50).Value = _strSearch2

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPurchasePart
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePurchasePart
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPurchasePart
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "PurchasePartTypeBrand_RetrieveBySearch @PurchasePartCode,@PurchasePartName, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrievePurchasePartGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPurchasePart
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePurchasePart
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPurchasePart
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchasePartPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrievePurchaseParts(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            If _PurchasePartCode <> "" Then
                SqlCmd.Parameters.Add("@PurchasePartCode", SqlDbType.VarChar, 10).Value = _PurchasePartCode
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "PurchasePart_SearchByCode @PurchasePartCode"
            Else
                SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPurchasePart
                SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePurchasePart
                SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPurchasePart
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "PurchasePart_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function CheckPurchasePart(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PurchasePartCode", SqlDbType.VarChar, 50).Value = _PurchasePartCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchasePart_Check @PurchasePartCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_MsPurchasingPart")) Then _ResultPurchasePart = SqlDr("Pk_MsPurchasingPart")
                _Pk_MsPurchasingPart = SqlDr("Pk_MsPurchasingPart")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrievePurchasePart(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPurchasePart
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePurchasePart
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPurchasePart
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchasePart_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrievePurchasePartTypeBrand(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPurchasePart
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePurchasePart
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPurchasePart
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchasePartTypeBrand_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrievePurchasePartbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsPurchasingPart
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchasePart_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("PurchasePartCode")) Then _PurchasePartCode = SqlDr("PurchasePartCode")
                If Not IsDBNull(SqlDr("PurchasePartName")) Then _PurchasePartName = SqlDr("PurchasePartName")
                If Not IsDBNull(SqlDr("Fk_MsBrand")) Then _Fk_MsBrand = SqlDr("Fk_MsBrand")
                If Not IsDBNull(SqlDr("BrandName")) Then _BrandName = SqlDr("BrandName")
                If Not IsDBNull(SqlDr("Type")) Then _TypePurchaseParts = SqlDr("Type")
                If Not IsDBNull(SqlDr("Fk_MsUoM")) Then _Fk_MsUom = SqlDr("Fk_MsUoM")
                If Not IsDBNull(SqlDr("UoMName")) Then _UomPurchasePart = SqlDr("UoMName")
                If Not IsDBNull(SqlDr("Durability")) Then _Durability = SqlDr("Durability")
                If Not IsDBNull(SqlDr("Category")) Then _Category = SqlDr("Category")
                If Not IsDBNull(SqlDr("SubCategory")) Then _SubCategory = SqlDr("SubCategory")
                If Not IsDBNull(SqlDr("Durability")) Then _Durability = SqlDr("Durability")
                If Not IsDBNull(SqlDr("Fk_UomDurability")) Then _Fk_UomDurability = SqlDr("Fk_UomDurability")
                If Not IsDBNull(SqlDr("UomDurability")) Then _UomDurability = SqlDr("UomDurability")
                If Not IsDBNull(SqlDr("Description")) Then _DescriptionPurchasePart = SqlDr("Description")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function PurchasePart_GetLastRunningNumber(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PurchasePartForm", SqlDbType.VarChar, 10).Value = _Fk_CreatorUserPurchasePart
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchasePart_GetLastRunningNumber @PurchasePartForm"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultPurchasePartAuto = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrievePurchasePartXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPurchasePart
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePurchasePart
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPurchasePart
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchasePart_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrievePurchasePartXLSSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PurchasePartCode", SqlDbType.VarChar, 50).Value = _strSearch1PurchasePart
            SqlCmd.Parameters.Add("@PurchasePartName", SqlDbType.VarChar, 50).Value = _strSearch2PurchasePart
            'SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.VarChar, 50).Value = _strSearch2

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPurchasePart
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePurchasePart
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPurchasePart
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "PurchasePart_RetrieveByXLSSearch @PurchasePartCode,@PurchasePartName, @SearchTerm, @CurrentPage, @OrderTerm"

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


    'Purchase Request'

    Public Function RetrievePurchaseRequestSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PRStartDate", SqlDbType.VarChar, 50).Value = _strSearch1PurchaseRequest
            SqlCmd.Parameters.Add("@PREndDate", SqlDbType.VarChar, 50).Value = _strSearch2PurchaseRequest
            SqlCmd.Parameters.Add("@FkItemCode", SqlDbType.BigInt).Value = _strSearch3PurchaseRequest
            SqlCmd.Parameters.Add("@FkItemName", SqlDbType.BigInt).Value = _strSearch4PurchaseRequest
            SqlCmd.Parameters.Add("@PRCode", SqlDbType.VarChar, 50).Value = _strSearch5PurchaseRequest
            SqlCmd.Parameters.Add("@Close", SqlDbType.VarChar, 10).Value = _strSearch6PurchaseRequest

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPurchaseRequest
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePurchaseRequest
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPurchaseRequest
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "PurchaseRequest_RetrieveBySearch @PRStartDate,@PREndDate,@FkItemCode,@FkItemName,@PRCode,@Close,@SearchTerm, @CurrentPage, @OrderTerm"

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


    Public Function RetrievePurchaseRequestSearchPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()

            SqlCmd.Parameters.Add("@PRCode", SqlDbType.VarChar, 50).Value = _strSearch1PurchaseRequest
            SqlCmd.Parameters.Add("@Department", SqlDbType.VarChar, 50).Value = _strSearch2PurchaseRequest

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPurchaseRequest
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePurchaseRequest
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPurchaseRequest
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "PurchaseRequestPop_RetrieveBySearch @PRCode,@Department,@SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrievePurchaseRequestSearchPopItem(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()

            SqlCmd.Parameters.Add("@PRCode", SqlDbType.VarChar, 50).Value = _strSearch1PurchaseRequest
            SqlCmd.Parameters.Add("@Department", SqlDbType.VarChar, 50).Value = _strSearch2PurchaseRequest
            SqlCmd.Parameters.Add("@PP", SqlDbType.VarChar, 500).Value = _strSearch3PP

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPurchaseRequest
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePurchaseRequest
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPurchaseRequest
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "PurchaseRequestPop_RetrieveBySearch @PRCode,@Department,@PP,@SearchTerm, @CurrentPage, @OrderTerm"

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

    Public Function RetrievePurchaseRequest(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPurchaseRequest
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePurchaseRequest
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPurchaseRequest
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseRequest_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrievePurchaseRequestPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPurchaseRequest
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePurchaseRequest
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPurchaseRequest
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseRequestPop_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrievePurchaseRequestPopItem(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPurchaseRequest
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePurchaseRequest
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPurchaseRequest
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseRequestPopItem_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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


    Public Function RetrievePurchaseRequestbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsPurchaseRequest
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseRequest_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("PurchaseRequestCode")) Then _PurchaseRequestCode = SqlDr("PurchaseRequestCode")
                If Not IsDBNull(SqlDr("Fk_MsEmployee")) Then _FkEmployee = SqlDr("Fk_MsEmployee")
                If Not IsDBNull(SqlDr("Fk_MsDepartment")) Then _FkDepartment = SqlDr("Fk_MsDepartment")
                If Not IsDBNull(SqlDr("PurchaseRequestDate")) Then _PurchaseRequestDate = SqlDr("PurchaseRequestDate")
                If Not IsDBNull(SqlDr("DescriptionPR")) Then _DescriptionPurchaseRequest = SqlDr("DescriptionPR")
                If Not IsDBNull(SqlDr("EmployeeName")) Then _EmployeeName = SqlDr("EmployeeName")
                If Not IsDBNull(SqlDr("DepartmentName")) Then _DepartmentName = SqlDr("DepartmentName")

                If Not IsDBNull(SqlDr("CreatedByPR")) Then _CreatedByPR = SqlDr("CreatedByPR")
                If Not IsDBNull(SqlDr("LastApprovedByPR")) Then _LastApprovedByPR = SqlDr("LastApprovedByPR")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDate = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("approvalremarks_Pr")) Then _ApprovalRemarksPR = SqlDr("approvalremarks_Pr")
                If Not IsDBNull(SqlDr("ApprovalStatus_Pr")) Then _ApprovalStatusPR = SqlDr("ApprovalStatus_Pr")



            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrievePurchaseRequestDetail(ByRef dtset As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkPurchaseRequestHeader", SqlDbType.BigInt).Value = _Pk_MsPurchaseRequest
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseRequestDetail_Retrieve @FkPurchaseRequestHeader"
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


    Public Function RetrievePurchaseRequestDetailDataSet(ByRef dtset As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkPurchaseRequestHeader", SqlDbType.BigInt).Value = _Pk_MsPurchaseRequest
            SqlCmd.Parameters.Add("@FkPurchasePart", SqlDbType.BigInt).Value = _FkPurchasePart
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseRequestDetail_RetrieveAll @FkPurchaseRequestHeader,@FkPurchasePart"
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
    Public Function RetrievePurchaseRequestDetailDataSetPO(ByRef dtset As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkPurchaseRequestHeader", SqlDbType.BigInt).Value = _Pk_MsPurchaseRequest
            SqlCmd.Parameters.Add("@FkPurchasePart", SqlDbType.BigInt).Value = _FkPurchasePart
            SqlCmd.Parameters.Add("@PkPO", SqlDbType.BigInt).Value = _Pk_MsPurchaseOrder

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseRequestDetailPO_RetrieveAll @FkPurchaseRequestHeader,@FkPurchasePart,@PkPO"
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



    'Purchase Order'



    Public Function RetrievePurchaseOrderDetailDataSet(ByRef dtset As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkPurchaseOrderHeader", SqlDbType.BigInt).Value = _Pk_MsPurchaseOrder
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrderDetail_RetrieveRemains @FkPurchaseOrderHeader"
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

    Public Function RetrievePurchaseOrderSearchPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()

            SqlCmd.Parameters.Add("@POCode", SqlDbType.VarChar, 50).Value = _strSearch1PurchaseOrder
            SqlCmd.Parameters.Add("@Supplier", SqlDbType.VarChar, 50).Value = _strSearch2PurchaseOrder

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPurchaseOrder
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePurchaseOrder
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPurchaseOrder
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "PurchaseOrderPop_RetrieveBySearch @POCode,@Supplier,@SearchTerm, @CurrentPage, @OrderTerm"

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

    Public Function RetrievePurchaseOrderPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPurchaseOrder
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePurchaseOrder
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPurchaseOrder
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrderPop_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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


    Public Function RetreivePurchaseOrderTermin(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkPO", SqlDbType.VarChar, 50).Value = _Pk_MsPurchaseOrder
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrderTerm_RetreiveByPO @FkPO"
            SqlCmd.Connection = SqlConn
            Dim sqlDa As New SqlDataAdapter(SqlCmd)
            sqlDa.Fill(dsData)
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function


    Public Function RetrievePurchaseOrderItem(ByRef dtset As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkPurchaseOrderHeader", SqlDbType.BigInt).Value = _Pk_MsPurchaseOrder
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrderDetail_Retrieve @FkPurchaseOrderHeader"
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

    Public Function RetrievePurchaseOrderPR(ByRef dtset As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkPurchaseOrderHeader", SqlDbType.BigInt).Value = _Pk_MsPurchaseOrder
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrderPR_Retrieve @FkPurchaseOrderHeader"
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


    Public Function RetrievePurchaseOrderSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@POStartDate", SqlDbType.VarChar, 50).Value = _strSearch1PurchaseOrder
            SqlCmd.Parameters.Add("@POEndDate", SqlDbType.VarChar, 50).Value = _strSearch2PurchaseOrder
            SqlCmd.Parameters.Add("@FkItemCode", SqlDbType.BigInt).Value = _strSearch3PurchaseOrder
            SqlCmd.Parameters.Add("@FkItemName", SqlDbType.BigInt).Value = _strSearch4PurchaseOrder
            SqlCmd.Parameters.Add("@POCode", SqlDbType.VarChar, 50).Value = _strSearch5PurchaseOrder
            SqlCmd.Parameters.Add("@FkSupplier", SqlDbType.BigInt).Value = _strSearch6PurchaseOrder
            SqlCmd.Parameters.Add("@PriceMin", SqlDbType.Decimal, 18, 2).Value = _strSearch7PurchaseOrder
            SqlCmd.Parameters.Add("@PriceMax", SqlDbType.Decimal, 18, 2).Value = _strSearch8PurchaseOrder

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPurchaseOrder
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePurchaseOrder
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPurchaseOrder
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "PurchaseOrder_RetrieveBySearch @POStartDate,@POEndDate,@FkItemCode,@FkItemName,@POCode,@FkSupplier,@PriceMin,@PriceMax,@SearchTerm, @CurrentPage, @OrderTerm"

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

    Public Function RetrievePurchaseOrder(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPurchaseOrder
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePurchaseOrder
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPurchaseOrder
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrder_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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


    Public Function PODocumentDetail_get_by_pk(ByRef o_dsDocumentDetail As DataSet, ByRef s_strErrorMessage As String) As Boolean


        Dim o_sqlConn As New SqlConnection(_IBSConnectionString)
        Dim o_sqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()

            With o_sqlCmd
                .Parameters.Add("@FKPODocument", SqlDbType.BigInt).Value = _Pk_MsPurchaseOrder

                .CommandType = CommandType.Text
                .CommandText = "PurchaseOrderDocument_RetrieveAll @FKPODocument"
                .Connection = o_sqlConn
            End With

            Dim o_sqlDA As New SqlDataAdapter(o_sqlCmd)
            o_sqlDA.Fill(o_dsDocumentDetail)

            Return True

        Catch ex As Exception
            s_strErrorMessage = ex.Message
            Return False
        Finally
            o_sqlConn.Close()
        End Try
    End Function


    Public Function RetrievePurchaseOrderbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsPurchaseOrder
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrder_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("PurchaseOrderCode")) Then _PurchaseOrderCode = SqlDr("PurchaseOrderCode")
                If Not IsDBNull(SqlDr("PurchaseOrderDate")) Then _PurchaseOrderDate = SqlDr("PurchaseOrderDate")
                If Not IsDBNull(SqlDr("Fk_Supplier")) Then _FKSupplier = SqlDr("Fk_Supplier")
                If Not IsDBNull(SqlDr("PhonePO")) Then _PhonePO = SqlDr("PhonePO")
                If Not IsDBNull(SqlDr("FaxPO")) Then _FaxPO = SqlDr("FaxPO")
                If Not IsDBNull(SqlDr("EmailPO")) Then _EmailPO = SqlDr("EmailPO")
                If Not IsDBNull(SqlDr("Fk_Plant")) Then _FkPlant = SqlDr("Fk_Plant")
                If Not IsDBNull(SqlDr("DeliveryAddress")) Then _DeliveryAddressPO = SqlDr("DeliveryAddress")
                If Not IsDBNull(SqlDr("PaymentTerm")) Then _PaymentTermPO = SqlDr("PaymentTerm")
                If Not IsDBNull(SqlDr("TermDays")) Then _TermDaysPO = SqlDr("TermDays")
                If Not IsDBNull(SqlDr("Fk_Attention")) Then _FkAttentionPO = SqlDr("Fk_Attention")
                If Not IsDBNull(SqlDr("Fk_Currency")) Then _FkCurrencyPO = SqlDr("Fk_Currency")
                If Not IsDBNull(SqlDr("PurchaseOrderDateDelivery")) Then _DeliveryDatePO = SqlDr("PurchaseOrderDateDelivery")
                If Not IsDBNull(SqlDr("QuotationCode")) Then _QuotationPO = SqlDr("QuotationCode")
                If Not IsDBNull(SqlDr("SubtotalPOHeader")) Then _SubtotalPO = SqlDr("SubtotalPOHeader")
                If Not IsDBNull(SqlDr("PPN")) Then _PPNPO = SqlDr("PPN")
                If Not IsDBNull(SqlDr("PPNValue")) Then _PPNPOValue = SqlDr("PPNValue")
                If Not IsDBNull(SqlDr("PPH")) Then _PPHPO = SqlDr("PPH")
                If Not IsDBNull(SqlDr("PPHValue")) Then _PPHPOValue = SqlDr("PPHValue")
                If Not IsDBNull(SqlDr("GrandTotal")) Then _GrandTotalPO = SqlDr("GrandTotal")
                If Not IsDBNull(SqlDr("DescriptionPO")) Then _DescriptionPurchaseOrder = SqlDr("DescriptionPO")
                If Not IsDBNull(SqlDr("BranchName")) Then _PlantNamePO = SqlDr("BranchName")
                If Not IsDBNull(SqlDr("SupplierName")) Then _SupplierNamePO = SqlDr("SupplierName")
                If Not IsDBNull(SqlDr("BranchName")) Then _PlantNamePO = SqlDr("BranchName")
                If Not IsDBNull(SqlDr("ContactName")) Then _AttentionName = SqlDr("ContactName")
                If Not IsDBNull(SqlDr("CurrencyName")) Then _CurrencyName = SqlDr("CurrencyName")

                If Not IsDBNull(SqlDr("CreatorByPO")) Then _CreatedByPO = SqlDr("CreatorByPO")
                If Not IsDBNull(SqlDr("EditorByPO")) Then _LastApprovedByPO = SqlDr("EditorByPO")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDatePO = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("ApprovalRemarks_PO")) Then _ApprovalRemarksPO = SqlDr("ApprovalRemarks_PO")
                If Not IsDBNull(SqlDr("ApprovalStatus_PO")) Then _ApprovalStatusPO = SqlDr("ApprovalStatus_PO")

                If Not IsDBNull(SqlDr("BranchCode")) Then _PlantCodePO = SqlDr("BranchCode")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    'Public Function RetrievePurchaseOrderDetail(ByRef dtset As DataTable, ByRef strErrorMessage As String) As Boolean
    '    Dim SqlConn As New SqlConnection(_IBSConnectionString)
    '    Dim SqlCmd As New SqlCommand
    '    Try
    '        SqlConn.Open()
    '        SqlCmd.Parameters.Add("@FkPurchaseOrderHeader", SqlDbType.BigInt).Value = _Pk_MsPurchaseOrder
    '        SqlCmd.CommandType = CommandType.Text
    '        SqlCmd.CommandText = "PurchaseOrderDetail_Retrieve @FkPurchaseOrderHeader"
    '        SqlCmd.Connection = SqlConn
    '        Dim SqlDa As New SqlDataAdapter(SqlCmd)
    '        SqlDa.Fill(dtset)

    '        Return True
    '    Catch ex As Exception
    '        strErrorMessage = ex.Message
    '        Return False
    '    Finally
    '        SqlConn.Close()
    '    End Try
    'End Function



    'Goods Receive
    Public Function RetrieveGRDetailDataSet(ByRef dtset As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkVendorReceived", SqlDbType.BigInt).Value = _Pk_MsGoodsReceive
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorReceivedDetailItem_Retrieve @FkVendorReceived"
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
    Public Function RetrieveGoodsReceiveDetail(ByRef dtset As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkGoodsReceiveHeader", SqlDbType.BigInt).Value = _Pk_MsGoodsReceive
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "GoodReceiveDetail_Retrieve @FkGoodsReceiveHeader"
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

    Public Function RetrieveGoodsReceivebypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsGoodsReceive
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "GoodReceive_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("GoodReceiveCode")) Then _GoodsReceiveCode = SqlDr("GoodReceiveCode")
                If Not IsDBNull(SqlDr("GoodReceiveDate")) Then _GoodsReceiveDate = SqlDr("GoodReceiveDate")
                If Not IsDBNull(SqlDr("Fk_TrPurchaseOrderHeader")) Then _FkPurchaseOrderGR = SqlDr("Fk_TrPurchaseOrderHeader")
                If Not IsDBNull(SqlDr("PurchaseOrderCode")) Then _PurchaseOrderGR = SqlDr("PurchaseOrderCode")

                If Not IsDBNull(SqlDr("Fk_Supplier")) Then _FkSupplierGR = SqlDr("Fk_Supplier")
                If Not IsDBNull(SqlDr("SupplierName")) Then _SupplierNameGR = SqlDr("SupplierName")

                If Not IsDBNull(SqlDr("NoSJOrFaktur")) Then _SJFakturGR = SqlDr("NoSJOrFaktur")

                If Not IsDBNull(SqlDr("Sender")) Then _SenderGR = SqlDr("Sender")
                If Not IsDBNull(SqlDr("DescriptionGR")) Then _DescriptionGR = SqlDr("DescriptionGR")

                If Not IsDBNull(SqlDr("CreatorByGR")) Then _CreatedByGR = SqlDr("CreatorByGR")
                If Not IsDBNull(SqlDr("LastApprovedByGR")) Then _LastApprovedByGR = SqlDr("LastApprovedByGR")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDateGR = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("ApprovalRemarks_GR")) Then _ApprovalRemarksGR = SqlDr("ApprovalRemarks_GR")
                If Not IsDBNull(SqlDr("ApprovalStatus_GR")) Then _ApprovalStatusGR = SqlDr("ApprovalStatus_GR")

                If Not IsDBNull(SqlDr("Fk_MsWarehouse")) Then _FkWarehouseGR = SqlDr("Fk_MsWarehouse")
                If Not IsDBNull(SqlDr("WarehouseName")) Then _WarehouseGR = SqlDr("WarehouseName")

                If Not IsDBNull(SqlDr("RackName")) Then _Rackname = SqlDr("RackName")
                If Not IsDBNull(SqlDr("Fk_MsRack")) Then _Rack = SqlDr("Fk_MsRack")


            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveGoodsReceiveVRbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _FkSupplierGR
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "GoodReceiveVR_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("GoodReceiveCode")) Then _GoodsReceiveCode = SqlDr("GoodReceiveCode")
                If Not IsDBNull(SqlDr("GoodReceiveDate")) Then _GoodsReceiveDate = SqlDr("GoodReceiveDate")
                If Not IsDBNull(SqlDr("Fk_TrPurchaseOrderHeader")) Then _FkPurchaseOrderGR = SqlDr("Fk_TrPurchaseOrderHeader")
                If Not IsDBNull(SqlDr("PurchaseOrderCode")) Then _PurchaseOrderGR = SqlDr("PurchaseOrderCode")

                If Not IsDBNull(SqlDr("Fk_Supplier")) Then _FkSupplierGR = SqlDr("Fk_Supplier")
                If Not IsDBNull(SqlDr("SupplierName")) Then _SupplierNameGR = SqlDr("SupplierName")

                If Not IsDBNull(SqlDr("NoSJOrFaktur")) Then _SJFakturGR = SqlDr("NoSJOrFaktur")

                If Not IsDBNull(SqlDr("Sender")) Then _SenderGR = SqlDr("Sender")
                If Not IsDBNull(SqlDr("DescriptionGR")) Then _DescriptionGR = SqlDr("DescriptionGR")

                If Not IsDBNull(SqlDr("CreatorByGR")) Then _CreatedByGR = SqlDr("CreatorByGR")
                If Not IsDBNull(SqlDr("LastApprovedByGR")) Then _LastApprovedByGR = SqlDr("LastApprovedByGR")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDateGR = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("ApprovalRemarks_GR")) Then _ApprovalRemarksGR = SqlDr("ApprovalRemarks_GR")
                If Not IsDBNull(SqlDr("ApprovalStatus_GR")) Then _ApprovalStatusGR = SqlDr("ApprovalStatus_GR")

                If Not IsDBNull(SqlDr("Fk_MsWarehouse")) Then _FkWarehouseGR = SqlDr("Fk_MsWarehouse")
                If Not IsDBNull(SqlDr("WarehouseName")) Then _WarehouseGR = SqlDr("WarehouseName")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveGoodsReceiveSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@GRStartDate", SqlDbType.VarChar, 50).Value = _strSearch1GoodsReceive
            SqlCmd.Parameters.Add("@GREndDate", SqlDbType.VarChar, 50).Value = _strSearch2GoodsReceive
            SqlCmd.Parameters.Add("@FkItemCode", SqlDbType.BigInt).Value = _strSearch3GoodsReceive
            SqlCmd.Parameters.Add("@FkItemName", SqlDbType.BigInt).Value = _strSearch4GoodsReceive
            SqlCmd.Parameters.Add("@GRCode", SqlDbType.VarChar, 50).Value = _strSearch5GoodsReceive
            SqlCmd.Parameters.Add("@FkSupplier", SqlDbType.BigInt).Value = _strSearch6GoodsReceive

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermGoodsReceive
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageGoodsReceive
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermGoodsReceive
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "GoodReceive_RetrieveBySearch @GRStartDate,@GREndDate,@FkItemCode,@FkItemName,@GRCode,@FkSupplier,@SearchTerm, @CurrentPage, @OrderTerm"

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


    Public Function RetrieveGoodsReceive(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermGoodsReceive
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageGoodsReceive
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermGoodsReceive
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "GoodReceive_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveGoodsReceivePop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermGoodsReceive
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageGoodsReceive
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermGoodsReceive
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "GoodReceivePop_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveGoodsReceiveSearchPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            'SqlCmd.Parameters.Add("@GRStartDate", SqlDbType.VarChar, 50).Value = _strSearch1GoodsReceive
            'SqlCmd.Parameters.Add("@GREndDate", SqlDbType.VarChar, 50).Value = _strSearch2GoodsReceive
            'SqlCmd.Parameters.Add("@FkItemCode", SqlDbType.BigInt).Value = _strSearch3GoodsReceive
            'SqlCmd.Parameters.Add("@FkItemName", SqlDbType.BigInt).Value = _strSearch4GoodsReceive
            SqlCmd.Parameters.Add("@GRCode", SqlDbType.VarChar, 50).Value = _strSearch5GoodsReceive
            'SqlCmd.Parameters.Add("@FkSupplier", SqlDbType.BigInt).Value = _strSearch6GoodsReceive

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermGoodsReceive
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageGoodsReceive
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermGoodsReceive
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "GoodReceive_RetrieveBySearchPop @GRCode,@SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveGoodsReceiveVRPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermGoodsReceive
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageGoodsReceive
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermGoodsReceive
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "GoodReceiveVRPop_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveGoodsReceiveVRSearchPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            'SqlCmd.Parameters.Add("@GRStartDate", SqlDbType.VarChar, 50).Value = _strSearch1GoodsReceive
            'SqlCmd.Parameters.Add("@GREndDate", SqlDbType.VarChar, 50).Value = _strSearch2GoodsReceive
            'SqlCmd.Parameters.Add("@FkItemCode", SqlDbType.BigInt).Value = _strSearch3GoodsReceive
            'SqlCmd.Parameters.Add("@FkItemName", SqlDbType.BigInt).Value = _strSearch4GoodsReceive
            SqlCmd.Parameters.Add("@GRCode", SqlDbType.VarChar, 50).Value = _strSearch5GoodsReceive
            'SqlCmd.Parameters.Add("@FkSupplier", SqlDbType.BigInt).Value = _strSearch6GoodsReceive

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermGoodsReceive
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageGoodsReceive
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermGoodsReceive
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "GoodReceiveVR_RetrieveBySearchPop @GRCode,@SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function CreateSupplier(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@SupplierCode", SqlDbType.VarChar, 20).Value = _SupplierCode
            SqlCmd.Parameters.Add("@SupplierName", SqlDbType.VarChar, 50).Value = _SupplierName
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBySupplier
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 100).Value = _DescriptionSupplier
            SqlCmd.Parameters.Add("@SupplierAddress", SqlDbType.VarChar, 150).Value = _AddressSupplier
            SqlCmd.Parameters.Add("@RT", SqlDbType.VarChar, 5).Value = _RT
            SqlCmd.Parameters.Add("@RW", SqlDbType.VarChar, 5).Value = _RW
            'SqlCmd.Parameters.Add("@SupplierType", SqlDbType.VarChar, 50).Value = _TypeSupplier
            SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value = _PhoneSupplier
            SqlCmd.Parameters.Add("@Fax", SqlDbType.VarChar, 20).Value = _FaxSupplier
            SqlCmd.Parameters.Add("@Website", SqlDbType.VarChar, 50).Value = _WebsiteSupplier
            SqlCmd.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = _emailSupplier
            SqlCmd.Parameters.Add("@NPWPNo", SqlDbType.VarChar, 20).Value = _NPWPNo
            SqlCmd.Parameters.Add("@NPWPName", SqlDbType.VarChar, 50).Value = _NPWPName
            SqlCmd.Parameters.Add("@NPWPAddress", SqlDbType.VarChar, 150).Value = _NPWPAddress
            SqlCmd.Parameters.Add("@Nik", SqlDbType.VarChar, 25).Value = _NikSupplier
            SqlCmd.Parameters.Add("@Payment", SqlDbType.VarChar, 50).Value = _PaymentTerm
            SqlCmd.Parameters.Add("@Day", SqlDbType.Int).Value = _Days
            SqlCmd.Parameters.Add("@FkCoaSupplier", SqlDbType.BigInt).Value = _FkCOASupplier
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Supplier_Insert @SupplierCode,@SupplierName,@SupplierAddress,@RT,@RW,@Phone,@Fax,@Website,@Email,@NPWPNo,@NPWPName,@NPWPAddress,@Nik,@Payment,@Day,@Description,@PIC, @FkCoaSupplier"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While

            SqlDr.Close()

            For i As Integer = 0 To _dtAccount.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtAccount.Rows(i).Item("AccountNo").ToString) Then
                    SqlCmd.Parameters.Clear()
                    SqlCmd.Parameters.Add("@FKPV", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("Fk_MsBank", SqlDbType.BigInt).Value = _FkBank
                    SqlCmd.Parameters.Add("Fk_MsCurrency", SqlDbType.BigInt).Value = _FkCurrency
                    SqlCmd.Parameters.Add("@AccNo", SqlDbType.VarChar, 50).Value = _dtAccount.Rows(i).Item("AccountNo").ToString
                    SqlCmd.Parameters.Add("@AccName", SqlDbType.VarChar, 50).Value = _dtAccount.Rows(i).Item("AccountName").ToString
                    SqlCmd.Parameters.Add("@Branch", SqlDbType.VarChar, 100).Value = _dtAccount.Rows(i).Item("Branch").ToString

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "SupplierAccountDetil_Insert @FKPV, @Fk_MsBank, @Fk_MsCurrency, @AccNo,@AccName, @Branch"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If

            Next

            For i As Integer = 0 To _dtContact.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtContact.Rows(i).Item("ContactName").ToString) Then
                    SqlCmd.Parameters.Clear()
                    SqlCmd.Parameters.Add("@FKPV", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@ContactName", SqlDbType.VarChar, 50).Value = _dtContact.Rows(i).Item("ContactName").ToString
                    SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value = _dtContact.Rows(i).Item("Phone").ToString
                    SqlCmd.Parameters.Add("@Fax", SqlDbType.VarChar, 10).Value = _dtContact.Rows(i).Item("Fax").ToString
                    SqlCmd.Parameters.Add("@Mobile", SqlDbType.VarChar, 20).Value = _dtContact.Rows(i).Item("Mobile").ToString
                    SqlCmd.Parameters.Add("@Email", SqlDbType.VarChar, 20).Value = _dtContact.Rows(i).Item("Email").ToString
                    SqlCmd.Parameters.Add("@FkPosition", SqlDbType.VarChar, 50).Value = _dtContact.Rows(i).Item("Position").ToString
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "SupplierContactDetil_Insert @FKPV, @ContactName ,@Phone,@Fax, @Mobile, @Email,@FkPosition"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

            'For i As Integer = 0 To _dtDelivery.Rows.Count - 1
            '    If Not String.IsNullOrEmpty(_dtDelivery.Rows(i).Item("AddressDelivery").ToString) Then
            '        SqlCmd.Parameters.Clear()
            '        SqlCmd.Parameters.Add("@FKPV", SqlDbType.BigInt).Value = _Pk
            '        SqlCmd.Parameters.Add("@Plant", SqlDbType.BigInt).Value = _PlantName
            '        SqlCmd.Parameters.Add("@AddressDelivery", SqlDbType.VarChar, 200).Value = _dtDelivery.Rows(i).Item("AddressDelivery").ToString
            '        SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value = _dtDelivery.Rows(i).Item("Phone").ToString
            '        SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 200).Value = _dtDelivery.Rows(i).Item("Description").ToString

            '        SqlCmd.CommandType = CommandType.Text
            '        SqlCmd.CommandText = "SupplierDeliveryDetil_Insert @FKPV,@Plant, @AddressDelivery, @Phone, @Description"
            '        SqlCmd.Connection = SqlConn
            '        SqlCmd.ExecuteNonQuery()
            '    End If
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
    Public Function RetrieveDetilSupplier(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Supplier_RetrieveByPk @Pk"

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

    'Purchase Part'

    Public Function CreatePurchasePart(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PurchasePartCode", SqlDbType.VarChar, 50).Value = _PurchasePartCode
            SqlCmd.Parameters.Add("@PurchasePartName", SqlDbType.VarChar, 50).Value = _PurchasePartName
            SqlCmd.Parameters.Add("@Brand", SqlDbType.BigInt).Value = _Fk_MsBrand
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 20).Value = _TypePurchaseParts
            SqlCmd.Parameters.Add("@Uom", SqlDbType.BigInt).Value = _Fk_MsUom
            SqlCmd.Parameters.Add("@Category", SqlDbType.VarChar, 25).Value = _Category
            SqlCmd.Parameters.Add("@SubCategory", SqlDbType.VarChar, 25).Value = _SubCategory
            SqlCmd.Parameters.Add("@Durability", SqlDbType.Int).Value = _Durability
            SqlCmd.Parameters.Add("@UOMDurability", SqlDbType.BigInt).Value = _Fk_UomDurability
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _DescriptionPurchasePart
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByPurchasePart
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchasePart_Insert @PurchasePartCode,@PurchasePartName,@Brand,@Type,@Uom,@Category,@SubCategory,@Durability,@UOMDurability,@Description,@PIC"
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


    'Purchase Request


    Public Function CreatePurchaseRequest(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PRCode", SqlDbType.VarChar, 50).Value = _PurchaseRequestCode
            SqlCmd.Parameters.Add("@PRDate", SqlDbType.DateTime).Value = _PurchaseRequestDate
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _FkEmployee
            SqlCmd.Parameters.Add("@FkDepartment", SqlDbType.BigInt).Value = _FkDepartment
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _DescriptionPurchaseRequest
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionPR

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseRequest_Insert @PRCode, @PRDate, @FkEmployee,@FkDepartment,@Description, @PIC,@PICPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_MsPurchaseRequest = Convert.ToInt64(SqlDr("Result"))
            End While
            SqlDr.Close()

            If _Pk_MsPurchaseRequest = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            For i As Integer = 0 To _dtHeader.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkPurchaseRequest", SqlDbType.BigInt).Value = _Pk_MsPurchaseRequest
                SqlCmd.Parameters.Add("@FkPurchasePart", SqlDbType.BigInt).Value = _dtHeader.Rows(i).Item("Fk_MsPurchasePart").ToString
                SqlCmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = _dtHeader.Rows(i).Item("Quantity").ToString
                SqlCmd.Parameters.Add("@NeededDate", SqlDbType.DateTime).Value = _dtHeader.Rows(i).Item("NeededDate").ToString
                SqlCmd.Parameters.Add("@DescriptionDetail", SqlDbType.VarChar, 255).Value = _dtHeader.Rows(i).Item("DescriptionDetail").ToString

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "PurchaseRequestDetail_Insert @FkPurchaseRequest, @FkPurchasePart, @Quantity, @NeededDate, @DescriptionDetail"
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


    'Purchase Order

    Public Function CreatePurchaseOrder(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PurchaseOrderCode", SqlDbType.VarChar, 50).Value = _PurchaseOrderCode
            SqlCmd.Parameters.Add("@QuotationPO", SqlDbType.VarChar, 50).Value = _QuotationPO
            SqlCmd.Parameters.Add("@PaymentTermPO", SqlDbType.VarChar, 50).Value = _PaymentTermPO
            SqlCmd.Parameters.Add("@TermDaysPO", SqlDbType.Int).Value = _TermDaysPO
            SqlCmd.Parameters.Add("@DeliveryDatePO", SqlDbType.Date).Value = _DeliveryDatePO
            SqlCmd.Parameters.Add("@FkPlant", SqlDbType.BigInt).Value = _FkPlant
            SqlCmd.Parameters.Add("@DeliveryAddressPO", SqlDbType.VarChar, 500).Value = _DeliveryAddressPO
            SqlCmd.Parameters.Add("@DescriptionPO", SqlDbType.VarChar, 500).Value = _DescriptionPurchaseOrder
            SqlCmd.Parameters.Add("@FkSupplier", SqlDbType.BigInt).Value = _FKSupplier
            SqlCmd.Parameters.Add("@PhonePO", SqlDbType.VarChar, 50).Value = _PhonePO
            SqlCmd.Parameters.Add("@FaxPO", SqlDbType.VarChar, 50).Value = _FaxPO
            SqlCmd.Parameters.Add("@EmailPO", SqlDbType.VarChar, 100).Value = _EmailPO
            SqlCmd.Parameters.Add("@FkAttention", SqlDbType.BigInt).Value = _FkAttentionPO
            SqlCmd.Parameters.Add("@FkCurrencyPO", SqlDbType.BigInt).Value = _FkCurrencyPO
            SqlCmd.Parameters.Add("@SubtotalPO", SqlDbType.Decimal).Value = _SubtotalPO
            SqlCmd.Parameters.Add("@PPN", SqlDbType.Decimal).Value = _PPNPO
            SqlCmd.Parameters.Add("@PPNValue", SqlDbType.Decimal).Value = _PPNPOValue
            SqlCmd.Parameters.Add("@PPH", SqlDbType.Decimal).Value = _PPHPO
            SqlCmd.Parameters.Add("@PPHValue", SqlDbType.Decimal).Value = _PPHPOValue
            SqlCmd.Parameters.Add("@GrandTotalPO", SqlDbType.Decimal).Value = _GrandTotalPO
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByPurchaseOrder
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionPO
            SqlCmd.Parameters.Add("@isTermIn", SqlDbType.Bit).Value = _isTermin

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrder_Insert @PurchaseOrderCode,@QuotationPO,@PaymentTermPO,@TermDaysPO,@DeliveryDatePO, " &
                                  " @FkPlant, @DeliveryAddressPO, @DescriptionPO,@FkSupplier, @PhonePO, @FaxPO, " &
                                  " @EmailPO, @FkAttention, @FkCurrencyPO,@SubtotalPO,@PPN,@PPNValue,@PPH,@PPHValue,@GrandTotalPO, " &
                                  " @PIC, @PICPosition,@isTermin"

            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_MsPurchaseOrder = SqlDr("Result")

            End While
            SqlDr.Close()

            If _Pk_MsPurchaseOrder = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            For i As Integer = 0 To _dtHeaderPO.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _Pk_MsPurchaseOrder
                SqlCmd.Parameters.Add("@FkPurchaseRequest", SqlDbType.BigInt).Value = _dtHeaderPO.Rows(i).Item("FK_TrPurchaseRequestHeader").ToString
                SqlCmd.Parameters.Add("@DescriptionPR", SqlDbType.VarChar, 500).Value = _dtHeaderPO.Rows(i).Item("Description_PR").ToString
                SqlCmd.Parameters.Add("@FkPurchasePart", SqlDbType.BigInt).Value = _dtHeaderPO.Rows(i).Item("FK_MsPurchasePart").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "PurchaseOrderPR_Insert @FkPurchaseOrder, @FkPurchaseRequest, @DescriptionPR,@FkPurchasePart"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            For i As Integer = 0 To _dtItem.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _Pk_MsPurchaseOrder
                SqlCmd.Parameters.Add("@FkPurchaseRequest", SqlDbType.BigInt).Value = _dtItem.Rows(i).Item("FK_TrPurchaseRequestHeader").ToString
                SqlCmd.Parameters.Add("@FkPurchasePart", SqlDbType.BigInt).Value = _dtItem.Rows(i).Item("Fk_MsPurchasePart").ToString
                SqlCmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = _dtItem.Rows(i).Item("Quantity").ToString

                If _dtItem.Rows(i).Item("NeededDate").ToString = "" Then
                    SqlCmd.Parameters.Add("@NeedDate", SqlDbType.DateTime).Value = "2000-01-01 00:00:00"
                Else
                    SqlCmd.Parameters.Add("@NeedDate", SqlDbType.DateTime).Value = _dtItem.Rows(i).Item("NeededDate").ToString
                End If
                SqlCmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = _dtItem.Rows(i).Item("Price").ToString


                If _dtItem.Rows(i).Item("DiscountItem").ToString = "" Then
                    SqlCmd.Parameters.Add("@DiscountItem", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@DiscountItem", SqlDbType.Decimal).Value = _dtItem.Rows(i).Item("DiscountItem").ToString
                End If

                If _dtItem.Rows(i).Item("ServiceFee").ToString = "" Then
                    SqlCmd.Parameters.Add("@ServiceFee", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@ServiceFee", SqlDbType.Decimal).Value = _dtItem.Rows(i).Item("ServiceFee").ToString
                End If

                If _dtItem.Rows(i).Item("OtherExpense").ToString = "" Then
                    SqlCmd.Parameters.Add("@OtherExpense", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@OtherExpense", SqlDbType.Decimal).Value = _dtItem.Rows(i).Item("OtherExpense").ToString
                End If

                SqlCmd.Parameters.Add("@SubTotal", SqlDbType.Decimal).Value = _dtItem.Rows(i).Item("SubTotal").ToString

                SqlCmd.Parameters.Add("@Asset", SqlDbType.VarChar, 20).Value = _dtItem.Rows(i).Item("Asset").ToString


                SqlCmd.Parameters.Add("@DescriptionDetail", SqlDbType.VarChar, -1).Value = _dtItem.Rows(i).Item("DescriptionDetail").ToString


                If _dtItem.Rows(i).Item("DiscountPercentageItem").ToString = "" Then
                    SqlCmd.Parameters.Add("@DiscountPercentageItem", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@DiscountPercentageItem", SqlDbType.Decimal).Value = _dtItem.Rows(i).Item("DiscountPercentageItem").ToString
                End If



                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "PurchaseOrderDetail_Insert @FkPurchaseOrder, @FkPurchaseRequest, @FkPurchasePart, @Quantity, @NeedDate, @Price, @DiscountItem,@ServiceFee, @OtherExpense, @SubTotal,@Asset, @DescriptionDetail,@DiscountPercentageItem"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next


            For i As Integer = 0 To _dtTerm.Rows.Count - 1
                SqlCmd = New SqlCommand
                With SqlCmd
                    .Transaction = SqlTransc
                    .Parameters.Add("@FkPO", SqlDbType.BigInt).Value = _Pk_MsPurchaseOrder
                    .Parameters.Add("@LevelPOTerm", SqlDbType.Int).Value = _dtTerm.Rows(i).Item(0).ToString
                    '.Parameters.Add("@DueDatePOTerm", SqlDbType.DateTime).Value = _dtTerm.Rows(i).Item(0).ToString
                    .Parameters.Add("@DescriptionPOTerm", SqlDbType.VarChar, -1).Value = _dtTerm.Rows(i).Item(1).ToString
                    .Parameters.Add("@PercentPaymentPOTerm", SqlDbType.Int).Value = _dtTerm.Rows(i).Item(2).ToString
                    .Parameters.Add("@ValuePaymentPOTerm", SqlDbType.Decimal).Value = _dtTerm.Rows(i).Item(3).ToString
                    .CommandType = CommandType.Text
                    '.CommandText = "PurchaseOrderTerm_Insert @FkPO, @LevelPOTerm, @DueDatePOTerm, @PercentPaymentPOTerm, @ValuePaymentPOTerm, @DescriptionPOTerm"
                    .CommandText = "PurchaseOrderTerm_Insert @FkPO, @LevelPOTerm, @PercentPaymentPOTerm, @ValuePaymentPOTerm, @DescriptionPOTerm"
                    .Connection = SqlConn
                    .ExecuteNonQuery()
                End With
            Next


            For i As Integer = 0 To _dtInventoryDocumentDetail.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_PODocument_Id", SqlDbType.BigInt).Value = _Pk_MsPurchaseOrder
                    SqlCmd.Parameters.Add("@documentNo", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("documentNo").ToString
                    SqlCmd.Parameters.Add("@fileName", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString
                    SqlCmd.Parameters.Add("@contentType", SqlDbType.VarChar).Value = String.Empty
                    SqlCmd.Parameters.Add("@isiFile", SqlDbType.Binary).Value = _dtInventoryDocumentDetail.Rows(i).Item("isiFile")
                    SqlCmd.Parameters.Add("@FileSize", SqlDbType.Int).Value = _dtInventoryDocumentDetail.Rows(i).Item("FileSize")

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "PurchaseOrderDocument_insert" &
                                            " @Fk_PODocument_Id," &
                                            " @documentNo," &
                                            " @fileName," &
                                            " @contentType," &
                                            " @isiFile," &
                                            " @FileSize"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next



            SqlTransc.Commit()

            'If _Pk <> 0 Then
            '    Dim SqlConn4 As New SqlConnection(_QNBConnectionString)
            '    Dim SqlCmd4 As New SqlCommand
            '    SqlConn4.Open()
            '    SqlCmd4.CommandType = CommandType.Text
            '    SqlCmd4.CommandText = "EXEC sp_Mail_SendAlert " & "'PODCreate'," & "'" & Code & "'," & Pk & ",0,0"
            '    SqlCmd4.Connection = SqlConn4
            '    SqlCmd4.ExecuteNonQuery()
            'End If




            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            _dtInventoryDocumentDetail.Dispose()

            SqlConn.Close()
            SqlConn.Dispose()
            SqlTransc.Dispose()
            SqlCmd.Dispose()
        End Try
    End Function



    'Goods Receive

    Public Function CreateGoodsReceive(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction = Nothing
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@GRCode", SqlDbType.VarChar, 50).Value = _GoodsReceiveCode
            SqlCmd.Parameters.Add("@FkPurchaseOrderGR", SqlDbType.BigInt).Value = _FkPurchaseOrderGR
            SqlCmd.Parameters.Add("@FKSupplierGR", SqlDbType.BigInt).Value = _FkSupplierGR
            SqlCmd.Parameters.Add("@SJFakturGR", SqlDbType.VarChar, 100).Value = _SJFakturGR
            SqlCmd.Parameters.Add("@SenderGR", SqlDbType.VarChar, 100).Value = _SenderGR

            SqlCmd.Parameters.Add("@DescriptionGR", SqlDbType.VarChar, -1).Value = _DescriptionGR
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByGoodsReceive

            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionGR

            SqlCmd.Parameters.Add("@FkWarehouse", SqlDbType.BigInt).Value = _FkWarehouseGR
            SqlCmd.Parameters.Add("@Rack", SqlDbType.BigInt).Value = _Rack

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "GoodReceive_Insert @GRCode, @FkPurchaseOrderGR, @FkSupplierGR, @SJFakturGR,@SenderGR, @DescriptionGR, @PIC, @PICPosition,@FkWarehouse,@Rack"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_MsGoodsReceive = SqlDr("Result")
            End While
            SqlDr.Close()

            If _Pk_MsGoodsReceive = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            For i As Integer = 0 To _dtItemGR.Rows.Count - 1
                'Qty = _dtItem.Rows(i).Item("Qty_GoodsReceiveDetail").ToString
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkGoodsReceive", SqlDbType.BigInt).Value = _Pk_MsGoodsReceive
                SqlCmd.Parameters.Add("@FkPurchaseRequest", SqlDbType.BigInt).Value = _dtItemGR.Rows(i).Item("FK_TrPurchaseRequestHeader")
                SqlCmd.Parameters.Add("@FkPurchasePart", SqlDbType.BigInt).Value = _dtItemGR.Rows(i).Item("FK_MsPurchasePart")
                SqlCmd.Parameters.Add("@QtyGR", SqlDbType.Int).Value = _dtItemGR.Rows(i).Item("QuantityGR") '_Qty
                SqlCmd.Parameters.Add("@FkUOM", SqlDbType.BigInt).Value = _dtItemGR.Rows(i).Item("Fk_MsUoM")

                If _dtItemGR.Rows(i).Item("isCIP").ToString = "NON CIP" Then
                    SqlCmd.Parameters.Add("@NonCIPorCIP", SqlDbType.Bit).Value = 0 '_Qty
                Else
                    SqlCmd.Parameters.Add("@NonCIPorCIP", SqlDbType.Bit).Value = 1
                End If


                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "GoodReceiveDetail_Insert @FkGoodsReceive, @FkPurchaseRequest, @FkPurchasePart, @QtyGR, @FkUOM,@NonCIPorCIP"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next



            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            SqlTransc.Rollback()
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

#End Region
#Region "Update"

    Public Function EditSupplier(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsdata As New DataSet
        Dim SqlDra As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@pk", SqlDbType.BigInt).Value = _Pk
            ' SqlCmd.Parameters.Add("@SupplierCode", SqlDbType.VarChar, 10).Value = _SupplierCode
            SqlCmd.Parameters.Add("@SupplierName", SqlDbType.VarChar, 50).Value = _SupplierName
            SqlCmd.Parameters.Add("@SupplierAddress", SqlDbType.VarChar, 150).Value = _AddressSupplier
            SqlCmd.Parameters.Add("@RT", SqlDbType.VarChar, 5).Value = _RT
            SqlCmd.Parameters.Add("@RW", SqlDbType.VarChar, 5).Value = _RW
            SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value = _PhoneSupplier
            SqlCmd.Parameters.Add("@Fax", SqlDbType.VarChar, 20).Value = _FaxSupplier
            SqlCmd.Parameters.Add("@Website", SqlDbType.VarChar, 50).Value = _WebsiteSupplier
            SqlCmd.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = _emailSupplier
            SqlCmd.Parameters.Add("@NPWPNo", SqlDbType.VarChar, 20).Value = _NPWPNo
            SqlCmd.Parameters.Add("@NPWPName", SqlDbType.VarChar, 50).Value = _NPWPName
            SqlCmd.Parameters.Add("@NPWPAddress", SqlDbType.VarChar, 150).Value = _NPWPAddress
            SqlCmd.Parameters.Add("@NIK", SqlDbType.VarChar, 25).Value = _NikSupplier
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 100).Value = _DescriptionSupplier
            SqlCmd.Parameters.Add("@Payment", SqlDbType.VarChar, 50).Value = _PaymentTerm
            SqlCmd.Parameters.Add("@Day", SqlDbType.Int).Value = _Days
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBySupplier
            SqlCmd.Parameters.Add("@Fk_CoaSupplier", SqlDbType.BigInt).Value = _FkCOASupplier
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Supplier_Edit @pk,@SupplierName,@SupplierAddress,@RT,@RW,@Phone,@Fax,@Website,@Email,@NPWPNo,@NPWPName,@NPWPAddress,@NIK,@Payment,@Day,@Description,@PIC,@Fk_CoaSupplier"
            SqlCmd.Connection = SqlConn
            SqlDra = SqlCmd.ExecuteReader()

            While SqlDra.Read
                If Not IsDBNull(SqlDra("Result")) Then _Pk = SqlDra("Result")
            End While

            SqlDra.Close()

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@PkSupplier", SqlDbType.VarChar, 10).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SupplierAccountDetil_Delete @PkSupplier"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtAccount.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtAccount.Rows(i).Item("AccountNo").ToString) Then
                    SqlCmd.Parameters.Clear()
                    SqlCmd.Parameters.Add("@FkSupplier", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("FkBank", SqlDbType.BigInt).Value = _dtAccount.Rows(i).Item("Fk_MsBank")
                    SqlCmd.Parameters.Add("FkCurrency", SqlDbType.BigInt).Value = _dtAccount.Rows(i).Item("Fk_MsCurrency")
                    SqlCmd.Parameters.Add("@AccNo", SqlDbType.VarChar, 50).Value = _dtAccount.Rows(i).Item("AccountNo").ToString
                    SqlCmd.Parameters.Add("@AccName", SqlDbType.VarChar, 50).Value = _dtAccount.Rows(i).Item("AccountName").ToString
                    SqlCmd.Parameters.Add("@Branch", SqlDbType.VarChar, 100).Value = _dtAccount.Rows(i).Item("Branch").ToString

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "SupplierAccountDetil_Insert @FkSupplier, @FkBank, @FkCurrency, @AccNo,@AccName, @Branch"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If

            Next

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@PkSupplier", SqlDbType.VarChar, 10).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SupplierContactDetil_Delete @PkSupplier"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtContact.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtContact.Rows(i).Item("ContactName").ToString) Then
                    SqlCmd.Parameters.Clear()
                    SqlCmd.Parameters.Add("@FkSupplier", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@ContactName", SqlDbType.VarChar, 50).Value = _dtContact.Rows(i).Item("ContactName").ToString
                    SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value = _dtContact.Rows(i).Item("Phone").ToString
                    SqlCmd.Parameters.Add("@Fax", SqlDbType.VarChar, 10).Value = _dtContact.Rows(i).Item("Fax").ToString
                    SqlCmd.Parameters.Add("@Mobile", SqlDbType.VarChar, 20).Value = _dtContact.Rows(i).Item("Mobile").ToString
                    SqlCmd.Parameters.Add("@Email", SqlDbType.VarChar, 20).Value = _dtContact.Rows(i).Item("Email").ToString
                    SqlCmd.Parameters.Add("@Position", SqlDbType.VarChar, 50).Value = _dtContact.Rows(i).Item("Position").ToString
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "SupplierContactDetil_Insert @FkSupplier, @ContactName ,@Phone,@Fax, @Mobile, @Email,@Position"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

            'SqlCmd.Parameters.Clear()
            'SqlCmd.Parameters.Add("@PkSupplier", SqlDbType.VarChar, 10).Value = _Pk
            'SqlCmd.CommandType = CommandType.Text
            'SqlCmd.CommandText = "SupplierDeliveryDetil_Delete @PkSupplier"
            'SqlCmd.Connection = SqlConn
            'SqlCmd.ExecuteNonQuery()

            'For i As Integer = 0 To _dtDelivery.Rows.Count - 1
            '    If Not String.IsNullOrEmpty(_dtDelivery.Rows(i).Item("AddressDelivery").ToString) Then
            '        SqlCmd.Parameters.Clear()
            '        SqlCmd.Parameters.Add("@FKPV", SqlDbType.BigInt).Value = _Pk
            '        SqlCmd.Parameters.Add("@Plant", SqlDbType.BigInt).Value = _dtDelivery.Rows(i).Item("Fk_Plant")
            '        SqlCmd.Parameters.Add("@AddressDelivery", SqlDbType.VarChar, 200).Value = _dtDelivery.Rows(i).Item("AddressDelivery").ToString
            '        SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value = _dtDelivery.Rows(i).Item("Phone").ToString
            '        SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 200).Value = _dtDelivery.Rows(i).Item("Description").ToString

            '        SqlCmd.CommandType = CommandType.Text
            '        SqlCmd.CommandText = "SupplierDeliveryDetil_Insert @FKPV,@Plant, @AddressDelivery, @Phone, @Description"
            '        SqlCmd.Connection = SqlConn
            '        SqlCmd.ExecuteNonQuery()
            '    End If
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

    'Purchase Part'
    Public Function EditPurchasePart(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.VarChar, 10).Value = _Pk_MsPurchasingPart
            SqlCmd.Parameters.Add("@PurchasePartName", SqlDbType.VarChar, 50).Value = _PurchasePartName
            SqlCmd.Parameters.Add("@Brand", SqlDbType.BigInt).Value = _Fk_MsBrand
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 15).Value = _TypePurchaseParts
            SqlCmd.Parameters.Add("@Uom", SqlDbType.BigInt).Value = _Fk_MsUom
            SqlCmd.Parameters.Add("@Category", SqlDbType.VarChar, 25).Value = _Category
            SqlCmd.Parameters.Add("@SubCategory", SqlDbType.VarChar, 25).Value = _SubCategory
            SqlCmd.Parameters.Add("@Durability", SqlDbType.Int).Value = _Durability
            SqlCmd.Parameters.Add("@UOMDurability", SqlDbType.BigInt).Value = _Fk_UomDurability
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _DescriptionPurchasePart
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByPurchasePart

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchasePart_Edit @Pk,@PurchasePartName,@Brand,@Type,@Uom,@Category,@SubCategory,@Durability,@UOMDurability,@Description,@PIC"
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

    'Purchase Request'

    Public Function EditPurchaseRequest(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try

            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsPurchaseRequest
            SqlCmd.Parameters.Add("@PRCode", SqlDbType.VarChar, 50).Value = _PurchaseRequestCode
            SqlCmd.Parameters.Add("@PRDate", SqlDbType.DateTime).Value = _PurchaseRequestDate
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _FkEmployee
            SqlCmd.Parameters.Add("@FkDepartment", SqlDbType.BigInt).Value = _FkDepartment
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _DescriptionPurchaseRequest
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionPR

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseRequest_Edit @Pk,@PRCode, @PRDate, @FkEmployee,@FkDepartment,@Description, @PIC,@PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_MsPurchaseRequest = SqlDr("Result")
            End While
            SqlDr.Close()

            If _Pk_MsPurchaseRequest = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkPurchaseRequest", SqlDbType.BigInt).Value = _Pk_MsPurchaseRequest
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseRequestDetail_Delete @FkPurchaseRequest"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtHeader.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkPurchaseRequest", SqlDbType.BigInt).Value = _Pk_MsPurchaseRequest
                SqlCmd.Parameters.Add("@FkPurchasePart", SqlDbType.BigInt).Value = _dtHeader.Rows(i).Item("Fk_MsPurchasePart").ToString
                SqlCmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = _dtHeader.Rows(i).Item("Quantity").ToString
                SqlCmd.Parameters.Add("@NeededDate", SqlDbType.DateTime).Value = _dtHeader.Rows(i).Item("NeededDate").ToString
                SqlCmd.Parameters.Add("@DescriptionDetail", SqlDbType.VarChar, 255).Value = _dtHeader.Rows(i).Item("DescriptionDetail").ToString

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "PurchaseRequestDetail_Insert @FkPurchaseRequest, @FkPurchasePart, @Quantity, @NeededDate, @DescriptionDetail"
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



    'Purchase Order


    Public Function EditPurchaseOrder(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try

            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsPurchaseOrder

            SqlCmd.Parameters.Add("@QuotationPO", SqlDbType.VarChar, 50).Value = _QuotationPO
            SqlCmd.Parameters.Add("@PaymentTermPO", SqlDbType.VarChar, 50).Value = _PaymentTermPO
            SqlCmd.Parameters.Add("@TermDaysPO", SqlDbType.Int).Value = _TermDaysPO
            SqlCmd.Parameters.Add("@DeliveryDatePO", SqlDbType.Date).Value = _DeliveryDatePO
            SqlCmd.Parameters.Add("@FkPlant", SqlDbType.BigInt).Value = _FkPlant
            SqlCmd.Parameters.Add("@DeliveryAddressPO", SqlDbType.VarChar, 500).Value = _DeliveryAddressPO
            SqlCmd.Parameters.Add("@DescriptionPO", SqlDbType.VarChar, 500).Value = _DescriptionPurchaseOrder
            SqlCmd.Parameters.Add("@FkSupplier", SqlDbType.BigInt).Value = _FKSupplier
            SqlCmd.Parameters.Add("@PhonePO", SqlDbType.VarChar, 50).Value = _PhonePO
            SqlCmd.Parameters.Add("@FaxPO", SqlDbType.VarChar, 50).Value = _FaxPO
            SqlCmd.Parameters.Add("@EmailPO", SqlDbType.VarChar, 100).Value = _EmailPO
            SqlCmd.Parameters.Add("@FkAttention", SqlDbType.BigInt).Value = _FkAttentionPO
            SqlCmd.Parameters.Add("@FkCurrencyPO", SqlDbType.BigInt).Value = _FkCurrencyPO
            SqlCmd.Parameters.Add("@SubtotalPO", SqlDbType.Decimal).Value = _SubtotalPO
            SqlCmd.Parameters.Add("@PPN", SqlDbType.Decimal).Value = _PPNPO
            SqlCmd.Parameters.Add("@PPNValue", SqlDbType.Decimal).Value = _PPNPOValue
            SqlCmd.Parameters.Add("@PPH", SqlDbType.Decimal).Value = _PPHPO
            SqlCmd.Parameters.Add("@PPHValue", SqlDbType.Decimal).Value = _PPHPOValue
            SqlCmd.Parameters.Add("@GrandTotalPO", SqlDbType.Decimal).Value = _GrandTotalPO
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByPurchaseOrder
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionPO
            SqlCmd.Parameters.Add("@isTermin", SqlDbType.Bit).Value = _isTermin

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrder_Edit @Pk,@QuotationPO,@PaymentTermPO,@TermDaysPO,@DeliveryDatePO, " &
                                  " @FkPlant, @DeliveryAddressPO, @DescriptionPO,@FkSupplier, @PhonePO, @FaxPO, " &
                                  " @EmailPO, @FkAttention, @FkCurrencyPO,@SubtotalPO,@PPN,@PPNValue,@PPH,@PPHValue,@GrandTotalPO, " &
                                  " @PIC, @PICPosition,@isTermin"

            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_MsPurchaseOrder = SqlDr("Result")
            End While
            SqlDr.Close()

            If _Pk_MsPurchaseOrder = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _Pk_MsPurchaseOrder
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrderPR_Delete @FkPurchaseOrder"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()



            For i As Integer = 0 To _dtHeaderPO.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _Pk_MsPurchaseOrder
                SqlCmd.Parameters.Add("@FkPurchaseRequest", SqlDbType.BigInt).Value = _dtHeaderPO.Rows(i).Item("FK_TrPurchaseRequestHeader").ToString
                SqlCmd.Parameters.Add("@DescriptionPR", SqlDbType.VarChar, 500).Value = _dtHeaderPO.Rows(i).Item("Description_PR").ToString
                SqlCmd.Parameters.Add("@FkPurchasePart", SqlDbType.BigInt).Value = _dtHeaderPO.Rows(i).Item("FK_MsPurchasePart").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "PurchaseOrderPR_Insert @FkPurchaseOrder, @FkPurchaseRequest, @DescriptionPR,@FkPurchasePart"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next



            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _Pk_MsPurchaseOrder
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrderDetail_Delete @FkPurchaseOrder"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()



            For i As Integer = 0 To _dtItem.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _Pk_MsPurchaseOrder
                SqlCmd.Parameters.Add("@FkPurchaseRequest", SqlDbType.BigInt).Value = _dtItem.Rows(i).Item("FK_TrPurchaseRequestHeader").ToString
                SqlCmd.Parameters.Add("@FkPurchasePart", SqlDbType.BigInt).Value = _dtItem.Rows(i).Item("Fk_MsPurchasePart").ToString
                SqlCmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = _dtItem.Rows(i).Item("Quantity").ToString

                If _dtItem.Rows(i).Item("NeededDate").ToString = "" Then
                    SqlCmd.Parameters.Add("@NeedDate", SqlDbType.DateTime).Value = "2000-01-01 00:00:00"
                Else
                    SqlCmd.Parameters.Add("@NeedDate", SqlDbType.DateTime).Value = _dtItem.Rows(i).Item("NeededDate").ToString
                End If
                SqlCmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = _dtItem.Rows(i).Item("Price").ToString


                If _dtItem.Rows(i).Item("DiscountItem").ToString = "" Then
                    SqlCmd.Parameters.Add("@DiscountItem", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@DiscountItem", SqlDbType.Decimal).Value = _dtItem.Rows(i).Item("DiscountItem").ToString
                End If

                If _dtItem.Rows(i).Item("ServiceFee").ToString = "" Then
                    SqlCmd.Parameters.Add("@ServiceFee", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@ServiceFee", SqlDbType.Decimal).Value = _dtItem.Rows(i).Item("ServiceFee").ToString
                End If

                If _dtItem.Rows(i).Item("OtherExpense").ToString = "" Then
                    SqlCmd.Parameters.Add("@OtherExpense", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@OtherExpense", SqlDbType.Decimal).Value = _dtItem.Rows(i).Item("OtherExpense").ToString
                End If

                SqlCmd.Parameters.Add("@SubTotal", SqlDbType.Decimal).Value = _dtItem.Rows(i).Item("SubTotal").ToString

                SqlCmd.Parameters.Add("@Asset", SqlDbType.VarChar, 20).Value = _dtItem.Rows(i).Item("Asset").ToString


                SqlCmd.Parameters.Add("@DescriptionDetail", SqlDbType.VarChar, -1).Value = _dtItem.Rows(i).Item("DescriptionDetailPR").ToString

                If _dtItem.Rows(i).Item("DiscountPercentageItem").ToString = "" Then
                    SqlCmd.Parameters.Add("@DiscountPercentageItem", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@DiscountPercentageItem", SqlDbType.Decimal).Value = _dtItem.Rows(i).Item("DiscountPercentageItem").ToString
                End If

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "PurchaseOrderDetail_Insert @FkPurchaseOrder, @FkPurchaseRequest, @FkPurchasePart, @Quantity, @NeedDate, @Price, @DiscountItem,@ServiceFee, @OtherExpense, @SubTotal,@Asset, @DescriptionDetail,@DiscountPercentageItem"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next


            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _Pk_MsPurchaseOrder
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrderTerm_Delete @FkPurchaseOrder"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()



            For i As Integer = 0 To _dtTerm.Rows.Count - 1
                SqlCmd = New SqlCommand
                With SqlCmd
                    .Transaction = SqlTransc
                    .Parameters.Add("@FkPO", SqlDbType.BigInt).Value = _Pk_MsPurchaseOrder
                    .Parameters.Add("@LevelPOTerm", SqlDbType.Int).Value = _dtTerm.Rows(i).Item(0).ToString
                    '.Parameters.Add("@DueDatePOTerm", SqlDbType.DateTime).Value = _dtTerm.Rows(i).Item(0).ToString
                    .Parameters.Add("@DescriptionPOTerm", SqlDbType.VarChar, -1).Value = _dtTerm.Rows(i).Item(1).ToString
                    .Parameters.Add("@PercentPaymentPOTerm", SqlDbType.Int).Value = _dtTerm.Rows(i).Item(2).ToString
                    .Parameters.Add("@ValuePaymentPOTerm", SqlDbType.Decimal).Value = _dtTerm.Rows(i).Item(3).ToString
                    .CommandType = CommandType.Text
                    .CommandText = "PurchaseOrderTerm_Insert @FkPO, @LevelPOTerm, @PercentPaymentPOTerm, @ValuePaymentPOTerm, @DescriptionPOTerm"
                    .Connection = SqlConn
                    .ExecuteNonQuery()
                End With
            Next

            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _Pk_MsPurchaseOrder
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrderDocument_Delete @FkPurchaseOrder"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()




            For i As Integer = 0 To _dtInventoryDocumentDetail.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_PODocument_Id", SqlDbType.BigInt).Value = _Pk_MsPurchaseOrder
                    SqlCmd.Parameters.Add("@documentNo", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("documentNo").ToString
                    SqlCmd.Parameters.Add("@fileName", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString
                    SqlCmd.Parameters.Add("@contentType", SqlDbType.VarChar).Value = String.Empty
                    SqlCmd.Parameters.Add("@isiFile", SqlDbType.Binary).Value = _dtInventoryDocumentDetail.Rows(i).Item("isiFile")
                    SqlCmd.Parameters.Add("@FileSize", SqlDbType.Int).Value = _dtInventoryDocumentDetail.Rows(i).Item("FileSize")

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "PurchaseOrderDocument_insert" &
                                            " @Fk_PODocument_Id," &
                                            " @documentNo," &
                                            " @fileName," &
                                            " @contentType," &
                                            " @isiFile," &
                                            " @FileSize"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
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

    Public Function EditPurchaseOrderIsFullApproved(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsPurchaseOrder
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrder_EditIsFullApproved @Pk"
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


    'Goods Receive

    Public Function EditGoodsReceive(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try

            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsGoodsReceive
            SqlCmd.Parameters.Add("@SJFakturGR", SqlDbType.VarChar, 100).Value = _SJFakturGR
            SqlCmd.Parameters.Add("@SenderGR", SqlDbType.VarChar, 100).Value = _SenderGR
            SqlCmd.Parameters.Add("@DescriptionGR", SqlDbType.VarChar, -1).Value = _DescriptionGR

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByGoodsReceive
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionPO

            SqlCmd.Parameters.Add("@FkWarehouse", SqlDbType.BigInt).Value = _FkWarehouseGR
            SqlCmd.Parameters.Add("@Rack", SqlDbType.BigInt).Value = Rack


            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "GoodReceive_Edit @Pk,@SJFakturGR,@SenderGR,@DescriptionGR," &
                                  " @PIC, @PICPosition, @FkWarehouse, @Rack"

            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_MsGoodsReceive = SqlDr("Result")
            End While
            SqlDr.Close()

            If _Pk_MsGoodsReceive = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkGoodsReceive", SqlDbType.BigInt).Value = _Pk_MsGoodsReceive
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "GoodReceiveDetail_Delete @FkGoodsReceive"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()


            For i As Integer = 0 To _dtItemGR.Rows.Count - 1
                'Qty = _dtItem.Rows(i).Item("Qty_GoodsReceiveDetail").ToString
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkGoodsReceive", SqlDbType.BigInt).Value = _Pk_MsGoodsReceive
                SqlCmd.Parameters.Add("@FkPurchaseRequest", SqlDbType.BigInt).Value = _dtItemGR.Rows(i).Item("FK_TrPurchaseRequestHeader").ToString
                SqlCmd.Parameters.Add("@FkPurchasePart", SqlDbType.BigInt).Value = _dtItemGR.Rows(i).Item("FK_MsPurchasePart").ToString

                SqlCmd.Parameters.Add("@QtyGR", SqlDbType.Int).Value = _dtItemGR.Rows(i).Item("QuantityGR").ToString '_Qty
                SqlCmd.Parameters.Add("@FkUOM", SqlDbType.BigInt).Value = _dtItemGR.Rows(i).Item("Fk_MsUoM").ToString

                If _dtItemGR.Rows(i).Item("isCIP").ToString = "NON CIP" Then
                    SqlCmd.Parameters.Add("@NonCIPorCIP", SqlDbType.Bit).Value = 0 '_Qty
                Else
                    SqlCmd.Parameters.Add("@NonCIPorCIP", SqlDbType.Bit).Value = 1
                End If


                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "GoodReceiveDetail_Insert @FkGoodsReceive, @FkPurchaseRequest, @FkPurchasePart, @QtyGR, @FkUOM,@NonCIPorCIP"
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
    Public Function RemoveSupplier(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PkSupplier", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBySupplier

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Supplier_Delete @PkSupplier, @PIC"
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
    'Purchase Part'

    Public Function RemovePurchasePart(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsPurchasingPart
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByPurchasePart
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchasePart_Delete @Pk, @PIC"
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

    'Purchase Request

    Public Function RemovePurchaseRequest(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsPurchaseRequest
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByPurchaseRequest
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionPR
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseRequest_Delete @Pk, @PIC, @PICPosition"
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


    'Purchase Order

    Public Function RemovePurchaseOrder(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsPurchaseOrder
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByPurchaseOrder
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionPO
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrder_Delete @Pk, @PIC, @PICPosition"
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

    'Goods Receive

    Public Function RemoveGoodsReceive(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsGoodsReceive
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByGoodsReceive
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionGR
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "GoodReceive_Delete @Pk, @PIC, @PICPosition"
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

#Region "Approval&Closed"

    'Purchase Request
    Public Function ApprovePurchaseRequest(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsPurchaseRequest
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorPR
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionPR
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarksPR
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseRequest_Approve @Pk, @PIC, @PICPosition, @ApprovalRemarks"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While
            SqlDr.Close()

            If _Pk = 0 Then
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

    Public Function PendingPurchaseRequest(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsPurchaseRequest
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorPR
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionPR
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarksPR
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseRequest_Pending @Pk, @PIC, @PICPosition, @ApprovalRemarks"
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

    Public Function RejectPurchaseRequest(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsPurchaseRequest
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorPR
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionPR
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarksPR
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseRequest_Reject @Pk, @PIC, @PICPosition, @ApprovalRemarks"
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

    Public Function ClosedPurchaseRequest(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsPurchaseRequest
            SqlCmd.Parameters.Add("@ClosingReason", SqlDbType.VarChar, -1).Value = _ClosingReasonPR
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseRequest_Close @Pk, @ClosingReason"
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

    'Purchase Order

    Public Function ApprovePurchaseOrder(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsPurchaseOrder
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorPO
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionPO
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarksPO
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrder_Approve @Pk, @PIC, @PICPosition, @ApprovalRemarks"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While
            SqlDr.Close()

            If _Pk = 0 Then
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

    Public Function PendingPurchaseOrder(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsPurchaseOrder
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorPO
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionPO
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarksPO
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrder_Pending @Pk, @PIC, @PICPosition, @ApprovalRemarks"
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

    Public Function RejectPurchaseOrder(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsPurchaseOrder
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorPO
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionPO
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarksPO
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrder_Reject @Pk, @PIC, @PICPosition, @ApprovalRemarks"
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

    Public Function CancelPurchaseOrder(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsPurchaseOrder
            SqlCmd.Parameters.Add("@CancelReason", SqlDbType.VarChar, -1).Value = _CancelReasonPO
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrder_Cancel @Pk, @CancelReason"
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

    Public Function ClosePurchaseOrder(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsPurchaseOrder
            SqlCmd.Parameters.Add("@ClosingPOReason", SqlDbType.VarChar, -1).Value = _ClosingReasonPO
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrder_Close @Pk, @ClosingPOReason"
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


    'Goods Receive

    Public Function ApproveGoodsReceive(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsGoodsReceive
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorGR
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionGR
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarksGR
            SqlCmd.Parameters.Add("@isAllReceived", SqlDbType.Bit).Value = _isAllReceived

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "GoodReceive_Approve @Pk, @PIC, @PICPosition, @ApprovalRemarks,@isAllReceived"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                Dim x = SqlDr("Result")
                If Not IsDBNull(SqlDr("Result")) Then _Pk_MsGoodsReceive = SqlDr("Result")
            End While
            SqlDr.Close()

            If _Pk_MsGoodsReceive = 0 Then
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

    Public Function PendingGoodsReceive(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsGoodsReceive
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorGR
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionGR
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarksGR
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "GoodReceive_Pending @Pk, @PIC, @PICPosition, @ApprovalRemarks"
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

    Public Function RejectGoodsReceive(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsGoodsReceive
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorGR
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionGR
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarksGR
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "GoodReceive_Reject @Pk, @PIC, @PICPosition, @ApprovalRemarks"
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
    Public Function CreateAccessTrail(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBySupplier
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateSupplier
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageSupplier
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionSupplier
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
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageSupplier
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeSupplier
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBySupplier
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateSupplier
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionSupplier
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
    Public Function CreateAccessTrailSupplier(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBySupplier
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateSupplier
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageSupplier
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionSupplier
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
    Public Function CreateActionTrailSupplier(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageSupplier
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeSupplier
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBySupplier
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateSupplier
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionSupplier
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
    Public Function RetrieveSupplierSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SupplierCode", SqlDbType.VarChar, 20).Value = _strSearch1Supplier
            SqlCmd.Parameters.Add("@SupplierName", SqlDbType.VarChar, 50).Value = _strSearch2Supplier
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermSupplier
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageSupplier
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermSupplier
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Supplier_RetrieveBySearch @SupplierCode,@SupplierName, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveSupplier(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermSupplier
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageSupplier
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermSupplier
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Supplier_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)
            If dsData.Tables(0).Rows.Count > 0 Then

            End If
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveSupplierContactPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermContact
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageContact
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermContact
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "SupplierContactPop_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)
            If dsData.Tables(0).Rows.Count > 0 Then

            End If
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveSupplierContactSearchPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ContactName", SqlDbType.VarChar, 10).Value = _strSearch1Contact
            SqlCmd.Parameters.Add("@Position", SqlDbType.VarChar, 10).Value = _strSearch2Contact
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermContact
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageContact
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermContact
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "SupplierContactPop_RetrieveBySearch @ContactName,@Position, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveSupplierXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermSupplier
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageSupplier
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermSupplier
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Supplier_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveSupplierGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermSupplier
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageSupplier
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermSupplier
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SupplierPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    'Purchase Part'

    Public Function CreateAccessTrailPurchasePart(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByPurchasePart
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDatePurchasePart
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PagePurchasePart
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionPurchasePart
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

    Public Function CreateActionTrailPurchasePart(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PagePurchasePart
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypePurchasePart
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByPurchasePart
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDatePurchasePart
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionPurchasePart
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


    'Purchase Request'

    Public Function CreateAccessTrailPurchaseRequest(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PagePurchaseRequest
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByPurchaseRequest
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDatePurchaseRequest
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionPR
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

    Public Function CreateActionTrailPurchaseRequest(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PagePurchaseRequest
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypePurchaseRequest
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByPurchaseRequest
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDatePurchaseRequest
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionPR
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



    'Purchase Order'

    Public Function CreateAccessTrailPurchaseOrder(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PagePurchaseOrder
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByPurchaseOrder
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDatePurchaseOrder
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionPO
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

    Public Function CreateActionTrailPurchaseOrder(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PagePurchaseOrder
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypePurchaseOrder
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByPurchaseOrder
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDatePurchaseOrder
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionPO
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


    'Goods Receive

    Public Function CreateAccessTrailGoodsReceive(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageGoodsReceive
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByGoodsReceive
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateGoodsReceive
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionGoodsReceive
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



    Public Function CreateActionTrailGoodsReceive(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageGoodsReceive
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeGoodsReceive
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByGoodsReceive
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateGoodsReceive
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionGoodsReceive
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
End Class

