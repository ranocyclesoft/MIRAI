Imports ClsMaxfoss
Imports System.Data
Imports System.IO


Public Class EmployeeReminder_Edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isEdit_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            btnBrowseEmployee.Attributes.Add("onclick", "javascript:return OpenPopupEmployeeNew('" & hfEmployee.ClientID & "','" & txtEmployee.ClientID & "')")
                            txtEmployee.Attributes.Add("readonly", "readonly")
                            btnBrowseDepartment.Attributes.Add("onclick", "javascript:return OpenPopupDepartment('" & hfDepartment.ClientID & "','" & txtDepatrment.ClientID & "')")
                            txtDepatrment.Attributes.Add("readonly", "readonly")

                            If String.IsNullOrEmpty(Session("EmployeeReminderEdit.Code")) Then
                                Response.Redirect("EmployeeReminder_View.aspx")
                            End If
                            Dim PkId As String = Session("EmployeeReminderEdit.Code")

                            Dim cEmployeeReminder As New ClsUtility
                            cEmployeeReminder.PkEmpReminder = PkId
                            If cEmployeeReminder.RetrieveEmployeeReminderbypk(strErrorMessage) Then
                                txtERCode.Text = cEmployeeReminder.EmpReminderCode
                                txtERDate.Text = cEmployeeReminder.EmpReminderDate.ToString("dd-MMM-yyyy")
                                txtReminderName.Text = cEmployeeReminder.EmpReminderName
                                txtDueDate.Text = cEmployeeReminder.EmpReminderDueDate.ToString("dd-MMM-yyyy")
                                txtReminderBefore.Text = cEmployeeReminder.ReminderBefore
                                hfEmployee.Value = cEmployeeReminder.FkEmployee
                                hfPlant.Value = cEmployeeReminder.FkPlant
                                hfDepartment.Value = cEmployeeReminder.FkDepartment
                                txtDepatrment.Text = cEmployeeReminder.DepartmentName
                                txtEmployee.Text = cEmployeeReminder.EmployeeName
                                txtPlant.Text = cEmployeeReminder.BranchEmp
                                txtDescription.Text = cEmployeeReminder.DescriptionEmpReminder.Replace("[newline]", Environment.NewLine)
                                'txtReminderDone.Text = cEmployeeReminder.ReminderDoneDetail



                                If hfDepartment.Value <> 0 Then
                                    rdbType.SelectedValue = "Department"
                                    employee.Visible = False
                                    Plant.Visible = False
                                    department.Visible = True
                                Else
                                    rdbType.SelectedValue = "Employee"
                                    employee.Visible = True
                                    Plant.Visible = True
                                    department.Visible = False
                                End If

                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsUtility
                            cAuditTrail.PICByEmpReminder = Session("UserPK")
                            cAuditTrail.PICDateEmpReminder = Date.Now
                            cAuditTrail.PageEmpReminder = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                            cAuditTrail.DescriptionER = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailEmpReminder(strErrorMessage) Then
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
        Response.Redirect("EmployeeReminder_View.aspx")
    End Sub

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtERCode.Text) Then
                strErrorMessage += "Employee Reminder Code Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cEmployeeReminder As New ClsUtility

            cEmployeeReminder.PkEmpReminder = Session("EmployeeReminderEdit.Code")

            cEmployeeReminder.EmpReminderCode = txtERCode.Text
            cEmployeeReminder.EmpReminderDate = txtERDate.Text
            cEmployeeReminder.EmpReminderName = txtReminderName.Text
            cEmployeeReminder.EmpReminderDueDate = txtDueDate.Text
            cEmployeeReminder.ReminderBefore = txtReminderBefore.Text

            If hfEmployee.Value = "" Or hfEmployee.Value = 0 Then
                cEmployeeReminder.FkDepartment = hfDepartment.Value
                cEmployeeReminder.FkEmployee = 0
                cEmployeeReminder.FkPlant = 0
            Else
                cEmployeeReminder.FkEmployee = hfEmployee.Value
                cEmployeeReminder.FkPlant = hfPlant.Value
                cEmployeeReminder.FkDepartment = 0
            End If

            cEmployeeReminder.DescriptionEmpReminder = txtDescription.Text


            cEmployeeReminder.PICByEmpReminder = Session("UserPK")
            cEmployeeReminder.PICDateEmpReminder = Date.Now



            If cEmployeeReminder.EditEmployeeReminder(strErrorMessage) Then
                Dim cAuditTrail As New ClsUtility
                cAuditTrail.TypeEmpReminder = "Edit"
                cAuditTrail.PICByEmpReminder = Session("UserPK")
                cAuditTrail.PICDateEmpReminder = Date.Now
                cAuditTrail.PageEmpReminder = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                cAuditTrail.DescriptionER = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cEmployeeReminder.EmpReminderCode
                If Not cAuditTrail.CreateActionTrailEmpReminder(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("EmployeeReminder_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtEmployee_TextChanged(sender As Object, e As EventArgs) Handles txtEmployee.TextChanged
        Dim cEmployee As New ClsUtility
        cEmployee.FkEmployee = hfEmployee.Value
        If cEmployee.RetrieveEmployeeByPK(strErrorMessage) Then
            hfPlant.Value = cEmployee.FkBranchEmp
            txtPlant.Text = cEmployee.BranchEmp
        End If
    End Sub
End Class