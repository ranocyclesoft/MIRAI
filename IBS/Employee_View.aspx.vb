Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class Employee_View
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim TotalPage As Integer

    Sub GetData()
        Try
            Dim cEmployee As New clsHRD
            cEmployee.SearchTerm = " AND a.isActive = 1 " 'AND MD.isActive = 1 AND MEP.isActive = 1 "
            cEmployee.CurrentPage = ViewState("CurrentPage")
            cEmployee.OrderTerm = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cEmployee.RetrieveEmployee(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                'dvData.Sort = ViewState("SortColumn") & " " & ViewState("SortDirection")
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
            Dim cEmployee As New clsHRD
            cEmployee.SearchTerm = " AND a.isActive = 1" ' AND MD.isActive = 1 AND MEP.isActive = 1 "
            cEmployee.CurrentPage = ViewState("CurrentPage")
            cEmployee.OrderTerm = ViewState("SortColumn") & " " & ViewState("SortDirection")
            cEmployee.strSearch1 = ViewState("Search1")
            cEmployee.strSearch2 = ViewState("Search2")
            Dim dsData As New DataSet
            If cEmployee.RetrieveEmployeeSearch(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                'dvData.Sort = ViewState("SortColumn") & " " & ViewState("SortDirection")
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

    Sub GetDataAllExport()
        Try
            Dim cEmployee As New clsHRD
            cEmployee.SearchTerm = " AND a.isActive = 1"
            cEmployee.CurrentPage = 0
            cEmployee.OrderTerm = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cEmployee.RetrieveEmployeeXLS(dsData, strErrorMessage) Then
                'For i As Integer = 0 To dsData.Tables(0).Rows.Count - 1
                '    dsData.Tables(0).Rows(i).Item("Description") = dsData.Tables(0).Rows(i).Item("Description").ToString.Replace("[newline]", " ")
                'Next   
                For i As Integer = 44 To dsData.Tables(0).Columns.Count - 1
                    dsData.Tables(0).Columns.RemoveAt(44)
                Next
                dsData.Tables(0).Columns.RemoveAt(0)
                dsData.Tables(0).Columns(0).ColumnName = "Employee Code"
                dsData.Tables(0).Columns(1).ColumnName = "Employee Name"
                dsData.Tables(0).Columns(2).ColumnName = "COA Code"
                dsData.Tables(0).Columns(3).ColumnName = "COA Name"
                dsData.Tables(0).Columns(4).ColumnName = "Position"
                dsData.Tables(0).Columns(5).ColumnName = "Plant"
                dsData.Tables(0).Columns(6).ColumnName = "Department"
                dsData.Tables(0).Columns(7).ColumnName = "Shift"
                dsData.Tables(0).Columns(8).ColumnName = "Grade"
                'dsData.Tables(0).Columns(9).ColumnName = "Email"
                dsData.Tables(0).Columns(9).ColumnName = "Supervisor Code"
                dsData.Tables(0).Columns(10).ColumnName = "Supervisor Name"
                dsData.Tables(0).Columns(11).ColumnName = "Manager Code"
                dsData.Tables(0).Columns(12).ColumnName = "Manager Name"
                dsData.Tables(0).Columns(13).ColumnName = "Work Location"
                dsData.Tables(0).Columns(14).ColumnName = "Work Start Date"
                dsData.Tables(0).Columns(15).ColumnName = "Birth Place"
                dsData.Tables(0).Columns(16).ColumnName = "Birth Date"
                dsData.Tables(0).Columns(17).ColumnName = "Tax Status"
                dsData.Tables(0).Columns(18).ColumnName = "Martital Status"
                dsData.Tables(0).Columns(19).ColumnName = "Status Resign"
                dsData.Tables(0).Columns(20).ColumnName = "Gender"
                dsData.Tables(0).Columns(21).ColumnName = "Max Cash Loan"
                dsData.Tables(0).Columns(22).ColumnName = "Status"
                dsData.Tables(0).Columns(23).ColumnName = "Labour Union"
                dsData.Tables(0).Columns(24).ColumnName = "House Status"
                dsData.Tables(0).Columns(25).ColumnName = "Religion"
                dsData.Tables(0).Columns(26).ColumnName = "Nationality"
                dsData.Tables(0).Columns(27).ColumnName = "KTP Address"
                dsData.Tables(0).Columns(28).ColumnName = "Current Address"
                dsData.Tables(0).Columns(29).ColumnName = "KTP No"
                dsData.Tables(0).Columns(30).ColumnName = "Sim No"
                dsData.Tables(0).Columns(31).ColumnName = "BPJS No"
                dsData.Tables(0).Columns(32).ColumnName = "JHT No"
                dsData.Tables(0).Columns(33).ColumnName = "NPWP No"
                dsData.Tables(0).Columns(34).ColumnName = "Bank Name"
                dsData.Tables(0).Columns(35).ColumnName = "Bank Account No"
                dsData.Tables(0).Columns(36).ColumnName = "Bank Account Name"
                dsData.Tables(0).Columns(37).ColumnName = "Mobile"
                dsData.Tables(0).Columns(38).ColumnName = "Phone No"
                dsData.Tables(0).Columns(39).ColumnName = "Height"
                dsData.Tables(0).Columns(40).ColumnName = "Weight"
                dsData.Tables(0).Columns(41).ColumnName = "Hobby"
                dsData.Tables(0).Columns(42).ColumnName = "Description"



                Dim filename As String = "Employee.xls"
                Dim tw As System.IO.StringWriter = New System.IO.StringWriter()
                Dim hw As System.Web.UI.HtmlTextWriter = New System.Web.UI.HtmlTextWriter(tw)
                Dim dgGrid As DataGrid = New DataGrid()
                dgGrid.DataSource = dsData.Tables(0)
                dgGrid.DataBind()
                dgGrid.HeaderStyle.Font.Bold = True
                dgGrid.HeaderStyle.HorizontalAlign = HorizontalAlign.Center
                dgGrid.RenderControl(hw)

                Response.ContentType = "application/vnd.ms-excel"
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + filename + "")
                Me.EnableViewState = False
                Response.Write(tw.ToString())
                Response.End()

                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeCOA = "Export Data"
                cAuditTrail.PICByCOA = Session("UserPK")
                cAuditTrail.PICDateCOA = Date.Now
                cAuditTrail.PageCOA = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionCOA = "Export Data Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & ""
                If Not cAuditTrail.CreateActionTrailCOA(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            Throw
        End Try
    End Sub
    Sub GetDataSearchAllExport()
        Try
            Dim cEmployee As New clsHRD
            cEmployee.SearchTerm = " AND a.isActive = 1"
            cEmployee.CurrentPage = 0
            cEmployee.strSearch1 = ViewState("Search1")
            cEmployee.strSearch2 = ViewState("Search2")
            cEmployee.OrderTerm = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cEmployee.RetrieveEmployeeSearchXLS(dsData, strErrorMessage) Then
                'For i As Integer = 0 To dsData.Tables(0).Rows.Count - 1
                '    dsData.Tables(0).Rows(i).Item("Description") = dsData.Tables(0).Rows(i).Item("Description").ToString.Replace("[newline]", " ")
                'Next
                For i As Integer = 45 To dsData.Tables(0).Columns.Count - 1
                    dsData.Tables(0).Columns.RemoveAt(45)
                Next
                dsData.Tables(0).Columns.RemoveAt(0)
                dsData.Tables(0).Columns(0).ColumnName = "Employee Code"
                dsData.Tables(0).Columns(1).ColumnName = "Employee Name"
                dsData.Tables(0).Columns(2).ColumnName = "COA Code"
                dsData.Tables(0).Columns(3).ColumnName = "COA Name"
                dsData.Tables(0).Columns(4).ColumnName = "Position"
                dsData.Tables(0).Columns(5).ColumnName = "Plant"
                dsData.Tables(0).Columns(6).ColumnName = "Department"
                dsData.Tables(0).Columns(7).ColumnName = "Shift"
                dsData.Tables(0).Columns(8).ColumnName = "Grade"
                dsData.Tables(0).Columns(9).ColumnName = "Email"
                dsData.Tables(0).Columns(10).ColumnName = "Supervisor Code"
                dsData.Tables(0).Columns(11).ColumnName = "Supervisor Name"
                dsData.Tables(0).Columns(12).ColumnName = "Manager Code"
                dsData.Tables(0).Columns(13).ColumnName = "Manager Name"
                dsData.Tables(0).Columns(14).ColumnName = "Work Location"
                dsData.Tables(0).Columns(15).ColumnName = "Work Start Date"
                dsData.Tables(0).Columns(16).ColumnName = "Birth Place"
                dsData.Tables(0).Columns(17).ColumnName = "Birth Date"
                dsData.Tables(0).Columns(18).ColumnName = "Tax Status"
                dsData.Tables(0).Columns(19).ColumnName = "Martital Status"
                dsData.Tables(0).Columns(20).ColumnName = "Status Resign"
                dsData.Tables(0).Columns(21).ColumnName = "Gender"
                dsData.Tables(0).Columns(22).ColumnName = "Max Cash Loan"
                dsData.Tables(0).Columns(23).ColumnName = "Status"
                dsData.Tables(0).Columns(24).ColumnName = "Labour Union"
                dsData.Tables(0).Columns(25).ColumnName = "House Status"
                dsData.Tables(0).Columns(26).ColumnName = "Religion"
                dsData.Tables(0).Columns(27).ColumnName = "Nationality"
                dsData.Tables(0).Columns(28).ColumnName = "KTP Address"
                dsData.Tables(0).Columns(29).ColumnName = "Current Address"
                dsData.Tables(0).Columns(30).ColumnName = "KTP No"
                dsData.Tables(0).Columns(31).ColumnName = "Sim No"
                dsData.Tables(0).Columns(32).ColumnName = "BPJS No"
                dsData.Tables(0).Columns(33).ColumnName = "JHT No"
                dsData.Tables(0).Columns(34).ColumnName = "NPWP No"
                dsData.Tables(0).Columns(35).ColumnName = "Bank Name"
                dsData.Tables(0).Columns(36).ColumnName = "Bank Account No"
                dsData.Tables(0).Columns(37).ColumnName = "Bank Account Name"
                dsData.Tables(0).Columns(38).ColumnName = "Mobile"
                dsData.Tables(0).Columns(39).ColumnName = "Phone No"
                dsData.Tables(0).Columns(40).ColumnName = "Height"
                dsData.Tables(0).Columns(41).ColumnName = "Weight"
                dsData.Tables(0).Columns(42).ColumnName = "Hobby"
                dsData.Tables(0).Columns(43).ColumnName = "Description"


                Dim filename As String = "Employee.xls"
                Dim tw As System.IO.StringWriter = New System.IO.StringWriter()
                Dim hw As System.Web.UI.HtmlTextWriter = New System.Web.UI.HtmlTextWriter(tw)
                Dim dgGrid As DataGrid = New DataGrid()
                dgGrid.DataSource = dsData.Tables(0)
                dgGrid.DataBind()
                dgGrid.HeaderStyle.Font.Bold = True
                dgGrid.HeaderStyle.HorizontalAlign = HorizontalAlign.Center

                dgGrid.RenderControl(hw)
                Response.ContentType = "application/vnd.ms-excel"
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + filename + "")
                Me.EnableViewState = False
                Response.Write(tw.ToString())
                Response.End()
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            Throw
        End Try
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICBy = Session("UserPk")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            If Not Row.Item("isAdd_GroupAccess") Then btnNew.Visible = False
                            If Not Row.Item("isEdit_GroupAccess") Then gvData.Columns(6).Visible = False
                            If Not Row.Item("isDelete_GroupAccess") Then gvData.Columns(7).Visible = False
                        End If
                    End If
                Next
            Else
                Response.Redirect("default.aspx")
            End If

            If Not Page.IsPostBack Then
                ViewState("CurrentPage") = 1
                txtCurrentPage.Text = "1"
                ViewState("SortColumn") = "EmployeeCode"
                ViewState("SortDirection") = "ASC"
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

    Protected Sub gvData_SelectedIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSelectEventArgs) Handles gvData.SelectedIndexChanging
        Try
            gvData.SelectedIndex = e.NewSelectedIndex
            Session("EmployeeDetail.Pk") = ""
            Session("EmployeeDetail.Pk") = gvData.SelectedDataKey.Item(0)
            
            Response.Redirect("Employee_Detail.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvData.RowDeleting
        Try
            gvData.SelectedIndex = e.RowIndex
            Session("EmployeeDelete.Pk") = ""
            Session("EmployeeDelete.Pk") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("Employee_Delete.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvData.RowEditing
        Try
            gvData.SelectedIndex = e.NewEditIndex
            Session("EmployeeEdit.Pk") = ""
            Session("EmployeeEdit.Pk") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("Employee_Edit.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            ViewState("Search1") = txtIDSearch.Text
            ViewState("Search2") = txtNameSearch.Text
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
        Response.Redirect("Employee_Add.aspx")
    End Sub


    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnClear.Click
        txtNameSearch.Text = ""
        txtIDSearch.Text = ""
        ViewState("Search1") = ""
        ViewState("Search2") = ""

        GetData()
    End Sub
    Protected Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        Try
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing Then
                GetDataAllExport()
            Else
                GetDataSearchAllExport()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class