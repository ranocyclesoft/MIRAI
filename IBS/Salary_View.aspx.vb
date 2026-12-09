Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Public Class Salary_View
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim TotalPage As Integer

    Sub GetDataSearch()
        Try

            Dim cSalary As New clsHRD
            cSalary.SearchTermSalary = " AND a.isActive = 1"
            cSalary.CurrentPageSalary = ViewState("CurrentPage")
            'cSalary.strSearch1Salary = ViewState("Search1")
            'cSalary.strSearch2Salary = ViewState("Search2")
            'cSalary.strSearch3Salary = ViewState("Search3")
            'cSalary.strSearch4Salary = ViewState("Search4")
            cSalary.strSearch5Salary = ViewState("Search5")
            cSalary.strSearch6Salary = ViewState("Search6")
            cSalary.strSearch7Salary = ViewState("Search7")
            cSalary.OrderTermSalary = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cSalary.RetrieveSalaryViewSearch(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView

                Dim dt As DataTable = New DataTable
                dt = dvData.ToTable()

                Dim Row As DataRow
                Dim dtNew As DataTable = New DataTable
                dtNew.Columns.Add("Pk_MsSalary", GetType(Int32))
                dtNew.Columns.Add("SalaryCode", GetType(String))
                dtNew.Columns.Add("DateSalary", GetType(String))
                dtNew.Columns.Add("EmployeeCode", GetType(String))

                dtNew.Columns.Add("EmployeeName", GetType(String))
                dtNew.Columns.Add("BasicSalary", GetType(String))
                dtNew.Columns.Add("PositionAllowance", GetType(String))
                dtNew.Columns.Add("PremiAllowance", GetType(String))

                dtNew.Columns.Add("THRAllowance", GetType(String))
                dtNew.Columns.Add("TotalSalary", GetType(String))

                If dt.Rows.Count > 0 Then
                    For i As Integer = 0 To dt.Rows.Count - 1
                        Row = dtNew.NewRow
                        Row(0) = dt.Rows(i)(0)
                        Row(1) = dt.Rows(i)(2)
                        Row(2) = FormatDateTime(dt.Rows(i)(3), "dd-MMM-yyyy")
                        Row(3) = dt.Rows(i)(25)
                        Row(4) = dt.Rows(i)(26)
                        Row(5) = GlobalClass.AES_Decrypt(dt.Rows(i)(4), GlobalClass._PasswordString)
                        Row(6) = GlobalClass.AES_Decrypt(dt.Rows(i)(8), GlobalClass._PasswordString)
                        Row(7) = GlobalClass.AES_Decrypt(dt.Rows(i)(9), GlobalClass._PasswordString)
                        If dt.Rows(i)(11) <> "0" Then
                            Row(8) = GlobalClass.AES_Decrypt(dt.Rows(i)(11), GlobalClass._PasswordString)
                        Else
                            Row(8) = 0
                        End If
                        Row(9) = GlobalClass.AES_Decrypt(dt.Rows(i)(16), GlobalClass._PasswordString)

                        dtNew.Rows.Add(Row)
                    Next
                End If


                If ViewState("Search1") <> "0" Then
                    dtNew.DefaultView.RowFilter = "BasicSalary >= " & CDec(ViewState("Search1")) & ""
                End If
                If ViewState("Search2") <> "0" Then
                    dtNew.DefaultView.RowFilter = "BasicSalary <= " & CDec(ViewState("Search2")) & ""
                End If
                If ViewState("Search3") <> "0" Then
                    dtNew.DefaultView.RowFilter = "TotalSalary >= " & CDec(ViewState("Search3")) & ""
                End If
                If ViewState("Search4") <> "0" Then
                    dtNew.DefaultView.RowFilter = "TotalSalary <= " & CDec(ViewState("Search4")) & ""
                End If

                dtNew = dtNew.DefaultView.ToTable()


                gvData.DataSource = dtNew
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
            Dim cSalary As New clsHRD
            cSalary.SearchTermSalary = " AND a.isActive = 1"
            cSalary.CurrentPageSalary = 1
            cSalary.OrderTermSalary = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cSalary.RetrieveSalaryXLS(dsData, strErrorMessage) Then
                'For i As Integer = 0 To dsData.Tables(0).Rows.Count - 1
                '    dsData.Tables(0).Rows(i).Item("Description") = dsData.Tables(0).Rows(i).Item("Description").ToString.Replace("[newline]", " ")
                'Next
                Dim Row As DataRow
                Dim dt As DataTable = New DataTable
                Dim dtNew As DataTable = New DataTable
                dtNew.Columns.Add("EmployeeCode", GetType(String))
                dtNew.Columns.Add("EmployeeName", GetType(String))
                dtNew.Columns.Add("SalaryCode", GetType(String))
                dtNew.Columns.Add("Date", GetType(String))
                dtNew.Columns.Add("THROnly", GetType(String))

                dtNew.Columns.Add("BasicSalary", GetType(String))
                dtNew.Columns.Add("ContractAllowance", GetType(String))
                dtNew.Columns.Add("MealAllowance", GetType(String))
                dtNew.Columns.Add("EmploymentAllowance", GetType(String))
                dtNew.Columns.Add("PositionAllowance", GetType(String))

                dtNew.Columns.Add("PremiAllowance", GetType(String))
                dtNew.Columns.Add("OtherAllowance", GetType(String))
                dtNew.Columns.Add("COSAllowance", GetType(String))
                dtNew.Columns.Add("JamsostekAllowance", GetType(String))
                dtNew.Columns.Add("CooperativeAllowance", GetType(String))

                dtNew.Columns.Add("THRAllowance", GetType(String))
                dtNew.Columns.Add("TotalSalary", GetType(String))
                dtNew.Columns.Add("Description", GetType(String))

                dt = dsData.Tables(0)

                If (dt.Rows.Count > 0) Then
                    For i As Integer = 0 To dt.Rows.Count - 1
                        Row = dtNew.NewRow

                        ''Dim DataType() As String = myTableData.Rows(i).Item(1)
                        'ListBox2.Items.Add(dt.Rows(i)(1))
                        'dt.Rows(i)(1) 
                        Row(0) = dt.Rows(i)(1)
                        Row(1) = dt.Rows(i)(2)
                        Row(2) = dt.Rows(i)(3)
                        Row(3) = dt.Rows(i)(4)
                        Row(4) = dt.Rows(i)(5)
                        Row(5) = GlobalClass.AES_Decrypt(dt.Rows(i)(6), GlobalClass._PasswordString)
                        Row(6) = dt.Rows(i)(7)
                        Row(7) = dt.Rows(i)(8)
                        Row(8) = dt.Rows(i)(9)
                        Row(9) = dt.Rows(i)(10)

                        Row(10) = dt.Rows(i)(11)
                        Row(11) = dt.Rows(i)(12)
                        Row(12) = dt.Rows(i)(13)
                        Row(13) = dt.Rows(i)(14)
                        Row(14) = dt.Rows(i)(15)
                        Row(15) = GlobalClass.AES_Decrypt(dt.Rows(i)(16), GlobalClass._PasswordString)
                        Row(16) = GlobalClass.AES_Decrypt(dt.Rows(i)(17), GlobalClass._PasswordString)
                        Row(17) = dt.Rows(i)(18)
                        dtNew.Rows.Add(Row)
                    Next
                End If



                'For i As Integer = 19 To dsData.Tables(0).Columns.Count - 1
                '    dsData.Tables(0).Columns.RemoveAt(19)
                'Next
                'dsData.Tables(0).Columns.RemoveAt(0)
                'dsData.Tables(0).Columns(0).ColumnName = "Employee Code"
                'dsData.Tables(0).Columns(1).ColumnName = "Employee Name"
                'dsData.Tables(0).Columns(2).ColumnName = "Salary Code"
                'dsData.Tables(0).Columns(3).ColumnName = "Date"
                'dsData.Tables(0).Columns(4).ColumnName = "THR Only"
                'dsData.Tables(0).Columns(5).ColumnName = "Basic Salary"
                'dsData.Tables(0).Columns(6).ColumnName = "Contract Allowance"
                'dsData.Tables(0).Columns(7).ColumnName = "Meal Allowance"
                'dsData.Tables(0).Columns(8).ColumnName = "Employment Allowance"
                'dsData.Tables(0).Columns(9).ColumnName = "Position Allowance"
                'dsData.Tables(0).Columns(10).ColumnName = "Premi Allowance"
                'dsData.Tables(0).Columns(11).ColumnName = "Other Allowance"
                'dsData.Tables(0).Columns(12).ColumnName = "COS Allowance"
                'dsData.Tables(0).Columns(13).ColumnName = "Jamsostek Allowance"
                'dsData.Tables(0).Columns(14).ColumnName = "Cooperative Allowance"
                'dsData.Tables(0).Columns(15).ColumnName = "THR Aloowance"
                'dsData.Tables(0).Columns(16).ColumnName = "Total Salary"
                'dsData.Tables(0).Columns(17).ColumnName = "Description"


                Dim filename As String = "Salary.xls"
                Dim tw As System.IO.StringWriter = New System.IO.StringWriter()
                Dim hw As System.Web.UI.HtmlTextWriter = New System.Web.UI.HtmlTextWriter(tw)
                Dim dgGrid As DataGrid = New DataGrid()
                dgGrid.DataSource = dtNew 'dsData.Tables(0)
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

    Sub GetDataSearchAllExport()
        Try
            Dim cSalary As New clsHRD
            cSalary.SearchTermSalary = " AND a.isActive = 1"
            cSalary.CurrentPageSalary = 0
            cSalary.strSearch1Salary = ViewState("Search1")
            cSalary.strSearch2Salary = ViewState("Search2")
            cSalary.strSearch3Salary = ViewState("Search3")
            cSalary.strSearch4Salary = ViewState("Search4")
            cSalary.strSearch5Salary = ViewState("Search5")
            cSalary.strSearch6Salary = ViewState("Search6")
            cSalary.strSearch7Salary = ViewState("Search7")
            cSalary.OrderTermSalary = ViewState("SortColumn") & " " & ViewState("SortDirection")

            Dim dsData As New DataSet
            If cSalary.RetrieveSalaryViewSearchXLS(dsData, strErrorMessage) Then
                'For i As Integer = 0 To dsData.Tables(0).Rows.Count - 1
                '    dsData.Tables(0).Rows(i).Item("Description") = dsData.Tables(0).Rows(i).Item("Description").ToString.Replace("[newline]", " ")
                'Next
                For i As Integer = 19 To dsData.Tables(0).Columns.Count - 1
                    dsData.Tables(0).Columns.RemoveAt(19)
                Next
                dsData.Tables(0).Columns.RemoveAt(0)
                dsData.Tables(0).Columns(0).ColumnName = "Employee Code"
                dsData.Tables(0).Columns(1).ColumnName = "Employee Name"
                dsData.Tables(0).Columns(2).ColumnName = "Salary Code"
                dsData.Tables(0).Columns(3).ColumnName = "Date"
                dsData.Tables(0).Columns(4).ColumnName = "THR Only"
                dsData.Tables(0).Columns(5).ColumnName = "Basic Salary"
                dsData.Tables(0).Columns(6).ColumnName = "Contract Allowance"
                dsData.Tables(0).Columns(7).ColumnName = "Meal Allowance"
                dsData.Tables(0).Columns(8).ColumnName = "Employment Allowance"
                dsData.Tables(0).Columns(9).ColumnName = "Position Allowance"
                dsData.Tables(0).Columns(10).ColumnName = "Premi Allowance"
                dsData.Tables(0).Columns(11).ColumnName = "Other Allowance"
                dsData.Tables(0).Columns(12).ColumnName = "COS Allowance"
                dsData.Tables(0).Columns(13).ColumnName = "Jsmsostek Allowance"
                dsData.Tables(0).Columns(14).ColumnName = "Cooperative Allowance"
                dsData.Tables(0).Columns(15).ColumnName = "THR Aloowance"
                dsData.Tables(0).Columns(16).ColumnName = "Total Salary"
                dsData.Tables(0).Columns(17).ColumnName = "Description"

                Dim filename As String = "Salary.xls"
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
    Sub GetData()
        Try
            Dim cSalary As New clsHRD
            cSalary.SearchTermSalary = " AND a.isActive = 1"
            cSalary.CurrentPageSalary = ViewState("CurrentPage")
            cSalary.OrderTermSalary = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cSalary.RetrieveSalary(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView

                Dim dt As DataTable = New DataTable
                dt = dvData.ToTable()
                ViewState("dt") = dt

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
            Dim cSalary As New clsHRD
            Dim dsdata1 As New DataSet
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")

                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            cSalary.PICBySalary = Session("UserPK")
                            cSalary.PicDateSalary = Date.Now
                            cSalary.PageSalary = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cSalary.DescriptionSalary = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cSalary.CreateAccessTrailSalary(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            If Not Row.Item("isAdd_GroupAccess") Then btnNew.Visible = False
                            If Not Row.Item("isEdit_GroupAccess") Then gvData.Columns(9).Visible = False
                            If Not Row.Item("isDelete_GroupAccess") Then gvData.Columns(10).Visible = False

                            txtBasicSalaryMin.Text = 0
                            txtBasicSalaryMax.Text = 0
                            txtTotalSalaryMin.Text = 0
                            txtTotalSalaryMax.Text = 0
                            txtPremiAllowance.Text = 0
                            txtPositionAllowance.Text = 0
                        End If
                    End If
                Next
            Else
                Response.Redirect("default.aspx")
            End If

            If Not Page.IsPostBack Then
                ViewState("CurrentPage") = 1
                txtCurrentPage.Text = "1"
                ViewState("SortColumn") = "SalaryCode"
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing And ViewState("Search7") Is Nothing Then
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
            Session("SalaryDetail.Pk") = ""
            Session("SalaryDetail.Pk") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("Salary_Detail.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvData.RowDeleting
        Try
            gvData.SelectedIndex = e.RowIndex
            Session("SalaryDelete.Pk") = ""
            Session("SalaryDelete.Pk") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("Salary_Delete.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvData.RowEditing
        Try
            gvData.SelectedIndex = e.NewEditIndex
            Session("SalaryEdit.Pk") = ""
            Session("SalaryEdit.Pk") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("Salary_Edit.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            ViewState("Search1") = txtBasicSalaryMin.Text
            ViewState("Search2") = txtBasicSalaryMax.Text
            ViewState("Search3") = txtTotalSalaryMin.Text
            ViewState("Search4") = txtTotalSalaryMax.Text
            ViewState("Search5") = txtEmployeeCodeSalary.Text
            ViewState("Search6") = txtPositionAllowance.Text
            ViewState("Search7") = txtPremiAllowance.Text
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing And ViewState("Search7") Is Nothing Then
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing And ViewState("Search7") Is Nothing Then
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing And ViewState("Search7") Is Nothing Then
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing And ViewState("Search7") Is Nothing Then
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing And ViewState("Search7") Is Nothing Then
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing And ViewState("Search7") Is Nothing Then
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
        Response.Redirect("Salary_Add.aspx")
    End Sub


    Protected Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        Try
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing And ViewState("Search7") Is Nothing Then
                GetDataAllExport()
            Else
                GetDataSearchAllExport()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtBasicSalaryMin.Text = 0
        txtBasicSalaryMax.Text = 0
        txtTotalSalaryMin.Text = 0
        txtTotalSalaryMax.Text = 0
        txtEmployeeCodeSalary.Text = ""
        txtPositionAllowance.Text = 0
        txtPremiAllowance.Text = 0

        ViewState("Search1") = 0
        ViewState("Search2") = 0
        ViewState("Search3") = 0
        ViewState("Search4") = 0
        ViewState("Search5") = ""
        ViewState("Search6") = 0
        ViewState("Search7") = 0
        GetData()
    End Sub

    Protected Sub txtBasicSalaryMin_TextChanged(sender As Object, e As EventArgs) Handles txtBasicSalaryMin.TextChanged
        If txtBasicSalaryMin.Text = "" Then
            txtBasicSalaryMin.Text = 0
        Else
            txtBasicSalaryMin.Text = FormatNumber(txtBasicSalaryMin.Text, 2)
        End If

    End Sub

    Protected Sub txtBasicSalaryMax_TextChanged(sender As Object, e As EventArgs) Handles txtBasicSalaryMax.TextChanged
        If txtBasicSalaryMax.Text = "" Then
            txtBasicSalaryMax.Text = 0
        Else
            txtBasicSalaryMax.Text = FormatNumber(txtBasicSalaryMax.Text, 2)
        End If

    End Sub

    Protected Sub txtTotalSalaryMin_TextChanged(sender As Object, e As EventArgs) Handles txtTotalSalaryMin.TextChanged
        If txtTotalSalaryMin.Text = "" Then
            txtTotalSalaryMin.Text = 0
        Else
            txtTotalSalaryMin.Text = FormatNumber(txtTotalSalaryMin.Text, 2)
        End If

    End Sub

    Protected Sub txtTotalSalaryMax_TextChanged(sender As Object, e As EventArgs) Handles txtTotalSalaryMax.TextChanged
        If txtTotalSalaryMax.Text = "" Then
            txtTotalSalaryMax.Text = 0
        Else
            txtTotalSalaryMax.Text = FormatNumber(txtTotalSalaryMax.Text, 2)
        End If

    End Sub

    Protected Sub txtPositionAllowance_TextChanged(sender As Object, e As EventArgs) Handles txtPositionAllowance.TextChanged
        If txtPositionAllowance.Text = "" Then
            txtPositionAllowance.Text = 0
        Else
            txtPositionAllowance.Text = FormatNumber(txtPositionAllowance.Text, 2)
        End If

    End Sub

    Protected Sub txtPremiAllowance_TextChanged(sender As Object, e As EventArgs) Handles txtPremiAllowance.TextChanged
        If txtPremiAllowance.Text = "" Then
            txtPremiAllowance.Text = 0
        Else
            txtPremiAllowance.Text = FormatNumber(txtPremiAllowance.Text, 2)
        End If

    End Sub

    Protected Sub gvData_DataBound(ByVal sender As Object, ByVal e As GridViewRowEventArgs) Handles gvData.RowDataBound

        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim rowView As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim id = rowView("SalaryCode").ToString()

            Dim dt As DataTable = New DataTable
            dt = ViewState("dt")
            dt.DefaultView.RowFilter = "SalaryCode = '" & id & "'"
            dt = dt.DefaultView.ToTable()

            If dt.Rows.Count > 0 Then

                Dim strBasicSalary As String = GlobalClass.AES_Decrypt(dt.Rows(0)(4), GlobalClass._PasswordString)

                Dim strPositionAllowance As String = GlobalClass.AES_Decrypt(dt.Rows(0)(8), GlobalClass._PasswordString)
                Dim strPremiAllowance As String = GlobalClass.AES_Decrypt(dt.Rows(0)(9), GlobalClass._PasswordString)

                Dim strTHRAllowance As String = GlobalClass.AES_Decrypt(dt.Rows(0)(11), GlobalClass._PasswordString)
                Dim strTotalSalary As String = GlobalClass.AES_Decrypt(dt.Rows(0)(16), GlobalClass._PasswordString)

                Dim lblBasicSalary As Label = CType(e.Row.FindControl("lblBasicSalary"), Label)
                Dim lblPositionAllowance As Label = CType(e.Row.FindControl("lblPositionAllowance"), Label)
                Dim lblPremiAllowance As Label = CType(e.Row.FindControl("lblPremiAllowance"), Label)
                Dim lblTotalSalary As Label = CType(e.Row.FindControl("lblTotalSalary"), Label)
                Dim lblTHRAllowance As Label = CType(e.Row.FindControl("lblTHRAllowance"), Label)

                lblBasicSalary.Text = "Rp. " + FormatNumber(strBasicSalary, 2)
                lblPositionAllowance.Text = "Rp. " + FormatNumber(strPositionAllowance, 2)
                lblPremiAllowance.Text = "Rp. " + FormatNumber(strPremiAllowance, 2)
                lblTotalSalary.Text = "Rp. " + FormatNumber(strTotalSalary, 2)
                lblTHRAllowance.Text = "Rp. " + FormatNumber(strTHRAllowance, 2)

            End If

        End If
    End Sub
End Class