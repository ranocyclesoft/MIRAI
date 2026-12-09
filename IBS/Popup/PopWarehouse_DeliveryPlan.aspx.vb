Imports ClsMaxfoss

Public Class PopWarehouse_DeliveryPlan
    Inherits System.Web.UI.Page

    Dim strErrorMessage As String
    Dim TotalPage As Integer

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Page.IsPostBack Then
                ViewState("CurrentPage") = 1
                ViewState("SortColumn") = "WarehouseName"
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
            Dim GetWH As New clsExpedisi
            GetWH.SearchTermPopDeliveryPlanWH = " AND WarehouseName LIKE '%finished goods%' "
            GetWH.CurrentPagePopDeliveryPlanWH = 0
            GetWH.OrderTermPopDeliveryPlanWH = ViewState("SortColumn") & " " & ViewState("SortDirection")

            ViewState("PopWh.dsData") = ""
            Dim dsData As New DataSet
            If GetWH.RetrieveWarehouse_DeliveryPlan(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                gvData.DataSource = dvData
                gvData.DataBind()

                gvData.AllowPaging = True
                gvData.PageSize = 10
                ViewState("PopWh.dtData") = dsData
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
        strScript = strScript & "SetWarehouse('" & ctrl1 & "','" & ctrl2 & "','" & val1 & "','" & val2 & "')"
        strScript = strScript & "</SCRIPT>"

        Page.ClientScript.RegisterStartupScript(Me.GetType, "key", strScript)
    End Sub
End Class