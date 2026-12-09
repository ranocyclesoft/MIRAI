Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Partial Public Class ApplicationApproval_Detail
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

                            If String.IsNullOrEmpty(Session("HRDEmployeeMutasionApproval_Detail.Pk")) Then
                                Response.Redirect("HRDEmployeeMutasionApproval_Detail.aspx")
                            End If
                            Dim PkId As String = Session("HRDEmployeeMutasionApproval_Detail.Pk")

                            Dim cEmployeeMutasion As New clsHRD
                            cEmployeeMutasion.PKApplication = PkId
                            If cEmployeeMutasion.RetrieveApplications(dsData, strErrorMessage) Then
                                txtCodeApproval.Text = cEmployeeMutasion.CodeApplication
                                txtdescription.Text = cEmployeeMutasion.DescriptionApplication
                                txtName.Text = cEmployeeMutasion.NameMutasion
                                txtNik.Text = cEmployeeMutasion.NIKMutasion
                                txtDepartment.Text = cEmployeeMutasion.DepartmentApplication
                                txtPosition.Text = cEmployeeMutasion.PositionApp
                                txtType.Text = cEmployeeMutasion.Tittle1
                                txtDate.Text = cEmployeeMutasion.DateApplication.ToString("dd-MMM-yyyy")

                                lblCreatedBy.Text = cEmployeeMutasion.CreatorByMutasion
                                lblLastApprovedBy.Text = cEmployeeMutasion.LastEditorByMutasion
                                lblLastApprovalDate.Text = cEmployeeMutasion.LastEditorDateMutasion
                                lblApprovalRemarks.Text = cEmployeeMutasion.ApprovalRemaksMutasion
                                lblLastApprovalStatus.Text = cEmployeeMutasion.ApprovalStatusMutasion

                                If String.IsNullOrEmpty(cEmployeeMutasion.ApprovalRemaksMutasion) Then
                                    lblApprovalRemarks.Text = ""
                                Else
                                    lblApprovalRemarks.Text = cEmployeeMutasion.ApprovalRemaksMutasion.Replace("[newline]", Environment.NewLine)
                                End If
                                If cEmployeeMutasion.ApprovalStatusMutasion = "Full Approved" Or cEmployeeMutasion.ApprovalStatusMutasion = "Rejected" Then
                                    lblFinishWorflow.Text = "Yes"
                                Else
                                    lblFinishWorflow.Text = "No"
                                End If

                                Dim cAuditTrail As New clsHRD
                                cAuditTrail.PICByApplication = Session("UserPK")
                                cAuditTrail.PICDateApplication = Date.Now
                                cAuditTrail.PageApplication = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                                cAuditTrail.DescriptionApplication = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                                If Not cAuditTrail.CreateAccessTrailApplication(strErrorMessage) Then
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
        Response.Redirect("HRDEmployeeMutasionApproval_View.aspx")
    End Sub

    Protected Sub btnApprove_Click(sender As Object, e As EventArgs) Handles btnApprove.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtApprovalRemarks.Text) Then
                strErrorMessage += "Remarks Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cEmployeeMutasion As New clsHRD
            cEmployeeMutasion.PKApplication = Session("HRDEmployeeMutasionApproval_Detail.Pk")
            cEmployeeMutasion.ApprovalRemaksMutasion = "Approved By " & Session("Username") & " : " & txtApprovalRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cEmployeeMutasion.FkPICByEditorMutasion = Session("UserPK")
            'cEmployeeMutasion.PICDateApplication = Date.Now
            'cPurchaseRequest.PICBranch = Session("BranchId")
            cEmployeeMutasion.EditorPositionMutasion = Session("PkPosition")
            If cEmployeeMutasion.ApproveEmployeeMutasion(strErrorMessage) Then
                Dim cAuditTrail As New clsHRD
                cAuditTrail.TypeApplication = "Approval Approve"
                cAuditTrail.PICByApplication = Session("UserPK")
                cAuditTrail.PICDateApplication = Date.Now
                cAuditTrail.PageApplication = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionApplication = "Approve " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCodeApproval.Text
                If Not cAuditTrail.CreateActionTrailApplication(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("HRDEmployeeMutasionApproval_View.aspx")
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
            If String.IsNullOrEmpty(txtApprovalRemarks.Text) Then
                strErrorMessage += "Remarks Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cEmployeeMutasion As New clsHRD
            cEmployeeMutasion.PKApplication = Session("HRDEmployeeMutasionApproval_Detail.Pk")
            cEmployeeMutasion.ApprovalRemaksMutasion = "Pending By " & Session("Username") & " : " & txtApprovalRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cEmployeeMutasion.FkPICByEditorMutasion = Session("UserPK")
            'cEmployeeMutasion.PICDateApplication = Date.Now
            'cPurchaseRequest.PICBranch = Session("BranchId")
            cEmployeeMutasion.EditorPositionMutasion = Session("PkPosition")
            If cEmployeeMutasion.PendingEmployeeMutasion(strErrorMessage) Then
                Dim cAuditTrail As New clsHRD
                cAuditTrail.TypeApplication = "Approval Pending"
                cAuditTrail.PICByApplication = Session("UserPK")
                cAuditTrail.PICDateApplication = Date.Now
                cAuditTrail.PageApplication = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionApplication = "Pending " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCodeApproval.Text
                If Not cAuditTrail.CreateActionTrailApplication(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("HRDEmployeeMutasionApproval_View.aspx")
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
            If String.IsNullOrEmpty(txtApprovalRemarks.Text) Then
                strErrorMessage += "Remarks Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cEmployeeMutasion As New clsHRD
            cEmployeeMutasion.PKApplication = Session("HRDEmployeeMutasionApproval_Detail.Pk")
            cEmployeeMutasion.ApprovalRemaksMutasion = "Reject By " & Session("Username") & " : " & txtApprovalRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cEmployeeMutasion.FkPICByEditorMutasion = Session("UserPK")
            'cEmployeeMutasion.PICDateApplication = Date.Now
            'cPurchaseRequest.PICBranch = Session("BranchId")
            cEmployeeMutasion.EditorPositionMutasion = Session("PkPosition")
            If cEmployeeMutasion.RejectEmployeeMutasion(strErrorMessage) Then
                Dim cAuditTrail As New clsHRD
                cAuditTrail.TypeApplication = "Approval Reject"
                cAuditTrail.PICByApplication = Session("UserPK")
                cAuditTrail.PICDateApplication = Date.Now
                cAuditTrail.PageApplication = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionApplication = "Reject " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCodeApproval.Text
                If Not cAuditTrail.CreateActionTrailApplication(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("HRDEmployeeMutasionApproval_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class