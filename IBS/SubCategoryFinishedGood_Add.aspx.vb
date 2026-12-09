Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class SubCategoryFinishedGood_New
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

                            btnBrowseFinishedGood.Attributes.Add("onclick", "javascript:return OpenPopupFinishedGood('" & hfFinishedGood.ClientID & "','" & txtFinishedGood.ClientID & "')")
                            txtFinishedGood.Attributes.Add("readonly", "readonly")

                            Dim cAuditTrail As New ClsPPIC
                            cAuditTrail.PICByFinishedGoodSubCategory = Session("SubCategoryFinishedGoodPK")
                            cAuditTrail.PICDateFinishedGoodSubCategory = Date.Now
                            cAuditTrail.PageFinishedGoodSubCategory = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionFinishedGoodSubCategory = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailSubCategoryFinishedGood(strErrorMessage) Then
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
        Response.Redirect("SubCategoryFinishedGood_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtSubFinishedGoodName.Text) Then
                strErrorMessage += "Sub Finished Good Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtSubFinishedGoodCode.Text) Then
                strErrorMessage += "Finished Good Code Must Be Filled In.<br />"

            End If
            If String.IsNullOrEmpty(txtFinishedGood.Text) Then
                strErrorMessage += "Finished Good Must Be Seleted.<br />"

            End If
            'If String.IsNullOrEmpty(txtWarehouse.Text) Then
            '    strErrorMessage += "Warehouse Must Be Selected.<br />"
            'End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cSupportingMaterial As New ClsPPIC
            cSupportingMaterial.FinishedGoodSubCategoryCode = txtSubFinishedGoodCode.Text
            cSupportingMaterial.FinishedGoodSubCategoryName = txtSubFinishedGoodName.Text
            cSupportingMaterial.FkFinishedGood = hfFinishedGood.Value
            cSupportingMaterial.DescriptionFinishedGoodSubCategory = txtDescription.Text.Replace(Environment.NewLine, "[newline]")
            cSupportingMaterial.PICByFinishedGoodSubCategory = Session("UserPK")
            cSupportingMaterial.PICDateFinishedGoodSubCategory = Date.Now
            If cSupportingMaterial.CheckFinishedGoodSubCategory(strErrorMessage) Then
                If cSupportingMaterial.ResultFinishedGoodSubCategory = 0 Then
                    If cSupportingMaterial.CreateSubCategoryFinishedGood(strErrorMessage) Then
                        Dim cAuditTrail As New ClsPPIC
                        cAuditTrail.TypeFinishedGoodSubCategory = "Create New"
                        cAuditTrail.PICByFinishedGoodSubCategory = Session("SubCategoryFinishedGoodPK")
                        cAuditTrail.PICDateFinishedGoodSubCategory = Date.Now
                        cAuditTrail.PageFinishedGoodSubCategory = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                        cAuditTrail.DescriptionFinishedGoodSubCategory = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtSubFinishedGoodCode.Text
                        If Not cAuditTrail.CreateActionTrailSubCategoryFinishedGood(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("SubCategoryFinishedGood_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Sub Finished Good Code Already Exist. Please Insert Different Sub Finished Good Code.")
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