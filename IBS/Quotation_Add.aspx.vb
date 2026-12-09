Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Public Class Quotation_Add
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

                            'btnBrowseCust.Attributes.Add(
                            '    "onclick", "javascript:return OpenPopupCustomer('" & hfCustomer.ClientID & "','" & txtCustomerCode.ClientID & "','" & txtCustomerName.ClientID & "','" & txtDelivery.ClientID & "','" & hfCustDelivery.ClientID & "')")
                            btnBrowseCust.Attributes.Add(
                                "onclick", "javascript:return OpenPopupCustomer('" & hfCustomer.ClientID & "','" & txtCustomerCode.ClientID & "','" & txtCustomerName.ClientID & "')")
                            txtCustomerCode.Attributes.Add("readonly", "readonly")
                            txtCustomerName.Attributes.Add("readonly", "readonly")
                            'txtDelivery.Attributes.Add("readonly", "readonly")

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

                            btnBrowseTemp.Attributes.Add("onclick", "javascript:return OpenPopupTemplateQuotation('" & hfTemplate.ClientID & "','" & txtTemplate.ClientID & "')")
                            txtTemplate.Attributes.Add("readonly", "readonly")

                            'GridView Currency
                            Dim gridCurrencyColumn As DataTable = New DataTable()
                            gridCurrencyColumn.Columns.Add("Curreny_Name")
                            gridCurrencyColumn.Columns.Add("Curreny_Code")
                            gridCurrencyColumn.Columns.Add("ValueOfRupiah")

                            Dim dataRowCurrency As DataRow
                            dataRowCurrency = gridCurrencyColumn.NewRow()
                            dataRowCurrency("Curreny_Name") = ""
                            dataRowCurrency("Curreny_Code") = ""
                            dataRowCurrency("ValueOfRupiah") = ""
                            gridCurrencyColumn.Rows.Add(dataRowCurrency)
                            ViewState("GridCurrency") = gridCurrencyColumn
                            gvCurrency.DataSource = gridCurrencyColumn
                            gvCurrency.DataBind()
                            'GridView Currency END

                            'GridView Material
                            Dim gridMaterialColumn As DataTable = New DataTable()
                            gridMaterialColumn.Columns.Add("Fk_Material")
                            gridMaterialColumn.Columns.Add("Material_Code")
                            gridMaterialColumn.Columns.Add("Material_Name")
                            gridMaterialColumn.Columns.Add("ConsumptionMaterial")
                            gridMaterialColumn.Columns.Add("CurrencyCodeMaterial")
                            gridMaterialColumn.Columns.Add("ValueOfRupiahCurrencyMaterial")
                            gridMaterialColumn.Columns.Add("UnitCostMaterial")
                            gridMaterialColumn.Columns.Add("AmountMaterial")
                            gridMaterialColumn.Columns.Add("LocalOrImport")
                            gridMaterialColumn.Columns.Add("CountryMaterial")
                            gridMaterialColumn.Columns.Add("AmountRupiahMaterial")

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
                            ViewState("GridMaterial") = gridMaterialColumn
                            gvMaterial.DataSource = gridMaterialColumn
                            gvMaterial.DataBind()
                            'GridView Material END

                            'GridView Purchase Part
                            Dim gridPurchasePartColumn As DataTable = New DataTable()
                            gridPurchasePartColumn.Columns.Add("Fk_PurchasePart")
                            gridPurchasePartColumn.Columns.Add("PurchasePartCode")
                            gridPurchasePartColumn.Columns.Add("PurchasePartName")
                            gridPurchasePartColumn.Columns.Add("QuantityPurchasePart")
                            gridPurchasePartColumn.Columns.Add("CurrencyPurchasePart")
                            gridPurchasePartColumn.Columns.Add("ValueOfRupiahCurrencyPurchasePart")
                            gridPurchasePartColumn.Columns.Add("UnitCostPurchasePart")
                            gridPurchasePartColumn.Columns.Add("AmountPurchasePart")
                            'gridPurchasePartColumn.Columns.Add("AmountRupiahPurchasePart")
                            gridPurchasePartColumn.Columns.Add("CountryPurchasePart")
                            gridPurchasePartColumn.Columns.Add("VSN")
                            gridPurchasePartColumn.Columns.Add("SupplierName")

                            Dim dataRowPurchasePart As DataRow
                            dataRowPurchasePart = gridPurchasePartColumn.NewRow()
                            dataRowPurchasePart("Fk_PurchasePart") = ""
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
                            ViewState("GridPurchasePart") = gridPurchasePartColumn
                            gvPurchasePart.DataSource = gridPurchasePartColumn
                            gvPurchasePart.DataBind()
                            'GridView Purchase Part

                            'GridView Manufacturing
                            Dim gridManufacturingColumn As DataTable = New DataTable()
                            gridManufacturingColumn.Columns.Add("ProcessName")
                            gridManufacturingColumn.Columns.Add("Fk_Machine")
                            gridManufacturingColumn.Columns.Add("MachineCode")
                            gridManufacturingColumn.Columns.Add("MachineName")
                            gridManufacturingColumn.Columns.Add("LTProcess")
                            gridManufacturingColumn.Columns.Add("UnitHour")
                            gridManufacturingColumn.Columns.Add("UnitCostManufacturing")
                            gridManufacturingColumn.Columns.Add("AmountRupiahManufacturing")
                            gridManufacturingColumn.Columns.Add("RemarkManufacturing")

                            Dim dataRowManufacturing As DataRow
                            dataRowManufacturing = gridManufacturingColumn.NewRow()
                            dataRowManufacturing("ProcessName") = ""
                            dataRowManufacturing("Fk_Machine") = ""
                            dataRowManufacturing("MachineCode") = ""
                            dataRowManufacturing("MachineName") = ""
                            dataRowManufacturing("LTProcess") = ""
                            dataRowManufacturing("UnitHour") = ""
                            dataRowManufacturing("UnitCostManufacturing") = ""
                            dataRowManufacturing("AmountRupiahManufacturing") = ""
                            dataRowManufacturing("RemarkManufacturing") = ""

                            gridManufacturingColumn.Rows.Add(dataRowManufacturing)
                            ViewState("GridManufacturing") = gridManufacturingColumn
                            gvManufacturing.DataSource = gridManufacturingColumn
                            gvManufacturing.DataBind()
                            'GridView Manufacturing END

                            'GridView TS
                            Dim gridTSColumn As DataTable = New DataTable()
                            gridTSColumn.Columns.Add("Tool_TS")
                            gridTSColumn.Columns.Add("Location_TS")
                            gridTSColumn.Columns.Add("AmountRupiah_TS")
                            gridTSColumn.Columns.Add("DeprQty_TS")
                            gridTSColumn.Columns.Add("CostPcs_TS")

                            Dim dataRowTS As DataRow
                            dataRowTS = gridTSColumn.NewRow()
                            dataRowTS("Tool_TS") = ""
                            dataRowTS("Location_TS") = ""
                            dataRowTS("AmountRupiah_TS") = ""
                            dataRowTS("DeprQty_TS") = ""
                            dataRowTS("CostPcs_TS") = ""

                            gridTSColumn.Rows.Add(dataRowTS)
                            ViewState("GridTS") = gridTSColumn
                            gvTS.DataSource = gridTSColumn
                            gvTS.DataBind()
                            'GridView TS END

                            'GridView TM
                            Dim gridTMColumn As DataTable = New DataTable()
                            gridTMColumn.Columns.Add("Tool_TM")
                            gridTMColumn.Columns.Add("Location_TM")
                            gridTMColumn.Columns.Add("AmountRupiah_TM")
                            gridTMColumn.Columns.Add("DeprQty_TM")
                            gridTMColumn.Columns.Add("CostPcs_TM")

                            Dim dataRowTM As DataRow
                            dataRowTM = gridTMColumn.NewRow()
                            dataRowTM("Tool_TM") = ""
                            dataRowTM("Location_TM") = ""
                            dataRowTM("AmountRupiah_TM") = ""
                            dataRowTM("DeprQty_TM") = ""
                            dataRowTM("CostPcs_TM") = ""

                            gridTMColumn.Rows.Add(dataRowTM)
                            ViewState("GridTM") = gridTMColumn
                            gvTM.DataSource = gridTMColumn
                            gvTM.DataBind()
                            'GridView TM END

                            'set default 
                            txtConsumptionMaterial.Text = "0.0000"
                            txtUnitCostMaterial.Text = "0.00"

                            txtQtyPurchasePart.Text = "0"
                            txtUnitCostPurchasePart.Text = "0"

                            txtLTProcess.Text = "0"
                            txtUnitHour.Text = "0"

                            txtSmrMaterialCost.Text = "0"
                            txtSmrPurchasePartCost.Text = "0"
                            txtSmrManufacturingCost.Text = "0"
                            txtSmrSubTotal.Text = "0"
                            txtSmrPackingCharge.Text = "0"
                            txtSmrOtherSpoilage.Text = "0"
                            txtSmrAdminChargePercent.Text = "0.0"
                            txtSmrAdminCharge.Text = "0"
                            txtSmrProfitPercent.Text = "0.0"
                            txtSmrProfit.Text = "0"
                            txtSmrVtoVCost.Text = "0"
                            txtSmrVtoVAdminInput.Text = "0"
                            txtSmrVtoVAdminPercent.Text = "0"
                            txtSmrVtoVAdminValue.Text = "0"
                            txtSmrSupplierTooling.Text = "0"
                            txtSmrTransportationCharge.Text = "0"
                            txtSmrTotalPriceBeforeTax.Text = "0"
                            txtSmrStateTax.Text = "0"
                            txtSmrSupplierTooling.Text = "0"
                            txtSmrCostPlanningPrice.Text = "0"
                            txtSmrRounded.Text = "0"
                            txtSmrToolingDepreciation.Text = "0"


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

        'hfCustContact.Value = ""
        txtContact.Text = ""
    End Sub

    Protected Sub txtItemCode_TextChanged(sender As Object, e As EventArgs) Handles txtItemCode.TextChanged
        Dim cItem As New ClsNPD
        cItem.Pk_MsItemParent = hfItem.Value
        If cItem.RetrieveItembypkQuotation(strErrorMessage) Then
            txtItemName.Text = cItem.ItemParentName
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
            gridCurrencyColumn = ViewState("GridCurrency")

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
            ViewState("GridCurrency") = gridCurrencyColumn
            gvCurrency.DataSource = gridCurrencyColumn
            gvCurrency.DataBind()
            'GridView Currency END

            Session("CurrencyList") = ViewState("GridCurrency")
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
            gridCurrencyColumn = ViewState("GridCurrency")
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
                ViewState("GridCurrency") = gridCurrencyColumn

                gvCurrency.DataSource = gridCurrencyColumn
                gvCurrency.DataBind()
                gvCurrency.Rows(0).Cells(4).Visible = False
                gvCurrency.Rows(0).Cells(5).Visible = False
            Else
                ViewState("GridCurrency") = gridCurrencyColumn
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
            gridCurrencyColumn = ViewState("GridCurrency")
            Dim Refno1 As String = gridCurrencyColumn.Rows(e.RowIndex).Item("Curreny_Name")
            gridCurrencyColumn.Rows.RemoveAt(e.RowIndex)

            If gridCurrencyColumn.Rows.Count = 0 Then
                gridCurrencyColumn.Rows.Add()
                ViewState("GridCurrency") = gridCurrencyColumn
                gvCurrency.DataSource = gridCurrencyColumn
                gvCurrency.DataBind()
                gvCurrency.Rows(0).Cells(4).Visible = False
                gvCurrency.Rows(0).Cells(5).Visible = False
            Else
                ViewState("GridCurrency") = gridCurrencyColumn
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

            Dim MaterialLost As Decimal = CDec(IIf(txtMaterialLost.Text = "", "0", txtMaterialLost))
            Dim Consumpt As Decimal = CDec(IIf(txtConsumptionMaterial.Text = "", "0", txtConsumptionMaterial.Text))
            'Dim CurrencyValue As Decimal = CDec(hfValueOfRupiahCurrencyMaterial.Value)
            'Dim CurrencyValue As Decimal = Convert.ToDecimal(txtValueOfRupiah.Text)

            Dim gridCurrencyColumn As DataTable = New DataTable()
            gridCurrencyColumn = ViewState("GridCurrency")
            Dim CurrencyValue As Decimal = gridCurrencyColumn.Rows(0).Item("ValueOfRupiah")


            Dim UnitCost As Decimal = CDec(txtUnitCostMaterial.Text)
            Dim AmountMaterial As Decimal = CDec((Consumpt + (Consumpt * MaterialLost / 100)) * UnitCost)
            Dim AmountMaterials As String = AmountMaterial.ToString
            AmountMaterials = AmountMaterials.Remove(AmountMaterials.Length - 2)
            Dim AmountRupiahMaterial As Decimal = CDec(AmountMaterials * CurrencyValue)

            Dim AmountRupiahMaterialS As String = AmountRupiahMaterial.ToString
            'AmountRupiahMaterialS = AmountRupiahMaterialS.Substring(0, AmountRupiahMaterialS.IndexOf("."))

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
            gridMaterialColumn = ViewState("GridMaterial")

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

            ViewState("GridMaterial") = gridMaterialColumn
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
            gridMaterialColumn = ViewState("GridMaterial")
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
                ViewState("GridMaterial") = gridMaterialColumn

                gvMaterial.DataSource = gridMaterialColumn
                gvMaterial.DataBind()
                gvMaterial.Rows(0).Cells(10).Visible = False
                gvMaterial.Rows(0).Cells(11).Visible = False
            Else
                ViewState("GridMaterial") = gridMaterialColumn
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
            gridMaterialColumn = ViewState("GridMaterial")
            Dim FkPurchaseRequest As String = gridMaterialColumn.Rows(e.RowIndex).Item("Fk_Material")
            gridMaterialColumn.Rows.RemoveAt(e.RowIndex)

            If gridMaterialColumn.Rows.Count = 0 Then
                gridMaterialColumn.Rows.Add()
                ViewState("GridMaterial") = gridMaterialColumn
                gvMaterial.DataSource = gridMaterialColumn
                gvMaterial.DataBind()
                gvMaterial.Rows(0).Cells(10).Visible = False
                gvMaterial.Rows(0).Cells(11).Visible = False
            Else
                ViewState("GridMaterial") = gridMaterialColumn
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
            'Dim AmountPurchasePart As Decimal = QuantityPurchasePart * UnitCostPurchasePart * CType(hfValueOfRupiahCurrencyPurchasePart.Value, Decimal)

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
            gridPurchasePartColumn = ViewState("GridPurchasePart")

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


            If String.IsNullOrEmpty(gridPurchasePartColumn.Rows(0).Item(0).ToString) Then
                gridPurchasePartColumn.Rows.RemoveAt(0)
            End If

            ViewState("GridPurchasePart") = gridPurchasePartColumn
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
            gridPurchasePartColumn = ViewState("GridPurchasePart")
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
                        txtCountryPurchasePart.Text = gridPurchasePartColumn.Rows(i).Item("CountryPurchasePart")
                        txtVSN.Text = gridPurchasePartColumn.Rows(i).Item("VSN")
                        txtSupplierName.Text = gridPurchasePartColumn.Rows(i).Item("SupplierName")

                        gridPurchasePartColumn.Rows.Remove(gridPurchasePartColumn.Rows(i))
                    End If
                Next
            End If

            gvMaterial.EditIndex = -1
            If gridPurchasePartColumn.Rows.Count = 0 Then
                Dim dataRowPurchasePart As DataRow
                dataRowPurchasePart = gridPurchasePartColumn.NewRow()
                dataRowPurchasePart("Fk_PurchasePart") = ""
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
                ViewState("GridPurchasePart") = gridPurchasePartColumn

                gvPurchasePart.DataSource = gridPurchasePartColumn
                gvPurchasePart.DataBind()
                gvPurchasePart.Rows(0).Cells(10).Visible = False
                gvPurchasePart.Rows(0).Cells(11).Visible = False
            Else
                ViewState("GridMaterial") = gridPurchasePartColumn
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
            gridPurchasePartColumn = ViewState("GridPurchasePart")
            Dim Fk_PurchasePart As String = gridPurchasePartColumn.Rows(e.RowIndex).Item("Fk_PurchasePart")
            gridPurchasePartColumn.Rows.RemoveAt(e.RowIndex)

            If gridPurchasePartColumn.Rows.Count = 0 Then
                gridPurchasePartColumn.Rows.Add()
                ViewState("GridPurchasePart") = gridPurchasePartColumn
                gvPurchasePart.DataSource = gridPurchasePartColumn
                gvPurchasePart.DataBind()
                gvPurchasePart.Rows(0).Cells(10).Visible = False
                gvPurchasePart.Rows(0).Cells(11).Visible = False
            Else
                ViewState("GridPurchasePart") = gridPurchasePartColumn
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

            Dim UnitCost As Decimal = CDec((UnitHour_UC * LTProcess_UC) / 20) + ((UnitHour_UC * 4) / PPUPM_UC)
            Dim UnitCostS As String = UnitCost.ToString
            UnitCostS = UnitCostS.Substring(0, UnitCostS.IndexOf("."))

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
            If bool_UnitHourS Then
                d_UnitHourS = Double.Parse(UnitHour_UC)
                UnitHour_UC = FormatNumber(UnitHour_UC, 0)
            Else
                UnitHour_UC = ""
            End If

            Dim gridManufacturingColumn As DataTable = New DataTable()
            gridManufacturingColumn = ViewState("GridManufacturing")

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

            ViewState("GridManufacturing") = gridManufacturingColumn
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
            gridManufacturingColumn = ViewState("GridManufacturing")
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
                dataRowManufacturing("Fk_Machine") = ""
                dataRowManufacturing("MachineCode") = ""
                dataRowManufacturing("MachineName") = ""
                dataRowManufacturing("LTProcess") = ""
                dataRowManufacturing("UnitHour") = ""
                dataRowManufacturing("UnitCostManufacturing") = ""
                dataRowManufacturing("AmountRupiahManufacturing") = ""
                dataRowManufacturing("RemarkManufacturing") = ""

                gridManufacturingColumn.Rows.Add(dataRowManufacturing)
                ViewState("GridManufacturing") = gridManufacturingColumn

                gvManufacturing.DataSource = gridManufacturingColumn
                gvManufacturing.DataBind()
                gvManufacturing.Rows(0).Cells(9).Visible = False
                gvManufacturing.Rows(0).Cells(10).Visible = False
            Else
                ViewState("GridManufacturing") = gridManufacturingColumn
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
            gridManufacturingColumn = ViewState("GridManufacturing")
            Dim Fk_Machine As String = gridManufacturingColumn.Rows(e.RowIndex).Item("Fk_Machine")
            gridManufacturingColumn.Rows.RemoveAt(e.RowIndex)

            If gridManufacturingColumn.Rows.Count = 0 Then
                gridManufacturingColumn.Rows.Add()
                ViewState("GridManufacturing") = gridManufacturingColumn
                gvManufacturing.DataSource = gridManufacturingColumn
                gvManufacturing.DataBind()
                gvManufacturing.Rows(0).Cells(9).Visible = False
                gvManufacturing.Rows(0).Cells(10).Visible = False
            Else
                ViewState("GridManufacturing") = gridManufacturingColumn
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

            If (gvTM.Rows.Count > 0 And DirectCast((gvTM.Rows(0).Cells(1).Controls(1)), Label).Text <> "") Then
                strErrorMessage += "Can not add Supplier Tooling cause Maxfos Tooling already exist"
                Throw New Exception(strErrorMessage)
            End If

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
                gridTSColumn = ViewState("GridTS")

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

                Dim bool_CostPcsTS As Boolean
                Dim d_CostPcsTS As Double = 0
                Double.TryParse(txtCostPcsTS.Text, bool_CostPcsTS)

                If bool_CostPcsTS Then
                    d_CostPcsTS = Double.Parse(txtCostPcsTS.Text)
                    txtCostPcsTS.Text = FormatNumber(txtCostPcsTS.Text, 0)
                Else
                    txtCostPcsTS.Text = ""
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
                'Total TS
                ViewState("GridTS") = gridTSColumn
                gvTS.DataSource = gridTSColumn
                gvTS.DataBind()

                Dim sum As Decimal = 0
                If gridTSColumn.Rows.Count > 0 Then
                    For i As Integer = 0 To gridTSColumn.Rows.Count - 1
                        sum += gridTSColumn.Rows(i).Item(2)
                    Next
                End If
                txtTotalToolSupplier.Text = sum
                txtTotalToolSupplier.Text = FormatNumber(txtTotalToolSupplier.Text)
                txtTotalToolSupplier.Text = txtTotalToolSupplier.Text.ToString.Substring(0, txtTotalToolSupplier.Text.IndexOf("."))
            Else

                Dim gridTSColumn As DataTable = New DataTable()
                gridTSColumn = ViewState("GridTS")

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

                ViewState("GridTS") = gridTSColumn
                gvTS.DataSource = gridTSColumn
                gvTS.DataBind()

                Dim sum As Decimal = 0
                If gridTSColumn.Rows.Count > 0 Then
                    For i As Integer = 0 To gridTSColumn.Rows.Count - 1
                        sum += gridTSColumn.Rows(i).Item(2)
                    Next
                End If
                txtTotalToolSupplier.Text = sum
                txtTotalToolSupplier.Text = FormatNumber(txtTotalToolSupplier.Text, 0)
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
            gridTSColumn = ViewState("GridTS")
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
                ViewState("GridTS") = gridTSColumn

                gvTS.DataSource = gridTSColumn
                gvTS.DataBind()
                gvTS.Rows(0).Cells(6).Visible = False
                gvTS.Rows(0).Cells(7).Visible = False
            Else
                ViewState("GridTS") = gridTSColumn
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
            gridTSColumn = ViewState("GridTS")
            Dim Pk As String = gridTSColumn.Rows(e.RowIndex).Item("Tool_TS")
            If Pk = "Dies" Then
                If gridTSColumn.Rows.Count > 1 Then
                    strErrorMessage = "Dies Tool Cannot Be Deleted Before You Delete Interest Tool First"
                    Throw New Exception(strErrorMessage)
                End If
            End If
            gridTSColumn.Rows.RemoveAt(e.RowIndex)

            If gridTSColumn.Rows.Count = 0 Then
                gridTSColumn.Rows.Add()
                ViewState("GridTS") = gridTSColumn
                gvTS.DataSource = gridTSColumn
                gvTS.DataBind()
                gvTS.Rows(0).Cells(6).Visible = False
                gvTS.Rows(0).Cells(7).Visible = False
                txtTotalToolSupplier.Text = ""
            Else
                ViewState("GridTS") = gridTSColumn
                gvTS.DataSource = gridTSColumn
                gvTS.DataBind()
                txtTotalToolSupplier.Text = ""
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

            If (gvTS.Rows.Count > 0 And DirectCast((gvTS.Rows(0).Cells(1).Controls(1)), Label).Text <> "") Then
                strErrorMessage += "Can not add Maxfos Tooling cause Supplier Tooling already exist"
                Throw New Exception(strErrorMessage)
            End If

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
                gridTMColumn = ViewState("GridTM")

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

                ViewState("GridTM") = gridTMColumn
                gvTM.DataSource = gridTMColumn
                gvTM.DataBind()

                Dim sum As Decimal = 0
                If gridTMColumn.Rows.Count > 0 Then
                    For i As Integer = 0 To gridTMColumn.Rows.Count - 1
                        sum += gridTMColumn.Rows(i).Item(2)
                    Next
                End If
                txtTotalToolMaxfos.Text = sum
                txtTotalToolMaxfos.Text = FormatNumber(txtTotalToolMaxfos.Text)
                txtTotalToolMaxfos.Text = txtTotalToolMaxfos.Text.ToString.Substring(0, txtTotalToolMaxfos.Text.IndexOf("."))

            Else

                Dim gridTMColumn As DataTable = New DataTable()
                gridTMColumn = ViewState("GridTM")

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

                ViewState("GridTM") = gridTMColumn
                gvTM.DataSource = gridTMColumn
                gvTM.DataBind()

                Dim sum As Decimal = 0
                If gridTMColumn.Rows.Count > 0 Then
                    For i As Integer = 0 To gridTMColumn.Rows.Count - 1
                        sum += gridTMColumn.Rows(i).Item(2)
                    Next
                End If
                txtTotalToolMaxfos.Text = sum
                txtTotalToolMaxfos.Text = FormatNumber(txtTotalToolMaxfos.Text, 0)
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
            gridTMColumn = ViewState("GridTM")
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
                ViewState("GridTM") = gridTMColumn

                gvTM.DataSource = gridTMColumn
                gvTM.DataBind()
                gvTM.Rows(0).Cells(6).Visible = False
                gvTM.Rows(0).Cells(7).Visible = False
            Else
                ViewState("GridTM") = gridTMColumn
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
            gridTMColumn = ViewState("GridTM")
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
                ViewState("GridTM") = gridTMColumn
                gvTM.DataSource = gridTMColumn
                gvTM.DataBind()
                gvTM.Rows(0).Cells(6).Visible = False
                gvTM.Rows(0).Cells(7).Visible = False
                txtTotalToolMaxfos.Text = ""
            Else
                ViewState("GridTM") = gridTMColumn
                gvTM.DataSource = gridTMColumn
                gvTM.DataBind()
                txtTotalToolMaxfos.Text = ""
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
        gridMaterialColumn = ViewState("GridMaterial")
        Dim SmrMaterialCost As Decimal = 0
        For i As Integer = 0 To gridMaterialColumn.Rows.Count - 1
            SmrMaterialCost = SmrMaterialCost + CDec(IIf(gridMaterialColumn.Rows(i).Item("AmountRupiahMaterial") = "", "0", gridMaterialColumn.Rows(i).Item("AmountRupiahMaterial")))

        Next
        txtSmrMaterialCost.Text = FormatNumber(SmrMaterialCost)
        txtSmrMaterialCost.Text = txtSmrMaterialCost.Text.ToString.Substring(0, txtSmrMaterialCost.Text.IndexOf("."))

        'Total Purchase Part Cost
        Dim gridPurchasePartColumn As DataTable = New DataTable()
        gridPurchasePartColumn = ViewState("GridPurchasePart")
        Dim SmrPurchasePartCost As Decimal = 0
        For i As Integer = 0 To gridPurchasePartColumn.Rows.Count - 1
            SmrPurchasePartCost = SmrPurchasePartCost + CDec(IIf(gridPurchasePartColumn.Rows(i).Item("AmountPurchasePart") = "", "0", gridPurchasePartColumn.Rows(i).Item("AmountPurchasePart")))

        Next
        txtSmrPurchasePartCost.Text = FormatNumber(SmrPurchasePartCost)
        txtSmrPurchasePartCost.Text = txtSmrPurchasePartCost.Text.ToString.Substring(0, txtSmrPurchasePartCost.Text.IndexOf("."))

        'Total Manufacturing Cost
        Dim gridManufacturingColumn As DataTable = New DataTable()
        gridManufacturingColumn = ViewState("GridManufacturing")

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
        gridTSColumn = ViewState("GridTS")
        Dim SmrToolingDepreciation As Decimal = 0
        'For i As Integer = 0 To gridTSColumn.Rows.Count - 1
        '    SmrToolingDepreciation = SmrToolingDepreciation + CDec(IIf(gridTSColumn.Rows(i).Item("CostPcs_TS") = "", "0", gridTSColumn.Rows(i).Item("CostPcs_TS")))

        'Next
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
                strErrorMessage += "Customer Code Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtItemCode.Text) Then
                strErrorMessage += "FG Code Code Must Be Selected.<br />"
            End If
            'If String.IsNullOrEmpty(txtCavity.Text) Then
            '    strErrorMessage += "Cavity Must Be Filled In.<br />"
            'End If
            If String.IsNullOrEmpty(txtDelLead.Text) Then
                strErrorMessage += "Delivery Lead Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtContact.Text) Then
                strErrorMessage += "Contact Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtDelivery.Text) Then
                strErrorMessage += "Delivery Address Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtValidStart.Text) Then
                strErrorMessage += "Valid Form Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtValidEnd.Text) Then
                strErrorMessage += "Valid To Must Be Filled In.<br />"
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
            cQuotation.SalesQuotationCode = strCode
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
            cQuotation.Fk_MsTemplateQuotation = If(hfTemplate.Value = "", 0, hfTemplate.Value)
            cQuotation.Fk_MsCustomerDelivery = hfCustDelivery.Value
            cQuotation.ValidFrom = txtValidStart.Text
            cQuotation.ValidTo = txtValidEnd.Text
            cQuotation.Description_SQH = txtDescriptionHeader.Text
            cQuotation.QtyPerUnit = txtQtyPerUnit.Text
            cQuotation.ProjProdUnitPerMonth = txtQtyUnitPerMonth.Text
            cQuotation.QtyPerMonth = IIf(txtQtyPiecePerMonth.Text = "", "0", txtQtyPiecePerMonth.Text)
            cQuotation.MaterialLost = CDec(IIf(txtMaterialLost.Text = "", "0", txtMaterialLost.Text))
            cQuotation.TotalMaterialCost = CDec(IIf(txtSmrMaterialCost.Text = "", "0", txtSmrMaterialCost.Text))
            cQuotation.TotalPurchasePartCost = CDec(IIf(txtSmrPurchasePartCost.Text = "", "0", txtSmrPurchasePartCost.Text))
            cQuotation.TotalManufacturingCost = CDec(IIf(txtSmrManufacturingCost.Text = "", "0", txtSmrManufacturingCost.Text))
            cQuotation.TotalSubTotal = CDec(IIf(txtSmrSubTotal.Text = "", "0", txtSmrSubTotal.Text))
            cQuotation.TotalPackingCharge = CDec(IIf(txtSmrPackingCharge.Text = "", "0", txtSmrPackingCharge.Text))
            cQuotation.TotalOtherSpoilage = CDec(IIf(txtSmrOtherSpoilage.Text = "", "0", txtSmrOtherSpoilage.Text))
            cQuotation.TotalAdminChargePercent = CDec(IIf(txtSmrAdminChargePercent.Text = "", "0", txtSmrAdminChargePercent.Text))
            cQuotation.TotalAdminChargeValue = CDec(IIf(txtSmrAdminCharge.Text = "", "0", txtSmrAdminCharge.Text))
            cQuotation.TotalProfitPercent = CDec(IIf(txtSmrProfitPercent.Text = "", "0", txtSmrProfitPercent.Text))
            cQuotation.TotalProfitValue = CDec(IIf(txtSmrProfit.Text = "", "0", txtSmrProfit.Text))
            'cQuotation.TotalProfitValue = CDec(txtSmrProfit.Text)
            cQuotation.TotalVtoVCost = CDec(IIf(txtSmrVtoVCost.Text = "", "0", txtSmrVtoVCost.Text))
            cQuotation.TotalVtoVAdminInput = CDec(IIf(txtSmrVtoVAdminInput.Text = "", "0", txtSmrVtoVAdminInput.Text))
            cQuotation.TotalVtoVAdminPercent = CDec(IIf(txtSmrVtoVAdminPercent.Text = "", "0", txtSmrVtoVAdminPercent.Text))
            cQuotation.TotalVtoVAdminValue = CDec(IIf(txtSmrVtoVAdminValue.Text = "", "0", txtSmrVtoVAdminValue.Text))
            cQuotation.TotalSuppliersTooling = CDec(IIf(txtSmrSupplierTooling.Text = "", "0", txtSmrSupplierTooling.Text))
            cQuotation.TotalTransportationCharge = CDec(IIf(txtSmrTransportationCharge.Text = "", "0", txtSmrTransportationCharge.Text))
            cQuotation.TotalPriceBeforeTax = CDec(IIf(txtSmrTotalPriceBeforeTax.Text = "", "0", txtSmrTotalPriceBeforeTax.Text))
            cQuotation.TotalStateTax = CDec(IIf(txtSmrStateTax.Text = "", "0", txtSmrStateTax.Text))
            cQuotation.TotalToolingDepreciation = CDec(IIf(txtSmrToolingDepreciation.Text = "", "0", txtSmrToolingDepreciation.Text))
            cQuotation.TotalPlanningCost = CDec(IIf(txtSmrCostPlanningPrice.Text = "", "0", txtSmrCostPlanningPrice.Text))
            cQuotation.TotalRounded = CDec(IIf(txtSmrRounded.Text = "", "0", txtSmrRounded.Text))
            cQuotation.LeadTimeProduction = CDec(IIf(txtLeadTimeProduction.Text = "", "0", txtLeadTimeProduction.Text))

            cQuotation.Fk_CreatorUser = Session("UserPK")
            cQuotation.CreatorPosition = Session("PkPosition")
            cQuotation.CreatorDate = Date.Now

            cQuotation.gridCurrencyColumn = ViewState("GridCurrency")
            cQuotation.gridMaterialColumn = ViewState("GridMaterial")
            cQuotation.gridPurchasePartColumn = ViewState("GridPurchasePart")
            cQuotation.gridManufacturingColumn = ViewState("GridManufacturing")
            cQuotation.gridTSColumn = ViewState("GridTS")
            cQuotation.gridTMColumn = ViewState("GridTM")

            If cQuotation.CreateQuotation(strErrorMessage) Then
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

    Private Sub btnBrowseCont_Click(sender As Object, e As EventArgs) Handles btnBrowseCont.Click

    End Sub

    Private Sub btnBrowseTemp_Click(sender As Object, e As EventArgs) Handles btnBrowseTemp.Click

    End Sub

    Private Sub btnResetSpecification_Click(sender As Object, e As EventArgs) Handles btnResetSpecification.Click
        txtQtyPerUnit.Enabled = True
        txtQtyUnitPerMonth.Enabled = True
        txtQtyPiecePerMonth.Enabled = True
        txtMaterialLost.Enabled = True
        MaintainScrollPositionOnPostBack = False
    End Sub
    Protected Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Response.Redirect("Quotation_View.aspx")
    End Sub
End Class