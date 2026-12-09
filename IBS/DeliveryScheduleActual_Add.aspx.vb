Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Public Class DeliveryScheduleActual_Add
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
                            Session("Fk_DeliveryPlanHeader_DSA_Add") = 0
                            Session("Pk_DeliveryNoteHeader_DSA_Add") = 0
                            Session("Fk_DeliveryNote_DSA_Add_Detail") = 0

                            'pop up start
                            btnBrowseDeliveryPlan.Attributes.Add(
                                "onclick", "javascript:return OpenPopupDeliveryPlan('" & hfDeliveryPlan.ClientID & "','" & txtDeliveryPlan.ClientID & "')")
                            txtDeliveryPlan.Attributes.Add("readonly", "readonly")

                            btnBrowseDN.Attributes.Add(
                                "onclick", "javascript:return OpenPopupDeliveryNoteDeliveryActual('" & hfDeliveryNote.ClientID & "','" & txtDeliveryNote.ClientID & "')")
                            txtDeliveryNote.Attributes.Add("readonly", "readonly")

                            btnBroweDriver.Attributes.Add(
                                "onclick", "javascript:return OpenPopupDriverActual('" & hfDriver.ClientID & "','" & txtDriver.ClientID & "')")
                            txtDriver.Attributes.Add("readonly", "readonly")

                            btnBrowseVehicle.Attributes.Add(
                                "onclick", "javascript:return OpenPopupVehiclePlan('" & hfVehicle.ClientID & "','" & txtVehicle.ClientID & "')")
                            txtVehicle.Attributes.Add("readonly", "readonly")

                            'set default cost trip
                            txtFuel_PriceActual.Text = 0
                            txtTotal_PriceActual.Text = 0
                            txtPrice_TripActual.Text = 0
                            txtPrice_TollActual.Text = 0
                            txtPrice_FeeActual.Text = 0
                            txtPrice_CoolieActual.Text = 0
                            txtPrice_PJRActual.Text = 0
                            txtPrice_TenureActual.Text = 0
                            txtPrice_WasteActual.Text = 0
                            txtPrice_AssistActual.Text = 0
                            txtTotal_PriceActual.Text = 0

                            Dim gvHeaderTripActual As DataTable = New DataTable()
                            gvHeaderTripActual.Columns.Add("TripNo_Actual")
                            gvHeaderTripActual.Columns.Add("Fk_DeliveryNote")
                            gvHeaderTripActual.Columns.Add("DeliveryNoteCode")
                            gvHeaderTripActual.Columns.Add("Fk_MsDriver")
                            gvHeaderTripActual.Columns.Add("DriverName")
                            gvHeaderTripActual.Columns.Add("Fk_MsVehicle")
                            gvHeaderTripActual.Columns.Add("VehicleCode")
                            gvHeaderTripActual.Columns.Add("DeliveryType_Actual")
                            gvHeaderTripActual.Columns.Add("CustomerToName")
                            gvHeaderTripActual.Columns.Add("Destination")
                            gvHeaderTripActual.Columns.Add("CustomerFromName")
                            gvHeaderTripActual.Columns.Add("StartDateTime_Actual")
                            gvHeaderTripActual.Columns.Add("FinishDateTime_Actual")
                            gvHeaderTripActual.Columns.Add("KM_Start")
                            gvHeaderTripActual.Columns.Add("KM_Finsih")
                            gvHeaderTripActual.Columns.Add("KM_Actual")
                            gvHeaderTripActual.Columns.Add("Fuel_LiterActual")
                            gvHeaderTripActual.Columns.Add("Fuel_PriceActual")
                            gvHeaderTripActual.Columns.Add("Price_TripActual")
                            gvHeaderTripActual.Columns.Add("Price_TollActual")
                            gvHeaderTripActual.Columns.Add("Price_FeeActual")
                            gvHeaderTripActual.Columns.Add("Price_CoolieActual")
                            gvHeaderTripActual.Columns.Add("Price_PJRActual")
                            gvHeaderTripActual.Columns.Add("Price_TenureActual")
                            gvHeaderTripActual.Columns.Add("Price_WasteActual")
                            gvHeaderTripActual.Columns.Add("Price_AssistActual")
                            gvHeaderTripActual.Columns.Add("Total_PriceActual")
                            gvHeaderTripActual.Columns.Add("Decription_DetailActual")

                            Dim gvRowTripActual As DataRow
                            gvRowTripActual = gvHeaderTripActual.NewRow()
                            gvRowTripActual("TripNo_Actual") = ""
                            gvRowTripActual("Fk_DeliveryNote") = ""
                            gvRowTripActual("DeliveryNoteCode") = ""
                            gvRowTripActual("Fk_MsDriver") = ""
                            gvRowTripActual("DriverName") = ""
                            gvRowTripActual("Fk_MsVehicle") = ""
                            gvRowTripActual("VehicleCode") = ""
                            gvRowTripActual("DeliveryType_Actual") = ""
                            gvRowTripActual("CustomerToName") = ""
                            gvRowTripActual("Destination") = ""
                            gvRowTripActual("CustomerFromName") = ""
                            gvRowTripActual("StartDateTime_Actual") = ""
                            gvRowTripActual("FinishDateTime_Actual") = ""
                            gvRowTripActual("KM_Start") = ""
                            gvRowTripActual("KM_Finsih") = ""
                            gvRowTripActual("KM_Actual") = ""
                            gvRowTripActual("Fuel_LiterActual") = ""
                            gvRowTripActual("Fuel_PriceActual") = ""
                            gvRowTripActual("Price_TripActual") = ""
                            gvRowTripActual("Price_TollActual") = ""
                            gvRowTripActual("Price_FeeActual") = ""
                            gvRowTripActual("Price_CoolieActual") = ""
                            gvRowTripActual("Price_PJRActual") = ""
                            gvRowTripActual("Price_TenureActual") = ""
                            gvRowTripActual("Price_WasteActual") = ""
                            gvRowTripActual("Price_AssistActual") = ""
                            gvRowTripActual("Total_PriceActual") = ""
                            gvRowTripActual("Decription_DetailActual") = ""

                            gvHeaderTripActual.Rows.Add(gvRowTripActual)
                            ViewState("GridTripActual") = gvHeaderTripActual
                            gvTrip.DataSource = gvHeaderTripActual
                            gvTrip.DataBind()

                            Dim gvHeaderItem As DataTable = New DataTable()
                            gvHeaderItem.Columns.Add("Fk_DeliveryNoteHeader")
                            gvHeaderItem.Columns.Add("Fk_DeliveryNoteDetail")
                            gvHeaderItem.Columns.Add("DeliveryNoteCode")
                            gvHeaderItem.Columns.Add("TypesOfPurpose")
                            gvHeaderItem.Columns.Add("WarehouseName")
                            gvHeaderItem.Columns.Add("SalesOrderCode")
                            gvHeaderItem.Columns.Add("Code_WriteOff")
                            gvHeaderItem.Columns.Add("Code_AssetMutation")
                            gvHeaderItem.Columns.Add("DeliveryNoteCode_DND")
                            gvHeaderItem.Columns.Add("SalesQuotationCode")
                            gvHeaderItem.Columns.Add("Description_SO")
                            gvHeaderItem.Columns.Add("ItemParentName")
                            gvHeaderItem.Columns.Add("ItemParentCode")
                            gvHeaderItem.Columns.Add("AssetRegistrationName")
                            gvHeaderItem.Columns.Add("AssetRegistrationCode")
                            gvHeaderItem.Columns.Add("Exchange_Quantity")
                            gvHeaderItem.Columns.Add("UomName")
                            gvHeaderItem.Columns.Add("WarehouseFG")
                            gvHeaderItem.Columns.Add("Remark")

                            Dim gvRowItem As DataRow
                            gvRowItem = gvHeaderItem.NewRow()
                            gvRowItem("Fk_DeliveryNoteHeader") = ""
                            gvRowItem("Fk_DeliveryNoteDetail") = ""
                            gvRowItem("DeliveryNoteCode") = ""
                            gvRowItem("TypesOfPurpose") = ""
                            gvRowItem("WarehouseName") = ""
                            gvRowItem("SalesOrderCode") = ""
                            gvRowItem("Code_WriteOff") = ""
                            gvRowItem("Code_AssetMutation") = ""
                            gvRowItem("DeliveryNoteCode_DND") = ""
                            gvRowItem("SalesQuotationCode") = ""
                            gvRowItem("Description_SO") = ""
                            gvRowItem("ItemParentName") = ""
                            gvRowItem("ItemParentCode") = ""
                            gvRowItem("AssetRegistrationName") = ""
                            gvRowItem("AssetRegistrationCode") = ""
                            gvRowItem("Exchange_Quantity") = ""
                            gvRowItem("UomName") = ""
                            gvRowItem("WarehouseFG") = ""
                            gvRowItem("Remark") = ""

                            gvHeaderItem.Rows.Add(gvRowItem)
                            ViewState("GridItem") = gvHeaderItem
                            gvItem.DataSource = gvHeaderItem
                            gvItem.DataBind()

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

    Protected Sub txtDeliveryPlan_TextChanged(sender As Object, e As EventArgs) Handles txtDeliveryPlan.TextChanged
        MaintainScrollPositionOnPostBack = True
        Session("Fk_DeliveryPlanHeader_DSA_Add") = hfDeliveryPlan.Value
    End Sub

    Protected Sub txtDeliveryNote_TextChanged(sender As Object, e As EventArgs) Handles txtDeliveryNote.TextChanged
        MaintainScrollPositionOnPostBack = True
        Session("Pk_DeliveryNoteHeader_DSA_Add") = hfDeliveryNote.Value

        Dim getDN As New clsExpedisi
        getDN.Fk_TrDeliveryNoteHeader_DAct = Session("Pk_DeliveryNoteHeader_DSA_Add")
        If getDN.DeliveryActual_RetrievePopDNByPk(strErrorMessage) Then
            txtTripNo_Actual.Text = getDN.TripNo_DAct
            hfDriver.Value = getDN.Fk_MsDriver_DAct
            txtDriver.Text = getDN.DriverName_Dact
            hfVehicle.Value = getDN.Fk_MsVehicle_DAct
            txtVehicle.Text = getDN.VehicleCode_DAct
            rbDeliveryType.SelectedValue = getDN.DeliveryType_Actual
            txtCustomerTo.Text = getDN.CustomerToName_DAct
            txtCustomerFrom.Text = getDN.CustomerFromName_DAct
            txtDestination.Text = getDN.Destination_DAct
            txtStartDateTime_Actual.Text = getDN.StartDateTime_Actual
            txtFinishDateTime_Actual.Text = getDN.FinishDateTime_Actual
        End If
    End Sub

    Sub getTotalPrice()
        Try
            Dim bool_FuelPriceActual As Boolean
            Dim bool_PriceTripActual As Boolean
            Dim bool_PriceTollActual As Boolean
            Dim bool_PriceFeeActual As Boolean
            Dim bool_PriceCoolieActual As Boolean
            Dim bool_PricePJRActual As Boolean
            Dim bool_PriceTenureActual As Boolean
            Dim bool_PriceWasteActual As Boolean
            Dim bool_PriceAssistActual As Boolean
            Dim bool_TotalPrice As Boolean

            Dim d_FuelPriceActual As Double = 0
            Dim d_PriceTripActual As Double = 0
            Dim d_PriceTollActual As Double = 0
            Dim d_PriceFeeActual As Double = 0
            Dim d_PriceCoolieActual As Double = 0
            Dim d_PricePJRActual As Double = 0
            Dim d_PriceTenureActual As Double = 0
            Dim d_PriceWasteActual As Double = 0
            Dim d_PriceAssistActual As Double = 0
            Dim d_TotalPrice As Double = 0

            Double.TryParse(txtFuel_PriceActual.Text, bool_FuelPriceActual)
            Double.TryParse(txtPrice_TollActual.Text, bool_PriceTollActual)
            Double.TryParse(txtPrice_FeeActual.Text, bool_PriceFeeActual)
            Double.TryParse(txtPrice_CoolieActual.Text, bool_PriceCoolieActual)
            Double.TryParse(txtPrice_TripActual.Text, bool_PriceTripActual)
            Double.TryParse(txtPrice_PJRActual.Text, bool_PricePJRActual)
            Double.TryParse(txtPrice_TenureActual.Text, bool_PriceTenureActual)
            Double.TryParse(txtPrice_WasteActual.Text, bool_PriceWasteActual)
            Double.TryParse(txtPrice_AssistActual.Text, bool_PriceAssistActual)
            Double.TryParse(txtTotal_PriceActual.Text, bool_TotalPrice)

            If bool_FuelPriceActual Then
                d_FuelPriceActual = Double.Parse(txtFuel_PriceActual.Text)
                txtFuel_PriceActual.Text = FormatNumber(txtFuel_PriceActual.Text, 0)
            Else
                txtFuel_PriceActual.Text = FormatNumber(0, 0)
            End If

            If bool_PriceTripActual Then
                d_PriceTripActual = Double.Parse(txtPrice_TripActual.Text)
                txtPrice_TripActual.Text = FormatNumber(txtPrice_TripActual.Text, 0)
            Else
                txtPrice_TripActual.Text = FormatNumber(0, 0)
            End If

            If bool_PriceTollActual Then
                d_PriceTollActual = Double.Parse(txtPrice_TollActual.Text)
                txtPrice_TollActual.Text = FormatNumber(txtPrice_TollActual.Text, 0)
            Else
                txtPrice_TollActual.Text = FormatNumber(0, 0)
            End If

            If bool_PriceFeeActual Then
                d_PriceFeeActual = Double.Parse(txtPrice_FeeActual.Text)
                txtPrice_FeeActual.Text = FormatNumber(txtPrice_FeeActual.Text, 0)
            Else
                txtPrice_FeeActual.Text = FormatNumber(0, 0)
            End If

            If bool_PriceCoolieActual Then
                d_PriceCoolieActual = Double.Parse(txtPrice_CoolieActual.Text)
                txtPrice_CoolieActual.Text = FormatNumber(txtPrice_CoolieActual.Text, 0)
            Else
                txtPrice_CoolieActual.Text = FormatNumber(0, 0)
            End If

            If bool_PricePJRActual Then
                d_PricePJRActual = Double.Parse(txtPrice_PJRActual.Text)
                txtPrice_PJRActual.Text = FormatNumber(txtPrice_PJRActual.Text, 0)
            Else
                txtPrice_PJRActual.Text = FormatNumber(0, 0)
            End If

            If bool_PriceTenureActual Then
                d_PriceTenureActual = Double.Parse(txtPrice_TenureActual.Text)
                txtPrice_TenureActual.Text = FormatNumber(txtPrice_TenureActual.Text, 0)
            Else
                txtPrice_TenureActual.Text = FormatNumber(0, 0)
            End If

            If bool_PriceWasteActual Then
                d_PriceWasteActual = Double.Parse(txtPrice_WasteActual.Text)
                txtPrice_WasteActual.Text = FormatNumber(txtPrice_WasteActual.Text, 0)
            Else
                txtPrice_WasteActual.Text = FormatNumber(0, 0)
            End If

            If bool_PriceAssistActual Then
                d_PriceAssistActual = Double.Parse(txtPrice_AssistActual.Text)
                txtPrice_AssistActual.Text = FormatNumber(txtPrice_AssistActual.Text, 0)
            Else
                txtPrice_AssistActual.Text = FormatNumber(0, 0)
            End If

            If bool_TotalPrice Then
                d_TotalPrice = Double.Parse(txtTotal_PriceActual.Text)
                txtTotal_PriceActual.Text = FormatNumber(txtTotal_PriceActual.Text, 0)
            Else
                txtTotal_PriceActual.Text = FormatNumber(0, 0)
            End If

            txtTotal_PriceActual.Text =
                CDec(txtFuel_PriceActual.Text) +
                CDec(txtPrice_TripActual.Text) +
                CDec(txtPrice_TollActual.Text) +
                CDec(txtPrice_FeeActual.Text) +
                CDec(txtPrice_CoolieActual.Text) +
                CDec(txtPrice_PJRActual.Text) +
                CDec(txtPrice_TenureActual.Text) +
                CDec(txtPrice_WasteActual.Text) +
                CDec(txtPrice_AssistActual.Text)

            txtTotal_PriceActual.Text = FormatNumber(txtTotal_PriceActual.Text, 2)

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub txtFuel_PriceActual_TextChanged(sender As Object, e As EventArgs) Handles txtFuel_PriceActual.TextChanged
        Try
            MaintainScrollPositionOnPostBack = True

            Dim bool_FuelPriceActual As Boolean
            Dim d_FuelPriceActual As Double = 0
            Double.TryParse(txtFuel_PriceActual.Text, bool_FuelPriceActual)

            If bool_FuelPriceActual Then
                d_FuelPriceActual = Double.Parse(txtFuel_PriceActual.Text)
                txtFuel_PriceActual.Text = FormatNumber(txtFuel_PriceActual.Text, 0)
            Else
                txtFuel_PriceActual.Text = ""
            End If

            getTotalPrice()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub txtPrice_TripActual_TextChanged(sender As Object, e As EventArgs) Handles txtPrice_TripActual.TextChanged
        Try
            MaintainScrollPositionOnPostBack = True

            Dim bool_PriceTripActual As Boolean
            Dim d_PriceTripActual As Double = 0
            Double.TryParse(txtPrice_TripActual.Text, bool_PriceTripActual)

            If bool_PriceTripActual Then
                d_PriceTripActual = Double.Parse(txtPrice_TripActual.Text)
                txtPrice_TripActual.Text = FormatNumber(txtPrice_TripActual.Text, 0)
            Else
                txtPrice_TripActual.Text = ""
            End If

            getTotalPrice()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub txtPrice_TollActual_TextChanged(sender As Object, e As EventArgs) Handles txtPrice_TollActual.TextChanged
        Try
            MaintainScrollPositionOnPostBack = True

            Dim bool_PriceTollActual As Boolean
            Dim d_PriceTollActual As Double = 0
            Double.TryParse(txtPrice_TollActual.Text, bool_PriceTollActual)

            If bool_PriceTollActual Then
                d_PriceTollActual = Double.Parse(txtPrice_TollActual.Text)
                txtPrice_TollActual.Text = FormatNumber(txtPrice_TollActual.Text, 0)
            Else
                txtPrice_TollActual.Text = ""
            End If

            getTotalPrice()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub txtPrice_FeeActual_TextChanged(sender As Object, e As EventArgs) Handles txtPrice_FeeActual.TextChanged
        Try
            MaintainScrollPositionOnPostBack = True

            Dim bool_PriceFeeActual As Boolean
            Dim d_PriceFeeActual As Double = 0
            Double.TryParse(txtPrice_FeeActual.Text, bool_PriceFeeActual)

            If bool_PriceFeeActual Then
                d_PriceFeeActual = Double.Parse(txtPrice_FeeActual.Text)
                txtPrice_FeeActual.Text = FormatNumber(txtPrice_FeeActual.Text, 0)
            Else
                txtPrice_FeeActual.Text = ""
            End If

            getTotalPrice()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub txtPrice_CoolieActual_TextChanged(sender As Object, e As EventArgs) Handles txtPrice_CoolieActual.TextChanged
        Try
            MaintainScrollPositionOnPostBack = True

            Dim bool_PriceCoolieActual As Boolean
            Dim d_PriceCoolieActual As Double = 0
            Double.TryParse(txtPrice_CoolieActual.Text, bool_PriceCoolieActual)

            If bool_PriceCoolieActual Then
                d_PriceCoolieActual = Double.Parse(txtPrice_CoolieActual.Text)
                txtPrice_CoolieActual.Text = FormatNumber(txtPrice_CoolieActual.Text, 0)
            Else
                txtPrice_CoolieActual.Text = ""
            End If

            getTotalPrice()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub txtPrice_PJRActual_TextChanged(sender As Object, e As EventArgs) Handles txtPrice_PJRActual.TextChanged
        Try
            MaintainScrollPositionOnPostBack = True

            Dim bool_PricePJRActual As Boolean
            Dim d_PricePJRActual As Double = 0
            Double.TryParse(txtPrice_PJRActual.Text, bool_PricePJRActual)

            If bool_PricePJRActual Then
                d_PricePJRActual = Double.Parse(txtPrice_PJRActual.Text)
                txtPrice_PJRActual.Text = FormatNumber(txtPrice_PJRActual.Text, 0)
            Else
                txtPrice_PJRActual.Text = ""
            End If

            getTotalPrice()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub txtPrice_TenureActual_TextChanged(sender As Object, e As EventArgs) Handles txtPrice_TenureActual.TextChanged
        Try
            MaintainScrollPositionOnPostBack = True

            Dim bool_PriceTenureActual As Boolean
            Dim d_PriceTenureActual As Double = 0
            Double.TryParse(txtPrice_TenureActual.Text, bool_PriceTenureActual)

            If bool_PriceTenureActual Then
                d_PriceTenureActual = Double.Parse(txtPrice_TenureActual.Text)
                txtPrice_TenureActual.Text = FormatNumber(txtPrice_TenureActual.Text, 0)
            Else
                txtPrice_TenureActual.Text = ""
            End If

            getTotalPrice()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub txtPrice_WasteActual_TextChanged(sender As Object, e As EventArgs) Handles txtPrice_WasteActual.TextChanged
        Try
            MaintainScrollPositionOnPostBack = True

            Dim bool_PriceWasteActual As Boolean
            Dim d_PriceWasteActual As Double = 0
            Double.TryParse(txtPrice_WasteActual.Text, bool_PriceWasteActual)

            If bool_PriceWasteActual Then
                d_PriceWasteActual = Double.Parse(txtPrice_WasteActual.Text)
                txtPrice_WasteActual.Text = FormatNumber(txtPrice_WasteActual.Text, 0)
            Else
                txtPrice_WasteActual.Text = ""
            End If

            getTotalPrice()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub txtPrice_AssistActual_TextChanged(sender As Object, e As EventArgs) Handles txtPrice_AssistActual.TextChanged
        Try
            MaintainScrollPositionOnPostBack = True

            Dim bool_PriceAssistActual As Boolean
            Dim d_PriceAssistActual As Double = 0
            Double.TryParse(txtPrice_AssistActual.Text, bool_PriceAssistActual)

            If bool_PriceAssistActual Then
                d_PriceAssistActual = Double.Parse(txtPrice_AssistActual.Text)
                txtPrice_AssistActual.Text = FormatNumber(txtPrice_AssistActual.Text, 0)
            Else
                txtPrice_AssistActual.Text = ""
            End If

            getTotalPrice()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub btnAddDetail_Click(sender As Object, e As EventArgs) Handles btnAddDetail.Click
        Try
            'Validasi form yang harus di isi.
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtDeliveryNote.Text) Then
                strErrorMessage += "Delivery Note Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtTripNo_Actual.Text) Then
                strErrorMessage += "Trip No Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtDriver.Text) Then
                strErrorMessage += "Driver Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtVehicle.Text) Then
                strErrorMessage += "Vehicle Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(rbDeliveryType.Text) Then
                strErrorMessage += "Delivery Type Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCustomerTo.Text) Then
                strErrorMessage += "Delivery To Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtDestination.Text) Then
                strErrorMessage += "Destination Addres Musts Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCustomerFrom.Text) Then
                strErrorMessage += "Delivery From Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtStartDateTime_Actual.Text) Then
                strErrorMessage += "Start Date Time Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtFinishDateTime_Actual.Text) Then
                strErrorMessage += "Finish Date Time Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtKMStart.Text) Then
                strErrorMessage += "KM Start Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtKMFinish.Text) Then
                strErrorMessage += "KM Finish Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If


            Dim gvHeaderTrip As DataTable
            gvHeaderTrip = ViewState("GridTripActual")

            Dim startConv As DateTime = Convert.ToDateTime(txtStartDateTime_Actual.Text)
            Dim finishConv As DateTime = Convert.ToDateTime(txtFinishDateTime_Actual.Text)
            Dim startString As String = startConv.ToString("yyyy-MM-dd HH:mm:ss")
            Dim finishString As String = finishConv.ToString("yyyy-MM-dd HH:mm:ss")
            Dim KMActual As Integer = Convert.ToInt64(txtKMFinish.Text) - Convert.ToInt64(txtKMStart.Text)
            Dim KMActualString As String = Convert.ToString(KMActual)

            Dim gvRowTrip As DataRow
            gvRowTrip = gvHeaderTrip.NewRow()
            gvRowTrip("Fk_DeliveryNote") = hfDeliveryNote.Value
            Session("Fk_DeliveryNote_DSA_Add_Detail") = hfDeliveryNote.Value
            gvRowTrip("DeliveryNoteCode") = txtDeliveryNote.Text
            gvRowTrip("TripNo_Actual") = txtTripNo_Actual.Text
            gvRowTrip("Fk_MsDriver") = hfDriver.Value
            gvRowTrip("DriverName") = txtDriver.Text
            gvRowTrip("Fk_MsVehicle") = hfVehicle.Value
            gvRowTrip("VehicleCode") = txtVehicle.Text
            gvRowTrip("TripNo_Actual") = txtTripNo_Actual.Text
            gvRowTrip("DeliveryType_Actual") = rbDeliveryType.SelectedValue
            gvRowTrip("CustomerToName") = txtCustomerTo.Text
            gvRowTrip("Destination") = txtDestination.Text
            gvRowTrip("CustomerFromName") = txtCustomerFrom.Text
            gvRowTrip("StartDateTime_Actual") = startString
            gvRowTrip("FinishDateTime_Actual") = finishString
            gvRowTrip("KM_Start") = txtKMStart.Text
            gvRowTrip("KM_Finsih") = txtKMFinish.Text
            gvRowTrip("KM_Actual") = KMActualString
            gvRowTrip("Fuel_LiterActual") = txtFuel_LiterActual.Text
            gvRowTrip("Fuel_PriceActual") = txtFuel_PriceActual.Text
            gvRowTrip("Price_TripActual") = txtPrice_TripActual.Text
            gvRowTrip("Price_TollActual") = txtPrice_TollActual.Text
            gvRowTrip("Price_FeeActual") = txtPrice_FeeActual.Text
            gvRowTrip("Price_CoolieActual") = txtPrice_CoolieActual.Text
            gvRowTrip("Price_PJRActual") = txtPrice_PJRActual.Text
            gvRowTrip("Price_TenureActual") = txtPrice_TenureActual.Text
            gvRowTrip("Price_WasteActual") = txtPrice_WasteActual.Text
            gvRowTrip("Price_AssistActual") = txtPrice_AssistActual.Text
            gvRowTrip("Total_PriceActual") = txtTotal_PriceActual.Text
            gvRowTrip("Decription_DetailActual") = txtDescriptionDetailActual.Text

            gvHeaderTrip.Rows.Add(gvRowTrip)

            hfDeliveryNote.Value = ""
            txtDeliveryNote.Text = ""
            txtTripNo_Actual.Text = ""
            hfVehicle.Value = 0
            txtVehicle.Text = ""
            hfDriver.Value = 0
            txtDriver.Text = ""
            rbDeliveryType.SelectedValue = ""
            txtCustomerTo.Text = ""
            txtDestination.Text = ""
            txtCustomerFrom.Text = ""
            txtStartDateTime_Actual.Text = ""
            txtFinishDateTime_Actual.Text = ""
            txtKMStart.Text = ""
            txtKMFinish.Text = ""
            KMActualString = ""
            txtFuel_LiterActual.Text = ""
            txtFuel_PriceActual.Text = 0
            txtPrice_TripActual.Text = 0
            txtPrice_TollActual.Text = 0
            txtPrice_FeeActual.Text = 0
            txtPrice_CoolieActual.Text = 0
            txtPrice_PJRActual.Text = 0
            txtPrice_TenureActual.Text = 0
            txtPrice_WasteActual.Text = 0
            txtPrice_AssistActual.Text = 0
            txtTotal_PriceActual.Text = 0
            txtDescriptionDetailActual.Text = ""

            If String.IsNullOrEmpty(gvHeaderTrip.Rows(0).Item(0).ToString) Then
                gvHeaderTrip.Rows.RemoveAt(0)
            End If

            ViewState("GridTripActual") = gvHeaderTrip
            gvTrip.DataSource = gvHeaderTrip
            gvTrip.DataBind()

            'add item after insert DN on trip
            Dim getItemDN As New clsExpedisi
            Dim listItem As DataSet = New DataSet()
            getItemDN.Pk_TrDeliveryNoteHeader = Session("Fk_DeliveryNote_DSA_Add_Detail")
            If getItemDN.RetrieveDeliveryNoteDetail_DeliveryActual(listItem, strErrorMessage) Then
                For Each row As DataRow In listItem.Tables(0).Rows
                    Dim gvHeaderItem As DataTable
                    gvHeaderItem = ViewState("GridItem")

                    Dim gvRowItem As DataRow
                    gvRowItem = gvHeaderItem.NewRow()
                    gvRowItem("Fk_DeliveryNoteHeader") = row("Fk_TrDeliveryNoteHeader").ToString()
                    gvRowItem("Fk_DeliveryNoteDetail") = row("Pk_TrDeliveryNoteDetail").ToString()
                    gvRowItem("DeliveryNoteCode") = row("DeliveryNoteCode").ToString()
                    gvRowItem("TypesOfPurpose") = row("TypesOfPurpose").ToString()
                    gvRowItem("WarehouseName") = row("WarehouseName").ToString()
                    gvRowItem("SalesOrderCode") = row("SalesOrderCode").ToString()
                    gvRowItem("Code_WriteOff") = row("Code_WriteOff").ToString()
                    gvRowItem("Code_AssetMutation") = row("Code_AssetMutation").ToString()
                    gvRowItem("DeliveryNoteCode_DND") = row("DeliveryNoteCode_DND").ToString()
                    gvRowItem("SalesQuotationCode") = row("SalesQuotationCode").ToString()
                    gvRowItem("Description_SO") = row("Description_SO").ToString()
                    gvRowItem("ItemParentName") = row("ItemParentName").ToString()
                    gvRowItem("ItemParentCode") = row("ItemParentCode").ToString()
                    gvRowItem("AssetRegistrationName") = row("AssetRegistrationName").ToString()
                    gvRowItem("AssetRegistrationCode") = row("AssetRegistrationCode").ToString()
                    gvRowItem("Exchange_Quantity") = row("Exchange_Quantity").ToString()
                    gvRowItem("UomName") = row("UoMName").ToString()
                    gvRowItem("WarehouseFG") = row("WarehouseFG").ToString()
                    gvRowItem("Remark") = row("Remark").ToString()

                    If String.IsNullOrEmpty(gvHeaderItem.Rows(0).Item(0).ToString) Then
                        gvHeaderItem.Rows.RemoveAt(0)
                    End If
                    gvHeaderItem.Rows.Add(gvRowItem)
                    ViewState("GridItem") = gvHeaderItem
                    gvItem.DataSource = gvHeaderItem
                    gvItem.DataBind()
                Next
            End If


        Catch ex As Exception
            MaintainScrollPositionOnPostBack = False
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvTrip_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvTrip.RowEditing
        Try
            MaintainScrollPositionOnPostBack = True
            'formInsertNewTrip()

            gvTrip.EditIndex = e.NewEditIndex
            Dim dtHeader As New DataTable
            dtHeader = ViewState("GridTripActual")
            gvTrip.DataSource = dtHeader
            gvTrip.DataBind()

            Dim RefNo1 As HiddenField = gvTrip.Rows(gvTrip.EditIndex).FindControl("hfDeliveryNote")
            Dim RefNo2 As Label = gvTrip.Rows(gvTrip.EditIndex).FindControl("txtDeliveryNote")
            Dim RefNo3 As HiddenField = gvTrip.Rows(gvTrip.EditIndex).FindControl("hfDriver")
            Dim RefNo4 As HiddenField = gvTrip.Rows(gvTrip.EditIndex).FindControl("hfVehicle")

            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("Fk_DeliveryNote").ToString() = RefNo1.Value) And (dtHeader.Rows(i).Item("DeliveryNoteCode") = RefNo2.Text) And (dtHeader.Rows(i).Item("Fk_MsDriver").ToString() = RefNo3.Value) And (dtHeader.Rows(i).Item("Fk_MsVehicle") = RefNo4.Value) Then
                        hfDeliveryNote.Value = dtHeader.Rows(i).Item("Fk_DeliveryNote")
                        txtDeliveryNote.Text = dtHeader.Rows(i).Item("DeliveryNoteCode").ToString()
                        hfDriver.Value = dtHeader.Rows(i).Item("Fk_MsDriver")
                        txtDriver.Text = dtHeader.Rows(i).Item("DriverName")
                        hfVehicle.Value = dtHeader.Rows(i).Item("Fk_MsVehicle")
                        txtVehicle.Text = dtHeader.Rows(i).Item("VehicleCode")
                        txtTripNo_Actual.Text = dtHeader.Rows(i).Item("TripNo_Actual")
                        rbDeliveryType.SelectedValue = dtHeader.Rows(i).Item("DeliveryType_Actual")
                        txtCustomerTo.Text = dtHeader.Rows(i).Item("CustomerToName")
                        txtDestination.Text = dtHeader.Rows(i).Item("Destination")
                        txtCustomerFrom.Text = dtHeader.Rows(i).Item("CustomerFromName")
                        txtStartDateTime_Actual.Text = dtHeader.Rows(i).Item("StartDateTime_Actual")
                        txtFinishDateTime_Actual.Text = dtHeader.Rows(i).Item("FinishDateTime_Actual")
                        txtKMStart.Text = dtHeader.Rows(i).Item("KM_Start")
                        txtKMFinish.Text = dtHeader.Rows(i).Item("KM_Finsih")
                        txtFuel_LiterActual.Text = dtHeader.Rows(i).Item("Fuel_LiterActual")
                        txtFuel_PriceActual.Text = dtHeader.Rows(i).Item("Fuel_PriceActual")
                        txtPrice_TripActual.Text = dtHeader.Rows(i).Item("Price_TripActual")
                        txtPrice_TollActual.Text = dtHeader.Rows(i).Item("Price_TollActual")
                        txtPrice_FeeActual.Text = dtHeader.Rows(i).Item("Price_FeeActual")
                        txtPrice_CoolieActual.Text = dtHeader.Rows(i).Item("Price_CoolieActual")
                        txtPrice_PJRActual.Text = dtHeader.Rows(i).Item("Price_PJRActual")
                        txtPrice_TenureActual.Text = dtHeader.Rows(i).Item("Price_TenureActual")
                        txtPrice_WasteActual.Text = dtHeader.Rows(i).Item("Price_WasteActual")
                        txtPrice_AssistActual.Text = dtHeader.Rows(i).Item("Price_AssistActual")
                        txtTotal_PriceActual.Text = dtHeader.Rows(i).Item("Total_PriceActual")
                        txtDescriptionDetailActual.Text = dtHeader.Rows(i).Item("Decription_DetailActual")
                        dtHeader.Rows.Remove(dtHeader.Rows(i))
                        Exit For
                    End If
                Next
            End If

            gvTrip.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then

                Dim dataRowDetailTrip As DataRow
                dataRowDetailTrip = dtHeader.NewRow()
                dataRowDetailTrip("Fk_DeliveryNote") = 0
                dataRowDetailTrip("DeliveryNoteCode") = ""
                dataRowDetailTrip("Fk_MsDriver") = 0
                dataRowDetailTrip("DriverName") = ""
                dataRowDetailTrip("Fk_MsVehicle") = 0
                dataRowDetailTrip("VehicleCode") = ""
                dataRowDetailTrip("TripNo_Actual") = ""
                dataRowDetailTrip("DeliveryType_Actual") = ""
                dataRowDetailTrip("CustomerToName") = ""
                dataRowDetailTrip("StartDateTime_Actual") = Date.Parse("01-01-1900")
                dataRowDetailTrip("FinishDateTime_Actual") = Date.Parse("01-01-1900")
                dataRowDetailTrip("KM_Start") = ""
                dataRowDetailTrip("KM_Finsih") = ""
                dataRowDetailTrip("Fuel_LiterActual") = 0.00
                dataRowDetailTrip("Fuel_PriceActual") = 0.00
                dataRowDetailTrip("Price_TripActual") = 0.00
                dataRowDetailTrip("Price_TollActual") = 0.00
                dataRowDetailTrip("Price_FeeActual") = 0.00
                dataRowDetailTrip("Price_CoolieActual") = 0.00
                dataRowDetailTrip("Price_PJRActual") = 0.00
                dataRowDetailTrip("Price_TenureActual") = 0.00
                dataRowDetailTrip("Price_WasteActual") = 0.00
                dataRowDetailTrip("Price_AssistActual") = 0.00
                dataRowDetailTrip("Total_PriceActual") = 0.00
                dataRowDetailTrip("Decription_DetailActual") = ""
                dtHeader.Rows.Add(dataRowDetailTrip)

                ViewState("GridTripActual") = dtHeader
                gvTrip.DataSource = dtHeader
                gvTrip.DataBind()
                gvTrip.Rows(0).Cells(25).Visible = False
                gvTrip.Rows(0).Cells(26).Visible = False

                Dim gvHeaderItem As DataTable = New DataTable()
                gvHeaderItem.Columns.Add("Fk_DeliveryNoteHeader")
                gvHeaderItem.Columns.Add("Fk_DeliveryNoteDetail")
                gvHeaderItem.Columns.Add("DeliveryNoteCode")
                gvHeaderItem.Columns.Add("TypesOfPurpose")
                gvHeaderItem.Columns.Add("WarehouseName")
                gvHeaderItem.Columns.Add("SalesOrderCode")
                gvHeaderItem.Columns.Add("Code_WriteOff")
                gvHeaderItem.Columns.Add("Code_AssetMutation")
                gvHeaderItem.Columns.Add("DeliveryNoteCode_DND")
                gvHeaderItem.Columns.Add("SalesQuotationCode")
                gvHeaderItem.Columns.Add("Description_SO")
                gvHeaderItem.Columns.Add("ItemParentName")
                gvHeaderItem.Columns.Add("ItemParentCode")
                gvHeaderItem.Columns.Add("AssetRegistrationName")
                gvHeaderItem.Columns.Add("AssetRegistrationCode")
                gvHeaderItem.Columns.Add("Exchange_Quantity")
                gvHeaderItem.Columns.Add("UomName")
                gvHeaderItem.Columns.Add("WarehouseFG")
                gvHeaderItem.Columns.Add("Remark")

                Dim gvRowItem As DataRow
                gvRowItem = gvHeaderItem.NewRow()
                gvRowItem("Fk_DeliveryNoteHeader") = ""
                gvRowItem("Fk_DeliveryNoteDetail") = ""
                gvRowItem("DeliveryNoteCode") = ""
                gvRowItem("TypesOfPurpose") = ""
                gvRowItem("WarehouseName") = ""
                gvRowItem("SalesOrderCode") = ""
                gvRowItem("Code_WriteOff") = ""
                gvRowItem("Code_AssetMutation") = ""
                gvRowItem("DeliveryNoteCode_DND") = ""
                gvRowItem("SalesQuotationCode") = ""
                gvRowItem("Description_SO") = ""
                gvRowItem("ItemParentName") = ""
                gvRowItem("ItemParentCode") = ""
                gvRowItem("AssetRegistrationName") = ""
                gvRowItem("AssetRegistrationCode") = ""
                gvRowItem("Exchange_Quantity") = ""
                gvRowItem("UomName") = ""
                gvRowItem("WarehouseFG") = ""
                gvRowItem("Remark") = ""

                gvHeaderItem.Rows.Add(gvRowItem)
                ViewState("GridItem") = gvHeaderItem
                gvItem.DataSource = gvHeaderItem
                gvItem.DataBind()
            Else
                ViewState("GridTripActual") = dtHeader
                gvTrip.DataSource = dtHeader
                gvTrip.DataBind()
                gvTrip.Rows(0).Cells(25).Visible = False
                gvTrip.Rows(0).Cells(26).Visible = False
            End If

        Catch ex As Exception
            gvTrip.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvTrip_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvTrip.RowDeleting
        Try
            Dim dtHeader As New DataTable
            Dim dtHeader1 As New DataTable
            dtHeader = ViewState("GridTripActual")
            Dim RefNo As String = dtHeader.Rows(e.RowIndex).Item("DeliveryNoteCode")
            dtHeader1 = ViewState("GridItem")
            Dim RefNo1 As String = dtHeader1.Rows(e.RowIndex).Item("DeliveryNoteCode")
            dtHeader.Rows.RemoveAt(e.RowIndex)
            dtHeader1.Rows.RemoveAt(e.RowIndex)
            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("GridTripActual") = dtHeader

                gvTrip.Rows(0).Cells(20).Visible = False
                gvTrip.Rows(0).Cells(21).Visible = False
                gvTrip.DataSource = dtHeader
                gvTrip.DataBind()
                ViewState("GridItem") = dtHeader1
                gvItem.DataSource = dtHeader1
                gvItem.DataBind()
            Else
                ViewState("GridTripActual") = dtHeader
                gvTrip.DataSource = dtHeader
                gvTrip.DataBind()
                ViewState("GridItem") = dtHeader1
                gvItem.DataSource = dtHeader1
                gvItem.DataBind()
            End If
            'enableFormDetailTrip()
            btnAddDetail.Enabled = True
        Catch ex As Exception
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
    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtDeliveryPlan.Text) Then
                strErrorMessage += "Delivery Plan Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cCounter As New ClsCounter
            Dim strCode As String
            If Session("Plant") = "Bitung" Then
                cCounter.ModuleCounter = "Delivery Schedule Actual"
                cCounter.FkPlant = "1"
            End If
            If Session("Plant") = "Karawang" Then
                cCounter.ModuleCounter = "Delivery Schedule Actual"
                cCounter.FkPlant = "2"
            End If
            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim InsertDeliveryActual As New clsExpedisi
            InsertDeliveryActual.DeliveryActualCode = strCode
            InsertDeliveryActual.DeliveryActualDate = Date.Now
            InsertDeliveryActual.Fk_TrDeliveryPlanHeader_DSAH = hfDeliveryPlan.Value
            InsertDeliveryActual.Description_DSAH = txtDescription.Text
            InsertDeliveryActual.Fk_CreatorUser_DSAH = Session("UserPK")
            InsertDeliveryActual.CreatorDate_DSAH = Date.Now
            InsertDeliveryActual.Fk_EditorUser_DSAH = Session("UserPK")
            InsertDeliveryActual.LastEditorDate_DSAH = Date.Now
            InsertDeliveryActual.CreatorPosition_DSAH = Session("PkPosition")
            InsertDeliveryActual.EditorPosition_DSAH = Session("PkPosition")
            InsertDeliveryActual.DtDetailDeliveryActualDetailTrip = ViewState("GridTripActual")
            InsertDeliveryActual.DtDetailDeliveryActualDetailItem = ViewState("GridItem")

            If InsertDeliveryActual.CreateDeliveryScheduleActual(strErrorMessage) Then
                If Session("Plant") = "Bitung" Then
                    Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                    Dim con2 As New SqlConnection(constr2)
                    Dim cmd2 As New SqlCommand
                    con2.Open()
                    cmd2.CommandType = CommandType.Text
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Delivery Schedule Actual' and Fk_Plant = 1 "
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
                    cmd3.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Delivery Schedule Actual' and Fk_Plant = 2 "
                    cmd3.Connection = con3
                    cmd3.ExecuteNonQuery()
                    con3.Close()
                End If
            End If

            Response.Redirect("DeliveryScheduleActual_View.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Response.Redirect("DeliveryScheduleActual_View.aspx")
    End Sub
End Class