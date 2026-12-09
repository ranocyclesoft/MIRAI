Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Public Class TaxInvoiceCounter_View
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim TotalPage As Integer
    Private Function ChangeDateFormat(ByVal DatToConvert As String) As String
        Dim StrReturn As String = DatToConvert

        If String.IsNullOrEmpty(StrReturn) Then
            Return StrReturn
        Else
            Dim dateData As DateTime = CDate(DatToConvert)

            StrReturn = dateData.Year & "-" & dateData.Month.ToString().PadLeft(2, "0") + "-" & dateData.Day.ToString().PadLeft(2, "0")
        End If

        Return StrReturn
    End Function
    Sub GetDataSearch()
        Try
            Dim cTaxCounter As New ClsCounter
            cTaxCounter.SearchTermTaxCounter = " AND isActive = 1"
            cTaxCounter.CurrentPageTaxCounter = ViewState("CurrentPage")
            cTaxCounter.strSearch1TaxCounter = ChangeDateFormat(ViewState("Search1"))
            cTaxCounter.strSearch2TaxCounter = ChangeDateFormat(ViewState("Search2"))
            cTaxCounter.OrderTermTaxCounter = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cTaxCounter.RetrieveTaxCounterSearch(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                gvData.DataSource = dvData
                gvData.DataBind()

                TotalPage = Math.Ceiling(dsData.Tables(1).Rows(0).Item("TotalRow") / 50)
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
    '        Dim cTransType As New clsFinCon
    '        cTransType.SearchTermTransType = " AND isActive = 1"
    '        cTransType.CurrentPageTransType = 0
    '        cTransType.OrderTermTransType = ViewState("SortColumn") & " " & ViewState("SortDirection")
    '        Dim dsData As New DataSet
    '        If cTransType.RetrieveTransType(dsData, strErrorMessage) Then
    '            For i As Integer = 0 To dsData.Tables(0).Rows.Count - 1
    '                dsData.Tables(0).Rows(i).Item("DescriptionTransType") = dsData.Tables(0).Rows(i).Item("DescriptionTransType").ToString.Replace("[newline]", " ")
    '            Next
    '            For i As Integer = 4 To dsData.Tables(0).Columns.Count - 1
    '                dsData.Tables(0).Columns.RemoveAt(4)
    '            Next
    '            dsData.Tables(0).Columns.RemoveAt(0)
    '            dsData.Tables(0).Columns(0).ColumnName = "Transaction Type Code"
    '            dsData.Tables(0).Columns(1).ColumnName = "Name"
    '            dsData.Tables(0).Columns(2).ColumnName = "Transaction Group"

    '            Dim filename As String = "TransType.xls"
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
    '        Dim cTransType As New clsFinCon
    '        cTransType.SearchTermTransType = " AND isActive = 1"
    '        cTransType.CurrentPageTransType = 0
    '        cTransType.strSearch1TransType = ViewState("Search1")
    '        cTransType.strSearch2TransType = ViewState("Search2")
    '        cTransType.OrderTermTransType = ViewState("SortColumn") & " " & ViewState("SortDirection")

    '        Dim dsData As New DataSet
    '        If cTransType.RetrieveTransTypeSearch(dsData, strErrorMessage) Then
    '            For i As Integer = 0 To dsData.Tables(0).Rows.Count - 1
    '                dsData.Tables(0).Rows(i).Item("DescriptionTransType") = dsData.Tables(0).Rows(i).Item("DescriptionTransType").ToString.Replace("[newline]", " ")
    '            Next
    '            For i As Integer = 4 To dsData.Tables(0).Columns.Count - 1
    '                dsData.Tables(0).Columns.RemoveAt(4)
    '            Next
    '            dsData.Tables(0).Columns.RemoveAt(0)
    '            dsData.Tables(0).Columns(0).ColumnName = "Transaction Type Code"
    '            dsData.Tables(0).Columns(1).ColumnName = "Name"
    '            dsData.Tables(0).Columns(2).ColumnName = "Transaction Group"

    '            Dim filename As String = "TransType.xls"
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
            Dim cTaxCounter As New ClsCounter
            cTaxCounter.SearchTermTaxCounter = " AND isActive = 1"
            cTaxCounter.CurrentPageTaxCounter = ViewState("CurrentPage")
            cTaxCounter.OrderTermTaxCounter = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cTaxCounter.RetrieveTaxCounter(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                gvData.DataSource = dvData
                gvData.DataBind()

                TotalPage = Math.Ceiling(dsData.Tables(1).Rows(0).Item("TotalRow") / 50)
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
            Dim cTaxCounter As New ClsCounter
            Dim dsdata1 As New DataSet
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")

                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            cTaxCounter.PICByTaxCounter = Session("UserPK")
                            cTaxCounter.PICDateTaxCounter = Date.Now
                            cTaxCounter.PageTaxCounter = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cTaxCounter.DescriptionTaxCounter = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cTaxCounter.CreateAccessTrailTaxCounter(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            'Dim cCounter As New ClsCounter
                            'Dim strCode As String
                            'If cCounter.GetLastRunningNumber(strErrorMessage) Then
                            '    strCode = cCounter.Result1
                            'Else
                            '    Throw New Exception(strErrorMessage)
                            'End If

                            'If strCode = "1" Then
                            '    strCode = "0000" & strCode
                            'End If

                            If Not Row.Item("isAdd_GroupAccess") Then btnCreate.Visible = False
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
                ViewState("SortColumn") = "StarDate"
                ViewState("SortDirection") = "Asc"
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

    'Protected Sub gvData_SelectedIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSelectEventArgs) Handles gvData.SelectedIndexChanging
    '    Try
    '        gvData.SelectedIndex = e.NewSelectedIndex
    '        Session("CounterDetail.Pk") = ""
    '        Session("CounterDetail.Pk") = gvData.SelectedDataKey.Item(0)

    '        Response.Redirect("Counter_Detail.aspx")
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub

    Protected Sub gvData_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvData.RowDeleting
        Try
            gvData.SelectedIndex = e.RowIndex
            Session("TaxInvoiceCounterDelete.Pk") = ""
            Session("TaxInvoiceCounterDelete.Pk") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("TaxInvoiceCounter_Delete.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvData.RowEditing
        Try
            gvData.SelectedIndex = e.NewEditIndex
            Session("TaxInvoiceCounterEdit.Pk") = ""
            Session("TaxInvoiceCounterEdit.Pk") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("TaxInvoiceCounter_Edit.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            ViewState("Search1") = CDate(txtIDSearch.Text)
            ViewState("Search2") = CDate(txtNameSearch.Text)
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

    Protected Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtNameSearch.Text = ""
        txtIDSearch.Text = ""
        ViewState("Search1") = ""
        ViewState("Search2") = ""
        GetData()
    End Sub

    Protected Sub btnCreate_Click(sender As Object, e As EventArgs) Handles btnCreate.Click
        Response.Redirect("TaxInvoiceCounter_Add.aspx")
    End Sub
End Class