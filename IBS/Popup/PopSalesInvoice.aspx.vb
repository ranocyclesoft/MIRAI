Imports ClsMaxfoss


Public Class PopSalesInvoice
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim TotalPage As Integer

    Sub GetData()
        Try
            Dim cSalesInvoice As New clsFinCon
            If cbSevendays.Checked = True Then
                cSalesInvoice.SearchTermSI = " AND a.isActive = 1 and a.ApprovalStatus_SI = 'Full Approved' and a.IsCreatedNextProcess = 0 and 7 >= datediff(day,getdate(), a.duedate) and a.Fk_MsCustomer = " & Session("ARPlant")
            Else
                cSalesInvoice.SearchTermSI = " AND a.isActive = 1 and a.ApprovalStatus_SI = 'Full Approved' and a.IsCreatedNextProcess = 0 and a.Fk_MsCustomer = " & Session("ARPlant")

            End If



            cSalesInvoice.CurrentPageSI = 0
            cSalesInvoice.OrderTermSI = ViewState("SortColumn") & " " & ViewState("SortDirection")
            ViewState("PopSalesInvoice.dtData") = ""
            Dim dsData As New DataSet
            If cSalesInvoice.RetrieveSalesInvoicePop(dsData, strErrorMessage) Then

                Dim dvData As DataView = dsData.Tables(0).DefaultView
                'dvData.Sort = ViewState("SortColumn") & " " & ViewState("SortDirection")
                gvData.DataSource = dvData
                gvData.DataBind()

                gvData.AllowPaging = True
                gvData.PageSize = 10
                ViewState("PopSalesInvoice.dtData") = dsData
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
            Dim cSalesInvoice As New clsFinCon


            If cbSevendays.Checked = True Then
                cSalesInvoice.SearchTermSI = " AND a.isActive = 1 and a.ApprovalStatus_SI = 'Full Approved' and a.IsCreatedNextProcess = 0 and 7 >= datediff(day,getdate(), a.duedate) and a.Fk_MsCustomer = " & Session("ARPlant")
            Else
                cSalesInvoice.SearchTermSI = " AND a.isActive = 1 and a.ApprovalStatus_SI = 'Full Approved' and a.IsCreatedNextProcess = 0 and a.Fk_MsCustomer = " & Session("ARPlant")

            End If

            cSalesInvoice.CurrentPageSI = ViewState("CurrentPage")
            cSalesInvoice.strSearch1SI = ViewState("Search1")
            cSalesInvoice.strSearch2SI = ViewState("Search2")
            cSalesInvoice.OrderTermSI = ViewState("SortColumn") & " " & ViewState("SortDirection")
            ViewState("PopSalesInvoice.dtData") = ""
            Dim dsData As New DataSet
            If cSalesInvoice.RetrieveSalesInvoiceSearchPop(dsData, strErrorMessage) Then

                Dim dvData As DataView = dsData.Tables(0).DefaultView
                'dvData.Sort = ViewState("SortColumn") & " " & ViewState("SortDirection")
                gvData.DataSource = dvData
                gvData.DataBind()

                gvData.AllowPaging = True
                gvData.PageSize = 10
                ViewState("PopSalesInvoice.dtData") = dsData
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
                ViewState("SortColumn") = "InvoiceDate"
                ViewState("SortDirection") = "desc"
                GetData()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    Private Sub gvData_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvData.PageIndexChanging
        gvData.PageIndex = e.NewPageIndex
        gvData.DataSource = ViewState("PopSalesInvoice.dtData")
        gvData.DataBind()
    End Sub

    Private Sub gvData_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvData.SelectedIndexChanged
        Dim strScript As String = ""
        Dim ctrl1 As String = Request.QueryString("ctrl1")
        Dim ctrl2 As String = Request.QueryString("ctrl2")
        Dim ctrl3 As String = Request.QueryString("ctrl3")
        Dim ctrl4 As String = Request.QueryString("ctrl4")



        Dim val1 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(0).ToString
        Dim val2 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(1).ToString
        Dim val3 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(5).ToString
        Dim val4 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(6).ToString

        strScript = "<SCRIPT type='text/javascript' language='javascript'>"
        strScript = strScript & "SetSalesInvoiceValue('" & ctrl1 & "','" & ctrl2 & "','" & ctrl3 & "','" & ctrl4 & "','" & val1 & "','" & val2 & "','" & val3 & "','" & val4 & "')"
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
                ViewState("PopSalesInvoice.dtData") = ""
                ViewState("CurrentPage") = 1

                gvData.PageIndex = 0
                GetDataSearch()
            Else
                ddlSearhBy.SelectedValue = "2"
                ViewState("Search1") = ""
                ViewState("Search2") = txtSearchBy.Text
                ViewState("PopSalesInvoice.dtData") = ""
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