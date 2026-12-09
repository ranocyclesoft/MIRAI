Imports ClsMaxfoss
Imports System.Data
Imports System.IO


Public Class ARVoucher_Detail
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
                            If String.IsNullOrEmpty(Session("ARVoucherDetail.Code")) Then
                                Response.Redirect("ARVoucher_View.aspx")
                            End If
                            Dim PkId As String = Session("ARVoucherDetail.Code")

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

                                If cARVoucher.ClearedGiro = 0 And cARVoucher.ReceivableType = 1 And cARVoucher.PaymentTypeAR = "Giro" And cARVoucher.ApprovalStatusAR = "Full Approved" Then
                                    btnCleared.Visible = True
                                End If

                                txtAdminBank.Text = FormatNumber(cARVoucher.AdminBankAR, 2)

                                txtSubtotalAR.Text = FormatNumber(cARVoucher.SubtotalAR, 2)
                                txtPPN.Text = cARVoucher.PPNAR
                                txtPPNValue.Text = FormatNumber(cARVoucher.PPNValueAR, 2)
                                txtDP.Text = FormatNumber(cARVoucher.DownPaymentAR, 2)
                                txtTotal.Text = FormatNumber(cARVoucher.GrandTotalAR, 2)
                                txtAdjust.Text = cARVoucher.AdjustValue
                                txtAccountNo.Text = cARVoucher.AccNoAR

                                txtReceiveDate.Text = cARVoucher.ReceiveDateAR.ToString("dd-MMM-yyyy")
                                hfCustomer.Value = cARVoucher.FkCustomerAR
                                txtCustomer.Text = cARVoucher.CustomerAR
                                txtEFaktur.Text = cARVoucher.EFakturAR
                                txtStamp.Text = FormatNumber(cARVoucher.StampValueAR, 2)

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

                                    Td1.Visible = False
                                    hfCustomer.Visible = False
                                    txtCustomer.Visible = False
                                    cust.Visible = False

                                    PaymentType.Visible = True

                                    PaymentType2.Visible = True
                                    PaymentType3.Visible = True

                                    PV.Visible = True
                                    PV2.Visible = True





                                ElseIf ddlReceivable.Text = 3 Then

                                    ddlReceivable.Text = "Bank"

                                    Td1.Visible = False
                                    hfCustomer.Visible = False
                                    txtCustomer.Visible = False
                                    cust.Visible = False

                                    PaymentType.Visible = True

                                    PaymentType2.Visible = True
                                    PaymentType3.Visible = True

                                    PV.Visible = False
                                    PV2.Visible = False



                                ElseIf ddlReceivable.Text = 4 Then

                                    ddlReceivable.Text = "Vendor Trade"

                                    Td1.Visible = False
                                    hfCustomer.Visible = False
                                    txtCustomer.Visible = False
                                    cust.Visible = False

                                    PaymentType.Visible = False
                                    PaymentType2.Visible = False
                                    PaymentType3.Visible = False

                                    PV.Visible = False
                                    PV2.Visible = False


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



                                If lblApprovalStatus.Text = "Full Approved" And ddlPaymentType.Text = "Cash Advance" And txtEFaktur.Text = "" Then
                                    btnGenerated.Visible = True
                                Else
                                    btnGenerated.Visible = False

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
        Response.Redirect("ARVoucher_View.aspx")
    End Sub

    Protected Sub btnCleared_Click(sender As Object, e As EventArgs) Handles btnCleared.Click
        Try

            strErrorMessage = ""


            Dim cARVoucher As New clsFinCon
            cARVoucher.PkReceivableVoucher = Session("ARVoucherDetail.Code")

            cARVoucher.PICPositionAR = Session("PkPosition")
            cARVoucher.PICByAR = Session("UserPK")
            cARVoucher.PICDateAR = Date.Now





            If cARVoucher.ClearedReceivableVoucher(strErrorMessage) Then
                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeAR = "Cleared Giro"
                cAuditTrail.PICByAR = Session("UserPK")
                cAuditTrail.PICDateAR = Date.Now
                cAuditTrail.PageAR = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                cAuditTrail.DescriptionAR = "Cleared Giro Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtARCode.Text
                If Not cAuditTrail.CreateActionTrailReceivableVoucher(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("ARVoucher_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub




    Protected Sub btnPrint_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPrint.Click

        Session("ARVoucher.Print") = Session("ARVoucherDetail.Code")
        Response.Redirect("ARVoucher_PrintReceipt.aspx")

    End Sub

    Protected Sub btnGenerated_Click(sender As Object, e As EventArgs) Handles btnGenerated.Click
        Dim cARVoucher As New clsFinCon
        cARVoucher.PkReceivableVoucher = Session("ARVoucherDetail.Code")

        cARVoucher.PICPositionAR = Session("PkPosition")
        cARVoucher.PICByAR = Session("UserPK")
        cARVoucher.PICDateAR = Date.Now

        If cARVoucher.GeneratedVATReceivableVoucher(strErrorMessage) Then
            Dim cAuditTrail As New clsFinCon
            cAuditTrail.TypeAR = "Generated VAT"
            cAuditTrail.PICByAR = Session("UserPK")
            cAuditTrail.PICDateAR = Date.Now
            cAuditTrail.PageAR = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
            cAuditTrail.DescriptionAR = "Cleared Giro Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtARCode.Text
            If Not cAuditTrail.CreateActionTrailReceivableVoucher(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Response.Redirect("ARVoucher_Detail.aspx")

            btnGenerated.Visible = False

        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub
End Class