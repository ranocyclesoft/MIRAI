Imports System.Data.SqlClient
Imports System.Configuration
Imports ClsMaxfoss.Helpers
'AUTHOR DM
Public Class clsFinCon
    Dim _IBSConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString()

    'Bank'
    Dim _Pk As Int64
    Dim _PkMsBank As Int64
    Dim _PIC As Int64
    Dim _Page As String
    Dim _Type As String
    Dim _SearchTerm As String
    Dim _CurrentPage As Integer
    Dim _Result As Integer
    Dim _OrderTerm As String
    Dim _strSearch1 As String
    Dim _strSearch2 As String
    Dim _BankName As String
    Dim _PICDate As DateTime
    Dim _BankCode As String
    Dim _CustCode As String
    Dim _Description As String
    Dim _COACodeBank As String
    Dim _COANameBank As String
    Dim _FkCOABank As Int64

    'Currency'
    Dim _PICByCurrency As Int64
    Dim _PageCurrency As String
    Dim _TypeCurrency As String
    Dim _SearchTermCurrency As String
    Dim _CurrentPageCurrency As Integer
    Dim _ResultCurrency As Integer
    Dim _OrderTermCurrency As String
    Dim _strSearch1Currency As String
    Dim _strSearch2Currency As String
    Dim _CurrencyName As String
    Dim _PICDateCurrency As DateTime
    Dim _CurrencyCode As String
    Dim _DescriptionCurrency As String
    Dim _PkCurrency_MsCurrency As Int64
    Dim _dtDetailCurrency As New DataTable

    'Transaction Type'
    Dim _PkTransType As Int64
    Dim _PICByTransType As Int64
    Dim _PageTransType As String
    Dim _TypeTransType As String
    Dim _SearchTermTransType As String
    Dim _CurrentPageTransType As Integer
    Dim _ResultTransType As Integer
    Dim _OrderTermTransType As String
    Dim _strSearch1TransType As String
    Dim _strSearch2TransType As String
    Dim _TransactionTypeName As String
    Dim _PICDateTransType As DateTime
    Dim _TransactionTypeCode As String
    Dim _Transaction As String
    Dim _TransactionGroup As String
    Dim _Pk_MsTransactionType As Int64
    Dim _DescriptionTransType As String
    Dim _FkCoa As Int64
    Dim _FkTransType As Int64
    Dim _dtDetail As DataTable
    Dim _dtTransTypeDetail As DataTable
    'COA'
    'Dim _PkCOA As Int64
    Dim _PICByCOA As Int64
    Dim _PageCOA As String
    Dim _TypeCOA As String
    Dim _SearchTermCOA As String
    Dim _CurrentPageCOA As Integer
    Dim _ResultCOA As Integer
    Dim _OrderTermCOA As String
    Dim _strSearch1COA As String
    Dim _strSearch2COA As String
    Dim _strSearch3COA As String
    Dim _ParentCOA As String
    Dim _PICDateCOA As DateTime
    Dim _CurrencyCOA As String
    Dim _GrupChild As Boolean
    Dim _GroupCOA As String
    Dim _Pk_MsCOA As Int64
    Dim _Fk_MsCOA As Int64
    Dim _fk_MsCoaGrup As Int64
    Dim _LevelCOA As Integer
    Dim _COACode As String
    Dim _COAName As String
    Dim _PositionCOA As String
    Dim _ReportCOA As String
    Dim _ReportCOA1 As Integer
    Dim _BranchCOA As String
    Dim _COAType As String
    Dim _COAType1 As Integer
    Dim _DescriptionCOA As String
    Dim _Fkparent As Int64
    Dim _parent As String
    Dim _pkCOAGrup As Int64
    Dim _dtDetailCOA As DataTable
    Dim _dtGrup As DataTable
    Dim _dtGrupChild As DataTable
    Dim _FkCurrency As Int64
    Dim _FkBranch As Int64
    Dim _FkSubBranch As String
    Dim _FkCoaChild As Int64
    Dim _COAGrup As String

    'Department'
    Dim _DepartmentCode As String
    Dim _DepartmentName As String
    Dim _Division As String
    Dim _COADepartment As String
    Dim _DescriptionDepartment As String
    Dim _PkDepartment As Int64
    Dim _SearchTermDepartment As String
    Dim _CurrentPageDepartment As Integer
    Dim _ResultDepartment As Integer
    Dim _OrderTermDepartment As String
    Dim _strSearch1Department As String
    Dim _strSearch2Department As String
    Dim _TypeDepartment As String
    Dim _PICByDepartment As Int64
    Dim _PICDateDepartment As DateTime
    Dim _PageDepartment As String
    Dim _FKCOADepartment As Int64

    'Process Cost'

    Dim _Pk_MsProcessCost As Int64
    Dim _ProcessCostCode As String
    Dim _ProcessCostName As String
    Dim _ProcessCostValue As Decimal
    Dim _ProcessCostDateStart As Date
    Dim _ProcessCostDateEnd As Date
    Dim _PICByProcessCost As Int64
    Dim _PICDateProcessCost As DateTime
    Dim _PageProcessCost As String
    Dim _TypeProcessCost As String
    Dim _DescriptionProcessCost As String
    Dim _SearchTermProcessCost As String
    Dim _CurrentPageProcessCost As Integer
    Dim _ResultProcessCost As Integer
    Dim _OrderTermProcessCost As String
    Dim _strSearch1ProcessCost As String
    Dim _strSearch2ProcessCost As String

    'Process Cost Accountimg'

    Dim _Pk_MsProcessCostAcc As Int64
    Dim _ProcessCostAccCode As String
    Dim _ProcessCostAccName As String
    Dim _Fk_MsCOAProcessCostAcc As Int64
    Dim _ProcessCostAccCOACode As String
    Dim _ProcessCostAccCOAName As String
    Dim _ProcessCostAccValue As Decimal
    Dim _ProcessCostAccDateStart As Date
    Dim _ProcessCostAccDateEnd As Date
    Dim _PICByProcessCostAcc As Int64
    Dim _PICDateProcessCostAcc As DateTime
    Dim _PageProcessCostAcc As String
    Dim _TypeProcessCostAcc As String
    Dim _DescriptionProcessCostAcc As String
    Dim _SearchTermProcessCostAcc As String
    Dim _CurrentPageProcessCostAcc As Integer
    Dim _ResultProcessCostAcc As Integer
    Dim _OrderTermProcessCostAcc As String
    Dim _strSearch1ProcessCostAcc As String
    Dim _strSearch2ProcessCostAcc As String
    Dim _strSearch3ProcessCostAcc As String
    Dim _strSearch4ProcessCostAcc As String

    'Manual Journal
    Dim _PkManualJurnal As Int64
    Dim _ManualJurnalCode As String
    Dim _ManualJurnaldate As Date
    Dim _FkPlant As Int64
    Dim _DescJurnal As String
    Dim _PICJurnal As Int64
    Dim _PICDateJurnal As DateTime
    Dim _PlantName As String
    Dim _dtCOA As DataTable
    Dim _strSearch1ManualJurnal As String
    Dim _strSearch2ManualJurnal As String
    Dim _strSearch3ManualJurnal As String
    Dim _strSearch4ManualJurnal As String
    Dim _SearchTermManualJurnal As String
    Dim _CurrentPageManualJurnal As Integer
    Dim _OrderTermManualJurnal As String
    'Closing / Unclosing
    Dim _Period As String
    Dim _ResultClosing As Integer
    Dim _ResultUnclosing As Integer
    'Posting / Unposting
    Dim _dtJournal As DataTable
    Dim _RefNo As String
    Dim _Modules As String
    Dim _StatusPost As String
    Dim _StartDate As String
    Dim _EndDate As String
    Dim _TransNo As String
    Dim _CreatedByPost As String
    Dim _CreatedDtPost As String

    Dim _strSearch1PostUnPost As String
    Dim _strSearch2PostUnPost As String
    Dim _strSearch3PostUnPost As String
    Dim _strSearch4PostUnPost As String
    Dim _strSearch5PostUnPost As String
    Dim _SearchTermPostUnPost As String
    Dim _CurrentPagePostUnPost As String
    Dim _OrderTermPostUnPost As String

    'Journal Posted
    Dim _strSearch1JournalPosted As String
    Dim _strSearch2JournalPosted As String
    Dim _strSearch3JournalPosted As String
    Dim _strSearch4JournalPosted As String
    Dim _SearchTermJournalPosted As String
    Dim _CurrentPageJournalPosted As String
    Dim _OrderTermJournalPosted As String

    'Vendor Received'
    Dim _PkTrVendorReceived As Int64
    Dim _VendorReceivedCode As String
    Dim _VendorReceivedDate As DateTime
    Dim _FkPlantVendorReceived As Int64
    Dim _PlantVendorReceived As String
    Dim _FkSupplierVendorReceived As Int64
    Dim _SupplierVendorReceived As String
    Dim _FkPurchaseOrderVendorReceived As Int64
    Dim _PurchaseOrderVendorReceived As String
    Dim _FkGoodReceiptReceived As Int64
    Dim _GoodReceiptReceived As String
    Dim _InvoiceCode As String
    Dim _InvoiceDate As DateTime
    Dim _FakturPajak As String
    Dim _TotalAmount As Decimal
    Dim _DueDate As DateTime
    Dim _ApprovalStatus_VendorReceived As String
    Dim _ApprovalLevel_VendorReceived As Integer
    Dim _ApproverPosition_VendorReceived As Int64
    Dim _AlternatePosition_VendorReceived As Int64
    Dim _ApprovalRemarks_VendorReceived As String
    Dim _PICByVendorReceived As Int64
    Dim _PICPositionVendorReceived As Int64
    Dim _CreatorPositionVendorReceived As Int64
    Dim _PICDateVendorReceived As DateTime
    Dim _PageVendorReceived As String
    Dim _TypeVendorReceived As String
    Dim _DescriptionVendorReceived As String
    Dim _SearchTermVendorReceived As String
    Dim _CurrentPageVendorReceived As Integer
    Dim _ResultVendorReceived As Integer
    Dim _ResultVendorReceivedAuto As String
    Dim _OrderTermVendorReceived As String
    Dim _strSearch1VendorReceived As String
    Dim _strSearch2VendorReceived As String
    Dim _strSearch3VendorReceived As Int64
    Dim _strSearch4VendorReceived As String
    Dim _Fk_CreatorUserVendorReceived As Int64
    Dim _Fk_EditorUserVendorReceived As Int64
    Dim _EditorUserVendorReceived As String
    Dim _LastEditDateVendorReceived As DateTime
    Dim _EditorPositionVendorReceived As Int64
    Dim _TypeReceipt As String
    Dim _CreatorByVendorReceived As String
    Dim _CreatorDateVendorReceived As DateTime
    Dim _LastEditorByVendorReceived As String
    Dim _ApprovalLevelVendorReceived As Integer
    Dim _ApprovalPositionVendorReceived As Int64
    Dim _AlternatePositionVendorReceived As Int64
    Dim _LastEdiorDateVendorReceived As DateTime
    Dim _FkPICPositionVendorReceived As Int64
    Dim _DescriptionInvoiceVendor As String
    Dim _dtVR As DataTable
    Dim _PPNVR As Decimal
    Dim _PPNValueVR As Decimal
    Dim _dtInvoiceVR As DataTable
    Dim _FkCurrencyVR As Int64
    Dim _ValueCurrencyVR As Decimal
    Dim _PriceVR As Decimal
    Dim _QtyVR As Integer
    Dim _ValueVR As Decimal
    Dim _CurrencyVendorReceived As String
    Dim _ChkPO As Boolean
    Dim _ChkInvoice As Boolean
    Dim _ChkSJorFP As Boolean
    Dim _ChkFP As Boolean
    Dim _ChkGR As Boolean
    Dim _GrandTotalVR As Decimal
    Dim _SubTotalVR As Decimal

    'Fund Transfer'
    Dim _PkTrFundTransfer As Int64
    Dim _FundTransferCode As String
    Dim _FundTransferDate As DateTime
    Dim _FkPlantFundTransfer As Int64
    Dim _PlantFundTransfer As String
    Dim _FkCurrencyFundTransfer As Int64
    Dim _CurrencyFundTransfer As String
    Dim _DocumentNoFundTransfer As String
    Dim _FkBankFundTransfer As Int64
    Dim _BankFundTransfer As String
    Dim _PaymentType As String
    Dim _TotalAmountFundTransfer As Decimal
    Dim _RateFundTransfer As Decimal
    Dim _TypeDetail As String
    Dim _AmountFundTransfer As Decimal
    Dim _ApprovalStatus_FundTransfer As String
    Dim _ApprovalLevel_FundTransfer As Integer
    Dim _ApproverPosition_FundTransfer As Int64
    Dim _AlternatePosition_FundTransfer As Int64
    Dim _ApprovalRemarks_FundTransfer As String
    Dim _PICByFundTransfer As Int64
    Dim _PICPositionFundTransfer As Int64
    Dim _CreatorPositionFundTransfer As Int64
    Dim _PICDateFundTransfer As DateTime
    Dim _PageFundTransfer As String
    Dim _TypeFundTransfer As String
    Dim _DescriptionFundTransfer As String
    Dim _SearchTermFundTransfer As String
    Dim _CurrentPageFundTransfer As Integer
    Dim _ResultFundTransfer As Integer
    Dim _ResultFundTransferAuto As String
    Dim _OrderTermFundTransfer As String
    Dim _strSearch1FundTransfer As String
    Dim _strSearch2FundTransfer As String
    Dim _Fk_CreatorUserFundTransfer As Int64
    Dim _Fk_EditorUserFundTransfer As Int64
    Dim _EditorUserFundTransfer As String
    Dim _LastEditDateFundTransfer As DateTime
    Dim _EditorPositionFundTransfer As Int64
    Dim _CreatorByFundTransfer As String
    Dim _CreatorDateFundTransfer As DateTime
    Dim _LastEditorByFundTransfer As String
    Dim _ApprovalLevelFundTransfer As Integer
    Dim _ApprovalPositionFundTransfer As Int64
    Dim _AlternatePositionFundTransfer As Int64
    Dim _LastEdiorDateFundTransfer As DateTime
    Dim _FkPICPositionFundTransfer As Int64
    Dim _dtFundTransfer As DataTable
    Dim _NoteFundTransfer As String


    'Sales Invoice
    Dim _PkSalesInvoice As Int64
    Dim _dtSalesInvoiceAR As DataTable
    Dim _PICBySI As Int64
    Dim _PICDateSI As DateTime
    Dim _PageSI As String
    Dim _TypeSI As String
    Dim _DescriptionSI As String
    Dim _SearchTermSI As String
    Dim _CurrentPageSI As Integer
    Dim _ResultSI As Integer
    Dim _OrderTermSI As String
    Dim _strSearch1SI As String
    Dim _strSearch2SI As String
    Dim _strSearch3SI As Int64
    Dim _strSearch4SI As Int64
    Dim _strSearch5SI As String
    Dim _FkDN As Int64
    Dim _InvCode As String
    Dim _InvDate As Date
    Dim _FkBranchSI As Int64
    Dim _SIType As String
    Dim _FkCustomerSI As Int64
    Dim _PaymentTermSI As String
    Dim _TermDaysSI As Integer
    Dim _EmailSI As String
    Dim _NPWPSI As String
    Dim _AlamatCustSI As String
    Dim _DescHeader As String
    Dim _SubtotalSI As Decimal
    Dim _DiscountSI As Decimal
    Dim _DownPayment As Decimal
    Dim _PPNSI As Decimal
    Dim _PPNValueSI As Decimal
    Dim _StampDuty As Decimal
    Dim _GrandTotalSI As Decimal
    Dim _dtSIHeader As DataTable
    Dim _dtSIDetail As DataTable
    Dim _PICPositionSI As Integer

    Dim _SearchTermDeliveryNote As String
    Dim _CurrentPageDeliveryNote As Integer
    Dim _ResultDeliveryNote As Integer
    Dim _OrderTermDeliveryNote As String
    Dim _strSearch1DeliveryNote As String
    Dim _strSearch2DeliveryNote As String

    Dim _BranchCodeSI As String
    Dim _CustNameSI As String

    Dim _CreatedBySI As String
    Dim _LastApprovedBySI As String
    Dim _ApprovalRemarksSI As String
    Dim _ApprovalStatusSI As String
    Dim _LastEditorDateSI As DateTime
    Dim _InvDelDate As Date
    Dim _Sender As String
    Dim _InvRecDate As Date
    Dim _InvRecRef As String
    Dim _DueDateSI As Date
    Dim _CancelSI As String
    Dim _FkPICByEditorSI As Int64
    Dim _EditorPositionSI As Int64
    Dim _FkSalesInvoiceAR As Int64



    'Payment Voucher
    Dim _PkPaymentVoucher As Int64

    Dim _PICByPV As Int64
    Dim _PICDatePV As DateTime
    Dim _PagePV As String
    Dim _TypePV As String
    Dim _DescriptionPV As String
    Dim _SearchTermPV As String
    Dim _CurrentPagePV As Integer
    Dim _ResultPV As Integer
    Dim _OrderTermPV As String
    Dim _strSearch1PV As String
    Dim _strSearch2PV As String
    Dim _strSearch3PV As Int64
    Dim _strSearch4PV As Int64
    Dim _strSearch5PV As String
    Dim _PVCode As String
    Dim _PVDate As Date
    Dim _FkBranchPV As Int64
    Dim _PaymentTypePV As String
    Dim _FkSupplierPV As Int64
    Dim _DescHeaderPV As String
    Dim _DocCode As String
    Dim _DocDate As Date
    Dim _FkBankPV As Int64
    Dim _AccNoPV As String
    Dim _ReceiptBy As String
    Dim _TotalPayment As Decimal
    Dim _dtHeaderPV As DataTable
    Dim _dtHeaderPetty As DataTable
    Dim _PICPositionPV As Integer

    Dim _Payment As String
    Dim _FkRequest As Int64
    Dim _FkBankPVAll As Int64
    Dim _AdminBank As Decimal
    Dim _DocCodeCash As String
    Dim _NameCash As String
    Dim _DateCash As Date
    Dim _TotalCash As Decimal
    Dim _DocCodeCL As String
    Dim _FkCashLoanPayment As Int64
    Dim _FkBankCL As Int64
    Dim _AccNoCL As String
    Dim _AccNameCL As String
    Dim _DocDateCL As Date
    Dim _TotalCL As Decimal

    Dim _DocCodeSalary As String
    Dim _FkSalaryPayment As Int64
    Dim _FkBankSalary As Int64
    Dim _AccNoSalary As String
    Dim _AccNameSalary As String
    Dim _DocDateSalary As Date
    Dim _TotalSalary As Decimal

    Dim _BranchCodePV As String
    Dim _BankNamePV As String
    Dim _SupplierNamePV As String
    Dim _BankNameAll As String
    Dim _CashBondNo As String
    Dim _BankNameCL As String
    Dim _SalaryCode As String
    Dim _BankSalary As String
    Dim _EmpName As String
    Dim _CreatedByPV As String
    Dim _LastApprovedByPV As String
    Dim _LastEditorDate As Date
    Dim _ApprovalRemarksPV As String
    Dim _ApprovalStatusPV As String
    Dim _FkPICByEditorPV As Int64
    Dim _EditorPositionPV As Int64
    Dim _ClearedGiroPV As Boolean



    'AR Voucher
    Dim _PkReceivableVoucher As Int64
    Dim _CustomerAR As String

    Dim _PICByAR As Int64
    Dim _PICDateAR As DateTime
    Dim _PageAR As String
    Dim _TypeAR As String
    Dim _DescriptionAR As String
    Dim _SearchTermAR As String
    Dim _CurrentPageAR As Integer
    Dim _ResultAR As Integer
    Dim _OrderTermAR As String
    Dim _strSearch1AR As String
    Dim _strSearch2AR As String
    Dim _strSearch3AR As String
    Dim _strSearch4AR As String
    Dim _strSearch5AR As Int64

    Dim _ARCode As String
    Dim _ARDate As Date
    Dim _FkBranchAR As Int64
    Dim _PaymentTypeAR As String
    Dim _FkSupplierAR As Int64
    Dim _DescHeaderAR As String
    Dim _DocCodeAR As String
    Dim _DocDateAR As Date
    Dim _FkBankAR As Int64
    Dim _AccNoAR As String

    Dim _ReceivableType As String
    Dim _FkPaymentVoucher As Int64
    Dim _DueDateAR As DateTime


    Dim _TotalReceive As Decimal
    Dim _dtHeaderAR As DataTable

    Dim _PICPositionAR As Integer


    Dim _CreatedByAR As String
    Dim _LastApprovedByAR As String
    Dim _LastEditorDateAR As Date
    Dim _ApprovalRemarksAR As String
    Dim _ApprovalStatusAR As String
    Dim _FkPICByEditorAR As Int64
    Dim _EditorPositionAR As Int64

    Dim _BranchCodeAR As String
    Dim _PVCodeAR As String
    Dim _BankNameAR As String

    Dim _FkSalesInvoice As Int64

    Dim _StampCharged As Boolean
    Dim _AdminCharged As Boolean
    Dim _ClearedGiro As Boolean

    Dim _AdminBankAR As Decimal

    Dim _SICodeAR As String

    Dim _AdjustCharged As Boolean
    Dim _SubtotalAR As Decimal
    Dim _PPNAR As Decimal
    Dim _PPNValueAR As Decimal
    Dim _DownPaymentAR As Decimal
    Dim _GrandTotalAR As Decimal
    Dim _AdjustValue As Decimal
    Dim _FkCustomerAR As Int64
    Dim _ReceiveDateAR As DateTime
    Dim _EFakturAR As String
    Dim _StampValueAR As Decimal


    'Bank Reconciliation
    Dim _PkBankReconciliation As Int64

    Dim _PICByBR As Int64
    Dim _PICDateBR As DateTime
    Dim _PageBR As String
    Dim _TypeBR As String
    Dim _DescriptionBR As String
    Dim _SearchTermBR As String
    Dim _CurrentPageBR As Integer
    Dim _ResultBR As Integer
    Dim _OrderTermBR As String
    Dim _strSearch1BR As String
    Dim _strSearch2BR As String
    Dim _strSearch3BR As String
    Dim _strSearch4BR As String
    Dim _strSearch5BR As Int64

    Dim _BRCode As String
    Dim _BRDate As Date
    Dim _FkBranchBR As Int64
    Dim _PaymentTypeBR As String
    Dim _ReceivableTypeBR As String
    Dim _FkSupplierBR As Int64
    Dim _DescHeaderBR As String
    Dim _DocCodeBR As String
    Dim _DocDateBR As Date
    Dim _FkBankBR As Int64
    Dim _AccNoBR As String


    Dim _DueDateBR As DateTime


    Dim _TotalReceiveBR As Decimal
    Dim _dtHeaderBR As DataTable

    Dim _PICPositionBR As Integer


    Dim _CreatedByBR As String
    Dim _LastApprovedByBR As String
    Dim _LastEditorDateBR As Date
    Dim _ApprovalRemarksBR As String
    Dim _ApprovalStatusBR As String
    Dim _FkPICByEditorBR As Int64
    Dim _EditorPositionBR As Int64

    Dim _BranchCodeBR As String
    Dim _PVCodeBR As String
    Dim _BankNameBR As String
    Dim _SICodeBR As String
    Dim _FkARVoucher As Int64
    Dim _ARVoucherCode As String


    'Over Head Cost

    Dim _PkOverHeadCost As Int64

    Dim _PICByOH As Int64
    Dim _PICDateOH As DateTime
    Dim _PageOH As String
    Dim _TypeOH As String
    Dim _DescriptionOH As String
    Dim _SearchTermOH As String
    Dim _CurrentPageOH As Integer
    Dim _ResultOH As Integer
    Dim _OrderTermOH As String
    Dim _strSearch1OH As String
    Dim _strSearch2OH As String
    Dim _strSearch3OH As String
    Dim _strSearch4OH As String
    Dim _strSearch5OH As Int64
    Dim _DescHeaderOH As String
    Dim _DocCodeOH As String
    Dim _DocDateOH As Date
    Dim _FkBankOH As Int64
    Dim _AccNoOH As String
    Dim _DueDateOH As DateTime
    Dim _TotalReceiveOH As Decimal
    Dim _dtHeaderOH As DataTable
    Dim _PICPositionOH As Integer
    Dim _CreatedByOH As String
    Dim _LastApprovedByOH As String
    Dim _LastEditorDateOH As Date
    Dim _ApprovalRemarksOH As String
    Dim _ApprovalStatusOH As String
    Dim _FkPICByEditorOH As Int64
    Dim _EditorPositionOH As Int64
    Dim _BranchCodeOH As String
    Dim _PVCodeOH As String
    Dim _BankNameOH As String
    Dim _SICodeOH As String

    Dim _OHCode As String
    Dim _OHDate As Date
    Dim _OHType As String
    Dim _OHAmount As Decimal
    Dim _FkDeptOH As Int64
    Dim _FkCOAOH As Int64

    Dim _COACodeOH As String
    Dim _DeptOH As String


    'Costing

    Dim _PkMatrixCosting As Int64


    Dim _PICByMC As Int64
    Dim _PICDateMC As DateTime
    Dim _PageMC As String
    Dim _TypeMC As String
    Dim _DescriptionMC As String
    Dim _SearchTermMC As String
    Dim _CurrentPageMC As Integer
    Dim _ResultMC As Integer
    Dim _OrderTermMC As String
    Dim _strSearch1MC As String
    Dim _strSearch2MC As String

    Dim _DescHeaderMC As String

    Dim _dtHeaderMC As DataTable
    Dim _PICPositionMC As Integer
    Dim _CreatedByMC As String

    Dim _FkPICByEditorMC As Int64
    Dim _EditorPositionMC As Int64
    Dim _BranchCodeMC As String
    Dim _MatrixCode As String
    Dim _MatrixYear As Integer
    Dim _MatrixMonth As String
    Dim _FkPlantMC As Int64
    Dim _dtMatrix As DataTable

#Region "Property"

    'Costing

    Public Property dtMatrix As DataTable
        Get
            dtMatrix = _dtMatrix
        End Get
        Set(value As DataTable)
            _dtMatrix = value
        End Set
    End Property

    Public Property FkPlantMC As Int64
        Get
            FkPlantMC = _FkPlantMC
        End Get
        Set(value As Int64)
            _FkPlantMC = value
        End Set
    End Property

    Public Property MatrixYear As Integer
        Get
            MatrixYear = _MatrixYear
        End Get
        Set(value As Integer)
            _MatrixYear = value
        End Set
    End Property
    Public Property MatrixMonth As String
        Get
            MatrixMonth = _MatrixMonth
        End Get
        Set(value As String)
            _MatrixMonth = value
        End Set
    End Property


    Public Property MatrixCode As String
        Get
            MatrixCode = _MatrixCode
        End Get
        Set(value As String)
            _MatrixCode = value
        End Set
    End Property

    Public Property PkMatrixCosting As Int64
        Get
            PkMatrixCosting = _PkMatrixCosting
        End Get
        Set(value As Int64)
            _PkMatrixCosting = value
        End Set
    End Property

    Public Property PICByMC As Int64
        Get
            PICByMC = _PICByMC
        End Get
        Set(value As Int64)
            _PICByMC = value
        End Set
    End Property

    Public Property PICDateMC As DateTime
        Get
            PICDateMC = _PICDateMC
        End Get
        Set(value As DateTime)
            _PICDateMC = value
        End Set
    End Property

    Public Property PageMC As String
        Get
            PageMC = _PageMC
        End Get
        Set(value As String)
            _PageMC = value
        End Set
    End Property

    Public Property TypeMC As String
        Get
            TypeMC = _TypeMC
        End Get
        Set(value As String)
            _TypeMC = value
        End Set
    End Property

    Public Property DescriptionMC As String
        Get
            DescriptionMC = _DescriptionMC
        End Get
        Set(value As String)
            _DescriptionMC = value
        End Set
    End Property

    Public Property SearchTermMC As String
        Get
            SearchTermMC = _SearchTermMC
        End Get
        Set(value As String)
            _SearchTermMC = value
        End Set
    End Property

    Public Property CurrentPageMC As Integer
        Get
            CurrentPageMC = _CurrentPageMC
        End Get
        Set(value As Integer)
            _CurrentPageMC = value
        End Set
    End Property


    Public Property ResultMC As Integer
        Get
            ResultMC = _ResultMC
        End Get
        Set(value As Integer)
            _ResultMC = value
        End Set
    End Property


    Public Property OrderTermMC As String
        Get
            OrderTermMC = _OrderTermMC
        End Get
        Set(value As String)
            _OrderTermMC = value
        End Set
    End Property

    Public Property strSearch1MC As String
        Get
            strSearch1MC = _strSearch1MC
        End Get
        Set(value As String)
            _strSearch1MC = value
        End Set
    End Property

    Public Property strSearch2MC As String
        Get
            strSearch2MC = _strSearch2MC
        End Get
        Set(value As String)
            _strSearch2MC = value
        End Set
    End Property

    Public Property DescHeaderMC As String
        Get
            DescHeaderMC = _DescHeaderMC
        End Get
        Set(value As String)
            _DescHeaderMC = value
        End Set
    End Property

    Public Property dtHeaderMC As DataTable
        Get
            dtHeaderMC = _dtHeaderMC
        End Get
        Set(value As DataTable)
            _dtHeaderMC = value
        End Set
    End Property

    Public Property PICPositionMC As Integer
        Get
            PICPositionMC = _PICPositionMC
        End Get
        Set(value As Integer)
            _PICPositionMC = value
        End Set
    End Property

    Public Property CreatedByMC As String
        Get
            CreatedByMC = _CreatedByMC
        End Get
        Set(value As String)
            _CreatedByMC = value
        End Set
    End Property

    Public Property FkPICByEditorMC As Int64
        Get
            FkPICByEditorMC = _FkPICByEditorMC
        End Get
        Set(value As Int64)
            _FkPICByEditorMC = value
        End Set
    End Property

    Public Property EditorPositionMC As Int64
        Get
            EditorPositionMC = _EditorPositionMC
        End Get
        Set(value As Int64)
            _EditorPositionMC = value
        End Set
    End Property

    Public Property BranchCodeMC As String
        Get
            BranchCodeMC = _BranchCodeMC
        End Get
        Set(value As String)
            _BranchCodeMC = value
        End Set
    End Property






    'Over Head Cost
    Public Property PkOverHeadCost As String
        Get
            PkOverHeadCost = _PkOverHeadCost
        End Get
        Set(value As String)
            _PkOverHeadCost = value
        End Set
    End Property
    Public Property DeptOH As String
        Get
            DeptOH = _DeptOH
        End Get
        Set(value As String)
            _DeptOH = value
        End Set
    End Property
    Public Property COACodeOH As String
        Get
            COACodeOH = _COACodeOH
        End Get
        Set(value As String)
            _COACodeOH = value
        End Set
    End Property

    Public Property FkCOAOH As Int64
        Get
            FkCOAOH = _FkCOAOH
        End Get
        Set(value As Int64)
            _FkCOAOH = value
        End Set
    End Property
    Public Property FkDeptOH As Int64
        Get
            FkDeptOH = _FkDeptOH
        End Get
        Set(value As Int64)
            _FkDeptOH = value
        End Set
    End Property

    Public Property OHAmount As Decimal
        Get
            OHAmount = _OHAmount
        End Get
        Set(value As Decimal)
            _OHAmount = value
        End Set
    End Property

    Public Property OHType As String
        Get
            OHType = _OHType
        End Get
        Set(value As String)
            _OHType = value
        End Set
    End Property
    Public Property OHDate As Date
        Get
            OHDate = _OHDate
        End Get
        Set(value As Date)
            _OHDate = value
        End Set
    End Property

    Public Property OHCode As String
        Get
            OHCode = _OHCode
        End Get
        Set(value As String)
            _OHCode = value
        End Set
    End Property

    Public Property SICodeOH As String
        Get
            SICodeOH = _SICodeOH
        End Get
        Set(value As String)
            _SICodeOH = value
        End Set
    End Property


    Public Property BankNameOH As String
        Get
            BankNameOH = _BankNameOH
        End Get
        Set(value As String)
            _BankNameOH = value
        End Set
    End Property

    Public Property PVCodeOH As String
        Get
            PVCodeOH = _PVCodeOH
        End Get
        Set(value As String)
            _PVCodeOH = value
        End Set
    End Property



    Public Property DueDateOH As DateTime
        Get
            DueDateOH = _DueDateOH
        End Get
        Set(value As DateTime)
            _DueDateOH = value
        End Set
    End Property

    Public Property FkPICByEditorOH() As Int64
        Get
            FkPICByEditorOH = _FkPICByEditorOH
        End Get
        Set(ByVal value As Int64)
            _FkPICByEditorOH = value
        End Set
    End Property

    Public Property EditorPositionOH() As Int64
        Get
            EditorPositionOH = _EditorPositionOH
        End Get
        Set(ByVal value As Int64)
            _EditorPositionOH = value
        End Set
    End Property

    Public Property CreatedByOH As String
        Get
            CreatedByOH = _CreatedByOH
        End Get
        Set(value As String)
            _CreatedByOH = value
        End Set
    End Property


    Public Property LastApprovedByOH As String
        Get
            LastApprovedByOH = _LastApprovedByOH
        End Get
        Set(value As String)
            _LastApprovedByOH = value
        End Set
    End Property

    Public Property LastEditorDateOH As Date
        Get
            LastEditorDateOH = _LastEditorDateOH
        End Get
        Set(value As Date)
            _LastEditorDateOH = value
        End Set
    End Property

    Public Property ApprovalRemarksOH As String
        Get
            ApprovalRemarksOH = _ApprovalRemarksOH
        End Get
        Set(value As String)
            _ApprovalRemarksOH = value
        End Set
    End Property

    Public Property ApprovalStatusOH As String
        Get
            ApprovalStatusOH = _ApprovalStatusOH
        End Get
        Set(value As String)
            _ApprovalStatusOH = value
        End Set
    End Property


    Public Property DescHeaderOH As String
        Get
            DescHeaderOH = _DescHeaderOH
        End Get
        Set(value As String)
            _DescHeaderOH = value
        End Set
    End Property

    Public Property DocCodeOH As String
        Get
            DocCodeOH = _DocCodeOH
        End Get
        Set(value As String)
            _DocCodeOH = value
        End Set
    End Property

    Public Property DocDateOH As Date
        Get
            DocDateOH = _DocDateOH
        End Get
        Set(value As Date)
            _DocDateOH = value
        End Set
    End Property

    Public Property FkBankOH As Int64
        Get
            FkBankOH = _FkBankOH
        End Get
        Set(value As Int64)
            _FkBankOH = value
        End Set
    End Property

    Public Property AccNoOH As String
        Get
            AccNoOH = _AccNoOH
        End Get
        Set(value As String)
            _AccNoOH = value
        End Set
    End Property



    Public Property TotalReceiveOH As Decimal
        Get
            TotalReceiveOH = _TotalReceiveOH
        End Get
        Set(value As Decimal)
            _TotalReceiveOH = value
        End Set
    End Property

    Public Property dtHeaderOH As DataTable
        Get
            dtHeaderOH = _dtHeaderOH
        End Get
        Set(value As DataTable)
            _dtHeaderOH = value
        End Set
    End Property


    Public Property PICPositionOH As Integer
        Get
            PICPositionOH = _PICPositionOH
        End Get
        Set(value As Integer)
            _PICPositionOH = value
        End Set
    End Property


    Public Property strSearch1OH As String
        Get
            strSearch1OH = _strSearch1OH
        End Get
        Set(value As String)
            _strSearch1OH = value
        End Set
    End Property
    Public Property strSearch2OH As String
        Get
            strSearch2OH = _strSearch2OH
        End Get
        Set(value As String)
            _strSearch2OH = value
        End Set
    End Property
    Public Property strSearch3OH As String
        Get
            strSearch3OH = _strSearch3OH
        End Get
        Set(value As String)
            _strSearch3OH = value
        End Set
    End Property
    Public Property strSearch4OH As String
        Get
            strSearch4OH = _strSearch4OH
        End Get
        Set(value As String)
            _strSearch4OH = value
        End Set
    End Property
    Public Property strSearch5OH As Int64
        Get
            strSearch5OH = _strSearch5OH
        End Get
        Set(value As Int64)
            _strSearch5OH = value
        End Set
    End Property
    Public Property OrderTermOH As String
        Get
            OrderTermOH = _OrderTermOH
        End Get
        Set(value As String)
            _OrderTermOH = value
        End Set
    End Property
    Public Property ResultOH As Integer
        Get
            ResultOH = _ResultOH
        End Get
        Set(value As Integer)
            _ResultOH = value
        End Set
    End Property

    Public Property CurrentPageOH As Integer
        Get
            CurrentPageOH = _CurrentPageOH
        End Get
        Set(value As Integer)
            _CurrentPageOH = value
        End Set
    End Property

    Public Property PICByOH As Int64
        Get
            PICByOH = _PICByOH
        End Get
        Set(value As Int64)
            _PICByOH = value
        End Set
    End Property
    Public Property PICDateOH As DateTime
        Get
            PICDateOH = _PICDateOH
        End Get
        Set(value As DateTime)
            _PICDateOH = value
        End Set
    End Property

    Public Property TypeOH As String
        Get
            TypeOH = _TypeOH
        End Get
        Set(value As String)
            _TypeOH = value
        End Set
    End Property

    Public Property DescriptionOH As String
        Get
            DescriptionOH = _DescriptionOH
        End Get
        Set(value As String)
            _DescriptionOH = value
        End Set
    End Property
    Public Property SearchTermOH As String
        Get
            SearchTermOH = _SearchTermOH
        End Get
        Set(value As String)
            _SearchTermOH = value
        End Set
    End Property
    Public Property PageOH As String
        Get
            PageOH = _PageOH
        End Get
        Set(value As String)
            _PageOH = value
        End Set
    End Property



    'Bank Reconciliation

    Public Property FkARVoucher As Int64
        Get
            FkARVoucher = _FkARVoucher
        End Get
        Set(value As Int64)
            _FkARVoucher = value
        End Set
    End Property

    Public Property ARVoucherCode As String
        Get
            ARVoucherCode = _ARVoucherCode
        End Get
        Set(value As String)
            _ARVoucherCode = value
        End Set
    End Property

    Public Property PkBankReconciliation As Int64
        Get
            PkBankReconciliation = _PkBankReconciliation
        End Get
        Set(value As Int64)
            _PkBankReconciliation = value
        End Set
    End Property

    Public Property SICodeBR As String
        Get
            SICodeBR = _SICodeBR
        End Get
        Set(value As String)
            _SICodeBR = value
        End Set
    End Property


    Public Property BankNameBR As String
        Get
            BankNameBR = _BankNameBR
        End Get
        Set(value As String)
            _BankNameBR = value
        End Set
    End Property
    Public Property BranchCodeBR As String
        Get
            BranchCodeBR = _BranchCodeBR
        End Get
        Set(value As String)
            _BranchCodeBR = value
        End Set
    End Property

    Public Property PVCodeBR As String
        Get
            PVCodeBR = _PVCodeBR
        End Get
        Set(value As String)
            _PVCodeBR = value
        End Set
    End Property



    Public Property DueDateBR As DateTime
        Get
            DueDateBR = _DueDateBR
        End Get
        Set(value As DateTime)
            _DueDateBR = value
        End Set
    End Property

    Public Property FkPICByEditorBR() As Int64
        Get
            FkPICByEditorBR = _FkPICByEditorBR
        End Get
        Set(ByVal value As Int64)
            _FkPICByEditorBR = value
        End Set
    End Property

    Public Property EditorPositionBR() As Int64
        Get
            EditorPositionBR = _EditorPositionBR
        End Get
        Set(ByVal value As Int64)
            _EditorPositionBR = value
        End Set
    End Property

    Public Property CreatedByBR As String
        Get
            CreatedByBR = _CreatedByBR
        End Get
        Set(value As String)
            _CreatedByBR = value
        End Set
    End Property


    Public Property LastApprovedByBR As String
        Get
            LastApprovedByBR = _LastApprovedByBR
        End Get
        Set(value As String)
            _LastApprovedByBR = value
        End Set
    End Property

    Public Property LastEditorDateBR As Date
        Get
            LastEditorDateBR = _LastEditorDateBR
        End Get
        Set(value As Date)
            _LastEditorDateBR = value
        End Set
    End Property

    Public Property ApprovalRemarksBR As String
        Get
            ApprovalRemarksBR = _ApprovalRemarksBR
        End Get
        Set(value As String)
            _ApprovalRemarksBR = value
        End Set
    End Property

    Public Property ApprovalStatusBR As String
        Get
            ApprovalStatusBR = _ApprovalStatusBR
        End Get
        Set(value As String)
            _ApprovalStatusBR = value
        End Set
    End Property


    Public Property BRDate As Date
        Get
            BRDate = _BRDate
        End Get
        Set(value As Date)
            _BRDate = value
        End Set
    End Property


    Public Property BRCode As String
        Get
            BRCode = _BRCode
        End Get
        Set(value As String)
            _BRCode = value
        End Set
    End Property

    Public Property FkBranchBR As Int64
        Get
            FkBranchBR = _FkBranchBR
        End Get
        Set(value As Int64)
            _FkBranchBR = value
        End Set
    End Property

    Public Property PaymentTypeBR As String
        Get
            PaymentTypeBR = _PaymentTypeBR
        End Get
        Set(value As String)
            _PaymentTypeBR = value
        End Set
    End Property
    Public Property ReceivableTypeBR As String
        Get
            ReceivableTypeBR = _ReceivableTypeBR
        End Get
        Set(value As String)
            _ReceivableTypeBR = value
        End Set
    End Property

    Public Property FkSupplierBR As Int64
        Get
            FkSupplierBR = _FkSupplierBR
        End Get
        Set(value As Int64)
            _FkSupplierBR = value
        End Set
    End Property

    Public Property DescHeaderBR As String
        Get
            DescHeaderBR = _DescHeaderBR
        End Get
        Set(value As String)
            _DescHeaderBR = value
        End Set
    End Property

    Public Property DocCodeBR As String
        Get
            DocCodeBR = _DocCodeBR
        End Get
        Set(value As String)
            _DocCodeBR = value
        End Set
    End Property

    Public Property DocDateBR As Date
        Get
            DocDateBR = _DocDateBR
        End Get
        Set(value As Date)
            _DocDateBR = value
        End Set
    End Property

    Public Property FkBankBR As Int64
        Get
            FkBankBR = _FkBankBR
        End Get
        Set(value As Int64)
            _FkBankBR = value
        End Set
    End Property

    Public Property AccNoBR As String
        Get
            AccNoBR = _AccNoBR
        End Get
        Set(value As String)
            _AccNoBR = value
        End Set
    End Property



    Public Property TotalReceiveBR As Decimal
        Get
            TotalReceiveBR = _TotalReceiveBR
        End Get
        Set(value As Decimal)
            _TotalReceiveBR = value
        End Set
    End Property

    Public Property dtHeaderBR As DataTable
        Get
            dtHeaderBR = _dtHeaderBR
        End Get
        Set(value As DataTable)
            _dtHeaderBR = value
        End Set
    End Property


    Public Property PICPositionBR As Integer
        Get
            PICPositionBR = _PICPositionBR
        End Get
        Set(value As Integer)
            _PICPositionBR = value
        End Set
    End Property


    Public Property strSearch1BR As String
        Get
            strSearch1BR = _strSearch1BR
        End Get
        Set(value As String)
            _strSearch1BR = value
        End Set
    End Property
    Public Property strSearch2BR As String
        Get
            strSearch2BR = _strSearch2BR
        End Get
        Set(value As String)
            _strSearch2BR = value
        End Set
    End Property
    Public Property strSearch3BR As String
        Get
            strSearch3BR = _strSearch3BR
        End Get
        Set(value As String)
            _strSearch3BR = value
        End Set
    End Property
    Public Property strSearch4BR As String
        Get
            strSearch4BR = _strSearch4BR
        End Get
        Set(value As String)
            _strSearch4BR = value
        End Set
    End Property
    Public Property strSearch5BR As Int64
        Get
            strSearch5BR = _strSearch5BR
        End Get
        Set(value As Int64)
            _strSearch5BR = value
        End Set
    End Property
    Public Property OrderTermBR As String
        Get
            OrderTermBR = _OrderTermBR
        End Get
        Set(value As String)
            _OrderTermBR = value
        End Set
    End Property
    Public Property ResultBR As Integer
        Get
            ResultBR = _ResultBR
        End Get
        Set(value As Integer)
            _ResultBR = value
        End Set
    End Property

    Public Property CurrentPageBR As Integer
        Get
            CurrentPageBR = _CurrentPageBR
        End Get
        Set(value As Integer)
            _CurrentPageBR = value
        End Set
    End Property

    Public Property PICByBR As Int64
        Get
            PICByBR = _PICByBR
        End Get
        Set(value As Int64)
            _PICByBR = value
        End Set
    End Property
    Public Property PICDateBR As DateTime
        Get
            PICDateBR = _PICDateBR
        End Get
        Set(value As DateTime)
            _PICDateBR = value
        End Set
    End Property

    Public Property TypeBR As String
        Get
            TypeBR = _TypeBR
        End Get
        Set(value As String)
            _TypeBR = value
        End Set
    End Property

    Public Property DescriptionBR As String
        Get
            DescriptionBR = _DescriptionBR
        End Get
        Set(value As String)
            _DescriptionBR = value
        End Set
    End Property
    Public Property SearchTermBR As String
        Get
            SearchTermBR = _SearchTermBR
        End Get
        Set(value As String)
            _SearchTermBR = value
        End Set
    End Property
    Public Property PageBR As String
        Get
            PageBR = _PageBR
        End Get
        Set(value As String)
            _PageBR = value
        End Set
    End Property



    'AR Voucher
    Public Property StampValueAR As Decimal
        Get
            StampValueAR = _StampValueAR
        End Get
        Set(value As Decimal)
            _StampValueAR = value
        End Set
    End Property

    Public Property EFakturAR As String
        Get
            EFakturAR = _EFakturAR
        End Get
        Set(value As String)
            _EFakturAR = value
        End Set
    End Property

    Public Property FkCustomerAR As Int64
        Get
            FkCustomerAR = _FkCustomerAR
        End Get
        Set(value As Int64)
            _FkCustomerAR = value
        End Set
    End Property

    Public Property ReceiveDateAR As DateTime
        Get
            ReceiveDateAR = _ReceiveDateAR
        End Get
        Set(value As DateTime)
            _ReceiveDateAR = value
        End Set
    End Property

    Public Property AdjustCharged As Boolean
        Get
            AdjustCharged = _AdjustCharged
        End Get
        Set(value As Boolean)
            _AdjustCharged = value
        End Set
    End Property

    Public Property SubtotalAR As Decimal
        Get
            SubtotalAR = _SubtotalAR
        End Get
        Set(value As Decimal)
            _SubtotalAR = value
        End Set
    End Property

    Public Property PPNAR As Decimal
        Get
            PPNAR = _PPNAR
        End Get
        Set(value As Decimal)
            _PPNAR = value
        End Set
    End Property

    Public Property PPNValueAR As Decimal
        Get
            PPNValueAR = _PPNValueAR
        End Get
        Set(value As Decimal)
            _PPNValueAR = value
        End Set
    End Property

    Public Property DownPaymentAR As Decimal
        Get
            DownPaymentAR = _DownPaymentAR
        End Get
        Set(value As Decimal)
            _DownPaymentAR = value
        End Set
    End Property


    Public Property GrandTotalAR As Decimal
        Get
            GrandTotalAR = _GrandTotalAR
        End Get
        Set(value As Decimal)
            _GrandTotalAR = value
        End Set
    End Property

    Public Property dtSalesInvoiceAR As DataTable
        Get
            dtSalesInvoiceAR = _dtSalesInvoiceAR
        End Get
        Set(value As DataTable)
            _dtSalesInvoiceAR = value
        End Set
    End Property

    Public Property AdjustValue As Decimal
        Get
            AdjustValue = _AdjustValue
        End Get
        Set(value As Decimal)
            _AdjustValue = value
        End Set
    End Property

    Public Property SICodeAR As String
        Get
            SICodeAR = _SICodeAR
        End Get
        Set(value As String)
            _SICodeAR = value
        End Set
    End Property

    Public Property AdminBankAR As Decimal
        Get
            AdminBankAR = _AdminBankAR
        End Get
        Set(value As Decimal)
            _AdminBankAR = value
        End Set
    End Property

    Public Property AdminCharged As Boolean
        Get
            AdminCharged = _AdminCharged
        End Get
        Set(value As Boolean)
            _AdminCharged = value
        End Set
    End Property

    Public Property ClearedGiro As Boolean
        Get
            ClearedGiro = _ClearedGiro
        End Get
        Set(value As Boolean)
            _ClearedGiro = value
        End Set
    End Property

    Public Property StampCharged As Boolean
        Get
            StampCharged = _StampCharged
        End Get
        Set(value As Boolean)
            _StampCharged = value
        End Set
    End Property
    Public Property FkSalesInvoice As Int64
        Get
            FkSalesInvoice = _FkSalesInvoice
        End Get
        Set(value As Int64)
            _FkSalesInvoice = value
        End Set
    End Property

    Public Property BankNameAR As String
        Get
            BankNameAR = _BankNameAR
        End Get
        Set(value As String)
            _BankNameAR = value
        End Set
    End Property
    Public Property BranchCodeAR As String
        Get
            BranchCodeAR = _BranchCodeAR
        End Get
        Set(value As String)
            _BranchCodeAR = value
        End Set
    End Property

    Public Property PVCodeAR As String
        Get
            PVCodeAR = _PVCodeAR
        End Get
        Set(value As String)
            _PVCodeAR = value
        End Set
    End Property


    Public Property ReceivableType As String
        Get
            ReceivableType = _ReceivableType
        End Get
        Set(value As String)
            _ReceivableType = value
        End Set
    End Property

    Public Property DueDateAR As DateTime
        Get
            DueDateAR = _DueDateAR
        End Get
        Set(value As DateTime)
            _DueDateAR = value
        End Set
    End Property
    Public Property FkPaymentVoucher() As Int64
        Get
            FkPaymentVoucher = _FkPaymentVoucher
        End Get
        Set(ByVal value As Int64)
            _FkPaymentVoucher = value
        End Set
    End Property

    Public Property FkPICByEditorAR() As Int64
        Get
            FkPICByEditorAR = _FkPICByEditorAR
        End Get
        Set(ByVal value As Int64)
            _FkPICByEditorAR = value
        End Set
    End Property

    Public Property EditorPositionAR() As Int64
        Get
            EditorPositionAR = _EditorPositionAR
        End Get
        Set(ByVal value As Int64)
            _EditorPositionAR = value
        End Set
    End Property

    Public Property CreatedByAR As String
        Get
            CreatedByAR = _CreatedByAR
        End Get
        Set(value As String)
            _CreatedByAR = value
        End Set
    End Property


    Public Property LastApprovedByAR As String
        Get
            LastApprovedByAR = _LastApprovedByAR
        End Get
        Set(value As String)
            _LastApprovedByAR = value
        End Set
    End Property

    Public Property LastEditorDateAR As Date
        Get
            LastEditorDateAR = _LastEditorDateAR
        End Get
        Set(value As Date)
            _LastEditorDateAR = value
        End Set
    End Property

    Public Property ApprovalRemarksAR As String
        Get
            ApprovalRemarksAR = _ApprovalRemarksAR
        End Get
        Set(value As String)
            _ApprovalRemarksAR = value
        End Set
    End Property

    Public Property ApprovalStatusAR As String
        Get
            ApprovalStatusAR = _ApprovalStatusAR
        End Get
        Set(value As String)
            _ApprovalStatusAR = value
        End Set
    End Property


    Public Property ARDate As Date
        Get
            ARDate = _ARDate
        End Get
        Set(value As Date)
            _ARDate = value
        End Set
    End Property


    Public Property ARCode As String
        Get
            ARCode = _ARCode
        End Get
        Set(value As String)
            _ARCode = value
        End Set
    End Property

    Public Property FkBranchAR As Int64
        Get
            FkBranchAR = _FkBranchAR
        End Get
        Set(value As Int64)
            _FkBranchAR = value
        End Set
    End Property

    Public Property PaymentTypeAR As String
        Get
            PaymentTypeAR = _PaymentTypeAR
        End Get
        Set(value As String)
            _PaymentTypeAR = value
        End Set
    End Property

    Public Property FkSupplierAR As Int64
        Get
            FkSupplierAR = _FkSupplierAR
        End Get
        Set(value As Int64)
            _FkSupplierAR = value
        End Set
    End Property

    Public Property DescHeaderAR As String
        Get
            DescHeaderAR = _DescHeaderAR
        End Get
        Set(value As String)
            _DescHeaderAR = value
        End Set
    End Property

    Public Property DocCodeAR As String
        Get
            DocCodeAR = _DocCodeAR
        End Get
        Set(value As String)
            _DocCodeAR = value
        End Set
    End Property

    Public Property DocDateAR As Date
        Get
            DocDateAR = _DocDateAR
        End Get
        Set(value As Date)
            _DocDateAR = value
        End Set
    End Property

    Public Property FkBankAR As Int64
        Get
            FkBankAR = _FkBankAR
        End Get
        Set(value As Int64)
            _FkBankAR = value
        End Set
    End Property

    Public Property AccNoAR As String
        Get
            AccNoAR = _AccNoAR
        End Get
        Set(value As String)
            _AccNoAR = value
        End Set
    End Property



    Public Property TotalReceive As Decimal
        Get
            TotalReceive = _TotalReceive
        End Get
        Set(value As Decimal)
            _TotalReceive = value
        End Set
    End Property

    Public Property dtHeaderAR As DataTable
        Get
            dtHeaderAR = _dtHeaderAR
        End Get
        Set(value As DataTable)
            _dtHeaderAR = value
        End Set
    End Property


    Public Property PICPositionAR As Integer
        Get
            PICPositionAR = _PICPositionAR
        End Get
        Set(value As Integer)
            _PICPositionAR = value
        End Set
    End Property


    Public Property strSearch1AR As String
        Get
            strSearch1AR = _strSearch1AR
        End Get
        Set(value As String)
            _strSearch1AR = value
        End Set
    End Property
    Public Property strSearch2AR As String
        Get
            strSearch2AR = _strSearch2AR
        End Get
        Set(value As String)
            _strSearch2AR = value
        End Set
    End Property
    Public Property strSearch3AR As String
        Get
            strSearch3AR = _strSearch3AR
        End Get
        Set(value As String)
            _strSearch3AR = value
        End Set
    End Property
    Public Property strSearch4AR As String
        Get
            strSearch4AR = _strSearch4AR
        End Get
        Set(value As String)
            _strSearch4AR = value
        End Set
    End Property
    Public Property strSearch5AR As Int64
        Get
            strSearch5AR = _strSearch5AR
        End Get
        Set(value As Int64)
            _strSearch5AR = value
        End Set
    End Property
    Public Property OrderTermAR As String
        Get
            OrderTermAR = _OrderTermAR
        End Get
        Set(value As String)
            _OrderTermAR = value
        End Set
    End Property
    Public Property ResultAR As Integer
        Get
            ResultAR = _ResultAR
        End Get
        Set(value As Integer)
            _ResultAR = value
        End Set
    End Property

    Public Property CurrentPageAR As Integer
        Get
            CurrentPageAR = _CurrentPageAR
        End Get
        Set(value As Integer)
            _CurrentPageAR = value
        End Set
    End Property
    Public Property PkReceivableVoucher As Int64
        Get
            PkReceivableVoucher = _PkReceivableVoucher
        End Get
        Set(value As Int64)
            _PkReceivableVoucher = value
        End Set
    End Property

    Public Property CustomerAR As String
        Get
            CustomerAR = _CustomerAR
        End Get
        Set(value As String)
            _CustomerAR = value
        End Set
    End Property
    Public Property PICByAR As Int64
        Get
            PICByAR = _PICByAR
        End Get
        Set(value As Int64)
            _PICByAR = value
        End Set
    End Property
    Public Property PICDateAR As DateTime
        Get
            PICDateAR = _PICDateAR
        End Get
        Set(value As DateTime)
            _PICDateAR = value
        End Set
    End Property

    Public Property TypeAR As String
        Get
            TypeAR = _TypeAR
        End Get
        Set(value As String)
            _TypeAR = value
        End Set
    End Property

    Public Property DescriptionAR As String
        Get
            DescriptionAR = _DescriptionAR
        End Get
        Set(value As String)
            _DescriptionAR = value
        End Set
    End Property
    Public Property SearchTermAR As String
        Get
            SearchTermAR = _SearchTermAR
        End Get
        Set(value As String)
            _SearchTermAR = value
        End Set
    End Property
    Public Property PageAR As String
        Get
            PageAR = _PageAR
        End Get
        Set(value As String)
            _PageAR = value
        End Set
    End Property




    'Payment Voucher
    Public Property FkPICByEditorPV() As Int64
        Get
            FkPICByEditorPV = _FkPICByEditorPV
        End Get
        Set(ByVal value As Int64)
            _FkPICByEditorPV = value
        End Set
    End Property

    Public Property EditorPositionPV() As Int64
        Get
            EditorPositionPV = _EditorPositionPV
        End Get
        Set(ByVal value As Int64)
            _EditorPositionPV = value
        End Set
    End Property


    Public Property ClearedGiroPV() As Boolean
        Get
            ClearedGiroPV = _ClearedGiroPV
        End Get
        Set(ByVal value As Boolean)
            _ClearedGiroPV = value
        End Set
    End Property

    Public Property BranchCodePV As String
        Get
            BranchCodePV = _BranchCodePV
        End Get
        Set(value As String)
            _BranchCodePV = value
        End Set
    End Property

    Public Property BankNamePV As String
        Get
            BankNamePV = _BankNamePV
        End Get
        Set(value As String)
            _BankNamePV = value
        End Set
    End Property

    Public Property SupplierNamePV As String
        Get
            SupplierNamePV = _SupplierNamePV
        End Get
        Set(value As String)
            _SupplierNamePV = value
        End Set
    End Property

    Public Property BankNameAll As String
        Get
            BankNameAll = _BankNameAll
        End Get
        Set(value As String)
            _BankNameAll = value
        End Set
    End Property

    Public Property CashBondNo As String
        Get
            CashBondNo = _CashBondNo
        End Get
        Set(value As String)
            _CashBondNo = value
        End Set
    End Property

    Public Property BankNameCL As String
        Get
            BankNameCL = _BankNameCL
        End Get
        Set(value As String)
            _BankNameCL = value
        End Set
    End Property

    Public Property SalaryCode As String
        Get
            SalaryCode = _SalaryCode
        End Get
        Set(value As String)
            _SalaryCode = value
        End Set
    End Property

    Public Property BankSalary As String
        Get
            BankSalary = _BankSalary
        End Get
        Set(value As String)
            _BankSalary = value
        End Set
    End Property

    Public Property EmpName As String
        Get
            EmpName = _EmpName
        End Get
        Set(value As String)
            _EmpName = value
        End Set
    End Property

    Public Property CreatedByPV As String
        Get
            CreatedByPV = _CreatedByPV
        End Get
        Set(value As String)
            _CreatedByPV = value
        End Set
    End Property


    Public Property LastApprovedByPV As String
        Get
            LastApprovedByPV = _LastApprovedByPV
        End Get
        Set(value As String)
            _LastApprovedByPV = value
        End Set
    End Property

    Public Property LastEditorDate As Date
        Get
            LastEditorDate = _LastEditorDate
        End Get
        Set(value As Date)
            _LastEditorDate = value
        End Set
    End Property

    Public Property ApprovalRemarksPV As String
        Get
            ApprovalRemarksPV = _ApprovalRemarksPV
        End Get
        Set(value As String)
            _ApprovalRemarksPV = value
        End Set
    End Property

    Public Property ApprovalStatusPV As String
        Get
            ApprovalStatusPV = _ApprovalStatusPV
        End Get
        Set(value As String)
            _ApprovalStatusPV = value
        End Set
    End Property


    Public Property PVDate As Date
        Get
            PVDate = _PVDate
        End Get
        Set(value As Date)
            _PVDate = value
        End Set
    End Property
    Public Property Payment As String
        Get
            Payment = _Payment
        End Get
        Set(value As String)
            _Payment = value
        End Set
    End Property

    Public Property FkRequest As Int64
        Get
            FkRequest = _FkRequest
        End Get
        Set(value As Int64)
            _FkRequest = value
        End Set
    End Property

    Public Property FkBankPVAll As Int64
        Get
            FkBankPVAll = _FkBankPVAll
        End Get
        Set(value As Int64)
            _FkBankPVAll = value
        End Set
    End Property

    Public Property AdminBank As Decimal
        Get
            AdminBank = _AdminBank
        End Get
        Set(value As Decimal)
            _AdminBank = value
        End Set
    End Property

    Public Property DocCodeCash As String
        Get
            DocCodeCash = _DocCodeCash
        End Get
        Set(value As String)
            _DocCodeCash = value
        End Set
    End Property

    Public Property NameCash As String
        Get
            NameCash = _NameCash
        End Get
        Set(value As String)
            _NameCash = value
        End Set
    End Property
    Public Property DateCash As Date
        Get
            DateCash = _DateCash
        End Get
        Set(value As Date)
            _DateCash = value
        End Set
    End Property
    Public Property TotalCash As Decimal
        Get
            TotalCash = _TotalCash
        End Get
        Set(value As Decimal)
            _TotalCash = value
        End Set
    End Property
    Public Property DocCodeCL As String
        Get
            DocCodeCL = _DocCodeCL
        End Get
        Set(value As String)
            _DocCodeCL = value
        End Set
    End Property

    Public Property FkCashLoanPayment As Int64
        Get
            FkCashLoanPayment = _FkCashLoanPayment
        End Get
        Set(value As Int64)
            _FkCashLoanPayment = value
        End Set
    End Property

    Public Property FkBankCL As Int64
        Get
            FkBankCL = _FkBankCL
        End Get
        Set(value As Int64)
            _FkBankCL = value
        End Set
    End Property

    Public Property AccNoCL As String
        Get
            AccNoCL = _AccNoCL
        End Get
        Set(value As String)
            _AccNoCL = value
        End Set
    End Property

    Public Property AccNameCL As String
        Get
            AccNameCL = _AccNameCL
        End Get
        Set(value As String)
            _AccNameCL = value
        End Set
    End Property


    Public Property DocDateCL As Date
        Get
            DocDateCL = _DocDateCL
        End Get
        Set(value As Date)
            _DocDateCL = value
        End Set
    End Property

    Public Property TotalCL As Decimal
        Get
            TotalCL = _TotalCL
        End Get
        Set(value As Decimal)
            _TotalCL = value
        End Set
    End Property


    Public Property DocCodeSalary As String
        Get
            DocCodeSalary = _DocCodeSalary
        End Get
        Set(value As String)
            _DocCodeSalary = value
        End Set
    End Property

    Public Property FkSalaryPayment As Int64
        Get
            FkSalaryPayment = _FkSalaryPayment
        End Get
        Set(value As Int64)
            _FkSalaryPayment = value
        End Set
    End Property

    Public Property FkBankSalary As Int64
        Get
            FkBankSalary = _FkBankSalary
        End Get
        Set(value As Int64)
            _FkBankSalary = value
        End Set
    End Property

    Public Property AccNoSalary As String
        Get
            AccNoSalary = _AccNoSalary
        End Get
        Set(value As String)
            _AccNoSalary = value
        End Set
    End Property

    Public Property AccNameSalary As String
        Get
            AccNameSalary = _AccNameSalary
        End Get
        Set(value As String)
            _AccNameSalary = value
        End Set
    End Property


    Public Property DocDateSalary As Date
        Get
            DocDateSalary = _DocDateSalary
        End Get
        Set(value As Date)
            _DocDateSalary = value
        End Set
    End Property

    Public Property TotalSalary As Decimal
        Get
            TotalSalary = _TotalSalary
        End Get
        Set(value As Decimal)
            _TotalSalary = value
        End Set
    End Property



    Public Property PVCode As String
        Get
            PVCode = _PVCode
        End Get
        Set(value As String)
            _PVCode = value
        End Set
    End Property

    Public Property FkBranchPV As Int64
        Get
            FkBranchPV = _FkBranchPV
        End Get
        Set(value As Int64)
            _FkBranchPV = value
        End Set
    End Property

    Public Property PaymentTypePV As String
        Get
            PaymentTypePV = _PaymentTypePV
        End Get
        Set(value As String)
            _PaymentTypePV = value
        End Set
    End Property

    Public Property FkSupplierPV As Int64
        Get
            FkSupplierPV = _FkSupplierPV
        End Get
        Set(value As Int64)
            _FkSupplierPV = value
        End Set
    End Property

    Public Property DescHeaderPV As String
        Get
            DescHeaderPV = _DescHeaderPV
        End Get
        Set(value As String)
            _DescHeaderPV = value
        End Set
    End Property

    Public Property DocCode As String
        Get
            DocCode = _DocCode
        End Get
        Set(value As String)
            _DocCode = value
        End Set
    End Property

    Public Property DocDate As Date
        Get
            DocDate = _DocDate
        End Get
        Set(value As Date)
            _DocDate = value
        End Set
    End Property

    Public Property FkBankPV As Int64
        Get
            FkBankPV = _FkBankPV
        End Get
        Set(value As Int64)
            _FkBankPV = value
        End Set
    End Property

    Public Property AccNoPV As String
        Get
            AccNoPV = _AccNoPV
        End Get
        Set(value As String)
            _AccNoPV = value
        End Set
    End Property

    Public Property ReceiptBy As String
        Get
            ReceiptBy = _ReceiptBy
        End Get
        Set(value As String)
            _ReceiptBy = value
        End Set
    End Property

    Public Property TotalPayment As Decimal
        Get
            TotalPayment = _TotalPayment
        End Get
        Set(value As Decimal)
            _TotalPayment = value
        End Set
    End Property

    Public Property dtHeaderPV As DataTable
        Get
            dtHeaderPV = _dtHeaderPV
        End Get
        Set(value As DataTable)
            _dtHeaderPV = value
        End Set
    End Property
    Public Property dtHeaderPetty As DataTable
        Get
            dtHeaderPetty = _dtHeaderPetty
        End Get
        Set(value As DataTable)
            _dtHeaderPetty = value
        End Set
    End Property

    Public Property PICPositionPV As Integer
        Get
            PICPositionPV = _PICPositionPV
        End Get
        Set(value As Integer)
            _PICPositionPV = value
        End Set
    End Property


    Public Property strSearch1PV As String
        Get
            strSearch1PV = _strSearch1PV
        End Get
        Set(value As String)
            _strSearch1PV = value
        End Set
    End Property
    Public Property strSearch2PV As String
        Get
            strSearch2PV = _strSearch2PV
        End Get
        Set(value As String)
            _strSearch2PV = value
        End Set
    End Property
    Public Property strSearch3PV As Int64
        Get
            strSearch3PV = _strSearch3PV
        End Get
        Set(value As Int64)
            _strSearch3PV = value
        End Set
    End Property
    Public Property strSearch4PV As Int64
        Get
            strSearch4PV = _strSearch4PV
        End Get
        Set(value As Int64)
            _strSearch4PV = value
        End Set
    End Property
    Public Property strSearch5PV As String
        Get
            strSearch5PV = _strSearch5PV
        End Get
        Set(value As String)
            _strSearch5PV = value
        End Set
    End Property
    Public Property OrderTermPV As String
        Get
            OrderTermPV = _OrderTermPV
        End Get
        Set(value As String)
            _OrderTermPV = value
        End Set
    End Property
    Public Property ResultPV As Integer
        Get
            ResultPV = _ResultPV
        End Get
        Set(value As Integer)
            _ResultPV = value
        End Set
    End Property

    Public Property CurrentPagePV As Integer
        Get
            CurrentPagePV = _CurrentPagePV
        End Get
        Set(value As Integer)
            _CurrentPagePV = value
        End Set
    End Property
    Public Property PkPaymentVoucher As Int64
        Get
            PkPaymentVoucher = _PkPaymentVoucher
        End Get
        Set(value As Int64)
            _PkPaymentVoucher = value
        End Set
    End Property
    Public Property PICByPV As Int64
        Get
            PICByPV = _PICByPV
        End Get
        Set(value As Int64)
            _PICByPV = value
        End Set
    End Property
    Public Property PICDatePV As DateTime
        Get
            PICDatePV = _PICDatePV
        End Get
        Set(value As DateTime)
            _PICDatePV = value
        End Set
    End Property

    Public Property TypePV As String
        Get
            TypePV = _TypePV
        End Get
        Set(value As String)
            _TypePV = value
        End Set
    End Property

    Public Property DescriptionPV As String
        Get
            DescriptionPV = _DescriptionPV
        End Get
        Set(value As String)
            _DescriptionPV = value
        End Set
    End Property
    Public Property SearchTermPV As String
        Get
            SearchTermPV = _SearchTermPV
        End Get
        Set(value As String)
            _SearchTermPV = value
        End Set
    End Property
    Public Property PagePV As String
        Get
            PagePV = _PagePV
        End Get
        Set(value As String)
            _PagePV = value
        End Set
    End Property


    'Sales Invoice

    Public Property FkSalesInvoiceAR() As Int64
        Get
            FkSalesInvoiceAR = _FkSalesInvoiceAR
        End Get
        Set(ByVal value As Int64)
            _FkSalesInvoiceAR = value
        End Set
    End Property

    Public Property FkPICByEditorSI() As Int64
        Get
            FkPICByEditorSI = _FkPICByEditorSI
        End Get
        Set(ByVal value As Int64)
            _FkPICByEditorSI = value
        End Set
    End Property

    Public Property EditorPositionSI() As Int64
        Get
            EditorPositionSI = _EditorPositionSI
        End Get
        Set(ByVal value As Int64)
            _EditorPositionSI = value
        End Set
    End Property
    Public Property CancelSI() As String
        Get
            CancelSI = _CancelSI
        End Get
        Set(ByVal value As String)
            _CancelSI = value
        End Set
    End Property

    Public Property InvDelDate() As Date
        Get
            InvDelDate = _InvDelDate
        End Get
        Set(ByVal value As Date)
            _InvDelDate = value
        End Set
    End Property
    Public Property InvRecDate() As Date
        Get
            InvRecDate = _InvRecDate
        End Get
        Set(ByVal value As Date)
            _InvRecDate = value
        End Set
    End Property

    Public Property DueDateSI() As Date
        Get
            DueDateSI = _DueDateSI
        End Get
        Set(ByVal value As Date)
            _DueDateSI = value
        End Set
    End Property


    Public Property Sender() As String
        Get
            Sender = _Sender
        End Get
        Set(ByVal value As String)
            _Sender = value
        End Set
    End Property

    Public Property InvRecRef() As String
        Get
            InvRecRef = _InvRecRef
        End Get
        Set(ByVal value As String)
            _InvRecRef = value
        End Set
    End Property

    Public Property CreatedBySI() As String
        Get
            CreatedBySI = _CreatedBySI
        End Get
        Set(ByVal value As String)
            _CreatedBySI = value
        End Set
    End Property
    Public Property LastApprovedBySI() As String
        Get
            LastApprovedBySI = _LastApprovedBySI
        End Get
        Set(ByVal value As String)
            _LastApprovedBySI = value
        End Set
    End Property
    Public Property ApprovalRemarksSI() As String
        Get
            ApprovalRemarksSI = _ApprovalRemarksSI
        End Get
        Set(ByVal value As String)
            _ApprovalRemarksSI = value
        End Set
    End Property
    Public Property ApprovalStatusSI() As String
        Get
            ApprovalStatusSI = _ApprovalStatusSI
        End Get
        Set(ByVal value As String)
            _ApprovalStatusSI = value
        End Set
    End Property
    Public Property LastEditorDateSI() As DateTime
        Get
            LastEditorDateSI = _LastEditorDateSI
        End Get
        Set(ByVal value As DateTime)
            _LastEditorDateSI = value
        End Set
    End Property


    Public Property CustNameSI() As String
        Get
            CustNameSI = _CustNameSI
        End Get
        Set(ByVal value As String)
            _CustNameSI = value
        End Set
    End Property

    Public Property BranchCodeSI() As String
        Get
            BranchCodeSI = _BranchCodeSI
        End Get
        Set(ByVal value As String)
            _BranchCodeSI = value
        End Set
    End Property
    Public Property strSearch1DeliveryNote() As String
        Get
            strSearch1DeliveryNote = _strSearch1DeliveryNote
        End Get
        Set(ByVal value As String)
            _strSearch1DeliveryNote = value
        End Set
    End Property
    Public Property strSearch2DeliveryNote() As String
        Get
            strSearch2DeliveryNote = _strSearch2DeliveryNote
        End Get
        Set(ByVal value As String)
            _strSearch2DeliveryNote = value
        End Set
    End Property
    Public Property SearchTermDeliveryNote() As String
        Get
            SearchTermDeliveryNote = _SearchTermDeliveryNote
        End Get
        Set(ByVal value As String)
            _SearchTermDeliveryNote = value
        End Set
    End Property

    Public Property CurrentPageDeliveryNote() As Integer
        Get
            CurrentPageDeliveryNote = _CurrentPageDeliveryNote
        End Get
        Set(ByVal value As Integer)
            _CurrentPageDeliveryNote = value
        End Set
    End Property

    Public ReadOnly Property ResultDeliveryNote() As Integer
        Get
            ResultDeliveryNote = _ResultDeliveryNote
        End Get
    End Property

    Public Property OrderTermDeliveryNote() As String
        Get
            OrderTermDeliveryNote = _OrderTermDeliveryNote
        End Get
        Set(ByVal value As String)
            _OrderTermDeliveryNote = value
        End Set
    End Property

    Public Property InvCode As String
        Get
            InvCode = _InvCode
        End Get
        Set(value As String)
            _InvCode = value
        End Set
    End Property
    Public Property Invdate As Date
        Get
            Invdate = _InvDate
        End Get
        Set(value As Date)
            _InvDate = value
        End Set
    End Property
    Public Property FkBranchSI As Int64
        Get
            FkBranchSI = _FkBranchSI
        End Get
        Set(value As Int64)
            _FkBranchSI = value
        End Set
    End Property
    Public Property SIType As String
        Get
            SIType = _SIType
        End Get
        Set(value As String)
            _SIType = value
        End Set
    End Property
    Public Property FkCustomerSI As Int64
        Get
            FkCustomerSI = _FkCustomerSI
        End Get
        Set(value As Int64)
            _FkCustomerSI = value
        End Set
    End Property

    Public Property PaymentTermSI As String
        Get
            PaymentTermSI = _PaymentTermSI
        End Get
        Set(value As String)
            _PaymentTermSI = value
        End Set
    End Property


    Public Property TermDaysSI As Integer
        Get
            TermDaysSI = _TermDaysSI
        End Get
        Set(value As Integer)
            _TermDaysSI = value
        End Set
    End Property

    Public Property EmailSI As String
        Get
            EmailSI = _EmailSI
        End Get
        Set(value As String)
            _EmailSI = value
        End Set
    End Property

    Public Property NPWPSI As String
        Get
            NPWPSI = _NPWPSI
        End Get
        Set(value As String)
            _NPWPSI = value
        End Set
    End Property


    Public Property AlamatCustSI As String
        Get
            AlamatCustSI = _AlamatCustSI
        End Get
        Set(value As String)
            _AlamatCustSI = value
        End Set
    End Property


    Public Property DescHeader As String
        Get
            DescHeader = _DescHeader
        End Get
        Set(value As String)
            _DescHeader = value
        End Set
    End Property

    Public Property SubtotalSI As Decimal
        Get
            SubtotalSI = _SubtotalSI
        End Get
        Set(value As Decimal)
            _SubtotalSI = value
        End Set
    End Property

    Public Property DiscountSI As Decimal
        Get
            DiscountSI = _DiscountSI
        End Get
        Set(value As Decimal)
            _DiscountSI = value
        End Set
    End Property

    Public Property DownPayment As Decimal
        Get
            DownPayment = _DownPayment
        End Get
        Set(value As Decimal)
            _DownPayment = value
        End Set
    End Property

    Public Property PPNSI As Decimal
        Get
            PPNSI = _PPNSI
        End Get
        Set(value As Decimal)
            _PPNSI = value
        End Set
    End Property


    Public Property PPNValueSI As Decimal
        Get
            PPNValueSI = _PPNValueSI
        End Get
        Set(value As Decimal)
            _PPNValueSI = value
        End Set
    End Property

    Public Property StampDuty As Decimal
        Get
            StampDuty = _StampDuty
        End Get
        Set(value As Decimal)
            _StampDuty = value
        End Set
    End Property


    Public Property GrandTotalSI As Decimal
        Get
            GrandTotalSI = _GrandTotalSI
        End Get
        Set(value As Decimal)
            _GrandTotalSI = value
        End Set
    End Property


    Public Property dtSIHeader As DataTable
        Get
            dtSIHeader = _dtSIHeader
        End Get
        Set(value As DataTable)
            _dtSIHeader = value
        End Set
    End Property


    Public Property dtSIDetail As DataTable
        Get
            dtSIDetail = _dtSIDetail
        End Get
        Set(value As DataTable)
            _dtSIDetail = value
        End Set
    End Property

    Public Property PICPositionSI As Integer
        Get
            PICPositionSI = _PICPositionSI
        End Get
        Set(value As Integer)
            _PICPositionSI = value
        End Set
    End Property


    Public Property FkDN As Int64
        Get
            FkDN = _FkDN
        End Get
        Set(value As Int64)
            _FkDN = value
        End Set
    End Property
    Public Property strSearch1SI As String
        Get
            strSearch1SI = _strSearch1SI
        End Get
        Set(value As String)
            _strSearch1SI = value
        End Set
    End Property
    Public Property strSearch2SI As String
        Get
            strSearch2SI = _strSearch2SI
        End Get
        Set(value As String)
            _strSearch2SI = value
        End Set
    End Property
    Public Property strSearch3SI As Int64
        Get
            strSearch3SI = _strSearch3SI
        End Get
        Set(value As Int64)
            _strSearch3SI = value
        End Set
    End Property
    Public Property strSearch4SI As Int64
        Get
            strSearch4SI = _strSearch4SI
        End Get
        Set(value As Int64)
            _strSearch4SI = value
        End Set
    End Property
    Public Property strSearch5SI As String
        Get
            strSearch5SI = _strSearch5SI
        End Get
        Set(value As String)
            _strSearch5SI = value
        End Set
    End Property
    Public Property OrderTermSI As String
        Get
            OrderTermSI = _OrderTermSI
        End Get
        Set(value As String)
            _OrderTermSI = value
        End Set
    End Property
    Public Property ResultSI As Integer
        Get
            ResultSI = _ResultSI
        End Get
        Set(value As Integer)
            _ResultSI = value
        End Set
    End Property

    Public Property CurrentPageSI As Integer
        Get
            CurrentPageSI = _CurrentPageSI
        End Get
        Set(value As Integer)
            _CurrentPageSI = value
        End Set
    End Property
    Public Property PkSalesInvoice As Int64
        Get
            PkSalesInvoice = _PkSalesInvoice
        End Get
        Set(value As Int64)
            _PkSalesInvoice = value
        End Set
    End Property
    Public Property PICBySI As Int64
        Get
            PICBySI = _PICBySI
        End Get
        Set(value As Int64)
            _PICBySI = value
        End Set
    End Property
    Public Property PICDateSI As DateTime
        Get
            PICDateSI = _PICDateSI
        End Get
        Set(value As DateTime)
            _PICDateSI = value
        End Set
    End Property

    Public Property TypeSI As String
        Get
            TypeSI = _TypeSI
        End Get
        Set(value As String)
            _TypeSI = value
        End Set
    End Property

    Public Property DescriptionSI As String
        Get
            DescriptionSI = _DescriptionSI
        End Get
        Set(value As String)
            _DescriptionSI = value
        End Set
    End Property
    Public Property SearchTermSI As String
        Get
            SearchTermSI = _SearchTermSI
        End Get
        Set(value As String)
            _SearchTermSI = value
        End Set
    End Property
    Public Property PageSI As String
        Get
            PageSI = _PageSI
        End Get
        Set(value As String)
            _PageSI = value
        End Set
    End Property



    'Fund Transfer'
    Public Property NoteFundTransfer As String
        Get
            NoteFundTransfer = _NoteFundTransfer
        End Get
        Set(ByVal value As String)
            _NoteFundTransfer = value
        End Set
    End Property
    Public Property dtFundTransfer As DataTable
        Get
            dtFundTransfer = _dtFundTransfer
        End Get
        Set(ByVal value As DataTable)
            _dtFundTransfer = value
        End Set
    End Property
    Public Property FkCurrencyFundTransfer As Int64
        Get
            FkCurrencyFundTransfer = _FkCurrencyFundTransfer
        End Get
        Set(ByVal value As Int64)
            _FkCurrencyFundTransfer = value
        End Set
    End Property
    Public Property CurrencyFundTransfer As String
        Get
            CurrencyFundTransfer = _CurrencyFundTransfer
        End Get
        Set(ByVal value As String)
            _CurrencyFundTransfer = value
        End Set
    End Property
    Public Property FkBankFundTransfer As Int64
        Get
            FkBankFundTransfer = _FkBankFundTransfer
        End Get
        Set(ByVal value As Int64)
            _FkBankFundTransfer = value
        End Set
    End Property
    Public Property BankFundTransfer As String
        Get
            BankFundTransfer = _BankFundTransfer
        End Get
        Set(ByVal value As String)
            _BankFundTransfer = value
        End Set
    End Property
    Public Property TotalAmountFundTransfer As Decimal
        Get
            TotalAmountFundTransfer = _TotalAmountFundTransfer
        End Get
        Set(ByVal value As Decimal)
            _TotalAmountFundTransfer = value
        End Set

    End Property
    Public Property PlantFundTransfer As String
        Get
            PlantFundTransfer = _PlantFundTransfer
        End Get
        Set(ByVal value As String)
            _PlantFundTransfer = value
        End Set

    End Property
    Public Property FkPlantFundTransfer As Int64
        Get
            FkPlantFundTransfer = _FkPlantFundTransfer
        End Get
        Set(ByVal value As Int64)
            _FkPlantFundTransfer = value
        End Set
    End Property
    Public Property DocumentNoFundTransfer As String
        Get
            DocumentNoFundTransfer = _DocumentNoFundTransfer
        End Get
        Set(ByVal value As String)
            _DocumentNoFundTransfer = value
        End Set
    End Property
    Public Property PaymentTypeFundTransfer As String
        Get
            PaymentTypeFundTransfer = _PaymentType
        End Get
        Set(ByVal value As String)
            _PaymentType = value
        End Set
    End Property
    Public Property AmountFundTransfer As Decimal
        Get
            AmountFundTransfer = _AmountFundTransfer
        End Get
        Set(ByVal value As Decimal)
            _AmountFundTransfer = value
        End Set
    End Property
    Public Property CreatorByFundTransfer As String
        Get
            CreatorByFundTransfer = _CreatorByFundTransfer
        End Get
        Set(ByVal value As String)
            _CreatorByFundTransfer = value
        End Set

    End Property
    Public Property LastEditorByFundTransfer As String
        Get
            LastEditorByFundTransfer = _LastEditorByFundTransfer
        End Get
        Set(ByVal value As String)
            _LastEditorByFundTransfer = value
        End Set

    End Property
    Public Property CreatorDateFundTransfer As DateTime
        Get
            CreatorDateFundTransfer = _CreatorDateFundTransfer
        End Get
        Set(ByVal value As DateTime)
            _CreatorDateFundTransfer = value
        End Set

    End Property
    Public Property FkPICPositionFundTransfer As Int64
        Get
            FkPICPositionFundTransfer = _FkPICPositionFundTransfer
        End Get
        Set(ByVal value As Int64)
            _FkPICPositionFundTransfer = value
        End Set
    End Property
    Public Property ApprovalPositionFundTransfer As Int64
        Get
            ApprovalPositionFundTransfer = _ApprovalPositionFundTransfer
        End Get
        Set(ByVal value As Int64)
            _ApprovalPositionFundTransfer = value
        End Set
    End Property
    Public Property LastEditorDateFundTransfer As DateTime
        Get
            LastEditorDateFundTransfer = _LastEdiorDateFundTransfer
        End Get
        Set(ByVal value As DateTime)
            _LastEdiorDateFundTransfer = value
        End Set
    End Property
    Public Property Pk_TrFundTransfer As Int64
        Get
            Pk_TrFundTransfer = _PkTrFundTransfer
        End Get
        Set(ByVal value As Int64)
            _PkTrFundTransfer = value
        End Set
    End Property
    Public Property FundTransferCode As String
        Get
            FundTransferCode = _FundTransferCode
        End Get
        Set(ByVal value As String)
            _FundTransferCode = value
        End Set
    End Property
    Public Property FundTransferDate As DateTime
        Get
            FundTransferDate = _FundTransferDate
        End Get
        Set(ByVal value As DateTime)
            _FundTransferDate = value
        End Set
    End Property
    Public Property ApprovalStatusFundTransfer As String
        Get
            ApprovalStatusFundTransfer = _ApprovalStatus_FundTransfer
        End Get
        Set(ByVal value As String)
            _ApprovalStatus_FundTransfer = value
        End Set
    End Property
    Public Property ApprovalLevelFundTransfer As Integer
        Get
            ApprovalLevelFundTransfer = _ApprovalLevel_FundTransfer
        End Get
        Set(ByVal value As Integer)
            _ApprovalLevel_FundTransfer = value
        End Set
    End Property
    Public Property ApproverPositionFundTransfer As Int64
        Get
            ApproverPositionFundTransfer = _ApproverPosition_FundTransfer
        End Get
        Set(ByVal value As Int64)
            _ApproverPosition_FundTransfer = value
        End Set
    End Property
    Public Property AlternatePositionFundTransfer As Int64
        Get
            AlternatePositionFundTransfer = _AlternatePosition_FundTransfer
        End Get
        Set(ByVal value As Int64)
            _AlternatePosition_FundTransfer = value
        End Set
    End Property
    Public Property ApprovalRemarksFundTransfer As String
        Get
            ApprovalRemarksFundTransfer = _ApprovalRemarks_FundTransfer
        End Get
        Set(ByVal value As String)
            _ApprovalRemarks_FundTransfer = value
        End Set
    End Property
    Public Property PICByFundTransfer As Int64
        Get
            PICByFundTransfer = _PICByFundTransfer
        End Get
        Set(ByVal value As Int64)
            _PICByFundTransfer = value
        End Set
    End Property
    Public Property PICPositionFundTransfer As Int64
        Get
            PICPositionFundTransfer = _PICPositionFundTransfer
        End Get
        Set(ByVal value As Int64)
            _PICPositionFundTransfer = value
        End Set
    End Property
    Public Property CreatorPositionFundTransfer As Int64
        Get
            CreatorPositionFundTransfer = _CreatorPositionFundTransfer
        End Get
        Set(ByVal value As Int64)
            _CreatorPositionFundTransfer = value
        End Set
    End Property
    Public Property PICDateFundTransfer As DateTime
        Get
            PICDateFundTransfer = _PICDateFundTransfer
        End Get
        Set(ByVal value As DateTime)
            _PICDateFundTransfer = value
        End Set
    End Property
    Public Property PageFundTransfer As String
        Get
            PageFundTransfer = _PageFundTransfer
        End Get
        Set(ByVal value As String)
            _PageFundTransfer = value
        End Set
    End Property
    Public Property TypeFundTransfer As String
        Get
            TypeFundTransfer = _TypeFundTransfer
        End Get
        Set(ByVal value As String)
            _TypeFundTransfer = value
        End Set
    End Property
    Public Property DescriptionFundTransfer As String
        Get
            DescriptionFundTransfer = _DescriptionFundTransfer
        End Get
        Set(ByVal value As String)
            _DescriptionFundTransfer = value
        End Set
    End Property
    Public Property SearchTermFundTransfer As String
        Get
            SearchTermFundTransfer = _SearchTermFundTransfer
        End Get
        Set(ByVal value As String)
            _SearchTermFundTransfer = value
        End Set
    End Property
    Public Property CurrentPageFundTransfer As Integer
        Get
            CurrentPageFundTransfer = _CurrentPageFundTransfer
        End Get
        Set(ByVal value As Integer)
            _CurrentPageFundTransfer = value
        End Set
    End Property
    Public Property Fk_CreatorUserFundTransfer() As Int64
        Get
            Fk_CreatorUserFundTransfer = _Fk_CreatorUserFundTransfer
        End Get
        Set(ByVal value As Int64)
            _Fk_CreatorUserFundTransfer = value
        End Set
    End Property
    Public ReadOnly Property ResultFundTransferAuto() As String
        Get
            ResultFundTransferAuto = _ResultFundTransferAuto
        End Get
    End Property

    Public ReadOnly Property ResultFundTransfer() As Integer
        Get
            ResultFundTransfer = _ResultFundTransfer
        End Get
    End Property
    Public Property OrderTermFundTransfer As String
        Get
            OrderTermFundTransfer = _OrderTermFundTransfer
        End Get
        Set(ByVal value As String)
            _OrderTermFundTransfer = value
        End Set
    End Property
    Public Property strSearch1FundTransfer As String
        Get
            strSearch1FundTransfer = _strSearch1FundTransfer
        End Get
        Set(ByVal value As String)
            _strSearch1FundTransfer = value
        End Set
    End Property
    Public Property strSearch2FundTransfer As String
        Get
            strSearch2FundTransfer = _strSearch2FundTransfer
        End Get
        Set(ByVal value As String)
            _strSearch2FundTransfer = value
        End Set
    End Property

    Public Property EditorUserFundTransfer As String
        Get
            EditorUserFundTransfer = _EditorUserFundTransfer
        End Get
        Set(ByVal value As String)
            _EditorUserFundTransfer = value
        End Set
    End Property
    Public Property LastEditDateFundTransfer As DateTime
        Get
            LastEditDateFundTransfer = _LastEditDateFundTransfer
        End Get
        Set(ByVal value As DateTime)
            _LastEditDateFundTransfer = value
        End Set
    End Property
    Public Property EditorPositionFundTransfer As Int64
        Get
            EditorPositionFundTransfer = _EditorPositionFundTransfer
        End Get
        Set(ByVal value As Int64)
            _EditorPositionFundTransfer = value
        End Set
    End Property
    'Vendor Received'
    Public Property ChkGR As Boolean
        Get
            ChkGR = _ChkGR
        End Get
        Set(ByVal value As Boolean)
            _ChkGR = value
        End Set
    End Property
    Public Property ChkSjOrFp As Boolean
        Get
            ChkSjOrFp = _ChkSJorFP
        End Get
        Set(ByVal value As Boolean)
            _ChkSJorFP = value
        End Set
    End Property
    Public Property ChkFP As Boolean
        Get
            ChkFP = _ChkFP
        End Get
        Set(ByVal value As Boolean)
            _ChkFP = value
        End Set
    End Property
    Public Property ChkInvoice As Boolean
        Get
            ChkInvoice = _ChkInvoice
        End Get
        Set(ByVal value As Boolean)
            _ChkInvoice = value
        End Set
    End Property
    Public Property ChkPO As Boolean
        Get
            ChkPO = _ChkPO
        End Get
        Set(ByVal value As Boolean)
            _ChkPO = value
        End Set
    End Property
    Public Property ValueCurrencyVR As Decimal
        Get
            ValueCurrencyVR = _ValueCurrencyVR
        End Get
        Set(ByVal value As Decimal)
            _ValueCurrencyVR = value
        End Set
    End Property
    Public Property ValueVR As Decimal
        Get
            ValueVR = _ValueVR
        End Get
        Set(ByVal value As Decimal)
            _ValueVR = value
        End Set
    End Property
    Public Property PriceVR As Decimal
        Get
            PriceVR = _PriceVR
        End Get
        Set(ByVal value As Decimal)
            _PriceVR = value
        End Set
    End Property
    Public Property QtyVR As Integer
        Get
            QtyVR = _QtyVR
        End Get
        Set(ByVal value As Integer)
            _QtyVR = value
        End Set
    End Property
    Public Property CurrencyVendorReceived As String
        Get
            CurrencyVendorReceived = _CurrencyVendorReceived
        End Get
        Set(ByVal value As String)
            _CurrencyVendorReceived = value
        End Set
    End Property
    Public Property FkCurrencyVendorReceived As Int64
        Get
            FkCurrencyVendorReceived = _FkCurrencyVR
        End Get
        Set(ByVal value As Int64)
            _FkCurrencyVR = value
        End Set
    End Property
    Public Property dtInvoiceVR As DataTable
        Get
            dtInvoiceVR = _dtInvoiceVR
        End Get
        Set(ByVal value As DataTable)
            _dtInvoiceVR = value
        End Set
    End Property
    Public Property dtVR As DataTable
        Get
            dtVR = _dtVR
        End Get
        Set(ByVal value As DataTable)
            _dtVR = value
        End Set
    End Property
    Public Property DueDate As Date
        Get
            DueDate = _DueDate
        End Get
        Set(ByVal value As Date)
            _DueDate = value
        End Set
    End Property
    Public Property DescriptionInvoiceVendor As String
        Get
            DescriptionInvoiceVendor = _DescriptionInvoiceVendor
        End Get
        Set(ByVal value As String)
            _DescriptionInvoiceVendor = value
        End Set
    End Property
    Public Property FkPurchaseOrderVendorReceived As Int64
        Get
            FkPurchaseOrderVendorReceived = _FkPurchaseOrderVendorReceived
        End Get
        Set(ByVal value As Int64)
            _FkPurchaseOrderVendorReceived = value
        End Set
    End Property
    Public Property PurchaseOrderVendorReceived As String
        Get
            PurchaseOrderVendorReceived = _PurchaseOrderVendorReceived
        End Get
        Set(ByVal value As String)
            _PurchaseOrderVendorReceived = value
        End Set
    End Property
    Public Property FkGoodReceiptVendorReceived As Int64
        Get
            FkGoodReceiptVendorReceived = _FkGoodReceiptReceived
        End Get
        Set(ByVal value As Int64)
            _FkGoodReceiptReceived = value
        End Set
    End Property
    Public Property GoodReceiptVendorReceived As String
        Get
            GoodReceiptVendorReceived = _GoodReceiptReceived
        End Get
        Set(ByVal value As String)
            _GoodReceiptReceived = value
        End Set
    End Property
    Public Property TotalAmount As Decimal
        Get
            TotalAmount = _TotalAmount
        End Get
        Set(ByVal value As Decimal)
            _TotalAmount = value
        End Set

    End Property
    Public Property PlantVendorReceived As String
        Get
            PlantVendorReceived = _PlantVendorReceived
        End Get
        Set(ByVal value As String)
            _PlantVendorReceived = value
        End Set

    End Property
    Public Property FkSupplierVendorReceived As Int64
        Get
            FkSupplierVendorReceived = _FkSupplierVendorReceived
        End Get
        Set(ByVal value As Int64)
            _FkSupplierVendorReceived = value
        End Set
    End Property
    Public Property SupplierVendorReceived As String
        Get
            SupplierVendorReceived = _SupplierVendorReceived
        End Get
        Set(ByVal value As String)
            _SupplierVendorReceived = value
        End Set

    End Property
    Public Property InvoiceCode As String
        Get
            InvoiceCode = _InvoiceCode
        End Get
        Set(ByVal value As String)
            _InvoiceCode = value
        End Set
    End Property
    Public Property InvoiceDate As Date
        Get
            InvoiceDate = _InvoiceDate
        End Get
        Set(ByVal value As Date)
            _InvoiceDate = value
        End Set
    End Property
    Public Property FakturPajak As String
        Get
            FakturPajak = _FakturPajak
        End Get
        Set(ByVal value As String)
            _FakturPajak = value
        End Set
    End Property
    Public Property TypeReceipt As String
        Get
            TypeReceipt = _TypeReceipt
        End Get
        Set(ByVal value As String)
            _TypeReceipt = value
        End Set
    End Property
    Public Property CreatorByVendorReceived As String
        Get
            CreatorByVendorReceived = _CreatorByVendorReceived
        End Get
        Set(ByVal value As String)
            _CreatorByVendorReceived = value
        End Set

    End Property
    Public Property LastEditorByVendorReceived As String
        Get
            LastEditorByVendorReceived = _LastEditorByVendorReceived
        End Get
        Set(ByVal value As String)
            _LastEditorByVendorReceived = value
        End Set

    End Property
    Public Property CreatorDateVendorReceived As DateTime
        Get
            CreatorDateVendorReceived = _CreatorDateVendorReceived
        End Get
        Set(ByVal value As DateTime)
            _CreatorDateVendorReceived = value
        End Set

    End Property
    Public Property FkPICPositionVendorReceived As Int64
        Get
            FkPICPositionVendorReceived = _FkPICPositionVendorReceived
        End Get
        Set(ByVal value As Int64)
            _FkPICPositionVendorReceived = value
        End Set
    End Property
    Public Property ApprovalPositionVendorReceived As Int64
        Get
            ApprovalPositionVendorReceived = _ApprovalPositionVendorReceived
        End Get
        Set(ByVal value As Int64)
            _ApprovalPositionVendorReceived = value
        End Set
    End Property
    Public Property LastEditorDateVendorReceived As DateTime
        Get
            LastEditorDateVendorReceived = _LastEdiorDateVendorReceived
        End Get
        Set(ByVal value As DateTime)
            _LastEdiorDateVendorReceived = value
        End Set
    End Property
    Public Property FkPlantVendorReceived As Int64
        Get
            FkPlantVendorReceived = _FkPlantVendorReceived
        End Get
        Set(ByVal value As Int64)
            _FkPlantVendorReceived = value
        End Set
    End Property
    Public Property Pk_TrVendorReceived As Int64
        Get
            Pk_TrVendorReceived = _PkTrVendorReceived
        End Get
        Set(ByVal value As Int64)
            _PkTrVendorReceived = value
        End Set
    End Property
    Public Property VendorReceivedCode As String
        Get
            VendorReceivedCode = _VendorReceivedCode
        End Get
        Set(ByVal value As String)
            _VendorReceivedCode = value
        End Set
    End Property
    Public Property PPNVR As Decimal
        Get
            PPNVR = _PPNVR
        End Get
        Set(ByVal value As Decimal)
            _PPNVR = value
        End Set
    End Property
    Public Property PPNValueVR As Decimal
        Get
            PPNValueVR = _PPNValueVR
        End Get
        Set(ByVal value As Decimal)
            _PPNValueVR = value
        End Set
    End Property
    Public Property SubTotalVR As Decimal
        Get
            SubTotalVR = _SubTotalVR
        End Get
        Set(ByVal value As Decimal)
            _SubTotalVR = value
        End Set
    End Property
    Public Property GrandTotalVR As Decimal
        Get
            GrandTotalVR = _GrandTotalVR
        End Get
        Set(ByVal value As Decimal)
            _GrandTotalVR = value
        End Set
    End Property
    Public Property VendorReceivedDate As DateTime
        Get
            VendorReceivedDate = _VendorReceivedDate
        End Get
        Set(ByVal value As DateTime)
            _VendorReceivedDate = value
        End Set
    End Property
    Public Property ApprovalStatusVendorReceived As String
        Get
            ApprovalStatusVendorReceived = _ApprovalStatus_VendorReceived
        End Get
        Set(ByVal value As String)
            _ApprovalStatus_VendorReceived = value
        End Set
    End Property
    Public Property ApprovalLevelVendorReceived As Integer
        Get
            ApprovalLevelVendorReceived = _ApprovalLevel_VendorReceived
        End Get
        Set(ByVal value As Integer)
            _ApprovalLevel_VendorReceived = value
        End Set
    End Property
    Public Property ApproverPositionVendorReceived As Int64
        Get
            ApproverPositionVendorReceived = _ApproverPosition_VendorReceived
        End Get
        Set(ByVal value As Int64)
            _ApproverPosition_VendorReceived = value
        End Set
    End Property
    Public Property AlternatePositionVendorReceived As Int64
        Get
            AlternatePositionVendorReceived = _AlternatePosition_VendorReceived
        End Get
        Set(ByVal value As Int64)
            _AlternatePosition_VendorReceived = value
        End Set
    End Property
    Public Property ApprovalRemarksVendorReceived As String
        Get
            ApprovalRemarksVendorReceived = _ApprovalRemarks_VendorReceived
        End Get
        Set(ByVal value As String)
            _ApprovalRemarks_VendorReceived = value
        End Set
    End Property
    Public Property PICByVendorReceived As Int64
        Get
            PICByVendorReceived = _PICByVendorReceived
        End Get
        Set(ByVal value As Int64)
            _PICByVendorReceived = value
        End Set
    End Property
    Public Property PICPositionVendorReceived As Int64
        Get
            PICPositionVendorReceived = _PICPositionVendorReceived
        End Get
        Set(ByVal value As Int64)
            _PICPositionVendorReceived = value
        End Set
    End Property
    Public Property CreatorPositionVendorReceived As Int64
        Get
            CreatorPositionVendorReceived = _CreatorPositionVendorReceived
        End Get
        Set(ByVal value As Int64)
            _CreatorPositionVendorReceived = value
        End Set
    End Property
    Public Property PICDateVendorReceived As DateTime
        Get
            PICDateVendorReceived = _PICDateVendorReceived
        End Get
        Set(ByVal value As DateTime)
            _PICDateVendorReceived = value
        End Set
    End Property
    Public Property PageVendorReceived As String
        Get
            PageVendorReceived = _PageVendorReceived
        End Get
        Set(ByVal value As String)
            _PageVendorReceived = value
        End Set
    End Property
    Public Property TypeVendorReceived As String
        Get
            TypeVendorReceived = _TypeVendorReceived
        End Get
        Set(ByVal value As String)
            _TypeVendorReceived = value
        End Set
    End Property
    Public Property DescriptionVendorReceived As String
        Get
            DescriptionVendorReceived = _DescriptionVendorReceived
        End Get
        Set(ByVal value As String)
            _DescriptionVendorReceived = value
        End Set
    End Property
    Public Property SearchTermVendorReceived As String
        Get
            SearchTermVendorReceived = _SearchTermVendorReceived
        End Get
        Set(ByVal value As String)
            _SearchTermVendorReceived = value
        End Set
    End Property
    Public Property CurrentPageVendorReceived As Integer
        Get
            CurrentPageVendorReceived = _CurrentPageVendorReceived
        End Get
        Set(ByVal value As Integer)
            _CurrentPageVendorReceived = value
        End Set
    End Property
    Public Property Fk_CreatorUserVendorReceived() As Int64
        Get
            Fk_CreatorUserVendorReceived = _Fk_CreatorUserVendorReceived
        End Get
        Set(ByVal value As Int64)
            _Fk_CreatorUserVendorReceived = value
        End Set
    End Property
    Public ReadOnly Property ResultVendorReceivedAuto() As String
        Get
            ResultVendorReceivedAuto = _ResultVendorReceivedAuto
        End Get
    End Property

    Public ReadOnly Property ResultVendorReceived() As Integer
        Get
            ResultVendorReceived = _ResultVendorReceived
        End Get
    End Property
    Public Property OrderTermVendorReceived As String
        Get
            OrderTermVendorReceived = _OrderTermVendorReceived
        End Get
        Set(ByVal value As String)
            _OrderTermVendorReceived = value
        End Set
    End Property
    Public Property strSearch1VendorReceived As String
        Get
            strSearch1VendorReceived = _strSearch1VendorReceived
        End Get
        Set(ByVal value As String)
            _strSearch1VendorReceived = value
        End Set
    End Property
    Public Property strSearch2VendorReceived As String
        Get
            strSearch2VendorReceived = _strSearch2VendorReceived
        End Get
        Set(ByVal value As String)
            _strSearch2VendorReceived = value
        End Set
    End Property
    Public Property strSearch3VendorReceived As Int64
        Get
            strSearch3VendorReceived = _strSearch3VendorReceived
        End Get
        Set(ByVal value As Int64)
            _strSearch3VendorReceived = value
        End Set
    End Property

    Public Property strSearch4VendorReceived As String
        Get
            strSearch4VendorReceived = _strSearch4VendorReceived
        End Get
        Set(ByVal value As String)
            _strSearch4VendorReceived = value
        End Set
    End Property

    Public Property Fk_EditorUserVendorReceived() As Int64
        Get
            Fk_EditorUserVendorReceived = _Fk_EditorUserVendorReceived
        End Get
        Set(ByVal value As Int64)
            _Fk_EditorUserVendorReceived = value
        End Set
    End Property

    Public Property EditorUserVendorReceived As String
        Get
            EditorUserVendorReceived = _EditorUserVendorReceived
        End Get
        Set(ByVal value As String)
            _EditorUserVendorReceived = value
        End Set
    End Property
    Public Property LastEditDateVendorReceived As DateTime
        Get
            LastEditDateVendorReceived = _LastEditDateVendorReceived
        End Get
        Set(ByVal value As DateTime)
            _LastEditDateVendorReceived = value
        End Set
    End Property
    Public Property EditorPositionVendorReceived As Int64
        Get
            EditorPositionVendorReceived = _EditorPositionVendorReceived
        End Get
        Set(ByVal value As Int64)
            _EditorPositionVendorReceived = value
        End Set
    End Property
    'Closing / Unclosing
    Public Property ResultUnclosing As Integer
        Get
            ResultUnclosing = _ResultUnclosing
        End Get
        Set(value As Integer)
            _ResultUnclosing = value
        End Set
    End Property

    Public Property ResultClosing As Integer
        Get
            ResultClosing = _ResultClosing
        End Get
        Set(value As Integer)
            _ResultClosing = value
        End Set
    End Property

    Public Property Period As String
        Get
            Period = _Period
        End Get
        Set(value As String)
            _Period = value
        End Set
    End Property

    'Posting / Unposting
    Public Property dtJournal As DataTable
        Get
            dtJournal = _dtJournal
        End Get
        Set(ByVal value As DataTable)
            _dtJournal = value
        End Set
    End Property

    Public Property CreatedByPost As String
        Get
            CreatedByPost = _CreatedByPost
        End Get
        Set(value As String)
            _CreatedByPost = value
        End Set
    End Property

    Public Property createdDatePost As String
        Get
            createdDatePost = _CreatedDtPost
        End Get
        Set(value As String)
            _CreatedDtPost = value
        End Set
    End Property

    Public Property RefNo As String
        Get
            RefNo = _RefNo
        End Get
        Set(value As String)
            _RefNo = value
        End Set
    End Property

    Public Property Modules As String
        Get
            Modules = _Modules
        End Get
        Set(value As String)
            _Modules = value
        End Set
    End Property

    Public Property StartDate As String
        Get
            StartDate = _StartDate
        End Get
        Set(value As String)
            _StartDate = value
        End Set
    End Property

    Public Property EndDate As String
        Get
            EndDate = _EndDate
        End Get
        Set(value As String)
            _EndDate = value
        End Set
    End Property

    Public Property TransNo As String
        Get
            TransNo = _TransNo
        End Get
        Set(value As String)
            _TransNo = value
        End Set
    End Property

    Public Property StatusPost As String
        Get
            StatusPost = _StatusPost
        End Get
        Set(value As String)
            _StatusPost = value
        End Set
    End Property
    Public Property CurrentPagePostUnPost As String
        Get
            CurrentPagePostUnPost = _CurrentPagePostUnPost

        End Get
        Set(value As String)
            _CurrentPagePostUnPost = value
        End Set
    End Property
    Public Property OrderTermPostUnPost As String
        Get
            OrderTermPostUnPost = _OrderTermPostUnPost
        End Get
        Set(value As String)
            _OrderTermPostUnPost = value
        End Set
    End Property

    Public Property SearchTermPostUnPost As String
        Get
            SearchTermPostUnPost = _SearchTermPostUnPost
        End Get
        Set(value As String)
            _SearchTermPostUnPost = value
        End Set
    End Property

    Public Property strSearch1PostUnPost As String
        Get
            strSearch1PostUnPost = _strSearch1PostUnPost
        End Get
        Set(value As String)
            _strSearch1PostUnPost = value
        End Set
    End Property

    Public Property strSearch2PostUnPost As String
        Get
            strSearch2PostUnPost = _strSearch2PostUnPost
        End Get
        Set(value As String)
            _strSearch2PostUnPost = value
        End Set
    End Property

    Public Property strSearch3PostUnPost As String
        Get
            strSearch3PostUnPost = _strSearch3PostUnPost
        End Get
        Set(value As String)
            _strSearch3PostUnPost = value
        End Set
    End Property

    Public Property strSearch4PostUnPost As String
        Get
            strSearch4PostUnPost = _strSearch4PostUnPost
        End Get
        Set(value As String)
            _strSearch4PostUnPost = value
        End Set
    End Property

    Public Property strSearch5PostUnPost As String
        Get
            strSearch5PostUnPost = _strSearch5PostUnPost
        End Get
        Set(value As String)
            _strSearch5PostUnPost = value
        End Set
    End Property

    'JournalPosted
    Public Property CurrentPageJournalPosted As String
        Get
            CurrentPageJournalPosted = _CurrentPageJournalPosted
        End Get
        Set(value As String)
            _CurrentPagePostUnPost = value
        End Set
    End Property
    Public Property OrderTermJournalPosted As String
        Get
            OrderTermJournalPosted = _OrderTermPostUnPost
        End Get
        Set(value As String)
            _OrderTermPostUnPost = value
        End Set
    End Property

    Public Property Search1JournalPosted As String
        Get
            Search1JournalPosted = _strSearch1JournalPosted
        End Get
        Set(value As String)
            _strSearch1JournalPosted = value
        End Set
    End Property
    Public Property Search2JournalPosted As String
        Get
            Search2JournalPosted = _strSearch2JournalPosted
        End Get
        Set(value As String)
            _strSearch2JournalPosted = value
        End Set
    End Property

    Public Property Search3JournalPosted As String
        Get
            Search3JournalPosted = _strSearch3JournalPosted
        End Get
        Set(value As String)
            _strSearch3JournalPosted = value
        End Set
    End Property

    Public Property Search4JournalPosted As String
        Get
            Search4JournalPosted = _strSearch4JournalPosted
        End Get
        Set(value As String)
            _strSearch4JournalPosted = value
        End Set
    End Property

    'Manual Journal
    Public Property PlantName As String
        Get
            PlantName = _PlantName
        End Get
        Set(value As String)
            _PlantName = value
        End Set
    End Property

    Public Property OrderTermManualJurnal As String
        Get
            OrderTermManualJurnal = _OrderTermManualJurnal
        End Get
        Set(value As String)
            _OrderTermManualJurnal = value
        End Set
    End Property

    Public Property CurrentPageManualJurnal As Integer
        Get
            CurrentPageManualJurnal = _CurrentPageManualJurnal
        End Get
        Set(value As Integer)
            _CurrentPageManualJurnal = value
        End Set
    End Property

    Public Property SearchTermManualJurnal As String
        Get
            SearchTermManualJurnal = _SearchTermManualJurnal
        End Get
        Set(value As String)
            _SearchTermManualJurnal = value
        End Set
    End Property

    Public Property strSearch1ManualJurnal As String
        Get
            strSearch1ManualJurnal = _strSearch1ManualJurnal
        End Get
        Set(value As String)
            _strSearch1ManualJurnal = value
        End Set
    End Property

    Public Property strSearch2ManualJurnal As String
        Get
            strSearch2ManualJurnal = _strSearch2ManualJurnal
        End Get
        Set(value As String)
            _strSearch2ManualJurnal = value
        End Set
    End Property

    Public Property strSearch3ManualJurnal As String
        Get
            strSearch3ManualJurnal = _strSearch3ManualJurnal
        End Get
        Set(value As String)
            _strSearch3ManualJurnal = value
        End Set
    End Property

    Public Property strSearch4ManualJurnal As String
        Get
            strSearch4ManualJurnal = _strSearch4ManualJurnal
        End Get
        Set(value As String)
            _strSearch4ManualJurnal = value
        End Set
    End Property
    Public Property ManualJurnalCode As String
        Get
            ManualJurnalCode = _ManualJurnalCode
        End Get
        Set(value As String)
            _ManualJurnalCode = value
        End Set
    End Property

    Public Property ManualJurnalDate As Date
        Get
            ManualJurnalDate = _ManualJurnaldate
        End Get
        Set(value As Date)
            _ManualJurnaldate = value
        End Set
    End Property

    Public Property FkPlant As Int64
        Get
            FkPlant = _FkPlant
        End Get
        Set(value As Int64)
            _FkPlant = value
        End Set
    End Property

    Public Property DescJurnal As String
        Get
            DescJurnal = _DescJurnal
        End Get
        Set(value As String)
            _DescJurnal = value
        End Set
    End Property

    Public Property PICDateJurnal As DateTime
        Get
            PICDateJurnal = _PICDateJurnal
        End Get
        Set(value As DateTime)
            _PICDateJurnal = value
        End Set
    End Property

    Public Property PICJurnal As Int64
        Get
            PICJurnal = _PICJurnal
        End Get
        Set(value As Int64)
            _PICJurnal = value
        End Set
    End Property

    Public Property dtCOA() As DataTable
        Get
            dtCOA = _dtCOA
        End Get
        Set(ByVal value As DataTable)
            _dtCOA = value
        End Set
    End Property

    Public Property PkManualJurnal As Int64
        Get
            PkManualJurnal = _PkManualJurnal
        End Get
        Set(value As Int64)
            _PkManualJurnal = value
        End Set
    End Property

    Public Property dtDetailCurrency As DataTable
        Get
            dtDetailCurrency = _dtDetailCurrency
        End Get
        Set(ByVal value As DataTable)
            _dtDetailCurrency = value
        End Set
    End Property

    Public Property PageCurrency As String
        Get
            PageCurrency = _PageCurrency
        End Get
        Set(ByVal value As String)
            _PageCurrency = value
        End Set
    End Property

    Public Property CurrencyCode() As String
        Get
            CurrencyCode = _CurrencyCode
        End Get
        Set(ByVal value As String)
            _CurrencyCode = value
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

    Public Property PICByCurrency() As Int64
        Get
            PICByCurrency = _PICByCurrency
        End Get
        Set(ByVal value As Int64)
            _PICByCurrency = value
        End Set
    End Property

    Public Property DescriptionCurrency() As String
        Get
            DescriptionCurrency = _DescriptionCurrency
        End Get
        Set(ByVal value As String)
            _DescriptionCurrency = value
        End Set
    End Property

    Public Property PICDateCurrency() As DateTime
        Get
            PICDateCurrency = _PICDateCurrency
        End Get
        Set(ByVal value As DateTime)
            _PICDateCurrency = value
        End Set
    End Property

    Public Property strSearch1Currency() As String
        Get
            strSearch1Currency = _strSearch1Currency
        End Get
        Set(ByVal value As String)
            _strSearch1Currency = value
        End Set
    End Property

    Public Property TypeCurrency As String
        Get
            TypeCurrency = _TypeCurrency
        End Get
        Set(ByVal value As String)
            _TypeCurrency = value
        End Set
    End Property

    Public Property strSearch2Currency() As String
        Get
            strSearch2Currency = _strSearch2Currency
        End Get
        Set(ByVal value As String)
            _strSearch2Currency = value
        End Set
    End Property

    Public Property SearchTermCurrency() As String
        Get
            SearchTermCurrency = _SearchTermCurrency
        End Get
        Set(ByVal value As String)
            _SearchTermCurrency = value
        End Set
    End Property

    Public Property CurrentPageCurrency() As Integer
        Get
            CurrentPageCurrency = _CurrentPageCurrency
        End Get
        Set(ByVal value As Integer)
            _CurrentPageCurrency = value
        End Set
    End Property

    Public ReadOnly Property ResultCurrency() As Integer
        Get
            ResultCurrency = _ResultCurrency
        End Get
    End Property

    Public Property OrderTermCurrency() As String
        Get
            OrderTermCurrency = _OrderTermCurrency
        End Get
        Set(ByVal value As String)
            _OrderTermCurrency = value
        End Set
    End Property
    Public Property PkCurrency_MsCurrency() As Int64
        Get
            PkCurrency_MsCurrency = _PkCurrency_MsCurrency
        End Get
        Set(ByVal value As Int64)
            _PkCurrency_MsCurrency = value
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

    Public Property PKMsBank As Integer
        Get
            PKMsBank = _PkMsBank
        End Get
        Set(ByVal value As Integer)
            _PkMsBank = value
        End Set
    End Property

    Public Property BankCode() As String
        Get
            BankCode = _BankCode
        End Get
        Set(ByVal value As String)
            _BankCode = value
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
    Public Property FkCOABank() As Int64
        Get
            FkCOABank = _FkCOABank
        End Get
        Set(ByVal value As Int64)
            _FkCOABank = value
        End Set
    End Property
    Public Property COACodeBank() As String
        Get
            COACodeBank = _COACodeBank
        End Get
        Set(ByVal value As String)
            _COACodeBank = value
        End Set
    End Property
    Public Property COANameBank() As String
        Get
            COANameBank = _COANameBank
        End Get
        Set(ByVal value As String)
            _COANameBank = value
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

    'Transaction Type'
    Public Property PageTransType As String
        Get
            PageTransType = _PageTransType
        End Get
        Set(ByVal value As String)
            _PageTransType = value
        End Set
    End Property
    Public Property dtDetail As DataTable
        Get
            dtDetail = _dtDetail
        End Get
        Set(ByVal value As DataTable)
            _dtDetail = value
        End Set
    End Property
    Public Property dtTransTypeDetail As DataTable
        Get
            dtTransTypeDetail = _dtTransTypeDetail
        End Get
        Set(ByVal value As DataTable)
            _dtTransTypeDetail = value
        End Set
    End Property

    Public Property TransactionTypeCode() As String
        Get
            TransactionTypeCode = _TransactionTypeCode
        End Get
        Set(ByVal value As String)
            _TransactionTypeCode = value
        End Set
    End Property
    Public Property Transaction() As String
        Get
            Transaction = _Transaction
        End Get
        Set(ByVal value As String)
            _Transaction = value
        End Set
    End Property

    Public Property TransactionTypeName() As String
        Get
            TransactionTypeName = _TransactionTypeName
        End Get
        Set(ByVal value As String)
            _TransactionTypeName = value
        End Set
    End Property

    Public Property PICByTransType() As Int64
        Get
            PICByTransType = _PICByTransType
        End Get
        Set(ByVal value As Int64)
            _PICByTransType = value
        End Set
    End Property

    Public Property TransTypeGroup() As String
        Get
            TransTypeGroup = _TransactionGroup
        End Get
        Set(ByVal value As String)
            _TransactionGroup = value
        End Set
    End Property

    Public Property PICDateTransType() As DateTime
        Get
            PICDateTransType = _PICDateTransType
        End Get
        Set(ByVal value As DateTime)
            _PICDateTransType = value
        End Set
    End Property

    Public Property strSearch1TransType() As String
        Get
            strSearch1TransType = _strSearch1TransType
        End Get
        Set(ByVal value As String)
            _strSearch1TransType = value
        End Set
    End Property

    Public Property TypeTransType As String
        Get
            TypeTransType = _TypeTransType
        End Get
        Set(ByVal value As String)
            _TypeTransType = value
        End Set
    End Property

    Public Property strSearch2TransType() As String
        Get
            strSearch2TransType = _strSearch2TransType
        End Get
        Set(ByVal value As String)
            _strSearch2TransType = value
        End Set
    End Property

    Public Property SearchTermTransType() As String
        Get
            SearchTermTransType = _SearchTermTransType
        End Get
        Set(ByVal value As String)
            _SearchTermTransType = value
        End Set
    End Property

    Public Property CurrentPageTransType() As Integer
        Get
            CurrentPageTransType = _CurrentPageTransType
        End Get
        Set(ByVal value As Integer)
            _CurrentPageTransType = value
        End Set
    End Property

    Public ReadOnly Property ResultTransType() As Integer
        Get
            ResultTransType = _ResultTransType
        End Get
    End Property

    Public Property OrderTermTransType() As String
        Get
            OrderTermTransType = _OrderTermTransType
        End Get
        Set(ByVal value As String)
            _OrderTermTransType = value
        End Set
    End Property
    Public Property Pk_MsTransactionType() As Int64
        Get
            Pk_MsTransactionType = _Pk_MsTransactionType
        End Get
        Set(ByVal value As Int64)
            _Pk_MsTransactionType = value
        End Set
    End Property
    Public Property DescriptionTransType() As String
        Get
            DescriptionTransType = _DescriptionTransType
        End Get
        Set(ByVal value As String)
            _DescriptionTransType = value
        End Set
    End Property
    Public Property FkCoa As Int64
        Get
            FkCoa = _FkCoa
        End Get
        Set(ByVal value As Int64)
            _FkCoa = value
        End Set
    End Property
    Public Property FkCoaChild As Int64
        Get
            FkCoaChild = _FkCoaChild
        End Get
        Set(ByVal value As Int64)
            _FkCoaChild = value
        End Set
    End Property
    Public Property FkTransType As Int64
        Get
            FkTransType = _FkTransType
        End Get
        Set(ByVal value As Int64)
            _FkTransType = value
        End Set
    End Property
    'COA'
    Public Property Parent As String
        Get
            Parent = _parent
        End Get
        Set(ByVal value As String)
            _parent = value
        End Set
    End Property

    Public Property FkParent As Int64
        Get
            FkParent = _Fkparent
        End Get
        Set(ByVal value As Int64)
            _Fkparent = value
        End Set
    End Property

    Public Property pkCOAGrup As Int64
        Get
            pkCOAGrup = _pkCOAGrup
        End Get
        Set(ByVal value As Int64)
            _pkCOAGrup = value
        End Set
    End Property


    Public Property PageCOA As String
        Get
            PageCOA = _PageCOA
        End Get
        Set(ByVal value As String)
            _PageCOA = value
        End Set
    End Property

    Public Property COACode() As String
        Get
            COACode = _COACode
        End Get
        Set(ByVal value As String)
            _COACode = value
        End Set
    End Property

    Public Property COAName() As String
        Get
            COAName = _COAName
        End Get
        Set(ByVal value As String)
            _COAName = value
        End Set
    End Property

    Public Property PICByCOA() As Int64
        Get
            PICByCOA = _PICByCOA
        End Get
        Set(ByVal value As Int64)
            _PICByCOA = value
        End Set
    End Property

    Public Property COAGroup() As String
        Get
            COAGroup = _GroupCOA
        End Get
        Set(ByVal value As String)
            _GroupCOA = value
        End Set
    End Property

    Public Property PICDateCOA() As DateTime
        Get
            PICDateCOA = _PICDateCOA
        End Get
        Set(ByVal value As DateTime)
            _PICDateCOA = value
        End Set
    End Property

    Public Property strSearch1COA() As String
        Get
            strSearch1COA = _strSearch1COA
        End Get
        Set(ByVal value As String)
            _strSearch1COA = value
        End Set
    End Property

    Public Property TypeCOA As String
        Get
            TypeCOA = _TypeCOA
        End Get
        Set(ByVal value As String)
            _TypeCOA = value
        End Set
    End Property

    Public Property strSearch2COA() As String
        Get
            strSearch2COA = _strSearch2COA
        End Get
        Set(ByVal value As String)
            _strSearch2COA = value
        End Set
    End Property
    Public Property strSearch3COA() As String
        Get
            strSearch3COA = _strSearch3COA
        End Get
        Set(ByVal value As String)
            _strSearch3COA = value
        End Set
    End Property

    Public Property SearchTermCOA() As String
        Get
            SearchTermCOA = _SearchTermCOA
        End Get
        Set(ByVal value As String)
            _SearchTermCOA = value
        End Set
    End Property

    Public Property CurrentPageCOA() As Integer
        Get
            CurrentPageCOA = _CurrentPageCOA
        End Get
        Set(ByVal value As Integer)
            _CurrentPageCOA = value
        End Set
    End Property

    Public ReadOnly Property ResultCOA() As Integer
        Get
            ResultCOA = _ResultCOA
        End Get
    End Property

    Public Property OrderTermCOA() As String
        Get
            OrderTermCOA = _OrderTermCOA
        End Get
        Set(ByVal value As String)
            _OrderTermCOA = value
        End Set
    End Property
    Public Property Pk_MsCOA() As Int64
        Get
            Pk_MsCOA = _Pk_MsCOA
        End Get
        Set(ByVal value As Int64)
            _Pk_MsCOA = value
        End Set
    End Property
    Public Property Fk_MsCOA() As Int64
        Get
            Fk_MsCOA = _Fk_MsCOA
        End Get
        Set(ByVal value As Int64)
            _Fk_MsCOA = value
        End Set
    End Property

    Public Property fk_MsCoaGrup() As Int64
        Get
            fk_MsCoaGrup = _fk_MsCoaGrup
        End Get
        Set(ByVal value As Int64)
            _fk_MsCoaGrup = value
        End Set
    End Property
    Public Property PositionCOA() As String
        Get
            PositionCOA = _PositionCOA
        End Get
        Set(ByVal value As String)
            _PositionCOA = value
        End Set
    End Property
    Public Property BranchCOA() As String
        Get
            BranchCOA = _BranchCOA
        End Get
        Set(ByVal value As String)
            _BranchCOA = value
        End Set
    End Property
    Public Property CurrencyCOA As String
        Get
            CurrencyCOA = _CurrencyCOA
        End Get
        Set(ByVal value As String)
            _CurrencyCOA = value
        End Set
    End Property
    Public Property GrupChild() As Boolean
        Get
            GrupChild = _GrupChild
        End Get
        Set(ByVal value As Boolean)
            _GrupChild = value
        End Set
    End Property
    Public Property COAType() As String
        Get
            COAType = _COAType
        End Get
        Set(ByVal value As String)
            _COAType = value
        End Set
    End Property
    Public Property COAType1() As Integer
        Get
            COAType1 = _COAType1
        End Get
        Set(ByVal value As Integer)
            _COAType1 = value
        End Set
    End Property
    Public Property COALevel() As Integer
        Get
            COALevel = _LevelCOA
        End Get
        Set(ByVal value As Integer)
            _LevelCOA = value
        End Set
    End Property
    Public Property COAReport() As String
        Get
            COAReport = _ReportCOA
        End Get
        Set(ByVal value As String)
            _ReportCOA = value
        End Set
    End Property
    Public Property COAReport1() As Integer
        Get
            COAReport1 = _ReportCOA1
        End Get
        Set(ByVal value As Integer)
            _ReportCOA1 = value
        End Set
    End Property
    Public Property DescriptionCOA() As String
        Get
            DescriptionCOA = _DescriptionCOA
        End Get
        Set(ByVal value As String)
            _DescriptionCOA = value
        End Set
    End Property
    Public Property dtDetailCoa() As DataTable
        Get
            dtDetailCoa = _dtDetailCOA
        End Get
        Set(ByVal value As DataTable)
            _dtDetailCOA = value
        End Set
    End Property
    Public Property dtGrup() As DataTable
        Get
            dtGrup = _dtGrup
        End Get
        Set(ByVal value As DataTable)
            _dtGrup = value
        End Set
    End Property
    Public Property dtGrupChild() As DataTable
        Get
            dtGrupChild = _dtGrupChild
        End Get
        Set(ByVal value As DataTable)
            _dtGrupChild = value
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
    Public Property FkBranch() As Int64
        Get
            FkBranch = _FkBranch
        End Get
        Set(ByVal value As Int64)
            _FkBranch = value
        End Set
    End Property
    Public Property FkSubBranch() As String
        Get
            FkSubBranch = _FkSubBranch
        End Get
        Set(ByVal value As String)
            _FkSubBranch = value
        End Set
    End Property
    Public Property COAGrup() As String
        Get
            COAGrup = _COAGrup
        End Get
        Set(ByVal value As String)
            _COAGrup = value
        End Set
    End Property

    'Department'
    Public Property PkDepartment() As Int64
        Get
            PkDepartment = _PkDepartment
        End Get
        Set(ByVal value As Int64)
            _PkDepartment = value
        End Set
    End Property

    Public Property DepartmentCode() As String
        Get
            DepartmentCode = _DepartmentCode
        End Get
        Set(ByVal value As String)
            _DepartmentCode = value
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

    Public Property Division As String
        Get
            Division = _Division
        End Get
        Set(ByVal value As String)
            _Division = value
        End Set
    End Property
    Public Property DescriptionDepartment() As String
        Get
            DescriptionDepartment = _DescriptionDepartment
        End Get
        Set(ByVal value As String)
            _DescriptionDepartment = value
        End Set
    End Property

    Public Property FkCoaDepartment() As Int64
        Get
            FkCoaDepartment = _FKCOADepartment
        End Get
        Set(ByVal value As Int64)
            _FKCOADepartment = value
        End Set
    End Property
    Public Property COADepartment() As String
        Get
            COADepartment = _COADepartment
        End Get
        Set(ByVal value As String)
            _COADepartment = value
        End Set
    End Property
    Public Property TypeDepartment() As String
        Get
            TypeDepartment = _TypeDepartment
        End Get
        Set(ByVal value As String)
            _TypeDepartment = value
        End Set
    End Property
    Public Property PageDepartment() As String
        Get
            PageDepartment = _PageDepartment
        End Get
        Set(ByVal value As String)
            _PageDepartment = value
        End Set
    End Property

    Public Property PICByDepartment() As Int64
        Get
            PICByDepartment = _PICByDepartment
        End Get
        Set(ByVal value As Int64)
            _PICByDepartment = value
        End Set
    End Property

    Public Property PICDateDepartment() As DateTime
        Get
            PICDateDepartment = _PICDateDepartment
        End Get
        Set(ByVal value As DateTime)
            _PICDateDepartment = value
        End Set
    End Property

    Public Property strSearch1Department() As String
        Get
            strSearch1Department = _strSearch1Department
        End Get
        Set(ByVal value As String)
            _strSearch1Department = value
        End Set
    End Property

    Public Property strSearch2Department() As String
        Get
            strSearch2Department = _strSearch2Department
        End Get
        Set(ByVal value As String)
            _strSearch2Department = value
        End Set
    End Property

    Public Property SearchTermDepartment() As String
        Get
            SearchTermDepartment = _SearchTermDepartment
        End Get
        Set(ByVal value As String)
            _SearchTermDepartment = value
        End Set
    End Property

    Public Property CurrentPageDepartment() As Integer
        Get
            CurrentPageDepartment = _CurrentPageDepartment
        End Get
        Set(ByVal value As Integer)
            _CurrentPageDepartment = value
        End Set
    End Property

    Public ReadOnly Property ResultDepartment() As Integer
        Get
            ResultDepartment = _ResultDepartment
        End Get
    End Property

    Public Property OrderTermDepartment() As String
        Get
            OrderTermDepartment = _OrderTermDepartment
        End Get
        Set(ByVal value As String)
            _OrderTermDepartment = value
        End Set
    End Property

    'Process Cost'

    Public Property Pk_MsProcessCost() As Int64
        Get
            Pk_MsProcessCost = _Pk_MsProcessCost
        End Get
        Set(ByVal value As Int64)
            _Pk_MsProcessCost = value
        End Set
    End Property
    Public Property ProcessCostCode() As String
        Get
            ProcessCostCode = _ProcessCostCode
        End Get
        Set(ByVal value As String)
            _ProcessCostCode = value
        End Set
    End Property
    Public Property ProcessCostName() As String
        Get
            ProcessCostName = _ProcessCostName
        End Get
        Set(ByVal value As String)
            _ProcessCostName = value
        End Set
    End Property
    Public Property ProcessCostValue() As Decimal
        Get
            ProcessCostValue = _ProcessCostValue
        End Get
        Set(ByVal value As Decimal)
            _ProcessCostValue = value
        End Set
    End Property
    Public Property ProcessCostDateStart() As Date
        Get
            ProcessCostDateStart = _ProcessCostDateStart
        End Get
        Set(ByVal value As Date)
            _ProcessCostDateStart = value
        End Set
    End Property
    Public Property ProcessCostDateEnd() As Date
        Get
            ProcessCostDateEnd = _ProcessCostDateEnd
        End Get
        Set(ByVal value As Date)
            _ProcessCostDateEnd = value
        End Set
    End Property
    Public Property DescriptionProcessCost() As String
        Get
            DescriptionProcessCost = _DescriptionProcessCost
        End Get
        Set(ByVal value As String)
            _DescriptionProcessCost = value
        End Set
    End Property
    Public Property PICByProcessCost() As Int64
        Get
            PICByProcessCost = _PICByProcessCost
        End Get
        Set(ByVal value As Int64)
            _PICByProcessCost = value
        End Set
    End Property
    Public Property PICDateProcessCost() As DateTime
        Get
            PICDateProcessCost = _PICDateProcessCost
        End Get
        Set(ByVal value As DateTime)
            _PICDateProcessCost = value
        End Set
    End Property

    Public Property strSearch1ProcessCost() As String
        Get
            strSearch1ProcessCost = _strSearch1ProcessCost
        End Get
        Set(ByVal value As String)
            _strSearch1ProcessCost = value
        End Set
    End Property

    Public Property TypeProcessCost As String
        Get
            TypeProcessCost = _TypeProcessCost
        End Get
        Set(ByVal value As String)
            _TypeProcessCost = value
        End Set
    End Property
    Public Property PageProcessCost As String
        Get
            PageProcessCost = _PageProcessCost
        End Get
        Set(ByVal value As String)
            _PageProcessCost = value
        End Set
    End Property

    Public Property strSearch2ProcessCost() As String
        Get
            strSearch2ProcessCost = _strSearch2ProcessCost
        End Get
        Set(ByVal value As String)
            _strSearch2ProcessCost = value
        End Set
    End Property

    Public Property SearchTermProcessCost() As String
        Get
            SearchTermProcessCost = _SearchTermProcessCost
        End Get
        Set(ByVal value As String)
            _SearchTermProcessCost = value
        End Set
    End Property

    Public Property CurrentPageProcessCost() As Integer
        Get
            CurrentPageProcessCost = _CurrentPageProcessCost
        End Get
        Set(ByVal value As Integer)
            _CurrentPageProcessCost = value
        End Set
    End Property

    Public ReadOnly Property ResultProcessCost() As Integer
        Get
            ResultProcessCost = _ResultProcessCost
        End Get
    End Property
    Public Property OrderTermProcessCost() As String
        Get
            OrderTermProcessCost = _OrderTermProcessCost
        End Get
        Set(ByVal value As String)
            _OrderTermProcessCost = value
        End Set
    End Property

    'Process Cost Accounting'

    Public Property Pk_MsProcessCostAcc() As Int64
        Get
            Pk_MsProcessCostAcc = _Pk_MsProcessCostAcc
        End Get
        Set(ByVal value As Int64)
            _Pk_MsProcessCostAcc = value
        End Set
    End Property
    Public Property ProcessCostAccCode() As String
        Get
            ProcessCostAccCode = _ProcessCostAccCode
        End Get
        Set(ByVal value As String)
            _ProcessCostAccCode = value
        End Set
    End Property
    Public Property ProcessCostAccName() As String
        Get
            ProcessCostAccName = _ProcessCostAccName
        End Get
        Set(ByVal value As String)
            _ProcessCostAccName = value
        End Set
    End Property
    Public Property Fk_MsCOAProcessCostAcc() As Int64
        Get
            Fk_MsCOAProcessCostAcc = _Fk_MsCOAProcessCostAcc
        End Get
        Set(ByVal value As Int64)
            _Fk_MsCOAProcessCostAcc = value
        End Set
    End Property
    Public Property ProcessCostAccCOACode() As String
        Get
            ProcessCostAccCOACode = _ProcessCostAccCOACode
        End Get
        Set(ByVal value As String)
            _ProcessCostAccCOACode = value
        End Set
    End Property
    Public Property ProcessCostAccCOAName() As String
        Get
            ProcessCostAccCOAName = _ProcessCostAccCOAName
        End Get
        Set(ByVal value As String)
            _ProcessCostAccCOAName = value
        End Set
    End Property
    Public Property ProcessCostAccValue() As Decimal
        Get
            ProcessCostAccValue = _ProcessCostAccValue
        End Get
        Set(ByVal value As Decimal)
            _ProcessCostAccValue = value
        End Set
    End Property
    Public Property ProcessCostAccDateStart() As Date
        Get
            ProcessCostAccDateStart = _ProcessCostAccDateStart
        End Get
        Set(ByVal value As Date)
            _ProcessCostAccDateStart = value
        End Set
    End Property
    Public Property ProcessCostAccDateEnd() As Date
        Get
            ProcessCostAccDateEnd = _ProcessCostAccDateEnd
        End Get
        Set(ByVal value As Date)
            _ProcessCostAccDateEnd = value
        End Set
    End Property
    Public Property DescriptionProcessCostAcc() As String
        Get
            DescriptionProcessCostAcc = _DescriptionProcessCostAcc
        End Get
        Set(ByVal value As String)
            _DescriptionProcessCostAcc = value
        End Set
    End Property
    Public Property PICByProcessCostAcc() As Int64
        Get
            PICByProcessCostAcc = _PICByProcessCostAcc
        End Get
        Set(ByVal value As Int64)
            _PICByProcessCostAcc = value
        End Set
    End Property
    Public Property PICDateProcessCostAcc() As DateTime
        Get
            PICDateProcessCostAcc = _PICDateProcessCostAcc
        End Get
        Set(ByVal value As DateTime)
            _PICDateProcessCostAcc = value
        End Set
    End Property

    Public Property strSearch1ProcessCostAcc() As String
        Get
            strSearch1ProcessCostAcc = _strSearch1ProcessCostAcc
        End Get
        Set(ByVal value As String)
            _strSearch1ProcessCostAcc = value
        End Set
    End Property

    Public Property TypeProcessCostAcc As String
        Get
            TypeProcessCostAcc = _TypeProcessCostAcc
        End Get
        Set(ByVal value As String)
            _TypeProcessCostAcc = value
        End Set
    End Property
    Public Property PageProcessCostAcc As String
        Get
            PageProcessCostAcc = _PageProcessCostAcc
        End Get
        Set(ByVal value As String)
            _PageProcessCostAcc = value
        End Set
    End Property

    Public Property strSearch2ProcessCostAcc() As String
        Get
            strSearch2ProcessCostAcc = _strSearch2ProcessCostAcc
        End Get
        Set(ByVal value As String)
            _strSearch2ProcessCostAcc = value
        End Set
    End Property
    Public Property strSearch3ProcessCostAcc() As String
        Get
            strSearch3ProcessCostAcc = _strSearch3ProcessCostAcc
        End Get
        Set(ByVal value As String)
            _strSearch3ProcessCostAcc = value
        End Set
    End Property
    Public Property strSearch4ProcessCostAcc() As String
        Get
            strSearch4ProcessCostAcc = _strSearch4ProcessCostAcc
        End Get
        Set(ByVal value As String)
            _strSearch4ProcessCostAcc = value
        End Set
    End Property
    Public Property SearchTermProcessCostAcc() As String
        Get
            SearchTermProcessCostAcc = _SearchTermProcessCostAcc
        End Get
        Set(ByVal value As String)
            _SearchTermProcessCostAcc = value
        End Set
    End Property

    Public Property CurrentPageProcessCostAcc() As Integer
        Get
            CurrentPageProcessCostAcc = _CurrentPageProcessCostAcc
        End Get
        Set(ByVal value As Integer)
            _CurrentPageProcessCostAcc = value
        End Set
    End Property

    Public ReadOnly Property ResultProcessCostAcc() As Integer
        Get
            ResultProcessCostAcc = _ResultProcessCostAcc
        End Get
    End Property
    Public Property OrderTermProcessCostAcc() As String
        Get
            OrderTermProcessCostAcc = _OrderTermProcessCostAcc
        End Get
        Set(ByVal value As String)
            _OrderTermProcessCostAcc = value
        End Set
    End Property
#End Region

#Region "Retrieve"


    'Over Head

    Public Function RetrieveOverHeadbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkOverHeadCost
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OverHeadCost_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("OverHeadCode")) Then _OHCode = SqlDr("OverHeadCode")
                If Not IsDBNull(SqlDr("OverHeadDate")) Then _OHDate = SqlDr("OverHeadDate")
                If Not IsDBNull(SqlDr("OverHeadType")) Then _OHType = SqlDr("OverHeadType")
                If Not IsDBNull(SqlDr("Fk_MsDepartment")) Then _FkDeptOH = SqlDr("Fk_MsDepartment")
                If Not IsDBNull(SqlDr("DepartmentName")) Then _DeptOH = SqlDr("DepartmentName")

                If Not IsDBNull(SqlDr("OverHeadAmount")) Then _OHAmount = SqlDr("OverHeadAmount")
                If Not IsDBNull(SqlDr("DescriptionOverHead")) Then _DescHeaderOH = SqlDr("DescriptionOverHead")

                If Not IsDBNull(SqlDr("Fk_MsCOA")) Then _FkCOAOH = SqlDr("Fk_MsCOA")
                If Not IsDBNull(SqlDr("COACode")) Then _COACodeOH = SqlDr("COACode")




            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    'Bank Reconciliation

    Public Function RetrieveBankReconciliationbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkBankReconciliation
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BankReconciliation_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("BankReconciliationCode")) Then _BRCode = SqlDr("BankReconciliationCode")
                If Not IsDBNull(SqlDr("BankReconciliationDate")) Then _BRDate = SqlDr("BankReconciliationDate")
                If Not IsDBNull(SqlDr("Fk_MsPlant")) Then _FkBranchBR = SqlDr("Fk_MsPlant")
                If Not IsDBNull(SqlDr("BranchCode")) Then _BranchCodeBR = SqlDr("BranchCode")
                If Not IsDBNull(SqlDr("Fk_TrReceivableVoucher")) Then _FkARVoucher = SqlDr("Fk_TrReceivableVoucher")
                If Not IsDBNull(SqlDr("ReceivableVoucherCode")) Then _ARVoucherCode = SqlDr("ReceivableVoucherCode")
                If Not IsDBNull(SqlDr("ReceivableTypeAR")) Then _ReceivableTypeBR = SqlDr("ReceivableTypeAR")
                If Not IsDBNull(SqlDr("PaymentType")) Then _PaymentTypeBR = SqlDr("PaymentType")
                If Not IsDBNull(SqlDr("TotalReceive")) Then _TotalReceiveBR = SqlDr("TotalReceive")
                If Not IsDBNull(SqlDr("DescriptionBR")) Then _DescHeaderBR = SqlDr("DescriptionBR")

                If Not IsDBNull(SqlDr("CreatedByBR")) Then _CreatedByBR = SqlDr("CreatedByBR")
                If Not IsDBNull(SqlDr("LastApprovedByBR")) Then _LastApprovedByBR = SqlDr("LastApprovedByBR")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDateBR = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("ApprovalRemarks_BR")) Then _ApprovalRemarksBR = SqlDr("ApprovalRemarks_BR")
                If Not IsDBNull(SqlDr("ApprovalStatus_BR")) Then _ApprovalStatusBR = SqlDr("ApprovalStatus_BR")



            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function


    'AR Voucher

    Public Function RetrieveReceivableVoucherSI(ByRef dtset As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkARVoucher", SqlDbType.BigInt).Value = _PkReceivableVoucher
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ReceivableVoucherSI_Retrieve @FkARVoucher"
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

    Public Function RetrieveReceivableVoucherbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkReceivableVoucher
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ReceivableVoucher_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("ReceivableVoucherCode")) Then _ARCode = SqlDr("ReceivableVoucherCode")
                If Not IsDBNull(SqlDr("ReceivableVoucherDate")) Then _ARDate = SqlDr("ReceivableVoucherDate")
                If Not IsDBNull(SqlDr("Fk_MsPlant")) Then _FkBranchAR = SqlDr("Fk_MsPlant")
                If Not IsDBNull(SqlDr("BranchCode")) Then _BranchCodeAR = SqlDr("BranchCode")
                If Not IsDBNull(SqlDr("ReceivableType")) Then _ReceivableType = SqlDr("ReceivableType")
                If Not IsDBNull(SqlDr("PaymentType")) Then _PaymentTypeAR = SqlDr("PaymentType")
                If Not IsDBNull(SqlDr("Fk_TrPaymentVoucherHeader")) Then _FkPaymentVoucher = SqlDr("Fk_TrPaymentVoucherHeader")
                If Not IsDBNull(SqlDr("PaymentVoucherCode")) Then _PVCodeAR = SqlDr("PaymentVoucherCode")
                If Not IsDBNull(SqlDr("Fk_Msbank")) Then _FkBankAR = SqlDr("Fk_Msbank")
                If Not IsDBNull(SqlDr("BankName")) Then _BankNameAR = SqlDr("BankName")
                If Not IsDBNull(SqlDr("DocCode")) Then _DocCodeAR = SqlDr("DocCode")
                If Not IsDBNull(SqlDr("DueDate")) Then _DueDateAR = SqlDr("DueDate")
                If Not IsDBNull(SqlDr("TotalReceive")) Then _TotalReceive = SqlDr("TotalReceive")
                If Not IsDBNull(SqlDr("DescriptionAR")) Then _DescHeaderAR = SqlDr("DescriptionAR")

                If Not IsDBNull(SqlDr("CreatedByAR")) Then _CreatedByAR = SqlDr("CreatedByAR")
                If Not IsDBNull(SqlDr("LastApprovedByAR")) Then _LastApprovedByAR = SqlDr("LastApprovedByAR")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDateAR = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("ApprovalRemarks_AR")) Then _ApprovalRemarksAR = SqlDr("ApprovalRemarks_AR")
                If Not IsDBNull(SqlDr("ApprovalStatus_AR")) Then _ApprovalStatusAR = SqlDr("ApprovalStatus_AR")

                If Not IsDBNull(SqlDr("Fk_TrSalesInvoice")) Then _FkSalesInvoice = SqlDr("Fk_TrSalesInvoice")
                If Not IsDBNull(SqlDr("InvoiceCode")) Then _SICodeAR = SqlDr("InvoiceCode")

                If Not IsDBNull(SqlDr("StampCharged")) Then _StampCharged = SqlDr("StampCharged")
                If Not IsDBNull(SqlDr("AdminCharged")) Then _AdminCharged = SqlDr("AdminCharged")
                If Not IsDBNull(SqlDr("ClearedGiro")) Then _ClearedGiro = SqlDr("ClearedGiro")
                If Not IsDBNull(SqlDr("TotalAdminBank")) Then _AdminBankAR = SqlDr("TotalAdminBank")

                If Not IsDBNull(SqlDr("AdjustmentCharged")) Then _AdjustCharged = SqlDr("AdjustmentCharged")
                If Not IsDBNull(SqlDr("SubtotalAR")) Then _SubtotalAR = SqlDr("SubtotalAR")
                If Not IsDBNull(SqlDr("PPNAR")) Then _PPNAR = SqlDr("PPNAR")
                If Not IsDBNull(SqlDr("PPNValueAR")) Then _PPNValueAR = SqlDr("PPNValueAR")
                If Not IsDBNull(SqlDr("DownPaymentAR")) Then _DownPaymentAR = SqlDr("DownPaymentAR")
                If Not IsDBNull(SqlDr("GrandTotalAR")) Then _GrandTotalAR = SqlDr("GrandTotalAR")
                If Not IsDBNull(SqlDr("AdjustmentAR")) Then _AdjustValue = SqlDr("AdjustmentAR")
                If Not IsDBNull(SqlDr("AccountNo")) Then _AccNoAR = SqlDr("AccountNo")

                If Not IsDBNull(SqlDr("ReceiveDateAR")) Then _ReceiveDateAR = SqlDr("ReceiveDateAR")
                If Not IsDBNull(SqlDr("Fk_CustomerAR")) Then _FkCustomerAR = SqlDr("Fk_CustomerAR")
                If Not IsDBNull(SqlDr("CustName")) Then _CustomerAR = SqlDr("CustName")
                If Not IsDBNull(SqlDr("EFakturAR")) Then _EFakturAR = SqlDr("EFakturAR")
                If Not IsDBNull(SqlDr("StampValueAR")) Then _StampValueAR = SqlDr("StampValueAR")



            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveReceivableVoucher(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermAR
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageAR
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermAR
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ReceivableVoucher_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveReceivableVoucherSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ARStartDate", SqlDbType.VarChar, 50).Value = _strSearch1AR
            SqlCmd.Parameters.Add("@AREndDate", SqlDbType.VarChar, 50).Value = _strSearch2AR
            SqlCmd.Parameters.Add("@DocCode", SqlDbType.VarChar, 50).Value = _strSearch3AR
            SqlCmd.Parameters.Add("@ARCode", SqlDbType.VarChar, 50).Value = _strSearch4AR
            SqlCmd.Parameters.Add("@FkPlant", SqlDbType.BigInt).Value = _strSearch5AR

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermAR
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageAR
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermAR
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "ReceivableVoucher_RetrieveBySearch @ARStartDate,@AREndDate,@DocCode,@ARCode,@FkPlant,@SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function


    Public Function RetrieveARVoucherPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermAR
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageAR
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermAR
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ReceivableVoucherPop_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveARVoucherSearchPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()

            SqlCmd.Parameters.Add("@ARVoucherCode", SqlDbType.VarChar, 50).Value = _strSearch1AR


            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermAR
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageAR
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermAR
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "ReceivableVoucherPop_RetrieveBySearch @ARVoucherCode,@SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    'Over Head

    Public Function RetrieveOverHeadSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@OHStartDate", SqlDbType.VarChar, 50).Value = _strSearch1OH
            SqlCmd.Parameters.Add("@OHEndDate", SqlDbType.VarChar, 50).Value = _strSearch2OH
            SqlCmd.Parameters.Add("@OHCode", SqlDbType.VarChar, 50).Value = _strSearch3OH

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageOH
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermOH
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "OverHeadCost_RetrieveBySearch @OHStartDate,@OHEndDate,@OHCode,@SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveOverHead(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermOH
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageOH
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermOH
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OverHeadCost_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function


    'Bank Reconciliation
    Public Function RetrieveBankReconciliation(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermBR
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageBR
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermBR
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BankReconciliation_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveBankReconciliationSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@BRStartDate", SqlDbType.VarChar, 50).Value = If(_strSearch1BR = "", "", CommonHelper.ConvertDateToString(_strSearch1BR))
            SqlCmd.Parameters.Add("@BREndDate", SqlDbType.VarChar, 50).Value = If(_strSearch2BR = "", "", CommonHelper.ConvertDateToString(_strSearch2BR))
            SqlCmd.Parameters.Add("@BRCode", SqlDbType.VarChar, 50).Value = _strSearch3BR
            SqlCmd.Parameters.Add("@ARVoucherCode", SqlDbType.VarChar, 50).Value = _strSearch4BR
            SqlCmd.Parameters.Add("@FkPlant", SqlDbType.BigInt).Value = _strSearch5BR

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = If(_SearchTermBR = Nothing, " AND a.isActive = 1 ", _SearchTermBR)
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageBR
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermBR
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "BankReconciliation_RetrieveBySearch @BRStartDate,@BREndDate,@BRCode,@ARVoucherCode,@FkPlant,@SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function



    'Payment Voucher

    Public Function RetrievePaymentVoucherSearchPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()

            SqlCmd.Parameters.Add("@PVCode", SqlDbType.VarChar, 50).Value = _strSearch1PV
            SqlCmd.Parameters.Add("@Employee", SqlDbType.VarChar, 50).Value = _strSearch2PV

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPV
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePV
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPV
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "PaymentVoucherPop_RetrieveBySearch @PVCode,@Employee,@SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrievePaymentVoucherPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPV
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePV
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPV
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentVoucherPop_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrievePaymentVoucherDetail(ByRef dtset As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkPaymentVoucher", SqlDbType.BigInt).Value = _PkPaymentVoucher
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentVoucherDetail_Retrieve @FkPaymentVoucher"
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

    Public Function RetrievePaymentVoucherbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkPaymentVoucher
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentVoucher_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("PaymentVoucherCode")) Then _PVCode = SqlDr("PaymentVoucherCode")
                If Not IsDBNull(SqlDr("PaymentVoucherDate")) Then _PVDate = SqlDr("PaymentVoucherDate")
                If Not IsDBNull(SqlDr("Fk_MsPlant")) Then _FkBranchPV = SqlDr("Fk_MsPlant")
                If Not IsDBNull(SqlDr("BranchCode")) Then _BranchCodePV = SqlDr("BranchCode")
                If Not IsDBNull(SqlDr("Fk_Msbank")) Then _FkBankPV = SqlDr("Fk_Msbank")
                If Not IsDBNull(SqlDr("BankName")) Then _BankNamePV = SqlDr("BankName")
                If Not IsDBNull(SqlDr("Fk_MsSupplier")) Then _FkSupplierPV = SqlDr("Fk_MsSupplier")
                If Not IsDBNull(SqlDr("SupplierName")) Then _SupplierNamePV = SqlDr("SupplierName")
                If Not IsDBNull(SqlDr("PaymentType")) Then _PaymentTypePV = SqlDr("PaymentType")
                If Not IsDBNull(SqlDr("AccNo")) Then _AccNoPV = SqlDr("AccNo")
                If Not IsDBNull(SqlDr("ReceiptBy")) Then _ReceiptBy = SqlDr("ReceiptBy")
                If Not IsDBNull(SqlDr("DocumentCode")) Then _DocCode = SqlDr("DocumentCode")
                If Not IsDBNull(SqlDr("DocDate")) Then _DocDate = SqlDr("DocDate")
                If Not IsDBNull(SqlDr("TotalPayment")) Then _TotalPayment = SqlDr("TotalPayment")
                If Not IsDBNull(SqlDr("DescriptionPV")) Then _DescHeaderPV = SqlDr("DescriptionPV")
                If Not IsDBNull(SqlDr("Payment")) Then _Payment = SqlDr("Payment")
                If Not IsDBNull(SqlDr("Fk_BankAllVendor")) Then _FkBankPVAll = SqlDr("Fk_BankAllVendor")
                If Not IsDBNull(SqlDr("BankNameAll")) Then _BankNameAll = SqlDr("BankNameAll")

                If Not IsDBNull(SqlDr("AdminBankVendor")) Then _AdminBank = SqlDr("AdminBankVendor")
                If Not IsDBNull(SqlDr("DocCodeCashLetter")) Then _DocCodeCash = SqlDr("DocCodeCashLetter")
                If Not IsDBNull(SqlDr("DocDateCashLetter")) Then _DateCash = SqlDr("DocDateCashLetter")
                If Not IsDBNull(SqlDr("NameCashLetter")) Then _NameCash = SqlDr("NameCashLetter")
                If Not IsDBNull(SqlDr("TotalCash")) Then _TotalCash = SqlDr("TotalCash")
                If Not IsDBNull(SqlDr("DocCodeCL")) Then _DocCodeCL = SqlDr("DocCodeCL")
                If Not IsDBNull(SqlDr("FkCashLoan")) Then _FkCashLoanPayment = SqlDr("FkCashLoan")
                If Not IsDBNull(SqlDr("CashBondNo")) Then _CashBondNo = SqlDr("CashBondNo")

                If Not IsDBNull(SqlDr("FkBankCashLoan")) Then _FkBankCL = SqlDr("FkCashLoan")
                If Not IsDBNull(SqlDr("BankNameCL")) Then _BankNameCL = SqlDr("BankNameCL")

                If Not IsDBNull(SqlDr("AccNoCashLoan")) Then _AccNoCL = SqlDr("AccNoCashLoan")
                If Not IsDBNull(SqlDr("AccNameCashLoan")) Then _AccNameCL = SqlDr("AccNameCashLoan")
                If Not IsDBNull(SqlDr("DateCashLoan")) Then _DocDateCL = SqlDr("DateCashLoan")
                If Not IsDBNull(SqlDr("TotalCashLoan")) Then _TotalCL = SqlDr("TotalCashLoan")
                If Not IsDBNull(SqlDr("DocCodeSalary")) Then _DocCodeSalary = SqlDr("DocCodeSalary")
                If Not IsDBNull(SqlDr("FkSalary")) Then _FkSalaryPayment = SqlDr("FkSalary")
                If Not IsDBNull(SqlDr("SalaryCode")) Then _SalaryCode = SqlDr("SalaryCode")

                If Not IsDBNull(SqlDr("FkBankSalary")) Then _FkBankSalary = SqlDr("FkBankSalary")
                If Not IsDBNull(SqlDr("BankSalary")) Then _BankSalary = SqlDr("BankSalary")

                If Not IsDBNull(SqlDr("AccNoSalary")) Then _AccNoSalary = SqlDr("AccNoSalary")
                If Not IsDBNull(SqlDr("AccNameSalary")) Then _AccNameSalary = SqlDr("AccNameSalary")
                If Not IsDBNull(SqlDr("DateSalary")) Then _DocDateSalary = SqlDr("DateSalary")
                If Not IsDBNull(SqlDr("TotalSalary")) Then _TotalSalary = SqlDr("TotalSalary")
                If Not IsDBNull(SqlDr("Fk_EmpRequestPetty")) Then _FkRequest = SqlDr("Fk_EmpRequestPetty")
                If Not IsDBNull(SqlDr("EmployeeName")) Then _EmpName = SqlDr("EmployeeName")


                If Not IsDBNull(SqlDr("CreatedByPV")) Then _CreatedByPV = SqlDr("CreatedByPV")
                If Not IsDBNull(SqlDr("LastApprovedByPV")) Then _LastApprovedByPV = SqlDr("LastApprovedByPV")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDate = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("ApprovalRemarks_PV")) Then _ApprovalRemarksPV = SqlDr("ApprovalRemarks_PV")
                If Not IsDBNull(SqlDr("ApprovalStatus_PV")) Then _ApprovalStatusPV = SqlDr("ApprovalStatus_PV")

                If Not IsDBNull(SqlDr("ClearedGiro")) Then _ClearedGiroPV = SqlDr("ClearedGiro")



            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrievePaymentVoucher(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPV
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePV
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPV
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentVoucher_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrievePaymentVoucherSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PVStartDate", SqlDbType.VarChar, 50).Value = _strSearch1PV
            SqlCmd.Parameters.Add("@PVEndDate", SqlDbType.VarChar, 50).Value = _strSearch2PV
            SqlCmd.Parameters.Add("@FkPlant", SqlDbType.BigInt).Value = _strSearch3PV
            SqlCmd.Parameters.Add("@FkSupplier", SqlDbType.BigInt).Value = _strSearch4PV
            SqlCmd.Parameters.Add("@PVCode", SqlDbType.VarChar, 50).Value = _strSearch5PV


            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPV
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePV
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPV
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "PaymentVoucher_RetrieveBySearch @PVStartDate,@PVEndDate,@FkPlant,@FkSupplier,@PVCode,@SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    'Costing

    Public Function RetrieveMatrixCostingDetail(ByRef dtset As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkMatrixCosting", SqlDbType.BigInt).Value = _PkMatrixCosting
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MatrixCostingDetail_Retrieve @FkMatrixCosting"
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

    Public Function RetrieveMatrixCostingbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkMatrixCosting
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MatrixCosting_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("CostingCode")) Then _MatrixCode = SqlDr("CostingCode")
                If Not IsDBNull(SqlDr("CostingYear")) Then _MatrixYear = SqlDr("CostingYear")
                If Not IsDBNull(SqlDr("CostingMonth")) Then _MatrixMonth = SqlDr("CostingMonth")
                If Not IsDBNull(SqlDr("Fk_MsPlant")) Then _FkPlantMC = SqlDr("Fk_MsPlant")
                If Not IsDBNull(SqlDr("BranchCode")) Then _BranchCodeMC = SqlDr("BranchCode")
                If Not IsDBNull(SqlDr("DescriptionMC")) Then _DescHeaderMC = SqlDr("DescriptionMC")



            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function



    Public Function RetrieveMatrixCosting(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermMC
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageMC
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermMC
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MatrixCosting_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveMatrixCostingSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Year", SqlDbType.VarChar, 50).Value = _strSearch1MC
            SqlCmd.Parameters.Add("@CostingCode", SqlDbType.VarChar, 50).Value = _strSearch2MC

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermMC
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageMC
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermMC
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "MatrixCosting_RetrieveBySearch @Year,@CostingCode,@SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function



    'Sales Invoice

    Public Function RetrieveSalesInvoiceSearchPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()

            SqlCmd.Parameters.Add("@SICode", SqlDbType.VarChar, 50).Value = _strSearch1SI
            SqlCmd.Parameters.Add("@Customer", SqlDbType.VarChar, 50).Value = _strSearch2SI

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermSI
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageSI
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermSI
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "SalesInvoicePop_RetrieveBySearch @SICode,@Customer,@SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveSalesInvoicePop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermSI
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageSI
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermSI
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesInvoicePop_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveSalesInvoicebypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkSalesInvoice
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesInvoice_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("InvoiceCode")) Then _InvCode = SqlDr("InvoiceCode")
                If Not IsDBNull(SqlDr("InvoiceDate")) Then _InvDate = SqlDr("InvoiceDate")
                If Not IsDBNull(SqlDr("Fk_MsPlant")) Then _FkBranchSI = SqlDr("Fk_MsPlant")
                If Not IsDBNull(SqlDr("BranchCode")) Then _BranchCodeSI = SqlDr("BranchCode")
                If Not IsDBNull(SqlDr("SIType")) Then _SIType = SqlDr("SIType")
                If Not IsDBNull(SqlDr("Fk_MsCustomer")) Then _FkCustomerSI = SqlDr("Fk_MsCustomer")
                If Not IsDBNull(SqlDr("CustName")) Then _CustNameSI = SqlDr("CustName")
                If Not IsDBNull(SqlDr("PaymentTerm")) Then _PaymentTermSI = SqlDr("PaymentTerm")
                If Not IsDBNull(SqlDr("TermDays")) Then _TermDaysSI = SqlDr("TermDays")
                If Not IsDBNull(SqlDr("EmailCustomer")) Then _EmailSI = SqlDr("EmailCustomer")
                If Not IsDBNull(SqlDr("NPWP")) Then _NPWPSI = SqlDr("NPWP")
                If Not IsDBNull(SqlDr("AlamatCustomer")) Then _AlamatCustSI = SqlDr("AlamatCustomer")
                If Not IsDBNull(SqlDr("DescriptionSI")) Then _DescHeader = SqlDr("DescriptionSI")

                If Not IsDBNull(SqlDr("InvoiceDeliveryDate")) Then _InvDelDate = SqlDr("InvoiceDeliveryDate")
                If Not IsDBNull(SqlDr("Sender")) Then _Sender = SqlDr("Sender")
                If Not IsDBNull(SqlDr("InvoiceReceiveDate")) Then _InvRecDate = SqlDr("InvoiceReceiveDate")
                If Not IsDBNull(SqlDr("InvoiceReceiveRef")) Then _InvRecRef = SqlDr("InvoiceReceiveRef")
                If Not IsDBNull(SqlDr("DueDate")) Then _DueDateSI = SqlDr("DueDate")

                If Not IsDBNull(SqlDr("SubtotalSI")) Then _SubtotalSI = SqlDr("SubtotalSI")
                If Not IsDBNull(SqlDr("DiscountSI")) Then _DiscountSI = SqlDr("DiscountSI")
                If Not IsDBNull(SqlDr("DownPayment")) Then _DownPayment = SqlDr("DownPayment")
                If Not IsDBNull(SqlDr("PPNSI")) Then _PPNSI = SqlDr("PPNSI")
                If Not IsDBNull(SqlDr("PPNSIValue")) Then _PPNValueSI = SqlDr("PPNSIValue")
                If Not IsDBNull(SqlDr("StampDuty")) Then _StampDuty = SqlDr("StampDuty")
                If Not IsDBNull(SqlDr("GrandTotalSI")) Then _GrandTotalSI = SqlDr("GrandTotalSI")

                If Not IsDBNull(SqlDr("CreatorBySI")) Then _CreatedBySI = SqlDr("CreatorBySI")
                If Not IsDBNull(SqlDr("EditorBySI")) Then _LastApprovedBySI = SqlDr("EditorBySI")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDateSI = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("ApprovalRemarks_SI")) Then _ApprovalRemarksSI = SqlDr("ApprovalRemarks_SI")
                If Not IsDBNull(SqlDr("ApprovalStatus_SI")) Then _ApprovalStatusSI = SqlDr("ApprovalStatus_SI")


            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveDeliveryNoteSearchPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()

            SqlCmd.Parameters.Add("@DNCode", SqlDbType.VarChar, 50).Value = _strSearch1DeliveryNote
            'SqlCmd.Parameters.Add("@Department", SqlDbType.VarChar, 50).Value = _strSearch2PurchaseRequest

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermDeliveryNote
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageDeliveryNote
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermDeliveryNote
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "DeliveryNotePop_RetrieveBySearch @DNCode,@SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveDeliveryNotePop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermDeliveryNote
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageDeliveryNote
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermDeliveryNote
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DeliveryNotePop_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveSalesInvoiceDN(ByRef dtset As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkSalesInvoice", SqlDbType.BigInt).Value = _PkSalesInvoice
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesInvoiceDN_Retrieve @FkSalesInvoice"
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

    Public Function RetrieveSalesInvoiceItem(ByRef dtset As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkSalesInvoice", SqlDbType.BigInt).Value = _PkSalesInvoice
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesInvoiceDetail_Retrieve @FkSalesInvoice"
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
    Public Function RetrieveSalesInvoiceDetailDataSet(ByRef dtset As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkDN", SqlDbType.BigInt).Value = _FkDN

            SqlCmd.CommandType = CommandType.Text
            'SqlCmd.CommandText = "PurchaseRequestDetail_RetrieveAll @FkPurchaseRequestHeader,@FkPurchasePart"
            SqlCmd.CommandText = "SalesInvoiceDetail_RetrieveAll @FkDN"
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

    Public Function RetrieveSalesInvoiceDetailDataSetAR(ByRef dtset As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkSI", SqlDbType.BigInt).Value = _FkSalesInvoiceAR

            SqlCmd.CommandType = CommandType.Text
            'SqlCmd.CommandText = "PurchaseRequestDetail_RetrieveAll @FkPurchaseRequestHeader,@FkPurchasePart"
            SqlCmd.CommandText = "SalesInvoiceDetail_RetrieveAllAR @FkSI"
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

    Public Function RetrieveSalesInvoice(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermSI
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageSI
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermSI
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesInvoice_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveSalesInvoiceSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@InvStartDate", SqlDbType.VarChar, 50).Value = _strSearch1SI
            SqlCmd.Parameters.Add("@InvEndDate", SqlDbType.VarChar, 50).Value = _strSearch2SI
            SqlCmd.Parameters.Add("@FkPlant", SqlDbType.BigInt).Value = _strSearch3SI
            SqlCmd.Parameters.Add("@FkCustomer", SqlDbType.BigInt).Value = _strSearch4SI
            SqlCmd.Parameters.Add("@InvCode", SqlDbType.VarChar, 50).Value = _strSearch5SI


            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermSI
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageSI
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermSI
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "SalesInvoice_RetrieveBySearch @InvStartDate,@InvEndDate,@FkPlant,@FkCustomer,@InvCode,@SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function




    'Fund Transfer'
    Public Function RetrieveFundTransfers(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTrFundTransfer
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FundTransfer_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("FundTransferNo")) Then _FundTransferCode = dr("FundTransferNo")
                If Not IsDBNull(dr("FundTransferDate")) Then _FundTransferDate = dr("FundTransferDate")
                If Not IsDBNull(dr("Fk_MsPlant")) Then _FkPlantFundTransfer = dr("Fk_MsPlant")
                If Not IsDBNull(dr("BranchCode")) Then _PlantFundTransfer = dr("BranchCode")
                If Not IsDBNull(dr("FundTransferType")) Then _PaymentType = dr("FundTransferType")
                If Not IsDBNull(dr("FundTransferDocumentNo")) Then _DocumentNoFundTransfer = dr("FundTransferDocumentNo")
                If Not IsDBNull(dr("FundTransferNote")) Then _NoteFundTransfer = dr("FundTransferNote")
                'If Not IsDBNull(dr("CreatedByVR")) Then _CreatorByVendorReceived = dr("CreatedByVR")
                'If Not IsDBNull(dr("LastApprovedByVR")) Then _LastEditorByVendorReceived = dr("LastApprovedByVR")
                'If Not IsDBNull(dr("LastEditorDate")) Then _LastEditDateVendorReceived = dr("LastEditorDate")
                'If Not IsDBNull(dr("ApprovalStatus_VendorReceived")) Then _ApprovalStatus_VendorReceived = dr("ApprovalStatus_VendorReceived")
                'If Not IsDBNull(dr("ApprovalRemaks_VendorReceived")) Then _ApprovalRemarks_VendorReceived = dr("ApprovalRemaks_VendorReceived")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveFundTransferApprovalSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@VRCode", SqlDbType.VarChar, 20).Value = _strSearch1FundTransfer
            SqlCmd.Parameters.Add("@VRStartDate", SqlDbType.VarChar, 10).Value = _strSearch2FundTransfer
            'SqlCmd.Parameters.Add("@VREndDate", SqlDbType.VarChar, 10).Value = _strSearch3VendorReceived
            'SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.VarChar, 50).Value = _strSearch2

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermFundTransfer
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageFundTransfer
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermFundTransfer
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "FundTransferApproval_RetrieveBySearch @VRCode,@VRStartDate ,@SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveApprovalFundTransfer(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermFundTransfer
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageFundTransfer
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermFundTransfer
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FundTransferApproval_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveDetilFundTransfer(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTrFundTransfer
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FundTransferDetail_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function FundTransfer_GetLastRunningNumber(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FTForm", SqlDbType.VarChar, 10).Value = _FkPlantFundTransfer
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FundTransfer_GetLastRunningNumber @FTForm"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultFundTransferAuto = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveFundTransferSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@VRCode", SqlDbType.VarChar, 20).Value = _strSearch1FundTransfer
            SqlCmd.Parameters.Add("@VRStartDate", SqlDbType.VarChar, 20).Value = _strSearch2FundTransfer
            'SqlCmd.Parameters.Add("@VREndDate", SqlDbType.VarChar, 10).Value = _strSearch3VendorReceived
            'SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.VarChar, 50).Value = _strSearch2

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermFundTransfer
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageFundTransfer
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermFundTransfer
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "FundTransfer_RetrieveBySearch @VRCode,@VRStartDate ,@SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveFundTransfer(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermFundTransfer
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageFundTransfer
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermFundTransfer
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FundTransfer_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    'Vendor Received'


    Public Function RetrieveVendorReceivedDetailDataSet(ByRef dtset As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkVRInv", SqlDbType.BigInt).Value = _PkTrVendorReceived
            'SqlCmd.Parameters.Add("@FkPurchasePart", SqlDbType.BigInt).Value = _FkPurchasePart
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorReceivedDetail_RetrieveAll @FkVRInv"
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


    Public Function RetrieveVendorReceivedSearchPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()

            SqlCmd.Parameters.Add("@VRCode", SqlDbType.VarChar, 50).Value = _strSearch1VendorReceived
            SqlCmd.Parameters.Add("@VRInvCode", SqlDbType.VarChar, 50).Value = _strSearch2VendorReceived

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermVendorReceived
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageVendorReceived
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermVendorReceived
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "VendorReceivedPop_RetrieveBySearch @VRCode,@VRInvCode,@SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveVendorReceivedPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermVendorReceived
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageVendorReceived
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermVendorReceived
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorReceivedPop_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveVendorReceiveds(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTrVendorReceived
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorReceived_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("VendorReceivedCode")) Then _VendorReceivedCode = dr("VendorReceivedCode")
                If Not IsDBNull(dr("VendorReceivedDate")) Then _VendorReceivedDate = dr("VendorReceivedDate")
                If Not IsDBNull(dr("Fk_MsPlant")) Then _FkPlantVendorReceived = dr("Fk_MsPlant")
                If Not IsDBNull(dr("BranchCode")) Then _PlantVendorReceived = dr("BranchCode")
                If Not IsDBNull(dr("ReceiptType")) Then _TypeReceipt = dr("ReceiptType")
                If Not IsDBNull(dr("Fk_MsSupplier")) Then _FkSupplierVendorReceived = dr("Fk_MsSupplier")
                If Not IsDBNull(dr("SupplierCode")) Then _SupplierVendorReceived = dr("SupplierCode")
                If Not IsDBNull(dr("DueDate")) Then _DueDate = dr("DueDate")
                If Not IsDBNull(dr("PPN")) Then _PPNVR = dr("PPN")
                If Not IsDBNull(dr("PPNValue")) Then _PPNValueVR = dr("PPNValue")
                If Not IsDBNull(dr("TotalReceive")) Then _TotalAmount = dr("TotalReceive")
                If Not IsDBNull(dr("Description")) Then _DescriptionInvoiceVendor = dr("Description")
                If Not IsDBNull(dr("CreatedByVR")) Then _CreatorByVendorReceived = dr("CreatedByVR")
                If Not IsDBNull(dr("LastApprovedByVR")) Then _LastEditorByVendorReceived = dr("LastApprovedByVR")
                If Not IsDBNull(dr("LastEditorDate")) Then _LastEditDateVendorReceived = dr("LastEditorDate")
                If Not IsDBNull(dr("ApprovalStatus_VendorReceived")) Then _ApprovalStatus_VendorReceived = dr("ApprovalStatus_VendorReceived")
                If Not IsDBNull(dr("ApprovalRemaks_VendorReceived")) Then _ApprovalRemarks_VendorReceived = dr("ApprovalRemaks_VendorReceived")
                If Not IsDBNull(dr("Fk_Currency")) Then _FkCurrencyVR = dr("Fk_Currency")
                If Not IsDBNull(dr("CurrencyCode")) Then _CurrencyVendorReceived = dr("CurrencyCode")
                If Not IsDBNull(dr("ValueCurrency")) Then _ValueCurrencyVR = dr("ValueCurrency")
                If Not IsDBNull(dr("CheklistPO")) Then _ChkPO = dr("CheklistPO")
                If Not IsDBNull(dr("CheklistInvoice")) Then _ChkInvoice = dr("CheklistInvoice")
                If Not IsDBNull(dr("CheklistSJOrFP")) Then _ChkSJorFP = dr("CheklistSJOrFP")
                If Not IsDBNull(dr("CheklistGR")) Then _ChkGR = dr("CheklistGR")
                If Not IsDBNull(dr("SubTotal")) Then _SubTotalVR = dr("SubTotal")
                If Not IsDBNull(dr("GrandTotal")) Then _GrandTotalVR = dr("GrandTotal")
                If Not IsDBNull(dr("ChecklistFP")) Then _ChkFP = dr("ChecklistFP")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveVendorReceivedByPk(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTrVendorReceived
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorReceived_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("VendorReceivedCode")) Then _VendorReceivedCode = SqlDr("VendorReceivedCode")
                If Not IsDBNull(SqlDr("VendorReceivedDate")) Then _VendorReceivedDate = SqlDr("VendorReceivedDate")
                If Not IsDBNull(SqlDr("Fk_MsPlant")) Then _FkPlantVendorReceived = SqlDr("Fk_MsPlant")
                If Not IsDBNull(SqlDr("BranchCode")) Then _PlantVendorReceived = SqlDr("BranchCode")
                If Not IsDBNull(SqlDr("Fk_MsSupplier")) Then _FkSupplierVendorReceived = SqlDr("Fk_MsSupplier")
                If Not IsDBNull(SqlDr("SupplierName")) Then _SupplierVendorReceived = SqlDr("SupplierName")
                If Not IsDBNull(SqlDr("ReceiptType")) Then _TypeReceipt = SqlDr("ReceiptType")
                If Not IsDBNull(SqlDr("CreatedByVR")) Then _CreatorByVendorReceived = SqlDr("CreatedByVR")
                If Not IsDBNull(SqlDr("LastApprovedByVR")) Then _LastEditorByVendorReceived = SqlDr("LastApprovedByVR")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditDateVendorReceived = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("ApprovalStatus_VendorReceived")) Then _ApprovalStatus_VendorReceived = SqlDr("ApprovalStatus_VendorReceived")
                If Not IsDBNull(SqlDr("ApprovalRemaks_VendorReceived")) Then _ApprovalRemarks_VendorReceived = SqlDr("ApprovalRemaks_VendorReceived")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function


    Public Function RetrieveVendorReceivedApprovalSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@VRCode", SqlDbType.VarChar, 20).Value = _strSearch1VendorReceived
            SqlCmd.Parameters.Add("@VRStartDate", SqlDbType.VarChar, 10).Value = _strSearch2VendorReceived
            SqlCmd.Parameters.Add("@VRInvoice", SqlDbType.VarChar, 10).Value = _strSearch4VendorReceived
            'SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.VarChar, 50).Value = _strSearch2

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermVendorReceived
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageVendorReceived
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermVendorReceived
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "VendorReceivedApproval_RetrieveBySearch @VRCode,@VRStartDate,@VRInvoice,@SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveApprovalVendorReceived(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermVendorReceived
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageVendorReceived
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermVendorReceived
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorReceivedApproval_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveDetilVendorReceived(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTrVendorReceived
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorReceivedGR_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveDetilVendorReceivedInvoice(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTrVendorReceived
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorReceivedDetail_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveVendorReceivedItem(ByRef dtset As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkVendorReceived", SqlDbType.BigInt).Value = _PkTrVendorReceived
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorReceivedDetailItem_RetrieveAll @FkVendorReceived"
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
    Public Function VendorReceived_GetLastRunningNumber(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@VRForm", SqlDbType.VarChar, 10).Value = _FkPlantVendorReceived
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorReceived_GetLastRunningNumber @VRForm"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultVendorReceivedAuto = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveVendorReceivedSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@VRCode", SqlDbType.VarChar, 20).Value = _strSearch1VendorReceived
            'SqlCmd.Parameters.Add("@VRStartDate", SqlDbType.VarChar, 10).Value = If(_strSearch2VendorReceived = "", "", CommonHelper.ConvertDateToString(_strSearch2VendorReceived))
            SqlCmd.Parameters.Add("@VRStartDate", SqlDbType.VarChar, 10).Value = _strSearch2VendorReceived
            SqlCmd.Parameters.Add("@VRInvoice", SqlDbType.Int).Value = _strSearch3VendorReceived
            'SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.VarChar, 50).Value = _strSearch2

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermVendorReceived
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageVendorReceived
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermVendorReceived
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "VendorReceived_RetrieveBySearch @VRCode,@VRStartDate,@VRInvoice ,@SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveVendorReceived(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermVendorReceived
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageVendorReceived
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermVendorReceived
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorReceived_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    'unclosing
    Public Function CheckUnClosing(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Bln", SqlDbType.Int).Value = CInt(ChangeBulanFormat(_Period))
            SqlCmd.Parameters.Add("@Thn", SqlDbType.Int).Value = CInt(Right(_Period, 4))
            SqlCmd.Parameters.Add("@FkPlant", SqlDbType.BigInt).Value = _FkPlant
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UnClosing_Check @Bln,@Thn,@FkPlant"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultClosing = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function


    'Closing


    Private Function ChangeBulanFormat(ByVal DatToConvert As String) As String
        Dim StrReturn As String = DatToConvert

        If String.IsNullOrEmpty(StrReturn) Then
            Return StrReturn
        Else
            Select Case Left(StrReturn, 3)
                Case "Jan"
                    StrReturn = "1"
                Case "Feb"
                    StrReturn = "2"
                Case "Mar"
                    StrReturn = "3"
                Case "Apr"
                    StrReturn = "4"
                Case "May"
                    StrReturn = "5"
                Case "Jun"
                    StrReturn = "6"
                Case "Jul"
                    StrReturn = "7"
                Case "Aug"
                    StrReturn = "8"
                Case "Sep"
                    StrReturn = "9"
                Case "Oct"
                    StrReturn = "10"
                Case "Nov"
                    StrReturn = "11"
                Case "Dec"
                    StrReturn = "12"
            End Select
        End If

        Return StrReturn
    End Function

    Public Function CheckClosing(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Bln", SqlDbType.Int).Value = CInt(ChangeBulanFormat(_Period))
            SqlCmd.Parameters.Add("@Thn", SqlDbType.Int).Value = CInt(Right(_Period, 4))
            SqlCmd.Parameters.Add("@FkPlant", SqlDbType.BigInt).Value = _FkPlant
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Closing_Check @Bln,@Thn,@FkPlant"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultClosing = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    'Unposting
    Public Function RetrieveJournalPosted(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Journal_PostedRetrieveAll "
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    'Posting

    Public Function RetrieveJournal(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePostUnPost
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPostUnPost
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Journal_RetrieveAll @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function


    Public Function RetrieveJournalSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Status", SqlDbType.VarChar, 50).Value = _strSearch1PostUnPost
            SqlCmd.Parameters.Add("@Module", SqlDbType.VarChar, 50).Value = _strSearch2PostUnPost
            SqlCmd.Parameters.Add("@StartDate", SqlDbType.VarChar, 10).Value = CommonHelper.ConvertDateToString(_strSearch3PostUnPost)
            SqlCmd.Parameters.Add("@EndDate", SqlDbType.VarChar, 10).Value = CommonHelper.ConvertDateToString(_strSearch4PostUnPost)
            SqlCmd.Parameters.Add("@TransNo", SqlDbType.VarChar, 50).Value = _strSearch5PostUnPost
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePostUnPost
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPostUnPost
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Journal_RetrieveAllSearch @Status,@Module,@StartDate,@EndDate,@Transno, @CurrentPage, @OrderTerm "
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function


    Public Function RetrieveJournalDetail(ByRef dtset As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.VarChar, 50).Value = _RefNo
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "JournalDetail_Retrieve @Pk"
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

    Public Function RetrieveJournalbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.VarChar, 50).Value = _RefNo
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Journal_RetrieveByRefNo @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("DocNo")) Then _TransNo = SqlDr("DocNo")
                If Not IsDBNull(SqlDr("Modules")) Then _Modules = SqlDr("Modules")
                If Not IsDBNull(SqlDr("CreatedBy")) Then _CreatedByPost = SqlDr("CreatedBy")
                If Not IsDBNull(SqlDr("CreatedDate")) Then _CreatedDtPost = SqlDr("CreatedDate")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    'Manual Jurnal
    Public Function RetrieveManualJurnalAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermManualJurnal
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageManualJurnal
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermManualJurnal
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ManualJournal_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveManualJurnalViewSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@StartDate", SqlDbType.VarChar, 20).Value = _strSearch1ManualJurnal
            SqlCmd.Parameters.Add("@EndDate", SqlDbType.VarChar, 20).Value = _strSearch2ManualJurnal
            'SqlCmd.Parameters.Add("@Plant", SqlDbType.VarChar, 50).Value = _strSearch3ManualJurnal
            'SqlCmd.Parameters.Add("@COA", SqlDbType.VarChar,50).Value = _strSearch4ManualJurnal
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermManualJurnal
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageManualJurnal
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermManualJurnal
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ManualJurnal_RetrieveBySearch @StartDate, @EndDate, @SearchTerm, @CurrentPage,@OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveManualJurnalDetail(ByRef dtset As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkManualJurnal
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ManualJurnalDetail_Retrieve @Pk"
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

    Public Function RetrieveManualJurnalbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkManualJurnal
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ManualJurnal_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("GeneralJournalCode")) Then _ManualJurnalCode = SqlDr("GeneralJournalCode")
                If Not IsDBNull(SqlDr("GeneralJournaldate")) Then _ManualJurnaldate = SqlDr("GeneralJournalDate")
                If Not IsDBNull(SqlDr("Fk_Plant")) Then _FkPlant = SqlDr("Fk_Plant")
                If Not IsDBNull(SqlDr("BranchCode")) Then _PlantName = SqlDr("BranchCode")
                If Not IsDBNull(SqlDr("Remark")) Then _DescJurnal = SqlDr("remark")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    'Department'
    Public Function CheckDepartment(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@DepartmentCode", SqlDbType.VarChar, 20).Value = _DepartmentCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Department_Check @DepartmentCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("PkDepartment")) Then _ResultDepartment = SqlDr("PkDepartment")
                _PkDepartment = SqlDr("PkDepartment")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function DepartmentViewXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermDepartment
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageDepartment
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermDepartment
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Department_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveDepartmentView(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermDepartment
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageDepartment
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermDepartment
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Department_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveDepartmentGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermDepartment
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageDepartment
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermDepartment
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DepartmentPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveDepartmentViewSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1Department
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _strSearch2Department
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermDepartment
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageDepartment
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermDepartment
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Department_RetrieveBySearch @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveDepartmentViewSearchXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1Department
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _strSearch2Department
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermDepartment
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageDepartment
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermDepartment
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Department_RetrieveBySearchXLS @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveDepartmentViewXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkDepartment
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Department_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("DepartmentCode")) Then _DepartmentCode = dr("DepartmentCode")
                If Not IsDBNull(dr("DepartmentName")) Then _DepartmentName = dr("DepartmentName")
                If Not IsDBNull(dr("DepartmentDivision")) Then _Division = dr("DepartmentDivision")
                If Not IsDBNull(dr("Fk_COA")) Then _FKCOADepartment = dr("Fk_COA")
                If Not IsDBNull(dr("COAName")) Then _COADepartment = dr("COAName")
                If Not IsDBNull(dr("Description")) Then _DescriptionDepartment = dr("Description")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveDepartmentbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkDepartment
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Department_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("DepartmentCode")) Then _DepartmentCode = dr("DepartmentCode")
                If Not IsDBNull(dr("DepartmentName")) Then _DepartmentName = dr("DepartmentName")
                If Not IsDBNull(dr("DepartmentDivision")) Then _Division = dr("DepartmentDivision")
                If Not IsDBNull(dr("Fk_COA")) Then _FKCOADepartment = dr("Fk_COA")
                If Not IsDBNull(dr("COAName")) Then _COADepartment = dr("COAName")
                If Not IsDBNull(dr("Description")) Then _DescriptionDepartment = dr("Description")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveDetilCurrency(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkCurrency_MsCurrency
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Currency_RetrieveDetil @Pk"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveCurrencySearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@CurrencyCode", SqlDbType.VarChar, 50).Value = _strSearch1Currency
            SqlCmd.Parameters.Add("@CurrencyName", SqlDbType.VarChar, 50).Value = _strSearch2Currency

            SqlCmd.Parameters.Add("@SearchTermCurrency", SqlDbType.VarChar, 500).Value = _SearchTermCurrency
            SqlCmd.Parameters.Add("@CurrentPageCurrency", SqlDbType.Int).Value = _CurrentPageCurrency
            SqlCmd.Parameters.Add("@OrderTermCurrency", SqlDbType.VarChar, 100).Value = _OrderTermCurrency
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Currency_RetrieveBySearch @CurrencyCode,@CurrencyName, @SearchTermCurrency, @CurrentPageCurrency, @OrderTermCurrency"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveCurrencyValueSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@CurrencyCode", SqlDbType.VarChar, 50).Value = _strSearch1Currency
            'SqlCmd.Parameters.Add("@CurrencyName", SqlDbType.VarChar, 50).Value = _strSearch2Currency

            SqlCmd.Parameters.Add("@SearchTermCurrency", SqlDbType.VarChar, 500).Value = _SearchTermCurrency
            SqlCmd.Parameters.Add("@CurrentPageCurrency", SqlDbType.Int).Value = _CurrentPageCurrency
            SqlCmd.Parameters.Add("@OrderTermCurrency", SqlDbType.VarChar, 100).Value = _OrderTermCurrency
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "CurrencyValue_RetrieveBySearch @CurrencyCode, @SearchTermCurrency, @CurrentPageCurrency, @OrderTermCurrency"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveCurrency(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            If _CurrencyCode <> "" Then
                SqlCmd.Parameters.Add("@CurrencyCode", SqlDbType.VarChar, 10).Value = _CurrencyCode
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "Currency_SearchByCode @CurrencyCode"
            Else
                SqlCmd.Parameters.Add("@SearchTermCurrency", SqlDbType.VarChar, 500).Value = _SearchTermCurrency
                SqlCmd.Parameters.Add("@CurrentPageCurrency", SqlDbType.Int).Value = _CurrentPageCurrency
                SqlCmd.Parameters.Add("@OrderTermCurrency", SqlDbType.VarChar, 100).Value = _OrderTermCurrency
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "Currency_RetrieveAll @SearchTermCurrency, @CurrentPageCurrency, @OrderTermCurrency"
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
    Public Function RetrieveCurrencyGroupAllValue(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCurrency
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCurrency
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCurrency
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CurrencyPopUpAllValue_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveCurrencyGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCurrency
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCurrency
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCurrency
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CurrencyPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CheckCurrency(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@CurrencyCode", SqlDbType.VarChar, 50).Value = _CurrencyCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Currency_Check @CurrencyCode"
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
    Public Function RetrieveCurrencys(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            If _CurrencyCode <> "" Then
                SqlCmd.Parameters.Add("@CurrencyCode", SqlDbType.VarChar, 10).Value = _CurrencyCode
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "Currency_SearchByCode @CurrencyCode"
            Else
                SqlCmd.Parameters.Add("@SearchTermCurrency", SqlDbType.VarChar, 500).Value = _SearchTermCurrency
                SqlCmd.Parameters.Add("@CurrentPageCurrency", SqlDbType.Int).Value = _CurrentPageCurrency
                SqlCmd.Parameters.Add("@OrderTermCurrency", SqlDbType.VarChar, 100).Value = _OrderTermCurrency
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "Currency_RetrieveAll @SearchTermCurrency, @CurrentPageCurrency, @OrderTermCurrency"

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
                PkCurrency_MsCurrency = dt.Rows(0).Item("Pk_MsCurrency").ToString
                CurrencyCode = dt.Rows(0).Item("CurrencyCode").ToString
                CurrencyName = dt.Rows(0).Item("CurrencyName").ToString
                DescriptionCurrency = dt.Rows(0).Item("Description").ToString
            End If
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveBankSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@BankName", SqlDbType.VarChar, 10).Value = _strSearch1
            SqlCmd.Parameters.Add("@BankCode", SqlDbType.VarChar, 50).Value = _strSearch2
            'SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.VarChar, 50).Value = _strSearch2

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Bank_RetrieveBySearch @BankCode,@BankName, @SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveBankGroupSearchPopUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "Bank_Search @Code, @Name, @SearchTerm ,@CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveBankMaxfosSearchPopUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "BankMaxfos_Search @Code, @Name, @SearchTerm ,@CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveBankGroupSearchPopUpSupplier(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "BankSupplier_Search @Code, @Name, @SearchTerm ,@CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveBanks(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            If _BankCode <> "" Then
                SqlCmd.Parameters.Add("@BankCode", SqlDbType.VarChar, 10).Value = _BankCode
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "Bank_SearchByCode @BankCode"
            Else
                SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
                SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
                SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "Bank_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveBankByPk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkMsBank
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Bank_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("BankCode")) Then _BankCode = SqlDr("BankCode")
                If Not IsDBNull(SqlDr("BankName")) Then _BankName = SqlDr("BankName")
                If Not IsDBNull(SqlDr("Fk_CoaBank")) Then _FkCOABank = SqlDr("Fk_CoaBank")
                If Not IsDBNull(SqlDr("COACode")) Then _COACodeBank = SqlDr("COACode")
                If Not IsDBNull(SqlDr("COAName")) Then _COANameBank = SqlDr("COAName")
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
    Public Function RetrieveBankGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BankPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function


    Public Function RetrieveBankMaxfosAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BankMaxfosPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function



    Public Function RetrieveBankGroupAllSupplier(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BankPopUpAllSupplier_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CheckBank(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@BankCode", SqlDbType.VarChar, 50).Value = _BankCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Bank_Check @BankCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_MsBank")) Then _Result = SqlDr("Pk_MsBank")
                _PkMsBank = SqlDr("Pk_MsBank")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    'Transaction Type'
    Public Function RetrieveTransTypeSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@TransactionTypeName", SqlDbType.VarChar, 50).Value = _strSearch1TransType
            SqlCmd.Parameters.Add("@TransactionTypeCode", SqlDbType.VarChar, 50).Value = _strSearch2TransType
            'SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.VarChar, 50).Value = _strSearch2

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermTransType
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageTransType
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermTransType
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "TransType_RetrieveBySearch @TransactionTypeCode,@TransactionTypeName, @SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveTransTypes(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            If _TransactionTypeCode <> "" Then
                SqlCmd.Parameters.Add("@TransTypeCode", SqlDbType.VarChar, 10).Value = _TransactionTypeCode
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "TransType_SearchByCode @TransTypeCode"
            Else
                SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermTransType
                SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageTransType
                SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermTransType
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "TransType_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveTransType(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            If _TransactionTypeCode <> "" Then
                SqlCmd.Parameters.Add("@TransactionTypeCode", SqlDbType.VarChar, 10).Value = _TransactionTypeCode
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "TransType_SearchByCode @TransactionTypeCode"
            Else
                SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermTransType
                SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageTransType
                SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermTransType
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "TransType_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function CheckTransType(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@TransactionTypeCode", SqlDbType.VarChar, 50).Value = _Pk_MsTransactionType
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TransType_Check @TransactionTypeCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_MsTransactionType")) Then _Result = SqlDr("Pk_MsTransactionType")
                _Pk_MsTransactionType = SqlDr("Pk_MsTransactionType")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveTransTypeXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsTransactionType
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TransType_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("TransactionTypeCode")) Then _TransactionTypeCode = dr("TransactionTypeCode")
                If Not IsDBNull(dr("TransactionDesc")) Then _TransactionTypeName = dr("TransactionDesc")
                If Not IsDBNull(dr("Type")) Then _TransactionGroup = dr("Type")
                If Not IsDBNull(dr("Transaksi")) Then _Transaction = dr("Transaksi")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveDetilTransactionType(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsTransactionType
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TransType_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    'COA'
    Public Function RetrieveCOASearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1COA
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _strSearch2COA
            SqlCmd.Parameters.Add("@Plant", SqlDbType.VarChar, 50).Value = If(_strSearch3COA = Nothing, "All", _strSearch3COA)
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCOA
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCOA
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCOA
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "COAParameter_RetrieveBySearch @Code,@Name,@Plant,@SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveCOAGrupSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 10).Value = _strSearch1COA
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _strSearch2COA
            SqlCmd.Parameters.Add("@Plant", SqlDbType.VarChar, 50).Value = _strSearch3COA
            'SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.VarChar, 50).Value = _strSearch2

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCOA
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCOA
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCOA
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "COAGrupParameter_RetrieveBySearch @Code,@Name,@Plant, @SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveCOA(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCOA
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCOA
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCOA
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "COAParameter_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveCOAGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCOA
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCOA
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCOA
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "COAParameter_RetrieveAllPOPUp @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveCOAGroupAllPopUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCOA
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCOA
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCOA
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "COAGrupPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveCOAGrup(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            If _COACode <> "" Or _COACode <> Nothing Then
                SqlCmd.Parameters.Add("@COACode", SqlDbType.VarChar, 10).Value = _COACode
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "COAGrupParameter_SearchByCode @COACode"
            Else
                SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCOA
                SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCOA
                SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCOA
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "COAGrupParameter_RetrieveAll @CurrentPage, @OrderTerm"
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

    Public Function CheckCOA(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@COACode", SqlDbType.VarChar, 10).Value = _COACode
            SqlCmd.Parameters.Add("@Plant", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "COAParameter_Check @COACode, @Plant"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("pk_msCOA")) Then _ResultCOA = SqlDr("pk_msCOA")
                _Pk_MsCOA = SqlDr("pk_msCOA")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveCOAs(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            If _COACode <> "" Then
                SqlCmd.Parameters.Add("@COACode", SqlDbType.VarChar, 10).Value = _COACode
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "COAParameter_SearchByCode @COACode"
            Else
                SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCOA
                SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCOA
                SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCOA
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "COAParameter_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"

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
                COACode = dt.Rows(0).Item("COACode").ToString
                COAName = dt.Rows(0).Item("COAName").ToString
                Parent = dt.Rows(0).Item("fk_Parent").ToString
                COALevel = dt.Rows(0).Item("COALevel").ToString
                COAType = dt.Rows(0).Item("COAType").ToString
                COAReport = dt.Rows(0).Item("COAReport").ToString
                PositionCOA = dt.Rows(0).Item("COAPosition").ToString
                BranchCOA = dt.Rows(0).Item("fk_MsBranch").ToString
                CurrencyCOA = dt.Rows(0).Item("fk_msCurrency").ToString
            End If
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveCOAViewXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.VarChar, 10).Value = _Pk_MsCOA
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "COAParameter_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("COACode")) Then _COACode = dr("COACode")
                If Not IsDBNull(dr("COAName")) Then _COAName = dr("COAName")
                If Not IsDBNull(dr("COALevel")) Then _LevelCOA = dr("COALevel")
                If Not IsDBNull(dr("COAType")) Then _COAType = dr("COAType")
                If Not IsDBNull(dr("Fk_Parent")) Then _Fkparent = dr("Fk_Parent")
                If Not IsDBNull(dr("ParentCode")) Then _parent = dr("ParentCode")
                'If Not IsDBNull(dr("Fk_MsCoaGrupChild")) Then _FkCoaChild = dr("Fk_MsCoaGrupChild")
                If Not IsDBNull(dr("COAGrup")) Then _COAGrup = dr("COAGrup")
                If Not IsDBNull(dr("COAReport")) Then _ReportCOA = dr("COAReport")
                If Not IsDBNull(dr("COAPosition")) Then _PositionCOA = dr("COAPosition")
                If Not IsDBNull(dr("Fk_MsBranch")) Then _FkBranch = dr("Fk_MsBranch")
                If Not IsDBNull(dr("BranchName")) Then _BranchCOA = dr("BranchName")
                If Not IsDBNull(dr("Fk_MsCurrency")) Then _FkCurrency = dr("Fk_MsCurrency")
                If Not IsDBNull(dr("CurrencyCode")) Then _CurrencyCOA = dr("CurrencyCode")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveCOAViewbyparent(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.VarChar, 10).Value = Pk_MsCOA
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "COAParameter_RetrieveByParent @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("COACode")) Then _COACode = dr("COACode")
                If Not IsDBNull(dr("COAName")) Then _COAName = dr("COAName")
                If Not IsDBNull(dr("COALevel")) Then _LevelCOA = dr("COALevel")
                If Not IsDBNull(dr("COAType")) Then _COAType = dr("COAType")
                If Not IsDBNull(dr("Fk_Parent")) Then _Fkparent = dr("Fk_Parent")
                If Not IsDBNull(dr("ParentCode")) Then _parent = dr("ParentCode")
                'If Not IsDBNull(dr("Fk_MsCoaGrupChild")) Then _FkCoaChild = dr("Fk_MsCoaGrupChild")
                If Not IsDBNull(dr("COAGrup")) Then _COAGrup = dr("COAGrup")
                If Not IsDBNull(dr("COAReport")) Then _ReportCOA = dr("COAReport")
                If Not IsDBNull(dr("COAPosition")) Then _PositionCOA = dr("COAPosition")
                If Not IsDBNull(dr("Fk_MsBranch")) Then _FkBranch = dr("Fk_MsBranch")
                If Not IsDBNull(dr("BranchName")) Then _BranchCOA = dr("BranchName")
                If Not IsDBNull(dr("Fk_MsCurrency")) Then _FkCurrency = dr("Fk_MsCurrency")
                If Not IsDBNull(dr("CurrencyCode")) Then _CurrencyCOA = dr("CurrencyCode")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveDetilCOA(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsCOA
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "COAParameter_RetrieveByPk @Pk"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveCOAValue(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@COA", SqlDbType.BigInt).Value = _Fkparent
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "COAParamater_RetrieveCOA @COA"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveCOAParameterXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCOA
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCOA
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCOA
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "COAParameter_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveCOAXLSSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 20).Value = _strSearch1COA
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _strSearch2COA
            SqlCmd.Parameters.Add("@Plant", SqlDbType.VarChar, 50).Value = _strSearch3COA
            'SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.VarChar, 50).Value = _strSearch2

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCOA
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCOA
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCOA
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "COAParameter_RetrieveByXLSSearch @Code,@Name,@Plant,@SearchTerm, @CurrentPage,@OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    'Process Cost'
    Public Function RetrieveProcessCostSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ProcessCostCode", SqlDbType.VarChar, 50).Value = _strSearch1ProcessCost
            SqlCmd.Parameters.Add("@ProcessCostName", SqlDbType.VarChar, 50).Value = _strSearch2ProcessCost
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermProcessCost
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageProcessCost
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermProcessCost
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "ProcessCost_RetrieveBySearch @ProcessCostCode,@ProcessCostName,@SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveProcessCostSearchXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ProcessCostCode", SqlDbType.VarChar, 50).Value = _strSearch1ProcessCost
            SqlCmd.Parameters.Add("@ProcessCostName", SqlDbType.VarChar, 50).Value = _strSearch2ProcessCost
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermProcessCost
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageProcessCost
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermProcessCost
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "ProcessCost_RetrieveBySearchXLS @ProcessCostCode,@ProcessCostName,@SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveProcessCosts(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            If _ProcessCostCode <> "" Then
                SqlCmd.Parameters.Add("@ProcessCostCode", SqlDbType.VarChar, 10).Value = _ProcessCostCode
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "ProcessCost_SearchByCode @ProcessCostCode"
            Else
                SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermProcessCost
                SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageProcessCost
                SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermProcessCost
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "ProcessCost_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function CheckProcessCost(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ProcessCostCode", SqlDbType.VarChar, 50).Value = _ProcessCostCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProcessCost_Check @ProcessCostCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_MsProcessCost")) Then _ResultProcessCost = SqlDr("Pk_MsProcessCost")
                _Pk_MsProcessCost = SqlDr("Pk_MsProcessCost")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveProcessCost(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermProcessCost
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageProcessCost
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermProcessCost
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProcessCost_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveProcessCostXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermProcessCost
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageProcessCost
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermProcessCost
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProcessCost_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveProcessCostBypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsProcessCost
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProcessCost_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("ProcessCostCode")) Then _ProcessCostCode = SqlDr("ProcessCostCode")
                If Not IsDBNull(SqlDr("ProcessCostName")) Then _ProcessCostName = SqlDr("ProcessCostName")
                If Not IsDBNull(SqlDr("Value")) Then _ProcessCostValue = SqlDr("Value")
                If Not IsDBNull(SqlDr("DateStart")) Then _ProcessCostDateStart = SqlDr("DateStart")
                If Not IsDBNull(SqlDr("DateEnd")) Then _ProcessCostDateEnd = SqlDr("DateEnd")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveProcessCostGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermProcessCost
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageProcessCost
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermProcessCost
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProcessCostPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    'Process Cost Accounting'
    Public Function RetrieveProcessCostAccSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ProcessCostAccCode", SqlDbType.VarChar, 50).Value = _strSearch1ProcessCostAcc
            SqlCmd.Parameters.Add("@ProcessCostAccName", SqlDbType.VarChar, 50).Value = _strSearch2ProcessCostAcc
            SqlCmd.Parameters.Add("@COACode", SqlDbType.VarChar, 50).Value = _strSearch3ProcessCostAcc
            SqlCmd.Parameters.Add("@COAName", SqlDbType.VarChar, 50).Value = _strSearch4ProcessCostAcc
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermProcessCostAcc
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageProcessCostAcc
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermProcessCostAcc
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "ProcessCostAcc_RetrieveBySearch @ProcessCostAccCode,@ProcessCostAccName,@COACode,@COAName,@SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveProcessCostAccSearchXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ProcessCostAccCode", SqlDbType.VarChar, 50).Value = _strSearch1ProcessCostAcc
            SqlCmd.Parameters.Add("@ProcessCostAccName", SqlDbType.VarChar, 50).Value = _strSearch2ProcessCostAcc
            SqlCmd.Parameters.Add("@COACode", SqlDbType.VarChar, 50).Value = _strSearch3ProcessCostAcc
            SqlCmd.Parameters.Add("@COAName", SqlDbType.VarChar, 50).Value = _strSearch4ProcessCostAcc
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermProcessCostAcc
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageProcessCostAcc
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermProcessCostAcc
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "ProcessCostAcc_RetrieveBySearchXLS @ProcessCostAccCode,@ProcessCostAccName,@COACode,@COAName,@SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CheckProcessCostAcc(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ProcessCostAccCode", SqlDbType.VarChar, 50).Value = _ProcessCostAccCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProcessCostAcc_Check @ProcessCostAccCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_MsProcessCostAcc")) Then _ResultProcessCostAcc = SqlDr("Pk_MsProcessCostAcc")
                _Pk_MsProcessCostAcc = SqlDr("Pk_MsProcessCostAcc")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveProcessCostAcc(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermProcessCostAcc
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageProcessCostAcc
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermProcessCostAcc
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProcessCostAcc_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveProcessCostAccXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermProcessCostAcc
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageProcessCostAcc
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermProcessCostAcc
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProcessCostAcc_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveProcessCostAccBypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsProcessCostAcc
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProcessCostAcc_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("ProcessCostAccCode")) Then _ProcessCostAccCode = SqlDr("ProcessCostAccCode")
                If Not IsDBNull(SqlDr("ProcessCostAccName")) Then _ProcessCostAccName = SqlDr("ProcessCostAccName")
                If Not IsDBNull(SqlDr("Fk_MsCOA")) Then _Fk_MsCOAProcessCostAcc = SqlDr("Fk_MsCOA")
                If Not IsDBNull(SqlDr("CoaCode")) Then _ProcessCostAccCOACode = SqlDr("CoaCode")
                If Not IsDBNull(SqlDr("CoaName")) Then _ProcessCostAccCOAName = SqlDr("CoaName")
                If Not IsDBNull(SqlDr("Value")) Then _ProcessCostAccValue = SqlDr("Value")
                If Not IsDBNull(SqlDr("DateStart")) Then _ProcessCostAccDateStart = SqlDr("DateStart")
                If Not IsDBNull(SqlDr("DateEnd")) Then _ProcessCostAccDateEnd = SqlDr("DateEnd")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveProcessCostAccGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermProcessCostAcc
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageProcessCostAcc
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermProcessCostAcc
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProcessCostAccPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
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
    'Costing

    Public Function CreateMatrixCosting(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@MCCode", SqlDbType.VarChar, 50).Value = _MatrixCode
            SqlCmd.Parameters.Add("@MCYear", SqlDbType.Int).Value = _MatrixYear
            SqlCmd.Parameters.Add("@MCMonth", SqlDbType.VarChar, 50).Value = _MatrixMonth
            SqlCmd.Parameters.Add("@FkPlantMC", SqlDbType.BigInt).Value = _FkPlantMC
            SqlCmd.Parameters.Add("@DescriptionMC", SqlDbType.VarChar, -1).Value = _DescHeaderMC

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByMC
            'SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionMC

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MatrixCosting_Insert @MCCode,@MCYear,@MCMonth,@FkPlantMC,@DescriptionMC,@PIC" ',@PICPosition "

            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkMatrixCosting = SqlDr("Result")

            End While
            SqlDr.Close()

            'If _PkMatrixCosting = 0 Then
            '    Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            'End If

            For i As Integer = 0 To _dtMatrix.Rows.Count - 1
                'If Not String.IsNullOrEmpty(_dtHeaderPV.Rows(i).Item("Fk_TrVendorReceivedHeader").ToString) Then
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkMatrixCosting", SqlDbType.BigInt).Value = _PkMatrixCosting
                SqlCmd.Parameters.Add("@CostingType", SqlDbType.VarChar, 50).Value = _dtMatrix.Rows(i).Item("CostingType").ToString
                SqlCmd.Parameters.Add("@FkCOA", SqlDbType.BigInt).Value = _dtMatrix.Rows(i).Item("Fk_MsCOA").ToString
                If _dtMatrix.Rows(i).Item("PercentageCOA").ToString = "" Then
                    SqlCmd.Parameters.Add("@PercentageCOA", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@PercentageCOA", SqlDbType.Decimal).Value = _dtMatrix.Rows(i).Item("PercentageCOA").ToString
                End If

                If _dtMatrix.Rows(i).Item("WIP1EXPBalok").ToString = "" Then
                    SqlCmd.Parameters.Add("@WIP1EXPBalok", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@WIP1EXPBalok", SqlDbType.Decimal).Value = _dtMatrix.Rows(i).Item("WIP1EXPBalok").ToString
                End If

                If _dtMatrix.Rows(i).Item("WIP2CETAKBalok").ToString = "" Then
                    SqlCmd.Parameters.Add("@WIP2CETAKBalok", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@WIP2CETAKBalok", SqlDbType.Decimal).Value = _dtMatrix.Rows(i).Item("WIP2CETAKBalok").ToString
                End If

                If _dtMatrix.Rows(i).Item("WIP1EXPCetakEPS").ToString = "" Then
                    SqlCmd.Parameters.Add("@WIP1EXPCetakEPS", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@WIP1EXPCetakEPS", SqlDbType.Decimal).Value = _dtMatrix.Rows(i).Item("WIP1EXPCetakEPS").ToString
                End If

                If _dtMatrix.Rows(i).Item("WIP2CETAKCetakEPS").ToString = "" Then
                    SqlCmd.Parameters.Add("@WIP2CETAKCetakEPS", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@WIP2CETAKCetakEPS", SqlDbType.Decimal).Value = _dtMatrix.Rows(i).Item("WIP2CETAKCetakEPS").ToString
                End If

                If _dtMatrix.Rows(i).Item("WIP3PACKCetakEPS").ToString = "" Then
                    SqlCmd.Parameters.Add("@WIP3PACKCetakEPS", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@WIP3PACKCetakEPS", SqlDbType.Decimal).Value = _dtMatrix.Rows(i).Item("WIP3PACKCetakEPS").ToString
                End If


                If _dtMatrix.Rows(i).Item("WIP1AGINGCetakEPP").ToString = "" Then
                    SqlCmd.Parameters.Add("@WIP1AGINGCetakEPP", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@WIP1AGINGCetakEPP", SqlDbType.Decimal).Value = _dtMatrix.Rows(i).Item("WIP1AGINGCetakEPP").ToString
                End If

                If _dtMatrix.Rows(i).Item("WIP2CETAKCetakEPP").ToString = "" Then
                    SqlCmd.Parameters.Add("@WIP2CETAKCetakEPP", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@WIP2CETAKCetakEPP", SqlDbType.Decimal).Value = _dtMatrix.Rows(i).Item("WIP2CETAKCetakEPP").ToString
                End If

                If _dtMatrix.Rows(i).Item("WIP3PACKCetakEPP").ToString = "" Then
                    SqlCmd.Parameters.Add("@WIP3PACKCetakEPP", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@WIP3PACKCetakEPP", SqlDbType.Decimal).Value = _dtMatrix.Rows(i).Item("WIP3PACKCetakEPP").ToString
                End If




                If _dtMatrix.Rows(i).Item("WIPCRAFT").ToString = "" Then
                    SqlCmd.Parameters.Add("@WIPCRAFT", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@WIPCRAFT", SqlDbType.Decimal).Value = _dtMatrix.Rows(i).Item("WIPCRAFT").ToString
                End If

                If _dtMatrix.Rows(i).Item("RECYCLEWIP").ToString = "" Then
                    SqlCmd.Parameters.Add("@RECYCLEWIP", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@RECYCLEWIP", SqlDbType.Decimal).Value = _dtMatrix.Rows(i).Item("RECYCLEWIP").ToString
                End If

                If _dtMatrix.Rows(i).Item("TotalCostingPercent").ToString = "" Then
                    SqlCmd.Parameters.Add("@TotalCostingPercent", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@TotalCostingPercent", SqlDbType.Decimal).Value = _dtMatrix.Rows(i).Item("TotalCostingPercent").ToString
                End If




                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "MatrixCostingDetail_Insert @FkMatrixCosting, @CostingType, @FkCOA,@PercentageCOA,@WIP1EXPBalok,@WIP2CETAKBalok,@WIP1EXPCetakEPS,@WIP2CETAKCetakEPS,@WIP3PACKCetakEPS,@WIP1AGINGCetakEPP,@WIP2CETAKCetakEPP,@WIP3PACKCetakEPP,@WIPCRAFT,@RECYCLEWIP,@TotalCostingPercent"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
                'End If
            Next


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


    'Over Head Cost

    Public Function CreateOverHead(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@OHCode", SqlDbType.VarChar, 50).Value = _OHCode
            SqlCmd.Parameters.Add("@FkDeptOH", SqlDbType.BigInt).Value = _FkDeptOH
            SqlCmd.Parameters.Add("@OHType", SqlDbType.VarChar, 50).Value = _OHType
            SqlCmd.Parameters.Add("@OHAmount", SqlDbType.Decimal).Value = _OHAmount
            SqlCmd.Parameters.Add("@DescHeaderOH", SqlDbType.VarChar, -1).Value = _DescHeaderOH

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByOH
            SqlCmd.Parameters.Add("@FkCOAOH", SqlDbType.BigInt).Value = _FkCOAOH

            'SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionOH


            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OverHeadCost_Insert @OHCode,@FkDeptOH,@OHType, " &
                                  " @OHAmount, @DescHeaderOH, @PIC,@FkCOAOH"

            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            'While SqlDr.Read
            '    If Not IsDBNull(SqlDr("Result")) Then _PkOverHeadCost = SqlDr("Result")

            'End While
            SqlDr.Close()

            'If _PkOverHeadCost = 0 Then
            '    Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            'End If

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
    'Bank Reconciliation

    Public Function CreateBankReconciliation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@BRCode", SqlDbType.VarChar, 50).Value = _BRCode
            SqlCmd.Parameters.Add("@FkBranchBR", SqlDbType.BigInt).Value = _FkBranchBR
            SqlCmd.Parameters.Add("@FkARVoucher", SqlDbType.BigInt).Value = _FkARVoucher
            SqlCmd.Parameters.Add("@TotalReceive", SqlDbType.Decimal).Value = _TotalReceiveBR
            SqlCmd.Parameters.Add("@DescriptionBR", SqlDbType.VarChar, -1).Value = _DescHeaderBR

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByBR
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionBR


            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BankReconciliation_Insert @BRCode,@FkBranchBR,@FkARVoucher, " &
                                  " @TotalReceive, @DescriptionBR, @PIC,@PICPosition"

            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkBankReconciliation = SqlDr("Result")

            End While
            SqlDr.Close()

            If _PkBankReconciliation = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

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


    'AR Voucher
    Public Function CreateARVoucher(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@ARCode", SqlDbType.VarChar, 50).Value = _ARCode
            SqlCmd.Parameters.Add("@ARDate", SqlDbType.DateTime).Value = _ARDate
            SqlCmd.Parameters.Add("@FkBranchAR", SqlDbType.BigInt).Value = _FkBranchAR
            SqlCmd.Parameters.Add("@ReceivableType", SqlDbType.VarChar, 50).Value = _ReceivableType
            SqlCmd.Parameters.Add("@PaymentType", SqlDbType.VarChar, 50).Value = _PaymentTypeAR
            SqlCmd.Parameters.Add("@FkPV", SqlDbType.BigInt).Value = _FkPaymentVoucher
            SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _FkBankAR
            SqlCmd.Parameters.Add("@DocCode", SqlDbType.VarChar, 50).Value = _DocCodeAR
            SqlCmd.Parameters.Add("@DueDate", SqlDbType.DateTime).Value = _DueDateAR
            SqlCmd.Parameters.Add("@TotalReceive", SqlDbType.Decimal).Value = _TotalReceive
            SqlCmd.Parameters.Add("@DescriptionAR", SqlDbType.VarChar, -1).Value = _DescHeaderAR
            SqlCmd.Parameters.Add("@FkSI", SqlDbType.BigInt).Value = _FkSalesInvoice

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByAR
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionAR

            SqlCmd.Parameters.Add("@StampCharged", SqlDbType.Bit).Value = _StampCharged
            SqlCmd.Parameters.Add("@AdminCharged", SqlDbType.Bit).Value = _AdminCharged

            SqlCmd.Parameters.Add("@AdminBankAR", SqlDbType.Decimal).Value = _AdminBankAR

            SqlCmd.Parameters.Add("@AdjustCharged", SqlDbType.Bit).Value = _AdjustCharged
            SqlCmd.Parameters.Add("@SubtotalAR", SqlDbType.Decimal).Value = _SubtotalAR
            SqlCmd.Parameters.Add("@PPNAR", SqlDbType.Decimal).Value = _PPNAR
            SqlCmd.Parameters.Add("@PPNValueAR", SqlDbType.Decimal).Value = _PPNValueAR
            SqlCmd.Parameters.Add("@DPAR", SqlDbType.Decimal).Value = _DownPaymentAR
            SqlCmd.Parameters.Add("@GrandTotalAR", SqlDbType.Decimal).Value = _GrandTotalAR
            SqlCmd.Parameters.Add("@AdjustValue", SqlDbType.Decimal).Value = _AdjustValue
            SqlCmd.Parameters.Add("@AccNoAR", SqlDbType.VarChar, 50).Value = _AccNoAR

            SqlCmd.Parameters.Add("@EFakturAR", SqlDbType.VarChar, 50).Value = _EFakturAR
            SqlCmd.Parameters.Add("@FkCustomerAR", SqlDbType.BigInt).Value = _FkCustomerAR
            SqlCmd.Parameters.Add("@ReceiveDateAR", SqlDbType.DateTime).Value = _ReceiveDateAR
            SqlCmd.Parameters.Add("@StampValueAR", SqlDbType.Decimal).Value = _StampValueAR


            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ReceivableVoucher_Insert @ARCode,@ARDate,@FkBranchAR,@ReceivableType,@PaymentType,@FkPV, " &
                                  " @FkBank, @DocCode, @DueDate,@TotalReceive, @DescriptionAR,@FkSI, @PIC, @PICPosition, " &
                                    " @StampCharged,@AdminCharged,@AdminBankAR,@AdjustCharged,@SubtotalAR,@PPNAR,@PPNValueAR," &
                                    " @DPAR,@GrandTotalAR,@AdjustValue,@AccNoAR,@EFakturAR,@FkCustomerAR,@ReceiveDateAR,@StampValueAR "

            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkReceivableVoucher = SqlDr("Result")

            End While
            SqlDr.Close()

            If _PkReceivableVoucher = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If


            For i As Integer = 0 To _dtSalesInvoiceAR.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkARVoucher", SqlDbType.BigInt).Value = _PkReceivableVoucher
                SqlCmd.Parameters.Add("@FkTrSalesInvoiceHeader", SqlDbType.BigInt).Value = _dtSalesInvoiceAR.Rows(i).Item("Fk_TrSalesInvoiceHeader").ToString
                SqlCmd.Parameters.Add("@SubtotalInvoice", SqlDbType.Decimal).Value = _dtSalesInvoiceAR.Rows(i).Item("SubtotalInvoice").ToString
                SqlCmd.Parameters.Add("@EFakturAR", SqlDbType.VarChar, 50).Value = _dtSalesInvoiceAR.Rows(i).Item("EFakturAR").ToString
                SqlCmd.Parameters.Add("@DescriptionSI", SqlDbType.VarChar, -1).Value = _dtSalesInvoiceAR.Rows(i).Item("DescriptionSI").ToString

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "ReceivableVoucherSI_Insert @FkARVoucher, @FkTrSalesInvoiceHeader, @SubtotalInvoice,@EFakturAR,@DescriptionSI"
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
            SqlConn.Dispose()
            SqlTransc.Dispose()
            SqlCmd.Dispose()
        End Try
    End Function

    'Payment Voucher


    Public Function CreatePaymentVoucher(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PVCode", SqlDbType.VarChar, 50).Value = _PVCode
            SqlCmd.Parameters.Add("@PVDate", SqlDbType.DateTime).Value = _PVDate
            SqlCmd.Parameters.Add("@FkBranchPV", SqlDbType.BigInt).Value = _FkBranchPV
            SqlCmd.Parameters.Add("@PaymentTypePV", SqlDbType.VarChar, 50).Value = _PaymentTypePV
            SqlCmd.Parameters.Add("@FkSupplierPV", SqlDbType.BigInt).Value = _FkSupplierPV
            SqlCmd.Parameters.Add("@DescHeaderPV", SqlDbType.VarChar, -1).Value = _DescHeaderPV
            SqlCmd.Parameters.Add("@DocCode", SqlDbType.VarChar, 50).Value = _DocCode
            SqlCmd.Parameters.Add("@DocDate", SqlDbType.DateTime).Value = _DocDate
            SqlCmd.Parameters.Add("@FkBankPV", SqlDbType.BigInt).Value = _FkBankPV
            SqlCmd.Parameters.Add("@AccNoPV", SqlDbType.VarChar, 50).Value = _AccNoPV
            SqlCmd.Parameters.Add("@ReceiptBy", SqlDbType.VarChar, 50).Value = _ReceiptBy
            SqlCmd.Parameters.Add("@TotalPayment", SqlDbType.Decimal).Value = _TotalPayment
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByPV
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionPV

            SqlCmd.Parameters.Add("@Payment", SqlDbType.VarChar, 50).Value = _Payment
            SqlCmd.Parameters.Add("@FkRequest", SqlDbType.BigInt).Value = _FkRequest
            SqlCmd.Parameters.Add("@FkBankPVAll", SqlDbType.BigInt).Value = _FkBankPVAll
            SqlCmd.Parameters.Add("@AdminBank", SqlDbType.Decimal).Value = _AdminBank
            SqlCmd.Parameters.Add("@DocCodeCash", SqlDbType.VarChar, 100).Value = _DocCodeCash
            SqlCmd.Parameters.Add("@NameCash", SqlDbType.VarChar, 100).Value = _NameCash
            SqlCmd.Parameters.Add("@DateCash", SqlDbType.Date).Value = _DateCash
            SqlCmd.Parameters.Add("@TotalCash", SqlDbType.Decimal).Value = _TotalCash

            SqlCmd.Parameters.Add("@DocCodeCL", SqlDbType.VarChar, 50).Value = _DocCodeCL
            SqlCmd.Parameters.Add("@FkCashLoanPayment", SqlDbType.BigInt).Value = _FkCashLoanPayment
            SqlCmd.Parameters.Add("@FkBankCL", SqlDbType.BigInt).Value = _FkBankCL
            SqlCmd.Parameters.Add("@AccNoCL", SqlDbType.VarChar, 50).Value = _AccNoCL
            SqlCmd.Parameters.Add("@AccNameCL", SqlDbType.VarChar, 100).Value = _AccNameCL
            SqlCmd.Parameters.Add("@DocDateCL", SqlDbType.Date).Value = _DocDateCL
            SqlCmd.Parameters.Add("@TotalCL", SqlDbType.Decimal).Value = _TotalCL

            SqlCmd.Parameters.Add("@DocCodeSalary", SqlDbType.VarChar, 50).Value = _DocCodeSalary
            SqlCmd.Parameters.Add("@FkSalaryPayment", SqlDbType.BigInt).Value = _FkSalaryPayment
            SqlCmd.Parameters.Add("@FkBankSalary", SqlDbType.BigInt).Value = _FkBankSalary
            SqlCmd.Parameters.Add("@AccNoSalary", SqlDbType.VarChar, 50).Value = _AccNoSalary
            SqlCmd.Parameters.Add("@AccNameSalary", SqlDbType.VarChar, 100).Value = _AccNameSalary
            SqlCmd.Parameters.Add("@DocDateSalary", SqlDbType.Date).Value = _DocDateSalary
            SqlCmd.Parameters.Add("@TotalSalary", SqlDbType.Decimal).Value = _TotalSalary


            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentVoucher_Insert @PVCode,@PVDate,@FkBranchPV,@PaymentTypePV,@FkSupplierPV,@DescHeaderPV, " &
                                  " @DocCode, @DocDate, @FkBankPV,@AccNoPV, @ReceiptBy, @TotalPayment, " &
                                  " @PIC, @PICPosition,@Payment,@FkRequest,@FkBankPVAll,@AdminBank,@DocCodeCash,@NameCash," &
                                  " @DateCash,@TotalCash,@DocCodeCL,@FkCashLoanPayment,@FkBankCL,@AccNoCL,@AccNameCL,@DocDateCL," &
                                  " @TotalCL,@DocCodeSalary,@FkSalaryPayment,@FkBankSalary,@AccNoSalary,@AccNameSalary,@DocDateSalary,@TotalSalary"

            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkPaymentVoucher = SqlDr("Result")

            End While
            SqlDr.Close()

            If _PkPaymentVoucher = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            For i As Integer = 0 To _dtVR.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtVR.Rows(i).Item("Pk_TrVendorReceivedGR").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@FkPaymentVoucher", SqlDbType.BigInt).Value = _PkPaymentVoucher
                    SqlCmd.Parameters.Add("@FkVR", SqlDbType.BigInt).Value = _dtVR.Rows(i).Item("Fk_TrVendorReceivedHeader").ToString
                    SqlCmd.Parameters.Add("@FkVRD", SqlDbType.BigInt).Value = _dtVR.Rows(i).Item("Pk_TrVendorReceivedDetail").ToString
                    'SqlCmd.Parameters.Add("@FkVRD", SqlDbType.BigInt).Value = _dtVR.Rows(i).Item("Pk_TrPaymentVoucherDetail").ToString
                    SqlCmd.Parameters.Add("@InvoiceCode", SqlDbType.VarChar, 50).Value = _dtVR.Rows(i).Item("InvoiceGRCode").ToString
                    SqlCmd.Parameters.Add("@InvoiceDate", SqlDbType.Date).Value = _dtVR.Rows(i).Item("InvoiceDate").ToString
                    SqlCmd.Parameters.Add("@DueDateVR", SqlDbType.Date).Value = _dtVR.Rows(i).Item("DueDate").ToString
                    SqlCmd.Parameters.Add("@PaymentValue", SqlDbType.Decimal).Value = _dtVR.Rows(i).Item("TotalAmount").ToString

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "PaymentVoucherDetail_Insert @FkPaymentVoucher, @FkVR, @FkVRD,@InvoiceCode,@InvoiceDate,@DueDateVR,@PaymentValue"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next


            'For i As Integer = 0 To _dtHeaderPetty.Rows.Count - 1
            '    SqlCmd = New SqlCommand
            '    SqlCmd.Transaction = SqlTransc
            '    SqlCmd.Parameters.Add("@FkPaymentVoucher", SqlDbType.BigInt).Value = _PkPaymentVoucher
            '    SqlCmd.Parameters.Add("@FkEmp", SqlDbType.BigInt).Value = _dtHeaderPV.Rows(i).Item("Fk_MsEmployee").ToString
            '    SqlCmd.Parameters.Add("@FkDept", SqlDbType.BigInt).Value = _dtHeaderPV.Rows(i).Item("Fk_MsDepartment").ToString
            '    SqlCmd.Parameters.Add("@FkCOA", SqlDbType.BigInt).Value = _dtHeaderPV.Rows(i).Item("Fk_MsCOA").ToString
            '    SqlCmd.Parameters.Add("@Debet", SqlDbType.Decimal).Value = _dtHeaderPV.Rows(i).Item("Debet").ToString
            '    SqlCmd.Parameters.Add("@DescPetty", SqlDbType.VarChar, 255).Value = _dtHeaderPV.Rows(i).Item("DescriptionPetty").ToString


            '    SqlCmd.CommandType = CommandType.Text
            '    SqlCmd.CommandText = "PaymentVoucherDetailPetty_Insert @FkPaymentVoucher, @FkEmp, @FkDept,@FkCOA,@Debet,@DescPetty"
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
            SqlConn.Dispose()
            SqlTransc.Dispose()
            SqlCmd.Dispose()
        End Try
    End Function


    'Sales Invoice

    Public Function CreateSalesInvoice(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@InvCode", SqlDbType.VarChar, 100).Value = _InvCode
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranchSI
            SqlCmd.Parameters.Add("@SIType", SqlDbType.VarChar, 100).Value = _SIType
            SqlCmd.Parameters.Add("@FkCustomer", SqlDbType.BigInt).Value = _FkCustomerSI
            SqlCmd.Parameters.Add("@PaymentTerm", SqlDbType.VarChar, 50).Value = _PaymentTermSI
            SqlCmd.Parameters.Add("@TermDay", SqlDbType.Int).Value = _TermDaysSI
            SqlCmd.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = _EmailSI
            SqlCmd.Parameters.Add("@NPWP", SqlDbType.VarChar, 100).Value = _NPWPSI
            SqlCmd.Parameters.Add("@AlamatCust", SqlDbType.VarChar, -1).Value = _AlamatCustSI
            SqlCmd.Parameters.Add("@DescHeader", SqlDbType.VarChar, -1).Value = _DescHeader
            SqlCmd.Parameters.Add("@SubtotalSI", SqlDbType.Decimal).Value = _SubtotalSI
            SqlCmd.Parameters.Add("@DiscountSI", SqlDbType.Decimal).Value = _DiscountSI
            SqlCmd.Parameters.Add("@DP", SqlDbType.Decimal).Value = _DownPayment
            SqlCmd.Parameters.Add("@PPNSI", SqlDbType.Decimal).Value = _PPNSI
            SqlCmd.Parameters.Add("@PPNValueSI", SqlDbType.Decimal).Value = _PPNValueSI
            SqlCmd.Parameters.Add("@StampDuty", SqlDbType.Decimal).Value = _StampDuty
            SqlCmd.Parameters.Add("@GrandTotal", SqlDbType.Decimal).Value = _GrandTotalSI
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBySI
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionSI


            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesInvoice_Insert @InvCode,@FkBranch,@SIType,@FkCustomer,@PaymentTerm, " &
                                  " @TermDay, @Email, @NPWP,@AlamatCust, @DescHeader, @SubtotalSI, " &
                                  " @DiscountSI, @DP, @PPNSI,@PPNValueSI,@StampDuty,@GrandTotal,@PIC,@PICPosition"

            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkSalesInvoice = SqlDr("Result")

            End While
            SqlDr.Close()

            If _PkSalesInvoice = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            For i As Integer = 0 To _dtSIHeader.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkTrSalesInvoiceHeader", SqlDbType.BigInt).Value = _PkSalesInvoice
                SqlCmd.Parameters.Add("@MonthEFaktur", SqlDbType.VarChar, 50).Value = _dtSIHeader.Rows(i).Item("MonthEFaktur").ToString
                SqlCmd.Parameters.Add("@OrderedEFaktur", SqlDbType.Int).Value = _dtSIHeader.Rows(i).Item("OrderedEFaktur").ToString

                If _dtSIHeader.Rows(i).Item("Fk_TrDeliveryNote").ToString = 0 Then
                    SqlCmd.Parameters.Add("@FkDN", SqlDbType.BigInt).Value = 0
                    SqlCmd.Parameters.Add("@FkSO", SqlDbType.BigInt).Value = _dtSIHeader.Rows(i).Item("Fk_TrSalesOrder").ToString
                Else
                    SqlCmd.Parameters.Add("@FkDN", SqlDbType.BigInt).Value = _dtSIHeader.Rows(i).Item("Fk_TrDeliveryNote").ToString
                    SqlCmd.Parameters.Add("@FkSO", SqlDbType.BigInt).Value = 0
                End If



                SqlCmd.Parameters.Add("@Total", SqlDbType.Decimal).Value = _dtSIHeader.Rows(i).Item("SubtotalDetail").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "SalesInvoiceDetail_Insert @FkTrSalesInvoiceHeader, @MonthEFaktur, @OrderedEFaktur,@FkDN,@FkSO,@Total"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            'For i As Integer = 0 To _dtSIDetail.Rows.Count - 1
            '    SqlCmd = New SqlCommand
            '    SqlCmd.Transaction = SqlTransc
            '    SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _Pk_MsPurchaseOrder
            '    SqlCmd.Parameters.Add("@FkPurchaseRequest", SqlDbType.BigInt).Value = _dtItem.Rows(i).Item("FK_TrPurchaseRequestHeader").ToString
            '    SqlCmd.Parameters.Add("@FkPurchasePart", SqlDbType.BigInt).Value = _dtItem.Rows(i).Item("Fk_MsPurchasePart").ToString
            '    SqlCmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = _dtItem.Rows(i).Item("Quantity").ToString

            '    If _dtItem.Rows(i).Item("NeededDate").ToString = "" Then
            '        SqlCmd.Parameters.Add("@NeedDate", SqlDbType.DateTime).Value = "2000-01-01 00:00:00"
            '    Else
            '        SqlCmd.Parameters.Add("@NeedDate", SqlDbType.DateTime).Value = _dtItem.Rows(i).Item("NeededDate").ToString
            '    End If
            '    SqlCmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = _dtItem.Rows(i).Item("Price").ToString


            '    If _dtItem.Rows(i).Item("DiscountItem").ToString = "" Then
            '        SqlCmd.Parameters.Add("@DiscountItem", SqlDbType.Decimal).Value = 0
            '    Else
            '        SqlCmd.Parameters.Add("@DiscountItem", SqlDbType.Decimal).Value = _dtItem.Rows(i).Item("DiscountItem").ToString
            '    End If

            '    If _dtItem.Rows(i).Item("ServiceFee").ToString = "" Then
            '        SqlCmd.Parameters.Add("@ServiceFee", SqlDbType.Decimal).Value = 0
            '    Else
            '        SqlCmd.Parameters.Add("@ServiceFee", SqlDbType.Decimal).Value = _dtItem.Rows(i).Item("ServiceFee").ToString
            '    End If

            '    If _dtItem.Rows(i).Item("OtherExpense").ToString = "" Then
            '        SqlCmd.Parameters.Add("@OtherExpense", SqlDbType.Decimal).Value = 0
            '    Else
            '        SqlCmd.Parameters.Add("@OtherExpense", SqlDbType.Decimal).Value = _dtItem.Rows(i).Item("OtherExpense").ToString
            '    End If

            '    SqlCmd.Parameters.Add("@SubTotal", SqlDbType.Decimal).Value = _dtItem.Rows(i).Item("SubTotal").ToString

            '    SqlCmd.Parameters.Add("@Asset", SqlDbType.VarChar, 20).Value = _dtItem.Rows(i).Item("Asset").ToString


            '    SqlCmd.Parameters.Add("@DescriptionDetail", SqlDbType.VarChar, -1).Value = _dtItem.Rows(i).Item("DescriptionDetail").ToString

            '    SqlCmd.CommandType = CommandType.Text
            '    SqlCmd.CommandText = "PurchaseOrderDetail_Insert @FkPurchaseOrder, @FkPurchaseRequest, @FkPurchasePart, @Quantity, @NeedDate, @Price, @DiscountItem,@ServiceFee, @OtherExpense, @SubTotal,@Asset, @DescriptionDetail"
            '    SqlCmd.Connection = SqlConn
            '    SqlCmd.ExecuteNonQuery()
            'Next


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

            SqlConn.Close()
            SqlConn.Dispose()
            SqlTransc.Dispose()
            SqlCmd.Dispose()
        End Try
    End Function






    'Fund Transfer'
    Public Function CreateFundTransfer(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FTCode", SqlDbType.VarChar, 20).Value = _FundTransferCode
            SqlCmd.Parameters.Add("@FTDate", SqlDbType.DateTime).Value = _FundTransferDate
            SqlCmd.Parameters.Add("@FkPlant", SqlDbType.BigInt).Value = _FkPlantFundTransfer
            SqlCmd.Parameters.Add("@TypePayment", SqlDbType.VarChar, 2).Value = _PaymentType
            SqlCmd.Parameters.Add("@DocumentNo", SqlDbType.VarChar, 50).Value = _DocumentNoFundTransfer
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _NoteFundTransfer
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByFundTransfer

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FundTransfer_Insert @FTCode, @FTDate, @FkPlant, @TypePayment, @DocumentNo, @Description, @PIC"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkTrFundTransfer = SqlDr("Result")
            End While
            SqlDr.Close()

            For i As Integer = 0 To _dtFundTransfer.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkFTHeader", SqlDbType.BigInt).Value = _PkTrFundTransfer
                SqlCmd.Parameters.Add("@TypeDetail", SqlDbType.BigInt).Value = _dtFundTransfer.Rows(i).Item("Type").ToString
                SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _dtFundTransfer.Rows(i).Item("FkCurrency").ToString
                SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _dtFundTransfer.Rows(i).Item("FkBank").ToString
                SqlCmd.Parameters.Add("@Amount", SqlDbType.Decimal).Value = _dtFundTransfer.Rows(i).Item("Amount").ToString
                SqlCmd.Parameters.Add("@Rate", SqlDbType.Decimal).Value = _dtFundTransfer.Rows(i).Item("Rate").ToString
                SqlCmd.Parameters.Add("@Total", SqlDbType.Decimal).Value = _dtFundTransfer.Rows(i).Item("TotalAmount").ToString

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "FundTransfer_InsertDetail @FkFTHeader, @TypeDetail, @FkCurrency, @FkBank, @Amount, @Rate, @Total"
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
    'Vendor Received'
    Public Function CreateVendorReceived(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@VRCode", SqlDbType.VarChar, 50).Value = _VendorReceivedCode
            SqlCmd.Parameters.Add("@VRDate", SqlDbType.DateTime).Value = _VendorReceivedDate
            SqlCmd.Parameters.Add("@FkPlant", SqlDbType.BigInt).Value = _FkPlantVendorReceived
            SqlCmd.Parameters.Add("@TypeReceipt", SqlDbType.VarChar, 2).Value = _TypeReceipt
            SqlCmd.Parameters.Add("@FkCurrencyVR", SqlDbType.BigInt).Value = _FkCurrencyVR
            SqlCmd.Parameters.Add("@ValueCurrencyVR", SqlDbType.Decimal, 18, 2).Value = _ValueCurrencyVR
            SqlCmd.Parameters.Add("@FkSupplier", SqlDbType.BigInt).Value = _FkSupplierVendorReceived
            SqlCmd.Parameters.Add("@DueDate", SqlDbType.DateTime).Value = _DueDate
            SqlCmd.Parameters.Add("@PPNVR", SqlDbType.Decimal, 18, 2).Value = _PPNVR
            SqlCmd.Parameters.Add("@PPNValueVR", SqlDbType.Decimal, 18, 2).Value = _PPNValueVR
            SqlCmd.Parameters.Add("@SubTotalVR", SqlDbType.Decimal, 18, 2).Value = _SubTotalVR
            SqlCmd.Parameters.Add("@GrandTotalVR", SqlDbType.Decimal, 18, 2).Value = _GrandTotalVR
            SqlCmd.Parameters.Add("@Total", SqlDbType.Decimal, 18, 2).Value = _TotalAmount
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _DescriptionInvoiceVendor
            SqlCmd.Parameters.Add("@ChkPO", SqlDbType.Bit).Value = _ChkPO
            SqlCmd.Parameters.Add("@ChkInvoice", SqlDbType.Bit).Value = _ChkInvoice
            SqlCmd.Parameters.Add("@ChkSj", SqlDbType.Bit).Value = _ChkSJorFP
            SqlCmd.Parameters.Add("@ChkFP", SqlDbType.Bit).Value = _ChkFP
            SqlCmd.Parameters.Add("@ChkGR", SqlDbType.Bit).Value = _ChkGR
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByVendorReceived
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionVendorReceived

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorReceived_Insert @VRCode, @VRDate, @FkPlant,@TypeReceipt, @FkCurrencyVR,@ValueCurrencyVR, @FkSupplier, @DueDate, @PPNVR, @PPNValueVR, @SubTotalVR, @GrandTotalVR, @Total, @Description,@ChkPO,@ChkInvoice,@ChkSj,@ChkGR, @PIC, @PICPosition,@ChkFP"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkTrVendorReceived = Convert.ToInt64(SqlDr("Result"))
            End While
            SqlDr.Close()

            If _PkTrVendorReceived = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If


            For i As Integer = 0 To _dtVR.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkVRHeader", SqlDbType.BigInt).Value = _PkTrVendorReceived
                SqlCmd.Parameters.Add("@FkPO", SqlDbType.BigInt).Value = Int64.Parse(_dtVR.Rows(i).Item("Fk_PurchaseOrder"))
                SqlCmd.Parameters.Add("@FkGR", SqlDbType.BigInt).Value = Int64.Parse(_dtVR.Rows(i).Item("Fk_GoodReceipt"))
                SqlCmd.Parameters.Add("@Total", SqlDbType.Decimal).Value = Decimal.Parse(_dtVR.Rows(i).Item("TotalAmount"))
                SqlCmd.Parameters.Add("@InvoiceGRCode", SqlDbType.VarChar, 20).Value = _dtVR.Rows(i).Item("InvoiceGRCode").ToString

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "VendorReceivedGR_InsertDetail @FkVRHeader, @FkPO, @FkGR, @InvoiceGRCode,@Total"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            For i As Integer = 0 To _dtInvoiceVR.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkVRHeader", SqlDbType.BigInt).Value = _PkTrVendorReceived
                SqlCmd.Parameters.Add("@InvoiceCode", SqlDbType.VarChar, 20).Value = _dtInvoiceVR.Rows(i).Item("InvoiceCode").ToString
                SqlCmd.Parameters.Add("@InvoiceDate", SqlDbType.Date).Value = _dtInvoiceVR.Rows(i).Item("InvoiceDate").ToString
                SqlCmd.Parameters.Add("@FakturPajak", SqlDbType.VarChar, 20).Value = _dtInvoiceVR.Rows(i).Item("FakturPajak").ToString

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "VendorReceived_InsertDetail @FkVRHeader, @InvoiceCode, @InvoiceDate, @FakturPajak"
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
    'Manual Jurnal

    Public Function CreateManualJurnal(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@MJCode", SqlDbType.VarChar, 50).Value = _ManualJurnalCode
            SqlCmd.Parameters.Add("@MJDate", SqlDbType.DateTime).Value = _ManualJurnaldate
            SqlCmd.Parameters.Add("@FkPlant", SqlDbType.BigInt).Value = _FkPlant
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _DescJurnal
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICJurnal


            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ManualJurnal_Insert @MJCode, @MJDate, @FkPlant,@Description, @PIC"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkManualJurnal = Convert.ToInt64(SqlDr("Result"))
            End While
            SqlDr.Close()

            For i As Integer = 0 To _dtCOA.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkMJCode", SqlDbType.BigInt).Value = _PkManualJurnal
                SqlCmd.Parameters.Add("@FkCOA", SqlDbType.BigInt).Value = _dtCOA.Rows(i).Item("Fk_MsCOA").ToString
                SqlCmd.Parameters.Add("@DrCr", SqlDbType.VarChar, 1).Value = _dtCOA.Rows(i).Item("DrCr").ToString
                SqlCmd.Parameters.Add("@Nilai", SqlDbType.Money).Value = _dtCOA.Rows(i).Item("Nilai").ToString

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "ManualJurnalDetail_Insert @FkMJCode, @FkCOA, @DrCr, @Nilai"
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

    'Department'
    Public Function CreateDepartment(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 10).Value = _DepartmentCode
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _DepartmentName
            SqlCmd.Parameters.Add("@Division", SqlDbType.VarChar, 50).Value = _Division
            SqlCmd.Parameters.Add("@FkCoa", SqlDbType.BigInt).Value = _FKCOADepartment
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 50).Value = _DescriptionDepartment
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByDepartment
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Department_Insert @Code,@Name,@Division,@FkCoa,@Description,@PIC"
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
    Public Function CreateCurrency(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@CurrencyCode", SqlDbType.VarChar, 10).Value = _CurrencyCode
            SqlCmd.Parameters.Add("@CurrencyName", SqlDbType.VarChar, 50).Value = _CurrencyName
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByCurrency
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionCurrency
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Currency_Insert @CurrencyCode,@CurrencyName, @Description, @PIC "
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkCurrency_MsCurrency = SqlDr("Result")
            End While
            SqlDr.Close()

            For i As Integer = 0 To _dtDetailCurrency.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@FKPV", SqlDbType.BigInt).Value = _PkCurrency_MsCurrency
                SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _dtDetailCurrency.Rows(i).Item("Type").ToString()
                SqlCmd.Parameters.Add("@Startdate", SqlDbType.Date).Value = _dtDetailCurrency.Rows(i).Item("StartDate").ToString()
                SqlCmd.Parameters.Add("@EndDate", SqlDbType.Date).Value = _dtDetailCurrency.Rows(i).Item("EndDate").ToString()
                SqlCmd.Parameters.Add("@Rate", SqlDbType.Decimal).Value = _dtDetailCurrency.Rows(i).Item("ValueCurrency").ToString()
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "CurrencyDetil_Insert @FKPV, @Type,@StartDate, @EndDate, @Rate"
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

    Public Function CreateBank(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@BankCode", SqlDbType.VarChar, 50).Value = _BankCode
            SqlCmd.Parameters.Add("@BankName", SqlDbType.VarChar, -1).Value = _BankName
            SqlCmd.Parameters.Add("@FkCOABank", SqlDbType.BigInt).Value = _FkCOABank
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PIC
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 50).Value = _Description
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Bank_Insert @BankCode,@BankName, @FkCOABank, @PIC,@Description" ', @PICBranch, @PICPosition"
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

    'Transaction Type'
    Public Function CreateTransType(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@TransactionTypeCode", SqlDbType.VarChar, 10).Value = _TransactionTypeCode
            SqlCmd.Parameters.Add("@TransactionTypeName", SqlDbType.VarChar, 50).Value = _TransactionTypeName
            SqlCmd.Parameters.Add("@TransactionGroup", SqlDbType.VarChar, 50).Value = _TransactionGroup
            SqlCmd.Parameters.Add("@Transaction", SqlDbType.VarChar, 50).Value = _Transaction
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByTransType
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TransType_Insert @TransactionTypeCode,@TransactionTypeName,@TransactionGroup,@Transaction,@PIC"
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
    'COA'
    Public Function CreateCOA(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        'Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@COACode", SqlDbType.VarChar, 10).Value = _COACode
            SqlCmd.Parameters.Add("@COAName", SqlDbType.VarChar, 50).Value = _COAName
            SqlCmd.Parameters.Add("@COALevel", SqlDbType.Int).Value = _LevelCOA
            SqlCmd.Parameters.Add("@COAType", SqlDbType.VarChar, 50).Value = _COAType
            SqlCmd.Parameters.Add("@Parent", SqlDbType.BigInt).Value = _Fkparent
            'SqlCmd.Parameters.Add("@COAGroup", SqlDbType.BigInt).Value = _FkCoaChild
            SqlCmd.Parameters.Add("@COAGrup", SqlDbType.VarChar, 50).Value = _COAGrup
            SqlCmd.Parameters.Add("@COAReport", SqlDbType.VarChar, 50).Value = _ReportCOA
            SqlCmd.Parameters.Add("@COAPosition", SqlDbType.VarChar, 1).Value = _PositionCOA
            SqlCmd.Parameters.Add("@COABranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@COACurrency", SqlDbType.BigInt).Value = _FkCurrency
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByCOA
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "COAParameter_Insert @COACode,@COAName,@COALevel,@COAType,@Parent,@COAGrup,@COAReport,@COAPosition,@COABranch,@COACurrency,@PIC"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()
            'SqlDr = SqlCmd.ExecuteReader()

            'While SqlDr.Read
            '    If Not IsDBNull(SqlDr("Result")) Then _Pk_MsCOA = SqlDr("Result")
            'End While

            'SqlDr.Close()

            'For i As Integer = 0 To _dtGrup.Rows.Count - 1
            '    If Not String.IsNullOrEmpty(_dtGrup.Rows(i).Item("GrupCode").ToString) Then
            '        SqlCmd.Parameters.Clear()
            '        SqlCmd.Parameters.Add("@FkCOA", SqlDbType.BigInt).Value = Pk_MsCOA
            '        SqlCmd.Parameters.Add("@GrupCode", SqlDbType.VarChar, 10).Value = _dtGrup.Rows(i).Item("GrupCode").ToString
            '        SqlCmd.Parameters.Add("@GrupName", SqlDbType.VarChar, 50).Value = _dtGrup.Rows(i).Item("GrupName").ToString
            '        SqlCmd.CommandType = CommandType.Text
            '        SqlCmd.CommandText = "COAParameterGrupDetil_Insert @FkCOA,@GrupCode, @GrupName"
            '        SqlCmd.Connection = SqlConn
            '        SqlDr = SqlCmd.ExecuteReader()

            '        While SqlDr.Read
            '            If Not IsDBNull(SqlDr("Result1")) Then fk_MsCoaGrup = SqlDr("Result1")
            '        End While

            '        SqlDr.Close()
            '    End If

            'Next
            'If _GrupChild = True Then
            '    For i As Integer = 0 To _dtGrupChild.Rows.Count - 1
            '        If Not String.IsNullOrEmpty(_dtGrupChild.Rows(i).Item("GrupChildCode").ToString) Then
            '            SqlCmd.Parameters.Clear()
            '            SqlCmd.Parameters.Add("@Fk_MsCOAGrup", SqlDbType.BigInt).Value = fk_MsCoaGrup
            '            SqlCmd.Parameters.Add("@GrupChildCode", SqlDbType.VarChar, 10).Value = _dtGrupChild.Rows(i).Item("GrupChildCode").ToString
            '            SqlCmd.Parameters.Add("@GrupChildName", SqlDbType.VarChar, 50).Value = _dtGrupChild.Rows(i).Item("GrupChildName").ToString
            '            SqlCmd.CommandType = CommandType.Text
            '            SqlCmd.CommandText = "COAParameterGrupChildDetil_Insert @Fk_MsCOAGrup ,@GrupChildCode,@GrupChildName"
            '            SqlCmd.Connection = SqlConn
            '            SqlCmd.ExecuteNonQuery()
            '        End If
            '    Next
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

    'Process Cost'
    Public Function CreateProcessCost(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        'Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@ProcessCostCode", SqlDbType.VarChar, 20).Value = _ProcessCostCode
            SqlCmd.Parameters.Add("@ProcessCostName", SqlDbType.VarChar, 50).Value = _ProcessCostName
            SqlCmd.Parameters.Add("@Value", SqlDbType.Decimal).Value = _ProcessCostValue
            SqlCmd.Parameters.Add("@DateStart", SqlDbType.Date).Value = _ProcessCostDateStart
            SqlCmd.Parameters.Add("@DateEnd", SqlDbType.Date).Value = _ProcessCostDateEnd
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByProcessCost
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProcessCost_Insert @ProcessCostCode,@ProcessCostName,@Value,@DateStart,@DateEnd,@PIC" ', @PICBranch, @PICPosition"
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

    'Process Cost Accounting'
    Public Function CreateProcessCostAcc(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        'Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@ProcessCostAccCode", SqlDbType.VarChar, 20).Value = _ProcessCostAccCode
            SqlCmd.Parameters.Add("@ProcessCostAccName", SqlDbType.VarChar, 50).Value = _ProcessCostAccName
            SqlCmd.Parameters.Add("@COA", SqlDbType.BigInt).Value = _Fk_MsCOAProcessCostAcc
            SqlCmd.Parameters.Add("@Value", SqlDbType.Decimal).Value = _ProcessCostAccValue
            SqlCmd.Parameters.Add("@DateStart", SqlDbType.Date).Value = _ProcessCostAccDateStart
            SqlCmd.Parameters.Add("@DateEnd", SqlDbType.Date).Value = _ProcessCostAccDateEnd
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByProcessCostAcc
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProcessCostAcc_Insert @ProcessCostAccCode,@ProcessCostAccName,@COA,@Value,@DateStart,@DateEnd,@PIC" ', @PICBranch, @PICPosition"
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

    'Costing

    Public Function ClosingMO(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try

            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkMatrixCosting
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByMC
            SqlCmd.Parameters.Add("@FkPlant", SqlDbType.VarChar, 50).Value = _FkPlantMC


            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MOCostingActualClosing @Pk,@PIC,@FkPlant"

            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()
            SqlDr = SqlCmd.ExecuteReader

            'While SqlDr.Read
            '    If Not IsDBNull(SqlDr("Result")) Then _PkSalesInvoice = SqlDr("Result")
            'End While
            SqlDr.Close()

            'If _PkSalesInvoice = 0 Then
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

    Public Function EditMatrixCosting(ByRef strErrorMessage As String) As Boolean

        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try

            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkMatrixCosting
            SqlCmd.Parameters.Add("@MCYear", SqlDbType.BigInt).Value = _MatrixYear
            SqlCmd.Parameters.Add("@FkPlantMC", SqlDbType.BigInt).Value = _FkPlantMC
            SqlCmd.Parameters.Add("@MCMonth", SqlDbType.VarChar, 50).Value = _MatrixMonth
            SqlCmd.Parameters.Add("@DescriptionMC", SqlDbType.VarChar, -1).Value = _DescHeaderMC
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByMC

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MatrixCosting_Edit @Pk, @MCYear,@FkPlantMC,@MCMonth,@DescriptionMC,@PIC"

            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkMatrixCosting = SqlDr("Result")
            End While
            SqlDr.Close()

            'If _PkPaymentVoucher = 0 Then
            '    Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            'End If


            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkMatrixCosting", SqlDbType.BigInt).Value = _PkMatrixCosting
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MatrixCostingDetail_Delete @FkMatrixCosting"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtMatrix.Rows.Count - 1
                'If Not String.IsNullOrEmpty(_dtHeaderPV.Rows(i).Item("Fk_TrVendorReceivedHeader").ToString) Then
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkMatrixCosting", SqlDbType.BigInt).Value = _PkMatrixCosting
                SqlCmd.Parameters.Add("@CostingType", SqlDbType.VarChar, 50).Value = _dtMatrix.Rows(i).Item("CostingType").ToString
                SqlCmd.Parameters.Add("@FkCOA", SqlDbType.BigInt).Value = _dtMatrix.Rows(i).Item("Fk_MsCOA").ToString
                If _dtMatrix.Rows(i).Item("PercentageCOA").ToString = "" Then
                    SqlCmd.Parameters.Add("@PercentageCOA", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@PercentageCOA", SqlDbType.Decimal).Value = _dtMatrix.Rows(i).Item("PercentageCOA").ToString
                End If

                If _dtMatrix.Rows(i).Item("WIP1EXPBalok").ToString = "" Then
                    SqlCmd.Parameters.Add("@WIP1EXPBalok", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@WIP1EXPBalok", SqlDbType.Decimal).Value = _dtMatrix.Rows(i).Item("WIP1EXPBalok").ToString
                End If

                If _dtMatrix.Rows(i).Item("WIP2CETAKBalok").ToString = "" Then
                    SqlCmd.Parameters.Add("@WIP2CETAKBalok", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@WIP2CETAKBalok", SqlDbType.Decimal).Value = _dtMatrix.Rows(i).Item("WIP2CETAKBalok").ToString
                End If

                If _dtMatrix.Rows(i).Item("WIP1EXPCetakEPS").ToString = "" Then
                    SqlCmd.Parameters.Add("@WIP1EXPCetakEPS", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@WIP1EXPCetakEPS", SqlDbType.Decimal).Value = _dtMatrix.Rows(i).Item("WIP1EXPCetakEPS").ToString
                End If

                If _dtMatrix.Rows(i).Item("WIP2CETAKCetakEPS").ToString = "" Then
                    SqlCmd.Parameters.Add("@WIP2CETAKCetakEPS", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@WIP2CETAKCetakEPS", SqlDbType.Decimal).Value = _dtMatrix.Rows(i).Item("WIP2CETAKCetakEPS").ToString
                End If

                If _dtMatrix.Rows(i).Item("WIP3PACKCetakEPS").ToString = "" Then
                    SqlCmd.Parameters.Add("@WIP3PACKCetakEPS", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@WIP3PACKCetakEPS", SqlDbType.Decimal).Value = _dtMatrix.Rows(i).Item("WIP3PACKCetakEPS").ToString
                End If


                If _dtMatrix.Rows(i).Item("WIP1AGINGCetakEPP").ToString = "" Then
                    SqlCmd.Parameters.Add("@WIP1AGINGCetakEPP", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@WIP1AGINGCetakEPP", SqlDbType.Decimal).Value = _dtMatrix.Rows(i).Item("WIP1AGINGCetakEPP").ToString
                End If

                If _dtMatrix.Rows(i).Item("WIP2CETAKCetakEPP").ToString = "" Then
                    SqlCmd.Parameters.Add("@WIP2CETAKCetakEPP", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@WIP2CETAKCetakEPP", SqlDbType.Decimal).Value = _dtMatrix.Rows(i).Item("WIP2CETAKCetakEPP").ToString
                End If

                If _dtMatrix.Rows(i).Item("WIP3PACKCetakEPP").ToString = "" Then
                    SqlCmd.Parameters.Add("@WIP3PACKCetakEPP", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@WIP3PACKCetakEPP", SqlDbType.Decimal).Value = _dtMatrix.Rows(i).Item("WIP3PACKCetakEPP").ToString
                End If




                If _dtMatrix.Rows(i).Item("WIPCRAFT").ToString = "" Then
                    SqlCmd.Parameters.Add("@WIPCRAFT", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@WIPCRAFT", SqlDbType.Decimal).Value = _dtMatrix.Rows(i).Item("WIPCRAFT").ToString
                End If

                If _dtMatrix.Rows(i).Item("RECYCLEWIP").ToString = "" Then
                    SqlCmd.Parameters.Add("@RECYCLEWIP", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@RECYCLEWIP", SqlDbType.Decimal).Value = _dtMatrix.Rows(i).Item("RECYCLEWIP").ToString
                End If

                If _dtMatrix.Rows(i).Item("TotalCostingPercent").ToString = "" Then
                    SqlCmd.Parameters.Add("@TotalCostingPercent", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@TotalCostingPercent", SqlDbType.Decimal).Value = _dtMatrix.Rows(i).Item("TotalCostingPercent").ToString
                End If




                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "MatrixCostingDetail_Insert @FkMatrixCosting, @CostingType, @FkCOA,@PercentageCOA,@WIP1EXPBalok,@WIP2CETAKBalok,@WIP1EXPCetakEPS,@WIP2CETAKCetakEPS,@WIP3PACKCetakEPS,@WIP1AGINGCetakEPP,@WIP2CETAKCetakEPP,@WIP3PACKCetakEPP,@WIPCRAFT,@RECYCLEWIP,@TotalCostingPercent"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
                'End If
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

    'Over Head

    Public Function EditOverHead(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkOverHeadCost
            SqlCmd.Parameters.Add("@FkDeptOH", SqlDbType.BigInt).Value = _FkDeptOH
            SqlCmd.Parameters.Add("@OHType", SqlDbType.VarChar, 50).Value = _OHType
            SqlCmd.Parameters.Add("@OHAmount", SqlDbType.Decimal).Value = _OHAmount
            SqlCmd.Parameters.Add("@DescHeaderOH", SqlDbType.VarChar, -1).Value = _DescHeaderOH
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByOH
            SqlCmd.Parameters.Add("@FkCOAOH", SqlDbType.BigInt).Value = _FkCOAOH

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OverHeadCost_Edit @Pk, @FkDeptOH, @OHType, @OHAmount,@DescHeaderOH,@PIC,@FkCOAOH"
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

    'Bank Reconciliation

    Public Function EditBankReconciliation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try

            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkBankReconciliation
            SqlCmd.Parameters.Add("@FkBranchBR", SqlDbType.BigInt).Value = _FkBranchBR
            SqlCmd.Parameters.Add("@FkARVoucher", SqlDbType.BigInt).Value = _FkARVoucher
            SqlCmd.Parameters.Add("@TotalReceive", SqlDbType.Decimal).Value = _TotalReceiveBR
            SqlCmd.Parameters.Add("@DescriptionBR", SqlDbType.VarChar, -1).Value = _DescHeaderBR

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByBR
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionBR


            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BankReconciliation_Edit @Pk, @FkBranchBR,@FkARVoucher,@TotalReceive,@DescriptionBR, " &
                                  " @PIC, @PICPosition"


            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkBankReconciliation = SqlDr("Result")
            End While
            SqlDr.Close()

            If _PkBankReconciliation = 0 Then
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



    'AR Voucher

    Public Function EditARVoucher(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try

            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkReceivableVoucher
            SqlCmd.Parameters.Add("@ARDate", SqlDbType.DateTime).Value = _ARDate
            SqlCmd.Parameters.Add("@FkBranchAR", SqlDbType.BigInt).Value = _FkBranchAR
            SqlCmd.Parameters.Add("@ReceivableType", SqlDbType.VarChar, 50).Value = _ReceivableType
            SqlCmd.Parameters.Add("@PaymentType", SqlDbType.VarChar, 50).Value = _PaymentTypeAR
            SqlCmd.Parameters.Add("@FkPV", SqlDbType.BigInt).Value = _FkPaymentVoucher
            SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _FkBankAR
            SqlCmd.Parameters.Add("@DocCode", SqlDbType.VarChar, 50).Value = _DocCodeAR
            SqlCmd.Parameters.Add("@DueDate", SqlDbType.DateTime).Value = _DueDateAR
            SqlCmd.Parameters.Add("@TotalReceive", SqlDbType.Decimal).Value = _TotalReceive
            SqlCmd.Parameters.Add("@DescriptionAR", SqlDbType.VarChar, -1).Value = _DescHeaderAR
            SqlCmd.Parameters.Add("@FkSI", SqlDbType.BigInt).Value = _FkSalesInvoice

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByAR
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionAR

            SqlCmd.Parameters.Add("@StampCharged", SqlDbType.Bit).Value = _StampCharged
            SqlCmd.Parameters.Add("@AdminCharged", SqlDbType.Bit).Value = _AdminCharged

            SqlCmd.Parameters.Add("@AdminBankAR", SqlDbType.Decimal).Value = _AdminBankAR

            SqlCmd.Parameters.Add("@AdjustCharged", SqlDbType.Bit).Value = _AdjustCharged
            SqlCmd.Parameters.Add("@SubtotalAR", SqlDbType.Decimal).Value = _SubtotalAR
            SqlCmd.Parameters.Add("@PPNAR", SqlDbType.Decimal).Value = _PPNAR
            SqlCmd.Parameters.Add("@PPNValueAR", SqlDbType.Decimal).Value = _PPNValueAR
            SqlCmd.Parameters.Add("@DPAR", SqlDbType.Decimal).Value = _DownPaymentAR
            SqlCmd.Parameters.Add("@GrandTotalAR", SqlDbType.Decimal).Value = _GrandTotalAR
            SqlCmd.Parameters.Add("@AdjustValue", SqlDbType.Decimal).Value = _AdjustValue
            SqlCmd.Parameters.Add("@AccNoAR", SqlDbType.VarChar, 50).Value = _AccNoAR

            SqlCmd.Parameters.Add("@EFakturAR", SqlDbType.VarChar, 50).Value = _EFakturAR
            SqlCmd.Parameters.Add("@FkCustomerAR", SqlDbType.BigInt).Value = _FkCustomerAR
            SqlCmd.Parameters.Add("@ReceiveDateAR", SqlDbType.DateTime).Value = _ReceiveDateAR
            SqlCmd.Parameters.Add("@StampValueAR", SqlDbType.Decimal).Value = _StampValueAR

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ReceivableVoucher_Edit @Pk, @ARDate ,@FkBranchAR,@ReceivableType,@PaymentType,@FkPV, " &
                                  " @FkBank, @DocCode, @DueDate,@TotalReceive, @DescriptionAR,@FkSI, @PIC, @PICPosition, " &
                                    " @StampCharged,@AdminCharged,@AdminBankAR,@AdjustCharged,@SubtotalAR,@PPNAR,@PPNValueAR," &
                                    " @DPAR,@GrandTotalAR,@AdjustValue,@AccNoAR,@EFakturAR,@FkCustomerAR,@ReceiveDateAR,@StampValueAR "


            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkReceivableVoucher = SqlDr("Result")
            End While
            SqlDr.Close()

            If _PkReceivableVoucher = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If


            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkARVoucher", SqlDbType.BigInt).Value = _PkReceivableVoucher
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ReceivableVoucherSI_Delete @FkARVoucher"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            If _dtSalesInvoiceAR.Rows.Count > 2 Then
                'For i As Integer = 0 To _dtSalesInvoiceAR.Rows.Count - 1
                '    SqlCmd = New SqlCommand
                '    SqlCmd.Transaction = SqlTransc
                '    SqlCmd.Parameters.Add("@FkARVoucher", SqlDbType.BigInt).Value = _PkReceivableVoucher
                '    SqlCmd.Parameters.Add("@FkTrSalesInvoiceHeader", SqlDbType.BigInt).Value = _dtSalesInvoiceAR.Rows(i).Item("Fk_TrSalesInvoiceHeader").ToString
                '    SqlCmd.Parameters.Add("@SubtotalInvoice", SqlDbType.Decimal).Value = _dtSalesInvoiceAR.Rows(i).Item("SubtotalInvoice").ToString
                '    SqlCmd.Parameters.Add("@DescriptionSI", SqlDbType.VarChar, -1).Value = _dtSalesInvoiceAR.Rows(i).Item("DescriptionSI").ToString

                For i As Integer = 0 To _dtSalesInvoiceAR.Rows.Count - 1
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@FkARVoucher", SqlDbType.BigInt).Value = _PkReceivableVoucher
                    SqlCmd.Parameters.Add("@FkTrSalesInvoiceHeader", SqlDbType.BigInt).Value = _dtSalesInvoiceAR.Rows(i).Item("Fk_TrSalesInvoiceHeader")
                    SqlCmd.Parameters.Add("@SubtotalInvoice", SqlDbType.Decimal).Value = _dtSalesInvoiceAR.Rows(i).Item("SubtotalInvoice")
                    SqlCmd.Parameters.Add("@EFakturAR", SqlDbType.Decimal).Value = _dtSalesInvoiceAR.Rows(i).Item("EFakturAR")
                    SqlCmd.Parameters.Add("@DescriptionSI", SqlDbType.VarChar, -1).Value = _dtSalesInvoiceAR.Rows(i).Item("DescriptionSI").ToString

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "ReceivableVoucherSI_Insert @FkARVoucher, @FkTrSalesInvoiceHeader, @SubtotalInvoice,@EFakturAR,@DescriptionSI"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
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

    Public Function ClearedReceivableVoucher(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkReceivableVoucher
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByAR
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionAR
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ReceivableVoucher_Cleared @Pk, @PIC, @PICPosition"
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



    Public Function GeneratedVATReceivableVoucher(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkReceivableVoucher
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByAR
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionAR
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ReceivableVoucher_GeneratedVAT @Pk, @PIC, @PICPosition"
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



    'Payment Voucher

    Public Function EditPaymentVoucher(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try

            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkPaymentVoucher

            SqlCmd.Parameters.Add("@PVCode", SqlDbType.VarChar, 50).Value = _PVCode
            SqlCmd.Parameters.Add("@PVDate", SqlDbType.DateTime).Value = _PVDate
            SqlCmd.Parameters.Add("@FkBranchPV", SqlDbType.BigInt).Value = _FkBranchPV
            SqlCmd.Parameters.Add("@PaymentTypePV", SqlDbType.VarChar, 50).Value = _PaymentTypePV
            SqlCmd.Parameters.Add("@FkSupplierPV", SqlDbType.BigInt).Value = _FkSupplierPV
            SqlCmd.Parameters.Add("@DescHeaderPV", SqlDbType.VarChar, -1).Value = _DescHeaderPV
            SqlCmd.Parameters.Add("@DocCode", SqlDbType.VarChar, 50).Value = _DocCode
            SqlCmd.Parameters.Add("@DocDate", SqlDbType.DateTime).Value = _DocDate
            SqlCmd.Parameters.Add("@FkBankPV", SqlDbType.BigInt).Value = _FkBankPV
            SqlCmd.Parameters.Add("@AccNoPV", SqlDbType.VarChar, 50).Value = _AccNoPV
            SqlCmd.Parameters.Add("@ReceiptBy", SqlDbType.VarChar, 50).Value = _ReceiptBy
            SqlCmd.Parameters.Add("@TotalPayment", SqlDbType.Decimal).Value = _TotalPayment
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByPV
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionPV

            SqlCmd.Parameters.Add("@Payment", SqlDbType.VarChar, 50).Value = _Payment
            SqlCmd.Parameters.Add("@FkRequest", SqlDbType.BigInt).Value = _FkRequest
            SqlCmd.Parameters.Add("@FkBankPVAll", SqlDbType.BigInt).Value = _FkBankPVAll
            SqlCmd.Parameters.Add("@AdminBank", SqlDbType.Decimal).Value = _AdminBank
            SqlCmd.Parameters.Add("@DocCodeCash", SqlDbType.VarChar, 100).Value = _DocCodeCash
            SqlCmd.Parameters.Add("@NameCash", SqlDbType.VarChar, 100).Value = _NameCash
            SqlCmd.Parameters.Add("@DateCash", SqlDbType.Date).Value = _DateCash
            SqlCmd.Parameters.Add("@TotalCash", SqlDbType.Decimal).Value = _TotalCash

            SqlCmd.Parameters.Add("@DocCodeCL", SqlDbType.VarChar, 50).Value = _DocCodeCL
            SqlCmd.Parameters.Add("@FkCashLoanPayment", SqlDbType.BigInt).Value = _FkCashLoanPayment
            SqlCmd.Parameters.Add("@FkBankCL", SqlDbType.BigInt).Value = _FkBankCL
            SqlCmd.Parameters.Add("@AccNoCL", SqlDbType.VarChar, 50).Value = _AccNoCL
            SqlCmd.Parameters.Add("@AccNameCL", SqlDbType.VarChar, 100).Value = _AccNameCL
            SqlCmd.Parameters.Add("@DocDateCL", SqlDbType.Date).Value = _DocDateCL
            SqlCmd.Parameters.Add("@TotalCL", SqlDbType.Decimal).Value = _TotalCL

            SqlCmd.Parameters.Add("@DocCodeSalary", SqlDbType.VarChar, 50).Value = _DocCodeSalary
            SqlCmd.Parameters.Add("@FkSalaryPayment", SqlDbType.BigInt).Value = _FkSalaryPayment
            SqlCmd.Parameters.Add("@FkBankSalary", SqlDbType.BigInt).Value = _FkBankSalary
            SqlCmd.Parameters.Add("@AccNoSalary", SqlDbType.VarChar, 50).Value = _AccNoSalary
            SqlCmd.Parameters.Add("@AccNameSalary", SqlDbType.VarChar, 100).Value = _AccNameSalary
            SqlCmd.Parameters.Add("@DocDateSalary", SqlDbType.Date).Value = _DocDateSalary
            SqlCmd.Parameters.Add("@TotalSalary", SqlDbType.Decimal).Value = _TotalSalary



            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentVoucher_Edit @Pk, @PVCode,@PVDate,@FkBranchPV,@PaymentTypePV,@FkSupplierPV,@DescHeaderPV, " &
                                  " @DocCode, @DocDate, @FkBankPV,@AccNoPV, @ReceiptBy, @TotalPayment, " &
                                  " @PIC, @PICPosition,@Payment,@FkRequest,@FkBankPVAll,@AdminBank,@DocCodeCash,@NameCash," &
                                  " @DateCash,@TotalCash,@DocCodeCL,@FkCashLoanPayment,@FkBankCL,@AccNoCL,@AccNameCL,@DocDateCL," &
                                  " @TotalCL,@DocCodeSalary,@FkSalaryPayment,@FkBankSalary,@AccNoSalary,@AccNameSalary,@DocDateSalary,@TotalSalary"


            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkPaymentVoucher = SqlDr("Result")
            End While
            SqlDr.Close()

            If _PkPaymentVoucher = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkPaymentVoucher", SqlDbType.BigInt).Value = _PkPaymentVoucher
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentVoucherDetail_Delete @FkPaymentVoucher"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtHeaderPV.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtHeaderPV.Rows(i).Item("Fk_TrVendorReceivedHeader").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@FkPaymentVoucher", SqlDbType.BigInt).Value = _PkPaymentVoucher
                    SqlCmd.Parameters.Add("@FkVR", SqlDbType.BigInt).Value = _dtHeaderPV.Rows(i).Item("Fk_TrVendorReceivedHeader").ToString
                    SqlCmd.Parameters.Add("@FkVRD", SqlDbType.BigInt).Value = _dtHeaderPV.Rows(i).Item("Pk_TrPaymentVoucherDetail").ToString
                    SqlCmd.Parameters.Add("@InvoiceCode", SqlDbType.VarChar, 50).Value = _dtHeaderPV.Rows(i).Item("InvoiceCode").ToString
                    SqlCmd.Parameters.Add("@InvoiceDate", SqlDbType.Date).Value = _dtHeaderPV.Rows(i).Item("InvoiceDate").ToString
                    SqlCmd.Parameters.Add("@DueDateVR", SqlDbType.Date).Value = _dtHeaderPV.Rows(i).Item("DueDate").ToString
                    SqlCmd.Parameters.Add("@PaymentValue", SqlDbType.Decimal).Value = _dtHeaderPV.Rows(i).Item("TotalAmount").ToString

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "PaymentVoucherDetail_Insert @FkPaymentVoucher, @FkVR, @FkVRD,@InvoiceCode,@InvoiceDate,@DueDateVR,@PaymentValue"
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


    Public Function ClearedPaymentVoucher(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkPaymentVoucher
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByPV
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionPV
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentVoucher_Cleared @Pk, @PIC, @PICPosition"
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


    'Sales Invoice
    Public Function EditSalesInvoiceCollector(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try

            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkSalesInvoice
            SqlCmd.Parameters.Add("@InvDelDate", SqlDbType.Date).Value = _InvDelDate
            SqlCmd.Parameters.Add("@Sender", SqlDbType.VarChar, 100).Value = _Sender
            SqlCmd.Parameters.Add("@InvRecDate", SqlDbType.Date).Value = _InvRecDate
            SqlCmd.Parameters.Add("@InvRecRef", SqlDbType.VarChar, 100).Value = _InvRecRef
            SqlCmd.Parameters.Add("@DueDate", SqlDbType.Date).Value = _DueDateSI



            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesInvoice_EditCollector @Pk,@InvDelDate,@Sender,@InvRecDate,@InvRecRef,@DueDate"

            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()
            SqlDr = SqlCmd.ExecuteReader

            'While SqlDr.Read
            '    If Not IsDBNull(SqlDr("Result")) Then _PkSalesInvoice = SqlDr("Result")
            'End While
            SqlDr.Close()

            'If _PkSalesInvoice = 0 Then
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

    Public Function EditSalesInvoice(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try

            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkSalesInvoice
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranchSI
            SqlCmd.Parameters.Add("@SIType", SqlDbType.VarChar, 100).Value = _SIType
            SqlCmd.Parameters.Add("@FkCustomer", SqlDbType.BigInt).Value = _FkCustomerSI
            SqlCmd.Parameters.Add("@PaymentTerm", SqlDbType.VarChar, 50).Value = _PaymentTermSI
            SqlCmd.Parameters.Add("@TermDay", SqlDbType.Int).Value = _TermDaysSI
            SqlCmd.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = _EmailSI
            SqlCmd.Parameters.Add("@NPWP", SqlDbType.VarChar, 100).Value = _NPWPSI
            SqlCmd.Parameters.Add("@AlamatCust", SqlDbType.VarChar, -1).Value = _AlamatCustSI
            SqlCmd.Parameters.Add("@DescHeader", SqlDbType.VarChar, -1).Value = _DescHeader
            SqlCmd.Parameters.Add("@SubtotalSI", SqlDbType.Decimal).Value = _SubtotalSI
            SqlCmd.Parameters.Add("@DiscountSI", SqlDbType.Decimal).Value = _DiscountSI
            SqlCmd.Parameters.Add("@DP", SqlDbType.Decimal).Value = _DownPayment
            SqlCmd.Parameters.Add("@PPNSI", SqlDbType.Decimal).Value = _PPNSI
            SqlCmd.Parameters.Add("@PPNValueSI", SqlDbType.Decimal).Value = _PPNValueSI
            SqlCmd.Parameters.Add("@StampDuty", SqlDbType.Decimal).Value = _StampDuty
            SqlCmd.Parameters.Add("@GrandTotal", SqlDbType.Decimal).Value = _GrandTotalSI
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBySI
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionSI


            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesInvoice_Edit @Pk,@FkBranch,@SIType,@FkCustomer,@PaymentTerm,@TermDay,@Email, " &
                                  " @NPWP, @AlamatCust, @DescHeader,@SubtotalSI, @DiscountSI, @DP, " &
                                  " @PPNSI, @PPNValueSI, @StampDuty,@GrandTotal,@PIC,@PICPosition"

            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkSalesInvoice = SqlDr("Result")
            End While
            SqlDr.Close()

            If _PkSalesInvoice = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkSalesInvoice", SqlDbType.BigInt).Value = _PkSalesInvoice
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesInvoiceDN_Delete @FkSalesInvoice"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()



            'For i As Integer = 0 To _dtSIHeader.Rows.Count - 1
            '    SqlCmd = New SqlCommand
            '    SqlCmd.Transaction = SqlTransc
            '    SqlCmd.Parameters.Add("@FkTrSalesInvoiceHeader", SqlDbType.BigInt).Value = _PkSalesInvoice
            '    SqlCmd.Parameters.Add("@MonthEFaktur", SqlDbType.VarChar, 50).Value = _dtSIHeader.Rows(i).Item("MonthEFaktur").ToString
            '    SqlCmd.Parameters.Add("@OrderedEFaktur", SqlDbType.Int).Value = _dtSIHeader.Rows(i).Item("OrderedEFaktur")

            '    If _dtSIHeader.Rows(i).Item("Fk_TrDeliveryNote").ToString = 0 Then
            '        SqlCmd.Parameters.Add("@FkDN", SqlDbType.BigInt).Value = 0
            '        SqlCmd.Parameters.Add("@FkSO", SqlDbType.BigInt).Value = _dtSIHeader.Rows(i).Item("Fk_TrSalesOrder")
            '    Else
            '        SqlCmd.Parameters.Add("@FkDN", SqlDbType.BigInt).Value = _dtSIHeader.Rows(i).Item("Fk_TrDeliveryNote")
            '        SqlCmd.Parameters.Add("@FkSO", SqlDbType.BigInt).Value = 0
            '    End If



            '    SqlCmd.Parameters.Add("@Total", SqlDbType.Decimal).Value = _dtSIHeader.Rows(i).Item("SubtotalDetail")
            '    SqlCmd.CommandType = CommandType.Text
            '    SqlCmd.CommandText = "SalesInvoiceDetail_Insert @FkTrSalesInvoiceHeader, @MonthEFaktur, @OrderedEFaktur,@FkDN,@FkSO,@Total"
            '    SqlCmd.Connection = SqlConn
            '    SqlCmd.ExecuteNonQuery()
            'Next
            For i As Integer = 0 To _dtSIHeader.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkTrSalesInvoiceHeader", SqlDbType.BigInt).Value = _PkSalesInvoice
                SqlCmd.Parameters.Add("@MonthEFaktur", SqlDbType.VarChar, 50).Value = _dtSIHeader.Rows(i).Item("MonthEFaktur").ToString
                SqlCmd.Parameters.Add("@OrderedEFaktur", SqlDbType.Int).Value = Convert.ToInt32(_dtSIHeader.Rows(i).Item("OrderedEFaktur").ToString)

                If _dtSIHeader.Rows(i).Item("Fk_TrDeliveryNote").ToString = 0 Then
                    SqlCmd.Parameters.Add("@FkDN", SqlDbType.BigInt).Value = 0
                    SqlCmd.Parameters.Add("@FkSO", SqlDbType.BigInt).Value = _dtSIHeader.Rows(i).Item("Fk_TrSalesOrder").ToString
                Else
                    SqlCmd.Parameters.Add("@FkDN", SqlDbType.BigInt).Value = _dtSIHeader.Rows(i).Item("Fk_TrDeliveryNote").ToString
                    SqlCmd.Parameters.Add("@FkSO", SqlDbType.BigInt).Value = 0
                End If



                SqlCmd.Parameters.Add("@Total", SqlDbType.Decimal).Value = _dtSIHeader.Rows(i).Item("SubtotalDetail").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "SalesInvoiceDetail_Insert @FkTrSalesInvoiceHeader, @MonthEFaktur, @OrderedEFaktur,@FkDN,@FkSO,@Total"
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
    Public Function EditEFaktur(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        'Dim SqlDr As SqlDataReader
        Try

            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            For i As Integer = 0 To _dtSIHeader.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkTrSalesInvoiceHeader", SqlDbType.BigInt).Value = _dtSIHeader.Rows(i).Item("Fk_TrSalesInvoiceHeader").ToString
                SqlCmd.Parameters.Add("@FkDN", SqlDbType.BigInt).Value = _dtSIHeader.Rows(i).Item("Fk_TrDeliveryNote").ToString
                SqlCmd.Parameters.Add("@EFaktur", SqlDbType.VarChar, 50).Value = _dtSIHeader.Rows(i).Item("EFaktur").ToString

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "SalesInvoiceDetail_EditEFaktur @FkTrSalesInvoiceHeader,@FkDN,@EFaktur"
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


    'Fund Transfer'
    Public Function EditFundTransfer(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@pk", SqlDbType.BigInt).Value = _PkTrFundTransfer
            SqlCmd.Parameters.Add("@FTCode", SqlDbType.VarChar, 20).Value = _FundTransferCode
            SqlCmd.Parameters.Add("@FTDate", SqlDbType.DateTime).Value = _FundTransferDate
            SqlCmd.Parameters.Add("@FkPlant", SqlDbType.BigInt).Value = _FkPlantFundTransfer
            SqlCmd.Parameters.Add("@TypePayment", SqlDbType.VarChar, 2).Value = _PaymentType
            SqlCmd.Parameters.Add("@DocumentNo", SqlDbType.VarChar, 50).Value = _DocumentNoFundTransfer
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _NoteFundTransfer
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByFundTransfer

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FundTransfer_Edit @pk,@FTCode, @FTDate, @FkPlant, @TypePayment, @DocumentNo, @Description, @PIC"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkTrFundTransfer = SqlDr("Result")
            End While
            SqlDr.Close()

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTrFundTransfer
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FundTransferDetail_Delete @Pk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtFundTransfer.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkFTHeader", SqlDbType.BigInt).Value = _PkTrFundTransfer
                SqlCmd.Parameters.Add("@TypeDetail", SqlDbType.BigInt).Value = _dtFundTransfer.Rows(i).Item("Type").ToString
                SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _dtFundTransfer.Rows(i).Item("FkCurrency").ToString
                SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _dtFundTransfer.Rows(i).Item("FkBank").ToString
                SqlCmd.Parameters.Add("@Amount", SqlDbType.Decimal).Value = _dtFundTransfer.Rows(i).Item("Amount").ToString
                SqlCmd.Parameters.Add("@Rate", SqlDbType.Decimal).Value = _dtFundTransfer.Rows(i).Item("Rate").ToString
                SqlCmd.Parameters.Add("@Total", SqlDbType.Decimal).Value = _dtFundTransfer.Rows(i).Item("TotalAmount").ToString

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "FundTransfer_InsertDetail @FkFTHeader, @TypeDetail, @FkCurrency, @FkBank, @Amount, @Rate, @Total"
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
    'Vendor Received'
    Public Function EditVendorReceived(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@pk", SqlDbType.BigInt).Value = _PkTrVendorReceived
            SqlCmd.Parameters.Add("@VRCode", SqlDbType.VarChar, 50).Value = _VendorReceivedCode
            SqlCmd.Parameters.Add("@VRDate", SqlDbType.DateTime).Value = _VendorReceivedDate
            SqlCmd.Parameters.Add("@FkPlant", SqlDbType.BigInt).Value = _FkPlantVendorReceived
            SqlCmd.Parameters.Add("@TypeReceipt", SqlDbType.VarChar, 2).Value = _TypeReceipt
            SqlCmd.Parameters.Add("@FkCurrencyVR", SqlDbType.BigInt).Value = _FkCurrencyVR
            SqlCmd.Parameters.Add("@ValueCurrencyVR", SqlDbType.Decimal, 18, 2).Value = _ValueCurrencyVR
            SqlCmd.Parameters.Add("@FkSupplier", SqlDbType.BigInt).Value = _FkSupplierVendorReceived
            SqlCmd.Parameters.Add("@DueDate", SqlDbType.DateTime).Value = _DueDate
            SqlCmd.Parameters.Add("@PPNVR", SqlDbType.Decimal, 18, 2).Value = _PPNVR
            SqlCmd.Parameters.Add("@PPNValueVR", SqlDbType.Decimal, 18, 2).Value = _PPNValueVR
            SqlCmd.Parameters.Add("@SubTotalVR", SqlDbType.Decimal, 18, 2).Value = _SubTotalVR
            SqlCmd.Parameters.Add("@GrandTotalVR", SqlDbType.Decimal, 18, 2).Value = _GrandTotalVR
            SqlCmd.Parameters.Add("@Total", SqlDbType.Decimal, 18, 2).Value = _TotalAmount
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _DescriptionInvoiceVendor
            SqlCmd.Parameters.Add("@ChkPO", SqlDbType.Bit).Value = _ChkPO
            SqlCmd.Parameters.Add("@ChkInvoice", SqlDbType.Bit).Value = _ChkInvoice
            SqlCmd.Parameters.Add("@ChkSj", SqlDbType.Bit).Value = _ChkSJorFP
            SqlCmd.Parameters.Add("@ChkFP", SqlDbType.Bit).Value = _ChkFP
            SqlCmd.Parameters.Add("@ChkGR", SqlDbType.Bit).Value = _ChkGR
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByVendorReceived
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionVendorReceived


            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorReceived_Edit @pk, @VRCode, @VRDate, @FkPlant, @TypeReceipt, @FkCurrencyVR, @ValueCurrencyVR, @FkSupplier, @DueDate, @PPNVR, @PPNValueVR, @SubTotalVR, @GrandTotalVR, @Total, @Description, @ChkPO,@ChkInvoice,@ChkSj,@ChkGR, @PIC, @PICPosition,@ChkFP"
            'SqlCmd.CommandText = "VendorReceived_Edit @VRCode, @VRDate, @FkPlant, @TypeReceipt, @FkCurrencyVR, @ValueCurrencyVR, @FkSupplier, @DueDate, @PPNVR, @PPNValueVR, @SubTotalVR, @GrandTotalVR, @Total, @Description, @ChkPO,@ChkInvoice,@ChkSj,@ChkGR, @PIC, @PICPosition, @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkTrVendorReceived = Convert.ToInt64(SqlDr("Result"))
            End While
            SqlDr.Close()

            If _PkTrVendorReceived = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTrVendorReceived
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorReceivedDetail_Delete @Pk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTrVendorReceived
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorReceivedGR_Delete @Pk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtVR.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkVRHeader", SqlDbType.BigInt).Value = _PkTrVendorReceived
                SqlCmd.Parameters.Add("@FkPO", SqlDbType.BigInt).Value = Int64.Parse(_dtVR.Rows(i).Item("Fk_PurchaseOrder"))
                SqlCmd.Parameters.Add("@FkGR", SqlDbType.BigInt).Value = Int64.Parse(_dtVR.Rows(i).Item("Fk_GoodReceipt"))
                SqlCmd.Parameters.Add("@InvoiceGRCode", SqlDbType.VarChar, 20).Value = _dtVR.Rows(i).Item("InvoiceGRCode").ToString
                SqlCmd.Parameters.Add("@Total", SqlDbType.Decimal).Value = Decimal.Parse(_dtVR.Rows(i).Item("TotalAmountDetail"))

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "VendorReceivedGR_InsertDetail @FkVRHeader, @FkPO, @FkGR, @InvoiceGRCode,@Total"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            For i As Integer = 0 To _dtInvoiceVR.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkVRHeader", SqlDbType.BigInt).Value = _PkTrVendorReceived
                SqlCmd.Parameters.Add("@InvoiceCode", SqlDbType.VarChar, 20).Value = _dtInvoiceVR.Rows(i).Item("InvoiceCode").ToString
                SqlCmd.Parameters.Add("@InvoiceDate", SqlDbType.Date).Value = _dtInvoiceVR.Rows(i).Item("InvoiceDate").ToString
                SqlCmd.Parameters.Add("@FakturPajak", SqlDbType.VarChar, 20).Value = _dtInvoiceVR.Rows(i).Item("FakturPajak").ToString

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "VendorReceived_InsertDetail @FkVRHeader, @InvoiceCode, @InvoiceDate, @FakturPajak"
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
    'Manual Jurnal

    Public Function EditManualJurnal(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try

            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkManualJurnal
            SqlCmd.Parameters.Add("@MJCode", SqlDbType.VarChar, 50).Value = _ManualJurnalCode
            SqlCmd.Parameters.Add("@MJDate", SqlDbType.VarChar, 10).Value = _ManualJurnaldate
            SqlCmd.Parameters.Add("@FkPlant", SqlDbType.BigInt).Value = _FkPlant
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _DescJurnal
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICJurnal

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ManualJurnal_Edit @Pk,@MJCode, @MJDate, @FkPlant,@Description, @PIC"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkManualJurnal = SqlDr("Result")
            End While
            SqlDr.Close()

            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkManualJurnal", SqlDbType.BigInt).Value = _PkManualJurnal
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ManualJurnalDetail_Delete @FkManualJurnal"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtCOA.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkMJCode", SqlDbType.BigInt).Value = _PkManualJurnal
                SqlCmd.Parameters.Add("@FkCOA", SqlDbType.BigInt).Value = _dtCOA.Rows(i).Item("Fk_COA").ToString
                SqlCmd.Parameters.Add("@DrCr", SqlDbType.VarChar, 1).Value = _dtCOA.Rows(i).Item("DrCr").ToString
                SqlCmd.Parameters.Add("@Nilai", SqlDbType.Money).Value = _dtCOA.Rows(i).Item("Nilai").ToString

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "ManualJurnalDetail_Insert @FKMJCode, @FkCOA, @DrCr, @Nilai"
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

    'Department'
    Public Function EditDepartment(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkDepartment
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 10).Value = _DepartmentCode
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _DepartmentName
            SqlCmd.Parameters.Add("@Division", SqlDbType.VarChar, 50).Value = _Division
            SqlCmd.Parameters.Add("@FkC0a", SqlDbType.BigInt).Value = _FKCOADepartment
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _DescriptionDepartment
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByDepartment
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Department_Edit @Pk,@Code,@Name, @Division,@FkC0a,@Description,@PIC"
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
    Public Function EditCurrency(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PkCurrencyCurrency", SqlDbType.VarChar, 10).Value = _PkCurrency_MsCurrency
            SqlCmd.Parameters.Add("@CurrencyCode", SqlDbType.VarChar, 10).Value = _CurrencyCode
            SqlCmd.Parameters.Add("@CurrencyName", SqlDbType.VarChar, 50).Value = _CurrencyName
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByCurrency
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _DescriptionCurrency
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Currency_Edit @PkCurrencyCurrency,@CurrencyCode,@CurrencyName,@Description,@PIC"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@PkCurrencyCurrency", SqlDbType.VarChar, 10).Value = _PkCurrency_MsCurrency
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CurrencyDetil_Delete @PkCurrencyCurrency"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtDetailCurrency.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@FKPV", SqlDbType.BigInt).Value = _PkCurrency_MsCurrency
                SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _dtDetailCurrency.Rows(i).Item("Type").ToString()
                SqlCmd.Parameters.Add("@Startdate", SqlDbType.Date).Value = _dtDetailCurrency.Rows(i).Item("StartDate").ToString()
                SqlCmd.Parameters.Add("@EndDate", SqlDbType.Date).Value = _dtDetailCurrency.Rows(i).Item("EndDate").ToString()
                SqlCmd.Parameters.Add("@Rate", SqlDbType.Decimal).Value = _dtDetailCurrency.Rows(i).Item("ValueCurrency").ToString()
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "CurrencyDetil_Insert @FKPV, @Type,@StartDate, @EndDate, @Rate"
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

    Public Function EditBank(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkMsBank
            SqlCmd.Parameters.Add("@BankName", SqlDbType.VarChar, 50).Value = _BankName
            SqlCmd.Parameters.Add("@FkCOABank", SqlDbType.BigInt).Value = _FkCOABank
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PIC

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Bank_Edit @Pk, @BankName, @FkCOABank, @Description, @PIC"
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
    'Transaction Type'
    Public Function EditTransType(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            ' RetrieveAreas(dsdata, strErrorMessage)
            '_PkArea = dsdata.Tables(0).Rows(0).Item("PkArea_MsArea")
            SqlCmd.Parameters.Add("@PkTransType", SqlDbType.BigInt).Value = _Pk_MsTransactionType
            SqlCmd.Parameters.Add("@TransactionTypeCode", SqlDbType.VarChar, 10).Value = _TransactionTypeCode
            SqlCmd.Parameters.Add("@TransactionTypeName", SqlDbType.VarChar, 50).Value = _TransactionTypeName
            SqlCmd.Parameters.Add("@TransactionGroup", SqlDbType.VarChar, 50).Value = _TransactionGroup
            SqlCmd.Parameters.Add("@Transaction", SqlDbType.VarChar, 50).Value = _Transaction
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByTransType
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TransType_Edit @PkTransType,@TransactionTypeCode,@TransactionTypeName,@TransactionGroup,@Transaction,@PIC"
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
    'COA'
    Public Function EditCOA(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsdata As New DataSet
        'Dim Dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsCOA
            SqlCmd.Parameters.Add("@COACode", SqlDbType.VarChar, 10).Value = _COACode
            SqlCmd.Parameters.Add("@COAName", SqlDbType.VarChar, 50).Value = _COAName
            SqlCmd.Parameters.Add("@COALevel", SqlDbType.Int).Value = _LevelCOA
            SqlCmd.Parameters.Add("@COAType", SqlDbType.VarChar, 50).Value = _COAType
            SqlCmd.Parameters.Add("@Parent", SqlDbType.BigInt).Value = _Fkparent
            'SqlCmd.Parameters.Add("@COAGroup", SqlDbType.BigInt).Value = _FkCoaChild
            SqlCmd.Parameters.Add("@COAGrup", SqlDbType.VarChar, 50).Value = _COAGrup
            SqlCmd.Parameters.Add("@COAReport", SqlDbType.VarChar, 50).Value = _ReportCOA
            SqlCmd.Parameters.Add("@COAPosition", SqlDbType.VarChar, 1).Value = _PositionCOA
            SqlCmd.Parameters.Add("@COABranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@COACurrency", SqlDbType.BigInt).Value = _FkCurrency
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByCOA
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "COAParameter_Edit @Pk,@COACode,@COAName,@COALevel,@COAType,@Parent,@COAGrup,@COAReport,@COAPosition,@COABranch,@COACurrency,@PIC"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()
            'Dr = SqlCmd.ExecuteReader()

            'While Dr.Read
            '    If Not IsDBNull(Dr("Result")) Then _Pk_MsCOA = Dr("Result")
            'End While

            'Dr.Close()

            'SqlCmd.Parameters.Clear()
            'SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsCOA
            'SqlCmd.CommandType = CommandType.Text
            'SqlCmd.CommandText = "COAParameterGrupDetil_Delete @Pk"
            'SqlCmd.Connection = SqlConn
            'SqlCmd.ExecuteNonQuery()

            'For i As Integer = 0 To _dtGrup.Rows.Count - 1
            '    If Not String.IsNullOrEmpty(_dtGrup.Rows(i).Item("GrupCode").ToString) Then
            '        SqlCmd = New SqlCommand
            '        SqlCmd.Transaction = SqlTransc
            '        SqlCmd.Parameters.Clear()
            '        SqlCmd.Parameters.Add("@FkCOA", SqlDbType.BigInt).Value = Pk_MsCOA
            '        SqlCmd.Parameters.Add("@GrupCode", SqlDbType.VarChar, 10).Value = _dtGrup.Rows(i).Item("GrupCode").ToString
            '        SqlCmd.Parameters.Add("@GrupName", SqlDbType.VarChar, 50).Value = _dtGrup.Rows(i).Item("GrupName").ToString
            '        SqlCmd.CommandType = CommandType.Text
            '        SqlCmd.CommandText = "COAParameterGrupDetil_Insert @FkCOA,@GrupCode,@GrupName"
            '        SqlCmd.Connection = SqlConn
            '        Dr = SqlCmd.ExecuteReader()

            '        While Dr.Read
            '            If Not IsDBNull(Dr("Result1")) Then fk_MsCoaGrup = Dr("Result1")
            '        End While

            '        Dr.Close()

            '    End If
            'Next

            'SqlCmd.Parameters.Clear()
            'SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsCOA
            'SqlCmd.CommandType = CommandType.Text
            'SqlCmd.CommandText = "COAParameterGrupChildDetil_Delete @Pk"
            'SqlCmd.Connection = SqlConn
            'SqlCmd.ExecuteNonQuery()

            ''If _GrupChild = True Then
            'For i As Integer = 0 To _dtGrupChild.Rows.Count - 1
            '        If Not String.IsNullOrEmpty(_dtGrupChild.Rows(i).Item("GrupChildCode").ToString) Then
            '            SqlCmd = New SqlCommand
            '            SqlCmd.Transaction = SqlTransc
            '            SqlCmd.Parameters.Add("@Fk_MsCOAGrup", SqlDbType.BigInt).Value = _fk_MsCoaGrup
            '            SqlCmd.Parameters.Add("@GrupChildCode", SqlDbType.VarChar, 10).Value = _dtGrupChild.Rows(i).Item("GrupChildCode").ToString
            '            SqlCmd.Parameters.Add("@GrupChildName", SqlDbType.VarChar, 50).Value = _dtGrupChild.Rows(i).Item("GrupChildName").ToString
            '            SqlCmd.CommandType = CommandType.Text
            '            SqlCmd.CommandText = "COAParameterGrupChildDetil_Insert @Fk_MsCOAGrup,@GrupChildCode, @GrupChildName"
            '            SqlCmd.Connection = SqlConn
            '            SqlCmd.ExecuteNonQuery()
            '        End If
            '    Next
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

    'Process Cost'
    Public Function EditProcessCost(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsProcessCost
            SqlCmd.Parameters.Add("@ProcessCostName", SqlDbType.VarChar, 50).Value = _ProcessCostName
            SqlCmd.Parameters.Add("@Value", SqlDbType.Decimal).Value = _ProcessCostValue
            SqlCmd.Parameters.Add("@DateStart", SqlDbType.Date).Value = _ProcessCostDateStart
            SqlCmd.Parameters.Add("@DateEnd", SqlDbType.Date).Value = _ProcessCostDateEnd
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByProcessCost
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProcessCost_Edit @Pk,@ProcessCostName,@Value,@DateStart,@DateEnd,@PIC"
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

    'Process Cost Accouting'
    Public Function EditProcessCostAcc(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsProcessCostAcc
            SqlCmd.Parameters.Add("@ProcessCostAccName", SqlDbType.VarChar, 50).Value = _ProcessCostAccName
            SqlCmd.Parameters.Add("@COA", SqlDbType.BigInt).Value = _Fk_MsCOAProcessCostAcc
            SqlCmd.Parameters.Add("@Value", SqlDbType.Decimal).Value = _ProcessCostAccValue
            SqlCmd.Parameters.Add("@DateStart", SqlDbType.Date).Value = _ProcessCostAccDateStart
            SqlCmd.Parameters.Add("@DateEnd", SqlDbType.Date).Value = _ProcessCostAccDateEnd
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByProcessCostAcc
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProcessCostAcc_Edit @Pk,@ProcessCostAccName,@COA,@Value,@DateStart,@DateEnd,@PIC" ', @PICBranch, @PICPosition"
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
    'Costing

    Public Function RemoveMatrixCosting(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkMatrixCosting
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByMC
            'SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionMC
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MatrixCosting_Delete @Pk, @PIC" ', @PICPosition"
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

    'Over Head

    Public Function RemoveOverHead(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkOverHeadCost
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByOH

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OverHeadCost_Delete @Pk, @PIC" ', @PICBranch, @PICPosition"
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

    'Bank Reconciliation
    Public Function RemoveBankReconciliation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkBankReconciliation
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByBR
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionBR
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BankReconciliation_Delete @Pk, @PIC, @PICPosition"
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

    'AR Voucher
    Public Function RemoveReceivableVoucher(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkReceivableVoucher
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByAR
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionAR
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ReceivableVoucher_Delete @Pk, @PIC, @PICPosition"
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

    'Payment Voucher

    Public Function RemovePaymentVoucher(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkPaymentVoucher
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByPV
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionPV
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentVoucher_Delete @Pk, @PIC, @PICPosition"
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


    'Sales Invoice

    Public Function RemoveSalesInvoice(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkSalesInvoice
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBySI
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPositionSI
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesInvoice_Delete @Pk, @PIC, @PICPosition"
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


    'Fund Transfer
    Public Function RemoveFundTransfer(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTrFundTransfer
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByFundTransfer

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FundTransfer_Delete @Pk, @PIC"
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
    'Vendor Received
    Public Function RemoveVendorReceived(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTrVendorReceived
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByVendorReceived

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorReceived_Delete @Pk, @PIC"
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
    'Manual Jurnal
    Public Function RemoveManualJurnal(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkManualJurnal
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICJurnal

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ManualJurnal_Delete @Pk, @PIC"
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

    'Department'
    Public Function RemoveDepartment(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkDepartment
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByDepartment

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Department_Delete @Pk, @PIC" ', @PICBranch, @PICPosition"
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
    Public Function RemoveCurrency(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PkCurrency", SqlDbType.BigInt).Value = _PkCurrency_MsCurrency
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByCurrency

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Currency_Delete @PkCurrency, @PIC" ', @PICBranch, @PICPosition"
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

    Public Function RemoveBank(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _BankCode
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PIC

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Bank_Delete @Pk, @PIC" ', @PICBranch, @PICPosition"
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
    'Transaction Type'
    Public Function RemoveTransType(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PkTransactionType", SqlDbType.BigInt).Value = _Pk_MsTransactionType
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByTransType

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TransType_Delete @PkTransactionType, @PIC" ', @PICBranch, @PICPosition"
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
    'COA'
    Public Function RemoveCOA(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsCOA
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByCOA

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "COAParameter_Delete @Pk,@PIC" ', @PICBranch, @PICPosition"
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
    Public Function RemoveProcessCost(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsProcessCost
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByProcessCost

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProcessCost_Delete @Pk,@PIC" ', @PICBranch, @PICPosition"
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

    'Process Cost Accounting
    Public Function RemoveProcessCostAcc(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsProcessCostAcc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByProcessCostAcc

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ProcessCostAcc_Delete @Pk,@PIC" ', @PICBranch, @PICPosition"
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

    'AR Voucher


    Public Function ApproveBankReconciliation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkBankReconciliation
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorBR
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionBR
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarksBR
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BankReconciliation_Approve @Pk, @PIC, @PICPosition, @ApprovalRemarks"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkBankReconciliation = SqlDr("Result")
            End While
            SqlDr.Close()

            If _PkBankReconciliation = 0 Then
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

    Public Function PendingBankReconciliation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkBankReconciliation
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorBR
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionBR
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarksBR
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BankReconciliation_Pending @Pk, @PIC, @PICPosition, @ApprovalRemarks"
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

    Public Function RejectBankReconciliation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkBankReconciliation
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorBR
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionBR
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarksBR
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BankReconciliation_Reject @Pk, @PIC, @PICPosition, @ApprovalRemarks"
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

    'AR Voucher


    Public Function ApproveARVoucher(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkReceivableVoucher
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorAR
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionAR
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarksAR
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ReceivableVoucher_Approve @Pk, @PIC, @PICPosition, @ApprovalRemarks"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkReceivableVoucher = SqlDr("Result")
            End While
            SqlDr.Close()

            If _PkReceivableVoucher = 0 Then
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

    Public Function PendingARVoucher(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkReceivableVoucher
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorAR
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionAR
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarksAR
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ReceivableVoucher_Pending @Pk, @PIC, @PICPosition, @ApprovalRemarks"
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

    Public Function RejectARVoucher(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkReceivableVoucher
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorAR
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionAR
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarksAR
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ReceivableVoucher_Reject @Pk, @PIC, @PICPosition, @ApprovalRemarks"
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


    'Payment Voucher


    Public Function ApprovePaymentVoucher(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkPaymentVoucher
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorPV
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionPV
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarksPV
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentVoucher_Approve @Pk, @PIC, @PICPosition, @ApprovalRemarks"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkPaymentVoucher = SqlDr("Result")
            End While
            SqlDr.Close()

            If _PkPaymentVoucher = 0 Then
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

    Public Function PendingPaymentVoucher(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkPaymentVoucher
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorPV
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionPV
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarksPV
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentVoucher_Pending @Pk, @PIC, @PICPosition, @ApprovalRemarks"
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

    Public Function RejectPaymentVoucher(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkPaymentVoucher
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorPV
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionPV
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarksPV
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentVoucher_Reject @Pk, @PIC, @PICPosition, @ApprovalRemarks"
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

    'Sales Invoice
    Public Function ApproveSalesInvoice(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkSalesInvoice
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorSI
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionSI
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarksSI
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesInvoice_Approve @Pk, @PIC, @PICPosition, @ApprovalRemarks"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkSalesInvoice = SqlDr("Result")
            End While
            SqlDr.Close()

            If _PkSalesInvoice = 0 Then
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

    Public Function PendingSalesInvoice(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkSalesInvoice
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorSI
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionSI
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarksSI
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesInvoice_Pending @Pk, @PIC, @PICPosition, @ApprovalRemarks"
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

    Public Function RejectSalesInvoice(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkSalesInvoice
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorSI
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionSI
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarksSI
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesInvoice_Reject @Pk, @PIC, @PICPosition, @ApprovalRemarks"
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
    Public Function CancelSalesInvoice(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkSalesInvoice
            SqlCmd.Parameters.Add("@CancelReason", SqlDbType.VarChar, -1).Value = _CancelSI
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesInvoice_Cancel @Pk, @CancelReason"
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
    'Vendor Received'
    Public Function RejectVendorReceived(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTrVendorReceived
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICPositionVendorReceived
            'SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionVendorReceived
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarks_VendorReceived
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorReceived_Reject @Pk, @PIC, @PICPosition, @ApprovalRemarks"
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
    Public Function PendingVendorReceived(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTrVendorReceived
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICPositionVendorReceived
            'SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionVendorReceived
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarks_VendorReceived
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorReceived_Pending @Pk, @PIC, @PICPosition, @ApprovalRemarks"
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
    Public Function ApproveVendorReceived(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTrVendorReceived
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICPositionVendorReceived
            'SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionVendorReceived
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarks_VendorReceived
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorReceived_Approve @Pk, @PIC, @PICPosition, @ApprovalRemarks"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkTrVendorReceived = SqlDr("Result")
            End While
            SqlDr.Close()

            If _PkTrVendorReceived = 0 Then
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

#Region "Process"

    Public Function ProsesUnClosing(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd = New SqlCommand
            SqlCmd.Parameters.Add("@Bulan", SqlDbType.Int).Value = CInt(ChangeBulanFormat(_Period))
            SqlCmd.Parameters.Add("@Tahun", SqlDbType.Int).Value = CInt(Right(_Period, 4))
            SqlCmd.Parameters.Add("@fkPlant", SqlDbType.BigInt).Value = _FkPlant
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UnClosing_Process @Bulan,@Tahun,@fkPlant"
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

    Public Function ProsesClosing(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd = New SqlCommand
            SqlCmd.Parameters.Add("@Bulan", SqlDbType.Int).Value = CInt(ChangeBulanFormat(_Period))
            SqlCmd.Parameters.Add("@Tahun", SqlDbType.Int).Value = CInt(Right(_Period, 4))
            SqlCmd.Parameters.Add("@fkPlant", SqlDbType.BigInt).Value = _FkPlant
            SqlCmd.Parameters.Add("@Pic", SqlDbType.BigInt).Value = _PIC
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Closing_Process @Bulan,@Tahun,@fkPlant,@Pic"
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

    Public Function ProsesUnPosting(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()

            SqlTransc = SqlConn.BeginTransaction
            For i As Integer = 0 To _dtJournal.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@RefNo", SqlDbType.VarChar, 50).Value = _dtJournal.Rows(i).Item("RefNo").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "UnPosting_Process @RefNo"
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

    Public Function ProsesPosting(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()

            SqlTransc = SqlConn.BeginTransaction
            For i As Integer = 0 To _dtJournal.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@RefNo", SqlDbType.VarChar, 50).Value = _dtJournal.Rows(i).Item("RefNo").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "Posting_Process @RefNo"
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

#Region "Audit Trail"

    Public Function CreateActionTrailSalesInvoice(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageSI
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeSI
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBySI
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateSI
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionSI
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
    Public Function CreateAccessTrailSalesInvoice(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBySI
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateSI
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageSI
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionSI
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
    'Over Head

    Public Function CreateActionTrailOverHead(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageOH
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeOH
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByOH
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateOH
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionOH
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
    Public Function CreateAccessTrailOverHead(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByOH
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateOH
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageOH
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionOH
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


    'Bank Reconciliation

    Public Function CreateActionTrailBankReconciliation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageBR
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeBR
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByBR
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateBR
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionBR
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
    Public Function CreateAccessTrailBankReconciliation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByBR
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateBR
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageBR
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionBR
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

    'AR Voucher

    Public Function CreateActionTrailReceivableVoucher(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageAR
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeAR
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByAR
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateAR
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionAR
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
    Public Function CreateAccessTrailReceivableVoucher(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByAR
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateAR
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageAR
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionAR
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


    'Payment VOucher
    Public Function CreateActionTrailPaymentVoucher(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PagePV
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypePV
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByPV
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDatePV
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionPV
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
    Public Function CreateAccessTrailPaymentVoucher(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByPV
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDatePV
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PagePV
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionPV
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


    'Costing
    Public Function CreateActionTrailMatrixCosting(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageMC
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeMC
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByMC
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateMC
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionMC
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
    Public Function CreateAccessTrailMatrixCosting(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByMC
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateMC
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageMC
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionMC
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

    'Received Vendor'
    Public Function CreateAccessTrailReceivedVendor(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByVendorReceived
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateVendorReceived
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageVendorReceived
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionVendorReceived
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

    Public Function CreateActionTrailReceivedVendor(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageVendorReceived
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeVendorReceived
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByVendorReceived
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateVendorReceived
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionVendorReceived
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
    'Fund Transfer'
    Public Function CreateAccessTrailFundTransfer(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByFundTransfer
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateFundTransfer
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageFundTransfer
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing PageCurrency"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionFundTransfer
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

    Public Function CreateActionTrailFundTransfer(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageFundTransfer
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeFundTransfer
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByFundTransfer
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateFundTransfer
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionFundTransfer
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
    'Department'
    Public Function CreateAccessTrailDepartment(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByDepartment
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateDepartment
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageDepartment
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionDepartment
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

    Public Function CreateActionTrailDepartment(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageDepartment
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeDepartment
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByDepartment
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateDepartment
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionDepartment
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
    Public Function CreateAccessTrailCurrency(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByCurrency
            SqlCmd.Parameters.Add("@PICDateCurrency", SqlDbType.DateTime).Value = _PICDateCurrency
            SqlCmd.Parameters.Add("@PageCurrency", SqlDbType.VarChar, 50).Value = _PageCurrency
            SqlCmd.Parameters.Add("@TypeCurrency", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionCurrency
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailAccess_Insert @PageCurrency,@TypeCurrency,@PIC,@PICDateCurrency, @Description"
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

    Public Function CreateActionTrailCurrency(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PageCurrency", SqlDbType.VarChar, 50).Value = _PageCurrency
            SqlCmd.Parameters.Add("@TypeCurrency", SqlDbType.VarChar, 50).Value = _TypeCurrency
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByCurrency
            SqlCmd.Parameters.Add("@PICDateCurrency", SqlDbType.DateTime).Value = _PICDateCurrency
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionCurrency
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailTransaction_Insert @PageCurrency, @TypeCurrency, @PIC, @PICDateCurrency, @Description"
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
    'Transaction Type'


    'COA'
    Public Function CreateAccessTrailCOA(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByCOA
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateCOA
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageCOA
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionCOA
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

    Public Function CreateActionTrailCOA(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageCOA
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeCOA
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByCOA
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateCOA
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionCOA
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

    'Process Cost'
    Public Function CreateAccessTrailProcessCost(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByProcessCost
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateProcessCost
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageProcessCost
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionProcessCost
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

    Public Function CreateActionTrailProcessCost(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageProcessCost
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeProcessCost
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByProcessCost
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateProcessCost
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionProcessCost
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

    'Process Cost Accounting'
    Public Function CreateAccessTrailProcessCostAcc(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByProcessCostAcc
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateProcessCostAcc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageProcessCostAcc
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionProcessCostAcc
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

    Public Function CreateActionTrailProcessCostAcc(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageProcessCostAcc
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeProcessCostAcc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByProcessCostAcc
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateProcessCostAcc
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionProcessCostAcc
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
