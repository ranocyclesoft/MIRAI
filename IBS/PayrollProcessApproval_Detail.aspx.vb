Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class PayrollProcessApproval_Detail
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
                            If String.IsNullOrEmpty(Session("PayrollProcessApproval.Code")) Then
                                Response.Redirect("PayrollProcessApproval_View.aspx")
                            End If
                            Dim PkId As String = Session("PayrollProcessApproval.Code")

                            Dim cPayrollProcess As New clsHRD
                            cPayrollProcess.PkPayrollProcess = PkId
                            If cPayrollProcess.RetrievePayrollProcessbypk(strErrorMessage) Then
                                txtPayrollProcessCode.Text = cPayrollProcess.ResultPayrollCode
                                txtPayrollProcessDate.Text = cPayrollProcess.ResultPayrollDate.ToString("dd-MMM-yyyy")
                                txtBatch.Text = cPayrollProcess.ResultBatch
                                txtProcess.Text = cPayrollProcess.ResultSalaryOrTHR
                                txtTotal.Text = cPayrollProcess.TotalPayroll

                                'lblCreatedBy.Text = cPayrollProcess.CreatedByPR
                                'lblLastApprovedBy.Text = cPayrollProcess.LastApprovedByPR
                                'lblLastApprovalDate.Text = cPayrollProcess.LastEditorDate
                                'lblApprovalRemarks.Text = cPayrollProcess.ApprovalRemarksPR
                                'lblApprovalStatus.Text = cPayrollProcess.ApprovalStatusPR

                                'If lblApprovalStatus.Text = "Full Approved" Then
                                '    lblFinish.Text = "Yes"
                                'Else
                                '    lblFinish.Text = "No"
                                'End If

                                Dim dsDataDetail As New DataTable
                                If cPayrollProcess.RetrievePayrollProcessbypkDetail(dsDataDetail, strErrorMessage) Then

                                    ViewState("dtAccount") = dsDataDetail
                                    If dsDataDetail.Rows.Count = 0 Then
                                        dsDataDetail.Rows.Add()
                                        gvItem.DataSource = dsDataDetail
                                        gvItem.DataBind()

                                    Else
                                        gvItem.DataSource = dsDataDetail
                                        gvItem.DataBind()
                                    End If
                                End If
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICByPayrollProcess = Session("UserPK")
                            cAuditTrail.PICDatePayrollProcess = Date.Now
                            cAuditTrail.PagePayrollProcess = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionPayrollProcess = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailPayrollProcess(strErrorMessage) Then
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
        Response.Redirect("PayrollProcessApproval_View.aspx")
    End Sub

    Protected Sub btnApprove_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnApprove.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtRemarks.Text) Then
                strErrorMessage += "Remarks Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cPayrollProcess As New clsHRD
            cPayrollProcess.PkPayrollProcess = Session("PayrollProcessApproval.Code")
            cPayrollProcess.ApprovalRemarksPayroll = "Approved By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cPayrollProcess.FkPICByEditorPayroll = Session("UserPK")
            'cPayrollProcess.LastEditDatePayrollProcess = Date.Now
            cPayrollProcess.EditorPositionPayroll = Session("PkPosition")
            If cPayrollProcess.ApprovePayrollProcess(strErrorMessage) Then
                Dim cAuditTrail As New clsHRD
                cAuditTrail.TypePayrollProcess = "Approval Approve"
                cAuditTrail.PICByPayrollProcess = Session("UserPK")
                cAuditTrail.PICDatePayrollProcess = Date.Now
                cAuditTrail.PagePayrollProcess = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionPayrollProcess = "Approve " & cPayrollProcess.ResultPayrollCode
                If Not cAuditTrail.CreateActionTrailPayrollProcess(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("PayrollProcessApproval_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    Protected Sub btReject_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btReject.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtRemarks.Text) Then
                strErrorMessage += "Remarks Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cPayrollProcess As New clsHRD
            cPayrollProcess.PkPayrollProcess = Session("PayrollProcessApproval.Code")
            cPayrollProcess.ApprovalRemarksPayroll = "Rejected By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cPayrollProcess.FkPICByEditorPayroll = Session("UserPK")
            'cPayrollProcess.LastEditDatePayrollProcess = Date.Now
            cPayrollProcess.EditorPositionPayroll = Session("PkPosition")
            If cPayrollProcess.RejectPayrollProcess(strErrorMessage) Then
                Dim cAuditTrail As New clsHRD
                cAuditTrail.TypePayrollProcess = "Approval Reject"
                cAuditTrail.PICByPayrollProcess = Session("UserPK")
                cAuditTrail.PICDatePayrollProcess = Date.Now
                cAuditTrail.PagePayrollProcess = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionPayrollProcess = "Reject " & cPayrollProcess.ResultPayrollCode
                If Not cAuditTrail.CreateActionTrailPayrollProcess(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("PayrollProcessApproval_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class