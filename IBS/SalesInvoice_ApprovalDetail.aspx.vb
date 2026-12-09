Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class SalesInvoice_ApprovalDetail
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
                            If String.IsNullOrEmpty(Session("SalesInvoiceApproval.Code")) Then
                                Response.Redirect("SalesInvoiceApproval_View.aspx")
                            End If
                            Dim PkId As String = Session("SalesInvoiceApproval.Code")

                            Dim cSalesInvoice As New clsFinCon
                            cSalesInvoice.PkSalesInvoice = PkId
                            If cSalesInvoice.RetrieveSalesInvoicebypk(strErrorMessage) Then
                                txtInvCode.Text = cSalesInvoice.InvCode
                                txtInvDate.Text = cSalesInvoice.Invdate
                                hfPlant.Value = cSalesInvoice.FkBranchSI
                                txtPlant.Text = cSalesInvoice.BranchCodeSI
                                ddlInvoice.Text = cSalesInvoice.SIType
                                ddlPaymentTerm.Text = cSalesInvoice.PaymentTermSI
                                txtTerm.Text = cSalesInvoice.TermDaysSI
                                txtEmail.Text = cSalesInvoice.EmailSI
                                txtNPWP.Text = cSalesInvoice.NPWPSI
                                txtAlamat.Text = cSalesInvoice.AlamatCustSI.Replace("[newline]", Environment.NewLine)
                                txtDescription.Text = cSalesInvoice.DescHeader.Replace("[newline]", Environment.NewLine)
                                txtSubtotalHeader.Text = cSalesInvoice.SubtotalSI
                                txtPPN.Text = cSalesInvoice.PPNSI
                                txtPPNValue.Text = cSalesInvoice.PPNValueSI
                                txtStampDuty.Text = cSalesInvoice.StampDuty
                                txtDP.Text = cSalesInvoice.DownPayment
                                txtGrandTotal.Text = cSalesInvoice.GrandTotalSI
                                txtCustomer.Text = cSalesInvoice.CustNameSI
                                hfCustomer.Value = cSalesInvoice.FkCustomerSI
                                'txtInvoiceDelDate.Text = cSalesInvoice.InvDelDate
                                'txtSender.Text = cSalesInvoice.Sender
                                'txtInvRecDate.Text = cSalesInvoice.InvRecDate
                                'txtInvRecRef.Text = cSalesInvoice.InvRecRef
                                'txtDueDate.Text = cSalesInvoice.DueDate


                                If ddlPaymentTerm.Text = 1 Then

                                    ItemList2.Visible = False

                                    For Each dcfColumn As DataControlField In gvInvoice.Columns
                                        If dcfColumn.HeaderText = "Sales Order Code" Then
                                            dcfColumn.Visible = True
                                        End If
                                    Next

                                    For Each dcfColumn2 As DataControlField In gvInvoice.Columns
                                        If dcfColumn2.HeaderText = "Delivery Note Code" Then
                                            dcfColumn2.Visible = False
                                        End If
                                    Next
                                Else

                                    ItemList2.Visible = True

                                    For Each dcfColumn As DataControlField In gvInvoice.Columns
                                        If dcfColumn.HeaderText = "Sales Order Code" Then
                                            dcfColumn.Visible = False
                                        End If
                                    Next

                                    For Each dcfColumn2 As DataControlField In gvInvoice.Columns
                                        If dcfColumn2.HeaderText = "Delivery Note Code" Then
                                            dcfColumn2.Visible = True
                                        End If
                                    Next

                                End If


                                If ddlPaymentTerm.Text = 1 Then
                                    ddlPaymentTerm.Text = "Cash Before Delivery"
                                ElseIf ddlPaymentTerm.Text = 2 Then
                                    ddlPaymentTerm.Text = "Cash On Delivery"
                                ElseIf ddlPaymentTerm.Text = 3 Then
                                    ddlPaymentTerm.Text = "Due Date After Invoice"
                                ElseIf ddlPaymentTerm.Text = 4 Then
                                    ddlPaymentTerm.Text = "Due Date On Delivery Note"
                                End If


                                lblCreatedBy.Text = cSalesInvoice.CreatedBySI
                                lblLastApprovedBy.Text = cSalesInvoice.LastApprovedBySI
                                lblLastApprovalDate.Text = cSalesInvoice.LastEditorDateSI
                                lblApprovalRemarks.Text = cSalesInvoice.ApprovalRemarksSI
                                lblApprovalStatus.Text = cSalesInvoice.ApprovalStatusSI

                                If lblApprovalStatus.Text = "Full Approved" Then
                                    lblFinish.Text = "Yes"
                                Else
                                    lblFinish.Text = "No"
                                End If

                                Dim dsDataDetail As New DataTable
                                If cSalesInvoice.RetrieveSalesInvoiceDN(dsDataDetail, strErrorMessage) Then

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

                                Dim dsDataItem As New DataTable
                                If cSalesInvoice.RetrieveSalesInvoiceItem(dsDataItem, strErrorMessage) Then

                                    ViewState("SalesInvoice_New.dtItem") = dsDataItem
                                    If dsDataItem.Rows.Count = 0 Then
                                        dsDataItem.Rows.Add()
                                        gvItem.DataSource = dsDataItem
                                        gvItem.DataBind()

                                    Else
                                        gvItem.DataSource = dsDataItem
                                        gvItem.DataBind()
                                    End If
                                End If



                            Else
                                Throw New Exception(strErrorMessage)
                            End If


                            Dim cAuditTrail As New clsFinCon
                            cAuditTrail.PICBySI = Session("UserPK")
                            cAuditTrail.PICDateSI = Date.Now
                            cAuditTrail.PageSI = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionSI = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailSalesInvoice(strErrorMessage) Then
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
        Response.Redirect("SalesInvoice_ApprovalView.aspx")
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

            Dim cSalesInvoice As New clsFinCon
            cSalesInvoice.PkSalesInvoice = Session("SalesInvoiceApproval.Code")
            cSalesInvoice.ApprovalRemarksSI = "Approved By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cSalesInvoice.FkPICByEditorSI = Session("UserPK")
            'cSalesInvoice.LastEditDateSalesInvoice = Date.Now
            cSalesInvoice.EditorPositionSI = Session("PkPosition")
            If cSalesInvoice.ApproveSalesInvoice(strErrorMessage) Then
                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeSI = "Approval Approve"
                cAuditTrail.PICBySI = Session("UserPK")
                cAuditTrail.PICDateSI = Date.Now
                cAuditTrail.PageSI = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionSI = "Approve " & cSalesInvoice.InvCode
                If Not cAuditTrail.CreateActionTrailSalesInvoice(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("SalesInvoice_ApprovalView.aspx")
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

            Dim cSalesInvoice As New clsFinCon
            cSalesInvoice.PkSalesInvoice = Session("SalesInvoiceApproval.Code")
            cSalesInvoice.ApprovalRemarksSI = "Pending By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cSalesInvoice.FkPICByEditorSI = Session("UserPK")
            'cSalesInvoice.LastEditDateSalesInvoice = Date.Now
            cSalesInvoice.EditorPositionSI = Session("PkPosition")
            If cSalesInvoice.PendingSalesInvoice(strErrorMessage) Then
                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeSI = "Approval Pending"
                cAuditTrail.PICBySI = Session("UserPK")
                cAuditTrail.PICDateSI = Date.Now
                cAuditTrail.PageSI = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionSI = "Pending " & cSalesInvoice.InvCode
                If Not cAuditTrail.CreateActionTrailSalesInvoice(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("SalesInvoice_ApprovalView.aspx")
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

            Dim cSalesInvoice As New clsFinCon
            cSalesInvoice.PkSalesInvoice = Session("SalesInvoiceApproval.Code")
            cSalesInvoice.ApprovalRemarksSI = "Rejected By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cSalesInvoice.FkPICByEditorSI = Session("UserPK")
            'cSalesInvoice.LastEditDateSalesInvoice = Date.Now
            cSalesInvoice.EditorPositionSI = Session("PkPosition")
            If cSalesInvoice.RejectSalesInvoice(strErrorMessage) Then
                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeSI = "Approval Reject"
                cAuditTrail.PICBySI = Session("UserPK")
                cAuditTrail.PICDateSI = Date.Now
                cAuditTrail.PageSI = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionSI = "Reject " & cSalesInvoice.InvCode
                If Not cAuditTrail.CreateActionTrailSalesInvoice(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("SalesInvoice_ApprovalView.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class