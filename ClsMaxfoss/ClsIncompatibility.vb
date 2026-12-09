Imports System.Data.SqlClient
Imports System.Configuration
Public Class ClsIncompatibility
    Dim _IBSConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString()
    Dim _PkIncompatibility As Int64
    Dim _SearchTermIncompatibility As String
    Dim _CurrentPageIncompatibility As Integer
    Dim _ResultIncompatibility As Integer
    Dim _OrderTermIncompatibility As String
    Dim _strSearch1Incompatibility As String
    Dim _strSearch2Incompatibility As String
    Dim _DateIncompatibility As DateTime
    Dim _CodeIncompatibility As String
    Dim _PICByIncompatibility As Int64
    Dim _PICDateIncompatibility As DateTime
    Dim _SearchCountIncompatibility As Integer
    Dim _DescriptionIncompatibility As String
    Dim _DepartmentIncompatibility As Int64
    Dim _DepartmentIncom As String
    Dim _PageIncompatibility As String
    Dim _DepartmentToIncompatibility As Int64
    Dim _DepartmentToIncom As String
    Dim _DescIncompatibility As String
    Dim _Root As String
    Dim _Corective As String
    Dim _TypeIncompatibility As String
    Dim _Status As Boolean
    Dim _DateRoot As DateTime
    Dim _DateAction As DateTime
    Public Property SearchTermIncom() As String
        Get
            SearchTermIncom = _SearchTermIncompatibility
        End Get
        Set(ByVal value As String)
            _SearchTermIncompatibility = value
        End Set
    End Property

    Public Property CurrentPageIncom() As Integer
        Get
            CurrentPageIncom = _CurrentPageIncompatibility
        End Get
        Set(ByVal value As Integer)
            _CurrentPageIncompatibility = value
        End Set
    End Property

    Public ReadOnly Property ResultIncom() As Integer
        Get
            ResultIncom = _ResultIncompatibility
        End Get
    End Property

    Public Property OrderTermIncom() As String
        Get
            OrderTermIncom = _OrderTermIncompatibility
        End Get
        Set(ByVal value As String)
            _OrderTermIncompatibility = value
        End Set
    End Property
    Public Property strSearch1Income() As String
        Get
            strSearch1Income = _strSearch1Incompatibility
        End Get
        Set(ByVal value As String)
            _strSearch1Incompatibility = value
        End Set
    End Property

    Public Property strSearch2Incom() As String
        Get
            strSearch2Incom = _strSearch2Incompatibility
        End Get
        Set(ByVal value As String)
            _strSearch2Incompatibility = value
        End Set
    End Property
    Public Property PICByIncom() As Int64
        Get
            PICByIncom = _PICByIncompatibility
        End Get
        Set(ByVal value As Int64)
            _PICByIncompatibility = value
        End Set
    End Property
    Public Property PICDateIncom() As DateTime
        Get
            PICDateIncom = _PICDateIncompatibility
        End Get
        Set(ByVal value As DateTime)
            _PICDateIncompatibility = value
        End Set
    End Property
    Public Property DescriptionIncom() As String
        Get
            DescriptionIncom = _DescriptionIncompatibility
        End Get
        Set(ByVal value As String)
            _DescriptionIncompatibility = value
        End Set
    End Property
    Public Property PageIncom() As String
        Get
            PageIncom = _PageIncompatibility
        End Get
        Set(ByVal value As String)
            _PageIncompatibility = value
        End Set
    End Property
    Public Property CodeIncom() As String
        Get
            CodeIncom = _CodeIncompatibility
        End Get
        Set(ByVal value As String)
            _CodeIncompatibility = value
        End Set
    End Property
    Public Property DateIncom() As DateTime
        Get
            DateIncom = _DateIncompatibility
        End Get
        Set(ByVal value As DateTime)
            _DateIncompatibility = value
        End Set
    End Property
    Public Property DepartmentIncom() As Int64
        Get
            DepartmentIncom = _DepartmentIncompatibility
        End Get
        Set(ByVal value As Int64)
            _DepartmentIncompatibility = value
        End Set
    End Property
    Public Property DepartmentIncompa() As String
        Get
            DepartmentIncompa = _DepartmentIncom
        End Get
        Set(ByVal value As String)
            _DepartmentIncom = value
        End Set
    End Property
    Public Property TypeIncom() As String
        Get
            TypeIncom = _TypeIncompatibility
        End Get
        Set(ByVal value As String)
            _TypeIncompatibility = value
        End Set
    End Property
    Public Property PkIncom() As Int64
        Get
            PkIncom = _PkIncompatibility
        End Get
        Set(ByVal value As Int64)
            _PkIncompatibility = value
        End Set
    End Property
    Public Property DepartmentToIncom() As Int64
        Get
            DepartmentToIncom = _DepartmentToIncompatibility
        End Get
        Set(ByVal value As Int64)
            _DepartmentToIncompatibility = value
        End Set
    End Property
    Public Property DepartmentToIncompa() As String
        Get
            DepartmentToIncompa = _DepartmentToIncom
        End Get
        Set(ByVal value As String)
            _DepartmentToIncom = value
        End Set
    End Property
    Public Property DescCon() As String
        Get
            DescCon = _DescIncompatibility
        End Get
        Set(ByVal value As String)
            _DescIncompatibility = value
        End Set
    End Property
    Public Property RootIncom() As String
        Get
            RootIncom = _Root
        End Get
        Set(ByVal value As String)
            _Root = value
        End Set
    End Property
    Public Property CorectiveIncom() As String
        Get
            CorectiveIncom = _Corective
        End Get
        Set(ByVal value As String)
            _Corective = value
        End Set
    End Property
    Public Property Status() As Boolean
        Get
            Status = _Status
        End Get
        Set(ByVal value As Boolean)
            _Status = value
        End Set
    End Property
    Public Property DateRoot() As DateTime
        Get
            DateRoot = _DateRoot
        End Get
        Set(ByVal value As DateTime)
            _DateRoot = value
        End Set
    End Property
    Public Property DateAction() As DateTime
        Get
            DateAction = _DateAction
        End Get
        Set(ByVal value As DateTime)
            _DateAction = value
        End Set
    End Property
#Region "retrieve"
    Public Function RetrieveIncom(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            If _CodeIncompatibility <> Nothing Then
                SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 10).Value = _CodeIncompatibility
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "Incompatibility_SearchByCode @Code"
            Else
                SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermIncompatibility
                SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageIncompatibility
                SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermIncompatibility
                SqlCmd.CommandType = CommandType.Text

                SqlCmd.CommandText = "Incompatibility_RetrieveAll  @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveIncomSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 10).Value = _strSearch1Incompatibility
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _strSearch2Incompatibility
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermIncompatibility
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageIncompatibility
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermIncompatibility
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Incompatibility_RetrieveBySearch @Code,@Date,@SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function CheckIncom(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 20).Value = _CodeIncompatibility
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Incompatibility_Check @Code"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_Incompatibility")) Then _ResultIncompatibility = SqlDr("Pk_Incompatibility")
                _PkIncompatibility = ("Pk_Incompatibility")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveIncoms(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkIncompatibility
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Incompatibility_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("Code_Incompatibility")) Then _CodeIncompatibility = dr("Code_Incompatibility")
                If Not IsDBNull(dr("Date_Incompatibility")) Then _DateIncompatibility = dr("Date_Incompatibility")
                If Not IsDBNull(dr("Fk_DepartmentTo")) Then _DepartmentToIncompatibility = dr("Fk_DepartmentTo")
                If Not IsDBNull(dr("DepartmentTo")) Then _DepartmentIncom = dr("DepartmentTo")
                If Not IsDBNull(dr("Fk_DepartmentFrom")) Then _DepartmentIncompatibility = dr("Fk_DepartmentFrom")
                If Not IsDBNull(dr("DepartmentFrom")) Then _DepartmentToIncom = dr("DepartmentFrom")
                If Not IsDBNull(dr("DescriptionConfirmitty")) Then _DescIncompatibility = dr("DescriptionConfirmitty")
                If Not IsDBNull(dr("RootCause")) Then _Root = dr("RootCause")
                If Not IsDBNull(dr("CorectiveAction")) Then _Corective = dr("CorectiveAction")
                If Not IsDBNull(dr("Status_NCR")) Then _Status = dr("Status_NCR")
                If Not IsDBNull(dr("DateRoot")) Then _DateRoot = dr("DateRoot")
                If Not IsDBNull(dr("DateAction")) Then _DateAction = dr("DateAction")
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
#Region "audit trial"
    Public Function CreateAccessTrailIncom(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByIncompatibility
            SqlCmd.Parameters.Add("@PICDate ", SqlDbType.DateTime).Value = _PICDateIncompatibility
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageIncompatibility
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionIncompatibility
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
    Public Function CreateActionTrailIncom(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageIncompatibility
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeIncompatibility
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByIncompatibility
            SqlCmd.Parameters.Add("@PICDate ", SqlDbType.DateTime).Value = _PICDateIncompatibility
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionIncompatibility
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
#Region "insert"
    Public Function CreateIncom(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 20).Value = _CodeIncompatibility
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _DateIncompatibility
            SqlCmd.Parameters.Add("@DepartmentFrom", SqlDbType.BigInt).Value = _DepartmentIncompatibility
            SqlCmd.Parameters.Add("@DepartmentTo", SqlDbType.BigInt).Value = _DepartmentToIncompatibility
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 100).Value = _DescIncompatibility
            'SqlCmd.Parameters.Add("@Root", SqlDbType.VarChar, 50).Value = _Root
            'SqlCmd.Parameters.Add("@Corrective", SqlDbType.VarChar, 255).Value = _Corective
            'SqlCmd.Parameters.Add("@DateRoot", SqlDbType.DateTime).Value = _DateRoot
            'SqlCmd.Parameters.Add("@DateCorrective", SqlDbType.DateTime).Value = _DateAction
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByIncompatibility
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Incompatibility_Insert @Code,@Date, @DepartmentFrom,@DepartmentTo,@Description,@PIC"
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
#Region "delete"
    Public Function RemoveIncom(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkIncompatibility
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByIncompatibility

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Incompatibility_Delete @Pk, @PIC" ', @PICBranch, @PICPosition"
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
#Region "update"
    Public Function EditIncom(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkIncompatibility
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 10).Value = _CodeIncompatibility
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _DateIncompatibility
            SqlCmd.Parameters.Add("@DepartmentFrom", SqlDbType.BigInt).Value = _DepartmentIncompatibility
            SqlCmd.Parameters.Add("@DepartmentTo", SqlDbType.BigInt).Value = _DepartmentToIncompatibility
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 100).Value = _DescIncompatibility
            'SqlCmd.Parameters.Add("@Root", SqlDbType.VarChar, 50).Value = _Root
            'SqlCmd.Parameters.Add("@Corrective", SqlDbType.VarChar, 255).Value = _Corective
            SqlCmd.Parameters.Add("@Status", SqlDbType.Bit).Value = _Status
            'SqlCmd.Parameters.Add("@DateRoot", SqlDbType.DateTime).Value = _DateRoot
            'SqlCmd.Parameters.Add("@DateCorrective", SqlDbType.DateTime).Value = _DateAction
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByIncompatibility
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Incompatibility_Edit @Pk,@Code,@Date,@DepartmentFrom,@DepartmentTo,@Description,@Status,@PIC"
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
    Public Function DoneIncom(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkIncompatibility
            'SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 10).Value = _CodeIncompatibility
            'SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _DateIncompatibility
            'SqlCmd.Parameters.Add("@Customer", SqlDbType.BigInt).Value = _DepartmentIncompatibility
            'SqlCmd.Parameters.Add("@NameGoods", SqlDbType.BigInt).Value = _DepartmentToIncompatibility
            'SqlCmd.Parameters.Add("@NoGoods", SqlDbType.VarChar, 100).Value = _DescIncompatibility
            SqlCmd.Parameters.Add("@Spec", SqlDbType.VarChar, 100).Value = _Root
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _Corective
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByIncompatibility
            SqlCmd.Parameters.Add("@Status", SqlDbType.Bit).Value = _Status
            SqlCmd.Parameters.Add("@DateRoot", SqlDbType.DateTime).Value = _DateRoot
            SqlCmd.Parameters.Add("@DateCorrective", SqlDbType.DateTime).Value = _DateAction
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Incompatibility_Done @Pk,@Spec,@Description,@PIC,@Status,@DateRoot,@DateCorrective"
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
