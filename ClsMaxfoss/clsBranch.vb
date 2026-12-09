Imports System.Data.SqlClient
Imports System.Configuration

Public Class clsBranch
    Dim _IBSConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString()
    Dim _BranchCode As String
    Dim _BranchName As String
    Dim _Address As String
    Dim _SubDistrik As String
    Dim _Village As String
    Dim _City As String
    Dim _Zipcode As String
    Dim _HeadOffice As Byte
    Dim _Plant As Byte
    Dim _Description As String
    Dim _PkBranch As Int64
    Dim _SearchTerm As String
    Dim _CurrentPage As Integer
    Dim _Result As Integer
    Dim _Result1 As String
    Dim _OrderTerm As String
    Dim _strSearch1 As String
    Dim _strSearch2 As String
    Dim _Type As String
    Dim _dtAccount As DataTable
    Dim _dtPIC As DataTable
    Dim _PICBy As Int64
    Dim _PICDate As DateTime
    Dim _Page As String
    Dim _dtContact As DataTable
    Dim _dtBranchDetail As DataTable
    Dim _fk_employee As Int64
    Dim _fk_coa As Int64
    Dim _fk_bank As Int64
    Dim _Fax As String
    Dim _Phone As String


#Region "Property"
    Public Property PkBranch() As Int64
        Get
            PkBranch = _PkBranch
        End Get
        Set(ByVal value As Int64)
            _PkBranch = value
        End Set
    End Property
    Public Property FkCoa() As Int64
        Get
            FkCoa = _fk_coa
        End Get
        Set(ByVal value As Int64)
            _fk_coa = value
        End Set
    End Property
    Public Property FkEmployee() As Int64
        Get
            FkEmployee = _fk_employee
        End Get
        Set(ByVal value As Int64)
            _fk_employee = value
        End Set
    End Property
    Public Property FkBank() As Int64
        Get
            FkBank = _fk_bank
        End Get
        Set(ByVal value As Int64)
            _fk_bank = value
        End Set
    End Property

    Public Property BranchCode() As String
        Get
            BranchCode = _BranchCode
        End Get
        Set(ByVal value As String)
            _BranchCode = value
        End Set
    End Property

    Public Property BranchName() As String
        Get
            BranchName = _BranchName
        End Get
        Set(ByVal value As String)
            _BranchName = value
        End Set
    End Property

    Public Property Address As String
        Get
            Address = _Address
        End Get
        Set(ByVal value As String)
            _Address = value
        End Set
    End Property

    Public Property Village As String
        Get
            Village = _Village
        End Get
        Set(ByVal value As String)
            _Village = value
        End Set
    End Property

    Public Property SubDistrik As String
        Get
            SubDistrik = _SubDistrik
        End Get
        Set(ByVal value As String)
            _SubDistrik = value
        End Set
    End Property

    Public Property City As String
        Get
            City = _City
        End Get
        Set(ByVal value As String)
            _City = value
        End Set
    End Property

    Public Property ZipCode As String
        Get
            ZipCode = _Zipcode
        End Get
        Set(ByVal value As String)
            _Zipcode = value
        End Set
    End Property
    Public Property Fax As String
        Get
            Fax = _Fax
        End Get
        Set(ByVal value As String)
            _Fax = value
        End Set
    End Property
    Public Property Phone As String
        Get
            Phone = _Phone
        End Get
        Set(ByVal value As String)
            _Phone = value
        End Set
    End Property

    Public Property HeadOffice As Boolean
        Get
            HeadOffice = _HeadOffice
        End Get
        Set(ByVal value As Boolean)
            _HeadOffice = value
        End Set
    End Property

    Public Property Plant As Boolean
        Get
            Plant = _Plant
        End Get
        Set(ByVal value As Boolean)
            _Plant = value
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

    Public Property dtAccount() As DataTable
        Get
            dtAccount = _dtAccount
        End Get
        Set(ByVal value As DataTable)
            _dtAccount = value
        End Set
    End Property

    Public Property dtPIC() As DataTable
        Get
            dtPIC = _dtPIC
        End Get
        Set(ByVal value As DataTable)
            _dtPIC = value
        End Set
    End Property
    Public Property dtDetailbranch() As DataTable
        Get
            dtDetailbranch = _dtBranchDetail
        End Get
        Set(ByVal value As DataTable)
            _dtBranchDetail = value
        End Set
    End Property
    Public Property dtContact() As DataTable
        Get
            dtContact = _dtContact
        End Get
        Set(ByVal value As DataTable)
            _dtContact = value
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
    Public ReadOnly Property Result1() As String
        Get
            Result1 = _Result1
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
    Public Function CheckBranch(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 5).Value = _BranchCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Branch_Check @Code"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_MsBranch")) Then _Result = SqlDr("Pk_MsBranch")
                PkBranch = SqlDr("Pk_MsBranch")
            End While


            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CheckBranchUpdate(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PK", SqlDbType.BigInt).Value = _PkBranch
            SqlCmd.Parameters.Add("@BranchCode", SqlDbType.VarChar, 20).Value = _BranchCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BranchUpdate_Check @PK, @BranchCode"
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
    Public Function RetrieveBranchView(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            If _BranchCode <> "" Then
                SqlCmd.Parameters.Add("@BranchCode", SqlDbType.VarChar, 10).Value = _BranchCode
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "Branch_SearchByCode @BranchCode"
            Else
                SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
                SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
                SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "Branch_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrievePlantXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Branch_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveBranchViewSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@BranchCode", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@BranchName", SqlDbType.VarChar, 100).Value = _strSearch2
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Branch_RetrieveBySearch @BranchCode, @BranchName, @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveBranchViewSearchXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@BranchCode", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@BranchName", SqlDbType.VarChar, 100).Value = _strSearch2
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Branch_RetrieveBySearchXLS @BranchCode, @BranchName, @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveBranchNewViewSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@BranchCode", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@Address", SqlDbType.VarChar, 100).Value = _strSearch2
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BranchNew_RetrieveBySearch @BranchCode, @Address, @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveBranchViewXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkBranch
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Branch_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("BranchCode")) Then _BranchCode = dr("BranchCode")
                If Not IsDBNull(dr("BranchName")) Then _BranchName = dr("BranchName")
                If Not IsDBNull(dr("BranchAddress")) Then _Address = dr("BranchAddress")
                If Not IsDBNull(dr("BranchVillage")) Then _Village = dr("BranchVillage")
                If Not IsDBNull(dr("BranchSubDistrict")) Then _SubDistrik = dr("BranchSubDistrict")
                If Not IsDBNull(dr("BranchCity")) Then _City = dr("BranchCity")
                If Not IsDBNull(dr("BranchZipCode")) Then _Zipcode = dr("BranchZipCode")
                If Not IsDBNull(dr("HeadOffice")) Then _HeadOffice = dr("HeadOffice")
                If Not IsDBNull(dr("Description")) Then _Description = dr("Description")
                If Not IsDBNull(dr("Phone")) Then _Phone = dr("Phone")
                If Not IsDBNull(dr("Fax")) Then _Fax = dr("Fax")

            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveBranchPK(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkBranch
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Branch_RetrieveByPkAll @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("BranchCode")) Then _BranchCode = SqlDr("BranchCode")
                If Not IsDBNull(SqlDr("BranchName")) Then _BranchName = SqlDr("BranchName")
                If Not IsDBNull(SqlDr("BranchAddress")) Then _Address = SqlDr("BranchAddress")
                If Not IsDBNull(SqlDr("BranchVillage")) Then _Village = SqlDr("BranchVillage")
                If Not IsDBNull(SqlDr("BranchSubDistrict")) Then _SubDistrik = SqlDr("BranchSubDistrict")
                If Not IsDBNull(SqlDr("BranchCity")) Then _City = SqlDr("BranchCity")
                If Not IsDBNull(SqlDr("BranchZipCode")) Then _Zipcode = SqlDr("BranchZipCode")
                'If Not IsDBNull(SqlDr("HeadOffice")) Then _HeadOffice = SqlDr("HeadOffice")
                'If Not IsDBNull(SqlDr("Plant")) Then _Plant = SqlDr("Plant")
                'If Not IsDBNull(SqlDr("Description")) Then _Description = SqlDr("Description")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveBranch(ByRef dsData As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Branch_RetrieveAll2"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveBranchGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BranchPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveDetilBranch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkBranch
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Branch_RetrieveDetailByPk @Pk"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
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

#Region "Create"
    Public Function CreateBranch(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim Sqldr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@BranchCode", SqlDbType.VarChar, 50).Value = _BranchCode
            SqlCmd.Parameters.Add("@BranchName", SqlDbType.VarChar, -1).Value = _BranchName
            SqlCmd.Parameters.Add("@BranchVillage", SqlDbType.VarChar, 50).Value = _Village
            SqlCmd.Parameters.Add("@BranchCity", SqlDbType.VarChar, 50).Value = _City
            SqlCmd.Parameters.Add("@BranchAddress", SqlDbType.VarChar, 100).Value = _Address
            SqlCmd.Parameters.Add("@BranchZipCode", SqlDbType.VarChar, 10).Value = _Zipcode
            SqlCmd.Parameters.Add("@BranchSubDistrict", SqlDbType.VarChar, 50).Value = _SubDistrik
            SqlCmd.Parameters.Add("@HeadOffice", SqlDbType.BigInt).Value = _HeadOffice
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBy
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 50).Value = _Description
            SqlCmd.Parameters.Add("@Fax", SqlDbType.VarChar, 20).Value = _Fax
            SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value = _Phone
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Branch_Insert @BranchCode,@BranchName,@BranchVillage,@BranchCity,@BranchAddress,@BranchZipCode,@BranchSubDistrict,@HeadOffice,@PIC, @Description,@Fax,@Phone" ', @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            Sqldr = SqlCmd.ExecuteReader()


            While SqlDr.Read
                If Not IsDBNull(Sqldr("Result")) Then _PkBranch = Sqldr("Result")
            End While

            SqlDr.Close()

            For i As Integer = 0 To _dtAccount.Rows.Count - 1
                'If Not String.IsNullOrEmpty(_dtAccount.Rows(i).Item("AccountNo").ToString) Then
                SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _PkBranch
                SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _fk_bank
                SqlCmd.Parameters.Add("@AccNo", SqlDbType.VarChar, 10).Value = _dtAccount.Rows(i).Item("AccountNo").ToString
                SqlCmd.Parameters.Add("@FkCoa", SqlDbType.BigInt).Value = _fk_coa
                'SqlCmd.Parameters.Add("@Branch", SqlDbType.VarChar, 100).Value = _dtAccount.Rows(i).Item("BranchBank").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "BranchAccountDetil_Insert @FkBranch, @FkBank,@AccNo,@FkCoa"
                SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                'End If
            Next

            For i As Integer = 0 To _dtContact.Rows.Count - 1
                'If Not String.IsNullOrEmpty(_dtContact.Rows(i).Item("Phone").ToString) Then
                SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _PkBranch
                SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _fk_employee
                SqlCmd.Parameters.Add("@Mobile", SqlDbType.VarChar, 20).Value = _dtContact.Rows(i).Item("Mobile").ToString
                SqlCmd.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = _dtContact.Rows(i).Item("Email").ToString
                    SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "BranchContactDetil_Insert @FkBranch, @FkEmployee, @Mobile, @Email"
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
#End Region

#Region "Update"
    Public Function EditBranch(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsdata As New DataSet
        Dim Dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@pk", SqlDbType.BigInt).Value = _PkBranch
            SqlCmd.Parameters.Add("@BranchCode", SqlDbType.VarChar, 10).Value = _BranchCode
            SqlCmd.Parameters.Add("@BranchName", SqlDbType.VarChar, 50).Value = _BranchName
            SqlCmd.Parameters.Add("@BranchVillage", SqlDbType.VarChar, 50).Value = _Village
            SqlCmd.Parameters.Add("@BranchCity", SqlDbType.VarChar, 50).Value = _City
            SqlCmd.Parameters.Add("@BranchAddress", SqlDbType.VarChar, 100).Value = _Address
            SqlCmd.Parameters.Add("@BranchZipCode", SqlDbType.VarChar, 10).Value = _Zipcode
            SqlCmd.Parameters.Add("@BranchSubDistrict", SqlDbType.VarChar, 50).Value = _SubDistrik
            SqlCmd.Parameters.Add("@HeadOffice", SqlDbType.BigInt).Value = _HeadOffice
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBy
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 50).Value = _Description
            SqlCmd.Parameters.Add("@Fax", SqlDbType.VarChar, 20).Value = _Fax
            SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value = _Phone
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Branch_Edit @pk, @BranchCode,@BranchName,@BranchVillage,@BranchCity,@BranchAddress,@BranchZipCode,@BranchSubDistrict,@HeadOffice,@PIC,@Description,@Fax,@Phone"
            SqlCmd.Connection = SqlConn
            Dr = SqlCmd.ExecuteReader()

            While Dr.Read
                If Not IsDBNull(Dr("Result")) Then _PkBranch = Dr("Result")
            End While

            Dr.Close()

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkBranch
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BranchAccountDetil_Delete @Pk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtAccount.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtAccount.Rows(i).Item("AccountNo").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Clear()
                    SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _PkBranch
                    SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _dtAccount.Rows(i).Item("Fk_MsBank")
                    SqlCmd.Parameters.Add("@AccNo", SqlDbType.VarChar, 10).Value = _dtAccount.Rows(i).Item("AccountNo").ToString
                    SqlCmd.Parameters.Add("@FkCOA", SqlDbType.BigInt).Value = _dtAccount.Rows(i).Item("Fk_MsCOA")
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "BranchAccountDetil_Insert @FkBranch,@FkBank,@AccNo,@FkCOA"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@PkBranch", SqlDbType.BigInt).Value = _PkBranch
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BranchContactDetil_Delete @PkBranch"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtContact.Rows.Count - 1
                'If Not String.IsNullOrEmpty(_dtContact.Rows(i).Item("Phone").ToString) Then
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _PkBranch
                SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _dtContact.Rows(i).Item("Fk_MsEmployee")
                'SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value = _dtContact.Rows(i).Item("Phone").ToString
                'SqlCmd.Parameters.Add("@Fax", SqlDbType.VarChar, 20).Value = _dtContact.Rows(i).Item("Fax").ToString
                SqlCmd.Parameters.Add("@Mobile", SqlDbType.VarChar, 20).Value = _dtContact.Rows(i).Item("Mobile").ToString
                SqlCmd.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = _dtContact.Rows(i).Item("Email").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "BranchContactDetil_Insert @FkBranch, @FkEmployee, @Mobile, @Email"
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
#End Region

#Region "Delete"
    Public Function RemoveBranch(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PkBranch", SqlDbType.BigInt).Value = _PkBranch
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Branch_Delete @PkBranch, @PIC"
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
#End Region
End Class
