Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class CategoryRawMaterial_New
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
                            cAuditTrail.PICByRawMaterialCategory = Session("CategoryRawMaterialPK")
                            cAuditTrail.PICDateRawMaterialCategory = Date.Now
                            cAuditTrail.PageRawMaterialCategory = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionRawMaterialCategory = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailCategoryRawMaterial(strErrorMessage) Then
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
        Response.Redirect("CategoryRawMaterial_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtRawMaterialName.Text) Then
                strErrorMessage += "Raw Material Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtRawMaterialCode.Text) Then
                strErrorMessage += "Raw Material Code Must Be Filled In.<br />"

            End If
            'If String.IsNullOrEmpty(txtWarehouse.Text) Then
            '    strErrorMessage += "Warehouse Must Be Selected.<br />"
            'End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim strSalt As String = Guid.NewGuid.ToString()
            Dim cRawMaterial As New ClsPPIC
            cRawMaterial.RawMaterialCategoryCode = txtRawMaterialCode.Text
            cRawMaterial.RawMaterialCategoryName = txtRawMaterialName.Text
            cRawMaterial.DescriptionRawMaterialCategory = txtDescription.Text
            cRawMaterial.PICByRawMaterialCategory = Session("UserPK")
            cRawMaterial.PICDateRawMaterialCategory = Date.Now
            If cRawMaterial.CheckRawMaterialCategory(strErrorMessage) Then
                If cRawMaterial.Result = 0 Then
                    If cRawMaterial.CreateCategoryRawMaterial(strErrorMessage) Then
                        Dim cAuditTrail As New ClsPPIC
                        cAuditTrail.TypeRawMaterialCategory = "Create New"
                        cAuditTrail.PICByRawMaterialCategory = Session("CategoryRawMaterialPK")
                        cAuditTrail.PICDateRawMaterialCategory = Date.Now
                        cAuditTrail.PageRawMaterialCategory = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                        cAuditTrail.DescriptionRawMaterialCategory = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtRawMaterialCode.Text
                        If Not cAuditTrail.CreateActionTrailCategoryRawMaterial(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("CategoryRawMaterial_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Raw Material Code Already Exist. Please Insert Different Raw Material Code.")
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