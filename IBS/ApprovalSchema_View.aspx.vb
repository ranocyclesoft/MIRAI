Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Public Class ApprovalSchema_View
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim TotalPage As Integer
    Sub GetData()
        Try
            Dim cApprovalSchema As New ClsApprovalSchema
            cApprovalSchema.SearchTerm = " AND MASH.isActive = 1"
            cApprovalSchema.CurrentPage = ViewState("CurrentPage")
            cApprovalSchema.OrderTerm = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cApprovalSchema.RetrieveApprovalSchemas(dsData, strErrorMessage) Then
                For i As Integer = 0 To dsData.Tables(0).Rows.Count - 1
                    dsData.Tables(0).Rows(i).Item("Description_ApprovalSchemaHeader") = dsData.Tables(0).Rows(i).Item("Description_ApprovalSchemaHeader").ToString.Replace("[newline]", " ")
                Next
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
            Dim cApprovalSchema As New ClsApprovalSchema
            cApprovalSchema.SearchTerm = " AND MASH.isActive = 1"
            cApprovalSchema.CurrentPage = ViewState("CurrentPage")
            cApprovalSchema.strSearch1 = ViewState("Search1")
            cApprovalSchema.strSearch2 = ViewState("Search2")
            cApprovalSchema.OrderTerm = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cApprovalSchema.RetrieveApprovalSchemaSearch(dsData, strErrorMessage) Then
                For i As Integer = 0 To dsData.Tables(0).Rows.Count - 1
                    dsData.Tables(0).Rows(i).Item("Description_ApprovalSchemaHeader") = dsData.Tables(0).Rows(i).Item("Description_ApprovalSchemaHeader").ToString.Replace("[newline]", " ")
                Next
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

    Sub GetDataAllExport()
        Try
            Dim cApprovalSchema As New ClsApprovalSchema
            cApprovalSchema.SearchTerm = " AND isActive = 1"
            cApprovalSchema.CurrentPage = 0
            cApprovalSchema.OrderTerm = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cApprovalSchema.RetrieveApprovalSchemaXLS(dsData, strErrorMessage) Then
                For i As Integer = 0 To dsData.Tables(0).Rows.Count - 1
                    dsData.Tables(0).Rows(i).Item("Description_ApprovalSchemaHeader") = dsData.Tables(0).Rows(i).Item("Description_ApprovalSchemaHeader").ToString.Replace("[newline]", " ")
                Next
                For i As Integer = 4 To dsData.Tables(0).Columns.Count - 1
                    dsData.Tables(0).Columns.RemoveAt(4)
                Next
                dsData.Tables(0).Columns.RemoveAt(0)
                dsData.Tables(0).Columns(0).ColumnName = "Approval Schema Code"
                dsData.Tables(0).Columns(1).ColumnName = "Approval Schema Name"
                dsData.Tables(0).Columns(2).ColumnName = "Description"

                Dim filename As String = "ApprovalSchema.xls"
                Dim tw As System.IO.StringWriter = New System.IO.StringWriter()
                Dim hw As System.Web.UI.HtmlTextWriter = New System.Web.UI.HtmlTextWriter(tw)
                Dim dgGrid As DataGrid = New DataGrid()
                dgGrid.DataSource = dsData.Tables(0)
                dgGrid.DataBind()
                dgGrid.HeaderStyle.Font.Bold = True
                dgGrid.HeaderStyle.HorizontalAlign = HorizontalAlign.Center

                'Get the HTML for the control.
                dgGrid.RenderControl(hw)
                'Write the HTML back to the browser.
                'Response.ContentType = application/vnd.ms-excel;
                Response.ContentType = "application/vnd.ms-excel"
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + filename + "")
                Me.EnableViewState = False
                Response.Write(tw.ToString())
                Response.End()
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            Throw
        End Try
    End Sub
    Sub GetDataSearchAllExport()
        Try
            Dim cApprovalSchema As New ClsApprovalSchema
            cApprovalSchema.SearchTerm = " AND isActive = 1"
            cApprovalSchema.CurrentPage = 0
            cApprovalSchema.strSearch1 = ViewState("Search1")
            cApprovalSchema.strSearch2 = ViewState("Search2")
            cApprovalSchema.OrderTerm = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cApprovalSchema.RetrieveApprovalSchemaSearchXLS(dsData, strErrorMessage) Then
                For i As Integer = 0 To dsData.Tables(0).Rows.Count - 1
                    dsData.Tables(0).Rows(i).Item("Description_ApprovalSchemaHeader") = dsData.Tables(0).Rows(i).Item("Description_ApprovalSchemaHeader").ToString.Replace("[newline]", " ")
                Next
                For i As Integer = 4 To dsData.Tables(0).Columns.Count - 1
                    dsData.Tables(0).Columns.RemoveAt(4)
                Next
                dsData.Tables(0).Columns.RemoveAt(0)
                dsData.Tables(0).Columns(0).ColumnName = "Approval Schema Code"
                dsData.Tables(0).Columns(1).ColumnName = "Approval Schema Name"
                dsData.Tables(0).Columns(2).ColumnName = "Description"

                Dim filename As String = "ApprovalSchema.xls"
                Dim tw As System.IO.StringWriter = New System.IO.StringWriter()
                Dim hw As System.Web.UI.HtmlTextWriter = New System.Web.UI.HtmlTextWriter(tw)
                Dim dgGrid As DataGrid = New DataGrid()
                dgGrid.DataSource = dsData.Tables(0)
                dgGrid.DataBind()
                dgGrid.HeaderStyle.Font.Bold = True
                dgGrid.HeaderStyle.HorizontalAlign = HorizontalAlign.Center

                'Get the HTML for the control.
                dgGrid.RenderControl(hw)
                'Write the HTML back to the browser.
                'Response.ContentType = application/vnd.ms-excel;
                Response.ContentType = "application/vnd.ms-excel"
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + filename + "")
                Me.EnableViewState = False
                Response.Write(tw.ToString())
                Response.End()
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            Throw
        End Try
    End Sub

    'Sub GetDataSearchAllExport()
    '    Try
    '        Dim cApprovalSchema As New ClsApprovalSchema
    '        cApprovalSchema.SearchTerm = " AND isActive = 1"
    '        cApprovalSchema.CurrentPage = 0
    '        cApprovalSchema.strSearch1 = ViewState("Search1")
    '        cApprovalSchema.strSearch2 = ViewState("Search2")
    '        cApprovalSchema.OrderTerm = ViewState("SortColumn") & " " & ViewState("SortDirection")
    '        Dim dsData As New DataSet
    '        If cApprovalSchema.RetrieveApprovalSchemaSearchXLS(dsData, strErrorMessage) Then
    '            For i As Integer = 0 To dsData.Tables(0).Rows.Count - 1
    '                dsData.Tables(0).Rows(i).Item("Description_ApprovalSchemaHeader") = dsData.Tables(0).Rows(i).Item("Description_ApprovalSchemaHeader").ToString.Replace("[newline]", " ")
    '            Next
    '            For i As Integer = 4 To dsData.Tables(0).Columns.Count - 1
    '                dsData.Tables(0).Columns.RemoveAt(4)
    '            Next
    '            dsData.Tables(0).Columns.RemoveAt(0)
    '            dsData.Tables(0).Columns(0).ColumnName = "Approval Schema Code"
    '            dsData.Tables(0).Columns(1).ColumnName = "Approval Schema Name"
    '            dsData.Tables(0).Columns(2).ColumnName = "Description"

    '            Dim filename As String = "ApprovalSchema.xls"
    '            Dim tw As System.IO.StringWriter = New System.IO.StringWriter()
    '            Dim hw As System.Web.UI.HtmlTextWriter = New System.Web.UI.HtmlTextWriter(tw)
    '            Dim dgGrid As DataGrid = New DataGrid()
    '            dgGrid.DataSource = dsData.Tables(0)
    '            dgGrid.HeaderStyle.Font.Bold = True
    '            dgGrid.HeaderStyle.HorizontalAlign = HorizontalAlign.Center

    '            'Get the HTML for the control.
    '            dgGrid.RenderControl(hw)
    '            'Write the HTML back to the browser.
    '            'Response.ContentType = application/vnd.ms-excel;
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
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Dim cApprovalSchema As New ClsApprovalSchema
            Dim dsdata1 As New DataSet
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")

                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("Home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            cApprovalSchema.PICBy = Session("UserPK")
                            cApprovalSchema.PICDate = Date.Now
                            cApprovalSchema.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cApprovalSchema.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cApprovalSchema.CreateAccessTrail(strErrorMessage) Then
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
                ViewState("SortColumn") = "Code_ApprovalSchemaHeader"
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing Then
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
            Session("ApprovalSchema_Detail.Pk") = ""
            Session("ApprovalSchema_Detail.Pk") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("ApprovalSchema_Detail.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvData.RowDeleting
        Try
            gvData.SelectedIndex = e.RowIndex
            Session("ApprovalSchema_Delete.Pk") = ""
            Session("ApprovalSchema_Delete.Pk") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("ApprovalSchema_Delete.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvData.RowEditing
        Try
            gvData.SelectedIndex = e.NewEditIndex
            Session("ApprovalSchema_Edit.Pk") = ""
            Session("ApprovalSchema_Edit.Pk") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("ApprovalSchema_Edit.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnSearch.Click
        Try
            ViewState("Search1") = txtCodeSearch.Text
            ViewState("Search2") = txtNameSearch.Text
            ViewState("CurrentPage") = 1
            txtCurrentPage.Text = ViewState("CurrentPage")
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnFirst_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnFirst.Click
        Try
            ViewState("CurrentPage") = 1
            txtCurrentPage.Text = ViewState("CurrentPage")
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnPrevious_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnPrevious.Click
        Try
            ViewState("CurrentPage") = ViewState("CurrentPage") - 1
            If ViewState("CurrentPage") < 1 Then ViewState("CurrentPage") = 1
            txtCurrentPage.Text = ViewState("CurrentPage")
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnNext_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnNext.Click
        Try
            ViewState("CurrentPage") = ViewState("CurrentPage") + 1
            If ViewState("CurrentPage") > ViewState("TotalPage") Then ViewState("CurrentPage") = ViewState("TotalPage")
            txtCurrentPage.Text = ViewState("CurrentPage")
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnLast_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnLast.Click
        Try
            ViewState("CurrentPage") = ViewState("TotalPage")
            txtCurrentPage.Text = ViewState("CurrentPage")
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnGo_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnGo.Click
        Try
            If Not IsNumeric(txtCurrentPage.Text) Then
                Throw New Exception("Page Number Must Be Numeric Only")
            End If

            ViewState("CurrentPage") = txtCurrentPage.Text
            If ViewState("CurrentPage") > ViewState("TotalPage") Then ViewState("CurrentPage") = ViewState("TotalPage")
            If ViewState("CurrentPage") < 1 Then ViewState("CurrentPage") = 1
            txtCurrentPage.Text = ViewState("CurrentPage")
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing Then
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
        Response.Redirect("ApprovalSchema_Add.aspx")
    End Sub

    Protected Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtCodeSearch.Text = ""
        txtNameSearch.Text = ""
        ViewState("Search1") = ""
        ViewState("Search2") = ""
        GetData()
    End Sub

    Protected Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        Try
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing Then
                GetDataAllExport()
            Else
                GetDataSearchAllExport()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class