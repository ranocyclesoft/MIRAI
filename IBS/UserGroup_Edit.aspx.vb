Imports System.Data.SqlClient
Imports System.IO
Imports ClsMaxfoss

Public Class UserGroup_Edit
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
                            If String.IsNullOrEmpty(Session("UserGroup_Edit.Pk").ToString) Then
                                Response.Redirect("UserGroup_View.aspx")
                            End If
                            Dim PkId As String = Session("UserGroup_Edit.Pk")

                            Dim cUserGroup As New ClsSecurity
                            cUserGroup.Pk = PkId
                            If cUserGroup.RetrieveUserGroup(strErrorMessage) Then
                                txtCode.Text = cUserGroup.Code
                                txtName.Text = cUserGroup.Name
                                txtDescription.Text = cUserGroup.Description.Replace("[newline]", Environment.NewLine)

                                Dim dsMenu As New DataSet
                                If cUserGroup.RetrieveGroupAccess(dsMenu, strErrorMessage) Then
                                    gvData.DataSource = Nothing
                                    gvData.DataSource = dsMenu.Tables(0)
                                    gvData.DataBind()
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsSecurity
                            cAuditTrail.PICBy = Session("UserPK")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx"
                            cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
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

    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtCode.Text) Then
                strErrorMessage += "User Group Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtName.Text) Then
                strErrorMessage += "Name Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtData As New DataTable
            dtData.Columns.Add("Pk_Menu")
            dtData.Columns.Add("isView")
            dtData.Columns.Add("isAdd")
            dtData.Columns.Add("isEdit")
            dtData.Columns.Add("isDelete")
            'dtData.Columns.Add("isPrint")
            dtData.Columns.Add("isApprove")
            'dtData.Columns.Add("isUnApprove")
            dtData.Columns.Add("isCancel")

            Dim lblMenuID As Label
            Dim chkVisible As CheckBox
            Dim chkAdd As CheckBox
            Dim chkEdit As CheckBox
            Dim chkDelete As CheckBox
            'Dim chkPrint As CheckBox
            Dim chkApprove As CheckBox
            'Dim chkUnApprove As CheckBox
            Dim chkCancel As CheckBox

            For i As Integer = 0 To gvData.Rows.Count - 1
                lblMenuID = gvData.Rows(i).FindControl("lblMenuID")
                chkVisible = gvData.Rows(i).FindControl("chkVisible")
                chkAdd = gvData.Rows(i).FindControl("chkAdd")
                chkEdit = gvData.Rows(i).FindControl("chkEdit")
                chkDelete = gvData.Rows(i).FindControl("chkDelete")
                ' chkPrint = gvData.Rows(i).FindControl("chkPrint")
                chkApprove = gvData.Rows(i).FindControl("chkApprove")
                'chkUnApprove = gvData.Rows(i).FindControl("chkUnApprove")
                chkCancel = gvData.Rows(i).FindControl("chkCancel")
             
                dtData.Rows.Add()
                dtData.Rows(i).Item("Pk_Menu") = lblMenuID.Text
                dtData.Rows(i).Item("isView") = chkVisible.Checked
                dtData.Rows(i).Item("isAdd") = chkAdd.Checked
                dtData.Rows(i).Item("isEdit") = chkEdit.Checked
                dtData.Rows(i).Item("isDelete") = chkDelete.Checked
                'dtData.Rows(i).Item("isPrint") = chkPrint.Checked
                dtData.Rows(i).Item("isApprove") = chkApprove.Checked
                'dtData.Rows(i).Item("isUnApprove") = chkUnApprove.Checked
                dtData.Rows(i).Item("isCancel") = chkCancel.Checked

            Next

            Dim cUserGroup As New ClsSecurity
            cUserGroup.Pk = Session("UserGroup_Edit.Pk")
            cUserGroup.Code = txtCode.Text
            cUserGroup.Name = txtName.Text
            cUserGroup.Description = txtDescription.Text.Replace(Environment.NewLine, "[newline]")
            cUserGroup.dtGroupAccess = dtData
            cUserGroup.PICBy = Session("UserPK")
            cUserGroup.PICDate = Date.Now
            cUserGroup.PICBranch = Session("BranchId")
            cUserGroup.PICPosition = Session("PositionId")
            If cUserGroup.CheckUserGroup(strErrorMessage) Then
                If cUserGroup.Result = cUserGroup.Pk Or cUserGroup.Result = 0 Then
                    If cUserGroup.EditUserGroup(strErrorMessage) Then
                        Dim cAuditTrail As New ClsSecurity
                        cAuditTrail.Type = "Edit"
                        cAuditTrail.PICBy = Session("UserPK")
                        cAuditTrail.PICDate = Date.Now
                        cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx"
                        cAuditTrail.Description = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCode.Text
                        If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("UserGroup_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("User Group Code Already Exist. Please Insert Different User Group Code.")
                End If
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Private Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("UserGroup_View.aspx")
    End Sub

    Private Sub btnSelectAll_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSelectAll.Click
        Try
            For Each gvRow As GridViewRow In gvData.Rows
                Dim chkSel As CheckBox = DirectCast(gvRow.FindControl("chkVisible"), CheckBox)
                Dim chkSel1 As CheckBox = DirectCast(gvRow.FindControl("chkAdd"), CheckBox)
                Dim chkSel2 As CheckBox = DirectCast(gvRow.FindControl("chkEdit"), CheckBox)
                Dim chkSel3 As CheckBox = DirectCast(gvRow.FindControl("chkDelete"), CheckBox)
                'Dim chkSel4 As CheckBox = DirectCast(gvRow.FindControl("chkPrint"), CheckBox)
                Dim chkSel5 As CheckBox = DirectCast(gvRow.FindControl("chkApprove"), CheckBox)
                'Dim chkSel6 As CheckBox = DirectCast(gvRow.FindControl("chkUnApprove"), CheckBox)
                Dim chkSel7 As CheckBox = DirectCast(gvRow.FindControl("chkCancel"), CheckBox)
                If chkSel.Visible = True Then
                    chkSel.Checked = True
                End If
                If chkSel1.Visible = True Then
                    chkSel1.Checked = True
                End If
                If chkSel2.Visible = True Then
                    chkSel2.Checked = True
                End If
                If chkSel3.Visible = True Then
                    chkSel3.Checked = True
                End If
                'If chkSel4.Visible = True Then
                '    chkSel4.Checked = True
                'End If
                If chkSel5.Visible = True Then
                    chkSel5.Checked = True
                End If
                'If chkSel6.Visible = True Then
                '    chkSel6.Checked = True
                'End If
                If chkSel7.Visible = True Then
                    chkSel7.Checked = True
                End If
            Next
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Private Sub btnDeselectAll_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDeselectAll.Click
        Try
            For Each gvRow As GridViewRow In gvData.Rows
                Dim chkSel As CheckBox = DirectCast(gvRow.FindControl("chkVisible"), CheckBox)
                Dim chkSel1 As CheckBox = DirectCast(gvRow.FindControl("chkAdd"), CheckBox)
                Dim chkSel2 As CheckBox = DirectCast(gvRow.FindControl("chkEdit"), CheckBox)
                Dim chkSel3 As CheckBox = DirectCast(gvRow.FindControl("chkDelete"), CheckBox)
                'Dim chkSel4 As CheckBox = DirectCast(gvRow.FindControl("chkPrint"), CheckBox)
                Dim chkSel5 As CheckBox = DirectCast(gvRow.FindControl("chkApprove"), CheckBox)
                'Dim chkSel6 As CheckBox = DirectCast(gvRow.FindControl("chkUnApprove"), CheckBox)
                Dim chkSel7 As CheckBox = DirectCast(gvRow.FindControl("chkCancel"), CheckBox)
                If chkSel.Visible = True Then
                    chkSel.Checked = False
                End If
                If chkSel1.Visible = True Then
                    chkSel1.Checked = False
                End If
                If chkSel2.Visible = True Then
                    chkSel2.Checked = False
                End If
                If chkSel3.Visible = True Then
                    chkSel3.Checked = False
                End If
                'If chkSel4.Visible = True Then
                '    chkSel4.Checked = False
                'End If
                If chkSel5.Visible = True Then
                    chkSel5.Checked = False
                End If
                'If chkSel6.Visible = True Then
                '    chkSel6.Checked = False
                'End If
                If chkSel7.Visible = True Then
                    chkSel7.Checked = False
                End If
            Next

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class