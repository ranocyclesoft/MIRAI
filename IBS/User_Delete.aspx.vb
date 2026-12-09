Imports System.IO
Imports ClsMaxfoss
Public Class User_Delete
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("User_Delete.Pk").ToString) Then
                                Response.Redirect("User_View.aspx")
                            End If
                            Dim PkId As String = Session("User_Delete.Pk")

                            Dim cUser As New ClsSecurity
                            cUser.Pk = PkId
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

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try
            Dim cUser As New ClsSecurity
            cUser.Pk = Session("User_Delete.Pk")
            cUser.PICBy = Session("UserPK")
            cUser.PICDate = Date.Now
            'cUser.PICBranch = Session("BranchId")
            'cUser.PICPosition = Session("PositionId")
            If cUser.RemoveUser(strErrorMessage) Then
                Dim cAuditTrail As New ClsSecurity
                cAuditTrail.Type = "Delete"
                cAuditTrail.PICBy = Session("UserPK")
                cAuditTrail.PICDate = Date.Now
                cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.Description = "Deleting " & txtUsername.Text
                If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("User_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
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