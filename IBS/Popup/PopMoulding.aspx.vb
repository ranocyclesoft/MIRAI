Imports ClsMaxfoss

Public Class PopMoulding
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim TotalPage As Integer

    Sub GetData()
        Try
            Dim cEmployee As New ClsPPIC
            cEmployee.SearchTermMoulding = " AND su.isActive = 1"
            cEmployee.CurrentPageMoulding = 0
            cEmployee.OrderTermMoulding = ViewState("SortColumn") & " " & ViewState("SortDirection")
            ViewState("PopMoulding.dtData") = ""
            Dim dsData As New DataSet
            If cEmployee.RetrieveMoulding(dsData, strErrorMessage) Then

                Dim dvData As DataView = dsData.Tables(0).DefaultView
                gvData.DataSource = dvData
                gvData.DataBind()

                gvData.AllowPaging = True
                gvData.PageSize = 10
                ViewState("PopMoulding.dtData") = dsData
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            Throw
        End Try
    End Sub

    Sub GetDataSearch()
        Try
            Dim cEmployee As New ClsPPIC
            cEmployee.SearchTermMoulding = " AND su.isActive = 1 "
            cEmployee.CurrentPageMoulding = ViewState("CurrentPage")
            cEmployee.strSearch1Moulding = ViewState("Search1")
            cEmployee.strSearch2Moulding = ViewState("Search2")
            cEmployee.OrderTermMoulding = ViewState("SortColumn") & " " & ViewState("SortDirection")
            ViewState("PopMoulding.dtData") = ""
            Dim dsData As New DataSet
            If cEmployee.RetrieveMouldingSearch(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                gvData.DataSource = dvData
                gvData.DataBind()

                gvData.AllowPaging = True
                gvData.PageSize = 10
                ViewState("PopMoulding.dtData") = dsData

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
                ViewState("SortColumn") = "ToolingCode"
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
        gvData.DataSource = ViewState("PopMoulding.dtData")
        gvData.DataBind()
    End Sub

    Private Sub gvData_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvData.SelectedIndexChanged
        Dim strScript As String = ""
        Dim ctrl1 As String = Request.QueryString("ctrl1")
        Dim ctrl2 As String = Request.QueryString("ctrl2")
        Dim ctrl3 As String = Request.QueryString("ctrl3")
        Dim val1 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(0).ToString
        Dim val2 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(1).ToString
        Dim val3 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(2).ToString
        strScript = "<SCRIPT type='text/javascript' language='javascript'>"
        strScript = strScript & "SetMouldingValue('" & ctrl1 & "','" & ctrl2 & "','" & ctrl3 & "','" & val1 & "','" & val2 & "','" & val3 & "')"
        strScript = strScript & "</SCRIPT>"

        Page.ClientScript.RegisterStartupScript(Me.GetType, "key", strScript)
        Me.Dispose()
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
                ViewState("PopMoulding.dtData") = ""
                ViewState("CurrentPage") = 1

                gvData.PageIndex = 0
                GetDataSearch()
            Else
                ddlSearhBy.SelectedValue = "2"
                ViewState("Search1") = ""
                ViewState("Search2") = txtSearchBy.Text
                ViewState("PopMoulding.dtData") = ""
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