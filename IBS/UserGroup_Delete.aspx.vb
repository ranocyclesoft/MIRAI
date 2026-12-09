Imports System.IO
Imports ClsMaxfoss
Imports System.Data.SqlClient

Public Class UserGroup_Delete
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isDelete_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("UserGroup_Delete.Pk")) Then
                                Response.Redirect("UserGroup_View.aspx")
                            End If
                            Dim PkId As String = Session("UserGroup_Delete.Pk")

                            Dim cUserGroup As New ClsSecurity
                            cUserGroup.Pk = PkId
                            If cUserGroup.RetrieveUserGroup(strErrorMessage) Then
                                txtCode.Text = cUserGroup.Code
                                txtName.Text = cUserGroup.Name
                                txtDescription.Text = cUserGroup.Description.Replace("[newline]", Environment.NewLine)

                                Dim dsMenu As New DataSet
                                If cUserGroup.RetrieveGroupAccess(dsMenu, strErrorMessage) Then
                                    gvData.DataSource = dsMenu.Tables(0)
                                    gvData.DataBind()
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsSecurity
                            cAuditTrail.PICBy = Session("UserPK")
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
        Response.Redirect("UserGroup_View.aspx")
    End Sub

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try
            Dim cUserGroup As New ClsSecurity
            cUserGroup.Pk = Session("UserGroup_Delete.Pk")
            cUserGroup.PICBy = Session("UserPK")
            cUserGroup.PICDate = Date.Now
            If cUserGroup.RemoveUserGroup(strErrorMessage) Then
                Dim cAuditTrail As New ClsSecurity
                cAuditTrail.Type = "Delete"
                cAuditTrail.PICBy = Session("UserPK")
                cAuditTrail.PICDate = Date.Now
                cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.Description = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCode.Text
                If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("UserGroup_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class