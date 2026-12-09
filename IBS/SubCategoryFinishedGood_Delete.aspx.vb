Imports System.IO
Imports ClsMaxfoss
Public Class SubCategoryFinishedGood_Delete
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
                            If String.IsNullOrEmpty(Session("SubCategoryFinishedGoodDelete.Pk").ToString) Then
                                Response.Redirect("SubCategoryFinishedGood_View.aspx")
                            End If
                            Dim PkId As String = Session("SubCategoryFinishedGoodDelete.Pk")

                            Dim cDriver As New ClsPPIC
                            cDriver.Pk_MsFinishedGoodSubCategory = PkId
                            If cDriver.RetrieveFinishedGoodSubCategorys(dsData, strErrorMessage) Then
                                txtFinishedGoodCode.Text = cDriver.FinishedGoodSubCategoryCode
                                txtFinishedGoodName.Text = cDriver.FinishedGoodSubCategoryName
                                txtFinishedGood.Text = cDriver.FkCatFinishedGood
                                txtDescription.Text = cDriver.DescriptionFinishedGoodSubCategory.Replace("[newline]", Environment.NewLine)
                            Else
                                Throw New Exception(strErrorMessage)
                            End If


                            Dim cAuditTrail As New ClsPPIC
                            cAuditTrail.PICByFinishedGoodSubCategory = Session("SubCategoryFinishedGoodname")
                            cAuditTrail.PICDateFinishedGoodSubCategory = Date.Now
                            cAuditTrail.PageFinishedGoodSubCategory = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionFinishedGoodSubCategory = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailSubCategoryFinishedGood(strErrorMessage) Then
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
            cCategorySupportingMaterial.Pk_MsFinishedGoodSubCategory = Session("SubCategoryFinishedGoodDelete.Pk")
            cCategorySupportingMaterial.PICByFinishedGoodSubCategory = Session("UserPK")
            cCategorySupportingMaterial.PICDateFinishedGoodSubCategory = Date.Now
            cCategorySupportingMaterial.FinishedGoodSubCategoryCode = txtFinishedGoodCode.Text
            cCategorySupportingMaterial.FinishedGoodSubCategoryName = txtFinishedGoodName.Text
            cCategorySupportingMaterial.DescriptionFinishedGoodSubCategory = txtDescription.Text
            If cCategorySupportingMaterial.CheckFinishedGoodSubCategory(strErrorMessage) Then
                If cCategorySupportingMaterial.RemoveSubCategoryFinishedGood(strErrorMessage) Then
                    Dim cAuditTrail As New ClsPPIC
                    cAuditTrail.TypeFinishedGoodSubCategory = "Delete"
                    cAuditTrail.PICByFinishedGoodSubCategory = Session("UserPK")
                    cAuditTrail.PICDateFinishedGoodSubCategory = Date.Now
                    cAuditTrail.PageFinishedGoodSubCategory = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                    cAuditTrail.DescriptionFinishedGoodSubCategory = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtFinishedGoodCode.Text
                    If Not cAuditTrail.CreateActionTrailSubCategoryFinishedGood(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If

                    Response.Redirect("SubCategoryFinishedGood_View.aspx")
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
        Response.Redirect("SubCategoryFinishedGood_View.aspx")
    End Sub
End Class