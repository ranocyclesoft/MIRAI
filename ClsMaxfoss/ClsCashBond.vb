Imports System.Data.SqlClient
Public Class ClsCashBond
#Region "Variabel"

    Dim _IBSConnectionString As String = Configuration.ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString
    '---------- Header ----------
    Dim _PkCashBond As Int64
    Dim _Code As String
    Dim _DateCashLoan As DateTime
    Dim _FkCreatorEmp As Int64
    Dim _NikCashLoan As String
    Dim _NameCashLoan As String
    Dim _CreatorDept As String
    Dim _CreatorPosition As String
    Dim _FkCreatorDept As String
    Dim _FkCreatorPosition As String
    Dim _CreatorDate As DateTime
    Dim _isActive As Boolean
    Dim _ResultCashLoan1 As String
    Dim _CreatorBy As String
    Dim _LastEditorBy As String
    Dim _LastEditorDate As DateTime
    Dim _ApprovalStatus As String
    Dim _FkPICByEditorCashLoan As Int64
    Dim _ApprovalRemarks As String
    Dim _ApprovalLevel As Integer
    Dim _ApproverPosition As Int64
    Dim _AlternatePosition As Int64
    Dim _Version As Integer
    Dim _isCreatedNextProcess As Boolean
    Dim _LoanPurpose As String
    Dim _PreviousLoan As Decimal
    Dim _LoanNeeded As Decimal
    Dim _LoanMonth As Integer
    Dim _PICByCashBond As Int64
    Dim _DeductSalary As Boolean
    Dim _FkBranch As Int64
    Dim _isHeadOffice As String
    Dim _IsFullPaid As Boolean
    '---------- Detail ----------
    Dim _PaymentDetail As DataTable

    Dim _SearchCountCashBond As Integer
    Dim _OrderTermCashBond As String
    Dim _strSearch1CashBond As String
    Dim _strSearch2CashBond As String
    Dim _dtCashBond As DataTable
    Dim _SearchTermCashBond As String
    Dim _CurrentPageCashBond As Integer
    Dim _ResultCashBond As Int64
    Dim _PageCashBond As String
    Dim _PICDateCashBond As DateTime
    Dim _DescriptionCashBond As String
    Dim _TypeCashBond As String
    Dim _Employee As String
    Dim _PICPosition As Int64
    Dim _EditorPositionCL As Int64
    Dim _FkPlantApproval As Int64
    Dim _FkCreatorUserCashLoan As Int64

    Dim _DepartmentNameCashBond As String
    Dim _PositionNameCashBond As String

#End Region

#Region "Property"

    Public Property PositionNameCashBond() As String
        Get
            PositionNameCashBond = _PositionNameCashBond
        End Get
        Set(ByVal value As String)
            _PositionNameCashBond = value
        End Set
    End Property

    Public Property DepartmentNameCashBond() As String
        Get
            DepartmentNameCashBond = _DepartmentNameCashBond
        End Get
        Set(ByVal value As String)
            _DepartmentNameCashBond = value
        End Set
    End Property


    Public Property PkCashBond() As Int64
        Get
            PkCashBond = _PkCashBond
        End Get
        Set(ByVal value As Int64)
            _PkCashBond = value
        End Set
    End Property
    Public Property FkPlant() As Int64
        Get
            FkPlant = _FkPlantApproval
        End Get
        Set(ByVal value As Int64)
            _FkPlantApproval = value
        End Set
    End Property
    Public Property DateCashLoan() As DateTime
        Get
            DateCashLoan = _DateCashLoan
        End Get
        Set(ByVal value As DateTime)
            _DateCashLoan = value
        End Set
    End Property
    Public Property FkCretorUserCashLoan() As Int64
        Get
            FkCretorUserCashLoan = _FkCreatorUserCashLoan
        End Get
        Set(ByVal value As Int64)
            _FkCreatorUserCashLoan = value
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
    Public Property FkCreatorDept() As String
        Get
            FkCreatorDept = _FkCreatorDept
        End Get
        Set(ByVal value As String)
            _FkCreatorDept = value
        End Set
    End Property
    Public Property FkCreatorPosition() As String
        Get
            FkCreatorPosition = _FkCreatorPosition
        End Get
        Set(ByVal value As String)
            _FkCreatorPosition = value
        End Set
    End Property
    Public Property PICPosition As Int64
        Get
            PICPosition = _PICPosition
        End Get
        Set(ByVal value As Int64)
            _PICPosition = value
        End Set
    End Property
    Public Property EditorPositionCL As Int64
        Get
            EditorPositionCL = _EditorPositionCL
        End Get
        Set(ByVal value As Int64)
            _EditorPositionCL = value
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
    Public Property CreatorBy() As String
        Get
            CreatorBy = _CreatorBy
        End Get
        Set(ByVal value As String)
            _CreatorBy = value
        End Set
    End Property
    Public ReadOnly Property ResultCashLoan1 As String
        Get
            ResultCashLoan1 = _ResultCashLoan1
        End Get
    End Property
    Public Property HeadOffice() As String
        Get
            HeadOffice = _isHeadOffice
        End Get
        Set(ByVal value As String)
            _isHeadOffice = value
        End Set
    End Property
    Public Property Employee() As String
        Get
            Employee = _Employee
        End Get
        Set(ByVal value As String)
            _Employee = value
        End Set
    End Property

    Public Property FkCreatorEmp() As Int64
        Get
            FkCreatorEmp = _FkCreatorEmp
        End Get
        Set(ByVal value As Int64)
            _FkCreatorEmp = value
        End Set
    End Property

    Public Property NikCashLoan() As String
        Get
            NikCashLoan = _NikCashLoan
        End Get
        Set(ByVal value As String)
            _NikCashLoan = value
        End Set
    End Property

    Public Property NameCashLoan() As String
        Get
            NameCashLoan = _NameCashLoan
        End Get
        Set(ByVal value As String)
            _NameCashLoan = value
        End Set
    End Property

    Public Property CreatorDept() As String
        Get
            CreatorDept = _CreatorDept
        End Get
        Set(ByVal value As String)
            _CreatorDept = value
        End Set
    End Property

    Public Property CreatorPosition() As String
        Get
            CreatorPosition = _CreatorPosition
        End Get
        Set(ByVal value As String)
            _CreatorPosition = value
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

    Public Property LastEditorBy() As String
        Get
            LastEditorBy = _LastEditorBy
        End Get
        Set(ByVal value As String)
            _LastEditorBy = value
        End Set
    End Property

    Public ReadOnly Property LastEditorDate() As DateTime
        Get
            LastEditorDate = _LastEditorDate
        End Get
    End Property

    Public Property ApprovalStatus() As String
        Get
            ApprovalStatus = _ApprovalStatus
        End Get
        Set(ByVal value As String)
            _ApprovalStatus = value
        End Set
    End Property
    Public Property FkPICByEditorCashLoan() As Int64
        Get
            FkPICByEditorCashLoan = _FkPICByEditorCashLoan
        End Get
        Set(ByVal value As Int64)
            _FkPICByEditorCashLoan = value
        End Set
    End Property
    Public Property ApprovalRemarks() As String
        Get
            ApprovalRemarks = _ApprovalRemarks
        End Get
        Set(ByVal value As String)
            _ApprovalRemarks = value
        End Set
    End Property

    Public Property ApprovalLevel() As Integer
        Get
            ApprovalLevel = _ApprovalLevel
        End Get
        Set(ByVal value As Integer)
            _ApprovalLevel = value
        End Set
    End Property

    Public Property ApproverPosition() As Int64
        Get
            ApproverPosition = _ApproverPosition
        End Get
        Set(ByVal value As Int64)
            _ApproverPosition = value
        End Set
    End Property

    Public Property AlternatePosition() As Int64
        Get
            AlternatePosition = _AlternatePosition
        End Get
        Set(ByVal value As Int64)
            _AlternatePosition = value
        End Set
    End Property

    Public Property isCreatedNextProcess() As Boolean
        Get
            isCreatedNextProcess = _isCreatedNextProcess
        End Get
        Set(ByVal value As Boolean)
            _isCreatedNextProcess = value
        End Set
    End Property

    Public Property LoanPurpose() As String
        Get
            LoanPurpose = _LoanPurpose
        End Get
        Set(ByVal value As String)
            _LoanPurpose = value
        End Set
    End Property

    Public Property PreviousLoan() As Decimal
        Get
            PreviousLoan = _PreviousLoan
        End Get
        Set(ByVal value As Decimal)
            _PreviousLoan = value
        End Set
    End Property

    Public Property LoanNeeded() As Decimal
        Get
            LoanNeeded = _LoanNeeded
        End Get
        Set(ByVal value As Decimal)
            _LoanNeeded = value
        End Set
    End Property

    Public Property LoanMonth() As Integer
        Get
            LoanMonth = _LoanMonth
        End Get
        Set(ByVal value As Integer)
            _LoanMonth = value
        End Set
    End Property

    Public Property PaymentDetail() As DataTable
        Get
            PaymentDetail = _PaymentDetail
        End Get
        Set(ByVal value As DataTable)
            _PaymentDetail = value
        End Set
    End Property

    Public Property SearchCountCashBond() As Integer
        Get
            SearchCountCashBond = _SearchCountCashBond
        End Get
        Set(ByVal value As Integer)
            _SearchCountCashBond = value
        End Set
    End Property

    Public Property OrderTermCashBond() As String
        Get
            OrderTermCashBond = _OrderTermCashBond
        End Get
        Set(ByVal value As String)
            _OrderTermCashBond = value
        End Set
    End Property

    Public Property strSearch1CashBond() As String
        Get
            strSearch1CashBond = _strSearch1CashBond
        End Get
        Set(ByVal value As String)
            _strSearch1CashBond = value
        End Set
    End Property

    Public Property strSearch2CashBond() As String
        Get
            strSearch2CashBond = _strSearch2CashBond
        End Get
        Set(ByVal value As String)
            _strSearch2CashBond = value
        End Set
    End Property

    Public Property dtCashBond() As DataTable
        Get
            dtCashBond = _dtCashBond
        End Get
        Set(ByVal value As DataTable)
            _dtCashBond = value
        End Set
    End Property

    Public Property SearchTermCashBond() As String
        Get
            SearchTermCashBond = _SearchTermCashBond
        End Get
        Set(ByVal value As String)
            _SearchTermCashBond = value
        End Set
    End Property

    Public Property CurrentPageCashBond() As Integer
        Get
            CurrentPageCashBond = _CurrentPageCashBond
        End Get
        Set(ByVal value As Integer)
            _CurrentPageCashBond = value
        End Set
    End Property

    Public ReadOnly Property ResultCashBond() As Int64
        Get
            ResultCashBond = _ResultCashBond
        End Get
    End Property

    Public Property PICByCashBond() As Int64
        Get
            PICByCashBond = _PICByCashBond
        End Get
        Set(ByVal value As Int64)
            _PICByCashBond = value
        End Set
    End Property
    Public Property TypeCashBond() As String
        Get
            TypeCashBond = _TypeCashBond
        End Get
        Set(ByVal value As String)
            _TypeCashBond = value
        End Set
    End Property
    Public Property PICDateCashBond() As DateTime
        Get
            PICDateCashBond = _PICDateCashBond
        End Get
        Set(ByVal value As DateTime)
            _PICDateCashBond = value
        End Set
    End Property

    Public Property DescriptionCashBond() As String
        Get
            DescriptionCashBond = _DescriptionCashBond
        End Get
        Set(ByVal value As String)
            _DescriptionCashBond = value
        End Set
    End Property

    Public Property PageCashBond() As String
        Get
            PageCashBond = _PageCashBond
        End Get
        Set(ByVal value As String)
            _PageCashBond = value
        End Set
    End Property
    Public Property DeductSalary() As Boolean
        Get
            DeductSalary = _DeductSalary
        End Get
        Set(ByVal value As Boolean)
            _DeductSalary = value
        End Set
    End Property
    Public Property IsFullPaid() As Boolean
        Get
            IsFullPaid = _IsFullPaid
        End Get
        Set(ByVal value As Boolean)
            _IsFullPaid = value
        End Set
    End Property

#End Region

#Region "Retrieve"
    Public Function RetrieveCashBondSearchPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()

            SqlCmd.Parameters.Add("@CBCode", SqlDbType.VarChar, 50).Value = _strSearch1CashBond
            SqlCmd.Parameters.Add("@Department", SqlDbType.VarChar, 50).Value = _strSearch2CashBond

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCashBond
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCashBond
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCashBond
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "CashBondPop_RetrieveBySearch @CBCode,@Department,@SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveCashBondPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCashBond
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCashBond
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCashBond
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CashBondPop_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CashLoan_GetLastRunningNumber(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@CLForm", SqlDbType.VarChar, 10).Value = _FkCreatorUserCashLoan
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRD_CashBondGetLastRunningNumber @CLForm"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultCashLoan1 = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveCashInstallmentDtlEmployee(ByRef _DtDetail As DataSet, ByRef s_strErrorMessage As String) As Boolean


        Dim o_sqlConn As New SqlConnection(_IBSConnectionString)
        Dim o_sqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()

            With o_sqlCmd
                .Parameters.Add("@Employee", SqlDbType.VarChar, 50).Value = _Employee

                .CommandType = CommandType.Text
                .CommandText = "HRD_CashBond_DetailInstallment @Employee"
                .Connection = o_sqlConn
            End With

            Dim o_sqlDA As New SqlDataAdapter(o_sqlCmd)
            o_sqlDA.Fill(_DtDetail)

            Return True

        Catch ex As Exception
            s_strErrorMessage = ex.Message
            Return False
        Finally
            o_sqlConn.Close()
        End Try
    End Function
    Public Function RetrieveCashLoanApprovalSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@CashBondNo", SqlDbType.VarChar, 50).Value = _strSearch1CashBond
            SqlCmd.Parameters.Add("@Department", SqlDbType.VarChar, 100).Value = _strSearch2CashBond
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCashBond
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCashBond
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCashBond
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRD_CashBond_RetrieveBySearchApproval @CashBondNo, @Department,@SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveCashInstallmentDtlPK(ByRef _DtDetail As DataSet, ByRef s_strErrorMessage As String) As Boolean


        Dim o_sqlConn As New SqlConnection(_IBSConnectionString)
        Dim o_sqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()

            With o_sqlCmd
                .Parameters.Add("@Pk", SqlDbType.VarChar).Value = _PkCashBond

                .CommandType = CommandType.Text
                .CommandText = "HRD_CashBond_RetrieveByPk_Detail @Pk"
                .Connection = o_sqlConn
            End With

            Dim o_sqlDA As New SqlDataAdapter(o_sqlCmd)
            o_sqlDA.Fill(_DtDetail)

            Return True

        Catch ex As Exception
            s_strErrorMessage = ex.Message
            Return False
        Finally
            o_sqlConn.Close()
        End Try
    End Function
    Public Function RetrieveCashLoanApproval(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCashBond
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCashBond
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCashBond
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRD_CashBond_RetrieveAllApproval @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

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
            SqlCmd.Parameters.Add("@FkEmp", SqlDbType.VarChar, 100).Value = _FkCreatorEmp
            'SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CheckSalary @FkEmp"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultCashBond = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
        Return True
    End Function
    Public Function CheckCashLoan(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 25).Value = _NikCashLoan
            'SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRD_CashBond_Check @Code"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultCashBond = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
        Return True
    End Function
    Public Function CheckCashLoan_LastCheck(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 25).Value = _PICByCashBond
            'SqlCmd.Parameters.Add("@Loan_Needed", SqlDbType.Decimal, 18, 2).Value = _LoanNeeded
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRD_CashBond_CheckFullPaid @Code"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader
            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultCashBond = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CheckFullPaid(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 25).Value = _PICByCashBond
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRD_CashBond_CheckFullPaid @Code"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader
            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultCashBond = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function GetCheckbox_FullPaid(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByCashBond
            'SqlCmd.Parameters.Add("@Loan_Needed", SqlDbType.Decimal, 18, 2).Value = _LoanNeeded
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRDCashLoan_GetCheckboxFullPaid @PIC"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader
            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultCashBond = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function HRD_CashBond_GetLastRunningNumber(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@HRDForm", SqlDbType.VarChar, 10).Value = "EPSCL"
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRD_GetLastRunningNumber @HRDForm"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultCashBond = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveCashBond(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCashBond
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCashBond
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCashBond
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRD_CashBond_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveCashBonds(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkCashBond
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRD_CashBond_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("CashBondNo")) Then _Code = SqlDr("CashBondNo")
                If Not IsDBNull(SqlDr("FkCreatorEmp")) Then _FkCreatorEmp = SqlDr("FkCreatorEmp")
                If Not IsDBNull(SqlDr("CashLoanDate")) Then _DateCashLoan = SqlDr("CashLoanDate")
                If Not IsDBNull(SqlDr("CreatorBy")) Then _NikCashLoan = SqlDr("CreatorBy")
                If Not IsDBNull(SqlDr("CreatorName")) Then _NameCashLoan = SqlDr("CreatorName")
                If Not IsDBNull(SqlDr("FkCreatorDept")) Then _FkCreatorDept = SqlDr("FkCreatorDept")
                If Not IsDBNull(SqlDr("DepartmentName")) Then _DepartmentNameCashBond = SqlDr("DepartmentName")
                If Not IsDBNull(SqlDr("FkCreatePosition")) Then _FkCreatorPosition = SqlDr("FkCreatePosition")
                If Not IsDBNull(SqlDr("PositionName")) Then _PositionNameCashBond = SqlDr("PositionName")
                If Not IsDBNull(SqlDr("LoanPurpose")) Then _LoanPurpose = SqlDr("LoanPurpose")
                If Not IsDBNull(SqlDr("PreviousLoan")) Then _PreviousLoan = SqlDr("PreviousLoan")
                If Not IsDBNull(SqlDr("LoanNeeded")) Then _LoanNeeded = SqlDr("LoanNeeded")
                If Not IsDBNull(SqlDr("LoanMonth")) Then _LoanMonth = SqlDr("LoanMonth")
                If Not IsDBNull(SqlDr("DeductSalary")) Then _DeductSalary = SqlDr("DeductSalary")
                If Not IsDBNull(SqlDr("IsFullPaid")) Then _IsFullPaid = SqlDr("IsFullPaid")
                If Not IsDBNull(SqlDr("CreatedByCL")) Then _CreatorBy = SqlDr("CreatedByCL")
                If Not IsDBNull(SqlDr("LastApprovedByCL")) Then _LastEditorBy = SqlDr("LastApprovedByCL")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDate = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("ApprovalStatus_CashLoan")) Then _ApprovalStatus = SqlDr("ApprovalStatus_CashLoan")
                If Not IsDBNull(SqlDr("ApprovalRemaks_CashLoan")) Then _ApprovalRemarks = SqlDr("ApprovalRemaks_CashLoan")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveCashBondSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@CashBondNo", SqlDbType.VarChar, 20).Value = _strSearch1CashBond
            SqlCmd.Parameters.Add("@PkDepartment", SqlDbType.VarChar, 100).Value = _strSearch2CashBond
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCashBond
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCashBond
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCashBond
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRD_CashBond_RetrieveBySearch @CashBondNo, @PkDepartment, @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveCashLoanDetail(ByRef dtset As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkCLHeader", SqlDbType.BigInt).Value = _PkCashBond
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRD_CashBond_RetrieveByPk_Detail @FkCLHeader"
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

#End Region

#Region "Insert"

    Public Function CreateCashBond(ByRef strErrorMessage As String) As Boolean

        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc

            '---------- HEADER ----------
            SqlCmd.Parameters.Add("@CashBondNo", SqlDbType.VarChar, 20).Value = _Code
            SqlCmd.Parameters.Add("@CashBondDate", SqlDbType.DateTime).Value = _DateCashLoan
            SqlCmd.Parameters.Add("@FkCreatorEmp", SqlDbType.BigInt).Value = _FkCreatorEmp
            SqlCmd.Parameters.Add("@CreatorBy", SqlDbType.VarChar, 20).Value = _NikCashLoan
            SqlCmd.Parameters.Add("@CreatorName", SqlDbType.VarChar, 50).Value = _NameCashLoan
            SqlCmd.Parameters.Add("@CreatorDept", SqlDbType.VarChar, 50).Value = _FkCreatorDept
            SqlCmd.Parameters.Add("@CreatorPosition", SqlDbType.VarChar, 50).Value = _FkCreatorPosition
            'SqlCmd.Parameters.Add("@ApprovalStatus", SqlDbType.VarChar, 50).Value = _ApprovalStatus
            SqlCmd.Parameters.Add("@LoanPurpose", SqlDbType.VarChar, 100).Value = _LoanPurpose
            SqlCmd.Parameters.Add("@PreviousLoan", SqlDbType.Decimal, 18, 2).Value = _PreviousLoan
            SqlCmd.Parameters.Add("@LoanNeeded", SqlDbType.Decimal, 18, 2).Value = _LoanNeeded
            SqlCmd.Parameters.Add("@LoanMonth", SqlDbType.Int).Value = _LoanMonth
            SqlCmd.Parameters.Add("@Deduct", SqlDbType.Bit).Value = _DeductSalary
            SqlCmd.Parameters.Add("@IsFullPaid", SqlDbType.Bit).Value = _IsFullPaid
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByCashBond
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRD_CashBond_Insert @CashBondNo, @CashBondDate, @FkCreatorEmp, @CreatorBy, @CreatorName, @CreatorDept, @CreatorPosition, @LoanPurpose, @PreviousLoan, @LoanNeeded, @LoanMonth,@Deduct,@IsFullPaid,@PIC,@PICPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkCashBond = Convert.ToInt64(SqlDr("Result"))
            End While

            SqlDr.Close()

            If _PkCashBond = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            For i As Integer = 0 To _dtCashBond.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@FkEmpLoan", SqlDbType.BigInt).Value = _PkCashBond
                SqlCmd.Parameters.Add("@PaymentDate", SqlDbType.Date).Value = _dtCashBond.Rows(i).Item("PaymentDate").ToString()
                SqlCmd.Parameters.Add("@PayAmount", SqlDbType.Decimal, 18, 2).Value = _dtCashBond.Rows(i).Item("PayAmount").ToString()
                'SqlCmd.Parameters.Add("@intCount", SqlDbType.Bit).Value = 0

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "HRD_CashBond_Insert_Detail @FKEmpLoan, @PaymentDate, @PayAmount"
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
    'Public Function CreateCashBondDetail(ByRef strErrorMessage As String) As Boolean

    '    Dim SqlConn As New SqlConnection(_IBSConnectionString)
    '    Dim SqlTransc As SqlTransaction
    '    Dim SqlCmd As New SqlCommand
    '    Try
    '        If _PkCashBond = 0 Then
    '            Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
    '        End If

    '        SqlConn.Open()
    '        SqlTransc = SqlConn.BeginTransaction
    '        SqlCmd.Transaction = SqlTransc

    '        For i As Integer = 0 To _PaymentDetail.Rows.Count - 1
    '            SqlCmd.Parameters.Clear()
    '            SqlCmd.Parameters.Add("@FkEmpLoan", SqlDbType.BigInt).Value = _PkCashBond
    '            SqlCmd.Parameters.Add("@PaymentDate", SqlDbType.Date).Value = _PaymentDetail.Rows(i).Item("PaymentDate").ToString()
    '            SqlCmd.Parameters.Add("@PayAmount", SqlDbType.Decimal, 18, 2).Value = _PaymentDetail.Rows(i).Item("PayAmount").ToString()
    '            SqlCmd.Parameters.Add("@intCount", SqlDbType.Int).Value = i

    '            SqlCmd.CommandType = CommandType.Text
    '            SqlCmd.CommandText = "HRD_CashBond_Insert_Detail @FKEmpLoan, @PaymentDate, @PayAmount, @intCount "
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

#End Region

#Region "Edit"

    Public Function EditCashBond(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            '---------- HEADER ----------
            SqlCmd.Parameters.Add("@PkCashBond", SqlDbType.BigInt).Value = _PkCashBond
            SqlCmd.Parameters.Add("@CashBondNo", SqlDbType.VarChar, 20).Value = _Code
            SqlCmd.Parameters.Add("@CashBondDate", SqlDbType.DateTime).Value = _DateCashLoan
            SqlCmd.Parameters.Add("@FkCreatorEmp", SqlDbType.BigInt).Value = _FkCreatorEmp
            SqlCmd.Parameters.Add("@CreatorBy", SqlDbType.VarChar, 20).Value = _NikCashLoan
            SqlCmd.Parameters.Add("@CreatorName", SqlDbType.VarChar, 50).Value = _NameCashLoan
            SqlCmd.Parameters.Add("@CreatorDept", SqlDbType.BigInt).Value = _FkCreatorDept
            SqlCmd.Parameters.Add("@CreatorPosition", SqlDbType.BigInt).Value = _FkCreatorPosition
            'SqlCmd.Parameters.Add("@ApprovalStatus", SqlDbType.VarChar, 50).Value = _ApprovalStatus
            SqlCmd.Parameters.Add("@LoanPurpose", SqlDbType.VarChar, 100).Value = _LoanPurpose
            SqlCmd.Parameters.Add("@PreviousLoan", SqlDbType.Decimal, 18, 2).Value = _PreviousLoan
            SqlCmd.Parameters.Add("@LoanNeeded", SqlDbType.Decimal, 18, 2).Value = _LoanNeeded
            SqlCmd.Parameters.Add("@LoanMonth", SqlDbType.Int).Value = _LoanMonth
            SqlCmd.Parameters.Add("@Deduct", SqlDbType.Bit).Value = _DeductSalary
            SqlCmd.Parameters.Add("@IsFullPaid", SqlDbType.Bit).Value = _IsFullPaid
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByCashBond
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRD_CashBond_Edit @PkCashBond,@CashBondNo, @CashBondDate, @FkCreatorEmp, @CreatorBy, @CreatorName, @CreatorDept, @CreatorPosition, @LoanPurpose, @PreviousLoan, @LoanNeeded, @LoanMonth ,@Deduct, @IsFullPaid ,@PIC ,@PICPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkCashBond = SqlDr("Result")
            End While

            SqlDr.Close()

            If _PkCashBond = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkCashBond
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRD_CashBondDetail_Delete @Pk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtCashBond.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@FkEmpLoan", SqlDbType.BigInt).Value = _PkCashBond
                SqlCmd.Parameters.Add("@PaymentDate", SqlDbType.Date).Value = _dtCashBond.Rows(i).Item("PaymentDate")
                SqlCmd.Parameters.Add("@PayAmount", SqlDbType.Decimal, 18, 2).Value = _dtCashBond.Rows(i).Item("PayAmount").ToString()
                'SqlCmd.Parameters.Add("@intCount", SqlDbType.Int).Value = i

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "HRD_CashBond_Insert_Detail @FKEmpLoan, @PaymentDate, @PayAmount"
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
    Public Function EditCashBondByHRDAdmin(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            '---------- HEADER ----------
            SqlCmd.Parameters.Add("@PkCashBond", SqlDbType.BigInt).Value = _PkCashBond
            SqlCmd.Parameters.Add("@CashBondNo", SqlDbType.VarChar, 20).Value = _Code
            SqlCmd.Parameters.Add("@CashBondDate", SqlDbType.DateTime).Value = _DateCashLoan
            SqlCmd.Parameters.Add("@FkCreatorEmp", SqlDbType.BigInt).Value = _FkCreatorEmp
            SqlCmd.Parameters.Add("@CreatorBy", SqlDbType.VarChar, 20).Value = _NikCashLoan
            SqlCmd.Parameters.Add("@CreatorName", SqlDbType.VarChar, 50).Value = _NameCashLoan
            SqlCmd.Parameters.Add("@CreatorDept", SqlDbType.BigInt).Value = _FkCreatorDept
            SqlCmd.Parameters.Add("@CreatorPosition", SqlDbType.BigInt).Value = _FkCreatorPosition
            'SqlCmd.Parameters.Add("@ApprovalStatus", SqlDbType.VarChar, 50).Value = _ApprovalStatus
            SqlCmd.Parameters.Add("@LoanPurpose", SqlDbType.VarChar, 100).Value = _LoanPurpose
            SqlCmd.Parameters.Add("@PreviousLoan", SqlDbType.Decimal, 18, 2).Value = _PreviousLoan
            SqlCmd.Parameters.Add("@LoanNeeded", SqlDbType.Decimal, 18, 2).Value = _LoanNeeded
            SqlCmd.Parameters.Add("@LoanMonth", SqlDbType.Int).Value = _LoanMonth
            SqlCmd.Parameters.Add("@Deduct", SqlDbType.Bit).Value = _DeductSalary
            SqlCmd.Parameters.Add("@IsFullPaid", SqlDbType.Bit).Value = _IsFullPaid
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByCashBond
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRD_CashBond_Edit_HRDAdmin @PkCashBond,@CashBondNo, @CashBondDate, @FkCreatorEmp, @CreatorBy, @CreatorName, @CreatorDept, @CreatorPosition, @LoanPurpose, @PreviousLoan, @LoanNeeded, @LoanMonth,@Deduct,@IsFullPaid,@PIC,@PICPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkCashBond = SqlDr("Result")
            End While

            SqlDr.Close()

            If _PkCashBond = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            'SqlCmd = New SqlCommand
            'SqlCmd.Transaction = SqlTransc
            'SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkCashBond
            'SqlCmd.CommandType = CommandType.Text
            'SqlCmd.CommandText = "HRD_CashBondDetail_Delete @Pk"
            'SqlCmd.Connection = SqlConn
            'SqlCmd.ExecuteNonQuery()

            'For i As Integer = 0 To _dtCashBond.Rows.Count - 1
            '    SqlCmd.Parameters.Clear()
            '    SqlCmd.Parameters.Add("@FkEmpLoan", SqlDbType.BigInt).Value = _PkCashBond
            '    SqlCmd.Parameters.Add("@PaymentDate", SqlDbType.Date).Value = _dtCashBond.Rows(i).Item("PaymentDate")
            '    SqlCmd.Parameters.Add("@PayAmount", SqlDbType.Decimal, 18, 2).Value = _dtCashBond.Rows(i).Item("PayAmount").ToString()
            '    'SqlCmd.Parameters.Add("@intCount", SqlDbType.Int).Value = i

            '    SqlCmd.CommandType = CommandType.Text
            '    SqlCmd.CommandText = "HRD_CashBond_Insert_Detail @FKEmpLoan, @PaymentDate, @PayAmount"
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
    Public Function EditCashBondDetail(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc

            For i As Integer = 0 To _PaymentDetail.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@FkEmpLoan", SqlDbType.BigInt).Value = _PkCashBond
                SqlCmd.Parameters.Add("@PaymentDate", SqlDbType.Date).Value = _PaymentDetail.Rows(i).Item("PaymentDate").ToString()
                SqlCmd.Parameters.Add("@PayAmount", SqlDbType.Decimal, 18, 2).Value = _PaymentDetail.Rows(i).Item("PayAmount").ToString()

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "HRD_CashBond_Edit_Detail @FKEmpLoan, @PaymentDate, @PayAmount"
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

    Public Function DeleteCashBond(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PkCashBond", SqlDbType.BigInt).Value = _PkCashBond
            SqlCmd.Parameters.Add("@LastEditorBy", SqlDbType.BigInt).Value = _PICByCashBond
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRD_CashBond_Delete @PkCashBond, @LastEditorBy"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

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

    'Cash Loan'
    Public Function ApproveCashLoan(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkCashBond
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorCashLoan
            'SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionCL
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarks
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRD_CashBond_Approve @Pk, @PIC, @PICPosition, @ApprovalRemarks"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkCashBond = SqlDr("Result")
            End While
            SqlDr.Close()

            If _PkCashBond = 0 Then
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

    Public Function PendingCashLoan(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkCashBond
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorCashLoan
            'SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionCL
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarks
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRD_CashBond_Pending @Pk, @PIC, @PICPosition, @ApprovalRemarks"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RejectCashLoan(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkCashBond
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _FkPICByEditorCashLoan
            'SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _EditorPositionCL
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarks
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "HRD_CashBond_Reject @Pk, @PIC, @PICPosition, @ApprovalRemarks"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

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
    Public Function CreateAccessTrailCashBond(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByCashBond
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateCashBond
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageCashBond
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionCashBond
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

    Public Function CreateActionTrailCashBond(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageCashBond
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeCashBond
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByCashBond
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateCashBond
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionCashBond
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
End Class
