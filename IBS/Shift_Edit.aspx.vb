Imports System.IO
Imports ClsMaxfoss
Imports System.Data
Imports System.Data.SqlClient
Imports System.Globalization

Public Class Shift_Edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim calendar As System.Globalization.Calendar = New System.Globalization.GregorianCalendar
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isEdit_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("Shift_Edit.Pk").ToString) Then
                                Response.Redirect("Shift_View.aspx")
                            End If
                            Dim PkId As String = Session("Shift_Edit.Pk")

                            Dim cShift As New clsHRD
                            cShift.PKShift = PkId
                            If cShift.RetrieveShifts(dsData, strErrorMessage) Then
                                txtshiftcode.Text = cShift.ShiftCode
                                txtShiftName.Text = cShift.ShiftType
                                'txtStarttime.Text = cShift.ShiftStartTime.ToString("dd-MMM-yyyy")
                                'txtEndTime.Text = cShift.ShiftEndTime.ToString("dd-MMM-yyyy")
                                tpStartTime.Hour = cShift.ShiftStart.ToString("hh")
                                tpStartTime.Minute = cShift.ShiftStart.ToString("mm")
                                tpEndTime.Hour = cShift.ShiftEnd.ToString("hh")
                                tpEndTime.Minute = cShift.ShiftEnd.ToString("mm")
                                'If cVehicle.ShiftStartTime.ToString("tt") = "AM" Then
                                '    tpStartTime.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.AM
                                'Else
                                '    tpStartTime.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.PM
                                'End If

                                'If cVehicle.ShiftStartTime.ToString("tt") = "PM" Then
                                '    tpStartTime.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.AM
                                'Else
                                '    tpStartTime.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.PM
                                'End If

                                'If cVehicle.ShiftEndTime.ToString("tt") = "AM" Then
                                '    tpEndTime.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.AM
                                'Else
                                '    tpEndTime.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.PM
                                'End If

                                'If cVehicle.ShiftEndTime.ToString("tt") = "PM" Then
                                '    tpEndTime.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.AM
                                'Else
                                '    tpEndTime.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.PM
                                'End If
                                txtDescription.Text = cShift.DescriptionShift.Replace("[newline]", Environment.NewLine)

                                Dim dsWorkingDays As New DataSet
                                If cShift.RetrieveWorkShiftDetailWorkingDays(dsWorkingDays, Date.Now.ToString("MMyyyy"), strErrorMessage) Then
                                    ViewState("WorkingDays") = ""
                                    Dim dtWorkingDays As DataTable = dsWorkingDays.Tables(0)
                                    ViewState("WorkingDays") = dtWorkingDays
                                    If dtWorkingDays.Rows.Count = 0 Then
                                        clearGridWorkingDays()
                                    Else
                                        Dim fullMonthName As String
                                        Dim monthnumber As String = dtWorkingDays.Rows(0).Item(1).ToString.Substring(0, 2)
                                        Dim column As Int16 = 0
                                        gvWorkingDays.ShowFooter = False
                                        For Each col As DataControlField In gvWorkingDays.Columns
                                            If col.HeaderText = "" And column = 32 Then
                                                col.Visible = False
                                            End If
                                            column = Convert.ToInt16(IIf(String.IsNullOrEmpty(col.HeaderText), "0", col.HeaderText)) + 1
                                        Next

                                        fullMonthName = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(monthnumber).Substring(0, 3)
                                        txtWorkingDays.Text = fullMonthName + "-" + dtWorkingDays.Rows(0).Item(1).ToString.Substring(2, 4)

                                        gvWorkingDays.DataSource = dtWorkingDays
                                        gvWorkingDays.DataBind()

                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If
                            Else
                                Throw New Exception(strErrorMessage)
                            End If




                            'txtDescription.Text = cVehicle.DescriptionShift.Replace("[newline]", Environment.NewLine)
                            'Else
                            '    Throw New Exception(strErrorMessage)
                        End If

                        Dim cAuditTrail As New clsHRD
                        cAuditTrail.PICByShift = Session("ShiftPK")
                        cAuditTrail.PICDateShift = Date.Now
                        cAuditTrail.PageShift = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                        cAuditTrail.DescriptionShift = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                        If Not cAuditTrail.CreateAccessTrailShift(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If
                    End If
                    'End If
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
        Response.Redirect("Shift_View.aspx")
    End Sub

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Dim datPlantoStartShift As DateTime
        Dim datPlantoEndShift As DateTime
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtshiftcode.Text) Then
                strErrorMessage += "Shift Code Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            'datPlantoStartShift = CDate(txtStarttime.Text)
            'datPlantoEndShift = CDate(txtEndTime.Text)

            ''If datPlantoStartOvertime > datPlantoEndOvertime Then
            ''    strErrorMessage += "Start Overtime Plan Cannot be grater than End Overtime Plan.<br />"
            ''End If

            ''If datPlantoStartOvertime < DateTime.Now Then
            ''    strErrorMessage += "Start Overtime Plan Cannot be less than now.<br />"
            ''End If
            'datPlantoStartShift = CDate(txtStarttime.Text & " " & tpStartTime.Hour & ":" & tpStartTime.Minute & ":00")
            'datPlantoEndShift = CDate(txtEndTime.Text & " " & tpEndTime.Hour & ":" & tpEndTime.Minute & ":00")

            'Dim bolPlantoStartOvertime As Boolean = (datPlantoStartShift.DayOfWeek = DayOfWeek.Saturday Or datPlantoStartShift.DayOfWeek = DayOfWeek.Sunday)
            'Dim bolPlantoEndOvertime As Boolean = (datPlantoEndShift.DayOfWeek = DayOfWeek.Saturday Or datPlantoEndShift.DayOfWeek = DayOfWeek.Sunday)

            'Dim bolPlanToStartIsHoliday As Boolean = GetHoliday(CDate(txtStarttime.Text))
            'Dim bolPlanToEndIsHoliday As Boolean = GetHoliday(CDate(txtEndTime.Text))

            'Dim intervalDayStartAndEnd As Integer = DateDiff(DateInterval.Day, CDate(txtStarttime.Text), CDate(txtEndTime.Text))

            'If bolPlantoStartOvertime = False And bolPlantoEndOvertime = False Then
            '    If bolPlanToStartIsHoliday = False And bolPlanToEndIsHoliday = False Then
            '        If intervalDayStartAndEnd <= 1 Then
            '            If (datPlantoEndOvertime > CDate(txtStarttime.Text & " 08:30") And datPlantoStartOvertime < CDate(txtStarttime.Text & " 17:30")) Or (datPlantoEndOvertime > CDate(txtEndTime.Text & " 08:30") And datPlantoStartOvertime < CDate(txtEndTime.Text & " 17:30")) Then
            '                strErrorMessage += "Overtime Cannot be submitted during office hours.<br />"
            '            End If
            '        Else
            '            strErrorMessage += "Overtime Cannot be submitted during office hours.<br />"
            '        End If
            '    ElseIf bolPlanToStartIsHoliday = True And bolPlanToEndIsHoliday = False Then
            '        If intervalDayStartAndEnd <= 1 Then
            '            If datPlantoEndOvertime > CDate(txtEndTime.Text & " 08:30") Then
            '                strErrorMessage += "Overtime Cannot be submitted during office hours.<br />"
            '            End If
            '        Else
            '            strErrorMessage += "Overtime Cannot be submitted during office hours.<br />"
            '        End If
            '    ElseIf bolPlanToStartIsHoliday = False And bolPlanToEndIsHoliday = True Then
            '        If intervalDayStartAndEnd <= 1 Then
            '            If datPlantoStartOvertime < CDate(txtStarttime.Text & " 17:30") Then
            '                strErrorMessage += "Overtime Cannot be submitted during office hours.<br />"
            '            End If
            '        Else
            '            strErrorMessage += "Overtime Cannot be submitted during office hours.<br />"
            '        End If
            '    End If
            'ElseIf bolPlantoStartOvertime = True And bolPlantoEndOvertime = False Then
            '    If bolPlanToEndIsHoliday = False Then
            '        If intervalDayStartAndEnd <= 1 Then
            '            If datPlantoEndOvertime > CDate(txtEndTime.Text & " 08:30") Then
            '                strErrorMessage += "Overtime Cannot be submitted during office hours.<br />"
            '            End If
            '        Else
            '            strErrorMessage += "Overtime Cannot be submitted during office hours.<br />"
            '        End If
            '    End If
            'ElseIf bolPlantoStartOvertime = False And bolPlantoEndOvertime = True Then
            '    If bolPlanToStartIsHoliday = False Then
            '        If intervalDayStartAndEnd <= 1 Then
            '            If datPlantoStartOvertime < CDate(txtStarttime.Text & " 17:30") Then
            '                strErrorMessage += "Overtime Cannot be submitted during office hours.<br />"
            '            End If
            '        Else
            '            strErrorMessage += "Overtime Cannot be submitted during office hours.<br />"
            '        End If
            '    End If
            'Else
            'End If

            Dim cShift As New clsHRD
            cShift.PKShift = Session("Shift_Edit.Pk")
            'cShift.ShiftCode = txtshiftcode.Text
            cShift.ShiftType = txtShiftName.Text
            cShift.ShiftStartTime = tpStartTime.Hour.ToString & ":" & tpStartTime.Minute.ToString
            cShift.ShiftEndTime = tpEndTime.Hour.ToString & ":" & tpEndTime.Minute.ToString
            'If cShift.ShiftStartTime.ToString("tt") = "AM" Then
            '    tpStartTime.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.AM
            'Else
            '    tpStartTime.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.PM
            'End If

            'If cShift.ShiftStartTime.ToString("tt") = "PM" Then
            '    tpStartTime.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.AM
            'Else
            '    tpStartTime.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.PM
            'End If

            'If cShift.ShiftEndTime.ToString("tt") = "PM" Then
            '    tpEndTime.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.AM
            'Else
            '    tpEndTime.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.PM
            'End If

            'If cShift.ShiftEndTime.ToString("tt") = "AM" Then
            '    tpEndTime.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.AM
            'Else
            '    tpEndTime.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.PM
            'End If
            cShift.DescriptionShift = txtDescription.Text.Replace(Environment.NewLine, "[newline]")

            cShift.PICByShift = Session("UserPK")
            cShift.PICDateShift = Date.Now
            cShift.dtWorkingDays = ViewState("WorkingDays")
            Dim monthname As String = txtWorkingDays.Text.Substring(0, 3)
            Dim monthNumber As Integer = DateTime.ParseExact(monthname, "MMM", CultureInfo.CurrentCulture).Month
            cShift.WorkingMonth = monthNumber.ToString() + txtWorkingDays.Text.Substring(4, 4)
            'If cVehicle.CheckShift(strErrorMessage) Then
            '    If cVehicle.ResultShift = cVehicle.ResultShift = 0 Then
            If cShift.EditShift(strErrorMessage) And cShift.CreateWorkShift_Workingdays(strErrorMessage) Then
                Dim cAuditTrail As New clsHRD
                cAuditTrail.TypeShift = "Edit"
                cAuditTrail.PICByShift = Session("UserPK")
                cAuditTrail.PICDateShift = Date.Now
                cAuditTrail.PageShift = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                cAuditTrail.DescriptionShift = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtshiftcode.Text
                If Not cAuditTrail.CreateActionTrailShift(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("Shift_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            '    Else
            'Throw New Exception("Shift Code Already Exist. Please Insert Different Shift Code.")
            '    End If
            'Else
            'Throw New Exception(strErrorMessage)
            'End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Public Function GetHoliday(ByVal datDate As DateTime) As Boolean
        Dim SqlConn As New SqlConnection(ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Dim Result As Integer = 0

        SqlConn.Open()
        SqlCmd.Parameters.Add("@date", SqlDbType.DateTime).Value = datDate
        SqlCmd.CommandType = CommandType.Text
        SqlCmd.CommandText = "Shift_GetHoliday @date"
        SqlCmd.Connection = SqlConn
        SqlDr = SqlCmd.ExecuteReader

        While SqlDr.Read
            If Not IsDBNull(SqlDr("Result")) Then Result = SqlDr("Result")
        End While
        SqlConn.Close()
        If Result = 0 Then
            Return False
        Else
            Return True
        End If
    End Function
    Protected Sub gvWorkingDays_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gvWorkingDays.PageIndex = e.NewPageIndex
        gvWorkingDays.DataSource = ViewState("WorkingDays")
        gvWorkingDays.DataBind()
    End Sub

    Protected Sub gvWorkingDays_RowCancelingEdit(sender As Object, e As GridViewCancelEditEventArgs)
        gvWorkingDays.EditIndex = -1
        gvWorkingDays.DataSource = ViewState("WorkingDays")
        gvWorkingDays.DataBind()
    End Sub

    Protected Sub gvWorkingDays_RowEditing(sender As Object, e As GridViewEditEventArgs)
        gvWorkingDays.EditIndex = e.NewEditIndex
        gvWorkingDays.DataSource = ViewState("WorkingDays")
        gvWorkingDays.DataBind()
    End Sub

    Protected Sub gvWorkingDays_RowUpdating(sender As Object, e As GridViewUpdateEventArgs)
        Dim txtDateWork1 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork1"), TextBox)
        Dim txtDateWork2 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork2"), TextBox)
        Dim txtDateWork3 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork3"), TextBox)
        Dim txtDateWork4 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork4"), TextBox)
        Dim txtDateWork5 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork5"), TextBox)
        Dim txtDateWork6 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork6"), TextBox)
        Dim txtDateWork7 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork7"), TextBox)
        Dim txtDateWork8 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork8"), TextBox)
        Dim txtDateWork9 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork9"), TextBox)
        Dim txtDateWork10 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork10"), TextBox)
        Dim txtDateWork11 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork11"), TextBox)
        Dim txtDateWork12 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork12"), TextBox)
        Dim txtDateWork13 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork13"), TextBox)
        Dim txtDateWork14 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork14"), TextBox)
        Dim txtDateWork15 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork15"), TextBox)
        Dim txtDateWork16 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork16"), TextBox)
        Dim txtDateWork17 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork17"), TextBox)
        Dim txtDateWork18 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork18"), TextBox)
        Dim txtDateWork19 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork19"), TextBox)
        Dim txtDateWork20 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork20"), TextBox)
        Dim txtDateWork21 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork21"), TextBox)
        Dim txtDateWork22 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork22"), TextBox)
        Dim txtDateWork23 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork23"), TextBox)
        Dim txtDateWork24 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork24"), TextBox)
        Dim txtDateWork25 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork25"), TextBox)
        Dim txtDateWork26 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork26"), TextBox)
        Dim txtDateWork27 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork27"), TextBox)
        Dim txtDateWork28 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork28"), TextBox)
        Dim txtDateWork29 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork29"), TextBox)
        Dim txtDateWork30 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork30"), TextBox)
        Dim txtDateWork31 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork31"), TextBox)




        'Dim dtWorkingDays As New DataTable
        Dim dtWorkingDays As DataTable = New DataTable()
        dtWorkingDays.Columns.Add("DateWork1")
        dtWorkingDays.Columns.Add("DateWork2")
        dtWorkingDays.Columns.Add("DateWork3")
        dtWorkingDays.Columns.Add("DateWork4")
        dtWorkingDays.Columns.Add("DateWork5")
        dtWorkingDays.Columns.Add("DateWork6")
        dtWorkingDays.Columns.Add("DateWork7")
        dtWorkingDays.Columns.Add("DateWork8")
        dtWorkingDays.Columns.Add("DateWork9")
        dtWorkingDays.Columns.Add("DateWork10")
        dtWorkingDays.Columns.Add("DateWork11")
        dtWorkingDays.Columns.Add("DateWork12")
        dtWorkingDays.Columns.Add("DateWork13")
        dtWorkingDays.Columns.Add("DateWork14")
        dtWorkingDays.Columns.Add("DateWork15")
        dtWorkingDays.Columns.Add("DateWork16")
        dtWorkingDays.Columns.Add("DateWork17")
        dtWorkingDays.Columns.Add("DateWork18")
        dtWorkingDays.Columns.Add("DateWork19")
        dtWorkingDays.Columns.Add("DateWork20")
        dtWorkingDays.Columns.Add("DateWork21")
        dtWorkingDays.Columns.Add("DateWork22")
        dtWorkingDays.Columns.Add("DateWork23")
        dtWorkingDays.Columns.Add("DateWork24")
        dtWorkingDays.Columns.Add("DateWork25")
        dtWorkingDays.Columns.Add("DateWork26")
        dtWorkingDays.Columns.Add("DateWork27")
        dtWorkingDays.Columns.Add("DateWork28")
        dtWorkingDays.Columns.Add("DateWork29")
        dtWorkingDays.Columns.Add("DateWork30")
        dtWorkingDays.Columns.Add("DateWork31")

        Dim drWorkingDays As DataRow
        drWorkingDays = dtWorkingDays.NewRow()
        drWorkingDays("DateWork1") = txtDateWork1.Text
        drWorkingDays("DateWork2") = txtDateWork2.Text
        drWorkingDays("DateWork3") = txtDateWork3.Text
        drWorkingDays("DateWork4") = txtDateWork4.Text
        drWorkingDays("DateWork5") = txtDateWork5.Text
        drWorkingDays("DateWork6") = txtDateWork6.Text
        drWorkingDays("DateWork7") = txtDateWork7.Text
        drWorkingDays("DateWork8") = txtDateWork8.Text
        drWorkingDays("DateWork9") = txtDateWork9.Text
        drWorkingDays("DateWork10") = txtDateWork10.Text
        drWorkingDays("DateWork11") = txtDateWork11.Text
        drWorkingDays("DateWork12") = txtDateWork12.Text
        drWorkingDays("DateWork13") = txtDateWork13.Text
        drWorkingDays("DateWork14") = txtDateWork14.Text
        drWorkingDays("DateWork15") = txtDateWork15.Text
        drWorkingDays("DateWork16") = txtDateWork16.Text
        drWorkingDays("DateWork17") = txtDateWork17.Text
        drWorkingDays("DateWork18") = txtDateWork18.Text
        drWorkingDays("DateWork19") = txtDateWork19.Text
        drWorkingDays("DateWork20") = txtDateWork20.Text
        drWorkingDays("DateWork21") = txtDateWork21.Text
        drWorkingDays("DateWork22") = txtDateWork22.Text
        drWorkingDays("DateWork23") = txtDateWork23.Text
        drWorkingDays("DateWork24") = txtDateWork24.Text
        drWorkingDays("DateWork25") = txtDateWork25.Text
        drWorkingDays("DateWork26") = txtDateWork26.Text
        drWorkingDays("DateWork27") = txtDateWork27.Text
        drWorkingDays("DateWork28") = txtDateWork28.Text
        drWorkingDays("DateWork29") = txtDateWork29.Text
        drWorkingDays("DateWork30") = txtDateWork30.Text
        drWorkingDays("DateWork31") = txtDateWork31.Text
        dtWorkingDays.Rows.Add(drWorkingDays)

        If String.IsNullOrEmpty(dtWorkingDays.Rows(0).Item(0).ToString) Then
            dtWorkingDays.Rows.RemoveAt(0)
        End If
        gvWorkingDays.EditIndex = -1
        ViewState("WorkingDays") = dtWorkingDays
        gvWorkingDays.DataSource = dtWorkingDays
        gvWorkingDays.DataBind()
    End Sub

    Protected Sub gvWorkingDays_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)
        clearGridWorkingDays()
    End Sub

    Protected Sub gvWorkingDays_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName.Equals("AddNew") Then
            Dim txtDateWork1 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork1"), TextBox)
            Dim txtDateWork2 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork2"), TextBox)
            Dim txtDateWork3 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork3"), TextBox)
            Dim txtDateWork4 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork4"), TextBox)
            Dim txtDateWork5 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork5"), TextBox)
            Dim txtDateWork6 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork6"), TextBox)
            Dim txtDateWork7 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork7"), TextBox)
            Dim txtDateWork8 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork8"), TextBox)
            Dim txtDateWork9 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork9"), TextBox)
            Dim txtDateWork10 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork10"), TextBox)
            Dim txtDateWork11 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork11"), TextBox)
            Dim txtDateWork12 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork12"), TextBox)
            Dim txtDateWork13 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork13"), TextBox)
            Dim txtDateWork14 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork14"), TextBox)
            Dim txtDateWork15 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork15"), TextBox)
            Dim txtDateWork16 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork16"), TextBox)
            Dim txtDateWork17 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork17"), TextBox)
            Dim txtDateWork18 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork18"), TextBox)
            Dim txtDateWork19 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork19"), TextBox)
            Dim txtDateWork20 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork20"), TextBox)
            Dim txtDateWork21 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork21"), TextBox)
            Dim txtDateWork22 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork22"), TextBox)
            Dim txtDateWork23 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork23"), TextBox)
            Dim txtDateWork24 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork24"), TextBox)
            Dim txtDateWork25 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork25"), TextBox)
            Dim txtDateWork26 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork26"), TextBox)
            Dim txtDateWork27 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork27"), TextBox)
            Dim txtDateWork28 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork28"), TextBox)
            Dim txtDateWork29 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork29"), TextBox)
            Dim txtDateWork30 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork30"), TextBox)
            Dim txtDateWork31 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork31"), TextBox)

            Dim dtWorkingDays As New DataTable
            dtWorkingDays = ViewState("WorkingDays")


            Dim drWorkingDays As DataRow
            drWorkingDays = dtWorkingDays.NewRow()
            drWorkingDays("DateWork1") = txtDateWork1.Text
            drWorkingDays("DateWork2") = txtDateWork2.Text
            drWorkingDays("DateWork3") = txtDateWork3.Text
            drWorkingDays("DateWork4") = txtDateWork4.Text
            drWorkingDays("DateWork5") = txtDateWork5.Text
            drWorkingDays("DateWork6") = txtDateWork6.Text
            drWorkingDays("DateWork7") = txtDateWork7.Text
            drWorkingDays("DateWork8") = txtDateWork8.Text
            drWorkingDays("DateWork9") = txtDateWork9.Text
            drWorkingDays("DateWork10") = txtDateWork10.Text
            drWorkingDays("DateWork11") = txtDateWork11.Text
            drWorkingDays("DateWork12") = txtDateWork12.Text
            drWorkingDays("DateWork13") = txtDateWork13.Text
            drWorkingDays("DateWork14") = txtDateWork14.Text
            drWorkingDays("DateWork15") = txtDateWork15.Text
            drWorkingDays("DateWork16") = txtDateWork16.Text
            drWorkingDays("DateWork17") = txtDateWork17.Text
            drWorkingDays("DateWork18") = txtDateWork18.Text
            drWorkingDays("DateWork19") = txtDateWork19.Text
            drWorkingDays("DateWork20") = txtDateWork20.Text
            drWorkingDays("DateWork21") = txtDateWork21.Text
            drWorkingDays("DateWork22") = txtDateWork22.Text
            drWorkingDays("DateWork23") = txtDateWork23.Text
            drWorkingDays("DateWork24") = txtDateWork24.Text
            drWorkingDays("DateWork25") = txtDateWork25.Text
            drWorkingDays("DateWork26") = txtDateWork26.Text
            drWorkingDays("DateWork27") = txtDateWork27.Text
            drWorkingDays("DateWork28") = txtDateWork28.Text
            drWorkingDays("DateWork29") = txtDateWork29.Text
            drWorkingDays("DateWork30") = txtDateWork30.Text
            drWorkingDays("DateWork31") = txtDateWork31.Text
            dtWorkingDays.Rows.Add(drWorkingDays)

            If String.IsNullOrEmpty(dtWorkingDays.Rows(0).Item(0).ToString) Then
                dtWorkingDays.Rows.RemoveAt(0)
            End If


            Dim column As Int16 = 0
            gvWorkingDays.ShowFooter = False
            For Each col As DataControlField In gvWorkingDays.Columns
                If col.HeaderText = "" And column = 32 Then
                    col.Visible = False
                End If
                column = Convert.ToInt16(IIf(String.IsNullOrEmpty(col.HeaderText), "0", col.HeaderText)) + 1
            Next
            ViewState("WorkingDays") = dtWorkingDays
            gvWorkingDays.DataSource = dtWorkingDays
            gvWorkingDays.DataBind()
        End If
    End Sub
    Private Sub clearGridWorkingDays()
        txtWorkingDays.Enabled = True
        txtWorkingDays.Text = Date.Now.ToString("MMM-yyyy")
        Dim dtWorkingDays As DataTable = New DataTable()
        'dtWorkingDays.Columns.Add("WorkingMonth")
        dtWorkingDays.Columns.Add("DateWork1")
        dtWorkingDays.Columns.Add("DateWork2")
        dtWorkingDays.Columns.Add("DateWork3")
        dtWorkingDays.Columns.Add("DateWork4")
        dtWorkingDays.Columns.Add("DateWork5")
        dtWorkingDays.Columns.Add("DateWork6")
        dtWorkingDays.Columns.Add("DateWork7")
        dtWorkingDays.Columns.Add("DateWork8")
        dtWorkingDays.Columns.Add("DateWork9")
        dtWorkingDays.Columns.Add("DateWork10")
        dtWorkingDays.Columns.Add("DateWork11")
        dtWorkingDays.Columns.Add("DateWork12")
        dtWorkingDays.Columns.Add("DateWork13")
        dtWorkingDays.Columns.Add("DateWork14")
        dtWorkingDays.Columns.Add("DateWork15")
        dtWorkingDays.Columns.Add("DateWork16")
        dtWorkingDays.Columns.Add("DateWork17")
        dtWorkingDays.Columns.Add("DateWork18")
        dtWorkingDays.Columns.Add("DateWork19")
        dtWorkingDays.Columns.Add("DateWork20")
        dtWorkingDays.Columns.Add("DateWork21")
        dtWorkingDays.Columns.Add("DateWork22")
        dtWorkingDays.Columns.Add("DateWork23")
        dtWorkingDays.Columns.Add("DateWork24")
        dtWorkingDays.Columns.Add("DateWork25")
        dtWorkingDays.Columns.Add("DateWork26")
        dtWorkingDays.Columns.Add("DateWork27")
        dtWorkingDays.Columns.Add("DateWork28")
        dtWorkingDays.Columns.Add("DateWork29")
        dtWorkingDays.Columns.Add("DateWork30")
        dtWorkingDays.Columns.Add("DateWork31")

        Dim drWorkingDays As DataRow
        drWorkingDays = dtWorkingDays.NewRow()

        dtWorkingDays.Rows.Add(drWorkingDays)

        Dim ddate As DateTime
        Dim daysInMonth As Integer
        Dim daysLeftInMonth As Integer
        Dim todaysDate As Integer

        daysInMonth = System.DateTime.DaysInMonth(ddate.Year, ddate.Month)

        todaysDate = ddate.Day
        daysLeftInMonth = daysInMonth - todaysDate
        Dim str1 As String
        Dim dayName As String = Date.Today.DayOfWeek.ToString()
        Dim datevalue As Date

        For i = 1 To daysInMonth 'number of days into the futreure from today
            Dim dateperdays = IIf(i.ToString.Length = 1, "0" + i.ToString, i.ToString) + "/" + IIf(Month(txtWorkingDays.Text).ToString.Length = 1, "0" + Month(txtWorkingDays.Text).ToString, Month(txtWorkingDays.Text).ToString) + "/" + Year(txtWorkingDays.Text).ToString
            Dim expenddt As Date = DateTime.ParseExact(dateperdays.ToString(), "dd/mm/yyyy",
                                                CultureInfo.InvariantCulture)
            'Dim dateperdays = IIf(i.ToString.Length = 1, "0" + i.ToString, i.ToString) + "/" + IIf(Month(txtWorkingDays.Text).ToString.Length = 1, "0" + Month(txtWorkingDays.Text).ToString, Month(txtWorkingDays.Text).ToString) + "/" + Year(txtWorkingDays.Text).ToString
            'Dim expenddt As Date = Date.ParseExact(dateperdays, "dd/MM/yyyy",
            'System.Globalization.DateTimeFormatInfo.InvariantInfo)

            datevalue = expenddt

            str1 = datevalue.DayOfWeek.ToString

            If str1 <> "Saturday" And str1 <> "Sunday" Then
                dtWorkingDays.Rows(0)("DateWork" + i.ToString) = "8"
            Else
                dtWorkingDays.Rows(0)("DateWork" + i.ToString) = "0"
            End If

        Next
        gvWorkingDays.ShowFooter = True

        ViewState("WorkingDays") = dtWorkingDays
        gvWorkingDays.DataSource = dtWorkingDays
        gvWorkingDays.DataBind()

        If String.IsNullOrEmpty(dtWorkingDays.Rows(0).Item(0).ToString) Then
            dtWorkingDays.Rows.RemoveAt(0)
        End If
    End Sub

    Private Sub GetDayPerMonth()
        Dim DaysInMonth As Integer = calendar.GetDaysInMonth(Year(txtWorkingDays.Text), Month(txtWorkingDays.Text))
        Select Case DaysInMonth
            Case 30

                gvWorkingDays.Columns(30).Visible = False
            Case 28
                gvWorkingDays.Columns(28).Visible = False
                gvWorkingDays.Columns(29).Visible = False
                gvWorkingDays.Columns(30).Visible = False
            Case Else
                gvWorkingDays.Columns(28).Visible = True
                gvWorkingDays.Columns(29).Visible = True
                gvWorkingDays.Columns(30).Visible = True
        End Select
    End Sub

    Protected Sub txtWorkingDays_TextChanged(sender As Object, e As EventArgs)
        txtWorkingDays.Enabled = True
        'txtWorkingDays.Text = txtWorkingDays.Text.ToString("MMM-yyyy")


        Dim ddate As DateTime
        Dim daysInMonth As Integer
        Dim daysLeftInMonth As Integer
        Dim todaysDate As Integer
        ddate = txtWorkingDays.Text
        daysInMonth = System.DateTime.DaysInMonth(Year(txtWorkingDays.Text), IIf(Month(txtWorkingDays.Text).ToString.Length = 1, "0" + Month(txtWorkingDays.Text).ToString, Month(txtWorkingDays.Text).ToString))

        todaysDate = ddate.Day
        daysLeftInMonth = daysInMonth - todaysDate
        Dim str1 As String
        Dim dayName As String = Date.Today.DayOfWeek.ToString()
        Dim datevalue As Date

        Dim dtWorkingDays As DataTable = New DataTable()
        'dtWorkingDays.Columns.Add("WorkingMonth")
        dtWorkingDays.Columns.Add("DateWork1")
        dtWorkingDays.Columns.Add("DateWork2")
        dtWorkingDays.Columns.Add("DateWork3")
        dtWorkingDays.Columns.Add("DateWork4")
        dtWorkingDays.Columns.Add("DateWork5")
        dtWorkingDays.Columns.Add("DateWork6")
        dtWorkingDays.Columns.Add("DateWork7")
        dtWorkingDays.Columns.Add("DateWork8")
        dtWorkingDays.Columns.Add("DateWork9")
        dtWorkingDays.Columns.Add("DateWork10")
        dtWorkingDays.Columns.Add("DateWork11")
        dtWorkingDays.Columns.Add("DateWork12")
        dtWorkingDays.Columns.Add("DateWork13")
        dtWorkingDays.Columns.Add("DateWork14")
        dtWorkingDays.Columns.Add("DateWork15")
        dtWorkingDays.Columns.Add("DateWork16")
        dtWorkingDays.Columns.Add("DateWork17")
        dtWorkingDays.Columns.Add("DateWork18")
        dtWorkingDays.Columns.Add("DateWork19")
        dtWorkingDays.Columns.Add("DateWork20")
        dtWorkingDays.Columns.Add("DateWork21")
        dtWorkingDays.Columns.Add("DateWork22")
        dtWorkingDays.Columns.Add("DateWork23")
        dtWorkingDays.Columns.Add("DateWork24")
        dtWorkingDays.Columns.Add("DateWork25")
        dtWorkingDays.Columns.Add("DateWork26")
        dtWorkingDays.Columns.Add("DateWork27")
        dtWorkingDays.Columns.Add("DateWork28")
        dtWorkingDays.Columns.Add("DateWork29")
        dtWorkingDays.Columns.Add("DateWork30")
        dtWorkingDays.Columns.Add("DateWork31")

        Dim drWorkingDays As DataRow
        drWorkingDays = dtWorkingDays.NewRow()

        dtWorkingDays.Rows.Add(drWorkingDays)



        For i = 1 To daysInMonth 'number of days into the futreure from today
            Dim dateperdays = IIf(i.ToString.Length = 1, "0" + i.ToString, i.ToString) + "/" + IIf(Month(txtWorkingDays.Text).ToString.Length = 1, "0" + Month(txtWorkingDays.Text).ToString, Month(txtWorkingDays.Text).ToString) + "/" + Year(txtWorkingDays.Text).ToString
            Dim expenddt As Date = DateTime.ParseExact(dateperdays.ToString(), "dd/mm/yyyy",
                                                CultureInfo.InvariantCulture)


            datevalue = expenddt

            str1 = datevalue.DayOfWeek.ToString

            If str1 <> "Saturday" And str1 <> "Sunday" Then
                dtWorkingDays.Rows(0)("DateWork" + i.ToString) = "8"
            Else
                dtWorkingDays.Rows(0)("DateWork" + i.ToString) = "0"
            End If

        Next
        gvWorkingDays.ShowFooter = True

        GetDayPerMonth()

        ViewState("WorkingDays") = dtWorkingDays
        gvWorkingDays.DataSource = dtWorkingDays
        gvWorkingDays.DataBind()




        If String.IsNullOrEmpty(dtWorkingDays.Rows(0).Item(0).ToString) Then
            dtWorkingDays.Rows.RemoveAt(0)
        End If
    End Sub
End Class