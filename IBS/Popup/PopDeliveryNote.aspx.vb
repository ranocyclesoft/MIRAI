Imports ClsMaxfoss

Public Class PopDeliveryNote
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim TotalPage As Integer

    Sub GetData()
        Try
            Dim cDeliveryNote As New clsFinCon
            cDeliveryNote.SearchTermDeliveryNote = " AND f.isActive = 1 and f.isCreatedNextProcess = 0 and f.ApprovalStatus_DN = 'Full Approved' and f.DeliveryNote_Close = 1 and f.DeliveryNote_CancelSI = 0 and f.DeliveryNote_CancelSO = 0 and f.DeliveryNote_Cancel = 0 and j.Fk_MsCustomer = " & Session("hfCust")

            'cDeliveryNote.SearchTermDeliveryNote = " AND e.isActive = 1 and e.isCreatedNextProcess = 0 and e.ApprovalStatus_DN = 'Full Approved' and e.DeliveryNote_Close = 1 and e.DeliveryNote_CancelSI = 0 and e.DeliveryNote_CancelSO = 0 and e.DeliveryNote_Cancel = 0 and e.Fk_Customer = " & Session("hfCust")
            cDeliveryNote.CurrentPageDeliveryNote = 0
            cDeliveryNote.OrderTermDeliveryNote = ViewState("SortColumn") & " " & ViewState("SortDirection")
            ViewState("PopDeliveryNote.dtData") = ""
            Dim dsData As New DataSet
            If cDeliveryNote.RetrieveDeliveryNotePop(dsData, strErrorMessage) Then

                Dim dvData As DataView = dsData.Tables(0).DefaultView
                'dvData.Sort = ViewState("SortColumn") & " " & ViewState("SortDirection")
                gvData.DataSource = dvData
                gvData.DataBind()

                gvData.AllowPaging = True
                gvData.PageSize = 10
                ViewState("PopDeliveryNote.dtData") = dsData
                'TotalPage = Math.Ceiling(dsData.Tables(1).Rows(0).Item("TotalRow") / 10)
                'ViewState("TotalPage") = TotalPage
                'lblTotalPage.Text = " of " & TotalPage
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            Throw
        End Try
    End Sub

    Sub GetDataSearch()
        Try
            Dim cDeliveryNote As New clsFinCon
            cDeliveryNote.SearchTermDeliveryNote = " AND f.isActive = 1 and f.isCreatedNextProcess = 0 and f.ApprovalStatus_DN = 'Full Approved' and f.DeliveryNote_Close = 1 and f.DeliveryNote_CancelSI = 0 and f.DeliveryNote_CancelSO = 0 and f.DeliveryNote_Cancel = 0 and j.Fk_MsCustomer = " & Session("hfCust")

            'cDeliveryNote.SearchTermDeliveryNote = " AND e.isActive = 1 and e.isCreatedNextProcess = 0 and e.ApprovalStatus_DN = 'Full Approved' and e.DeliveryNote_Close = 1 and e.DeliveryNote_CancelSI = 0 and e.DeliveryNote_CancelSO = 0 and e.DeliveryNote_Cancel = 0  and e.Fk_Customer = " & Session("hfCust")
            cDeliveryNote.CurrentPageDeliveryNote = ViewState("CurrentPage")
            cDeliveryNote.strSearch1DeliveryNote = ViewState("Search1")
            'cDeliveryNote.strSearch2DeliveryNote = ViewState("Search2")
            cDeliveryNote.OrderTermDeliveryNote = ViewState("SortColumn") & " " & ViewState("SortDirection")
            ViewState("PopDeliveryNote.dtData") = ""
            Dim dsData As New DataSet
            If cDeliveryNote.RetrieveDeliveryNoteSearchPop(dsData, strErrorMessage) Then

                Dim dvData As DataView = dsData.Tables(0).DefaultView
                'dvData.Sort = ViewState("SortColumn") & " " & ViewState("SortDirection")
                gvData.DataSource = dvData
                gvData.DataBind()

                gvData.AllowPaging = True
                gvData.PageSize = 10
                ViewState("PopDeliveryNote.dtData") = dsData
                'TotalPage = Math.Ceiling(dsData.Tables(1).Rows(0).Item("TotalRow") / 50)
                'ViewState("TotalPage") = TotalPage
                'lblTotalPage.Text = " of " & TotalPage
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
                ViewState("SortColumn") = "DeliveryNoteDate"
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
        gvData.DataSource = ViewState("PopDeliveryNote.dtData")
        gvData.DataBind()
    End Sub

    Private Sub gvData_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvData.SelectedIndexChanged
        Dim strScript As String = ""
        Dim ctrl1 As String = Request.QueryString("ctrl1")
        Dim ctrl2 As String = Request.QueryString("ctrl2")
        Dim ctrl3 As String = Request.QueryString("ctrl3")
        'Dim ctrl4 As String = Request.QueryString("ctrl4")

        Dim val1 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(0).ToString
        Dim val2 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(1).ToString
        Dim val3 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(4).ToString
        'Dim val4 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(3).ToString

        strScript = "<SCRIPT type='text/javascript' language='javascript'>"
        strScript = strScript & "SetDeliveryNoteValue('" & ctrl1 & "','" & ctrl2 & "','" & ctrl3 & "','" & val1 & "','" & val2 & "','" & val3 & "')"
        strScript = strScript & "</SCRIPT>"


        Page.ClientScript.RegisterStartupScript(Me.GetType, "key", strScript)
    End Sub

    Protected Sub gvData_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvData.Sorting
        Try
            If String.Compare(ViewState("SortColumn"), e.SortExpression) = 0 Then
                If ViewState("SortDirection") = "ASC" Then ViewState("SortDirection") = "DESC" Else ViewState("SortDirection") = "ASC"
            End If
            ViewState("SortColumn") = e.SortExpression
            If ViewState("Search1") Is Nothing Then 'And ViewState("Search2") Is Nothing Then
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
                'ViewState("Search2") = ""
                GetData()
            ElseIf ddlSearhBy.SelectedValue = "1" Then
                ViewState("Search1") = txtSearchBy.Text
                'ViewState("Search2") = ""
                ViewState("PopDeliveryNote.dtData") = ""
                ViewState("CurrentPage") = 1

                gvData.PageIndex = 0
                GetDataSearch()
            Else
                ddlSearhBy.SelectedValue = "2"
                ViewState("Search1") = ""
                'ViewState("Search2") = txtSearchBy.Text
                ViewState("PopDeliveryNote.dtData") = ""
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