Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Public Class Packaging_View
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim TotalPage As Integer

    Sub GetDataSearch()
        Try
            Dim cPackaging As New ClsNPD
            cPackaging.SearchTermPackaging = " AND a.isActive = 1"
            cPackaging.CurrentPagePackaging = ViewState("CurrentPage")
            cPackaging.strSearch1Packaging = ViewState("Search1")
            cPackaging.strSearch2Packaging = ViewState("Search2")
            cPackaging.strSearch3Packaging = ViewState("Search3")
            cPackaging.OrderTermPackaging = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cPackaging.RetrievePackagingSearch(dsData, strErrorMessage) Then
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
            Dim cPackaging As New ClsNPD
            cPackaging.SearchTermPackaging = " AND A.isActive = 1"
            cPackaging.CurrentPagePackaging = 0
            cPackaging.OrderTermPackaging = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cPackaging.RetrievePackagingXLS(dsData, strErrorMessage) Then

                For i As Integer = 20 To dsData.Tables(0).Columns.Count - 1
                    dsData.Tables(0).Columns.RemoveAt(20)
                Next
                dsData.Tables(0).Columns.RemoveAt(0)
                dsData.Tables(0).Columns(0).ColumnName = "Packaging Code"
                dsData.Tables(0).Columns(1).ColumnName = "Packaging Name"
                dsData.Tables(0).Columns(2).ColumnName = "Packaging Type"
                dsData.Tables(0).Columns(3).ColumnName = "Material Consumption Length"
                dsData.Tables(0).Columns(4).ColumnName = "Material Consumption Width"
                dsData.Tables(0).Columns(5).ColumnName = "Material Consumption Height"
                dsData.Tables(0).Columns(6).ColumnName = "UOM Material Consumption"
                dsData.Tables(0).Columns(7).ColumnName = "Packaging Weight"
                dsData.Tables(0).Columns(8).ColumnName = "UOM Packaging Weight"
                dsData.Tables(0).Columns(9).ColumnName = "Packaging Color"
                dsData.Tables(0).Columns(10).ColumnName = "Quantity"
                dsData.Tables(0).Columns(11).ColumnName = "UOM Quantity"
                dsData.Tables(0).Columns(12).ColumnName = "Shipping Dimension Length"
                dsData.Tables(0).Columns(13).ColumnName = "Shipping Dimension Width"
                dsData.Tables(0).Columns(14).ColumnName = "Shipping Dimension Height"
                dsData.Tables(0).Columns(15).ColumnName = "UOM Shipping Dimension"
                dsData.Tables(0).Columns(16).ColumnName = "Total Weight"
                dsData.Tables(0).Columns(17).ColumnName = "UOM Total Weight"
                dsData.Tables(0).Columns(18).ColumnName = "Description"

                Dim filename As String = "Packaging.xls"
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
            Dim cPackaging As New ClsNPD
            cPackaging.SearchTermPackaging = " AND a.isActive = 1"
            cPackaging.CurrentPagePackaging = 0
            cPackaging.strSearch1Packaging = ViewState("Search1")
            cPackaging.strSearch2Packaging = ViewState("Search2")
            cPackaging.strSearch3Packaging = ViewState("Search3")
            cPackaging.OrderTermPackaging = ViewState("SortColumn") & " " & ViewState("SortDirection")

            Dim dsData As New DataSet
            If cPackaging.RetrievePackagingXLSSearch(dsData, strErrorMessage) Then

                For i As Integer = 20 To dsData.Tables(0).Columns.Count - 1
                    dsData.Tables(0).Columns.RemoveAt(20)
                Next
                dsData.Tables(0).Columns.RemoveAt(0)
                dsData.Tables(0).Columns(0).ColumnName = "Packaging Code"
                dsData.Tables(0).Columns(1).ColumnName = "Packaging Name"
                dsData.Tables(0).Columns(2).ColumnName = "Packaging Type"
                dsData.Tables(0).Columns(3).ColumnName = "Material Consumption Length"
                dsData.Tables(0).Columns(4).ColumnName = "Material Consumption Width"
                dsData.Tables(0).Columns(5).ColumnName = "Material Consumption Height"
                dsData.Tables(0).Columns(6).ColumnName = "UOM Material Consumption"
                dsData.Tables(0).Columns(7).ColumnName = "Packaging Weight"
                dsData.Tables(0).Columns(8).ColumnName = "UOM Packaging Weight"
                dsData.Tables(0).Columns(9).ColumnName = "Packaging Color"
                dsData.Tables(0).Columns(10).ColumnName = "Quantity"
                dsData.Tables(0).Columns(11).ColumnName = "UOM Quantity"
                dsData.Tables(0).Columns(12).ColumnName = "Shipping Dimension Length"
                dsData.Tables(0).Columns(13).ColumnName = "Shipping Dimension Width"
                dsData.Tables(0).Columns(14).ColumnName = "Shipping Dimension Height"
                dsData.Tables(0).Columns(15).ColumnName = "UOM Shipping Dimension"
                dsData.Tables(0).Columns(16).ColumnName = "Total Weight"
                dsData.Tables(0).Columns(17).ColumnName = "UOM Total Weight"
                dsData.Tables(0).Columns(18).ColumnName = "Description"

                Dim filename As String = "Packaging.xls"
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
            Dim cPackaging As New ClsNPD
            cPackaging.SearchTermPackaging = " AND a.isActive = 1"
            cPackaging.CurrentPagePackaging = ViewState("CurrentPage")
            cPackaging.OrderTermPackaging = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cPackaging.RetrievePackaging(dsData, strErrorMessage) Then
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
            Dim cPackaging As New ClsNPD
            Dim dsdata1 As New DataSet
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")

                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            cPackaging.PICByPackaging = Session("UserPK")
                            cPackaging.PICDatePackaging = Date.Now
                            cPackaging.PagePackaging = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cPackaging.DescriptionPackaging = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cPackaging.CreateAccessTrailPackaging(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            If Not Row.Item("isAdd_GroupAccess") Then btnNew.Visible = False
                            If Not Row.Item("isEdit_GroupAccess") Then gvData.Columns(5).Visible = False
                            If Not Row.Item("isDelete_GroupAccess") Then gvData.Columns(6).Visible = False
                        End If
                    End If
                Next
            Else
                Response.Redirect("default.aspx")
            End If

            If Not Page.IsPostBack Then
                ViewState("CurrentPage") = 1
                txtCurrentPage.Text = "1"
                ViewState("SortColumn") = "PackagingCode"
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
            Session("PackagingDetail.Code") = ""
            Session("PackagingDetail.Code") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("Packaging_Detail.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvData.RowDeleting
        Try
            gvData.SelectedIndex = e.RowIndex
            Session("PackagingDelete.Code") = ""
            Session("PackagingDelete.Code") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("Packaging_Delete.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvData.RowEditing
        Try
            gvData.SelectedIndex = e.NewEditIndex
            Session("PackagingEdit.Code") = ""
            Session("PackagingEdit.Code") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("Packaging_Edit.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            ViewState("Search1") = txtIDSearch.Text
            ViewState("Search2") = txtNameSearch.Text
            ViewState("Search3") = txtTypeSearch.Text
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
        Response.Redirect("Packaging_Add.aspx")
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
        txtNameSearch.Text = ""
        txtIDSearch.Text = ""
        txtTypeSearch.Text = ""
        ViewState("Search1") = ""
        ViewState("Search2") = ""
        ViewState("Search3") = ""
        GetData()
    End Sub
End Class