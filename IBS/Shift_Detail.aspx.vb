Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Public Class Shift_Detail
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
                            If String.IsNullOrEmpty(Session("Shift_Detail.Pk")) Then
                                Response.Redirect("Shift_View.aspx")
                            End If
                            Dim PkId As String = Session("Shift_Detail.Pk")

                            Dim cShift As New clsHRD
                            cShift.PKShift = PkId
                            If cShift.RetrieveShifts(dsData, strErrorMessage) Then
                                txtshiftcode.Text = cShift.ShiftCode
                                txtShiftName.Text = cShift.ShiftType
                                tpStartTime.Hour = cShift.ShiftStart.ToString("hh")
                                tpStartTime.Minute = cShift.ShiftStart.ToString("mm")
                                tpEndTime.Hour = cShift.ShiftEnd.ToString("hh")
                                tpEndTime.Minute = cShift.ShiftEnd.ToString("mm")
                                'If cVehicle.ShiftStartTime.ToString("tt") = "AM" Then
                                '    tpStartTime.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.AM
                                'Else
                                '    tpStartTime.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.PM
                                'End If

                                'If cVehicle.ShiftEndTime.ToString("tt") = "AM" Then
                                '    tpEndTime.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.AM
                                'Else
                                '    tpEndTime.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.PM
                                'End If

                                'If cVehicle.ShiftStartTime.ToString("tt") = "PM" Then
                                '    tpStartTime.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.AM
                                'Else
                                '    tpStartTime.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.PM
                                'End If

                                'If cVehicle.ShiftEndTime.ToString("tt") = "PM" Then
                                '    tpEndTime.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.AM
                                'Else
                                '    tpEndTime.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.PM
                                'End If
                                txtDescription.Text = cShift.DescriptionShift.Replace("[newline]", Environment.NewLine)
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            txtDescription.Text = cShift.DescriptionShift.Replace("[newline]", Environment.NewLine)
                        Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICByShift = Session("UserPK")
                            cAuditTrail.PICDateShift = Date.Now
                        cAuditTrail.PageShift = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Detail.aspx"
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBack.Click
        Response.Redirect("Shift_View.aspx")
    End Sub
End Class