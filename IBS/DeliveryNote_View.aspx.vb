Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class DeliveryNote_View
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim TotalPage As Integer

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Dim cDeliveryNote As New clsExpedisi
            Dim dsData1 As New DataSet
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            Session("CurrentURL") = HttpContext.Current.Request.Url.AbsolutePath

                            btnBrowseCustomer.Attributes.Add(
                                "onclick", "javascript:return OpenPopupCustomer('" & hfCustomer.ClientID & "','" & txtCustomer.ClientID & "')")
                            txtCustomer.Attributes.Add("readonly", "readonly")

                            btnBrowseDestination.Attributes.Add(
                                "onclick", "javascript:return OpenPopupDestination('" & hfDestination.ClientID & "','" & txtDestination.ClientID & "')")
                            txtDestination.Attributes.Add("readonly", "readonly")

                            hfCustomer.Value = 0
                            hfDestination.Value = 0

                            Dim cAuditTrail As New clsExpedisi
                            cAuditTrail.TypeDeliveryDeliveryNote = "Accessing Page"
                            cAuditTrail.Fk_CreatorUser_DNH = Session("UserPK")
                            cAuditTrail.CreatorDate_DNH = Date.Now
                            cAuditTrail.PageDeliveryNote = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionAuditDN = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailDeliveryNote(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If
                        End If
                    End If
                Next
            Else
                Response.Redirect("default.aspx")
            End If

            If Not Page.IsPostBack Then
                ViewState("CurrentPage") = 1
                txtCurrentPage.Text = "1"
                ViewState("SortColumn") = "DeliveryNoteCode"
                ViewState("SortDirection") = "DESC"
                GetData()
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub

    Sub GetData()
        Try
            Dim cGetData As New clsExpedisi
            cGetData.SearchTerm_DN = " AND a.isActive = 1 "
            cGetData.CurrentPage_DN = ViewState("CurrentPage")
            cGetData.OrderTerm_DN = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cGetData.RetrieveDeliveryNote_All(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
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

    Protected Sub gvData_SelectedIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSelectEventArgs) Handles gvData.SelectedIndexChanging
        Try
            gvData.SelectedIndex = e.NewSelectedIndex
            Session("DeiveryNoteCode.Code") = ""
            Session("DeliveryNoteCode.Code") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("DeliveryNote_Detail.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvData.RowEditing
        Try
            gvData.SelectedIndex = e.NewEditIndex
            Session("DeiveryNoteCode.Code") = ""
            Session("DeliveryNoteCode.Code") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("DeliveryNote_Edit.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvData.RowDeleting
        Try
            gvData.SelectedIndex = e.RowIndex
            Session("DeliveryNoteCode.Code") = ""
            Session("DeliveryNoteCode.Code") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("DeliveryNote_Delete.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvData.RowDataBound
        'Try
        '    If e.Row.RowType = DataControlRowType.DataRow Then
        '        Dim dattime1 As Date = e.Row.Cells(2).Text
        '        Dim dattime2 As Date = Date.Now

        '        If e.Row.Cells(5).Text = "Full Approved" And DateDiff(DateInterval.Month, dattime2, dattime1) >= 6 Then
        '            e.Row.Cells(10).Enabled = False
        '            e.Row.Cells(11).Enabled = False
        '            e.Row.Cells(12).Enabled = False

        '            If e.Row.Cells(7).Text <> "&nbsp;" Or e.Row.Cells(8).Text <> "&nbsp;" Then
        '                e.Row.Cells(10).Enabled = False
        '                e.Row.Cells(11).Enabled = False
        '                e.Row.Cells(12).Enabled = False
        '                e.Row.Cells(13).Enabled = False
        '            End If

        '        ElseIf e.Row.Cells(5).Text = "Pending" Then
        '            e.Row.Cells(11).Enabled = False
        '            e.Row.Cells(13).Enabled = False

        '            If e.Row.Cells(7).Text <> "&nbsp;" Or e.Row.Cells(8).Text <> "&nbsp;" Then
        '                e.Row.Cells(10).Enabled = False
        '                e.Row.Cells(11).Enabled = False
        '                e.Row.Cells(12).Enabled = False
        '                e.Row.Cells(13).Enabled = False
        '            End If

        '        ElseIf e.Row.Cells(5).Text = "Open Submit" Or e.Row.Cells(5).Text = "Re-Submit" Then
        '            e.Row.Cells(12).Enabled = False
        '            e.Row.Cells(13).Enabled = False

        '            If e.Row.Cells(7).Text <> "&nbsp;" Or e.Row.Cells(8).Text <> "&nbsp;" Then
        '                e.Row.Cells(10).Enabled = False
        '                e.Row.Cells(11).Enabled = False
        '                e.Row.Cells(12).Enabled = False
        '                e.Row.Cells(13).Enabled = False
        '            End If

        '        ElseIf e.Row.Cells(5).Text = "Rejected" Then
        '            e.Row.Cells(10).Enabled = False
        '            e.Row.Cells(11).Enabled = False
        '            e.Row.Cells(12).Enabled = False
        '            e.Row.Cells(13).Enabled = False

        '        ElseIf e.Row.Cells(5).Text = "In Approval" Then
        '            e.Row.Cells(10).Enabled = False
        '            e.Row.Cells(11).Enabled = False
        '            e.Row.Cells(13).Enabled = False

        '            If e.Row.Cells(7).Text <> "&nbsp;" Or e.Row.Cells(8).Text <> "&nbsp;" Then
        '                e.Row.Cells(10).Enabled = False
        '                e.Row.Cells(11).Enabled = False
        '                e.Row.Cells(12).Enabled = False
        '                e.Row.Cells(13).Enabled = False
        '            End If

        '        ElseIf e.Row.Cells(5).Text = "Full Approved" And DateDiff(DateInterval.Month, dattime2, dattime1) < 6 Then
        '            e.Row.Cells(10).Enabled = True
        '            e.Row.Cells(11).Enabled = True
        '            If e.Row.Cells(7).Text <> "&nbsp;" Or e.Row.Cells(8).Text <> "&nbsp;" Then
        '                e.Row.Cells(10).Enabled = False
        '                e.Row.Cells(11).Enabled = False
        '                e.Row.Cells(12).Enabled = False
        '                e.Row.Cells(13).Enabled = False
        '            End If
        '        End If

        '    End If
        'Catch ex As Exception
        '    cvErrorMessage.IsValid = False
        '    cvErrorMessage.ErrorMessage = ex.Message
        'End Try
    End Sub

    Protected Sub btnNew_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnNew.Click
        Response.Redirect("DeliveryNote_Add.aspx")
    End Sub

    Protected Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtDeliveryNoteStartDate.Text = ""
        txtDeliveryNoteEndDate.Text = ""
        txtDestination.Text = ""
        txtCustomer.Text = ""

        GetData()
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try

            ViewState("Search1") = txtDeliveryNoteStartDate.Text
            ViewState("Search2") = txtDeliveryNoteEndDate.Text
            ViewState("Search3") = hfCustomer.Value
            ViewState("Search4") = hfDestination.Value

            ViewState("CurrentPage") = 1
            txtCurrentPage.Text = ViewState("CurrentPage")
            gvData.PageIndex = 0
            GetDataSearch()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Sub GetDataSearch()
        'code getsearch
        Try
            Dim cGetData As New clsExpedisi
            cGetData.SearchTerm_DN = " AND a.isActive = 1 "
            cGetData.CurrentPage_DN = ViewState("CurrentPage")
            cGetData.OrderTerm_DN = ViewState("SortColumn") & " " & ViewState("SortDirection")
            cGetData.Search1DN = ViewState("Search1")
            cGetData.Search2DN = ViewState("Search2")
            cGetData.Search3DN = ViewState("Search3")
            cGetData.Search4DN = ViewState("Search4")
            Dim dsData As New DataSet
            If cGetData.RetrieveDeliveryNote_AllBySearch(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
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

    'paging start
    Protected Sub btnFirst_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnFirst.Click
        Try
            ViewState("CurrentPage") = 1
            txtCurrentPage.Text = ViewState("CurrentPage")
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing Then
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing Then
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing Then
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing Then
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    'paging end

    Protected Sub gvData_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvData.Sorting
        Try
            If String.Compare(ViewState("SortColumn"), e.SortExpression) = 0 Then
                If ViewState("SortDirection") = "ASC" Then ViewState("SortDirection") = "DESC" Else ViewState("SortDirection") = "ASC"
            End If
            ViewState("SortColumn") = e.SortExpression
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvData.RowCommand
        Try
            If e.CommandName.Equals("Close") Then
                gvData.SelectedIndex = e.CommandArgument
                Session("DeliveryNoteClose.Code") = ""
                Session("DeliveryNoteClose.Code") = gvData.SelectedDataKey.Item(0)
                Response.Redirect("DeliveryNote_Close.aspx")

            ElseIf e.CommandName.Equals("Cancel") Then
                gvData.SelectedIndex = e.CommandArgument
                Session("DeliveryNoteCancel.Code") = ""
                Session("DeliveryNoteCancel.Code") = gvData.SelectedDataKey.Item(0)
                Response.Redirect("DeliveryNote_Cancel.aspx")

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

End Class