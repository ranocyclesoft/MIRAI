Imports ClsMaxfoss
Imports System.Data
Imports System.IO


Public Class PurchaseOrderApproval_Detail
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
                            If String.IsNullOrEmpty(Session("PurchaseOrderApproval.Code")) Then
                                Response.Redirect("PurchaseOrderApproval_View.aspx")
                            End If
                            Dim PkId As String = Session("PurchaseOrderApproval.Code")

                            Dim cPurchaseOrder As New clsPurchasing
                            cPurchaseOrder.Pk_MsPurchaseOrder = PkId
                            If cPurchaseOrder.RetrievePurchaseOrderbypk(strErrorMessage) Then
                                txtPOCode.Text = cPurchaseOrder.PurchaseOrderCode
                                txtPODate.Text = cPurchaseOrder.PurchaseOrderDate.ToString("dd-MMM-yyyy")
                                txtQuote.Text = cPurchaseOrder.QuotationPO
                                ddlPaymentTerm.Text = cPurchaseOrder.PaymentTermPO
                                txtTerm.Text = cPurchaseOrder.TermDaysPO
                                txtDeliveryDate.Text = cPurchaseOrder.DeliveryDatePO.ToString("dd-MMM-yyyy")
                                txtPlant.Text = cPurchaseOrder.PlantCodePO
                                txtDeliveryPO.Text = cPurchaseOrder.DeliveryAddressPO
                                txtSupplier.Text = cPurchaseOrder.SupplierNamePO
                                txtPhone.Text = cPurchaseOrder.PhonePO
                                txtFax.Text = cPurchaseOrder.FaxPO
                                txtEmail.Text = cPurchaseOrder.EmailPO
                                txtAttention.Text = cPurchaseOrder.AttentionName
                                txtCurrency.Text = cPurchaseOrder.CurrencyName
                                txtDescription.Text = cPurchaseOrder.DescriptionPurchaseOrder.Replace("[newline]", Environment.NewLine)
                                txtSubtotalPO.Text = cPurchaseOrder.SubtotalPO
                                txtPPN.Text = cPurchaseOrder.PPNPO
                                txtPPNValue.Text = cPurchaseOrder.PPNPOValue
                                txtPPH.Text = cPurchaseOrder.PPHPO
                                txtPPHValue.Text = cPurchaseOrder.PPHPOValue
                                txtGrandTotal.Text = cPurchaseOrder.GrandTotalPO

                                If ddlPaymentTerm.Text = 1 Then
                                    ddlPaymentTerm.Text = "Cash Before Delivery"
                                ElseIf ddlPaymentTerm.Text = 2 Then
                                    ddlPaymentTerm.Text = "Cash On Delivery"
                                ElseIf ddlPaymentTerm.Text = 3 Then
                                    ddlPaymentTerm.Text = "Due Date After Invoice"
                                ElseIf ddlPaymentTerm.Text = 4 Then
                                    ddlPaymentTerm.Text = "Due Date On Delivery Note"
                                End If


                                lblCreatedBy.Text = cPurchaseOrder.CreatedByPO
                                lblLastApprovedBy.Text = cPurchaseOrder.LastApprovedByPO
                                lblLastApprovalDate.Text = cPurchaseOrder.LastEditorDatePO
                                lblApprovalRemarks.Text = cPurchaseOrder.ApprovalRemarksPO
                                lblApprovalStatus.Text = cPurchaseOrder.ApprovalStatusPO

                                If lblApprovalStatus.Text = "Full Approved" Then
                                    lblFinish.Text = "Yes"
                                Else
                                    lblFinish.Text = "No"
                                End If

                                Dim dsDataDetail As New DataTable
                                If cPurchaseOrder.RetrievePurchaseOrderPR(dsDataDetail, strErrorMessage) Then

                                    ViewState("dtAccount") = dsDataDetail
                                    If dsDataDetail.Rows.Count = 0 Then
                                        dsDataDetail.Rows.Add()
                                        gvPR.DataSource = dsDataDetail
                                        gvPR.DataBind()

                                    Else
                                        gvPR.DataSource = dsDataDetail
                                        gvPR.DataBind()
                                    End If
                                End If

                                Dim dsDataItem As New DataTable
                                If cPurchaseOrder.RetrievePurchaseOrderItem(dsDataItem, strErrorMessage) Then

                                    ViewState("PurchaseOrder_New.dtItem") = dsDataItem
                                    If dsDataItem.Rows.Count = 0 Then
                                        dsDataItem.Rows.Add()
                                        gvItem.DataSource = dsDataItem
                                        gvItem.DataBind()

                                    Else
                                        gvItem.DataSource = dsDataItem
                                        gvItem.DataBind()
                                    End If
                                End If


                                Dim o_dsInventoryDocumentDetail As New DataSet
                                If cPurchaseOrder.PODocumentDetail_get_by_pk(o_dsInventoryDocumentDetail, strErrorMessage) Then
                                    Dim o_dtInventoryDocumentDetail As DataTable = o_dsInventoryDocumentDetail.Tables(0)
                                    gvDocumentDetailNew.DataSource = o_dtInventoryDocumentDetail
                                    gvDocumentDetailNew.DataBind()
                                    ViewState("DetailsDocument") = o_dtInventoryDocumentDetail
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If


                                Dim dsTermin As New DataSet
                                If cPurchaseOrder.RetreivePurchaseOrderTermin(dsTermin, strErrorMessage) Then
                                    Dim dtTermin As DataTable = dsTermin.Tables(0)
                                    gvTermin.DataSource = dtTermin
                                    gvTermin.DataBind()
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If


                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsPurchasing
                            cAuditTrail.PICByPurchaseOrder = Session("UserPK")
                            cAuditTrail.PICDatePurchaseOrder = Date.Now
                            cAuditTrail.PagePurchaseOrder = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionPO = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailPurchaseOrder(strErrorMessage) Then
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
        Response.Redirect("PurchaseOrderApproval_View.aspx")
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

            Dim cPurchaseOrder As New clsPurchasing
            cPurchaseOrder.Pk_MsPurchaseOrder = Session("PurchaseOrderApproval.Code")
            cPurchaseOrder.ApprovalRemarksPO = "Approved By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cPurchaseOrder.FkPICByEditorPO = Session("UserPK")
            'cPurchaseOrder.LastEditDatePurchaseOrder = Date.Now
            cPurchaseOrder.EditorPositionPO = Session("PkPosition")
            If cPurchaseOrder.ApprovePurchaseOrder(strErrorMessage) Then
                Dim cAuditTrail As New clsPurchasing
                cAuditTrail.TypePurchaseOrder = "Approval Approve"
                cAuditTrail.PICByPurchaseOrder = Session("UserPK")
                cAuditTrail.PICDatePurchaseOrder = Date.Now
                cAuditTrail.PagePurchaseOrder = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionPO = "Approve " & cPurchaseOrder.PurchaseOrderCode
                If Not cAuditTrail.CreateActionTrailPurchaseOrder(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("PurchaseOrderApproval_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub lnkDocument_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim o_dtInventoryDocumentDetail As DataTable = ViewState("DetailsDocument")

            Dim row As GridViewRow = DirectCast(DirectCast(sender, Control).Parent.Parent, GridViewRow)
            Dim rowIndex As Int16 = row.DataItemIndex
            Dim myByteList As Byte() = DirectCast(o_dtInventoryDocumentDetail.Rows(rowIndex).Item("isiFile"), Byte())

            Response.AddHeader("content-disposition", "attachment;filename=" &
                               o_dtInventoryDocumentDetail.Rows(rowIndex).Item("FileName"))
            Response.Charset = ""
            Me.EnableViewState = False
            Response.ContentType = ""
            Response.BinaryWrite(myByteList)
            Response.End()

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

            Dim cPurchaseOrder As New clsPurchasing
            cPurchaseOrder.Pk_MsPurchaseOrder = Session("PurchaseOrderApproval.Code")
            cPurchaseOrder.ApprovalRemarksPO = "Pending By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cPurchaseOrder.FkPICByEditorPO = Session("UserPK")
            'cPurchaseOrder.LastEditDatePurchaseOrder = Date.Now
            cPurchaseOrder.EditorPositionPO = Session("PkPosition")
            If cPurchaseOrder.PendingPurchaseOrder(strErrorMessage) Then
                Dim cAuditTrail As New clsPurchasing
                cAuditTrail.TypePurchaseOrder = "Approval Pending"
                cAuditTrail.PICByPurchaseOrder = Session("UserPK")
                cAuditTrail.PICDatePurchaseOrder = Date.Now
                cAuditTrail.PagePurchaseOrder = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionPO = "Pending " & cPurchaseOrder.PurchaseOrderCode
                If Not cAuditTrail.CreateActionTrailPurchaseOrder(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("PurchaseOrderApproval_View.aspx")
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

            Dim cPurchaseOrder As New clsPurchasing
            cPurchaseOrder.Pk_MsPurchaseOrder = Session("PurchaseOrderApproval.Code")
            cPurchaseOrder.ApprovalRemarksPO = "Rejected By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cPurchaseOrder.FkPICByEditorPO = Session("UserPK")
            'cPurchaseOrder.LastEditDatePurchaseOrder = Date.Now
            cPurchaseOrder.EditorPositionPO = Session("PkPosition")
            If cPurchaseOrder.RejectPurchaseOrder(strErrorMessage) Then
                Dim cAuditTrail As New clsPurchasing
                cAuditTrail.TypePurchaseOrder = "Approval Reject"
                cAuditTrail.PICByPurchaseOrder = Session("UserPK")
                cAuditTrail.PICDatePurchaseOrder = Date.Now
                cAuditTrail.PagePurchaseOrder = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionPO = "Reject " & cPurchaseOrder.PurchaseOrderCode
                If Not cAuditTrail.CreateActionTrailPurchaseOrder(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("PurchaseOrderApproval_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class