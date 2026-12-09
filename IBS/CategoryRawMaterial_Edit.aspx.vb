Imports System.IO
Imports ClsMaxfoss
Public Class CategoryRawMaterial_Edit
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
                            If String.IsNullOrEmpty(Session("CategoryRawMaterial_Edit.Pk").ToString) Then
                                Response.Redirect("CategoryRawMaterial_View.aspx")
                            End If
                            Dim PkId As String = Session("CategoryRawMaterial_Edit.Pk")

                            Dim cCategoryRawMaterial As New ClsPPIC
                            cCategoryRawMaterial.Pk_MsRawMaterialCategory = PkId
                            If cCategoryRawMaterial.RetrieveRawMaterialCategorys(dsData, strErrorMessage) Then
                                txtRawMaterialCode.Text = cCategoryRawMaterial.RawMaterialCategoryCode
                                txtRawMaterialName.Text = cCategoryRawMaterial.RawMaterialCategoryName
                                txtDescription.Text = cCategoryRawMaterial.DescriptionRawMaterialCategory.Replace("[newline]", Environment.NewLine)

                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsPPIC
                            cAuditTrail.PICDateRawMaterialCategory = Session("CategoryRawMaterialPK")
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
            If String.IsNullOrEmpty(txtRawMaterialCode.Text) Then
                strErrorMessage += "Raw Material Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtRawMaterialName.Text) Then
                strErrorMessage += "Raw Material Name Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cCategoryRawMaterial As New ClsPPIC
            cCategoryRawMaterial.Pk_MsRawMaterialCategory = Session("CategoryRawMaterial_Edit.Pk")
            cCategoryRawMaterial.RawMaterialCategoryCode = txtRawMaterialCode.Text
            cCategoryRawMaterial.RawMaterialCategoryName = txtRawMaterialName.Text
            cCategoryRawMaterial.DescriptionRawMaterialCategory = txtDescription.Text

            cCategoryRawMaterial.PICByRawMaterialCategory = Session("UserPK")
            cCategoryRawMaterial.PICDateRawMaterialCategory = Date.Now
            'If cCategoryRawMaterial.CheckRawMaterialCategory(strErrorMessage) Then
            '    If cCategoryRawMaterial.Result = cCategoryRawMaterial.Pk_MsRawMaterialCategory Or cCategoryRawMaterial.ResultRawMaterialCategory = 0 Then
            If cCategoryRawMaterial.EditCategoryRawMaterial(strErrorMessage) Then
                Dim cAuditTrail As New ClsPPIC
                cAuditTrail.TypeRawMaterialCategory = "Edit"
                cAuditTrail.PICByRawMaterialCategory = Session("UserPK")
                cAuditTrail.PICDateRawMaterialCategory = Date.Now
                cAuditTrail.PageRawMaterialCategory = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionRawMaterialCategory = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtRawMaterialCode.Text
                If Not cAuditTrail.CreateActionTrailCategoryRawMaterial(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("CategoryRawMaterial_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            '    Else
            'Throw New Exception("Raw Material Name Already Exist. Please Insert Different Raw Material Name.")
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