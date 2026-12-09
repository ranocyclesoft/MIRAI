Imports System.Data.SqlClient
Imports System.Configuration

Public Class ClsSecurity

    Dim _IBSConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString()
    Dim _Pk As Int64
    Dim _AlternateType As String
    Dim _AlternateValue As Integer
    Dim _PasswordExpired As Integer
    Dim _MinimumPassword As Integer
    Dim _LockDays As Integer
    Dim _LockInvalid As Integer
    Dim _SearchTerm As String
    Dim _CurrentPage As Integer
    Dim _Result As Integer
    Dim _OrderTerm As String
    Dim _strSearch1 As String
    Dim _strSearch2 As String
    Dim _dtDetail As DataTable
    Dim _Username As String
    Dim _Password As String
    Dim _PasswordSalt As String
    Dim _Domain As String
    Dim _Email As String
    Dim _EmpName As String
    Dim _EmpCode As String
    Dim _IpAddress As String
    Dim _FkUserGroup As Int64
    Dim _FkEmp As Int64
    Dim _FkBranch As Int64
    Dim _FkPosition As Int64
    Dim _isInUsed As Boolean
    Dim _isSysAdmin As Boolean
    Dim _isDisabled As Boolean
    Dim _LastLogin As DateTime
    Dim _LastChangePassword As DateTime
    Dim _FailedAttempt As Integer
    Dim _PICBranch As Int64
    Dim _PICPosition As Int64
    Dim _PICBy As Int64
    Dim _PICByAlternate As String
    Dim _PICDate As DateTime
    Dim _isActive As Boolean
    Dim _SearchCount As Integer
    Dim _intSearch1 As Int64
    Dim _intSearch2 As Int64
    Dim _intSearch3 As Int64
    Dim _CodeUserGroup As String
    Dim _NameUserGroup As String
    Dim _CodeBranch As String
    Dim _NameBranch As String
    Dim _CodePosition As String
    Dim _NamePosition As String
    Dim _NameDepartment As String
    Dim _intPkDepartment As Int64
    Dim _FkApprovalType As Int64
    Dim _ApprovalTypeName As String
    Dim _Description As String
    Dim _Code As String
    Dim _Name As String
    Dim _dtMenu As DataTable
    Dim _dtGroupAccess As DataTable
    Dim _PkIdTransaksi As Int64
    Dim _TransTableName As String
    Dim _ParentCode As String
    Dim _SubParentCode As String
    Dim _Fullname As String

    Dim _Type As String
    Dim _Page As String
    Dim _PageAlternate As Int64
    Dim _dtSearch1 As String
    Dim _dtSearch2 As String
    Dim _dtSearch3 As String

    Dim _Fk_Approval_Type As Int64
    Dim _Fk_Transaksi As Int64
    Dim _TransactionCode As String
    Dim _TransactionDate As DateTime
    Dim _LevelApproval As Int64
    Dim _EmpNo As Int64
    Dim _ActionDate As DateTime
    Dim _Remarks As String
    Dim _StatusApproval As Int64
    Dim _LastUpdated As DateTime
    Dim _FlagIsRequiredApprovalDone As Int64

    Dim _FkDepartment As Int64


#Region "Property"
    Public Property SubParentCode As String
        Get
            SubParentCode = _SubParentCode
        End Get
        Set(ByVal value As String)
            _SubParentCode = value
        End Set
    End Property
    Public Property FkDepartment As Int64
        Get
            FkDepartment = _FkDepartment
        End Get
        Set(ByVal value As Int64)
            _FkDepartment = value
        End Set
    End Property


    Public Property ParentCode As String
        Get
            ParentCode = _ParentCode
        End Get
        Set(ByVal value As String)
            _ParentCode = value
        End Set
    End Property


    Public Property dtGroupAccess As DataTable
        Get
            dtGroupAccess = _dtGroupAccess
        End Get
        Set(ByVal value As DataTable)
            _dtGroupAccess = value
        End Set
    End Property

    Public Property Username() As String
        Get
            Username = _Username
        End Get
        Set(ByVal value As String)
            _Username = value
        End Set
    End Property
    Public Property Fullname() As String
        Get
            Fullname = _Fullname
        End Get
        Set(ByVal value As String)
            _Fullname = value
        End Set
    End Property

    Public Property Password() As String
        Get
            Password = _Password
        End Get
        Set(ByVal value As String)
            _Password = value
        End Set
    End Property

    Public Property PasswordSalt() As String
        Get
            PasswordSalt = _PasswordSalt
        End Get
        Set(ByVal value As String)
            _PasswordSalt = value
        End Set
    End Property

    Public Property Domain() As String
        Get
            Domain = _Domain
        End Get
        Set(ByVal value As String)
            _Domain = value
        End Set
    End Property

    Public Property Code As String
        Get
            Code = _Code
        End Get
        Set(ByVal value As String)
            _Code = value
        End Set
    End Property


    Public Property Name As String
        Get
            Name = _Name
        End Get
        Set(ByVal value As String)
            _Name = value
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

    Public Property EmpName() As String
        Get
            EmpName = _EmpName
        End Get
        Set(ByVal value As String)
            _EmpName = value
        End Set
    End Property
    Public Property EmpCode() As String
        Get
            EmpCode = _EmpCode
        End Get
        Set(ByVal value As String)
            _EmpCode = value
        End Set
    End Property

    Public Property IpAddress() As String
        Get
            IpAddress = _IpAddress
        End Get
        Set(ByVal value As String)
            _IpAddress = value
        End Set
    End Property

    Public Property FkUserGroup() As Int64
        Get
            FkUserGroup = _FkUserGroup
        End Get
        Set(ByVal value As Int64)
            _FkUserGroup = value
        End Set
    End Property

    Public Property FkEmp() As Int64
        Get
            FkEmp = _FkEmp
        End Get
        Set(ByVal value As Int64)
            _FkEmp = value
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

    Public Property FkPosition() As Int64
        Get
            FkPosition = _FkPosition
        End Get
        Set(ByVal value As Int64)
            _FkPosition = value
        End Set
    End Property

    Public Property isInUsed() As Boolean
        Get
            isInUsed = _isInUsed
        End Get
        Set(ByVal value As Boolean)
            _isInUsed = value
        End Set
    End Property

    Public Property isSysAdmin() As Boolean
        Get
            isSysAdmin = _isSysAdmin
        End Get
        Set(ByVal value As Boolean)
            _isSysAdmin = value
        End Set
    End Property

    Public Property isDisabled() As Boolean
        Get
            isDisabled = _isDisabled
        End Get
        Set(ByVal value As Boolean)
            _isDisabled = value
        End Set
    End Property

    Public Property LastLogin() As DateTime
        Get
            LastLogin = _LastLogin
        End Get
        Set(ByVal value As DateTime)
            _LastLogin = value
        End Set
    End Property

    Public Property LastChangePassword() As DateTime
        Get
            LastChangePassword = _LastChangePassword
        End Get
        Set(ByVal value As DateTime)
            _LastChangePassword = value
        End Set
    End Property

    Public Property FailedAttempt() As Integer
        Get
            FailedAttempt = _FailedAttempt
        End Get
        Set(ByVal value As Integer)
            _FailedAttempt = value
        End Set
    End Property

    Public Property intSearch1() As Int64
        Get
            intSearch1 = _intSearch1
        End Get
        Set(ByVal value As Int64)
            _intSearch1 = value
        End Set
    End Property

    Public Property intSearch2() As Int64
        Get
            intSearch2 = _intSearch2
        End Get
        Set(ByVal value As Int64)
            _intSearch2 = value
        End Set
    End Property

    Public Property CodeUserGroup() As String
        Get
            CodeUserGroup = _CodeUserGroup
        End Get
        Set(ByVal value As String)
            _CodeUserGroup = value
        End Set
    End Property

    Public Property NameUserGroup() As String
        Get
            NameUserGroup = _NameUserGroup
        End Get
        Set(ByVal value As String)
            _NameUserGroup = value
        End Set
    End Property

    Public Property CodeBranch() As String
        Get
            CodeBranch = _CodeBranch
        End Get
        Set(ByVal value As String)
            _CodeBranch = value
        End Set
    End Property

    Public Property NameBranch() As String
        Get
            NameBranch = _NameBranch
        End Get
        Set(ByVal value As String)
            _NameBranch = value
        End Set
    End Property

    Public Property CodePosition() As String
        Get
            CodePosition = _CodePosition
        End Get
        Set(ByVal value As String)
            _CodePosition = value
        End Set
    End Property

    Public Property NamePosition() As String
        Get
            NamePosition = _NamePosition
        End Get
        Set(ByVal value As String)
            _NamePosition = value
        End Set
    End Property

    Public Property NameDepartment() As String
        Get
            NameDepartment = _NameDepartment
        End Get
        Set(ByVal value As String)
            _NameDepartment = value
        End Set
    End Property

    Public Property intPkDepartment() As Int64
        Get
            intPkDepartment = _intPkDepartment
        End Get
        Set(ByVal value As Int64)
            _intPkDepartment = value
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

    Public Property Page() As String
        Get
            Page = _Page
        End Get
        Set(ByVal value As String)
            _Page = value
        End Set
    End Property
    Public Property Pagealternate() As Int64
        Get
            Pagealternate = _PageAlternate
        End Get
        Set(ByVal value As Int64)
            _PageAlternate = value
        End Set
    End Property

    Public Property dtSearch2() As String
        Get
            dtSearch2 = _dtSearch2
        End Get
        Set(ByVal value As String)
            _dtSearch2 = value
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
    Public Property dtSearch3() As String
        Get
            dtSearch3 = _dtSearch3
        End Get
        Set(ByVal value As String)
            _dtSearch3 = value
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

    Public Property FkApprovalType() As Int64
        Get
            FkApprovalType = _FkApprovalType
        End Get
        Set(ByVal value As Int64)
            _FkApprovalType = value
        End Set
    End Property

    Public Property ApprovalTypeName() As String
        Get
            ApprovalTypeName = _ApprovalTypeName
        End Get
        Set(ByVal value As String)
            _ApprovalTypeName = value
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

    Public Property PkIdTransaksi() As Int64
        Get
            PkIdTransaksi = _PkIdTransaksi
        End Get
        Set(ByVal value As Int64)
            _PkIdTransaksi = value
        End Set
    End Property

    Public Property TransTableName() As String
        Get
            TransTableName = _TransTableName
        End Get
        Set(ByVal value As String)
            _TransTableName = value
        End Set
    End Property

    Public Property AlternateType() As String
        Get
            AlternateType = _AlternateType
        End Get
        Set(ByVal value As String)
            _AlternateType = value
        End Set
    End Property

    Public Property AlternateValue() As Integer
        Get
            AlternateValue = _AlternateValue
        End Get
        Set(ByVal value As Integer)
            _AlternateValue = value
        End Set
    End Property

    Public Property PasswordExpired() As Integer
        Get
            PasswordExpired = _PasswordExpired
        End Get
        Set(ByVal value As Integer)
            _PasswordExpired = value
        End Set
    End Property

    Public Property MinimumPassword() As Integer
        Get
            MinimumPassword = _MinimumPassword
        End Get
        Set(ByVal value As Integer)
            _MinimumPassword = value
        End Set
    End Property

    Public Property LockDays() As Integer
        Get
            LockDays = _LockDays
        End Get
        Set(ByVal value As Integer)
            _LockDays = value
        End Set
    End Property

    Public Property LockInvalid() As Integer
        Get
            LockInvalid = _LockInvalid
        End Get
        Set(ByVal value As Integer)
            _LockInvalid = value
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

    Public Property PICBranch() As Int64
        Get
            PICBranch = _PICBranch
        End Get
        Set(ByVal value As Int64)
            _PICBranch = value
        End Set
    End Property

    Public Property PICPosition() As Int64
        Get
            PICPosition = _PICPosition
        End Get
        Set(ByVal value As Int64)
            _PICPosition = value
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
    Public Property PICByAlternate() As String
        Get
            PICByAlternate = _PICByAlternate
        End Get
        Set(ByVal value As String)
            _PICByAlternate = value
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

    Public Property SearchCount() As Integer
        Get
            SearchCount = _SearchCount
        End Get
        Set(ByVal value As Integer)
            _SearchCount = value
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


#End Region

#Region "Retrieve"
    Public Function GetAllApproval(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Get_All_Approval @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function SearchApproval(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@Date", SqlDbType.VarChar, 10).Value = _dtSearch1
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SearchApproval @Code, @Date, @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CheckLogin(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = _Username
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_CheckLogin @Username"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            If Not SqlDr.HasRows Then
                Return False
            End If
            While SqlDr.Read
                If IsDBNull(SqlDr("Password_User")) Then Else _Password = SqlDr("Password_User")
                If IsDBNull(SqlDr("PasswordSalt_User")) Then Else _PasswordSalt = SqlDr("PasswordSalt_User")
                If IsDBNull(SqlDr("LastLogin_User")) Then Else _LastLogin = SqlDr("LastLogin_User")
                If IsDBNull(SqlDr("LastPasswordChange_User")) Then Else _LastChangePassword = SqlDr("LastPasswordChange_User")
                If IsDBNull(SqlDr("IsInUsed")) Then Else _isInUsed = SqlDr("IsInUsed")
                If IsDBNull(SqlDr("IsDisabled")) Then Else _isDisabled = SqlDr("IsDisabled")
                If IsDBNull(SqlDr("FailedAttemp_User")) Then Else _FailedAttempt = SqlDr("FailedAttemp_User")
                If IsDBNull(SqlDr("IpAddress_User")) Then Else _IpAddress = SqlDr("IpAddress_User")
                If IsDBNull(SqlDr("IsSysAdmin")) Then Else _isSysAdmin = SqlDr("IsSysAdmin")
                If IsDBNull(SqlDr("Pk_User")) Then Else _Pk = SqlDr("Pk_User")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function UserLogin(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = _Username
            SqlCmd.Parameters.Add("@IpAddress", SqlDbType.VarChar, 50).Value = _IpAddress
            SqlCmd.Parameters.Add("@LastLogin", SqlDbType.DateTime).Value = _LastLogin
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_Login @Username, @IpAddress, @LastLogin"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_User")) Then _Pk = SqlDr("Pk_User")
                If Not IsDBNull(SqlDr("Fk_UserGroup")) Then _FkUserGroup = SqlDr("Fk_UserGroup")
                If Not IsDBNull(SqlDr("Pk_MsEmployee")) Then _FkEmp = SqlDr("Pk_MsEmployee")
                If Not IsDBNull(SqlDr("EmployeeName")) Then _EmpName = SqlDr("EmployeeName")
                If Not IsDBNull(SqlDr("BranchName")) Then _NameBranch = SqlDr("BranchName")
                If Not IsDBNull(SqlDr("Fk_Branch")) Then _intPkDepartment = SqlDr("Fk_Branch")
                If Not IsDBNull(SqlDr("Fk_Position")) Then _FkPosition = SqlDr("Fk_Position")
                If Not IsDBNull(SqlDr("PositionName")) Then _NamePosition = SqlDr("PositionName")

                If Not IsDBNull(SqlDr("PkDepartment")) Then _intPkDepartment = SqlDr("PkDepartment")
                If Not IsDBNull(SqlDr("DepartmentName")) Then _NameDepartment = SqlDr("DepartmentName")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function UpdateLastLogin(strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlTransc As SqlTransaction
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = _Username
            SqlCmd.Parameters.Add("@IpAddress", SqlDbType.VarChar, 50).Value = _IpAddress
            SqlCmd.CommandType = CommandType.StoredProcedure
            SqlCmd.CommandText = "User_UpdateLastLogin"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()
            SqlTransc.Commit()

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveReminderListByEmpNo(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@EmpNo", SqlDbType.BigInt).Value = _FkEmp
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "GetTasklist_RetrieveByEmpNo @EmpNo"
            'SqlCmd.CommandText = "GetReminderlist_RetrieveByEmpNo @EmpNo"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function UserLoginAdmin(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = _Username
            SqlCmd.Parameters.Add("@IpAddress", SqlDbType.VarChar, 50).Value = _IpAddress
            SqlCmd.Parameters.Add("@LastLogin", SqlDbType.DateTime).Value = _LastLogin

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UserAdmin_Login @Username, @IpAddress, @LastLogin"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_User")) Then _Pk = SqlDr("Pk_User")
                If Not IsDBNull(SqlDr("Fk_UserGroup")) Then _FkUserGroup = SqlDr("Fk_UserGroup")
                If Not IsDBNull(SqlDr("Pk_MsEmployee")) Then _FkEmp = SqlDr("Pk_MsEmployee")
                If Not IsDBNull(SqlDr("EmployeeCode")) Then _EmpCode = SqlDr("EmployeeCode")
                If Not IsDBNull(SqlDr("EmployeeName")) Then _EmpName = SqlDr("EmployeeName")
                If Not IsDBNull(SqlDr("BranchName")) Then _NameBranch = SqlDr("BranchName")
                If Not IsDBNull(SqlDr("Fk_Branch")) Then _FkBranch = SqlDr("Fk_Branch")
                If Not IsDBNull(SqlDr("Fk_Position")) Then _FkPosition = SqlDr("Fk_Position")
                If Not IsDBNull(SqlDr("PositionName")) Then _NamePosition = SqlDr("PositionName")

                If Not IsDBNull(SqlDr("PkDepartment")) Then _intPkDepartment = SqlDr("PkDepartment")
                If Not IsDBNull(SqlDr("DepartmentName")) Then _NameDepartment = SqlDr("DepartmentName")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    'Public Function RetrieveADUser(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
    '    Dim entry As DirectoryEntry = New DirectoryEntry(_ADConnectionString, _Domain, _Password, AuthenticationTypes.Secure)
    '    Dim dssearch As DirectorySearcher = New DirectorySearcher(entry)
    '    dssearch.Filter = "(sAMAccountName=" + _Username + ")"
    '    Dim sresult As SearchResult = dssearch.FindOne()
    '    Dim dsresult As DirectoryEntry = sresult.GetDirectoryEntry()
    '    _Email = dsresult.Properties("mail")(0).ToString()
    'End Function

    Public Function CheckUser(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = _Username
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_Check @Username"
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

    Public Function RetrieveUserr(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveUser(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_User")) Then _Pk = SqlDr("Pk_User")
                If Not IsDBNull(SqlDr("Username_User")) Then _Username = SqlDr("Username_User")
                If Not IsDBNull(SqlDr("Email_User")) Then _Email = SqlDr("Email_User")
                If Not IsDBNull(SqlDr("IpAddress_User")) Then _IpAddress = SqlDr("IpAddress_User")
                If Not IsDBNull(SqlDr("Fk_UserGroup")) Then _FkUserGroup = SqlDr("Fk_UserGroup")

                If Not IsDBNull(SqlDr("FkEmp")) Then _FkEmp = SqlDr("FkEmp")
                If Not IsDBNull(SqlDr("Fk_Branch")) Then _FkBranch = SqlDr("Fk_Branch")
                If Not IsDBNull(SqlDr("Fk_Position")) Then _FkPosition = SqlDr("Fk_Position")

                If Not IsDBNull(SqlDr("LastLogin_User")) Then _LastLogin = SqlDr("LastLogin_User")
                If Not IsDBNull(SqlDr("LastPasswordChange_User")) Then _LastChangePassword = SqlDr("LastPasswordChange_User")
                If Not IsDBNull(SqlDr("IsInUsed")) Then _isInUsed = SqlDr("IsInUsed")
                If Not IsDBNull(SqlDr("IsSysAdmin")) Then _isSysAdmin = SqlDr("IsSysAdmin")
                If Not IsDBNull(SqlDr("IsDisabled")) Then _isDisabled = SqlDr("IsDisabled")
                If Not IsDBNull(SqlDr("Code_UserGroup")) Then _CodeUserGroup = SqlDr("Code_UserGroup")
                If Not IsDBNull(SqlDr("Name_UserGroup")) Then _NameUserGroup = SqlDr("Name_UserGroup")
                'If Not IsDBNull(SqlDr("BranchCode")) Then _CodeBranch = SqlDr("BranchCode")
                'If Not IsDBNull(SqlDr("BranchName")) Then _NameBranch = SqlDr("BranchName")
                'If Not IsDBNull(SqlDr("Code_Position")) Then _CodePosition = SqlDr("Code_Position")
                'If Not IsDBNull(SqlDr("PositionName")) Then _NamePosition = SqlDr("PositionName")
                If Not IsDBNull(SqlDr("FullName")) Then _Fullname = SqlDr("FullName")
                If Not IsDBNull(SqlDr("EmployeeName")) Then _EmpName = SqlDr("EmployeeName")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CheckUserGroup(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UserGroup_Check @Code"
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

    Public Function RetrieveMenu(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Menu_RetrieveAll"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveGroupAccess(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "GroupAccess_Setting_RetrieveAll @Pk"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function


    Public Function RetrieveReminder(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _FkEmp
            SqlCmd.Parameters.Add("@FkDepartment", SqlDbType.BigInt).Value = _FkDepartment
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Reminder_RetrieveAll @FkEmployee,@FkDepartment"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveReminderDeptEmp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkDepartment", SqlDbType.BigInt).Value = _FkDepartment
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DepartmentReminder_RetrieveAll @FkDepartment"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveReminderDoc(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _FkEmp
            SqlCmd.Parameters.Add("@FkDepartment", SqlDbType.BigInt).Value = _FkDepartment
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ReminderDoc_RetrieveAll @FkEmployee,@FkDepartment"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveReminderDept(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkDept", SqlDbType.BigInt).Value = _intPkDepartment
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ReminderNCR_RetrieveAll @FkDept"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CheckRetrieveGroupAccess(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@ParentCode", SqlDbType.VarChar, 20).Value = _ParentCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CheckGroupAccess @Pk,@ParentCode"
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


    Public Function RetrieveGroupAccessLevel2(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@ParentCode", SqlDbType.VarChar, 20).Value = _ParentCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "GroupAccess_RetrieveAll2 @Pk, @ParentCode"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveGroupAccessLevel3(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@ParentCode", SqlDbType.VarChar, 20).Value = _SubParentCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "GroupAccess_RetrieveAll3 @Pk, @ParentCode"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveUserGroup(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UserGroup_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveUserGroup(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UserGroup_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_UserGroup")) Then _Code = SqlDr("Code_UserGroup")
                If Not IsDBNull(SqlDr("Name_UserGroup")) Then _Name = SqlDr("Name_UserGroup")
                If Not IsDBNull(SqlDr("Description_UserGroup")) Then _Description = SqlDr("Description_UserGroup")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveUserGroupSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "UserGroup_RetrieveBySearch @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveUserGroupGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UserGroupPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveUserGroupSearchPopUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "UserGroup_Search @Code, @Name, @SearchTerm ,@CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function


    Public Function RetrieveUserSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = _strSearch1

            SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.VarChar, 50).Value = _strSearch2

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "User_RetrieveBySearch @Username, @FkUserGroup, @SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveTaskList(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TaskList_RetrieveAll @PICPosition"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveReminderList(ByRef dsDataEmp As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkEmp", SqlDbType.BigInt).Value = _FkEmp
            SqlCmd.Parameters.Add("@FkDepartment", SqlDbType.BigInt).Value = _FkDepartment
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ReminderList_RetrieveAll @FkEmp, @FkDepartment"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsDataEmp)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveReminderDocList(ByRef dsDataEmp As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkEmp", SqlDbType.BigInt).Value = _FkEmp
            SqlCmd.Parameters.Add("@FkDepartment", SqlDbType.BigInt).Value = _FkDepartment
            'SqlCmd.Parameters.Add("@FkDepartment", SqlDbType.BigInt).Value = _intPkDepartment
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ReminderDocList_RetrieveAll @FkEmp, @FkDepartment"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsDataEmp)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveReminderListNCR(ByRef dsDataEmp As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkDept", SqlDbType.BigInt).Value = _intPkDepartment
            'SqlCmd.Parameters.Add("@FkDepartment", SqlDbType.BigInt).Value = _intPkDepartment
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ReminderListNCR_RetrieveAll @FkDept"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsDataEmp)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CheckNewUser(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = _Username
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CheckNewUser @Username"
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

    Public Function RetrieveAlternate(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Alternate_Retrieve"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Type_Alternate")) Then _AlternateType = SqlDr("Type_Alternate")
                If Not IsDBNull(SqlDr("Value_Alternate")) Then _AlternateValue = SqlDr("Value_Alternate")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveLogin(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Login_Retrieve"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("ExpiredPeriod_Login")) Then _PasswordExpired = SqlDr("ExpiredPeriod_Login")
                If Not IsDBNull(SqlDr("MinimumLength_Login")) Then _MinimumPassword = SqlDr("MinimumLength_Login")
                If Not IsDBNull(SqlDr("LockDays_Login")) Then _LockDays = SqlDr("LockDays_Login")
                If Not IsDBNull(SqlDr("LockInvalid_Login")) Then _LockInvalid = SqlDr("LockInvalid_Login")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveGlobalParam(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "GlobalParam_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveGlobalParam(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "GlobalParam_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Fk_ApprovalType")) Then _FkApprovalType = SqlDr("Fk_ApprovalType")
                If Not IsDBNull(SqlDr("Description")) Then _Description = SqlDr("Description")
                If Not IsDBNull(SqlDr("Name_ApprovalType")) Then _ApprovalTypeName = SqlDr("Name_ApprovalType")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveGlobalParamDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkGlobalParamHeader", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "GlobalParamDetail_RetrieveAll @FkGlobalParamHeader"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveApprovalStatusDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PkTransaksi", SqlDbType.BigInt).Value = _PkIdTransaksi
            SqlCmd.Parameters.Add("@TableTransaksi", SqlDbType.VarChar, 100).Value = _TransTableName
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ApprovalStatusDetail_RetrieveAll @PkTransaksi, @TableTransaksi"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveGlobalParamSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkApprovalType", SqlDbType.BigInt).Value = _strSearch1
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "GlobalParam_RetrieveBySearch @FkApprovalType, @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveApprovalTypeAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ApprovalType_RetrieveAll"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveApprovalType(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ApprovalType_Retrieve"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveEditApprovalType(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PkID", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ApprovalType_EditRetrieve @PkID"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveTaskListByEmpNo(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@EmpNo", SqlDbType.BigInt).Value = _FkEmp
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "GetTasklist_RetrieveByEmpNo @EmpNo"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveTrail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrail_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveActionTrail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailTransaction_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveTrailXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrail_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveActionTrailXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailTransaction_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveTrailSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@User", SqlDbType.VarChar, 50).Value = _dtSearch1
            SqlCmd.Parameters.Add("@DateFrom", SqlDbType.VarChar, 10).Value = _dtSearch2
            SqlCmd.Parameters.Add("@DateTo", SqlDbType.VarChar, 10).Value = _dtSearch3
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrail_RetrieveBySearch @User,@DateFrom, @DateTo, @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveActionTrailSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@User", SqlDbType.VarChar, 50).Value = _dtSearch1
            SqlCmd.Parameters.Add("@DateFrom", SqlDbType.VarChar, 20).Value = _dtSearch2
            SqlCmd.Parameters.Add("@DateTo", SqlDbType.VarChar, 20).Value = _dtSearch3
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailTransaction_RetrieveBySearch @User, @DateFrom, @DateTo, @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveTrailSearchXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@User", SqlDbType.VarChar, 50).Value = _dtSearch1
            SqlCmd.Parameters.Add("@DateFrom", SqlDbType.VarChar, 10).Value = _dtSearch2
            SqlCmd.Parameters.Add("@DateTo", SqlDbType.VarChar, 10).Value = _dtSearch3
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrail_RetrieveBySearchXLS @User, @DateFrom, @DateTo, @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveActionTrailSearchXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@User", SqlDbType.VarChar, 50).Value = _dtSearch1
            SqlCmd.Parameters.Add("@DateFrom", SqlDbType.VarChar, 10).Value = _dtSearch2
            SqlCmd.Parameters.Add("@DateTo", SqlDbType.VarChar, 10).Value = _dtSearch3
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailTransaction_RetrieveBySearchXLS @User, @DateFrom, @DateTo, @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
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
    Public Function CreateUser(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = _Username
            SqlCmd.Parameters.Add("@Fullname", SqlDbType.VarChar, 100).Value = _Fullname
            SqlCmd.Parameters.Add("@Password", SqlDbType.VarChar, -1).Value = _Password
            SqlCmd.Parameters.Add("@PasswordSalt", SqlDbType.VarChar, -1).Value = _PasswordSalt
            SqlCmd.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = _Email
            SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.BigInt).Value = _FkUserGroup
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@FkPosition", SqlDbType.BigInt).Value = _FkPosition
            SqlCmd.Parameters.Add("@isSysAdmin", SqlDbType.Bit).Value = _isSysAdmin
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@FkEmp", SqlDbType.BigInt).Value = _FkEmp
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_Insert @Username,@Fullname ,@Password, @PasswordSalt, @Email, @FkUserGroup, @FkBranch,@FkPosition,@isSysAdmin, @PIC" ', @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CreateUserByEmployee(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = _Username
            SqlCmd.Parameters.Add("@Password", SqlDbType.VarChar, -1).Value = _Password
            SqlCmd.Parameters.Add("@PasswordSalt", SqlDbType.VarChar, -1).Value = _PasswordSalt
            SqlCmd.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = _Email
            SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.BigInt).Value = _FkUserGroup

            SqlCmd.Parameters.Add("@isSysAdmin", SqlDbType.Bit).Value = _isSysAdmin
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "User_InsertbyEmployee @Username, @Password, @PasswordSalt, @Email, @FkUserGroup, @isSysAdmin, @PIC" ', @PICBranch, @PICPosition"

            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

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

    Public Function CreateGlobalParam(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkApprovalType", SqlDbType.BigInt).Value = _FkApprovalType
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "GlobalParam_Insert @FkApprovalType, @Description, @PIC"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While
            SqlDr.Close()

            For i As Integer = 0 To _dtDetail.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkGlobalParam", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@Level", SqlDbType.Int).Value = _dtDetail.Rows(i).Item("Level_GlobalParamDetail").ToString
                SqlCmd.Parameters.Add("@PositionApproval", SqlDbType.VarChar, 25).Value = _dtDetail.Rows(i).Item("ApproverPositionValue").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "GlobalParamDetail_Insert @FkGlobalParam, @Level, @PositionApproval"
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
    Public Function CreateUserGroup(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _Name
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBy
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UserGroup_Insert @Code, @Name, @Description, @PIC"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While

            SqlDr.Close()

            For i As Integer = 0 To _dtGroupAccess.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@FkMenu", SqlDbType.BigInt).Value = _dtGroupAccess.Rows(i).Item("Pk_Menu").ToString
                SqlCmd.Parameters.Add("@isView", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isView").ToString
                SqlCmd.Parameters.Add("@isAdd", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isAdd").ToString
                SqlCmd.Parameters.Add("@isEdit", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isEdit").ToString
                SqlCmd.Parameters.Add("@isDelete", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isDelete").ToString
                'SqlCmd.Parameters.Add("@isPrint", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isPrint").ToString
                SqlCmd.Parameters.Add("@isApprove", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isApprove").ToString
                'SqlCmd.Parameters.Add("@isUnApprove", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isUnApprove").ToString
                SqlCmd.Parameters.Add("@isCancel", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isCancel").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "GroupAccess_Insert @FkUserGroup, @FkMenu, @isView, @isAdd, @isEdit, @isDelete, @isApprove,@isCancel"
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

#Region "Update"
    Public Function EditAlternate(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 10).Value = _AlternateType
            SqlCmd.Parameters.Add("@Value", SqlDbType.Int).Value = _AlternateValue
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Alternate_Edit @Type, @Value"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function EditLogin(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Expired", SqlDbType.Int).Value = _PasswordExpired
            SqlCmd.Parameters.Add("@MinimumLength", SqlDbType.Int).Value = _MinimumPassword
            SqlCmd.Parameters.Add("@LockDays", SqlDbType.Int).Value = _LockDays
            SqlCmd.Parameters.Add("@LockInvalid", SqlDbType.Int).Value = _LockInvalid
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Login_Edit @Expired, @MinimumLength, @LockDays, @LockInvalid"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function EditUser(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Fullname", SqlDbType.VarChar, 100).Value = _Fullname
            SqlCmd.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = _Email
            SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.BigInt).Value = _FkUserGroup
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@FkPosition", SqlDbType.BigInt).Value = _FkPosition
            SqlCmd.Parameters.Add("@isSysAdmin", SqlDbType.Bit).Value = _isSysAdmin
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBy
            SqlCmd.Parameters.Add("@FkEmp", SqlDbType.BigInt).Value = _FkEmp

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_Edit @Pk, @Fullname, @Email, @FkUserGroup,@FkBranch, @FkPosition,@isSysAdmin, @PIC,@FkEmp"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function EditUserLogin(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Password", SqlDbType.VarChar, -1).Value = _Password
            SqlCmd.Parameters.Add("@PasswordSalt", SqlDbType.VarChar, -1).Value = _PasswordSalt
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_EditLogin @Pk, @Password, @PasswordSalt, @PIC" ', @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function EditExpiredLogin(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = _Username
            SqlCmd.Parameters.Add("@Password", SqlDbType.VarChar, -1).Value = _Password
            SqlCmd.Parameters.Add("@PasswordSalt", SqlDbType.VarChar, -1).Value = _PasswordSalt
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_ExpiredLogin @Username, @Password, @PasswordSalt"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function EditLockLogin(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = _Username
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_LockLogin @Username"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function EditLockUnlock(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@IsDisabled", SqlDbType.Bit).Value = _isDisabled
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_LockUnlockLogin @Pk, @IsDisabled"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function EditIsInUse(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@IsNotUse", SqlDbType.Bit).Value = _isInUsed
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_IsInUseLogin @Pk, @IsNotUse"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function EditUnLockLogin(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_UnLockLogin @Pk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function EditFailedLogin(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = _Username
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_FailedLogin @Username"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function EditUserLogout(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_LogOut @Pk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function EditUnUseLogin(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_UnUseLogin @Pk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function EditGlobalParam(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PkID", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@FkApprovalType", SqlDbType.BigInt).Value = _FkApprovalType
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "GlobalParam_Edit @PkID, @FkApprovalType, @Description, @PIC"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While
            SqlDr.Close()

            For i As Integer = 0 To _dtDetail.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkGlobalParam", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@Level", SqlDbType.Int).Value = _dtDetail.Rows(i).Item("LevelApproval").ToString
                SqlCmd.Parameters.Add("@PositionApproval", SqlDbType.VarChar, 25).Value = _dtDetail.Rows(i).Item("ApproverPositionValue").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "GlobalParamDetail_Insert @FkGlobalParam, @Level, @PositionApproval"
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

    Public Function EditUserGroup(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _Name
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBy
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UserGroup_Edit @Pk, @Code, @Name, @Description, @PIC"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "GroupAccess_Delete @FkUserGroup"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtGroupAccess.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@FkMenu", SqlDbType.BigInt).Value = _dtGroupAccess.Rows(i).Item("Pk_Menu").ToString
                SqlCmd.Parameters.Add("@isView", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isView").ToString
                SqlCmd.Parameters.Add("@isAdd", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isAdd").ToString
                SqlCmd.Parameters.Add("@isEdit", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isEdit").ToString
                SqlCmd.Parameters.Add("@isDelete", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isDelete").ToString
                'SqlCmd.Parameters.Add("@isPrint", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isPrint").ToString
                SqlCmd.Parameters.Add("@isApprove", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isApprove").ToString
                'SqlCmd.Parameters.Add("@isUnApprove", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isUnApprove").ToString
                SqlCmd.Parameters.Add("@isCancel", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isCancel").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "GroupAccess_Insert @FkUserGroup, @FkMenu, @isView, @isAdd, @isEdit, @isDelete, @isApprove, @isCancel"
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
    Public Function RemoveUserGroup(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "UserGroup_Delete @Pk, @PIC"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RemoveUser(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_Delete @Pk, @PIC" ', @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RemoveGlobalParam(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "GlobalParamHeader_Delete @Pk, @PIC"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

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
