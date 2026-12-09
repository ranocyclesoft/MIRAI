Imports System.IO
Imports ClsMaxfoss
Public Class SubCategorySupportingMaterial_Delete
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
                            If String.IsNullOrEmpty(Session("SubCategorySupportingMaterialDelete.Pk").ToString) Then
                                Response.Redirect("SubCategorySupportingMaterial_View.aspx")
                            End If
                            Dim PkId As String = Session("SubCategorySupportingMaterialDelete.Pk")

                            Dim cCategorySupportingMaterial As New ClsPPIC
                            cCategorySupportingMaterial.Pk_MsSupportingMaterialSubCategory = PkId
                            If cCategorySupportingMaterial.RetrieveSupportingMaterialSubCategorys(dsData, strErrorMessage) Then
                                txtSupportingMaterialCode.Text = cCategorySupportingMaterial.SupportingMaterialSubCategoryCode
                                txtSupportingMaterialName.Text = cCategorySupportingMaterial.SupportingMaterialSubCategoryName
                                txtsupporting.Text = cCategorySupportingMaterial.FkSubSupportingMaterial
                                txtDescription.Text = cCategorySupportingMaterial.DescriptionSupportingMaterialSubCategory.Replace("[newline]", Environment.NewLine)
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsPPIC
                            cAuditTrail.PICBySupportingMaterialSubCategory = Session("SubCategorySupportingMaterialname")
                            cAuditTrail.PICDateSupportingMaterialSubCategory = Date.Now
                            cAuditTrail.PageSupportingMaterialSubCategory = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionSupportingMaterialSubCategory = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailSubCategorySupportingMaterial(strErrorMessage) Then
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
            Dim cCategorySupportingMaterial As New ClsPPIC
            cCategorySupportingMaterial.Pk_MsSupportingMaterialSubCategory = Session("SubCategorySupportingMaterialDelete.Pk")
            cCategorySupportingMaterial.PICBySupportingMaterialSubCategory = Session("UserPK")
            cCategorySupportingMaterial.PICDateSupportingMaterialSubCategory = Date.Now
            cCategorySupportingMaterial.SupportingMaterialSubCategoryCode = txtSupportingMaterialCode.Text
            cCategorySupportingMaterial.SupportingMaterialSubCategoryName = txtSupportingMaterialName.Text
            cCategorySupportingMaterial.DescriptionSupportingMaterialSubCategory = txtDescription.Text
            If cCategorySupportingMaterial.CheckSupportingMaterialSubCategory(strErrorMessage) Then
                If cCategorySupportingMaterial.RemoveSubCategorySupportingMaterial(strErrorMessage) Then
                    Dim cAuditTrail As New ClsPPIC
                    cAuditTrail.TypeSupportingMaterialSubCategory = "Delete"
                    cAuditTrail.PICBySupportingMaterialSubCategory = Session("UserPK")
                    cAuditTrail.PICDateSupportingMaterialSubCategory = Date.Now
                    cAuditTrail.PageSupportingMaterialSubCategory = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                    cAuditTrail.DescriptionSupportingMaterialSubCategory = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtSupportingMaterialCode.Text
                    If Not cAuditTrail.CreateActionTrailSubCategorySupportingMaterial(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If

                    Response.Redirect("SubCategorySupportingMaterial_View.aspx")
                Else
                    Throw New Exception(strErrorMessage)
                End If
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("SubCategorySupportingMaterial_View.aspx")
    End Sub
End Class