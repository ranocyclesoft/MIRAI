Imports ClsMaxfoss

Public Class PopDeliveryPlan_DeliveryActual
    Inherits System.Web.UI.Page

    Dim strErrorMessage As String
    Dim TotalPage As Integer

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Page.IsPostBack Then
                ViewState("CurrentPage") = 1
                ViewState("SortColumn") = "DeliveryPlanCode"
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
            Dim getDeliveryPlan As New clsExpedisi
            getDeliveryPlan.SearchTermDeliveryPlanPop = " AND A.isActive = 1"
            getDeliveryPlan.CurrentPageDeliveryPlanPop = 0
            getDeliveryPlan.OrderTermDeliveryPlanPop = ViewState("SortColumn") & " " & ViewState("SortDirection")

            ViewState("PopDeliveryPlan.dsData") = ""
            Dim dsData As New DataSet



            If getDeliveryPlan.DeliveryActual_PopDeliveryPlan(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                gvData.DataSource = dvData
                gvData.DataBind()
                gvData.AllowPaging = True
                gvData.PageSize = 10
                ViewState("PopDeliveryPlan.dsData") = dsData
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            Throw
        End Try
    End Sub
    Sub GetDataSearch()
        Try
            Dim getDeliveryPlan As New clsExpedisi
            getDeliveryPlan.SearchTermDeliveryPlanPop = " AND a.isActive = 1"
            getDeliveryPlan.CurrentPageDeliveryPlanPop = ViewState("CurrentPage")
            getDeliveryPlan.strSearch1 = ViewState("Search1")
            getDeliveryPlan.OrderTermDeliveryPlanPop = ViewState("SortColumn") & " " & ViewState("SortDirection")
            ViewState("PopDeliveryPlan.dsData") = ""
            Dim dsData As New DataSet
            If getDeliveryPlan.DeliveryActual_PopDeliveryPlanBySearch(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                gvData.DataSource = dvData
                gvData.DataBind()

                gvData.AllowPaging = True
                gvData.PageSize = 10
                ViewState("PopDeliveryPlan.dsData") = dsData

            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            Throw
        End Try
    End Sub

    Protected Sub gvData_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvData.SelectedIndexChanged
        Dim strScript As String = ""
        Dim ctrl1 As String = Request.QueryString("ctrl1")
        Dim ctrl2 As String = Request.QueryString("ctrl2")

        Dim val1 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(0).ToString
        Dim val2 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(1).ToString

        strScript = "<SCRIPT type='text/javascript' language='javascript'>"
        strScript = strScript & "SetDeliveryPlan('" & ctrl1 & "','" & ctrl2 & "','" & val1 & "','" & val2 & "')"
        strScript = strScript & "</SCRIPT>"

        Page.ClientScript.RegisterStartupScript(Me.GetType, "key", strScript)
    End Sub
    Private Sub gvData_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvData.PageIndexChanging
        gvData.PageIndex = e.NewPageIndex
        gvData.DataSource = ViewState("PopDeliveryPlan.dsData")
        gvData.DataBind()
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
                ViewState("PopDeliveryPlan.dsData") = ""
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