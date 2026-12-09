Imports System.Data.SqlClient
Imports System.Configuration
Public Class clsReminder
    Dim _IBSConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString()

    'Document Reminder
    Dim _Pk_InventoryDocumentHeader As Int64
    Dim _DocumentCode As String
    Dim _DocumentActualDate As DateTime
    Dim _DocumentName As String
    Dim _DocumentType As String
    Dim _Fk_Reminder_To_Id As Int64
    Dim _DocumentReminderToName As String
    Dim _Fk_MsDepartment As Int64
    Dim _DepartmentName As String
    Dim _DocumentDueDate As DateTime
    Dim _ReminderBefore As Integer
    Dim _RemarksDocument As String
    Dim _dtDocument As DataTable
    Dim _DocumentCodeDetail As String
    Dim _FileName As String
    Dim _ContentType As String
    Dim _IsiFile As String
    Dim _ReminderDone As Boolean
    Dim _ReminderDoneDetail As String
    Dim _PICByDocumentReminder As Int64
    Dim _PICDateDocumentReminder As DateTime
    Dim _PageDocumentReminder As String
    Dim _TypeDocumentReminder As String
    Dim _DescriptionDocumentReminder As String
    Dim _SearchTermDocumentReminder As String
    Dim _CurrentPageDocumentReminder As Integer
    Dim _ResultDocumentReminder As String
    Dim _OrderTermDocumentReminder As String
    Dim _strSearch1DocumentReminder As String
    Dim _strSearch2DocumentReminder As String
    Dim _strSearch3DocumentReminder As String
    Dim _strSearch4DocumentReminder As String
    Dim _strSearch5DocumentReminder As String
    Dim _strSearch6DocumentReminder As String
    Dim _strSearch7DocumentReminder As String
    Dim _strSearch8DocumentReminder As String


#Region "Property"
    Public Property Pk_InventoryDocumentHeader As Int64
        Get
            Pk_InventoryDocumentHeader = _Pk_InventoryDocumentHeader
        End Get
        Set(ByVal value As Int64)
            _Pk_InventoryDocumentHeader = value
        End Set
    End Property
    Public Property DocumentCode As String
        Get
            DocumentCode = _DocumentCode
        End Get
        Set(ByVal value As String)
            _DocumentCode = value
        End Set
    End Property
    Public Property DocumentActualDate As DateTime
        Get
            DocumentActualDate = _DocumentActualDate
        End Get
        Set(ByVal value As DateTime)
            _DocumentActualDate = value
        End Set
    End Property
    Public Property DocumentName As String
        Get
            DocumentName = _DocumentName
        End Get
        Set(ByVal value As String)
            _DocumentName = value
        End Set
    End Property
    Public Property DocumentType As String
        Get
            DocumentType = _DocumentType
        End Get
        Set(ByVal value As String)
            _DocumentType = value
        End Set
    End Property
    Public Property DocumentReminderToName As String
        Get
            DocumentReminderToName = _DocumentReminderToName
        End Get
        Set(ByVal value As String)
            _DocumentReminderToName = value
        End Set
    End Property
    Public Property Fk_Reminder_To_Id As Int64
        Get
            Fk_Reminder_To_Id = _Fk_Reminder_To_Id
        End Get
        Set(ByVal value As Int64)
            _Fk_Reminder_To_Id = value
        End Set
    End Property
    Public Property DepartmentName As String
        Get
            DepartmentName = _DepartmentName
        End Get
        Set(ByVal value As String)
            _DepartmentName = value
        End Set
    End Property
    Public Property Fk_MsDepartment As Int64
        Get
            Fk_MsDepartment = _Fk_MsDepartment
        End Get
        Set(ByVal value As Int64)
            _Fk_MsDepartment = value
        End Set
    End Property
    Public Property DocumentDueDate As DateTime
        Get
            DocumentDueDate = _DocumentDueDate
        End Get
        Set(ByVal value As DateTime)
            _DocumentDueDate = value
        End Set
    End Property
    Public Property ReminderBefore As Integer
        Get
            ReminderBefore = _ReminderBefore
        End Get
        Set(ByVal value As Integer)
            _ReminderBefore = value
        End Set
    End Property
    Public Property RemarksDocument As String
        Get
            RemarksDocument = _RemarksDocument
        End Get
        Set(ByVal value As String)
            _RemarksDocument = value
        End Set
    End Property
    Public Property dtDocument As DataTable
        Get
            dtDocument = _dtDocument
        End Get
        Set(ByVal value As DataTable)
            _dtDocument = value
        End Set
    End Property
    Public Property DocumentCodeDetail As String
        Get
            DocumentCodeDetail = _DocumentCodeDetail
        End Get
        Set(ByVal value As String)
            _DocumentCodeDetail = value
        End Set
    End Property
    Public Property FileName As String
        Get
            FileName = _FileName
        End Get
        Set(ByVal value As String)
            _FileName = value
        End Set
    End Property
    Public Property ContentType As String
        Get
            ContentType = _ContentType
        End Get
        Set(ByVal value As String)
            _ContentType = value
        End Set
    End Property
    Public Property IsiFile As String
        Get
            IsiFile = _IsiFile
        End Get
        Set(ByVal value As String)
            _IsiFile = value
        End Set
    End Property
    Public Property PICByDocumentReminder As Int64
        Get
            PICByDocumentReminder = _PICByDocumentReminder
        End Get
        Set(ByVal value As Int64)
            _PICByDocumentReminder = value
        End Set
    End Property
    Public Property PICDateDocumentReminder As DateTime
        Get
            PICDateDocumentReminder = _PICDateDocumentReminder
        End Get
        Set(ByVal value As DateTime)
            _PICDateDocumentReminder = value
        End Set
    End Property
    Public Property DescriptionDocumentReminder As String
        Get
            DescriptionDocumentReminder = _DescriptionDocumentReminder
        End Get
        Set(ByVal value As String)
            _DescriptionDocumentReminder = value
        End Set
    End Property
    Public Property strSearch1DocumentReminder() As String
        Get
            strSearch1DocumentReminder = _strSearch1DocumentReminder
        End Get
        Set(ByVal value As String)
            _strSearch1DocumentReminder = value
        End Set
    End Property

    Public Property TypeDocumentReminder As String
        Get
            TypeDocumentReminder = _TypeDocumentReminder
        End Get
        Set(ByVal value As String)
            _TypeDocumentReminder = value
        End Set
    End Property
    Public Property PageDocumentReminder As String
        Get
            PageDocumentReminder = _PageDocumentReminder
        End Get
        Set(ByVal value As String)
            _PageDocumentReminder = value
        End Set
    End Property

    Public Property strSearch2DocumentReminder() As String
        Get
            strSearch2DocumentReminder = _strSearch2DocumentReminder
        End Get
        Set(ByVal value As String)
            _strSearch2DocumentReminder = value
        End Set
    End Property
    Public Property strSearch3DocumentReminder() As String
        Get
            strSearch3DocumentReminder = _strSearch3DocumentReminder
        End Get
        Set(ByVal value As String)
            _strSearch3DocumentReminder = value
        End Set
    End Property
    Public Property strSearch4DocumentReminder() As String
        Get
            strSearch4DocumentReminder = _strSearch4DocumentReminder
        End Get
        Set(ByVal value As String)
            _strSearch4DocumentReminder = value
        End Set
    End Property
    Public Property strSearch5DocumentReminder() As String
        Get
            strSearch5DocumentReminder = _strSearch5DocumentReminder
        End Get
        Set(ByVal value As String)
            _strSearch5DocumentReminder = value
        End Set
    End Property
    Public Property strSearch6DocumentReminder() As String
        Get
            strSearch6DocumentReminder = _strSearch6DocumentReminder
        End Get
        Set(ByVal value As String)
            _strSearch6DocumentReminder = value
        End Set
    End Property
    Public Property strSearch7DocumentReminder() As String
        Get
            strSearch7DocumentReminder = _strSearch7DocumentReminder
        End Get
        Set(ByVal value As String)
            _strSearch7DocumentReminder = value
        End Set
    End Property
    Public Property strSearch8DocumentReminder() As String
        Get
            strSearch8DocumentReminder = _strSearch8DocumentReminder
        End Get
        Set(ByVal value As String)
            _strSearch8DocumentReminder = value
        End Set
    End Property

    Public Property SearchTermDocumentReminder() As String
        Get
            SearchTermDocumentReminder = _SearchTermDocumentReminder
        End Get
        Set(ByVal value As String)
            _SearchTermDocumentReminder = value
        End Set
    End Property

    Public Property CurrentPageDocumentReminder() As Integer
        Get
            CurrentPageDocumentReminder = _CurrentPageDocumentReminder
        End Get
        Set(ByVal value As Integer)
            _CurrentPageDocumentReminder = value
        End Set
    End Property

    Public ReadOnly Property ResultDocumentReminder() As String
        Get
            ResultDocumentReminder = _ResultDocumentReminder
        End Get
    End Property
    Public Property OrderTermDocumentReminder() As String
        Get
            OrderTermDocumentReminder = _OrderTermDocumentReminder
        End Get
        Set(ByVal value As String)
            _OrderTermDocumentReminder = value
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
#End Region

#Region "Retrieve"
    Public Function RetrieveDocumentReminderSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@DocumentCode", SqlDbType.VarChar, 20).Value = _strSearch1DocumentReminder
            SqlCmd.Parameters.Add("@DocumentName", SqlDbType.VarChar, 50).Value = _strSearch2DocumentReminder
            SqlCmd.Parameters.Add("@DocumentStartDueDate", SqlDbType.VarChar, 50).Value = _strSearch3DocumentReminder
            SqlCmd.Parameters.Add("@DocumentEndDueDate", SqlDbType.VarChar, 50).Value = _strSearch4DocumentReminder
            SqlCmd.Parameters.Add("@DocumentStartDate", SqlDbType.VarChar, 20).Value = _strSearch5DocumentReminder
            SqlCmd.Parameters.Add("@DocumentEndDate", SqlDbType.VarChar, 50).Value = _strSearch6DocumentReminder
            SqlCmd.Parameters.Add("@DocumentReminderTo", SqlDbType.VarChar, 50).Value = _strSearch7DocumentReminder
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermDocumentReminder
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageDocumentReminder
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermDocumentReminder
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "DocumentReminderHeader_RetrieveBySearch @DocumentCode,@DocumentName,@DocumentStartDueDate,@DocumentEndDueDate,@DocumentStartDate,@DocumentEndDate,@DocumentReminderTo, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveDocumentReminder(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermDocumentReminder
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageDocumentReminder
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermDocumentReminder
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DocumentReminderHeader_RetrieveAll  @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveDocumentReminderByPk(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_InventoryDocumentHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DocumentReminderHeader_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("DocumentCode")) Then _DocumentCode = dr("DocumentCode")
                If Not IsDBNull(dr("DocumentActualDate")) Then _DocumentActualDate = dr("DocumentActualDate")
                If Not IsDBNull(dr("DocumentName")) Then _DocumentName = dr("DocumentName")
                If Not IsDBNull(dr("DocumentType")) Then _DocumentType = dr("DocumentType")
                If Not IsDBNull(dr("Fk_ReminderTo_Id")) Then _Fk_Reminder_To_Id = dr("Fk_ReminderTo_Id")
                If Not IsDBNull(dr("EmployeeName")) Then _DocumentReminderToName = dr("EmployeeName")
                If Not IsDBNull(dr("DocumentDueDate")) Then _DocumentDueDate = dr("DocumentDueDate")
                If Not IsDBNull(dr("ReminderBefore")) Then _ReminderBefore = dr("ReminderBefore")
                If Not IsDBNull(dr("Remarks")) Then _RemarksDocument = dr("Remarks")

            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveDocumentReminderDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk", SqlDbType.BigInt).Value = _Pk_InventoryDocumentHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DocumentReminderDetail_RetrievebyPk @Fk"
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

#Region "Audit Trail"
    Public Function CreateAccessTrailDocumentReminder(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByDocumentReminder
            SqlCmd.Parameters.Add("@PICDate ", SqlDbType.DateTime).Value = _PICDateDocumentReminder
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageDocumentReminder
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionDocumentReminder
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
    Public Function CreateActionTrailDocumentReminder(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageDocumentReminder
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeDocumentReminder
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByDocumentReminder
            SqlCmd.Parameters.Add("@PICDate ", SqlDbType.DateTime).Value = _PICDateDocumentReminder
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionDocumentReminder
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

#Region "Insert"
    Public Function CreateDocumentReminder(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim Sqldr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@DocumentCode", SqlDbType.VarChar, 20).Value = _DocumentCode
            SqlCmd.Parameters.Add("@DocumentActualDate", SqlDbType.DateTime).Value = _DocumentActualDate
            SqlCmd.Parameters.Add("@DocumentName", SqlDbType.VarChar, 50).Value = _DocumentName
            SqlCmd.Parameters.Add("@DocumentType", SqlDbType.VarChar, 50).Value = _DocumentType
            SqlCmd.Parameters.Add("@FkReminderToId", SqlDbType.BigInt).Value = _Fk_Reminder_To_Id
            SqlCmd.Parameters.Add("@Department", SqlDbType.BigInt).Value = _Fk_MsDepartment
            SqlCmd.Parameters.Add("@DocumentDueDate", SqlDbType.DateTime).Value = _DocumentDueDate
            SqlCmd.Parameters.Add("@ReminderBefore", SqlDbType.Int).Value = _ReminderBefore
            SqlCmd.Parameters.Add("@Remarks", SqlDbType.VarChar, 255).Value = RemarksDocument
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByDocumentReminder
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DocumentReminderHeader_Insert @DocumentCode,@DocumentActualDate,@DocumentName,@DocumentType,@FkReminderToId,@Department,@DocumentDueDate,@ReminderBefore,@Remarks,@PIC" ', @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            Sqldr = SqlCmd.ExecuteReader()

            While Sqldr.Read
                If Not IsDBNull(Sqldr("Result")) Then _Pk_InventoryDocumentHeader = Sqldr("Result")

            End While
            Sqldr.Close()

            'For i As Integer = 0 To _dtDocument.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@DocumentReminderHeader", SqlDbType.BigInt).Value = _Pk_InventoryDocumentHeader
                'SqlCmd.Parameters.Add("@DocumentCode", SqlDbType.VarChar, 20).Value = _dtDocument.Rows(i).Item("DocumentCode").ToString()
                'SqlCmd.Parameters.Add("@FileName", SqlDbType.VarChar, 50).Value = _dtDocument.Rows(i).Item("FileName").ToString()
                'SqlCmd.Parameters.Add("@IsiFile", SqlDbType.Binary).Value = _dtDocument.Rows(i).Item("IsiFile")
                'SqlCmd.Parameters.Add("@FileSize", SqlDbType.Int).Value = _dtDocument.Rows(i).Item("FileSize")
                SqlCmd.CommandType = CommandType.Text
                'SqlCmd.CommandText = "DocumentReminderDetail_Insert @DocumentReminderHeader,@DocumentCode,@FileName,@IsiFile,@FileSize"
                SqlCmd.CommandText = "DocumentReminder_UpdateDetailFK @DocumentReminderHeader"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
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
#End Region

#Region "Edit"
    Public Function EditDocumentReminder(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsdata As New DataSet
        Dim Dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@pk", SqlDbType.BigInt).Value = _Pk_InventoryDocumentHeader
            SqlCmd.Parameters.Add("@DocumentActualDate", SqlDbType.DateTime).Value = _DocumentActualDate
            SqlCmd.Parameters.Add("@DocumentName", SqlDbType.VarChar, 50).Value = _DocumentName
            SqlCmd.Parameters.Add("@DocumentType", SqlDbType.VarChar, 50).Value = _DocumentType
            SqlCmd.Parameters.Add("@FkReminderToId", SqlDbType.BigInt).Value = _Fk_Reminder_To_Id
            SqlCmd.Parameters.Add("@Department", SqlDbType.BigInt).Value = _Fk_MsDepartment
            SqlCmd.Parameters.Add("@DocumentDueDate", SqlDbType.DateTime).Value = _DocumentDueDate
            SqlCmd.Parameters.Add("@ReminderBefore", SqlDbType.Int).Value = _ReminderBefore
            SqlCmd.Parameters.Add("@Remarks", SqlDbType.VarChar, 255).Value = RemarksDocument
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByDocumentReminder

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DocumentReminderHeader_Edit @pk,@DocumentActualDate,@DocumentName,@DocumentType,@FkReminderToId,@Department,@DocumentDueDate,@ReminderBefore,@Remarks,@PIC"
            SqlCmd.Connection = SqlConn
            Dr = SqlCmd.ExecuteReader

            While Dr.Read
                If Not IsDBNull(Dr("Result")) Then _Pk_InventoryDocumentHeader = Dr("Result")
            End While

            Dr.Close()

            'SqlCmd.Parameters.Clear()
            'SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_InventoryDocumentHeader
            'SqlCmd.CommandType = CommandType.Text
            'SqlCmd.CommandText = "DocumentReminderDetail_Delete @Pk"
            'SqlCmd.Connection = SqlConn
            'SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtDocument.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@DocumentReminderHeader", SqlDbType.BigInt).Value = _Pk_InventoryDocumentHeader
                'SqlCmd.Parameters.Add("@DocumentCode", SqlDbType.VarChar, 20).Value = _dtDocument.Rows(i).Item("DocumentCode").ToString()
                'SqlCmd.Parameters.Add("@FileName", SqlDbType.VarChar, 50).Value = _dtDocument.Rows(i).Item("FileName").ToString()
                'SqlCmd.Parameters.Add("@IsiFile", SqlDbType.Binary).Value = _dtDocument.Rows(i).Item("IsiFile")
                'SqlCmd.Parameters.Add("@FileSize", SqlDbType.Int).Value = _dtDocument.Rows(i).Item("FileSize")
                SqlCmd.CommandType = CommandType.Text
                'SqlCmd.CommandText = "DocumentReminder_UpdateDetailFK @DocumentReminderHeader,@DocumentCode,@FileName,@IsiFile,@FileSize"
                SqlCmd.CommandText = "DocumentReminder_UpdateDetailFK @DocumentReminderHeader"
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

    Public Function EditDocumentReminderDone(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand

        Try

            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_InventoryDocumentHeader
            SqlCmd.Parameters.Add("@ReminderDone", SqlDbType.Bit).Value = _ReminderDone

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByDocumentReminder

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DocumentReminderHeader_Done @Pk,@ReminderDone, @PIC"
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
    Public Function RemoveDocumentReminder(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_InventoryDocumentHeader
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByDocumentReminder

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DocumentReminderHeader_Delete @Pk, @PIC" ', @PICBranch, @PICPosition"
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
