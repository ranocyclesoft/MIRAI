Imports System.IO
Imports ClsMaxfoss

Public Class AlternateApprovalPolicy_Edit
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
                            Dim cAlternateApprovalPolicy As New ClsSecurity
                            If cAlternateApprovalPolicy.RetrieveAlternate(strErrorMessage) Then
                                ddlType.SelectedValue = cAlternateApprovalPolicy.AlternateType
                                txtValue.Text = cAlternateApprovalPolicy.AlternateValue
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

    Protected Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Response.Redirect("AlternateApprovalPolicy_View.aspx")
    End Sub

    Protected Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtValue.Text) Then
                strErrorMessage += "Value Must Be Filled In.<br />"
            Else
                If Not IsNumeric(txtValue.Text) Then
                    strErrorMessage += "Value Must Be Numeric Only.<br />"
                Else
                    If CType(txtValue.Text, Integer) <= 0 Then
                        strErrorMessage += "Value Must Be Must Be Greater Than 0.<br />"
                    End If
                End If
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cAlternateApprovalPolicy As New ClsSecurity
            cAlternateApprovalPolicy.AlternateType = ddlType.SelectedValue
            cAlternateApprovalPolicy.AlternateValue = txtValue.Text
            If cAlternateApprovalPolicy.EditAlternate(strErrorMessage) Then
                Dim cAuditTrail As New ClsSecurity
                cAuditTrail.Type = "Edit"
                cAuditTrail.PICByAlternate = Session("Username")
                cAuditTrail.PICDate = Date.Now
                cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.Description = "Editing " & ddlType.SelectedValue & " : " & txtValue.Text
                If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("AlternateApprovalPolicy_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

End Class