Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class CategorySupportingMaterial_New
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

                            'btnBrowseWarehouse.Attributes.Add("onclick", "javascript:return OpenPopupWarehouse('" & hfWarehouse.ClientID & "','" & txtWarehouse.ClientID & "')")
                            'txtWarehouse.Attributes.Add("readonly", "readonly")

                            Dim cAuditTrail As New ClsPPIC
                            cAuditTrail.PICBySupportingMaterialCategory = Session("CategorySupportingMaterialPK")
                            cAuditTrail.PICDateSupportingMaterialCategory = Date.Now
                            cAuditTrail.PageSupportingMaterialCategory = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionSupportingMaterialCategory = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailCategorySupportingMaterial(strErrorMessage) Then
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
        Response.Redirect("CategorySupportingMaterial_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtSupportingMaterialName.Text) Then
                strErrorMessage += "Supporting Material Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtSupportingMaterialCode.Text) Then
                strErrorMessage += "Supporting Material Code Must Be Filled In.<br />"

            End If
            'If String.IsNullOrEmpty(txtWarehouse.Text) Then
            '    strErrorMessage += "Warehouse Must Be Selected.<br />"
            'End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim strSalt As String = Guid.NewGuid.ToString()
            Dim cSupportingMaterial As New ClsPPIC
            cSupportingMaterial.SupportingMaterialCategoryCode = txtSupportingMaterialCode.Text
            cSupportingMaterial.SupportingMaterialCategoryName = txtSupportingMaterialName.Text
            cSupportingMaterial.DescriptionSupportingMaterialCategory = txtDescription.Text
            cSupportingMaterial.PICBySupportingMaterialCategory = Session("UserPK")
            cSupportingMaterial.PICDateSupportingMaterialCategory = Date.Now
            If cSupportingMaterial.CheckSupportingMaterialCategory(strErrorMessage) Then
                If cSupportingMaterial.Result = 0 Then
                    If cSupportingMaterial.CreateCategorySupportingMaterial(strErrorMessage) Then
                        Dim cAuditTrail As New ClsPPIC
                        cAuditTrail.TypeSupportingMaterialCategory = "Create New"
                        cAuditTrail.PICBySupportingMaterialCategory = Session("CategoryRawMaterialPK")
                        cAuditTrail.PICDateSupportingMaterialCategory = Date.Now
                        cAuditTrail.PageSupportingMaterialCategory = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                        cAuditTrail.DescriptionSupportingMaterialCategory = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtSupportingMaterialCode.Text
                        If Not cAuditTrail.CreateActionTrailCategorySupportingMaterial(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("CategorySupportingMaterial_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Supporting Material Code Already Exist. Please Insert Different Supporting Material Code.")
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