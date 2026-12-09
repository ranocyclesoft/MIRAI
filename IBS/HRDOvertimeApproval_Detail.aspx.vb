Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Partial Public Class HRDOvertimeApproval_Detail
    Inherits System.Web.UI.Page
    'Private logger As NLog.Logger = NLog.LogManager.GetCurrentClassLogger()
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

                            If String.IsNullOrEmpty(Session("HRDOvertimeApproval_Detail.Pk")) Then
                                Response.Redirect("HRDOvertimeApproval_Detail.aspx")
                            End If
                            Dim PkId As String = Session("HRDOvertimeApproval_Detail.Pk")

                            Dim cTrHRDOvertimeForm As New clsHRD
                            cTrHRDOvertimeForm.PKOvertime = PkId
                            If cTrHRDOvertimeForm.RetrieveOvertimeForms(dsData, strErrorMessage) Then
                                txtCodeApproval.Text = cTrHRDOvertimeForm.CodeOvertime
                                txtCode.Text = cTrHRDOvertimeForm.NikOvertime
                                txtDate.Text = cTrHRDOvertimeForm.DateOvertime.ToString("dd-MMM-yyyy")
                                txtName.Text = cTrHRDOvertimeForm.NameOvertime
                                'hfPosition.Value = cTrHRDOvertimeForm.FkPositionOvertime
                                txtPosition.Text = cTrHRDOvertimeForm.PositionOvertime
                                'hfDept.Value = cTrHRDOvertimeForm.FkDepartmentOvertime
                                txtDepartment.Text = cTrHRDOvertimeForm.DepartmentOvertime
                                hfPlant.Value = cTrHRDOvertimeForm.FkPlantOvertime
                                txtpalnt.Text = cTrHRDOvertimeForm.PlantOvertime
                                lblTaskDetail.Text = cTrHRDOvertimeForm.TaskDetails

                                lblStartOvertimePlan.Text = cTrHRDOvertimeForm.PlantStart.ToString("dd-MMM-yyyy")
                                lblEndOvertimePlan.Text = cTrHRDOvertimeForm.PlantEnd.ToString("dd-MMM-yyyy")
                                tpPlantoStartOvertime.Hour = cTrHRDOvertimeForm.PlantStart.ToString("HH")
                                tpPlantoStartOvertime.Minute = cTrHRDOvertimeForm.PlantStart.ToString("mm")
                                tpPlantoEndOvertime.Hour = cTrHRDOvertimeForm.PlantEnd.ToString("HH")
                                tpPlantoEndOvertime.Minute = cTrHRDOvertimeForm.PlantEnd.ToString("mm")
                                DropDownList1.SelectedValue = cTrHRDOvertimeForm.TypeOvertimeValue
                                lblTotalHour.Text = cTrHRDOvertimeForm.TotalPlanHourofOvertime

                                'If cTrHRDOvertimeForm.PlantStart.ToString("tt") = "AM" Then
                                '    tpPlantoStartOvertime.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.AM
                                'Else
                                '    tpPlantoStartOvertime.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.PM
                                'End If
                                'If cTrHRDOvertimeForm.PlantEnd.ToString("tt") = "AM" Then
                                '    tpPlantoEndOvertime.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.AM
                                'Else
                                '    tpPlantoEndOvertime.AmPm = MKB.TimePicker.TimeSelector.AmPmSpec.PM
                                'End If

                                lblCreatedBy.Text = cTrHRDOvertimeForm.CreatorByOvertime
                                lblLastApprovedBy.Text = cTrHRDOvertimeForm.LastEditorByOvertime
                                lblLastApprovalDate.Text = cTrHRDOvertimeForm.LastEditorDateOvertime
                                lblApprovalRemarks.Text = cTrHRDOvertimeForm.ApprovalRemaksOvertime
                                lblLastApprovalStatus.Text = cTrHRDOvertimeForm.ApprovalStatusOvertime

                                If String.IsNullOrEmpty(cTrHRDOvertimeForm.ApprovalRemaksOvertime) Then
                                    lblApprovalRemarks.Text = ""
                                Else
                                    lblApprovalRemarks.Text = cTrHRDOvertimeForm.ApprovalRemaksOvertime.Replace("[newline]", Environment.NewLine)
                                End If
                                If cTrHRDOvertimeForm.ApprovalStatusOvertime = "Full Approved" Or cTrHRDOvertimeForm.ApprovalStatusOvertime = "Rejected" Then
                                    lblFinishWorflow.Text = "Yes"
                                Else
                                    lblFinishWorflow.Text = "No"
                                End If

                                OvertimeValue()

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
        Response.Redirect("HRDOvertimeApproval_View.aspx")
    End Sub

    Protected Sub btnApprove_Click(sender As Object, e As EventArgs) Handles btnApprove.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtRemarks.Text) Then
                strErrorMessage += "Remarks Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cOvertime As New clsHRD
            cOvertime.PKOvertime = Session("HRDOvertimeApproval_Detail.Pk")
            cOvertime.ApprovalRemaksOvertime = "Approved By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cOvertime.FkPICByEditorOvertime = Session("UserPK")
            cOvertime.CodeOvertime = txtCodeApproval.Text
            'cPurchaseRequest.PICDateOvertime = Date.Now
            'cOvertime.FkPlantOvertime = hfPlant.Value
            cOvertime.EditorOvertime = Session("PkPosition")
            If cOvertime.ApproveOvertime(strErrorMessage) Then
                Dim cAuditTrail As New clsHRD
                cAuditTrail.TypeOvertime = "Approval Approve"
                cAuditTrail.PICByOvertime = Session("UserPK")
                cAuditTrail.PICDateOvertime = Date.Now
                cAuditTrail.PageOvertime = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionOvertime = "Approve " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCodeApproval.Text
                If Not cAuditTrail.CreateActionTrailOvertime(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("HRDOvertimeApproval_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

            'Dim id5 As Integer = Session("HRDOvertimeApproval_Detail.Pk")
            ''Dim Email As String
            'Dim Status As String

            'Dim constr5 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
            'Using con5 As New SqlConnection(constr5)
            '    Using cmd5 As New SqlCommand()
            '        cmd5.CommandText = "select ApprovalStatus_Overtime from Tr_HRDEmployeeOvertimeHeader where PkOvertime =@PKOT"
            '        cmd5.Parameters.AddWithValue("@PKOT", id5)
            '        cmd5.Connection = con5
            '        con5.Open()
            '        Using sdr5 As SqlDataReader = cmd5.ExecuteReader()
            '            sdr5.Read()
            '            'Email = sdr("Email_Vendor").ToString()
            '            Status = sdr5("ApprovalStatus_Overtime").ToString()

            '            If Status = "Full Approved" Then

            '                If cOvertime.OvertimeInsertValuesProcess(strErrorMessage) Then
            '                Else
            '                    Throw New Exception(strErrorMessage)
            '                End If

            '            End If

            '        End Using
            '        con5.Close()
            '    End Using
            'End Using

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnPending_Click(sender As Object, e As EventArgs) Handles btnPending.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtRemarks.Text) Then
                strErrorMessage += "Remarks Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cOvertime As New clsHRD
            cOvertime.PKOvertime = Session("HRDOvertimeApproval_Detail.Pk")
            cOvertime.ApprovalRemaksOvertime = "Pending By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cOvertime.FkPICByEditorOvertime = Session("UserPK")
            'cPurchaseRequest.PICDateOvertime = Date.Now
            'cPurchaseRequest.PICBranch = Session("BranchId")
            cOvertime.EditorOvertime = Session("PkPosition")
            If cOvertime.PendingOvertime(strErrorMessage) Then
                Dim cAuditTrail As New clsHRD
                cAuditTrail.TypeOvertime = "Approval Pending"
                cAuditTrail.PICByOvertime = Session("UserPK")
                cAuditTrail.PICDateOvertime = Date.Now
                cAuditTrail.PageOvertime = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionOvertime = "Pending " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCodeApproval.Text
                If Not cAuditTrail.CreateActionTrailOvertime(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("HRDOvertimeApproval_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btReject_Click(sender As Object, e As EventArgs) Handles btReject.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtRemarks.Text) Then
                strErrorMessage += "Remarks Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cOvertime As New clsHRD
            cOvertime.PKOvertime = Session("HRDOvertimeApproval_Detail.Pk")
            cOvertime.ApprovalRemaksOvertime = "Reject By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cOvertime.FkPICByEditorOvertime = Session("UserPK")
            'cPurchaseRequest.PICDateOvertime = Date.Now
            'cPurchaseRequest.PICBranch = Session("BranchId")
            cOvertime.EditorOvertime = Session("PkPosition")
            If cOvertime.RejectOvertime(strErrorMessage) Then
                Dim cAuditTrail As New clsHRD
                cAuditTrail.TypeOvertime = "Approval Reject"
                cAuditTrail.PICByOvertime = Session("UserPK")
                cAuditTrail.PICDateOvertime = Date.Now
                cAuditTrail.PageOvertime = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionOvertime = "Reject " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCodeApproval.Text
                If Not cAuditTrail.CreateActionTrailOvertime(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("HRDOvertimeApproval_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Private Sub OvertimeValue()
        Dim cSalaryOvertime As New clsHRD
        cSalaryOvertime.PkSalary = Session("Pk_MsSalary")
        If cSalaryOvertime.RetrieveSalaryView(strErrorMessage) Then
            txtBasic.Text = cSalaryOvertime.BasicSalary
        End If

        Dim cShift As New clsHRD
        'If cShift.RetrieveShifts(dsData, strErrorMessage) Then
        'End If

        If DropDownList1.SelectedValue = "Lembur 1" Then
            txtvalue.Text = cSalaryOvertime.BasicSalary / (cShift.ShiftStartTime - cShift.ShiftEndTime) * 1.5
        ElseIf DropDownList1.SelectedValue = "Lembur 2" Then
            txtvalue.Text = cSalaryOvertime.BasicSalary / (cShift.ShiftStartTime - cShift.ShiftEndTime) * 2
        ElseIf DropDownList1.SelectedValue = "Lembur 3" Then
            txtvalue.Text = cSalaryOvertime.BasicSalary / (cShift.ShiftStartTime - cShift.ShiftEndTime) * 3
        End If
    End Sub
End Class