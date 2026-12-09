Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Partial Public Class PackagingType_New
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
                            cAuditTrail.PICByPackagingType = Session("UserPK")
                            cAuditTrail.PICDatePackagingType = Date.Now
                            cAuditTrail.PagePackagingType = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                            cAuditTrail.DescriptionPackagingType = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailPackagingType(strErrorMessage) Then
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
        Response.Redirect("PackagingType_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtPackagingTypeName.Text) Then
                strErrorMessage += "PackagingType Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtPackagingTypeCode.Text) Then
                strErrorMessage += "PackagingType Code Must Be Filled In.<br />"

            End If


            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim strSalt As String = Guid.NewGuid.ToString()
            Dim cPackagingType As New ClsNPD
            cPackagingType.PackagingTypeCode = txtPackagingTypeCode.Text
            cPackagingType.PackagingTypeName = txtPackagingTypeName.Text
            cPackagingType.DescriptionPackagingType = txtPackagingTypeDescription.Text
            cPackagingType.PICByPackagingType = Session("UserPK")
            cPackagingType.PICDatePackagingType = Date.Now
            If cPackagingType.CheckPackagingType(strErrorMessage) Then
                If cPackagingType.ResultPackagingType = 0 Then
                    If cPackagingType.CreatePackagingType(strErrorMessage) Then
                        Dim cAuditTrail As New ClsNPD
                        cAuditTrail.TypePackagingType = "Create New"
                        cAuditTrail.PICByPackagingType = Session("UserPK")
                        cAuditTrail.PICDatePackagingType = Date.Now
                        cAuditTrail.PagePackagingType = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                        cAuditTrail.DescriptionPackagingType = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtPackagingTypeCode.Text
                        If Not cAuditTrail.CreateActionTrailPackagingType(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("PackagingType_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("PackagingType Code Already Exist. Please Insert Different PackagingType Code.")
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