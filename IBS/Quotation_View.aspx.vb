Imports ClsMaxfoss
Imports System.Data
Imports System.IO


Public Class Quotation_View
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim TotalPage As Integer


    Private Function ChangeDateFormat(ByVal DatToConvert As String) As String
        Dim StrReturn As String = DatToConvert

        If String.IsNullOrEmpty(StrReturn) Then
            Return StrReturn
        Else
            Dim date120 As DateTime = CDate(DatToConvert)

            StrReturn = date120.Year & "-" & date120.Month.ToString().PadLeft(2, "0") & "-" & date120.Day.ToString().PadLeft(2, "0")
        End If

        Return StrReturn
    End Function

    Sub GetDataSearch()
        Try
            Dim quotationView As New QuotationRepository
            With quotationView
                .QStartDate = ChangeDateFormat(ViewState("Search1"))
                .QEndDate = ChangeDateFormat(ViewState("Search2"))
                .FkItemCode = ViewState("Search3")
                .FkItemName = ViewState("Search4")
                .QuotationCode = ViewState("Search5")
                .CustomerId = ViewState("Search6")
                .SearchTermQuotation = " AND a.isActive = 1"
                .CurrentPageQuotation = ViewState("CurrentPage")
                .OrderTermQuotation = ViewState("SortColumn") & " " & ViewState("SortDirection")
            End With

            Dim dsData As New DataSet
            If quotationView.RetrieveQuotationSearch(dsData, strErrorMessage) Then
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
            Dim cQuotation As New clsSales
            cQuotation.SearchTermQuotation = " AND a.isActive = 1"
            cQuotation.CurrentPageQuotation = ViewState("CurrentPage")
            cQuotation.OrderTermQuotation = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cQuotation.RetrieveQuotation(dsData, strErrorMessage) Then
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
            Dim cQuotation As New clsSales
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


                            btnBrowseItemCode.Attributes.Add("onclick", "javascript:return OpenPopupItem('" & hfItemCode.ClientID & "','" & txtItemCode.ClientID & "','" & txtItemName.ClientID & "')")
                            txtItemCode.Attributes.Add("readonly", "readonly")
                            txtItemName.Attributes.Add("readonly", "readonly")


                            ' txtItemName.Enabled = False

                            'cQuotation.PICByQuotation = Session("UserPK")
                            'cQuotation.PICDateQuotation = Date.Now
                            'cQuotation.PageQuotation = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            'cQuotation.DescriptionSQ = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            'If Not cQuotation.CreateAccessTrailQuotation(strErrorMessage) Then
                            '    Throw New Exception(strErrorMessage)
                            'End If

                            If Not Row.Item("isAdd_GroupAccess") Then btnNew.Visible = False
                            If Not Row.Item("isEdit_GroupAccess") Then gvData.Columns(7).Visible = False
                            If Not Row.Item("isDelete_GroupAccess") Then gvData.Columns(8).Visible = False

                            hfItemCode.Value = 0
                            hfItemName.Value = 0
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
                ViewState("SortColumn") = "SalesQuotationDate"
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing Then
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
            Session("QuotationDetail.Code") = ""
            Session("QuotationDetail.Code") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("Quotation_Detail.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvData.RowDeleting
        Try
            gvData.SelectedIndex = e.RowIndex
            Session("QuotationDelete.Code") = ""
            Session("QuotationDelete.Code") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("Quotation_Delete.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvData.RowEditing
        Try
            gvData.SelectedIndex = e.NewEditIndex
            Session("QuotationEdit.Code") = ""
            Session("QuotationEdit.Code") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("Quotation_Edit.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    'Protected Sub gvData_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvData.RowCommand
    '    Try
    '        If e.CommandName.Equals("Close") Then
    '            gvData.SelectedIndex = e.CommandArgument
    '            Session("QuotationClose.Code") = ""
    '            Session("QuotationClose.Code") = gvData.SelectedDataKey.Item(0)

    '            Response.Redirect("Quotation_Close.aspx")
    '        End If
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub


    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            strErrorMessage = ""
            If txtSQStartDate.Text = "" And txtSQEndDate.Text <> "" Then
                strErrorMessage += "Quotation Start Date Must Be Filled In.<br />"
            End If
            If txtSQStartDate.Text <> "" And txtSQEndDate.Text = "" Then
                strErrorMessage += "Quotation End Date Must Be Filled In.<br />"
            End If


            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            ViewState("Search1") = txtSQStartDate.Text
            ViewState("Search2") = txtSQEndDate.Text
            ViewState("Search3") = hfItemCode.Value
            ViewState("Search4") = hfItemName.Value
            ViewState("Search5") = txtSQCode.Text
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing Then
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing Then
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing Then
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing Then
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing Then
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing Then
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
        Response.Redirect("Quotation_Add.aspx")
    End Sub


    Protected Sub gvData_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvData.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.DataRow Then
                If e.Row.Cells(4).Text = "Full Approved" Or e.Row.Cells(4).Text = "Rejected" Or e.Row.Cells(4).Text = "In Approval" Then
                    e.Row.Cells(7).Enabled = False
                    e.Row.Cells(8).Enabled = False
                End If

                If Right(e.Row.Cells(0).Text, 1) = "z" Then
                    e.Row.Cells(7).Enabled = False

                End If

            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtSQStartDate.Text = ""
        txtSQEndDate.Text = ""
        txtItemCode.Text = ""
        txtItemName.Text = ""
        txtSQCode.Text = ""
        txtCustomer.Text = ""
        hfItemCode.Value = 0
        hfItemName.Value = 0
        hfCustomer.Value = 0
        ViewState("Search1") = ""
        ViewState("Search2") = ""
        ViewState("Search3") = 0
        ViewState("Search4") = 0
        ViewState("Search5") = ""
        ViewState("Search6") = 0
        GetData()
    End Sub

End Class