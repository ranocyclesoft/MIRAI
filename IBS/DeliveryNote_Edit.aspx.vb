Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient
Imports System.Globalization

Public Class DeliveryNote_Edit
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

                            btnBrowseDeliveryPlan.Enabled = False
                            btnBrowseDestination.Enabled = False
                            btnBrowseDriver.Enabled = False
                            btnBrowseVehicle.Enabled = False
                            DNDate.Attributes.Add("style", "height:30px; vertical-align:middle; pointer-events:none;")
                            btnBrowseItemAndAsset.Enabled = False
                            btnBrowseWarehouseFG.Enabled = False
                            btnBrowseDestination.Enabled = False

                            btnBrowseDeliveryPlan.Attributes.Add(
                                "onclick", "javascript:return OpenPopupTripPlan('" & hfDeliveryPlanDetailTrip.ClientID & "','" & txtDeliveryPlan.ClientID & "')")
                            txtDeliveryPlan.Attributes.Add("readonly", "readonly")

                            btnBrowseItemAndAsset.Attributes.Add(
                                "onclick", "javascript:return OpenPopupItemAndAsset('" & hfDeliveryPlanDetailItem.ClientID & "','" & txtItemAndAsset.ClientID & "')")
                            txtItemAndAsset.Attributes.Add("readonly", "readonly")

                            btnBrowseWarehouseFG.Attributes.Add(
                                "onclick", "javascript:return OpenPopupWarehouseStock('" & hfWarehouseStock.ClientID & "','" & txtWarehouseFG.ClientID & "')")
                            txtWarehouseFG.Attributes.Add("readonly", "readonly")

                            btnBrowseDriver.Attributes.Add(
                                "onclick", "javascript:return OpenPopupDriver('" & hfDriver.ClientID & "','" & txtDriverName.ClientID & "')")
                            txtDriverName.Attributes.Add("readonly", "readonly")

                            btnBrowseVehicle.Attributes.Add(
                                "onclick", "javascript:return OpenPopupVehicle('" & hfVehicle.ClientID & "','" & txtVehicleCode.ClientID & "')")
                            txtVehicleCode.Attributes.Add("readonly", "readonly")

                            btnBrowseDestination.Attributes.Add(
                                "onclick", "javascript:return OpenPopupDestination('" & hfDestination.ClientID & "','" & txtDestination.ClientID & "')")
                            txtDestination.Attributes.Add("readonly", "readonly")

                            If String.IsNullOrEmpty(Session("DeliveryNoteCode.Code")) Then
                                Response.Redirect("DeliveryNote_View.aspx")
                            Else
                                Dim PkId As String = Session("DeliveryNoteCode.Code")

                                Dim DeliveryNoteHeader As New clsExpedisi
                                DeliveryNoteHeader.Pk_TrDeliveryNoteHeader = PkId

                                If DeliveryNoteHeader.RetrieveDeliveryNote_ByPk(strErrorMessage) Then
                                    txtDeliveryNoteCode.Text = DeliveryNoteHeader.DeliveryNoteCode_DNH
                                    txtDeliveryNoteDate.Text = DeliveryNoteHeader.DeliveryNoteDate_DNH.ToString("dd-MM-yyyy")
                                    txtCustomer.Text = DeliveryNoteHeader.Customer_DNH
                                    hfDestination.Value = DeliveryNoteHeader.Fk_Destination_DNH
                                    txtDestination.Text = DeliveryNoteHeader.Destination_DNH
                                    hfDriver.Value = DeliveryNoteHeader.Fk_MsDriver_DNH
                                    txtDriverName.Text = DeliveryNoteHeader.Driver_DNH
                                    hfVehicle.Value = DeliveryNoteHeader.Fk_MsVehicle_DNH
                                    txtVehicleCode.Text = DeliveryNoteHeader.Vehicle_DNH
                                    txtDescription.Text = DeliveryNoteHeader.Description_DNH
                                    txtTripNo.Text = DeliveryNoteHeader.TripNo_DNH
                                    Session("TripNo_Plan") = DeliveryNoteHeader.TripNo_DNH
                                    hfDeliveryPlanDetailTrip.Value = DeliveryNoteHeader.Fk_TrDeliveryPlanDetailTrip_DNH
                                    Session("Fk_TrDeliveryPlanHeader") = DeliveryNoteHeader.Fk_TrDeliveryPlanHeader
                                    txtDeliveryPlan.Text = DeliveryNoteHeader.DeliveryPlanCode_DNH
                                    rbDeliveryType.SelectedValue = DeliveryNoteHeader.DeliveryType_DNH
                                    Session("DeliveryType_Plan") = DeliveryNoteHeader.DeliveryType_DNH

                                    Dim dtDetailDN As New DataTable
                                    If DeliveryNoteHeader.DeliveryNoteDetail(dtDetailDN, strErrorMessage) Then
                                        ViewState("DN_Detail") = dtDetailDN
                                        If dtDetailDN.Rows.Count = 0 Then
                                            gvItem.DataSource = dtDetailDN
                                            gvItem.DataBind()
                                        Else
                                            gvItem.DataSource = dtDetailDN
                                            gvItem.DataBind()
                                        End If
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Session("DeliveryType") = rbDeliveryType.SelectedValue
                                btnBrowseDeliveryPlan.Enabled = True

                            End If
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
    Protected Sub rbDeliveryType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbDeliveryType.SelectedIndexChanged
        MaintainScrollPositionOnPostBack = True
        Session("DeliveryType") = rbDeliveryType.SelectedValue
        btnBrowseDeliveryPlan.Enabled = True
        btnBrowseDestination.Enabled = True
        btnBrowseDriver.Enabled = True
        btnBrowseVehicle.Enabled = True
        txtDeliveryPlan.Attributes.Add("readonly", "readonly")
        txtTripNo.Attributes.Add("readonly", "readonly")
        txtCustomer.Attributes.Add("readonly", "readonly")
        txtDestination.Attributes.Add("readonly", "readonly")
        DNDate.Attributes.Add("style", "height:30px; vertical-align:middle; pointer-events:auto;")
        txtDriverName.Attributes.Add("readonly", "readonly")
        txtVehicleCode.Attributes.Add("readonly", "readonly")

        hfDeliveryPlanDetailTrip.Value = Nothing
        txtDeliveryPlan.Text = Nothing
        txtTripNo.Text = Nothing
        hfBranch.Value = Nothing
        lblBranchCode.Text = Nothing
        hfDriver.Value = Nothing
        txtDriverName.Text = Nothing
        hfVehicle.Value = Nothing
        txtVehicleCode.Text = Nothing
        hfCustomer.Value = Nothing
        txtCustomer.Text = Nothing
        hfDestination.Value = Nothing
        txtDestination.Text = Nothing
        txtDeliveryNoteDate.Text = Nothing

        btnBrowseItemAndAsset.Enabled = False
        btnBrowseWarehouseFG.Enabled = False
        btnBrowseDestination.Enabled = False

        hfDeliveryPlanDetailItem.Value = Nothing
        txtItemAndAsset.Text = Nothing
        txtTypesOfPurpose.Text = Nothing
        txtSalesOrderCode.Text = Nothing
        txtWriteOffCode.Text = Nothing
        txtDescriptionSO.Text = Nothing
        txtDescriptionWOSales.Text = Nothing
        txtWarehouse.Text = Nothing
        txtDeliveryNoteCode_DND.Text = Nothing
        txtItemName.Text = Nothing
        txtAssetName.Text = Nothing
        txtSalesQuotationCode.Text = Nothing
        txtAssetMutationCode.Text = Nothing
        txtItemCode.Text = Nothing
        txtAssetCode.Text = Nothing
        txtExchangeQuantity.Text = Nothing
        lblUOMName.Text = Nothing
        hfWarehouseStock.Value = Nothing
        txtWarehouseFG.Text = Nothing
        txtRemark.Text = Nothing

        ResetColourDetail()
        ResetGridView()
    End Sub

    Protected Sub hfDeliveryPlanDetailTrip_ValueChanged(sender As Object, e As EventArgs) Handles hfDeliveryPlanDetailTrip.ValueChanged
        MaintainScrollPositionOnPostBack = True

        Dim getTripPlan As New clsExpedisi
        getTripPlan.Fk_TrDeliveryPlanDetailTripDNH = hfDeliveryPlanDetailTrip.Value
        If getTripPlan.RetrieveTripPlan_ByPk(strErrorMessage) Then
            hfDeliveryPlanDetailTrip.Value = getTripPlan.Fk_TrDeliveryPlanDetailTripDNH
            Session("Fk_TrDeliveryPlanHeader") = getTripPlan.Fk_TrDeliveryPlanHeaderDNH
            txtTripNo.Text = getTripPlan.TripNo_DNH
            Session("TripNo_Plan") = getTripPlan.TripNo_DNH
            rbDeliveryType.SelectedValue = getTripPlan.DeliveryType_DNH
            Session("DeliveryType_Plan") = getTripPlan.DeliveryType_DNH
            hfBranch.Value = getTripPlan.Fk_MsBranchDNH
            lblBranchCode.Text = getTripPlan.BranchCode_DNH
            hfDriver.Value = getTripPlan.Fk_DriverName_DNH
            txtDriverName.Text = getTripPlan.DriverName_DNH
            hfVehicle.Value = getTripPlan.Fk_MsVehicle_DNH
            txtVehicleCode.Text = getTripPlan.VehicleCode_DNH
            hfCustomer.Value = getTripPlan.Fk_CustName_DNH
            Session("Fk_CustomerTo") = hfCustomer.Value
            txtCustomer.Text = getTripPlan.CustName_DNH
            hfDestination.Value = getTripPlan.Fk_Destination_DNH
            txtDestination.Text = getTripPlan.Destination_DNH
            txtDeliveryNoteDate.Text = getTripPlan.DeliveryNoteDate_DNH
        End If

        btnBrowseDestination.Enabled = True
        btnBrowseItemAndAsset.Enabled = True
        btnBrowseWarehouseFG.Enabled = True
        txtRemark.Text = Nothing

        hfDeliveryPlanDetailItem.Value = Nothing
        txtItemAndAsset.Text = Nothing
        txtTypesOfPurpose.Text = Nothing
        txtSalesOrderCode.Text = Nothing
        txtWriteOffCode.Text = Nothing
        txtDescriptionSO.Text = Nothing
        txtDescriptionWOSales.Text = Nothing
        txtWarehouse.Text = Nothing
        txtDeliveryNoteCode_DND.Text = Nothing
        txtItemName.Text = Nothing
        txtAssetName.Text = Nothing
        txtSalesQuotationCode.Text = Nothing
        txtAssetMutationCode.Text = Nothing
        txtItemCode.Text = Nothing
        txtAssetCode.Text = Nothing
        txtExchangeQuantity.Text = Nothing
        lblUOMName.Text = Nothing
        hfWarehouseStock.Value = Nothing
        txtWarehouseFG.Text = Nothing
        txtRemark.Text = Nothing

        ResetGridView()
        ResetColourDetail()

    End Sub

    Protected Sub hfDeliveryPlanDetailItem_ValueChanged(sender As Object, e As EventArgs) Handles hfDeliveryPlanDetailItem.ValueChanged
        Try
            MaintainScrollPositionOnPostBack = True

            Dim getItem As New clsExpedisi
            getItem.Fk_TrDeliveryPlanDetailItem_DND = hfDeliveryPlanDetailItem.Value
            getItem.DeliveryType_DNH = Session("DeliveryType_Plan")
            getItem.TripNoPlan_DNH = Session("TripNo_Plan")
            getItem.Fk_TrDeliveryPlanHeader_DNH = Session("Fk_TrDeliveryPlanHeader")
            If getItem.DeliveryNote_RetrieveItemPlanByPk(strErrorMessage) Then
                txtItemAndAsset.Text = "Item/Asset has ben selected"
                txtTypesOfPurpose.Text = getItem.TypesOfPurpose_DND
                txtSalesOrderCode.Text = getItem.SalesOrderCode_DND
                txtDescriptionSO.Text = getItem.Description_SO_DND
                txtWarehouse.Text = getItem.WarehouseName_DND
                txtItemName.Text = getItem.ItemParentName_DND
                txtSalesQuotationCode.Text = getItem.SalesQuotationCode_DND
                txtItemCode.Text = getItem.ItemParentCode_DND
                txtWriteOffCode.Text = getItem.Code_WriteOff_DND
                txtDescriptionWOSales.Text = getItem.DescriptionWOSales_DND
                txtDeliveryNoteCode_DND.Text = getItem.DeliveryNoteCode_DND
                txtAssetName.Text = getItem.AssetRegistrationName_DND
                txtAssetCode.Text = getItem.AssetRegistrationCode_DND
                txtAssetMutationCode.Text = getItem.Code_AssetMutation_DND
                txtExchangeQuantity.Text = getItem.Quantity_DND
                lblUOMName.Text = getItem.UoMName_DND

                Session("Fk_MsItem") = getItem.Fk_MsItem_DND
                Session("Fk_MsUOM") = getItem.Fk_MsUoM_DND
            End If

            If txtTypesOfPurpose.Text = "Write Off" Then
                td_SelectItemAsset.Attributes.Add("bgcolor", "#99ccff")
                td_TypesOfPurpose.Attributes.Add("bgcolor", "#99ccff")
                td_SalesOrder.Attributes.Add("bgcolor", "")
                td_WOSales.Attributes.Add("bgcolor", "#99ccff")
                td_DescSO.Attributes.Add("bgcolor", "")
                td_DescWO.Attributes.Add("bgcolor", "#99ccff")
                td_Warehouse.Attributes.Add("bgcolor", "")
                td_DN.Attributes.Add("bgcolor", "")
                td_ItemName.Attributes.Add("bgcolor", "")
                td_AssetName.Attributes.Add("bgcolor", "#99ccff")
                td_SalesQuot.Attributes.Add("bgcolor", "")
                td_AssetMutCode.Attributes.Add("bgcolor", "")
                td_ItemCode.Attributes.Add("bgcolor", "")
                td_AssetCode.Attributes.Add("bgcolor", "#99ccff")
                td_Qty.Attributes.Add("bgcolor", "#99ccff")
                td_WarehouseFG.Attributes.Add("bgcolor", "")
                td_Remark.Attributes.Add("bgcolor", "#99ccff")

                btnBrowseWarehouseFG.Enabled = False
                hfWarehouseStock.Value = 0
                txtWarehouseFG.Text = "-"

            ElseIf txtTypesOfPurpose.Text = "Sales Order" Then
                td_SelectItemAsset.Attributes.Add("bgcolor", "#99ccff")
                td_TypesOfPurpose.Attributes.Add("bgcolor", "#99ccff")
                td_SalesOrder.Attributes.Add("bgcolor", "#99ccff")
                td_WOSales.Attributes.Add("bgcolor", "")
                td_DescSO.Attributes.Add("bgcolor", "#99ccff")
                td_DescWO.Attributes.Add("bgcolor", "")
                td_Warehouse.Attributes.Add("bgcolor", "")
                td_DN.Attributes.Add("bgcolor", "")
                td_ItemName.Attributes.Add("bgcolor", "#99ccff")
                td_AssetName.Attributes.Add("bgcolor", "")
                td_SalesQuot.Attributes.Add("bgcolor", "#99ccff")
                td_AssetMutCode.Attributes.Add("bgcolor", "")
                td_ItemCode.Attributes.Add("bgcolor", "#99ccff")
                td_AssetCode.Attributes.Add("bgcolor", "")
                td_Qty.Attributes.Add("bgcolor", "#99ccff")
                td_WarehouseFG.Attributes.Add("bgcolor", "#99ccff")
                td_Remark.Attributes.Add("bgcolor", "#99ccff")

                btnBrowseWarehouseFG.Enabled = True
                txtWarehouseFG.Text = ""

            ElseIf txtTypesOfPurpose.Text = "Sample Item" Then
                td_SelectItemAsset.Attributes.Add("bgcolor", "#99ccff")
                td_TypesOfPurpose.Attributes.Add("bgcolor", "#99ccff")
                td_SalesOrder.Attributes.Add("bgcolor", "")
                td_WOSales.Attributes.Add("bgcolor", "")
                td_DescSO.Attributes.Add("bgcolor", "")
                td_DescWO.Attributes.Add("bgcolor", "")
                td_Warehouse.Attributes.Add("bgcolor", "#99ccff")
                td_DN.Attributes.Add("bgcolor", "")
                td_ItemName.Attributes.Add("bgcolor", "#99ccff")
                td_AssetName.Attributes.Add("bgcolor", "")
                td_SalesQuot.Attributes.Add("bgcolor", "")
                td_AssetMutCode.Attributes.Add("bgcolor", "")
                td_ItemCode.Attributes.Add("bgcolor", "#99ccff")
                td_AssetCode.Attributes.Add("bgcolor", "")
                td_Qty.Attributes.Add("bgcolor", "#99ccff")
                td_WarehouseFG.Attributes.Add("bgcolor", "")
                td_Remark.Attributes.Add("bgcolor", "#99ccff")

                btnBrowseWarehouseFG.Enabled = False
                hfWarehouseStock.Value = 0
                txtWarehouseFG.Text = "-"

            ElseIf txtTypesOfPurpose.Text = "Ruislag Delivery Note" Then
                td_SelectItemAsset.Attributes.Add("bgcolor", "#99ccff")
                td_TypesOfPurpose.Attributes.Add("bgcolor", "#99ccff")
                td_SalesOrder.Attributes.Add("bgcolor", "")
                td_WOSales.Attributes.Add("bgcolor", "")
                td_DescSO.Attributes.Add("bgcolor", "")
                td_DescWO.Attributes.Add("bgcolor", "")
                td_Warehouse.Attributes.Add("bgcolor", "#99ccff")
                td_DN.Attributes.Add("bgcolor", "#99ccff")
                td_ItemName.Attributes.Add("bgcolor", "#99ccff")
                td_AssetName.Attributes.Add("bgcolor", "")
                td_SalesQuot.Attributes.Add("bgcolor", "")
                td_AssetMutCode.Attributes.Add("bgcolor", "")
                td_ItemCode.Attributes.Add("bgcolor", "#99ccff")
                td_AssetCode.Attributes.Add("bgcolor", "")
                td_Qty.Attributes.Add("bgcolor", "#99ccff")
                td_WarehouseFG.Attributes.Add("bgcolor", "")
                td_Remark.Attributes.Add("bgcolor", "#99ccff")

                btnBrowseWarehouseFG.Enabled = False
                hfWarehouseStock.Value = 0
                txtWarehouseFG.Text = "-"

            ElseIf txtTypesOfPurpose.Text = "Asset Mutation" Then
                td_SelectItemAsset.Attributes.Add("bgcolor", "#99ccff")
                td_TypesOfPurpose.Attributes.Add("bgcolor", "#99ccff")
                td_SalesOrder.Attributes.Add("bgcolor", "")
                td_WOSales.Attributes.Add("bgcolor", "")
                td_DescSO.Attributes.Add("bgcolor", "")
                td_DescWO.Attributes.Add("bgcolor", "")
                td_Warehouse.Attributes.Add("bgcolor", "")
                td_DN.Attributes.Add("bgcolor", "")
                td_ItemName.Attributes.Add("bgcolor", "")
                td_AssetName.Attributes.Add("bgcolor", "#99ccff")
                td_SalesQuot.Attributes.Add("bgcolor", "")
                td_AssetMutCode.Attributes.Add("bgcolor", "#99ccff")
                td_ItemCode.Attributes.Add("bgcolor", "")
                td_AssetCode.Attributes.Add("bgcolor", "#99ccff")
                td_Qty.Attributes.Add("bgcolor", "#99ccff")
                td_WarehouseFG.Attributes.Add("bgcolor", "")
                td_Remark.Attributes.Add("bgcolor", "#99ccff")

                btnBrowseWarehouseFG.Enabled = False
                hfWarehouseStock.Value = 0
                txtWarehouseFG.Text = "-"
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Sub ResetColourDetail()
        td_SelectItemAsset.Attributes.Add("bgcolor", "")
        td_TypesOfPurpose.Attributes.Add("bgcolor", "")
        td_SalesOrder.Attributes.Add("bgcolor", "")
        td_WOSales.Attributes.Add("bgcolor", "")
        td_DescSO.Attributes.Add("bgcolor", "")
        td_DescWO.Attributes.Add("bgcolor", "")
        td_Warehouse.Attributes.Add("bgcolor", "")
        td_DN.Attributes.Add("bgcolor", "")
        td_ItemName.Attributes.Add("bgcolor", "")
        td_AssetName.Attributes.Add("bgcolor", "")
        td_SalesQuot.Attributes.Add("bgcolor", "")
        td_AssetMutCode.Attributes.Add("bgcolor", "")
        td_ItemCode.Attributes.Add("bgcolor", "")
        td_AssetCode.Attributes.Add("bgcolor", "")
        td_Qty.Attributes.Add("bgcolor", "")
        td_WarehouseFG.Attributes.Add("bgcolor", "")
        td_Remark.Attributes.Add("bgcolor", "")
    End Sub

    Protected Sub gvItem_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvItem.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvItem_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvItem.RowDeleting
        Try
            Dim dtHeader As New DataTable
            dtHeader = ViewState("DN_Detail")
            Dim Fk_TrDeliveryPlanDetailItem_DND As String = dtHeader.Rows(e.RowIndex).Item("Fk_TrDeliveryPlanDetailItem")
            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("DN_Detail") = dtHeader

                gvItem.DataSource = dtHeader
                gvItem.DataBind()
                'gvItem.Rows(0).Cells(5).Visible = False
                'gvItem.Rows(0).Cells(6).Visible = False
            Else
                ViewState("DN_Detail") = dtHeader
                gvItem.DataSource = dtHeader
                gvItem.DataBind()
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnAddDetail_Click(sender As Object, e As EventArgs) Handles btnAddDetail.Click
        Try
            strErrorMessage = ""

            If String.IsNullOrEmpty(txtItemAndAsset.Text) Then
                strErrorMessage += "Item/Asset Must Be Filled In.<br />"
            End If
            If txtTypesOfPurpose.Text = "Sales Order" Then
                If String.IsNullOrEmpty(txtWarehouseFG.Text) Then
                    strErrorMessage += "Warehouse Stock Must Be Filled In.<br />"
                End If
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
                MaintainScrollPositionOnPostBack = False
            Else
                MaintainScrollPositionOnPostBack = True
            End If

            Dim gridDetail As DataTable
            gridDetail = ViewState("DN_Detail")

            Dim dataRowDetail As DataRow
            dataRowDetail = gridDetail.NewRow()
            dataRowDetail("TypesOfPurpose") = txtTypesOfPurpose.Text
            dataRowDetail("WarehouseName") = txtWarehouse.Text
            dataRowDetail("SalesOrderCode") = txtSalesOrderCode.Text
            dataRowDetail("Code_WriteOff") = txtWriteOffCode.Text
            dataRowDetail("Code_AssetMutation") = txtAssetMutationCode.Text
            dataRowDetail("DeliveryNoteCode_DND") = txtDeliveryNoteCode_DND.Text
            dataRowDetail("SalesQuotationCode") = txtSalesQuotationCode.Text
            dataRowDetail("ItemParentName") = txtItemName.Text
            dataRowDetail("ItemParentCode") = txtItemCode.Text
            dataRowDetail("AssetRegistrationName") = txtAssetName.Text
            dataRowDetail("AssetRegistrationCode") = txtAssetCode.Text
            dataRowDetail("Exchange_Quantity") = txtExchangeQuantity.Text
            dataRowDetail("UomName") = lblUOMName.Text
            dataRowDetail("Description_SO") = txtDescriptionSO.Text
            dataRowDetail("Remark") = txtRemark.Text
            dataRowDetail("Fk_WarehouseStock") = hfWarehouseStock.Value
            dataRowDetail("WarehouseFG") = txtWarehouseFG.Text
            dataRowDetail("Fk_TrDeliveryPlanDetailItem") = hfDeliveryPlanDetailItem.Value

            gridDetail.Rows.Add(dataRowDetail)
            txtItemAndAsset.Text = ""
            txtTypesOfPurpose.Text = ""
            txtWarehouse.Text = ""
            txtSalesOrderCode.Text = ""
            txtWriteOffCode.Text = ""
            txtAssetMutationCode.Text = ""
            txtDeliveryNoteCode.Text = ""
            txtSalesQuotationCode.Text = ""
            txtItemName.Text = ""
            txtItemCode.Text = ""
            txtAssetName.Text = ""
            txtAssetCode.Text = ""
            txtExchangeQuantity.Text = ""
            lblUOMName.Text = ""
            txtDescriptionSO.Text = ""
            txtRemark.Text = ""
            hfWarehouseStock.Value = ""
            txtWarehouseFG.Text = ""
            hfDeliveryPlanDetailItem.Value = ""

            If String.IsNullOrEmpty(gridDetail.Rows(0).Item(0).ToString) Then
                gridDetail.Rows.RemoveAt(0)
            End If

            ViewState("DN_Detail") = gridDetail
            gvItem.DataSource = gridDetail
            gvItem.DataBind()
        Catch ex As Exception
            MaintainScrollPositionOnPostBack = False

            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(rbDeliveryType.SelectedValue) Then
                strErrorMessage += "Delivery Type Be Fill In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cCounter As New ClsCounter
            Dim strCode As String

            If Session("Plant") = "Bitung" Then
                cCounter.ModuleCounter = "Delivery Note"
                cCounter.FkPlant = "1"
            End If
            If Session("Plant") = "Karawang" Then
                cCounter.ModuleCounter = "Delivery Note"
                cCounter.FkPlant = "2"
            End If

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim createDN As New clsExpedisi
            createDN.Pk_TrDeliveryNoteHeader = Session("DeliveryNoteCode.Code")
            createDN.DeliveryNoteCode_DNH = strCode
            createDN.Fk_TrDeliveryPlanDetailTrip_DNH = hfDeliveryPlanDetailTrip.Value
            createDN.TripNo_DNH = txtTripNo.Text
            createDN.Fk_Destination_DNH = hfDestination.Value
            createDN.DeliveryNoteDate_DNH = DateTime.ParseExact(txtDeliveryNoteDate.Text, "dd-mm-yyyy", CultureInfo.InvariantCulture) 'txtDeliveryNoteDate.Text
            createDN.Fk_MsDriver_DNH = hfDriver.Value
            createDN.Fk_MsVehicle_DNH = hfVehicle.Value
            createDN.Description_DNH = txtDescription.Text
            createDN.Fk_CreatorUser_DNH = Session("UserPK")
            createDN.CreatorPosition_DNH = Session("PkPosition")
            createDN.CreatorDate_DNH = Date.Now
            createDN.Fk_EditorUser_DNH = Session("UserPK")
            createDN.EditorPosition_DNH = Session("PkPosition")
            createDN.LastEditorDate_DNH = Date.Now
            createDN.dtDetailDN = ViewState("DN_Detail")

            If createDN.EditDeliveryNote(strErrorMessage) Then
                ' If createDN.CreateDeliveryNote(strErrorMessage) Then
                If Session("Plant") = "Bitung" Then
                    Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                    Dim con2 As New SqlConnection(constr2)
                    Dim cmd2 As New SqlCommand
                    con2.Open()
                    cmd2.CommandType = CommandType.Text
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Delivery Note' and Fk_Plant = 1 "
                    cmd2.Connection = con2
                    cmd2.ExecuteNonQuery()
                    con2.Close()
                End If
                If Session("Plant") = "Karawang" Then
                    Dim constr3 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                    Dim con3 As New SqlConnection(constr3)
                    Dim cmd3 As New SqlCommand
                    con3.Open()
                    cmd3.CommandType = CommandType.Text
                    cmd3.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Delivery Note' and Fk_Plant = 2 "
                    cmd3.Connection = con3
                    cmd3.ExecuteNonQuery()
                    con3.Close()
                End If

                Response.Redirect("DeliveryNote_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            MaintainScrollPositionOnPostBack = False

            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Sub ResetGridView()
        'grid view detail
        Dim gridDetail As DataTable = New DataTable()
        gridDetail.Columns.Add("TypesOfPurpose")
        gridDetail.Columns.Add("WarehouseName")
        gridDetail.Columns.Add("SalesOrderCode")
        gridDetail.Columns.Add("Code_WriteOff")
        gridDetail.Columns.Add("Code_AssetMutation")
        gridDetail.Columns.Add("DeliveryNoteCode_DND")
        gridDetail.Columns.Add("SalesQuotationCode")
        gridDetail.Columns.Add("ItemParentName")
        gridDetail.Columns.Add("ItemParentCode")
        gridDetail.Columns.Add("AssetRegistrationName")
        gridDetail.Columns.Add("AssetRegistrationCode")
        gridDetail.Columns.Add("Exchange_Quantity")
        gridDetail.Columns.Add("UomName")
        gridDetail.Columns.Add("Description_SO")
        gridDetail.Columns.Add("Remark")
        gridDetail.Columns.Add("Fk_WarehouseStock")
        gridDetail.Columns.Add("WarehouseFG")
        gridDetail.Columns.Add("Fk_TrDeliveryPlanDetailItem")


        Dim dataRowDetail As DataRow
        dataRowDetail = gridDetail.NewRow()
        dataRowDetail("TypesOfPurpose") = ""
        dataRowDetail("WarehouseName") = ""
        dataRowDetail("SalesOrderCode") = ""
        dataRowDetail("Code_WriteOff") = ""
        dataRowDetail("Code_AssetMutation") = ""
        dataRowDetail("DeliveryNoteCode_DND") = ""
        dataRowDetail("SalesQuotationCode") = ""
        dataRowDetail("ItemParentName") = ""
        dataRowDetail("ItemParentCode") = ""
        dataRowDetail("AssetRegistrationName") = ""
        dataRowDetail("AssetRegistrationCode") = ""
        dataRowDetail("Exchange_Quantity") = ""
        dataRowDetail("UomName") = ""
        dataRowDetail("Description_SO") = ""
        dataRowDetail("Remark") = ""
        dataRowDetail("Fk_WarehouseStock") = ""
        dataRowDetail("WarehouseFG") = ""
        dataRowDetail("Fk_TrDeliveryPlanDetailItem") = ""

        gridDetail.Rows.Add(dataRowDetail)
        'ViewState("GridDetail") = gridDetail
        ViewState("DN_Detail") = gridDetail
        gvItem.DataSource = gridDetail
        gvItem.DataBind()
    End Sub
    Protected Sub gvItem_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvItem.RowEditing
        Try

            Dim getItem As New clsExpedisi
            'getItem.Fk_TrDeliveryPlanDetailItem_DND = hfDeliveryPlanDetailItem.Value
            getItem.DeliveryType_DNH = Session("DeliveryType_Plan")
            getItem.TripNoPlan_DNH = Session("TripNo_Plan")
            getItem.Fk_TrDeliveryPlanHeader_DNH = Session("Fk_TrDeliveryPlanHeader")
            gvItem.EditIndex = e.NewEditIndex
            Dim gridDetail As New DataTable
            gridDetail = ViewState("DN_Detail")
            gvItem.DataSource = gridDetail
            gvItem.DataBind()

            Dim RefNo1 As HiddenField = gvItem.Rows(gvItem.EditIndex).FindControl("hfDeliveryPlanDetailItem")

            If gridDetail.Rows.Count >= 1 Then
                For i As Integer = 0 To gridDetail.Rows.Count - 1
                    If (gridDetail.Rows(i).Item("Fk_TrDeliveryPlanDetailItem") = RefNo1.Value) Then
                        hfDeliveryPlanDetailItem.Value = gridDetail.Rows(i).Item("Fk_TrDeliveryPlanDetailItem")
                        txtItemAndAsset.Text = "Item/Asset has ben selected"
                        txtTypesOfPurpose.Text = gridDetail.Rows(i).Item("TypesOfPurpose")
                        txtWarehouse.Text = gridDetail.Rows(i).Item("WarehouseName")
                        txtSalesOrderCode.Text = gridDetail.Rows(i).Item("SalesOrderCode")
                        txtDescriptionSO.Text = gridDetail.Rows(i).Item("Description_SO")
                        txtDescriptionWOSales.Text = "-"
                        txtWriteOffCode.Text = gridDetail.Rows(i).Item("Code_WriteOff")
                        txtDeliveryNoteCode_DND.Text = gridDetail.Rows(i).Item("DeliveryNoteCode_DND")
                        txtItemName.Text = gridDetail.Rows(i).Item("ItemParentName")
                        txtAssetName.Text = gridDetail.Rows(i).Item("AssetRegistrationName")
                        txtSalesQuotationCode.Text = gridDetail.Rows(i).Item("SalesQuotationCode")
                        txtAssetMutationCode.Text = gridDetail.Rows(i).Item("Code_AssetMutation")
                        txtItemCode.Text = gridDetail.Rows(i).Item("ItemParentCode")
                        txtAssetCode.Text = gridDetail.Rows(i).Item("AssetRegistrationCode")
                        hfWarehouseStock.Value = gridDetail.Rows(i).Item("Fk_WarehouseStock")
                        txtWarehouseFG.Text = gridDetail.Rows(i).Item("WarehouseFG")
                        txtExchangeQuantity.Text = gridDetail.Rows(i).Item("Exchange_Quantity")
                        txtRemark.Text = gridDetail.Rows(i).Item("Remark")
                        gridDetail.Rows.Remove(gridDetail.Rows(i))

                        Exit For
                    End If
                Next
            End If

            gvItem.EditIndex = -1
            If gridDetail.Rows.Count = 0 Then
                Dim dataRowDetail As DataRow
                dataRowDetail = gridDetail.NewRow()
                dataRowDetail("TypesOfPurpose") = ""
                dataRowDetail("WarehouseName") = ""
                dataRowDetail("SalesOrderCode") = ""
                dataRowDetail("Code_WriteOff") = ""
                dataRowDetail("Code_AssetMutation") = ""
                dataRowDetail("DeliveryNoteCode_DND") = ""
                dataRowDetail("SalesQuotationCode") = ""
                dataRowDetail("ItemParentName") = ""
                dataRowDetail("ItemParentCode") = ""
                dataRowDetail("AssetRegistrationName") = ""
                dataRowDetail("AssetRegistrationCode") = ""
                dataRowDetail("Exchange_Quantity") = 0
                dataRowDetail("UomName") = ""
                dataRowDetail("Description_SO") = ""
                dataRowDetail("Remark") = ""
                dataRowDetail("Fk_WarehouseStock") = 0
                dataRowDetail("WarehouseFG") = ""
                dataRowDetail("Fk_TrDeliveryPlanDetailItem") = 0

                gridDetail.Rows.Add(dataRowDetail)

                ViewState("DN_Detail") = gridDetail
                gvItem.DataSource = gridDetail
                gvItem.DataBind()
                btnBrowseItemAndAsset.Enabled = True
                btnBrowseWarehouseFG.Enabled = True
            Else
                ViewState("DN_Detail") = gridDetail
                gvItem.DataSource = gridDetail
                gvItem.DataBind()
            End If
        Catch ex As Exception
            gvItem.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    'Protected Sub gvItem_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvItem.RowEditing
    '    Try
    '        gvItem.EditIndex = e.NewEditIndex
    '        Dim gridDetail As New DataTable
    '        gridDetail = ViewState("DN_Detail")
    '        gvItem.DataSource = gridDetail
    '        gvItem.DataBind()

    '        Dim RefNo1 As HiddenField = gvItem.Rows(gvItem.EditIndex).FindControl("hfDeliveryPlanDetailItem")

    '        If gridDetail.Rows.Count >= 1 Then
    '            For i As Integer = 0 To gridDetail.Rows.Count - 1
    '                If (gridDetail.Rows(i).Item("Fk_TrDeliveryPlanDetailItem") = RefNo1.Value) Then
    '                    'txtItemAndAsset.Text = "Item/Asset has ben selected"
    '                    hfDeliveryPlanDetailItem.Value = gridDetail.Rows(i).Item("Fk_TrDeliveryPlanDetailItem")
    '                    txtTypesOfPurpose.Text = gridDetail.Rows(i).Item("TypesOfPurpose")
    '                    txtWarehouse.Text = gridDetail.Rows(i).Item("WarehouseName")
    '                    txtSalesOrderCode.Text = gridDetail.Rows(i).Item("SalesOrderCode")
    '                    txtDescriptionSO.Text = gridDetail.Rows(i).Item("Description_SO")
    '                    txtDescriptionWOSales.Text = "-"
    '                    txtWriteOffCode.Text = gridDetail.Rows(i).Item("Code_WriteOff")
    '                    txtDeliveryNoteCode_DND.Text = gridDetail.Rows(i).Item("DeliveryNoteCode_DND")
    '                    txtItemName.Text = gridDetail.Rows(i).Item("ItemParentName")
    '                    txtAssetName.Text = gridDetail.Rows(i).Item("AssetRegistrationName")
    '                    txtSalesQuotationCode.Text = gridDetail.Rows(i).Item("SalesQuotationCode")
    '                    txtAssetMutationCode.Text = gridDetail.Rows(i).Item("Code_AssetMutation")
    '                    txtItemCode.Text = gridDetail.Rows(i).Item("ItemParentCode")
    '                    txtAssetCode.Text = gridDetail.Rows(i).Item("AssetRegistrationCode")
    '                    hfWarehouseStock.Value = gridDetail.Rows(i).Item("Fk_WarehouseStock")
    '                    txtWarehouseFG.Text = gridDetail.Rows(i).Item("WarehouseFG")
    '                    txtExchangeQuantity.Text = gridDetail.Rows(i).Item("Exchange_Quantity")
    '                    txtRemark.Text = gridDetail.Rows(i).Item("Remark")
    '                    gridDetail.Rows.Remove(gridDetail.Rows(i))

    '                    Exit For
    '                End If
    '            Next
    '        End If

    '        gvItem.EditIndex = -1
    '        If gridDetail.Rows.Count = 0 Then
    '            Dim dataRowDetail As DataRow
    '            dataRowDetail = gridDetail.NewRow()
    '            dataRowDetail("TypesOfPurpose") = ""
    '            dataRowDetail("WarehouseName") = ""
    '            dataRowDetail("SalesOrderCode") = ""
    '            dataRowDetail("Code_WriteOff") = ""
    '            dataRowDetail("Code_AssetMutation") = ""
    '            dataRowDetail("DeliveryNoteCode_DND") = ""
    '            dataRowDetail("SalesQuotationCode") = ""
    '            dataRowDetail("ItemParentName") = ""
    '            dataRowDetail("ItemParentCode") = ""
    '            dataRowDetail("AssetRegistrationName") = ""
    '            dataRowDetail("AssetRegistrationCode") = ""
    '            dataRowDetail("Exchange_Quantity") = 0
    '            dataRowDetail("UomName") = ""
    '            dataRowDetail("Description_SO") = ""
    '            dataRowDetail("Remark") = ""
    '            dataRowDetail("Fk_WarehouseStock") = 0
    '            dataRowDetail("WarehouseFG") = ""
    '            dataRowDetail("Fk_TrDeliveryPlanDetailItem") = 0

    '            gridDetail.Rows.Add(dataRowDetail)

    '            ViewState("DN_Detail") = gridDetail
    '            gvItem.DataSource = gridDetail
    '            gvItem.DataBind()

    '            btnBrowseItemAndAsset.Enabled = True
    '            btnBrowseWarehouseFG.Enabled = True
    '        Else
    '            ViewState("DN_Detail") = gridDetail
    '            gvItem.DataSource = gridDetail
    '            gvItem.DataBind()
    '        End If
    '    Catch ex As Exception
    '        gvItem.EditIndex = -1
    '        Me.cvErrorMessage.IsValid = False
    '        Me.cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub
    Protected Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Response.Redirect("DeliveryNote_View.aspx")
    End Sub
End Class