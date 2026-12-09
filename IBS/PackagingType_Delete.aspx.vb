Imports System.IO
Imports ClsMaxfoss
Public Class PackagingType_Delete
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
                            If String.IsNullOrEmpty(Session("PackagingTypeDelete.Code").ToString) Then
                                Response.Redirect("PackagingType_View.aspx")
                            End If
                            Dim PkId As String = Session("PackagingTypeDelete.Code")

                            Dim cPackagingType As New ClsNPD
                            cPackagingType.Pk_MsPackagingType = PkId
                            If cPackagingType.RetrievePackagingTypebypk(strErrorMessage) Then
                                txtPackagingTypeCode.Text = cPackagingType.PackagingTypeCode
                                txtPackagingTypeName.Text = cPackagingType.PackagingTypeName
                                txtDescription.Text = cPackagingType.DescriptionPackagingType
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsNPD
                            cAuditTrail.PICByPackagingType = Session("UserPk")
                            cAuditTrail.PICDatePackagingType = Date.Now
                            cAuditTrail.PagePackagingType = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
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

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try
            Dim cPackagingType As New ClsNPD
            cPackagingType.Pk_MsPackagingType = Session("PackagingTypeDelete.Code")
            cPackagingType.PICByPackagingType = Session("UserPK")
            cPackagingType.PICDatePackagingType = Date.Now
            cPackagingType.PackagingTypeName = txtPackagingTypeName.Text
            cPackagingType.DescriptionPackagingType = txtDescription.Text
            If cPackagingType.RemovePackagingType(strErrorMessage) Then
                Dim cAuditTrail As New ClsNPD
                cAuditTrail.TypePackagingType = "Delete"
                cAuditTrail.PICByPackagingType = Session("UserPK")
                cAuditTrail.PICDatePackagingType = Date.Now
                cAuditTrail.PagePackagingType = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                cAuditTrail.DescriptionPackagingType = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtPackagingTypeCode.Text
                If Not cAuditTrail.CreateActionTrailPackagingType(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("PackagingType_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("PackagingType_View.aspx")
    End Sub
End Class