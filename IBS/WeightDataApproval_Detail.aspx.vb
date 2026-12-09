Imports System.IO
Imports ClsMaxfoss
Imports System.Data.SqlClient

Public Class WeightDataApproval_Detail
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

                            If String.IsNullOrEmpty(Session("WeightDataApprovalDetail.Pk")) Then
                                Response.Redirect("WeightDataApproval_View.aspx")
                            End If
                            Dim PkId As String = Session("WeightDataApprovalDetail.Pk")

                            Dim cWeightData As New ClsQC
                            cWeightData.Pk_TrWeightData = PkId
                            If cWeightData.RetrieveWeightDataByPk(dsData, strErrorMessage) Then
                                txtweightcode.Text = cWeightData.WeightDataCode
                                txtweightdate.Text = cWeightData.WeightDate.ToString("dd-MMM-yyyy")
                                txtWoReject.Text = cWeightData.FkWorkOrderWeightData
                                txtitemrejectcode.Text = cWeightData.ItemCodeWeight
                                txtitemrejectname.Text = cWeightData.ItemNameWeight
                                txtplantweight.Text = cWeightData.PlantWeight

                                lblCreatedBy.Text = cWeightData.CreatorByWeightData
                                lblLastApprovedBy.Text = cWeightData.LastEditorByWeightData
                                lblLastApprovalDate.Text = cWeightData.LastEditDateWeightData
                                lblApprovalRemarks.Text = cWeightData.ApprovalRemarksWeightData
                                lblApprovalStatus.Text = cWeightData.ApprovalStatusWeightData

                                If lblApprovalStatus.Text = "Full Approved" Then
                                    lblFinish.Text = "Yes"
                                Else
                                    lblFinish.Text = "No"
                                End If

                            End If

                            Dim dsDataDetail As New DataSet
                            If cWeightData.RetrieveDetilWeightData(dsDataDetail, strErrorMessage) Then
                                Dim dtWeight As DataTable = dsDataDetail.Tables(0)
                                gvWeight.DataSource = dtWeight
                                gvWeight.DataBind()
                                ViewState("WeightDataApproval_Detail.dtWeight") = dtWeight
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsQC
                            cAuditTrail.PICByWeightData = Session("UserPK")
                            cAuditTrail.PICDateWeightData = Date.Now
                            cAuditTrail.PageWeightData = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionWeightData = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailWeightData(strErrorMessage) Then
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
        Response.Redirect("WeightDataApproval_View.aspx")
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

            Dim cWeightData As New ClsQC
            cWeightData.Pk_TrWeightData = Session("WeightDataApprovalDetail.Pk")
            cWeightData.ApprovalRemarksWeightData = "Approved By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cWeightData.FkPICPositionWeight = Session("UserPK")
            'cPurchaseRequest.PICDateLeaveRequest = Date.Now
            'cPurchaseRequest.PICBranch = Session("BranchId")
            cWeightData.EditorPositionWeightData = Session("PkPosition")
            If cWeightData.ApproveWeightData(strErrorMessage) Then
                Dim cAuditTrail As New ClsQC
                cAuditTrail.TypeWeightData = "Approval Approve"
                cAuditTrail.PICByWeightData = Session("UserPK")
                cAuditTrail.PICDateWeightData = Date.Now
                cAuditTrail.PageWeightData = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionWeightData = "Approve " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtweightcode.Text
                If Not cAuditTrail.CreateActionTrailWeightData(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("WeightDataApproval_View.aspx")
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

            Dim cWeightData As New ClsQC
            cWeightData.Pk_TrWeightData = Session("WeightDataApprovalDetail.Pk")
            cWeightData.ApprovalRemarksWeightData = "Pending By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cWeightData.FkPICPositionWeight = Session("UserPK")
            'cEmployeeMutasion.PICDateApplication = Date.Now
            'cPurchaseRequest.PICBranch = Session("BranchId")
            cWeightData.EditorPositionWeightData = Session("PkPosition")
            If cWeightData.PendingWeightData(strErrorMessage) Then
                Dim cAuditTrail As New ClsQC
                cAuditTrail.TypeWeightData = "Approval Pending"
                cAuditTrail.PICByWeightData = Session("UserPK")
                cAuditTrail.PICDateWeightData = Date.Now
                cAuditTrail.PageWeightData = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionWeightData = "Pending " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtweightcode.Text
                If Not cAuditTrail.CreateActionTrailWeightData(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("WeightDataApproval_View.aspx")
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

            Dim cWeightData As New ClsQC
            cWeightData.Pk_TrWeightData = Session("RejectAnalysisApproval_Detail.Pk")
            cWeightData.ApprovalRemarksWeightData = "Reject By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cWeightData.FkPICPositionWeight = Session("UserPK")
            'cEmployeeMutasion.PICDateApplication = Date.Now
            'cPurchaseRequest.PICBranch = Session("BranchId")
            cWeightData.EditorPositionWeightData = Session("PkPosition")
            If cWeightData.RejectWeightData(strErrorMessage) Then
                Dim cAuditTrail As New ClsQC
                cAuditTrail.TypeWeightData = "Approval Reject"
                cAuditTrail.PICByWeightData = Session("UserPK")
                cAuditTrail.PICDateWeightData = Date.Now
                cAuditTrail.PageWeightData = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionWeightData = "Reject " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtweightcode.Text
                If Not cAuditTrail.CreateActionTrailWeightData(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("WeightDataApproval_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class