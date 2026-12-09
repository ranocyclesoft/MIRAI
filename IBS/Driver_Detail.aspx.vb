Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Public Class Driver_Detail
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
                            If String.IsNullOrEmpty(Session("DriverDetail.Code")) Then
                                Response.Redirect("Driver_View.aspx")
                            End If
                            Dim PkId As String = Session("DriverDetail.Code")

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

                            Dim cAuditTrail As New clsExpedisi
                            cAuditTrail.PICByDriver = Session("UserPK")
                            cAuditTrail.PICDateDriver = Date.Now
                            cAuditTrail.PageDriver = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Detail.aspx"
                            cAuditTrail.DescriptionDriver = "Accessing Page" & Path.GetFileName(Request.PhysicalPath)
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBack.Click
        Response.Redirect("Driver_View.aspx")
    End Sub
End Class