Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Partial Class LoginPolicy_View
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
                            Dim cLogin As New ClsSecurity
                            If cLogin.RetrieveLogin(strErrorMessage) Then
                                txtExpired.Text = cLogin.PasswordExpired
                                txtLock.Text = cLogin.LockDays
                                txtFailed.Text = cLogin.LockInvalid
                                txtMinimum.Text = cLogin.MinimumPassword
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsSecurity
                            cAuditTrail.PICBy = Session("UserPK")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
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

    Protected Sub btnChange_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnChange.Click
        'Response.Redirect("LoginPolicy_Edit.aspx")
        txtExpired.Enabled = True
        txtFailed.Enabled = True
        txtLock.Enabled = True
        txtMinimum.Enabled = True
        'txtExpired.Text = ""
        'txtFailed.Text = ""
        'txtLock.Text = ""
        'txtMinimum.Text = ""
        btnChange.Visible = False
        btnUpdate.Visible = True
        btnBack.Visible = True
    End Sub

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtExpired.Text) Then
                strErrorMessage += "Password Expired Period (x) Must Be Filled In.<br />"
            Else
                If Not IsNumeric(txtExpired.Text) Then
                    strErrorMessage += "Password Expired Period (x) Must Be Numeric Only.<br />"
                Else
                    If CType(txtExpired.Text, Integer) <= 0 Then
                        strErrorMessage += "Password Expired Period (x) Must Be Greater Than 1.<br />"
                    End If
                End If
            End If

            If String.IsNullOrEmpty(txtLock.Text) Then
                strErrorMessage += "User Lock After (x) Days Must Be Filled In.<br />"
            Else
                If Not IsNumeric(txtLock.Text) Then
                    strErrorMessage += "User Lock After (x) Days Must Be Numeric Only.<br />"
                Else
                    If CType(txtLock.Text, Integer) <= 0 Then
                        strErrorMessage += "User Lock After (x) Days Must Be Greater Than 1.<br />"
                    End If
                End If
            End If

            If String.IsNullOrEmpty(txtFailed.Text) Then
                strErrorMessage += "User Lock After (x) Attempts Must Be Filled In.<br />"
            Else
                If Not IsNumeric(txtFailed.Text) Then
                    strErrorMessage += "User Lock After (x) Attempts Must Be Numeric Only.<br />"
                Else
                    If CType(txtFailed.Text, Integer) <= 0 Then
                        strErrorMessage += "User Lock After (x) Attempts Must Be Greater Than 1.<br />"
                    End If
                End If
            End If

            If String.IsNullOrEmpty(txtMinimum.Text) Then
                strErrorMessage += "Password Minimum Length Must Be Filled In.<br />"
            Else
                If Not IsNumeric(txtMinimum.Text) Then
                    strErrorMessage += "Password Minimum Length Must Be Numeric Only.<br />"
                Else
                    If CType(txtMinimum.Text, Integer) <= 0 Then
                        strErrorMessage += "Password Minimum Length Must Be Greater Than 1.<br />"
                    End If
                End If
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cLogin As New ClsSecurity
            cLogin.PasswordExpired = txtExpired.Text
            cLogin.LockDays = txtLock.Text
            cLogin.LockInvalid = txtFailed.Text
            cLogin.MinimumPassword = txtMinimum.Text
            If cLogin.EditLogin(strErrorMessage) Then
                '    Dim cAuditTrail As New GlobalParam
                '    cAuditTrail.Type = "Edit"
                '    cAuditTrail.PICBy = Session("Username")
                '    cAuditTrail.PICDate = Date.Now
                '    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                '    cAuditTrail.Description = "Editing Password-Expired:" & txtExpired.Text & " , Lock Days:" & txtLock.Text & " , Lock Attemps:" & txtFailed.Text & " , Minimum Password:" & txtMinimum.Text
                '    If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                '        Throw New Exception(strErrorMessage)
                '    End If

                Response.Redirect("LoginPolicy_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBack.Click
        Response.Redirect("LoginPolicy_View.aspx")
    End Sub
End Class
