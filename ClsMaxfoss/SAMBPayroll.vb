Imports System.Data.SqlClient
Imports System.Configuration
Public Class SAMBPayroll
    Dim _IBSConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString()

    Dim _Pk As Int64
    Dim _Nik As String
    Dim _EmployeeName As String
    Dim _Fk_MsPosition As Int64
    Dim _PositionName As String
    Dim _TaxStatus As String
    Dim _Grade As Integer
    Dim _BasicSalary As Decimal
    Dim _ContractAllowance As Decimal
    Dim _MealAllowanceSalary As Decimal
    Dim _EmploymentAllowance As Decimal
    Dim _PositionAllowanceSalary As Decimal
    Dim _PremiAllowance As Decimal
    Dim _OthersAllowance As Decimal
    Dim _OvertimeAllowance As Decimal
    Dim _JamsostekAllowance As Decimal
    Dim _TotalSalary As Decimal
    Dim _DescriptionSalary As String
    Dim _PICBy As Int64
    Dim _PICDate As DateTime
    Dim _Page As String
    Dim _Type As String
    Dim _Description As String
    Dim _SearchTerm As String
    Dim _CurrentPage As Integer
    Dim _Result As Integer
    Dim _OrderTerm As String
    Dim _strSearch1 As String
    Dim _strSearch2 As String


#Region "Property"
    Public Property Pk As Int64
        Get
            Pk = _Pk
        End Get
        Set(ByVal value As Int64)
            _Pk = value
        End Set
    End Property
    Public Property NIK As String
        Get
            NIK = _Nik
        End Get
        Set(ByVal value As String)
            _Nik = value
        End Set
    End Property
    Public Property EmployeeName As String
        Get
            EmployeeName = _EmployeeName
        End Get
        Set(ByVal value As String)
            _EmployeeName = value
        End Set
    End Property
    Public Property Fk_MsPosition As Int64
        Get
            Fk_MsPosition = _Fk_MsPosition
        End Get
        Set(ByVal value As Int64)
            _Fk_MsPosition = value
        End Set
    End Property
    Public Property PositionName As String
        Get
            PositionName = _PositionName
        End Get
        Set(ByVal value As String)
            _PositionName = value
        End Set
    End Property
    Public Property TaxStatus As String
        Get
            TaxStatus = _TaxStatus
        End Get
        Set(ByVal value As String)
            _TaxStatus = value
        End Set
    End Property
    Public Property Grade As String
        Get
            Grade = _Grade
        End Get
        Set(ByVal value As String)
            _Grade = value
        End Set
    End Property
    Public Property BasicSalary As Decimal
        Get
            BasicSalary = _BasicSalary
        End Get
        Set(ByVal value As Decimal)
            _BasicSalary = value
        End Set
    End Property
    Public Property ContractAllowance As Decimal
        Get
            ContractAllowance = _ContractAllowance
        End Get
        Set(ByVal value As Decimal)
            _ContractAllowance = value
        End Set
    End Property
    Public Property MealAllowanceSalary As Decimal
        Get
            MealAllowanceSalary = _MealAllowanceSalary
        End Get
        Set(ByVal value As Decimal)
            _MealAllowanceSalary = value
        End Set
    End Property
    Public Property EmploymentAllowance As Decimal
        Get
            EmploymentAllowance = _EmploymentAllowance
        End Get
        Set(ByVal value As Decimal)
            _EmploymentAllowance = value
        End Set
    End Property
    Public Property PositionAllowanceSalary As Decimal
        Get
            PositionAllowanceSalary = _PositionAllowanceSalary
        End Get
        Set(ByVal value As Decimal)
            _PositionAllowanceSalary = value
        End Set
    End Property
    Public Property PremiAllowance As Decimal
        Get
            PremiAllowance = _PremiAllowance
        End Get
        Set(ByVal value As Decimal)
            _PremiAllowance = value
        End Set
    End Property
    Public Property OthersAllowance As Decimal
        Get
            OthersAllowance = _OthersAllowance
        End Get
        Set(ByVal value As Decimal)
            _OthersAllowance = value
        End Set
    End Property
    Public Property OvertimeAllowance As Decimal
        Get
            OvertimeAllowance = _OvertimeAllowance
        End Get
        Set(ByVal value As Decimal)
            _OvertimeAllowance = value
        End Set
    End Property
    Public Property JamsostekAllowance As Decimal
        Get
            JamsostekAllowance = _JamsostekAllowance
        End Get
        Set(ByVal value As Decimal)
            _JamsostekAllowance = value
        End Set
    End Property
    Public Property TotalSalary As Decimal
        Get
            TotalSalary = _TotalSalary
        End Get
        Set(ByVal value As Decimal)
            _TotalSalary = value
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
    Public Property PICBy As Int64
        Get
            PICBy = _PICBy
        End Get
        Set(ByVal value As Int64)
            _PICBy = value
        End Set
    End Property
    Public Property PICDate As DateTime
        Get
            PICDate = _PICDate
        End Get
        Set(ByVal value As DateTime)
            _PICDate = value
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
    Public Property SearchTerm As String
        Get
            SearchTerm = _SearchTerm
        End Get
        Set(ByVal value As String)
            _SearchTerm = value
        End Set
    End Property
    Public Property CurrentPage As Integer
        Get
            CurrentPage = _CurrentPage
        End Get
        Set(ByVal value As Integer)
            _CurrentPage = value
        End Set
    End Property
    Public Property Description As String
        Get
            Description = _Description
        End Get
        Set(ByVal value As String)
            _Description = value
        End Set
    End Property
    Public Property Result As Integer
        Get
            Result = _Result
        End Get
        Set(ByVal value As Integer)
            _Result = value
        End Set
    End Property
    Public Property OrderTerm As String
        Get
            OrderTerm = _OrderTerm
        End Get
        Set(ByVal value As String)
            _OrderTerm = value
        End Set
    End Property
    Public Property strSearch1 As String
        Get
            strSearch1 = _strSearch1
        End Get
        Set(ByVal value As String)
            _strSearch1 = value
        End Set
    End Property
    Public Property strSearch2 As String
        Get
            strSearch2 = _strSearch2
        End Get
        Set(ByVal value As String)
            _strSearch2 = value
        End Set
    End Property
#End Region

#Region "Audit Trail"
    Public Function CreateAccessTrailSalarySAMBPayroll(ByRef strErrorMessage As String) As Boolean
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

    Public Function CreateActionTrailSalarySAMBPayroll(ByRef strErrorMessage As String) As Boolean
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
#End Region

#Region "Retrieve"
    Public Function RetrieveSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _strSearch2
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "SalarySAMBPayroll_RetrieveBySearch @Code,@Name,@SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CheckSalarySAMBPayroll(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Nik
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalarySAMBPayroll_Check @Code"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_MsSalarySAMBPayroll")) Then _Result = SqlDr("Pk_MsSalarySAMBPayroll")
                _Pk = SqlDr("Pk_MsSalarySAMBPayroll")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveSalarySAMBPayroll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalarySAMBPayroll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveSalarySAMBPayrollbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalarySAMBPayroll_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("Code")) Then _Nik = SqlDr("Code")
                If Not IsDBNull(SqlDr("EmployeeName")) Then _EmployeeName = SqlDr("EmployeeName")
                If Not IsDBNull(SqlDr("fk_MsPosition")) Then _Fk_MsPosition = SqlDr("fk_MsPosition")
                If Not IsDBNull(SqlDr("PositionName")) Then _PositionName = SqlDr("PositionName")
                If Not IsDBNull(SqlDr("TaxStatus")) Then _TaxStatus = SqlDr("TaxStatus")
                If Not IsDBNull(SqlDr("Grade")) Then _Grade = SqlDr("Grade")
                If Not IsDBNull(SqlDr("BasicSalary")) Then _BasicSalary = SqlDr("BasicSalary")
                If Not IsDBNull(SqlDr("ContractAllowance")) Then _ContractAllowance = SqlDr("ContractAllowance")
                If Not IsDBNull(SqlDr("MealAllowance")) Then _MealAllowanceSalary = SqlDr("MealAllowance")
                If Not IsDBNull(SqlDr("EmploymentAllowance")) Then _EmploymentAllowance = SqlDr("EmploymentAllowance")
                If Not IsDBNull(SqlDr("PositionAllowance")) Then _PositionAllowanceSalary = SqlDr("PositionAllowance")
                If Not IsDBNull(SqlDr("PremiAllowance")) Then _PremiAllowance = SqlDr("PremiAllowance")
                If Not IsDBNull(SqlDr("OthersAllowance")) Then _OthersAllowance = SqlDr("OthersAllowance")
                If Not IsDBNull(SqlDr("JamsostekAllowance")) Then _JamsostekAllowance = SqlDr("JamsostekAllowance")
                If Not IsDBNull(SqlDr("TotalSalary")) Then _TotalSalary = SqlDr("TotalSalary")
                If Not IsDBNull(SqlDr("Description")) Then _DescriptionSalary = SqlDr("Description")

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
    Public Function CreateSalarySAMBPayroll(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Nik", SqlDbType.VarChar, 20).Value = _Nik
            SqlCmd.Parameters.Add("@EmployeeName", SqlDbType.VarChar, 50).Value = _EmployeeName
            SqlCmd.Parameters.Add("@TaxStatus", SqlDbType.VarChar, 10).Value = _TaxStatus
            SqlCmd.Parameters.Add("@Grade", SqlDbType.Int).Value = _Grade
            SqlCmd.Parameters.Add("@BasicSalary", SqlDbType.Decimal).Value = _BasicSalary
            SqlCmd.Parameters.Add("@ContractAllowance", SqlDbType.Decimal).Value = _ContractAllowance
            SqlCmd.Parameters.Add("@MealAllowance", SqlDbType.Decimal).Value = _MealAllowanceSalary
            SqlCmd.Parameters.Add("@EmploymentAllowance", SqlDbType.Decimal).Value = _EmploymentAllowance
            SqlCmd.Parameters.Add("@PositionAllowance", SqlDbType.Decimal).Value = _PositionAllowanceSalary
            SqlCmd.Parameters.Add("@PremiAllowance", SqlDbType.Decimal).Value = _PremiAllowance
            SqlCmd.Parameters.Add("@OvertimeAllowance", SqlDbType.Decimal).Value = _OvertimeAllowance
            SqlCmd.Parameters.Add("@OthersAllowance", SqlDbType.BigInt).Value = _OthersAllowance
            SqlCmd.Parameters.Add("@JamsostekAllowance", SqlDbType.Decimal).Value = _JamsostekAllowance
            SqlCmd.Parameters.Add("@TotalSalary", SqlDbType.BigInt).Value = _TotalSalary
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 50).Value = _DescriptionSalary
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBy
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalarySAMBPayroll_Insert @Nik,@EmployeeName,@TaxStatus,@Grade,@BasicSalary,@ContractAllowance,@MealAllowance,@EmploymentAllowance,@PositionAllowance,@PremiAllowance,@OvertimeAllowance,@OthersAllowance,@JamsostekAllowance,@TotalSalary,@Description,@PIC"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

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
    Public Function EditSalarySAMBPayroll(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@TaxStatus", SqlDbType.VarChar, 10).Value = _TaxStatus
            SqlCmd.Parameters.Add("@Grade", SqlDbType.Int).Value = _Grade
            SqlCmd.Parameters.Add("@BasicSalary", SqlDbType.Decimal).Value = _BasicSalary
            SqlCmd.Parameters.Add("@ContractAllowance", SqlDbType.Decimal).Value = _ContractAllowance
            SqlCmd.Parameters.Add("@MealAllowance", SqlDbType.Decimal).Value = _MealAllowanceSalary
            SqlCmd.Parameters.Add("@EmploymentAllowance", SqlDbType.Decimal).Value = _EmploymentAllowance
            SqlCmd.Parameters.Add("@PositionAllowance", SqlDbType.Decimal).Value = _PositionAllowanceSalary
            SqlCmd.Parameters.Add("@PremiAllowance", SqlDbType.Decimal).Value = _PremiAllowance
            SqlCmd.Parameters.Add("@OvertimeAllowance", SqlDbType.Decimal).Value = _OvertimeAllowance
            SqlCmd.Parameters.Add("@OthersAllowance", SqlDbType.BigInt).Value = _OthersAllowance
            SqlCmd.Parameters.Add("@JamsostekAllowance", SqlDbType.Decimal).Value = _JamsostekAllowance
            SqlCmd.Parameters.Add("@TotalSalary", SqlDbType.BigInt).Value = _TotalSalary
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 50).Value = _DescriptionSalary
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBy

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalarySAMBPayroll_Edit @Pk,@TaxStatus,@Grade,@BasicSalary,@ContractAllowance,@MealAllowance,@EmploymentAllowance,@PositionAllowance,@PremiAllowance,@OvertimeAllowance,@OthersAllowance,@JamsostekAllowance,@TotalSalary,@Description,@PIC"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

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
    Public Function RemoveSalarySAMBPayroll(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "SalarySAMBPayroll_Delete @Pk, @PIC"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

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
