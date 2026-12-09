Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class SubCategorySupportingMaterial_New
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
                            'btnBrowseDriverGroup.Attributes.Add("onclick", "javascript:return OpenPopupDriverGroup('" & hfDriverGroup.ClientID & "','" & txtDriverGroup.ClientID & "')")
                            'txtDriverGroup.Attributes.Add("readonly", "readonly")

                            'btnBrowseBranch.Attributes.Add("onclick", "javascript:return OpenPopupBranch('" & hfBranch.ClientID & "','" & txtBranch.ClientID & "')")
                            'txtBranch.Attributes.Add("readonly", "readonly")

                            btnBrowseSupporting.Attributes.Add("onclick", "javascript:return OpenPopupSupportingMaterial('" & hfSupportingMaterial.ClientID & "','" & txtsupportingmaterial.ClientID & "')")
                            txtsupportingmaterial.Attributes.Add("readonly", "readonly")

                            Dim cAuditTrail As New ClsPPIC
                            cAuditTrail.PICBySupportingMaterialSubCategory = Session("SubCategorySupportingMaterialPK")
                            cAuditTrail.PICDateSupportingMaterialSubCategory = Date.Now
                            cAuditTrail.PageSupportingMaterialSubCategory = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionSupportingMaterialSubCategory = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailSubCategorySupportingMaterial(strErrorMessage) Then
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
        Response.Redirect("SubCategorySupportingMaterial_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtSubSupportingMaterialName.Text) Then
                strErrorMessage += "Sub Supporting Material Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtSubSupportingMaterialCode.Text) Then
                strErrorMessage += "Supporting Material Code Must Be Filled In.<br />"

            End If
            If String.IsNullOrEmpty(txtsupportingmaterial.Text) Then
                strErrorMessage += "Supporting Material Must Be Seleted.<br />"

            End If
            'If String.IsNullOrEmpty(txtWarehouse.Text) Then
            '    strErrorMessage += "Warehouse Must Be Selected.<br />"
            'End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim strSalt As String = Guid.NewGuid.ToString()
            Dim cSupportingMaterial As New ClsPPIC
            cSupportingMaterial.SupportingMaterialSubCategoryCode = txtSubSupportingMaterialCode.Text
            cSupportingMaterial.SupportingMaterialSubCategoryName = txtSubSupportingMaterialName.Text
            cSupportingMaterial.FkSupportingMaterial = hfSupportingMaterial.Value
            cSupportingMaterial.DescriptionSupportingMaterialSubCategory = txtDescription.Text
            cSupportingMaterial.PICBySupportingMaterialSubCategory = Session("UserPK")
            cSupportingMaterial.PICDateSupportingMaterialSubCategory = Date.Now
            If cSupportingMaterial.CheckSupportingMaterialSubCategory(strErrorMessage) Then
                If cSupportingMaterial.Result = 0 Then
                    If cSupportingMaterial.CreateSubCategorySupportingMaterial(strErrorMessage) Then
                        Dim cAuditTrail As New ClsPPIC
                        cAuditTrail.TypeSupportingMaterialSubCategory = "Create New"
                        cAuditTrail.PICBySupportingMaterialSubCategory = Session("CategoryRawMaterialPK")
                        cAuditTrail.PICDateSupportingMaterialSubCategory = Date.Now
                        cAuditTrail.PageSupportingMaterialSubCategory = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                        cAuditTrail.DescriptionSupportingMaterialSubCategory = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtSubSupportingMaterialCode.Text
                        If Not cAuditTrail.CreateActionTrailSubCategorySupportingMaterial(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("SubCategorySupportingMaterial_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Sub Supporting Material Code Already Exist. Please Insert Different Sub Supporting Material Code.")
                End If
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class