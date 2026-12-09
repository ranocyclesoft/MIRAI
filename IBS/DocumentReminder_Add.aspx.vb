Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Partial Public Class DocumentReminder_New
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isAdd_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            gvItem.Visible = False
                            BindGrid()
                            btnBrowseEmployee.Attributes.Add("onclick", "javascript:return OpenPopupEmployeeName('" & hfEmployee.ClientID & "','" & txtEmployee.ClientID & "')")
                            txtEmployee.Attributes.Add("readonly", "readonly")

                            btnBrowseDepartment.Attributes.Add("onclick", "javascript:return OpenPopupDepartment('" & hfDepartment.ClientID & "','" & txtDepartment.ClientID & "')")
                            txtDepartment.Attributes.Add("readonly", "readonly")

                            txtActualDate.Text = Date.Now.ToString("dd-MMM-yyyy")

                            ViewState("DocumentReminder_Add.dtDocument") = ""

                            Dim dtDocument As New DataTable
                            dtDocument.Columns.Add("documentCode", GetType(String))
                            dtDocument.Columns.Add("fileName", GetType(String))
                            dtDocument.Columns.Add("isiFile", GetType(Int64()))
                            dtDocument.Columns.Add("FileSize", GetType(Integer))
                            ViewState("DocumentReminder_Add.dtDocument") = dtDocument
                            dtDocument.Rows.Add()

                            gvItem.DataSource = dtDocument
                            gvItem.DataBind()
                            gvItem.Rows(0).Cells(3).Visible = False
                            gvItem.Rows(0).Cells(4).Visible = False

                            Dim cAuditTrail As New clsReminder
                            cAuditTrail.PICByDocumentReminder = Session("UserPK")
                            cAuditTrail.PICDateDocumentReminder = Date.Now
                            cAuditTrail.PageDocumentReminder = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                            cAuditTrail.DescriptionDocumentReminder = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailDocumentReminder(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                        End If
                    End If
                Next
            Else
                Response.Redirect("default.aspx")
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("DocumentReminder_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            Dim cCounter As New ClsCounter

            strErrorMessage = ""

            If String.IsNullOrEmpty(txtDocumentName.Text) Then
                strErrorMessage += "Document Name Must Be Filled In.<br />"

            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If


            Dim strCode As String
            cCounter.ModuleCounter = "Document Reminder"
            cCounter.FkPlant = "0"

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If


            Dim cDocumentReminder As New clsReminder



            'For i As Integer = 0 To cDocumentReminder.dtDocument.Rows.Count - 1

            '    Dim detailDocumentNo As String = String.Empty
            '    Dim fileName As String = String.Empty
            '    'Dim fileExt() As String = {"PDF", "JPG", "JPEG", "GIF"}

            '    If Not DBNull.Value.Equals(cDocumentReminder.dtDocument.Rows(i).Item("DocumentCode")) Then
            '        detailDocumentNo = cDocumentReminder.dtDocument.Rows(i).Item("DocumentCode")
            '    End If

            '    If Not DBNull.Value.Equals(cDocumentReminder.dtDocument.Rows(i).Item("FileName")) Then
            '        fileName = cDocumentReminder.dtDocument.Rows(i).Item("FileName")
            '    End If

            '    If String.IsNullOrEmpty(detailDocumentNo) Then
            '        strErrorMessage += "Field: Document No Detail (Row No : " & i + 1 & ") Must Not Be Empty..<br />"
            '    End If
            'Next

            cDocumentReminder.DocumentCode = strCode
            cDocumentReminder.DocumentActualDate = txtActualDate.Text
            cDocumentReminder.DocumentName = txtDocumentName.Text
            cDocumentReminder.DocumentType = rdbDocumentType.SelectedValue
            If hfEmployee.Value <> "" Then
                cDocumentReminder.Fk_Reminder_To_Id = hfEmployee.Value
            Else
                cDocumentReminder.Fk_Reminder_To_Id = 0
            End If
            If hfDepartment.Value <> "" Then
                cDocumentReminder.Fk_MsDepartment = hfDepartment.Value
            Else
                cDocumentReminder.Fk_MsDepartment = 0
            End If
            cDocumentReminder.DocumentDueDate = txtDueDate.Text
            cDocumentReminder.ReminderBefore = txtReminder.Text
            cDocumentReminder.RemarksDocument = txtRemarks.Text
            cDocumentReminder.dtDocument = ViewState("DocumentReminder_Add.dtDocument")
            cDocumentReminder.PICByDocumentReminder = Session("UserPK")
            cDocumentReminder.PICDateDocumentReminder = Date.Now

            If cDocumentReminder.CreateDocumentReminder(strErrorMessage) Then
                Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim con2 As New SqlConnection(constr2)
                Dim cmd2 As New SqlCommand
                con2.Open()
                cmd2.CommandType = CommandType.Text

                'If Session("Plant") = "Bitung" Then
                cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Document Reminder' and Fk_Plant = 0 "
                'ElseIf Session("Plant") = "Karawang" Then
                'cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Document Reminder' and Fk_Plant = 0 "
                'End If
                cmd2.Connection = con2
                cmd2.ExecuteNonQuery()

                con2.Close()

                Dim cAuditTrail As New clsReminder
                cAuditTrail.TypeDocumentReminder = "Create New"
                cAuditTrail.PICByDocumentReminder = Session("UserPK")
                cAuditTrail.PICDateDocumentReminder = Date.Now
                cAuditTrail.PageDocumentReminder = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                cAuditTrail.DescriptionDocumentReminder = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cDocumentReminder.DocumentCode
                If Not cAuditTrail.CreateActionTrailDocumentReminder(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("DocumentReminder_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If


        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowCommand(ByVal sender As Object, ByVal e As GridViewCommandEventArgs) Handles gvItem.RowCommand
        Try
            If e.CommandName.Equals("AddNew") Then

                Dim FUNewDocument As FileUpload = CType(gvItem.FooterRow.FindControl("FUNewDocument"), FileUpload)
                Dim txtDocumentDetailCode As TextBox = gvItem.FooterRow.FindControl("txtDocumentDetailCode")
                Using fs As Stream = FUNewDocument.PostedFile.InputStream
                    Using br As New BinaryReader(fs)
                        Dim bytes As Byte() = br.ReadBytes(DirectCast(fs.Length, Int64))
                        'Dim bytes As Byte() = br.ReadBytes((Int32)fs.Length)
                        If FUNewDocument.HasFile Then
                            Try
                                Dim allowdFile As String() = {".PDF"}
                                'Here we are allowing only excel file so verifying selected file pdf or not
                                Dim FileExt As String = System.IO.Path.GetExtension(FUNewDocument.PostedFile.FileName).ToUpper
                                'Check whether selected file is valid extension or not
                                Dim isValidFile As Boolean = allowdFile.Contains(FileExt)
                                If txtDocumentDetailCode.Text <> "" Then
                                    If Not isValidFile Then
                                        strErrorMessage += "File Must Be PDF.<br />"
                                    Else
                                        'Dim FileSize As Byte = FUNewDocument.PostedFile.ContentLength
                                        'Dim TotalFileSize As Integer = Session("TotalFileSize")
                                        'TotalFileSize += FileSize

                                        'If FileSize <= 10485760 And TotalFileSize <= 10485760 Then
                                        Dim dtDocument As New DataTable
                                        dtDocument = ViewState("DocumentReminder_Add.dtDocument")

                                        If Not String.IsNullOrEmpty(dtDocument.Rows(0).Item(0).ToString) Then
                                            dtDocument.Rows.Add()
                                        Else
                                            gvItem.Rows(0).Cells(3).Visible = True
                                            gvItem.Rows(0).Cells(4).Visible = True
                                        End If

                                        dtDocument.Rows(dtDocument.Rows.Count - 1).Item("DocumentCode") = txtDocumentDetailCode.Text
                                        dtDocument.Rows(dtDocument.Rows.Count - 1).Item("fileName") = FUNewDocument.FileName
                                        dtDocument.Rows(dtDocument.Rows.Count - 1).Item("isiFile") = bytes
                                        dtDocument.Rows(dtDocument.Rows.Count - 1).Item("FileSize") = 100

                                        'Session("TotalFileSize") = TotalFileSize
                                        gvItem.DataSource = dtDocument
                                        gvItem.DataBind()
                                        'Else
                                        'strErrorMessage += "Attachment file size should not be greater then 10 MB!. <br />"
                                        'End If
                                    End If

                                    If Not String.IsNullOrEmpty(strErrorMessage) Then
                                        Throw New Exception(strErrorMessage)
                                    End If
                                Else
                                    strErrorMessage += "Please Fill Document Code"
                                End If
                            Catch ex As Exception
                                Me.cvErrorMessage.IsValid = False
                                Me.cvErrorMessage.ErrorMessage = ex.Message
                            End Try
                        End If
                    End Using
                End Using
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowDeleting(ByVal sender As Object, ByVal e As GridViewDeleteEventArgs) Handles gvItem.RowDeleting
        Try
            Dim dtDocument As New DataTable
            dtDocument = ViewState("DocumentReminder_Add.dtDocument")
            Dim TotalFileSize As Integer = Session("TotalFileSize")
            Session("TotalFileSize") = TotalFileSize - dtDocument.Rows(e.RowIndex).Item("FileSize")
            dtDocument.Rows.RemoveAt(e.RowIndex)

            If dtDocument.Rows.Count = 0 Then
                dtDocument.Rows.Add()

                ViewState("DocumentReminder_Add.dtDocument") = dtDocument

                gvItem.DataSource = dtDocument
                gvItem.DataBind()

                gvItem.Rows(0).Cells(3).Visible = False
                gvItem.Rows(0).Cells(4).Visible = False
            Else
                ViewState("DocumentReminder_Add.dtDocument") = dtDocument

                gvItem.DataSource = dtDocument
                gvItem.DataBind()
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowEditing(ByVal sender As Object, ByVal e As GridViewEditEventArgs) Handles gvItem.RowEditing
        Try

            gvItem.EditIndex = e.NewEditIndex

            Dim dtDocument As New DataTable

            dtDocument = ViewState("DocumentReminder_Add.dtDocument")
            gvItem.DataSource = dtDocument
            gvItem.DataBind()

            Dim FUDocument As FileUpload = CType(gvItem.Rows(gvItem.EditIndex).FindControl("FUDocument"), FileUpload)
            Dim txtDocumentNoEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtDocumentDetailCodeEdit")


        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowUpdating(ByVal sender As Object, ByVal e As GridViewUpdateEventArgs) Handles gvItem.RowUpdating
        Try
            Dim dtDocument As New DataTable
            dtDocument = ViewState("DocumentReminder_Add.dtDocument")

            Dim FUDocument As FileUpload = CType(gvItem.Rows(gvItem.EditIndex).FindControl("FUDocument"), FileUpload)
            Dim txtDocumentDetailCodeEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtDocumentDetailCodeEdit")

            strErrorMessage = ""
            If String.IsNullOrEmpty(txtDocumentDetailCodeEdit.Text) Then
                strErrorMessage += "Please Fill Document No.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim FileSize As Integer = FUDocument.PostedFile.ContentLength
            Dim TotalFileSize As Integer = Session("TotalFileSize")
            TotalFileSize -= dtDocument.Rows(gvItem.EditIndex).Item("FileSize")
            TotalFileSize += FileSize

            If FileSize <= 10485760 And TotalFileSize <= 10485760 Then

                dtDocument.Rows(gvItem.EditIndex).Item("DocumentCode") = txtDocumentDetailCodeEdit.Text
                dtDocument.Rows(dtDocument.Rows.Count - 1).Item("fileName") = FUDocument.FileName
                dtDocument.Rows(gvItem.EditIndex).Item("isiFile") = FUDocument.FileBytes
                dtDocument.Rows(gvItem.EditIndex).Item("FileSize") = FileSize

                ViewState("DocumentReminder_Add.dtDocument") = dtDocument

                gvItem.EditIndex = -1
                gvItem.DataSource = dtDocument
                gvItem.DataBind()
                Session("TotalFileSize") = TotalFileSize

            Else
                strErrorMessage += "Attachment file size should Not be greater Then 10 MB!. <br />"
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowCancelingEdit(ByVal sender As Object, ByVal e As GridViewCancelEditEventArgs) Handles gvItem.RowCancelingEdit
        Try
            gvItem.EditIndex = -1
            Dim dtItem As New DataTable
            dtItem = ViewState("DocumentReminder_Add.dtDocument")
            gvItem.DataSource = dtItem
            gvItem.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvItem.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then
                Dim strScript As String = ""

                Dim txtDocumentDetailCode As TextBox = e.Row.FindControl("txtDocumentDetailCode")
                Dim txtFileName As TextBox = e.Row.FindControl("txtFileName")

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub LnkDocument_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim row As GridViewRow = DirectCast(DirectCast(sender, Control).Parent.Parent, GridViewRow)
            Dim rowIndex As Int16 = row.DataItemIndex
            Dim myByteList As Byte() = DirectCast(ViewState("DocumentReminder_Add.dtDocument").Rows(rowIndex).Item("isiFile"), Byte())

            Response.AddHeader("content-disposition", "attachment;filename=" &
                               ViewState("DocumentReminder_Add.dtDocument").Rows(rowIndex).Item("FileName"))
            Response.Charset = ""
            Me.EnableViewState = False
            Response.ContentType = ""
            Response.BinaryWrite(myByteList)
            Response.End()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub rdbDocumentType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rdbDocumentType.SelectedIndexChanged
        If rdbDocumentType.SelectedValue = "Employee" Then
            Employee.Visible = True
            Department.Visible = False
        ElseIf rdbDocumentType.SelectedValue = "Department" Then
            Employee.Visible = False
            Department.Visible = True
        End If
    End Sub
    Protected Sub Upload(sender As Object, e As EventArgs)
        Dim filename As String = Path.GetFileName(FileUpload1.PostedFile.FileName)
        Dim contentType As String = FileUpload1.PostedFile.ContentType
        Using fs As Stream = FileUpload1.PostedFile.InputStream
            Using br As New BinaryReader(fs)
                Dim allowdFile As String() = {".PDF"}
                'Here we are allowing only excel file so verifying selected file pdf or not
                Dim FileExt As String = System.IO.Path.GetExtension(FileUpload1.PostedFile.FileName).ToUpper
                'Check whether selected file is valid extension or not
                Dim isValidFile As Boolean = allowdFile.Contains(FileExt)
                If txtDocumentDetailCode.Text <> "" Then
                    If Not isValidFile Then
                        strErrorMessage += "File Must Be PDF.<br />"
                    Else
                        Dim FileSize As Integer = FileUpload1.PostedFile.ContentLength
                        Dim bytes As Byte() = br.ReadBytes(DirectCast(fs.Length, Long))
                        Dim constr As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                        Using con As New SqlConnection(constr)
                            Dim query As String = "insert into Tr_InventoryDocumentDetail values (@Fk_InventoryDocumentHeader,@DocumentCode, @FileName, @IsiFile,@FileSize)"
                            Using cmd As New SqlCommand(query)
                                cmd.Connection = con
                                cmd.Parameters.Add("@Fk_InventoryDocumentHeader", SqlDbType.Int).Value = 0
                                cmd.Parameters.Add("@DocumentCode", SqlDbType.VarChar).Value = txtDocumentDetailCode.Text
                                cmd.Parameters.Add("@FileName", SqlDbType.VarChar).Value = filename
                                cmd.Parameters.Add("@IsiFile", SqlDbType.Binary).Value = bytes
                                cmd.Parameters.Add("@FileSize", SqlDbType.BigInt).Value = FileSize
                                con.Open()
                                cmd.ExecuteNonQuery()
                                con.Close()
                            End Using
                        End Using
                    End If
                End If
            End Using
        End Using
        BindGrid()
        txtDocumentDetailCode.Text = ""
        'Response.Redirect(Request.Url.AbsoluteUri)
    End Sub
    Private Sub BindGrid()
        Dim constr As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
        Using con As New SqlConnection(constr)
            Using cmd As New SqlCommand()
                cmd.CommandText = "SelectBindDocumentReminder"
                cmd.Connection = con
                con.Open()
                GridView1.DataSource = cmd.ExecuteReader()
                GridView1.DataBind()
                con.Close()
            End Using
        End Using
        txtDocumentName.Text = txtDocumentName.Text
        rdbDocumentType.SelectedValue = rdbDocumentType.SelectedValue
        txtEmployee.Text = txtEmployee.Text
        txtDueDate.Text = txtDueDate.Text
        txtDepartment.Text = txtDepartment.Text
        txtReminder.Text = txtReminder.Text
        txtRemarks.Text = txtRemarks.Text
    End Sub
    Private Sub CheckGrid()
        Dim constr As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
        Using con As New SqlConnection(constr)
            Using cmd As New SqlCommand()
                cmd.CommandText = "DocumentReminder_DeleteDetailbyFK"
                cmd.Connection = con
                con.Open()
                GridView1.DataSource = cmd.ExecuteReader()
                GridView1.DataBind()
                con.Close()
            End Using
        End Using
    End Sub

    Protected Sub DownloadFile(sender As Object, e As EventArgs)
        Dim Pk_InventoryDocumentDetail As Integer = Integer.Parse(TryCast(sender, LinkButton).CommandArgument)
        Dim bytes As Byte()
        Dim fileName As String, contentType As String
        Dim constr As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
        Using con As New SqlConnection(constr)
            Using cmd As New SqlCommand()
                cmd.CommandText = "select DocumentCode, IsiFile, FileName from Tr_InventoryDocumentDetail where Pk_InventoryDocumentDetail=@Pk_InventoryDocumentDetail"
                cmd.Parameters.AddWithValue("@Pk_InventoryDocumentDetail", Pk_InventoryDocumentDetail)
                cmd.Connection = con
                con.Open()
                Using sdr As SqlDataReader = cmd.ExecuteReader()
                    sdr.Read()
                    bytes = DirectCast(sdr("IsiFile"), Byte())
                    contentType = sdr("FileName").ToString()
                    fileName = sdr("FileName").ToString()
                End Using
                con.Close()
            End Using
        End Using
        Response.Clear()
        Response.Buffer = True
        Response.Charset = ""
        Response.Cache.SetCacheability(HttpCacheability.NoCache)
        Response.ContentType = contentType
        Response.AppendHeader("Content-Disposition", "attachment; filename=" + fileName)
        Response.BinaryWrite(bytes)
        Response.Flush()
        Response.End()
    End Sub
    Protected Sub RemoveFile(sender As Object, e As EventArgs)
        Dim Pk_InventoryDocumentDetail As Integer = Integer.Parse(TryCast(sender, LinkButton).CommandArgument)
        Dim constr As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
        Using con As New SqlConnection(constr)
            Using cmd As New SqlCommand()
                cmd.CommandText = "delete from Tr_InventoryDocumentDetail where Pk_InventoryDocumentDetail=@Pk_InventoryDocumentDetail"
                cmd.Parameters.AddWithValue("@Pk_InventoryDocumentDetail", Pk_InventoryDocumentDetail)
                cmd.Connection = con
                con.Open()
                GridView1.DataSource = cmd.ExecuteReader()
                GridView1.DataBind()
                con.Close()
            End Using
        End Using
        BindGrid()

    End Sub
    Protected Sub GridView1_RowDeleting(ByVal sender As Object, ByVal e As GridViewDeleteEventArgs) Handles GridView1.RowDeleting
        Try
            Dim dtDocument As New DataTable
            dtDocument = ViewState("DocumentReminder_Add.dtDocument")
            Dim RefNo As String = dtDocument.Rows(e.RowIndex).Item("FileName")

            dtDocument.Rows.RemoveAt(e.RowIndex)

            If dtDocument.Rows.Count = 0 Then
                dtDocument.Rows.Add()

                ViewState("DocumentReminder_Add.dtDocument") = dtDocument

                GridView1.DataSource = dtDocument
                GridView1.DataBind()
                GridView1.Rows(0).Cells(4).Visible = False
                GridView1.Rows(0).Cells(5).Visible = False
            Else

                ViewState("DocumentReminder_Add.dtDocument") = dtDocument
                GridView1.DataSource = dtDocument
                GridView1.DataBind()
            End If



        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class