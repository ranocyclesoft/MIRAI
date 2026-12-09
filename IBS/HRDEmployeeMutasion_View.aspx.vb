Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Public Class HRDEmployeeMutasion_View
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
            Dim cVehicle As New clsHRD
            cVehicle.SearchTermApplication = " AND a.isActive = 1"
            cVehicle.CurrentPageApplication = ViewState("CurrentPage")
            cVehicle.strSearch1Application = ViewState("Search1")
            cVehicle.strSearch2Application = ViewState("Search2")
            cVehicle.strSearch3Application = ViewState("Search3")
            cVehicle.strSearch4Application = ChangeDateFormat(ViewState("Search4"))
            cVehicle.strSearch5Application = ChangeDateFormat(ViewState("Search5"))
            'cVehicle.RackCode = ViewState("Search2")
            'cVehicle.TypeApplication = ViewState("Search1")
            cVehicle.OrderTermApplication = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cVehicle.RetrieveApplicationSearch(dsData, strErrorMessage) Then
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
    Sub GetDataAllExport()
        Try
            Dim cBank As New clsHRD
            cBank.SearchTermApplication = " AND a.isActive = 1"
            cBank.CurrentPageApplication = 0
            cBank.OrderTermApplication = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cBank.RetrieveApplication(dsData, strErrorMessage) Then
                For i As Integer = 0 To dsData.Tables(0).Rows.Count - 1
                    dsData.Tables(0).Rows(i).Item("Description") = dsData.Tables(0).Rows(i).Item("Description").ToString.Replace("[newline]", " ")
                Next
                For i As Integer = 25 To dsData.Tables(0).Columns.Count - 1
                    dsData.Tables(0).Columns.RemoveAt(25)
                Next
                dsData.Tables(0).Columns.RemoveAt(0)
                dsData.Tables(0).Columns(0).ColumnName = "Employee Mutation Code"
                dsData.Tables(0).Columns(1).ColumnName = "Periode"
                dsData.Tables(0).Columns(4).ColumnName = "Mutasion Type"
                dsData.Tables(0).Columns(5).ColumnName = "Description"
                dsData.Tables(0).Columns(22).ColumnName = "NIK"
                dsData.Tables(0).Columns(21).ColumnName = "Departement"
                dsData.Tables(0).Columns(20).ColumnName = "EmployeeName"


                Dim filename As String = "Employee_Mutasion.xls"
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

    Sub GetDataSearchAllExport()
        Try
            'Dim cBank As New clsHRD
            'cBank.SearchTermApplication = " AND isActive = 1"
            Dim cVehicle As New clsHRD
            cVehicle.SearchTermApplication = " AND a.isActive = 1"
            cVehicle.CurrentPageApplication = 0
            'cBank.CurrentPageApplication = 0
            'cBank.strSearch1Application = ViewState("Search1")
            'cBank.strSearch2Application = ViewState("Search2")
            'cBank.strSearch3Application = ViewState("Search3")
            'cBank.strSearch4Application = ViewState("Search4")
            'cBank.strSearch5Application = ViewState("Search5")
            cVehicle.strSearch1Application = ViewState("Search1")
            cVehicle.strSearch2Application = ViewState("Search2")
            cVehicle.strSearch3Application = ViewState("Search3")
            cVehicle.strSearch4Application = ChangeDateFormat(ViewState("Search4"))
            cVehicle.strSearch5Application = ChangeDateFormat(ViewState("Search5"))
            'cBank.OrderTermApplication = ViewState("SortColumn") & " " & ViewState("SortDirection")
            cVehicle.OrderTermApplication = ViewState("SortColumn") & " " & ViewState("SortDirection")

            Dim dsData As New DataSet
            If cVehicle.RetrieveApplicationSearch(dsData, strErrorMessage) Then
                For i As Integer = 0 To dsData.Tables(0).Rows.Count - 1
                    dsData.Tables(0).Rows(i).Item("Description") = dsData.Tables(0).Rows(i).Item("Description").ToString.Replace("[newline]", " ")
                Next
                For i As Integer = 25 To dsData.Tables(0).Columns.Count - 1
                    dsData.Tables(0).Columns.RemoveAt(25)
                Next
                dsData.Tables(0).Columns.RemoveAt(0)
                dsData.Tables(0).Columns(0).ColumnName = "Employee Mutation Code"
                dsData.Tables(0).Columns(1).ColumnName = "Periode"
                dsData.Tables(0).Columns(4).ColumnName = "Mutasion Type"
                dsData.Tables(0).Columns(5).ColumnName = "Description"
                dsData.Tables(0).Columns(22).ColumnName = "NIK"
                dsData.Tables(0).Columns(21).ColumnName = "Departement"
                dsData.Tables(0).Columns(20).ColumnName = "Employee Name"


                Dim filename As String = "Employee_Mutasion.xls"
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
            Dim cBank As New clsHRD
            cBank.SearchTermApplication = " AND a.isActive = 1"
            cBank.CurrentPageApplication = ViewState("CurrentPage")
            cBank.OrderTermApplication = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cBank.RetrieveApplication(dsData, strErrorMessage) Then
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
            'GetDepartment()
            Dim cBank As New clsHRD
            Dim dsdata1 As New DataSet
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")

                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            btnBrowseEmployeeMutasion.Attributes.Add("onclick", "javascript:return OpenPopupEmployee('" & hfEmployeeMutasion.ClientID & "','" & txtEmployeeMutasion.ClientID & "')")
                            txtEmployeeMutasion.Attributes.Add("readonly", "readonly")


                            btnBrowseDepartmentMutasion.Attributes.Add("onclick", "javascript:return OpenPopupDepartment('" & hfDepartmentMutasion.ClientID & "','" & txtDepartmentMutasion.ClientID & "','" & "')")
                            txtDepartmentMutasion.Attributes.Add("readonly", "readonly")

                            hfDepartmentMutasion.Value = 0
                            hfEmployeeMutasion.Value = 0

                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICByApplication = Session("UserPK")
                            cAuditTrail.PICDateApplication = Date.Now
                            cAuditTrail.PageApplication = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionApplication = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailApplication(strErrorMessage) Then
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
                ViewState("SortColumn") = "Date"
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing Then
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
            Session("HRDEmployeeMutasion_Detail.Pk") = ""
            Session("HRDEmployeeMutasion_Detail.Pk") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("HRDEmployeeMutasion_Detail.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvData.RowDeleting
        Try
            gvData.SelectedIndex = e.RowIndex
            Session("HRDEmployeeMutasion_Delete.Pk") = ""
            Session("HRDEmployeeMutasion_Delete.Pk") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("HRDEmployeeMutasion_Delete.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvData.RowEditing
        Try
            gvData.SelectedIndex = e.NewEditIndex
            Session("HRDEmployeeMutasion_Edit.Pk") = ""
            Session("HRDEmployeeMutasion_Edit.Pk") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("HRDEmployeeMutasion_Edit.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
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
    '        ddDepartment.DataTextField = "DepartmentName"
    '        ddDepartment.DataValueField = "PkDepartment"
    '        ddDepartment.DataBind()
    '        ddDepartment.Items.Insert(0, New ListItem(" ", "0"))
    '        ddDepartment.SelectedIndex = 0
    '        conGetDept.Close()

    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try

    'End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            strErrorMessage = ""
            If txtPriodStart.Text <> "" Then
                If txtPriodeEnd.Text = "" Then
                    strErrorMessage += "Periode End Date Must Be Filled In.<br />"
                End If
            End If


            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            ViewState("Search1") = txtEmployeeMutasion.Text
            ViewState("Search2") = txtDepartmentMutasion.Text
            ViewState("Search3") = txtNik.Text
            ViewState("Search4") = txtPriodStart.Text
            ViewState("Search5") = txtPriodeEnd.Text
            ViewState("CurrentPage") = 1
            txtCurrentPage.Text = ViewState("CurrentPage")
            'ViewState("Search2") = hfBranchSearch.Value
            'ViewState("Search3") = hfPositionSearch.Value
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing Then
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing Then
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing Then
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing Then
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing Then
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing Then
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
        Response.Redirect("HRDEmployeeMutasion_Add.aspx")
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnClear.Click
        txtEmployeeMutasion.Text = ""
        txtDepartmentMutasion.Text = ""
        txtNik.Text = ""
        txtPriodStart.Text = ""
        txtPriodeEnd.Text = ""
        hfDepartmentMutasion.Value = 0
        hfEmployeeMutasion.Value = 0
        'hfRackGroupSearch.Value = 0
        ViewState("Search1") = 0
        ViewState("Search2") = 0
        ViewState("Search3") = ""
        ViewState("Search4") = ""
        ViewState("Search5") = ""
        GetData()
    End Sub
    Protected Sub gvData_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvData.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.DataRow Then
                If e.Row.Cells(6).Text = "Full Approved" Or e.Row.Cells(6).Text = "Rejected" Or e.Row.Cells(6).Text = "In Approval" Then
                    e.Row.Cells(9).Enabled = False
                    e.Row.Cells(10).Enabled = False
                End If
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        Try
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing Then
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