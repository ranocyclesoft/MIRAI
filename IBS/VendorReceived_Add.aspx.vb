Imports ClsMaxfoss
Imports System.IO
Imports System.Data
Imports System.Data.SqlClient
Public Class VendorReceived_Add
    Inherits System.Web.UI.Page

    Dim strErrorMessage As String
    Sub CountTransaction()
        Try

            Dim fee As Decimal = 0
            Dim Other As Decimal = 0
            Dim subtotal As Decimal = 0
            Dim Discount As Decimal = 0
            Dim PPN As Decimal = 0
            Dim PPNValue As Decimal = 0

            If String.IsNullOrEmpty(txtPPN.Text) Then txtPPN.Text = "0"
            'If String.IsNullOrEmpty(txtStampDuty.Text) Then txtStampDuty.Text = "0"
            'If String.IsNullOrEmpty(txtDP.Text) Then txtDP.Text = "0"
            If String.IsNullOrEmpty(txtSubtotalHeader.Text) Then txtSubtotalHeader.Text = "0"


            Dim dtItem As New DataTable
            dtItem = ViewState("VendorReceived_Add.dtItem")

            subtotal = txtSubtotalHeader.Text
            'Discount = txtDiscount.Text
            PPN = txtPPN.Text
            'StampDuty = txtStampDuty.Text
            'DP = txtDP.Text

            PPNValue = (subtotal) * (PPN / 100)
            txtPPNValue.Text = FormatNumber(PPNValue, 2)
            'txtStampDuty.Text = FormatNumber(StampDuty, 2)
            'txtDP.Text = FormatNumber(DP, 2)

            txtGrandTotal.Text = FormatNumber((subtotal) + PPNValue, 2)

            txttotalreceive.Text = txtGrandTotal.Text

        Catch ex As Exception
            Throw
        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isAdd_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            'btnBrowseItemweight.Attributes.Add("onclick", "javascript:return OpenPopupItem('" & hfItemweight.ClientID & "','" & txtitemweightcode.ClientID & "','" & txtitemweightname.ClientID & "')")
                            'txtitemweightcode.Attributes.Add("readonly", "readonly")
                            'txtitemweightname.Attributes.Add("readonly", "readonly")

                            BtnBrowsePlantWeight.Attributes.Add("onclick", "javascript:return OpenPopupPlant('" & hfPlantWeight.ClientID & "','" & txtplantweight.ClientID & "')")
                            txtplantweight.Attributes.Add("readonly", "readonly")

                            BtnBrowsevrsupplier.Attributes.Add("onclick", "javascript:return OpenPopupSupplier('" & hfrvsupplier.ClientID & "','" & txtvrsupplier.ClientID & "')")
                            txtvrsupplier.Attributes.Add("readonly", "readonly")

                            BtnBrowseCurrencyVR.Attributes.Add("onclick", "javascript:return OpenPopupCurrency('" & hfCurrencyVR.ClientID & "','" & txtCurrencyVR.ClientID & "')")
                            txtCurrencyVR.Attributes.Add("readonly", "readonly")

                            'BtnBrowsegoodreceipt.Attributes.Add("onclick", "javascript:return OpenPopupGoodReceipt('" & hfgoodreceipt.ClientID & "','" & txtgoodreceipt.ClientID & "')")
                            'txtgoodreceipt.Attributes.Add("readonly", "readonly")
                            'txtqty.Attributes.Add("readonly", "readonly")
                            'txtprice.Attributes.Add("readonly", "readonly")
                            'txtvalue.Attributes.Add("readonly", "readonly")
                            'txtPPN.Attributes.Add("readonly", "readonly")
                            'txtPPNValue.Attributes.Add("readonly", "readonly")
                            btnBrowseGoodsR.Attributes.Add("onclick", "javascript:return OpenPopupGoodReceiptVR('" & hfgr.ClientID & "','" & txtgr.ClientID & "','" & hfpo.ClientID & "','" & txtpo.ClientID & "','" & txtamount.ClientID & "')")
                            'btnBrowseGoodsR.Attributes.Add("onclick", "javascript:return OpenPopupGoodReceiptVR('" & hfgr.ClientID & "','" & txtgr.ClientID & "','" & hfpo.ClientID & "','" & txtpo.ClientID & "')")
                            txtgr.Attributes.Add("readonly", "readonly")
                            txtpo.Attributes.Add("readonly", "readonly")
                            txtamount.Attributes.Add("readonly", "readonly")
                            'txtpricedetail.Attributes.Add("pointer-events", "none")
                            'txtgrinvoice.Attributes.Add("readonly", "readonly")

                            'detail GR'
                            Dim dtSource As DataTable = New DataTable()
                            dtSource.Columns.Add("InvoiceGRCode")
                            dtSource.Columns.Add("Fk_GoodReceipt")
                            dtSource.Columns.Add("GoodReceiveCode")
                            dtSource.Columns.Add("Fk_PurchaseOrder")
                            dtSource.Columns.Add("PurchaseOrderCode")
                            dtSource.Columns.Add("TotalAmount")

                            Dim dr As DataRow
                            dr = dtSource.NewRow()

                            dr("InvoiceGRCode") = ""
                            dr("Fk_GoodReceipt") = ""
                            dr("GoodReceiveCode") = ""
                            dr("Fk_PurchaseOrder") = ""
                            dr("PurchaseOrderCode") = ""
                            dr("TotalAmount") = ""

                            dtSource.Rows.Add(dr)

                            ViewState("dtVendorReceived") = dtSource

                            gvItem.DataSource = dtSource
                            gvItem.DataBind()
                            gvItem.Rows(0).Cells(5).Visible = False
                            gvItem.Rows(0).Cells(6).Visible = False
                            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                                dtSource.Rows.RemoveAt(0)
                            End If


                            'detail Invoice'
                            Dim dtSource1 As DataTable = New DataTable()
                            dtSource1.Columns.Add("InvoiceCode")
                            dtSource1.Columns.Add("InvoiceDate")
                            dtSource1.Columns.Add("FakturPajak")

                            Dim dr1 As DataRow
                            dr1 = dtSource1.NewRow()
                            dr1("InvoiceCode") = ""
                            dr1("InvoiceDate") = ""
                            dr1("FakturPajak") = ""

                            dtSource1.Rows.Add(dr1)

                            ViewState("dtInvoice") = dtSource1

                            gvInvoice.DataSource = dtSource1
                            gvInvoice.DataBind()
                            gvInvoice.Rows(0).Cells(4).Visible = False
                            gvInvoice.Rows(0).Cells(5).Visible = False
                            If String.IsNullOrEmpty(dtSource1.Rows(0).Item(0).ToString) Then
                                dtSource1.Rows.RemoveAt(0)
                            End If

                            'detail item'
                            ViewState("VendorReceived_Add.dtItem") = ""
                            Dim dtItem As New DataTable
                            dtItem.Columns.Add("Fk_GoodReceipt")
                            dtItem.Columns.Add("GoodReceiveCode")
                            dtItem.Columns.Add("Fk_PurchaseOrder")
                            dtItem.Columns.Add("PurchaseOrderCode")
                            dtItem.Columns.Add("Fk_PurchasePart")
                            dtItem.Columns.Add("PurchasePartName")
                            dtItem.Columns.Add("Qtygr")
                            dtItem.Columns.Add("FkUOM")
                            dtItem.Columns.Add("UoMCode")
                            dtItem.Columns.Add("Price")
                            dtItem.Columns.Add("Value")
                            dtItem.Columns.Add("SubTotal")

                            ViewState("VendorReceived_Add.dtItem") = dtItem
                            dtItem.Rows.Add()
                            GridView1.DataSource = dtItem
                            GridView1.DataBind()

                            Session("hfrvsupplier") = 0

                            txtPPN.Text = FormatNumber(10, 2)
                            txtPPNValue.Text = 0
                            txttotalreceive.Text = 0
                            'txtamount.Text = 0
                            txtcurrencyvalue.Text = 0
                            'txtpricedetail.Text = 0

                            'btnPrint.Enabled = False

                            Dim cAuditTrail As New clsFinCon
                            cAuditTrail.PICByVendorReceived = Session("UserPK")
                            cAuditTrail.PICDateVendorReceived = Date.Now
                            cAuditTrail.PageVendorReceived = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionVendorReceived = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailReceivedVendor(strErrorMessage) Then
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
    Protected Sub btnAddDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAddDetail.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtpo.Text) Then
                strErrorMessage += "Purchase Order Must Be Seleced.<br />"
            End If
            If String.IsNullOrEmpty(txtgr.Text) Then
                strErrorMessage += "Good Receipt Must Be Selected.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtVendorReceived")

            For i As Integer = 0 To dtHeader.Rows.Count - 1

                If dtHeader.Rows(i).Item("Fk_GoodReceipt").ToString = hfgr.Value Then
                    If dtHeader.Rows(i).Item("GoodReceiveCode").ToString = txtgr.Text Then
                        If dtHeader.Rows(i).Item("Fk_PurchaseOrder").ToString = hfpo.Value Then
                            If dtHeader.Rows(i).Item("PurchaseOrderCode").ToString = txtpo.Text Then
                                If dtHeader.Rows(i).Item("TotalAmount").ToString = txtamount.Text Then
                                    Throw New Exception(strErrorMessage)
                                End If
                            End If
                        End If
                    End If
                End If
            Next

            If txtgr.Text <> "" Then
                ItemList2.Visible = True

                Dim cGoodReceive As New clsPurchasing
                cGoodReceive.Pk_MsGoodsReceive = hfgr.Value

                ''''''''''''''Start Of Detail Zone''''''''''''''

                Dim dsDetail As New DataSet
                If cGoodReceive.RetrieveGRDetailDataSet(dsDetail, strErrorMessage) Then
                    Dim dtItem As New DataTable
                    dtItem = ViewState("VendorReceived_Add.dtItem")
                    If dtItem.Rows.Count = 1 Then
                        If String.IsNullOrEmpty(dtItem.Rows(0).Item("Fk_GoodReceipt").ToString) Then
                            dtItem.Rows.RemoveAt(0)
                        End If
                    End If
                    For i As Integer = 0 To dsDetail.Tables(0).Rows.Count - 1
                        dtItem.Rows.Add()
                        dtItem.Rows(dtItem.Rows.Count - 1).Item("Fk_GoodReceipt") = dsDetail.Tables(0).Rows(i).Item("Fk_GoodReceipt")
                        dtItem.Rows(dtItem.Rows.Count - 1).Item("GoodReceiveCode") = dsDetail.Tables(0).Rows(i).Item("GoodReceiveCode")
                        dtItem.Rows(dtItem.Rows.Count - 1).Item("Fk_PurchaseOrder") = dsDetail.Tables(0).Rows(i).Item("Fk_PurchaseOrder")
                        dtItem.Rows(dtItem.Rows.Count - 1).Item("PurchaseOrderCode") = dsDetail.Tables(0).Rows(i).Item("PurchaseOrderCode")

                        dtItem.Rows(dtItem.Rows.Count - 1).Item("Fk_PurchasePart") = dsDetail.Tables(0).Rows(i).Item("Fk_PurchasePart")

                        dtItem.Rows(dtItem.Rows.Count - 1).Item("PurchasePartName") = dsDetail.Tables(0).Rows(i).Item("PurchasePartName")

                        dtItem.Rows(dtItem.Rows.Count - 1).Item("Qtygr") = dsDetail.Tables(0).Rows(i).Item("Qtygr") 'Format(dsDetail.Tables(0).Rows(i).Item("NeededDate"), "dd MMM yyyy")
                        dtItem.Rows(dtItem.Rows.Count - 1).Item("FkUOM") = dsDetail.Tables(0).Rows(i).Item("FkUOM") 'Format(dsDetail.Tables(0).Rows(i).Item("NeededDate"), "dd MMM yyyy")
                        dtItem.Rows(dtItem.Rows.Count - 1).Item("UoMCode") = dsDetail.Tables(0).Rows(i).Item("UoMCode") 'Format(dsDetail.Tables(0).Rows(i).Item("NeededDate"), "dd MMM yyyy")
                        dtItem.Rows(dtItem.Rows.Count - 1).Item("Price") = dsDetail.Tables(0).Rows(i).Item("Price") 'Format(dsDetail.Tables(0).Rows(i).Item("NeededDate"), "dd MMM yyyy")
                        dtItem.Rows(dtItem.Rows.Count - 1).Item("Value") = dsDetail.Tables(0).Rows(i).Item("Value") 'Format(dsDetail.Tables(0).Rows(i).Item("NeededDate"), "dd MMM yyyy")
                        dtItem.Rows(dtItem.Rows.Count - 1).Item("SubTotal") = dsDetail.Tables(0).Rows(i).Item("SubTotal") 'Format(dsDetail.Tables(0).Rows(i).Item("NeededDate"), "dd MMM yyyy")

                    Next

                    Dim SubTotal As Decimal = 0
                    For i As Integer = 0 To dtItem.Rows.Count - 1
                        SubTotal = SubTotal + dtItem.Rows(i).Item("SubTotal")

                    Next
                    txtSubtotalHeader.Text = FormatNumber(SubTotal, 2)


                    CountTransaction()
                    'txtPPNValue.Text = CDec(txtSubtotalHeader.Text) * CDec(txtPPNValue.Text / 100)
                    'txtPPNValue.Text = FormatNumber(txtPPNValue.Text, 2)

                    'txtGrandTotal.Text = CDec(txtSubtotalHeader.Text) + CDec(txtPPNValue.Text) + CDec(txtStampDuty.Text) - CDec(txtDP.Text)
                    'txtGrandTotal.Text = FormatNumber(txtGrandTotal.Text, 2)

                    ViewState("VendorReceived_Add.dtItem") = dtItem
                    GridView1.DataSource = dtItem
                    GridView1.DataBind()
                Else
                    Throw New Exception(strErrorMessage)
                End If

                Dim dr As DataRow
                dr = dtHeader.NewRow()
                txtinvoicecode.Text = Session("InvoiceCode")
                dr("InvoiceGRCode") = txtinvoicecode.Text
                dr("Fk_GoodReceipt") = hfgr.Value
                dr("GoodReceiveCode") = txtgr.Text
                dr("Fk_PurchaseOrder") = hfpo.Value
                dr("PurchaseOrderCode") = txtpo.Text
                dr("TotalAmount") = txtamount.Text

                dtHeader.Rows.Add(dr)

                hfgr.Value = ""
                txtgr.Text = ""
                hfpo.Value = ""
                txtpo.Text = ""
                txtamount.Text = 0

                If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
                    dtHeader.Rows.RemoveAt(0)
                End If
            End If

            ViewState("dtVendorReceived") = dtHeader
            gvItem.DataSource = dtHeader
            gvItem.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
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
            dtHeader = ViewState("dtVendorReceived")
            Dim FkPurchasePart As String = dtHeader.Rows(e.RowIndex).Item("Fk_PurchaseOrder")
            Dim FkGoodReceipt As String = dtHeader.Rows(e.RowIndex).Item("Fk_GoodReceipt")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("dtVendorReceived") = dtHeader

                gvItem.DataSource = dtHeader
                gvItem.DataBind()
                'gvItem.Rows(0).Cells(5).Visible = False
                'gvItem.Rows(0).Cells(6).Visible = False
            Else
                ViewState("dtVendorReceived") = dtHeader
                gvItem.DataSource = dtHeader
                gvItem.DataBind()
            End If

            ''''''''''''''Start Of Detail Zone''''''''''''''
            Dim dtItem2 As New DataTable
                dtItem2 = ViewState("VendorReceived_Add.dtItem")
                For i As Integer = dtItem2.Rows.Count - 1 To 0 Step -1
                    If dtItem2.Rows(i).Item("Fk_GoodReceipt") = FkGoodReceipt And dtItem2.Rows(i).Item("Fk_PurchaseOrder") = FkPurchasePart Then
                        dtItem2.Rows.RemoveAt(i)
                    End If
                Next

            ViewState("VendorReceived_Add.dtItem") = dtItem2
            GridView1.DataSource = dtItem2
            GridView1.DataBind()
            ItemList.Visible = False
            ItemList2.Visible = False
            CountTransaction()

            Dim SubTotal As Decimal = 0
                For i As Integer = 0 To dtItem2.Rows.Count - 1
                    SubTotal = SubTotal + dtItem2.Rows(i).Item("SubTotal")

                Next
                txtSubtotalHeader.Text = FormatNumber(SubTotal, 2)

                Dim PPN As Decimal = 0
                Dim PPNValue As Decimal = 0

                If String.IsNullOrEmpty(txtPPN.Text) Then txtPPN.Text = "0"

            PPN = txtPPN.Text
            PPNValue = (SubTotal) * (PPN / 100)
            txtPPNValue.Text = FormatNumber(PPNValue, 2)

            'PPHValue = ServiceFee * (PPH / 100)
            'txtPPHValue.Text = FormatNumber(PPHValue, 0)

            txtGrandTotal.Text = FormatNumber((SubTotal) + PPNValue, 2)

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvItem.RowEditing
        Try
            gvItem.EditIndex = e.NewEditIndex
            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtVendorReceived")
            gvItem.DataSource = dtHeader
            gvItem.DataBind()
            Dim RefNo1 As HiddenField = gvItem.Rows(gvItem.EditIndex).FindControl("hfgr")
            Dim RefNo2 As HiddenField = gvItem.Rows(gvItem.EditIndex).FindControl("hfpo")
            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("Fk_GoodReceipt") = RefNo1.Value And dtHeader.Rows(i).Item("Fk_PurchaseOrder") = RefNo2.Value) Then
                        hfgr.Value = dtHeader.Rows(i).Item("Fk_GoodReceipt")
                        txtgr.Text = dtHeader.Rows(i).Item("GoodReceiveCode")
                        hfpo.Value = dtHeader.Rows(i).Item("Fk_PurchaseOrder")
                        txtpo.Text = dtHeader.Rows(i).Item("PurchaseOrderCode")
                        txtamount.Text = dtHeader.Rows(i).Item("TotalAmount")
                        dtHeader.Rows.Remove(dtHeader.Rows(i))
                        Exit For
                    End If
                Next
            End If
            gvItem.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtHeader.NewRow()

                dr("Fk_PurchaseOrder") = ""
                dr("PurchaseOrderCode") = ""

                dr("Fk_GoodReceipt") = ""
                dr("GoodReceiveCode") = ""
                dr("TotalAmount") = ""

                dtHeader.Rows.Add(dr)

                ViewState("dtVendorReceived") = dtHeader

                gvItem.DataSource = dtHeader
                gvItem.DataBind()
                gvItem.Rows(0).Cells(4).Visible = False
                gvItem.Rows(0).Cells(5).Visible = False
            Else
                ViewState("dtVendorReceived") = dtHeader
                gvItem.DataSource = dtHeader
                gvItem.DataBind()
                gvItem.Rows(0).Cells(4).Visible = False
                gvItem.Rows(0).Cells(5).Visible = False
            End If

        Catch ex As Exception
            gvItem.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("VendorReceived_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            Dim cCounter As New ClsCounter
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtvrdate.Text) Then
                strErrorMessage += "Vendor Received Date Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtcurrencyvalue.Text) Then
                strErrorMessage += "Currency Value Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtplantweight.Text) Then
                strErrorMessage += "Plant Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtvrsupplier.Text) Then
                strErrorMessage += "Supplier Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtduedate.Text) Then
                strErrorMessage += "Due Date Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txttotalreceive.Text) Then
                strErrorMessage += "Total Received Must Be Filled.<br />"
            End If
            'If String.IsNullOrEmpty(txtitemweightcode.Text) Then
            '    strErrorMessage += "Item Must Be Selected.<br />"
            'End If

            Dim cVR As New clsFinCon
            Dim dtDetail As New DataTable
            dtDetail = ViewState("dtVendorReceived")

            For i As Integer = 0 To dtDetail.Rows.Count - 1
                Dim Transaction As String = String.Empty
                '    Dim Payment As String = String.Empty


                'If Not DBNull.Value.Equals(dtDetail.Rows(i).Item("TimeWeight").ToString) Then
                '    Transaction = dtDetail.Rows(i).Item("TimeWeight").ToString
                'End If
                '    'If Not DBNull.Value.Equals(dtDetail.Rows(i).Item("PaymentType_StaffClaim").ToString) Then
                '    '    Transaction = dtDetail.Rows(i).Item("PaymentType_StaffClaim").ToString
                '    'End If
                If String.IsNullOrEmpty(dtDetail.Rows(0).Item(0)) Then
                    strErrorMessage += "Detail Must Be Add In. <br/>"
                End If

            Next

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim strCode As String
            cCounter.ModuleCounter = "Invoice Vendor Received"
            cCounter.FkPlant = "0"

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim CVendorReceived As New clsFinCon
            CVendorReceived.VendorReceivedCode = strCode
            CVendorReceived.VendorReceivedDate = CDate(txtvrdate.Text)
            CVendorReceived.TypeReceipt = rbtype.SelectedValue
            CVendorReceived.FkPlantVendorReceived = hfPlantWeight.Value
            CVendorReceived.FkCurrencyVendorReceived = hfCurrencyVR.Value
            CVendorReceived.ValueCurrencyVR = txtcurrencyvalue.Text
            CVendorReceived.FkSupplierVendorReceived = hfrvsupplier.Value
            CVendorReceived.DueDate = CDate(txtduedate.Text)
            CVendorReceived.PPNVR = txtPPN.Text
            CVendorReceived.PPNValueVR = txtPPNValue.Text
            CVendorReceived.TotalAmount = txttotalreceive.Text
            CVendorReceived.DescriptionInvoiceVendor = txtDescription.Text
            CVendorReceived.ChkPO = chkPO.Checked
            CVendorReceived.ChkInvoice = chkInvoice.Checked
            CVendorReceived.ChkSjOrFp = chkSJ.Checked
            CVendorReceived.ChkFP = chkFP.Checked
            CVendorReceived.ChkGR = chkGR.Checked
            CVendorReceived.SubTotalVR = txtSubtotalHeader.Text
            CVendorReceived.GrandTotalVR = txtGrandTotal.Text

            CVendorReceived.PICByVendorReceived = Session("UserPK")
            CVendorReceived.PICDateVendorReceived = Date.Now
            CVendorReceived.PICPositionVendorReceived = Session("PkPosition")
            CVendorReceived.dtVR = ViewState("dtVendorReceived")
            CVendorReceived.dtInvoiceVR = ViewState("dtInvoice")

            If CVendorReceived.CreateVendorReceived(strErrorMessage) Then

                Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim con2 As New SqlConnection(constr2)
                Dim cmd2 As New SqlCommand
                con2.Open()
                cmd2.CommandType = CommandType.Text
                cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Invoice Vendor Received' and Fk_Plant = 0 "
                cmd2.Connection = con2
                cmd2.ExecuteNonQuery()

                con2.Close()

                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeVendorReceived = "Create New"
                cAuditTrail.PICByVendorReceived = Session("UserPK")
                cAuditTrail.PICDateVendorReceived = Date.Now
                cAuditTrail.PageVendorReceived = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionVendorReceived = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtvrcode.Text
                If Not cAuditTrail.CreateActionTrailReceivedVendor(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                'End If
                Response.Redirect("VendorReceived_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    'Protected Sub txttotalreceive_TextChanged(sender As Object, e As EventArgs) Handles txttotalreceive.TextChanged, txtcurrencyvalue.TextChanged, txtqty.TextChanged
    '    getNumber()

    '    txttotalreceive.Text = FormatNumber(txttotalreceive.Text, 2)

    '    txtPPNValue.Text = FormatNumber(txtPPNValue.Text, 2)
    'End Sub

    'Protected Sub txtamount_TextChanged(sender As Object, e As EventArgs) Handles txtamount.TextChanged
    '    txtamount.Text = FormatNumber(txtamount.Text, 2)
    'End Sub

    Protected Sub txtPPN_TextChanged(sender As Object, e As EventArgs) Handles txtPPN.TextChanged
        'getNumber()

        txtPPN.Text = FormatNumber(txtPPN.Text, 2)
    End Sub

    Protected Sub btnAddInvoice_Click(sender As Object, e As EventArgs) Handles btnAddInvoice.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtinvoicecode.Text) Then
                strErrorMessage += "Invoice Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtinvoicename.Text) Then
                strErrorMessage += "Invoice Date Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtfaktur.Text) Then
                strErrorMessage += "Faktur Pajak Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            'Session("FkGr") = hfgr.Value

            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtInvoice")

            'For i As Integer = 0 To dtHeader.Rows.Count - 1
            '    If hfpo.Value = dtHeader.Rows(i).Item("Fk_PurchaseOrder").ToString Then
            '        Throw New Exception("Purchase Order Already Selected.")
            '    End If

            '    If hfgr.Value = dtHeader.Rows(i).Item("Fk_GoodReceipt").ToString Then
            '        Throw New Exception("Good Receipt Already Selected.")
            '    End If
            'Next

            'For i As Integer = 0 To dtHeader.Rows.Count - 1
            '    If dtHeader.Rows(i).Item("InvoiceCode").ToString = txtinvoicecode.Text Then
            '        If dtHeader.Rows(i).Item("InvoiceDate").ToString = txtinvoicename.Text Then
            '            If dtHeader.Rows(i).Item("FakturPajak").ToString = txtfaktur.Text Then
            '                Throw New Exception(strErrorMessage)
            '            End If
            '        End If
            '    End If
            'Next

            Dim dr As DataRow
            dr = dtHeader.NewRow()
            dr("InvoiceCode") = txtinvoicecode.Text
            Session("InvoiceCode") = txtinvoicecode.Text
            dr("InvoiceDate") = txtinvoicename.Text
            dr("FakturPajak") = txtfaktur.Text

            dtHeader.Rows.Add(dr)

            txtinvoicecode.Text = ""
            txtinvoicename.Text = ""
            txtfaktur.Text = ""

            If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
                dtHeader.Rows.RemoveAt(0)
            End If

            ViewState("dtInvoice") = dtHeader
            gvInvoice.DataSource = dtHeader
            gvInvoice.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub


    Protected Sub gvInvoice_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvInvoice.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    Protected Sub gvInvoice_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvInvoice.RowDeleting
        Try
            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtInvoice")
            Dim InvoiceCode As String = dtHeader.Rows(e.RowIndex).Item("InvoiceCode")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("dtInvoice") = dtHeader

                gvInvoice.DataSource = dtHeader
                gvInvoice.DataBind()
                gvInvoice.Rows(0).Cells(4).Visible = False
                gvInvoice.Rows(0).Cells(5).Visible = False
            Else
                ViewState("dtInvoice") = dtHeader
                gvInvoice.DataSource = dtHeader
                gvInvoice.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvInvoice_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvInvoice.RowEditing
        Try
            gvInvoice.EditIndex = e.NewEditIndex
            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtInvoice")
            gvInvoice.DataSource = dtHeader
            gvInvoice.DataBind()
            Dim RefNo1 As Label = gvInvoice.Rows(gvInvoice.EditIndex).FindControl("lblinvoicecode")
            'Dim RefNo2 As Label = gvItem.Rows(gvItem.EditIndex).FindControl("lblPurchasePartName")
            'Dim RefNo3 As Label = gvItem.Rows(gvItem.EditIndex).FindControl("lblQuantity")
            'Dim RefNo4 As Label = gvItem.Rows(gvItem.EditIndex).FindControl("lblNeededDate")
            'Dim RefNo5 As Label = gvItem.Rows(gvItem.EditIndex).FindControl("lblDescriptionDetail")
            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("InvoiceCode") = RefNo1.Text) Then
                        txtinvoicecode.Text = dtHeader.Rows(i).Item("InvoiceCode")
                        Session("InvoiceCode") = txtinvoicecode.Text
                        txtinvoicename.Text = dtHeader.Rows(i).Item("InvoiceDate")
                        txtfaktur.Text = dtHeader.Rows(i).Item("FakturPajak")
                        dtHeader.Rows.Remove(dtHeader.Rows(i))
                        Exit For
                    End If
                Next
            End If
            gvInvoice.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtHeader.NewRow()
                dr("InvoiceCode") = ""
                dr("InvoiceDate") = ""
                dr("FakturPajak") = ""

                dtHeader.Rows.Add(dr)

                ViewState("dtInvoice") = dtHeader

                gvInvoice.DataSource = dtHeader
                gvInvoice.DataBind()
                gvInvoice.Rows(0).Cells(4).Visible = False
                gvInvoice.Rows(0).Cells(5).Visible = False
            Else
                ViewState("dtInvoice") = dtHeader
                gvInvoice.DataSource = dtHeader
                gvInvoice.DataBind()
                gvInvoice.Rows(0).Cells(4).Visible = False
                gvInvoice.Rows(0).Cells(5).Visible = False
            End If

        Catch ex As Exception
            gvInvoice.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub

    Protected Sub txtcurrencyvalue_TextChanged(sender As Object, e As EventArgs) Handles txtcurrencyvalue.TextChanged, txtcurrencyvalue.TextChanged
        ' getNumber()

        txtcurrencyvalue.Text = FormatNumber(txtcurrencyvalue.Text, 2)
    End Sub

    Protected Sub txtvrsupplier_TextChanged(sender As Object, e As EventArgs) Handles txtvrsupplier.TextChanged
        Session("hfrvsupplier") = hfrvsupplier.Value

        Dim cSupplierVR As New clsPurchasing
        Dim cGoodReceiveVR As New clsPurchasing

        cGoodReceiveVR.FKSupplierGR = hfrvsupplier.Value

        If cSupplierVR.RetrieveSuppliers(strErrorMessage) Then
            cSupplierVR.PaymentTerm = txtTermType.Text
            If txtTermType.Text = "1" Then
                txtduedate.Text = Date.Now.ToString("dd-MMM-yyyy")
            Else
                cGoodReceiveVR.RetrieveGoodsReceiveVRbypk(strErrorMessage)
                txtduedate.Text = cGoodReceiveVR.GoodsReceiveDate.ToString("dd-MMM-yyyy")
            End If
        End If
    End Sub

    'Protected Sub chkcomplete_CheckedChanged(sender As Object, e As EventArgs) Handles chkcomplete.CheckedChanged
    '    If chkcomplete.Checked = False Then
    '        btnPrint.Enabled = False
    '    Else
    '        btnPrint.Enabled = True
    '    End If
    'End Sub

    'Protected Sub txtPPNValue_TextChanged(sender As Object, e As EventArgs) Handles txtPPNValue.TextChanged
    '    txtPPNValue.Text = FormatNumber(txtPPNValue.Text, 2)
    'End Sub

    Protected Sub txtamount_TextChanged(sender As Object, e As EventArgs) Handles txtamount.TextChanged
        txtamount.Text = FormatNumber(txtamount.Text, 2)
    End Sub

End Class