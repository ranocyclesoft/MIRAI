Imports System.Data
Imports System.IO

Partial Public Class ServiceType_Edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isEdit_GroupAccess") Then
                        Response.Redirect("home.aspx")


                    End If
                Next
                If Not Page.IsPostBack Then
                    If String.IsNullOrEmpty(Session("ServiceTypeEdit.Pk").ToString) Then
                        Response.Redirect("ServiceType_View.aspx")
                    End If
                    Dim PkId As String = Session("ServiceTypeEdit.Pk")

                    Dim cServiceType As New ClsMaxfoss.clsServiceType
                    cServiceType.Pk = PkId
                    If cServiceType.RetrieveServiceTypes(dsData, strErrorMessage) Then
                        txtServiceTypeCode.Text = cServiceType.ServiceTypeCode
                        txtServiceTypeName.Text = cServiceType.ServiceTypeName
                        txtDescription.Text = cServiceType.Description.Replace("[newline]", Environment.NewLine)

                    Else
                        Throw New Exception(strErrorMessage)
                    End If

                    Dim cAuditTrail As New ClsMaxfoss.clsServiceType
                    cAuditTrail.PIC = Session("UserPK")
                    cAuditTrail.PICDate = Date.Now
                    cAuditTrail.Type = "Edit File"
                    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx"
                    cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                    If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If
                End If
            Else
                Response.Redirect("default.aspx")
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("ServiceType_View.aspx")
    End Sub

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtServiceTypeCode.Text) Then
                strErrorMessage += "ServiceType Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtServiceTypeName.Text) Then
                strErrorMessage += "ServiceType Name Must Be Filled In.<br />"
            End If


            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cServiceType As New ClsMaxfoss.clsServiceType
            cServiceType.Pk = Session("ServiceTypeEdit.Pk")
            cServiceType.ServiceTypeCode = txtServiceTypeCode.Text
            cServiceType.ServiceTypeName = txtServiceTypeName.Text
            cServiceType.Description = txtDescription.Text.Replace("[newline]", Environment.NewLine)

            cServiceType.PIC = Session("UserPK")
            cServiceType.PICDate = Date.Now
            'If cServiceType.CheckServiceType(strErrorMessage) Then
            '    If cServiceType.Result = cServiceType.Pk Or cServiceType.Result = 0 Then
            If cServiceType.EditServiceType(strErrorMessage) Then
                Dim cAuditTrail As New ClsMaxfoss.ClsServiceType
                cAuditTrail.Type = "Edit"
                cAuditTrail.PIC = Session("UserPK")
                cAuditTrail.PICDate = Date.Now
                cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx"
                cAuditTrail.Description = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtServiceTypeCode.Text
                If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("ServiceType_View.aspx")
                Else
                Throw New Exception("ServiceType Code Already Exist. Please Insert Different ServiceType Code.")
                End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub



End Class