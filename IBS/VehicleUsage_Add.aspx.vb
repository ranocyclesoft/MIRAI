Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Public Class VehicleUsage_Add
    Inherits System.Web.UI.Page
    'Private logger As NLog.Logger = NLog.LogManager.GetCurrentClassLogger()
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

                            tpStartTime.Hour = TimeOfDay.Hour
                            tpEndTime.Hour = TimeOfDay.Hour
                            tpStartTime.Minute = TimeOfDay.Minute
                            tpEndTime.Minute = TimeOfDay.Minute


                            txtStarttime.Text = DateTime.Now.ToString("dd-MMM-yyyy")
                            txtStarttime.Attributes.Add("readonly", "readonly")

                            txtEndTime.Text = DateTime.Now.ToString("dd-MMM-yyyy")
                            txtEndTime.Attributes.Add("readonly", "readonly")

                            btnBrowseEmployee.Attributes.Add("onclick", "javascript:return OpenPopupEmployeeNew('" & hfEmployee.ClientID & "','" & txtNikusage.ClientID & "','" & txtemployeeusage.ClientID & "')")
                            txtNikusage.Attributes.Add("readonly", "readonly")
                            txtemployeeusage.Attributes.Add("readonly", "readonly")

                            btnVehicle.Attributes.Add("onclick", "javascript:return OpenPopupVehicle('" & hfVehicle.ClientID & "','" & txtVehicle.ClientID & "','" & txtStartKM.ClientID & "')")
                            txtVehicle.Attributes.Add("readonly", "readonly")
                            txtStartKM.Attributes.Add("readonly", "readonly")



                            btnDriver.Attributes.Add("onclick", "javascript:return OpenPopupDriver('" & hfDriver.ClientID & "','" & txtDriver.ClientID & "')")
                            txtDriver.Attributes.Add("readonly", "readonly")


                            'lblTime.Text = Format(TimeOfDay)
                            'lblTime1.Text = Format(TimeOfDay)

                            'txtDate.Text = Date.Now.ToString("dd-MMM-yyyy")

                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICByUsage = Session("UserPK")
                            cAuditTrail.PICDateUsage = Date.Now
                            cAuditTrail.PageUsage = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("VehicleUsage_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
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
            If String.IsNullOrEmpty(txtNikusage.Text) Then
                strErrorMessage += "NIK Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtdestination.Text) Then
                strErrorMessage += "Destination Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtPurpose.Text) Then
                strErrorMessage += "Purpose Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtVehicle.Text) Then
                strErrorMessage += "Vehicle Code Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtDriver.Text) Then
                strErrorMessage += "Driver Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtStarttime.Text) Then
                strErrorMessage += "Leave Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtEndTime.Text) Then
                strErrorMessage += "Arrived Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtStartKM.Text) Then
                strErrorMessage += "Start KM. Must Be Filled In.<br />"
            End If


            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If
            If txtEndKM.Text = "" Then
                txtEndKM.Text = 0
            End If

            If CDate(txtStarttime.Text) > CDate(txtEndTime.Text) Then
                strErrorMessage += "Arrieved Date Cannot Be Smaller Than Leave Date.<br />"
            End If

            'If CInt(txtStartKM.Text) > CInt(txtEndKM.Text) Then
            '    strErrorMessage += "Start KM Plan Cannot Be Grater Than End KM Plan.<br />"
            'End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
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
            cVehicleUsage.UsageCode = txtCode.Text
            cVehicleUsage.UsageName = txtbookingname.Text
            cVehicleUsage.FKUsageEmployee = hfEmployee.Value
            'cVehicleUsage.EmployeeUsage = txtemployeeusage.Text
            cVehicleUsage.Purpose = txtPurpose.Text
            cVehicleUsage.Destination = txtdestination.Text
            cVehicleUsage.FkVehicle = hfVehicle.Value
            cVehicleUsage.FkDriver = hfDriver.Value
            'cVehicleUsage.NoReg = txtNoReg.Text
            cVehicleUsage.Leave = datPlantoStartOvertime
            cVehicleUsage.Arrived = datPlantoEndOvertime
            cVehicleUsage.StartKM = txtStartKM.Text
            'If txtEndKM.Text = "" Then
            'Else
            '    cVehicleUsage.EndKM = txtEndKM.Text = txtEndKM.Text
            'End If
            cVehicleUsage.EndKM = txtEndKM.Text
            cVehicleUsage.DescriptionVehicleUsage = txtDescription.Text
            cVehicleUsage.PICByUsage = Session("UserPK")

            If cVehicleUsage.CheckVehicleUsage(strErrorMessage) Then
                If cVehicleUsage.ResultUsage = 0 Then
                    If cVehicleUsage.CreateVehicleUsage(strErrorMessage) Then
                        Dim cAuditTrail As New clsHRD
                        cAuditTrail.TypeUsage = "Create New"
                        cAuditTrail.PICByUsage = Session("UserPK")
                        cAuditTrail.PICDateUsage = Date.Now
                        cAuditTrail.PageUsage = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                        cAuditTrail.DescriptionUsage = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCode.Text
                        If Not cAuditTrail.CreateAccessTrailUsage(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("VehicleUsage_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Booking Code Already Exist. Please Insert Different Application Code")
                End If
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    'Protected Sub txtVehicle_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtVehicle.TextChanged
    '    GetStartKM()
    '    'Try
    '    '    Dim conGetPos As New SqlConnection(ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString)
    '    '    Dim cmdGetPos As New SqlCommand
    '    '    'Dim Username As String = Session("Username")
    '    '    cmdGetPos.Parameters.Add("@PkVehicle", SqlDbType.VarChar, 50).Value = hfVehicle.Value
    '    '    cmdGetPos.CommandType = CommandType.Text
    '    '    cmdGetPos.CommandText = "EXEC HRD_Vehicle_GetStartKM @PkVehicle"
    '    '    cmdGetPos.Connection = conGetPos
    '    '    Dim sdaGetPos As New SqlDataAdapter(cmdGetPos)
    '    '    Dim dtGetPos As New DataTable()
    '    '    sdaGetPos.Fill(dtGetPos)
    '    '    txtStartKM.Text = dtGetPos.Rows(0)("StartKM").ToString()
    '    '    txtStartKM.Text = FormatNumber(txtStartKM.Text, 0)
    '    '    conGetPos.Close()

    '    'Catch ex As Exception
    '    '    cvErrorMessage.IsValid = False
    '    '    cvErrorMessage.ErrorMessage = ex.Message
    '    'End Try
    'End Sub
    'Private Sub GetStartKM()
    '    Try
    '        Dim conGetPos As New SqlConnection(ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString)
    '        Dim cmdGetPos As New SqlCommand
    '        'Dim Username As String = Session("Username")
    '        cmdGetPos.Parameters.Add("@PkVehicle", SqlDbType.VarChar, 50).Value = hfVehicle.Value
    '        cmdGetPos.CommandType = CommandType.Text
    '        cmdGetPos.CommandText = "EXEC HRD_Vehicle_GetStartKM @PkVehicle"
    '        cmdGetPos.Connection = conGetPos
    '        Dim sdaGetPos As New SqlDataAdapter(cmdGetPos)
    '        Dim dtGetPos As New DataTable()
    '        sdaGetPos.Fill(dtGetPos)
    '        txtStartKM.Text = dtGetPos.Rows(0)("StartKM").ToString()
    '        txtStartKM.Text = FormatNumber(txtStartKM.Text, 0)
    '        conGetPos.Close()

    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try

    'End Sub
End Class