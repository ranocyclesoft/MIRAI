
Imports ClsMaxfoss
Imports System.Data
Imports System.IO


Public Class SalesInvoice_Edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Sub CountTransaction()
        Try

            Dim fee As Decimal = 0
            Dim Other As Decimal = 0
            Dim subtotal As Decimal = 0
            Dim Discount As Decimal = 0
            Dim PPN As Decimal = 0
            Dim PPH As Decimal = 0
            Dim DiscountValue As Decimal = 0
            Dim PPNValue As Decimal = 0
            Dim PPHValue As Decimal = 0
            Dim ServiceFee As Decimal = 0
            Dim StampDuty As Decimal = 0
            Dim DP As Decimal = 0

            If String.IsNullOrEmpty(txtPPN.Text) Then txtPPN.Text = "0"
            If String.IsNullOrEmpty(txtStampDuty.Text) Then txtStampDuty.Text = "0"
            If String.IsNullOrEmpty(txtDP.Text) Then txtDP.Text = "0"
            If String.IsNullOrEmpty(txtSubtotalHeader.Text) Then txtSubtotalHeader.Text = "0"



            Dim dtItem As New DataTable
            dtItem = ViewState("SalesInvoice_New.dtItem")

            subtotal = txtSubtotalHeader.Text
            'Discount = txtDiscount.Text
            PPN = txtPPN.Text
            StampDuty = txtStampDuty.Text
            DP = txtDP.Text

            PPNValue = (subtotal) * (PPN / 100)
            txtPPNValue.Text = FormatNumber(PPNValue, 2)
            txtStampDuty.Text = FormatNumber(StampDuty, 2)
            txtDP.Text = FormatNumber(DP, 2)

            txtGrandTotal.Text = FormatNumber((subtotal) + PPNValue + StampDuty - DP, 2)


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
                            btnBrowsePlant.Attributes.Add("onclick", "javascript:return OpenPopupBranch('" & hfPlant.ClientID & "','" & txtPlant.ClientID & "')")
                            txtPlant.Attributes.Add("readonly", "readonly")

                            btnBrowseDN.Attributes.Add("onclick", "javascript:return OpenPopupDeliveryNote('" & hfDN.ClientID & "','" & txtDNCode.ClientID & "','" & txtSubtotalDetail.ClientID & "')")
                            txtDNCode.Attributes.Add("readonly", "readonly")
                            txtSubtotalDetail.Attributes.Add("readonly", "readonly")

                            btnCustomer.Attributes.Add("onclick", "javascript:return OpenPopupCustomer('" & hfCustomer.ClientID & "','" & txtCustomer.ClientID & "')")
                            txtCustomer.Attributes.Add("readonly", "readonly")


                            btnSOSI.Attributes.Add("onclick", "javascript:return OpenPopupSalesOrderSI('" & hfSOSI.ClientID & "','" & txtSOSI.ClientID & "','" & txtSubtotalDetail.ClientID & "')")
                            txtSOSI.Attributes.Add("readonly", "readonly")




                            If String.IsNullOrEmpty(Session("SalesInvoiceEdit.Code")) Then
                                Response.Redirect("SalesInvoice_View.aspx")
                            End If

                            Dim PkId As String = Session("SalesInvoiceEdit.Code")

                            Dim cSalesInvoice As New clsFinCon
                            cSalesInvoice.PkSalesInvoice = PkId

                            If cSalesInvoice.RetrieveSalesInvoicebypk(strErrorMessage) Then
                                txtInvCode.Text = cSalesInvoice.InvCode
                                txtInvDate.Text = cSalesInvoice.Invdate
                                hfPlant.Value = cSalesInvoice.FkBranchSI
                                txtPlant.Text = cSalesInvoice.BranchCodeSI
                                ddlInvoice.SelectedValue = cSalesInvoice.SIType
                                ddlPaymentTerm.SelectedValue = cSalesInvoice.PaymentTermSI
                                txtTerm.Text = cSalesInvoice.TermDaysSI
                                txtEmail.Text = cSalesInvoice.EmailSI
                                txtNPWP.Text = cSalesInvoice.NPWPSI
                                txtAlamat.Text = cSalesInvoice.AlamatCustSI.Replace("[newline]", Environment.NewLine)
                                txtDescription.Text = cSalesInvoice.DescHeader.Replace("[newline]", Environment.NewLine)
                                txtSubtotalHeader.Text = FormatNumber(cSalesInvoice.SubtotalSI, 2)
                                txtPPN.Text = cSalesInvoice.PPNSI
                                txtPPNValue.Text = FormatNumber(cSalesInvoice.PPNValueSI, 2)
                                txtStampDuty.Text = FormatNumber(cSalesInvoice.StampDuty, 2)
                                txtDP.Text = FormatNumber(cSalesInvoice.DownPayment, 2)
                                txtGrandTotal.Text = FormatNumber(cSalesInvoice.GrandTotalSI, 2)
                                txtCustomer.Text = cSalesInvoice.CustNameSI
                                hfCustomer.Value = cSalesInvoice.FkCustomerSI

                                Session("hfCust") = hfCustomer.Value

                                If ddlInvoice.SelectedValue = "Non Cash Advance" Then
                                    txtDP.Enabled = False

                                Else
                                    txtDP.Enabled = True

                                End If

                                If ddlPaymentTerm.SelectedValue = 1 Then
                                    DN.Visible = False
                                    ItemList2.Visible = False
                                    SO.Visible = True


                                    For Each dcfColumn As DataControlField In gvInvoice.Columns
                                        If dcfColumn.HeaderText = "Sales Order Code" Then
                                            dcfColumn.Visible = True
                                        End If
                                    Next

                                    For Each dcfColumn2 As DataControlField In gvInvoice.Columns
                                        If dcfColumn2.HeaderText = "Delivery Note Code" Then
                                            dcfColumn2.Visible = False
                                        End If
                                    Next
                                Else

                                    DN.Visible = True
                                    ItemList2.Visible = True
                                    SO.Visible = False

                                    For Each dcfColumn As DataControlField In gvInvoice.Columns
                                        If dcfColumn.HeaderText = "Sales Order Code" Then
                                            dcfColumn.Visible = False
                                        End If
                                    Next

                                    For Each dcfColumn2 As DataControlField In gvInvoice.Columns
                                        If dcfColumn2.HeaderText = "Delivery Note Code" Then
                                            dcfColumn2.Visible = True
                                        End If
                                    Next

                                End If


                                'If ddlPaymentTerm.SelectedValue = 3 Then
                                '    txtTerm.Enabled = True
                                'ElseIf ddlPaymentTerm.SelectedValue = 4 Then
                                '    txtTerm.Enabled = True
                                'Else
                                '    txtTerm.Enabled = False
                                'End If





                                Dim dsDataDetail As New DataTable
                                If cSalesInvoice.RetrieveSalesInvoiceDN(dsDataDetail, strErrorMessage) Then

                                    ViewState("dtAccount") = dsDataDetail
                                    If dsDataDetail.Rows.Count = 0 Then
                                        dsDataDetail.Rows.Add()
                                        gvInvoice.DataSource = dsDataDetail
                                        gvInvoice.DataBind()

                                    Else
                                        gvInvoice.DataSource = dsDataDetail
                                        gvInvoice.DataBind()
                                    End If
                                End If

                                Dim dsDataItem As New DataTable
                                If cSalesInvoice.RetrieveSalesInvoiceItem(dsDataItem, strErrorMessage) Then

                                    ViewState("SalesInvoice_New.dtItem") = dsDataItem
                                    If dsDataItem.Rows.Count = 0 Then
                                        dsDataItem.Rows.Add()
                                        gvItem.DataSource = dsDataItem
                                        gvItem.DataBind()

                                    Else
                                        gvItem.DataSource = dsDataItem
                                        gvItem.DataBind()
                                    End If
                                End If




                            Else
                                Throw New Exception(strErrorMessage)
                            End If


                            ddlMonthVAT.SelectedValue = MonthName(Date.Now.Month, False)

                            Dim cAuditTrail As New clsFinCon
                            cAuditTrail.PICBySI = Session("UserPK")
                            cAuditTrail.PICDateSI = Date.Now
                            cAuditTrail.PageSI = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionSI = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailSalesInvoice(strErrorMessage) Then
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
            'If String.IsNullOrEmpty(txtVAT.Text) Then
            '    strErrorMessage += "VAT Code Must Be Generated.<br />"
            'End If
            If txtSOSI.Text = "" Then
                If String.IsNullOrEmpty(txtDNCode.Text) Then
                    strErrorMessage += "DN Code Must Be Generated.<br />"
                End If
            ElseIf txtDNCode.Text = "" Then
                If String.IsNullOrEmpty(txtSOSI.Text) Then
                    strErrorMessage += "SO Code Must Be Generated.<br />"
                End If
            End If


            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtAccount")

            If txtSOSI.Text <> "" Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If hfSOSI.Value = dtHeader.Rows(i).Item("Fk_TrSalesOrder").ToString Then 'And hfPPName.Value = dtHeader.Rows(i).Item("FK_MsPurchasePart").ToString Then
                        Throw New Exception("Sales Order Code Already Selected.")
                    End If
                Next
            Else
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If hfDN.Value = dtHeader.Rows(i).Item("Fk_TrDeliveryNote").ToString Then 'And hfPPName.Value = dtHeader.Rows(i).Item("FK_MsPurchasePart").ToString Then
                        Throw New Exception("Delivery Note Code Already Selected.")
                    End If
                Next
            End If

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If dtHeader.Rows(i).Item("MonthEFaktur").ToString = ddlMonthVAT.SelectedValue Then
                    If dtHeader.Rows(i).Item("OrderedEFaktur").ToString = ddlEFaktur.SelectedValue Then
                        If dtHeader.Rows(i).Item("Fk_TrDeliveryNote").ToString = hfDN.Value Then
                            If dtHeader.Rows(i).Item("DeliveryNoteCode").ToString = txtDNCode.Text Then
                                If dtHeader.Rows(i).Item("Fk_TrSalesOrder").ToString = hfSOSI.Value Then
                                    If dtHeader.Rows(i).Item("SalesOrderCode").ToString = txtSOSI.Text Then
                                        If dtHeader.Rows(i).Item("SubtotalDetail").ToString = txtSubtotalDetail.Text Then

                                            Throw New Exception(strErrorMessage)
                                        End If
                                    End If
                                End If

                            End If
                        End If
                    End If
                End If

            Next




            If txtSOSI.Text = "" Then
                ItemList2.Visible = True

                Dim cSalesInvoice As New clsFinCon
                cSalesInvoice.FkDN = hfDN.Value


                ''''''''''''''Start Of Detail Zone''''''''''''''
                Dim dsDetail As New DataSet
                If cSalesInvoice.RetrieveSalesInvoiceDetailDataSet(dsDetail, strErrorMessage) Then
                    Dim dtItem As New DataTable
                    dtItem = ViewState("SalesInvoice_New.dtItem")
                    If dtItem.Rows.Count = 1 Then
                        If String.IsNullOrEmpty(dtItem.Rows(0).Item("Fk_TrDeliveryNote").ToString) Then
                            dtItem.Rows.RemoveAt(0)
                        End If
                    End If
                    For i As Integer = 0 To dsDetail.Tables(0).Rows.Count - 1
                        dtItem.Rows.Add()
                        dtItem.Rows(dtItem.Rows.Count - 1).Item("Fk_TrDeliveryNote") = hfDN.Value
                        dtItem.Rows(dtItem.Rows.Count - 1).Item("DeliveryNoteCode") = txtDNCode.Text
                        dtItem.Rows(dtItem.Rows.Count - 1).Item("Fk_TrSalesOrderHeader") = dsDetail.Tables(0).Rows(i).Item("Fk_TrSalesOrderHeader")
                        dtItem.Rows(dtItem.Rows.Count - 1).Item("SalesOrderCode") = dsDetail.Tables(0).Rows(i).Item("SalesOrderCode")

                        dtItem.Rows(dtItem.Rows.Count - 1).Item("PoCode") = dsDetail.Tables(0).Rows(i).Item("PoCode")
                        dtItem.Rows(dtItem.Rows.Count - 1).Item("Fk_MsItem") = dsDetail.Tables(0).Rows(i).Item("Fk_MsItem")

                        dtItem.Rows(dtItem.Rows.Count - 1).Item("ItemParentName") = dsDetail.Tables(0).Rows(i).Item("ItemParentName")


                        dtItem.Rows(dtItem.Rows.Count - 1).Item("QtySI") = dsDetail.Tables(0).Rows(i).Item("QtySI") 'Format(dsDetail.Tables(0).Rows(i).Item("NeededDate"), "dd MMM yyyy")
                        dtItem.Rows(dtItem.Rows.Count - 1).Item("FK_MsUOM") = dsDetail.Tables(0).Rows(i).Item("FK_MsUOM") 'Format(dsDetail.Tables(0).Rows(i).Item("NeededDate"), "dd MMM yyyy")
                        dtItem.Rows(dtItem.Rows.Count - 1).Item("UoMCode") = dsDetail.Tables(0).Rows(i).Item("UoMCode") 'Format(dsDetail.Tables(0).Rows(i).Item("NeededDate"), "dd MMM yyyy")
                        dtItem.Rows(dtItem.Rows.Count - 1).Item("Price") = dsDetail.Tables(0).Rows(i).Item("Price") 'Format(dsDetail.Tables(0).Rows(i).Item("NeededDate"), "dd MMM yyyy")
                        dtItem.Rows(dtItem.Rows.Count - 1).Item("DiscountItem") = dsDetail.Tables(0).Rows(i).Item("DiscountItem") 'Format(dsDetail.Tables(0).Rows(i).Item("NeededDate"), "dd MMM yyyy")
                        dtItem.Rows(dtItem.Rows.Count - 1).Item("DiscountValueItem") = dsDetail.Tables(0).Rows(i).Item("DiscountValueItem") 'Format(dsDetail.Tables(0).Rows(i).Item("NeededDate"), "dd MMM yyyy")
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



                    ViewState("SalesInvoice_New.dtItem") = dtItem
                    gvItem.DataSource = dtItem
                    gvItem.DataBind()
                Else
                    Throw New Exception(strErrorMessage)
                End If


                Dim dr As DataRow
                dr = dtHeader.NewRow()
                dr("MonthEFaktur") = ddlMonthVAT.SelectedValue
                dr("OrderedEFaktur") = ddlEFaktur.SelectedValue
                dr("Fk_TrDeliveryNote") = IIf(hfDN.Value = "", 0, hfDN.Value)
                dr("DeliveryNoteCode") = txtDNCode.Text

                dr("Fk_TrSalesOrder") = hfSOSI.Value
                dr("SalesOrderCode") = txtSOSI.Text

                dr("SubtotalDetail") = txtSubtotalDetail.Text


                dtHeader.Rows.Add(dr)

                ddlMonthVAT.SelectedValue = MonthName(Date.Now.Month, False)

                'txtVAT.Text = ""
                hfDN.Value = ""
                txtDNCode.Text = ""
                hfSOSI.Value = ""
                txtSOSI.Text = ""

                txtSubtotalDetail.Text = ""


                If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
                    dtHeader.Rows.RemoveAt(0)
                End If

                ViewState("dtAccount") = dtHeader
                gvInvoice.DataSource = dtHeader
                gvInvoice.DataBind()


            Else
                ItemList2.Visible = False

                ViewState("SalesInvoice_New.dtItem") = ""
                Dim dtItem As New DataTable
                dtItem.Columns.Add("Fk_TrDeliveryNote")
                dtItem.Columns.Add("DeliveryNoteCode")
                dtItem.Columns.Add("Fk_TrSalesOrderHeader")
                dtItem.Columns.Add("SalesOrderCode")
                dtItem.Columns.Add("PoCode")
                dtItem.Columns.Add("Fk_MsItem")
                dtItem.Columns.Add("ItemParentName")
                dtItem.Columns.Add("QtySI")
                dtItem.Columns.Add("FK_MsUOM")
                dtItem.Columns.Add("UoMCode")
                dtItem.Columns.Add("Price")
                dtItem.Columns.Add("DiscountItem")
                dtItem.Columns.Add("DiscountValueItem")
                dtItem.Columns.Add("SubTotal")

                ViewState("SalesInvoice_New.dtItem") = dtItem
                dtItem.Rows.Add()
                gvItem.DataSource = dtItem
                gvItem.DataBind()



                Dim dr As DataRow
                dr = dtHeader.NewRow()
                dr("MonthEFaktur") = ddlMonthVAT.SelectedValue
                dr("OrderedEFaktur") = ddlEFaktur.SelectedValue
                dr("Fk_TrDeliveryNote") = IIf(hfDN.Value = "", 0, hfDN.Value)
                dr("DeliveryNoteCode") = txtDNCode.Text

                dr("Fk_TrSalesOrder") = hfSOSI.Value
                dr("SalesOrderCode") = txtSOSI.Text

                dr("SubtotalDetail") = txtSubtotalDetail.Text


                dtHeader.Rows.Add(dr)

                ddlMonthVAT.SelectedValue = MonthName(Date.Now.Month, False)

                'txtVAT.Text = ""
                hfDN.Value = ""
                txtDNCode.Text = ""
                hfSOSI.Value = ""
                txtSOSI.Text = ""

                txtSubtotalDetail.Text = ""


                If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
                    dtHeader.Rows.RemoveAt(0)
                End If

                ViewState("dtAccount") = dtHeader
                gvInvoice.DataSource = dtHeader
                gvInvoice.DataBind()


                Dim SubTotal As Decimal = 0
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    SubTotal = SubTotal + dtHeader.Rows(i).Item("SubtotalDetail")

                Next
                txtSubtotalHeader.Text = FormatNumber(SubTotal, 2)


                CountTransaction()

            End If


            ''''''''''''''End Of Detail Zone''''''''''''''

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
            dtHeader = ViewState("dtAccount")
            Dim FkDN As String = dtHeader.Rows(e.RowIndex).Item("Fk_TrDeliveryNote")
            Dim FkSO As String = dtHeader.Rows(e.RowIndex).Item("Fk_TrSalesOrder")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then

                If FkSO = 0 Then
                    FkSO = ""
                End If

                If FkSO <> "" Then
                    ''''''''''''''Start Of Detail Zone''''''''''''''
                    Dim dtItem3 As New DataTable
                    dtItem3 = ViewState("dtAccount")
                    For i As Integer = dtItem3.Rows.Count - 1 To 0 Step -1
                        If dtItem3.Rows(i).Item("Fk_TrSalesOrder") = FkSO Then
                            dtItem3.Rows.RemoveAt(i)
                        End If
                    Next

                    ViewState("dtAccount") = dtItem3
                    gvInvoice.DataSource = dtItem3
                    gvInvoice.DataBind()
                    CountTransaction()



                    Dim SubTotal As Decimal = 0
                    Dim fee As Decimal = 0
                    Dim Other As Decimal = 0
                    For i As Integer = 0 To dtItem3.Rows.Count - 1
                        SubTotal = SubTotal + dtItem3.Rows(i).Item("SubtotalDetail")

                    Next
                    txtSubtotalHeader.Text = FormatNumber(SubTotal, 2)


                    Dim Discount As Decimal = 0
                    Dim PPN As Decimal = 0
                    Dim PPH As Decimal = 0
                    Dim DiscountValue As Decimal = 0
                    Dim PPNValue As Decimal = 0
                    Dim PPHValue As Decimal = 0
                    Dim ServiceFee As Decimal = 0

                    If String.IsNullOrEmpty(txtPPN.Text) Then txtPPN.Text = "0"



                    ServiceFee = fee

                    PPN = txtPPN.Text



                    PPNValue = (SubTotal) * (PPN / 100)
                    txtPPNValue.Text = FormatNumber(PPNValue, 2)





                    txtGrandTotal.Text = FormatNumber((SubTotal) + PPNValue, 2)
                End If

                dtHeader.Rows.Add()

                ViewState("dtAccount") = dtHeader

                gvInvoice.DataSource = dtHeader
                gvInvoice.DataBind()
                gvInvoice.Rows(0).Cells(6).Visible = False
                gvInvoice.Rows(0).Cells(7).Visible = False
            Else

                If FkSO = 0 Then
                    FkSO = ""
                End If

                If FkSO <> "" Then
                    ''''''''''''''Start Of Detail Zone''''''''''''''
                    Dim dtItem3 As New DataTable
                    dtItem3 = ViewState("dtAccount")
                    For i As Integer = dtItem3.Rows.Count - 1 To 0 Step -1
                        If dtItem3.Rows(i).Item("Fk_TrSalesOrder") = FkSO Then
                            dtItem3.Rows.RemoveAt(i)
                        End If
                    Next

                    ViewState("dtAccount") = dtItem3
                    gvInvoice.DataSource = dtItem3
                    gvInvoice.DataBind()
                    CountTransaction()



                    Dim SubTotal As Decimal = 0
                    Dim fee As Decimal = 0
                    Dim Other As Decimal = 0
                    For i As Integer = 0 To dtItem3.Rows.Count - 1
                        SubTotal = SubTotal + dtItem3.Rows(i).Item("SubtotalDetail")

                    Next
                    txtSubtotalHeader.Text = FormatNumber(SubTotal, 2)


                    Dim Discount As Decimal = 0
                    Dim PPN As Decimal = 0
                    Dim PPH As Decimal = 0
                    Dim DiscountValue As Decimal = 0
                    Dim PPNValue As Decimal = 0
                    Dim PPHValue As Decimal = 0
                    Dim ServiceFee As Decimal = 0

                    If String.IsNullOrEmpty(txtPPN.Text) Then txtPPN.Text = "0"



                    ServiceFee = fee

                    PPN = txtPPN.Text



                    PPNValue = (SubTotal) * (PPN / 100)
                    txtPPNValue.Text = FormatNumber(PPNValue, 2)





                    txtGrandTotal.Text = FormatNumber((SubTotal) + PPNValue, 2)
                End If

                ViewState("dtAccount") = dtHeader
                gvInvoice.DataSource = dtHeader
                gvInvoice.DataBind()
            End If



            If FkSO = "" Then

                ''''''''''''''Start Of Detail Zone''''''''''''''
                Dim dtItem2 As New DataTable
                dtItem2 = ViewState("SalesInvoice_New.dtItem")
                For i As Integer = dtItem2.Rows.Count - 1 To 0 Step -1
                    If dtItem2.Rows(i).Item("Fk_TrDeliveryNote") = FkDN Then
                        dtItem2.Rows.RemoveAt(i)
                    End If
                Next

                ViewState("SalesInvoice_New.dtItem") = dtItem2
                gvItem.DataSource = dtItem2
                gvItem.DataBind()
                CountTransaction()



                Dim SubTotal As Decimal = 0
                Dim fee As Decimal = 0
                Dim Other As Decimal = 0
                For i As Integer = 0 To dtItem2.Rows.Count - 1
                    SubTotal = SubTotal + dtItem2.Rows(i).Item("Subtotal")

                Next
                txtSubtotalHeader.Text = FormatNumber(SubTotal, 2)


                Dim Discount As Decimal = 0
                Dim PPN As Decimal = 0
                Dim PPH As Decimal = 0
                Dim DiscountValue As Decimal = 0
                Dim PPNValue As Decimal = 0
                Dim PPHValue As Decimal = 0
                Dim ServiceFee As Decimal = 0

                If String.IsNullOrEmpty(txtPPN.Text) Then txtPPN.Text = "0"



                ServiceFee = fee

                PPN = txtPPN.Text



                PPNValue = (SubTotal) * (PPN / 100)
                txtPPNValue.Text = FormatNumber(PPNValue, 2)





                txtGrandTotal.Text = FormatNumber((SubTotal) + PPNValue, 2)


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
            dtHeader = ViewState("dtAccount")
            gvInvoice.DataSource = dtHeader
            gvInvoice.DataBind()
            Dim RefNo1 As HiddenField = gvInvoice.Rows(gvInvoice.EditIndex).FindControl("hfDNCode")
            Dim RefNo2 As HiddenField = gvInvoice.Rows(gvInvoice.EditIndex).FindControl("hfSOCode")
            'Dim RefNo3 As Label = gvInvoice.Rows(gvInvoice.EditIndex).FindControl("lblQuantity")
            'Dim RefNo4 As Label = gvInvoice.Rows(gvInvoice.EditIndex).FindControl("lblNeededDate")
            'Dim RefNo5 As Label = gvInvoice.Rows(gvInvoice.EditIndex).FindControl("lblDescriptionDetail")

            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If dtHeader.Rows(i).Item("Fk_TrSalesOrder") = 0 Then
                        If (dtHeader.Rows(i).Item("Fk_TrDeliveryNote") = RefNo1.Value) Then
                            hfDN.Value = dtHeader.Rows(i).Item("Fk_TrDeliveryNote")
                            txtDNCode.Text = dtHeader.Rows(i).Item("DeliveryNoteCode")
                            hfSOSI.Value = dtHeader.Rows(i).Item("Fk_TrSalesOrder")
                            txtSOSI.Text = "" 'dtHeader.Rows(i).Item("SalesOrderCode")
                            ddlMonthVAT.SelectedValue = dtHeader.Rows(i).Item("MonthEFaktur")
                            ddlEFaktur.SelectedValue = dtHeader.Rows(i).Item("OrderedEFaktur")
                            txtSubtotalDetail.Text = dtHeader.Rows(i).Item("SubtotalDetail")

                            dtHeader.Rows.Remove(dtHeader.Rows(i))
                            Exit For
                        End If

                    Else
                        If (dtHeader.Rows(i).Item("Fk_TrSalesOrder") = RefNo2.Value) Then
                            hfDN.Value = dtHeader.Rows(i).Item("Fk_TrDeliveryNote")
                            txtDNCode.Text = "" 'dtHeader.Rows(i).Item("DeliveryNoteCode")
                            hfSOSI.Value = dtHeader.Rows(i).Item("Fk_TrSalesOrder")
                            txtSOSI.Text = dtHeader.Rows(i).Item("SalesOrderCode")
                            ddlMonthVAT.SelectedValue = dtHeader.Rows(i).Item("MonthEFaktur")
                            ddlEFaktur.SelectedValue = dtHeader.Rows(i).Item("OrderedEFaktur")
                            txtSubtotalDetail.Text = dtHeader.Rows(i).Item("SubtotalDetail")

                            dtHeader.Rows.Remove(dtHeader.Rows(i))
                            Exit For
                        End If
                    End If
                Next
            End If

            If RefNo2.Value = "" Or RefNo2.Value = 0 Then
                ''''''''''''''Start Of Detail Zone''''''''''''''
                Dim dtItem2 As New DataTable
                dtItem2 = ViewState("SalesInvoice_New.dtItem")
                For i As Integer = dtItem2.Rows.Count - 1 To 0 Step -1
                    If dtItem2.Rows(i).Item("Fk_TrDeliveryNote").ToString() = hfDN.Value Then
                        dtItem2.Rows.RemoveAt(i)
                    End If
                Next

                ViewState("SalesInvoice_New.dtItem") = dtItem2
                gvItem.DataSource = dtItem2
                gvItem.DataBind()
                CountTransaction()

                Dim SubTotal As Decimal = 0
                Dim fee As Decimal = 0
                Dim Other As Decimal = 0
                For i As Integer = 0 To dtItem2.Rows.Count - 1
                    SubTotal = SubTotal + CDec(If(dtItem2.Rows(i).Item("SubTotal").ToString() = "", "0", dtItem2.Rows(i).Item("SubTotal").ToString()))
                Next
                txtSubtotalHeader.Text = FormatNumber(SubTotal, 2)

                Dim Discount As Decimal = 0
                Dim PPN As Decimal = 0
                Dim PPH As Decimal = 0
                Dim DiscountValue As Decimal = 0
                Dim PPNValue As Decimal = 0
                Dim PPHValue As Decimal = 0
                Dim ServiceFee As Decimal = 0

                If String.IsNullOrEmpty(txtPPN.Text) Then txtPPN.Text = "0"

                ServiceFee = fee

                PPN = txtPPN.Text

                PPNValue = (SubTotal) * (PPN / 100)
                txtPPNValue.Text = FormatNumber(PPNValue, 2)

                'PPHValue = ServiceFee * (PPH / 100)
                'txtPPHValue.Text = FormatNumber(PPHValue, 0)
                PPHValue = (SubTotal) * (PPH / 100)

                txtGrandTotal.Text = FormatNumber((SubTotal) + PPNValue, 2)

            Else

                ''''''''''''''Start Of Detail Zone''''''''''''''
                Dim dtItem3 As New DataTable
                dtItem3 = ViewState("dtAccount")
                For i As Integer = dtItem3.Rows.Count - 1 To 0 Step -1
                    If dtItem3.Rows(i).Item("Fk_TrSalesOrder") = hfSOSI.Value Then
                        dtItem3.Rows.RemoveAt(i)
                    End If
                Next

                ViewState("dtAccount") = dtItem3
                gvInvoice.DataSource = dtItem3
                gvInvoice.DataBind()
                CountTransaction()

                Dim SubTotal As Decimal = 0
                Dim fee As Decimal = 0
                Dim Other As Decimal = 0
                For i As Integer = 0 To dtItem3.Rows.Count - 1
                    SubTotal = SubTotal + CDec(If(dtItem3.Rows(i).Item("SubtotalDetail").ToString() = "", "0", dtItem3.Rows(i).Item("SubtotalDetail").ToString()))
                Next
                txtSubtotalHeader.Text = FormatNumber(SubTotal, 2)

                Dim Discount As Decimal = 0
                Dim PPN As Decimal = 0
                Dim PPH As Decimal = 0
                Dim DiscountValue As Decimal = 0
                Dim PPNValue As Decimal = 0
                Dim PPHValue As Decimal = 0
                Dim ServiceFee As Decimal = 0

                If String.IsNullOrEmpty(txtPPN.Text) Then txtPPN.Text = "0"

                ServiceFee = fee

                PPN = txtPPN.Text

                PPNValue = (SubTotal) * (PPN / 100)
                txtPPNValue.Text = FormatNumber(PPNValue, 2)

                'PPHValue = ServiceFee * (PPH / 100)
                'txtPPHValue.Text = FormatNumber(PPHValue, 0)
                PPHValue = (SubTotal) * (PPH / 100)

                txtGrandTotal.Text = FormatNumber((SubTotal) + PPNValue, 2)

            End If

            gvInvoice.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtHeader.NewRow()

                dr("Fk_TrDeliveryNote") = ""
                dr("DeliveryNoteCode") = ""

                dr("Fk_TrSalesOrder") = ""
                dr("SalesOrderCode") = ""

                dr("MonthEFaktur") = ""
                dr("OrderedEFaktur") = ""

                dr("SubtotalDetail") = ""


                dtHeader.Rows.Add(dr)

                ViewState("dtAccount") = dtHeader

                gvInvoice.DataSource = dtHeader
                gvInvoice.DataBind()
                gvInvoice.Rows(0).Cells(6).Visible = False
                gvInvoice.Rows(0).Cells(7).Visible = False
            Else
                ViewState("dtAccount") = dtHeader
                gvInvoice.DataSource = dtHeader
                gvInvoice.DataBind()
                gvInvoice.Rows(0).Cells(6).Visible = False
                gvInvoice.Rows(0).Cells(7).Visible = False
            End If


        Catch ex As Exception
            gvInvoice.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub

    Protected Sub ddlPaymentTerm_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlPaymentTerm.SelectedIndexChanged, ddlInvoice.SelectedIndexChanged
        'If ddlPaymentTerm.SelectedValue = 3 Then
        '    txtTerm.Enabled = True
        'ElseIf ddlPaymentTerm.SelectedValue = 4 Then
        '    txtTerm.Enabled = True
        'Else
        '    txtTerm.Enabled = False
        '    txtTerm.Text = 0
        'End If

        If ddlPaymentTerm.SelectedValue = 1 Then
            DN.Visible = False
            ItemList2.Visible = False
            SO.Visible = True


            For Each dcfColumn As DataControlField In gvInvoice.Columns
                If dcfColumn.HeaderText = "Sales Order Code" Then
                    dcfColumn.Visible = True
                End If
            Next

            For Each dcfColumn2 As DataControlField In gvInvoice.Columns
                If dcfColumn2.HeaderText = "Delivery Note Code" Then
                    dcfColumn2.Visible = False
                End If
            Next
        Else

            DN.Visible = True
            ItemList2.Visible = True
            SO.Visible = False

            For Each dcfColumn As DataControlField In gvInvoice.Columns
                If dcfColumn.HeaderText = "Sales Order Code" Then
                    dcfColumn.Visible = False
                End If
            Next

            For Each dcfColumn2 As DataControlField In gvInvoice.Columns
                If dcfColumn2.HeaderText = "Delivery Note Code" Then
                    dcfColumn2.Visible = True
                End If
            Next

        End If



        'hfCustomer.Value = 0
        'txtCustomer.Text = ""
        'txtTerm.Text = ""
        'txtEmail.Text = ""
        'txtNPWP.Text = ""
        'txtAlamat.Text = ""
        'txtDescription.Text = ""
        ddlMonthVAT.SelectedValue = MonthName(Date.Now.Month, False)
        hfDN.Value = 0
        txtDNCode.Text = ""
        hfSOSI.Value = 0
        txtSOSI.Text = ""
        txtSubtotalDetail.Text = ""


        ViewState("SalesInvoice_New.dtItem") = ""
        Dim dtItem As New DataTable
        dtItem.Columns.Add("Fk_TrDeliveryNote")
        dtItem.Columns.Add("DeliveryNoteCode")
        dtItem.Columns.Add("Fk_TrSalesOrderHeader")
        dtItem.Columns.Add("SalesOrderCode")
        dtItem.Columns.Add("PoCode")
        dtItem.Columns.Add("Fk_MsItem")
        dtItem.Columns.Add("ItemParentName")
        dtItem.Columns.Add("QtySI")
        dtItem.Columns.Add("FK_MsUOM")
        dtItem.Columns.Add("UoMCode")
        dtItem.Columns.Add("Price")
        dtItem.Columns.Add("DiscountItem")
        dtItem.Columns.Add("DiscountValueItem")
        dtItem.Columns.Add("SubTotal")

        ViewState("SalesInvoice_New.dtItem") = dtItem
        dtItem.Rows.Add()
        gvItem.DataSource = dtItem
        gvItem.DataBind()




        Dim dtSource As DataTable = New DataTable()

        dtSource.Columns.Add("MonthEFaktur")
        dtSource.Columns.Add("OrderedEFaktur")
        dtSource.Columns.Add("Fk_TrDeliveryNote")
        dtSource.Columns.Add("DeliveryNoteCode")
        dtSource.Columns.Add("Fk_TrSalesOrder")
        dtSource.Columns.Add("SalesOrderCode")

        dtSource.Columns.Add("SubtotalDetail")



        Dim dr As DataRow
        dr = dtSource.NewRow()

        dr("MonthEFaktur") = ""
        dr("OrderedEFaktur") = ""
        dr("Fk_TrDeliveryNote") = ""
        dr("DeliveryNoteCode") = ""

        dr("Fk_TrSalesOrder") = ""
        dr("SalesOrderCode") = ""

        dr("SubtotalDetail") = ""

        dtSource.Rows.Add(dr)

        ViewState("dtAccount") = dtSource

        gvInvoice.DataSource = dtSource
        gvInvoice.DataBind()
        gvInvoice.Rows(0).Cells(6).Visible = False
        gvInvoice.Rows(0).Cells(7).Visible = False
        If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
            dtSource.Rows.RemoveAt(0)
        End If

        txtSubtotalHeader.Text = 0
        txtPPN.Text = 0
        txtPPNValue.Text = 0
        txtStampDuty.Text = 0
        txtDP.Text = 0
        txtGrandTotal.Text = 0
    End Sub

    Protected Sub gvItem_RowEditing(ByVal sender As Object, ByVal e As GridViewEditEventArgs)
        Try
            gvItem.EditIndex = e.NewEditIndex
            Dim dtItem As New DataTable
            dtItem = ViewState("SalesInvoice_New.dtItem")
            gvItem.DataSource = dtItem
            gvItem.DataBind()

            'Dim txtSubTotalEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtSubTotalEdit")

            'txtSubTotalEdit.Attributes.Add("readonly", "readonly")
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtPPN_TextChanged(sender As Object, e As EventArgs) Handles txtPPN.TextChanged
        Try
            CountTransaction()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtCustomer.Text) Then
                strErrorMessage += "Customer Must Be Fill In.<br />"
            End If
            If String.IsNullOrEmpty(txtPlant.Text) Then
                strErrorMessage += "Plant Must Be Fill In.<br />"
            End If





            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtAccount")
            gvInvoice.DataSource = dtHeader

            'If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0)) Then
            '    strErrorMessage += "Detail Must Be Add In.<br/>"
            'End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cSalesInvoice As New clsFinCon
            cSalesInvoice.PkSalesInvoice = Session("SalesInvoiceEdit.Code")



            cSalesInvoice.FkBranchSI = hfPlant.Value
            cSalesInvoice.SIType = ddlInvoice.SelectedValue
            cSalesInvoice.FkCustomerSI = hfCustomer.Value
            cSalesInvoice.PaymentTermSI = ddlPaymentTerm.SelectedValue
            cSalesInvoice.TermDaysSI = txtTerm.Text
            cSalesInvoice.EmailSI = txtEmail.Text
            cSalesInvoice.NPWPSI = txtNPWP.Text
            cSalesInvoice.AlamatCustSI = txtAlamat.Text
            cSalesInvoice.DescHeader = txtDescription.Text
            cSalesInvoice.SubtotalSI = txtSubtotalHeader.Text
            cSalesInvoice.DiscountSI = 0 'txtDiscountHeader.Text
            cSalesInvoice.DownPayment = txtDP.Text
            cSalesInvoice.PPNSI = txtPPN.Text
            cSalesInvoice.PPNValueSI = txtPPNValue.Text
            cSalesInvoice.StampDuty = txtStampDuty.Text
            cSalesInvoice.GrandTotalSI = txtGrandTotal.Text
            cSalesInvoice.dtSIHeader = ViewState("dtAccount")

            cSalesInvoice.PICPositionSI = Session("PkPosition")
            cSalesInvoice.PICBySI = Session("UserPK")
            cSalesInvoice.PICDateSI = Date.Now





            If cSalesInvoice.EditSalesInvoice(strErrorMessage) Then 'And cSalesInvoice.CreatePaymentVoucherDetail(strErrorMessage) Then
                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeSI = "Edit"
                cAuditTrail.PICBySI = Session("UserPK")
                cAuditTrail.PICDateSI = Date.Now
                cAuditTrail.PageSI = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionSI = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtInvCode.Text
                If Not cAuditTrail.CreateActionTrailSalesInvoice(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("SalesInvoice_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Response.Redirect("SalesInvoice_View.aspx")
    End Sub

    Protected Sub txtCustomer_TextChanged(sender As Object, e As EventArgs) Handles txtCustomer.TextChanged
        Dim cCustomer As New clsSales
        cCustomer.PKMsCustomer = hfCustomer.Value

        If cCustomer.RetrieveCustomerByPK(strErrorMessage) Then
            ddlPaymentTerm.SelectedValue = cCustomer.CustPaymentTerm
            txtTerm.Text = cCustomer.TermDays
            txtEmail.Text = cCustomer.CustEmail
            txtNPWP.Text = cCustomer.CustNPWPNo
            txtAlamat.Text = cCustomer.CustNPWPAddress


            'If ddlPaymentTerm.SelectedValue = 3 Then
            '    txtTerm.Enabled = True
            'ElseIf ddlPaymentTerm.SelectedValue = 4 Then
            '    txtTerm.Enabled = True
            'Else
            '    txtTerm.Enabled = False
            '    txtTerm.Text = 0
            'End If

            If ddlPaymentTerm.SelectedValue = 1 Then
                DN.Visible = False
                ItemList2.Visible = False
                SO.Visible = True


                For Each dcfColumn As DataControlField In gvInvoice.Columns
                    If dcfColumn.HeaderText = "Sales Order Code" Then
                        dcfColumn.Visible = True
                    End If
                Next

                For Each dcfColumn2 As DataControlField In gvInvoice.Columns
                    If dcfColumn2.HeaderText = "Delivery Note Code" Then
                        dcfColumn2.Visible = False
                    End If
                Next
            Else

                DN.Visible = True
                ItemList2.Visible = True
                SO.Visible = False

                For Each dcfColumn As DataControlField In gvInvoice.Columns
                    If dcfColumn.HeaderText = "Sales Order Code" Then
                        dcfColumn.Visible = False
                    End If
                Next

                For Each dcfColumn2 As DataControlField In gvInvoice.Columns
                    If dcfColumn2.HeaderText = "Delivery Note Code" Then
                        dcfColumn2.Visible = True
                    End If
                Next

            End If


        End If

        btnBrowseDN.Enabled = True
        btnSOSI.Enabled = True

        Session("hfCust") = hfCustomer.Value

    End Sub

    Protected Sub txtStampDuty_TextChanged(sender As Object, e As EventArgs) Handles txtStampDuty.TextChanged
        Try
            CountTransaction()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtDP_TextChanged(sender As Object, e As EventArgs) Handles txtDP.TextChanged
        Try
            CountTransaction()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub ddlInvoice_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlInvoice.SelectedIndexChanged, ddlInvoice.SelectedIndexChanged, ddlInvoice.SelectedIndexChanged, ddlInvoice.SelectedIndexChanged
        If ddlInvoice.SelectedValue = "Non Cash Advance" Then
            txtDP.Enabled = False
            txtDP.Text = FormatNumber(0, 2)


        Else
            txtDP.Enabled = True

        End If

        For Each dcfColumn As DataControlField In gvInvoice.Columns
            If dcfColumn.HeaderText = "Sales Order Code" Then
                dcfColumn.Visible = True
            End If
        Next

        For Each dcfColumn2 As DataControlField In gvInvoice.Columns
            If dcfColumn2.HeaderText = "Delivery Note Code" Then
                dcfColumn2.Visible = False
            End If
        Next


        DN.Visible = False
        ItemList2.Visible = False

        SO.Visible = True

        ddlPaymentTerm.SelectedValue = 1

        hfCustomer.Value = 0
        txtCustomer.Text = ""
        txtTerm.Text = ""
        txtEmail.Text = ""
        txtNPWP.Text = ""
        txtAlamat.Text = ""
        txtDescription.Text = ""
        ddlMonthVAT.SelectedValue = MonthName(Date.Now.Month, False)
        hfDN.Value = 0
        txtDNCode.Text = ""
        hfSOSI.Value = 0
        txtSOSI.Text = ""
        txtSubtotalDetail.Text = ""


        ViewState("SalesInvoice_New.dtItem") = ""
        Dim dtItem As New DataTable
        dtItem.Columns.Add("Fk_TrDeliveryNote")
        dtItem.Columns.Add("DeliveryNoteCode")
        dtItem.Columns.Add("Fk_TrSalesOrderHeader")
        dtItem.Columns.Add("SalesOrderCode")
        dtItem.Columns.Add("PoCode")
        dtItem.Columns.Add("Fk_MsItem")
        dtItem.Columns.Add("ItemParentName")
        dtItem.Columns.Add("QtySI")
        dtItem.Columns.Add("FK_MsUOM")
        dtItem.Columns.Add("UoMCode")
        dtItem.Columns.Add("Price")
        dtItem.Columns.Add("DiscountItem")
        dtItem.Columns.Add("DiscountValueItem")
        dtItem.Columns.Add("SubTotal")

        ViewState("SalesInvoice_New.dtItem") = dtItem
        dtItem.Rows.Add()
        gvItem.DataSource = dtItem
        gvItem.DataBind()




        Dim dtSource As DataTable = New DataTable()

        dtSource.Columns.Add("MonthEFaktur")
        dtSource.Columns.Add("OrderedEFaktur")
        dtSource.Columns.Add("Fk_TrDeliveryNote")
        dtSource.Columns.Add("DeliveryNoteCode")
        dtSource.Columns.Add("Fk_TrSalesOrder")
        dtSource.Columns.Add("SalesOrderCode")

        dtSource.Columns.Add("SubtotalDetail")



        Dim dr As DataRow
        dr = dtSource.NewRow()

        dr("MonthEFaktur") = ""
        dr("OrderedEFaktur") = ""
        dr("Fk_TrDeliveryNote") = ""
        dr("DeliveryNoteCode") = ""

        dr("Fk_TrSalesOrder") = ""
        dr("SalesOrderCode") = ""

        dr("SubtotalDetail") = ""

        dtSource.Rows.Add(dr)

        ViewState("dtAccount") = dtSource

        gvInvoice.DataSource = dtSource
        gvInvoice.DataBind()
        gvInvoice.Rows(0).Cells(6).Visible = False
        gvInvoice.Rows(0).Cells(7).Visible = False
        If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
            dtSource.Rows.RemoveAt(0)
        End If

        txtSubtotalHeader.Text = 0
        txtPPN.Text = 0
        txtPPNValue.Text = 0
        txtStampDuty.Text = 0
        txtDP.Text = 0
        txtGrandTotal.Text = 0
    End Sub


End Class
