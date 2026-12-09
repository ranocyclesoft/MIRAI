Imports System.IO
Imports ClsMaxfoss
Public Class PurchasePart_Delete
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
                            If String.IsNullOrEmpty(Session("PurchasePartDelete.Code").ToString) Then
                                Response.Redirect("PurchasePart_View.aspx")
                            End If
                            Dim PkId As String = Session("PurchasePartDelete.Code")

                            Dim cPurchasePart As New clsPurchasing
                            cPurchasePart.Pk_MsPurchasingPart = PkId
                            If cPurchasePart.RetrievePurchasePartbypk(strErrorMessage) Then
                                lblPurchasePartCode.Text = cPurchasePart.PurchasePartCode
                                lblPurchasePartName.Text = cPurchasePart.PurchasePartName
                                hfbrand.Value = cPurchasePart.Fk_MsBrand
                                lblBrand.Text = cPurchasePart.BrandName
                                lblType.Text = cPurchasePart.TypePurchaseParts
                                hfUom.Value = cPurchasePart.Fk_MsUom
                                lblUom.Text = cPurchasePart.UomPurchasePart
                                lblCategory.Text = cPurchasePart.Category
                                lblSubCategory.Text = cPurchasePart.SubCategory
                                lblDurability.Text = cPurchasePart.Durability
                                lblTypeDurability.Text = cPurchasePart.UomDurability
                                txtDescription.Text = cPurchasePart.DescriptionPurchasePart
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsPurchasing
                            cAuditTrail.PICByPurchasePart = Session("UserPK")
                            cAuditTrail.PICDatePurchasePart = Date.Now
                            cAuditTrail.PagePurchasePart = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                            cAuditTrail.DescriptionPurchasePart = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailPurchasePart(strErrorMessage) Then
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
            Dim cPurchasePart As New clsPurchasing
            cPurchasePart.Pk_MsPurchasingPart = Session("PurchasePartDelete.Code")
            cPurchasePart.PICByPurchasePart = Session("UserPK")
            cPurchasePart.PICDatePurchasePart = Date.Now
            If cPurchasePart.RemovePurchasePart(strErrorMessage) Then
                Dim cAuditTrail As New clsPurchasing
                cAuditTrail.TypePurchasePart = "Delete"
                cAuditTrail.PICByPurchasePart = Session("UserPK")
                cAuditTrail.PICDatePurchasePart = Date.Now
                cAuditTrail.PagePurchasePart = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                cAuditTrail.DescriptionPurchasePart = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cPurchasePart.PurchasePartCode
                If Not cAuditTrail.CreateActionTrailPurchasePart(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("PurchasePart_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("PurchasePart_View.aspx")
    End Sub
End Class