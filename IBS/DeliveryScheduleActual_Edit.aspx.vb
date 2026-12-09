Imports System.IO
Imports ClsMaxfoss

Public Class DeliveryScheduleActual_Edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim TotalPage As Integer

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            Session("Pk_TrDeliveryNoteHeader") = 0

                            btnBrowseDeliveryPlan.Attributes.Add(
                                "onclick", "javascript:return OpenPopupDeliveryPlan('" & hfDeliveryPlan.ClientID & "','" & txtDeliveryPlan.ClientID & "')")
                            txtDeliveryPlan.Attributes.Add("readonly", "readonly")
                            btnBrowseDN.Attributes.Add(
                                "onclick", "javascript:return OpenPopupDeliveryNoteDeliveryActual('" & hfDeliveryNote.ClientID & "','" & txtDeliveryNote.ClientID & "')")
                            txtDeliveryNote.Attributes.Add("readonly", "readonly")

                            btnBrowseDriver.Attributes.Add(
                                "onclick", "javascript:return OpenPopupDriverActual('" & hfDriver.ClientID & "','" & txtDriver.ClientID & "')")
                            txtDriver.Attributes.Add("readonly", "readonly")

                            btnBrowseVehicle.Attributes.Add(
                                "onclick", "javascript:return OpenPopupVehiclePlan('" & hfVehicle.ClientID & "','" & txtVehicle.ClientID & "')")
                            txtVehicle.Attributes.Add("readonly", "readonly")

                            'txtSalesOrder.Attributes.Add("readonly", "readonly")
                            'txtItem.Attributes.Add("readonly", "readonly")
                            txtCustomerFrom.Attributes.Add("readonly", "readonly")
                            'txtCustomerTo.Attributes.Add("readonly", "readonly")
                            'txtDescriptionSO.Attributes.Add("readonly", "readonly")
                            'txtDriverActual.Attributes.Add("readonly", "readonly")
                            ' txtVehicleActual.Attributes.Add("readonly", "readonly")



                            'set start time and finish time
                            'tsStartTime.Second = 56
                            'tsStartTime.Minute = 34
                            'tsStartTime.Hour = 12

                            'tsFinishTime.Second = 56
                            'tsFinishTime.Minute = 34
                            'tsFinishTime.Hour = 12

                            'set default value all price = 0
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

                            'get id dari grid yang dipilih, jika tidak dapat ID maka redirect DeliveryScheduleActual_View.aspx
                            If String.IsNullOrEmpty(Session("DeliveryScheduleActual.Code")) Then
                                Response.Redirect("DeliveryScheduleActual_View.aspx")
                            End If

                            Dim Pk_DeliveryScheduleActual As String = Session("DeliveryScheduleActual.Code")

                            Dim cDeliveryScheduleActual As New clsExpedisi
                            cDeliveryScheduleActual.Pk_TrDeliveryScheduleActualHeader = Pk_DeliveryScheduleActual

                            'retrieve delivery  schedule Actual header
                            If cDeliveryScheduleActual.RetrieveDeliveryScheduleActualHeader_ByPk(strErrorMessage) Then
                                txtDeliveryActualCode.Text = cDeliveryScheduleActual.DeliveryActualCode
                                txtDeliveryActualDate.Text = cDeliveryScheduleActual.DeliveryActualDate.ToString("dd-MMM-yyyy")
                                hfDeliveryPlan.Value = cDeliveryScheduleActual.Fk_TrDeliveryPlanHeader_DActH
                                txtDeliveryPlan.Text = cDeliveryScheduleActual.DeliveryPlanCode_DActH
                                txtDescription.Text = cDeliveryScheduleActual.Description_DActH

                                'retrieve delivery schedule Actual detail
                                'Dim dsDataDSP As New DataTable
                                'If cDeliveryScheduleActual.RetrieveDeliveryScheduleActualDetail_ByPk(dsDataDSP, strErrorMessage) Then
                                '    ViewState("Detail") = dsDataDSP
                                '    If dsDataDSP.Rows.Count = 0 Then
                                '        dsDataDSP.Rows.Add()
                                '        gvItem.DataSource = dsDataDSP
                                '        gvItem.DataBind()
                                '    Else
                                '        gvItem.DataSource = dsDataDSP
                                '        gvItem.DataBind()
                                '    End If
                                'Else
                                '    Throw New Exception(strErrorMessage)
                                'End If
                                Dim dsDataDSP As New DataTable
                                If cDeliveryScheduleActual.RetrieveDeliveryActualDetailTrip_ByPk(dsDataDSP, strErrorMessage) Then
                                    ViewState("Detail") = dsDataDSP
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
                                Dim getItem As New DataTable
                                If cDeliveryScheduleActual.RetrieveDeliveryActualDetailItem_ByPk(getItem, strErrorMessage) Then
                                    ViewState("GvItem") = getItem
                                    If getItem.Rows.Count = 0 Then
                                        getItem.Rows.Add()
                                        gvItem.DataSource = getItem
                                        gvItem.DataBind()
                                    Else
                                        gvItem.DataSource = getItem
                                        gvItem.DataBind()
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsExpedisi
                            cAuditTrail.TypeDeliveryScheduleActual = "Accessing Page"
                            cAuditTrail.Fk_CreatorUser_DSAH = Session("UserPK")
                            cAuditTrail.CreatorDate_DSAH = Date.Now
                            cAuditTrail.PageDeliveryScheduleActual = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                            cAuditTrail.Description_Audit_DSAH = "Accessing Page " & Path.GetFileName(Request.PhysicalPath) & " With Reference Code " & txtDeliveryActualCode.Text
                            If Not cAuditTrail.CreateAccessTrailDeliveryScheduleActual(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If
                        End If
                    End If
                Next
            Else
                Response.Redirect("Default.aspx")
            End If
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub gvItem_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvItem.RowEditing
        'edit grid
    End Sub

    Protected Sub gvItem_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvItem.RowDeleting
        'delete grid
    End Sub
    Protected Sub gvItem_RowCancelingEdit(ByVal sender As Object, ByVal e As GridViewCancelEditEventArgs)
        'cancel edit grid
    End Sub

    'Protected Sub txtDeliveryNote_TextChanged(sender As Object, e As EventArgs) Handles txtDeliveryNote.TextChanged
    '    Session("Pk_TrDeliveryNoteHeader") = hfDeliveryNote.Value

    '    Dim SalesOrderByDN As New clsExpedisi
    '    Session("Pk_TrDeliveryNoteHeader") = hfDeliveryNote.Value
    '    SalesOrderByDN.Pk_TrDeliveryNoteHeader = Session("Pk_TrDeliveryNoteHeader")
    '    If SalesOrderByDN.RetrieveSalesOrder_ByDN(strErrorMessage) Then
    '        hfDeliveryNote.Value = SalesOrderByDN.Pk_TrDeliveryNoteHeader_DSAD
    '        txtDeliveryNoteCode.Text = SalesOrderByDN.DeliveryNoteCode_DSAD
    '        hfDeliveryPlanDetail.Value = SalesOrderByDN.Fk_TrDeliverySchedulePlanDetail_DSAD
    '        txtTripNo_Actual.Text = SalesOrderByDN.TripNoPlan_DSAD
    '        hfSalesOrder.Value = SalesOrderByDN.Fk_TrSalesOrderHeader_DSAD
    '        txtSalesOrder.Text = SalesOrderByDN.SalesOrderCode_DSAD
    '        txtDescriptionSO.Text = SalesOrderByDN.Description_SO_DSAD
    '        hfItem.Value = SalesOrderByDN.Fk_MsItem_DSAD
    '        txtItem.Text = SalesOrderByDN.ItemParentName_DSAD
    '        txtQuantityActual.Text = SalesOrderByDN.Quantity_Actual
    '        hfCustomerFrom.Value = SalesOrderByDN.Fk_CustomerFrom_DSAD
    '        txtCustomerFrom.Text = SalesOrderByDN.CustomerFromName_DSAD
    '        hfCustomerTo.Value = SalesOrderByDN.Fk_CustomerTo_DSAD
    '        txtCustomerTo.Text = SalesOrderByDN.CustomerToName_DSAD
    '        hfDestination.Value = SalesOrderByDN.Fk_Destination_DSAD
    '        txtDestination.Text = SalesOrderByDN.Destination_DSAD
    '        hfDriverActual.Value = SalesOrderByDN.Fk_DriverActual
    '        txtDriverActual.Text = SalesOrderByDN.Driver_DSAD
    '        hfVehicleActual.Value = SalesOrderByDN.Fk_VehicleActual
    '        txtVehicleActual.Text = SalesOrderByDN.VehicleCode_DSAD
    '    End If
    'End Sub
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
    Protected Sub txtFuel_PriceActual_TextChanged(sender As Object, e As EventArgs) Handles txtFuel_PriceActual.TextChanged
        Try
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
            'If String.IsNullOrEmpty(rbDeliveryType.Text) Then
            '    strErrorMessage += "Delivery Type Must Be Filled In.<br />"
            'End If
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
            gvHeaderTrip = ViewState("Detail")

            Dim startConv As DateTime = Convert.ToDateTime(txtStartDateTime_Actual.Text)
            Dim finishConv As DateTime = Convert.ToDateTime(txtFinishDateTime_Actual.Text)
            Dim startString As String = startConv.ToString("yyyy-MM-dd HH:mm:ss")
            Dim finishString As String = finishConv.ToString("yyyy-MM-dd HH:mm:ss")
            Dim KMActual As Integer = Convert.ToInt64(txtKMFinish.Text) - Convert.ToInt64(txtKMStart.Text)
            Dim KMActualString As String = Convert.ToString(KMActual)

            Dim gvRowTrip As DataRow
            gvRowTrip = gvHeaderTrip.NewRow()
            gvRowTrip("Fk_TrDeliveryNoteHeader") = hfDeliveryNote.Value
            Session("Fk_DeliveryNote_DSA_Add_Detail") = hfDeliveryNote.Value
            gvRowTrip("DeliveryNoteCode") = txtDeliveryNote.Text
            gvRowTrip("TripNo_DN") = txtTripNo_Actual.Text
            gvRowTrip("Fk_MsDriver") = hfDriver.Value
            gvRowTrip("DriverName") = txtDriver.Text
            gvRowTrip("Fk_MsVehicle") = hfVehicle.Value
            gvRowTrip("VehicleCode") = txtVehicle.Text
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

            ViewState("Detail") = gvHeaderTrip
            gvTrip.DataSource = gvHeaderTrip
            gvTrip.DataBind()

            'add item after insert DN on trip
            Dim getItemDN As New clsExpedisi
            Dim listItem As DataSet = New DataSet()
            getItemDN.Pk_TrDeliveryNoteHeader = Session("Fk_DeliveryNote_DSA_Add_Detail")
            If getItemDN.RetrieveDeliveryNoteDetail_DeliveryActual(listItem, strErrorMessage) Then
                For Each row As DataRow In listItem.Tables(0).Rows
                    Dim gvHeaderItem As DataTable
                    gvHeaderItem = ViewState("GvItem")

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
                    ViewState("GvItem") = gvHeaderItem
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

    'Protected Sub btnAddDetail_Click(sender As Object, e As EventArgs) Handles btnAddDetail.Click
    '    Try
    '        strErrorMessage = ""
    '        'If String.IsNullOrEmpty(txtDeliveryNoteCode.Text) Then
    '        '    strErrorMessage += "Delivery Note Must Be Filled In.<br />"
    '        'End If
    '        'If String.IsNullOrEmpty(txtSalesOrder.Text) Then
    '        '    strErrorMessage += "Sales Order Must Be Filled In.<br />"
    '        'End If
    '        'If String.IsNullOrEmpty(txtItem.Text) Then
    '        '    strErrorMessage += "Select Item Must Be Filled In.<br />"
    '        'End If
    '        'If String.IsNullOrEmpty(txtQuantityActual.Text) Then
    '        '    strErrorMessage += "Quantity Actual Must Be Filled In.<br />"
    '        'End If
    '        'If String.IsNullOrEmpty(txtCustomerFrom.Text) Then
    '        '    strErrorMessage += "Customer From Must Be Filled In.<br />"
    '        'End If
    '        'If String.IsNullOrEmpty(txtCustomerTo.Text) Then
    '        '    strErrorMessage += "Customer To Must Be Filled In.<br />"
    '        'End If
    '        'If String.IsNullOrEmpty(txtDriverActual.Text) Then
    '        '    strErrorMessage += "Driver Actual Must Be Filled In.<br />"
    '        'End If
    '        'If String.IsNullOrEmpty(txtVehicleActual.Text) Then
    '        '    strErrorMessage += "Vehicle Actual Must Be Filled In.<br />"
    '        'End If
    '        'If String.IsNullOrEmpty(txtDeliveryDate.Text) Then
    '        '    strErrorMessage += "Delivery Date Must Be Filled In.<br />"
    '        'End If
    '        'If String.IsNullOrEmpty(txtKM_Actual.Text) Then
    '        '    strErrorMessage += "KM Actual Must Be Filled In.<br />"
    '        'End If
    '        If String.IsNullOrEmpty(txtDeliveryNote.Text) Then
    '            strErrorMessage += "Delivery Note Must Be Filled In.<br />"
    '        End If
    '        If String.IsNullOrEmpty(txtTripNo_Actual.Text) Then
    '            strErrorMessage += "Trip No Must Be Filled In.<br />"
    '        End If
    '        If String.IsNullOrEmpty(txtDriver.Text) Then
    '            strErrorMessage += "Driver Must Be Filled In.<br />"
    '        End If
    '        If String.IsNullOrEmpty(txtVehicle.Text) Then
    '            strErrorMessage += "Vehicle Must Be Filled In.<br />"
    '        End If
    '        'If String.IsNullOrEmpty(rbDeliveryType.Text) Then
    '        '    strErrorMessage += "Delivery Type Must Be Filled In.<br />"
    '        'End If
    '        If String.IsNullOrEmpty(txtCustomerTo.Text) Then
    '            strErrorMessage += "Delivery To Must Be Filled In.<br />"
    '        End If
    '        If String.IsNullOrEmpty(txtDestination.Text) Then
    '            strErrorMessage += "Destination Addres Musts Be Filled In.<br />"
    '        End If
    '        If String.IsNullOrEmpty(txtCustomerFrom.Text) Then
    '            strErrorMessage += "Delivery From Must Be Filled In.<br />"
    '        End If
    '        If String.IsNullOrEmpty(txtStartDateTime_Actual.Text) Then
    '            strErrorMessage += "Start Date Time Must Be Filled In.<br />"
    '        End If
    '        If String.IsNullOrEmpty(txtFinishDateTime_Actual.Text) Then
    '            strErrorMessage += "Finish Date Time Must Be Filled In.<br />"
    '        End If
    '        If String.IsNullOrEmpty(txtKMStart.Text) Then
    '            strErrorMessage += "KM Start Must Be Filled In.<br />"
    '        End If
    '        If String.IsNullOrEmpty(txtKMFinish.Text) Then
    '            strErrorMessage += "KM Finish Must Be Filled In.<br />"
    '        End If
    '        If String.IsNullOrEmpty(txtDestination.Text) Then
    '            strErrorMessage += "Destination Must Be Filled In.<br />"
    '        End If
    '        If Not String.IsNullOrEmpty(strErrorMessage) Then
    '            Throw New Exception(strErrorMessage)
    '        End If

    '        Dim dtHeader As New DataTable
    '        dtHeader = ViewState("Detail")

    '        For i As Integer = 0 To dtHeader.Rows.Count - 1
    '            If txtTripNo_Actual.Text = dtHeader.Rows(i).Item("TripNo_DN").ToString Then
    '                Throw New Exception("This Trip Already Selected.")
    '            End If
    '        Next

    'Dim startTimeConvert As DateTime = Convert.ToDateTime(tsStartTime.Hour & ":" & tsStartTime.Minute & ":" & tsStartTime.Second)
    'Dim startTimeConverted As String = startTimeConvert.ToString("HH:mm:ss")

    'Dim finishTime As String = tsFinishTime.Hour & ":" & tsFinishTime.Minute & ":" & tsFinishTime.Second
    'Dim finishTimeConvert As DateTime = Convert.ToDateTime(tsFinishTime.Hour & ":" & tsFinishTime.Minute & ":" & tsFinishTime.Second)
    'Dim finishTimeConverted As String = finishTimeConvert.ToString("HH:mm:ss")

    'Dim dr As DataRow
    'dr = dtHeader.NewRow()
    'dr("Fk_TrDeliveryNoteHeader") = hfDeliveryNote.Value
    'dr("DeliveryNoteCode") = txtDeliveryNoteCode.Text
    'dr("Fk_TrDeliverySchedulePlanDetail") = hfDeliveryPlanDetail.Value
    'dr("FK_TrSalesOrderHeader") = hfSalesOrder.Value
    'dr("SalesOrderCode") = txtSalesOrder.Text
    'dr("Description_SO") = txtDescriptionSO.Text
    'dr("FK_MsItem") = hfItem.Value
    'dr("ItemParentName") = txtItem.Text
    'dr("Quantity_Actual") = txtQuantityActual.Text
    'dr("Fk_CustomerFrom") = hfCustomerFrom.Value
    'dr("CustNameFrom") = txtCustomerFrom.Text
    'dr("Fk_CustomerTo") = hfCustomerTo.Value
    'dr("CustNameTo") = txtCustomerTo.Text
    'dr("Fk_Destination") = hfDestination.Value
    'dr("Destination") = txtDestination.Text
    'dr("Fk_DriverActual") = hfDriverActual.Value
    'dr("EmployeeName") = txtDriverActual.Text
    'dr("Fk_VehicleActual") = hfVehicleActual.Value
    'dr("VehicleCode") = txtVehicleActual.Text
    'dr("Delivery_Date") = txtDeliveryDate.Text
    'dr("StartTime_Actual") = startTimeConverted
    'dr("FinishTime_Actual") = finishTimeConverted
    'dr("FinishTime_Actual") = finishTimeConverted
    'dr("TripNo_Actual") = txtTripNo_Actual.Text
    'dr("KM_Actual") = txtKM_Actual.Text
    'dr("Fuel_Actual") = txtFuel_LiterActual.Text
    'dr("Fuel_PriceActual") = txtFuel_PriceActual.Text
    'dr("Price_TripActual") = txtPrice_TripActual.Text
    'dr("Price_TollActual") = txtPrice_TollActual.Text
    'dr("Price_FeeActual") = txtPrice_FeeActual.Text
    'dr("Price_CoolieActual") = txtPrice_CoolieActual.Text
    'dr("Price_PJRActual") = txtPrice_PJRActual.Text
    'dr("Price_TenureActual") = txtPrice_TenureActual.Text
    'dr("Price_WasteActual") = txtPrice_WasteActual.Text
    'dr("Price_AssistActual") = txtPrice_AssistActual.Text
    'dr("Total_PriceActual") = txtTotal_PriceActual.Text
    'dr("DescriptionDetail") = txtDescriptionDetail.Text

    'dtHeader.Rows.Add(dr)

    'hfDeliveryPlanDetail.Value = ""
    'hfDeliveryNote.Value = ""
    'txtDeliveryNoteCode.Text = ""
    'hfSalesOrder.Value = ""
    'txtSalesOrder.Text = ""
    'txtDescriptionSO.Text = ""
    'hfItem.Value = ""
    'txtItem.Text = ""
    'txtQuantityActual.Text = ""
    'hfCustomerFrom.Value = ""
    'txtCustomerFrom.Text = ""
    'hfCustomerTo.Value = ""
    'txtCustomerTo.Text = ""
    'hfDestination.Value = ""
    'txtDestination.Text = ""
    'hfDriverActual.Value = ""
    'txtDriverActual.Text = ""
    'hfVehicleActual.Value = ""
    'txtVehicleActual.Text = ""
    'txtDeliveryDate.Text = ""
    'tsStartTime.Second = 56
    'tsStartTime.Minute = 34
    'tsStartTime.Hour = 12
    'tsFinishTime.Second = 56
    'tsFinishTime.Minute = 34
    'tsFinishTime.Hour = 12
    'txtTripNo_Actual.Text = ""
    'txtKM_Actual.Text = ""
    'txtFuel_LiterActual.Text = 0
    'txtFuel_PriceActual.Text = 0
    'txtPrice_TripActual.Text = 0
    'txtPrice_TollActual.Text = 0
    'txtPrice_FeeActual.Text = 0
    'txtPrice_CoolieActual.Text = 0
    'txtPrice_PJRActual.Text = 0
    'txtPrice_TenureActual.Text = 0
    'txtPrice_WasteActual.Text = 0
    'txtPrice_AssistActual.Text = 0
    'txtTotal_PriceActual.Text = 0
    'txtDescriptionDetail.Text = ""

    'If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
    '    dtHeader.Rows.RemoveAt(0)
    'End If
    'ViewState("Detail") = dtHeader
    'gvItem.DataSource = dtHeader
    'gvItem.DataBind()
    'Dim gvHeaderTrip As DataTable
    '        gvHeaderTrip = ViewState("Detail")

    '        Dim startConv As DateTime = Convert.ToDateTime(txtStartDateTime_Actual.Text)
    '        Dim finishConv As DateTime = Convert.ToDateTime(txtFinishDateTime_Actual.Text)
    '        Dim startString As String = startConv.ToString("yyyy-MM-dd HH:mm:ss")
    '        Dim finishString As String = finishConv.ToString("yyyy-MM-dd HH:mm:ss")
    '        Dim KMActual As Integer = Convert.ToInt64(txtKMFinish.Text) - Convert.ToInt64(txtKMStart.Text)
    '        Dim KMActualString As String = Convert.ToString(KMActual)

    '        Dim gvRowTrip As DataRow
    '        gvRowTrip = gvHeaderTrip.NewRow()
    '        gvRowTrip("Fk_TrDeliveryNoteHeader") = hfDeliveryNote.Value
    '        Session("Fk_DeliveryNote_DSA_Add_Detail") = hfDeliveryNote.Value
    '        gvRowTrip("DeliveryNoteCode") = txtDeliveryNote.Text
    '        gvRowTrip("TripNo_DN") = txtTripNo_Actual.Text
    '        gvRowTrip("Fk_MsDriver") = hfDriver.Value
    '        gvRowTrip("DriverName") = txtDriver.Text
    '        gvRowTrip("Fk_MsVehicle") = hfVehicle.Value
    '        gvRowTrip("VehicleCode") = txtVehicle.Text
    '        gvRowTrip("DeliveryType_Actual") = rbDeliveryType.SelectedValue
    '        gvRowTrip("CustomerToName") = txtCustomerTo.Text
    '        gvRowTrip("Destination") = txtDestination.Text
    '        gvRowTrip("CustomerFromName") = txtCustomerFrom.Text
    '        gvRowTrip("StartDateTime_Actual") = startString
    '        gvRowTrip("FinishDateTime_Actual") = finishString
    '        gvRowTrip("KM_Start") = txtKMStart.Text
    '        gvRowTrip("KM_Finsih") = txtKMFinish.Text
    '        gvRowTrip("KM_Actual") = KMActualString
    '        gvRowTrip("Fuel_LiterActual") = txtFuel_LiterActual.Text
    '        gvRowTrip("Fuel_PriceActual") = txtFuel_PriceActual.Text
    '        gvRowTrip("Price_TripActual") = txtPrice_TripActual.Text
    '        gvRowTrip("Price_TollActual") = txtPrice_TollActual.Text
    '        gvRowTrip("Price_FeeActual") = txtPrice_FeeActual.Text
    '        gvRowTrip("Price_CoolieActual") = txtPrice_CoolieActual.Text
    '        gvRowTrip("Price_PJRActual") = txtPrice_PJRActual.Text
    '        gvRowTrip("Price_TenureActual") = txtPrice_TenureActual.Text
    '        gvRowTrip("Price_WasteActual") = txtPrice_WasteActual.Text
    '        gvRowTrip("Price_AssistActual") = txtPrice_AssistActual.Text
    '        gvRowTrip("Total_PriceActual") = txtTotal_PriceActual.Text
    '        gvRowTrip("Decription_DetailActual") = txtDescriptionDetailActual.Text

    '        gvHeaderTrip.Rows.Add(gvRowTrip)

    '        hfDeliveryNote.Value = ""
    '        txtDeliveryNote.Text = ""
    '        txtTripNo_Actual.Text = ""
    '        hfVehicle.Value = 0
    '        txtVehicle.Text = ""
    '        hfDriver.Value = 0
    '        txtDriver.Text = ""
    '        rbDeliveryType.SelectedValue = ""
    '        txtCustomerTo.Text = ""
    '        txtDestination.Text = ""
    '        txtCustomerFrom.Text = ""
    '        txtStartDateTime_Actual.Text = ""
    '        txtFinishDateTime_Actual.Text = ""
    '        txtKMStart.Text = ""
    '        txtKMFinish.Text = ""
    '        KMActualString = ""
    '        txtFuel_LiterActual.Text = ""
    '        txtFuel_PriceActual.Text = 0
    '        txtPrice_TripActual.Text = 0
    '        txtPrice_TollActual.Text = 0
    '        txtPrice_FeeActual.Text = 0
    '        txtPrice_CoolieActual.Text = 0
    '        txtPrice_PJRActual.Text = 0
    '        txtPrice_TenureActual.Text = 0
    '        txtPrice_WasteActual.Text = 0
    '        txtPrice_AssistActual.Text = 0
    '        txtTotal_PriceActual.Text = 0
    '        txtDescriptionDetailActual.Text = ""

    '        If String.IsNullOrEmpty(gvHeaderTrip.Rows(0).Item(0).ToString) Then
    '            gvHeaderTrip.Rows.RemoveAt(0)
    '        End If

    '        ViewState("GridTripActual") = gvHeaderTrip
    '        gvTrip.DataSource = gvHeaderTrip
    '        gvTrip.DataBind()

    '        'add item after insert DN on trip
    '        Dim getItemDN As New clsExpedisi
    '        Dim listItem As DataSet = New DataSet()
    '        getItemDN.Pk_TrDeliveryNoteHeader = Session("Fk_DeliveryNote_DSA_Add_Detail")
    '        If getItemDN.RetrieveDeliveryNoteDetail_DeliveryActual(listItem, strErrorMessage) Then
    '            For Each row As DataRow In listItem.Tables(0).Rows
    '                Dim gvHeaderItem As DataTable
    '                gvHeaderItem = ViewState("GvItem")

    '                Dim gvRowItem As DataRow
    '                gvRowItem = gvHeaderItem.NewRow()
    '                gvRowItem("Fk_DeliveryNoteHeader") = row("Fk_TrDeliveryNoteHeader").ToString()
    '                gvRowItem("Fk_DeliveryNoteDetail") = row("Pk_TrDeliveryNoteDetail").ToString()
    '                gvRowItem("DeliveryNoteCode") = row("DeliveryNoteCode").ToString()
    '                gvRowItem("TypesOfPurpose") = row("TypesOfPurpose").ToString()
    '                gvRowItem("WarehouseName") = row("WarehouseName").ToString()
    '                gvRowItem("SalesOrderCode") = row("SalesOrderCode").ToString()
    '                gvRowItem("Code_WriteOff") = row("Code_WriteOff").ToString()
    '                gvRowItem("Code_AssetMutation") = row("Code_AssetMutation").ToString()
    '                gvRowItem("DeliveryNoteCode_DND") = row("DeliveryNoteCode_DND").ToString()
    '                gvRowItem("SalesQuotationCode") = row("SalesQuotationCode").ToString()
    '                gvRowItem("Description_SO") = row("Description_SO").ToString()
    '                gvRowItem("ItemParentName") = row("ItemParentName").ToString()
    '                gvRowItem("ItemParentCode") = row("ItemParentCode").ToString()
    '                gvRowItem("AssetRegistrationName") = row("AssetRegistrationName").ToString()
    '                gvRowItem("AssetRegistrationCode") = row("AssetRegistrationCode").ToString()
    '                gvRowItem("Exchange_Quantity") = row("Exchange_Quantity").ToString()
    '                gvRowItem("UomName") = row("UoMName").ToString()
    '                gvRowItem("WarehouseFG") = row("WarehouseFG").ToString()
    '                gvRowItem("Remark") = row("Remark").ToString()

    '                If String.IsNullOrEmpty(gvHeaderItem.Rows(0).Item(0).ToString) Then
    '                    gvHeaderItem.Rows.RemoveAt(0)
    '                End If
    '                gvHeaderItem.Rows.Add(gvRowItem)
    '                ViewState("GridItem") = gvHeaderItem
    '                gvItem.DataSource = gvHeaderItem
    '                gvItem.DataBind()
    '            Next
    '        End If

    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub
    'Protected Sub gvTrip_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvTrip.RowEditing
    '    Try
    '        MaintainScrollPositionOnPostBack = True
    '        'formInsertNewTrip()

    '        gvTrip.EditIndex = e.NewEditIndex
    '        Dim dtHeader As New DataTable
    '        dtHeader = ViewState("Detail")
    '        gvTrip.DataSource = dtHeader
    '        gvTrip.DataBind()

    '        Dim RefNo1 As HiddenField = gvTrip.Rows(gvTrip.EditIndex).FindControl("hfDeliveryNote")
    '        Dim RefNo2 As Label = gvTrip.Rows(gvTrip.EditIndex).FindControl("txtDeliveryNote")
    '        Dim RefNo3 As HiddenField = gvTrip.Rows(gvTrip.EditIndex).FindControl("hfDriver")
    '        Dim RefNo4 As HiddenField = gvTrip.Rows(gvTrip.EditIndex).FindControl("hfVehicle")

    '        If dtHeader.Rows.Count >= 1 Then
    '            For i As Integer = 0 To dtHeader.Rows.Count - 1
    '                If (dtHeader.Rows(i).Item("Fk_DeliveryNote").ToString() = RefNo1.Value) And (dtHeader.Rows(i).Item("DeliveryNoteCode") = RefNo2.Text) And (dtHeader.Rows(i).Item("Fk_MsDriver").ToString() = RefNo3.Value) And (dtHeader.Rows(i).Item("Fk_MsVehicle") = RefNo4.Value) Then
    '                    hfDeliveryNote.Value = dtHeader.Rows(i).Item("Fk_DeliveryNote")
    '                    txtDeliveryNote.Text = dtHeader.Rows(i).Item("DeliveryNoteCode").ToString()
    '                    hfDriver.Value = dtHeader.Rows(i).Item("Fk_MsDriver")
    '                    txtDriver.Text = dtHeader.Rows(i).Item("DriverName")
    '                    hfVehicle.Value = dtHeader.Rows(i).Item("Fk_MsVehicle")
    '                    txtVehicle.Text = dtHeader.Rows(i).Item("VehicleCode")
    '                    txtTripNo_Actual.Text = dtHeader.Rows(i).Item("TripNo_Actual")
    '                    rbDeliveryType.SelectedValue = dtHeader.Rows(i).Item("DeliveryType_Actual")
    '                    txtCustomerTo.Text = dtHeader.Rows(i).Item("CustomerToName")
    '                    txtDestination.Text = dtHeader.Rows(i).Item("Destination")
    '                    txtCustomerFrom.Text = dtHeader.Rows(i).Item("CustomerFromName")
    '                    txtStartDateTime_Actual.Text = dtHeader.Rows(i).Item("StartDateTime_Actual")
    '                    txtFinishDateTime_Actual.Text = dtHeader.Rows(i).Item("FinishDateTime_Actual")
    '                    txtKMStart.Text = dtHeader.Rows(i).Item("KM_Start")
    '                    txtKMFinish.Text = dtHeader.Rows(i).Item("KM_Finsih")
    '                    txtFuel_LiterActual.Text = dtHeader.Rows(i).Item("Fuel_LiterActual")
    '                    txtFuel_PriceActual.Text = dtHeader.Rows(i).Item("Fuel_PriceActual")
    '                    txtPrice_TripActual.Text = dtHeader.Rows(i).Item("Price_TripActual")
    '                    txtPrice_TollActual.Text = dtHeader.Rows(i).Item("Price_TollActual")
    '                    txtPrice_FeeActual.Text = dtHeader.Rows(i).Item("Price_FeeActual")
    '                    txtPrice_CoolieActual.Text = dtHeader.Rows(i).Item("Price_CoolieActual")
    '                    txtPrice_PJRActual.Text = dtHeader.Rows(i).Item("Price_PJRActual")
    '                    txtPrice_TenureActual.Text = dtHeader.Rows(i).Item("Price_TenureActual")
    '                    txtPrice_WasteActual.Text = dtHeader.Rows(i).Item("Price_WasteActual")
    '                    txtPrice_AssistActual.Text = dtHeader.Rows(i).Item("Price_AssistActual")
    '                    txtTotal_PriceActual.Text = dtHeader.Rows(i).Item("Total_PriceActual")
    '                    txtDescriptionDetailActual.Text = dtHeader.Rows(i).Item("Decription_DetailActual")
    '                    dtHeader.Rows.Remove(dtHeader.Rows(i))
    '                    Exit For
    '                End If
    '            Next
    '        End If

    '        gvTrip.EditIndex = -1
    '        If dtHeader.Rows.Count = 0 Then

    '            Dim dataRowDetailTrip As DataRow
    '            dataRowDetailTrip = dtHeader.NewRow()
    '            dataRowDetailTrip("Fk_DeliveryNote") = 0
    '            dataRowDetailTrip("DeliveryNoteCode") = ""
    '            dataRowDetailTrip("Fk_MsDriver") = 0
    '            dataRowDetailTrip("DriverName") = ""
    '            dataRowDetailTrip("Fk_MsVehicle") = 0
    '            dataRowDetailTrip("VehicleCode") = ""
    '            dataRowDetailTrip("TripNo_Actual") = ""
    '            dataRowDetailTrip("DeliveryType_Actual") = ""
    '            dataRowDetailTrip("CustomerToName") = ""
    '            dataRowDetailTrip("StartDateTime_Actual") = Date.Parse("01-01-1900")
    '            dataRowDetailTrip("FinishDateTime_Actual") = Date.Parse("01-01-1900")
    '            dataRowDetailTrip("KM_Start") = ""
    '            dataRowDetailTrip("KM_Finsih") = ""
    '            dataRowDetailTrip("Fuel_LiterActual") = 0.00
    '            dataRowDetailTrip("Fuel_PriceActual") = 0.00
    '            dataRowDetailTrip("Price_TripActual") = 0.00
    '            dataRowDetailTrip("Price_TollActual") = 0.00
    '            dataRowDetailTrip("Price_FeeActual") = 0.00
    '            dataRowDetailTrip("Price_CoolieActual") = 0.00
    '            dataRowDetailTrip("Price_TollPlan") = 0.00
    '            dataRowDetailTrip("Price_FeePlan") = 0.00
    '            dataRowDetailTrip("Price_CooliePlan") = 0.00
    '            dataRowDetailTrip("Price_PJRActual") = 0.00
    '            dataRowDetailTrip("Price_TenureActual") = 0.00
    '            dataRowDetailTrip("Price_WasteActual") = 0.00
    '            dataRowDetailTrip("Price_AssistActual") = 0.00
    '            dataRowDetailTrip("Total_PriceActual") = 0.00
    '            dataRowDetailTrip("Decription_DetailActual") = ""
    '            dtHeader.Rows.Add(dataRowDetailTrip)

    '            ViewState("GridTripActual") = dtHeader
    '            gvTrip.DataSource = dtHeader
    '            gvTrip.DataBind()
    '        Else
    '            ViewState("GridTripActual") = dtHeader
    '            gvTrip.DataSource = dtHeader
    '            gvTrip.DataBind()
    '        End If

    '    Catch ex As Exception
    '        gvTrip.EditIndex = -1
    '        Me.cvErrorMessage.IsValid = False
    '        Me.cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub
    Protected Sub gvTrip_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvTrip.RowEditing
        Try
            MaintainScrollPositionOnPostBack = True
            'formInsertNewTrip()

            gvTrip.EditIndex = e.NewEditIndex
            Dim dtHeader As New DataTable
            dtHeader = ViewState("Detail")
            gvTrip.DataSource = dtHeader
            gvTrip.DataBind()

            Dim RefNo1 As HiddenField = gvTrip.Rows(gvTrip.EditIndex).FindControl("hfDeliveryNote")
            Dim RefNo2 As Label = gvTrip.Rows(gvTrip.EditIndex).FindControl("txtDeliveryNote")
            Dim RefNo3 As HiddenField = gvTrip.Rows(gvTrip.EditIndex).FindControl("hfDriver")
            Dim RefNo4 As HiddenField = gvTrip.Rows(gvTrip.EditIndex).FindControl("hfVehicle")

            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("Fk_TrDeliveryNoteHeader").ToString() = RefNo1.Value) And (dtHeader.Rows(i).Item("DeliveryNoteCode") = RefNo2.Text) And (dtHeader.Rows(i).Item("Fk_MsDriver").ToString() = RefNo3.Value) And (dtHeader.Rows(i).Item("Fk_MsVehicle") = RefNo4.Value) Then
                        hfDeliveryNote.Value = dtHeader.Rows(i).Item("Fk_TrDeliveryNoteHeader")
                        txtDeliveryNote.Text = dtHeader.Rows(i).Item("DeliveryNoteCode").ToString()
                        hfDriver.Value = dtHeader.Rows(i).Item("Fk_MsDriver")
                        txtDriver.Text = dtHeader.Rows(i).Item("DriverName")
                        hfVehicle.Value = dtHeader.Rows(i).Item("Fk_MsVehicle")
                        txtVehicle.Text = dtHeader.Rows(i).Item("VehicleCode")
                        txtTripNo_Actual.Text = dtHeader.Rows(i).Item("TripNo_DN")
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

                Dim gvHeaderTripActual As DataTable = New DataTable()
                gvHeaderTripActual.Columns.Add("TripNo_DN")
                gvHeaderTripActual.Columns.Add("Fk_TrDeliveryNoteHeader")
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
                gvRowTripActual("TripNo_DN") = ""
                gvRowTripActual("Fk_TrDeliveryNoteHeader") = ""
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
                ViewState("Detail") = gvHeaderTripActual
                gvTrip.DataSource = gvHeaderTripActual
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
                ViewState("GvItem") = gvHeaderItem
                gvItem.DataSource = gvHeaderItem
                gvItem.DataBind()

            Else
                ViewState("Detail") = dtHeader
                gvTrip.DataSource = dtHeader
                gvTrip.DataBind()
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
            dtHeader = ViewState("Detail")
            Dim RefNo As String = dtHeader.Rows(e.RowIndex).Item("DeliveryNoteCode")
            dtHeader1 = ViewState("GvItem")
            Dim RefNo1 As String = dtHeader1.Rows(e.RowIndex).Item("DeliveryNoteCode")
            dtHeader.Rows.RemoveAt(e.RowIndex)
            dtHeader1.Rows.RemoveAt(e.RowIndex)
            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("Detail") = dtHeader

                gvTrip.Rows(0).Cells(20).Visible = False
                gvTrip.Rows(0).Cells(21).Visible = False
                gvTrip.DataSource = dtHeader
                gvTrip.DataBind()
                ViewState("GvItem") = dtHeader1
                gvItem.DataSource = dtHeader1
                gvItem.DataBind()
            Else
                ViewState("Detail") = dtHeader
                gvTrip.DataSource = dtHeader
                gvTrip.DataBind()
                ViewState("GvItem") = dtHeader1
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
    Protected Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try

            Dim InsertDSA As New clsExpedisi
            InsertDSA.Pk_TrDeliveryScheduleActualHeader = Session("DeliveryScheduleActual.Code")
            'InsertDSA.DeliveryType_DSAH = rbDeliveryType.SelectedValue
            InsertDSA.Fk_TrDeliveryPlanHeader_DSAH = CInt(hfDeliveryPlan.Value)
            InsertDSA.Description_DSAH = txtDescription.Text
            InsertDSA.Fk_EditorUser_DSAH = Session("UserPK")
            InsertDSA.LastEditorDate_DSAH = Date.Now
            InsertDSA.EditorPosition_DSAH = Session("PkPosition")
            InsertDSA.DtDetailDeliveryActualDetailTrip = ViewState("Detail")
            InsertDSA.DtDetailDeliveryActualDetailItem = ViewState("GvItem")
            If InsertDSA.EdiDeliveryScheduleActual(strErrorMessage) Then
                ' here code if create DSP Is success
                Dim cAuditTrail As New clsExpedisi
                cAuditTrail.TypeDeliveryScheduleActual = "Edit"
                cAuditTrail.Fk_CreatorUser_DSAH = Session("UserPK")
                cAuditTrail.CreatorDate_DSAH = Date.Now
                cAuditTrail.PageDeliveryScheduleActual = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                cAuditTrail.Description_Audit_DSAH = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtDeliveryActualCode.Text
                If Not cAuditTrail.CreateActionTrailDeliveryScheduleActual(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
            Else
                Throw New Exception(strErrorMessage)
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