Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Public Class AssetMutation_View
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim TotalPage As Integer

    Sub GetDataSearch()
        Try
            Dim cAssetMutation As New ClsAsset
            cAssetMutation.SearchTermAssetMutation = " AND a.isActive = 1"
            cAssetMutation.CurrentPageAssetMutation = ViewState("CurrentPage")
            cAssetMutation.strSearch1AssetMutation = ViewState("Search1")
            cAssetMutation.strSearch2AssetMutation = ViewState("Search2")
            cAssetMutation.strSearch3AssetMutation = ViewState("Search3")
            cAssetMutation.OrderTermAssetMutation = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cAssetMutation.RetrieveAssetMutationSearch(dsData, strErrorMessage) Then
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
    Sub GetDataAllExport()
        Try
            Dim cAssetMutation As New ClsAsset
            cAssetMutation.SearchTermAssetMutation = " AND isActive = 1"
            cAssetMutation.CurrentPageAssetMutation = 0
            cAssetMutation.OrderTermAssetMutation = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cAssetMutation.RetrieveAssetMutation(dsData, strErrorMessage) Then
                'For i As Integer = 0 To dsData.Tables(0).Rows.Count - 1
                '    dsData.Tables(0).Rows(i).Item("Description") = dsData.Tables(0).Rows(i).Item("Description").ToString.Replace("[newline]", " ")
                'Next
                For i As Integer = 8 To dsData.Tables(0).Columns.Count - 1
                    dsData.Tables(0).Columns.RemoveAt(8)
                Next
                dsData.Tables(0).Columns.RemoveAt(0)
                dsData.Tables(0).Columns(0).ColumnName = "Asset Code"
                dsData.Tables(0).Columns(1).ColumnName = "Asset Name"
                dsData.Tables(0).Columns(2).ColumnName = "Asset Date"
                dsData.Tables(0).Columns(3).ColumnName = "Plant"
                dsData.Tables(0).Columns(4).ColumnName = "Approval"

                Dim filename As String = "AssetMutation.xls"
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

    Sub GetDataSearchAllExport()
        Try
            Dim cAssetMutation As New ClsAsset
            cAssetMutation.SearchTermAssetMutation = " AND isActive = 1"
            cAssetMutation.CurrentPageAssetMutation = 0
            cAssetMutation.strSearch1AssetMutation = ViewState("Search1")
            cAssetMutation.strSearch2AssetMutation = ViewState("Search2")
            cAssetMutation.strSearch3AssetMutation = ViewState("Search3")
            cAssetMutation.OrderTermAssetMutation = ViewState("SortColumn") & " " & ViewState("SortDirection")

            Dim dsData As New DataSet
            If cAssetMutation.RetrieveAssetMutationSearch(dsData, strErrorMessage) Then
                'For i As Integer = 0 To dsData.Tables(0).Rows.Count - 1
                '    dsData.Tables(0).Rows(i).Item("Description") = dsData.Tables(0).Rows(i).Item("Description").ToString.Replace("[newline]", " ")
                'Next
                For i As Integer = 8 To dsData.Tables(0).Columns.Count - 1
                    dsData.Tables(0).Columns.RemoveAt(8)
                Next
                dsData.Tables(0).Columns.RemoveAt(0)
                dsData.Tables(0).Columns(0).ColumnName = "Asset Code"
                dsData.Tables(0).Columns(1).ColumnName = "Asset Name"
                dsData.Tables(0).Columns(2).ColumnName = "Asset Date"
                dsData.Tables(0).Columns(3).ColumnName = "Plant"
                dsData.Tables(0).Columns(4).ColumnName = "Approval"


                Dim filename As String = "AssetMutation.xls"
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
    Sub GetData()
        Try
            Dim cAssetMutation As New ClsAsset
            cAssetMutation.SearchTermAssetMutation = " AND a.isActive = 1"
            cAssetMutation.CurrentPageAssetMutation = ViewState("CurrentPage")
            cAssetMutation.OrderTermAssetMutation = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cAssetMutation.RetrieveAssetMutation(dsData, strErrorMessage) Then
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
            Dim cAssetMutation As New ClsAsset
            Dim dsdata1 As New DataSet
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")

                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            cAssetMutation.PICByAssetMutation = Session("UserPK")
                            cAssetMutation.PICDateAssetMutation = Date.Now
                            cAssetMutation.PageAssetMutation = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAssetMutation.DescriptionAssetMutation = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAssetMutation.CreateAccessTrailAssetMutation(strErrorMessage) Then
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
                ViewState("SortColumn") = "Date_AssetMutation"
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

    Protected Sub gvData_SelectedIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSelectEventArgs) Handles gvData.SelectedIndexChanging
        Try
            gvData.SelectedIndex = e.NewSelectedIndex
            Session("AssetMutationDetail.Code") = ""
            Session("AssetMutationDetail.Code") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("AssetMutation_Detail.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvData.RowDeleting
        Try
            gvData.SelectedIndex = e.RowIndex
            Session("AssetMutationDelete.Code") = ""
            Session("AssetMutationDelete.Code") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("AssetMutation_Delete.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvData.RowEditing
        Try
            gvData.SelectedIndex = e.NewEditIndex
            Session("AssetMutationEdit.Code") = ""
            Session("AssetMutationEdit.Code") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("AssetMutation_Edit.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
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

    Protected Sub btnNew_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnNew.Click
        Response.Redirect("AssetMutation_Add.aspx")
    End Sub


    Protected Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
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

    Protected Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtIDSearch.Text = ""
        txtDateStartSearch.Text = ""
        txtDateEndSearch.Text = ""
        ViewState("Search1") = ""
        ViewState("Search2") = ""
        ViewState("Search3") = ""
        GetData()
    End Sub
    Protected Sub btnSend_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim PkId As Integer

        Dim NewButtonStatus As Button
        Try
            NewButtonStatus = sender

            PkId = NewButtonStatus.CommandArgument
            Session("AssetMutationSend.Code") = ""
            Session("AssetMutationSend.Code") = PkId

            Response.Redirect("AssetMutation_Send.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub BtnReceive_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim PkId As Integer
        Dim NewButtonStatus As Button
        Try
            NewButtonStatus = sender

            PkId = NewButtonStatus.CommandArgument
            Session("AssetMutationReceive.Code") = ""
            Session("AssetMutationReceive.Code") = PkId

            Response.Redirect("AssetMutation_Receive.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvData.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.DataRow Then
                If e.Row.Cells(8).Text = "Full Approved" Or e.Row.Cells(8).Text = "Rejected" Or e.Row.Cells(8).Text = "In Approval" Then
                    e.Row.Cells(11).Enabled = False
                    e.Row.Cells(12).Enabled = False
                End If
                If e.Row.Cells(8).Text = "Open Submit" Or e.Row.Cells(8).Text = "Rejected" Or e.Row.Cells(8).Text = "In Approval" Or e.Row.Cells(8).Text = "Pending" Or e.Row.Cells(8).Text = "Resubmit" Then
                    e.Row.Cells(13).Enabled = False
                    e.Row.Cells(14).Enabled = False
                End If
                If e.Row.Cells(7).Text = "Ready to Send" Then
                    e.Row.Cells(13).Enabled = True
                    e.Row.Cells(14).Enabled = False
                End If
                If e.Row.Cells(7).Text = "Send" Then
                    e.Row.Cells(13).Enabled = False
                    e.Row.Cells(14).Enabled = True
                End If
                If e.Row.Cells(7).Text = "Received" Then
                    e.Row.Cells(13).Enabled = False
                    e.Row.Cells(14).Enabled = False
                End If
            End If


        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        Finally

        End Try
    End Sub

End Class