Imports System.IO
Public Class RejectAnalysis_View
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim TotalPage As Integer
    Sub GetDataSearch()
        Try
            Dim cRejectAnalysis As New ClsMaxfoss.ClsQC
            cRejectAnalysis.SearchTermRejectAnalysis = " AND a.isActive = 1"
            cRejectAnalysis.CurrentPageRejectAnalysis = ViewState("CurrentPage")
            cRejectAnalysis.strSearch1RejectAnalysis = ViewState("Search1")
            cRejectAnalysis.strSearch2RejectAnalysis = ViewState("Search2")
            cRejectAnalysis.strSearch3RejectAnalysis = ViewState("Search3")
            cRejectAnalysis.OrderTermRejectAnalysis = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cRejectAnalysis.RetrieveRejectAnalysisSearch(dsData, strErrorMessage) Then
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
    'Sub GetDataAllExport()
    '    Try
    '        Dim cRejectAnalysis As New ClsMaxfoss.ClsQC
    '        cRejectAnalysis.SearchTermRejectAnalysis = " AND isActive = 1"
    '        cRejectAnalysis.CurrentPageRejectAnalysis = 0
    '        cRejectAnalysis.OrderTermRejectAnalysis = ViewState("SortColumn") & " " & ViewState("SortDirection")
    '        Dim dsData As New DataSet
    '        If cRejectAnalysis.RetrieveRejectAnalysis(dsData, strErrorMessage) Then
    '            'For i As Integer = 0 To dsData.Tables(0).Rows.Count - 1
    '            '    dsData.Tables(0).Rows(i).Item("Description") = dsData.Tables(0).Rows(i).Item("Description").ToString.Replace("[newline]", " ")
    '            'Next
    '            For i As Integer = 4 To dsData.Tables(0).Columns.Count - 1
    '                dsData.Tables(0).Columns.RemoveAt(4)
    '            Next
    '            dsData.Tables(0).Columns.RemoveAt(0)
    '            dsData.Tables(0).Columns(0).ColumnName = "Customer Code"
    '            dsData.Tables(0).Columns(1).ColumnName = "Name"
    '            dsData.Tables(0).Columns(2).ColumnName = "Description"

    '            Dim filename As String = "Customer.xls"
    '            Dim tw As System.IO.StringWriter = New System.IO.StringWriter()
    '            Dim hw As System.Web.UI.HtmlTextWriter = New System.Web.UI.HtmlTextWriter(tw)
    '            Dim dgGrid As DataGrid = New DataGrid()
    '            dgGrid.DataSource = dsData.Tables(0)
    '            dgGrid.DataBind()
    '            dgGrid.HeaderStyle.Font.Bold = True
    '            dgGrid.HeaderStyle.HorizontalAlign = HorizontalAlign.Center

    '            dgGrid.RenderControl(hw)
    '            Response.ContentType = "application/vnd.ms-excel"
    '            Response.AppendHeader("Content-Disposition", "attachment; filename=" + filename + "")
    '            Me.EnableViewState = False
    '            Response.Write(tw.ToString())
    '            Response.End()
    '        Else
    '            Throw New Exception(strErrorMessage)
    '        End If
    '    Catch ex As Exception
    '        Throw
    '    End Try
    'End Sub

    'Sub GetDataSearchAllExport()
    '    Try
    '        Dim cCustomer As New ClsMaxfoss.clsSales
    '        cCustomer.SearchTermCust = " AND isActive = 1"
    '        cCustomer.CurrentPageCust = 0
    '        cCustomer.strSearch1Cust = ViewState("Search1")
    '        cCustomer.strSearch2Cust = ViewState("Search2")
    '        cCustomer.OrderTermCust = ViewState("SortColumn") & " " & ViewState("SortDirection")

    '        Dim dsData As New DataSet
    '        If cCustomer.RetrieveCustomerSearch(dsData, strErrorMessage) Then
    '            For i As Integer = 0 To dsData.Tables(0).Rows.Count - 1
    '                dsData.Tables(0).Rows(i).Item("Description") = dsData.Tables(0).Rows(i).Item("Description").ToString.Replace("[newline]", " ")
    '            Next
    '            For i As Integer = 4 To dsData.Tables(0).Columns.Count - 1
    '                dsData.Tables(0).Columns.RemoveAt(4)
    '            Next
    '            dsData.Tables(0).Columns.RemoveAt(0)
    '            dsData.Tables(0).Columns(0).ColumnName = "Customer Code"
    '            dsData.Tables(0).Columns(1).ColumnName = "Name"
    '            dsData.Tables(0).Columns(2).ColumnName = "Description"

    '            Dim filename As String = "Customer.xls"
    '            Dim tw As System.IO.StringWriter = New System.IO.StringWriter()
    '            Dim hw As System.Web.UI.HtmlTextWriter = New System.Web.UI.HtmlTextWriter(tw)
    '            Dim dgGrid As DataGrid = New DataGrid()
    '            dgGrid.DataSource = dsData.Tables(0)
    '            dgGrid.DataBind()
    '            dgGrid.HeaderStyle.Font.Bold = True
    '            dgGrid.HeaderStyle.HorizontalAlign = HorizontalAlign.Center

    '            dgGrid.RenderControl(hw)
    '            Response.ContentType = "application/vnd.ms-excel"
    '            Response.AppendHeader("Content-Disposition", "attachment; filename=" + filename + "")
    '            Me.EnableViewState = False
    '            Response.Write(tw.ToString())
    '            Response.End()
    '        Else
    '            Throw New Exception(strErrorMessage)
    '        End If
    '    Catch ex As Exception
    '        Throw
    '    End Try
    'End Sub
    Sub GetData()
        Try
            Dim cRejectAnalysis As New ClsMaxfoss.ClsQC
            cRejectAnalysis.SearchTermRejectAnalysis = " AND a.isActive = 1"
            cRejectAnalysis.CurrentPageRejectAnalysis = ViewState("CurrentPage")
            cRejectAnalysis.OrderTermRejectAnalysis = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cRejectAnalysis.RetrieveRejectAnalysis(dsData, strErrorMessage) Then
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
            Dim cRejectAnalysis As New ClsMaxfoss.ClsQC
            Dim dsdata1 As New DataSet
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")

                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            cRejectAnalysis.PICByRejectAnalysis = Session("UserPK")
                            cRejectAnalysis.PICDateRejectAnalysis = Date.Now
                            cRejectAnalysis.PageRejectAnalysis = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cRejectAnalysis.DescriptionRejectAnalysis = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cRejectAnalysis.CreateAccessTrailRejectAnalysis(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            If Not Row.Item("isAdd_GroupAccess") Then btnNew.Visible = False
                            If Not Row.Item("isEdit_GroupAccess") Then gvData.Columns(9).Visible = False
                            If Not Row.Item("isDelete_GroupAccess") Then gvData.Columns(10).Visible = False
                        End If
                    End If
                Next
            Else
                Response.Redirect("default.aspx")
            End If

            If Not Page.IsPostBack Then
                ViewState("CurrentPage") = 1
                txtCurrentPage.Text = "1"
                ViewState("SortColumn") = "RejectAnalysisCode"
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
            Session("RejectAnalysisDetail.Pk") = ""
            Session("RejectAnalysisDetail.Pk") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("RejectAnalysis_Detail.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowDeleting(sender As Object, e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvData.RowDeleting
        Try
            gvData.SelectedIndex = e.RowIndex
            Session("RejectAnalysisDelete.Pk") = ""
            Session("RejectAnalysisDelete.Pk") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("RejectAnalysis_Delete.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowEditing(sender As Object, e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvData.RowEditing
        Try
            gvData.SelectedIndex = e.NewEditIndex
            Session("RejectAnalysisEdit.Pk") = ""
            Session("RejectAnalysisEdit.Pk") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("RejectAnalysis_Edit.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try
            ViewState("Search1") = txtRejectCode.Text
            ViewState("Search2") = txtCodeSearch.Text
            ViewState("Search3") = txtNameSearch.Text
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
        Response.Redirect("RejectAnalysis_Add.aspx")
    End Sub

    Protected Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtNameSearch.Text = ""
        txtCodeSearch.Text = ""
        txtRejectCode.Text = ""
        ViewState("Search1") = ""
        ViewState("Search2") = ""
        ViewState("Search3") = ""
        GetData()
    End Sub

    'Protected Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
    '    Try
    '        If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing Then
    '            GetDataAllExport()
    '        Else
    '            GetDataSearchAllExport()
    '        End If
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub
    Protected Sub gvData_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvData.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.DataRow Then
                If e.Row.Cells(5).Text = "Full Approved" Or e.Row.Cells(5).Text = "Rejected" Or e.Row.Cells(5).Text = "In Approval" Then
                    e.Row.Cells(8).Enabled = False
                    e.Row.Cells(9).Enabled = False
                End If
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class