Imports System.IO
Imports ClsMaxfoss
Public Class SubCategoryRawMaterial_Delete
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
                            If String.IsNullOrEmpty(Session("SubCategoryRawMaterialDelete.Pk").ToString) Then
                                Response.Redirect("SubCategoryRawMaterial_View.aspx")
                            End If
                            Dim PkId As String = Session("SubCategoryRawMaterialDelete.Pk")

                            Dim cCategorySupportingMaterial As New ClsPPIC
                            cCategorySupportingMaterial.Pk_MsRawMaterialSubCategory = PkId
                            If cCategorySupportingMaterial.RetrieveRawMaterialSubCategorys(dsData, strErrorMessage) Then
                                txtSupportingMaterialCode.Text = cCategorySupportingMaterial.RawMaterialSubCategoryCode
                                txtSupportingMaterialName.Text = cCategorySupportingMaterial.RawMaterialSubCategoryName
                                txtraw.Text = cCategorySupportingMaterial.FkSubRawMaterial
                                txtDescription.Text = cCategorySupportingMaterial.DescriptionRawMaterialSubCategory.Replace("[newline]", Environment.NewLine)
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsPPIC
                            cAuditTrail.PICByRawMaterialSubCategory = Session("SubCategoryRawMaterialname")
                            cAuditTrail.PICDateRawMaterialSubCategory = Date.Now
                            cAuditTrail.PageRawMaterialSubCategory = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionRawMaterialSubCategory = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailSubCategoryRawMaterial(strErrorMessage) Then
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
            cCategorySupportingMaterial.Pk_MsRawMaterialSubCategory = Session("SubCategoryRawMaterialDelete.Pk")
            cCategorySupportingMaterial.PICByRawMaterialSubCategory = Session("UserPK")
            cCategorySupportingMaterial.PICDateRawMaterialSubCategory = Date.Now
            cCategorySupportingMaterial.RawMaterialSubCategoryCode = txtSupportingMaterialCode.Text
            cCategorySupportingMaterial.RawMaterialSubCategoryName = txtSupportingMaterialName.Text
            cCategorySupportingMaterial.DescriptionRawMaterialSubCategory = txtDescription.Text
            If cCategorySupportingMaterial.CheckRawMaterialSubCategory(strErrorMessage) Then
                If cCategorySupportingMaterial.RemoveSubCategoryRawMaterial(strErrorMessage) Then
                    Dim cAuditTrail As New ClsPPIC
                    cAuditTrail.TypeRawMaterialSubCategory = "Delete"
                    cAuditTrail.PICByRawMaterialSubCategory = Session("UserPK")
                    cAuditTrail.PICDateRawMaterialSubCategory = Date.Now
                    cAuditTrail.PageRawMaterialSubCategory = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                    cAuditTrail.DescriptionRawMaterialSubCategory = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtSupportingMaterialCode.Text
                    If Not cAuditTrail.CreateActionTrailSubCategoryRawMaterial(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If

                    Response.Redirect("SubCategoryRawMaterial_View.aspx")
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
        Response.Redirect("SubCategoryRawMaterial_View.aspx")
    End Sub
End Class