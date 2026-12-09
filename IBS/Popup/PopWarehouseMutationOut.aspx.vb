Imports ClsMaxfoss
Public Class PopWarehouseMutationOut
    Inherits System.Web.UI.Page

    Dim strErrorMessage As String
    Dim TotalPage As Integer
    Sub GetData()
        Try
            Dim cMutationOut As New ClsMutationInOut
            cMutationOut.SearchTermMutationInOut = " and b.quantity > 0 and b.Fk_MsWarehouse = " & Session("PKWH") & "and isnull(b.Quantity,0) - isnull((select sum(g.Quantity) from tr_mutationinoutdetail g inner join tr_mutationinoutheader h on g.Fk_TrMutationInOutHeader = h.Pk_TrMutationInOutHeader
        	where g.Fk_TrWarehouseStock = b.Pk_WarehouseStock and h.ApprovalStatus_MutationInOut in ('Open Submit','ReSubmit')),0) > 0"
            cMutationOut.CurrentPageMutationInOut = 0
            cMutationOut.OrderTermMutationInOut = ViewState("SortColumn") & " " & ViewState("SortDirection")
            ViewState("PopWarehouseMutationOut.dtData") = ""
            Dim dsData As New DataSet
            If cMutationOut.RetrieveWarehouseMutationInOut(dsData, strErrorMessage) Then

                Dim dvData As DataView = dsData.Tables(0).DefaultView
                gvData.DataSource = dvData
                gvData.DataBind()

                gvData.AllowPaging = True
                gvData.PageSize = 10
                ViewState("PopWarehouseMutationOut.dtData") = dsData
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            Throw
        End Try
    End Sub

    Sub GetDataSearch()
        Try
            Dim cMutationOut As New ClsMutationInOut
            cMutationOut.SearchTermMutationInOut = " and b.quantity > 0 and b.Fk_MsWarehouse = " & Session("PKWH") & "and isnull(b.Quantity,0) - isnull((select sum(g.Quantity) from tr_mutationinoutdetail g inner join tr_mutationinoutheader h on g.Fk_TrMutationInOutHeader = h.Pk_TrMutationInOutHeader
        	where g.Fk_TrWarehouseStock = b.Pk_WarehouseStock and h.ApprovalStatus_MutationInOut in ('Open Submit','ReSubmit')),0) > 0"
            cMutationOut.CurrentPageMutationInOut = ViewState("CurrentPage")
            cMutationOut.strSearch1MutationInOut = ViewState("Search1")
            cMutationOut.strSearch2MutationInOut = ViewState("Search2")
            cMutationOut.OrderTermMutationInOut = ViewState("SortColumn") & " " & ViewState("SortDirection")
            ViewState("PopWarehouseMutationOut.dtData") = ""
            Dim dsData As New DataSet
            If cMutationOut.RetrieveWarehouseMutationInOutSearch(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                gvData.DataSource = dvData
                gvData.DataBind()

                gvData.AllowPaging = True
                gvData.PageSize = 10
                ViewState("PopWarehouseMutationOut.dtData") = dsData

            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            Throw
        End Try
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Page.IsPostBack Then
                ViewState("CurrentPage") = 1
                'txtCurrentPage.Text = "1"
                ViewState("SortColumn") = "DateIn"
                ViewState("SortDirection") = "ASC"
                GetData()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Private Sub gvData_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvData.PageIndexChanging
        gvData.PageIndex = e.NewPageIndex
        gvData.DataSource = ViewState("PopWarehouseMutationOut.dtData")
        gvData.DataBind()
    End Sub

    Private Sub gvData_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvData.SelectedIndexChanged
        Dim strScript As String = ""
        Dim ctrl1 As String = Request.QueryString("ctrl1")
        Dim ctrl2 As String = Request.QueryString("ctrl2")
        Dim ctrl3 As String = Request.QueryString("ctrl3")
        Dim ctrl4 As String = Request.QueryString("ctrl4")
        Dim ctrl5 As String = Request.QueryString("ctrl5")
        Dim ctrl6 As String = Request.QueryString("ctrl6")
        Dim ctrl7 As String = Request.QueryString("ctrl7")
        Dim val1 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(0).ToString
        Dim val2 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(1).ToString
        Dim val3 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(2).ToString
        Dim val4 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(3).ToString
        Dim val5 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(4).ToString
        Dim val6 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(5).ToString
        Dim val7 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(6).ToString


        strScript = "<SCRIPT type='text/javascript' language='javascript'>"
        strScript = strScript & "SetWarehouseMutationOutValue('" & ctrl1 & "','" & ctrl2 & "','" & ctrl3 & "','" & ctrl4 & "','" & ctrl5 & "','" & ctrl6 & "','" & ctrl7 & "','" & val1 & "','" & val2 & "','" & val3 & "','" & val4 & "','" & val5 & "','" & val6 & "','" & val7 & "')"
        strScript = strScript & "</SCRIPT>"

        Page.ClientScript.RegisterStartupScript(Me.GetType, "key", strScript)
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

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            If ddlSearhBy.SelectedValue = "0" Then
                txtSearchBy.Text = ""
                ViewState("Search1") = ""
                ViewState("Search2") = ""
                GetData()
            ElseIf ddlSearhBy.SelectedValue = "1" Then
                ViewState("Search1") = txtSearchBy.Text
                ViewState("Search2") = ""
                ViewState("PopWarehouseMutationOut.dtData") = ""
                ViewState("CurrentPage") = 1
                gvData.PageIndex = 0
                GetDataSearch()
            ElseIf ddlSearhBy.SelectedValue = "2" Then
                ViewState("Search1") = ""
                ViewState("Search2") = txtSearchBy.Text
                ViewState("PopWarehouseMutationOut.dtData") = ""
                ViewState("CurrentPage") = 1
                gvData.PageIndex = 0
                GetDataSearch()
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class