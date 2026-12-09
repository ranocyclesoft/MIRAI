Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Partial Public Class HRDLeaveRequestApproval_Detail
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

                            If String.IsNullOrEmpty(Session("HRDLeaveRequestApproval_Detail.Pk")) Then
                                Response.Redirect("HRDLeaveRequestApproval_Detail.aspx")
                            End If
                            Dim PkId As String = Session("HRDLeaveRequestApproval_Detail.Pk")

                            Dim cLeaveRequest As New clsHRD
                            cLeaveRequest.PKLeaveRequest = PkId
                            If cLeaveRequest.RetrieveLeaveRequests(dsData, strErrorMessage) Then
                                txtCodeApproval.Text = cLeaveRequest.CodeLeaveRequest
                                txtdateLR.Text = cLeaveRequest.DateLeaveRequest.ToString("dd-MMM-yyyy")
                                txtcode.Text = cLeaveRequest.CodeEmployeeLeaveRequest
                                'hfName.Value = cDriver.FKNameLeaveRequest
                                txtname.Text = cLeaveRequest.NameEmployeeLeaveRequest
                                'hfdepartment.Value = cDriver.FKDepartmentLeaveRequest
                                txtDepartment.Text = cLeaveRequest.DepartmentLeaveRequest
                                txtannual.Text = CDec(cLeaveRequest.AnnualLeaveRemaining).ToString("N1")
                                ddlLeaveType.SelectedValue = cLeaveRequest.LeaveType
                                If ddlLeaveType.SelectedValue = 1 Then
                                    TrSpecialLeaveType.Visible = True
                                    trLeaveEndDate.Visible = False
                                Else
                                    TrSpecialLeaveType.Visible = False
                                    trLeaveEndDate.Visible = True
                                End If
                                If cLeaveRequest.isHalfDay Then
                                    ChxHalfDay.Checked = True
                                Else
                                    ChxHalfDay.Checked = False
                                End If
                                ddlSpecialLeaveType.SelectedValue = cLeaveRequest.SpecialLeaveType
                                txtstartdate.Text = cLeaveRequest.LeaveStartDate.ToString("dd-MMM-yyyy")
                                txtenddate.Text = cLeaveRequest.LeaveEndDate.ToString("dd-MMM-yyyy")
                                txtreason.Text = cLeaveRequest.LeaveReason
                                txtphone.Text = cLeaveRequest.MobilePhone
                                txtreplacement.Text = cLeaveRequest.ReplacementDuringLeave

                                lblCreatedBy.Text = cLeaveRequest.CreatorByLeaveRequest
                                lblLastApprovedBy.Text = cLeaveRequest.LastEditorByLeaveRequest
                                lblLastApprovalDate.Text = cLeaveRequest.LastEditorDateLeaveRequest
                                lblApprovalRemarks.Text = cLeaveRequest.ApprovalRemaksLeaveRequest
                                lblLastApprovalStatus.Text = cLeaveRequest.ApprovalStatusLeaveRequest

                                If String.IsNullOrEmpty(cLeaveRequest.ApprovalRemaksLeaveRequest) Then
                                    lblApprovalRemarks.Text = ""
                                Else
                                    lblApprovalRemarks.Text = cLeaveRequest.ApprovalRemaksLeaveRequest.Replace("[newline]", Environment.NewLine)
                                End If
                                If cLeaveRequest.ApprovalStatusLeaveRequest = "Full Approved" Or cLeaveRequest.ApprovalStatusLeaveRequest = "Rejected" Then
                                    lblFinishWorflow.Text = "Yes"
                                Else
                                    lblFinishWorflow.Text = "No"
                                End If

                                Dim cAuditTrail As New clsHRD
                                cAuditTrail.PICByLeaveRequest = Session("UserPK")
                                cAuditTrail.PICDateLeaveRequest = Date.Now
                                cAuditTrail.PageLeaveRequest = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                                cAuditTrail.DescriptionLeaveRequest = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                                If Not cAuditTrail.CreateAccessTrailLeaveRequest(strErrorMessage) Then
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
        Response.Redirect("HRDLeaveRequestApproval_View.aspx")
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

            Dim cLeaveRequest As New clsHRD
            cLeaveRequest.PKLeaveRequest = Session("HRDLeaveRequestApproval_Detail.Pk")
            cLeaveRequest.ApprovalRemaksLeaveRequest = "Approved By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cLeaveRequest.FkPICByEditorLeaveRequest = Session("UserPK")
            'cLeaveRequest.CodeEmployeeLeaveRequest = txtcode.Text
            'cPurchaseRequest.PICDateLeaveRequest = Date.Now
            'cPurchaseRequest.PICBranch = Session("BranchId")
            cLeaveRequest.EditorLeaveRequest = Session("PkPosition")
            If cLeaveRequest.ApproveLeaveRequest(strErrorMessage) Then
                Dim cAuditTrail As New clsHRD
                cAuditTrail.TypeLeaveRequest = "Approval Approve"
                cAuditTrail.PICByLeaveRequest = Session("UserPK")
                cAuditTrail.PICDateLeaveRequest = Date.Now
                cAuditTrail.PageLeaveRequest = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionLeaveRequest = "Approve " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCodeApproval.Text
                If Not cAuditTrail.CreateActionTrailLeaveRequest(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("HRDLeaveRequestApproval_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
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

            Dim cEmployeeMutasion As New clsHRD
            cEmployeeMutasion.PKLeaveRequest = Session("HRDLeaveRequestApproval_Detail.Pk")
            cEmployeeMutasion.ApprovalRemaksLeaveRequest = "Pending By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cEmployeeMutasion.FkPICByEditorLeaveRequest = Session("UserPK")
            'cEmployeeMutasion.PICDateLeaveRequest = Date.Now
            'cPurchaseRequest.PICBranch = Session("BranchId")
            cEmployeeMutasion.EditorLeaveRequest = Session("PkPosition")
            If cEmployeeMutasion.PendingLeaveRequest(strErrorMessage) Then
                Dim cAuditTrail As New clsHRD
                cAuditTrail.TypeLeaveRequest = "Approval Pending"
                cAuditTrail.PICByLeaveRequest = Session("UserPK")
                cAuditTrail.PICDateLeaveRequest = Date.Now
                cAuditTrail.PageLeaveRequest = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionLeaveRequest = "Pending " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCodeApproval.Text
                If Not cAuditTrail.CreateActionTrailLeaveRequest(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("HRDLeaveRequestApproval_View.aspx")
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

            Dim cEmployeeMutasion As New clsHRD
            cEmployeeMutasion.PKLeaveRequest = Session("HRDLeaveRequestApproval_Detail.Pk")
            cEmployeeMutasion.ApprovalRemaksLeaveRequest = "Reject By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cEmployeeMutasion.FkPICByEditorLeaveRequest = Session("UserPK")
            'cEmployeeMutasion.PICDateLeaveRequest = Date.Now
            'cPurchaseRequest.PICBranch = Session("BranchId")
            cEmployeeMutasion.EditorLeaveRequest = Session("PkPosition")
            If cEmployeeMutasion.RejectLeaveRequest(strErrorMessage) Then
                Dim cAuditTrail As New clsHRD
                cAuditTrail.TypeLeaveRequest = "Approval Reject"
                cAuditTrail.PICByLeaveRequest = Session("UserPK")
                cAuditTrail.PICDateLeaveRequest = Date.Now
                cAuditTrail.PageLeaveRequest = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionLeaveRequest = "Reject " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCodeApproval.Text
                If Not cAuditTrail.CreateActionTrailLeaveRequest(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("HRDLeaveRequestApproval_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class