Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Partial Public Class HRDLeaveRequest_Add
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
                            'btnBrowseName.Attributes.Add("onclick", "javascript:return OpenPopupEmployeeNew('" & hfName.ClientID & "','" & txtnikLeave.ClientID & "','" & txtNameEmployee.ClientID & "')")
                            'txtnikLeave.Attributes.Add("readonly", "readonly")
                            'txtNameEmployee.Attributes.Add("readonly", "readonly")

                            'BtnBrowseDepartment.Attributes.Add("onclick", "javascript:return OpenPopupDepartment('" & hfdepartment.ClientID & "','" & txtDepartment.ClientID & "')")
                            'txtDepartment.Attributes.Add("readonly", "readonly")

                            txtStartDate.Attributes.Add("readonly", "readonly")
                            txtEnddate.Attributes.Add("readonly", "readonly")

                            ' retrieve employee name 

                            txtdateleave.Text = Date.Now.ToString("dd-MMM-yyyy")
                            txtnikLeave.Text = Session("EmpCode")
                            txtNameEmployee.Text = Session("EmpName")
                            hfName.Value = Session("FkEmp")
                            hfdepartment.Value = Session("PkDepartment")
                            txtDepartment.Text = Session("Department")

                            Dim bolIsUpOneYearEmployee As Boolean = IsUpOneYearEmployee(Session("Username"))
                            If bolIsUpOneYearEmployee = True Then
                                'txtnikleave.Enabled = True
                                ''btnBrowseName.Enabled = True
                                'txtNameEmployee.Enabled = True
                                'BtnBrowseDepartment.Enabled = True
                                'txtDepartment.Enabled = True
                                'ddlLeaveType.Enabled = True
                                'ddlSpecialLeaveType.Enabled = True
                                'txtStartDate.Enabled = True
                                'txtEnddate.Enabled = True
                                'txtreason.Enabled = True
                                'txtMobilePhone.Enabled = True
                                'txtReplacementDuringLeave.Enabled = True
                                'btnSave.Enabled = True
                            Else
                                txtnikleave.Enabled = False
                                'btnBrowseName.Enabled = False
                                txtNameEmployee.Enabled = False
                                'BtnBrowseDepartment.Enabled = False
                                txtDepartment.Enabled = False
                                ddlLeaveType.Enabled = False
                                ddlSpecialLeaveType.Enabled = False
                                txtStartDate.Enabled = False
                                txtEnddate.Enabled = False
                                txtreason.Enabled = False
                                txtMobilePhone.Enabled = False
                                txtReplacementDuringLeave.Enabled = False
                                btnSave.Enabled = False
                            End If

                            GetAnnualLeaveRemaining(Session("EmpCode"))

                            'hfName.Value = 1

                            'upUtility.Visible = False

                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICByLeaveRequest = Session("UserPK")
                            cAuditTrail.PICDateLeaveRequest = Date.Now
                            cAuditTrail.PageLeaveRequest = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionLeaveRequest = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailLeaveRequest(strErrorMessage) Then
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("HRDLeaveRequest_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim datPlus14Day As DateTime = DateTime.Now.AddDays(14)
        Try
            Dim cCounter As New ClsCounter
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtnikLeave.Text) Then
                strErrorMessage += "Employee Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtDepartment.Text) Then
                strErrorMessage += "Department Must Be Selected.<br />"
            End If
            'If bolIsUpOneYearEmployee = True Then
            If String.IsNullOrEmpty(txtStartDate.Text) Then
                strErrorMessage += "Start Date Leave Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtEnddate.Text) Then
                strErrorMessage += "End Date Leave Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtreason.Text) Then
                strErrorMessage += "Leave Reason Must Be Filled In.<br />"
            End If
            'If String.IsNullOrEmpty(txtReplacementDuringLeave.Text) Then
            '    strErrorMessage += "Replacement During Leave Must Be Filled In.<br />"
            'End If
            If ddlLeaveType.SelectedValue = 5 Then
                If String.IsNullOrEmpty(txtdatechange.Text) Then
                    strErrorMessage += "Please fill Change Date.<br />"
                Else
                    String.IsNullOrEmpty(txtreplacedate.Text)
                    strErrorMessage += "Please fill Replace Date.<br />"
                End If

                If ddlLeaveType.SelectedValue = 0 Or ddlLeaveType.SelectedValue = 1 Or ddlLeaveType.SelectedValue = 2 Or ddlLeaveType.SelectedValue = 3 Or ddlLeaveType.SelectedValue = 4 Then
                    If String.IsNullOrEmpty(txtStartDate.Text) Then
                        strErrorMessage += "Please fill Leave Start Date.<br />"
                    Else
                        If CDate(txtStartDate.Text) < DateTime.Now Then
                            strErrorMessage += "Leave Start Date Cannot be less than now.<br />"
                        End If
                    End If

                    If String.IsNullOrEmpty(txtEnddate.Text) Then
                        strErrorMessage += "Please fill Leave End Date.<br />"
                    Else
                        If CDate(txtStartDate.Text) > CDate(txtEnddate.Text) Then
                            strErrorMessage += "Leave Start Date Cannot be grater than End Date.<br />"
                        End If
                    End If

                    If ddlSpecialLeaveType.SelectedValue = 0 Or ddlSpecialLeaveType.SelectedValue = 1 Or ddlSpecialLeaveType.SelectedValue = 2 Then
                        If String.IsNullOrEmpty(txtStartDate.Text) Then
                            strErrorMessage += "Please fill Leave Start Date.<br />"
                        Else
                            If CDate(txtStartDate.Text) < DateTime.Now Then
                                strErrorMessage += "Leave Start Date Cannot be less than now.<br />"
                            End If
                        End If
                    Else
                        If String.IsNullOrEmpty(txtStartDate.Text) Then
                            strErrorMessage += "Please fill Leave Start Date.<br />"
                        End If
                    End If
                End If
            End If
            'Else
            '    strErrorMessage += "You dont have reached 1 year of work to apply this leave request.<br />"
            'End If

            If CInt(txtAnnualLeaveRemaining.Text) > 0 Then
                If Not String.IsNullOrEmpty(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Dim strCode As String
                cCounter.ModuleCounter = "HRD Utility"
                cCounter.FkPlant = "0"

                If cCounter.RunningNumber(strErrorMessage) Then
                    strCode = cCounter.Result
                Else
                    Throw New Exception(strErrorMessage)
                End If

                Dim cTrHRDLeaveRequestForm As New clsHRD
                cTrHRDLeaveRequestForm.CodeLeaveRequest = strCode
                cTrHRDLeaveRequestForm.DateLeaveRequest = txtdateleave.Text
                cTrHRDLeaveRequestForm.CodeEmployeeLeaveRequest = txtnikLeave.Text
                cTrHRDLeaveRequestForm.FKNameLeaveRequest = hfName.Value
                cTrHRDLeaveRequestForm.FKDepartmentLeaveRequest = hfdepartment.Value
                cTrHRDLeaveRequestForm.AnnualLeaveRemaining = CDec(txtAnnualLeaveRemaining.Text)
                cTrHRDLeaveRequestForm.LeaveType = ddlLeaveType.SelectedValue
                cTrHRDLeaveRequestForm.SpecialLeaveType = ddlSpecialLeaveType.SelectedValue
                cTrHRDLeaveRequestForm.PICByLeaveRequest = Session("UserPK")
                cTrHRDLeaveRequestForm.PICPositionLeaveRequest = Session("PkPosition")
                'cTrHRDLeaveRequestForm.PICDateLeaveRequest = Date.Now
                If ddlSpecialLeaveType.SelectedValue = 5 Then
                    cTrHRDLeaveRequestForm.DateChange = txtdatechange.Text
                    cTrHRDLeaveRequestForm.DateReplace = txtreplacedate.Text
                Else
                    cTrHRDLeaveRequestForm.LeaveStartDate = txtStartDate.Text
                    If ddlLeaveType.SelectedValue = 0 Then
                        cTrHRDLeaveRequestForm.LeaveEndDate = txtEnddate.Text
                    Else
                        If ddlSpecialLeaveType.SelectedValue = 0 Then
                            cTrHRDLeaveRequestForm.LeaveEndDate = CDate(txtStartDate.Text).AddDays(2)
                        ElseIf ddlSpecialLeaveType.SelectedValue = 1 Then
                            cTrHRDLeaveRequestForm.LeaveEndDate = CDate(txtStartDate.Text).AddDays(1)
                        ElseIf ddlSpecialLeaveType.SelectedValue = 2 Then
                            cTrHRDLeaveRequestForm.LeaveEndDate = CDate(txtStartDate.Text).AddDays(1)
                        ElseIf ddlSpecialLeaveType.SelectedValue = 3 Then
                            cTrHRDLeaveRequestForm.LeaveEndDate = CDate(txtStartDate.Text).AddDays(1)
                        ElseIf ddlSpecialLeaveType.SelectedValue = 4 Then
                            cTrHRDLeaveRequestForm.LeaveEndDate = CDate(txtStartDate.Text).AddDays(1)
                            'ElseIf ddlSpecialLeaveType.SelectedValue = 5 Then
                            '    cTrHRDLeaveRequestForm.LeaveEndDate = CDate(txtStartDate.Text).AddDays(3)
                            'ElseIf ddlSpecialLeaveType.SelectedValue = 6 Then
                            '    cTrHRDLeaveRequestForm.LeaveEndDate = CDate(txtStartDate.Text).AddDays(1)
                        End If
                    End If
                    cTrHRDLeaveRequestForm.LeaveTaken = DateDiff(DateInterval.Day, cTrHRDLeaveRequestForm.LeaveStartDate, cTrHRDLeaveRequestForm.LeaveEndDate) + 1
                    If ChxHalfDay.Checked Then
                        cTrHRDLeaveRequestForm.LeaveTaken -= 0.5
                    End If
                    cTrHRDLeaveRequestForm.isHalfDay = ChxHalfDay.Checked
                    cTrHRDLeaveRequestForm.LeaveReason = txtreason.Text
                    cTrHRDLeaveRequestForm.PhoneLeaveRequest = txtMobilePhone.Text
                    cTrHRDLeaveRequestForm.ReplacementDuringLeave = txtReplacementDuringLeave.Text

                End If
                If ddlSpecialLeaveType.SelectedValue = 5 Then
                    txtStartDate.Text = ""
                    txtEnddate.Text = ""
                Else
                    If cTrHRDLeaveRequestForm.CheckEmployeeLeaveRequestExist(strErrorMessage) Then
                    Else
                        Throw New Exception("Leave Request Date Already Taken.")
                    End If
                End If
                'If cTrHRDLeaveRequestForm.ResultLeaveRequest = 0 Then
                If ddlSpecialLeaveType.SelectedValue = 5 Then
                    cTrHRDLeaveRequestForm.Createutility(strErrorMessage)

                    Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                    Dim con2 As New SqlConnection(constr2)
                    Dim cmd2 As New SqlCommand
                    con2.Open()
                    cmd2.CommandType = CommandType.Text
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'HRD utility' and Fk_Plant = 0 "
                    cmd2.Connection = con2
                    cmd2.ExecuteNonQuery()

                    con2.Close()

                Else
                    cTrHRDLeaveRequestForm.CreateLeaveRequest(strErrorMessage)

                    Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                    Dim con2 As New SqlConnection(constr2)
                    Dim cmd2 As New SqlCommand
                    con2.Open()
                    cmd2.CommandType = CommandType.Text
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'HRD utility' and Fk_Plant = 0 "
                    cmd2.Connection = con2
                    cmd2.ExecuteNonQuery()

                    con2.Close()

                End If




                Dim cAuditTrail As New clsHRD
                    cAuditTrail.TypeLeaveRequest = "Create New"
                    cAuditTrail.PICByLeaveRequest = Session("UserPK")
                    cAuditTrail.PICDateLeaveRequest = Date.Now
                    cAuditTrail.PageLeaveRequest = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                    cAuditTrail.DescriptionLeaveRequest = "Create New Page" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtNo.Text
                    If Not cAuditTrail.CreateActionTrailLeaveRequest(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If

                    Response.Redirect("HRDLeaveRequest_View.aspx")
                    '    Else
                    '    Throw New Exception(strErrorMessage)
                    'End If

                    Else
                Throw New Exception("No Annual Leave Remaining")
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub ddlLeaveType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlLeaveType.SelectedIndexChanged
        If ddlLeaveType.SelectedValue = 1 Then
            TrSpecialLeaveType.Visible = True
            trLeaveEndDate.Visible = False
            ChxHalfDay.Visible = False
            ChxHalfDay.Checked = False
        Else
            TrSpecialLeaveType.Visible = False
            trLeaveEndDate.Visible = True
            ChxHalfDay.Visible = True
        End If
    End Sub
    Private Sub GetAnnualLeaveRemaining(ByVal strUserName As String)

        Try
            Dim conGetPos As New SqlConnection(ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString)
            Dim cmdGetPos As New SqlCommand

            cmdGetPos.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = strUserName
            cmdGetPos.CommandType = CommandType.Text
            cmdGetPos.CommandText = "exec GetAnnualLeaveRemainingEmployee @Username"
            cmdGetPos.Connection = conGetPos
            Dim sdaGetPos As New SqlDataAdapter(cmdGetPos)
            Dim dtGetPos As New DataTable()
            sdaGetPos.Fill(dtGetPos)
            txtAnnualLeaveRemaining.Text = dtGetPos.Rows(0)("AnnualLeaveRemaining").ToString()
            conGetPos.Close()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub
    Public Function IsUpOneYearEmployee(ByVal strUserName As String) As Boolean
        Dim SqlConn As New SqlConnection(ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Dim Result As Integer = 0

        SqlConn.Open()
        SqlCmd.Parameters.Add("@Username", SqlDbType.VarChar, 20).Value = strUserName
        SqlCmd.CommandType = CommandType.Text
        SqlCmd.CommandText = "HRD_IsUpOneYearEmployee @Username"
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

    Protected Sub ddlSpecialLeaveType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlSpecialLeaveType.SelectedIndexChanged
        If ddlSpecialLeaveType.SelectedValue = 5 Then
            'upDetailLeaveRequest.Visible = False
            trLeaveEndDate.Visible = False
            trStarttime.Visible = False
            ChxHalfDay.Visible = False
            ChxHalfDay.Checked = False
            trReason.Visible = False
            trPhone.Visible = False
            trReplace.Visible = False
            FlUtility.Visible = True
            tr2.Visible = True
            tr3.Visible = True
            trAnnual.Visible = False
        Else
            trLeaveEndDate.Visible = True
            trStarttime.Visible = True
            ChxHalfDay.Visible = False
            ChxHalfDay.Checked = False
            txtreason.Visible = True
            txtMobilePhone.Visible = True
            txtReplacementDuringLeave.Visible = True
            FlUtility.Visible = False
            tr2.Visible = False
            tr3.Visible = False
            trAnnual.Visible = True
        End If
    End Sub
End Class