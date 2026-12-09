Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Public Class SalesReturn_Add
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
                            Session("Pk_TrDeliveryNoteHeader") = 0
                            Session("Pk_TrDeliveryNoteDetail") = 0
                            Session("CurrentURL") = HttpContext.Current.Request.Url.AbsolutePath

                            rbIsInsertAllItem.SelectedValue = "No"

                            btnBrowseCustomer.Attributes.Add(
                                "onclick", "javascript:return OpenPopupCustomer('" & hfCustomer.ClientID & "','" & txtCustomer.ClientID & "')")
                            txtCustomer.Attributes.Add("readonly", "readonly")

                            btnBrowseDeliveryNoteHeader.Attributes.Add(
                                "onclick", "javascript:return OpenPopupDeliveryNoteSalesReturn('" & hfDeliveryNoteHeader.ClientID & "','" & txtDeliveryNoteHeader.ClientID & "', '" & txtDescriptionDN.ClientID & "')")
                            txtDeliveryNoteHeader.Attributes.Add("readonly", "readonly")

                            btnBrowseSalesOrder.Attributes.Add(
                                "onclick", "javascript:return OpenPopupSalesOrderByDN('" & hfSalesOrder.ClientID & "','" & txtSalesOrder.ClientID & "','" & hfDeliveryNoteDetail.ClientID & "')")
                            txtSalesOrder.Attributes.Add("readonly", "readonly")

                            btnBrowseWarehouse.Attributes.Add(
                                "onclick", "javascript:return OpenPopupWarehouse('" & hfWarehouse.ClientID & "','" & txtWarehouse.ClientID & "')")
                            txtWarehouse.Attributes.Add("readonly", "readonly")

                            rbIsInsertAllItem.Attributes.Add("onclick", "getValue()")

                            Dim detailColumn As New DataTable
                            detailColumn.Columns.Add("Fk_TrDeliveryNoteHeader")
                            detailColumn.Columns.Add("Fk_TrDeliveryNoteDetail")
                            detailColumn.Columns.Add("DeliveryNoteCode")
                            detailColumn.Columns.Add("Description_DetailDN")
                            detailColumn.Columns.Add("Fk_TrSalesOrderHeader")
                            detailColumn.Columns.Add("SalesOrderCode")
                            detailColumn.Columns.Add("Fk_TrSalesQuotationHeader")
                            detailColumn.Columns.Add("SalesQuotationCode")
                            detailColumn.Columns.Add("Fk_MsItem")
                            detailColumn.Columns.Add("ItemParentName")
                            detailColumn.Columns.Add("ItemParentCode")
                            detailColumn.Columns.Add("PartNumber")
                            detailColumn.Columns.Add("Quantity")
                            detailColumn.Columns.Add("Description_DetailSRD")
                            detailColumn.Columns.Add("Fk_MsWarehouse")
                            detailColumn.Columns.Add("WarehouseName")
                            'detailColumn.Columns.Add("StockCondition")

                            Dim detailRow As DataRow
                            detailRow = detailColumn.NewRow()
                            detailRow("Fk_TrDeliveryNoteHeader") = ""
                            detailRow("Fk_TrDeliveryNoteDetail") = ""
                            detailRow("DeliveryNoteCode") = ""
                            detailRow("Description_DetailDN") = ""
                            detailRow("Fk_TrSalesOrderHeader") = ""
                            detailRow("SalesOrderCode") = ""
                            detailRow("Fk_TrSalesQuotationHeader") = ""
                            detailRow("SalesQuotationCode") = ""
                            detailRow("Fk_MsItem") = ""
                            detailRow("ItemParentName") = ""
                            detailRow("ItemParentCode") = ""
                            detailRow("PartNumber") = ""
                            detailRow("Quantity") = ""
                            detailRow("Description_DetailSRD") = ""
                            detailRow("Fk_MsWarehouse") = ""
                            detailRow("WarehouseName") = ""
                            'detailRow("StockCondition") = ""
                            detailColumn.Rows.Add(detailRow)

                            ViewState("detailColumn") = detailColumn
                            gvDN.DataSource = detailColumn
                            gvDN.DataBind()


                            If String.IsNullOrEmpty(detailColumn.Rows(0).Item(0).ToString) Then
                                detailColumn.Rows.RemoveAt(0)
                            End If

                            Dim cAuditTrail As New clsExpedisi
                            cAuditTrail.TypeSalesReturn = "Accessing Page"
                            cAuditTrail.Fk_CreatorUserSRH = Session("UserPK")
                            cAuditTrail.CreatorDateSRH = Date.Now
                            cAuditTrail.PageSalesReturn = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Add.aspx"
                            cAuditTrail.Description_Audit_SRH = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailSalesReturn(strErrorMessage) Then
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

        btnBrowseDeliveryNoteHeader.Enabled = True
        hfDeliveryNoteHeader.Value = Nothing
        txtDescriptionDN.Text = Nothing
        txtDeliveryNoteHeader.Text = Nothing
        hfDeliveryNoteDetail.Value = Nothing
        hfSalesOrder.Value = Nothing
        txtSalesOrder.Text = Nothing
        hfSalesQuotation.Value = Nothing
        txtSalesQuotationCode.Text = Nothing
        hfItem.Value = Nothing
        txtItemParentName.Text = Nothing
        txtItemParentCode.Text = Nothing
        txtPartNumber.Text = Nothing
        txtQuantity.Text = Nothing
        txtDescription_DetailSRD.Text = Nothing
        hfWarehouse.Value = Nothing
        txtWarehouse.Text = Nothing
        'rbStockCondition.SelectedValue = "Good Stock"

        Dim detailColumn As New DataTable
        detailColumn.Columns.Add("Fk_TrDeliveryNoteHeader")
        detailColumn.Columns.Add("Fk_TrDeliveryNoteDetail")
        detailColumn.Columns.Add("DeliveryNoteCode")
        detailColumn.Columns.Add("Description_DetailDN")
        detailColumn.Columns.Add("Fk_TrSalesOrderHeader")
        detailColumn.Columns.Add("SalesOrderCode")
        detailColumn.Columns.Add("Fk_TrSalesQuotationHeader")
        detailColumn.Columns.Add("SalesQuotationCode")
        detailColumn.Columns.Add("Fk_MsItem")
        detailColumn.Columns.Add("ItemParentName")
        detailColumn.Columns.Add("ItemParentCode")
        detailColumn.Columns.Add("PartNumber")
        detailColumn.Columns.Add("Quantity")
        detailColumn.Columns.Add("Description_DetailSRD")
        detailColumn.Columns.Add("Fk_MsWarehouse")
        detailColumn.Columns.Add("WarehouseName")
        'detailColumn.Columns.Add("StockCondition")

        Dim detailRow As DataRow
        detailRow = detailColumn.NewRow()
        detailRow("Fk_TrDeliveryNoteHeader") = ""
        detailRow("Fk_TrDeliveryNoteDetail") = ""
        detailRow("DeliveryNoteCode") = ""
        detailRow("Description_DetailDN") = ""
        detailRow("Fk_TrSalesOrderHeader") = ""
        detailRow("SalesOrderCode") = ""
        detailRow("Fk_TrSalesQuotationHeader") = ""
        detailRow("SalesQuotationCode") = ""
        detailRow("Fk_MsItem") = ""
        detailRow("ItemParentName") = ""
        detailRow("ItemParentCode") = ""
        detailRow("PartNumber") = ""
        detailRow("Quantity") = ""
        detailRow("Description_DetailSRD") = ""
        detailRow("Fk_MsWarehouse") = ""
        detailRow("WarehouseName") = ""
        'detailRow("StockCondition") = ""
        detailColumn.Rows.Add(detailRow)

        ViewState("detailColumn") = detailColumn
        gvDN.DataSource = detailColumn
        gvDN.DataBind()

        If String.IsNullOrEmpty(detailColumn.Rows(0).Item(0).ToString) Then
            detailColumn.Rows.RemoveAt(0)
        End If

        btnBrowseSalesOrder.Enabled = False
    End Sub

    Protected Sub txtDeliveryNoteHeader_TextChanged(sender As Object, e As EventArgs) Handles txtDeliveryNoteHeader.TextChanged
        Session("Pk_TrDeliveryNoteHeader") = hfDeliveryNoteHeader.Value

        Dim SalesReturn As New clsExpedisi
        SalesReturn.Pk_TrDeliveryNoteHeader = hfDeliveryNoteHeader.Value
        If SalesReturn.RetrieveDeliveryNote_ByPk(strErrorMessage) Then
            txtDescriptionDN.Text = SalesReturn.Description_DNH
        End If

        rbIsInsertAllItem.SelectedValue = "No"
        btnBrowseSalesOrder.Enabled = True
    End Sub

    Protected Sub hfDeliveryNoteDetail_ValueChanged(sender As Object, e As EventArgs) Handles hfDeliveryNoteDetail.ValueChanged
        Session("Pk_TrDeliveryNoteDetail") = hfDeliveryNoteDetail.Value

        Dim SalesReturn As New clsExpedisi
        SalesReturn.Fk_TrDeliveryNoteDetailSRD = Session("Pk_TrDeliveryNoteDetail")
        If SalesReturn.RetrieveDNDetailSalesReturn_ByPk(strErrorMessage) Then
            hfDeliveryNoteHeader.Value = SalesReturn.Fk_TrDeliveryNoteHeaderSRD
            hfDeliveryNoteDetail.Value = SalesReturn.Fk_TrDeliveryNoteDetailSRD
            hfSalesOrder.Value = SalesReturn.Fk_TrSalesOrderHeaderSRD
            txtSalesOrder.Text = SalesReturn.SalesOrderCodeSRD
            hfSalesQuotation.Value = SalesReturn.Fk_TrSalesQuotationHeaderSRD
            txtSalesQuotationCode.Text = SalesReturn.SalesQuotationCodeSRD
            hfItem.Value = SalesReturn.Fk_MsItemSRD
            txtItemParentName.Text = SalesReturn.ItemParentNameSRD
            txtItemParentCode.Text = SalesReturn.ItemParentCodeSRD
            txtPartNumber.Text = SalesReturn.PartNumberSRD
            txtQuantity.Text = SalesReturn.QuantitySRD
        End If

    End Sub

    Protected Sub btnAddDetail_Click(sender As Object, e As EventArgs) Handles btnAddDetail.Click
        Try
            Dim IsInsertAll As String = rbIsInsertAllItem.SelectedValue

            If IsInsertAll = "" Or IsInsertAll = "No" Then
                strErrorMessage = ""
                If String.IsNullOrEmpty(txtDeliveryNoteHeader.Text) Then
                    strErrorMessage += "Delivery Note Must Be Selected.<br />"
                End If
                If String.IsNullOrEmpty(txtSalesOrder.Text) Then
                    strErrorMessage += "Sales Order Must Be Selected.<br />"
                End If
                If String.IsNullOrEmpty(txtQuantity.Text) Then
                    strErrorMessage += "Quantity Must Be Filled In.<br />"
                End If
                If String.IsNullOrEmpty(txtWarehouse.Text) Then
                    strErrorMessage += "Warehouse Must Be Selected.<br />"
                End If
                If Not String.IsNullOrEmpty(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Dim detailColumn As DataTable
                detailColumn = ViewState("detailColumn")

                For i As Integer = 0 To detailColumn.Rows.Count - 1
                    If hfDeliveryNoteDetail.Value = detailColumn.Rows(i).Item("Fk_TrDeliveryNoteDetail").ToString Then
                        Throw New Exception("Item Already Selected.")
                    End If
                Next

                Dim detailRow As DataRow
                detailRow = detailColumn.NewRow()
                detailRow("Fk_TrDeliveryNoteHeader") = hfDeliveryNoteHeader.Value
                detailRow("Fk_TrDeliveryNoteDetail") = hfDeliveryNoteDetail.Value
                detailRow("DeliveryNoteCode") = txtDeliveryNoteHeader.Text
                detailRow("Description_DetailDN") = txtDescriptionDN.Text
                detailRow("Fk_TrSalesOrderHeader") = hfSalesOrder.Value
                detailRow("SalesOrderCode") = txtSalesOrder.Text
                detailRow("Fk_TrSalesQuotationHeader") = hfSalesQuotation.Value
                detailRow("SalesQuotationCode") = txtSalesQuotationCode.Text
                detailRow("Fk_MsItem") = hfItem.Value
                detailRow("ItemParentName") = txtItemParentName.Text
                detailRow("ItemParentCode") = txtItemParentCode.Text
                detailRow("PartNumber") = txtPartNumber.Text
                detailRow("Quantity") = txtQuantity.Text
                detailRow("Description_DetailSRD") = txtDescription_DetailSRD.Text
                detailRow("Fk_MsWarehouse") = hfWarehouse.Value
                detailRow("WarehouseName") = txtWarehouse.Text
                'detailRow("StockCondition") = rbStockCondition.SelectedValue
                detailColumn.Rows.Add(detailRow)

                hfDeliveryNoteHeader.Value = ""
                hfDeliveryNoteDetail.Value = ""
                txtDeliveryNoteHeader.Text = ""
                txtDescriptionDN.Text = ""
                hfSalesOrder.Value = ""
                txtSalesOrder.Text = ""
                hfSalesQuotation.Value = ""
                txtSalesQuotationCode.Text = ""
                hfItem.Value = ""
                txtItemParentName.Text = ""
                txtItemParentCode.Text = ""
                txtPartNumber.Text = ""
                txtQuantity.Text = ""
                txtDescription_DetailSRD.Text = ""
                hfWarehouse.Value = ""
                txtWarehouse.Text = ""
                'rbStockCondition.SelectedValue = "Good Stock"

                If String.IsNullOrEmpty(detailColumn.Rows(0).Item(0).ToString) Then
                    detailColumn.Rows.RemoveAt(0)
                End If

                ViewState("detailColumn") = detailColumn
                gvDN.DataSource = detailColumn
                gvDN.DataBind()

            Else
                Dim SalesReturn As New clsExpedisi
                Dim detailColumns As DataSet = New DataSet()
                SalesReturn.Fk_TrDeliveryNoteHeaderSRD = hfDeliveryNoteHeader.Value
                If SalesReturn.RetrieveDNDetailForGridSalesReturn(detailColumns, strErrorMessage) Then
                    For Each row As DataRow In detailColumns.Tables(0).Rows
                        Dim detailColumn As DataTable
                        detailColumn = ViewState("detailColumn")

                        For i As Integer = 0 To detailColumn.Rows.Count - 1
                            If hfDeliveryNoteDetail.Value = detailColumn.Rows(i).Item("Fk_TrDeliveryNoteDetail").ToString Then
                                Throw New Exception("Item Already Selected.")
                            End If
                        Next

                        Dim detailRow As DataRow
                        detailRow = detailColumn.NewRow()
                        detailRow("Fk_TrDeliveryNoteHeader") = row("Fk_TrDeliveryNoteHeader").ToString()
                        detailRow("Fk_TrDeliveryNoteDetail") = row("Fk_TrDeliveryNoteDetail").ToString()
                        detailRow("DeliveryNoteCode") = row("DeliveryNoteCode").ToString()
                        detailRow("Description_DetailDN") = row("Description_DetailDN").ToString()
                        detailRow("Fk_TrSalesOrderHeader") = row("Fk_TrSalesOrderHeader").ToString()
                        detailRow("SalesOrderCode") = row("SalesOrderCode").ToString()
                        detailRow("Fk_TrSalesQuotationHeader") = row("Fk_TrSalesQuotationHeader").ToString()
                        detailRow("SalesQuotationCode") = row("SalesQuotationCode").ToString()
                        detailRow("Fk_MsItem") = row("Fk_MsItem").ToString()
                        detailRow("ItemParentName") = row("ItemParentName").ToString()
                        detailRow("ItemParentCode") = row("ItemParentCode").ToString()
                        detailRow("PartNumber") = row("PartNumber").ToString()
                        detailRow("Quantity") = 0
                        detailRow("Description_DetailSRD") = row("Description_DetailSRD").ToString()
                        detailRow("Fk_MsWarehouse") = row("Fk_MsWarehouse").ToString()
                        detailRow("WarehouseName") = row("WarehouseName").ToString()
                        'detailRow("StockCondition") = row("StockCondition").ToString()
                        detailColumn.Rows.Add(detailRow)

                        hfDeliveryNoteHeader.Value = ""
                        hfDeliveryNoteDetail.Value = ""
                        txtDeliveryNoteHeader.Text = ""
                        txtDescriptionDN.Text = ""
                        hfSalesOrder.Value = ""
                        txtSalesOrder.Text = ""
                        hfSalesQuotation.Value = ""
                        txtSalesQuotationCode.Text = ""
                        hfItem.Value = ""
                        txtItemParentName.Text = ""
                        txtItemParentCode.Text = ""
                        txtPartNumber.Text = ""
                        txtQuantity.Text = ""
                        txtDescription_DetailSRD.Text = ""
                        hfWarehouse.Value = ""
                        txtWarehouse.Text = ""
                        'rbStockCondition.SelectedValue = "Good Stock"

                        If String.IsNullOrEmpty(detailColumn.Rows(0).Item(0).ToString) Then
                            detailColumn.Rows.RemoveAt(0)
                        End If

                        ViewState("detailColumn") = detailColumn
                        gvDN.DataSource = detailColumn
                        gvDN.DataBind()
                    Next
                End If
            End If

            rbIsInsertAllItem.SelectedValue = "No"
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvDN_RowEditing(ByVal sender As Object, ByVal e As GridViewEditEventArgs)
        Try
            gvDN.EditIndex = e.NewEditIndex
            Dim dtItem As New DataTable
            dtItem = ViewState("detailColumn")
            gvDN.DataSource = dtItem
            gvDN.DataBind()

            Dim hfWarehouseEdit As HiddenField = gvDN.Rows(gvDN.EditIndex).FindControl("hfWarehouseEdit")
            Dim txtWarehouseEdit As TextBox = gvDN.Rows(gvDN.EditIndex).FindControl("txtWarehouseEdit")

            Dim btnBrowseWarehouseEdit As Button = gvDN.Rows(gvDN.EditIndex).FindControl("btnBrowseWarehouseEdit")
            btnBrowseWarehouseEdit.Attributes.Add("onclick", "javascript:return OpenPopupWarehouse('" & hfWarehouseEdit.ClientID & "','" & txtWarehouseEdit.ClientID & "')")
            txtWarehouse.Attributes.Add("readonly", "readonly")
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvDN_RowUpdating(ByVal sender As Object, ByVal e As GridViewUpdateEventArgs)
        Try
            Dim dataColumnGrid As New DataTable
            dataColumnGrid = ViewState("detailColumn")
            Dim txtQuantityEdit As TextBox = gvDN.Rows(gvDN.EditIndex).FindControl("txtQuantityEdit")
            Dim txtDescription_DetailSRDEdit As TextBox = gvDN.Rows(gvDN.EditIndex).FindControl("txtDescription_DetailSRDEdit")
            Dim hfWarehouseEdit As HiddenField = gvDN.Rows(gvDN.EditIndex).FindControl("hfWarehouseEdit")
            Dim txtWarehouseEdit As TextBox = gvDN.Rows(gvDN.EditIndex).FindControl("txtWarehouseEdit")
            'Dim ddlStockConditionEdit As DropDownList = gvDN.Rows(gvDN.EditIndex).FindControl("ddlStockConditionEdit")

            dataColumnGrid.Rows(gvDN.EditIndex).Item("Quantity") = txtQuantityEdit.Text
            dataColumnGrid.Rows(gvDN.EditIndex).Item("Description_DetailSRD") = txtDescription_DetailSRDEdit.Text
            dataColumnGrid.Rows(gvDN.EditIndex).Item("Fk_MsWarehouse") = hfWarehouseEdit.Value
            dataColumnGrid.Rows(gvDN.EditIndex).Item("WarehouseName") = txtWarehouseEdit.Text
            'dataColumnGrid.Rows(gvDN.EditIndex).Item("StockCondition") = ddlStockConditionEdit.SelectedValue

            gvDN.EditIndex = -1
            gvDN.DataSource = dataColumnGrid
            gvDN.DataBind()
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvDN_RowCancelingEdit(ByVal sender As Object, ByVal e As GridViewCancelEditEventArgs)
        Try
            gvDN.EditIndex = -1
            Dim dataColumnGrid As New DataTable
            dataColumnGrid = ViewState("detailColumn")
            gvDN.DataSource = dataColumnGrid
            gvDN.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvDN_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvDN.RowDeleting
        Try
            Dim dtHeader As New DataTable
            dtHeader = ViewState("detailColumn")
            Dim DNC As String = dtHeader.Rows(e.RowIndex).Item("DeliveryNoteCode")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()
                ViewState("detailColumn") = dtHeader

                gvDN.DataSource = dtHeader
                gvDN.DataBind()
            Else
                ViewState("detailColumn") = dtHeader
                gvDN.DataSource = dtHeader
                gvDN.DataBind()
                gvDN.Rows(0).Cells(11).Visible = False
                gvDN.Rows(0).Cells(12).Visible = False
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvDN_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvDN.RowDataBound

    End Sub

    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            If String.IsNullOrEmpty(txtSalesReturnDate.Text) Then
                strErrorMessage += "Sales Return Date Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtReturnCode.Text) Then
                strErrorMessage += "Return Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCustomer.Text) Then
                strErrorMessage += "Customer Must Be Selected.<br />"
            End If

            'cek ke Gridview, apakah ada data atau tidak minimal 1 row data
            Dim dnHeader As Label = gvDN.Rows(0).Cells(1).FindControl("lblDeliveryNoteCode")
            Dim hfSalesOrder As HiddenField = gvDN.Rows(0).Cells(1).FindControl("hfSalesOrder")
            Dim hfWarehouse As HiddenField = gvDN.Rows(0).Cells(1).FindControl("hfWarehouse")

            If String.IsNullOrEmpty(dnHeader.Text) Then
                strErrorMessage += "Delivery Note Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(hfSalesOrder.Value) Then
                strErrorMessage += "Sales Order Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(hfWarehouse.Value) Then
                strErrorMessage += "Warehouse Must Be Selected.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cCounter As New ClsCounter
            Dim strCode As String
            cCounter.ModuleCounter = "Sales Return"
            cCounter.FkPlant = "0"
            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim CreateSalesReturn As New clsExpedisi
            CreateSalesReturn.SalesReturnCode = strCode
            CreateSalesReturn.SalesReturnDate = txtSalesReturnDate.Text
            CreateSalesReturn.ReturnCode = txtReturnCode.Text
            CreateSalesReturn.Fk_CustomerSRH = hfCustomer.Value
            CreateSalesReturn.DescriptionSRH = txtDescription.Text.Replace(Environment.NewLine, "[newline]")
            CreateSalesReturn.Fk_CreatorUserSRH = Session("UserPK")
            CreateSalesReturn.CreatorDateSRH = Date.Now
            CreateSalesReturn.Fk_EditorUserSRH = Session("UserPK")
            CreateSalesReturn.LastEditorDateSRH = Date.Now
            CreateSalesReturn.CreatorPositionSRH = Session("PKPosition")
            CreateSalesReturn.EditorPositionSRH = Session("PKPosition")
            CreateSalesReturn.dtDetailSalesReturn = ViewState("detailColumn")

            If CreateSalesReturn.CreateSalesReturn(strErrorMessage) Then
                Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim con2 As New SqlConnection(constr2)
                Dim cmd2 As New SqlCommand
                con2.Open()
                cmd2.CommandType = CommandType.Text
                cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Sales Return' "
                cmd2.Connection = con2
                cmd2.ExecuteNonQuery()
                con2.Close()

                Dim cAuditTrail As New clsExpedisi
                cAuditTrail.TypeSalesReturn = "Create New"
                cAuditTrail.Fk_CreatorUserSRH = Session("UserPK")
                cAuditTrail.CreatorDateSRH = Date.Now
                cAuditTrail.PageSalesReturn = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Add.aspx"
                cAuditTrail.Description_Audit_SRH = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & strCode
                If Not cAuditTrail.CreateActionTrailSalesReturn(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
            Else
                Throw New Exception(strErrorMessage)
            End If

            Response.Redirect("SalesReturn_View.aspx")

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Response.Redirect("SalesReturn_View.aspx")
    End Sub
End Class