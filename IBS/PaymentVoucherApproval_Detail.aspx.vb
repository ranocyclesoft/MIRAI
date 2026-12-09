Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class PaymentVoucherApproval_Detail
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
                            If String.IsNullOrEmpty(Session("PaymentVoucherApproval.Code")) Then
                                Response.Redirect("PaymentVoucherApproval_View.aspx")
                            End If
                            Dim PkId As String = Session("PaymentVoucherApproval.Code")

                            Dim cPaymentVoucher As New clsFinCon
                            cPaymentVoucher.PkPaymentVoucher = PkId
                            If cPaymentVoucher.RetrievePaymentVoucherbypk(strErrorMessage) Then
                                txtPVCode.Text = cPaymentVoucher.PVCode
                                txtPVDate.Text = cPaymentVoucher.PvDate.ToString("dd-MMM-yyyy")
                                ddlPayment.Text = cPaymentVoucher.Payment
                                ddlPaymentType.Text = cPaymentVoucher.PaymentTypePV
                                hfPlant.Value = cPaymentVoucher.FkBranchPV
                                txtPlant.Text = cPaymentVoucher.BranchCodePV
                                hfSupplier.Value = cPaymentVoucher.FkSupplierPV
                                txtSupplier.Text = cPaymentVoucher.SupplierNamePV
                                txtDescription.Text = cPaymentVoucher.DescHeaderPV.Replace("[newline]", Environment.NewLine)

                                If ddlPayment.Text = 1 Then
                                    CashLoanPayment.Visible = False
                                    SalaryPayment.Visible = False
                                    VendorPaymentTransfer.Visible = False
                                    VendorPaymentCash.Visible = True
                                    DetailSI.Visible = True
                                    Supplier1.Visible = True
                                    Supplier2.Visible = True

                                    ddlPaymentType.Enabled = True

                                ElseIf ddlPayment.Text = 2 Then
                                    CashLoanPayment.Visible = True
                                    SalaryPayment.Visible = False
                                    VendorPaymentTransfer.Visible = False
                                    VendorPaymentCash.Visible = False

                                    ddlPaymentType.Enabled = False
                                    DetailSI.Visible = False
                                    Supplier1.Visible = False
                                    Supplier2.Visible = False


                                ElseIf ddlPayment.Text = 3 Then
                                    CashLoanPayment.Visible = False
                                    SalaryPayment.Visible = True
                                    VendorPaymentTransfer.Visible = False
                                    VendorPaymentCash.Visible = False

                                    ddlPaymentType.Enabled = False
                                    DetailSI.Visible = False
                                    Supplier1.Visible = False
                                    Supplier2.Visible = False


                                End If


                                If ddlPayment.Text = 1 And ddlPaymentType.Text = 1 Then
                                    VendorPaymentCash.Visible = True
                                    VendorPaymentTransfer.Visible = False

                                ElseIf ddlPayment.Text = 1 And ddlPaymentType.Text = 4 Then
                                    VendorPaymentCash.Visible = True
                                    VendorPaymentTransfer.Visible = False


                                ElseIf ddlPayment.Text = 1 And (ddlPaymentType.Text <> 4 Or ddlPaymentType.Text <> 1) Then
                                    VendorPaymentCash.Visible = False
                                    VendorPaymentTransfer.Visible = True


                                    If ddlPaymentType.Text = 2 Then
                                        BankSupplier.Visible = True

                                        ReqPettyCash.Visible = False
                                    ElseIf ddlPaymentType.Text = 5 Then

                                        ReqPettyCash.Visible = True
                                        BankSupplier.Visible = False
                                    End If

                                End If



                                If ddlPayment.Text = 2 And ddlPaymentType.Text = 2 Then
                                    CashLoanPayment.Visible = True

                                ElseIf ddlPayment.Text = 2 And ddlPaymentType.Text <> 2 Then
                                    VendorPaymentCash.Visible = False
                                    VendorPaymentTransfer.Visible = False
                                    CashLoanPayment.Visible = False
                                    SalaryPayment.Visible = False

                                End If



                                If ddlPayment.Text = 3 And ddlPaymentType.Text = 2 Then
                                    SalaryPayment.Visible = True

                                ElseIf ddlPayment.Text = 3 And ddlPaymentType.Text <> 2 Then
                                    VendorPaymentCash.Visible = False
                                    VendorPaymentTransfer.Visible = False
                                    CashLoanPayment.Visible = False
                                    SalaryPayment.Visible = False


                                End If


                                If ddlPayment.Text = 1 Then
                                    ddlPayment.Text = "Vendor Payment"
                                ElseIf ddlPayment.Text = 2 Then
                                    ddlPayment.Text = "Cash Loan Payment"
                                ElseIf ddlPayment.Text = 3 Then
                                    ddlPayment.Text = "Salary Payment"
                                End If

                                If ddlPaymentType.Text = 1 Then
                                    ddlPaymentType.Text = "Cash"
                                ElseIf ddlPaymentType.Text = 2 Then
                                    ddlPaymentType.Text = "Transfer"
                                ElseIf ddlPaymentType.Text = 3 Then
                                    ddlPaymentType.Text = "Cheque/Giro"
                                ElseIf ddlPaymentType.Text = 4 Then
                                    ddlPaymentType.Text = "Letter Of Credit"
                                ElseIf ddlPaymentType.Text = 5 Then
                                    ddlPaymentType.Text = "Petty Cash"
                                End If


                                txtDocCode.Text = cPaymentVoucher.DocCode
                                hfRequest.Value = cPaymentVoucher.FkRequest
                                txtRequest.Text = cPaymentVoucher.EmpName
                                hfBankAll.Value = cPaymentVoucher.FkBankPVAll
                                txtBankAll.Text = cPaymentVoucher.BankNameAll
                                hfBank.Value = cPaymentVoucher.FkBankPV
                                txtBank.Text = cPaymentVoucher.BankNamePV
                                txtAdminBank.Text = cPaymentVoucher.AdminBank
                                txtAccNo.Text = cPaymentVoucher.AccNoPV
                                txtReceiptBy.Text = cPaymentVoucher.ReceiptBy
                                txtDocDate.Text = cPaymentVoucher.DocDate
                                txtTotalPayment.Text = cPaymentVoucher.TotalPayment


                                txtDocCodeCash.Text = cPaymentVoucher.DocCodeCash
                                txtNameCash.Text = cPaymentVoucher.NameCash
                                txtDateCash.Text = cPaymentVoucher.DateCash
                                txtTotalCash.Text = cPaymentVoucher.TotalCash

                                txtDocCodeCL.Text = cPaymentVoucher.DocCodeCL
                                hfCashLoan.Value = cPaymentVoucher.FkCashLoanPayment
                                txtCashLoan.Text = cPaymentVoucher.CashBondNo
                                hfBankCL.Value = cPaymentVoucher.FkBankCL
                                txtBankCL.Text = cPaymentVoucher.BankNameCL
                                txtAccNoCL.Text = cPaymentVoucher.AccNoCL
                                txtAccNameCL.Text = cPaymentVoucher.AccNameCL
                                txtDocDateCL.Text = cPaymentVoucher.DocDateCL
                                txtTotalCL.Text = cPaymentVoucher.TotalCL

                                txtDocCodeSalary.Text = cPaymentVoucher.DocCodeSalary
                                hfSalary.Value = cPaymentVoucher.FkSalaryPayment
                                txtSalary.Text = cPaymentVoucher.SalaryCode
                                hfBankSalary.Value = cPaymentVoucher.FkBankSalary
                                txtBankSalary.Text = cPaymentVoucher.BankSalary
                                txtAccNoSalary.Text = cPaymentVoucher.AccNoSalary
                                txtAccNameSalary.Text = cPaymentVoucher.AccNameSalary
                                txtDocDateSalary.Text = cPaymentVoucher.DocDateSalary
                                txtTotalSalary.Text = cPaymentVoucher.TotalSalary




                                lblCreatedBy.Text = cPaymentVoucher.CreatedByPV
                                lblLastApprovedBy.Text = cPaymentVoucher.LastApprovedByPV
                                lblLastApprovalDate.Text = cPaymentVoucher.LastEditorDate
                                lblApprovalRemarks.Text = cPaymentVoucher.ApprovalRemarksPV
                                lblApprovalStatus.Text = cPaymentVoucher.ApprovalStatusPV

                                If lblApprovalStatus.Text = "Full Approved" Then
                                    lblFinish.Text = "Yes"
                                Else
                                    lblFinish.Text = "No"
                                End If

                                Dim dsDataDetail As New DataTable
                                If cPaymentVoucher.RetrievePaymentVoucherDetail(dsDataDetail, strErrorMessage) Then

                                    ViewState("dtAccount") = dsDataDetail
                                    If dsDataDetail.Rows.Count = 0 Then
                                        dsDataDetail.Rows.Add()
                                        gvInvoice.DataSource = dsDataDetail
                                        gvInvoice.DataBind()

                                    Else
                                        gvInvoice.DataSource = dsDataDetail
                                        gvInvoice.DataBind()
                                    End If
                                End If
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsFinCon
                            cAuditTrail.PICByPV = Session("UserPK")
                            cAuditTrail.PICDatePV = Date.Now
                            cAuditTrail.PagePV = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionPV = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailPaymentVoucher(strErrorMessage) Then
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
        Response.Redirect("PaymentVoucherApproval_View.aspx")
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

            Dim cPaymentVoucher As New clsFinCon
            cPaymentVoucher.PkPaymentVoucher = Session("PaymentVoucherApproval.Code")
            cPaymentVoucher.ApprovalRemarksPV = "Approved By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cPaymentVoucher.FkPICByEditorPV = Session("UserPK")
            'cPaymentVoucher.LastEditDatePaymentVoucher = Date.Now
            cPaymentVoucher.EditorPositionPV = Session("PkPosition")

            If cPaymentVoucher.ApprovePaymentVoucher(strErrorMessage) Then
                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypePV = "Approval Approve"
                cAuditTrail.PICByPV = Session("UserPK")
                cAuditTrail.PICDatePV = Date.Now
                cAuditTrail.PagePV = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionPV = "Approve " & cPaymentVoucher.PVCode
                If Not cAuditTrail.CreateActionTrailPaymentVoucher(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("PaymentVoucherApproval_View.aspx")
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

            Dim cPaymentVoucher As New clsFinCon
            cPaymentVoucher.PkPaymentVoucher = Session("PaymentVoucherApproval.Code")
            cPaymentVoucher.ApprovalRemarksPV = "Pending By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cPaymentVoucher.FkPICByEditorPV = Session("UserPK")
            'cPaymentVoucher.LastEditDatePaymentVoucher = Date.Now
            cPaymentVoucher.EditorPositionPV = Session("PkPosition")
            If cPaymentVoucher.PendingPaymentVoucher(strErrorMessage) Then
                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypePV = "Approval Pending"
                cAuditTrail.PICByPV = Session("UserPK")
                cAuditTrail.PICDatePV = Date.Now
                cAuditTrail.PagePV = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionPV = "Pending " & cPaymentVoucher.PVCode
                If Not cAuditTrail.CreateActionTrailPaymentVoucher(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("PaymentVoucherApproval_View.aspx")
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

            Dim cPaymentVoucher As New clsFinCon
            cPaymentVoucher.PkPaymentVoucher = Session("PaymentVoucherApproval.Code")
            cPaymentVoucher.ApprovalRemarksPV = "Rejected By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cPaymentVoucher.FkPICByEditorPV = Session("UserPK")
            'cPaymentVoucher.LastEditDatePaymentVoucher = Date.Now
            cPaymentVoucher.EditorPositionPV = Session("PkPosition")
            If cPaymentVoucher.RejectPaymentVoucher(strErrorMessage) Then
                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypePV = "Approval Reject"
                cAuditTrail.PICByPV = Session("UserPK")
                cAuditTrail.PICDatePV = Date.Now
                cAuditTrail.PagePV = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionPV = "Reject " & cPaymentVoucher.PVCode
                If Not cAuditTrail.CreateActionTrailPaymentVoucher(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("PaymentVoucherApproval_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

End Class