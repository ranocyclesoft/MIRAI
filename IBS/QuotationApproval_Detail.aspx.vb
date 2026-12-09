
Imports ClsMaxfoss
Imports System.Data
Imports System.IO


Public Class QuotationApproval_Detail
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
                            If String.IsNullOrEmpty(Session("QuotationApprovalView.Code")) Then
                                Response.Redirect("QuotationApprovalView.aspx")
                            End If
                            Dim PkId As String = Session("QuotationApprovalView.Code")
                            Dim cQuotation As New clsSales
                            cQuotation.Pk_TrSalesQuotationHeader = PkId
                            If cQuotation.RetrieveQuotationbypk(strErrorMessage) Then
                                txtSQCode.Text = cQuotation.SalesQuotationCode
                                txtSQDate.Text = cQuotation.SalesQuotationDate
                                hfCustomer.Value = cQuotation.Fk_MsCustomer
                                txtCustomerCode.Text = cQuotation.CustCodeSQH
                                txtCustomerName.Text = cQuotation.CustNameSQH
                                hfItem.Value = cQuotation.Fk_MsItemParent
                                txtItemCode.Text = cQuotation.ItemParentCodeSQH
                                txtItemName.Text = cQuotation.ItemParentNameSQH
                                txtPartNo.Text = cQuotation.PartNumberSQH
                                txtWeight.Text = cQuotation.WeightSQH
                                txtDensity.Text = cQuotation.DensitySQH
                                txtVolume.Text = cQuotation.VolumeSQH
                                txtProjectCode.Text = cQuotation.ProjectCode
                                txtProjectName.Text = cQuotation.ProjectName
                                txtCavity.Text = cQuotation.Cavity
                                txtPrint.Text = cQuotation.PrintformatSQH
                                txtPaymentTerm.Text = cQuotation.PaymentTermSQH
                                If txtPaymentTerm.Text = "1" Then
                                    txtPaymentTerm.Text = "Cash Before Delivery"
                                ElseIf txtPaymentTerm.Text = "2" Then
                                    txtPaymentTerm.Text = "Cash On Delivery"
                                ElseIf txtPaymentTerm.Text = "3" Then
                                    txtPaymentTerm.Text = "Due Date After Invoice"
                                ElseIf txtPaymentTerm.Text = "4" Then
                                    txtPaymentTerm.Text = "Due Date On Delivery Note"
                                End If
                                txtTerm.Text = cQuotation.TermDaysSQH
                                txtDelLead.Text = cQuotation.DeliveryLead
                                txtDelLeadTime.Text = cQuotation.DeliveryLeadTime
                                hfCustContact.Value = cQuotation.Fk_MsCustomerContact
                                txtContact.Text = cQuotation.ContactNameSQH
                                hfCustDelivery.Value = cQuotation.Fk_MsCustomerDelivery
                                txtDelivery.Text = cQuotation.AddressSQH
                                hfTemplate.Value = cQuotation.Fk_MsTemplateQuotation
                                txtTemplate.Text = cQuotation.TemplateQuotationCodeSQH
                                txtValidStart.Text = cQuotation.ValidFrom
                                txtValidEnd.Text = cQuotation.ValidTo
                                txtDescriptionHeader.Text = cQuotation.Description_SQH
                                txtQtyPerUnit.Text = cQuotation.QtyPerUnit
                                txtQtyUnitPerMonth.Text = cQuotation.ProjProdUnitPerMonth
                                txtQtyPiecePerMonth.Text = cQuotation.QtyPerMonth

                                txtMaterialLost.Text = cQuotation.MaterialLost
                                txtMaterialLost.Text = FormatNumber(txtMaterialLost.Text)
                                txtMaterialLost.Text = txtMaterialLost.Text.ToString.Substring(0, txtMaterialLost.Text.IndexOf("."))
                                txtMaterialLost.Text = txtMaterialLost.Text & "%"

                                txtSmrMaterialCost.Text = cQuotation.TotalMaterialCost
                                txtSmrMaterialCost.Text = FormatNumber(txtSmrMaterialCost.Text)
                                txtSmrMaterialCost.Text = txtSmrMaterialCost.Text.ToString.Substring(0, txtSmrMaterialCost.Text.IndexOf("."))

                                txtSmrPurchasePartCost.Text = cQuotation.TotalPurchasePartCost
                                txtSmrPurchasePartCost.Text = FormatNumber(txtSmrPurchasePartCost.Text)
                                txtSmrPurchasePartCost.Text = txtSmrPurchasePartCost.Text.ToString.Substring(0, txtSmrPurchasePartCost.Text.IndexOf("."))

                                txtSmrManufacturingCost.Text = cQuotation.TotalManufacturingCost
                                txtSmrManufacturingCost.Text = FormatNumber(txtSmrManufacturingCost.Text)
                                txtSmrManufacturingCost.Text = txtSmrManufacturingCost.Text.ToString.Substring(0, txtSmrManufacturingCost.Text.IndexOf("."))

                                txtSmrSubTotal.Text = cQuotation.TotalSubTotal
                                txtSmrSubTotal.Text = FormatNumber(txtSmrSubTotal.Text)
                                txtSmrSubTotal.Text = txtSmrSubTotal.Text.ToString.Substring(0, txtSmrSubTotal.Text.IndexOf("."))

                                txtSmrPackingCharge.Text = cQuotation.TotalPackingCharge
                                txtSmrPackingCharge.Text = FormatNumber(txtSmrPackingCharge.Text)
                                txtSmrPackingCharge.Text = txtSmrPackingCharge.Text.ToString.Substring(0, txtSmrPackingCharge.Text.IndexOf("."))

                                txtSmrOtherSpoilage.Text = cQuotation.TotalOtherSpoilage
                                txtSmrOtherSpoilage.Text = FormatNumber(txtSmrOtherSpoilage.Text)
                                txtSmrOtherSpoilage.Text = txtSmrOtherSpoilage.Text.ToString.Substring(0, txtSmrOtherSpoilage.Text.IndexOf("."))

                                txtSmrAdminChargePercent.Text = cQuotation.TotalAdminChargePercent & " %"

                                txtSmrAdminCharge.Text = cQuotation.TotalAdminChargeValue
                                txtSmrAdminCharge.Text = FormatNumber(txtSmrAdminCharge.Text)
                                txtSmrAdminCharge.Text = txtSmrAdminCharge.Text.ToString.Substring(0, txtSmrAdminCharge.Text.IndexOf("."))

                                txtSmrProfitPercent.Text = cQuotation.TotalProfitPercent & " %"
                                txtSmrProfit.Text = cQuotation.TotalProfitValue
                                txtSmrProfit.Text = FormatNumber(txtSmrProfit.Text)
                                txtSmrProfit.Text = txtSmrProfit.Text.ToString.Substring(0, txtSmrProfit.Text.IndexOf("."))

                                txtSmrVtoVCost.Text = cQuotation.TotalVtoVCost
                                txtSmrVtoVCost.Text = FormatNumber(txtSmrVtoVCost.Text)
                                txtSmrVtoVCost.Text = txtSmrVtoVCost.Text.ToString.Substring(0, txtSmrVtoVCost.Text.IndexOf("."))

                                txtSmrVtoVAdminInput.Text = cQuotation.TotalVtoVAdminInput
                                txtSmrVtoVAdminInput.Text = FormatNumber(txtSmrVtoVAdminInput.Text)
                                txtSmrVtoVAdminInput.Text = txtSmrVtoVAdminInput.Text.ToString.Substring(0, txtSmrVtoVAdminInput.Text.IndexOf("."))

                                txtSmrVtoVAdminPercent.Text = cQuotation.TotalVtoVAdminPercent & " %"
                                txtSmrVtoVAdminValue.Text = cQuotation.TotalVtoVAdminValue
                                txtSmrVtoVAdminValue.Text = FormatNumber(txtSmrVtoVAdminValue.Text)
                                txtSmrVtoVAdminValue.Text = txtSmrVtoVAdminValue.Text.ToString.Substring(0, txtSmrVtoVAdminValue.Text.IndexOf("."))

                                txtSmrTransportationCharge.Text = cQuotation.TotalTransportationCharge
                                txtSmrTransportationCharge.Text = FormatNumber(txtSmrTransportationCharge.Text)
                                txtSmrTransportationCharge.Text = txtSmrTransportationCharge.Text.ToString.Substring(0, txtSmrTransportationCharge.Text.IndexOf("."))

                                txtSmrSupplierTooling.Text = cQuotation.TotalSuppliersTooling
                                txtSmrSupplierTooling.Text = FormatNumber(txtSmrSupplierTooling.Text)
                                txtSmrSupplierTooling.Text = txtSmrSupplierTooling.Text.ToString.Substring(0, txtSmrSupplierTooling.Text.IndexOf("."))

                                txtSmrTotalPriceBeforeTax.Text = cQuotation.TotalPriceBeforeTax
                                txtSmrTotalPriceBeforeTax.Text = FormatNumber(txtSmrTotalPriceBeforeTax.Text)
                                txtSmrTotalPriceBeforeTax.Text = txtSmrTotalPriceBeforeTax.Text.ToString.Substring(0, txtSmrTotalPriceBeforeTax.Text.IndexOf("."))

                                txtSmrStateTax.Text = cQuotation.TotalStateTax
                                txtSmrStateTax.Text = FormatNumber(txtSmrStateTax.Text)
                                txtSmrStateTax.Text = txtSmrStateTax.Text.ToString.Substring(0, txtSmrStateTax.Text.IndexOf("."))

                                txtSmrToolingDepreciation.Text = cQuotation.TotalToolingDepreciation
                                txtSmrToolingDepreciation.Text = FormatNumber(txtSmrToolingDepreciation.Text)
                                txtSmrToolingDepreciation.Text = txtSmrToolingDepreciation.Text.ToString.Substring(0, txtSmrToolingDepreciation.Text.IndexOf("."))

                                txtSmrCostPlanningPrice.Text = cQuotation.TotalPlanningCost
                                txtSmrCostPlanningPrice.Text = FormatNumber(txtSmrCostPlanningPrice.Text)
                                txtSmrCostPlanningPrice.Text = txtSmrCostPlanningPrice.Text.ToString.Substring(0, txtSmrCostPlanningPrice.Text.IndexOf("."))

                                txtSmrRounded.Text = cQuotation.TotalRounded
                                txtSmrRounded.Text = FormatNumber(txtSmrRounded.Text)
                                txtSmrRounded.Text = txtSmrRounded.Text.ToString.Substring(0, txtSmrRounded.Text.IndexOf("."))

                                lblCreatedBy.Text = cQuotation.CreatorUserSQH
                                Session("Fk_CreatorUserSQH_Approval") = cQuotation.Fk_CreatorUser

                                Dim dtCurrency As New DataTable
                                If cQuotation.RetrieveQuotationCurrency(dtCurrency, strErrorMessage) Then
                                    ViewState("Quotation_Detail.GridCurrency") = dtCurrency
                                    If dtCurrency.Rows.Count = 0 Then
                                        dtCurrency.Rows.Add()
                                        gvCurrency.DataSource = dtCurrency
                                        gvCurrency.DataBind()
                                    Else
                                        gvCurrency.DataSource = dtCurrency
                                        gvCurrency.DataBind()
                                    End If
                                End If
                                txtLeadTimeProd.Text = cQuotation.LeadTimeProduction

                                Dim dtMaterialCost As New DataTable
                                If cQuotation.RetrieveQuotationMaterialCost(dtMaterialCost, strErrorMessage) Then
                                    ViewState("Quotation_Detail.GridMaterial") = dtMaterialCost
                                    If dtMaterialCost.Rows.Count = 0 Then
                                        dtMaterialCost.Rows.Add()
                                        gvMaterial.DataSource = dtMaterialCost
                                        gvMaterial.DataBind()
                                    Else
                                        gvMaterial.DataSource = dtMaterialCost
                                        gvMaterial.DataBind()
                                    End If
                                End If

                                Dim dtPurchasePartCost As New DataTable
                                If cQuotation.RetrieveQuotationPurchasePart(dtPurchasePartCost, strErrorMessage) Then
                                    ViewState("Quotation_Detail.GridPurchasePart") = dtPurchasePartCost
                                    If dtPurchasePartCost.Rows.Count = 0 Then
                                        dtPurchasePartCost.Rows.Add()
                                        gvPurchasePart.DataSource = dtPurchasePartCost
                                        gvPurchasePart.DataBind()
                                    Else
                                        gvPurchasePart.DataSource = dtPurchasePartCost
                                        gvPurchasePart.DataBind()
                                    End If
                                End If

                                Dim dtManufacturing As New DataTable
                                If cQuotation.RetrieveQuotationManufacturingCost(dtManufacturing, strErrorMessage) Then
                                    ViewState("Quotation_Detail.GridManufacturing") = dtManufacturing
                                    If dtManufacturing.Rows.Count = 0 Then
                                        dtManufacturing.Rows.Add()
                                        gvManufacturing.DataSource = dtManufacturing
                                        gvManufacturing.DataBind()
                                    Else
                                        gvManufacturing.DataSource = dtManufacturing
                                        gvManufacturing.DataBind()
                                    End If
                                End If

                                Dim dtTM As New DataTable
                                If cQuotation.RetrieveQuotationTM(dtTM, strErrorMessage) Then
                                    ViewState("Quotation_Detail.GridTM") = dtTM
                                    If dtTM.Rows.Count = 0 Then
                                        dtTM.Rows.Add()
                                        gvTM.DataSource = dtTM
                                        gvTM.DataBind()
                                    Else
                                        gvTM.DataSource = dtTM
                                        gvTM.DataBind()
                                    End If
                                End If
                            End If

                            Dim dtTS As New DataTable
                            If cQuotation.RetrieveQuotationTS(dtTS, strErrorMessage) Then
                                ViewState("Quotation_Detail.GridTS") = dtTS
                                If dtTS.Rows.Count = 0 Then
                                    dtTS.Rows.Add()
                                    gvTS.DataSource = dtTS
                                    gvTS.DataBind()
                                Else
                                    gvTS.DataSource = dtTS
                                    gvTS.DataBind()
                                End If
                            End If
                        End If
                    End If
                Next
            Else
                Response.Redirect("Default.aspx")
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Response.Redirect("QuotationApproval_View.aspx")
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

            Dim cQuotation As New clsSales
            cQuotation.Pk_TrSalesQuotationHeader = Session("QuotationApprovalView.Code")
            cQuotation.ApprovalRemarksSQH = "Approved By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cQuotation.Fk_EditorUser = Session("UserPK")
            'cQuotation.LastEditDateQuotation = Date.Now
            cQuotation.EditorPosition = Session("PkPosition")
            If cQuotation.ApproveQuotation(strErrorMessage) Then
                Response.Redirect("QuotationApproval_View.aspx")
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

            Dim cQuotation As New clsSales
            cQuotation.Pk_TrSalesQuotationHeader = Session("QuotationApprovalView.Code")
            cQuotation.ApprovalRemarksSQH = "Pending By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cQuotation.Fk_EditorUser = Session("UserPK")
            'cQuotation.LastEditDateQuotation = Date.Now
            cQuotation.EditorPosition = Session("PkPosition")
            If cQuotation.PendingQuotation(strErrorMessage) Then
                Response.Redirect("QuotationApproval_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub btnReject_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnReject.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtRemarks.Text) Then
                strErrorMessage += "Remarks Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cQuotation As New clsSales
            cQuotation.Pk_TrSalesQuotationHeader = Session("QuotationApprovalView.Code")
            cQuotation.ApprovalRemarksSQH = "Rejected By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cQuotation.Fk_EditorUser = Session("UserPK")
            'cQuotation.LastEditDateQuotation = Date.Now
            cQuotation.EditorPosition = Session("PkPosition")
            If cQuotation.RejectQuotation(strErrorMessage) Then
                Response.Redirect("QuotationApproval_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    'Protected Sub btnPending_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPending.Click
    '    Try
    '        strErrorMessage = ""
    '        If String.IsNullOrEmpty(txtRemarks.Text) Then
    '            strErrorMessage += "Remarks Must Be Filled In.<br />"
    '        End If

    '        If Not String.IsNullOrEmpty(strErrorMessage) Then
    '            Throw New Exception(strErrorMessage)
    '        End If

    '        Dim cQuotation As New clsSales
    '        cQuotation.PkQuotation = Session("QuotationApproval.Code")
    '        cQuotation.ApprovalRemarksSQ = "Pending By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
    '        cQuotation.FkPICByEditorSQ = Session("UserPK")
    '        cQuotation.LastEditDateQuotation = Date.Now
    '        cQuotation.EditorPositionSQ = Session("PkPosition")
    '        If cQuotation.PendingQuotation(strErrorMessage) Then
    '            Dim cAuditTrail As New clsSales
    '            cAuditTrail.TypeQuotation = "Approval Pending"
    '            cAuditTrail.PICByQuotation = Session("UserPK")
    '            cAuditTrail.PICDateQuotation = Date.Now
    '            cAuditTrail.PageQuotation = Path.GetFileName(Request.PhysicalPath)
    '            cAuditTrail.DescriptionSQ = "Pending " & cQuotation.QuotationCode
    '            If Not cAuditTrail.CreateActionTrailQuotation(strErrorMessage) Then
    '                Throw New Exception(strErrorMessage)
    '            End If

    '            Response.Redirect("QuotationApproval_View.aspx")
    '        Else
    '            Throw New Exception(strErrorMessage)
    '        End If
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub

    'Protected Sub btReject_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btReject.Click
    '    Try
    '        strErrorMessage = ""
    '        If String.IsNullOrEmpty(txtRemarks.Text) Then
    '            strErrorMessage += "Remarks Must Be Filled In.<br />"
    '        End If

    '        If Not String.IsNullOrEmpty(strErrorMessage) Then
    '            Throw New Exception(strErrorMessage)
    '        End If

    '        Dim cQuotation As New clsSales
    '        cQuotation.PkQuotation = Session("QuotationApproval.Code")
    '        cQuotation.ApprovalRemarksSQ = "Rejected By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
    '        cQuotation.FkPICByEditorSQ = Session("UserPK")
    '        cQuotation.LastEditDateQuotation = Date.Now
    '        cQuotation.EditorPositionSQ = Session("PkPosition")
    '        If cQuotation.RejectQuotation(strErrorMessage) Then
    '            Dim cAuditTrail As New clsSales
    '            cAuditTrail.TypeQuotation = "Approval Reject"
    '            cAuditTrail.PICByQuotation = Session("UserPK")
    '            cAuditTrail.PICDateQuotation = Date.Now
    '            cAuditTrail.PageQuotation = Path.GetFileName(Request.PhysicalPath)
    '            cAuditTrail.DescriptionSQ = "Reject " & cQuotation.QuotationCode
    '            If Not cAuditTrail.CreateActionTrailQuotation(strErrorMessage) Then
    '                Throw New Exception(strErrorMessage)
    '            End If

    '            Response.Redirect("QuotationApproval_View.aspx")
    '        Else
    '            Throw New Exception(strErrorMessage)
    '        End If
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub
End Class