Imports System.IO
Imports ClsMaxfoss
Public Class SubCategoryFinishedGood_Edit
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

                            btnBrowseFinishedGood.Attributes.Add("onclick", "javascript:return OpenPopupFinishedGood('" & hfFinishedGood.ClientID & "','" & txtFinishedGood.ClientID & "')")
                            txtFinishedGood.Attributes.Add("readonly", "readonly")

                            If String.IsNullOrEmpty(Session("SubCategoryFinishedGoodEdit.PK").ToString) Then
                                Response.Redirect("SubCategoryFinishedGood_View.aspx")
                            End If
                            Dim PkId As String = Session("SubCategoryFinishedGoodEdit.Pk")

                            Dim cDriver As New ClsPPIC
                            cDriver.Pk_MsFinishedGoodSubCategory = PkId
                            If cDriver.RetrieveFinishedGoodSubCategorys(dsData, strErrorMessage) Then
                                txtFinishedGoodCode.Text = cDriver.FinishedGoodSubCategoryCode
                                txtFinishedGoodName.Text = cDriver.FinishedGoodSubCategoryName
                                txtFinishedGood.Text = cDriver.FkCatFinishedGood
                                txtDescription.Text = cDriver.DescriptionFinishedGoodSubCategory.Replace("[newline]", Environment.NewLine)
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsPPIC
                            cAuditTrail.PICDateFinishedGoodSubCategory = Session("SubCategoryFinishedGoodPK")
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

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtFinishedGoodCode.Text) Then
                strErrorMessage += "Sub Finished Good Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtFinishedGoodName.Text) Then
                strErrorMessage += "Sub Finished Good Name Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cCategorySupportingMaterial As New ClsPPIC
            cCategorySupportingMaterial.Pk_MsFinishedGoodSubCategory = Session("SubCategoryFinishedGoodEdit.Pk")
            cCategorySupportingMaterial.FinishedGoodSubCategoryCode = txtFinishedGoodCode.Text
            cCategorySupportingMaterial.FinishedGoodSubCategoryName = txtFinishedGoodName.Text
            cCategorySupportingMaterial.FkFinishedGood = hfFinishedGood.Value
            cCategorySupportingMaterial.FkCatFinishedGood = txtFinishedGood.Text
            cCategorySupportingMaterial.DescriptionFinishedGoodSubCategory = txtDescription.Text

            cCategorySupportingMaterial.PICByFinishedGoodSubCategory = Session("UserPK")
            cCategorySupportingMaterial.PICDateFinishedGoodSubCategory = Date.Now
            'If cCategorySupportingMaterial.CheckFinishedGoodSubCategory(strErrorMessage) Then
            '    If cCategorySupportingMaterial.Result = cCategorySupportingMaterial.Pk_MsFinishedGoodSubCategory Or cCategorySupportingMaterial.ResultFinishedGoodSubCategory = 0 Then
            If cCategorySupportingMaterial.EditSubCategoryFinishedGood(strErrorMessage) Then
                Dim cAuditTrail As New ClsPPIC
                cAuditTrail.TypeFinishedGoodSubCategory = "Edit"
                cAuditTrail.PICByFinishedGoodSubCategory = Session("UserPK")
                cAuditTrail.PICDateFinishedGoodSubCategory = Date.Now
                cAuditTrail.PageFinishedGoodSubCategory = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionFinishedGoodSubCategory = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtFinishedGoodCode.Text
                If Not cAuditTrail.CreateActionTrailSubCategoryFinishedGood(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("SubCategoryFinishedGood_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            '    Else
            'Throw New Exception("Sub Finished Good Name Already Exist. Please Insert Different SUb Finished Good Name.")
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