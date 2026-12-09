Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Partial Public Class HRDLeaveRequest_Edit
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

                            GetAnnualLeaveRemaining(Session("EmpCode"))
                            If String.IsNullOrEmpty(Session("HRDLeaveRequest_Edit.Pk")) Then
                                Response.Redirect("HRDLeaveRequest_View.aspx")
                            End If

                            'btnBrowseName.Attributes.Add("onclick", "javascript:return OpenPopupEmployeeNew('" & hfName.ClientID & "','" & txtCodeEmployee.ClientID & "','" & txtname.ClientID & "')")
                            'txtCodeEmployee.Attributes.Add("readonly", "readonly")
                            'txtname.Attributes.Add("readonly", "readonly")

                            'BtnBrowseDepartment.Attributes.Add("onclick", "javascript:return OpenPopupDepartment('" & hfdepartment.ClientID & "','" & txtdepartment.ClientID & "')")
                            'txtdepartment.Attributes.Add("readonly", "readonly")

                            txtStartDate.Attributes.Add("readonly", "readonly")
                            txtEnddate.Attributes.Add("readonly", "readonly")

                            Dim PkId As String = Session("HRDLeaveRequest_Edit.Pk")
                            Dim cDriver As New clsHRD
                            cDriver.PKLeaveRequest = PkId
                            If cDriver.RetrieveLeaveRequests(dsData, strErrorMessage) Then
                                txtNo.Text = cDriver.CodeLeaveRequest
                                txtdateleave.Text = cDriver.DateLeaveRequest.ToString("dd-MMM-yyyy")
                                txtnikleave.Text = cDriver.CodeEmployeeLeaveRequest
                                hfName.Value = cDriver.FKNameLeaveRequest
                                txtNameEmployee.Text = cDriver.NameEmployeeLeaveRequest
                                hfdepartment.Value = cDriver.FKDepartmentLeaveRequest
                                txtdepartment.Text = cDriver.DepartmentLeaveRequest
                                txtAnnualLeaveRemaining.Text = CDec(cDriver.AnnualLeaveRemaining).ToString("N1")
                                ddlLeaveType.SelectedValue = cDriver.LeaveType
                                If ddlLeaveType.SelectedValue = 1 Then
                                    TrSpecialLeaveType.Visible = True
                                    trLeaveEndDate.Visible = False
                                Else
                                    TrSpecialLeaveType.Visible = False
                                    trLeaveEndDate.Visible = True
                                End If
                                If cDriver.isHalfDay Then
                                    ChxHalfDay.Checked = True
                                Else
                                    ChxHalfDay.Checked = False
                                End If
                                ddlSpecialLeaveType.SelectedValue = cDriver.SpecialLeaveType
                                txtStartDate.Text = cDriver.LeaveStartDate.ToString("dd-MMM-yyyy")
                                txtEnddate.Text = cDriver.LeaveEndDate.ToString("dd-MMM-yyyy")
                                txtreason.Text = cDriver.LeaveReason
                                txtMobilePhone.Text = cDriver.MobilePhone
                                txtReplacementDuringLeave.Text = cDriver.ReplacementDuringLeave
                                txtdatechange.Text = cDriver.DateChange
                                txtreplacedate.Text = cDriver.DateReplace
                                If ddlSpecialLeaveType.SelectedValue = 5 Then
                                    'upDetailLeaveRequest.Visible = False
                                    trLeaveEndDate.Visible = False
                                    trStarttime.Visible = False
                                    'ChxHalfDay.Visible = False
                                    'ChxHalfDay.Checked = False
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
                                    'ChxHalfDay.Visible = False
                                    'ChxHalfDay.Checked = False
                                    txtreason.Visible = True
                                    txtMobilePhone.Visible = True
                                    txtReplacementDuringLeave.Visible = True
                                    FlUtility.Visible = False
                                    tr2.Visible = False
                                    tr3.Visible = False
                                    trAnnual.Visible = True
                                End If
                            Else
                                Throw New Exception(strErrorMessage)
                            End If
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

    Protected Sub btnEdit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnEdit.Click
        Dim datPlus14Day As DateTime = DateTime.Now.AddDays(14)
        Dim bolIsUpOneYearEmployee As Boolean = IsUpOneYearEmployee(Session("Username"))
        Try
            strErrorMessage = ""
            If bolIsUpOneYearEmployee = True Then
                If ddlLeaveType.SelectedValue = 0 Then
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
                Else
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
            Else
                strErrorMessage += "You dont have reached 1 year of work to apply this leave request.<br />"
            End If
            If CInt(txtAnnualLeaveRemaining.Text) > 0 Then
                If Not String.IsNullOrEmpty(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                'Dim strCode As String
                Dim cTrHRDLeaveRequestForm As New clsHRD
                'If cTrHRDLeaveRequestForm.HRD_LeaveRequestForm_GetLastRunningNumber(strErrorMessage) Then
                '    strCode = cTrHRDLeaveRequestForm.Result
                'Else
                '    Throw New Exception(strErrorMessage)
                'End If

                'strCode = Right("000" & cTrHRDLeaveRequestForm.Result, 4)

                '---------- HEADER ----------'
                cTrHRDLeaveRequestForm.PKLeaveRequest = Session("HRDLeaveRequest_Edit.Pk")
                cTrHRDLeaveRequestForm.CodeLeaveRequest = txtNo.Text
                cTrHRDLeaveRequestForm.DateLeaveRequest = txtdateleave.Text
                cTrHRDLeaveRequestForm.CodeEmployeeLeaveRequest = txtnikleave.Text
                cTrHRDLeaveRequestForm.FKNameLeaveRequest = hfName.Value
                cTrHRDLeaveRequestForm.FKDepartmentLeaveRequest = hfdepartment.Value
                cTrHRDLeaveRequestForm.AnnualLeaveRemaining = CDec(txtAnnualLeaveRemaining.Text)
                cTrHRDLeaveRequestForm.LeaveType = ddlLeaveType.SelectedValue
                cTrHRDLeaveRequestForm.SpecialLeaveType = ddlSpecialLeaveType.SelectedValue
                cTrHRDLeaveRequestForm.PICByLeaveRequest = Session("UserPK")
                cTrHRDLeaveRequestForm.PICPositionLeaveRequest = Session("PkPosition")
                cTrHRDLeaveRequestForm.PICDateLeaveRequest = Date.Now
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
                    cTrHRDLeaveRequestForm.Editutility(strErrorMessage)
                Else
                    cTrHRDLeaveRequestForm.EditLeaveRequest(strErrorMessage)
                End If

                Dim cAuditTrail As New clsHRD
                cAuditTrail.TypeLeaveRequest = "Edit"
                cAuditTrail.PICByLeaveRequest = Session("UserPK")
                cAuditTrail.PICDateLeaveRequest = Date.Now
                cAuditTrail.PageLeaveRequest = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionLeaveRequest = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtNo.Text
                If Not cAuditTrail.CreateActionTrailLeaveRequest(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                    Response.Redirect("HRDLeaveRequest_View.aspx")
                'Else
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
            cmdGetPos.CommandText = "GetAnnualLeaveRemaining @Username"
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

    'Protected Sub btnBrowseName_Click(sender As Object, e As EventArgs) Handles btnBrowseName.Click
    '    Call GetAnnualLeaveRemaining(Session("EmpName"))
    'End Sub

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