Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class SalesOrder_View
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim TotalPage As Integer


    Private Function ChangeDateFormat(ByVal DatToConvert As String) As String
        Dim StrReturn As String = DatToConvert

        If String.IsNullOrEmpty(StrReturn) Then
            Return StrReturn
        Else
            Select Case StrReturn.Split("-")(1)
                Case "Jan"
                    StrReturn = StrReturn.Split("-")(2) & "-01-" & StrReturn.Split("-")(0)
                Case "Feb"
                    StrReturn = StrReturn.Split("-")(2) & "-02-" & StrReturn.Split("-")(0)
                Case "Mar"
                    StrReturn = StrReturn.Split("-")(2) & "-03-" & StrReturn.Split("-")(0)
                Case "Apr"
                    StrReturn = StrReturn.Split("-")(2) & "-04-" & StrReturn.Split("-")(0)
                Case "May"
                    StrReturn = StrReturn.Split("-")(2) & "-05-" & StrReturn.Split("-")(0)
                Case "Jun"
                    StrReturn = StrReturn.Split("-")(2) & "-06-" & StrReturn.Split("-")(0)
                Case "Jul"
                    StrReturn = StrReturn.Split("-")(2) & "-07-" & StrReturn.Split("-")(0)
                Case "Aug"
                    StrReturn = StrReturn.Split("-")(2) & "-08-" & StrReturn.Split("-")(0)
                Case "Sep"
                    StrReturn = StrReturn.Split("-")(2) & "-09-" & StrReturn.Split("-")(0)
                Case "Oct"
                    StrReturn = StrReturn.Split("-")(2) & "-10-" & StrReturn.Split("-")(0)
                Case "Nov"
                    StrReturn = StrReturn.Split("-")(2) & "-11-" & StrReturn.Split("-")(0)
                Case "Dec"
                    StrReturn = StrReturn.Split("-")(2) & "-12-" & StrReturn.Split("-")(0)
            End Select
        End If

        Return StrReturn
    End Function

    Sub GetDataSearch()
        Try
            Dim cSalesOrder As New clsSales
            cSalesOrder.SearchTerm = " AND a.isActive = 1"
            cSalesOrder.CurrentPage = ViewState("CurrentPage")
            cSalesOrder.strSearch1 = ChangeDateFormat(ViewState("Search1"))
            cSalesOrder.strSearch2 = ChangeDateFormat(ViewState("Search2"))
            'cSalesOrder.strSearch3 = ViewState("Search3")
            'cSalesOrder.strSearch4 = ViewState("Search4")
            cSalesOrder.strSearch5 = ViewState("Search5")
            cSalesOrder.strSearch6 = ViewState("Search6")

            cSalesOrder.OrderTerm = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cSalesOrder.RetrieveSalesOrderViewSearch(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                gvData.DataSource = dvData
                gvData.DataBind()

                TotalPage = Math.Ceiling(dsData.Tables(1).Rows(0).Item("TotalRow") / 10)
                ViewState("TotalPage") = TotalPage
                lblTotalPage.Text = " of " & TotalPage
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            Throw
        End Try
    End Sub
    Sub GetData()
        Try
            Dim cSalesOrder As New clsSales
            cSalesOrder.SearchTerm = " AND a.isActive = 1"
            cSalesOrder.CurrentPage = ViewState("CurrentPage")
            cSalesOrder.OrderTerm = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cSalesOrder.RetrieveSalesOrderView(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                gvData.DataSource = dvData
                gvData.DataBind()

                TotalPage = Math.Ceiling(dsData.Tables(1).Rows(0).Item("TotalRow") / 10)
                ViewState("TotalPage") = TotalPage
                lblTotalPage.Text = " of " & TotalPage
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            Throw
        End Try
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Dim cSalesOrder As New clsSales
            Dim dsdata1 As New DataSet
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")

                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            btnCustomer.Attributes.Add("onclick", "javascript:return OpenPopupCustomer('" & hfCustomer.ClientID & "','" & txtCustomer.ClientID & "')")
                            txtCustomer.Attributes.Add("readonly", "readonly")


                            'btnBrowseItemCode.Attributes.Add("onclick", "javascript:return OpenPopupItem('" & hfItemCode.ClientID & "','" & txtItemCode.ClientID & "','" & txtItemName.ClientID & "')")
                            'txtItemCode.Attributes.Add("readonly", "readonly")
                            'txtItemName.Attributes.Add("readonly", "readonly")


                            ' txtItemName.Enabled = False

                            cSalesOrder.PICBySO = Session("UserPK")
                            cSalesOrder.PICDateSO = Date.Now
                            cSalesOrder.PageSO = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cSalesOrder.DescriptionSO = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cSalesOrder.CreateAccessTrailSalesOrder(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            If Not Row.Item("isAdd_GroupAccess") Then btnNew.Visible = False
                            If Not Row.Item("isEdit_GroupAccess") Then gvData.Columns(7).Visible = False
                            If Not Row.Item("isDelete_GroupAccess") Then gvData.Columns(8).Visible = False

                            'hfItemCode.Value = 0
                            'hfItemName.Value = 0
                            hfCustomer.Value = 0


                        End If
                    End If
                Next
            Else
                Response.Redirect("default.aspx")
            End If

            If Not Page.IsPostBack Then
                ViewState("CurrentPage") = 1
                txtCurrentPage.Text = "1"
                ViewState("SortColumn") = "SalesOrderDate"
                ViewState("SortDirection") = "desc"
                GetData()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvData.PageIndexChanging
        Try
            gvData.PageIndex = e.NewPageIndex
            'If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing Then
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_SelectedIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSelectEventArgs) Handles gvData.SelectedIndexChanging
        Try
            gvData.SelectedIndex = e.NewSelectedIndex
            Session("SalesOrderDetail.Code") = ""
            Session("SalesOrderDetail.Code") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("SalesOrder_Detail.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvData.RowDeleting
        Try
            gvData.SelectedIndex = e.RowIndex
            Session("SalesOrderDelete.Code") = ""
            Session("SalesOrderDelete.Code") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("SalesOrder_Delete.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvData.RowEditing
        Try
            gvData.SelectedIndex = e.NewEditIndex
            Session("SalesOrderEdit.Code") = ""
            Session("SalesOrderEdit.Code") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("SalesOrder_Edit.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvData_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvData.RowCommand
        Try
            If e.CommandName.Equals("Close") Then
                gvData.SelectedIndex = e.CommandArgument
                Session("SalesOrderClose.Code") = ""
                Session("SalesOrderClose.Code") = gvData.SelectedDataKey.Item(0)

                Response.Redirect("SalesOrder_Close.aspx")
            ElseIf e.CommandName.Equals("Cancel") Then
                gvData.SelectedIndex = e.CommandArgument
                Session("SalesOrderCancel.Code") = ""
                Session("SalesOrderCancel.Code") = gvData.SelectedDataKey.Item(0)

                Response.Redirect("SalesOrder_Cancel.aspx")
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    'Protected Sub gvData_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvData.RowCommand
    '    Try
    '        If e.CommandName.Equals("Close") Then
    '            gvData.SelectedIndex = e.CommandArgument
    '            Session("SalesOrderClose.Code") = ""
    '            Session("SalesOrderClose.Code") = gvData.SelectedDataKey.Item(0)

    '            Response.Redirect("SalesOrder_Close.aspx")
    '        End If
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub


    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            strErrorMessage = ""
            If txtSOStartDate.Text = "" And txtSOEndDate.Text <> "" Then
                strErrorMessage += "Sales Order Start Date Must Be Filled In.<br />"
            End If
            If txtSOStartDate.Text <> "" And txtSOEndDate.Text = "" Then
                strErrorMessage += "Sales Order End Date Must Be Filled In.<br />"
            End If


            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            ViewState("Search1") = txtSOStartDate.Text
            ViewState("Search2") = txtSOEndDate.Text
            'ViewState("Search3") = hfItemCode.Value
            'ViewState("Search4") = hfItemName.Value
            ViewState("Search5") = txtSOCode.Text
            ViewState("Search6") = hfCustomer.Value

            ViewState("CurrentPage") = 1
            txtCurrentPage.Text = ViewState("CurrentPage")
            gvData.PageIndex = 0
            GetDataSearch()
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
            'If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing Then
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnFirst_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnFirst.Click
        Try
            ViewState("CurrentPage") = 1
            txtCurrentPage.Text = ViewState("CurrentPage")
            'If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing Then
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnPrevious_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPrevious.Click
        Try
            ViewState("CurrentPage") = ViewState("CurrentPage") - 1
            If ViewState("CurrentPage") < 1 Then ViewState("CurrentPage") = 1
            txtCurrentPage.Text = ViewState("CurrentPage")
            'If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing Then
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnNext_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnNext.Click
        Try
            ViewState("CurrentPage") = ViewState("CurrentPage") + 1
            If ViewState("CurrentPage") > ViewState("TotalPage") Then ViewState("CurrentPage") = ViewState("TotalPage")
            txtCurrentPage.Text = ViewState("CurrentPage")
            'If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing Then
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnLast_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLast.Click
        Try
            ViewState("CurrentPage") = ViewState("TotalPage")
            txtCurrentPage.Text = ViewState("CurrentPage")
            'If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing Then
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnGo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGo.Click
        Try
            If Not IsNumeric(txtCurrentPage.Text) Then
                Throw New Exception("Page Number Must Be Numeric Only")
            End If

            ViewState("CurrentPage") = txtCurrentPage.Text
            If ViewState("CurrentPage") > ViewState("TotalPage") Then ViewState("CurrentPage") = ViewState("TotalPage")
            If ViewState("CurrentPage") < 1 Then ViewState("CurrentPage") = 1
            txtCurrentPage.Text = ViewState("CurrentPage")
            'If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing Then
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnNew_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnNew.Click
        Response.Redirect("SalesOrder_Add.aspx")
    End Sub


    Protected Sub gvData_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvData.RowDataBound
        Try

            If e.Row.RowType = DataControlRowType.DataRow Then
                'If e.Row.Cells(5).Text = "Full Approved" And e.Row.Cells(6).Text <> "&nbsp;" Then
                '    e.Row.Cells(10).Enabled = False
                '    e.Row.Cells(11).Enabled = False
                '    e.Row.Cells(13).Enabled = False
                Dim dattime1 As Date = e.Row.Cells(1).Text
                Dim dattime2 As Date = Date.Now
                '    If e.Row.Cells(5).Text <> "&nbsp;" Then
                '        e.Row.Cells(12).Enabled = False
                '        e.Row.Cells(13).Enabled = False
                '    End If
                If e.Row.Cells(4).Text = "Full Approved" And DateDiff(DateInterval.Month, dattime2, dattime1) >= 6 Then
                    e.Row.Cells(9).Enabled = False
                    e.Row.Cells(10).Enabled = False
                    e.Row.Cells(11).Enabled = False


                    If e.Row.Cells(6).Text <> "&nbsp;" Or e.Row.Cells(7).Text <> "&nbsp;" Then
                        e.Row.Cells(9).Enabled = False
                        e.Row.Cells(10).Enabled = False
                        e.Row.Cells(11).Enabled = False
                        e.Row.Cells(12).Enabled = False
                    End If


                ElseIf e.Row.Cells(4).Text = "Pending" Then
                    'e.Row.Cells(10).Enabled = False
                    e.Row.Cells(10).Enabled = False
                    e.Row.Cells(12).Enabled = False

                    If e.Row.Cells(6).Text <> "&nbsp;" Or e.Row.Cells(7).Text <> "&nbsp;" Then
                        e.Row.Cells(9).Enabled = False
                        e.Row.Cells(10).Enabled = False
                        e.Row.Cells(11).Enabled = False
                        e.Row.Cells(12).Enabled = False
                    End If
                    'If e.Row.Cells(5).Text <> "&nbsp;" Then
                    '    e.Row.Cells(12).Enabled = False
                    '    e.Row.Cells(13).Enabled = False
                    'End If

                ElseIf e.Row.Cells(4).Text = "Open Submit" Or e.Row.Cells(4).Text = "Re-Submit" Then
                    e.Row.Cells(11).Enabled = False
                    e.Row.Cells(12).Enabled = False


                    If e.Row.Cells(6).Text <> "&nbsp;" Or e.Row.Cells(7).Text <> "&nbsp;" Then
                        e.Row.Cells(9).Enabled = False
                        e.Row.Cells(10).Enabled = False
                        e.Row.Cells(11).Enabled = False
                        e.Row.Cells(12).Enabled = False
                    End If

                    'If e.Row.Cells(5).Text <> "&nbsp;" Then
                    '    e.Row.Cells(12).Enabled = False
                    '    e.Row.Cells(13).Enabled = False
                    'End If

                ElseIf e.Row.Cells(4).Text = "Rejected" Then
                    e.Row.Cells(9).Enabled = False
                    e.Row.Cells(10).Enabled = False
                    e.Row.Cells(11).Enabled = False
                    e.Row.Cells(12).Enabled = False

                    'If e.Row.Cells(5).Text <> "&nbsp;" Then
                    '    e.Row.Cells(12).Enabled = False
                    '    e.Row.Cells(13).Enabled = False
                    'End If


                ElseIf e.Row.Cells(4).Text = "In Approval" Then
                    e.Row.Cells(9).Enabled = False
                    e.Row.Cells(10).Enabled = False
                    e.Row.Cells(12).Enabled = False


                    If e.Row.Cells(6).Text <> "&nbsp;" Or e.Row.Cells(7).Text <> "&nbsp;" Then
                        e.Row.Cells(9).Enabled = False
                        e.Row.Cells(10).Enabled = False
                        e.Row.Cells(11).Enabled = False
                        e.Row.Cells(12).Enabled = False
                    End If

                ElseIf e.Row.Cells(4).Text = "Full Approved" And DateDiff(DateInterval.Month, dattime2, dattime1) < 6 Then
                    e.Row.Cells(10).Enabled = False
                    If e.Row.Cells(6).Text <> "&nbsp;" Or e.Row.Cells(7).Text <> "&nbsp;" Then
                        e.Row.Cells(9).Enabled = False
                        e.Row.Cells(10).Enabled = False
                        e.Row.Cells(11).Enabled = False
                        e.Row.Cells(12).Enabled = False
                    End If

                End If
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    Protected Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtSOStartDate.Text = ""
        txtSOEndDate.Text = ""
        'txtItemCode.Text = ""
        'txtItemName.Text = ""
        txtSOCode.Text = ""
        txtCustomer.Text = ""
        'hfItemCode.Value = 0
        'hfItemName.Value = 0
        hfCustomer.Value = 0
        ViewState("Search1") = ""
        ViewState("Search2") = ""
        'ViewState("Search3") = 0
        'ViewState("Search4") = 0
        ViewState("Search5") = ""
        ViewState("Search6") = 0
        GetData()
    End Sub

End Class