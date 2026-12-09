Imports System.IO
Imports ClsMaxfoss
Public Class SubCategoryRawMaterial_Edit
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
                            btnBrowseRawMaterial.Attributes.Add("onclick", "javascript:return OpenPopupRawMaterial('" & hfRawMaterial.ClientID & "','" & txtRawmaterial.ClientID & "')")
                            txtRawmaterial.Attributes.Add("readonly", "readonly")

                            If String.IsNullOrEmpty(Session("SubCategoryRawMaterialEdit.Pk").ToString) Then
                                Response.Redirect("SubCategoryRawMaterial_View.aspx")
                            End If
                            Dim PkId As String = Session("SubCategoryRawMaterialEdit.Pk")

                            Dim cCategorySupportingMaterial As New ClsPPIC
                            cCategorySupportingMaterial.Pk_MsRawMaterialSubCategory = PkId
                            If cCategorySupportingMaterial.RetrieveRawMaterialSubCategorys(dsData, strErrorMessage) Then
                                txtSupportingMaterialCode.Text = cCategorySupportingMaterial.RawMaterialSubCategoryCode
                                txtSupportingMaterialName.Text = cCategorySupportingMaterial.RawMaterialSubCategoryName
                                txtRawmaterial.Text = cCategorySupportingMaterial.FkSubRawMaterial
                                txtDescription.Text = cCategorySupportingMaterial.DescriptionRawMaterialSubCategory.Replace("[newline]", Environment.NewLine)
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsPPIC
                            cAuditTrail.PICDateRawMaterialSubCategory = Session("SubCategoryRawMaterialPK")
                            cAuditTrail.PICDateRawMaterialSubCategory = Date.Now
                            cAuditTrail.PageRawMaterialSubCategory = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionRawMaterialSubCategory = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailSubCategoryRawMaterial(strErrorMessage) Then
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
        Response.Redirect("SubCategoryRawMaterial_View.aspx")
    End Sub

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtSupportingMaterialCode.Text) Then
                strErrorMessage += "Sub Raw Material Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtSupportingMaterialName.Text) Then
                strErrorMessage += "Sub Raw Material Name Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cCategorySupportingMaterial As New ClsPPIC
            cCategorySupportingMaterial.Pk_MsRawMaterialSubCategory = Session("SubCategoryRawMaterialEdit.Pk")
            cCategorySupportingMaterial.RawMaterialSubCategoryCode = txtSupportingMaterialCode.Text
            cCategorySupportingMaterial.RawMaterialSubCategoryName = txtSupportingMaterialName.Text
            cCategorySupportingMaterial.FkRawMaterial = hfRawMaterial.Value
            'cCategorySupportingMaterial.FkSubRawMaterial = txtRawmaterial.Text
            cCategorySupportingMaterial.DescriptionRawMaterialSubCategory = txtDescription.Text

            cCategorySupportingMaterial.PICByRawMaterialSubCategory = Session("UserPK")
            cCategorySupportingMaterial.PICDateRawMaterialSubCategory = Date.Now
            'If cCategorySupportingMaterial.CheckRawMaterialSubCategory(strErrorMessage) Then
            '    If cCategorySupportingMaterial.Result = cCategorySupportingMaterial.Pk_MsRawMaterialSubCategory Or cCategorySupportingMaterial.ResultRawMaterialSubCategory = 0 Then
            If cCategorySupportingMaterial.EditSubCategoryRawMaterial(strErrorMessage) Then
                Dim cAuditTrail As New ClsPPIC
                cAuditTrail.TypeRawMaterialSubCategory = "Edit"
                cAuditTrail.PICByRawMaterialSubCategory = Session("UserPK")
                cAuditTrail.PICDateRawMaterialSubCategory = Date.Now
                cAuditTrail.PageRawMaterialSubCategory = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionRawMaterialSubCategory = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtSupportingMaterialCode.Text
                If Not cAuditTrail.CreateActionTrailSubCategoryRawMaterial(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("SubCategoryRawMaterial_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            '    Else
            'Throw New Exception("Sub Raw Material Name Already Exist. Please Insert Different Sub Raw Material Name.")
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