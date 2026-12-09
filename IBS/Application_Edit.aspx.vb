Imports System.IO
Imports ClsMaxfoss
Public Class Application_Edit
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
                            If String.IsNullOrEmpty(Session("ApplicationEdit.Code").ToString) Then
                                Response.Redirect("Application_View.aspx")
                            End If
                            Dim PkId As String = Session("ApplicationEdit.Code")

                            Dim cApplication As New ClsNPD
                            cApplication.Pk_MsApplication = PkId
                            If cApplication.RetrieveApplicationbypk(strErrorMessage) Then
                                txtApplicationCode.Text = cApplication.ApplicationCode
                                txtApplicationName.Text = cApplication.ApplicationName
                                txtDescription.Text = cApplication.DescriptionApplication.Replace("[newline]", Environment.NewLine)

                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsNPD
                            cAuditTrail.PICByApplication = Session("UserPK")
                            cAuditTrail.PICDateApplication = Date.Now
                            cAuditTrail.PageApplication = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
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
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cApplication As New ClsNPD
            cApplication.Pk_MsApplication = Session("ApplicationEdit.Code")
            cApplication.ApplicationName = txtApplicationName.Text
            cApplication.DescriptionApplication = txtDescription.Text
            cApplication.PICByApplication = Session("UserPK")
            cApplication.PICDateApplication = Date.Now
            If cApplication.EditApplication(strErrorMessage) Then
                Dim cAuditTrail As New ClsNPD
                cAuditTrail.TypeApplication = "Edit"
                cAuditTrail.PICByApplication = Session("UserPK")
                cAuditTrail.PICDateApplication = Date.Now
                cAuditTrail.PageApplication = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                cAuditTrail.DescriptionApplication = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtApplicationCode.Text
                If Not cAuditTrail.CreateActionTrailApplication(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("Application_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class