Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Public Class SubCategoryRawMaterial_Detail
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
                            If String.IsNullOrEmpty(Session("SubCategoryRawMaterialDetail.Pk")) Then
                                Response.Redirect("SubCategorySupportingMaterial_View.aspx")
                            End If
                            Dim PkId As String = Session("SubCategoryRawMaterialDetail.Pk")

                            Dim cCategorySupportingMaterial As New ClsPPIC
                            cCategorySupportingMaterial.Pk_MsRawMaterialSubCategory = PkId
                            If cCategorySupportingMaterial.RetrieveRawMaterialSubCategorys(dsData, strErrorMessage) Then
                                txtRawMaterialCode.Text = cCategorySupportingMaterial.RawMaterialSubCategoryCode
                                txtRawMaterialName.Text = cCategorySupportingMaterial.RawMaterialSubCategoryName
                                txtRaw.Text = cCategorySupportingMaterial.FkSubRawMaterial
                                txtDescription.Text = cCategorySupportingMaterial.DescriptionRawMaterialSubCategory.Replace("[newline]", Environment.NewLine)
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsPPIC
                            cAuditTrail.PICByRawMaterialSubCategory = Session("UserPK")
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBack.Click
        Response.Redirect("SubCategoryRawMaterial_View.aspx")
    End Sub
End Class