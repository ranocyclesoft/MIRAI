Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Partial Public Class ItemCategory_New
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

                            Dim cAuditTrail As New ClsNPD
                            cAuditTrail.PICByItemType = Session("UserPK")
                            cAuditTrail.PICDateItemType = Date.Now
                            cAuditTrail.PageItemType = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("ItemCategory_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtItemTypeName.Text) Then
                strErrorMessage += "Item Category Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtItemTypeCode.Text) Then
                strErrorMessage += "Item Category Code Must Be Filled In.<br />"

            End If


            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cItemCategory As New ClsNPD
            cItemCategory.ItemTypeCode = txtItemTypeCode.Text
            cItemCategory.ItemTypeName = txtItemTypeName.Text
            cItemCategory.ItemTypeDescription = txtItemTypeDescription.Text
            cItemCategory.PICByItemType = Session("UserPK")
            cItemCategory.PICDateItemType = Date.Now
            If cItemCategory.CheckItemType(strErrorMessage) Then
                If cItemCategory.ResultItemType = 0 Then
                    If cItemCategory.CreateItemType(strErrorMessage) Then
                        Dim cAuditTrail As New ClsNPD
                        cAuditTrail.TypeItemType = "Create New"
                        cAuditTrail.PICByItemType = Session("UserPK")
                        cAuditTrail.PICDateItemType = Date.Now
                        cAuditTrail.PageItemType = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                        cAuditTrail.DescriptionItemType = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtItemTypeCode.Text
                        If Not cAuditTrail.CreateActionTrailItemType(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("ItemCategory_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Item Category Code Already Exist. Please Insert Different Item Category Code.")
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