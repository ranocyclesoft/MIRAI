Imports System.IO
Imports ClsMaxfoss
Imports System.Data.SqlClient
Public Class Brand_Edit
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

                            If String.IsNullOrEmpty(Session("BrandEdit.Pk").ToString) Then
                                Response.Redirect("Brand_View.aspx")
                            End If

                            Dim PkId As String = Session("BrandEdit.Pk")

                            Dim cBranch As New ClsPPIC
                            cBranch.Pk_MsBrand = PkId
                            If cBranch.RetrieveBrandViewXLS(dsData, strErrorMessage) Then
                                lblBrandCode.Text = cBranch.BrandCode
                                txtBrandName.Text = cBranch.BrandName
                                txtDescription.Text = cBranch.DescriptionBrand

                            End If
                        End If
                        Dim cAuditTrail As New ClsPPIC
                        cAuditTrail.PICByBrand = Session("UserPK")
                        cAuditTrail.PICDateBrand = Date.Now
                        cAuditTrail.PageBrand = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                        cAuditTrail.DescriptionBrand = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                        If Not cAuditTrail.CreateAccessTrailBrand(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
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
        Response.Redirect("Brand_View.aspx")
    End Sub

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""

            If String.IsNullOrEmpty(txtBrandName.Text) Then
                strErrorMessage += "Brand Name Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cBranch As New ClsPPIC
            cBranch.Pk_MsBrand = Session("BrandEdit.Pk")
            cBranch.BrandName = txtBrandName.Text
            cBranch.DescriptionBrand = txtDescription.Text
            cBranch.PICByBrand = Session("UserPK")
            cBranch.PICDateBrand = Date.Now
            If cBranch.EditBrand(strErrorMessage) Then
                Dim cAuditTrail As New ClsPPIC
                cAuditTrail.TypeBrand = "Edit"
                cAuditTrail.PICByBrand = Session("UserPK")
                cAuditTrail.PICDateBrand = Date.Now
                cAuditTrail.PageBrand = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                cAuditTrail.DescriptionBrand = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cBranch.BrandCode
                If Not cAuditTrail.CreateActionTrailBrand(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("Brand_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class