Imports System.IO
Imports ClsMaxfoss
Public Class CategoryRawMaterial_Delete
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
                            If String.IsNullOrEmpty(Session("CategoryRawMaterial_Delete.Pk").ToString) Then
                                Response.Redirect("CategoryRawMaterial_View.aspx")
                            End If
                            Dim PkId As String = Session("CategoryRawMaterial_Delete.Pk")

                            Dim cCategoryRawMaterial As New ClsPPIC
                            cCategoryRawMaterial.Pk_MsRawMaterialCategory = PkId
                            If cCategoryRawMaterial.RetrieveRawMaterialCategorys(dsData, strErrorMessage) Then
                                txtRawMaterialCode.Text = cCategoryRawMaterial.RawMaterialCategoryCode
                                txtRawMaterialName.Text = cCategoryRawMaterial.RawMaterialCategoryName
                                If cCategoryRawMaterial.DescriptionRawMaterialCategory.ToString <> Nothing Then
                                    txtDescription.Text = cCategoryRawMaterial.DescriptionRawMaterialCategory.Replace("[newline]", Environment.NewLine)
                                End If

                                'hfPosition.Value = cDriver.FkPosition
                                'txtPosition.Text = cDriver.NamePosition
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsPPIC
                            cAuditTrail.PICByRawMaterialCategory = Session("CategoryRawMaterialname")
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

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try
            Dim cCategoryRawMaterial As New ClsPPIC
            cCategoryRawMaterial.Pk_MsRawMaterialCategory = Session("CategoryRawMaterial_Delete.Pk")
            cCategoryRawMaterial.PICByRawMaterialCategory = Session("UserPK")
            cCategoryRawMaterial.PICDateRawMaterialCategory = Date.Now
            cCategoryRawMaterial.RawMaterialCategoryCode = txtRawMaterialCode.Text
            cCategoryRawMaterial.RawMaterialCategoryName = txtRawMaterialName.Text
            cCategoryRawMaterial.DescriptionRawMaterialCategory = txtDescription.Text
            If cCategoryRawMaterial.CheckRawMaterialCategory(strErrorMessage) Then
                If cCategoryRawMaterial.RemoveCategoryRawMaterial(strErrorMessage) Then
                    Dim cAuditTrail As New ClsPPIC
                    cAuditTrail.TypeRawMaterialCategory = "Delete"
                    cAuditTrail.PICByRawMaterialCategory = Session("UserPK")
                    cAuditTrail.PICDateRawMaterialCategory = Date.Now
                    cAuditTrail.PageRawMaterialCategory = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                    cAuditTrail.DescriptionRawMaterialCategory = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtRawMaterialCode.Text
                    If Not cAuditTrail.CreateActionTrailCategoryRawMaterial(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If

                    Response.Redirect("CategoryRawMaterial_View.aspx")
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
        Response.Redirect("CategoryRawMaterial_View.aspx")
    End Sub
End Class