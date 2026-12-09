Imports System.IO
Imports ClsMaxfoss
Imports System.Data

Public Class User_ResetPassword_Add
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isEdit_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("MsUserResetPass.PkId").ToString) Then
                                Response.Redirect("User_View.aspx")
                            End If
                            Dim PkId As String = Session("MsUserResetPass.PkId")

                            Dim cUser As New ClsSecurity
                            cUser.Pk = PkId
                            If cUser.RetrieveUser(strErrorMessage) Then
                                txtUsername.Text = cUser.Username
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsSecurity
                            cAuditTrail.PICByAlternate = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Try
            Response.Redirect("User_View.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtNewPassword.Text) Then
                strErrorMessage += "New Password Must Be Filled In.<br />"
            End If
            If Not txtNewPassword.Text = txtReEnterPassword.Text Then
                strErrorMessage += "Password Does not Match.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim strSalt As String = Guid.NewGuid.ToString()

            Dim cUser As New ClsSecurity
            cUser.Pk = Session("MsUserResetPass.PkId")
            cUser.Username = txtNewPassword.Text
            cUser.Password = ClsMaxfoss.Commonly.Encrypt(txtNewPassword.Text, strSalt)
            cUser.PasswordSalt = strSalt


            cUser.PICByAlternate = Session("Username")
            cUser.PICDate = Date.Now
            cUser.PICBranch = Session("BranchId")
            cUser.PICPosition = Session("PositionId")
            If cUser.CheckUser(strErrorMessage) Then
                If cUser.Result = cUser.Pk Or cUser.Result = 0 Then
                    If cUser.EditUserLogin(strErrorMessage) Then
                        Dim cAuditTrail As New ClsSecurity
                        cAuditTrail.Type = "Reset Password"
                        cAuditTrail.PICByAlternate = Session("Username")
                        cAuditTrail.PICDate = Date.Now
                        cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                        cAuditTrail.Description = "Edit " & txtNewPassword.Text
                        If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("User_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Username Already Exist. Please Insert Different Username.")
                End If
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

End Class