Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Partial Public Class HRDOvertime_Delete
    Inherits System.Web.UI.Page
    'Private logger As NLog.Logger = NLog.LogManager.GetCurrentClassLogger()
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isAdd_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("HRDOvertimeDelete.Pk").ToString) Then
                                Response.Redirect("HRDOvertime_View.aspx")
                            End If

                            Dim PkId As String = Session("HRDOvertimeDelete.Pk")

                            'txtCreateDate.Text = DateTime.Now.ToString("dd-MMM-yyyy")
                            'txtCreateDate.Attributes.Add("readonly", "readonly")

                            'btnBrowseCode.Attributes.Add("onclick", "javascript:return OpenPopupEmployeeNew('" & hfCode.ClientID & "','" & txtCode.ClientID & "','" & txtCreatorName.ClientID & "')")
                            'txtCode.Attributes.Add("readonly", "readonly")
                            'txtCreatorName.Attributes.Add("readonly", "readonly")

                            'txtPlantoStartOvertime.Text = DateTime.Now.ToString("dd-MMM-yyyy")
                            'txtPlantoStartOvertime.Attributes.Add("readonly", "readonly")

                            'txtPlantoEndOvertime.Text = DateTime.Now.ToString("dd-MMM-yyyy")
                            'txtPlantoEndOvertime.Attributes.Add("readonly", "readonly")

                            'txtRealizationStartingOvertime.Text = DateTime.Now.ToString("dd-MMM-yyyy")
                            'txtRealizationStartingOvertime.Attributes.Add("readonly", "readonly")

                            'txtRealizationEndingOvertime.Text = DateTime.Now.ToString("dd-MMM-yyyy")
                            'txtRealizationEndingOvertime.Attributes.Add("readonly", "readonly")

                            'trRealizationStartingOvertime.Visible = False
                            'trRealizationEndingOvertime.Visible = False

                            Dim cTrHRDOvertimeForm As New clsHRD
                            cTrHRDOvertimeForm.PKOvertime = PkId
                            If cTrHRDOvertimeForm.RetrieveOvertimeForms(dsData, strErrorMessage) Then
                                txtOvertimeNo.Text = cTrHRDOvertimeForm.CodeOvertime
                                txtCode.Text = cTrHRDOvertimeForm.NikOvertime
                                txtCreateDate.Text = cTrHRDOvertimeForm.DateOvertime.ToString("dd-MMM-yyyy")
                                txtCreatorName.Text = cTrHRDOvertimeForm.NameOvertime
                                'hfPosition.Value = cTrHRDOvertimeForm.FkPositionOvertime
                                txtCreatorPosition.Text = cTrHRDOvertimeForm.PositionOvertime
                                'hfDept.Value = cTrHRDOvertimeForm.FkDepartmentOvertime
                                txtCreatorDept.Text = cTrHRDOvertimeForm.DepartmentOvertime
                                'hfPlant.Value = cTrHRDOvertimeForm.FkPlantOvertime
                                txtplant.Text = cTrHRDOvertimeForm.PlantOvertime
                                txtTaskDetails.Text = cTrHRDOvertimeForm.TaskDetails

                                txtPlantoStartOvertime.Text = cTrHRDOvertimeForm.PlantStart.ToString("dd-MMM-yyyy")
                                tpStart.Hour = cTrHRDOvertimeForm.PlantStart.ToString("hh")
                                tpStart.Minute = cTrHRDOvertimeForm.PlantStart.ToString("mm")
                                'If cTrHRDOvertimeForm.PlantStart.ToString("tt") = "AM" Or cTrHRDOvertimeForm.PlantStart.ToString("tt") = "PM" Then
                                '    tpStart.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.AM
                                'Else
                                '    tpStart.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.PM
                                'End If

                                txtPlantoEndOvertime.Text = cTrHRDOvertimeForm.PlantEnd.ToString("dd-MMM-yyyy")

                                tpEnd.Hour = cTrHRDOvertimeForm.PlantEnd.ToString("hh")
                                tpEnd.Minute = cTrHRDOvertimeForm.PlantEnd.ToString("mm")
                                'If cTrHRDOvertimeForm.PlantEnd.ToString("tt") = "AM" Or cTrHRDOvertimeForm.PlantStart.ToString("tt") = "PM" Then
                                '    tpEnd.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.AM
                                'Else
                                '    tpEnd.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.PM
                                'End If

                                lblTotalPlanHourofOvertime.Text = cTrHRDOvertimeForm.TotalPlanHourofOvertime
                                If cTrHRDOvertimeForm.PlantStart.ToString("tt") = "AM" Then
                                    tpStart.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.AM
                                Else
                                    tpStart.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.PM
                                End If
                                If cTrHRDOvertimeForm.PlantEnd.ToString("tt") = "AM" Then
                                    tpEnd.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.AM
                                Else
                                    tpEnd.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.PM
                                End If

                                'txtRealizationStartingOvertime.Text = cTrHRDOvertimeForm.RealiStart.ToString("dd-MMM-yyyy")

                                'tpRealiStart.Hour = cTrHRDOvertimeForm.RealiStart.ToString("hh")
                                'tpRealiStart.Minute = cTrHRDOvertimeForm.RealiStart.ToString("mm")
                                'If cTrHRDOvertimeForm.RealiStart.ToString("tt") = "AM" Or cTrHRDOvertimeForm.PlantStart.ToString("tt") = "PM" Then
                                '    tpRealiStart.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.AM
                                'Else
                                '    tpRealiStart.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.PM
                                'End If

                                'txtRealizationEndingOvertime.Text = cTrHRDOvertimeForm.RealiEnding.ToString("dd-MMM-yyyy")

                                'tpRealiEnd.Hour = cTrHRDOvertimeForm.RealiEnding.ToString("hh")
                                'tpRealiEnd.Minute = cTrHRDOvertimeForm.RealiEnding.ToString("mm")
                                'If cTrHRDOvertimeForm.RealiEnding.ToString("tt") = "AM" Or cTrHRDOvertimeForm.PlantStart.ToString("tt") = "PM" Then
                                '    tpRealiEnd.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.AM
                                'Else
                                '    tpRealiEnd.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.PM
                                'End If

                                'lblRealizationTotalOvertimeHour.Text = cTrHRDOvertimeForm.RealiTotal

                                'cbRequestForMe.Checked = cTrHRDOvertimeForm.bolRequestForMe
                                'cbRequestForOther.Checked = cTrHRDOvertimeForm.bolRequestForOthers

                                'If cbRequestForOther.Checked Then
                                '    trGridEmployee.Visible = True
                                '    Dim dsDataDetail As New DataSet
                                '    If cTrHRDOvertimeForm.RetrieveOvertimeDetail(dsDataDetail, strErrorMessage) Then

                                '        Dim dtEmployee As DataTable = dsDataDetail.Tables(0)
                                '        ViewState("EmployeeOvertime.dtEmployee") = dtEmployee
                                '        gvEmployee.DataSource = dtEmployee
                                '        gvEmployee.DataBind()

                                '        'ViewState("EmployeeOvertime.dtEmployeeCount") = gvEmployee.Rows.Count.ToString
                                '    Else
                                '        Throw New Exception(strErrorMessage)
                                '    End If
                                'End If
                            End If

                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICByOvertime = Session("UserPK")
                            cAuditTrail.PICDateOvertime = Date.Now
                            cAuditTrail.PageOvertime = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionOvertime = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailOvertime(strErrorMessage) Then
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

    Protected Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Response.Redirect("HRDOvertime_View.aspx")
    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            Dim cVehicle As New clsHRD
            cVehicle.PKOvertime = Session("HRDOvertimeDelete.Pk")
            cVehicle.PICByOvertime = Session("UserPK")
            cVehicle.PICDateOvertime = Date.Now
            cVehicle.CodeOvertime = txtOvertimeNo.Text
            'If cVehicle.CheckShift(strErrorMessage) Then
            If cVehicle.RemoveOvertime(strErrorMessage) Then
                Dim cAuditTrail As New clsHRD
                cAuditTrail.TypeOvertime = "Delete"
                cAuditTrail.PICByOvertime = Session("UserPK")
                cAuditTrail.PICDateOvertime = Date.Now
                cAuditTrail.PageOvertime = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionOvertime = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtOvertimeNo.Text
                If Not cAuditTrail.CreateActionTrailOvertime(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("HRDOvertime_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
                End If
            'End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class