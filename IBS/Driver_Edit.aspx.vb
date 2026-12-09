Imports System.IO
Imports ClsMaxfoss
Public Class Driver_Edit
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

                            btnBrowseEmployee.Attributes.Add("onclick", "javascript:return OpenPopupEmployeeName('" & hfEmployee.ClientID & "','" & txtEmployee.ClientID & "')")
                            txtEmployee.Attributes.Add("readonly", "readonly")

                            If String.IsNullOrEmpty(Session("DriverEdit.Code").ToString) Then
                                Response.Redirect("Driver_View.aspx")
                            End If

                            Dim PkId As String = Session("DriverEdit.Code")

                            Dim cDriver As New clsExpedisi
                            cDriver.PkDriver = PkId
                            If cDriver.RetrieveDriverbyPk(dsData, strErrorMessage) Then
                                txtDriverCode.Text = cDriver.DriverCode
                                hfEmployee.Value = cDriver.Fk_EmployeeDriver
                                txtEmployee.Text = cDriver.EmployeeName
                                txtDescription.Text = cDriver.DescriptionDriver
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsExpedisi
                            cAuditTrail.PICByDriver = Session("UserPK")
                            cAuditTrail.PICDateDriver = Date.Now
                            cAuditTrail.PageDriver = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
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

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""

            If String.IsNullOrEmpty(txtDriverCode.Text) Then
                strErrorMessage += "Driver Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtEmployee.Text) Then
                strErrorMessage += "Driver Name Selected Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cDriver As New clsExpedisi
            cDriver.PkDriver = Session("DriverEdit.Code")
            cDriver.Fk_EmployeeDriver = hfEmployee.Value
            cDriver.DescriptionDriver = txtDescription.Text
            cDriver.PICByDriver = Session("UserPK")
            cDriver.PICDateDriver = Date.Now
            If cDriver.EditDriver(strErrorMessage) Then
                Dim cAuditTrail As New clsExpedisi
                cAuditTrail.TypeDriver = "Edit"
                cAuditTrail.PICByDriver = Session("UserPK")
                cAuditTrail.PICDateDriver = Date.Now
                cAuditTrail.PageDriver = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                cAuditTrail.DescriptionDriver = "Edit Page" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "With Reference Code" & txtDriverCode.Text
                If Not cAuditTrail.CreateActionTrailDriver(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("Driver_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class