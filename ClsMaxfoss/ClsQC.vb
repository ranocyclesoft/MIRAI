Imports System.Data.SqlClient
Imports System.Configuration
Imports ClsMaxfoss.Helpers

Public Class ClsQC
    Dim _IBSConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString()

    'Reject Analysis'
    Dim _PkTrRejectAnalysis As Int64
    Dim _FkAssetRejectAnalysis As Int64
    Dim _RejectAnalysisCode As String
    Dim _RejectDate As DateTime
    Dim _FkWorkOrderRejectAnalysis As Int64
    Dim _FkMachineRejectAnalysis As Int64
    Dim _ApprovalStatus_RejectAnalysis As String
    Dim _ApprovalLevel_RejectAnalysis As Integer
    Dim _ApproverPosition_RejectAnalysis As Int64
    Dim _AlternatePosition_RejectAnalysis As Int64
    Dim _ApprovalRemarks_RejectAnalysis As String
    Dim _PICByRejectAnalysis As Int64
    Dim _PICPositionRejectAnalysis As Int64
    Dim _CreatorPositionRejectAnalysis As Int64
    Dim _PICDateRejectAnalysis As DateTime
    Dim _PageRejectAnalysis As String
    Dim _TypeRejectAnalysis As String
    Dim _DescriptionRejectAnalysis As String
    Dim _SearchTermRejectAnalysis As String
    Dim _CurrentPageRejectAnalysis As Integer
    Dim _ResultRejectAnalysis As Integer
    Dim _ResultRejectAnalysisAuto As String
    Dim _OrderTermRejectAnalysis As String
    Dim _strSearch1RejectAnalysis As String
    Dim _strSearch2RejectAnalysis As String
    Dim _strSearch3RejectAnalysis As String
    Dim _Fk_CreatorUserRejectAnalysis As Int64
    Dim _Fk_EditorUserRejectAnalysis As Int64
    Dim _EditorUserRejectAnalysis As String
    Dim _LastEditDateRejectAnalysis As DateTime
    Dim _EditorPositionRejectAnalysis As Int64
    Dim _dtReject As DataTable
    Dim _FkPlantReject As Int64
    Dim _RejectDestination As String
    Dim _TypeReject As String
    Dim _CreatorByReject As String
    Dim _CreatorDateReject As DateTime
    Dim _LastEditorByReject As String
    Dim _ApprovalLevelReject As Integer
    Dim _ApprovalPositionReject As Int64
    Dim _AlternatePositionReject As Int64
    Dim _LastEdiorDateReject As DateTime
    Dim _TimeReject As String
    Dim _Raw As Integer
    Dim _Crack As Integer
    Dim _Shrink As Integer
    Dim _Fill As Integer
    Dim _Inject As Integer
    Dim _Other As Integer
    Dim _TotalReject As Integer
    Dim _MachineReject As String
    Dim _ItemReject As String
    Dim _ItemNameReject As String
    Dim _FkPICPositionReject As Int64
    Dim _PlantReject As String
    Dim _WorkOrderReject As String
    Dim _Fk_MsItemPlan As Int64
    Dim _Fk_MsMachinePlan As Int64
    Dim _FkWarehouseReject As Int64
    Dim _WarehouseReject As String
    Dim _StockType As String
    Dim _dtPacking As DataTable
    Dim _RejectWeight As String

    'Weight Data'
    Dim _PkTrWeightData As Int64
    Dim _WeightDataCode As String
    Dim _WeightDate As DateTime
    Dim _FkWorkOrderWeightData As Int64
    Dim _ApprovalStatus_WeightData As String
    Dim _ApprovalLevel_WeightData As Integer
    Dim _ApproverPosition_WeightData As Int64
    Dim _AlternatePosition_WeightData As Int64
    Dim _ApprovalRemarks_WeightData As String
    Dim _PICByWeightData As Int64
    Dim _PICPositionWeightData As Int64
    Dim _CreatorPositionWeightData As Int64
    Dim _PICDateWeightData As DateTime
    Dim _PageWeightData As String
    Dim _TypeWeightData As String
    Dim _DescriptionWeightData As String
    Dim _SearchTermWeightData As String
    Dim _CurrentPageWeightData As Integer
    Dim _ResultWeightData As Integer
    Dim _ResultWeightDataAuto As String
    Dim _OrderTermWeightData As String
    Dim _strSearch1WeightData As String
    Dim _strSearch2WeightData As String
    Dim _strSearch3WeightData As String
    Dim _Fk_CreatorUserWeightData As Int64
    Dim _Fk_EditorUserWeightData As Int64
    Dim _EditorUserWeightData As String
    Dim _LastEditDateWeightData As DateTime
    Dim _EditorPositionWeightData As Int64
    Dim _dtWeightData As DataTable
    Dim _FkPlantWeightData As Int64
    Dim _PlantWeight As String
    Dim _FkItemWeightData As Int64
    Dim _LastEditorByWeightData As String
    Dim _CreatorByWeightData As String
    Dim _ItemCodeWeight As String
    Dim _ItemNameWeight As String
    Dim _FkPICPositionWeightData As Int64
    Dim _WorkOrderWeight As String
#Region "Property"
    'Reject Analysis'
    Public Property dtPacking As DataTable
        Get
            dtPacking = _dtPacking
        End Get
        Set(ByVal value As DataTable)
            _dtPacking = value
        End Set
    End Property
    Public Property StockType As String
        Get
            StockType = _StockType
        End Get
        Set(ByVal value As String)
            _StockType = value
        End Set

    End Property
    Public Property WarehouseReject As String
        Get
            WarehouseReject = _WarehouseReject
        End Get
        Set(ByVal value As String)
            _WarehouseReject = value
        End Set

    End Property
    Public Property FkWarehouseReject As Int64
        Get
            FkWarehouseReject = _FkWarehouseReject
        End Get
        Set(ByVal value As Int64)
            _FkWarehouseReject = value
        End Set
    End Property
    Public Property FkMsItemPlan As Int64
        Get
            FkMsItemPlan = _Fk_MsItemPlan
        End Get
        Set(ByVal value As Int64)
            _Fk_MsItemPlan = value
        End Set
    End Property
    Public Property FkMsMachinePlan As Int64
        Get
            FkMsMachinePlan = _Fk_MsMachinePlan
        End Get
        Set(ByVal value As Int64)
            _Fk_MsMachinePlan = value
        End Set
    End Property
    Public Property TotalReject As Integer
        Get
            TotalReject = _TotalReject
        End Get
        Set(ByVal value As Integer)
            _TotalReject = value
        End Set

    End Property
    Public Property Other As Integer
        Get
            Other = _Other
        End Get
        Set(ByVal value As Integer)
            _Other = value
        End Set

    End Property
    Public Property Inject As Integer
        Get
            Inject = _Inject
        End Get
        Set(ByVal value As Integer)
            _Inject = value
        End Set

    End Property
    Public Property Fill As Integer
        Get
            Fill = _Fill
        End Get
        Set(ByVal value As Integer)
            _Fill = value
        End Set

    End Property
    Public Property Shrink As Integer
        Get
            Shrink = _Shrink
        End Get
        Set(ByVal value As Integer)
            _Shrink = value
        End Set

    End Property
    Public Property Crack As Integer
        Get
            Crack = _Crack
        End Get
        Set(ByVal value As Integer)
            _Crack = value
        End Set

    End Property
    Public Property Raw As Integer
        Get
            Raw = _Raw
        End Get
        Set(ByVal value As Integer)
            _Raw = value
        End Set

    End Property
    Public Property PlantReject As String
        Get
            PlantReject = _PlantReject
        End Get
        Set(ByVal value As String)
            _PlantReject = value
        End Set

    End Property
    Public Property ItemReject As String
        Get
            ItemReject = _ItemReject
        End Get
        Set(ByVal value As String)
            _ItemReject = value
        End Set

    End Property
    Public Property WeightReject As String
        Get
            WeightReject = _RejectWeight
        End Get
        Set(ByVal value As String)
            _RejectWeight = value
        End Set

    End Property
    Public Property WorkOrderReject As String
        Get
            WorkOrderReject = _WorkOrderReject
        End Get
        Set(ByVal value As String)
            _WorkOrderReject = value
        End Set

    End Property
    Public Property ItemNameReject As String
        Get
            ItemNameReject = _ItemNameReject
        End Get
        Set(ByVal value As String)
            _ItemNameReject = value
        End Set

    End Property
    Public Property MachineReject As String
        Get
            MachineReject = _MachineReject
        End Get
        Set(ByVal value As String)
            _MachineReject = value
        End Set

    End Property
    Public Property TimeReject As String
        Get
            TimeReject = _TimeReject
        End Get
        Set(ByVal value As String)
            _TimeReject = value
        End Set

    End Property
    Public Property CreatorByReject As String
        Get
            CreatorByReject = _CreatorByReject
        End Get
        Set(ByVal value As String)
            _CreatorByReject = value
        End Set

    End Property
    Public Property LastEditorByReject As String
        Get
            LastEditorByReject = _LastEditorByReject
        End Get
        Set(ByVal value As String)
            _LastEditorByReject = value
        End Set

    End Property
    Public Property CreatorDateReject As DateTime
        Get
            CreatorDateReject = _CreatorDateReject
        End Get
        Set(ByVal value As DateTime)
            _CreatorDateReject = value
        End Set

    End Property
    Public Property ApprovalLevelReject As Integer
        Get
            ApprovalLevelReject = _ApprovalLevelReject
        End Get
        Set(ByVal value As Integer)
            _ApprovalLevelReject = value
        End Set
    End Property
    Public Property FkPICPositionReject As Int64
        Get
            FkPICPositionReject = _FkPICPositionReject
        End Get
        Set(ByVal value As Int64)
            _FkPICPositionReject = value
        End Set
    End Property
    Public Property ApprovalPositionReject As Int64
        Get
            ApprovalPositionReject = _ApprovalPositionReject
        End Get
        Set(ByVal value As Int64)
            _ApprovalPositionReject = value
        End Set
    End Property
    Public Property AlternatePositionReject As Int64
        Get
            AlternatePositionReject = _AlternatePositionReject
        End Get
        Set(ByVal value As Int64)
            _AlternatePositionReject = value
        End Set
    End Property
    Public Property LastEditorDateReject As DateTime
        Get
            LastEditorDateReject = _LastEdiorDateReject
        End Get
        Set(ByVal value As DateTime)
            _LastEdiorDateReject = value
        End Set
    End Property
    Public Property FkPlantRejectAnalysis As Int64
        Get
            FkPlantRejectAnalysis = _FkPlantReject
        End Get
        Set(ByVal value As Int64)
            _FkPlantReject = value
        End Set
    End Property
    Public Property Pk_TrRejectAnalysis As Int64
        Get
            Pk_TrRejectAnalysis = _PkTrRejectAnalysis
        End Get
        Set(ByVal value As Int64)
            _PkTrRejectAnalysis = value
        End Set
    End Property
    Public Property dtRejectAnalysis As DataTable
        Get
            dtRejectAnalysis = _dtReject
        End Get
        Set(ByVal value As DataTable)
            _dtReject = value
        End Set
    End Property
    Public Property FkAssetReject As Int64
        Get
            FkAssetReject = _FkAssetRejectAnalysis
        End Get
        Set(ByVal value As Int64)
            _FkAssetRejectAnalysis = value
        End Set
    End Property
    Public Property RejectAnalysisCode As String
        Get
            RejectAnalysisCode = _RejectAnalysisCode
        End Get
        Set(ByVal value As String)
            _RejectAnalysisCode = value
        End Set
    End Property
    Public Property TypeReject As String
        Get
            TypeReject = _TypeReject
        End Get
        Set(ByVal value As String)
            _TypeReject = value
        End Set
    End Property
    Public Property RejectDestination As String
        Get
            RejectDestination = _RejectDestination
        End Get
        Set(ByVal value As String)
            _RejectDestination = value
        End Set
    End Property
    Public Property RejectAnalysisDate As DateTime
        Get
            RejectAnalysisDate = _RejectDate
        End Get
        Set(ByVal value As DateTime)
            _RejectDate = value
        End Set
    End Property
    Public Property FkWorkOrderRejectAnalysis As Int64
        Get
            FkWorkOrderRejectAnalysis = _FkWorkOrderRejectAnalysis
        End Get
        Set(ByVal value As Int64)
            _FkWorkOrderRejectAnalysis = value
        End Set
    End Property
    Public Property FkMachineRejectAnalysis As Int64
        Get
            FkMachineRejectAnalysis = _FkMachineRejectAnalysis
        End Get
        Set(ByVal value As Int64)
            _FkMachineRejectAnalysis = value
        End Set
    End Property
    Public Property ApprovalStatusRejectAnalysis As String
        Get
            ApprovalStatusRejectAnalysis = _ApprovalStatus_RejectAnalysis
        End Get
        Set(ByVal value As String)
            _ApprovalStatus_RejectAnalysis = value
        End Set
    End Property
    Public Property ApprovalLevelRejectAnalysis As Integer
        Get
            ApprovalLevelRejectAnalysis = _ApprovalLevel_RejectAnalysis
        End Get
        Set(ByVal value As Integer)
            _ApprovalLevel_RejectAnalysis = value
        End Set
    End Property
    Public Property ApproverPositionRejectAnalysis As Int64
        Get
            ApproverPositionRejectAnalysis = _ApproverPosition_RejectAnalysis
        End Get
        Set(ByVal value As Int64)
            _ApproverPosition_RejectAnalysis = value
        End Set
    End Property
    Public Property AlternatePositionRejectAnalysis As Int64
        Get
            AlternatePositionRejectAnalysis = _AlternatePosition_RejectAnalysis
        End Get
        Set(ByVal value As Int64)
            _AlternatePosition_RejectAnalysis = value
        End Set
    End Property
    Public Property ApprovalRemarksRejectAnalysis As String
        Get
            ApprovalRemarksRejectAnalysis = _ApprovalRemarks_RejectAnalysis
        End Get
        Set(ByVal value As String)
            _ApprovalRemarks_RejectAnalysis = value
        End Set
    End Property
    Public Property PICByRejectAnalysis As Int64
        Get
            PICByRejectAnalysis = _PICByRejectAnalysis
        End Get
        Set(ByVal value As Int64)
            _PICByRejectAnalysis = value
        End Set
    End Property
    Public Property PICPositionRejectAnalysis As Int64
        Get
            PICPositionRejectAnalysis = _PICPositionRejectAnalysis
        End Get
        Set(ByVal value As Int64)
            _PICPositionRejectAnalysis = value
        End Set
    End Property
    Public Property CreatorPositionRejectAnalysis As Int64
        Get
            CreatorPositionRejectAnalysis = _CreatorPositionRejectAnalysis
        End Get
        Set(ByVal value As Int64)
            _CreatorPositionRejectAnalysis = value
        End Set
    End Property
    Public Property PICDateRejectAnalysis As DateTime
        Get
            PICDateRejectAnalysis = _PICDateRejectAnalysis
        End Get
        Set(ByVal value As DateTime)
            _PICDateRejectAnalysis = value
        End Set
    End Property
    Public Property PageRejectAnalysis As String
        Get
            PageRejectAnalysis = _PageRejectAnalysis
        End Get
        Set(ByVal value As String)
            _PageRejectAnalysis = value
        End Set
    End Property
    Public Property TypeRejectAnalysis As String
        Get
            TypeRejectAnalysis = _TypeRejectAnalysis
        End Get
        Set(ByVal value As String)
            _TypeRejectAnalysis = value
        End Set
    End Property
    Public Property DescriptionRejectAnalysis As String
        Get
            DescriptionRejectAnalysis = _DescriptionRejectAnalysis
        End Get
        Set(ByVal value As String)
            _DescriptionRejectAnalysis = value
        End Set
    End Property
    Public Property SearchTermRejectAnalysis As String
        Get
            SearchTermRejectAnalysis = _SearchTermRejectAnalysis
        End Get
        Set(ByVal value As String)
            _SearchTermRejectAnalysis = value
        End Set
    End Property
    Public Property CurrentPageRejectAnalysis As Integer
        Get
            CurrentPageRejectAnalysis = _CurrentPageRejectAnalysis
        End Get
        Set(ByVal value As Integer)
            _CurrentPageRejectAnalysis = value
        End Set
    End Property
    Public Property Fk_CreatorUserRejectAnalysis() As Int64
        Get
            Fk_CreatorUserRejectAnalysis = _Fk_CreatorUserRejectAnalysis
        End Get
        Set(ByVal value As Int64)
            _Fk_CreatorUserRejectAnalysis = value
        End Set
    End Property
    Public ReadOnly Property ResultRejectAnalysisAuto() As String
        Get
            ResultRejectAnalysisAuto = _ResultRejectAnalysisAuto
        End Get
    End Property

    Public ReadOnly Property ResultRejectAnalysis() As Integer
        Get
            ResultRejectAnalysis = _ResultRejectAnalysis
        End Get
    End Property
    Public Property OrderTermRejectAnalysis As String
        Get
            OrderTermRejectAnalysis = _OrderTermRejectAnalysis
        End Get
        Set(ByVal value As String)
            _OrderTermRejectAnalysis = value
        End Set
    End Property
    Public Property strSearch1RejectAnalysis As String
        Get
            strSearch1RejectAnalysis = _strSearch1RejectAnalysis
        End Get
        Set(ByVal value As String)
            _strSearch1RejectAnalysis = value
        End Set
    End Property
    Public Property strSearch2RejectAnalysis As String
        Get
            strSearch2RejectAnalysis = _strSearch2RejectAnalysis
        End Get
        Set(ByVal value As String)
            _strSearch2RejectAnalysis = value
        End Set
    End Property
    Public Property strSearch3RejectAnalysis As String
        Get
            strSearch3RejectAnalysis = _strSearch3RejectAnalysis
        End Get
        Set(ByVal value As String)
            _strSearch3RejectAnalysis = value
        End Set
    End Property

    Public Property Fk_EditorUserRejectAnalysis() As Int64
        Get
            Fk_EditorUserRejectAnalysis = _Fk_EditorUserRejectAnalysis
        End Get
        Set(ByVal value As Int64)
            _Fk_EditorUserRejectAnalysis = value
        End Set
    End Property

    Public Property EditorUserRejectAnalysis As String
        Get
            EditorUserRejectAnalysis = _EditorUserRejectAnalysis
        End Get
        Set(ByVal value As String)
            _EditorUserRejectAnalysis = value
        End Set
    End Property
    Public Property LastEditDateRejectAnalysis As DateTime
        Get
            LastEditDateRejectAnalysis = _LastEditDateRejectAnalysis
        End Get
        Set(ByVal value As DateTime)
            _LastEditDateRejectAnalysis = value
        End Set
    End Property
    Public Property EditorPositionRejectAnalysis As Int64
        Get
            EditorPositionRejectAnalysis = _EditorPositionRejectAnalysis
        End Get
        Set(ByVal value As Int64)
            _EditorPositionRejectAnalysis = value
        End Set
    End Property

    'Weight Data'
    Public Property FkPICPositionWeight As Int64
        Get
            FkPICPositionWeight = _FkPICPositionWeightData
        End Get
        Set(ByVal value As Int64)
            _FkPICPositionWeightData = value
        End Set
    End Property
    Public Property FkPlantWeightData As Int64
        Get
            FkPlantWeightData = _FkPlantWeightData
        End Get
        Set(ByVal value As Int64)
            _FkPlantWeightData = value
        End Set
    End Property
    Public Property Pk_TrWeightData As Int64
        Get
            Pk_TrWeightData = _PkTrWeightData
        End Get
        Set(ByVal value As Int64)
            _PkTrWeightData = value
        End Set
    End Property
    Public Property WeightDate As DateTime
        Get
            WeightDate = _WeightDate
        End Get
        Set(ByVal value As DateTime)
            _WeightDate = value
        End Set
    End Property
    Public Property dtWeightData As DataTable
        Get
            dtWeightData = _dtWeightData
        End Get
        Set(ByVal value As DataTable)
            _dtWeightData = value
        End Set
    End Property
    Public Property WeightDataCode As String
        Get
            WeightDataCode = _WeightDataCode
        End Get
        Set(ByVal value As String)
            _WeightDataCode = value
        End Set
    End Property
    Public Property ItemCodeWeight As String
        Get
            ItemCodeWeight = _ItemCodeWeight
        End Get
        Set(ByVal value As String)
            _ItemCodeWeight = value
        End Set
    End Property
    Public Property WorkOrderWeight As String
        Get
            WorkOrderWeight = _WorkOrderWeight
        End Get
        Set(ByVal value As String)
            _WorkOrderWeight = value
        End Set
    End Property
    Public Property ItemNameWeight As String
        Get
            ItemNameWeight = _ItemNameWeight
        End Get
        Set(ByVal value As String)
            _ItemNameWeight = value
        End Set
    End Property
    Public Property PlantWeight As String
        Get
            PlantWeight = _PlantWeight
        End Get
        Set(ByVal value As String)
            _PlantWeight = value
        End Set
    End Property
    Public Property FkWorkOrderWeightData As Int64
        Get
            FkWorkOrderWeightData = _FkWorkOrderWeightData
        End Get
        Set(ByVal value As Int64)
            _FkWorkOrderWeightData = value
        End Set
    End Property
    Public Property FkItemWeightData As Int64
        Get
            FkItemWeightData = _FkItemWeightData
        End Get
        Set(ByVal value As Int64)
            _FkItemWeightData = value
        End Set
    End Property
    Public Property CreatorByWeightData As String
        Get
            CreatorByWeightData = _CreatorByWeightData
        End Get
        Set(ByVal value As String)
            _CreatorByWeightData = value
        End Set
    End Property
    Public Property ApprovalStatusWeightData As String
        Get
            ApprovalStatusWeightData = _ApprovalStatus_WeightData
        End Get
        Set(ByVal value As String)
            _ApprovalStatus_WeightData = value
        End Set
    End Property
    Public Property ApprovalLevelWeightData As Integer
        Get
            ApprovalLevelWeightData = _ApprovalLevel_WeightData
        End Get
        Set(ByVal value As Integer)
            _ApprovalLevel_WeightData = value
        End Set
    End Property
    Public Property ApproverPositionWeightData As Int64
        Get
            ApproverPositionWeightData = _ApproverPosition_WeightData
        End Get
        Set(ByVal value As Int64)
            _ApproverPosition_WeightData = value
        End Set
    End Property
    Public Property AlternatePositionWeightData As Int64
        Get
            AlternatePositionWeightData = _AlternatePosition_WeightData
        End Get
        Set(ByVal value As Int64)
            _AlternatePosition_WeightData = value
        End Set
    End Property
    Public Property ApprovalRemarksWeightData As String
        Get
            ApprovalRemarksWeightData = _ApprovalRemarks_WeightData
        End Get
        Set(ByVal value As String)
            _ApprovalRemarks_WeightData = value
        End Set
    End Property
    Public Property PICByWeightData As Int64
        Get
            PICByWeightData = _PICByWeightData
        End Get
        Set(ByVal value As Int64)
            _PICByWeightData = value
        End Set
    End Property
    Public Property PICPositionWeightData As Int64
        Get
            PICPositionWeightData = _PICPositionWeightData
        End Get
        Set(ByVal value As Int64)
            _PICPositionWeightData = value
        End Set
    End Property
    Public Property CreatorPositionWeightData As Int64
        Get
            CreatorPositionWeightData = _CreatorPositionWeightData
        End Get
        Set(ByVal value As Int64)
            _CreatorPositionWeightData = value
        End Set
    End Property
    Public Property PICDateWeightData As DateTime
        Get
            PICDateWeightData = _PICDateWeightData
        End Get
        Set(ByVal value As DateTime)
            _PICDateWeightData = value
        End Set
    End Property
    Public Property PageWeightData As String
        Get
            PageWeightData = _PageWeightData
        End Get
        Set(ByVal value As String)
            _PageWeightData = value
        End Set
    End Property
    Public Property LastEditorByWeightData As String
        Get
            LastEditorByWeightData = _LastEditorByWeightData
        End Get
        Set(ByVal value As String)
            _LastEditorByWeightData = value
        End Set
    End Property
    Public Property TypeWeightData As String
        Get
            TypeWeightData = _TypeWeightData
        End Get
        Set(ByVal value As String)
            _TypeWeightData = value
        End Set
    End Property
    Public Property DescriptionWeightData As String
        Get
            DescriptionWeightData = _DescriptionWeightData
        End Get
        Set(ByVal value As String)
            _DescriptionWeightData = value
        End Set
    End Property
    Public Property SearchTermWeightData As String
        Get
            SearchTermWeightData = _SearchTermWeightData
        End Get
        Set(ByVal value As String)
            _SearchTermWeightData = value
        End Set
    End Property
    Public Property CurrentPageWeightData As Integer
        Get
            CurrentPageWeightData = _CurrentPageWeightData
        End Get
        Set(ByVal value As Integer)
            _CurrentPageWeightData = value
        End Set
    End Property
    Public Property Fk_CreatorUserWeightData() As Int64
        Get
            Fk_CreatorUserWeightData = _Fk_CreatorUserWeightData
        End Get
        Set(ByVal value As Int64)
            _Fk_CreatorUserWeightData = value
        End Set
    End Property
    Public ReadOnly Property ResultWeightDataAuto() As String
        Get
            ResultWeightDataAuto = _ResultWeightDataAuto
        End Get
    End Property

    Public ReadOnly Property ResultWeightData() As Integer
        Get
            ResultWeightData = _ResultWeightData
        End Get
    End Property
    Public Property OrderTermWeightData As String
        Get
            OrderTermWeightData = _OrderTermWeightData
        End Get
        Set(ByVal value As String)
            _OrderTermWeightData = value
        End Set
    End Property
    Public Property strSearch1WeightData As String
        Get
            strSearch1WeightData = _strSearch1WeightData
        End Get
        Set(ByVal value As String)
            _strSearch1WeightData = value
        End Set
    End Property
    Public Property strSearch2WeightData As String
        Get
            strSearch2WeightData = _strSearch2WeightData
        End Get
        Set(ByVal value As String)
            _strSearch2WeightData = value
        End Set
    End Property
    Public Property strSearch3WeightData As String
        Get
            strSearch3WeightData = _strSearch3WeightData
        End Get
        Set(ByVal value As String)
            _strSearch3WeightData = value
        End Set
    End Property

    Public Property Fk_EditorUserWeightData() As Int64
        Get
            Fk_EditorUserWeightData = _Fk_EditorUserWeightData
        End Get
        Set(ByVal value As Int64)
            _Fk_EditorUserWeightData = value
        End Set
    End Property

    Public Property EditorUserWeightData As String
        Get
            EditorUserWeightData = _EditorUserWeightData
        End Get
        Set(ByVal value As String)
            _EditorUserWeightData = value
        End Set
    End Property
    Public Property LastEditDateWeightData As DateTime
        Get
            LastEditDateWeightData = _LastEditDateWeightData
        End Get
        Set(ByVal value As DateTime)
            _LastEditDateWeightData = value
        End Set
    End Property
    Public Property EditorPositionWeightData As Int64
        Get
            EditorPositionWeightData = _EditorPositionWeightData
        End Get
        Set(ByVal value As Int64)
            _EditorPositionWeightData = value
        End Set
    End Property
#End Region
#Region "Retrieve"
    'Weight Data'
    Public Function RetrieveWeightDataByPk(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTrWeightData
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "WeightData_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("WeightDataCode")) Then _WeightDataCode = SqlDr("WeightDataCode")
                If Not IsDBNull(SqlDr("WeightDate")) Then _WeightDate = SqlDr("WeightDate")
                If Not IsDBNull(SqlDr("Fk_WorkOrder")) Then _FkWorkOrderWeightData = SqlDr("Fk_WorkOrder")
                If Not IsDBNull(SqlDr("WorkOrderCode")) Then _WorkOrderWeight = SqlDr("WorkOrderCode")
                If Not IsDBNull(SqlDr("Fk_Item")) Then _FkItemWeightData = SqlDr("Fk_Item")
                If Not IsDBNull(SqlDr("ItemParentCode")) Then _ItemCodeWeight = SqlDr("ItemParentCode")
                If Not IsDBNull(SqlDr("ItemParentName")) Then _ItemNameWeight = SqlDr("ItemParentName")
                If Not IsDBNull(SqlDr("Fk_PlantWeight")) Then _FkPlantWeightData = SqlDr("Fk_PlantWeight")
                If Not IsDBNull(SqlDr("BranchCode")) Then _PlantWeight = SqlDr("BranchCode")
                If Not IsDBNull(SqlDr("CreatedByWA")) Then _CreatorByWeightData = SqlDr("CreatedByWA")
                If Not IsDBNull(SqlDr("LastApprovedByWA")) Then _LastEditorByWeightData = SqlDr("LastApprovedByWA")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditDateWeightData = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("ApprovalStatus_WeightData")) Then _ApprovalStatus_WeightData = SqlDr("ApprovalStatus_WeightData")
                If Not IsDBNull(SqlDr("ApprovalRemaks_WeightData")) Then _ApprovalRemarks_WeightData = SqlDr("ApprovalRemaks_WeightData")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveWeightDataApprovalSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@WDCode", SqlDbType.VarChar, 20).Value = _strSearch1WeightData
            SqlCmd.Parameters.Add("@WDStartDate", SqlDbType.VarChar, 10).Value = If(_strSearch2WeightData = "", "", CommonHelper.ConvertDateToString(CDate(_strSearch2WeightData)))
            SqlCmd.Parameters.Add("@WDEndDate", SqlDbType.VarChar, 10).Value = If(_strSearch3WeightData = "", "", CommonHelper.ConvertDateToString(CDate(_strSearch3WeightData)))
            'SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.VarChar, 50).Value = _strSearch2

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermWeightData
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageWeightData
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermWeightData
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "WeightDataApproval_RetrieveBySearch @WDCode,@WDStartDate,@WDEndDate ,@SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveApprovalWeightData(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermWeightData
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageWeightData
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermWeightData
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "WeightDataApproval_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveDetilWeightData(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTrWeightData
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "WeightDataDetail_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function WeightData_GetLastRunningNumber(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@WDForm", SqlDbType.VarChar, 10).Value = _FkPlantWeightData
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "WeightData_GetLastRunningNumber @WDForm"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultWeightDataAuto = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveWeightDataSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@WDCode", SqlDbType.VarChar, 20).Value = _strSearch1WeightData
            SqlCmd.Parameters.Add("@WDStartDate", SqlDbType.VarChar, 50).Value = _strSearch2WeightData
            SqlCmd.Parameters.Add("@WDEndDate", SqlDbType.VarChar, 50).Value = _strSearch3WeightData
            'SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.VarChar, 50).Value = _strSearch2

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermWeightData
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageWeightData
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermWeightData
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "WeightData_RetrieveBySearch @WDCode,@WDStartDate,@WDEndDate ,@SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveWeightData(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermWeightData
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageWeightData
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermWeightData
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "WeightData_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    'Reject Analysis'
    Public Function RetrieveYear(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermRejectAnalysis
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageRejectAnalysis
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermRejectAnalysis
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
    Public Function RejectAnalysis_GetLastRunningNumber(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@RAForm", SqlDbType.VarChar, 10).Value = _FkPlantReject
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "RejectAnalysis_GetLastRunningNumber @RAForm"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultRejectAnalysisAuto = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveRejectAnalysisSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@RejectCode", SqlDbType.VarChar, 20).Value = _strSearch1RejectAnalysis
            SqlCmd.Parameters.Add("@WOCode", SqlDbType.VarChar, 50).Value = _strSearch2RejectAnalysis
            SqlCmd.Parameters.Add("@ItemName", SqlDbType.VarChar, 50).Value = _strSearch3RejectAnalysis
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermRejectAnalysis
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageRejectAnalysis
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermRejectAnalysis
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "RejectAnalysis_RetrieveBySearch @RejectCode,@WOCode,@ItemName, @SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveRejectAnalysisByPk(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTrRejectAnalysis
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "RejectAnalysis_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("RejectAnalysisCode")) Then _RejectAnalysisCode = SqlDr("RejectAnalysisCode")
                If Not IsDBNull(SqlDr("RejectDate")) Then _RejectDate = SqlDr("RejectDate")
                If Not IsDBNull(SqlDr("Fk_WorkOrder")) Then _FkWorkOrderRejectAnalysis = SqlDr("Fk_WorkOrder")
                If Not IsDBNull(SqlDr("WorkOrderCode")) Then _WorkOrderReject = SqlDr("WorkOrderCode")
                If Not IsDBNull(SqlDr("Fk_MsAsset")) Then _FkAssetRejectAnalysis = SqlDr("Fk_MsAsset")
                If Not IsDBNull(SqlDr("ItemParentCode")) Then _ItemReject = SqlDr("ItemParentCode")
                If Not IsDBNull(SqlDr("ItemParentName")) Then _ItemNameReject = SqlDr("ItemParentName")
                If Not IsDBNull(SqlDr("Weight")) Then _RejectWeight = SqlDr("Weight")
                If Not IsDBNull(SqlDr("Fk_PlantReject")) Then _FkPlantReject = SqlDr("Fk_PlantReject")
                If Not IsDBNull(SqlDr("BranchCode")) Then _PlantReject = SqlDr("BranchCode")
                If Not IsDBNull(SqlDr("StockType")) Then _StockType = SqlDr("StockType")
                If Not IsDBNull(SqlDr("TypeReject")) Then _TypeReject = SqlDr("TypeReject")
                If Not IsDBNull(SqlDr("DestinationReject")) Then _RejectDestination = SqlDr("DestinationReject")
                If Not IsDBNull(SqlDr("Fk_WarehouseReject")) Then _FkWarehouseReject = SqlDr("Fk_WarehouseReject")
                If Not IsDBNull(SqlDr("WarehouseName")) Then _WarehouseReject = SqlDr("WarehouseName")
                If Not IsDBNull(SqlDr("CreatedByRA")) Then _CreatorByReject = SqlDr("CreatedByRA")
                If Not IsDBNull(SqlDr("LastApprovedByRA")) Then _LastEditorByReject = SqlDr("LastApprovedByRA")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEdiorDateReject = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("ApprovalStatus_DataReject")) Then _ApprovalStatus_RejectAnalysis = SqlDr("ApprovalStatus_DataReject")
                If Not IsDBNull(SqlDr("ApprovalRemaks_DataReject")) Then _ApprovalRemarks_RejectAnalysis = SqlDr("ApprovalRemaks_DataReject")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveDetilRejectAnalysis(ByRef dsData As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTrRejectAnalysis
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "RejectAnalysisDetail_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveDetilPackingRejectAnalysis(ByRef dsData As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTrRejectAnalysis
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "RejectAnalysisPackingDetail_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveRejectAnalysisApprovalSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@RejectCode", SqlDbType.VarChar, 20).Value = _strSearch1RejectAnalysis
            SqlCmd.Parameters.Add("@RejectName", SqlDbType.VarChar, 50).Value = _strSearch2RejectAnalysis
            'SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.VarChar, 50).Value = _strSearch2

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermRejectAnalysis
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageRejectAnalysis
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermRejectAnalysis
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "RejectAnalysisApproval_RetrieveBySearch @RejectCode,@RejectName, @SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveRejectAnalysis(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermRejectAnalysis
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageRejectAnalysis
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermRejectAnalysis
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "RejectAnalysis_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveRejectAnalysisApproval(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermRejectAnalysis
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageRejectAnalysis
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermRejectAnalysis
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "RejectAnalysisApproval_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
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
    'Reject Analysis'
    Public Function CreateRejectAnalysis(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim Sqldr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 20).Value = _RejectAnalysisCode
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _RejectDate
            SqlCmd.Parameters.Add("@FkWO", SqlDbType.BigInt).Value = _FkWorkOrderRejectAnalysis
            SqlCmd.Parameters.Add("@FkAsset", SqlDbType.BigInt).Value = _FkAssetRejectAnalysis
            SqlCmd.Parameters.Add("@Weight", SqlDbType.VarChar, 10).Value = _RejectWeight
            SqlCmd.Parameters.Add("@FkPlantReject", SqlDbType.BigInt).Value = _FkPlantReject
            SqlCmd.Parameters.Add("@StockType", SqlDbType.VarChar, 10).Value = _StockType
            SqlCmd.Parameters.Add("@TypeReject", SqlDbType.VarChar, 30).Value = _TypeReject
            SqlCmd.Parameters.Add("@RejectDestination", SqlDbType.VarChar, 20).Value = _RejectDestination
            SqlCmd.Parameters.Add("@FkWarehouseReject", SqlDbType.BigInt).Value = _FkWarehouseReject
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByRejectAnalysis
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionRejectAnalysis
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "RejectAnalysis_Insert @Code,@Date,@FkWO,@FkAsset, @Weight, @FkPlantReject, @StockType, @TypeReject, @RejectDestination, @FkWarehouseReject, @PIC, @PICPosition"
            SqlCmd.Connection = SqlConn
            Sqldr = SqlCmd.ExecuteReader

            While Sqldr.Read
                If Not IsDBNull(Sqldr("Result")) Then _PkTrRejectAnalysis = Convert.ToInt64(Sqldr("Result"))
            End While
            Sqldr.Close()

            If _PkTrRejectAnalysis = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            For i As Integer = 0 To _dtReject.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtReject.Rows(i).Item("TimeReject").ToString) Then
                    SqlCmd.Parameters.Clear()
                    SqlCmd.Parameters.Add("@Fk", SqlDbType.BigInt).Value = _PkTrRejectAnalysis
                    SqlCmd.Parameters.Add("@time", SqlDbType.VarChar, 5).Value = _dtReject.Rows(i).Item("TimeReject").ToString
                    SqlCmd.Parameters.Add("@raw", SqlDbType.Decimal).Value = _dtReject.Rows(i).Item("Raw").ToString
                    SqlCmd.Parameters.Add("@crack", SqlDbType.Decimal).Value = _dtReject.Rows(i).Item("Crack").ToString
                    SqlCmd.Parameters.Add("@shrink", SqlDbType.Decimal).Value = _dtReject.Rows(i).Item("Shrink").ToString
                    SqlCmd.Parameters.Add("@fill", SqlDbType.Decimal).Value = _dtReject.Rows(i).Item("Fill").ToString
                    SqlCmd.Parameters.Add("@inject", SqlDbType.Decimal).Value = _dtReject.Rows(i).Item("Inject2x").ToString
                    SqlCmd.Parameters.Add("@other", SqlDbType.Decimal).Value = _dtReject.Rows(i).Item("Other").ToString
                    SqlCmd.Parameters.Add("@gram", SqlDbType.Decimal).Value = _dtReject.Rows(i).Item("Gram").ToString
                    SqlCmd.Parameters.Add("@Total", SqlDbType.Decimal).Value = _dtReject.Rows(i).Item("TotalReject").ToString
                    SqlCmd.Parameters.Add("@Ok", SqlDbType.Decimal).Value = _dtReject.Rows(i).Item("Ok").ToString
                    SqlCmd.Parameters.Add("@PcsOk", SqlDbType.Decimal).Value = _dtReject.Rows(i).Item("PcsOk").ToString
                    SqlCmd.Parameters.Add("@GramOk", SqlDbType.Decimal).Value = _dtReject.Rows(i).Item("GramOk").ToString
                    SqlCmd.Parameters.Add("@NotOk", SqlDbType.Decimal).Value = _dtReject.Rows(i).Item("NotOk").ToString
                    SqlCmd.Parameters.Add("@PcsNotOk", SqlDbType.Decimal).Value = _dtReject.Rows(i).Item("PcsNotOk").ToString
                    SqlCmd.Parameters.Add("@GramNotOk", SqlDbType.Decimal).Value = _dtReject.Rows(i).Item("GramNotOk").ToString

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "RejectAnalysisDetail_Insert @Fk,@time, @raw, @crack, @shrink, @fill, @inject, @other, @gram, @Total, @Ok, @PcsOk, @GramOk, @NotOk, @PcsNotOk, @GramNotOk"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next
            If _TypeReject = "Titik Proses Produksi" Then
                For i As Integer = 0 To _dtPacking.Rows.Count - 1
                    If Not String.IsNullOrEmpty(_dtPacking.Rows(i).Item("TimeReject").ToString) Then
                        SqlCmd.Parameters.Clear()
                        SqlCmd.Parameters.Add("@FkPacking", SqlDbType.BigInt).Value = _PkTrRejectAnalysis
                        SqlCmd.Parameters.Add("@timePacking", SqlDbType.VarChar, 5).Value = _dtPacking.Rows(i).Item("TimeReject").ToString
                        SqlCmd.Parameters.Add("@rawPacking", SqlDbType.Decimal).Value = _dtPacking.Rows(i).Item("Raw").ToString
                        SqlCmd.Parameters.Add("@crackPacking", SqlDbType.Decimal).Value = _dtPacking.Rows(i).Item("Crack").ToString
                        SqlCmd.Parameters.Add("@shrinkPacking", SqlDbType.Decimal).Value = _dtPacking.Rows(i).Item("Shrink").ToString
                        SqlCmd.Parameters.Add("@fillPacking", SqlDbType.Decimal).Value = _dtPacking.Rows(i).Item("Fill").ToString
                        SqlCmd.Parameters.Add("@injectPacking", SqlDbType.Decimal).Value = _dtPacking.Rows(i).Item("Inject2x").ToString
                        SqlCmd.Parameters.Add("@otherPacking", SqlDbType.Decimal).Value = _dtPacking.Rows(i).Item("Other").ToString
                        SqlCmd.Parameters.Add("@gramPacking", SqlDbType.Decimal).Value = _dtPacking.Rows(i).Item("Gram").ToString
                        SqlCmd.Parameters.Add("@TotalPacking", SqlDbType.Decimal).Value = _dtPacking.Rows(i).Item("TotalReject").ToString
                        SqlCmd.Parameters.Add("@OkPacking", SqlDbType.Decimal).Value = _dtPacking.Rows(i).Item("Ok").ToString
                        SqlCmd.Parameters.Add("@PcsOkPacking", SqlDbType.Decimal).Value = _dtPacking.Rows(i).Item("PcsOk").ToString
                        SqlCmd.Parameters.Add("@GramOkPacking", SqlDbType.Decimal).Value = _dtPacking.Rows(i).Item("GramOk").ToString
                        SqlCmd.Parameters.Add("@NotOkPacking", SqlDbType.Decimal).Value = _dtPacking.Rows(i).Item("NotOk").ToString
                        SqlCmd.Parameters.Add("@PcsNotOkPacking", SqlDbType.Decimal).Value = _dtPacking.Rows(i).Item("PcsNotOk").ToString
                        SqlCmd.Parameters.Add("@GramNotOkPacking", SqlDbType.Decimal).Value = _dtPacking.Rows(i).Item("GramNotOk").ToString

                        SqlCmd.CommandType = CommandType.Text
                        SqlCmd.CommandText = "RejectAnalysisPackingDetail_Insert @FkPacking,@timePacking, @rawPacking, @crackPacking, @shrinkPacking, @fillPacking, @injectPacking, @otherPacking, @gramPacking, @TotalPacking, @OkPacking, @PcsOkPacking, @GramOkPacking, @NotOkPacking, @PcsNotOkPacking, @GramNotOkPacking"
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
    'Weight Data'
    Public Function CreateWeightData(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim Sqldr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 20).Value = _WeightDataCode
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _WeightDate
            SqlCmd.Parameters.Add("@FkWO", SqlDbType.BigInt).Value = _FkWorkOrderWeightData
            SqlCmd.Parameters.Add("@FkAsset", SqlDbType.BigInt).Value = _FkItemWeightData
            SqlCmd.Parameters.Add("@FkPlant", SqlDbType.BigInt).Value = _FkPlantWeightData
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByWeightData
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionWeightData
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "WeightData_Insert @Code,@Date,@FkWO,@FkAsset,@FkPlant, @PIC, @PICPosition"
            SqlCmd.Connection = SqlConn
            Sqldr = SqlCmd.ExecuteReader

            While Sqldr.Read
                If Not IsDBNull(Sqldr("Result")) Then _PkTrWeightData = Convert.ToInt64(Sqldr("Result"))
            End While
            Sqldr.Close()

            If _PkTrWeightData = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            For i As Integer = 0 To _dtWeightData.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtWeightData.Rows(i).Item("TimeWeight").ToString) Then
                    SqlCmd.Parameters.Clear()
                    SqlCmd.Parameters.Add("@Fk", SqlDbType.BigInt).Value = _PkTrWeightData
                    SqlCmd.Parameters.Add("@time", SqlDbType.VarChar, 5).Value = _dtWeightData.Rows(i).Item("TimeWeight").ToString
                    SqlCmd.Parameters.Add("@1", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("1").ToString
                    SqlCmd.Parameters.Add("@2", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("2").ToString
                    SqlCmd.Parameters.Add("@3", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("3").ToString
                    SqlCmd.Parameters.Add("@4", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("4").ToString
                    SqlCmd.Parameters.Add("@5", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("5").ToString
                    SqlCmd.Parameters.Add("@6", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("6").ToString
                    SqlCmd.Parameters.Add("@7", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("7").ToString
                    SqlCmd.Parameters.Add("@8", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("8").ToString
                    SqlCmd.Parameters.Add("@9", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("9").ToString
                    SqlCmd.Parameters.Add("@10", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("10").ToString
                    SqlCmd.Parameters.Add("@11", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("11").ToString
                    SqlCmd.Parameters.Add("@12", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("12").ToString
                    SqlCmd.Parameters.Add("@13", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("13").ToString
                    SqlCmd.Parameters.Add("@14", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("14").ToString
                    SqlCmd.Parameters.Add("@15", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("15").ToString
                    SqlCmd.Parameters.Add("@16", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("16").ToString
                    SqlCmd.Parameters.Add("@17", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("17").ToString
                    SqlCmd.Parameters.Add("@18", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("18").ToString
                    SqlCmd.Parameters.Add("@19", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("19").ToString
                    SqlCmd.Parameters.Add("@20", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("20").ToString
                    SqlCmd.Parameters.Add("@21", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("21").ToString
                    SqlCmd.Parameters.Add("@22", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("22").ToString
                    SqlCmd.Parameters.Add("@23", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("23").ToString
                    SqlCmd.Parameters.Add("@24", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("24").ToString
                    SqlCmd.Parameters.Add("@25", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("25").ToString
                    SqlCmd.Parameters.Add("@26", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("26").ToString
                    SqlCmd.Parameters.Add("@27", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("27").ToString
                    SqlCmd.Parameters.Add("@28", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("28").ToString
                    SqlCmd.Parameters.Add("@29", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("29").ToString
                    SqlCmd.Parameters.Add("@30", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("30").ToString
                    SqlCmd.Parameters.Add("@31", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("31").ToString
                    SqlCmd.Parameters.Add("@32", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("32").ToString
                    SqlCmd.Parameters.Add("@33", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("33").ToString
                    SqlCmd.Parameters.Add("@34", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("34").ToString
                    SqlCmd.Parameters.Add("@35", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("35").ToString
                    SqlCmd.Parameters.Add("@36", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("36").ToString
                    SqlCmd.Parameters.Add("@37", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("37").ToString
                    SqlCmd.Parameters.Add("@38", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("38").ToString
                    SqlCmd.Parameters.Add("@39", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("39").ToString
                    SqlCmd.Parameters.Add("@40", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("40").ToString
                    SqlCmd.Parameters.Add("@Total", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("TotalWeight").ToString

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "WeightDataDetail_Insert @Fk,@time, @1, @2, @3, @4, @5, @6,@7,@8,@9,@10,@11,@12,@13,@14,@15,@16,@17,@18,@19,@20,@21,@22,@23,@24,@25,@26,@27,@28,@29,@30,@31,@32,@33,@34,@35,@36,@37,@38,@39,@40,@Total"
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
#End Region
#Region "Edit"
    'Weight Data'
    Public Function EditWeightData(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim Sqldr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@pk", SqlDbType.BigInt).Value = _PkTrWeightData
            SqlCmd.Parameters.Add("@WeightNo", SqlDbType.VarChar, 20).Value = _WeightDataCode
            SqlCmd.Parameters.Add("@WeightDate", SqlDbType.DateTime).Value = _WeightDate
            SqlCmd.Parameters.Add("@FKWorder", SqlDbType.BigInt).Value = _FkWorkOrderWeightData
            SqlCmd.Parameters.Add("@FkAsset", SqlDbType.BigInt).Value = _FkItemWeightData
            SqlCmd.Parameters.Add("@FkPlantWeight", SqlDbType.BigInt).Value = _FkPlantWeightData
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByWeightData
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionWeightData
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "WeightData_Edit @pk, @WeightNo,@WeightDate,@FKWorder,@FkAsset, @FkPlantWeight, @PIC, @PICPosition"
            SqlCmd.Connection = SqlConn
            Sqldr = SqlCmd.ExecuteReader

            While Sqldr.Read
                If Not IsDBNull(Sqldr("Result")) Then _PkTrWeightData = Convert.ToInt64(Sqldr("Result"))
            End While
            Sqldr.Close()

            If _PkTrWeightData = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTrWeightData
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "WeightDataDetail_Delete @Pk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()


            For i As Integer = 0 To _dtWeightData.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtWeightData.Rows(i).Item("TimeWeight").ToString) Then
                    SqlCmd.Parameters.Clear()
                    SqlCmd.Parameters.Add("@Fk", SqlDbType.BigInt).Value = _PkTrWeightData
                    SqlCmd.Parameters.Add("@time", SqlDbType.VarChar, 5).Value = _dtWeightData.Rows(i).Item("TimeWeight").ToString
                    SqlCmd.Parameters.Add("@1", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data1").ToString
                    SqlCmd.Parameters.Add("@2", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data2").ToString
                    SqlCmd.Parameters.Add("@3", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data3").ToString
                    SqlCmd.Parameters.Add("@4", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data4").ToString
                    SqlCmd.Parameters.Add("@5", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data5").ToString
                    SqlCmd.Parameters.Add("@6", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data6").ToString
                    SqlCmd.Parameters.Add("@7", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data7").ToString
                    SqlCmd.Parameters.Add("@8", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data8").ToString
                    SqlCmd.Parameters.Add("@9", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data9").ToString
                    SqlCmd.Parameters.Add("@10", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data10").ToString
                    SqlCmd.Parameters.Add("@11", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data11").ToString
                    SqlCmd.Parameters.Add("@12", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data12").ToString
                    SqlCmd.Parameters.Add("@13", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data13").ToString
                    SqlCmd.Parameters.Add("@14", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data14").ToString
                    SqlCmd.Parameters.Add("@15", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data15").ToString
                    SqlCmd.Parameters.Add("@16", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data16").ToString
                    SqlCmd.Parameters.Add("@17", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data17").ToString
                    SqlCmd.Parameters.Add("@18", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data18").ToString
                    SqlCmd.Parameters.Add("@19", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data19").ToString
                    SqlCmd.Parameters.Add("@20", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data20").ToString
                    SqlCmd.Parameters.Add("@21", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data21").ToString
                    SqlCmd.Parameters.Add("@22", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data22").ToString
                    SqlCmd.Parameters.Add("@23", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data23").ToString
                    SqlCmd.Parameters.Add("@24", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data24").ToString
                    SqlCmd.Parameters.Add("@25", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data25").ToString
                    SqlCmd.Parameters.Add("@26", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data26").ToString
                    SqlCmd.Parameters.Add("@27", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data27").ToString
                    SqlCmd.Parameters.Add("@28", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data28").ToString
                    SqlCmd.Parameters.Add("@29", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data29").ToString
                    SqlCmd.Parameters.Add("@30", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data30").ToString
                    SqlCmd.Parameters.Add("@31", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data31").ToString
                    SqlCmd.Parameters.Add("@32", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data32").ToString
                    SqlCmd.Parameters.Add("@33", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data33").ToString
                    SqlCmd.Parameters.Add("@34", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data34").ToString
                    SqlCmd.Parameters.Add("@35", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data35").ToString
                    SqlCmd.Parameters.Add("@36", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data36").ToString
                    SqlCmd.Parameters.Add("@37", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data37").ToString
                    SqlCmd.Parameters.Add("@38", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data38").ToString
                    SqlCmd.Parameters.Add("@39", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data39").ToString
                    SqlCmd.Parameters.Add("@40", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("Data40").ToString
                    SqlCmd.Parameters.Add("@Total", SqlDbType.Decimal).Value = _dtWeightData.Rows(i).Item("TotalWeightData").ToString

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "WeightDataDetail_Insert @Fk,@time, @1, @2, @3, @4, @5, @6,@7,@8,@9,@10,@11,@12,@13,@14,@15,@16,@17,@18,@19,@20,@21,@22,@23,@24,@25,@26,@27,@28,@29,@30,@31,@32,@33,@34,@35,@36,@37,@38,@39,@40,@Total"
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
    'Reject Analysis'
    Public Function EditRejectAnalysis(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim Sqldr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTrRejectAnalysis
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 20).Value = _RejectAnalysisCode
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _RejectDate
            SqlCmd.Parameters.Add("@FkWO", SqlDbType.BigInt).Value = _FkWorkOrderRejectAnalysis
            SqlCmd.Parameters.Add("@FkAsset", SqlDbType.BigInt).Value = _FkAssetRejectAnalysis
            SqlCmd.Parameters.Add("@Weight", SqlDbType.VarChar, 10).Value = _RejectWeight
            SqlCmd.Parameters.Add("@FkPlantReject", SqlDbType.BigInt).Value = _FkPlantReject
            SqlCmd.Parameters.Add("@StockType", SqlDbType.VarChar, 10).Value = _StockType
            SqlCmd.Parameters.Add("@TypeReject", SqlDbType.VarChar, 50).Value = _TypeReject
            SqlCmd.Parameters.Add("@RejectDestination", SqlDbType.VarChar, 20).Value = _RejectDestination
            SqlCmd.Parameters.Add("@FkWarehouseReject", SqlDbType.BigInt).Value = _FkWarehouseReject
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByRejectAnalysis
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionRejectAnalysis
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "RejectAnalysis_Edit @Pk,@Code,@Date,@FkWO,@FkAsset,@Weight,@FkPlantReject, @StockType, @TypeReject, @RejectDestination, @FkWarehouseReject, @PIC, @PICPosition"
            SqlCmd.Connection = SqlConn
            Sqldr = SqlCmd.ExecuteReader

            While Sqldr.Read
                If Not IsDBNull(Sqldr("Result")) Then _PkTrRejectAnalysis = Convert.ToInt64(Sqldr("Result"))
            End While
            Sqldr.Close()

            If _PkTrRejectAnalysis = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTrRejectAnalysis
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "RejectAnalysisDetail_Delete @Pk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            If _TypeReject = "Titik Plant" Or _TypeReject = "Titik Proses Produksi" Or _TypeReject = "Finished Good" Or _TypeReject = "Return Customer" Or _TypeReject = "Return Supplier" Or _TypeReject = "Silo" Or _TypeReject = "Expander" Then
                For i As Integer = 0 To _dtReject.Rows.Count - 1
                    If Not String.IsNullOrEmpty(_dtReject.Rows(i).Item("TimeReject").ToString) Then
                        SqlCmd.Parameters.Clear()
                        SqlCmd.Parameters.Add("@Fk", SqlDbType.BigInt).Value = _PkTrRejectAnalysis
                        SqlCmd.Parameters.Add("@time", SqlDbType.VarChar, 5).Value = _dtReject.Rows(i).Item("TimeReject").ToString
                        SqlCmd.Parameters.Add("@raw", SqlDbType.Decimal).Value = _dtReject.Rows(i).Item("Raw")
                        SqlCmd.Parameters.Add("@crack", SqlDbType.Decimal).Value = _dtReject.Rows(i).Item("Crack")
                        SqlCmd.Parameters.Add("@shrink", SqlDbType.Decimal).Value = _dtReject.Rows(i).Item("Shrink")
                        SqlCmd.Parameters.Add("@fill", SqlDbType.Decimal).Value = _dtReject.Rows(i).Item("Fill")
                        SqlCmd.Parameters.Add("@inject", SqlDbType.Decimal).Value = _dtReject.Rows(i).Item("Inject2x")
                        SqlCmd.Parameters.Add("@other", SqlDbType.Decimal).Value = _dtReject.Rows(i).Item("Other")
                        SqlCmd.Parameters.Add("@gram", SqlDbType.Decimal).Value = _dtReject.Rows(i).Item("Gram")
                        SqlCmd.Parameters.Add("@Total", SqlDbType.Decimal).Value = _dtReject.Rows(i).Item("TotalReject")
                        SqlCmd.Parameters.Add("@Ok", SqlDbType.Decimal).Value = _dtReject.Rows(i).Item("Ok")
                        SqlCmd.Parameters.Add("@PcsOk", SqlDbType.Decimal).Value = _dtReject.Rows(i).Item("PcsOk").ToString
                        SqlCmd.Parameters.Add("@GramOk", SqlDbType.Decimal).Value = _dtReject.Rows(i).Item("GramOk").ToString
                        SqlCmd.Parameters.Add("@NotOk", SqlDbType.Decimal).Value = _dtReject.Rows(i).Item("NotOk")
                        SqlCmd.Parameters.Add("@PcsNotOk", SqlDbType.Decimal).Value = _dtReject.Rows(i).Item("PcsNotOk").ToString
                        SqlCmd.Parameters.Add("@GramNotOk", SqlDbType.Decimal).Value = _dtReject.Rows(i).Item("GramNotOk").ToString

                        SqlCmd.CommandType = CommandType.Text
                        SqlCmd.CommandText = "RejectAnalysisDetail_Insert @Fk,@time, @raw, @crack, @shrink, @fill, @inject, @other, @gram,@Total, @ok, @PcsOk, @GramOk, @notok, @PcsNotOk, @GramNotOk"
                        SqlCmd.Connection = SqlConn
                        SqlCmd.ExecuteNonQuery()
                    End If
                Next
            End If
            If _TypeReject = "Titik Proses Produksi" Then

                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTrRejectAnalysis
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "RejectAnalysisPackingDetail_Delete @Pk"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()

                For i As Integer = 0 To _dtPacking.Rows.Count - 1
                    If Not String.IsNullOrEmpty(_dtPacking.Rows(i).Item("TimeReject").ToString) Then
                        SqlCmd.Parameters.Clear()
                        SqlCmd.Parameters.Add("@FkPacking", SqlDbType.BigInt).Value = _PkTrRejectAnalysis
                        SqlCmd.Parameters.Add("@timePacking", SqlDbType.VarChar, 5).Value = _dtPacking.Rows(i).Item("TimeReject").ToString
                        SqlCmd.Parameters.Add("@rawPacking", SqlDbType.Decimal).Value = _dtPacking.Rows(i).Item("Raw").ToString
                        SqlCmd.Parameters.Add("@crackPacking", SqlDbType.Decimal).Value = _dtPacking.Rows(i).Item("Crack").ToString
                        SqlCmd.Parameters.Add("@shrinkPacking", SqlDbType.Decimal).Value = _dtPacking.Rows(i).Item("Shrink").ToString
                        SqlCmd.Parameters.Add("@fillPacking", SqlDbType.Decimal).Value = _dtPacking.Rows(i).Item("Fill").ToString
                        SqlCmd.Parameters.Add("@injectPacking", SqlDbType.Decimal).Value = _dtPacking.Rows(i).Item("Inject2x").ToString
                        SqlCmd.Parameters.Add("@otherPacking", SqlDbType.Decimal).Value = _dtPacking.Rows(i).Item("Other").ToString
                        SqlCmd.Parameters.Add("@gramPacking", SqlDbType.Decimal).Value = _dtPacking.Rows(i).Item("Gram").ToString
                        SqlCmd.Parameters.Add("@TotalPacking", SqlDbType.Decimal).Value = _dtPacking.Rows(i).Item("TotalReject").ToString
                        SqlCmd.Parameters.Add("@OkPacking", SqlDbType.Decimal).Value = _dtPacking.Rows(i).Item("Ok").ToString
                        SqlCmd.Parameters.Add("@PcsOkPacking", SqlDbType.Decimal).Value = _dtPacking.Rows(i).Item("PcsOk").ToString
                        SqlCmd.Parameters.Add("@GramOkPacking", SqlDbType.Decimal).Value = _dtPacking.Rows(i).Item("GramOk").ToString
                        SqlCmd.Parameters.Add("@NotOkPacking", SqlDbType.Decimal).Value = _dtPacking.Rows(i).Item("NotOk").ToString
                        SqlCmd.Parameters.Add("@PcsNotOkPacking", SqlDbType.Decimal).Value = _dtPacking.Rows(i).Item("PcsNotOk").ToString
                        SqlCmd.Parameters.Add("@GramNotOkPacking", SqlDbType.Decimal).Value = _dtPacking.Rows(i).Item("GramNotOk").ToString

                        SqlCmd.CommandType = CommandType.Text
                        SqlCmd.CommandText = "RejectAnalysisPackingDetail_Insert @FkPacking,@timePacking, @rawPacking, @crackPacking, @shrinkPacking, @fillPacking, @injectPacking, @otherPacking, @gramPacking, @TotalPacking, @OkPacking,@PcsOkPacking,@GramOkPacking, @NotOkPacking,@PcsNotOkPacking,@GramNotOkPacking"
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
#End Region
#Region "Delete"
    'Reject Analysis'
    Public Function RemoveRejectAnalysis(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTrRejectAnalysis
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByRejectAnalysis
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "RejectAnalysis_Delete @Pk, @PIC"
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
    'Weight Data'
    Public Function RemoveWeightData(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTrWeightData
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByWeightData
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "WeightData_Delete @Pk, @PIC"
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
    'Weight Data'
    Public Function RejectWeightData(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTrWeightData
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _FkPICPositionWeightData
            'SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionWeightData
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarks_WeightData
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "WeightData_Reject @Pk, @PIC, @PICPosition, @ApprovalRemarks"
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
    Public Function PendingWeightData(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTrWeightData
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICPositionWeightData
            'SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionWeightData
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarks_WeightData
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "WeightData_Pending @Pk, @PIC, @PICPosition, @ApprovalRemarks"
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
    Public Function ApproveWeightData(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTrWeightData
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICPositionWeightData
            'SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionWeightData
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarks_WeightData
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "WeightData_Approve @Pk, @PIC, @PICPosition, @ApprovalRemarks"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkTrWeightData = SqlDr("Result")
            End While
            SqlDr.Close()

            If _PkTrWeightData = 0 Then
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
    'Reject Analysis'
    Public Function ApproveRejectAnalysis(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTrRejectAnalysis
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICPositionReject
            'SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionRejectAnalysis
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarks_RejectAnalysis
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "RejectAnalysis_Approve @Pk, @PIC, @PICPosition, @ApprovalRemarks"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkTrRejectAnalysis = SqlDr("Result")
            End While
            SqlDr.Close()

            If _PkTrRejectAnalysis = 0 Then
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
    Public Function RejectAnalysis(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTrRejectAnalysis
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICPositionReject
            'SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionRejectAnalysis
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarks_RejectAnalysis
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "RejectAnalysis_Reject @Pk, @PIC, @PICPosition, @ApprovalRemarks"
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
    Public Function PendingRejectAnalysis(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTrRejectAnalysis
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICPositionReject
            'SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionRejectAnalysis
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarks_RejectAnalysis
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "RejectAnalysis_Pending @Pk, @PIC, @PICPosition, @ApprovalRemarks"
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

    'Weight Data'
    Public Function CreateAccessTrailWeightData(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByWeightData
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateWeightData
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageWeightData
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionWeightData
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
    Public Function CreateActionTrailWeightData(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageWeightData
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeWeightData
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByWeightData
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateWeightData
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionWeightData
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

    'Reject Analysis'
    Public Function CreateAccessTrailRejectAnalysis(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByRejectAnalysis
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateRejectAnalysis
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageRejectAnalysis
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionRejectAnalysis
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
    Public Function CreateActionTrailRejectAnalysis(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageRejectAnalysis
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeRejectAnalysis
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByRejectAnalysis
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateRejectAnalysis
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionRejectAnalysis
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
End Class
