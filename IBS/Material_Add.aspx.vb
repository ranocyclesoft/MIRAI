Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Partial Public Class Material_New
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
                            cAuditTrail.PICByMaterial = Session("UserPK")
                            cAuditTrail.PICDateMaterial = Date.Now
                            cAuditTrail.PageMaterial = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                            cAuditTrail.DescriptionMaterial = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailMaterial(strErrorMessage) Then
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
        Response.Redirect("Material_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtMaterialCode.Text) Then
                strErrorMessage += "Material Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtMaterialName.Text) Then
                strErrorMessage += "Material Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtGrade.Text) Then
                strErrorMessage += "Grade Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtPrice.Text) Then
                strErrorMessage += "Price Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cMaterial As New ClsNPD

            cMaterial.MaterialCode = txtMaterialCode.Text
            cMaterial.MaterialName = txtMaterialName.Text
            cMaterial.MaterialGrade = txtGrade.Text
            cMaterial.MaterialPrice = txtPrice.Text
            cMaterial.MaterialDescription = txtDescription.Text
            cMaterial.PICByMaterial = Session("UserPK")
            cMaterial.PICDateMaterial = Date.Now
            If cMaterial.CheckMaterial(strErrorMessage) Then
                If cMaterial.ResultMaterial = 0 Then
                    If cMaterial.CreateMaterial(strErrorMessage) Then
                        Dim cAuditTrail As New ClsNPD
                        cAuditTrail.TypeMaterial = "Create New"
                        cAuditTrail.PICByMaterial = Session("UserPK")
                        cAuditTrail.PICDateMaterial = Date.Now
                        cAuditTrail.PageMaterial = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                        cAuditTrail.DescriptionMaterial = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtMaterialCode.Text
                        If Not cAuditTrail.CreateActionTrailMaterial(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("Material_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Material Code Already Exist. Please Insert Different Material Code.")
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