Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient


Public Class EmployeeReminder_Add
    Inherits System.Web.UI.Page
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
                            btnBrowseEmployee.Attributes.Add("onclick", "javascript:return OpenPopupEmployeeNew('" & hfEmployee.ClientID & "','" & txtEmployee.ClientID & "')")
                            txtEmployee.Attributes.Add("readonly", "readonly")
                            btnBrowseDepartment.Attributes.Add("onclick", "javascript:return OpenPopupDepartment('" & hfDepartment.ClientID & "','" & txtDepatrment.ClientID & "')")
                            txtDepatrment.Attributes.Add("readonly", "readonly")


                            Dim cAuditTrail As New ClsUtility
                            cAuditTrail.PICByEmpReminder = Session("UserPK")
                            cAuditTrail.PICDateEmpReminder = Date.Now
                            cAuditTrail.PageEmpReminder = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                            cAuditTrail.DescriptionER = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailEmpReminder(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If


                            txtERDate.Text = Date.Now.ToString("dd-MMM-yyyy")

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

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try

            Dim cCounter As New ClsCounter

            strErrorMessage = ""
            If String.IsNullOrEmpty(txtERCode.Text) Then
                strErrorMessage += "Employee Reminder Code Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim strCode As String
            'cCounter.ModuleCounter = "Employee Reminder"
            'cCounter.FkPlant = "0"

            If Session("Plant") = "Bitung" Then
                cCounter.ModuleCounter = "Employee Reminder"
                cCounter.FkPlant = "1"
            End If
            If Session("Plant") = "Karawang" Then
                cCounter.ModuleCounter = "Employee Reminder"
                cCounter.FkPlant = "2"
            End If

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim cEmployeeReminder As New ClsUtility
            cEmployeeReminder.EmpReminderCode = strCode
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



            If cEmployeeReminder.CreateEmployeeReminder(strErrorMessage) Then

                Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim con2 As New SqlConnection(constr2)
                Dim cmd2 As New SqlCommand
                con2.Open()
                cmd2.CommandType = CommandType.Text

                If Session("Plant") = "Bitung" Then
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Employee Reminder' and Fk_Plant = 1 "
                ElseIf Session("Plant") = "Karawang" Then
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Employee Reminder' and Fk_Plant = 2 "
                End If
                cmd2.Connection = con2
                cmd2.ExecuteNonQuery()

                con2.Close()

                Dim cAuditTrail As New ClsUtility
                cAuditTrail.TypeEmpReminder = "Create New"
                cAuditTrail.PICByEmpReminder = Session("UserPK")
                cAuditTrail.PICDateEmpReminder = Date.Now
                cAuditTrail.PageEmpReminder = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                cAuditTrail.DescriptionER = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cEmployeeReminder.EmpReminderCode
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

    'Protected Sub txtDepartment_TextChanged(sender As Object, e As EventArgs) Handles txtDepatrment.TextChanged
    '    Dim cDepartment As New ClsUtility
    '    cDepartment.FkEmployee = hfDepartment.Value
    '    If cDepartment.RetrieveDepartmentByPK(strErrorMessage) Then
    '        hfPlant.Value = cDepartment.FkBranchEmp
    '        txtPlant.Text = cDepartment.BranchEmp
    '    End If
    'End Sub

    Protected Sub rdbType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rdbType.SelectedIndexChanged
        If rdbType.SelectedValue = "Employee" Then
            employee.Visible = True
            department.Visible = False
            Plant.Visible = True
            hfDepartment.Value = 0
        Else
            employee.Visible = False
            department.Visible = True
            Plant.Visible = False
            hfEmployee.Value = 0
            hfPlant.Value = 0
        End If
    End Sub
End Class