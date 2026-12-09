Imports System.IO
Imports ClsMaxfoss
Public Class Application_Delete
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
                            If String.IsNullOrEmpty(Session("ApplicationDelete.Code").ToString) Then
                                Response.Redirect("Application_View.aspx")
                            End If
                            Dim PkId As String = Session("ApplicationDelete.Code")

                            Dim cApplication As New ClsNPD
                            cApplication.Pk_MsApplication = PkId
                            If cApplication.RetrieveApplicationbypk(strErrorMessage) Then
                                txtApplicationCode.Text = cApplication.ApplicationCode
                                txtApplicationName.Text = cApplication.ApplicationName
                                If cApplication.DescriptionApplication.ToString <> Nothing Then
                                    txtDescription.Text = cApplication.DescriptionApplication.Replace("[newline]", Environment.NewLine)
                                End If

                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsNPD
                            cAuditTrail.PICByApplication = Session("UserPK")
                            cAuditTrail.PICDateApplication = Date.Now
                            cAuditTrail.PageApplication = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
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

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try
            Dim cApplication As New ClsNPD
            cApplication.Pk_MsApplication = Session("ApplicationDelete.Code")
            cApplication.PICByApplication = Session("UserPK")
            If cApplication.RemoveApplication(strErrorMessage) Then
                Dim cAuditTrail As New ClsNPD
                cAuditTrail.TypeApplication = "Delete"
                cAuditTrail.PICByApplication = Session("UserPK")
                cAuditTrail.PICDateApplication = Date.Now
                cAuditTrail.PageApplication = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                cAuditTrail.DescriptionApplication = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtApplicationCode.Text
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("Application_View.aspx")
    End Sub
End Class