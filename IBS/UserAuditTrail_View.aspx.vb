Imports System.IO
Imports ClsMaxfoss

Public Class UserAuditTrail_View
    Inherits System.Web.UI.Page

    Dim StrErrorMessage As String
    Dim TotalPage As Integer

    Private Function ChangeDateFormat(ByVal DatToConvert As String) As String
        Dim StrReturn As String = DatToConvert

        If String.IsNullOrEmpty(StrReturn) Then
            Return StrReturn
        Else
            Select Case StrReturn.Split("-")(1)
                Case "Jan"
                    StrReturn = StrReturn.Split("-")(2) & "-01-" & StrReturn.Split("-")(0)
                Case "Feb"
                    StrReturn = StrReturn.Split("-")(2) & "-02-" & StrReturn.Split("-")(0)
                Case "Mar"
                    StrReturn = StrReturn.Split("-")(2) & "-03-" & StrReturn.Split("-")(0)
                Case "Apr"
                    StrReturn = StrReturn.Split("-")(2) & "-04-" & StrReturn.Split("-")(0)
                Case "May"
                    StrReturn = StrReturn.Split("-")(2) & "-05-" & StrReturn.Split("-")(0)
                Case "Jun"
                    StrReturn = StrReturn.Split("-")(2) & "-06-" & StrReturn.Split("-")(0)
                Case "Jul"
                    StrReturn = StrReturn.Split("-")(2) & "-07-" & StrReturn.Split("-")(0)
                Case "Aug"
                    StrReturn = StrReturn.Split("-")(2) & "-08-" & StrReturn.Split("-")(0)
                Case "Sep"
                    StrReturn = StrReturn.Split("-")(2) & "-09-" & StrReturn.Split("-")(0)
                Case "Oct"
                    StrReturn = StrReturn.Split("-")(2) & "-10-" & StrReturn.Split("-")(0)
                Case "Nov"
                    StrReturn = StrReturn.Split("-")(2) & "-11-" & StrReturn.Split("-")(0)
                Case "Dec"
                    StrReturn = StrReturn.Split("-")(2) & "-12-" & StrReturn.Split("-")(0)
            End Select
        End If

        Return StrReturn
    End Function

    Sub GetData()
        Try
            Dim cAuditTrailAction As New clsSecurity
            cAuditTrailAction.SearchTerm = ""
            cAuditTrailAction.CurrentPage = ViewState("CurrentPage")
            cAuditTrailAction.OrderTerm = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cAuditTrailAction.RetrieveTrail(dsData, StrErrorMessage) Then
                For i As Integer = 0 To dsData.Tables(0).Rows.Count - 1
                    dsData.Tables(0).Rows(i).Item("Description_AuditTrail") = dsData.Tables(0).Rows(i).Item("Description_AuditTrail").ToString.Replace("[newline]", " ")
                Next
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                'dvData.Sort = ViewState("SortColumn") & " " & ViewState("SortDirection")
                gvData.DataSource = dvData
                gvData.DataBind()

                TotalPage = Math.Ceiling(dsData.Tables(1).Rows(0).Item("TotalRow") / 10)
                ViewState("TotalPage") = TotalPage
                lblTotalPage.Text = " of " & TotalPage
            Else
                Throw New Exception(StrErrorMessage)
            End If
        Catch ex As Exception
            Throw
        End Try
    End Sub

    Sub GetDataSearch()
        Try
            Dim cAuditTrailAction As New ClsSecurity
            cAuditTrailAction.SearchTerm = ""
            cAuditTrailAction.CurrentPage = ViewState("CurrentPage")
            cAuditTrailAction.dtSearch1 = ViewState("Search1")
            cAuditTrailAction.dtSearch2 = ChangeDateFormat(ViewState("Search2"))
            cAuditTrailAction.dtSearch3 = ChangeDateFormat(ViewState("Search3"))
            cAuditTrailAction.OrderTerm = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cAuditTrailAction.RetrieveTrailSearch(dsData, StrErrorMessage) Then
                For i As Integer = 0 To dsData.Tables(0).Rows.Count - 1
                    dsData.Tables(0).Rows(i).Item("Description_AuditTrail") = dsData.Tables(0).Rows(i).Item("Description_AuditTrail").ToString.Replace("[newline]", " ")
                Next
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                gvData.DataSource = dvData
                gvData.DataBind()

                TotalPage = Math.Ceiling(dsData.Tables(1).Rows(0).Item("TotalRow") / 10)
                ViewState("TotalPage") = TotalPage
                lblTotalPage.Text = " of " & TotalPage

            Else
                Throw New Exception(StrErrorMessage)
            End If

        Catch ex As Exception
            Throw
        End Try
    End Sub

    Sub GetDataAllExport()
        Try
            Dim cAuditTrailAction As New clsSecurity
            cAuditTrailAction.SearchTerm = ""
            cAuditTrailAction.CurrentPage = 0
            cAuditTrailAction.OrderTerm = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cAuditTrailAction.RetrieveTrailXLS(dsData, StrErrorMessage) Then
                For i As Integer = 0 To dsData.Tables(0).Rows.Count - 1
                    dsData.Tables(0).Rows(i).Item("Description_AuditTrail") = dsData.Tables(0).Rows(i).Item("Description_AuditTrail").ToString.Replace("[newline]", " ")
                Next
                dsData.Tables(0).Columns.RemoveAt(0)
                dsData.Tables(0).Columns(0).ColumnName = "User"
                dsData.Tables(0).Columns(1).ColumnName = "Date"
                dsData.Tables(0).Columns(2).ColumnName = "Transaction Type"
                dsData.Tables(0).Columns(3).ColumnName = "Page"
                dsData.Tables(0).Columns(4).ColumnName = "Description"

                Dim filename As String = "AccessAuditTrail.xls"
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
                Throw New Exception(StrErrorMessage)
            End If
        Catch ex As Exception
            Throw
        End Try
    End Sub

    Sub GetDataSearchAllExport()
        Try
            Dim cAuditTrailAction As New clsSecurity
            cAuditTrailAction.SearchTerm = ""
            cAuditTrailAction.CurrentPage = 0
            cAuditTrailAction.dtSearch1 = ViewState("Search1")
            cAuditTrailAction.dtSearch2 = ChangeDateFormat(ViewState("Search2"))
            cAuditTrailAction.dtSearch3 = ChangeDateFormat(ViewState("Search3"))
            cAuditTrailAction.OrderTerm = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cAuditTrailAction.RetrieveTrailSearchXLS(dsData, StrErrorMessage) Then
                For i As Integer = 0 To dsData.Tables(0).Rows.Count - 1
                    dsData.Tables(0).Rows(i).Item("Description_AuditTrail") = dsData.Tables(0).Rows(i).Item("Description_AuditTrail").ToString.Replace("[newline]", " ")
                Next
                dsData.Tables(0).Columns.RemoveAt(0)
                dsData.Tables(0).Columns(0).ColumnName = "User"
                dsData.Tables(0).Columns(1).ColumnName = "Date"
                dsData.Tables(0).Columns(2).ColumnName = "Transaction Type"
                dsData.Tables(0).Columns(3).ColumnName = "Page"
                dsData.Tables(0).Columns(4).ColumnName = "Description"

                Dim filename As String = "AccessAuditTrail.xls"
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
                Throw New Exception(StrErrorMessage)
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
                            txtDateFrom.Attributes.Add("readonly", "readonly")
                            txtDateTo.Attributes.Add("readonly", "readonly")

                            Dim cAuditTrail As New clsSecurity
                            cAuditTrail.PICBy = Session("UserPkDriver")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrail(StrErrorMessage) Then
                                Throw New Exception(StrErrorMessage)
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
                ViewState("SortColumn") = "Date_AuditTrail"
                ViewState("SortDirection") = "DESC"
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

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            ViewState("Search1") = txtUser.Text
            ViewState("Search2") = txtDateFrom.Text
            ViewState("Search3") = txtDateTo.Text

            'Dim strSearch As String = ""

            'If cboType.SelectedValue = "Delete" Then
            '    strSearch = " and Type_AuditTrail = 'Delete'"
            'ElseIf cboType.SelectedValue = "Edit" Then
            '    strSearch = "and Type_AuditTrail = 'Edit'"
            'ElseIf cboType.SelectedValue = "Create New" Then
            '    strSearch = "and Type_AuditTrail = 'Create New'"
            'ElseIf cboType.SelectedValue = "Accessing" Then
            '    strSearch = "and Type_AuditTrail = 'Accessing Page'"
            'End If
            'If txtUser.Text <> "" Then
            '    strSearch = strSearch & " And Username_User like '%" & txtUser.Text & "%'"
            'End If

            'ViewState("SearchTermDriver") = strSearch
            If txtDateFrom.Text <> "" And txtDateTo.Text <> "" Then
                If CDate(txtDateFrom.Text) > CDate(txtDateTo.Text) Then
                    StrErrorMessage += "Start date cannot be greater than end date.<br />"
                End If
                If Not String.IsNullOrEmpty(StrErrorMessage) Then
                    Throw New Exception(StrErrorMessage)
                End If
            End If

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

    Protected Sub btnFirst_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnFirst.Click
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

    Protected Sub btnPrevious_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPrevious.Click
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

    Protected Sub btnNext_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnNext.Click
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

    Protected Sub btnLast_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLast.Click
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

    Protected Sub btnGo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGo.Click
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

    Protected Sub btnExport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExport.Click
        Try
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing Then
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
        txtUser.Text = ""
        txtDateFrom.Text = ""
        txtDateTo.Text = ""
        ViewState("Search1") = ""
        ViewState("Search2") = ""
        ViewState("Search3") = ""

        ViewState("CurrentPage") = 1
        txtCurrentPage.Text = "1"
        ViewState("SortColumn") = "Date_AuditTrail"
        ViewState("SortDirection") = "DESC"
        GetData()

    End Sub



    'Private Sub cboType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboType.SelectedIndexChanged
    '    Try
    '        ViewState("Search1") = txtDateFrom.Text
    '        ViewState("Search2") = txtDateTo.Text

    '        Dim strSearch As String = ""

    '        If cboType.SelectedValue = "Delete" Then
    '            strSearch = " and Type_AuditTrail = 'Delete'"
    '        ElseIf cboType.SelectedValue = "Edit" Then
    '            strSearch = "and Type_AuditTrail = 'Edit'"
    '        ElseIf cboType.SelectedValue = "Create New" Then
    '            strSearch = "and Type_AuditTrail = 'Create New'"
    '        ElseIf cboType.SelectedValue = "Accessing" Then
    '            strSearch = "and Type_AuditTrail = 'Accessing Page'"
    '        End If
    '        If txtUser.Text <> "" Then
    '            strSearch = strSearch & " And Username_User like '%" & txtUser.Text & "%'"
    '        End If

    '        ViewState("SearchTermDriver") = strSearch
    '        ViewState("CurrentPage") = 1
    '        txtCurrentPage.Text = ViewState("CurrentPage")
    '        gvData.PageIndex = 0
    '        GetDataSearch()
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub
End Class