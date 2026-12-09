Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Partial Public Class PurchasePart_New
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isAdd_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            btnBrowseUom.Attributes.Add("onclick", "javascript:return OpenPopupUOM('" & hfUom.ClientID & "','" & txtUom.ClientID & "')")
                            txtUom.Attributes.Add("readonly", "readonly")

                            btnBrowsebrand.Attributes.Add("onclick", "javascript:return OpenPopupBrand('" & hfbrand.ClientID & "','" & txtbrand.ClientID & "')")
                            txtbrand.Attributes.Add("readonly", "readonly")

                            btnBrowseUomDurability.Attributes.Add("onclick", "javascript:return OpenPopupUOMDayMonYear('" & hfUomDurability.ClientID & "','" & txtUomDurability.ClientID & "')")
                            txtUomDurability.Attributes.Add("readonly", "readonly")

                            hfbrand.Value = 0
                            txtDurability.Text = 0

                            Dim cAuditTrail As New clsPurchasing
                            cAuditTrail.PICByPurchasePart = Session("UserPK")
                            cAuditTrail.PICDatePurchasePart = Date.Now
                            cAuditTrail.PagePurchasePart = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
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
            Dim cCounter As New ClsCounter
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
            If String.IsNullOrEmpty(txtUomDurability.Text) Then
                strErrorMessage += "Uom Durability Must Be Filled In.<br />"
            End If

            'If ddlSubCategoryAsset.SelectedValue <> "Land" Then
            '    If txtDurability.Text = 0 Then
            '        strErrorMessage += "Durability Must not be 0.<br />"
            '    End If
            'End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim strCode As String
            cCounter.ModuleCounter = "Purchase Part"
            cCounter.FkPlant = "0"

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim cPurchasePart As New clsPurchasing
            cPurchasePart.PurchasePartCode = strCode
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
            'cPurchasePart.TypeDurability = ddlTypeDurability.SelectedValue
            cPurchasePart.DescriptionPurchasePart = txtDescription.Text
            cPurchasePart.PICByPurchasePart = Session("UserPK")
            cPurchasePart.PICDatePurchasePart = Date.Now

            If cPurchasePart.CreatePurchasePart(strErrorMessage) Then

                Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim con2 As New SqlConnection(constr2)
                Dim cmd2 As New SqlCommand
                con2.Open()
                cmd2.CommandType = CommandType.Text
                cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Purchase Part' and Fk_Plant = 0 "
                cmd2.Connection = con2
                cmd2.ExecuteNonQuery()

                con2.Close()


                Dim cAuditTrail As New clsPurchasing
                cAuditTrail.TypePurchasePart = "Create New"
                cAuditTrail.PICByPurchasePart = Session("UserPK")
                cAuditTrail.PICDatePurchasePart = Date.Now
                cAuditTrail.PagePurchasePart = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                cAuditTrail.DescriptionPurchasePart = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cPurchasePart.PurchasePartCode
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
        '    'SubCategoryAsset.Visible = True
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