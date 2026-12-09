Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient
Public Class VehicleUsage_Edit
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

                            If String.IsNullOrEmpty(Session("UsageEdit.Pk")) Then
                                Response.Redirect("Vehicle_View.aspx")
                            End If
                            Dim PkId As String = Session("UsageEdit.Pk")

                            btnBrowseEmployee.Attributes.Add("onclick", "javascript:return OpenPopupEmployeeNew('" & hfEmployee.ClientID & "','" & txtNikusage.ClientID & "','" & txtemployeeusage.ClientID & "')")
                            txtNikusage.Attributes.Add("readonly", "readonly")
                            txtemployeeusage.Attributes.Add("readonly", "readonly")

                            'btnVehicle.Attributes.Add("onclick", "javascript:return OpenPopupVehicle('" & hfVehicle.ClientID & "','" & txtVehicle.ClientID & ",'" & txtStartKM.ClientID & "')")
                            'txtVehicle.Attributes.Add("readonly", "readonly")
                            'txtStartKM.Attributes.Add("readonly", "readonly")


                            btnVehicle.Attributes.Add("onclick", "javascript:return OpenPopupVehicle('" & hfVehicle.ClientID & "','" & txtVehicle.ClientID & "','" & txtStartKM.ClientID & "')")
                            txtVehicle.Attributes.Add("readonly", "readonly")
                            txtStartKM.Attributes.Add("readonly", "readonly")

                            btnDriver.Attributes.Add("onclick", "javascript:return OpenPopupDriver('" & hfDriver.ClientID & "','" & txtDriver.ClientID & "')")
                            txtDriver.Attributes.Add("readonly", "readonly")

                            Dim cVehicleUsage As New clsHRD
                            cVehicleUsage.PKVehicleUsage = PkId
                            If cVehicleUsage.RetrieveVehicleUsageByPK(strErrorMessage) Then
                                txtCode.Text = cVehicleUsage.UsageCode
                                txtbookingname.Text = cVehicleUsage.UsageName
                                hfEmployee.Value = cVehicleUsage.FKUsageEmployee
                                txtNikusage.Text = cVehicleUsage.EmployeeCodeUsage
                                txtemployeeusage.Text = cVehicleUsage.EmployeeUsage
                                txtdestination.Text = cVehicleUsage.Destination
                                txtPurpose.Text = cVehicleUsage.Purpose
                                hfVehicle.Value = cVehicleUsage.FkVehicle
                                txtVehicle.Text = cVehicleUsage.VehicleUsage
                                hfDriver.Value = cVehicleUsage.FkDriver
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
                            cAuditTrail.PageUsage = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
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

    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim datPlantoStartOvertime As DateTime
        Dim datPlantoEndOvertime As DateTime
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtCode.Text) Then
                strErrorMessage += "Booking Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtbookingname.Text) Then
                strErrorMessage += "Booking Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtPurpose.Text) Then
                strErrorMessage += "Purpose Must Be Filled In.<br />"

            End If

            If String.IsNullOrEmpty(txtdestination.Text) Then
                strErrorMessage += "Destination Must Be Filled In.<br />"

            End If

            If String.IsNullOrEmpty(txtVehicle.Text) Then
                strErrorMessage += "Vehicle Must Be Selected<br />"

            End If

            If String.IsNullOrEmpty(txtDriver.Text) Then
                strErrorMessage += "Driver Must Be Selected.<br />"

            End If

            If String.IsNullOrEmpty(txtStarttime.Text) Then
                strErrorMessage += "Leave Must Be Filled In.<br />"

            End If

            If String.IsNullOrEmpty(txtStartKM.Text) Then
                strErrorMessage += "Start KM. Must Be Filled In.<br />"

            End If

            If String.IsNullOrEmpty(txtEndTime.Text) Then
                strErrorMessage += "Arrived Must Be Filled In.<br />"

            End If

            'If String.IsNullOrEmpty(txtEndKM.Text) Then
            '    strErrorMessage += "End KM. Must Be Filled In.<br />"

            'End If

            If CInt(txtStartKM.Text) > CInt(txtEndKM.Text) Then
                strErrorMessage += "Start Km must Not be greater than End Km "
            End If



            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            If txtEndKM.Text = "" Then
                txtEndKM.Text = 0
            End If

            datPlantoStartOvertime = CDate(txtStarttime.Text)
            datPlantoEndOvertime = CDate(txtEndTime.Text)

            'If datPlantoStartOvertime > datPlantoEndOvertime Then
            '    strErrorMessage += "Start Overtime Plan Cannot be grater than End Overtime Plan.<br />"
            'End If

            'If datPlantoStartOvertime < DateTime.Now Then
            '    strErrorMessage += "Start Overtime Plan Cannot be less than now.<br />"
            'End If
            datPlantoStartOvertime = CDate(txtStarttime.Text & " " & tpStartTime.Hour & ":" & tpStartTime.Minute & ":00")
            datPlantoEndOvertime = CDate(txtEndTime.Text & " " & tpEndTime.Hour & ":" & tpEndTime.Minute & ":00")

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cVehicleUsage As New clsHRD
            cVehicleUsage.PKVehicleUsage = Session("UsageEdit.Pk")
            'cVehicleUsage.UsageCode = txtCode.Text
            cVehicleUsage.UsageName = txtbookingname.Text
            cVehicleUsage.FKUsageEmployee = hfEmployee.Value
            cVehicleUsage.Purpose = txtPurpose.Text
            cVehicleUsage.Destination = txtdestination.Text
            cVehicleUsage.FkVehicle = hfVehicle.Value
            cVehicleUsage.FkDriver = hfDriver.Value
            'cVehicleUsage.NoReg = txtNoReg.Text
            cVehicleUsage.Leave = datPlantoStartOvertime
            cVehicleUsage.Arrived = datPlantoEndOvertime
            cVehicleUsage.StartKM = txtStartKM.Text
            cVehicleUsage.EndKM = txtEndKM.Text
            cVehicleUsage.DescriptionVehicleUsage = txtDescription.Text
            cVehicleUsage.PICByUsage = Session("UserPK")
            'cVehicle.NoPol = txtNoPol.Text
            If cVehicleUsage.EditVehicleUsage(strErrorMessage) Then
                Dim cAuditTrail As New clsHRD
                cAuditTrail.TypeUsage = "Edit"
                cAuditTrail.PICByUsage = Session("UserPK")
                cAuditTrail.PICDateUsage = Date.Now
                cAuditTrail.PageUsage = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                cAuditTrail.DescriptionUsage = "Editing Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCode.Text
                If Not cAuditTrail.CreateAccessTrailUsage(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("VehicleUsage_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


End Class