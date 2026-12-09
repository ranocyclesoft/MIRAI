Imports System.Data.SqlClient
Imports System.Configuration

Public Class ClsUtility
    Dim _IBSConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString()
    Dim _PkEmpReminder As Int64
    Dim _EmpReminderCode As String
    Dim _EmpReminderName As String
    Dim _ReminderBefore As Integer
    Dim _EmpReminderDate As DateTime
    Dim _EmpReminderDueDate As DateTime
    Dim _FkEmployee As Int64
    Dim _DescriptionEmpReminder As String
    Dim _FkPlant As Int64
    Dim _ReminderDone As Boolean

    Dim _PICByEmpReminder As Int64
    Dim _PICDateEmpReminder As DateTime
    Dim _PageEmpReminder As String
    Dim _TypeEmpReminder As String
    Dim _SearchTermEmpReminder As String
    Dim _CurrentPageEmpReminder As Integer
    Dim _ResultEmpReminder As Integer
    Dim _OrderTermEmpReminder As String

    Dim _strSearch1EmpReminder As String
    Dim _strSearch2EmpReminder As String
    Dim _strSearch3EmpReminder As String
    Dim _strSearch4EmpReminder As String
    Dim _strSearch5EmpReminder As Int64
    Dim _strSearch6EmpReminder As Int64
    Dim _strSearch7EmpReminder As String
    Dim _strSearch8EmpReminder As String

    Dim _DescriptionER As String
    Dim _EmployeeName As String
    Dim _PlantName As String
    Dim _CreatedByER As String
    Dim _LastEditorDate As DateTime

    Dim _PICPositionER As Int64
    Dim _FkPICByEditorER As Int64
    Dim _EditorPositionER As Int64

    Dim _ResultEmpReminderAuto As String
    Dim _Fk_CreatorUserEmpReminder As Int64
    Dim _FKBranchEmp As Int64
    Dim _BranchEmp As String

    Dim _ReminderDoneDetail As String

    Dim _FkDepartment As Int64
    Dim _DepartmentCode As String
    Dim _DepartmentName As String


#Region "Property"
    'Employee Reminder' 
    Public Property DepartmentName() As String
        Get
            DepartmentName = _DepartmentName
        End Get
        Set(ByVal value As String)
            _DepartmentName = value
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
    Public Property FkDepartment() As Int64
        Get
            FkDepartment = _FkDepartment
        End Get
        Set(ByVal value As Int64)
            _FkDepartment = value
        End Set
    End Property
    Public Property ReminderDoneDetail() As String
        Get
            ReminderDoneDetail = _ReminderDoneDetail
        End Get
        Set(ByVal value As String)
            _ReminderDoneDetail = value
        End Set
    End Property
    Public Property ReminderDone() As Boolean
        Get
            ReminderDone = _ReminderDone
        End Get
        Set(ByVal value As Boolean)
            _ReminderDone = value
        End Set
    End Property
    Public Property BranchEmp() As String
        Get
            BranchEmp = _BranchEmp
        End Get
        Set(ByVal value As String)
            _BranchEmp = value
        End Set
    End Property
    Public Property FkBranchEmp() As Int64
        Get
            FkBranchEmp = _FKBranchEmp
        End Get
        Set(ByVal value As Int64)
            _FKBranchEmp = value
        End Set
    End Property
    Public Property TypeEmpReminder() As String
        Get
            TypeEmpReminder = _TypeEmpReminder
        End Get
        Set(ByVal value As String)
            _TypeEmpReminder = value
        End Set
    End Property


    Public Property ReminderBefore() As Integer
        Get
            ReminderBefore = _ReminderBefore
        End Get
        Set(ByVal value As Integer)
            _ReminderBefore = value
        End Set
    End Property
    Public Property FkPICByEditorER() As Int64
        Get
            FkPICByEditorER = _FkPICByEditorER
        End Get
        Set(ByVal value As Int64)
            _FkPICByEditorER = value
        End Set
    End Property

    Public Property EditorPositionER() As Int64
        Get
            EditorPositionER = _EditorPositionER
        End Get
        Set(ByVal value As Int64)
            _EditorPositionER = value
        End Set
    End Property


    Public Property PkEmpReminder() As Int64
        Get
            PkEmpReminder = _PkEmpReminder
        End Get
        Set(ByVal value As Int64)
            _PkEmpReminder = value
        End Set
    End Property
    Public Property EmpReminderCode() As String
        Get
            EmpReminderCode = _EmpReminderCode
        End Get
        Set(ByVal value As String)
            _EmpReminderCode = value
        End Set
    End Property

    Public Property EmpReminderName() As String
        Get
            EmpReminderName = _EmpReminderName
        End Get
        Set(ByVal value As String)
            _EmpReminderName = value
        End Set
    End Property

    Public Property CreatedByER() As String
        Get
            CreatedByER = _CreatedByER
        End Get
        Set(ByVal value As String)
            _CreatedByER = value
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

    Public Property EmpReminderDueDate() As DateTime
        Get
            EmpReminderDueDate = _EmpReminderDueDate
        End Get
        Set(ByVal value As DateTime)
            _EmpReminderDueDate = value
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
    Public Property PlantName() As String
        Get
            PlantName = _PlantName
        End Get
        Set(ByVal value As String)
            _PlantName = value
        End Set
    End Property
    Public Property EmpReminderDate() As DateTime
        Get
            EmpReminderDate = _EmpReminderDate
        End Get
        Set(ByVal value As DateTime)
            _EmpReminderDate = value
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
    Public Property DescriptionEmpReminder() As String
        Get
            DescriptionEmpReminder = _DescriptionEmpReminder
        End Get
        Set(ByVal value As String)
            _DescriptionEmpReminder = value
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

    Public Property PICByEmpReminder() As Int64
        Get
            PICByEmpReminder = _PICByEmpReminder
        End Get
        Set(ByVal value As Int64)
            _PICByEmpReminder = value
        End Set
    End Property

    Public Property PICDateEmpReminder() As DateTime
        Get
            PICDateEmpReminder = _PICDateEmpReminder
        End Get
        Set(ByVal value As DateTime)
            _PICDateEmpReminder = value
        End Set
    End Property

    Public Property strSearch1EmpReminder() As String
        Get
            strSearch1EmpReminder = _strSearch1EmpReminder
        End Get
        Set(ByVal value As String)
            _strSearch1EmpReminder = value
        End Set
    End Property
    Public Property strSearch3EmpReminder() As String
        Get
            strSearch3EmpReminder = _strSearch3EmpReminder
        End Get
        Set(ByVal value As String)
            _strSearch3EmpReminder = value
        End Set
    End Property

    Public Property strSearch4EmpReminder() As String
        Get
            strSearch4EmpReminder = _strSearch4EmpReminder
        End Get
        Set(ByVal value As String)
            _strSearch4EmpReminder = value
        End Set
    End Property
    Public Property strSearch5EmpReminder() As Int64
        Get
            strSearch5EmpReminder = _strSearch5EmpReminder
        End Get
        Set(ByVal value As Int64)
            _strSearch5EmpReminder = value
        End Set
    End Property
    Public Property strSearch6EmpReminder() As Int64
        Get
            strSearch6EmpReminder = _strSearch6EmpReminder
        End Get
        Set(ByVal value As Int64)
            _strSearch6EmpReminder = value
        End Set
    End Property
    Public Property strSearch7EmpReminder() As String
        Get
            strSearch7EmpReminder = _strSearch7EmpReminder
        End Get
        Set(ByVal value As String)
            _strSearch7EmpReminder = value
        End Set
    End Property
    Public Property strSearch8EmpReminder() As String
        Get
            strSearch8EmpReminder = _strSearch8EmpReminder
        End Get
        Set(ByVal value As String)
            _strSearch8EmpReminder = value
        End Set
    End Property
    Public Property DescriptionER() As String
        Get
            DescriptionER = _DescriptionER
        End Get
        Set(ByVal value As String)
            _DescriptionER = value
        End Set
    End Property

    Public Property PICPositionER() As String
        Get
            PICPositionER = _PICPositionER
        End Get
        Set(ByVal value As String)
            _PICPositionER = value
        End Set
    End Property

    Public Property strSearch2EmpReminder() As String
        Get
            strSearch2EmpReminder = _strSearch2EmpReminder
        End Get
        Set(ByVal value As String)
            _strSearch2EmpReminder = value
        End Set
    End Property

    Public Property SearchTermEmpReminder() As String
        Get
            SearchTermEmpReminder = _SearchTermEmpReminder
        End Get
        Set(ByVal value As String)
            _SearchTermEmpReminder = value
        End Set
    End Property

    Public Property CurrentPageEmpReminder() As Integer
        Get
            CurrentPageEmpReminder = _CurrentPageEmpReminder
        End Get
        Set(ByVal value As Integer)
            _CurrentPageEmpReminder = value
        End Set
    End Property

    Public ReadOnly Property ResultEmpReminder() As Integer
        Get
            ResultEmpReminder = _ResultEmpReminder
        End Get
    End Property

    Public Property OrderTermEmpReminder() As String
        Get
            OrderTermEmpReminder = _OrderTermEmpReminder
        End Get
        Set(ByVal value As String)
            _OrderTermEmpReminder = value
        End Set
    End Property
    Public Property PageEmpReminder() As String
        Get
            PageEmpReminder = _PageEmpReminder
        End Get
        Set(ByVal value As String)
            _PageEmpReminder = value
        End Set
    End Property
    Public Property Fk_CreatorUserEmpReminder() As Int64
        Get
            Fk_CreatorUserEmpReminder = _Fk_CreatorUserEmpReminder
        End Get
        Set(ByVal value As Int64)
            _Fk_CreatorUserEmpReminder = value
        End Set
    End Property
    Public ReadOnly Property ResultEmpReminderAuto() As String
        Get
            ResultEmpReminderAuto = _ResultEmpReminderAuto
        End Get
    End Property

#End Region



#Region "Retrieve"

    Public Function RetrieveEmployeeReminderbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkEmpReminder
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "EmployeeReminder_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("EmpReminderCode")) Then _EmpReminderCode = SqlDr("EmpReminderCode")
                If Not IsDBNull(SqlDr("EmpReminderDate")) Then _EmpReminderDate = SqlDr("EmpReminderDate")
                If Not IsDBNull(SqlDr("EmpReminderName")) Then _EmpReminderName = SqlDr("EmpReminderName")
                If Not IsDBNull(SqlDr("ReminderBefore")) Then _ReminderBefore = SqlDr("ReminderBefore")
                If Not IsDBNull(SqlDr("EmpReminderDueDate")) Then _EmpReminderDueDate = SqlDr("EmpReminderDueDate")
                If Not IsDBNull(SqlDr("Fk_MsEmployee")) Then _FkEmployee = SqlDr("Fk_MsEmployee")
                If Not IsDBNull(SqlDr("Fk_Plant")) Then _FkPlant = SqlDr("Fk_Plant")
                If Not IsDBNull(SqlDr("DescriptionEmpReminder")) Then _DescriptionEmpReminder = SqlDr("DescriptionEmpReminder")
                If Not IsDBNull(SqlDr("EmpReminderDone")) Then _ReminderDone = SqlDr("EmpReminderDone")
                If Not IsDBNull(SqlDr("EmployeeName")) Then _EmployeeName = SqlDr("EmployeeName")
                If Not IsDBNull(SqlDr("BranchName")) Then _BranchEmp = SqlDr("BranchName")
                If Not IsDBNull(SqlDr("EmpReminderDoneDetail")) Then _ReminderDoneDetail = SqlDr("EmpReminderDoneDetail")
                If Not IsDBNull(SqlDr("FkDepartment")) Then _FkDepartment = SqlDr("FkDepartment")
                If Not IsDBNull(SqlDr("DepartmentName")) Then _DepartmentName = SqlDr("DepartmentName")


            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveDepartmentByPK(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _FkDepartment
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Department_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("DepartmentCode")) Then _DepartmentCode = SqlDr("DepartmentCode")
                If Not IsDBNull(SqlDr("DepartmentName")) Then _DepartmentName = SqlDr("DepartmentName")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveEmployeeByPK(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _FkEmployee
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Employee_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("Fk_MsBranch")) Then _FkBranchEmp = SqlDr("Fk_MsBranch")
                If Not IsDBNull(SqlDr("BranchName")) Then _BranchEmp = SqlDr("BranchName")

                If Not IsDBNull(SqlDr("EmployeeName")) Then _EmployeeName = SqlDr("EmployeeName")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveEmpReminder(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermEmpReminder
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageEmpReminder
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermEmpReminder
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "EmployeeReminder_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveEmpReminderSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ReminderStartDate", SqlDbType.VarChar, 50).Value = _strSearch1EmpReminder
            SqlCmd.Parameters.Add("@ReminderEndDate", SqlDbType.VarChar, 50).Value = _strSearch2EmpReminder

            SqlCmd.Parameters.Add("@ReminderStartDueDate", SqlDbType.VarChar, 50).Value = _strSearch3EmpReminder
            SqlCmd.Parameters.Add("@ReminderEndDueDate", SqlDbType.VarChar, 50).Value = _strSearch4EmpReminder

            SqlCmd.Parameters.Add("@FkPlant", SqlDbType.BigInt).Value = _strSearch5EmpReminder
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _strSearch6EmpReminder
            SqlCmd.Parameters.Add("@EmpReminderCode", SqlDbType.VarChar, 50).Value = _strSearch7EmpReminder
            SqlCmd.Parameters.Add("@EmpReminderBefore", SqlDbType.VarChar, 10).Value = _strSearch8EmpReminder

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermEmpReminder
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageEmpReminder
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermEmpReminder
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "EmployeeReminder_RetrieveBySearch @ReminderStartDate,@ReminderEndDate,@ReminderStartDueDate,@ReminderEndDueDate,@FkPlant,@FkEmployee,@EmpReminderCode,@EmpReminderBefore,@SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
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
    Public Function CreateEmployeeReminder(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@ERCode", SqlDbType.VarChar, 50).Value = _EmpReminderCode
            SqlCmd.Parameters.Add("@ERDate", SqlDbType.Date).Value = _EmpReminderDate
            SqlCmd.Parameters.Add("@ERName", SqlDbType.VarChar, 100).Value = _EmpReminderName
            SqlCmd.Parameters.Add("@ERDueDate", SqlDbType.Date).Value = _EmpReminderDueDate
            SqlCmd.Parameters.Add("@ReminderBefore", SqlDbType.Int).Value = _ReminderBefore

            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _FkEmployee
            SqlCmd.Parameters.Add("@FkPlant", SqlDbType.BigInt).Value = _FkPlant
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _DescriptionEmpReminder

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByEmpReminder
            SqlCmd.Parameters.Add("@FkDepartment", SqlDbType.BigInt).Value = _FkDepartment


            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "EmployeeReminder_Insert @ERCode, @ERDate,@ERName,@ERDueDate,@ReminderBefore, @FkEmployee,@FkPlant,@Description, @PIC,@FkDepartment"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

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
    Public Function EditEmployeeReminderDone(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand

        Try

            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkEmpReminder
            SqlCmd.Parameters.Add("@ReminderDone", SqlDbType.Bit).Value = _ReminderDone

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByEmpReminder

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "EmployeeReminder_Done @Pk,@ReminderDone, @PIC"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally


            SqlConn.Close()
        End Try
    End Function


    Public Function EditEmployeeReminder(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand

        Try

            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkEmpReminder
            SqlCmd.Parameters.Add("@ReminderName", SqlDbType.VarChar, 100).Value = _EmpReminderName
            SqlCmd.Parameters.Add("@DueDate", SqlDbType.Date).Value = _EmpReminderDueDate
            SqlCmd.Parameters.Add("@ReminderBefore", SqlDbType.Int).Value = _ReminderBefore
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _FkEmployee
            SqlCmd.Parameters.Add("@FkPlant", SqlDbType.BigInt).Value = _FkPlant
            SqlCmd.Parameters.Add("@DescriptionER", SqlDbType.VarChar, -1).Value = _DescriptionEmpReminder
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByEmpReminder
            SqlCmd.Parameters.Add("@FkDepartment", SqlDbType.BigInt).Value = _FkDepartment

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "EmployeeReminder_Edit @Pk,@ReminderName,@DueDate,@ReminderBefore,@FkEmployee,@FkPlant,@DescriptionER, @PIC,@FkDepartment"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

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
    Public Function RemoveEmployeeReminder(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkEmpReminder
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByEmpReminder

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "EmployeeReminder_Delete @Pk, @PIC" ', @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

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
    Public Function CreateActionTrailEmpReminder(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageEmpReminder
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeEmpReminder
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByEmpReminder
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateEmpReminder
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionER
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
    Public Function CreateAccessTrailEmpReminder(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageEmpReminder
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByEmpReminder
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateEmpReminder
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionER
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
#End Region

End Class
