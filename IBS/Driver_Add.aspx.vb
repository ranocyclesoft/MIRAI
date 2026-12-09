Imports System.IO
Imports ClsMaxfoss

Public Class Driver_Add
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

                            btnBrowseEmployee.Attributes.Add("onclick", "javascript:return OpenPopupEmployeeName('" & hfEmployee.ClientID & "','" & txtEmployee.ClientID & "')")
                            txtEmployee.Attributes.Add("readonly", "readonly")

                            Dim cAuditTrail As New clsExpedisi
                            cAuditTrail.PICByDriver = Session("UserPK")
                            cAuditTrail.PICDateDriver = Date.Now
                            cAuditTrail.PageDriver = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                            cAuditTrail.DescriptionDriver = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailDriver(strErrorMessage) Then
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
        Response.Redirect("Driver_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""

            If String.IsNullOrEmpty(txtDriverCode.Text) Then
                strErrorMessage += "Driver Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtEmployee.Text) Then
                strErrorMessage += "Driver Name Must Be Selected.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cDriver As New clsExpedisi
            cDriver.DriverCode = txtDriverCode.Text
            cDriver.Fk_EmployeeDriver = hfEmployee.Value
            cDriver.DescriptionDriver = txtDescription.Text
            cDriver.PICByDriver = Session("UserPK")
            cDriver.PICDateDriver = Date.Now
            If cDriver.CheckDriver(strErrorMessage) Then
                If cDriver.ResultDriver = 0 Then
                    If cDriver.CreateDriver(strErrorMessage) Then
                        Dim cAuditTrail As New clsExpedisi
                        cAuditTrail.TypeDriver = "Create New"
                        cAuditTrail.PICByDriver = Session("UserPK")
                        cAuditTrail.PICDateDriver = Date.Now
                        cAuditTrail.PageDriver = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                        cAuditTrail.DescriptionDriver = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtDriverCode.Text
                        If Not cAuditTrail.CreateActionTrailDriver(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("Driver_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Driver Code Already Exist. Please Insert Different Driver Code.")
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