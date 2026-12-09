Imports ClsMaxfoss


Public Class PopItemAndAsset_DeliveryNote
    Inherits System.Web.UI.Page

    Dim strErrorMessage As String
    Dim TotalPage As Integer

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Page.IsPostBack Then
                ViewState("CurrentPage") = 1
                ViewState("SortColumn") = "TypesOfPurpose"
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
            Dim getItemAndAsset As New clsExpedisi
            getItemAndAsset.SearchTermItemAssetPop = " AND A.DeliveryType_Plan = '" & Session("DeliveryType_Plan") & "' AND A.Fk_TrDeliveryPlanHeader = " & Session("Fk_TrDeliveryPlanHeader") & " AND A.TripNo_Plan = " & Session("TripNo_Plan")
            getItemAndAsset.CurrentPageItemAssetPop = 0
            getItemAndAsset.OrderTermItemAssetPop = ViewState("SortColumn") & " " & ViewState("SortDirection")

            ViewState("PopItemAndAsset_DeliveryNote.dsData") = ""
            Dim dsData As New DataSet
            If getItemAndAsset.DeliveryNote_PopItemAndAsset(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                gvData.DataSource = dvData
                Dim DeliveryType = dvData(0)(3).ToString
                If DeliveryType = "Internal" Then
                    gvData.Columns(4).Visible = False
                    gvData.Columns(5).Visible = False
                    gvData.Columns(8).Visible = False
                    gvData.Columns(15).Visible = False

                    gvData.Columns(3).Visible = True
                    gvData.Columns(6).Visible = True
                    gvData.Columns(7).Visible = True
                Else
                    gvData.Columns(3).Visible = False
                    gvData.Columns(6).Visible = False
                    gvData.Columns(7).Visible = False

                    gvData.Columns(4).Visible = True
                    gvData.Columns(5).Visible = True
                    gvData.Columns(8).Visible = True
                    gvData.Columns(15).Visible = True
                End If

                gvData.DataBind()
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
        strScript = strScript & "SetItemAndAsset('" & ctrl1 & "','" & ctrl2 & "','" & val1 & "','" & val2 & "')"
        strScript = strScript & "</SCRIPT>"

        Page.ClientScript.RegisterStartupScript(Me.GetType, "key", strScript)
    End Sub
End Class