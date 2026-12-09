Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient
Public Class VehicleUsage_Delete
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

                            If String.IsNullOrEmpty(Session("UsageDelete.Pk")) Then
                                Response.Redirect("Vehicle_View.aspx")
                            End If
                            Dim PkId As String = Session("UsageDelete.Pk")

                            Dim cVehicleUsage As New clsHRD
                            cVehicleUsage.PKVehicleUsage = PkId
                            If cVehicleUsage.RetrieveVehicleUsageByPK(strErrorMessage) Then
                                txtCode.Text = cVehicleUsage.UsageCode
                                txtDate.Text = cVehicleUsage.UsageName
                                txtNikUsage.Text = cVehicleUsage.EmployeeCodeUsage
                                txtemployee.Text = cVehicleUsage.EmployeeUsage
                                txtdestination.Text = cVehicleUsage.Destination
                                txtPurpose.Text = cVehicleUsage.Purpose
                                txtVehicle.Text = cVehicleUsage.VehicleUsage
                                txtDriver.Text = cVehicleUsage.DriverUsage
                                'txtNoReg.Text = cVehicleUsage.NoReg
                                txtStarttime.Text = cVehicleUsage.Leave.ToString("dd-MMM-yyyy")
                                'tpStartTime.SetTime(Hour(Convert.ToDateTime(cVehicleUsage.LeaveUsage)), Minute(Convert.ToDateTime(cVehicleUsage.LeaveUsage)), Second(Convert.ToDateTime(cVehicleUsage.LeaveUsage)))
                                txtStartKM.Text = cVehicleUsage.StartKM
                                txtEndTime.Text = cVehicleUsage.Arrived.ToString("dd-MMM-yyyy")
                                tpStartTime.Hour = cVehicleUsage.Leave.ToString("HH")
                                tpStartTime.Minute = cVehicleUsage.Leave.ToString("mm")
                                tpEndTime.Hour = cVehicleUsage.Arrived.ToString("HH")
                                tpEndTime.Minute = cVehicleUsage.Arrived.ToString("mm")
                                'Dim EndTime As DateTime
                                'Dim Jam As Integer
                                'EndTime = Convert.ToDateTime(cVehicleUsage.ArrivedUsage)
                                'Jam = Hour(EndTime)
                                'tpEndTime.SetTime(Jam, Jam, Jam)

                                txtEndKM.Text = cVehicleUsage.EndKM
                                txtDescription.Text = cVehicleUsage.DescriptionVehicleUsage.Replace("[newline]", Environment.NewLine)
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICByUsage = Session("UserPK")
                            cAuditTrail.PICDateUsage = Date.Now
                            cAuditTrail.PageUsage = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                            cAuditTrail.DescriptionUsage = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailUsage(strErrorMessage) Then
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
    Protected Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Response.Redirect("VehicleUsage_View.aspx")
    End Sub
    Protected Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            Dim cVehicleUsage As New clsHRD
            cVehicleUsage.PKVehicleUsage = Session("UsageDelete.Pk")
            cVehicleUsage.UsageCode = txtCode.Text
            cVehicleUsage.DescriptionVehicleUsage = txtDescription.Text.Replace("[newline]", Environment.NewLine)
            cVehicleUsage.PICByUsage = Session("UserPK")
            cVehicleUsage.PICDateUsage = Date.Now
            If cVehicleUsage.CheckVehicleUsage(strErrorMessage) Then
                If cVehicleUsage.RemoveVehicleUsage(strErrorMessage) Then
                    Dim cAuditTrail As New clsHRD
                    cAuditTrail.TypeUsage = "Delete"
                    cAuditTrail.PICByUsage = Session("UserPK")
                    cAuditTrail.PICDateUsage = Date.Now
                    cAuditTrail.PageUsage = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                    cAuditTrail.DescriptionVehicleUsage = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCode.Text
                    If Not cAuditTrail.CreateActionTrailUsage(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If

                    Response.Redirect("VehicleUsage_View.aspx")
                Else
                    Throw New Exception(strErrorMessage)
                End If
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class