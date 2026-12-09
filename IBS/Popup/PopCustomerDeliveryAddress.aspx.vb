Imports ClsMaxfoss

Public Class PopCustomerDeliveryAddress
    Inherits System.Web.UI.Page

    Dim strErrorMessage As String
    Dim TotalPage As Integer

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Page.IsPostBack Then
                ViewState("CurrentPage") = 1
                ViewState("SortColumn") = "a.Phone"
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
            Dim cCustomerDeliveryAddress As New clsExpedisi
            If Session("CurrentURL") = "/DeliveryNote_View.aspx" Then

                cCustomerDeliveryAddress.SearchTermDestination = " "
                cCustomerDeliveryAddress.CurrentPageDestination = 0
                cCustomerDeliveryAddress.OrderTermDestination = ViewState("SortColumn") & " " & ViewState("SortDirection")

                ViewState("PopCustomerDeliveryAddress.dsData") = ""
                Dim dsData As New DataSet
                If cCustomerDeliveryAddress.RetrieveDestinationPop(dsData, strErrorMessage) Then
                    Dim dvData As DataView = dsData.Tables(0).DefaultView
                    gvData.DataSource = dvData
                    gvData.DataBind()

                    gvData.AllowPaging = True
                    gvData.PageSize = 10
                    ViewState("PopCustomerDeliveryAddress.dtData") = dsData
                Else
                    Throw New Exception(strErrorMessage)
                End If
            Else
                cCustomerDeliveryAddress.SearchTermDestination = "AND a.Fk_MsCustomer = " & Session("Fk_Customer")
                cCustomerDeliveryAddress.CurrentPageDestination = 0
                cCustomerDeliveryAddress.OrderTermDestination = ViewState("SortColumn") & " " & ViewState("SortDirection")

                ViewState("PopCustomerDeliveryAddress.dsData") = ""
                Dim dsData As New DataSet
                If cCustomerDeliveryAddress.RetrieveDestinationPop(dsData, strErrorMessage) Then
                    Dim dvData As DataView = dsData.Tables(0).DefaultView
                    gvData.DataSource = dvData
                    gvData.DataBind()

                    gvData.AllowPaging = True
                    gvData.PageSize = 10
                    ViewState("PopCustomerDeliveryAddress.dtData") = dsData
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
            Dim cCustomerDeliveryAddress As New clsExpedisi
            If Session("CurrentURL") = "/DeliveryNote_View.aspx" Then
                cCustomerDeliveryAddress.SearchTermDestination = " "
            Else
                cCustomerDeliveryAddress.SearchTermDestination = "AND a.Fk_MsCustomer = " & Session("Fk_Customer")
            End If
            cCustomerDeliveryAddress.CurrentPageDestination = 0
            cCustomerDeliveryAddress.OrderTermDestination = ViewState("SortColumn") & " " & ViewState("SortDirection")
            cCustomerDeliveryAddress.Search1PopDestination = ViewState("Search1")

            ViewState("PopCustomerDeliveryAddress.dsData") = ""
            Dim dsData As New DataSet
            If cCustomerDeliveryAddress.RetrieveDestinationPop_Search(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                gvData.DataSource = dvData
                gvData.DataBind()

                gvData.AllowPaging = True
                gvData.PageSize = 10
                ViewState("PopCustomerDeliveryAddress.dtData") = dsData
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
                GetData()
            ElseIf ddlSearhBy.SelectedValue = "1" Then
                ViewState("Search1") = txtSearchBy.Text
                ViewState("PopCustomerDeliveryAddress.dtData") = ""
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
            If ViewState("Search1") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvData.SelectedIndexChanged
        Dim strScript As String = ""
        Dim ctrl1 As String = Request.QueryString("ctrl1")
        Dim ctrl2 As String = Request.QueryString("ctrl2")
        Dim ctrl3 As String = Request.QueryString("ctrl3")
        Dim val1 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(0).ToString
        Dim val2 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(1).ToString
        Dim val3 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(2).ToString

        strScript = "<SCRIPT type='text/javascript' language='javascript'>"
        strScript = strScript & "SetCustomerDeliveryAddress('" & ctrl1 & "','" & ctrl2 & "','" & ctrl3 & "','" & val1 & "','" & val2 & "','" & val3 & "')"
        strScript = strScript & "</SCRIPT>"

        Page.ClientScript.RegisterStartupScript(Me.GetType, "key", strScript)
    End Sub

    Private Sub gvData_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvData.PageIndexChanging
        gvData.PageIndex = e.NewPageIndex
        gvData.DataSource = ViewState("PopCustomerDeliveryAddress.dtData")
        gvData.DataBind()
    End Sub
End Class