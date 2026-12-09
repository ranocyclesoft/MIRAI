Imports System.IO
Imports ClsMaxfoss

Public Class ApprovalSchema_Add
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
                           

                                btnBrowseBranch.Attributes.Add("onclick", "javascript:return OpenPopupBranch('" & hfBranch.ClientID & "','" & txtBranch.ClientID & "')")
                                txtBranch.Attributes.Add("readonly", "readonly")

                            '    btnBrowsePosition.Attributes.Add("onclick", "javascript:return OpenPopupPosition('" & hfPosition.ClientID & "','" & txtPosition.ClientID & "')")
                            '    txtPosition.Attributes.Add("readonly", "readonly")

                            'btnBrowseAlternatePosition.Attributes.Add("onclick", "javascript:return OpenPopupPosition('" & hfAlternatePosition.ClientID & "','" & txtAlternatePosition.ClientID & "')")
                            'txtAlternatePosition.Attributes.Add("readonly", "readonly")

                            Dim dtSource As DataTable = New DataTable()
                                Dim cApprovalSchema As New ClsApprovalSchema
                                Dim dsType As New DataSet
                            If cApprovalSchema.RetrieveApprovalType(dsType, strErrorMessage) Then
                                ddlApprovalType.DataSource = dsType.Tables(0)
                                ddlApprovalType.DataTextField = "Name_ApprovalType"
                                ddlApprovalType.DataValueField = "Pk_MsApprovalType"
                                ddlApprovalType.DataBind()
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            ViewState("ApprovalSchema_New.dtApproval") = ""
                            Dim dtApproval As New DataTable
                            dtApproval.Columns.Add("Level_ApprovalSchemaDetail")
                            dtApproval.Columns.Add("ApproverPosition_ApprovalSchemaDetail")
                            dtApproval.Columns.Add("AlternatePosition_ApprovalSchemaDetail")
                            dtApproval.Columns.Add("ApproverPosition")
                            dtApproval.Columns.Add("AlternatePosition")
                            dtApproval.Columns.Add("Days")
                            ViewState("ApprovalSchema_New.dtApproval") = dtApproval
                            dtApproval.Rows.Add()
                            gvApproval.DataSource = dtApproval
                            gvApproval.DataBind()
                            gvApproval.Rows(0).Cells(4).Visible = False
                            gvApproval.Rows(0).Cells(5).Visible = False

                            Dim cAuditTrail As New ClsApprovalSchema
                            cAuditTrail.PICBy = Session("UserPK")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            'If Session("ApprovalSchema.PkAlternatePosition") <> "" Then
                            '    txtAlternatePosition.Text = Session("ApprovalSchema.AlternatePosition")
                            '    hfAlternatePosition.Value = Session("ApprovalSchema.PkAlternatePosition")
                            '    hfPosition.Value = Session("ApprovalSchema.pkPosition")
                            '    txtPosition.Text = Session("ApprovalSchema.Position")
                            '    hfBranch.Value = Session("ApprovalSchema.pkBranch")
                            '    txtBranch.Text = Session("ApprovalSchema.Branch")
                            '    txtDescription.Text = Session("ApprovalSchema.Deskripsi")
                            '    ddlApprovalType.SelectedValue = Session("ApprovalSchema.Type")
                            '    If IsNothing(Session("dtApproval")) Then
                            '        dtSource.Columns.Add("pkApproval")
                            '        dtSource.Columns.Add("pkAlternate")
                            '        dtSource.Columns.Add("ApprovalPosition")
                            '        dtSource.Columns.Add("AlternatePosition")
                            '        dtSource.Columns.Add("Days")

                            '        Dim dr As DataRow
                            '        dr = dtSource.NewRow()
                            '        dr("pkApproval") = ""
                            '        dr("ApprovalPosition") = ""
                            '        dr("pkAlternate") = ""
                            '        dr("AlternatePosition") = ""
                            '        dr("Days") = ""
                            '        dtSource.Rows.Add(dr)

                            '        ViewState("Detail") = dtSource

                            '        gvApproval.DataSource = dtSource
                            '        gvApproval.DataBind()
                            '        If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                            '            dtSource.Rows.RemoveAt(0)
                            '        End If
                            '    Else
                            '        ViewState("Detail") = Session("dtApproval")
                            '        gvApproval.DataSource = ViewState("Detail")
                            '        gvApproval.DataBind()
                            '    End If


                            '    Session("ApprovalSchema.pkPosition") = ""
                            '    Session("ApprovalSchema.Position") = ""
                            '    Session("ApprovalSchema.pkBranch") = ""
                            '    Session("ApprovalSchema.Branch") = ""
                            '    Session("ApprovalSchema.Deskripsi") = ""
                            '    Session("ApprovalSchema.AlternatePosition") = ""
                            '    Session("ApprovalSchema.PkAlternatePosition") = ""
                            '    Session("ApprovalSchema.Days") = ""
                            '    Session("dtApproval") = ""
                            'Else

                            '    Dim cAuditTrail As New ClsApprovalSchema
                            '    cAuditTrail.PICBy = Session("UserPK")
                            '    cAuditTrail.PICDate = Date.Now
                            '    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            '    cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            '    If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
                            '        Throw New Exception(strErrorMessage)
                            '    End If
                            '    dtSource.Columns.Add("pkApproval")
                            '    dtSource.Columns.Add("pkAlternate")
                            '    dtSource.Columns.Add("ApprovalPosition")
                            '    dtSource.Columns.Add("AlternatePosition")
                            '    dtSource.Columns.Add("Days")
                            '    Dim dr As DataRow
                            '    dr = dtSource.NewRow()
                            '    dr("pkApproval") = ""
                            '    dr("ApprovalPosition") = ""
                            '    dr("pkAlternate") = ""
                            '    dr("AlternatePosition") = ""
                            '    dr("Days") = ""
                            '    dtSource.Rows.Add(dr)

                            '    ViewState("Detail") = dtSource

                            '    gvApproval.DataSource = dtSource
                            '    gvApproval.DataBind()
                            'End If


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
    Protected Sub gvApproval_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvApproval.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then
                Dim strScript As String = ""
                Dim hfPosition As HiddenField = e.Row.FindControl("hfPosition")
                Dim txtPosition As TextBox = e.Row.FindControl("txtPosition")
                Dim btnBrowsePosition As Button = e.Row.FindControl("btnBrowsePosition")
                Dim hfAlternatePosition As HiddenField = e.Row.FindControl("hfAlternatePosition")
                Dim txtAlternatePosition As TextBox = e.Row.FindControl("txtAlternatePosition")
                Dim btnBrowseAlternatePosition As Button = e.Row.FindControl("btnBrowseAlternatePosition")
                Dim txtDays As TextBox = e.Row.FindControl("txtDays")

                btnBrowsePosition.Attributes.Add("onclick", "javascript:OpenPopupPosition('" & hfPosition.ClientID & "','" & txtPosition.ClientID & "')")
                txtPosition.Attributes.Add("readonly", "readonly")
                btnBrowseAlternatePosition.Attributes.Add("onclick", "javascript:OpenPopupPosition('" & hfAlternatePosition.ClientID & "','" & txtAlternatePosition.ClientID & "')")
                txtAlternatePosition.Attributes.Add("readonly", "readonly")
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvApproval_RowCommand(ByVal sender As Object, ByVal e As GridViewCommandEventArgs)
        Try
            If e.CommandName.Equals("AddNew") Then
                Dim txtPosition As TextBox = gvApproval.FooterRow.FindControl("txtPosition")
                Dim txtAlternatePosition As TextBox = gvApproval.FooterRow.FindControl("txtAlternatePosition")
                Dim hfPosition As HiddenField = gvApproval.FooterRow.FindControl("hfPosition")
                Dim hfAlternatePosition As HiddenField = gvApproval.FooterRow.FindControl("hfAlternatePosition")
                Dim txtDays As TextBox = gvApproval.FooterRow.FindControl("txtDays")

                strErrorMessage = ""
                If String.IsNullOrEmpty(txtPosition.Text) Then
                    strErrorMessage += "Position Must Be Selected."
                End If
                If String.IsNullOrEmpty(txtAlternatePosition.Text) Then
                    strErrorMessage += "Alternate Position Must Be Selected."
                End If
                If String.IsNullOrEmpty(txtDays.Text) Then
                    strErrorMessage += "Days Must Be Filled In."
                Else
                    If Not IsNumeric(txtDays.Text) Then
                        strErrorMessage += "Days Must Be Numeric Only."
                    End If
                End If

                If Not String.IsNullOrEmpty(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Dim dtApproval As New DataTable
                dtApproval = ViewState("ApprovalSchema_New.dtApproval")

                If Not String.IsNullOrEmpty(dtApproval.Rows(0).Item(0).ToString) Then
                    dtApproval.Rows.Add()
                Else
                    gvApproval.Rows(0).Cells(4).Visible = True
                    gvApproval.Rows(0).Cells(5).Visible = True
                End If
                dtApproval.Rows(dtApproval.Rows.Count - 1).Item("Level_ApprovalSchemaDetail") = dtApproval.Rows.Count
                dtApproval.Rows(dtApproval.Rows.Count - 1).Item("ApproverPosition_ApprovalSchemaDetail") = hfPosition.Value
                dtApproval.Rows(dtApproval.Rows.Count - 1).Item("AlternatePosition_ApprovalSchemaDetail") = hfAlternatePosition.Value
                dtApproval.Rows(dtApproval.Rows.Count - 1).Item("ApproverPosition") = txtPosition.Text
                dtApproval.Rows(dtApproval.Rows.Count - 1).Item("AlternatePosition") = txtAlternatePosition.Text
                dtApproval.Rows(dtApproval.Rows.Count - 1).Item("Days") = txtDays.Text

                ViewState("ApprovalSchema_New.dtApproval") = dtApproval

                gvApproval.DataSource = dtApproval
                gvApproval.DataBind()
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvApproval_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvApproval.RowDeleting
        Try
            Dim dtApproval As New DataTable
            dtApproval = ViewState("ApprovalSchema_New.dtApproval")

            dtApproval.Rows.RemoveAt(e.RowIndex)

            If dtApproval.Rows.Count = 0 Then
                dtApproval.Rows.Add()

                ViewState("ApprovalSchema_New.dtApproval") = dtApproval

                gvApproval.DataSource = dtApproval
                gvApproval.DataBind()

                gvApproval.Rows(0).Cells(4).Visible = False
                gvApproval.Rows(0).Cells(5).Visible = False
            Else
                For i As Integer = 0 To dtApproval.Rows.Count - 1
                    dtApproval.Rows(i).Item("Level_ApprovalSchemaDetail") = i + 1
                Next
                ViewState("ApprovalSchema_New.dtApproval") = dtApproval

                gvApproval.DataSource = dtApproval
                gvApproval.DataBind()
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvApproval_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvApproval.RowEditing
        Try
            gvApproval.EditIndex = e.NewEditIndex
            Dim dtApproval As New DataTable
            dtApproval = ViewState("ApprovalSchema_New.dtApproval")
            gvApproval.DataSource = dtApproval
            gvApproval.DataBind()

            Dim hfPositionEdit As HiddenField = gvApproval.Rows(gvApproval.EditIndex).FindControl("hfPositionEdit")
            Dim txtPositionEdit As TextBox = gvApproval.Rows(gvApproval.EditIndex).FindControl("txtPositionEdit")
            Dim btnBrowsePositionEdit As Button = gvApproval.Rows(gvApproval.EditIndex).FindControl("btnBrowsePositionEdit")
            Dim hfAlternatePositionEdit As HiddenField = gvApproval.Rows(gvApproval.EditIndex).FindControl("hfAlternatePositionEdit")
            Dim txtAlternatePositionEdit As TextBox = gvApproval.Rows(gvApproval.EditIndex).FindControl("txtAlternatePositionEdit")
            Dim btnBrowseAlternatePositionEdit As Button = gvApproval.Rows(gvApproval.EditIndex).FindControl("btnBrowseAlternatePositionEdit")
            ' Dim txtDaysEdit As TextBox = gvApproval.Rows(gvApproval.EditIndex).FindControl("txtDaysEdit")

            btnBrowsePositionEdit.Attributes.Add("onclick", "javascript:OpenPopupPosition('" & hfPositionEdit.ClientID & "','" & txtPositionEdit.ClientID & "')")
            txtPositionEdit.Attributes.Add("readonly", "readonly")
            btnBrowseAlternatePositionEdit.Attributes.Add("onclick", "javascript:OpenPopupPosition('" & hfAlternatePositionEdit.ClientID & "','" & txtAlternatePositionEdit.ClientID & "')")
            txtAlternatePositionEdit.Attributes.Add("readonly", "readonly")
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvApproval_RowUpdating(ByVal sender As Object, ByVal e As GridViewUpdateEventArgs)
        Try
            Dim dtApproval As New DataTable
            dtApproval = ViewState("ApprovalSchema_New.dtApproval")

            Dim hfPositionEdit As HiddenField = gvApproval.Rows(gvApproval.EditIndex).FindControl("hfPositionEdit")
            Dim txtPositionEdit As TextBox = gvApproval.Rows(gvApproval.EditIndex).FindControl("txtPositionEdit")
            Dim hfAlternatePositionEdit As HiddenField = gvApproval.Rows(gvApproval.EditIndex).FindControl("hfAlternatePositionEdit")
            Dim txtAlternatePositionEdit As TextBox = gvApproval.Rows(gvApproval.EditIndex).FindControl("txtAlternatePositionEdit")
            Dim txtDaysEdit As TextBox = gvApproval.Rows(gvApproval.EditIndex).FindControl("txtDaysEdit")

            strErrorMessage = ""
            If String.IsNullOrEmpty(txtPositionEdit.Text) Then
                strErrorMessage += "Position Must Be Selected."
            End If
            If String.IsNullOrEmpty(txtAlternatePositionEdit.Text) Then
                strErrorMessage += "Alternate Position Must Be Selected."
            End If
            If String.IsNullOrEmpty(txtDaysEdit.Text) Then
                strErrorMessage += "Days Must Be Filled In."
            Else
                If Not IsNumeric(txtDaysEdit.Text) Then
                    strErrorMessage += "Days Must Be Numeric Only."
                End If
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            dtApproval.Rows(gvApproval.EditIndex).Item("ApproverPosition_ApprovalSchemaDetail") = hfPositionEdit.Value
            dtApproval.Rows(gvApproval.EditIndex).Item("AlternatePosition_ApprovalSchemaDetail") = hfAlternatePositionEdit.Value
            dtApproval.Rows(gvApproval.EditIndex).Item("ApproverPosition") = txtPositionEdit.Text
            dtApproval.Rows(gvApproval.EditIndex).Item("AlternatePosition") = txtAlternatePositionEdit.Text
            dtApproval.Rows(gvApproval.EditIndex).Item("Days") = txtDaysEdit.Text

            ViewState("ApprovalSchema_New.dtApproval") = dtApproval

            gvApproval.EditIndex = -1
            gvApproval.DataSource = dtApproval
            gvApproval.DataBind()
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvApproval_RowCancelingEdit(ByVal sender As Object, ByVal e As GridViewCancelEditEventArgs)
        Try
            gvApproval.EditIndex = -1
            Dim dtApproval As New DataTable
            dtApproval = ViewState("ApprovalSchema_New.dtApproval")
            gvApproval.DataSource = dtApproval
            gvApproval.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("ApprovalSchema_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtBranch.Text) Then
                strErrorMessage += "Branch Must Be Fill.<br />"
            End If
            'Dim dtHeader As New DataTable
            'dtHeader = ViewState("ApprovalSchema_New.dtApproval")
            'gvApproval.DataSource = dtHeader

            Dim cApproval As New ClsApprovalSchema
            Dim dtDetail As New DataTable
            dtDetail = ViewState("ApprovalSchema_New.dtApproval")

            For i As Integer = 0 To dtDetail.Rows.Count - 1
                Dim Transaction As String = String.Empty
                '    Dim Payment As String = String.Empty


                If Not DBNull.Value.Equals(dtDetail.Rows(i).Item("ApproverPosition_ApprovalSchemaDetail").ToString) Then
                    Transaction = dtDetail.Rows(i).Item("ApproverPosition_ApprovalSchemaDetail").ToString
                End If
                '    'If Not DBNull.Value.Equals(dtDetail.Rows(i).Item("PaymentType_StaffClaim").ToString) Then
                '    '    Transaction = dtDetail.Rows(i).Item("PaymentType_StaffClaim").ToString
                '    'End If
                If String.IsNullOrEmpty(Transaction) Then
                    strErrorMessage += "List Of Transaction Must Be Filled In. <br/>"
                End If

            Next

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cApprovalSchema As New ClsApprovalSchema
            cApprovalSchema.Code = txtCode.Text
            cApprovalSchema.Name = txtName.Text
            cApprovalSchema.FkApprovalType = ddlApprovalType.SelectedValue.ToString
            cApprovalSchema.FkBranch = hfBranch.Value
            cApprovalSchema.Description = txtDescription.Text.Replace(Environment.NewLine, "[newline]")
            cApprovalSchema.PICBy = Session("UserPK")
            cApprovalSchema.PICDate = Date.Now
            cApprovalSchema.dtDetail = ViewState("ApprovalSchema_New.dtApproval")
            If cApprovalSchema.CheckApprovalSchema(strErrorMessage) Then
                If cApprovalSchema.Result = 0 Then
                    If cApprovalSchema.CreateApprovalSchema(strErrorMessage) Then
                        Dim cAuditTrail As New ClsApprovalSchema
                        cAuditTrail.Type = "Create New"
                        cAuditTrail.PICBy = Session("UserPK")
                        cAuditTrail.PICDate = Date.Now
                        cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                        cAuditTrail.Description = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCode.Text
                        If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("ApprovalSchema_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Approval Schema Already Exist. Please Insert Different Approval Schema.")
                End If
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    'Protected Sub btnAddDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAddDetail.Click
    '    Try
    '        strErrorMessage = ""
    '        If String.IsNullOrEmpty(txtPosition.Text) Then
    '            strErrorMessage += "Position Must Selected In.<br />"
    '        End If
    '        If String.IsNullOrEmpty(txtAlternatePosition.Text) Then
    '            strErrorMessage += "Alternate Position Must Selected In.<br />"
    '        End If

    '        If Not String.IsNullOrEmpty(strErrorMessage) Then
    '            Throw New Exception(strErrorMessage)
    '        End If

    '        Dim dtHeader As New DataTable
    '        dtHeader = ViewState("Detail")

    '        For i As Integer = 0 To dtHeader.Rows.Count - 1
    '            If dtHeader.Rows(i).Item("ApprovalPosition").ToString = txtPosition.Text And dtHeader.Rows(i).Item("AlternatePosition").ToString = txtAlternatePosition.Text And dtHeader.Rows(i).Item("Days").ToString = txtdays.Text Then
    '                Throw New Exception("Approval Already Exist.")
    '            End If
    '        Next

    '        Dim dr As DataRow
    '        dr = dtHeader.NewRow()
    '        dtHeader.Rows.Add(dr)
    '        dr("pkApproval") = hfPosition.Value
    '        dr("pkAlternate") = hfAlternatePosition.Value
    '        dr("ApprovalPosition") = txtPosition.Text
    '        dr("AlternatePosition") = txtAlternatePosition.Text
    '        dr("Days") = txtdays.Text

    '        If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
    '            dtHeader.Rows.RemoveAt(0)
    '        End If
    '        ViewState("Detail") = dtHeader
    '        gvApproval.DataSource = dtHeader
    '        gvApproval.DataBind()
    '        txtAlternatePosition.Text = ""
    '        txtPosition.Text = ""
    '        hfPosition.Value = ""
    '        hfAlternatePosition.Value = ""
    '        txtdays.Text = ""
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try

    'End Sub

    'Private Sub btnBrowseAlternatePosition_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBrowseAlternatePosition.Click
    '    Session("ApprovalSchema.Type") = ddlApprovalType.SelectedValue
    '    Session("ApprovalSchema.pkPosition") = hfPosition.Value
    '    Session("ApprovalSchema.Position") = txtPosition.Text
    '    Session("ApprovalSchema.pkBranch") = hfBranch.Value
    '    Session("ApprovalSchema.Branch") = txtBranch.Text
    '    Session("ApprovalSchema.Deskripsi") = txtDescription.Text
    '    Session("dtApproval") = ViewState("Detail")
    '    Response.Redirect("~/popup/PopAlternatePosition.aspx")
    'End Sub

    Protected Sub ddlApprovalType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlApprovalType.SelectedIndexChanged
        Try

            Dim strCodeName As String
            Dim strName As String
            Dim strType As String

            strType = ddlApprovalType.Text

            Dim cApprovalSchemaCode As New ClsApprovalSchema

            cApprovalSchemaCode.Code = strType
            If cApprovalSchemaCode.RetrieveApprovalTypeCode(strErrorMessage) Then
                strCodeName = cApprovalSchemaCode.AliasName
                strName = cApprovalSchemaCode.Name
            Else
                Throw New Exception(strErrorMessage)
            End If

            If String.IsNullOrEmpty(txtBranch.Text) Then
                txtCode.Text = strCodeName
                txtName.Text = strCodeName
            Else
                txtCode.Text = strCodeName & "-" & txtBranch.Text
                txtName.Text = strName & "-" & txtBranch.Text
            End If

            'If ddlApprovalType.SelectedValue = "1" Then
            '    btnBrowseBranch.Visible = False
            '    txtBranch.Text = "All"
            '    hfBranch.Value = 1
            'Else
            '    btnBrowseBranch.Visible = True
            '    txtBranch.Text = ""
            '    hfBranch.Value = 0
            'End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class