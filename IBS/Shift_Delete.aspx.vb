Imports System.IO
Imports ClsMaxfoss
Public Class Shift_Delete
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
                            If String.IsNullOrEmpty(Session("Shift_Delete.Pk").ToString) Then
                                Response.Redirect("Shift_View.aspx")
                            End If
                            Dim PkId As String = Session("Shift_Delete.Pk")

                            Dim cShift As New clsHRD
                            cShift.PKShift = PkId
                            If cShift.RetrieveShifts(dsData, strErrorMessage) Then
                                txtcodeshift.Text = cShift.ShiftCode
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
                        cAuditTrail.PICByShift = Session("UserPk")
                        cAuditTrail.PICDateShift = Date.Now
                        cAuditTrail.PageShift = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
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

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try
            Dim cShift As New clsHRD
            cShift.PKShift = Session("Shift_Delete.Pk")
            cShift.PICByShift = Session("UserPK")
            cShift.PICDateShift = Date.Now
            cShift.ShiftCode = txtcodeshift.Text
            cShift.DescriptionShift = txtDescription.Text
            If cShift.CheckShift(strErrorMessage) Then
                If cShift.RemoveShift(strErrorMessage) Then
                    Dim cAuditTrail As New clsHRD
                    cAuditTrail.TypeShift = "Delete"
                    cAuditTrail.PICByShift = Session("UserPK")
                    cAuditTrail.PICDateShift = Date.Now
                    cAuditTrail.PageShift = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                    cAuditTrail.DescriptionShift = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtcodeshift.Text
                    If Not cAuditTrail.CreateActionTrailShift(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If

                    Response.Redirect("Shift_View.aspx")
                Else
                    Throw New Exception(strErrorMessage)
                End If
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("Shift_View.aspx")
    End Sub
End Class