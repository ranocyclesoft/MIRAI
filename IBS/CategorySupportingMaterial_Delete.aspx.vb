Imports System.IO
Imports ClsMaxfoss
Public Class CategorySupportingMaterial_Delete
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
                            If String.IsNullOrEmpty(Session("CategorySupportingMaterialDelete.Pk").ToString) Then
                                Response.Redirect("CategorySupportingMaterial_View.aspx")
                            End If
                            Dim PkId As String = Session("CategorySupportingMaterialDelete.Pk")

                            Dim cCategorySupportingMaterial As New ClsPPIC
                            cCategorySupportingMaterial.Pk_MsSupportingMaterialCategory = PkId
                            If cCategorySupportingMaterial.RetrieveSupportingMaterialCategorys(dsData, strErrorMessage) Then
                                txtSupportingMaterialCode.Text = cCategorySupportingMaterial.SupportingMaterialCategoryCode
                                txtSupportingMaterialName.Text = cCategorySupportingMaterial.SupportingMaterialCategoryName
                                If cCategorySupportingMaterial.DescriptionSupportingMaterialCategory.ToString <> Nothing Then
                                    txtDescription.Text = cCategorySupportingMaterial.DescriptionSupportingMaterialCategory.Replace("[newline]", Environment.NewLine)
                                End If

                                'hfPosition.Value = cDriver.FkPosition
                                'txtPosition.Text = cDriver.NamePosition
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsPPIC
                            cAuditTrail.PICBySupportingMaterialCategory = Session("CategorySupportingMaterialname")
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

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try
            Dim cCategorySupportingMaterial As New ClsPPIC
            cCategorySupportingMaterial.Pk_MsSupportingMaterialCategory = Session("SupportingMaterialDelete.Pk")
            cCategorySupportingMaterial.PICBySupportingMaterialCategory = Session("UserPK")
            cCategorySupportingMaterial.PICDateSupportingMaterialCategory = Date.Now
            cCategorySupportingMaterial.SupportingMaterialCategoryCode = txtSupportingMaterialCode.Text
            cCategorySupportingMaterial.SupportingMaterialCategoryName = txtSupportingMaterialName.Text
            cCategorySupportingMaterial.DescriptionSupportingMaterialCategory = txtDescription.Text
            If cCategorySupportingMaterial.CheckSupportingMaterialCategory(strErrorMessage) Then
                If cCategorySupportingMaterial.RemoveCategorySupportingMaterial(strErrorMessage) Then
                    Dim cAuditTrail As New ClsPPIC
                    cAuditTrail.TypeSupportingMaterialCategory = "Delete"
                    cAuditTrail.PICBySupportingMaterialCategory = Session("UserPK")
                    cAuditTrail.PICDateSupportingMaterialCategory = Date.Now
                    cAuditTrail.PageSupportingMaterialCategory = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                    cAuditTrail.DescriptionSupportingMaterialCategory = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtSupportingMaterialCode.Text
                    If Not cAuditTrail.CreateActionTrailCategorySupportingMaterial(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If

                    Response.Redirect("CategorySupportingMaterial_View.aspx")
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
        Response.Redirect("CategorySupportingMaterial_View.aspx")
    End Sub
End Class