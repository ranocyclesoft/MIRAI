Imports ClsMaxfoss

Public Class PopItemDN
    Inherits System.Web.UI.Page

    Dim strErrorMessage As String
    Dim TotalPage As Integer

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Page.IsPostBack Then
                ViewState("CurrentPage") = 1
                ViewState("SortColumn") = "DN.ItemParentCode"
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
            Dim DeliveryNoteItem As New clsExpedisi
            DeliveryNoteItem.SearchTermItemPop = " AND DN.isActive = 1 AND DN.PK_TrSalesOrderHeader = " & Session("Fk_TrSalesOrderHeader")
            DeliveryNoteItem.CurrentPageItemPop = 0
            DeliveryNoteItem.OrderTermItemPop = ViewState("SortColumn") & " " & ViewState("SortDirection")

            ViewState("PopItemDN.dsData") = ""
            Dim dsData As New DataSet
            If DeliveryNoteItem.RetrieveItemPopDN(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                gvData.DataSource = dvData
                gvData.DataBind()

                gvData.AllowPaging = True
                gvData.PageSize = 10
                ViewState("PopItemDN.dtData") = dsData
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            Throw
        End Try
    End Sub

    Sub GetDataSearch()
        Try
            Dim DeliveryNoteItem As New clsExpedisi
            DeliveryNoteItem.SearchTermItemPop = " AND DN.isActive = 1 AND DN.PK_TrSalesOrderHeader = " & Session("Fk_TrSalesOrderHeader")
            DeliveryNoteItem.CurrentPageItemPop = 0
            DeliveryNoteItem.OrderTermItemPop = ViewState("SortColumn") & " " & ViewState("SortDirection")
            DeliveryNoteItem.Search1PopItemDN = ViewState("Search1")
            ViewState("PopItemDN.dsData") = ""
            Dim dsData As New DataSet
            If DeliveryNoteItem.RetrieveItemPopDNSearch(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                gvData.DataSource = dvData
                gvData.DataBind()

                gvData.AllowPaging = True
                gvData.PageSize = 10
                ViewState("PopItemDN.dtData") = dsData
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

            Else
                ViewState("Search1") = txtSearchBy.Text
                ViewState("PopItemDN.dtData") = ""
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
        Dim ctrl4 As String = Request.QueryString("ctrl4")
        Dim ctrl5 As String = Request.QueryString("ctrl5")
        Dim ctrl6 As String = Request.QueryString("ctrl6")
        Dim ctrl7 As String = Request.QueryString("ctrl7")
        Dim ctrl8 As String = Request.QueryString("ctrl8")
        Dim ctrl9 As String = Request.QueryString("ctrl9")
        Dim ctrl10 As String = Request.QueryString("ctrl10")
        Dim val1 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(0).ToString
        Dim val2 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(1).ToString
        Dim val3 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(2).ToString
        Dim val4 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(3).ToString
        Dim val5 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(4).ToString
        Dim val6 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(5).ToString
        Dim val7 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(6).ToString
        Dim val8 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(7).ToString
        Dim val9 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(8).ToString
        Dim val10 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(9).ToString


        strScript = "<SCRIPT type='text/javascript' language='javascript'>"
        strScript = strScript & "SetItem('" & ctrl1 & "','" & ctrl2 & "','" & ctrl3 & "','" & ctrl4 & "','" & ctrl5 & "','" & ctrl6 & "','" & ctrl7 & "','" & ctrl8 & "','" & ctrl9 & "','" & ctrl10 & "','" & val1 & "','" & val2 & "','" & val3 & "','" & val4 & "','" & val5 & "','" & val6 & "','" & val7 & "','" & val8 & "','" & val9 & "','" & val10 & "')"
        strScript = strScript & "</SCRIPT>"

        Page.ClientScript.RegisterStartupScript(Me.GetType, "key", strScript)
    End Sub

    Private Sub gvData_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvData.PageIndexChanging
        gvData.PageIndex = e.NewPageIndex
        gvData.DataSource = ViewState("PopItemDN.dtData")
        gvData.DataBind()
    End Sub
End Class