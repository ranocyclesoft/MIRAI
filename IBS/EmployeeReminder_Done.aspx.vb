Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class EmployeeReminder_Done
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("EmployeeReminder.Done")) Then
                                Response.Redirect("EmployeeReminder_List.aspx")
                            End If
                            Dim PkId As String = Session("EmployeeReminder.Done")

                            Dim cEmployeeReminder As New ClsUtility
                            cEmployeeReminder.PkEmpReminder = PkId
                            If cEmployeeReminder.RetrieveEmployeeReminderbypk(strErrorMessage) Then
                                txtERCode.Text = cEmployeeReminder.EmpReminderCode
                                txtERDate.Text = cEmployeeReminder.EmpReminderDate.ToString("dd-MMM-yyyy")
                                txtERName.Text = cEmployeeReminder.EmpReminderName
                                txtERDueDate.Text = cEmployeeReminder.EmpReminderDueDate.ToString("dd-MMM-yyyy")
                                txtReminderBefore.Text = cEmployeeReminder.ReminderBefore
                                txtReminderTo.Text = cEmployeeReminder.EmployeeName
                                txtPlant.Text = cEmployeeReminder.BranchEmp
                                txtDescription.Text = cEmployeeReminder.DescriptionEmpReminder.Replace("[newline]", Environment.NewLine)
                                cbDone.Checked = cEmployeeReminder.ReminderDone
                                txtDepartment.Text = cEmployeeReminder.DepartmentName

                                If txtDepartment.Text <> "" Then
                                    rdbtype.Text = "Department"
                                    Employee.Visible = False
                                    Plant.Visible = False
                                    Department.Visible = True
                                Else
                                    rdbtype.Text = "Employee"
                                    Employee.Visible = True
                                    Plant.Visible = True
                                    Department.Visible = False
                                End If

                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsUtility
                            cAuditTrail.PICByEmpReminder = Session("UserPK")
                            cAuditTrail.PICDateEmpReminder = Date.Now
                            cAuditTrail.PageEmpReminder = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Done.aspx"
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
        Response.Redirect("EmployeeReminder_List.aspx")
    End Sub

    Protected Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If cbDone.Checked = False Then
                strErrorMessage += "Reminder Done Must Be Checked.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cEmployeeReminder As New ClsUtility
            cEmployeeReminder.PkEmpReminder = Session("EmployeeReminder.Done")
            cEmployeeReminder.ReminderDone = cbDone.Checked

            cEmployeeReminder.PICByEmpReminder = Session("UserPK")
            cEmployeeReminder.PICDateEmpReminder = Date.Now


            If cEmployeeReminder.EditEmployeeReminderDone(strErrorMessage) Then 'And cEmployeeReminder.CreatePaymentVoucherDetail(strErrorMessage) Then
                Dim cAuditTrail As New ClsUtility
                cAuditTrail.TypeEmpReminder = "Done"
                cAuditTrail.PICByEmpReminder = Session("UserPK")
                cAuditTrail.PICDateEmpReminder = Date.Now
                cAuditTrail.PageEmpReminder = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Done.aspx"
                cAuditTrail.DescriptionER = "Done Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cEmployeeReminder.EmpReminderCode
                If Not cAuditTrail.CreateActionTrailEmpReminder(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("EmployeeReminder_List.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

End Class