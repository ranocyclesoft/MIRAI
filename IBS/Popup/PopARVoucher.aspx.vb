Imports ClsMaxfoss
Public Class PopARVoucher
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim TotalPage As Integer

    Sub GetData()
        Try
            Dim cARVoucher As New clsFinCon
            cARVoucher.SearchTermAR = " AND a.isActive = 1 and a.ApprovalStatus_AR = 'Full Approved' and a.IsCreatedNextProcess = 0 "
            cARVoucher.CurrentPageAR = 0
            cARVoucher.OrderTermAR = ViewState("SortColumn") & " " & ViewState("SortDirection")
            ViewState("PopARVoucher.dtData") = ""
            Dim dsData As New DataSet
            If cARVoucher.RetrieveARVoucherPop(dsData, strErrorMessage) Then

                Dim dvData As DataView = dsData.Tables(0).DefaultView
                'dvData.Sort = ViewState("SortColumn") & " " & ViewState("SortDirection")
                gvData.DataSource = dvData
                gvData.DataBind()

                gvData.AllowPaging = True
                gvData.PageSize = 10
                ViewState("PopARVoucher.dtData") = dsData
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
            Dim cARVoucher As New clsFinCon
            cARVoucher.SearchTermAR = " AND a.isActive = 1 and a.ApprovalStatus_AR = 'Full Approved' and IsCreatedNextProcess = 0 "
            cARVoucher.CurrentPageAR = ViewState("CurrentPage")
            cARVoucher.strSearch1AR = ViewState("Search1")
            'cARVoucher.strSearch2PayrollProcess = ViewState("Search2")
            cARVoucher.OrderTermAR = ViewState("SortColumn") & " " & ViewState("SortDirection")
            ViewState("PopARVoucher.dtData") = ""
            Dim dsData As New DataSet
            If cARVoucher.RetrieveARVoucherSearchPop(dsData, strErrorMessage) Then

                Dim dvData As DataView = dsData.Tables(0).DefaultView
                'dvData.Sort = ViewState("SortColumn") & " " & ViewState("SortDirection")
                gvData.DataSource = dvData
                gvData.DataBind()

                gvData.AllowPaging = True
                gvData.PageSize = 10
                ViewState("PopARVoucher.dtData") = dsData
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
                ViewState("SortColumn") = "ReceivableVoucherDate"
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
        gvData.DataSource = ViewState("PopARVoucher.dtData")
        gvData.DataBind()
    End Sub

    Private Sub gvData_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvData.SelectedIndexChanged
        Dim strScript As String = ""
        Dim ctrl1 As String = Request.QueryString("ctrl1")
        Dim ctrl2 As String = Request.QueryString("ctrl2")
        Dim ctrl3 As String = Request.QueryString("ctrl3")
        Dim ctrl4 As String = Request.QueryString("ctrl4")
        Dim ctrl5 As String = Request.QueryString("ctrl5")

        Dim val1 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(0).ToString
        Dim val2 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(1).ToString
        Dim val3 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(3).ToString
        Dim val4 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(4).ToString
        Dim val5 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(5).ToString

        strScript = "<SCRIPT type='text/javascript' language='javascript'>"
        strScript = strScript & "SetARVoucherValue('" & ctrl1 & "','" & ctrl2 & "','" & ctrl3 & "','" & ctrl4 & "','" & ctrl5 & "','" & val1 & "','" & val2 & "','" & val3 & "','" & val4 & "','" & val5 & "')"
        strScript = strScript & "</SCRIPT>"


        Page.ClientScript.RegisterStartupScript(Me.GetType, "key", strScript)
    End Sub

    Protected Sub gvData_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvData.Sorting
        Try
            If String.Compare(ViewState("SortColumn"), e.SortExpression) = 0 Then
                If ViewState("SortDirection") = "ASC" Then ViewState("SortDirection") = "DESC" Else ViewState("SortDirection") = "ASC"
            End If
            ViewState("SortColumn") = e.SortExpression
            If ViewState("Search1") Is Nothing Then ' And ViewState("Search2") Is Nothing Then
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
                ViewState("PopARVoucher.dtData") = ""
                ViewState("CurrentPage") = 1

                gvData.PageIndex = 0
                GetDataSearch()
            Else
                ddlSearhBy.SelectedValue = "2"
                ViewState("Search1") = ""
                'ViewState("Search2") = txtSearchBy.Text
                ViewState("PopARVoucher.dtData") = ""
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