Imports System.IO
Imports ClsMaxfoss
Imports System.Data.SqlClient
Public Class ProductionPlan_Edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isEdit_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            btnBrowseSalesOrder.Attributes.Add("onclick", "javascript:return OpenPopupSalesOrderPPIC('" & hfSalesOrder.ClientID & "','" & txtSalesOrder.ClientID & "','" & lblCustomer.ClientID & "','" & lblItemCode.ClientID & "','" & lblItemName.ClientID & "','" & lblStock.ClientID & "','" & txtQuantity.ClientID & "','" & lblUomQuantity.ClientID & "','" & txtToolingMale.ClientID & "','" & txtToolingFemale.ClientID & "','" & txtChamber.ClientID & "','" & txtMachine.ClientID & "','" & lblCavity.ClientID & "','" & lblCycleTime.ClientID & "','" & lblDeliveryDate.ClientID & "')")
                            txtSalesOrder.Attributes.Add("readonly", "readonly")

                            btnBrowseMaterialCode.Attributes.Add("onclick", "javascript:return OpenPopupMaterialPPIC('" & hfMaterialCode.ClientID & "','" & txtMaterialCode.ClientID & "','" & lblMaterialName.ClientID & "','" & lblGrade.ClientID & "')")
                            txtMaterialCode.Attributes.Add("readonly", "readonly")
                            lblMaterialName.Attributes.Add("readonly", "readonly")
                            lblGrade.Attributes.Add("readonly", "readonly")

                            btnBrowseToolingMale.Attributes.Add("onclick", "javascript:return OpenPopupToolingMale('" & hfToolingMale.ClientID & "','" & txtToolingMale.ClientID & "','" & txtMachine.ClientID & "','" & txtChamber.ClientID & "')")
                            txtToolingMale.Attributes.Add("readonly", "readonly")

                            btnBrowseToolingFemale.Attributes.Add("onclick", "javascript:return OpenPopupToolingFemale('" & hfToolingFemale.ClientID & "','" & txtToolingFemale.ClientID & "')")
                            txtToolingFemale.Attributes.Add("readonly", "readonly")

                            btnBrowseChamber.Attributes.Add("onclick", "javascript:return OpenPopupChamber('" & hfChamber.ClientID & "','" & txtChamber.ClientID & "')")
                            txtChamber.Attributes.Add("readonly", "readonly")

                            btnBrowseMachine.Attributes.Add("onclick", "javascript:return OpenPopupMachine('" & hfMachine.ClientID & "','" & txtMachine.ClientID & "')")
                            txtMachine.Attributes.Add("readonly", "readonly")

                            Session("Type") = ddlProductionPlanType.SelectedValue

                            If ddlProductionPlanType.SelectedValue = "EPS Shape Moulding" Then
                                Session("ItemCategoryPPIC") = "('EPS Box','EPS Helm','EPS Support','EPS Beads')"
                            ElseIf ddlProductionPlanType.SelectedValue = "EPP Shape Moulding" Then
                                Session("ItemCategoryPPIC") = "('EPP Box','EPP Helm','EPP Support','EPP Beads')"
                            ElseIf ddlProductionPlanType.SelectedValue = "EPS Block Moulding" Then
                                Session("ItemCategoryPPIC") = "('EPS Block','EPP Beads')"
                            ElseIf ddlProductionPlanType.SelectedValue = "EPS Craft" Then
                                Session("ItemCategoryPPIC") = "('EPS Craft')"
                            ElseIf ddlProductionPlanType.SelectedValue = "EPP Craft" Then
                                Session("ItemCategoryPPIC") = "('EPP Craft')"
                            End If

                            If String.IsNullOrEmpty(Session("ProductionPlanEdit.Pk").ToString) Then
                                Response.Redirect("ProductionPlan_View.aspx")
                            End If

                            Dim PkId As String = Session("ProductionPlanEdit.Pk")

                            Dim cProductionPlan As New ClsMasterProduction
                            cProductionPlan.Pk_TrProductionPlan = PkId
                            If cProductionPlan.RetrieveProductionPlanByPk(strErrorMessage) Then
                                lblProductionPlanCode.Text = cProductionPlan.ProductionPlanCode
                                lblDate.Text = cProductionPlan.ProductionPlanDate.ToString("dd-MMM-yyyy")
                                hfPlantName.Value = cProductionPlan.Fk_MsPlantPlan
                                txtPlantName.Text = cProductionPlan.PlantNamePlan
                                ddlProductionPlanType.SelectedValue = cProductionPlan.ProductionPlanType
                                lblProductionPlanProcess.Text = cProductionPlan.ProductionPlanProcess
                                hfSalesOrder.Value = cProductionPlan.Fk_TrSalesOrderPlan
                                txtSalesOrder.Text = cProductionPlan.SalesOrderCodePlan
                                lblWOCode.Text = cProductionPlan.WorkOrderCodePlan
                                hfCustomer.Value = cProductionPlan.Fk_MsCustomerPlan
                                lblCustomer.Text = cProductionPlan.CustomerNamePlan
                                hfItemCode.Value = cProductionPlan.Fk_MsItemPlan
                                lblItemCode.Text = cProductionPlan.ItemCodePlan
                                lblItemName.Text = cProductionPlan.ItemNamePlan
                                hfMaterialCode.Value = cProductionPlan.Fk_MsMaterialPlan
                                txtMaterialCode.Text = cProductionPlan.MaterialCodePlan
                                lblMaterialName.Text = cProductionPlan.MaterialNamePlan
                                lblGrade.Text = cProductionPlan.MaterialGradePlan
                                lblStock.Text = cProductionPlan.StockPlan
                                txtQuantity.Text = cProductionPlan.QuantityPlan
                                hfUomQuantity.Value = cProductionPlan.Fk_UomQuantityPlan
                                lblUomQuantity.Text = cProductionPlan.UomQuantityPlan
                                hfToolingMale.Value = cProductionPlan.Fk_MsToolingPlan
                                txtToolingMale.Text = cProductionPlan.ToolingPlan
                                hfChamber.Value = cProductionPlan.Fk_MsSteamChamberPlan
                                txtChamber.Text = cProductionPlan.SteamChamberPlan
                                hfMachine.Value = cProductionPlan.Fk_MsMachinePlan
                                txtMachine.Text = cProductionPlan.MachinePlan
                                lblCavity.Text = cProductionPlan.CavityPlan
                                lblCycleTime.Text = cProductionPlan.CycleTimePlan
                                txtProdPlanStartDate.Text = cProductionPlan.ProdPlanStartDateTime.ToString("dd-MMM-yyyy")
                                tsProdStartTime.Hour = cProductionPlan.ProdPlanStartDateTime.ToString("HH")
                                tsProdStartTime.Minute = cProductionPlan.ProdPlanStartDateTime.ToString("mm")
                                tsProdStartTime.Second = cProductionPlan.ProdPlanStartDateTime.ToString("ss")
                                txtProdPlanEndDate.Text = cProductionPlan.ProdPlanFinishDateTime.ToString("dd-MMM-yyyy")
                                tsProdEndTime.Hour = cProductionPlan.ProdPlanFinishDateTime.ToString("HH")
                                tsProdEndTime.Minute = cProductionPlan.ProdPlanFinishDateTime.ToString("mm")
                                tsProdEndTime.Second = cProductionPlan.ProdPlanFinishDateTime.ToString("ss")
                                lblTotalTime.Text = FormatNumber(cProductionPlan.TotalTimePlan, 2)
                                lblDeliveryDate.Text = cProductionPlan.DeliveryDatePlan.ToString("dd-MMM-yyyy")
                                txtRemarks.Text = cProductionPlan.RemarksPlan


                                If lblProductionPlanProcess.Text = "P1" Then

                                    QuantityInfo.Visible = True
                                    lblQuantityFromSO.Visible = True
                                    lblQuantitySO.Visible = True
                                    lblQuantityMaxFromSO.Visible = True
                                    lblQuantityMaxSO.Visible = True
                                    lblQuantitySO.Text = cProductionPlan.QuantitySO
                                    lblQuantityMaxSO.Text = CInt(lblQuantitySO.Text) + (CInt(lblQuantitySO.Text) * (10 / 100))

                                    ddlProductionPlanType.Enabled = False
                                    btnBrowseSalesOrder.Visible = False
                                    txtSalesOrder.Enabled = False
                                    Condition.Visible = False
                                    lblCondition.Text = ""
                                    MaterialCode.Visible = False
                                    txtMaterialCode.Enabled = False
                                    btnBrowseMaterialCode.Visible = False
                                    MaterialName.Visible = False
                                    MaterialGrade.Visible = False
                                    txtQuantity.Enabled = False
                                    TotalTimeProd.Visible = False
                                    lblTotalTimeProd.Text = 0
                                    btnBrowseToolingMale.Visible = False
                                    txtToolingMale.Enabled = False
                                    btnBrowseToolingFemale.Visible = False
                                    txtToolingFemale.Enabled = False
                                    btnBrowseChamber.Visible = False
                                    txtChamber.Enabled = False
                                    btnBrowseMachine.Visible = False
                                    txtMachine.Enabled = False
                                    txtProdPlanStartDate.Enabled = False
                                    tsProdStartTime.ReadOnly = True
                                    txtProdPlanEndDate.Enabled = False
                                    tsProdEndTime.ReadOnly = True
                                ElseIf lblProductionPlanProcess.Text = "P2" Then

                                    QuantityInfo.Visible = True
                                    lblQuantityFromP1.Visible = True
                                    lblQuantityP1.Visible = True
                                    If cProductionPlan.RetrieveProductionPlanByPkRemainingQuantity(strErrorMessage) Then
                                        lblQuantityP1.Text = cProductionPlan.QuantityRemaining
                                    End If

                                    ddlProductionPlanType.Enabled = False
                                    btnBrowseSalesOrder.Visible = False
                                    txtSalesOrder.Enabled = False
                                    Condition.Visible = False
                                    lblCondition.Text = ""
                                    MaterialCode.Visible = True
                                    txtMaterialCode.Enabled = False
                                    btnBrowseMaterialCode.Visible = False
                                    MaterialName.Visible = True
                                    MaterialGrade.Visible = True
                                    txtQuantity.Enabled = False
                                    TotalTimeProd.Visible = True
                                    lblTotalTimeProd.Text = (CInt(txtQuantity.Text) / CInt(lblCavity.Text)) * CInt(lblCycleTime.Text)
                                    btnBrowseToolingMale.Visible = False
                                    txtToolingMale.Enabled = False
                                    btnBrowseToolingFemale.Visible = False
                                    txtToolingFemale.Enabled = False
                                    btnBrowseChamber.Visible = False
                                    txtChamber.Enabled = False
                                    btnBrowseMachine.Visible = False
                                    txtMachine.Enabled = False
                                    txtProdPlanStartDate.Enabled = False
                                    tsProdStartTime.ReadOnly = True
                                    txtProdPlanEndDate.Enabled = False
                                    tsProdEndTime.ReadOnly = True
                                ElseIf lblProductionPlanProcess.Text = "P3" Then

                                    QuantityInfo.Visible = False

                                    ddlProductionPlanType.Enabled = False
                                    btnBrowseSalesOrder.Visible = False
                                    txtSalesOrder.Enabled = False
                                    Condition.Visible = False
                                    lblCondition.Text = ""
                                    MaterialCode.Visible = True
                                    txtMaterialCode.Enabled = False
                                    btnBrowseMaterialCode.Visible = False
                                    MaterialName.Visible = True
                                    MaterialGrade.Visible = True
                                    txtQuantity.Enabled = False
                                    TotalTimeProd.Visible = False
                                    lblTotalTimeProd.Text = 0
                                    btnBrowseToolingMale.Visible = False
                                    txtToolingMale.Enabled = False
                                    btnBrowseToolingFemale.Visible = False
                                    txtToolingFemale.Enabled = False
                                    btnBrowseChamber.Visible = False
                                    txtChamber.Enabled = False
                                    btnBrowseMachine.Visible = False
                                    txtMachine.Enabled = False
                                    txtProdPlanStartDate.Enabled = False
                                    tsProdStartTime.ReadOnly = True
                                    txtProdPlanEndDate.Enabled = False
                                    tsProdEndTime.ReadOnly = True
                                ElseIf lblProductionPlanProcess.Text = "P4" Then

                                    QuantityInfo.Visible = False

                                    ddlProductionPlanType.Enabled = False
                                    btnBrowseSalesOrder.Visible = False
                                    txtSalesOrder.Enabled = False
                                    Condition.Visible = True
                                    lblCondition.Text = "STOP"
                                    MaterialCode.Visible = True
                                    txtMaterialCode.Enabled = False
                                    btnBrowseMaterialCode.Visible = False
                                    MaterialName.Visible = True
                                    MaterialGrade.Visible = True
                                    txtQuantity.Enabled = False
                                    TotalTimeProd.Visible = False
                                    lblTotalTimeProd.Text = 0
                                    btnBrowseToolingMale.Visible = False
                                    txtToolingMale.Enabled = False
                                    btnBrowseToolingFemale.Visible = False
                                    txtToolingFemale.Enabled = False
                                    btnBrowseChamber.Visible = False
                                    txtChamber.Enabled = False
                                    btnBrowseMachine.Visible = False
                                    txtMachine.Enabled = False
                                    txtProdPlanStartDate.Enabled = False
                                    tsProdStartTime.ReadOnly = True
                                    txtProdPlanEndDate.Enabled = False
                                    tsProdEndTime.ReadOnly = True
                                ElseIf lblProductionPlanProcess.Text = "P5" Then

                                    QuantityInfo.Visible = False

                                    ddlProductionPlanType.Enabled = False
                                    btnBrowseSalesOrder.Visible = False
                                    txtSalesOrder.Enabled = False
                                    Condition.Visible = True
                                    lblCondition.Text = "SERVICE"
                                    MaterialCode.Visible = True
                                    txtMaterialCode.Enabled = False
                                    btnBrowseMaterialCode.Visible = False
                                    MaterialName.Visible = True
                                    MaterialGrade.Visible = True
                                    txtQuantity.Enabled = False
                                    TotalTimeProd.Visible = False
                                    lblTotalTimeProd.Text = 0
                                    btnBrowseToolingMale.Visible = False
                                    txtToolingMale.Enabled = False
                                    btnBrowseToolingFemale.Visible = False
                                    txtToolingFemale.Enabled = False
                                    btnBrowseChamber.Visible = False
                                    txtChamber.Enabled = False
                                    btnBrowseMachine.Visible = False
                                    txtMachine.Enabled = False
                                    txtProdPlanStartDate.Enabled = False
                                    tsProdStartTime.ReadOnly = True
                                    txtProdPlanEndDate.Enabled = False
                                    tsProdEndTime.ReadOnly = True
                                End If

                                Dim cAuditTrail As New ClsMasterProduction
                                cAuditTrail.PICByPlan = Session("UserPK")
                                cAuditTrail.PICDatePlan = Date.Now
                                cAuditTrail.PagePlan = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                                cAuditTrail.DescriptionPlan = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                                If Not cAuditTrail.CreateAccessTrailProductionPlan(strErrorMessage) Then
                                    Throw New Exception(strErrorMessage)
                                End If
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
        Response.Redirect("ProductionPlan_View.aspx")
    End Sub

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click

        Dim datPlantoStartDateTime As DateTime
        Dim datPlantoEndDateTime As DateTime

        Try
            strErrorMessage = ""
            If lblProductionPlanProcess.Text = "P1" Then
                If String.IsNullOrEmpty(txtSalesOrder.Text) Then
                    strErrorMessage += "SO Code Must Be Selected.<br />"
                End If
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            'Validasi Quantity P1
            If lblProductionPlanProcess.Text = "P1" Then
                If CInt(lblQuantityMaxSO.Text) < CInt(txtQuantity.Text) Then
                    strErrorMessage += "Quantity must not be greater than the Maximum SO Quantity.<br />"
                End If
            End If

            If btnReset.Visible = False Then
                strErrorMessage += "Total Time Must Get Total Time First.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim startDateValue As DateTime = CDate(txtProdPlanStartDate.Text)
            Dim finishDateValue As DateTime = CDate(txtProdPlanEndDate.Text)

            datPlantoStartDateTime = New DateTime(startDateValue.Year, startDateValue.Month, startDateValue.Day,
                                                  CInt(tsProdStartTime.Hour), CInt(tsProdStartTime.Minute), CInt(tsProdStartTime.Second))
            datPlantoEndDateTime = New DateTime(finishDateValue.Year, finishDateValue.Month, finishDateValue.Day,
                                                CInt(tsProdEndTime.Hour), CInt(tsProdEndTime.Minute), CInt(tsProdEndTime.Second))

            If datPlantoEndDateTime <= datPlantoStartDateTime Then
                strErrorMessage += "Production Plan Finish Date/Time must be greater than Start Date/Time.<br />"
            End If

            Dim intervalDayStartAndEnd As Integer = DateDiff(DateInterval.Day, CDate(txtProdPlanStartDate.Text), CDate(txtProdPlanEndDate.Text))

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cProductionPlan As New ClsMasterProduction
            cProductionPlan.Pk_TrProductionPlan = Session("ProductionPlanEdit.Pk")
            cProductionPlan.ProductionPlanType = ddlProductionPlanType.SelectedValue
            cProductionPlan.Fk_TrSalesOrderPlan = hfSalesOrder.Value
            cProductionPlan.Fk_MsCustomerPlan = hfCustomer.Value
            cProductionPlan.Fk_MsItemPlan = hfItemCode.Value
            If txtMaterialCode.Text = "" Then
                cProductionPlan.Fk_MsMaterialPlan = 0
            Else
                cProductionPlan.Fk_MsMaterialPlan = hfMaterialCode.Value
            End If
            cProductionPlan.StockPlan = lblStock.Text
            cProductionPlan.QuantityPlan = txtQuantity.Text
            If lblUomQuantity.Text = "" Then
                cProductionPlan.Fk_UomQuantityPlan = 0
            Else
                cProductionPlan.Fk_UomQuantityPlan = hfUomQuantity.Value
            End If
            cProductionPlan.Fk_MsToolingPlan = hfToolingMale.Value
            cProductionPlan.Fk_MsSteamChamberPlan = hfChamber.Value
            cProductionPlan.Fk_MsMachinePlan = hfMachine.Value
            cProductionPlan.CavityPlan = lblCavity.Text
            cProductionPlan.CycleTimePlan = lblCycleTime.Text
            cProductionPlan.ProdPlanStartDateTime = datPlantoStartDateTime
            cProductionPlan.ProdPlanFinishDateTime = datPlantoEndDateTime
            cProductionPlan.TotalTimePlan = FormatNumber(lblTotalTime.Text, 2)
            cProductionPlan.DeliveryDatePlan = lblDeliveryDate.Text
            cProductionPlan.RemarksPlan = txtRemarks.Text
            cProductionPlan.PICByPlan = Session("UserPK")
            cProductionPlan.PICDatePlan = Date.Now
            If cProductionPlan.EditProductionPlan(strErrorMessage) Then
                Dim cAuditTrail As New ClsMasterProduction
                cAuditTrail.TypePlan = "Edit"
                cAuditTrail.PICByPlan = Session("UserPK")
                cAuditTrail.PICDatePlan = Date.Now
                cAuditTrail.PagePlan = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                cAuditTrail.DescriptionPlan = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cProductionPlan.ProductionPlanCode
                If Not cAuditTrail.CreateActionTrailProductionPlan(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("ProductionPlan_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub txtSalesOrder_TextChanged(sender As Object, e As EventArgs) Handles txtSalesOrder.TextChanged
        Dim cSales As New ClsMasterProduction
        cSales.Pk_TrSalesOrderPPIC = hfSalesOrder.Value
        If cSales.RetrieveSalesOrderPPICbypk(strErrorMessage) Then
            hfCustomer.Value = cSales.Fk_MsCustomerPPIC
            lblCustomer.Text = cSales.CustomerNamePPIC
            hfItemCode.Value = cSales.Fk_MsItemPPIC
            lblItemCode.Text = cSales.ItemCodePPIC
            lblItemName.Text = cSales.ItemNamePPIC
            If txtPlantName.Text = "Bitung" Then
                lblStock.Text = cSales.StockP1PPIC
            ElseIf txtPlantName.Text = "Karawang" Then
                lblStock.Text = cSales.StockP2PPIC
            End If
            txtQuantity.Text = cSales.QuantityPPIC
            lblQuantitySO.Text = cSales.QuantityPPIC
            lblQuantityMaxSO.Text = CInt(lblQuantitySO.Text) + (CInt(lblQuantitySO.Text) * (10 / 100))
            hfUomQuantity.Value = cSales.Fk_UomQuantityPPIC
            lblUomQuantity.Text = cSales.UomQuantityPPIC

            If ddlProductionPlanType.SelectedValue = "EPS Block Moulding" Then
                lblCavity.Text = 1
            Else
                lblCavity.Text = cSales.CavityPPIC
            End If

            lblDeliveryDate.Text = cSales.DeliveryDatePPIC.ToString("dd-MMM-yyyy")

            txtQuantity.Enabled = True
            QuantityInfo.Visible = True
            lblQuantityFromSO.Visible = True
            lblQuantitySO.Visible = True
            lblQuantityMaxFromSO.Visible = True
            lblQuantityMaxSO.Visible = True

            txtToolingMale.Enabled = True
            btnBrowseToolingMale.Visible = True
            txtToolingFemale.Enabled = True
            btnBrowseToolingFemale.Visible = True
            txtChamber.Enabled = True
            btnBrowseChamber.Visible = True
            txtMachine.Enabled = True
            btnBrowseMachine.Visible = True

            txtProdPlanStartDate.Enabled = True
            tsProdStartTime.ReadOnly = False
            txtProdPlanEndDate.Enabled = True
            tsProdEndTime.ReadOnly = False
            btnGetTotalTime.Visible = True
            btnReset.Visible = False
            lblNotif.Visible = True

            txtRemarks.Enabled = True
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub

    Protected Sub ddlProductionPlanType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlProductionPlanType.SelectedIndexChanged
        Session("Type") = ddlProductionPlanType.SelectedValue

        If ddlProductionPlanType.SelectedValue = "EPS Shape Moulding" Then
            Session("ItemCategoryPPIC") = "('EPS Box','EPS Helm','EPS Support','EPS Beads')"
        ElseIf ddlProductionPlanType.SelectedValue = "EPP Shape Moulding" Then
            Session("ItemCategoryPPIC") = "('EPP Box','EPP Helm','EPP Support','EPP Beads')"
        ElseIf ddlProductionPlanType.SelectedValue = "EPS Block Moulding" Then
            Session("ItemCategoryPPIC") = "('EPS Block','EPP Beads')"
        ElseIf ddlProductionPlanType.SelectedValue = "EPS Craft" Then
            Session("ItemCategoryPPIC") = "('EPS Craft')"
        ElseIf ddlProductionPlanType.SelectedValue = "EPP Craft" Then
            Session("ItemCategoryPPIC") = "('EPP Craft')"
        End If

        If lblProductionPlanProcess.Text = "P1" Then
            txtSalesOrder.Enabled = True
            btnBrowseSalesOrder.Visible = True
            Condition.Visible = False
            MaterialCode.Visible = False
            MaterialName.Visible = False
            MaterialGrade.Visible = False
            txtMaterialCode.Enabled = False
            btnBrowseMaterialCode.Visible = False
            txtQuantity.Enabled = False
            QuantityInfo.Visible = False
            lblQuantityFromP1.Visible = False
            lblQuantityP1.Visible = False
            lblQuantityFromSO.Visible = False
            lblQuantitySO.Visible = False
            lblQuantityMaxFromSO.Visible = False
            lblQuantityMaxSO.Visible = False
            txtToolingMale.Enabled = False
            btnBrowseToolingMale.Visible = False
            txtToolingFemale.Enabled = False
            btnBrowseToolingFemale.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            TotalTimeProd.Visible = False
            txtRemarks.Enabled = False

            txtProdPlanStartDate.Enabled = False
            tsProdStartTime.ReadOnly = True
            txtProdPlanEndDate.Enabled = False
            tsProdEndTime.ReadOnly = True
            btnGetTotalTime.Visible = False
            btnReset.Visible = False
            lblNotif.Visible = False

            hfSalesOrder.Value = 0
            txtSalesOrder.Text = ""
            hfCustomer.Value = 0
            lblCustomer.Text = "[Customer Name]"
            hfItemCode.Value = 0
            lblItemCode.Text = "[FG Code]"
            lblItemName.Text = "[FG Name]"
            lblCondition.Text = ""
            hfMaterialCode.Value = 0
            txtMaterialCode.Text = ""
            lblStock.Text = 0
            txtQuantity.Text = 0
            lblQuantityP1.Text = 0
            lblQuantitySO.Text = 0
            lblQuantityMaxSO.Text = 0
            hfUomQuantity.Value = 0
            lblUomQuantity.Text = "[UOM]"
            hfToolingMale.Value = 0
            txtToolingMale.Text = ""
            hfToolingFemale.Value = 0
            txtToolingFemale.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            lblCavity.Text = 0
            lblCycleTime.Text = 0
            lblTotalTime.Text = 0
            lblDeliveryDate.Text = "[Delivery Date]"
            txtRemarks.Text = ""
        End If
    End Sub

    Protected Sub txtQuantity_TextChanged(sender As Object, e As EventArgs) Handles txtQuantity.TextChanged

        If lblProductionPlanProcess.Text = "P2" Then
            lblTotalTimeProd.Text = (CInt(txtQuantity.Text) / CInt(lblCavity.Text)) * CInt(lblCycleTime.Text)
        End If

    End Sub
    Protected Sub btnGetTotalTime_Click(sender As Object, e As EventArgs) Handles btnGetTotalTime.Click
        Try
            strErrorMessage = ""

            If txtProdPlanStartDate.Text = "" Then
                strErrorMessage += "Prod Plan Start Date Must Be Selected.<br />"
            End If
            If txtProdPlanEndDate.Text = "" Then
                strErrorMessage += "Prod Plan End Date Must Be Selected.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim startDateValue As DateTime = CDate(txtProdPlanStartDate.Text)
            Dim finishDateValue As DateTime = CDate(txtProdPlanEndDate.Text)
            Dim Startdate As New DateTime(startDateValue.Year, startDateValue.Month, startDateValue.Day,
                                          CInt(tsProdStartTime.Hour), CInt(tsProdStartTime.Minute), CInt(tsProdStartTime.Second))
            Dim EndDate As New DateTime(finishDateValue.Year, finishDateValue.Month, finishDateValue.Day,
                                        CInt(tsProdEndTime.Hour), CInt(tsProdEndTime.Minute), CInt(tsProdEndTime.Second))

            If EndDate <= Startdate Then
                strErrorMessage += "Production Plan Finish Date/Time must be greater than Start Date/Time.<br />"
                lblTotalTime.Text = 0
            Else
                Dim duration As TimeSpan = EndDate.Subtract(Startdate)
                lblTotalTime.Text = Math.Round(duration.TotalHours, 2).ToString("0.00")
            End If

            'Validasi Quantity P2
            If lblProductionPlanProcess.Text = "P2" Then
                If CInt(lblQuantityP1.Text) < CInt(txtQuantity.Text) Then
                    strErrorMessage += "Quantity must not be greater than the Remaining Quantity.<br />"
                End If
            End If

            If CDate(txtProdPlanStartDate.Text) > CDate(lblDeliveryDate.Text) Then
                strErrorMessage += "Production Plan Start Date Cannot be greater than Delivery Date.<br />"
                lblTotalTime.Text = 0
            End If
            If CDate(txtProdPlanEndDate.Text) > CDate(lblDeliveryDate.Text) Then
                strErrorMessage += "Production Plan End Date Cannot be greater than Delivery Date.<br />"
                lblTotalTime.Text = 0
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            If CInt(lblTotalTime.Text) < 0 Then
                strErrorMessage += "Total Time is not Valid.<br />"
                lblTotalTime.Text = 0
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            If lblProductionPlanProcess.Text = "P1" Then
                ddlProductionPlanType.Enabled = False
                txtSalesOrder.Enabled = False
                btnBrowseSalesOrder.Visible = False
                txtQuantity.Enabled = False
                txtToolingMale.Enabled = False
                btnBrowseToolingMale.Visible = False
                txtToolingFemale.Enabled = False
                btnBrowseToolingFemale.Visible = False
                txtChamber.Enabled = False
                btnBrowseChamber.Visible = False
                txtMachine.Enabled = False
                btnBrowseMachine.Visible = False
                txtProdPlanStartDate.Enabled = False
                tsProdStartTime.ReadOnly = True
                txtProdPlanEndDate.Enabled = False
                tsProdEndTime.ReadOnly = True
            ElseIf lblProductionPlanProcess.Text = "P2" Then

                lblQuantityP1.Text = CInt(lblQuantityP1.Text) - CInt(txtQuantity.Text)
                ddlProductionPlanType.Enabled = False
                txtMaterialCode.Enabled = False
                btnBrowseMaterialCode.Visible = False
                txtQuantity.Enabled = False
                txtToolingMale.Enabled = False
                btnBrowseToolingMale.Visible = False
                txtToolingFemale.Enabled = False
                btnBrowseToolingFemale.Visible = False
                txtChamber.Enabled = False
                btnBrowseChamber.Visible = False
                txtMachine.Enabled = False
                btnBrowseMachine.Visible = False
                txtProdPlanStartDate.Enabled = False
                tsProdStartTime.ReadOnly = True
                txtProdPlanEndDate.Enabled = False
                tsProdEndTime.ReadOnly = True
            Else
                ddlProductionPlanType.Enabled = False
                txtMaterialCode.Enabled = False
                btnBrowseMaterialCode.Visible = False
                txtQuantity.Enabled = False
                txtToolingMale.Enabled = False
                btnBrowseToolingMale.Visible = False
                txtToolingFemale.Enabled = False
                btnBrowseToolingFemale.Visible = False
                txtChamber.Enabled = False
                btnBrowseChamber.Visible = False
                txtMachine.Enabled = False
                btnBrowseMachine.Visible = False
                txtProdPlanStartDate.Enabled = False
                tsProdStartTime.ReadOnly = True
                txtProdPlanEndDate.Enabled = False
                tsProdEndTime.ReadOnly = True
            End If

            btnGetTotalTime.Visible = False
            btnReset.Visible = True
            lblNotif.Visible = False

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click

        If lblProductionPlanProcess.Text = "P1" Then
            ddlProductionPlanType.Enabled = True
            txtSalesOrder.Enabled = True
            btnBrowseSalesOrder.Visible = True
            txtQuantity.Enabled = True
            txtToolingMale.Enabled = True
            btnBrowseToolingMale.Visible = True
            txtToolingFemale.Enabled = True
            btnBrowseToolingFemale.Visible = True
            txtChamber.Enabled = True
            btnBrowseChamber.Visible = True
            txtMachine.Enabled = True
            btnBrowseMachine.Visible = True
            txtProdPlanStartDate.Enabled = True
            tsProdStartTime.ReadOnly = False
            txtProdPlanEndDate.Enabled = True
            tsProdEndTime.ReadOnly = False

            txtProdPlanStartDate.Text = ""
            txtProdPlanEndDate.Text = ""
            lblTotalTime.Text = 0

        ElseIf lblProductionPlanProcess.Text = "P2" Then

            lblQuantityP1.Text = CInt(lblQuantityP1.Text) + CInt(txtQuantity.Text)

            ddlProductionPlanType.Enabled = True
            txtMaterialCode.Enabled = True
            btnBrowseMaterialCode.Visible = True
            txtQuantity.Enabled = True
            txtToolingMale.Enabled = True
            btnBrowseToolingMale.Visible = True
            txtToolingFemale.Enabled = True
            btnBrowseToolingFemale.Visible = True
            txtChamber.Enabled = True
            btnBrowseChamber.Visible = True
            txtMachine.Enabled = True
            btnBrowseMachine.Visible = True
            txtProdPlanStartDate.Enabled = False
            tsProdStartTime.ReadOnly = True
            txtProdPlanEndDate.Enabled = True
            tsProdEndTime.ReadOnly = False

            txtProdPlanEndDate.Text = ""

            txtQuantity.Text = 0
            lblTotalTimeProd.Text = 0

            lblTotalTime.Text = 0
        Else
            ddlProductionPlanType.Enabled = False
            txtMaterialCode.Enabled = False
            btnBrowseMaterialCode.Visible = False
            txtQuantity.Enabled = False
            txtToolingMale.Enabled = False
            btnBrowseToolingMale.Visible = False
            txtToolingFemale.Enabled = False
            btnBrowseToolingFemale.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            txtProdPlanStartDate.Enabled = False
            tsProdStartTime.ReadOnly = True
            txtProdPlanEndDate.Enabled = True
            tsProdEndTime.ReadOnly = False

            txtProdPlanEndDate.Text = ""
            lblTotalTime.Text = 0
        End If

        btnGetTotalTime.Visible = True
        btnReset.Visible = False
        lblNotif.Visible = True
    End Sub
End Class
