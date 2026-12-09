Imports ClsMaxfoss
Public Class _Default
    Inherits System.Web.UI.Page
    Private logger As NLog.Logger = NLog.LogManager.GetCurrentClassLogger()
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not String.IsNullOrEmpty(Session("UserPk")) Then
                Response.Redirect("Home")
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnOk_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnOk.Click
        Dim Redirect As String = "Default"
        Dim _Error As Boolean = False
        Try

            If String.IsNullOrEmpty(txtUsername.Text) Or String.IsNullOrEmpty(txtPassword.Text) Then
                Throw New Exception("Username/Password must be filled in.")
            End If

            Dim cSystem As New ClsSecurity
            If cSystem.RetrieveLogin(strErrorMessage) Then
                ViewState("Expired") = cSystem.PasswordExpired
                ViewState("Lock") = cSystem.LockDays
                ViewState("Failed") = cSystem.LockInvalid
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim cUser As New ClsSecurity
            cUser.Username = txtUsername.Text
            cUser.IpAddress = IIf(Request.ServerVariables("HTTP_X_FORWARDED_FOR") Is Nothing, Request.ServerVariables("REMOTE_ADDR"), Request.ServerVariables("HTTP_X_FORWARDED_FOR")) 'System.Web.HttpContext.Current.Request.UserHostAddress
            If cUser.CheckLogin(strErrorMessage) Then
                If cUser.isDisabled Then
                    'If cUser.EditLockLogin(strErrorMessage) Then
                    Throw New Exception("User Disabled. Please Contact Administrator.")
                    'Else
                    '    Throw New Exception(strErrorMessage)
                    'End If
                End If

                If cUser.FailedAttempt >= ViewState("Failed") Then
                    If cUser.EditLockLogin(strErrorMessage) Then
                        Throw New Exception("User Locked. User Already Exceed Failed Attempts.")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                End If

                If cUser.isInUsed And cUser.IpAddress <> System.Web.HttpContext.Current.Request.UserHostAddress Then
                    Throw New Exception("User Is In Use. Login Attempt Not Allowed.")
                End If
                If cUser.Password = GlobalClass.Encrypt(txtPassword.Text, cUser.PasswordSalt) Then
                    cUser.UpdateLastLogin(strErrorMessage)
                    Session("Username") = txtUsername.Text
                    Session("UserPk") = cUser.Pk
                    Session("UnsignedKey") = cUser.Password
                    If cUser.isSysAdmin Then
                        'Session("isSysAdmin") = True
                        cUser.IpAddress = System.Web.HttpContext.Current.Request.UserHostAddress
                        cUser.LastLogin = Date.Now()
                        If cUser.UserLoginAdmin(strErrorMessage) Then
                            Session("GroupId") = cUser.FkUserGroup
                            Session("Department") = cUser.NameDepartment
                            Session("PkDepartment") = cUser.intPkDepartment
                            Session("FkEmp") = cUser.FkEmp
                            Session("EmpCode") = cUser.EmpCode
                            Session("EmpName") = cUser.EmpName
                            Session("PKPosition") = cUser.FkPosition
                            Session("Position") = cUser.NamePosition
                            Session("PKPlant") = cUser.FkBranch
                            Session("Plant") = cUser.NameBranch

                            Session("LastLogin") = cUser.LastLogin
                            Dim cUserGroup As New ClsSecurity
                            cUserGroup.Pk = cUser.FkUserGroup
                            Dim dsData As New DataSet
                            If cUserGroup.RetrieveGroupAccess(dsData, strErrorMessage) Then
                                Session("Menu") = dsData
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cReminder As New ClsSecurity
                            cReminder.FkEmp = cUser.FkEmp
                            cReminder.FkDepartment = cUser.intPkDepartment

                            Dim dsDataEmp As New DataSet
                            If cReminder.RetrieveReminder(dsDataEmp, strErrorMessage) Then
                                Session("Reminder") = dsDataEmp
                            Else
                                Throw New Exception(strErrorMessage)
                            End If


                            'Dim cDept As New ClsSecurity
                            'cDept.FkDepartment = cUser.intPkDepartment

                            'Dim dsDept As New DataSet
                            'If cDept.RetrieveReminderDeptEmp(dsDept, strErrorMessage) Then
                            '    Session("ReminderDeptEmp") = dsDept
                            'Else
                            '    Throw New Exception(strErrorMessage)
                            'End If



                            Dim cDocReminder As New ClsSecurity
                            cDocReminder.FkEmp = cUser.FkEmp
                            cDocReminder.FkDepartment = cUser.intPkDepartment

                            Dim dsDataEmpDoc As New DataSet
                            If cDocReminder.RetrieveReminderDoc(dsDataEmpDoc, strErrorMessage) Then
                                Session("ReminderDoc") = dsDataEmpDoc
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cReminderNcr As New ClsSecurity
                            cReminderNcr.intPkDepartment = cUser.intPkDepartment
                            Dim dsDataDept As New DataSet
                            If cReminderNcr.RetrieveReminderDept(dsDataDept, strErrorMessage) Then
                                Session("NCRReminder") = dsDataDept
                            Else
                                Throw New Exception(strErrorMessage)
                            End If
                            Redirect = "Home"
                        Else
                            Throw New Exception(strErrorMessage)
                        End If
                    Else
                        'Session("isSysAdmin") = False
                        cUser.IpAddress = System.Web.HttpContext.Current.Request.UserHostAddress

                        If DateDiff(DateInterval.Day, cUser.LastChangePassword, Date.Now) > 365000 AndAlso
                            DateDiff(DateInterval.Day, cUser.LastLogin, Date.Now) > 365000 Then
                            Redirect = "ChangePassword?Mode=0"

                        ElseIf DateDiff(DateInterval.Day, cUser.LastLogin, Date.Now) > ViewState("Lock") Then
                            If cUser.EditLockLogin(strErrorMessage) Then
                                Throw New Exception("User Locked. User Already Exceed Last Login Period.")
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                        ElseIf DateDiff(DateInterval.Day, cUser.LastChangePassword, Date.Now) > ViewState("Expired") Then
                            Session("UserExpired") = cUser.Username
                            Session("PasswordExpired") = cUser.Password
                            Session("SaltExpired") = cUser.PasswordSalt
                            Redirect = "ChangePassword?Mode=1"

                        ElseIf cUser.UserLogin(strErrorMessage) Then
                            cUser.LastLogin = Date.Now()
                            Session("GroupId") = cUser.FkUserGroup
                            Session("Department") = cUser.NameDepartment
                            Session("PkDepartment") = cUser.intPkDepartment
                            Session("FkEmp") = cUser.FkEmp
                            Session("EmpName") = cUser.EmpName
                            Session("PkPosition") = cUser.FkPosition
                            Session("Position") = cUser.NamePosition
                            Session("LastLogin") = cUser.LastLogin
                            Dim cUserGroup As New ClsSecurity
                            cUserGroup.Pk = cUser.FkUserGroup
                            Dim dsData As New DataSet
                            If cUserGroup.RetrieveGroupAccess(dsData, strErrorMessage) Then
                                Session("Menu") = dsData
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Redirect = "Home"
                        Else
                            Throw New Exception(strErrorMessage)
                        End If
                    End If
                Else
                    If cUser.EditFailedLogin(strErrorMessage) Then
                        Throw New Exception("Wrong Username/Password")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                End If
            Else
                Throw New Exception("Wrong Username/Password")
            End If
            'End If
        Catch ex As Exception
            logger.Error(ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
            _Error = True
        Finally
            If Not _Error Then
                Response.Redirect(Redirect)
            End If

        End Try
    End Sub
    Protected Sub lnkForgotPassword_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lnkForgotPassword.Click
        Try
            'If isValidUserId(txtUsername.Text) Then
            '    Dim oForgotPwd As New MsUserForgotPassword

            '    oForgotPwd.UpdateStatusUser(txtUsername.Text.Trim())
            '    oForgotPwd.SendToEmail(txtUsername.Text.Trim())

            Response.Redirect("User_ResetPassword?ID=" & txtUsername.Text.Trim())
            'Else
            '    txtUsername.Focus()
            '    Throw New Exception("Your user name is not valid. <br/>Please input with valid User name.")
            'End If
        Catch ex As Exception
            logger.Error(ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class