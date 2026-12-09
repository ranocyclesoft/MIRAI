Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Partial Public Class HRDOvertime_Add
    Inherits System.Web.UI.Page
    'Private logger As NLog.Logger = NLog.LogManager.GetCurrentClassLogger()
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isAdd_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            'GetCreatorDetail(Session("Username"))

                            'btnBrowseCode.Attributes.Add("onclick", "javascript:return OpenPopupEmployeeNew('" & hfCode.ClientID & "','" & txtCode.ClientID & "','" & txtCreatorName.ClientID & "')")
                            'txtCode.Attributes.Add("readonly", "readonly")
                            'txtCreatorName.Attributes.Add("readonly", "readonly")

                            'btnPosition.Attributes.Add("onclick", "javascript:return OpenPopupPosition('" & hfPosition.ClientID & "','" & txtCreatorPosition.ClientID & "')")
                            'txtCreatorPosition.Attributes.Add("readonly", "readonly")

                            'BtnDept.Attributes.Add("onclick", "javascript:return OpenPopupDepartment('" & hfDept.ClientID & "','" & txtCreatorDept.ClientID & "')")
                            'txtCreatorDept.Attributes.Add("readonly", "readonly")

                            'BtnPlant.Attributes.Add("onclick", "javascript:return OpenPopupBranch('" & hfPlant.ClientID & "','" & txtplant.ClientID & "')")
                            'txtplant.Attributes.Add("readonly", "readonly")

                            tpPlantoStartOvertime.Hour = TimeOfDay.Hour
                            tpPlantoEndOvertime.Hour = TimeOfDay.Hour
                            tpPlantoStartOvertime.Minute = TimeOfDay.Minute
                            tpPlantoEndOvertime.Minute = TimeOfDay.Minute

                            txtCreateDate.Text = Date.Now.ToString("dd-MMM-yyyy")
                            txtCode.Text = Session("EmpCode")
                            txtCreatorName.Text = Session("EmpName")
                            hfCode.Value = Session("FkEmp")
                            hfDept.Value = Session("PkDepartment")
                            txtCreatorDept.Text = Session("Department")
                            hfPosition.Value = Session("PkPosition")
                            txtCreatorPosition.Text = Session("Position")
                            hfPlant.Value = Session("PkPlant")
                            txtplant.Text = Session("Plant")

                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICByOvertime = Session("UserPK")
                            cAuditTrail.PICDateOvertime = Date.Now
                            cAuditTrail.PageOvertime = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionOvertime = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailOvertime(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If
                        End If
                    End If
                Next
            Else
                Response.Redirect("default.aspx")
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim datPlantoStartOvertime As DateTime
        Dim datPlantoEndOvertime As DateTime

        'Dim datRealizationStartingOvertime As DateTime
        'Dim datRealizationEndingOvertime As DateTime
        Try
            Dim cCounter As New ClsCounter
            strErrorMessage = ""
            'If String.IsNullOrEmpty(txtCode.Text) Then
            '    strErrorMessage += "Employee Code Must Be Selected.<br />"
            'End If
            'If String.IsNullOrEmpty(txtCreatorDept.Text) Then
            '    strErrorMessage += "Department Must Be Selected. <br />"
            'End If
            'If String.IsNullOrEmpty(txtCreatorPosition.Text) Then
            '    strErrorMessage += "Position Must Be selected. <br />"
            'End If
            'If String.IsNullOrEmpty(txtplant.Text) Then
            '    strErrorMessage += "Plant Must Be Selected. <br />"
            'End If
            If String.IsNullOrEmpty(txtTaskDetails.Text) Then
                strErrorMessage += "Task Detail Must Be Filled In. <br />"
            End If
            If String.IsNullOrEmpty(txtPlantoStartOvertime.Text) Then
                strErrorMessage += "Start Overtime Plan Must Be Selected. <br />"
            End If
            If String.IsNullOrEmpty(txtPlantoEndOvertime.Text) Then
                strErrorMessage += "End Overtime Plan Must Be Selected. <br />"
            End If
            If String.IsNullOrEmpty(txtOvertimeNo.Text) Then
                strErrorMessage += "Type Overtime Must Be Selected. <br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            datPlantoStartOvertime = CDate(txtPlantoStartOvertime.Text)
            datPlantoEndOvertime = CDate(txtPlantoEndOvertime.Text)

            datPlantoStartOvertime = CDate(txtPlantoStartOvertime.Text & " " & tpPlantoStartOvertime.Hour & ":" & tpPlantoStartOvertime.Minute & ":00")
            datPlantoEndOvertime = CDate(txtPlantoEndOvertime.Text & " " & tpPlantoEndOvertime.Hour & ":" & tpPlantoEndOvertime.Minute & ":00")

            Dim compareResult As Int16 = DateTime.Compare(datPlantoStartOvertime, datPlantoEndOvertime)
            If (compareResult > 0) Then
                strErrorMessage += "Start Overtime Plan Cannot be grater than End Overtime Plan.<br />"
            End If

            'If datPlantoStartOvertime > datPlantoEndOvertime Then
            '    strErrorMessage += "Start Overtime Plan Cannot be grater than End Overtime Plan.<br />"
            'End If

            'If datPlantoStartOvertime < DateTime.Now Then
            '    strErrorMessage += "Start Overtime Plan Cannot be less than now.<br />"
            'End If

            'datRealizationStartingOvertime = CDate(txtRealizationStartingOvertime.Text)
            'datRealizationEndingOvertime = CDate(txtRealizationEndingOvertime.Text)

            'datRealizationStartingOvertime = CDate(txtRealizationStartingOvertime.Text & " " & tpRealiStart.Hour & ":" & tpRealiStart.Minute & ":00")
            'datRealizationEndingOvertime = CDate(txtRealizationEndingOvertime.Text & " " & tpRealiEnd.Hour & ":" & tpRealiEnd.Minute & ":00")

            Dim bolPlantoStartOvertime As Boolean = (datPlantoStartOvertime.DayOfWeek = DayOfWeek.Saturday Or datPlantoStartOvertime.DayOfWeek = DayOfWeek.Sunday)
            Dim bolPlantoEndOvertime As Boolean = (datPlantoEndOvertime.DayOfWeek = DayOfWeek.Saturday Or datPlantoEndOvertime.DayOfWeek = DayOfWeek.Sunday)

            Dim bolPlanToStartIsHoliday As Boolean = GetHoliday(CDate(txtPlantoStartOvertime.Text))
            Dim bolPlanToEndIsHoliday As Boolean = GetHoliday(CDate(txtPlantoEndOvertime.Text))

            Dim intervalDayStartAndEnd As Integer = DateDiff(DateInterval.Day, CDate(txtPlantoStartOvertime.Text), CDate(txtPlantoEndOvertime.Text))

            If bolPlantoStartOvertime = False And bolPlantoEndOvertime = False Then
                If bolPlanToStartIsHoliday = False And bolPlanToEndIsHoliday = False Then
                    If intervalDayStartAndEnd <= 1 Then
                        If (datPlantoEndOvertime > CDate(txtPlantoStartOvertime.Text & "") And datPlantoStartOvertime < CDate(txtPlantoStartOvertime.Text & "")) Or (datPlantoEndOvertime > CDate(txtPlantoEndOvertime.Text & "") And datPlantoStartOvertime < CDate(txtPlantoEndOvertime.Text & "")) Then
                            strErrorMessage += "Overtime Cannot be submitted during office hours.<br />"
                        End If
                    Else
                        strErrorMessage += "Overtime Cannot be submitted during office hours.<br />"
                    End If
                ElseIf bolPlanToStartIsHoliday = True And bolPlanToEndIsHoliday = False Then
                    If intervalDayStartAndEnd <= 1 Then
                        If datPlantoEndOvertime > CDate(txtPlantoEndOvertime.Text & " 08:30") Then
                            strErrorMessage += "Overtime Cannot be submitted during office hours.<br />"
                        End If
                    Else
                        strErrorMessage += "Overtime Cannot be submitted during office hours.<br />"
                    End If
                ElseIf bolPlanToStartIsHoliday = False And bolPlanToEndIsHoliday = True Then
                    If intervalDayStartAndEnd <= 1 Then
                        If datPlantoStartOvertime < CDate(txtPlantoStartOvertime.Text & " 17:30") Then
                            strErrorMessage += "Overtime Cannot be submitted during office hours.<br />"
                        End If
                    Else
                        strErrorMessage += "Overtime Cannot be submitted during office hours.<br />"
                    End If
                End If
            ElseIf bolPlantoStartOvertime = True And bolPlantoEndOvertime = False Then
                If bolPlanToEndIsHoliday = False Then
                    If intervalDayStartAndEnd <= 1 Then
                        If datPlantoEndOvertime > CDate(txtPlantoEndOvertime.Text & " 08:30") Then
                            strErrorMessage += "Overtime Cannot be submitted during office hours.<br />"
                        End If
                    Else
                        strErrorMessage += "Overtime Cannot be submitted during office hours.<br />"
                    End If
                End If
            ElseIf bolPlantoStartOvertime = False And bolPlantoEndOvertime = True Then
                If bolPlanToStartIsHoliday = False Then
                    If intervalDayStartAndEnd <= 1 Then
                        If datPlantoStartOvertime < CDate(txtPlantoStartOvertime.Text & " 17:30") Then
                            strErrorMessage += "Overtime Cannot be submitted during office hours.<br />"
                        End If
                    Else
                        strErrorMessage += "Overtime Cannot be submitted during office hours.<br />"
                    End If
                End If
            Else
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim strCode As String
            If Session("Plant") = "Bitung" Then
                cCounter.ModuleCounter = "Overtime"
                cCounter.FkPlant = "1"
            End If
            If Session("Plant") = "Karawang" Then
                cCounter.ModuleCounter = "Overtime"
                cCounter.FkPlant = "2"
            End If

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim cOvertime As New clsHRD

            'cOvertime.CodeOvertime = "OV" & strPlantCode & "YY" & Month(Date.Now).ToString("00") & Year(Date.Now).ToString("0000") & strCode
            cOvertime.CodeOvertime = strCode
            cOvertime.DateOvertime = CDate(txtCreateDate.Text)
            cOvertime.FkDepartmentOvertime = hfDept.Value
            cOvertime.FkEmployee = hfCode.Value
            cOvertime.NikOvertime = txtCode.Text
            cOvertime.NameOvertime = txtCreatorName.Text
            cOvertime.FkPositionOvertime = hfPosition.Value
            cOvertime.FkPlantOvertime = hfPlant.Value
            cOvertime.TaskDetails = txtTaskDetails.Text
            cOvertime.PlantStart = datPlantoStartOvertime
            cOvertime.PlantEnd = datPlantoEndOvertime
            cOvertime.TypeOvertimeValue = DropDownList1.SelectedValue
            cOvertime.TotalPlanHourofOvertime = DateDiff(DateInterval.Hour, datPlantoStartOvertime, datPlantoEndOvertime)
            cOvertime.PICByOvertime = Session("UserPK")
            cOvertime.PICPositionOvertime = Session("PkPosition")
            'If cOvertime.ResultOvertime = 0 Then
            If cOvertime.CheckBasicSalaryForOvertime(strErrorMessage) Then
                If cOvertime.ResultOvertime > 0 Then
                    If cOvertime.CreateOvertimeForm(strErrorMessage) Then

                        Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                        Dim con2 As New SqlConnection(constr2)
                        Dim cmd2 As New SqlCommand
                        con2.Open()
                        cmd2.CommandType = CommandType.Text
                        If Session("Plant") = "Bitung" Then
                            cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Overtime' and Fk_Plant = 1 "
                        ElseIf Session("Plant") = "Karawang" Then
                            cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Overtime' and Fk_Plant = 2 "
                        End If
                        cmd2.Connection = con2
                        cmd2.ExecuteNonQuery()

                        con2.Close()

                        Dim cAuditTrail As New clsHRD
                        cAuditTrail.TypeOvertime = "Create New"
                        cAuditTrail.PICByOvertime = Session("UserPK")
                        cAuditTrail.PICDateOvertime = Date.Now
                        cAuditTrail.PageOvertime = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                        cAuditTrail.DescriptionOvertime = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCode.Text
                        If Not cAuditTrail.CreateActionTrailOvertime(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("HRDOvertime_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Basic Salary Employee Not Found Cannot Add Overtime")
                End If
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Public Function GetHoliday(ByVal datDate As DateTime) As Boolean
        Dim SqlConn As New SqlConnection(ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Dim Result As Integer = 0

        SqlConn.Open()
        SqlCmd.Parameters.Add("@date", SqlDbType.DateTime).Value = datDate
        SqlCmd.CommandType = CommandType.Text
        SqlCmd.CommandText = "HRD_GetHoliday @date"
        SqlCmd.Connection = SqlConn
        SqlDr = SqlCmd.ExecuteReader

        While SqlDr.Read
            If Not IsDBNull(SqlDr("Result")) Then Result = SqlDr("Result")
        End While
        SqlConn.Close()
        If Result = 0 Then
            Return False
        Else
            Return True
        End If
    End Function
    'Private Sub getDataDetailApproval()
    '    Try
    '        Dim cApprovalSchema As New ClsApprovalSchema
    '        cApprovalSchema.PkIdTransaksi = Convert.ToInt64(Session("PkOvertimeForm"))
    '        cApprovalSchema.TransTableName = "Tr_HRDEmployeeOvertime"
    '        Dim dsDataDetail As New DataSet
    '        If cApprovalSchema.RetrieveApprovalStatusDetail(dsDataDetail, strErrorMessage) Then
    '            Dim dtApproval As DataTable = dsDataDetail.Tables(0)
    '            gvApproval.DataSource = dtApproval
    '            gvApproval.DataBind()
    '        Else
    '            Throw New Exception(strErrorMessage)
    '        End If
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try

    'End Sub
    'Private Sub GetCreatorDetail(ByVal strUserName As String)

    '    Try
    '        Dim conGetPos As New SqlConnection(ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString)
    '        Dim cmdGetPos As New SqlCommand

    '        cmdGetPos.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = strUserName
    '        cmdGetPos.CommandType = CommandType.Text
    '        cmdGetPos.CommandText = "EXEC HRD_CreatorDetailByUsername @Username"
    '        cmdGetPos.Connection = conGetPos
    '        Dim sdaGetPos As New SqlDataAdapter(cmdGetPos)
    '        Dim dtGetPos As New DataTable()
    '        sdaGetPos.Fill(dtGetPos)
    '        hfFkEmp.Value = dtGetPos.Rows(0)("FkEmp").ToString()
    '        txtCreatorNIK.Text = dtGetPos.Rows(0)("EmployeeCode").ToString()
    '        txtCreatorName.Text = dtGetPos.Rows(0)("EmployeeName").ToString()
    '        txtCreatorDept.Text = dtGetPos.Rows(0)("DepartmentName").ToString()
    '        txtCreatorPosition.Text = dtGetPos.Rows(0)("PositionName").ToString()
    '        conGetPos.Close()

    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try

    'End Sub
    'Protected Sub gvEmployee_RowCommand(ByVal sender As Object, ByVal e As GridViewCommandEventArgs)
    '    Try
    '        Dim txtEmployeeCode As TextBox = gvEmployee.FooterRow.FindControl("txtEmployeeCode")
    '        Dim txtEmployeeName As TextBox = gvEmployee.FooterRow.FindControl("txtEmployeeName")
    '        If e.CommandName.Equals("AddNew") Then
    '            strErrorMessage = ""
    '            If txtEmployeeCode.Text = "" Then
    '                strErrorMessage += "No Employee Selected."
    '            End If

    '            If Not String.IsNullOrEmpty(strErrorMessage) Then
    '                Throw New Exception(strErrorMessage)
    '            End If

    '            Dim dtDetail As New DataTable
    '            dtDetail = ViewState("EmployeeOvertime.dtEmployee")

    '            If Not String.IsNullOrEmpty(dtDetail.Rows(0).Item(1).ToString) Then
    '                dtDetail.Rows.Add()
    '            Else
    '                gvEmployee.Rows(0).Cells(2).Visible = True
    '                gvEmployee.Rows(0).Cells(3).Visible = True
    '            End If
    '            dtDetail.Rows(dtDetail.Rows.Count - 1).Item("NIKofPersonDoingOvertime") = txtEmployeeCode.Text
    '            dtDetail.Rows(dtDetail.Rows.Count - 1).Item("NameofPersonDoingOvertime") = txtEmployeeName.Text

    '            ViewState("EmployeeOvertime.dtEmployee") = dtDetail

    '            gvEmployee.DataSource = dtDetail
    '            gvEmployee.DataBind()

    '            ViewState("EmployeeOvertime.dtEmployeeCount") = gvEmployee.Rows.Count.ToString

    '        End If
    '    Catch ex As Exception
    '        Me.cvErrorMessage.IsValid = False
    '        Me.cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub

    'Protected Sub gvEmployee_RowDeleting(ByVal sender As Object, ByVal e As GridViewDeleteEventArgs)
    '    Try
    '        Dim dtDetail As New DataTable
    '        dtDetail = ViewState("EmployeeOvertime.dtEmployee")

    '        dtDetail.Rows.RemoveAt(e.RowIndex)

    '        If dtDetail.Rows.Count = 0 Then
    '            dtDetail.Rows.Add()

    '            ViewState("EmployeeOvertime.dtEmployee") = dtDetail

    '            gvEmployee.DataSource = dtDetail
    '            gvEmployee.DataBind()

    '            gvEmployee.Rows(0).Cells(2).Visible = False
    '            gvEmployee.Rows(0).Cells(3).Visible = False

    '            ViewState("EmployeeOvertime.dtEmployeeCount") = CStr(gvEmployee.Rows.Count - 1).ToString

    '        Else
    '            ViewState("EmployeeOvertime.dtEmployee") = dtDetail

    '            gvEmployee.DataSource = dtDetail
    '            gvEmployee.DataBind()

    '            ViewState("EmployeeOvertime.dtEmployeeCount") = gvEmployee.Rows.Count.ToString
    '        End If

    '    Catch ex As Exception
    '        Me.cvErrorMessage.IsValid = False
    '        Me.cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub

    'Protected Sub gvEmployee_RowEditing(ByVal sender As Object, ByVal e As GridViewEditEventArgs)
    '    Try
    '        gvEmployee.EditIndex = e.NewEditIndex
    '        Dim dtDetail As New DataTable
    '        dtDetail = ViewState("EmployeeOvertime.dtEmployee")
    '        gvEmployee.DataSource = dtDetail
    '        gvEmployee.DataBind()

    '        Dim txtEmployeeCodeEdit As TextBox = gvEmployee.Rows(gvEmployee.EditIndex).FindControl("txtEmployeeCodeEdit")
    '        Dim txtEmployeeNameEdit As TextBox = gvEmployee.Rows(gvEmployee.EditIndex).FindControl("txtEmployeeNameEdit")

    '        Dim btnBrowseEmployeeCodeEdit As Button = gvEmployee.Rows(gvEmployee.EditIndex).FindControl("btnBrowseEmployeeCodeEdit")
    '        Dim hfEmployeeCodeEdit As HiddenField = gvEmployee.Rows(gvEmployee.EditIndex).FindControl("hfEmployeeCodeEdit")

    '        btnBrowseEmployeeCodeEdit.Attributes.Add("onclick", "javascript:OpenPopupEmployee('" & hfEmployeeCodeEdit.ClientID & "','" & txtEmployeeCodeEdit.ClientID & "','" & txtEmployeeNameEdit.ClientID & "')")
    '        txtEmployeeCodeEdit.Attributes.Add("readonly", "readonly")
    '        txtEmployeeNameEdit.Attributes.Add("readonly", "readonly")

    '    Catch ex As Exception
    '        Me.cvErrorMessage.IsValid = False
    '        Me.cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub

    'Protected Sub gvEmployee_RowUpdating(ByVal sender As Object, ByVal e As GridViewUpdateEventArgs)
    '    Try
    '        Dim dtDetail As New DataTable
    '        dtDetail = ViewState("EmployeeOvertime.dtEmployee")

    '        Dim txtEmployeeCodeEdit As TextBox = gvEmployee.Rows(gvEmployee.EditIndex).FindControl("txtEmployeeCodeEdit")
    '        Dim txtEmployeeNameEdit As TextBox = gvEmployee.Rows(gvEmployee.EditIndex).FindControl("txtEmployeeNameEdit")

    '        strErrorMessage = ""
    '        If txtEmployeeCodeEdit.Text = "" Then
    '            strErrorMessage += "No Employee Selected."
    '        End If

    '        If Not String.IsNullOrEmpty(strErrorMessage) Then
    '            Throw New Exception(strErrorMessage)
    '        End If

    '        dtDetail.Rows(gvEmployee.EditIndex).Item("NIKofPersonDoingOvertime") = txtEmployeeCodeEdit.Text
    '        dtDetail.Rows(gvEmployee.EditIndex).Item("NameofPersonDoingOvertime") = txtEmployeeNameEdit.Text

    '        ViewState("EmployeeOvertime.dtEmployee") = dtDetail

    '        gvEmployee.EditIndex = -1
    '        gvEmployee.DataSource = dtDetail
    '        gvEmployee.DataBind()

    '        ViewState("EmployeeOvertime.dtEmployeeCount") = gvEmployee.Rows.Count.ToString
    '    Catch ex As Exception
    '        Me.cvErrorMessage.IsValid = False
    '        Me.cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub

    'Protected Sub gvEmployee_RowCancelingEdit(ByVal sender As Object, ByVal e As GridViewCancelEditEventArgs)
    '    Try
    '        gvEmployee.EditIndex = -1
    '        Dim dtDetail As New DataTable
    '        dtDetail = ViewState("EmployeeOvertime.dtEmployee")
    '        gvEmployee.DataSource = dtDetail
    '        gvEmployee.DataBind()
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub

    'Protected Sub gvEmployee_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvEmployee.RowDataBound
    '    Try
    '        If e.Row.RowType = DataControlRowType.Footer Then
    '            Dim txtEmployeeCode As TextBox = e.Row.FindControl("txtEmployeeCode")
    '            Dim txtEmployeeName As TextBox = e.Row.FindControl("txtEmployeeName")

    '            Dim btnBrowseEmployeeCode As Button = e.Row.FindControl("btnBrowseEmployeeCode")
    '            Dim hfEmployeeCode As HiddenField = e.Row.FindControl("hfEmployeeCode")

    '            btnBrowseEmployeeCode.Attributes.Add("onclick", "javascript:OpenPopupEmployeeNew('" & hfEmployeeCode.ClientID & "','" & txtEmployeeCode.ClientID & "','" & txtEmployeeName.ClientID & "')")
    '            txtEmployeeCode.Attributes.Add("readonly", "readonly")
    '            txtEmployeeName.Attributes.Add("readonly", "readonly")

    '        End If
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub

    'Private Sub gvApproval_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvApproval.RowDataBound
    '    Try
    '        If e.Row.RowType = DataControlRowType.DataRow Then
    '            If e.Row.Cells(5).Text = "1" Then
    '                e.Row.Cells(5).Text = "In Approval"
    '            ElseIf e.Row.Cells(5).Text = "2" Then
    '                e.Row.Cells(5).Text = "Reject"
    '            ElseIf e.Row.Cells(5).Text = "3" Then
    '                e.Row.Cells(5).Text = "Approve"
    '            ElseIf e.Row.Cells(5).Text = "4" Then
    '                e.Row.Cells(5).Text = "Pending"
    '            Else
    '                e.Row.Cells(5).Text = "Full Approve"
    '            End If
    '        End If
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub
    'Protected Sub cbRequestForOther_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles cbRequestForOther.CheckedChanged
    '    If cbRequestForOther.Checked = True Then
    '        trGridEmployee.Visible = True
    '    Else
    '        trGridEmployee.Visible = False
    '    End If
    'End Sub

    Protected Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Response.Redirect("HRDOvertime_View.aspx")
    End Sub
End Class