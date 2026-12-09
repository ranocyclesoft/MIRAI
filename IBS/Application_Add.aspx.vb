Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Partial Public Class Application_New
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isAdd_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then


                            Dim cAuditTrail As New ClsNPD
                            cAuditTrail.PICByApplication = Session("UserPK")
                            cAuditTrail.PICDateApplication = Date.Now
                            cAuditTrail.PageApplication = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                            cAuditTrail.DescriptionApplication = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailApplication(strErrorMessage) Then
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
        Response.Redirect("Application_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtApplicationName.Text) Then
                strErrorMessage += "Application Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtApplicationCode.Text) Then
                strErrorMessage += "Application Code Must Be Filled In.<br />"
            End If


            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If


            Dim cApplication As New ClsNPD
            cApplication.ApplicationCode = txtApplicationCode.Text
            cApplication.ApplicationName = txtApplicationName.Text
            cApplication.DescriptionApplication = txtApplicationDescription.Text
            cApplication.PICByApplication = Session("UserPK")
            cApplication.PICDateApplication = Date.Now
            If cApplication.CheckApplication(strErrorMessage) Then
                If cApplication.ResultApplication = 0 Then
                    If cApplication.CreateApplication(strErrorMessage) Then
                        Dim cAuditTrail As New ClsNPD
                        cAuditTrail.TypeApplication = "Create New"
                        cAuditTrail.PICByApplication = Session("UserPK")
                        cAuditTrail.PICDateApplication = Date.Now
                        cAuditTrail.PageApplication = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                        cAuditTrail.DescriptionApplication = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtApplicationCode.Text
                        If Not cAuditTrail.CreateActionTrailApplication(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("Application_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Application Code Already Exist. Please Insert Different Application Code.")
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