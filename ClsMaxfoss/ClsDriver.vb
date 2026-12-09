'Imports System.Data.SqlClient
'Imports System.Configuration
'Public Class ClsDriver
'    Dim _IBSConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString()
'    Dim _Pk As Int64
'    Dim _AlternateType As String
'    Dim _AlternateValue As Integer
'    Dim _PasswordExpired As Integer
'    Dim _MinimumPassword As Integer
'    Dim _LockDays As Integer
'    Dim _LockInvalid As Integer
'    Dim _SearchTerm As String
'    Dim _CurrentPage As Integer
'    Dim _Result As Integer
'    Dim _OrderTerm As String
'    Dim _strSearch1 As String
'    Dim _strSearch2 As String
'    Dim _dtDetail As DataTable
'    Dim _Drivername As String
'    Dim _DriverCode As String
'    Dim _Password As String
'    Dim _PasswordSalt As String
'    Dim _Domain As String
'    Dim _Email As String
'    Dim _EmpName As String
'    Dim _IpAddress As String
'    Dim _FkDriverGroup As Int64
'    Dim _FkEmp As Int64
'    Dim _FkBranch As Int64
'    Dim _FkPosition As Int64
'    Dim _isInUsed As Boolean
'    Dim _isSysAdmin As Boolean
'    Dim _isDisabled As Boolean
'    Dim _LastLogin As DateTime
'    Dim _LastChangePassword As DateTime
'    Dim _FailedAttempt As Integer
'    Dim _PICBranch As Int64
'    Dim _PICPosition As Int64
'    Dim _PICBy As Int64
'    Dim _PICDate As DateTime
'    Dim _isActive As Boolean
'    Dim _SearchCount As Integer
'    Dim _intSearch1 As Int64
'    Dim _intSearch2 As Int64
'    Dim _intSearch3 As Int64
'    Dim _CodeDriverGroup As String
'    Dim _NameDriverGroup As String
'    Dim _CodeBranch As String
'    Dim _NameBranch As String
'    Dim _CodePosition As String
'    Dim _NamePosition As String
'    Dim _NameDepartment As String
'    Dim _intPkDepartment As Int64
'    Dim _FkApprovalType As Int64
'    Dim _ApprovalTypeName As String
'    Dim _Description As String
'    Dim _Code As String
'    Dim _Name As String
'    Dim _dtMenu As DataTable
'    Dim _dtGroupAccess As DataTable
'    Dim _PkIdTransaksi As Int64
'    Dim _TransTableName As String
'    Dim _ParentCode As String
'    Dim _SubParentCode As String
'    Dim _Fk_Employee As Int64
'    Dim _Type As String
'    Dim _Page As String
'    Dim _dtSearch1 As String
'    Dim _dtSearch2 As String

'    Dim _Fk_Approval_Type As Int64
'    Dim _Fk_Transaksi As Int64
'    Dim _TransactionCode As String
'    Dim _TransactionDate As DateTime
'    Dim _LevelApproval As Int64
'    Dim _EmpNo As Int64
'    Dim _ActionDate As DateTime
'    Dim _Remarks As String
'    Dim _StatusApproval As Int64
'    Dim _LastUpdated As DateTime
'    Dim _FlagIsRequiredApprovalDone As Int64
'    Public Property SearchTerm() As String
'        Get
'            SearchTerm = _SearchTerm
'        End Get
'        Set(ByVal value As String)
'            _SearchTerm = value
'        End Set
'    End Property

'    Public Property CurrentPage() As Integer
'        Get
'            CurrentPage = _CurrentPage
'        End Get
'        Set(ByVal value As Integer)
'            _CurrentPage = value
'        End Set
'    End Property

'    Public ReadOnly Property Result() As Integer
'        Get
'            Result = _Result
'        End Get
'    End Property

'    Public Property OrderTerm() As String
'        Get
'            OrderTerm = _OrderTerm
'        End Get
'        Set(ByVal value As String)
'            _OrderTerm = value
'        End Set
'    End Property
'    Public Property strSearch1() As String
'        Get
'            strSearch1 = _strSearch1
'        End Get
'        Set(ByVal value As String)
'            _strSearch1 = value
'        End Set
'    End Property

'    Public Property strSearch2() As String
'        Get
'            strSearch2 = _strSearch2
'        End Get
'        Set(ByVal value As String)
'            _strSearch2 = value
'        End Set
'    End Property
'    Public Property PICBy() As Int64
'        Get
'            PICBy = _PICBy
'        End Get
'        Set(ByVal value As Int64)
'            _PICBy = value
'        End Set
'    End Property
'    Public Property PICDate() As DateTime
'        Get
'            PICDate = _PICDate
'        End Get
'        Set(ByVal value As DateTime)
'            _PICDate = value
'        End Set
'    End Property
'    Public Property Description() As String
'        Get
'            Description = _Description
'        End Get
'        Set(ByVal value As String)
'            _Description = value
'        End Set
'    End Property
'    Public Property Page() As String
'        Get
'            Page = _Page
'        End Get
'        Set(ByVal value As String)
'            _Page = value
'        End Set
'    End Property
'    Public Property DriverCode() As String
'        Get
'            DriverCode = _DriverCode
'        End Get
'        Set(ByVal value As String)
'            _DriverCode = value
'        End Set
'    End Property
'    Public Property DriverName() As String
'        Get
'            DriverName = _Drivername
'        End Get
'        Set(ByVal value As String)
'            _Drivername = value
'        End Set
'    End Property
'    Public Property Fk_Employee() As Int64
'        Get
'            Fk_Employee = _Fk_Employee
'        End Get
'        Set(ByVal value As Int64)
'            _Fk_Employee = value
'        End Set
'    End Property
'    Public Property Type() As String
'        Get
'            Type = _Type
'        End Get
'        Set(ByVal value As String)
'            _Type = value
'        End Set
'    End Property
'    Public Property Pk() As Int64
'        Get
'            Pk = _Pk
'        End Get
'        Set(ByVal value As Int64)
'            _Pk = value
'        End Set
'    End Property
'#Region "retrieve"
'    Public Function RetrieveDriver(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
'        Dim SqlConn As New SqlConnection(_IBSConnectionString)
'        Dim SqlCmd As New SqlCommand
'        Try
'            SqlConn.Open()
'            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
'            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
'            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
'            SqlCmd.CommandType = CommandType.Text

'            SqlCmd.CommandText = "Driver_RetrieveAll  @SearchTerm, @CurrentPage, @OrderTerm"

'            SqlCmd.Connection = SqlConn
'            Dim SqlDa As New SqlDataAdapter(SqlCmd)
'            SqlDa.Fill(dsData)

'            Return True
'        Catch ex As Exception
'            strErrorMessage = ex.Message
'            Return False
'        Finally
'            SqlConn.Close()
'        End Try
'    End Function

'    Public Function RetrieveDriverSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
'        Dim SqlConn As New SqlConnection(_IBSConnectionString)
'        Dim SqlCmd As New SqlCommand
'        Try
'            SqlConn.Open()
'            SqlCmd.Parameters.Add("@DriverCode", SqlDbType.VarChar, 10).Value = _DriverCode
'            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
'            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
'            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
'            SqlCmd.CommandType = CommandType.Text

'            SqlCmd.CommandText = "Driver_RetrieveBySearch @DriverCode, @SearchTerm, @CurrentPage, @OrderTerm"

'            SqlCmd.Connection = SqlConn
'            Dim SqlDa As New SqlDataAdapter(SqlCmd)
'            SqlDa.Fill(dsData)

'            Return True
'        Catch ex As Exception
'            strErrorMessage = ex.Message
'            Return False
'        Finally
'            SqlConn.Close()
'        End Try
'    End Function
'    Public Function CheckDriver(ByRef strErrorMessage As String) As Integer
'        Dim SqlConn As New SqlConnection(_IBSConnectionString)
'        Dim SqlCmd As New SqlCommand
'        Dim SqlDr As SqlDataReader
'        Try
'            SqlConn.Open()
'            SqlCmd.Parameters.Add("@DriverCode", SqlDbType.VarChar, 10).Value = _DriverCode
'            SqlCmd.Parameters.Add("@DriverName", SqlDbType.VarChar, 50).Value = _Drivername
'            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _Description
'            SqlCmd.Parameters.Add("@Fk_Employee", SqlDbType.BigInt).Value = _Fk_Employee
'            SqlCmd.CommandType = CommandType.Text
'            SqlCmd.CommandText = "Driver_Check @DriverCode,@Fk_Employee,@DriverName,@Description"
'            SqlCmd.Connection = SqlConn
'            SqlDr = SqlCmd.ExecuteReader

'            While SqlDr.Read
'                If Not IsDBNull(SqlDr("Result")) Then _Result = SqlDr("Result")
'            End While

'            Return True
'        Catch ex As Exception
'            strErrorMessage = ex.Message
'            Return False
'        Finally
'            SqlConn.Close()
'        End Try
'    End Function
'    Public Function RetrieveDriverGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
'        Dim SqlConn As New SqlConnection(_IBSConnectionString)
'        Dim SqlCmd As New SqlCommand
'        Try
'            SqlConn.Open()
'            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
'            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
'            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
'            SqlCmd.CommandType = CommandType.Text
'            SqlCmd.CommandText = "DriverPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
'            SqlCmd.Connection = SqlConn
'            Dim SqlDa As New SqlDataAdapter(SqlCmd)
'            SqlDa.Fill(dsData)

'            Return True
'        Catch ex As Exception
'            strErrorMessage = ex.Message
'            Return False
'        Finally
'            SqlConn.Close()
'        End Try
'    End Function
'    Public Function RetrieveDriverViewSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
'        Dim SqlConn As New SqlConnection(_IBSConnectionString)
'        Dim SqlCmd As New SqlCommand
'        Try
'            SqlConn.Open()
'            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
'            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _strSearch2
'            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
'            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
'            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
'            SqlCmd.CommandType = CommandType.Text
'            SqlCmd.CommandText = "Driver_RetrieveBySearch @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
'            SqlCmd.Connection = SqlConn
'            Dim SqlDa As New SqlDataAdapter(SqlCmd)
'            SqlDa.Fill(dsData)

'            Return True
'        Catch ex As Exception
'            strErrorMessage = ex.Message
'            Return False
'        Finally
'            SqlConn.Close()
'        End Try
'    End Function
'    Public Function RetrieveDriverGroupSearchPopUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
'        Dim SqlConn As New SqlConnection(_IBSConnectionString)
'        Dim SqlCmd As New SqlCommand
'        Try
'            SqlConn.Open()
'            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
'            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _strSearch2
'            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
'            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
'            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
'            SqlCmd.CommandType = CommandType.Text
'            SqlCmd.CommandText = "Driver_Search @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
'            SqlCmd.Connection = SqlConn
'            Dim SqlDa As New SqlDataAdapter(SqlCmd)
'            SqlDa.Fill(dsData)

'            Return True
'        Catch ex As Exception
'            strErrorMessage = ex.Message
'            Return False
'        Finally
'            SqlConn.Close()
'        End Try
'    End Function
'#End Region
'#Region "audit trial"
'    Public Function CreateAccessTrail(ByRef strErrorMessage As String) As Boolean
'        Dim SqlConn As New SqlConnection(_IBSConnectionString)
'        Dim SqlTransc As SqlTransaction
'        Dim SqlCmd As New SqlCommand
'        Try
'            SqlConn.Open()
'            SqlTransc = SqlConn.BeginTransaction
'            SqlCmd.Transaction = SqlTransc
'            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBy
'            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDate
'            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _Page
'            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
'            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
'            SqlCmd.CommandType = CommandType.Text
'            SqlCmd.CommandText = "AuditTrailAccess_Insert @Page,@Type,@PIC,@PICDate, @Description"
'            SqlCmd.Connection = SqlConn
'            SqlCmd.ExecuteNonQuery()

'            SqlTransc.Commit()
'            Return True
'        Catch ex As Exception
'            strErrorMessage = ex.Message
'            Return False
'        Finally
'            SqlConn.Close()
'        End Try
'    End Function
'    Public Function CreateActionTrail(ByRef strErrorMessage As String) As Boolean
'        Dim SqlConn As New SqlConnection(_IBSConnectionString)
'        Dim SqlTransc As SqlTransaction
'        Dim SqlCmd As New SqlCommand
'        Try
'            SqlConn.Open()
'            SqlTransc = SqlConn.BeginTransaction
'            SqlCmd.Transaction = SqlTransc
'            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _Page
'            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _Type
'            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBy
'            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDate
'            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
'            SqlCmd.CommandType = CommandType.Text
'            SqlCmd.CommandText = "AuditTrailAccess_Insert @Page, @Type, @PIC, @PICDate, @Description"
'            SqlCmd.Connection = SqlConn
'            SqlCmd.ExecuteNonQuery()

'            SqlTransc.Commit()
'            Return True
'        Catch ex As Exception
'            strErrorMessage = ex.Message
'            Return False
'        Finally
'            SqlConn.Close()
'        End Try
'    End Function
'#End Region
'#Region "insert"
'    Public Function CreateDriver(ByRef strErrorMessage As String) As Boolean
'        Dim SqlConn As New SqlConnection(_IBSConnectionString)
'        Dim SqlTransc As SqlTransaction
'        Dim SqlCmd As New SqlCommand
'        Try
'            SqlConn.Open()
'            SqlTransc = SqlConn.BeginTransaction
'            SqlCmd.Transaction = SqlTransc
'            SqlCmd.Parameters.Add("@DriverCode", SqlDbType.VarChar, 10).Value = _DriverCode
'            SqlCmd.Parameters.Add("@DriverName", SqlDbType.VarChar, 50).Value = _Drivername
'            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
'            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _Description
'            SqlCmd.Parameters.Add("@Fk_Employee", SqlDbType.BigInt).Value = _Fk_Employee
'            SqlCmd.CommandType = CommandType.Text
'            SqlCmd.CommandText = "Driver_Insert @DriverCode, @Fk_Employee, @DriverName, @Description, @PIC" ', @PICBranch, @PICPosition"
'            SqlCmd.Connection = SqlConn
'            SqlCmd.ExecuteNonQuery()

'            SqlTransc.Commit()
'            Return True
'        Catch ex As Exception
'            strErrorMessage = ex.Message
'            Return False
'        Finally
'            SqlConn.Close()
'        End Try
'    End Function
'#End Region
'#Region "delete"
'    Public Function RemoveDriver(ByRef strErrorMessage As String) As Boolean
'        Dim SqlConn As New SqlConnection(_IBSConnectionString)
'        Dim SqlTransc As SqlTransaction
'        Dim SqlCmd As New SqlCommand
'        Try
'            SqlConn.Open()
'            SqlTransc = SqlConn.BeginTransaction
'            SqlCmd.Transaction = SqlTransc
'            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
'            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy

'            SqlCmd.CommandType = CommandType.Text
'            SqlCmd.CommandText = "Driver_Delete @Pk, @PIC" ', @PICBranch, @PICPosition"
'            SqlCmd.Connection = SqlConn
'            SqlCmd.ExecuteNonQuery()

'            SqlTransc.Commit()
'            Return True
'        Catch ex As Exception
'            strErrorMessage = ex.Message
'            Return False
'        Finally
'            SqlConn.Close()
'        End Try
'    End Function
'#End Region
'#Region "update"
'    Public Function EditDriver(ByRef strErrorMessage As String) As Boolean
'        Dim SqlConn As New SqlConnection(_IBSConnectionString)
'        Dim SqlTransc As SqlTransaction
'        Dim SqlCmd As New SqlCommand
'        Try
'            SqlConn.Open()
'            SqlTransc = SqlConn.BeginTransaction
'            SqlCmd.Transaction = SqlTransc
'            SqlCmd.Parameters.Add("@DriverCode", SqlDbType.VarChar, 10).Value = _DriverCode
'            SqlCmd.Parameters.Add("@DriverName", SqlDbType.VarChar, 50).Value = _Drivername
'            SqlCmd.Parameters.Add("@Fk_Employee", SqlDbType.BigInt).Value = _Fk_Employee
'            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
'            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _Description
'            SqlCmd.CommandType = CommandType.Text
'            SqlCmd.CommandText = "Driver_Edit @DriverCode,@Fk_Employee,@DriverName,@Description,@PIC"
'            SqlCmd.Connection = SqlConn
'            SqlCmd.ExecuteNonQuery()

'            SqlTransc.Commit()
'            Return True
'        Catch ex As Exception
'            strErrorMessage = ex.Message
'            Return False
'        Finally
'            SqlConn.Close()
'        End Try
'    End Function
'#End Region
'End Class

