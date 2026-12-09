Imports System.IO
Imports ClsMaxfoss
Public Class User_Detail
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
                            If String.IsNullOrEmpty(Session("User_Detail.Pk")) Then
                                Response.Redirect("User_View.aspx")
                            End If
                            Dim PkDriverId As String = Session("User_Detail.Pk")

                            Dim cUser As New ClsSecurity
                            cUser.Pk = PkDriverId
                            If cUser.RetrieveUser(strErrorMessage) Then
                                txtUsername.Text = cUser.Username
                                txtfullname.Text = cUser.Fullname
                                txtEmail.Text = cUser.Email
                                hfUserGroup.Value = cUser.FkUserGroup
                                txtUserGroup.Text = cUser.NameUserGroup
                                'hfBranch.Value = cUser.FkBranch
                                'txtBranch.Text = cUser.NameBranch
                                hfEmployee.Value = cUser.FkEmp
                                txtEmployee.Text = cUser.EmpName
                                If cUser.isSysAdmin Then
                                    rdbSysAdmin.SelectedValue = "1"
                                Else
                                    rdbSysAdmin.SelectedValue = "0"
                                End If
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsSecurity
                            cAuditTrail.PICBy = Session("UserPkDriver")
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
        Response.Redirect("User_View.aspx")
    End Sub
End Class