Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Public Class CategoryFinishedGood_Detail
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
                            If String.IsNullOrEmpty(Session("CategoryFinishedGood_Detail.Pk")) Then
                                Response.Redirect("CategoryFinishedGood_View.aspx")
                            End If
                            Dim PkId As String = Session("CategoryFinishedGood_Detail.Pk")

                            Dim cCategoryFinished As New ClsPPIC
                            cCategoryFinished.Pk_MsFinishedGoodCategory = PkId
                            If cCategoryFinished.RetrieveFinishedGoodsCategorys(dsData, strErrorMessage) Then
                                txtFinishedGoodCode.Text = cCategoryFinished.FinishedGoodsCategoryCode
                                txtFinishedGoodName.Text = cCategoryFinished.FinishedGoodsCategoryName
                                txtDescription.Text = cCategoryFinished.DescriptionFinishedGoodsCategory.Replace("[newline]", Environment.NewLine)
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsPPIC
                            cAuditTrail.PICByFinishedGoodsCategory = Session("UserPK")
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBack.Click
        Response.Redirect("CategoryFinishedGood_View.aspx")
    End Sub
End Class