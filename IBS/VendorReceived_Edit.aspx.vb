Imports ClsMaxfoss
Imports System.IO
Imports System.Data
Imports System.Data.SqlClient
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports CrystalDecisions.ReportSource
Public Class VendorReceived_Edit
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

            txttotalreceive.Text = FormatNumber(txtGrandTotal.Text, 2)
        Catch ex As Exception
            Throw
        End Try
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isEdit_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("VendorReceivedEdit.Pk").ToString) Then
                                Response.Redirect("VendorReceived_View.aspx")
                            End If
                            Dim PkId As String = Session("VendorReceivedEdit.Pk")
                            'btnBrowseItemweight.Attributes.Add("onclick", "javascript:return OpenPopupItem('" & hfItemweight.ClientID & "','" & txtitemweightcode.ClientID & "','" & txtitemweightname.ClientID & "')")
                            'txtitemweightcode.Attributes.Add("readonly", "readonly")
                            'txtitemweightname.Attributes.Add("readonly", "readonly")

                            BtnBrowsePlantWeight.Attributes.Add("onclick", "javascript:return OpenPopupPlant('" & hfPlantWeight.ClientID & "','" & txtplantweight.ClientID & "')")
                            txtplantweight.Attributes.Add("readonly", "readonly")

                            BtnBrowsevrsupplier.Attributes.Add("onclick", "javascript:return OpenPopupSupplier('" & hfrvsupplier.ClientID & "','" & txtvrsupplier.ClientID & "')")
                            txtvrsupplier.Attributes.Add("readonly", "readonly")

                            'btnbrowsepo.Attributes.Add("onclick", "javascript:return OpenPopupPurchaseOrderVR('" & hfpo.ClientID & "','" & txtpo.ClientID & "')")
                            'txtpo.Attributes.Add("readonly", "readonly")

                            'BtnBrowsegoodreceipt.Attributes.Add("onclick", "javascript:return OpenPopupGoodReceipt('" & hfgoodreceipt.ClientID & "','" & txtgoodreceipt.ClientID & "','" & txtqty.ClientID & "','" & txtprice.ClientID & "','" & txtvalue.ClientID & "','" & txtPPN.ClientID & "','" & txtPPNValue.ClientID & "')")
                            'txtgoodreceipt.Attributes.Add("readonly", "readonly")
                            'txtqty.Attributes.Add("readonly", "readonly")
                            'txtprice.Attributes.Add("readonly", "readonly")
                            'txtvalue.Attributes.Add("readonly", "readonly")
                            'txtPPN.Attributes.Add("readonly", "readonly")
                            'txtPPNValue.Attributes.Add("readonly", "readonly")

                            btnBrowseGoodsR.Attributes.Add("onclick", "javascript:return OpenPopupGoodReceiptVR('" & hfgr.ClientID & "','" & txtgr.ClientID & "','" & hfpo.ClientID & "','" & txtpo.ClientID & "','" & txtamount.ClientID & "')")
                            txtgr.Attributes.Add("readonly", "readonly")
                            txtpo.Attributes.Add("readonly", "readonly")
                            txtamount.Attributes.Add("readonly", "readonly")

                            Dim ccvendorreceived As New clsFinCon
                            ccvendorreceived.Pk_TrVendorReceived = PkId
                            If ccvendorreceived.RetrieveVendorReceiveds(dsData, strErrorMessage) Then
                                txtvrcode.Text = ccvendorreceived.VendorReceivedCode
                                txtvrdate.Text = ccvendorreceived.VendorReceivedDate.ToString("dd-MMM-yyyy")
                                hfPlantWeight.Value = ccvendorreceived.FkPlantVendorReceived
                                txtplantweight.Text = ccvendorreceived.PlantVendorReceived
                                hfCurrencyVR.Value = ccvendorreceived.FkCurrencyVendorReceived
                                txtCurrencyVR.Text = ccvendorreceived.CurrencyVendorReceived
                                txtcurrencyvalue.Text = FormatNumber(ccvendorreceived.ValueCurrencyVR, 2)
                                rbtype.SelectedValue = ccvendorreceived.TypeReceipt
                                hfrvsupplier.Value = ccvendorreceived.FkSupplierVendorReceived
                                txtvrsupplier.Text = ccvendorreceived.SupplierVendorReceived
                                txtduedate.Text = ccvendorreceived.DueDate.ToString("dd-MMM-yyyy")
                                txtPPN.Text = ccvendorreceived.PPNVR
                                txtPPNValue.Text = FormatNumber(ccvendorreceived.PPNValueVR, 2)
                                txtSubtotalHeader.Text = FormatNumber(ccvendorreceived.SubTotalVR, 2)
                                txtGrandTotal.Text = FormatNumber(ccvendorreceived.GrandTotalVR, 2)
                                txttotalreceive.Text = FormatNumber(ccvendorreceived.TotalAmount, 2)
                                txtDescription.Text = ccvendorreceived.DescriptionInvoiceVendor
                                chkPO.Checked = ccvendorreceived.ChkPO
                                chkInvoice.Checked = ccvendorreceived.ChkInvoice
                                chkSJ.Checked = ccvendorreceived.ChkSjOrFp
                                chkFP.Checked = ccvendorreceived.ChkFP
                                chkGR.Checked = ccvendorreceived.ChkGR
                            End If

                            Dim dsDataDetail As New DataSet
                            If ccvendorreceived.RetrieveDetilVendorReceived(dsDataDetail, strErrorMessage) Then
                                ViewState("VendorReceived_Edit.dtDetail") = ""
                                Dim dtItem As DataTable = dsDataDetail.Tables(0)
                                ViewState("VendorReceived_Edit.dtDetail") = dtItem
                                If dtItem.Rows.Count = 0 Then
                                    dtItem.Rows.Add()
                                    gvItem.DataSource = dtItem
                                    gvItem.DataBind()
                                    'gvItem.Rows(0).Cells(5).Visible = False
                                    'gvItem.Rows(0).Cells(6).Visible = False
                                Else
                                    gvItem.DataSource = dtItem
                                    gvItem.DataBind()

                                End If

                                Dim dsDataDetail1 As New DataSet
                                If ccvendorreceived.RetrieveDetilVendorReceivedInvoice(dsDataDetail1, strErrorMessage) Then
                                    ViewState("VendorReceived_Edit.dtInvoice") = ""
                                    Dim dtItem1 As DataTable = dsDataDetail1.Tables(0)
                                    ViewState("VendorReceived_Edit.dtInvoice") = dtItem1
                                    If dtItem1.Rows.Count = 0 Then
                                        dtItem1.Rows.Add()
                                        gvInvoice.DataSource = dtItem1
                                        gvInvoice.DataBind()
                                        'gvInvoice.Rows(0).Cells(4).Visible = False
                                        'gvInvoice.Rows(0).Cells(5).Visible = False
                                    Else
                                        gvInvoice.DataSource = dtItem1
                                        gvInvoice.DataBind()

                                    End If

                                    Dim dsDataItem As New DataTable
                                    If ccvendorreceived.RetrieveVendorReceivedItem(dsDataItem, strErrorMessage) Then

                                        ViewState("VendorReceived_Add.dtItem") = dsDataItem
                                        If dsDataItem.Rows.Count = 0 Then
                                            dsDataItem.Rows.Add()
                                            GridView1.DataSource = dsDataItem
                                            GridView1.DataBind()

                                        Else
                                            GridView1.DataSource = dsDataItem
                                            GridView1.DataBind()
                                        End If
                                    End If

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
            dtHeader = ViewState("VendorReceived_Edit.dtDetail")

            For i As Integer = 0 To dtHeader.Rows.Count - 1

                If dtHeader.Rows(i).Item("Fk_GoodReceipt").ToString = hfgr.Value Then
                    If dtHeader.Rows(i).Item("GoodReceiveCode").ToString = txtgr.Text Then
                        If dtHeader.Rows(i).Item("Fk_PurchaseOrder").ToString = hfpo.Value Then
                            If dtHeader.Rows(i).Item("PurchaseOrderCode").ToString = txtpo.Text Then
                                If dtHeader.Rows(i).Item("TotalAmountDetail").ToString = txtamount.Text Then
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
                dr("TotalAmountDetail") = txtamount.Text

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

            ViewState("VendorReceived_Edit.dtDetail") = dtHeader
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
            dtHeader = ViewState("VendorReceived_Edit.dtDetail")
            Dim fkPO As String = dtHeader.Rows(e.RowIndex).Item("Fk_PurchaseOrder")
            Dim fkGR As String = dtHeader.Rows(e.RowIndex).Item("Fk_GoodReceipt")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("VendorReceived_Edit.dtDetail") = dtHeader

                gvItem.DataSource = dtHeader
                gvItem.DataBind()
                'gvItem.Rows(0).Cells(4).Visible = False
                'gvItem.Rows(0).Cells(5).Visible = False
            Else
                ViewState("VendorReceived_Edit.dtDetail") = dtHeader
                gvItem.DataSource = dtHeader
                gvItem.DataBind()
            End If

            ''''''''''''''Start Of Detail Zone''''''''''''''
            Dim dtItem2 As New DataTable
            dtItem2 = ViewState("VendorReceived_Add.dtItem")
            For i As Integer = dtItem2.Rows.Count - 1 To 0 Step -1
                If dtItem2.Rows(i).Item("Fk_GoodReceipt") = fkGR And dtItem2.Rows(i).Item("Fk_PurchaseOrder") = fkPO Then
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
            dtHeader = ViewState("VendorReceived_Edit.dtDetail")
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
                        txtamount.Text = dtHeader.Rows(i).Item("TotalAmountDetail")
                        dtHeader.Rows.Remove(dtHeader.Rows(i))
                        Exit For
                    End If
                Next
            End If
            gvItem.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtHeader.NewRow()

                dr("Fk_GoodReceipt") = ""
                dr("GoodReceiveCode") = ""

                dr("Fk_PurchaseOrder") = ""
                dr("PurchaseOrderCode") = ""

                dr("TotalAmountDetail") = ""

                dtHeader.Rows.Add(dr)

                ViewState("VendorReceived_Edit.dtDetail") = dtHeader

                gvItem.DataSource = dtHeader
                gvItem.DataBind()

                gvItem.Rows(0).Cells(4).Visible = False
                gvItem.Rows(0).Cells(5).Visible = False
            Else
                ViewState("VendorReceived_Edit.dtDetail") = dtHeader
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

            Dim dtHeader As New DataTable
            dtHeader = ViewState("VendorReceived_Edit.dtInvoice")

            'For i As Integer = 0 To dtHeader.Rows.Count - 1
            '    If hfpo.Value = dtHeader.Rows(i).Item("Fk_PurchaseOrder").ToString Then
            '        Throw New Exception("Purchase Order Already Selected.")
            '    End If

            '    If hfgr.Value = dtHeader.Rows(i).Item("Fk_GoodReceipt").ToString Then
            '        Throw New Exception("Good Receipt Already Selected.")
            '    End If
            'Next

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If dtHeader.Rows(i).Item("InvoiceCode").ToString = txtinvoicecode.Text Then
                    If dtHeader.Rows(i).Item("InvoiceDate").ToString = txtinvoicename.Text Then
                        If dtHeader.Rows(i).Item("FakturPajak").ToString = txtfaktur.Text Then
                            Throw New Exception(strErrorMessage)
                        End If
                    End If
                End If
            Next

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

            ViewState("VendorReceived_Edit.dtInvoice") = dtHeader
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
            dtHeader = ViewState("VendorReceived_Edit.dtInvoice")
            Dim InvoiceCode As String = dtHeader.Rows(e.RowIndex).Item("InvoiceCode")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("VendorReceived_Edit.dtInvoice") = dtHeader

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
            dtHeader = ViewState("VendorReceived_Edit.dtInvoice")
            gvInvoice.DataSource = dtHeader
            gvInvoice.DataBind()
            Dim RefNo1 As Label = gvItem.Rows(gvInvoice.EditIndex).FindControl("lblinvoicecode")

            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("InvoiceCode") = RefNo1.Text) Then
                        txtinvoicecode.Text = dtHeader.Rows(i).Item("InvoiceCode")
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

                ViewState("VendorReceived_Edit.dtInvoice") = dtHeader

                gvInvoice.DataSource = dtHeader
                gvInvoice.DataBind()
                gvInvoice.Rows(0).Cells(4).Visible = False
                gvInvoice.Rows(0).Cells(5).Visible = False
            Else
                ViewState("VendorReceived_Edit.dtInvoice") = dtHeader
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
    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("VendorReceived_View.aspx")
    End Sub

    Protected Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtvrdate.Text) Then
                strErrorMessage += "Vendor Received Date Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtplantweight.Text) Then
                strErrorMessage += "Plant Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtcurrencyvalue.Text) Then
                strErrorMessage += "Currency Value Must Be Filled In.<br />"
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
            dtDetail = ViewState("VendorReceived_Edit.dtDetail")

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

            Dim cVR1 As New clsFinCon
            Dim dtInvoice As New DataTable
            dtInvoice = ViewState("VendorReceived_Edit.dtInvoice")

            For i As Integer = 0 To dtInvoice.Rows.Count - 1
                Dim Transaction As String = String.Empty
                '    Dim Payment As String = String.Empty


                'If Not DBNull.Value.Equals(dtDetail.Rows(i).Item("TimeWeight").ToString) Then
                '    Transaction = dtDetail.Rows(i).Item("TimeWeight").ToString
                'End If
                '    'If Not DBNull.Value.Equals(dtDetail.Rows(i).Item("PaymentType_StaffClaim").ToString) Then
                '    '    Transaction = dtDetail.Rows(i).Item("PaymentType_StaffClaim").ToString
                '    'End If
                'If String.IsNullOrEmpty(dtInvoice.Rows(0).Item(0)) Then
                '    strErrorMessage += "Invoice Must Be Add In. <br/>"
                'End If

            Next

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim CVendorReceived As New clsFinCon
            CVendorReceived.Pk_TrVendorReceived = Session("VendorReceivedEdit.Pk")
            CVendorReceived.VendorReceivedCode = txtvrcode.Text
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
            CVendorReceived.dtVR = ViewState("VendorReceived_Edit.dtDetail")
            CVendorReceived.dtInvoiceVR = ViewState("VendorReceived_Edit.dtInvoice")

            If CVendorReceived.EditVendorReceived(strErrorMessage) Then

                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeVendorReceived = "Edit"
                cAuditTrail.PICByVendorReceived = Session("UserPK")
                cAuditTrail.PICDateVendorReceived = Date.Now
                cAuditTrail.PageVendorReceived = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionVendorReceived = "Editing Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtvrcode.Text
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
    Protected Sub txtPPNValue_TextChanged(sender As Object, e As EventArgs) Handles txtPPNValue.TextChanged
        txtPPNValue.Text = FormatNumber(txtPPNValue.Text, 2)
    End Sub

    Protected Sub txttotalreceive_TextChanged(sender As Object, e As EventArgs) Handles txttotalreceive.TextChanged
        txttotalreceive.Text = FormatNumber(txttotalreceive.Text, 2)
    End Sub

    Protected Sub txtamount_TextChanged(sender As Object, e As EventArgs) Handles txtamount.TextChanged
        txtamount.Text = FormatNumber(txtamount.Text, 2)
    End Sub
End Class