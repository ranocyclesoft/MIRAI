Imports System.IO
Imports ClsMaxfoss
Public Class UserGroup_Detail
    Inherits System.Web.UI.Page
    Dim StrErrorMessage As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("UserGroup_Detail.Pk")) Then
                                Response.Redirect("UserGroup_View.aspx")
                            End If
                            Dim PkId As String = Session("UserGroup_Detail.Pk")

                            Dim cUserGroup As New ClsSecurity
                            cUserGroup.Pk = PkId
                            If cUserGroup.RetrieveUserGroup(StrErrorMessage) Then
                                txtCode.Text = cUserGroup.Code
                                txtName.Text = cUserGroup.Name
                                txtDescription.Text = cUserGroup.Description.Replace("[newline]", Environment.NewLine)

                                Dim dsMenu As New DataSet
                                If cUserGroup.RetrieveGroupAccess(dsMenu, StrErrorMessage) Then
                                    gvData.DataSource = dsMenu.Tables(0)
                                    gvData.DataBind()
                                Else
                                    Throw New Exception(StrErrorMessage)
                                End If
                            Else
                                Throw New Exception(StrErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsSecurity
                            cAuditTrail.PICBy = Session("UserPK")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrail(StrErrorMessage) Then
                                Throw New Exception(StrErrorMessage)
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
End Class