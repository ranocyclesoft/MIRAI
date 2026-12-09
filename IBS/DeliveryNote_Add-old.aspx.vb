Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient


Public Class DeliveryNote_Add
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
                            Session("Fk_Customer") = 0
                            Session("CurrentURL") = ""
                            Session("Fk_TrSalesOrderHeader") = 0
                            Session("CurrentURL") = ""

                            btnBrowseCustomer.Attributes.Add(
                                "onclick", "javascript:return OpenPopupCustomer('" & hfCustomer.ClientID & "','" & txtCustomer.ClientID & "')")
                            txtCustomer.Attributes.Add("readonly", "readonly")

                            btnBrowseDestination.Attributes.Add(
                                "onclick", "javascript:return OpenPopupDestination('" & hfDestination.ClientID & "','" & txtDestination.ClientID & "')")
                            txtDestination.Attributes.Add("readonly", "readonly")

                            btnBrowseDriver.Attributes.Add(
                                "onclick", "javascript:return OpenPopupDriverDN('" & hfDriver.ClientID & "','" & txtDriver.ClientID & "')")
                            txtDriver.Attributes.Add("readonly", "readonly")

                            btnBrowseVehicle.Attributes.Add(
                                "onclick", "javascript:return OpenPopupVehicle('" & hfVehicle.ClientID & "','" & txtVehicle.ClientID & "')")
                            txtVehicle.Attributes.Add("readonly", "readonly")

                            btnBrowseSalesOrder.Attributes.Add(
                                "onclick", "javascript:return OpenPopupSalesOrder('" & hfSalesOrder.ClientID & "','" & txtSalesOrder.ClientID & "')")
                            txtSalesOrder.Attributes.Add("readonly", "readonly")

                            btnBrowseItem.Attributes.Add("onclick", "javascript:return OpenPopupItem('" & hfItem.ClientID & "','" & txtItem.ClientID & "', 
                                '" & txtItemCode.ClientID & "', 
                                '" & txtPartNumber.ClientID & "', 
                                '" & txtExchangeQuantity.ClientID & "',
                                '" & hfCurrentQuantity.ClientID & "',
                                '" & txtSalesQuotationCode.ClientID & "',
                                '" & hfSalesQuotation.ClientID & "',
                                '" & hfSalesOrderDetail.ClientID & "',
                                '" & hfUom.ClientID & "')")
                            txtItem.Attributes.Add("readonly", "readonly")

                            btnDeliveryPlan.Attributes.Add(
                                "onclick", "javascript:return OpenPopupDeliverySchedulePlan('" & txtDeliveryPlanPk.ClientID & "','" & txtDeliverPlanCode.ClientID & "')")
                            txtDeliverPlanCode.Attributes.Add("readonly", "readonly")

                            Dim gridItem As New DataTable
                            gridItem.Columns.Add("Fk_TrSalesOrderHeader")
                            gridItem.Columns.Add("SalesOrderCode")
                            gridItem.Columns.Add("DescriptionSO")
                            gridItem.Columns.Add("Fk_TrSalesQuotationHeader")
                            gridItem.Columns.Add("SalesQuotationCode")
                            gridItem.Columns.Add("Fk_MsItem")
                            gridItem.Columns.Add("Fk_MsUOM")
                            gridItem.Columns.Add("Fk_TrSalesOrderDetail")
                            gridItem.Columns.Add("ItemParentCode")
                            gridItem.Columns.Add("ItemParentName")
                            gridItem.Columns.Add("PartNumber")
                            gridItem.Columns.Add("CurrentQuantity")
                            gridItem.Columns.Add("ExchangeQuantity")
                            gridItem.Columns.Add("Remark")

                            Dim drGridItem As DataRow
                            drGridItem = gridItem.NewRow()
                            drGridItem("Fk_TrSalesOrderHeader") = ""
                            drGridItem("SalesOrderCode") = ""
                            drGridItem("DescriptionSO") = ""
                            drGridItem("Fk_TrSalesQuotationHeader") = ""
                            drGridItem("SalesQuotationCode") = ""
                            drGridItem("Fk_MsItem") = ""
                            drGridItem("Fk_MsUOM") = ""
                            drGridItem("Fk_TrSalesOrderDetail") = ""
                            drGridItem("ItemParentCode") = ""
                            drGridItem("ItemParentName") = ""
                            drGridItem("PartNumber") = ""
                            drGridItem("CurrentQuantity") = ""
                            drGridItem("ExchangeQuantity") = ""
                            drGridItem("Remark") = ""

                            gridItem.Rows.Add(drGridItem)
                            ViewState("dataGridItem") = gridItem
                            gvItem.DataSource = gridItem
                            gvItem.DataBind()

                            If String.IsNullOrEmpty(gridItem.Rows(0).Item(0).ToString) Then
                                gridItem.Rows.RemoveAt(0)
                            End If

                            Dim cAuditTrail As New clsExpedisi
                            cAuditTrail.TypeDeliveryDeliveryNote = "Accessing Page"
                            cAuditTrail.Fk_CreatorUser_DNH = Session("UserPK")
                            cAuditTrail.CreatorDate_DNH = Date.Now
                            cAuditTrail.PageDeliveryNote = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Add.aspx"
                            cAuditTrail.DescriptionAuditDN = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailDeliveryNote(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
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

    Protected Sub txtCustomer_TextChanged(sender As Object, e As EventArgs) Handles txtCustomer.TextChanged
        Session("Fk_Customer") = hfCustomer.Value
        Session("CurrentURL") = HttpContext.Current.Request.Url.AbsolutePath
        txtDestination.Text = ""
        hfDestination.Value = ""
        hfSalesOrder.Value = ""
        txtSalesOrder.Text = ""
        hfSalesQuotation.Value = ""
        txtSalesQuotationCode.Text = ""
        txtDescriptionSO.Text = ""
        hfItem.Value = ""
        hfUom.Value = ""
        hfSalesOrderDetail.Value = ""
        txtItem.Text = ""
        txtItemCode.Text = ""
        txtPartNumber.Text = ""
        hfCurrentQuantity.Value = ""
        txtExchangeQuantity.Text = ""
        btnBrowseSalesOrder.Enabled = True
        btnBrowseDestination.Enabled = True
    End Sub

    Protected Sub txtSalesOrder_TextChanged(sender As Object, e As EventArgs) Handles txtSalesOrder.TextChanged
        Session("Fk_TrSalesOrderHeader") = hfSalesOrder.Value

        Dim getSalesDesc As New clsSales
        getSalesDesc.PkSalesOrder = hfSalesOrder.Value
        If getSalesDesc.RetrieveSalesOrderbypk(strErrorMessage) Then
            txtDescriptionSO.Text = getSalesDesc.DescriptionSalesOrder
        End If

        hfItem.Value = ""
        hfUom.Value = ""
        hfSalesOrderDetail.Value = ""
        txtItem.Text = ""
        hfSalesQuotation.Value = ""
        txtSalesQuotationCode.Text = ""
        txtItemCode.Text = ""
        txtPartNumber.Text = ""
        hfCurrentQuantity.Value = ""
        txtExchangeQuantity.Text = ""
        btnBrowseItem.Enabled = True
    End Sub

    Protected Sub hfSalesOrderDetail_ValueChanged(sender As Object, e As EventArgs) Handles hfSalesOrderDetail.ValueChanged
        Try
            Dim getItem As New clsExpedisi
            getItem.Fk_TrSalesOrderDetail_DND = hfSalesOrderDetail.Value
            If getItem.RetrieveItem_ByPopItemDN(strErrorMessage) Then
                hfSalesOrderDetail.Value = getItem.Fk_TrSalesOrderDetail_DND
                hfItem.Value = getItem.Fk_MsItem_DND
                txtItem.Text = getItem.ItemParentName_DND
                txtSalesQuotationCode.Text = getItem.SalesQuotationCodeDND
                txtItemCode.Text = getItem.ItemParentCodeDND
                txtPartNumber.Text = getItem.PartNumberDND
                txtExchangeQuantity.Text = getItem.Exchange_Quantity
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtDeliveryPlanPk_TextChanged(sender As Object, e As EventArgs) Handles txtDeliveryPlanPk.TextChanged
        Try

            Dim DSPD As New clsExpedisi
            DSPD.Pk_TrDeliverySchedulePlanDetail = txtDeliveryPlanPk.Text
            If DSPD.RetrieveDeliverySchedulePlanDetail_ByPk(strErrorMessage) Then
                hfCustomer.Value = DSPD.Fk_CustomerTo
                txtCustomer.Text = DSPD.Customer_DNH
                hfDestination.Value = DSPD.Fk_Destination_DNH
                txtDestination.Text = DSPD.Destination_DNH
                hfDriver.Value = DSPD.Fk_Driver_DNH
                txtDriver.Text = DSPD.Driver_DNH
                hfVehicle.Value = DSPD.Fk_MsVehicle_DNH
                txtVehicle.Text = DSPD.Vehicle_DNH
                txtTripNo_DN.Text = DSPD.TripNo_DNH
                hfSalesOrder.Value = DSPD.Fk_TrSalesOrderHeader_DND
                txtSalesOrder.Text = DSPD.SalesOrderCode_DND
                txtDescriptionSO.Text = DSPD.Description_SO_DND
            Else
                Throw New Exception(strErrorMessage)
            End If

            Session("CurrentURL") = HttpContext.Current.Request.Url.AbsolutePath

            Session("Fk_Customer") = hfCustomer.Value
            btnBrowseDestination.Enabled = True
            Session("Fk_TrSalesOrderHeader") = hfSalesOrder.Value
            btnBrowseSalesOrder.Enabled = True
            btnBrowseItem.Enabled = True
            btnBrowseDriver.Enabled = True
            btnBrowseVehicle.Enabled = True
            btnBrowseCustomer.Enabled = True

            hfItem.Value = ""
            hfUom.Value = ""
            hfSalesOrderDetail.Value = ""
            txtItem.Text = ""
            hfSalesQuotation.Value = ""
            txtSalesQuotationCode.Text = ""
            txtItemCode.Text = ""
            txtPartNumber.Text = ""
            hfCurrentQuantity.Value = ""
            txtExchangeQuantity.Text = ""
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowDataBound()

    End Sub

    Protected Sub btnAddDetail_Click(sender As Object, e As EventArgs) Handles btnAddDetail.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtSalesOrder.Text) Then
                strErrorMessage += "Sales Order Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtDestination.Text) Then
                strErrorMessage += "Destination Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtDriver.Text) Then
                strErrorMessage += "Driver Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtVehicle.Text) Then
                strErrorMessage += "Vehicle Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtItem.Text) Then
                strErrorMessage += "Item Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtItemCode.Text) Then
                strErrorMessage += "Item Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtPartNumber.Text) Then
                strErrorMessage += "Item Part Number Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtExchangeQuantity.Text) Then
                strErrorMessage += "ExchangeQuantity Must Be Filled In.<br />"
            Else
                Dim ExcQty As Integer = Convert.ToInt64(txtExchangeQuantity.Text)
                Dim CrntQty As Integer = Convert.ToInt64(hfCurrentQuantity.Value)
                If ExcQty > CrntQty Then
                    Dim isMax As String = ""
                    If String.IsNullOrEmpty(isMax) Then
                        strErrorMessage += "Max Exchange Quantitiy For This SO : <b>" & hfCurrentQuantity.Value & "</b><br />"
                    End If
                End If
            End If



            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtHeader As New DataTable
            dtHeader = ViewState("dataGridItem")

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If hfSalesOrder.Value = dtHeader.Rows(i).Item("Fk_TrSalesOrderDetail").ToString Then
                    Throw New Exception("Sales Order And Item Already Selected.")
                End If
            Next

            Dim drGridItem As DataRow
            drGridItem = dtHeader.NewRow()
            drGridItem("Fk_TrSalesOrderHeader") = hfSalesOrder.Value
            drGridItem("SalesOrderCode") = txtSalesOrder.Text
            drGridItem("DescriptionSO") = txtDescriptionSO.Text
            drGridItem("Fk_MsItem") = hfItem.Value
            drGridItem("Fk_MsUOM") = hfUom.Value
            drGridItem("Fk_TrSalesOrderDetail") = hfSalesOrderDetail.Value
            drGridItem("ItemParentCode") = txtItemCode.Text
            drGridItem("Fk_TrSalesQuotationHeader") = hfSalesQuotation.Value
            drGridItem("SalesQuotationCode") = txtSalesQuotationCode.Text
            drGridItem("ItemParentName") = txtItem.Text
            drGridItem("PartNumber") = txtPartNumber.Text
            drGridItem("CurrentQuantity") = hfCurrentQuantity.Value
            drGridItem("ExchangeQuantity") = txtExchangeQuantity.Text
            drGridItem("Remark") = txtRemark.Text

            dtHeader.Rows.Add(drGridItem)
            hfSalesOrder.Value = 0
            txtSalesOrder.Text = ""
            txtDescriptionSO.Text = ""
            txtItemCode.Text = ""
            hfItem.Value = 0
            hfUom.Value = 0
            hfSalesOrderDetail.Value = 0
            hfSalesQuotation.Value = 0
            txtSalesQuotationCode.Text = ""
            txtItem.Text = ""
            txtPartNumber.Text = ""
            hfCurrentQuantity.Value = 0
            txtExchangeQuantity.Text = ""
            txtRemark.Text = ""

            If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
                dtHeader.Rows.RemoveAt(0)
            End If
            ViewState("dataGridItem") = dtHeader
            gvItem.DataSource = dtHeader
            gvItem.DataBind()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvItem.RowEditing
        Try
            gvItem.EditIndex = e.NewEditIndex
            Dim dtHeader As New DataTable
            dtHeader = ViewState("dataGridItem")
            gvItem.DataSource = dtHeader
            gvItem.DataBind()

            Dim hfSalesOrder As HiddenField = gvItem.Rows(gvItem.EditIndex).FindControl("hfSalesOrder")
            Dim hfItem As HiddenField = gvItem.Rows(gvItem.EditIndex).FindControl("hfItem")

            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("Fk_TrSalesOrderHeader") = hfSalesOrder.Value And dtHeader.Rows(i).Item("Fk_MsItem") = hfItem.Value) Then
                        hfSalesOrder.Value = dtHeader.Rows(i).Item("Fk_TrSalesOrderHeader")
                        txtSalesOrder.Text = dtHeader.Rows(i).Item("SalesOrderCode")
                        txtDescriptionSO.Text = dtHeader.Rows(i).Item("DescriptionSO")
                        hfItem.Value = dtHeader.Rows(i).Item("Fk_MsItem")
                        hfUom.Value = dtHeader.Rows(i).Item("Fk_MsUOM")
                        hfSalesOrderDetail.Value = dtHeader.Rows(i).Item("Fk_TrSalesOrderDetail")
                        txtItem.Text = dtHeader.Rows(i).Item("ItemParentName")

                        hfSalesQuotation.Value = dtHeader.Rows(i).Item("Fk_TrSalesQuotationHeader")
                        txtSalesQuotationCode.Text = dtHeader.Rows(i).Item("SalesQuotationCode")

                        txtItemCode.Text = dtHeader.Rows(i).Item("ItemParentCode")
                        txtPartNumber.Text = dtHeader.Rows(i).Item("PartNumber")
                        hfCurrentQuantity.Value = dtHeader.Rows(i).Item("CurrentQuantity")
                        txtExchangeQuantity.Text = dtHeader.Rows(i).Item("ExchangeQuantity")
                        txtRemark.Text = dtHeader.Rows(i).Item("Remark")

                        dtHeader.Rows.Remove(dtHeader.Rows(i))
                        Exit For
                    End If
                Next
            End If

            gvItem.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then
                Dim drGridItem As DataRow
                drGridItem = dtHeader.NewRow()
                drGridItem("Fk_TrSalesOrderHeader") = ""
                drGridItem("SalesOrderCode") = ""
                drGridItem("Fk_MsItem") = ""
                drGridItem("Fk_MsUOM") = ""
                drGridItem("Fk_TrSalesOrderDetail") = ""
                drGridItem("ItemParentCode") = ""
                drGridItem("DescriptionSO") = ""
                drGridItem("Fk_TrSalesQuotationHeader") = ""
                drGridItem("SalesQuotationCode") = ""
                drGridItem("ItemParentName") = ""
                drGridItem("PartNumber") = ""
                drGridItem("CurrentQuantity") = ""
                drGridItem("ExchangeQuantity") = ""
                drGridItem("Remark") = ""

                dtHeader.Rows.Add(drGridItem)
                ViewState("dataGridItem") = dtHeader
                gvItem.DataSource = dtHeader
                gvItem.DataBind()
                gvItem.Rows(0).Cells(8).Visible = False
                gvItem.Rows(0).Cells(9).Visible = False
            Else
                ViewState("dataGridItem") = dtHeader
                gvItem.DataSource = dtHeader
                gvItem.DataBind()
            End If
        Catch ex As Exception
            gvItem.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvItem.RowDeleting
        Try
            Dim DataGridItem As New DataTable
            DataGridItem = ViewState("dataGridItem")
            Dim Fk_TrSalesOrderHeader As String = DataGridItem.Rows(e.RowIndex).Item("Fk_TrSalesOrderHeader")

            DataGridItem.Rows.RemoveAt(e.RowIndex)

            If DataGridItem.Rows.Count = 0 Then
                DataGridItem.Rows.Add()
                ViewState("dataGridItem") = DataGridItem

                gvItem.DataSource = DataGridItem
                gvItem.DataBind()

                gvItem.Rows(0).Cells(8).Visible = False
                gvItem.Rows(0).Cells(9).Visible = False

            Else
                ViewState("dataGridItem") = DataGridItem

                gvItem.DataSource = DataGridItem
                gvItem.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try

            If String.IsNullOrEmpty(txtCustomer.Text) Then
                strErrorMessage += "Customer Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtDestination.Text) Then
                strErrorMessage += "Destination Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtDriver.Text) Then
                strErrorMessage += "Driver Number Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtVehicle.Text) Then
                strErrorMessage += "Vehicle Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtTripNo_DN.Text) Then
                strErrorMessage += "Trip No Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cCounter As New ClsCounter
            Dim strCode As String
            cCounter.ModuleCounter = "Delivery Note"
            cCounter.FkPlant = "0"
            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim cDeliveryNote As New clsExpedisi
            cDeliveryNote.DeliveryNoteCode = strCode
            cDeliveryNote.DeliveryNoteDate = Date.Now
            cDeliveryNote.Fk_TrDeliverySchedulePlanDetail_DNH = txtDeliveryPlanPk.Text
            cDeliveryNote.Fk_Customer_DNH = hfCustomer.Value
            cDeliveryNote.Fk_Destination_DNH = hfDestination.Value
            cDeliveryNote.Fk_Driver_DNH = hfDriver.Value
            cDeliveryNote.Fk_MsVehicle_DNH = hfVehicle.Value
            cDeliveryNote.TripNo_DNH = txtTripNo_DN.Text
            cDeliveryNote.Description_DNH = txtDescription.Text.Replace(Environment.NewLine, "[newline]")

            cDeliveryNote.CreatorDate_DNH = Date.Now
            cDeliveryNote.LastEditorDate_DNH = Date.Now
            cDeliveryNote.Fk_CreatorUser_DNH = Session("UserPK")
            cDeliveryNote.Fk_EditorUser_DNH = Session("UserPK")
            cDeliveryNote.CreatorPosition_DNH = Session("PKPosition")
            cDeliveryNote.EditorPosition_DNH = Session("PKPosition")

            cDeliveryNote.dtDetailDN = ViewState("dataGridItem")

            Dim Fk_TrDeliverySchedulePlanDetail As String = txtDeliveryPlanPk.Text
            If CheckDeliveryPlan(Fk_TrDeliverySchedulePlanDetail, strErrorMessage) Then

                If cDeliveryNote.CreateDeliveryNote(strErrorMessage) Then
                    Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                    Dim con2 As New SqlConnection(constr2)
                    Dim cmd2 As New SqlCommand
                    con2.Open()
                    cmd2.CommandType = CommandType.Text
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Delivery Note' "
                    cmd2.Connection = con2
                    cmd2.ExecuteNonQuery()
                    con2.Close()

                    Dim DataDetal As DataTable = ViewState("dataGridItem")
                    For i As Integer = 0 To DataDetal.Rows.Count - 1
                        Dim QtyDN As Integer = CInt(DataDetal.Rows(i).Item("ExchangeQuantity"))
                        Dim Fk_MsItem As Int64 = CInt(DataDetal.Rows(i).Item("Fk_MsItem"))
                        Dim Fk_MsUOM As Int64 = CInt(DataDetal.Rows(i).Item("Fk_MsUOM"))

                        FifoQuantity(QtyDN, Fk_MsItem, Fk_MsUOM)
                    Next
                End If

                Dim cAuditTrail As New clsExpedisi
                cAuditTrail.TypeDeliveryDeliveryNote = "Create New"
                cAuditTrail.Fk_CreatorUser_DNH = Session("UserPK")
                cAuditTrail.CreatorDate_DNH = Date.Now
                cAuditTrail.PageDeliveryNote = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Add.aspx"
                cAuditTrail.DescriptionAuditDN = "Create New Page " & " With Reference Code " & strCode
                If Not cAuditTrail.CreateActionTrailDeliveryNote(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("DeliveryNote_View.aspx")
            Else
                strErrorMessage += "Delivery Plan Has Used In Another DN"
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Sub FifoQuantity(ByRef QtyDN As Integer, ByRef Fk_MsItem As Int64, ByRef Fk_MsUOM As Int64)
        Dim getQtyDN As Integer = QtyDN
        Dim getFk_MsItem As Int64 = Fk_MsItem
        Dim getFk_MsUOM As Int64 = Fk_MsUOM

        Dim DB As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
        Dim ConnectionDB As New SqlConnection(DB)
        Dim SqlCmd As New SqlCommand
        Dim DataWarehouse As New DataTable

        ConnectionDB.Open()
        SqlCmd.CommandType = CommandType.Text
        SqlCmd.CommandText = "
                            SELECT 
	                            	B.*,
	                                A.Fk_MsWarehouse,
	                                A.Fk_MsPurchasePart,
	                                A.Fk_MsItem,
	                                A.Fk_MsUOM
                            FROM
	                            Tr_WarehouseStockDN AS A 
	                            LEFT JOIN Tr_WarehouseStockDetailDN AS B ON B.Fk_TrWarehouseStock = A.Pk_WarehouseStock
                            WHERE
	                            A.Fk_MsItem = " & getFk_MsItem & "
	                            AND A.Fk_MsWarehouse = 2 
	                            AND A.Fk_MsUOM = " & getFk_MsUOM & "
	                            AND B.Quantity <> 0"
        SqlCmd.Connection = ConnectionDB

        Dim SqlDa As New SqlDataAdapter(SqlCmd)
        SqlDa.Fill(DataWarehouse)

        For i As Integer = 0 To DataWarehouse.Rows.Count - 1
            Dim Pk_WarehouseStockWH As Int64 = DataWarehouse.Rows(i).Item("Pk_WarehouseStockDetail")
            Dim Fk_MsWarehouseWH As Int64 = DataWarehouse.Rows(i).Item("Fk_MsWarehouse")
            Dim Fk_MsPurchasePartWH As Int64 = DataWarehouse.Rows(i).Item("Fk_MsPurchasePart")
            Dim Fk_MsItemWH As Int64 = DataWarehouse.Rows(i).Item("Fk_MsItem")
            Dim DateInWH As DateTime = DataWarehouse.Rows(i).Item("DateIn")
            Dim QuantityWH As Integer = DataWarehouse.Rows(i).Item("Quantity")

            If getQtyDN >= QuantityWH Then
                getQtyDN = getQtyDN - QuantityWH
                QuantityWH = 0

                Dim constrUpdtQtyA As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim conUpdtQtyA As New SqlConnection(constrUpdtQtyA)
                Dim cmdUpdtQtyA As New SqlCommand
                conUpdtQtyA.Open()
                cmdUpdtQtyA.CommandType = CommandType.Text
                cmdUpdtQtyA.CommandText = "UPDATE Tr_WarehouseStockDetailDN SET Quantity = 0 WHERE Pk_WarehouseStockDetail = " & Pk_WarehouseStockWH
                cmdUpdtQtyA.Connection = conUpdtQtyA
                cmdUpdtQtyA.ExecuteNonQuery()
                conUpdtQtyA.Close()
            Else
                QuantityWH = QuantityWH - getQtyDN
                getQtyDN = 0

                Dim constrUpdtQtyB As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim conUpdtQtyB As New SqlConnection(constrUpdtQtyB)
                Dim cmdUpdtQtyB As New SqlCommand
                conUpdtQtyB.Open()
                cmdUpdtQtyB.CommandType = CommandType.Text
                cmdUpdtQtyB.CommandText = "UPDATE Tr_WarehouseStockDetailDN SET Quantity = " & QuantityWH & " WHERE Pk_WarehouseStockDetail = " & Pk_WarehouseStockWH
                cmdUpdtQtyB.Connection = conUpdtQtyB
                cmdUpdtQtyB.ExecuteNonQuery()
                conUpdtQtyB.Close()
            End If
        Next

        ConnectionDB.Close()
    End Sub

    Function CheckDeliveryPlan(ByRef Fk_TrDeliverySchedulePlanDetail As String, ByRef strErrorMessage As String) As Boolean
        Try
            Dim DB_CheckDeliveryPlan As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
            Dim ConnectionDB_CheckDeliveryPlan As New SqlConnection(DB_CheckDeliveryPlan)
            Dim SqlCmd_CheckDeliveryPlan As New SqlCommand
            Dim TotalPlan As New DataTable
            Dim Fk_TrDeliverySchedulePlanDetails As String = Fk_TrDeliverySchedulePlanDetail
            ConnectionDB_CheckDeliveryPlan.Open()
            SqlCmd_CheckDeliveryPlan.CommandType = CommandType.Text
            SqlCmd_CheckDeliveryPlan.CommandText = "SELECT COUNT(*) TotalPlan FROM Tr_DeliveryNoteHeader WHERE Fk_TrDeliverySchedulePlanDetail = " & Fk_TrDeliverySchedulePlanDetails & " AND isActive = 1"
            SqlCmd_CheckDeliveryPlan.Connection = ConnectionDB_CheckDeliveryPlan

            Dim SqlDa As New SqlDataAdapter(SqlCmd_CheckDeliveryPlan)
            SqlDa.Fill(TotalPlan)
            Dim TotalPlans As Integer = TotalPlan.Rows(0).Item("TotalPlan")

            If TotalPlans <> 0 Then
                Return False
            Else
                Return True
            End If

            ConnectionDB_CheckDeliveryPlan.Close()
        Catch ex As Exception
            strErrorMessage = ex.Message
        End Try
    End Function
End Class