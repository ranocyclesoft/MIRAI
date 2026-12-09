Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Public Class MutationOut_View
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim TotalPage As Integer
    Sub GetDataSearch()
        Try
            Dim cMutationInOut As New ClsMutationInOut
            cMutationInOut.SearchTermMutationInOut = " AND a.isActive = 1"
            cMutationInOut.CurrentPageMutationInOut = ViewState("CurrentPage")
            cMutationInOut.strSearch1MutationInOut = ViewState("Search1")
            cMutationInOut.strSearch2MutationInOut = ViewState("Search2")
            cMutationInOut.strSearch3MutationInOut = ViewState("Search3")
            cMutationInOut.OrderTermMutationInOut = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cMutationInOut.RetrieveMutationInOutSearch(dsData, strErrorMessage) Then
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

    Sub GetData()
        Try
            Dim cMutationInOut As New ClsMutationInOut
            cMutationInOut.SearchTermMutationInOut = " AND a.isActive = 1"
            cMutationInOut.CurrentPageMutationInOut = ViewState("CurrentPage")
            cMutationInOut.OrderTermMutationInOut = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cMutationInOut.RetrieveMutationInOut(dsData, strErrorMessage) Then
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
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Dim cMutationInOut As New ClsMutationInOut
            Dim dsdata1 As New DataSet
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")

                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            cMutationInOut.PICByMutationInOut = Session("UserPK")
                            cMutationInOut.PICDateMutationInOut = Date.Now
                            cMutationInOut.PageMutationInOut = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cMutationInOut.DescriptionMutationInOut = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cMutationInOut.CreateAccessTrailMutationInOut(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            If Not Row.Item("isAdd_GroupAccess") Then btnNew.Visible = False
                            If Not Row.Item("isEdit_GroupAccess") Then gvData.Columns(11).Visible = False And gvData.Columns(13).Visible = False
                            If Not Row.Item("isDelete_GroupAccess") Then gvData.Columns(12).Visible = False And gvData.Columns(13).Visible = False
                        End If
                    End If
                Next
            Else
                Response.Redirect("default.aspx")
            End If

            If Not Page.IsPostBack Then
                ViewState("CurrentPage") = 1
                txtCurrentPage.Text = "1"
                ViewState("SortColumn") = "MutationInOutDate"
                ViewState("SortDirection") = "DESC"
                GetData()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_PageIndexChanging(sender As Object, e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvData.PageIndexChanging
        Try
            gvData.PageIndex = e.NewPageIndex
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_SelectedIndexChanging(sender As Object, e As System.Web.UI.WebControls.GridViewSelectEventArgs) Handles gvData.SelectedIndexChanging
        Try
            gvData.SelectedIndex = e.NewSelectedIndex
            Session("MutationOutDetail.Code") = ""
            Session("MutationOutDetail.Code") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("MutationOut_Detail.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowDeleting(sender As Object, e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvData.RowDeleting
        Try
            gvData.SelectedIndex = e.RowIndex
            Session("MutationOutDelete.Code") = ""
            Session("MutationOutDelete.Code") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("MutationOut_Delete.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowEditing(sender As Object, e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvData.RowEditing
        Try
            gvData.SelectedIndex = e.NewEditIndex
            Session("MutationOutEdit.Code") = ""
            Session("MutationOutEdit.Code") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("MutationOut_Edit.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvData_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvData.RowCommand
        Try
            If e.CommandName.Equals("Send") Then
                gvData.SelectedIndex = e.CommandArgument
                Session("MutationOutSend.Code") = ""
                Session("MutationOutSend.Code") = gvData.SelectedDataKey.Item(0)

                Response.Redirect("MutationOut_Send.aspx")
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try
            ViewState("Search1") = txtIDSearch.Text
            ViewState("Search2") = txtDateStartSearch.Text
            ViewState("Search3") = txtDateEndSearch.Text
            ViewState("CurrentPage") = 1
            txtCurrentPage.Text = ViewState("CurrentPage")
            gvData.PageIndex = 0
            GetDataSearch()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_Sorting(sender As Object, e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvData.Sorting
        Try
            If String.Compare(ViewState("SortColumn"), e.SortExpression) = 0 Then
                If ViewState("SortDirection") = "ASC" Then ViewState("SortDirection") = "DESC" Else ViewState("SortDirection") = "ASC"
            End If
            ViewState("SortColumn") = e.SortExpression
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnFirst_Click(sender As Object, e As EventArgs) Handles btnFirst.Click
        Try
            ViewState("CurrentPage") = 1
            txtCurrentPage.Text = ViewState("CurrentPage")
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnPrevious_Click(sender As Object, e As EventArgs) Handles btnPrevious.Click
        Try
            ViewState("CurrentPage") = ViewState("CurrentPage") - 1
            If ViewState("CurrentPage") < 1 Then ViewState("CurrentPage") = 1
            txtCurrentPage.Text = ViewState("CurrentPage")
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        Try
            ViewState("CurrentPage") = ViewState("CurrentPage") + 1
            If ViewState("CurrentPage") > ViewState("TotalPage") Then ViewState("CurrentPage") = ViewState("TotalPage")
            txtCurrentPage.Text = ViewState("CurrentPage")
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnLast_Click(sender As Object, e As EventArgs) Handles btnLast.Click
        Try
            ViewState("CurrentPage") = ViewState("TotalPage")
            txtCurrentPage.Text = ViewState("CurrentPage")
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnGo_Click(sender As Object, e As EventArgs) Handles btnGo.Click
        Try
            If Not IsNumeric(txtCurrentPage.Text) Then
                Throw New Exception("Page Number Must Be Numeric Only")
            End If

            ViewState("CurrentPage") = txtCurrentPage.Text
            If ViewState("CurrentPage") > ViewState("TotalPage") Then ViewState("CurrentPage") = ViewState("TotalPage")
            If ViewState("CurrentPage") < 1 Then ViewState("CurrentPage") = 1
            txtCurrentPage.Text = ViewState("CurrentPage")
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Response.Redirect("MutationOut_Add.aspx")
    End Sub

    Protected Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtIDSearch.Text = ""
        txtDateStartSearch.Text = ""
        txtDateEndSearch.Text = ""
        ViewState("Search1") = ""
        ViewState("Search2") = ""
        ViewState("Search3") = ""
        GetData()
    End Sub

    Protected Sub gvData_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvData.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.DataRow Then
                If e.Row.Cells(8).Text = "Full Approved" Or e.Row.Cells(8).Text = "Rejected" Or e.Row.Cells(8).Text = "In Approval" Then
                    e.Row.Cells(11).Enabled = False
                    e.Row.Cells(12).Enabled = False
                End If
            End If
            If e.Row.RowType = DataControlRowType.DataRow Then
                If e.Row.Cells(8).Text = "Pending" Or e.Row.Cells(8).Text = "Rejected" Or e.Row.Cells(8).Text = "In Approval" Or e.Row.Cells(8).Text = "Open Submit" Or e.Row.Cells(8).Text = "Re-Submit" Then
                    e.Row.Cells(13).Enabled = False
                End If
            End If
            If e.Row.RowType = DataControlRowType.DataRow Then
                If e.Row.Cells(7).Text = "Send" Or e.Row.Cells(7).Text = "Received" Then
                    e.Row.Cells(13).Enabled = False
                End If
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        Finally

        End Try
    End Sub
End Class