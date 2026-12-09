Imports System.Data.SqlClient
Imports System.IO
Imports ClsMaxfoss
Public Class DocumentReminder_Edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isEdit_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then


                            btnBrowseEmployee.Attributes.Add("onclick", "javascript:return OpenPopupEmployee('" & hfEmployee.ClientID & "','" & txtEmployee.ClientID & "')")
                            txtEmployee.Attributes.Add("readonly", "readonly")

                            btnBrowseDepartment.Attributes.Add("onclick", "javascript:return OpenPopupDepartment('" & hfDepartment.ClientID & "','" & txtDepartment.ClientID & "')")
                            txtDepartment.Attributes.Add("readonly", "readonly")

                            If String.IsNullOrEmpty(Session("DocumentReminderEdit.Pk").ToString) Then
                                Response.Redirect("DocumentReminder_View.aspx")
                            End If
                            Dim PkId As String = Session("DocumentReminderEdit.Pk")

                            Dim cDocumentReminder As New clsReminder
                            cDocumentReminder.Pk_InventoryDocumentHeader = PkId
                            If cDocumentReminder.RetrieveDocumentReminderByPk(dsData, strErrorMessage) Then
                                lblDocumentCode.Text = cDocumentReminder.DocumentCode
                                txtActualDate.Text = cDocumentReminder.DocumentActualDate.ToString("dd-MMM-yyyy")
                                txtDocumentName.Text = cDocumentReminder.DocumentName
                                rdbDocumentType.SelectedValue = cDocumentReminder.DocumentType
                                hfEmployee.Value = cDocumentReminder.Fk_Reminder_To_Id
                                txtEmployee.Text = cDocumentReminder.DocumentReminderToName
                                hfDepartment.Value = cDocumentReminder.Fk_MsDepartment
                                txtDepartment.Text = cDocumentReminder.DepartmentName
                                txtDueDate.Text = cDocumentReminder.DocumentDueDate.ToString("dd-MMM-yyyy")
                                txtReminder.Text = cDocumentReminder.ReminderBefore
                                txtRemarks.Text = cDocumentReminder.RemarksDocument.Replace("[newline]", Environment.NewLine)

                                If rdbDocumentType.SelectedValue = "Employee" Then
                                    Employee.Visible = True
                                    Department.Visible = False
                                ElseIf rdbDocumentType.SelectedValue = "Department" Then
                                    Employee.Visible = False
                                    Department.Visible = True
                                End If

                                ViewState("DocumentReminder_Edit.dtDocument") = ""

                                Dim dsDocument As New DataSet
                                If cDocumentReminder.RetrieveDocumentReminderDetail(dsDocument, strErrorMessage) Then
                                    ViewState("DocumentReminder_Edit.dtDocument") = ""
                                    Dim dtDocument As DataTable = dsDocument.Tables(0)
                                    ViewState("DocumentReminder_Edit.dtDocument") = dtDocument
                                    If dtDocument.Rows.Count = 0 Then
                                        dtDocument.Rows.Add()
                                        gvItem.DataSource = dtDocument
                                        gvItem.DataBind()

                                    Else
                                        gvItem.DataSource = dtDocument
                                        gvItem.DataBind()

                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If


                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsReminder
                            cAuditTrail.PICByDocumentReminder = Session("UserPK")
                            cAuditTrail.PICDateDocumentReminder = Date.Now
                            cAuditTrail.PageDocumentReminder = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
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
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtDocumentName.Text) Then
                strErrorMessage += "Document Name Must Be Filled In.<br />"

            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cDocumentReminder As New clsReminder
            cDocumentReminder.Pk_InventoryDocumentHeader = Session("DocumentReminderEdit.Pk")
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
            cDocumentReminder.dtDocument = ViewState("DocumentReminder_Edit.dtDocument")
            cDocumentReminder.PICByDocumentReminder = Session("UserPK")
            cDocumentReminder.PICDateDocumentReminder = Date.Now

            If cDocumentReminder.EditDocumentReminder(strErrorMessage) Then
                Dim cAuditTrail As New clsReminder
                cAuditTrail.TypeDocumentReminder = "Edit"
                cAuditTrail.PICByDocumentReminder = Session("UserPK")
                cAuditTrail.PICDateDocumentReminder = Date.Now
                cAuditTrail.PageDocumentReminder = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                cAuditTrail.DescriptionDocumentReminder = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cDocumentReminder.DocumentCode
                If Not cAuditTrail.CreateActionTrailDocumentReminder(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("DocumentReminder_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            '    Else
            '        Throw New Exception("CIP Code Already Exist. Please Insert Different CIP Code.")
            '    End If
            'Else
            '    Throw New Exception(strErrorMessage)
            'End If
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
                                Dim FileSize As Integer = FUNewDocument.PostedFile.ContentLength
                                Dim TotalFileSize As Integer = Session("TotalFileSize")
                                TotalFileSize += FileSize

                                If FileSize <= 10485760 And TotalFileSize <= 10485760 Then
                                    Dim dtDocument As New DataTable
                                    dtDocument = ViewState("DocumentReminder_Edit.dtDocument")

                                    If Not String.IsNullOrEmpty(dtDocument.Rows(0).Item(0).ToString) Then
                                        dtDocument.Rows.Add()
                                    Else
                                        gvItem.Rows(0).Cells(3).Visible = True
                                        gvItem.Rows(0).Cells(4).Visible = True
                                    End If

                                    dtDocument.Rows(dtDocument.Rows.Count - 1).Item("DocumentCode") = txtDocumentDetailCode.Text
                                    dtDocument.Rows(dtDocument.Rows.Count - 1).Item("fileName") = FUNewDocument.FileName
                                    dtDocument.Rows(dtDocument.Rows.Count - 1).Item("isiFile") = FUNewDocument.FileBytes
                                    dtDocument.Rows(dtDocument.Rows.Count - 1).Item("FileSize") = FileSize

                                    Session("TotalFileSize") = TotalFileSize
                                    gvItem.DataSource = dtDocument
                                    gvItem.DataBind()
                                Else
                                    strErrorMessage += "Attachment file size should not be greater then 10 MB!. <br />"
                                End If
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
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowDeleting(ByVal sender As Object, ByVal e As GridViewDeleteEventArgs) Handles gvItem.RowDeleting
        Try
            Dim dtDocument As New DataTable
            dtDocument = ViewState("DocumentReminder_Edit.dtDocument")
            Dim TotalFileSize As Integer = Session("TotalFileSize")
            Session("TotalFileSize") = TotalFileSize - dtDocument.Rows(e.RowIndex).Item("FileSize")
            dtDocument.Rows.RemoveAt(e.RowIndex)

            If dtDocument.Rows.Count = 0 Then
                dtDocument.Rows.Add()

                ViewState("DocumentReminder_Edit.dtDocument") = dtDocument

                gvItem.DataSource = dtDocument
                gvItem.DataBind()

                gvItem.Rows(0).Cells(3).Visible = False
                gvItem.Rows(0).Cells(4).Visible = False
            Else
                ViewState("DocumentReminder_Edit.dtDocument") = dtDocument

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

            dtDocument = ViewState("DocumentReminder_Edit.dtDocument")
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
            dtDocument = ViewState("DocumentReminder_Edit.dtDocument")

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

                ViewState("DocumentReminder_Edit.dtDocument") = dtDocument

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
            dtItem = ViewState("DocumentReminder_Edit.dtDocument")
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
            Dim myByteList As Byte() = DirectCast(ViewState("DocumentReminder_Edit.dtDocument").Rows(rowIndex).Item("isiFile"), Byte())

            Response.AddHeader("content-disposition", "attachment;filename=" &
                               ViewState("DocumentReminder_Edit.dtDocument").Rows(rowIndex).Item("FileName"))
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
        'BindGrid()
        'binding ke griedview edit document reminder'
        Dim PkId As String = Session("DocumentReminderEdit.Pk")
        Dim cDocumentReminder As New clsReminder
        cDocumentReminder.Pk_InventoryDocumentHeader = PkId
        Dim dsDocument As New DataSet
        If cDocumentReminder.RetrieveDocumentReminderDetail(dsDocument, strErrorMessage) Then
            ViewState("DocumentReminder_Edit.dtDocument") = ""
            Dim dtDocument As DataTable = dsDocument.Tables(0)
            ViewState("DocumentReminder_Edit.dtDocument") = dtDocument
            If dtDocument.Rows.Count = 0 Then
                dtDocument.Rows.Add()
                gvItem.DataSource = dtDocument
                gvItem.DataBind()

            Else
                gvItem.DataSource = dtDocument
                gvItem.DataBind()

            End If
        Else
            Throw New Exception(strErrorMessage)
        End If
        txtDocumentDetailCode.Text = ""
        txtDocumentName.Text = txtDocumentName.Text
        rdbDocumentType.SelectedValue = rdbDocumentType.SelectedValue
        txtEmployee.Text = txtEmployee.Text
        txtDueDate.Text = txtDueDate.Text
        txtDepartment.Text = txtDepartment.Text
        txtReminder.Text = txtReminder.Text
        txtRemarks.Text = txtRemarks.Text
        'Response.Redirect(Request.Url.AbsoluteUri)
    End Sub
    Private Sub BindGrid()
        Dim constr As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
        Using con As New SqlConnection(constr)
            Using cmd As New SqlCommand()
                cmd.CommandText = "SelectBindDocumentReminder"
                cmd.Connection = con
                con.Open()
                gvItem.DataSource = cmd.ExecuteReader()
                gvItem.DataBind()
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
    Protected Sub RemoveFile(sender As Object, e As EventArgs)
        Dim Pk_InventoryDocumentDetail As Integer = Integer.Parse(TryCast(sender, LinkButton).CommandArgument)
        Dim constr As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
        Using con As New SqlConnection(constr)
            Using cmd As New SqlCommand()
                cmd.CommandText = "delete from Tr_InventoryDocumentDetail where Pk_InventoryDocumentDetail=@Pk_InventoryDocumentDetail"
                cmd.Parameters.AddWithValue("@Pk_InventoryDocumentDetail", Pk_InventoryDocumentDetail)
                cmd.Connection = con
                con.Open()
                gvItem.DataSource = cmd.ExecuteReader()
                gvItem.DataBind()
                con.Close()
            End Using
        End Using
        BindGrid()

    End Sub
End Class