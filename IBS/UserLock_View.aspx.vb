Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Partial Public Class UserLock_View
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim TotalPage As Integer

    Sub GetData()
        Try
            Dim cUser As New clsSecurity
            cUser.SearchTerm = " AND SU.isActive = 1"
            cUser.CurrentPage = ViewState("CurrentPage")
            cUser.OrderTerm = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cUser.RetrieveUserr(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                'dvData.Sort = ViewState("SortColumn") & " " & ViewState("SortDirection")
                gvData.DataSource = dvData
                gvData.DataBind()

                TotalPage = Math.Ceiling(dsData.Tables(1).Rows(0).Item("TotalRow") / 10)
                ViewState("TotalPage") = TotalPage
                lblTotalPage.Text = " of " & TotalPage
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            Throw
        End Try
    End Sub

    Sub GetDataSearch()
        Try
            Dim cUser As New ClsSecurity
            cUser.SearchTerm = " AND SU.isActive = 1"
            cUser.CurrentPage = ViewState("CurrentPage")
            cUser.strSearch1 = ViewState("Search1")
            cUser.strSearch2 = ViewState("Search2")
            'cUser.intSearch2 = ViewState("Search3")
            'cUser.intSearch3 = ViewState("Search4")
            cUser.OrderTerm = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cUser.RetrieveUserSearch(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                'dvData.Sort = ViewState("SortColumn") & " " & ViewState("SortDirection")
                gvData.DataSource = dvData
                gvData.DataBind()

                TotalPage = Math.Ceiling(dsData.Tables(1).Rows(0).Item("TotalRow") / 10)
                ViewState("TotalPage") = TotalPage
                lblTotalPage.Text = " of " & TotalPage
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            Throw
        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            btnBrowseUserGroupSearch.Attributes.Add("onclick", "javascript:return OpenPopupUserGroup('" & hfUserGroupSearch.ClientID & "','" & txtUserGroupSearch.ClientID & "')")
                            txtUserGroupSearch.Attributes.Add("readonly", "readonly")

                            Dim cAuditTrail As New clsSecurity
                            cAuditTrail.PICByAlternate = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            hfUserGroupSearch.Value = "0"

                            If Not Row.Item("isEdit_GroupAccess") Then gvData.Columns(8).Visible = False
                            If Not Row.Item("isEdit_GroupAccess") Then gvData.Columns(9).Visible = False
                        End If
                    End If
                Next
            Else
                Response.Redirect("default.aspx")
            End If

            If Not Page.IsPostBack Then
                ViewState("CurrentPage") = 1
                txtCurrentPage.Text = "1"
                ViewState("SortColumn") = "Username_User"
                ViewState("SortDirection") = "ASC"
                GetData()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvData.PageIndexChanging
        Try
            gvData.PageIndex = e.NewPageIndex
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing Then 'And ViewState("Search3") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_SelectedIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSelectEventArgs) Handles gvData.SelectedIndexChanging
        Try
            gvData.SelectedIndex = e.NewSelectedIndex
            Dim cUser As New ClsSecurity
            cUser.Pk = gvData.SelectedDataKey.Item(0)
            If cUser.EditUnLockLogin(strErrorMessage) Then
                If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing Then 'And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing Then
                    GetData()
                Else
                    GetDataSearch()
                End If
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvData.RowEditing
        Try
            gvData.SelectedIndex = e.NewEditIndex
            Dim cUser As New ClsSecurity
            cUser.Pk = gvData.SelectedDataKey.Item(0)
            If cUser.EditUnUseLogin(strErrorMessage) Then
                If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing Then 'And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing Then
                    GetData()
                Else
                    GetDataSearch()
                End If
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            ViewState("Search1") = txtIDSearch.Text
            ViewState("Search2") = hfUserGroupSearch.Value
            ViewState("CurrentPage") = 1
            txtCurrentPage.Text = ViewState("CurrentPage")
            'ViewState("Search2") = hfBranchSearch.Value
            'ViewState("Search3") = hfPositionSearch.Value
            gvData.PageIndex = 0
            GetDataSearch()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvData.Sorting
        Try
            If String.Compare(ViewState("SortColumn"), e.SortExpression) = 0 Then
                If ViewState("SortDirection") = "ASC" Then ViewState("SortDirection") = "DESC" Else ViewState("SortDirection") = "ASC"
            End If
            ViewState("SortColumn") = e.SortExpression
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing Then 'And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnFirst_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnFirst.Click
        Try
            ViewState("CurrentPage") = 1
            txtCurrentPage.Text = ViewState("CurrentPage")
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing Then 'And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnPrevious_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPrevious.Click
        Try
            ViewState("CurrentPage") = ViewState("CurrentPage") - 1
            If ViewState("CurrentPage") < 1 Then ViewState("CurrentPage") = 1
            txtCurrentPage.Text = ViewState("CurrentPage")
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing Then 'And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnNext_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnNext.Click
        Try
            ViewState("CurrentPage") = ViewState("CurrentPage") + 1
            If ViewState("CurrentPage") > ViewState("TotalPage") Then ViewState("CurrentPage") = ViewState("TotalPage")
            txtCurrentPage.Text = ViewState("CurrentPage")
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing Then 'And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnLast_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLast.Click
        Try
            ViewState("CurrentPage") = ViewState("TotalPage")
            txtCurrentPage.Text = ViewState("CurrentPage")
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing Then 'And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnGo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGo.Click
        Try
            If Not IsNumeric(txtCurrentPage.Text) Then
                Throw New Exception("Page Number Must Be Numeric Only")
            End If

            ViewState("CurrentPage") = txtCurrentPage.Text
            If ViewState("CurrentPage") > ViewState("TotalPage") Then ViewState("CurrentPage") = ViewState("TotalPage")
            If ViewState("CurrentPage") < 1 Then ViewState("CurrentPage") = 1
            txtCurrentPage.Text = ViewState("CurrentPage")
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing Then 'And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnClear.Click
        txtIDSearch.Text = ""
        txtUserGroupSearch.Text = ""
        hfUserGroupSearch.Value = 0
        ViewState("Search1") = ""
        ViewState("Search2") = ""
        GetData()

    End Sub

    Protected Sub gvData_SelectedIndexChanged(sender As Object, e As EventArgs) Handles gvData.SelectedIndexChanged

        Dim index As Integer
        index = gvData.SelectedIndex



    End Sub
    Protected Sub gvData_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "LockUnlock" Then
            Dim rowIndex As Integer = Convert.ToInt32(e.CommandArgument)
            Dim row As GridViewRow = gvData.Rows(rowIndex)
            Dim lnkID As LinkButton = DirectCast(row.FindControl("Redirect1"), LinkButton)
            Dim Pk_User As String = gvData.DataKeys(rowIndex).Values("Pk_User").ToString().Trim()
            If (lnkID.Text = "Disabled") Then
                EnabledDisabledUser(Pk_User, True)
                lnkID.Text = "Enabled"
            Else
                EnabledDisabledUser(Pk_User, False)
                lnkID.Text = "Disabled"
            End If

            Response.Redirect("UserLock_View.aspx")

        End If

        If e.CommandName = "IsNotUse" Then
            Dim rowIndex As Integer = Convert.ToInt32(e.CommandArgument)
            Dim row As GridViewRow = gvData.Rows(rowIndex)
            Dim lnkID2 As LinkButton = DirectCast(row.FindControl("Redirect2"), LinkButton)
            Dim Pk_User As String = gvData.DataKeys(rowIndex).Values("Pk_User").ToString().Trim()
            If (lnkID2.Text = "Set Not In Use") Then
                SetInUseOrNot(Pk_User, False)
                'lnkID2.Text = "Set In Use"
                'Else
                '    SetInUseOrNot(Pk_User, True)
                '    lnkID2.Text = "Set Not In Use"
            End If

            Response.Redirect("UserLock_View.aspx")

        End If

    End Sub
    Sub EnabledDisabledUser(PkUser As Int32, IsDisabled As Boolean)
        Try
            Dim cUser As New ClsSecurity
            cUser.Pk = PkUser
            cUser.PICBy = Session("UserPK")
            cUser.PICDate = Date.Now
            cUser.isDisabled = IsDisabled

            If cUser.EditLockUnlock(strErrorMessage) Then
                Dim cAuditTrail As New ClsSecurity
                cAuditTrail.Type = "Lock Unlock User"
                cAuditTrail.PICBy = Session("UserPK")
                cAuditTrail.PICDate = Date.Now
                cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.Description = "Lock User " & PkUser
                If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If


            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Sub SetInUseOrNot(PkUser As Int32, IsUse As Boolean)
        Try
            Dim cUser As New ClsSecurity
            cUser.Pk = PkUser
            cUser.PICBy = Session("UserPK")
            cUser.PICDate = Date.Now
            cUser.isInUsed = IsUse

            If cUser.EditIsInUse(strErrorMessage) Then
                Dim cAuditTrail As New ClsSecurity
                cAuditTrail.Type = "Is Not Use User"
                cAuditTrail.PICBy = Session("UserPK")
                cAuditTrail.PICDate = Date.Now
                cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.Description = "Is Not Use User " & PkUser
                If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If


            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim lnkID As LinkButton = DirectCast(e.Row.FindControl("Redirect1"), LinkButton)

            Dim row As DataRowView = e.Row.DataItem
            Dim isDisabledRow As Boolean = row("IsDisabled")
            If isDisabledRow = True Then
                lnkID.Text = "Enabled"
            Else
                lnkID.Text = "Disabled"
            End If

            Dim lnkID2 As LinkButton = DirectCast(e.Row.FindControl("Redirect2"), LinkButton)

            'Dim row2 As DataRowView = e.Row.DataItem
            Dim isInUseRow As Boolean = row("IsInUsed")
            If isInUseRow = True Then
                lnkID2.Text = "Is Not In Used"
            Else
                lnkID2.Text = "Is In Used"
            End If
        End If
    End Sub
End Class