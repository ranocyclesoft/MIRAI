Imports System.Data.SqlClient
Imports System.Configuration

Public Class clsQuotation
    Dim _IBSConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString()
    Dim _Pk_MsTemplateQuotation As Int64
    Dim _TemplateQuotationCode As String
    Dim _TemplateQuotationName As String
    Dim _TemplateQuotationDescription As String
    Dim _TemplateQuotationTotalAmount As Decimal
    Dim _TemplateQuotationTotalPartValue As Decimal
    Dim _TemplateQuotationTotalProcessValue As Decimal
    Dim _TemplateQuotationTotalCostPiece As Decimal
    Dim _TemplateQuotationTotalOtherValue As Decimal
    Dim _dtTemplateQuotationPurchasePart As DataTable
    Dim _dtTemplateQuotationMaterial As DataTable
    Dim _dtTemplateQuotationProcessCost As DataTable
    Dim _dtTemplateQuotationOther As DataTable
    Dim _dtTemplateQuotationTooling As DataTable
    Dim _PICByTemplateQuotation As Int64
    Dim _PICDateTemplateQuotation As DateTime
    Dim _PageTemplateQuotation As String
    Dim _TypeTemplateQuotation As String
    Dim _DescriptionTemplateQuotation As String
    Dim _SearchTermTemplateQuotation As String
    Dim _CurrentPageTemplateQuotation As Integer
    Dim _ResultTemplateQuotation As Integer
    Dim _OrderTermTemplateQuotation As String
    Dim _strSearch1TemplateQuotation As String
    Dim _strSearch2TemplateQuotation As String
    Dim _FkSalesQuotation As Int64

#Region "Property"
    Public Property FkSalesQuotation As Int64
        Get
            FkSalesQuotation = _FkSalesQuotation
        End Get
        Set(ByVal value As Int64)
            _FkSalesQuotation = value
        End Set
    End Property

    Public Property Pk_MsTemplateQuotation As Int64
        Get
            Pk_MsTemplateQuotation = _Pk_MsTemplateQuotation
        End Get
        Set(ByVal value As Int64)
            _Pk_MsTemplateQuotation = value
        End Set
    End Property
    Public Property TemplateQuotationCode As String
        Get
            TemplateQuotationCode = _TemplateQuotationCode
        End Get
        Set(ByVal value As String)
            _TemplateQuotationCode = value
        End Set
    End Property
    Public Property TemplateQuotationName As String
        Get
            TemplateQuotationName = _TemplateQuotationName
        End Get
        Set(ByVal value As String)
            _TemplateQuotationName = value
        End Set
    End Property
    Public Property TemplateQuotationDescription As String
        Get
            TemplateQuotationDescription = _TemplateQuotationDescription
        End Get
        Set(ByVal value As String)
            _TemplateQuotationDescription = value
        End Set
    End Property
    Public Property TemplateQuotationTotalAmount As Decimal
        Get
            TemplateQuotationTotalAmount = _TemplateQuotationTotalAmount
        End Get
        Set(ByVal value As Decimal)
            _TemplateQuotationTotalAmount = value
        End Set
    End Property
    Public Property TemplateQuotationTotalPartValue As Decimal
        Get
            TemplateQuotationTotalPartValue = _TemplateQuotationTotalPartValue
        End Get
        Set(ByVal value As Decimal)
            _TemplateQuotationTotalPartValue = value
        End Set
    End Property
    Public Property TemplateQuotationTotalProcessValue As Decimal
        Get
            TemplateQuotationTotalProcessValue = _TemplateQuotationTotalProcessValue
        End Get
        Set(ByVal value As Decimal)
            _TemplateQuotationTotalProcessValue = value
        End Set
    End Property
    Public Property TemplateQuotationTotalCostPiece As Decimal
        Get
            TemplateQuotationTotalCostPiece = _TemplateQuotationTotalCostPiece
        End Get
        Set(ByVal value As Decimal)
            _TemplateQuotationTotalCostPiece = value
        End Set
    End Property
    Public Property TemplateQuotationTotalOtherValue As Decimal
        Get
            TemplateQuotationTotalOtherValue = _TemplateQuotationTotalOtherValue
        End Get
        Set(ByVal value As Decimal)
            _TemplateQuotationTotalOtherValue = value
        End Set
    End Property
    Public Property dtTemplateQuotationMaterial As DataTable
        Get
            dtTemplateQuotationMaterial = _dtTemplateQuotationMaterial
        End Get
        Set(ByVal value As DataTable)
            _dtTemplateQuotationMaterial = value
        End Set
    End Property
    Public Property dtTemplateQuotationPurchasePart As DataTable
        Get
            dtTemplateQuotationPurchasePart = _dtTemplateQuotationPurchasePart
        End Get
        Set(ByVal value As DataTable)
            _dtTemplateQuotationPurchasePart = value
        End Set
    End Property
    Public Property dtTemplateQuotationProcessCost As DataTable
        Get
            dtTemplateQuotationProcessCost = _dtTemplateQuotationProcessCost
        End Get
        Set(ByVal value As DataTable)
            _dtTemplateQuotationProcessCost = value
        End Set
    End Property
    Public Property dtTemplateQuotationOther As DataTable
        Get
            dtTemplateQuotationOther = _dtTemplateQuotationOther
        End Get
        Set(ByVal value As DataTable)
            _dtTemplateQuotationOther = value
        End Set
    End Property
    Public Property dtTemplateQuotationTooling As DataTable
        Get
            dtTemplateQuotationTooling = _dtTemplateQuotationTooling
        End Get
        Set(ByVal value As DataTable)
            _dtTemplateQuotationTooling = value
        End Set
    End Property
    Public Property PICByTemplateQuotation As Int64
        Get
            PICByTemplateQuotation = _PICByTemplateQuotation
        End Get
        Set(ByVal value As Int64)
            _PICByTemplateQuotation = value
        End Set
    End Property
    Public Property PICDateTemplateQuotation As DateTime
        Get
            PICDateTemplateQuotation = _PICDateTemplateQuotation
        End Get
        Set(ByVal value As DateTime)
            _PICDateTemplateQuotation = value
        End Set
    End Property
    Public Property PageTemplateQuotation As String
        Get
            PageTemplateQuotation = _PageTemplateQuotation
        End Get
        Set(ByVal value As String)
            _PageTemplateQuotation = value
        End Set
    End Property
    Public Property TypeTemplateQuotation As String
        Get
            TypeTemplateQuotation = _TypeTemplateQuotation
        End Get
        Set(ByVal value As String)
            _TypeTemplateQuotation = value
        End Set
    End Property
    Public Property DescriptionTemplateQuotation As String
        Get
            DescriptionTemplateQuotation = _DescriptionTemplateQuotation
        End Get
        Set(ByVal value As String)
            _DescriptionTemplateQuotation = value
        End Set
    End Property
    Public Property SearchTermTemplateQuotation As String
        Get
            SearchTermTemplateQuotation = _SearchTermTemplateQuotation
        End Get
        Set(ByVal value As String)
            _SearchTermTemplateQuotation = value
        End Set
    End Property
    Public Property CurrentPageTemplateQuotation As Integer
        Get
            CurrentPageTemplateQuotation = _CurrentPageTemplateQuotation
        End Get
        Set(ByVal value As Integer)
            _CurrentPageTemplateQuotation = value
        End Set
    End Property
    Public Property ResultTemplateQuotation As Integer
        Get
            ResultTemplateQuotation = _ResultTemplateQuotation
        End Get
        Set(ByVal value As Integer)
            _ResultTemplateQuotation = value
        End Set
    End Property

    Public Property OrderTermTemplateQuotation As String
        Get
            OrderTermTemplateQuotation = _OrderTermTemplateQuotation
        End Get
        Set(ByVal value As String)
            _OrderTermTemplateQuotation = value
        End Set
    End Property
    Public Property strSearch1TemplateQuotation As String
        Get
            strSearch1TemplateQuotation = _strSearch1TemplateQuotation
        End Get
        Set(ByVal value As String)
            _strSearch1TemplateQuotation = value
        End Set
    End Property
    Public Property strSearch2TemplateQuotation As String
        Get
            strSearch2TemplateQuotation = _strSearch2TemplateQuotation
        End Get
        Set(ByVal value As String)
            _strSearch2TemplateQuotation = value
        End Set
    End Property
#End Region

#Region "Audit Trail"
    Public Function CreateAccessTrailTemplateQuotation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByTemplateQuotation
            SqlCmd.Parameters.Add("@PICDate ", SqlDbType.DateTime).Value = _PICDateTemplateQuotation
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageTemplateQuotation
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionTemplateQuotation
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
    Public Function CreateActionTrailTemplateQuotation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageTemplateQuotation
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeTemplateQuotation
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByTemplateQuotation
            SqlCmd.Parameters.Add("@PICDate ", SqlDbType.DateTime).Value = _PICDateTemplateQuotation
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionTemplateQuotation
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
    Public Function RetrieveTemplateQuotationSearchPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@TemplateCode", SqlDbType.VarChar, 50).Value = _strSearch1TemplateQuotation
            SqlCmd.Parameters.Add("@TemplateName", SqlDbType.VarChar, 50).Value = _strSearch2TemplateQuotation

            SqlCmd.Parameters.Add("@SearchTermTemplate", SqlDbType.VarChar, 500).Value = _SearchTermTemplateQuotation
            SqlCmd.Parameters.Add("@CurrentPageTemplate", SqlDbType.Int).Value = _CurrentPageTemplateQuotation
            SqlCmd.Parameters.Add("@OrderTermTemplate", SqlDbType.VarChar, 100).Value = _OrderTermTemplateQuotation
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "TemplateQuotation_RetrieveBySearchPop @TemplateCode,@TemplateName, @SearchTermTemplate, @CurrentPageTemplate, @OrderTermTemplate"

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
    Public Function RetrieveTemplateQuotationAllPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermTemplateQuotation
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageTemplateQuotation
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermTemplateQuotation
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TemplateQuotation_RetrieveAllPop @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function CheckTemplateQuotation(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@TemplateQuotationCode", SqlDbType.VarChar, 50).Value = _TemplateQuotationCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TemplateQuotation_Check @TemplateQuotationCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_MsTemplateQuotation")) Then _ResultTemplateQuotation = SqlDr("Pk_MsTemplateQuotation")
                _Pk_MsTemplateQuotation = SqlDr("Pk_MsTemplateQuotation")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveTemplateQuotation(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermTemplateQuotation
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageTemplateQuotation
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermTemplateQuotation
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TemplateQuotation_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveTemplateQuotationSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1TemplateQuotation
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _strSearch2TemplateQuotation
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermTemplateQuotation
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageTemplateQuotation
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermTemplateQuotation
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TemplateQuotation_RetrieveBySearch @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveTemplateQuotationbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsTemplateQuotation
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TemplateQuotation_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("TemplateQuotationCode")) Then _TemplateQuotationCode = SqlDr("TemplateQuotationCode")
                If Not IsDBNull(SqlDr("TemplateQuotationName")) Then _TemplateQuotationName = SqlDr("TemplateQuotationName")
                If Not IsDBNull(SqlDr("Description")) Then _TemplateQuotationDescription = SqlDr("Description")
                If Not IsDBNull(SqlDr("TotalAmount")) Then _TemplateQuotationTotalAmount = SqlDr("TotalAmount")
                If Not IsDBNull(SqlDr("TotalPartValue")) Then _TemplateQuotationTotalPartValue = SqlDr("TotalPartValue")
                If Not IsDBNull(SqlDr("TotalProcessValue")) Then _TemplateQuotationTotalProcessValue = SqlDr("TotalProcessValue")
                If Not IsDBNull(SqlDr("TotalCostPiece")) Then _TemplateQuotationTotalCostPiece = SqlDr("TotalCostPiece")
                If Not IsDBNull(SqlDr("TotalOtherValue")) Then _TemplateQuotationTotalOtherValue = SqlDr("TotalOtherValue")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveTemplateQuotationMaterial(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk", SqlDbType.BigInt).Value = _Pk_MsTemplateQuotation
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TemplateQuotationMaterial_Retrieve @Fk"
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
    Public Function RetrieveTemplateQuotationPurchasePart(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk", SqlDbType.BigInt).Value = _Pk_MsTemplateQuotation
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TemplateQuotationPurchasePart_Retrieve @Fk"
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
    Public Function RetrieveTemplateQuotationProcessCost(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk", SqlDbType.BigInt).Value = _Pk_MsTemplateQuotation
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TemplateQuotationProcessCost_Retrieve @Fk"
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
    Public Function RetrieveTemplateQuotationOther(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk", SqlDbType.BigInt).Value = _Pk_MsTemplateQuotation
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TemplateQuotationOther_Retrieve @Fk"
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
    Public Function RetrieveTemplateQuotationTooling(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk", SqlDbType.BigInt).Value = _Pk_MsTemplateQuotation
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TemplateQuotationTooling_Retrieve @Fk"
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
    Public Function CreateTemplateQuotation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@TemplateQuotationCode", SqlDbType.VarChar, 50).Value = _TemplateQuotationCode
            SqlCmd.Parameters.Add("@TemplateQuotationName", SqlDbType.VarChar, 50).Value = _TemplateQuotationName
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _TemplateQuotationDescription
            SqlCmd.Parameters.Add("@TotalAmount", SqlDbType.Decimal).Value = _TemplateQuotationTotalAmount
            SqlCmd.Parameters.Add("@TotalPartValue", SqlDbType.Decimal).Value = _TemplateQuotationTotalPartValue
            SqlCmd.Parameters.Add("@TotalProcessValue", SqlDbType.Decimal).Value = _TemplateQuotationTotalProcessValue
            SqlCmd.Parameters.Add("@TotalCostPiece", SqlDbType.Decimal).Value = _TemplateQuotationTotalCostPiece
            SqlCmd.Parameters.Add("@TotalOtherValue", SqlDbType.Decimal).Value = _TemplateQuotationTotalOtherValue
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByTemplateQuotation
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TemplateQuotation_Insert @TemplateQuotationCode,@TemplateQuotationName,@Description,@TotalAmount,@TotalPartValue,@TotalProcessValue,@TotalCostPiece,@TotalOtherValue,@PIC"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            SqlDr.Read()
            _Pk_MsTemplateQuotation = SqlDr("Result").ToString()
            SqlDr.Close()

            For i As Integer = 0 To _dtTemplateQuotationMaterial.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@TemplateQuotation", SqlDbType.BigInt).Value = _Pk_MsTemplateQuotation
                SqlCmd.Parameters.Add("@Material", SqlDbType.BigInt).Value = _dtTemplateQuotationMaterial.Rows(i).Item("Fk_MsMaterial").ToString
                SqlCmd.Parameters.Add("@Currency", SqlDbType.BigInt).Value = _dtTemplateQuotationMaterial.Rows(i).Item("Fk_MsCurrency").ToString
                SqlCmd.Parameters.Add("@Consumption", SqlDbType.Decimal).Value = _dtTemplateQuotationMaterial.Rows(i).Item("Consumption").ToString
                SqlCmd.Parameters.Add("@Cost", SqlDbType.Decimal).Value = _dtTemplateQuotationMaterial.Rows(i).Item("Cost").ToString
                SqlCmd.Parameters.Add("@Amount", SqlDbType.Decimal).Value = _dtTemplateQuotationMaterial.Rows(i).Item("Amount").ToString

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "TemplateQuotationMaterial_Insert @TemplateQuotation, @Material, @Currency, @Consumption, @Cost, @Amount"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            For i As Integer = 0 To _dtTemplateQuotationPurchasePart.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@TemplateQuotation", SqlDbType.BigInt).Value = _Pk_MsTemplateQuotation
                SqlCmd.Parameters.Add("@FkPurchasePart", SqlDbType.BigInt).Value = _dtTemplateQuotationPurchasePart.Rows(i).Item("Fk_MsPurchasePart").ToString
                SqlCmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = _dtTemplateQuotationPurchasePart.Rows(i).Item("Quantity").ToString
                SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _dtTemplateQuotationPurchasePart.Rows(i).Item("Fk_MsCurrency").ToString
                SqlCmd.Parameters.Add("@CostPiece", SqlDbType.Decimal).Value = _dtTemplateQuotationPurchasePart.Rows(i).Item("CostPiece").ToString
                SqlCmd.Parameters.Add("@PartValue", SqlDbType.Decimal).Value = _dtTemplateQuotationPurchasePart.Rows(i).Item("PartValue").ToString

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "TemplateQuotationPurchasePart_Insert @TemplateQuotation, @FkPurchasePart, @Quantity, @FkCurrency, @CostPiece, @PartValue"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            For i As Integer = 0 To _dtTemplateQuotationProcessCost.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@TemplateQuotation", SqlDbType.BigInt).Value = _Pk_MsTemplateQuotation
                SqlCmd.Parameters.Add("@Processes", SqlDbType.VarChar, 50).Value = _dtTemplateQuotationProcessCost.Rows(i).Item("Processes").ToString
                SqlCmd.Parameters.Add("@FkProcess", SqlDbType.BigInt).Value = _dtTemplateQuotationProcessCost.Rows(i).Item("Fk_MsProcess").ToString
                SqlCmd.Parameters.Add("@CTSec", SqlDbType.Int).Value = _dtTemplateQuotationProcessCost.Rows(i).Item("CTSec").ToString
                SqlCmd.Parameters.Add("@UomCTSec", SqlDbType.BigInt).Value = _dtTemplateQuotationProcessCost.Rows(i).Item("fk_UomCtSec").ToString
                SqlCmd.Parameters.Add("@Cavity", SqlDbType.Int).Value = _dtTemplateQuotationProcessCost.Rows(i).Item("Cavity").ToString
                SqlCmd.Parameters.Add("@PrepareHour", SqlDbType.Int).Value = _dtTemplateQuotationProcessCost.Rows(i).Item("PrepareHour").ToString
                SqlCmd.Parameters.Add("@ProcessesValue", SqlDbType.Decimal).Value = _dtTemplateQuotationProcessCost.Rows(i).Item("ProcessesValue").ToString

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "TemplateQuotationProcessCost_Insert @TemplateQuotation, @Processes, @FkProcess, @CTSec, @UomCTSec, @Cavity, @PrepareHour, @ProcessesValue"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            For i As Integer = 0 To _dtTemplateQuotationTooling.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@TemplateQuotation", SqlDbType.BigInt).Value = _Pk_MsTemplateQuotation
                SqlCmd.Parameters.Add("@FkTooling", SqlDbType.BigInt).Value = _dtTemplateQuotationTooling.Rows(i).Item("Fk_MsTooling").ToString
                SqlCmd.Parameters.Add("@ToolingValue", SqlDbType.Decimal).Value = _dtTemplateQuotationTooling.Rows(i).Item("ToolingValue").ToString
                SqlCmd.Parameters.Add("@Month", SqlDbType.Int).Value = _dtTemplateQuotationTooling.Rows(i).Item("Month").ToString
                SqlCmd.Parameters.Add("@Depreciation", SqlDbType.Decimal).Value = _dtTemplateQuotationTooling.Rows(i).Item("Depreciation").ToString
                SqlCmd.Parameters.Add("@CostPiece", SqlDbType.Decimal).Value = _dtTemplateQuotationTooling.Rows(i).Item("CostPiece").ToString

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "TemplateQuotationTooling_Insert @TemplateQuotation, @FkTooling, @ToolingValue, @Month, @Depreciation, @CostPiece"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            For i As Integer = 0 To _dtTemplateQuotationOther.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@TemplateQuotation", SqlDbType.BigInt).Value = _Pk_MsTemplateQuotation
                SqlCmd.Parameters.Add("@Others", SqlDbType.VarChar, 50).Value = _dtTemplateQuotationOther.Rows(i).Item("Others").ToString
                SqlCmd.Parameters.Add("@Cost", SqlDbType.Decimal).Value = _dtTemplateQuotationOther.Rows(i).Item("Cost").ToString
                SqlCmd.Parameters.Add("@Pieces", SqlDbType.Int).Value = _dtTemplateQuotationOther.Rows(i).Item("Pieces").ToString
                SqlCmd.Parameters.Add("@OtherValue", SqlDbType.Decimal).Value = _dtTemplateQuotationOther.Rows(i).Item("OtherValue").ToString

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "TemplateQuotationOther_Insert @TemplateQuotation, @Others, @Cost, @Pieces, @OtherValue"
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


    Public Function CreateTemplateQuotationSQ(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@TemplateQuotationCode", SqlDbType.VarChar, 50).Value = _TemplateQuotationCode
            SqlCmd.Parameters.Add("@TemplateQuotationName", SqlDbType.VarChar, 50).Value = _TemplateQuotationName
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _TemplateQuotationDescription
            SqlCmd.Parameters.Add("@TotalAmount", SqlDbType.Decimal).Value = _TemplateQuotationTotalAmount
            SqlCmd.Parameters.Add("@TotalPartValue", SqlDbType.Decimal).Value = _TemplateQuotationTotalPartValue
            SqlCmd.Parameters.Add("@TotalProcessValue", SqlDbType.Decimal).Value = _TemplateQuotationTotalProcessValue
            SqlCmd.Parameters.Add("@TotalCostPiece", SqlDbType.Decimal).Value = _TemplateQuotationTotalCostPiece
            SqlCmd.Parameters.Add("@TotalOtherValue", SqlDbType.Decimal).Value = _TemplateQuotationTotalOtherValue
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByTemplateQuotation
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TemplateQuotation_Insert @TemplateQuotationCode,@TemplateQuotationName,@Description,@TotalAmount,@TotalPartValue,@TotalProcessValue,@TotalCostPiece,@TotalOtherValue,@PIC"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            SqlDr.Read()
            _Pk_MsTemplateQuotation = SqlDr("Result").ToString()
            SqlDr.Close()

            For i As Integer = 0 To _dtTemplateQuotationMaterial.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtTemplateQuotationMaterial.Rows(i).Item("Fk_MsMaterial").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@TemplateQuotation", SqlDbType.BigInt).Value = _Pk_MsTemplateQuotation
                    SqlCmd.Parameters.Add("@Material", SqlDbType.BigInt).Value = _dtTemplateQuotationMaterial.Rows(i).Item("Fk_MsMaterial").ToString
                    SqlCmd.Parameters.Add("@Currency", SqlDbType.BigInt).Value = _dtTemplateQuotationMaterial.Rows(i).Item("Fk_MsCurrency").ToString
                    SqlCmd.Parameters.Add("@Consumption", SqlDbType.Decimal).Value = _dtTemplateQuotationMaterial.Rows(i).Item("QuantityMaterial").ToString
                    SqlCmd.Parameters.Add("@Cost", SqlDbType.Decimal).Value = _dtTemplateQuotationMaterial.Rows(i).Item("CostPiece").ToString
                    SqlCmd.Parameters.Add("@Amount", SqlDbType.Decimal).Value = _dtTemplateQuotationMaterial.Rows(i).Item("MaterialValue").ToString
                    SqlCmd.Parameters.Add("@FkSalesQuotation", SqlDbType.BigInt).Value = _FkSalesQuotation


                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "TemplateQuotationMaterialSQ_Insert @TemplateQuotation, @Material, @Currency, @Consumption, @Cost, @Amount,@FkSalesQuotation"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

            For i As Integer = 0 To _dtTemplateQuotationPurchasePart.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtTemplateQuotationPurchasePart.Rows(i).Item("Fk_MsPurchasePart").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@TemplateQuotation", SqlDbType.BigInt).Value = _Pk_MsTemplateQuotation
                    SqlCmd.Parameters.Add("@FkPurchasePart", SqlDbType.BigInt).Value = _dtTemplateQuotationPurchasePart.Rows(i).Item("Fk_MsPurchasePart").ToString
                    SqlCmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = _dtTemplateQuotationPurchasePart.Rows(i).Item("QuantityPart").ToString
                    SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _dtTemplateQuotationPurchasePart.Rows(i).Item("Fk_MsCurrency").ToString
                    SqlCmd.Parameters.Add("@CostPiece", SqlDbType.Decimal).Value = _dtTemplateQuotationPurchasePart.Rows(i).Item("CostPiece").ToString
                    SqlCmd.Parameters.Add("@PartValue", SqlDbType.Decimal).Value = _dtTemplateQuotationPurchasePart.Rows(i).Item("PartValue").ToString
                    SqlCmd.Parameters.Add("@FkSalesQuotation", SqlDbType.BigInt).Value = _FkSalesQuotation

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "TemplateQuotationPurchasePartSQ_Insert @TemplateQuotation, @FkPurchasePart, @Quantity, @FkCurrency, @CostPiece, @PartValue,@FkSalesQuotation"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If

            Next

            For i As Integer = 0 To _dtTemplateQuotationProcessCost.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtTemplateQuotationProcessCost.Rows(i).Item("Processes").ToString) Then

                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@TemplateQuotation", SqlDbType.BigInt).Value = _Pk_MsTemplateQuotation
                    SqlCmd.Parameters.Add("@Processes", SqlDbType.VarChar, 50).Value = _dtTemplateQuotationProcessCost.Rows(i).Item("Processes").ToString
                    SqlCmd.Parameters.Add("@FkProcess", SqlDbType.BigInt).Value = _dtTemplateQuotationProcessCost.Rows(i).Item("Fk_MsProcess").ToString
                    SqlCmd.Parameters.Add("@CTSec", SqlDbType.Decimal).Value = _dtTemplateQuotationProcessCost.Rows(i).Item("CTSec").ToString
                    'SqlCmd.Parameters.Add("@UomCTSec", SqlDbType.BigInt).Value = 20005 '_dtTemplateQuotationProcessCost.Rows(i).Item("fk_UomCtSec").ToString
                    SqlCmd.Parameters.Add("@Cavity", SqlDbType.Int).Value = _dtTemplateQuotationProcessCost.Rows(i).Item("Cavity").ToString
                    SqlCmd.Parameters.Add("@PrepareHour", SqlDbType.Decimal).Value = _dtTemplateQuotationProcessCost.Rows(i).Item("PrepareHour").ToString
                    SqlCmd.Parameters.Add("@ProcessesValue", SqlDbType.Decimal).Value = _dtTemplateQuotationProcessCost.Rows(i).Item("ProcessesValue").ToString
                    SqlCmd.Parameters.Add("@FkSalesQuotation", SqlDbType.BigInt).Value = _FkSalesQuotation

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "TemplateQuotationProcessCostSQ_Insert @TemplateQuotation, @Processes, @FkProcess, @CTSec, @Cavity, @PrepareHour, @ProcessesValue,@FkSalesQuotation"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If

            Next

            For i As Integer = 0 To _dtTemplateQuotationTooling.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtTemplateQuotationTooling.Rows(i).Item("Fk_MsTooling").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@TemplateQuotation", SqlDbType.BigInt).Value = _Pk_MsTemplateQuotation
                    SqlCmd.Parameters.Add("@FkTooling", SqlDbType.BigInt).Value = _dtTemplateQuotationTooling.Rows(i).Item("Fk_MsTooling").ToString
                    SqlCmd.Parameters.Add("@ToolingValue", SqlDbType.Decimal).Value = _dtTemplateQuotationTooling.Rows(i).Item("ToolingValue").ToString
                    SqlCmd.Parameters.Add("@Month", SqlDbType.Int).Value = _dtTemplateQuotationTooling.Rows(i).Item("MonthTooling").ToString
                    SqlCmd.Parameters.Add("@Depreciation", SqlDbType.Decimal).Value = _dtTemplateQuotationTooling.Rows(i).Item("Depreciation").ToString
                    SqlCmd.Parameters.Add("@CostPiece", SqlDbType.Decimal).Value = _dtTemplateQuotationTooling.Rows(i).Item("CostPiece").ToString
                    SqlCmd.Parameters.Add("@FkSalesQuotation", SqlDbType.BigInt).Value = _FkSalesQuotation

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "TemplateQuotationToolingSQ_Insert @TemplateQuotation, @FkTooling, @ToolingValue, @Month, @Depreciation, @CostPiece,@FkSalesQuotation"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If

            Next

            For i As Integer = 0 To _dtTemplateQuotationOther.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtTemplateQuotationOther.Rows(i).Item("Others").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@TemplateQuotation", SqlDbType.BigInt).Value = _Pk_MsTemplateQuotation
                    SqlCmd.Parameters.Add("@Others", SqlDbType.VarChar, 50).Value = _dtTemplateQuotationOther.Rows(i).Item("Others").ToString
                    SqlCmd.Parameters.Add("@Cost", SqlDbType.Decimal).Value = _dtTemplateQuotationOther.Rows(i).Item("Cost").ToString
                    SqlCmd.Parameters.Add("@Pieces", SqlDbType.Int).Value = _dtTemplateQuotationOther.Rows(i).Item("Pieces").ToString
                    SqlCmd.Parameters.Add("@OtherValue", SqlDbType.Decimal).Value = _dtTemplateQuotationOther.Rows(i).Item("OtherValue").ToString
                    SqlCmd.Parameters.Add("@FkSalesQuotation", SqlDbType.BigInt).Value = _FkSalesQuotation

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "TemplateQuotationOtherSQ_Insert @TemplateQuotation, @Others, @Cost, @Pieces, @OtherValue,@FkSalesQuotation"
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
    Public Function EditTemplateQuotation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PK", SqlDbType.BigInt).Value = _Pk_MsTemplateQuotation
            SqlCmd.Parameters.Add("@TemplateQuotationCode", SqlDbType.VarChar, 50).Value = _TemplateQuotationCode
            SqlCmd.Parameters.Add("@TemplateQuotationName", SqlDbType.VarChar, 50).Value = _TemplateQuotationName
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _TemplateQuotationDescription
            SqlCmd.Parameters.Add("@TotalAmount", SqlDbType.Decimal).Value = _TemplateQuotationTotalAmount
            SqlCmd.Parameters.Add("@TotalPartValue", SqlDbType.Decimal).Value = _TemplateQuotationTotalPartValue
            SqlCmd.Parameters.Add("@TotalProcessValue", SqlDbType.Decimal).Value = _TemplateQuotationTotalProcessValue
            SqlCmd.Parameters.Add("@TotalCostPiece", SqlDbType.Decimal).Value = _TemplateQuotationTotalCostPiece
            SqlCmd.Parameters.Add("@TotalOtherValue", SqlDbType.Decimal).Value = _TemplateQuotationTotalOtherValue
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByTemplateQuotation
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TemplateQuotation_Edit @PK, @TemplateQuotationCode, @TemplateQuotationName, @Description, @TotalAmount,@TotalPartValue,@TotalProcessValue,@TotalCostPiece,@TotalOtherValue, @PIC"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk_MsTemplateQuotation = SqlDr("Result")
            End While
            SqlDr.Close()

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsTemplateQuotation
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TemplateQuotationMaterial_Delete @Pk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtTemplateQuotationMaterial.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@TemplateQuotation", SqlDbType.BigInt).Value = _Pk_MsTemplateQuotation
                SqlCmd.Parameters.Add("@Material", SqlDbType.BigInt).Value = _dtTemplateQuotationMaterial.Rows(i).Item("Fk_MsMaterial").ToString
                SqlCmd.Parameters.Add("@Currency", SqlDbType.BigInt).Value = _dtTemplateQuotationMaterial.Rows(i).Item("Fk_MsCurrency").ToString
                SqlCmd.Parameters.Add("@Consumption", SqlDbType.Decimal).Value = _dtTemplateQuotationMaterial.Rows(i).Item("Consumption").ToString
                SqlCmd.Parameters.Add("@Cost", SqlDbType.Decimal).Value = _dtTemplateQuotationMaterial.Rows(i).Item("Cost").ToString
                SqlCmd.Parameters.Add("@Amount", SqlDbType.Decimal).Value = _dtTemplateQuotationMaterial.Rows(i).Item("Amount").ToString

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "TemplateQuotationMaterial_Insert @TemplateQuotation, @Material, @Currency, @Consumption, @Cost, @Amount"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsTemplateQuotation
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TemplateQuotationPurchasePart_Delete @Pk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtTemplateQuotationPurchasePart.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@TemplateQuotation", SqlDbType.BigInt).Value = _Pk_MsTemplateQuotation
                SqlCmd.Parameters.Add("@FkPurchasePart", SqlDbType.BigInt).Value = _dtTemplateQuotationPurchasePart.Rows(i).Item("Fk_MsPurchasePart").ToString
                SqlCmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = _dtTemplateQuotationPurchasePart.Rows(i).Item("Quantity").ToString
                SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _dtTemplateQuotationPurchasePart.Rows(i).Item("Fk_MsCurrency").ToString
                SqlCmd.Parameters.Add("@CostPiece", SqlDbType.Decimal).Value = _dtTemplateQuotationPurchasePart.Rows(i).Item("CostPiece").ToString
                SqlCmd.Parameters.Add("@PartValue", SqlDbType.Decimal).Value = _dtTemplateQuotationPurchasePart.Rows(i).Item("PartValue").ToString

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "TemplateQuotationPurchasePart_Insert @TemplateQuotation, @FkPurchasePart, @Quantity, @FkCurrency, @CostPiece, @PartValue"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsTemplateQuotation
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TemplateQuotationProcessCost_Delete @Pk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtTemplateQuotationProcessCost.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@TemplateQuotation", SqlDbType.BigInt).Value = _Pk_MsTemplateQuotation
                SqlCmd.Parameters.Add("@Processes", SqlDbType.VarChar, 50).Value = _dtTemplateQuotationProcessCost.Rows(i).Item("Processes").ToString
                SqlCmd.Parameters.Add("@FkProcess", SqlDbType.BigInt).Value = _dtTemplateQuotationProcessCost.Rows(i).Item("Fk_MsProcess").ToString
                SqlCmd.Parameters.Add("@CTSec", SqlDbType.Int).Value = CType(_dtTemplateQuotationProcessCost.Rows(i).Item("CTSec").ToString, Integer)
                SqlCmd.Parameters.Add("@UomCTSec", SqlDbType.BigInt).Value = _dtTemplateQuotationProcessCost.Rows(i).Item("Fk_UomCTSec").ToString
                SqlCmd.Parameters.Add("@Cavity", SqlDbType.Int).Value = _dtTemplateQuotationProcessCost.Rows(i).Item("Cavity").ToString
                SqlCmd.Parameters.Add("@PrepareHour", SqlDbType.Int).Value = CType(_dtTemplateQuotationProcessCost.Rows(i).Item("PrepareHour").ToString, Integer)
                SqlCmd.Parameters.Add("@ProcessesValue", SqlDbType.Decimal).Value = _dtTemplateQuotationProcessCost.Rows(i).Item("ProcessesValue").ToString

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "TemplateQuotationProcessCost_Insert @TemplateQuotation, @Processes, @FkProcess, @CTSec,@UomCTSec, @Cavity, @PrepareHour, @ProcessesValue"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsTemplateQuotation
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TemplateQuotationTooling_Delete @Pk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtTemplateQuotationTooling.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@TemplateQuotation", SqlDbType.BigInt).Value = _Pk_MsTemplateQuotation
                SqlCmd.Parameters.Add("@FkTooling", SqlDbType.BigInt).Value = _dtTemplateQuotationTooling.Rows(i).Item("Fk_MsTooling").ToString
                SqlCmd.Parameters.Add("@ToolingValue", SqlDbType.Decimal).Value = _dtTemplateQuotationTooling.Rows(i).Item("ToolingValue").ToString
                SqlCmd.Parameters.Add("@Month", SqlDbType.Int).Value = _dtTemplateQuotationTooling.Rows(i).Item("Month").ToString
                SqlCmd.Parameters.Add("@Depreciation", SqlDbType.Decimal).Value = _dtTemplateQuotationTooling.Rows(i).Item("Depreciation").ToString
                SqlCmd.Parameters.Add("@CostPiece", SqlDbType.Decimal).Value = _dtTemplateQuotationTooling.Rows(i).Item("CostPiece").ToString

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "TemplateQuotationTooling_Insert @TemplateQuotation, @FkTooling, @ToolingValue, @Month, @Depreciation, @CostPiece"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsTemplateQuotation
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TemplateQuotationOther_Delete @Pk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtTemplateQuotationOther.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@TemplateQuotation", SqlDbType.BigInt).Value = _Pk_MsTemplateQuotation
                SqlCmd.Parameters.Add("@Others", SqlDbType.VarChar, 50).Value = _dtTemplateQuotationOther.Rows(i).Item("Others").ToString
                SqlCmd.Parameters.Add("@Cost", SqlDbType.Decimal).Value = _dtTemplateQuotationOther.Rows(i).Item("Cost").ToString
                SqlCmd.Parameters.Add("@Pieces", SqlDbType.Int).Value = _dtTemplateQuotationOther.Rows(i).Item("Pieces").ToString
                SqlCmd.Parameters.Add("@OtherValue", SqlDbType.Decimal).Value = _dtTemplateQuotationOther.Rows(i).Item("OtherValue").ToString

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "TemplateQuotationOther_Insert @TemplateQuotation, @Others, @Cost, @Pieces, @OtherValue"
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
    Public Function RemoveTemplateQuotation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsTemplateQuotation
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByTemplateQuotation
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TemplateQuotation_Delete @Pk, @PIC"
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
