Imports System.Data.SqlClient
Imports System.Configuration

Public Class clsMaintenance
    Dim _IBSConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString()
    Dim _Pk As Int64
    Dim _PICBy As Int64
    Dim _Page As String
    Dim _Type As String
    Dim _SearchTerm As String
    Dim _CurrentPage As Integer
    Dim _Result As Integer
    Dim _OrderTerm As String
    Dim _strSearch1 As String
    Dim _strSearch2 As String
    Dim _VehicleName As String
    Dim _PICDate As DateTime
    Dim _VehicleCode As String
    Dim _DescriptionVehicle As String
    Dim _Pk_MsVehicle As Int64
    Dim _FkAsset As Int64
    Dim _KMVehicle As Decimal
    Dim _AssetCode As String
    Dim _AssetName As String


    'Fixed Asset'
    Dim _PkFA As Int64
    Dim _PICByFA As Int64
    Dim _PageFA As String
    Dim _TypeFA As String
    Dim _SearchTermFA As String
    Dim _CurrentPageFA As Integer
    Dim _ResultFA As Integer
    Dim _OrderTermFA As String
    Dim _strSearch1FA As String
    Dim _strSearch2FA As String
    Dim _FixedAssetName As String
    Dim _PICDateFA As DateTime
    Dim _FixedAssetCode As String
    Dim _DescriptionFixedAsset As String
    Dim _Pk_MsFixedAsset As Int64
    Dim _FkBranch As Int64
    Dim _laststat As String
    Dim _acqprice As Int64
    Dim _benperiod As Int64
    Dim _DateFA As DateTime
    Dim _User As String
    Dim _Descpreciate As Byte

    'Schedule Service'
    Dim _PkScheduleService As Int64
    Dim _PICByScheduleService As Int64
    Dim _PageScheduleService As String
    Dim _TypeScheduleService As String
    Dim _SearchTermScheduleService As String
    Dim _CurrentPageScheduleService As Integer
    Dim _ResultScheduleService As Integer
    Dim _ResultScheduleService1 As String
    Dim _OrderTermScheduleService As String
    Dim _strSearch1ScheduleService As String
    Dim _strSearch2ScheduleService As String
    Dim _CodeAsset As String
    Dim _PICDateScheduleService As DateTime
    Dim _TypeService As String
    Dim _DescriptionScheduleService As String
    Dim _MachineScheduleService As String
    Dim _AssetScheduleService As String
    Dim _dtDay As DataTable
    Dim _dtHour As DataTable
    Dim _dtKM As DataTable
    Dim _dtDetail As DataTable
    Dim _KM As String
    Dim _TimeService As String
    Dim _DateServis As DateTime
    Dim _ActualServis As DateTime
    Dim _ScheduleCode As String
    Dim _FkCreatorUserScheduleService As Int64
    Dim _PeriodScheduleService As String

    'Service Task'
    Dim _PkServiceTask As Int64
    Dim _PICByServiceTask As Int64
    Dim _PageServiceTask As String
    Dim _TypeServiceTask As String
    Dim _SearchTermServiceTask As String
    Dim _CurrentPageServiceTask As Integer
    Dim _ResultServiceTask As Integer
    Dim _ResultServiceTask1 As String
    Dim _OrderTermServiceTask As String
    Dim _strSearch4ServiceTask As String
    Dim _strSearch3ServiceTask As DateTime
    Dim _strSearch1ServiceTask As String
    Dim _strSearch2ServiceTask As String
    Dim _CodeServiceTask As String
    Dim _PICDateServiceTask As DateTime
    Dim _StatusMachine As String
    Dim _DescriptionServiceTask As String
    Dim _FkMachineServiceTask As Int64
    Dim _MachineServiceTaskType As String
    Dim _NameMachineServiceTask As String
    Dim _CodeMachineServiceTask As String
    Dim _ServiceTaskType As String
    Dim _dtTask As DataTable
    Dim _qty As Int64
    Dim _FkUomTask As Int64
    Dim _FkAreaTask As Int64
    Dim _ItemTask As Int64
    Dim _PlantTask As Int64
    Dim _PlantNameTask As String
    Dim _DateServiceTask As DateTime

    'Service Task Replace'
    Dim _PkServiceTaskReplace As Int64
    Dim _PICByServiceTaskReplace As Int64
    Dim _PageServiceTaskReplace As String
    Dim _TypeServiceTaskReplace As String
    Dim _SearchTermServiceTaskReplace As String
    Dim _CurrentPageServiceTaskReplace As Integer
    Dim _ResultServiceTaskReplace As Integer
    Dim _ResultServiceTask1Replace As String
    Dim _OrderTermServiceTaskReplace As String
    Dim _strSearch1ServiceTaskReplace As DateTime
    Dim _strSearch2ServiceTaskReplace As String
    Dim _CodeServiceTaskReplace As String
    Dim _PICDateServiceTaskReplace As DateTime
    Dim _StatusMachineReplace As String
    Dim _DescriptionServiceTaskReplace As String
    Dim _FkMachineServiceTaskReplace As Int64
    Dim _MachineServiceTaskTypeReplace As String
    Dim _NameMachineServiceTaskReplace As String
    Dim _CodeMachineServiceTaskReplace As String
    Dim _ServiceTaskTypeReplace As String
    Dim _dtTaskReplace As DataTable
    Dim _qtyReplace As Int64
    Dim _FkUomTaskReplace As Int64
    Dim _FkAreaTaskReplace As Int64
    Dim _ItemTaskReplace As Int64
    Dim _PlantTaskReplace As Int64
    Dim _DateServiceTaskReplace As DateTime

    'Checking Parameter'
    Dim _Pk_MsCheckingFeature As Int64
    Dim _CheckingFeatureCode As String
    Dim _CheckingFeatureName As String
    Dim _Fk_MsItemParent As Int64
    Dim _ItemParentCode As String
    Dim _ItemParentName As String
    Dim _PICByCheckingFeature As Int64
    Dim _PICDateCheckingFeature As DateTime
    Dim _PageCheckingFeature As String
    Dim _TypeCheckingFeature As String
    Dim _SearchTermCheckingFeature As String
    Dim _CurrentPageCheckingFeature As Integer
    Dim _ResultCheckingFeature As Integer
    Dim _OrderTermCheckingFeature As String
    Dim _strSearch1CheckingFeature As String
    Dim _strSearch2CheckingFeature As String
    Dim _DescriptionCheckingFeature As String
#Region "Property"
    Public Property Page As String
        Get
            Page = _Page
        End Get
        Set(ByVal value As String)
            _Page = value
        End Set
    End Property


    Public Property AssetCode() As String
        Get
            AssetCode = _AssetCode
        End Get
        Set(ByVal value As String)
            _AssetCode = value
        End Set
    End Property


    Public Property FkAsset() As Int64
        Get
            FkAsset = _FkAsset
        End Get
        Set(ByVal value As Int64)
            _FkAsset = value
        End Set
    End Property

    Public Property KMVehicle() As Decimal
        Get
            KMVehicle = _KMVehicle
        End Get
        Set(ByVal value As Decimal)
            _KMVehicle = value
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

    Public Property VehicleName() As String
        Get
            VehicleName = _VehicleName
        End Get
        Set(ByVal value As String)
            _VehicleName = value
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

    Public Property DescriptionVehicle() As String
        Get
            DescriptionVehicle = _DescriptionVehicle
        End Get
        Set(ByVal value As String)
            _DescriptionVehicle = value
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

    Public Property OrderTerm() As String
        Get
            OrderTerm = _OrderTerm
        End Get
        Set(ByVal value As String)
            _OrderTerm = value
        End Set
    End Property
    Public Property Pk_MsVehicle() As Int64
        Get
            Pk_MsVehicle = _Pk_MsVehicle
        End Get
        Set(ByVal value As Int64)
            _Pk_MsVehicle = value
        End Set
    End Property
    Public Property AssetName As String
        Get
            AssetName = _AssetName
        End Get
        Set(ByVal value As String)
            _AssetName = value
        End Set
    End Property
    'Fixed Asset'
    Public Property PageFA As String
        Get
            PageFA = _PageFA
        End Get
        Set(ByVal value As String)
            _PageFA = value
        End Set
    End Property

    Public Property FACode() As String
        Get
            FACode = _FixedAssetCode
        End Get
        Set(ByVal value As String)
            _FixedAssetCode = value
        End Set
    End Property

    Public Property FAName() As String
        Get
            FAName = _FixedAssetName
        End Get
        Set(ByVal value As String)
            _FixedAssetName = value
        End Set
    End Property

    Public Property PICByFA() As Int64
        Get
            PICByFA = _PICByFA
        End Get
        Set(ByVal value As Int64)
            _PICByFA = value
        End Set
    End Property

    Public Property DescriptionFA() As String
        Get
            DescriptionFA = _DescriptionFixedAsset
        End Get
        Set(ByVal value As String)
            _DescriptionFixedAsset = value
        End Set
    End Property

    Public Property PICDateFA() As DateTime
        Get
            PICDateFA = _PICDateFA
        End Get
        Set(ByVal value As DateTime)
            _PICDateFA = value
        End Set
    End Property

    Public Property strSearch1FA() As String
        Get
            strSearch1FA = _strSearch1FA
        End Get
        Set(ByVal value As String)
            _strSearch1FA = value
        End Set
    End Property

    Public Property TypeFA As String
        Get
            TypeFA = _TypeFA
        End Get
        Set(ByVal value As String)
            _TypeFA = value
        End Set
    End Property

    Public Property strSearch2FA() As String
        Get
            strSearch2FA = _strSearch2FA
        End Get
        Set(ByVal value As String)
            _strSearch2FA = value
        End Set
    End Property

    Public Property SearchTermFA() As String
        Get
            SearchTermFA = _SearchTermFA
        End Get
        Set(ByVal value As String)
            _SearchTermFA = value
        End Set
    End Property

    Public Property CurrentPageFA() As Integer
        Get
            CurrentPageFA = _CurrentPageFA
        End Get
        Set(ByVal value As Integer)
            _CurrentPageFA = value
        End Set
    End Property

    Public ReadOnly Property ResultFA() As Integer
        Get
            ResultFA = _ResultFA
        End Get
    End Property

    Public Property OrderTermFA() As String
        Get
            OrderTermFA = _OrderTermFA
        End Get
        Set(ByVal value As String)
            _OrderTermFA = value
        End Set
    End Property
    Public Property Pk_MsFixedAsset() As Int64
        Get
            Pk_MsFixedAsset = _Pk_MsFixedAsset
        End Get
        Set(ByVal value As Int64)
            _Pk_MsFixedAsset = value
        End Set
    End Property
    Public Property FKBranch() As Int64
        Get
            FKBranch = _FkBranch
        End Get
        Set(ByVal value As Int64)
            _FkBranch = value
        End Set
    End Property
    Public Property LastStat() As String
        Get
            LastStat = _laststat
        End Get
        Set(ByVal value As String)
            _laststat = value
        End Set
    End Property
    Public Property AcqPrice() As Int64
        Get
            AcqPrice = _acqprice
        End Get
        Set(ByVal value As Int64)
            _acqprice = value
        End Set
    End Property
    Public Property BenPeriod() As Int64
        Get
            BenPeriod = _benperiod
        End Get
        Set(ByVal value As Int64)
            _benperiod = value
        End Set
    End Property
    Public Property DateFA() As DateTime
        Get
            DateFA = _DateFA
        End Get
        Set(ByVal value As DateTime)
            _DateFA = value
        End Set
    End Property
    Public Property User() As String
        Get
            User = _User
        End Get
        Set(ByVal value As String)
            _User = value
        End Set
    End Property
    Public Property Despreciate() As Boolean
        Get
            Despreciate = _Descpreciate
        End Get
        Set(ByVal value As Boolean)
            _Descpreciate = value
        End Set
    End Property
    'Schedule Service'
    Public Property PkScheduleService As Int64
        Get
            PkScheduleService = _PkScheduleService
        End Get
        Set(ByVal value As Int64)
            _PkScheduleService = value
        End Set
    End Property
    Public Property PageScheduleService As String
        Get
            PageScheduleService = _PageScheduleService
        End Get
        Set(ByVal value As String)
            _PageScheduleService = value
        End Set
    End Property
    Public Property ScheduleCode() As String
        Get
            ScheduleCode = _ScheduleCode
        End Get
        Set(ByVal value As String)
            _ScheduleCode = value
        End Set
    End Property
    Public Property PeriodSchedule() As String
        Get
            PeriodSchedule = _PeriodScheduleService
        End Get
        Set(ByVal value As String)
            _PeriodScheduleService = value
        End Set
    End Property
    Public Property FkCreatorSchedule() As Int64
        Get
            FkCreatorSchedule = _FkCreatorUserScheduleService
        End Get
        Set(ByVal value As Int64)
            _FkCreatorUserScheduleService = value
        End Set
    End Property
    Public Property ActualService() As DateTime
        Get
            ActualService = _ActualServis
        End Get
        Set(ByVal value As DateTime)
            _ActualServis = value
        End Set
    End Property
    Public Property CodeAsset() As String
        Get
            CodeAsset = _CodeAsset
        End Get
        Set(ByVal value As String)
            _CodeAsset = value
        End Set
    End Property
    Public Property TimeService() As String
        Get
            TimeService = _TimeService
        End Get
        Set(ByVal value As String)
            _TimeService = value
        End Set
    End Property
    Public Property DateService() As DateTime
        Get
            DateService = _DateServis
        End Get
        Set(ByVal value As DateTime)
            _DateServis = value
        End Set
    End Property
    Public Property KM() As String
        Get
            KM = _KM
        End Get
        Set(ByVal value As String)
            _KM = value
        End Set
    End Property
    Public Property dtDay() As DataTable
        Get
            dtDay = _dtDay
        End Get
        Set(ByVal value As DataTable)
            _dtDay = value
        End Set
    End Property
    Public Property dtDetail() As DataTable
        Get
            dtDetail = _dtDetail
        End Get
        Set(ByVal value As DataTable)
            _dtDetail = value
        End Set
    End Property
    Public Property dtHour() As DataTable
        Get
            dtHour = _dtHour
        End Get
        Set(ByVal value As DataTable)
            _dtHour = value
        End Set
    End Property
    Public Property dtKM() As DataTable
        Get
            dtKM = _dtKM
        End Get
        Set(ByVal value As DataTable)
            _dtKM = value
        End Set
    End Property
    Public Property MachineScheduleService() As String
        Get
            MachineScheduleService = _MachineScheduleService
        End Get
        Set(ByVal value As String)
            _MachineScheduleService = value
        End Set
    End Property
    Public Property AssetService() As String
        Get
            AssetService = _AssetScheduleService
        End Get
        Set(ByVal value As String)
            _AssetScheduleService = value
        End Set
    End Property

    Public Property TypeService() As String
        Get
            TypeService = _TypeService
        End Get
        Set(ByVal value As String)
            _TypeService = value
        End Set
    End Property

    Public Property PICByScheduleService() As Int64
        Get
            PICByScheduleService = _PICByScheduleService
        End Get
        Set(ByVal value As Int64)
            _PICByScheduleService = value
        End Set
    End Property

    Public Property DescriptionScheduleService() As String
        Get
            DescriptionScheduleService = _DescriptionScheduleService
        End Get
        Set(ByVal value As String)
            _DescriptionScheduleService = value
        End Set
    End Property

    Public Property PICDateScheduleService() As DateTime
        Get
            PICDateScheduleService = _PICDateScheduleService
        End Get
        Set(ByVal value As DateTime)
            _PICDateScheduleService = value
        End Set
    End Property

    Public Property strSearch1ScheduleService() As String
        Get
            strSearch1ScheduleService = _strSearch1ScheduleService
        End Get
        Set(ByVal value As String)
            _strSearch1ScheduleService = value
        End Set
    End Property

    Public Property TypeScheduleService As String
        Get
            TypeScheduleService = _TypeScheduleService
        End Get
        Set(ByVal value As String)
            _TypeScheduleService = value
        End Set
    End Property

    Public Property strSearch2ScheduleService() As String
        Get
            strSearch2ScheduleService = _strSearch2ScheduleService
        End Get
        Set(ByVal value As String)
            _strSearch2ScheduleService = value
        End Set
    End Property

    Public Property SearchTermScheduleService() As String
        Get
            SearchTermScheduleService = _SearchTermScheduleService
        End Get
        Set(ByVal value As String)
            _SearchTermScheduleService = value
        End Set
    End Property

    Public Property CurrentPageScheduleService() As Integer
        Get
            CurrentPageScheduleService = _CurrentPageScheduleService
        End Get
        Set(ByVal value As Integer)
            _CurrentPageScheduleService = value
        End Set
    End Property

    Public ReadOnly Property ResultScheduleService() As Integer
        Get
            ResultScheduleService = _ResultScheduleService
        End Get
    End Property
    Public ReadOnly Property ResultScheduleService1() As String
        Get
            ResultScheduleService1 = _ResultScheduleService1
        End Get
    End Property

    Public Property OrderTermScheduleService() As String
        Get
            OrderTermScheduleService = _OrderTermScheduleService
        End Get
        Set(ByVal value As String)
            _OrderTermScheduleService = value
        End Set
    End Property
    'Service Task'
    Public Property PageServiceTask As String
        Get
            PageServiceTask = _PageServiceTask
        End Get
        Set(ByVal value As String)
            _PageServiceTask = value
        End Set
    End Property

    Public Property CodeServiceTask() As String
        Get
            CodeServiceTask = _CodeServiceTask
        End Get
        Set(ByVal value As String)
            _CodeServiceTask = value
        End Set
    End Property
    Public Property Qty() As Int64
        Get
            Qty = _qty
        End Get
        Set(ByVal value As Int64)
            _qty = value
        End Set
    End Property

    Public Property TypeServiceTask() As String
        Get
            TypeServiceTask = _TypeServiceTask
        End Get
        Set(ByVal value As String)
            _TypeServiceTask = value
        End Set
    End Property
    Public Property CodeMachineServiceTask() As String
        Get
            CodeMachineServiceTask = _CodeMachineServiceTask
        End Get
        Set(ByVal value As String)
            _CodeMachineServiceTask = value
        End Set
    End Property
    Public Property MachineServiceTaskType() As String
        Get
            MachineServiceTaskType = _MachineServiceTaskType
        End Get
        Set(ByVal value As String)
            _MachineServiceTaskType = value
        End Set
    End Property
    Public Property DateServiceTask() As DateTime
        Get
            DateServiceTask = _DateServiceTask
        End Get
        Set(ByVal value As DateTime)
            _DateServiceTask = value
        End Set
    End Property
    Public Property ServiceTaskType() As String
        Get
            ServiceTaskType = _ServiceTaskType
        End Get
        Set(ByVal value As String)
            _ServiceTaskType = value
        End Set
    End Property
    Public Property PlantName() As String
        Get
            PlantName = _PlantNameTask
        End Get
        Set(ByVal value As String)
            _PlantNameTask = value
        End Set
    End Property
    Public Property NameMachineServiceTask() As String
        Get
            NameMachineServiceTask = _NameMachineServiceTask
        End Get
        Set(ByVal value As String)
            _NameMachineServiceTask = value
        End Set
    End Property
    Public Property PICByServiceTask() As Int64
        Get
            PICByServiceTask = _PICByServiceTask
        End Get
        Set(ByVal value As Int64)
            _PICByServiceTask = value
        End Set
    End Property
    Public Property FkMachineServiceTask() As Int64
        Get
            FkMachineServiceTask = _FkMachineServiceTask
        End Get
        Set(ByVal value As Int64)
            _FkMachineServiceTask = value
        End Set
    End Property
    Public Property FkPlanServiceTask() As Int64
        Get
            FkPlanServiceTask = _PlantTask
        End Get
        Set(ByVal value As Int64)
            _PlantTask = value
        End Set
    End Property
    Public Property FkUomServiceTask() As Int64
        Get
            FkUomServiceTask = _FkUomTask
        End Get
        Set(ByVal value As Int64)
            _FkUomTask = value
        End Set
    End Property
    Public Property FkAreaServiceTask() As Int64
        Get
            FkAreaServiceTask = _FkAreaTask
        End Get
        Set(ByVal value As Int64)
            _FkAreaTask = value
        End Set
    End Property
    Public Property PkServiceTask() As Int64
        Get
            PkServiceTask = _PkServiceTask
        End Get
        Set(ByVal value As Int64)
            _PkServiceTask = value
        End Set
    End Property
    Public Property DescriptionServiceTask() As String
        Get
            DescriptionServiceTask = _DescriptionServiceTask
        End Get
        Set(ByVal value As String)
            _DescriptionServiceTask = value
        End Set
    End Property

    Public Property PICDateServiceTask() As DateTime
        Get
            PICDateServiceTask = _PICDateServiceTask
        End Get
        Set(ByVal value As DateTime)
            _PICDateServiceTask = value
        End Set
    End Property

    Public Property strSearch1ServiceTask() As String
        Get
            strSearch1ServiceTask = _strSearch1ServiceTask
        End Get
        Set(ByVal value As String)
            _strSearch1ServiceTask = value
        End Set
    End Property
    Public Property strSearch2ServiceTask() As String
        Get
            strSearch2ServiceTask = _strSearch2ServiceTask
        End Get
        Set(ByVal value As String)
            _strSearch2ServiceTask = value
        End Set
    End Property
    Public Property strSearch3ServiceTask() As DateTime
        Get
            strSearch3ServiceTask = _strSearch3ServiceTask
        End Get
        Set(ByVal value As DateTime)
            _strSearch3ServiceTask = value
        End Set
    End Property
    Public Property strSearch4ServiceTask() As String
        Get
            strSearch4ServiceTask = _strSearch4ServiceTask
        End Get
        Set(ByVal value As String)
            _strSearch4ServiceTask = value
        End Set
    End Property

    Public Property StatusMachine As String
        Get
            StatusMachine = _StatusMachine
        End Get
        Set(ByVal value As String)
            _StatusMachine = value
        End Set
    End Property
    Public Property ItemTask As Int64
        Get
            ItemTask = _ItemTask
        End Get
        Set(ByVal value As Int64)
            _ItemTask = value
        End Set
    End Property
    Public Property dtTask As DataTable
        Get
            dtTask = _dtTask
        End Get
        Set(ByVal value As DataTable)
            _dtTask = value
        End Set
    End Property


    Public Property SearchTermServiceTask() As String
        Get
            SearchTermServiceTask = _SearchTermServiceTask
        End Get
        Set(ByVal value As String)
            _SearchTermServiceTask = value
        End Set
    End Property

    Public Property CurrentPageServiceTask() As Integer
        Get
            CurrentPageServiceTask = _CurrentPageServiceTask
        End Get
        Set(ByVal value As Integer)
            _CurrentPageServiceTask = value
        End Set
    End Property

    Public ReadOnly Property ResultServiceTask() As Integer
        Get
            ResultServiceTask = _ResultServiceTask
        End Get
    End Property
    Public ReadOnly Property ResultServiceTask1() As String
        Get
            ResultServiceTask1 = _ResultServiceTask1
        End Get
    End Property

    Public Property OrderTermServiceTask() As String
        Get
            OrderTermServiceTask = _OrderTermServiceTask
        End Get
        Set(ByVal value As String)
            _OrderTermServiceTask = value
        End Set
    End Property
    'Service Task Replace'
    Public Property PageServiceTaskReplace As String
        Get
            PageServiceTaskReplace = _PageServiceTaskReplace
        End Get
        Set(ByVal value As String)
            _PageServiceTaskReplace = value
        End Set
    End Property

    Public Property CodeServiceTaskReplace() As String
        Get
            CodeServiceTaskReplace = _CodeServiceTaskReplace
        End Get
        Set(ByVal value As String)
            _CodeServiceTaskReplace = value
        End Set
    End Property
    Public Property QtyReplace() As Int64
        Get
            QtyReplace = _qtyReplace
        End Get
        Set(ByVal value As Int64)
            _qtyReplace = value
        End Set
    End Property

    Public Property TypeServiceTaskReplace() As String
        Get
            TypeServiceTaskReplace = _TypeServiceTaskReplace
        End Get
        Set(ByVal value As String)
            _TypeServiceTaskReplace = value
        End Set
    End Property
    Public Property CodeMachineServiceTaskReplace() As String
        Get
            CodeMachineServiceTaskReplace = _CodeMachineServiceTaskReplace
        End Get
        Set(ByVal value As String)
            _CodeMachineServiceTaskReplace = value
        End Set
    End Property
    Public Property MachineServiceTaskTypeReplace() As String
        Get
            MachineServiceTaskTypeReplace = _MachineServiceTaskTypeReplace
        End Get
        Set(ByVal value As String)
            _MachineServiceTaskTypeReplace = value
        End Set
    End Property
    Public Property DateServiceTaskReplace() As DateTime
        Get
            DateServiceTaskReplace = _DateServiceTaskReplace
        End Get
        Set(ByVal value As DateTime)
            _DateServiceTaskReplace = value
        End Set
    End Property
    Public Property ServiceTaskTypeReplace() As String
        Get
            ServiceTaskTypeReplace = _ServiceTaskTypeReplace
        End Get
        Set(ByVal value As String)
            _ServiceTaskTypeReplace = value
        End Set
    End Property

    Public Property NameMachineServiceTaskReplace() As String
        Get
            NameMachineServiceTaskReplace = _NameMachineServiceTaskReplace
        End Get
        Set(ByVal value As String)
            _NameMachineServiceTaskReplace = value
        End Set
    End Property
    Public Property PICByServiceTaskReplace() As Int64
        Get
            PICByServiceTaskReplace = _PICByServiceTaskReplace
        End Get
        Set(ByVal value As Int64)
            _PICByServiceTaskReplace = value
        End Set
    End Property
    Public Property FkMachineServiceTaskReplace() As Int64
        Get
            FkMachineServiceTaskReplace = _FkMachineServiceTaskReplace
        End Get
        Set(ByVal value As Int64)
            _FkMachineServiceTaskReplace = value
        End Set
    End Property
    Public Property FkPlanServiceTaskReplace() As Int64
        Get
            FkPlanServiceTaskReplace = _PlantTaskReplace
        End Get
        Set(ByVal value As Int64)
            _PlantTaskReplace = value
        End Set
    End Property
    Public Property FkUomServiceTaskReplace() As Int64
        Get
            FkUomServiceTaskReplace = _FkUomTaskReplace
        End Get
        Set(ByVal value As Int64)
            _FkUomTaskReplace = value
        End Set
    End Property
    Public Property FkAreaServiceTaskReplace() As Int64
        Get
            FkAreaServiceTaskReplace = _FkAreaTaskReplace
        End Get
        Set(ByVal value As Int64)
            _FkAreaTaskReplace = value
        End Set
    End Property
    Public Property PkServiceTaskReplace() As Int64
        Get
            PkServiceTaskReplace = _PkServiceTaskReplace
        End Get
        Set(ByVal value As Int64)
            _PkServiceTaskReplace = value
        End Set
    End Property
    Public Property DescriptionServiceTaskReplace() As String
        Get
            DescriptionServiceTaskReplace = _DescriptionServiceTaskReplace
        End Get
        Set(ByVal value As String)
            _DescriptionServiceTaskReplace = value
        End Set
    End Property

    Public Property PICDateServiceTaskReplace() As DateTime
        Get
            PICDateServiceTaskReplace = _PICDateServiceTaskReplace
        End Get
        Set(ByVal value As DateTime)
            _PICDateServiceTaskReplace = value
        End Set
    End Property

    Public Property strSearch1ServiceTaskReplace() As DateTime
        Get
            strSearch1ServiceTaskReplace = _strSearch1ServiceTaskReplace
        End Get
        Set(ByVal value As DateTime)
            _strSearch1ServiceTaskReplace = value
        End Set
    End Property

    Public Property StatusMachineReplace As String
        Get
            StatusMachineReplace = _StatusMachineReplace
        End Get
        Set(ByVal value As String)
            _StatusMachineReplace = value
        End Set
    End Property
    Public Property ItemTaskReplace As Int64
        Get
            ItemTaskReplace = _ItemTaskReplace
        End Get
        Set(ByVal value As Int64)
            _ItemTaskReplace = value
        End Set
    End Property
    Public Property dtTaskReplace As DataTable
        Get
            dtTaskReplace = _dtTaskReplace
        End Get
        Set(ByVal value As DataTable)
            _dtTaskReplace = value
        End Set
    End Property
    Public Property strSearch2ServiceTaskReplace() As String
        Get
            strSearch2ServiceTaskReplace = _strSearch2ServiceTaskReplace
        End Get
        Set(ByVal value As String)
            _strSearch2ServiceTaskReplace = value
        End Set
    End Property

    Public Property SearchTermServiceTaskReplace() As String
        Get
            SearchTermServiceTaskReplace = _SearchTermServiceTaskReplace
        End Get
        Set(ByVal value As String)
            _SearchTermServiceTaskReplace = value
        End Set
    End Property

    Public Property CurrentPageServiceTaskReplace() As Integer
        Get
            CurrentPageServiceTaskReplace = _CurrentPageServiceTaskReplace
        End Get
        Set(ByVal value As Integer)
            _CurrentPageServiceTaskReplace = value
        End Set
    End Property

    Public ReadOnly Property ResultServiceTaskReplace() As Integer
        Get
            ResultServiceTaskReplace = _ResultServiceTaskReplace
        End Get
    End Property
    Public ReadOnly Property ResultServiceTask1Replace() As String
        Get
            ResultServiceTask1Replace = _ResultServiceTask1Replace
        End Get
    End Property

    Public Property OrderTermServiceTaskReplace() As String
        Get
            OrderTermServiceTaskReplace = _OrderTermServiceTaskReplace
        End Get
        Set(ByVal value As String)
            _OrderTermServiceTaskReplace = value
        End Set
    End Property

    'CheckingFeature'
    Public Property Pk_MsCheckingFeature() As Int64
        Get
            Pk_MsCheckingFeature = _Pk_MsCheckingFeature
        End Get
        Set(ByVal value As Int64)
            _Pk_MsCheckingFeature = value
        End Set
    End Property

    Public Property PageCheckingFeature As String
        Get
            PageCheckingFeature = _PageCheckingFeature
        End Get
        Set(ByVal value As String)
            _PageCheckingFeature = value
        End Set
    End Property

    Public Property CheckingFeatureCode() As String
        Get
            CheckingFeatureCode = _CheckingFeatureCode
        End Get
        Set(ByVal value As String)
            _CheckingFeatureCode = value
        End Set
    End Property

    Public Property CheckingFeatureName() As String
        Get
            CheckingFeatureName = _CheckingFeatureName
        End Get
        Set(ByVal value As String)
            _CheckingFeatureName = value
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

    Public Property PICByCheckingFeature() As Int64
        Get
            PICByCheckingFeature = _PICByCheckingFeature
        End Get
        Set(ByVal value As Int64)
            _PICByCheckingFeature = value
        End Set
    End Property

    Public Property DescriptionCheckingFeature() As String
        Get
            DescriptionCheckingFeature = _DescriptionCheckingFeature
        End Get
        Set(ByVal value As String)
            _DescriptionCheckingFeature = value
        End Set
    End Property

    Public Property PICDateCheckingFeature() As DateTime
        Get
            PICDateCheckingFeature = _PICDateCheckingFeature
        End Get
        Set(ByVal value As DateTime)
            _PICDateCheckingFeature = value
        End Set
    End Property

    Public Property strSearch1CheckingFeature() As String
        Get
            strSearch1CheckingFeature = _strSearch1CheckingFeature
        End Get
        Set(ByVal value As String)
            _strSearch1CheckingFeature = value
        End Set
    End Property

    Public Property TypeCheckingFeature As String
        Get
            TypeCheckingFeature = _TypeCheckingFeature
        End Get
        Set(ByVal value As String)
            _TypeCheckingFeature = value
        End Set
    End Property

    Public Property strSearch2CheckingFeature() As String
        Get
            strSearch2CheckingFeature = _strSearch2CheckingFeature
        End Get
        Set(ByVal value As String)
            _strSearch2CheckingFeature = value
        End Set
    End Property

    Public Property SearchTermCheckingFeature() As String
        Get
            SearchTermCheckingFeature = _SearchTermCheckingFeature
        End Get
        Set(ByVal value As String)
            _SearchTermCheckingFeature = value
        End Set
    End Property

    Public Property CurrentPageCheckingFeature() As Integer
        Get
            CurrentPageCheckingFeature = _CurrentPageCheckingFeature
        End Get
        Set(ByVal value As Integer)
            _CurrentPageCheckingFeature = value
        End Set
    End Property

    Public ReadOnly Property ResultCheckingFeature() As Integer
        Get
            ResultCheckingFeature = _ResultCheckingFeature
        End Get
    End Property

    Public Property OrderTermCheckingFeature() As String
        Get
            OrderTermCheckingFeature = _OrderTermCheckingFeature
        End Get
        Set(ByVal value As String)
            _OrderTermCheckingFeature = value
        End Set
    End Property
#End Region
#Region "Retrieve"
    Public Function RetrieveVehicleSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@VehicleCode", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@VehicleName", SqlDbType.VarChar, 50).Value = _strSearch2
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Vehicle_RetrieveBySearch @VehicleCode,@VehicleName, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveVehicleGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VehiclePopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveVehicleGroupSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@VehicleCode", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@VehicleName", SqlDbType.VarChar, 50).Value = _strSearch2
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "VehiclePopUpAll_RetrieveSearch @VehicleCode,@VehicleName, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveVehicle(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            If _VehicleCode <> "" Then
                SqlCmd.Parameters.Add("@VehicleCode", SqlDbType.VarChar, 10).Value = _VehicleCode
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "Vehicle_SearchByCode @VehicleCode"
            Else
                SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
                SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
                SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "Vehicle_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function VehicleViewXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Vehicle_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveVehicleSearchXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@VehicleCode", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@VehicleName", SqlDbType.VarChar, 50).Value = _strSearch2
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Vehicle_RetrieveBySearchXLS @VehicleCode,@VehicleName, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function CheckVehicle(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@VehicleCode", SqlDbType.VarChar, 50).Value = _VehicleCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Vehicle_Check @VehicleCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_MsVehicle")) Then _Result = SqlDr("Pk_MsVehicle")
                _Pk_MsVehicle = SqlDr("Pk_MsVehicle")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveVehicleByPk(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsVehicle
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Vehicle_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("VehicleCode")) Then _VehicleCode = dr("VehicleCode")
                If Not IsDBNull(dr("FkAsset")) Then _FkAsset = dr("FkAsset")
                If Not IsDBNull(dr("AssetRegistrationCode")) Then _AssetCode = dr("AssetRegistrationCode")
                If Not IsDBNull(dr("AssetRegistrationName")) Then _AssetName = dr("AssetRegistrationName")
                If Not IsDBNull(dr("KMVehicle")) Then _KMVehicle = dr("KMVehicle")
                If Not IsDBNull(dr("Description")) Then _DescriptionVehicle = dr("Description")

            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    'Fixed Asset'
    Public Function RetrieveFASearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FixedAssetName", SqlDbType.VarChar, 50).Value = _strSearch1FA
            SqlCmd.Parameters.Add("@FixedAssetCode", SqlDbType.VarChar, 50).Value = _strSearch2FA
            'SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.VarChar, 50).Value = _strSearch2

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermFA
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageFA
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermFA
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "FixedAsset_RetrieveBySearch @FixedAssetCode,@FixedAssetName, @SearchTerm, @CurrentPage, @OrderTerm"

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

    Public Function RetrieveFA(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            If _VehicleCode <> "" Then
                SqlCmd.Parameters.Add("@FixxedAssetCode", SqlDbType.VarChar, 10).Value = _FixedAssetCode
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "FixedAsset_SearchByCode @FixxedAssetCode"
            Else
                SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermFA
                SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageFA
                SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermFA
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "FixedAsset_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function CheckFA(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FixedAssetCode", SqlDbType.VarChar, 50).Value = _FixedAssetCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FixedAsset_Check @FixedAssetCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_MsFixedAsset")) Then _Result = SqlDr("Pk_MsFixedAsset")
                _Pk_MsVehicle = SqlDr("Pk_MsFixedAsset")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveFAs(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            If _VehicleCode <> "" Then
                SqlCmd.Parameters.Add("@FixedAssetCode", SqlDbType.VarChar, 10).Value = _FixedAssetCode
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "FixedAsset_SearchByCode @FixedAssetCode"
            Else
                SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermFA
                SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageFA
                SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermFA
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "FixedAsset_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"

            End If

            SqlCmd.Connection = SqlConn
            SqlConn.Close()
            SqlConn.Open()
            dr = SqlCmd.ExecuteReader()
            dt.Load(dr)
            If dt.Rows.Count > 0 Then
                FACode = dt.Rows(0).Item("Code_FixedAsset").ToString
                FAName = dt.Rows(0).Item("Name_FixedAsset").ToString
                DescriptionFA = dt.Rows(0).Item("Description_FixedAsset").ToString
            End If
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    'Schedule Service'
    Public Function ScheduleService_GetLastRunningNumber(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ssForm", SqlDbType.VarChar, 10).Value = _FkCreatorUserScheduleService
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ScheduleService_GetLastRunningNumber @ssForm"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultScheduleService1 = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveScheduleServiceSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1ScheduleService
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _strSearch2ScheduleService

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermScheduleService
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageScheduleService
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermScheduleService
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "ScheduleService_RetrieveBySearch @Code,@Name, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveScheduleServiceSearchXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1ScheduleService
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _strSearch2ScheduleService

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermScheduleService
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageScheduleService
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermScheduleService
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "ScheduleService_RetrieveBySearchXLS @Code,@Name, @SearchTerm, @CurrentPage, @OrderTerm"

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

    Public Function RetrieveScheduleService(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            'If _VehicleCode <> "" Then
            '    SqlCmd.Parameters.Add("@FixxedAssetCode", SqlDbType.VarChar, 10).Value = _CodeAsset
            '    SqlCmd.CommandType = CommandType.Text
            '    SqlCmd.CommandText = "ScheduleService_SearchByCode @FixxedAssetCode"
            'Else
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermScheduleService
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageScheduleService
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermScheduleService
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ScheduleService_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            'End If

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
    Public Function RetrieveScheduleServiceXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            'If _VehicleCode <> "" Then
            '    SqlCmd.Parameters.Add("@FixxedAssetCode", SqlDbType.VarChar, 10).Value = _CodeAsset
            '    SqlCmd.CommandType = CommandType.Text
            '    SqlCmd.CommandText = "ScheduleService_SearchByCode @FixxedAssetCode"
            'Else
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermScheduleService
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageScheduleService
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermScheduleService
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ScheduleService_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"
            'End If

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

    Public Function CheckScheduleService(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FixedAssetCode", SqlDbType.BigInt).Value = _PkScheduleService
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ScheduleService_Check @FixedAssetCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_TrScheduleServiceHeader")) Then _Result = SqlDr("Pk_TrScheduleServiceHeader")
                _PkScheduleService = SqlDr("Pk_TrScheduleServiceHeader")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveScheduleServices(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkScheduleService
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ScheduleService_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("ScheduleServiceCode")) Then _ScheduleCode = dr("ScheduleServiceCode")
                'If Not IsDBNull(dr("CodeAsset")) Then _CodeAsset = dr("CodeAsset")
                If Not IsDBNull(dr("ServiceAsset")) Then _AssetScheduleService = dr("ServiceAsset")
                If Not IsDBNull(dr("TypeService")) Then _TypeService = dr("TypeService")
                If Not IsDBNull(dr("PeriodService")) Then _PeriodScheduleService = dr("PeriodService")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveDetilScheduleService2(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkScheduleService
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ScheduleService_RetrieveByPk @Pk"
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
    Public Function RetrieveDetilScheduleService1(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkScheduleService
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ScheduleService_RetrieveByPk @Pk"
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
    Public Function RetrieveDetilScheduleService3(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkScheduleService
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ScheduleService_RetrieveByPk @Pk"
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
    'Service Task Replace'
    Public Function RetrieveServiceTaskReplace(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermServiceTaskReplace
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageServiceTaskReplace
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermServiceTaskReplace
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ServiceTask_RetrieveAllReplace @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveServiceTaskReplaceSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Period", SqlDbType.DateTime).Value = _strSearch1ServiceTaskReplace
            SqlCmd.Parameters.Add("@Age", SqlDbType.VarChar, 10).Value = _strSearch2ServiceTaskReplace
            'SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.VarChar, 50).Value = _strSearch2

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermServiceTaskReplace
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageServiceTaskReplace
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermServiceTaskReplace
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "ServiceTask_RetrieveBySearchReplace @Period,@Age, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function ServiceTaskReplace_GetLastRunningNumber(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Replace", SqlDbType.VarChar, 10).Value = _PlantTaskReplace
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ServiceTask_GetLastRunningNumberReplace @Replace"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultServiceTask1Replace = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveDetilServiceTaskReplace(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkServiceTaskReplace
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ServiceTask_RetrieveByPkDetailReplace @Pk"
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
    Public Function RetrieveServicesTaskReplace(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkServiceTaskReplace
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ServiceTask_RetrieveByPkReplace @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("CodeServiceTask")) Then _CodeServiceTaskReplace = dr("CodeServiceTask")
                If Not IsDBNull(dr("DateServiceTask")) Then _DateServiceTaskReplace = dr("DateServiceTask")
                If Not IsDBNull(dr("Fk_Machine")) Then _FkMachineServiceTaskReplace = dr("Fk_Machine")
                If Not IsDBNull(dr("MachineType")) Then _MachineServiceTaskTypeReplace = dr("MachineType")
                If Not IsDBNull(dr("MachineCode")) Then _CodeMachineServiceTaskReplace = dr("MachineCode")
                If Not IsDBNull(dr("MachineName")) Then _NameMachineServiceTaskReplace = dr("MachineName")
                If Not IsDBNull(dr("TypeServiceTask")) Then _ServiceTaskTypeReplace = dr("TypeServiceTask")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    'Service Task'
    Public Function ServiceTask_GetLastRunningNumber(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@TaskForm", SqlDbType.VarChar, 10).Value = _PlantTask
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ServiceTask_GetLastRunningNumber @TaskForm"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultServiceTask1 = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveServiceTaskSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FixedAssetDate", SqlDbType.VarChar, 50).Value = _strSearch1ServiceTask

            SqlCmd.Parameters.Add("@FixedAssetCode", SqlDbType.VarChar, 50).Value = _strSearch2ServiceTask
            'SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.VarChar, 50).Value = _strSearch2

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermServiceTask
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageServiceTask
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermServiceTask
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "ServiceTask_RetrieveBySearch @FixedAssetDate,@FixedAssetCode,@SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveDetilServiceTask(ByRef dsDataDetail1 As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkServiceTask
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ServiceTask_RetrieveByPkDetail @Pk"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsDataDetail1)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveDetilServiceTaskReplace(ByRef dsData As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkServiceTask
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ServiceTask_RetrieveByPkDetailReplace @Pk"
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
    Public Function RetrieveServiceTask(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            If _CodeServiceTask <> "" Then
                SqlCmd.Parameters.Add("@FixxedAssetCode", SqlDbType.VarChar, 10).Value = _CodeServiceTask
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "ServiceTask_SearchByCode @FixxedAssetCode"
            Else
                SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermServiceTask
                SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageServiceTask
                SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermServiceTask
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "ServiceTask_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function CheckServiceTask(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FixedAssetCode", SqlDbType.BigInt).Value = _PkServiceTask
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ServiceTask_Check @FixedAssetCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_TrServiceTaskHeader")) Then _Result = SqlDr("Pk_TrServiceTaskHeader")
                _PkServiceTask = SqlDr("Pk_TrServiceTaskHeader")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveServicesTask(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkServiceTask
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ServiceTask_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("CodeServiceTask")) Then _CodeServiceTask = dr("CodeServiceTask")
                If Not IsDBNull(dr("DateServiceTask")) Then _DateServiceTask = dr("DateServiceTask")
                If Not IsDBNull(dr("Fk_Machine")) Then _FkMachineServiceTask = dr("Fk_Machine")
                If Not IsDBNull(dr("MachineType")) Then _MachineServiceTaskType = dr("MachineType")
                If Not IsDBNull(dr("MachineCode")) Then _CodeMachineServiceTask = dr("MachineCode")
                If Not IsDBNull(dr("AssetRegistrationName")) Then _NameMachineServiceTask = dr("AssetRegistrationName")
                If Not IsDBNull(dr("Fk_PlantService")) Then _PlantTask = dr("Fk_PlantService")
                If Not IsDBNull(dr("BranchCode")) Then _PlantNameTask = dr("BranchCode")
                If Not IsDBNull(dr("TypeServiceTask")) Then _ServiceTaskType = dr("TypeServiceTask")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    'Checking Parameter'
    Public Function RetrieveCheckingFeatureSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@CheckingCode", SqlDbType.VarChar, 50).Value = _strSearch1CheckingFeature
            SqlCmd.Parameters.Add("@CheckingName", SqlDbType.VarChar, 50).Value = _strSearch2CheckingFeature
            'SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.VarChar, 50).Value = _strSearch2

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCheckingFeature
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCheckingFeature
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCheckingFeature
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "CheckingFeature_RetrieveBySearch @CheckingCode,@CheckingName, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveCheckingFeatureGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCheckingFeature
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCheckingFeature
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCheckingFeature
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CheckingFeaturePopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveCheckingFeature(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            If _CheckingFeatureCode <> "" Then
                SqlCmd.Parameters.Add("@CheckingCode", SqlDbType.VarChar, 10).Value = _CheckingFeatureCode
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "CheckingFeature_SearchByCode @CheckingCode"
            Else
                SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCheckingFeature
                SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCheckingFeature
                SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCheckingFeature
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "CheckingFeature_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function CheckCheckingFeature(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@CheckingFeatureCode", SqlDbType.VarChar, 50).Value = _CheckingFeatureCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CheckingFeature_Check @CheckingFeatureCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_MsCheckingFeature")) Then _ResultCheckingFeature = SqlDr("Pk_MsCheckingFeature")
                _Pk_MsCheckingFeature = SqlDr("Pk_MsCheckingFeature")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveCheckingFeatures(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            If _CheckingFeatureCode <> "" Then
                SqlCmd.Parameters.Add("@CheckingFeatureCode", SqlDbType.VarChar, 10).Value = _CheckingFeatureCode
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "CheckingFeature_SearchByCode @CheckingFeatureCode"
            Else
                SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCheckingFeature
                SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCheckingFeature
                SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCheckingFeature
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "CheckingFeature_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"

            End If

            SqlCmd.Connection = SqlConn
            SqlConn.Close()
            SqlConn.Open()
            dr = SqlCmd.ExecuteReader()
            'dsData.Tables(0).Load(dr)
            dt.Load(dr)
            'Dim SqlDa As New SqlDataAdapter(SqlCmd)
            'SqlDa.Fill(dsData)
            If dt.Rows.Count > 0 Then
                CheckingFeatureCode = dt.Rows(0).Item("CheckingCode").ToString
                CheckingFeatureName = dt.Rows(0).Item("CheckingName").ToString
                DescriptionCheckingFeature = dt.Rows(0).Item("Description").ToString
            End If
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveCheckingFeaturebypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsCheckingFeature
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CheckingFeature_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                'If Not IsDBNull(SqlDr("Pk_MsCheckingParam")) Then _Pk_MsCheckingParam = SqlDr("Pk_MsCheckingParam")
                If Not IsDBNull(SqlDr("CheckingFeatureCode")) Then _CheckingFeatureCode = SqlDr("CheckingFeatureCode")
                If Not IsDBNull(SqlDr("CheckingFeatureName")) Then _CheckingFeatureName = SqlDr("CheckingFeatureName")
                If Not IsDBNull(SqlDr("Fk_MsItemParent")) Then _Fk_MsItemParent = SqlDr("Fk_MsItemParent")
                If Not IsDBNull(SqlDr("ItemParentCode")) Then _ItemParentCode = SqlDr("ItemParentCode")
                If Not IsDBNull(SqlDr("ItemParentName")) Then _ItemParentName = SqlDr("ItemParentName")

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
    'Service Task Replace'
    Public Function CreateServiceTaskReplace(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Status", SqlDbType.VarChar, 10).Value = _StatusMachineReplace
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 20).Value = _CodeServiceTaskReplace
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _DateServiceTaskReplace
            SqlCmd.Parameters.Add("@FkMachine", SqlDbType.BigInt).Value = _FkMachineServiceTaskReplace
            SqlCmd.Parameters.Add("@CodeMachine", SqlDbType.VarChar, 30).Value = _CodeMachineServiceTaskReplace
            SqlCmd.Parameters.Add("@NameMachine", SqlDbType.VarChar, 50).Value = _NameMachineServiceTaskReplace
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 10).Value = _ServiceTaskTypeReplace
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByServiceTaskReplace
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ServiceTask_InsertReplace @Status, @Code, @Date, @FkMachine, @CodeMachine, @NameMachine, @Type, @PIC"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkServiceTaskReplace = SqlDr("Result")
            End While

            SqlDr.Close()

            For i As Integer = 0 To _dtTask.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkServiceTask", SqlDbType.BigInt).Value = _PkServiceTaskReplace
                SqlCmd.Parameters.Add("@ItemCode", SqlDbType.BigInt).Value = _ItemTaskReplace
                SqlCmd.Parameters.Add("@ItemName", SqlDbType.VarChar, 50).Value = _dtTask.Rows(i).Item("NameItem").ToString
                SqlCmd.Parameters.Add("@Qty", SqlDbType.BigInt).Value = _dtTask.Rows(i).Item("Qty")
                SqlCmd.Parameters.Add("@FkUom", SqlDbType.BigInt).Value = _FkUomTaskReplace
                SqlCmd.Parameters.Add("@Time", SqlDbType.VarChar, 20).Value = _dtTask.Rows(i).Item("TimeService").ToString
                SqlCmd.Parameters.Add("@Last", SqlDbType.DateTime).Value = _dtTask.Rows(i).Item("LastServiceDate").ToString
                SqlCmd.Parameters.Add("@Age", SqlDbType.VarChar, 15).Value = _dtTask.Rows(i).Item("AgePart").ToString
                SqlCmd.Parameters.Add("@FkArea", SqlDbType.BigInt).Value = _FkAreaTaskReplace
                SqlCmd.Parameters.Add("@Status", SqlDbType.VarChar, 30).Value = _dtTask.Rows(i).Item("StatusPart").ToString
                SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _dtTask.Rows(i).Item("Description").ToString
                ' SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByServiceTask
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "ServiceTask_InsertDetailReplace @FkServiceTask, @ItemCode, @ItemName, @Qty,@FkUom,@Time,@Last,@Age,@FkArea,@Status,@Description"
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
    'Service Task'
    Public Function CreateServiceTask(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 20).Value = _CodeServiceTask
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _DateServiceTask
            SqlCmd.Parameters.Add("@FkMachine", SqlDbType.BigInt).Value = _FkMachineServiceTask
            SqlCmd.Parameters.Add("@CodeMachine", SqlDbType.VarChar, 30).Value = _CodeMachineServiceTask
            SqlCmd.Parameters.Add("@NameMachine", SqlDbType.VarChar, 50).Value = _NameMachineServiceTask
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 10).Value = _ServiceTaskType
            SqlCmd.Parameters.Add("@FkPlant", SqlDbType.BigInt).Value = _PlantTask
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByServiceTask
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ServiceTask_Insert @Code, @Date, @FkMachine, @CodeMachine, @NameMachine, @Type,@FkPlant, @PIC"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkServiceTask = SqlDr("Result")
            End While

            SqlDr.Close()

            If _ServiceTaskType = "Hour" Then
                For i As Integer = 0 To _dtTask.Rows.Count - 1
                    If Not String.IsNullOrEmpty(_dtTask.Rows(i).Item("ItemName").ToString) Then
                        SqlCmd.Parameters.Clear()
                        'SqlCmd.Parameters.Add("@FkServiceTask", SqlDbType.BigInt).Value = _PkServiceTask
                        'SqlCmd.Parameters.Add("@ItemCode", SqlDbType.BigInt).Value = _ItemTask
                        'SqlCmd.Parameters.Add("@ItemName", SqlDbType.VarChar, 50).Value = _dtTask.Rows(i).Item("ItemName").ToString
                        'SqlCmd.Parameters.Add("@Quantity", SqlDbType.BigInt).Value = _dtTask.Rows(i).Item("Quantity")
                        'SqlCmd.Parameters.Add("@FkUom", SqlDbType.BigInt).Value = _FkUomTask
                        'SqlCmd.Parameters.Add("@Time", SqlDbType.Int).Value = _dtTask.Rows(i).Item("TimeService")
                        'SqlCmd.Parameters.Add("@Last", SqlDbType.DateTime).Value = _dtTask.Rows(i).Item("LastServiceDate").ToString
                        'SqlCmd.Parameters.Add("@Age", SqlDbType.VarChar, 15).Value = _dtTask.Rows(i).Item("AgePart").ToString
                        ''SqlCmd.Parameters.Add("@FkArea", SqlDbType.BigInt).Value = _dtTask.Rows(i).Item("Fk_Location")
                        'SqlCmd.Parameters.Add("@FkArea", SqlDbType.BigInt).Value = _FkAreaTask
                        'SqlCmd.Parameters.Add("@Status", SqlDbType.VarChar, 30).Value = _dtTask.Rows(i).Item("StatusPart").ToString
                        'SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _dtTask.Rows(i).Item("Description").ToString
                        ''SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByScheduleService

                        'SqlCmd.CommandType = CommandType.Text
                        'SqlCmd.CommandText = "ServiceTask_InsertDetail @FkServiceTask, @ItemCode, @ItemName, @Quantity,@FkUom,@Time,@Last,@Age,@FkArea,@Status,@Description"
                        'SqlCmd.Connection = SqlConn
                        'SqlCmd.ExecuteNonQuery()
                        '--------------------------------------------------------------------------------------------------------------------------------------------------------
                        SqlCmd.Parameters.Add("@FkServiceTask", SqlDbType.BigInt).Value = _PkServiceTask
                        SqlCmd.Parameters.Add("@ItemCode", SqlDbType.BigInt).Value = _ItemTask
                        SqlCmd.Parameters.Add("@ItemName", SqlDbType.VarChar, 50).Value = _dtTask.Rows(i).Item("ItemName").ToString
                        SqlCmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = _dtTask.Rows(i).Item("Quantity")
                        SqlCmd.Parameters.Add("@FkUom", SqlDbType.BigInt).Value = _FkUomTask
                        SqlCmd.Parameters.Add("@Time", SqlDbType.Int).Value = _dtTask.Rows(i).Item("TimeService")
                        SqlCmd.Parameters.Add("@Last", SqlDbType.DateTime).Value = _dtTask.Rows(i).Item("LastServiceDate").ToString
                        SqlCmd.Parameters.Add("@Age", SqlDbType.VarChar, 15).Value = _dtTask.Rows(i).Item("AgePart").ToString
                        SqlCmd.Parameters.Add("@FkArea", SqlDbType.BigInt).Value = _FkAreaTask
                        SqlCmd.Parameters.Add("@Status", SqlDbType.VarChar, 30).Value = _dtTask.Rows(i).Item("StatusPart").ToString
                        SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _dtTask.Rows(i).Item("Description").ToString
                        'SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByScheduleService

                        SqlCmd.CommandType = CommandType.Text
                        SqlCmd.CommandText = "ServiceTask_InsertDetail @FkServiceTask, @ItemCode, @ItemName, @Quantity,@FkUom,@Time,@Last,@Age,@FkArea,@Status,@Description"
                        SqlCmd.Connection = SqlConn
                        SqlCmd.ExecuteNonQuery()
                    End If
                Next
            ElseIf _ServiceTaskType = "Shot" Then
                For i As Integer = 0 To _dtTask.Rows.Count - 1
                    If Not String.IsNullOrEmpty(_dtTask.Rows(i).Item("ItemName").ToString) Then
                        SqlCmd.Parameters.Clear()
                        SqlCmd.Parameters.Add("@FkServiceTask", SqlDbType.BigInt).Value = _PkServiceTask
                        SqlCmd.Parameters.Add("@ItemCode", SqlDbType.BigInt).Value = _ItemTask
                        SqlCmd.Parameters.Add("@ItemName", SqlDbType.VarChar, 50).Value = _dtTask.Rows(i).Item("ItemName").ToString
                        SqlCmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = _dtTask.Rows(i).Item("Quantity")
                        SqlCmd.Parameters.Add("@FkUom", SqlDbType.BigInt).Value = _FkUomTask
                        SqlCmd.Parameters.Add("@Time", SqlDbType.Int).Value = _dtTask.Rows(i).Item("TimeService")
                        SqlCmd.Parameters.Add("@Last", SqlDbType.DateTime).Value = _dtTask.Rows(i).Item("LastServiceDate").ToString
                        SqlCmd.Parameters.Add("@Age", SqlDbType.VarChar, 15).Value = _dtTask.Rows(i).Item("AgePart").ToString
                        SqlCmd.Parameters.Add("@FkArea", SqlDbType.BigInt).Value = _FkAreaTask
                        SqlCmd.Parameters.Add("@Status", SqlDbType.VarChar, 30).Value = _dtTask.Rows(i).Item("StatusPart").ToString
                        SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _dtTask.Rows(i).Item("Description").ToString
                        'SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByScheduleService

                        SqlCmd.CommandType = CommandType.Text
                        SqlCmd.CommandText = "ServiceTask_InsertDetail @FkServiceTask, @ItemCode, @ItemName, @Quantity,@FkUom,@Time,@Last,@Age,@FkArea,@Status,@Description"
                        SqlCmd.Connection = SqlConn
                        SqlCmd.ExecuteNonQuery()
                    End If
                Next
            ElseIf _ServiceTaskType = "KM" Then
                For i As Integer = 0 To _dtTask.Rows.Count - 1
                    If Not String.IsNullOrEmpty(_dtTask.Rows(i).Item("ItemName").ToString) Then
                        SqlCmd.Parameters.Clear()
                        SqlCmd.Parameters.Add("@FkServiceTask", SqlDbType.BigInt).Value = _PkServiceTask
                        SqlCmd.Parameters.Add("@ItemCode", SqlDbType.BigInt).Value = _ItemTask
                        SqlCmd.Parameters.Add("@ItemName", SqlDbType.VarChar, 50).Value = _dtTask.Rows(i).Item("ItemName").ToString
                        SqlCmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = _dtTask.Rows(i).Item("Quantity")
                        SqlCmd.Parameters.Add("@FkUom", SqlDbType.BigInt).Value = _FkUomTask
                        SqlCmd.Parameters.Add("@Time", SqlDbType.Int).Value = _dtTask.Rows(i).Item("TimeService")
                        SqlCmd.Parameters.Add("@Last", SqlDbType.DateTime).Value = _dtTask.Rows(i).Item("LastServiceDate").ToString
                        SqlCmd.Parameters.Add("@Age", SqlDbType.VarChar, 15).Value = _dtTask.Rows(i).Item("AgePart").ToString
                        SqlCmd.Parameters.Add("@FkArea", SqlDbType.BigInt).Value = _FkAreaTask
                        SqlCmd.Parameters.Add("@Status", SqlDbType.VarChar, 30).Value = _dtTask.Rows(i).Item("StatusPart").ToString
                        SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _dtTask.Rows(i).Item("Description").ToString
                        'SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByScheduleService

                        SqlCmd.CommandType = CommandType.Text
                        SqlCmd.CommandText = "ServiceTask_InsertDetail @FkServiceTask, @ItemCode, @ItemName, @Quantity,@FkUom,@Time,@Last,@Age,@FkArea,@Status,@Description"
                        SqlCmd.Connection = SqlConn
                        SqlCmd.ExecuteNonQuery()
                    End If
                Next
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
    'Schedule Service'
    Public Function CreateScheduleService(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim Sqldr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@ServiceCode", SqlDbType.VarChar, 20).Value = _ScheduleCode
            'SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _CodeAsset
            SqlCmd.Parameters.Add("@AssetSchedule", SqlDbType.VarChar, 25).Value = _AssetScheduleService
            'SqlCmd.Parameters.Add("@Machine", SqlDbType.VarChar, 50).Value = _MachineScheduleService
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 5).Value = _TypeService
            SqlCmd.Parameters.Add("@Period", SqlDbType.VarChar, 50).Value = _PeriodScheduleService
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByScheduleService

            SqlCmd.CommandText = "ScheduleService_Insert @ServiceCode,@AssetSchedule,@Type,@Period,@PIC"
            SqlCmd.Connection = SqlConn
            Sqldr = SqlCmd.ExecuteReader()

            While Sqldr.Read
                If Not IsDBNull(Sqldr("Result")) Then _PkScheduleService = Sqldr("Result")
            End While

            Sqldr.Close()

            If _PeriodScheduleService = "Time / Day" Then
                For i As Integer = 0 To _dtDay.Rows.Count - 1
                    If Not String.IsNullOrEmpty(_dtDay.Rows(i).Item("AssetCode").ToString) Then
                        SqlCmd.Parameters.Clear()
                        SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _PkScheduleService
                        SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 20).Value = _dtDay.Rows(i).Item("AssetCode").ToString
                        SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _dtDay.Rows(i).Item("NameAsset").ToString
                        SqlCmd.Parameters.Add("@Desc", SqlDbType.VarChar, 200).Value = _dtDay.Rows(i).Item("DescService").ToString

                        If _dtDay.Rows(i).Item("TimeService").ToString.Length <= 2 Then
                            SqlCmd.Parameters.Add("@TimeService", SqlDbType.VarChar, 2).Value = _dtDay.Rows(i).Item("TimeService").ToString
                        Else
                            SqlCmd.Parameters.Add("@TimeService", SqlDbType.VarChar, 2).Value = _dtDay.Rows(i).Item("TimeService").ToString.Substring(0, 2)
                        End If

                        SqlCmd.Parameters.Add("@Time", SqlDbType.VarChar, 10).Value = _dtDay.Rows(i).Item("Time").ToString
                        SqlCmd.Parameters.Add("@KM", SqlDbType.VarChar, 10).Value = _dtDay.Rows(i).Item("KM").ToString
                        SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _dtDay.Rows(i).Item("PlanService").ToString
                        SqlCmd.Parameters.Add("@Actual", SqlDbType.DateTime).Value = _dtDay.Rows(i).Item("ActualService").ToString
                        'SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByScheduleService

                        SqlCmd.CommandType = CommandType.Text
                        SqlCmd.CommandText = "ScheduleServiceDetail_Insert @FkBranch, @Code,@Name, @Desc, @TimeService, @Time, @KM, @Date, @Actual"
                        SqlCmd.Connection = SqlConn
                        SqlCmd.ExecuteNonQuery()
                    End If
                Next
            ElseIf _PeriodScheduleService = "Hour / Shot" Then
                For i As Integer = 0 To _dtHour.Rows.Count - 1
                    If Not String.IsNullOrEmpty(_dtHour.Rows(i).Item("AssetCode1").ToString) Then
                        SqlCmd.Parameters.Clear()
                        SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _PkScheduleService
                        SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 20).Value = _dtHour.Rows(i).Item("AssetCode1").ToString
                        SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _dtHour.Rows(i).Item("NameAsset1").ToString
                        SqlCmd.Parameters.Add("@Desc", SqlDbType.VarChar, 200).Value = _dtHour.Rows(i).Item("DescService1").ToString

                        If _dtHour.Rows(i).Item("TimeService1").ToString.Length <= 2 Then
                            SqlCmd.Parameters.Add("@TimeService", SqlDbType.VarChar, 2).Value = _dtHour.Rows(i).Item("TimeService1").ToString
                        Else
                            SqlCmd.Parameters.Add("@TimeService", SqlDbType.VarChar, 2).Value = _dtHour.Rows(i).Item("TimeService1").ToString.Substring(0, 2)
                        End If

                        SqlCmd.Parameters.Add("@Time", SqlDbType.VarChar, 10).Value = _dtHour.Rows(i).Item("Time1").ToString
                        SqlCmd.Parameters.Add("@KM", SqlDbType.VarChar, 10).Value = _dtHour.Rows(i).Item("KM1").ToString
                        SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _dtHour.Rows(i).Item("PlanService1").ToString
                        SqlCmd.Parameters.Add("@Actual", SqlDbType.DateTime).Value = _dtHour.Rows(i).Item("ActualService1").ToString
                        'SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByScheduleService

                        SqlCmd.CommandType = CommandType.Text
                        SqlCmd.CommandText = "ScheduleServiceDetail_Insert @FkBranch, @Code, @Name, @Desc, @TimeService, @Time, @KM, @Date, @Actual"
                        SqlCmd.Connection = SqlConn
                        SqlCmd.ExecuteNonQuery()
                    End If
                Next
            ElseIf _PeriodScheduleService = "KM + Time" Then
                For i As Integer = 0 To _dtKM.Rows.Count - 1
                    If Not String.IsNullOrEmpty(_dtKM.Rows(i).Item("AssetCode2").ToString) Then
                        SqlCmd.Parameters.Clear()
                        SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _PkScheduleService
                        SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 20).Value = _dtKM.Rows(i).Item("AssetCode2").ToString
                        SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _dtKM.Rows(i).Item("NameAsset2").ToString
                        SqlCmd.Parameters.Add("@Desc", SqlDbType.VarChar, 200).Value = _dtKM.Rows(i).Item("DescService2").ToString

                        If _dtKM.Rows(i).Item("TimeService2").ToString.Length <= 2 Then
                            SqlCmd.Parameters.Add("@TimeService", SqlDbType.VarChar, 2).Value = _dtKM.Rows(i).Item("TimeService2").ToString
                        Else
                            SqlCmd.Parameters.Add("@TimeService", SqlDbType.VarChar, 2).Value = _dtKM.Rows(i).Item("TimeService2").ToString.Substring(0, 2)
                        End If

                        SqlCmd.Parameters.Add("@Time", SqlDbType.VarChar, 10).Value = _dtKM.Rows(i).Item("Time2").ToString
                        SqlCmd.Parameters.Add("@KM", SqlDbType.VarChar, 10).Value = _dtKM.Rows(i).Item("KM2").ToString
                        SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _dtKM.Rows(i).Item("PlanService2").ToString
                        SqlCmd.Parameters.Add("@Actual", SqlDbType.DateTime).Value = _dtKM.Rows(i).Item("ActualService2").ToString
                        'SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByScheduleService

                        SqlCmd.CommandType = CommandType.Text
                        SqlCmd.CommandText = "ScheduleServiceDetail_Insert @FkBranch, @Code, @Name, @Desc, @TimeService, @Time, @KM, @Date, @Actual"
                        SqlCmd.Connection = SqlConn
                        SqlCmd.ExecuteNonQuery()
                    End If
                Next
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
    Public Function CreateVehicle(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@VehicleCode", SqlDbType.VarChar, 50).Value = _VehicleCode
            SqlCmd.Parameters.Add("@Asset", SqlDbType.BigInt).Value = _FkAsset
            SqlCmd.Parameters.Add("@KM", SqlDbType.Decimal).Value = _KMVehicle
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _DescriptionVehicle
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBy
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Vehicle_Insert @VehicleCode,@Asset,@KM,@Description,@PIC"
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
    'Fixed Asset'
    Public Function CreateFA(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc

            SqlCmd.Parameters.Add("@FixedAssetCode", SqlDbType.VarChar, 50).Value = _FixedAssetCode
            SqlCmd.Parameters.Add("@FixedAssetName", SqlDbType.VarChar, -1).Value = _FixedAssetName
            SqlCmd.Parameters.Add("@DateFA", SqlDbType.DateTime).Value = _DateFA
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@LastStat", SqlDbType.VarChar, 50).Value = _laststat
            SqlCmd.Parameters.Add("@AcqPrice", SqlDbType.BigInt).Value = _acqprice
            SqlCmd.Parameters.Add("@BenPeriod", SqlDbType.BigInt).Value = _benperiod
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByFA
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 50).Value = _DescriptionFixedAsset
            SqlCmd.Parameters.Add("@Despreciate", SqlDbType.BigInt).Value = _Descpreciate
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FixedAsset_Insert @FixedAssetCode,@FixedAssetName,@DateFA,@FkBranch,@LastStat,@AcqPrice,@BenPeriod, @PIC,@Description,@Despreciate" ', @PICBranch, @PICPosition"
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

    'Checking Parameter'
    Public Function CreateCheckingFeature(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@CheckingFeatureCode", SqlDbType.VarChar, 50).Value = _CheckingFeatureCode
            SqlCmd.Parameters.Add("@CheckingFeatureName", SqlDbType.VarChar, 50).Value = _CheckingFeatureName
            SqlCmd.Parameters.Add("@ItemParent", SqlDbType.BigInt).Value = _Fk_MsItemParent
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByCheckingFeature
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CheckingFeature_Insert @CheckingFeatureCode,@CheckingFeatureName,@ItemParent, @PIC" ', @PICBranch, @PICPosition"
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
    'Service Task'
    Public Function EditServiceTask(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkServiceTask
            SqlCmd.Parameters.Add("@Status", SqlDbType.VarChar, 20).Value = _StatusMachine
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 20).Value = _CodeServiceTask
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _DateServiceTask
            SqlCmd.Parameters.Add("@FkMachine", SqlDbType.BigInt).Value = _FkMachineServiceTask
            SqlCmd.Parameters.Add("@CodeMachine", SqlDbType.VarChar, 30).Value = _CodeMachineServiceTask
            SqlCmd.Parameters.Add("@NameMachine", SqlDbType.VarChar, 50).Value = _NameMachineServiceTask
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 10).Value = _ServiceTaskType
            SqlCmd.Parameters.Add("@FkPlant", SqlDbType.BigInt).Value = _PlantTask
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByServiceTask
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ServiceTask_Edit @Pk, @Status,@Code, @Date, @FkMachine, @CodeMachine, @NameMachine, @Type, @FkPlant,@PIC"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkServiceTask = SqlDr("Result")
            End While

            SqlDr.Close()


            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FK_TrServiceTaskHeader", SqlDbType.BigInt).Value = _PkServiceTask
            SqlCmd.Parameters.Add("@DocNo", SqlDbType.VarChar).Value = _CodeServiceTask
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ServiceTaskDetail_Delete @FK_TrServiceTaskHeader, @DocNo"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            If _ServiceTaskType = "Hour" Then
                For i As Integer = 0 To _dtTaskReplace.Rows.Count - 1
                    If Not String.IsNullOrEmpty(_dtTaskReplace.Rows(i).Item("NameItem").ToString) Then
                        SqlCmd.Parameters.Clear()
                        SqlCmd.Parameters.Add("@FkServiceTask", SqlDbType.BigInt).Value = _PkServiceTask
                        SqlCmd.Parameters.Add("@ItemCode", SqlDbType.BigInt).Value = _dtTaskReplace.Rows(i).Item("Fk_item")
                        SqlCmd.Parameters.Add("@ItemName", SqlDbType.VarChar, 50).Value = _dtTaskReplace.Rows(i).Item("NameItem").ToString
                        SqlCmd.Parameters.Add("@Qty", SqlDbType.BigInt).Value = _dtTaskReplace.Rows(i).Item("Qty")
                        SqlCmd.Parameters.Add("@FkUom", SqlDbType.BigInt).Value = _dtTaskReplace.Rows(i).Item("Fk_UOM")
                        SqlCmd.Parameters.Add("@Time", SqlDbType.VarChar, 20).Value = _dtTaskReplace.Rows(i).Item("TimeService").ToString
                        SqlCmd.Parameters.Add("@Last", SqlDbType.DateTime).Value = _dtTaskReplace.Rows(i).Item("ServiceLast").ToString
                        SqlCmd.Parameters.Add("@Age", SqlDbType.VarChar, 15).Value = _dtTaskReplace.Rows(i).Item("AgePart").ToString
                        SqlCmd.Parameters.Add("@FkArea", SqlDbType.BigInt).Value = _dtTaskReplace.Rows(i).Item("Fk_Location")
                        SqlCmd.Parameters.Add("@Status", SqlDbType.VarChar, 30).Value = _dtTaskReplace.Rows(i).Item("StatusPart").ToString
                        SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _dtTaskReplace.Rows(i).Item("Description").ToString

                        SqlCmd.CommandType = CommandType.Text
                        SqlCmd.CommandText = "ServiceTask_InsertDetail @FkServiceTask, @ItemCode, @ItemName, @Qty, @FkUom, @Time, @Last, @Age, @FkArea, @Status, @Description"
                        SqlCmd.Connection = SqlConn
                        SqlCmd.ExecuteNonQuery()
                    End If
                Next
            ElseIf _ServiceTaskType = "Shot" Then
                For i As Integer = 0 To _dtTaskReplace.Rows.Count - 1
                    If Not String.IsNullOrEmpty(_dtTaskReplace.Rows(i).Item("NameItem").ToString) Then
                        SqlCmd.Parameters.Clear()
                        SqlCmd.Parameters.Add("@FkServiceTask", SqlDbType.BigInt).Value = _PkServiceTask
                        SqlCmd.Parameters.Add("@ItemCode", SqlDbType.BigInt).Value = _dtTaskReplace.Rows(i).Item("Fk_Item")
                        SqlCmd.Parameters.Add("@ItemName", SqlDbType.VarChar, 50).Value = _dtTaskReplace.Rows(i).Item("NameItem").ToString
                        SqlCmd.Parameters.Add("@Qty", SqlDbType.BigInt).Value = _dtTaskReplace.Rows(i).Item("Qty")
                        SqlCmd.Parameters.Add("@FkUom", SqlDbType.BigInt).Value = _dtTaskReplace.Rows(i).Item("Fk_UOM")
                        SqlCmd.Parameters.Add("@Time", SqlDbType.VarChar, 20).Value = _dtTaskReplace.Rows(i).Item("TimeService").ToString
                        SqlCmd.Parameters.Add("@Last", SqlDbType.DateTime).Value = _dtTaskReplace.Rows(i).Item("ServiceLast").ToString
                        SqlCmd.Parameters.Add("@Age", SqlDbType.VarChar, 15).Value = _dtTaskReplace.Rows(i).Item("AgePart").ToString
                        SqlCmd.Parameters.Add("@FkArea", SqlDbType.BigInt).Value = _dtTaskReplace.Rows(i).Item("Fk_Location")
                        SqlCmd.Parameters.Add("@Status", SqlDbType.VarChar, 30).Value = _dtTaskReplace.Rows(i).Item("StatusPart").ToString
                        SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _dtTaskReplace.Rows(i).Item("Description").ToString

                        SqlCmd.CommandType = CommandType.Text
                        SqlCmd.CommandText = "ServiceTask_InsertDetailReplace @FkServiceTask, @ItemCode, @ItemName, @Qty,@FkUom,@Time,@Last,@Age,@FkArea,@Status,@Description"
                        SqlCmd.Connection = SqlConn
                        SqlCmd.ExecuteNonQuery()
                    End If
                Next
            ElseIf _ServiceTaskType = "KM" Then
                For i As Integer = 0 To _dtTaskReplace.Rows.Count - 1
                    If Not String.IsNullOrEmpty(_dtTaskReplace.Rows(i).Item("NameItem").ToString) Then
                        SqlCmd.Parameters.Clear()
                        SqlCmd.Parameters.Add("@FkServiceTask", SqlDbType.BigInt).Value = _PkServiceTask
                        SqlCmd.Parameters.Add("@ItemCode", SqlDbType.BigInt).Value = Convert.ToInt32(_dtTaskReplace.Rows(i).Item("Fk_Item"))
                        SqlCmd.Parameters.Add("@ItemName", SqlDbType.VarChar, 50).Value = _dtTaskReplace.Rows(i).Item("NameItem").ToString
                        SqlCmd.Parameters.Add("@Qty", SqlDbType.BigInt).Value = _dtTaskReplace.Rows(i).Item("Qty")
                        SqlCmd.Parameters.Add("@FkUom", SqlDbType.BigInt).Value = _dtTaskReplace.Rows(i).Item("Fk_UOM")
                        SqlCmd.Parameters.Add("@Time", SqlDbType.Int).Value = _dtTaskReplace.Rows(i).Item("TimeService")
                        SqlCmd.Parameters.Add("@Last", SqlDbType.DateTime).Value = _dtTaskReplace.Rows(i).Item("ServiceLast").ToString
                        SqlCmd.Parameters.Add("@Age", SqlDbType.VarChar, 15).Value = _dtTaskReplace.Rows(i).Item("AgePart").ToString
                        SqlCmd.Parameters.Add("@FkArea", SqlDbType.BigInt).Value = _dtTaskReplace.Rows(i).Item("Fk_Location")
                        SqlCmd.Parameters.Add("@Status", SqlDbType.VarChar, 30).Value = _dtTaskReplace.Rows(i).Item("StatusPart").ToString
                        SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _dtTaskReplace.Rows(i).Item("Description").ToString

                        SqlCmd.CommandType = CommandType.Text
                        SqlCmd.CommandText = "ServiceTask_InsertDetail @FkServiceTask, @ItemCode, @ItemName, @Qty,@FkUom,@Time,@Last,@Age,@FkArea,@Status,@Description"
                        SqlCmd.Connection = SqlConn
                        SqlCmd.ExecuteNonQuery()
                    End If
                Next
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
    'Schedule Service'
    Public Function EditScheduleService(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsdata As New DataSet
        Dim Sqldr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@pk", SqlDbType.BigInt).Value = _PkScheduleService
            SqlCmd.Parameters.Add("@ServiceCode", SqlDbType.VarChar, 20).Value = _ScheduleCode
            'SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _CodeAsset
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 25).Value = _AssetScheduleService
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 5).Value = _TypeService
            SqlCmd.Parameters.Add("@Period", SqlDbType.VarChar, 50).Value = _PeriodScheduleService
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByScheduleService

            SqlCmd.CommandText = "ScheduleService_Edit @pk,@ServiceCode,@Name,@Type,@Period,@PIC"
            SqlCmd.Connection = SqlConn
            Sqldr = SqlCmd.ExecuteReader()

            While Sqldr.Read
                If Not IsDBNull(Sqldr("Result")) Then _PkScheduleService = Sqldr("Result")
            End While

            Sqldr.Close()

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@PkBranch", SqlDbType.BigInt).Value = _PkScheduleService
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ScheduleServiceDetil_Delete @PkBranch"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            If _PeriodScheduleService = "Time / Day" Then
                For i As Integer = 0 To _dtDay.Rows.Count - 1
                    If Not String.IsNullOrEmpty(_dtDay.Rows(i).Item("AssetCode").ToString) Then
                        SqlCmd.Parameters.Clear()
                        SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _PkScheduleService
                        SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 20).Value = _dtDay.Rows(i).Item("AssetCode").ToString
                        SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _dtDay.Rows(i).Item("NameAsset").ToString
                        SqlCmd.Parameters.Add("@Desc", SqlDbType.VarChar, 200).Value = _dtDay.Rows(i).Item("DescService").ToString
                        SqlCmd.Parameters.Add("@TimeService", SqlDbType.VarChar, 10).Value = _dtDay.Rows(i).Item("TimeService").ToString
                        SqlCmd.Parameters.Add("@Time", SqlDbType.VarChar, 10).Value = _dtDay.Rows(i).Item("Time").ToString
                        SqlCmd.Parameters.Add("@KM", SqlDbType.VarChar, 10).Value = _dtDay.Rows(i).Item("KM").ToString
                        SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _dtDay.Rows(i).Item("PlanService").ToString
                        SqlCmd.Parameters.Add("@Actual", SqlDbType.DateTime).Value = _dtDay.Rows(i).Item("ActualService").ToString
                        'SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByScheduleService

                        SqlCmd.CommandType = CommandType.Text
                        SqlCmd.CommandText = "ScheduleServiceDetail_Insert @FkBranch, @Code, @Name, @Desc, @TimeService, @Time, @KM, @Date, @Actual"
                        SqlCmd.Connection = SqlConn
                        SqlCmd.ExecuteNonQuery()
                    End If
                Next
            ElseIf _PeriodScheduleService = "Hour / Shot" Then
                For i As Integer = 0 To _dtDay.Rows.Count - 1
                    If Not String.IsNullOrEmpty(_dtDay.Rows(i).Item("AssetCode").ToString) Then
                        SqlCmd.Parameters.Clear()
                        SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _PkScheduleService
                        SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 20).Value = _dtDay.Rows(i).Item("AssetCode").ToString
                        SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _dtDay.Rows(i).Item("NameAsset").ToString
                        SqlCmd.Parameters.Add("@Desc", SqlDbType.VarChar, 200).Value = _dtDay.Rows(i).Item("DescService").ToString
                        SqlCmd.Parameters.Add("@TimeService", SqlDbType.VarChar, 10).Value = _dtDay.Rows(i).Item("TimeService").ToString
                        SqlCmd.Parameters.Add("@Time", SqlDbType.VarChar, 10).Value = _dtDay.Rows(i).Item("Time").ToString
                        SqlCmd.Parameters.Add("@KM", SqlDbType.VarChar, 10).Value = _dtDay.Rows(i).Item("KM").ToString
                        SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _dtDay.Rows(i).Item("PlanService").ToString
                        SqlCmd.Parameters.Add("@Actual", SqlDbType.DateTime).Value = _dtDay.Rows(i).Item("ActualService").ToString
                        'SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByScheduleService

                        SqlCmd.CommandType = CommandType.Text
                        SqlCmd.CommandText = "ScheduleServiceDetail_Insert @FkBranch, @Code, @Name, @Desc, @TimeService, @Time, @KM, @Date, @Actual"
                        SqlCmd.Connection = SqlConn
                        SqlCmd.ExecuteNonQuery()
                    End If
                Next
                'For i As Integer = 0 To _dtHour.Rows.Count - 1
                '    If Not String.IsNullOrEmpty(_dtHour.Rows(i).Item("AssetCode").ToString) Then
                '        SqlCmd.Parameters.Clear()
                '        SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _PkScheduleService
                '        SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 20).Value = _dtHour.Rows(i).Item("AssetCode").ToString
                '        SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _dtHour.Rows(i).Item("NameAsset").ToString
                '        SqlCmd.Parameters.Add("@Desc", SqlDbType.VarChar, 200).Value = _dtHour.Rows(i).Item("DescService").ToString
                '        SqlCmd.Parameters.Add("@TimeService", SqlDbType.VarChar, 10).Value = _dtHour.Rows(i).Item("TimeService").ToString
                '        SqlCmd.Parameters.Add("@Time", SqlDbType.VarChar, 10).Value = _dtHour.Rows(i).Item("Time").ToString
                '        SqlCmd.Parameters.Add("@KM", SqlDbType.VarChar, 10).Value = _dtHour.Rows(i).Item("KM").ToString
                '        SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _dtHour.Rows(i).Item("PlanService").ToString
                '        SqlCmd.Parameters.Add("@Actual", SqlDbType.DateTime).Value = _dtHour.Rows(i).Item("ActualService").ToString
                '        'SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByScheduleService

                '        SqlCmd.CommandType = CommandType.Text
                '        SqlCmd.CommandText = "ScheduleServiceDetail_Insert @FkBranch, @Code, @Name, @Desc, @TimeService, @Time, @KM, @Date, @Actual"
                '        SqlCmd.Connection = SqlConn
                '        SqlCmd.ExecuteNonQuery()
                '    End If
                'Next
            ElseIf _PeriodScheduleService = "KM + Time" Then
                For i As Integer = 0 To _dtDay.Rows.Count - 1
                    If Not String.IsNullOrEmpty(_dtDay.Rows(i).Item("AssetCode").ToString) Then
                        SqlCmd.Parameters.Clear()
                        SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _PkScheduleService
                        SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 20).Value = _dtDay.Rows(i).Item("AssetCode").ToString
                        SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _dtDay.Rows(i).Item("NameAsset").ToString
                        SqlCmd.Parameters.Add("@Desc", SqlDbType.VarChar, 200).Value = _dtDay.Rows(i).Item("DescService").ToString
                        SqlCmd.Parameters.Add("@TimeService", SqlDbType.VarChar, 10).Value = _dtDay.Rows(i).Item("TimeService").ToString
                        SqlCmd.Parameters.Add("@Time", SqlDbType.VarChar, 10).Value = _dtDay.Rows(i).Item("Time").ToString
                        SqlCmd.Parameters.Add("@KM", SqlDbType.VarChar, 10).Value = _dtDay.Rows(i).Item("KM").ToString
                        SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _dtDay.Rows(i).Item("PlanService").ToString
                        SqlCmd.Parameters.Add("@Actual", SqlDbType.DateTime).Value = _dtDay.Rows(i).Item("ActualService").ToString
                        'SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByScheduleService

                        SqlCmd.CommandType = CommandType.Text
                        SqlCmd.CommandText = "ScheduleServiceDetail_Insert @FkBranch, @Code, @Name, @Desc, @TimeService, @Time, @KM, @Date, @Actual"
                        SqlCmd.Connection = SqlConn
                        SqlCmd.ExecuteNonQuery()
                    End If
                Next
                'For i As Integer = 0 To _dtKM.Rows.Count - 1
                '    If Not String.IsNullOrEmpty(_dtKM.Rows(i).Item("AssetCode").ToString) Then
                '        SqlCmd.Parameters.Clear()
                '        SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _PkScheduleService
                '        SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 20).Value = _dtKM.Rows(i).Item("AssetCode").ToString
                '        SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _dtKM.Rows(i).Item("NameAsset").ToString
                '        SqlCmd.Parameters.Add("@Desc", SqlDbType.VarChar, 200).Value = _dtKM.Rows(i).Item("DescService").ToString
                '        SqlCmd.Parameters.Add("@TimeService", SqlDbType.VarChar, 10).Value = _dtKM.Rows(i).Item("TimeService").ToString
                '        SqlCmd.Parameters.Add("@Time", SqlDbType.VarChar, 10).Value = _dtKM.Rows(i).Item("Time").ToString
                '        SqlCmd.Parameters.Add("@KM", SqlDbType.VarChar, 10).Value = _dtKM.Rows(i).Item("KM").ToString
                '        SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _dtKM.Rows(i).Item("PlanService").ToString
                '        SqlCmd.Parameters.Add("@Actual", SqlDbType.DateTime).Value = _dtKM.Rows(i).Item("ActualService").ToString

                '        SqlCmd.CommandType = CommandType.Text
                '        SqlCmd.CommandText = "ScheduleServiceDetail_Insert @FkBranch, @Code, @Name, @Desc, @TimeService, @Time, @KM, @Date, @Actual"
                '        SqlCmd.Connection = SqlConn
                '        SqlCmd.ExecuteNonQuery()
                '    End If
                'Next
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
    Public Function EditVehicle(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PkVehicle", SqlDbType.BigInt).Value = _Pk_MsVehicle
            SqlCmd.Parameters.Add("@Asset", SqlDbType.BigInt).Value = _FkAsset
            SqlCmd.Parameters.Add("@KM", SqlDbType.Decimal).Value = _KMVehicle
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _DescriptionVehicle
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBy
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Vehicle_Edit @PkVehicle,@Asset,@KM,@Description,@PIC"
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
    Public Function EditFA(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            ' RetrieveAreas(dsdata, strErrorMessage)
            '_PkArea = dsdata.Tables(0).Rows(0).Item("PkArea_MsArea")
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsFixedAsset
            SqlCmd.Parameters.Add("@FixedAssetCode", SqlDbType.VarChar, 10).Value = _FixedAssetCode
            SqlCmd.Parameters.Add("@FixedAssetName", SqlDbType.VarChar, 50).Value = _FixedAssetName
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByFA
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _DescriptionFixedAsset
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FixedAsset_Edit @Pk,@FixedAssetCode,@FixedAssetName,@Description,@PIC"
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

    'Checking Parameter'
    Public Function EditCheckingFeature(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            ' RetrieveAreas(dsdata, strErrorMessage)
            '_PkArea = dsdata.Tables(0).Rows(0).Item("PkArea_MsArea")
            SqlCmd.Parameters.Add("@Pk", SqlDbType.VarChar, 10).Value = _Pk_MsCheckingFeature
            SqlCmd.Parameters.Add("@CheckingFeatureCode", SqlDbType.VarChar, 10).Value = _CheckingFeatureCode
            SqlCmd.Parameters.Add("@CheckingFeatureName", SqlDbType.VarChar, 50).Value = _CheckingFeatureName
            SqlCmd.Parameters.Add("@ItemParent", SqlDbType.BigInt).Value = _Fk_MsItemParent
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByCheckingFeature

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CheckingFeature_Edit @Pk,@CheckingFeatureCode,@CheckingFeatureName,@ItemParent,@PIC"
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
    'Service Task'
    Public Function RemoveServiceTask(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PkServiceTask", SqlDbType.BigInt).Value = _PkServiceTask
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByServiceTask

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ServiceTask_Delete @PkServiceTask, @PIC" ', @PICBranch, @PICPosition"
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
    'Schedule Service'
    Public Function RemoveScheduleService(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PkVehicle", SqlDbType.BigInt).Value = _PkScheduleService
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByScheduleService

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ScheduleService_Delete @PkVehicle, @PIC" ', @PICBranch, @PICPosition"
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
    Public Function RemoveVehicle(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PkVehicle", SqlDbType.BigInt).Value = _Pk_MsVehicle
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Vehicle_Delete @PkVehicle, @PIC" ', @PICBranch, @PICPosition"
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
    'Fixed Asset'
    Public Function RemoveFA(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsFixedAsset
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByFA

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FixedAsset_Delete @Pk, @PIC" ', @PICBranch, @PICPosition"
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

    'CheckingFeature'
    Public Function RemoveCheckingFeature(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsCheckingFeature
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByCheckingFeature

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CheckingFeature_Delete @Pk, @PIC" ', @PICBranch, @PICPosition"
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
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBy
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDate
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _Page
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionVehicle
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
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionVehicle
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
    'Fixed Asset'
    Public Function CreateAccessTrailFA(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByFA
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateFA
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageFA
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionFixedAsset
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

    Public Function CreateActionTrailFA(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageFA
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeFA
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByFA
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateFA
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionFixedAsset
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
    'Schedule Service'
    Public Function CreateAccessTrailScheduleService(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByScheduleService
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateScheduleService
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageScheduleService
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionScheduleService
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

    Public Function CreateActionTrailScheduleService(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageScheduleService
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeScheduleService
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByScheduleService
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateScheduleService
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionScheduleService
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
    'Service Task Replace'
    Public Function CreateAccessTrailServiceTaskReplace(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByServiceTaskReplace
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateServiceTaskReplace
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageServiceTaskReplace
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionServiceTaskReplace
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

    Public Function CreateActionTrailServiceTaskReplace(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageServiceTaskReplace
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeServiceTaskReplace
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByServiceTaskReplace
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateServiceTaskReplace
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionServiceTaskReplace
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
    'Service Task'
    Public Function CreateAccessTrailServiceTask(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByServiceTask
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateServiceTask
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageServiceTask
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionServiceTask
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

    Public Function CreateActionTrailServiceTask(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageServiceTask
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeServiceTask
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByServiceTask
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateServiceTask
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionServiceTask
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

    'CheckingFeature'
    Public Function CreateAccessTrailCheckingFeature(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByCheckingFeature
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateCheckingFeature
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageCheckingFeature
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionCheckingFeature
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

    Public Function CreateActionTrailCheckingFeature(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageCheckingFeature
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeCheckingFeature
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByCheckingFeature
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateCheckingFeature
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionCheckingFeature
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
#Region "Get Year"
    Public Function RetrieveYear(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermServiceTask
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageServiceTask
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermServiceTask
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
End Class
