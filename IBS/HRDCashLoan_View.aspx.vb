Imports ClsMaxfoss
Imports System.IO
Imports System.Data.SqlClient

Partial Class HRDCashLoan_View
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim TotalPage As Integer

    Sub GetData()
        Try
            Dim cTrHRDCashBond As New ClsCashBond
            cTrHRDCashBond.SearchTermCashBond = " AND a.isActive = 1"
            cTrHRDCashBond.CurrentPageCashBond = ViewState("CurrentPage")
            cTrHRDCashBond.OrderTermCashBond = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cTrHRDCashBond.RetrieveCashBond(dsData, strErrorMessage) Then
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

    Sub GetDataSearch()
        Try
            Dim cTrHRDCashBond As New ClsCashBond
            cTrHRDCashBond.SearchTermCashBond = " AND a.isActive = 1"
            cTrHRDCashBond.CurrentPageCashBond = ViewState("CurrentPage")
            cTrHRDCashBond.strSearch1CashBond = ViewState("Search1")
            cTrHRDCashBond.strSearch2CashBond = ViewState("Search2")
            cTrHRDCashBond.OrderTermCashBond = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cTrHRDCashBond.RetrieveCashBondSearch(dsData, strErrorMessage) Then
                'For i As Integer = 0 To dsData.Tables(0).Rows.Count - 1
                '    dsData.Tables(0).Rows(i).Item("Description_ApprovalSchemaHeader") = dsData.Tables(0).Rows(i).Item("Description_ApprovalSchemaHeader").ToString.Replace("[newline]", " ")
                'Next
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

    'Private Sub GetDepartment()

    '    Try
    '        Dim conGetDept As New SqlConnection(ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString)
    '        Dim cmdGetDept As New SqlCommand("EXEC HRD_GetDepartment", conGetDept)
    '        Dim sdaGetDept As New SqlDataAdapter(cmdGetDept)
    '        Dim dtGetDept As New DataTable()
    '        sdaGetDept.Fill(dtGetDept)
    '        ddDepartment.DataSource = dtGetDept
    '        ddDepartment.DataValueField = "DepartmentName"
    '        'ddDepartment.DataValueField = "PkDepartment"
    '        ddDepartment.DataBind()
    '        ddDepartment.Items.Insert(0, New ListItem(" ", "0"))
    '        ddDepartment.SelectedIndex = Session("Search2")
    '        conGetDept.Close()

    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try

    'End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            ' GetDepartment()
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            btnBrowseDepartmentMutasion.Attributes.Add("onclick", "javascript:return OpenPopupDepartment('" & hfDepartmentMutasion.ClientID & "','" & txtDepartmentCL.ClientID & "','" & "')")
                            txtDepartmentCL.Attributes.Add("readonly", "readonly")


                            Dim cAuditTrail As New ClsCashBond
                            cAuditTrail.PICByCashBond = Session("UserPK")
                            cAuditTrail.PICDateCashBond = Date.Now
                            cAuditTrail.PageCashBond = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.DescriptionCashBond = "Accessing Page" & Path.GetFileName(Request.PhysicalPath)

                            If cAuditTrail.CheckFullPaid(strErrorMessage) Then
                                If cAuditTrail.ResultCashBond = 0 Then
                                    btnNew.Enabled = True
                                Else
                                    btnNew.Enabled = False
                                    btnNew.BackColor = Drawing.Color.Gray
                                End If
                            End If
                            If Not cAuditTrail.CreateAccessTrailCashBond(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            If Not Row.Item("isAdd_GroupAccess") Then btnNew.Visible = False
                            If Not Row.Item("isEdit_GroupAccess") Then gvData.Columns(9).Visible = False
                            If Not Row.Item("isDelete_GroupAccess") Then gvData.Columns(10).Visible = False
                        End If
                    End If
                Next
            Else
                Response.Redirect("default.aspx")
            End If

            If Not Page.IsPostBack Then
                ViewState("CurrentPage") = 1
                txtCurrentPage.Text = "1"
                ViewState("SortColumn") = "CashLoanDate"
                ViewState("SortDirection") = "DESc"
                'GetDepartment()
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

    Protected Sub gvData_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvData.RowDeleting
        Try
            gvData.SelectedIndex = e.RowIndex
            Session("HRDCashLoanDelete.Pk") = ""
            Session("HRDCashLoanDelete.Pk") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("HRDCashLoan_Delete.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvData.RowEditing
        Try
            gvData.SelectedIndex = e.NewEditIndex
            Session("HRDCashLoanEdit.Pk") = ""
            Session("HRDCashLoanEdit.Pk") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("HRDCashLoan_Edit.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_SelectedIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSelectEventArgs) Handles gvData.SelectedIndexChanging
        Try
            gvData.SelectedIndex = e.NewSelectedIndex
            Session("HRDCashLoanDetail.Pk") = ""
            Session("HRDCashLoanDetail.Pk") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("HRDCashLoan_Detail.aspx")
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
            ViewState("Search1") = txtIDSearch.Text
            ViewState("Search2") = txtDepartmentCL.Text
            gvData.PageIndex = 1
            GetDataSearch()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnFirst_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnFirst.Click
        Try
            ViewState("CurrentPage") = 1
            txtCurrentPage.Text = ViewState("CurrentPage")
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

    Protected Sub btnPrevious_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPrevious.Click
        Try
            ViewState("CurrentPage") = ViewState("CurrentPage") - 1
            If ViewState("CurrentPage") < 1 Then ViewState("CurrentPage") = 1
            txtCurrentPage.Text = ViewState("CurrentPage")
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

    Protected Sub btnNext_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnNext.Click
        Try
            ViewState("CurrentPage") = ViewState("CurrentPage") + 1
            If ViewState("CurrentPage") > ViewState("TotalPage") Then ViewState("CurrentPage") = ViewState("TotalPage")
            txtCurrentPage.Text = ViewState("CurrentPage")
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

    Protected Sub btnLast_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLast.Click
        Try
            ViewState("CurrentPage") = ViewState("TotalPage")
            txtCurrentPage.Text = ViewState("CurrentPage")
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

    Protected Sub btnGo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGo.Click
        Try
            If Not IsNumeric(txtCurrentPage.Text) Then
                Throw New Exception("Page Number Must Be Numeric Only")
            End If

            ViewState("CurrentPage") = txtCurrentPage.Text
            If ViewState("CurrentPage") > ViewState("TotalPage") Then ViewState("CurrentPage") = ViewState("TotalPage")
            If ViewState("CurrentPage") < 1 Then ViewState("CurrentPage") = 1
            txtCurrentPage.Text = ViewState("CurrentPage")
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

    Protected Sub btnNew_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnNew.Click
        Response.Redirect("HRDCashLoan_Add.aspx")
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        txtIDSearch.Text = ""
        txtDepartmentCL.Text = ""
        ViewState("Search1") = ""
        ViewState("Search2") = ""
        'ViewState("Search3") = ""
        GetData()
    End Sub
    Protected Sub gvData_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvData.RowDataBound
        Try
            Dim cTrHRDCashBond As New ClsCashBond
            cTrHRDCashBond.PICByCashBond = Session("UserPK")
            If cTrHRDCashBond.GetCheckbox_FullPaid(strErrorMessage) Then
                If cTrHRDCashBond.ResultCashBond = 0 Then
                    If e.Row.RowType = DataControlRowType.DataRow Then
                        If e.Row.Cells(6).Text = "Full Approved" Or e.Row.Cells(6).Text = "Rejected" Or e.Row.Cells(6).Text = "In Approval" Then
                            e.Row.Cells(9).Enabled = False
                            e.Row.Cells(10).Enabled = False
                        End If
                    End If
                Else
                    If e.Row.RowType = DataControlRowType.DataRow Then
                        If e.Row.Cells(6).Text = "Full Approved" Or e.Row.Cells(6).Text = "Rejected" Or e.Row.Cells(6).Text = "In Approval" Then
                            e.Row.Cells(9).Enabled = True
                            e.Row.Cells(10).Enabled = False
                        End If
                    End If
                End If
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class