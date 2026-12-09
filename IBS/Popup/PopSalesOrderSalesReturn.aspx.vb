Imports ClsMaxfoss

Public Class PopSalesOrderSalesReturn
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim TotalPage As Integer

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Page.IsPostBack Then
                ViewState("CurrentPage") = 1
                'txtCurrentPage.Text = "1"
                ViewState("SortColumn") = "SalesOrderCode"
                ViewState("SortDirection") = "ASC"
                GetData()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Sub GetData()
        Try
            Dim ShowPopSO As New clsExpedisi
            ShowPopSO.SearchTermPopSODNSR = "AND A.isActive = 1 AND B.ApprovalStatus_DN = 'Full Approved' AND B.Pk_TrDeliveryNoteHeader = " & Session("Pk_TrDeliveryNoteHeader")
            ShowPopSO.CurrentPagePopSODNSR = 0
            ShowPopSO.OrderTermPopSODNSR = ViewState("SortColumn") & " " & ViewState("SortDirection")
            ViewState("PopSalesOrder.dtData") = ""

            Dim dsData As New DataSet
            If ShowPopSO.RetrieveSalesOrderByDN(dsData, strErrorMessage) Then

                Dim dvData As DataView = dsData.Tables(0).DefaultView
                gvData.DataSource = dvData
                gvData.DataBind()

                gvData.AllowPaging = True
                gvData.PageSize = 10
                ViewState("PopSalesOrder.dtData") = dsData
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            Throw
        End Try
    End Sub

    Private Sub gvData_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvData.SelectedIndexChanged
        Dim strScript As String = ""
        Dim ctrl1 As String = Request.QueryString("ctrl1")
        Dim ctrl2 As String = Request.QueryString("ctrl2")
        Dim ctrl3 As String = Request.QueryString("ctrl3")
        Dim val1 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(0).ToString
        Dim val2 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(1).ToString
        Dim val3 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(7).ToString

        strScript = "<SCRIPT type='text/javascript' language='javascript'>"
        strScript = strScript & "setSalesOrderByDN('" & ctrl1 & "','" & ctrl2 & "','" & ctrl3 & "','" & val1 & "','" & val2 & "','" & val3 & "')"
        strScript = strScript & "</SCRIPT>"

        Page.ClientScript.RegisterStartupScript(Me.GetType, "key", strScript)
    End Sub

    Sub GetDataSearch()
        Try
            Dim ShowDN As New clsExpedisi
            ShowDN.SearchTermPopDN = " AND A.isActive = 1 "
            ShowDN.CurrentPagePopDN = ViewState("CurrentPage")
            ShowDN.strSearch1PopDN = ViewState("Search1")
            ShowDN.strSearch2PopDN = ViewState("Search2")
            ShowDN.strSearch3PopDN = ViewState("Search3")
            ShowDN.OrderTermPopDN = ViewState("SortColumn") & " " & ViewState("SortDirection")
            ViewState("PopCustomer.dtData") = ""
            Dim dsData As New DataSet
            If ShowDN.RetrievePopDNSearch(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                gvData.DataSource = dvData
                gvData.DataBind()

                gvData.AllowPaging = True
                gvData.PageSize = 10
                ViewState("PopSalesOrder.dtData") = dsData

            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            Throw
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            If ddlSearhBy.SelectedValue = "0" Then
                txtSearchBy.Text = ""
                ViewState("Search1") = ""
                ViewState("Search2") = ""
                ViewState("Search3") = ""
                GetData()

            ElseIf ddlSearhBy.SelectedValue = "1" Then
                ViewState("Search1") = txtSearchBy.Text
                ViewState("Search2") = ""
                ViewState("Search3") = ""
                ViewState("PopCustomer.dtData") = ""
                ViewState("CurrentPage") = 1
                gvData.PageIndex = 0
                GetDataSearch()
            ElseIf ddlSearhBy.SelectedValue = "2" Then
                ddlSearhBy.SelectedValue = "2"
                ViewState("Search1") = ""
                ViewState("Search2") = txtSearchBy.Text
                ViewState("Search3") = ""
                ViewState("PopCustomer.dtData") = ""
                ViewState("CurrentPage") = 1
                gvData.PageIndex = 0
                GetDataSearch()
            Else
                ddlSearhBy.SelectedValue = "3"
                ViewState("Search1") = ""
                ViewState("Search2") = ""
                ViewState("Search3") = txtSearchBy.Text
                ViewState("PopCustomer.dtData") = ""
                ViewState("CurrentPage") = 1
                gvData.PageIndex = 0
                GetDataSearch()

            End If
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

End Class