Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class Holiday_View
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim TotalPage As Integer

    Sub GetData()
        Try
            Dim cHoliday As New clsHRD
            cHoliday.SearchTerm = " AND isActive = 1"
            cHoliday.CurrentPage = ViewState("CurrentPage")
            cHoliday.OrderTerm = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cHoliday.RetrieveHolidayView(dsData, strErrorMessage) Then
                For i As Integer = 0 To dsData.Tables(0).Rows.Count - 1
                    dsData.Tables(0).Rows(i).Item("Description") = dsData.Tables(0).Rows(i).Item("Description").ToString.Replace("[newline]", " ")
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
            Dim cHoliday As New clsHRD
            cHoliday.SearchTerm = " AND isActive = 1"
            cHoliday.CurrentPage = ViewState("CurrentPage")
            cHoliday.strSearch1 = ViewState("Search1")
            cHoliday.strSearch2 = ViewState("Search2")
            cHoliday.OrderTerm = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cHoliday.RetrieveHolidayViewSearch(dsData, strErrorMessage) Then
                For i As Integer = 0 To dsData.Tables(0).Rows.Count - 1
                    dsData.Tables(0).Rows(i).Item("Description") = dsData.Tables(0).Rows(i).Item("Description").ToString.Replace("[newline]", " ")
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
            Dim cHoliday As New clsHRD
            cHoliday.SearchTerm = " AND isActive = 1"
            cHoliday.CurrentPage = 0
            cHoliday.OrderTerm = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cHoliday.RetrieveHolidayViewXLS(dsData, strErrorMessage) Then
                For i As Integer = 0 To dsData.Tables(0).Rows.Count - 1
                    dsData.Tables(0).Rows(i).Item("Description") = dsData.Tables(0).Rows(i).Item("Description").ToString.Replace("[newline]", " ")
                    dsData.Tables(0).Rows(i).Item("HolidayCode") = IIf(dsData.Tables(0).Rows(i).Item("HolidayCode").ToString.Substring(0, 1) = 0, "'" + dsData.Tables(0).Rows(i).Item("HolidayCode").ToString, dsData.Tables(0).Rows(i).Item("HolidayCode").ToString)


                Next
                For i As Integer = 6 To dsData.Tables(0).Columns.Count - 1
                    dsData.Tables(0).Columns.RemoveAt(6)
                Next
                dsData.Tables(0).Columns.RemoveAt(0)
                dsData.Tables(0).Columns(0).ColumnName = "Holiday Code"
                dsData.Tables(0).Columns(1).ColumnName = "Holiday Name"
                dsData.Tables(0).Columns(2).ColumnName = "Holiday Date"
                dsData.Tables(0).Columns(3).ColumnName = "Mass Leave"

                dsData.Tables(0).Columns(4).ColumnName = "Description"


                Dim filename As String = "Holiday.xls"
                Dim tw As System.IO.StringWriter = New System.IO.StringWriter()
                Dim hw As System.Web.UI.HtmlTextWriter = New System.Web.UI.HtmlTextWriter(tw)
                Dim dgGrid As DataGrid = New DataGrid()
                dgGrid.DataSource = dsData.Tables(0)
                dgGrid.DataBind()
                dgGrid.HeaderStyle.Font.Bold = True
                dgGrid.HeaderStyle.HorizontalAlign = HorizontalAlign.Center
                dgGrid.RenderControl(hw)


                Response.ContentType = "application/vnd.ms-excel"


                Response.AppendHeader("Content-Disposition", "attachment; filename=" + filename + "")
                Me.EnableViewState = False
                Response.Write(tw.ToString())
                Response.End()

                Dim cAuditTrail As New clsHRD
                cAuditTrail.Type = "Export Data"
                cAuditTrail.PICBy = Session("UserPK")
                cAuditTrail.PICDate = Date.Now
                cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.Description = "Export Data Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & ""
                If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            Throw
        End Try
    End Sub


    Sub GetDataSearchAllExport()
        Try
            Dim cHoliday As New clsHRD
            cHoliday.SearchTerm = " And isActive = 1"
            cHoliday.CurrentPage = 0
            cHoliday.strSearch1 = ViewState("Search1")
            cHoliday.strSearch2 = ViewState("Search2")
            cHoliday.OrderTerm = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cHoliday.RetrieveHolidayViewXLS(dsData, strErrorMessage) Then
                For i As Integer = 0 To dsData.Tables(0).Rows.Count - 1
                    dsData.Tables(0).Rows(i).Item("Description") = dsData.Tables(0).Rows(i).Item("Description").ToString.Replace("[newline]", " ")
                Next
                For i As Integer = 6 To dsData.Tables(0).Columns.Count - 1
                    dsData.Tables(0).Columns.RemoveAt(6)
                Next
                dsData.Tables(0).Columns.RemoveAt(0)
                dsData.Tables(0).Columns(0).ColumnName = "Holiday Code"
                dsData.Tables(0).Columns(1).ColumnName = "Holiday Name"
                dsData.Tables(0).Columns(2).ColumnName = "Holiday Date"
                dsData.Tables(0).Columns(3).ColumnName = "Mass Leave"

                dsData.Tables(0).Columns(4).ColumnName = "Description"

                Dim filename As String = "Holiday.xls"
                Dim tw As System.IO.StringWriter = New System.IO.StringWriter()
                Dim hw As System.Web.UI.HtmlTextWriter = New System.Web.UI.HtmlTextWriter(tw)
                Dim dgGrid As DataGrid = New DataGrid()
                dgGrid.DataSource = dsData.Tables(0)
                dgGrid.DataBind()
                dgGrid.HeaderStyle.Font.Bold = True
                dgGrid.HeaderStyle.HorizontalAlign = HorizontalAlign.Center

                dgGrid.RenderControl(hw)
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



    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICBy = Session("UserPK")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            If Not Row.Item("isAdd_GroupAccess") Then btnNew.Visible = False
                            If Not Row.Item("isEdit_GroupAccess") Then gvData.Columns(6).Visible = False
                            If Not Row.Item("isDelete_GroupAccess") Then gvData.Columns(7).Visible = False
                        End If
                    End If
                Next
            Else
                Response.Redirect("default.aspx")
            End If

            If Not Page.IsPostBack Then
                ViewState("CurrentPage") = 1
                txtCurrentPage.Text = "1"
                ViewState("SortColumn") = "HolidayCode"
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
            Session("Holiday_Detail.Pk") = ""
            Session("Holiday_Detail.Pk") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("Holiday_Detail.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    Protected Sub gvData_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvData.RowDeleting
        Try
            gvData.SelectedIndex = e.RowIndex
            Session("Holiday_Delete.Pk") = ""
            Session("Holiday_Delete.Pk") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("Holiday_Delete.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    Protected Sub gvData_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvData.RowEditing
        Try
            gvData.SelectedIndex = e.NewEditIndex
            Session("Holiday_Edit.Pk") = ""
            Session("Holiday_Edit.Pk") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("Holiday_Edit.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            ViewState("Search1") = txtCode.Text
            ViewState("Search2") = txtName.Text
            gvData.PageIndex = 1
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


    Protected Sub btnFirst_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnFirst.Click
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


    Protected Sub btnPrevious_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPrevious.Click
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

    Protected Sub btnNext_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnNext.Click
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

    Protected Sub btnLast_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLast.Click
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

    Protected Sub btnGo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGo.Click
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


    Protected Sub btnNew_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnNew.Click
        Response.Redirect("Holiday_Add.aspx")
    End Sub


    Protected Sub btnExport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExport.Click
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

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        txtName.Text = ""
        txtCode.Text = ""
        ViewState("Search1") = ""
        ViewState("Search2") = ""
        ViewState("Search3") = ""
        GetData()
    End Sub
End Class