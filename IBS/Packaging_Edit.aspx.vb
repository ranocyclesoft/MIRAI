Imports System.IO
Imports ClsMaxfoss
Public Class Packaging_Edit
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

                            btnBrowsePackagingType.Attributes.Add("onclick", "javascript:return OpenPopupPackagingType('" & hfPackagingType.ClientID & "','" & txtPackagingType.ClientID & "')")
                            txtPackagingType.Attributes.Add("readonly", "readonly")

                            'btnBrowseUomMaterialConsumption.Attributes.Add("onclick", "javascript:return OpenPopupUOM('" & hfUomMaterialConsumption.ClientID & "','" & txtUomMaterialConsumption.ClientID & "')")
                            'txtUomMaterialConsumption.Attributes.Add("readonly", "readonly")

                            'BtnBrowseUomPackagingWeight.Attributes.Add("onclick", "javascript:return OpenPopupUOM('" & hfUomPackagingWeight.ClientID & "','" & txtUomPackagingWeight.ClientID & "')")
                            'txtUomPackagingWeight.Attributes.Add("readonly", "readonly")

                            btnBrowseUomQuantity.Attributes.Add("onclick", "javascript:return OpenPopupUOMPcsKgGrLbr('" & hfUomQuantity.ClientID & "','" & txtUomQuantity.ClientID & "')")
                            txtUomQuantity.Attributes.Add("readonly", "readonly")

                            btnBrowsePackagingColor.Attributes.Add("onclick", "javascript:return OpenPopupColor('" & hfPackagingColor.ClientID & "','" & txtPackagingColor.ClientID & "')")
                            txtPackagingColor.Attributes.Add("readonly", "readonly")

                            'btnBrowseUomShippingDimension.Attributes.Add("onclick", "javascript:return OpenPopupUOM('" & hfUomShippingDimension.ClientID & "','" & txtUomShippingDimension.ClientID & "')")
                            'txtUomShippingDimension.Attributes.Add("readonly", "readonly")

                            'btnBrowseUomTotalWeight.Attributes.Add("onclick", "javascript:return OpenPopupUOM('" & hfUomTotalWeight.ClientID & "','" & txtUomTotalWeight.ClientID & "')")
                            'txtUomTotalWeight.Attributes.Add("readonly", "readonly")

                            If String.IsNullOrEmpty(Session("PackagingEdit.Code").ToString) Then
                                Response.Redirect("Packaging_View.aspx")
                            End If

                            Dim PkId As String = Session("PackagingEdit.Code")

                            Dim cPackaging As New ClsNPD
                            cPackaging.Pk_MsPackaging = PkId
                            If cPackaging.RetrievePackagingbypk(strErrorMessage) Then
                                lblPackagingCode.Text = cPackaging.PackagingCode
                                txtPackagingName.Text = cPackaging.PackagingName
                                hfPackagingType.Value = cPackaging.Fk_MsPackagingType
                                txtPackagingType.Text = cPackaging.PackagingTypeNamePop
                                txtMaterialLength.Text = cPackaging.MaterialLength
                                txtMaterialWidth.Text = cPackaging.MaterialWidth
                                txtMaterialHeight.Text = cPackaging.MaterialHeight
                                LblUomMaterialConsumption.Text = cPackaging.UomMaterialConsumption
                                txtPackagingWeight.Text = cPackaging.PackagingWeight
                                lblUomPackagingWeight.Text = cPackaging.UomPackagingWeight
                                hfPackagingColor.Value = cPackaging.Fk_MsColorPackaging
                                txtPackagingColor.Text = cPackaging.PackagingColor
                                txtQuantity.Text = cPackaging.Quantity
                                hfUomQuantity.Value = cPackaging.Fk_UomQuantity
                                txtUomQuantity.Text = cPackaging.UomQuantity
                                txtShippingLength.Text = cPackaging.ShippingLength
                                txtShippingWidth.Text = cPackaging.ShippingWidth
                                txtShippingHeight.Text = cPackaging.ShippingHeight
                                LblUomShippingDimension.Text = cPackaging.UomShippingDimension
                                txtTotalWeight.Text = cPackaging.TotalWeight
                                lblUomTotalWeight.Text = cPackaging.UomTotalWeight
                                txtDescription.Text = cPackaging.PackagingDescription

                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsNPD
                            cAuditTrail.PICByPackaging = Session("UserPK")

                            cAuditTrail.PICDatePackaging = Date.Now
                            cAuditTrail.PagePackaging = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("Packaging_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(hfPackagingType.Value) Then
                strErrorMessage += "Packaging Type Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtMaterialLength.Text) Then
                strErrorMessage += "Material Consumption Length Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtMaterialWidth.Text) Then
                strErrorMessage += "Material Consumption Width Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtMaterialLength.Text) Then
                strErrorMessage += "Material Consumption Height Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtPackagingWeight.Text) Then
                strErrorMessage += "Packaging Weight Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtPackagingColor.Text) Then
                strErrorMessage += "Packaging Color Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtQuantity.Text) Then
                strErrorMessage += "Quantity Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtShippingLength.Text) Then
                strErrorMessage += "Shipping Dimension Length Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtShippingWidth.Text) Then
                strErrorMessage += "Shipping Dimension Width Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtShippingHeight.Text) Then
                strErrorMessage += "Shipping Dimension Height Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtTotalWeight.Text) Then
                strErrorMessage += "TotalWeight Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cPackaging As New ClsNPD
            cPackaging.Pk_MsPackaging = Session("PackagingEdit.Code")
            cPackaging.PackagingName = txtPackagingName.Text
            cPackaging.Fk_MsPackagingType = hfPackagingType.Value
            cPackaging.MaterialLength = FormatNumber(txtMaterialLength.Text, 2)
            cPackaging.MaterialWidth = FormatNumber(txtMaterialWidth.Text, 2)
            cPackaging.MaterialHeight = FormatNumber(txtMaterialHeight.Text, 2)
            'cPackaging.Fk_UomMaterialConsumption = hfUomMaterialConsumption.Value
            cPackaging.PackagingWeight = FormatNumber(txtPackagingWeight.Text, 2)
            'cPackaging.Fk_UomPackagingWeight = hfUomPackagingWeight.Value
            cPackaging.Fk_MsColorPackaging = hfPackagingColor.Value
            cPackaging.Quantity = txtQuantity.Text
            cPackaging.Fk_UomQuantity = hfUomQuantity.Value
            cPackaging.ShippingLength = FormatNumber(txtShippingLength.Text, 2)
            cPackaging.ShippingWidth = FormatNumber(txtShippingWidth.Text, 2)
            cPackaging.ShippingHeight = FormatNumber(txtShippingHeight.Text, 2)
            'cPackaging.Fk_UomShippingDimension = hfUomShippingDimension.Value
            cPackaging.TotalWeight = FormatNumber(txtTotalWeight.Text, 2)
            'cPackaging.Fk_UomTotalWeight = hfUomTotalWeight.Value
            cPackaging.PackagingDescription = txtDescription.Text
            cPackaging.PICByPackaging = Session("UserPK")
            cPackaging.PICDatePackaging = Date.Now
            If cPackaging.EditPackaging(strErrorMessage) Then
                Dim cAuditTrail As New ClsNPD
                cAuditTrail.TypePackaging = "Edit"
                cAuditTrail.PICByPackaging = Session("UserPK")
                cAuditTrail.PICDatePackaging = Date.Now
                cAuditTrail.PagePackaging = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                cAuditTrail.DescriptionPackaging = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cPackaging.PackagingCode
                If Not cAuditTrail.CreateActionTrailPackaging(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("Packaging_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
                End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class