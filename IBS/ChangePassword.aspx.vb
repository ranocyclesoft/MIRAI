Imports ClsMaxfoss
Imports System.Security.Cryptography

Partial Public Class ChangePassword
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            ClientScript.RegisterStartupScript([GetType](), "Javascript", "javascript:CxPwOnload(); ", True)
            Dim cSystem As New ClsSecurity
            If cSystem.RetrieveLogin(strErrorMessage) Then
                ViewState("MinimumLength") = cSystem.MinimumPassword
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Private Sub Logout()
        Try
            Dim cUser As New ClsSecurity
            cUser.Pk = Session("UserPk")
            If cUser.EditUserLogout(strErrorMessage) Then
                'Session("GroupId") = ""
                'Session("UserPk") = ""
                'Session("Username") = ""
                'Session("isSysAdmin") = ""
                Session.Contents.RemoveAll()
            Else
                'Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            'Throw New Exception(ex.Message)
        Finally
            Response.Redirect("Default.aspx")
        End Try

    End Sub

    Protected Sub btnChange_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnChange.Click
        Dim IsModeExp As Boolean = False
        Dim password As String = String.Empty
        Dim UnsignedKey = Session("UnsignedKey")
        Try
            Try
                If Request.QueryString("Mode") = "1" Then
                    IsModeExp = True
                End If
            Catch ex As Exception

            End Try

            strErrorMessage = ""
            If String.IsNullOrEmpty(txtOldPassword.Text) Then
                strErrorMessage += "Old Password Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtNewPassword.Text) Then
                strErrorMessage += "New Password Must Be Filled In.<br />"
            Else
                If txtNewPassword.Text.Length < ViewState("MinimumLength") Then
                    strErrorMessage += "Minimum Password Length Is " & ViewState("MinimumLength") & ".<br />"
                End If
            End If
            If String.IsNullOrEmpty(txtReEnterPassword.Text) Then
                strErrorMessage += "Re-Enter New Password Must Be Filled In.<br />"
            End If
            If Not (String.IsNullOrEmpty(txtNewPassword.Text) And String.IsNullOrEmpty(txtReEnterPassword.Text)) Then
                If String.Compare(txtNewPassword.Text, txtReEnterPassword.Text) <> 0 Then
                    strErrorMessage += "New Password Not Matched.<br />"
                End If
            End If

            If (IsModeExp) Then
                password = UnsignedKey
            Else
                If String.Compare(txtNewPassword.Text, txtOldPassword.Text) = 0 Then
                    strErrorMessage += "Password Cannot Same as Older.<br />"
                Else
                    password = txtOldPassword.Text
                End If
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cUser As New ClsSecurity
            cUser.Username = Session("Username")
            If cUser.CheckLogin(strErrorMessage) Then


                Dim strSalt As String = cUser.PasswordSalt
                If cUser.Password = If(IsModeExp, password, GlobalClass.Encrypt(password, strSalt)) Then
                    cUser.Password = GlobalClass.Encrypt(txtNewPassword.Text, strSalt)
                    cUser.PasswordSalt = strSalt
                    cUser.Pk = Session("UserPk")
                    cUser.PICBy = Session("UserPK")
                    cUser.PICDate = Date.Now

                    If cUser.EditUserLogin(strErrorMessage) Then
                        Logout()
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Wrong Password.")
                End If
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Logout()
    End Sub

End Class