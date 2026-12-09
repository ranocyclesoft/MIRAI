Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Partial Public Class HRDOvertime_Edit
    Inherits System.Web.UI.Page
    'Private logger As NLog.Logger = NLog.LogManager.GetCurrentClassLogger()
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isAdd_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("HRDOvertimeEdit.Pk").ToString) Then
                                Response.Redirect("HRDOvertime_View.aspx")
                            End If

                            txtCreateDate.Text = DateTime.Now.ToString("dd-MMM-yyyy")
                            txtCreateDate.Attributes.Add("readonly", "readonly")

                            'btnBrowseCode.Attributes.Add("onclick", "javascript:return OpenPopupEmployeeNew('" & hfCode.ClientID & "','" & txtCode.ClientID & "','" & txtCreatorName.ClientID & "')")
                            'txtCode.Attributes.Add("readonly", "readonly")
                            'txtCreatorName.Attributes.Add("readonly", "readonly")

                            'btnPosition.Attributes.Add("onclick", "javascript:return OpenPopupPosition('" & hfPosition.ClientID & "','" & txtCreatorPosition.ClientID & "')")
                            'txtCreatorPosition.Attributes.Add("readonly", "readonly")

                            'BtnDept.Attributes.Add("onclick", "javascript:return OpenPopupDepartment('" & hfDept.ClientID & "','" & txtCreatorDept.ClientID & "')")
                            'txtCreatorDept.Attributes.Add("readonly", "readonly")

                            'BtnPlant.Attributes.Add("onclick", "javascript:return OpenPopupBranch('" & hfPlant.ClientID & "','" & txtplant.ClientID & "')")
                            'txtplant.Attributes.Add("readonly", "readonly")

                            txtPlantoStartOvertime.Text = DateTime.Now.ToString("dd-MMM-yyyy")
                            txtPlantoStartOvertime.Attributes.Add("readonly", "readonly")

                            txtPlantoEndOvertime.Text = DateTime.Now.ToString("dd-MMM-yyyy")
                            txtPlantoEndOvertime.Attributes.Add("readonly", "readonly")

                            'txtRealizationStartingOvertime.Text = DateTime.Now.ToString("dd-MMM-yyyy")
                            'txtRealizationStartingOvertime.Attributes.Add("readonly", "readonly")

                            'txtRealizationEndingOvertime.Text = DateTime.Now.ToString("dd-MMM-yyyy")
                            'txtRealizationEndingOvertime.Attributes.Add("readonly", "readonly")

                            'trRealizationStartingOvertime.Visible = False
                            'trRealizationEndingOvertime.Visible = False

                            Dim PkId As String = Session("HRDOvertimeEdit.Pk")
                            Dim cTrHRDOvertimeForm As New clsHRD
                            cTrHRDOvertimeForm.PKOvertime = PkId
                            If cTrHRDOvertimeForm.RetrieveOvertimeForms(dsData, strErrorMessage) Then
                                txtNo.Text = cTrHRDOvertimeForm.CodeOvertime
                                txtCode.Text = cTrHRDOvertimeForm.NikOvertime
                                txtCreateDate.Text = cTrHRDOvertimeForm.DateOvertime.ToString("dd-MMM-yyyy")
                                txtCreatorName.Text = cTrHRDOvertimeForm.NameOvertime
                                hfPosition.Value = cTrHRDOvertimeForm.FkPositionOvertime
                                txtCreatorPosition.Text = cTrHRDOvertimeForm.PositionOvertime
                                hfDept.Value = cTrHRDOvertimeForm.FkDepartmentOvertime
                                txtCreatorDept.Text = cTrHRDOvertimeForm.DepartmentOvertime
                                hfPlant.Value = cTrHRDOvertimeForm.FkPlantOvertime
                                txtplant.Text = cTrHRDOvertimeForm.PlantOvertime
                                txtTaskDetails.Text = cTrHRDOvertimeForm.TaskDetails

                                txtPlantoStartOvertime.Text = cTrHRDOvertimeForm.PlantStart.ToString("dd-MMM-yyyy")
                                txtPlantoEndOvertime.Text = cTrHRDOvertimeForm.PlantEnd.ToString("dd-MMM-yyyy")
                                DropDownList1.SelectedValue = cTrHRDOvertimeForm.TypeOvertimeValue
                                'txtRealizationStartingOvertime.Text = cTrHRDOvertimeForm.RealiStart.ToString("dd-MMM-yyyy")
                                'txtRealizationEndingOvertime.Text = cTrHRDOvertimeForm.RealiEnding.ToString("dd-MMM-yyyy")
                                'lblTotalPlanHourofOvertime.Text = cTrHRDOvertimeForm.TotalPlanHourofOvertime
                                'lblRealizationTotalOvertimeHour.Text = cTrHRDOvertimeForm.RealiTotal
                                tpStart.Hour = cTrHRDOvertimeForm.PlantStart.ToString("HH")
                                tpStart.Minute = cTrHRDOvertimeForm.PlantStart.ToString("mm")
                                tpEnd.Hour = cTrHRDOvertimeForm.PlantEnd.ToString("HH")
                                tpEnd.Minute = cTrHRDOvertimeForm.PlantEnd.ToString("mm")
                                'tpRealiStart.Hour = cTrHRDOvertimeForm.RealiStart.ToString("hh")
                                'tpRealiStart.Minute = cTrHRDOvertimeForm.RealiStart.ToString("mm")
                                'tpRealiEnd.Hour = cTrHRDOvertimeForm.RealiEnding.ToString("hh")
                                'tpRealiEnd.Minute = cTrHRDOvertimeForm.RealiEnding.ToString("mm")
                                'If cTrHRDOvertimeForm.PlantStart.ToString("tt") = "AM" Then
                                '    tpStart.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.AM
                                'Else
                                '    tpStart.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.PM
                                'End If
                                'If cTrHRDOvertimeForm.PlantEnd.ToString("tt") = "AM" Then
                                '    tpEnd.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.AM
                                'Else
                                '    tpEnd.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.PM
                                'End If

                                'If cTrHRDOvertimeForm.RealiStart.ToString("tt") = "AM" Then
                                '    tpRealiStart.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.AM
                                'Else
                                '    tpRealiStart.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.PM
                                'End If

                                'If cTrHRDOvertimeForm.RealiEnding.ToString("tt") = "AM" Then
                                '    tpRealiEnd.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.AM
                                'Else
                                '    tpRealiEnd.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.PM
                                'End If

                                'cbRequestForMe.Checked = cTrHRDOvertimeForm.bolRequestForMe
                                'cbRequestForOther.Checked = cTrHRDOvertimeForm.bolRequestForOthers

                                'If cbRequestForOther.Checked Then
                                '    trGridEmployee.Visible = True
                                '    Dim dsDataDetail As New DataSet
                                '    If cTrHRDOvertimeForm.RetrieveOvertimeDetail(dsDataDetail, strErrorMessage) Then

                                '        Dim dtEmployee As DataTable = dsDataDetail.Tables(0)
                                '        ViewState("EmployeeOvertime.dtEmployee") = dtEmployee
                                '        gvEmployee.DataSource = dtEmployee
                                '        gvEmployee.DataBind()

                                '        'ViewState("EmployeeOvertime.dtEmployeeCount") = gvEmployee.Rows.Count.ToString
                                '    Else
                                '        Throw New Exception(strErrorMessage)
                                '    End If
                            End If
                        End If

                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICByOvertime = Session("UserPK")
                            cAuditTrail.PICDateOvertime = Date.Now
                            cAuditTrail.PageOvertime = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionOvertime = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailOvertime(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If
                        'End If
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

    Protected Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Dim datPlantoStartOvertime As DateTime
        Dim datPlantoEndOvertime As DateTime
        'Dim datRealizationStartingOvertime As DateTime
        'Dim datRealizationEndingOvertime As DateTime
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtCode.Text) Then
                strErrorMessage += "Employee Code Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtCreatorDept.Text) Then
                strErrorMessage += "Department Must Be Selected. <br />"
            End If
            If String.IsNullOrEmpty(txtCreatorPosition.Text) Then
                strErrorMessage += "Position Must Be selected. <br />"
            End If
            If String.IsNullOrEmpty(txtplant.Text) Then
                strErrorMessage += "Plant Must Be Selected. <br />"
            End If
            If String.IsNullOrEmpty(txtTaskDetails.Text) Then
                strErrorMessage += "Task Detail Must Be Filled In. <br />"
            End If
            'If cbRequestForMe.Checked = False And cbRequestForOther.Checked = False Then
            '    strErrorMessage += "Please choose Request For.<br />"
            'End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If
            datPlantoStartOvertime = CDate(txtPlantoStartOvertime.Text)
            datPlantoEndOvertime = CDate(txtPlantoEndOvertime.Text)

            'datRealizationStartingOvertime = CDate(txtRealizationStartingOvertime.Text)
            'datRealizationEndingOvertime = CDate(txtRealizationEndingOvertime.Text)
            'If datPlantoStartOvertime > datPlantoEndOvertime Then
            '    strErrorMessage += "Start Overtime Plan Cannot be grater than End Overtime Plan.<br />"
            'End If

            'If datPlantoStartOvertime < DateTime.Now Then
            '    strErrorMessage += "Start Overtime Plan Cannot be less than now.<br />"
            'End If
            datPlantoStartOvertime = CDate(txtPlantoStartOvertime.Text & " " & tpStart.Hour & ":" & tpStart.Minute & ":00")
            datPlantoEndOvertime = CDate(txtPlantoEndOvertime.Text & " " & tpEnd.Hour & ":" & tpEnd.Minute & ":00")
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
                        If (datPlantoEndOvertime > CDate(txtPlantoStartOvertime.Text & " 08:30") And datPlantoStartOvertime < CDate(txtPlantoStartOvertime.Text & " 17:30")) Or (datPlantoEndOvertime > CDate(txtPlantoEndOvertime.Text & " 08:30") And datPlantoStartOvertime < CDate(txtPlantoEndOvertime.Text & " 17:30")) Then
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

            'Dim strCode As String
            Dim cTrHRDOvertimeForm As New clsHRD
            'If cTrHRDOvertimeForm.HRD_OvertimeForm_GetLastRunningNumber(strErrorMessage) Then
            '    strCode = cTrHRDOvertimeForm.ResultOvertime
            'Else
            '    Throw New Exception(strErrorMessage)
            'End If

            'strCode = Right("000" & cTrHRDOvertimeForm.ResultOvertime, 4)

            Dim cOvertime As New clsHRD
            cOvertime.PKOvertime = Session("HRDOvertimeEdit.Pk")
            'cVehicle.CodeOvertime = "ERPOV" & Right(Year(Date.Now).ToString("0000"), 2) & Month(Date.Now).ToString("00") & Day(Date.Now).ToString("00") & "-" & strCode
            cOvertime.CodeOvertime = txtNo.Text
            cOvertime.NikOvertime = txtCode.Text
            cOvertime.NameOvertime = txtCreatorName.Text
            cOvertime.DateOvertime = CDate(txtCreateDate.Text)
            cOvertime.FkPositionOvertime = hfPosition.Value
            cOvertime.FkDepartmentOvertime = hfDept.Value
            cOvertime.FkPlantOvertime = hfPlant.Value
            cOvertime.TaskDetails = txtTaskDetails.Text
            cOvertime.PlantStart = datPlantoStartOvertime
            cOvertime.PlantEnd = datPlantoEndOvertime
            cOvertime.TypeOvertimeValue = DropDownList1.SelectedValue
            cOvertime.TotalPlanHourofOvertime = DateDiff(DateInterval.Hour, datPlantoStartOvertime, datPlantoEndOvertime)
            'cVehicle.RealiStart = datRealizationStartingOvertime
            'cVehicle.RealiEnding = datRealizationEndingOvertime
            'cVehicle.RealiTotal = DateDiff(DateInterval.Hour, datRealizationStartingOvertime, datRealizationEndingOvertime)
            'cVehicle.bolRequestForMe = cbRequestForMe.Checked
            'cVehicle.bolRequestForOthers = cbRequestForOther.Checked
            'If cbRequestForOther.Checked = True Then
            '    cVehicle.dtDetailOvertime = ViewState("EmployeeOvertime.dtEmployee")
            '    'cVehicle.dtDetailOvertime = ViewState("EmployeeOvertime.dtEmployeeCount")
            'End If
            cOvertime.PICByOvertime = Session("UserPK")
            cOvertime.PICPositionOvertime = Session("PkPosition")
            cOvertime.PICDateOvertime = Date.Now
            ' If cVehicle.CheckEmployeeOvertimeExist(strErrorMessage) Then
            'If cVehicle.ResultOvertime = 0 Then
            If cOvertime.EditOvertimeForm(strErrorMessage) Then
                Dim cAuditTrail As New clsHRD
                cAuditTrail.TypeOvertime = "Edit"
                cAuditTrail.PICByOvertime = Session("UserPK")
                cAuditTrail.PICDateOvertime = Date.Now
                cAuditTrail.PageOvertime = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionOvertime = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtNo.Text
                If Not cAuditTrail.CreateActionTrailOvertime(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("HRDOvertime_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            'Else
            'Throw New Exception("The Requester has been doing overtime at the same time. Please check your request.")
            'End If
            ' Else
            'Throw New Exception(strErrorMessage)
            'End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class