Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Public Class Packaging_Detail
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
                            If String.IsNullOrEmpty(Session("PackagingDetail.Code")) Then
                                Response.Redirect("Packaging_View.aspx")
                            End If
                            Dim PkId As String = Session("PackagingDetail.Code")

                            Dim cPackaging As New ClsNPD
                            cPackaging.Pk_MsPackaging = PkId
                            If cPackaging.RetrievePackagingbypk(strErrorMessage) Then
                                lblPackagingCode.Text = cPackaging.PackagingCode
                                lblPackagingName.Text = cPackaging.PackagingName
                                lblPackagingType.Text = cPackaging.PackagingTypeNamePop
                                txtMaterialLength.Text = cPackaging.MaterialLength
                                txtMaterialWidth.Text = cPackaging.MaterialWidth
                                txtMaterialHeight.Text = cPackaging.MaterialHeight
                                lblUomMaterialConsumption.Text = cPackaging.UomMaterialConsumption
                                lblPackagingWeight.Text = cPackaging.PackagingWeight
                                lblUomPackagingWeight.Text = cPackaging.UomPackagingWeight
                                hfPackagingColor.Value = cPackaging.Fk_MsColorPackaging
                                lblPackagingColor.Text = cPackaging.PackagingColor
                                lblQuantity.Text = cPackaging.Quantity
                                LblUomQuantity.Text = cPackaging.UomQuantity
                                txtShippingLength.Text = cPackaging.ShippingLength
                                txtShippingWidth.Text = cPackaging.ShippingWidth
                                txtShippingHeight.Text = cPackaging.ShippingHeight
                                LblUomShippingDimension.Text = cPackaging.UomShippingDimension
                                lblTotalWeight.Text = cPackaging.TotalWeight
                                lblUomTotalWeight.Text = cPackaging.UomTotalWeight
                                txtDescription.Text = cPackaging.PackagingDescription

                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsNPD
                            cAuditTrail.PICByPackaging = Session("UserPK")
                            cAuditTrail.PICDatePackaging = Date.Now
                            cAuditTrail.PagePackaging = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Detail.aspx"
                            cAuditTrail.DescriptionPackaging = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailPackaging(strErrorMessage) Then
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
        Response.Redirect("Packaging_View.aspx")
    End Sub
End Class