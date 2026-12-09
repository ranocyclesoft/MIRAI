Imports ClsMaxfoss
Imports System.Data
Imports System.IO


Public Class ARVoucherApproval_Detail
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
                            If String.IsNullOrEmpty(Session("ARVoucherApproval.Code")) Then
                                Response.Redirect("ARVoucherApproval_View.aspx")
                            End If
                            Dim PkId As String = Session("ARVoucherApproval.Code")

                            Dim cARVoucher As New clsFinCon
                            cARVoucher.PkReceivableVoucher = PkId
                            If cARVoucher.RetrieveReceivableVoucherbypk(strErrorMessage) Then
                                txtARCode.Text = cARVoucher.ARCode
                                txtARDate.Text = cARVoucher.ARDate.ToString("dd-MMM-yyyy")
                                ddlReceivable.Text = cARVoucher.ReceivableType
                                hfPlant.Value = cARVoucher.FkBranchAR
                                txtPlant.Text = cARVoucher.BranchCodeAR
                                ddlPaymentType.Text = cARVoucher.PaymentTypeAR
                                hfPV.Value = cARVoucher.FkPaymentVoucher
                                txtPVCode.Text = cARVoucher.PVCodeAR
                                hfBank.Value = cARVoucher.FkBankAR
                                txtBank.Text = cARVoucher.BankNameAR
                                txtDocCode.Text = cARVoucher.DocCodeAR
                                txtDueDate.Text = cARVoucher.DueDateAR.ToString("dd-MMM-yyyy")
                                txtTotalReceive.Text = FormatNumber(cARVoucher.TotalReceive, 2)


                                CbAdjustment.Checked = cARVoucher.AdjustCharged
                                CbStamp.Checked = cARVoucher.StampCharged
                                CbAdmin.Checked = cARVoucher.AdminCharged

                                txtAdminBank.Text = FormatNumber(cARVoucher.AdminBankAR, 2)

                                txtSubtotalAR.Text = cARVoucher.SubtotalAR
                                txtPPN.Text = cARVoucher.PPNAR
                                txtPPNValue.Text = cARVoucher.PPNValueAR
                                txtDP.Text = cARVoucher.DownPaymentAR
                                txtTotal.Text = FormatNumber(cARVoucher.GrandTotalAR, 2)
                                txtAdjust.Text = cARVoucher.AdjustValue
                                txtAccountNo.Text = cARVoucher.AccNoAR

                                txtReceiveDate.Text = cARVoucher.ReceiveDateAR
                                hfCustomer.Value = cARVoucher.FkCustomerAR
                                txtCustomer.Text = cARVoucher.CustomerAR
                                txtEFaktur.Text = cARVoucher.EFakturAR
                                txtStamp.Text = cARVoucher.StampValueAR

                                txtDescription.Text = cARVoucher.DescHeaderAR.Replace("[newline]", Environment.NewLine)


                                Dim dsDataDetail As New DataTable
                                If cARVoucher.RetrieveReceivableVoucherSI(dsDataDetail, strErrorMessage) Then

                                    ViewState("dtAccountAR") = dsDataDetail
                                    If dsDataDetail.Rows.Count = 0 Then
                                        dsDataDetail.Rows.Add()
                                        gvInvoice.DataSource = dsDataDetail
                                        gvInvoice.DataBind()

                                    Else
                                        gvInvoice.DataSource = dsDataDetail
                                        gvInvoice.DataBind()
                                    End If
                                End If


                                If ddlReceivable.Text = 1 Then
                                    If ddlPaymentType.Text <> "Cash Advance" Then
                                        DetailSI.Visible = True
                                        txtSubtotalAR.Enabled = False

                                        CbAdjustment.Visible = True
                                    Else
                                        DetailSI.Visible = False
                                        txtSubtotalAR.Enabled = True

                                        CbAdjustment.Visible = False
                                    End If

                                    'txtPPN.Text = 10

                                Else

                                    DetailSI.Visible = False
                                    CbAdjustment.Visible = False
                                    'txtPPN.Text = 0
                                End If

                                If ddlReceivable.Text = 1 Then
                                    ddlReceivable.Text = "Customer"

                                    Td1.Visible = True
                                    hfCustomer.Visible = True
                                    txtCustomer.Visible = True
                                    cust.Visible = True

                                    PaymentType.Visible = True

                                    PaymentType2.Visible = True
                                    PaymentType3.Visible = True

                                    PV.Visible = False
                                    PV2.Visible = False




                                ElseIf ddlReceivable.Text = 2 Then

                                    ddlReceivable.Text = "Employee"

                                    PaymentType.Visible = True

                                    PaymentType2.Visible = True
                                    PaymentType3.Visible = True

                                    PV.Visible = True
                                    PV2.Visible = True


                                    Td1.Visible = False
                                    hfCustomer.Visible = False
                                    txtCustomer.Visible = False
                                    cust.Visible = False


                                ElseIf ddlReceivable.Text = 3 Then

                                    ddlReceivable.Text = "Bank"

                                    PaymentType.Visible = True

                                    PaymentType2.Visible = True
                                    PaymentType3.Visible = True

                                    PV.Visible = False
                                    PV2.Visible = False

                                    Td1.Visible = False
                                    hfCustomer.Visible = False
                                    txtCustomer.Visible = False
                                    cust.Visible = False

                                ElseIf ddlReceivable.Text = 4 Then

                                    ddlReceivable.Text = "Vendor Trade"

                                    PaymentType.Visible = False
                                    PaymentType2.Visible = False
                                    PaymentType3.Visible = False

                                    PV.Visible = False
                                    PV2.Visible = False

                                    Td1.Visible = False
                                    hfCustomer.Visible = False
                                    txtCustomer.Visible = False
                                    cust.Visible = False

                                End If


                                lblCreatedBy.Text = cARVoucher.CreatedByAR
                                lblLastApprovedBy.Text = cARVoucher.LastApprovedByAR
                                lblLastApprovalDate.Text = cARVoucher.LastEditorDateAR
                                lblApprovalRemarks.Text = cARVoucher.ApprovalRemarksAR
                                lblApprovalStatus.Text = cARVoucher.ApprovalStatusAR

                                If lblApprovalStatus.Text = "Full Approved" Then
                                    lblFinish.Text = "Yes"
                                Else
                                    lblFinish.Text = "No"
                                End If





                            Else
                                Throw New Exception(strErrorMessage)
                            End If


                            Dim cAuditTrail As New clsFinCon
                            cAuditTrail.PICByAR = Session("UserPK")
                            cAuditTrail.PICDateAR = Date.Now
                            cAuditTrail.PageAR = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionAR = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailReceivableVoucher(strErrorMessage) Then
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
        Response.Redirect("ARVoucherApproval_View.aspx")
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

            Dim cARVoucher As New clsFinCon
            cARVoucher.PkReceivableVoucher = Session("ARVoucherApproval.Code")
            cARVoucher.ApprovalRemarksAR = "Approved By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cARVoucher.FkPICByEditorAR = Session("UserPK")
            'cPaymentVoucher.LastEditDatePaymentVoucher = Date.Now
            cARVoucher.EditorPositionAR = Session("PkPosition")

            If cARVoucher.ApproveARVoucher(strErrorMessage) Then
                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeAR = "Approval Approve"
                cAuditTrail.PICByAR = Session("UserPK")
                cAuditTrail.PICDateAR = Date.Now
                cAuditTrail.PageAR = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionAR = "Approve " & cARVoucher.ARCode
                If Not cAuditTrail.CreateActionTrailReceivableVoucher(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("ARVoucherApproval_View.aspx")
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

            Dim cARVoucher As New clsFinCon
            cARVoucher.PkReceivableVoucher = Session("ARVoucherApproval.Code")
            cARVoucher.ApprovalRemarksAR = "Pending By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cARVoucher.FkPICByEditorAR = Session("UserPK")
            'cPaymentVoucher.LastEditDatePaymentVoucher = Date.Now
            cARVoucher.EditorPositionAR = Session("PkPosition")
            If cARVoucher.PendingARVoucher(strErrorMessage) Then
                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeAR = "Approval Pending"
                cAuditTrail.PICByAR = Session("UserPK")
                cAuditTrail.PICDateAR = Date.Now
                cAuditTrail.PageAR = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionAR = "Pending " & cARVoucher.ARCode
                If Not cAuditTrail.CreateActionTrailReceivableVoucher(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("ARVoucherApproval_View.aspx")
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

            Dim cARVoucher As New clsFinCon
            cARVoucher.PkReceivableVoucher = Session("ARVoucherApproval.Code")
            cARVoucher.ApprovalRemarksAR = "Rejected By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cARVoucher.FkPICByEditorAR = Session("UserPK")
            'cPaymentVoucher.LastEditDatePaymentVoucher = Date.Now
            cARVoucher.EditorPositionAR = Session("PkPosition")
            If cARVoucher.RejectARVoucher(strErrorMessage) Then
                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeAR = "Approval Reject"
                cAuditTrail.PICByAR = Session("UserPK")
                cAuditTrail.PICDateAR = Date.Now
                cAuditTrail.PageAR = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionAR = "Reject " & cARVoucher.ARCode
                If Not cAuditTrail.CreateActionTrailReceivableVoucher(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("ARVoucherApproval_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

End Class