Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class SalesQuotation_View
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
            Dim cSalesQuo As New clsSales
            cSalesQuo.SearchTermQuotation = " AND a.isActive = 1"
            cSalesQuo.CurrentPageQuotation = ViewState("CurrentPage")
            cSalesQuo.strSearch1Quotation = ViewState("Search1")
            'cSalesQuo.strSearch2Quotation = "" 'ChangeDateFormat(ViewState("Search2"))
            'cSalesQuo.strSearch3Quotation = "" ' ViewState("Search3")
            'cSalesQuo.strSearch4Quotation = "" 'ViewState("Search4")

            cSalesQuo.OrderTermQuotation = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cSalesQuo.RetrieveQuotationSearch(dsData, strErrorMessage) Then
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
            Dim cSalesQuo As New clsSales
            cSalesQuo.SearchTermQuotation = " AND a.isActive = 1"
            cSalesQuo.CurrentPageQuotation = ViewState("CurrentPage")
            cSalesQuo.OrderTermQuotation = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cSalesQuo.RetrieveQuotation(dsData, strErrorMessage) Then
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
            Dim cSecurity As New ClsSecurity
            Dim dsdata1 As New DataSet
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")

                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            btnBrowseItemCode.Attributes.Add("onclick", "javascript:return OpenPopupCustomer('" & hfItemCode.ClientID & "','" & txtItemCode.ClientID & "')")
                            txtCustCode.Attributes.Add("readonly", "readonly")
                            btnBrowseItemCode.Attributes.Add("onclick", "javascript:return OpenPopupPurchasePart('" & hfItemCode.ClientID & "','" & txtItemCode.ClientID & "')")
                            txtItemCode.Attributes.Add("readonly", "readonly")


                            ' txtItemName.Enabled = False

                            cSecurity.PICBy = Session("UserPK")
                            cSecurity.PICDate = Date.Now
                            cSecurity.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cSecurity.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cSecurity.CreateAccessTrail(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            If Not Row.Item("isAdd_GroupAccess") Then btnNew.Visible = False
                            If Not Row.Item("isEdit_GroupAccess") Then gvData.Columns(7).Visible = False
                            If Not Row.Item("isDelete_GroupAccess") Then gvData.Columns(8).Visible = False

                            hfItemCode.Value = 0
                            hfCustCode.Value = 0


                        End If
                    End If
                Next
            Else
                Response.Redirect("default.aspx")
            End If

            If Not Page.IsPostBack Then
                ViewState("CurrentPage") = 1
                txtCurrentPage.Text = "1"
                ViewState("SortColumn") = "QuotationDate"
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing Then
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
            Session("QuoDetail.Code") = ""
            Session("QuoDetail.Code") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("Quo_Detail.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvData.RowDeleting
        Try
            gvData.SelectedIndex = e.RowIndex
            Session("SalesQuoDelete.Code") = ""
            Session("SalesQuoDelete.Code") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("SalesQuotation_Delete.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvData.RowEditing
        Try
            gvData.SelectedIndex = e.NewEditIndex
            Session("SalesQuoEdit.Code") = ""
            Session("SalesQuoEdit.Code") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("SalesQuotation_Edit.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvData.RowCommand
        Try
            If e.CommandName.Equals("Close") Then
                gvData.SelectedIndex = e.CommandArgument
                Session("QuoClose.Code") = ""
                Session("QuoClose.Code") = gvData.SelectedDataKey.Item(0)

                Response.Redirect("Quo_Close.aspx")
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            strErrorMessage = ""
            If txtPREndDate.Text <> "" Then
                strErrorMessage += "Sales Quotation Date Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            ViewState("Search1") = txtQuoCode.Text
            ViewState("Search2") = txtPREndDate.Text
            ViewState("Search3") = hfCustCode.Value
            ViewState("Search4") = hfItemCode.Value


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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing Then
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing Then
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing Then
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing Then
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing Then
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing Then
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
        Response.Redirect("SalesQuotation_Add.aspx")
    End Sub


    Protected Sub gvData_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvData.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.DataRow Then
                If e.Row.Cells(3).Text = "Full Approved" And e.Row.Cells(5).Text <> "&nbsp;" Then
                    e.Row.Cells(7).Enabled = False
                    e.Row.Cells(8).Enabled = False
                    e.Row.Cells(9).Enabled = False
                ElseIf e.Row.Cells(3).Text = "Full Approved" And e.Row.Cells(5).Text = "&nbsp;" Then
                    e.Row.Cells(7).Enabled = False
                    e.Row.Cells(8).Enabled = False
                    e.Row.Cells(9).Enabled = True
                ElseIf e.Row.Cells(3).Text = "Open Submit" Then
                    e.Row.Cells(9).Enabled = False
                ElseIf e.Row.Cells(3).Text = "Rejected" Or e.Row.Cells(3).Text = "In Approval" Or e.Row.Cells(3).Text = "Rejected by PO" Then
                    e.Row.Cells(7).Enabled = False
                    e.Row.Cells(8).Enabled = False
                    e.Row.Cells(9).Enabled = False
                End If
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtQuoCode.Text = ""
        txtPREndDate.Text = ""
        txtItemCode.Text = ""
        txtCustCode.Text = ""
        hfItemCode.Value = 0
        hfCustCode.Value = 0
        ViewState("Search1") = Nothing
        ViewState("Search2") = Nothing
        ViewState("Search3") = Nothing
        ViewState("Search4") = Nothing
        GetData()
    End Sub

End Class