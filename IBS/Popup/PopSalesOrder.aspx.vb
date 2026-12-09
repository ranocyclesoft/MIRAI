Imports ClsMaxfoss
Public Class PopSalesOrder
    Inherits System.Web.UI.Page

    Dim strErrorMessage As String
    Dim TotalPage As Integer
    Sub GetData()
        Try
            Dim cSalesOrder As New clsSales
            If Session("CurrentURL") = "/DeliveryNote_Add.aspx" Or Session("CurrentURL") = "/DeliveryNote_Edit.aspx" Then
                cSalesOrder.SearchTerm = " AND isActive = 1 AND ApprovalStatus_SalesOrder = 'Full Approved' AND Fk_MsCustomer = " & Session("Fk_Customer")
                cSalesOrder.CurrentPage = 0
                cSalesOrder.OrderTerm = ViewState("SortColumn") & " " & ViewState("SortDirection")
                ViewState("PopSalesOrder.dtData") = ""
                Dim dsData As New DataSet
                If cSalesOrder.RetrieveSalesOrderGroupAllDelivPlan(dsData, strErrorMessage) Then

                    Dim dvData As DataView = dsData.Tables(0).DefaultView
                    gvData.DataSource = dvData
                    gvData.DataBind()

                    gvData.AllowPaging = True
                    gvData.PageSize = 10
                    ViewState("PopSalesOrder.dtData") = dsData
                Else
                    Throw New Exception(strErrorMessage)
                End If
            ElseIf Session("CurrentURL") = "/DeliverySchedulePlan_Add.aspx" Or Session("CurrentURL") = "/DeliverySchedulePlan_Edit.aspx" Then
                cSalesOrder.SearchTerm = " AND isActive = 1 AND ApprovalStatus_SalesOrder = 'Full Approved'"
                cSalesOrder.CurrentPage = 0
                cSalesOrder.OrderTerm = ViewState("SortColumn") & " " & ViewState("SortDirection")
                ViewState("PopSalesOrder.dtData") = ""
                Dim dsData As New DataSet
                If cSalesOrder.RetrieveSalesOrderGroupAllDelivPlan(dsData, strErrorMessage) Then

                    Dim dvData As DataView = dsData.Tables(0).DefaultView
                    gvData.DataSource = dvData
                    gvData.DataBind()

                    gvData.AllowPaging = True
                    gvData.PageSize = 10
                    ViewState("PopSalesOrder.dtData") = dsData
                Else
                    Throw New Exception(strErrorMessage)
                End If
            Else
                cSalesOrder.SearchTerm = " AND isActive = 1 AND ApprovalStatus_SalesOrder = 'Full Approved'"
                cSalesOrder.CurrentPage = 0
                cSalesOrder.OrderTerm = ViewState("SortColumn") & " " & ViewState("SortDirection")
                ViewState("PopSalesOrder.dtData") = ""
                Dim dsData As New DataSet
                If cSalesOrder.RetrieveSalesOrderGroupAll(dsData, strErrorMessage) Then

                    Dim dvData As DataView = dsData.Tables(0).DefaultView
                    gvData.DataSource = dvData
                    gvData.DataBind()

                    gvData.AllowPaging = True
                    gvData.PageSize = 10
                    ViewState("PopSalesOrder.dtData") = dsData
                Else
                    Throw New Exception(strErrorMessage)
                End If
            End If
        Catch ex As Exception
            Throw
        End Try
    End Sub

    Sub GetDataSearch()
        Try
            Dim cSalesOrder As New ClsPPIC
            cSalesOrder.SearchTermUOM = " AND isActive = 1"
            cSalesOrder.CurrentPageUOM = ViewState("CurrentPage")
            cSalesOrder.strSearch1UOM = ViewState("Search1")
            cSalesOrder.strSearch2UOM = ViewState("Search2")
            cSalesOrder.OrderTermUOM = ViewState("SortColumn") & " " & ViewState("SortDirection")
            ViewState("PopSalesOrder.dtData") = ""
            Dim dsData As New DataSet
            If cSalesOrder.RetrieveUOMSearch(dsData, strErrorMessage) Then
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

    Private Sub gvData_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvData.PageIndexChanging
        gvData.PageIndex = e.NewPageIndex
        gvData.DataSource = ViewState("PopSalesOrder.dtData")
        gvData.DataBind()
    End Sub

    Private Sub gvData_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvData.SelectedIndexChanged
        Dim strScript As String = ""
        Dim ctrl1 As String = Request.QueryString("ctrl1")
        Dim ctrl2 As String = Request.QueryString("ctrl2")
        Dim val1 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(0).ToString
        Dim val2 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(1).ToString

        strScript = "<SCRIPT type='text/javascript' language='javascript'>"
        strScript = strScript & "SetSalesOrderValue('" & ctrl1 & "','" & ctrl2 & "','" & val1 & "','" & val2 & "')"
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
                ViewState("PopSalesOrder.dtData") = ""
                ViewState("CurrentPage") = 1

                gvData.PageIndex = 0
                GetDataSearch()
            Else
                ddlSearhBy.SelectedValue = "2"
                ViewState("Search1") = ""
                ViewState("Search2") = txtSearchBy.Text
                ViewState("PopSalesOrder.dtData") = ""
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