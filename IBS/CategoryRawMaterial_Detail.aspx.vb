Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Public Class CategoryRawMaterial_Detail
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
                            If String.IsNullOrEmpty(Session("CategoryRawMaterial_Detail.Pk")) Then
                                Response.Redirect("CategoryRawMaterial_View.aspx")
                            End If
                            Dim PkId As String = Session("CategoryRawMaterial_Detail.Pk")

                            Dim cCategoryRawMaterial As New ClsPPIC
                            cCategoryRawMaterial.Pk_MsRawMaterialCategory = PkId
                            If cCategoryRawMaterial.RetrieveRawMaterialCategorys(dsData, strErrorMessage) Then
                                txtRawMaterialCode.Text = cCategoryRawMaterial.RawMaterialCategoryCode
                                txtRawMaterialName.Text = cCategoryRawMaterial.RawMaterialCategoryName
                                txtDescription.Text = cCategoryRawMaterial.DescriptionRawMaterialCategory.Replace("[newline]", Environment.NewLine)
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsPPIC
                            cAuditTrail.PICByRawMaterialCategory = Session("UserPK")
                            cAuditTrail.PICDateRawMaterialCategory = Date.Now
                            cAuditTrail.PageRawMaterialCategory = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionRawMaterialCategory = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailCategoryRawMaterial(strErrorMessage) Then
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
        Response.Redirect("CategoryRawMaterial_View.aspx")
    End Sub
End Class