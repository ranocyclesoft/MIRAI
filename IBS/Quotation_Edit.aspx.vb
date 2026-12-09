
Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient


Public Class Quotation_Edit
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
                        MaintainScrollPositionOnPostBack = True

                        If Not Page.IsPostBack Then
                            MaintainScrollPositionOnPostBack = True

                            btnBrowseSupplier.Attributes.Add("onclick", "javascript:return OpenPopupSupplier('" & hfSupplier.ClientID & "','" & txtSupplierName.ClientID & "')")
                            txtSupplierName.Attributes.Add("readonly", "readonly")

                            btnCurrency.Attributes.Add(
                                "onclick", "javascript:return OpenPopupCurrency('" & hfVRupiahCurrency.ClientID & "','" & txtCurrencyCode.ClientID & "','" & txtCurrencyName.ClientID & "')")
                            txtCurrencyCode.Attributes.Add("readonly", "readonly")
                            txtCurrencyName.Attributes.Add("readonly", "readonly")

                            btnBrowseCurrencyMaterial.Attributes.Add(
                                "onclick", "javascript:return OpenPopupCurrency('" & hfValueOfRupiahCurrencyMaterial.ClientID & "','" & txtCurrencyCodeMaterial.ClientID & "','" & hfCurrencyNameMaterial.ClientID & "')")
                            txtCurrencyCodeMaterial.Attributes.Add("readonly", "readonly")

                            btnBrowseCurrency.Attributes.Add(
                                "onclick", "javascript:return OpenPopupCurrency('" & hfValueOfRupiahCurrencyPurchasePart.ClientID & "','" & txtCurrencyPurchasePart.ClientID & "','" & hfCurrencyNamePurchasePart.ClientID & "')")
                            txtCurrencyPurchasePart.Attributes.Add("readonly", "readonly")

                            BtnBrowseMaterial.Attributes.Add(
                                "onclick", "javascript:return OpenPopupMaterial('" & hfMaterial.ClientID & "','" & txtMaterialCode.ClientID & "','" & txtMaterialName.ClientID & "')")
                            txtMaterialCode.Attributes.Add("readonly", "readonly")
                            txtMaterialName.Attributes.Add("readonly", "readonly")

                            btnBrowsePurchasePart.Attributes.Add(
                                "onclick", "javascript:return OpenPopupPurchasePart('" & hfPurchasePart.ClientID & "','" & txtPurchasePartCode.ClientID & "','" & txtPurchasePartName.ClientID & "')")
                            txtPurchasePartCode.Attributes.Add("readonly", "readonly")
                            txtPurchasePartName.Attributes.Add("readonly", "readonly")

                            btnBrowseMachine.Attributes.Add(
                                "onclick", "javascript:return OpenPopupMachine('" & hfMachine.ClientID & "','" & txtMachineCode.ClientID & "','" & txtMachineName.ClientID & "')")
                            txtMachineCode.Attributes.Add("readonly", "readonly")
                            txtMachineName.Attributes.Add("readonly", "readonly")

                            btnBrowseCust.Attributes.Add(
                                "onclick", "javascript:return OpenPopupCustomer('" & hfCustomer.ClientID & "','" & txtCustomerCode.ClientID & "','" & txtCustomerName.ClientID & "')")
                            txtCustomerCode.Attributes.Add("readonly", "readonly")
                            txtCustomerName.Attributes.Add("readonly", "readonly")
                            txtDelivery.Attributes.Add("readonly", "readonly")

                            btnBrowseItem.Attributes.Add("onclick", "javascript:return OpenPopupItem('" & hfItem.ClientID & "','" & txtItemCode.ClientID & "','" & txtItemName.ClientID & "')")
                            txtItemCode.Attributes.Add("readonly", "readonly")
                            txtPartNo.Attributes.Add("readonly", "readonly")
                            txtWeight.Attributes.Add("readonly", "readonly")
                            txtDensity.Attributes.Add("readonly", "readonly")
                            txtVolume.Attributes.Add("readonly", "readonly")

                            btnBrowseCont.Attributes.Add("onclick", "javascript:return OpenPopupCustomerContact('" & hfCustContact.ClientID & "','" & txtContact.ClientID & "')")
                            txtContact.Attributes.Add("readonly", "readonly")

                            btnBrowseDel.Attributes.Add("onclick", "javascript:return OpenPopupCustomerDelivery('" & hfCustDelivery.ClientID & "','" & txtDelivery.ClientID & "')")
                            txtDelivery.Attributes.Add("readonly", "readonly")

                            If String.IsNullOrEmpty(Session("QuotationEdit.Code")) Then
                                Response.Redirect("Quotation_View.aspx")
                            End If
                            Dim PkId As String = Session("QuotationEdit.Code")
                            Dim cQuotation As New clsSales
                            cQuotation.Pk_TrSalesQuotationHeader = PkId
                            If cQuotation.RetrieveQuotationbypk(strErrorMessage) Then
                                txtSQCode.Text = cQuotation.SalesQuotationCode
                                txtSQDate.Text = cQuotation.SalesQuotationDate
                                hfCustomer.Value = cQuotation.Fk_MsCustomer
                                Session("FkCustomer") = hfCustomer.Value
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
                                ddlPrint.SelectedValue = cQuotation.PrintformatSQH
                                ddlPaymentTerm.SelectedValue = cQuotation.PaymentTermSQH
                                If ddlPaymentTerm.SelectedValue = 1 Then
                                    ddlPaymentTerm.SelectedValue = "Cash Before Delivery"
                                ElseIf ddlPaymentTerm.SelectedValue = 2 Then
                                    ddlPaymentTerm.SelectedValue = "Cash On Delivery"
                                ElseIf ddlPaymentTerm.SelectedValue = 3 Then
                                    ddlPaymentTerm.SelectedValue = "Due Date After Invoice"
                                ElseIf ddlPaymentTerm.SelectedValue = 4 Then
                                    ddlPaymentTerm.SelectedValue = "Due Date On Delivery Note"
                                End If
                                txtTerm.Text = cQuotation.TermDaysSQH
                                txtDelLead.Text = cQuotation.DeliveryLead
                                txtLeadTimeProduction.Text = cQuotation.DeliveryLeadTime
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
                                txtMaterialLost.Text = txtMaterialLost.Text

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

                                txtSmrAdminChargePercent.Text = cQuotation.TotalAdminChargePercent

                                txtSmrAdminCharge.Text = cQuotation.TotalAdminChargeValue
                                txtSmrAdminCharge.Text = FormatNumber(txtSmrAdminCharge.Text)
                                txtSmrAdminCharge.Text = txtSmrAdminCharge.Text.ToString.Substring(0, txtSmrAdminCharge.Text.IndexOf("."))

                                txtSmrProfitPercent.Text = cQuotation.TotalProfitPercent
                                txtSmrProfit.Text = cQuotation.TotalProfitValue
                                txtSmrProfit.Text = FormatNumber(txtSmrProfit.Text)
                                txtSmrProfit.Text = txtSmrProfit.Text.ToString.Substring(0, txtSmrProfit.Text.IndexOf("."))

                                txtSmrVtoVCost.Text = cQuotation.TotalVtoVCost
                                txtSmrVtoVCost.Text = FormatNumber(txtSmrVtoVCost.Text)
                                txtSmrVtoVCost.Text = txtSmrVtoVCost.Text.ToString.Substring(0, txtSmrVtoVCost.Text.IndexOf("."))

                                txtSmrVtoVAdminInput.Text = cQuotation.TotalVtoVAdminInput
                                txtSmrVtoVAdminInput.Text = FormatNumber(txtSmrVtoVAdminInput.Text)
                                txtSmrVtoVAdminInput.Text = txtSmrVtoVAdminInput.Text.ToString.Substring(0, txtSmrVtoVAdminInput.Text.IndexOf("."))

                                txtSmrVtoVAdminPercent.Text = cQuotation.TotalVtoVAdminPercent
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


                                Dim dtCurrency As New DataTable
                                If cQuotation.RetrieveQuotationCurrency(dtCurrency, strErrorMessage) Then
                                    ViewState("Quotation_Edit.GridCurrency") = dtCurrency
                                    Session("CurrencyList_Edit") = ViewState("Quotation_Edit.GridCurrency")
                                    If dtCurrency.Rows.Count = 0 Then
                                        dtCurrency.Rows.Add()
                                        gvCurrency.DataSource = dtCurrency
                                        gvCurrency.DataBind()
                                    Else
                                        gvCurrency.DataSource = dtCurrency
                                        gvCurrency.DataBind()
                                    End If
                                End If
                                txtLeadTimeProduction.Text = cQuotation.LeadTimeProduction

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
                                'TotalAmountMaxfos
                                Dim TotalAmountMaxfos As Integer = 0
                                If dtTM.Rows.Count > 0 Then
                                    For i As Integer = 0 To dtTM.Rows.Count - 1
                                        If IsDBNull(dtTM.Rows(i).Item(2)) Then
                                            TotalAmountMaxfos = 0
                                        Else
                                            TotalAmountMaxfos = TotalAmountMaxfos + dtTM.Rows(i).Item(2)
                                        End If
                                    Next
                                End If
                                txtTotalAmountMaxfos.Text = TotalAmountMaxfos
                                txtTotalAmountMaxfos.Text = FormatNumber(txtTotalAmountMaxfos.Text)
                                txtTotalAmountMaxfos.Text = txtTotalAmountMaxfos.Text.ToString.Substring(0, txtTotalAmountMaxfos.Text.IndexOf("."))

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

                            'TotalAmountSupplier
                            Dim TotalAmountSupplier As Integer = 0
                            If dtTS.Rows.Count > 0 Then
                                For i As Integer = 0 To dtTS.Rows.Count - 1
                                    If IsDBNull(dtTS.Rows(i).Item(2)) Then
                                        TotalAmountSupplier = 0
                                    Else
                                        TotalAmountSupplier = TotalAmountSupplier + dtTS.Rows(i).Item(2)
                                    End If
                                Next

                            End If
                            txtTotalAmountSupplier.Text = TotalAmountSupplier
                            txtTotalAmountSupplier.Text = FormatNumber(txtTotalAmountSupplier.Text)
                            txtTotalAmountSupplier.Text = txtTotalAmountSupplier.Text.ToString.Substring(0, txtTotalAmountSupplier.Text.IndexOf("."))

                            btnBrowseCont.Enabled = True
                            btnBrowseDel.Enabled = True
                        End If
                    End If
                Next
            End If
        Catch ex As Exception
            MaintainScrollPositionOnPostBack = False

            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

#Region "Header"
    Protected Sub txtCustomerCode_TextChanged(sender As Object, e As EventArgs) Handles txtCustomerCode.TextChanged
        Session("FkCustomer") = hfCustomer.Value
        btnBrowseCont.Enabled = True
        btnBrowseDel.Enabled = True

        Dim cCustomer As New clsSales

        cCustomer.PKMsCustomer = hfCustomer.Value
        If cCustomer.RetrieveCustomerbypkQuotation(strErrorMessage) Then

            txtCustomerName.Text = cCustomer.CustomerName_SQH
            ddlPrint.SelectedValue = cCustomer.PrintType
            ddlPaymentTerm.SelectedValue = cCustomer.CustPaymentTerm
            txtTerm.Text = cCustomer.TermDays

            If cCustomer.TotalDelivery = 1 Then
                Dim cDelivery As New clsSales
                cDelivery.PKMsCustomer = hfCustomer.Value
                If cDelivery.SalesQuotation_GetDeliveryAddress(strErrorMessage) Then
                    hfCustDelivery.Value = cDelivery.Fk_MsCustomerDelivery
                    txtDelivery.Text = cDelivery.CustomerDeliveryAdressSQH
                End If
            ElseIf cCustomer.TotalDelivery > 1 Then
                hfCustDelivery.Value = ""
                txtDelivery.Text = ""
            End If

        End If

        hfCustContact.Value = ""
        txtContact.Text = ""
    End Sub

    Protected Sub txtItemCode_TextChanged(sender As Object, e As EventArgs) Handles txtItemCode.TextChanged
        Dim cItem As New ClsNPD
        cItem.Pk_MsItemParent = hfItem.Value
        If cItem.RetrieveItembypkQuotation(strErrorMessage) Then
            txtPartNo.Text = cItem.PartNumber
            txtDensity.Text = cItem.Density
            txtWeight.Text = cItem.Weight
            txtVolume.Text = cItem.Volume
        End If

    End Sub
#End Region

#Region "add specification detail"
    Protected Sub btnSetSpecification_Click(sender As Object, e As EventArgs) Handles btnSetSpecification.Click
        Try
            If String.IsNullOrEmpty(txtQtyPerUnit.Text) Then
                strErrorMessage += " Quantity Per Unit Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtQtyUnitPerMonth.Text) Then
                strErrorMessage += " Projected Production Unit Per Month Must Be Filled In.<br />"
            End If
            txtQtyPiecePerMonth.Text = txtQtyPerUnit.Text * txtQtyUnitPerMonth.Text
            If String.IsNullOrEmpty(txtQtyPiecePerMonth.Text) Then
                strErrorMessage += " Quantity Per Month Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtMaterialLost.Text) Then
                strErrorMessage += " Material Lost Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
                MaintainScrollPositionOnPostBack = False
            Else
                MaintainScrollPositionOnPostBack = True
            End If

            txtQtyPerUnit.Enabled = False
            txtQtyUnitPerMonth.Enabled = False
            txtQtyPiecePerMonth.Enabled = False
            txtMaterialLost.Enabled = False



        Catch ex As Exception
            MaintainScrollPositionOnPostBack = False
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
#End Region

#Region "add currency"
    Protected Sub btnAddCurrency_Click(sender As Object, e As EventArgs) Handles btnAddCurrency.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtCurrencyName.Text) Then
                strErrorMessage += "Currency Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCurrencyCode.Text) Then
                strErrorMessage += "Currency Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtValueOfRupiah.Text) Then
                strErrorMessage += " Value Of Rupiah Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
                MaintainScrollPositionOnPostBack = False
            Else
                MaintainScrollPositionOnPostBack = True
            End If

            Dim bool_ValueOfRupiah As Boolean
            Dim d_ValueOfRupiah As Double = 0
            Double.TryParse(txtValueOfRupiah.Text, bool_ValueOfRupiah)

            If bool_ValueOfRupiah Then
                d_ValueOfRupiah = Double.Parse(txtValueOfRupiah.Text)
                txtValueOfRupiah.Text = FormatNumber(txtValueOfRupiah.Text, 0)
            Else
                txtValueOfRupiah.Text = ""
            End If

            'GridView Currency
            Dim gridCurrencyColumn As DataTable = New DataTable()
            gridCurrencyColumn = ViewState("Quotation_Edit.GridCurrency")

            Dim dataRowCurrency As DataRow
            dataRowCurrency = gridCurrencyColumn.NewRow()
            dataRowCurrency("Curreny_Name") = txtCurrencyName.Text
            dataRowCurrency("Curreny_Code") = txtCurrencyCode.Text
            dataRowCurrency("ValueOfRupiah") = txtValueOfRupiah.Text
            gridCurrencyColumn.Rows.Add(dataRowCurrency)

            txtCurrencyName.Text = ""
            txtCurrencyCode.Text = ""
            txtValueOfRupiah.Text = ""

            If String.IsNullOrEmpty(gridCurrencyColumn.Rows(0).Item(0).ToString) Then
                gridCurrencyColumn.Rows.RemoveAt(0)
            End If
            ViewState("Quotation_Edit.GridCurrency") = gridCurrencyColumn
            gvCurrency.DataSource = gridCurrencyColumn
            gvCurrency.DataBind()
            'GridView Currency END

            Session("CurrencyList_Edit") = ViewState("Quotation_Edit.GridCurrency")
        Catch ex As Exception
            MaintainScrollPositionOnPostBack = False
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvCurrency_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvCurrency.RowEditing
        Try
            MaintainScrollPositionOnPostBack = True

            gvCurrency.EditIndex = e.NewEditIndex
            Dim gridCurrencyColumn As DataTable = New DataTable()
            gridCurrencyColumn = ViewState("Quotation_Edit.GridCurrency")
            gvCurrency.DataSource = gridCurrencyColumn
            gvCurrency.DataBind()
            Dim RefNo1 As Label = gvCurrency.Rows(gvCurrency.EditIndex).FindControl("txtCurrencyName")

            If gridCurrencyColumn.Rows.Count >= 1 Then
                For i As Integer = 0 To gridCurrencyColumn.Rows.Count - 1
                    If (gridCurrencyColumn.Rows(i).Item("Curreny_Name") = RefNo1.Text) Then
                        txtCurrencyName.Text = gridCurrencyColumn.Rows(i).Item("Curreny_Name")
                        txtCurrencyCode.Text = gridCurrencyColumn.Rows(i).Item("Curreny_Code")
                        txtValueOfRupiah.Text = gridCurrencyColumn.Rows(i).Item("ValueOfRupiah")

                        gridCurrencyColumn.Rows.Remove(gridCurrencyColumn.Rows(i))
                    End If
                Next
            End If

            gvCurrency.EditIndex = -1
            If gridCurrencyColumn.Rows.Count = 0 Then
                Dim dataRowCurrency As DataRow
                dataRowCurrency = gridCurrencyColumn.NewRow()
                dataRowCurrency("Curreny_Name") = ""
                dataRowCurrency("Curreny_Code") = ""
                dataRowCurrency("ValueOfRupiah") = ""

                gridCurrencyColumn.Rows.Add(dataRowCurrency)
                ViewState("Quotation_Edit.GridCurrency") = gridCurrencyColumn

                gvCurrency.DataSource = gridCurrencyColumn
                gvCurrency.DataBind()
                gvCurrency.Rows(0).Cells(4).Visible = False
                gvCurrency.Rows(0).Cells(5).Visible = False
            Else
                ViewState("Quotation_Edit.GridCurrency") = gridCurrencyColumn
                gvCurrency.DataSource = gridCurrencyColumn
                gvCurrency.DataBind()
                gvCurrency.Rows(0).Cells(4).Visible = False
                gvCurrency.Rows(0).Cells(5).Visible = False
            End If

        Catch ex As Exception
            gvCurrency.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvCurrency_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvCurrency.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then
                MaintainScrollPositionOnPostBack = True

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvCurrency_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvCurrency.RowDeleting
        Try
            MaintainScrollPositionOnPostBack = True

            Dim gridCurrencyColumn As DataTable = New DataTable()
            gridCurrencyColumn = ViewState("Quotation_Edit.GridCurrency")
            Dim Refno1 As String = gridCurrencyColumn.Rows(e.RowIndex).Item("Curreny_Name")
            gridCurrencyColumn.Rows.RemoveAt(e.RowIndex)

            If gridCurrencyColumn.Rows.Count = 0 Then
                gridCurrencyColumn.Rows.Add()
                ViewState("Quotation_Edit.GridCurrency") = gridCurrencyColumn
                gvCurrency.DataSource = gridCurrencyColumn
                gvCurrency.DataBind()
                gvCurrency.Rows(0).Cells(4).Visible = False
                gvCurrency.Rows(0).Cells(5).Visible = False
            Else
                ViewState("Quotation_Edit.GridCurrency") = gridCurrencyColumn
                gvCurrency.DataSource = gridCurrencyColumn
                gvCurrency.DataBind()
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
#End Region

#Region "add material"
    Protected Sub btnAddMaterial_Click(sender As Object, e As EventArgs) Handles btnAddMaterial.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtMaterialCode.Text) Then
                strErrorMessage += "Select Material Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtMaterialName.Text) Then
                strErrorMessage += "Material Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCurrencyCodeMaterial.Text) Then
                strErrorMessage += "Select Currency Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
                MaintainScrollPositionOnPostBack = False
            Else
                MaintainScrollPositionOnPostBack = True
            End If

            Dim MaterialLost As Decimal = CDec(txtMaterialLost.Text)
            Dim Consumpt As Decimal = CDec(txtConsumptionMaterial.Text)
            'Dim CurrencyValue As Decimal = CDec(hfValueOfRupiahCurrencyMaterial.Value)
            Dim gridCurrencyColumn As DataTable = New DataTable()
            gridCurrencyColumn = ViewState("Quotation_Edit.GridCurrency")
            Dim CurrencyValue As Decimal = gridCurrencyColumn.Rows(0).Item("ValueOfRupiah")

            Dim UnitCost As Decimal = CDec(txtUnitCostMaterial.Text)
            Dim AmountMaterial As Decimal = CDec((Consumpt + (Consumpt * MaterialLost / 100)) * UnitCost)
            Dim AmountMaterials As String = AmountMaterial.ToString
            AmountMaterials = AmountMaterials.Remove(AmountMaterials.Length - 2)
            Dim AmountRupiahMaterial As Decimal = CDec(AmountMaterial * CurrencyValue)

            Dim AmountRupiahMaterialS As String = AmountRupiahMaterial.ToString
            AmountRupiahMaterialS = AmountRupiahMaterialS.Substring(0, AmountRupiahMaterialS.IndexOf("."))

            Dim bool_txtAmountRupiahMaterial As Boolean
            Dim d_AmountRupiahMaterial As Double = 0
            Double.TryParse(AmountRupiahMaterialS, bool_txtAmountRupiahMaterial)

            If bool_txtAmountRupiahMaterial Then
                d_AmountRupiahMaterial = Double.Parse(AmountRupiahMaterialS)
                AmountRupiahMaterialS = FormatNumber(AmountRupiahMaterialS, 0)
            Else
                AmountRupiahMaterialS = ""
            End If

            'GridView Material
            Dim gridMaterialColumn As DataTable = New DataTable()
            gridMaterialColumn = ViewState("Quotation_Detail.GridMaterial")

            For i As Integer = 0 To gridMaterialColumn.Rows.Count - 1
                If hfMaterial.Value = gridMaterialColumn.Rows(i).Item("Fk_Material").ToString Then
                    Throw New Exception("Material Already Inserted.")
                End If
            Next

            Dim dataRowMaterial As DataRow
            dataRowMaterial = gridMaterialColumn.NewRow()
            dataRowMaterial("Fk_Material") = hfMaterial.Value
            dataRowMaterial("Material_Code") = txtMaterialCode.Text
            dataRowMaterial("Material_Name") = txtMaterialName.Text
            dataRowMaterial("ConsumptionMaterial") = txtConsumptionMaterial.Text
            dataRowMaterial("CurrencyCodeMaterial") = txtCurrencyCodeMaterial.Text
            dataRowMaterial("ValueOfRupiahCurrencyMaterial") = hfValueOfRupiahCurrencyMaterial.Value
            dataRowMaterial("UnitCostMaterial") = txtUnitCostMaterial.Text
            dataRowMaterial("AmountMaterial") = AmountMaterials
            dataRowMaterial("LocalOrImport") = rbLocalOrImport.SelectedValue
            dataRowMaterial("CountryMaterial") = txtCountryMaterial.Text
            dataRowMaterial("AmountRupiahMaterial") = AmountRupiahMaterialS

            gridMaterialColumn.Rows.Add(dataRowMaterial)
            hfMaterial.Value = ""
            txtMaterialCode.Text = ""
            txtMaterialName.Text = ""
            txtConsumptionMaterial.Text = ""
            txtCurrencyCodeMaterial.Text = ""
            hfValueOfRupiahCurrencyMaterial.Value = ""
            txtUnitCostMaterial.Text = ""
            rbLocalOrImport.SelectedValue = ""
            txtCountryMaterial.Text = ""

            If String.IsNullOrEmpty(gridMaterialColumn.Rows(0).Item(0).ToString) Then
                gridMaterialColumn.Rows.RemoveAt(0)
            End If

            ViewState("Quotation_Detail.GridMaterial") = gridMaterialColumn
            gvMaterial.DataSource = gridMaterialColumn
            gvMaterial.DataBind()
            'GridView Material END

        Catch ex As Exception
            MaintainScrollPositionOnPostBack = False
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvMaterial_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvMaterial.RowEditing
        Try
            MaintainScrollPositionOnPostBack = True

            gvMaterial.EditIndex = e.NewEditIndex
            Dim gridMaterialColumn As DataTable = New DataTable()
            gridMaterialColumn = ViewState("Quotation_Detail.GridMaterial")
            gvMaterial.DataSource = gridMaterialColumn
            gvMaterial.DataBind()
            Dim RefNo1 As HiddenField = gvMaterial.Rows(gvMaterial.EditIndex).FindControl("hfMaterial")

            If gridMaterialColumn.Rows.Count >= 1 Then
                For i As Integer = 0 To gridMaterialColumn.Rows.Count - 1
                    If (gridMaterialColumn.Rows(i).Item("Fk_Material") = RefNo1.Value) Then
                        hfMaterial.Value = gridMaterialColumn.Rows(i).Item("Fk_Material")
                        txtMaterialCode.Text = gridMaterialColumn.Rows(i).Item("Material_Code")
                        txtMaterialName.Text = gridMaterialColumn.Rows(i).Item("Material_Name")
                        txtConsumptionMaterial.Text = gridMaterialColumn.Rows(i).Item("ConsumptionMaterial")
                        txtCurrencyCodeMaterial.Text = gridMaterialColumn.Rows(i).Item("CurrencyCodeMaterial")
                        hfValueOfRupiahCurrencyMaterial.Value = gridMaterialColumn.Rows(i).Item("ValueOfRupiahCurrencyMaterial")
                        txtUnitCostMaterial.Text = gridMaterialColumn.Rows(i).Item("UnitCostMaterial")
                        rbLocalOrImport.SelectedValue = gridMaterialColumn.Rows(i).Item("LocalOrImport")
                        txtCountryMaterial.Text = gridMaterialColumn.Rows(i).Item("CountryMaterial")

                        gridMaterialColumn.Rows.Remove(gridMaterialColumn.Rows(i))
                    End If
                Next
            End If

            gvMaterial.EditIndex = -1
            If gridMaterialColumn.Rows.Count = 0 Then
                Dim dataRowMaterial As DataRow
                dataRowMaterial = gridMaterialColumn.NewRow()
                dataRowMaterial("Fk_Material") = ""
                dataRowMaterial("Material_Code") = ""
                dataRowMaterial("Material_Name") = ""
                dataRowMaterial("ConsumptionMaterial") = ""
                dataRowMaterial("CurrencyCodeMaterial") = ""
                dataRowMaterial("ValueOfRupiahCurrencyMaterial") = ""
                dataRowMaterial("UnitCostMaterial") = ""
                dataRowMaterial("AmountMaterial") = ""
                dataRowMaterial("LocalOrImport") = ""
                dataRowMaterial("CountryMaterial") = ""
                dataRowMaterial("AmountRupiahMaterial") = ""

                gridMaterialColumn.Rows.Add(dataRowMaterial)
                ViewState("Quotation_Detail.GridMaterial") = gridMaterialColumn

                gvMaterial.DataSource = gridMaterialColumn
                gvMaterial.DataBind()
                gvMaterial.Rows(0).Cells(10).Visible = False
                gvMaterial.Rows(0).Cells(11).Visible = False
            Else
                ViewState("Quotation_Detail.GridMaterial") = gridMaterialColumn
                gvMaterial.DataSource = gridMaterialColumn
                gvMaterial.DataBind()
                gvMaterial.Rows(0).Cells(10).Visible = False
                gvMaterial.Rows(0).Cells(11).Visible = False
            End If

        Catch ex As Exception
            gvMaterial.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvMaterial_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvMaterial.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then
                MaintainScrollPositionOnPostBack = True

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvMaterial_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvMaterial.RowDeleting
        Try
            MaintainScrollPositionOnPostBack = True

            Dim gridMaterialColumn As DataTable = New DataTable()
            gridMaterialColumn = ViewState("Quotation_Detail.GridMaterial")
            Dim FkPurchaseRequest As String = gridMaterialColumn.Rows(e.RowIndex).Item("Fk_Material")
            gridMaterialColumn.Rows.RemoveAt(e.RowIndex)

            If gridMaterialColumn.Rows.Count = 0 Then
                gridMaterialColumn.Rows.Add()
                ViewState("Quotation_Detail.GridMaterial") = gridMaterialColumn
                gvMaterial.DataSource = gridMaterialColumn
                gvMaterial.DataBind()
                gvMaterial.Rows(0).Cells(10).Visible = False
                gvMaterial.Rows(0).Cells(11).Visible = False
            Else
                ViewState("Quotation_Detail.GridMaterial") = gridMaterialColumn
                gvMaterial.DataSource = gridMaterialColumn
                gvMaterial.DataBind()
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
#End Region

#Region "add purchase part"
    Protected Sub btnAddPurchasePart_Click(sender As Object, e As EventArgs) Handles btnAddPurchasePart.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtPurchasePartCode.Text) Then
                strErrorMessage += "Select Purchase Part Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtPurchasePartName.Text) Then
                strErrorMessage += "Purchase Part Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtQtyPurchasePart.Text) Then
                strErrorMessage += "Quantity Purchase Part Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtUnitCostPurchasePart.Text) Then
                strErrorMessage += "Unit Cost Purchase Part Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
                MaintainScrollPositionOnPostBack = False
            Else
                MaintainScrollPositionOnPostBack = True
            End If

            Dim QuantityPurchasePart As Decimal = CDec(txtQtyPurchasePart.Text)
            Dim UnitCostPurchasePart As Decimal = CDec(txtUnitCostPurchasePart.Text)
            Dim AmountPurchasePart As Decimal = QuantityPurchasePart * UnitCostPurchasePart

            Dim AmountPurchasePartS As String = AmountPurchasePart.ToString

            Dim bool_AmountPurchasePartS As Boolean
            Dim d_AmountPurchasePartS As Double = 0
            Double.TryParse(AmountPurchasePartS, bool_AmountPurchasePartS)

            If bool_AmountPurchasePartS Then
                d_AmountPurchasePartS = Double.Parse(AmountPurchasePartS)
                AmountPurchasePartS = FormatNumber(AmountPurchasePartS, 0)
            Else
                AmountPurchasePartS = ""
            End If

            'GridView Material
            Dim gridPurchasePartColumn As DataTable = New DataTable()
            gridPurchasePartColumn = ViewState("Quotation_Detail.GridPurchasePart")

            For i As Integer = 0 To gridPurchasePartColumn.Rows.Count - 1
                If hfPurchasePart.Value = gridPurchasePartColumn.Rows(i).Item("Fk_PurchasePart").ToString Then
                    Throw New Exception("Purchase Part Already Inserted.")
                End If
            Next

            Dim dataRowPurchasePart As DataRow
            dataRowPurchasePart = gridPurchasePartColumn.NewRow()
            dataRowPurchasePart("Fk_PurchasePart") = hfPurchasePart.Value
            dataRowPurchasePart("PurchasePartCode") = txtPurchasePartCode.Text
            dataRowPurchasePart("PurchasePartName") = txtPurchasePartName.Text
            dataRowPurchasePart("QuantityPurchasePart") = txtQtyPurchasePart.Text
            dataRowPurchasePart("CurrencyPurchasePart") = txtCurrencyPurchasePart.Text
            dataRowPurchasePart("ValueOfRupiahCurrencyPurchasePart") = hfValueOfRupiahCurrencyPurchasePart.Value
            dataRowPurchasePart("UnitCostPurchasePart") = txtUnitCostPurchasePart.Text
            dataRowPurchasePart("AmountPurchasePart") = AmountPurchasePartS
            'dataRowPurchasePart("AmountRupiahPurchasePart") = ""
            dataRowPurchasePart("CountryPurchasePart") = txtCountryPurchasePart.Text
            dataRowPurchasePart("VSN") = txtVSN.Text
            dataRowPurchasePart("SupplierName") = txtSupplierName.Text

            gridPurchasePartColumn.Rows.Add(dataRowPurchasePart)
            hfPurchasePart.Value = ""
            txtPurchasePartCode.Text = ""
            txtPurchasePartName.Text = ""
            txtQtyPurchasePart.Text = ""
            txtCurrencyPurchasePart.Text = ""
            hfValueOfRupiahCurrencyPurchasePart.Value = ""
            txtUnitCostPurchasePart.Text = ""
            txtCountryPurchasePart.Text = ""
            txtVSN.Text = ""
            txtSupplierName.Text = ""
            txtAmountPurchasePart.Text = ""

            'If String.IsNullOrEmpty(gridPurchasePartColumn.Rows(0).Item(0).ToString) Then
            '    gridPurchasePartColumn.Rows.RemoveAt(0)
            'End If

            If String.IsNullOrEmpty(gridPurchasePartColumn.Rows(0).Item(1).ToString) Then
                gridPurchasePartColumn.Rows.RemoveAt(0)
            End If

            ViewState("Quotation_Detail.GridPurchasePart") = gridPurchasePartColumn
            gvPurchasePart.DataSource = gridPurchasePartColumn
            gvPurchasePart.DataBind()
            'GridView Material END

        Catch ex As Exception
            MaintainScrollPositionOnPostBack = False
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvPurchasePart_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvPurchasePart.RowEditing
        Try
            MaintainScrollPositionOnPostBack = True
            gvPurchasePart.EditIndex = e.NewEditIndex

            Dim gridPurchasePartColumn As DataTable = New DataTable()
            gridPurchasePartColumn = ViewState("Quotation_Detail.GridPurchasePart")
            gvPurchasePart.DataSource = gridPurchasePartColumn
            gvPurchasePart.DataBind()
            Dim RefNo1 As HiddenField = gvPurchasePart.Rows(gvPurchasePart.EditIndex).FindControl("hfPurchasePart")

            If gridPurchasePartColumn.Rows.Count >= 1 Then
                For i As Integer = 0 To gridPurchasePartColumn.Rows.Count - 1
                    If (gridPurchasePartColumn.Rows(i).Item("Fk_PurchasePart") = RefNo1.Value) Then
                        hfPurchasePart.Value = gridPurchasePartColumn.Rows(i).Item("Fk_PurchasePart")
                        txtPurchasePartCode.Text = gridPurchasePartColumn.Rows(i).Item("PurchasePartCode")
                        txtPurchasePartName.Text = gridPurchasePartColumn.Rows(i).Item("PurchasePartName")
                        txtQtyPurchasePart.Text = gridPurchasePartColumn.Rows(i).Item("QuantityPurchasePart")
                        txtCurrencyPurchasePart.Text = gridPurchasePartColumn.Rows(i).Item("CurrencyPurchasePart")
                        hfValueOfRupiahCurrencyPurchasePart.Value = gridPurchasePartColumn.Rows(i).Item("ValueOfRupiahCurrencyPurchasePart")
                        txtUnitCostPurchasePart.Text = gridPurchasePartColumn.Rows(i).Item("UnitCostPurchasePart")
                        txtAmountPurchasePart.Text = gridPurchasePartColumn.Rows(i).Item("AmountPurchasePart")
                        txtCountryPurchasePart.Text = gridPurchasePartColumn.Rows(i).Item("CountryPurchasePart")
                        txtVSN.Text = gridPurchasePartColumn.Rows(i).Item("VSN")
                        txtSupplierName.Text = gridPurchasePartColumn.Rows(i).Item("SupplierName")

                        gridPurchasePartColumn.Rows.Remove(gridPurchasePartColumn.Rows(i))
                    End If
                Next
            End If

            gvPurchasePart.EditIndex = -1
            If gridPurchasePartColumn.Rows.Count = 0 Then
                Dim dataRowPurchasePart As DataRow
                dataRowPurchasePart = gridPurchasePartColumn.NewRow()
                dataRowPurchasePart("Fk_PurchasePart") = 0
                dataRowPurchasePart("PurchasePartCode") = ""
                dataRowPurchasePart("PurchasePartName") = ""
                dataRowPurchasePart("QuantityPurchasePart") = ""
                dataRowPurchasePart("CurrencyPurchasePart") = ""
                dataRowPurchasePart("ValueOfRupiahCurrencyPurchasePart") = ""
                dataRowPurchasePart("UnitCostPurchasePart") = ""
                dataRowPurchasePart("AmountPurchasePart") = ""
                'dataRowPurchasePart("AmountRupiahPurchasePart") = ""
                dataRowPurchasePart("CountryPurchasePart") = ""
                dataRowPurchasePart("VSN") = ""
                dataRowPurchasePart("SupplierName") = ""

                gridPurchasePartColumn.Rows.Add(dataRowPurchasePart)
                ViewState("Quotation_Detail.GridPurchasePart") = gridPurchasePartColumn

                gvPurchasePart.DataSource = gridPurchasePartColumn
                gvPurchasePart.DataBind()
                gvPurchasePart.Rows(0).Cells(10).Visible = False
                gvPurchasePart.Rows(0).Cells(11).Visible = False
            Else
                ViewState("Quotation_Detail.GridMaterial") = gridPurchasePartColumn
                gvPurchasePart.DataSource = gridPurchasePartColumn
                gvPurchasePart.DataBind()
                gvPurchasePart.Rows(0).Cells(10).Visible = False
                gvPurchasePart.Rows(0).Cells(11).Visible = False
            End If

        Catch ex As Exception
            gvPurchasePart.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvPurchasePart_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvPurchasePart.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then
                MaintainScrollPositionOnPostBack = True

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvPurchasePart_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvPurchasePart.RowDeleting
        Try
            MaintainScrollPositionOnPostBack = True

            Dim gridPurchasePartColumn As DataTable = New DataTable()
            gridPurchasePartColumn = ViewState("Quotation_Detail.GridPurchasePart")
            Dim Fk_PurchasePart As String = gridPurchasePartColumn.Rows(e.RowIndex).Item("Fk_PurchasePart")
            gridPurchasePartColumn.Rows.RemoveAt(e.RowIndex)

            If gridPurchasePartColumn.Rows.Count = 0 Then
                gridPurchasePartColumn.Rows.Add()
                ViewState("Quotation_Detail.GridPurchasePart") = gridPurchasePartColumn
                gvPurchasePart.DataSource = gridPurchasePartColumn
                gvPurchasePart.DataBind()
                gvPurchasePart.Rows(0).Cells(10).Visible = False
                gvPurchasePart.Rows(0).Cells(11).Visible = False
            Else
                ViewState("Quotation_Detail.GridPurchasePart") = gridPurchasePartColumn
                gvPurchasePart.DataSource = gridPurchasePartColumn
                gvPurchasePart.DataBind()
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
#End Region

#Region "add manufacturing"
    Protected Sub btnAddManufacturing_Click(sender As Object, e As EventArgs) Handles btnAddManufacturing.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtProcessName.Text) Then
                strErrorMessage += "Process Name Part Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtMachineCode.Text) Then
                strErrorMessage += "Select Machine Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtMachineName.Text) Then
                strErrorMessage += "Machine Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtLTProcess.Text) Then
                strErrorMessage += "L/T Process Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtUnitHour.Text) Then
                strErrorMessage += "Unit Hour Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
                MaintainScrollPositionOnPostBack = False
            Else
                MaintainScrollPositionOnPostBack = True
            End If

            Dim LTProcess As Double = CDbl(txtLTProcess.Text) / 3600
            Dim LTProcessS As String = FormatNumber(LTProcess, 4)

            Dim LTProcess_UC As Decimal = CDec(LTProcessS)
            Dim UnitHour_UC As Decimal = CDec(txtUnitHour.Text)
            Dim PPUPM_UC As Decimal = CDec(txtQtyUnitPerMonth.Text)

            Dim UnitCost As Decimal = ((UnitHour_UC * LTProcess_UC) / 20) + ((UnitHour_UC * 4) / PPUPM_UC)
            Dim UnitCostS As String = UnitCost.ToString
            UnitCostS = UnitCostS.Substring(0, UnitCostS.IndexOf("."))
            UnitCostS = FormatNumber(UnitCostS, 0)

            Dim AmountRupiahManufacturing As String = UnitCostS

            Dim bool_AmountRupiahManufacturing As Boolean
            Dim d_AmountRupiahManufacturing As Double = 0
            Double.TryParse(AmountRupiahManufacturing, bool_AmountRupiahManufacturing)
            If bool_AmountRupiahManufacturing Then
                d_AmountRupiahManufacturing = Double.Parse(AmountRupiahManufacturing)
                AmountRupiahManufacturing = FormatNumber(AmountRupiahManufacturing, 0)
            Else
                AmountRupiahManufacturing = ""
            End If

            Dim bool_UnitCostS As Boolean
            Dim d_UnitCostS As Double = 0
            Double.TryParse(UnitCostS, bool_UnitCostS)
            If bool_UnitCostS Then
                d_UnitCostS = Double.Parse(UnitCostS)
                UnitCostS = FormatNumber(UnitCostS, 0)
            Else
                UnitCostS = ""
            End If

            Dim bool_UnitHourS As Boolean
            Dim d_UnitHourS As Double = 0
            Double.TryParse(UnitHour_UC, bool_UnitHourS)
            If bool_UnitCostS Then
                d_UnitHourS = Double.Parse(UnitHour_UC)
                UnitHour_UC = FormatNumber(UnitHour_UC, 0)
            Else
                UnitHour_UC = ""
            End If

            Dim gridManufacturingColumn As DataTable = New DataTable()
            gridManufacturingColumn = ViewState("Quotation_Detail.GridManufacturing")

            For i As Integer = 0 To gridManufacturingColumn.Rows.Count - 1
                If hfMachine.Value = gridManufacturingColumn.Rows(i).Item("Fk_Machine").ToString Then
                    Throw New Exception("Machine Already Inserted.")
                End If
            Next

            Dim dataRowManufacturing As DataRow
            dataRowManufacturing = gridManufacturingColumn.NewRow()
            dataRowManufacturing("ProcessName") = txtProcessName.Text
            dataRowManufacturing("Fk_Machine") = hfMachine.Value
            dataRowManufacturing("MachineCode") = txtMachineCode.Text
            dataRowManufacturing("MachineName") = txtMachineName.Text
            dataRowManufacturing("LTProcess") = LTProcessS
            dataRowManufacturing("UnitHour") = txtUnitHour.Text
            dataRowManufacturing("UnitCostManufacturing") = UnitCostS
            dataRowManufacturing("AmountRupiahManufacturing") = AmountRupiahManufacturing
            dataRowManufacturing("RemarkManufacturing") = txtRemarkManufacturing.Text

            gridManufacturingColumn.Rows.Add(dataRowManufacturing)
            txtProcessName.Text = ""
            hfMachine.Value = ""
            txtMachineCode.Text = ""
            txtMachineName.Text = ""
            txtLTProcess.Text = ""
            txtUnitHour.Text = ""
            txtUnitCostManufacturing.Text = ""
            txtAmountRupiahManufacturing.Text = ""
            txtRemarkManufacturing.Text = ""


            If String.IsNullOrEmpty(gridManufacturingColumn.Rows(0).Item(0).ToString) Then
                gridManufacturingColumn.Rows.RemoveAt(0)
            End If

            ViewState("Quotation_Detail.GridManufacturing") = gridManufacturingColumn
            gvManufacturing.DataSource = gridManufacturingColumn
            gvManufacturing.DataBind()

        Catch ex As Exception
            MaintainScrollPositionOnPostBack = False
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvManufacturing_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvManufacturing.RowEditing
        Try
            MaintainScrollPositionOnPostBack = True
            gvManufacturing.EditIndex = e.NewEditIndex

            Dim gridManufacturingColumn As DataTable = New DataTable()
            gridManufacturingColumn = ViewState("Quotation_Detail.GridManufacturing")
            gvManufacturing.DataSource = gridManufacturingColumn
            gvManufacturing.DataBind()
            Dim RefNo1 As HiddenField = gvManufacturing.Rows(gvManufacturing.EditIndex).FindControl("hfMachine")

            If gridManufacturingColumn.Rows.Count >= 1 Then
                For i As Integer = 0 To gridManufacturingColumn.Rows.Count - 1
                    If (gridManufacturingColumn.Rows(i).Item("Fk_Machine") = RefNo1.Value) Then
                        hfMachine.Value = gridManufacturingColumn.Rows(i).Item("Fk_Machine")
                        txtMachineCode.Text = gridManufacturingColumn.Rows(i).Item("MachineCode")
                        txtMachineName.Text = gridManufacturingColumn.Rows(i).Item("MachineName")
                        txtProcessName.Text = gridManufacturingColumn.Rows(i).Item("ProcessName")
                        Dim LTProcess As Decimal = CDec(gridManufacturingColumn.Rows(i).Item("LTProcess")) * 3600

                        'pembulatan angka 
                        Dim LTProcessS As String = LTProcess.ToString
                        Dim A As String = LTProcessS
                        Dim B As String = A.Substring(A.IndexOf("."), 2)
                        B = B.Replace(".", "")
                        A = A.Substring(0, A.IndexOf("."))

                        Dim D As String
                        If B >= 6 Then
                            Dim C As Integer = CInt(A) + 1
                            D = C.ToString
                        Else
                            Dim C As Integer = CInt(A)
                            D = C.ToString
                        End If
                        'pembulatan angka 

                        txtLTProcess.Text = D
                        txtUnitHour.Text = gridManufacturingColumn.Rows(i).Item("UnitHour")
                        txtUnitCostManufacturing.Text = gridManufacturingColumn.Rows(i).Item("UnitCostManufacturing")
                        txtAmountRupiahManufacturing.Text = gridManufacturingColumn.Rows(i).Item("AmountRupiahManufacturing")
                        txtRemarkManufacturing.Text = gridManufacturingColumn.Rows(i).Item("RemarkManufacturing")

                        gridManufacturingColumn.Rows.Remove(gridManufacturingColumn.Rows(i))
                    End If
                Next
            End If

            gvMaterial.EditIndex = -1
            If gridManufacturingColumn.Rows.Count = 0 Then
                Dim dataRowManufacturing As DataRow
                dataRowManufacturing = gridManufacturingColumn.NewRow()
                dataRowManufacturing("ProcessName") = ""
                dataRowManufacturing("Fk_Machine") = 0
                dataRowManufacturing("MachineCode") = ""
                dataRowManufacturing("MachineName") = ""
                dataRowManufacturing("LTProcess") = ""
                dataRowManufacturing("UnitHour") = ""
                dataRowManufacturing("UnitCostManufacturing") = ""
                dataRowManufacturing("AmountRupiahManufacturing") = ""
                dataRowManufacturing("RemarkManufacturing") = ""

                gridManufacturingColumn.Rows.Add(dataRowManufacturing)
                ViewState("Quotation_Detail.GridManufacturing") = gridManufacturingColumn

                gvManufacturing.DataSource = gridManufacturingColumn
                gvManufacturing.DataBind()
                gvManufacturing.Rows(0).Cells(9).Visible = False
                gvManufacturing.Rows(0).Cells(10).Visible = False
            Else
                ViewState("Quotation_Detail.GridManufacturing") = gridManufacturingColumn
                gvManufacturing.DataSource = gridManufacturingColumn
                gvManufacturing.DataBind()
                gvManufacturing.Rows(0).Cells(9).Visible = False
                gvManufacturing.Rows(0).Cells(10).Visible = False
            End If

        Catch ex As Exception
            gvPurchasePart.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvManufacturing_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvManufacturing.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then
                MaintainScrollPositionOnPostBack = True

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvManufacturing_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvManufacturing.RowDeleting
        Try
            MaintainScrollPositionOnPostBack = True

            Dim gridManufacturingColumn As DataTable = New DataTable()
            gridManufacturingColumn = ViewState("Quotation_Detail.GridManufacturing")
            Dim Fk_Machine As String = gridManufacturingColumn.Rows(e.RowIndex).Item("Fk_Machine")
            gridManufacturingColumn.Rows.RemoveAt(e.RowIndex)

            If gridManufacturingColumn.Rows.Count = 0 Then
                gridManufacturingColumn.Rows.Add()
                ViewState("Quotation_Detail.GridManufacturing") = gridManufacturingColumn
                gvManufacturing.DataSource = gridManufacturingColumn
                gvManufacturing.DataBind()
                gvManufacturing.Rows(0).Cells(9).Visible = False
                gvManufacturing.Rows(0).Cells(10).Visible = False
            Else
                ViewState("Quotation_Detail.GridManufacturing") = gridManufacturingColumn
                gvManufacturing.DataSource = gridManufacturingColumn
                gvManufacturing.DataBind()
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
#End Region

#Region "add supplier's tooling "
    Protected Sub rbToolTS_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbToolTS.SelectedIndexChanged
        MaintainScrollPositionOnPostBack = True

        If rbToolTS.SelectedValue = "Dies" Then
            txtCostPcsTS.Enabled = False
            txtAmountRupiahTS.Enabled = True
            txtDeprQtyTS.Enabled = True
        Else
            txtCostPcsTS.Enabled = False
            txtAmountRupiahTS.Enabled = False
            txtDeprQtyTS.Enabled = False

            txtCostPcsTS.Text = Nothing
            txtAmountRupiahTS.Text = Nothing
            txtDeprQtyTS.Text = Nothing
        End If
    End Sub

    Protected Sub btnAddToolingTS_Click(sender As Object, e As EventArgs) Handles btnAddToolingTS.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(rbToolTS.SelectedValue) Then
                strErrorMessage += "Tool Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
                MaintainScrollPositionOnPostBack = False
            Else
                MaintainScrollPositionOnPostBack = True
            End If

            If rbToolTS.SelectedValue = "Dies" Then
                If String.IsNullOrEmpty(txtAmountRupiahTS.Text) Then
                    strErrorMessage += "Amount (Rp) Must Be Filled In.<br />"
                End If
                If String.IsNullOrEmpty(txtDeprQtyTS.Text) Then
                    strErrorMessage += "Deprt Qty (pcs) Must Be Filled In.<br />"
                End If

                If Not String.IsNullOrEmpty(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                    MaintainScrollPositionOnPostBack = False
                Else
                    MaintainScrollPositionOnPostBack = True
                End If

                Dim gridTSColumn As DataTable = New DataTable()
                gridTSColumn = ViewState("Quotation_Detail.GridTS")

                For i As Integer = 0 To gridTSColumn.Rows.Count - 1
                    If rbToolTS.SelectedValue = gridTSColumn.Rows(i).Item("Tool_TS").ToString Then
                        Throw New Exception("Tool Already Selected.")
                    End If
                Next

                Dim bool_AmountRupiahTS As Boolean
                Dim d_AmountRupiahTS As Double = 0
                Double.TryParse(txtAmountRupiahTS.Text, bool_AmountRupiahTS)

                If bool_AmountRupiahTS Then
                    d_AmountRupiahTS = Double.Parse(txtAmountRupiahTS.Text)
                    txtAmountRupiahTS.Text = FormatNumber(txtAmountRupiahTS.Text, 0)
                Else
                    txtAmountRupiahTS.Text = ""
                End If

                Dim bool_DeprQtyTS As Boolean
                Dim d_DeprQtyTS As Double = 0
                Double.TryParse(txtDeprQtyTS.Text, bool_DeprQtyTS)
                If bool_DeprQtyTS Then
                    d_DeprQtyTS = Double.Parse(txtDeprQtyTS.Text)
                    txtDeprQtyTS.Text = FormatNumber(txtDeprQtyTS.Text, 0)
                Else
                    txtDeprQtyTS.Text = ""
                End If

                Dim bool_CostPcsTS As Boolean
                Dim d_CostPcsTS As Double = 0
                Double.TryParse(txtCostPcsTS.Text, bool_CostPcsTS)

                If bool_CostPcsTS Then
                    d_CostPcsTS = Double.Parse(txtCostPcsTS.Text)
                    txtCostPcsTS.Text = FormatNumber(txtCostPcsTS.Text, 0)
                Else
                    txtCostPcsTS.Text = ""
                End If

                txtCostPcsTS.Text = CDec(txtAmountRupiahTS.Text) / CDec(txtDeprQtyTS.Text)
                txtCostPcsTS.Text = FormatNumber(txtCostPcsTS.Text, 2)
                txtCostPcsTS.Text = txtCostPcsTS.Text.Replace(".00", "")

                Dim dataRowTS As DataRow
                dataRowTS = gridTSColumn.NewRow()
                dataRowTS("Tool_TS") = rbToolTS.SelectedValue
                dataRowTS("Location_TS") = txtLocationTS.Text
                dataRowTS("AmountRupiah_TS") = txtAmountRupiahTS.Text
                dataRowTS("DeprQty_TS") = txtDeprQtyTS.Text
                dataRowTS("CostPcs_TS") = txtCostPcsTS.Text

                gridTSColumn.Rows.Add(dataRowTS)
                rbToolTS.ClearSelection()
                txtLocationTS.Text = ""
                txtAmountRupiahTS.Text = ""
                txtDeprQtyTS.Text = ""
                txtCostPcsTS.Text = ""

                If String.IsNullOrEmpty(gridTSColumn.Rows(0).Item(0).ToString) Then
                    gridTSColumn.Rows.RemoveAt(0)
                End If

                ViewState("Quotation_Detail.GridTS") = gridTSColumn
                gvTS.DataSource = gridTSColumn
                gvTS.DataBind()
                Dim sum As Decimal = 0
                If gridTSColumn.Rows.Count > 0 Then
                    For i As Integer = 0 To gridTSColumn.Rows.Count - 1
                        sum += gridTSColumn.Rows(i).Item(2)
                    Next
                End If
                txtTotalAmountSupplier.Text = sum
                txtTotalAmountSupplier.Text = FormatNumber(txtTotalAmountSupplier.Text)
                txtTotalAmountSupplier.Text = txtTotalAmountSupplier.Text.ToString.Substring(0, txtTotalAmountSupplier.Text.IndexOf("."))

            Else

                Dim gridTSColumn As DataTable = New DataTable()
                gridTSColumn = ViewState("Quotation_Detail.GridTS")

                For i As Integer = 0 To gridTSColumn.Rows.Count - 1
                    If rbToolTS.SelectedValue = gridTSColumn.Rows(i).Item("Tool_TS").ToString Then
                        Throw New Exception("Tool Already Selected.")
                    End If
                Next

                Dim AmountRPDies As Decimal
                Dim DQP_Dies As Integer
                Dim CostPCSDies As Decimal

                For j As Integer = 0 To gridTSColumn.Rows.Count - 1
                    If gridTSColumn.Rows(j).Item("Tool_TS").ToString = "Dies" Then
                        AmountRPDies = CDec(gridTSColumn.Rows(j).Item("AmountRupiah_TS"))
                        DQP_Dies = CInt(gridTSColumn.Rows(j).Item("DeprQty_TS"))
                        CostPCSDies = CDec(gridTSColumn.Rows(j).Item("CostPcs_TS"))
                    Else
                        Throw New Exception("Interest Tool Cannot Be Inserted Before You Insert Dies Tool First")
                    End If
                Next

                Dim AmountRPInterest As Decimal = AmountRPDies + ((AmountRPDies * 12) / 100)
                Dim AmountRPInterestS As String = AmountRPInterest.ToString


                Dim DQP_Interest As Integer = 24 * DQP_Dies
                Dim DQP_InterestS As String = DQP_Interest.ToString

                Dim CostPCSInterest As Decimal = AmountRPInterest / CDec(DQP_Interest)
                Dim CostPCSInterestS As String = CostPCSInterest.ToString


                Dim bool_AmountRPInterestS As Boolean
                Dim d_AmountRPInterestS As Double = 0
                Double.TryParse(AmountRPInterestS, bool_AmountRPInterestS)

                If bool_AmountRPInterestS Then
                    d_AmountRPInterestS = Double.Parse(AmountRPInterestS)
                    AmountRPInterestS = FormatNumber(AmountRPInterestS, 0)
                Else
                    AmountRPInterestS = ""
                End If

                Dim bool_DeprQtyTS As Boolean
                Dim d_DeprQtyTS As Double = 0
                Double.TryParse(DQP_InterestS, bool_DeprQtyTS)
                If bool_DeprQtyTS Then
                    d_DeprQtyTS = Double.Parse(DQP_InterestS)
                    DQP_InterestS = FormatNumber(DQP_InterestS, 0)
                Else
                    DQP_InterestS = ""
                End If

                Dim bool_CostPCSInterestS As Boolean
                Dim d_CostPCSInterestS As Double = 0
                Double.TryParse(CostPCSInterestS, bool_CostPCSInterestS)

                If bool_CostPCSInterestS Then
                    d_CostPCSInterestS = Double.Parse(CostPCSInterestS)
                    CostPCSInterestS = FormatNumber(CostPCSInterestS, 0)
                Else
                    CostPCSInterestS = ""
                End If

                Dim dataRowTS As DataRow
                dataRowTS = gridTSColumn.NewRow()
                dataRowTS("Tool_TS") = rbToolTS.SelectedValue
                dataRowTS("Location_TS") = txtLocationTS.Text
                dataRowTS("AmountRupiah_TS") = AmountRPInterestS
                dataRowTS("DeprQty_TS") = DQP_InterestS
                dataRowTS("CostPcs_TS") = CostPCSInterestS

                gridTSColumn.Rows.Add(dataRowTS)
                rbToolTS.ClearSelection()
                txtLocationTS.Text = ""
                txtAmountRupiahTS.Text = ""
                txtDeprQtyTS.Text = ""
                txtCostPcsTS.Text = ""

                If String.IsNullOrEmpty(gridTSColumn.Rows(0).Item(0).ToString) Then
                    gridTSColumn.Rows.RemoveAt(0)
                End If

                ViewState("Quotation_Detail.GridTS") = gridTSColumn
                gvTS.DataSource = gridTSColumn
                gvTS.DataBind()

                Dim sum As Decimal = 0
                If gridTSColumn.Rows.Count > 0 Then
                    For i As Integer = 0 To gridTSColumn.Rows.Count - 1
                        sum += gridTSColumn.Rows(i).Item(2)
                    Next
                End If
                txtTotalAmountSupplier.Text = sum
                txtTotalAmountSupplier.Text = FormatNumber(txtTotalAmountSupplier.Text)
                txtTotalAmountSupplier.Text = txtTotalAmountSupplier.Text.ToString.Substring(0, txtTotalAmountSupplier.Text.IndexOf("."))

            End If

        Catch ex As Exception
            MaintainScrollPositionOnPostBack = False
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvTS_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvTS.RowEditing
        Try
            MaintainScrollPositionOnPostBack = True
            gvTS.EditIndex = e.NewEditIndex

            Dim gridTSColumn As DataTable = New DataTable()
            gridTSColumn = ViewState("Quotation_Detail.GridTS")
            gvTS.DataSource = gridTSColumn
            gvTS.DataBind()
            Dim RefNo1 As Label = gvTS.Rows(gvTS.EditIndex).FindControl("txtToolTS")

            If gridTSColumn.Rows.Count >= 1 Then
                For i As Integer = 0 To gridTSColumn.Rows.Count - 1
                    If (gridTSColumn.Rows(i).Item("Tool_TS") = RefNo1.Text) Then
                        If (gridTSColumn.Rows(i).Item("Tool_TS")) = "Dies" Then

                            If gridTSColumn.Rows.Count = 1 Then
                                txtCostPcsTS.Enabled = False
                                txtAmountRupiahTS.Enabled = True
                                txtDeprQtyTS.Enabled = True

                                rbToolTS.SelectedValue = gridTSColumn.Rows(i).Item("Tool_TS")
                                txtLocationTS.Text = gridTSColumn.Rows(i).Item("Location_TS")
                                txtAmountRupiahTS.Text = gridTSColumn.Rows(i).Item("AmountRupiah_TS")
                                txtDeprQtyTS.Text = gridTSColumn.Rows(i).Item("DeprQty_TS")

                                gridTSColumn.Rows.Remove(gridTSColumn.Rows(i))
                            Else
                                'throw exception
                                strErrorMessage = "Dies Tool Cannot Be Edited Before You Delete Interest Tool First"
                                Throw New Exception(strErrorMessage)
                            End If
                        Else
                            txtCostPcsTS.Enabled = False
                            txtAmountRupiahTS.Enabled = False
                            txtDeprQtyTS.Enabled = False

                            rbToolTS.SelectedValue = gridTSColumn.Rows(i).Item("Tool_TS")
                            txtLocationTS.Text = gridTSColumn.Rows(i).Item("Location_TS")

                            gridTSColumn.Rows.Remove(gridTSColumn.Rows(i))
                        End If
                    End If
                Next
            End If

            gvTS.EditIndex = -1
            If gridTSColumn.Rows.Count = 0 Then
                Dim dataRowTS As DataRow
                dataRowTS = gridTSColumn.NewRow()
                dataRowTS("Tool_TS") = ""
                dataRowTS("Location_TS") = ""
                dataRowTS("AmountRupiah_TS") = ""
                dataRowTS("DeprQty_TS") = ""
                dataRowTS("CostPcs_TS") = ""

                gridTSColumn.Rows.Add(dataRowTS)
                ViewState("Quotation_Detail.GridTS") = gridTSColumn

                gvTS.DataSource = gridTSColumn
                gvTS.DataBind()
                gvTS.Rows(0).Cells(6).Visible = False
                gvTS.Rows(0).Cells(7).Visible = False
            Else
                ViewState("Quotation_Detail.GridTS") = gridTSColumn
                gvTS.DataSource = gridTSColumn
                gvTS.DataBind()
                gvTS.Rows(0).Cells(6).Visible = False
                gvTS.Rows(0).Cells(7).Visible = False
            End If

        Catch ex As Exception
            MaintainScrollPositionOnPostBack = False

            gvPurchasePart.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvTS_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvTS.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then
                MaintainScrollPositionOnPostBack = True

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvTS_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvTS.RowDeleting
        Try
            MaintainScrollPositionOnPostBack = True

            Dim gridTSColumn As DataTable = New DataTable()
            gridTSColumn = ViewState("Quotation_Detail.GridTS")
            Dim Pk As String = gridTSColumn.Rows(e.RowIndex).Item("Tool_TS")
            If Pk = "Dies" Then
                If gridTSColumn.Rows.Count > 1 Then
                    strErrorMessage = "Dies Tool Cannot Be Deleted Before You Delete Interest Tool First"
                    Throw New Exception(strErrorMessage)
                End If
            End If
            gridTSColumn.Rows.RemoveAt(e.RowIndex)

            'Dim cQuotation As New clsSales
            'Dim PkId As String = Session("QuotationEdit.Code")
            'cQuotation.Pk_TrSalesQuotationHeader = PkId
            'If cQuotation.QuatationDeleteGrid_TS(strErrorMessage) Then
            '    Dim cAuditTrail As New clsSales
            '    cAuditTrail.TypeQuotation = "Delete Grid Supplier Tooling"
            '    cAuditTrail.PICByQuotation = Session("UserPK")
            '    cAuditTrail.PICDateQuotation = Date.Now
            '    cAuditTrail.PageQuotation = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
            '    cAuditTrail.Description_SQH = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtSQCode.Text
            '    If Not cAuditTrail.CreateActionTrailQuotation(strErrorMessage) Then
            '        Throw New Exception(strErrorMessage)
            '    End If

            '    Response.Redirect("Quotation_Edit.aspx")
            'Else
            '    Throw New Exception(strErrorMessage)
            'End If
            If gridTSColumn.Rows.Count = 0 Then
                gridTSColumn.Rows.Add()
                ViewState("Quotation_Detail.GridTS") = gridTSColumn
                gvTS.DataSource = gridTSColumn
                gvTS.DataBind()
                gvTS.Rows(0).Cells(6).Visible = False
                gvTS.Rows(0).Cells(7).Visible = False
                txtTotalAmountSupplier.Text = ""
            Else
                ViewState("Quotation_Detail.GridTS") = gridTSColumn
                gvTS.DataSource = gridTSColumn
                gvTS.DataBind()
                txtTotalAmountSupplier.Text = ""
            End If
        Catch ex As Exception
            MaintainScrollPositionOnPostBack = False

            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
#End Region

#Region "add maxfos's tooling"
    Protected Sub rbToolTM_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbToolTM.SelectedIndexChanged
        MaintainScrollPositionOnPostBack = True

        If rbToolTM.SelectedValue = "Dies" Then
            txtCostPcsTM.Enabled = False
            txtAmountRupiahTM.Enabled = True
            txtDeprQtyTM.Enabled = True
        Else
            txtCostPcsTM.Enabled = False
            txtAmountRupiahTM.Enabled = False
            txtDeprQtyTM.Enabled = False

            txtCostPcsTM.Text = Nothing
            txtAmountRupiahTM.Text = Nothing
            txtDeprQtyTM.Text = Nothing
        End If
    End Sub

    Protected Sub btnAddToolingTM_Click(sender As Object, e As EventArgs) Handles btnAddToolingTM.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(rbToolTM.SelectedValue) Then
                strErrorMessage += "Tool Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
                MaintainScrollPositionOnPostBack = False
            Else
                MaintainScrollPositionOnPostBack = True
            End If

            If rbToolTM.SelectedValue = "Dies" Then
                If String.IsNullOrEmpty(txtAmountRupiahTM.Text) Then
                    strErrorMessage += "Amount (Rp) Must Be Filled In.<br />"
                End If
                If String.IsNullOrEmpty(txtDeprQtyTM.Text) Then
                    strErrorMessage += "Deprt Qty (pcs) Must Be Filled In.<br />"
                End If

                If Not String.IsNullOrEmpty(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                    MaintainScrollPositionOnPostBack = False
                Else
                    MaintainScrollPositionOnPostBack = True
                End If

                Dim gridTMColumn As DataTable = New DataTable()
                gridTMColumn = ViewState("Quotation_Detail.GridTM")

                For i As Integer = 0 To gridTMColumn.Rows.Count - 1
                    If rbToolTM.SelectedValue = gridTMColumn.Rows(i).Item("Tool_TM").ToString Then
                        Throw New Exception("Tool Already Selected.")
                    End If
                Next

                Dim bool_AmountRupiahTM As Boolean
                Dim d_AmountRupiahTM As Double = 0
                Double.TryParse(txtAmountRupiahTM.Text, bool_AmountRupiahTM)

                If bool_AmountRupiahTM Then
                    d_AmountRupiahTM = Double.Parse(txtAmountRupiahTM.Text)
                    txtAmountRupiahTM.Text = FormatNumber(txtAmountRupiahTM.Text, 0)
                Else
                    txtAmountRupiahTM.Text = ""
                End If

                Dim bool_CostPcsTM As Boolean
                Dim d_CostPcsTM As Double = 0
                Double.TryParse(txtCostPcsTM.Text, bool_CostPcsTM)

                If bool_CostPcsTM Then
                    d_CostPcsTM = Double.Parse(txtCostPcsTM.Text)
                    txtCostPcsTM.Text = FormatNumber(txtCostPcsTM.Text, 0)
                Else
                    txtCostPcsTM.Text = ""
                End If

                Dim bool_DeprQtyTM As Boolean
                Dim d_DeprQtyTM As Double = 0
                Double.TryParse(txtDeprQtyTM.Text, bool_DeprQtyTM)
                If bool_DeprQtyTM Then
                    d_DeprQtyTM = Double.Parse(txtDeprQtyTM.Text)
                    txtDeprQtyTM.Text = FormatNumber(txtDeprQtyTM.Text, 0)
                Else
                    txtDeprQtyTM.Text = ""
                End If

                txtCostPcsTM.Text = CDec(txtAmountRupiahTM.Text) / CDec(txtDeprQtyTM.Text)
                txtCostPcsTM.Text = FormatNumber(txtCostPcsTM.Text, 2)
                txtCostPcsTM.Text = txtCostPcsTM.Text.Replace(".00", "")

                Dim dataRowTM As DataRow
                dataRowTM = gridTMColumn.NewRow()
                dataRowTM("Tool_TM") = rbToolTM.SelectedValue
                dataRowTM("Location_TM") = txtLocationTM.Text
                dataRowTM("AmountRupiah_TM") = txtAmountRupiahTM.Text
                dataRowTM("DeprQty_TM") = txtDeprQtyTM.Text
                dataRowTM("CostPcs_TM") = txtCostPcsTM.Text

                gridTMColumn.Rows.Add(dataRowTM)
                rbToolTM.ClearSelection()
                txtLocationTM.Text = ""
                txtAmountRupiahTM.Text = ""
                txtDeprQtyTM.Text = ""
                txtCostPcsTM.Text = ""

                If String.IsNullOrEmpty(gridTMColumn.Rows(0).Item(0).ToString) Then
                    gridTMColumn.Rows.RemoveAt(0)
                End If

                ViewState("Quotation_Detail.GridTM") = gridTMColumn
                gvTM.DataSource = gridTMColumn
                gvTM.DataBind()

                Dim sum As Decimal = 0
                If gridTMColumn.Rows.Count > 0 Then
                    For i As Integer = 0 To gridTMColumn.Rows.Count - 1
                        sum += gridTMColumn.Rows(i).Item(2)
                    Next
                End If
                txtTotalAmountMaxfos.Text = sum
                txtTotalAmountMaxfos.Text = FormatNumber(txtTotalAmountMaxfos.Text)
                txtTotalAmountMaxfos.Text = txtTotalAmountMaxfos.Text.ToString.Substring(0, txtTotalAmountMaxfos.Text.IndexOf("."))
            Else

                Dim gridTMColumn As DataTable = New DataTable()
                gridTMColumn = ViewState("Quotation_Detail.GridTM")

                For i As Integer = 0 To gridTMColumn.Rows.Count - 1
                    If rbToolTM.SelectedValue = gridTMColumn.Rows(i).Item("Tool_TM").ToString Then
                        Throw New Exception("Tool Already Selected.")
                    End If
                Next

                Dim AmountRPDies As Decimal
                Dim DQP_Dies As Integer
                Dim CostPCSDies As Decimal

                For j As Integer = 0 To gridTMColumn.Rows.Count - 1
                    If gridTMColumn.Rows(j).Item("Tool_TM").ToString = "Dies" Then
                        AmountRPDies = CDec(gridTMColumn.Rows(j).Item("AmountRupiah_TM"))
                        DQP_Dies = CInt(gridTMColumn.Rows(j).Item("DeprQty_TM"))
                        CostPCSDies = CDec(gridTMColumn.Rows(j).Item("CostPcs_TM"))
                    Else
                        Throw New Exception("Interest Tool Cannot Be Inserted Before You Insert Dies Tool First")
                    End If
                Next

                Dim AmountRPInterest As Decimal = AmountRPDies + ((AmountRPDies * 12) / 100)
                Dim AmountRPInteresTM As String = AmountRPInterest.ToString


                Dim DQP_Interest As Integer = 24 * DQP_Dies
                Dim DQP_InteresTM As String = DQP_Interest.ToString

                Dim CostPCSInterest As Decimal = AmountRPInterest / CDec(DQP_Interest)
                Dim CostPCSInteresTM As String = CostPCSInterest.ToString


                Dim bool_AmountRPInteresTM As Boolean
                Dim d_AmountRPInteresTM As Double = 0
                Double.TryParse(AmountRPInteresTM, bool_AmountRPInteresTM)

                If bool_AmountRPInteresTM Then
                    d_AmountRPInteresTM = Double.Parse(AmountRPInteresTM)
                    AmountRPInteresTM = FormatNumber(AmountRPInteresTM, 0)
                Else
                    AmountRPInteresTM = ""
                End If

                Dim bool_CostPCSInteresTM As Boolean
                Dim d_CostPCSInteresTM As Double = 0
                Double.TryParse(CostPCSInteresTM, bool_CostPCSInteresTM)

                If bool_CostPCSInteresTM Then
                    d_CostPCSInteresTM = Double.Parse(CostPCSInteresTM)
                    CostPCSInteresTM = FormatNumber(CostPCSInteresTM, 0)
                Else
                    CostPCSInteresTM = ""
                End If

                Dim bool_DeprQtyTM As Boolean
                Dim d_DeprQtyTM As Double = 0
                Double.TryParse(DQP_InteresTM, bool_DeprQtyTM)
                If bool_DeprQtyTM Then
                    d_DeprQtyTM = Double.Parse(DQP_InteresTM)
                    DQP_InteresTM = FormatNumber(DQP_InteresTM, 0)
                Else
                    DQP_InteresTM = ""
                End If

                Dim dataRowTM As DataRow
                dataRowTM = gridTMColumn.NewRow()
                dataRowTM("Tool_TM") = rbToolTM.SelectedValue
                dataRowTM("Location_TM") = txtLocationTM.Text
                dataRowTM("AmountRupiah_TM") = AmountRPInteresTM
                dataRowTM("DeprQty_TM") = DQP_InteresTM
                dataRowTM("CostPcs_TM") = CostPCSInteresTM

                gridTMColumn.Rows.Add(dataRowTM)
                rbToolTM.ClearSelection()
                txtLocationTM.Text = ""
                txtAmountRupiahTM.Text = ""
                txtDeprQtyTM.Text = ""
                txtCostPcsTM.Text = ""

                If String.IsNullOrEmpty(gridTMColumn.Rows(0).Item(0).ToString) Then
                    gridTMColumn.Rows.RemoveAt(0)
                End If

                ViewState("Quotation_Detail.GridTM") = gridTMColumn
                gvTM.DataSource = gridTMColumn
                gvTM.DataBind()

                Dim sum As Decimal = 0
                If gridTMColumn.Rows.Count > 0 Then
                    For i As Integer = 0 To gridTMColumn.Rows.Count - 1
                        sum += gridTMColumn.Rows(i).Item(2)
                    Next
                End If
                txtTotalAmountMaxfos.Text = sum
                txtTotalAmountMaxfos.Text = FormatNumber(txtTotalAmountMaxfos.Text)
                txtTotalAmountMaxfos.Text = txtTotalAmountMaxfos.Text.ToString.Substring(0, txtTotalAmountMaxfos.Text.IndexOf("."))
            End If

        Catch ex As Exception
            MaintainScrollPositionOnPostBack = False
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvTM_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvTM.RowEditing
        Try
            MaintainScrollPositionOnPostBack = True
            gvTM.EditIndex = e.NewEditIndex

            Dim gridTMColumn As DataTable = New DataTable()
            gridTMColumn = ViewState("Quotation_Detail.GridTM")
            gvTM.DataSource = gridTMColumn
            gvTM.DataBind()
            Dim RefNo1 As Label = gvTM.Rows(gvTM.EditIndex).FindControl("txtToolTM")

            If gridTMColumn.Rows.Count >= 1 Then
                For i As Integer = 0 To gridTMColumn.Rows.Count - 1
                    If (gridTMColumn.Rows(i).Item("Tool_TM") = RefNo1.Text) Then
                        If (gridTMColumn.Rows(i).Item("Tool_TM")) = "Dies" Then

                            If gridTMColumn.Rows.Count = 1 Then
                                txtCostPcsTM.Enabled = False
                                txtAmountRupiahTM.Enabled = True
                                txtDeprQtyTM.Enabled = True

                                rbToolTM.SelectedValue = gridTMColumn.Rows(i).Item("Tool_TM")
                                txtLocationTM.Text = gridTMColumn.Rows(i).Item("Location_TM")
                                txtAmountRupiahTM.Text = gridTMColumn.Rows(i).Item("AmountRupiah_TM")
                                txtDeprQtyTM.Text = gridTMColumn.Rows(i).Item("DeprQty_TM")

                                gridTMColumn.Rows.Remove(gridTMColumn.Rows(i))
                            Else
                                'throw exception
                                strErrorMessage = "Dies Tool Cannot Be Edited Before You Delete Interest Tool First"
                                Throw New Exception(strErrorMessage)
                            End If
                        Else
                            txtCostPcsTM.Enabled = False
                            txtAmountRupiahTM.Enabled = False
                            txtDeprQtyTM.Enabled = False

                            rbToolTM.SelectedValue = gridTMColumn.Rows(i).Item("Tool_TM")
                            txtLocationTM.Text = gridTMColumn.Rows(i).Item("Location_TM")

                            gridTMColumn.Rows.Remove(gridTMColumn.Rows(i))
                        End If
                    End If
                Next
            End If

            gvTM.EditIndex = -1
            If gridTMColumn.Rows.Count = 0 Then
                Dim dataRowTM As DataRow
                dataRowTM = gridTMColumn.NewRow()
                dataRowTM("Tool_TM") = ""
                dataRowTM("Location_TM") = ""
                dataRowTM("AmountRupiah_TM") = ""
                dataRowTM("DeprQty_TM") = ""
                dataRowTM("CostPcs_TM") = ""

                gridTMColumn.Rows.Add(dataRowTM)
                ViewState("Quotation_Detail.GridTM") = gridTMColumn

                gvTM.DataSource = gridTMColumn
                gvTM.DataBind()
                gvTM.Rows(0).Cells(6).Visible = False
                gvTM.Rows(0).Cells(7).Visible = False
            Else
                ViewState("Quotation_Detail.GridTM") = gridTMColumn
                gvTM.DataSource = gridTMColumn
                gvTM.DataBind()
                gvTM.Rows(0).Cells(6).Visible = False
                gvTM.Rows(0).Cells(7).Visible = False
            End If

        Catch ex As Exception
            MaintainScrollPositionOnPostBack = False

            gvPurchasePart.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvTM_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvTM.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then
                MaintainScrollPositionOnPostBack = True

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvTM_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvTM.RowDeleting
        Try
            MaintainScrollPositionOnPostBack = True

            Dim gridTMColumn As DataTable = New DataTable()
            gridTMColumn = ViewState("Quotation_Detail.GridTM")
            Dim Pk As String = gridTMColumn.Rows(e.RowIndex).Item("Tool_TM")
            If Pk = "Dies" Then
                If gridTMColumn.Rows.Count > 1 Then
                    strErrorMessage = "Dies Tool Cannot Be Deleted Before You Delete Interest Tool First"
                    Throw New Exception(strErrorMessage)
                End If
            End If
            gridTMColumn.Rows.RemoveAt(e.RowIndex)

            If gridTMColumn.Rows.Count = 0 Then
                gridTMColumn.Rows.Add()
                ViewState("Quotation_Detail.GridTM") = gridTMColumn
                gvTM.DataSource = gridTMColumn
                gvTM.DataBind()
                gvTM.Rows(0).Cells(6).Visible = False
                gvTM.Rows(0).Cells(7).Visible = False
                txtTotalAmountMaxfos.Text = ""
            Else
                ViewState("Quotation_Detail.GridTM") = gridTMColumn
                gvTM.DataSource = gridTMColumn
                gvTM.DataBind()
                txtTotalAmountMaxfos.Text = ""
            End If
        Catch ex As Exception
            MaintainScrollPositionOnPostBack = False

            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
#End Region

    Protected Sub bntCountSummary_Click(sender As Object, e As EventArgs) Handles bntCountSummary.Click
        'Total Material Cost
        Dim gridMaterialColumn As DataTable = New DataTable()
        gridMaterialColumn = ViewState("Quotation_Detail.GridMaterial")
        Dim SmrMaterialCost As Decimal = 0
        For i As Integer = 0 To gridMaterialColumn.Rows.Count - 1
            SmrMaterialCost = SmrMaterialCost + CDec(IIf(gridMaterialColumn.Rows(i).Item("AmountRupiahMaterial") = "", "0", gridMaterialColumn.Rows(i).Item("AmountRupiahMaterial")))

        Next
        txtSmrMaterialCost.Text = FormatNumber(SmrMaterialCost)
        txtSmrMaterialCost.Text = txtSmrMaterialCost.Text.ToString.Substring(0, txtSmrMaterialCost.Text.IndexOf("."))

        'Total Purchase Part Cost
        Dim gridPurchasePartColumn As DataTable = New DataTable()
        gridPurchasePartColumn = ViewState("Quotation_Detail.GridPurchasePart")
        Dim SmrPurchasePartCost As Decimal = 0
        For i As Integer = 0 To gridPurchasePartColumn.Rows.Count - 1
            SmrPurchasePartCost = SmrPurchasePartCost + CDec(IIf(gridPurchasePartColumn.Rows(i).Item("AmountPurchasePart") = "", "0", gridPurchasePartColumn.Rows(i).Item("AmountPurchasePart")))

        Next
        txtSmrPurchasePartCost.Text = FormatNumber(SmrPurchasePartCost)
        txtSmrPurchasePartCost.Text = txtSmrPurchasePartCost.Text.ToString.Substring(0, txtSmrPurchasePartCost.Text.IndexOf("."))

        'Total Manufacturing Cost
        Dim gridManufacturingColumn As DataTable = New DataTable()
        gridManufacturingColumn = ViewState("Quotation_Detail.GridManufacturing")

        Dim SmrManufacturingCost As Decimal = 0
        For i As Integer = 0 To gridManufacturingColumn.Rows.Count - 1
            SmrManufacturingCost = SmrManufacturingCost + CDec(IIf(gridManufacturingColumn.Rows(i).Item("AmountRupiahManufacturing") = "", "0", gridManufacturingColumn.Rows(i).Item("AmountRupiahManufacturing")))
        Next
        txtSmrManufacturingCost.Text = FormatNumber(SmrManufacturingCost)
        txtSmrManufacturingCost.Text = txtSmrManufacturingCost.Text.ToString.Substring(0, txtSmrManufacturingCost.Text.IndexOf("."))


        'Sub Total
        Dim SmrSubTotal As Decimal = CDec(txtSmrMaterialCost.Text) + CDec(txtSmrPurchasePartCost.Text) + CDec(txtSmrManufacturingCost.Text)
        txtSmrSubTotal.Text = FormatNumber(SmrSubTotal)
        txtSmrSubTotal.Text = txtSmrSubTotal.Text.ToString.Substring(0, txtSmrSubTotal.Text.IndexOf("."))


        'Admin Charge
        Dim SmrAdminCharge As Decimal = (SmrSubTotal * CDec(txtSmrAdminChargePercent.Text) / 100)
        txtSmrAdminCharge.Text = FormatNumber(SmrAdminCharge)
        txtSmrAdminCharge.Text = txtSmrAdminCharge.Text.ToString.Substring(0, txtSmrAdminCharge.Text.IndexOf("."))


        'Profit
        Dim SmrProfit As Decimal = CDec((SmrSubTotal * CDec(txtSmrProfitPercent.Text)) / 100)
        txtSmrProfit.Text = FormatNumber(SmrProfit)
        txtSmrProfit.Text = txtSmrProfit.Text.ToString.Substring(0, txtSmrProfit.Text.IndexOf("."))

        'Total Price Before Tax
        Dim SmrTotalPriceBeforeTax As Decimal = SmrSubTotal + CDec(txtSmrPackingCharge.Text) + SmrAdminCharge + SmrProfit + CDec(txtSmrVtoVCost.Text) + CDec(txtSmrVtoVAdminValue.Text) + CDec(txtSmrSupplierTooling.Text) + CDec(txtSmrTransportationCharge.Text)
        txtSmrTotalPriceBeforeTax.Text = FormatNumber(SmrTotalPriceBeforeTax)
        txtSmrTotalPriceBeforeTax.Text = txtSmrTotalPriceBeforeTax.Text.ToString.Substring(0, txtSmrTotalPriceBeforeTax.Text.IndexOf("."))

        'Total Tooling Depreciation
        Dim gridTSColumn As DataTable = New DataTable()
        gridTSColumn = ViewState("Quotation_Detail.GridTS")

        Dim SmrToolingDepreciation As Decimal = 0
        For i As Integer = 0 To gridTSColumn.Rows.Count - 1
            If IsDBNull(gridTSColumn.Rows(i).Item("CostPcs_TS")) Then
                SmrToolingDepreciation = 0
            Else
                SmrToolingDepreciation = SmrToolingDepreciation + CDec(IIf(gridTSColumn.Rows(i).Item("CostPcs_TS") = "", "0", gridTSColumn.Rows(i).Item("CostPcs_TS")))
            End If
        Next
        txtSmrToolingDepreciation.Text = FormatNumber(SmrToolingDepreciation)
        txtSmrToolingDepreciation.Text = txtSmrToolingDepreciation.Text.ToString.Substring(0, txtSmrToolingDepreciation.Text.IndexOf("."))

        'Cost Planning Price
        txtSmrCostPlanningPrice.Text = FormatNumber(CDec(txtSmrTotalPriceBeforeTax.Text) + CDec(txtSmrStateTax.Text) + CDec(txtSmrToolingDepreciation.Text))
        txtSmrCostPlanningPrice.Text = txtSmrCostPlanningPrice.Text.ToString.Substring(0, txtSmrCostPlanningPrice.Text.IndexOf("."))

        'Rounded
        txtSmrRounded.Text = txtSmrCostPlanningPrice.Text


    End Sub

    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtCustomerCode.Text) Then
                strErrorMessage += "Customer Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtItemCode.Text) Then
                strErrorMessage += "Item Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtDelLead.Text) Then
                strErrorMessage += "Delivery Lead Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCavity.Text) Then
                strErrorMessage += "Cavity Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtContact.Text) Then
                strErrorMessage += "Contact Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtDelivery.Text) Then
                strErrorMessage += "Delivery Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtValidStart.Text) Then
                strErrorMessage += "Valid Start Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtValidEnd.Text) Then
                strErrorMessage += "Valid End Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If


            Dim cCounter As New ClsCounter
            Dim strCode As String

            cCounter.ModuleCounter = "Sales Quotation"
            cCounter.FkPlant = "0"

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim cQuotation As New clsSales
            Dim PkId As String = Session("QuotationEdit.Code")
            cQuotation.Pk_TrSalesQuotationHeader = PkId
            cQuotation.SalesQuotationCode = txtSQCode.Text
            cQuotation.SalesQuotationDate = Date.Now
            cQuotation.Fk_MsCustomer = hfCustomer.Value
            cQuotation.Fk_MsItemParent = hfItem.Value
            cQuotation.ProjectCode = txtProjectCode.Text
            cQuotation.ProjectName = txtProjectName.Text
            cQuotation.Cavity = txtCavity.Text
            cQuotation.PrintFormat = ddlPrint.SelectedValue
            cQuotation.DeliveryLead = txtDelLead.Text
            cQuotation.DeliveryLeadTime = ddlDelLeadTime.SelectedValue
            cQuotation.Fk_MsCustomerContact = hfCustContact.Value
            cQuotation.Fk_MsTemplateQuotation = 0
            cQuotation.Fk_MsCustomerDelivery = hfCustDelivery.Value
            cQuotation.ValidFrom = txtValidStart.Text
            cQuotation.ValidTo = txtValidEnd.Text
            cQuotation.Description_SQH = txtDescriptionHeader.Text
            cQuotation.QtyPerUnit = txtQtyPerUnit.Text
            cQuotation.ProjProdUnitPerMonth = txtQtyUnitPerMonth.Text
            cQuotation.QtyPerMonth = txtQtyPiecePerMonth.Text
            cQuotation.MaterialLost = CDec(txtMaterialLost.Text)
            cQuotation.TotalMaterialCost = CDec(txtSmrMaterialCost.Text)
            cQuotation.TotalPurchasePartCost = CDec(txtSmrPurchasePartCost.Text)
            cQuotation.TotalManufacturingCost = CDec(txtSmrManufacturingCost.Text)
            cQuotation.TotalSubTotal = CDec(txtSmrSubTotal.Text)
            cQuotation.TotalPackingCharge = CDec(txtSmrPackingCharge.Text)
            cQuotation.TotalOtherSpoilage = CDec(txtSmrOtherSpoilage.Text)
            cQuotation.TotalAdminChargePercent = CDec(txtSmrAdminChargePercent.Text)
            cQuotation.TotalAdminChargeValue = CDec(txtSmrAdminCharge.Text)
            cQuotation.TotalProfitPercent = CDec(txtSmrProfitPercent.Text)
            cQuotation.TotalProfitValue = CDec(txtSmrProfit.Text)
            cQuotation.TotalProfitValue = CDec(txtSmrProfit.Text)
            cQuotation.TotalVtoVCost = CDec(txtSmrVtoVCost.Text)
            cQuotation.TotalVtoVAdminInput = CDec(txtSmrVtoVAdminInput.Text)
            cQuotation.TotalVtoVAdminPercent = CDec(txtSmrVtoVAdminPercent.Text)
            cQuotation.TotalVtoVAdminValue = CDec(txtSmrVtoVAdminValue.Text)
            cQuotation.TotalSuppliersTooling = CDec(txtSmrSupplierTooling.Text)
            cQuotation.TotalTransportationCharge = CDec(txtSmrTransportationCharge.Text)
            cQuotation.TotalPriceBeforeTax = CDec(txtSmrTotalPriceBeforeTax.Text)
            cQuotation.TotalStateTax = CDec(txtSmrStateTax.Text)
            cQuotation.TotalToolingDepreciation = CDec(txtSmrToolingDepreciation.Text)
            cQuotation.TotalPlanningCost = CDec(txtSmrCostPlanningPrice.Text)
            cQuotation.TotalRounded = CDec(txtSmrRounded.Text)
            cQuotation.LeadTimeProduction = txtLeadTimeProduction.Text

            cQuotation.Fk_CreatorUser = Session("UserPK")
            cQuotation.CreatorPosition = Session("PkPosition")
            cQuotation.CreatorDate = Date.Now

            cQuotation.gridCurrencyColumn = ViewState("Quotation_Edit.GridCurrency")
            cQuotation.gridMaterialColumn = ViewState("Quotation_Detail.GridMaterial")
            cQuotation.gridPurchasePartColumn = ViewState("Quotation_Detail.GridPurchasePart")
            cQuotation.gridManufacturingColumn = ViewState("Quotation_Detail.GridManufacturing")
            cQuotation.gridTSColumn = ViewState("Quotation_Detail.GridTS")
            cQuotation.gridTMColumn = ViewState("Quotation_Detail.GridTM")



            If cQuotation.EditQuotation(strErrorMessage) Then
                Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim con2 As New SqlConnection(constr2)
                Dim cmd2 As New SqlCommand
                con2.Open()
                cmd2.CommandType = CommandType.Text
                cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Sales Quotation' and Fk_Plant = 0 "
                cmd2.Connection = con2
                cmd2.ExecuteNonQuery()
                con2.Close()
                Response.Redirect("Quotation_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If


        Catch ex As Exception
            MaintainScrollPositionOnPostBack = False

            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Response.Redirect("Quotation_View.aspx")
    End Sub
End Class