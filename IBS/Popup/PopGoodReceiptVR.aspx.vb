Imports ClsMaxfoss

Public Class PopGoodReceiptVR
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim TotalPage As Integer

    Sub GetData()
        Try
            
            Dim cGoodReceipt As New clsPurchasing
            cGoodReceipt.SearchTermGoodsReceive = " AND a.isActive = 1 and a.ApprovalStatus_GR = 'Full Approved' and a.Fk_Supplier = " & Session("hfrvsupplier")
            cGoodReceipt.CurrentPageGoodsReceive = 0
            cGoodReceipt.OrderTermGoodsReceive = ViewState("SortColumn") & " " & ViewState("SortDirection")
            ViewState("PopGoodReceiptVR.dtData") = ""
            Dim dsData As New DataSet
            If cGoodReceipt.RetrieveGoodsReceiveVRPop(dsData, strErrorMessage) Then

                Dim dvData As DataView = dsData.Tables(0).DefaultView
                'dvData.Sort = ViewState("SortColumn") & " " & ViewState("SortDirection")
                gvData.DataSource = dvData
                gvData.DataBind()

                gvData.AllowPaging = True
                gvData.PageSize = 10
                ViewState("PopGoodReceiptVR.dtData") = dsData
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
            Dim cGoodReceipt As New clsPurchasing
            cGoodReceipt.SearchTermGoodsReceive = " AND a.isActive = 1 and a.ApprovalStatus_GR = 'Full Approved' "
            cGoodReceipt.CurrentPageGoodsReceive = ViewState("CurrentPage")
            'cGoodReceipt.strSearch1GoodsReceive = ViewState("Search1")
            cGoodReceipt.strSearch5GoodsReceive = ViewState("Search1")
            cGoodReceipt.strSearch2GoodsReceive = ViewState("Search2")
            cGoodReceipt.OrderTermGoodsReceive = ViewState("SortColumn") & " " & ViewState("SortDirection")
            ViewState("PopGoodReceiptVR.dtData") = ""
            Dim dsData As New DataSet
            If cGoodReceipt.RetrieveGoodsReceiveVRSearchPop(dsData, strErrorMessage) Then

                Dim dvData As DataView = dsData.Tables(0).DefaultView
                'dvData.Sort = ViewState("SortColumn") & " " & ViewState("SortDirection")
                gvData.DataSource = dvData
                gvData.DataBind()

                gvData.AllowPaging = True
                gvData.PageSize = 10
                ViewState("PopGoodReceiptVR.dtData") = dsData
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
    Private Sub PilihDataGRVR()
        Dim TotalAmount As Double
        TotalAmount = 0
        Dim strScript As String = ""
        Dim ctrl1 As String = Request.QueryString("ctrl1")
        Dim ctrl2 As String = Request.QueryString("ctrl2")
        Dim ctrl3 As String = Request.QueryString("ctrl3")
        Dim ctrl4 As String = Request.QueryString("ctrl4")
        Dim ctrl5 As String = Request.QueryString("ctrl5")
        Dim ctrl6 As String = Request.QueryString("ctrl6")
        Dim ctrl7 As String = Request.QueryString("ctrl7")
        Dim ctrl8 As String = Request.QueryString("ctrl8")
        Dim val1 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(0).ToString
        Dim val2 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(1).ToString
        Dim val3 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(2).ToString
        Dim val4 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(3).ToString
        Dim val5 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(8).ToString
        Dim val6 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(5).ToString
        Dim val7 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(6).ToString
        Dim val8 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(7).ToString
        strScript = "<SCRIPT type='text/javascript' language='javascript'>"
        'strScript = strScript & "SetGoodReceiptVRValue('" & ctrl1 & "','" & ctrl2 & "','" & ctrl3 & "','" & ctrl4 & "','" & ctrl5 & "','" & ctrl6 & "','" & ctrl7 & "','" & ctrl8 & "','" & val1 & "','" & val2 & "','" & val3 & "','" & val4 & "','" & val5 & "','" & val6 & "','" & val7 & "','" & val8 & "')"
        strScript = strScript & "SetGoodReceiptVRValue('" & ctrl1 & "','" & ctrl2 & "','" & ctrl3 & "','" & ctrl4 & "','" & ctrl5 & "','" & val1 & "','" & val2 & "','" & val3 & "','" & val4 & "','" & val5 & "')"
        strScript = strScript & "</SCRIPT>"
        Page.ClientScript.RegisterStartupScript(Me.GetType, "key", strScript)
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            If Not Page.IsPostBack Then
                ViewState("CurrentPage") = 1
                'txtCurrentPage.Text = "1"
                ViewState("SortColumn") = "GoodReceiveDate"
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
        gvData.DataSource = ViewState("PopGoodReceiptVR.dtData")
        gvData.DataBind()
    End Sub

    Private Sub gvData_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvData.SelectedIndexChanged
        'Dim strScript As String = ""
        'Dim ctrl1 As String = Request.QueryString("ctrl1")
        'Dim ctrl2 As String = Request.QueryString("ctrl2")
        'Dim ctrl3 As String = Request.QueryString("ctrl3")
        'Dim ctrl4 As String = Request.QueryString("ctrl4")
        'Dim ctrl5 As String = Request.QueryString("ctrl5")
        'Dim ctrl6 As String = Request.QueryString("ctrl6")
        'Dim ctrl7 As String = Request.QueryString("ctrl7")
        'Dim ctrl8 As String = Request.QueryString("ctrl8")

        'Dim val1 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(0).ToString
        'Dim val2 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(1).ToString
        'Dim val3 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(2).ToString
        'Dim val4 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(3).ToString
        'Dim val5 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(4).ToString
        'Dim val6 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(5).ToString
        'Dim val7 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(6).ToString
        'Dim val8 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(7).ToString

        'strScript = "<SCRIPT type='text/javascript' language='javascript'>"
        'strScript = strScript & "SetGoodReceiptVRValue('" & ctrl1 & "','" & ctrl2 & "','" & ctrl3 & "','" & ctrl4 & "','" & ctrl5 & "','" & ctrl6 & "','" & ctrl7 & "','" & ctrl8 & "','" & val1 & "','" & val2 & "','" & val3 & "','" & val4 & "','" & val5 & "','" & val6 & "','" & val7 & "','" & val8 & "')"
        'strScript = strScript & "</SCRIPT>"

        'Page.ClientScript.RegisterStartupScript(Me.GetType, "key", strScript)
        PilihDataGRVR()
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
        Dim cGoodReceipt As New clsPurchasing
        Try
            If ddlSearhBy.SelectedValue = "0" Then
                txtSearchBy.Text = ""
                ViewState("Search1") = ""
                ViewState("Search2") = ""
                GetData()
            ElseIf ddlSearhBy.SelectedValue = "1" Then
                ViewState("Search1") = txtSearchBy.Text
                ViewState("Search2") = ""
                ViewState("PopGoodReceiptVR.dtData") = ""
                ViewState("CurrentPage") = 1

                gvData.PageIndex = 0
                GetDataSearch()
            Else
                ddlSearhBy.SelectedValue = "2"
                ViewState("Search1") = ""
                ViewState("Search2") = txtSearchBy.Text
                ViewState("PopGoodReceiptVR.dtData") = ""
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