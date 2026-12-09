Imports System.Data.SqlClient
Imports System.Configuration
Imports ClsMaxfoss.Helpers

Public Class clsHRD
    Dim _IBSConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString()
    'Working Hour'
    Dim _PkWorking As Int64
    Dim _SearchTermWorking As String
    Dim _CurrentPageWorking As Integer
    Dim _ResultWorking As Integer
    Dim _OrderTermWorking As String
    Dim _strSearch1Working As DateTime
    Dim _strSearch2Working As String
    Dim _dtWorking As DataTable
    Dim _dtWorking1 As DataTable
    Dim _WorkingDate As DateTime
    Dim _FkDepartmentWorking As Int64
    Dim _PICByWorking As Int64
    Dim _PICDateWorking As DateTime
    Dim _TypeWorking As String
    Dim _PageWorking As String
    Dim _DescriptionWorking As String
    Dim _Period As String
    Dim _WorkingCode As String
    Dim _DepartmentWorking As String

    'Attedance'
    Dim _PkAttedance As Int64
    Dim _CreatorByAttedance As String
    Dim _CreatorDate As DateTime
    Dim _isActiveAttedance As Boolean
    Dim _LastEditorBy As String
    Dim _LastEditorDate As DateTime
    Dim _SearchCountAttedance As Integer
    Dim _OrderTermAttedance As String
    Dim _strSearch1Attedance As String
    Dim _strSearch2Attedance As String
    Dim _dtSearch1Attedance As String
    Dim _SearchTermAttedance As String
    Dim _CurrentPageAttedance As Integer
    Dim _ResultAttedance As Integer

    Dim _AttendanceDate As DateTime
    Dim _dtDetailAttedance As DataTable
    Dim _DescriptionAttedance As String
    Dim _PICByAttedance As Int64
    Dim _PICDateAttedance As DateTime
    Dim _PageAttedance As String
    Dim _TypeAttedance As String

    'Leave Request'
    Dim _PKLeaveRequest As Int64
    Dim _TypeLeaveRequest As String
    Dim _CodeLeaveRequest As String
    Dim _DateLeaveRequest As DateTime
    Dim _DescriptionLeaveRequest As String
    Dim _FkPICByEditorLeaveRequest As Int64
    Dim _EditorLeaveRequest As Int64
    Dim _PICByLeaveRequest As Int64
    Dim _PICDateLeaveRequest As DateTime
    Dim _LeaveType As Int64
    Dim _AnnualLeaveRemaining As Decimal
    Dim _SpecialLeaveType As Int64
    Dim _LeaveStartDate As DateTime
    Dim _LeaveEndDate As DateTime
    Dim _LeaveTaken As Decimal
    Dim _LeaveReason As String
    Dim _PhoneLeaveRequest As String
    Dim _ReplacementDuringLeave As String
    Dim _PageLeaveRequest As String
    Dim _SearchTermLeaveRequest As String
    Dim _CurrentPageLeaveRequest As Integer
    Dim _ResultLeaveRequest As Integer
    Dim _ResultLeaveRequest1 As String
    Dim _OrderTermLeaveRequest As String
    Dim _strSearch1LeaveRequest As String
    Dim _strSearch2LeaveRequest As String
    Dim _FkNameLeaveRequest As Int64
    Dim _NameEmployeeLeaveRequest As String
    Dim _CodeEmployeeLeaveRequest As String
    Dim _FkDepartmentLeaveRequest As Int64
    Dim _DepartmentLeaveRequest As String
    Dim _isHalfDays As Boolean
    Dim _ApprovalStatusLeaveRequest As String
    Dim _ApprovalNameLeaveRequest As String
    Dim _LastEditorDateLeaveRequest As DateTime
    Dim _FullNameLeaveRequest As String
    Dim _ApprovalRemaksLeaveRequest As String
    Dim _PICPositionLeaveRequest As Int64
    Dim _CreatorByLeaveRequest As String
    Dim _CreatorDateLeaveRequest As DateTime
    Dim _LastEditorByLeaveRequest As String
    Dim _ApprovalLevelLeaveRequest As Integer
    Dim _ApprovalPositionLeaveRequest As Int64
    Dim _AlternatePositionLeaveRequest As Int64
    Dim _Fk_CreatorUserLeaveRequest As Int64

    'Utility
    Dim _DateChange As DateTime
    Dim _DateReplace As DateTime

    'Overtime
    Dim _PkOvertime As Int64
    Dim _CodeOvertime As String
    Dim _NIKOvertime As String
    Dim _NameOvertime As String
    Dim _FkPlantOvertime As Int64
    Dim _FkPlantOvertimeApproval As Int64
    Dim _FkPositionOvertime As Int64
    Dim _FkDepartmentOvertime As Int64
    Dim _PlantOvertime As String
    Dim _PositionOvertime As String
    Dim _DepartmentOvertime As String
    Dim _DateOvetime As DateTime
    Dim _TaskDetails As String
    Dim _ValueOvertime As Decimal
    Dim _PlantoStartOvertime As DateTime
    Dim _PlantoEndOvertime As DateTime
    Dim _TypeOvertimeValue As String
    Dim _PlantoStartTime As DateTime
    Dim _PlantoEndTime As DateTime
    Dim _TotalPlanHourofOvertime As Int64
    Dim _RealizationStartingOvertime As DateTime
    Dim _RealizationEndingOvertime As DateTime
    Dim _RealizationTotalOvertimeHour As Int64
    Dim _ApprovalStatusOvertime As String
    Dim _ApprovalNameOvertime As String
    Dim _LastEditorDateOvertime As DateTime
    Dim _FullNameOvertime As String
    Dim _ApprovalRemaksOvertime As String
    Dim _PICPositionOvertime As Int64
    Dim _CreatorByOvertime As String
    Dim _CreatorDateOvertime As DateTime
    Dim _LastEditorByOvertime As String
    Dim _ApprovalLevelOvertime As Integer
    Dim _ApprovalPositionOvertime As Int64
    Dim _AlternatePositionOvertime As Int64
    Dim _PICByOvertime As Int64
    Dim _FkPICByEditorOvertime As Int64
    Dim _EditorOvertime As Int64
    Dim _PICDateOvertime As DateTime
    Dim _OrderTermOvertime As String
    Dim _strSearch1Overtime As String
    Dim _strSearch2Overtime As DateTime
    Dim _strSearch2RevOvertime As String
    Dim _dtSearch1Overtime As String
    Dim _dtDetailOvrtime As DataTable
    Dim _SearchTermOvertime As String
    Dim _CurrentPageOvertime As Integer
    Dim _ResultOvertime As Integer
    Dim _ResultOvertime1 As String
    Dim _TypeOvertime As String
    Dim _DescriptionOvertime As String
    Dim _PageOvertime As String
    Dim _ResultOveetime As Integer
    Dim _bolRequestForMe As Boolean
    Dim _bolRequestForOthers As Boolean
    Dim _NIKDoing As String
    Dim _NameDoing As String
    Dim _FkCreatorUserOvertime As Int64

    'Employee Mutasion
    Dim _PKApplication As Int64
    Dim _TypeApplication As String
    Dim _CodeApplication As String
    Dim _DateApplication As DateTime
    Dim _DescriptionApplication As String
    Dim _PICByApplication As Int64
    Dim _EditorPositionMutasion As Int64
    Dim _FkPICByEditorMutasion As Int64
    Dim _PICDateApplication As DateTime
    Dim _Tittle As String
    Dim _Tittle1 As String
    Dim _PageApplication As String
    Dim _SearchTermApplication As String
    Dim _CurrentPageApplication As Integer
    Dim _ResultApplication As Integer
    Dim _ResultApplication1 As String
    Dim _OrderTermApplication As String
    Dim _strSearch1Application As String
    Dim _strSearch2Application As String
    Dim _strSearch3Application As String
    Dim _strSearch4Application As String
    Dim _strSearch5Application As String
    Dim _NameApplication As Int64
    Dim _NameMutasion As String
    Dim _Department As Int64
    Dim _PositionApplication As Int64
    Dim _DepartmentApplication As String
    Dim _PositionApp As String
    Dim _NIKMutasion As String
    Dim _dtApplication As DataTable
    Dim _ApprovalStatus As String
    Dim _ApprovalName As String
    Dim _LastEditorDateMutasion As DateTime
    Dim _FullNameMutasion As String
    Dim _ApprovalRemaksMutasion As String
    Dim _PICPositionMutasion As Int64
    Dim _CreatorByMutasion As String
    Dim _CreatorDateMutasion As DateTime
    Dim _LastEditorByMutasion As String
    Dim _ApprovalLevelMutasion As Integer
    Dim _ApprovalPositionMutasion As Int64
    Dim _AlternatePositionMutasion As Int64
    Dim _FkPlantMutasion As Int64
    Dim _PlantMutasion As String
    Dim _FkCreatorUserMutasion As Int64

    'Shift
    Dim _PKShift As Int64
    Dim _TypeShift As String
    Dim _ShiftCode As String
    Dim _ShiftStartDate As String
    Dim _ShiftEndDate As String

    Dim _ShiftStart As TimeSpan
    Dim _ShiftEnd As TimeSpan

    Dim _DescriptionShift As String
    Dim _PICByShift As Int64
    Dim _PICDateShift As DateTime
    Dim _ShiftType As String
    Dim _PageShift As String
    Dim _SearchTermShift As String
    Dim _CurrentPageShift As Integer
    Dim _ResultShift As Integer
    Dim _ResultShift1 As String
    Dim _OrderTermShift As String
    Dim _strSearch1Shift As String
    Dim _strSearch2Shift As String
    Dim _FkCreatorUserShift As Int64

    'Holiday
    Dim _Pk As Int64
    Dim _SearchTerm As String
    Dim _CurrentPage As Integer
    Dim _Result As Integer
    Dim _OrderTerm As String
    Dim _strSearch1 As String
    Dim _strSearch2 As String
    Dim _Type As String
    Dim _dtDetail As DataTable
    Dim _PICBy As Int64
    Dim _PICDate As DateTime
    Dim _HolidayCode As String
    Dim _HolidayName As String
    Dim _DescriptionHoliday As String
    Dim _HolidayDate As DateTime
    Dim _IsPublicHoliday As Boolean
    Dim _Description As String
    Dim _Page As String

    'Premi Allowance
    Dim _PkPremiAllowance As Int64
    Dim _PremiAllowanceCode As String
    Dim _PremiAllowanceName As String
    Dim _ValuePremiAllowance As Integer

    Dim _DescriptionPremiAllowance As String
    Dim _PICByPremiAllowance As Int64
    Dim _PICDatePremiAllowance As DateTime
    Dim _TypePremiAllowance As String
    Dim _PagePremiAllowance As String
    Dim _SearchTermPremiAllowance As String
    Dim _CurrentPagePremiAllowance As Integer
    Dim _ResultPremiAllowance As Integer
    Dim _OrderTermPremiAllowance As String
    Dim _strSearch1PremiAllowance As String
    Dim _strSearch2PremiAllowance As String

    'Transport Allowance
    Dim _PkTransportAllowance As Int64
    Dim _TransportAllowanceCode As String
    Dim _TransportAllowanceName As String
    Dim _ValueTransportAllowance As Integer
    Dim _DescripionTransportAllowance As String
    Dim _PICByTransportAllowance As Int64
    Dim _PICDateTransportAllowance As DateTime
    Dim _TypeTransportAllowance As String
    Dim _PageTransportAllowance As String
    Dim _SearchTermTransportAllowance As String
    Dim _CurrentPageTransportAllowance As Integer
    Dim _ResultTransportAllowance As Integer
    Dim _OrderTermTransportAllowance As String
    Dim _strSearch1TransportAllowance As String
    Dim _strSearch2TransportAllowance As String

    'Position Allowance'
    Dim _PkPosition As Int64
    Dim _PositionCode As String
    Dim _PositionName As String
    'Dim _ApprovalStatus As String
    Dim _PositionAllowance As Integer
    Dim _DescripionPosition As String
    Dim _PICByPosition As Int64
    Dim _PICDatePosition As DateTime
    Dim _TypePosition As String
    Dim _PagePosition As String
    Dim _SearchTermPosition As String
    Dim _CurrentPagePosition As Integer
    Dim _ResultPosition As Integer
    Dim _OrderTermPosition As String
    Dim _strSearch1Position As String
    Dim _strSearch2Position As String

    Dim _PkHoliday As Int64

    'Housing Allowance
    Dim _PkHousing As Int64
    Dim _HousingCode As String
    Dim _HousingName As String
    Dim _HousingDescription As String
    Dim _PICByHousing As Int64
    Dim _strSearch1Housing As String
    Dim _strSearch2Housing As String
    Dim _ResultHousing As Integer
    Dim _PICDateHousing As DateTime
    Dim _SearchTermHousing As String
    Dim _CurrentPageHousing As Integer
    Dim _OrderTermHousing As String
    Dim _PageHousing As String
    Dim _PICName As String
    Dim _TypeHousing As String
    Dim _isActive As Boolean
    Dim _SearchCount As Integer

    Dim _strSearch3 As String
    Dim _dtSearch1 As String
    Dim _HousingAllowance As Integer


    'Meal Allowance
    Dim _PkMeal As Int64
    Dim _MealCode As String
    Dim _MealName As String
    Dim _MealDescription As String
    Dim _MealAllowance As Integer
    Dim _PicByMeal As Int64
    Dim _SearchTermmeal As String
    Dim _CurrentPagemeal As Integer
    Dim _OrderTermmeal As String
    Dim _strSearch1Meal As String
    Dim _strSearch2Meal As String
    Dim _ResultMeal As Integer
    Dim _Value As Decimal

    'Other Allowance
    Dim _PkOther As Int64
    Dim _OtherCode As String
    Dim _OtherName As String
    Dim _OtherDescription As String
    Dim _OtherAllowance As Integer
    Dim _ResultOther As Integer

    Dim _PicByOther As Int64
    Dim _SearchTermOther As String
    Dim _CurrentPageOther As Integer
    Dim _OrderTermOther As String
    Dim _strSearch1Other As String
    Dim _strSearch2Other As String

    'Tenure Allowance
    Dim _PkTenure As Int64
    Dim _TenureCode As String
    Dim _TenureName As String
    Dim _TenureDescription As String
    Dim _TenureAllowance As Integer
    Dim _PicByTenure As Int64
    Dim _SearchTermTenure As String
    Dim _CurrentPageTenure As Integer
    Dim _OrderTermTenure As String
    Dim _strSearch1Tenure As String
    Dim _strSearch2Tenure As String
    Dim _ResultTenure As Integer


    'P. Position
    Dim _PkPPosition As Int64
    Dim _PPositionCode As String
    Dim _PPositionName As String
    Dim _PPositionDescription As String
    Dim _VehiclePPosition As Boolean
    Dim _PicByPPosition As Int64
    Dim _SearchTermPPosition As String
    Dim _CurrentPagePPosition As Integer
    Dim _OrderTermPPosition As String
    Dim _strSearch1PPosition As String
    Dim _strSearch2PPosition As String
    Dim _ResultPPosition As Integer
    Dim _PICDatePPosition As DateTime
    Dim _TypePPosition As String
    Dim _PagePPosition As String
    Dim _DescriptionPPosition As String
    Dim _FkSubordinate As Int64
    Dim _FkPositionHead As Int64
    Dim _FkDepartmentPosition As Int64
    Dim _PositionSub As String
    Dim _PositionHead As String
    Dim _DepartmentPosition As String


    'Employee
    Dim _PkEmployee As Int64
    Dim _Code As String
    Dim _Name As String
    Dim _Fk_MsCOAEmployee As Int64
    Dim _COACodeEmployee As String
    Dim _COANameEmployee As String
    Dim _FkPosition As Int64
    Dim _FKDepartment As Int64
    Dim _FkTeam As Int64
    Dim _Level As Integer
    Dim _Grade As Integer
    Dim _Email As String
    Dim _FkSupervisor As Int64
    Dim _FkManager As Int64
    Dim _PICByEmployee As Int64

    Dim _LocationArea As Int64
    Dim _Location As String
    Dim _DateStart As Date
    Dim _BirthPlace As String
    Dim _BirthDate As Date
    Dim _Status As String
    Dim _Gender As Boolean
    Dim _Religion As String
    Dim _Nationality As Boolean
    Dim _AddressKTP As String
    Dim _Address As String
    Dim _KTPNo As String
    Dim _SIMNo As String
    Dim _NPWPNo As String
    Dim _JamsostekNo As String
    Dim _BPJSNo As String
    Dim _AccountNo As String
    Dim _Phone As String
    Dim _HouseStatus As String
    Dim _Hobby As String
    Dim _MaritalStatus As String
    Dim _Photo As DataTable
    Dim _OrgStructure As DataTable
    Dim _WorkDescription As String
    Dim _BankName As String
    Dim _ShiftEmployee As String
    Dim _BranchEmployee As String
    Dim _DepartmentEmployee As String
    Dim _PositionEmployee As String
    Dim _SupervisorCode As String
    Dim _ManagerCode As String
    Dim _SupervisorName As String
    Dim _ManagerName As String

    Dim _dtCourse As DataTable
    Dim _dtEducation As DataTable
    Dim _dtEmergency As DataTable
    Dim _dtExperience As DataTable
    Dim _dtFamily As DataTable
    Dim _dtLanguage As DataTable
    Dim _dtMarried As DataTable
    Dim _dtOrganization As DataTable
    Dim _dtDescription As DataTable
    Dim _dtRecord As DataTable
    Dim _dtWarningEmp As DataTable
    Dim _dtMutation As DataTable
    Dim _dtWorkingDays As DataTable

    Dim _DateOfBaptism As DateTime
    Dim _BloodType As String
    Dim _PasporNo As String

    Dim _FkMsRoleID As Integer
    Dim _EmpMaritalStatusDate As DateTime
    Dim _EmpOrganizationType As String

    Dim _Fk_Branch As Int64
    Dim _Fk_Shift As Int64


    Dim _FkMsBranchID As Integer

    Dim _IsLeader As Boolean
    Dim _DepartmentName As String
    Dim _Rotation As Boolean
    Dim _TaxStatus As String
    Dim _EmpStatus As Boolean
    Dim _EmpStatusResign As Boolean
    Dim _EmpCashLoan As Decimal
    Dim _EmpLabourUnion As Boolean

    Dim _FkBank As Int64
    Dim _AccountName As String
    Dim _MobilePhone As String
    Dim _Height As Integer
    Dim _Weight As Integer
    Dim _DescriptionEmp As String
    Dim _Fk_CreatorUserEmployee As Int64
    Dim _Fk_CreatorUserWarning As Int64
    Dim _ResultEmployeeAuto As String
    Dim _ResultWarningAuto As String

    'Salary'

    Dim _PkSalary As Int64
    Dim _FkEmployee As Int64
    Dim _EmployeeCodeSalary As String
    Dim _EmployeeNameSalary As String
    Dim _SalaryCode As String
    Dim _DateSalary As Date
    Dim _BasicSalary As String
    Dim _SalaryDescription As String
    Dim _PicBySalary As Int64
    Dim _SearchTermSalary As String
    Dim _CurrentPageSalary As Integer
    Dim _OrderTermSalary As String
    Dim _strSearch1Salary As String
    Dim _strSearch2Salary As String
    Dim _strSearch3Salary As String
    Dim _strSearch4Salary As String
    Dim _strSearch5Salary As String
    Dim _strSearch6Salary As String
    Dim _strSearch7Salary As String
    Dim _ResultSalary As Integer
    Dim _DescriptionSalary As String
    Dim _TypeSalary As String
    Dim _PageSalary As String
    Dim _PICDateSalary As DateTime
    Dim _ContractAllowance As String
    Dim _MealAllowanceSalary As String
    Dim _EmploymentAllowance As String
    Dim _PositionAllowanceSalary As String
    Dim _PremiAllowance As String
    Dim _OthersAloowance As String
    Dim _OvertimeHour1 As Integer
    Dim _OvertimeHour2 As Integer
    Dim _OvertimeHour3 As Integer
    Dim _OvertimeAllowance1 As Decimal
    Dim _OvertimeAllowance2 As Decimal
    Dim _OvertimeAllowance3 As Decimal
    Dim _THROnly As Boolean
    Dim _THRAllowance As String
    Dim _COSAllowance As String
    Dim _JamsostekAllowance As String
    Dim _CooperativeAllowance As String
    Dim _TotalSalary As String
    Dim _dtSalary As DataTable
    Dim _dtOvertime As DataTable
    Dim _dtDetailSalary As DataTable
    Dim _CreatorBy As String
    Dim _CreatorName As String
    Dim _ValuePosition As Decimal
    Dim _ValueContract As Decimal
    Dim _ValueMeal As Decimal
    Dim _ValueEmployment As Decimal
    Dim _ValueTHR As Decimal
    Dim _ValueOther As Decimal
    Dim _ValuePremi As Decimal
    Dim _Fk_CreatorUserSalary As Int64
    Dim _ResultSalaryAuto As String

    'Vehicle Usage

    ' Dim _PKVehicleUsage As Int64
    Dim _UsageCode As String
    Dim _UsageName As String
    Dim _FKUsageEmployee As Int64
    Dim _Purpose As String
    Dim _Destination As String
    Dim _Necessary As String
    Dim _FkVehicle As Int64
    Dim _VehicleUsage As String
    Dim _FkDriver As Int64
    Dim _DriverUsage As String
    Dim _NoReg As String
    Dim _NoPol As String
    Dim _Leave As DateTime
    Dim _ArrivedUsage As Date
    Dim _LeaveUsage As Date
    Dim _StartKM As Integer
    Dim _Arrived As DateTime
    Dim _EndKM As Integer
    Dim _DescriptionVehicleUsage As String
    Dim _DriverName As String
    Dim _VehicleName As String
    'Dim _EmployeeName As String
    Dim _DescriptionUsage As String
    Dim _PICByUsage As Int64
    Dim _PICDateUsage As DateTime
    Dim _TypeUsage As String
    Dim _PageUsage As String
    Dim _SearchTermUsage As String
    Dim _CurrentPageUsage As Integer
    Dim _ResultUsage As Integer
    Dim _OrderTermUsage As String
    Dim _strSearch1Usage As String
    Dim _strSearch2Usage As String
    Dim _TotalPlanHourofUsage As Int64
    Dim _PKVehicleUsage As Int64
    Dim _EmployeeUsage As String
    Dim _EmployeeCodeUsage As String

    'Payroll Process'
    Dim _PkPayrollProcess As Int64
    Dim _SearchTermPayrollProcess As String
    Dim _CurrentPagePayrollProcess As Integer
    Dim _ResultPayrollProcess As Integer
    Dim _OrderTermPayrollProcess As String
    Dim _strSearch1PayrollProcess As DateTime
    Dim _strSearch2PayrollProcess As String
    Dim _TypePayrollProcess As String
    Dim _PICByPayrollProcess As Int64
    Dim _PICDatePayrollProcess As DateTime
    Dim _PagePayrollProcess As String
    Dim _DescriptionPayrollProcess As String
    Dim _ProcessDate As DateTime
    Dim _ProcessBatch As String
    Dim _dtItem As DataTable
    Dim _ProcessLastDate As DateTime
    Dim _Process As String
    Dim _PICByProcess As String
    Dim _ResultPayrollCode As String
    Dim _ResultPayrollDate As DateTime
    Dim _ResultBatch As String
    Dim _ResultSalaryOrTHR As String
    Dim _TotalPayroll As Decimal
    Dim _FkPICByEditorPayroll As Int64
    Dim _EditorPositionPayroll As Int64
    Dim _ApprovalRemarksPayroll As String


    'Working Days
    Dim _WorkingMonth As String
    Dim _Fk_Employee As String
    Dim _DateWork1 As Integer
    Dim _DateWork2 As Integer
    Dim _DateWork3 As Integer
    Dim _DateWork4 As Integer
    Dim _DateWork5 As Integer
    Dim _DateWork6 As Integer
    Dim _DateWork7 As Integer
    Dim _DateWork8 As Integer
    Dim _DateWork9 As Integer
    Dim _DateWork10 As Integer
    Dim _DateWork11 As Integer
    Dim _DateWork12 As Integer
    Dim _DateWork13 As Integer
    Dim _DateWork14 As Integer
    Dim _DateWork15 As Integer
    Dim _DateWork16 As Integer
    Dim _DateWork17 As Integer
    Dim _DateWork18 As Integer
    Dim _DateWork19 As Integer
    Dim _DateWork20 As Integer
    Dim _DateWork21 As Integer
    Dim _DateWork22 As Integer
    Dim _DateWork23 As Integer
    Dim _DateWork24 As Integer
    Dim _DateWork25 As Integer
    Dim _DateWork26 As Integer
    Dim _DateWork27 As Integer
    Dim _DateWork28 As Integer
    Dim _DateWork29 As Integer
    Dim _DateWork30 As Integer
    Dim _DateWork31 As Integer






#Region "Property"
    'Payroll Process'
    Public Property FkPICByEditorPayroll As Int64
        Get
            FkPICByEditorPayroll = _FkPICByEditorPayroll
        End Get
        Set(ByVal value As Int64)
            _FkPICByEditorPayroll = value
        End Set
    End Property
    Public Property EditorPositionPayroll As Int64
        Get
            EditorPositionPayroll = _EditorPositionPayroll
        End Get
        Set(ByVal value As Int64)
            _EditorPositionPayroll = value
        End Set
    End Property
    Public Property ApprovalRemarksPayroll As String
        Get
            ApprovalRemarksPayroll = _ApprovalRemarksPayroll
        End Get
        Set(ByVal value As String)
            _ApprovalRemarksPayroll = value
        End Set
    End Property
    Public Property ResultPayrollCode As String
        Get
            ResultPayrollCode = _ResultPayrollCode
        End Get
        Set(ByVal value As String)
            _ResultPayrollCode = value
        End Set
    End Property
    Public Property ResultPayrollDate As DateTime
        Get
            ResultPayrollDate = _ResultPayrollDate
        End Get
        Set(ByVal value As DateTime)
            _ResultPayrollDate = value
        End Set
    End Property
    Public Property ResultBatch As String
        Get
            ResultBatch = _ResultBatch
        End Get
        Set(ByVal value As String)
            _ResultBatch = value
        End Set
    End Property
    Public Property ResultSalaryOrTHR As String
        Get
            ResultSalaryOrTHR = _ResultSalaryOrTHR
        End Get
        Set(ByVal value As String)
            _ResultSalaryOrTHR = value
        End Set
    End Property
    Public Property TotalPayroll As Decimal
        Get
            TotalPayroll = _TotalPayroll
        End Get
        Set(ByVal value As Decimal)
            _TotalPayroll = value
        End Set
    End Property
    Public Property ProcessBatch As String
        Get
            ProcessBatch = _ProcessBatch
        End Get
        Set(ByVal value As String)
            _ProcessBatch = value
        End Set
    End Property

    Public Property PICByProcess As String
        Get
            PICByProcess = _PICByProcess
        End Get
        Set(ByVal value As String)
            _PICByProcess = value
        End Set
    End Property


    Public Property Process As String
        Get
            Process = _Process
        End Get
        Set(ByVal value As String)
            _Process = value
        End Set
    End Property

    Public Property ProcessLastDate As DateTime
        Get
            ProcessLastDate = _ProcessLastDate
        End Get
        Set(ByVal value As DateTime)
            _ProcessLastDate = value
        End Set
    End Property
    Public Property dtItem As DataTable
        Get
            dtItem = _dtItem
        End Get
        Set(ByVal value As DataTable)
            _dtItem = value
        End Set
    End Property
    Public Property ProcessDate As DateTime
        Get
            ProcessDate = _ProcessDate
        End Get
        Set(ByVal value As DateTime)
            _ProcessDate = value
        End Set
    End Property
    Public Property PkPayrollProcess() As Int64
        Get
            PkPayrollProcess = _PkPayrollProcess
        End Get
        Set(ByVal value As Int64)
            _PkPayrollProcess = value
        End Set
    End Property
    Public Property strSearch1PayrollProcess As DateTime
        Get
            strSearch1PayrollProcess = _strSearch1PayrollProcess
        End Get
        Set(ByVal value As DateTime)
            _strSearch1PayrollProcess = value
        End Set
    End Property
    Public Property strSearch2PayrollProcess As String
        Get
            strSearch2PayrollProcess = _strSearch2PayrollProcess
        End Get
        Set(ByVal value As String)
            _strSearch2PayrollProcess = value
        End Set
    End Property
    Public Property SearchTermPayrollProcess() As String
        Get
            SearchTermPayrollProcess = _SearchTermPayrollProcess
        End Get
        Set(ByVal value As String)
            _SearchTermPayrollProcess = value
        End Set
    End Property

    Public Property CurrentPagePayrollProcess() As Integer
        Get
            CurrentPagePayrollProcess = _CurrentPagePayrollProcess
        End Get
        Set(ByVal value As Integer)
            _CurrentPagePayrollProcess = value
        End Set
    End Property
    Public Property ResultPayrollProcess As Integer
        Get
            ResultPayrollProcess = _ResultPayrollProcess
        End Get
        Set(value As Integer)
            _ResultPayrollProcess = value
        End Set
    End Property

    Public Property OrderTermPayrollProcess() As String
        Get
            OrderTermPayrollProcess = _OrderTermPayrollProcess
        End Get
        Set(ByVal value As String)
            _OrderTermPayrollProcess = value
        End Set
    End Property
    Public Property PICByPayrollProcess() As Int64
        Get
            PICByPayrollProcess = _PICByPayrollProcess
        End Get
        Set(ByVal value As Int64)
            _PICByPayrollProcess = value
        End Set
    End Property
    Public Property PICDatePayrollProcess() As DateTime
        Get
            PICDatePayrollProcess = _PICDatePayrollProcess
        End Get
        Set(ByVal value As DateTime)
            _PICDatePayrollProcess = value
        End Set
    End Property

    Public Property DescriptionPayrollProcess() As String
        Get
            DescriptionPayrollProcess = _DescriptionPayrollProcess
        End Get
        Set(ByVal value As String)
            _DescriptionPayrollProcess = value
        End Set
    End Property
    Public Property PagePayrollProcess() As String
        Get
            PagePayrollProcess = _PagePayrollProcess
        End Get
        Set(ByVal value As String)
            _PagePayrollProcess = value
        End Set
    End Property
    Public Property TypePayrollProcess() As String
        Get
            TypePayrollProcess = _TypePayrollProcess
        End Get
        Set(ByVal value As String)
            _TypePayrollProcess = value
        End Set
    End Property
    'Working Hour'
    Public Property SearchTermWorking() As String
        Get
            SearchTermWorking = _SearchTermWorking
        End Get
        Set(ByVal value As String)
            _SearchTermWorking = value
        End Set
    End Property

    Public Property CurrentPageWorking() As Integer
        Get
            CurrentPageWorking = _CurrentPageWorking
        End Get
        Set(ByVal value As Integer)
            _CurrentPageWorking = value
        End Set
    End Property

    Public ReadOnly Property ResultWorking() As Integer
        Get
            ResultWorking = _ResultWorking
        End Get
    End Property

    Public Property OrderTermWorking() As String
        Get
            OrderTermWorking = _OrderTermWorking
        End Get
        Set(ByVal value As String)
            _OrderTermWorking = value
        End Set
    End Property
    Public Property strSearch1Working() As DateTime
        Get
            strSearch1Working = _strSearch1Working
        End Get
        Set(ByVal value As DateTime)
            _strSearch1Working = value
        End Set
    End Property

    Public Property strSearch2Working() As String
        Get
            strSearch2Working = _strSearch2Working
        End Get
        Set(ByVal value As String)
            _strSearch2Working = value
        End Set
    End Property
    Public Property PICByWorking() As Int64
        Get
            PICByWorking = _PICByWorking
        End Get
        Set(ByVal value As Int64)
            _PICByWorking = value
        End Set
    End Property
    Public Property PICDateWorking() As DateTime
        Get
            PICDateWorking = _PICDateWorking
        End Get
        Set(ByVal value As DateTime)
            _PICDateWorking = value
        End Set
    End Property
    Public Property DescriptionWorking() As String
        Get
            DescriptionWorking = _DescriptionWorking
        End Get
        Set(ByVal value As String)
            _DescriptionWorking = value
        End Set
    End Property
    Public Property DepartmentWorking() As String
        Get
            DepartmentWorking = _DepartmentWorking
        End Get
        Set(ByVal value As String)
            _DepartmentWorking = value
        End Set
    End Property
    Public Property WorkingCode() As String
        Get
            WorkingCode = _WorkingCode
        End Get
        Set(ByVal value As String)
            _WorkingCode = value
        End Set
    End Property
    Public Property PeriodWorking() As String
        Get
            PeriodWorking = _Period
        End Get
        Set(ByVal value As String)
            _Period = value
        End Set
    End Property
    Public Property PageWorking() As String
        Get
            PageWorking = _PageWorking
        End Get
        Set(ByVal value As String)
            _PageWorking = value
        End Set
    End Property
    Public Property WorkingDate() As DateTime
        Get
            WorkingDate = _WorkingDate
        End Get
        Set(ByVal value As DateTime)
            _WorkingDate = value
        End Set
    End Property
    Public Property dtWorking() As DataTable
        Get
            dtWorking = _dtWorking
        End Get
        Set(ByVal value As DataTable)
            _dtWorking = value
        End Set
    End Property
    Public Property dtWorking1() As DataTable
        Get
            dtWorking1 = _dtWorking1
        End Get
        Set(ByVal value As DataTable)
            _dtWorking1 = value
        End Set
    End Property
    Public Property FkDepartmentWorking() As Int64
        Get
            FkDepartmentWorking = _FkDepartmentWorking
        End Get
        Set(ByVal value As Int64)
            _FkDepartmentWorking = value
        End Set
    End Property
    Public Property TypeWorking() As String
        Get
            TypeWorking = _TypeWorking
        End Get
        Set(ByVal value As String)
            _TypeWorking = value
        End Set
    End Property
    Public Property PkWorking() As Int64
        Get
            PkWorking = _PkWorking
        End Get
        Set(ByVal value As Int64)
            _PkWorking = value
        End Set
    End Property
    'Attedance'
    Public Property PkAttedance() As Int64
        Get
            PkAttedance = _PkAttedance
        End Get
        Set(ByVal value As Int64)
            _PkAttedance = value
        End Set
    End Property

    Public Property CreatorByAttedance() As String
        Get
            CreatorByAttedance = _CreatorByAttedance
        End Get
        Set(ByVal value As String)
            _CreatorByAttedance = value
        End Set
    End Property
    Public Property PageAttedance As String
        Get
            PageAttedance = _PageAttedance
        End Get
        Set(ByVal value As String)
            _PageAttedance = value
        End Set
    End Property
    Public Property TypeAttedance As String
        Get
            TypeAttedance = _TypeAttedance
        End Get
        Set(ByVal value As String)
            _TypeAttedance = value
        End Set
    End Property
    Public Property PICByAttedance As Int64
        Get
            PICByAttedance = _PICByAttedance
        End Get
        Set(ByVal value As Int64)
            _PICByAttedance = value
        End Set
    End Property

    Public Property PICDateAttedance As DateTime
        Get
            PICDateAttedance = _PICDateAttedance
        End Get
        Set(ByVal value As DateTime)
            _PICDateAttedance = value
        End Set
    End Property

    Public Property DescriptionAttedance As String
        Get
            DescriptionAttedance = _DescriptionAttedance
        End Get
        Set(ByVal value As String)
            _DescriptionAttedance = value
        End Set
    End Property
    Public ReadOnly Property CreatorDate() As DateTime
        Get
            CreatorDate = _CreatorDate
        End Get
    End Property

    Public Property isActive() As Boolean
        Get
            isActive = _isActive
        End Get
        Set(ByVal value As Boolean)
            _isActive = value
        End Set
    End Property

    Public Property SearchCountAttedance() As Integer
        Get
            SearchCountAttedance = _SearchCountAttedance
        End Get
        Set(ByVal value As Integer)
            _SearchCountAttedance = value
        End Set
    End Property

    Public Property OrderTermAttedance() As String
        Get
            OrderTermAttedance = _OrderTermAttedance
        End Get
        Set(ByVal value As String)
            _OrderTermAttedance = value
        End Set
    End Property

    Public Property strSearch1Attedance() As String
        Get
            strSearch1Attedance = _strSearch1Attedance
        End Get
        Set(ByVal value As String)
            _strSearch1Attedance = value
        End Set
    End Property

    Public Property strSearch2Attedance() As String
        Get
            strSearch2Attedance = _strSearch2Attedance
        End Get
        Set(ByVal value As String)
            _strSearch2Attedance = value
        End Set
    End Property

    Public Property dtSearch1() As String
        Get
            dtSearch1 = _dtSearch1
        End Get
        Set(ByVal value As String)
            _dtSearch1 = value
        End Set
    End Property

    Public Property SearchTermAttedance() As String
        Get
            SearchTermAttedance = _SearchTermAttedance
        End Get
        Set(ByVal value As String)
            _SearchTermAttedance = value
        End Set
    End Property

    Public Property CurrentPageAttedance() As Integer
        Get
            CurrentPageAttedance = _CurrentPageAttedance
        End Get
        Set(ByVal value As Integer)
            _CurrentPageAttedance = value
        End Set
    End Property

    Public ReadOnly Property ResultAttedance() As Integer
        Get
            ResultAttedance = _ResultAttedance
        End Get
    End Property

    Public Property LastEditorDate() As DateTime
        Get
            LastEditorDate = _LastEditorDate
        End Get
        Set(ByVal value As DateTime)
            _LastEditorDate = value
        End Set
    End Property

    Public Property LastEditorBy() As String
        Get
            LastEditorBy = _LastEditorBy
        End Get
        Set(ByVal value As String)
            _LastEditorBy = value
        End Set
    End Property

    Public Property AttendanceDate() As DateTime
        Get
            AttendanceDate = _AttendanceDate
        End Get
        Set(ByVal value As DateTime)
            _AttendanceDate = value
        End Set
    End Property

    Public Property dtDetailAttedance() As DataTable
        Get
            dtDetailAttedance = _dtDetailAttedance
        End Get
        Set(ByVal value As DataTable)
            _dtDetailAttedance = value
        End Set
    End Property
    'Leave Request ' 
    Public Property PKLeaveRequest As Int64
        Get
            PKLeaveRequest = _PKLeaveRequest
        End Get
        Set(ByVal value As Int64)
            _PKLeaveRequest = value
        End Set
    End Property
    Public Property ApprovalStatusLeaveRequest As String
        Get
            ApprovalStatusLeaveRequest = _ApprovalStatusLeaveRequest
        End Get
        Set(ByVal value As String)
            _ApprovalStatusLeaveRequest = value
        End Set
    End Property
    Public Property ApprovalNameLeaveRequest As String
        Get
            ApprovalNameLeaveRequest = _ApprovalNameLeaveRequest
        End Get
        Set(ByVal value As String)
            _ApprovalNameLeaveRequest = value
        End Set
    End Property
    Public Property CreatorByLeaveRequest As String
        Get
            CreatorByLeaveRequest = _CreatorByLeaveRequest
        End Get
        Set(ByVal value As String)
            _CreatorByLeaveRequest = value
        End Set

    End Property
    Public Property LastEditorByLeaveRequest As String
        Get
            LastEditorByLeaveRequest = _LastEditorByLeaveRequest
        End Get
        Set(ByVal value As String)
            _LastEditorByLeaveRequest = value
        End Set

    End Property
    Public Property CreatorDateLeaveRequest As DateTime
        Get
            CreatorDateLeaveRequest = _CreatorDateLeaveRequest
        End Get
        Set(ByVal value As DateTime)
            _CreatorDateLeaveRequest = value
        End Set

    End Property
    Public Property PICPositionLeaveRequest As Int64
        Get
            PICPositionLeaveRequest = _PICPositionLeaveRequest
        End Get
        Set(ByVal value As Int64)
            _PICPositionLeaveRequest = value
        End Set
    End Property
    Public Property FullNameLeaveRequest As String
        Get
            FullNameLeaveRequest = _FullNameLeaveRequest
        End Get
        Set(ByVal value As String)
            _FullNameLeaveRequest = value
        End Set
    End Property
    Public Property ApprovalRemaksLeaveRequest As String
        Get
            ApprovalRemaksLeaveRequest = _ApprovalRemaksLeaveRequest
        End Get
        Set(ByVal value As String)
            _ApprovalRemaksLeaveRequest = value
        End Set
    End Property
    Public Property ApprovalLevelLeaveRequest As Integer
        Get
            ApprovalLevelLeaveRequest = _ApprovalLevelLeaveRequest
        End Get
        Set(ByVal value As Integer)
            _ApprovalLevelLeaveRequest = value
        End Set
    End Property
    Public Property ApprovalPositionLeaveRequest As Int64
        Get
            ApprovalPositionLeaveRequest = _ApprovalPositionLeaveRequest
        End Get
        Set(ByVal value As Int64)
            _ApprovalPositionLeaveRequest = value
        End Set
    End Property
    Public Property AlternatePositionLeaveRequest As Int64
        Get
            AlternatePositionLeaveRequest = _AlternatePositionLeaveRequest
        End Get
        Set(ByVal value As Int64)
            _AlternatePositionLeaveRequest = value
        End Set
    End Property
    Public Property LastEditorDateLeaveRequest As DateTime
        Get
            LastEditorDateLeaveRequest = _LastEditorDateLeaveRequest
        End Get
        Set(ByVal value As DateTime)
            _LastEditorDateLeaveRequest = value
        End Set
    End Property
    Public Property TypeLeaveRequest As String
        Get
            TypeLeaveRequest = _TypeLeaveRequest
        End Get
        Set(ByVal value As String)
            _TypeLeaveRequest = value
        End Set
    End Property

    Public Property CodeLeaveRequest As String
        Get
            CodeLeaveRequest = _CodeLeaveRequest
        End Get
        Set(ByVal value As String)
            _CodeLeaveRequest = value
        End Set
    End Property
    Public Property DateLeaveRequest As DateTime
        Get
            DateLeaveRequest = _DateLeaveRequest
        End Get
        Set(ByVal value As DateTime)
            _DateLeaveRequest = value
        End Set
    End Property
    Public Property CodeEmployeeLeaveRequest As String
        Get
            CodeEmployeeLeaveRequest = _CodeEmployeeLeaveRequest
        End Get
        Set(ByVal value As String)
            _CodeEmployeeLeaveRequest = value
        End Set
    End Property
    Public Property NameEmployeeLeaveRequest As String
        Get
            NameEmployeeLeaveRequest = _NameEmployeeLeaveRequest
        End Get
        Set(ByVal value As String)
            _NameEmployeeLeaveRequest = value
        End Set
    End Property
    Public Property FKUserLeaveRequest As Int64
        Get
            FKUserLeaveRequest = _Fk_CreatorUserLeaveRequest
        End Get
        Set(ByVal value As Int64)
            _Fk_CreatorUserLeaveRequest = value
        End Set
    End Property
    Public Property FKNameLeaveRequest As Int64
        Get
            FKNameLeaveRequest = _FkNameLeaveRequest
        End Get
        Set(ByVal value As Int64)
            _FkNameLeaveRequest = value
        End Set
    End Property
    Public Property FKDepartmentLeaveRequest As Int64
        Get
            FKDepartmentLeaveRequest = _FkDepartmentLeaveRequest
        End Get
        Set(ByVal value As Int64)
            _FkDepartmentLeaveRequest = value
        End Set
    End Property
    Public Property DepartmentLeaveRequest As String
        Get
            DepartmentLeaveRequest = _DepartmentLeaveRequest
        End Get
        Set(ByVal value As String)
            _DepartmentLeaveRequest = value
        End Set
    End Property

    Public Property DescriptionLeaveRequest As String
        Get
            DescriptionLeaveRequest = _DescriptionLeaveRequest
        End Get
        Set(ByVal value As String)
            _DescriptionLeaveRequest = value
        End Set
    End Property
    Public Property FkPICByEditorLeaveRequest() As Int64
        Get
            FkPICByEditorLeaveRequest = _FkPICByEditorLeaveRequest
        End Get
        Set(ByVal value As Int64)
            _FkPICByEditorLeaveRequest = value
        End Set
    End Property
    Public Property EditorLeaveRequest() As Int64
        Get
            EditorLeaveRequest = _EditorLeaveRequest
        End Get
        Set(ByVal value As Int64)
            _EditorLeaveRequest = value
        End Set
    End Property
    Public Property PICByLeaveRequest As Int64
        Get
            PICByLeaveRequest = _PICByLeaveRequest
        End Get
        Set(ByVal value As Int64)
            _PICByLeaveRequest = value
        End Set
    End Property

    Public Property PICDateLeaveRequest As DateTime
        Get
            PICDateLeaveRequest = _PICDateLeaveRequest
        End Get
        Set(ByVal value As DateTime)
            _PICDateLeaveRequest = value
        End Set
    End Property

    Public Property LeaveType() As Int64
        Get
            LeaveType = _LeaveType
        End Get
        Set(ByVal value As Int64)
            _LeaveType = value
        End Set
    End Property

    Public Property AnnualLeaveRemaining() As Decimal
        Get
            AnnualLeaveRemaining = _AnnualLeaveRemaining
        End Get
        Set(ByVal value As Decimal)
            _AnnualLeaveRemaining = value
        End Set
    End Property
    Public Property isHalfDay() As Boolean
        Get
            isHalfDay = _isHalfDays
        End Get
        Set(ByVal value As Boolean)
            _isHalfDays = value
        End Set
    End Property

    Public Property SpecialLeaveType() As Int64
        Get
            SpecialLeaveType = _SpecialLeaveType
        End Get
        Set(ByVal value As Int64)
            _SpecialLeaveType = value
        End Set
    End Property

    Public Property LeaveStartDate() As DateTime
        Get
            LeaveStartDate = _LeaveStartDate
        End Get
        Set(ByVal value As DateTime)
            _LeaveStartDate = value
        End Set
    End Property

    Public Property LeaveEndDate() As DateTime
        Get
            LeaveEndDate = _LeaveEndDate
        End Get
        Set(ByVal value As DateTime)
            _LeaveEndDate = value
        End Set
    End Property
    Public Property DateChange() As DateTime
        Get
            DateChange = _DateChange
        End Get
        Set(ByVal value As DateTime)
            _DateChange = value
        End Set
    End Property

    Public Property DateReplace() As DateTime
        Get
            DateReplace = _DateReplace
        End Get
        Set(ByVal value As DateTime)
            _DateReplace = value
        End Set
    End Property

    Public Property LeaveTaken() As Decimal
        Get
            LeaveTaken = _LeaveTaken
        End Get
        Set(ByVal value As Decimal)
            _LeaveTaken = value
        End Set
    End Property

    Public Property LeaveReason() As String
        Get
            LeaveReason = _LeaveReason
        End Get
        Set(ByVal value As String)
            _LeaveReason = value
        End Set
    End Property

    Public Property PhoneLeaveRequest() As String
        Get
            PhoneLeaveRequest = _PhoneLeaveRequest
        End Get
        Set(ByVal value As String)
            _PhoneLeaveRequest = value
        End Set
    End Property

    Public Property ReplacementDuringLeave() As String
        Get
            ReplacementDuringLeave = _ReplacementDuringLeave
        End Get
        Set(ByVal value As String)
            _ReplacementDuringLeave = value
        End Set
    End Property

    Public Property PageLeaveRequest As String
        Get
            PageLeaveRequest = _PageLeaveRequest
        End Get
        Set(ByVal value As String)
            _PageLeaveRequest = value
        End Set
    End Property
    Public Property SearchTermLeaveRequest As String
        Get
            SearchTermLeaveRequest = _SearchTermLeaveRequest
        End Get
        Set(ByVal value As String)
            _SearchTermLeaveRequest = value
        End Set
    End Property

    Public Property CurrentPageLeaveRequest As Integer
        Get
            CurrentPageLeaveRequest = _CurrentPageLeaveRequest
        End Get
        Set(ByVal value As Integer)
            _CurrentPageLeaveRequest = value
        End Set
    End Property

    Public ReadOnly Property ResultLeaveRequest As Integer
        Get
            ResultLeaveRequest = _ResultLeaveRequest
        End Get
    End Property
    Public ReadOnly Property ResultLeaveRequest1 As String
        Get
            ResultLeaveRequest1 = _ResultLeaveRequest1
        End Get
    End Property

    Public Property OrderTermLeaveRequest As String
        Get
            OrderTermLeaveRequest = _OrderTermLeaveRequest
        End Get
        Set(ByVal value As String)
            _OrderTermLeaveRequest = value
        End Set
    End Property

    Public Property strSearch1LeaveRequest As String
        Get
            strSearch1LeaveRequest = _strSearch1LeaveRequest
        End Get
        Set(ByVal value As String)
            _strSearch1LeaveRequest = value
        End Set
    End Property
    Public Property strSearch2LeaveRequest As String
        Get
            strSearch2LeaveRequest = _strSearch2LeaveRequest
        End Get
        Set(ByVal value As String)
            _strSearch2LeaveRequest = value
        End Set
    End Property
    'Overtime'
    Public Property PKOvertime As Int64
        Get
            PKOvertime = _PkOvertime
        End Get
        Set(ByVal value As Int64)
            _PkOvertime = value
        End Set
    End Property
    Public Property CodeOvertime() As String
        Get
            CodeOvertime = _CodeOvertime
        End Get
        Set(ByVal value As String)
            _CodeOvertime = value
        End Set
    End Property
    Public Property FkCreatorUserOvertime() As Int64
        Get
            FkCreatorUserOvertime = _FkCreatorUserOvertime
        End Get
        Set(ByVal value As Int64)
            _FkCreatorUserOvertime = value
        End Set
    End Property
    Public Property bolRequestForMe() As Boolean
        Get
            bolRequestForMe = _bolRequestForMe
        End Get
        Set(ByVal value As Boolean)
            _bolRequestForMe = value
        End Set
    End Property
    Public Property ApprovalStatusOvertime As String
        Get
            ApprovalStatusOvertime = _ApprovalStatusOvertime
        End Get
        Set(ByVal value As String)
            _ApprovalStatusOvertime = value
        End Set
    End Property
    Public Property ApprovalNameOvertime As String
        Get
            ApprovalNameOvertime = _ApprovalNameOvertime
        End Get
        Set(ByVal value As String)
            _ApprovalNameOvertime = value
        End Set
    End Property
    Public Property CreatorByOvertime As String
        Get
            CreatorByOvertime = _CreatorByOvertime
        End Get
        Set(ByVal value As String)
            _CreatorByOvertime = value
        End Set

    End Property
    Public Property LastEditorByOvertime As String
        Get
            LastEditorByOvertime = _LastEditorByOvertime
        End Get
        Set(ByVal value As String)
            _LastEditorByOvertime = value
        End Set

    End Property
    Public Property CreatorDateOvertime As DateTime
        Get
            CreatorDateOvertime = _CreatorDateOvertime
        End Get
        Set(ByVal value As DateTime)
            _CreatorDateOvertime = value
        End Set

    End Property
    Public Property PICPositionOvertime As Int64
        Get
            PICPositionOvertime = _PICPositionOvertime
        End Get
        Set(ByVal value As Int64)
            _PICPositionOvertime = value
        End Set
    End Property
    Public Property FullNameOvertime As String
        Get
            FullNameOvertime = _FullNameOvertime
        End Get
        Set(ByVal value As String)
            _FullNameOvertime = value
        End Set
    End Property
    Public Property ApprovalRemaksOvertime As String
        Get
            ApprovalRemaksOvertime = _ApprovalRemaksOvertime
        End Get
        Set(ByVal value As String)
            _ApprovalRemaksOvertime = value
        End Set
    End Property
    Public Property ApprovalLevelOvertime As Integer
        Get
            ApprovalLevelOvertime = _ApprovalLevelOvertime
        End Get
        Set(ByVal value As Integer)
            _ApprovalLevelOvertime = value
        End Set
    End Property
    Public Property ApprovalPositionOvertime As Int64
        Get
            ApprovalPositionOvertime = _ApprovalPositionOvertime
        End Get
        Set(ByVal value As Int64)
            _ApprovalPositionOvertime = value
        End Set
    End Property
    Public Property AlternatePositionOvertime As Int64
        Get
            AlternatePositionOvertime = _AlternatePositionOvertime
        End Get
        Set(ByVal value As Int64)
            _AlternatePositionOvertime = value
        End Set
    End Property
    Public Property LastEditorDateOvertime As DateTime
        Get
            LastEditorDateOvertime = _LastEditorDateOvertime
        End Get
        Set(ByVal value As DateTime)
            _LastEditorDateOvertime = value
        End Set
    End Property
    Public Property bolRequestForOthers() As Boolean
        Get
            bolRequestForOthers = _bolRequestForOthers
        End Get
        Set(ByVal value As Boolean)
            _bolRequestForOthers = value
        End Set
    End Property
    Public Property NikOvertime As String
        Get
            NikOvertime = _NIKOvertime
        End Get
        Set(ByVal value As String)
            _NIKOvertime = value
        End Set
    End Property

    Public Property NameOvertime As String
        Get
            NameOvertime = _NameOvertime
        End Get
        Set(ByVal value As String)
            _NameOvertime = value
        End Set
    End Property
    Public Property NameDoing As String
        Get
            NameDoing = _NameDoing
        End Get
        Set(ByVal value As String)
            _NameDoing = value
        End Set
    End Property
    Public Property NIKDoing As String
        Get
            NIKDoing = _NIKDoing
        End Get
        Set(ByVal value As String)
            _NIKDoing = value
        End Set
    End Property
    Public Property DateOvertime As DateTime
        Get
            DateOvertime = _DateOvetime
        End Get
        Set(ByVal value As DateTime)
            _DateOvetime = value
        End Set
    End Property

    Public Property TaskDetails As String
        Get
            TaskDetails = _TaskDetails
        End Get
        Set(ByVal value As String)
            _TaskDetails = value
        End Set
    End Property
    Public Property ValueOvertime As Decimal
        Get
            ValueOvertime = _ValueOvertime
        End Get
        Set(ByVal value As Decimal)
            _ValueOvertime = value
        End Set
    End Property

    Public Property DescriptionOvertime As String
        Get
            DescriptionOvertime = _DescriptionOvertime
        End Get
        Set(ByVal value As String)
            _DescriptionOvertime = value
        End Set
    End Property

    Public Property PICByOvertime As Int64
        Get
            PICByOvertime = _PICByOvertime
        End Get
        Set(ByVal value As Int64)
            _PICByOvertime = value
        End Set
    End Property
    Public Property FkPICByEditorOvertime() As Int64
        Get
            FkPICByEditorOvertime = _FkPICByEditorOvertime
        End Get
        Set(ByVal value As Int64)
            _FkPICByEditorOvertime = value
        End Set
    End Property
    Public Property EditorOvertime() As Int64
        Get
            EditorOvertime = _EditorOvertime
        End Get
        Set(ByVal value As Int64)
            _EditorOvertime = value
        End Set
    End Property

    Public Property PICDateOvertime As DateTime
        Get
            PICDateOvertime = _PICDateOvertime
        End Get
        Set(ByVal value As DateTime)
            _PICDateOvertime = value
        End Set
    End Property

    Public Property TypeOvertime As String
        Get
            TypeOvertime = _TypeOvertime
        End Get
        Set(ByVal value As String)
            _TypeOvertime = value
        End Set
    End Property

    Public Property PageOvertime As String
        Get
            PageOvertime = _PageOvertime
        End Get
        Set(ByVal value As String)
            _PageOvertime = value
        End Set
    End Property

    Public Property SearchTermOvertime As String
        Get
            SearchTermOvertime = _SearchTermOvertime
        End Get
        Set(ByVal value As String)
            _SearchTermOvertime = value
        End Set
    End Property

    Public Property CurrentPageOvertime As Integer
        Get
            CurrentPageOvertime = _CurrentPageOvertime
        End Get
        Set(ByVal value As Integer)
            _CurrentPageOvertime = value
        End Set
    End Property

    Public ReadOnly Property ResultOvertime As Integer
        Get
            ResultOvertime = _ResultOvertime
        End Get
    End Property
    Public ReadOnly Property ResultOvertime1 As String
        Get
            ResultOvertime1 = _ResultOvertime1
        End Get
    End Property

    Public Property OrderTermOvertime As String
        Get
            OrderTermOvertime = _OrderTermOvertime
        End Get
        Set(ByVal value As String)
            _OrderTermOvertime = value
        End Set
    End Property

    Public Property strSearch1Overtime As String
        Get
            strSearch1Overtime = _strSearch1Overtime
        End Get
        Set(ByVal value As String)
            _strSearch1Overtime = value
        End Set
    End Property
    Public Property dtDetailOvertime() As DataTable
        Get
            dtDetailOvertime = _dtDetailOvrtime
        End Get
        Set(ByVal value As DataTable)
            _dtDetailOvrtime = value
        End Set
    End Property
    Public Property strSearch2Overtime As String
        Get
            strSearch2Overtime = _strSearch2Overtime
        End Get
        Set(ByVal value As String)
            _strSearch2Overtime = value
        End Set
    End Property
    Public Property strSearch2RevOvertime As String
        Get
            strSearch2RevOvertime = _strSearch2RevOvertime
        End Get
        Set(ByVal value As String)
            _strSearch2RevOvertime = value
        End Set
    End Property
    Public Property PlantStart As DateTime
        Get
            PlantStart = _PlantoStartOvertime
        End Get
        Set(ByVal value As DateTime)
            _PlantoStartOvertime = value
        End Set
    End Property
    Public Property PlantEnd As DateTime
        Get
            PlantEnd = _PlantoEndOvertime
        End Get
        Set(ByVal value As DateTime)
            _PlantoEndOvertime = value
        End Set
    End Property
    Public Property PlantStartTime As DateTime
        Get
            PlantStartTime = _PlantoStartTime
        End Get
        Set(ByVal value As DateTime)
            _PlantoStartTime = value
        End Set
    End Property
    Public Property TypeOvertimeValue As String
        Get
            TypeOvertimeValue = _TypeOvertimeValue
        End Get
        Set(ByVal value As String)
            _TypeOvertimeValue = value
        End Set
    End Property
    Public Property PlantEndTime As DateTime
        Get
            PlantEndTime = _PlantoEndTime
        End Get
        Set(ByVal value As DateTime)
            _PlantoEndTime = value
        End Set
    End Property
    Public Property RealiEnding As DateTime
        Get
            RealiEnding = _RealizationEndingOvertime
        End Get
        Set(ByVal value As DateTime)
            _RealizationEndingOvertime = value
        End Set
    End Property
    Public Property RealiStart As DateTime
        Get
            RealiStart = _RealizationStartingOvertime
        End Get
        Set(ByVal value As DateTime)
            _RealizationStartingOvertime = value
        End Set
    End Property
    Public Property RealiTotal As Int64
        Get
            RealiTotal = _RealizationTotalOvertimeHour
        End Get
        Set(ByVal value As Int64)
            _RealizationTotalOvertimeHour = value
        End Set
    End Property
    Public Property FkPlantOvertime As Int64
        Get
            FkPlantOvertime = _FkPlantOvertime
        End Get
        Set(ByVal value As Int64)
            _FkPlantOvertime = value
        End Set
    End Property
    Public Property FkPlantOvertimeApproval As Int64
        Get
            FkPlantOvertimeApproval = _FkPlantOvertimeApproval
        End Get
        Set(ByVal value As Int64)
            _FkPlantOvertimeApproval = value
        End Set
    End Property
    Public Property FkPositionOvertime As Int64
        Get
            FkPositionOvertime = _FkPositionOvertime
        End Get
        Set(ByVal value As Int64)
            _FkPositionOvertime = value
        End Set
    End Property
    Public Property FkDepartmentOvertime As Int64
        Get
            FkDepartmentOvertime = _FkDepartmentOvertime
        End Get
        Set(ByVal value As Int64)
            _FkDepartmentOvertime = value
        End Set
    End Property
    Public Property PlantOvertime As String
        Get
            PlantOvertime = _PlantOvertime
        End Get
        Set(ByVal value As String)
            _PlantOvertime = value
        End Set
    End Property
    Public Property PositionOvertime As String
        Get
            PositionOvertime = _PositionOvertime
        End Get
        Set(ByVal value As String)
            _FkPositionOvertime = value
        End Set
    End Property
    Public Property DepartmentOvertime As String
        Get
            DepartmentOvertime = _DepartmentOvertime
        End Get
        Set(ByVal value As String)
            _DepartmentOvertime = value
        End Set
    End Property
    'Vehicle Usage

    Public Property PKVehicleUsage As Int64
        Get
            PKVehicleUsage = _PKVehicleUsage
        End Get
        Set(ByVal value As Int64)
            _PKVehicleUsage = value
        End Set
    End Property

    Public Property DescriptionVehicleUsage As String
        Get
            DescriptionVehicleUsage = _DescriptionVehicleUsage
        End Get
        Set(ByVal value As String)
            _DescriptionVehicleUsage = value
        End Set
    End Property
    Public Property DriverName As String
        Get
            DriverName = _DriverName
        End Get
        Set(ByVal value As String)
            _DriverName = value
        End Set
    End Property
    Public Property NoPol As String
        Get
            NoPol = _NoPol
        End Get
        Set(ByVal value As String)
            _NoPol = value
        End Set
    End Property
    Public Property VehicleName As String
        Get
            VehicleName = _VehicleName
        End Get
        Set(ByVal value As String)
            _VehicleName = value
        End Set
    End Property
    Public Property UsageCode As String
        Get
            UsageCode = _UsageCode
        End Get
        Set(ByVal value As String)
            _UsageCode = value
        End Set
    End Property

    Public Property UsageName As String
        Get
            UsageName = _UsageName
        End Get
        Set(ByVal value As String)
            _UsageName = value
        End Set
    End Property
    Public Property EmployeeUsage As String
        Get
            EmployeeUsage = _EmployeeUsage
        End Get
        Set(ByVal value As String)
            _EmployeeUsage = value
        End Set
    End Property
    Public Property EmployeeCodeUsage As String
        Get
            EmployeeCodeUsage = _EmployeeCodeUsage
        End Get
        Set(ByVal value As String)
            _EmployeeCodeUsage = value
        End Set
    End Property

    Public Property FKUsageEmployee As Int64
        Get
            FKUsageEmployee = _FKUsageEmployee
        End Get
        Set(ByVal value As Int64)
            _FKUsageEmployee = value
        End Set
    End Property

    Public Property Purpose As String
        Get
            Purpose = _Purpose
        End Get
        Set(ByVal value As String)
            _Purpose = value
        End Set
    End Property
    Public Property Destination As String
        Get
            Destination = _Destination
        End Get
        Set(ByVal value As String)
            _Destination = value
        End Set
    End Property
    Public Property VehicleUsage As String
        Get
            VehicleUsage = _VehicleUsage
        End Get
        Set(ByVal value As String)
            _VehicleUsage = value
        End Set
    End Property
    Public Property DriverUsage As String
        Get
            DriverUsage = _DriverUsage
        End Get
        Set(ByVal value As String)
            _DriverUsage = value
        End Set
    End Property

    Public Property Necessary As String
        Get
            Necessary = _Necessary
        End Get
        Set(ByVal value As String)
            _Necessary = value
        End Set
    End Property

    Public Property FkVehicle As Int64
        Get
            FkVehicle = _FkVehicle
        End Get
        Set(ByVal value As Int64)
            _FkVehicle = value
        End Set
    End Property


    Public Property FkDriver As Int64
        Get
            FkDriver = _FkDriver
        End Get
        Set(ByVal value As Int64)
            _FkDriver = value
        End Set
    End Property

    Public Property NoReg As String
        Get
            NoReg = _NoReg
        End Get
        Set(ByVal value As String)
            _NoReg = value
        End Set
    End Property

    Public Property Leave As DateTime
        Get
            Leave = _Leave
        End Get
        Set(ByVal value As DateTime)
            _Leave = value
        End Set
    End Property
    Public Property LeaveUsage As Date
        Get
            LeaveUsage = _LeaveUsage
        End Get
        Set(ByVal value As Date)
            _LeaveUsage = value
        End Set
    End Property
    Public Property ArrivedUsage As Date
        Get
            ArrivedUsage = _ArrivedUsage
        End Get
        Set(ByVal value As Date)
            _ArrivedUsage = value
        End Set
    End Property

    Public Property StartKM As Integer
        Get
            StartKM = _StartKM
        End Get
        Set(ByVal value As Integer)
            _StartKM = value
        End Set
    End Property

    Public Property Arrived As DateTime
        Get
            Arrived = _Arrived
        End Get
        Set(ByVal value As DateTime)
            _Arrived = value
        End Set
    End Property

    Public Property EndKM As Integer
        Get
            EndKM = _EndKM
        End Get
        Set(ByVal value As Integer)
            _EndKM = value
        End Set
    End Property

    Public Property DescriptionUsage As String
        Get
            DescriptionUsage = _DescriptionUsage
        End Get
        Set(ByVal value As String)
            _DescriptionUsage = value
        End Set
    End Property



    Public Property PICByUsage As Int64
        Get
            PICByUsage = _PICByUsage
        End Get
        Set(ByVal value As Int64)
            _PICByUsage = value
        End Set
    End Property


    Public Property PICDateUsage As DateTime
        Get
            PICDateUsage = _PICDateUsage
        End Get
        Set(ByVal value As DateTime)
            _PICDateUsage = value
        End Set
    End Property

    Public Property TypeUsage As String
        Get
            TypeUsage = _TypeUsage
        End Get
        Set(ByVal value As String)
            _TypeUsage = value
        End Set
    End Property

    Public Property PageUsage As String
        Get
            PageUsage = _PageUsage
        End Get
        Set(ByVal value As String)
            _PageUsage = value
        End Set
    End Property

    Public Property SearchTermUsage As String
        Get
            SearchTermUsage = _SearchTermUsage
        End Get
        Set(ByVal value As String)
            _SearchTermUsage = value
        End Set
    End Property

    Public Property CurrentPageUsage As Integer
        Get
            CurrentPageUsage = _CurrentPageUsage
        End Get
        Set(ByVal value As Integer)
            _CurrentPageUsage = value
        End Set
    End Property

    Public Property ResultUsage As Integer
        Get
            ResultUsage = _ResultUsage
        End Get
        Set(ByVal value As Integer)
            _TypeUsage = value
        End Set
    End Property

    Public Property OrderTermUsage As String
        Get
            OrderTermUsage = _OrderTermUsage
        End Get
        Set(ByVal value As String)
            _OrderTermUsage = value
        End Set
    End Property

    Public Property strSearch1Usage As String
        Get
            strSearch1Usage = _strSearch1Usage
        End Get
        Set(ByVal value As String)
            _strSearch1Usage = value
        End Set
    End Property
    Public Property strSearch2Usage As String
        Get
            strSearch2Usage = _strSearch2Usage
        End Get
        Set(ByVal value As String)
            _strSearch2Usage = value
        End Set
    End Property

    Public Property TotalPlanHourofUsage As Int64
        Get
            TotalPlanHourofUsage = _TotalPlanHourofUsage
        End Get
        Set(ByVal value As Int64)
            _TotalPlanHourofUsage = value
        End Set
    End Property
    'Housing Allowance

    Public Property ResultHousing As Integer
        Get
            ResultHousing = _ResultHousing
        End Get
        Set(ByVal value As Integer)
            _ResultHousing = value
        End Set
    End Property

    Public Property strSearch1Housing As String
        Get
            strSearch1Housing = _strSearch1Housing
        End Get
        Set(ByVal value As String)
            _strSearch1Housing = value
        End Set
    End Property
    Public Property TypeHousing As String
        Get
            TypeHousing = _TypeHousing
        End Get
        Set(ByVal value As String)
            _TypeHousing = value
        End Set
    End Property
    Public Property PageHousing As String
        Get
            PageHousing = _PageHousing
        End Get
        Set(ByVal value As String)
            _PageHousing = value
        End Set
    End Property
    Public Property PICDateHousing As DateTime
        Get
            PICDateHousing = _PICDateHousing
        End Get
        Set(ByVal value As DateTime)
            _PICDateHousing = value
        End Set
    End Property
    Public Property strSearch2Housing As String
        Get
            strSearch2Housing = _strSearch2Housing
        End Get
        Set(ByVal value As String)
            _strSearch2Housing = value
        End Set
    End Property
    Public Property CurrentPageHousing As Integer
        Get
            CurrentPageHousing = _CurrentPageHousing
        End Get
        Set(ByVal value As Integer)
            _CurrentPageHousing = value
        End Set
    End Property

    Public Property SearchTermHousing As String
        Get
            SearchTermHousing = _SearchTermHousing
        End Get
        Set(ByVal value As String)
            _SearchTermHousing = value
        End Set
    End Property

    Public Property OrderTermHousing As String
        Get
            OrderTermHousing = _OrderTermHousing
        End Get
        Set(ByVal value As String)
            _OrderTermHousing = value
        End Set
    End Property


    Public Property PICByHousing As Int64
        Get
            PICByHousing = _PICByHousing
        End Get
        Set(ByVal value As Int64)
            _PICByHousing = value
        End Set
    End Property

    Public Property PkHousing As Int64
        Get
            PkHousing = _PkHousing
        End Get
        Set(ByVal value As Int64)
            _PkHousing = value
        End Set
    End Property

    Public Property HousingCode As String
        Get
            HousingCode = _HousingCode
        End Get
        Set(ByVal value As String)
            _HousingCode = value
        End Set
    End Property
    Public Property HousingName As String
        Get
            HousingName = _HousingName
        End Get
        Set(ByVal value As String)
            _HousingName = value
        End Set
    End Property
    Public Property HousingDescription As String
        Get
            HousingDescription = _HousingDescription
        End Get
        Set(ByVal value As String)
            _HousingDescription = value
        End Set
    End Property
    Public Property HousingAllowance As Integer
        Get
            HousingAllowance = _HousingAllowance
        End Get
        Set(ByVal value As Integer)
            _HousingAllowance = value
        End Set
    End Property


    'Meal Allowance
    Public Property ResultMeal As Integer
        Get
            ResultMeal = _ResultMeal
        End Get
        Set(ByVal value As Integer)
            _ResultMeal = value
        End Set
    End Property

    Public Property strSearch1meal As String
        Get
            strSearch1meal = _strSearch1Meal
        End Get
        Set(ByVal value As String)
            _strSearch1Meal = value
        End Set
    End Property
    Public Property strSearch2meal As String
        Get
            strSearch2meal = _strSearch2Meal
        End Get
        Set(ByVal value As String)
            _strSearch2Meal = value
        End Set
    End Property
    Public Property CurrentPagemeal As Integer
        Get
            CurrentPagemeal = _CurrentPagemeal
        End Get
        Set(ByVal value As Integer)
            _CurrentPagemeal = value
        End Set
    End Property

    Public Property SearchTermmeal As String
        Get
            SearchTermmeal = _SearchTermmeal
        End Get
        Set(ByVal value As String)
            _SearchTermmeal = value
        End Set
    End Property

    Public Property OrderTermmeal As String
        Get
            OrderTermmeal = _OrderTermmeal
        End Get
        Set(ByVal value As String)
            _OrderTermmeal = value
        End Set
    End Property

    Public Property PICByMeal As Int64
        Get
            PICByMeal = _PicByMeal
        End Get
        Set(ByVal value As Int64)
            _PicByMeal = value
        End Set
    End Property

    Public Property PkMeal As Int64
        Get
            PkMeal = _PkMeal
        End Get
        Set(ByVal value As Int64)
            _PkMeal = value
        End Set
    End Property

    Public Property MealCode As String
        Get
            MealCode = _MealCode
        End Get
        Set(ByVal value As String)
            _MealCode = value
        End Set
    End Property
    Public Property MealName As String
        Get
            MealName = _MealName
        End Get
        Set(ByVal value As String)
            _MealName = value
        End Set
    End Property
    Public Property MealDescription As String
        Get
            MealDescription = _MealDescription
        End Get
        Set(ByVal value As String)
            _MealDescription = value
        End Set
    End Property
    Public Property MealAllowance As Integer
        Get
            MealAllowance = _MealAllowance
        End Get
        Set(ByVal value As Integer)
            _MealAllowance = value
        End Set
    End Property

    'Tenure Allowance


    Public Property ResultTenure As Integer
        Get
            ResultTenure = _ResultTenure
        End Get
        Set(ByVal value As Integer)
            _ResultTenure = value
        End Set
    End Property

    Public Property strSearch1Tenure As String
        Get
            strSearch1Tenure = _strSearch1Tenure
        End Get
        Set(ByVal value As String)
            _strSearch1Tenure = value
        End Set
    End Property
    Public Property strSearch2Tenure As String
        Get
            strSearch2Tenure = _strSearch2Tenure
        End Get
        Set(ByVal value As String)
            _strSearch2Tenure = value
        End Set
    End Property

    Public Property CurrentPageTenure As Integer
        Get
            CurrentPageTenure = _CurrentPageTenure
        End Get
        Set(ByVal value As Integer)
            _CurrentPageTenure = value
        End Set
    End Property

    Public Property SearchTermTenure As String
        Get
            SearchTermTenure = _SearchTermTenure
        End Get
        Set(ByVal value As String)
            _SearchTermTenure = value
        End Set
    End Property

    Public Property OrderTermTenure As String
        Get
            OrderTermTenure = _OrderTermTenure
        End Get
        Set(ByVal value As String)
            _OrderTermTenure = value
        End Set
    End Property

    Public Property PICByTenure As Int64
        Get
            PICByTenure = _PicByTenure
        End Get
        Set(ByVal value As Int64)
            _PicByTenure = value
        End Set
    End Property
    Public Property PkTenure As Int64
        Get
            PkTenure = _PkTenure
        End Get
        Set(ByVal value As Int64)
            _PkTenure = value
        End Set
    End Property

    Public Property TenureCode As String
        Get
            TenureCode = _TenureCode
        End Get
        Set(ByVal value As String)
            _TenureCode = value
        End Set
    End Property
    Public Property TenureName As String
        Get
            TenureName = _TenureName
        End Get
        Set(ByVal value As String)
            _TenureName = value
        End Set
    End Property
    Public Property TenureDescription As String
        Get
            TenureDescription = _TenureDescription
        End Get
        Set(ByVal value As String)
            _TenureDescription = value
        End Set
    End Property
    Public Property TenureAllowance As Integer
        Get
            TenureAllowance = _TenureAllowance
        End Get
        Set(ByVal value As Integer)
            _TenureAllowance = value
        End Set
    End Property


    'P. Position


    Public Property ResultPPosition As Integer
        Get
            ResultPPosition = _ResultPPosition
        End Get
        Set(ByVal value As Integer)
            _ResultPPosition = value
        End Set
    End Property

    Public Property strSearch1PPosition As String
        Get
            strSearch1PPosition = _strSearch1PPosition
        End Get
        Set(ByVal value As String)
            _strSearch1PPosition = value
        End Set
    End Property
    Public Property strSearch2PPosition As String
        Get
            strSearch2PPosition = _strSearch2PPosition
        End Get
        Set(ByVal value As String)
            _strSearch2PPosition = value
        End Set
    End Property

    Public Property CurrentPagePPosition As Integer
        Get
            CurrentPagePPosition = _CurrentPagePPosition
        End Get
        Set(ByVal value As Integer)
            _CurrentPagePPosition = value
        End Set
    End Property

    Public Property SearchTermPPosition As String
        Get
            SearchTermPPosition = _SearchTermPPosition
        End Get
        Set(ByVal value As String)
            _SearchTermPPosition = value
        End Set
    End Property

    Public Property OrderTermPPosition As String
        Get
            OrderTermPPosition = _OrderTermPPosition
        End Get
        Set(ByVal value As String)
            _OrderTermPPosition = value
        End Set
    End Property

    Public Property PICByPPosition As Int64
        Get
            PICByPPosition = _PicByPPosition
        End Get
        Set(ByVal value As Int64)
            _PicByPPosition = value
        End Set
    End Property
    Public Property PkPPosition As Int64
        Get
            PkPPosition = _PkPPosition
        End Get
        Set(ByVal value As Int64)
            _PkPPosition = value
        End Set
    End Property


    Public Property FkPositionHead As Int64
        Get
            FkPositionHead = _FkPositionHead
        End Get
        Set(ByVal value As Int64)
            _FkPositionHead = value
        End Set
    End Property

    Public Property FkSubordinate As Int64
        Get
            FkSubordinate = _FkSubordinate
        End Get
        Set(ByVal value As Int64)
            _FkSubordinate = value
        End Set
    End Property


    Public Property FkDepartmentPosition As Int64
        Get
            FkDepartmentPosition = _FkDepartmentPosition
        End Get
        Set(ByVal value As Int64)
            _FkDepartmentPosition = value
        End Set
    End Property

    Public Property DepartmentPosition As String
        Get
            DepartmentPosition = _DepartmentPosition
        End Get
        Set(ByVal value As String)
            _DepartmentPosition = value
        End Set
    End Property
    Public Property PositionHead As String
        Get
            PositionHead = _PositionHead
        End Get
        Set(ByVal value As String)
            _PositionHead = value
        End Set
    End Property

    Public Property PositionSub As String
        Get
            PositionSub = _PositionSub
        End Get
        Set(ByVal value As String)
            _PositionSub = value
        End Set
    End Property

    Public Property PPositionCode As String
        Get
            PPositionCode = _PPositionCode
        End Get
        Set(ByVal value As String)
            _PPositionCode = value
        End Set
    End Property
    Public Property VehiclePPosition As Boolean
        Get
            VehiclePPosition = _VehiclePPosition
        End Get
        Set(ByVal value As Boolean)
            _VehiclePPosition = value
        End Set
    End Property
    Public Property PPositionName As String
        Get
            PPositionName = _PPositionName
        End Get
        Set(ByVal value As String)
            _PPositionName = value
        End Set
    End Property
    Public Property PPositionDescription As String
        Get
            PPositionDescription = _PPositionDescription
        End Get
        Set(ByVal value As String)
            _PPositionDescription = value
        End Set
    End Property


    'Other Allowance

    Public Property ResultOther As Integer
        Get
            ResultOther = _ResultOther
        End Get
        Set(ByVal value As Integer)
            _ResultOther = value
        End Set
    End Property

    Public Property strSearch1Other As String
        Get
            strSearch1Other = _strSearch1Other
        End Get
        Set(ByVal value As String)
            _strSearch1Other = value
        End Set
    End Property
    Public Property strSearch2Other As String
        Get
            strSearch2Other = _strSearch2Other
        End Get
        Set(ByVal value As String)
            _strSearch2Other = value
        End Set
    End Property
    Public Property CurrentPageOther As Integer
        Get
            CurrentPageOther = _CurrentPageOther
        End Get
        Set(ByVal value As Integer)
            _CurrentPageOther = value
        End Set
    End Property

    Public Property SearchTermOther As String
        Get
            SearchTermOther = _SearchTermOther
        End Get
        Set(ByVal value As String)
            _SearchTermOther = value
        End Set
    End Property

    Public Property OrderTermOther As String
        Get
            OrderTermOther = _OrderTermOther
        End Get
        Set(ByVal value As String)
            _OrderTermOther = value
        End Set
    End Property

    Public Property PICByOther As Int64
        Get
            PICByOther = _PicByOther
        End Get
        Set(ByVal value As Int64)
            _PicByOther = value
        End Set
    End Property
    Public Property PkOther As Int64
        Get
            PkOther = _PkOther
        End Get
        Set(ByVal value As Int64)
            _PkOther = value
        End Set
    End Property

    Public Property OtherCode As String
        Get
            OtherCode = _OtherCode
        End Get
        Set(ByVal value As String)
            _OtherCode = value
        End Set
    End Property
    Public Property OtherName As String
        Get
            OtherName = _OtherName
        End Get
        Set(ByVal value As String)
            _OtherName = value
        End Set
    End Property
    Public Property OtherDescription As String
        Get
            OtherDescription = _OtherDescription
        End Get
        Set(ByVal value As String)
            _OtherDescription = value
        End Set
    End Property
    Public Property OtherAllowance As Integer
        Get
            OtherAllowance = _OtherAllowance
        End Get
        Set(ByVal value As Integer)
            _OtherAllowance = value
        End Set
    End Property

    'Holiday
    Public Property PkHoliday As Int64
        Get
            PkHoliday = _PkHoliday
        End Get
        Set(ByVal value As Int64)
            _PkHoliday = value
        End Set
    End Property
    'Position

    Public Property PkPosition As Int64
        Get
            PkPosition = _PkPosition
        End Get
        Set(ByVal value As Int64)
            _PkPosition = value
        End Set
    End Property

    Public Property PositionCode As String
        Get
            PositionCode = _PositionCode
        End Get
        Set(ByVal value As String)
            _PositionCode = value
        End Set
    End Property

    Public Property PositionAllowance As Integer
        Get
            PositionAllowance = _PositionAllowance
        End Get
        Set(ByVal value As Integer)
            _PositionAllowance = value
        End Set
    End Property

    Public Property DescriptionPosition As String
        Get
            DescriptionPosition = _DescripionPosition
        End Get
        Set(ByVal value As String)
            _DescripionPosition = value
        End Set
    End Property
    Public Property DescriptionPPosition As String
        Get
            DescriptionPPosition = _DescriptionPPosition
        End Get
        Set(ByVal value As String)
            _DescriptionPPosition = value
        End Set
    End Property
    Public Property TypePosition As String
        Get
            TypePosition = _TypePosition
        End Get
        Set(ByVal value As String)
            _TypePosition = value
        End Set
    End Property
    Public Property TypePPosition As String
        Get
            TypePPosition = _TypePPosition
        End Get
        Set(ByVal value As String)
            _TypePPosition = value
        End Set
    End Property

    Public Property PagePosition As String
        Get
            PagePosition = _PagePosition
        End Get
        Set(ByVal value As String)
            _PagePosition = value
        End Set
    End Property
    Public Property PagePPosition As String
        Get
            PagePPosition = _PagePPosition
        End Get
        Set(ByVal value As String)
            _PagePPosition = value
        End Set
    End Property
    Public Property SearchTermPosition As String
        Get
            SearchTermPosition = _SearchTermPosition
        End Get
        Set(ByVal value As String)
            _SearchTermPosition = value
        End Set
    End Property

    Public Property CurrentPagePosition As Integer
        Get
            CurrentPagePosition = _CurrentPagePosition
        End Get
        Set(ByVal value As Integer)
            _CurrentPagePosition = value
        End Set
    End Property

    Public ReadOnly Property ResultPosition As Integer
        Get
            ResultPosition = _ResultPosition
        End Get
    End Property

    Public Property OrderTermPosition As String
        Get
            OrderTermPosition = _OrderTermPosition
        End Get
        Set(ByVal value As String)
            _OrderTermPosition = value
        End Set
    End Property

    Public Property strSearch1Position As String
        Get
            strSearch1Position = _strSearch1Position
        End Get
        Set(ByVal value As String)
            _strSearch1Position = value
        End Set
    End Property

    Public Property strSearch2Position As String
        Get
            strSearch2Position = _strSearch2Position
        End Get
        Set(ByVal value As String)
            _strSearch2Position = value
        End Set
    End Property

    Public Property PICDatePosition As DateTime
        Get
            PICDatePosition = _PICDatePosition
        End Get
        Set(ByVal value As DateTime)
            _PICDatePosition = value
        End Set
    End Property
    Public Property PICDatePPosition As DateTime
        Get
            PICDatePPosition = _PICDatePPosition
        End Get
        Set(ByVal value As DateTime)
            _PICDatePPosition = value
        End Set
    End Property

    Public Property PICByPosition As Int64
        Get
            PICByPosition = _PICByPosition
        End Get
        Set(ByVal value As Int64)
            _PICByPosition = value
        End Set
    End Property
    'Transport Allowance

    Public Property PkTransportAllowance As Int64
        Get
            PkTransportAllowance = _PkTransportAllowance
        End Get
        Set(ByVal value As Int64)
            _PkTransportAllowance = value
        End Set
    End Property

    Public Property TransportAllowanceCode As String
        Get
            TransportAllowanceCode = _TransportAllowanceCode
        End Get
        Set(ByVal value As String)
            _TransportAllowanceCode = value
        End Set
    End Property

    Public Property TransportAllowanceName As String
        Get
            TransportAllowanceName = _TransportAllowanceName
        End Get
        Set(ByVal value As String)
            _TransportAllowanceName = value
        End Set
    End Property

    Public Property ValueTransportAllowance As Integer
        Get
            ValueTransportAllowance = _ValueTransportAllowance
        End Get
        Set(ByVal value As Integer)
            _ValueTransportAllowance = value
        End Set
    End Property

    Public Property DescriptionTransportAllowance As String
        Get
            DescriptionTransportAllowance = _DescripionTransportAllowance
        End Get
        Set(ByVal value As String)
            _DescripionTransportAllowance = value
        End Set
    End Property

    Public Property TypeTransportAllowance As String
        Get
            TypeTransportAllowance = _TypeTransportAllowance
        End Get
        Set(ByVal value As String)
            _TypeTransportAllowance = value
        End Set
    End Property

    Public Property PageTransportAllowance As String
        Get
            PageTransportAllowance = _PageTransportAllowance
        End Get
        Set(ByVal value As String)
            _PageTransportAllowance = value
        End Set
    End Property

    Public Property SearchTermTransportAllowance As String
        Get
            SearchTermTransportAllowance = _SearchTermTransportAllowance
        End Get
        Set(ByVal value As String)
            _SearchTermTransportAllowance = value
        End Set
    End Property

    Public Property CurrentPageTransportAllowance As Integer
        Get
            CurrentPageTransportAllowance = _CurrentPageTransportAllowance
        End Get
        Set(ByVal value As Integer)
            _CurrentPageTransportAllowance = value
        End Set
    End Property

    Public ReadOnly Property ResultTransportAllowance As Integer
        Get
            ResultTransportAllowance = _ResultTransportAllowance
        End Get
    End Property

    Public Property OrderTermTransportAllowance As String
        Get
            OrderTermTransportAllowance = _OrderTermTransportAllowance
        End Get
        Set(ByVal value As String)
            _OrderTermTransportAllowance = value
        End Set
    End Property

    Public Property strSearch1TransportAllowance As String
        Get
            strSearch1TransportAllowance = _strSearch1TransportAllowance
        End Get
        Set(ByVal value As String)
            _strSearch1TransportAllowance = value
        End Set
    End Property

    Public Property strSearch2TransportAllowance As String
        Get
            strSearch2TransportAllowance = _strSearch2TransportAllowance
        End Get
        Set(ByVal value As String)
            _strSearch2TransportAllowance = value
        End Set
    End Property

    Public Property PICDateTransportAllowance As DateTime
        Get
            PICDateTransportAllowance = _PICDateTransportAllowance
        End Get
        Set(ByVal value As DateTime)
            _PICDateTransportAllowance = value
        End Set
    End Property

    Public Property PICByTransportAllowance As Int64
        Get
            PICByTransportAllowance = _PICByTransportAllowance
        End Get
        Set(ByVal value As Int64)
            _PICByTransportAllowance = value
        End Set
    End Property

    'Premi Allowance
    Public Property PICDatePremiAllowance As DateTime
        Get
            PICDatePremiAllowance = _PICDatePremiAllowance
        End Get
        Set(ByVal value As DateTime)
            _PICDatePremiAllowance = value
        End Set
    End Property

    Public Property PkPremiAllowance As Int64
        Get
            PkPremiAllowance = _PkPremiAllowance
        End Get
        Set(ByVal value As Int64)
            _PkPremiAllowance = value
        End Set
    End Property

    Public Property PremiAllowanceCode As String
        Get
            PremiAllowanceCode = _PremiAllowanceCode
        End Get
        Set(ByVal value As String)
            _PremiAllowanceCode = value
        End Set
    End Property

    Public Property PremiAllowanceName As String
        Get
            PremiAllowanceName = _PremiAllowanceName
        End Get
        Set(ByVal value As String)
            _PremiAllowanceName = value
        End Set
    End Property

    Public Property ValuePremiAllowance As Integer
        Get
            ValuePremiAllowance = _ValuePremiAllowance
        End Get
        Set(ByVal value As Integer)
            _ValuePremiAllowance = value
        End Set
    End Property

    Public Property DescriptionPremiAllowance As String
        Get
            DescriptionPremiAllowance = _DescriptionPremiAllowance
        End Get
        Set(ByVal value As String)
            _DescriptionPremiAllowance = value
        End Set
    End Property

    Public Property TypePremiAllowance As String
        Get
            TypePremiAllowance = _TypePremiAllowance
        End Get
        Set(ByVal value As String)
            _TypePremiAllowance = value
        End Set
    End Property

    Public Property PagePremiAllowance As String
        Get
            PagePremiAllowance = _PagePremiAllowance
        End Get
        Set(ByVal value As String)
            _PagePremiAllowance = value
        End Set
    End Property

    Public Property SearchTermPremiAllowance As String
        Get
            SearchTermPremiAllowance = _SearchTermPremiAllowance
        End Get
        Set(ByVal value As String)
            _SearchTermPremiAllowance = value
        End Set
    End Property

    Public Property CurrentPagePremiAllowance As Integer
        Get
            CurrentPagePremiAllowance = _CurrentPagePremiAllowance
        End Get
        Set(ByVal value As Integer)
            _CurrentPagePremiAllowance = value
        End Set
    End Property

    Public ReadOnly Property ResultPremiAllowance As Integer
        Get
            ResultPremiAllowance = _ResultPremiAllowance
        End Get
    End Property

    Public Property OrderTermPremiAllowance As String
        Get
            OrderTermPremiAllowance = _OrderTermPremiAllowance
        End Get
        Set(ByVal value As String)
            _OrderTermPremiAllowance = value
        End Set
    End Property

    Public Property strSearch1PremiAllowance As String
        Get
            strSearch1PremiAllowance = _strSearch1PremiAllowance
        End Get
        Set(ByVal value As String)
            _strSearch1PremiAllowance = value
        End Set
    End Property

    Public Property strSearch2PremiAllowance As String
        Get
            strSearch2PremiAllowance = _strSearch2PremiAllowance
        End Get
        Set(ByVal value As String)
            _strSearch2PremiAllowance = value
        End Set
    End Property
    Public Property PICByPremiAllowance As Int64
        Get
            PICByPremiAllowance = _PICByPremiAllowance
        End Get
        Set(ByVal value As Int64)
            _PICByPremiAllowance = value
        End Set
    End Property
    'Application
    Public Property PKApplication As Int64
        Get
            PKApplication = _PKApplication
        End Get
        Set(ByVal value As Int64)
            _PKApplication = value
        End Set
    End Property

    Public Property TypeApplication As String
        Get
            TypeApplication = _TypeApplication
        End Get
        Set(ByVal value As String)
            _TypeApplication = value
        End Set
    End Property

    Public Property CodeApplication As String
        Get
            CodeApplication = _CodeApplication
        End Get
        Set(ByVal value As String)
            _CodeApplication = value
        End Set
    End Property
    Public Property FkCreatorUserMutasion As Int64
        Get
            FkCreatorUserMutasion = _FkCreatorUserMutasion
        End Get
        Set(ByVal value As Int64)
            _FkCreatorUserMutasion = value
        End Set
    End Property
    Public Property ApprovalStatusMutasion As String
        Get
            ApprovalStatusMutasion = _ApprovalStatus
        End Get
        Set(ByVal value As String)
            _ApprovalStatus = value
        End Set
    End Property
    Public Property ApprovalNameMutasion As String
        Get
            ApprovalNameMutasion = _ApprovalName
        End Get
        Set(ByVal value As String)
            _ApprovalName = value
        End Set
    End Property
    Public Property CreatorByMutasion As String
        Get
            CreatorByMutasion = _CreatorByMutasion
        End Get
        Set(ByVal value As String)
            _CreatorByMutasion = value
        End Set

    End Property
    Public Property LastEditorByMutasion As String
        Get
            LastEditorByMutasion = _LastEditorByMutasion
        End Get
        Set(ByVal value As String)
            _LastEditorByMutasion = value
        End Set

    End Property
    Public Property CreatorDateMutasion As DateTime
        Get
            CreatorDateMutasion = _CreatorDateMutasion
        End Get
        Set(ByVal value As DateTime)
            _CreatorDateMutasion = value
        End Set

    End Property
    Public Property PICPositionMutasion As Int64
        Get
            PICPositionMutasion = _PICPositionMutasion
        End Get
        Set(ByVal value As Int64)
            _PICPositionMutasion = value
        End Set
    End Property
    Public Property FullNameMutasion As String
        Get
            FullNameMutasion = _FullNameMutasion
        End Get
        Set(ByVal value As String)
            _FullNameMutasion = value
        End Set
    End Property
    Public Property ApprovalRemaksMutasion As String
        Get
            ApprovalRemaksMutasion = _ApprovalRemaksMutasion
        End Get
        Set(ByVal value As String)
            _ApprovalRemaksMutasion = value
        End Set
    End Property
    Public Property ApprovalLevelMutasion As Integer
        Get
            ApprovalLevelMutasion = _ApprovalLevelMutasion
        End Get
        Set(ByVal value As Integer)
            _ApprovalLevelMutasion = value
        End Set
    End Property
    Public Property ApprovalPositionMutasion As Int64
        Get
            ApprovalPositionMutasion = _ApprovalPositionMutasion
        End Get
        Set(ByVal value As Int64)
            _ApprovalPositionMutasion = value
        End Set
    End Property
    Public Property AlternatePositionMutasion As Int64
        Get
            AlternatePositionMutasion = _AlternatePositionMutasion
        End Get
        Set(ByVal value As Int64)
            _AlternatePositionMutasion = value
        End Set
    End Property
    Public Property LastEditorDateMutasion As DateTime
        Get
            LastEditorDateMutasion = _LastEditorDateMutasion
        End Get
        Set(ByVal value As DateTime)
            _LastEditorDateMutasion = value
        End Set
    End Property
    Public Property NIKMutasion As String
        Get
            NIKMutasion = _NIKMutasion
        End Get
        Set(ByVal value As String)
            _NIKMutasion = value
        End Set
    End Property
    Public Property NameApplication As Int64
        Get
            NameApplication = _NameApplication
        End Get
        Set(ByVal value As Int64)
            _NameApplication = value
        End Set
    End Property
    Public Property NameMutasion As String
        Get
            NameMutasion = _NameMutasion
        End Get
        Set(ByVal value As String)
            _NameMutasion = value
        End Set
    End Property
    Public Property Department As Int64
        Get
            Department = _Department
        End Get
        Set(ByVal value As Int64)
            _Department = value
        End Set
    End Property
    Public Property FkPlantMutasion As Int64
        Get
            FkPlantMutasion = _FkPlantMutasion
        End Get
        Set(ByVal value As Int64)
            _FkPlantMutasion = value
        End Set
    End Property
    Public Property PlantMutasion As String
        Get
            PlantMutasion = _PlantMutasion
        End Get
        Set(ByVal value As String)
            _PlantMutasion = value
        End Set
    End Property
    Public Property PositionShift As Int64
        Get
            PositionShift = _PositionApplication
        End Get
        Set(ByVal value As Int64)
            _PositionApplication = value
        End Set
    End Property
    Public Property DepartmentApplication As String
        Get
            DepartmentApplication = _DepartmentApplication
        End Get
        Set(ByVal value As String)
            _DepartmentApplication = value
        End Set
    End Property
    Public Property PositionApp As String
        Get
            PositionApp = _PositionApp
        End Get
        Set(ByVal value As String)
            _PositionApp = value
        End Set
    End Property
    Public Property DateApplication As DateTime
        Get
            DateApplication = _DateApplication
        End Get
        Set(ByVal value As DateTime)
            _DateApplication = value
        End Set
    End Property

    'Public Property ShiftEndTime As DateTime
    '    Get
    '        ShiftEndTime = _ShiftEndDate
    '    End Get
    '    Set(ByVal value As DateTime)
    '        _ShiftEndDate = value
    '    End Set
    'End Property

    Public Property DescriptionApplication As String
        Get
            DescriptionApplication = _DescriptionApplication
        End Get
        Set(ByVal value As String)
            _DescriptionApplication = value
        End Set
    End Property
    Public Property FkPICByEditorMutasion() As Int64
        Get
            FkPICByEditorMutasion = _FkPICByEditorMutasion
        End Get
        Set(ByVal value As Int64)
            _FkPICByEditorMutasion = value
        End Set
    End Property
    Public Property EditorPositionMutasion As Int64
        Get
            EditorPositionMutasion = _EditorPositionMutasion
        End Get
        Set(ByVal value As Int64)
            _EditorPositionMutasion = value
        End Set
    End Property
    Public Property PICByApplication As Int64
        Get
            PICByApplication = _PICByApplication
        End Get
        Set(ByVal value As Int64)
            _PICByApplication = value
        End Set
    End Property

    Public Property PICDateApplication As DateTime
        Get
            PICDateApplication = _PICDateApplication
        End Get
        Set(ByVal value As DateTime)
            _PICDateApplication = value
        End Set
    End Property

    Public Property Tittle As String
        Get
            Tittle = _Tittle
        End Get
        Set(ByVal value As String)
            _Tittle = value
        End Set
    End Property
    Public Property Tittle1 As String
        Get
            Tittle1 = _Tittle1
        End Get
        Set(ByVal value As String)
            _Tittle1 = value
        End Set
    End Property

    Public Property PageApplication As String
        Get
            PageApplication = _PageApplication
        End Get
        Set(ByVal value As String)
            _PageApplication = value
        End Set
    End Property
    'Public Property TotalPlanHourofOvertime() As Int64
    '    Get
    '        TotalPlanHourofOvertime = _TotalPlanHourofOvertime
    '    End Get
    '    Set(ByVal value As Int64)
    '        _TotalPlanHourofOvertime = value
    '    End Set
    'End Property

    Public Property SearchTermApplication As String
        Get
            SearchTermApplication = _SearchTermApplication
        End Get
        Set(ByVal value As String)
            _SearchTermApplication = value
        End Set
    End Property

    Public Property CurrentPageApplication As Integer
        Get
            CurrentPageApplication = _CurrentPageApplication
        End Get
        Set(ByVal value As Integer)
            _CurrentPageApplication = value
        End Set
    End Property

    Public ReadOnly Property ResultApplication As Integer
        Get
            ResultApplication = _ResultApplication
        End Get
    End Property
    Public ReadOnly Property ResultApplication1 As String
        Get
            ResultApplication1 = _ResultApplication1
        End Get
    End Property

    Public Property OrderTermApplication As String
        Get
            OrderTermApplication = _OrderTermApplication
        End Get
        Set(ByVal value As String)
            _OrderTermApplication = value
        End Set
    End Property

    Public Property strSearch1Application As String
        Get
            strSearch1Application = _strSearch1Application
        End Get
        Set(ByVal value As String)
            _strSearch1Application = value
        End Set
    End Property
    Public Property strSearch2Application As String
        Get
            strSearch2Application = _strSearch2Application
        End Get
        Set(ByVal value As String)
            _strSearch2Application = value
        End Set
    End Property
    Public Property strSearch3Application As String
        Get
            strSearch3Application = _strSearch3Application
        End Get
        Set(ByVal value As String)
            _strSearch3Application = value
        End Set
    End Property
    Public Property strSearch4Application As String
        Get
            strSearch4Application = _strSearch4Application
        End Get
        Set(ByVal value As String)
            _strSearch4Application = value
        End Set
    End Property
    Public Property strSearch5Application As String
        Get
            strSearch5Application = _strSearch5Application
        End Get
        Set(ByVal value As String)
            _strSearch5Application = value
        End Set
    End Property
    'Shift
    Public Property PKShift As Int64
        Get
            PKShift = _PKShift
        End Get
        Set(ByVal value As Int64)
            _PKShift = value
        End Set
    End Property

    Public Property ShiftType As String
        Get
            ShiftType = _ShiftType
        End Get
        Set(ByVal value As String)
            _ShiftType = value
        End Set
    End Property

    Public Property ShiftCode As String
        Get
            ShiftCode = _ShiftCode
        End Get
        Set(ByVal value As String)
            _ShiftCode = value
        End Set
    End Property
    Public Property FkCreatorUserShift As Int64
        Get
            FkCreatorUserShift = _FkCreatorUserShift
        End Get
        Set(ByVal value As Int64)
            _FkCreatorUserShift = value
        End Set
    End Property
    'Public Property NIK As String
    '    Get
    '        NIK = _NIK
    '    End Get
    '    Set(ByVal value As String)
    '        _NIK = value
    '    End Set
    'End Property
    'Public Property NameEmployee As String
    '    Get
    '        NameEmployee = _NameShift
    '    End Get
    '    Set(ByVal value As String)
    '        _NameShift = value
    '    End Set
    'End Property
    'Public Property Department As String
    '    Get
    '        Department = _Department
    '    End Get
    '    Set(ByVal value As String)
    '        _Department = value
    '    End Set
    'End Property
    'Public Property PositionShift As String
    '    Get
    '        PositionShift = _PositionShift
    '    End Get
    '    Set(ByVal value As String)
    '        _PositionShift = value
    '    End Set
    'End Property
    Public Property ShiftStartTime As String
        Get
            ShiftStartTime = _ShiftStartDate
        End Get
        Set(ByVal value As String)
            _ShiftStartDate = value
        End Set
    End Property
    Public Property ShiftStart As TimeSpan
        Get
            ShiftStart = _ShiftStart
        End Get
        Set(ByVal value As TimeSpan)
            _ShiftStart = value
        End Set
    End Property

    Public Property ShiftEndTime As String
        Get
            ShiftEndTime = _ShiftEndDate
        End Get
        Set(ByVal value As String)
            _ShiftEndDate = value
        End Set
    End Property

    Public Property ShiftEnd As TimeSpan
        Get
            ShiftEnd = _ShiftEnd
        End Get
        Set(ByVal value As TimeSpan)
            _ShiftEnd = value
        End Set
    End Property

    Public Property DescriptionShift As String
        Get
            DescriptionShift = _DescriptionShift
        End Get
        Set(ByVal value As String)
            _DescriptionShift = value
        End Set
    End Property

    Public Property PICByShift As Int64
        Get
            PICByShift = _PICByShift
        End Get
        Set(ByVal value As Int64)
            _PICByShift = value
        End Set
    End Property

    Public Property PICDateShift As DateTime
        Get
            PICDateShift = _PICDateShift
        End Get
        Set(ByVal value As DateTime)
            _PICDateShift = value
        End Set
    End Property

    Public Property TypeShift As String
        Get
            TypeShift = _TypeShift
        End Get
        Set(ByVal value As String)
            _TypeShift = value
        End Set
    End Property

    Public Property PageShift As String
        Get
            PageShift = _PageShift
        End Get
        Set(ByVal value As String)
            _PageShift = value
        End Set
    End Property
    Public Property TotalPlanHourofOvertime() As Int64
        Get
            TotalPlanHourofOvertime = _TotalPlanHourofOvertime
        End Get
        Set(ByVal value As Int64)
            _TotalPlanHourofOvertime = value
        End Set
    End Property

    Public Property SearchTermShift As String
        Get
            SearchTermShift = _SearchTermShift
        End Get
        Set(ByVal value As String)
            _SearchTermShift = value
        End Set
    End Property

    Public Property CurrentPageShift As Integer
        Get
            CurrentPageShift = _CurrentPageShift
        End Get
        Set(ByVal value As Integer)
            _CurrentPageShift = value
        End Set
    End Property

    Public ReadOnly Property ResultShift As Integer
        Get
            ResultShift = _ResultShift
        End Get
    End Property
    Public ReadOnly Property ResultShift1 As String
        Get
            ResultShift1 = _ResultShift1
        End Get
    End Property

    Public Property OrderTermShift As String
        Get
            OrderTermShift = _OrderTermShift
        End Get
        Set(ByVal value As String)
            _OrderTermShift = value
        End Set
    End Property

    Public Property strSearch1Shift As String
        Get
            strSearch1Shift = _strSearch1Shift
        End Get
        Set(ByVal value As String)
            _strSearch1Shift = value
        End Set
    End Property
    Public Property strSearch2Shift As String
        Get
            strSearch2Shift = _strSearch2Shift
        End Get
        Set(ByVal value As String)
            _strSearch2Shift = value
        End Set
    End Property
    'employee
    Public Property PkEmployee As Int64
        Get
            PkEmployee = _PkEmployee
        End Get
        Set(ByVal value As Int64)
            _PkEmployee = value
        End Set
    End Property
    Public Property PicByEmployee As Int64
        Get
            PicByEmployee = _PICByEmployee
        End Get
        Set(ByVal value As Int64)
            _PICByEmployee = value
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
    Public Property AccountName() As String
        Get
            AccountName = _AccountName
        End Get
        Set(ByVal value As String)
            _AccountName = value
        End Set
    End Property
    Public Property BankName() As String
        Get
            BankName = _BankName
        End Get
        Set(ByVal value As String)
            _BankName = value
        End Set
    End Property
    Public Property Email() As String
        Get
            Email = _Email
        End Get
        Set(ByVal value As String)
            _Email = value
        End Set
    End Property
    Public Property MobilePhone() As String
        Get
            MobilePhone = _MobilePhone
        End Get
        Set(ByVal value As String)
            _MobilePhone = value
        End Set
    End Property
    Public Property Height() As Integer
        Get
            Height = _Height
        End Get
        Set(ByVal value As Integer)
            _Height = value
        End Set
    End Property
    Public Property Weight() As Integer
        Get
            Weight = _Weight
        End Get
        Set(ByVal value As Integer)
            _Weight = value
        End Set
    End Property
    Public Property DescriptionEmp() As String
        Get
            DescriptionEmp = _DescriptionEmp
        End Get
        Set(ByVal value As String)
            _DescriptionEmp = value
        End Set
    End Property
    Public Property TaxStatus() As String
        Get
            TaxStatus = _TaxStatus
        End Get
        Set(ByVal value As String)
            _TaxStatus = value
        End Set
    End Property
    Public Property Rotation() As Boolean
        Get
            Rotation = _Rotation
        End Get
        Set(ByVal value As Boolean)
            _Rotation = value
        End Set
    End Property
    Public Property EmpStatus() As Boolean
        Get
            EmpStatus = _EmpStatus
        End Get
        Set(ByVal value As Boolean)
            _EmpStatus = value
        End Set
    End Property
    Public Property EmpStatusResign() As Boolean
        Get
            EmpStatusResign = _EmpStatusResign
        End Get
        Set(ByVal value As Boolean)
            _EmpStatusResign = value
        End Set
    End Property
    Public Property EmpCashLoan() As Decimal
        Get
            EmpCashLoan = _EmpCashLoan
        End Get
        Set(ByVal value As Decimal)
            _EmpCashLoan = value
        End Set
    End Property
    Public Property EmpLabourUnion() As Boolean
        Get
            EmpLabourUnion = _EmpLabourUnion
        End Get
        Set(ByVal value As Boolean)
            _EmpLabourUnion = value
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

    Public Property Fk_Shift() As Int64
        Get
            Fk_Shift = _Fk_Shift
        End Get
        Set(ByVal value As Int64)
            _Fk_Shift = value
        End Set
    End Property

    Public Property PositionName() As String
        Get
            PositionName = _PositionName
        End Get
        Set(ByVal value As String)
            _PositionName = value
        End Set
    End Property
    Public Property ApprovalStatus() As String
        Get
            ApprovalStatus = _ApprovalStatus
        End Get
        Set(ByVal value As String)
            _ApprovalStatus = value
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

    Public Property Code() As String
        Get
            Code = _Code
        End Get
        Set(ByVal value As String)
            _Code = value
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
    Public Property Fk_MsCOAEmployee() As Int64
        Get
            Fk_MsCOAEmployee = _Fk_MsCOAEmployee
        End Get
        Set(ByVal value As Int64)
            _Fk_MsCOAEmployee = value
        End Set
    End Property
    Public Property COACodeEmployee() As String
        Get
            COACodeEmployee = _COACodeEmployee
        End Get
        Set(ByVal value As String)
            _COACodeEmployee = value
        End Set
    End Property
    Public Property COANameEmployee() As String
        Get
            COANameEmployee = _COANameEmployee
        End Get
        Set(ByVal value As String)
            _COANameEmployee = value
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

    Public Property FKDepartment() As Int64
        Get
            FKDepartment = _FKDepartment
        End Get
        Set(ByVal value As Int64)
            _FKDepartment = value
        End Set
    End Property

    Public Property FkTeam() As Int64
        Get
            FkTeam = _FkTeam
        End Get
        Set(ByVal value As Int64)
            _FkTeam = value
        End Set
    End Property

    Public Property Level() As Integer
        Get
            Level = _Level
        End Get
        Set(ByVal value As Integer)
            _Level = value
        End Set
    End Property

    Public Property Grade() As Integer
        Get
            Grade = _Grade
        End Get
        Set(ByVal value As Integer)
            _Grade = value
        End Set
    End Property

    Public Property FkSupervisor() As Int64
        Get
            FkSupervisor = _FkSupervisor
        End Get
        Set(ByVal value As Int64)
            _FkSupervisor = value
        End Set
    End Property
    Public Property FkManager() As Int64
        Get
            FkManager = _FkManager
        End Get
        Set(ByVal value As Int64)
            _FkManager = value
        End Set
    End Property

    Public Property LocationArea() As Int64
        Get
            LocationArea = _LocationArea
        End Get
        Set(ByVal value As Int64)
            _LocationArea = value
        End Set
    End Property
    Public Property Location() As String
        Get
            Location = _Location
        End Get
        Set(ByVal value As String)
            _Location = value
        End Set
    End Property

    Public Property DateStart() As Date
        Get
            DateStart = _DateStart
        End Get
        Set(ByVal value As Date)
            _DateStart = value
        End Set
    End Property

    Public Property BirthPlace() As String
        Get
            BirthPlace = _BirthPlace
        End Get
        Set(ByVal value As String)
            _BirthPlace = value
        End Set
    End Property

    Public Property BirthDate() As Date
        Get
            BirthDate = _BirthDate
        End Get
        Set(ByVal value As Date)
            _BirthDate = value
        End Set
    End Property

    Public Property Status() As String
        Get
            Status = _Status
        End Get
        Set(ByVal value As String)
            _Status = value
        End Set
    End Property

    Public Property Gender() As Boolean
        Get
            Gender = _Gender
        End Get
        Set(ByVal value As Boolean)
            _Gender = value
        End Set
    End Property

    Public Property Religion() As String
        Get
            Religion = _Religion
        End Get
        Set(ByVal value As String)
            _Religion = value
        End Set
    End Property

    Public Property Nationality() As Boolean
        Get
            Nationality = _Nationality
        End Get
        Set(ByVal value As Boolean)
            _Nationality = value
        End Set
    End Property

    Public Property AddressKTP() As String
        Get
            AddressKTP = _AddressKTP
        End Get
        Set(ByVal value As String)
            _AddressKTP = value
        End Set
    End Property

    Public Property Address() As String
        Get
            Address = _Address
        End Get
        Set(ByVal value As String)
            _Address = value
        End Set
    End Property

    Public Property KTPNo() As String
        Get
            KTPNo = _KTPNo
        End Get
        Set(ByVal value As String)
            _KTPNo = value
        End Set
    End Property

    Public Property SIMNo() As String
        Get
            SIMNo = _SIMNo
        End Get
        Set(ByVal value As String)
            _SIMNo = value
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

    Public Property JamsostekNo() As String
        Get
            JamsostekNo = _JamsostekNo
        End Get
        Set(ByVal value As String)
            _JamsostekNo = value
        End Set
    End Property

    Public Property BPJSNo() As String
        Get
            BPJSNo = _BPJSNo
        End Get
        Set(ByVal value As String)
            _BPJSNo = value
        End Set
    End Property

    Public Property AccountNo() As String
        Get
            AccountNo = _AccountNo
        End Get
        Set(ByVal value As String)
            _AccountNo = value
        End Set
    End Property

    Public Property Phone() As String
        Get
            Phone = _Phone
        End Get
        Set(ByVal value As String)
            _Phone = value
        End Set
    End Property

    Public Property HouseStatus() As String
        Get
            HouseStatus = _HouseStatus
        End Get
        Set(ByVal value As String)
            _HouseStatus = value
        End Set
    End Property

    Public Property WorkDescription() As String
        Get
            WorkDescription = _WorkDescription
        End Get
        Set(ByVal value As String)
            _WorkDescription = value
        End Set
    End Property

    Public Property Hobby() As String
        Get
            Hobby = _Hobby
        End Get
        Set(ByVal value As String)
            _Hobby = value
        End Set
    End Property

    Public Property MaritalStatus() As String
        Get
            MaritalStatus = _MaritalStatus
        End Get
        Set(ByVal value As String)
            _MaritalStatus = value
        End Set
    End Property

    Public Property Photo() As DataTable
        Get
            Photo = _Photo
        End Get
        Set(ByVal value As DataTable)
            _Photo = value
        End Set
    End Property

    Public Property OrgStructure() As DataTable
        Get
            OrgStructure = _OrgStructure
        End Get
        Set(ByVal value As DataTable)
            _OrgStructure = value
        End Set
    End Property

    Public Property SearchCount() As Integer
        Get
            SearchCount = _SearchCount
        End Get
        Set(ByVal value As Integer)
            _SearchCount = value
        End Set
    End Property

    Public Property dtCourse() As DataTable
        Get
            dtCourse = _dtCourse
        End Get
        Set(ByVal value As DataTable)
            _dtCourse = value
        End Set
    End Property

    Public Property dtEducation() As DataTable
        Get
            dtEducation = _dtEducation
        End Get
        Set(ByVal value As DataTable)
            _dtEducation = value
        End Set
    End Property

    Public Property dtEmergency() As DataTable
        Get
            dtEmergency = _dtEmergency
        End Get
        Set(ByVal value As DataTable)
            _dtEmergency = value
        End Set
    End Property

    Public Property dtExperience() As DataTable
        Get
            dtExperience = _dtExperience
        End Get
        Set(ByVal value As DataTable)
            _dtExperience = value
        End Set
    End Property

    Public Property dtFamily() As DataTable
        Get
            dtFamily = _dtFamily
        End Get
        Set(ByVal value As DataTable)
            _dtFamily = value
        End Set
    End Property

    Public Property dtLanguage() As DataTable
        Get
            dtLanguage = _dtLanguage
        End Get
        Set(ByVal value As DataTable)
            _dtLanguage = value
        End Set
    End Property

    Public Property dtMarried() As DataTable
        Get
            dtMarried = _dtMarried
        End Get
        Set(ByVal value As DataTable)
            _dtMarried = value
        End Set
    End Property

    Public Property dtOrganization() As DataTable
        Get
            dtOrganization = _dtOrganization
        End Get
        Set(ByVal value As DataTable)
            _dtOrganization = value
        End Set
    End Property

    Public Property dtDescription() As DataTable
        Get
            dtDescription = _dtDescription
        End Get
        Set(ByVal value As DataTable)
            _dtDescription = value
        End Set
    End Property


    Public Property dtRecord() As DataTable
        Get
            dtRecord = _dtRecord
        End Get
        Set(ByVal value As DataTable)
            _dtRecord = value
        End Set
    End Property
    Public Property dtWarningEmp() As DataTable
        Get
            dtWarningEmp = _dtWarningEmp
        End Get
        Set(ByVal value As DataTable)
            _dtWarningEmp = value
        End Set
    End Property

    Public Property dtMutation() As DataTable
        Get
            dtMutation = _dtMutation
        End Get
        Set(ByVal value As DataTable)
            _dtMutation = value
        End Set
    End Property
    Public Property dtWorkingDays() As DataTable
        Get
            dtWorkingDays = _dtWorkingDays
        End Get
        Set(ByVal value As DataTable)
            _dtWorkingDays = value
        End Set
    End Property
    Public Property DateOfBaptism() As DateTime
        Get
            DateOfBaptism = _DateOfBaptism
        End Get
        Set(ByVal value As DateTime)
            _DateOfBaptism = value
        End Set
    End Property

    Public Property BloodType() As String
        Get
            BloodType = _BloodType
        End Get
        Set(ByVal value As String)
            _BloodType = value
        End Set
    End Property

    Public Property PasporNo() As String
        Get
            PasporNo = _PasporNo
        End Get
        Set(ByVal value As String)
            _PasporNo = value
        End Set
    End Property

    Public Property FkMsRoleID() As Integer
        Get
            FkMsRoleID = _FkMsRoleID
        End Get
        Set(ByVal value As Integer)
            _FkMsRoleID = value
        End Set
    End Property

    Public Property EmpMaritalStatusDate() As DateTime
        Get
            EmpMaritalStatusDate = _EmpMaritalStatusDate
        End Get
        Set(ByVal value As DateTime)
            _EmpMaritalStatusDate = value
        End Set
    End Property

    Public Property EmpOrganizationType() As String
        Get
            EmpOrganizationType = _EmpOrganizationType
        End Get
        Set(ByVal value As String)
            _EmpOrganizationType = value
        End Set
    End Property

    Public Property FkMsBranchID() As Integer
        Get
            FkMsBranchID = _FkMsBranchID
        End Get
        Set(ByVal value As Integer)
            _FkMsBranchID = value
        End Set
    End Property

    Public Property IsLeader() As Boolean
        Get
            IsLeader = _IsLeader
        End Get
        Set(ByVal value As Boolean)
            _IsLeader = value
        End Set
    End Property
    Public Property SupervisorCode() As String
        Get
            SupervisorCode = _SupervisorCode
        End Get
        Set(ByVal value As String)
            _SupervisorCode = value
        End Set
    End Property
    Public Property ManagerCode() As String
        Get
            ManagerCode = _ManagerCode
        End Get
        Set(ByVal value As String)
            _ManagerCode = value
        End Set
    End Property
    Public Property SupervisorName() As String
        Get
            SupervisorName = _SupervisorName
        End Get
        Set(ByVal value As String)
            _SupervisorName = value
        End Set
    End Property
    Public Property ManagerName() As String
        Get
            ManagerName = _ManagerName
        End Get
        Set(ByVal value As String)
            _ManagerName = value
        End Set
    End Property
    Public Property Fk_CreatorUserEmployee() As Int64
        Get
            Fk_CreatorUserEmployee = _Fk_CreatorUserEmployee
        End Get
        Set(ByVal value As Int64)
            _Fk_CreatorUserEmployee = value
        End Set
    End Property
    Public Property Fk_CreatorUserWarning() As Int64
        Get
            Fk_CreatorUserWarning = _Fk_CreatorUserWarning
        End Get
        Set(ByVal value As Int64)
            _Fk_CreatorUserWarning = value
        End Set
    End Property
    Public ReadOnly Property ResultEmployeeAuto() As String
        Get
            ResultEmployeeAuto = _ResultEmployeeAuto
        End Get
    End Property
    Public ReadOnly Property ResultWarningAuto() As String
        Get
            ResultWarningAuto = _ResultWarningAuto
        End Get
    End Property

    'Holiday

    Public Property HolidayCode() As String
        Get
            HolidayCode = _HolidayCode
        End Get
        Set(ByVal value As String)
            _HolidayCode = value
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


    Public Property HolidayName() As String
        Get
            HolidayName = _HolidayName
        End Get
        Set(ByVal value As String)
            _HolidayName = value
        End Set
    End Property

    Public Property DescriptionHoliday() As String
        Get
            DescriptionHoliday = _DescriptionHoliday
        End Get
        Set(ByVal value As String)
            _DescriptionHoliday = value
        End Set
    End Property

    Public Property HolidayDate() As DateTime
        Get
            HolidayDate = _HolidayDate
        End Get
        Set(ByVal value As DateTime)
            _HolidayDate = value
        End Set
    End Property

    Public Property IsPublicHoliday() As Boolean
        Get
            IsPublicHoliday = _IsPublicHoliday
        End Get
        Set(ByVal value As Boolean)
            _IsPublicHoliday = value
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

    Public Property Pk() As Int64
        Get
            Pk = _Pk
        End Get
        Set(ByVal value As Int64)
            _Pk = value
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
    Public Property dtApplication() As DataTable
        Get
            dtApplication = _dtApplication
        End Get
        Set(ByVal value As DataTable)
            _dtApplication = value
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

    'Salary

    Public Property ResultSalary As Integer
        Get
            ResultSalary = _ResultSalary
        End Get
        Set(ByVal value As Integer)
            _ResultSalary = value
        End Set
    End Property

    Public Property strSearch1Salary As String
        Get
            strSearch1Salary = _strSearch1Salary
        End Get
        Set(ByVal value As String)
            _strSearch1Salary = value
        End Set
    End Property
    Public Property strSearch2Salary As String
        Get
            strSearch2Salary = _strSearch2Salary
        End Get
        Set(ByVal value As String)
            _strSearch2Salary = value
        End Set
    End Property

    Public Property strSearch3Salary As String
        Get
            strSearch3Salary = _strSearch3Salary
        End Get
        Set(ByVal value As String)
            _strSearch3Salary = value
        End Set
    End Property
    Public Property strSearch4Salary As String
        Get
            strSearch4Salary = _strSearch4Salary
        End Get
        Set(ByVal value As String)
            _strSearch4Salary = value
        End Set
    End Property
    Public Property strSearch5Salary As String
        Get
            strSearch5Salary = _strSearch5Salary
        End Get
        Set(ByVal value As String)
            _strSearch5Salary = value
        End Set
    End Property
    Public Property strSearch6Salary As String
        Get
            strSearch6Salary = _strSearch6Salary
        End Get
        Set(ByVal value As String)
            _strSearch6Salary = value
        End Set
    End Property
    Public Property strSearch7Salary As String
        Get
            strSearch7Salary = _strSearch7Salary
        End Get
        Set(ByVal value As String)
            _strSearch7Salary = value
        End Set
    End Property
    Public Property CurrentPageSalary As Integer
        Get
            CurrentPageSalary = _CurrentPageSalary
        End Get
        Set(ByVal value As Integer)
            _CurrentPageSalary = value
        End Set
    End Property

    Public Property SearchTermSalary As String
        Get
            SearchTermSalary = _SearchTermSalary
        End Get
        Set(ByVal value As String)
            _SearchTermSalary = value
        End Set
    End Property

    Public Property OrderTermSalary As String
        Get
            OrderTermSalary = _OrderTermSalary
        End Get
        Set(ByVal value As String)
            _OrderTermSalary = value
        End Set
    End Property

    Public Property PICBySalary As Int64
        Get
            PICBySalary = _PicBySalary
        End Get
        Set(ByVal value As Int64)
            _PicBySalary = value
        End Set
    End Property

    Public Property PkSalary As Int64
        Get
            PkSalary = _PkSalary
        End Get
        Set(ByVal value As Int64)
            _PkSalary = value
        End Set
    End Property

    Public Property SalaryCode As String
        Get
            SalaryCode = _SalaryCode
        End Get
        Set(ByVal value As String)
            _SalaryCode = value
        End Set
    End Property
    Public Property DateSalary As Date
        Get
            DateSalary = _DateSalary
        End Get
        Set(ByVal value As Date)
            _DateSalary = value
        End Set
    End Property
    Public Property BasicSalary As String
        Get
            BasicSalary = _BasicSalary
        End Get
        Set(ByVal value As String)
            _BasicSalary = value
        End Set
    End Property
    Public Property SalaryDescription As String
        Get
            SalaryDescription = _SalaryDescription
        End Get
        Set(ByVal value As String)
            _SalaryDescription = value
        End Set
    End Property
    Public Property TypeSalary As String
        Get
            TypeSalary = _TypeSalary
        End Get
        Set(ByVal value As String)
            _TypeSalary = value
        End Set
    End Property
    Public Property PicDateSalary As Date
        Get
            PicDateSalary = _PICDateSalary
        End Get
        Set(ByVal value As Date)
            _PICDateSalary = value
        End Set
    End Property
    Public Property PageSalary() As String
        Get
            PageSalary = _PageSalary
        End Get
        Set(ByVal value As String)
            _PageSalary = value
        End Set
    End Property
    Public Property DescriptionSalary As String
        Get
            DescriptionSalary = _DescriptionSalary
        End Get
        Set(ByVal value As String)
            _DescriptionSalary = value
        End Set
    End Property
    Public Property ContractAllowance As String
        Get
            ContractAllowance = _ContractAllowance
        End Get
        Set(ByVal value As String)
            _ContractAllowance = value
        End Set
    End Property
    Public Property MealAllowanceSalary As String
        Get
            MealAllowanceSalary = _MealAllowanceSalary
        End Get
        Set(ByVal value As String)
            _MealAllowanceSalary = value
        End Set
    End Property
    Public Property EmploymentAllowance As String
        Get
            EmploymentAllowance = _EmploymentAllowance
        End Get
        Set(ByVal value As String)
            _EmploymentAllowance = value
        End Set
    End Property
    Public Property PositionAllowanceSalary As String
        Get
            PositionAllowanceSalary = _PositionAllowanceSalary
        End Get
        Set(ByVal value As String)
            _PositionAllowanceSalary = value
        End Set
    End Property
    Public Property PremiAllowance As String
        Get
            PremiAllowance = _PremiAllowance
        End Get
        Set(ByVal value As String)
            _PremiAllowance = value
        End Set
    End Property
    Public Property OvertimeHour1 As Integer
        Get
            OvertimeHour1 = _OvertimeHour1
        End Get
        Set(ByVal value As Integer)
            _OvertimeHour1 = value
        End Set
    End Property
    Public Property OvertimeHour2 As Integer
        Get
            OvertimeHour2 = _OvertimeHour2
        End Get
        Set(ByVal value As Integer)
            _OvertimeHour2 = value
        End Set
    End Property
    Public Property OvertimeHour3 As Integer
        Get
            OvertimeHour3 = _OvertimeHour3
        End Get
        Set(ByVal value As Integer)
            _OvertimeHour3 = value
        End Set
    End Property
    Public Property OvertimeAllowance1 As Decimal
        Get
            OvertimeAllowance1 = _OvertimeAllowance1
        End Get
        Set(ByVal value As Decimal)
            _OvertimeAllowance1 = value
        End Set
    End Property
    Public Property OvertimeAllowance2 As Decimal
        Get
            OvertimeAllowance2 = _OvertimeAllowance2
        End Get
        Set(ByVal value As Decimal)
            _OvertimeAllowance2 = value
        End Set
    End Property
    Public Property OvertimeAllowance3 As Decimal
        Get
            OvertimeAllowance3 = _OvertimeAllowance3
        End Get
        Set(ByVal value As Decimal)
            _OvertimeAllowance3 = value
        End Set
    End Property
    Public Property THROnly As Boolean
        Get
            THROnly = _THROnly
        End Get
        Set(ByVal value As Boolean)
            _THROnly = value
        End Set
    End Property
    Public Property THRAllowance As String
        Get
            THRAllowance = _THRAllowance
        End Get
        Set(ByVal value As String)
            _THRAllowance = value
        End Set
    End Property
    Public Property OthersAllowance As String
        Get
            OthersAllowance = _OthersAloowance
        End Get
        Set(ByVal value As String)
            _OthersAloowance = value
        End Set
    End Property
    Public Property COSAllowance As String
        Get
            COSAllowance = _COSAllowance
        End Get
        Set(ByVal value As String)
            _COSAllowance = value
        End Set
    End Property
    Public Property JamsostekAllowance As String
        Get
            JamsostekAllowance = _JamsostekAllowance
        End Get
        Set(ByVal value As String)
            _JamsostekAllowance = value
        End Set
    End Property
    Public Property CooperativeAllowance As String
        Get
            CooperativeAllowance = _CooperativeAllowance
        End Get
        Set(ByVal value As String)
            _CooperativeAllowance = value
        End Set
    End Property
    Public Property TotalSalary As String
        Get
            TotalSalary = _TotalSalary
        End Get
        Set(ByVal value As String)
            _TotalSalary = value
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

    Public Property dtSalary() As DataTable
        Get
            dtSalary = _dtSalary
        End Get
        Set(ByVal value As DataTable)
            _dtSalary = value
        End Set
    End Property
    Public Property dtDetailSalary() As DataTable
        Get
            dtDetailSalary = _dtDetailSalary
        End Get
        Set(ByVal value As DataTable)
            _dtDetailSalary = value
        End Set
    End Property
    Public Property dtOvertime() As DataTable
        Get
            dtOvertime = _dtOvertime
        End Get
        Set(ByVal value As DataTable)
            _dtOvertime = value
        End Set
    End Property
    Public Property FkEmployee As Int64
        Get
            FkEmployee = _FkEmployee
        End Get
        Set(ByVal value As Int64)
            _FkEmployee = value
        End Set

    End Property

    Public Property CreatorName As String
        Get
            CreatorName = _CreatorName
        End Get
        Set(ByVal value As String)
            _CreatorName = value
        End Set

    End Property
    Public Property EmployeeCodeSalary As String
        Get
            EmployeeCodeSalary = _EmployeeCodeSalary
        End Get
        Set(ByVal value As String)
            _EmployeeCodeSalary = value
        End Set

    End Property
    Public Property EmployeeNameSalary As String
        Get
            EmployeeNameSalary = _EmployeeNameSalary
        End Get
        Set(ByVal value As String)
            _EmployeeNameSalary = value
        End Set

    End Property
    Public Property ShiftEmployee As String
        Get
            ShiftEmployee = _ShiftEmployee
        End Get
        Set(ByVal value As String)
            _ShiftEmployee = value
        End Set

    End Property
    Public Property BranchEmployee As String
        Get
            BranchEmployee = _BranchEmployee
        End Get
        Set(ByVal value As String)
            _BranchEmployee = value
        End Set

    End Property
    Public Property DepartmentEmployee As String
        Get
            DepartmentEmployee = _DepartmentEmployee
        End Get
        Set(ByVal value As String)
            _DepartmentEmployee = value
        End Set

    End Property
    Public Property PositionEmployee As String
        Get
            PositionEmployee = _PositionEmployee
        End Get
        Set(ByVal value As String)
            _PositionEmployee = value
        End Set

    End Property
    Public Property ValueContract As Decimal
        Get
            ValueContract = _ValueContract
        End Get
        Set(ByVal value As Decimal)
            _ValueContract = value
        End Set

    End Property
    Public Property ValueMeal As Decimal
        Get
            ValueMeal = _ValueMeal
        End Get
        Set(ByVal value As Decimal)
            _ValueMeal = value
        End Set

    End Property
    Public Property ValueEmployment As Decimal
        Get
            ValueEmployment = _ValueEmployment
        End Get
        Set(ByVal value As Decimal)
            _ValueEmployment = value
        End Set

    End Property
    Public Property ValuePosition As Decimal
        Get
            ValuePosition = _ValuePosition
        End Get
        Set(ByVal value As Decimal)
            _ValuePosition = value
        End Set

    End Property
    Public Property ValueOther As Decimal
        Get
            ValueOther = _ValueOther
        End Get
        Set(ByVal value As Decimal)
            _ValueOther = value
        End Set

    End Property
    Public Property ValuePremi As Decimal
        Get
            ValuePremi = _ValuePremi
        End Get
        Set(ByVal value As Decimal)
            _ValuePremi = value
        End Set

    End Property
    Public Property Fk_CreatorUserSalary As Decimal
        Get
            Fk_CreatorUserSalary = _Fk_CreatorUserSalary
        End Get
        Set(ByVal value As Decimal)
            _Fk_CreatorUserSalary = value
        End Set

    End Property

    Public Property WorkingMonth As String
        Get
            WorkingMonth = _WorkingMonth
        End Get
        Set(ByVal value As String)
            _WorkingMonth = value
        End Set

    End Property
    Public Property Fk_Employee As String
        Get
            Fk_Employee = _Fk_Employee
        End Get
        Set(ByVal value As String)
            _Fk_Employee = value
        End Set

    End Property
    Public Property DateWork1 As Integer
        Get
            DateWork1 = _DateWork1
        End Get
        Set(ByVal value As Integer)
            _DateWork1 = value
        End Set

    End Property
    Public Property DateWork2 As Integer
        Get
            DateWork2 = _DateWork2
        End Get
        Set(ByVal value As Integer)
            _DateWork2 = value
        End Set

    End Property
    Public Property DateWork3 As Integer
        Get
            DateWork3 = _DateWork3
        End Get
        Set(ByVal value As Integer)
            _DateWork3 = value
        End Set

    End Property
    Public Property DateWork4 As Integer
        Get
            DateWork4 = _DateWork4
        End Get
        Set(ByVal value As Integer)
            _DateWork4 = value
        End Set

    End Property
    Public Property DateWork5 As Integer
        Get
            DateWork5 = _DateWork5
        End Get
        Set(ByVal value As Integer)
            _DateWork5 = value
        End Set

    End Property
    Public Property DateWork6 As Integer
        Get
            DateWork6 = _DateWork6
        End Get
        Set(ByVal value As Integer)
            _DateWork6 = value
        End Set

    End Property
    Public Property DateWork7 As Integer
        Get
            DateWork7 = _DateWork7
        End Get
        Set(ByVal value As Integer)
            _DateWork7 = value
        End Set

    End Property
    Public Property DateWork8 As Integer
        Get
            DateWork8 = _DateWork8
        End Get
        Set(ByVal value As Integer)
            _DateWork8 = value
        End Set

    End Property
    Public Property DateWork9 As Integer
        Get
            DateWork9 = _DateWork9
        End Get
        Set(ByVal value As Integer)
            _DateWork9 = value
        End Set

    End Property
    Public Property DateWork10 As Integer
        Get
            DateWork10 = _DateWork10
        End Get
        Set(ByVal value As Integer)
            _DateWork10 = value
        End Set

    End Property
    Public Property DateWork11 As Integer
        Get
            DateWork11 = _DateWork11
        End Get
        Set(ByVal value As Integer)
            _DateWork11 = value
        End Set

    End Property
    Public Property DateWork12 As Integer
        Get
            DateWork12 = _DateWork12
        End Get
        Set(ByVal value As Integer)
            _DateWork12 = value
        End Set

    End Property
    Public Property DateWork13 As Integer
        Get
            DateWork13 = _DateWork13
        End Get
        Set(ByVal value As Integer)
            _DateWork13 = value
        End Set

    End Property
    Public Property DateWork14 As Integer
        Get
            DateWork14 = _DateWork14
        End Get
        Set(ByVal value As Integer)
            _DateWork14 = value
        End Set

    End Property
    Public Property DateWork15 As Integer
        Get
            DateWork15 = _DateWork15
        End Get
        Set(ByVal value As Integer)
            _DateWork15 = value
        End Set

    End Property
    Public Property DateWork16 As Integer
        Get
            DateWork16 = _DateWork16
        End Get
        Set(ByVal value As Integer)
            _DateWork16 = value
        End Set

    End Property
    Public Property DateWork17 As Integer
        Get
            DateWork17 = _DateWork17
        End Get
        Set(ByVal value As Integer)
            _DateWork17 = value
        End Set

    End Property
    Public Property DateWork18 As Integer
        Get
            DateWork18 = _DateWork18
        End Get
        Set(ByVal value As Integer)
            _DateWork18 = value
        End Set

    End Property
    Public Property DateWork19 As Integer
        Get
            DateWork19 = _DateWork19
        End Get
        Set(ByVal value As Integer)
            _DateWork19 = value
        End Set

    End Property
    Public Property DateWork20 As Integer
        Get
            DateWork20 = _DateWork20
        End Get
        Set(ByVal value As Integer)
            _DateWork20 = value
        End Set

    End Property
    Public Property DateWork21 As Integer
        Get
            DateWork21 = _DateWork21
        End Get
        Set(ByVal value As Integer)
            _DateWork21 = value
        End Set

    End Property
    Public Property DateWork22 As Integer
        Get
            DateWork22 = _DateWork22
        End Get
        Set(ByVal value As Integer)
            _DateWork22 = value
        End Set

    End Property
    Public Property DateWork23 As Integer
        Get
            DateWork23 = _DateWork23
        End Get
        Set(ByVal value As Integer)
            _DateWork23 = value
        End Set

    End Property
    Public Property DateWork24 As Integer
        Get
            DateWork24 = _DateWork24
        End Get
        Set(ByVal value As Integer)
            _DateWork24 = value
        End Set

    End Property
    Public Property DateWork25 As Integer
        Get
            DateWork25 = _DateWork25
        End Get
        Set(ByVal value As Integer)
            _DateWork25 = value
        End Set

    End Property
    Public Property DateWork26 As Integer
        Get
            DateWork26 = _DateWork26
        End Get
        Set(ByVal value As Integer)
            _DateWork26 = value
        End Set

    End Property
    Public Property DateWork27 As Integer
        Get
            DateWork27 = _DateWork27
        End Get
        Set(ByVal value As Integer)
            _DateWork27 = value
        End Set

    End Property
    Public Property DateWork28 As Integer
        Get
            DateWork28 = _DateWork28
        End Get
        Set(ByVal value As Integer)
            _DateWork28 = value
        End Set

    End Property
    Public Property DateWork29 As Integer
        Get
            DateWork29 = _DateWork29
        End Get
        Set(ByVal value As Integer)
            _DateWork29 = value
        End Set

    End Property
    Public Property DateWork30 As Integer
        Get
            DateWork30 = _DateWork30
        End Get
        Set(ByVal value As Integer)
            _DateWork30 = value
        End Set

    End Property
    Public Property DateWork31 As Integer
        Get
            DateWork31 = _DateWork31
        End Get
        Set(ByVal value As Integer)
            _DateWork31 = value
        End Set

    End Property
    Public ReadOnly Property ResultSalaryAuto() As String
        Get
            ResultSalaryAuto = _ResultSalaryAuto
        End Get
    End Property
#End Region

#Region "Retrieve"
    Public Function RetrieveOvertimeView(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermOvertime
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageOvertime
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermOvertime
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Overtime_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveWarningPopUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermOvertime
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageOvertime
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermOvertime
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "WarningPopUp_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveWarningPopUpSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1Overtime
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermOvertime
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageOvertime
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermOvertime
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Overtime_RetrieveBySearch @Code, @Date, @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveOvertimeViewSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1Overtime
            SqlCmd.Parameters.Add("@Date", SqlDbType.VarChar, 100).Value = _strSearch2RevOvertime

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermOvertime
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageOvertime
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermOvertime
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Overtime_RetrieveBySearch @Code, @Date, @SearchTerm, @CurrentPage, @OrderTerm"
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

    'Payroll Process'

    Public Function RetrievePayrollProcessSearchPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()

            SqlCmd.Parameters.Add("@PPCode", SqlDbType.VarChar, 50).Value = _strSearch1PayrollProcess


            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPayrollProcess
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePayrollProcess
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPayrollProcess
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "PayrollProcessPop_RetrieveBySearch @PPCode,@SearchTerm, @CurrentPage, @OrderTerm"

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

    Public Function RetrievePayrollProcessPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPayrollProcess
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePayrollProcess
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPayrollProcess
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PayrollProcessPop_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function CheckPayrollProcessInsert(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SalaryOrThr", SqlDbType.VarChar, 20).Value = _Process
            SqlCmd.Parameters.Add("@Batch", SqlDbType.VarChar, 20).Value = _ProcessBatch

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PayrollProcess_Check @SalaryOrThr,@Batch"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader


            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultPayrollProcess = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetreiveDate(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Process", SqlDbType.VarChar, 15).Value = _Process
            SqlCmd.Parameters.Add("@Batch", SqlDbType.VarChar, 2).Value = _ProcessBatch
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PayrollProcessDate_Retreive @Process, @Batch"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_PayrollProcess")) Then _PkPayrollProcess = SqlDr("Pk_PayrollProcess")
                If Not IsDBNull(SqlDr("ProcessLastDate")) Then _ProcessLastDate = SqlDr("ProcessLastDate")
                If Not IsDBNull(SqlDr("ProcessDate")) Then _ProcessDate = SqlDr("ProcessDate")
                If Not IsDBNull(SqlDr("ApprovalStatus")) Then _ApprovalStatus = SqlDr("ApprovalStatus")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetreiveDateTHR(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PayrollProcessDateTHR_Retreive"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_PayrollProcess")) Then _PkPayrollProcess = SqlDr("Pk_PayrollProcess")
                If Not IsDBNull(SqlDr("ProcessLastDate")) Then _ProcessLastDate = SqlDr("ProcessLastDate")
                If Not IsDBNull(SqlDr("ProcessDate")) Then _ProcessDate = SqlDr("ProcessDate")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrievePayrollProcess(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkPayrollProcess
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PayrollProcessDetail_Retrieveall @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_PayrollProcess")) Then _PkPayrollProcess = SqlDr("Pk_PayrollProcess")
                If Not IsDBNull(SqlDr("ProcessLastDate")) Then _ProcessLastDate = SqlDr("ProcessLastDate")
                If Not IsDBNull(SqlDr("ProcessDate")) Then _ProcessDate = SqlDr("ProcessDate")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrievePayrollDetailRetrieveAll(ByRef dtset As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkPayrollProcess
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PayrollProcessDetail_Retrieveall @Pk"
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

    Public Function RetrievePayrollProcessbypkDetail(ByRef dtset As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkPayrollProcess
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PayrollProcessSalary_RetrieveByPkResult @Pk"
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


    Public Function RetrievePayrollProcessSalaryBatch(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SalaryOrTHR", SqlDbType.VarChar, 20).Value = _Process
            SqlCmd.Parameters.Add("@Batch", SqlDbType.VarChar, 20).Value = _ProcessBatch
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PayrollProcessSalaryBatch_RetrieveByPk @SalaryOrTHR, @Batch"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_PayrollProcess")) Then _PkPayrollProcess = SqlDr("Pk_PayrollProcess")

                If Not IsDBNull(SqlDr("ProcessSalaryorTHR")) Then _Process = SqlDr("ProcessSalaryorTHR")
                If Not IsDBNull(SqlDr("ProcessDate")) Then _ProcessDate = SqlDr("ProcessDate")
                If Not IsDBNull(SqlDr("ProcessBatch")) Then _ProcessBatch = SqlDr("ProcessBatch")
                If Not IsDBNull(SqlDr("ProcessLastDate")) Then _ProcessLastDate = SqlDr("ProcessLastDate")
                If Not IsDBNull(SqlDr("ApprovalStatus")) Then _ApprovalStatus = SqlDr("ApprovalStatus")


            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrievePayrollProcessbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkPayrollProcess
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PayrollProcessSalary_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("ResultPayrollProcessApproveCode")) Then _ResultPayrollCode = SqlDr("Pk_ResultPayrollProcessApprove")
                If Not IsDBNull(SqlDr("ResultPayrollProcessApproveDate")) Then _ResultPayrollDate = SqlDr("ResultPayrollProcessApproveDate")
                If Not IsDBNull(SqlDr("ResultBatch")) Then _ResultBatch = SqlDr("ResultBatch")
                If Not IsDBNull(SqlDr("ResultProcessSalaryOrTHR")) Then _ResultSalaryOrTHR = SqlDr("ResultProcessSalaryOrTHR")
                If Not IsDBNull(SqlDr("TotalPayrollProcess")) Then _TotalPayroll = SqlDr("TotalPayrollProcess")


            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function PayrollProcess_GetLastRunningNumber(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SalaryForm", SqlDbType.VarChar, 10).Value = _Fk_CreatorUserSalary
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Salary_GetLastRunningNumber @SalaryForm"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultSalaryAuto = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrievePayrollProcessView(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkPayrollProcess
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PayrollProcess_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("ProcessDate")) Then _ProcessDate = dr("ProcessDate")
                If Not IsDBNull(dr("ProcessBatch")) Then _ProcessBatch = dr("ProcessBatch")
                'If Not IsDBNull(dr("BranchAddress")) Then _Address = dr("BranchAddress")
                'If Not IsDBNull(dr("BranchVillage")) Then _Village = dr("BranchVillage")
                'If Not IsDBNull(dr("BranchSubDistrict")) Then _SubDistrik = dr("BranchSubDistrict")
                'If Not IsDBNull(dr("BranchCity")) Then _City = dr("BranchCity")
                'If Not IsDBNull(dr("BranchZipCode")) Then _Zipcode = dr("BranchZipCode")
                'If Not IsDBNull(dr("HeadOffice")) Then _HeadOffice = dr("HeadOffice")
                'If Not IsDBNull(dr("Description")) Then _Description = dr("Description")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveEmployeePayroll(ByRef dsData As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PayrollProcessEmployee_RetrieveAll"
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
    Public Function RetrieveProcessPayroll(ByRef dsData As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "ProcessPayroll_retrieveAll"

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
    Public Function RetrievePayrollProcess(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPayrollProcess
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePayrollProcess
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPayrollProcess
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "PayrollProcess_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrievePayrollProcessSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ProcessDate", SqlDbType.DateTime).Value = _strSearch1PayrollProcess
            SqlCmd.Parameters.Add("@Batch", SqlDbType.VarChar, 50).Value = _strSearch2PayrollProcess
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPayrollProcess
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePayrollProcess
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPayrollProcess
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "PayrollProcess_RetrieveBySearch @ProcessDate,@Batch, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveGeneratePayroll(ByRef dtset As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkPayrollProcess
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PayrollProcessSalaryBatch1 @Pk"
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
    'Working Hour'
    Public Function RetrieveWorking(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermWorking
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageWorking
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermWorking
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "WorkingHour_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveWorkingSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _strSearch1Working
            SqlCmd.Parameters.Add("@Department", SqlDbType.VarChar, 50).Value = _strSearch2Working
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermWorking
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageWorking
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermWorking
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "WorkingHour_RetrieveBySearch @Date, @Department,@SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function CheckWorking(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkWorking
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "WorkingHour_Check @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_MsWorkingHour")) Then _ResultWorking = SqlDr("Pk_MsWorkingHour")
                _PkWorking = SqlDr("Pk_MsWorkingHour")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveWorking1_15(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkWorking
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "WorkingHourDay_RetrieveAll @Pk"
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
    Public Function RetrieveWorking16_31(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk1", SqlDbType.BigInt).Value = _PkWorking
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "WorkingHourDay16_31_RetrieveAll @Pk1"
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
    Public Function RetrieveWorkings(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkWorking
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "WorkingHour_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("WorkingDate")) Then _WorkingDate = dr("WorkingDate")
                If Not IsDBNull(dr("Fk_MsDepartment")) Then _FkDepartmentWorking = dr("Fk_MsDepartment")
                If Not IsDBNull(dr("DepartmentName")) Then _DepartmentWorking = dr("DepartmentName")
                If Not IsDBNull(dr("Period")) Then _Period = dr("Period")
                If Not IsDBNull(dr("Description")) Then _DescriptionWorking = dr("Description")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    'Public Function RetrieveDetilCompro(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
    '    Dim SqlConn As New SqlConnection(_IBSConnectionString)
    '    Dim SqlCmd As New SqlCommand
    '    Try
    '        SqlConn.Open()
    '        SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkCompro
    '        SqlCmd.CommandType = CommandType.Text

    '        SqlCmd.CommandText = "Compro_RetrieveDetailByPk @Pk"

    '        SqlCmd.Connection = SqlConn
    '        Dim SqlDa As New SqlDataAdapter(SqlCmd)
    '        SqlDa.Fill(dsData)

    '        Return True
    '    Catch ex As Exception
    '        strErrorMessage = ex.Message
    '        Return False
    '    Finally
    '        SqlConn.Close()
    '    End Try
    'End Function

    'Overtime'
    Public Function RetrieveYear(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermSalary
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageSalary
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermSalary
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
    Public Function RetrieveOvertimeApprovalSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1Overtime
            SqlCmd.Parameters.Add("@Date", SqlDbType.VarChar, 50).Value = strSearch2RevOvertime
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermOvertime
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageOvertime
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermOvertime
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Overtime_RetrieveBySearch @Code, @Date,@SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveOvertimeApproval(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermOvertime
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageOvertime
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermOvertime
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OvertimeApproval_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveOvertimeForm(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            If _CodeOvertime <> "" Then
                SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 10).Value = _CodeOvertime
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "Overtime_SearchByCode @BranchCode"
            Else
                SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermOvertime
                SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageOvertime
                SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermOvertime
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "Overtime_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveOvertimeDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkOvertime
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OvertimeDetail_RetrieveByFk @Pk"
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
    Public Function RetrieveOvertimeForms(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkOvertime
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Overtime_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("OvertimeNo")) Then _CodeOvertime = SqlDr("OvertimeNo")
                If Not IsDBNull(SqlDr("OvertimeCreatorNIK")) Then _NIKOvertime = SqlDr("OvertimeCreatorNIK")
                If Not IsDBNull(SqlDr("OvertimeCreateDate")) Then _DateOvetime = SqlDr("OvertimeCreateDate")
                If Not IsDBNull(SqlDr("OvertimeCreatorName")) Then _NameOvertime = SqlDr("OvertimeCreatorName")
                If Not IsDBNull(SqlDr("Fk_Position")) Then _FkPositionOvertime = SqlDr("Fk_Position")
                If Not IsDBNull(SqlDr("PositionName")) Then _PositionOvertime = SqlDr("PositionName")
                If Not IsDBNull(SqlDr("Fk_Department")) Then _FkDepartmentOvertime = SqlDr("Fk_Department")
                If Not IsDBNull(SqlDr("DepartmentName")) Then _DepartmentOvertime = SqlDr("DepartmentName")
                If Not IsDBNull(SqlDr("Fk_Plant")) Then _FkPlantOvertime = SqlDr("Fk_Plant")
                If Not IsDBNull(SqlDr("BranchName")) Then _PlantOvertime = SqlDr("BranchName")
                If Not IsDBNull(SqlDr("CreatedByOV")) Then _CreatorByOvertime = SqlDr("CreatedByOV")
                If Not IsDBNull(SqlDr("LastApprovedByOV")) Then _LastEditorByOvertime = SqlDr("LastApprovedByOV")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDateOvertime = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("ApprovalStatus_Overtime")) Then _ApprovalStatusOvertime = SqlDr("ApprovalStatus_Overtime")
                If Not IsDBNull(SqlDr("ApprovalRemaks_Overtime")) Then _ApprovalRemaksOvertime = SqlDr("ApprovalRemaks_Overtime")
            End While
            SqlDr.Close()

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OvertimeDetail_RetrieveByFk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("TaskDetails")) Then _TaskDetails = SqlDr("TaskDetails")
                If Not IsDBNull(SqlDr("PlantoStartOvertime")) Then _PlantoStartOvertime = SqlDr("PlantoStartOvertime")
                If Not IsDBNull(SqlDr("PlantoEndOvertime")) Then _PlantoEndOvertime = SqlDr("PlantoEndOvertime")
                If Not IsDBNull(SqlDr("TypeOvertime")) Then _TypeOvertimeValue = SqlDr("TypeOvertime")
                If Not IsDBNull(SqlDr("TotalPlanHourofOvertime")) Then _TotalPlanHourofOvertime = SqlDr("TotalPlanHourofOvertime")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveOvertimeFormSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@OvertimeFormNo", SqlDbType.VarChar, 50).Value = _strSearch1Overtime
            SqlCmd.Parameters.Add("@date", SqlDbType.VarChar, 50).Value = _strSearch2RevOvertime
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermOvertime
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageOvertime
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermOvertime
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Overtime_RetrieveBySearch @OvertimeFormNo,@date, @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function CheckSessionHRDAdmin(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByOvertime
            'SqlCmd.Parameters.Add("@Loan_Needed", SqlDbType.Decimal, 18, 2).Value = _LoanNeeded
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDCashLoan_GetCheckboxFullPaid @PIC"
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
    'Vehicle Usage'
    Public Function RetrieveVehicleUsageSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@UsageCode", SqlDbType.VarChar, 20).Value = _strSearch1Usage
            SqlCmd.Parameters.Add("@UsageName", SqlDbType.VarChar, 100).Value = _strSearch2Usage
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermUsage
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageUsage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermUsage
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VehicleUsage_RetrieveBySearch @UsageCode, @UsageName, @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveVehicleUsageByPK(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        'Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PKVehicleUsage
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VehicleUsage_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("BookingCode")) Then _UsageCode = dr("BookingCode")
                If Not IsDBNull(dr("BookingName")) Then _UsageName = dr("BookingName")
                If Not IsDBNull(dr("FkUsageEmployee")) Then _FKUsageEmployee = dr("FkUsageEmployee")
                If Not IsDBNull(dr("EmployeeCode")) Then _EmployeeCodeUsage = dr("EmployeeCode")
                If Not IsDBNull(dr("EmployeeName")) Then _EmployeeUsage = dr("EmployeeName")
                If Not IsDBNull(dr("Destination")) Then _Destination = dr("Destination")
                If Not IsDBNull(dr("Purpose")) Then _Purpose = dr("Purpose")
                If Not IsDBNull(dr("FkVehicle")) Then _FkVehicle = dr("FkVehicle")
                If Not IsDBNull(dr("VehicleCode")) Then _VehicleUsage = dr("VehicleCode")
                If Not IsDBNull(dr("FkDriver")) Then _FkDriver = dr("FkDriver")
                If Not IsDBNull(dr("DriverCode")) Then _DriverUsage = dr("DriverCode")
                ' If Not IsDBNull(dr("NoReg")) Then _NoReg = dr("NoReg")
                If Not IsDBNull(dr("Leave")) Then _Leave = dr("Leave")
                'If Not IsDBNull(dr("time_leave")) Then _LeaveUsage = dr("time_leave")
                If Not IsDBNull(dr("StartKM")) Then _StartKM = dr("StartKM")
                If Not IsDBNull(dr("Arrived")) Then _Arrived = dr("Arrived")
                'If Not IsDBNull(dr("time_arrived")) Then _ArrivedUsage = dr("time_arrived")
                If Not IsDBNull(dr("EndKM")) Then _EndKM = dr("EndKM")
                If Not IsDBNull(dr("DescriptionUsage")) Then _DescriptionVehicleUsage = dr("DescriptionUsage")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveVehicleUsage(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermUsage
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageUsage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermUsage
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VehicleUsage_Retrieve @SearchTerm, @CurrentPage, @OrderTerm"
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
    'Parameter Salary'
    Function RetrievePayrollTenureAllowance(strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PayrollTenureAllowance_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("AllowanceCode")) Then _TenureCode = SqlDr("AllowanceCode")
                If Not IsDBNull(SqlDr("AllowanceName")) Then _TenureName = SqlDr("AllowanceName")
                If Not IsDBNull(SqlDr("ValueAllowance")) Then _TenureAllowance = SqlDr("ValueAllowance")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveDetailSalary(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkSalary", SqlDbType.BigInt).Value = _PkSalary
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Salary_RetrieveByPk @FkSalary"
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
    Function RetrievePremiAllowance(strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PayrollPremiAllowance_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("AllowanceCode")) Then _PremiAllowanceCode = SqlDr("AllowanceCode")
                If Not IsDBNull(SqlDr("AllowanceName")) Then _PremiAllowanceName = SqlDr("AllowanceName")
                If Not IsDBNull(SqlDr("ValueAllowance")) Then _ValuePremiAllowance = SqlDr("ValueAllowance")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Function RetrievePayrollPositionAllowance(strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PayrollPositionAllowance_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("AllowanceCode")) Then _PPositionCode = SqlDr("AllowanceCode")
                If Not IsDBNull(SqlDr("AllowanceName")) Then _PPositionName = SqlDr("AllowanceName")
                If Not IsDBNull(SqlDr("ValueAllowance")) Then _Value = SqlDr("ValueAllowance")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Function RetrieveTranportAllowance(strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PayrollTenureAllowance_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("AllowanceCode")) Then _TransportAllowanceCode = SqlDr("AllowanceCode")
                If Not IsDBNull(SqlDr("AllowanceName")) Then _TransportAllowanceName = SqlDr("AllowanceName")
                If Not IsDBNull(SqlDr("ValueAllowance")) Then _Value = SqlDr("ValueAllowance")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Function RetrievePayrollOtherAllowance(strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PayrollOtherAllowance_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("AllowanceCode")) Then _OtherCode = SqlDr("AllowanceCode")
                If Not IsDBNull(SqlDr("AllowanceName")) Then _OtherName = SqlDr("AllowanceName")
                If Not IsDBNull(SqlDr("ValueAllowance")) Then _OtherAllowance = SqlDr("ValueAllowance")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Function RetrievePayrollHousingAllowance(strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PayrollHousingAllowance_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("AllowanceCode")) Then _HousingCode = SqlDr("AllowanceCode")
                If Not IsDBNull(SqlDr("AllowanceName")) Then _HousingName = SqlDr("AllowanceName")
                If Not IsDBNull(SqlDr("ValueAllowance")) Then _HousingAllowance = SqlDr("ValueAllowance")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrievePositionView(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPosition
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePosition
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Position_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrievePositionGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPosition
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePosition
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PositionPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrievePositionViewSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1Position
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _strSearch2Position
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPosition
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePosition
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Position_RetrieveBySearch @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function CheckVehicleUsage(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@VehicleCode", SqlDbType.VarChar, 50).Value = _UsageCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VehicleUsage_Check @VehicleCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultUsage = SqlDr("Result")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    'Attendance Upload'
    Public Function CheckAttendanceExist(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@AttendanceDate", SqlDbType.DateTime).Value = _AttendanceDate
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AttendanceHeaderForm_Check @AttendanceDate "
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("PkTableAttendanceHeader")) Then _ResultAttedance = SqlDr("PkTableAttendanceHeader")
                PkAttedance = SqlDr("PkTableAttendanceHeader")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveSalaryView(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkSalary
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Salary_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read

                If Not IsDBNull(dr("EmployeeCode")) Then _EmployeeCodeSalary = dr("EmployeeCode")
                If Not IsDBNull(dr("EmployeeName")) Then _EmployeeNameSalary = dr("EmployeeName")
                If Not IsDBNull(dr("Fk_MsEmployee")) Then _FkEmployee = dr("Fk_MsEmployee")
                If Not IsDBNull(dr("SalaryCode")) Then _SalaryCode = dr("SalaryCode")
                If Not IsDBNull(dr("DateSalary")) Then _DateSalary = dr("DateSalary")
                If Not IsDBNull(dr("THROnly")) Then _THROnly = dr("THROnly")
                If Not IsDBNull(dr("BasicSalary")) Then _BasicSalary = dr("BasicSalary")
                If Not IsDBNull(dr("ContractAllowance")) Then _ContractAllowance = dr("ContractAllowance")
                If Not IsDBNull(dr("MealAllowance")) Then _MealAllowanceSalary = dr("MealAllowance")
                If Not IsDBNull(dr("EmploymentAllowance")) Then _EmploymentAllowance = dr("EmploymentAllowance")
                If Not IsDBNull(dr("PositionAllowance")) Then _PositionAllowanceSalary = dr("PositionAllowance")
                If Not IsDBNull(dr("PremiAllowance")) Then _PremiAllowance = dr("PremiAllowance")
                'If Not IsDBNull(dr("OvertimeHour1")) Then _OvertimeHour1 = dr("OvertimeHour1")
                'If Not IsDBNull(dr("OvertimeHour2")) Then _OvertimeHour2 = dr("OvertimeHour2")
                'If Not IsDBNull(dr("OvertimeHour3")) Then _OvertimeHour3 = dr("OvertimeHour3")
                'If Not IsDBNull(dr("OvertimeAllowance1")) Then _OvertimeAllowance1 = dr("OvertimeAllowance1")
                'If Not IsDBNull(dr("OvertimeAllowance2")) Then _OvertimeAllowance2 = dr("OvertimeAllowance2")
                'If Not IsDBNull(dr("OvertimeAllowance3")) Then _OvertimeAllowance3 = dr("OvertimeAllowance3")
                If Not IsDBNull(dr("OthersAllowance")) Then _OthersAloowance = dr("OthersAllowance")
                If Not IsDBNull(dr("COSAllowance")) Then _COSAllowance = dr("COSAllowance")
                If Not IsDBNull(dr("JamsostekAllowance")) Then _JamsostekAllowance = dr("JamsostekAllowance")
                If Not IsDBNull(dr("CooperativeAllowance")) Then _CooperativeAllowance = dr("CooperativeAllowance")
                If Not IsDBNull(dr("THRAllowance")) Then _THRAllowance = dr("THRAllowance")
                If Not IsDBNull(dr("TotalSalary")) Then _TotalSalary = dr("TotalSalary")
                If Not IsDBNull(dr("Description")) Then _DescriptionSalary = dr("Description")

            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    'Public Function RetrieveDetilSalary(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
    '    Dim SqlConn As New SqlConnection(_IBSConnectionString)
    '    Dim SqlCmd As New SqlCommand
    '    Try
    '        SqlConn.Open()
    '        SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkSalary
    '        SqlCmd.CommandType = CommandType.Text
    '        SqlCmd.CommandText = "Salary_RetrieveByPk @Pk"
    '        SqlCmd.Connection = SqlConn
    '        Dim SqlDa As New SqlDataAdapter(SqlCmd)
    '        SqlDa.Fill(dsData)

    '        Return True
    '    Catch ex As Exception
    '        strErrorMessage = ex.Message
    '        Return False
    '    Finally
    '        SqlConn.Close()
    '    End Try
    'End Function
    'Parameter Salary'
    Public Function RetrieveSalaryViewSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            'SqlCmd.Parameters.Add("@BasicSalaryMin", SqlDbType.VarChar, 50).Value = _strSearch1Salary
            'SqlCmd.Parameters.Add("@BasicSalaryMax", SqlDbType.VarChar, 50).Value = _strSearch2Salary
            'SqlCmd.Parameters.Add("@TotalSalaryMin", SqlDbType.VarChar, 50).Value = _strSearch3Salary
            'SqlCmd.Parameters.Add("@TotalSalaryMax", SqlDbType.VarChar, 50).Value = _strSearch4Salary
            SqlCmd.Parameters.Add("@EmployeeCode", SqlDbType.VarChar, 50).Value = _strSearch5Salary
            SqlCmd.Parameters.Add("@PositionAllowance", SqlDbType.VarChar, 50).Value = _strSearch6Salary
            SqlCmd.Parameters.Add("@PremiAllowance", SqlDbType.VarChar, 50).Value = _strSearch7Salary
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermSalary
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageSalary
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermSalary
            SqlCmd.CommandType = CommandType.Text
            'SqlCmd.CommandText = "Salary_RetrieveBySearch @BasicSalaryMin,@BasicSalaryMax,@TotalSalaryMin,@TotalSalaryMax,@EmployeeCode,@PositionAllowance,@PremiAllowance,@SearchTerm, @CurrentPage,@OrderTerm"
            SqlCmd.CommandText = "Salary_RetrieveBySearch @EmployeeCode,@PositionAllowance,@PremiAllowance,@SearchTerm, @CurrentPage,@OrderTerm"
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
    Public Function Salary_GetLastRunningNumber(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SalaryForm", SqlDbType.VarChar, 10).Value = _Fk_CreatorUserSalary
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Salary_GetLastRunningNumber @SalaryForm"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultSalaryAuto = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveSalaryViewSearchXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@BasicSalaryMin", SqlDbType.Decimal).Value = _strSearch1Salary
            SqlCmd.Parameters.Add("@BasicSalaryMax", SqlDbType.Decimal).Value = _strSearch2Salary
            SqlCmd.Parameters.Add("@TotalSalaryMin", SqlDbType.Decimal).Value = _strSearch3Salary
            SqlCmd.Parameters.Add("@TotalSalaryMax", SqlDbType.Decimal).Value = _strSearch4Salary
            SqlCmd.Parameters.Add("@EmployeeCode", SqlDbType.VarChar, 50).Value = _strSearch5Salary
            SqlCmd.Parameters.Add("@PositionAllowance", SqlDbType.Decimal).Value = _strSearch6Salary
            SqlCmd.Parameters.Add("@PremiAllowance", SqlDbType.Decimal).Value = _strSearch7Salary
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermSalary
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageSalary
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermSalary
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Salary_RetrieveByXLSSearch @BasicSalaryMin,@BasicSalaryMax,@TotalSalaryMin,@TotalSalaryMax,@EmployeeCode,@PositionAllowance,@PremiAllowance,@SearchTerm, @CurrentPage,@OrderTerm"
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
    Public Function RetrieveSalaryXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermSalary
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageSalary
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermSalary
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Salary_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrievePopOvertimeSalary(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermOvertime
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageOvertime
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermOvertime
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OvertimeSalary_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveSalaryOvertime(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk", SqlDbType.BigInt).Value = _PkSalary
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalaryOvertime_Retrievebypk @Fk"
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
    Public Function RetrievePopOvertimeSalaryBySearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1Overtime
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermOvertime
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageOvertime
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermOvertime
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OvertimeSalary_RetrieveBySearch @Code,@SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrievePremiAllowanceSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 10).Value = _strSearch1PremiAllowance
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _strSearch2PremiAllowance
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPremiAllowance
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePremiAllowance
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPremiAllowance
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PremiAllowance_RetrieveBySearch @Code,@Name, @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveTranportAllowanceSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 10).Value = _strSearch1TransportAllowance
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _strSearch2TransportAllowance
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermTransportAllowance
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageTransportAllowance
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermTransportAllowance
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TransportAllowance_RetrieveBySearch @Code,@Name,@SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrievePremiAllowance(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPremiAllowance
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePremiAllowance
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPremiAllowance
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PremiAllowance_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrievePremiAllowances(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            If _PremiAllowanceCode <> "" Then
                SqlCmd.Parameters.Add("@AllowanceCode", SqlDbType.VarChar, 10).Value = _PremiAllowanceCode
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "PremiAllowance_SearchByCode @AllowanceCode"
            Else
                SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPremiAllowance
                SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePremiAllowance
                SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPremiAllowance
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "PremiAllowance_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"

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
                PremiAllowanceCode = dt.Rows(0).Item("AllowanceCode").ToString
                PremiAllowanceName = dt.Rows(0).Item("AllowanceName").ToString
                ValuePremiAllowance = dt.Rows(0).Item("PremiAllowance").ToString
                DescriptionPremiAllowance = dt.Rows(0).Item("Description").ToString
            End If
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveTransportAllowances(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            If _TransportAllowanceCode <> "" Then
                SqlCmd.Parameters.Add("@AllowanceCode", SqlDbType.VarChar, 10).Value = _TransportAllowanceCode
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "TransportAllowance_SearchByCode @AllowanceCode"
            Else
                SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermTransportAllowance
                SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageTransportAllowance
                SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermTransportAllowance
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "TransportAllowance_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"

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
                TransportAllowanceCode = dt.Rows(0).Item("AllowanceCode").ToString
                TransportAllowanceName = dt.Rows(0).Item("AllowanceName").ToString
                DescriptionTransportAllowance = dt.Rows(0).Item("Description").ToString
                ValueTransportAllowance = dt.Rows(0).Item("TransportAllowance").ToString
            End If
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveTranportAllowance(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermTransportAllowance
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageTransportAllowance
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermTransportAllowance
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TransportAllowance_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveShiftSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1Shift
            'SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _strSearch1Shift
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermShift
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageShift
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermShift
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Shift_RetrieveBySearch @Code, @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveShiftSearchXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1Shift
            'SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _strSearch1Shift
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermShift
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageShift
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermShift
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Shift_RetrieveBySearchXLS @Code, @SearchTerm, @CurrentPage, @OrderTerm"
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
    'Leave Request'
    Public Function LeaveRequest_GetLastRunningNumber(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@LeaveForm", SqlDbType.VarChar, 10).Value = _Fk_CreatorUserEmployee
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDLeaveRequest_GetLastRunningNumber @LeaveForm"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultLeaveRequest1 = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveLeaveRequestSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 20).Value = _strSearch1LeaveRequest
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 20).Value = _strSearch2LeaveRequest
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermLeaveRequest
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageLeaveRequest
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermLeaveRequest
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDLeaveRequest_RetrieveBySearch @Code, @Name,@SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveLeaveRequestApprovalSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@CashBondNo", SqlDbType.VarChar, 50).Value = _strSearch1LeaveRequest
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _strSearch2LeaveRequest
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermLeaveRequest
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageLeaveRequest
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermLeaveRequest
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDLeaveRequestApproval_RetrieveBySearch @CashBondNo, @Name,@SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveLeaveRequestApproval(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermLeaveRequest
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageLeaveRequest
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermLeaveRequest
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDLeaveRequestApproval_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveLeaveRequest(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermLeaveRequest
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageLeaveRequest
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermLeaveRequest
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDLeaveRequest_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveLeaveRequests(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PKLeaveRequest
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDLeaveRequest_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("LeaveReqNo")) Then _CodeLeaveRequest = SqlDr("LeaveReqNo")
                If Not IsDBNull(SqlDr("DateLeave")) Then _DateLeaveRequest = SqlDr("DateLeave")
                If Not IsDBNull(SqlDr("LeaveType")) Then _LeaveType = SqlDr("LeaveType")
                If Not IsDBNull(SqlDr("SpecialLeaveType")) Then _SpecialLeaveType = SqlDr("SpecialLeaveType")
                If Not IsDBNull(SqlDr("IsHalfDay")) Then _isHalfDays = SqlDr("IsHalfDay")
                If Not IsDBNull(SqlDr("EmployeeCode")) Then _CodeEmployeeLeaveRequest = SqlDr("EmployeeCode")
                If Not IsDBNull(SqlDr("AnnualLeaveRemaining")) Then _AnnualLeaveRemaining = SqlDr("AnnualLeaveRemaining")
                If Not IsDBNull(SqlDr("Fk_Employee")) Then _FkNameLeaveRequest = SqlDr("Fk_Employee")
                If Not IsDBNull(SqlDr("EmployeeName")) Then _NameEmployeeLeaveRequest = SqlDr("EmployeeName")
                If Not IsDBNull(SqlDr("Fk_Department")) Then _FkDepartmentLeaveRequest = SqlDr("Fk_Department")
                If Not IsDBNull(SqlDr("DepartmentName")) Then _DepartmentLeaveRequest = SqlDr("DepartmentName")
                If Not IsDBNull(SqlDr("MobilePhone")) Then _MobilePhone = SqlDr("MobilePhone")
                If Not IsDBNull(SqlDr("LeaveTaken")) Then _LeaveTaken = SqlDr("LeaveTaken")
                If Not IsDBNull(SqlDr("LeaveReason")) Then _LeaveReason = SqlDr("LeaveReason")
                If Not IsDBNull(SqlDr("CreatedByLR")) Then _CreatorByLeaveRequest = SqlDr("CreatedByLR")
                If Not IsDBNull(SqlDr("LastApprovedByLR")) Then _LastEditorByLeaveRequest = SqlDr("LastApprovedByLR")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDateLeaveRequest = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("ApprovalStatus_LeaveRequest")) Then _ApprovalStatusLeaveRequest = SqlDr("ApprovalStatus_LeaveRequest")
                If Not IsDBNull(SqlDr("ApprovalRemaks_LeaveRequest")) Then _ApprovalRemaksLeaveRequest = SqlDr("ApprovalRemaks_LeaveRequest")
                'If Not IsDBNull(SqlDr("ApprovalLevel_EmployeeMutasion")) Then _ApprovalLevelMutasion = SqlDr("ApprovalLevel_EmployeeMutasion")
                'If Not IsDBNull(SqlDr("ApprovalPosition_EmployeeMutasion")) Then _ApprovalPositionMutasion = SqlDr("ApprovalPosition_EmployeeMutasion")
                'If Not IsDBNull(SqlDr("AlternatePositionApproval_EmployeeMutasion")) Then _AlternatePositionMutasion = SqlDr("AlternatePositionApproval_EmployeeMutasion")
            End While
            SqlDr.Close()

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDLeaveReason_RetrieveByPk_Detail @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("LeaveStartDate")) Then _LeaveStartDate = SqlDr("LeaveStartDate")
                If Not IsDBNull(SqlDr("LeaveEndDate")) Then _LeaveEndDate = SqlDr("LeaveEndDate")
                If Not IsDBNull(SqlDr("ReplacementDuringLeave")) Then _ReplacementDuringLeave = SqlDr("ReplacementDuringLeave")
            End While

            SqlDr.Close()

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDUtility_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("DateChange")) Then _DateChange = SqlDr("DateChange")
                If Not IsDBNull(SqlDr("DateReplace")) Then _DateReplace = SqlDr("DateReplace")
                'If Not IsDBNull(SqlDr("ReplacementDuringLeave")) Then _ReplacementDuringLeave = SqlDr("ReplacementDuringLeave")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    'Employee Mutasion'
    Public Function Application_GetLastRunningNumber(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@MutasionForm", SqlDbType.VarChar, 10).Value = _FkCreatorUserMutasion
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDEmployeeMutasion_GetLastRunningNumber @MutasionForm"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultApplication1 = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveApplicationSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 100).Value = _strSearch1Application
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _strSearch2Application
            SqlCmd.Parameters.Add("@nik", SqlDbType.VarChar, 25).Value = _strSearch3Application
            SqlCmd.Parameters.Add("@Date", SqlDbType.VarChar, 15).Value = _strSearch4Application
            SqlCmd.Parameters.Add("@DateEnd", SqlDbType.VarChar, 15).Value = _strSearch5Application
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermApplication
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageApplication
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermApplication
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDEmployeeMutasion_RetrieveBySearch @Code, @Name,@nik,@Date,@DateEnd,@SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveApplicationApprovalSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@CashBondNo", SqlDbType.BigInt).Value = _strSearch1Application
            SqlCmd.Parameters.Add("@Employee", SqlDbType.BigInt).Value = _strSearch2Application
            SqlCmd.Parameters.Add("@Nik", SqlDbType.VarChar, 25).Value = _strSearch3Application
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _strSearch4Application
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermApplication
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageApplication
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermApplication
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDEmployeeMutasionApproval_RetrieveBySearch @CashBondNo, @Employee, @Nik,@Date,@SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveApplicationApproval(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermApplication
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageApplication
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermApplication
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDEmployeeMutasionApproval_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveApplication(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermApplication
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageApplication
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermApplication
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDEmployeeMutasion_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveApplications(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PKApplication
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDEmployeeMutasion_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("CodeEmployeeMutasion")) Then _CodeApplication = SqlDr("CodeEmployeeMutasion")
                If Not IsDBNull(SqlDr("Fk_Employee")) Then _NameApplication = SqlDr("Fk_Employee")
                If Not IsDBNull(SqlDr("EmployeeName")) Then _NameMutasion = SqlDr("EmployeeName")
                If Not IsDBNull(SqlDr("MutasionType")) Then _Tittle1 = SqlDr("MutasionType")
                If Not IsDBNull(SqlDr("FkPlant")) Then _FkPlantMutasion = SqlDr("FkPlant")
                If Not IsDBNull(SqlDr("BranchCode")) Then _PlantMutasion = SqlDr("BranchCode")
                If Not IsDBNull(SqlDr("Date")) Then _DateApplication = SqlDr("Date")
                If Not IsDBNull(SqlDr("CreatedByEM")) Then _CreatorByMutasion = SqlDr("CreatedByEM")
                If Not IsDBNull(SqlDr("LastApprovedByEM")) Then _LastEditorByMutasion = SqlDr("LastApprovedByEM")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDateMutasion = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("ApprovalStatus_EmployeeMutasion")) Then _ApprovalStatus = SqlDr("ApprovalStatus_EmployeeMutasion")
                If Not IsDBNull(SqlDr("ApprovalRemaks_EmployeeMutasion")) Then _ApprovalRemaksMutasion = SqlDr("ApprovalRemaks_EmployeeMutasion")
                If Not IsDBNull(SqlDr("Description")) Then _DescriptionApplication = SqlDr("Description")
                'If Not IsDBNull(SqlDr("ApprovalPosition_EmployeeMutasion")) Then _ApprovalPositionMutasion = SqlDr("ApprovalPosition_EmployeeMutasion")
                'If Not IsDBNull(SqlDr("AlternatePositionApproval_EmployeeMutasion")) Then _AlternatePositionMutasion = SqlDr("AlternatePositionApproval_EmployeeMutasion")
            End While
            SqlDr.Close()

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDEmployeeMutasion_RetrieveByPk_Detail @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("NIK")) Then _NIKMutasion = SqlDr("NIK")
                If Not IsDBNull(SqlDr("Fk_Department")) Then _Department = SqlDr("Fk_Department")
                If Not IsDBNull(SqlDr("DepartmentName")) Then _DepartmentApplication = SqlDr("DepartmentName")
                If Not IsDBNull(SqlDr("Fk_Position")) Then _PositionApplication = SqlDr("Fk_Position")
                If Not IsDBNull(SqlDr("PositionName")) Then _PositionApp = SqlDr("PositionName")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    'Shift'
    Public Function Shift_GetLastRunningNumber(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ShiftForm", SqlDbType.VarChar, 10).Value = _FkCreatorUserShift
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Shift_GetLastRunningNumber @ShiftForm"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultShift1 = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveShift(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermShift
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageShift
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermShift
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Shift_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveShiftXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermShift
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageShift
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermShift
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Shift_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveShifts(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PKShift
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Shift_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("ShiftCode")) Then _ShiftCode = SqlDr("ShiftCode")
                If Not IsDBNull(SqlDr("ShiftName")) Then _ShiftType = SqlDr("ShiftName")
                If Not IsDBNull(SqlDr("ShiftStartTime")) Then _ShiftStart = SqlDr("ShiftStartTime")
                If Not IsDBNull(SqlDr("ShiftEndTime")) Then _ShiftEnd = SqlDr("ShiftEndTime")
                If Not IsDBNull(SqlDr("Description")) Then _DescriptionShift = SqlDr("Description")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveSalary(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermSalary
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageSalary
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermSalary
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Salary_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function CheckTransportAllowance(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@AllowanceCode", SqlDbType.VarChar, 10).Value = _TransportAllowanceCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TransportAllowance_Check @AllowanceCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultTransportAllowance = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CheckPremiAllowance(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@AllowanceCode", SqlDbType.VarChar, 10).Value = _PremiAllowanceCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PremiAllowance_Check @AllowanceCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultPremiAllowance = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CheckShift(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PKShift
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Shift_Check @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_MsWorkShift")) Then _ResultShift = SqlDr("Pk_MsWorkShift")
                _PKShift = SqlDr("Pk_MsWorkShift")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CheckApplication(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PKApplication
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDEmployeeMutasion_Check @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_TrHRDEmployeeMutasionHeader")) Then _ResultApplication = SqlDr("Pk_TrHRDEmployeeMutasionHeader")
                _PKApplication = SqlDr("Pk_TrHRDEmployeeMutasionHeader")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CheckEmployeeLeaveRequestExist(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@LeaveStartDate", SqlDbType.DateTime).Value = _LeaveStartDate
            'If _LeaveStartDate.ToString <> "" Then
            '    SqlCmd.Parameters.Add("@LeaveEndDate", SqlDbType.DateTime).Value = _LeaveEndDate
            'End If
            'If _LeaveStartDate  Then
            SqlCmd.Parameters.Add("@LeaveEndDate", SqlDbType.DateTime).Value = _LeaveEndDate
            'End If
            SqlCmd.Parameters.Add("@UserName", SqlDbType.VarChar, 20).Value = _CodeEmployeeLeaveRequest
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDLeaveRequest_InsertCheck @LeaveStartDate, @LeaveEndDate, @UserName "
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
    Public Function CheckSalary(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkSalary
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Salary_Check @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_MsSalary")) Then _ResultSalary = SqlDr("Pk_MsSalary")
                _PkSalary = SqlDr("Pk_MsSalary")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    'Employee

    Public Function RetrieveEmployeeByPK(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkEmployee
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Employee_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            Dim dt As New DataTable
            dt.Columns.Add("PhotoName")
            dt.Columns.Add("foto")

            Dim dr1 As DataRow = dt.NewRow

            'Dim dr1 As DataRow
            'dr1 = _Photo.NewRow()



            While SqlDr.Read
                If Not IsDBNull(SqlDr("EmployeeCode")) Then _Code = SqlDr("EmployeeCode")
                If Not IsDBNull(SqlDr("EmployeeName")) Then _Name = SqlDr("EmployeeName")
                If Not IsDBNull(SqlDr("Fk_MsCOA")) Then _Fk_MsCOAEmployee = SqlDr("Fk_MsCOA")
                If Not IsDBNull(SqlDr("COACode")) Then _COACodeEmployee = SqlDr("COACode")
                If Not IsDBNull(SqlDr("COAName")) Then _COANameEmployee = SqlDr("COAName")
                If Not IsDBNull(SqlDr("EmployeeGender")) Then _Gender = SqlDr("EmployeeGender")
                If Not IsDBNull(SqlDr("EmployeeReligion")) Then _Religion = SqlDr("EmployeeReligion")
                If Not IsDBNull(SqlDr("EmployeeMaritalStatus")) Then _MaritalStatus = SqlDr("EmployeeMaritalStatus")
                If Not IsDBNull(SqlDr("EmployeeTaxStatus")) Then _TaxStatus = SqlDr("EmployeeTaxStatus")
                If Not IsDBNull(SqlDr("PhotoName")) Then dr1("PhotoName") = SqlDr("PhotoName")
                If Not IsDBNull(SqlDr("foto")) Then dr1("foto") = SqlDr("foto")
                If Not IsDBNull(SqlDr("EmployeeBirthPlace")) Then _BirthPlace = SqlDr("EmployeeBirthPlace")
                If Not IsDBNull(SqlDr("EmployeeBirthDate")) Then _BirthDate = SqlDr("EmployeeBirthDate")
                If Not IsDBNull(SqlDr("EmployeeNationality")) Then _Nationality = SqlDr("EmployeeNationality")
                If Not IsDBNull(SqlDr("EmployeeIDNo")) Then _KTPNo = SqlDr("EmployeeIDNo")
                If Not IsDBNull(SqlDr("EmployeePermanentAddress")) Then _AddressKTP = SqlDr("EmployeePermanentAddress")
                If Not IsDBNull(SqlDr("EmployeeCurrentAddress")) Then _Address = SqlDr("EmployeeCurrentAddress")
                If Not IsDBNull(SqlDr("EmployeeLicenseNo")) Then _SIMNo = SqlDr("EmployeeLicenseNo")
                If Not IsDBNull(SqlDr("EmployeeNPWPNo")) Then _NPWPNo = SqlDr("EmployeeNPWPNo")
                If Not IsDBNull(SqlDr("EmployeeBPJSNo")) Then _BPJSNo = SqlDr("EmployeeBPJSNo")
                If Not IsDBNull(SqlDr("EmployeeJHTNo")) Then _JamsostekNo = SqlDr("EmployeeJHTNo")
                If Not IsDBNull(SqlDr("EmployeePhone")) Then _Phone = SqlDr("EmployeePhone")
                If Not IsDBNull(SqlDr("EmployeeMobile")) Then _MobilePhone = SqlDr("EmployeeMobile")
                If Not IsDBNull(SqlDr("Fk_MsEmployeeBank")) Then _FkBank = SqlDr("Fk_MsEmployeeBank")
                If Not IsDBNull(SqlDr("BankName")) Then _BankName = SqlDr("BankName")
                If Not IsDBNull(SqlDr("EmployeeAccountNo")) Then _AccountNo = SqlDr("EmployeeAccountNo")
                If Not IsDBNull(SqlDr("EmployeeAccountName")) Then _AccountName = SqlDr("EmployeeAccountName")
                If Not IsDBNull(SqlDr("EmployeeHouseStatus")) Then _HouseStatus = SqlDr("EmployeeHouseStatus")
                If Not IsDBNull(SqlDr("EmployeeHeight")) Then _Height = SqlDr("EmployeeHeight")
                If Not IsDBNull(SqlDr("EmployeeWeight")) Then _Weight = SqlDr("EmployeeWeight")
                If Not IsDBNull(SqlDr("EmployeeHobby")) Then _Hobby = SqlDr("EmployeeHobby")
                If Not IsDBNull(SqlDr("Fk_MsShift")) Then _Fk_Shift = SqlDr("Fk_MsShift")
                If Not IsDBNull(SqlDr("ShiftName")) Then _ShiftEmployee = SqlDr("ShiftName")
                If Not IsDBNull(SqlDr("Fk_MsBranch")) Then _Fk_Branch = SqlDr("Fk_MsBranch")
                If Not IsDBNull(SqlDr("BranchName")) Then _BranchEmployee = SqlDr("BranchName")
                If Not IsDBNull(SqlDr("Fk_MsDepartment")) Then _FKDepartment = SqlDr("Fk_MsDepartment")
                If Not IsDBNull(SqlDr("DepartmentName")) Then _DepartmentEmployee = SqlDr("DepartmentName")
                If Not IsDBNull(SqlDr("Fk_MsPosition")) Then _FkPosition = SqlDr("Fk_MsPosition")
                If Not IsDBNull(SqlDr("PositionName")) Then _PositionEmployee = SqlDr("PositionName")
                If Not IsDBNull(SqlDr("EmployeeGrade")) Then _Grade = SqlDr("EmployeeGrade")
                If Not IsDBNull(SqlDr("Email")) Then _Email = SqlDr("Email")
                If Not IsDBNull(SqlDr("Fk_Supervisor")) Then _FkSupervisor = SqlDr("Fk_Supervisor")
                If Not IsDBNull(SqlDr("SupervisorCode")) Then _SupervisorCode = SqlDr("SupervisorCode")
                If Not IsDBNull(SqlDr("SupervisorName")) Then _SupervisorName = SqlDr("SupervisorName")
                If Not IsDBNull(SqlDr("Fk_Manager")) Then _FkManager = SqlDr("Fk_Manager")
                If Not IsDBNull(SqlDr("ManagerCode")) Then _ManagerCode = SqlDr("ManagerCode")
                If Not IsDBNull(SqlDr("ManagerName")) Then _ManagerName = SqlDr("ManagerName")
                If Not IsDBNull(SqlDr("WorkLocation")) Then _Location = SqlDr("WorkLocation")
                If Not IsDBNull(SqlDr("EmployeeStartDate")) Then _DateStart = SqlDr("EmployeeStartDate")
                If Not IsDBNull(SqlDr("EmployeeStatus")) Then _EmpStatus = SqlDr("EmployeeStatus")
                If Not IsDBNull(SqlDr("EmployeeStatusResign")) Then _EmpStatusResign = SqlDr("EmployeeStatusResign")
                If Not IsDBNull(SqlDr("EmployeeCashLoan")) Then _EmpCashLoan = SqlDr("EmployeeCashLoan")
                If Not IsDBNull(SqlDr("EmployeeLabourUnion")) Then _EmpLabourUnion = SqlDr("EmployeeLabourUnion")
                If Not IsDBNull(SqlDr("Description")) Then _DescriptionEmp = SqlDr("Description")

            End While

            dt.Rows.Add(dr1)
            '_Photo.Rows.Add(dr1)

            _Photo = dt.Copy

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveEmployeeByPkPosition(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkEmployee
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Employee_RetrieveByPkPosition @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("EmployeeCode")) Then _Code = SqlDr("EmployeeCode")
                If Not IsDBNull(SqlDr("EmployeeName")) Then _Name = SqlDr("EmployeeName")
                If Not IsDBNull(SqlDr("DepartmentName")) Then _DepartmentEmployee = SqlDr("DepartmentName")
                If Not IsDBNull(SqlDr("Fk_MsDepartment")) Then _FKDepartment = SqlDr("Fk_MsDepartment")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveEmployeeDetailCourse(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _PkEmployee
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Employee_RetrieveCourse @FkEmployee"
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
    Public Function RetrieveEmployeeDetailEducation(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _PkEmployee
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Employee_RetrieveEducation @FkEmployee"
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

    Public Function RetrieveEmployeeDetailEmergency(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _PkEmployee
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Employee_RetrieveEmergency @FkEmployee"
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

    Public Function RetrieveEmployeeDetailExperience(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _PkEmployee
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Employee_RetrieveExperience @FkEmployee"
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

    Public Function RetrieveEmployeeDetailFamily(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _PkEmployee
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Employee_RetrieveFamily @FkEmployee"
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

    Public Function RetrieveEmployeeDetailLanguage(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _PkEmployee
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Employee_RetrieveLanguage @FkEmployee"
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

    Public Function RetrieveEmployeeDetailOrganization(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _PkEmployee
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Employee_RetrieveOrganization @FkEmployee"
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
    Public Function RetrieveEmployeeDetailSelfDesc(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _PkEmployee

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Employee_RetrieveSelfDescription @FkEmployee"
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
    Public Function RetrieveEmployeeDetailWarning(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _PkEmployee
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Employee_RetrieveWarning @FkEmployee"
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
    Public Function RetrieveEmployeeDetailWorkRecord(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _PkEmployee
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Employee_RetrieveWorkRecord @FkEmployee"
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
    Public Function RetrieveEmployeeDetailWorkingDays(ByRef dsData As DataSet, ByRef monthworking As String, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.VarChar).Value = _PkEmployee
            SqlCmd.Parameters.Add("@MonthWorking", SqlDbType.Char).Value = monthworking
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Employee_RetrieveWorkingDays @FkEmployee,@MonthWorking"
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
    Public Function RetrieveWorkShiftDetailWorkingDays(ByRef dsData As DataSet, ByRef monthworking As String, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkWorkShift", SqlDbType.VarChar).Value = _PKShift
            SqlCmd.Parameters.Add("@MonthWorking", SqlDbType.Char).Value = monthworking
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "WorkShift_RetrieveWorkingDays @FkWorkShift,@MonthWorking"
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


    Public Function RetrieveEmployeeDetailMutation(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _PkEmployee
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Employee_RetrieveMutation @FkEmployee"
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
    Public Function RetrieveEmployeeSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "Employee_RetrieveBySearch @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveEmployeeSearchXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "Employee_RetrieveByXLSSearch @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveEmployee(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Employee_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveEmployeeXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Employee_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveEmployeeGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "EmployeePopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveEmployees(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            If _Code <> "" Then
                SqlCmd.Parameters.Add("@EmployeeCode", SqlDbType.VarChar, 10).Value = _Code
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "Employee_SearchByCode @EmployeeCode"
            Else
                SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
                SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
                SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "Employee_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function Employee_GetLastRunningNumber(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@EmployeeForm", SqlDbType.VarChar, 10).Value = _Fk_CreatorUserEmployee
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Employee_GetLastRunningNumber @EmployeeForm"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultEmployeeAuto = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function EmployeeWarning_GetLastRunningNumber(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@WarningForm", SqlDbType.VarChar, 10).Value = _Fk_CreatorUserWarning
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "EmployeeWarning_GetLastRunningNumber @WarningForm"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultWarningAuto = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function



    'Housing

    Public Function CheckPayrollHousingAllowanceUpdate(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PK", SqlDbType.BigInt).Value = _PkHousing
            SqlCmd.Parameters.Add("@HousingCode", SqlDbType.VarChar, 20).Value = _HousingCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HousingAllowanceUpdate_Check @PK, @HousingCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader


            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultHousing = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function



    Public Function RetrieveHousingPK(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkHousing
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HousingAllowance_RetrieveByPK @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("AllowanceCode")) Then _HousingCode = SqlDr("AllowanceCode")
                If Not IsDBNull(SqlDr("AllowanceName")) Then _HousingName = SqlDr("AllowanceName")
                If Not IsDBNull(SqlDr("HousingAllowance")) Then _HousingAllowance = SqlDr("HousingAllowance")
                If Not IsDBNull(SqlDr("Description")) Then _HousingDescription = SqlDr("Description")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrievePayrollHousingAllowanceSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@HousingCode", SqlDbType.VarChar, 20).Value = _strSearch1Housing
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 20).Value = _strSearch2Housing
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermHousing
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageHousing
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermHousing
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HousingAllowance_RetrieveBySearch @HousingCode, @Name,@SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function CheckPayrollHousingAllowanceInsert(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@HousingCode", SqlDbType.VarChar, 20).Value = _HousingCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HousingAllowanceInsert_Check @HousingCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader


            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultHousing = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrievePayrollHousingAllowance(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermHousing
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageHousing
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermHousing
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HousingAllowance_Retrieve @SearchTerm, @CurrentPage, @OrderTerm"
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

    'P. Position

    Public Function CheckPositionUpdate(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PK", SqlDbType.BigInt).Value = _PkPPosition
            SqlCmd.Parameters.Add("@PositionCode", SqlDbType.VarChar, 20).Value = _PPositionCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PositionUpdate_Check @PK, @PositionCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader


            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultPPosition = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrievePPositionPK(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkPPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Position_RetrieveByPK @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("PositionCode")) Then _PPositionCode = SqlDr("PositionCode")
                If Not IsDBNull(SqlDr("PositionName")) Then _PPositionName = SqlDr("PositionName")
                If Not IsDBNull(SqlDr("Description")) Then _PPositionDescription = SqlDr("Description")
                If Not IsDBNull(SqlDr("VehicleUsage")) Then _VehiclePPosition = SqlDr("VehicleUsage")

                If Not IsDBNull(SqlDr("FkDepartmentPosition")) Then _FkDepartmentPosition = SqlDr("FkDepartmentPosition")
                If Not IsDBNull(SqlDr("FkPositionHead")) Then _FkPositionHead = SqlDr("FkPositionHead")
                If Not IsDBNull(SqlDr("FkSubordinate")) Then _FkSubordinate = SqlDr("FkSubordinate")
                If Not IsDBNull(SqlDr("DepartmentName")) Then _DepartmentPosition = SqlDr("DepartmentName")
                If Not IsDBNull(SqlDr("PositionHead")) Then _PositionHead = SqlDr("PositionHead")
                If Not IsDBNull(SqlDr("PositionSub")) Then _PositionSub = SqlDr("PositionSub")


            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CheckPositionInsert(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PPositionCode", SqlDbType.VarChar, 20).Value = _PPositionCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PositionInsert_Check @PPositionCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader


            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultPPosition = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function


    Public Function RetrievePosition(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPPosition
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePPosition
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Position_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrievePositionXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPPosition
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePPosition
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Position_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrievePositionSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PositionCode", SqlDbType.VarChar, 20).Value = _strSearch1PPosition
            SqlCmd.Parameters.Add("@PositionName", SqlDbType.VarChar, 50).Value = _strSearch2PPosition
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPPosition
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePPosition
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Position_RetrieveBySearch @PositionCode, @PositionName,@SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrievePositionSearchXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PositionCode", SqlDbType.VarChar, 20).Value = _strSearch1PPosition
            SqlCmd.Parameters.Add("@PositionName", SqlDbType.VarChar, 50).Value = _strSearch2PPosition
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPPosition
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePPosition
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Position_RetrieveBySearchXLS @PositionCode, @PositionName,@SearchTerm, @CurrentPage, @OrderTerm"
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




    'Position Allowance


    Public Function CheckPayrollPositionAllowanceUpdate(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PK", SqlDbType.BigInt).Value = _PkPosition
            SqlCmd.Parameters.Add("@PositionCode", SqlDbType.VarChar, 20).Value = _PositionCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PositionAllowanceUpdate_Check @PK, @PositionCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader


            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultPosition = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function


    Public Function RetrievePositionPK(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PositionAllowance_RetrieveByPK @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("AllowanceCode")) Then _PositionCode = SqlDr("AllowanceCode")
                If Not IsDBNull(SqlDr("AllowanceName")) Then _PositionName = SqlDr("AllowanceName")
                If Not IsDBNull(SqlDr("PositionAllowance")) Then _PositionAllowance = SqlDr("PositionAllowance")
                If Not IsDBNull(SqlDr("Description")) Then _DescripionPosition = SqlDr("Description")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function


    Public Function CheckPayrollPositionAllowanceInsert(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PositionCode", SqlDbType.VarChar, 20).Value = _PositionCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PositionAllowanceInsert_Check @PositionCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader


            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultPosition = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function


    Public Function RetrievePayrollPositionAllowance(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPosition
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePosition
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PositionAllowance_Retrieve @SearchTerm, @CurrentPage, @OrderTerm"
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


    Public Function RetrievePayrollPositionAllowanceSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PositionCode", SqlDbType.VarChar, 20).Value = _strSearch1Position
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _strSearch2Position
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPosition
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePosition
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PositionAllowance_RetrieveBySearch @PositionCode, @Name,@SearchTerm, @CurrentPage, @OrderTerm"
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




    'Tenure Allowance


    Public Function CheckPayrollTenureAllowanceUpdate(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PK", SqlDbType.BigInt).Value = _PkTenure
            SqlCmd.Parameters.Add("@TenureCode", SqlDbType.VarChar, 20).Value = _TenureCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TenureAllowanceUpdate_Check @PK, @TenureCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader


            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultTenure = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function


    Public Function RetrieveTenurePK(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTenure
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TenureAllowance_RetrieveByPK @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("AllowanceCode")) Then _TenureCode = SqlDr("AllowanceCode")
                If Not IsDBNull(SqlDr("AllowanceName")) Then _TenureName = SqlDr("AllowanceName")
                If Not IsDBNull(SqlDr("TenureAllowance")) Then _TenureAllowance = SqlDr("TenureAllowance")
                If Not IsDBNull(SqlDr("Description")) Then _TenureDescription = SqlDr("Description")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CheckPayrollTenureAllowanceInsert(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@TenureCode", SqlDbType.VarChar, 20).Value = _TenureCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TenureAllowanceInsert_Check @TenureCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader


            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultTenure = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function


    Public Function RetrievePayrollTenureAllowanceSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@TenureCode", SqlDbType.VarChar, 20).Value = _strSearch1Tenure
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _strSearch2Tenure
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermTenure
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageTenure
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermTenure
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TenureAllowance_RetrieveBySearch @TenureCode,@Name, @SearchTerm, @CurrentPage, @OrderTerm"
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


    Public Function RetrievePayrollTenureAllowance(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermTenure
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageTenure
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermTenure
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TenureAllowance_Retrieve @SearchTerm, @CurrentPage, @OrderTerm"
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


    'Other Allowance


    Public Function CheckPayrollOtherAllowanceUpdate(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PK", SqlDbType.BigInt).Value = _PkOther
            SqlCmd.Parameters.Add("@OtherCode", SqlDbType.VarChar, 20).Value = _OtherCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OtherAllowanceUpdate_Check @PK, @OtherCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader


            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultOther = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function


    Public Function RetrieveOtherPK(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkOther
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OtherAllowance_RetrieveByPK @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("AllowanceCode")) Then _OtherCode = SqlDr("AllowanceCode")
                If Not IsDBNull(SqlDr("AllowanceName")) Then _OtherName = SqlDr("AllowanceName")
                If Not IsDBNull(SqlDr("OtherAllowance")) Then _OtherAllowance = SqlDr("OtherAllowance")
                If Not IsDBNull(SqlDr("Description")) Then _OtherDescription = SqlDr("Description")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CheckPayrollOtherAllowanceInsert(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@OtherCode", SqlDbType.VarChar, 20).Value = _OtherCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OtherAllowanceInsert_Check @OtherCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader


            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultOther = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrievePayrollOtherAllowanceSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@OtherCode", SqlDbType.VarChar, 20).Value = _strSearch1Other
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _strSearch2Other
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermOther
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageOther
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermOther
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OtherAllowance_RetrieveBySearch @OtherCode,@Name, @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrievePayrollOtherAllowance(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermOther
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageOther
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermOther
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OtherAllowance_Retrieve @SearchTerm, @CurrentPage, @OrderTerm"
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


    'Meal Allowance


    Public Function CheckPayrollMealAllowanceUpdate(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PK", SqlDbType.BigInt).Value = _PkMeal
            SqlCmd.Parameters.Add("@MealCode", SqlDbType.VarChar, 20).Value = _MealCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MealAllowanceUpdate_Check @PK, @MealCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader


            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultMeal = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function


    Public Function RetrieveMealPK(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkMeal
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MealAllowance_RetrieveByPK @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("AllowanceCode")) Then _MealCode = SqlDr("AllowanceCode")
                If Not IsDBNull(SqlDr("AllowanceName")) Then _MealName = SqlDr("AllowanceName")
                If Not IsDBNull(SqlDr("MealAllowance")) Then _MealAllowance = SqlDr("MealAllowance")
                If Not IsDBNull(SqlDr("Description")) Then _MealDescription = SqlDr("Description")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function


    Public Function RetrievePayrollMealAllowance(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermmeal
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagemeal
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermmeal
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MealAllowance_Retrieve @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrievePayrollMealAllowanceSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@MealCode", SqlDbType.VarChar, 20).Value = _strSearch1Meal
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _strSearch2Meal
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermmeal
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagemeal
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermmeal
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MealAllowance_RetrieveBySearch @MealCode, @Name,@SearchTerm, @CurrentPage, @OrderTerm"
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


    Public Function CheckPayrollMealAllowanceInsert(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@MealCode", SqlDbType.VarChar, 20).Value = _MealCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MealAllowanceInsert_Check @MealCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader


            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultMeal = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    'holiday

    Public Function RetrieveHolidayView(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Holiday_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveAttendanceForm(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermAttedance
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageAttedance
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermAttedance
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AttendanceForm_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveAttendanceFormSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@AttendanceDate", SqlDbType.VarChar, 12).Value = _strSearch1Attedance
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermAttedance
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageAttedance
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AttendanceForm_RetrieveBySearch @AttendanceDate, @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveAttendanceForm(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkAttedance
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AttendanceForm_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                'If Not IsDBNull(SqlDr("PkTableAttendanceHeader")) Then _PkAttedance = SqlDr("PkTableAttendanceHeader")
                If Not IsDBNull(SqlDr("InputDate")) Then _AttendanceDate = SqlDr("InputDate")
                If Not IsDBNull(SqlDr("CreatorBy")) Then _CreatorByAttedance = SqlDr("CreatorBy")
                If Not IsDBNull(SqlDr("CreatorDate")) Then _CreatorDate = SqlDr("CreatorDate")
                If Not IsDBNull(SqlDr("Fk_EditorUser")) Then _LastEditorBy = SqlDr("Fk_EditorUser")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDate = SqlDr("LastEditorDate")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveHolidayViewSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "Holiday_RetrieveBySearch @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveAttendanceDetailData(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermAttedance
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageAttedance
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermAttedance
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AttendanceFormDetail_RetrieveAllNew @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveHolidayViewXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Holiday_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function CheckHoliday(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@HolidayCode", SqlDbType.VarChar, 100).Value = _HolidayCode
            'SqlCmd.Parameters.Add("@HolidayName", SqlDbType.VarChar, 100).Value = _HolidayName
            'SqlCmd.Parameters.Add("@HolidayDate", SqlDbType.DateTime).Value = _HolidayDate
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Holiday_Check @HolidayCode"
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
    Public Function CheckHolidayDate(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            'SqlCmd.Parameters.Add("@HolidayCode", SqlDbType.VarChar, 100).Value = _HolidayCode
            'SqlCmd.Parameters.Add("@HolidayName", SqlDbType.VarChar, 100).Value = _HolidayName
            SqlCmd.Parameters.Add("@HolidayDate", SqlDbType.DateTime).Value = _HolidayDate
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Holiday_CheckDate @HolidayDate"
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

    Public Function RetrieveHolidayPK(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkHoliday
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Holiday_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("HolidayCode")) Then _HolidayCode = SqlDr("HolidayCode")
                If Not IsDBNull(SqlDr("HolidayName")) Then _HolidayName = SqlDr("HolidayName")
                If Not IsDBNull(SqlDr("HolidayDate")) Then _HolidayDate = SqlDr("HolidayDate")
                If Not IsDBNull(SqlDr("MassLeave")) Then _IsPublicHoliday = SqlDr("MassLeave")
                If Not IsDBNull(SqlDr("Description")) Then _DescriptionHoliday = SqlDr("Description")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveEmployeeAllPopUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "EmployeePopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveEmployeeNamePopUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "EmployeePopUpAll_RetrieveName @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveEmployeeNameSearchPopUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "EmployeePopUpAll_RetrieveNameSearch @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveEmployeeAllPopUpPlant(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "EmployeePopUpAll_RetrieveAllPlant @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveEmployeeSearchPopUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "EmployeePopUpAllSearch_RetrieveName @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveEmployeeSearchPopUpPlant(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "Employee_SearchPlant @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrievePayrollMealAllowance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkMeal
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PayrollmealAllowance_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("MealCode")) Then _MealCode = SqlDr("MaintenanceCode")
                If Not IsDBNull(SqlDr("Description")) Then _Description = SqlDr("Description")
                If Not IsDBNull(SqlDr("ValueAllowance")) Then _MealAllowance = SqlDr("ValueAllowance")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CheckEmployeeOvertimeExist(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            If _bolRequestForMe = True Then
                SqlCmd.Parameters.Add("@CreatorBy", SqlDbType.BigInt).Value = _CreatorByOvertime
            Else
                SqlCmd.Parameters.Add("@CreatorBy", SqlDbType.BigInt).Value = ""
            End If
            SqlCmd.Parameters.Add("@PlantoStartOvertime", SqlDbType.DateTime).Value = _PlantoStartOvertime
            SqlCmd.Parameters.Add("@PlantoEndOvertime", SqlDbType.DateTime).Value = _PlantoEndOvertime
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Overtime_Check @CreatorBy, @PlantoStartOvertime, @PlantoEndOvertime"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultOvertime = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function HRD_OvertimeForm_GetLastRunningNumber(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@HRDForm", SqlDbType.VarChar, 10).Value = _FkPlantOvertime
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Overtime_GetLastRunningNumber @HRDForm"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultOvertime1 = SqlDr("Result")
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
    'Working Hour'
    Public Function CreateWorkingHour(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim Sqldr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            'SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 20).Value = _WorkingCode
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _WorkingDate
            SqlCmd.Parameters.Add("@FkDepartment", SqlDbType.BigInt).Value = _FkDepartmentWorking
            SqlCmd.Parameters.Add("@Period", SqlDbType.VarChar, 10).Value = _Period
            SqlCmd.Parameters.Add("@Desc", SqlDbType.VarChar, -1).Value = _DescriptionWorking
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByWorking

            SqlCmd.CommandText = "WorkingHour_Insert @Date,@FkDepartment,@Period,@Desc,@PIC"
            SqlCmd.Connection = SqlConn
            Sqldr = SqlCmd.ExecuteReader()

            While Sqldr.Read
                If Not IsDBNull(Sqldr("Result")) Then _PkWorking = Sqldr("Result")
            End While

            Sqldr.Close()

            If _Period = "1-15" Then
                For i As Integer = 0 To _dtWorking.Rows.Count - 1
                    If Not String.IsNullOrEmpty(_dtWorking.Rows(i).Item("DateWork1").ToString) Then
                        SqlCmd.Parameters.Clear()
                        SqlCmd.Parameters.Add("@Fk", SqlDbType.BigInt).Value = _PkWorking
                        SqlCmd.Parameters.Add("@Work1", SqlDbType.Int).Value = _dtWorking.Rows(i).Item("DateWork1").ToString
                        SqlCmd.Parameters.Add("@Work2", SqlDbType.Int).Value = _dtWorking.Rows(i).Item("DateWork2").ToString
                        SqlCmd.Parameters.Add("@Work3", SqlDbType.Int).Value = _dtWorking.Rows(i).Item("DateWork3").ToString
                        SqlCmd.Parameters.Add("@Work4", SqlDbType.Int).Value = _dtWorking.Rows(i).Item("DateWork4").ToString
                        SqlCmd.Parameters.Add("@Work5", SqlDbType.Int).Value = _dtWorking.Rows(i).Item("DateWork5").ToString
                        SqlCmd.Parameters.Add("@Work6", SqlDbType.Int).Value = _dtWorking.Rows(i).Item("DateWork6").ToString
                        SqlCmd.Parameters.Add("@Work7", SqlDbType.Int).Value = _dtWorking.Rows(i).Item("DateWork7").ToString
                        SqlCmd.Parameters.Add("@Work8", SqlDbType.Int).Value = _dtWorking.Rows(i).Item("DateWork8").ToString
                        SqlCmd.Parameters.Add("@Work9", SqlDbType.Int).Value = _dtWorking.Rows(i).Item("DateWork9").ToString
                        SqlCmd.Parameters.Add("@Work10", SqlDbType.Int).Value = _dtWorking.Rows(i).Item("DateWork10").ToString
                        SqlCmd.Parameters.Add("@Work11", SqlDbType.Int).Value = _dtWorking.Rows(i).Item("DateWork11").ToString
                        SqlCmd.Parameters.Add("@Work12", SqlDbType.Int).Value = _dtWorking.Rows(i).Item("DateWork12").ToString
                        SqlCmd.Parameters.Add("@Work13", SqlDbType.Int).Value = _dtWorking.Rows(i).Item("DateWork13").ToString
                        SqlCmd.Parameters.Add("@Work14", SqlDbType.Int).Value = _dtWorking.Rows(i).Item("DateWork14").ToString
                        SqlCmd.Parameters.Add("@Work15", SqlDbType.Int).Value = _dtWorking.Rows(i).Item("DateWork15").ToString
                        SqlCmd.Parameters.Add("@Total", SqlDbType.Int).Value = _dtWorking.Rows(i).Item("Total").ToString

                        SqlCmd.CommandType = CommandType.Text
                        SqlCmd.CommandText = "WorkingHourDay_Insert @Fk,@Work1, @Work2, @Work3, @Work4, @Work5, @Work6, @Work7,@Work8,@Work9,@Work10,@Work11,@Work12,@Work13,@Work14,@Work15,@Total"
                        SqlCmd.Connection = SqlConn
                        SqlCmd.ExecuteNonQuery()
                    End If
                Next
            ElseIf _Period = "16-31" Then
                For i As Integer = 0 To _dtWorking1.Rows.Count - 1
                    If Not String.IsNullOrEmpty(_dtWorking1.Rows(i).Item("DateWork16").ToString) Then
                        SqlCmd.Parameters.Clear()
                        SqlCmd.Parameters.Add("@Fk", SqlDbType.BigInt).Value = _PkWorking
                        SqlCmd.Parameters.Add("@Work16", SqlDbType.Int).Value = _dtWorking1.Rows(i).Item("DateWork16").ToString
                        SqlCmd.Parameters.Add("@Work17", SqlDbType.Int).Value = _dtWorking1.Rows(i).Item("DateWork17").ToString
                        SqlCmd.Parameters.Add("@Work18", SqlDbType.Int).Value = _dtWorking1.Rows(i).Item("DateWork18").ToString
                        SqlCmd.Parameters.Add("@Work19", SqlDbType.Int).Value = _dtWorking1.Rows(i).Item("DateWork19").ToString
                        SqlCmd.Parameters.Add("@Work20", SqlDbType.Int).Value = _dtWorking1.Rows(i).Item("DateWork20").ToString
                        SqlCmd.Parameters.Add("@Work21", SqlDbType.Int).Value = _dtWorking1.Rows(i).Item("DateWork21").ToString
                        SqlCmd.Parameters.Add("@Work22", SqlDbType.Int).Value = _dtWorking1.Rows(i).Item("DateWork22").ToString
                        SqlCmd.Parameters.Add("@Work23", SqlDbType.Int).Value = _dtWorking1.Rows(i).Item("DateWork23").ToString
                        SqlCmd.Parameters.Add("@Work24", SqlDbType.Int).Value = _dtWorking1.Rows(i).Item("DateWork24").ToString
                        SqlCmd.Parameters.Add("@Work25", SqlDbType.Int).Value = _dtWorking1.Rows(i).Item("DateWork25").ToString
                        SqlCmd.Parameters.Add("@Work26", SqlDbType.Int).Value = _dtWorking1.Rows(i).Item("DateWork26").ToString
                        SqlCmd.Parameters.Add("@Work27", SqlDbType.Int).Value = _dtWorking1.Rows(i).Item("DateWork27").ToString
                        SqlCmd.Parameters.Add("@Work28", SqlDbType.Int).Value = _dtWorking1.Rows(i).Item("DateWork28").ToString
                        SqlCmd.Parameters.Add("@Work29", SqlDbType.Int).Value = _dtWorking1.Rows(i).Item("DateWork29").ToString
                        SqlCmd.Parameters.Add("@Work30", SqlDbType.Int).Value = _dtWorking1.Rows(i).Item("DateWork30").ToString
                        SqlCmd.Parameters.Add("@Work31", SqlDbType.Int).Value = _dtWorking1.Rows(i).Item("DateWork31").ToString
                        SqlCmd.Parameters.Add("@Total1", SqlDbType.Int).Value = _dtWorking1.Rows(i).Item("Total").ToString
                        SqlCmd.CommandType = CommandType.Text
                        SqlCmd.CommandText = "WorkingHourDay16_31_Insert @Fk,@Work16,@Work17,@Work18,@Work19,@Work20,@Work21,@Work22,@Work23,@Work24,@Work25,@Work26,@Work27,@Work28,@Work29,@Work30,@Work31,@Total1"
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
    'Attedance'
    Public Function CreateAttendance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@AttendanceDate", SqlDbType.DateTime).Value = _AttendanceDate
            SqlCmd.Parameters.Add("@CreatorBy", SqlDbType.VarChar, 20).Value = _CreatorByAttedance
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByAttedance
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AttendanceHeader_Insert @AttendanceDate, @CreatorBy,@PIC "
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader()

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkAttedance = SqlDr("Result")
            End While

            SqlDr.Close()

            For i As Integer = 0 To _dtDetailAttedance.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkTableAttendanceHeader", SqlDbType.BigInt).Value = _PkAttedance
                SqlCmd.Parameters.Add("@ACNo", SqlDbType.VarChar, 50).Value = _dtDetailAttedance.Rows(i).Item("ACNo").ToString
                SqlCmd.Parameters.Add("@EmployeeName", SqlDbType.VarChar, 100).Value = _dtDetailAttedance.Rows(i).Item("EmployeeName").ToString
                SqlCmd.Parameters.Add("@AttendanceDate", SqlDbType.DateTime).Value = _dtDetailAttedance.Rows(i).Item("AttendanceDate")
                'SqlCmd.Parameters.Add("@AttendanceDateEmployee", SqlDbType.DateTime).Value = CDate(_AttendanceDate.ToString("dd-MMM-yyyy") & " " & _dtDetail.Rows(i).Item("AttendanceDateEmployee").ToString)
                SqlCmd.Parameters.Add("@TimeTable", SqlDbType.VarChar, 50).Value = _dtDetailAttedance.Rows(i).Item("TimeTable").ToString
                'ClockIn = _dtDetail.Rows(i).Item("AttendanceDate").ToString() & " " & _dtDetail.Rows(i).Item("ClockIn").ToString()
                SqlCmd.Parameters.Add("@ClockIn", SqlDbType.DateTimeOffset).Value = _dtDetailAttedance.Rows(i).Item("ClockIn")
                SqlCmd.Parameters.Add("@ClockOut", SqlDbType.DateTimeOffset).Value = _dtDetailAttedance.Rows(i).Item("ClockOut")
                SqlCmd.Parameters.Add("@MinutesOfLate", SqlDbType.VarChar, 20).Value = _dtDetailAttedance.Rows(i).Item("MinutesOfLate").ToString
                SqlCmd.Parameters.Add("@Absent", SqlDbType.VarChar, 10).Value = _dtDetailAttedance.Rows(i).Item("AbsentEmployee").ToString
                SqlCmd.Parameters.Add("@Exception", SqlDbType.VarChar, 50).Value = _dtDetailAttedance.Rows(i).Item("Exception").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "AttendanceDetail_Insert @FkTableAttendanceHeader, @ACNo, @EmployeeName, @AttendanceDate,@TimeTable, @ClockIn, @ClockOut, @MinutesOfLate, @Absent, @Exception "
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

    Public Function UpdateAttendance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@AttendanceDate", SqlDbType.DateTime).Value = _AttendanceDate
            SqlCmd.Parameters.Add("@CreatorBy", SqlDbType.VarChar, 20).Value = _CreatorByAttedance
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByAttedance
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AttendanceHeader_Insert @AttendanceDate, @CreatorBy, @PIC"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader()

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkAttedance = SqlDr("Result")
            End While

            SqlDr.Close()

            For i As Integer = 0 To _dtDetailAttedance.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkTableAttendanceHeader", SqlDbType.BigInt).Value = _PkAttedance
                SqlCmd.Parameters.Add("@ACNo", SqlDbType.VarChar, 50).Value = _dtDetailAttedance.Rows(i).Item("ACNo").ToString
                SqlCmd.Parameters.Add("@EmployeeName", SqlDbType.VarChar, 100).Value = _dtDetailAttedance.Rows(i).Item("EmployeeName").ToString
                SqlCmd.Parameters.Add("@AttendanceDate", SqlDbType.DateTime).Value = _dtDetailAttedance.Rows(i).Item("AttendanceDate")
                'SqlCmd.Parameters.Add("@AttendanceDateEmployee", SqlDbType.DateTime).Value = CDate(_AttendanceDate.ToString("dd-MMM-yyyy") & " " & _dtDetail.Rows(i).Item("AttendanceDateEmployee").ToString)
                SqlCmd.Parameters.Add("@TimeTable", SqlDbType.VarChar, 50).Value = _dtDetailAttedance.Rows(i).Item("TimeTable").ToString
                'ClockIn = _dtDetail.Rows(i).Item("AttendanceDate").ToString() & " " & _dtDetail.Rows(i).Item("ClockIn").ToString()
                SqlCmd.Parameters.Add("@ClockIn", SqlDbType.DateTimeOffset).Value = _dtDetailAttedance.Rows(i).Item("ClockIn")
                SqlCmd.Parameters.Add("@ClockOut", SqlDbType.DateTimeOffset).Value = _dtDetailAttedance.Rows(i).Item("ClockOut")
                SqlCmd.Parameters.Add("@MinutesOfLate", SqlDbType.VarChar, 20).Value = _dtDetailAttedance.Rows(i).Item("MinutesOfLate").ToString
                SqlCmd.Parameters.Add("@Absent", SqlDbType.VarChar, 10).Value = _dtDetailAttedance.Rows(i).Item("AbsentEmployee").ToString
                SqlCmd.Parameters.Add("@Exception", SqlDbType.VarChar, 50).Value = _dtDetailAttedance.Rows(i).Item("Exception").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "AttendanceDetail_Insert @FkTableAttendanceHeader, @ACNo, @EmployeeName, @AttendanceDate,@TimeTable, @ClockIn, @ClockOut, @MinutesOfLate, @Absent, @Exception "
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
    'Overtime'
    Public Function CheckBasicSalaryForOvertime(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        SqlCmd.Parameters.Add("@Fk_MsEmployee", SqlDbType.VarChar, 20).Value = _FkEmployee
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CheckBasicSalaryforOvertime @Fk_MsEmployee"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultOvertime = SqlDr("Result")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try

    End Function
    Public Function CreateOvertimeForm(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@No", SqlDbType.VarChar, 20).Value = _CodeOvertime
            ' SqlCmd.Parameters.Add("@Fk_MsEmployee", SqlDbType.VarChar, 20).Value = _FkEmployee
            SqlCmd.Parameters.Add("@NikOvertime", SqlDbType.VarChar, 20).Value = _NIKOvertime
            SqlCmd.Parameters.Add("@DateOvertime", SqlDbType.DateTime).Value = _DateOvetime
            SqlCmd.Parameters.Add("@NameOvertime", SqlDbType.VarChar, 50).Value = _NameOvertime
            SqlCmd.Parameters.Add("@PositionOvertime", SqlDbType.BigInt).Value = _FkPositionOvertime
            SqlCmd.Parameters.Add("@DeptOvertime", SqlDbType.BigInt).Value = _FkDepartmentOvertime
            SqlCmd.Parameters.Add("@PlantOvertime", SqlDbType.BigInt).Value = _FkPlantOvertime
            'SqlCmd.Parameters.Add("@RealizationStartingOvertime", SqlDbType.DateTime).Value = _RealizationStartingOvertime
            'SqlCmd.Parameters.Add("@RealizationEndingOvertime", SqlDbType.DateTime).Value = _RealizationEndingOvertime
            'SqlCmd.Parameters.Add("@RealizationTotalOvertimeHour", SqlDbType.Int).Value = _RealizationTotalOvertimeHour
            'SqlCmd.Parameters.Add("@RequestForMe", SqlDbType.Bit).Value = _bolRequestForMe
            'SqlCmd.Parameters.Add("@RequestForOthers", SqlDbType.Bit).Value = _bolRequestForOthers
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByOvertime
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionOvertime

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Overtime_Insert @No, @NikOvertime,@DateOvertime, @NameOvertime, @PositionOvertime,@DeptOvertime,@PlantOvertime,@PIC,@PICPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkOvertime = Convert.ToInt64(SqlDr("Result"))
            End While

            SqlDr.Close()

            If _PkOvertime = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If


            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@FkOvertime", SqlDbType.BigInt).Value = _PkOvertime
            SqlCmd.Parameters.Add("@TaskDetails", SqlDbType.VarChar, -1).Value = _TaskDetails
            SqlCmd.Parameters.Add("@PlantoStartOvertime", SqlDbType.DateTime).Value = _PlantoStartOvertime
            SqlCmd.Parameters.Add("@PlantoEndOvertime", SqlDbType.DateTime).Value = _PlantoEndOvertime
            SqlCmd.Parameters.Add("@TypeOvertime", SqlDbType.VarChar, 50).Value = _TypeOvertimeValue
            SqlCmd.Parameters.Add("@TotalPlanHourofOvertime", SqlDbType.Int).Value = _TotalPlanHourofOvertime
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OvertimeDetail_Insert @FkOvertime, @TaskDetails, @PlantoStartOvertime, @PlantoEndOvertime, @TypeOvertime,@TotalPlanHourofOvertime"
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
    Public Function CreateVehicleUsage(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@UsageCode", SqlDbType.VarChar, 20).Value = _UsageCode
            SqlCmd.Parameters.Add("@UsageDate", SqlDbType.VarChar, 100).Value = _UsageName
            SqlCmd.Parameters.Add("@FkUsageEmployee", SqlDbType.BigInt).Value = _FKUsageEmployee
            'SqlCmd.Parameters.Add("@UsageEmployee", SqlDbType.VarChar, 100).Value = _EmployeeUsage
            SqlCmd.Parameters.Add("@Purpose", SqlDbType.VarChar, -1).Value = _Purpose
            SqlCmd.Parameters.Add("@Necessary", SqlDbType.VarChar, -1).Value = _Destination
            SqlCmd.Parameters.Add("@FkVehicle", SqlDbType.BigInt).Value = _FkVehicle
            SqlCmd.Parameters.Add("@FkDriver", SqlDbType.BigInt).Value = _FkDriver
            'SqlCmd.Parameters.Add("@NoReg", SqlDbType.VarChar, 50).Value = _NoReg
            SqlCmd.Parameters.Add("@Leave", SqlDbType.DateTime).Value = _Leave
            SqlCmd.Parameters.Add("@StartKM", SqlDbType.Int).Value = _StartKM
            SqlCmd.Parameters.Add("@Arrived", SqlDbType.DateTime).Value = _Arrived
            ' SqlCmd.Parameters.Add("@EndKM", SqlDbType.Int).Value = _EndKM
            SqlCmd.Parameters.Add("@EndKM", SqlDbType.BigInt).Value = _EndKM
            SqlCmd.Parameters.Add("@DescriptionUsage", SqlDbType.VarChar, -1).Value = _DescriptionVehicleUsage
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByUsage
            'SqlCmd.Parameters.Add("@NoPol", SqlDbType.BigInt).Value = _PICByUsage
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VehicleUsage_Insert @UsageCode, @UsageDate, @FkUsageEmployee,@Purpose,@Necessary,@FkVehicle,@FkDriver,@Leave,@StartKM,@Arrived,@EndKM,@DescriptionUsage,@PIC"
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
    Public Function CreatePremiAllowance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PremiAllowanceCode", SqlDbType.VarChar, 100).Value = _PremiAllowanceCode
            SqlCmd.Parameters.Add("@PremiAllowanceName", SqlDbType.VarChar, 100).Value = _PremiAllowanceName
            SqlCmd.Parameters.Add("@ValuePremiAllowance", SqlDbType.Money).Value = _ValuePremiAllowance
            SqlCmd.Parameters.Add("@DescriptionPremiAllowance", SqlDbType.VarChar, -1).Value = _DescriptionPremiAllowance
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByPremiAllowance
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PremiAllowance_Insert @PremiAllowanceCode, @PremiAllowanceName, @ValuePremiAllowance, @DescriptionPremiAllowance, @PIC"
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

    Public Function CreateTransportAllowance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@TransportAllowanceCode", SqlDbType.VarChar, 100).Value = _TransportAllowanceCode
            SqlCmd.Parameters.Add("@TransportAllowanceName", SqlDbType.VarChar, 100).Value = _TransportAllowanceName
            SqlCmd.Parameters.Add("@ValueTransportAllowance", SqlDbType.Money).Value = _ValueTransportAllowance
            SqlCmd.Parameters.Add("@DescriptionTransportAllowance", SqlDbType.VarChar, -1).Value = _DescripionTransportAllowance
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByTransportAllowance
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TransportAllowance_Insert @TransportAllowanceCode, @TransportAllowanceName, @ValueTransportAllowance, @DescriptionTransportAllowance, @PIC"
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
    'Shift'
    Public Function CreateShift(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@ShiftCode", SqlDbType.VarChar, 20).Value = _ShiftCode
            SqlCmd.Parameters.Add("@ShiftName", SqlDbType.VarChar, 30).Value = _ShiftType
            SqlCmd.Parameters.Add("@StartTime", SqlDbType.DateTime).Value = _ShiftStartDate
            SqlCmd.Parameters.Add("@EndTime", SqlDbType.DateTime).Value = _ShiftEndDate
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionShift
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByShift
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Shift_Insert @ShiftCode,@ShiftName,@StartTime,@EndTime,@Description, @PIC"
            SqlCmd.Connection = SqlConn
            'SqlCmd.ExecuteNonQuery()
            SqlDr = SqlCmd.ExecuteReader

            SqlDr.Read()
            _PKShift = SqlDr("PK").ToString()
            SqlDr.Close()
            SqlTransc.Commit()

            'SqlCmd.CommandType = CommandType.Text
            'SqlCmd.CommandText = "Employee_Insert @EmpCode, @EmpName,@COA,@FkPosition,@FkBranch,@FkDepartment,@FkShift,@EmpGrade,@Email,@FkSupervisor,@FkManager,@EmpLocation,@EmpBirthPlace,@TaxStatus,@MaritalStatusEmp,@EmpGender,@EmpStatus,@EmpStatusResign,@EmpCashLoan,@EmpLabourUnion,@EmpHouseStatus,@EmpReligion,@EmpAddressKTP,@EmpKTPNo,@EmpBPJSNo,@EmpNPWPNo,@EmpAccountNo,@MobilePhone,@Height,@EmpHobby,@EmpPhotoName,@EmpPhotoByte,@EmpDateStart,@EmpBirthDate,@EmpNationality,@EmpAddress,@EmpSIMNo,@EmpJamsostekNo,@FkBank,@EmpAccountName,@EmpPhone,@Weight,@DescriptionEmp,@PIC"
            'SqlCmd.Connection = SqlConn
            'SqlDr = SqlCmd.ExecuteReader

            'SqlDr.Read()
            '_PkEmployee = SqlDr("PK").ToString()
            'SqlDr.Close()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    'Employee Mutasion'
    Public Function CreateApplication(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _CodeApplication
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _DateApplication
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _NameApplication
            SqlCmd.Parameters.Add("@Title1", SqlDbType.VarChar, 100).Value = _Tittle1
            SqlCmd.Parameters.Add("@FkPlant", SqlDbType.BigInt).Value = _FkPlantMutasion
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _DescriptionApplication
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByApplication
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionMutasion


            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDEmployeeMutasion_Insert @Code,@Date,@FkEmployee,@Title1,@FkPlant,@Description,@PIC,@PICPosition"

            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PKApplication = Convert.ToInt64(SqlDr("Result"))
            End While
            SqlDr.Close()

            If _PKApplication = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _PKApplication
            SqlCmd.Parameters.Add("@NIK", SqlDbType.VarChar, 30).Value = _NIKMutasion
            SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _Department
            SqlCmd.Parameters.Add("@FkCoa", SqlDbType.BigInt).Value = _PositionApplication
            'SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByApplication
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDEmployeeMutasion_InsertDetail @FkBranch,@NIK,@FkBank,@FkCoa"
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
    'Leave Request'
    Public Function CreateLeaveRequest(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 20).Value = _CodeLeaveRequest
            SqlCmd.Parameters.Add("@DateLR", SqlDbType.DateTime).Value = _DateLeaveRequest
            SqlCmd.Parameters.Add("@LeaveType", SqlDbType.BigInt).Value = _LeaveType
            SqlCmd.Parameters.Add("@SpecialLeaveType", SqlDbType.BigInt).Value = _SpecialLeaveType
            SqlCmd.Parameters.Add("@EmpCode", SqlDbType.VarChar, 20).Value = _CodeEmployeeLeaveRequest
            SqlCmd.Parameters.Add("@AnnualLeaveRemaining", SqlDbType.Decimal).Value = _AnnualLeaveRemaining
            SqlCmd.Parameters.Add("@FkName", SqlDbType.BigInt).Value = _FkNameLeaveRequest
            SqlCmd.Parameters.Add("@FkDepartment", SqlDbType.BigInt).Value = _FkDepartmentLeaveRequest
            SqlCmd.Parameters.Add("@MobilePhone", SqlDbType.VarChar, 15).Value = _PhoneLeaveRequest
            SqlCmd.Parameters.Add("@LeaveTaken", SqlDbType.Decimal).Value = _LeaveTaken
            SqlCmd.Parameters.Add("@LeaveReason", SqlDbType.VarChar, 200).Value = _LeaveReason
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByLeaveRequest
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionLeaveRequest
            SqlCmd.Parameters.Add("@isHalfDay", SqlDbType.Bit).Value = _isHalfDays
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDLeaveRequest_Insert @Code,@DateLR,@LeaveType,@SpecialLeaveType,@EmpCode,@AnnualLeaveRemaining,@FkName,@FkDepartment,@MobilePhone,@LeaveTaken,@LeaveReason,@PIC,@PICPosition,@isHalfDay"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PKLeaveRequest = Convert.ToInt64(SqlDr("Result"))
            End While
            SqlDr.Close()

            If _PKLeaveRequest = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@FkLeave", SqlDbType.BigInt).Value = _PKLeaveRequest
            SqlCmd.Parameters.Add("@LeaveStartDate", SqlDbType.DateTime).Value = _LeaveStartDate
            SqlCmd.Parameters.Add("@LeaveEndDate", SqlDbType.DateTime).Value = _LeaveEndDate
            SqlCmd.Parameters.Add("@ReplacementDuringLeave", SqlDbType.VarChar, 50).Value = _ReplacementDuringLeave
            'SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByLeaveRequest
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDLeaveRequest_InsertDetail @FkLeave,@LeaveStartDate,@LeaveEndDate,@ReplacementDuringLeave"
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
    'Utility'
    Public Function Createutility(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 20).Value = _CodeLeaveRequest
            SqlCmd.Parameters.Add("@DateLR", SqlDbType.DateTime).Value = _DateLeaveRequest
            SqlCmd.Parameters.Add("@LeaveType", SqlDbType.BigInt).Value = _LeaveType
            SqlCmd.Parameters.Add("@SpecialLeaveType", SqlDbType.BigInt).Value = _SpecialLeaveType
            SqlCmd.Parameters.Add("@EmpCode", SqlDbType.VarChar, 20).Value = _CodeEmployeeLeaveRequest
            ' SqlCmd.Parameters.Add("@AnnualLeaveRemaining", SqlDbType.Decimal).Value = 0
            SqlCmd.Parameters.Add("@AnnualLeaveRemaining", SqlDbType.Decimal).Value = _AnnualLeaveRemaining
            SqlCmd.Parameters.Add("@FkName", SqlDbType.BigInt).Value = _FkNameLeaveRequest
            SqlCmd.Parameters.Add("@FkDepartment", SqlDbType.BigInt).Value = _FkDepartmentLeaveRequest
            SqlCmd.Parameters.Add("@MobilePhone", SqlDbType.VarChar, 20).Value = ""
            SqlCmd.Parameters.Add("@LeaveTaken", SqlDbType.Decimal).Value = 0
            SqlCmd.Parameters.Add("@LeaveReason", SqlDbType.VarChar, 200).Value = ""
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByLeaveRequest
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionLeaveRequest
            SqlCmd.Parameters.Add("@isHalfDay", SqlDbType.Bit).Value = _isHalfDays
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDLeaveRequest_Insert @Code,@DateLR,@LeaveType,@SpecialLeaveType,@EmpCode,@AnnualLeaveRemaining,@FkName,@FkDepartment,@MobilePhone,@LeaveTaken,@LeaveReason,@PIC,@PICPosition,@isHalfDay"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PKLeaveRequest = Convert.ToInt64(SqlDr("Result"))
            End While
            SqlDr.Close()

            If _PKLeaveRequest = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@FkLeaveRequest", SqlDbType.BigInt).Value = _PKLeaveRequest
            SqlCmd.Parameters.Add("@DateChange", SqlDbType.DateTime).Value = _DateChange
            SqlCmd.Parameters.Add("@DateReplace", SqlDbType.DateTime).Value = _DateReplace
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDUtility_Insert @FkLeaveRequest,@DateChange,@DateReplace"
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
    Public Function CreateHoliday(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@HolidayCode", SqlDbType.VarChar, 100).Value = _HolidayCode
            SqlCmd.Parameters.Add("@HolidayName", SqlDbType.VarChar, 100).Value = _HolidayName
            SqlCmd.Parameters.Add("@HolidayDate", SqlDbType.DateTime).Value = _HolidayDate
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionHoliday
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBy
            SqlCmd.Parameters.Add("@IsPublicCustCat", SqlDbType.Bit).Value = _IsPublicHoliday
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Holiday_Insert @HolidayCode,@HolidayName, @HolidayDate, @Description, @PIC, @IsPublicCustCat "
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

    'Employee

    Public Function CreateEmployee(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@EmpCode", SqlDbType.VarChar, 20).Value = _Code
            SqlCmd.Parameters.Add("@EmpName", SqlDbType.VarChar, 50).Value = _Name
            SqlCmd.Parameters.Add("@COA", SqlDbType.BigInt).Value = _Fk_MsCOAEmployee
            SqlCmd.Parameters.Add("@FkPosition", SqlDbType.BigInt).Value = _FkPosition
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _Fk_Branch
            SqlCmd.Parameters.Add("@FkDepartment", SqlDbType.BigInt).Value = _FKDepartment
            SqlCmd.Parameters.Add("@FkShift", SqlDbType.BigInt).Value = _Fk_Shift
            'SqlCmd.Parameters.Add("@Rotation", SqlDbType.Bit).Value = _Rotation
            SqlCmd.Parameters.Add("@EmpGrade", SqlDbType.Int).Value = _Grade
            SqlCmd.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = _Email
            SqlCmd.Parameters.Add("@FkSupervisor", SqlDbType.BigInt).Value = _FkSupervisor
            SqlCmd.Parameters.Add("@FkManager", SqlDbType.BigInt).Value = _FkManager
            SqlCmd.Parameters.Add("@EmpLocation", SqlDbType.VarChar, 20).Value = _Location
            SqlCmd.Parameters.Add("@EmpBirthPlace", SqlDbType.VarChar, 50).Value = _BirthPlace
            SqlCmd.Parameters.Add("@TaxStatus", SqlDbType.VarChar, 2).Value = _TaxStatus
            SqlCmd.Parameters.Add("@MaritalStatusEmp", SqlDbType.VarChar, 50).Value = _MaritalStatus
            SqlCmd.Parameters.Add("@EmpGender", SqlDbType.Bit).Value = _Gender
            SqlCmd.Parameters.Add("@EmpStatus", SqlDbType.Bit).Value = _EmpStatus
            SqlCmd.Parameters.Add("@EmpStatusResign", SqlDbType.Bit).Value = _EmpStatusResign
            SqlCmd.Parameters.Add("@EmpCashLoan", SqlDbType.Decimal).Value = _EmpCashLoan
            SqlCmd.Parameters.Add("@EmpLabourUnion", SqlDbType.Bit).Value = _EmpLabourUnion
            SqlCmd.Parameters.Add("@EmpHouseStatus", SqlDbType.VarChar, 50).Value = _HouseStatus
            SqlCmd.Parameters.Add("@EmpReligion", SqlDbType.VarChar, 50).Value = _Religion
            SqlCmd.Parameters.Add("@EmpAddressKTP", SqlDbType.VarChar, 50).Value = _AddressKTP
            SqlCmd.Parameters.Add("@EmpKTPNo", SqlDbType.VarChar, 20).Value = _KTPNo
            SqlCmd.Parameters.Add("@EmpBPJSNo", SqlDbType.VarChar, 20).Value = _BPJSNo
            SqlCmd.Parameters.Add("@EmpNPWPNo", SqlDbType.VarChar, 20).Value = _NPWPNo
            SqlCmd.Parameters.Add("@EmpAccountNo", SqlDbType.VarChar, 50).Value = _AccountNo
            SqlCmd.Parameters.Add("@MobilePhone", SqlDbType.VarChar, 20).Value = _MobilePhone
            SqlCmd.Parameters.Add("@Height", SqlDbType.Int).Value = _Height
            SqlCmd.Parameters.Add("@EmpHobby", SqlDbType.VarChar, 50).Value = _Hobby
            SqlCmd.Parameters.Add("@EmpPhotoName", SqlDbType.VarChar, 50).Value = _Photo.Rows(0).Item("PhotoName")
            'SqlCmd.Parameters.Add("@EmpPhotoByte", SqlDbType.Binary).Value = _Photo.Rows(0).Item("Foto") Comment by rano 16-05-2024, change save to file folder
            SqlCmd.Parameters.Add("@EmpDateStart", SqlDbType.Date).Value = _DateStart
            SqlCmd.Parameters.Add("@EmpBirthDate", SqlDbType.Date).Value = _BirthDate
            SqlCmd.Parameters.Add("@EmpNationality", SqlDbType.Bit).Value = _Nationality
            SqlCmd.Parameters.Add("@EmpAddress", SqlDbType.VarChar, 50).Value = _Address
            SqlCmd.Parameters.Add("@EmpSIMNo", SqlDbType.VarChar, 20).Value = _SIMNo
            SqlCmd.Parameters.Add("@EmpJamsostekNo", SqlDbType.VarChar, 20).Value = _JamsostekNo
            SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _FkBank
            SqlCmd.Parameters.Add("@EmpAccountName", SqlDbType.VarChar, 50).Value = _AccountName
            SqlCmd.Parameters.Add("@EmpPhone", SqlDbType.VarChar, 20).Value = _Phone
            SqlCmd.Parameters.Add("@Weight", SqlDbType.Int).Value = _Weight
            SqlCmd.Parameters.Add("@DescriptionEmp", SqlDbType.VarChar, -1).Value = _DescriptionEmp
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByEmployee
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Employee_Insert @EmpCode, @EmpName,@COA,@FkPosition,@FkBranch,@FkDepartment,@FkShift,@EmpGrade,@Email,@FkSupervisor,@FkManager,@EmpLocation,@EmpBirthPlace,@TaxStatus,@MaritalStatusEmp,@EmpGender,@EmpStatus,@EmpStatusResign,@EmpCashLoan,@EmpLabourUnion,@EmpHouseStatus,@EmpReligion,@EmpAddressKTP,@EmpKTPNo,@EmpBPJSNo,@EmpNPWPNo,@EmpAccountNo,@MobilePhone,@Height,@EmpHobby,@EmpPhotoName,@EmpDateStart,@EmpBirthDate,@EmpNationality,@EmpAddress,@EmpSIMNo,@EmpJamsostekNo,@FkBank,@EmpAccountName,@EmpPhone,@Weight,@DescriptionEmp,@PIC"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            SqlDr.Read()
            _PkEmployee = SqlDr("PK").ToString()
            SqlDr.Close()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CreateEmployee_Course(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc

            For i As Integer = 0 To _dtCourse.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtCourse.Rows(i).Item("EmployeeCourseName").ToString()) Then
                    SqlCmd.Parameters.Clear()
                    SqlCmd.Parameters.Add("@FKEmp", SqlDbType.BigInt).Value = _PkEmployee
                    SqlCmd.Parameters.Add("@Field", SqlDbType.VarChar, 50).Value = _dtCourse.Rows(i).Item("EmployeeCourseName").ToString()
                    SqlCmd.Parameters.Add("@Organizer", SqlDbType.VarChar, 50).Value = _dtCourse.Rows(i).Item("EmployeeCourseOrganiser").ToString()
                    SqlCmd.Parameters.Add("@Year", SqlDbType.Int).Value = _dtCourse.Rows(i).Item("EmployeeCourseYear").ToString()
                    SqlCmd.Parameters.Add("@Location", SqlDbType.VarChar, 50).Value = _dtCourse.Rows(i).Item("EmployeeCourseLocation").ToString()
                    If _dtCourse.Rows(i).Item("EmployeeCourseCertificate").ToString() = "Yes" Then
                        SqlCmd.Parameters.Add("@Certificate", SqlDbType.Bit).Value = True
                    Else
                        SqlCmd.Parameters.Add("@Certificate", SqlDbType.Bit).Value = False
                    End If
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "EmployeeCourse_Insert @FKEmp, @Field,@Organizer, @Year, @Location, @Certificate"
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

    Public Function CreateEmployee_Education(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc

            For i As Integer = 0 To _dtEducation.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtEducation.Rows(i).Item("EmployeeEducationLevel").ToString()) Then
                    SqlCmd.Parameters.Clear()
                    SqlCmd.Parameters.Add("@FKEmp", SqlDbType.BigInt).Value = _PkEmployee
                    SqlCmd.Parameters.Add("@Level", SqlDbType.VarChar, 50).Value = _dtEducation.Rows(i).Item("EmployeeEducationLevel").ToString()
                    SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _dtEducation.Rows(i).Item("EmployeeEducationName").ToString()
                    SqlCmd.Parameters.Add("@Faculty", SqlDbType.VarChar, 50).Value = _dtEducation.Rows(i).Item("EmployeeEducationFaculty").ToString()
                    SqlCmd.Parameters.Add("@Major", SqlDbType.VarChar, 50).Value = _dtEducation.Rows(i).Item("EmployeeEducationMajor").ToString()
                    SqlCmd.Parameters.Add("@Location", SqlDbType.VarChar, 50).Value = _dtEducation.Rows(i).Item("EmployeeEducationLocation").ToString()
                    SqlCmd.Parameters.Add("@Graduate", SqlDbType.Int).Value = _dtEducation.Rows(i).Item("EmployeeEducationYearGraduate").ToString()
                    SqlCmd.Parameters.Add("@Score", SqlDbType.Int).Value = _dtEducation.Rows(i).Item("EmployeeEducationScore").ToString()
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "EmployeeEducation_Insert @FKEmp, @Level,@Name, @Faculty, @Major, @Location, @Graduate, @Score"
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

    Public Function CreateEmployee_Record(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc

            For i As Integer = 0 To _dtRecord.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtRecord.Rows(i).Item("EmployeeRecordName").ToString()) Then
                    SqlCmd.Parameters.Clear()
                    SqlCmd.Parameters.Add("@FKEmp", SqlDbType.BigInt).Value = _PkEmployee
                    SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _dtRecord.Rows(i).Item("EmployeeRecordName").ToString()
                    SqlCmd.Parameters.Add("@StartDate", SqlDbType.Int).Value = _dtRecord.Rows(i).Item("EmployeeStartYear").ToString()
                    SqlCmd.Parameters.Add("@EndDate", SqlDbType.Int).Value = _dtRecord.Rows(i).Item("EmployeeEndYear").ToString()
                    SqlCmd.Parameters.Add("@PresentationDate", SqlDbType.Date).Value = _dtRecord.Rows(i).Item("EmployeeEvaluationDate").ToString()
                    SqlCmd.Parameters.Add("@PresentationScore", SqlDbType.Int).Value = _dtRecord.Rows(i).Item("EmployeeEvaluationScore").ToString()
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "EmployeeRecord_Insert @FKEmp ,@Name, @StartDate, @EndDate, @PresentationDate, @PresentationScore"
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

    Public Function CreateEmployee_Emergency(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc

            For i As Integer = 0 To _dtEmergency.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtEmergency.Rows(i).Item("EmployeeEmergencyRelation").ToString()) Then
                    SqlCmd.Parameters.Clear()
                    SqlCmd.Parameters.Add("@FKEmp", SqlDbType.BigInt).Value = _PkEmployee
                    SqlCmd.Parameters.Add("@Relation", SqlDbType.VarChar, 50).Value = _dtEmergency.Rows(i).Item("EmployeeEmergencyRelation").ToString()
                    SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _dtEmergency.Rows(i).Item("EmployeeEmergencyName").ToString()
                    SqlCmd.Parameters.Add("@WorkPlace", SqlDbType.VarChar, 50).Value = _dtEmergency.Rows(i).Item("EmployeeEmergencyWorkAddress").ToString()
                    SqlCmd.Parameters.Add("@Gender", SqlDbType.VarChar, 50).Value = _dtEmergency.Rows(i).Item("EmployeeEmergencyGender").ToString()
                    SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 50).Value = _dtEmergency.Rows(i).Item("EmployeeEmergencyPhone").ToString()
                    SqlCmd.Parameters.Add("@Address", SqlDbType.VarChar, 200).Value = _dtEmergency.Rows(i).Item("EmployeeEmergencyHomeAddress").ToString()
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "EmployeeEmergency_Insert @FKEmp, @Relation,@Name, @WorkPlace, @Gender, @Phone, @Address"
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

    Public Function CreateEmployee_Experience(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc

            For i As Integer = 0 To _dtExperience.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtEmergency.Rows(i).Item("EmployeeEmergencyRelation").ToString()) Then
                    SqlCmd.Parameters.Clear()
                    SqlCmd.Parameters.Add("@FKEmp", SqlDbType.BigInt).Value = _PkEmployee
                    SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _dtExperience.Rows(i).Item("EmployeeExperienceCompanyNm").ToString()
                    SqlCmd.Parameters.Add("@Position", SqlDbType.VarChar, 50).Value = _dtExperience.Rows(i).Item("EmployeeExperiencePosition").ToString()
                    SqlCmd.Parameters.Add("@StartYear", SqlDbType.Int).Value = _dtExperience.Rows(i).Item("EmployeeStartYear").ToString()
                    SqlCmd.Parameters.Add("@EndYear", SqlDbType.Int).Value = _dtExperience.Rows(i).Item("EmployeeEndYear").ToString()
                    SqlCmd.Parameters.Add("@Salary", SqlDbType.Decimal).Value = _dtExperience.Rows(i).Item("EmployeeSalary").ToString()
                    SqlCmd.Parameters.Add("@Reason", SqlDbType.VarChar, 200).Value = _dtExperience.Rows(i).Item("EmployeeReason").ToString()
                    SqlCmd.Parameters.Add("@WorkDescription", SqlDbType.VarChar, 500).Value = _dtExperience.Rows(i).Item("EmployeeWorkDesc").ToString()
                    '   If _OrgStructure.Rows.Count > 0 Then
                    'SqlCmd.Parameters.Add("@OrgStructureByte", SqlDbType.Binary).Value = _dtExperience.Rows(0).Item("ExperienceOrgStructureByte")
                    'SqlCmd.Parameters.Add("@OrgStructureName", SqlDbType.VarChar, 50).Value = _dtExperience.Rows(0).Item("ExperienceOrgStructureName")
                    'Else
                    '    SqlCmd.Parameters.Add("@EmpOrgStructureName", SqlDbType.VarChar, 50).Value = ""
                    '    SqlCmd.Parameters.Add("@EmpOrgStructureByte", SqlDbType.Binary).Value = DBNull.Value
                    'End If

                    'SqlCmd.Parameters.Add("@EmpOrgStructureName", SqlDbType.VarChar, 50).Value = _OrgStructure.Rows(0).Item("OrgStructureName")
                    'SqlCmd.Parameters.Add("@EmpOrgStructureByte", SqlDbType.Binary).Value = _OrgStructure.Rows(0).Item("OrgStructureByte")

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "EmployeeExperience_Insert @FKEmp, @Name,@Position, @StartYear, @EndYear, @Salary, @Reason, @WorkDescription"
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

    Public Function CreateEmployee_Family(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc

            For i As Integer = 0 To _dtFamily.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtFamily.Rows(i).Item("EmployeeFamilyType").ToString()) Then
                    SqlCmd.Parameters.Clear()
                    SqlCmd.Parameters.Add("@FKEmp", SqlDbType.BigInt).Value = _PkEmployee
                    SqlCmd.Parameters.Add("@Relation", SqlDbType.VarChar, 50).Value = _dtFamily.Rows(i).Item("EmployeeFamilyType").ToString()
                    SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _dtFamily.Rows(i).Item("EmployeeFamilyName").ToString()
                    SqlCmd.Parameters.Add("@Gender", SqlDbType.VarChar, 50).Value = _dtFamily.Rows(i).Item("EmployeeFamilyGender").ToString()
                    SqlCmd.Parameters.Add("@BirthPlace", SqlDbType.VarChar, 50).Value = _dtFamily.Rows(i).Item("EmployeeFamilyBirthPlace").ToString()
                    SqlCmd.Parameters.Add("@BirthDate", SqlDbType.Date).Value = _dtFamily.Rows(i).Item("EmployeeFamilyBirthDate").ToString()
                    SqlCmd.Parameters.Add("@Education", SqlDbType.VarChar, 50).Value = _dtFamily.Rows(i).Item("EmployeeFamilyEducation").ToString()
                    SqlCmd.Parameters.Add("@Job", SqlDbType.VarChar, 50).Value = _dtFamily.Rows(i).Item("EmployeeFamilyOccupation").ToString()
                    SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 50).Value = _dtFamily.Rows(i).Item("EmployeeFamilyPhone").ToString()
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "EmployeeFamily_Insert @FKEmp, @Relation,@Name, @Gender, @BirthPlace, @BirthDate, @Education, @Job, @Phone"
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

    Public Function CreateEmployee_Language(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc

            For i As Integer = 0 To _dtLanguage.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtLanguage.Rows(i).Item("EmployeeLanguageName").ToString()) Then
                    SqlCmd.Parameters.Clear()
                    SqlCmd.Parameters.Add("@FKEmp", SqlDbType.BigInt).Value = _PkEmployee
                    SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _dtLanguage.Rows(i).Item("EmployeeLanguageName").ToString()
                    SqlCmd.Parameters.Add("@Oral", SqlDbType.VarChar, 50).Value = _dtLanguage.Rows(i).Item("EmployeeLanguageSpokenScore").ToString()
                    SqlCmd.Parameters.Add("@Written", SqlDbType.VarChar, 50).Value = _dtLanguage.Rows(i).Item("EmployeeLanguageWrittenScore").ToString()
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "EmployeeLanguage_Insert @FKEmp,@Name, @Oral, @Written"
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

    Public Function CreateEmployee_Organization(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc

            For i As Integer = 0 To _dtOrganization.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtOrganization.Rows(i).Item("EmployeeOrganisationName").ToString()) Then
                    SqlCmd.Parameters.Clear()
                    SqlCmd.Parameters.Add("@FKEmp", SqlDbType.BigInt).Value = _PkEmployee
                    SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _dtOrganization.Rows(i).Item("EmployeeOrganisationName").ToString()
                    SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _dtOrganization.Rows(i).Item("EmployeeOrganisationType").ToString()
                    SqlCmd.Parameters.Add("@Position", SqlDbType.VarChar, 50).Value = _dtOrganization.Rows(i).Item("EmployeeOrganisationPosition").ToString()
                    SqlCmd.Parameters.Add("@Location", SqlDbType.VarChar, 50).Value = _dtOrganization.Rows(i).Item("EmployeeOrganisationLocation").ToString()
                    SqlCmd.Parameters.Add("@Periode", SqlDbType.VarChar, 50).Value = _dtOrganization.Rows(i).Item("EmployeeOrganisationPeriod").ToString()
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "EmployeeOrganization_Insert @FKEmp, @Name,@Type, @Position, @Location, @Periode"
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

    Public Function CreateEmployee_Description(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc

            For i As Integer = 0 To _dtDescription.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtDescription.Rows(i).Item("EmployeeSelfDescDescription").ToString()) Then
                    SqlCmd.Parameters.Clear()
                    SqlCmd.Parameters.Add("@FKEmp", SqlDbType.BigInt).Value = _PkEmployee
                    SqlCmd.Parameters.Add("@Status", SqlDbType.VarChar, 10).Value = _dtDescription.Rows(i).Item("EmployeeSelfDescType").ToString()
                    SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _dtDescription.Rows(i).Item("EmployeeSelfDescDescription").ToString()
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "EmployeeSelfDescription_Insert @FKEmp, @Status,@Name"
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

    Public Function CreateEmployee_WarningEmp(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc

            For i As Integer = 0 To _dtWarningEmp.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtWarningEmp.Rows(i).Item("EmployeeHWarningCode").ToString()) Then
                    SqlCmd.Parameters.Clear()
                    SqlCmd.Parameters.Add("@FKEmp", SqlDbType.BigInt).Value = _PkEmployee
                    SqlCmd.Parameters.Add("@WarningCode", SqlDbType.VarChar, 50).Value = _dtWarningEmp.Rows(i).Item("EmployeeHWarningCode").ToString()
                    SqlCmd.Parameters.Add("@WarningType", SqlDbType.VarChar, 50).Value = _dtWarningEmp.Rows(i).Item("EmployeeHWarningType").ToString()
                    SqlCmd.Parameters.Add("@WarningDate", SqlDbType.Date).Value = _dtWarningEmp.Rows(i).Item("EmployeeHWarningDate").ToString()
                    SqlCmd.Parameters.Add("@WarningFoul", SqlDbType.VarChar, 255).Value = _dtWarningEmp.Rows(i).Item("EmployeeHWarningFoul").ToString()
                    SqlCmd.Parameters.Add("@WarningEffect", SqlDbType.VarChar, 255).Value = _dtWarningEmp.Rows(i).Item("EmployeeHWarningEffect").ToString()
                    SqlCmd.Parameters.Add("@WarningDesc", SqlDbType.VarChar, 255).Value = _dtWarningEmp.Rows(i).Item("EmployeeHWarningDescription").ToString()
                    SqlCmd.Parameters.Add("@WarningPrice", SqlDbType.Decimal).Value = Convert.ToDecimal(_dtWarningEmp.Rows(i).Item("EmployeeHWarningPrice"))
                    SqlCmd.Parameters.Add("@WarningValue", SqlDbType.Int).Value = Convert.ToInt64(_dtWarningEmp.Rows(i).Item("EmployeeHWarningValue"))
                    SqlCmd.Parameters.Add("@WarningTotal", SqlDbType.Decimal).Value = Convert.ToDecimal(_dtWarningEmp.Rows(i).Item("EmployeeHWarningGrandTotal"))

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "EmployeeWarningEmp_Insert @FKEmp,@WarningCode,@WarningType,@WarningDate,@WarningFoul,@WarningEffect, @WarningDesc,@WarningPrice,@WarningValue,@WarningTotal"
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
    Public Function CreateEmployee_Workingdays(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc

            For i As Integer = 0 To _dtWorkingDays.Rows.Count - 1

                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@FKEmp", SqlDbType.BigInt).Value = _PkEmployee
                SqlCmd.Parameters.Add("@WorkingMonth", SqlDbType.Char, 6).Value = _WorkingMonth
                SqlCmd.Parameters.Add("@DateWorking1", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork1").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork1").ToString()))
                SqlCmd.Parameters.Add("@DateWorking2", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork2").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork2").ToString()))
                SqlCmd.Parameters.Add("@DateWorking3", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork3").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork3").ToString()))
                SqlCmd.Parameters.Add("@DateWorking4", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork4").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork4").ToString()))
                SqlCmd.Parameters.Add("@DateWorking5", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork5").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork5").ToString()))
                SqlCmd.Parameters.Add("@DateWorking6", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork6").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork6").ToString()))
                SqlCmd.Parameters.Add("@DateWorking7", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork7").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork7").ToString()))
                SqlCmd.Parameters.Add("@DateWorking8", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork8").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork8").ToString()))
                SqlCmd.Parameters.Add("@DateWorking9", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork9").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork9").ToString()))
                SqlCmd.Parameters.Add("@DateWorking10", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork10").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork10").ToString()))
                SqlCmd.Parameters.Add("@DateWorking11", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork11").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork11").ToString()))
                SqlCmd.Parameters.Add("@DateWorking12", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork12").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork12").ToString()))
                SqlCmd.Parameters.Add("@DateWorking13", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork13").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork13").ToString()))
                SqlCmd.Parameters.Add("@DateWorking14", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork14").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork14").ToString()))
                SqlCmd.Parameters.Add("@DateWorking15", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork15").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork15").ToString()))
                SqlCmd.Parameters.Add("@DateWorking16", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork16").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork16").ToString()))
                SqlCmd.Parameters.Add("@DateWorking17", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork17").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork17").ToString()))
                SqlCmd.Parameters.Add("@DateWorking18", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork18").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork18").ToString()))
                SqlCmd.Parameters.Add("@DateWorking19", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork19").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork19").ToString()))
                SqlCmd.Parameters.Add("@DateWorking20", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork20").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork20").ToString()))
                SqlCmd.Parameters.Add("@DateWorking21", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork21").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork21").ToString()))
                SqlCmd.Parameters.Add("@DateWorking22", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork22").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork22").ToString()))
                SqlCmd.Parameters.Add("@DateWorking23", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork23").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork23").ToString()))
                SqlCmd.Parameters.Add("@DateWorking24", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork24").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork24").ToString()))
                SqlCmd.Parameters.Add("@DateWorking25", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork25").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork25").ToString()))
                SqlCmd.Parameters.Add("@DateWorking26", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork26").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork26").ToString()))
                SqlCmd.Parameters.Add("@DateWorking27", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork27").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork27").ToString()))
                SqlCmd.Parameters.Add("@DateWorking28", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork28").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork28").ToString()))
                SqlCmd.Parameters.Add("@DateWorking29", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork29").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork29").ToString()))
                SqlCmd.Parameters.Add("@DateWorking30", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork30").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork30").ToString()))
                SqlCmd.Parameters.Add("@DateWorking31", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork31").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork31").ToString()))
                SqlCmd.Parameters.Add("@Fk_CreatorUser", SqlDbType.BigInt).Value = _PICByEmployee
                SqlCmd.Parameters.Add("@CreatorDate", SqlDbType.DateTime).Value = Date.Now
                SqlCmd.Parameters.Add("@Fk_EditorUser", SqlDbType.BigInt).Value = _PICByEmployee
                SqlCmd.Parameters.Add("@LastEditorDate", SqlDbType.DateTime).Value = Date.Now

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "EmployeeWorkingDays_Insert @FKEmp,@WorkingMonth,@DateWorking1,@DateWorking2,@DateWorking3,@DateWorking4,@DateWorking5,@DateWorking6,@DateWorking7,@DateWorking8,@DateWorking9,@DateWorking10,@DateWorking11,@DateWorking12,@DateWorking13,@DateWorking14,@DateWorking15,@DateWorking16,@DateWorking17,@DateWorking18,@DateWorking19,@DateWorking20,@DateWorking21,@DateWorking22,@DateWorking23,@DateWorking24,@DateWorking25,@DateWorking26,@DateWorking27,@DateWorking28,@DateWorking29,@DateWorking30,@DateWorking31 ,@Fk_CreatorUser,@CreatorDate,@Fk_EditorUser,@LastEditorDate"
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
    Public Function CreateWorkShift_Workingdays(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc

            For i As Integer = 0 To _dtWorkingDays.Rows.Count - 1

                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@FKMsWorkingShift", SqlDbType.BigInt).Value = _PKShift
                SqlCmd.Parameters.Add("@WorkingMonth", SqlDbType.Char, 6).Value = _WorkingMonth
                SqlCmd.Parameters.Add("@DateWorking1", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork1").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork1").ToString()))
                SqlCmd.Parameters.Add("@DateWorking2", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork2").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork2").ToString()))
                SqlCmd.Parameters.Add("@DateWorking3", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork3").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork3").ToString()))
                SqlCmd.Parameters.Add("@DateWorking4", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork4").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork4").ToString()))
                SqlCmd.Parameters.Add("@DateWorking5", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork5").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork5").ToString()))
                SqlCmd.Parameters.Add("@DateWorking6", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork6").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork6").ToString()))
                SqlCmd.Parameters.Add("@DateWorking7", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork7").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork7").ToString()))
                SqlCmd.Parameters.Add("@DateWorking8", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork8").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork8").ToString()))
                SqlCmd.Parameters.Add("@DateWorking9", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork9").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork9").ToString()))
                SqlCmd.Parameters.Add("@DateWorking10", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork10").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork10").ToString()))
                SqlCmd.Parameters.Add("@DateWorking11", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork11").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork11").ToString()))
                SqlCmd.Parameters.Add("@DateWorking12", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork12").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork12").ToString()))
                SqlCmd.Parameters.Add("@DateWorking13", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork13").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork13").ToString()))
                SqlCmd.Parameters.Add("@DateWorking14", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork14").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork14").ToString()))
                SqlCmd.Parameters.Add("@DateWorking15", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork15").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork15").ToString()))
                SqlCmd.Parameters.Add("@DateWorking16", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork16").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork16").ToString()))
                SqlCmd.Parameters.Add("@DateWorking17", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork17").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork17").ToString()))
                SqlCmd.Parameters.Add("@DateWorking18", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork18").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork18").ToString()))
                SqlCmd.Parameters.Add("@DateWorking19", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork19").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork19").ToString()))
                SqlCmd.Parameters.Add("@DateWorking20", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork20").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork20").ToString()))
                SqlCmd.Parameters.Add("@DateWorking21", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork21").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork21").ToString()))
                SqlCmd.Parameters.Add("@DateWorking22", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork22").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork22").ToString()))
                SqlCmd.Parameters.Add("@DateWorking23", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork23").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork23").ToString()))
                SqlCmd.Parameters.Add("@DateWorking24", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork24").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork24").ToString()))
                SqlCmd.Parameters.Add("@DateWorking25", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork25").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork25").ToString()))
                SqlCmd.Parameters.Add("@DateWorking26", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork26").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork26").ToString()))
                SqlCmd.Parameters.Add("@DateWorking27", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork27").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork27").ToString()))
                SqlCmd.Parameters.Add("@DateWorking28", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork28").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork28").ToString()))
                SqlCmd.Parameters.Add("@DateWorking29", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork29").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork29").ToString()))
                SqlCmd.Parameters.Add("@DateWorking30", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork30").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork30").ToString()))
                SqlCmd.Parameters.Add("@DateWorking31", SqlDbType.Int).Value = Int16.Parse(IIf(String.IsNullOrEmpty(_dtWorkingDays.Rows(i).Item("DateWork31").ToString()), 0, _dtWorkingDays.Rows(i).Item("DateWork31").ToString()))
                SqlCmd.Parameters.Add("@Fk_CreatorUser", SqlDbType.BigInt).Value = _PICByShift
                SqlCmd.Parameters.Add("@CreatorDate", SqlDbType.DateTime).Value = Date.Now
                SqlCmd.Parameters.Add("@Fk_EditorUser", SqlDbType.BigInt).Value = _PICByShift
                SqlCmd.Parameters.Add("@LastEditorDate", SqlDbType.DateTime).Value = Date.Now

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "WorkShiftWorkingDays_Insert @FKMsWorkingShift,@WorkingMonth,@DateWorking1,@DateWorking2,@DateWorking3,@DateWorking4,@DateWorking5,@DateWorking6,@DateWorking7,@DateWorking8,@DateWorking9,@DateWorking10,@DateWorking11,@DateWorking12,@DateWorking13,@DateWorking14,@DateWorking15,@DateWorking16,@DateWorking17,@DateWorking18,@DateWorking19,@DateWorking20,@DateWorking21,@DateWorking22,@DateWorking23,@DateWorking24,@DateWorking25,@DateWorking26,@DateWorking27,@DateWorking28,@DateWorking29,@DateWorking30,@DateWorking31 ,@Fk_CreatorUser,@CreatorDate,@Fk_EditorUser,@LastEditorDate"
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

    Public Function CreateEmployee_Mutation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc

            For i As Integer = 0 To _dtMutation.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@FKEmp", SqlDbType.BigInt).Value = _PkEmployee
                SqlCmd.Parameters.Add("@EmployeeNameMutation", SqlDbType.VarChar, 50).Value = _dtMutation.Rows(i).Item("EmployeeNameMutation").ToString()
                SqlCmd.Parameters.Add("@EmployeeStartDateMutation", SqlDbType.Date).Value = _dtMutation.Rows(i).Item("EmployeeStartDateMutation").ToString()
                SqlCmd.Parameters.Add("@Position", SqlDbType.BigInt).Value = _dtMutation.Rows(i).Item("Fk_MsPosition")
                SqlCmd.Parameters.Add("@PositionMutation", SqlDbType.BigInt).Value = _dtMutation.Rows(i).Item("PositionMutation")
                SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _dtMutation.Rows(i).Item("DescriptionMutation").ToString()
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "EmployeeMutation_Insert @FKEmp, @EmployeeNameMutation ,@EmployeeStartDateMutation, @Position, @PositionMutation, @Description"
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

    'Housing Allowance
    Public Function CreatePayrollHousingAllowance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@HousingCode", SqlDbType.VarChar, 20).Value = _HousingCode
            SqlCmd.Parameters.Add("@HousingName", SqlDbType.VarChar, 50).Value = _HousingName
            SqlCmd.Parameters.Add("@HousingDeskripsi", SqlDbType.VarChar, 50).Value = _HousingDescription
            SqlCmd.Parameters.Add("@HousingAllowance", SqlDbType.Int).Value = _HousingAllowance
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 20).Value = _PICByHousing
            'SqlCmd.Parameters.Add("@PICName", SqlDbType.VarChar, 50).Value = _PICName
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HousingAllowance_Insert @HousingCode,@HousingName,@HousingDeskripsi, @HousingAllowance, @PIC"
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


    'Position Allowance


    Public Function CreatePayrollPositionAllowance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PositionCode", SqlDbType.VarChar, 20).Value = _PositionCode
            SqlCmd.Parameters.Add("@PositionName", SqlDbType.VarChar, 50).Value = _PositionName
            SqlCmd.Parameters.Add("@PositionDeskripsi", SqlDbType.VarChar, 50).Value = _DescripionPosition
            SqlCmd.Parameters.Add("@PositionAllowance", SqlDbType.Int).Value = _PositionAllowance
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBy
            'SqlCmd.Parameters.Add("@PICName", SqlDbType.VarChar, 50).Value = _PICName
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PositionAllowance_Insert @PositionCode,@PositionName,@PositionDeskripsi, @PositionAllowance, @PIC"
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


    'Tenure

    Public Function CreatePayrollTenureAllowance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@TenureCode", SqlDbType.VarChar, 20).Value = _TenureCode
            SqlCmd.Parameters.Add("@TenureName", SqlDbType.VarChar, 50).Value = _TenureName
            SqlCmd.Parameters.Add("@TenureDeskripsi", SqlDbType.VarChar, 50).Value = _TenureDescription
            SqlCmd.Parameters.Add("@TenureAllowance", SqlDbType.Int).Value = _TenureAllowance
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 20).Value = _PicByTenure
            'SqlCmd.Parameters.Add("@PICName", SqlDbType.VarChar, 50).Value = _PICName
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TenureAllowance_Insert @TenureCode,@TenureName,@TenureDeskripsi, @TenureAllowance, @PIC"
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


    'Other
    Public Function CreatePayrollOtherAllowance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@OtherCode", SqlDbType.VarChar, 20).Value = _OtherCode
            SqlCmd.Parameters.Add("@OtherName", SqlDbType.VarChar, 50).Value = _OtherName
            SqlCmd.Parameters.Add("@OtherDeskripsi", SqlDbType.VarChar, 50).Value = _OtherDescription
            SqlCmd.Parameters.Add("@OtherAllowance", SqlDbType.Int).Value = _OtherAllowance
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 20).Value = _PicByOther
            'SqlCmd.Parameters.Add("@PICName", SqlDbType.VarChar, 50).Value = _PICName
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OtherAllowance_Insert @OtherCode,@OtherName,@OtherDeskripsi, @OtherAllowance, @PIC"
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


    'Meal Allowance

    Public Function CreatePayrollMealAllowance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@MealCode", SqlDbType.VarChar, 20).Value = _MealCode
            SqlCmd.Parameters.Add("@MealName", SqlDbType.VarChar, 50).Value = _MealName
            SqlCmd.Parameters.Add("@MealDeskripsi", SqlDbType.VarChar, 50).Value = _MealDescription
            SqlCmd.Parameters.Add("@MealAllowance", SqlDbType.Int).Value = _MealAllowance
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 20).Value = _PicByMeal
            'SqlCmd.Parameters.Add("@PICName", SqlDbType.VarChar, 50).Value = _PICName
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MealAllowance_Insert @MealCode,@MealName,@MealDeskripsi, @MealAllowance, @PIC"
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

    'P. Position

    Public Function CreatePosition(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PPositionCode", SqlDbType.VarChar, 20).Value = _PPositionCode
            SqlCmd.Parameters.Add("@PPositionName", SqlDbType.VarChar, 50).Value = _PPositionName
            SqlCmd.Parameters.Add("@PPositionDeskripsi", SqlDbType.VarChar, 50).Value = _PPositionDescription
            SqlCmd.Parameters.Add("@Vehicle", SqlDbType.Bit).Value = _VehiclePPosition

            SqlCmd.Parameters.Add("@FkDepartmentPos", SqlDbType.BigInt).Value = _FkDepartmentPosition
            SqlCmd.Parameters.Add("@FkPositionHead", SqlDbType.BigInt).Value = _FkPositionHead
            SqlCmd.Parameters.Add("@FkSubordinate", SqlDbType.BigInt).Value = _FkSubordinate

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 20).Value = _PicByPPosition
            'SqlCmd.Parameters.Add("@PICName", SqlDbType.VarChar, 50).Value = _PICName
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Position_Insert @PPositionCode,@PPositionName,@PPositionDeskripsi,@Vehicle,@FkDepartmentPos,@FkPositionHead,@FkSubordinate, @PIC"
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

    'Payroll Process
    Public Function CreatePayrollProcess(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            'SqlCmd.Parameters.Add("@ProcessLastDate", SqlDbType.Date).Value = _ProcessLastDate
            SqlCmd.Parameters.Add("@ProcessDate", SqlDbType.Date).Value = CommonHelper.ConvertDateToString(_ProcessDate)
            SqlCmd.Parameters.Add("@Process", SqlDbType.VarChar, 10).Value = _Process
            SqlCmd.Parameters.Add("@ProcessBatch", SqlDbType.VarChar, 10).Value = _ProcessBatch

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByProcess


            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PayrollProcess_Insert @ProcessDate, @Process,@ProcessBatch,@PIC"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkPayrollProcess = Convert.ToInt64(SqlDr("Result"))
            End While
            SqlDr.Close()


            For i As Integer = 0 To _dtItem.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkPayrollProcess", SqlDbType.BigInt).Value = _PkPayrollProcess
                SqlCmd.Parameters.Add("@FkMsPosition", SqlDbType.BigInt).Value = _dtItem.Rows(i).Item("FkMsPosition").ToString
                SqlCmd.Parameters.Add("@PositionCode", SqlDbType.VarChar, 20).Value = _dtItem.Rows(i).Item("PositionCode").ToString
                SqlCmd.Parameters.Add("@PositionName", SqlDbType.VarChar, 100).Value = _dtItem.Rows(i).Item("PositionName").ToString


                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "PayrollProcess_InsertPosition @FkPayrollProcess, @FkMsPosition, @PositionCode, @PositionName"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            Dim commandText As String
            If (_ProcessBatch = "1") Then
                commandText = "PayrollProcessSalaryBatch1Approver"
            ElseIf (_ProcessBatch = "2") Then
                commandText = "PayrollProcessSalaryBatch2Approver"
            Else
                commandText = "PayrollProcessSalaryBatch3Approver"
            End If
            SqlCmd.Transaction = SqlTransc
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = commandText
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally


            SqlConn.Close()
            SqlConn.Dispose()
            SqlTransc.Dispose()
            SqlCmd.Dispose()
        End Try
    End Function


    'Salary'
    Public Function CreateSalary(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _FkEmployee
            SqlCmd.Parameters.Add("@SalaryCode", SqlDbType.VarChar, 50).Value = _SalaryCode
            SqlCmd.Parameters.Add("@DateSalary", SqlDbType.Date).Value = _DateSalary
            SqlCmd.Parameters.Add("@THROnly", SqlDbType.Bit).Value = _THROnly
            SqlCmd.Parameters.Add("@BasicSalary", SqlDbType.VarChar).Value = _BasicSalary
            SqlCmd.Parameters.Add("@ContractAllowance", SqlDbType.VarChar).Value = _ContractAllowance
            SqlCmd.Parameters.Add("@MealAllowance", SqlDbType.VarChar).Value = _MealAllowanceSalary
            SqlCmd.Parameters.Add("@EmploymentAllowance", SqlDbType.VarChar).Value = _EmploymentAllowance
            SqlCmd.Parameters.Add("@PositionAllowance", SqlDbType.VarChar).Value = _PositionAllowanceSalary
            SqlCmd.Parameters.Add("@PremiAllowance", SqlDbType.VarChar).Value = _PremiAllowance
            'SqlCmd.Parameters.Add("@OvertimeHour1", SqlDbType.Int).Value = _OvertimeHour1
            'SqlCmd.Parameters.Add("@OvertimeHour2", SqlDbType.Int).Value = _OvertimeHour2
            'SqlCmd.Parameters.Add("@OvertimeHour3", SqlDbType.Int).Value = _OvertimeHour3
            'SqlCmd.Parameters.Add("@OvertimeAllowance1", SqlDbType.Decimal).Value = _OvertimeAllowance1
            'SqlCmd.Parameters.Add("@OvertimeAllowance2", SqlDbType.Decimal).Value = _OvertimeAllowance2
            'SqlCmd.Parameters.Add("@OvertimeAllowance3", SqlDbType.Decimal).Value = _OvertimeAllowance3
            SqlCmd.Parameters.Add("@OthersAllowance", SqlDbType.VarChar).Value = _OthersAloowance
            SqlCmd.Parameters.Add("@COSAllowance", SqlDbType.VarChar).Value = _COSAllowance
            SqlCmd.Parameters.Add("@JamsostekAllowance", SqlDbType.VarChar).Value = _JamsostekAllowance
            SqlCmd.Parameters.Add("@CooperativeAllowance", SqlDbType.VarChar).Value = _CooperativeAllowance
            SqlCmd.Parameters.Add("@THRAllowance", SqlDbType.VarChar).Value = _THRAllowance
            SqlCmd.Parameters.Add("@TotalSalary", SqlDbType.VarChar).Value = _TotalSalary
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 50).Value = _DescriptionSalary
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PicBySalary
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Salary_Insert @FkEmployee,@SalaryCode,@DateSalary,@THROnly,@BasicSalary,@ContractAllowance,@MealAllowance,@EmploymentAllowance,@PositionAllowance,@PremiAllowance,@OthersAllowance,@COSAllowance,@JamsostekAllowance,@CooperativeAllowance,@THRAllowance,@TotalSalary,@Description,@PIC"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            'SqlDr = SqlCmd.ExecuteReader

            'SqlDr.Read()
            '_PkSalary = SqlDr("Result").ToString()
            'SqlDr.Close()

            'For i As Integer = 0 To _dtOvertime.Rows.Count - 1
            '    SqlCmd = New SqlCommand
            '    SqlCmd.Transaction = SqlTransc
            '    SqlCmd.Parameters.Add("@FkSalary", SqlDbType.BigInt).Value = _PkSalary
            '    SqlCmd.Parameters.Add("@FkOvertime", SqlDbType.BigInt).Value = _dtOvertime.Rows(i).Item("Fk_TrHRDEmployeeOvertimeHeader").ToString
            '    SqlCmd.CommandType = CommandType.Text
            '    SqlCmd.CommandText = "SalaryOvertime_Insert @FkSalary, @FkOvertime"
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

    'Payroll Process'
    Public Function EditPayrollProcess(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try

            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkPayrollProcess
            SqlCmd.Parameters.Add("@SalaryOrTHR", SqlDbType.VarChar, 50).Value = _Process
            SqlCmd.Parameters.Add("@ProcessDate", SqlDbType.DateTime).Value = CommonHelper.ConvertDateToString(_ProcessDate)
            SqlCmd.Parameters.Add("@ProcessBatch", SqlDbType.BigInt).Value = _ProcessBatch
            SqlCmd.Parameters.Add("@ProcessLastDate", SqlDbType.DateTime).Value = CommonHelper.ConvertDateToString(_ProcessLastDate)
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByProcess


            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PayrollProcess_Edit @Pk,@SalaryOrTHR, @ProcessDate, @ProcessBatch,@ProcessLastDate, @PIC"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkPayrollProcess = SqlDr("Result")
            End While
            SqlDr.Close()


            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkPayrollProcess", SqlDbType.BigInt).Value = _PkPayrollProcess
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PayrollProcessDetailPosition_Delete @FkPayrollProcess"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtItem.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkPayrollProcess", SqlDbType.BigInt).Value = _PkPayrollProcess
                SqlCmd.Parameters.Add("@FkMsPosition", SqlDbType.BigInt).Value = _dtItem.Rows(i).Item("FkMsPosition").ToString
                SqlCmd.Parameters.Add("@PositionCode", SqlDbType.VarChar, 20).Value = _dtItem.Rows(i).Item("PositionCode").ToString
                SqlCmd.Parameters.Add("@PositionName", SqlDbType.VarChar, 100).Value = _dtItem.Rows(i).Item("PositionName").ToString


                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "PayrollProcess_InsertPosition @FkPayrollProcess, @FkMsPosition, @PositionCode, @PositionName"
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

    'Working Hour'
    Public Function EditWorkingHour(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim Sqldr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@pk", SqlDbType.BigInt).Value = _PkWorking
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _WorkingDate
            SqlCmd.Parameters.Add("@FkDepartment", SqlDbType.BigInt).Value = _FkDepartmentWorking
            SqlCmd.Parameters.Add("@Period", SqlDbType.VarChar, 10).Value = _Period
            SqlCmd.Parameters.Add("@Desc", SqlDbType.VarChar, -1).Value = _DescriptionWorking
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByWorking

            SqlCmd.CommandText = "WorkingHour_Edit @pk,@Date,@FkDepartment,@Period,@Desc,@PIC"
            SqlCmd.Connection = SqlConn
            Sqldr = SqlCmd.ExecuteReader()

            While Sqldr.Read
                If Not IsDBNull(Sqldr("Result")) Then _PkWorking = Sqldr("Result")
            End While

            Sqldr.Close()

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkWorking
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "WorkingHourDay_Delete @Pk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            If _Period = "1-15" Then
                For i As Integer = 0 To _dtWorking.Rows.Count - 1
                    If Not String.IsNullOrEmpty(_dtWorking.Rows(i).Item("DateWork1").ToString) Then
                        SqlCmd.Parameters.Clear()
                        SqlCmd.Parameters.Add("@Fk", SqlDbType.BigInt).Value = _PkWorking
                        SqlCmd.Parameters.Add("@Work1", SqlDbType.Int).Value = _dtWorking.Rows(i).Item("DateWork1").ToString
                        SqlCmd.Parameters.Add("@Work2", SqlDbType.Int).Value = _dtWorking.Rows(i).Item("DateWork2").ToString
                        SqlCmd.Parameters.Add("@Work3", SqlDbType.Int).Value = _dtWorking.Rows(i).Item("DateWork3").ToString
                        SqlCmd.Parameters.Add("@Work4", SqlDbType.Int).Value = _dtWorking.Rows(i).Item("DateWork4").ToString
                        SqlCmd.Parameters.Add("@Work5", SqlDbType.Int).Value = _dtWorking.Rows(i).Item("DateWork5").ToString
                        SqlCmd.Parameters.Add("@Work6", SqlDbType.Int).Value = _dtWorking.Rows(i).Item("DateWork6").ToString
                        SqlCmd.Parameters.Add("@Work7", SqlDbType.Int).Value = _dtWorking.Rows(i).Item("DateWork7").ToString
                        SqlCmd.Parameters.Add("@Work8", SqlDbType.Int).Value = _dtWorking.Rows(i).Item("DateWork8").ToString
                        SqlCmd.Parameters.Add("@Work9", SqlDbType.Int).Value = _dtWorking.Rows(i).Item("DateWork9").ToString
                        SqlCmd.Parameters.Add("@Work10", SqlDbType.Int).Value = _dtWorking.Rows(i).Item("DateWork10").ToString
                        SqlCmd.Parameters.Add("@Work11", SqlDbType.Int).Value = _dtWorking.Rows(i).Item("DateWork11").ToString
                        SqlCmd.Parameters.Add("@Work12", SqlDbType.Int).Value = _dtWorking.Rows(i).Item("DateWork12").ToString
                        SqlCmd.Parameters.Add("@Work13", SqlDbType.Int).Value = _dtWorking.Rows(i).Item("DateWork13").ToString
                        SqlCmd.Parameters.Add("@Work14", SqlDbType.Int).Value = _dtWorking.Rows(i).Item("DateWork14").ToString
                        SqlCmd.Parameters.Add("@Work15", SqlDbType.Int).Value = _dtWorking.Rows(i).Item("DateWork15").ToString
                        SqlCmd.Parameters.Add("@Total", SqlDbType.Int).Value = _dtWorking.Rows(i).Item("Total").ToString

                        SqlCmd.CommandType = CommandType.Text
                        SqlCmd.CommandText = "WorkingHourDay_Insert @Fk,@Work1, @Work2, @Work3, @Work4, @Work5, @Work6, @Work7,@Work8,@Work9,@Work10,@Work11,@Work12,@Work13,@Work14,@Work15,@Total"
                        SqlCmd.Connection = SqlConn
                        SqlCmd.ExecuteNonQuery()
                    End If
                Next

                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@PkBranch", SqlDbType.BigInt).Value = _PkWorking
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "WorkingHourDay16_31_Delete @PkBranch"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()

            ElseIf _Period = "16-31" Then
                For i As Integer = 0 To _dtWorking1.Rows.Count - 1
                    If Not String.IsNullOrEmpty(_dtWorking1.Rows(i).Item("DateWork16").ToString) Then
                        SqlCmd.Parameters.Clear()
                        SqlCmd.Parameters.Add("@Work16", SqlDbType.Int).Value = _dtWorking1.Rows(i).Item("DateWork16").ToString
                        SqlCmd.Parameters.Add("@Work17", SqlDbType.Int).Value = _dtWorking1.Rows(i).Item("DateWork17").ToString
                        SqlCmd.Parameters.Add("@Work18", SqlDbType.Int).Value = _dtWorking1.Rows(i).Item("DateWork18").ToString
                        SqlCmd.Parameters.Add("@Work19", SqlDbType.Int).Value = _dtWorking1.Rows(i).Item("DateWork19").ToString
                        SqlCmd.Parameters.Add("@Work20", SqlDbType.Int).Value = _dtWorking1.Rows(i).Item("DateWork20").ToString
                        SqlCmd.Parameters.Add("@Work21", SqlDbType.Int).Value = _dtWorking1.Rows(i).Item("DateWork21").ToString
                        SqlCmd.Parameters.Add("@Work22", SqlDbType.Int).Value = _dtWorking1.Rows(i).Item("DateWork22").ToString
                        SqlCmd.Parameters.Add("@Work23", SqlDbType.Int).Value = _dtWorking1.Rows(i).Item("DateWork23").ToString
                        SqlCmd.Parameters.Add("@Work24", SqlDbType.Int).Value = _dtWorking1.Rows(i).Item("DateWork24").ToString
                        SqlCmd.Parameters.Add("@Work25", SqlDbType.Int).Value = _dtWorking1.Rows(i).Item("DateWork25").ToString
                        SqlCmd.Parameters.Add("@Work26", SqlDbType.Int).Value = _dtWorking1.Rows(i).Item("DateWork26").ToString
                        SqlCmd.Parameters.Add("@Work27", SqlDbType.Int).Value = _dtWorking1.Rows(i).Item("DateWork27").ToString
                        SqlCmd.Parameters.Add("@Work28", SqlDbType.Int).Value = _dtWorking1.Rows(i).Item("DateWork28").ToString
                        SqlCmd.Parameters.Add("@Work29", SqlDbType.Int).Value = _dtWorking1.Rows(i).Item("DateWork29").ToString
                        SqlCmd.Parameters.Add("@Work30", SqlDbType.Int).Value = _dtWorking1.Rows(i).Item("DateWork30").ToString
                        SqlCmd.Parameters.Add("@Work31", SqlDbType.Int).Value = _dtWorking1.Rows(i).Item("DateWork31").ToString
                        SqlCmd.Parameters.Add("@Total1", SqlDbType.Int).Value = _dtWorking1.Rows(i).Item("Total").ToString
                        SqlCmd.CommandType = CommandType.Text
                        SqlCmd.CommandText = "WorkingHourDay16_31_Insert @FkWorking,@Work16,@Work17,@Work18,@Work19,@Work20,@Work21,@Work22,@Work23,@Work24,@Work25,@Work26,@Work27,@Work28,@Work29,@Work30,@Work31,@Total1"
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
    'Leave Request'
    Public Function EditLeaveRequest(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@pk", SqlDbType.BigInt).Value = _PKLeaveRequest
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 20).Value = _CodeLeaveRequest
            SqlCmd.Parameters.Add("@DateRequest", SqlDbType.DateTime).Value = _DateLeaveRequest
            SqlCmd.Parameters.Add("@LeaveType", SqlDbType.SmallInt).Value = _LeaveType
            SqlCmd.Parameters.Add("@SpecialLeaveType", SqlDbType.SmallInt).Value = _SpecialLeaveType
            SqlCmd.Parameters.Add("@EmpCode", SqlDbType.VarChar, 10).Value = _CodeEmployeeLeaveRequest
            SqlCmd.Parameters.Add("@AnnualLeaveRemaining", SqlDbType.Decimal).Value = _AnnualLeaveRemaining
            SqlCmd.Parameters.Add("@FkName", SqlDbType.BigInt).Value = _FkNameLeaveRequest
            SqlCmd.Parameters.Add("@FkDepartment", SqlDbType.BigInt).Value = _FkDepartmentLeaveRequest
            SqlCmd.Parameters.Add("@MobilePhone", SqlDbType.VarChar, 20).Value = _PhoneLeaveRequest
            SqlCmd.Parameters.Add("@LeaveTaken", SqlDbType.Decimal).Value = _LeaveTaken
            SqlCmd.Parameters.Add("@LeaveReason", SqlDbType.VarChar, 200).Value = _LeaveReason
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByLeaveRequest
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionLeaveRequest
            SqlCmd.Parameters.Add("@isHalfDay", SqlDbType.Bit).Value = _isHalfDays
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDLeaveRequest_Edit @Pk,@Code,@DateRequest,@LeaveType,@SpecialLeaveType,@EmpCode,@AnnualLeaveRemaining,@FkName,@FkDepartment,@MobilePhone,@LeaveTaken,@LeaveReason,@PIC,@PICPosition,@isHalfDay"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PKLeaveRequest = SqlDr("Result")
            End While
            SqlDr.Close()

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _PKLeaveRequest
            SqlCmd.Parameters.Add("@LeaveStartDate", SqlDbType.DateTime).Value = _LeaveStartDate
            SqlCmd.Parameters.Add("@LeaveEndDate", SqlDbType.DateTime).Value = _LeaveEndDate
            'SqlCmd.Parameters.Add("@AnnualLeaveRemaining", SqlDbType.Decimal).Value = _AnnualLeaveRemaining
            SqlCmd.Parameters.Add("@ReplacementDuringLeave", SqlDbType.VarChar, 255).Value = _ReplacementDuringLeave
            'SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByLeaveRequest
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDLeaveRequest_EditDetail @FkBranch,@LeaveStartDate,@LeaveEndDate,@ReplacementDuringLeave"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            'If _PKLeaveRequest = 0 Then
            '    Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            'End If

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    'Utility'
    Public Function Editutility(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@pk", SqlDbType.BigInt).Value = _PKLeaveRequest
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 20).Value = _CodeLeaveRequest
            SqlCmd.Parameters.Add("@DateRequest", SqlDbType.DateTime).Value = _DateLeaveRequest
            SqlCmd.Parameters.Add("@LeaveType", SqlDbType.SmallInt).Value = _LeaveType
            SqlCmd.Parameters.Add("@SpecialLeaveType", SqlDbType.SmallInt).Value = _SpecialLeaveType
            SqlCmd.Parameters.Add("@EmpCode", SqlDbType.VarChar, 10).Value = _CodeEmployeeLeaveRequest
            SqlCmd.Parameters.Add("@AnnualLeaveRemaining", SqlDbType.Decimal).Value = 0
            SqlCmd.Parameters.Add("@FkName", SqlDbType.BigInt).Value = _FkNameLeaveRequest
            SqlCmd.Parameters.Add("@FkDepartment", SqlDbType.BigInt).Value = _FkDepartmentLeaveRequest
            SqlCmd.Parameters.Add("@MobilePhone", SqlDbType.VarChar, 20).Value = ""
            SqlCmd.Parameters.Add("@LeaveTaken", SqlDbType.Decimal).Value = 0
            SqlCmd.Parameters.Add("@LeaveReason", SqlDbType.VarChar, 200).Value = ""
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByLeaveRequest
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionLeaveRequest
            SqlCmd.Parameters.Add("@isHalfDay", SqlDbType.Bit).Value = _isHalfDays
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDLeaveRequest_Edit @Pk,@Code,@DateRequest,@LeaveType,@SpecialLeaveType,@EmpCode,@AnnualLeaveRemaining,@FkName,@FkDepartment,@MobilePhone,@LeaveTaken,@LeaveReason,@PIC,@PICPosition,@isHalfDay"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PKLeaveRequest = SqlDr("Result")
            End While
            SqlDr.Close()

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@FkLeaveRequest", SqlDbType.BigInt).Value = _PKLeaveRequest
            SqlCmd.Parameters.Add("@DateChange", SqlDbType.DateTime).Value = _DateChange
            SqlCmd.Parameters.Add("@DateReplace", SqlDbType.DateTime).Value = _DateReplace
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDUtility_Edit @FkLeaveRequest,@DateChange,@DateReplace"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            'If _PKLeaveRequest = 0 Then
            '    Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            'End If

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    'Overtime'
    Public Function EditOvertimeForm(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkOvertime
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 20).Value = _CodeOvertime
            SqlCmd.Parameters.Add("@NikOvertime", SqlDbType.VarChar, 20).Value = _NIKOvertime
            SqlCmd.Parameters.Add("@DateOvertime", SqlDbType.DateTime).Value = _DateOvetime
            SqlCmd.Parameters.Add("@NameOvertime", SqlDbType.VarChar, 50).Value = _NameOvertime
            SqlCmd.Parameters.Add("@PositionOvertime", SqlDbType.BigInt).Value = _FkPositionOvertime
            SqlCmd.Parameters.Add("@DeptOvertime", SqlDbType.BigInt).Value = _FkDepartmentOvertime
            SqlCmd.Parameters.Add("@PlantOvertime", SqlDbType.BigInt).Value = _FkPlantOvertime
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByOvertime
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionOvertime
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Overtime_Edit @Pk,@Code,@NikOvertime,@DateOvertime, @NameOvertime,@PositionOvertime,@DeptOvertime,@PlantOvertime, @PIC, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkOvertime = SqlDr("Result")
            End While

            SqlDr.Close()

            If _PkOvertime = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@FkOvertime", SqlDbType.BigInt).Value = _PkOvertime
            SqlCmd.Parameters.Add("@TaskDetails", SqlDbType.VarChar, -1).Value = _TaskDetails
            SqlCmd.Parameters.Add("@PlantoStartOvertime", SqlDbType.DateTime).Value = _PlantoStartOvertime
            SqlCmd.Parameters.Add("@PlantoEndOvertime", SqlDbType.DateTime).Value = _PlantoEndOvertime
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 20).Value = _TypeOvertimeValue
            SqlCmd.Parameters.Add("@TotalPlanHourofOvertime", SqlDbType.Int).Value = _TotalPlanHourofOvertime
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OvertimeDetail_Insert @FkOvertime, @TaskDetails, @PlantoStartOvertime, @PlantoEndOvertime, @Type, @TotalPlanHourofOvertime"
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
    'Vehicle Usage'
    Public Function EditVehicleUsage(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PkVehicleUsage", SqlDbType.BigInt).Value = _PKVehicleUsage
            SqlCmd.Parameters.Add("@UsageDate", SqlDbType.VarChar, 100).Value = _UsageName
            SqlCmd.Parameters.Add("@FkUsageEmployee", SqlDbType.BigInt).Value = _FKUsageEmployee
            SqlCmd.Parameters.Add("@Purpose", SqlDbType.VarChar, 200).Value = _Purpose
            SqlCmd.Parameters.Add("@Destination", SqlDbType.VarChar, 200).Value = _Destination
            SqlCmd.Parameters.Add("@FkVehicle", SqlDbType.BigInt).Value = _FkVehicle
            SqlCmd.Parameters.Add("@FkDriver", SqlDbType.BigInt).Value = _FkDriver
            'SqlCmd.Parameters.Add("@NoReg", SqlDbType.VarChar, 50).Value = _NoReg
            'SqlCmd.Parameters.Add("@NoPol", SqlDbType.VarChar, 50).Value = _NoPol
            SqlCmd.Parameters.Add("@Leave", SqlDbType.DateTime).Value = _Leave
            SqlCmd.Parameters.Add("@StartKM", SqlDbType.Int).Value = _StartKM
            SqlCmd.Parameters.Add("@Arrived", SqlDbType.DateTime).Value = _Arrived
            SqlCmd.Parameters.Add("@EndKM", SqlDbType.Int).Value = _EndKM
            SqlCmd.Parameters.Add("@DescriptionUsage", SqlDbType.VarChar, -1).Value = _DescriptionVehicleUsage
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByUsage
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VehicleUsage_Edit @PkVehicleUsage, @UsageDate, @FkUsageEmployee,@Purpose,@Destination,@FkVehicle,@FkDriver,@Leave,@StartKM,@Arrived,@EndKM,@DescriptionUsage,@PIC"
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
    Public Function EditPremiAllowance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkPremiAllowance
            SqlCmd.Parameters.Add("@PremiAllowanceCode", SqlDbType.VarChar, 100).Value = _PremiAllowanceCode
            SqlCmd.Parameters.Add("@PremiAllowanceName", SqlDbType.VarChar, 100).Value = _PremiAllowanceName
            SqlCmd.Parameters.Add("@ValuePremiAllowance", SqlDbType.Money).Value = _ValuePremiAllowance
            SqlCmd.Parameters.Add("@DescriptionPremiAllowance", SqlDbType.VarChar, -1).Value = _DescriptionPremiAllowance
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByPremiAllowance
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PremiAllowance_Edit @Pk,@PremiAllowanceCode, @PremiAllowanceName, @ValuePremiAllowance, @DescriptionPremiAllowance, @PIC"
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

    Public Function EditTransportAllowance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTransportAllowance
            SqlCmd.Parameters.Add("@TransportAllowanceCode", SqlDbType.VarChar, 100).Value = _TransportAllowanceCode
            SqlCmd.Parameters.Add("@TransportAllowanceName", SqlDbType.VarChar, 100).Value = _TransportAllowanceName
            SqlCmd.Parameters.Add("@ValueTransportAllowance", SqlDbType.Money).Value = _ValueTransportAllowance
            SqlCmd.Parameters.Add("@DescriptionTransportAllowance", SqlDbType.VarChar, -1).Value = _DescripionTransportAllowance
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByTransportAllowance
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TransportAllowance_Edit @Pk,@TransportAllowanceCode, @TransportAllowanceName, @ValueTransportAllowance, @DescriptionTransportAllowance, @PIC"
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

    Public Function EditShift(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PKShift
            'SqlCmd.Parameters.Add("@ShiftCode", SqlDbType.VarChar, 20).Value = _ShiftCode
            SqlCmd.Parameters.Add("@ShiftType", SqlDbType.VarChar, 50).Value = _ShiftType
            SqlCmd.Parameters.Add("@StartTime", SqlDbType.DateTime).Value = _ShiftStartDate
            SqlCmd.Parameters.Add("@EndTime", SqlDbType.DateTime).Value = _ShiftEndDate
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionShift
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByShift
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Shift_Edit @Pk,@ShiftType,@StartTime,@EndTime, @Description, @PIC"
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
    Public Function EditApplication(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@pk", SqlDbType.BigInt).Value = _PKApplication
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _CodeApplication
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _DateApplication
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _NameApplication
            SqlCmd.Parameters.Add("@Title1", SqlDbType.VarChar, 100).Value = _Tittle1
            SqlCmd.Parameters.Add("@FkPlant", SqlDbType.BigInt).Value = _FkPlantMutasion
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _DescriptionApplication
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByApplication
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionMutasion

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDEmployeeMutasion_Edit @pk,@Code,@Date,@FkEmployee,@Title1,@FkPlant,@Description,@PIC,@PICPosition"

            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PKApplication = SqlDr("Result")
            End While
            SqlDr.Close()

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@Fk", SqlDbType.BigInt).Value = _PKApplication
            SqlCmd.Parameters.Add("@Nik", SqlDbType.VarChar, 30).Value = _NIKMutasion
            'SqlCmd.Parameters.Add("@FkPlant", SqlDbType.BigInt).Value = _FkPlantMutasion
            SqlCmd.Parameters.Add("@FkDepartment", SqlDbType.BigInt).Value = _Department
            SqlCmd.Parameters.Add("@FkPosition", SqlDbType.BigInt).Value = _PositionApplication
            'SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByApplication
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDEmployeeMutasion_EditDetail @Fk,@Nik,@FkDepartment,@FkPosition"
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
    Public Function EditSalary(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        'Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkSalary
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _FkEmployee
            SqlCmd.Parameters.Add("@DateSalary", SqlDbType.Date).Value = _DateSalary
            SqlCmd.Parameters.Add("@THROnly", SqlDbType.Bit).Value = _THROnly
            SqlCmd.Parameters.Add("@BasicSalary", SqlDbType.VarChar).Value = _BasicSalary
            SqlCmd.Parameters.Add("@ContractAllowance", SqlDbType.VarChar).Value = _ContractAllowance
            SqlCmd.Parameters.Add("@MealAllowance", SqlDbType.VarChar).Value = _MealAllowanceSalary
            SqlCmd.Parameters.Add("@EmploymentAllowance", SqlDbType.VarChar).Value = _EmploymentAllowance
            SqlCmd.Parameters.Add("@PositionAllowance", SqlDbType.VarChar).Value = _PositionAllowanceSalary
            SqlCmd.Parameters.Add("@PremiAllowance", SqlDbType.VarChar).Value = _PremiAllowance
            'SqlCmd.Parameters.Add("@OvertimeHour1", SqlDbType.Int).Value = _OvertimeHour1
            'SqlCmd.Parameters.Add("@OvertimeHour2", SqlDbType.Int).Value = _OvertimeHour2
            'SqlCmd.Parameters.Add("@OvertimeHour3", SqlDbType.Int).Value = _OvertimeHour3
            'SqlCmd.Parameters.Add("@OvertimeAllowance1", SqlDbType.Decimal).Value = _OvertimeAllowance1
            'SqlCmd.Parameters.Add("@OvertimeAllowance2", SqlDbType.Decimal).Value = _OvertimeAllowance2
            'SqlCmd.Parameters.Add("@OvertimeAllowance3", SqlDbType.Decimal).Value = _OvertimeAllowance3
            SqlCmd.Parameters.Add("@OthersAllowance", SqlDbType.VarChar).Value = _OthersAloowance
            SqlCmd.Parameters.Add("@COSAllowance", SqlDbType.VarChar).Value = _COSAllowance
            SqlCmd.Parameters.Add("@JamsostekAllowance", SqlDbType.VarChar).Value = _JamsostekAllowance
            SqlCmd.Parameters.Add("@CooperativeAllowance", SqlDbType.VarChar).Value = _CooperativeAllowance
            SqlCmd.Parameters.Add("@THRAllowance", SqlDbType.VarChar).Value = _THRAllowance
            SqlCmd.Parameters.Add("@TotalSalary", SqlDbType.VarChar).Value = _TotalSalary
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 50).Value = _DescriptionSalary
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PicBySalary

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "salary_Edit @Pk,@FkEmployee,@DateSalary,@THROnly,@BasicSalary,@ContractAllowance,@MealAllowance,@EmploymentAllowance,@PositionAllowance,@PremiAllowance,@OthersAllowance,@COSAllowance,@JamsostekAllowance,@CooperativeAllowance,@THRAllowance,@TotalSalary,@Description,@PIC"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            'SqlDr = SqlCmd.ExecuteReader

            'While SqlDr.Read
            '    If Not IsDBNull(SqlDr("Result")) Then _PkSalary = SqlDr("Result")
            'End While
            'SqlDr.Close()

            'SqlCmd.Parameters.Clear()
            'SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkSalary
            'SqlCmd.CommandType = CommandType.Text
            'SqlCmd.CommandText = "SalaryOvertime_Delete @Pk"
            'SqlCmd.Connection = SqlConn
            'SqlCmd.ExecuteNonQuery()

            'For i As Integer = 0 To _dtOvertime.Rows.Count - 1
            '    SqlCmd = New SqlCommand
            '    SqlCmd.Transaction = SqlTransc
            '    SqlCmd.Parameters.Add("@FkSalary", SqlDbType.BigInt).Value = _PkSalary
            '    SqlCmd.Parameters.Add("@FkOvertime", SqlDbType.BigInt).Value = _dtOvertime.Rows(i).Item("Fk_TrHRDEmployeeOvertimeHeader").ToString
            '    SqlCmd.CommandType = CommandType.Text
            '    SqlCmd.CommandText = "SalaryOvertime_Insert @FkSalary, @FkOvertime"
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

    Public Function EditHoliday(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@HolidayCode", SqlDbType.VarChar, 100).Value = _HolidayCode
            SqlCmd.Parameters.Add("@HolidayName", SqlDbType.VarChar, 100).Value = _HolidayName
            SqlCmd.Parameters.Add("@HolidayDate", SqlDbType.DateTime).Value = _HolidayDate
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionHoliday
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBy
            SqlCmd.Parameters.Add("@IsPublicCustCat", SqlDbType.Bit).Value = _IsPublicHoliday
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Holiday_Edit @Pk,@HolidayCode, @HolidayName, @HolidayDate, @Description, @PIC, @IsPublicCustCat "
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

    'housing

    Public Function EditPayrollHousingAllowance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkHousing
            SqlCmd.Parameters.Add("@HousingCode", SqlDbType.VarChar, 20).Value = _HousingCode
            SqlCmd.Parameters.Add("@HousingName", SqlDbType.VarChar, 50).Value = _HousingName
            SqlCmd.Parameters.Add("@HousingDeskripsi", SqlDbType.VarChar, 50).Value = _HousingDescription
            SqlCmd.Parameters.Add("@HousingAllowance", SqlDbType.Int).Value = _HousingAllowance
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 20).Value = _PICByHousing
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HousingAllowance_Edit @Pk, @HousingCode,@HousingName,@HousingDeskripsi, @HousingAllowance, @PIC "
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


    'Position Allowance



    Public Function EditPayrollPositionAllowance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkPosition
            SqlCmd.Parameters.Add("@PositionCode", SqlDbType.VarChar, 20).Value = _PositionCode
            SqlCmd.Parameters.Add("@PositionName", SqlDbType.VarChar, 50).Value = _PositionName
            SqlCmd.Parameters.Add("@PositionDeskripsi", SqlDbType.VarChar, 50).Value = _DescripionPosition
            SqlCmd.Parameters.Add("@PositionAllowance", SqlDbType.Int).Value = _PositionAllowance
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 20).Value = _PICByPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PositionAllowance_Edit @Pk, @PositionCode,@PositionName,@PositionDeskripsi, @PositionAllowance, @PIC "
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




    'Tenure Allowance

    Public Function EditPayrollTenureAllowance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTenure
            SqlCmd.Parameters.Add("@TenureCode", SqlDbType.VarChar, 20).Value = _TenureCode
            SqlCmd.Parameters.Add("@TenureName", SqlDbType.VarChar, 50).Value = _TenureName
            SqlCmd.Parameters.Add("@TenureDeskripsi", SqlDbType.VarChar, 50).Value = _TenureDescription
            SqlCmd.Parameters.Add("@TenureAllowance", SqlDbType.Int).Value = _TenureAllowance
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 20).Value = _PicByTenure
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TenureAllowance_Edit @Pk, @TenureCode,@TenureName,@TenureDeskripsi, @TenureAllowance, @PIC "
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


    'Other Allowance


    Public Function EditPayrollOtherAllowance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkOther
            SqlCmd.Parameters.Add("@OtherCode", SqlDbType.VarChar, 20).Value = _OtherCode
            SqlCmd.Parameters.Add("@OtherName", SqlDbType.VarChar, 50).Value = _OtherName
            SqlCmd.Parameters.Add("@OtherDeskripsi", SqlDbType.VarChar, 50).Value = _OtherDescription
            SqlCmd.Parameters.Add("@OtherAllowance", SqlDbType.Int).Value = _OtherAllowance
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 20).Value = _PicByOther
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OtherAllowance_Edit @Pk, @OtherCode,@OtherName,@OtherDeskripsi, @OtherAllowance, @PIC "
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



    'Meal Allowance


    Public Function EditPayrollMealAllowance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkMeal
            SqlCmd.Parameters.Add("@MealCode", SqlDbType.VarChar, 20).Value = _MealCode
            SqlCmd.Parameters.Add("@MealName", SqlDbType.VarChar, 50).Value = _MealName
            SqlCmd.Parameters.Add("@MealDeskripsi", SqlDbType.VarChar, 50).Value = _MealDescription
            SqlCmd.Parameters.Add("@MealAllowance", SqlDbType.Int).Value = _MealAllowance
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 20).Value = _PicByMeal
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MealAllowance_Edit @Pk, @MealCode,@MealName,@MealDeskripsi, @MealAllowance, @PIC "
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


    'P. Position

    Public Function EditPosition(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkPPosition
            SqlCmd.Parameters.Add("@PositionCode", SqlDbType.VarChar, 20).Value = _PPositionCode
            SqlCmd.Parameters.Add("@PositionName", SqlDbType.VarChar, 50).Value = _PPositionName
            SqlCmd.Parameters.Add("@PositionDeskripsi", SqlDbType.VarChar, 50).Value = _PPositionDescription
            SqlCmd.Parameters.Add("@Vehicle", SqlDbType.Bit).Value = _VehiclePPosition

            SqlCmd.Parameters.Add("@FkDepartmentPos", SqlDbType.BigInt).Value = _FkDepartmentPosition
            SqlCmd.Parameters.Add("@FkPositionHead", SqlDbType.BigInt).Value = _FkPositionHead
            SqlCmd.Parameters.Add("@FkSubordinate", SqlDbType.BigInt).Value = _FkSubordinate

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 20).Value = _PicByPPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Position_Edit @Pk, @PositionCode,@PositionName,@PositionDeskripsi,  @Vehicle,@FkDepartmentPos,@FkPositionHead,@FkSubordinate, @PIC "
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


    'Employee
    Public Function EditEmployee(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PK", SqlDbType.BigInt).Value = _PkEmployee
            'SqlCmd.Parameters.Add("@EmpCode", SqlDbType.VarChar, 20).Value = _Code
            SqlCmd.Parameters.Add("@EmpName", SqlDbType.VarChar, 50).Value = _Name
            SqlCmd.Parameters.Add("@COA", SqlDbType.BigInt).Value = _Fk_MsCOAEmployee
            SqlCmd.Parameters.Add("@FkPosition", SqlDbType.BigInt).Value = _FkPosition
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _Fk_Branch
            SqlCmd.Parameters.Add("@FkDepartment", SqlDbType.BigInt).Value = _FKDepartment
            SqlCmd.Parameters.Add("@FkShift", SqlDbType.BigInt).Value = _Fk_Shift
            'SqlCmd.Parameters.Add("@Rotation", SqlDbType.Bit).Value = _Rotation
            SqlCmd.Parameters.Add("@EmpGrade", SqlDbType.Int).Value = _Grade
            SqlCmd.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = _Email
            SqlCmd.Parameters.Add("@FkSupervisor", SqlDbType.BigInt).Value = _FkSupervisor
            SqlCmd.Parameters.Add("@FkManager", SqlDbType.BigInt).Value = _FkManager
            SqlCmd.Parameters.Add("@EmpLocation", SqlDbType.VarChar, 20).Value = _Location
            SqlCmd.Parameters.Add("@EmpBirthPlace", SqlDbType.VarChar, 50).Value = _BirthPlace
            SqlCmd.Parameters.Add("@TaxStatus", SqlDbType.VarChar, 2).Value = _TaxStatus
            SqlCmd.Parameters.Add("@MaritalStatusEmp", SqlDbType.VarChar, 50).Value = _MaritalStatus
            SqlCmd.Parameters.Add("@EmpGender", SqlDbType.Bit).Value = _Gender
            SqlCmd.Parameters.Add("@EmpStatus", SqlDbType.Bit).Value = _EmpStatus
            SqlCmd.Parameters.Add("@EmpStatusResign", SqlDbType.Bit).Value = _EmpStatusResign
            SqlCmd.Parameters.Add("@EmpCashLoan", SqlDbType.Decimal).Value = _EmpCashLoan
            SqlCmd.Parameters.Add("@EmpLabourUnion", SqlDbType.Bit).Value = _EmpLabourUnion
            SqlCmd.Parameters.Add("@EmpHouseStatus", SqlDbType.VarChar, 50).Value = _HouseStatus
            SqlCmd.Parameters.Add("@EmpReligion", SqlDbType.VarChar, 50).Value = _Religion
            SqlCmd.Parameters.Add("@EmpAddressKTP", SqlDbType.VarChar, 50).Value = _AddressKTP
            SqlCmd.Parameters.Add("@EmpKTPNo", SqlDbType.VarChar, 20).Value = _KTPNo
            SqlCmd.Parameters.Add("@EmpBPJSNo", SqlDbType.VarChar, 20).Value = _BPJSNo
            SqlCmd.Parameters.Add("@EmpNPWPNo", SqlDbType.VarChar, 20).Value = _NPWPNo
            SqlCmd.Parameters.Add("@EmpAccountNo", SqlDbType.VarChar, 50).Value = _AccountNo
            SqlCmd.Parameters.Add("@MobilePhone", SqlDbType.VarChar, 20).Value = _MobilePhone
            SqlCmd.Parameters.Add("@Height", SqlDbType.Int).Value = _Height
            SqlCmd.Parameters.Add("@EmpHobby", SqlDbType.VarChar, 50).Value = _Hobby
            SqlCmd.Parameters.Add("@EmpPhotoName", SqlDbType.VarChar, 50).Value = _Photo.Rows(0).Item("PhotoName")
            'SqlCmd.Parameters.Add("@EmpPhotoByte", SqlDbType.Binary).Value = _Photo.Rows(0).Item("Foto") 'Comment by rano 16-05-2024, change save to file folder
            SqlCmd.Parameters.Add("@EmpDateStart", SqlDbType.Date).Value = _DateStart
            SqlCmd.Parameters.Add("@EmpBirthDate", SqlDbType.Date).Value = _BirthDate
            SqlCmd.Parameters.Add("@EmpNationality", SqlDbType.Bit).Value = _Nationality
            SqlCmd.Parameters.Add("@EmpAddress", SqlDbType.VarChar, 50).Value = _Address
            SqlCmd.Parameters.Add("@EmpSIMNo", SqlDbType.VarChar, 20).Value = _SIMNo
            SqlCmd.Parameters.Add("@EmpJamsostekNo", SqlDbType.VarChar, 20).Value = _JamsostekNo
            SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _FkBank
            SqlCmd.Parameters.Add("@EmpAccountName", SqlDbType.VarChar, 50).Value = _AccountName
            SqlCmd.Parameters.Add("@EmpPhone", SqlDbType.VarChar, 20).Value = _Phone
            SqlCmd.Parameters.Add("@Weight", SqlDbType.Int).Value = _Weight
            SqlCmd.Parameters.Add("@DescriptionEmp", SqlDbType.VarChar, -1).Value = _DescriptionEmp
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByEmployee
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Employee_Edit @PK, @EmpName,@COA,@FkPosition,@FkBranch,@FkDepartment,@FkShift,@EmpGrade,@Email,@FkSupervisor,@FkManager,@EmpLocation,@EmpBirthPlace,@TaxStatus,@MaritalStatusEmp,@EmpGender,@EmpStatus,@EmpStatusResign,@EmpCashLoan,@EmpLabourUnion,@EmpHouseStatus,@EmpReligion,@EmpAddressKTP,@EmpKTPNo,@EmpBPJSNo,@EmpNPWPNo,@EmpAccountNo,@MobilePhone,@Height,@EmpHobby,@EmpPhotoName,@EmpDateStart,@EmpBirthDate,@EmpNationality,@EmpAddress,@EmpSIMNo,@EmpJamsostekNo,@FkBank,@EmpAccountName,@EmpPhone,@Weight,@DescriptionEmp,@PIC"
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
    'Working Hour'
    Public Function RemoveWorkingHour(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkWorking
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByWorking

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "WorkingHour_Delete @Pk, @PIC" ', @PICBranch, @PICPosition"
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
    'Leave Request'
    Public Function RemoveLeaveRequest(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PKLeaveRequest
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByLeaveRequest
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDLeaveRequest_Delete @Pk, @PIC"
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
    'Overtime'
    Public Function RemoveOvertime(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkOvertime
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByOvertime
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Overtime_Delete @Pk, @PIC"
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
    'Attedance'
    Public Function DeleteAttendance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PkTableAttendanceHeader", SqlDbType.BigInt).Value = _PkAttedance
            SqlCmd.Parameters.Add("@LastEditorBy", SqlDbType.BigInt).Value = _PICByAttedance
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Attendance_Delete @PkTableAttendanceHeader, @LastEditorBy"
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
    Public Function RemoveVehicleUsage(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PKVehicleUsage
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 20).Value = _PICByUsage
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VehicleUsage_Delete @Pk, @PIC"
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
    Public Function RemoveTransportAllowance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.VarChar, 10).Value = _TransportAllowanceCode
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByTransportAllowance
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TransportAllowance_Delete @Pk, @PIC"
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

    Public Function RemovePremiAllowance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 10).Value = _PremiAllowanceCode
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByPremiAllowance
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PremiAllowance_Delete @Pk, @PIC"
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

    Public Function RemoveShift(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PKShift
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByShift
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Shift_Delete @Pk, @PIC"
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
    Public Function RemoveApplication(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PKApplication
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByApplication
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDEmployeeMutasion_Delete @Pk, @PIC"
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
    Public Function RemoveSalary(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkSalary
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PicBySalary
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Salary_Delete @Pk, @PIC"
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

    Public Function RemoveHoliday(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBy
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Holiday_Delete @Pk, @PIC"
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

    Public Function RemovePayrollHousingAllowance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkHousing
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 20).Value = _PICByHousing
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HousingAllowance_Delete @Pk, @PIC"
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


    Public Function RemovePayrollPositionAllowance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkPosition
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 20).Value = _PICByPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PositionAllowance_Delete @Pk, @PIC"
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



    Public Function RemovePayrollTenureAllowance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTenure
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 20).Value = _PicByTenure
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TenureAllowance_Delete @Pk, @PIC"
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


    Public Function RemovePayrollOtherAllowance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkOther
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 20).Value = _PicByOther
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OtherAllowance_Delete @Pk, @PIC"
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

    Public Function RemovePayrollMealAllowance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkMeal
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 20).Value = _PicByMeal
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MealAllowance_Delete @Pk, @PIC"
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

    Public Function RemovePosition(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkPPosition
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 20).Value = _PicByPPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Position_Delete @Pk, @PIC"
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

    Public Function Removeemployee(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkEmployee
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 20).Value = _PICByEmployee
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Employee_Delete @Pk, @PIC"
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
    'Payroll Process'
    Public Function CreateAccessTrailPayrollProcess(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByPayrollProcess
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDatePayrollProcess
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PagePayrollProcess
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionPayrollProcess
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

    Public Function CreateActionTrailPayrollProcess(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PagePayrollProcess
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypePayrollProcess
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByPayrollProcess
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDatePayrollProcess
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionPayrollProcess
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailAccess_Insert @Page, @Type, @PIC, @PICDate, @Description"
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
    'Working Hour'
    Public Function CreateAccessTrailWorking(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByWorking
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateWorking
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageWorking
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionWorking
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

    Public Function CreateActionTrailWorking(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageWorking
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeWorking
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByWorking
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateWorking
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionWorking
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailAccess_Insert @Page, @Type, @PIC, @PICDate, @Description"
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
    Public Function CreateActionTrailUsage(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageUsage
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeUsage
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByUsage
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateUsage
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionVehicleUsage
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailAccess_Insert @Page, @Type, @PIC, @PICDate, @Description"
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
    Public Function CreateAccessTrailUsage(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByUsage
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateUsage
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageUsage
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionUsage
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
    Public Function CreateAccessTrailTransportAllowance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByTransportAllowance
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateTransportAllowance
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageTransportAllowance
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescripionTransportAllowance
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

    Public Function CreateActionTrailTransportAllowance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageTransportAllowance
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeTransportAllowance
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByTransportAllowance
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateTransportAllowance
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescripionTransportAllowance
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
    Public Function CreateAccessTrailPremiAllowance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByPremiAllowance
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDatePremiAllowance
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PagePremiAllowance
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionPremiAllowance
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

    Public Function CreateActionTrailPremiAllowance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PagePremiAllowance
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypePremiAllowance
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByPremiAllowance
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDatePremiAllowance
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionPremiAllowance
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

    Public Function CreateAccessTrailShift(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByShift
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateShift
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageShift
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionShift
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

    Public Function CreateActionTrailShift(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageShift
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeShift
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByShift
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateShift
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionShift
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
    Public Function CreateAccessTrailOvertime(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByOvertime
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateOvertime
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageOvertime
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionOvertime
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

    Public Function CreateActionTrailOvertime(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageOvertime
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeOvertime
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByOvertime
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateOvertime
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionOvertime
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
    Public Function CreateAccessTrailApplication(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByApplication
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateApplication
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageApplication
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionApplication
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
    Public Function CreateAccessTrailLeaveRequest(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByLeaveRequest
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateLeaveRequest
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageLeaveRequest
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionLeaveRequest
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

    Public Function CreateActionTrailPAllowance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PagePosition
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypePosition
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByPosition
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDatePosition
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescripionPosition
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
    Public Function CreateAccessTrailPAllowance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByPosition
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDatePosition
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PagePosition
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescripionPosition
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
    Public Function CreateActionTrailPosition(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PagePPosition
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypePPosition
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PicByPPosition
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDatePPosition
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionPPosition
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
    Public Function CreateAccessTrailPosition(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PicByPPosition
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDatePPosition
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PagePPosition
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionPPosition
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
    Public Function CreateActionTrailApplication(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageApplication
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeApplication
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByApplication
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateApplication
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionApplication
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
    Public Function CreateActionTrailLeaveRequest(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageLeaveRequest
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeLeaveRequest
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByLeaveRequest
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateLeaveRequest
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionLeaveRequest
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
    Public Function CreateAccessTrailAttedance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByAttedance
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateAttedance
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageAttedance
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionAttedance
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
    Public Function CreateActionTrailAttedance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageAttedance
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeAttedance
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByAttedance
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateAttedance
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionAttedance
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
    Public Function CreateAccessTrailHousing(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByHousing
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateHousing
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageHousing
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _HousingDescription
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
    Public Function CreateActionTrailHousing(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageHousing
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeHousing
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByHousing
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateHousing
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _HousingDescription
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
    Public Function CreateAccessTrailSalary(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PicBySalary
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateSalary
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageSalary
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionSalary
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

    Public Function CreateActionTrailSalary(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageSalary
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeSalary
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PicBySalary
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateSalary
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionSalary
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

#Region "Approval"
    'Payroll Process'

    Public Function ApprovePayrollProcess(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkPayrollProcess
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorPayroll
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionPayroll
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarksPayroll
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PayrollProcess_Approve @Pk, @PIC, @PICPosition, @ApprovalRemarks"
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

    Public Function RejectPayrollProcess(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkPayrollProcess
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorPayroll
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionPayroll
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarksPayroll
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PayrollProcess_Reject @Pk, @PIC, @PICPosition, @ApprovalRemarks"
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

    'Employee Mutasion'
    Public Function ApproveEmployeeMutasion(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PKApplication
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorMutasion
            'SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionMutasion
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemaksMutasion
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDEmployeeMutasion_Approve @Pk, @PIC, @PICPosition, @ApprovalRemarks"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PKApplication = SqlDr("Result")
            End While
            SqlDr.Close()

            If _PKApplication = 0 Then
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

    Public Function PendingEmployeeMutasion(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PKApplication
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorMutasion
            'SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionMutasion
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemaksMutasion
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDEmployeeMutasion_Pending @Pk, @PIC, @PICPosition, @ApprovalRemarks"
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

    Public Function RejectEmployeeMutasion(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PKApplication
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorMutasion
            'SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionMutasion
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemaksMutasion
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDEmployeeMutasion_Reject @Pk, @PIC, @PICPosition, @ApprovalRemarks"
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

    'Leave Request'
    Public Function ApproveLeaveRequest(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PKLeaveRequest
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorLeaveRequest
            'SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorLeaveRequest
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemaksLeaveRequest
            'SqlCmd.Parameters.Add("@EmpNoRequester", SqlDbType.VarChar, -1).Value = _CodeEmployeeLeaveRequest
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDLeaveRequest_Approve @Pk, @PIC, @PICPosition, @ApprovalRemarks"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PKLeaveRequest = SqlDr("Result")
            End While
            SqlDr.Close()

            If _PKLeaveRequest = 0 Then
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

    Public Function PendingLeaveRequest(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PKLeaveRequest
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorLeaveRequest
            'SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorLeaveRequest
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemaksLeaveRequest
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDLeaveRequest_Pending @Pk, @PIC, @PICPosition, @ApprovalRemarks"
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

    Public Function RejectLeaveRequest(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PKLeaveRequest
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorLeaveRequest
            'SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorLeaveRequest
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemaksLeaveRequest
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDLeaveRequest_Reject @Pk, @PIC, @PICPosition, @ApprovalRemarks"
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

    'Overtime'
    Public Function ApproveOvertime(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkOvertime
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorOvertime
            'SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _FkPlantOvertime
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorOvertime
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemaksOvertime
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Overtime_Approve @Pk, @PIC, @PICPosition, @ApprovalRemarks"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkOvertime = SqlDr("Result")
            End While
            SqlDr.Close()

            If _PkOvertime = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            'SqlCmd.Parameters.Clear()
            'SqlCmd.Parameters.Add("@FkOvertime", SqlDbType.BigInt).Value = _PkOvertime
            'SqlCmd.Parameters.Add("@Value", SqlDbType.Decimal).Value = _ValueOvertime
            'SqlCmd.CommandType = CommandType.Text
            'SqlCmd.CommandText = "OvertimeValue_Insert @FkOvertime, @Value"
            'SqlCmd.Connection = SqlConn
            'SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function


    Public Function OvertimeInsertValuesProcess(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkOvertime


            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OvertimeValueProcess_Insert @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader


            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultPayrollProcess = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function PendingOvertime(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkOvertime
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorOvertime
            'SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorOvertime
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemaksOvertime
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Overtime_Pending @Pk, @PIC, @PICPosition, @ApprovalRemarks"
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

    Public Function RejectOvertime(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkOvertime
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorOvertime
            'SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorOvertime
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemaksOvertime
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Overtime_Reject @Pk, @PIC, @PICPosition, @ApprovalRemarks"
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
    'SDK'
#Region "Salary Paid"
    Public Function PaidSalary(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkSalary
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Salary_Paid @Pk"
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
