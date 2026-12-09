Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Public Class ItemCategory_Detail
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("ItemCategoryDetail.Code")) Then
                                Response.Redirect("ItemCategory_View.aspx")
                            End If
                            Dim PkId As String = Session("ItemCategoryDetail.Code")

                            Dim cItemCategory As New ClsNPD
                            cItemCategory.Pk_MsItemType = PkId
                            If cItemCategory.RetrieveItemTypebypk(strErrorMessage) Then
                                txtItemTypeCode.Text = cItemCategory.ItemTypeCode
                                txtItemTypeName.Text = cItemCategory.ItemTypeName
                                txtDescription.Text = cItemCategory.ItemTypeDescription
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsNPD
                            cAuditTrail.PICByItemType = Session("UserPK")
                            cAuditTrail.PICDateItemType = Date.Now
                            cAuditTrail.PageItemType = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Detail.aspx"
                            cAuditTrail.DescriptionItemType = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailItemType(strErrorMessage) Then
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBack.Click
        Response.Redirect("ItemCategory_View.aspx")
    End Sub
End Class