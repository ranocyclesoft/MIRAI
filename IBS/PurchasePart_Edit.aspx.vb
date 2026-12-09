Imports System.IO
Imports ClsMaxfoss
Public Class PurchasePart_Edit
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

                            btnBrowseUom.Attributes.Add("onclick", "javascript:return OpenPopupUOM('" & hfUom.ClientID & "','" & txtUom.ClientID & "')")
                            txtUom.Attributes.Add("readonly", "readonly")

                            btnBrowsebrand.Attributes.Add("onclick", "javascript:return OpenPopupBrand('" & hfbrand.ClientID & "','" & txtbrand.ClientID & "')")
                            txtbrand.Attributes.Add("readonly", "readonly")

                            btnBrowseUomDurability.Attributes.Add("onclick", "javascript:return OpenPopupUOMDayMonYear('" & hfUomDurability.ClientID & "','" & txtUomDurability.ClientID & "')")
                            txtUomDurability.Attributes.Add("readonly", "readonly")

                            If String.IsNullOrEmpty(Session("PurchasePartEdit.Code").ToString) Then
                                Response.Redirect("PurchasePart_View.aspx")
                            End If
                            Dim PkId As String = Session("PurchasePartEdit.Code")

                            Dim cPurchasePart As New clsPurchasing
                            cPurchasePart.Pk_MsPurchasingPart = PkId
                            Dim dsdata1 As New DataSet
                            If cPurchasePart.RetrievePurchasePartbypk(strErrorMessage) Then
                                lblPurchasePartCode.Text = cPurchasePart.PurchasePartCode
                                txtPurchasePartName.Text = cPurchasePart.PurchasePartName
                                hfbrand.Value = cPurchasePart.Fk_MsBrand
                                txtbrand.Text = cPurchasePart.BrandName
                                txtType.Text = cPurchasePart.TypePurchaseParts
                                hfUom.Value = cPurchasePart.Fk_MsUom
                                txtUom.Text = cPurchasePart.UomPurchasePart
                                ddlCategory.SelectedValue = cPurchasePart.Category

                                'If ddlCategory.SelectedValue = "Asset" Then
                                '    ddlSubCategoryAsset.SelectedValue = cPurchasePart.SubCategory
                                If ddlCategory.SelectedValue = "Raw Material" Then
                                    ddlSubCategoryMaterial.SelectedValue = cPurchasePart.SubCategory
                                ElseIf ddlCategory.SelectedValue = "Asset" Then
                                    ddlSubCategoryGrocery.SelectedValue = cPurchasePart.SubCategory
                                Else
                                    ddlSubCategory.SelectedValue = cPurchasePart.SubCategory
                                End If


                                txtDurability.Text = cPurchasePart.Durability
                                hfUomDurability.Value = cPurchasePart.Fk_UOMDurability
                                txtUomDurability.Text = cPurchasePart.UomDurability
                                txtDescription.Text = cPurchasePart.DescriptionPurchasePart
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            'If ddlCategory.SelectedValue = "Asset" Then
                            '    SubCategory.Visible = False
                            '    SubCategoryMaterial.Visible = False
                            '    SubCategoryGrocery.Visible = False
                            '    'SubCategoryAsset.Visible = True
                            If ddlCategory.SelectedValue = "Material" Then
                                SubCategory.Visible = False
                                SubCategoryMaterial.Visible = True
                                SubCategoryGrocery.Visible = False
                                'SubCategoryAsset.Visible = False
                            ElseIf ddlCategory.SelectedValue = "Grocery" Then
                                SubCategory.Visible = False
                                SubCategoryMaterial.Visible = False
                                SubCategoryGrocery.Visible = True
                                'SubCategoryAsset.Visible = False
                            Else
                                SubCategory.Visible = True
                                'SubCategoryAsset.Visible = False
                                SubCategoryMaterial.Visible = False
                                SubCategoryGrocery.Visible = False
                            End If

                            'If ddlSubCategoryAsset.SelectedValue = "Land" Then
                            '    txtDurability.Enabled = False
                            'Else
                            '    txtDurability.Enabled = True
                            'End If

                            Dim cAuditTrail As New clsPurchasing
                            cAuditTrail.PICByPurchasePart = Session("UserPK")
                            cAuditTrail.PICDatePurchasePart = Date.Now
                            cAuditTrail.PagePurchasePart = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("PurchasePart_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtPurchasePartName.Text) Then
                strErrorMessage += "Purchase Part Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtUom.Text) Then
                strErrorMessage += "Unit Of Measurement Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtDurability.Text) Then
                strErrorMessage += "Durability Must Be Filled In.<br />"
            End If

            'If ddlSubCategoryAsset.SelectedValue <> "Land" Then
            '    If txtDurability.Text = 0 Then
            '        strErrorMessage += "Durability Must not be 0.<br />"
            '    End If
            'End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cPurchasePart As New clsPurchasing
            cPurchasePart.Pk_MsPurchasingPart = Session("PurchasePartEdit.Code")
            cPurchasePart.PurchasePartName = txtPurchasePartName.Text
            cPurchasePart.Fk_MsBrand = hfbrand.Value
            cPurchasePart.TypePurchaseParts = txtType.Text
            cPurchasePart.Fk_MsUom = hfUom.Value

            cPurchasePart.Category = ddlCategory.SelectedValue

            'If ddlCategory.SelectedValue = "Asset" Then
            '    cPurchasePart.SubCategory = ddlSubCategoryAsset.SelectedValue
            If ddlCategory.SelectedValue = "Material" Then
                cPurchasePart.SubCategory = ddlSubCategoryMaterial.SelectedValue
            ElseIf ddlCategory.SelectedValue = "Grocery" Then
                cPurchasePart.SubCategory = ddlSubCategoryGrocery.SelectedValue
            Else
                cPurchasePart.SubCategory = ddlSubCategory.SelectedValue
            End If

            cPurchasePart.Durability = txtDurability.Text
            cPurchasePart.Fk_UOMDurability = hfUomDurability.Value
            cPurchasePart.DescriptionPurchasePart = txtDescription.Text
            cPurchasePart.PICByPurchasePart = Session("UserPK")
            cPurchasePart.PICDatePurchasePart = Date.Now
            If cPurchasePart.EditPurchasePart(strErrorMessage) Then
                Dim cAuditTrail As New clsPurchasing
                cAuditTrail.TypePurchasePart = "Edit"
                cAuditTrail.PICByPurchasePart = Session("UserPK")
                cAuditTrail.PICDatePurchasePart = Date.Now
                cAuditTrail.PagePurchasePart = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                cAuditTrail.DescriptionPurchasePart = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cPurchasePart.PurchasePartCode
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

    Protected Sub ddlCategory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlCategory.SelectedIndexChanged
        'If ddlCategory.SelectedValue = "Asset" Then
        '    SubCategory.Visible = False
        '    SubCategoryMaterial.Visible = False
        '    SubCategoryAsset.Visible = True
        '    SubCategoryGrocery.Visible = False
        '    ddlTypeDurability.Enabled = False
        '    ddlTypeDurability.SelectedValue = "Month"
        '    txtDurability.Text = 0
        If ddlCategory.SelectedValue = "Raw Material" Then
            SubCategory.Visible = False
            SubCategoryMaterial.Visible = True
            'SubCategoryAsset.Visible = False
            SubCategoryGrocery.Visible = False
            'ddlTypeDurability.Enabled = True
            'ddlTypeDurability.SelectedValue = "Day"
            txtDurability.Text = 0
        ElseIf ddlCategory.SelectedValue = "Grocery" Then
            SubCategory.Visible = False
            SubCategoryMaterial.Visible = False
            'SubCategoryAsset.Visible = False
            SubCategoryGrocery.Visible = True
            'ddlTypeDurability.Enabled = True
            'ddlTypeDurability.SelectedValue = "Day"
            txtDurability.Text = 0
        Else
            SubCategory.Visible = True
            'SubCategoryAsset.Visible = False
            SubCategoryGrocery.Visible = False
            SubCategoryMaterial.Visible = False
            'ddlTypeDurability.Enabled = True
            'ddlTypeDurability.SelectedValue = "Day"
            txtDurability.Text = 0
        End If
    End Sub

    'Protected Sub ddlSubCategoryAsset_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlSubCategoryAsset.SelectedIndexChanged
    '    If ddlSubCategoryAsset.SelectedValue = "Land" Then
    '        txtDurability.Text = 0
    '        txtDurability.Enabled = False
    '    Else
    '        txtDurability.Text = 0
    '        txtDurability.Enabled = True
    '    End If
    'End Sub
End Class