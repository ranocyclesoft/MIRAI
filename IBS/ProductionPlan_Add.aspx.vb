Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Partial Public Class ProductionPlan_Add
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isAdd_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then


                            btnBrowseSalesOrder.Attributes.Add("onclick", "javascript:return OpenPopupSalesOrderPPIC('" & hfSalesOrder.ClientID & "','" & txtSalesOrder.ClientID & "')")
                            txtSalesOrder.Attributes.Add("readonly", "readonly")

                            btnBrowseWOCode.Attributes.Add("onclick", "javascript:return OpenPopupWorkOrderPPIC('" & txtWOCode.ClientID & "','" & txtSalesOrder.ClientID & "','" & lblCustomer.ClientID & "','" & lblItemCode.ClientID & "','" & lblItemName.ClientID & "','" & txtMaterialCode.ClientID & "','" & lblMaterialName.ClientID & "','" & lblGrade.ClientID & "','" & lblStock.ClientID & "','" & lblUomQuantity.ClientID & "','" & txtTooling.ClientID & "','" & txtChamber.ClientID & "','" & txtMachine.ClientID & "','" & lblCavity.ClientID & "','" & lblCycleTime.ClientID & "','" & txtProdPlanStartDateTime.ClientID & "','" & lblDeliveryDate.ClientID & "')")
                            txtWOCode.Attributes.Add("readonly", "readonly")

                            btnBrowseMaterialCode.Attributes.Add("onclick", "javascript:return OpenPopupMaterialPPIC('" & hfMaterialCode.ClientID & "','" & txtMaterialCode.ClientID & "','" & lblMaterialName.ClientID & "','" & lblGrade.ClientID & "')")
                            txtMaterialCode.Attributes.Add("readonly", "readonly")
                            lblMaterialName.Attributes.Add("readonly", "readonly")
                            lblGrade.Attributes.Add("readonly", "readonly")

                            btnBrowseTooling.Attributes.Add("onclick", "javascript:return OpenPopupToolingName('" & hfTooling.ClientID & "','" & txtTooling.ClientID & "')")
                            txtTooling.Attributes.Add("readonly", "readonly")

                            btnBrowseChamber.Attributes.Add("onclick", "javascript:return OpenPopupChamber('" & hfChamber.ClientID & "','" & txtChamber.ClientID & "')")
                            txtChamber.Attributes.Add("readonly", "readonly")

                            btnBrowseMachine.Attributes.Add("onclick", "javascript:return OpenPopupMachinePPIC('" & hfMachine.ClientID & "','" & txtMachine.ClientID & "')")
                            txtMachine.Attributes.Add("readonly", "readonly")

                            txtProdPlanStartDateTime.Attributes.Add("readonly", "readonly")
                            txtProdPlanEndDateTime.Attributes.Add("readonly", "readonly")

                            Session("Process") = ddlProductionPlanProcess.SelectedValue

                            Session("Type") = ddlProductionPlanType.SelectedValue
                            If ddlProductionPlanType.SelectedValue = "EPS Shape Moulding" Then
                                Session("ItemCategoryPPIC") = "('EPS Box','EPS Helm','EPS Support','EPS Beads')"
                            End If

                            hfSalesOrder.Value = 0
                            hfCustomer.Value = 0
                            hfItemCode.Value = 0
                            hfMaterialCode.Value = 0
                            hfUomQuantity.Value = 0
                            hfTooling.Value = 0
                            hfMachine.Value = 0
                            hfChamber.Value = 0

                            lblCavity.Text = 0
                            lblStock.Text = 0
                            txtQuantity.Text = 0
                            lblCycleTime.Text = 0
                            lblTotalTime.Text = 0

                            'tsProdStartTime.Hour = TimeOfDay.Hour
                            'tsProdEndTime.Hour = TimeOfDay.Hour
                            'tsProdStartTime.Minute = TimeOfDay.Minute
                            'tsProdEndTime.Minute = TimeOfDay.Minute
                            'tsProdStartTime.Second = TimeOfDay.Second
                            'tsProdEndTime.Second = TimeOfDay.Second

                            hfPlantName.Value = Session("PKPlant")
                            txtPlantName.Text = Session("Plant")

                            lblDate.Text = Date.Now.ToString("dd-MMM-yyyy")

                            Dim cAuditTrail As New ClsMasterProduction
                            cAuditTrail.PICByPlan = Session("UserPK")
                            cAuditTrail.PICDatePlan = Date.Now
                            cAuditTrail.PagePlan = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionPlan = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailProductionPlan(strErrorMessage) Then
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
        Response.Redirect("ProductionPlan_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click

        Try

            Dim cCounter As New ClsCounter

            strErrorMessage = ""

            If ddlProductionPlanProcess.SelectedValue = "P1" Then
                If String.IsNullOrEmpty(txtSalesOrder.Text) Then
                    strErrorMessage += "SO Code Must Be Selected.<br />"
                End If
            ElseIf ddlProductionPlanProcess.SelectedValue = "P2" And ddlProductionPlanType.SelectedValue = "EPS Block Moulding" Then
                If String.IsNullOrEmpty(txtSalesOrder.Text) Then
                    strErrorMessage += "SO Code Must Be Selected.<br />"
                End If
            Else
                If String.IsNullOrEmpty(txtWOCode.Text) Then
                    strErrorMessage += "Work Order Code Must Be Selected.<br />"
                End If
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            If hfTooling.Value = 0 Then
                strErrorMessage += "Tooling Male Must Be Selected.<br />"
            End If
            If hfChamber.Value = 0 Then
                strErrorMessage += "Chamber Must Be Selected.<br />"
            End If
            If hfMachine.Value = 0 Then
                strErrorMessage += "Machine Must Be Selected.<br />"
            End If

            If CDate(txtProdPlanStartDateTime.Text) > CDate(lblDeliveryDate.Text) Then
                strErrorMessage += "Production Plan Start Date Cannot be greater than Delivery Date.<br />"
            End If

            If CDate(txtProdPlanEndDateTime.Text) > CDate(lblDeliveryDate.Text) Then
                strErrorMessage += "Production Plan End Date Cannot be greater than Delivery Date.<br />"
            End If

            'Validasi Quantity P1
            If ddlProductionPlanProcess.SelectedValue = "P1" Then
                If CInt(lblQuantityMaxSO.Text) < CInt(txtQuantity.Text) Then
                    strErrorMessage += "Quantity must not be greater than the Maximum SO Quantity.<br />"
                End If
            End If

            'If btnReset.Visible = False Then
            '    strErrorMessage += "Total Time Must Get Total Time First.<br />"
            'End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            'datPlantoStartDateTime = CDate(txtProdPlanStartDate.Text)
            'datPlantoEndDateTime = CDate(txtProdPlanEndDate.Text)

            'datPlantoStartDateTime = CDate(txtProdPlanStartDate.Text & " " & tsProdStartTime.Hour & ":" & tsProdStartTime.Minute & ":" & tsProdEndTime.Second)
            'datPlantoEndDateTime = CDate(txtProdPlanEndDate.Text & " " & tsProdEndTime.Hour & ":" & tsProdEndTime.Minute & ":" & tsProdEndTime.Second)

            'Dim intervalDayStartAndEnd As Integer = DateDiff(DateInterval.Day, CDate(txtProdPlanStartDate.Text), CDate(txtProdPlanEndDate.Text))

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim strCodePlanCode As String

            If Session("Plant") = "Bitung" Then
                cCounter.ModuleCounter = "Production Plan"
                cCounter.FkPlant = "1"
            End If
            If Session("Plant") = "Karawang" Then
                cCounter.ModuleCounter = "Production Plan"
                cCounter.FkPlant = "2"
            End If

            If cCounter.RunningNumber(strErrorMessage) Then
                strCodePlanCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim cProductionPlan As New ClsMasterProduction
            cProductionPlan.ProductionPlanCode = strCodePlanCode
            cProductionPlan.ProductionPlanDate = lblDate.Text
            cProductionPlan.Fk_MsPlantPlan = hfPlantName.Value
            cProductionPlan.ProductionPlanType = ddlProductionPlanType.SelectedValue
            cProductionPlan.ProductionPlanProcess = ddlProductionPlanProcess.SelectedValue
            cProductionPlan.Fk_TrSalesOrderPlan = hfSalesOrder.Value

            'Work Order
            If ddlProductionPlanProcess.SelectedValue = "P1" Then
                Dim strCodeWOCode As String

                If Session("Plant") = "Bitung" Then
                    cCounter.ModuleCounter = "Work Order"
                    cCounter.FkPlant = "1"
                End If
                If Session("Plant") = "Karawang" Then
                    cCounter.ModuleCounter = "Work Order"
                    cCounter.FkPlant = "2"
                End If

                If cCounter.RunningNumber(strErrorMessage) Then
                    strCodeWOCode = cCounter.Result
                Else
                    Throw New Exception(strErrorMessage)
                End If
                cProductionPlan.WorkOrderCodePlan = strCodeWOCode
            ElseIf ddlProductionPlanProcess.SelectedValue = "P2" And ddlProductionPlanType.SelectedValue = "EPS Block Moulding" Then
                Dim strCodeWOCode As String

                If Session("Plant") = "Bitung" Then
                    cCounter.ModuleCounter = "Work Order"
                    cCounter.FkPlant = "1"
                End If
                If Session("Plant") = "Karawang" Then
                    cCounter.ModuleCounter = "Work Order"
                    cCounter.FkPlant = "2"
                End If

                If cCounter.RunningNumber(strErrorMessage) Then
                    strCodeWOCode = cCounter.Result
                Else
                    Throw New Exception(strErrorMessage)
                End If
                cProductionPlan.WorkOrderCodePlan = strCodeWOCode
            Else
                cProductionPlan.WorkOrderCodePlan = txtWOCode.Text
            End If

            cProductionPlan.Fk_MsCustomerPlan = hfCustomer.Value
            cProductionPlan.Fk_MsItemPlan = hfItemCode.Value
            If txtMaterialCode.Text = "" Then
                cProductionPlan.Fk_MsMaterialPlan = 0
            Else
                cProductionPlan.Fk_MsMaterialPlan = hfMaterialCode.Value
            End If
            cProductionPlan.StockPlan = lblStock.Text

            If ddlProductionPlanProcess.SelectedValue = "P1" Then
                cProductionPlan.QuantityPlan = lblQuantitySO.Text
            Else
                cProductionPlan.QuantityPlan = txtQuantity.Text
            End If

            If lblUomQuantity.Text = "" Then
                cProductionPlan.Fk_UomQuantityPlan = 0
            Else
                cProductionPlan.Fk_UomQuantityPlan = hfUomQuantity.Value
            End If
            cProductionPlan.Fk_MsToolingPlan = hfTooling.Value
            cProductionPlan.Fk_MsSteamChamberPlan = hfChamber.Value
            cProductionPlan.Fk_MsMachinePlan = hfMachine.Value
            cProductionPlan.CavityPlan = lblCavity.Text
            cProductionPlan.CycleTimePlan = lblCycleTime.Text
            cProductionPlan.ProdPlanStartDateTime = txtProdPlanStartDateTime.Text
            cProductionPlan.ProdPlanFinishDateTime = txtProdPlanEndDateTime.Text
            cProductionPlan.TotalTimePlan = FormatNumber(lblTotalTime.Text, 2)
            cProductionPlan.DeliveryDatePlan = lblDeliveryDate.Text
            cProductionPlan.RemarksPlan = txtRemarks.Text

            ''Status
            'If ddlProductionPlanProcess.SelectedValue = "P1" Then
            '    cProductionPlan.StatusPlan = "Not Done"
            'ElseIf ddlProductionPlanProcess.SelectedValue = "P2" Then
            '    cProductionPlan.StatusPlan = "Not Done"
            'ElseIf ddlProductionPlanProcess.SelectedValue = "P3" Then
            '    cProductionPlan.StatusPlan = "Done"
            'ElseIf ddlProductionPlanProcess.SelectedValue = "P4" Then
            '    cProductionPlan.StatusPlan = "Not Done"
            'ElseIf ddlProductionPlanProcess.SelectedValue = "P5" Then
            '    cProductionPlan.StatusPlan = "Not Done"
            'End If

            ''Status untuk Actual
            'If ddlProductionPlanProcess.SelectedValue = "P1" Then
            '    cProductionPlan.StatusPlanforActual = "Not Done"
            'ElseIf ddlProductionPlanProcess.SelectedValue = "P2" Then
            '    cProductionPlan.StatusPlanforActual = "Not Done"
            'ElseIf ddlProductionPlanProcess.SelectedValue = "P3" Then
            '    cProductionPlan.StatusPlanforActual = "Not Done"
            'ElseIf ddlProductionPlanProcess.SelectedValue = "P4" Then
            '    cProductionPlan.StatusPlanforActual = "Not Done"
            'ElseIf ddlProductionPlanProcess.SelectedValue = "P5" Then
            '    cProductionPlan.StatusPlanforActual = "Not Done"
            'End If

            cProductionPlan.PICByPlan = Session("UserPK")
            cProductionPlan.PICDatePlan = Date.Now
            If cProductionPlan.CheckConflicted(strErrorMessage) Then
                If cProductionPlan.ResultPlan = 0 Then

                    ''Status Disabled Edit
                    'If ddlProductionPlanProcess.SelectedValue = "P2" Then
                    '    cProductionPlan.EditProductionPlanStatus(strErrorMessage)
                    'ElseIf ddlProductionPlanProcess.SelectedValue = "P3" Then
                    '    cProductionPlan.EditProductionPlanStatus(strErrorMessage)
                    'ElseIf ddlProductionPlanProcess.SelectedValue = "P4" Then
                    '    cProductionPlan.EditProductionPlanStatus(strErrorMessage)
                    'ElseIf ddlProductionPlanProcess.SelectedValue = "P5" Then
                    '    cProductionPlan.EditProductionPlanStatus(strErrorMessage)
                    'End If

                    If cProductionPlan.CreateProductionPlan(strErrorMessage) Then

                        'Running Number untuk Production Plan
                        Dim constrPlan As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                        Dim conPlan As New SqlConnection(constrPlan)
                        Dim cmdPlan As New SqlCommand
                        conPlan.Open()
                        cmdPlan.CommandType = CommandType.Text

                        If Session("Plant") = "Bitung" Then
                            cmdPlan.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Production Plan' and Fk_Plant = 1 "
                        ElseIf Session("Plant") = "Karawang" Then
                            cmdPlan.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Production Plan' and Fk_Plant = 2 "
                        End If

                        cmdPlan.Connection = conPlan
                        cmdPlan.ExecuteNonQuery()
                        conPlan.Close()


                        'Running Number untuk WO
                        If ddlProductionPlanProcess.SelectedValue = "P1" Then
                            Dim constrWO As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                            Dim conWO As New SqlConnection(constrWO)
                            Dim cmdWO As New SqlCommand
                            conWO.Open()
                            cmdWO.CommandType = CommandType.Text


                            If Session("Plant") = "Bitung" Then
                                cmdWO.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Work Order' and Fk_Plant = 1 "
                            ElseIf Session("Plant") = "Karawang" Then
                                cmdWO.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Work Order' and Fk_Plant = 2 "
                            End If

                            cmdWO.Connection = conWO
                            cmdWO.ExecuteNonQuery()

                            conWO.Close()
                        End If

                        Dim cAuditTrail As New ClsMasterProduction
                        cAuditTrail.TypePlan = "Create New"
                        cAuditTrail.PICByPlan = Session("UserPK")
                        cAuditTrail.PICDatePlan = Date.Now
                        cAuditTrail.PagePlan = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                        cAuditTrail.DescriptionPlan = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cProductionPlan.ProductionPlanCode
                        If Not cAuditTrail.CreateActionTrailProductionPlan(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If
                        Response.Redirect("ProductionPlan_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Production Plan Start Date or Finish Date and Machine Conflicted.")
                End If
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtProdPlanStartDateTime_TextChanged(sender As Object, e As EventArgs) Handles txtProdPlanStartDateTime.TextChanged
        If ddlProductionPlanProcess.SelectedValue = "P1" And ddlProductionPlanType.SelectedValue = "EPS Shape Moulding" Or ddlProductionPlanType.SelectedValue = "EPP Shape Moulding" Or ddlProductionPlanType.SelectedValue = "EPS Craft" Or ddlProductionPlanType.SelectedValue = "EPP Craft" Then
            lblTotalTimeProd.Text = 2
            Dim Startdate As DateTime
            Dim EndDate As DateTime

            Startdate = CDate(txtProdPlanStartDateTime.Text)
            txtProdPlanEndDateTime.Text = Startdate + TimeSpan.FromHours(lblTotalTimeProd.Text)
            EndDate = CDate(txtProdPlanEndDateTime.Text)

            Dim intervalDayStartAndEnd As Decimal = DateDiff(DateInterval.Second, Startdate, EndDate)
            lblTotalTime.Text = intervalDayStartAndEnd / 3600
            lblTotalTime.Text = FormatNumber(lblTotalTime.Text, 2)

            txtProdPlanStartDateTime.Text = CDate(txtProdPlanStartDateTime.Text).ToString("dd-MMM-yyyy HH:mm:ss")
            txtProdPlanEndDateTime.Text = CDate(txtProdPlanEndDateTime.Text).ToString("dd-MMM-yyyy HH:mm:ss")
        Else
            Dim Startdate As DateTime
            Dim EndDate As DateTime

            Startdate = CDate(txtProdPlanStartDateTime.Text)
            EndDate = CDate(txtProdPlanEndDateTime.Text)
            'EndDate = Startdate + TimeSpan.FromSeconds(CDec(lblTotalTimeProd.Text))

            Dim intervalDayStartAndEnd As Decimal = DateDiff(DateInterval.Second, Startdate, EndDate)
            lblTotalTime.Text = intervalDayStartAndEnd / 3600
            lblTotalTime.Text = FormatNumber(lblTotalTime.Text, 2)
        End If
    End Sub

    Protected Sub txtProdPlanEndDateTime_TextChanged(sender As Object, e As EventArgs) Handles txtProdPlanEndDateTime.TextChanged
        Dim Startdate As DateTime
        Dim EndDate As DateTime

        Startdate = CDate(txtProdPlanStartDateTime.Text)
        EndDate = CDate(txtProdPlanEndDateTime.Text)
        'EndDate = Startdate + TimeSpan.FromSeconds(CDec(lblTotalTimeProd.Text))

        Dim intervalDayStartAndEnd As Decimal = DateDiff(DateInterval.Second, Startdate, EndDate)
        lblTotalTime.Text = intervalDayStartAndEnd / 3600
        lblTotalTime.Text = FormatNumber(lblTotalTime.Text, 2)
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
            lblQuantitySO.Text = cSales.QuantityPPIC
            lblQuantityMaxSO.Text = CInt(lblQuantitySO.Text) + (CInt(lblQuantitySO.Text) * (10 / 100))
            hfUomQuantity.Value = cSales.Fk_UomQuantityPPIC
            lblUomQuantity.Text = cSales.UomQuantityPPIC

            hfTooling.Value = cSales.Pk_MsToolingPPIC
            txtTooling.Text = cSales.ToolingNamePPIC

            If ddlProductionPlanType.SelectedValue = "EPS Block Moulding" Then
                lblCavity.Text = 1
            Else
                lblCavity.Text = cSales.CavityPPIC
            End If
            lblDeliveryDate.Text = cSales.DeliveryDatePPIC.ToString("dd-MMM-yyyy")

            txtQuantity.Enabled = False
            QuantityInfo.Visible = True
            lblQuantityFromSO.Visible = True
            lblQuantitySO.Visible = True
            lblQuantityMaxFromSO.Visible = True
            lblQuantityMaxSO.Visible = True

            'txtTooling.Enabled = True
            'btnBrowseTooling.Visible = True
            'txtChamber.Enabled = True
            'btnBrowseChamber.Visible = True
            'txtMachine.Enabled = True
            'btnBrowseMachine.Visible = True

            'txtProdPlanStartDate.Enabled = True
            'tsProdStartTime.ReadOnly = False
            'txtProdPlanEndDate.Enabled = True
            'tsProdEndTime.ReadOnly = False
            'btnGetTotalTime.Visible = True
            'btnReset.Visible = False
            'lblNotif.Visible = True

            txtRemarks.Enabled = True
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub

    Protected Sub txtWOCode_TextChanged(sender As Object, e As EventArgs) Handles txtWOCode.TextChanged

        Dim cProductionPlan As New ClsMasterProduction
        cProductionPlan.WorkOrderCodePlan = txtWOCode.Text
        If cProductionPlan.RetrieveProductionPlanByPkWO(strErrorMessage) Then
            hfSalesOrder.Value = cProductionPlan.Fk_TrSalesOrderPlan
            txtSalesOrder.Text = cProductionPlan.SalesOrderCodePlan
            txtWOCode.Text = cProductionPlan.WorkOrderCodePlan
            hfCustomer.Value = cProductionPlan.Fk_MsCustomerPlan
            lblCustomer.Text = cProductionPlan.CustomerNamePlan
            hfItemCode.Value = cProductionPlan.Fk_MsItemPlan
            Session("FkItemParent") = hfItemCode.Value

            lblItemCode.Text = cProductionPlan.ItemCodePlan
            lblItemName.Text = cProductionPlan.ItemNamePlan
            'hfMaterialCode.Value = cProductionPlan.Fk_MsMaterialPlan

            'If hfMaterialCode.Value = 0 Then
            '    lblMaterialName.Text = "[Material Name]"
            '    lblGrade.Text = "[Grade]"
            'Else
            '    txtMaterialCode.Text = cProductionPlan.MaterialCodePlan
            '    lblMaterialName.Text = cProductionPlan.MaterialNamePlan
            '    lblGrade.Text = cProductionPlan.MaterialGradePlan
            'End If

            lblStock.Text = cProductionPlan.StockPlan

            If cProductionPlan.RetrieveProductionPlanByPkRemainingQuantity(strErrorMessage) Then
                lblQuantityP1.Text = cProductionPlan.QuantityRemaining
            End If

            hfUomQuantity.Value = cProductionPlan.Fk_UomQuantityPlan
            lblUomQuantity.Text = cProductionPlan.UomQuantityPlan
            hfTooling.Value = cProductionPlan.Fk_MsToolingPlan
            txtTooling.Text = cProductionPlan.ToolingPlan
            hfChamber.Value = cProductionPlan.Fk_MsSteamChamberPlan
            txtChamber.Text = cProductionPlan.SteamChamberPlan
            hfMachine.Value = cProductionPlan.Fk_MsMachinePlan
            txtMachine.Text = cProductionPlan.MachinePlan
            lblCavity.Text = cProductionPlan.CavityPlan
            lblDeliveryDate.Text = cProductionPlan.DeliveryDatePlan.ToString("dd-MMM-yyyy")

            'Start Date dari End Date Proses sebelum nya
            'txtProdPlanStartDate.Text = cProductionPlan.ProdPlanFinishDateTime.ToString("dd-MMM-yyyy")
            'tsProdStartTime.Hour = cProductionPlan.ProdPlanFinishDateTime.ToString("HH")
            'tsProdStartTime.Minute = cProductionPlan.ProdPlanFinishDateTime.ToString("mm")
            'tsProdStartTime.Second = cProductionPlan.ProdPlanFinishDateTime.ToString("ss")

            'Field 
            If ddlProductionPlanProcess.SelectedValue = "P2" Then
                txtQuantity.Enabled = True
                QuantityInfo.Visible = True
                lblQuantityFromP1.Visible = True
                lblQuantityP1.Visible = True

                txtMaterialCode.Enabled = True
                btnBrowseMaterialCode.Visible = True
                txtTooling.Enabled = True
                btnBrowseTooling.Visible = True
                txtChamber.Enabled = True
                btnBrowseChamber.Visible = True
                txtMachine.Enabled = True
                btnBrowseMachine.Visible = True

                'txtProdPlanStartDate.Enabled = False
                'tsProdStartTime.ReadOnly = True
                'txtProdPlanEndDate.Enabled = False
                'tsProdEndTime.ReadOnly = True
                'btnGetTotalTime.Visible = True
                'btnReset.Visible = False
                'lblNotif.Visible = True

                txtRemarks.Enabled = True
            Else
                txtQuantity.Enabled = False
                QuantityInfo.Visible = False

                txtMaterialCode.Enabled = False
                btnBrowseMaterialCode.Visible = False
                txtTooling.Enabled = False
                btnBrowseTooling.Visible = False
                txtChamber.Enabled = False
                btnBrowseChamber.Visible = False
                txtMachine.Enabled = False
                btnBrowseMachine.Visible = False

                'txtProdPlanStartDate.Enabled = False
                'tsProdStartTime.ReadOnly = True
                'txtProdPlanEndDate.Enabled = True
                'tsProdEndTime.ReadOnly = False
                'btnGetTotalTime.Visible = True
                'btnReset.Visible = False
                'lblNotif.Visible = True

                txtRemarks.Enabled = True
            End If

        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub

    Protected Sub txtMaterialCode_TextChanged(sender As Object, e As EventArgs) Handles txtMaterialCode.TextChanged
        Dim cMaterial As New ClsNPD
        cMaterial.Pk_MsMaterial = hfMaterialCode.Value
        If cMaterial.RetrieveMaterialPPICbypk(strErrorMessage) Then
            lblMaterialName.Text = cMaterial.MaterialNamePPIC
            lblGrade.Text = cMaterial.DensityPPIC
            lblCycleTime.Text = cMaterial.CycleTimePPIC
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub

    Protected Sub ddlProductionPlanProcess_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlProductionPlanProcess.SelectedIndexChanged

        Session("Process") = ddlProductionPlanProcess.SelectedValue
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

        If ddlProductionPlanProcess.SelectedValue = "P2" Then
            Session("Process") = "('P1','P4','P5')"
        ElseIf ddlProductionPlanProcess.SelectedValue = "P3" Then
            Session("Process") = "('P2')"
        ElseIf ddlProductionPlanProcess.SelectedValue = "P4" Then
            Session("Process") = "('P2')"
        ElseIf ddlProductionPlanProcess.SelectedValue = "P5" Then
            Session("Process") = "('P2')"
        End If

        If ddlProductionPlanType.SelectedValue = "EPS Block Moulding" Then
            ddlProductionPlanProcess.SelectedValue = "P2"
            ddlProductionPlanProcess.Enabled = False
        Else
            ddlProductionPlanProcess.Enabled = True
        End If

        If ddlProductionPlanProcess.SelectedValue = "P1" Then
            txtSalesOrder.Enabled = True
            btnBrowseSalesOrder.Visible = True
            WOCode.Visible = True
            WOCodeP2toP5.Visible = False
            txtWOCode.Enabled = False
            btnBrowseWOCode.Visible = False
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
            txtTooling.Enabled = False
            btnBrowseTooling.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            TotalTimeProd.Visible = False
            txtRemarks.Enabled = False

            'txtProdPlanStartDate.Enabled = False
            'tsProdStartTime.ReadOnly = True
            'txtProdPlanEndDate.Enabled = False
            'tsProdEndTime.ReadOnly = True
            'btnGetTotalTime.Visible = False
            'btnReset.Visible = False
            'lblNotif.Visible = False

            hfSalesOrder.Value = 0
            txtSalesOrder.Text = ""
            txtWOCode.Text = ""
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
            hfTooling.Value = 0
            txtTooling.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            lblCavity.Text = 0
            lblCycleTime.Text = 0
            lblTotalTime.Text = 0
            lblDeliveryDate.Text = "[Delivery Date]"
            txtRemarks.Text = ""

        ElseIf ddlProductionPlanProcess.SelectedValue = "P2" And ddlProductionPlanType.SelectedValue = "EPS Shape Moulding" Then
            txtSalesOrder.Enabled = False
            btnBrowseSalesOrder.Visible = False
            WOCode.Visible = False
            WOCodeP2toP5.Visible = True
            txtWOCode.Enabled = True
            btnBrowseWOCode.Visible = True
            Condition.Visible = False
            MaterialCode.Visible = True
            MaterialName.Visible = True
            MaterialGrade.Visible = True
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
            txtTooling.Enabled = False
            btnBrowseTooling.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            TotalTimeProd.Visible = True
            txtRemarks.Enabled = False

            'txtProdPlanStartDate.Enabled = False
            'tsProdStartTime.ReadOnly = True
            'txtProdPlanEndDate.Enabled = False
            'tsProdEndTime.ReadOnly = True
            'btnGetTotalTime.Visible = False
            'btnReset.Visible = False
            'lblNotif.Visible = False

            hfSalesOrder.Value = 0
            txtSalesOrder.Text = ""
            txtWOCode.Text = ""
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
            hfTooling.Value = 0
            txtTooling.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            lblCavity.Text = 0
            lblCycleTime.Text = 0
            lblTotalTime.Text = 0
            lblDeliveryDate.Text = "[Delivery Date]"
            txtRemarks.Text = ""

        ElseIf ddlProductionPlanProcess.SelectedValue = "P2" And ddlProductionPlanType.SelectedValue = "EPP Shape Moulding" Then
            txtSalesOrder.Enabled = False
            btnBrowseSalesOrder.Visible = False
            WOCode.Visible = False
            WOCodeP2toP5.Visible = True
            txtWOCode.Enabled = True
            btnBrowseWOCode.Visible = True
            Condition.Visible = False
            MaterialCode.Visible = True
            MaterialName.Visible = True
            MaterialGrade.Visible = True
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
            txtTooling.Enabled = False
            btnBrowseTooling.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            TotalTimeProd.Visible = True
            txtRemarks.Enabled = False

            'txtProdPlanStartDate.Enabled = False
            'tsProdStartTime.ReadOnly = True
            'txtProdPlanEndDate.Enabled = False
            'tsProdEndTime.ReadOnly = True
            'btnGetTotalTime.Visible = False
            'btnReset.Visible = False
            'lblNotif.Visible = False

            hfSalesOrder.Value = 0
            txtSalesOrder.Text = ""
            txtWOCode.Text = ""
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
            hfTooling.Value = 0
            txtTooling.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            lblCavity.Text = 0
            lblCycleTime.Text = 0
            lblTotalTime.Text = 0
            lblDeliveryDate.Text = "[Delivery Date]"
            txtRemarks.Text = ""


        ElseIf ddlProductionPlanProcess.SelectedValue = "P2" And ddlProductionPlanType.SelectedValue = "EPS Block Moulding" Then
            txtSalesOrder.Enabled = True
            btnBrowseSalesOrder.Visible = True
            WOCode.Visible = True
            WOCodeP2toP5.Visible = False
            txtWOCode.Enabled = False
            btnBrowseWOCode.Visible = False
            Condition.Visible = False
            MaterialCode.Visible = True
            MaterialName.Visible = True
            MaterialGrade.Visible = True
            txtMaterialCode.Enabled = True
            btnBrowseMaterialCode.Visible = True
            txtQuantity.Enabled = False
            QuantityInfo.Visible = False
            lblQuantityFromP1.Visible = False
            lblQuantityP1.Visible = False
            lblQuantityFromSO.Visible = False
            lblQuantitySO.Visible = False
            lblQuantityMaxFromSO.Visible = False
            lblQuantityMaxSO.Visible = False
            txtTooling.Enabled = False
            btnBrowseTooling.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            TotalTimeProd.Visible = False
            txtRemarks.Enabled = False

            'txtProdPlanStartDate.Enabled = False
            'tsProdStartTime.ReadOnly = True
            'txtProdPlanEndDate.Enabled = False
            'tsProdEndTime.ReadOnly = True
            'btnGetTotalTime.Visible = False
            'btnReset.Visible = False
            'lblNotif.Visible = False

            hfSalesOrder.Value = 0
            txtSalesOrder.Text = ""
            txtWOCode.Text = ""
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
            hfTooling.Value = 0
            txtTooling.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            lblCavity.Text = 0
            lblCycleTime.Text = 0
            lblTotalTime.Text = 0
            lblDeliveryDate.Text = "[Delivery Date]"
            txtRemarks.Text = ""

        ElseIf ddlProductionPlanProcess.SelectedValue = "P2" And ddlProductionPlanType.SelectedValue = "EPS Craft" Then
            txtSalesOrder.Enabled = False
            btnBrowseSalesOrder.Visible = False
            WOCode.Visible = False
            WOCodeP2toP5.Visible = True
            txtWOCode.Enabled = True
            btnBrowseWOCode.Visible = True
            Condition.Visible = False
            MaterialCode.Visible = True
            MaterialName.Visible = True
            MaterialGrade.Visible = True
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
            txtTooling.Enabled = False
            btnBrowseTooling.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            TotalTimeProd.Visible = True
            txtRemarks.Enabled = False

            'txtProdPlanStartDate.Enabled = False
            'tsProdStartTime.ReadOnly = True
            'txtProdPlanEndDate.Enabled = False
            'tsProdEndTime.ReadOnly = True
            'btnGetTotalTime.Visible = False
            'btnReset.Visible = False
            'lblNotif.Visible = False

            hfSalesOrder.Value = 0
            txtSalesOrder.Text = ""
            txtWOCode.Text = ""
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
            hfTooling.Value = 0
            txtTooling.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            lblCavity.Text = 0
            lblCycleTime.Text = 0
            lblTotalTime.Text = 0
            lblDeliveryDate.Text = "[Delivery Date]"
            txtRemarks.Text = ""

        ElseIf ddlProductionPlanProcess.SelectedValue = "P2" And ddlProductionPlanType.SelectedValue = "EPP Craft" Then
            txtSalesOrder.Enabled = False
            btnBrowseSalesOrder.Visible = False
            WOCode.Visible = False
            WOCodeP2toP5.Visible = True
            txtWOCode.Enabled = True
            btnBrowseWOCode.Visible = True
            Condition.Visible = False
            MaterialCode.Visible = True
            MaterialName.Visible = True
            MaterialGrade.Visible = True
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
            txtTooling.Enabled = False
            btnBrowseTooling.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            TotalTimeProd.Visible = True
            txtRemarks.Enabled = False

            'txtProdPlanStartDate.Enabled = False
            'tsProdStartTime.ReadOnly = True
            'txtProdPlanEndDate.Enabled = False
            'tsProdEndTime.ReadOnly = True
            'btnGetTotalTime.Visible = False
            'btnReset.Visible = False
            'lblNotif.Visible = False

            hfSalesOrder.Value = 0
            txtSalesOrder.Text = ""
            txtWOCode.Text = ""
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
            hfTooling.Value = 0
            txtTooling.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            lblCavity.Text = 0
            lblCycleTime.Text = 0
            lblTotalTime.Text = 0
            lblDeliveryDate.Text = "[Delivery Date]"
            txtRemarks.Text = ""

        ElseIf ddlProductionPlanProcess.SelectedValue = "P3" Then
            txtSalesOrder.Enabled = False
            btnBrowseSalesOrder.Visible = False
            WOCode.Visible = False
            WOCodeP2toP5.Visible = True
            txtWOCode.Enabled = True
            btnBrowseWOCode.Visible = True
            Condition.Visible = False
            MaterialCode.Visible = True
            MaterialName.Visible = True
            MaterialGrade.Visible = True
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
            txtTooling.Enabled = False
            btnBrowseTooling.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            TotalTimeProd.Visible = False
            txtRemarks.Enabled = False

            'txtProdPlanStartDate.Enabled = False
            'tsProdStartTime.ReadOnly = True
            'txtProdPlanEndDate.Enabled = False
            'tsProdEndTime.ReadOnly = True
            'btnGetTotalTime.Visible = False
            'btnReset.Visible = False
            'lblNotif.Visible = False

            hfSalesOrder.Value = 0
            txtSalesOrder.Text = ""
            txtWOCode.Text = ""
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
            hfTooling.Value = 0
            txtTooling.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            lblCavity.Text = 0
            lblCycleTime.Text = 0
            lblTotalTime.Text = 0
            lblDeliveryDate.Text = "[Delivery Date]"
            txtRemarks.Text = ""

        ElseIf ddlProductionPlanProcess.SelectedValue = "P4" Then
            txtSalesOrder.Enabled = False
            btnBrowseSalesOrder.Visible = False
            WOCode.Visible = False
            WOCodeP2toP5.Visible = True
            txtWOCode.Enabled = True
            btnBrowseWOCode.Visible = True
            Condition.Visible = True
            MaterialCode.Visible = True
            MaterialName.Visible = True
            MaterialGrade.Visible = True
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
            txtTooling.Enabled = False
            btnBrowseTooling.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            TotalTimeProd.Visible = False
            txtRemarks.Enabled = False

            'txtProdPlanStartDate.Enabled = False
            'tsProdStartTime.ReadOnly = True
            'txtProdPlanEndDate.Enabled = False
            'tsProdEndTime.ReadOnly = True
            'btnGetTotalTime.Visible = False
            'btnReset.Visible = False
            'lblNotif.Visible = False

            hfSalesOrder.Value = 0
            txtSalesOrder.Text = ""
            txtWOCode.Text = ""
            hfCustomer.Value = 0
            lblCustomer.Text = "[Customer Name]"
            hfItemCode.Value = 0
            lblItemCode.Text = "[FG Code]"
            lblItemName.Text = "[FG Name]"
            lblCondition.Text = "STOP"
            hfMaterialCode.Value = 0
            txtMaterialCode.Text = ""
            lblStock.Text = 0
            txtQuantity.Text = 0
            lblQuantityP1.Text = 0
            lblQuantitySO.Text = 0
            lblQuantityMaxSO.Text = 0
            hfUomQuantity.Value = 0
            lblUomQuantity.Text = "[UOM]"
            hfTooling.Value = 0
            txtTooling.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            lblCavity.Text = 0
            lblCycleTime.Text = 0
            lblTotalTime.Text = 0
            lblDeliveryDate.Text = "[Delivery Date]"
            txtRemarks.Text = ""

        ElseIf ddlProductionPlanProcess.SelectedValue = "P5" Then
            txtSalesOrder.Enabled = False
            btnBrowseSalesOrder.Visible = False
            WOCode.Visible = False
            WOCodeP2toP5.Visible = True
            txtWOCode.Enabled = True
            btnBrowseWOCode.Visible = True
            Condition.Visible = True
            MaterialCode.Visible = True
            MaterialName.Visible = True
            MaterialGrade.Visible = True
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
            txtTooling.Enabled = False
            btnBrowseTooling.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            TotalTimeProd.Visible = False
            txtRemarks.Enabled = False

            'txtProdPlanStartDate.Enabled = False
            'tsProdStartTime.ReadOnly = True
            'txtProdPlanEndDate.Enabled = False
            'tsProdEndTime.ReadOnly = True
            'btnGetTotalTime.Visible = False
            'btnReset.Visible = False
            'lblNotif.Visible = False

            hfSalesOrder.Value = 0
            txtSalesOrder.Text = ""
            txtWOCode.Text = ""
            hfCustomer.Value = 0
            lblCustomer.Text = "[Customer Name]"
            hfItemCode.Value = 0
            lblItemCode.Text = "[FG Code]"
            lblItemName.Text = "[FG Name]"
            lblCondition.Text = "SERVICE"
            hfMaterialCode.Value = 0
            txtMaterialCode.Text = ""
            lblStock.Text = 0
            txtQuantity.Text = 0
            lblQuantityP1.Text = 0
            lblQuantitySO.Text = 0
            lblQuantityMaxSO.Text = 0
            hfUomQuantity.Value = 0
            lblUomQuantity.Text = "[UOM]"
            hfTooling.Value = 0
            txtTooling.Text = ""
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

    Protected Sub ddlProductionPlanType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlProductionPlanType.SelectedIndexChanged
        Session("Process") = ddlProductionPlanProcess.SelectedValue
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

        If ddlProductionPlanProcess.SelectedValue = "P2" Then
            Session("Process") = "('P1','P4','P5')"
        ElseIf ddlProductionPlanProcess.SelectedValue = "P3" Then
            Session("Process") = "('P2')"
        ElseIf ddlProductionPlanProcess.SelectedValue = "P4" Then
            Session("Process") = "('P2')"
        ElseIf ddlProductionPlanProcess.SelectedValue = "P5" Then
            Session("Process") = "('P2')"
        End If

        If ddlProductionPlanType.SelectedValue = "EPS Block Moulding" Then
            ddlProductionPlanProcess.SelectedValue = "P2"
            ddlProductionPlanProcess.Enabled = False
        Else
            ddlProductionPlanProcess.Enabled = True
        End If

        If ddlProductionPlanProcess.SelectedValue = "P1" Then
            txtSalesOrder.Enabled = True
            btnBrowseSalesOrder.Visible = True
            WOCode.Visible = True
            WOCodeP2toP5.Visible = False
            txtWOCode.Enabled = False
            btnBrowseWOCode.Visible = False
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
            txtTooling.Enabled = False
            btnBrowseTooling.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            TotalTimeProd.Visible = False
            txtRemarks.Enabled = False

            'txtProdPlanStartDate.Enabled = False
            'tsProdStartTime.ReadOnly = True
            'txtProdPlanEndDate.Enabled = False
            'tsProdEndTime.ReadOnly = True
            'btnGetTotalTime.Visible = False
            'btnReset.Visible = False
            'lblNotif.Visible = False

            hfSalesOrder.Value = 0
            txtSalesOrder.Text = ""
            txtWOCode.Text = ""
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
            hfTooling.Value = 0
            txtTooling.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            lblCavity.Text = 0
            lblCycleTime.Text = 0
            lblTotalTime.Text = 0
            lblDeliveryDate.Text = "[Delivery Date]"
            txtRemarks.Text = ""

        ElseIf ddlProductionPlanProcess.SelectedValue = "P2" And ddlProductionPlanType.SelectedValue = "EPS Shape Moulding" Then
            txtSalesOrder.Enabled = False
            btnBrowseSalesOrder.Visible = False
            WOCode.Visible = False
            WOCodeP2toP5.Visible = True
            txtWOCode.Enabled = True
            btnBrowseWOCode.Visible = True
            Condition.Visible = False
            MaterialCode.Visible = True
            MaterialName.Visible = True
            MaterialGrade.Visible = True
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
            txtTooling.Enabled = False
            btnBrowseTooling.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            TotalTimeProd.Visible = True
            txtRemarks.Enabled = False

            'txtProdPlanStartDate.Enabled = False
            'tsProdStartTime.ReadOnly = True
            'txtProdPlanEndDate.Enabled = False
            'tsProdEndTime.ReadOnly = True
            'btnGetTotalTime.Visible = False
            'btnReset.Visible = False
            'lblNotif.Visible = False

            hfSalesOrder.Value = 0
            txtSalesOrder.Text = ""
            txtWOCode.Text = ""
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
            hfTooling.Value = 0
            txtTooling.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            lblCavity.Text = 0
            lblCycleTime.Text = 0
            lblTotalTime.Text = 0
            lblDeliveryDate.Text = "[Delivery Date]"
            txtRemarks.Text = ""

        ElseIf ddlProductionPlanProcess.SelectedValue = "P2" And ddlProductionPlanType.SelectedValue = "EPP Shape Moulding" Then
            txtSalesOrder.Enabled = False
            btnBrowseSalesOrder.Visible = False
            WOCode.Visible = False
            WOCodeP2toP5.Visible = True
            txtWOCode.Enabled = True
            btnBrowseWOCode.Visible = True
            Condition.Visible = False
            MaterialCode.Visible = True
            MaterialName.Visible = True
            MaterialGrade.Visible = True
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
            txtTooling.Enabled = False
            btnBrowseTooling.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            TotalTimeProd.Visible = True
            txtRemarks.Enabled = False

            'txtProdPlanStartDate.Enabled = False
            'tsProdStartTime.ReadOnly = True
            'txtProdPlanEndDate.Enabled = False
            'tsProdEndTime.ReadOnly = True
            'btnGetTotalTime.Visible = False
            'btnReset.Visible = False
            'lblNotif.Visible = False

            hfSalesOrder.Value = 0
            txtSalesOrder.Text = ""
            txtWOCode.Text = ""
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
            hfTooling.Value = 0
            txtTooling.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            lblCavity.Text = 0
            lblCycleTime.Text = 0
            lblTotalTime.Text = 0
            lblDeliveryDate.Text = "[Delivery Date]"
            txtRemarks.Text = ""


        ElseIf ddlProductionPlanProcess.SelectedValue = "P2" And ddlProductionPlanType.SelectedValue = "EPS Block Moulding" Then
            txtSalesOrder.Enabled = True
            btnBrowseSalesOrder.Visible = True
            WOCode.Visible = True
            WOCodeP2toP5.Visible = False
            txtWOCode.Enabled = False
            btnBrowseWOCode.Visible = False
            Condition.Visible = False
            MaterialCode.Visible = True
            MaterialName.Visible = True
            MaterialGrade.Visible = True
            txtMaterialCode.Enabled = True
            btnBrowseMaterialCode.Visible = True
            txtQuantity.Enabled = False
            QuantityInfo.Visible = False
            lblQuantityFromP1.Visible = False
            lblQuantityP1.Visible = False
            lblQuantityFromSO.Visible = False
            lblQuantitySO.Visible = False
            lblQuantityMaxFromSO.Visible = False
            lblQuantityMaxSO.Visible = False
            txtTooling.Enabled = False
            btnBrowseTooling.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            TotalTimeProd.Visible = False
            txtRemarks.Enabled = False

            'txtProdPlanStartDate.Enabled = False
            'tsProdStartTime.ReadOnly = True
            'txtProdPlanEndDate.Enabled = False
            'tsProdEndTime.ReadOnly = True
            'btnGetTotalTime.Visible = False
            'btnReset.Visible = False
            'lblNotif.Visible = False

            hfSalesOrder.Value = 0
            txtSalesOrder.Text = ""
            txtWOCode.Text = ""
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
            hfTooling.Value = 0
            txtTooling.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            lblCavity.Text = 0
            lblCycleTime.Text = 0
            lblTotalTime.Text = 0
            lblDeliveryDate.Text = "[Delivery Date]"
            txtRemarks.Text = ""

        ElseIf ddlProductionPlanProcess.SelectedValue = "P2" And ddlProductionPlanType.SelectedValue = "EPS Craft" Then
            txtSalesOrder.Enabled = False
            btnBrowseSalesOrder.Visible = False
            WOCode.Visible = False
            WOCodeP2toP5.Visible = True
            txtWOCode.Enabled = True
            btnBrowseWOCode.Visible = True
            Condition.Visible = False
            MaterialCode.Visible = True
            MaterialName.Visible = True
            MaterialGrade.Visible = True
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
            txtTooling.Enabled = False
            btnBrowseTooling.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            TotalTimeProd.Visible = True
            txtRemarks.Enabled = False

            'txtProdPlanStartDate.Enabled = False
            'tsProdStartTime.ReadOnly = True
            'txtProdPlanEndDate.Enabled = False
            'tsProdEndTime.ReadOnly = True
            'btnGetTotalTime.Visible = False
            'btnReset.Visible = False
            'lblNotif.Visible = False

            hfSalesOrder.Value = 0
            txtSalesOrder.Text = ""
            txtWOCode.Text = ""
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
            hfTooling.Value = 0
            txtTooling.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            lblCavity.Text = 0
            lblCycleTime.Text = 0
            lblTotalTime.Text = 0
            lblDeliveryDate.Text = "[Delivery Date]"
            txtRemarks.Text = ""

        ElseIf ddlProductionPlanProcess.SelectedValue = "P2" And ddlProductionPlanType.SelectedValue = "EPP Craft" Then
            txtSalesOrder.Enabled = False
            btnBrowseSalesOrder.Visible = False
            WOCode.Visible = False
            WOCodeP2toP5.Visible = True
            txtWOCode.Enabled = True
            btnBrowseWOCode.Visible = True
            Condition.Visible = False
            MaterialCode.Visible = True
            MaterialName.Visible = True
            MaterialGrade.Visible = True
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
            txtTooling.Enabled = False
            btnBrowseTooling.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            TotalTimeProd.Visible = True
            txtRemarks.Enabled = False

            'txtProdPlanStartDate.Enabled = False
            'tsProdStartTime.ReadOnly = True
            'txtProdPlanEndDate.Enabled = False
            'tsProdEndTime.ReadOnly = True
            'btnGetTotalTime.Visible = False
            'btnReset.Visible = False
            'lblNotif.Visible = False

            hfSalesOrder.Value = 0
            txtSalesOrder.Text = ""
            txtWOCode.Text = ""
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
            hfTooling.Value = 0
            txtTooling.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            lblCavity.Text = 0
            lblCycleTime.Text = 0
            lblTotalTime.Text = 0
            lblDeliveryDate.Text = "[Delivery Date]"
            txtRemarks.Text = ""

        ElseIf ddlProductionPlanProcess.SelectedValue = "P3" Then
            txtSalesOrder.Enabled = False
            btnBrowseSalesOrder.Visible = False
            WOCode.Visible = False
            WOCodeP2toP5.Visible = True
            txtWOCode.Enabled = True
            btnBrowseWOCode.Visible = True
            Condition.Visible = False
            MaterialCode.Visible = True
            MaterialName.Visible = True
            MaterialGrade.Visible = True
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
            txtTooling.Enabled = False
            btnBrowseTooling.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            TotalTimeProd.Visible = False
            txtRemarks.Enabled = False

            'txtProdPlanStartDate.Enabled = False
            'tsProdStartTime.ReadOnly = True
            'txtProdPlanEndDate.Enabled = False
            'tsProdEndTime.ReadOnly = True
            'btnGetTotalTime.Visible = False
            'btnReset.Visible = False
            'lblNotif.Visible = False

            hfSalesOrder.Value = 0
            txtSalesOrder.Text = ""
            txtWOCode.Text = ""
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
            hfTooling.Value = 0
            txtTooling.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            lblCavity.Text = 0
            lblCycleTime.Text = 0
            lblTotalTime.Text = 0
            lblDeliveryDate.Text = "[Delivery Date]"
            txtRemarks.Text = ""

        ElseIf ddlProductionPlanProcess.SelectedValue = "P4" Then
            txtSalesOrder.Enabled = False
            btnBrowseSalesOrder.Visible = False
            WOCode.Visible = False
            WOCodeP2toP5.Visible = True
            txtWOCode.Enabled = True
            btnBrowseWOCode.Visible = True
            Condition.Visible = True
            MaterialCode.Visible = True
            MaterialName.Visible = True
            MaterialGrade.Visible = True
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
            txtTooling.Enabled = False
            btnBrowseTooling.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            TotalTimeProd.Visible = False
            txtRemarks.Enabled = False

            'txtProdPlanStartDate.Enabled = False
            'tsProdStartTime.ReadOnly = True
            'txtProdPlanEndDate.Enabled = False
            'tsProdEndTime.ReadOnly = True
            'btnGetTotalTime.Visible = False
            'btnReset.Visible = False
            'lblNotif.Visible = False

            hfSalesOrder.Value = 0
            txtSalesOrder.Text = ""
            txtWOCode.Text = ""
            hfCustomer.Value = 0
            lblCustomer.Text = "[Customer Name]"
            hfItemCode.Value = 0
            lblItemCode.Text = "[FG Code]"
            lblItemName.Text = "[FG Name]"
            lblCondition.Text = "STOP"
            hfMaterialCode.Value = 0
            txtMaterialCode.Text = ""
            lblStock.Text = 0
            txtQuantity.Text = 0
            lblQuantityP1.Text = 0
            lblQuantitySO.Text = 0
            lblQuantityMaxSO.Text = 0
            hfUomQuantity.Value = 0
            lblUomQuantity.Text = "[UOM]"
            hfTooling.Value = 0
            txtTooling.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            lblCavity.Text = 0
            lblCycleTime.Text = 0
            lblTotalTime.Text = 0
            lblDeliveryDate.Text = "[Delivery Date]"
            txtRemarks.Text = ""

        ElseIf ddlProductionPlanProcess.SelectedValue = "P5" Then
            txtSalesOrder.Enabled = False
            btnBrowseSalesOrder.Visible = False
            WOCode.Visible = False
            WOCodeP2toP5.Visible = True
            txtWOCode.Enabled = True
            btnBrowseWOCode.Visible = True
            Condition.Visible = True
            MaterialCode.Visible = True
            MaterialName.Visible = True
            MaterialGrade.Visible = True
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
            txtTooling.Enabled = False
            btnBrowseTooling.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            TotalTimeProd.Visible = False
            txtRemarks.Enabled = False

            'txtProdPlanStartDate.Enabled = False
            'tsProdStartTime.ReadOnly = True
            'txtProdPlanEndDate.Enabled = False
            'tsProdEndTime.ReadOnly = True
            'btnGetTotalTime.Visible = False
            'btnReset.Visible = False
            'lblNotif.Visible = False

            hfSalesOrder.Value = 0
            txtSalesOrder.Text = ""
            txtWOCode.Text = ""
            hfCustomer.Value = 0
            lblCustomer.Text = "[Customer Name]"
            hfItemCode.Value = 0
            lblItemCode.Text = "[FG Code]"
            lblItemName.Text = "[FG Name]"
            lblCondition.Text = "SERVICE"
            hfMaterialCode.Value = 0
            txtMaterialCode.Text = ""
            lblStock.Text = 0
            txtQuantity.Text = 0
            lblQuantityP1.Text = 0
            lblQuantitySO.Text = 0
            lblQuantityMaxSO.Text = 0
            hfUomQuantity.Value = 0
            lblUomQuantity.Text = "[UOM]"
            hfTooling.Value = 0
            txtTooling.Text = ""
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


        If ddlProductionPlanProcess.SelectedValue = "P2" And ddlProductionPlanType.SelectedValue = "EPS Shape Moulding" Or ddlProductionPlanType.SelectedValue = "EPP Shape Moulding" Or ddlProductionPlanType.SelectedValue = "EPS Craft" Or ddlProductionPlanType.SelectedValue = "EPP Craft" Then
            lblTotalTimeProd.Text = (CInt(txtQuantity.Text) / CInt(lblCavity.Text)) * CInt(lblCycleTime.Text)
            'Rumus Dapetin End Date untuk P2
            'Dim Startdate As DateTime
            'Dim EndDate As DateTime

            'Startdate = CDate(txtProdPlanStartDate.Text & " " & tsProdStartTime.Hour & ":" & tsProdStartTime.Minute & ":" & tsProdStartTime.Second)
            'EndDate = CDate(txtProdPlanEndDate.Text & " " & tsProdEndTime.Hour & ":" & tsProdEndTime.Minute & ":" & tsProdEndTime.Second)
            'EndDate = Startdate + TimeSpan.FromSeconds(lblTotalTimeProd.Text)

            'txtProdPlanEndDate.Text = EndDate.ToString("dd-MMM-yyyy")
            'tsProdEndTime.Hour = EndDate.ToString("HH")
            'tsProdEndTime.Minute = EndDate.ToString("mm")
            'tsProdEndTime.Second = EndDate.ToString("ss")
        End If

    End Sub

    Protected Sub txtChamber_TextChanged(sender As Object, e As EventArgs) Handles txtChamber.TextChanged
        Session("FkChamber") = hfChamber.Value
    End Sub

    'Protected Sub btnGetTotalTime_Click(sender As Object, e As EventArgs) Handles btnGetTotalTime.Click
    '    Try
    '        strErrorMessage = ""

    '        'If txtProdPlanStartDate.Text = "" Then
    '        '    strErrorMessage += "Prod Plan Start Date Must Be Selected.<br />"
    '        'End If

    '        If ddlProductionPlanProcess.SelectedValue = "P2" Then
    '            If txtQuantity.Text = 0 Then
    '                strErrorMessage += "Quantity must not 0.<br />"
    '            End If
    '        End If

    '        If Not String.IsNullOrEmpty(strErrorMessage) Then
    '            Throw New Exception(strErrorMessage)
    '        End If

    '        'If txtProdPlanEndDate.Text = "" Then
    '        '    strErrorMessage += "Prod Plan End Date Must Be Selected.<br />"
    '        'End If

    '        If Not String.IsNullOrEmpty(strErrorMessage) Then
    '            Throw New Exception(strErrorMessage)
    '        End If

    '        'Dim Startdate As DateTime
    '        'Dim EndDate As DateTime
    '        'Startdate = CDate(txtProdPlanStartDate.Text & " " & tsProdStartTime.Hour & ":" & tsProdStartTime.Minute & ":" & tsProdStartTime.Second)
    '        'EndDate = CDate(txtProdPlanEndDate.Text & " " & tsProdEndTime.Hour & ":" & tsProdEndTime.Minute & ":" & tsProdEndTime.Second)

    '        'Dim intervalDayStartAndEnd As Decimal = DateDiff(DateInterval.Second, Startdate, EndDate)
    '        'lblTotalTime.Text = intervalDayStartAndEnd / 3600
    '        'lblTotalTime.Text = FormatNumber(lblTotalTime.Text, 2)


    '        'Validasi Quantity P2
    '        If ddlProductionPlanProcess.SelectedValue = "P2" Then
    '            If ddlProductionPlanType.SelectedValue = "EPS Block Moulding" Then
    '                If CInt(lblQuantityMaxSO.Text) < CInt(txtQuantity.Text) Then
    '                    strErrorMessage += "Quantity must not be greater than the Maximum SO Quantity.<br />"
    '                End If
    '            Else
    '                If CInt(lblQuantityP1.Text) < CInt(txtQuantity.Text) Then
    '                    strErrorMessage += "Quantity must not be greater than the Remaining Quantity.<br />"
    '                End If
    '            End If
    '        End If

    '        'If CDate(txtProdPlanEndDate.Text) < CDate(txtProdPlanStartDate.Text) Then
    '        '    strErrorMessage += "Production Plan End Date Cannot be less than Start Date.<br />"
    '        '    lblTotalTime.Text = 0
    '        'End If
    '        'If CDate(txtProdPlanStartDate.Text) > CDate(lblDeliveryDate.Text) Then
    '        '    strErrorMessage += "Production Plan Start Date Cannot be greater than Delivery Date.<br />"
    '        '    lblTotalTime.Text = 0
    '        'End If
    '        'If CDate(txtProdPlanEndDate.Text) > CDate(lblDeliveryDate.Text) Then
    '        '    strErrorMessage += "Production Plan End Date Cannot be greater than Delivery Date.<br />"
    '        '    lblTotalTime.Text = 0
    '        'End If

    '        If Not String.IsNullOrEmpty(strErrorMessage) Then
    '            Throw New Exception(strErrorMessage)
    '        End If

    '        If CInt(lblTotalTime.Text) < 0 Then
    '            strErrorMessage += "Total Time is not Valid.<br />"
    '            lblTotalTime.Text = 0
    '        End If

    '        If Not String.IsNullOrEmpty(strErrorMessage) Then
    '            Throw New Exception(strErrorMessage)
    '        End If

    '        If ddlProductionPlanProcess.SelectedValue = "P1" Then
    '            ddlProductionPlanProcess.Enabled = False
    '            ddlProductionPlanType.Enabled = False
    '            txtSalesOrder.Enabled = False
    '            btnBrowseSalesOrder.Visible = False
    '            txtQuantity.Enabled = False
    '            txtTooling.Enabled = False
    '            btnBrowseTooling.Visible = False
    '            txtChamber.Enabled = False
    '            btnBrowseChamber.Visible = False
    '            txtMachine.Enabled = False
    '            btnBrowseMachine.Visible = False
    '            'txtProdPlanStartDate.Enabled = False
    '            'tsProdStartTime.ReadOnly = True
    '            'txtProdPlanEndDate.Enabled = False
    '            'tsProdEndTime.ReadOnly = True

    '        ElseIf ddlProductionPlanProcess.SelectedValue = "P2" And ddlProductionPlanType.SelectedValue = "EPS Shape Moulding" Or ddlProductionPlanType.SelectedValue = "EPP Shape Moulding" Or ddlProductionPlanType.SelectedValue = "EPS Craft" Or ddlProductionPlanType.SelectedValue = "EPP Craft" Then

    '            lblQuantityP1.Text = CInt(lblQuantityP1.Text) - CInt(txtQuantity.Text)

    '            ddlProductionPlanProcess.Enabled = False
    '            ddlProductionPlanType.Enabled = False
    '            txtWOCode.Enabled = False
    '            btnBrowseWOCode.Visible = False
    '            txtMaterialCode.Enabled = False
    '            btnBrowseMaterialCode.Visible = False
    '            txtQuantity.Enabled = False
    '            txtTooling.Enabled = False
    '            btnBrowseTooling.Visible = False
    '            txtChamber.Enabled = False
    '            btnBrowseChamber.Visible = False
    '            txtMachine.Enabled = False
    '            btnBrowseMachine.Visible = False
    '            'txtProdPlanStartDate.Enabled = False
    '            'tsProdStartTime.ReadOnly = True
    '            'txtProdPlanEndDate.Enabled = False
    '            'tsProdEndTime.ReadOnly = True
    '        Else
    '            ddlProductionPlanProcess.Enabled = False
    '            ddlProductionPlanType.Enabled = False
    '            txtWOCode.Enabled = False
    '            btnBrowseWOCode.Visible = False
    '            txtMaterialCode.Enabled = False
    '            btnBrowseMaterialCode.Visible = False
    '            txtQuantity.Enabled = False
    '            txtTooling.Enabled = False
    '            btnBrowseTooling.Visible = False
    '            txtChamber.Enabled = False
    '            btnBrowseChamber.Visible = False
    '            txtMachine.Enabled = False
    '            btnBrowseMachine.Visible = False
    '            'txtProdPlanStartDate.Enabled = False
    '            'tsProdStartTime.ReadOnly = True
    '            'txtProdPlanEndDate.Enabled = False
    '            'tsProdEndTime.ReadOnly = True
    '        End If

    '        btnGetTotalTime.Visible = False
    '        btnReset.Visible = True
    '        lblNotif.Visible = False

    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub

    'Protected Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click

    '    If ddlProductionPlanProcess.SelectedValue = "P1" Then
    '        ddlProductionPlanProcess.Enabled = True
    '        ddlProductionPlanType.Enabled = True
    '        txtSalesOrder.Enabled = True
    '        btnBrowseSalesOrder.Visible = True
    '        txtQuantity.Enabled = True
    '        txtTooling.Enabled = True
    '        btnBrowseTooling.Visible = True
    '        txtChamber.Enabled = True
    '        btnBrowseChamber.Visible = True
    '        txtMachine.Enabled = True
    '        btnBrowseMachine.Visible = True
    '        'txtProdPlanStartDate.Enabled = True
    '        'tsProdStartTime.ReadOnly = False
    '        'txtProdPlanEndDate.Enabled = True
    '        'tsProdEndTime.ReadOnly = False

    '        'txtProdPlanStartDate.Text = ""
    '        'txtProdPlanEndDate.Text = ""
    '        lblTotalTime.Text = 0
    '    ElseIf ddlProductionPlanProcess.SelectedValue = "P2" And ddlProductionPlanType.SelectedValue = "EPS Shape Moulding" Or ddlProductionPlanType.SelectedValue = "EPP Shape Moulding" Or ddlProductionPlanType.SelectedValue = "EPS Craft" Or ddlProductionPlanType.SelectedValue = "EPP Craft" Then

    '        lblQuantityP1.Text = CInt(lblQuantityP1.Text) + CInt(txtQuantity.Text)

    '        ddlProductionPlanProcess.Enabled = True
    '        ddlProductionPlanType.Enabled = True
    '        txtWOCode.Enabled = True
    '        btnBrowseWOCode.Visible = True
    '        txtMaterialCode.Enabled = True
    '        btnBrowseMaterialCode.Visible = True
    '        txtQuantity.Enabled = True
    '        txtTooling.Enabled = True
    '        btnBrowseTooling.Visible = True
    '        txtChamber.Enabled = True
    '        btnBrowseChamber.Visible = True
    '        txtMachine.Enabled = True
    '        btnBrowseMachine.Visible = True
    '        'txtProdPlanStartDate.Enabled = False
    '        'tsProdStartTime.ReadOnly = True
    '        'txtProdPlanEndDate.Enabled = False
    '        'tsProdEndTime.ReadOnly = True

    '        'txtProdPlanEndDate.Text = ""

    '        txtQuantity.Text = 0
    '        lblTotalTimeProd.Text = 0

    '        lblTotalTime.Text = 0
    '    Else
    '        ddlProductionPlanProcess.Enabled = True
    '        ddlProductionPlanType.Enabled = True
    '        txtWOCode.Enabled = True
    '        btnBrowseWOCode.Visible = True
    '        txtMaterialCode.Enabled = False
    '        btnBrowseMaterialCode.Visible = False
    '        txtQuantity.Enabled = False
    '        txtTooling.Enabled = False
    '        btnBrowseTooling.Visible = False
    '        txtChamber.Enabled = False
    '        btnBrowseChamber.Visible = False
    '        txtMachine.Enabled = False
    '        btnBrowseMachine.Visible = False
    '        'txtProdPlanStartDate.Enabled = False
    '        'tsProdStartTime.ReadOnly = True
    '        'txtProdPlanEndDate.Enabled = True
    '        'tsProdEndTime.ReadOnly = False

    '        'txtProdPlanEndDate.Text = ""
    '        lblTotalTime.Text = 0

    '    End If

    '    btnGetTotalTime.Visible = True
    '    btnReset.Visible = False
    '    lblNotif.Visible = True
    'End Sub


End Class

