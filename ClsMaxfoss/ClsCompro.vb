Imports System.Data.SqlClient
Imports System.Configuration
Public Class ClsCompro
    Dim _IBSConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString()
    Dim _PkCompro As Int64
    Dim _SearchTermCompro As String
    Dim _CurrentPageCompro As Integer
    Dim _ResultCompro As Integer
    Dim _OrderTermCompro As String
    Dim _strSearch1Compro As String
    Dim _strSearch2Compro As String
    Dim _dtDetail As DataTable
    Dim _Comproname As String
    Dim _Address1 As String
    Dim _Address2 As String
    Dim _PICByCompro As Int64
    Dim _PICDateCompro As DateTime
    Dim _TypeCompro As String
    Dim _PageCompro As String
    Dim _DescriptionCompro As String
    Dim _ZipCode As String
    Dim _Phone As String
    Dim _Fax As String
    Dim _Email As String
    Dim _NPWPNo As String
    Dim _NPWPDate As DateTime
    Dim _NPWPSigning As String
    Dim _TaxNo As String
    Dim _AccNo As String
    Dim _AccName As String
    Dim _FkBank As Int64
    Dim _FkCOA As Int64
    Dim _BankName As String
    Dim _COANo As String
    Dim _dtbank As DataTable
    Dim _RT As String
    Dim _RW As String
    Public Property SearchTerm() As String
        Get
            SearchTerm = _SearchTermCompro
        End Get
        Set(ByVal value As String)
            _SearchTermCompro = value
        End Set
    End Property

    Public Property CurrentPage() As Integer
        Get
            CurrentPage = _CurrentPageCompro
        End Get
        Set(ByVal value As Integer)
            _CurrentPageCompro = value
        End Set
    End Property

    Public ReadOnly Property Result() As Integer
        Get
            Result = _ResultCompro
        End Get
    End Property

    Public Property OrderTerm() As String
        Get
            OrderTerm = _OrderTermCompro
        End Get
        Set(ByVal value As String)
            _OrderTermCompro = value
        End Set
    End Property
    Public Property RT() As String
        Get
            RT = _RT
        End Get
        Set(ByVal value As String)
            _RT = value
        End Set
    End Property
    Public Property RW() As String
        Get
            RW = _RW
        End Get
        Set(ByVal value As String)
            _RW = value
        End Set
    End Property
    Public Property strSearch1() As String
        Get
            strSearch1 = _strSearch1Compro
        End Get
        Set(ByVal value As String)
            _strSearch1Compro = value
        End Set
    End Property

    Public Property strSearch2() As String
        Get
            strSearch2 = _strSearch2Compro
        End Get
        Set(ByVal value As String)
            _strSearch2Compro = value
        End Set
    End Property
    Public Property PICBy() As Int64
        Get
            PICBy = _PICByCompro
        End Get
        Set(ByVal value As Int64)
            _PICByCompro = value
        End Set
    End Property
    Public Property PICDate() As DateTime
        Get
            PICDate = _PICDateCompro
        End Get
        Set(ByVal value As DateTime)
            _PICDateCompro = value
        End Set
    End Property
    Public Property Description() As String
        Get
            Description = _DescriptionCompro
        End Get
        Set(ByVal value As String)
            _DescriptionCompro = value
        End Set
    End Property
    Public Property Page() As String
        Get
            Page = _PageCompro
        End Get
        Set(ByVal value As String)
            _PageCompro = value
        End Set
    End Property
    Public Property ComproName() As String
        Get
            ComproName = _Comproname
        End Get
        Set(ByVal value As String)
            _Comproname = value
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
    Public Property dtbank() As DataTable
        Get
            dtbank = _dtbank
        End Get
        Set(ByVal value As DataTable)
            _dtbank = value
        End Set
    End Property
    Public Property Fk_Bank() As Int64
        Get
            Fk_Bank = _FkBank
        End Get
        Set(ByVal value As Int64)
            _FkBank = value
        End Set
    End Property
    Public Property Type() As String
        Get
            Type = _TypeCompro
        End Get
        Set(ByVal value As String)
            _TypeCompro = value
        End Set
    End Property
    Public Property Pk() As Int64
        Get
            Pk = _PkCompro
        End Get
        Set(ByVal value As Int64)
            _PkCompro = value
        End Set
    End Property
    Public Property Address1() As String
        Get
            Address1 = _Address1
        End Get
        Set(ByVal value As String)
            _Address1 = value
        End Set
    End Property
    Public Property Address2() As String
        Get
            Address2 = _Address2
        End Get
        Set(ByVal value As String)
            _Address2 = value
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
    Public Property Fax() As String
        Get
            Fax = _Fax
        End Get
        Set(ByVal value As String)
            _Fax = value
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
    Public Property ZipCode() As String
        Get
            ZipCode = _ZipCode
        End Get
        Set(ByVal value As String)
            _ZipCode = value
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
    Public Property NPWPSigning() As String
        Get
            NPWPSigning = _NPWPSigning
        End Get
        Set(ByVal value As String)
            _NPWPSigning = value
        End Set
    End Property
    Public Property NPWPDate() As DateTime
        Get
            NPWPDate = _NPWPDate
        End Get
        Set(ByVal value As DateTime)
            _NPWPDate = value
        End Set
    End Property
    Public Property AccNo() As String
        Get
            AccNo = _AccNo
        End Get
        Set(ByVal value As String)
            _AccNo = value
        End Set
    End Property
    Public Property AccName() As String
        Get
            AccName = _AccName
        End Get
        Set(ByVal value As String)
            _AccName = value
        End Set
    End Property
    Public Property TaxNo() As String
        Get
            TaxNo = _TaxNo
        End Get
        Set(ByVal value As String)
            _TaxNo = value
        End Set
    End Property
    Public Property FkCOA() As Int64
        Get
            FkCOA = _FkCOA
        End Get
        Set(ByVal value As Int64)
            _FkCOA = value
        End Set
    End Property
#Region "retrieve"

    Public Function RetrieveCompanyInfoXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCompro
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCompro
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCompro
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Compro_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveCompanyInfoViewSearchXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@BranchCode", SqlDbType.VarChar, 50).Value = _strSearch1Compro
            SqlCmd.Parameters.Add("@BranchName", SqlDbType.VarChar, 100).Value = _strSearch2Compro
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCompro
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCompro
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCompro
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Compro_RetrieveBySearchXLS @BranchCode, @BranchName, @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveCompro(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCompro
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCompro
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCompro
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Compro_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    'Public Function RetrieveComproSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
    '    Dim SqlConn As New SqlConnection(_IBSConnectionString)
    '    Dim SqlCmd As New SqlCommand
    '    Try
    '        SqlConn.Open()
    '        SqlCmd.Parameters.Add("@PlantCode", SqlDbType.VarChar, 10).Value = _strSearch1Compro
    '        SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCompro
    '        SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCompro
    '        SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCompro
    '        SqlCmd.CommandType = CommandType.Text

    '        SqlCmd.CommandText = "Compro_RetrieveBySearch @PlantCode, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function CheckCompro(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkCompro
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Compro_Check @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_MsCompanyProfile")) Then _ResultCompro = SqlDr("Pk_MsCompanyProfile")
                _PkCompro = SqlDr("Pk_MsCompanyProfile")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveCompros(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkCompro
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Compro_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("CompanyName")) Then _Comproname = dr("CompanyName")
                If Not IsDBNull(dr("CompanyAddress1")) Then _Address1 = dr("CompanyAddress1")
                If Not IsDBNull(dr("CompanyAddress2")) Then _Address2 = dr("CompanyAddress2")
                If Not IsDBNull(dr("CompanyZipCode")) Then _ZipCode = dr("CompanyZipCode")
                If Not IsDBNull(dr("CompanyPhoneNo")) Then _Phone = dr("CompanyPhoneNo")
                If Not IsDBNull(dr("CompanyFaxNo")) Then _Fax = dr("CompanyFaxNo")
                If Not IsDBNull(dr("CompanyEmail")) Then _Email = dr("CompanyEmail")
                If Not IsDBNull(dr("CompanyNPWPNo")) Then _NPWPNo = dr("CompanyNPWPNo")
                If Not IsDBNull(dr("CompanyNPWPDate")) Then _NPWPDate = dr("CompanyNPWPDate")
                If Not IsDBNull(dr("VATInvSigning")) Then _NPWPSigning = dr("VATInvSigning")
                If Not IsDBNull(dr("CompanyTaxNo")) Then _TaxNo = dr("CompanyTaxNo")
                If Not IsDBNull(dr("RT")) Then _RT = dr("RT")
                If Not IsDBNull(dr("RW")) Then _RW = dr("RW")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveDetilCompro(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkCompro
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Compro_RetrieveDetailByPk @Pk"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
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
    Public Function CreateCompro(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim Sqldr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _Comproname
            SqlCmd.Parameters.Add("@Address1", SqlDbType.VarChar, 255).Value = _Address1
            SqlCmd.Parameters.Add("@Address2", SqlDbType.VarChar, 255).Value = _Address2
            SqlCmd.Parameters.Add("@RT", SqlDbType.VarChar, 5).Value = _RT
            SqlCmd.Parameters.Add("@RW", SqlDbType.VarChar, 5).Value = _RW
            SqlCmd.Parameters.Add("@ZipCode", SqlDbType.VarChar, 5).Value = _ZipCode
            SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 50).Value = _Phone
            SqlCmd.Parameters.Add("@Fax", SqlDbType.VarChar, 25).Value = _Fax
            SqlCmd.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = _Email
            SqlCmd.Parameters.Add("@NpwpNo", SqlDbType.VarChar, 20).Value = _NPWPNo
            SqlCmd.Parameters.Add("@NpwpDate", SqlDbType.DateTime).Value = _NPWPDate
            SqlCmd.Parameters.Add("@Vat", SqlDbType.VarChar, 50).Value = _NPWPSigning
            SqlCmd.Parameters.Add("@TaxNo", SqlDbType.VarChar, 20).Value = _TaxNo
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByCompro
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Compro_Insert @Name,@Address1,"
            SqlCmd.CommandText += "@Address2,@RT,@RW,@ZipCode,@Phone,@Fax,@Email,@NpwpNo,@NpwpDate,"
            SqlCmd.CommandText += "@Vat,@TaxNo,@PIC"
            SqlCmd.Connection = SqlConn
            Sqldr = SqlCmd.ExecuteReader()


            While Sqldr.Read
                If Not IsDBNull(Sqldr("Result")) Then _PkCompro = Sqldr("Result")
            End While

            Sqldr.Close()

            For i As Integer = 0 To _dtbank.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtbank.Rows(i).Item("AccNo").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@FK", SqlDbType.BigInt).Value = _PkCompro
                    SqlCmd.Parameters.Add("@AccNo", SqlDbType.VarChar, 50).Value = _dtbank.Rows(i).Item("AccNo").ToString()
                    SqlCmd.Parameters.Add("@AccName", SqlDbType.VarChar, 20).Value = _dtbank.Rows(i).Item("AccName").ToString()
                    SqlCmd.Parameters.Add("@Bank", SqlDbType.BigInt).Value = _FkBank
                    SqlCmd.Parameters.Add("@Coa", SqlDbType.BigInt).Value = _FkCOA
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "ComproDetail_Insert @FK, @AccNo,@AccName, @Bank, @Coa"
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
    Public Function EditCompro(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim Sqldr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkCompro
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _Comproname
            SqlCmd.Parameters.Add("@Address1", SqlDbType.VarChar, 255).Value = _Address1
            SqlCmd.Parameters.Add("@Address2", SqlDbType.VarChar, 255).Value = _Address2
            SqlCmd.Parameters.Add("@RT", SqlDbType.VarChar, 5).Value = _RT
            SqlCmd.Parameters.Add("@RW", SqlDbType.VarChar, 5).Value = _RW
            SqlCmd.Parameters.Add("@ZipCode", SqlDbType.VarChar, 5).Value = _ZipCode
            SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 50).Value = _Phone
            SqlCmd.Parameters.Add("@Fax", SqlDbType.VarChar, 25).Value = _Fax
            SqlCmd.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = _Email
            SqlCmd.Parameters.Add("@NpwpNo", SqlDbType.VarChar, 20).Value = _NPWPNo
            SqlCmd.Parameters.Add("@NpwpDate", SqlDbType.DateTime).Value = _NPWPDate
            SqlCmd.Parameters.Add("@Vat", SqlDbType.VarChar, 50).Value = _NPWPSigning
            SqlCmd.Parameters.Add("@TaxNo", SqlDbType.VarChar, 20).Value = _TaxNo
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByCompro
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Compro_Edit @Pk,@Name,@Address1,"
            SqlCmd.CommandText += "@Address2,@RT,@RW,@ZipCode,@Phone,@Fax,@Email,@NpwpNo,@NpwpDate,"
            SqlCmd.CommandText += "@Vat,@TaxNo,@PIC"
            SqlCmd.Connection = SqlConn
            Sqldr = SqlCmd.ExecuteReader()


            While Sqldr.Read
                If Not IsDBNull(Sqldr("Result")) Then _PkCompro = Sqldr("Result")
            End While

            Sqldr.Close()

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkCompro
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ComproDetail_Delete @Pk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtbank.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtbank.Rows(i).Item("AccNo").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@FK", SqlDbType.BigInt).Value = _PkCompro
                    SqlCmd.Parameters.Add("@AccNo", SqlDbType.VarChar, 50).Value = _dtbank.Rows(i).Item("AccNo").ToString()
                    SqlCmd.Parameters.Add("@AccName", SqlDbType.VarChar, 20).Value = _dtbank.Rows(i).Item("AccName").ToString()
                    SqlCmd.Parameters.Add("@Bank", SqlDbType.BigInt).Value = _dtbank.Rows(i).Item("Fk_MsBank")
                    SqlCmd.Parameters.Add("@Coa", SqlDbType.BigInt).Value = _dtbank.Rows(i).Item("Fk_COA").ToString()
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "ComproDetail_Insert @FK, @AccNo,@AccName, @Bank, @Coa"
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
#Region "Delete"
    Public Function RemoveCompro(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkCompro
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByCompro

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Compro_Delete @Pk, @PIC" ', @PICBranch, @PICPosition"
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
#Region "audit trail"
    Public Function CreateAccessTrail(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByCompro
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateCompro
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageCompro
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionCompro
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
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageCompro
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeCompro
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByCompro
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateCompro
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionCompro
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
#End Region
End Class
