Imports System.IO
Imports ClsMaxfoss
Public Class CategorySupportingMaterial_Edit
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
                            If String.IsNullOrEmpty(Session("CategorySupportingMaterialEdit.Pk").ToString) Then
                                Response.Redirect("CategorySupportingMaterial_View.aspx")
                            End If
                            Dim PkId As String = Session("CategorySupportingMaterialEdit.Pk")

                            Dim cCategorySupportingMaterial As New ClsPPIC
                            cCategorySupportingMaterial.Pk_MsSupportingMaterialCategory = PkId
                            If cCategorySupportingMaterial.RetrieveSupportingMaterialCategorys(dsData, strErrorMessage) Then
                                txtSupportingMaterialCode.Text = cCategorySupportingMaterial.SupportingMaterialCategoryCode
                                txtSupportingMaterialName.Text = cCategorySupportingMaterial.SupportingMaterialCategoryName
                                txtDescription.Text = cCategorySupportingMaterial.DescriptionSupportingMaterialCategory.Replace("[newline]", Environment.NewLine)

                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsPPIC
                            cAuditTrail.PICDateSupportingMaterialCategory = Session("CategorySupportingMaterialPK")
                            cAuditTrail.PICDateSupportingMaterialCategory = Date.Now
                            cAuditTrail.PageSupportingMaterialCategory = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionSupportingMaterialCategory = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailCategorySupportingMaterial(strErrorMessage) Then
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
        Response.Redirect("CategorySupportingMaterial_View.aspx")
    End Sub

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtSupportingMaterialCode.Text) Then
                strErrorMessage += "Supporting Material Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtSupportingMaterialName.Text) Then
                strErrorMessage += "Supporting Material Name Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cCategorySupportingMaterial As New ClsPPIC
            cCategorySupportingMaterial.Pk_MsSupportingMaterialCategory = Session("CategorySupportingMaterialEdit.Pk")
            cCategorySupportingMaterial.SupportingMaterialCategoryCode = txtSupportingMaterialCode.Text
            cCategorySupportingMaterial.SupportingMaterialCategoryName = txtSupportingMaterialName.Text
            cCategorySupportingMaterial.DescriptionSupportingMaterialCategory = txtDescription.Text

            cCategorySupportingMaterial.PICBySupportingMaterialCategory = Session("UserPK")
            cCategorySupportingMaterial.PICDateSupportingMaterialCategory = Date.Now
            'If cCategorySupportingMaterial.CheckSupportingMaterialCategory(strErrorMessage) Then
            '    If cCategorySupportingMaterial.Result = cCategorySupportingMaterial.Pk_MsSupportingMaterialCategory Or cCategorySupportingMaterial.ResultSupportingMaterialCategory = 0 Then
            If cCategorySupportingMaterial.EditCategorySupportingMaterial(strErrorMessage) Then
                Dim cAuditTrail As New ClsPPIC
                cAuditTrail.TypeSupportingMaterialCategory = "Edit"
                cAuditTrail.PICBySupportingMaterialCategory = Session("UserPK")
                cAuditTrail.PICDateSupportingMaterialCategory = Date.Now
                cAuditTrail.PageSupportingMaterialCategory = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionSupportingMaterialCategory = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtSupportingMaterialCode.Text
                If Not cAuditTrail.CreateActionTrailCategorySupportingMaterial(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("CategorySupportingMaterial_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            'Else
            'Throw New Exception("Supporting Material Name Already Exist. Please Insert Different Supporting Material Name.")
            '    End If
            'Else
            'Throw New Exception(strErrorMessage)
            'End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class