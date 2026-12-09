Imports System.Data.SqlClient
Imports System.Configuration
Public Class ClsMasterProduction
    Dim _IBSConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString()

    'Master Production Plan
    Dim _Pk_TrProductionPlan As Int64
    Dim _ProductionPlanCode As String
    Dim _ProductionPlanDate As DateTime
    Dim _Fk_MsPlantPlan As Int64
    Dim _PlantNamePlan As String
    Dim _ProductionPlanType As String
    Dim _ProductionPlanProcess As String
    Dim _Fk_TrSalesOrderPlan As Int64
    Dim _SalesOrderCodePlan As String
    Dim _WorkOrderCodePlan As String
    Dim _Fk_MsCustomerPlan As Int64
    Dim _CustomerNamePlan As String
    Dim _Fk_MsItemPlan As Int64
    Dim _ItemCodePlan As String
    Dim _ItemNamePlan As String
    Dim _Fk_MsMaterialPlan As Int64
    Dim _MaterialCodePlan As String
    Dim _MaterialNamePlan As String
    Dim _MaterialGradePlan As Decimal
    Dim _StockPlan As Integer
    Dim _QuantityPlan As Integer
    Dim _QuantitySO As Integer
    Dim _QuantityRemaining As Integer
    Dim _Fk_UomQuantityPlan As Int64
    Dim _UomQuantityPlan As String
    Dim _Fk_MsToolingPlan As Int64
    Dim _ToolingPlan As String
    Dim _ToolingName As String
    Dim _ToolingGender As String
    Dim _Fk_MsSteamChamberPlan As Int64
    Dim _SteamChamberPlan As String
    Dim _Fk_MsMachinePlan As Int64
    Dim _MachinePlan As String
    Dim _CavityPlan As Integer
    Dim _CycleTimePlan As Integer
    Dim _ProdPlanStartDateTime As DateTime
    Dim _ProdPlanFinishDateTime As DateTime
    Dim _TotalTimePlan As Decimal
    Dim _DeliveryDatePlan As DateTime
    Dim _RemarksPlan As String
    Dim _StatusPlan As String
    Dim _StatusPlanforActual As String
    Dim _PICByPlan As Int64
    Dim _PICDatePlan As DateTime
    Dim _PagePlan As String
    Dim _TypePlan As String
    Dim _DescriptionPlan As String
    Dim _SearchTermPlan As String
    Dim _CurrentPagePlan As Integer
    Dim _ResultPlan As Integer
    Dim _ResultWorkOrder As String
    Dim _OrderTermPlan As String
    Dim _strSearch1Plan As String
    Dim _strSearch2Plan As String
    Dim _strSearch3Plan As String
    Dim _strSearch4Plan As String
    Dim _strSearch5Plan As String
    Dim _strSearch6Plan As String
    Dim _OptimizeStatus As String
    Dim _OptimizeHour As Integer
    Dim _QuantityFromPlanP1 As Integer

    'Master Production Actual xxxx
    Dim _Pk_TrProductionActualHeader As Int64
    Dim _ProductionActualCode As String
    Dim _ProductionActualDate As DateTime
    Dim _Fk_MsPlantActual As Int64
    Dim _PlantNameActual As String
    Dim _ProductionActualType As String
    Dim _ProductionActualProcess As String
    Dim _Fk_TrProductionPlan As Int64
    Dim _WorkOrderCodeActual As String
    Dim _Fk_MsItemActual As Int64
    Dim _ItemCodeActual As String
    Dim _ItemNameActual As String
    Dim _WeightActual As Decimal
    Dim _Fk_MsMaterialActual As Int64
    Dim _MaterialCodeActual As String
    Dim _MaterialNameActual As String
    Dim _MaterialGradeActual As Decimal
    Dim _Fk_MsToolingMaleActual As Int64
    Dim _ToolingMaleActual As String
    Dim _Fk_MsToolingFemaleActual As Int64
    Dim _ToolingFemaleActual As String
    Dim _Fk_MsSteamChamberActual As Int64
    Dim _SteamChamberActual As String
    Dim _Fk_MsMachineActual As Int64
    Dim _MachineActual As String
    Dim _CavityActual As Integer
    Dim _CycleTimeActual As Integer
    Dim _DurationStartDateTime As DateTime
    Dim _DurationFinishDateTime As DateTime
    Dim _TotalTimeActual As Decimal
    Dim _ProdResultCounterStart As Integer
    Dim _ProdResultCounterFinish As Integer
    Dim _ProdResultNG As Integer
    Dim _ProdResultFG As Integer
    Dim _RemarksActual As String
    Dim _StatusActual As String
    Dim _PICByActual As Int64
    Dim _PICDateActual As DateTime
    Dim _PageActual As String
    Dim _TypeActual As String
    Dim _DescriptionActual As String
    Dim _SearchTermActual As String
    Dim _CurrentPageActual As Integer
    Dim _ResultActual As Integer
    Dim _OrderTermActual As String
    Dim _strSearch1Actual As String
    Dim _strSearch2Actual As String
    Dim _strSearch3Actual As String
    Dim _strSearch4Actual As String
    Dim _strSearch5Actual As String
    Dim _strSearch6Actual As String

    'SO PPIC

    Dim _Pk_TrSalesOrderPPIC As String
    Dim _SOCodePPIC As String
    Dim _Fk_MsCustomerPPIC As Int64
    Dim _CustomerNamePPIC As String
    Dim _Fk_MsItemPPIC As Int64
    Dim _ItemCodePPIC As String
    Dim _ItemNamePPIC As String
    Dim _StockP1PPIC As Integer
    Dim _StockP2PPIC As Integer
    Dim _QuantityPPIC As Integer
    Dim _Fk_UomQuantityPPIC As Int64
    Dim _UomQuantityPPIC As String
    Dim _Pk_MsToolingPPIC As Int64
    Dim _ToolingNamePPIC As String
    Dim _ToolingGenderPPIC As String
    Dim _CavityPPIC As Integer
    Dim _DeliveryDatePPIC As DateTime


#Region "Property"
    Public Property Pk_TrProductionPlan As Int64
        Get
            Pk_TrProductionPlan = _Pk_TrProductionPlan
        End Get
        Set(ByVal value As Int64)
            _Pk_TrProductionPlan = value
        End Set
    End Property
    Public Property ProductionPlanCode As String
        Get
            ProductionPlanCode = _ProductionPlanCode
        End Get
        Set(ByVal value As String)
            _ProductionPlanCode = value
        End Set
    End Property
    Public Property ProductionPlanDate As DateTime
        Get
            ProductionPlanDate = _ProductionPlanDate
        End Get
        Set(ByVal value As DateTime)
            _ProductionPlanDate = value
        End Set
    End Property
    Public Property Fk_MsPlantPlan As Int64
        Get
            Fk_MsPlantPlan = _Fk_MsPlantPlan
        End Get
        Set(ByVal value As Int64)
            _Fk_MsPlantPlan = value
        End Set
    End Property
    Public Property PlantNamePlan As String
        Get
            PlantNamePlan = _PlantNamePlan
        End Get
        Set(ByVal value As String)
            _PlantNamePlan = value
        End Set
    End Property
    Public Property ProductionPlanType As String
        Get
            ProductionPlanType = _ProductionPlanType
        End Get
        Set(ByVal value As String)
            _ProductionPlanType = value
        End Set
    End Property
    Public Property ProductionPlanProcess As String
        Get
            ProductionPlanProcess = _ProductionPlanProcess
        End Get
        Set(ByVal value As String)
            _ProductionPlanProcess = value
        End Set
    End Property
    Public Property Fk_TrSalesOrderPlan As Int64
        Get
            Fk_TrSalesOrderPlan = _Fk_TrSalesOrderPlan
        End Get
        Set(ByVal value As Int64)
            _Fk_TrSalesOrderPlan = value
        End Set
    End Property
    Public Property SalesOrderCodePlan As String
        Get
            SalesOrderCodePlan = _SalesOrderCodePlan
        End Get
        Set(ByVal value As String)
            _SalesOrderCodePlan = value
        End Set
    End Property
    Public Property WorkOrderCodePlan As String
        Get
            WorkOrderCodePlan = _WorkOrderCodePlan
        End Get
        Set(ByVal value As String)
            _WorkOrderCodePlan = value
        End Set
    End Property
    Public Property Fk_MsCustomerPlan As Int64
        Get
            Fk_MsCustomerPlan = _Fk_MsCustomerPlan
        End Get
        Set(ByVal value As Int64)
            _Fk_MsCustomerPlan = value
        End Set
    End Property
    Public Property CustomerNamePlan As String
        Get
            CustomerNamePlan = _CustomerNamePlan
        End Get
        Set(ByVal value As String)
            _CustomerNamePlan = value
        End Set
    End Property
    Public Property Fk_MsItemPlan As Int64
        Get
            Fk_MsItemPlan = _Fk_MsItemPlan
        End Get
        Set(ByVal value As Int64)
            _Fk_MsItemPlan = value
        End Set
    End Property
    Public Property ItemCodePlan As String
        Get
            ItemCodePlan = _ItemCodePlan
        End Get
        Set(ByVal value As String)
            _ItemCodePlan = value
        End Set
    End Property
    Public Property ItemNamePlan As String
        Get
            ItemNamePlan = _ItemNamePlan
        End Get
        Set(ByVal value As String)
            _ItemNamePlan = value
        End Set
    End Property
    Public Property Fk_MsMaterialPlan As Int64
        Get
            Fk_MsMaterialPlan = _Fk_MsMaterialPlan
        End Get
        Set(ByVal value As Int64)
            _Fk_MsMaterialPlan = value
        End Set
    End Property
    Public Property MaterialCodePlan As String
        Get
            MaterialCodePlan = _MaterialCodePlan
        End Get
        Set(ByVal value As String)
            _MaterialCodePlan = value
        End Set
    End Property
    Public Property MaterialNamePlan As String
        Get
            MaterialNamePlan = _MaterialNamePlan
        End Get
        Set(ByVal value As String)
            _MaterialNamePlan = value
        End Set
    End Property
    Public Property MaterialGradePlan As Decimal
        Get
            MaterialGradePlan = _MaterialGradePlan
        End Get
        Set(ByVal value As Decimal)
            _MaterialGradePlan = value
        End Set
    End Property
    Public Property StockPlan As Integer
        Get
            StockPlan = _StockPlan
        End Get
        Set(ByVal value As Integer)
            _StockPlan = value
        End Set
    End Property
    Public Property QuantityPlan As Integer
        Get
            QuantityPlan = _QuantityPlan
        End Get
        Set(ByVal value As Integer)
            _QuantityPlan = value
        End Set
    End Property
    Public Property QuantitySO As Integer
        Get
            QuantitySO = _QuantitySO
        End Get
        Set(ByVal value As Integer)
            _QuantitySO = value
        End Set
    End Property
    Public Property QuantityRemaining As Integer
        Get
            QuantityRemaining = _QuantityRemaining
        End Get
        Set(ByVal value As Integer)
            _QuantityRemaining = value
        End Set
    End Property
    Public Property Fk_UomQuantityPlan As Int64
        Get
            Fk_UomQuantityPlan = _Fk_UomQuantityPlan
        End Get
        Set(ByVal value As Int64)
            _Fk_UomQuantityPlan = value
        End Set
    End Property
    Public Property UomQuantityPlan As String
        Get
            UomQuantityPlan = _UomQuantityPlan
        End Get
        Set(ByVal value As String)
            _UomQuantityPlan = value
        End Set
    End Property
    Public Property Fk_MsToolingPlan As Int64
        Get
            Fk_MsToolingPlan = _Fk_MsToolingPlan
        End Get
        Set(ByVal value As Int64)
            _Fk_MsToolingPlan = value
        End Set
    End Property
    Public Property ToolingPlan As String
        Get
            ToolingPlan = _ToolingPlan
        End Get
        Set(ByVal value As String)
            _ToolingPlan = value
        End Set
    End Property
    Public Property ToolingName As String
        Get
            ToolingName = _ToolingName
        End Get
        Set(ByVal value As String)
            _ToolingName = value
        End Set
    End Property
    Public Property ToolingGender As String
        Get
            ToolingGender = _ToolingGender
        End Get
        Set(ByVal value As String)
            _ToolingGender = value
        End Set
    End Property
    Public Property Fk_MsSteamChamberPlan As Int64
        Get
            Fk_MsSteamChamberPlan = _Fk_MsSteamChamberPlan
        End Get
        Set(ByVal value As Int64)
            _Fk_MsSteamChamberPlan = value
        End Set
    End Property
    Public Property SteamChamberPlan As String
        Get
            SteamChamberPlan = _SteamChamberPlan
        End Get
        Set(ByVal value As String)
            _SteamChamberPlan = value
        End Set
    End Property
    Public Property Fk_MsMachinePlan As Int64
        Get
            Fk_MsMachinePlan = _Fk_MsMachinePlan
        End Get
        Set(ByVal value As Int64)
            _Fk_MsMachinePlan = value
        End Set
    End Property
    Public Property MachinePlan As String
        Get
            MachinePlan = _MachinePlan
        End Get
        Set(ByVal value As String)
            _MachinePlan = value
        End Set
    End Property
    Public Property CavityPlan As Integer
        Get
            CavityPlan = _CavityPlan
        End Get
        Set(ByVal value As Integer)
            _CavityPlan = value
        End Set
    End Property
    Public Property CycleTimePlan As Integer
        Get
            CycleTimePlan = _CycleTimePlan
        End Get
        Set(ByVal value As Integer)
            _CycleTimePlan = value
        End Set
    End Property
    Public Property ProdPlanStartDateTime As DateTime
        Get
            ProdPlanStartDateTime = _ProdPlanStartDateTime
        End Get
        Set(ByVal value As DateTime)
            _ProdPlanStartDateTime = value
        End Set
    End Property
    Public Property ProdPlanFinishDateTime As DateTime
        Get
            ProdPlanFinishDateTime = _ProdPlanFinishDateTime
        End Get
        Set(ByVal value As DateTime)
            _ProdPlanFinishDateTime = value
        End Set
    End Property
    Public Property TotalTimePlan As Decimal
        Get
            TotalTimePlan = _TotalTimePlan
        End Get
        Set(ByVal value As Decimal)
            _TotalTimePlan = value
        End Set
    End Property
    Public Property DeliveryDatePlan As DateTime
        Get
            DeliveryDatePlan = _DeliveryDatePlan
        End Get
        Set(ByVal value As DateTime)
            _DeliveryDatePlan = value
        End Set
    End Property
    Public Property RemarksPlan As String
        Get
            RemarksPlan = _RemarksPlan
        End Get
        Set(ByVal value As String)
            _RemarksPlan = value
        End Set
    End Property
    Public Property StatusPlan As String
        Get
            StatusPlan = _StatusPlan
        End Get
        Set(ByVal value As String)
            _StatusPlan = value
        End Set
    End Property
    Public Property StatusPlanforActual As String
        Get
            StatusPlanforActual = _StatusPlanforActual
        End Get
        Set(ByVal value As String)
            _StatusPlanforActual = value
        End Set
    End Property
    Public Property PICByPlan As Int64
        Get
            PICByPlan = _PICByPlan
        End Get
        Set(ByVal value As Int64)
            _PICByPlan = value
        End Set
    End Property
    Public Property PICDatePlan As DateTime
        Get
            PICDatePlan = _PICDatePlan
        End Get
        Set(ByVal value As DateTime)
            _PICDatePlan = value
        End Set
    End Property
    Public Property PagePlan As String
        Get
            PagePlan = _PagePlan
        End Get
        Set(ByVal value As String)
            _PagePlan = value
        End Set
    End Property
    Public Property TypePlan As String
        Get
            TypePlan = _TypePlan
        End Get
        Set(ByVal value As String)
            _TypePlan = value
        End Set
    End Property
    Public Property DescriptionPlan As String
        Get
            DescriptionPlan = _DescriptionPlan
        End Get
        Set(ByVal value As String)
            _DescriptionPlan = value
        End Set
    End Property
    Public Property SearchTermPlan As String
        Get
            SearchTermPlan = _SearchTermPlan
        End Get
        Set(ByVal value As String)
            _SearchTermPlan = value
        End Set
    End Property
    Public Property CurrentPagePlan As Integer
        Get
            CurrentPagePlan = _CurrentPagePlan
        End Get
        Set(ByVal value As Integer)
            _CurrentPagePlan = value
        End Set
    End Property
    Public Property ResultPlan As Integer
        Get
            ResultPlan = _ResultPlan
        End Get
        Set(ByVal value As Integer)
            _ResultPlan = value
        End Set
    End Property
    Public Property ResultWorkOrder As String
        Get
            ResultWorkOrder = _ResultWorkOrder
        End Get
        Set(ByVal value As String)
            _ResultWorkOrder = value
        End Set
    End Property
    Public Property OrderTermPlan As String
        Get
            OrderTermPlan = _OrderTermPlan
        End Get
        Set(ByVal value As String)
            _OrderTermPlan = value
        End Set
    End Property
    Public Property strSearch1Plan As String
        Get
            strSearch1Plan = _strSearch1Plan
        End Get
        Set(ByVal value As String)
            _strSearch1Plan = value
        End Set
    End Property
    Public Property strSearch2Plan As String
        Get
            strSearch2Plan = _strSearch2Plan
        End Get
        Set(ByVal value As String)
            _strSearch2Plan = value
        End Set
    End Property
    Public Property strSearch3Plan As String
        Get
            strSearch3Plan = _strSearch3Plan
        End Get
        Set(ByVal value As String)
            _strSearch3Plan = value
        End Set
    End Property
    Public Property strSearch4Plan As String
        Get
            strSearch4Plan = _strSearch4Plan
        End Get
        Set(ByVal value As String)
            _strSearch4Plan = value
        End Set
    End Property
    Public Property strSearch5Plan As String
        Get
            strSearch5Plan = _strSearch5Plan
        End Get
        Set(ByVal value As String)
            _strSearch5Plan = value
        End Set
    End Property
    Public Property strSearch6Plan As String
        Get
            strSearch6Plan = _strSearch6Plan
        End Get
        Set(ByVal value As String)
            _strSearch6Plan = value
        End Set
    End Property
    Public Property OptimizeStatus As String
        Get
            OptimizeStatus = _OptimizeStatus
        End Get
        Set(ByVal value As String)
            _OptimizeStatus = value
        End Set
    End Property
    Public Property OptimizeHour As Integer
        Get
            OptimizeHour = _OptimizeHour
        End Get
        Set(ByVal value As Integer)
            _OptimizeHour = value
        End Set
    End Property
    Public Property QuantityFromPlanP1 As Integer
        Get
            QuantityFromPlanP1 = _QuantityFromPlanP1
        End Get
        Set(ByVal value As Integer)
            _QuantityFromPlanP1 = value
        End Set
    End Property


    'Master Production Actual
    Public Property Pk_TrProductionActualHeader As Int64
        Get
            Pk_TrProductionActualHeader = _Pk_TrProductionActualHeader
        End Get
        Set(ByVal value As Int64)
            _Pk_TrProductionActualHeader = value
        End Set
    End Property
    Public Property ProductionActualCode As String
        Get
            ProductionActualCode = _ProductionActualCode
        End Get
        Set(ByVal value As String)
            _ProductionActualCode = value
        End Set
    End Property
    Public Property ProductionActualDate As DateTime
        Get
            ProductionActualDate = _ProductionActualDate
        End Get
        Set(ByVal value As DateTime)
            _ProductionActualDate = value
        End Set
    End Property
    Public Property Fk_MsPlantActual As Int64
        Get
            Fk_MsPlantActual = _Fk_MsPlantActual
        End Get
        Set(ByVal value As Int64)
            _Fk_MsPlantActual = value
        End Set
    End Property
    Public Property PlantNameActual As String
        Get
            PlantNameActual = _PlantNameActual
        End Get
        Set(ByVal value As String)
            _PlantNameActual = value
        End Set
    End Property
    Public Property ProductionActualType As String
        Get
            ProductionActualType = _ProductionActualType
        End Get
        Set(ByVal value As String)
            _ProductionActualType = value
        End Set
    End Property
    Public Property ProductionActualProcess As String
        Get
            ProductionActualProcess = _ProductionActualProcess
        End Get
        Set(ByVal value As String)
            _ProductionActualProcess = value
        End Set
    End Property
    Public Property Fk_TrProductionPlan As Int64
        Get
            Fk_TrProductionPlan = _Fk_TrProductionPlan
        End Get
        Set(ByVal value As Int64)
            _Fk_TrProductionPlan = value
        End Set
    End Property
    Public Property WorkOrderCodeActual As String
        Get
            WorkOrderCodeActual = _WorkOrderCodeActual
        End Get
        Set(ByVal value As String)
            _WorkOrderCodeActual = value
        End Set
    End Property
    Public Property Fk_MsItemActual As Int64
        Get
            Fk_MsItemActual = _Fk_MsItemActual
        End Get
        Set(ByVal value As Int64)
            _Fk_MsItemActual = value
        End Set
    End Property
    Public Property ItemCodeActual As String
        Get
            ItemCodeActual = _ItemCodeActual
        End Get
        Set(ByVal value As String)
            _ItemCodeActual = value
        End Set
    End Property
    Public Property ItemNameActual As String
        Get
            ItemNameActual = _ItemNameActual
        End Get
        Set(ByVal value As String)
            _ItemNameActual = value
        End Set
    End Property
    Public Property WeightActual As String
        Get
            WeightActual = _WeightActual
        End Get
        Set(ByVal value As String)
            _WeightActual = value
        End Set
    End Property
    Public Property Fk_MsMaterialActual As Int64
        Get
            Fk_MsMaterialActual = _Fk_MsMaterialActual
        End Get
        Set(ByVal value As Int64)
            _Fk_MsMaterialActual = value
        End Set
    End Property
    Public Property MaterialCodeActual As String
        Get
            MaterialCodeActual = _MaterialCodeActual
        End Get
        Set(ByVal value As String)
            _MaterialCodeActual = value
        End Set
    End Property
    Public Property MaterialNameActual As String
        Get
            MaterialNameActual = _MaterialNameActual
        End Get
        Set(ByVal value As String)
            _MaterialNameActual = value
        End Set
    End Property
    Public Property MaterialGradeActual As Decimal
        Get
            MaterialGradeActual = _MaterialGradeActual
        End Get
        Set(ByVal value As Decimal)
            _MaterialGradeActual = value
        End Set
    End Property
    Public Property Fk_MsToolingMaleActual As Int64
        Get
            Fk_MsToolingMaleActual = _Fk_MsToolingMaleActual
        End Get
        Set(ByVal value As Int64)
            _Fk_MsToolingMaleActual = value
        End Set
    End Property
    Public Property ToolingMaleActual As String
        Get
            ToolingMaleActual = _ToolingMaleActual
        End Get
        Set(ByVal value As String)
            _ToolingMaleActual = value
        End Set
    End Property
    Public Property Fk_MsToolingFemaleActual As Int64
        Get
            Fk_MsToolingFemaleActual = _Fk_MsToolingFemaleActual
        End Get
        Set(ByVal value As Int64)
            _Fk_MsToolingFemaleActual = value
        End Set
    End Property
    Public Property ToolingFemaleActual As String
        Get
            ToolingFemaleActual = _ToolingFemaleActual
        End Get
        Set(ByVal value As String)
            _ToolingFemaleActual = value
        End Set
    End Property
    Public Property Fk_MsSteamChamberActual As Int64
        Get
            Fk_MsSteamChamberActual = _Fk_MsSteamChamberActual
        End Get
        Set(ByVal value As Int64)
            _Fk_MsSteamChamberActual = value
        End Set
    End Property
    Public Property SteamChamberActual As String
        Get
            SteamChamberActual = _SteamChamberActual
        End Get
        Set(ByVal value As String)
            _SteamChamberActual = value
        End Set
    End Property
    Public Property Fk_MsMachineActual As Int64
        Get
            Fk_MsMachineActual = _Fk_MsMachineActual
        End Get
        Set(ByVal value As Int64)
            _Fk_MsMachineActual = value
        End Set
    End Property
    Public Property MachineActual As String
        Get
            MachineActual = _MachineActual
        End Get
        Set(ByVal value As String)
            _MachineActual = value
        End Set
    End Property
    Public Property CavityActual As Integer
        Get
            CavityActual = _CavityActual
        End Get
        Set(ByVal value As Integer)
            _CavityActual = value
        End Set
    End Property
    Public Property CycleTimeActual As Integer
        Get
            CycleTimeActual = _CycleTimeActual
        End Get
        Set(ByVal value As Integer)
            _CycleTimeActual = value
        End Set
    End Property
    Public Property DurationStartDateTime As DateTime
        Get
            DurationStartDateTime = _DurationStartDateTime
        End Get
        Set(ByVal value As DateTime)
            _DurationStartDateTime = value
        End Set
    End Property
    Public Property DurationFinishDateTime As DateTime
        Get
            DurationFinishDateTime = _DurationFinishDateTime
        End Get
        Set(ByVal value As DateTime)
            _DurationFinishDateTime = value
        End Set
    End Property
    Public Property TotalTimeActual As Decimal
        Get
            TotalTimeActual = _TotalTimeActual
        End Get
        Set(ByVal value As Decimal)
            _TotalTimeActual = value
        End Set
    End Property
    Public Property ProdResultCounterStart As Integer
        Get
            ProdResultCounterStart = _ProdResultCounterStart
        End Get
        Set(ByVal value As Integer)
            _ProdResultCounterStart = value
        End Set
    End Property
    Public Property ProdResultCounterFinish As Integer
        Get
            ProdResultCounterFinish = _ProdResultCounterFinish
        End Get
        Set(ByVal value As Integer)
            _ProdResultCounterFinish = value
        End Set
    End Property
    Public Property ProdResultNG As Integer
        Get
            ProdResultNG = _ProdResultNG
        End Get
        Set(ByVal value As Integer)
            _ProdResultNG = value
        End Set
    End Property
    Public Property ProdResultFG As Integer
        Get
            ProdResultFG = _ProdResultFG
        End Get
        Set(ByVal value As Integer)
            _ProdResultFG = value
        End Set
    End Property
    Public Property RemarksActual As String
        Get
            RemarksActual = _RemarksActual
        End Get
        Set(ByVal value As String)
            _RemarksActual = value
        End Set
    End Property
    Public Property StatusActual As String
        Get
            StatusActual = _StatusActual
        End Get
        Set(ByVal value As String)
            _StatusActual = value
        End Set
    End Property
    Public Property PICByActual As Int64
        Get
            PICByActual = _PICByActual
        End Get
        Set(ByVal value As Int64)
            _PICByActual = value
        End Set
    End Property
    Public Property PICDateActual As DateTime
        Get
            PICDateActual = _PICDateActual
        End Get
        Set(ByVal value As DateTime)
            _PICDateActual = value
        End Set
    End Property
    Public Property PageActual As String
        Get
            PageActual = _PageActual
        End Get
        Set(ByVal value As String)
            _PageActual = value
        End Set
    End Property
    Public Property TypeActual As String
        Get
            TypeActual = _TypeActual
        End Get
        Set(ByVal value As String)
            _TypeActual = value
        End Set
    End Property
    Public Property DescriptionActual As String
        Get
            DescriptionActual = _DescriptionActual
        End Get
        Set(ByVal value As String)
            _DescriptionActual = value
        End Set
    End Property
    Public Property SearchTermActual As String
        Get
            SearchTermActual = _SearchTermActual
        End Get
        Set(ByVal value As String)
            _SearchTermActual = value
        End Set
    End Property
    Public Property CurrentPageActual As Integer
        Get
            CurrentPageActual = _CurrentPageActual
        End Get
        Set(ByVal value As Integer)
            _CurrentPageActual = value
        End Set
    End Property
    Public Property ResultActual As String
        Get
            ResultActual = _ResultActual
        End Get
        Set(ByVal value As String)
            _ResultActual = value
        End Set
    End Property
    Public Property OrderTermActual As String
        Get
            OrderTermActual = _OrderTermActual
        End Get
        Set(ByVal value As String)
            _OrderTermActual = value
        End Set
    End Property
    Public Property strSearch1Actual As String
        Get
            strSearch1Actual = _strSearch1Actual
        End Get
        Set(ByVal value As String)
            _strSearch1Actual = value
        End Set
    End Property
    Public Property strSearch2Actual As String
        Get
            strSearch2Actual = _strSearch2Actual
        End Get
        Set(ByVal value As String)
            _strSearch2Actual = value
        End Set
    End Property
    Public Property strSearch3Actual As String
        Get
            strSearch3Actual = _strSearch3Actual
        End Get
        Set(ByVal value As String)
            _strSearch3Actual = value
        End Set
    End Property
    Public Property strSearch4Actual As String
        Get
            strSearch4Actual = _strSearch4Actual
        End Get
        Set(ByVal value As String)
            _strSearch4Actual = value
        End Set
    End Property
    Public Property strSearch5Actual As String
        Get
            strSearch5Actual = _strSearch5Actual
        End Get
        Set(ByVal value As String)
            _strSearch5Actual = value
        End Set
    End Property
    Public Property strSearch6Actual As String
        Get
            strSearch6Actual = _strSearch6Actual
        End Get
        Set(ByVal value As String)
            _strSearch6Actual = value
        End Set
    End Property

    'SO PPIC
    Public Property Pk_TrSalesOrderPPIC As Int64
        Get
            Pk_TrSalesOrderPPIC = _Pk_TrSalesOrderPPIC
        End Get
        Set(ByVal value As Int64)
            _Pk_TrSalesOrderPPIC = value
        End Set
    End Property
    Public Property SOCodePPIC As String
        Get
            SOCodePPIC = _SOCodePPIC
        End Get
        Set(ByVal value As String)
            _SOCodePPIC = value
        End Set
    End Property
    Public Property Fk_MsCustomerPPIC As Int64
        Get
            Fk_MsCustomerPPIC = _Fk_MsCustomerPPIC
        End Get
        Set(ByVal value As Int64)
            _Fk_MsCustomerPPIC = value
        End Set
    End Property
    Public Property CustomerNamePPIC As String
        Get
            CustomerNamePPIC = _CustomerNamePPIC
        End Get
        Set(ByVal value As String)
            _CustomerNamePPIC = value
        End Set
    End Property
    Public Property Fk_MsItemPPIC As Int64
        Get
            Fk_MsItemPPIC = _Fk_MsItemPPIC
        End Get
        Set(ByVal value As Int64)
            _Fk_MsItemPPIC = value
        End Set
    End Property
    Public Property ItemCodePPIC As String
        Get
            ItemCodePPIC = _ItemCodePPIC
        End Get
        Set(ByVal value As String)
            _ItemCodePPIC = value
        End Set
    End Property
    Public Property ItemNamePPIC As String
        Get
            ItemNamePPIC = _ItemNamePPIC
        End Get
        Set(ByVal value As String)
            _ItemNamePPIC = value
        End Set
    End Property

    Public Property StockP1PPIC As Integer
        Get
            StockP1PPIC = _StockP1PPIC
        End Get
        Set(ByVal value As Integer)
            _StockP1PPIC = value
        End Set
    End Property
    Public Property StockP2PPIC As Integer
        Get
            StockP2PPIC = _StockP2PPIC
        End Get
        Set(ByVal value As Integer)
            _StockP2PPIC = value
        End Set
    End Property
    Public Property QuantityPPIC As Integer
        Get
            QuantityPPIC = _QuantityPPIC
        End Get
        Set(ByVal value As Integer)
            _QuantityPPIC = value
        End Set
    End Property
    Public Property Fk_UomQuantityPPIC As Int64
        Get
            Fk_UomQuantityPPIC = _Fk_UomQuantityPPIC
        End Get
        Set(ByVal value As Int64)
            _Fk_UomQuantityPPIC = value
        End Set
    End Property
    Public Property UomQuantityPPIC As String
        Get
            UomQuantityPPIC = _UomQuantityPPIC
        End Get
        Set(ByVal value As String)
            _UomQuantityPPIC = value
        End Set
    End Property
    Public Property Pk_MsToolingPPIC As Int64
        Get
            Pk_MsToolingPPIC = _Pk_MsToolingPPIC
        End Get
        Set(ByVal value As Int64)
            _Pk_MsToolingPPIC = value
        End Set
    End Property
    Public Property ToolingNamePPIC As String
        Get
            ToolingNamePPIC = _ToolingNamePPIC
        End Get
        Set(ByVal value As String)
            _ToolingNamePPIC = value
        End Set
    End Property
    Public Property ToolingGenderPPIC As String
        Get
            ToolingGenderPPIC = _ToolingGenderPPIC
        End Get
        Set(ByVal value As String)
            _ToolingGenderPPIC = value
        End Set
    End Property
    Public Property CavityPPIC As Integer
        Get
            CavityPPIC = _CavityPPIC
        End Get
        Set(ByVal value As Integer)
            _CavityPPIC = value
        End Set
    End Property
    Public Property DeliveryDatePPIC As DateTime
        Get
            DeliveryDatePPIC = _DeliveryDatePPIC
        End Get
        Set(ByVal value As DateTime)
            _DeliveryDatePPIC = value
        End Set
    End Property
#End Region

#Region "Check Conflcted"
    Public Function CheckConflicted(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ProdPlanStartDateTime", SqlDbType.DateTime).Value = _ProdPlanStartDateTime
            SqlCmd.Parameters.Add("@ProdPlanFinishDateTime", SqlDbType.DateTime).Value = _ProdPlanFinishDateTime
            SqlCmd.Parameters.Add("@Process", SqlDbType.VarChar, 10).Value = _ProductionPlanProcess
            SqlCmd.Parameters.Add("@Machine", SqlDbType.BigInt).Value = _Fk_MsMachinePlan
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductionPlan_CheckConflicted @ProdPlanStartDateTime, @ProdPlanFinishDateTime,@Process, @Machine"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultPlan = SqlDr("Result")
                _Pk_TrProductionPlan = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CheckOptimize(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByPlan
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductionPlan_CheckOptimize @PIC"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultPlan = SqlDr("Result")
                _Pk_TrProductionPlan = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CheckConflictedActual(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@DurationStartDateTime", SqlDbType.DateTime).Value = _DurationStartDateTime
            SqlCmd.Parameters.Add("@DurationFinishDateTime", SqlDbType.DateTime).Value = _DurationFinishDateTime
            SqlCmd.Parameters.Add("@Process", SqlDbType.VarChar, 10).Value = _ProductionActualProcess
            SqlCmd.Parameters.Add("@Machine", SqlDbType.BigInt).Value = _Fk_MsMachineActual
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductionActual_CheckConflicted @DurationStartDateTime, @DurationFinishDateTime,@Process, @Machine"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultActual = SqlDr("Result")
                _Pk_TrProductionPlan = SqlDr("Result")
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
    Public Function CreateAccessTrailProductionPlan(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByPlan
            SqlCmd.Parameters.Add("@PICDate ", SqlDbType.DateTime).Value = _PICDatePlan
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PagePlan
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionPlan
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
    Public Function CreateActionTrailProductionPlan(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PagePlan
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypePlan
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByPlan
            SqlCmd.Parameters.Add("@PICDate ", SqlDbType.DateTime).Value = _PICDatePlan
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionPlan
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
    Public Function CreateActionTrailWorkOrder(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PagePlan
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypePlan
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByPlan
            SqlCmd.Parameters.Add("@PICDate ", SqlDbType.DateTime).Value = _PICDatePlan
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionPlan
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
    Public Function CreateAccessTrailProductionActual(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByActual
            SqlCmd.Parameters.Add("@PICDate ", SqlDbType.DateTime).Value = _PICDateActual
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageActual
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionActual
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
    Public Function CreateActionTrailProductionActual(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageActual
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeActual
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByActual
            SqlCmd.Parameters.Add("@PICDate ", SqlDbType.DateTime).Value = _PICDateActual
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionActual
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
    'Production Plan

    Public Function RetrieveProductionPlanSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()

            If IsNothing(_strSearch2Plan) Then
                _strSearch2Plan = ""
            End If

            SqlCmd.Parameters.Add("@SalesOrderCode", SqlDbType.VarChar, 20).Value = _strSearch1Plan
            SqlCmd.Parameters.Add("@StartDate", SqlDbType.VarChar, 20).Value = _strSearch3Plan
            SqlCmd.Parameters.Add("@EndDate", SqlDbType.VarChar, 20).Value = _strSearch4Plan
            SqlCmd.Parameters.Add("@MachineCode", SqlDbType.VarChar, 20).Value = _strSearch5Plan
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePlan
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPlan
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "ProductionPlan_RetrieveBySearch @SalesOrderCode,@MachineCode,@StartDate,@EndDate, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveProductionPlan(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPlan
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePlan
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPlan
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductionPlan_RetrieveAll  @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveProductionPlanByPk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrProductionPlan
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductionPlan_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("ProductionPlanCode")) Then _ProductionPlanCode = dr("ProductionPlanCode")
                If Not IsDBNull(dr("ProductionPlanDate")) Then _ProductionPlanDate = dr("ProductionPlanDate")
                If Not IsDBNull(dr("Fk_MsPlant")) Then _Fk_MsPlantPlan = dr("Fk_MsPlant")
                If Not IsDBNull(dr("BranchName")) Then _PlantNamePlan = dr("BranchName")
                If Not IsDBNull(dr("ProductionPlanType")) Then _ProductionPlanType = dr("ProductionPlanType")
                If Not IsDBNull(dr("ProductionPlanProcess")) Then _ProductionPlanProcess = dr("ProductionPlanProcess")
                If Not IsDBNull(dr("Fk_TrSalesOrder")) Then _Fk_TrSalesOrderPlan = dr("Fk_TrSalesOrder")
                If Not IsDBNull(dr("SalesOrderCode")) Then _SalesOrderCodePlan = dr("SalesOrderCode")
                If Not IsDBNull(dr("WorkOrderCode")) Then _WorkOrderCodePlan = dr("WorkOrderCode")
                If Not IsDBNull(dr("fk_MsCustomer")) Then _Fk_MsCustomerPlan = dr("fk_MsCustomer")
                If Not IsDBNull(dr("CustName")) Then _CustomerNamePlan = dr("CustName")
                If Not IsDBNull(dr("Fk_Msitem")) Then _Fk_MsItemPlan = dr("Fk_Msitem")
                If Not IsDBNull(dr("ItemParentCode")) Then _ItemCodePlan = dr("ItemParentCode")
                If Not IsDBNull(dr("ItemParentName")) Then _ItemNamePlan = dr("ItemParentName")
                If Not IsDBNull(dr("Fk_MsMaterial")) Then _Fk_MsMaterialPlan = dr("Fk_MsMaterial")
                If Not IsDBNull(dr("MaterialCode")) Then _MaterialCodePlan = dr("MaterialCode")
                If Not IsDBNull(dr("MaterialName")) Then _MaterialNamePlan = dr("MaterialName")
                If Not IsDBNull(dr("Density")) Then _MaterialGradePlan = dr("Density")
                If Not IsDBNull(dr("Stock")) Then _StockPlan = dr("Stock")
                If Not IsDBNull(dr("Quantity")) Then _QuantityPlan = dr("Quantity")
                If Not IsDBNull(dr("QuantitySO")) Then _QuantitySO = dr("QuantitySO")
                If Not IsDBNull(dr("QuantityPlan")) Then _QuantityFromPlanP1 = dr("QuantityPlan")
                If Not IsDBNull(dr("Fk_UomQuantity")) Then _Fk_UomQuantityPlan = dr("Fk_UomQuantity")
                If Not IsDBNull(dr("UomQUantity")) Then _UomQuantityPlan = dr("UomQUantity")
                If Not IsDBNull(dr("Fk_MsTooling")) Then _Fk_MsToolingPlan = dr("Fk_MsTooling")
                If Not IsDBNull(dr("ToolingName")) Then _ToolingName = dr("ToolingName")
                If Not IsDBNull(dr("ToolingGender")) Then _ToolingGender = dr("ToolingGender")
                If Not IsDBNull(dr("Fk_MsSteamChamber")) Then _Fk_MsSteamChamberPlan = dr("Fk_MsSteamChamber")
                If Not IsDBNull(dr("ChamberName")) Then _SteamChamberPlan = dr("ChamberName")
                If Not IsDBNull(dr("Fk_MsMachine")) Then _Fk_MsMachinePlan = dr("Fk_MsMachine")
                If Not IsDBNull(dr("MachineName")) Then _MachinePlan = dr("MachineName")
                If Not IsDBNull(dr("Cavity")) Then _CavityPlan = dr("Cavity")
                If Not IsDBNull(dr("CycleTime")) Then _CycleTimePlan = dr("CycleTime")
                If Not IsDBNull(dr("ProdPlanStartDateTime")) Then _ProdPlanStartDateTime = dr("ProdPlanStartDateTime")
                If Not IsDBNull(dr("ProdPlanFinishDateTime")) Then _ProdPlanFinishDateTime = dr("ProdPlanFinishDateTime")
                If Not IsDBNull(dr("TotalTime")) Then _TotalTimePlan = dr("TotalTime")
                If Not IsDBNull(dr("DeliveryDate")) Then _DeliveryDatePlan = dr("DeliveryDate")
                If Not IsDBNull(dr("Remarks")) Then _RemarksPlan = dr("Remarks")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveSalesOrderPPICbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrSalesOrderPPIC
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesOrderPPIC_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("SalesOrderCode")) Then _SOCodePPIC = SqlDr("SalesOrderCode")
                If Not IsDBNull(SqlDr("fk_msCustomer")) Then _Fk_MsCustomerPPIC = SqlDr("fk_msCustomer")
                If Not IsDBNull(SqlDr("CustName")) Then _CustomerNamePPIC = SqlDr("CustName")
                If Not IsDBNull(SqlDr("FK_MsItem")) Then _Fk_MsItemPPIC = SqlDr("FK_MsItem")
                If Not IsDBNull(SqlDr("ItemParentCode")) Then _ItemCodePPIC = SqlDr("ItemParentCode")
                If Not IsDBNull(SqlDr("ItemParentName")) Then _ItemNamePPIC = SqlDr("ItemParentName")
                If Not IsDBNull(SqlDr("StockP1")) Then _StockP1PPIC = SqlDr("StockP1")
                If Not IsDBNull(SqlDr("StockP2")) Then _StockP2PPIC = SqlDr("StockP2")
                If Not IsDBNull(SqlDr("Quantity")) Then _QuantityPPIC = SqlDr("Quantity")
                If Not IsDBNull(SqlDr("Fk_MsUOM")) Then _Fk_UomQuantityPPIC = SqlDr("Fk_MsUOM")
                If Not IsDBNull(SqlDr("UomQuantity")) Then _UomQuantityPPIC = SqlDr("UomQuantity")
                If Not IsDBNull(SqlDr("Pk_MsToolingHeader")) Then _Pk_MsToolingPPIC = SqlDr("Pk_MsToolingHeader")
                If Not IsDBNull(SqlDr("ToolingName")) Then _ToolingNamePPIC = SqlDr("ToolingName")
                If Not IsDBNull(SqlDr("ToolingGender")) Then _ToolingGenderPPIC = SqlDr("ToolingGender")
                If Not IsDBNull(SqlDr("Cavity")) Then _CavityPPIC = SqlDr("Cavity")
                If Not IsDBNull(SqlDr("DeliveryDate")) Then _DeliveryDatePPIC = SqlDr("DeliveryDate")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveProductionPlanByPkWO(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@WOPlan", SqlDbType.VarChar, 50).Value = _WorkOrderCodePlan
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductionPlan_RetrieveByPkWO @WOPlan"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("ProductionPlanCode")) Then _ProductionPlanCode = dr("ProductionPlanCode")
                If Not IsDBNull(dr("ProductionPlanDate")) Then _ProductionPlanDate = dr("ProductionPlanDate")
                If Not IsDBNull(dr("Fk_MsPlant")) Then _Fk_MsPlantPlan = dr("Fk_MsPlant")
                If Not IsDBNull(dr("BranchName")) Then _PlantNamePlan = dr("BranchName")
                If Not IsDBNull(dr("ProductionPlanType")) Then _ProductionPlanType = dr("ProductionPlanType")
                If Not IsDBNull(dr("ProductionPlanProcess")) Then _ProductionPlanProcess = dr("ProductionPlanProcess")
                If Not IsDBNull(dr("Fk_TrSalesOrder")) Then _Fk_TrSalesOrderPlan = dr("Fk_TrSalesOrder")
                If Not IsDBNull(dr("SalesOrderCode")) Then _SalesOrderCodePlan = dr("SalesOrderCode")
                If Not IsDBNull(dr("WorkOrderCode")) Then _WorkOrderCodePlan = dr("WorkOrderCode")
                If Not IsDBNull(dr("fk_MsCustomer")) Then _Fk_MsCustomerPlan = dr("fk_MsCustomer")
                If Not IsDBNull(dr("CustName")) Then _CustomerNamePlan = dr("CustName")
                If Not IsDBNull(dr("Fk_Msitem")) Then _Fk_MsItemPlan = dr("Fk_Msitem")
                If Not IsDBNull(dr("ItemParentCode")) Then _ItemCodePlan = dr("ItemParentCode")
                If Not IsDBNull(dr("ItemParentName")) Then _ItemNamePlan = dr("ItemParentName")
                If Not IsDBNull(dr("Fk_MsMaterial")) Then _Fk_MsMaterialPlan = dr("Fk_MsMaterial")
                If Not IsDBNull(dr("MaterialCode")) Then _MaterialCodePlan = dr("MaterialCode")
                If Not IsDBNull(dr("MaterialName")) Then _MaterialNamePlan = dr("MaterialName")
                If Not IsDBNull(dr("Density")) Then _MaterialGradePlan = dr("Density")
                If Not IsDBNull(dr("Stock")) Then _StockPlan = dr("Stock")
                If Not IsDBNull(dr("Fk_UomQuantity")) Then _Fk_UomQuantityPlan = dr("Fk_UomQuantity")
                If Not IsDBNull(dr("UomQUantity")) Then _UomQuantityPlan = dr("UomQUantity")
                If Not IsDBNull(dr("Fk_MsToolingMale")) Then _Fk_MsToolingPlan = dr("Fk_MsToolingMale")
                If Not IsDBNull(dr("ToolingNameMale")) Then _ToolingPlan = dr("ToolingNameMale")
                If Not IsDBNull(dr("Fk_MsSteamChamber")) Then _Fk_MsSteamChamberPlan = dr("Fk_MsSteamChamber")
                If Not IsDBNull(dr("ChamberName")) Then _SteamChamberPlan = dr("ChamberName")
                If Not IsDBNull(dr("Fk_MsMachine")) Then _Fk_MsMachinePlan = dr("Fk_MsMachine")
                If Not IsDBNull(dr("MachineName")) Then _MachinePlan = dr("MachineName")
                If Not IsDBNull(dr("Cavity")) Then _CavityPlan = dr("Cavity")
                If Not IsDBNull(dr("CycleTime")) Then _CycleTimePlan = dr("CycleTime")
                If Not IsDBNull(dr("ProdPlanFinishDateTime")) Then _ProdPlanFinishDateTime = dr("ProdPlanFinishDateTime")
                If Not IsDBNull(dr("DeliveryDate")) Then _DeliveryDatePlan = dr("DeliveryDate")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveProductionPlanByPkRemainingQuantity(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SalesOrder", SqlDbType.BigInt).Value = _Fk_TrSalesOrderPlan
            SqlCmd.Parameters.Add("@WorkOrderCode", SqlDbType.VarChar, 50).Value = _WorkOrderCodePlan
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductionPlan_RetrieveQuantity @SalesOrder,@WorkOrderCode"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("Remaining")) Then _QuantityRemaining = dr("Remaining")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveProductionPlanGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPlan
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePlan
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPlan
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductionPlanPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveProductionPlanWOReject(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPlan
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePlan
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPlan
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductionPlanPopUpWOReject_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveProductionPlanWORejectSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@WorkOrderCode", SqlDbType.VarChar, 20).Value = _strSearch1Plan
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPlan
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePlan
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPlan
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "ProductionPlanPopUpWOReject_RetrieveSearch @WorkOrderCode, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveProductionPlanGroupAllWD(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPlan
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePlan
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPlan
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductionPlanPopUpAllWD_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveProductionPlanGroupSearchWD(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@WorkOrderCode", SqlDbType.VarChar, 20).Value = _strSearch1Plan
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPlan
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePlan
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPlan
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "ProductionPlanPopUpAllWD_RetrieveSearch @WorkOrderCode, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveProductionPlanGroupSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@WorkOrderCode", SqlDbType.VarChar, 20).Value = _strSearch1Plan
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPlan
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePlan
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPlan
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "ProductionPlanPopUpAll_RetrieveSearch @WorkOrderCode, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveProductionRejectGroupSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@WorkOrderCode", SqlDbType.VarChar, 20).Value = _strSearch1Plan
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPlan
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePlan
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPlan
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "ProductionRejectPopUpAll_RetrieveSearch @WorkOrderCode, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveProductionPlanProcessGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPlan
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePlan
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPlan
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductionPlanProcessPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveProductionPlanProcessGroupSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@WorkOrderCode", SqlDbType.VarChar, 20).Value = _strSearch1Plan
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPlan
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePlan
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPlan
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "ProductionPlanProcessPopUpAll_RetrieveSearch @WorkOrderCode, @SearchTerm, @CurrentPage, @OrderTerm"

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

    'Production Actual
    Public Function RetrieveProductionActualSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@WorkOrderCode", SqlDbType.VarChar, 50).Value = _strSearch1Actual
            SqlCmd.Parameters.Add("@MachineCode", SqlDbType.VarChar, 20).Value = _strSearch2Actual
            SqlCmd.Parameters.Add("@StartDate", SqlDbType.VarChar, 50).Value = _strSearch3Actual
            SqlCmd.Parameters.Add("@EndDate", SqlDbType.VarChar, 50).Value = _strSearch4Actual
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "ProductionActual_RetrieveBySearch @WorkOrderCode, @MachineCode, @StartDate, @EndDate"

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
    Public Function RetrieveProductionActual(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermActual
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageActual
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermActual
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductionActual_RetrieveAll  @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveProductionActualByPk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrProductionActualHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductionActual_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("ProductionActualCode")) Then _ProductionActualCode = dr("ProductionActualCode")
                If Not IsDBNull(dr("ProductionActualDate")) Then _ProductionActualDate = dr("ProductionActualDate")
                If Not IsDBNull(dr("Fk_MsPlant")) Then _Fk_MsPlantActual = dr("Fk_MsPlant")
                If Not IsDBNull(dr("BranchName")) Then _PlantNameActual = dr("BranchName")
                If Not IsDBNull(dr("ProductionActualType")) Then _ProductionActualType = dr("ProductionActualType")
                If Not IsDBNull(dr("ProductionActualProcess")) Then _ProductionActualProcess = dr("ProductionActualProcess")
                If Not IsDBNull(dr("WorkOrderCode")) Then _WorkOrderCodeActual = dr("WorkOrderCode")
                If Not IsDBNull(dr("Fk_MsItem")) Then _Fk_MsItemActual = dr("Fk_MsItem")
                If Not IsDBNull(dr("ItemParentCode")) Then _ItemCodeActual = dr("ItemParentCode")
                If Not IsDBNull(dr("ItemParentName")) Then _ItemNameActual = dr("ItemParentName")
                If Not IsDBNull(dr("Fk_MsMaterial")) Then _Fk_MsMaterialActual = dr("Fk_MsMaterial")
                If Not IsDBNull(dr("MaterialCode")) Then _MaterialCodeActual = dr("MaterialCode")
                If Not IsDBNull(dr("MaterialName")) Then _MaterialNameActual = dr("MaterialName")
                If Not IsDBNull(dr("Grade")) Then _MaterialGradeActual = dr("Grade")
                If Not IsDBNull(dr("Fk_MsTooling")) Then _Fk_MsToolingPlan = dr("Fk_MsTooling")
                If Not IsDBNull(dr("ToolingName")) Then _ToolingName = dr("ToolingName")
                If Not IsDBNull(dr("ToolingGender")) Then _ToolingGender = dr("ToolingGender")
                'If Not IsDBNull(dr("Fk_MsToolingMale")) Then _Fk_MsToolingMaleActual = dr("Fk_MsToolingMale")
                'If Not IsDBNull(dr("ToolingNameMale")) Then _ToolingMaleActual = dr("ToolingNameMale")
                'If Not IsDBNull(dr("Fk_MsToolingFemale")) Then _Fk_MsToolingFemaleActual = dr("Fk_MsToolingFemale")
                'If Not IsDBNull(dr("ToolingNameFemale")) Then _ToolingFemaleActual = dr("ToolingNameFemale")
                If Not IsDBNull(dr("Fk_MsSteamChamber")) Then _Fk_MsSteamChamberActual = dr("Fk_MsSteamChamber")
                If Not IsDBNull(dr("ChamberName")) Then _SteamChamberActual = dr("ChamberName")
                If Not IsDBNull(dr("Fk_MsMachine")) Then _Fk_MsMachineActual = dr("Fk_MsMachine")
                If Not IsDBNull(dr("MachineName")) Then _MachineActual = dr("MachineName")
                If Not IsDBNull(dr("Cavity")) Then _CavityActual = dr("Cavity")
                If Not IsDBNull(dr("CycleTime")) Then _CycleTimeActual = dr("CycleTime")
                If Not IsDBNull(dr("DurationStartDateTime")) Then _DurationStartDateTime = dr("DurationStartDateTime")
                If Not IsDBNull(dr("DurationFinishDateTime")) Then _DurationFinishDateTime = dr("DurationFinishDateTime")
                If Not IsDBNull(dr("TotalTime")) Then _TotalTimeActual = dr("TotalTime")
                If Not IsDBNull(dr("ProdResultCounterStart")) Then _ProdResultCounterStart = dr("ProdResultCounterStart")
                If Not IsDBNull(dr("ProdResultCounterFinish")) Then _ProdResultCounterFinish = dr("ProdResultCounterFinish")
                If Not IsDBNull(dr("Quantity")) Then _QuantityFromPlanP1 = dr("Quantity")
                If Not IsDBNull(dr("ProdResultNG")) Then _ProdResultNG = dr("ProdResultNG")
                If Not IsDBNull(dr("ProdResultFG")) Then _ProdResultFG = dr("ProdResultFG")
                If Not IsDBNull(dr("Remarks")) Then _RemarksActual = dr("Remarks")

            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveProductionActualByPkWO(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@WOPlan", SqlDbType.VarChar, 50).Value = _WorkOrderCodeActual
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductionActual_RetrieveByPkWO @WOPlan"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("ProductionActualCode")) Then _ProductionActualCode = dr("ProductionActualCode")
                If Not IsDBNull(dr("ProductionActualDate")) Then _ProductionActualDate = dr("ProductionActualDate")
                If Not IsDBNull(dr("Fk_MsPlant")) Then _Fk_MsPlantActual = dr("Fk_MsPlant")
                If Not IsDBNull(dr("BranchName")) Then _PlantNameActual = dr("BranchName")
                If Not IsDBNull(dr("ProductionActualType")) Then _ProductionActualType = dr("ProductionActualType")
                If Not IsDBNull(dr("ProductionActualProcess")) Then _ProductionActualProcess = dr("ProductionActualProcess")
                If Not IsDBNull(dr("WorkOrderCode")) Then _WorkOrderCodeActual = dr("WorkOrderCode")
                If Not IsDBNull(dr("Fk_Msitem")) Then _Fk_MsItemActual = dr("Fk_Msitem")
                If Not IsDBNull(dr("ItemParentCode")) Then _ItemCodeActual = dr("ItemParentCode")
                If Not IsDBNull(dr("ItemParentName")) Then _ItemNameActual = dr("ItemParentName")
                If Not IsDBNull(dr("Weight")) Then _WeightActual = dr("Weight")
                If Not IsDBNull(dr("Fk_MsMaterial")) Then _Fk_MsMaterialActual = dr("Fk_MsMaterial")
                If Not IsDBNull(dr("MaterialCode")) Then _MaterialCodeActual = dr("MaterialCode")
                If Not IsDBNull(dr("MaterialName")) Then _MaterialNameActual = dr("MaterialName")
                If Not IsDBNull(dr("Grade")) Then _MaterialGradeActual = dr("Grade")
                If Not IsDBNull(dr("Fk_MsToolingMale")) Then _Fk_MsToolingMaleActual = dr("Fk_MsToolingMale")
                If Not IsDBNull(dr("ToolingNameMale")) Then _ToolingMaleActual = dr("ToolingNameMale")
                If Not IsDBNull(dr("Fk_MsToolingFemale")) Then _Fk_MsToolingFemaleActual = dr("Fk_MsToolingFemale")
                If Not IsDBNull(dr("ToolingNameFemale")) Then _ToolingFemaleActual = dr("ToolingNameFemale")
                If Not IsDBNull(dr("Fk_MsSteamChamber")) Then _Fk_MsSteamChamberActual = dr("Fk_MsSteamChamber")
                If Not IsDBNull(dr("ChamberName")) Then _SteamChamberActual = dr("ChamberName")
                If Not IsDBNull(dr("Fk_MsMachine")) Then _Fk_MsMachineActual = dr("Fk_MsMachine")
                'If Not IsDBNull(dr("MachineName")) Then _MachineActual = dr("MachineName")
                If Not IsDBNull(dr("Cavity")) Then _CavityActual = dr("Cavity")
                If Not IsDBNull(dr("CycleTime")) Then _CycleTimeActual = dr("CycleTime")
                If Not IsDBNull(dr("DurationStartDateTime")) Then _DurationStartDateTime = dr("DurationStartDateTime")
                If Not IsDBNull(dr("DurationFinishDateTime")) Then _DurationFinishDateTime = dr("DurationFinishDateTime")
                If Not IsDBNull(dr("TotalTime")) Then _TotalTimeActual = dr("TotalTime")
                If Not IsDBNull(dr("ProdResultCounterStart")) Then _ProdResultCounterStart = dr("ProdResultCounterStart")
                If Not IsDBNull(dr("ProdResultCounterFinish")) Then _ProdResultCounterFinish = dr("ProdResultCounterFinish")
                If Not IsDBNull(dr("Quantity")) Then _QuantityFromPlanP1 = dr("Quantity")
                If Not IsDBNull(dr("ProdResultNG")) Then _ProdResultNG = dr("ProdResultNG")
                If Not IsDBNull(dr("ProdResultFG")) Then _ProdResultFG = dr("ProdResultFG")
                If Not IsDBNull(dr("Remarks")) Then _RemarksActual = dr("Remarks")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveProductionActualByPkforRejectAnalysis(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrProductionActualHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductionActual_RetrieveByPkforRejectAnalysis @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("Fk_Msitem")) Then _Fk_MsItemActual = dr("Fk_Msitem")
                If Not IsDBNull(dr("ItemParentCode")) Then _ItemCodeActual = dr("ItemParentCode")
                If Not IsDBNull(dr("ItemParentName")) Then _ItemNameActual = dr("ItemParentName")
                If Not IsDBNull(dr("Weight")) Then _WeightActual = dr("Weight")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveProductionActualProcessGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPlan
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePlan
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPlan
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductionActualProcessPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveProductionActualProcessGroupSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@WorkOrderCode", SqlDbType.VarChar, 20).Value = _strSearch1Plan
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPlan
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePlan
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPlan
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "ProductionActualProcessPopUpAll_RetrieveSearch @WorkOrderCode, @SearchTerm, @CurrentPage, @OrderTerm"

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
    'Production Plan
    Public Function CreateProductionPlan(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@ProductionPlanCode", SqlDbType.VarChar, 50).Value = _ProductionPlanCode
            SqlCmd.Parameters.Add("@ProductionPlanDate", SqlDbType.DateTime).Value = _ProductionPlanDate
            SqlCmd.Parameters.Add("@Plant", SqlDbType.BigInt).Value = _Fk_MsPlantPlan
            SqlCmd.Parameters.Add("@ProductionPlanType", SqlDbType.VarChar, 50).Value = _ProductionPlanType
            SqlCmd.Parameters.Add("@ProductionPlanProcess", SqlDbType.VarChar, 50).Value = _ProductionPlanProcess
            SqlCmd.Parameters.Add("@SalesOrder", SqlDbType.BigInt).Value = _Fk_TrSalesOrderPlan
            SqlCmd.Parameters.Add("@WorkOrderCode", SqlDbType.VarChar, 50).Value = _WorkOrderCodePlan
            SqlCmd.Parameters.Add("@Customer", SqlDbType.Decimal).Value = _Fk_MsCustomerPlan
            SqlCmd.Parameters.Add("@Item", SqlDbType.BigInt).Value = _Fk_MsItemPlan
            SqlCmd.Parameters.Add("@Material", SqlDbType.BigInt).Value = _Fk_MsMaterialPlan
            SqlCmd.Parameters.Add("@Stock", SqlDbType.Int).Value = _StockPlan
            SqlCmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = _QuantityPlan
            SqlCmd.Parameters.Add("@UomQuantity", SqlDbType.BigInt).Value = _Fk_UomQuantityPlan
            SqlCmd.Parameters.Add("@Tooling", SqlDbType.BigInt).Value = _Fk_MsToolingPlan
            SqlCmd.Parameters.Add("@SteamChamber", SqlDbType.BigInt).Value = _Fk_MsSteamChamberPlan
            SqlCmd.Parameters.Add("@Machine", SqlDbType.BigInt).Value = _Fk_MsMachinePlan
            SqlCmd.Parameters.Add("@Cavity", SqlDbType.Int).Value = _CavityPlan
            SqlCmd.Parameters.Add("@CycleTime", SqlDbType.Int).Value = _CycleTimePlan
            SqlCmd.Parameters.Add("@ProdPlanStartDateTime", SqlDbType.DateTime).Value = _ProdPlanStartDateTime
            SqlCmd.Parameters.Add("@ProdPlanFinishDateTime", SqlDbType.DateTime).Value = _ProdPlanFinishDateTime
            SqlCmd.Parameters.Add("@TotalTime", SqlDbType.Decimal).Value = _TotalTimePlan
            SqlCmd.Parameters.Add("@DeliveryDate", SqlDbType.DateTime).Value = _DeliveryDatePlan
            SqlCmd.Parameters.Add("@Remarks", SqlDbType.VarChar, 250).Value = _RemarksPlan
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByPlan
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductionPlan_Insert @ProductionPlanCode,@ProductionPlanDate,@Plant,@ProductionPlanType,@ProductionPlanProcess,@SalesOrder,@WorkOrderCode,@Customer,@Item,@Material,@Stock,@Quantity,@UomQuantity,@Tooling,@SteamChamber,@Machine,@Cavity,@CycleTime,@ProdPlanStartDateTime,@ProdPlanFinishDateTime,@TotalTime,@DeliveryDate,@Remarks,@PIC"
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
    Public Function EditProductionPlanStatus(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@WorkOrder", SqlDbType.VarChar, 20).Value = _WorkOrderCodePlan
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductionPlan_EditStatus @WorkOrder"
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
    Public Function EditProductionPlanStatusActualDone(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@WorkOrder", SqlDbType.VarChar, 20).Value = _WorkOrderCodeActual
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductionPlan_EditStatusActualDone @WorkOrder"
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
    'Production Actual
    Public Function CreateProductionActual(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@ProductionActualCode", SqlDbType.VarChar, 50).Value = _ProductionActualCode
            SqlCmd.Parameters.Add("@ProductionActualDate", SqlDbType.DateTime).Value = _ProductionActualDate
            SqlCmd.Parameters.Add("@Plant", SqlDbType.BigInt).Value = _Fk_MsPlantActual
            SqlCmd.Parameters.Add("@ProductionActualType", SqlDbType.VarChar, 50).Value = _ProductionActualType
            SqlCmd.Parameters.Add("@ProductionActualProcess", SqlDbType.VarChar, 50).Value = _ProductionActualProcess
            SqlCmd.Parameters.Add("@WorkOrderCode", SqlDbType.VarChar, 50).Value = _WorkOrderCodeActual
            SqlCmd.Parameters.Add("@Item", SqlDbType.BigInt).Value = _Fk_MsItemActual
            SqlCmd.Parameters.Add("@Material", SqlDbType.BigInt).Value = _Fk_MsMaterialActual
            SqlCmd.Parameters.Add("@ToolingMale", SqlDbType.BigInt).Value = _Fk_MsToolingPlan
            SqlCmd.Parameters.Add("@ToolingFemale", SqlDbType.BigInt).Value = _Fk_MsToolingFemaleActual
            SqlCmd.Parameters.Add("@SteamChamber", SqlDbType.BigInt).Value = _Fk_MsSteamChamberActual
            SqlCmd.Parameters.Add("@Machine", SqlDbType.BigInt).Value = _Fk_MsMachineActual
            SqlCmd.Parameters.Add("@Cavity", SqlDbType.Int).Value = _CavityActual
            SqlCmd.Parameters.Add("@CycleTime", SqlDbType.Int).Value = _CycleTimeActual
            SqlCmd.Parameters.Add("@DurationStartDateTime", SqlDbType.DateTime).Value = _DurationStartDateTime
            SqlCmd.Parameters.Add("@DurationFinishDateTime", SqlDbType.DateTime).Value = _DurationFinishDateTime
            SqlCmd.Parameters.Add("@TotalTime", SqlDbType.Decimal).Value = _TotalTimeActual
            SqlCmd.Parameters.Add("@ProdResultCounterStart", SqlDbType.Int).Value = _ProdResultCounterStart
            SqlCmd.Parameters.Add("@ProdResultCounterFinish", SqlDbType.Int).Value = _ProdResultCounterFinish
            SqlCmd.Parameters.Add("@ProdResultNG", SqlDbType.Int).Value = _ProdResultNG
            SqlCmd.Parameters.Add("@ProdResultFG", SqlDbType.Int).Value = _ProdResultFG
            SqlCmd.Parameters.Add("@Remarks", SqlDbType.VarChar, 250).Value = _RemarksActual
            SqlCmd.Parameters.Add("@Status", SqlDbType.VarChar, 50).Value = _StatusActual
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByActual
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductionActual_Insert @ProductionActualCode,@ProductionActualDate,@Plant,@ProductionActualType,@ProductionActualProcess,@WorkOrderCode,@Item,@Material,@ToolingMale,@ToolingFemale,@SteamChamber,@Machine,@Cavity,@CycleTime,@DurationStartDateTime,@DurationFinishDateTime,@TotalTime,@ProdResultCounterStart,@ProdResultCounterFinish,@ProdResultNG,@ProdResultFG,@Remarks,@Status,@PIC"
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
    Public Function EditProductionActualStatus(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@WorkOrder", SqlDbType.VarChar, 20).Value = _WorkOrderCodeActual
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductionActual_EditStatus @WorkOrder"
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
    Public Function EditProductionActualStatusActualDone(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@WorkOrder", SqlDbType.VarChar, 20).Value = _WorkOrderCodeActual
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductionPlan_EditStatusActualDone @WorkOrder"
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
    Public Function EditProductionPlanStatusActual(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@WorkOrder", SqlDbType.VarChar, 20).Value = _WorkOrderCodeActual
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductionPlan_EditStatus @WorkOrder"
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

    Public Function EditProductionPlanOptimized(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@WorkOrder", SqlDbType.VarChar, 20).Value = _WorkOrderCodeActual
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductionPlan_EditOptimized @WorkOrder"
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
    'Production Plan
    Public Function EditProductionPlan(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrProductionPlan
            SqlCmd.Parameters.Add("@ProductionPlanType", SqlDbType.VarChar, 50).Value = _ProductionPlanType
            SqlCmd.Parameters.Add("@SalesOrder", SqlDbType.BigInt).Value = _Fk_TrSalesOrderPlan
            SqlCmd.Parameters.Add("@Customer", SqlDbType.Decimal).Value = _Fk_MsCustomerPlan
            SqlCmd.Parameters.Add("@Item", SqlDbType.BigInt).Value = _Fk_MsItemPlan
            SqlCmd.Parameters.Add("@Material", SqlDbType.BigInt).Value = _Fk_MsMaterialPlan
            SqlCmd.Parameters.Add("@Stock", SqlDbType.Int).Value = _StockPlan
            SqlCmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = _QuantityPlan
            SqlCmd.Parameters.Add("@UomQuantity", SqlDbType.BigInt).Value = _Fk_UomQuantityPlan
            SqlCmd.Parameters.Add("@Tooling", SqlDbType.BigInt).Value = _Fk_MsToolingPlan
            SqlCmd.Parameters.Add("@SteamChamber", SqlDbType.BigInt).Value = _Fk_MsSteamChamberPlan
            SqlCmd.Parameters.Add("@Machine", SqlDbType.BigInt).Value = _Fk_MsMachinePlan
            SqlCmd.Parameters.Add("@Cavity", SqlDbType.Int).Value = _CavityPlan
            SqlCmd.Parameters.Add("@CycleTime", SqlDbType.Int).Value = _CycleTimePlan
            SqlCmd.Parameters.Add("@ProdPlanStartDateTime", SqlDbType.DateTime).Value = _ProdPlanStartDateTime
            SqlCmd.Parameters.Add("@ProdPlanFinishDateTime", SqlDbType.DateTime).Value = _ProdPlanFinishDateTime
            SqlCmd.Parameters.Add("@TotalTime", SqlDbType.Decimal).Value = _TotalTimePlan
            SqlCmd.Parameters.Add("@DeliveryDate", SqlDbType.DateTime).Value = _DeliveryDatePlan
            SqlCmd.Parameters.Add("@Remarks", SqlDbType.VarChar, 250).Value = _RemarksPlan
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByPlan
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductionPlan_Edit @Pk,@ProductionPlanType,@SalesOrder,@Customer,@Item,@Material,@Stock,@Quantity,@UomQuantity,@Tooling,@SteamChamber,@Machine,@Cavity,@CycleTime,@ProdPlanStartDateTime,@ProdPlanFinishDateTime,@TotalTime,@DeliveryDate,@Remarks,@PIC"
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

    'Production Actual
    Public Function EditProductionActual(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsdata As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@pk", SqlDbType.BigInt).Value = _Pk_TrProductionActualHeader
            SqlCmd.Parameters.Add("@ProductionActualType", SqlDbType.VarChar, 50).Value = _ProductionActualType
            SqlCmd.Parameters.Add("@WorkOrderCode", SqlDbType.VarChar, 50).Value = _WorkOrderCodeActual
            SqlCmd.Parameters.Add("@Item", SqlDbType.BigInt).Value = _Fk_MsItemActual
            SqlCmd.Parameters.Add("@Material", SqlDbType.BigInt).Value = _Fk_MsMaterialActual
            SqlCmd.Parameters.Add("@ToolingMale", SqlDbType.BigInt).Value = _Fk_MsToolingPlan
            SqlCmd.Parameters.Add("@ToolingFemale", SqlDbType.BigInt).Value = _Fk_MsToolingFemaleActual
            SqlCmd.Parameters.Add("@SteamChamber", SqlDbType.BigInt).Value = _Fk_MsSteamChamberActual
            SqlCmd.Parameters.Add("@Machine", SqlDbType.BigInt).Value = _Fk_MsMachineActual
            SqlCmd.Parameters.Add("@Cavity", SqlDbType.Int).Value = _CavityActual
            SqlCmd.Parameters.Add("@CycleTime", SqlDbType.Int).Value = _CycleTimeActual
            SqlCmd.Parameters.Add("@DurationStartDateTime", SqlDbType.DateTime).Value = _DurationStartDateTime
            SqlCmd.Parameters.Add("@DurationFinishDateTime", SqlDbType.DateTime).Value = _DurationFinishDateTime
            SqlCmd.Parameters.Add("@TotalTime", SqlDbType.Decimal).Value = _TotalTimeActual
            SqlCmd.Parameters.Add("@ProdResultCounterStart", SqlDbType.Int).Value = _ProdResultCounterStart
            SqlCmd.Parameters.Add("@ProdResultCounterFinish", SqlDbType.Int).Value = _ProdResultCounterFinish
            SqlCmd.Parameters.Add("@ProdResultNG", SqlDbType.Int).Value = _ProdResultNG
            SqlCmd.Parameters.Add("@ProdResultFG", SqlDbType.Int).Value = _ProdResultFG
            SqlCmd.Parameters.Add("@Remarks", SqlDbType.VarChar, 250).Value = _RemarksActual
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByActual
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductionActual_Edit @pk,@ProductionActualType,@WorkOrderCode,@Item,@Material,@ToolingMale,@ToolingFemale,@SteamChamber,@Machine,@Cavity,@CycleTime,@DurationStartDateTime,@DurationFinishDateTime,@TotalTime,@ProdResultCounterStart,@ProdResultCounterFinish,@ProdResultNG,@ProdResultFG,@Remarks,@PIC"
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
    'Production Plan
    Public Function RemoveProductionPlan(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrProductionPlan
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByPlan
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductionPlan_Delete @Pk, @PIC"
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
    'Production Actual
    Public Function RemoveProductionActual(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrProductionActualHeader
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByActual
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductionActual_Delete @Pk, @PIC"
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

#Region "Get Year"
    Public Function RetrieveYear(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPlan
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePlan
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPlan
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
#End Region

#Region "Optimize"
    Public Function EditOptimizedDate(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Machine", SqlDbType.BigInt).Value = _Fk_MsMachinePlan
            SqlCmd.Parameters.Add("@Status", SqlDbType.VarChar, 50).Value = _OptimizeStatus
            SqlCmd.Parameters.Add("@Hour", SqlDbType.Int).Value = _OptimizeHour
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByPlan
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProductionPlan_EditOptimizedDate @Machine,@Status, @Hour, @PIC"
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
