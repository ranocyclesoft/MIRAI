Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Partial Public Class HRDOvertime_Detail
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
                            If String.IsNullOrEmpty(Session("HRDOvertimeDetail.Pk").ToString) Then
                                Response.Redirect("HRDOvertime_View.aspx")
                            End If

                            Dim PkId As String = Session("HRDOvertimeDetail.Pk")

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
                                hfPosition.Value = cTrHRDOvertimeForm.FkPositionOvertime
                                txtCreatorPosition.Text = cTrHRDOvertimeForm.PositionOvertime
                                hfDept.Value = cTrHRDOvertimeForm.FkDepartmentOvertime
                                txtCreatorDept.Text = cTrHRDOvertimeForm.DepartmentOvertime
                                hfPlant.Value = cTrHRDOvertimeForm.FkPlantOvertime
                                txtplant.Text = cTrHRDOvertimeForm.PlantOvertime
                                txtTaskDetails.Text = cTrHRDOvertimeForm.TaskDetails

                                txtPlantoStartOvertime.Text = cTrHRDOvertimeForm.PlantStart.ToString("dd-MMM-yyyy")
                                tpStart.Hour = cTrHRDOvertimeForm.PlantStart.ToString("HH")
                                tpStart.Minute = cTrHRDOvertimeForm.PlantStart.ToString("mm")
                                txtPlantoEndOvertime.Text = cTrHRDOvertimeForm.PlantEnd.ToString("dd-MMM-yyyy")
                                tpEnd.Hour = cTrHRDOvertimeForm.PlantEnd.ToString("HH")
                                tpEnd.Minute = cTrHRDOvertimeForm.PlantEnd.ToString("mm")
                                DropDownList1.SelectedValue = cTrHRDOvertimeForm.TypeOvertimeValue
                                lblTotalPlanHourofOvertime.Text = cTrHRDOvertimeForm.TotalPlanHourofOvertime

                                lblCreatedBy.Text = cTrHRDOvertimeForm.CreatorByOvertime
                                lblLastApprovedBy.Text = cTrHRDOvertimeForm.LastEditorByOvertime
                                lblLastApprovalDate.Text = cTrHRDOvertimeForm.LastEditorDateOvertime
                                lblApprovalRemarks.Text = cTrHRDOvertimeForm.ApprovalRemaksOvertime
                                lblLastApprovalStatus.Text = cTrHRDOvertimeForm.ApprovalStatusOvertime

                                If lblLastApprovalStatus.Text = "Full Approved" Then
                                    lblFinishWorflow.Text = "Yes"
                                Else
                                    lblFinishWorflow.Text = "No"
                                End If
                                'txtRealizationStartingOvertime.Text = cTrHRDOvertimeForm.RealiStart.ToString("dd-MMM-yyyy")

                                'tpRealiStart.Hour = cTrHRDOvertimeForm.RealiStart.ToString("hh")
                                'tpRealiStart.Minute = cTrHRDOvertimeForm.RealiStart.ToString("mm")
                                'If cTrHRDOvertimeForm.RealiStart.ToString("tt") = "AM" Then
                                '    tpRealiStart.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.AM
                                'Else
                                '    tpRealiStart.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.PM
                                'End If

                                'txtRealizationEndingOvertime.Text = cTrHRDOvertimeForm.RealiEnding.ToString("dd-MMM-yyyy")

                                'tpRealiEnd.Hour = cTrHRDOvertimeForm.RealiEnding.ToString("hh")
                                'tpRealiEnd.Minute = cTrHRDOvertimeForm.RealiEnding.ToString("mm")
                                'If cTrHRDOvertimeForm.RealiEnding.ToString("tt") = "AM" Then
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


                            End If
                        End If
                            End If

                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICByOvertime = Session("UserPK")
                            cAuditTrail.PICDateOvertime = Date.Now
                            cAuditTrail.PageOvertime = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionOvertime = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailOvertime(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If
                    'End If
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

    'Private Sub gvApproval_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvApproval.RowDataBound
    '    Try
    '        If e.Row.RowType = DataControlRowType.DataRow Then
    '            If e.Row.Cells(5).Text = "1" Then
    '                e.Row.Cells(5).Text = "In Approval"
    '            ElseIf e.Row.Cells(5).Text = "2" Then
    '                e.Row.Cells(5).Text = "Reject"
    '            ElseIf e.Row.Cells(5).Text = "3" Then
    '                e.Row.Cells(5).Text = "Approve"
    '            ElseIf e.Row.Cells(5).Text = "4" Then
    '                e.Row.Cells(5).Text = "Pending"
    '            Else
    '                e.Row.Cells(5).Text = "Full Approve"
    '            End If
    '        End If
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub

    Protected Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Response.Redirect("HRDOvertime_View.aspx")
    End Sub
End Class