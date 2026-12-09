Imports System.IO
Imports ClsMaxfoss
Public Class Driver_Delete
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
                            If String.IsNullOrEmpty(Session("DriverDelete.Code").ToString) Then
                                Response.Redirect("Driver_View.aspx")
                            End If
                            Dim PkId As String = Session("DriverDelete.Code")

                            Dim cDriver As New clsExpedisi
                            cDriver.PkDriver = PkId
                            If cDriver.RetrieveDriverbyPk(dsData, strErrorMessage) Then
                                txtDriverCode.Text = cDriver.DriverCode
                                hfEmployee.Value = cDriver.Fk_EmployeeDriver
                                txtEmployee.Text = cDriver.EmployeeName
                                txtDescription.Text = cDriver.DescriptionDriver.Replace("[newline]", Environment.NewLine)
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsExpedisi
                            cAuditTrail.PICByDriver = Session("UserPK")
                            cAuditTrail.PICDateDriver = Date.Now
                            cAuditTrail.PageDriver = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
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

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try
            Dim cDriver As New clsExpedisi
            cDriver.PkDriver = Session("DriverDelete.Code")
            cDriver.PICByDriver = Session("UserPK")
            If cDriver.RemoveDriver(strErrorMessage) Then
                Dim cAuditTrail As New ClsExpedisi
                cAuditTrail.TypeDriver = "Delete"
                cAuditTrail.PICByDriver = Session("UserPK")
                cAuditTrail.PICDateDriver = Date.Now
                cAuditTrail.PageDriver = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                cAuditTrail.DescriptionDriver = "Deleting Page" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtDriverCode.Text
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("Driver_View.aspx")
    End Sub
End Class