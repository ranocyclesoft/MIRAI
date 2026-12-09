Imports System.IO
Imports ClsMaxfoss
Public Class SubCategorySupportingMaterial_Edit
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
                            btnBrowseSupporting.Attributes.Add("onclick", "javascript:return OpenPopupSupportingMaterial('" & hfSupportingMaterial.ClientID & "','" & txtsupportingmaterial.ClientID & "')")
                            txtsupportingmaterial.Attributes.Add("readonly", "readonly")

                            If String.IsNullOrEmpty(Session("SubCategorySupportingMaterialEdit.Pk").ToString) Then
                                Response.Redirect("SubCategorySupportingMaterial_View.aspx")
                            End If
                            Dim PkId As String = Session("SubCategorySupportingMaterialEdit.Pk")

                            Dim cCategorySupportingMaterial As New ClsPPIC
                            cCategorySupportingMaterial.Pk_MsSupportingMaterialSubCategory = PkId
                            If cCategorySupportingMaterial.RetrieveSupportingMaterialSubCategorys(dsData, strErrorMessage) Then
                                txtSupportingMaterialCode.Text = cCategorySupportingMaterial.SupportingMaterialSubCategoryCode
                                txtSupportingMaterialName.Text = cCategorySupportingMaterial.SupportingMaterialSubCategoryName
                                txtsupportingmaterial.Text = cCategorySupportingMaterial.FkSubSupportingMaterial
                                txtDescription.Text = cCategorySupportingMaterial.DescriptionSupportingMaterialSubCategory.Replace("[newline]", Environment.NewLine)
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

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

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtSupportingMaterialCode.Text) Then
                strErrorMessage += "Sub Supporting Material Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtSupportingMaterialName.Text) Then
                strErrorMessage += "Sub Supporting Material Name Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cCategorySupportingMaterial As New ClsPPIC
            cCategorySupportingMaterial.Pk_MsSupportingMaterialSubCategory = Session("SubCategorySupportingMaterialEdit.Pk")
            cCategorySupportingMaterial.SupportingMaterialSubCategoryCode = txtSupportingMaterialCode.Text
            cCategorySupportingMaterial.SupportingMaterialSubCategoryName = txtSupportingMaterialName.Text
            cCategorySupportingMaterial.FkSupportingMaterial = hfSupportingMaterial.Value
            cCategorySupportingMaterial.DescriptionSupportingMaterialSubCategory = txtDescription.Text

            cCategorySupportingMaterial.PICBySupportingMaterialSubCategory = Session("UserPK")
            cCategorySupportingMaterial.PICDateSupportingMaterialSubCategory = Date.Now
            'If cCategorySupportingMaterial.CheckSupportingMaterialSubCategory(strErrorMessage) Then
            '    If cCategorySupportingMaterial.Result = cCategorySupportingMaterial.Pk_MsSupportingMaterialSubCategory Or cCategorySupportingMaterial.ResultSupportingMaterialSubCategory = 0 Then
            If cCategorySupportingMaterial.EditSubCategorySupportingMaterial(strErrorMessage) Then
                Dim cAuditTrail As New ClsPPIC
                cAuditTrail.TypeSupportingMaterialSubCategory = "Edit"
                cAuditTrail.PICBySupportingMaterialSubCategory = Session("UserPK")
                cAuditTrail.PICDateSupportingMaterialSubCategory = Date.Now
                cAuditTrail.PageSupportingMaterialSubCategory = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionSupportingMaterialSubCategory = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtSupportingMaterialCode.Text
                If Not cAuditTrail.CreateActionTrailSubCategorySupportingMaterial(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("SubCategorySupportingMaterial_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            '    Else
            'Throw New Exception("Sub Supporting Material Name Already Exist. Please Insert Different SUb Supporting Material Name.")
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