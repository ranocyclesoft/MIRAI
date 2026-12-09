Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Public Class SalesInvoice_Delete
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isDelete_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("SalesInvoiceDelete.Code")) Then
                                Response.Redirect("SalesInvoice_View.aspx")
                            End If
                            Dim PkId As String = Session("SalesInvoiceDelete.Code")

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
                                txtSubtotalHeader.Text = FormatNumber(cSalesInvoice.SubtotalSI, 2)
                                txtPPN.Text = cSalesInvoice.PPNSI
                                txtPPNValue.Text = FormatNumber(cSalesInvoice.PPNValueSI, 2)
                                txtStampDuty.Text = FormatNumber(cSalesInvoice.StampDuty, 2)
                                txtDP.Text = FormatNumber(cSalesInvoice.DownPayment, 2)
                                txtGrandTotal.Text = FormatNumber(cSalesInvoice.GrandTotalSI, 2)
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
    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("SalesInvoice_View.aspx")
    End Sub



    Protected Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            Dim cSalesInvoice As New clsFinCon
            cSalesInvoice.PkSalesInvoice = Session("SalesInvoiceDelete.Code")
            cSalesInvoice.PICBySI = Session("UserPK")
            cSalesInvoice.PICPositionSI = Session("PkPosition")


            If cSalesInvoice.RemoveSalesInvoice(strErrorMessage) Then
                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeSI = "Delete"
                cAuditTrail.PICBySI = Session("UserPK")
                cAuditTrail.PICDateSI = Date.Now
                cAuditTrail.PageSI = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionSI = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtInvCode.Text
                If Not cAuditTrail.CreateActionTrailSalesInvoice(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("SalesInvoice_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If


        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

End Class