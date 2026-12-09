Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class NCRReminder_Done
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            'If Not Session("Menu") Is Nothing Then
            'Dim dsData As DataSet

            'For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
            '    If Not Row.Item("isView_GroupAccess") Then
            '        Response.Redirect("home.aspx")
            '    Else
            If Not Page.IsPostBack Then



                If String.IsNullOrEmpty(Session("NCRReminder.PK").ToString) Then
                    Response.Redirect("NCR_Reminder.aspx")
                End If
                Dim PkId As String = Session("NCRReminder.PK")

                Dim cNCR As New ClsIncompatibility
                cNCR.PkIncom = PkId
                If cNCR.RetrieveIncoms(strErrorMessage) Then
                    txtCode.Text = cNCR.CodeIncom
                    txtDate.Text = cNCR.DateIncom.ToString("dd-MMM-yyyy")
                    'hfDepartment.Value = cDriver.DepartmentIncom
                    txtfrom.Text = cNCR.DepartmentIncompa
                    'hfDepartment.Value = cDriver.DepartmentToIncom
                    txtto.Text = cNCR.DepartmentToIncompa
                    txtdesc.Text = cNCR.DescCon
                    txtRootCause.Text = cNCR.RootIncom
                    txtdateroot.Text = cNCR.DateRoot
                    txtCorective.Text = cNCR.CorectiveIncom
                    txtdateaction.Text = cNCR.DateAction
                    cbDone.Checked = cNCR.Status

                    txtdateroot.Text = Date.Now.ToString("dd-MMM-yyyy")
                    txtdateaction.Text = Date.Now.ToString("dd-MMM-yyyy")


                Else
                    Throw New Exception(strErrorMessage)
                End If

                Dim cAuditTrail As New ClsIncompatibility
                cAuditTrail.PICByIncom = Session("UserPK")
                cAuditTrail.PICDateIncom = Date.Now
                cAuditTrail.PageIncom = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Done.aspx"
                cAuditTrail.DescriptionIncom = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                If Not cAuditTrail.CreateAccessTrailIncom(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
            End If
            '        End If
            '    Next
            'Else
            '    Response.Redirect("default.aspx")
            'End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("NCR_Reminder.aspx")
    End Sub

    Protected Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            'If cbDone.Checked = False Then
            '    strErrorMessage += "Reminder Done Must Be Checked.<br />"
            'End If
            If String.IsNullOrEmpty(txtCorective.Text) Then
                strErrorMessage += "Corective Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cNCRReminder As New ClsIncompatibility
            cNCRReminder.PkIncom = Session("NCRReminder.Pk")
            cNCRReminder.Status = cbDone.Checked
            cNCRReminder.RootIncom = txtRootCause.Text
            cNCRReminder.CorectiveIncom = txtCorective.Text

            If txtRootCause.Text = "" Then
                cNCRReminder.DateRoot = "1900-01-01"
            Else
                cNCRReminder.DateRoot = txtdateroot.Text
            End If

            If txtCorective.Text = "" Then
                cNCRReminder.DateAction = "1900-01-01"
            Else
                cNCRReminder.DateAction = txtdateaction.Text
            End If

            cNCRReminder.PICByIncom = Session("UserPK")
            cNCRReminder.PICDateIncom = Date.Now

            If cNCRReminder.DoneIncom(strErrorMessage) Then 'And cEmployeeReminder.CreatePaymentVoucherDetail(strErrorMessage) Then
                Dim cAuditTrail As New ClsIncompatibility
                cAuditTrail.TypeIncom = "Done"
                cAuditTrail.PICByIncom = Session("UserPK")
                cAuditTrail.PICDateIncom = Date.Now
                cAuditTrail.PageIncom = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Done.aspx"
                cAuditTrail.DescriptionIncom = "Done Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCode.Text
                If Not cAuditTrail.CreateActionTrailIncom(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("NCR_Reminder.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

End Class