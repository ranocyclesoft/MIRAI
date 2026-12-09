Imports System.IO
Imports ClsMaxfoss
Public Class CategoryFinishedGood_Edit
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
                            If String.IsNullOrEmpty(Session("CategoryFinishedGood_Edit.Pk").ToString) Then
                                Response.Redirect("CategoryFinishedGood_View.aspx")
                            End If
                            Dim PkId As String = Session("CategoryFinishedGood_Edit.Pk")

                            Dim cCategoryFinishedGood As New ClsPPIC
                            cCategoryFinishedGood.Pk_MsFinishedGoodCategory = PkId
                            If cCategoryFinishedGood.RetrieveFinishedGoodsCategorys(dsData, strErrorMessage) Then
                                txtFinishedGoodCode.Text = cCategoryFinishedGood.FinishedGoodsCategoryCode
                                txtFinishedGoodName.Text = cCategoryFinishedGood.FinishedGoodsCategoryName
                                txtDescription.Text = cCategoryFinishedGood.DescriptionFinishedGoodsCategory.Replace("[newline]", Environment.NewLine)

                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsPPIC
                            cAuditTrail.PICDateFinishedGoodsCategory = Session("CategoryFinishedGoodPK")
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("CategoryFinishedGood_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtFinishedGoodCode.Text) Then
                strErrorMessage += "Finished Good Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtFinishedGoodName.Text) Then
                strErrorMessage += "Finished Good Name Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cCategoryFinishedGood As New ClsPPIC
            cCategoryFinishedGood.Pk_MsFinishedGoodCategory = Session("CategoryFinishedGood_Edit.Pk")
            cCategoryFinishedGood.FinishedGoodsCategoryCode = txtFinishedGoodCode.Text
            cCategoryFinishedGood.FinishedGoodsCategoryName = txtFinishedGoodName.Text
            cCategoryFinishedGood.DescriptionFinishedGoodsCategory = txtDescription.Text

            cCategoryFinishedGood.PICByFinishedGoodsCategory = Session("UserPK")
            cCategoryFinishedGood.PICDateFinishedGoodsCategory = Date.Now
            'If cCategoryFinishedGood.CheckFinishedGoodsCategory(strErrorMessage) Then
            '    If cCategoryFinishedGood.Result = cCategoryFinishedGood.Pk_MsFinishedGoodsCategory Or cCategoryFinishedGood.ResultFinishedGoodsCategory = 0 Then
            If cCategoryFinishedGood.EditCategoryFinishedGoods(strErrorMessage) Then
                Dim cAuditTrail As New ClsPPIC
                cAuditTrail.TypeFinishedGoodsCategory = "Edit"
                cAuditTrail.PICByFinishedGoodsCategory = Session("UserPK")
                cAuditTrail.PICDateFinishedGoodsCategory = Date.Now
                cAuditTrail.PageFinishedGoodsCategory = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionFinishedGoodsCategory = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtFinishedGoodCode.Text
                If Not cAuditTrail.CreateActionTrailCategoryFinishedGoods(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("CategoryFinishedGood_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            '    Else
            'Throw New Exception("Finished Good Name Already Exist. Please Insert Different Finished Good Name.")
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