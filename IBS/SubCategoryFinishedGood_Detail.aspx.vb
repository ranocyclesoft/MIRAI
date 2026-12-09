Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Public Class SubCategoryFinishedGood_Detail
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
                            If String.IsNullOrEmpty(Session("SubCategoryFinishedGoodDetail.Pk")) Then
                                Response.Redirect("SubCategoryFinishedGood_View.aspx")
                            End If
                            Dim PkId As String = Session("SubCategoryFinishedGoodDetail.Pk")

                            Dim cDriver As New ClsPPIC
                            cDriver.Pk_MsFinishedGoodSubCategory = PkId
                            If cDriver.RetrieveFinishedGoodSubCategorys(dsData, strErrorMessage) Then
                                txtSupportingMaterialCode.Text = cDriver.FinishedGoodSubCategoryCode
                                txtSupportingMaterialName.Text = cDriver.FinishedGoodSubCategoryName
                                txtfinished.Text = cDriver.FkCatFinishedGood
                                txtDescription.Text = cDriver.DescriptionFinishedGoodSubCategory.Replace("[newline]", Environment.NewLine)
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsPPIC
                            cAuditTrail.PICByFinishedGoodSubCategory = Session("UserPK")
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBack.Click
        Response.Redirect("SubCategoryFinishedGood_View.aspx")
    End Sub
End Class