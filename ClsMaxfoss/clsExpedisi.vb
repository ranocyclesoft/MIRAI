Imports System.Data.SqlClient
Imports System.Configuration
Imports ClsMaxfoss.Helpers

Public Class clsExpedisi
    Dim _IBSConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString()
    Dim _PkDriver As Int64
    Dim _SearchTermDriver As String
    Dim _CurrentPageDriver As Integer
    Dim _ResultDriver As Integer
    Dim _OrderTermDriver As String
    Dim _strSearch1Driver As String
    Dim _strSearch2Driver As String
    Dim _DriverName As String
    Dim _DriverCode As String
    Dim _DriverDescription As String
    Dim _PICByDriver As Int64
    Dim _PICDateDriver As DateTime
    Dim _SearchCountDriver As Integer
    Dim _DescriptionDriver As String
    Dim _Fk_EmployeeDriver As Int64
    Dim _TypeDriver As String
    Dim _PageDriver As String
    Dim _EmployeeName As String

    'Delivery Schedule Plan Start ---------------------
    'Header
    Dim _Pk_TrDeliverySchedulePlanHeader As Int64
    Dim _DeliveryPlanCode As String
    Dim _DeliveryPlanDate As DateTime
    Dim _DeliveryType As String
    Dim _Description As String
    Dim _Fk_CreatorUserDSPH As Int64
    Dim _CreatorDateDSPH As DateTime
    Dim _Fk_EditorUserDSPH As Int64
    Dim _LastEditorDateDSPH As DateTime
    Dim _isCreatedNextProcessDSPH As Int64
    Dim _isActiveDSPH As Int16

    Dim _Fk_MsBranchPlan As Int64
    Dim _CreatorPositionDSPH As Int64
    Dim _EditorPositionDSPH As Int64

    Dim _TypeDeliverySchedulePlan As String
    Dim _PageDeliverySchedulePlan As String

    Dim _SearchTerm_DSPH As String
    Dim _CurrentPage_DSPH As Integer
    Dim _OrderTerm_DSPH As String

    Dim _strSearch1DPLAN As String
    Dim _strSearch2DPLAN As String
    Dim _strSearch3DPLAN As String
    Dim _strSearch4DPLAN As String

    Dim _BrancNameDPlan As String
    Dim _DriverNameDPlan As String
    Dim _VehicleCodeDPlan As String


    'Detail
    Dim _Fk_TrDeliveryPlanHeader As Int64
    Dim _Pk_TrDeliverySchedulePlanDetail As Int64
    Dim _Fk_TrDeliveryScheduleHeader As Int64
    Dim _Fk_TrSalesOrderHeader As Int64
    Dim _Description_SO As String
    Dim _Fk_MsItem As Int64
    Dim _Quantity_Plan As Integer
    Dim _UoMName_Plan As String
    Dim _Fk_CustomerFrom As Int64
    Dim _Fk_CustomerTo As Int64
    Dim _Fk_Destination As Int64
    Dim _Fk_DriverPlan As Int64
    Dim _Fk_VehiclePlan As Int64
    Dim _Delivery_Date As DateTime
    Dim _StartTime_Plan As String
    Dim _FinishTime_Plan As String
    Dim _TripNo_Plan As Int64
    Dim _KM_Plan As Integer
    Dim _Fuel_LiterPlan As Integer
    Dim _Fuel_PricePlan As Decimal
    Dim _Price_TripPlan As Decimal
    Dim _Price_TollPlan As Decimal
    Dim _Price_FeePlan As Decimal
    Dim _Price_CooliePlan As Decimal
    Dim _Price_PJRPlan As Decimal
    Dim _Price_TenurePlan As Decimal
    Dim _Price_WastePlan As Decimal
    Dim _Price_AssistPlan As Decimal
    Dim _Total_PricePlan As Decimal
    Dim _Decription_Detail As String
    Dim _Fk_TrSalesOrderDetail_DPH As Int64
    Dim _SalesQuotationCode_DPH As String
    Dim _Fk_WarehouseDPLAN As Int64
    Dim _DtDetailTripDeliveryPlan As DataTable
    Dim _DtDetailItemDeliveryPlan As DataTable

    'extra variable for delivery schedule plan view
    Dim _ItemParentCode As String
    Dim _ItemParentName As String
    Dim _UoMCode As String
    Dim _CustomerFromName As String
    Dim _CustomerToName As String
    Dim _VehicleCode As String
    Dim _TotalMinutes As String


    'Pop Select Item in Delivery Schedule Plan
    Dim _PageItemBySalesOrder As String
    Dim _TypeItemBySalesOrder As String
    Dim _SearchTermItemBySalesOrder As String
    Dim _CurrentPageItemBySalesOrder As Integer
    Dim _ResultItemBySalesOrder As Integer
    Dim _OrderTermItemBySalesOrder As String

    Dim _Search1PopItemBySO As String

    Dim _SearchTermPopDeliveryPlanSO As String
    Dim _CurrentPagePopDeliveryPlanSO As Integer
    Dim _OrderTermPopDeliveryPlanSO As String
    Dim _DeliveryTypePlanPopItem As String


    Dim _SearchTermPopWODplan As String
    Dim _CurrentPagePopWODplan As Integer
    Dim _OrderTermPopWODplan As String

    Dim _SearchTermPopDeliveryPlanWH As String
    Dim _CurrentPagePopDeliveryPlanWH As Integer
    Dim _OrderTermPopDeliveryPlanWH As String

    Dim _SearchTermPopAssetPlan As String
    Dim _CurrentPagePopAssetPlan As Integer
    Dim _OrderTermPopAssetPlan As String
    Dim _DeliveryTypePopAssetPlan As String

    Dim _Fk_TrAssetSalesDetailDplan As Int64
    Dim _Fk_TrAssetRegistrationDplan As Int64

    Dim _Fk_TrAssetMutationDPlan As Int64
    Dim _Code_AssetMutationPlan As String
    Dim _AssetRegistrationCodeDPlan As String
    Dim _AssetRegistrationNameDPlan As String
    Dim _Fk_TrAssetWriteOffDPlan As Int64

    'Delivery Schedule Plan End ---------------------

    'Pop Up Destination Start
    Dim _SearchTermDestination As String
    Dim _CurrentPageDestination As Integer
    Dim _OrderTermDestination As String

    Dim _Search1PopDestination As String
    'Pop Up Destination End

    'Pop up item start
    Dim _SearchTermItemPop As String
    Dim _CurrentPageItemPop As Integer
    Dim _OrderTermItemPop As String
    Dim _Search1PopItemDN As String
    Dim _Search1PopDelPlan As String
    'pop up item end

    'pop item and asset 
    Dim _SearchTermItemAssetPop As String
    Dim _CurrentPageItemAssetPop As Integer
    Dim _OrderTermItemAssetPop As String

    'pop wh stock/fg
    Dim _SearchTermPopWHStock As String
    Dim _CurrentPageItemPopWHStock As Integer
    Dim _OrderTermPopWHStock As String

    'Delivery Note Header start ---------------
    Dim _Pk_TrDeliveryNoteHeader As Int64
    Dim _Fk_TrDeliverySchedulePlanDetail_DNH As Int64
    Dim _DeliveryPlanCode_DNH As String
    Dim _DeliveryNoteCode As String
    Dim _DeliveryNoteDate As DateTime
    Dim _DeliveryNoteDate_DNH As DateTime
    Dim _Fk_CustName_DNH As Int64
    Dim _CustName_DNH As String
    Dim _Fk_Destination_DNH As Int64
    Dim _Destination_DNH As String
    Dim _Fk_DriverName_DNH As Int64
    Dim _DriverName_DNH As String
    Dim _Fk_MsVehicle_DNH As Int64
    Dim _VehicleCode_DNH As String
    Dim _TripNo_DNH As Int64
    Dim _TripNoPlan_DNH As Int64
    Dim _Fk_TrDeliveryPlanHeader_DNH As Int64
    Dim _Description_DNH As String
    Dim _DeliveryNote_Close As Int16
    Dim _DeliveryNote_CancelSI As Int16
    Dim _DeliveryNote_CancelSO As Int16
    Dim _DeliveryNote_Cancel As Int16
    Dim _ReminderDN As Int16
    Dim _ApprovalStatus_DNH As String
    Dim _ApprovalRemarks_DNH As String
    Dim _ApprovalLevel_DNH As Integer
    Dim _ApprovalPosition_DNH As Int64
    Dim _AlternatePositionApproval_DNH As Int64
    Dim _ApprovalDay_DNH As Integer
    Dim _EmployeeName_DNH As String
    Dim _Fk_CreatorUser_DNH As Int64
    Dim _CreatorUser_DNH As String
    Dim _CreatorPosition_DNH As Int64
    Dim _CreatorDate_DNH As DateTime
    Dim _Fk_EditorUser_DNH As Int64
    Dim _EditorUser_DNH As String
    Dim _EditorPosition_DNH As Int64
    Dim _LastEditorDate_DNH As DateTime

    Dim _DeliveryNoteCode_DNH As String
    Dim _Fk_TrDeliveryPlanDetailTrip_DNH As Int64
    Dim _Fk_MsDriver_DNH As Int64

    Dim _Fk_TrDeliveryPlanDetailTripDNH As Int64

    Dim _Fk_TrDeliveryPlanHeaderDNH As Int64
    Dim _DeliveryType_DNH As String
    Dim _Fk_MsBranchDNH As Int64
    Dim _BranchCode_DNH As String

    Dim _isCreatedNextProcess_DNH As Int16
    Dim _isActive_DNH As Int16
    'Delivery Note Header End

    'Delivery Note Detail start
    Dim _dtDetailDN As New DataTable
    Dim _Pk_TrDeliveryNoteDetail As Int64
    Dim _Fk_TrDeliveryNoteHeader_DND As Int64
    Dim _Fk_TrSalesOrderHeader_DND As Int64
    Dim _Fk_TrSalesOrderDetail_DND As Int64
    Dim _SalesOrderCode_DND As String
    Dim _Description_SO_DND As String
    Dim _Fk_MsItem_DND As Int64
    Dim _Fk_MsUoM_DND As Int64
    Dim _ItemParentName_DND As String
    Dim _SalesQuotationCodeDND As String
    Dim _Fk_TrSalesQuotationHeader_DND As Int64
    Dim _Quantity_DN As Integer
    Dim _ItemParentCodeDND As String
    Dim _PartNumberDND As String
    Dim _Exchange_Quantity As Integer
    Dim _Decription_Detail_DND As String
    Dim _isActive_DND As Int64
    Dim _Fk_TrDeliveryPlanDetailItem_DND As Int64
    Dim _TypesOfPurpose_DND As String
    Dim _WarehouseName_DND As String
    Dim _Code_WriteOff_DND As String
    Dim _Code_AssetMutation_DND As String
    Dim _DeliveryNoteCode_DND As String
    Dim _SalesQuotationCode_DND As String
    Dim _ItemParentCode_DND As String
    Dim _AssetRegistrationName_DND As String
    Dim _AssetRegistrationCode_DND As String
    Dim _Quantity_DND As Integer
    Dim _UoMName_DND As String
    Dim _DescriptionWOSales_DND As String

    Dim _SearchTerm_DN As String
    Dim _CurrentPage_DN As Int64
    Dim _OrderTerm_DN As String

    Dim _PageDeliveryNote As String
    Dim _TypeDeliveryDeliveryNote As String
    Dim _DescriptionAuditDN As String

    Dim _Search1DN As String
    Dim _Search2DN As String
    Dim _Search3DN As Int64
    Dim _Search4DN As Int64

    Dim _CloseReason_DN As String
    Dim _CancelReason_DN As String
    'Delivery Note Detail end
    'Delivery Note Header end ---------------

    'Delivery Schedule Actual Start ---------------------
    'Header
    Dim _Pk_TrDeliveryScheduleActualHeader As Int64
    Dim _DeliveryActualCode As String
    Dim _DeliveryActualDate As DateTime
    Dim _DeliveryType_DSAH As String
    Dim _Description_DSAH As String
    Dim _Fk_CreatorUser_DSAH As Int64
    Dim _CreatorDate_DSAH As DateTime
    Dim _Fk_EditorUser_DSAH As Int64
    Dim _Fk_TrDeliveryPlanHeader_DSAH As Int64
    Dim _CreatorPosition_DSAH As Int64
    Dim _EditorPosition_DSAH As Int64
    Dim _Fk_TrDeliveryPlanHeader_DActH As Int64
    Dim _DeliveryPlanCode_DActH As String
    Dim _Description_DActH As String

    Dim _LastEditorDate_DSAH As DateTime
    Dim _isCreatedNextProcess_DSAH As Int64
    Dim _isActive_DSAH As Int16

    Dim _TypeDeliveryScheduleActual As String
    Dim _PageDeliveryScheduleActual As String
    Dim _Description_Audit_DSAH As String

    Dim _SearchTerm_DSAH As String
    Dim _CurrentPage_DSAH As Integer
    Dim _OrderTerm_DSAH As String

    Dim _SearchTermPopDN_DSA As String
    Dim _CurrentPagePopDN_DSA As Integer
    Dim _OrderTermPopDN_DSA As String

    Dim _strSearch1DSA As String
    Dim _strSearch2DSA As String
    Dim _strSearch3DSA As String
    Dim _strSearch4DSA As String

    Dim _SearchTermDeliveryPlanPop As String
    Dim _CurrentPageDeliveryPlanPop As Integer
    Dim _OrderTermDeliveryPlanPop As String
    Dim _strSearch1 As String

    'Detail
    Dim _Pk_TrDeliveryScheduleActualDetail As Int64
    Dim _Fk_TrDeliveryScheduleActualHeader As Int64
    Dim _Fk_TrDeliveryNoteHeader_DSAD As Int64
    Dim _Fk_TrDeliverySchedulePlanDetail_DSAD As Int64
    Dim _Fk_TrSalesOrderHeader_DSAD As Int64
    Dim _Description_SO_DSAD As String
    Dim _Fk_MsItem_DSAD As Int64
    Dim _Quantity_Actual As Integer
    Dim _Fk_CustomerFrom_DSAD As Int64
    Dim _Fk_CustomerTo_DSAD As Int64
    Dim _Fk_Destination_DSAD As Int64
    Dim _Fk_DriverActual_DSAD As Int64
    Dim _Fk_VehicleActual_DSAD As Int64
    Dim _Delivery_Date_DSAD As DateTime
    Dim _StartTime_Actual As String
    Dim _FinishTime_Actual As String
    Dim _TripNo_Actual As Int64
    Dim _KM_Actual As Integer
    Dim _Fuel_LiterActual As Integer
    Dim _Fuel_PriceActual As Decimal
    Dim _Price_TripActual As Decimal
    Dim _Price_TollActual As Decimal
    Dim _Price_FeeActual As Decimal
    Dim _Price_CoolieActual As Decimal
    Dim _Price_PJRActual As Decimal
    Dim _Price_TenureActual As Decimal
    Dim _Price_WasteActual As Decimal
    Dim _Price_AssistActual As Decimal
    Dim _Total_PriceActual As Decimal
    Dim _Description_Detail_DSAD As String

    Dim _DtDetailDeliveryActualDetailTrip As DataTable
    Dim _DtDetailDeliveryActualDetailItem As DataTable

    'pop DN
    Dim _SearchTermPopDN As String
    Dim _CurrentPagePopDN As Integer
    Dim _OrderTermPopDN As String

    Dim _strSearch1PopDN As String
    Dim _strSearch2PopDN As String
    Dim _strSearch3PopDN As String

    'retrieve after select DN
    Dim _Pk_TrDeliveryNoteHeader_DSAD As Int64
    Dim _DeliveryNoteCode_DSAD As String
    Dim _TripNoPlan_DSAD As Integer
    Dim _SalesOrderCode_DSAD As String
    Dim _ItemParentName_DSAD As String
    Dim _CustomerFromName_DSAD As String
    Dim _CustomerToName_DSAD As String
    Dim _Destination_DSAD As String
    Dim _Driver_DSAD As String
    Dim _VehicleCode_DSAD As String

    'retrieve total
    Dim _Ttl_KM_Plan As Decimal
    Dim _Ttl_KM_Actual As Decimal
    Dim _Ttl_DiffKM As Decimal
    Dim _Ttl_Fuel_LiterPlan As Decimal
    Dim _Ttl_Fuel_LiterActual As Decimal
    Dim _Ttl_DiffFuelLiter As Decimal
    Dim _Ttl_Fuel_PricePlan As Decimal
    Dim _Ttl_Fuel_PriceActual As Decimal
    Dim _Ttl_DiffFuelPrice As Decimal
    Dim _Ttl_Price_TripPlan As Decimal
    Dim _Ttl_Price_TripActual As Decimal
    Dim _Ttl_DiffPriceTrip As Decimal
    Dim _Ttl_Price_TollPlan As Decimal
    Dim _Ttl_Price_TollActual As Decimal
    Dim _Ttl_DiffPriceToll As Decimal
    Dim _Ttl_Price_FeePlan As Decimal
    Dim _Ttl_Price_FeeActual As Decimal
    Dim _Ttl_DiffPriceFee As Decimal
    Dim _Ttl_Price_CooliePlan As Decimal
    Dim _Ttl_Price_CoolieActual As Decimal
    Dim _Ttl_DiffPriceCoolie As Decimal
    Dim _Ttl_Price_PJRPlan As Decimal
    Dim _Ttl_Price_PJRActual As Decimal
    Dim _Ttl_DiffPricePJR As Decimal
    Dim _Ttl_Price_TenurePlan As Decimal
    Dim _Ttl_Price_TenureActual As Decimal
    Dim _Ttl_DiffPriceTenure As Decimal
    Dim _Ttl_Price_WastePlan As Decimal
    Dim _Ttl_Price_WasteActual As Decimal
    Dim _Ttl_DiffPriceWaste As Decimal
    Dim _Ttl_Price_AssistPlan As Decimal
    Dim _Ttl_Price_AssistActual As Decimal
    Dim _Ttl_DiffPriceAssist As Decimal
    Dim _Ttl_Total_PricePlan As Decimal
    Dim _Ttl_Total_PriceActual As Decimal
    Dim _Ttl_DiffPriceTotal As Decimal

    Dim _Fk_TrDeliveryNoteHeader_DAct As Int64
    Dim _DeliveryNoteCode_DAct As String
    Dim _TripNo_DAct As Integer
    Dim _Fk_MsDriver_DAct As Int64
    Dim _DriverName_Dact As String
    Dim _Fk_MsVehicle_DAct As Int64
    Dim _VehicleCode_DAct As String
    Dim _DeliveryType_Actual As String
    Dim _CustomerFromName_DAct As String
    Dim _CustomerToName_DAct As String
    Dim _Destination_DAct As String
    Dim _StartDateTime_Actual As DateTime
    Dim _FinishDateTime_Actual As DateTime

    'Delivery Schedule Actual End ---------------------

    'Sales Return start ---------------------------------
    'pop DN Sales Return
    Dim _SearchTermPopDNSR As String
    Dim _CurrentPagePopDNSR As Integer
    Dim _OrderTermPopDNSR As String

    Dim _SearchTermPopSODNSR As String
    Dim _CurrentPagePopSODNSR As Integer
    Dim _OrderTermPopSODNSR As String

    Dim _Fk_TrDeliveryNoteHeaderSRD As Int64
    Dim _Fk_TrDeliveryNoteDetailSRD As Int64
    Dim _DeliveryNoteCodeSRD As String
    Dim _Description_DNH_SRD As String
    Dim _Fk_TrSalesOrderHeaderSRD As Int64
    Dim _SalesOrderCodeSRD As String
    Dim _Fk_TrSalesQuotationHeaderSRD As Int64
    Dim _SalesQuotationCodeSRD As String
    Dim _Fk_MsItemSRD As Int64
    Dim _ItemParentNameSRD As String
    Dim _ItemParentCodeSRD As String
    Dim _PartNumberSRD As String
    Dim _QuantitySRD As Integer

    Dim _SalesReturnCode As String
    Dim _SalesReturnDate As DateTime
    Dim _ReturnCode As String
    Dim _Fk_CustomerSRH As Int64
    Dim _DescriptionSRH As String
    Dim _Fk_CreatorUserSRH As Int64
    Dim _CreatorDateSRH As DateTime
    Dim _Fk_EditorUserSRH As Int64
    Dim _LastEditorDateSRH As DateTime
    Dim _CreatorPositionSRH As Int64
    Dim _EditorPositionSRH As Int64
    Dim _Pk_TrSalesReturnHeader As Int64

    Dim _dtDetailSalesReturn As DataTable

    Dim _SearchTerm_SR As String
    Dim _CurrentPage_SR As Int64
    Dim _OrderTerm_SR As String
    Dim _search1SR As String
    Dim _search2SR As String
    Dim _search3SR As String
    Dim _search4SR As String

    Dim _ApprovalStatus_SalesReturn As String
    Dim _ApprovalRemarks_SalesReturn As String

    Dim _CustNameSRH As String
    Dim _CreatorUserNameSRH As String
    Dim _EditorUserNameSRH As String

    Dim _PageSalesReturn As String
    Dim _TypeSalesReturn As String
    Dim _Description_Audit_SRH As String
    'Sales Return end ---------------------------------

    'Product Return end ---------------------------------
    Dim _SearchTermPopProdR As String
    Dim _CurrentPagePopProdR As Integer
    Dim _OrderTermPopProdR As String

    Dim _Fk_TrPurchaseOrderHeader As Int64

    Dim _ProductReturnCode As String
    Dim _ProductReturnDate As DateTime
    Dim _ReturnCodeProdR As String
    Dim _Fk_SupplierProdR As Int64
    Dim _DescriptionProdRH As String
    Dim _Fk_CreatorUserProdRH As Int64
    Dim _CreatorDateProdRH As DateTime
    Dim _Fk_EditorUserProdRH As Int64
    Dim _LastEditorDateProdRH As DateTime
    Dim _CreatorPositionProdRH As Int64
    Dim _EditorPositionProdRH As Int64
    Dim _Pk_TrProductReturnHeader As Int64
    Dim _dtDetailProductReturn As DataTable

    Dim _SearchTerm_ProdR As String
    Dim _CurrentPage_ProdR As Integer
    Dim _search1ProdR As String
    Dim _search2ProdR As String
    Dim _search3ProdR As String
    Dim _search4ProdR As String
    Dim _OrderTerm_ProdR As String

    Dim _PageProductReturn As String
    Dim _TypeProductReturn As String
    Dim _Description_Audit_ProdR As String

    Dim _ApprovalStatus_ProdReturn As String
    Dim _ApprovalRemarks_ProdReturn As String
    Dim _SupplierNameProdRH As String
    Dim _CreatorUserNameProdRH As String
    Dim _EditorUserNameProdRH As String

    Dim _Fk_TrProductReturnHeader As Int64
    'Product Return end ---------------------------------

    Public Property SearchTermDriver() As String
        Get
            SearchTermDriver = _SearchTermDriver
        End Get
        Set(ByVal value As String)
            _SearchTermDriver = value
        End Set
    End Property

    Public Property CurrentPageDriver() As Integer
        Get
            CurrentPageDriver = _CurrentPageDriver
        End Get
        Set(ByVal value As Integer)
            _CurrentPageDriver = value
        End Set
    End Property

    Public ReadOnly Property ResultDriver() As Integer
        Get
            ResultDriver = _ResultDriver
        End Get
    End Property

    Public Property OrderTermDriver() As String
        Get
            OrderTermDriver = _OrderTermDriver
        End Get
        Set(ByVal value As String)
            _OrderTermDriver = value
        End Set
    End Property
    Public Property strSearch1Driver() As String
        Get
            strSearch1Driver = _strSearch1Driver
        End Get
        Set(ByVal value As String)
            _strSearch1Driver = value
        End Set
    End Property

    Public Property strSearch2Driver() As String
        Get
            strSearch2Driver = _strSearch2Driver
        End Get
        Set(ByVal value As String)
            _strSearch2Driver = value
        End Set
    End Property
    Public Property PICByDriver() As Int64
        Get
            PICByDriver = _PICByDriver
        End Get
        Set(ByVal value As Int64)
            _PICByDriver = value
        End Set
    End Property
    Public Property PICDateDriver() As DateTime
        Get
            PICDateDriver = _PICDateDriver
        End Get
        Set(ByVal value As DateTime)
            _PICDateDriver = value
        End Set
    End Property
    Public Property DescriptionDriver() As String
        Get
            DescriptionDriver = _DescriptionDriver
        End Get
        Set(ByVal value As String)
            _DescriptionDriver = value
        End Set
    End Property
    Public Property PageDriver() As String
        Get
            PageDriver = _PageDriver
        End Get
        Set(ByVal value As String)
            _PageDriver = value
        End Set
    End Property
    Public Property DriverCode() As String
        Get
            DriverCode = _DriverCode
        End Get
        Set(ByVal value As String)
            _DriverCode = value
        End Set
    End Property
    Public Property DriverName() As String
        Get
            DriverName = _DriverName
        End Get
        Set(ByVal value As String)
            _DriverName = value
        End Set
    End Property
    Public Property DriverDescription() As String
        Get
            DriverDescription = _DriverDescription
        End Get
        Set(ByVal value As String)
            _DriverDescription = value
        End Set
    End Property
    Public Property Fk_EmployeeDriver() As Int64
        Get
            Fk_EmployeeDriver = _Fk_EmployeeDriver
        End Get
        Set(ByVal value As Int64)
            _Fk_EmployeeDriver = value
        End Set
    End Property
    Public Property TypeDriver() As String
        Get
            TypeDriver = _TypeDriver
        End Get
        Set(ByVal value As String)
            _TypeDriver = value
        End Set
    End Property
    Public Property PkDriver() As Int64
        Get
            PkDriver = _PkDriver
        End Get
        Set(ByVal value As Int64)
            _PkDriver = value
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

#Region "PROPERTY DELIVERY SCHEDULE PLAN"
    'delivery schedule plan header -->START
    Public Property Pk_TrDeliverySchedulePlanHeader() As Int64
        Get
            Pk_TrDeliverySchedulePlanHeader = _Pk_TrDeliverySchedulePlanHeader
        End Get
        Set(ByVal value As Int64)
            _Pk_TrDeliverySchedulePlanHeader = value
        End Set
    End Property

    Public Property DeliveryPlanCode() As String
        Get
            DeliveryPlanCode = _DeliveryPlanCode
        End Get
        Set(ByVal value As String)
            _DeliveryPlanCode = value
        End Set
    End Property

    Public Property DeliveryPlanDate() As DateTime
        Get
            DeliveryPlanDate = _DeliveryPlanDate
        End Get
        Set(ByVal value As DateTime)
            _DeliveryPlanDate = value
        End Set
    End Property

    Public Property DeliveryType() As String
        Get
            DeliveryType = _DeliveryType
        End Get
        Set(ByVal value As String)
            _DeliveryType = value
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

    Public Property Fk_CreatorUserDSPH() As Int64
        Get
            Fk_CreatorUserDSPH = _Fk_CreatorUserDSPH
        End Get
        Set(ByVal value As Int64)
            _Fk_CreatorUserDSPH = value
        End Set
    End Property

    Public Property CreatorDateDSPH() As DateTime
        Get
            CreatorDateDSPH = _CreatorDateDSPH
        End Get
        Set(ByVal value As DateTime)
            _CreatorDateDSPH = value
        End Set
    End Property

    Public Property Fk_EditorUserDSPH() As Int64
        Get
            Fk_EditorUserDSPH = _Fk_EditorUserDSPH
        End Get
        Set(ByVal value As Int64)
            _Fk_EditorUserDSPH = value
        End Set
    End Property

    Public Property LastEditorDateDSPH() As DateTime
        Get
            LastEditorDateDSPH = _LastEditorDateDSPH
        End Get
        Set(ByVal value As Date)
            _LastEditorDateDSPH = value
        End Set
    End Property

    Public Property Fk_MsBranchPlan() As Int64
        Get
            Fk_MsBranchPlan = _Fk_MsBranchPlan
        End Get
        Set(ByVal value As Int64)
            _Fk_MsBranchPlan = value
        End Set
    End Property

    Public Property CreatorPositionDSPH() As Int64
        Get
            CreatorPositionDSPH = _CreatorPositionDSPH
        End Get
        Set(ByVal value As Int64)
            _CreatorPositionDSPH = value
        End Set
    End Property

    Public Property EditorPositionDSPH() As Int64
        Get
            EditorPositionDSPH = _EditorPositionDSPH
        End Get
        Set(ByVal value As Int64)
            _EditorPositionDSPH = value
        End Set
    End Property

    Public Property isCreatedNextProcessDSPH() As Int64
        Get
            isCreatedNextProcessDSPH = _isCreatedNextProcessDSPH
        End Get
        Set(ByVal value As Int64)
            _isCreatedNextProcessDSPH = value
        End Set
    End Property

    Public Property isActiveDSPH() As Int64
        Get
            isActiveDSPH = _isActiveDSPH
        End Get
        Set(ByVal value As Int64)
            _isActiveDSPH = value
        End Set
    End Property

    Public Property SearchTerm_DSPH() As String
        Get
            SearchTerm_DSPH = _SearchTerm_DSPH
        End Get
        Set(ByVal value As String)
            _SearchTerm_DSPH = value
        End Set
    End Property

    Public Property OrderTerm_DSPH() As String
        Get
            OrderTerm_DSPH = _OrderTerm_DSPH
        End Get
        Set(ByVal value As String)
            _OrderTerm_DSPH = value
        End Set
    End Property

    Public Property CurrentPage_DSPH() As Integer
        Get
            CurrentPage_DSPH = _CurrentPage_DSPH
        End Get
        Set(ByVal value As Integer)
            _CurrentPage_DSPH = value
        End Set
    End Property

    Public Property strSearch1DPLAN() As String
        Get
            strSearch1DPLAN = _strSearch1DPLAN
        End Get
        Set(ByVal value As String)
            _strSearch1DPLAN = value
        End Set
    End Property

    Public Property strSearch2DPLAN() As String
        Get
            strSearch2DPLAN = _strSearch2DPLAN
        End Get
        Set(ByVal value As String)
            _strSearch2DPLAN = value
        End Set
    End Property

    Public Property strSearch3DPLAN() As String
        Get
            strSearch3DPLAN = _strSearch3DPLAN
        End Get
        Set(ByVal value As String)
            _strSearch3DPLAN = value
        End Set
    End Property

    Public Property strSearch4DPLAN() As String
        Get
            strSearch4DPLAN = _strSearch4DPLAN
        End Get
        Set(ByVal value As String)
            _strSearch4DPLAN = value
        End Set
    End Property

    Public Property BrancNameDPlan() As String
        Get
            BrancNameDPlan = _BrancNameDPlan
        End Get
        Set(ByVal value As String)
            _BrancNameDPlan = value
        End Set
    End Property

    Public Property DriverNameDPlan() As String
        Get
            DriverNameDPlan = _DriverNameDPlan
        End Get
        Set(ByVal value As String)
            _DriverNameDPlan = value
        End Set
    End Property

    Public Property VehicleCodeDPlan() As String
        Get
            VehicleCodeDPlan = _VehicleCodeDPlan
        End Get
        Set(ByVal value As String)
            _VehicleCodeDPlan = value
        End Set
    End Property
    'delivery schedule plan header -->END

    'delivery schedule plan detail -->START
    Public Property Pk_TrDeliverySchedulePlanDetail() As Int64
        Get
            Pk_TrDeliverySchedulePlanDetail = _Pk_TrDeliverySchedulePlanDetail
        End Get
        Set(ByVal value As Int64)
            _Pk_TrDeliverySchedulePlanDetail = value
        End Set
    End Property

    Public Property Fk_TrDeliveryPlanHeader() As Int64
        Get
            Fk_TrDeliveryPlanHeader = _Fk_TrDeliveryPlanHeader
        End Get
        Set(ByVal value As Int64)
            _Fk_TrDeliveryPlanHeader = value
        End Set
    End Property

    Public Property Fk_TrDeliveryScheduleHeader() As Int64
        Get
            Fk_TrDeliveryScheduleHeader = _Fk_TrDeliveryScheduleHeader
        End Get
        Set(ByVal value As Int64)
            _Fk_TrDeliveryScheduleHeader = value
        End Set
    End Property

    Public Property Fk_TrSalesOrderHeader() As Int64
        Get
            Fk_TrSalesOrderHeader = _Fk_TrSalesOrderHeader
        End Get
        Set(ByVal value As Int64)
            _Fk_TrSalesOrderHeader = value
        End Set
    End Property

    Public Property Description_SO() As String
        Get
            Description_SO = _Description_SO
        End Get
        Set(ByVal value As String)
            _Description_SO = value
        End Set
    End Property

    Public Property Fk_MsItem() As Int64
        Get
            Fk_MsItem = _Fk_MsItem
        End Get
        Set(ByVal value As Int64)
            _Fk_MsItem = value
        End Set
    End Property

    Public Property Quantity_Plan() As Integer
        Get
            Quantity_Plan = _Quantity_Plan
        End Get
        Set(ByVal value As Integer)
            _Quantity_Plan = value
        End Set
    End Property

    Public Property UoMName_Plan() As String
        Get
            UoMName_Plan = _UoMName_Plan
        End Get
        Set(ByVal value As String)
            _UoMName_Plan = value
        End Set
    End Property

    Public Property Fk_CustomerFrom() As Int64
        Get
            Fk_CustomerFrom = _Fk_CustomerFrom
        End Get
        Set(ByVal value As Int64)
            _Fk_CustomerFrom = value
        End Set
    End Property

    Public Property Fk_CustomerTo() As Int64
        Get
            Fk_CustomerTo = _Fk_CustomerTo
        End Get
        Set(ByVal value As Int64)
            _Fk_CustomerTo = value
        End Set
    End Property

    Public Property Fk_Destination() As Int64
        Get
            Fk_Destination = _Fk_Destination
        End Get
        Set(ByVal value As Int64)
            _Fk_Destination = value
        End Set
    End Property

    Public Property Fk_DriverPlan() As Int64
        Get
            Fk_DriverPlan = _Fk_DriverPlan
        End Get
        Set(ByVal value As Int64)
            _Fk_DriverPlan = value
        End Set
    End Property

    Public Property Fk_VehiclePlan() As Int64
        Get
            Fk_VehiclePlan = _Fk_VehiclePlan
        End Get
        Set(ByVal value As Int64)
            _Fk_VehiclePlan = value
        End Set
    End Property

    Public Property Delivery_Date() As DateTime
        Get
            Delivery_Date = _Delivery_Date
        End Get
        Set(ByVal value As DateTime)
            _Delivery_Date = value
        End Set
    End Property

    Public Property StartTime_Plan() As String
        Get
            StartTime_Plan = _StartTime_Plan
        End Get
        Set(ByVal value As String)
            _StartTime_Plan = value
        End Set
    End Property

    Public Property FinishTime_Plan() As String
        Get
            FinishTime_Plan = _FinishTime_Plan
        End Get
        Set(ByVal value As String)
            _FinishTime_Plan = value
        End Set
    End Property

    Public Property TripNo_Plan() As Int64
        Get
            TripNo_Plan = _TripNo_Plan
        End Get
        Set(ByVal value As Int64)
            _TripNo_Plan = value
        End Set
    End Property

    Public Property KM_Plan() As Integer
        Get
            KM_Plan = _KM_Plan
        End Get
        Set(ByVal value As Integer)
            _KM_Plan = value
        End Set
    End Property

    Public Property Fuel_LiterPlan() As Integer
        Get
            Fuel_LiterPlan = _Fuel_LiterPlan
        End Get
        Set(ByVal value As Integer)
            _Fuel_LiterPlan = value
        End Set
    End Property

    Public Property Fuel_PricePlan() As Decimal
        Get
            Fuel_PricePlan = _Fuel_PricePlan
        End Get
        Set(ByVal value As Decimal)
            _Fuel_PricePlan = value
        End Set
    End Property

    Public Property Price_TripPlan() As Decimal
        Get
            Price_TripPlan = _Price_TripPlan
        End Get
        Set(ByVal value As Decimal)
            _Price_TripPlan = value
        End Set
    End Property

    Public Property Price_TollPlan() As Decimal
        Get
            Price_TollPlan = _Price_TollPlan
        End Get
        Set(ByVal value As Decimal)
            _Price_TollPlan = value
        End Set
    End Property

    Public Property Price_FeePlan() As Decimal
        Get
            Price_FeePlan = _Price_FeePlan
        End Get
        Set(ByVal value As Decimal)
            _Price_FeePlan = value
        End Set
    End Property

    Public Property Price_CooliePlan() As Decimal
        Get
            Price_CooliePlan = _Price_CooliePlan
        End Get
        Set(ByVal value As Decimal)
            _Price_CooliePlan = value
        End Set
    End Property

    Public Property Price_PJRPlan() As Decimal
        Get
            Price_PJRPlan = _Price_PJRPlan
        End Get
        Set(ByVal value As Decimal)
            _Price_PJRPlan = value
        End Set
    End Property

    Public Property Price_TenurePlan() As Decimal
        Get
            Price_TenurePlan = _Price_TenurePlan
        End Get
        Set(ByVal value As Decimal)
            _Price_TenurePlan = value
        End Set
    End Property

    Public Property Price_WastePlan() As Decimal
        Get
            Price_WastePlan = _Price_WastePlan
        End Get
        Set(ByVal value As Decimal)
            _Price_WastePlan = value
        End Set
    End Property

    Public Property Price_AssistPlan() As Decimal
        Get
            Price_AssistPlan = _Price_AssistPlan
        End Get
        Set(ByVal value As Decimal)
            _Price_AssistPlan = value
        End Set
    End Property

    Public Property Total_PricePlan() As Decimal
        Get
            Total_PricePlan = _Total_PricePlan
        End Get
        Set(ByVal value As Decimal)
            _Total_PricePlan = value
        End Set
    End Property

    Public Property Decription_Detail() As String
        Get
            Decription_Detail = _Decription_Detail
        End Get
        Set(ByVal value As String)
            _Decription_Detail = value
        End Set
    End Property

    Public Property Fk_TrSalesOrderDetail_DPH() As Int64
        Get
            Fk_TrSalesOrderDetail_DPH = _Fk_TrSalesOrderDetail_DPH
        End Get
        Set(ByVal value As Int64)
            _Fk_TrSalesOrderDetail_DPH = value
        End Set
    End Property

    Public Property Fk_WarehouseDPLAN() As Int64
        Get
            Fk_WarehouseDPLAN = _Fk_WarehouseDPLAN
        End Get
        Set(ByVal value As Int64)
            _Fk_WarehouseDPLAN = value
        End Set
    End Property

    Public Property DtDetailTripDeliveryPlan() As DataTable
        Get
            DtDetailTripDeliveryPlan = _DtDetailTripDeliveryPlan
        End Get
        Set(ByVal value As DataTable)
            _DtDetailTripDeliveryPlan = value
        End Set
    End Property

    Public Property DtDetailItemDeliveryPlan() As DataTable
        Get
            DtDetailItemDeliveryPlan = _DtDetailItemDeliveryPlan
        End Get
        Set(ByVal value As DataTable)
            _DtDetailItemDeliveryPlan = value
        End Set
    End Property

    Public Property SalesQuotationCode_DPH() As String
        Get
            SalesQuotationCode_DPH = _SalesQuotationCode_DPH
        End Get
        Set(ByVal value As String)
            _SalesQuotationCode_DPH = value
        End Set
    End Property

    Public Property TypeDeliverySchedulePlan() As String
        Get
            TypeDeliverySchedulePlan = _TypeDeliverySchedulePlan
        End Get
        Set(ByVal value As String)
            _TypeDeliverySchedulePlan = value
        End Set
    End Property

    Public Property PageDeliverySchedulePlan() As String
        Get
            PageDeliverySchedulePlan = _PageDeliverySchedulePlan
        End Get
        Set(ByVal value As String)
            _PageDeliverySchedulePlan = value
        End Set
    End Property

    Public Property ItemParentCode() As String
        Get
            ItemParentCode = _ItemParentCode
        End Get
        Set(ByVal value As String)
            _ItemParentCode = value
        End Set
    End Property
    Public Property ItemParentName() As String
        Get
            ItemParentName = _ItemParentName
        End Get
        Set(ByVal value As String)
            _ItemParentName = value
        End Set
    End Property
    Public Property UoMCode() As String
        Get
            UoMCode = _UoMCode
        End Get
        Set(ByVal value As String)
            _UoMCode = value
        End Set
    End Property
    Public Property CustomerFromName() As String
        Get
            CustomerFromName = _CustomerFromName
        End Get
        Set(ByVal value As String)
            _CustomerFromName = value
        End Set
    End Property
    Public Property CustomerToName() As String
        Get
            CustomerToName = _CustomerToName
        End Get
        Set(ByVal value As String)
            _CustomerToName = value
        End Set
    End Property
    Public Property VehicleCode() As String
        Get
            VehicleCode = _VehicleCode
        End Get
        Set(ByVal value As String)
            _VehicleCode = value
        End Set
    End Property

    Public Property TotalMinutes() As String
        Get
            TotalMinutes = _TotalMinutes
        End Get
        Set(ByVal value As String)
            _TotalMinutes = value
        End Set
    End Property

    'pop select item in Delivery Schedule Plan -->START
    Public Property PageItemBySalesOrder() As String
        Get
            PageItemBySalesOrder = _PageItemBySalesOrder
        End Get
        Set(ByVal value As String)
            _PageItemBySalesOrder = value
        End Set
    End Property

    Public Property SearchTermItemBySalesOrder() As String
        Get
            SearchTermItemBySalesOrder = _SearchTermItemBySalesOrder
        End Get
        Set(ByVal value As String)
            _SearchTermItemBySalesOrder = value
        End Set
    End Property

    Public Property CurrentPageItemBySalesOrder() As Integer
        Get
            CurrentPageItemBySalesOrder = _CurrentPageItemBySalesOrder
        End Get
        Set(ByVal value As Integer)
            _CurrentPageItemBySalesOrder = value
        End Set
    End Property

    Public Property ResultItemBySalesOrder() As Integer
        Get
            ResultItemBySalesOrder = _CurrentPageItemBySalesOrder
        End Get
        Set(ByVal value As Integer)
            _CurrentPageItemBySalesOrder = value
        End Set
    End Property

    Public Property OrderTermItemBySalesOrder() As String
        Get
            OrderTermItemBySalesOrder = _OrderTermItemBySalesOrder
        End Get
        Set(ByVal value As String)
            _OrderTermItemBySalesOrder = value
        End Set
    End Property

    Public Property Search1PopItemBySO() As String
        Get
            Search1PopItemBySO = _Search1PopItemBySO
        End Get
        Set(ByVal value As String)
            _Search1PopItemBySO = value
        End Set
    End Property

    Public Property SearchTermPopDeliveryPlanSO() As String
        Get
            SearchTermPopDeliveryPlanSO = _SearchTermPopDeliveryPlanSO
        End Get
        Set(ByVal value As String)
            _SearchTermPopDeliveryPlanSO = value
        End Set
    End Property

    Public Property CurrentPagePopDeliveryPlanSO() As Integer
        Get
            CurrentPagePopDeliveryPlanSO = _CurrentPagePopDeliveryPlanSO
        End Get
        Set(ByVal value As Integer)
            _CurrentPagePopDeliveryPlanSO = value
        End Set
    End Property

    Public Property OrderTermPopDeliveryPlanSO() As String
        Get
            OrderTermPopDeliveryPlanSO = _OrderTermPopDeliveryPlanSO
        End Get
        Set(ByVal value As String)
            _OrderTermPopDeliveryPlanSO = value
        End Set
    End Property
    Public Property DeliveryTypePlanPopItem() As String
        Get
            DeliveryTypePlanPopItem = _DeliveryTypePlanPopItem
        End Get
        Set(ByVal value As String)
            _DeliveryTypePlanPopItem = value
        End Set
    End Property
    Public Property SearchTermPopWODplan() As String
        Get
            SearchTermPopWODplan = _SearchTermPopWODplan
        End Get
        Set(ByVal value As String)
            _SearchTermPopWODplan = value
        End Set
    End Property
    Public Property SearchTermPopDeliveryPlanWH() As String
        Get
            SearchTermPopDeliveryPlanWH = _SearchTermPopDeliveryPlanWH
        End Get
        Set(ByVal value As String)
            _SearchTermPopDeliveryPlanWH = value
        End Set
    End Property
    Public Property CurrentPagePopDeliveryPlanWH() As Integer
        Get
            CurrentPagePopDeliveryPlanWH = _CurrentPagePopDeliveryPlanWH
        End Get
        Set(ByVal value As Integer)
            _CurrentPagePopDeliveryPlanWH = value
        End Set
    End Property
    Public Property CurrentPagePopWODplan() As Integer
        Get
            CurrentPagePopWODplan = _CurrentPagePopWODplan
        End Get
        Set(ByVal value As Integer)
            _CurrentPagePopWODplan = value
        End Set
    End Property
    Public Property OrderTermPopDeliveryPlanWH() As String
        Get
            OrderTermPopDeliveryPlanWH = _OrderTermPopDeliveryPlanWH
        End Get
        Set(ByVal value As String)
            _OrderTermPopDeliveryPlanWH = value
        End Set
    End Property
    Public Property OrderTermPopWODplan() As String
        Get
            OrderTermPopWODplan = _OrderTermPopWODplan
        End Get
        Set(ByVal value As String)
            _OrderTermPopWODplan = value
        End Set
    End Property

    Public Property SearchTermPopAssetPlan() As String
        Get
            SearchTermPopAssetPlan = _SearchTermPopAssetPlan
        End Get
        Set(ByVal value As String)
            _SearchTermPopAssetPlan = value
        End Set
    End Property
    Public Property CurrentPagePopAssetPlan() As Integer
        Get
            CurrentPagePopAssetPlan = _CurrentPagePopAssetPlan
        End Get
        Set(ByVal value As Integer)
            _CurrentPagePopAssetPlan = value
        End Set
    End Property
    Public Property OrderTermPopAssetPlan() As String
        Get
            OrderTermPopAssetPlan = _OrderTermPopAssetPlan
        End Get
        Set(ByVal value As String)
            _OrderTermPopAssetPlan = value
        End Set
    End Property
    Public Property DeliveryTypePopAssetPlan() As String
        Get
            DeliveryTypePopAssetPlan = _DeliveryTypePopAssetPlan
        End Get
        Set(ByVal value As String)
            _DeliveryTypePopAssetPlan = value
        End Set
    End Property

    Public Property Fk_TrAssetSalesDetailDplan() As Int64
        Get
            Fk_TrAssetSalesDetailDplan = _Fk_TrAssetSalesDetailDplan
        End Get
        Set(ByVal value As Int64)
            _Fk_TrAssetSalesDetailDplan = value
        End Set
    End Property

    Public Property Fk_TrAssetRegistrationDplan() As Int64
        Get
            Fk_TrAssetRegistrationDplan = _Fk_TrAssetRegistrationDplan
        End Get
        Set(ByVal value As Int64)
            _Fk_TrAssetRegistrationDplan = value
        End Set
    End Property

    Public Property Fk_TrAssetWriteOffDPlan() As Int64
        Get
            Fk_TrAssetWriteOffDPlan = _Fk_TrAssetWriteOffDPlan
        End Get
        Set(ByVal value As Int64)
            _Fk_TrAssetWriteOffDPlan = value
        End Set
    End Property

    Public Property Fk_TrAssetMutationDPlan() As Int64
        Get
            Fk_TrAssetMutationDPlan = _Fk_TrAssetMutationDPlan
        End Get
        Set(ByVal value As Int64)
            _Fk_TrAssetMutationDPlan = value
        End Set
    End Property

    Public Property Code_AssetMutationPlan() As String
        Get
            Code_AssetMutationPlan = _Code_AssetMutationPlan
        End Get
        Set(ByVal value As String)
            _Code_AssetMutationPlan = value
        End Set
    End Property

    Public Property AssetRegistrationCodeDPlan() As String
        Get
            AssetRegistrationCodeDPlan = _AssetRegistrationCodeDPlan
        End Get
        Set(ByVal value As String)
            _AssetRegistrationCodeDPlan = value
        End Set
    End Property

    Public Property AssetRegistrationNameDPlan() As String
        Get
            AssetRegistrationNameDPlan = _AssetRegistrationNameDPlan
        End Get
        Set(ByVal value As String)
            _AssetRegistrationNameDPlan = value
        End Set
    End Property

    'pop select item in Delivery Schedule Plan -->END
#End Region

#Region "PROPERTY DELIVERY NOTE"

    Public Property Pk_TrDeliveryNoteHeader() As Int64
        Get
            Pk_TrDeliveryNoteHeader = _Pk_TrDeliveryNoteHeader
        End Get
        Set(ByVal value As Int64)
            _Pk_TrDeliveryNoteHeader = value
        End Set
    End Property

    Public Property Fk_TrDeliverySchedulePlanDetail_DNH() As Int64
        Get
            Fk_TrDeliverySchedulePlanDetail_DNH = _Fk_TrDeliverySchedulePlanDetail_DNH
        End Get
        Set(ByVal value As Int64)
            _Fk_TrDeliverySchedulePlanDetail_DNH = value
        End Set
    End Property

    Public Property DeliveryPlanCode_DNH() As String
        Get
            DeliveryPlanCode_DNH = _DeliveryPlanCode_DNH
        End Get
        Set(ByVal value As String)
            _DeliveryPlanCode_DNH = value
        End Set
    End Property

    Public Property DeliveryNoteCode() As String
        Get
            DeliveryNoteCode = _DeliveryNoteCode
        End Get
        Set(ByVal value As String)
            _DeliveryNoteCode = value
        End Set
    End Property

    Public Property DeliveryNoteDate() As DateTime
        Get
            DeliveryNoteDate = _DeliveryNoteDate
        End Get
        Set(ByVal value As DateTime)
            _DeliveryNoteDate = value
        End Set
    End Property

    Public Property DeliveryNoteDate_DNH() As DateTime
        Get
            DeliveryNoteDate_DNH = _DeliveryNoteDate_DNH
        End Get
        Set(ByVal value As DateTime)
            _DeliveryNoteDate_DNH = value
        End Set
    End Property

    Public Property Fk_CustName_DNH() As Int64
        Get
            Fk_CustName_DNH = _Fk_CustName_DNH
        End Get
        Set(ByVal value As Int64)
            _Fk_CustName_DNH = value
        End Set
    End Property

    Public Property Customer_DNH() As String
        Get
            Customer_DNH = _CustName_DNH
        End Get
        Set(ByVal value As String)
            _CustName_DNH = value
        End Set
    End Property

    Public Property Fk_Destination_DNH() As Int64
        Get
            Fk_Destination_DNH = _Fk_Destination_DNH
        End Get
        Set(ByVal value As Int64)
            _Fk_Destination_DNH = value
        End Set
    End Property

    Public Property Destination_DNH() As String
        Get
            Destination_DNH = _Destination_DNH
        End Get
        Set(ByVal value As String)
            _Destination_DNH = value
        End Set
    End Property

    Public Property Fk_DriverName_DNH() As Int64
        Get
            Fk_DriverName_DNH = _Fk_DriverName_DNH
        End Get
        Set(ByVal value As Int64)
            _Fk_DriverName_DNH = value
        End Set
    End Property

    Public Property Driver_DNH() As String
        Get
            Driver_DNH = _DriverName_DNH
        End Get
        Set(ByVal value As String)
            _DriverName_DNH = value
        End Set
    End Property

    Public Property EmployeeName_DNH() As String
        Get
            EmployeeName_DNH = _EmployeeName_DNH
        End Get
        Set(ByVal value As String)
            _EmployeeName_DNH = value
        End Set
    End Property


    Public Property Fk_MsVehicle_DNH() As Int64
        Get
            Fk_MsVehicle_DNH = _Fk_MsVehicle_DNH
        End Get
        Set(ByVal value As Int64)
            _Fk_MsVehicle_DNH = value
        End Set
    End Property

    Public Property Vehicle_DNH() As String
        Get
            Vehicle_DNH = _VehicleCode_DNH
        End Get
        Set(ByVal value As String)
            _VehicleCode_DNH = value
        End Set
    End Property

    Public Property TripNo_DNH() As Int64
        Get
            TripNo_DNH = _TripNo_DNH
        End Get
        Set(ByVal value As Int64)
            _TripNo_DNH = value
        End Set
    End Property

    Public Property TripNoPlan_DNH() As Int64
        Get
            TripNoPlan_DNH = _TripNoPlan_DNH
        End Get
        Set(ByVal value As Int64)
            _TripNoPlan_DNH = value
        End Set
    End Property

    Public Property Fk_TrDeliveryPlanHeader_DNH() As Int64
        Get
            Fk_TrDeliveryPlanHeader_DNH = _Fk_TrDeliveryPlanHeader_DNH
        End Get
        Set(ByVal value As Int64)
            _Fk_TrDeliveryPlanHeader_DNH = value
        End Set
    End Property

    Public Property Description_DNH() As String
        Get
            Description_DNH = _Description_DNH
        End Get
        Set(ByVal value As String)
            _Description_DNH = value
        End Set
    End Property

    Public Property DeliveryNote_Close() As Int16
        Get
            DeliveryNote_Close = _DeliveryNote_Close
        End Get
        Set(ByVal value As Int16)
            _DeliveryNote_Close = value
        End Set
    End Property

    Public Property DeliveryNote_CancelSI() As Int16
        Get
            DeliveryNote_CancelSI = _DeliveryNote_CancelSI
        End Get
        Set(ByVal value As Int16)
            _DeliveryNote_CancelSI = value
        End Set
    End Property

    Public Property DeliveryNote_CancelSO() As Int16
        Get
            DeliveryNote_CancelSO = _DeliveryNote_CancelSO
        End Get
        Set(ByVal value As Int16)
            _DeliveryNote_CancelSO = value
        End Set
    End Property

    Public Property DeliveryNote_Cancel() As Int16
        Get
            DeliveryNote_Cancel = _DeliveryNote_Cancel
        End Get
        Set(ByVal value As Int16)
            _DeliveryNote_Cancel = value
        End Set
    End Property

    Public Property ReminderDN() As Int16
        Get
            ReminderDN = _ReminderDN
        End Get
        Set(ByVal value As Int16)
            _ReminderDN = value
        End Set
    End Property

    Public Property ApprovalStatus_DNH() As String
        Get
            ApprovalStatus_DNH = _ApprovalStatus_DNH
        End Get
        Set(ByVal value As String)
            _ApprovalStatus_DNH = value
        End Set
    End Property

    Public Property ApprovalRemarks_DNH() As String
        Get
            ApprovalRemarks_DNH = _ApprovalRemarks_DNH
        End Get
        Set(ByVal value As String)
            _ApprovalRemarks_DNH = value
        End Set
    End Property

    Public Property ApprovalLevel_DNH() As Integer
        Get
            ApprovalLevel_DNH = _ApprovalLevel_DNH
        End Get
        Set(ByVal value As Integer)
            _ApprovalLevel_DNH = value
        End Set
    End Property

    Public Property ApprovalPosition_DNH() As Int64
        Get
            ApprovalPosition_DNH = _ApprovalPosition_DNH
        End Get
        Set(ByVal value As Int64)
            _ApprovalPosition_DNH = value
        End Set
    End Property

    Public Property AlternatePositionApproval_DNH() As Int64
        Get
            AlternatePositionApproval_DNH = _AlternatePositionApproval_DNH
        End Get
        Set(ByVal value As Int64)
            _AlternatePositionApproval_DNH = value
        End Set
    End Property

    Public Property CreatorDate_DNH() As DateTime
        Get
            CreatorDate_DNH = _CreatorDate_DNH
        End Get
        Set(ByVal value As DateTime)
            _CreatorDate_DNH = value
        End Set
    End Property

    Public Property Fk_CreatorUser_DNH() As Int64
        Get
            Fk_CreatorUser_DNH = _Fk_CreatorUser_DNH
        End Get
        Set(ByVal value As Int64)
            _Fk_CreatorUser_DNH = value
        End Set
    End Property

    Public Property CreatorUser_DNH() As String
        Get
            CreatorUser_DNH = _CreatorUser_DNH
        End Get
        Set(ByVal value As String)
            _CreatorUser_DNH = value
        End Set
    End Property

    Public Property CreatorPosition_DNH() As Int64
        Get
            CreatorPosition_DNH = _CreatorPosition_DNH
        End Get
        Set(ByVal value As Int64)
            _CreatorPosition_DNH = value
        End Set
    End Property

    Public Property EditorPosition_DNH() As Int64
        Get
            EditorPosition_DNH = _EditorPosition_DNH
        End Get
        Set(ByVal value As Int64)
            _EditorPosition_DNH = value
        End Set
    End Property

    Public Property ApprovalDay_DNH() As Integer
        Get
            ApprovalDay_DNH = _ApprovalDay_DNH
        End Get
        Set(ByVal value As Integer)
            _ApprovalDay_DNH = value
        End Set
    End Property

    Public Property Fk_EditorUser_DNH() As Int64
        Get
            Fk_EditorUser_DNH = _Fk_EditorUser_DNH
        End Get
        Set(ByVal value As Int64)
            _Fk_EditorUser_DNH = value
        End Set
    End Property

    Public Property EditorUser_DNH() As String
        Get
            EditorUser_DNH = _EditorUser_DNH
        End Get
        Set(ByVal value As String)
            _EditorUser_DNH = value
        End Set
    End Property

    Public Property LastEditorDate_DNH() As DateTime
        Get
            LastEditorDate_DNH = _LastEditorDate_DNH
        End Get
        Set(ByVal value As DateTime)
            _LastEditorDate_DNH = value
        End Set
    End Property

    Public Property DeliveryNoteCode_DNH() As String
        Get
            DeliveryNoteCode_DNH = _DeliveryNoteCode_DNH
        End Get
        Set(ByVal value As String)
            _DeliveryNoteCode_DNH = value
        End Set
    End Property

    Public Property Fk_TrDeliveryPlanDetailTrip_DNH() As Int64
        Get
            Fk_TrDeliveryPlanDetailTrip_DNH = _Fk_TrDeliveryPlanDetailTrip_DNH
        End Get
        Set(ByVal value As Int64)
            _Fk_TrDeliveryPlanDetailTrip_DNH = value
        End Set
    End Property

    Public Property Fk_MsDriver_DNH() As Int64
        Get
            Fk_MsDriver_DNH = _Fk_MsDriver_DNH
        End Get
        Set(ByVal value As Int64)
            _Fk_MsDriver_DNH = value
        End Set
    End Property

    Public Property Fk_TrDeliveryPlanDetailTripDNH() As Int64
        Get
            Fk_TrDeliveryPlanDetailTripDNH = _Fk_TrDeliveryPlanDetailTripDNH
        End Get
        Set(ByVal value As Int64)
            _Fk_TrDeliveryPlanDetailTripDNH = value
        End Set
    End Property

    Public Property Fk_TrDeliveryPlanHeaderDNH() As Int64
        Get
            Fk_TrDeliveryPlanHeaderDNH = _Fk_TrDeliveryPlanHeaderDNH
        End Get
        Set(ByVal value As Int64)
            _Fk_TrDeliveryPlanHeaderDNH = value
        End Set
    End Property

    Public Property DeliveryType_DNH() As String
        Get
            DeliveryType_DNH = _DeliveryType_DNH
        End Get
        Set(ByVal value As String)
            _DeliveryType_DNH = value
        End Set
    End Property

    Public Property Fk_MsBranchDNH() As Int64
        Get
            Fk_MsBranchDNH = _Fk_MsBranchDNH
        End Get
        Set(ByVal value As Int64)
            _Fk_MsBranchDNH = value
        End Set
    End Property

    Public Property BranchCode_DNH() As String
        Get
            BranchCode_DNH = _BranchCode_DNH
        End Get
        Set(ByVal value As String)
            _BranchCode_DNH = value
        End Set
    End Property

    Public Property DriverName_DNH() As String
        Get
            DriverName_DNH = _DriverName_DNH
        End Get
        Set(ByVal value As String)
            _DriverName_DNH = value
        End Set
    End Property

    Public Property VehicleCode_DNH() As String
        Get
            VehicleCode_DNH = _VehicleCode_DNH
        End Get
        Set(ByVal value As String)
            _VehicleCode_DNH = value
        End Set
    End Property

    Public Property CustName_DNH() As String
        Get
            CustName_DNH = _CustName_DNH
        End Get
        Set(ByVal value As String)
            _CustName_DNH = value
        End Set
    End Property

    Public Property isCreatedNextProcess_DNH() As Int16
        Get
            isCreatedNextProcess_DNH = _isCreatedNextProcess_DNH
        End Get
        Set(ByVal value As Int16)
            _isCreatedNextProcess_DNH = value
        End Set
    End Property

    Public Property isActive_DNH() As Int16
        Get
            isActive_DNH = _isActive_DNH
        End Get
        Set(ByVal value As Int16)
            _isActive_DNH = value
        End Set
    End Property

    Public Property Pk_TrDeliveryNoteDetail() As Int64
        Get
            Pk_TrDeliveryNoteDetail = _Pk_TrDeliveryNoteDetail
        End Get
        Set(ByVal value As Int64)
            _Pk_TrDeliveryNoteDetail = value
        End Set
    End Property

    Public Property Fk_TrDeliveryPlanDetailItem_DND() As Int64
        Get
            Fk_TrDeliveryPlanDetailItem_DND = _Fk_TrDeliveryPlanDetailItem_DND
        End Get
        Set(ByVal value As Int64)
            _Fk_TrDeliveryPlanDetailItem_DND = value
        End Set
    End Property

    Public Property Fk_TrDeliveryNoteHeader_DND() As Int64
        Get
            Fk_TrDeliveryNoteHeader_DND = _Fk_TrDeliveryNoteHeader_DND
        End Get
        Set(ByVal value As Int64)
            _Fk_TrDeliveryNoteHeader_DND = value
        End Set
    End Property

    Public Property Fk_TrSalesOrderHeader_DND() As Int64
        Get
            Fk_TrSalesOrderHeader_DND = _Fk_TrSalesOrderHeader_DND
        End Get
        Set(ByVal value As Int64)
            _Fk_TrSalesOrderHeader_DND = value
        End Set
    End Property

    Public Property Fk_TrSalesOrderDetail_DND() As Int64
        Get
            Fk_TrSalesOrderDetail_DND = _Fk_TrSalesOrderDetail_DND
        End Get
        Set(ByVal value As Int64)
            _Fk_TrSalesOrderDetail_DND = value
        End Set
    End Property

    Public Property SalesOrderCode_DND() As String
        Get
            SalesOrderCode_DND = _SalesOrderCode_DND
        End Get
        Set(ByVal value As String)
            _SalesOrderCode_DND = value
        End Set
    End Property

    Public Property Description_SO_DND() As String
        Get
            Description_SO_DND = _Description_SO_DND
        End Get
        Set(ByVal value As String)
            _Description_SO_DND = value
        End Set
    End Property

    Public Property Fk_MsItem_DND() As Int64
        Get
            Fk_MsItem_DND = _Fk_MsItem_DND
        End Get
        Set(ByVal value As Int64)
            _Fk_MsItem_DND = value
        End Set
    End Property

    Public Property Fk_MsUoM_DND() As Int64
        Get
            Fk_MsUoM_DND = _Fk_MsUoM_DND
        End Get
        Set(ByVal value As Int64)
            _Fk_MsUoM_DND = value
        End Set
    End Property

    Public Property ItemParentName_DND() As String
        Get
            ItemParentName_DND = _ItemParentName_DND
        End Get
        Set(ByVal value As String)
            _ItemParentName_DND = value
        End Set
    End Property

    Public Property TypesOfPurpose_DND() As String
        Get
            TypesOfPurpose_DND = _TypesOfPurpose_DND
        End Get
        Set(ByVal value As String)
            _TypesOfPurpose_DND = value
        End Set
    End Property

    Public Property WarehouseName_DND() As String
        Get
            WarehouseName_DND = _WarehouseName_DND
        End Get
        Set(ByVal value As String)
            _WarehouseName_DND = value
        End Set
    End Property

    Public Property Code_WriteOff_DND() As String
        Get
            Code_WriteOff_DND = _Code_WriteOff_DND
        End Get
        Set(ByVal value As String)
            _Code_WriteOff_DND = value
        End Set
    End Property

    Public Property Code_AssetMutation_DND() As String
        Get
            Code_AssetMutation_DND = _Code_AssetMutation_DND
        End Get
        Set(ByVal value As String)
            _Code_AssetMutation_DND = value
        End Set
    End Property

    Public Property DeliveryNoteCode_DND() As String
        Get
            DeliveryNoteCode_DND = _DeliveryNoteCode_DND
        End Get
        Set(ByVal value As String)
            _DeliveryNoteCode_DND = value
        End Set
    End Property

    Public Property SalesQuotationCode_DND() As String
        Get
            SalesQuotationCode_DND = _SalesQuotationCode_DND
        End Get
        Set(ByVal value As String)
            _SalesQuotationCode_DND = value
        End Set
    End Property

    Public Property ItemParentCode_DND() As String
        Get
            ItemParentCode_DND = _ItemParentCode_DND
        End Get
        Set(ByVal value As String)
            _ItemParentCode_DND = value
        End Set
    End Property

    Public Property AssetRegistrationName_DND() As String
        Get
            AssetRegistrationName_DND = _AssetRegistrationName_DND
        End Get
        Set(ByVal value As String)
            _AssetRegistrationName_DND = value
        End Set
    End Property

    Public Property AssetRegistrationCode_DND() As String
        Get
            AssetRegistrationCode_DND = _AssetRegistrationCode_DND
        End Get
        Set(ByVal value As String)
            _AssetRegistrationCode_DND = value
        End Set
    End Property

    Public Property Quantity_DND() As Integer
        Get
            Quantity_DND = _Quantity_DND
        End Get
        Set(ByVal value As Integer)
            _Quantity_DND = value
        End Set
    End Property

    Public Property UoMName_DND() As String
        Get
            UoMName_DND = _UoMName_DND
        End Get
        Set(ByVal value As String)
            _UoMName_DND = value
        End Set
    End Property

    Public Property DescriptionWOSales_DND() As String
        Get
            DescriptionWOSales_DND = _DescriptionWOSales_DND
        End Get
        Set(ByVal value As String)
            _DescriptionWOSales_DND = value
        End Set
    End Property

    Public Property SalesQuotationCodeDND() As String
        Get
            SalesQuotationCodeDND = _SalesQuotationCodeDND
        End Get
        Set(ByVal value As String)
            _SalesQuotationCodeDND = value
        End Set
    End Property

    Public Property Fk_TrSalesQuotationHeader_DND() As Int64
        Get
            Fk_TrSalesQuotationHeader_DND = _Fk_TrSalesQuotationHeader_DND
        End Get
        Set(ByVal value As Int64)
            _Fk_TrSalesQuotationHeader_DND = value
        End Set
    End Property

    Public Property Quantity_DN() As Integer
        Get
            Quantity_DN = _Quantity_DN
        End Get
        Set(ByVal value As Integer)
            _Quantity_DN = value
        End Set
    End Property

    Public Property Exchange_Quantity() As Integer
        Get
            Exchange_Quantity = _Exchange_Quantity
        End Get
        Set(ByVal value As Integer)
            _Exchange_Quantity = value
        End Set
    End Property

    Public Property ItemParentCodeDND() As String
        Get
            ItemParentCodeDND = _ItemParentCodeDND
        End Get
        Set(ByVal value As String)
            _ItemParentCodeDND = value
        End Set
    End Property

    Public Property PartNumberDND() As String
        Get
            PartNumberDND = _PartNumberDND
        End Get
        Set(ByVal value As String)
            _PartNumberDND = value
        End Set
    End Property

    Public Property Decription_Detail_DND() As Integer
        Get
            Decription_Detail_DND = _Decription_Detail_DND
        End Get
        Set(ByVal value As Integer)
            _Decription_Detail_DND = value
        End Set
    End Property

    Public Property isActive_DND() As Int64
        Get
            isActive_DND = _isActive_DND
        End Get
        Set(ByVal value As Int64)
            _isActive_DND = value
        End Set
    End Property

    Public Property dtDetailDN() As DataTable
        Get
            dtDetailDN = _dtDetailDN
        End Get
        Set(ByVal value As DataTable)
            _dtDetailDN = value
        End Set
    End Property

    Public Property OrderTerm_DN() As String
        Get
            OrderTerm_DN = _OrderTerm_DN
        End Get
        Set(ByVal value As String)
            _OrderTerm_DN = value
        End Set
    End Property

    Public Property SearchTerm_DN() As String
        Get
            SearchTerm_DN = _SearchTerm_DN
        End Get
        Set(ByVal value As String)
            _SearchTerm_DN = value
        End Set
    End Property

    Public Property CurrentPage_DN() As Int64
        Get
            CurrentPage_DN = _CurrentPage_DN
        End Get
        Set(ByVal value As Int64)
            _CurrentPage_DN = value
        End Set
    End Property

    Public Property Search1DN() As String
        Get
            Search1DN = _Search1DN
        End Get
        Set(ByVal value As String)
            _Search1DN = value
        End Set
    End Property

    Public Property Search2DN() As String
        Get
            Search2DN = _Search2DN
        End Get
        Set(ByVal value As String)
            _Search2DN = value
        End Set
    End Property

    Public Property Search3DN() As Int64
        Get
            Search3DN = _Search3DN
        End Get
        Set(ByVal value As Int64)
            _Search3DN = value
        End Set
    End Property

    Public Property Search4DN() As Int64
        Get
            Search4DN = _Search4DN
        End Get
        Set(ByVal value As Int64)
            _Search4DN = value
        End Set
    End Property

    Public Property CloseReason_DN() As String
        Get
            CloseReason_DN = _CloseReason_DN
        End Get
        Set(ByVal value As String)
            _CloseReason_DN = value
        End Set
    End Property

    Public Property CancelReason_DN() As String
        Get
            CancelReason_DN = _CancelReason_DN
        End Get
        Set(ByVal value As String)
            _CancelReason_DN = value
        End Set
    End Property

    Public Property PageDeliveryNote() As String
        Get
            PageDeliveryNote = _PageDeliveryNote
        End Get
        Set(ByVal value As String)
            _PageDeliveryNote = value
        End Set
    End Property

    Public Property TypeDeliveryDeliveryNote() As String
        Get
            TypeDeliveryDeliveryNote = _TypeDeliveryDeliveryNote
        End Get
        Set(ByVal value As String)
            _TypeDeliveryDeliveryNote = value
        End Set
    End Property

    Public Property DescriptionAuditDN() As String
        Get
            DescriptionAuditDN = _DescriptionAuditDN
        End Get
        Set(ByVal value As String)
            _DescriptionAuditDN = value
        End Set
    End Property

    'pop up destinations start
    Public Property SearchTermDestination() As String
        Get
            SearchTermDestination = _SearchTermDestination
        End Get
        Set(ByVal value As String)
            _SearchTermDestination = value
        End Set
    End Property

    Public Property CurrentPageDestination() As Integer
        Get
            CurrentPageDestination = _CurrentPageDestination
        End Get
        Set(ByVal value As Integer)
            _CurrentPageDestination = value
        End Set
    End Property

    Public Property OrderTermDestination() As String
        Get
            OrderTermDestination = _OrderTermDestination
        End Get
        Set(ByVal value As String)
            _OrderTermDestination = value
        End Set
    End Property

    Public Property Search1PopDestination() As String
        Get
            Search1PopDestination = _Search1PopDestination
        End Get
        Set(ByVal value As String)
            _Search1PopDestination = value
        End Set
    End Property
    'pop up destinations end

    'pop up item dn start
    Public Property SearchTermItemPop() As String
        Get
            SearchTermItemPop = _SearchTermItemPop
        End Get
        Set(ByVal value As String)
            _SearchTermItemPop = value
        End Set
    End Property

    Public Property CurrentPageItemPop() As Integer
        Get
            CurrentPageItemPop = _CurrentPageItemPop
        End Get
        Set(ByVal value As Integer)
            _CurrentPageItemPop = value
        End Set
    End Property

    Public Property OrderTermItemPop() As String
        Get
            OrderTermItemPop = _OrderTermItemPop
        End Get
        Set(ByVal value As String)
            _OrderTermItemPop = value
        End Set
    End Property

    Public Property Search1PopDelPlan() As String
        Get
            Search1PopDelPlan = _Search1PopDelPlan
        End Get
        Set(ByVal value As String)
            _Search1PopDelPlan = value
        End Set
    End Property

    Public Property Search1PopItemDN() As String
        Get
            Search1PopItemDN = _Search1PopItemDN
        End Get
        Set(ByVal value As String)
            _Search1PopItemDN = value
        End Set
    End Property

    Public Property CurrentPageItemAssetPop() As Int64
        Get
            CurrentPageItemAssetPop = _CurrentPageItemAssetPop
        End Get
        Set(ByVal value As Int64)
            _CurrentPageItemAssetPop = value
        End Set
    End Property

    Public Property SearchTermItemAssetPop() As String
        Get
            SearchTermItemAssetPop = _SearchTermItemAssetPop
        End Get
        Set(ByVal value As String)
            _SearchTermItemAssetPop = value
        End Set
    End Property

    Public Property OrderTermItemAssetPop() As String
        Get
            OrderTermItemAssetPop = _OrderTermItemAssetPop
        End Get
        Set(ByVal value As String)
            _OrderTermItemAssetPop = value
        End Set
    End Property

    Public Property SearchTermPopWHStock() As String
        Get
            SearchTermPopWHStock = _SearchTermPopWHStock
        End Get
        Set(ByVal value As String)
            _SearchTermPopWHStock = value
        End Set
    End Property

    Public Property CurrentPageItemPopWHStock() As Integer
        Get
            CurrentPageItemPopWHStock = _CurrentPageItemPopWHStock
        End Get
        Set(ByVal value As Integer)
            _CurrentPageItemPopWHStock = value
        End Set
    End Property

    Public Property OrderTermPopWHStock() As String
        Get
            OrderTermPopWHStock = _OrderTermPopWHStock
        End Get
        Set(ByVal value As String)
            _OrderTermPopWHStock = value
        End Set
    End Property
    'pop up item dn end
#End Region

#Region "PROPERTY DELIVERY SCHEDULE ACTUAL"
    'Header
    Public Property Pk_TrDeliveryScheduleActualHeader() As Int64
        Get
            Pk_TrDeliveryScheduleActualHeader = _Pk_TrDeliveryScheduleActualHeader
        End Get
        Set(ByVal value As Int64)
            _Pk_TrDeliveryScheduleActualHeader = value
        End Set
    End Property

    Public Property DeliveryActualCode() As String
        Get
            DeliveryActualCode = _DeliveryActualCode
        End Get
        Set(ByVal value As String)
            _DeliveryActualCode = value
        End Set
    End Property

    Public Property DeliveryActualDate() As DateTime
        Get
            DeliveryActualDate = _DeliveryActualDate
        End Get
        Set(ByVal value As DateTime)
            _DeliveryActualDate = value
        End Set
    End Property

    Public Property DeliveryType_DSAH() As String
        Get
            DeliveryType_DSAH = _DeliveryType_DSAH
        End Get
        Set(ByVal value As String)
            _DeliveryType_DSAH = value
        End Set
    End Property

    Public Property Description_DSAH() As String
        Get
            Description_DSAH = _Description_DSAH
        End Get
        Set(ByVal value As String)
            _Description_DSAH = value
        End Set
    End Property

    Public Property Fk_CreatorUser_DSAH() As Int64
        Get
            Fk_CreatorUser_DSAH = _Fk_CreatorUser_DSAH
        End Get
        Set(ByVal value As Int64)
            _Fk_CreatorUser_DSAH = value
        End Set
    End Property

    Public Property CreatorDate_DSAH() As DateTime
        Get
            CreatorDate_DSAH = _CreatorDate_DSAH
        End Get
        Set(ByVal value As DateTime)
            _CreatorDate_DSAH = value
        End Set
    End Property

    Public Property Fk_EditorUser_DSAH() As Int64
        Get
            Fk_EditorUser_DSAH = _Fk_EditorUser_DSAH
        End Get
        Set(ByVal value As Int64)
            _Fk_EditorUser_DSAH = value
        End Set
    End Property

    Public Property Fk_TrDeliveryPlanHeader_DSAH() As Int64
        Get
            Fk_TrDeliveryPlanHeader_DSAH = _Fk_TrDeliveryPlanHeader_DSAH
        End Get
        Set(ByVal value As Int64)
            _Fk_TrDeliveryPlanHeader_DSAH = value
        End Set
    End Property

    Public Property CreatorPosition_DSAH() As Int64
        Get
            CreatorPosition_DSAH = _CreatorPosition_DSAH
        End Get
        Set(ByVal value As Int64)
            _CreatorPosition_DSAH = value
        End Set
    End Property

    Public Property EditorPosition_DSAH() As Int64
        Get
            EditorPosition_DSAH = _EditorPosition_DSAH
        End Get
        Set(ByVal value As Int64)
            _EditorPosition_DSAH = value
        End Set
    End Property

    Public Property Fk_TrDeliveryPlanHeader_DActH() As Int64
        Get
            Fk_TrDeliveryPlanHeader_DActH = _Fk_TrDeliveryPlanHeader_DActH
        End Get
        Set(ByVal value As Int64)
            _Fk_TrDeliveryPlanHeader_DActH = value
        End Set
    End Property

    Public Property DeliveryPlanCode_DActH() As String
        Get
            DeliveryPlanCode_DActH = _DeliveryPlanCode_DActH
        End Get
        Set(ByVal value As String)
            _DeliveryPlanCode_DActH = value
        End Set
    End Property

    Public Property Description_DActH() As String
        Get
            Description_DActH = _Description_DActH
        End Get
        Set(ByVal value As String)
            _Description_DActH = value
        End Set
    End Property

    Public Property LastEditorDate_DSAH() As DateTime
        Get
            LastEditorDate_DSAH = _LastEditorDate_DSAH
        End Get
        Set(ByVal value As DateTime)
            _LastEditorDate_DSAH = value
        End Set
    End Property

    Public Property isActive_DSAH() As Int64
        Get
            isActive_DSAH = _isActive_DSAH
        End Get
        Set(ByVal value As Int64)
            _isActive_DSAH = value
        End Set
    End Property

    Public Property isCreatedNextProcess_DSAH() As Int64
        Get
            isCreatedNextProcess_DSAH = _isCreatedNextProcess_DSAH
        End Get
        Set(ByVal value As Int64)
            _isCreatedNextProcess_DSAH = value
        End Set
    End Property

    Public Property TypeDeliveryScheduleActual() As String
        Get
            TypeDeliveryScheduleActual = _TypeDeliveryScheduleActual
        End Get
        Set(ByVal value As String)
            _TypeDeliveryScheduleActual = value
        End Set
    End Property

    Public Property PageDeliveryScheduleActual() As String
        Get
            PageDeliveryScheduleActual = _PageDeliveryScheduleActual
        End Get
        Set(ByVal value As String)
            _PageDeliveryScheduleActual = value
        End Set
    End Property

    Public Property Description_Audit_DSAH() As String
        Get
            Description_Audit_DSAH = _Description_Audit_DSAH
        End Get
        Set(ByVal value As String)
            _Description_Audit_DSAH = value
        End Set
    End Property

    Public Property SearchTerm_DSAH() As String
        Get
            SearchTerm_DSAH = _SearchTerm_DSAH
        End Get
        Set(ByVal value As String)
            _SearchTerm_DSAH = value
        End Set
    End Property

    Public Property CurrentPage_DSAH() As Integer
        Get
            CurrentPage_DSAH = _CurrentPage_DSAH
        End Get
        Set(ByVal value As Integer)
            _CurrentPage_DSAH = value
        End Set
    End Property

    Public Property OrderTerm_DSAH() As String
        Get
            OrderTerm_DSAH = _OrderTerm_DSAH
        End Get
        Set(ByVal value As String)
            _OrderTerm_DSAH = value
        End Set
    End Property

    Public Property SearchTermPopDN_DSA() As String
        Get
            SearchTermPopDN_DSA = _SearchTermPopDN_DSA
        End Get
        Set(ByVal value As String)
            _SearchTermPopDN_DSA = value
        End Set
    End Property

    Public Property CurrentPagePopDN_DSA() As Integer
        Get
            CurrentPagePopDN_DSA = _CurrentPagePopDN_DSA
        End Get
        Set(ByVal value As Integer)
            _CurrentPagePopDN_DSA = value
        End Set
    End Property

    Public Property OrderTermPopDN_DSA() As String
        Get
            OrderTermPopDN_DSA = _OrderTermPopDN_DSA
        End Get
        Set(ByVal value As String)
            _OrderTermPopDN_DSA = value
        End Set
    End Property

    Public Property strSearch1DSA() As String
        Get
            strSearch1DSA = _strSearch1DSA
        End Get
        Set(ByVal value As String)
            _strSearch1DSA = value
        End Set
    End Property

    Public Property strSearch2DSA() As String
        Get
            strSearch2DSA = _strSearch2DSA
        End Get
        Set(ByVal value As String)
            _strSearch2DSA = value
        End Set
    End Property

    Public Property strSearch3DSA() As String
        Get
            strSearch3DSA = _strSearch3DSA
        End Get
        Set(ByVal value As String)
            _strSearch3DSA = value
        End Set
    End Property

    Public Property strSearch4DSA() As String
        Get
            strSearch4DSA = _strSearch4DSA
        End Get
        Set(ByVal value As String)
            _strSearch4DSA = value
        End Set
    End Property

    Public Property SearchTermDeliveryPlanPop() As String
        Get
            SearchTermDeliveryPlanPop = _SearchTermDeliveryPlanPop
        End Get
        Set(ByVal value As String)
            _SearchTermDeliveryPlanPop = value
        End Set
    End Property

    Public Property CurrentPageDeliveryPlanPop() As Integer
        Get
            CurrentPageDeliveryPlanPop = _CurrentPageDeliveryPlanPop
        End Get
        Set(ByVal value As Integer)
            _CurrentPageDeliveryPlanPop = value
        End Set
    End Property

    Public Property OrderTermDeliveryPlanPop() As String
        Get
            OrderTermDeliveryPlanPop = _OrderTermDeliveryPlanPop
        End Get
        Set(ByVal value As String)
            _OrderTermDeliveryPlanPop = value
        End Set
    End Property
    Public Property strSearch1() As String
        Get
            strSearch1 = _OrderTermDeliveryPlanPop
        End Get
        Set(ByVal value As String)
            _strSearch1 = value
        End Set
    End Property

    'detail
    Public Property Pk_TrDeliveryScheduleActualDetail() As Int64
        Get
            Pk_TrDeliveryScheduleActualDetail = _Pk_TrDeliveryScheduleActualDetail
        End Get
        Set(ByVal value As Int64)
            _Pk_TrDeliveryScheduleActualDetail = value
        End Set
    End Property

    Public Property Fk_TrDeliveryScheduleActualHeader() As Int64
        Get
            Fk_TrDeliveryScheduleActualHeader = _Fk_TrDeliveryScheduleActualHeader
        End Get
        Set(ByVal value As Int64)
            _Fk_TrDeliveryScheduleActualHeader = value
        End Set
    End Property

    Public Property Fk_TrDeliveryNoteHeader_DSAD() As Int64
        Get
            Fk_TrDeliveryNoteHeader_DSAD = _Fk_TrDeliveryNoteHeader_DSAD
        End Get
        Set(ByVal value As Int64)
            _Fk_TrDeliveryNoteHeader_DSAD = value
        End Set
    End Property

    Public Property Fk_TrDeliverySchedulePlanDetail_DSAD() As Int64
        Get
            Fk_TrDeliverySchedulePlanDetail_DSAD = _Fk_TrDeliverySchedulePlanDetail_DSAD
        End Get
        Set(ByVal value As Int64)
            _Fk_TrDeliverySchedulePlanDetail_DSAD = value
        End Set
    End Property

    Public Property Fk_TrSalesOrderHeader_DSAD() As Int64
        Get
            Fk_TrSalesOrderHeader_DSAD = _Fk_TrSalesOrderHeader_DSAD
        End Get
        Set(ByVal value As Int64)
            _Fk_TrSalesOrderHeader_DSAD = value
        End Set
    End Property

    Public Property Description_SO_DSAD() As String
        Get
            Description_SO_DSAD = _Description_SO_DSAD
        End Get
        Set(ByVal value As String)
            _Description_SO_DSAD = value
        End Set
    End Property

    Public Property Fk_MsItem_DSAD() As Int64
        Get
            Fk_MsItem_DSAD = _Fk_MsItem_DSAD
        End Get
        Set(ByVal value As Int64)
            _Fk_MsItem_DSAD = value
        End Set
    End Property

    Public Property Quantity_Actual() As Integer
        Get
            Quantity_Actual = _Quantity_Actual
        End Get
        Set(ByVal value As Integer)
            _Quantity_Actual = value
        End Set
    End Property

    Public Property Fk_CustomerFrom_DSAD() As Int64
        Get
            Fk_CustomerFrom_DSAD = _Fk_CustomerFrom_DSAD
        End Get
        Set(ByVal value As Int64)
            _Fk_CustomerFrom_DSAD = value
        End Set
    End Property

    Public Property Fk_CustomerTo_DSAD() As Int64
        Get
            Fk_CustomerTo_DSAD = _Fk_CustomerTo_DSAD
        End Get
        Set(ByVal value As Int64)
            _Fk_CustomerTo_DSAD = value
        End Set
    End Property

    Public Property Fk_Destination_DSAD() As Int64
        Get
            Fk_Destination_DSAD = _Fk_Destination_DSAD
        End Get
        Set(ByVal value As Int64)
            _Fk_Destination_DSAD = value
        End Set
    End Property

    Public Property Fk_DriverActual() As Int64
        Get
            Fk_DriverActual = _Fk_VehicleActual_DSAD
        End Get
        Set(ByVal value As Int64)
            _Fk_VehicleActual_DSAD = value
        End Set
    End Property

    Public Property Fk_VehicleActual() As Int64
        Get
            Fk_VehicleActual = _Fk_DriverActual_DSAD
        End Get
        Set(ByVal value As Int64)
            _Fk_DriverActual_DSAD = value
        End Set
    End Property

    Public Property Delivery_Date_DSAD() As DateTime
        Get
            Delivery_Date_DSAD = _Delivery_Date_DSAD
        End Get
        Set(ByVal value As DateTime)
            _Delivery_Date_DSAD = value
        End Set
    End Property

    Public Property StartTime_Actual() As String
        Get
            StartTime_Actual = _StartTime_Actual
        End Get
        Set(ByVal value As String)
            _StartTime_Actual = value
        End Set
    End Property

    Public Property FinishTime_Actual() As String
        Get
            FinishTime_Actual = _FinishTime_Actual
        End Get
        Set(ByVal value As String)
            _FinishTime_Actual = value
        End Set
    End Property

    Public Property TripNo_Actual() As Int64
        Get
            TripNo_Actual = _TripNo_Actual
        End Get
        Set(ByVal value As Int64)
            _TripNo_Actual = value
        End Set
    End Property

    Public Property KM_Actual() As Integer
        Get
            KM_Actual = _KM_Actual
        End Get
        Set(ByVal value As Integer)
            _KM_Actual = value
        End Set
    End Property

    Public Property Fuel_LiterActual() As Integer
        Get
            Fuel_LiterActual = _Fuel_LiterActual
        End Get
        Set(ByVal value As Integer)
            _Fuel_LiterActual = value
        End Set
    End Property

    Public Property Fuel_PriceActual() As Decimal
        Get
            Fuel_PriceActual = _Fuel_PriceActual
        End Get
        Set(ByVal value As Decimal)
            _Fuel_PriceActual = value
        End Set
    End Property

    Public Property Price_TripActual() As Decimal
        Get
            Price_TripActual = _Price_TripActual
        End Get
        Set(ByVal value As Decimal)
            _Price_TripActual = value
        End Set
    End Property

    Public Property Price_TollActual() As Decimal
        Get
            Price_TollActual = _Price_TollActual
        End Get
        Set(ByVal value As Decimal)
            _Price_TollActual = value
        End Set
    End Property

    Public Property Price_FeeActual() As Decimal
        Get
            Price_FeeActual = _Price_FeeActual
        End Get
        Set(ByVal value As Decimal)
            _Price_FeeActual = value
        End Set
    End Property

    Public Property Price_CoolieActual() As Decimal
        Get
            Price_CoolieActual = _Price_CoolieActual
        End Get
        Set(ByVal value As Decimal)
            _Price_CoolieActual = value
        End Set
    End Property

    Public Property Price_PJRActual() As Decimal
        Get
            Price_PJRActual = _Price_PJRActual
        End Get
        Set(ByVal value As Decimal)
            _Price_PJRActual = value
        End Set
    End Property

    Public Property Price_TenureActual() As Decimal
        Get
            Price_TenureActual = _Price_TenureActual
        End Get
        Set(ByVal value As Decimal)
            _Price_TenureActual = value
        End Set
    End Property

    Public Property Price_WasteActual() As Decimal
        Get
            Price_WasteActual = _Price_WasteActual
        End Get
        Set(ByVal value As Decimal)
            _Price_WasteActual = value
        End Set
    End Property

    Public Property Price_AssistActual() As Decimal
        Get
            Price_AssistActual = _Price_AssistActual
        End Get
        Set(ByVal value As Decimal)
            _Price_AssistActual = value
        End Set
    End Property

    Public Property Total_PriceActual() As Decimal
        Get
            Total_PriceActual = _Total_PriceActual
        End Get
        Set(ByVal value As Decimal)
            _Total_PriceActual = value
        End Set
    End Property

    Public Property Description_Detail_DSAD() As String
        Get
            Description_Detail_DSAD = _Description_Detail_DSAD
        End Get
        Set(ByVal value As String)
            _Description_Detail_DSAD = value
        End Set
    End Property

    Public Property DtDetailDeliveryActualDetailTrip() As DataTable
        Get
            DtDetailDeliveryActualDetailTrip = _DtDetailDeliveryActualDetailTrip
        End Get
        Set(ByVal value As DataTable)
            _DtDetailDeliveryActualDetailTrip = value
        End Set
    End Property

    Public Property DtDetailDeliveryActualDetailItem() As DataTable
        Get
            DtDetailDeliveryActualDetailItem = _DtDetailDeliveryActualDetailItem
        End Get
        Set(ByVal value As DataTable)
            _DtDetailDeliveryActualDetailItem = value
        End Set
    End Property

    'pop DN
    Public Property SearchTermPopDN() As String
        Get
            SearchTermPopDN = _SearchTermPopDN
        End Get
        Set(ByVal value As String)
            _SearchTermPopDN = value
        End Set
    End Property

    Public Property CurrentPagePopDN() As Integer
        Get
            CurrentPagePopDN = _CurrentPagePopDN
        End Get
        Set(ByVal value As Integer)
            _CurrentPagePopDN = value
        End Set
    End Property

    Public Property OrderTermPopDN() As String
        Get
            OrderTermPopDN = _OrderTermPopDN
        End Get
        Set(ByVal value As String)
            _OrderTermPopDN = value
        End Set
    End Property

    Public Property strSearch1PopDN() As String
        Get
            strSearch1PopDN = _strSearch1PopDN
        End Get
        Set(ByVal value As String)
            _strSearch1PopDN = value
        End Set
    End Property

    Public Property strSearch2PopDN() As String
        Get
            strSearch2PopDN = _strSearch2PopDN
        End Get
        Set(ByVal value As String)
            _strSearch2PopDN = value
        End Set
    End Property

    Public Property strSearch3PopDN() As String
        Get
            strSearch3PopDN = _strSearch3PopDN
        End Get
        Set(ByVal value As String)
            _strSearch3PopDN = value
        End Set
    End Property

    'retrieve after select DN
    Public Property Pk_TrDeliveryNoteHeader_DSAD() As Int64
        Get
            Pk_TrDeliveryNoteHeader_DSAD = _Pk_TrDeliveryNoteHeader_DSAD
        End Get
        Set(ByVal value As Int64)
            _Pk_TrDeliveryNoteHeader_DSAD = value
        End Set
    End Property

    Public Property DeliveryNoteCode_DSAD() As String
        Get
            DeliveryNoteCode_DSAD = _DeliveryNoteCode_DSAD
        End Get
        Set(ByVal value As String)
            _DeliveryNoteCode_DSAD = value
        End Set
    End Property

    Public Property TripNoPlan_DSAD() As Integer
        Get
            TripNoPlan_DSAD = _TripNoPlan_DSAD
        End Get
        Set(ByVal value As Integer)
            _TripNoPlan_DSAD = value
        End Set
    End Property

    Public Property SalesOrderCode_DSAD() As String
        Get
            SalesOrderCode_DSAD = _SalesOrderCode_DSAD
        End Get
        Set(ByVal value As String)
            _SalesOrderCode_DSAD = value
        End Set
    End Property

    Public Property ItemParentName_DSAD() As String
        Get
            ItemParentName_DSAD = _ItemParentName_DSAD
        End Get
        Set(ByVal value As String)
            _ItemParentName_DSAD = value
        End Set
    End Property

    Public Property CustomerFromName_DSAD() As String
        Get
            CustomerFromName_DSAD = _CustomerFromName_DSAD
        End Get
        Set(ByVal value As String)
            _CustomerFromName_DSAD = value
        End Set
    End Property

    Public Property CustomerToName_DSAD() As String
        Get
            CustomerToName_DSAD = _CustomerToName_DSAD
        End Get
        Set(ByVal value As String)
            _CustomerToName_DSAD = value
        End Set
    End Property

    Public Property Destination_DSAD() As String
        Get
            Destination_DSAD = _Destination_DSAD
        End Get
        Set(ByVal value As String)
            _Destination_DSAD = value
        End Set
    End Property

    Public Property Driver_DSAD() As String
        Get
            Driver_DSAD = _Driver_DSAD
        End Get
        Set(ByVal value As String)
            _Driver_DSAD = value
        End Set
    End Property

    Public Property VehicleCode_DSAD() As String
        Get
            VehicleCode_DSAD = _VehicleCode_DSAD
        End Get
        Set(ByVal value As String)
            _VehicleCode_DSAD = value
        End Set
    End Property

    'retrieve total all price
    Public Property Ttl_KM_Plan() As Decimal
        Get
            Ttl_KM_Plan = _Ttl_KM_Plan
        End Get
        Set(ByVal value As Decimal)
            _Ttl_KM_Plan = value
        End Set
    End Property

    Public Property Ttl_KM_Actual() As Decimal
        Get
            Ttl_KM_Actual = _Ttl_KM_Actual
        End Get
        Set(ByVal value As Decimal)
            _Ttl_KM_Actual = value
        End Set
    End Property

    Public Property Ttl_DiffKM() As Decimal
        Get
            Ttl_DiffKM = _Ttl_DiffKM
        End Get
        Set(ByVal value As Decimal)
            _Ttl_DiffKM = value
        End Set
    End Property

    Public Property Ttl_Fuel_LiterPlan() As Decimal
        Get
            Ttl_Fuel_LiterPlan = _Ttl_Fuel_LiterPlan
        End Get
        Set(ByVal value As Decimal)
            _Ttl_Fuel_LiterPlan = value
        End Set
    End Property

    Public Property Ttl_Fuel_LiterActual() As Decimal
        Get
            Ttl_Fuel_LiterActual = _Ttl_Fuel_LiterActual
        End Get
        Set(ByVal value As Decimal)
            _Ttl_Fuel_LiterActual = value
        End Set
    End Property

    Public Property Ttl_DiffFuelLiter() As Decimal
        Get
            Ttl_DiffFuelLiter = _Ttl_DiffFuelLiter
        End Get
        Set(ByVal value As Decimal)
            _Ttl_DiffFuelLiter = value
        End Set
    End Property

    Public Property Ttl_Fuel_PricePlan() As Decimal
        Get
            Ttl_Fuel_PricePlan = _Ttl_Fuel_PricePlan
        End Get
        Set(ByVal value As Decimal)
            _Ttl_Fuel_PricePlan = value
        End Set
    End Property

    Public Property Ttl_Fuel_PriceActual() As Decimal
        Get
            Ttl_Fuel_PriceActual = _Ttl_Fuel_PriceActual
        End Get
        Set(ByVal value As Decimal)
            _Ttl_Fuel_PriceActual = value
        End Set
    End Property

    Public Property Ttl_DiffFuelPrice() As Decimal
        Get
            Ttl_DiffFuelPrice = _Ttl_DiffFuelPrice
        End Get
        Set(ByVal value As Decimal)
            _Ttl_DiffFuelPrice = value
        End Set
    End Property

    Public Property Ttl_Price_TripPlan() As Decimal
        Get
            Ttl_Price_TripPlan = _Ttl_Price_TripPlan
        End Get
        Set(ByVal value As Decimal)
            _Ttl_Price_TripPlan = value
        End Set
    End Property

    Public Property Ttl_Price_TripActual() As Decimal
        Get
            Ttl_Price_TripActual = _Ttl_Price_TripActual
        End Get
        Set(ByVal value As Decimal)
            _Ttl_Price_TripActual = value
        End Set
    End Property

    Public Property Ttl_DiffPriceTrip() As Decimal
        Get
            Ttl_DiffPriceTrip = _Ttl_DiffPriceTrip
        End Get
        Set(ByVal value As Decimal)
            _Ttl_DiffPriceTrip = value
        End Set
    End Property

    Public Property Ttl_Price_TollPlan() As Decimal
        Get
            Ttl_Price_TollPlan = _Ttl_Price_TollPlan
        End Get
        Set(ByVal value As Decimal)
            _Ttl_Price_TollPlan = value
        End Set
    End Property

    Public Property Ttl_Price_TollActual() As Decimal
        Get
            Ttl_Price_TollActual = _Ttl_Price_TollActual
        End Get
        Set(ByVal value As Decimal)
            _Ttl_Price_TollActual = value
        End Set
    End Property

    Public Property Ttl_DiffPriceToll() As Decimal
        Get
            Ttl_DiffPriceToll = _Ttl_DiffPriceToll
        End Get
        Set(ByVal value As Decimal)
            _Ttl_DiffPriceToll = value
        End Set
    End Property

    Public Property Ttl_Price_FeePlan() As Decimal
        Get
            Ttl_Price_FeePlan = _Ttl_Price_FeePlan
        End Get
        Set(ByVal value As Decimal)
            _Ttl_Price_FeePlan = value
        End Set
    End Property

    Public Property Ttl_Price_FeeActual() As Decimal
        Get
            Ttl_Price_FeeActual = _Ttl_Price_FeeActual
        End Get
        Set(ByVal value As Decimal)
            _Ttl_Price_FeeActual = value
        End Set
    End Property

    Public Property Ttl_DiffPriceFee() As Decimal
        Get
            Ttl_DiffPriceFee = _Ttl_DiffPriceFee
        End Get
        Set(ByVal value As Decimal)
            _Ttl_DiffPriceFee = value
        End Set
    End Property

    Public Property Ttl_Price_CooliePlan() As Decimal
        Get
            Ttl_Price_CooliePlan = _Ttl_Price_CooliePlan
        End Get
        Set(ByVal value As Decimal)
            _Ttl_Price_CooliePlan = value
        End Set
    End Property

    Public Property Ttl_Price_CoolieActual() As Decimal
        Get
            Ttl_Price_CoolieActual = _Ttl_Price_CoolieActual
        End Get
        Set(ByVal value As Decimal)
            _Ttl_Price_CoolieActual = value
        End Set
    End Property

    Public Property Ttl_DiffPriceCoolie() As Decimal
        Get
            Ttl_DiffPriceCoolie = _Ttl_DiffPriceCoolie
        End Get
        Set(ByVal value As Decimal)
            _Ttl_DiffPriceCoolie = value
        End Set
    End Property

    Public Property Ttl_Price_PJRPlan() As Decimal
        Get
            Ttl_Price_PJRPlan = _Ttl_Price_PJRPlan
        End Get
        Set(ByVal value As Decimal)
            _Ttl_Price_PJRPlan = value
        End Set
    End Property

    Public Property Ttl_Price_PJRActual() As Decimal
        Get
            Ttl_Price_PJRActual = _Ttl_Price_PJRActual
        End Get
        Set(ByVal value As Decimal)
            _Ttl_Price_PJRActual = value
        End Set
    End Property

    Public Property Ttl_DiffPricePJR() As Decimal
        Get
            Ttl_DiffPricePJR = _Ttl_DiffPricePJR
        End Get
        Set(ByVal value As Decimal)
            _Ttl_DiffPricePJR = value
        End Set
    End Property

    Public Property Ttl_Price_TenurePlan() As Decimal
        Get
            Ttl_Price_TenurePlan = _Ttl_Price_TenurePlan
        End Get
        Set(ByVal value As Decimal)
            _Ttl_Price_TenurePlan = value
        End Set
    End Property

    Public Property Ttl_Price_TenureActual() As Decimal
        Get
            Ttl_Price_TenureActual = _Ttl_Price_TenureActual
        End Get
        Set(ByVal value As Decimal)
            _Ttl_Price_TenureActual = value
        End Set
    End Property

    Public Property Ttl_DiffPriceTenure() As Decimal
        Get
            Ttl_DiffPriceTenure = _Ttl_DiffPriceTenure
        End Get
        Set(ByVal value As Decimal)
            _Ttl_DiffPriceTenure = value
        End Set
    End Property

    Public Property Ttl_Price_WastePlan() As Decimal
        Get
            Ttl_Price_WastePlan = _Ttl_Price_WastePlan
        End Get
        Set(ByVal value As Decimal)
            _Ttl_Price_WastePlan = value
        End Set
    End Property

    Public Property Ttl_Price_WasteActual() As Decimal
        Get
            Ttl_Price_WasteActual = _Ttl_Price_WasteActual
        End Get
        Set(ByVal value As Decimal)
            _Ttl_Price_WasteActual = value
        End Set
    End Property

    Public Property Ttl_DiffPriceWaste() As Decimal
        Get
            Ttl_DiffPriceWaste = _Ttl_DiffPriceWaste
        End Get
        Set(ByVal value As Decimal)
            _Ttl_DiffPriceWaste = value
        End Set
    End Property

    Public Property Ttl_Price_AssistPlan() As Decimal
        Get
            Ttl_Price_AssistPlan = _Ttl_Price_AssistPlan
        End Get
        Set(ByVal value As Decimal)
            _Ttl_Price_AssistPlan = value
        End Set
    End Property

    Public Property Ttl_Price_AssistActual() As Decimal
        Get
            Ttl_Price_AssistActual = _Ttl_Price_AssistActual
        End Get
        Set(ByVal value As Decimal)
            _Ttl_Price_AssistActual = value
        End Set
    End Property

    Public Property Ttl_DiffPriceAssist() As Decimal
        Get
            Ttl_DiffPriceAssist = _Ttl_DiffPriceAssist
        End Get
        Set(ByVal value As Decimal)
            _Ttl_DiffPriceAssist = value
        End Set
    End Property

    Public Property Ttl_Total_PricePlan() As Decimal
        Get
            Ttl_Total_PricePlan = _Ttl_Total_PricePlan
        End Get
        Set(ByVal value As Decimal)
            _Ttl_Total_PricePlan = value
        End Set
    End Property

    Public Property Ttl_Total_PriceActual() As Decimal
        Get
            Ttl_Total_PriceActual = _Ttl_Total_PriceActual
        End Get
        Set(ByVal value As Decimal)
            _Ttl_Total_PriceActual = value
        End Set
    End Property

    Public Property Ttl_DiffPriceTotal() As Decimal
        Get
            Ttl_DiffPriceTotal = _Ttl_DiffPriceTotal
        End Get
        Set(ByVal value As Decimal)
            _Ttl_DiffPriceTotal = value
        End Set
    End Property

    Public Property Fk_TrDeliveryNoteHeader_DAct() As Int64
        Get
            Fk_TrDeliveryNoteHeader_DAct = _Fk_TrDeliveryNoteHeader_DAct
        End Get
        Set(ByVal value As Int64)
            _Fk_TrDeliveryNoteHeader_DAct = value
        End Set
    End Property

    Public Property DeliveryNoteCode_DAct() As String
        Get
            DeliveryNoteCode_DAct = _DeliveryNoteCode_DAct
        End Get
        Set(ByVal value As String)
            _DeliveryNoteCode_DAct = value
        End Set
    End Property

    Public Property TripNo_DAct() As Integer
        Get
            TripNo_DAct = _TripNo_DAct
        End Get
        Set(ByVal value As Integer)
            _TripNo_DAct = value
        End Set
    End Property

    Public Property Fk_MsDriver_DAct() As Int64
        Get
            Fk_MsDriver_DAct = _Fk_MsDriver_DAct
        End Get
        Set(ByVal value As Int64)
            _Fk_MsDriver_DAct = value
        End Set
    End Property

    Public Property DriverName_Dact() As String
        Get
            DriverName_Dact = _DriverName_Dact
        End Get
        Set(ByVal value As String)
            _DriverName_Dact = value
        End Set
    End Property

    Public Property Fk_MsVehicle_DAct() As Int64
        Get
            Fk_MsVehicle_DAct = _Fk_MsVehicle_DAct
        End Get
        Set(ByVal value As Int64)
            _Fk_MsVehicle_DAct = value
        End Set
    End Property

    Public Property VehicleCode_DAct() As String
        Get
            VehicleCode_DAct = _VehicleCode_DAct
        End Get
        Set(ByVal value As String)
            _VehicleCode_DAct = value
        End Set
    End Property

    Public Property DeliveryType_Actual() As String
        Get
            DeliveryType_Actual = _DeliveryType_Actual
        End Get
        Set(ByVal value As String)
            _DeliveryType_Actual = value
        End Set
    End Property

    Public Property CustomerFromName_DAct() As String
        Get
            CustomerFromName_DAct = _CustomerFromName_DAct
        End Get
        Set(ByVal value As String)
            _CustomerFromName_DAct = value
        End Set
    End Property

    Public Property CustomerToName_DAct() As String
        Get
            CustomerToName_DAct = _CustomerToName_DAct
        End Get
        Set(ByVal value As String)
            _CustomerToName_DAct = value
        End Set
    End Property

    Public Property Destination_DAct() As String
        Get
            Destination_DAct = _Destination_DAct
        End Get
        Set(ByVal value As String)
            _Destination_DAct = value
        End Set
    End Property

    Public Property StartDateTime_Actual() As DateTime
        Get
            StartDateTime_Actual = _StartDateTime_Actual
        End Get
        Set(ByVal value As DateTime)
            _StartDateTime_Actual = value
        End Set
    End Property

    Public Property FinishDateTime_Actual() As DateTime
        Get
            FinishDateTime_Actual = _FinishDateTime_Actual
        End Get
        Set(ByVal value As DateTime)
            _FinishDateTime_Actual = value
        End Set
    End Property

    'pop dn sales return start
    Public Property SearchTermPopDNSR() As String
        Get
            SearchTermPopDNSR = _SearchTermPopDNSR
        End Get
        Set(ByVal value As String)
            _SearchTermPopDNSR = value
        End Set
    End Property

    Public Property CurrentPagePopDNSR() As Integer
        Get
            CurrentPagePopDNSR = _CurrentPagePopDNSR
        End Get
        Set(ByVal value As Integer)
            _CurrentPagePopDNSR = value
        End Set
    End Property

    Public Property OrderTermPopDNSR() As String
        Get
            OrderTermPopDNSR = _OrderTermPopDNSR
        End Get
        Set(ByVal value As String)
            _OrderTermPopDNSR = value
        End Set
    End Property
    'pop dn sales return end

    'sales return start -------------------------------------------------------------
    'pop so by dn, sales return menu start
    Public Property SearchTermPopSODNSR() As String
        Get
            SearchTermPopSODNSR = _SearchTermPopSODNSR
        End Get
        Set(ByVal value As String)
            _SearchTermPopSODNSR = value
        End Set
    End Property

    Public Property CurrentPagePopSODNSR() As Integer
        Get
            CurrentPagePopSODNSR = _CurrentPagePopSODNSR
        End Get
        Set(ByVal value As Integer)
            _CurrentPagePopSODNSR = value
        End Set
    End Property

    Public Property OrderTermPopSODNSR() As String
        Get
            OrderTermPopSODNSR = _OrderTermPopSODNSR
        End Get
        Set(ByVal value As String)
            _OrderTermPopSODNSR = value
        End Set
    End Property

    Public Property Fk_TrDeliveryNoteHeaderSRD() As Int64
        Get
            Fk_TrDeliveryNoteHeaderSRD = _Fk_TrDeliveryNoteHeaderSRD
        End Get
        Set(ByVal value As Int64)
            _Fk_TrDeliveryNoteHeaderSRD = value
        End Set
    End Property
    Public Property Fk_TrDeliveryNoteDetailSRD() As Int64
        Get
            Fk_TrDeliveryNoteDetailSRD = _Fk_TrDeliveryNoteDetailSRD
        End Get
        Set(ByVal value As Int64)
            _Fk_TrDeliveryNoteDetailSRD = value
        End Set
    End Property

    Public Property DeliveryNoteCodeSRD() As String
        Get
            DeliveryNoteCodeSRD = _DeliveryNoteCodeSRD
        End Get
        Set(ByVal value As String)
            _DeliveryNoteCodeSRD = value
        End Set
    End Property
    Public Property Description_DNH_SRD() As String
        Get
            Description_DNH_SRD = _Description_DNH_SRD
        End Get
        Set(ByVal value As String)
            _Description_DNH_SRD = value
        End Set
    End Property
    Public Property Fk_TrSalesOrderHeaderSRD() As Int64
        Get
            Fk_TrSalesOrderHeaderSRD = _Fk_TrSalesOrderHeaderSRD
        End Get
        Set(ByVal value As Int64)
            _Fk_TrSalesOrderHeaderSRD = value
        End Set
    End Property
    Public Property SalesOrderCodeSRD() As String
        Get
            SalesOrderCodeSRD = _SalesOrderCodeSRD
        End Get
        Set(ByVal value As String)
            _SalesOrderCodeSRD = value
        End Set
    End Property
    Public Property Fk_TrSalesQuotationHeaderSRD() As Int64
        Get
            Fk_TrSalesQuotationHeaderSRD = _Fk_TrSalesQuotationHeaderSRD
        End Get
        Set(ByVal value As Int64)
            _Fk_TrSalesQuotationHeaderSRD = value
        End Set
    End Property
    Public Property SalesQuotationCodeSRD() As String
        Get
            SalesQuotationCodeSRD = _SalesQuotationCodeSRD
        End Get
        Set(ByVal value As String)
            _SalesQuotationCodeSRD = value
        End Set
    End Property
    Public Property Fk_MsItemSRD() As Int64
        Get
            Fk_MsItemSRD = _Fk_MsItemSRD
        End Get
        Set(ByVal value As Int64)
            _Fk_MsItemSRD = value
        End Set
    End Property
    Public Property ItemParentNameSRD() As String
        Get
            ItemParentNameSRD = _ItemParentNameSRD
        End Get
        Set(ByVal value As String)
            _ItemParentNameSRD = value
        End Set
    End Property
    Public Property PartNumberSRD() As String
        Get
            PartNumberSRD = _PartNumberSRD
        End Get
        Set(ByVal value As String)
            _PartNumberSRD = value
        End Set
    End Property
    Public Property ItemParentCodeSRD() As String
        Get
            ItemParentCodeSRD = _ItemParentCodeSRD
        End Get
        Set(ByVal value As String)
            _ItemParentCodeSRD = value
        End Set
    End Property
    Public Property QuantitySRD() As Integer
        Get
            QuantitySRD = _QuantitySRD
        End Get
        Set(ByVal value As Integer)
            _QuantitySRD = value
        End Set
    End Property
    Public Property SalesReturnCode() As String
        Get
            SalesReturnCode = _SalesReturnCode
        End Get
        Set(ByVal value As String)
            _SalesReturnCode = value
        End Set
    End Property
    Public Property SalesReturnDate() As DateTime
        Get
            SalesReturnDate = _SalesReturnDate
        End Get
        Set(ByVal value As DateTime)
            _SalesReturnDate = value
        End Set
    End Property
    Public Property ReturnCode() As String
        Get
            ReturnCode = _ReturnCode
        End Get
        Set(ByVal value As String)
            _ReturnCode = value
        End Set
    End Property
    Public Property Fk_CustomerSRH() As Int64
        Get
            Fk_CustomerSRH = _Fk_CustomerSRH
        End Get
        Set(ByVal value As Int64)
            _Fk_CustomerSRH = value
        End Set
    End Property
    Public Property DescriptionSRH() As String
        Get
            DescriptionSRH = _DescriptionSRH
        End Get
        Set(ByVal value As String)
            _DescriptionSRH = value
        End Set
    End Property
    Public Property Fk_CreatorUserSRH() As Int64
        Get
            Fk_CreatorUserSRH = _Fk_CreatorUserSRH
        End Get
        Set(ByVal value As Int64)
            _Fk_CreatorUserSRH = value
        End Set
    End Property
    Public Property CreatorDateSRH() As DateTime
        Get
            CreatorDateSRH = _CreatorDateSRH
        End Get
        Set(ByVal value As DateTime)
            _CreatorDateSRH = value
        End Set
    End Property
    Public Property Fk_EditorUserSRH() As Int64
        Get
            Fk_EditorUserSRH = _Fk_EditorUserSRH
        End Get
        Set(ByVal value As Int64)
            _Fk_EditorUserSRH = value
        End Set
    End Property
    Public Property LastEditorDateSRH() As DateTime
        Get
            LastEditorDateSRH = _LastEditorDateSRH
        End Get
        Set(ByVal value As DateTime)
            _LastEditorDateSRH = value
        End Set
    End Property
    Public Property CreatorPositionSRH() As Int64
        Get
            CreatorPositionSRH = _CreatorPositionSRH
        End Get
        Set(ByVal value As Int64)
            _CreatorPositionSRH = value
        End Set
    End Property
    Public Property EditorPositionSRH() As Int64
        Get
            EditorPositionSRH = _EditorPositionSRH
        End Get
        Set(ByVal value As Int64)
            _EditorPositionSRH = value
        End Set
    End Property
    Public Property Pk_TrSalesReturnHeader() As Int64
        Get
            Pk_TrSalesReturnHeader = _Pk_TrSalesReturnHeader
        End Get
        Set(ByVal value As Int64)
            _Pk_TrSalesReturnHeader = value
        End Set
    End Property
    Public Property dtDetailSalesReturn() As DataTable
        Get
            dtDetailSalesReturn = _dtDetailSalesReturn
        End Get
        Set(ByVal value As DataTable)
            _dtDetailSalesReturn = value
        End Set
    End Property

    Public Property SearchTerm_SR() As String
        Get
            SearchTerm_SR = _SearchTerm_SR
        End Get
        Set(ByVal value As String)
            _SearchTerm_SR = value
        End Set
    End Property

    Public Property CurrentPage_SR() As Int64
        Get
            CurrentPage_SR = _CurrentPage_SR
        End Get
        Set(ByVal value As Int64)
            _CurrentPage_SR = value
        End Set
    End Property
    Public Property OrderTerm_SR() As String
        Get
            OrderTerm_SR = _OrderTerm_SR
        End Get
        Set(ByVal value As String)
            _OrderTerm_SR = value
        End Set
    End Property

    Public Property search1SR() As String
        Get
            search1SR = _search1SR
        End Get
        Set(ByVal value As String)
            _search1SR = value
        End Set
    End Property

    Public Property search2SR() As String
        Get
            search2SR = _search2SR
        End Get
        Set(ByVal value As String)
            _search2SR = value
        End Set
    End Property

    Public Property search3SR() As String
        Get
            search3SR = _search3SR
        End Get
        Set(ByVal value As String)
            _search3SR = value
        End Set
    End Property

    Public Property search4SR() As String
        Get
            search4SR = _search4SR
        End Get
        Set(ByVal value As String)
            _search4SR = value
        End Set
    End Property

    Public Property ApprovalStatus_SalesReturn() As String
        Get
            ApprovalStatus_SalesReturn = _ApprovalStatus_SalesReturn
        End Get
        Set(ByVal value As String)
            _ApprovalStatus_SalesReturn = value
        End Set
    End Property
    Public Property ApprovalRemarks_SalesReturn() As String
        Get
            ApprovalRemarks_SalesReturn = _ApprovalRemarks_SalesReturn
        End Get
        Set(ByVal value As String)
            _ApprovalRemarks_SalesReturn = value
        End Set
    End Property

    Public Property EditorUserNameSRH() As String
        Get
            EditorUserNameSRH = _EditorUserNameSRH
        End Get
        Set(ByVal value As String)
            _EditorUserNameSRH = value
        End Set
    End Property

    Public Property CustNameSRH() As String
        Get
            CustNameSRH = _CustNameSRH
        End Get
        Set(ByVal value As String)
            _CustNameSRH = value
        End Set
    End Property

    Public Property CreatorUserNameSRH() As String
        Get
            CreatorUserNameSRH = _CreatorUserNameSRH
        End Get
        Set(ByVal value As String)
            _CreatorUserNameSRH = value
        End Set
    End Property

    Public Property PageSalesReturn() As String
        Get
            PageSalesReturn = _PageSalesReturn
        End Get
        Set(ByVal value As String)
            _PageSalesReturn = value
        End Set
    End Property

    Public Property TypeSalesReturn() As String
        Get
            TypeSalesReturn = _TypeSalesReturn
        End Get
        Set(ByVal value As String)
            _TypeSalesReturn = value
        End Set
    End Property

    Public Property Description_Audit_SRH() As String
        Get
            Description_Audit_SRH = _Description_Audit_SRH
        End Get
        Set(ByVal value As String)
            _Description_Audit_SRH = value
        End Set
    End Property
    'sales return end -------------------------------------------------------------
    'product return end -------------------------------------------------------------
    Public Property SearchTermPopProdR() As String
        Get
            SearchTermPopProdR = _SearchTermPopProdR
        End Get
        Set(ByVal value As String)
            _SearchTermPopProdR = value
        End Set
    End Property

    Public Property CurrentPagePopProdR() As Integer
        Get
            CurrentPagePopProdR = _CurrentPagePopProdR
        End Get
        Set(ByVal value As Integer)
            _CurrentPagePopProdR = value
        End Set
    End Property

    Public Property OrderTermPopProdR() As String
        Get
            OrderTermPopProdR = _OrderTermPopProdR
        End Get
        Set(ByVal value As String)
            _OrderTermPopProdR = value
        End Set
    End Property

    Public Property Fk_TrPurchaseOrderHeader() As Int64
        Get
            Fk_TrPurchaseOrderHeader = _Fk_TrPurchaseOrderHeader
        End Get
        Set(ByVal value As Int64)
            _Fk_TrPurchaseOrderHeader = value
        End Set
    End Property

    Public Property ProductReturnCode() As String
        Get
            ProductReturnCode = _ProductReturnCode
        End Get
        Set(ByVal value As String)
            _ProductReturnCode = value
        End Set
    End Property

    Public Property ProductReturnDate() As DateTime
        Get
            ProductReturnDate = _ProductReturnDate
        End Get
        Set(ByVal value As DateTime)
            _ProductReturnDate = value
        End Set
    End Property

    Public Property ReturnCodeProdR() As String
        Get
            ReturnCodeProdR = _ReturnCodeProdR
        End Get
        Set(ByVal value As String)
            _ReturnCodeProdR = value
        End Set
    End Property

    Public Property Fk_SupplierProdR() As Int64
        Get
            Fk_SupplierProdR = _Fk_SupplierProdR
        End Get
        Set(ByVal value As Int64)
            _Fk_SupplierProdR = value
        End Set
    End Property

    Public Property DescriptionProdRH() As String
        Get
            DescriptionProdRH = _DescriptionProdRH
        End Get
        Set(ByVal value As String)
            _DescriptionProdRH = value
        End Set
    End Property

    Public Property Fk_CreatorUserProdRH() As Int64
        Get
            Fk_CreatorUserProdRH = _Fk_CreatorUserProdRH
        End Get
        Set(ByVal value As Int64)
            _Fk_CreatorUserProdRH = value
        End Set
    End Property

    Public Property CreatorDateProdRH() As DateTime
        Get
            CreatorDateProdRH = _CreatorDateProdRH
        End Get
        Set(ByVal value As DateTime)
            _CreatorDateProdRH = value
        End Set
    End Property

    Public Property Fk_EditorUserProdRH() As Int64
        Get
            Fk_EditorUserProdRH = _Fk_EditorUserProdRH
        End Get
        Set(ByVal value As Int64)
            _Fk_EditorUserProdRH = value
        End Set
    End Property

    Public Property LastEditorDateProdRH() As DateTime
        Get
            LastEditorDateProdRH = _LastEditorDateProdRH
        End Get
        Set(ByVal value As DateTime)
            _LastEditorDateProdRH = value
        End Set
    End Property

    Public Property CreatorPositionProdRH() As Int64
        Get
            CreatorPositionProdRH = _CreatorPositionProdRH
        End Get
        Set(ByVal value As Int64)
            _CreatorPositionProdRH = value
        End Set
    End Property

    Public Property EditorPositionProdRH() As Int64
        Get
            EditorPositionProdRH = _EditorPositionProdRH
        End Get
        Set(ByVal value As Int64)
            _EditorPositionProdRH = value
        End Set
    End Property

    Public Property Pk_TrProductReturnHeader() As Int64
        Get
            Pk_TrProductReturnHeader = _Pk_TrProductReturnHeader
        End Get
        Set(ByVal value As Int64)
            _Pk_TrProductReturnHeader = value
        End Set
    End Property

    Public Property dtDetailProductReturn() As DataTable
        Get
            dtDetailProductReturn = _dtDetailProductReturn
        End Get
        Set(ByVal value As DataTable)
            _dtDetailProductReturn = value
        End Set
    End Property

    Public Property SearchTerm_ProdR() As String
        Get
            SearchTerm_ProdR = _SearchTerm_ProdR
        End Get
        Set(ByVal value As String)
            _SearchTerm_ProdR = value
        End Set
    End Property

    Public Property CurrentPage_ProdR() As Integer
        Get
            CurrentPage_ProdR = _CurrentPage_ProdR
        End Get
        Set(ByVal value As Integer)
            _CurrentPage_ProdR = value
        End Set
    End Property

    Public Property OrderTerm_ProdR() As String
        Get
            OrderTerm_ProdR = _OrderTerm_ProdR
        End Get
        Set(ByVal value As String)
            _OrderTerm_ProdR = value
        End Set
    End Property

    Public Property search1ProdR() As String
        Get
            search1ProdR = _search1ProdR
        End Get
        Set(ByVal value As String)
            _search1ProdR = value
        End Set
    End Property

    Public Property search2ProdR() As String
        Get
            search2ProdR = _search2ProdR
        End Get
        Set(ByVal value As String)
            _search2ProdR = value
        End Set
    End Property

    Public Property search3ProdR() As String
        Get
            search3ProdR = _search3ProdR
        End Get
        Set(ByVal value As String)
            _search3ProdR = value
        End Set
    End Property

    Public Property search4ProdR() As String
        Get
            search4ProdR = _search4ProdR
        End Get
        Set(ByVal value As String)
            _search4ProdR = value
        End Set
    End Property

    Public Property PageProductReturn() As String
        Get
            PageProductReturn = _PageProductReturn
        End Get
        Set(ByVal value As String)
            _PageProductReturn = value
        End Set
    End Property

    Public Property TypeProductReturn() As String
        Get
            TypeProductReturn = _TypeProductReturn
        End Get
        Set(ByVal value As String)
            _TypeProductReturn = value
        End Set
    End Property

    Public Property Description_Audit_ProdR() As String
        Get
            Description_Audit_ProdR = _Description_Audit_ProdR
        End Get
        Set(ByVal value As String)
            _Description_Audit_ProdR = value
        End Set
    End Property

    Public Property ApprovalStatus_ProdReturn() As String
        Get
            ApprovalStatus_ProdReturn = _ApprovalStatus_ProdReturn
        End Get
        Set(ByVal value As String)
            _ApprovalStatus_ProdReturn = value
        End Set
    End Property

    Public Property ApprovalRemarks_ProdReturn() As String
        Get
            ApprovalRemarks_ProdReturn = _ApprovalRemarks_ProdReturn
        End Get
        Set(ByVal value As String)
            _ApprovalRemarks_ProdReturn = value
        End Set
    End Property

    Public Property SupplierNameProdRH() As String
        Get
            SupplierNameProdRH = _SupplierNameProdRH
        End Get
        Set(ByVal value As String)
            _SupplierNameProdRH = value
        End Set
    End Property

    Public Property CreatorUserNameProdRH() As String
        Get
            CreatorUserNameProdRH = _CreatorUserNameProdRH
        End Get
        Set(ByVal value As String)
            _CreatorUserNameProdRH = value
        End Set
    End Property

    Public Property EditorUserNameProdRH() As String
        Get
            EditorUserNameProdRH = _EditorUserNameProdRH
        End Get
        Set(ByVal value As String)
            _EditorUserNameProdRH = value
        End Set
    End Property

    Public Property Fk_TrProductReturnHeader() As Int64
        Get
            Fk_TrProductReturnHeader = _Fk_TrProductReturnHeader
        End Get
        Set(ByVal value As Int64)
            _Fk_TrProductReturnHeader = value
        End Set
    End Property
    'product return end -------------------------------------------------------------
#End Region

#Region "retrieve"
    'Pop Select Item in Delivery Schedule Plan
    Public Function RetrieveItemBySalesOrderPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermItemBySalesOrder
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageItemBySalesOrder
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermItemBySalesOrder
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "RertriveItemBySalesOrder @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveItemBySalesOrderPop_Search(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermItemBySalesOrder
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageItemBySalesOrder
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermItemBySalesOrder
            SqlCmd.Parameters.Add("@SalesOrderCode", SqlDbType.VarChar, 50).Value = _Search1PopItemBySO
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "RertriveItemBySalesOrder_PopSearch @SearchTerm, @CurrentPage, @OrderTerm, @SalesOrderCode"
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

    'Pop destination DN
    Public Function RetrieveDestinationPop_Search(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermDestination
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageDestination
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermDestination
            SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 50).Value = _Search1PopDestination
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "RertrieveCustomerDelivery_ByFkCustomerSearch @SearchTerm, @CurrentPage, @OrderTerm, @Phone"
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

    Public Function RetrieveDestinationPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermDestination
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageDestination
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermDestination
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "RertrieveCustomerDelivery_ByFkCustomer @SearchTerm, @CurrentPage, @OrderTerm"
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

    'pop item DN
    Public Function RetrieveItemPopDN(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermItemPop
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageItemPop
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermItemPop
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "[RetrieveItem_ByFkSO] @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetreiveItem_PopItemDelivery(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPopDeliveryPlanSO
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePopDeliveryPlanSO
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPopDeliveryPlanSO
            SqlCmd.Parameters.Add("@DeliveryType", SqlDbType.VarChar, 100).Value = _DeliveryTypePlanPopItem
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "RetreiveItem_PopItemDeliveryPlan @SearchTerm, @CurrentPage, @OrderTerm, @DeliveryType"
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

    Public Function RetrieveWarehouse_DeliveryPlan(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPopDeliveryPlanWH
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePopDeliveryPlanWH
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPopDeliveryPlanWH
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "RetrieveWarehouseSales_DeliveryPlan @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveItemPopDNSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermItemPop
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageItemPop
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermItemPop
            SqlCmd.Parameters.Add("@ItemParentCode", SqlDbType.VarChar, 50).Value = _Search1PopItemDN
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "[RetrieveItem_ByFkSOSearch] @SearchTerm, @CurrentPage, @OrderTerm, @ItemParentCode"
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

    'pop delivery schedule plan
    Public Function RetrieveDeliverySchedulePlan(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermItemPop
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageItemPop
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermItemPop
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryNote_PopDeliveryPlan @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveDeliverySchedulePlanSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermItemPop
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageItemPop
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermItemPop
            SqlCmd.Parameters.Add("@DeliveryPlanCode", SqlDbType.VarChar, 50).Value = _Search1PopDelPlan
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "[RetrievePop_DeliverySchedulePlanSearch] @SearchTerm, @CurrentPage, @OrderTerm, @DeliveryPlanCode"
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

    'pop item and asset DN
    Public Function DeliveryNote_PopItemAndAsset(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermItemAssetPop
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageItemAssetPop
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermItemAssetPop
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryNote_PopItemAndAsset @SearchTerm, @CurrentPage, @OrderTerm"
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

    'pop delivery plan at delivery actual
    Public Function DeliveryActual_PopDeliveryPlan(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermDeliveryPlanPop
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageDeliveryPlanPop
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermDeliveryPlanPop
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryScheduleActual_PopDeliveryPlan @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function DeliveryActual_PopDeliveryPlanBySearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermDeliveryPlanPop
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageDeliveryPlanPop
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermDeliveryPlanPop
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryScheduleActual_PopDeliveryPlanBySearch @Code, @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function DeliveryNote_PopWarehouseStock(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPopWHStock
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageItemPopWHStock
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPopWHStock
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PopWarehouseStock_DeliveryNote @SearchTerm, @CurrentPage, @OrderTerm"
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



    'pop delivery note
    Public Function RetrieveDeliveryNotePop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPopDN
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePopDN
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPopDN
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryNotePop_All @SearchTerm, @CurrentPage, @OrderTerm"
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

    'show pop DN at delivery actual 
    Public Function DeliveryActual_ShowPopDN(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPopDN_DSA
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePopDN_DSA
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPopDN_DSA
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryActual_ShowPopDN @SearchTerm, @CurrentPage, @OrderTerm"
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

    'pop sales order by DN *sales return menu
    Public Function RetrieveSalesOrderByDN(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPopSODNSR
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePopSODNSR
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPopSODNSR
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesOrderSalesReturnPop_ByDN @SearchTerm, @CurrentPage, @OrderTerm"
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

    'pop delivery note sales return
    Public Function RetrieveDeliveryNotePopSalesReturn(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPopDNSR
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePopDNSR
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPopDNSR
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryNotePopSalesReturn_All @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrievePopAsset_DeliverySchedulePlan(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPopAssetPlan
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePopAssetPlan
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPopAssetPlan
            SqlCmd.Parameters.Add("@DeliveryType", SqlDbType.VarChar, 100).Value = _DeliveryTypePopAssetPlan

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "RetrievePopAsset_DeliverySchedulePlan @SearchTerm, @CurrentPage, @OrderTerm, @DeliveryType"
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

    Public Function RetrievePopWO_DeliverySchedulePlan(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPopWODplan
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePopWODplan
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPopWODplan
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "RetrievePopWO_DeliverySchedulePlan @SearchTerm, @CurrentPage, @OrderTerm"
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

    'pop purchase part product return
    Public Function RetrievePurchasePartPopProductReturn(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPopProdR
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePopProdR
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPopProdR
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchasePartPopProdReturn_All @SearchTerm, @CurrentPage, @OrderTerm"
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

    'retrieve sales order by DN
    Public Function RetrieveSalesOrder_ByDN(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk_TrDeliveryNoteHeader", SqlDbType.VarChar, 500).Value = _Pk_TrDeliveryNoteHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "RetrieveSalesOrder_ByDN @Pk_TrDeliveryNoteHeader"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_TrDeliveryNoteHeader")) Then _Pk_TrDeliveryNoteHeader_DSAD = SqlDr("Pk_TrDeliveryNoteHeader")
                If Not IsDBNull(SqlDr("DeliveryNoteCode")) Then _DeliveryNoteCode_DSAD = SqlDr("DeliveryNoteCode")
                If Not IsDBNull(SqlDr("TripNo_DN")) Then _TripNoPlan_DSAD = SqlDr("TripNo_DN")
                If Not IsDBNull(SqlDr("Fk_TrSalesOrderHeader")) Then _Fk_TrSalesOrderHeader_DSAD = SqlDr("Fk_TrSalesOrderHeader")
                If Not IsDBNull(SqlDr("SalesOrderCode")) Then _SalesOrderCode_DSAD = SqlDr("SalesOrderCode")
                If Not IsDBNull(SqlDr("DescriptionSO")) Then _Description_SO_DSAD = SqlDr("DescriptionSO")
                If Not IsDBNull(SqlDr("Fk_MsItem")) Then _Fk_MsItem_DSAD = SqlDr("Fk_MsItem")
                If Not IsDBNull(SqlDr("ItemParentName")) Then _ItemParentName_DSAD = SqlDr("ItemParentName")
                If Not IsDBNull(SqlDr("Exchange_Quantity")) Then _Quantity_Actual = SqlDr("Exchange_Quantity")
                If Not IsDBNull(SqlDr("Fk_CustomerFrom")) Then _Fk_CustomerFrom_DSAD = SqlDr("Fk_CustomerFrom")
                If Not IsDBNull(SqlDr("CustomerFromName")) Then _CustomerFromName_DSAD = SqlDr("CustomerFromName")
                If Not IsDBNull(SqlDr("Fk_CustomerTo")) Then _Fk_CustomerTo_DSAD = SqlDr("Fk_CustomerTo")
                If Not IsDBNull(SqlDr("CustomerToName")) Then _CustomerToName_DSAD = SqlDr("CustomerToName")
                If Not IsDBNull(SqlDr("Fk_Destination")) Then _Fk_Destination_DSAD = SqlDr("Fk_Destination")
                If Not IsDBNull(SqlDr("Destination")) Then _Destination_DSAD = SqlDr("Destination")
                If Not IsDBNull(SqlDr("Fk_Driver")) Then _Fk_DriverActual_DSAD = SqlDr("Fk_Driver")
                If Not IsDBNull(SqlDr("Driver")) Then _Driver_DSAD = SqlDr("Driver")
                If Not IsDBNull(SqlDr("Fk_MsVehicle")) Then _Fk_VehicleActual_DSAD = SqlDr("Fk_MsVehicle")
                If Not IsDBNull(SqlDr("VehicleCode")) Then _VehicleCode_DSAD = SqlDr("VehicleCode")
                If Not IsDBNull(SqlDr("Fk_TrDeliverySchedulePlanDetail")) Then _Fk_TrDeliverySchedulePlanDetail_DSAD = SqlDr("Fk_TrDeliverySchedulePlanDetail")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveTripPlan_ByPk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk_TrDeliveryPlanDetailTrip", SqlDbType.VarChar, 500).Value = _Fk_TrDeliveryPlanDetailTripDNH
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryNote_RetrieveSelectPopTripPlan @Pk_TrDeliveryPlanDetailTrip"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_TrDeliveryPlanDetailTrip")) Then _Fk_TrDeliveryPlanDetailTripDNH = SqlDr("Pk_TrDeliveryPlanDetailTrip")
                If Not IsDBNull(SqlDr("Fk_TrDeliveryPlanHeader")) Then _Fk_TrDeliveryPlanHeaderDNH = SqlDr("Fk_TrDeliveryPlanHeader")

                If Not IsDBNull(SqlDr("DeliveryPlanCode")) Then _DeliveryPlanCode_DNH = SqlDr("DeliveryPlanCode")
                If Not IsDBNull(SqlDr("TripNo_Plan")) Then _TripNo_DNH = SqlDr("TripNo_Plan")
                If Not IsDBNull(SqlDr("DeliveryType_Plan")) Then _DeliveryType_DNH = SqlDr("DeliveryType_Plan")
                If Not IsDBNull(SqlDr("Fk_MsBranch")) Then _Fk_MsBranchDNH = SqlDr("Fk_MsBranch")
                If Not IsDBNull(SqlDr("BranchCode")) Then _BranchCode_DNH = SqlDr("BranchCode")
                If Not IsDBNull(SqlDr("Fk_DriverPlan")) Then _Fk_DriverName_DNH = SqlDr("Fk_DriverPlan")
                If Not IsDBNull(SqlDr("DriverName")) Then _DriverName_DNH = SqlDr("DriverName")
                If Not IsDBNull(SqlDr("Fk_VehiclePlan")) Then _Fk_MsVehicle_DNH = SqlDr("Fk_VehiclePlan")
                If Not IsDBNull(SqlDr("VehicleCode")) Then _VehicleCode_DNH = SqlDr("VehicleCode")
                If Not IsDBNull(SqlDr("Fk_Customer")) Then _Fk_CustName_DNH = SqlDr("Fk_Customer")
                If Not IsDBNull(SqlDr("CustName")) Then _CustName_DNH = SqlDr("CustName")
                If Not IsDBNull(SqlDr("Fk_Destination")) Then _Fk_Destination_DNH = SqlDr("Fk_Destination")
                If Not IsDBNull(SqlDr("Destination")) Then _Destination_DNH = SqlDr("Destination")
                If Not IsDBNull(SqlDr("StartDateTime_Plan")) Then _DeliveryNoteDate_DNH = SqlDr("StartDateTime_Plan")

            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function DeliveryActual_RetrievePopDNByPk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk_TrDeliveryNoteHeader", SqlDbType.VarChar, 500).Value = _Fk_TrDeliveryNoteHeader_DAct
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryActual_RetrievePopDNByPk @Pk_TrDeliveryNoteHeader"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_TrDeliveryNoteHeader")) Then _Fk_TrDeliveryNoteHeader_DAct = SqlDr("Pk_TrDeliveryNoteHeader")
                If Not IsDBNull(SqlDr("DeliveryNoteCode")) Then _DeliveryNoteCode_DAct = SqlDr("DeliveryNoteCode")
                If Not IsDBNull(SqlDr("TripNo_DN")) Then _TripNo_DAct = SqlDr("TripNo_DN")
                If Not IsDBNull(SqlDr("Fk_MsDriver")) Then _Fk_MsDriver_DAct = SqlDr("Fk_MsDriver")
                If Not IsDBNull(SqlDr("DriverName")) Then _DriverName_Dact = SqlDr("DriverName")
                If Not IsDBNull(SqlDr("Fk_MsVehicle")) Then _Fk_MsVehicle_DAct = SqlDr("Fk_MsVehicle")
                If Not IsDBNull(SqlDr("VehicleCode")) Then _VehicleCode_DAct = SqlDr("VehicleCode")
                If Not IsDBNull(SqlDr("DeliveryType_Plan")) Then _DeliveryType_Actual = SqlDr("DeliveryType_Plan")
                If Not IsDBNull(SqlDr("CustNameTo")) Then _CustomerFromName_DAct = SqlDr("CustNameTo")
                If Not IsDBNull(SqlDr("CustNameFrom")) Then _CustomerToName_DAct = SqlDr("CustNameFrom")
                If Not IsDBNull(SqlDr("Destination")) Then _Destination_DAct = SqlDr("Destination")
                If Not IsDBNull(SqlDr("StartDateTime_Plan")) Then _StartDateTime_Actual = SqlDr("StartDateTime_Plan")
                If Not IsDBNull(SqlDr("FinishDateTime_Plan")) Then _FinishDateTime_Actual = SqlDr("FinishDateTime_Plan")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function DeliveryNote_RetrieveItemPlanByPk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk_TrDeliveryPlanDetailItem", SqlDbType.VarChar, 500).Value = _Fk_TrDeliveryPlanDetailItem_DND
            SqlCmd.Parameters.Add("@DeliveryType_Plan", SqlDbType.VarChar, 500).Value = _DeliveryType_DNH
            SqlCmd.Parameters.Add("@TripNo_Plan", SqlDbType.VarChar, 500).Value = _TripNoPlan_DNH
            SqlCmd.Parameters.Add("@Fk_TrDeliveryPlanHeader", SqlDbType.VarChar, 500).Value = _Fk_TrDeliveryPlanHeader_DNH

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryNote_RetrieveItemPlanByPk @Fk_TrDeliveryPlanDetailItem, @Fk_TrDeliveryPlanHeader, @TripNo_Plan, @DeliveryType_Plan"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_TrDeliveryPlanDetailItem")) Then _Fk_TrDeliveryPlanDetailItem_DND = SqlDr("Pk_TrDeliveryPlanDetailItem")
                If Not IsDBNull(SqlDr("TypesOfPurpose")) Then _TypesOfPurpose_DND = SqlDr("TypesOfPurpose")
                If Not IsDBNull(SqlDr("WarehouseName")) Then _WarehouseName_DND = SqlDr("WarehouseName")
                If Not IsDBNull(SqlDr("SalesOrderCode")) Then _SalesOrderCode_DND = SqlDr("SalesOrderCode")
                If Not IsDBNull(SqlDr("Code_WriteOff")) Then _Code_WriteOff_DND = SqlDr("Code_WriteOff")
                If Not IsDBNull(SqlDr("Code_AssetMutation")) Then _Code_AssetMutation_DND = SqlDr("Code_AssetMutation")
                If Not IsDBNull(SqlDr("DeliveryNoteCode")) Then _DeliveryNoteCode_DND = SqlDr("DeliveryNoteCode")
                If Not IsDBNull(SqlDr("SalesQuotationCode")) Then _SalesQuotationCode_DND = SqlDr("SalesQuotationCode")
                If Not IsDBNull(SqlDr("ItemParentName")) Then _ItemParentName_DND = SqlDr("ItemParentName")
                If Not IsDBNull(SqlDr("ItemParentCode")) Then _ItemParentCode_DND = SqlDr("ItemParentCode")
                If Not IsDBNull(SqlDr("AssetRegistrationName")) Then _AssetRegistrationName_DND = SqlDr("AssetRegistrationName")
                If Not IsDBNull(SqlDr("AssetRegistrationCode")) Then _AssetRegistrationCode_DND = SqlDr("AssetRegistrationCode")
                If Not IsDBNull(SqlDr("Quantity_Plan")) Then _Quantity_DND = SqlDr("Quantity_Plan")
                If Not IsDBNull(SqlDr("UoMName")) Then _UoMName_DND = SqlDr("UoMName")
                If Not IsDBNull(SqlDr("Description_SO")) Then _Description_SO_DND = SqlDr("Description_SO")
                If Not IsDBNull(SqlDr("DescriptionAssetSales")) Then _DescriptionWOSales_DND = SqlDr("DescriptionAssetSales")
                If Not IsDBNull(SqlDr("Fk_MsItem")) Then _Fk_MsItem_DND = SqlDr("Fk_MsItem")
                If Not IsDBNull(SqlDr("Fk_MsUoM")) Then _Fk_MsUoM_DND = SqlDr("Fk_MsUoM")


            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveItem_ByPkSODetail(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PK_TrSalesOrderDetail", SqlDbType.VarChar, 500).Value = _Fk_TrSalesOrderDetail_DPH
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "RetrieveItem_ByPkSODetail @PK_TrSalesOrderDetail"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("PK_TrSalesOrderDetail")) Then _Fk_TrSalesOrderDetail_DPH = SqlDr("PK_TrSalesOrderDetail")
                If Not IsDBNull(SqlDr("SalesQuotationCode")) Then _SalesQuotationCode_DPH = SqlDr("SalesQuotationCode")
                If Not IsDBNull(SqlDr("FK_MsItem")) Then _Fk_MsItem = SqlDr("FK_MsItem")
                If Not IsDBNull(SqlDr("ItemParentName")) Then _ItemParentName = SqlDr("ItemParentName")
                If Not IsDBNull(SqlDr("ItemParentCode")) Then _ItemParentCode = SqlDr("ItemParentCode")
                If Not IsDBNull(SqlDr("Quantity")) Then _Quantity_Plan = SqlDr("Quantity")
                If Not IsDBNull(SqlDr("UoMName")) Then _UoMName_Plan = SqlDr("UoMName")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function DeliveryPlan_RetrievePopItemByPkWH(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk_Warehouse", SqlDbType.VarChar, 500).Value = _Fk_WarehouseDPLAN
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryPlan_RetrievePopItemByPkWH @Pk_Warehouse"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("PK_TrSalesOrderDetail")) Then _Fk_TrSalesOrderDetail_DPH = SqlDr("PK_TrSalesOrderDetail")
                If Not IsDBNull(SqlDr("SalesQuotationCode")) Then _SalesQuotationCode_DPH = SqlDr("SalesQuotationCode")
                If Not IsDBNull(SqlDr("FK_MsItem")) Then _Fk_MsItem = SqlDr("FK_MsItem")
                If Not IsDBNull(SqlDr("ItemParentName")) Then _ItemParentName = SqlDr("ItemParentName")
                If Not IsDBNull(SqlDr("ItemParentCode")) Then _ItemParentCode = SqlDr("ItemParentCode")
                If Not IsDBNull(SqlDr("Quantity")) Then _Quantity_Plan = SqlDr("Quantity")
                If Not IsDBNull(SqlDr("pk_MsWarehouse")) Then _Fk_WarehouseDPLAN = SqlDr("pk_MsWarehouse")
                If Not IsDBNull(SqlDr("UoMName")) Then _UoMName_Plan = SqlDr("UoMName")

            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function


    Public Function RetrieveAssetMutation_DeliverySchedulePlan(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk_TrAssetMutation", SqlDbType.BigInt).Value = _Fk_TrAssetMutationDPlan
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "RetrieveAssetMutation_DeliverySchedulePlan @Fk_TrAssetMutation"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_TrAssetRegistration")) Then _Fk_TrAssetRegistrationDplan = SqlDr("Pk_TrAssetRegistration")
                If Not IsDBNull(SqlDr("Pk_TrAssetSalesDetail")) Then _Fk_TrAssetSalesDetailDplan = SqlDr("Pk_TrAssetSalesDetail")
                If Not IsDBNull(SqlDr("Pk_TrAssetMutation")) Then _Fk_TrAssetMutationDPlan = SqlDr("Pk_TrAssetMutation")
                If Not IsDBNull(SqlDr("Code_AssetMutation")) Then _Code_AssetMutationPlan = SqlDr("Code_AssetMutation")
                If Not IsDBNull(SqlDr("AssetRegistrationCode")) Then _AssetRegistrationCodeDPlan = SqlDr("AssetRegistrationCode")
                If Not IsDBNull(SqlDr("AssetRegistrationName")) Then _AssetRegistrationNameDPlan = SqlDr("AssetRegistrationName")

            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function DeliverySchedulePlan_RetrieveAssetSalesDetailByPkWO(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk_TrAssetWriteOff", SqlDbType.BigInt).Value = _Fk_TrAssetWriteOffDPlan
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliverySchedulePlan_RetrieveAssetSalesDetailByPkWO @Pk_TrAssetWriteOff"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_TrAssetRegistration")) Then _Fk_TrAssetRegistrationDplan = SqlDr("Pk_TrAssetRegistration")
                If Not IsDBNull(SqlDr("Pk_TrAssetSalesDetail")) Then _Fk_TrAssetSalesDetailDplan = SqlDr("Pk_TrAssetSalesDetail")
                If Not IsDBNull(SqlDr("AssetRegistrationCode")) Then _AssetRegistrationCodeDPlan = SqlDr("AssetRegistrationCode")
                If Not IsDBNull(SqlDr("AssetRegistrationName")) Then _AssetRegistrationNameDPlan = SqlDr("AssetRegistrationName")

            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrievePopDNSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@DeliveryPlanCode", SqlDbType.VarChar, 50).Value = _strSearch1PopDN
            SqlCmd.Parameters.Add("@DeliveryNoteCode", SqlDbType.VarChar, 50).Value = _strSearch2PopDN
            SqlCmd.Parameters.Add("@SalesOrderCode", SqlDbType.VarChar, 50).Value = _strSearch3PopDN
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPopDN
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePopDN
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPopDN
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "DeliveryNotePop_Search @DeliveryPlanCode,@DeliveryNoteCode,@SalesOrderCode, @SearchTerm, @CurrentPage, @OrderTerm"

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

    Public Function RetriaveAll_DeliverySchedulePlan(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm_DSPH
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage_DSPH
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm_DSPH
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliverySchedulePlan_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveDeliverySchedulePlanViewSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean

        Dim startDate As DateTime = CommonHelper.ConvertToDate("dd-MMM-yyyy", _strSearch1DPLAN)
        Dim endDate As DateTime = CommonHelper.ConvertToDate("dd-MMM-yyyy", _strSearch2DPLAN)

        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm_DSPH
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage_DSPH
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm_DSPH

            SqlCmd.Parameters.Add("@SartDate", SqlDbType.VarChar, 50).Value = CommonHelper.ConvertDateToString(startDate)
            SqlCmd.Parameters.Add("@EndDate", SqlDbType.VarChar, 50).Value = CommonHelper.ConvertDateToString(endDate)
            SqlCmd.Parameters.Add("@DeliveryPlanCode", SqlDbType.VarChar, 50).Value = _strSearch3DPLAN
            SqlCmd.Parameters.Add("@DeliveryType", SqlDbType.VarChar, 50).Value = _strSearch4DPLAN

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliverySchedulePlan_RetrieveBySearch @SearchTerm, @CurrentPage, @OrderTerm, @SartDate, @EndDate, @DeliveryPlanCode, @DeliveryType"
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

    Public Function RetriaveAll_DeliveryScheduleActualSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm_DSAH
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage_DSAH
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm_DSAH

            If (_strSearch1DSA <> "") Then
                SqlCmd.Parameters.Add("@SartDate", SqlDbType.VarChar, 50).Value = CommonHelper.ConvertDateToString(_strSearch1DSA)
            Else
                SqlCmd.Parameters.Add("@SartDate", SqlDbType.VarChar, 50).Value = ""
            End If

            If (_strSearch2DSA = "") Then
                SqlCmd.Parameters.Add("@EndDate", SqlDbType.VarChar, 50).Value = ""
            Else
                SqlCmd.Parameters.Add("@EndDate", SqlDbType.VarChar, 50).Value = CommonHelper.ConvertDateToString(_strSearch2DSA)
            End If

            SqlCmd.Parameters.Add("@DeliveryActualCode", SqlDbType.VarChar, 50).Value = _strSearch3DSA
            SqlCmd.Parameters.Add("@DeliveryType", SqlDbType.VarChar, 50).Value = _strSearch4DSA

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryScheduleActual_RetrieveSearch @SearchTerm, @CurrentPage, @OrderTerm, @SartDate, @EndDate, @DeliveryActualCode, @DeliveryType"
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

    Public Function RetriaveAll_DeliveryScheduleActual(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm_DSAH
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage_DSAH
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm_DSAH
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryScheduleActual_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveDeliverySchedulePlanHeader_ByPk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrDeliverySchedulePlanHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliverySchedulePlanHeader_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("DeliveryPlanCode")) Then _DeliveryPlanCode = SqlDr("DeliveryPlanCode")
                If Not IsDBNull(SqlDr("DeliveryPlanDate")) Then _DeliveryPlanDate = SqlDr("DeliveryPlanDate")
                If Not IsDBNull(SqlDr("Fk_MsBranch")) Then _Fk_MsBranchPlan = SqlDr("Fk_MsBranch")
                If Not IsDBNull(SqlDr("BranchName")) Then _BrancNameDPlan = SqlDr("BranchName")
                If Not IsDBNull(SqlDr("Fk_DriverPlan")) Then _Fk_DriverPlan = SqlDr("Fk_DriverPlan")
                If Not IsDBNull(SqlDr("EmployeeName")) Then _DriverNameDPlan = SqlDr("EmployeeName")
                If Not IsDBNull(SqlDr("Fk_VehiclePlan")) Then _Fk_VehiclePlan = SqlDr("Fk_VehiclePlan")
                If Not IsDBNull(SqlDr("VehicleCode")) Then _VehicleCodeDPlan = SqlDr("VehicleCode")
                If Not IsDBNull(SqlDr("Description")) Then _Description = SqlDr("Description")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveDeliverySchedulePlanDetail_ByPk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk_TrDeliverySchedulePlanDetail", SqlDbType.BigInt).Value = _Pk_TrDeliverySchedulePlanDetail
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliverySchedulePlanDetail_ByPk @Pk_TrDeliverySchedulePlanDetail"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Fk_Customer")) Then _Fk_CustomerTo = SqlDr("Fk_Customer")
                If Not IsDBNull(SqlDr("CustName")) Then _CustName_DNH = SqlDr("CustName")
                If Not IsDBNull(SqlDr("Fk_Destination")) Then _Fk_Destination_DNH = SqlDr("Fk_Destination")
                If Not IsDBNull(SqlDr("Destination")) Then _Destination_DNH = SqlDr("Destination")
                If Not IsDBNull(SqlDr("Fk_DriverPlan")) Then _Fk_DriverName_DNH = SqlDr("Fk_DriverPlan")
                If Not IsDBNull(SqlDr("CustName")) Then _CustName_DNH = SqlDr("CustName")
                If Not IsDBNull(SqlDr("Driver")) Then Driver_DNH = SqlDr("Driver")
                If Not IsDBNull(SqlDr("Fk_VehiclePlan")) Then _Fk_MsVehicle_DNH = SqlDr("Fk_VehiclePlan")
                If Not IsDBNull(SqlDr("VehicleCode")) Then _VehicleCode_DNH = SqlDr("VehicleCode")
                If Not IsDBNull(SqlDr("TripNo_Plan")) Then _TripNo_DNH = SqlDr("TripNo_Plan")
                If Not IsDBNull(SqlDr("Fk_TrSalesOrderHeader")) Then Fk_TrSalesOrderHeader_DND = SqlDr("Fk_TrSalesOrderHeader")
                If Not IsDBNull(SqlDr("SalesOrderCode")) Then SalesOrderCode_DND = SqlDr("SalesOrderCode")
                If Not IsDBNull(SqlDr("DescriptionSO")) Then Description_SO_DND = SqlDr("DescriptionSO")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveItem_ByPopItemDN(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk_TrSalesOrderDetail", SqlDbType.BigInt).Value = _Fk_TrSalesOrderDetail_DND
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "RetrieveItem_ByPopItemDN @Fk_TrSalesOrderDetail"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Fk_TrSalesOrderDetail")) Then _Fk_TrSalesOrderDetail_DND = SqlDr("Fk_TrSalesOrderDetail")
                If Not IsDBNull(SqlDr("Fk_MsItem")) Then _Fk_MsItem_DND = SqlDr("Fk_MsItem")
                If Not IsDBNull(SqlDr("ItemParentName")) Then _ItemParentName_DND = SqlDr("ItemParentName")
                If Not IsDBNull(SqlDr("SalesQuotationCode")) Then _SalesQuotationCodeDND = SqlDr("SalesQuotationCode")
                If Not IsDBNull(SqlDr("ItemParentCode")) Then _ItemParentCodeDND = SqlDr("ItemParentCode")
                If Not IsDBNull(SqlDr("PartNumber")) Then _PartNumberDND = SqlDr("PartNumber")
                If Not IsDBNull(SqlDr("QuantitySO")) Then _Exchange_Quantity = SqlDr("QuantitySO")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveSalesOrder_ByPk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Fk_TrSalesOrderHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "RetrieveSalesOderBy_Pk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("DescriptionSO")) Then _Description_SO = SqlDr("DescriptionSO")
                If Not IsDBNull(SqlDr("Fk_MsCustomer")) Then _Fk_CustomerTo = SqlDr("Fk_MsCustomer")
                If Not IsDBNull(SqlDr("CustName")) Then _CustomerToName = SqlDr("CustName")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    'retrieve so by Pk_DN, sales return
    Public Function RetrieveDNDetailSalesReturn_ByPk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk_TrDeliveryNoteDetail", SqlDbType.BigInt).Value = _Fk_TrDeliveryNoteDetailSRD
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesReturn_RetrieveDNDetailByPK @Pk_TrDeliveryNoteDetail"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Fk_TrDeliveryNoteHeader")) Then _Fk_TrDeliveryNoteHeaderSRD = SqlDr("Fk_TrDeliveryNoteHeader")
                If Not IsDBNull(SqlDr("Fk_TrDeliveryNoteDetail")) Then _Fk_TrDeliveryNoteDetailSRD = SqlDr("Fk_TrDeliveryNoteDetail")
                If Not IsDBNull(SqlDr("DeliveryNoteCode")) Then _DeliveryNoteCodeSRD = SqlDr("DeliveryNoteCode")
                If Not IsDBNull(SqlDr("Description_DNH_SRD")) Then _Description_DNH_SRD = SqlDr("Description_DNH_SRD")
                If Not IsDBNull(SqlDr("Fk_TrSalesOrderHeader")) Then _Fk_TrSalesOrderHeaderSRD = SqlDr("Fk_TrSalesOrderHeader")
                If Not IsDBNull(SqlDr("SalesOrderCode")) Then _SalesOrderCodeSRD = SqlDr("SalesOrderCode")
                If Not IsDBNull(SqlDr("Fk_TrSalesQuotationHeader")) Then _Fk_TrSalesQuotationHeaderSRD = SqlDr("Fk_TrSalesQuotationHeader")
                If Not IsDBNull(SqlDr("SalesQuotationCode")) Then _SalesQuotationCodeSRD = SqlDr("SalesQuotationCode")
                If Not IsDBNull(SqlDr("Fk_MsItem")) Then _Fk_MsItemSRD = SqlDr("Fk_MsItem")
                If Not IsDBNull(SqlDr("ItemParentName")) Then _ItemParentNameSRD = SqlDr("ItemParentName")
                If Not IsDBNull(SqlDr("ItemParentCode")) Then _ItemParentCodeSRD = SqlDr("ItemParentCode")
                If Not IsDBNull(SqlDr("PartNumber")) Then _PartNumberSRD = SqlDr("PartNumber")
                If Not IsDBNull(SqlDr("Quantity")) Then _QuantitySRD = SqlDr("Quantity")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveDeliverySchedulePlanDetail_ByPk(ByRef dsDataDSP As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk_TrDeliveryScheduleHeader", SqlDbType.BigInt).Value = _Pk_TrDeliverySchedulePlanHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliverySchedulePlanDetail_RetrieveByPk @Fk_TrDeliveryScheduleHeader"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsDataDSP)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveTripDeliveryPlan_ByFk(ByRef dsDataDSP As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk_TrDeliveryPlanHeader", SqlDbType.BigInt).Value = _Fk_TrDeliveryPlanHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliverySchedulePlan_RetrieveTripByPk @Fk_TrDeliveryPlanHeader"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsDataDSP)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveItemDeliveryPlan_ByFk(ByRef dsDataItemDSP As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk_TrDeliveryPlanHeader", SqlDbType.BigInt).Value = _Fk_TrDeliveryPlanHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliverySchedulePlan_RetrieveItemByFk @Fk_TrDeliveryPlanHeader"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsDataItemDSP)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveDNDetailForGridSalesReturn(ByRef detailColumns As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk_TrDeliveryNoteHeader", SqlDbType.BigInt).Value = _Fk_TrDeliveryNoteHeaderSRD
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesReturn_RetrieveDNDetailForGrid @Pk_TrDeliveryNoteHeader"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(detailColumns)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrievePODetailForGridProductReturn(ByRef GridView As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk_TrPurchaseOrderHeader", SqlDbType.BigInt).Value = _Fk_TrPurchaseOrderHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductReturn_RetrievePODetailForGrid @Fk_TrPurchaseOrderHeader"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(GridView)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveDeliveryScheduleActualHeader_ByPk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk_TrDeliveryScheduleActualHeader", SqlDbType.BigInt).Value = _Pk_TrDeliveryScheduleActualHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryScheduleActualHeader_RetrieveByPk @Pk_TrDeliveryScheduleActualHeader"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("DeliveryActualCode")) Then _DeliveryActualCode = SqlDr("DeliveryActualCode")
                If Not IsDBNull(SqlDr("Fk_TrDeliveryPlanHeader")) Then _Fk_TrDeliveryPlanHeader_DActH = SqlDr("Fk_TrDeliveryPlanHeader")
                If Not IsDBNull(SqlDr("DeliveryPlanCode")) Then _DeliveryPlanCode_DActH = SqlDr("DeliveryPlanCode")
                If Not IsDBNull(SqlDr("DeliveryActualDate")) Then _DeliveryActualDate = SqlDr("DeliveryActualDate")
                If Not IsDBNull(SqlDr("Description_DActH")) Then _Description_DActH = SqlDr("Description_DActH")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveTotalPriceActual_ByPk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk_TrDeliveryScheduleActualHeader", SqlDbType.BigInt).Value = _Pk_TrDeliveryScheduleActualHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryActualTotalPrice_RetriveByFk @Fk_TrDeliveryScheduleActualHeader"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Ttl_KM_Plan")) Then _Ttl_KM_Plan = SqlDr("Ttl_KM_Plan")
                If Not IsDBNull(SqlDr("Ttl_KM_Actual")) Then _Ttl_KM_Actual = SqlDr("Ttl_KM_Actual")
                If Not IsDBNull(SqlDr("Ttl_DiffKM")) Then _Ttl_DiffKM = SqlDr("Ttl_DiffKM")
                If Not IsDBNull(SqlDr("Ttl_Fuel_LiterPlan")) Then _Ttl_Fuel_LiterPlan = SqlDr("Ttl_Fuel_LiterPlan")
                If Not IsDBNull(SqlDr("Ttl_Fuel_LiterActual")) Then _Ttl_Fuel_LiterActual = SqlDr("Ttl_Fuel_LiterActual")
                If Not IsDBNull(SqlDr("Ttl_DiffFuelLiter")) Then _Ttl_DiffFuelLiter = SqlDr("Ttl_DiffFuelLiter")
                If Not IsDBNull(SqlDr("Ttl_Fuel_PricePlan")) Then _Ttl_Fuel_PricePlan = SqlDr("Ttl_Fuel_PricePlan")
                If Not IsDBNull(SqlDr("Ttl_Fuel_PriceActual")) Then _Ttl_Fuel_PriceActual = SqlDr("Ttl_Fuel_PriceActual")
                If Not IsDBNull(SqlDr("Ttl_DiffFuelPrice")) Then _Ttl_DiffFuelPrice = SqlDr("Ttl_DiffFuelPrice")
                If Not IsDBNull(SqlDr("Ttl_Price_TripPlan")) Then _Ttl_Price_TripPlan = SqlDr("Ttl_Price_TripPlan")
                If Not IsDBNull(SqlDr("Ttl_Price_TripActual")) Then _Ttl_Price_TripActual = SqlDr("Ttl_Price_TripActual")
                If Not IsDBNull(SqlDr("Ttl_DiffPriceTrip")) Then _Ttl_DiffPriceTrip = SqlDr("Ttl_DiffPriceTrip")
                If Not IsDBNull(SqlDr("Ttl_Price_TollPlan")) Then _Ttl_Price_TollPlan = SqlDr("Ttl_Price_TollPlan")
                If Not IsDBNull(SqlDr("Ttl_Price_TollActual")) Then _Ttl_Price_TollActual = SqlDr("Ttl_Price_TollActual")
                If Not IsDBNull(SqlDr("Ttl_DiffPriceToll")) Then _Ttl_DiffPriceToll = SqlDr("Ttl_DiffPriceToll")
                If Not IsDBNull(SqlDr("Ttl_Price_FeePlan")) Then _Ttl_Price_FeePlan = SqlDr("Ttl_Price_FeePlan")
                If Not IsDBNull(SqlDr("Ttl_Price_FeeActual")) Then _Ttl_Price_FeeActual = SqlDr("Ttl_Price_FeeActual")
                If Not IsDBNull(SqlDr("Ttl_DiffPriceFee")) Then _Ttl_DiffPriceFee = SqlDr("Ttl_DiffPriceFee")
                If Not IsDBNull(SqlDr("Ttl_Price_CooliePlan")) Then _Ttl_Price_CooliePlan = SqlDr("Ttl_Price_CooliePlan")
                If Not IsDBNull(SqlDr("Ttl_Price_CoolieActual")) Then _Ttl_Price_CoolieActual = SqlDr("Ttl_Price_CoolieActual")
                If Not IsDBNull(SqlDr("Ttl_DiffPriceCoolie")) Then _Ttl_DiffPriceCoolie = SqlDr("Ttl_DiffPriceCoolie")
                If Not IsDBNull(SqlDr("Ttl_Price_PJRPlan")) Then _Ttl_Price_PJRPlan = SqlDr("Ttl_Price_PJRPlan")
                If Not IsDBNull(SqlDr("Ttl_Price_PJRActual")) Then _Ttl_Price_PJRActual = SqlDr("Ttl_Price_PJRActual")
                If Not IsDBNull(SqlDr("Ttl_DiffPricePJR")) Then _Ttl_DiffPricePJR = SqlDr("Ttl_DiffPricePJR")
                If Not IsDBNull(SqlDr("Ttl_Price_TenurePlan")) Then _Ttl_Price_TenurePlan = SqlDr("Ttl_Price_TenurePlan")
                If Not IsDBNull(SqlDr("Ttl_Price_TenureActual")) Then _Ttl_Price_TenureActual = SqlDr("Ttl_Price_TenureActual")
                If Not IsDBNull(SqlDr("Ttl_DiffPriceTenure")) Then _Ttl_DiffPriceTenure = SqlDr("Ttl_DiffPriceTenure")
                If Not IsDBNull(SqlDr("Ttl_Price_WastePlan")) Then _Ttl_Price_WastePlan = SqlDr("Ttl_Price_WastePlan")
                If Not IsDBNull(SqlDr("Ttl_Price_WasteActual")) Then _Ttl_Price_WasteActual = SqlDr("Ttl_Price_WasteActual")
                If Not IsDBNull(SqlDr("Ttl_DiffPriceWaste")) Then _Ttl_DiffPriceWaste = SqlDr("Ttl_DiffPriceWaste")
                If Not IsDBNull(SqlDr("Ttl_Price_AssistPlan")) Then _Ttl_Price_AssistPlan = SqlDr("Ttl_Price_AssistPlan")
                If Not IsDBNull(SqlDr("Ttl_Price_AssistActual")) Then _Ttl_Price_AssistActual = SqlDr("Ttl_Price_AssistActual")
                If Not IsDBNull(SqlDr("Ttl_DiffPriceAssist")) Then _Ttl_DiffPriceAssist = SqlDr("Ttl_DiffPriceAssist")
                If Not IsDBNull(SqlDr("Ttl_Total_PricePlan")) Then _Ttl_Total_PricePlan = SqlDr("Ttl_Total_PricePlan")
                If Not IsDBNull(SqlDr("Ttl_Total_PriceActual")) Then _Ttl_Total_PriceActual = SqlDr("Ttl_Total_PriceActual")
                If Not IsDBNull(SqlDr("Ttl_DiffPriceTotal")) Then _Ttl_DiffPriceTotal = SqlDr("Ttl_DiffPriceTotal")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveDeliveryScheduleActualDetail_ByPk(ByRef getTrip As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk_TrDeliveryScheduleActualHeader", SqlDbType.BigInt).Value = _Pk_TrDeliveryScheduleActualHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryScheduleActualDetail_RetrieveByPk @Fk_TrDeliveryScheduleActualHeader"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(getTrip)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveDeliveryActualDetailTrip_ByPk(ByRef dsDataDSP As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk_TrDeliveryActualHeader", SqlDbType.BigInt).Value = _Pk_TrDeliveryScheduleActualHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryScheduleActual_RetrieveDetailTripByPk @Fk_TrDeliveryActualHeader"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsDataDSP)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveDeliveryActualDetailItem_ByPk(ByRef dsDataDSP As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk_TrDeliveryActualHeader", SqlDbType.BigInt).Value = _Pk_TrDeliveryScheduleActualHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryScheduleActual_RetrieveDetailItempByPk @Fk_TrDeliveryActualHeader"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsDataDSP)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveDriverXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermDriver
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageDriver
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermDriver
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Driver_RetrieveAllXLS  @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveDriver(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermDriver
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageDriver
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermDriver
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Driver_RetrieveAll  @SearchTerm, @CurrentPage, @OrderTerm"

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

    Public Function RetrieveDriverGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermDriver
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageDriver
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermDriver
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DriverPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveDriverGroupSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@DriverCode", SqlDbType.VarChar, 10).Value = _strSearch1Driver
            SqlCmd.Parameters.Add("@DriverName", SqlDbType.VarChar, 10).Value = _strSearch2Driver
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermDriver
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageDriver
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermDriver
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "DriverPopUpAll_RetrieveSearch @DriverCode, @DriverName,@SearchTerm, @CurrentPage, @OrderTerm"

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

    Public Function RetrieveDriverSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@DriverCode", SqlDbType.VarChar, 10).Value = _strSearch1Driver
            SqlCmd.Parameters.Add("@DriverName", SqlDbType.VarChar, 10).Value = _strSearch2Driver
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermDriver
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageDriver
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermDriver
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Driver_RetrieveBySearch @DriverCode, @DriverName,@SearchTerm, @CurrentPage, @OrderTerm"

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

    Public Function RetrieveDriverSearchXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@DriverCode", SqlDbType.VarChar, 10).Value = _strSearch1Driver
            SqlCmd.Parameters.Add("@DriverName", SqlDbType.VarChar, 10).Value = _strSearch2Driver
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermDriver
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageDriver
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermDriver
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Driver_RetrieveBySearchXLS @DriverCode, @DriverName,@SearchTerm, @CurrentPage, @OrderTerm"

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

    Public Function CheckDriver(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@DriverCode", SqlDbType.VarChar, 10).Value = _DriverCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Driver_Check @DriverCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_MsDriver")) Then _ResultDriver = SqlDr("Pk_MsDriver")
                _PkDriver = ("Pk_MsDriver")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveDriverbyPk(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.VarChar, 10).Value = _PkDriver
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Driver_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("DriverCode")) Then _DriverCode = dr("DriverCode")
                If Not IsDBNull(dr("Fk_MsEmployee")) Then _Fk_EmployeeDriver = dr("Fk_MsEmployee")
                If Not IsDBNull(dr("EmployeeName")) Then _EmployeeName = dr("EmployeeName")
                If Not IsDBNull(dr("Description")) Then _DescriptionDriver = dr("Description")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveDeliveryNote_All(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm_DN
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage_DN
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm_DN
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryNote_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveDeliveryNote_AllBySearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm_DN
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage_DN
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm_DN
            SqlCmd.Parameters.Add("@SartDate", SqlDbType.VarChar, 50).Value = CommonHelper.ConvertDateToString(_Search1DN)
            SqlCmd.Parameters.Add("@EndDate", SqlDbType.VarChar, 100).Value = CommonHelper.ConvertDateToString(_Search2DN)
            SqlCmd.Parameters.Add("@Fk_Customer", SqlDbType.BigInt).Value = _Search3DN
            SqlCmd.Parameters.Add("@Fk_Destination", SqlDbType.BigInt).Value = _Search4DN
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryNote_RetrieveBySearch @SearchTerm, @CurrentPage, @OrderTerm, @SartDate, @EndDate, @Fk_Customer, @Fk_Destination"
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

    Public Function RetrieveSalesReturn_All(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm_SR
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage_SR
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm_SR
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesReturn_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveSalesReturn_AllSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm_SR
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage_SR
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm_SR

            'CommonHelper.ConvertDateToString
            If (_search1SR <> "") Then
                SqlCmd.Parameters.Add("@SartDate", SqlDbType.VarChar, 50).Value = CommonHelper.ConvertDateToString(_search1SR)
            Else
                SqlCmd.Parameters.Add("@SartDate", SqlDbType.VarChar, 50).Value = ""
            End If

            If (_search2SR <> "") Then
                SqlCmd.Parameters.Add("@EndDate", SqlDbType.VarChar, 50).Value = CommonHelper.ConvertDateToString(_search2SR)
            Else
                SqlCmd.Parameters.Add("@EndDate", SqlDbType.VarChar, 50).Value = ""
            End If

            SqlCmd.Parameters.Add("@SalesReturnCode", SqlDbType.VarChar, 50).Value = _search3SR
            SqlCmd.Parameters.Add("@ReturnCode", SqlDbType.VarChar, 50).Value = _search4SR
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "[SalesReturn_RetrieveAllSearch] @SearchTerm, @CurrentPage, @OrderTerm, @SartDate, @EndDate, @SalesReturnCode, @ReturnCode"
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

    Public Function RetrieveProductReturn_AllSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm_ProdR
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage_ProdR
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm_ProdR
            SqlCmd.Parameters.Add("@SartDate", SqlDbType.VarChar, 50).Value = _search1ProdR
            SqlCmd.Parameters.Add("@EndDate", SqlDbType.VarChar, 50).Value = _search2ProdR
            SqlCmd.Parameters.Add("@ProductReturnCode", SqlDbType.VarChar, 50).Value = _search3ProdR
            SqlCmd.Parameters.Add("@ReturnCode", SqlDbType.VarChar, 50).Value = _search4ProdR
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductReturn_RetrieveAllSearch @SearchTerm, @CurrentPage, @OrderTerm, @SartDate, @EndDate, @ProductReturnCode, @ReturnCode"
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

    Public Function RetrieveProductReturn_All(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm_ProdR
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage_ProdR
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm_ProdR
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductReturn_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveDeliveryNote_ByPk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrDeliveryNoteHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryNote_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("Pk_TrDeliveryNoteHeader")) Then _Pk_TrDeliveryNoteHeader = SqlDr("Pk_TrDeliveryNoteHeader")
                If Not IsDBNull(SqlDr("DeliveryNoteCode")) Then _DeliveryNoteCode_DNH = SqlDr("DeliveryNoteCode")
                If Not IsDBNull(SqlDr("DeliveryNoteDate")) Then _DeliveryNoteDate_DNH = SqlDr("DeliveryNoteDate")
                If Not IsDBNull(SqlDr("DeliveryType_Plan")) Then _DeliveryType_DNH = SqlDr("DeliveryType_Plan")
                If Not IsDBNull(SqlDr("Fk_TrDeliveryPlanDetailTrip")) Then _Fk_TrDeliveryPlanDetailTrip_DNH = SqlDr("Fk_TrDeliveryPlanDetailTrip")
                If Not IsDBNull(SqlDr("DeliveryPlanCode")) Then _DeliveryPlanCode_DNH = SqlDr("DeliveryPlanCode")
                If Not IsDBNull(SqlDr("TripNo_DN")) Then _TripNo_DNH = SqlDr("TripNo_DN")
                If Not IsDBNull(SqlDr("TripNo_Plan")) Then _TripNoPlan_DNH = SqlDr("TripNo_Plan")
                If Not IsDBNull(SqlDr("CustName")) Then _CustName_DNH = SqlDr("CustName")
                If Not IsDBNull(SqlDr("Fk_Destination")) Then _Fk_Destination_DNH = SqlDr("Fk_Destination")
                If Not IsDBNull(SqlDr("Destination")) Then _Destination_DNH = SqlDr("Destination")
                If Not IsDBNull(SqlDr("Fk_MsDriver")) Then _Fk_MsDriver_DNH = SqlDr("Fk_MsDriver")
                If Not IsDBNull(SqlDr("EmployeeName")) Then _DriverName_DNH = SqlDr("EmployeeName")
                If Not IsDBNull(SqlDr("EditorPosition")) Then _EditorPosition_DNH = SqlDr("EditorPosition")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDate_DNH = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("CustName")) Then _CustName_DNH = SqlDr("CustName")
                If Not IsDBNull(SqlDr("Fk_MsVehicle")) Then _Fk_MsVehicle_DNH = SqlDr("Fk_MsVehicle")
                If Not IsDBNull(SqlDr("VehicleCode")) Then _VehicleCode_DNH = SqlDr("VehicleCode")
                If Not IsDBNull(SqlDr("Description")) Then _Description_DNH = SqlDr("Description")
                If Not IsDBNull(SqlDr("CreatorUser")) Then _CreatorUser_DNH = SqlDr("CreatorUser")
                If Not IsDBNull(SqlDr("EditorUser")) Then _EditorUser_DNH = SqlDr("EditorUser")
                If Not IsDBNull(SqlDr("ApprovalStatus_DN")) Then _ApprovalStatus_DNH = SqlDr("ApprovalStatus_DN")
                If Not IsDBNull(SqlDr("ApprovalRemarks_DN")) Then _ApprovalRemarks_DNH = SqlDr("ApprovalRemarks_DN")
                If Not IsDBNull(SqlDr("Fk_TrDeliveryPlanHeader")) Then _Fk_TrDeliveryPlanHeader = SqlDr("Fk_TrDeliveryPlanHeader")
            End While

            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveSalesReturnHeader_ByPk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk_TrSalesReturnHeader", SqlDbType.BigInt).Value = _Pk_TrSalesReturnHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesReturnHeader_RetrieveByPk @Pk_TrSalesReturnHeader"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_TrSalesReturnHeader")) Then _Pk_TrSalesReturnHeader = SqlDr("Pk_TrSalesReturnHeader")
                If Not IsDBNull(SqlDr("SalesReturnCode")) Then _SalesReturnCode = SqlDr("SalesReturnCode")
                If Not IsDBNull(SqlDr("SalesReturnDate")) Then _SalesReturnDate = SqlDr("SalesReturnDate")
                If Not IsDBNull(SqlDr("ReturnCode")) Then _ReturnCode = SqlDr("ReturnCode")
                If Not IsDBNull(SqlDr("Fk_Customer")) Then _Fk_CustomerSRH = SqlDr("Fk_Customer")
                If Not IsDBNull(SqlDr("Description")) Then DescriptionSRH = SqlDr("Description")
                If Not IsDBNull(SqlDr("Fk_CreatorUser")) Then _Fk_CreatorUserSRH = SqlDr("Fk_CreatorUser")
                If Not IsDBNull(SqlDr("CreatorDate")) Then _CreatorDateSRH = SqlDr("CreatorDate")
                If Not IsDBNull(SqlDr("Fk_EditorUser")) Then _Fk_EditorUserSRH = SqlDr("Fk_EditorUser")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDateSRH = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("CreatorPosition")) Then _CreatorPositionSRH = SqlDr("CreatorPosition")
                If Not IsDBNull(SqlDr("EditorPosition")) Then _EditorPositionSRH = SqlDr("EditorPosition")
                If Not IsDBNull(SqlDr("ApprovalStatus_SalesReturn")) Then _ApprovalStatus_SalesReturn = SqlDr("ApprovalStatus_SalesReturn")
                If Not IsDBNull(SqlDr("ApprovalRemarks_SalesReturn")) Then _ApprovalRemarks_SalesReturn = SqlDr("ApprovalRemarks_SalesReturn")
                If Not IsDBNull(SqlDr("CustName")) Then _CustNameSRH = SqlDr("CustName")
                If Not IsDBNull(SqlDr("CreatorUserName")) Then _CreatorUserNameSRH = SqlDr("CreatorUserName")
                If Not IsDBNull(SqlDr("EditorUserName")) Then _EditorUserNameSRH = SqlDr("EditorUserName")
            End While

            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveProductReturnHeader_ByPk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk_TrProductReturnHeader", SqlDbType.BigInt).Value = _Pk_TrProductReturnHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductReturnHeader_RetrieveByPk @Pk_TrProductReturnHeader"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_TrProductReturnHeader")) Then _Pk_TrProductReturnHeader = SqlDr("Pk_TrProductReturnHeader")
                If Not IsDBNull(SqlDr("ProductReturnCode")) Then _ProductReturnCode = SqlDr("ProductReturnCode")
                If Not IsDBNull(SqlDr("ProductReturnDate")) Then _ProductReturnDate = SqlDr("ProductReturnDate")
                If Not IsDBNull(SqlDr("ReturnCode")) Then _ReturnCodeProdR = SqlDr("ReturnCode")
                If Not IsDBNull(SqlDr("Fk_Supplier")) Then _Fk_SupplierProdR = SqlDr("Fk_Supplier")
                If Not IsDBNull(SqlDr("Description")) Then _DescriptionProdRH = SqlDr("Description")
                If Not IsDBNull(SqlDr("Fk_CreatorUser")) Then _Fk_CreatorUserProdRH = SqlDr("Fk_CreatorUser")
                If Not IsDBNull(SqlDr("CreatorDate")) Then _CreatorDateProdRH = SqlDr("CreatorDate")
                If Not IsDBNull(SqlDr("EditorUser")) Then _Fk_EditorUserProdRH = SqlDr("EditorUser")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDateProdRH = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("CreatorPosition")) Then _CreatorPositionProdRH = SqlDr("CreatorPosition")
                If Not IsDBNull(SqlDr("EditorPosition")) Then _EditorPositionProdRH = SqlDr("EditorPosition")
                If Not IsDBNull(SqlDr("ApprovalStatus_ProdReturn")) Then _ApprovalStatus_ProdReturn = SqlDr("ApprovalStatus_ProdReturn")
                If Not IsDBNull(SqlDr("ApprovalRemarks_ProdReturn")) Then _ApprovalRemarks_ProdReturn = SqlDr("ApprovalRemarks_ProdReturn")
                If Not IsDBNull(SqlDr("SupplierName")) Then _SupplierNameProdRH = SqlDr("SupplierName")
                If Not IsDBNull(SqlDr("CreatorUserName")) Then _CreatorUserNameProdRH = SqlDr("CreatorUserName")
                If Not IsDBNull(SqlDr("EditorUserName")) Then _EditorUserNameProdRH = SqlDr("EditorUserName")
            End While

            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Function RetrieveSalesReturnDetail_ByPk(ByRef dtDetailSalesReturn As DataTable, ByRef strErrorMessage As String)
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk_TrSalesReturnHeader", SqlDbType.BigInt).Value = _Pk_TrSalesReturnHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesReturnDetail_RetrieveByFk @Fk_TrSalesReturnHeader"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dtDetailSalesReturn)

            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function

    Function RetrieveProductReturnDetail_ByPk(ByRef dtDetailSalesReturn As DataTable, ByRef strErrorMessage As String)
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk_TrProductReturnHeader", SqlDbType.BigInt).Value = Pk_TrProductReturnHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductReturnDetail_RetrieveByFk @Fk_TrProductReturnHeader"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dtDetailSalesReturn)

            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function

    Function DeliveryNoteDetail(ByRef dtDetailDN As DataTable, ByRef strErrorMessage As String)
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk_TrDeliveryNoteHeader", SqlDbType.BigInt).Value = _Pk_TrDeliveryNoteHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryNoteDetail_Retrive @Fk_TrDeliveryNoteHeader"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dtDetailDN)

            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function

    Function RetrieveDeliveryNoteDetail_DeliveryActual(ByRef listItem As DataSet, ByRef strErrorMessage As String)
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk_TrDeliveryNoteHeader", SqlDbType.BigInt).Value = _Pk_TrDeliveryNoteHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryNoteDetail_Retrive @Fk_TrDeliveryNoteHeader"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(listItem)

            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function

#End Region
#Region "audit trial"
    Public Function CreateAccessTrailDriver(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByDriver
            SqlCmd.Parameters.Add("@PICDate ", SqlDbType.DateTime).Value = _PICDateDriver
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageDriver
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionDriver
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

    Public Function CreateActionTrailDriver(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageDriver
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeDriver
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByDriver
            SqlCmd.Parameters.Add("@PICDate ", SqlDbType.DateTime).Value = _PICDateDriver
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionDriver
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

    Public Function CreateActionTrailDeliverySchedulePlan(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageDeliverySchedulePlan
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeDeliverySchedulePlan
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _Fk_CreatorUserDSPH
            SqlCmd.Parameters.Add("@PICDate ", SqlDbType.DateTime).Value = _CreatorDateDSPH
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

    Public Function CreateActionTrailDeliveryScheduleActual(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageDeliveryScheduleActual
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeDeliveryScheduleActual
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _Fk_CreatorUser_DSAH
            SqlCmd.Parameters.Add("@PICDate ", SqlDbType.DateTime).Value = _CreatorDate_DSAH
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description_Audit_DSAH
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

    Public Function CreateAccessTrailDeliverySchedulePlan(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _Fk_CreatorUserDSPH
            SqlCmd.Parameters.Add("@PICDate ", SqlDbType.DateTime).Value = _CreatorDateDSPH
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageDeliverySchedulePlan
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeDeliverySchedulePlan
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

    Public Function CreateAccessTrailDeliveryScheduleActual(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _Fk_CreatorUser_DSAH
            SqlCmd.Parameters.Add("@PICDate ", SqlDbType.DateTime).Value = _CreatorDate_DSAH
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageDeliveryScheduleActual
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeDeliveryScheduleActual
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description_Audit_DSAH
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

    Public Function CreateAccessTrailSalesReturn(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _Fk_CreatorUserSRH
            SqlCmd.Parameters.Add("@PICDate ", SqlDbType.DateTime).Value = _CreatorDateSRH
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageSalesReturn
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeSalesReturn
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description_Audit_SRH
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

    Public Function CreateAccessTrailProductReturn(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _Fk_CreatorUserProdRH
            SqlCmd.Parameters.Add("@PICDate ", SqlDbType.DateTime).Value = _CreatorDateProdRH
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageProductReturn
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeProductReturn
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description_Audit_ProdR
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

    Public Function CreateActionTrailProductReturn(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _Fk_CreatorUserProdRH
            SqlCmd.Parameters.Add("@PICDate ", SqlDbType.DateTime).Value = _CreatorDateProdRH
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageProductReturn
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeProductReturn
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description_Audit_ProdR
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailTransaction_Insert @Page,@Type,@PIC,@PICDate, @Description"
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

    Public Function CreateActionTrailSalesReturn(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _Fk_CreatorUserSRH
            SqlCmd.Parameters.Add("@PICDate ", SqlDbType.DateTime).Value = _CreatorDateSRH
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageSalesReturn
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeSalesReturn
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description_Audit_SRH
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailTransaction_Insert @Page,@Type,@PIC,@PICDate, @Description"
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

    Public Function CreateAccessTrailDeliveryNote(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _Fk_CreatorUser_DNH
            SqlCmd.Parameters.Add("@PICDate ", SqlDbType.DateTime).Value = _CreatorDate_DNH
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageDeliveryNote
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeDeliveryDeliveryNote
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionAuditDN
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

    Public Function CreateActionTrailDeliveryNote(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _Fk_CreatorUser_DNH
            SqlCmd.Parameters.Add("@PICDate ", SqlDbType.DateTime).Value = _CreatorDate_DNH
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageDeliveryNote
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeDeliveryDeliveryNote
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionAuditDN
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailTransaction_Insert @Page,@Type,@PIC,@PICDate, @Description"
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
    Public Function CreateDriver(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@DriverCode", SqlDbType.VarChar, 20).Value = _DriverCode
            SqlCmd.Parameters.Add("@Employee", SqlDbType.BigInt).Value = _Fk_EmployeeDriver
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _DescriptionDriver
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByDriver
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Driver_Insert @DriverCode,@Employee,@Description,@PIC"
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

    Public Function CreateDeliverySchedulePlan(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@DeliveryPlanCode", SqlDbType.VarChar, 50).Value = _DeliveryPlanCode
            SqlCmd.Parameters.Add("@DeliveryPlanDate", SqlDbType.DateTime).Value = _DeliveryPlanDate
            SqlCmd.Parameters.Add("@Fk_MsBranch", SqlDbType.BigInt).Value = _Fk_MsBranchPlan
            SqlCmd.Parameters.Add("@Fk_DriverPlan", SqlDbType.BigInt).Value = _Fk_DriverPlan
            SqlCmd.Parameters.Add("@Fk_VehiclePlan", SqlDbType.BigInt).Value = _Fk_VehiclePlan
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _Description
            SqlCmd.Parameters.Add("@Fk_CreatorUser", SqlDbType.BigInt).Value = _Fk_CreatorUserDSPH
            SqlCmd.Parameters.Add("@CreatorDate", SqlDbType.DateTime).Value = _CreatorDateDSPH
            SqlCmd.Parameters.Add("@Fk_EditorUser", SqlDbType.BigInt).Value = _Fk_EditorUserDSPH
            SqlCmd.Parameters.Add("@LastEditorDate", SqlDbType.DateTime).Value = _LastEditorDateDSPH
            SqlCmd.Parameters.Add("@CreatorPosition", SqlDbType.BigInt).Value = _CreatorPositionDSPH
            SqlCmd.Parameters.Add("@EditorPosition", SqlDbType.BigInt).Value = _EditorPositionDSPH


            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliverySchedulePlanHeader_Insert 
                                @DeliveryPlanCode,
                                @DeliveryPlanDate,
                                @Fk_MsBranch,
                                @Fk_DriverPlan,
                                @Fk_VehiclePlan,
                                @Description,
                                @Fk_CreatorUser,
                                @CreatorDate,
                                @Fk_EditorUser,
                                @LastEditorDate,
                                @CreatorPosition,
                                @EditorPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_TrDeliverySchedulePlanHeader = Convert.ToInt64(SqlDr("Result"))
            End While
            SqlDr.Close()

            For i As Integer = 0 To _DtDetailTripDeliveryPlan.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@Fk_TrDeliveryPlanHeader", SqlDbType.BigInt).Value = CLng(_Pk_TrDeliverySchedulePlanHeader)
                SqlCmd.Parameters.Add("@TripNo_Plan", SqlDbType.BigInt).Value = CLng(_DtDetailTripDeliveryPlan.Rows(i).Item("TripNo_Plan"))
                SqlCmd.Parameters.Add("@DeliveryType_Plan", SqlDbType.VarChar, 100).Value = _DtDetailTripDeliveryPlan.Rows(i).Item("DeliveryType_Plan").ToString
                SqlCmd.Parameters.Add("@Fk_CustomerTo", SqlDbType.BigInt).Value = CLng(_DtDetailTripDeliveryPlan.Rows(i).Item("Fk_CustomerTo"))
                SqlCmd.Parameters.Add("@Fk_Destination", SqlDbType.BigInt).Value = CLng(_DtDetailTripDeliveryPlan.Rows(i).Item("Fk_Destination"))
                SqlCmd.Parameters.Add("@Fk_CustomerFrom", SqlDbType.BigInt).Value = CLng(_DtDetailTripDeliveryPlan.Rows(i).Item("Fk_CustomerFrom"))
                SqlCmd.Parameters.Add("@StartDateTime_Plan", SqlDbType.DateTime).Value = CDate(_DtDetailTripDeliveryPlan.Rows(i).Item("StartDateTime_Plan"))
                SqlCmd.Parameters.Add("@FinishDateTime_Plan", SqlDbType.DateTime).Value = CDate(_DtDetailTripDeliveryPlan.Rows(i).Item("FinishDateTime_Plan"))
                SqlCmd.Parameters.Add("@KM_Plan", SqlDbType.Decimal).Value = CDec(_DtDetailTripDeliveryPlan.Rows(i).Item("KM_Plan"))
                SqlCmd.Parameters.Add("@Fuel_LiterPlan", SqlDbType.Decimal).Value = CDec(_DtDetailTripDeliveryPlan.Rows(i).Item("Fuel_LiterPlan"))
                SqlCmd.Parameters.Add("@Fuel_PricePlan", SqlDbType.Decimal).Value = CDec(_DtDetailTripDeliveryPlan.Rows(i).Item("Fuel_PricePlan"))
                SqlCmd.Parameters.Add("@Price_TripPlan", SqlDbType.Decimal).Value = CDec(_DtDetailTripDeliveryPlan.Rows(i).Item("Price_TripPlan"))
                SqlCmd.Parameters.Add("@Price_TollPlan", SqlDbType.Decimal).Value = CDec(_DtDetailTripDeliveryPlan.Rows(i).Item("Price_TollPlan"))
                SqlCmd.Parameters.Add("@Price_FeePlan", SqlDbType.Decimal).Value = CDec(_DtDetailTripDeliveryPlan.Rows(i).Item("Price_FeePlan"))
                SqlCmd.Parameters.Add("@Price_CooliePlan", SqlDbType.Decimal).Value = CDec(_DtDetailTripDeliveryPlan.Rows(i).Item("Price_CooliePlan"))
                SqlCmd.Parameters.Add("@Price_PJRPlan", SqlDbType.Decimal).Value = CDec(_DtDetailTripDeliveryPlan.Rows(i).Item("Price_PJRPlan"))
                SqlCmd.Parameters.Add("@Price_TenurePlan", SqlDbType.Decimal).Value = CDec(_DtDetailTripDeliveryPlan.Rows(i).Item("Price_TenurePlan"))
                SqlCmd.Parameters.Add("@Price_WastePlan", SqlDbType.Decimal).Value = CDec(_DtDetailTripDeliveryPlan.Rows(i).Item("Price_WastePlan"))
                SqlCmd.Parameters.Add("@Price_AssistPlan", SqlDbType.Decimal).Value = CDec(_DtDetailTripDeliveryPlan.Rows(i).Item("Price_AssistPlan"))
                SqlCmd.Parameters.Add("@Total_PricePlan", SqlDbType.Decimal).Value = CDec(_DtDetailTripDeliveryPlan.Rows(i).Item("Total_PricePlan"))
                SqlCmd.Parameters.Add("@Decription_DetailTrip", SqlDbType.VarChar, 255).Value = _DtDetailTripDeliveryPlan.Rows(i).Item("Decription_DetailTrip").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "DeliverySchedulePlanDetailTrip_Insert 
                                        @Fk_TrDeliveryPlanHeader,
		                                @TripNo_Plan,
		                                @DeliveryType_Plan,
		                                @Fk_CustomerTo,
		                                @Fk_Destination,
		                                @Fk_CustomerFrom,
		                                @StartDateTime_Plan,
		                                @FinishDateTime_Plan,
		                                @KM_Plan,
		                                @Fuel_LiterPlan,
		                                @Fuel_PricePlan,
		                                @Price_TripPlan,
		                                @Price_TollPlan,
		                                @Price_FeePlan,
		                                @Price_CooliePlan,
		                                @Price_PJRPlan,
		                                @Price_TenurePlan,
		                                @Price_WastePlan,
		                                @Price_AssistPlan,
		                                @Total_PricePlan,
		                                @Decription_DetailTrip"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            For i As Integer = 0 To _DtDetailItemDeliveryPlan.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@Fk_TrDeliveryPlanHeader", SqlDbType.BigInt).Value = CLng(_Pk_TrDeliverySchedulePlanHeader)
                SqlCmd.Parameters.Add("@TripNo_Plan", SqlDbType.BigInt).Value = CLng(_DtDetailItemDeliveryPlan.Rows(i).Item("TripNo_Plan"))
                SqlCmd.Parameters.Add("@Fk_CustomerTo", SqlDbType.BigInt).Value = CLng(_DtDetailItemDeliveryPlan.Rows(i).Item("Fk_CustomerTo"))
                SqlCmd.Parameters.Add("@Fk_Destination", SqlDbType.BigInt).Value = CLng(_DtDetailItemDeliveryPlan.Rows(i).Item("Fk_Destination"))
                SqlCmd.Parameters.Add("@DeliveryType_Plan", SqlDbType.VarChar, 100).Value = _DtDetailItemDeliveryPlan.Rows(i).Item("DeliveryType_Plan").ToString
                SqlCmd.Parameters.Add("@TypesOfPurpose", SqlDbType.VarChar, 100).Value = _DtDetailItemDeliveryPlan.Rows(i).Item("TypesOfPurpose").ToString
                SqlCmd.Parameters.Add("@Fk_MsWarehouse", SqlDbType.BigInt).Value = CLng(_DtDetailItemDeliveryPlan.Rows(i).Item("Fk_MsWarehouse"))
                SqlCmd.Parameters.Add("@Fk_TrSalesOrderHeader", SqlDbType.BigInt).Value = CLng(_DtDetailItemDeliveryPlan.Rows(i).Item("Fk_TrSalesOrderHeader"))
                SqlCmd.Parameters.Add("@Fk_TrAssetWriteOff", SqlDbType.BigInt).Value = CLng(_DtDetailItemDeliveryPlan.Rows(i).Item("Fk_TrAssetWriteOff"))
                SqlCmd.Parameters.Add("@Fk_TrAssetMutation", SqlDbType.BigInt).Value = CLng(_DtDetailItemDeliveryPlan.Rows(i).Item("Fk_TrAssetMutation"))
                SqlCmd.Parameters.Add("@Fk_TrDeliveryNote", SqlDbType.BigInt).Value = CLng(_DtDetailItemDeliveryPlan.Rows(i).Item("Fk_TrDeliveryNote"))
                SqlCmd.Parameters.Add("@DescriptionSO", SqlDbType.VarChar, 255).Value = _DtDetailItemDeliveryPlan.Rows(i).Item("Description_SO").ToString
                SqlCmd.Parameters.Add("@Fk_TrSalesOrderDetail", SqlDbType.BigInt).Value = CLng(_DtDetailItemDeliveryPlan.Rows(i).Item("Fk_SalesOrderDetail"))
                SqlCmd.Parameters.Add("@Fk_MsItem", SqlDbType.BigInt).Value = CLng(_DtDetailItemDeliveryPlan.Rows(i).Item("Fk_MsItem"))
                SqlCmd.Parameters.Add("@Fk_TrAssetSalesDetail", SqlDbType.BigInt).Value = CLng(_DtDetailItemDeliveryPlan.Rows(i).Item("Fk_TrAssetSalesDetail"))
                SqlCmd.Parameters.Add("@Fk_TrAssetRegistration", SqlDbType.BigInt).Value = CLng(_DtDetailItemDeliveryPlan.Rows(i).Item("Fk_TrAssetRegistration"))
                SqlCmd.Parameters.Add("@Quantity_Plan", SqlDbType.Int).Value = CInt(_DtDetailItemDeliveryPlan.Rows(i).Item("Quantity_Plan"))

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "DeliverySchedulePlanDetailItem_Insert 
                                        @Fk_TrDeliveryPlanHeader,
			                            @TripNo_Plan,
			                            @Fk_CustomerTo,
			                            @Fk_Destination,
			                            @DeliveryType_Plan,
			                            @TypesOfPurpose,
			                            @Fk_MsWarehouse,
			                            @Fk_TrSalesOrderHeader,
			                            @Fk_TrAssetWriteOff,
			                            @Fk_TrAssetMutation,
			                            @Fk_TrDeliveryNote,
			                            @DescriptionSO,
			                            @Fk_TrSalesOrderDetail,
			                            @Fk_MsItem,
			                            @Fk_TrAssetSalesDetail,
			                            @Fk_TrAssetRegistration,
			                            @Quantity_Plan"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        End Try

    End Function

    Public Function CreateDeliveryScheduleActual(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@DeliveryActualCode", SqlDbType.VarChar, 50).Value = _DeliveryActualCode
            SqlCmd.Parameters.Add("@DeliveryActualDate", SqlDbType.VarChar, 50).Value = _DeliveryActualDate
            SqlCmd.Parameters.Add("@Fk_TrDeliveryPlanHeader", SqlDbType.BigInt).Value = _Fk_TrDeliveryPlanHeader_DSAH
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _Description_DSAH
            SqlCmd.Parameters.Add("@Fk_CreatorUser", SqlDbType.BigInt).Value = _Fk_CreatorUser_DSAH
            SqlCmd.Parameters.Add("@CreatorDate", SqlDbType.DateTime).Value = _CreatorDate_DSAH
            SqlCmd.Parameters.Add("@Fk_EditorUser", SqlDbType.BigInt).Value = _Fk_EditorUser_DSAH
            SqlCmd.Parameters.Add("@LastEditorDate", SqlDbType.DateTime).Value = _LastEditorDate_DSAH
            SqlCmd.Parameters.Add("@CreatorPosition", SqlDbType.BigInt).Value = _CreatorPosition_DSAH
            SqlCmd.Parameters.Add("@EditorPosition", SqlDbType.BigInt).Value = _EditorPosition_DSAH
            SqlCmd.Parameters.Add("@isCreatedNextProcess", SqlDbType.Bit).Value = 0
            SqlCmd.Parameters.Add("@isActive", SqlDbType.Bit).Value = 1

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryScheduleActualHeader_Insert 
                                    @DeliveryActualCode,
		                            @DeliveryActualDate,
		                            @Fk_TrDeliveryPlanHeader,
		                            @Description,
		                            @Fk_CreatorUser,
		                            @CreatorDate,
		                            @Fk_EditorUser,
		                            @LastEditorDate,
		                            @CreatorPosition,
		                            @EditorPosition,
		                            @isCreatedNextProcess,
		                            @isActive"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_TrDeliveryScheduleActualHeader = Convert.ToInt64(SqlDr("Result"))
            End While
            SqlDr.Close()

            For i As Integer = 0 To _DtDetailDeliveryActualDetailTrip.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@Fk_TrDeliveryActualHeader", SqlDbType.BigInt).Value = _Pk_TrDeliveryScheduleActualHeader
                SqlCmd.Parameters.Add("@Fk_TrDeliveryNoteHeader", SqlDbType.BigInt).Value = CLng(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Fk_DeliveryNote"))
                SqlCmd.Parameters.Add("@Fk_MsDriver", SqlDbType.BigInt).Value = CLng(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Fk_MsDriver"))
                SqlCmd.Parameters.Add("@Fk_MsVehicle", SqlDbType.BigInt).Value = CLng(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Fk_MsVehicle"))
                SqlCmd.Parameters.Add("@StartDateTime_Actual", SqlDbType.DateTime).Value = CDate(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("StartDateTime_Actual"))
                SqlCmd.Parameters.Add("@FinishDateTime_Actual", SqlDbType.DateTime).Value = CDate(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("FinishDateTime_Actual"))
                SqlCmd.Parameters.Add("@KM_Start", SqlDbType.Int).Value = CInt(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("KM_Start"))
                SqlCmd.Parameters.Add("@KM_Finsih", SqlDbType.Int).Value = CInt(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("KM_Finsih"))
                SqlCmd.Parameters.Add("@Fuel_Actual", SqlDbType.Int).Value = CInt(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Fuel_LiterActual"))
                SqlCmd.Parameters.Add("@Fuel_PriceActual", SqlDbType.Decimal).Value = CDec(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Fuel_PriceActual"))
                SqlCmd.Parameters.Add("@Price_TripActual", SqlDbType.Decimal).Value = CDec(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Price_TripActual"))
                SqlCmd.Parameters.Add("@Price_TollActual", SqlDbType.Decimal).Value = CDec(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Price_TollActual"))
                SqlCmd.Parameters.Add("@Price_FeeActual", SqlDbType.Decimal).Value = CDec(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Price_FeeActual"))
                SqlCmd.Parameters.Add("@Price_CoolieActual", SqlDbType.Decimal).Value = CDec(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Price_CoolieActual"))
                SqlCmd.Parameters.Add("@Price_PJRActual", SqlDbType.Decimal).Value = CDec(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Price_PJRActual"))
                SqlCmd.Parameters.Add("@Price_TenureActual", SqlDbType.Decimal).Value = CDec(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Price_TenureActual"))
                SqlCmd.Parameters.Add("@Price_WasteActual", SqlDbType.Decimal).Value = CDec(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Price_WasteActual"))
                SqlCmd.Parameters.Add("@Price_AssistActual", SqlDbType.Decimal).Value = CDec(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Price_AssistActual"))
                SqlCmd.Parameters.Add("@Total_PriceActual", SqlDbType.Decimal).Value = CDec(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Total_PriceActual"))
                SqlCmd.Parameters.Add("@Decription_DetailActual", SqlDbType.VarChar, 255).Value = _DtDetailDeliveryActualDetailTrip.Rows(i).Item("Decription_DetailActual").ToString

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "DeliveryScheduleActualDetailTrip_Insert 
                                        @Fk_TrDeliveryActualHeader,
		                                @Fk_TrDeliveryNoteHeader,
		                                @Fk_MsDriver,
		                                @Fk_MsVehicle,
		                                @StartDateTime_Actual,
		                                @FinishDateTime_Actual,
		                                @KM_Start,
		                                @KM_Finsih,
		                                @Fuel_Actual,
		                                @Fuel_PriceActual,
		                                @Price_TripActual,
		                                @Price_TollActual,
		                                @Price_FeeActual,
		                                @Price_CoolieActual,
		                                @Price_PJRActual,
		                                @Price_TenureActual,
		                                @Price_WasteActual,
		                                @Price_AssistActual,
		                                @Total_PriceActual,
		                                @Decription_DetailActual"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            For i As Integer = 0 To _DtDetailDeliveryActualDetailItem.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@Fk_TrDeliveryActualHeader", SqlDbType.BigInt).Value = _Pk_TrDeliveryScheduleActualHeader
                SqlCmd.Parameters.Add("@Fk_TrDeliveryNoteHeader", SqlDbType.BigInt).Value = CLng(_DtDetailDeliveryActualDetailItem.Rows(i).Item("Fk_DeliveryNoteHeader"))
                SqlCmd.Parameters.Add("@Fk_TrDeliveryNoteDetail", SqlDbType.BigInt).Value = CLng(_DtDetailDeliveryActualDetailItem.Rows(i).Item("Fk_DeliveryNoteDetail"))

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "DeliveryScheduleActualDetailItem_Insert 
                                       @Fk_TrDeliveryActualHeader,
                                       @Fk_TrDeliveryNoteHeader,
		                               @Fk_TrDeliveryNoteDetail"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next


            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        End Try

    End Function

    Public Function CreateDeliveryNote(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc

            SqlCmd.Parameters.Add("@DeliveryNoteCode", SqlDbType.VarChar, 50).Value = _DeliveryNoteCode_DNH
            SqlCmd.Parameters.Add("@Fk_TrDeliveryPlanDetailTrip", SqlDbType.BigInt).Value = _Fk_TrDeliveryPlanDetailTrip_DNH
            SqlCmd.Parameters.Add("@TripNo_DN", SqlDbType.BigInt).Value = _TripNo_DNH
            SqlCmd.Parameters.Add("@Fk_Destination", SqlDbType.BigInt).Value = _Fk_Destination_DNH
            SqlCmd.Parameters.Add("@DeliveryNoteDate", SqlDbType.DateTime).Value = _DeliveryNoteDate_DNH
            SqlCmd.Parameters.Add("@Fk_MsDriver", SqlDbType.BigInt).Value = _Fk_MsDriver_DNH
            SqlCmd.Parameters.Add("@Fk_MsVehicle", SqlDbType.BigInt).Value = _Fk_MsVehicle_DNH
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _Description_DNH
            SqlCmd.Parameters.Add("@Fk_CreatorUser", SqlDbType.BigInt).Value = _Fk_CreatorUser_DNH
            SqlCmd.Parameters.Add("@CreatorPosition", SqlDbType.BigInt).Value = _CreatorPosition_DNH
            SqlCmd.Parameters.Add("@CreatorDate", SqlDbType.DateTime).Value = _CreatorDate_DNH
            SqlCmd.Parameters.Add("@Fk_EditorUser", SqlDbType.BigInt).Value = _Fk_EditorUser_DNH
            SqlCmd.Parameters.Add("@EditorPosition", SqlDbType.BigInt).Value = _EditorPosition_DNH
            SqlCmd.Parameters.Add("@LastEditorDate", SqlDbType.DateTime).Value = _LastEditorDate_DNH

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryNoteHeader_Insert 
                                    @DeliveryNoteCode,
	                                @Fk_TrDeliveryPlanDetailTrip,
	                                @TripNo_DN,
	                                @Fk_Destination,
	                                @DeliveryNoteDate,
	                                @Fk_MsDriver,
	                                @Fk_MsVehicle,
	                                @Description,
	                                @Fk_CreatorUser,
	                                @CreatorPosition,
	                                @CreatorDate,
	                                @Fk_EditorUser,
	                                @EditorPosition,
	                                @LastEditorDate"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_TrDeliveryNoteHeader = Convert.ToInt64(SqlDr("Result"))
            End While
            SqlDr.Close()

            For i As Integer = 0 To _dtDetailDN.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@Fk_TrDeliveryNoteHeader", SqlDbType.BigInt).Value = CLng(_Pk_TrDeliveryNoteHeader)
                SqlCmd.Parameters.Add("@Fk_TrDeliveryPlanDetailItem", SqlDbType.BigInt).Value = CLng(_dtDetailDN.Rows(i).Item("Fk_TrDeliveryPlanDetailItem"))
                SqlCmd.Parameters.Add("@Fk_WarehouseStock", SqlDbType.BigInt).Value = CLng(_dtDetailDN.Rows(i).Item("Fk_WarehouseStock"))
                SqlCmd.Parameters.Add("@Exchange_Quantity", SqlDbType.Int).Value = CInt(_dtDetailDN.Rows(i).Item("Exchange_Quantity"))
                SqlCmd.Parameters.Add("@Remark", SqlDbType.VarChar).Value = _dtDetailDN.Rows(i).Item("Remark")

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "DeliveryNoteDetail_Insert 
                                        @Fk_TrDeliveryNoteHeader,
                                        @Fk_TrDeliveryPlanDetailItem,
                                        @Fk_WarehouseStock,
                                        @Exchange_Quantity,
                                        @Remark"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next
            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        End Try
    End Function

    Public Function CreateSalesReturn(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@SalesReturnCode", SqlDbType.VarChar, 50).Value = _SalesReturnCode
            SqlCmd.Parameters.Add("@SalesReturnDate", SqlDbType.DateTime).Value = _SalesReturnDate
            SqlCmd.Parameters.Add("@ReturnCode", SqlDbType.VarChar, 50).Value = _ReturnCode
            SqlCmd.Parameters.Add("@Fk_Customer", SqlDbType.BigInt).Value = _Fk_CustomerSRH
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _DescriptionSRH
            SqlCmd.Parameters.Add("@Fk_CreatorUser", SqlDbType.BigInt).Value = _Fk_CreatorUserSRH
            SqlCmd.Parameters.Add("@CreatorDate", SqlDbType.DateTime).Value = _CreatorDateSRH
            SqlCmd.Parameters.Add("@Fk_EditorUser", SqlDbType.BigInt).Value = _Fk_EditorUserSRH
            SqlCmd.Parameters.Add("@LastEditorDate", SqlDbType.DateTime).Value = _LastEditorDateSRH
            SqlCmd.Parameters.Add("@CreatorPosition", SqlDbType.BigInt).Value = _CreatorPositionSRH
            SqlCmd.Parameters.Add("@EditorPosition", SqlDbType.BigInt).Value = _EditorPositionSRH
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesReturnHeader_Insert 
 				                @SalesReturnCode,
				                @SalesReturnDate,
				                @ReturnCode,
				                @Fk_Customer,
				                @Description,
				                @Fk_CreatorUser,
				                @CreatorDate,
				                @Fk_EditorUser,
				                @LastEditorDate,
				                @CreatorPosition,
                                @EditorPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_TrSalesReturnHeader = Convert.ToInt64(SqlDr("Result"))
            End While
            SqlDr.Close()

            If _Pk_TrSalesReturnHeader = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            For i As Integer = 0 To _dtDetailSalesReturn.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@Fk_TrSalesReturnHeader", SqlDbType.BigInt).Value = CLng(_Pk_TrSalesReturnHeader)
                SqlCmd.Parameters.Add("@Fk_TrDeliveryNoteHeader", SqlDbType.BigInt).Value = CLng(_dtDetailSalesReturn.Rows(i).Item("Fk_TrDeliveryNoteHeader"))
                SqlCmd.Parameters.Add("@Fk_TrDeliveryNoteDetail", SqlDbType.BigInt).Value = CLng(_dtDetailSalesReturn.Rows(i).Item("Fk_TrDeliveryNoteDetail"))
                SqlCmd.Parameters.Add("@Description_DetailDN", SqlDbType.VarChar, 255).Value = _dtDetailSalesReturn.Rows(i).Item("Description_DetailDN")
                SqlCmd.Parameters.Add("@Fk_TrSalesOrderHeader", SqlDbType.BigInt).Value = CLng(_dtDetailSalesReturn.Rows(i).Item("Fk_TrSalesOrderHeader"))
                SqlCmd.Parameters.Add("@Fk_TrSalesQuotationHeader", SqlDbType.BigInt).Value = CLng(_dtDetailSalesReturn.Rows(i).Item("Fk_TrSalesQuotationHeader"))
                SqlCmd.Parameters.Add("@Fk_MsItem", SqlDbType.BigInt).Value = CLng(_dtDetailSalesReturn.Rows(i).Item("Fk_MsItem"))
                SqlCmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = CInt(_dtDetailSalesReturn.Rows(i).Item("Quantity"))
                SqlCmd.Parameters.Add("@Description_DetailSRD", SqlDbType.VarChar).Value = _dtDetailSalesReturn.Rows(i).Item("Description_DetailSRD").ToString
                SqlCmd.Parameters.Add("@Fk_MsWarehouse", SqlDbType.VarChar).Value = CLng(_dtDetailSalesReturn.Rows(i).Item("Fk_MsWarehouse"))
                SqlCmd.Parameters.Add("@StockCondition", SqlDbType.VarChar).Value = "Null"

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "SalesReturn_Detail 
                                    @Fk_TrSalesReturnHeader,
		                            @Fk_TrDeliveryNoteHeader,
		                            @Fk_TrDeliveryNoteDetail,
		                            @Description_DetailDN,
		                            @Fk_TrSalesOrderHeader,
		                            @Fk_TrSalesQuotationHeader,
		                            @Fk_MsItem,
		                            @Quantity,
		                            @Description_DetailSRD,
                                    @Fk_MsWarehouse,
                                    @StockCondition"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next
            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        End Try
    End Function

    Public Function CreateProductReturn(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@ProductReturnCode", SqlDbType.VarChar, 50).Value = _ProductReturnCode
            SqlCmd.Parameters.Add("@ProductReturnDate", SqlDbType.DateTime).Value = _ProductReturnDate
            SqlCmd.Parameters.Add("@ReturnCode", SqlDbType.VarChar, 50).Value = _ReturnCodeProdR
            SqlCmd.Parameters.Add("@Fk_Supplier", SqlDbType.BigInt).Value = _Fk_SupplierProdR
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _DescriptionProdRH
            SqlCmd.Parameters.Add("@Fk_CreatorUser", SqlDbType.BigInt).Value = _Fk_CreatorUserProdRH
            SqlCmd.Parameters.Add("@CreatorDate", SqlDbType.DateTime).Value = _CreatorDateProdRH
            SqlCmd.Parameters.Add("@EditorUser", SqlDbType.BigInt).Value = _Fk_EditorUserProdRH
            SqlCmd.Parameters.Add("@LastEditorDate", SqlDbType.DateTime).Value = _LastEditorDateProdRH
            SqlCmd.Parameters.Add("@CreatorPosition", SqlDbType.BigInt).Value = _CreatorPositionProdRH
            SqlCmd.Parameters.Add("@EditorPosition", SqlDbType.BigInt).Value = _EditorPositionProdRH
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductReturn_Insert 
 				                @ProductReturnCode,
				                @ProductReturnDate,
				                @ReturnCode,
				                @Fk_Supplier,
				                @Description,
				                @Fk_CreatorUser,
				                @CreatorDate,
				                @EditorUser,
				                @LastEditorDate,
				                @CreatorPosition,
                                @EditorPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_TrProductReturnHeader = Convert.ToInt64(SqlDr("Result"))
            End While
            SqlDr.Close()

            If _Pk_TrProductReturnHeader = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            For i As Integer = 0 To _dtDetailProductReturn.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@Fk_TrProductReturnHeader", SqlDbType.BigInt).Value = CLng(_Pk_TrProductReturnHeader)
                SqlCmd.Parameters.Add("@Fk_PurchaseOrderHeader", SqlDbType.BigInt).Value = CLng(_dtDetailProductReturn.Rows(i).Item("Fk_TrPurchaseOrderHeader"))
                SqlCmd.Parameters.Add("@DescriptionDetailPO", SqlDbType.VarChar, 255).Value = _dtDetailProductReturn.Rows(i).Item("DescriptionDetailPO").ToString
                SqlCmd.Parameters.Add("@Fk_TrPurchaseOrderDetail", SqlDbType.BigInt).Value = CLng(_dtDetailProductReturn.Rows(i).Item("Fk_TrPurchaseOrderDetail"))
                SqlCmd.Parameters.Add("@Fk_MsPurchasePart", SqlDbType.BigInt).Value = CLng(_dtDetailProductReturn.Rows(i).Item("Fk_MsPurchasePart"))
                SqlCmd.Parameters.Add("@Quantity", SqlDbType.BigInt).Value = CLng(_dtDetailProductReturn.Rows(i).Item("Quantity"))
                SqlCmd.Parameters.Add("@DescriptionDetail", SqlDbType.VarChar, 255).Value = _dtDetailProductReturn.Rows(i).Item("DescriptionDetail").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "ProductReturnDetail_Insert 
                                    @Fk_TrProductReturnHeader,
		                            @Fk_PurchaseOrderHeader,
		                            @DescriptionDetailPO,
		                            @Fk_TrPurchaseOrderDetail,
		                            @Fk_MsPurchasePart,
		                            @Quantity,
		                            @DescriptionDetail"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next
            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        End Try
    End Function
#End Region
#Region "delete"
    Public Function RemoveDriver(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PkDriver", SqlDbType.BigInt).Value = _PkDriver
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByDriver

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Driver_Delete @PkDriver, @PIC" ', @PICBranch, @PICPosition"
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

    Public Function RemoveDeliverySchedulePlan(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PK_TrDeliverySchedulePlanHeader", SqlDbType.BigInt).Value = _Pk_TrDeliverySchedulePlanHeader
            SqlCmd.Parameters.Add("@Fk_EditorUser", SqlDbType.VarChar, 50).Value = _Fk_EditorUserDSPH

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliverySchedulePlan_Delete @PK_TrDeliverySchedulePlanHeader, @Fk_EditorUser"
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

    Public Function RemoveDeliveryScheduleActual(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk_TrDeliveryScheduleActualHeader", SqlDbType.BigInt).Value = _Pk_TrDeliveryScheduleActualHeader
            SqlCmd.Parameters.Add("@Fk_EditorUser", SqlDbType.VarChar, 50).Value = _Fk_EditorUser_DSAH

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryScheduleActual_Delete @Pk_TrDeliveryScheduleActualHeader, @Fk_EditorUser"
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

    Public Function RemoveDeliveryNote(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk_TrDeliveryNoteHeader", SqlDbType.BigInt).Value = _Pk_TrDeliveryNoteHeader
            SqlCmd.Parameters.Add("@Fk_EditorUser_DNH", SqlDbType.VarChar, 50).Value = _Fk_EditorUser_DNH
            SqlCmd.Parameters.Add("@EditorPosition_DNH", SqlDbType.VarChar, 50).Value = _EditorPosition_DNH

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryNote_Delete @Pk_TrDeliveryNoteHeader, @Fk_EditorUser_DNH, @EditorPosition_DNH"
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

    Public Function RemoveSalesReturn(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk_TrSalesReturnHeader", SqlDbType.BigInt).Value = _Pk_TrSalesReturnHeader
            SqlCmd.Parameters.Add("@Fk_EditorUser", SqlDbType.BigInt).Value = _Fk_EditorUserSRH
            SqlCmd.Parameters.Add("@EditorPosition", SqlDbType.BigInt).Value = _EditorPositionSRH

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesReturn_Delete @Pk_TrSalesReturnHeader, @Fk_EditorUser, @EditorPosition"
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

    Public Function RemoveProductReturn(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk_TrProductReturnHeader", SqlDbType.BigInt).Value = _Pk_TrProductReturnHeader
            SqlCmd.Parameters.Add("@EditorUser", SqlDbType.BigInt).Value = _Fk_EditorUserProdRH
            SqlCmd.Parameters.Add("@EditorPosition", SqlDbType.BigInt).Value = _EditorPositionProdRH

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductReturn_Delete @Pk_TrProductReturnHeader, @EditorUser, @EditorPosition"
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
#Region "update"
    Public Function EditDriver(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.VarChar, 10).Value = _PkDriver
            SqlCmd.Parameters.Add("@Fk_Employee", SqlDbType.BigInt).Value = _Fk_EmployeeDriver
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _DescriptionDriver
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByDriver

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Driver_Edit @Pk,@Fk_Employee,@Description,@PIC"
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

    Public Function EditDeliverySchedulePlan(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.VarChar, 50).Value = _Pk_TrDeliverySchedulePlanHeader
            'SqlCmd.Parameters.Add("@DeliveryType", SqlDbType.VarChar, 50).Value = _DeliveryType
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _Description
            SqlCmd.Parameters.Add("@Fk_EditorUserDSPH", SqlDbType.BigInt).Value = _Fk_EditorUserDSPH
            SqlCmd.Parameters.Add("@LastEditorDateDSPH", SqlDbType.DateTime).Value = _LastEditorDateDSPH
            SqlCmd.Parameters.Add("@isCreatedNextProcessDSPH", SqlDbType.BigInt).Value = _isCreatedNextProcessDSPH
            SqlCmd.Parameters.Add("@isActiveDSPH", SqlDbType.BigInt, 50).Value = _isActiveDSPH

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliverySchedulePlanHeader_Edit 
                                    @Pk,
                                    @Description,
                                    @Fk_EditorUserDSPH,
                                    @LastEditorDateDSPH,
                                    @isCreatedNextProcessDSPH,
                                    @isActiveDSPH"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_TrDeliverySchedulePlanHeader = Convert.ToInt64(SqlDr("Result"))
            End While
            SqlDr.Close()

            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Fk_TrDeliveryScheduleHeader", SqlDbType.BigInt).Value = _Pk_TrDeliverySchedulePlanHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliverySchedulePlanDetailTrip_Delete @Fk_TrDeliveryScheduleHeader"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()


            For i As Integer = 0 To _DtDetailTripDeliveryPlan.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@Fk_TrDeliveryPlanHeader", SqlDbType.BigInt).Value = CLng(_Pk_TrDeliverySchedulePlanHeader)
                SqlCmd.Parameters.Add("@TripNo_Plan", SqlDbType.BigInt).Value = CLng(_DtDetailTripDeliveryPlan.Rows(i).Item("TripNo_Plan"))
                SqlCmd.Parameters.Add("@DeliveryType_Plan", SqlDbType.VarChar, 100).Value = _DtDetailTripDeliveryPlan.Rows(i).Item("DeliveryType_Plan").ToString
                SqlCmd.Parameters.Add("@Fk_CustomerTo", SqlDbType.BigInt).Value = CLng(_DtDetailTripDeliveryPlan.Rows(i).Item("Fk_CustomerTo"))
                SqlCmd.Parameters.Add("@Fk_Destination", SqlDbType.BigInt).Value = CLng(_DtDetailTripDeliveryPlan.Rows(i).Item("Fk_Destination"))
                SqlCmd.Parameters.Add("@Fk_CustomerFrom", SqlDbType.BigInt).Value = CLng(_DtDetailTripDeliveryPlan.Rows(i).Item("Fk_CustomerFrom"))
                SqlCmd.Parameters.Add("@StartDateTime_Plan", SqlDbType.DateTime).Value = CDate(_DtDetailTripDeliveryPlan.Rows(i).Item("StartDateTime_Plan"))
                SqlCmd.Parameters.Add("@FinishDateTime_Plan", SqlDbType.DateTime).Value = CDate(_DtDetailTripDeliveryPlan.Rows(i).Item("FinishDateTime_Plan"))
                SqlCmd.Parameters.Add("@KM_Plan", SqlDbType.Decimal).Value = CDec(_DtDetailTripDeliveryPlan.Rows(i).Item("KM_Plan"))
                SqlCmd.Parameters.Add("@Fuel_LiterPlan", SqlDbType.Decimal).Value = CDec(_DtDetailTripDeliveryPlan.Rows(i).Item("Fuel_LiterPlan"))
                SqlCmd.Parameters.Add("@Fuel_PricePlan", SqlDbType.Decimal).Value = CDec(_DtDetailTripDeliveryPlan.Rows(i).Item("Fuel_PricePlan"))
                SqlCmd.Parameters.Add("@Price_TripPlan", SqlDbType.Decimal).Value = CDec(_DtDetailTripDeliveryPlan.Rows(i).Item("Price_TripPlan"))
                SqlCmd.Parameters.Add("@Price_TollPlan", SqlDbType.Decimal).Value = CDec(_DtDetailTripDeliveryPlan.Rows(i).Item("Price_TollPlan"))
                SqlCmd.Parameters.Add("@Price_FeePlan", SqlDbType.Decimal).Value = CDec(_DtDetailTripDeliveryPlan.Rows(i).Item("Price_FeePlan"))
                SqlCmd.Parameters.Add("@Price_CooliePlan", SqlDbType.Decimal).Value = CDec(_DtDetailTripDeliveryPlan.Rows(i).Item("Price_CooliePlan"))
                SqlCmd.Parameters.Add("@Price_PJRPlan", SqlDbType.Decimal).Value = CDec(_DtDetailTripDeliveryPlan.Rows(i).Item("Price_PJRPlan"))
                SqlCmd.Parameters.Add("@Price_TenurePlan", SqlDbType.Decimal).Value = CDec(_DtDetailTripDeliveryPlan.Rows(i).Item("Price_TenurePlan"))
                SqlCmd.Parameters.Add("@Price_WastePlan", SqlDbType.Decimal).Value = CDec(_DtDetailTripDeliveryPlan.Rows(i).Item("Price_WastePlan"))
                SqlCmd.Parameters.Add("@Price_AssistPlan", SqlDbType.Decimal).Value = CDec(_DtDetailTripDeliveryPlan.Rows(i).Item("Price_AssistPlan"))
                SqlCmd.Parameters.Add("@Total_PricePlan", SqlDbType.Decimal).Value = CDec(_DtDetailTripDeliveryPlan.Rows(i).Item("Total_PricePlan"))
                SqlCmd.Parameters.Add("@Decription_DetailTrip", SqlDbType.VarChar, 255).Value = _DtDetailTripDeliveryPlan.Rows(i).Item("Decription_DetailTrip").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "DeliverySchedulePlanDetailTrip_Insert 
                                        @Fk_TrDeliveryPlanHeader,
		                                @TripNo_Plan,
		                                @DeliveryType_Plan,
		                                @Fk_CustomerTo,
		                                @Fk_Destination,
		                                @Fk_CustomerFrom,
		                                @StartDateTime_Plan,
		                                @FinishDateTime_Plan,
		                                @KM_Plan,
		                                @Fuel_LiterPlan,
		                                @Fuel_PricePlan,
		                                @Price_TripPlan,
		                                @Price_TollPlan,
		                                @Price_FeePlan,
		                                @Price_CooliePlan,
		                                @Price_PJRPlan,
		                                @Price_TenurePlan,
		                                @Price_WastePlan,
		                                @Price_AssistPlan,
		                                @Total_PricePlan,
		                                @Decription_DetailTrip"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next


            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Fk_TrDeliveryScheduleHeader", SqlDbType.BigInt).Value = _Pk_TrDeliverySchedulePlanHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliverySchedulePlanDetailItem_Delete @Fk_TrDeliveryScheduleHeader"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _DtDetailItemDeliveryPlan.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@Fk_TrDeliveryPlanHeader", SqlDbType.BigInt).Value = CLng(_Pk_TrDeliverySchedulePlanHeader)
                SqlCmd.Parameters.Add("@TripNo_Plan", SqlDbType.BigInt).Value = CLng(_DtDetailItemDeliveryPlan.Rows(i).Item("TripNo_Plan"))
                SqlCmd.Parameters.Add("@Fk_CustomerTo", SqlDbType.BigInt).Value = CLng(_DtDetailItemDeliveryPlan.Rows(i).Item("Fk_CustomerTo"))
                SqlCmd.Parameters.Add("@Fk_Destination", SqlDbType.BigInt).Value = CLng(_DtDetailItemDeliveryPlan.Rows(i).Item("Fk_Destination"))
                SqlCmd.Parameters.Add("@DeliveryType_Plan", SqlDbType.VarChar, 100).Value = _DtDetailItemDeliveryPlan.Rows(i).Item("DeliveryType_Plan").ToString
                SqlCmd.Parameters.Add("@TypesOfPurpose", SqlDbType.VarChar, 100).Value = _DtDetailItemDeliveryPlan.Rows(i).Item("TypesOfPurpose").ToString
                SqlCmd.Parameters.Add("@Fk_MsWarehouse", SqlDbType.BigInt).Value = CLng(_DtDetailItemDeliveryPlan.Rows(i).Item("Fk_MsWarehouse"))
                SqlCmd.Parameters.Add("@Fk_TrSalesOrderHeader", SqlDbType.BigInt).Value = CLng(_DtDetailItemDeliveryPlan.Rows(i).Item("Fk_TrSalesOrderHeader"))
                SqlCmd.Parameters.Add("@Fk_TrAssetWriteOff", SqlDbType.BigInt).Value = CLng(_DtDetailItemDeliveryPlan.Rows(i).Item("Fk_TrAssetWriteOff"))
                SqlCmd.Parameters.Add("@Fk_TrAssetMutation", SqlDbType.BigInt).Value = CLng(_DtDetailItemDeliveryPlan.Rows(i).Item("Fk_TrAssetMutation"))
                SqlCmd.Parameters.Add("@Fk_TrDeliveryNote", SqlDbType.BigInt).Value = CLng(_DtDetailItemDeliveryPlan.Rows(i).Item("Fk_TrDeliveryNote"))
                SqlCmd.Parameters.Add("@DescriptionSO", SqlDbType.VarChar, 255).Value = _DtDetailItemDeliveryPlan.Rows(i).Item("Description_SO").ToString
                SqlCmd.Parameters.Add("@Fk_TrSalesOrderDetail", SqlDbType.BigInt).Value = CLng(_DtDetailItemDeliveryPlan.Rows(i).Item("Fk_SalesOrderDetail"))
                SqlCmd.Parameters.Add("@Fk_MsItem", SqlDbType.BigInt).Value = CLng(_DtDetailItemDeliveryPlan.Rows(i).Item("Fk_MsItem"))
                SqlCmd.Parameters.Add("@Fk_TrAssetSalesDetail", SqlDbType.BigInt).Value = CLng(_DtDetailItemDeliveryPlan.Rows(i).Item("Fk_TrAssetSalesDetail"))
                SqlCmd.Parameters.Add("@Fk_TrAssetRegistration", SqlDbType.BigInt).Value = CLng(_DtDetailItemDeliveryPlan.Rows(i).Item("Fk_TrAssetRegistration"))
                SqlCmd.Parameters.Add("@Quantity_Plan", SqlDbType.Int).Value = CInt(_DtDetailItemDeliveryPlan.Rows(i).Item("Quantity_Plan"))

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "DeliverySchedulePlanDetailItem_Insert 
                                        @Fk_TrDeliveryPlanHeader,
			                            @TripNo_Plan,
			                            @Fk_CustomerTo,
			                            @Fk_Destination,
			                            @DeliveryType_Plan,
			                            @TypesOfPurpose,
			                            @Fk_MsWarehouse,
			                            @Fk_TrSalesOrderHeader,
			                            @Fk_TrAssetWriteOff,
			                            @Fk_TrAssetMutation,
			                            @Fk_TrDeliveryNote,
			                            @DescriptionSO,
			                            @Fk_TrSalesOrderDetail,
			                            @Fk_MsItem,
			                            @Fk_TrAssetSalesDetail,
			                            @Fk_TrAssetRegistration,
			                            @Quantity_Plan"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            'For i As Integer = 0 To _DtDetailDeliverySchedulePlan.Rows.Count - 1
            '    SqlCmd = New SqlCommand
            '    SqlCmd.Transaction = SqlTransc
            '    SqlCmd.Parameters.Add("@Fk_TrDeliveryScheduleHeader", SqlDbType.BigInt).Value = CLng(_Pk_TrDeliverySchedulePlanHeader)
            '    SqlCmd.Parameters.Add("@Fk_TrSalesOrderHeader", SqlDbType.BigInt).Value = CLng(_DtDetailDeliverySchedulePlan.Rows(i).Item("FK_TrSalesOrderHeader"))
            '    SqlCmd.Parameters.Add("@Description_SO", SqlDbType.VarChar, 255).Value = _DtDetailDeliverySchedulePlan.Rows(i).Item("DescriptionSo").ToString
            '    SqlCmd.Parameters.Add("@Fk_MsItem", SqlDbType.BigInt).Value = CLng(_DtDetailDeliverySchedulePlan.Rows(i).Item("Fk_MsItem"))
            '    SqlCmd.Parameters.Add("@Quantity_Plan", SqlDbType.Int).Value = CInt(_DtDetailDeliverySchedulePlan.Rows(i).Item("Quantity_Plan"))
            '    SqlCmd.Parameters.Add("@Fk_CustomerFrom", SqlDbType.BigInt).Value = CLng(_DtDetailDeliverySchedulePlan.Rows(i).Item("Fk_CustomerFrom"))
            '    SqlCmd.Parameters.Add("@Fk_CustomerTo", SqlDbType.BigInt).Value = CLng(_DtDetailDeliverySchedulePlan.Rows(i).Item("Fk_CustomerTo"))
            '    SqlCmd.Parameters.Add("@Fk_DriverPlan", SqlDbType.BigInt).Value = CLng(_DtDetailDeliverySchedulePlan.Rows(i).Item("Fk_DriverPlan"))
            '    SqlCmd.Parameters.Add("@Fk_VehiclePlan", SqlDbType.BigInt).Value = CLng(_DtDetailDeliverySchedulePlan.Rows(i).Item("Fk_VehiclePlan"))
            '    SqlCmd.Parameters.Add("@Delivery_Date", SqlDbType.DateTime).Value = CDate(_DtDetailDeliverySchedulePlan.Rows(i).Item("Delivery_Date"))
            '    SqlCmd.Parameters.Add("@StartTime_Plan", SqlDbType.VarChar).Value = _DtDetailDeliverySchedulePlan.Rows(i).Item("StartTime_Plan").ToString
            '    SqlCmd.Parameters.Add("@FinishTime_Plan", SqlDbType.VarChar).Value = _DtDetailDeliverySchedulePlan.Rows(i).Item("FinishTime_Plan").ToString
            '    SqlCmd.Parameters.Add("@KM_Plan", SqlDbType.Int).Value = CInt(_DtDetailDeliverySchedulePlan.Rows(i).Item("KM_Plan"))
            '    SqlCmd.Parameters.Add("@Fuel_LiterPlan", SqlDbType.Int).Value = CInt(_DtDetailDeliverySchedulePlan.Rows(i).Item("Fuel_LiterPlan"))
            '    SqlCmd.Parameters.Add("@Fuel_PricePlan", SqlDbType.Decimal).Value = CDec(_DtDetailDeliverySchedulePlan.Rows(i).Item("Fuel_PricePlan"))
            '    SqlCmd.Parameters.Add("@Price_TripPlan", SqlDbType.Decimal).Value = CDec(_DtDetailDeliverySchedulePlan.Rows(i).Item("Price_TripPlan"))
            '    SqlCmd.Parameters.Add("@Price_TollPlan", SqlDbType.Decimal).Value = CDec(_DtDetailDeliverySchedulePlan.Rows(i).Item("Price_TollPlan"))
            '    SqlCmd.Parameters.Add("@Price_FeePlan", SqlDbType.Decimal).Value = CDec(_DtDetailDeliverySchedulePlan.Rows(i).Item("Price_FeePlan"))
            '    SqlCmd.Parameters.Add("@Price_CooliePlan", SqlDbType.Decimal).Value = CDec(_DtDetailDeliverySchedulePlan.Rows(i).Item("Price_CooliePlan"))
            '    SqlCmd.Parameters.Add("@Price_PJRPlan", SqlDbType.Decimal).Value = CDec(_DtDetailDeliverySchedulePlan.Rows(i).Item("Price_PJRPlan"))
            '    SqlCmd.Parameters.Add("@Price_TenurePlan", SqlDbType.Decimal).Value = CDec(_DtDetailDeliverySchedulePlan.Rows(i).Item("Price_TenurePlan"))
            '    SqlCmd.Parameters.Add("@Price_WastePlan", SqlDbType.Decimal).Value = CDec(_DtDetailDeliverySchedulePlan.Rows(i).Item("Price_WastePlan"))
            '    SqlCmd.Parameters.Add("@Price_AssistPlan", SqlDbType.Decimal).Value = CDec(_DtDetailDeliverySchedulePlan.Rows(i).Item("Price_AssistPlan"))
            '    SqlCmd.Parameters.Add("@Total_PricePlan", SqlDbType.Decimal).Value = CDec(_DtDetailDeliverySchedulePlan.Rows(i).Item("Total_PricePlan"))
            '    SqlCmd.Parameters.Add("@DescriptionDetail", SqlDbType.VarChar, 255).Value = _DtDetailDeliverySchedulePlan.Rows(i).Item("Decription_Detail").ToString
            '    SqlCmd.Parameters.Add("@TripNo_Plan", SqlDbType.Decimal).Value = CDec(_DtDetailDeliverySchedulePlan.Rows(i).Item("TripNo_Plan"))
            '    SqlCmd.Parameters.Add("@Fk_Destination", SqlDbType.BigInt).Value = CLng(_DtDetailDeliverySchedulePlan.Rows(i).Item("Fk_Destination"))
            '    SqlCmd.Parameters.Add("@Fk_SalesOrderDetail", SqlDbType.BigInt).Value = CLng(_DtDetailDeliverySchedulePlan.Rows(i).Item("Fk_SalesOrderDetail"))

            '    SqlCmd.CommandType = CommandType.Text
            '    SqlCmd.CommandText = "DeliverySchedulePlanDetail_Insert 
            '                            @Fk_TrDeliveryScheduleHeader,
            '                      @Fk_TrSalesOrderHeader,
            '                      @Description_SO,
            '                      @Fk_MsItem,
            '                      @Quantity_Plan,
            '                      @Fk_CustomerFrom,
            '                      @Fk_CustomerTo,
            '                      @Fk_DriverPlan,
            '                      @Fk_VehiclePlan,
            '                      @Delivery_Date,
            '                      @StartTime_Plan,
            '                      @FinishTime_Plan,
            '                      @KM_Plan,
            '                      @Fuel_LiterPlan,
            '                      @Fuel_PricePlan,
            '                      @Price_TripPlan,
            '                      @Price_TollPlan,
            '                      @Price_FeePlan,
            '                      @Price_CooliePlan,
            '                      @Price_PJRPlan,
            '                      @Price_TenurePlan,
            '                      @Price_WastePlan,
            '                      @Price_AssistPlan,
            '                      @Total_PricePlan,
            '                      @DescriptionDetail,
            '                            @TripNo_Plan,
            '                            @Fk_Destination,
            '                            @Fk_SalesOrderDetail"
            '    SqlCmd.Connection = SqlConn
            '    SqlCmd.ExecuteNonQuery()
            'Next
            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        End Try

    End Function

    Public Function EditSalesReturn(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@SalesReturnCode", SqlDbType.VarChar, 50).Value = _SalesReturnCode
            SqlCmd.Parameters.Add("@SalesReturnDate", SqlDbType.DateTime).Value = _SalesReturnDate
            SqlCmd.Parameters.Add("@ReturnCode", SqlDbType.VarChar, 50).Value = _ReturnCode
            SqlCmd.Parameters.Add("@Fk_Customer", SqlDbType.BigInt).Value = _Fk_CustomerSRH
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _DescriptionSRH
            SqlCmd.Parameters.Add("@Fk_EditorUser", SqlDbType.BigInt).Value = _Fk_EditorUserSRH
            SqlCmd.Parameters.Add("@LastEditorDate", SqlDbType.DateTime).Value = _LastEditorDateSRH
            SqlCmd.Parameters.Add("@EditorPosition", SqlDbType.BigInt).Value = _EditorPositionSRH
            SqlCmd.Parameters.Add("@Pk_TrSalesReturnHeader", SqlDbType.BigInt).Value = _Pk_TrSalesReturnHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesReturnHeader_Edit 
 				                @SalesReturnCode,
				                @SalesReturnDate,
				                @ReturnCode,
				                @Fk_Customer,
				                @Description,
				                @Fk_EditorUser,
				                @LastEditorDate,
                                @EditorPosition,
                                @Pk_TrSalesReturnHeader"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_TrSalesReturnHeader = Convert.ToInt64(SqlDr("Result"))
            End While
            SqlDr.Close()

            If _Pk_TrSalesReturnHeader = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Fk_TrSalesReturnHeader", SqlDbType.BigInt).Value = _Pk_TrSalesReturnHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesReturnDetail_Delete @Fk_TrSalesReturnHeader"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtDetailSalesReturn.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@Fk_TrSalesReturnHeader", SqlDbType.BigInt).Value = CLng(_Pk_TrSalesReturnHeader)
                SqlCmd.Parameters.Add("@Fk_TrDeliveryNoteHeader", SqlDbType.BigInt).Value = CLng(_dtDetailSalesReturn.Rows(i).Item("Fk_TrDeliveryNoteHeader"))
                SqlCmd.Parameters.Add("@Fk_TrDeliveryNoteDetail", SqlDbType.BigInt).Value = CLng(_dtDetailSalesReturn.Rows(i).Item("Fk_TrDeliveryNoteDetail"))
                SqlCmd.Parameters.Add("@Description_DetailDN", SqlDbType.VarChar, 255).Value = _dtDetailSalesReturn.Rows(i).Item("Description_DetailDN")
                SqlCmd.Parameters.Add("@Fk_TrSalesOrderHeader", SqlDbType.BigInt).Value = CLng(_dtDetailSalesReturn.Rows(i).Item("Fk_TrSalesOrderHeader"))
                SqlCmd.Parameters.Add("@Fk_TrSalesQuotationHeader", SqlDbType.BigInt).Value = CLng(_dtDetailSalesReturn.Rows(i).Item("Fk_TrSalesQuotationHeader"))
                SqlCmd.Parameters.Add("@Fk_MsItem", SqlDbType.BigInt).Value = CLng(_dtDetailSalesReturn.Rows(i).Item("Fk_MsItem"))
                SqlCmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = CInt(_dtDetailSalesReturn.Rows(i).Item("Quantity"))
                SqlCmd.Parameters.Add("@Description_DetailSRD", SqlDbType.VarChar).Value = _dtDetailSalesReturn.Rows(i).Item("Description_DetailSRD").ToString
                SqlCmd.Parameters.Add("@Fk_MsWarehouse", SqlDbType.VarChar).Value = CLng(_dtDetailSalesReturn.Rows(i).Item("Fk_MsWarehouse"))
                SqlCmd.Parameters.Add("@StockCondition", SqlDbType.VarChar).Value = "Null"

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "SalesReturn_Detail 
                                    @Fk_TrSalesReturnHeader,
		                            @Fk_TrDeliveryNoteHeader,
		                            @Fk_TrDeliveryNoteDetail,
		                            @Description_DetailDN,
		                            @Fk_TrSalesOrderHeader,
		                            @Fk_TrSalesQuotationHeader,
		                            @Fk_MsItem,
		                            @Quantity,
		                            @Description_DetailSRD,
                                    @Fk_MsWarehouse,
                                    @StockCondition"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next
            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        End Try
    End Function

    Public Function EditProductReturn(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk_TrProductReturnHeader", SqlDbType.BigInt).Value = _Pk_TrProductReturnHeader
            SqlCmd.Parameters.Add("@ProductReturnCode", SqlDbType.VarChar, 50).Value = _ProductReturnCode
            SqlCmd.Parameters.Add("@ProductReturnDate", SqlDbType.DateTime).Value = _ProductReturnDate
            SqlCmd.Parameters.Add("@ReturnCode", SqlDbType.VarChar, 50).Value = _ReturnCodeProdR
            SqlCmd.Parameters.Add("@Fk_Supplier", SqlDbType.BigInt).Value = _Fk_SupplierProdR
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _DescriptionProdRH
            SqlCmd.Parameters.Add("@EditorUser", SqlDbType.BigInt).Value = _Fk_EditorUserProdRH
            SqlCmd.Parameters.Add("@LastEditorDate", SqlDbType.DateTime).Value = _LastEditorDateProdRH
            SqlCmd.Parameters.Add("@EditorPosition", SqlDbType.BigInt).Value = _EditorPositionProdRH
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductReturnHeader_Edit
                                @Pk_TrProductReturnHeader, 
 				                @ProductReturnCode,
				                @ProductReturnDate,
				                @ReturnCode,
				                @Fk_Supplier,
				                @Description,
				                @EditorUser,
				                @LastEditorDate,
                                @EditorPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_TrProductReturnHeader = Convert.ToInt64(SqlDr("Result"))
            End While
            SqlDr.Close()

            If _Pk_TrProductReturnHeader = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Fk_TrProductReturnHeader", SqlDbType.BigInt).Value = _Pk_TrProductReturnHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductReturnDetail_Delete @Fk_TrProductReturnHeader"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtDetailProductReturn.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@Fk_TrProductReturnHeader", SqlDbType.BigInt).Value = CLng(_Pk_TrProductReturnHeader)
                SqlCmd.Parameters.Add("@Fk_PurchaseOrderHeader", SqlDbType.BigInt).Value = CLng(_dtDetailProductReturn.Rows(i).Item("Fk_TrPurchaseOrderHeader"))
                SqlCmd.Parameters.Add("@DescriptionDetailPO", SqlDbType.VarChar, 255).Value = _dtDetailProductReturn.Rows(i).Item("DescriptionDetailPO").ToString
                SqlCmd.Parameters.Add("@Fk_TrPurchaseOrderDetail", SqlDbType.BigInt).Value = CLng(_dtDetailProductReturn.Rows(i).Item("Fk_TrPurchaseOrderDetail"))
                SqlCmd.Parameters.Add("@Fk_MsPurchasePart", SqlDbType.BigInt).Value = CLng(_dtDetailProductReturn.Rows(i).Item("Fk_MsPurchasePart"))
                SqlCmd.Parameters.Add("@Quantity", SqlDbType.BigInt).Value = CLng(_dtDetailProductReturn.Rows(i).Item("Quantity"))
                SqlCmd.Parameters.Add("@DescriptionDetail", SqlDbType.VarChar, 255).Value = _dtDetailProductReturn.Rows(i).Item("DescriptionDetail").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "ProductReturnDetail_Insert 
                                    @Fk_TrProductReturnHeader,
		                            @Fk_PurchaseOrderHeader,
		                            @DescriptionDetailPO,
		                            @Fk_TrPurchaseOrderDetail,
		                            @Fk_MsPurchasePart,
		                            @Quantity,
		                            @DescriptionDetail"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next
            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        End Try
    End Function

    Public Function EditDeliveryNote(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc

            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrDeliveryNoteHeader

            'SqlCmd.Parameters.Add("@Fk_Customer", SqlDbType.BigInt).Value = _Fk_CustName_DNH
            SqlCmd.Parameters.Add("@Fk_Destination", SqlDbType.BigInt).Value = _Fk_Destination_DNH
            SqlCmd.Parameters.Add("@Fk_Driver", SqlDbType.BigInt).Value = _Fk_MsDriver_DNH
            SqlCmd.Parameters.Add("@Fk_MsVehicle", SqlDbType.BigInt).Value = _Fk_MsVehicle_DNH
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _Description_DNH
            SqlCmd.Parameters.Add("@Fk_EditorUser", SqlDbType.BigInt).Value = _Fk_EditorUser_DNH
            SqlCmd.Parameters.Add("@EditorPosition", SqlDbType.BigInt).Value = _EditorPosition_DNH
            SqlCmd.Parameters.Add("@LastEditorDate", SqlDbType.DateTime).Value = _LastEditorDate_DNH
            SqlCmd.Parameters.Add("@TripNo_DNH", SqlDbType.BigInt).Value = _TripNo_DNH
            'SqlCmd.Parameters.Add("@Fk_TrDeliverySchedulePlanDetail", SqlDbType.BigInt).Value = _Fk_TrDeliveryPlanDetailTrip_DNH
            SqlCmd.Parameters.Add("@Fk_TrDeliverySchedulePlanDetail", SqlDbType.BigInt).Value = _Fk_TrDeliveryPlanDetailTrip_DNH
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryNoteHeader_Edit 
                                    @Pk,
                                    @Fk_Destination,
                                    @Fk_Driver,
                                    @Fk_MsVehicle,
                                    @Description,
                                    @Fk_EditorUser,
                                    @EditorPosition,
                                    @LastEditorDate,
                                    @TripNo_DNH,
                                    @Fk_TrDeliverySchedulePlanDetail"

            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_TrDeliveryNoteHeader = SqlDr("Result")
            End While
            SqlDr.Close()

            If _Pk_TrDeliveryNoteHeader = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Fk_TrDeliveryNoteHeader", SqlDbType.BigInt).Value = _Pk_TrDeliveryNoteHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryNoteDetail_Delete @Fk_TrDeliveryNoteHeader"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            'For i As Integer = 0 To _dtDetailDN.Rows.Count - 1
            '    SqlCmd = New SqlCommand
            '    SqlCmd.Transaction = SqlTransc
            '    SqlCmd.Parameters.Add("@Fk_TrDeliveryNoteHeader", SqlDbType.BigInt).Value = CLng(_Pk_TrDeliveryNoteHeader)
            '    SqlCmd.Parameters.Add("@Fk_TrSalesOrderHeader", SqlDbType.BigInt).Value = CLng(_dtDetailDN.Rows(i).Item("Fk_TrSalesOrderHeader"))
            '    SqlCmd.Parameters.Add("@Fk_MsItem", SqlDbType.BigInt).Value = CLng(_dtDetailDN.Rows(i).Item("Fk_MsItem"))
            '    SqlCmd.Parameters.Add("@Fk_TrSalesOrderDetail", SqlDbType.BigInt).Value = CLng(_dtDetailDN.Rows(i).Item("Fk_TrSalesOrderDetail"))
            '    SqlCmd.Parameters.Add("@Fk_TrSalesQuotationHeader", SqlDbType.VarChar, 255).Value = CLng(_dtDetailDN.Rows(i).Item("Fk_TrSalesQuotationHeader"))
            '    SqlCmd.Parameters.Add("@Quantity_DN", SqlDbType.Int).Value = CInt(_dtDetailDN.Rows(i).Item("CurrentQuantity"))
            '    SqlCmd.Parameters.Add("@Exchange_Quantity", SqlDbType.Int).Value = CInt(_dtDetailDN.Rows(i).Item("ExchangeQuantity"))
            '    SqlCmd.Parameters.Add("@Remark", SqlDbType.VarChar).Value = _dtDetailDN.Rows(i).Item("Remark")

            '    SqlCmd.CommandType = CommandType.Text
            '    SqlCmd.CommandText = "DeliveryNoteDetail_Insert 
            '                            @Fk_TrDeliveryNoteHeader,
            '                            @Fk_TrSalesOrderHeader,
            '                            @Fk_MsItem,
            '                            @Fk_TrSalesOrderDetail,
            '                            @Fk_TrSalesQuotationHeader,
            '                            @Quantity_DN,
            '                            @Exchange_Quantity,
            '                            @Remark"
            '    SqlCmd.Connection = SqlConn
            '    SqlCmd.ExecuteNonQuery()
            'Next
            For i As Integer = 0 To _dtDetailDN.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@Fk_TrDeliveryNoteHeader", SqlDbType.BigInt).Value = CLng(_Pk_TrDeliveryNoteHeader)
                SqlCmd.Parameters.Add("@Fk_TrDeliveryPlanDetailItem", SqlDbType.BigInt).Value = CLng(_dtDetailDN.Rows(i).Item("Fk_TrDeliveryPlanDetailItem"))
                SqlCmd.Parameters.Add("@Fk_WarehouseStock", SqlDbType.BigInt).Value = CLng(_dtDetailDN.Rows(i).Item("Fk_WarehouseStock"))
                SqlCmd.Parameters.Add("@Exchange_Quantity", SqlDbType.Int).Value = CInt(_dtDetailDN.Rows(i).Item("Exchange_Quantity"))
                SqlCmd.Parameters.Add("@Remark", SqlDbType.VarChar).Value = _dtDetailDN.Rows(i).Item("Remark")

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "DeliveryNoteDetail_Insert 
                                        @Fk_TrDeliveryNoteHeader,
                                        @Fk_TrDeliveryPlanDetailItem,
                                        @Fk_WarehouseStock,
                                        @Exchange_Quantity,
                                        @Remark"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next
            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        End Try
    End Function

    Public Function EdiDeliveryScheduleActual(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.VarChar, 50).Value = _Pk_TrDeliveryScheduleActualHeader
            SqlCmd.Parameters.Add("@Fk_TrDeliveryPlanHeader", SqlDbType.BigInt).Value = _Fk_TrDeliveryPlanHeader_DSAH
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 50).Value = _Description_DSAH
            SqlCmd.Parameters.Add("@Fk_EditorUser", SqlDbType.BigInt).Value = Fk_EditorUser_DSAH
            SqlCmd.Parameters.Add("@LastEditorDate", SqlDbType.DateTime).Value = _LastEditorDate_DSAH
            SqlCmd.Parameters.Add("@EditorPosition", SqlDbType.BigInt).Value = _EditorPosition_DSAH

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryScheduleActual_Edit 
                                    @Pk,
                                    @Fk_TrDeliveryPlanHeader,
                                    @Description,
                                    @Fk_EditorUser,
                                    @LastEditorDate,
                                    @EditorPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_TrDeliveryScheduleActualHeader = Convert.ToInt64(SqlDr("Result"))
            End While
            SqlDr.Close()

            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Fk_TrDeliveryScheduleActualHeader", SqlDbType.BigInt).Value = _Pk_TrDeliveryScheduleActualHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryScheduleActualDetail_Delete @Fk_TrDeliveryScheduleActualHeader"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            'For i As Integer = 0 To _DtDetailDeliveryActualDetailTrip.Rows.Count - 1
            '    SqlCmd = New SqlCommand
            '    SqlCmd.Transaction = SqlTransc
            '    SqlCmd.Parameters.Add("@Fk_TrDeliveryScheduleActualHeader", SqlDbType.BigInt).Value = CLng(_Pk_TrDeliveryScheduleActualHeader)
            '    SqlCmd.Parameters.Add("@Fk_TrSalesOrderHeader", SqlDbType.BigInt).Value = CLng(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Fk_TrSalesOrderHeader"))
            '    SqlCmd.Parameters.Add("@Fk_TrDeliveryNoteHeader", SqlDbType.BigInt).Value = CLng(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Fk_TrDeliveryNoteHeader"))
            '    SqlCmd.Parameters.Add("@Fk_TrDeliverySchedulePlanDetail", SqlDbType.BigInt).Value = _DtDetailDeliveryActualDetailTrip.Rows(i).Item("Fk_TrDeliverySchedulePlanDetail")
            '    SqlCmd.Parameters.Add("@Description_SO", SqlDbType.VarChar, 255).Value = _DtDetailDeliveryActualDetailTrip.Rows(i).Item("Description_SO").ToString
            '    SqlCmd.Parameters.Add("@Fk_MsItem", SqlDbType.BigInt).Value = CLng(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Fk_MsItem"))
            '    SqlCmd.Parameters.Add("@Quantity_Actual", SqlDbType.Int).Value = CInt(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Quantity_Actual"))
            '    SqlCmd.Parameters.Add("@Fk_CustomerFrom", SqlDbType.BigInt).Value = CLng(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Fk_CustomerFrom"))
            '    SqlCmd.Parameters.Add("@Fk_CustomerTo", SqlDbType.BigInt).Value = CLng(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Fk_CustomerTo"))
            '    SqlCmd.Parameters.Add("@Fk_Destination", SqlDbType.BigInt).Value = CLng(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Fk_Destination"))
            '    SqlCmd.Parameters.Add("@Fk_DriverActual", SqlDbType.BigInt).Value = CLng(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Fk_DriverActual"))
            '    SqlCmd.Parameters.Add("@Fk_VehicleActual", SqlDbType.BigInt).Value = CLng(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Fk_VehicleActual"))
            '    SqlCmd.Parameters.Add("@Delivery_Date", SqlDbType.Date).Value = CDate(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Delivery_Date"))
            '    SqlCmd.Parameters.Add("@TripNo_Actual", SqlDbType.BigInt).Value = CLng(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("TripNo_Actual"))
            '    SqlCmd.Parameters.Add("@StartTime_Actual", SqlDbType.VarChar).Value = _DtDetailDeliveryActualDetailTrip.Rows(i).Item("StartTime_Actual").ToString
            '    SqlCmd.Parameters.Add("@FinishTime_Actual", SqlDbType.VarChar).Value = _DtDetailDeliveryActualDetailTrip.Rows(i).Item("FinishTime_Actual").ToString
            '    SqlCmd.Parameters.Add("@KM_Actual", SqlDbType.Int).Value = CInt(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("KM_Actual"))
            '    SqlCmd.Parameters.Add("@Fuel_LiterActual", SqlDbType.Int).Value = CInt(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Fuel_Actual"))
            '    SqlCmd.Parameters.Add("@Fuel_PriceActual", SqlDbType.Decimal).Value = CDec(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Fuel_PriceActual"))
            '    SqlCmd.Parameters.Add("@Price_TripActual", SqlDbType.Decimal).Value = CDec(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Price_TripActual"))
            '    SqlCmd.Parameters.Add("@Price_TollActual", SqlDbType.Decimal).Value = CDec(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Price_TollActual"))
            '    SqlCmd.Parameters.Add("@Price_FeeActual", SqlDbType.Decimal).Value = CDec(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Price_FeeActual"))
            '    SqlCmd.Parameters.Add("@Price_CoolieActual", SqlDbType.Decimal).Value = CDec(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Price_CoolieActual"))
            '    SqlCmd.Parameters.Add("@Price_PJRActual", SqlDbType.Decimal).Value = CDec(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Price_PJRActual"))
            '    SqlCmd.Parameters.Add("@Price_TenureActual", SqlDbType.Decimal).Value = CDec(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Price_TenureActual"))
            '    SqlCmd.Parameters.Add("@Price_WasteActual", SqlDbType.Decimal).Value = CDec(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Price_WasteActual"))
            '    SqlCmd.Parameters.Add("@Price_AssistActual", SqlDbType.Decimal).Value = CDec(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Price_AssistActual"))
            '    SqlCmd.Parameters.Add("@Total_PriceActual", SqlDbType.Decimal).Value = CDec(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Total_PriceActual"))
            '    SqlCmd.Parameters.Add("@DescriptionDetail", SqlDbType.VarChar, 255).Value = _DtDetailDeliveryActualDetailTrip.Rows(i).Item("DescriptionDetail").ToString

            '    SqlCmd.CommandType = CommandType.Text
            '    SqlCmd.CommandText = "DeliveryScheduleActualDetail_Insert 
            '                            @Fk_TrDeliveryScheduleActualHeader,
            '                            @Fk_TrDeliveryNoteHeader,
            '                            @Fk_TrDeliverySchedulePlanDetail,
            '                            @Fk_TrSalesOrderHeader,
            '                            @Description_SO,
            '                            @Fk_MsItem,
            '                            @Quantity_Actual,
            '                            @Fk_CustomerFrom,
            '                            @Fk_CustomerTo,
            '                            @Fk_Destination,
            '                            @Fk_DriverActual,
            '                            @Fk_VehicleActual,
            '                            @Delivery_Date,
            '                            @TripNo_Actual,
            '                            @StartTime_Actual,
            '                            @FinishTime_Actual,
            '                            @KM_Actual,
            '                            @Fuel_LiterActual,
            '                            @Fuel_PriceActual,
            '                            @Price_TripActual,
            '                            @Price_TollActual,
            '                            @Price_FeeActual,
            '                            @Price_CoolieActual,
            '                            @Price_PJRActual,
            '                            @Price_TenureActual,
            '                            @Price_WasteActual,
            '                            @Price_AssistActual,
            '                            @Total_PriceActual,
            '                            @DescriptionDetail"
            '    SqlCmd.Connection = SqlConn
            '    SqlCmd.ExecuteNonQuery()
            'Next
            For i As Integer = 0 To _DtDetailDeliveryActualDetailTrip.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@Fk_TrDeliveryActualHeader", SqlDbType.BigInt).Value = _Pk_TrDeliveryScheduleActualHeader
                SqlCmd.Parameters.Add("@Fk_TrDeliveryNoteHeader", SqlDbType.BigInt).Value = CLng(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Fk_TrDeliveryNoteHeader"))
                SqlCmd.Parameters.Add("@Fk_MsDriver", SqlDbType.BigInt).Value = CLng(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Fk_MsDriver"))
                SqlCmd.Parameters.Add("@Fk_MsVehicle", SqlDbType.BigInt).Value = CLng(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Fk_MsVehicle"))
                SqlCmd.Parameters.Add("@StartDateTime_Actual", SqlDbType.DateTime).Value = CDate(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("StartDateTime_Actual"))
                SqlCmd.Parameters.Add("@FinishDateTime_Actual", SqlDbType.DateTime).Value = CDate(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("FinishDateTime_Actual"))
                SqlCmd.Parameters.Add("@KM_Start", SqlDbType.Int).Value = CInt(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("KM_Start"))
                SqlCmd.Parameters.Add("@KM_Finsih", SqlDbType.Int).Value = CInt(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("KM_Finsih"))
                SqlCmd.Parameters.Add("@Fuel_Actual", SqlDbType.Int).Value = CInt(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Fuel_LiterActual"))
                SqlCmd.Parameters.Add("@Fuel_PriceActual", SqlDbType.Decimal).Value = CDec(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Fuel_PriceActual"))
                SqlCmd.Parameters.Add("@Price_TripActual", SqlDbType.Decimal).Value = CDec(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Price_TripActual"))
                SqlCmd.Parameters.Add("@Price_TollActual", SqlDbType.Decimal).Value = CDec(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Price_TollActual"))
                SqlCmd.Parameters.Add("@Price_FeeActual", SqlDbType.Decimal).Value = CDec(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Price_FeeActual"))
                SqlCmd.Parameters.Add("@Price_CoolieActual", SqlDbType.Decimal).Value = CDec(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Price_CoolieActual"))
                SqlCmd.Parameters.Add("@Price_PJRActual", SqlDbType.Decimal).Value = CDec(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Price_PJRActual"))
                SqlCmd.Parameters.Add("@Price_TenureActual", SqlDbType.Decimal).Value = CDec(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Price_TenureActual"))
                SqlCmd.Parameters.Add("@Price_WasteActual", SqlDbType.Decimal).Value = CDec(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Price_WasteActual"))
                SqlCmd.Parameters.Add("@Price_AssistActual", SqlDbType.Decimal).Value = CDec(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Price_AssistActual"))
                SqlCmd.Parameters.Add("@Total_PriceActual", SqlDbType.Decimal).Value = CDec(_DtDetailDeliveryActualDetailTrip.Rows(i).Item("Total_PriceActual"))
                SqlCmd.Parameters.Add("@Decription_DetailActual", SqlDbType.VarChar, 255).Value = _DtDetailDeliveryActualDetailTrip.Rows(i).Item("Decription_DetailActual").ToString

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "DeliveryScheduleActualDetailTrip_Insert 
                                        @Fk_TrDeliveryActualHeader,
		                                @Fk_TrDeliveryNoteHeader,
		                                @Fk_MsDriver,
		                                @Fk_MsVehicle,
		                                @StartDateTime_Actual,
		                                @FinishDateTime_Actual,
		                                @KM_Start,
		                                @KM_Finsih,
		                                @Fuel_Actual,
		                                @Fuel_PriceActual,
		                                @Price_TripActual,
		                                @Price_TollActual,
		                                @Price_FeeActual,
		                                @Price_CoolieActual,
		                                @Price_PJRActual,
		                                @Price_TenureActual,
		                                @Price_WasteActual,
		                                @Price_AssistActual,
		                                @Total_PriceActual,
		                                @Decription_DetailActual"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            For i As Integer = 0 To _DtDetailDeliveryActualDetailItem.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@Fk_TrDeliveryActualHeader", SqlDbType.BigInt).Value = _Pk_TrDeliveryScheduleActualHeader
                SqlCmd.Parameters.Add("@Fk_TrDeliveryNoteHeader", SqlDbType.BigInt).Value = CLng(_DtDetailDeliveryActualDetailItem.Rows(i).Item("Fk_DeliveryNoteHeader"))
                SqlCmd.Parameters.Add("@Fk_TrDeliveryNoteDetail", SqlDbType.BigInt).Value = CLng(_DtDetailDeliveryActualDetailItem.Rows(i).Item("Fk_DeliveryNoteDetail"))

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "DeliveryScheduleActualDetailItem_Edit 
                                       @Fk_TrDeliveryActualHeader,
                                       @Fk_TrDeliveryNoteHeader,
		                               @Fk_TrDeliveryNoteDetail"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        End Try
    End Function
#End Region

#Region "Approval"
    Public Function ApproveDeliveryNote(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk_TrDeliveryNoteHeader", SqlDbType.BigInt).Value = _Pk_TrDeliveryNoteHeader
            SqlCmd.Parameters.Add("@ApprovalRemarks_DNH", SqlDbType.VarChar, 50).Value = _ApprovalRemarks_DNH
            SqlCmd.Parameters.Add("@Fk_EditorUser_DNH", SqlDbType.BigInt).Value = _Fk_EditorUser_DNH
            SqlCmd.Parameters.Add("@EditorPosition_DNH", SqlDbType.VarChar, -1).Value = _EditorPosition_DNH
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryNote_Approve @Pk_TrDeliveryNoteHeader, @ApprovalRemarks_DNH, @Fk_EditorUser_DNH, @EditorPosition_DNH"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader
            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_TrDeliveryNoteHeader = SqlDr("Result")
            End While
            SqlDr.Close()

            If _Pk_TrDeliveryNoteHeader = 0 Then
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

    Public Function ApproveSalesReturn(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk_TrSalesReturnHeader", SqlDbType.BigInt).Value = _Pk_TrSalesReturnHeader
            SqlCmd.Parameters.Add("@ApprovalRemarks_SalesReturn", SqlDbType.VarChar, 50).Value = _ApprovalRemarks_SalesReturn
            SqlCmd.Parameters.Add("@Fk_EditorUser_SalesReturn", SqlDbType.BigInt).Value = _Fk_EditorUserSRH
            SqlCmd.Parameters.Add("@EditorPosition_SalesReturn", SqlDbType.VarChar, -1).Value = _EditorPositionSRH
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesReturn_Approve @Pk_TrSalesReturnHeader, @ApprovalRemarks_SalesReturn, @Fk_EditorUser_SalesReturn, @EditorPosition_SalesReturn"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader
            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_TrSalesReturnHeader = SqlDr("Result")
            End While
            SqlDr.Close()

            If _Pk_TrSalesReturnHeader = 0 Then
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

    Public Function ApproveProductReturn(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk_TrProductReturnHeader", SqlDbType.BigInt).Value = _Pk_TrProductReturnHeader
            SqlCmd.Parameters.Add("@ApprovalRemarks_ProdReturn", SqlDbType.VarChar, 50).Value = _ApprovalRemarks_ProdReturn
            SqlCmd.Parameters.Add("@EditorUser_ProductReturn", SqlDbType.BigInt).Value = _Fk_EditorUserProdRH
            SqlCmd.Parameters.Add("@EditorPosition_ProductReturn", SqlDbType.VarChar, -1).Value = _EditorPositionProdRH
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductReturn_Approve @Pk_TrProductReturnHeader, @ApprovalRemarks_ProdReturn, @EditorUser_ProductReturn, @EditorPosition_ProductReturn"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader
            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_TrProductReturnHeader = SqlDr("Result")
            End While
            SqlDr.Close()

            If _Pk_TrProductReturnHeader = 0 Then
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

    Public Function PendingDeliveryNote(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk_TrDeliveryNoteHeader", SqlDbType.BigInt).Value = _Pk_TrDeliveryNoteHeader
            SqlCmd.Parameters.Add("@ApprovalRemarks_DNH", SqlDbType.VarChar, 50).Value = _ApprovalRemarks_DNH
            SqlCmd.Parameters.Add("@Fk_EditorUser_DNH", SqlDbType.BigInt).Value = _Fk_EditorUser_DNH
            SqlCmd.Parameters.Add("@EditorPosition_DNH", SqlDbType.VarChar, -1).Value = _EditorPosition_DNH
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryNote_Pending @Pk_TrDeliveryNoteHeader, @ApprovalRemarks_DNH, @Fk_EditorUser_DNH, @EditorPosition_DNH"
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

    Public Function PendingSalesReturn(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk_TrSalesReturnHeader", SqlDbType.BigInt).Value = _Pk_TrSalesReturnHeader
            SqlCmd.Parameters.Add("@ApprovalRemarks_SalesReturn", SqlDbType.VarChar, 50).Value = _ApprovalRemarks_SalesReturn
            SqlCmd.Parameters.Add("@Fk_EditorUser_SalesReturn", SqlDbType.BigInt).Value = _Fk_EditorUserSRH
            SqlCmd.Parameters.Add("@EditorPosition_SalesReturn", SqlDbType.VarChar, -1).Value = _EditorPositionSRH
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesReturn_Pending @Pk_TrSalesReturnHeader, @ApprovalRemarks_SalesReturn, @Fk_EditorUser_SalesReturn, @EditorPosition_SalesReturn"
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

    Public Function PendingProductReturn(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk_TrProductReturnHeader", SqlDbType.BigInt).Value = _Pk_TrProductReturnHeader
            SqlCmd.Parameters.Add("@EditorUser", SqlDbType.BigInt).Value = _Fk_EditorUserProdRH
            SqlCmd.Parameters.Add("@ApprovalRemarks_ProdReturn", SqlDbType.VarChar, 255).Value = _ApprovalRemarks_ProdReturn
            SqlCmd.Parameters.Add("@EditorPosition", SqlDbType.VarChar, -1).Value = _EditorPositionProdRH
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductReturn_Pending @Pk_TrProductReturnHeader, @EditorUser, @ApprovalRemarks_ProdReturn, @EditorPosition"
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

    Public Function RejectDeliveryNote(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk_TrDeliveryNoteHeader", SqlDbType.BigInt).Value = _Pk_TrDeliveryNoteHeader
            SqlCmd.Parameters.Add("@ApprovalRemarks_DNH", SqlDbType.VarChar, 50).Value = _ApprovalRemarks_DNH
            SqlCmd.Parameters.Add("@Fk_EditorUser_DNH", SqlDbType.BigInt).Value = _Fk_EditorUser_DNH
            SqlCmd.Parameters.Add("@EditorPosition_DNH", SqlDbType.VarChar, -1).Value = _EditorPosition_DNH
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryNote_Reject @Pk_TrDeliveryNoteHeader, @ApprovalRemarks_DNH, @Fk_EditorUser_DNH, @EditorPosition_DNH"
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

    Public Function RejectSalesReturn(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk_TrSalesReturnHeader", SqlDbType.BigInt).Value = _Pk_TrSalesReturnHeader
            SqlCmd.Parameters.Add("@ApprovalRemarks_SalesReturn", SqlDbType.VarChar, 50).Value = _ApprovalRemarks_SalesReturn
            SqlCmd.Parameters.Add("@Fk_EditorUser_SalesReturn", SqlDbType.BigInt).Value = _Fk_EditorUserSRH
            SqlCmd.Parameters.Add("@EditorPosition_SalesReturn", SqlDbType.VarChar, -1).Value = _EditorPositionSRH
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesReturn_Reject @Pk_TrSalesReturnHeader, @ApprovalRemarks_SalesReturn, @Fk_EditorUser_SalesReturn, @EditorPosition_SalesReturn"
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

    Public Function ProductReturn_Reject(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk_TrProductReturnHeader", SqlDbType.BigInt).Value = _Pk_TrProductReturnHeader
            SqlCmd.Parameters.Add("@EditorUser", SqlDbType.BigInt).Value = _Fk_EditorUserProdRH
            SqlCmd.Parameters.Add("@EditorPosition", SqlDbType.BigInt).Value = _EditorPositionProdRH
            SqlCmd.Parameters.Add("@ApprovalRemarks_ProdReturn", SqlDbType.VarChar, 255).Value = _ApprovalRemarks_ProdReturn
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductReturn_Reject @Pk_TrProductReturnHeader, @EditorUser, @EditorPosition, @ApprovalRemarks_ProdReturn"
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

    Public Function CloseDeliveryNote(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk_TrDeliveryNoteHeader", SqlDbType.BigInt).Value = _Pk_TrDeliveryNoteHeader
            SqlCmd.Parameters.Add("@DeliveryNote_Close_Desc", SqlDbType.VarChar, -1).Value = _CloseReason_DN
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryNote_Close @Pk_TrDeliveryNoteHeader, @DeliveryNote_Close_Desc"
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

    Public Function CancelDeliveryNote(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk_TrDeliveryNoteHeader", SqlDbType.BigInt).Value = _Pk_TrDeliveryNoteHeader
            SqlCmd.Parameters.Add("@DeliveryNote_Cancel_Desc", SqlDbType.VarChar, -1).Value = _CancelReason_DN
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryNote_Cancel @Pk_TrDeliveryNoteHeader, @DeliveryNote_Cancel_Desc"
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
