Imports System.Data.SqlClient
Imports System.Configuration
Public Class ClsCounter
    Dim _IBSConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString()
    Dim _PkCounter As Int64
    Dim _SearchTermCounter As String
    Dim _CurrentPageCounter As Integer
    Dim _ResultCounter As Integer
    Dim _OrderTermCounter As String
    Dim _strSearch1Counter As String
    Dim _strSearch2Counter As String
    Dim _Counter As Integer
    Dim _First As String
    Dim _Middle As String
    Dim _Digit As Integer
    Dim _PICBy As Int64
    Dim _FkPlant As String
    Dim _DescriptionCounter As String
    Dim _Last As String
    Dim _Module As String
    Dim _Result As String
    Dim _Example As String

    'Tax Invoice Counter'
    Dim _PkTaxCounter As Int64
    Dim _SearchTermTaxCounter As String
    Dim _CurrentPageTaxCounter As Integer
    Dim _ResultTaxCounter As Integer
    Dim _OrderTermTaxCounter As String
    Dim _strSearch1TaxCounter As String
    Dim _strSearch2TaxCounter As String
    Dim _TypeTaxCounter As String
    Dim _TaxCounterCode As String
    Dim _TaxCounterStart As Integer
    Dim _TaxCounterEnd As Integer
    Dim _StartDateTax As DateTime
    Dim _EndDateTax As DateTime
    Dim _DescriptionTaxCounter As String
    Dim _PICByTaxCounter As Int64
    Dim _PICDateTaxCounter As DateTime
    Dim _PageTaxCounter As String
    Dim _TaxCounterNo As Integer


    Public Property strSearch1TaxCounter As String
        Get
            strSearch1TaxCounter = _strSearch1TaxCounter
        End Get
        Set(ByVal value As String)
            _strSearch1TaxCounter = value
        End Set
    End Property
    Public Property strSearch2TaxCounter As String
        Get
            strSearch2TaxCounter = _strSearch2TaxCounter
        End Get
        Set(ByVal value As String)
            _strSearch2TaxCounter = value
        End Set
    End Property
    Public Property SearchTermCounter() As String
        Get
            SearchTermCounter = _SearchTermCounter
        End Get
        Set(ByVal value As String)
            _SearchTermCounter = value
        End Set
    End Property

    Public Property CurrentPageCounter() As Integer
        Get
            CurrentPageCounter = _CurrentPageCounter
        End Get
        Set(ByVal value As Integer)
            _CurrentPageCounter = value
        End Set
    End Property

    Public Property FkPlant As String
        Get
            FkPlant = _FkPlant
        End Get
        Set(value As String)
            _FkPlant = value
        End Set
    End Property

    Public Property ResultCounter As Integer
        Get
            ResultCounter = _ResultCounter
        End Get
        Set(value As Integer)
            _ResultCounter = value
        End Set
    End Property

    Public Property OrderTermCounter() As String
        Get
            OrderTermCounter = _OrderTermCounter
        End Get
        Set(ByVal value As String)
            _OrderTermCounter = value
        End Set
    End Property

    Public Property ModuleCounter() As String
        Get
            ModuleCounter = _Module
        End Get
        Set(ByVal value As String)
            _Module = value
        End Set
    End Property

    Public Property Result() As String
        Get
            Result = _Result
        End Get
        Set(ByVal value As String)
            _Result = value
        End Set
    End Property

    Public Property strSearch1Counter() As String
        Get
            strSearch1Counter = _strSearch1Counter
        End Get
        Set(ByVal value As String)
            _strSearch1Counter = value
        End Set
    End Property

    Public Property strSearch2Counter() As String
        Get
            strSearch2Counter = _strSearch2Counter
        End Get
        Set(ByVal value As String)
            _strSearch2Counter = value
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

    Public Property DescriptionCounter() As String
        Get
            DescriptionCounter = _DescriptionCounter
        End Get
        Set(ByVal value As String)
            _DescriptionCounter = value
        End Set
    End Property

    Public Property Counter() As Integer
        Get
            Counter = _Counter
        End Get
        Set(ByVal value As Integer)
            _Counter = value
        End Set
    End Property

    Public Property PkCounter() As Int64
        Get
            PkCounter = _PkCounter
        End Get
        Set(ByVal value As Int64)
            _PkCounter = value
        End Set
    End Property

    Public Property First() As String
        Get
            First = _First
        End Get
        Set(ByVal value As String)
            _First = value
        End Set
    End Property
    Public Property Example() As String
        Get
            Example = _Example
        End Get
        Set(ByVal value As String)
            _Example = value
        End Set
    End Property

    Public Property Middle() As String
        Get
            Middle = _Middle
        End Get
        Set(ByVal value As String)
            _Middle = value
        End Set
    End Property

    Public Property Last() As String
        Get
            Last = _Last
        End Get
        Set(ByVal value As String)
            _Last = value
        End Set
    End Property

    Public Property Digit As Integer
        Get
            Digit = _Digit
        End Get
        Set(value As Integer)
            _Digit = value
        End Set
    End Property

    'Tax Invoice Counter'
    Public Property SearchTermTaxCounter() As String
        Get
            SearchTermTaxCounter = _SearchTermTaxCounter
        End Get
        Set(ByVal value As String)
            _SearchTermTaxCounter = value
        End Set
    End Property

    Public Property CurrentPageTaxCounter() As Integer
        Get
            CurrentPageTaxCounter = _CurrentPageTaxCounter
        End Get
        Set(ByVal value As Integer)
            _CurrentPageTaxCounter = value
        End Set
    End Property

    Public Property ResultTaxCounter As Integer
        Get
            ResultTaxCounter = _ResultTaxCounter
        End Get
        Set(ByVal value As Integer)
            _ResultTaxCounter = value
        End Set
    End Property

    Public Property OrderTermTaxCounter() As String
        Get
            OrderTermTaxCounter = _OrderTermTaxCounter
        End Get
        Set(ByVal value As String)
            _OrderTermTaxCounter = value
        End Set
    End Property
    Public Property TypeTaxCounter() As String
        Get
            TypeTaxCounter = _TypeTaxCounter
        End Get
        Set(ByVal value As String)
            _TypeTaxCounter = value
        End Set
    End Property
    Public Property PkTaxCounter() As Int64
        Get
            PkTaxCounter = _PkTaxCounter
        End Get
        Set(ByVal value As Int64)
            _PkTaxCounter = value
        End Set
    End Property
    Public Property PICByTaxCounter() As Int64
        Get
            PICByTaxCounter = _PICByTaxCounter
        End Get
        Set(ByVal value As Int64)
            _PICByTaxCounter = value
        End Set
    End Property
    Public Property PICDateTaxCounter() As DateTime
        Get
            PICDateTaxCounter = _PICDateTaxCounter
        End Get
        Set(ByVal value As DateTime)
            _PICDateTaxCounter = value
        End Set
    End Property
    Public Property DescriptionTaxCounter() As String
        Get
            DescriptionTaxCounter = _DescriptionTaxCounter
        End Get
        Set(ByVal value As String)
            _DescriptionTaxCounter = value
        End Set
    End Property
    Public Property PageTaxCounter() As String
        Get
            PageTaxCounter = _PageTaxCounter
        End Get
        Set(ByVal value As String)
            _PageTaxCounter = value
        End Set
    End Property
    Public Property TaxCounterCode() As String
        Get
            TaxCounterCode = _TaxCounterCode
        End Get
        Set(ByVal value As String)
            _TaxCounterCode = value
        End Set
    End Property
    Public Property TaxCounterStart() As Integer
        Get
            TaxCounterStart = _TaxCounterStart
        End Get
        Set(ByVal value As Integer)
            _TaxCounterStart = value
        End Set
    End Property
    Public Property TaxCounterNo() As Integer
        Get
            TaxCounterNo = _TaxCounterNo
        End Get
        Set(ByVal value As Integer)
            _TaxCounterNo = value
        End Set
    End Property
    Public Property TaxCounterEnd() As Integer
        Get
            TaxCounterEnd = _TaxCounterEnd
        End Get
        Set(ByVal value As Integer)
            _TaxCounterEnd = value
        End Set
    End Property
    Public Property StartDateCounter() As DateTime
        Get
            StartDateCounter = _StartDateTax
        End Get
        Set(ByVal value As DateTime)
            _StartDateTax = value
        End Set
    End Property
    Public Property EndDateCounter() As DateTime
        Get
            EndDateCounter = _EndDateTax
        End Get
        Set(ByVal value As DateTime)
            _EndDateTax = value
        End Set
    End Property

#Region "retrieve"
    Public Function RunningNumber(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim sqldr As SqlDataReader

        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Module", SqlDbType.VarChar, 50).Value = _Module
            SqlCmd.Parameters.Add("@FkPlant", SqlDbType.BigInt).Value = _FkPlant
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "sp_RunningNumber @Module, @FkPlant"
            SqlCmd.Connection = SqlConn
            sqldr = SqlCmd.ExecuteReader


            While sqldr.Read
                If Not IsDBNull(sqldr("Result")) Then _Result = sqldr("Result")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RunningNumberWO(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim sqldr As SqlDataReader

        Try
            SqlConn.Open()
            'SqlCmd.Parameters.Add("@Module", SqlDbType.VarChar, 50).Value = _Module
            SqlCmd.Parameters.Add("@FkPlant", SqlDbType.BigInt).Value = _FkPlant
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "sp_RunningNumberWO 'Work Order', @FkPlant"
            SqlCmd.Connection = SqlConn
            sqldr = SqlCmd.ExecuteReader


            While sqldr.Read
                If Not IsDBNull(sqldr("Result")) Then _Result = sqldr("Result")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveCounters(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkCounter
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Counter_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            'Dim SqlDa As New SqlDataAdapter(SqlCmd)
            'SqlDa.Fill(dsData)
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Module")) Then _Module = SqlDr("Module")
                If Not IsDBNull(SqlDr("Counter")) Then _Counter = SqlDr("Counter")
                If Not IsDBNull(SqlDr("First")) Then _First = SqlDr("First")
                If Not IsDBNull(SqlDr("Middle")) Then _Middle = SqlDr("Middle")
                If Not IsDBNull(SqlDr("Last")) Then _Last = SqlDr("Last")
                If Not IsDBNull(SqlDr("digit")) Then _Digit = SqlDr("Digit")
                If Not IsDBNull(SqlDr("BranchCode")) Then _FkPlant = SqlDr("BranchCode")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function


    Public Function RetrieveModule(ByRef dsData As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Module_retrieveAll"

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

    Public Function RetrieveCounter(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCounter
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCounter
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCounter
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Counter_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveCounterSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PlantCode", SqlDbType.VarChar, 25).Value = _strSearch1Counter
            SqlCmd.Parameters.Add("@ApplicationName", SqlDbType.VarChar, 50).Value = _strSearch2Counter
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermCounter
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageCounter
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermCounter
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Counter_RetrieveBySearch @PlantCode,@ApplicationName, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function CheckCounter(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@module", SqlDbType.VarChar, 50).Value = _Module
            SqlCmd.Parameters.Add("@plant", SqlDbType.VarChar, 50).Value = _FkPlant
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Counter_Check @Module,@Plant"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                _ResultCounter = SqlDr("total")
                _PkCounter = SqlDr("pk_MsCounter")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveCounterDetail(ByRef dtset As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkApprovalSchemaHeader", SqlDbType.VarChar, 50).Value = _PkCounter
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CounterDetail_Retrieve @FkApprovalSchemaHeader"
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
    'Tax Invoice Counter'

    Public Function RetrieveTaxCounters(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTaxCounter
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TaxCounter_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            'Dim SqlDa As New SqlDataAdapter(SqlCmd)
            'SqlDa.Fill(dsData)
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("TaxInvoiceCode")) Then _TaxCounterCode = SqlDr("TaxInvoiceCode")
                If Not IsDBNull(SqlDr("TaxInvoiceNoStart")) Then _TaxCounterStart = SqlDr("TaxInvoiceNoStart")
                If Not IsDBNull(SqlDr("TaxInvoiceNoEnd")) Then _TaxCounterEnd = SqlDr("TaxInvoiceNoEnd")
                If Not IsDBNull(SqlDr("StarDate")) Then _StartDateTax = SqlDr("StarDate")
                If Not IsDBNull(SqlDr("EndDate")) Then _EndDateTax = SqlDr("EndDate")
                If Not IsDBNull(SqlDr("CounterTax")) Then _TaxCounterNo = SqlDr("CounterTax")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveTaxCounter(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermTaxCounter
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageTaxCounter
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermTaxCounter
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "TaxCounter_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveTaxCounterSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Start", SqlDbType.VarChar, 50).Value = _strSearch1TaxCounter
            SqlCmd.Parameters.Add("@End", SqlDbType.VarChar, 50).Value = _strSearch2TaxCounter
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermTaxCounter
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageTaxCounter
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermTaxCounter
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "TaxCounter_RetrieveBySearch @Start,@End, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function CheckTaxCounter(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTaxCounter
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TaxCounter_Check @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_MsTaxInvoiceCounter")) Then _ResultTaxCounter = SqlDr("Pk_MsTaxInvoiceCounter")
                _PkCounter = SqlDr("Pk_MsTaxInvoiceCounter")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function SetCounter(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Plant", SqlDbType.BigInt).Value = _FkPlant
            SqlCmd.Parameters.Add("@Module", SqlDbType.VarChar, 50).Value = _Module
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Set_Counter @Plant, @Module"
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
#End Region

#Region "audit trail"

    'Tax Invoice Counter'
    Public Function CreateAccessTrailTaxCounter(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByTaxCounter
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateTaxCounter
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageTaxCounter
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionTaxCounter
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
    Public Function CreateActionTrailTaxCounter(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageTaxCounter
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeTaxCounter
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByTaxCounter
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateTaxCounter
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionTaxCounter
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

#Region "Create"
    Public Function CreateCounter(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        'Dim Sqldr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Module", SqlDbType.VarChar, 50).Value = _Module
            SqlCmd.Parameters.Add("@Plant", SqlDbType.VarChar, 50).Value = _FkPlant
            SqlCmd.Parameters.Add("@Counter", SqlDbType.Int).Value = _Counter
            SqlCmd.Parameters.Add("@First", SqlDbType.VarChar, 25).Value = _First
            SqlCmd.Parameters.Add("@Middle", SqlDbType.VarChar, 25).Value = _Middle
            SqlCmd.Parameters.Add("@Last", SqlDbType.VarChar, 25).Value = _Last
            SqlCmd.Parameters.Add("@Digit", SqlDbType.Int).Value = _Digit
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBy
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Counter_Insert @Module,@Plant,@Counter, @First,@Middle,@Last,@Digit,@pic"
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

#Region "Edit"

    Public Function EditCounter(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        'Dim Sqldr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkCounter
            SqlCmd.Parameters.Add("@Module", SqlDbType.VarChar, 50).Value = _Module
            SqlCmd.Parameters.Add("@Plant", SqlDbType.VarChar, 50).Value = _FkPlant
            SqlCmd.Parameters.Add("@Counter", SqlDbType.Int).Value = _Counter
            SqlCmd.Parameters.Add("@First", SqlDbType.VarChar, 25).Value = _First
            SqlCmd.Parameters.Add("@Middle", SqlDbType.VarChar, 25).Value = _Middle
            SqlCmd.Parameters.Add("@Last", SqlDbType.VarChar, 25).Value = _Last
            SqlCmd.Parameters.Add("@Digit", SqlDbType.Int).Value = _Digit
            SqlCmd.Parameters.Add("@Example", SqlDbType.VarChar, 50).Value = _example
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBy
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Counter_Edit @Pk,@Module,@Plant,@Counter,"
            SqlCmd.CommandText += "@First,@Middle,@Last,@digit,@Example,"
            SqlCmd.CommandText += "@PIC"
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
    'Tax Invoice Counter'
    Public Function SaveTaxCounter(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        'Dim Sqldr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 25).Value = _TaxCounterCode
            SqlCmd.Parameters.Add("@StartNo", SqlDbType.Int).Value = _TaxCounterStart
            SqlCmd.Parameters.Add("@EndNo", SqlDbType.Int).Value = _TaxCounterEnd
            SqlCmd.Parameters.Add("@Start", SqlDbType.DateTime).Value = _StartDateTax
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _EndDateTax
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByTaxCounter
            SqlCmd.Parameters.Add("@TaxNo", SqlDbType.Int).Value = _TaxCounterNo
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TaxCounter_Save @Code,@StartNo,@EndNo,"
            SqlCmd.CommandText += "@Start,@Date,"
            SqlCmd.CommandText += "@PIC, @TaxNo"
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
    Public Function EditTaxCounter(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        'Dim Sqldr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTaxCounter
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 25).Value = _TaxCounterCode
            SqlCmd.Parameters.Add("@StartNo", SqlDbType.Int).Value = _TaxCounterStart
            SqlCmd.Parameters.Add("@EndNo", SqlDbType.Int).Value = _TaxCounterEnd
            SqlCmd.Parameters.Add("@Start", SqlDbType.DateTime).Value = _StartDateTax
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _EndDateTax
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByTaxCounter
            SqlCmd.Parameters.Add("@TaxNo", SqlDbType.Int).Value = _TaxCounterNo

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TaxCounter_Edit @Pk,@Code,@StartNo,@EndNo,"
            SqlCmd.CommandText += "@Start,@Date,"
            SqlCmd.CommandText += "@PIC, @TaxNo"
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

    Public Function CounterReset(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkCounter
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBy

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Module_Reset @Pk, @PIC" ', @PICBranch, @PICPosition"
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

    Public Function RemoveTaxCounter(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTaxCounter
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByTaxCounter

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TaxCounter_Delete @Pk, @PIC" ', @PICBranch, @PICPosition"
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

#Region "Check Conflcted"
    Public Function CheckConflicted(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@StartDateTime", SqlDbType.DateTime).Value = _StartDateTax
            SqlCmd.Parameters.Add("@FinishDateTime", SqlDbType.DateTime).Value = _EndDateTax
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TaxCounter_CheckConflicted @StartDateTime, @FinishDateTime"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultTaxCounter = SqlDr("Result")
                '_PkTaxCounter = SqlDr("Result")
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

End Class
