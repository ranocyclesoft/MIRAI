Imports System.IO
Imports ClsMaxfoss
Imports System.Data.SqlClient

Public Class RejectAnalysisApproval_Detail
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

                            If String.IsNullOrEmpty(Session("RejectAnalysisApproval_Detail.Pk")) Then
                                Response.Redirect("RejectAnalysisApproval_View.aspx")
                            End If
                            Dim PkId As String = Session("RejectAnalysisApproval_Detail.Pk")

                            Dim cRejectAnalysis As New ClsQC
                            cRejectAnalysis.Pk_TrRejectAnalysis = PkId
                            If cRejectAnalysis.RetrieveRejectAnalysisByPk(dsData, strErrorMessage) Then
                                txtrejectcode.Text = cRejectAnalysis.RejectAnalysisCode
                                txtrejectdate.Text = cRejectAnalysis.RejectAnalysisDate.ToString("dd-MMM-yyyy")
                                txtWoReject.Text = cRejectAnalysis.WorkOrderReject
                                'txtmachinereject.Text = cRejectAnalysis.MachineReject
                                txtplantReject.Text = cRejectAnalysis.PlantReject
                                txtitemrejectcode.Text = cRejectAnalysis.ItemReject
                                txtitemrejectname.Text = cRejectAnalysis.ItemNameReject
                                DropDownList1.SelectedValue = cRejectAnalysis.TypeReject
                                RdbCustType.SelectedValue = cRejectAnalysis.StockType
                                DropDownList2.SelectedValue = cRejectAnalysis.RejectDestination
                                txtwh.Text = cRejectAnalysis.WarehouseReject


                                lblCreatedBy.Text = cRejectAnalysis.CreatorByReject
                                lblLastApprovedBy.Text = cRejectAnalysis.LastEditorByReject
                                lblLastApprovalDate.Text = cRejectAnalysis.LastEditorDateReject
                                lblApprovalRemarks.Text = cRejectAnalysis.ApprovalRemarksRejectAnalysis
                                lblApprovalStatus.Text = cRejectAnalysis.ApprovalStatusRejectAnalysis

                                If lblApprovalStatus.Text = "Full Approved" Then
                                    lblFinish.Text = "Yes"
                                Else
                                    lblFinish.Text = "No"
                                End If

                            End If

                            Dim dsDataDetail As New DataTable
                            If cRejectAnalysis.RetrieveDetilRejectAnalysis(dsDataDetail, strErrorMessage) Then

                                ViewState("RejectAnalysisApproval_Detail.dtWeight") = dsDataDetail
                                If dsDataDetail.Rows.Count = 0 Then
                                    dsDataDetail.Rows.Add()
                                    gvWeight.DataSource = dsDataDetail
                                    gvWeight.DataBind()

                                Else
                                    gvWeight.DataSource = dsDataDetail
                                    gvWeight.DataBind()
                                End If
                            End If

                            Dim cAuditTrail As New ClsQC
                            cAuditTrail.PICByRejectAnalysis = Session("UserPK")
                            cAuditTrail.PICDateRejectAnalysis = Date.Now
                            cAuditTrail.PageRejectAnalysis = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionRejectAnalysis = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailRejectAnalysis(strErrorMessage) Then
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
        Response.Redirect("RejectAnalysisApproval_View.aspx")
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

            Dim cRejectAnalysis As New ClsQC
            cRejectAnalysis.Pk_TrRejectAnalysis = Session("RejectAnalysisApproval_Detail.Pk")
            cRejectAnalysis.ApprovalRemarksRejectAnalysis = "Approved By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cRejectAnalysis.FkPICPositionReject = Session("UserPK")
            'cPurchaseRequest.PICDateLeaveRequest = Date.Now
            'cPurchaseRequest.PICBranch = Session("BranchId")
            cRejectAnalysis.EditorPositionRejectAnalysis = Session("PkPosition")
            If cRejectAnalysis.ApproveRejectAnalysis(strErrorMessage) Then
                Dim cAuditTrail As New ClsQC
                cAuditTrail.TypeRejectAnalysis = "Approval Approve"
                cAuditTrail.PICByRejectAnalysis = Session("UserPK")
                cAuditTrail.PICDateRejectAnalysis = Date.Now
                cAuditTrail.PageRejectAnalysis = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionRejectAnalysis = "Approve " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtrejectcode.Text
                If Not cAuditTrail.CreateActionTrailRejectAnalysis(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("RejectAnalysisApproval_View.aspx")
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

            Dim cRejectAnalysis As New ClsQC
            cRejectAnalysis.Pk_TrRejectAnalysis = Session("RejectAnalysisApproval_Detail.Pk")
            cRejectAnalysis.ApprovalRemarksRejectAnalysis = "Pending By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cRejectAnalysis.FkPICPositionReject = Session("UserPK")
            'cEmployeeMutasion.PICDateApplication = Date.Now
            'cPurchaseRequest.PICBranch = Session("BranchId")
            cRejectAnalysis.EditorPositionRejectAnalysis = Session("PkPosition")
            If cRejectAnalysis.PendingRejectAnalysis(strErrorMessage) Then
                Dim cAuditTrail As New ClsQC
                cAuditTrail.TypeRejectAnalysis = "Approval Pending"
                cAuditTrail.PICByRejectAnalysis = Session("UserPK")
                cAuditTrail.PICDateRejectAnalysis = Date.Now
                cAuditTrail.PageRejectAnalysis = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionRejectAnalysis = "Pending " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtrejectcode.Text
                If Not cAuditTrail.CreateActionTrailRejectAnalysis(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("RejectAnalysisApproval_View.aspx")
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

            Dim cRejectAnalysis As New ClsQC
            cRejectAnalysis.Pk_TrRejectAnalysis = Session("RejectAnalysisApproval_Detail.Pk")
            cRejectAnalysis.ApprovalRemarksRejectAnalysis = "Reject By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cRejectAnalysis.FkPICPositionReject = Session("UserPK")
            'cEmployeeMutasion.PICDateApplication = Date.Now
            'cPurchaseRequest.PICBranch = Session("BranchId")
            cRejectAnalysis.EditorPositionRejectAnalysis = Session("PkPosition")
            If cRejectAnalysis.RejectAnalysis(strErrorMessage) Then
                Dim cAuditTrail As New ClsQC
                cAuditTrail.TypeRejectAnalysis = "Approval Reject"
                cAuditTrail.PICByRejectAnalysis = Session("UserPK")
                cAuditTrail.PICDateRejectAnalysis = Date.Now
                cAuditTrail.PageRejectAnalysis = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionRejectAnalysis = "Reject " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtrejectcode.Text
                If Not cAuditTrail.CreateActionTrailRejectAnalysis(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("RejectAnalysisApproval_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class