Imports System.IO
Imports ClsMaxfoss
Public Class Color_Delete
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
                            If String.IsNullOrEmpty(Session("ColorDelete.Code").ToString) Then
                                Response.Redirect("Color_View.aspx")
                            End If
                            Dim PkId As String = Session("ColorDelete.Code")

                            Dim cColor As New ClsNPD
                            cColor.Pk_MsColor = PkId
                            If cColor.RetrieveColorbypk(strErrorMessage) Then
                                lblColorCode.Text = cColor.ColorCode
                                lblColorName.Text = cColor.ColorName
                                txtDescription.Text = cColor.ColorDescription.Replace("[newline]", Environment.NewLine)
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsNPD
                            cAuditTrail.PICByColor = Session("UserPK")
                            cAuditTrail.PICDateColor = Date.Now
                            cAuditTrail.PageColor = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                            cAuditTrail.DescriptionColor = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailColor(strErrorMessage) Then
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
            Dim cColor As New ClsNPD
            cColor.Pk_MsColor = Session("ColorDelete.Code")
            cColor.PICByColor = Session("UserPK")
            cColor.PICDateColor = Date.Now
            If cColor.RemoveColor(strErrorMessage) Then
                Dim cAuditTrail As New ClsNPD
                cAuditTrail.TypeColor = "Delete"
                cAuditTrail.PICByColor = Session("UserPK")
                cAuditTrail.PICDateColor = Date.Now
                cAuditTrail.PageColor = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                cAuditTrail.DescriptionColor = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cColor.ColorCode
                If Not cAuditTrail.CreateActionTrailColor(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("Color_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("Color_View.aspx")
    End Sub
End Class