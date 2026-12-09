Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class BankReconciliationApproval_Detail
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
                            If String.IsNullOrEmpty(Session("BankReconciliationApproval.Code")) Then
                                Response.Redirect("BankReconciliationApproval_View.aspx")
                            End If
                            Dim PkId As String = Session("BankReconciliationApproval.Code")

                            Dim cBankRecon As New clsFinCon
                            cBankRecon.PkBankReconciliation = PkId
                            If cBankRecon.RetrieveBankReconciliationbypk(strErrorMessage) Then
                                txtBRCode.Text = cBankRecon.BRCode
                                txtBRDate.Text = cBankRecon.BRDate.ToString("dd-MMM-yyyy")
                                hfPlant.Value = cBankRecon.FkBranchBR
                                txtPlant.Text = cBankRecon.BranchCodeBR
                                hfAR.Value = cBankRecon.FkARVoucher
                                txtARCode.Text = cBankRecon.ARVoucherCode

                                txtReceivableType.Text = cBankRecon.ReceivableTypeBR
                                txtPaymentType.Text = cBankRecon.PaymentTypeBR

                                txtTotalReceive.Text = FormatNumber(cBankRecon.TotalReceiveBR, 2)
                                txtDescription.Text = cBankRecon.DescHeaderBR.Replace("[newline]", Environment.NewLine)


                                lblCreatedBy.Text = cBankRecon.CreatedByBR
                                lblLastApprovedBy.Text = cBankRecon.LastApprovedByBR
                                lblLastApprovalDate.Text = cBankRecon.LastEditorDateBR
                                lblApprovalRemarks.Text = cBankRecon.ApprovalRemarksBR
                                lblApprovalStatus.Text = cBankRecon.ApprovalStatusBR

                                If lblApprovalStatus.Text = "Full Approved" Then
                                    lblFinish.Text = "Yes"
                                Else
                                    lblFinish.Text = "No"
                                End If

                            Else
                                Throw New Exception(strErrorMessage)
                            End If


                            Dim cAuditTrail As New clsFinCon
                            cAuditTrail.PICByBR = Session("UserPK")
                            cAuditTrail.PICDateBR = Date.Now
                            cAuditTrail.PageBR = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionBR = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailBankReconciliation(strErrorMessage) Then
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
        Response.Redirect("BankReconciliationApproval_View.aspx")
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

            Dim cBankRecon As New clsFinCon
            cBankRecon.PkBankReconciliation = Session("BankReconciliationApproval.Code")
            cBankRecon.ApprovalRemarksBR = "Approved By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cBankRecon.FkPICByEditorBR = Session("UserPK")
            'cPaymentVoucher.LastEditDatePaymentVoucher = Date.Now
            cBankRecon.EditorPositionBR = Session("PkPosition")

            If cBankRecon.ApproveBankReconciliation(strErrorMessage) Then
                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeBR = "Approval Approve"
                cAuditTrail.PICByBR = Session("UserPK")
                cAuditTrail.PICDateBR = Date.Now
                cAuditTrail.PageBR = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionBR = "Approve " & cBankRecon.BRCode
                If Not cAuditTrail.CreateActionTrailBankReconciliation(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("BankReconciliationApproval_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    Protected Sub btnPending_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPending.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtRemarks.Text) Then
                strErrorMessage += "Remarks Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cBankRecon As New clsFinCon
            cBankRecon.PkBankReconciliation = Session("BankReconciliationApproval.Code")
            cBankRecon.ApprovalRemarksBR = "Pending By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cBankRecon.FkPICByEditorBR = Session("UserPK")
            'cPaymentVoucher.LastEditDatePaymentVoucher = Date.Now
            cBankRecon.EditorPositionBR = Session("PkPosition")
            If cBankRecon.PendingBankReconciliation(strErrorMessage) Then
                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeBR = "Approval Pending"
                cAuditTrail.PICByBR = Session("UserPK")
                cAuditTrail.PICDateBR = Date.Now
                cAuditTrail.PageBR = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionBR = "Pending " & cBankRecon.BRCode
                If Not cAuditTrail.CreateActionTrailBankReconciliation(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("BankReconciliationApproval_View.aspx")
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

            Dim cBankRecon As New clsFinCon
            cBankRecon.PkBankReconciliation = Session("BankReconciliationApproval.Code")
            cBankRecon.ApprovalRemarksBR = "Rejected By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cBankRecon.FkPICByEditorBR = Session("UserPK")
            'cPaymentVoucher.LastEditDatePaymentVoucher = Date.Now
            cBankRecon.EditorPositionBR = Session("PkPosition")
            If cBankRecon.RejectBankReconciliation(strErrorMessage) Then
                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypePV = "Approval Reject"
                cAuditTrail.PICByPV = Session("UserPK")
                cAuditTrail.PICDatePV = Date.Now
                cAuditTrail.PagePV = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionPV = "Reject " & cBankRecon.BRCode
                If Not cAuditTrail.CreateActionTrailBankReconciliation(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("BankReconciliationApproval_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

End Class