Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Public Class DeliverySchedulePlan_Edit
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
                            'pop up start
                            btnBrowseBranch.Attributes.Add(
                                "onclick", "javascript:return OpenPopupBranch('" & hfBranch.ClientID & "','" & txtBranch.ClientID & "')")
                            txtBranch.Attributes.Add("readonly", "readonly")

                            btnBrowseDriverPlan.Attributes.Add(
                                "onclick", "javascript:return OpenPopupDriverPlan('" & hfDriverPlan.ClientID & "','" & txtDriverPlan.ClientID & "')")
                            txtDriverPlan.Attributes.Add("readonly", "readonly")

                            btnBrowseVehcilePlan.Attributes.Add(
                                "onclick", "javascript:return OpenPopupVehiclePlan('" & hfVehiclePlan.ClientID & "','" & txtVehiclePlan.ClientID & "')")
                            txtVehiclePlan.Attributes.Add("readonly", "readonly")

                            btnBrowseCustomerTo.Attributes.Add(
                                "onclick", "javascript:return OpenPopupCustomer('" & hfCustomerTo.ClientID & "','" & txtCustomerTo.ClientID & "')")
                            txtCustomerTo.Attributes.Add("readonly", "readonly")

                            btnBrowseCustomerFrom.Attributes.Add(
                                "onclick", "javascript:return OpenPopupCustomer('" & hfCustomerFrom.ClientID & "','" & txtCustomerFrom.ClientID & "')")
                            txtCustomerFrom.Attributes.Add("readonly", "readonly")

                            btnBrowseDestination.Attributes.Add(
                                "onclick", "javascript:return OpenPopupDestination('" & hfDestination.ClientID & "','" & txtDestination.ClientID & "')")
                            txtDestination.Attributes.Add("readonly", "readonly")

                            btnBrowseSalesOrder.Attributes.Add(
                                "onclick", "javascript:return OpenPopupSalesOrder('" & hfSalesOrder.ClientID & "','" & txtSalesOrder.ClientID & "')")
                            txtSalesOrder.Attributes.Add("readonly", "readonly")

                            btnBrowseItem.Attributes.Add(
                                "onclick", "javascript:return OpenPopupItemPlan('" & hfSalesOrderDetail.ClientID & "','" & txtItem.ClientID & "','" & hfWarehouse.ClientID & "')")
                            txtItem.Attributes.Add("readonly", "readonly")

                            btnBrowseWarehouse.Attributes.Add(
                                "onclick", "javascript:return OpenPopupWarehousePlan('" & hfWarehouse.ClientID & "','" & txtWarehouse.ClientID & "')")
                            txtWarehouse.Attributes.Add("readonly", "readonly")

                            btnBrowseWriteOff.Attributes.Add(
                                "onclick", "javascript:return OpenPopupWOSales('" & hfWriteOff.ClientID & "','" & txtWriteOff.ClientID & "')")
                            txtWriteOff.Attributes.Add("readonly", "readonly")

                            btnBrowseAsset.Attributes.Add(
                                "onclick", "javascript:return OpenPopupAsset('" & hfAssetSalesDetail.ClientID & "','" & txtAssetRegristation.ClientID & "','" & hfMutation.ClientID & "')")
                            txtAssetRegristation.Attributes.Add("readonly", "readonly")

                            'txtTripNo_Plan.Attributes.Add("readonly", "readonly")
                            txtStartDateTime_Plan.Attributes.Add("readonly", "readonly")
                            txtFinishDateTime_Plan.Attributes.Add("readonly", "readonly")

                            'get id dari grid yang dipilih, jika tidak dapat ID maka redirect DeliverySchedulePlan_View.aspx
                            If String.IsNullOrEmpty(Session("DeliverySchedulePlan.Code")) Then
                                Response.Redirect("DeliverySchedulePlan_View.aspx")
                            End If

                            Dim Pk_DeliverySchedulePlan As String = Session("DeliverySchedulePlan.Code")

                            Dim cDeliverySchedulePlan As New clsExpedisi
                            cDeliverySchedulePlan.Pk_TrDeliverySchedulePlanHeader = Pk_DeliverySchedulePlan

                            'retrieve delivery  schedule plan header
                            If cDeliverySchedulePlan.RetrieveDeliverySchedulePlanHeader_ByPk(strErrorMessage) Then
                                hfPk.Value = cDeliverySchedulePlan.Pk_TrDeliverySchedulePlanHeader
                                txtDeliveryPlanCode.Text = cDeliverySchedulePlan.DeliveryPlanCode
                                txtDeliveryPlanDate.Text = cDeliverySchedulePlan.DeliveryPlanDate.ToString("dd-MMM-yyyy")
                                txtBranch.Text = cDeliverySchedulePlan.BrancNameDPlan
                                hfBranch.Value = cDeliverySchedulePlan.Fk_MsBranchPlan
                                txtDriverPlan.Text = cDeliverySchedulePlan.DriverNameDPlan
                                hfDriverPlan.Value = cDeliverySchedulePlan.Fk_DriverPlan
                                hfVehiclePlan.Value = cDeliverySchedulePlan.Fk_VehiclePlan
                                txtVehiclePlan.Text = cDeliverySchedulePlan.VehicleCodeDPlan
                                txtDescription.Text = cDeliverySchedulePlan.Description

                                'retrieve delivery schedule plan detail
                                cDeliverySchedulePlan.Fk_TrDeliveryPlanHeader = Pk_DeliverySchedulePlan
                                Dim dsDataDSP As New DataTable
                                If cDeliverySchedulePlan.RetrieveTripDeliveryPlan_ByFk(dsDataDSP, strErrorMessage) Then
                                    ViewState("GridTrip") = dsDataDSP
                                    If dsDataDSP.Rows.Count = 0 Then
                                        dsDataDSP.Rows.Add()
                                        gvTrip.DataSource = dsDataDSP
                                        gvTrip.DataBind()
                                    Else
                                        gvTrip.DataSource = dsDataDSP
                                        gvTrip.DataBind()
                                    End If

                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim dsDataItemDSP As New DataTable
                                If cDeliverySchedulePlan.RetrieveItemDeliveryPlan_ByFk(dsDataItemDSP, strErrorMessage) Then
                                    ViewState("GridItem") = dsDataItemDSP
                                    If dsDataItemDSP.Rows.Count = 0 Then
                                        dsDataItemDSP.Rows.Add()
                                        gvItem.DataSource = dsDataItemDSP
                                        gvItem.DataBind()
                                    Else
                                        gvItem.DataSource = dsDataItemDSP
                                        gvItem.DataBind()
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsExpedisi
                            cAuditTrail.TypeDeliverySchedulePlan = "Accessing Page"
                            cAuditTrail.Fk_CreatorUserDSPH = Session("UserPK")
                            cAuditTrail.CreatorDateDSPH = Date.Now
                            cAuditTrail.PageDeliverySchedulePlan = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Detail.aspx"
                            cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath) & " With Reference Code " & txtDeliveryPlanCode.Text
                            If Not cAuditTrail.CreateAccessTrailDeliverySchedulePlan(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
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

    Protected Sub txtCustomerTo_TextChanged(sender As Object, e As EventArgs) Handles txtCustomerTo.TextChanged
        MaintainScrollPositionOnPostBack = True
        Session("Fk_CustomerTo") = hfCustomerTo.Value
        btnBrowseDestination.Enabled = True
        txtDestination.Text = Nothing
        hfDestination.Value = Nothing
    End Sub

    'Protected Sub txtTripNo_Plan_TextChanged(sender As Object, e As EventArgs) Handles txtTripNo_Plan.TextChanged
    '    MaintainScrollPositionOnPostBack = True
    '    Session("txtTripNo_Plan") = txtTripNo_Plan.Text
    'End Sub
    Sub getTotalPrice()
        Try
            Dim bool_FuelPricePlan As Boolean
            Dim bool_PriceTripPlan As Boolean
            Dim bool_PriceTollPlan As Boolean
            Dim bool_PriceFeePlan As Boolean
            Dim bool_PriceCooliePlan As Boolean
            Dim bool_PricePJRPlan As Boolean
            Dim bool_PriceTenurePlan As Boolean
            Dim bool_PriceWastePlan As Boolean
            Dim bool_PriceAssistPlan As Boolean
            Dim bool_TotalPrice As Boolean

            Dim d_FuelPricePlan As Double = 0
            Dim d_PriceTripPlan As Double = 0
            Dim d_PriceTollPlan As Double = 0
            Dim d_PriceFeePlan As Double = 0
            Dim d_PriceCooliePlan As Double = 0
            Dim d_PricePJRPlan As Double = 0
            Dim d_PriceTenurePlan As Double = 0
            Dim d_PriceWastePlan As Double = 0
            Dim d_PriceAssistPlan As Double = 0
            Dim d_TotalPrice As Double = 0

            Double.TryParse(txtFuel_PricePlan.Text, bool_FuelPricePlan)
            Double.TryParse(txtPrice_TollPlan.Text, bool_PriceTollPlan)
            Double.TryParse(txtPrice_FeePlan.Text, bool_PriceFeePlan)
            Double.TryParse(txtPrice_CooliePlan.Text, bool_PriceCooliePlan)
            Double.TryParse(txtPrice_TripPlan.Text, bool_PriceTripPlan)
            Double.TryParse(txtPrice_PJRPlan.Text, bool_PricePJRPlan)
            Double.TryParse(txtPrice_TenurePlan.Text, bool_PriceTenurePlan)
            Double.TryParse(txtPrice_WastePlan.Text, bool_PriceWastePlan)
            Double.TryParse(txtPrice_AssistPlan.Text, bool_PriceAssistPlan)
            Double.TryParse(txtTotal_PricePlan.Text, bool_TotalPrice)

            If bool_FuelPricePlan Then
                d_FuelPricePlan = Double.Parse(txtFuel_PricePlan.Text)
                txtFuel_PricePlan.Text = FormatNumber(txtFuel_PricePlan.Text, 0)
            Else
                txtFuel_PricePlan.Text = FormatNumber(0, 0)
            End If

            If bool_PriceTripPlan Then
                d_PriceTripPlan = Double.Parse(txtPrice_TripPlan.Text)
                txtPrice_TripPlan.Text = FormatNumber(txtPrice_TripPlan.Text, 0)
            Else
                txtPrice_TripPlan.Text = FormatNumber(0, 0)
            End If

            If bool_PriceTollPlan Then
                d_PriceTollPlan = Double.Parse(txtPrice_TollPlan.Text)
                txtPrice_TollPlan.Text = FormatNumber(txtPrice_TollPlan.Text, 0)
            Else
                txtPrice_TollPlan.Text = FormatNumber(0, 0)
            End If

            If bool_PriceFeePlan Then
                d_PriceFeePlan = Double.Parse(txtPrice_FeePlan.Text)
                txtPrice_FeePlan.Text = FormatNumber(txtPrice_FeePlan.Text, 0)
            Else
                txtPrice_FeePlan.Text = FormatNumber(0, 0)
            End If

            If bool_PriceCooliePlan Then
                d_PriceCooliePlan = Double.Parse(txtPrice_CooliePlan.Text)
                txtPrice_CooliePlan.Text = FormatNumber(txtPrice_CooliePlan.Text, 0)
            Else
                txtPrice_CooliePlan.Text = FormatNumber(0, 0)
            End If

            If bool_PricePJRPlan Then
                d_PricePJRPlan = Double.Parse(txtPrice_PJRPlan.Text)
                txtPrice_PJRPlan.Text = FormatNumber(txtPrice_PJRPlan.Text, 0)
            Else
                txtPrice_PJRPlan.Text = FormatNumber(0, 0)
            End If

            If bool_PriceTenurePlan Then
                d_PriceTenurePlan = Double.Parse(txtPrice_TenurePlan.Text)
                txtPrice_TenurePlan.Text = FormatNumber(txtPrice_TenurePlan.Text, 0)
            Else
                txtPrice_TenurePlan.Text = FormatNumber(0, 0)
            End If

            If bool_PriceWastePlan Then
                d_PriceWastePlan = Double.Parse(txtPrice_WastePlan.Text)
                txtPrice_WastePlan.Text = FormatNumber(txtPrice_WastePlan.Text, 0)
            Else
                txtPrice_WastePlan.Text = FormatNumber(0, 0)
            End If

            If bool_PriceAssistPlan Then
                d_PriceAssistPlan = Double.Parse(txtPrice_AssistPlan.Text)
                txtPrice_AssistPlan.Text = FormatNumber(txtPrice_AssistPlan.Text, 0)
            Else
                txtPrice_AssistPlan.Text = FormatNumber(0, 0)
            End If

            If bool_TotalPrice Then
                d_TotalPrice = Double.Parse(txtTotal_PricePlan.Text)
                txtTotal_PricePlan.Text = FormatNumber(txtTotal_PricePlan.Text, 0)
            Else
                txtTotal_PricePlan.Text = FormatNumber(0, 0)
            End If

            txtTotal_PricePlan.Text =
                CDec(txtFuel_PricePlan.Text) +
                CDec(txtPrice_TripPlan.Text) +
                CDec(txtPrice_TollPlan.Text) +
                CDec(txtPrice_FeePlan.Text) +
                CDec(txtPrice_CooliePlan.Text) +
                CDec(txtPrice_PJRPlan.Text) +
                CDec(txtPrice_TenurePlan.Text) +
                CDec(txtPrice_WastePlan.Text) +
                CDec(txtPrice_AssistPlan.Text)

            txtTotal_PricePlan.Text = FormatNumber(txtTotal_PricePlan.Text, 2)

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub txtFuel_PricePlan_TextChanged(sender As Object, e As EventArgs) Handles txtFuel_PricePlan.TextChanged
        Try
            MaintainScrollPositionOnPostBack = True

            Dim bool_FuelPricePlan As Boolean
            Dim d_FuelPricePlan As Double = 0
            Double.TryParse(txtFuel_PricePlan.Text, bool_FuelPricePlan)

            If bool_FuelPricePlan Then
                d_FuelPricePlan = Double.Parse(txtFuel_PricePlan.Text)
                txtFuel_PricePlan.Text = FormatNumber(txtFuel_PricePlan.Text, 0)
            Else
                txtFuel_PricePlan.Text = ""
            End If

            getTotalPrice()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub txtPrice_TripPlan_TextChanged(sender As Object, e As EventArgs) Handles txtPrice_TripPlan.TextChanged
        Try
            MaintainScrollPositionOnPostBack = True

            Dim bool_PriceTripPlan As Boolean
            Dim d_PriceTripPlan As Double = 0
            Double.TryParse(txtPrice_TripPlan.Text, bool_PriceTripPlan)

            If bool_PriceTripPlan Then
                d_PriceTripPlan = Double.Parse(txtPrice_TripPlan.Text)
                txtPrice_TripPlan.Text = FormatNumber(txtPrice_TripPlan.Text, 0)
            Else
                txtPrice_TripPlan.Text = ""
            End If

            getTotalPrice()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub txtPrice_TollPlan_TextChanged(sender As Object, e As EventArgs) Handles txtPrice_TollPlan.TextChanged
        Try
            MaintainScrollPositionOnPostBack = True

            Dim bool_PriceTollPlan As Boolean
            Dim d_PriceTollPlan As Double = 0
            Double.TryParse(txtPrice_TollPlan.Text, bool_PriceTollPlan)

            If bool_PriceTollPlan Then
                d_PriceTollPlan = Double.Parse(txtPrice_TollPlan.Text)
                txtPrice_TollPlan.Text = FormatNumber(txtPrice_TollPlan.Text, 0)
            Else
                txtPrice_TollPlan.Text = ""
            End If

            getTotalPrice()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub txtPrice_FeePlan_TextChanged(sender As Object, e As EventArgs) Handles txtPrice_FeePlan.TextChanged
        Try
            MaintainScrollPositionOnPostBack = True

            Dim bool_PriceFeePlan As Boolean
            Dim d_PriceFeePlan As Double = 0
            Double.TryParse(txtPrice_FeePlan.Text, bool_PriceFeePlan)

            If bool_PriceFeePlan Then
                d_PriceFeePlan = Double.Parse(txtPrice_FeePlan.Text)
                txtPrice_FeePlan.Text = FormatNumber(txtPrice_FeePlan.Text, 0)
            Else
                txtPrice_FeePlan.Text = ""
            End If

            getTotalPrice()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub txtPrice_CooliePlan_TextChanged(sender As Object, e As EventArgs) Handles txtPrice_CooliePlan.TextChanged
        Try
            MaintainScrollPositionOnPostBack = True

            Dim bool_PriceCooliePlan As Boolean
            Dim d_PriceCooliePlan As Double = 0
            Double.TryParse(txtPrice_CooliePlan.Text, bool_PriceCooliePlan)

            If bool_PriceCooliePlan Then
                d_PriceCooliePlan = Double.Parse(txtPrice_CooliePlan.Text)
                txtPrice_CooliePlan.Text = FormatNumber(txtPrice_CooliePlan.Text, 0)
            Else
                txtPrice_CooliePlan.Text = ""
            End If

            getTotalPrice()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub txtPrice_PJRPlan_TextChanged(sender As Object, e As EventArgs) Handles txtPrice_PJRPlan.TextChanged
        Try
            MaintainScrollPositionOnPostBack = True

            Dim bool_PricePJRPlan As Boolean
            Dim d_PricePJRPlan As Double = 0
            Double.TryParse(txtPrice_PJRPlan.Text, bool_PricePJRPlan)

            If bool_PricePJRPlan Then
                d_PricePJRPlan = Double.Parse(txtPrice_PJRPlan.Text)
                txtPrice_PJRPlan.Text = FormatNumber(txtPrice_PJRPlan.Text, 0)
            Else
                txtPrice_PJRPlan.Text = ""
            End If

            getTotalPrice()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub txtPrice_TenurePlan_TextChanged(sender As Object, e As EventArgs) Handles txtPrice_TenurePlan.TextChanged
        Try
            MaintainScrollPositionOnPostBack = True

            Dim bool_PriceTenurePlan As Boolean
            Dim d_PriceTenurePlan As Double = 0
            Double.TryParse(txtPrice_TenurePlan.Text, bool_PriceTenurePlan)

            If bool_PriceTenurePlan Then
                d_PriceTenurePlan = Double.Parse(txtPrice_TenurePlan.Text)
                txtPrice_TenurePlan.Text = FormatNumber(txtPrice_TenurePlan.Text, 0)
            Else
                txtPrice_TenurePlan.Text = ""
            End If

            getTotalPrice()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub txtPrice_WastePlan_TextChanged(sender As Object, e As EventArgs) Handles txtPrice_WastePlan.TextChanged
        Try
            MaintainScrollPositionOnPostBack = True

            Dim bool_PriceWastePlan As Boolean
            Dim d_PriceWastePlan As Double = 0
            Double.TryParse(txtPrice_WastePlan.Text, bool_PriceWastePlan)

            If bool_PriceWastePlan Then
                d_PriceWastePlan = Double.Parse(txtPrice_WastePlan.Text)
                txtPrice_WastePlan.Text = FormatNumber(txtPrice_WastePlan.Text, 0)
            Else
                txtPrice_WastePlan.Text = ""
            End If

            getTotalPrice()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub txtPrice_AssistPlan_TextChanged(sender As Object, e As EventArgs) Handles txtPrice_AssistPlan.TextChanged
        Try
            MaintainScrollPositionOnPostBack = True

            Dim bool_PriceAssistPlan As Boolean
            Dim d_PriceAssistPlan As Double = 0
            Double.TryParse(txtPrice_AssistPlan.Text, bool_PriceAssistPlan)

            If bool_PriceAssistPlan Then
                d_PriceAssistPlan = Double.Parse(txtPrice_AssistPlan.Text)
                txtPrice_AssistPlan.Text = FormatNumber(txtPrice_AssistPlan.Text, 0)
            Else
                txtPrice_AssistPlan.Text = ""
            End If

            getTotalPrice()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub btnAddDetail_Click(sender As Object, e As EventArgs) Handles btnAddDetail.Click
        Try
            MaintainScrollPositionOnPostBack = True

            'Validasi form yang harus di isi.
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtTripNo_Plan.Text) Then
                strErrorMessage += "Trip No Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(rbDeliveryType.Text) Then
                strErrorMessage += "Delivery Type Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCustomerTo.Text) Then
                strErrorMessage += "Customer To Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtDestination.Text) Then
                strErrorMessage += "Destination To Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCustomerFrom.Text) Then
                strErrorMessage += "Customer From Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtStartDateTime_Plan.Text) Then
                strErrorMessage += "Start Date Time Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtFinishDateTime_Plan.Text) Then
                strErrorMessage += "Finish Date Time Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtKM_Plan.Text) Then
                strErrorMessage += "KM Plan Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtFuel_LiterPlan.Text) Then
                strErrorMessage += "Fuel Liter Plan Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtFuel_PricePlan.Text) Then
                strErrorMessage += "Fuel Price Plan Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtPrice_TripPlan.Text) Then
                strErrorMessage += "Price Trip Plan Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtPrice_TollPlan.Text) Then
                strErrorMessage += "Price Toll Plan Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtPrice_FeePlan.Text) Then
                strErrorMessage += "Price Fee Plan Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtPrice_CooliePlan.Text) Then
                strErrorMessage += "Coolie Plan Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtPrice_PJRPlan.Text) Then
                strErrorMessage += "Price PJR Plan Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtPrice_TenurePlan.Text) Then
                strErrorMessage += "Price Tenure Plan Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtPrice_WastePlan.Text) Then
                strErrorMessage += "Price Wast Plan Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtTotal_PricePlan.Text) Then
                strErrorMessage += "Total Price Plan Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim gridDetailTripColumn As DataTable
            gridDetailTripColumn = ViewState("GridTrip")

            Dim startConv As DateTime = Convert.ToDateTime(txtStartDateTime_Plan.Text)
            Dim finishConv As DateTime = Convert.ToDateTime(txtFinishDateTime_Plan.Text)
            Dim startString As String = startConv.ToString("yyyy-MM-dd HH:mm:ss")
            Dim finishString As String = finishConv.ToString("yyyy-MM-dd HH:mm:ss")
            Session("Fk_CustomerTo") = hfCustomerTo.Value
            Dim dataRowDetailTrip As DataRow
            dataRowDetailTrip = gridDetailTripColumn.NewRow()
            dataRowDetailTrip("TripNo_Plan") = txtTripNo_Plan.Text
            Session("txtTripNo_Plan") = txtTripNo_Plan.Text
            dataRowDetailTrip("DeliveryType_Plan") = rbDeliveryType.SelectedValue
            Session("DeliveryType") = rbDeliveryType.SelectedValue
            dataRowDetailTrip("Fk_CustomerTo") = hfCustomerTo.Value
            Session("hfCustomerTo") = hfCustomerTo.Value
            dataRowDetailTrip("CustomerToName") = txtCustomerTo.Text
            Session("txtCustomerTo") = txtCustomerTo.Text
            dataRowDetailTrip("Fk_Destination") = hfDestination.Value
            Session("hfDestination") = hfDestination.Value
            dataRowDetailTrip("Destination") = txtDestination.Text
            Session("txtDestination") = txtDestination.Text
            dataRowDetailTrip("Fk_CustomerFrom") = hfCustomerFrom.Value
            dataRowDetailTrip("CustomerFromName") = txtCustomerFrom.Text
            dataRowDetailTrip("StartDateTime_Plan") = startString
            dataRowDetailTrip("FinishDateTime_Plan") = finishString
            dataRowDetailTrip("KM_Plan") = txtKM_Plan.Text
            dataRowDetailTrip("Fuel_LiterPlan") = txtFuel_LiterPlan.Text
            dataRowDetailTrip("Fuel_PricePlan") = txtFuel_PricePlan.Text
            dataRowDetailTrip("Price_TripPlan") = txtPrice_TripPlan.Text
            dataRowDetailTrip("Price_TollPlan") = txtPrice_TollPlan.Text
            dataRowDetailTrip("Price_FeePlan") = txtPrice_FeePlan.Text
            dataRowDetailTrip("Price_CooliePlan") = txtPrice_CooliePlan.Text
            dataRowDetailTrip("Price_PJRPlan") = txtPrice_PJRPlan.Text
            dataRowDetailTrip("Price_TenurePlan") = txtPrice_TenurePlan.Text
            dataRowDetailTrip("Price_WastePlan") = txtPrice_WastePlan.Text
            dataRowDetailTrip("Price_AssistPlan") = txtPrice_AssistPlan.Text
            dataRowDetailTrip("Total_PricePlan") = txtTotal_PricePlan.Text
            dataRowDetailTrip("Decription_DetailTrip") = txtDescriptionDetailTrip.Text
            dataRowDetailTrip("DeliveryType_Plan") = rbDeliveryType.SelectedValue

            gridDetailTripColumn.Rows.Add(dataRowDetailTrip)

            'dataRowDetailTrip = gridDetailTripColumn.NewRow()
            txtTripNo_Plan.Text = 0
            rbDeliveryType.ClearSelection()
            hfCustomerTo.Value = ""
            txtCustomerTo.Text = ""
            hfDestination.Value = ""
            txtDestination.Text = ""
            hfCustomerFrom.Value = ""
            txtCustomerFrom.Text = ""
            txtStartDateTime_Plan.Text = ""
            txtFinishDateTime_Plan.Text = ""
            txtKM_Plan.Text = ""
            txtFuel_LiterPlan.Text = ""
            txtFuel_PricePlan.Text = 0
            txtPrice_TripPlan.Text = 0
            txtPrice_TollPlan.Text = 0
            txtPrice_FeePlan.Text = 0
            txtPrice_CooliePlan.Text = 0
            txtPrice_PJRPlan.Text = 0
            txtPrice_TenurePlan.Text = 0
            txtPrice_WastePlan.Text = 0
            txtPrice_AssistPlan.Text = 0
            txtTotal_PricePlan.Text = 0
            txtDescriptionDetailTrip.Text = ""

            If String.IsNullOrEmpty(gridDetailTripColumn.Rows(0).Item(0).ToString) Then
                gridDetailTripColumn.Rows.RemoveAt(0)
            End If

            ViewState("GridTrip") = gridDetailTripColumn
            ViewState("DetailTrip") = gridDetailTripColumn
            gvTrip.DataSource = gridDetailTripColumn

            gvTrip.DataBind()

            disableFormDetailTrip()
            enableFormDetailItem()
            btnAddDetail.Enabled = False
            btnAddDetail2.Enabled = True

            ddlTypeOfItem.Enabled = True
            HideFromDetailItem()
            'Filter dropdown list type of item, base on delivery tyoe
            If Session("DeliveryType") = "Eksternal" Then
                ddlTypeOfItem.Items.FindByValue("Sample Item").Enabled = False
                ddlTypeOfItem.Items.FindByValue("Ruislag Delivery Note").Enabled = False
                ddlTypeOfItem.Items.FindByValue("Asset Mutation").Enabled = False

                ddlTypeOfItem.Items.FindByValue("Sales Order").Enabled = True
                ' ddlTypeOfItem.Items.FindByValue("Write Off").Enabled = True
            Else
                ddlTypeOfItem.Items.FindByValue("Sample Item").Enabled = True
                ddlTypeOfItem.Items.FindByValue("Ruislag Delivery Note").Enabled = True
                ddlTypeOfItem.Items.FindByValue("Asset Mutation").Enabled = True

                ddlTypeOfItem.Items.FindByValue("Sales Order").Enabled = False
                'ddlTypeOfItem.Items.FindByValue("Write Off").Enabled = False
            End If
        Catch ex As Exception
            MaintainScrollPositionOnPostBack = False
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtSalesOrder_Changed(sender As Object, e As EventArgs) Handles txtSalesOrder.TextChanged
        MaintainScrollPositionOnPostBack = True

        Session("Fk_TrSalesOrderHeader") = hfSalesOrder.Value

        Dim getSO As New clsSales
        getSO.PkSalesOrder = Session("Fk_TrSalesOrderHeader")
        If getSO.RetrieveSalesOrderbypk(strErrorMessage) Then
            txtDescriptionSO.Text = getSO.DescriptionSalesOrder
        End If
    End Sub

    Protected Sub txtWriteOff_Changed(sender As Object, e As EventArgs) Handles txtWriteOff.TextChanged
        MaintainScrollPositionOnPostBack = True

        Session("Fk_WriteOff") = hfWriteOff.Value

        Dim getWO As New ClsAsset
        getWO.Pk_TrAssetWriteOff = Session("Fk_WriteOff")
        If getWO.RetrieveAssetSalesbypk(strErrorMessage) Then
            txtDescriptionWO.Text = getWO.Description_AssetSales
        End If
    End Sub

    Protected Sub txtWarehouse_TextChanged(sender As Object, e As EventArgs) Handles txtWarehouse.TextChanged
        MaintainScrollPositionOnPostBack = True

        Session("Fk_Warehouse") = hfWarehouse.Value
    End Sub

    Protected Sub txtItem_TextChanged(sender As Object, e As EventArgs) Handles txtItem.TextChanged
        MaintainScrollPositionOnPostBack = True

        Session("Fk_TrSalesOrderDetail") = hfSalesOrderDetail.Value
        Dim DeliveryType As String = Session("DeliveryType")

        If DeliveryType = "Eksternal" Then
            Dim getItem As New clsExpedisi
            getItem.Fk_TrSalesOrderDetail_DPH = Session("Fk_TrSalesOrderDetail")
            If getItem.RetrieveItem_ByPkSODetail(strErrorMessage) Then
                hfSalesOrderDetail.Value = getItem.Fk_TrSalesOrderDetail_DPH
                hfItem.Value = getItem.Fk_MsItem
                txtItem.Text = getItem.ItemParentName
                txtItemCode.Text = getItem.ItemParentCode
                txtSalesQuotationCode.Text = getItem.SalesQuotationCode_DPH
                txtQuantityPlan.Text = getItem.Quantity_Plan
                lblUomName.Text = getItem.UoMName_Plan

                hfWarehouse.Value = 0
                txtWarehouse.Text = "-"
                hfDeliveryNote.Value = 0
                txtDeliveryNote.Text = "-"
                hfWriteOff.Value = 0
                txtWriteOff.Text = "-"
                txtDescriptionWO.Text = "-"
                hfAssetSalesDetail.Value = 0
                hfAssetRegistration.Value = 0
                hfMutation.Value = 0
                txtAssetRegristation.Text = "-"
                txtAssetCode.Text = "-"
                txtMutationCode.Text = "-"

                txtItemCode.Attributes.Add("readonly", "readonly")
                txtSalesQuotationCode.Attributes.Add("readonly", "readonly")
                lblUomName.Attributes.Add("readonly", "readonly")
                txtQuantityPlan.Attributes.Remove("readonly")
            End If
        Else
            Dim getItem As New clsExpedisi
            getItem.Fk_WarehouseDPLAN = Session("Fk_Warehouse")
            If getItem.DeliveryPlan_RetrievePopItemByPkWH(strErrorMessage) Then
                hfItem.Value = getItem.Fk_MsItem
                txtItem.Text = getItem.ItemParentName
                txtItemCode.Text = getItem.ItemParentCode
                txtQuantityPlan.Text = getItem.Quantity_Plan
                hfWarehouse.Value = getItem.Fk_WarehouseDPLAN
                lblUomName.Text = getItem.UoMName_Plan

                hfDeliveryNote.Value = 0
                txtDeliveryNote.Text = "-"
                hfSalesOrder.Value = 0
                hfSalesOrderDetail.Value = 0
                txtSalesOrder.Text = "-"
                txtDescriptionSO.Text = "-"
                txtSalesQuotationCode.Text = "-"
                hfWriteOff.Value = 0
                txtWriteOff.Text = "-"
                txtDescriptionWO.Text = "-"
                hfAssetSalesDetail.Value = 0
                hfAssetRegistration.Value = 0
                hfMutation.Value = 0
                txtAssetRegristation.Text = "-"
                txtAssetCode.Text = "-"
                txtMutationCode.Text = "-"

                txtItemCode.Attributes.Add("readonly", "readonly")
                lblUomName.Attributes.Add("readonly", "readonly")
                txtQuantityPlan.Attributes.Remove("readonly")
            End If
        End If

    End Sub

    Protected Sub txtAssetRegristation_TextChanged(sender As Object, e As EventArgs) Handles txtAssetRegristation.TextChanged
        MaintainScrollPositionOnPostBack = True
        Session("Fk_Mutation") = hfMutation.Value
        Dim getAsset As New clsExpedisi
        Dim DeliveryType As String = Session("DeliveryType")

        If DeliveryType = "Eksternal" Then
            getAsset.Fk_TrAssetWriteOffDPlan = Session("Fk_WriteOff")
            If getAsset.DeliverySchedulePlan_RetrieveAssetSalesDetailByPkWO(strErrorMessage) Then
                hfAssetSalesDetail.Value = getAsset.Fk_TrAssetSalesDetailDplan
                hfAssetRegistration.Value = getAsset.Fk_TrAssetRegistrationDplan
                txtAssetRegristation.Text = getAsset.AssetRegistrationNameDPlan
                txtAssetCode.Text = getAsset.AssetRegistrationCodeDPlan
                txtQuantityPlan.Text = 1

                hfMutation.Value = 0
                txtMutationCode.Text = "-"
                hfWarehouse.Value = 0
                txtWarehouse.Text = "-"
                hfSalesOrder.Value = 0
                txtSalesOrder.Text = "-"
                txtDescriptionSO.Text = "-"
                hfWarehouse.Value = 0
                txtSalesQuotationCode.Text = "-"
                hfSalesOrderDetail.Value = 0
                hfItem.Value = 0
                txtItem.Text = "-"
                txtItemCode.Text = "-"
                lblUomName.Text = "-"
                hfDeliveryNote.Value = 0
                txtDeliveryNote.Text = "-"

                txtAssetCode.Attributes.Add("readonly", "readonly")
                txtQuantityPlan.Attributes.Add("readonly", "readonly")

            End If
        Else
            getAsset.Fk_TrAssetMutationDPlan = Session("Fk_Mutation")
            If getAsset.RetrieveAssetMutation_DeliverySchedulePlan(strErrorMessage) Then
                hfMutation.Value = getAsset.Fk_TrAssetMutationDPlan
                txtMutationCode.Text = getAsset.Code_AssetMutationPlan
                hfAssetRegistration.Value = getAsset.Fk_TrAssetRegistrationDplan
                txtAssetRegristation.Text = getAsset.AssetRegistrationNameDPlan
                txtAssetCode.Text = getAsset.AssetRegistrationCodeDPlan
                txtQuantityPlan.Text = 1

                hfWarehouse.Value = 0
                txtWarehouse.Text = "-"
                hfSalesOrder.Value = 0
                txtSalesOrder.Text = "-"
                txtDescriptionSO.Text = "-"
                hfWarehouse.Value = 0
                hfWriteOff.Value = 0
                txtWriteOff.Text = "-"
                txtDescriptionWO.Text = "-"
                hfAssetSalesDetail.Value = 0
                txtSalesQuotationCode.Text = "-"
                hfSalesOrderDetail.Value = 0
                hfItem.Value = 0
                txtItem.Text = "-"
                txtItemCode.Text = "-"
                lblUomName.Text = "-"
                hfDeliveryNote.Value = 0
                txtDeliveryNote.Text = "-"

                txtQuantityPlan.Attributes.Add("readonly", "readonly")
                txtMutationCode.Attributes.Add("readonly", "readonly")

            End If
        End If
    End Sub

    Protected Sub ddlTypeOfItem_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlTypeOfItem.SelectedIndexChanged
        If ddlTypeOfItem.SelectedValue = "Sales Order" Then
            TableDetailItem.Attributes.Add("Style", "display:true")
            ClearAllValueDetailItem()

            'Sales Order
            SelectDN.Attributes.Add("Style", "display:none")
            SelectWH.Attributes.Add("Style", "display:none")
            SelectWO.Attributes.Add("Style", "display:none")
            DescriptionAssetSales.Attributes.Add("Style", "display:none")
            SelectAsset.Attributes.Add("Style", "display:none")
            AssetCode.Attributes.Add("Style", "display:none")
            MutationCode.Attributes.Add("Style", "display:none")

            SelectSO.Attributes.Add("Style", "display:true")
            DescSO.Attributes.Add("Style", "display:true")
            SelectItem.Attributes.Add("Style", "display:true")
            SalesQuot.Attributes.Add("Style", "display:true")
            ItemCode.Attributes.Add("Style", "display:true")
            lblUomName.Attributes.Add("Style", "display:true")
            Quantity.Attributes.Add("Style", "display:true")

        ElseIf ddlTypeOfItem.SelectedValue = "Write Off" Then
            TableDetailItem.Attributes.Add("Style", "display:true")
            ClearAllValueDetailItem()

            'Write Off
            SelectDN.Attributes.Add("Style", "display:none")
            SelectWH.Attributes.Add("Style", "display:none")
            SelectSO.Attributes.Add("Style", "display:none")
            DescSO.Attributes.Add("Style", "display:none")
            SelectItem.Attributes.Add("Style", "display:none")
            SalesQuot.Attributes.Add("Style", "display:none")
            ItemCode.Attributes.Add("Style", "display:none")
            lblUomName.Attributes.Add("Style", "display:none")
            MutationCode.Attributes.Add("Style", "display:none")

            SelectWO.Attributes.Add("Style", "display:true")
            SelectAsset.Attributes.Add("Style", "display:true")
            DescriptionAssetSales.Attributes.Add("Style", "display:true")
            AssetCode.Attributes.Add("Style", "display:true")
            Quantity.Attributes.Add("Style", "display:true")

        ElseIf ddlTypeOfItem.SelectedValue = "Sample Item" Then
            TableDetailItem.Attributes.Add("Style", "display:true")
            ClearAllValueDetailItem()

            'sample item
            SelectDN.Attributes.Add("Style", "display:none")
            SelectSO.Attributes.Add("Style", "display:none")
            DescSO.Attributes.Add("Style", "display:none")
            SelectWO.Attributes.Add("Style", "display:none")
            DescriptionAssetSales.Attributes.Add("Style", "display:none")
            SalesQuot.Attributes.Add("Style", "display:none")
            SelectAsset.Attributes.Add("Style", "display:none")
            AssetCode.Attributes.Add("Style", "display:none")
            MutationCode.Attributes.Add("Style", "display:none")

            SelectWH.Attributes.Add("Style", "display:true")
            SelectItem.Attributes.Add("Style", "display:true")
            ItemCode.Attributes.Add("Style", "display:true")
            Quantity.Attributes.Add("Style", "display:true")

        ElseIf ddlTypeOfItem.SelectedValue = "Ruislag Delivery Note" Then
            TableDetailItem.Attributes.Add("Style", "display:true")
            ClearAllValueDetailItem()

            'tukar guling DN
            SelectSO.Attributes.Add("Style", "display:none")
            DescSO.Attributes.Add("Style", "display:none")
            SelectWO.Attributes.Add("Style", "display:none")
            DescriptionAssetSales.Attributes.Add("Style", "display:none")
            SalesQuot.Attributes.Add("Style", "display:none")
            SelectAsset.Attributes.Add("Style", "display:none")
            AssetCode.Attributes.Add("Style", "display:none")
            MutationCode.Attributes.Add("Style", "display:none")

            SelectDN.Attributes.Add("Style", "display:true")
            SelectWH.Attributes.Add("Style", "display:true")
            SelectItem.Attributes.Add("Style", "display:true")
            ItemCode.Attributes.Add("Style", "display:true")
            Quantity.Attributes.Add("Style", "display:true")

        ElseIf ddlTypeOfItem.SelectedValue = "Asset Mutation" Then
            TableDetailItem.Attributes.Add("Style", "display:true")
            ClearAllValueDetailItem()

            'asset mutation
            SelectDN.Attributes.Add("Style", "display:none")
            SelectWH.Attributes.Add("Style", "display:none")
            SelectSO.Attributes.Add("Style", "display:none")
            SelectWO.Attributes.Add("Style", "display:none")
            DescSO.Attributes.Add("Style", "display:none")
            DescriptionAssetSales.Attributes.Add("Style", "display:none")
            SalesQuot.Attributes.Add("Style", "display:none")
            SelectItem.Attributes.Add("Style", "display:none")
            ItemCode.Attributes.Add("Style", "display:none")

            SelectAsset.Attributes.Add("Style", "display:true")
            AssetCode.Attributes.Add("Style", "display:true")
            Quantity.Attributes.Add("Style", "display:true")
            MutationCode.Attributes.Add("Style", "display:true")

        ElseIf ddlTypeOfItem.SelectedValue = 0 Then
            HideFromDetailItem()
            ClearAllValueDetailItem()
        End If
    End Sub

    Protected Sub btnAddDetail2_Click(sender As Object, e As EventArgs) Handles btnAddDetail2.Click
        Try
            MaintainScrollPositionOnPostBack = True

            strErrorMessage = ""
            If Session("DeliveryType") = "Eksternal" Then
                If String.IsNullOrEmpty(txtSalesOrder.Text) Then
                    strErrorMessage += "Sales Order Must Be Filled In.<br />"
                End If
                If String.IsNullOrEmpty(txtItem.Text) Then
                    strErrorMessage += "Item Must Be Filled In.<br />"
                End If
                If String.IsNullOrEmpty(txtItemCode.Text) Then
                    strErrorMessage += "Item Code Order Must Be Filled In.<br />"
                End If
                If String.IsNullOrEmpty(txtSalesQuotationCode.Text) Then
                    strErrorMessage += "Sales Quotation Must Be Filled In.<br />"
                End If
                If String.IsNullOrEmpty(txtQuantityPlan.Text) Then
                    strErrorMessage += "Quantity Must Be Filled In.<br />"
                End If
            Else
                If String.IsNullOrEmpty(txtWarehouse.Text) Then
                    strErrorMessage += "Warehouse Must Be Filled In.<br />"
                End If
                If String.IsNullOrEmpty(txtItemCode.Text) Then
                    strErrorMessage += "Item Code Order Must Be Filled In.<br />"
                End If
                If String.IsNullOrEmpty(txtItemCode.Text) Then
                    strErrorMessage += "Item Code Order Must Be Filled In.<br />"
                End If
                If String.IsNullOrEmpty(txtQuantityPlan.Text) Then
                    strErrorMessage += "Quantity Must Be Filled In.<br />"
                End If
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
                MaintainScrollPositionOnPostBack = False
            Else
                MaintainScrollPositionOnPostBack = True
            End If
            Dim gridDetailTripColumn As DataTable
            gridDetailTripColumn = ViewState("GridTrip")
            Dim gridDetailItemColumn As DataTable
            gridDetailItemColumn = ViewState("GridItem")

            Dim dataRowDetailItem As DataRow
            Dim dataRowDetailTrip1 As DataRow
            dataRowDetailItem = gridDetailItemColumn.NewRow()
            dataRowDetailTrip1 = gridDetailTripColumn.NewRow()
            'Session("txtTripNo_Plan") = txtTripNo_Plan.Text
            'Session("TripNo_Plan") = Convert.ToInt32(gridDetailTripColumn.Rows.Item("TripNo_Plan")).ToString()
            'dataRowDetailTrip = gridDetailTripColumn.NewRow()
            'Dim TripNo_Plan As Integer = Convert.ToInt32(gridDetailTripColumn.Rows.Item("TripNo_Plan"))
            'Session("txtTripNo_Plan") = TripNo_Plan
            'Session("txtTripNo_Plan") = txtTripNo_Plan.Text
            dataRowDetailItem("TripNo_Plan") = Session("txtTripNo_Plan")
            dataRowDetailItem("DeliveryType_Plan") = Session("DeliveryType")
            dataRowDetailItem("TypesOfPurpose") = ddlTypeOfItem.SelectedValue
            dataRowDetailItem("Fk_MsWarehouse") = hfWarehouse.Value
            dataRowDetailItem("WarehouseName") = txtWarehouse.Text
            dataRowDetailItem("Fk_TrSalesOrderHeader") = hfSalesOrder.Value
            dataRowDetailItem("SalesOrderCode") = txtSalesOrder.Text
            dataRowDetailItem("Fk_TrAssetWriteOff") = hfWriteOff.Value
            dataRowDetailItem("Code_WriteOff") = txtWriteOff.Text
            dataRowDetailItem("Fk_TrAssetMutation") = hfMutation.Value
            dataRowDetailItem("Code_AssetMutation") = txtMutationCode.Text
            dataRowDetailItem("Fk_TrDeliveryNote") = hfDeliveryNote.Value
            dataRowDetailItem("DeliveryNoteCode") = txtDeliveryNote.Text
            dataRowDetailItem("SalesQuotationCode") = txtSalesQuotationCode.Text
            dataRowDetailItem("Fk_SalesOrderDetail") = hfSalesOrderDetail.Value
            dataRowDetailItem("Fk_MsItem") = hfItem.Value
            dataRowDetailItem("ItemParentName") = txtItem.Text
            dataRowDetailItem("ItemParentCode") = txtItemCode.Text
            dataRowDetailItem("Fk_TrAssetSalesDetail") = hfAssetSalesDetail.Value
            dataRowDetailItem("Fk_TrAssetRegistration") = hfAssetRegistration.Value
            dataRowDetailItem("AssetRegistrationName") = txtAssetRegristation.Text
            dataRowDetailItem("AssetRegistrationCode") = txtAssetCode.Text
            dataRowDetailItem("Quantity_Plan") = txtQuantityPlan.Text
            dataRowDetailItem("UomName") = lblUomName.Text
            dataRowDetailItem("Description_SO") = txtDescriptionSO.Text
            dataRowDetailItem("Fk_CustomerTo") = Session("hfCustomerTo")
            dataRowDetailItem("CustomerToName") = Session("txtCustomerTo")
            dataRowDetailItem("Fk_Destination") = Session("hfDestination")
            dataRowDetailItem("Destination") = Session("txtDestination")


            gridDetailItemColumn.Rows.Add(dataRowDetailItem)
            ddlTypeOfItem.SelectedValue = "0"
            hfWarehouse.Value = ""
            txtWarehouse.Text = ""
            hfSalesOrder.Value = ""
            txtSalesOrder.Text = ""
            hfWriteOff.Value = ""
            txtWriteOff.Text = ""
            hfMutation.Value = ""
            txtMutationCode.Text = ""
            hfDeliveryNote.Value = ""
            txtDeliveryNote.Text = ""
            txtSalesQuotationCode.Text = ""
            hfSalesOrderDetail.Value = ""
            hfItem.Value = ""
            txtItem.Text = ""
            txtItemCode.Text = ""
            hfAssetSalesDetail.Value = ""
            hfAssetRegistration.Value = ""
            txtAssetRegristation.Text = ""
            txtAssetCode.Text = ""
            txtQuantityPlan.Text = ""
            lblUomName.Text = ""
            txtDescriptionSO.Text = ""

            If String.IsNullOrEmpty(gridDetailItemColumn.Rows(0).Item(0).ToString) Then
                gridDetailItemColumn.Rows.RemoveAt(0)
            End If

            ViewState("GridItem") = gridDetailItemColumn
            ViewState("DetailItem") = gridDetailItemColumn
            gvItem.DataSource = gridDetailItemColumn
            gvItem.DataBind()

            btnInsertNewTrip.Enabled = True

        Catch ex As Exception
            MaintainScrollPositionOnPostBack = False
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnInsertNewTrip_Click(sender As Object, e As EventArgs) Handles btnInsertNewTrip.Click
        MaintainScrollPositionOnPostBack = True
        formInsertNewTrip()
    End Sub

    Protected Sub gvTrip_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvTrip.RowEditing
        Try
            MaintainScrollPositionOnPostBack = True
            formInsertNewTrip()

            gvTrip.EditIndex = e.NewEditIndex
            Dim dtHeader As New DataTable
            dtHeader = ViewState("GridTrip")
            gvTrip.DataSource = dtHeader
            gvTrip.DataBind()

            Dim RefNo1 As Label = gvTrip.Rows(gvTrip.EditIndex).FindControl("txtTripNo_Plan")
            Dim RefNo2 As Label = gvTrip.Rows(gvTrip.EditIndex).FindControl("txtDeliveryType_Plan")
            Dim RefNo3 As HiddenField = gvTrip.Rows(gvTrip.EditIndex).FindControl("hfCustomerTo")
            Dim RefNo4 As HiddenField = gvTrip.Rows(gvTrip.EditIndex).FindControl("hfDestination")
            Dim RefNo5 As HiddenField = gvTrip.Rows(gvTrip.EditIndex).FindControl("hfCusrtomerFrom")

            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("TripNo_Plan") = RefNo1.Text) And (dtHeader.Rows(i).Item("DeliveryType_Plan") = RefNo2.Text) And (dtHeader.Rows(i).Item("Fk_CustomerTo").ToString() = RefNo3.Value) And (dtHeader.Rows(i).Item("Fk_Destination") = RefNo4.Value) And (dtHeader.Rows(i).Item("Fk_CustomerFrom") = RefNo5.Value) Then
                        txtTripNo_Plan.Text = dtHeader.Rows(i).Item("TripNo_Plan")
                        rbDeliveryType.SelectedValue = dtHeader.Rows(i).Item("DeliveryType_Plan")
                        hfCustomerTo.Value = dtHeader.Rows(i).Item("Fk_CustomerTo")
                        txtCustomerTo.Text = dtHeader.Rows(i).Item("CustomerToName")
                        hfDestination.Value = dtHeader.Rows(i).Item("Fk_Destination")
                        txtDestination.Text = dtHeader.Rows(i).Item("Destination")
                        hfCustomerFrom.Value = dtHeader.Rows(i).Item("Fk_CustomerFrom")
                        txtCustomerFrom.Text = dtHeader.Rows(i).Item("CustomerFromName")
                        txtStartDateTime_Plan.Text = dtHeader.Rows(i).Item("StartDateTime_Plan")
                        txtFinishDateTime_Plan.Text = dtHeader.Rows(i).Item("FinishDateTime_Plan")
                        txtKM_Plan.Text = dtHeader.Rows(i).Item("KM_Plan")
                        txtFuel_LiterPlan.Text = dtHeader.Rows(i).Item("Fuel_LiterPlan")
                        txtFuel_PricePlan.Text = dtHeader.Rows(i).Item("Fuel_PricePlan")
                        txtPrice_TripPlan.Text = dtHeader.Rows(i).Item("Price_TripPlan")
                        txtPrice_TollPlan.Text = dtHeader.Rows(i).Item("Price_TollPlan")
                        txtPrice_FeePlan.Text = dtHeader.Rows(i).Item("Price_FeePlan")
                        txtPrice_CooliePlan.Text = dtHeader.Rows(i).Item("Price_CooliePlan")
                        txtPrice_PJRPlan.Text = dtHeader.Rows(i).Item("Price_PJRPlan")
                        txtPrice_TenurePlan.Text = dtHeader.Rows(i).Item("Price_TenurePlan")
                        txtPrice_WastePlan.Text = dtHeader.Rows(i).Item("Price_WastePlan")
                        txtPrice_AssistPlan.Text = dtHeader.Rows(i).Item("Price_AssistPlan")
                        txtTotal_PricePlan.Text = dtHeader.Rows(i).Item("Total_PricePlan")
                        txtDescriptionDetailTrip.Text = dtHeader.Rows(i).Item("Decription_DetailTrip")
                        dtHeader.Rows.Remove(dtHeader.Rows(i))
                        Exit For
                    End If
                Next
            End If

            gvTrip.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then

                Dim dataRowDetailTrip As DataRow
                dataRowDetailTrip = dtHeader.NewRow()
                dataRowDetailTrip("TripNo_Plan") = 0
                dataRowDetailTrip("DeliveryType_Plan") = ""
                dataRowDetailTrip("Fk_CustomerTo") = 0
                dataRowDetailTrip("CustomerToName") = ""
                dataRowDetailTrip("Fk_Destination") = 0
                dataRowDetailTrip("Destination") = ""
                dataRowDetailTrip("Fk_CustomerFrom") = 0
                dataRowDetailTrip("CustomerFromName") = ""
                dataRowDetailTrip("StartDateTime_Plan") = Date.Parse("01-01-1900")
                dataRowDetailTrip("FinishDateTime_Plan") = Date.Parse("01-01-1900")
                dataRowDetailTrip("KM_Plan") = 0.00
                dataRowDetailTrip("Fuel_LiterPlan") = 0.00
                dataRowDetailTrip("Fuel_PricePlan") = 0.00
                dataRowDetailTrip("Price_TripPlan") = 0.00
                dataRowDetailTrip("Price_TollPlan") = 0.00
                dataRowDetailTrip("Price_FeePlan") = 0.00
                dataRowDetailTrip("Price_CooliePlan") = 0.00
                dataRowDetailTrip("Price_PJRPlan") = 0.00
                dataRowDetailTrip("Price_TenurePlan") = 0.00
                dataRowDetailTrip("Price_WastePlan") = 0.00
                dataRowDetailTrip("Price_AssistPlan") = 0.00
                dataRowDetailTrip("Total_PricePlan") = 0.00
                dataRowDetailTrip("Decription_DetailTrip") = ""
                dtHeader.Rows.Add(dataRowDetailTrip)

                ViewState("GridTrip") = dtHeader
                gvTrip.DataSource = dtHeader
                gvTrip.DataBind()
            Else
                ViewState("GridTrip") = dtHeader
                gvTrip.DataSource = dtHeader
                gvTrip.DataBind()
            End If

        Catch ex As Exception
            gvTrip.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvTrip_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvTrip.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvTrip_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvTrip.RowDeleting
        Try
            Dim dtHeader As New DataTable
            dtHeader = ViewState("GridTrip")
            Dim RefNo As String = dtHeader.Rows(e.RowIndex).Item("TripNo_Plan")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("GridTrip") = dtHeader

                gvTrip.Rows(0).Cells(20).Visible = False
                gvTrip.Rows(0).Cells(21).Visible = False
                gvTrip.DataSource = dtHeader
                gvTrip.DataBind()
            Else
                ViewState("GridTrip") = dtHeader
                gvTrip.DataSource = dtHeader
                gvTrip.DataBind()
            End If
            enableFormDetailTrip()
            btnAddDetail.Enabled = True
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvItem_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvItem.RowEditing
        Try
            MaintainScrollPositionOnPostBack = True
            'formInsertNewItem()

            gvItem.EditIndex = e.NewEditIndex
            Dim dtHeader As New DataTable
            dtHeader = ViewState("GridItem")

            gvItem.DataSource = dtHeader
            gvItem.DataBind()

            Dim RefNo1 As Label = gvItem.Rows(gvItem.EditIndex).FindControl("txtTripNo_Plan")
            Dim RefNo2 As Label = gvItem.Rows(gvItem.EditIndex).FindControl("txtDeliveryType")
            Dim RefNo3 As HiddenField = gvItem.Rows(gvItem.EditIndex).FindControl("hfCustomerTo")
            Dim RefNo4 As HiddenField = gvItem.Rows(gvItem.EditIndex).FindControl("hfDestination")
            Dim RefNo5 As HiddenField = gvItem.Rows(gvItem.EditIndex).FindControl("hfCusrtomerFrom")
            Dim RefNo6 As String = Session("txtTripNo_Plan")
            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("TripNo_Plan") = RefNo1.Text) And (dtHeader.Rows(i).Item("DeliveryType_Plan") = RefNo2.Text) Then
                        'txtTripNo_Plan.Text = dtHeader.Rows(i).Item("TripNo_Plan")
                        txtTripNo_Plan.Text = Session("txtTripNo_Plan")
                        'Session("txtTripNo_Plan") = dtHeader.Rows(i).Item("TripNo_Plan")
                        rbDeliveryType.SelectedValue = dtHeader.Rows(i).Item("DeliveryType_Plan")
                        Session("DeliveryType") = dtHeader.Rows(i).Item("DeliveryType_Plan")
                        ddlTypeOfItem.SelectedValue = dtHeader.Rows(i).Item("TypesOfPurpose")
                        hfDeliveryNote.Value = dtHeader.Rows(i).Item("Fk_TrDeliveryNote")
                        txtDeliveryNote.Text = dtHeader.Rows(i).Item("DeliveryNoteCode")
                        hfWarehouse.Value = dtHeader.Rows(i).Item("Fk_MsWarehouse")
                        Session("Fk_Warehouse") = dtHeader.Rows(i).Item("Fk_MsWarehouse")
                        txtWarehouse.Text = dtHeader.Rows(i).Item("WarehouseName")
                        hfSalesOrder.Value = dtHeader.Rows(i).Item("Fk_TrSalesOrderHeader")
                        txtSalesOrder.Text = dtHeader.Rows(i).Item("SalesOrderCode")
                        hfWriteOff.Value = dtHeader.Rows(i).Item("Fk_TrAssetWriteOff")
                        txtWriteOff.Text = dtHeader.Rows(i).Item("Code_WriteOff")
                        txtDescriptionSO.Text = dtHeader.Rows(i).Item("Description_SO")
                        hfSalesOrderDetail.Value = dtHeader.Rows(i).Item("Fk_SalesOrderDetail")
                        hfItem.Value = dtHeader.Rows(i).Item("Fk_MsItem")
                        txtItem.Text = dtHeader.Rows(i).Item("Fk_MsItem")
                        hfAssetSalesDetail.Value = dtHeader.Rows(i).Item("Fk_TrAssetSalesDetail")
                        hfAssetRegistration.Value = dtHeader.Rows(i).Item("Fk_TrAssetRegistration")
                        hfMutation.Value = dtHeader.Rows(i).Item("Fk_TrAssetMutation")
                        txtAssetRegristation.Text = dtHeader.Rows(i).Item("AssetRegistrationName")
                        txtAssetCode.Text = dtHeader.Rows(i).Item("AssetRegistrationCode")
                        txtMutationCode.Text = dtHeader.Rows(i).Item("Code_AssetMutation")
                        txtSalesQuotationCode.Text = dtHeader.Rows(i).Item("SalesQuotationCode")
                        txtItemCode.Text = dtHeader.Rows(i).Item("ItemParentCode")
                        txtQuantityPlan.Text = dtHeader.Rows(i).Item("Quantity_Plan")
                        dtHeader.Rows.Remove(dtHeader.Rows(i))
                        Exit For
                    End If
                Next
            End If
            formInsertNewItem()
            gvItem.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then

                Dim dataRowDetailTrip As DataRow
                dataRowDetailTrip = dtHeader.NewRow()
                dataRowDetailTrip("TripNo_Plan") = 0
                dataRowDetailTrip("DeliveryType_Plan") = ""
                dataRowDetailTrip("TypesOfPurpose") = ""
                dataRowDetailTrip("Fk_TrDeliveryNote") = 0
                dataRowDetailTrip("DeliveryNoteCode") = ""
                dataRowDetailTrip("Fk_MsWarehouse") = 0
                dataRowDetailTrip("WarehouseName") = ""
                dataRowDetailTrip("Fk_TrSalesOrderHeader") = 0
                dataRowDetailTrip("SalesOrderCode") = ""
                dataRowDetailTrip("Fk_TrAssetWriteOff") = 0
                dataRowDetailTrip("Code_WriteOff") = ""
                dataRowDetailTrip("Description_SO") = ""
                dataRowDetailTrip("Fk_SalesOrderDetail") = 0
                dataRowDetailTrip("Fk_MsItem") = 0
                dataRowDetailTrip("Fk_TrAssetSalesDetail") = 0
                dataRowDetailTrip("Fk_TrAssetRegistration") = 0
                dataRowDetailTrip("Fk_TrAssetMutation") = 0
                dataRowDetailTrip("AssetRegistrationName") = ""
                dataRowDetailTrip("AssetRegistrationCode") = ""
                dataRowDetailTrip("Code_AssetMutation") = ""
                dataRowDetailTrip("SalesQuotationCode") = ""
                dataRowDetailTrip("ItemParentCode") = ""
                dataRowDetailTrip("Quantity_Plan") = 0
                dtHeader.Rows.Add(dataRowDetailTrip)

                ViewState("GridItem") = dtHeader
                gvItem.DataSource = dtHeader
                gvItem.DataBind()
            Else
                ViewState("GridItem") = dtHeader
                gvItem.DataSource = dtHeader
                gvItem.DataBind()
            End If
            txtTripNo_Plan.Enabled = False

        Catch ex As Exception
            gvItem.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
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
            dtHeader = ViewState("GridItem")
            Dim RefNo As String = dtHeader.Rows(e.RowIndex).Item("TripNo_Plan")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("GridItem") = dtHeader

                gvItem.Rows(0).Cells(19).Visible = False
                gvItem.Rows(0).Cells(20).Visible = False
                gvItem.DataSource = dtHeader
                gvItem.DataBind()
            Else
                ViewState("GridItem") = dtHeader
                gvItem.DataSource = dtHeader
                gvItem.DataBind()
            End If

            btnAddDetail2.Enabled = True
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Sub disableFormDetailTrip()
        txtTripNo_Plan.Enabled = False
        rbDeliveryType.Enabled = False
        txtCustomerTo.Enabled = False
        btnBrowseCustomerTo.Enabled = False
        txtDestination.Enabled = False
        btnBrowseDestination.Enabled = False
        txtCustomerFrom.Enabled = False
        btnBrowseCustomerFrom.Enabled = False
        txtStartDateTime_Plan.Enabled = False
        txtFinishDateTime_Plan.Enabled = False
        txtDescriptionDetailTrip.Enabled = False
        txtKM_Plan.Enabled = False
        txtFuel_LiterPlan.Enabled = False
        txtFuel_PricePlan.Enabled = False
        txtPrice_TripPlan.Enabled = False
        txtPrice_TollPlan.Enabled = False
        txtPrice_FeePlan.Enabled = False
        txtPrice_CooliePlan.Enabled = False
        txtPrice_PJRPlan.Enabled = False
        txtPrice_TenurePlan.Enabled = False
        txtPrice_WastePlan.Enabled = False
        txtPrice_AssistPlan.Enabled = False
        txtTotal_PricePlan.Enabled = False
    End Sub
    Sub enableFormDetailTrip()
        txtTripNo_Plan.Enabled = True
        rbDeliveryType.Enabled = True
        txtCustomerTo.Enabled = True
        btnBrowseCustomerTo.Enabled = True
        txtDestination.Enabled = True
        btnBrowseDestination.Enabled = True
        txtCustomerFrom.Enabled = True
        btnBrowseCustomerFrom.Enabled = True
        txtStartDateTime_Plan.Enabled = True
        txtFinishDateTime_Plan.Enabled = True
        txtDescriptionDetailTrip.Enabled = True
        txtKM_Plan.Enabled = True
        txtFuel_LiterPlan.Enabled = True
        txtFuel_PricePlan.Enabled = True
        txtPrice_TripPlan.Enabled = True
        txtPrice_TollPlan.Enabled = True
        txtPrice_FeePlan.Enabled = True
        txtPrice_CooliePlan.Enabled = True
        txtPrice_PJRPlan.Enabled = True
        txtPrice_TenurePlan.Enabled = True
        txtPrice_WastePlan.Enabled = True
        txtPrice_AssistPlan.Enabled = True
        txtTotal_PricePlan.Enabled = True
    End Sub
    Sub disableFormDetailItem()
        txtSalesOrder.Enabled = False
        btnBrowseSalesOrder.Enabled = False
        txtDescriptionSO.Enabled = False
        txtWarehouse.Enabled = False
        btnBrowseWarehouse.Enabled = False
        txtItem.Enabled = False
        btnBrowseItem.Enabled = False
        txtItemCode.Enabled = False
        txtSalesQuotationCode.Enabled = False
        txtQuantityPlan.Enabled = False
        lblUomName.Enabled = False
    End Sub
    Sub enableFormDetailItem()
        If Session("DeliveryType") = "Eksternal" Then
            txtSalesOrder.Enabled = True
            btnBrowseSalesOrder.Enabled = True
            txtDescriptionSO.Enabled = True
            txtItem.Enabled = True
            btnBrowseItem.Enabled = True
            txtItemCode.Enabled = True
            txtSalesQuotationCode.Enabled = True
            txtQuantityPlan.Enabled = True
            lblUomName.Enabled = True
        Else
            txtItemCode.Enabled = True
            txtWarehouse.Enabled = True
            btnBrowseWarehouse.Enabled = True
            txtItem.Enabled = True
            btnBrowseItem.Enabled = True
            txtQuantityPlan.Enabled = True
            lblUomName.Enabled = True
        End If
    End Sub
    Sub HideFromDetailItem()
        If ddlTypeOfItem.SelectedValue = "Sales Order" Then
            TableDetailItem.Attributes.Add("Style", "display:true")
            'ClearAllValueDetailItem()

            'Sales Order
            SelectDN.Attributes.Add("Style", "display:none")
            SelectWH.Attributes.Add("Style", "display:none")
            SelectWO.Attributes.Add("Style", "display:none")
            DescriptionAssetSales.Attributes.Add("Style", "display:none")
            SelectAsset.Attributes.Add("Style", "display:none")
            AssetCode.Attributes.Add("Style", "display:none")
            MutationCode.Attributes.Add("Style", "display:none")

            SelectSO.Attributes.Add("Style", "display:true")
            DescSO.Attributes.Add("Style", "display:true")
            SelectItem.Attributes.Add("Style", "display:true")
            SalesQuot.Attributes.Add("Style", "display:true")
            ItemCode.Attributes.Add("Style", "display:true")
            lblUomName.Attributes.Add("Style", "display:true")
            Quantity.Attributes.Add("Style", "display:true")

        ElseIf ddlTypeOfItem.SelectedValue = "Write Off" Then
            TableDetailItem.Attributes.Add("Style", "display:true")
            'ClearAllValueDetailItem()

            'Write Off
            SelectDN.Attributes.Add("Style", "display:none")
            SelectWH.Attributes.Add("Style", "display:none")
            SelectSO.Attributes.Add("Style", "display:none")
            DescSO.Attributes.Add("Style", "display:none")
            SelectItem.Attributes.Add("Style", "display:none")
            SalesQuot.Attributes.Add("Style", "display:none")
            ItemCode.Attributes.Add("Style", "display:none")
            lblUomName.Attributes.Add("Style", "display:none")
            MutationCode.Attributes.Add("Style", "display:none")

            SelectWO.Attributes.Add("Style", "display:true")
            SelectAsset.Attributes.Add("Style", "display:true")
            DescriptionAssetSales.Attributes.Add("Style", "display:true")
            AssetCode.Attributes.Add("Style", "display:true")
            Quantity.Attributes.Add("Style", "display:true")

        ElseIf ddlTypeOfItem.SelectedValue = "Sample Item" Then
            TableDetailItem.Attributes.Add("Style", "display:true")
            'ClearAllValueDetailItem()

            'sample item
            SelectDN.Attributes.Add("Style", "display:none")
            SelectSO.Attributes.Add("Style", "display:none")
            DescSO.Attributes.Add("Style", "display:none")
            SelectWO.Attributes.Add("Style", "display:none")
            DescriptionAssetSales.Attributes.Add("Style", "display:none")
            SalesQuot.Attributes.Add("Style", "display:none")
            SelectAsset.Attributes.Add("Style", "display:none")
            AssetCode.Attributes.Add("Style", "display:none")
            MutationCode.Attributes.Add("Style", "display:none")

            SelectWH.Attributes.Add("Style", "display:true")
            SelectItem.Attributes.Add("Style", "display:true")
            ItemCode.Attributes.Add("Style", "display:true")
            Quantity.Attributes.Add("Style", "display:true")

        ElseIf ddlTypeOfItem.SelectedValue = "Ruislag Delivery Note" Then
            TableDetailItem.Attributes.Add("Style", "display:true")
            'ClearAllValueDetailItem()

            'tukar guling DN
            SelectSO.Attributes.Add("Style", "display:none")
            DescSO.Attributes.Add("Style", "display:none")
            SelectWO.Attributes.Add("Style", "display:none")
            DescriptionAssetSales.Attributes.Add("Style", "display:none")
            SalesQuot.Attributes.Add("Style", "display:none")
            SelectAsset.Attributes.Add("Style", "display:none")
            AssetCode.Attributes.Add("Style", "display:none")
            MutationCode.Attributes.Add("Style", "display:none")

            SelectDN.Attributes.Add("Style", "display:true")
            SelectWH.Attributes.Add("Style", "display:true")
            SelectItem.Attributes.Add("Style", "display:true")
            ItemCode.Attributes.Add("Style", "display:true")
            Quantity.Attributes.Add("Style", "display:true")

        ElseIf ddlTypeOfItem.SelectedValue = "Asset Mutation" Then
            TableDetailItem.Attributes.Add("Style", "display:true")
            'ClearAllValueDetailItem()

            'asset mutation
            SelectDN.Attributes.Add("Style", "display:none")
            SelectWH.Attributes.Add("Style", "display:none")
            SelectSO.Attributes.Add("Style", "display:none")
            SelectWO.Attributes.Add("Style", "display:none")
            DescSO.Attributes.Add("Style", "display:none")
            DescriptionAssetSales.Attributes.Add("Style", "display:none")
            SalesQuot.Attributes.Add("Style", "display:none")
            SelectItem.Attributes.Add("Style", "display:none")
            ItemCode.Attributes.Add("Style", "display:none")

            SelectAsset.Attributes.Add("Style", "display:true")
            AssetCode.Attributes.Add("Style", "display:true")
            Quantity.Attributes.Add("Style", "display:true")
            MutationCode.Attributes.Add("Style", "display:true")

        Else
            TableDetailItem.Attributes.Add("Style", "display:false")
            'HideFromDetailItem()
            ClearAllValueDetailItem()
        End If
    End Sub
    Sub ClearAllValueDetailItem()
        hfDeliveryNote.Value = 0
        txtDeliveryNote.Text = ""
        hfWarehouse.Value = 0
        txtWarehouse.Text = ""
        hfSalesOrder.Value = 0
        txtSalesOrder.Text = ""
        hfWriteOff.Value = 0
        txtWriteOff.Text = ""
        txtDescriptionWO.Text = ""
        txtDescriptionSO.Text = ""
        hfSalesOrderDetail.Value = 0
        hfItem.Value = 0
        txtItem.Text = ""
        hfAssetSalesDetail.Value = 0
        hfAssetRegistration.Value = 0
        txtAssetRegristation.Text = ""
        txtSalesQuotationCode.Text = ""
        txtItemCode.Text = ""
        txtAssetCode.Text = ""
        txtQuantityPlan.Text = ""
        lblUomName.Text = ""
        hfMutation.Value = 0
        txtMutationCode.Text = ""
    End Sub
    Sub formInsertNewTrip()
        ddlTypeOfItem.Enabled = False
        HideFromDetailItem()

        hfWarehouse.Value = Nothing
        txtWarehouse.Text = Nothing
        hfSalesOrder.Value = Nothing
        txtSalesOrder.Text = Nothing
        txtDescriptionSO.Text = Nothing
        hfSalesOrderDetail.Value = Nothing
        hfItem.Value = Nothing
        txtItem.Text = Nothing
        txtSalesQuotationCode.Text = Nothing
        txtItemCode.Text = Nothing
        txtQuantityPlan.Text = Nothing
        lblUomName.Text = Nothing

        enableFormDetailTrip()
        MaintainScrollPositionOnPostBack = False
        disableFormDetailItem()

        btnAddDetail.Enabled = True
        btnAddDetail2.Enabled = False
        btnInsertNewTrip.Enabled = False
    End Sub
    Sub formInsertNewItem()
        ddlTypeOfItem.Enabled = True
        HideFromDetailItem()

        'hfWarehouse.Value = Nothing
        'txtWarehouse.Text = Nothing
        'hfSalesOrder.Value = Nothing
        'txtSalesOrder.Text = Nothing
        'txtDescriptionSO.Text = Nothing
        'hfSalesOrderDetail.Value = Nothing
        'hfItem.Value = Nothing
        'txtItem.Text = Nothing
        'txtSalesQuotationCode.Text = Nothing
        'txtItemCode.Text = Nothing
        'txtQuantityPlan.Text = Nothing
        'lblUomName.Text = Nothing

        enableFormDetailItem()
        MaintainScrollPositionOnPostBack = False
        'disableFormDetailTrip()

        'btnAddDetail.Enabled = fa
        'btnAddDetail2.Enabled = False
        'btnInsertNewTrip.Enabled = False
    End Sub


    Sub formInsertNew()
        ddlTypeOfItem.Enabled = False
        HideFromDetailItem()

        hfWarehouse.Value = Nothing
        txtWarehouse.Text = Nothing
        hfSalesOrder.Value = Nothing
        txtSalesOrder.Text = Nothing
        txtDescriptionSO.Text = Nothing
        hfSalesOrderDetail.Value = Nothing
        hfItem.Value = Nothing
        txtItem.Text = Nothing
        txtSalesQuotationCode.Text = Nothing
        txtItemCode.Text = Nothing
        txtQuantityPlan.Text = Nothing
        lblUomName.Text = Nothing

        enableFormDetailTrip()
        MaintainScrollPositionOnPostBack = False
        disableFormDetailItem()

        btnAddDetail.Enabled = True
        btnAddDetail2.Enabled = False
        btnInsertNewTrip.Enabled = False
    End Sub
    Protected Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try


            strErrorMessage = ""
            If String.IsNullOrEmpty(txtBranch.Text) Then
                strErrorMessage += "Plant Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtDriverPlan.Text) Then
                strErrorMessage += "Driver Plan Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtVehiclePlan.Text) Then
                strErrorMessage += "Vehicle Plan Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cCounter As New ClsCounter
            Dim strCode As String
            If Session("Plant") = "Bitung" Then
                cCounter.ModuleCounter = "Delivery Schedule Plan"
                cCounter.FkPlant = "1"
            End If
            If Session("Plant") = "Karawang" Then
                cCounter.ModuleCounter = "Delivery Schedule Plan"
                cCounter.FkPlant = "2"
            End If

            'If cCounter.RunningNumber(strErrorMessage) Then
            '    strCode = cCounter.Result
            'Else
            '    Throw New Exception(strErrorMessage)
            'End If

            Dim EditDeliveryPlan As New clsExpedisi
            EditDeliveryPlan.Pk_TrDeliverySchedulePlanHeader = hfPk.Value
            EditDeliveryPlan.DeliveryPlanCode = txtDeliveryPlanCode.Text
            EditDeliveryPlan.DeliveryPlanDate = txtDeliveryPlanDate.Text
            EditDeliveryPlan.Fk_MsBranchPlan = hfBranch.Value
            EditDeliveryPlan.Fk_DriverPlan = hfDriverPlan.Value
            EditDeliveryPlan.Fk_VehiclePlan = hfVehiclePlan.Value
            EditDeliveryPlan.Description = txtDescription.Text
            EditDeliveryPlan.Fk_CreatorUserDSPH = Session("UserPK")
            EditDeliveryPlan.CreatorDateDSPH = Date.Now
            EditDeliveryPlan.Fk_EditorUserDSPH = Session("UserPK")
            EditDeliveryPlan.LastEditorDateDSPH = Date.Now
            EditDeliveryPlan.CreatorPositionDSPH = Session("PkPosition")
            EditDeliveryPlan.EditorPositionDSPH = Session("PkPosition")
            EditDeliveryPlan.isActiveDSPH = 1
            EditDeliveryPlan.DtDetailTripDeliveryPlan = ViewState("GridTrip")
            EditDeliveryPlan.DtDetailItemDeliveryPlan = ViewState("GridItem")

            If EditDeliveryPlan.EditDeliverySchedulePlan(strErrorMessage) Then
                If Session("Plant") = "Bitung" Then
                    Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                    Dim con2 As New SqlConnection(constr2)
                    Dim cmd2 As New SqlCommand
                    con2.Open()
                    cmd2.CommandType = CommandType.Text
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Delivery Schedule Plan' and Fk_Plant = 1 "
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
                    cmd3.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Delivery Schedule Plan' and Fk_Plant = 2 "
                    cmd3.Connection = con3
                    cmd3.ExecuteNonQuery()
                    con3.Close()
                End If

                Dim cAuditTrail As New clsExpedisi
                cAuditTrail.TypeDeliverySchedulePlan = "Edit"
                cAuditTrail.Fk_CreatorUserDSPH = Session("UserPK")
                cAuditTrail.CreatorDateDSPH = Date.Now
                cAuditTrail.PageDeliverySchedulePlan = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Add.aspx"
                cAuditTrail.Description = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtDeliveryPlanCode.Text
                If Not cAuditTrail.CreateActionTrailDeliverySchedulePlan(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
            Else
                Throw New Exception(strErrorMessage)
            End If

            Response.Redirect("DeliverySchedulePlan_View.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Response.Redirect("DeliverySchedulePlan_View.aspx")
    End Sub
End Class