Imports System.IO
Imports ClsMaxfoss

Public Class UOM_Add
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

                            'BtnBrowseUOMConvertion.Attributes.Add("onclick", "javascript:return OpenPopupUOM('" & hfUOMConvertion.ClientID & "','" & txtUOMConvertion.ClientID & "')")
                            'txtUOMConvertion.Attributes.Add("readonly", "readonly")

                            'txtUOMConvertionValue.Text = 0

                            Dim cAuditTrail As New ClsPPIC
                            cAuditTrail.PICByUOM = Session("UserPK")
                            cAuditTrail.PICDateUOM = Date.Now
                            cAuditTrail.PageUOM = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                            cAuditTrail.DescriptionUOM = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailUOM(strErrorMessage) Then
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
        Response.Redirect("UOM_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtUOMCode.Text) Then
                strErrorMessage += "UOM Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtUOMName.Text) Then
                strErrorMessage += "UOM Name Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cUOM As New ClsPPIC
            cUOM.UOMCode = txtUOMCode.Text
            cUOM.UOMName = txtUOMName.Text

            'If txtUOMConvertionValue.Text = "" Then
            '    cUOM.UOMConversionValue = 0
            'Else
            '    cUOM.UOMConversionValue = txtUOMConvertionValue.Text
            'End If

            'If txtUOMConvertion.Text = "" Then
            '    cUOM.UOMConversion = 0
            'Else
            '    cUOM.UOMConversion = hfUOMConvertion.Value
            'End If

            cUOM.DescriptionUOM = txtDescription.Text
            cUOM.PICByUOM = Session("UserPK")
            cUOM.PICDateUOM = Date.Now
            If cUOM.CheckUOM(strErrorMessage) Then
                If cUOM.ResultUOM = 0 Then
                    If cUOM.CreateUOM(strErrorMessage) Then
                        Dim cAuditTrail As New ClsPPIC
                        cAuditTrail.TypeUOM = "Create New"
                        cAuditTrail.PICByUOM = Session("UserPK")
                        cAuditTrail.PICDateUOM = Date.Now
                        cAuditTrail.PageUOM = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                        cAuditTrail.DescriptionUOM = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtUOMCode.Text
                        If Not cAuditTrail.CreateActionTrailUOM(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("UOM_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("UOM Code Already Exist. Please Insert Different UOM Code.")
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