Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Public Class Brand_Detail
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("BrandDetail.Pk").ToString) Then
                                Response.Redirect("Brand_View.aspx")
                            End If
                            Dim PkId As String = Session("BrandDetail.Pk")

                            Dim cBranch As New ClsPPIC
                            cBranch.Pk_MsBrand = PkId
                            If cBranch.RetrieveBrandViewXLS(dsData, strErrorMessage) Then
                                lblBrandCode.Text = cBranch.BrandCode
                                txtBrandName.Text = cBranch.BrandName
                                txtDescription.Text = cBranch.DescriptionBrand


                                Dim cAuditTrail As New ClsPPIC
                                cAuditTrail.PICByBrand = Session("UserPK")
                                cAuditTrail.PICDateBrand = Date.Now
                                cAuditTrail.PageBrand = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Detail.aspx"
                                cAuditTrail.DescriptionBrand = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailBrand(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBack.Click
        Response.Redirect("Brand_View.aspx")
    End Sub
End Class