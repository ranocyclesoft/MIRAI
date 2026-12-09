Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Public Class FundTransfer_View
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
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
    Sub GetDataSearch()
        Try
            Dim cFundTransfer As New clsFinCon
            cFundTransfer.SearchTermFundTransfer = " AND isActive = 1"
            cFundTransfer.CurrentPageFundTransfer = ViewState("CurrentPage")
            cFundTransfer.strSearch1FundTransfer = ViewState("Search1")
            cFundTransfer.strSearch2FundTransfer = ChangeDateFormat(ViewState("Search2"))
            cFundTransfer.OrderTermFundTransfer = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cFundTransfer.RetrieveFundTransferSearch(dsData, strErrorMessage) Then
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
    '        Dim cFundTransfer As New ClsPPIC
    '        cFundTransfer.SearchTermChamber = " AND isActive = 1"
    '        cFundTransfer.CurrentPageChamber = 0
    '        cFundTransfer.OrderTermChamber = ViewState("SortColumn") & " " & ViewState("SortDirection")
    '        Dim dsData As New DataSet
    '        If cFundTransfer.RetrieveChamber(dsData, strErrorMessage) Then
    '            For i As Integer = 0 To dsData.Tables(0).Rows.Count - 1
    '                dsData.Tables(0).Rows(i).Item("Description") = dsData.Tables(0).Rows(i).Item("Description").ToString.Replace("[newline]", " ")
    '            Next
    '            For i As Integer = 4 To dsData.Tables(0).Columns.Count - 1
    '                dsData.Tables(0).Columns.RemoveAt(4)
    '            Next
    '            dsData.Tables(0).Columns.RemoveAt(0)
    '            dsData.Tables(0).Columns(0).ColumnName = " Code"
    '            dsData.Tables(0).Columns(1).ColumnName = "Name Goods"
    '            dsData.Tables(0).Columns(2).ColumnName = "Description"

    '            Dim filename As String = "Steam Chamber.xls"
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
    '        Dim cFundTransfer As New ClsPPIC
    '        cFundTransfer.SearchTermChamber = " AND isActive = 1"
    '        cFundTransfer.CurrentPageChamber = 0
    '        cFundTransfer.strSearch1Chamber = ViewState("Search1")
    '        cFundTransfer.strSearch2Chamber = ViewState("Search2")
    '        cFundTransfer.OrderTermChamber = ViewState("SortColumn") & " " & ViewState("SortDirection")

    '        Dim dsData As New DataSet
    '        If cFundTransfer.RetrieveChamberSearch(dsData, strErrorMessage) Then
    '            For i As Integer = 0 To dsData.Tables(0).Rows.Count - 1
    '                dsData.Tables(0).Rows(i).Item("Description") = dsData.Tables(0).Rows(i).Item("Description").ToString.Replace("[newline]", " ")
    '            Next
    '            For i As Integer = 4 To dsData.Tables(0).Columns.Count - 1
    '                dsData.Tables(0).Columns.RemoveAt(4)
    '            Next
    '            dsData.Tables(0).Columns.RemoveAt(0)
    '            dsData.Tables(0).Columns(0).ColumnName = " Code"
    '            dsData.Tables(0).Columns(1).ColumnName = "Name Goods"
    '            dsData.Tables(0).Columns(2).ColumnName = "Description"

    '            Dim filename As String = "Steam Chamber.xls"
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
            Dim cFundTransfer As New clsFinCon
            cFundTransfer.SearchTermFundTransfer = " AND isActive = 1"
            cFundTransfer.CurrentPageFundTransfer = ViewState("CurrentPage")
            cFundTransfer.OrderTermFundTransfer = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cFundTransfer.RetrieveFundTransfer(dsData, strErrorMessage) Then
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
            Dim cFundTransfer As New clsFinCon
            Dim dsdata1 As New DataSet
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")

                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            cFundTransfer.PICByFundTransfer = Session("UserPK")
                            cFundTransfer.PICDateFundTransfer = Date.Now
                            cFundTransfer.PageFundTransfer = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cFundTransfer.DescriptionFundTransfer = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cFundTransfer.CreateAccessTrailFundTransfer(strErrorMessage) Then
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
                ViewState("SortColumn") = "FundTransferDate"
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
            Session("FundTransferDetail.Pk") = ""
            Session("FundTransferDetail.Pk") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("FundTransfer_Detail.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvData.RowDeleting
        Try
            gvData.SelectedIndex = e.RowIndex
            Session("FundTransferDelete.Pk") = ""
            Session("FundTransferDelete.Pk") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("FundTransfer_Delete.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvData.RowEditing
        Try
            gvData.SelectedIndex = e.NewEditIndex
            Session("FundTransferEdit.Pk") = ""
            Session("FundTransferEdit.Pk") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("FundTransfer_Edit.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            ViewState("Search1") = txtIDSearch.Text
            ViewState("Search2") = txtFundTransferDate.Text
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

    Protected Sub btnNew_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnNew.Click
        Response.Redirect("FundTransfer_Add.aspx")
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
        txtFundTransferDate.Text = ""
        txtIDSearch.Text = ""
        ViewState("Search1") = ""
        ViewState("Search2") = ""
        GetData()
    End Sub
End Class