Imports System.IO
Imports ClsMaxfoss
Public Class CategoryFinishedGood_Delete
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
                            If String.IsNullOrEmpty(Session("CategoryFinishedGood_Delete.Pk").ToString) Then
                                Response.Redirect("CategoryFinishedGood_View.aspx")
                            End If
                            Dim PkId As String = Session("CategoryFinishedGood_Delete.Pk")

                            Dim cCategoryFinishedGood As New ClsPPIC
                            cCategoryFinishedGood.Pk_MsFinishedGoodCategory = PkId
                            If cCategoryFinishedGood.RetrieveFinishedGoodsCategorys(dsData, strErrorMessage) Then
                                txtFinishedGoodCode.Text = cCategoryFinishedGood.FinishedGoodsCategoryCode
                                txtFinishedGoodName.Text = cCategoryFinishedGood.FinishedGoodsCategoryName
                                If cCategoryFinishedGood.DescriptionFinishedGoodsCategory.ToString <> Nothing Then
                                    txtDescription.Text = cCategoryFinishedGood.DescriptionFinishedGoodsCategory.Replace("[newline]", Environment.NewLine)
                                End If

                                'hfPosition.Value = cDriver.FkPosition
                                'txtPosition.Text = cDriver.NamePosition
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsPPIC
                            cAuditTrail.PICByFinishedGoodsCategory = Session("CategoryFinishedGoodname")
                            cAuditTrail.PICDateFinishedGoodsCategory = Date.Now
                            cAuditTrail.PageFinishedGoodsCategory = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionFinishedGoodsCategory = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailCategoryFinishedGoods(strErrorMessage) Then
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
            Dim cCategoryFinishedGood As New ClsPPIC
            cCategoryFinishedGood.Pk_MsFinishedGoodCategory = Session("CategoryFinishedGood_Delete.Pk")
            cCategoryFinishedGood.PICByFinishedGoodsCategory = Session("UserPK")
            cCategoryFinishedGood.PICDateFinishedGoodsCategory = Date.Now
            cCategoryFinishedGood.FinishedGoodsCategoryCode = txtFinishedGoodCode.Text
            cCategoryFinishedGood.FinishedGoodsCategoryName = txtFinishedGoodName.Text
            cCategoryFinishedGood.DescriptionFinishedGoodsCategory = txtDescription.Text
            If cCategoryFinishedGood.CheckFinishedGoodsCategory(strErrorMessage) Then
                If cCategoryFinishedGood.RemoveCategoryFinishedGoods(strErrorMessage) Then
                    Dim cAuditTrail As New ClsPPIC
                    cAuditTrail.TypeFinishedGoodsCategory = "Delete"
                    cAuditTrail.PICByFinishedGoodsCategory = Session("UserPK")
                    cAuditTrail.PICDateFinishedGoodsCategory = Date.Now
                    cAuditTrail.PageFinishedGoodsCategory = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                    cAuditTrail.DescriptionFinishedGoodsCategory = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtFinishedGoodCode.Text
                    If Not cAuditTrail.CreateActionTrailCategoryFinishedGoods(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If

                    Response.Redirect("CategoryFinishedGood_View.aspx")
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
        Response.Redirect("CategoryFinishedGood_View.aspx")
    End Sub
End Class