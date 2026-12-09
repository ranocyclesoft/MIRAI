Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Public Class DeliverySchedulePlan_Add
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
                            Session("FK_TrSalesOrderHeader") = 0
                            Session("Fk_Customer") = 0

                            Session("CurrentURL") = HttpContext.Current.Request.Url.AbsolutePath

                            'get pop up
                            btnBrowseSalesOrder.Attributes.Add(
                                "onclick", "javascript:return OpenPopupSalesOrder('" & hfSalesOrder.ClientID & "','" & txtSalesOrder.ClientID & "')")
                            txtSalesOrder.Attributes.Add("readonly", "readonly")

                            btnItem.Attributes.Add(
                                "onclick", "javascript:return OpenPopupItemBySalesOrder('" & hfItem.ClientID & "','" & txtItem.ClientID & "','" & txtQuantityPlan.ClientID & "','" & hfSalesOrderDetail.ClientID & "')")
                            txtItem.Attributes.Add("readonly", "readonly")
                            txtQuantityPlan.Attributes.Add("readonly", "readonly")

                            btnBrowseCustomerFrom.Attributes.Add(
                                "onclick", "javascript:return OpenPopupCustomer('" & hfCustomerFrom.ClientID & "','" & txtCustomerFrom.ClientID & "')")
                            txtCustomerFrom.Attributes.Add("readonly", "readonly")

                            'btnBrowseCustomerTo.Attributes.Add(
                            '    "onclick", "javascript:return OpenPopupCustomer('" & hfCustomerTo.ClientID & "','" & txtCustomerTo.ClientID & "')")
                            'txtCustomerTo.Attributes.Add("readonly", "readonly")

                            btnBrowseDriverPlan.Attributes.Add(
                                "onclick", "javascript:return OpenPopupDriverPlan('" & hfDriverPlan.ClientID & "','" & txtDriverPlan.ClientID & "')")
                            txtDriverPlan.Attributes.Add("readonly", "readonly")

                            btnBrowseVehiclePlan.Attributes.Add(
                                "onclick", "javascript:return OpenPopupVehiclePlan('" & hfVehiclePlan.ClientID & "','" & txtVehiclePlan.ClientID & "')")
                            txtVehiclePlan.Attributes.Add("readonly", "readonly")

                            btnBrowseDestination.Attributes.Add(
                                "onclick", "javascript:return OpenPopupDestination('" & hfDestination.ClientID & "','" & txtDestination.ClientID & "')")
                            txtDestination.Attributes.Add("readonly", "readonly")

                            Dim cAuditTrail As New clsExpedisi
                            cAuditTrail.TypeDeliverySchedulePlan = "Accessing Page"
                            cAuditTrail.Fk_CreatorUserDSPH = Session("UserPK")
                            cAuditTrail.CreatorDateDSPH = Date.Now
                            cAuditTrail.PageDeliverySchedulePlan = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Add.aspx"
                            cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailDeliverySchedulePlan(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            'set start time and finish time
                            tsStartTime.Second = "00"
                            tsStartTime.Minute = "00"
                            tsStartTime.Hour = "06"

                            tsFinishTime.Second = "00"
                            tsFinishTime.Minute = "00"
                            tsFinishTime.Hour = "06"

                            'making grid view for detail
                            Dim dataDSP As DataTable = New DataTable()
                            dataDSP.Columns.Add("FK_TrSalesOrderHeader")
                            dataDSP.Columns.Add("SalesOrderCode")
                            dataDSP.Columns.Add("DescriptionSo")
                            dataDSP.Columns.Add("Fk_SalesOrderDetail")
                            dataDSP.Columns.Add("Fk_MsItem")
                            dataDSP.Columns.Add("ItemParentName")
                            dataDSP.Columns.Add("Quantity_Plan")
                            dataDSP.Columns.Add("Fk_CustomerFrom")
                            dataDSP.Columns.Add("CustomerFromName")
                            dataDSP.Columns.Add("Fk_CustomerTo")
                            dataDSP.Columns.Add("CustomerToName")
                            dataDSP.Columns.Add("Fk_Destination")
                            dataDSP.Columns.Add("Destination")
                            dataDSP.Columns.Add("Fk_DriverPlan")
                            dataDSP.Columns.Add("DriverPlanName")
                            dataDSP.Columns.Add("Fk_VehiclePlan")
                            dataDSP.Columns.Add("VehiclePlanName")
                            dataDSP.Columns.Add("Delivery_Date")
                            dataDSP.Columns.Add("StartTime_Plan")
                            dataDSP.Columns.Add("FinishTime_Plan")
                            dataDSP.Columns.Add("TripNo_Plan")
                            dataDSP.Columns.Add("KM_Plan")
                            dataDSP.Columns.Add("Fuel_LiterPlan")
                            dataDSP.Columns.Add("Fuel_PricePlan")
                            dataDSP.Columns.Add("Price_TripPlan")
                            dataDSP.Columns.Add("Price_TollPlan")
                            dataDSP.Columns.Add("Price_FeePlan")
                            dataDSP.Columns.Add("Price_CooliePlan")
                            dataDSP.Columns.Add("Price_PJRPlan")
                            dataDSP.Columns.Add("Price_TenurePlan")
                            dataDSP.Columns.Add("Price_WastePlan")
                            dataDSP.Columns.Add("Price_AssistPlan")
                            dataDSP.Columns.Add("Total_PricePlan")
                            dataDSP.Columns.Add("DescriptionDetail")

                            Dim dataRow As DataRow
                            dataRow = dataDSP.NewRow()
                            dataRow("FK_TrSalesOrderHeader") = ""
                            dataRow("SalesOrderCode") = ""
                            dataRow("DescriptionSo") = ""
                            dataRow("Fk_SalesOrderDetail") = ""
                            dataRow("Fk_MsItem") = ""
                            dataRow("ItemParentName") = ""
                            dataRow("Quantity_Plan") = ""
                            dataRow("Fk_CustomerFrom") = ""
                            dataRow("CustomerFromName") = ""
                            dataRow("Fk_CustomerTo") = ""
                            dataRow("CustomerToName") = ""
                            dataRow("Fk_Destination") = ""
                            dataRow("Destination") = ""
                            dataRow("Fk_DriverPlan") = ""
                            dataRow("DriverPlanName") = ""
                            dataRow("Fk_VehiclePlan") = ""
                            dataRow("VehiclePlanName") = ""
                            dataRow("Delivery_Date") = ""
                            dataRow("StartTime_Plan") = ""
                            dataRow("FinishTime_Plan") = ""
                            dataRow("TripNo_Plan") = ""
                            dataRow("KM_Plan") = ""
                            dataRow("Fuel_LiterPlan") = ""
                            dataRow("Fuel_PricePlan") = ""
                            dataRow("Price_TripPlan") = ""
                            dataRow("Price_TollPlan") = ""
                            dataRow("Price_FeePlan") = ""
                            dataRow("Price_CooliePlan") = ""
                            dataRow("Price_PJRPlan") = ""
                            dataRow("Price_TenurePlan") = ""
                            dataRow("Price_WastePlan") = ""
                            dataRow("Price_AssistPlan") = ""
                            dataRow("Total_PricePlan") = ""
                            dataRow("DescriptionDetail") = ""

                            dataDSP.Rows.Add(dataRow)

                            ViewState("Detail") = dataDSP
                            gvItem.DataSource = dataDSP
                            gvItem.DataBind()

                            'set default value all price = 0
                            txtFuel_PricePlan.Text = 0
                            txtTotal_PricePlan.Text = 0
                            txtPrice_TripPlan.Text = 0
                            txtPrice_TollPlan.Text = 0
                            txtPrice_FeePlan.Text = 0
                            txtPrice_CooliePlan.Text = 0
                            txtPrice_PJRPlan.Text = 0
                            txtPrice_TenurePlan.Text = 0
                            txtPrice_WastePlan.Text = 0
                            txtPrice_AssistPlan.Text = 0
                            txtTotal_PricePlan.Text = 0

                        End If
                    End If
                Next
            Else
                Response.Redirect("default.aspx")
            End If


        Catch ex As Exception

        End Try
    End Sub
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
    Protected Sub txtSalesOrder_TextChanged(sender As Object, e As EventArgs) Handles txtSalesOrder.TextChanged
        Session("FK_TrSalesOrderHeader") = hfSalesOrder.Value

        txtItem.Text = ""
        hfItem.Value = ""
        txtQuantityPlan.Text = ""
        hfCustomerTo.Value = ""
        txtCustomerTo.Text = ""
        hfDestination.Value = ""
        txtDestination.Text = ""
        btnItem.Enabled = True

        Dim SalesOrder As New clsExpedisi
        SalesOrder.Fk_TrSalesOrderHeader = hfSalesOrder.Value
        If SalesOrder.RetrieveSalesOrder_ByPk(strErrorMessage) Then
            txtDescriptionSO.Text = SalesOrder.Description_SO
            hfCustomerTo.Value = SalesOrder.Fk_CustomerTo
            txtCustomerTo.Text = SalesOrder.CustomerToName

            Session("Fk_Customer") = hfCustomerTo.Value
        End If
    End Sub

    Protected Sub txtFuel_PricePlan_TextChanged(sender As Object, e As EventArgs) Handles txtFuel_PricePlan.TextChanged
        Try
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

            Throw ex
        End Try
    End Sub
    Protected Sub txtPrice_TenurePlan_TextChanged(sender As Object, e As EventArgs) Handles txtPrice_TenurePlan.TextChanged
        Try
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
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtSalesOrder.Text) Then
                strErrorMessage += "Sales Order Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtItem.Text) Then
                strErrorMessage += "Select Item Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtQuantityPlan.Text) Then
                strErrorMessage += "Quantity Plan Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCustomerFrom.Text) Then
                strErrorMessage += "Customer From Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCustomerTo.Text) Then
                strErrorMessage += "Customer To Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtDriverPlan.Text) Then
                strErrorMessage += "Driver Plan Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtVehiclePlan.Text) Then
                strErrorMessage += "Vehicle Plan Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtDeliveryDate.Text) Then
                strErrorMessage += "Delivery Date Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtKM_Plan.Text) Then
                strErrorMessage += "KM Plan Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtDestination.Text) Then
                strErrorMessage += "Destination Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtTripNo_Plan.Text) Then
                strErrorMessage += "Trip No Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtHeader As New DataTable
            dtHeader = ViewState("Detail")

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If txtTripNo_Plan.Text = dtHeader.Rows(i).Item("TripNo_Plan").ToString Then
                    Dim trip_no As String = txtTripNo_Plan.Text
                    Throw New Exception("Trip No " & trip_no & " Already Created On Detail")
                End If
            Next

            Dim startTimeConvert As DateTime = Convert.ToDateTime(tsStartTime.Hour & ":" & tsStartTime.Minute & ":" & tsStartTime.Second)
            Dim startTimeConverted As String = startTimeConvert.ToString("HH:mm:ss")

            'Dim finishTime As String = tsFinishTime.Hour & ":" & tsFinishTime.Minute & ":" & tsFinishTime.Second
            Dim finishTimeConvert As DateTime = Convert.ToDateTime(tsFinishTime.Hour & ":" & tsFinishTime.Minute & ":" & tsFinishTime.Second)
            Dim finishTimeConverted As String = finishTimeConvert.ToString("HH:mm:ss")

            Dim dr As DataRow
            dr = dtHeader.NewRow()
            dr("FK_TrSalesOrderHeader") = hfSalesOrder.Value
            dr("SalesOrderCode") = txtSalesOrder.Text
            dr("DescriptionSo") = txtDescriptionSO.Text
            dr("FK_MsItem") = hfItem.Value
            dr("Fk_SalesOrderDetail") = hfSalesOrderDetail.Value
            dr("ItemParentName") = txtItem.Text
            dr("Quantity_Plan") = txtQuantityPlan.Text
            dr("Fk_CustomerFrom") = hfCustomerFrom.Value
            dr("CustomerFromName") = txtCustomerFrom.Text
            dr("Fk_CustomerTo") = hfCustomerTo.Value
            dr("CustomerToName") = txtCustomerTo.Text
            dr("Fk_Destination") = hfDestination.Value
            dr("Destination") = txtDestination.Text
            dr("Fk_DriverPlan") = hfDriverPlan.Value
            dr("DriverPlanName") = txtDriverPlan.Text
            dr("Fk_VehiclePlan") = hfVehiclePlan.Value
            dr("VehiclePlanName") = txtVehiclePlan.Text
            dr("Delivery_Date") = txtDeliveryDate.Text
            dr("StartTime_Plan") = startTimeConverted
            dr("FinishTime_Plan") = finishTimeConverted
            dr("FinishTime_Plan") = finishTimeConverted
            dr("TripNo_Plan") = txtTripNo_Plan.Text
            dr("KM_Plan") = txtKM_Plan.Text
            dr("Fuel_LiterPlan") = txtFuel_LiterPlan.Text
            dr("Fuel_PricePlan") = txtFuel_PricePlan.Text
            dr("Price_TripPlan") = txtPrice_TripPlan.Text
            dr("Price_TollPlan") = txtPrice_TollPlan.Text
            dr("Price_FeePlan") = txtPrice_FeePlan.Text
            dr("Price_CooliePlan") = txtPrice_CooliePlan.Text
            dr("Price_PJRPlan") = txtPrice_PJRPlan.Text
            dr("Price_TenurePlan") = txtPrice_TenurePlan.Text
            dr("Price_WastePlan") = txtPrice_WastePlan.Text
            dr("Price_AssistPlan") = txtPrice_AssistPlan.Text
            dr("Total_PricePlan") = txtTotal_PricePlan.Text
            dr("DescriptionDetail") = txtDescriptionDetail.Text

            dtHeader.Rows.Add(dr)

            hfSalesOrder.Value = ""
            txtSalesOrder.Text = ""
            txtDescriptionSO.Text = ""
            hfItem.Value = ""
            hfSalesOrderDetail.Value = ""
            txtItem.Text = ""
            txtQuantityPlan.Text = ""
            hfCustomerFrom.Value = ""
            txtCustomerFrom.Text = ""
            hfCustomerTo.Value = ""
            txtCustomerTo.Text = ""
            hfDestination.Value = ""
            txtDestination.Text = ""
            hfDriverPlan.Value = ""
            txtDriverPlan.Text = ""
            hfVehiclePlan.Value = ""
            txtVehiclePlan.Text = ""
            txtDeliveryDate.Text = ""
            tsStartTime.Second = tsStartTime.Second
            tsStartTime.Minute = tsStartTime.Minute
            tsStartTime.Hour = tsStartTime.Hour
            tsFinishTime.Second = tsFinishTime.Second
            tsFinishTime.Minute = tsFinishTime.Minute
            tsFinishTime.Hour = tsFinishTime.Hour
            txtTripNo_Plan.Text = ""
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
            txtDescriptionDetail.Text = ""

            If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
                dtHeader.Rows.RemoveAt(0)
            End If
            ViewState("Detail") = dtHeader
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
            dtHeader = ViewState("Detail")
            gvItem.DataSource = dtHeader
            gvItem.DataBind()

            Dim hfSalesOrder As HiddenField = gvItem.Rows(gvItem.EditIndex).FindControl("hfSalesOrder")
            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("FK_TrSalesOrderHeader") = hfSalesOrder.Value) Then
                        hfSalesOrder.Value = dtHeader.Rows(i).Item("FK_TrSalesOrderHeader")
                        txtSalesOrder.Text = dtHeader.Rows(i).Item("SalesOrderCode")

                        txtDescriptionSO.Text = dtHeader.Rows(i).Item("DescriptionSo")

                        hfSalesOrderDetail.Value = dtHeader.Rows(i).Item("Fk_SalesOrderDetail")
                        hfItem.Value = dtHeader.Rows(i).Item("Fk_MsItem")
                        txtItem.Text = dtHeader.Rows(i).Item("ItemParentName")

                        txtQuantityPlan.Text = dtHeader.Rows(i).Item("Quantity_Plan")

                        hfCustomerFrom.Value = dtHeader.Rows(i).Item("Fk_CustomerFrom")
                        txtCustomerFrom.Text = dtHeader.Rows(i).Item("CustomerFromName")

                        hfCustomerTo.Value = dtHeader.Rows(i).Item("Fk_CustomerTo")
                        txtCustomerTo.Text = dtHeader.Rows(i).Item("CustomerToName")

                        hfDestination.Value = dtHeader.Rows(i).Item("Fk_Destination")
                        txtDestination.Text = dtHeader.Rows(i).Item("Destination")

                        hfDriverPlan.Value = dtHeader.Rows(i).Item("Fk_DriverPlan")
                        txtDriverPlan.Text = dtHeader.Rows(i).Item("DriverPlanName")

                        hfVehiclePlan.Value = dtHeader.Rows(i).Item("Fk_VehiclePlan")
                        txtVehiclePlan.Text = dtHeader.Rows(i).Item("VehiclePlanName")

                        txtDeliveryDate.Text = dtHeader.Rows(i).Item("Delivery_Date")

                        Dim StartTime As String
                        StartTime = dtHeader.Rows(i).Item("StartTime_Plan")
                        Dim SplitStartTime As String() = StartTime.Split(New Char() {":"c})
                        Dim StartTimeHour As String = SplitStartTime(0)
                        Dim StartTimeMinute As String = SplitStartTime(1)
                        Dim StartTimeSecond As String = SplitStartTime(2)

                        tsStartTime.Hour = Convert.ToInt64(StartTimeHour)
                        tsStartTime.Minute = Convert.ToInt64(StartTimeMinute)
                        tsStartTime.Second = Convert.ToInt64(StartTimeSecond)

                        Dim FinishTime As String
                        FinishTime = dtHeader.Rows(i).Item("FinishTime_Plan")
                        Dim SplitFinishTime As String() = FinishTime.Split(New Char() {":"c})
                        Dim FinishTimeHour As String = SplitFinishTime(0)
                        Dim FinishTimeMinute As String = SplitFinishTime(1)
                        Dim FinishTimeSecond As String = SplitFinishTime(2)

                        tsFinishTime.Hour = Convert.ToInt64(FinishTimeHour)
                        tsFinishTime.Minute = Convert.ToInt64(FinishTimeMinute)
                        tsFinishTime.Second = Convert.ToInt64(FinishTimeSecond)

                        txtTripNo_Plan.Text = dtHeader.Rows(i).Item("TripNo_Plan")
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

                        txtDescriptionDetail.Text = dtHeader.Rows(i).Item("DescriptionDetail")

                        dtHeader.Rows.Remove(dtHeader.Rows(i))
                        Exit For
                    End If
                Next
            End If

            gvItem.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtHeader.NewRow()
                dr("FK_TrSalesOrderHeader") = ""
                dr("SalesOrderCode") = ""
                dr("DescriptionSo") = ""
                dr("Fk_MsItem") = ""
                dr("ItemParentName") = ""
                dr("Quantity_Plan") = ""
                dr("Fk_CustomerFrom") = ""
                dr("CustomerFromName") = ""
                dr("Fk_CustomerTo") = ""
                dr("CustomerToName") = ""
                dr("Fk_Destination") = ""
                dr("Destination") = ""
                dr("Fk_DriverPlan") = ""
                dr("DriverPlanName") = ""
                dr("Fk_VehiclePlan") = ""
                dr("VehiclePlanName") = ""
                dr("Delivery_Date") = ""
                dr("StartTime_Plan") = ""
                dr("FinishTime_Plan") = ""
                dr("TripNo_Plan") = ""
                dr("KM_Plan") = ""
                dr("Fuel_LiterPlan") = ""
                dr("Fuel_PricePlan") = ""
                dr("Price_TripPlan") = ""
                dr("Price_TollPlan") = ""
                dr("Price_FeePlan") = ""
                dr("Price_CooliePlan") = ""
                dr("Price_PJRPlan") = ""
                dr("Price_TenurePlan") = ""
                dr("Price_WastePlan") = ""
                dr("Price_AssistPlan") = ""
                dr("Total_PricePlan") = ""
                dr("DescriptionDetail") = ""

                dtHeader.Rows.Add(dr)
                ViewState("Detail") = dtHeader
                gvItem.DataSource = dtHeader
                gvItem.DataBind()
                gvItem.Rows(0).Cells(27).Visible = False
                gvItem.Rows(0).Cells(28).Visible = False
            Else
                ViewState("Detail") = dtHeader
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
            Dim dtHeader As New DataTable
            dtHeader = ViewState("Detail")
            Dim Fk_TrSalesOrderHeader As String = dtHeader.Rows(e.RowIndex).Item("FK_TrSalesOrderHeader")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("Detail") = dtHeader

                gvItem.DataSource = dtHeader
                gvItem.DataBind()

                gvItem.Rows(0).Cells(27).Visible = False
                gvItem.Rows(0).Cells(28).Visible = False
            Else
                ViewState("Detail") = dtHeader

                gvItem.DataSource = dtHeader
                gvItem.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            Dim cCounter As New ClsCounter
            Dim strCode As String

            cCounter.ModuleCounter = "Delivery Schedule Plan"
            cCounter.FkPlant = "0"
            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim cDeliverySchedulePlan As New clsExpedisi

            cDeliverySchedulePlan.DeliveryPlanCode = strCode
            cDeliverySchedulePlan.DeliveryPlanDate = Date.Now
            cDeliverySchedulePlan.DeliveryType = rbDeliveryType.SelectedValue
            cDeliverySchedulePlan.Description = txtDescription.Text
            cDeliverySchedulePlan.Fk_CreatorUserDSPH = Session("UserPK")
            cDeliverySchedulePlan.CreatorDateDSPH = Date.Now
            cDeliverySchedulePlan.Fk_EditorUserDSPH = Session("UserPK")
            cDeliverySchedulePlan.LastEditorDateDSPH = Date.Now
            cDeliverySchedulePlan.isCreatedNextProcessDSPH = 0
            cDeliverySchedulePlan.isActiveDSPH = 1

            cDeliverySchedulePlan.DtDetailDeliverySchedulePlan = ViewState("Detail")

            If cDeliverySchedulePlan.CreateDeliverySchedulePlan(strErrorMessage) Then
                Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim con2 As New SqlConnection(constr2)
                Dim cmd2 As New SqlCommand
                con2.Open()
                cmd2.CommandType = CommandType.Text
                cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Delivery Schedule Plan' and Fk_Plant = 0 "
                cmd2.Connection = con2
                cmd2.ExecuteNonQuery()
                con2.Close()

                Dim cAuditTrail As New clsExpedisi
                cAuditTrail.TypeDeliverySchedulePlan = "Create New"
                cAuditTrail.Fk_CreatorUserDSPH = Session("UserPK")
                cAuditTrail.CreatorDateDSPH = Date.Now
                cAuditTrail.PageDeliverySchedulePlan = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Add.aspx"
                cAuditTrail.Description = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & strCode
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


End Class