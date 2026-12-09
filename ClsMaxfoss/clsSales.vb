Imports System.Data.SqlClient
Imports System.Configuration
Public Class clsSales
    Dim _IBSConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString()
    Dim _PkMsCustomer As Int64
    Dim _Page As String
    Dim _PageCust As String
    Dim _PkMsCustCat As Int64
    Dim _PIC As Int64
    Dim _PICByCust As Int64
    Dim _TypeCust As String
    Dim _DescriptionCust As String
    Dim _Type As String
    Dim _Description As String
    Dim _EmployeeName As String
    Dim _SearchTermCust As String
    Dim _CurrentPageCust As Integer
    Dim _ResultCust As Integer
    Dim _OrderTermCust As String
    Dim _strSearch1Cust As String
    Dim _strSearch2Cust As String
    Dim _SearchTerm As String
    Dim _CurrentPage As Integer
    Dim _Result As Integer
    Dim _Result1 As String
    Dim _OrderTerm As String
    Dim _strSearch1 As String
    Dim _strSearch2 As String
    Dim _strSearch3 As String
    Dim _CustCode As String
    Dim _FkCategory As Int64
    Dim _CategoryCust As String
    Dim _CustNPWPNo As String
    Dim _CustNPWPName As String
    Dim _CustNPWPAddress As String
    Dim _CustType As String
    Dim _CustScore As String
    Dim _CustEmail As String
    Dim _CustWebSite As String
    Dim _CustPaymentTerm As String
    Dim _PaymentType As Boolean
    Dim _CustReceivableLimit As Decimal
    Dim _CustVAT As Boolean
    Dim _CustBlackList As Boolean
    Dim _CustCatCode As String
    Dim _CustName As String
    Dim _CustCatName As String
    Dim _PICDate As DateTime
    Dim _PICDateCust As DateTime
    Dim _TermDays As Integer
    Dim _TotalDelivery As Integer
    Dim _FkCoaCust As Int64
    Dim _CoaCust As String
    Dim _CustomerContactName As String
    Dim _CustomerContactMobile As String
    Dim _Reason As String

    'Salesman'
    Dim _PkSales As Int64
    Dim _SearchTermSalesman As String
    Dim _CurrentPageSalesman As Integer
    Dim _ResultSalesman As Integer
    Dim _OrderTermSalesman As String
    Dim _strSearch1Salesman As String
    Dim _strSearch2Salesman As String
    Dim _Salesmanname As String
    Dim _SalesmanCode As String
    Dim _NikCust As String
    Dim _PrintType As String
    Dim _PICBySalesman As Int64
    Dim _PICDateSalesman As DateTime
    Dim _SearchCountSalesman As Integer
    Dim _DescriptionSalesman As String
    Dim _TypeSalesman As String
    Dim _PageSalesman As String
    Dim _SalesmanType As String
    Dim _FkEmployeeSalesman As Int64
    Dim _dtContact As DataTable
    Dim _dtAddress As DataTable
    Dim _dtOffice As DataTable
    Dim _dtDetailCust As DataTable
    Dim _FkCreatorUserCustomer As Int64

    'Sales Order 
    Dim _PkSalesOrder As Int64
    Dim _PICBySO As Int64
    Dim _PICDateSO As DateTime
    Dim _PageSO As String
    Dim _DescriptionSO As String
    Dim _TypeSO As String
    Dim _SONo As String
    Dim _SODate As DateTime
    Dim _PONO As String
    Dim _FkQuotation As Int64
    Dim _FkCustomer As Int64
    Dim _FkCurrency As Int64
    Dim _FkSalesman As Int64
    Dim _SOClosed As Boolean
    Dim _DescriptionSalesOrder As String
    Dim _DtDetail As DataTable
    Dim _PPNSO As Decimal
    Dim _PPNValueSO As Decimal
    Dim _GrandTotalSO As Decimal
    Dim _FkPlant As Int64
    Dim _TotalSO As Decimal


    Dim _strSearch4 As Int64
    Dim _strSearch5 As String
    Dim _strSearch6 As Int64
    Dim _PaymentTermSO As String
    Dim _TermDaysSO As Integer
    Dim _PICPositionSO As Int64
    Dim _CurrencySO As String
    Dim _CustomerSO As String
    Dim _SalesmanSO As String

    Dim _CreatedBySO As String
    Dim _LastApprovedBySO As String
    Dim _LastEditorDateSO As Date
    Dim _ApprovalRemarksSO As String
    Dim _ApprovalStatusSO As String


    Dim _FkPICByEditorSO As Int64
    Dim _EditorPositionSO As Int64
    Dim _ClosingReasonSO As String
    Dim _CancelReasonSO As String

    'Sales Quotation
    Dim _Pk_TrSalesQuotationHeader As Int64
    Dim _SalesQuotationCode As String
    Dim _SalesQuotationDate As DateTime
    Dim _Fk_MsCustomer As Int64
    Dim _CustomerName_SQH As String
    Dim _Fk_MsItemParent As Int64
    Dim _ProjectCode As String
    Dim _ProjectName As String
    Dim _Cavity As String
    Dim _PrintFormat As String
    Dim _DeliveryLead As String
    Dim _DeliveryLeadTime As String
    Dim _Fk_MsCustomerContact As Int64
    Dim _Fk_MsTemplateQuotation As Int64
    Dim _Fk_MsCustomerDelivery As Int64
    Dim _CustomerDeliveryAdressSQH As String
    Dim _ValidFrom As DateTime
    Dim _ValidTo As DateTime
    Dim _Description_SQH As String
    Dim _QtyPerUnit As Integer
    Dim _ProjProdUnitPerMonth As Integer
    Dim _QtyPerMonth As Integer
    Dim _MaterialLost As Decimal
    Dim _TotalMaterialCost As Decimal
    Dim _TotalPurchasePartCost As Decimal
    Dim _TotalSubTotal As Decimal
    Dim _TotalManufacturingCost As Decimal
    Dim _TotalPackingCharge As Decimal
    Dim _TotalOtherSpoilage As Decimal
    Dim _TotalAdminChargePercent As Decimal
    Dim _TotalAdminChargeValue As Decimal
    Dim _TotalProfitPercent As Decimal
    Dim _TotalProfitValue As Decimal
    Dim _TotalVtoVCost As Decimal
    Dim _TotalVtoVAdminInput As Decimal
    Dim _TotalVtoVAdminPercent As Decimal
    Dim _TotalVtoVAdminValue As Decimal
    Dim _TotalSuppliersTooling As Decimal
    Dim _TotalTransportationCharge As Decimal
    Dim _TotalPriceBeforeTax As Decimal
    Dim _TotalStateTax As Decimal
    Dim _TotalToolingDepreciation As Decimal
    Dim _TotalPlanningCost As Decimal
    Dim _TotalRounded As Decimal
    Dim _LeadTimeProduction As Decimal
    Dim _ApprovalStatus_Quotation As String
    Dim _ApprovalRemarks_Quotation As String
    Dim _ApprovalLevel_Quotation As Integer
    Dim _ApprovalPosition_Quotation As Int64
    Dim _AlternatePositionApproval_Quotation As Int64
    Dim _ApprovalDay_Quotation As Integer
    Dim _Fk_CreatorUser As Int64
    Dim _CreatorPosition As Int64
    Dim _CreatorDate As DateTime
    Dim _Fk_EditorUser As Int64
    Dim _EditorPosition As Int64
    Dim _ApprovalRemarksSQH As String
    Dim _LastEditorDate As Int64
    Dim _isCreatedNextProcess As Int64
    Dim _isActive As Int64

    Dim _CustCodeSQH As String
    Dim _CustNameSQH As String
    Dim _PrintformatSQH As String
    Dim _PaymentTermSQH As String
    Dim _TermDaysSQH As Int64
    Dim _ItemParentCodeSQH As String
    Dim _ItemParentNameSQH As String
    Dim _PartNumberSQH As String
    Dim _WeightSQH As Decimal
    Dim _DensitySQH As Int64
    Dim _VolumeSQH As Decimal
    Dim _ContactNameSQH As String
    Dim _TemplateQuotationCodeSQH As String
    Dim _AddressSQH As String
    Dim _CreatorUserSQH As String
    Dim _EditorUserSQH As String

    Dim _gridCurrencyColumn As DataTable
    Dim _gridMaterialColumn As DataTable
    Dim _gridPurchasePartColumn As DataTable
    Dim _gridManufacturingColumn As DataTable
    Dim _gridTSColumn As DataTable
    Dim _gridTMColumn As DataTable

    Dim _SearchTermQuotation As String
    Dim _CurrentPageQuotation As Integer
    Dim _OrderTermQuotation As String


    'Dim _PkQuotation As Int64
    'Dim _QuotationCode As String
    'Dim _QuotationDate As DateTime
    'Dim _FkCustomerSQ As Int64
    'Dim _FkItemSQ As Int64
    'Dim _FkTemplateSQ As Int64
    'Dim _Density As Decimal
    'Dim _Weight As Decimal
    'Dim _ProjectCode As String
    'Dim _ProjectName As String
    'Dim _VolumeMonth As Decimal
    'Dim _USDCurrency As Decimal
    'Dim _MachineCostHour As Decimal
    'Dim _MaterialLoss As Decimal
    'Dim _Profit As Decimal
    'Dim _DescriptionSQ As String
    'Dim _PrintFormat As String
    'Dim _FkMsCustomerDelivery As Int64
    'Dim _FkMsCustomerContact As Int64
    'Dim _PaymentTerm As String
    'Dim _DeliveryLead As Integer
    'Dim _DeliveryLeadTime As String
    'Dim _TotalMaterial As Decimal
    'Dim _TotalMaterialAllowed As Boolean
    'Dim _TotalProcess As Decimal
    'Dim _TotalProcessAllowed As Boolean
    'Dim _TotalPurchaseParts As Decimal
    'Dim _TotalPurchasePartsAllowed As Boolean
    'Dim _SubtotalSQ As Decimal
    'Dim _TotalProfit As Decimal
    'Dim _TotalPacking As Decimal
    'Dim _TotalOther As Decimal
    'Dim _PriceBeforeTooling As Decimal
    'Dim _TotalTooling As Decimal
    'Dim _PriceBeforeTax As Decimal
    'Dim _Tax As Decimal
    'Dim _TotalQuotation As Decimal
    'Dim _ValidFrom As DateTime
    'Dim _ValidTo As DateTime
    'Dim _MachineType As String
    'Dim _CavityNo As String

    Dim _PICByQuotation As Int64
    Dim _PICDateQuotation As DateTime
    Dim _PageQuotation As String
    Dim _TypeQuotation As String


    'Dim _ResultQuotation As Integer

    Dim _strSearch1Quotation As String
    'Dim _strSearch2Quotation As String
    'Dim _strSearch3Quotation As Int64
    'Dim _strSearch4Quotation As Int64
    'Dim _strSearch5Quotation As String
    'Dim _strSearch6Quotation As Int64

    'Dim _CreatedBySQ As String
    'Dim _LastApprovedBySQ As String
    'Dim _LastEditorDateSQ As Date
    'Dim _ApprovalRemarksSQ As String
    'Dim _ApprovalStatusSQ As String


    Dim _PICPositionSQ As Int64
    'Dim _FkPICByEditorSQ As Int64
    'Dim _EditorPositionSQ As Int64


    'Dim _ResultQuotationAuto As String
    'Dim _Fk_CreatorUserQuotation As Int64
    'Dim _FkSupplierSQ As Int64
    'Dim _SJFakturSQ As String
    'Dim _dtMaterialSQ As DataTable
    'Dim _dtOtherSQ As DataTable
    'Dim _dtPartSQ As DataTable
    'Dim _dtProcessesSQ As DataTable
    'Dim _dtToolingSQ As DataTable

    'Dim _DescriptionQuotation As String
    'Dim _CustomerContactSQ As String
    'Dim _CustomerDeliverySQ As String
    'Dim _Fk_CustomerDelivery As Int64

    'Dim _TemplateQuotationName As String
    'Dim _PartNoSQ As String
    'Dim _ItemNameSQ As String
    'Dim _ItemCodeSQ As String
    'Dim _CustNameSQ As String
    'Dim _CustCodeSQ As String

    'Dim _SearchCustomerQuotationPop As String
    'Dim _CurrentPageCustomerQuotationPop As Integer
    'Dim _OrderTermCustomerQuotationPop As String



#Region "Property"
    'Quotation
    Public Property PICPositionSQ() As Int64
        Get
            PICPositionSQ = _PICPositionSQ
        End Get
        Set(ByVal value As Int64)
            _PICPositionSQ = value
        End Set
    End Property

    Public Property TypeQuotation() As String
        Get
            TypeQuotation = _TypeQuotation
        End Get
        Set(ByVal value As String)
            _TypeQuotation = value
        End Set
    End Property

    Public Property PageQuotation() As String
        Get
            PageQuotation = _PageQuotation
        End Get
        Set(ByVal value As String)
            _PageQuotation = value
        End Set
    End Property

    Public Property PICDateQuotation() As DateTime
        Get
            PICDateQuotation = _PICDateQuotation
        End Get
        Set(ByVal value As DateTime)
            _PICDateQuotation = value
        End Set
    End Property

    Public Property PICByQuotation() As Int64
        Get
            PICByQuotation = _PICByQuotation
        End Get
        Set(ByVal value As Int64)
            _PICByQuotation = value
        End Set
    End Property

    Public Property Pk_TrSalesQuotationHeader() As Int64
        Get
            Pk_TrSalesQuotationHeader = _Pk_TrSalesQuotationHeader
        End Get
        Set(ByVal value As Int64)
            _Pk_TrSalesQuotationHeader = value
        End Set
    End Property

    Public Property SalesQuotationCode() As String
        Get
            SalesQuotationCode = _SalesQuotationCode
        End Get
        Set(ByVal value As String)
            _SalesQuotationCode = value
        End Set
    End Property

    Public Property SalesQuotationDate() As DateTime
        Get
            SalesQuotationDate = _SalesQuotationDate
        End Get
        Set(ByVal value As DateTime)
            _SalesQuotationDate = value
        End Set
    End Property

    Public Property Fk_MsCustomer() As Int64
        Get
            Fk_MsCustomer = _Fk_MsCustomer
        End Get
        Set(ByVal value As Int64)
            _Fk_MsCustomer = value
        End Set
    End Property

    Public Property CustomerName_SQH() As String
        Get
            CustomerName_SQH = _CustomerName_SQH
        End Get
        Set(ByVal value As String)
            _CustomerName_SQH = value
        End Set
    End Property

    Public Property Fk_MsItemParent() As Int64
        Get
            Fk_MsItemParent = _Fk_MsItemParent
        End Get
        Set(ByVal value As Int64)
            _Fk_MsItemParent = value
        End Set
    End Property

    Public Property ProjectCode() As String
        Get
            ProjectCode = _ProjectCode
        End Get
        Set(ByVal value As String)
            _ProjectCode = value
        End Set
    End Property

    Public Property ProjectName() As String
        Get
            ProjectName = _ProjectName
        End Get
        Set(ByVal value As String)
            _ProjectName = value
        End Set
    End Property

    Public Property Cavity() As String
        Get
            Cavity = _Cavity
        End Get
        Set(ByVal value As String)
            _Cavity = value
        End Set
    End Property

    Public Property PrintFormat() As String
        Get
            PrintFormat = _PrintFormat
        End Get
        Set(ByVal value As String)
            _PrintFormat = value
        End Set
    End Property

    Public Property DeliveryLead() As String
        Get
            DeliveryLead = _DeliveryLead
        End Get
        Set(ByVal value As String)
            _DeliveryLead = value
        End Set
    End Property

    Public Property strSearch1Quotation() As String
        Get
            strSearch1Quotation = _strSearch1Quotation
        End Get
        Set(ByVal value As String)
            _strSearch1Quotation = value
        End Set
    End Property

    Public Property DeliveryLeadTime() As String
        Get
            DeliveryLeadTime = _DeliveryLeadTime
        End Get
        Set(ByVal value As String)
            _DeliveryLeadTime = value
        End Set
    End Property

    Public Property Fk_MsCustomerContact() As Int64
        Get
            Fk_MsCustomerContact = _Fk_MsCustomerContact
        End Get
        Set(ByVal value As Int64)
            _Fk_MsCustomerContact = value
        End Set
    End Property

    Public Property Fk_MsTemplateQuotation() As Int64
        Get
            Fk_MsTemplateQuotation = _Fk_MsTemplateQuotation
        End Get
        Set(ByVal value As Int64)
            _Fk_MsTemplateQuotation = value
        End Set
    End Property

    Public Property Fk_MsCustomerDelivery() As Int64
        Get
            Fk_MsCustomerDelivery = _Fk_MsCustomerDelivery
        End Get
        Set(ByVal value As Int64)
            _Fk_MsCustomerDelivery = value
        End Set
    End Property

    Public Property CustomerDeliveryAdressSQH() As String
        Get
            CustomerDeliveryAdressSQH = _CustomerDeliveryAdressSQH
        End Get
        Set(ByVal value As String)
            _CustomerDeliveryAdressSQH = value
        End Set
    End Property

    Public Property ValidFrom() As DateTime
        Get
            ValidFrom = _ValidFrom
        End Get
        Set(ByVal value As DateTime)
            _ValidFrom = value
        End Set
    End Property

    Public Property ValidTo() As DateTime
        Get
            ValidTo = _ValidTo
        End Get
        Set(ByVal value As DateTime)
            _ValidTo = value
        End Set
    End Property

    Public Property Description_SQH() As String
        Get
            Description_SQH = _Description_SQH
        End Get
        Set(ByVal value As String)
            _Description_SQH = value
        End Set
    End Property

    Public Property QtyPerUnit() As Integer
        Get
            QtyPerUnit = _QtyPerUnit
        End Get
        Set(ByVal value As Integer)
            _QtyPerUnit = value
        End Set
    End Property

    Public Property ProjProdUnitPerMonth() As Integer
        Get
            ProjProdUnitPerMonth = _ProjProdUnitPerMonth
        End Get
        Set(ByVal value As Integer)
            _ProjProdUnitPerMonth = value
        End Set
    End Property

    Public Property QtyPerMonth() As Integer
        Get
            QtyPerMonth = _QtyPerMonth
        End Get
        Set(ByVal value As Integer)
            _QtyPerMonth = value
        End Set
    End Property

    Public Property MaterialLost() As Decimal
        Get
            MaterialLost = _MaterialLost
        End Get
        Set(ByVal value As Decimal)
            _MaterialLost = value
        End Set
    End Property

    Public Property TotalMaterialCost() As Decimal
        Get
            TotalMaterialCost = _TotalMaterialCost
        End Get
        Set(ByVal value As Decimal)
            _TotalMaterialCost = value
        End Set
    End Property

    Public Property TotalPurchasePartCost() As Decimal
        Get
            TotalPurchasePartCost = _TotalPurchasePartCost
        End Get
        Set(ByVal value As Decimal)
            _TotalPurchasePartCost = value
        End Set
    End Property

    Public Property TotalManufacturingCost() As Decimal
        Get
            TotalManufacturingCost = _TotalManufacturingCost
        End Get
        Set(ByVal value As Decimal)
            _TotalManufacturingCost = value
        End Set
    End Property

    Public Property TotalSubTotal() As Decimal
        Get
            TotalSubTotal = _TotalSubTotal
        End Get
        Set(ByVal value As Decimal)
            _TotalSubTotal = value
        End Set
    End Property

    Public Property TotalPackingCharge() As Decimal
        Get
            TotalPackingCharge = _TotalPackingCharge
        End Get
        Set(ByVal value As Decimal)
            _TotalPackingCharge = value
        End Set
    End Property

    Public Property TotalOtherSpoilage() As Decimal
        Get
            TotalOtherSpoilage = _TotalOtherSpoilage
        End Get
        Set(ByVal value As Decimal)
            _TotalOtherSpoilage = value
        End Set
    End Property

    Public Property TotalAdminChargePercent() As Decimal
        Get
            TotalAdminChargePercent = _TotalAdminChargePercent
        End Get
        Set(ByVal value As Decimal)
            _TotalAdminChargePercent = value
        End Set
    End Property

    Public Property TotalAdminChargeValue() As Decimal
        Get
            TotalAdminChargeValue = _TotalAdminChargeValue
        End Get
        Set(ByVal value As Decimal)
            _TotalAdminChargeValue = value
        End Set
    End Property

    Public Property TotalProfitPercent() As Decimal
        Get
            TotalProfitPercent = _TotalProfitPercent
        End Get
        Set(ByVal value As Decimal)
            _TotalProfitPercent = value
        End Set
    End Property

    Public Property TotalProfitValue() As Decimal
        Get
            TotalProfitValue = _TotalProfitValue
        End Get
        Set(ByVal value As Decimal)
            _TotalProfitValue = value
        End Set
    End Property

    Public Property TotalVtoVCost() As Decimal
        Get
            TotalVtoVCost = _TotalVtoVCost
        End Get
        Set(ByVal value As Decimal)
            _TotalVtoVCost = value
        End Set
    End Property

    Public Property TotalVtoVAdminInput() As Decimal
        Get
            TotalVtoVAdminInput = _TotalVtoVAdminInput
        End Get
        Set(ByVal value As Decimal)
            _TotalVtoVAdminInput = value
        End Set
    End Property

    Public Property TotalVtoVAdminPercent() As Decimal
        Get
            TotalVtoVAdminPercent = _TotalVtoVAdminPercent
        End Get
        Set(ByVal value As Decimal)
            _TotalVtoVAdminPercent = value
        End Set
    End Property

    Public Property TotalVtoVAdminValue() As Decimal
        Get
            TotalVtoVAdminValue = _TotalVtoVAdminValue
        End Get
        Set(ByVal value As Decimal)
            _TotalVtoVAdminValue = value
        End Set
    End Property

    Public Property TotalSuppliersTooling() As Decimal
        Get
            TotalSuppliersTooling = _TotalSuppliersTooling
        End Get
        Set(ByVal value As Decimal)
            _TotalSuppliersTooling = value
        End Set
    End Property

    Public Property TotalTransportationCharge() As Decimal
        Get
            TotalTransportationCharge = _TotalTransportationCharge
        End Get
        Set(ByVal value As Decimal)
            _TotalTransportationCharge = value
        End Set
    End Property

    Public Property TotalPriceBeforeTax() As Decimal
        Get
            TotalPriceBeforeTax = _TotalPriceBeforeTax
        End Get
        Set(ByVal value As Decimal)
            _TotalPriceBeforeTax = value
        End Set
    End Property

    Public Property TotalStateTax() As Decimal
        Get
            TotalStateTax = _TotalStateTax
        End Get
        Set(ByVal value As Decimal)
            _TotalStateTax = value
        End Set
    End Property

    Public Property TotalToolingDepreciation() As Decimal
        Get
            TotalToolingDepreciation = _TotalToolingDepreciation
        End Get
        Set(ByVal value As Decimal)
            _TotalToolingDepreciation = value
        End Set
    End Property


    Public Property TotalPlanningCost() As Decimal
        Get
            TotalPlanningCost = _TotalPlanningCost
        End Get
        Set(ByVal value As Decimal)
            _TotalPlanningCost = value
        End Set
    End Property

    Public Property TotalRounded() As Decimal
        Get
            TotalRounded = _TotalRounded
        End Get
        Set(ByVal value As Decimal)
            _TotalRounded = value
        End Set
    End Property

    Public Property LeadTimeProduction() As Decimal
        Get
            LeadTimeProduction = _LeadTimeProduction
        End Get
        Set(ByVal value As Decimal)
            _LeadTimeProduction = value
        End Set
    End Property

    Public Property Fk_CreatorUser() As Int64
        Get
            Fk_CreatorUser = _Fk_CreatorUser
        End Get
        Set(ByVal value As Int64)
            _Fk_CreatorUser = value
        End Set
    End Property

    Public Property CreatorPosition() As Int64
        Get
            CreatorPosition = _CreatorPosition
        End Get
        Set(ByVal value As Int64)
            _CreatorPosition = value
        End Set
    End Property

    Public Property EditorPosition() As Int64
        Get
            EditorPosition = _EditorPosition
        End Get
        Set(ByVal value As Int64)
            _EditorPosition = value
        End Set
    End Property

    Public Property Fk_EditorUser() As Int64
        Get
            Fk_EditorUser = _Fk_EditorUser
        End Get
        Set(ByVal value As Int64)
            _Fk_EditorUser = value
        End Set
    End Property

    Public Property ApprovalRemarksSQH() As String
        Get
            ApprovalRemarksSQH = _ApprovalRemarksSQH
        End Get
        Set(ByVal value As String)
            _ApprovalRemarksSQH = value
        End Set
    End Property

    Public Property CreatorDate() As DateTime
        Get
            CreatorDate = _CreatorDate
        End Get
        Set(ByVal value As DateTime)
            _CreatorDate = value
        End Set
    End Property

    Public Property gridCurrencyColumn() As DataTable
        Get
            gridCurrencyColumn = _gridCurrencyColumn
        End Get
        Set(ByVal value As DataTable)
            _gridCurrencyColumn = value
        End Set
    End Property

    Public Property gridMaterialColumn() As DataTable
        Get
            gridMaterialColumn = _gridMaterialColumn
        End Get
        Set(ByVal value As DataTable)
            _gridMaterialColumn = value
        End Set
    End Property

    Public Property gridPurchasePartColumn() As DataTable
        Get
            gridPurchasePartColumn = _gridPurchasePartColumn
        End Get
        Set(ByVal value As DataTable)
            _gridPurchasePartColumn = value
        End Set
    End Property

    Public Property gridManufacturingColumn() As DataTable
        Get
            gridManufacturingColumn = _gridManufacturingColumn
        End Get
        Set(ByVal value As DataTable)
            _gridManufacturingColumn = value
        End Set
    End Property

    Public Property gridTSColumn() As DataTable
        Get
            gridTSColumn = _gridTSColumn
        End Get
        Set(ByVal value As DataTable)
            _gridTSColumn = value
        End Set
    End Property

    Public Property gridTMColumn() As DataTable
        Get
            gridTMColumn = _gridTMColumn
        End Get
        Set(ByVal value As DataTable)
            _gridTMColumn = value
        End Set
    End Property

    Public Property SearchTermQuotation() As String
        Get
            SearchTermQuotation = _SearchTermQuotation
        End Get
        Set(ByVal value As String)
            _SearchTermQuotation = value
        End Set
    End Property

    Public Property CurrentPageQuotation() As Integer
        Get
            CurrentPageQuotation = _CurrentPageQuotation
        End Get
        Set(ByVal value As Integer)
            _CurrentPageQuotation = value
        End Set
    End Property

    Public Property OrderTermQuotation() As String
        Get
            OrderTermQuotation = _OrderTermQuotation
        End Get
        Set(ByVal value As String)
            _OrderTermQuotation = value
        End Set
    End Property

    Public Property CustCodeSQH() As String
        Get
            CustCodeSQH = _CustCodeSQH
        End Get
        Set(ByVal value As String)
            _CustCodeSQH = value
        End Set
    End Property
    Public Property CustNameSQH() As String
        Get
            CustNameSQH = _CustNameSQH
        End Get
        Set(ByVal value As String)
            _CustNameSQH = value
        End Set
    End Property
    Public Property PrintformatSQH() As String
        Get
            PrintformatSQH = _PrintformatSQH
        End Get
        Set(ByVal value As String)
            _PrintformatSQH = value
        End Set
    End Property
    Public Property PaymentTermSQH() As String
        Get
            PaymentTermSQH = _PaymentTermSQH
        End Get
        Set(ByVal value As String)
            _PaymentTermSQH = value
        End Set
    End Property
    Public Property TermDaysSQH() As Int64
        Get
            TermDaysSQH = _TermDaysSQH
        End Get
        Set(ByVal value As Int64)
            _TermDaysSQH = value
        End Set
    End Property
    Public Property ItemParentCodeSQH() As String
        Get
            ItemParentCodeSQH = _ItemParentCodeSQH
        End Get
        Set(ByVal value As String)
            _ItemParentCodeSQH = value
        End Set
    End Property
    Public Property ItemParentNameSQH() As String
        Get
            ItemParentNameSQH = _ItemParentNameSQH
        End Get
        Set(ByVal value As String)
            _ItemParentNameSQH = value
        End Set
    End Property
    Public Property PartNumberSQH() As String
        Get
            PartNumberSQH = _PartNumberSQH
        End Get
        Set(ByVal value As String)
            _PartNumberSQH = value
        End Set
    End Property
    Public Property WeightSQH() As Decimal
        Get
            WeightSQH = _WeightSQH
        End Get
        Set(ByVal value As Decimal)
            _WeightSQH = value
        End Set
    End Property
    Public Property DensitySQH() As Int64
        Get
            DensitySQH = _DensitySQH
        End Get
        Set(ByVal value As Int64)
            _DensitySQH = value
        End Set
    End Property
    Public Property VolumeSQH() As Decimal
        Get
            VolumeSQH = _VolumeSQH
        End Get
        Set(ByVal value As Decimal)
            _VolumeSQH = value
        End Set
    End Property
    Public Property ContactNameSQH() As String
        Get
            ContactNameSQH = _ContactNameSQH
        End Get
        Set(ByVal value As String)
            _ContactNameSQH = value
        End Set
    End Property
    Public Property TemplateQuotationCodeSQH() As String
        Get
            TemplateQuotationCodeSQH = _TemplateQuotationCodeSQH
        End Get
        Set(ByVal value As String)
            _TemplateQuotationCodeSQH = value
        End Set
    End Property
    Public Property AddressSQH() As String
        Get
            AddressSQH = _AddressSQH
        End Get
        Set(ByVal value As String)
            _AddressSQH = value
        End Set
    End Property
    Public Property CreatorUserSQH() As String
        Get
            CreatorUserSQH = _CreatorUserSQH
        End Get
        Set(ByVal value As String)
            _CreatorUserSQH = value
        End Set
    End Property
    Public Property EditorUserSQH() As String
        Get
            EditorUserSQH = _EditorUserSQH
        End Get
        Set(ByVal value As String)
            _EditorUserSQH = value
        End Set
    End Property


    'Sales Order
    Public Property ClosingReasonSO() As String
        Get
            ClosingReasonSO = _ClosingReasonSO
        End Get
        Set(ByVal value As String)
            _ClosingReasonSO = value
        End Set
    End Property

    Public Property CancelReasonSO() As String
        Get
            CancelReasonSO = _CancelReasonSO
        End Get
        Set(ByVal value As String)
            _CancelReasonSO = value
        End Set
    End Property


    Public Property strSearch4() As Int64
        Get
            strSearch4 = _strSearch4
        End Get
        Set(ByVal value As Int64)
            _strSearch4 = value
        End Set
    End Property


    Public Property strSearch5() As String
        Get
            strSearch5 = _strSearch5
        End Get
        Set(ByVal value As String)
            _strSearch5 = value
        End Set
    End Property

    Public Property strSearch6() As Int64
        Get
            strSearch6 = _strSearch6
        End Get
        Set(ByVal value As Int64)
            _strSearch6 = value
        End Set
    End Property

    Public Property PaymentTermSO() As String
        Get
            PaymentTermSO = _PaymentTermSO
        End Get
        Set(ByVal value As String)
            _PaymentTermSO = value
        End Set
    End Property
    Public Property PICPositionSO() As Int64
        Get
            PICPositionSO = _PICPositionSO
        End Get
        Set(ByVal value As Int64)
            _PICPositionSO = value
        End Set
    End Property

    Public Property CurrencySO() As String
        Get
            CurrencySO = _CurrencySO
        End Get
        Set(ByVal value As String)
            _CurrencySO = value
        End Set
    End Property
    Public Property SalesmanSO() As String
        Get
            SalesmanSO = _SalesmanSO
        End Get
        Set(ByVal value As String)
            _SalesmanSO = value
        End Set
    End Property
    Public Property CreatedBySO() As String
        Get
            CreatedBySO = _CreatedBySO
        End Get
        Set(ByVal value As String)
            _CreatedBySO = value
        End Set
    End Property

    Public Property LastApprovedBySO() As String
        Get
            LastApprovedBySO = _LastApprovedBySO
        End Get
        Set(ByVal value As String)
            _LastApprovedBySO = value
        End Set
    End Property

    Public Property LastEditorDateSO() As Date
        Get
            LastEditorDateSO = _LastEditorDateSO
        End Get
        Set(ByVal value As Date)
            _LastEditorDateSO = value
        End Set
    End Property

    Public Property ApprovalRemarksSO() As String
        Get
            ApprovalRemarksSO = _ApprovalRemarksSO
        End Get
        Set(ByVal value As String)
            _ApprovalRemarksSO = value
        End Set
    End Property
    Public Property ApprovalStatusSO() As String
        Get
            ApprovalStatusSO = _ApprovalStatusSO
        End Get
        Set(ByVal value As String)
            _ApprovalStatusSO = value
        End Set
    End Property

    Public Property FkPICByEditorSO() As Int64
        Get
            FkPICByEditorSO = _FkPICByEditorSO
        End Get
        Set(ByVal value As Int64)
            _FkPICByEditorSO = value
        End Set
    End Property

    Public Property EditorPositionSO() As Int64
        Get
            EditorPositionSO = _EditorPositionSO
        End Get
        Set(ByVal value As Int64)
            _EditorPositionSO = value
        End Set
    End Property

    Public Property CustomerSO() As String
        Get
            CustomerSO = _CustomerSO
        End Get
        Set(ByVal value As String)
            _CustomerSO = value
        End Set
    End Property

    Public Property TermDaysSO() As Integer
        Get
            TermDaysSO = _TermDaysSO
        End Get
        Set(ByVal value As Integer)
            _TermDaysSO = value
        End Set
    End Property
    Public Property TotalDelivery() As Integer
        Get
            TotalDelivery = _TotalDelivery
        End Get
        Set(ByVal value As Integer)
            _TotalDelivery = value
        End Set
    End Property

    Public Property SONo() As String
        Get
            SONo = _SONo
        End Get
        Set(ByVal value As String)
            _SONo = value
        End Set
    End Property
    Public Property SODate() As DateTime
        Get
            SODate = _SODate
        End Get
        Set(ByVal value As DateTime)
            _SODate = value
        End Set
    End Property
    Public Property PONo() As String
        Get
            PONo = _PONO
        End Get
        Set(ByVal value As String)
            _PONO = value
        End Set
    End Property
    Public Property PkSalesOrder() As Int64
        Get
            PkSalesOrder = _PkSalesOrder
        End Get
        Set(ByVal value As Int64)
            _PkSalesOrder = value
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
    Public Property FkQuotation() As Int64
        Get
            FkQuotation = _FkQuotation
        End Get
        Set(ByVal value As Int64)
            _FkQuotation = value
        End Set
    End Property
    Public Property FkCustomer() As Int64
        Get
            FkCustomer = _FkCustomer
        End Get
        Set(ByVal value As Int64)
            _FkCustomer = value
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
    Public Property FkSalesman() As Int64
        Get
            FkSalesman = _FkSalesman
        End Get
        Set(ByVal value As Int64)
            _FkSalesman = value
        End Set
    End Property

    Public Property SOClosed() As Boolean
        Get
            SOClosed = _SOClosed
        End Get
        Set(ByVal value As Boolean)
            _SOClosed = value
        End Set
    End Property

    Public Property DescriptionSalesOrder() As String
        Get
            DescriptionSalesOrder = _DescriptionSalesOrder
        End Get
        Set(ByVal value As String)
            _DescriptionSalesOrder = value
        End Set
    End Property
    Public Property DtDetail() As DataTable
        Get
            DtDetail = _DtDetail
        End Get
        Set(ByVal value As DataTable)
            _DtDetail = value
        End Set
    End Property

    Public Property PPNSO() As Decimal
        Get
            PPNSO = _PPNSO
        End Get
        Set(ByVal value As Decimal)
            _PPNSO = value
        End Set
    End Property
    Public Property TotalSO() As Decimal
        Get
            TotalSO = _TotalSO
        End Get
        Set(ByVal value As Decimal)
            _TotalSO = value
        End Set
    End Property
    Public Property PPNValueSO() As Decimal
        Get
            PPNValueSO = _PPNValueSO
        End Get
        Set(ByVal value As Decimal)
            _PPNValueSO = value
        End Set
    End Property
    Public Property GrandTotalSO() As Decimal
        Get
            GrandTotalSO = _GrandTotalSO
        End Get
        Set(ByVal value As Decimal)
            _GrandTotalSO = value
        End Set
    End Property

    Public Property PICBySO() As Int64
        Get
            PICBySO = _PICBySO
        End Get
        Set(ByVal value As Int64)
            _PICBySO = value
        End Set
    End Property
    Public Property PICDateSO() As DateTime
        Get
            PICDateSO = _PICDateSO
        End Get
        Set(ByVal value As DateTime)
            _PICDateSO = value
        End Set
    End Property
    Public Property TypeSO() As String
        Get
            TypeSO = _TypeSO
        End Get
        Set(ByVal value As String)
            _TypeSO = value
        End Set
    End Property

    Public Property DescriptionSO() As String
        Get
            DescriptionSO = _DescriptionSO
        End Get
        Set(ByVal value As String)
            _DescriptionSO = value
        End Set
    End Property
    Public Property PageSO() As String
        Get
            PageSO = _PageSO
        End Get
        Set(ByVal value As String)
            _PageSO = value
        End Set
    End Property

    'Customer'

    Public Property EmployeeName As String
        Get
            EmployeeName = _EmployeeName
        End Get
        Set(ByVal value As String)
            _EmployeeName = value
        End Set
    End Property

    Public Property TypeCust As String
        Get
            TypeCust = _TypeCust
        End Get
        Set(ByVal value As String)
            _TypeCust = value
        End Set
    End Property

    Public Property PageCust As String
        Get
            PageCust = _PageCust
        End Get
        Set(ByVal value As String)
            _PageCust = value
        End Set
    End Property

    Public Property SearchTermSalesman() As String
        Get
            SearchTermSalesman = _SearchTermSalesman
        End Get
        Set(ByVal value As String)
            _SearchTermSalesman = value
        End Set
    End Property

    Public Property CurrentPageSalesman() As Integer
        Get
            CurrentPageSalesman = _CurrentPageSalesman
        End Get
        Set(ByVal value As Integer)
            _CurrentPageSalesman = value
        End Set
    End Property

    Public ReadOnly Property ResultSalesman() As Integer
        Get
            ResultSalesman = _ResultSalesman
        End Get
    End Property

    Public Property OrderTermSalesman() As String
        Get
            OrderTermSalesman = _OrderTermSalesman
        End Get
        Set(ByVal value As String)
            _OrderTermSalesman = value
        End Set
    End Property
    Public Property strSearch1Salesman() As String
        Get
            strSearch1Salesman = _strSearch1Salesman
        End Get
        Set(ByVal value As String)
            _strSearch1Salesman = value
        End Set
    End Property

    Public Property strSearch2Salesman() As String
        Get
            strSearch2Salesman = _strSearch2Salesman
        End Get
        Set(ByVal value As String)
            _strSearch2Salesman = value
        End Set
    End Property
    Public Property PICBySalesman() As Int64
        Get
            PICBySalesman = _PICBySalesman
        End Get
        Set(ByVal value As Int64)
            _PICBySalesman = value
        End Set
    End Property
    Public Property FkCreatorUserCustomer() As Int64
        Get
            FkCreatorUserCustomer = _FkCreatorUserCustomer
        End Get
        Set(ByVal value As Int64)
            _FkCreatorUserCustomer = value
        End Set
    End Property
    Public Property PICDateSalesman() As DateTime
        Get
            PICDateSalesman = _PICDateSalesman
        End Get
        Set(ByVal value As DateTime)
            _PICDateSalesman = value
        End Set
    End Property
    Public Property DescriptionSalesman() As String
        Get
            DescriptionSalesman = _DescriptionSalesman
        End Get
        Set(ByVal value As String)
            _DescriptionSalesman = value
        End Set
    End Property
    Public Property PageSalesman() As String
        Get
            PageSalesman = _PageSalesman
        End Get
        Set(ByVal value As String)
            _PageSalesman = value
        End Set
    End Property
    Public Property SalesmanCode() As String
        Get
            SalesmanCode = _SalesmanCode
        End Get
        Set(ByVal value As String)
            _SalesmanCode = value
        End Set
    End Property
    Public Property SalesmanName() As String
        Get
            SalesmanName = _Salesmanname
        End Get
        Set(ByVal value As String)
            _Salesmanname = value
        End Set
    End Property

    Public Property FkEmployeeSalesman() As Int64
        Get
            FkEmployeeSalesman = _FkEmployeeSalesman
        End Get
        Set(ByVal value As Int64)
            _FkEmployeeSalesman = value
        End Set
    End Property
    Public Property TypeSalesman() As String
        Get
            TypeSalesman = _TypeSalesman
        End Get
        Set(ByVal value As String)
            _TypeSalesman = value
        End Set
    End Property
    Public Property PkSales() As Int64
        Get
            PkSales = _PkSales
        End Get
        Set(ByVal value As Int64)
            _PkSales = value
        End Set
    End Property
    Public Property SalesmanType() As String
        Get
            SalesmanType = _SalesmanType
        End Get
        Set(ByVal value As String)
            _SalesmanType = value
        End Set
    End Property

    Public Property Page As String
        Get
            Page = _Page
        End Get
        Set(ByVal value As String)
            _Page = value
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

    Public Property PKMsCustomer As Integer
        Get
            PKMsCustomer = _PkMsCustomer
        End Get
        Set(ByVal value As Integer)
            _PkMsCustomer = value
        End Set
    End Property
    Public Property PKMsCustCat As Integer
        Get
            PKMsCustCat = _PkMsCustCat
        End Get
        Set(ByVal value As Integer)
            _PkMsCustCat = value
        End Set
    End Property

    Public Property CustCode() As String
        Get
            CustCode = _CustCode
        End Get
        Set(ByVal value As String)
            _CustCode = value
        End Set
    End Property
    Public Property CategoryCust() As String
        Get
            CategoryCust = _CategoryCust
        End Get
        Set(ByVal value As String)
            _CategoryCust = value
        End Set
    End Property
    Public Property CoaCust() As String
        Get
            CoaCust = _CoaCust
        End Get
        Set(ByVal value As String)
            _CoaCust = value
        End Set
    End Property
    Public Property NikCust() As String
        Get
            NikCust = _NikCust
        End Get
        Set(ByVal value As String)
            _NikCust = value
        End Set
    End Property
    Public Property PrintType() As String
        Get
            PrintType = _PrintType
        End Get
        Set(ByVal value As String)
            _PrintType = value
        End Set
    End Property
    Public Property FkCategory() As Int64
        Get
            FkCategory = _FkCategory
        End Get
        Set(ByVal value As Int64)
            _FkCategory = value
        End Set
    End Property
    Public Property FkCoaCust() As Int64
        Get
            FkCoaCust = _FkCoaCust
        End Get
        Set(ByVal value As Int64)
            _FkCoaCust = value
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
    Public Property dtDetailCust() As DataTable
        Get
            dtDetailCust = _dtDetailCust
        End Get
        Set(ByVal value As DataTable)
            _dtDetailCust = value
        End Set
    End Property
    Public Property dtAddress() As DataTable
        Get
            dtAddress = _dtAddress
        End Get
        Set(ByVal value As DataTable)
            _dtAddress = value
        End Set
    End Property
    Public Property dtOffice() As DataTable
        Get
            dtOffice = _dtOffice
        End Get
        Set(ByVal value As DataTable)
            _dtOffice = value
        End Set
    End Property
    Public Property CustNPWPNo() As String
        Get
            CustNPWPNo = _CustNPWPNo
        End Get
        Set(ByVal value As String)
            _CustNPWPNo = value
        End Set
    End Property
    Public Property CustNPWPName() As String
        Get
            CustNPWPName = _CustNPWPName
        End Get
        Set(ByVal value As String)
            _CustNPWPName = value
        End Set
    End Property
    Public Property CustNPWPAddress() As String
        Get
            CustNPWPAddress = _CustNPWPAddress
        End Get
        Set(ByVal value As String)
            _CustNPWPAddress = value
        End Set
    End Property
    Public Property CustType() As String
        Get
            CustType = _CustType
        End Get
        Set(ByVal value As String)
            _CustType = value
        End Set
    End Property
    Public Property PPN() As Boolean
        Get
            PPN = _CustVAT
        End Get
        Set(ByVal value As Boolean)
            _CustVAT = value
        End Set
    End Property
    Public Property BlackList() As Boolean
        Get
            BlackList = _CustBlackList
        End Get
        Set(ByVal value As Boolean)
            _CustBlackList = value
        End Set
    End Property
    Public Property Reason() As String
        Get
            Reason = _Reason
        End Get
        Set(ByVal value As String)
            _Reason = value
        End Set
    End Property
    Public Property CustPaymentTerm() As String
        Get
            CustPaymentTerm = _CustPaymentTerm
        End Get
        Set(ByVal value As String)
            _CustPaymentTerm = value
        End Set
    End Property
    Public Property TermDays() As Integer
        Get
            TermDays = _TermDays
        End Get
        Set(ByVal value As Integer)
            _TermDays = value
        End Set
    End Property
    Public Property PaymentType() As Boolean
        Get
            PaymentType = _PaymentType
        End Get
        Set(ByVal value As Boolean)
            _PaymentType = value
        End Set
    End Property
    Public Property CustReceivableLimit() As Decimal
        Get
            CustReceivableLimit = _CustReceivableLimit
        End Get
        Set(ByVal value As Decimal)
            _CustReceivableLimit = value
        End Set
    End Property
    Public Property CustScore() As String
        Get
            CustScore = _CustScore
        End Get
        Set(ByVal value As String)
            _CustScore = value
        End Set
    End Property
    Public Property CustEmail() As String
        Get
            CustEmail = _CustEmail
        End Get
        Set(ByVal value As String)
            _CustEmail = value
        End Set
    End Property
    Public Property CustWebSite() As String
        Get
            CustWebSite = _CustWebSite
        End Get
        Set(ByVal value As String)
            _CustWebSite = value
        End Set
    End Property

    Public Property CustCatCode() As String
        Get
            CustCatCode = _CustCatCode
        End Get
        Set(ByVal value As String)
            _CustCatCode = value
        End Set
    End Property

    Public Property CustName() As String
        Get
            CustName = _CustName
        End Get
        Set(ByVal value As String)
            _CustName = value
        End Set
    End Property

    Public Property CustCatName() As String
        Get
            CustCatName = _CustCatName
        End Get
        Set(ByVal value As String)
            _CustCatName = value
        End Set
    End Property

    Public Property PIC() As Int64
        Get
            PIC = _PIC
        End Get
        Set(ByVal value As Int64)
            _PIC = value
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

    Public Property strSearch2() As String
        Get
            strSearch2 = _strSearch2
        End Get
        Set(ByVal value As String)
            _strSearch2 = value
        End Set
    End Property
    Public Property strSearch3() As String
        Get
            strSearch3 = _strSearch3
        End Get
        Set(ByVal value As String)
            _strSearch3 = value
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

    Public Property PICByCust() As Int64
        Get
            PICByCust = _PICByCust
        End Get
        Set(ByVal value As Int64)
            _PICByCust = value
        End Set
    End Property
    Public Property CustomerContactName() As String
        Get
            CustomerContactName = _CustomerContactName
        End Get
        Set(ByVal value As String)
            _CustomerContactName = value
        End Set
    End Property
    Public Property CustomerContactMobile() As String
        Get
            CustomerContactMobile = _CustomerContactMobile
        End Get
        Set(ByVal value As String)
            _CustomerContactMobile = value
        End Set
    End Property

    Public Property DescriptionCust() As String
        Get
            DescriptionCust = _DescriptionCust
        End Get
        Set(ByVal value As String)
            _DescriptionCust = value
        End Set
    End Property

    Public Property PICDateCust() As DateTime
        Get
            PICDateCust = _PICDateCust
        End Get
        Set(ByVal value As DateTime)
            _PICDateCust = value
        End Set
    End Property

    Public Property strSearch1Cust() As String
        Get
            strSearch1Cust = _strSearch1Cust
        End Get
        Set(ByVal value As String)
            _strSearch1Cust = value
        End Set
    End Property

    Public Property strSearch2Cust() As String
        Get
            strSearch2Cust = _strSearch2Cust
        End Get
        Set(ByVal value As String)
            _strSearch2Cust = value
        End Set
    End Property

    Public Property SearchTermCust() As String
        Get
            SearchTermCust = _SearchTermCust
        End Get
        Set(ByVal value As String)
            _SearchTermCust = value
        End Set
    End Property

    Public Property CurrentPageCust() As Integer
        Get
            CurrentPageCust = _CurrentPageCust
        End Get
        Set(ByVal value As Integer)
            _CurrentPageCust = value
        End Set
    End Property

    Public ReadOnly Property ResultCust() As Integer
        Get
            ResultCust = _ResultCust
        End Get
    End Property

    Public Property OrderTermCust() As String
        Get
            OrderTermCust = _OrderTermCust
        End Get
        Set(ByVal value As String)
            _OrderTermCust = value
        End Set
    End Property
#End Region

#Region "Retrieve"
    'Retrieve Year

    Public Function RetrieveYear(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Year_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    'Pop Quotation
    Public Function RetrieveQuotationPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermQuotation
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageQuotation
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermQuotation
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesQuotation_RetrieveAllPop @SearchTerm, @CurrentPage, @OrderTerm"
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

    'Pop Cusotomer at Quotation Modul
    Public Function RetrieveCustomerQuotationPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        'Dim SqlConn As New SqlConnection(_IBSConnectionString)
        'Dim SqlCmd As New SqlCommand
        'Dim dt As New DataTable
        'Try
        '    SqlConn.Open()
        '    SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchCustomerQuotationPop
        '    SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCustomerQuotationPop
        '    SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCustomerQuotationPop
        '    SqlCmd.CommandType = CommandType.Text
        '    SqlCmd.CommandText = "CustomerQuotation_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
        '    SqlCmd.Connection = SqlConn
        '    Dim SqlDa As New SqlDataAdapter(SqlCmd)
        '    SqlDa.Fill(dsData)

        '    Return True

        'Catch ex As Exception
        '    strErrorMessage = ex.Message
        '    Return False
        'Finally
        '    SqlConn.Close()
        'End Try
    End Function

    Public Function RetrieveQuotationSearchPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        'Dim SqlConn As New SqlConnection(_IBSConnectionString)
        'Dim SqlCmd As New SqlCommand
        'Try
        '    SqlConn.Open()

        '    SqlCmd.Parameters.Add("@SQCode", SqlDbType.VarChar, 50).Value = _strSearch1Quotation


        '    SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermQuotation
        '    SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageQuotation
        '    SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermQuotation
        '    SqlCmd.CommandType = CommandType.Text

        '    SqlCmd.CommandText = "SalesQuotation_RetrieveBySearchPop @SQCode,@SearchTerm, @CurrentPage, @OrderTerm"

        '    SqlCmd.Connection = SqlConn
        '    Dim SqlDa As New SqlDataAdapter(SqlCmd)
        '    SqlDa.Fill(dsData)

        '    Return True
        'Catch ex As Exception
        '    strErrorMessage = ex.Message
        '    Return False
        'Finally
        '    SqlConn.Close()
        'End Try
    End Function

    'CustomerQuotation
    Public Function RetrieveCustomerbypkQuotation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkMsCustomer
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "customer_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("PrintFormat")) Then _PrintType = SqlDr("PrintFormat")
                If Not IsDBNull(SqlDr("CustName")) Then _CustomerName_SQH = SqlDr("CustName")
                If Not IsDBNull(SqlDr("PaymentTerm")) Then _CustPaymentTerm = SqlDr("PaymentTerm")
                If Not IsDBNull(SqlDr("TermDays")) Then _TermDaysSO = SqlDr("TermDays")
                If Not IsDBNull(SqlDr("TermDays")) Then _TermDays = SqlDr("TermDays")
                If Not IsDBNull(SqlDr("TotalDelivery")) Then _TotalDelivery = SqlDr("TotalDelivery")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    'Get Delivery Address From Customer
    Public Function SalesQuotation_GetDeliveryAddress(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk_MsCustomer", SqlDbType.BigInt).Value = _PkMsCustomer
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesQuotation_GetDeliveryAddress @Fk_MsCustomer"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("pk_MsCustomerAddressDelivery")) Then _Fk_MsCustomerDelivery = SqlDr("pk_MsCustomerAddressDelivery")
                If Not IsDBNull(SqlDr("Address")) Then _CustomerDeliveryAdressSQH = SqlDr("Address")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    'PopCustomerContact
    Public Function RetrieveCustomerContactSearchPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@CustCode", SqlDbType.VarChar, 50).Value = _strSearch1Cust
            SqlCmd.Parameters.Add("@CustName", SqlDbType.VarChar, 50).Value = _strSearch2Cust

            SqlCmd.Parameters.Add("@SearchTermCust", SqlDbType.VarChar, 500).Value = _SearchTermCust
            SqlCmd.Parameters.Add("@CurrentPageCust", SqlDbType.Int).Value = _CurrentPageCust
            SqlCmd.Parameters.Add("@OrderTermCust", SqlDbType.VarChar, 100).Value = _OrderTermCust
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "CustomerContact_RetrieveBySearchPop @CustCode,@CustName, @SearchTermCust, @CurrentPageCust, @OrderTermCust"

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


    Public Function RetrieveCustomerContactGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCust
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCust
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCust
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CustomerContact_RetrieveAllPop @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveCustomerContactSalesSearchPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ContactName", SqlDbType.VarChar, 50).Value = _strSearch1Cust
            SqlCmd.Parameters.Add("@SearchTermCust", SqlDbType.VarChar, 500).Value = _SearchTermCust
            SqlCmd.Parameters.Add("@CurrentPageCust", SqlDbType.Int).Value = _CurrentPageCust
            SqlCmd.Parameters.Add("@OrderTermCust", SqlDbType.VarChar, 100).Value = _OrderTermCust
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "CustomerContactSales_RetrieveBySearchPop @ContactName, @SearchTermCust, @CurrentPageCust, @OrderTermCust"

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


    Public Function RetrieveCustomerContactSalesGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCust
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCust
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCust
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CustomerContactSales_RetrieveAllPop @SearchTerm, @CurrentPage, @OrderTerm"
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

    'PopCustomerDelivery
    Public Function RetrieveCustomerDeliverySearchPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@CustCode", SqlDbType.VarChar, 50).Value = _strSearch1Cust
            SqlCmd.Parameters.Add("@CustName", SqlDbType.VarChar, 50).Value = _strSearch2Cust

            SqlCmd.Parameters.Add("@SearchTermCust", SqlDbType.VarChar, 500).Value = _SearchTermCust
            SqlCmd.Parameters.Add("@CurrentPageCust", SqlDbType.Int).Value = _CurrentPageCust
            SqlCmd.Parameters.Add("@OrderTermCust", SqlDbType.VarChar, 100).Value = _OrderTermCust
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "CustomerDelivery_RetrieveBySearchPop @CustCode,@CustName, @SearchTermCust, @CurrentPageCust, @OrderTermCust"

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

    Public Function RetrieveCustomerDeliveryGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCust
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCust
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCust
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CustomerDelivery_RetrieveAllPop @SearchTerm, @CurrentPage, @OrderTerm"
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


    'Quotation

    Public Function RetrieveQuotationMaterial(ByRef dtsetMaterial As DataTable, ByRef strErrorMessage As String) As Boolean
        'Dim SqlConn As New SqlConnection(_IBSConnectionString)
        'Dim SqlCmd As New SqlCommand
        'Try
        '    SqlConn.Open()
        '    SqlCmd.Parameters.Add("@FkQuotationHeader", SqlDbType.BigInt).Value = _PkQuotation
        '    SqlCmd.CommandType = CommandType.Text
        '    SqlCmd.CommandText = "SalesQuotationDetailMaterial_Retrieve @FkQuotationHeader"
        '    SqlCmd.Connection = SqlConn
        '    Dim SqlDa As New SqlDataAdapter(SqlCmd)
        '    SqlDa.Fill(dtsetMaterial)

        '    Return True
        'Catch ex As Exception
        '    strErrorMessage = ex.Message
        '    Return False
        'Finally
        '    SqlConn.Close()
        'End Try
    End Function

    Public Function RetrieveQuotationMaterialTemplate(ByRef dtsetMaterialTemplate As DataTable, ByRef strErrorMessage As String) As Boolean
        'Dim SqlConn As New SqlConnection(_IBSConnectionString)
        'Dim SqlCmd As New SqlCommand
        'Try
        '    SqlConn.Open()
        '    SqlCmd.Parameters.Add("@FkTemplateSQ", SqlDbType.BigInt).Value = _FkTemplateSQ
        '    SqlCmd.CommandType = CommandType.Text
        '    SqlCmd.CommandText = "SalesQuotationDetailMaterial_Template @FkTemplateSQ"
        '    SqlCmd.Connection = SqlConn
        '    Dim SqlDa As New SqlDataAdapter(SqlCmd)
        '    SqlDa.Fill(dtsetMaterialTemplate)

        '    Return True
        'Catch ex As Exception
        '    strErrorMessage = ex.Message
        '    Return False
        'Finally
        '    SqlConn.Close()
        'End Try
    End Function

    Public Function RetrieveQuotationPart(ByRef dtsetPart As DataTable, ByRef strErrorMessage As String) As Boolean
        'Dim SqlConn As New SqlConnection(_IBSConnectionString)
        'Dim SqlCmd As New SqlCommand
        'Try
        '    SqlConn.Open()
        '    SqlCmd.Parameters.Add("@FkQuotationHeader", SqlDbType.BigInt).Value = _PkQuotation
        '    SqlCmd.CommandType = CommandType.Text
        '    SqlCmd.CommandText = "SalesQuotationDetailPart_Retrieve @FkQuotationHeader"
        '    SqlCmd.Connection = SqlConn
        '    Dim SqlDa As New SqlDataAdapter(SqlCmd)
        '    SqlDa.Fill(dtsetPart)

        '    Return True
        'Catch ex As Exception
        '    strErrorMessage = ex.Message
        '    Return False
        'Finally
        '    SqlConn.Close()
        'End Try
    End Function

    Public Function RetrieveQuotationPartTemplate(ByRef dtsetPartTemplate As DataTable, ByRef strErrorMessage As String) As Boolean
        'Dim SqlConn As New SqlConnection(_IBSConnectionString)
        'Dim SqlCmd As New SqlCommand
        'Try
        '    SqlConn.Open()
        '    SqlCmd.Parameters.Add("@FkTemplateSQ", SqlDbType.BigInt).Value = _FkTemplateSQ
        '    SqlCmd.CommandType = CommandType.Text
        '    SqlCmd.CommandText = "SalesQuotationDetailPart_Template @FkTemplateSQ"
        '    SqlCmd.Connection = SqlConn
        '    Dim SqlDa As New SqlDataAdapter(SqlCmd)
        '    SqlDa.Fill(dtsetPartTemplate)

        '    Return True
        'Catch ex As Exception
        '    strErrorMessage = ex.Message
        '    Return False
        'Finally
        '    SqlConn.Close()
        'End Try
    End Function


    Public Function RetrieveQuotationProcess(ByRef dtsetProcess As DataTable, ByRef strErrorMessage As String) As Boolean
        'Dim SqlConn As New SqlConnection(_IBSConnectionString)
        'Dim SqlCmd As New SqlCommand
        'Try
        '    SqlConn.Open()
        '    SqlCmd.Parameters.Add("@FkQuotationHeader", SqlDbType.BigInt).Value = _PkQuotation
        '    SqlCmd.CommandType = CommandType.Text
        '    SqlCmd.CommandText = "SalesQuotationDetailProcesses_Retrieve @FkQuotationHeader"
        '    SqlCmd.Connection = SqlConn
        '    Dim SqlDa As New SqlDataAdapter(SqlCmd)
        '    SqlDa.Fill(dtsetProcess)

        '    Return True
        'Catch ex As Exception
        '    strErrorMessage = ex.Message
        '    Return False
        'Finally
        '    SqlConn.Close()
        'End Try
    End Function


    Public Function RetrieveQuotationProcessTemplate(ByRef dtsetProcessTemplate As DataTable, ByRef strErrorMessage As String) As Boolean
        'Dim SqlConn As New SqlConnection(_IBSConnectionString)
        'Dim SqlCmd As New SqlCommand
        'Try
        '    SqlConn.Open()
        '    SqlCmd.Parameters.Add("@FkTemplateSQ", SqlDbType.BigInt).Value = _FkTemplateSQ
        '    SqlCmd.CommandType = CommandType.Text
        '    SqlCmd.CommandText = "SalesQuotationDetailProcesses_Template @FkTemplateSQ"
        '    SqlCmd.Connection = SqlConn
        '    Dim SqlDa As New SqlDataAdapter(SqlCmd)
        '    SqlDa.Fill(dtsetProcessTemplate)

        '    Return True
        'Catch ex As Exception
        '    strErrorMessage = ex.Message
        '    Return False
        'Finally
        '    SqlConn.Close()
        'End Try
    End Function

    Public Function RetrieveQuotationTooling(ByRef dtsetTooling As DataTable, ByRef strErrorMessage As String) As Boolean
        'Dim SqlConn As New SqlConnection(_IBSConnectionString)
        'Dim SqlCmd As New SqlCommand
        'Try
        '    SqlConn.Open()
        '    SqlCmd.Parameters.Add("@FkQuotationHeader", SqlDbType.BigInt).Value = _PkQuotation
        '    SqlCmd.CommandType = CommandType.Text
        '    SqlCmd.CommandText = "SalesQuotationDetailTooling_Retrieve @FkQuotationHeader"
        '    SqlCmd.Connection = SqlConn
        '    Dim SqlDa As New SqlDataAdapter(SqlCmd)
        '    SqlDa.Fill(dtsetTooling)

        '    Return True
        'Catch ex As Exception
        '    strErrorMessage = ex.Message
        '    Return False
        'Finally
        '    SqlConn.Close()
        'End Try
    End Function

    Public Function RetrieveQuotationToolingTemplate(ByRef dtsetToolingTemplate As DataTable, ByRef strErrorMessage As String) As Boolean
        'Dim SqlConn As New SqlConnection(_IBSConnectionString)
        'Dim SqlCmd As New SqlCommand
        'Try
        '    SqlConn.Open()
        '    SqlCmd.Parameters.Add("@FkTemplateSQ", SqlDbType.BigInt).Value = _FkTemplateSQ
        '    SqlCmd.CommandType = CommandType.Text
        '    SqlCmd.CommandText = "SalesQuotationDetailTooling_Template @FkTemplateSQ"
        '    SqlCmd.Connection = SqlConn
        '    Dim SqlDa As New SqlDataAdapter(SqlCmd)
        '    SqlDa.Fill(dtsetToolingTemplate)

        '    Return True
        'Catch ex As Exception
        '    strErrorMessage = ex.Message
        '    Return False
        'Finally
        '    SqlConn.Close()
        'End Try
    End Function

    Public Function RetrieveQuotationOther(ByRef dtsetOther As DataTable, ByRef strErrorMessage As String) As Boolean
        'Dim SqlConn As New SqlConnection(_IBSConnectionString)
        'Dim SqlCmd As New SqlCommand
        'Try
        '    SqlConn.Open()
        '    SqlCmd.Parameters.Add("@FkQuotationHeader", SqlDbType.BigInt).Value = _PkQuotation
        '    SqlCmd.CommandType = CommandType.Text
        '    SqlCmd.CommandText = "SalesQuotationDetailOther_Retrieve @FkQuotationHeader"
        '    SqlCmd.Connection = SqlConn
        '    Dim SqlDa As New SqlDataAdapter(SqlCmd)
        '    SqlDa.Fill(dtsetOther)

        '    Return True
        'Catch ex As Exception
        '    strErrorMessage = ex.Message
        '    Return False
        'Finally
        '    SqlConn.Close()
        'End Try
    End Function

    Public Function RetrieveQuotationOtherTemplate(ByRef dtsetOtherTemplate As DataTable, ByRef strErrorMessage As String) As Boolean
        'Dim SqlConn As New SqlConnection(_IBSConnectionString)
        'Dim SqlCmd As New SqlCommand
        'Try
        '    SqlConn.Open()
        '    SqlCmd.Parameters.Add("@FkTemplateSQ", SqlDbType.BigInt).Value = _FkTemplateSQ
        '    SqlCmd.CommandType = CommandType.Text
        '    SqlCmd.CommandText = "SalesQuotationDetailOther_Template @FkTemplateSQ"
        '    SqlCmd.Connection = SqlConn
        '    Dim SqlDa As New SqlDataAdapter(SqlCmd)
        '    SqlDa.Fill(dtsetOtherTemplate)

        '    Return True
        'Catch ex As Exception
        '    strErrorMessage = ex.Message
        '    Return False
        'Finally
        '    SqlConn.Close()
        'End Try
    End Function

    Public Function RetrieveQuotationCurrency(ByRef dtsetCurrency As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk_TrSalesQuotationHeader", SqlDbType.BigInt).Value = _Pk_TrSalesQuotationHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesQuotationCurrency_RetrieveByFk @Fk_TrSalesQuotationHeader"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dtsetCurrency)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveQuotationMaterialCost(ByRef DT As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk_TrSalesQuotationHeader", SqlDbType.BigInt).Value = _Pk_TrSalesQuotationHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesQuotationMaterialCost_RetrieveByFk @Fk_TrSalesQuotationHeader"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(DT)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveQuotationPurchasePart(ByRef DT As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk_TrSalesQuotationHeader", SqlDbType.BigInt).Value = _Pk_TrSalesQuotationHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesQuotationPurchasePart_RetrieveByFk @Fk_TrSalesQuotationHeader"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(DT)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveQuotationManufacturingCost(ByRef DT As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk_TrSalesQuotationHeader", SqlDbType.BigInt).Value = _Pk_TrSalesQuotationHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesQuotationManufacturingCost_RetrieveByFk @Fk_TrSalesQuotationHeader"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(DT)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveQuotationTS(ByRef DT As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk_TrSalesQuotationHeader", SqlDbType.BigInt).Value = _Pk_TrSalesQuotationHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesQuotationTS_RetrieveByFk @Fk_TrSalesQuotationHeader"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(DT)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveQuotationTM(ByRef DT As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk_TrSalesQuotationHeader", SqlDbType.BigInt).Value = _Pk_TrSalesQuotationHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesQuotationTM_RetrieveByFk @Fk_TrSalesQuotationHeader"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(DT)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveQuotationbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrSalesQuotationHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesQuotation_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("SalesQuotationCode")) Then _SalesQuotationCode = SqlDr("SalesQuotationCode")
                If Not IsDBNull(SqlDr("SalesQuotationDate")) Then _SalesQuotationDate = SqlDr("SalesQuotationDate")
                If Not IsDBNull(SqlDr("Fk_MsCustomer")) Then _Fk_MsCustomer = SqlDr("Fk_MsCustomer")
                If Not IsDBNull(SqlDr("CustCode")) Then _CustCodeSQH = SqlDr("CustCode")
                If Not IsDBNull(SqlDr("CustName")) Then _CustNameSQH = SqlDr("CustName")
                If Not IsDBNull(SqlDr("Printformat")) Then _PrintformatSQH = SqlDr("Printformat")
                If Not IsDBNull(SqlDr("PaymentTerm")) Then _PaymentTermSQH = SqlDr("PaymentTerm")
                If Not IsDBNull(SqlDr("TermDays")) Then _TermDaysSQH = SqlDr("TermDays")
                If Not IsDBNull(SqlDr("Fk_MsItemParent")) Then _Fk_MsItemParent = SqlDr("Fk_MsItemParent")
                If Not IsDBNull(SqlDr("ItemParentCode")) Then _ItemParentCodeSQH = SqlDr("ItemParentCode")
                If Not IsDBNull(SqlDr("ItemParentName")) Then _ItemParentNameSQH = SqlDr("ItemParentName")
                If Not IsDBNull(SqlDr("PartNumber")) Then _PartNumberSQH = SqlDr("PartNumber")
                If Not IsDBNull(SqlDr("Weight")) Then _WeightSQH = SqlDr("Weight")
                If Not IsDBNull(SqlDr("Density")) Then _DensitySQH = SqlDr("Density")
                If Not IsDBNull(SqlDr("Volume")) Then _VolumeSQH = SqlDr("Volume")
                If Not IsDBNull(SqlDr("ProjectCode")) Then _ProjectCode = SqlDr("ProjectCode")
                If Not IsDBNull(SqlDr("ProjectName")) Then _ProjectName = SqlDr("ProjectName")
                If Not IsDBNull(SqlDr("Cavity")) Then _Cavity = SqlDr("Cavity")
                If Not IsDBNull(SqlDr("DeliveryLead")) Then _DeliveryLead = SqlDr("DeliveryLead")
                If Not IsDBNull(SqlDr("DeliveryLeadTime")) Then _DeliveryLeadTime = SqlDr("DeliveryLeadTime")
                If Not IsDBNull(SqlDr("Fk_MsCustomerContact")) Then _Fk_MsCustomerContact = SqlDr("Fk_MsCustomerContact")
                If Not IsDBNull(SqlDr("ContactName")) Then _ContactNameSQH = SqlDr("ContactName")
                If Not IsDBNull(SqlDr("Fk_MsTemplateQuotation")) Then _Fk_MsTemplateQuotation = SqlDr("Fk_MsTemplateQuotation")
                If Not IsDBNull(SqlDr("TemplateQuotationCode")) Then _TemplateQuotationCodeSQH = SqlDr("TemplateQuotationCode")
                If Not IsDBNull(SqlDr("Fk_MsCustomerDelivery")) Then _Fk_MsCustomerDelivery = SqlDr("Fk_MsCustomerDelivery")
                If Not IsDBNull(SqlDr("Address")) Then _AddressSQH = SqlDr("Address")
                If Not IsDBNull(SqlDr("CreatorUser")) Then _CreatorUserSQH = SqlDr("CreatorUser")
                If Not IsDBNull(SqlDr("EditorUser")) Then _EditorUserSQH = SqlDr("EditorUser")
                If Not IsDBNull(SqlDr("ValidFrom")) Then _ValidFrom = SqlDr("ValidFrom")
                If Not IsDBNull(SqlDr("ValidTo")) Then _ValidTo = SqlDr("ValidTo")
                If Not IsDBNull(SqlDr("Description")) Then _Description_SQH = SqlDr("Description")
                If Not IsDBNull(SqlDr("QtyPerUnit")) Then _QtyPerUnit = SqlDr("QtyPerUnit")
                If Not IsDBNull(SqlDr("ProjProdUnitPerMonth")) Then _ProjProdUnitPerMonth = SqlDr("ProjProdUnitPerMonth")
                If Not IsDBNull(SqlDr("QtyPerMonth")) Then _QtyPerMonth = SqlDr("QtyPerMonth")
                If Not IsDBNull(SqlDr("MaterialLost")) Then _MaterialLost = SqlDr("MaterialLost")
                If Not IsDBNull(SqlDr("TotalMaterialCost")) Then _TotalMaterialCost = SqlDr("TotalMaterialCost")
                If Not IsDBNull(SqlDr("TotalPurchasePartCost")) Then _TotalPurchasePartCost = SqlDr("TotalPurchasePartCost")
                If Not IsDBNull(SqlDr("TotalManufacturingCost")) Then _TotalManufacturingCost = SqlDr("TotalManufacturingCost")
                If Not IsDBNull(SqlDr("TotalSubTotal")) Then _TotalSubTotal = SqlDr("TotalSubTotal")
                If Not IsDBNull(SqlDr("TotalPackingCharge")) Then _TotalPackingCharge = SqlDr("TotalPackingCharge")
                If Not IsDBNull(SqlDr("TotalOtherSpoilage")) Then _TotalOtherSpoilage = SqlDr("TotalOtherSpoilage")
                If Not IsDBNull(SqlDr("TotalAdminChargePercent")) Then _TotalAdminChargePercent = SqlDr("TotalAdminChargePercent")
                If Not IsDBNull(SqlDr("TotalAdminChargeValue")) Then _TotalAdminChargeValue = SqlDr("TotalAdminChargeValue")
                If Not IsDBNull(SqlDr("TotalProfitPercent")) Then _TotalProfitPercent = SqlDr("TotalProfitPercent")
                If Not IsDBNull(SqlDr("TotalProfitValue")) Then _TotalProfitValue = SqlDr("TotalProfitValue")
                If Not IsDBNull(SqlDr(("TotalVtoVCost"))) Then _TotalVtoVCost = SqlDr(("TotalVtoVCost"))
                If Not IsDBNull(SqlDr(("TotalVtoVAdminInput"))) Then _TotalVtoVAdminInput = SqlDr(("TotalVtoVAdminInput"))
                If Not IsDBNull(SqlDr(("TotalVtoVAdminPercent"))) Then _TotalVtoVAdminPercent = SqlDr(("TotalVtoVAdminPercent"))
                If Not IsDBNull(SqlDr(("TotalVtoVAdminValue"))) Then _TotalVtoVAdminValue = SqlDr(("TotalVtoVAdminValue"))
                If Not IsDBNull(SqlDr(("TotalSuppliersTooling"))) Then _TotalSuppliersTooling = SqlDr(("TotalSuppliersTooling"))
                If Not IsDBNull(SqlDr(("TotalTransportationCharge"))) Then _TotalTransportationCharge = SqlDr(("TotalTransportationCharge"))
                If Not IsDBNull(SqlDr(("TotalPriceBeforeTax"))) Then _TotalPriceBeforeTax = SqlDr(("TotalPriceBeforeTax"))
                If Not IsDBNull(SqlDr(("TotalStateTax"))) Then _TotalStateTax = SqlDr(("TotalStateTax"))
                If Not IsDBNull(SqlDr(("TotalToolingDepreciation"))) Then _TotalToolingDepreciation = SqlDr(("TotalToolingDepreciation"))
                If Not IsDBNull(SqlDr(("TotalPlanningCost"))) Then _TotalPlanningCost = SqlDr(("TotalPlanningCost"))
                If Not IsDBNull(SqlDr(("TotalRounded"))) Then _TotalRounded = SqlDr(("TotalRounded"))
                If Not IsDBNull(SqlDr(("LeadTimeProduction"))) Then _LeadTimeProduction = SqlDr(("LeadTimeProduction"))
                If Not IsDBNull(SqlDr(("ApprovalStatus_Quotation"))) Then _ApprovalStatus_Quotation = SqlDr(("ApprovalStatus_Quotation"))
                If Not IsDBNull(SqlDr(("ApprovalRemarks_Quotation"))) Then _ApprovalRemarks_Quotation = SqlDr(("ApprovalRemarks_Quotation"))
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function



    Public Function RetrieveQuotationSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        'Dim SqlConn As New SqlConnection(_IBSConnectionString)
        'Dim SqlCmd As New SqlCommand
        'Try
        '    SqlConn.Open()
        '    SqlCmd.Parameters.Add("@SQStartDate", SqlDbType.VarChar, 50).Value = _strSearch1Quotation
        '    SqlCmd.Parameters.Add("@SQEndDate", SqlDbType.VarChar, 50).Value = _strSearch2Quotation
        '    SqlCmd.Parameters.Add("@FkItemCode", SqlDbType.BigInt).Value = _strSearch3Quotation
        '    SqlCmd.Parameters.Add("@FkItemName", SqlDbType.BigInt).Value = _strSearch4Quotation
        '    SqlCmd.Parameters.Add("@SQCode", SqlDbType.VarChar, 50).Value = _strSearch5Quotation
        '    SqlCmd.Parameters.Add("@FkCustomer", SqlDbType.BigInt).Value = _strSearch6Quotation

        '    SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermQuotation
        '    SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageQuotation
        '    SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermQuotation
        '    SqlCmd.CommandType = CommandType.Text

        '    SqlCmd.CommandText = "SalesQuotation_RetrieveBySearch @SQStartDate,@SQEndDate,@FkItemCode,@FkItemName,@SQCode,@FkCustomer,@SearchTerm, @CurrentPage, @OrderTerm"

        '    SqlCmd.Connection = SqlConn
        '    Dim SqlDa As New SqlDataAdapter(SqlCmd)
        '    SqlDa.Fill(dsData)

        '    Return True
        'Catch ex As Exception
        '    strErrorMessage = ex.Message
        '    Return False
        'Finally
        '    SqlConn.Close()
        'End Try
    End Function


    Public Function RetrieveQuotation(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermQuotation
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageQuotation
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermQuotation
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesQuotation_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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




    'Sales Order
    Public Function RetrieveSalesOrderDetail(ByRef dtsetSO As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkSalesOrderHeader", SqlDbType.BigInt).Value = _PkSalesOrder
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesOrderDetail_Retrieve @FkSalesOrderHeader"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dtsetSO)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveSalesOrderbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkSalesOrder
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesOrder_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("SalesOrderCode")) Then _SONo = SqlDr("SalesOrderCode")
                If Not IsDBNull(SqlDr("SalesOrderDate")) Then _SODate = SqlDr("SalesOrderDate")
                If Not IsDBNull(SqlDr("PoCode")) Then _PONO = SqlDr("PoCode")
                If Not IsDBNull(SqlDr("Fk_MsCustomer")) Then _FkCustomer = SqlDr("Fk_MsCustomer")
                If Not IsDBNull(SqlDr("Fk_Currency")) Then _FkCurrency = SqlDr("Fk_Currency")
                If Not IsDBNull(SqlDr("Fk_Salesman")) Then _FkSalesman = SqlDr("Fk_Salesman")
                If Not IsDBNull(SqlDr("PaymentTerm")) Then _PaymentTermSO = SqlDr("PaymentTerm")
                If Not IsDBNull(SqlDr("TermDays")) Then _TermDaysSO = SqlDr("TermDays")
                If Not IsDBNull(SqlDr("TotalSO")) Then _TotalSO = SqlDr("TotalSO")
                If Not IsDBNull(SqlDr("PPNSO")) Then _PPNSO = SqlDr("PPNSO")
                If Not IsDBNull(SqlDr("PPNValueSO")) Then _PPNValueSO = SqlDr("PPNValueSO")
                If Not IsDBNull(SqlDr("GrandTotalSO")) Then _GrandTotalSO = SqlDr("GrandTotalSO")
                If Not IsDBNull(SqlDr("DescriptionSO")) Then _DescriptionSalesOrder = SqlDr("DescriptionSO")
                If Not IsDBNull(SqlDr("CustName")) Then _CustomerSO = SqlDr("CustName")
                If Not IsDBNull(SqlDr("CurrencyCode")) Then _CurrencySO = SqlDr("CurrencyCode")
                If Not IsDBNull(SqlDr("SalesmanName")) Then _SalesmanSO = SqlDr("SalesmanName")



                If Not IsDBNull(SqlDr("CreatorBySO")) Then _CreatedBySO = SqlDr("CreatorBySO")
                If Not IsDBNull(SqlDr("EditorBySO")) Then _LastApprovedBySO = SqlDr("EditorBySO")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDateSO = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("ApprovalRemarks_SalesOrder")) Then _ApprovalRemarksSO = SqlDr("ApprovalRemarks_SalesOrder")
                If Not IsDBNull(SqlDr("ApprovalStatus_SalesOrder")) Then _ApprovalStatusSO = SqlDr("ApprovalStatus_SalesOrder")


            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveSalesOrderbySONo(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SONo", SqlDbType.VarChar).Value = _SONo
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesOrder_RetrieveBySOCode @SOCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("SalesOrderCode")) Then _SONo = SqlDr("SalesOrderCode")
                If Not IsDBNull(SqlDr("SalesOrderDate")) Then _SODate = SqlDr("SalesOrderDate")
                If Not IsDBNull(SqlDr("PoCode")) Then _PONO = SqlDr("PoCode")
                If Not IsDBNull(SqlDr("Fk_MsCustomer")) Then _FkCustomer = SqlDr("Fk_MsCustomer")
                If Not IsDBNull(SqlDr("Fk_Currency")) Then _FkCurrency = SqlDr("Fk_Currency")
                If Not IsDBNull(SqlDr("Fk_Salesman")) Then _FkSalesman = SqlDr("Fk_Salesman")
                If Not IsDBNull(SqlDr("PaymentTerm")) Then _PaymentTermSO = SqlDr("PaymentTerm")
                If Not IsDBNull(SqlDr("TermDays")) Then _TermDaysSO = SqlDr("TermDays")
                If Not IsDBNull(SqlDr("TotalSO")) Then _TotalSO = SqlDr("TotalSO")
                If Not IsDBNull(SqlDr("PPNSO")) Then _PPNSO = SqlDr("PPNSO")
                If Not IsDBNull(SqlDr("PPNValueSO")) Then _PPNValueSO = SqlDr("PPNValueSO")
                If Not IsDBNull(SqlDr("GrandTotalSO")) Then _GrandTotalSO = SqlDr("GrandTotalSO")
                If Not IsDBNull(SqlDr("DescriptionSO")) Then _DescriptionSalesOrder = SqlDr("DescriptionSO")
                If Not IsDBNull(SqlDr("CustName")) Then _CustomerSO = SqlDr("CustName")
                If Not IsDBNull(SqlDr("CurrencyCode")) Then _CurrencySO = SqlDr("CurrencyCode")
                If Not IsDBNull(SqlDr("SalesmanName")) Then _SalesmanSO = SqlDr("SalesmanName")



                If Not IsDBNull(SqlDr("CreatorBySO")) Then _CreatedBySO = SqlDr("CreatorBySO")
                If Not IsDBNull(SqlDr("EditorBySO")) Then _LastApprovedBySO = SqlDr("EditorBySO")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDateSO = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("ApprovalRemarks_SalesOrder")) Then _ApprovalRemarksSO = SqlDr("ApprovalRemarks_SalesOrder")
                If Not IsDBNull(SqlDr("ApprovalStatus_SalesOrder")) Then _ApprovalStatusSO = SqlDr("ApprovalStatus_SalesOrder")


            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveSalesOrderView(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesOrder_RetrieveAllApprove @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveSalesOrderSearchPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()

            SqlCmd.Parameters.Add("@SOCode", SqlDbType.VarChar, 50).Value = _strSearch1
            'SqlCmd.Parameters.Add("@date", SqlDbType.VarChar, 50).Value = _strSearch2


            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "SalesOrder_RetrieveBySearchPopUP @SOCode,@SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveSalesOrderViewSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SOStartDate", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@SOEndDate", SqlDbType.VarChar, 100).Value = _strSearch2
            'SqlCmd.Parameters.Add("@FkItemCode", SqlDbType.BigInt).Value = _strSearch3Quotation
            'SqlCmd.Parameters.Add("@FkItemName", SqlDbType.BigInt).Value = _strSearch4Quotation
            SqlCmd.Parameters.Add("@SOCode", SqlDbType.VarChar, 50).Value = _strSearch5
            SqlCmd.Parameters.Add("@FkCustomer", SqlDbType.BigInt).Value = _strSearch6

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesOrder_RetrieveBySearch @SOStartDate, @SOEndDate,@SOCode,@FkCustomer, @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveSalesOrderGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesOrderPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveSalesOrderGroupAllDelivPlan(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesOrderPopUpAll_RetrieveAllDeliveryPlan @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveSalesOrderPPICGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 1000).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesOrderppicPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveSalesOrderPPICGroupSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SalesOrder", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@CustName", SqlDbType.VarChar, 50).Value = _strSearch2
            SqlCmd.Parameters.Add("@ItemName", SqlDbType.VarChar, 50).Value = _strSearch3
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 1000).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "SalesOrderPPIC_RetrieveBySearchPop @SalesOrder,@CustCode,@CustName, @SearchTerm, @CurrentPage, @OrderTerm"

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

    Public Function RetrieveCustomerSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@CustCode", SqlDbType.VarChar, 50).Value = _strSearch1Cust
            SqlCmd.Parameters.Add("@CustName", SqlDbType.VarChar, 50).Value = _strSearch2Cust
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCust
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCust
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCust
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Customer_RetrieveBySearch @CustCode,@CustName, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveCustomerNameGroupSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@CustCode", SqlDbType.VarChar, 50).Value = _strSearch1Cust
            SqlCmd.Parameters.Add("@CustName", SqlDbType.VarChar, 50).Value = _strSearch2Cust
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCust
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCust
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCust
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "CustomerNamePopUpAll_RetrieveBySearch @CustCode,@CustName, @SearchTerm, @CurrentPage, @OrderTerm"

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

    Public Function RetrieveCustCatSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@CustCatCode", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@CustCatName", SqlDbType.VarChar, 50).Value = _strSearch2
            'SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.VarChar, 50).Value = _strSearch2

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "CustCat_RetrieveBySearch @CustCatCode,@CustCatName, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function Customer_GetLastRunningNumber(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@CustForm", SqlDbType.VarChar, 10).Value = _FkCreatorUserCustomer
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Customer_GetLastRunningNumber @CustForm"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultCust = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveCustCats(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            If _CustCatCode <> "" Then
                SqlCmd.Parameters.Add("@CustCatCode", SqlDbType.VarChar, 10).Value = _CustCatCode
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "CustCat_SearchByCode @CustCatCode"
            Else
                SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
                SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
                SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "CustCat_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveCustCatXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CustCat_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveCustCatViewSearchXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "CustCat_RetrieveBySearchXLS @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveCustomerGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCust
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCust
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCust
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CustomerPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveCustomerNameGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCust
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCust
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCust
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CustomerNamePopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveCustomerCategoryGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CustCatPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveCustomers(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            If _CustCode <> "" Then
                SqlCmd.Parameters.Add("@CustCode", SqlDbType.VarChar, 10).Value = _CustCode
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "Customer_SearchByCode @CustCode"
            Else
                SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCust
                SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCust
                SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCust
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "Customer_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveCustomer(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkMsCustomer
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "customer_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("CustCode")) Then _CustCode = dr("CustCode")
                If Not IsDBNull(dr("CustName")) Then _CustName = dr("CustName")
                If Not IsDBNull(dr("NPWPNo")) Then _CustNPWPNo = dr("NPWPNo")
                If Not IsDBNull(dr("NPWPName")) Then _CustNPWPName = dr("NPWPName")
                If Not IsDBNull(dr("NPWPAddress")) Then _CustNPWPAddress = dr("NPWPAddress")
                If Not IsDBNull(dr("NIK")) Then _NikCust = dr("NIK")
                If Not IsDBNull(dr("CustType")) Then _CustType = dr("CustType")
                If Not IsDBNull(dr("Fk_MsCategory")) Then _FkCategory = dr("Fk_MsCategory")
                If Not IsDBNull(dr("CategoryCustName")) Then _CategoryCust = dr("CategoryCustName")
                If Not IsDBNull(dr("PPN")) Then _CustVAT = dr("PPN")
                If Not IsDBNull(dr("Score")) Then _CustScore = dr("Score")
                If Not IsDBNull(dr("Website")) Then _CustWebSite = dr("Website")
                If Not IsDBNull(dr("Email")) Then _CustEmail = dr("Email")
                If Not IsDBNull(dr("PaymentTerm")) Then _CustPaymentTerm = dr("PaymentTerm")
                If Not IsDBNull(dr("ReceivableLimit")) Then _CustReceivableLimit = dr("ReceivableLimit")
                If Not IsDBNull(dr("BlackList")) Then _CustBlackList = dr("BlackList")
                If Not IsDBNull(dr("Reason")) Then _Reason = dr("Reason")
                If Not IsDBNull(dr("PrintFormat")) Then _PrintType = dr("PrintFormat")
                If Not IsDBNull(dr("Description")) Then _DescriptionCust = dr("Description")
                If Not IsDBNull(dr("TermDays")) Then _TermDays = dr("TermDays")
                If Not IsDBNull(dr("Fk_COACust")) Then _FkCoaCust = dr("Fk_COACust")
                If Not IsDBNull(dr("COACode")) Then _CoaCust = dr("COACode")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveCustomerByPK(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkMsCustomer
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "customer_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("CustCode")) Then _CustCode = dr("CustCode")
                If Not IsDBNull(dr("CustName")) Then _CustName = dr("CustName")
                If Not IsDBNull(dr("NPWPNo")) Then _CustNPWPNo = dr("NPWPNo")
                If Not IsDBNull(dr("NPWPName")) Then _CustNPWPName = dr("NPWPName")
                If Not IsDBNull(dr("NPWPAddress")) Then _CustNPWPAddress = dr("NPWPAddress")
                If Not IsDBNull(dr("NIK")) Then _NikCust = dr("NIK")
                If Not IsDBNull(dr("CustType")) Then _CustType = dr("CustType")
                If Not IsDBNull(dr("Fk_MsCategory")) Then _FkCategory = dr("Fk_MsCategory")
                If Not IsDBNull(dr("CategoryCustName")) Then _CategoryCust = dr("CategoryCustName")
                If Not IsDBNull(dr("PPN")) Then _CustVAT = dr("PPN")
                If Not IsDBNull(dr("Score")) Then _CustScore = dr("Score")
                If Not IsDBNull(dr("Website")) Then _CustWebSite = dr("Website")
                If Not IsDBNull(dr("Email")) Then _CustEmail = dr("Email")
                If Not IsDBNull(dr("PaymentTerm")) Then _CustPaymentTerm = dr("PaymentTerm")
                'If Not IsDBNull(dr("PaymentType")) Then _PaymentType = dr("PaymentType")
                If Not IsDBNull(dr("ReceivableLimit")) Then _CustReceivableLimit = dr("ReceivableLimit")
                If Not IsDBNull(dr("BlackList")) Then _CustBlackList = dr("BlackList")
                If Not IsDBNull(dr("PrintFormat")) Then _PrintType = dr("PrintFormat")
                If Not IsDBNull(dr("Description")) Then _DescriptionCust = dr("Description")
                If Not IsDBNull(dr("TermDays")) Then _TermDays = dr("TermDays")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveCustomerContactSalesByPK(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkMsCustomer
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CustomerContact_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("ContactName")) Then _CustomerContactName = dr("ContactName")
                If Not IsDBNull(dr("Mobile")) Then _CustomerContactMobile = dr("Mobile")

            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveDetilCustomer(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkMsCustomer
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Customer_RetrieveByPk @Pk"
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
    Public Function CheckCustomer(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _CustName
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Customer_Check @Name"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultCust = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CheckCustCat(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@CustCatCode", SqlDbType.VarChar, 50).Value = _CustCatCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CustCat_Check @CustCatCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_MsCategoryCustomer")) Then _Result = SqlDr("Pk_MsCategoryCustomer")
                _PkMsCustCat = SqlDr("Pk_MsCategoryCustomer")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveSalesman(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTermSalesman", SqlDbType.VarChar, 500).Value = _SearchTermSalesman
            SqlCmd.Parameters.Add("@CurrentPageSalesman", SqlDbType.Int).Value = _CurrentPageSalesman
            SqlCmd.Parameters.Add("@OrderTermSalesman", SqlDbType.VarChar, 100).Value = _OrderTermSalesman
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Salesman_RetrieveAll @SearchTermSalesman, @CurrentPageSalesman, @OrderTermSalesman"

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
    Public Function RetrieveSalesmanSearchByPK(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PK", SqlDbType.BigInt).Value = _PkSales
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Salesman_RetrieveByPK @PK"

            SqlCmd.Connection = SqlConn
            Dim dr = SqlCmd.ExecuteReader()
            Dim dt As New DataTable
            dt.Load(dr)
            If dt.Rows.Count > 0 Then
                SalesmanCode = dt.Rows(0).Item("SalesmanCode").ToString
                SalesmanName = dt.Rows(0).Item("SalesmanName").ToString
                DescriptionSalesman = dt.Rows(0).Item("Description").ToString
                FkEmployeeSalesman = dt.Rows(0).Item("fk_MsEmployee").ToString
                EmployeeName = dt.Rows(0).Item("EmployeeName").ToString
            End If
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveSalesmanSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SalesmanCode", SqlDbType.VarChar, 10).Value = _strSearch1Salesman
            SqlCmd.Parameters.Add("@SearchTermSalesman", SqlDbType.VarChar, 500).Value = _SearchTermSalesman
            SqlCmd.Parameters.Add("@CurrentPageSalesman", SqlDbType.Int).Value = _CurrentPageSalesman
            SqlCmd.Parameters.Add("@OrderTermSalesman", SqlDbType.VarChar, 100).Value = _OrderTermSalesman
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Salesman_RetrieveBySearch @SalesmanCode, @SearchTermSalesman, @CurrentPageSalesman, @OrderTermSalesman"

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

    Public Function RetrieveSalesmanGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTermSalesman", SqlDbType.VarChar, 500).Value = _SearchTermSalesman
            SqlCmd.Parameters.Add("@CurrentPageSalesman", SqlDbType.Int).Value = _CurrentPageSalesman
            SqlCmd.Parameters.Add("@OrderTermSalesman", SqlDbType.VarChar, 100).Value = _OrderTermSalesman
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesmanPopUpAll_RetrieveAll @SearchTermSalesman, @CurrentPageSalesman, @OrderTermSalesman"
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

    Public Function RetrieveSalesmanViewSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1Salesman
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _strSearch2Salesman
            SqlCmd.Parameters.Add("@SearchTermSalesman", SqlDbType.VarChar, 500).Value = _SearchTermSalesman
            SqlCmd.Parameters.Add("@CurrentPageSalesman", SqlDbType.Int).Value = _CurrentPageSalesman
            SqlCmd.Parameters.Add("@OrderTermSalesman", SqlDbType.VarChar, 100).Value = _OrderTermSalesman
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Salesman_RetrieveBySearch @Code, @Name, @SearchTermSalesman, @CurrentPageSalesman, @OrderTermSalesman"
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

    Public Function RetrieveSalesmanGroupSearchPopUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1Salesman
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _strSearch2Salesman
            SqlCmd.Parameters.Add("@SearchTermSalesman", SqlDbType.VarChar, 500).Value = _SearchTermSalesman
            SqlCmd.Parameters.Add("@CurrentPageSalesman", SqlDbType.Int).Value = _CurrentPageSalesman
            SqlCmd.Parameters.Add("@OrderTermSalesman", SqlDbType.VarChar, 100).Value = _OrderTermSalesman
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Salesman_Search @Code, @Name, @SearchTermSalesman, @CurrentPageSalesman, @OrderTermSalesman"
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
    Public Function RetrieveSalesmanViewXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermSalesman
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageSalesman
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermSalesman
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Salesman_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveSalesmanViewSearchXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Salesmancode", SqlDbType.VarChar, 50).Value = _strSearch1Salesman
            SqlCmd.Parameters.Add("@SalesmanName", SqlDbType.VarChar, 100).Value = _strSearch2Salesman
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermSalesman
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageSalesman
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermSalesman
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Salesman_RetrieveBySearchXLS @Salesmancode, @SalesmanName, @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function CheckSalesman(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkSales
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Salesman_Check @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_MsSalesman")) Then _ResultSalesman = SqlDr("Pk_MsSalesman")
                _PkSales = SqlDr("Pk_MsSalesman")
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

#Region "Insert"

    'Quotation
    Public Function CreateQuotation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@SalesQuotationCode", SqlDbType.VarChar, 50).Value = _SalesQuotationCode
            SqlCmd.Parameters.Add("@SalesQuotationDate", SqlDbType.DateTime).Value = _SalesQuotationDate
            SqlCmd.Parameters.Add("@Fk_MsCustomer", SqlDbType.BigInt).Value = _Fk_MsCustomer
            SqlCmd.Parameters.Add("@Fk_MsItemParent", SqlDbType.BigInt).Value = _Fk_MsItemParent
            SqlCmd.Parameters.Add("@ProjectCode", SqlDbType.VarChar, 100).Value = _ProjectCode
            SqlCmd.Parameters.Add("@ProjectName", SqlDbType.VarChar, 255).Value = _ProjectName
            SqlCmd.Parameters.Add("@Cavity", SqlDbType.VarChar, 255).Value = _Cavity
            SqlCmd.Parameters.Add("@PrintFormat", SqlDbType.VarChar, 100).Value = _PrintFormat
            SqlCmd.Parameters.Add("@DeliveryLead", SqlDbType.VarChar, 50).Value = _DeliveryLead
            SqlCmd.Parameters.Add("@DeliveryLeadTime", SqlDbType.VarChar, 50).Value = _DeliveryLeadTime
            SqlCmd.Parameters.Add("@Fk_MsCustomerContact", SqlDbType.BigInt).Value = _Fk_MsCustomerContact
            SqlCmd.Parameters.Add("@Fk_MsTemplateQuotation", SqlDbType.BigInt).Value = _Fk_MsTemplateQuotation
            SqlCmd.Parameters.Add("@Fk_MsCustomerDelivery", SqlDbType.BigInt).Value = _Fk_MsCustomerDelivery
            SqlCmd.Parameters.Add("@ValidFrom", SqlDbType.DateTime).Value = _ValidFrom
            SqlCmd.Parameters.Add("@ValidTo", SqlDbType.DateTime).Value = _ValidTo
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _Description_SQH
            SqlCmd.Parameters.Add("@QtyPerUnit", SqlDbType.Int).Value = _QtyPerUnit
            SqlCmd.Parameters.Add("@ProjProdUnitPerMonth", SqlDbType.Int).Value = _ProjProdUnitPerMonth
            SqlCmd.Parameters.Add("@QtyPerMonth", SqlDbType.Int).Value = _QtyPerMonth
            SqlCmd.Parameters.Add("@MaterialLost", SqlDbType.Decimal).Value = _MaterialLost
            SqlCmd.Parameters.Add("@TotalMaterialCost", SqlDbType.Decimal).Value = _TotalMaterialCost
            SqlCmd.Parameters.Add("@TotalPurchasePartCost", SqlDbType.Decimal).Value = _TotalPurchasePartCost
            SqlCmd.Parameters.Add("@TotalManufacturingCost", SqlDbType.Decimal).Value = _TotalManufacturingCost
            SqlCmd.Parameters.Add("@TotalSubTotal", SqlDbType.Decimal).Value = _TotalSubTotal
            SqlCmd.Parameters.Add("@TotalPackingCharge", SqlDbType.Decimal).Value = _TotalPackingCharge
            SqlCmd.Parameters.Add("@TotalOtherSpoilage", SqlDbType.Decimal).Value = _TotalOtherSpoilage
            SqlCmd.Parameters.Add("@TotalAdminChargePercent", SqlDbType.Decimal).Value = _TotalAdminChargePercent
            SqlCmd.Parameters.Add("@TotalAdminChargeValue", SqlDbType.Decimal).Value = _TotalAdminChargeValue
            SqlCmd.Parameters.Add("@TotalProfitPercent", SqlDbType.Decimal).Value = _TotalProfitPercent
            SqlCmd.Parameters.Add("@TotalProfitValue", SqlDbType.Decimal).Value = _TotalProfitValue
            SqlCmd.Parameters.Add("@TotalVtoVCost", SqlDbType.Decimal).Value = _TotalVtoVCost
            SqlCmd.Parameters.Add("@TotalVtoVAdminInput", SqlDbType.Decimal).Value = _TotalVtoVAdminInput
            SqlCmd.Parameters.Add("@TotalVtoVAdminPercent", SqlDbType.Decimal).Value = _TotalVtoVAdminPercent
            SqlCmd.Parameters.Add("@TotalVtoVAdminValue", SqlDbType.Decimal).Value = _TotalVtoVAdminValue
            SqlCmd.Parameters.Add("@TotalSuppliersTooling", SqlDbType.Decimal).Value = _TotalSuppliersTooling
            SqlCmd.Parameters.Add("@TotalTransportationCharge", SqlDbType.Decimal).Value = _TotalTransportationCharge
            SqlCmd.Parameters.Add("@TotalPriceBeforeTax", SqlDbType.Decimal).Value = _TotalPriceBeforeTax
            SqlCmd.Parameters.Add("@TotalStateTax", SqlDbType.Decimal).Value = _TotalStateTax
            SqlCmd.Parameters.Add("@TotalToolingDepreciation", SqlDbType.Decimal).Value = _TotalToolingDepreciation
            SqlCmd.Parameters.Add("@TotalPlanningCost", SqlDbType.Decimal).Value = _TotalPlanningCost
            SqlCmd.Parameters.Add("@TotalRounded", SqlDbType.Decimal).Value = _TotalRounded
            SqlCmd.Parameters.Add("@LeadTimeProduction", SqlDbType.VarChar, 100).Value = _LeadTimeProduction
            SqlCmd.Parameters.Add("@Fk_CreatorUser", SqlDbType.BigInt).Value = _Fk_CreatorUser
            SqlCmd.Parameters.Add("@CreatorPosition", SqlDbType.BigInt).Value = _CreatorPosition
            SqlCmd.Parameters.Add("@Fk_EditorUser", SqlDbType.BigInt).Value = _Fk_EditorUser
            SqlCmd.Parameters.Add("@EditorPosition", SqlDbType.BigInt).Value = _EditorPosition

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesQuotationHeader_Insert
	                                @SalesQuotationCode,
	                                @SalesQuotationDate,
	                                @Fk_MsCustomer,
	                                @Fk_MsItemParent,
	                                @ProjectCode,
	                                @ProjectName,
	                                @Cavity,
	                                @PrintFormat,
	                                @DeliveryLead,
	                                @DeliveryLeadTime,
	                                @Fk_MsCustomerContact,
	                                @Fk_MsTemplateQuotation,
	                                @Fk_MsCustomerDelivery,
	                                @ValidFrom,
	                                @ValidTo,
	                                @Description,
	                                @QtyPerUnit,
	                                @ProjProdUnitPerMonth,
	                                @QtyPerMonth,
	                                @MaterialLost,
	                                @TotalMaterialCost,
	                                @TotalPurchasePartCost,
                                    @TotalManufacturingCost,
	                                @TotalSubTotal,
	                                @TotalPackingCharge,
	                                @TotalOtherSpoilage,
	                                @TotalAdminChargePercent,
	                                @TotalAdminChargeValue,
	                                @TotalProfitPercent,
	                                @TotalProfitValue,
	                                @TotalVtoVCost,
	                                @TotalVtoVAdminInput,
	                                @TotalVtoVAdminPercent,
	                                @TotalVtoVAdminValue,
	                                @TotalSuppliersTooling,
	                                @TotalTransportationCharge,
	                                @TotalPriceBeforeTax,
	                                @TotalStateTax,
	                                @TotalToolingDepreciation,
	                                @TotalPlanningCost,
	                                @TotalRounded,
	                                @LeadTimeProduction,
	                                @Fk_CreatorUser,
	                                @CreatorPosition,
	                                @Fk_EditorUser,
	                                @EditorPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_TrSalesQuotationHeader = Convert.ToInt64(SqlDr("Result"))
            End While
            SqlDr.Close()

            If _Pk_TrSalesQuotationHeader = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            For i As Integer = 0 To _gridCurrencyColumn.Rows.Count - 1
                If Not String.IsNullOrEmpty(_gridCurrencyColumn.Rows(i).Item("Curreny_Code").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_TrSalesQuotationHeader", SqlDbType.BigInt).Value = _Pk_TrSalesQuotationHeader
                    SqlCmd.Parameters.Add("@CurrencyName", SqlDbType.VarChar, 100).Value = _gridCurrencyColumn.Rows(i).Item("Curreny_Name").ToString
                    SqlCmd.Parameters.Add("@CurrencyCode", SqlDbType.VarChar, 100).Value = _gridCurrencyColumn.Rows(i).Item("Curreny_Code").ToString
                    SqlCmd.Parameters.Add("@ValueOfRupiah", SqlDbType.VarChar, 100).Value = _gridCurrencyColumn.Rows(i).Item("ValueOfRupiah").ToString

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "SalesQuotationCurrency_Insert @Fk_TrSalesQuotationHeader, @CurrencyName, @CurrencyCode, @ValueOfRupiah"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

            For i As Integer = 0 To gridMaterialColumn.Rows.Count - 1
                If Not String.IsNullOrEmpty(gridMaterialColumn.Rows(i).Item("Fk_Material").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_TrSalesQuotationHeader", SqlDbType.BigInt).Value = _Pk_TrSalesQuotationHeader
                    SqlCmd.Parameters.Add("@Fk_MsMaterial", SqlDbType.BigInt).Value = CLng(gridMaterialColumn.Rows(i).Item("Fk_Material"))
                    SqlCmd.Parameters.Add("@Consumption", SqlDbType.VarChar, 50).Value = gridMaterialColumn.Rows(i).Item("ConsumptionMaterial").ToString
                    SqlCmd.Parameters.Add("@CurrencyCode", SqlDbType.VarChar, 50).Value = gridMaterialColumn.Rows(i).Item("CurrencyCodeMaterial").ToString
                    SqlCmd.Parameters.Add("@ValueOfRupiah", SqlDbType.VarChar, 50).Value = gridMaterialColumn.Rows(i).Item("ValueOfRupiahCurrencyMaterial").ToString
                    SqlCmd.Parameters.Add("@UnitCost", SqlDbType.VarChar, 50).Value = gridMaterialColumn.Rows(i).Item("UnitCostMaterial").ToString
                    SqlCmd.Parameters.Add("@Amount", SqlDbType.VarChar, 50).Value = gridMaterialColumn.Rows(i).Item("AmountMaterial").ToString
                    SqlCmd.Parameters.Add("@LocalImport", SqlDbType.VarChar, 50).Value = gridMaterialColumn.Rows(i).Item("LocalOrImport").ToString
                    SqlCmd.Parameters.Add("@Country", SqlDbType.VarChar, 50).Value = gridMaterialColumn.Rows(i).Item("CountryMaterial").ToString
                    SqlCmd.Parameters.Add("@AmountRp", SqlDbType.VarChar, 50).Value = gridMaterialColumn.Rows(i).Item("AmountRupiahMaterial").ToString

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "SalesQuotationMaterialCost_Insert @Fk_TrSalesQuotationHeader, @Fk_MsMaterial, @Consumption, @CurrencyCode, @ValueOfRupiah, @UnitCost, @Amount, @LocalImport, @Country, @AmountRp"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

            For i As Integer = 0 To _gridPurchasePartColumn.Rows.Count - 1
                If Not String.IsNullOrEmpty(_gridPurchasePartColumn.Rows(i).Item("Fk_PurchasePart").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_TrSalesQuotationHeader", SqlDbType.BigInt).Value = _Pk_TrSalesQuotationHeader
                    SqlCmd.Parameters.Add("@Fk_MsPurchasePart", SqlDbType.BigInt).Value = CLng(_gridPurchasePartColumn.Rows(i).Item("Fk_PurchasePart"))
                    SqlCmd.Parameters.Add("@Quantity", SqlDbType.VarChar, 100).Value = _gridPurchasePartColumn.Rows(i).Item("QuantityPurchasePart").ToString
                    SqlCmd.Parameters.Add("@CurrencyCode", SqlDbType.VarChar, 100).Value = _gridPurchasePartColumn.Rows(i).Item("CurrencyPurchasePart").ToString
                    SqlCmd.Parameters.Add("@ValueOfRupiah", SqlDbType.VarChar, 100).Value = _gridPurchasePartColumn.Rows(i).Item("ValueOfRupiahCurrencyPurchasePart").ToString
                    SqlCmd.Parameters.Add("@UnitCost", SqlDbType.VarChar, 100).Value = _gridPurchasePartColumn.Rows(i).Item("UnitCostPurchasePart").ToString
                    SqlCmd.Parameters.Add("@Amount", SqlDbType.VarChar, 100).Value = _gridPurchasePartColumn.Rows(i).Item("AmountPurchasePart").ToString
                    SqlCmd.Parameters.Add("@Country", SqlDbType.VarChar, 100).Value = _gridPurchasePartColumn.Rows(i).Item("CountryPurchasePart").ToString
                    SqlCmd.Parameters.Add("@VSN", SqlDbType.VarChar, 100).Value = _gridPurchasePartColumn.Rows(i).Item("VSN").ToString
                    SqlCmd.Parameters.Add("@SuppliersName", SqlDbType.VarChar, 100).Value = _gridPurchasePartColumn.Rows(i).Item("SupplierName").ToString

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "SalesQuotationPurchasePart_Insert @Fk_TrSalesQuotationHeader, @Fk_MsPurchasePart, @Quantity, @CurrencyCode, @ValueOfRupiah, @UnitCost, @Amount, @Country, @VSN, @SuppliersName"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

            For i As Integer = 0 To _gridManufacturingColumn.Rows.Count - 1
                If Not String.IsNullOrEmpty(_gridManufacturingColumn.Rows(i).Item("Fk_Machine").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_TrSalesQuotationHeader", SqlDbType.BigInt).Value = _Pk_TrSalesQuotationHeader
                    SqlCmd.Parameters.Add("@ProcessName", SqlDbType.VarChar, 100).Value = _gridManufacturingColumn.Rows(i).Item("ProcessName").ToString
                    SqlCmd.Parameters.Add("@Fk_MsMachine", SqlDbType.BigInt).Value = CLng(_gridManufacturingColumn.Rows(i).Item("Fk_Machine"))
                    SqlCmd.Parameters.Add("@LTProcess", SqlDbType.VarChar, 100).Value = _gridManufacturingColumn.Rows(i).Item("LTProcess").ToString
                    SqlCmd.Parameters.Add("@UnitHour", SqlDbType.VarChar, 100).Value = _gridManufacturingColumn.Rows(i).Item("UnitHour").ToString
                    SqlCmd.Parameters.Add("@UnitCost", SqlDbType.VarChar, 100).Value = _gridManufacturingColumn.Rows(i).Item("UnitCostManufacturing").ToString
                    SqlCmd.Parameters.Add("@AmountRp", SqlDbType.VarChar, 100).Value = _gridManufacturingColumn.Rows(i).Item("AmountRupiahManufacturing").ToString
                    SqlCmd.Parameters.Add("@Remark", SqlDbType.VarChar, 100).Value = _gridManufacturingColumn.Rows(i).Item("RemarkManufacturing").ToString

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "SalesQuotationManufacturingCost_Insert @Fk_TrSalesQuotationHeader, @ProcessName, @Fk_MsMachine, @LTProcess, @UnitHour, @UnitCost, @AmountRp, @Remark"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next


            For i As Integer = 0 To _gridTSColumn.Rows.Count - 1
                If Not String.IsNullOrEmpty(_gridTSColumn.Rows(i).Item("AmountRupiah_TS").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_TrSalesQuotationHeader", SqlDbType.BigInt).Value = _Pk_TrSalesQuotationHeader
                    SqlCmd.Parameters.Add("@Tool", SqlDbType.VarChar, 100).Value = _gridTSColumn.Rows(i).Item("Tool_TS").ToString
                    SqlCmd.Parameters.Add("@Location", SqlDbType.VarChar, 100).Value = _gridTSColumn.Rows(i).Item("Location_TS").ToString
                    SqlCmd.Parameters.Add("@AmountRP", SqlDbType.VarChar, 100).Value = _gridTSColumn.Rows(i).Item("AmountRupiah_TS").ToString
                    SqlCmd.Parameters.Add("@DeprQty", SqlDbType.VarChar, 100).Value = _gridTSColumn.Rows(i).Item("DeprQty_TS").ToString
                    SqlCmd.Parameters.Add("@CostPcs", SqlDbType.VarChar, 100).Value = _gridTSColumn.Rows(i).Item("CostPcs_TS").ToString

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "SelesQuotationTS_Insert @Fk_TrSalesQuotationHeader, @Tool, @Location, @AmountRP, @DeprQty, @CostPcs"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

            For i As Integer = 0 To _gridTMColumn.Rows.Count - 1
                If Not String.IsNullOrEmpty(_gridTMColumn.Rows(i).Item("AmountRupiah_TM").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_TrSalesQuotationHeader", SqlDbType.BigInt).Value = _Pk_TrSalesQuotationHeader
                    SqlCmd.Parameters.Add("@Tool", SqlDbType.VarChar, 100).Value = _gridTMColumn.Rows(i).Item("Tool_TM").ToString
                    SqlCmd.Parameters.Add("@Location", SqlDbType.VarChar, 100).Value = _gridTMColumn.Rows(i).Item("Location_TM").ToString
                    SqlCmd.Parameters.Add("@AmountRP", SqlDbType.VarChar, 100).Value = _gridTMColumn.Rows(i).Item("AmountRupiah_TM").ToString
                    SqlCmd.Parameters.Add("@DeprQty", SqlDbType.VarChar, 100).Value = _gridTMColumn.Rows(i).Item("DeprQty_TM").ToString
                    SqlCmd.Parameters.Add("@CostPcs", SqlDbType.VarChar, 100).Value = _gridTMColumn.Rows(i).Item("CostPcs_TM").ToString

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "SelesQuotationTM_Insert @Fk_TrSalesQuotationHeader, @Tool, @Location, @AmountRP, @DeprQty, @CostPcs"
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
    Public Function QuatationDeleteGrid_TS(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk_TrSalesQuotationHeader", SqlDbType.BigInt).Value = _Pk_TrSalesQuotationHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "QuatationDeleteGrid_TS @Fk_TrSalesQuotationHeader"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function EditQuotation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.VarChar, 50).Value = _Pk_TrSalesQuotationHeader
            SqlCmd.Parameters.Add("@SalesQuotationCode", SqlDbType.VarChar, 50).Value = _SalesQuotationCode
            SqlCmd.Parameters.Add("@Fk_MsCustomer", SqlDbType.BigInt).Value = _Fk_MsCustomer
            SqlCmd.Parameters.Add("@Fk_MsItemParent", SqlDbType.BigInt).Value = _Fk_MsItemParent
            SqlCmd.Parameters.Add("@ProjectCode", SqlDbType.VarChar, 100).Value = _ProjectCode
            SqlCmd.Parameters.Add("@ProjectName", SqlDbType.VarChar, 255).Value = _ProjectName
            SqlCmd.Parameters.Add("@Cavity", SqlDbType.VarChar, 255).Value = _Cavity
            SqlCmd.Parameters.Add("@PrintFormat", SqlDbType.VarChar, 100).Value = _PrintFormat
            SqlCmd.Parameters.Add("@DeliveryLead", SqlDbType.VarChar, 50).Value = _DeliveryLead
            SqlCmd.Parameters.Add("@DeliveryLeadTime", SqlDbType.VarChar, 50).Value = _DeliveryLeadTime
            SqlCmd.Parameters.Add("@Fk_MsCustomerContact", SqlDbType.BigInt).Value = _Fk_MsCustomerContact
            SqlCmd.Parameters.Add("@Fk_MsTemplateQuotation", SqlDbType.BigInt).Value = _Fk_MsTemplateQuotation
            SqlCmd.Parameters.Add("@Fk_MsCustomerDelivery", SqlDbType.BigInt).Value = _Fk_MsCustomerDelivery
            SqlCmd.Parameters.Add("@ValidFrom", SqlDbType.DateTime).Value = _ValidFrom
            SqlCmd.Parameters.Add("@ValidTo", SqlDbType.DateTime).Value = _ValidTo
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _Description_SQH
            SqlCmd.Parameters.Add("@QtyPerUnit", SqlDbType.Int).Value = _QtyPerUnit
            SqlCmd.Parameters.Add("@ProjProdUnitPerMonth", SqlDbType.Int).Value = _ProjProdUnitPerMonth
            SqlCmd.Parameters.Add("@QtyPerMonth", SqlDbType.Int).Value = _QtyPerMonth
            SqlCmd.Parameters.Add("@MaterialLost", SqlDbType.Decimal).Value = _MaterialLost
            SqlCmd.Parameters.Add("@TotalMaterialCost", SqlDbType.Decimal).Value = _TotalMaterialCost
            SqlCmd.Parameters.Add("@TotalPurchasePartCost", SqlDbType.Decimal).Value = _TotalPurchasePartCost
            SqlCmd.Parameters.Add("@TotalManufacturingCost", SqlDbType.Decimal).Value = _TotalManufacturingCost
            SqlCmd.Parameters.Add("@TotalSubTotal", SqlDbType.Decimal).Value = _TotalSubTotal
            SqlCmd.Parameters.Add("@TotalPackingCharge", SqlDbType.Decimal).Value = _TotalPackingCharge
            SqlCmd.Parameters.Add("@TotalOtherSpoilage", SqlDbType.Decimal).Value = _TotalOtherSpoilage
            SqlCmd.Parameters.Add("@TotalAdminChargePercent", SqlDbType.Decimal).Value = _TotalAdminChargePercent
            SqlCmd.Parameters.Add("@TotalAdminChargeValue", SqlDbType.Decimal).Value = _TotalAdminChargeValue
            SqlCmd.Parameters.Add("@TotalProfitPercent", SqlDbType.Decimal).Value = _TotalProfitPercent
            SqlCmd.Parameters.Add("@TotalProfitValue", SqlDbType.Decimal).Value = _TotalProfitValue
            SqlCmd.Parameters.Add("@TotalVtoVCost", SqlDbType.Decimal).Value = _TotalVtoVCost
            SqlCmd.Parameters.Add("@TotalVtoVAdminInput", SqlDbType.Decimal).Value = _TotalVtoVAdminInput
            SqlCmd.Parameters.Add("@TotalVtoVAdminPercent", SqlDbType.Decimal).Value = _TotalVtoVAdminPercent
            SqlCmd.Parameters.Add("@TotalVtoVAdminValue", SqlDbType.Decimal).Value = _TotalVtoVAdminValue
            SqlCmd.Parameters.Add("@TotalSuppliersTooling", SqlDbType.Decimal).Value = _TotalSuppliersTooling
            SqlCmd.Parameters.Add("@TotalTransportationCharge", SqlDbType.Decimal).Value = _TotalTransportationCharge
            SqlCmd.Parameters.Add("@TotalPriceBeforeTax", SqlDbType.Decimal).Value = _TotalPriceBeforeTax
            SqlCmd.Parameters.Add("@TotalStateTax", SqlDbType.Decimal).Value = _TotalStateTax
            SqlCmd.Parameters.Add("@TotalToolingDepreciation", SqlDbType.Decimal).Value = _TotalToolingDepreciation
            SqlCmd.Parameters.Add("@TotalPlanningCost", SqlDbType.Decimal).Value = _TotalPlanningCost
            SqlCmd.Parameters.Add("@TotalRounded", SqlDbType.Decimal).Value = _TotalRounded
            SqlCmd.Parameters.Add("@LeadTimeProduction", SqlDbType.VarChar, 100).Value = _LeadTimeProduction
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _Fk_EditorUser
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPosition

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesQuotation_Edit
                                    @Pk,
	                                @SalesQuotationCode,
	                                @Fk_MsCustomer,
	                                @Fk_MsItemParent,
	                                @ProjectCode,
	                                @ProjectName,
	                                @Cavity,
	                                @PrintFormat,
	                                @DeliveryLead,
	                                @DeliveryLeadTime,
	                                @Fk_MsCustomerContact,
	                                @Fk_MsTemplateQuotation,
	                                @Fk_MsCustomerDelivery,
	                                @ValidFrom,
	                                @ValidTo,
	                                @Description,
	                                @QtyPerUnit,
	                                @ProjProdUnitPerMonth,
	                                @QtyPerMonth,
	                                @MaterialLost,
	                                @TotalMaterialCost,
	                                @TotalPurchasePartCost,
                                    @TotalManufacturingCost,
	                                @TotalSubTotal,
	                                @TotalPackingCharge,
	                                @TotalOtherSpoilage,
	                                @TotalAdminChargePercent,
	                                @TotalAdminChargeValue,
	                                @TotalProfitPercent,
	                                @TotalProfitValue,
	                                @TotalVtoVCost,
	                                @TotalVtoVAdminInput,
	                                @TotalVtoVAdminPercent,
	                                @TotalVtoVAdminValue,
	                                @TotalSuppliersTooling,
	                                @TotalTransportationCharge,
	                                @TotalPriceBeforeTax,
	                                @TotalStateTax,
	                                @TotalToolingDepreciation,
	                                @TotalPlanningCost,
	                                @TotalRounded,
	                                @LeadTimeProduction,
	                                @PIC,
	                                @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_TrSalesQuotationHeader = Convert.ToInt64(SqlDr("Result"))
            End While
            SqlDr.Close()

            If _Pk_TrSalesQuotationHeader = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            For i As Integer = 0 To _gridCurrencyColumn.Rows.Count - 1
                If Not String.IsNullOrEmpty(_gridCurrencyColumn.Rows(i).Item("Curreny_Code").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_TrSalesQuotationHeader", SqlDbType.BigInt).Value = _Pk_TrSalesQuotationHeader
                    SqlCmd.Parameters.Add("@CurrencyName", SqlDbType.VarChar, 100).Value = _gridCurrencyColumn.Rows(i).Item("Curreny_Name").ToString
                    SqlCmd.Parameters.Add("@CurrencyCode", SqlDbType.VarChar, 100).Value = _gridCurrencyColumn.Rows(i).Item("Curreny_Code").ToString
                    SqlCmd.Parameters.Add("@ValueOfRupiah", SqlDbType.VarChar, 100).Value = _gridCurrencyColumn.Rows(i).Item("ValueOfRupiah").ToString

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "SalesQuotationCurrency_Insert @Fk_TrSalesQuotationHeader, @CurrencyName, @CurrencyCode, @ValueOfRupiah"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

            For i As Integer = 0 To gridMaterialColumn.Rows.Count - 1
                If Not String.IsNullOrEmpty(gridMaterialColumn.Rows(i).Item("Fk_Material").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_TrSalesQuotationHeader", SqlDbType.BigInt).Value = _Pk_TrSalesQuotationHeader
                    SqlCmd.Parameters.Add("@Fk_MsMaterial", SqlDbType.BigInt).Value = CLng(gridMaterialColumn.Rows(i).Item("Fk_Material"))
                    SqlCmd.Parameters.Add("@Consumption", SqlDbType.VarChar, 50).Value = gridMaterialColumn.Rows(i).Item("ConsumptionMaterial").ToString
                    SqlCmd.Parameters.Add("@CurrencyCode", SqlDbType.VarChar, 50).Value = gridMaterialColumn.Rows(i).Item("CurrencyCodeMaterial").ToString
                    SqlCmd.Parameters.Add("@ValueOfRupiah", SqlDbType.VarChar, 50).Value = gridMaterialColumn.Rows(i).Item("ValueOfRupiahCurrencyMaterial").ToString
                    SqlCmd.Parameters.Add("@UnitCost", SqlDbType.VarChar, 50).Value = gridMaterialColumn.Rows(i).Item("UnitCostMaterial").ToString
                    SqlCmd.Parameters.Add("@Amount", SqlDbType.VarChar, 50).Value = gridMaterialColumn.Rows(i).Item("AmountMaterial").ToString
                    SqlCmd.Parameters.Add("@LocalImport", SqlDbType.VarChar, 50).Value = gridMaterialColumn.Rows(i).Item("LocalOrImport").ToString
                    SqlCmd.Parameters.Add("@Country", SqlDbType.VarChar, 50).Value = gridMaterialColumn.Rows(i).Item("CountryMaterial").ToString
                    SqlCmd.Parameters.Add("@AmountRp", SqlDbType.VarChar, 50).Value = gridMaterialColumn.Rows(i).Item("AmountRupiahMaterial").ToString

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "SalesQuotationMaterialCost_Insert @Fk_TrSalesQuotationHeader, @Fk_MsMaterial, @Consumption, @CurrencyCode, @ValueOfRupiah, @UnitCost, @Amount, @LocalImport, @Country, @AmountRp"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

            For i As Integer = 0 To _gridPurchasePartColumn.Rows.Count - 1
                If Not String.IsNullOrEmpty(_gridPurchasePartColumn.Rows(i).Item("Fk_PurchasePart").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_TrSalesQuotationHeader", SqlDbType.BigInt).Value = _Pk_TrSalesQuotationHeader
                    SqlCmd.Parameters.Add("@Fk_MsPurchasePart", SqlDbType.BigInt).Value = CLng(_gridPurchasePartColumn.Rows(i).Item("Fk_PurchasePart"))
                    SqlCmd.Parameters.Add("@Quantity", SqlDbType.VarChar, 100).Value = _gridPurchasePartColumn.Rows(i).Item("QuantityPurchasePart").ToString
                    SqlCmd.Parameters.Add("@CurrencyCode", SqlDbType.VarChar, 100).Value = _gridPurchasePartColumn.Rows(i).Item("CurrencyPurchasePart").ToString
                    SqlCmd.Parameters.Add("@ValueOfRupiah", SqlDbType.VarChar, 100).Value = _gridPurchasePartColumn.Rows(i).Item("ValueOfRupiahCurrencyPurchasePart").ToString
                    SqlCmd.Parameters.Add("@UnitCost", SqlDbType.VarChar, 100).Value = _gridPurchasePartColumn.Rows(i).Item("UnitCostPurchasePart").ToString
                    SqlCmd.Parameters.Add("@Amount", SqlDbType.VarChar, 100).Value = _gridPurchasePartColumn.Rows(i).Item("AmountPurchasePart").ToString
                    SqlCmd.Parameters.Add("@Country", SqlDbType.VarChar, 100).Value = _gridPurchasePartColumn.Rows(i).Item("CountryPurchasePart").ToString
                    SqlCmd.Parameters.Add("@VSN", SqlDbType.VarChar, 100).Value = _gridPurchasePartColumn.Rows(i).Item("VSN").ToString
                    SqlCmd.Parameters.Add("@SuppliersName", SqlDbType.VarChar, 100).Value = _gridPurchasePartColumn.Rows(i).Item("SupplierName").ToString

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "SalesQuotationPurchasePart_Insert @Fk_TrSalesQuotationHeader, @Fk_MsPurchasePart, @Quantity, @CurrencyCode, @ValueOfRupiah, @UnitCost, @Amount, @Country, @VSN, @SuppliersName"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

            For i As Integer = 0 To _gridManufacturingColumn.Rows.Count - 1
                If Not String.IsNullOrEmpty(_gridManufacturingColumn.Rows(i).Item("Fk_Machine").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_TrSalesQuotationHeader", SqlDbType.BigInt).Value = _Pk_TrSalesQuotationHeader
                    SqlCmd.Parameters.Add("@ProcessName", SqlDbType.VarChar, 100).Value = _gridManufacturingColumn.Rows(i).Item("ProcessName").ToString
                    SqlCmd.Parameters.Add("@Fk_MsMachine", SqlDbType.BigInt).Value = CLng(_gridManufacturingColumn.Rows(i).Item("Fk_Machine"))
                    SqlCmd.Parameters.Add("@LTProcess", SqlDbType.VarChar, 100).Value = _gridManufacturingColumn.Rows(i).Item("LTProcess").ToString
                    SqlCmd.Parameters.Add("@UnitHour", SqlDbType.VarChar, 100).Value = _gridManufacturingColumn.Rows(i).Item("UnitHour").ToString
                    SqlCmd.Parameters.Add("@UnitCost", SqlDbType.VarChar, 100).Value = _gridManufacturingColumn.Rows(i).Item("UnitCostManufacturing").ToString
                    SqlCmd.Parameters.Add("@AmountRp", SqlDbType.VarChar, 100).Value = _gridManufacturingColumn.Rows(i).Item("AmountRupiahManufacturing").ToString
                    SqlCmd.Parameters.Add("@Remark", SqlDbType.VarChar, 100).Value = _gridManufacturingColumn.Rows(i).Item("RemarkManufacturing").ToString

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "SalesQuotationManufacturingCost_Insert @Fk_TrSalesQuotationHeader, @ProcessName, @Fk_MsMachine, @LTProcess, @UnitHour, @UnitCost, @AmountRp, @Remark"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

            For i As Integer = 0 To _gridTSColumn.Rows.Count - 1
                If Not String.IsNullOrEmpty(_gridTSColumn.Rows(i).Item("AmountRupiah_TS").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_TrSalesQuotationHeader", SqlDbType.BigInt).Value = _Pk_TrSalesQuotationHeader
                    SqlCmd.Parameters.Add("@Tool", SqlDbType.VarChar, 100).Value = _gridTSColumn.Rows(i).Item("Tool_TS").ToString
                    SqlCmd.Parameters.Add("@Location", SqlDbType.VarChar, 100).Value = _gridTSColumn.Rows(i).Item("Location_TS").ToString
                    SqlCmd.Parameters.Add("@AmountRP", SqlDbType.VarChar, 100).Value = _gridTSColumn.Rows(i).Item("AmountRupiah_TS").ToString
                    SqlCmd.Parameters.Add("@DeprQty", SqlDbType.VarChar, 100).Value = _gridTSColumn.Rows(i).Item("DeprQty_TS").ToString
                    SqlCmd.Parameters.Add("@CostPcs", SqlDbType.VarChar, 100).Value = _gridTSColumn.Rows(i).Item("CostPcs_TS").ToString

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "SelesQuotationTS_Insert @Fk_TrSalesQuotationHeader, @Tool, @Location, @AmountRP, @DeprQty, @CostPcs"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next


            For i As Integer = 0 To _gridTMColumn.Rows.Count - 1
                If Not String.IsNullOrEmpty(_gridTMColumn.Rows(i).Item("AmountRupiah_TM").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_TrSalesQuotationHeader", SqlDbType.BigInt).Value = _Pk_TrSalesQuotationHeader
                    SqlCmd.Parameters.Add("@Tool", SqlDbType.VarChar, 100).Value = _gridTMColumn.Rows(i).Item("Tool_TM").ToString
                    SqlCmd.Parameters.Add("@Location", SqlDbType.VarChar, 100).Value = _gridTMColumn.Rows(i).Item("Location_TM").ToString
                    SqlCmd.Parameters.Add("@AmountRP", SqlDbType.VarChar, 100).Value = _gridTMColumn.Rows(i).Item("AmountRupiah_TM").ToString
                    SqlCmd.Parameters.Add("@DeprQty", SqlDbType.VarChar, 100).Value = _gridTMColumn.Rows(i).Item("DeprQty_TM").ToString
                    SqlCmd.Parameters.Add("@CostPcs", SqlDbType.VarChar, 100).Value = _gridTMColumn.Rows(i).Item("CostPcs_TM").ToString

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "SelesQuotationTM_Insert @Fk_TrSalesQuotationHeader, @Tool, @Location, @AmountRP, @DeprQty, @CostPcs"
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


    'Sales Order
    Public Function CreateSalesOrder(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc

            SqlCmd.Parameters.Add("@SONo", SqlDbType.VarChar, 50).Value = _SONo

            SqlCmd.Parameters.Add("@PONo", SqlDbType.VarChar, 50).Value = _PONO
            SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _FkCurrency
            SqlCmd.Parameters.Add("@FkCustomer", SqlDbType.BigInt).Value = _FkCustomer
            SqlCmd.Parameters.Add("@FkSalesman", SqlDbType.BigInt).Value = _FkSalesman
            SqlCmd.Parameters.Add("@PaymentTermSO", SqlDbType.VarChar, 50).Value = _PaymentTermSO
            SqlCmd.Parameters.Add("@TermDaysSO", SqlDbType.Int).Value = _TermDaysSO
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _DescriptionSalesOrder
            SqlCmd.Parameters.Add("@TotalSO", SqlDbType.Decimal).Value = _TotalSO

            SqlCmd.Parameters.Add("@PPNSO", SqlDbType.Decimal).Value = _PPNSO
            SqlCmd.Parameters.Add("@PPNValueSO", SqlDbType.Decimal).Value = _PPNValueSO
            SqlCmd.Parameters.Add("@GrandTotalSO", SqlDbType.Decimal).Value = _GrandTotalSO


            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionSO
            SqlCmd.Parameters.Add("@PICSO", SqlDbType.BigInt).Value = _PICBySO


            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesOrder_Insert @SONo,@PONo,@FkCurrency,@FkCustomer,@FkSalesman,@PaymentTermSO,@TermDaysSO,@Description,@TotalSO,@PPNSO,@PPNValueSO,@GrandTotalSO,@PICPosition,@PICSO"


            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkSalesOrder = Convert.ToInt64(SqlDr("Result"))
            End While
            SqlDr.Close()

            If _PkSalesOrder = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            For i As Integer = 0 To _DtDetail.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc

                SqlCmd.Parameters.Add("@FKSalesOrder", SqlDbType.BigInt).Value = CLng(_PkSalesOrder)

                SqlCmd.Parameters.Add("@FkQuotation", SqlDbType.BigInt).Value = CLng(_DtDetail.Rows(i).Item("Fk_TrSalesQuotationHeader"))
                SqlCmd.Parameters.Add("@Fk_MsItem", SqlDbType.BigInt).Value = CLng(_DtDetail.Rows(i).Item("Fk_MsItem"))
                SqlCmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = CInt(_DtDetail.Rows(i).Item("Quantity"))
                SqlCmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = CDec(_DtDetail.Rows(i).Item("Price"))
                SqlCmd.Parameters.Add("@Discount", SqlDbType.Decimal).Value = CDec(_DtDetail.Rows(i).Item("Discount"))
                SqlCmd.Parameters.Add("@SubTotal", SqlDbType.Decimal).Value = CDec(_DtDetail.Rows(i).Item("SubTotal"))
                SqlCmd.Parameters.Add("@DeliveryDate", SqlDbType.DateTime).Value = CDate(_DtDetail.Rows(i).Item("DeliveryDate"))

                SqlCmd.Parameters.Add("@DeliverySO", SqlDbType.VarChar, 255).Value = _DtDetail.Rows(i).Item("DeliverySalesOrder").ToString
                SqlCmd.Parameters.Add("@DescriptionDetailSO", SqlDbType.VarChar, 255).Value = _DtDetail.Rows(i).Item("DescriptionDetailSO").ToString

                SqlCmd.Parameters.Add("@FkMsUOM", SqlDbType.BigInt).Value = CLng(_DtDetail.Rows(i).Item("Fk_MsUOM"))
                SqlCmd.Parameters.Add("@FkMsApplication", SqlDbType.BigInt).Value = CLng(_DtDetail.Rows(i).Item("Fk_MsApplication"))

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "SalesOrderDetail_Insert @FKSalesOrder,@FkQuotation, @Fk_MsItem, @Quantity, @Price,@Discount,@SubTotal,@DeliveryDate,@DeliverySO,@DescriptionDetailSO,@FkMsUOM,@FkMsApplication"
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
    Public Function CreateSalesman(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@SalesmanCode", SqlDbType.VarChar, 10).Value = _SalesmanCode
            SqlCmd.Parameters.Add("@TypeSalesman", SqlDbType.VarChar, 10).Value = _SalesmanType
            SqlCmd.Parameters.Add("@Fk_Employee", SqlDbType.BigInt).Value = _FkEmployeeSalesman
            SqlCmd.Parameters.Add("@SalesmanName", SqlDbType.VarChar, 50).Value = _Salesmanname
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBySalesman
            SqlCmd.Parameters.Add("@DescriptionSalesman", SqlDbType.VarChar, 50).Value = _DescriptionSalesman
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Salesman_Insert @SalesmanCode,@TypeSalesman,@Fk_Employee,@SalesmanName,@PIC ,@DescriptionSalesman"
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
    'Customer'
    Public Function CreateCustomer(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim Sqldr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@CustomerCode", SqlDbType.VarChar, 20).Value = _CustCode
            SqlCmd.Parameters.Add("@CustomerName", SqlDbType.VarChar, 50).Value = _CustName
            SqlCmd.Parameters.Add("@NPWPNo", SqlDbType.VarChar, 50).Value = _CustNPWPNo
            SqlCmd.Parameters.Add("@NPWPName", SqlDbType.VarChar, 50).Value = _CustNPWPName
            SqlCmd.Parameters.Add("@NPWPAddress", SqlDbType.VarChar, 100).Value = _CustNPWPAddress
            SqlCmd.Parameters.Add("@NIK", SqlDbType.VarChar, 30).Value = _NikCust
            SqlCmd.Parameters.Add("@CustType", SqlDbType.VarChar, 50).Value = _CustType
            SqlCmd.Parameters.Add("@FkCategory", SqlDbType.BigInt).Value = _FkCategory
            SqlCmd.Parameters.Add("@PPN", SqlDbType.Bit).Value = _CustVAT
            SqlCmd.Parameters.Add("@Score", SqlDbType.VarChar, 50).Value = _CustScore
            SqlCmd.Parameters.Add("@WebSite", SqlDbType.VarChar, 50).Value = _CustWebSite
            SqlCmd.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = _CustEmail
            SqlCmd.Parameters.Add("@PaymentTerm", SqlDbType.VarChar, 50).Value = _CustPaymentTerm
            SqlCmd.Parameters.Add("@ReceivableLimit", SqlDbType.Decimal).Value = _CustReceivableLimit
            SqlCmd.Parameters.Add("@BlackList", SqlDbType.Bit).Value = _CustBlackList
            SqlCmd.Parameters.Add("@Reason", SqlDbType.VarChar, 255).Value = _Reason
            SqlCmd.Parameters.Add("@Print", SqlDbType.VarChar, 30).Value = _PrintType
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _DescriptionCust
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByCust
            SqlCmd.Parameters.Add("@Term", SqlDbType.Int).Value = _TermDays
            SqlCmd.Parameters.Add("@FkCoaCust", SqlDbType.BigInt).Value = _FkCoaCust
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Customer_Insert @CustomerCode,@CustomerName,"
            SqlCmd.CommandText += "@NPWPNo,@NPWPName,@NPWPAddress,@NIK,@CustType,@FkCategory,@PPN,"
            SqlCmd.CommandText += "@Score,@WebSite,@Email,@PaymentTerm,@ReceivableLimit,@BlackList,@Reason,@Print,@Description,@PIC,@Term, @FkCoaCust"
            SqlCmd.Connection = SqlConn
            Sqldr = SqlCmd.ExecuteReader()


            While Sqldr.Read
                If Not IsDBNull(Sqldr("Result")) Then _PkMsCustomer = Sqldr("Result")
            End While

            Sqldr.Close()

            For i As Integer = 0 To _dtContact.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtContact.Rows(i).Item("ContactName").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@FK", SqlDbType.BigInt).Value = _PkMsCustomer
                    SqlCmd.Parameters.Add("@Contact", SqlDbType.VarChar, 50).Value = _dtContact.Rows(i).Item("ContactName").ToString()
                    SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value = _dtContact.Rows(i).Item("Phone").ToString()
                    SqlCmd.Parameters.Add("@Fax", SqlDbType.VarChar, 20).Value = _dtContact.Rows(i).Item("Fax").ToString()
                    SqlCmd.Parameters.Add("@Mobile", SqlDbType.VarChar, 20).Value = _dtContact.Rows(i).Item("Mobile").ToString()
                    SqlCmd.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = _dtContact.Rows(i).Item("Email").ToString()
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "CustomerContact_Insert @FK, @Contact,@Phone, @Fax, @Mobile, @Email"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If

            Next

            For i As Integer = 0 To _dtAddress.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtAddress.Rows(i).Item("Address").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@FK", SqlDbType.BigInt).Value = _PkMsCustomer
                    SqlCmd.Parameters.Add("@Address", SqlDbType.VarChar, 100).Value = _dtAddress.Rows(i).Item("Address").ToString()
                    SqlCmd.Parameters.Add("@Address1", SqlDbType.VarChar, 5).Value = _dtAddress.Rows(i).Item("RT").ToString()
                    SqlCmd.Parameters.Add("@RW", SqlDbType.VarChar, 5).Value = _dtAddress.Rows(i).Item("RW").ToString()
                    SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value = _dtAddress.Rows(i).Item("Phone").ToString()
                    SqlCmd.Parameters.Add("@Fax", SqlDbType.VarChar, 10).Value = _dtAddress.Rows(i).Item("Fax").ToString()
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "CustomerAddress_Insert @FK, @Address,@Address1,@RW,@Phone, @Fax"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

            For i As Integer = 0 To _dtOffice.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtOffice.Rows(i).Item("Address").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@FK", SqlDbType.BigInt).Value = _PkMsCustomer
                    SqlCmd.Parameters.Add("@AddressOffice", SqlDbType.VarChar, 100).Value = _dtOffice.Rows(i).Item("Address").ToString()
                    SqlCmd.Parameters.Add("@Address1", SqlDbType.VarChar, 5).Value = _dtOffice.Rows(i).Item("RT").ToString()
                    SqlCmd.Parameters.Add("@RW", SqlDbType.VarChar, 5).Value = _dtOffice.Rows(i).Item("RW").ToString()
                    SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value = _dtOffice.Rows(i).Item("Phone").ToString()
                    SqlCmd.Parameters.Add("@Fax", SqlDbType.VarChar, 10).Value = _dtOffice.Rows(i).Item("Fax").ToString()
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "CustomerOffice_Insert @FK, @AddressOffice,@Address1,@RW,@Phone, @Fax"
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
    Public Function CreateCustCat(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@CustCatCode", SqlDbType.VarChar, 50).Value = _CustCatCode
            SqlCmd.Parameters.Add("@CustCatName", SqlDbType.VarChar, -1).Value = _CustCatName
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PIC
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 50).Value = _Description
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CustCat_Insert @CustCatCode,@CustCatName, @PIC,@Description" ', @PICBranch, @PICPosition"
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
    'sales Order

    Public Function EditSalesOrder(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try

            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkSalesOrder

            SqlCmd.Parameters.Add("@PONo", SqlDbType.VarChar, 50).Value = _PONO
            SqlCmd.Parameters.Add("@FkCurrencySO", SqlDbType.BigInt).Value = _FkCurrency
            SqlCmd.Parameters.Add("@FkCustomerSO", SqlDbType.BigInt).Value = _FkCustomer
            SqlCmd.Parameters.Add("@FkSalesmanSO", SqlDbType.BigInt).Value = _FkSalesman
            SqlCmd.Parameters.Add("@PaymentTermSO", SqlDbType.VarChar, 50).Value = _PaymentTermSO
            SqlCmd.Parameters.Add("@TermDaysSO", SqlDbType.Int).Value = _TermDaysSO
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _DescriptionSalesOrder
            SqlCmd.Parameters.Add("@TotalSO", SqlDbType.Decimal).Value = _TotalSO
            SqlCmd.Parameters.Add("@PPNSO", SqlDbType.Decimal).Value = _PPNSO
            SqlCmd.Parameters.Add("@PPNValueSO", SqlDbType.Decimal).Value = _PPNValueSO
            SqlCmd.Parameters.Add("@GrandTotalSO", SqlDbType.Decimal).Value = _GrandTotalSO

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBySO
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionSO


            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesOrder_Edit @Pk, @PONo, @FkCurrencySO, @FkCustomerSO,@FkSalesmanSO,@PaymentTermSO, " &
                                    "@TermDaysSO,@Description,@TotalSO,@PPNSO,@PPNValueSO,@GrandTotalSO,@PIC,@PICPosition"


            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkSalesOrder = SqlDr("Result")
            End While
            SqlDr.Close()

            If _PkSalesOrder = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkSalesOrder", SqlDbType.BigInt).Value = _PkSalesOrder
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesOrderDetail_Delete @FkSalesOrder"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()


            For i As Integer = 0 To _DtDetail.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc

                SqlCmd.Parameters.Add("@FKSalesOrder", SqlDbType.BigInt).Value = CLng(_PkSalesOrder)

                SqlCmd.Parameters.Add("@FkQuotation", SqlDbType.BigInt).Value = CLng(_DtDetail.Rows(i).Item("Fk_TrSalesQuotationHeader"))
                SqlCmd.Parameters.Add("@Fk_MsItem", SqlDbType.BigInt).Value = CLng(_DtDetail.Rows(i).Item("Fk_MsItem"))
                SqlCmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = CInt(_DtDetail.Rows(i).Item("Quantity"))
                SqlCmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = CDec(_DtDetail.Rows(i).Item("Price"))
                SqlCmd.Parameters.Add("@Discount", SqlDbType.Decimal).Value = CDec(_DtDetail.Rows(i).Item("Discount"))
                SqlCmd.Parameters.Add("@SubTotal", SqlDbType.Decimal).Value = CDec(_DtDetail.Rows(i).Item("SubTotal"))
                SqlCmd.Parameters.Add("@DeliveryDate", SqlDbType.DateTime).Value = CDate(_DtDetail.Rows(i).Item("DeliveryDate"))

                SqlCmd.Parameters.Add("@DeliverySO", SqlDbType.VarChar, 255).Value = _DtDetail.Rows(i).Item("DeliverySalesOrder").ToString
                SqlCmd.Parameters.Add("@DescriptionDetailSO", SqlDbType.VarChar, 255).Value = _DtDetail.Rows(i).Item("DescriptionDetailSO").ToString

                SqlCmd.Parameters.Add("@FkMsUOM", SqlDbType.BigInt).Value = CLng(If(_DtDetail.Rows(i).Item("Fk_MsUOM") = "", 0, _DtDetail.Rows(i).Item("Fk_MsUOM")))
                SqlCmd.Parameters.Add("@FkMsApplication", SqlDbType.BigInt).Value = CLng(_DtDetail.Rows(i).Item("Fk_MsApplication"))

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "SalesOrderDetail_Insert @FKSalesOrder,@FkQuotation, @Fk_MsItem, @Quantity, @Price,@Discount,@SubTotal,@DeliveryDate,@DeliverySO,@DescriptionDetailSO,@FkMsUOM,@FkMsApplication"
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


    'Quotation
    'Public Function EditQuotation(ByRef strErrorMessage As String) As Boolean
    'Dim SqlConn As New SqlConnection(_IBSConnectionString)
    'Dim SqlTransc As SqlTransaction
    'Dim SqlCmd As New SqlCommand
    'Dim SqlDr As SqlDataReader
    'Try

    '    SqlConn.Open()
    '    SqlTransc = SqlConn.BeginTransaction
    '    SqlCmd.Transaction = SqlTransc
    '    SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkQuotation
    '    SqlCmd.Parameters.Add("@SQCode", SqlDbType.VarChar, 50).Value = _QuotationCode
    '    SqlCmd.Parameters.Add("@FkCustomerSQ", SqlDbType.BigInt).Value = _FkCustomerSQ
    '    SqlCmd.Parameters.Add("@FkItemSQ", SqlDbType.BigInt).Value = _FkItemSQ
    '    SqlCmd.Parameters.Add("@Weight", SqlDbType.Decimal).Value = _Weight
    '    SqlCmd.Parameters.Add("@Density", SqlDbType.Decimal).Value = _Density
    '    SqlCmd.Parameters.Add("@VolumeMonth", SqlDbType.Decimal).Value = _VolumeMonth
    '    SqlCmd.Parameters.Add("@ProjectCode", SqlDbType.VarChar, 50).Value = _ProjectCode
    '    SqlCmd.Parameters.Add("@ProjectName", SqlDbType.VarChar, 50).Value = _ProjectName
    '    SqlCmd.Parameters.Add("@FkTemplate", SqlDbType.BigInt).Value = _FkTemplateSQ
    '    SqlCmd.Parameters.Add("@PrintFormat", SqlDbType.VarChar, 50).Value = _PrintFormat

    '    SqlCmd.Parameters.Add("@PaymentTerm", SqlDbType.VarChar, 50).Value = _PaymentTerm

    '    SqlCmd.Parameters.Add("@TermDays", SqlDbType.Int).Value = _TermDays

    '    SqlCmd.Parameters.Add("@DelLead", SqlDbType.Int).Value = _DeliveryLead
    '    SqlCmd.Parameters.Add("@DelLeadTime", SqlDbType.VarChar, 50).Value = _DeliveryLeadTime

    '    SqlCmd.Parameters.Add("@ContactSQ", SqlDbType.VarChar, 100).Value = _CustomerContactSQ
    '    SqlCmd.Parameters.Add("@DeliverySQ", SqlDbType.VarChar, 500).Value = _CustomerDeliverySQ
    '    SqlCmd.Parameters.Add("@DescriptionSQ", SqlDbType.VarChar, 255).Value = _DescriptionQuotation
    '    SqlCmd.Parameters.Add("@USDCurrency", SqlDbType.Decimal).Value = _USDCurrency
    '    SqlCmd.Parameters.Add("@MachineCostHour", SqlDbType.Decimal).Value = _MachineCostHour
    '    SqlCmd.Parameters.Add("@MaterialLoss", SqlDbType.Decimal).Value = _MaterialLoss
    '    SqlCmd.Parameters.Add("@Profit", SqlDbType.Decimal).Value = _Profit

    '    SqlCmd.Parameters.Add("@TotalMaterial", SqlDbType.Decimal).Value = _TotalMaterial
    '    SqlCmd.Parameters.Add("@AllowedMaterial", SqlDbType.Bit).Value = _TotalMaterialAllowed
    '    SqlCmd.Parameters.Add("@TotalPurchaseParts", SqlDbType.Decimal).Value = _TotalPurchaseParts
    '    SqlCmd.Parameters.Add("@AllowedParts", SqlDbType.Bit).Value = _TotalPurchasePartsAllowed
    '    SqlCmd.Parameters.Add("@TotalProcess", SqlDbType.Decimal).Value = _TotalProcess
    '    SqlCmd.Parameters.Add("@AllowedProcess", SqlDbType.Bit).Value = _TotalProcessAllowed
    '    SqlCmd.Parameters.Add("@SubtotalSQ", SqlDbType.Decimal).Value = _SubtotalSQ
    '    SqlCmd.Parameters.Add("@TotalProfit", SqlDbType.Decimal).Value = _TotalProfit
    '    SqlCmd.Parameters.Add("@TotalOther", SqlDbType.Decimal).Value = _TotalOther
    '    SqlCmd.Parameters.Add("@BeforeTooling", SqlDbType.Decimal).Value = _PriceBeforeTooling

    '    SqlCmd.Parameters.Add("@TotalTooling", SqlDbType.Decimal).Value = _TotalTooling
    '    SqlCmd.Parameters.Add("@BeforeTax", SqlDbType.Decimal).Value = _PriceBeforeTax
    '    SqlCmd.Parameters.Add("@Tax", SqlDbType.Decimal).Value = _Tax

    '    SqlCmd.Parameters.Add("@TotalQuotation", SqlDbType.Decimal).Value = _TotalQuotation

    '    SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByQuotation
    '    SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionSQ

    '    SqlCmd.Parameters.Add("@ValidFrom", SqlDbType.DateTime).Value = _ValidFrom
    '    SqlCmd.Parameters.Add("@ValidTo", SqlDbType.DateTime).Value = _ValidTo

    '    SqlCmd.Parameters.Add("@MachineType", SqlDbType.VarChar, 20).Value = _MachineType
    '    SqlCmd.Parameters.Add("@CavityNo", SqlDbType.VarChar, 20).Value = _CavityNo

    '    SqlCmd.CommandType = CommandType.Text
    '    SqlCmd.CommandText = "SalesQuotation_Edit @Pk, @SQCode, @FkCustomerSQ, @FkItemSQ,@Weight,@Density, @VolumeMonth,@ProjectCode, " &
    '                            "@ProjectName,@FkTemplate,@PrintFormat,@PaymentTerm,@TermDays,@DelLead,@DelLeadTime,@ContactSQ, " &
    '                            "@DeliverySQ,@DescriptionSQ,@USDCurrency,@MachineCostHour,@MaterialLoss,@Profit,@TotalMaterial, " &
    '                            "@AllowedMaterial, @TotalPurchaseParts,@AllowedParts,@TotalProcess,@AllowedProcess,@SubtotalSQ, " &
    '                            "@TotalProfit, @TotalOther,@BeforeTooling,@TotalTooling,@BeforeTax,@Tax,@TotalQuotation,@PIC,@PICPosition,@ValidFrom,@ValidTo,@MachineType,@CavityNo"


    '    SqlCmd.Connection = SqlConn
    '    SqlCmd.ExecuteNonQuery()
    '    SqlDr = SqlCmd.ExecuteReader

    '    While SqlDr.Read
    '        If Not IsDBNull(SqlDr("Result")) Then _PkQuotation = SqlDr("Result")
    '    End While
    '    SqlDr.Close()

    '    If _PkQuotation = 0 Then
    '        Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
    '    End If

    '    SqlCmd = New SqlCommand
    '    SqlCmd.Transaction = SqlTransc
    '    SqlCmd.Parameters.Add("@FkQuotation", SqlDbType.BigInt).Value = _PkQuotation
    '    SqlCmd.CommandType = CommandType.Text
    '    SqlCmd.CommandText = "SalesQuotationDetailMaterial_Delete @FkQuotation"
    '    SqlCmd.Connection = SqlConn
    '    SqlCmd.ExecuteNonQuery()


    '    For i As Integer = 0 To _dtMaterialSQ.Rows.Count - 1
    '        If Not String.IsNullOrEmpty(_dtMaterialSQ.Rows(i).Item("Fk_MsMaterial").ToString) Then
    '            SqlCmd = New SqlCommand
    '            SqlCmd.Transaction = SqlTransc
    '            SqlCmd.Parameters.Add("@FkQuotation", SqlDbType.BigInt).Value = _PkQuotation
    '            SqlCmd.Parameters.Add("@FkBOMMaterial", SqlDbType.BigInt).Value = _dtMaterialSQ.Rows(i).Item("Fk_MsMaterial").ToString
    '            SqlCmd.Parameters.Add("@QtyMaterial", SqlDbType.Decimal).Value = _dtMaterialSQ.Rows(i).Item("QuantityMaterial").ToString
    '            SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _dtMaterialSQ.Rows(i).Item("Fk_MsCurrency").ToString
    '            SqlCmd.Parameters.Add("@CostPiece", SqlDbType.Decimal).Value = _dtMaterialSQ.Rows(i).Item("CostPiece").ToString
    '            SqlCmd.Parameters.Add("@MaterialValue", SqlDbType.Decimal).Value = _dtMaterialSQ.Rows(i).Item("MaterialValue").ToString

    '            SqlCmd.CommandType = CommandType.Text
    '            SqlCmd.CommandText = "SalesQuotationDetailMaterial_Insert @FkQuotation, @FkBOMMaterial, @QtyMaterial, @FkCurrency, @CostPiece,@MaterialValue"
    '            SqlCmd.Connection = SqlConn
    '            SqlCmd.ExecuteNonQuery()
    '        End If

    '    Next



    '    SqlCmd = New SqlCommand
    '    SqlCmd.Transaction = SqlTransc
    '    SqlCmd.Parameters.Add("@FkQuotation", SqlDbType.BigInt).Value = _PkQuotation
    '    SqlCmd.CommandType = CommandType.Text
    '    SqlCmd.CommandText = "SalesQuotationDetailPart_Delete @FkQuotation"
    '    SqlCmd.Connection = SqlConn
    '    SqlCmd.ExecuteNonQuery()



    '    For i As Integer = 0 To _dtPartSQ.Rows.Count - 1
    '        If Not String.IsNullOrEmpty(_dtPartSQ.Rows(i).Item("Fk_MsPurchasePart").ToString) Then
    '            SqlCmd = New SqlCommand
    '            SqlCmd.Transaction = SqlTransc
    '            SqlCmd.Parameters.Add("@FkQuotation", SqlDbType.BigInt).Value = _PkQuotation
    '            SqlCmd.Parameters.Add("@FkPurchasePart", SqlDbType.BigInt).Value = _dtPartSQ.Rows(i).Item("Fk_MsPurchasePart").ToString
    '            SqlCmd.Parameters.Add("@QtyPart", SqlDbType.Int).Value = _dtPartSQ.Rows(i).Item("QuantityPart").ToString
    '            SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _dtPartSQ.Rows(i).Item("Fk_MsCurrency").ToString
    '            SqlCmd.Parameters.Add("@CostPiece", SqlDbType.Decimal).Value = _dtPartSQ.Rows(i).Item("CostPiece").ToString
    '            SqlCmd.Parameters.Add("@PartValue", SqlDbType.Decimal).Value = _dtPartSQ.Rows(i).Item("PartValue").ToString

    '            SqlCmd.CommandType = CommandType.Text
    '            SqlCmd.CommandText = "SalesQuotationDetailPart_Insert @FkQuotation, @FkPurchasePart, @QtyPart, @FkCurrency, @CostPiece,@PartValue"
    '            SqlCmd.Connection = SqlConn
    '            SqlCmd.ExecuteNonQuery()
    '        End If

    '    Next



    '    SqlCmd = New SqlCommand
    '    SqlCmd.Transaction = SqlTransc
    '    SqlCmd.Parameters.Add("@FkQuotation", SqlDbType.BigInt).Value = _PkQuotation
    '    SqlCmd.CommandType = CommandType.Text
    '    SqlCmd.CommandText = "SalesQuotationDetailProcesses_Delete @FkQuotation"
    '    SqlCmd.Connection = SqlConn
    '    SqlCmd.ExecuteNonQuery()


    '    For i As Integer = 0 To _dtProcessesSQ.Rows.Count - 1
    '        If Not String.IsNullOrEmpty(_dtProcessesSQ.Rows(i).Item("Processes").ToString) Then
    '            SqlCmd = New SqlCommand
    '            SqlCmd.Transaction = SqlTransc
    '            SqlCmd.Parameters.Add("@FkQuotation", SqlDbType.BigInt).Value = _PkQuotation
    '            SqlCmd.Parameters.Add("@Processes", SqlDbType.VarChar, 50).Value = _dtProcessesSQ.Rows(i).Item("Processes").ToString
    '            SqlCmd.Parameters.Add("@FkProcess", SqlDbType.BigInt).Value = _dtProcessesSQ.Rows(i).Item("Fk_MsProcess").ToString
    '            SqlCmd.Parameters.Add("@CTSec", SqlDbType.Decimal).Value = _dtProcessesSQ.Rows(i).Item("CTSec").ToString
    '            SqlCmd.Parameters.Add("@Cavity", SqlDbType.Int).Value = _dtProcessesSQ.Rows(i).Item("Cavity").ToString
    '            SqlCmd.Parameters.Add("@PrepareHour", SqlDbType.Decimal).Value = _dtProcessesSQ.Rows(i).Item("PrepareHour").ToString
    '            SqlCmd.Parameters.Add("@ProcessesValue", SqlDbType.Decimal).Value = _dtProcessesSQ.Rows(i).Item("ProcessesValue").ToString

    '            SqlCmd.CommandType = CommandType.Text
    '            SqlCmd.CommandText = "SalesQuotationDetailProcesses_Insert @FkQuotation, @Processes, @FkProcess, @CTSec, @Cavity,@PrepareHour,@ProcessesValue"
    '            SqlCmd.Connection = SqlConn
    '            SqlCmd.ExecuteNonQuery()
    '        End If
    '    Next


    '    SqlCmd = New SqlCommand
    '    SqlCmd.Transaction = SqlTransc
    '    SqlCmd.Parameters.Add("@FkQuotation", SqlDbType.BigInt).Value = _PkQuotation
    '    SqlCmd.CommandType = CommandType.Text
    '    SqlCmd.CommandText = "SalesQuotationDetailTooling_Delete @FkQuotation"
    '    SqlCmd.Connection = SqlConn
    '    SqlCmd.ExecuteNonQuery()

    '    For i As Integer = 0 To _dtToolingSQ.Rows.Count - 1
    '        If Not String.IsNullOrEmpty(_dtToolingSQ.Rows(i).Item("Fk_MsTooling").ToString) Then
    '            SqlCmd = New SqlCommand
    '            SqlCmd.Transaction = SqlTransc
    '            SqlCmd.Parameters.Add("@FkQuotation", SqlDbType.BigInt).Value = _PkQuotation
    '            SqlCmd.Parameters.Add("@FkTooling", SqlDbType.BigInt).Value = _dtToolingSQ.Rows(i).Item("Fk_MsTooling").ToString
    '            SqlCmd.Parameters.Add("@ToolingValue", SqlDbType.Decimal).Value = _dtToolingSQ.Rows(i).Item("ToolingValue").ToString
    '            SqlCmd.Parameters.Add("@MonthTooling", SqlDbType.Int).Value = _dtToolingSQ.Rows(i).Item("MonthTooling").ToString
    '            SqlCmd.Parameters.Add("@Depreciation", SqlDbType.Decimal).Value = _dtToolingSQ.Rows(i).Item("Depreciation").ToString
    '            SqlCmd.Parameters.Add("@CostPiece", SqlDbType.Decimal).Value = _dtToolingSQ.Rows(i).Item("CostPiece").ToString

    '            SqlCmd.CommandType = CommandType.Text
    '            SqlCmd.CommandText = "SalesQuotationDetailTooling_Insert @FkQuotation, @FkTooling, @ToolingValue, @MonthTooling, @Depreciation,@CostPiece"
    '            SqlCmd.Connection = SqlConn
    '            SqlCmd.ExecuteNonQuery()
    '        End If

    '    Next

    '    SqlCmd = New SqlCommand
    '    SqlCmd.Transaction = SqlTransc
    '    SqlCmd.Parameters.Add("@FkQuotation", SqlDbType.BigInt).Value = _PkQuotation
    '    SqlCmd.CommandType = CommandType.Text
    '    SqlCmd.CommandText = "SalesQuotationDetailOther_Delete @FkQuotation"
    '    SqlCmd.Connection = SqlConn
    '    SqlCmd.ExecuteNonQuery()

    '    For i As Integer = 0 To _dtOtherSQ.Rows.Count - 1
    '        If Not String.IsNullOrEmpty(_dtOtherSQ.Rows(i).Item("Others").ToString) Then
    '            SqlCmd = New SqlCommand
    '            SqlCmd.Transaction = SqlTransc
    '            SqlCmd.Parameters.Add("@FkQuotation", SqlDbType.BigInt).Value = _PkQuotation
    '            SqlCmd.Parameters.Add("@Others", SqlDbType.VarChar, 50).Value = _dtOtherSQ.Rows(i).Item("Others").ToString
    '            SqlCmd.Parameters.Add("@Cost", SqlDbType.Decimal).Value = _dtOtherSQ.Rows(i).Item("Cost").ToString
    '            SqlCmd.Parameters.Add("@Pieces", SqlDbType.Int).Value = _dtOtherSQ.Rows(i).Item("Pieces").ToString
    '            SqlCmd.Parameters.Add("@OtherValue", SqlDbType.Decimal).Value = _dtOtherSQ.Rows(i).Item("OtherValue").ToString

    '            SqlCmd.CommandType = CommandType.Text
    '            SqlCmd.CommandText = "SalesQuotationDetailOther_Insert @FkQuotation, @Others, @Cost, @Pieces, @OtherValue"
    '            SqlCmd.Connection = SqlConn
    '            SqlCmd.ExecuteNonQuery()
    '        End If
    '    Next




    '    SqlTransc.Commit()
    '    Return True
    'Catch ex As Exception
    '    strErrorMessage = ex.Message
    '    Return False
    'Finally


    '    SqlConn.Close()
    'End Try
    'End Function


    Public Function EditSalesman(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkSales
            SqlCmd.Parameters.Add("@SalesmanCode", SqlDbType.VarChar, 10).Value = _SalesmanCode
            SqlCmd.Parameters.Add("@SalesmanName", SqlDbType.VarChar, 50).Value = _Salesmanname
            SqlCmd.Parameters.Add("@Fk_Employee", SqlDbType.BigInt).Value = _FkEmployeeSalesman
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBySalesman
            SqlCmd.Parameters.Add("@DescriptionSalesman", SqlDbType.VarChar, 100).Value = _DescriptionSalesman
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Salesman_Edit @Pk,@SalesmanCode,@SalesmanName,@DescriptionSalesman,@Fk_Employee,@PIC"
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

    Public Function EditCustomer(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsdata As New DataSet
        Dim Dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkMsCustomer
            'SqlCmd.Parameters.Add("@CustomerCode", SqlDbType.VarChar, 50).Value = _CustCode
            SqlCmd.Parameters.Add("@CustomerName", SqlDbType.VarChar, 50).Value = _CustName
            SqlCmd.Parameters.Add("@NPWPNo", SqlDbType.VarChar, 50).Value = _CustNPWPNo
            SqlCmd.Parameters.Add("@NPWPName", SqlDbType.VarChar, 50).Value = _CustNPWPName
            SqlCmd.Parameters.Add("@NPWPAddress", SqlDbType.VarChar, 100).Value = _CustNPWPAddress
            SqlCmd.Parameters.Add("@NIK", SqlDbType.VarChar, 30).Value = _NikCust
            SqlCmd.Parameters.Add("@CustType", SqlDbType.VarChar, 50).Value = _CustType
            SqlCmd.Parameters.Add("@FkCategory", SqlDbType.BigInt).Value = _FkCategory
            SqlCmd.Parameters.Add("@PPN", SqlDbType.Bit).Value = _CustVAT
            SqlCmd.Parameters.Add("@Score", SqlDbType.VarChar, 50).Value = _CustScore
            SqlCmd.Parameters.Add("@WebSite", SqlDbType.VarChar, 50).Value = _CustWebSite
            SqlCmd.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = _CustEmail
            SqlCmd.Parameters.Add("@PaymentTerm", SqlDbType.VarChar, 50).Value = _CustPaymentTerm
            SqlCmd.Parameters.Add("@ReceivableLimit", SqlDbType.Decimal).Value = _CustReceivableLimit
            SqlCmd.Parameters.Add("@BlackList", SqlDbType.Bit).Value = _CustBlackList
            SqlCmd.Parameters.Add("@Reason", SqlDbType.VarChar, 255).Value = _Reason
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _DescriptionCust
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByCust
            SqlCmd.Parameters.Add("@Term", SqlDbType.Int).Value = _TermDays
            'SqlCmd.Parameters.Add("@FkCoaCust", SqlDbType.BigInt).Value = _FkCoaCust
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Customer_Edit @Pk,@CustomerName,@NPWPNo,@NPWPName,@NPWPAddress,@NIK,@CustType,@FkCategory,@PPN,@Score,@WebSite,@Email,@PaymentTerm,@ReceivableLimit,@BlackList,@Reason,@Description,@PIC,@Term"
            SqlCmd.Connection = SqlConn
            Dr = SqlCmd.ExecuteReader()

            While Dr.Read
                If Not IsDBNull(Dr("Result")) Then _PkMsCustomer = Dr("Result")
            End While

            Dr.Close()

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@PkBranch", SqlDbType.BigInt).Value = _PkMsCustomer
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CustomerContact_Delete @PkBranch"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtContact.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtContact.Rows(i).Item("ContactName").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Clear()
                    SqlCmd.Parameters.Add("@Fk", SqlDbType.BigInt).Value = _PkMsCustomer
                    SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _dtContact.Rows(i).Item("ContactName").ToString
                    SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value = _dtContact.Rows(i).Item("Phone").ToString
                    SqlCmd.Parameters.Add("@Fax", SqlDbType.VarChar, 20).Value = _dtContact.Rows(i).Item("Fax").ToString
                    SqlCmd.Parameters.Add("@Mobile", SqlDbType.VarChar, 20).Value = _dtContact.Rows(i).Item("Mobile").ToString
                    SqlCmd.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = _dtContact.Rows(i).Item("Email").ToString
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "CustomerContact_Insert @Fk,@Name,@Phone,@Fax,@Mobile,@Email"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkMsCustomer
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CustomerAddress_Delete @Pk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtAddress.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtAddress.Rows(i).Item("Address").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@FK", SqlDbType.BigInt).Value = _PkMsCustomer
                    SqlCmd.Parameters.Add("@Address", SqlDbType.VarChar, 100).Value = _dtAddress.Rows(i).Item("Address").ToString()
                    SqlCmd.Parameters.Add("@RT", SqlDbType.VarChar, 5).Value = _dtAddress.Rows(i).Item("RT").ToString()
                    SqlCmd.Parameters.Add("@RW", SqlDbType.VarChar, 5).Value = _dtAddress.Rows(i).Item("RW").ToString()
                    SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value = _dtAddress.Rows(i).Item("Phone").ToString()
                    SqlCmd.Parameters.Add("@Fax", SqlDbType.VarChar, 10).Value = _dtAddress.Rows(i).Item("Fax").ToString()
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "CustomerAddress_Insert @FK, @Address,@RT,@RW,@Phone, @Fax"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next
            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@PkBranch", SqlDbType.BigInt).Value = _PkMsCustomer
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CustomerOffice_Delete @PkBranch"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtOffice.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtOffice.Rows(i).Item("Address").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@FK", SqlDbType.BigInt).Value = _PkMsCustomer
                    SqlCmd.Parameters.Add("@AddressOffice", SqlDbType.VarChar, 100).Value = _dtOffice.Rows(i).Item("Address").ToString()
                    SqlCmd.Parameters.Add("@RT", SqlDbType.VarChar, 5).Value = _dtOffice.Rows(i).Item("RT").ToString()
                    SqlCmd.Parameters.Add("@RW", SqlDbType.VarChar, 5).Value = _dtOffice.Rows(i).Item("RW").ToString()
                    SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value = _dtOffice.Rows(i).Item("Phone").ToString()
                    SqlCmd.Parameters.Add("@Fax", SqlDbType.VarChar, 10).Value = _dtOffice.Rows(i).Item("Fax").ToString()
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "CustomerOffice_Insert @FK, @AddressOffice,@RT,@RW,@Phone, @Fax"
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

    Public Function EditCustCat(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkMsCustCat
            SqlCmd.Parameters.Add("@CUSTCODE", SqlDbType.VarChar, 10).Value = _CustCatCode
            SqlCmd.Parameters.Add("@CustCatName", SqlDbType.VarChar, 50).Value = _CustCatName
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PIC

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CustCat_Edit @Pk, @CustCatName, @Description, @PIC,@CUSTCODE"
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


    'SalesOrder
    Public Function RemoveSalesOrder(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkSalesOrder
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBySO
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionSO
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesOrder_Delete @Pk, @PIC, @PICPosition"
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

    'Quotation
    Public Function RemoveQuotation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrSalesQuotationHeader
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByQuotation
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionSQ
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesQuotation_Delete @Pk, @PIC, @PICPosition"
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
    Public Function RemoveSalesman(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PkSales", SqlDbType.BigInt).Value = _PkSales
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBySalesman

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Salesman_Delete @PkSales, @PIC" ', @PICBranch, @PICPosition"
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

    Public Function RemoveCustomer(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkMsCustomer
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByCust

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Customer_Delete @Pk, @PIC" ', @PICBranch, @PICPosition"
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

    Public Function RemoveCustCat(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkMsCustCat
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PIC

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CustCat_Delete @Pk, @PIC" ', @PICBranch, @PICPosition"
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
    'Sales Order
    Public Function CreateActionTrailSalesOrder(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageSO
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeSO
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBySO
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateSO
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionSO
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
    Public Function CreateAccessTrailSalesOrder(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBySO
            SqlCmd.Parameters.Add("@PICDateSalesman", SqlDbType.DateTime).Value = _PICDateSO
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageSO
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@DescriptionSalesman", SqlDbType.VarChar, -1).Value = _DescriptionSO
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailAccess_Insert @Page,@Type,@PIC,@PICDateSalesman, @DescriptionSalesman"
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

    Public Function CreateAccessTrailSalesman(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBySalesman
            SqlCmd.Parameters.Add("@PICDateSalesman", SqlDbType.DateTime).Value = _PICDateSalesman
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageSalesman
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@DescriptionSalesman", SqlDbType.VarChar, -1).Value = _DescriptionSalesman
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailAccess_Insert @Page,@Type,@PIC,@PICDateSalesman, @DescriptionSalesman"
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

    Public Function CreateActionTrailSalesman(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageSalesman
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeSalesman
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBySalesman
            SqlCmd.Parameters.Add("@PICDateSalesman", SqlDbType.DateTime).Value = _PICDateSalesman
            SqlCmd.Parameters.Add("@DescriptionSalesman", SqlDbType.VarChar, -1).Value = _DescriptionSalesman
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailTransaction_Insert @Page, @Type, @PIC, @PICDateSalesman, @DescriptionSalesman"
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
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PIC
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
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PIC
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

    Public Function CreateAccessTrailCustomer(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByCust
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateCust
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageCust
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionCust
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

    Public Function CreateActionTrailCustomer(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageCust
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeCust
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByCust
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateCust
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionCust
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



    'Quotation

    Public Function CreateAccessTrailQuotation(ByRef strErrorMessage As String) As Boolean
        'Dim SqlConn As New SqlConnection(_IBSConnectionString)
        'Dim SqlTransc As SqlTransaction
        'Dim SqlCmd As New SqlCommand
        'Try
        '    SqlConn.Open()
        '    SqlTransc = SqlConn.BeginTransaction
        '    SqlCmd.Transaction = SqlTransc
        '    SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageQuotation
        '    SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
        '    SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByQuotation
        '    SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateQuotation
        '    SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionSQ
        '    SqlCmd.CommandType = CommandType.Text
        '    SqlCmd.CommandText = "AuditTrailAccess_Insert @Page,@Type,@PIC,@PICDate,@Description"
        '    SqlCmd.Connection = SqlConn
        '    SqlCmd.ExecuteNonQuery()

        '    SqlTransc.Commit()
        '    Return True
        'Catch ex As Exception
        '    strErrorMessage = ex.Message
        '    Return False
        'Finally
        '    SqlConn.Close()
        'End Try
    End Function



    Public Function CreateActionTrailQuotation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageQuotation
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeQuotation
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByQuotation
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateQuotation
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description_SQH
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
    'Sales Order


    Public Function ApproveSalesOrder(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkSalesOrder
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorSO
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionSO
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarksSO
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesOrder_Approve @Pk, @PIC, @PICPosition, @ApprovalRemarks"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkSalesOrder = SqlDr("Result")
            End While
            SqlDr.Close()

            If _PkSalesOrder = 0 Then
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

    Public Function PendingSalesOrder(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkSalesOrder
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorSO
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionSO
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarksSO
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesOrder_Pending @Pk, @PIC, @PICPosition, @ApprovalRemarks"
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

    Public Function RejectSalesOrder(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkSalesOrder
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorSO
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionSO
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarksSO
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesOrder_Reject @Pk, @PIC, @PICPosition, @ApprovalRemarks"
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

    Public Function CloseSalesOrder(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkSalesOrder
            SqlCmd.Parameters.Add("@ClosingSOReason", SqlDbType.VarChar, -1).Value = _ClosingReasonSO
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesOrder_Close @Pk, @ClosingSOReason"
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

    Public Function CancelSalesOrder(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkSalesOrder
            SqlCmd.Parameters.Add("@CancelSOReason", SqlDbType.VarChar, -1).Value = _CancelReasonSO
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesOrder_Cancel @Pk, @CancelSOReason"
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


    'Quotation

    Public Function ApproveQuotation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrSalesQuotationHeader
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt, 50).Value = _Fk_EditorUser
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPosition
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarksSQH
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesQuotation_Approve @Pk, @PIC, @PICPosition, @ApprovalRemarks"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_TrSalesQuotationHeader = SqlDr("Result")
            End While
            SqlDr.Close()

            If _Pk_TrSalesQuotationHeader = 0 Then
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

    Public Function PendingQuotation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrSalesQuotationHeader
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _Fk_EditorUser
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPosition
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarksSQH
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesQuotation_Pending @Pk, @PIC, @PICPosition, @ApprovalRemarks"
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

    Public Function RejectQuotation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrSalesQuotationHeader
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _Fk_EditorUser
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPosition
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarksSQH
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesQuotation_Reject @Pk, @PIC, @PICPosition, @ApprovalRemarks"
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
