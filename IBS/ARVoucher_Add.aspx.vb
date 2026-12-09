Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Public Class ARVoucher_Add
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

                            btnBrowsePlant.Attributes.Add("onclick", "javascript:return OpenPopupBranch('" & hfPlant.ClientID & "','" & txtPlant.ClientID & "')")
                            txtPlant.Attributes.Add("readonly", "readonly")

                            btnBank.Attributes.Add("onclick", "javascript:return OpenPopupBankMaxfos('" & hfBank.ClientID & "','" & txtBank.ClientID & "','" & txtAccountNo.ClientID & "')")
                            txtBank.Attributes.Add("readonly", "readonly")
                            txtAccountNo.Attributes.Add("readonly", "readonly")


                            btnPaymnetVoucher.Attributes.Add("onclick", "javascript:return OpenPopupPaymentVoucher('" & hfPV.ClientID & "','" & txtPVCode.ClientID & "')")
                            txtPVCode.Attributes.Add("readonly", "readonly")

                            btnSI.Attributes.Add("onclick", "javascript:return OpenPopupSalesInvoice('" & hfSI.ClientID & "','" & txtSI.ClientID & "','" & txtSubtotalInv.ClientID & "','" & txtEFaktur.ClientID & "')")
                            txtSI.Attributes.Add("readonly", "readonly")
                            txtSubtotalInv.Attributes.Add("readonly", "readonly")
                            txtEFaktur.Attributes.Add("readonly", "readonly")

                            btnCustomer.Attributes.Add("onclick", "javascript:return OpenPopupCustomer('" & hfCustomer.ClientID & "','" & txtCustomer.ClientID & "')")
                            txtCustomer.Attributes.Add("readonly", "readonly")

                            Dim cAuditTrail As New clsFinCon
                            cAuditTrail.PICByAR = Session("UserPK")
                            cAuditTrail.PICDateAR = Date.Now
                            cAuditTrail.PageAR = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                            cAuditTrail.DescriptionAR = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailReceivableVoucher(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            Session("PV") = ""
                            Session("ARPlant") = ""

                            txtAdminBank.Text = 0
                            txtTotalReceive.Text = 0
                            txtSubtotalAR.Text = 0
                            txtStamp.Text = 0
                            txtAdjust.Text = 0
                            txtPPN.Text = 10
                            txtPPNValue.Text = 0
                            txtTotal.Text = 0
                            txtDP.Text = 0

                            txtSubtotalAR.Enabled = True

                            CbAdjustment.Visible = False

                            DetailSI.Visible = False
                            'DPvis.Visible = False
                            'DPvis2.Visible = False
                            'Adjustvis.Visible = False
                            'Adjustvis2.Visible = False


                            'txtARDate.Text = Date.Now.ToString("dd-MMM-yyyy")
                            With ddlPaymentType
                                .Items.Add("Cash Advance")
                                .Items.Add("Cash")
                                .Items.Add("Transfer")
                                .Items.Add("Giro")
                            End With
                            'PV.Visible = False
                            'PV2.Visible = False

                            'SI.Visible = True
                            'SI2.Visible = True



                            Dim dtSource As DataTable = New DataTable()

                            dtSource.Columns.Add("Fk_TrSalesInvoiceHeader")
                            dtSource.Columns.Add("InvoiceCode")
                            dtSource.Columns.Add("EFakturAR")
                            dtSource.Columns.Add("SubtotalInvoice")
                            dtSource.Columns.Add("DescriptionSI")
                           
                            Dim dr As DataRow
                            dr = dtSource.NewRow()

                            dr("Fk_TrSalesInvoiceHeader") = ""
                            dr("InvoiceCode") = ""
                            dr("EFakturAR") = ""
                            dr("SubtotalInvoice") = ""
                            dr("DescriptionSI") = ""

                            dtSource.Rows.Add(dr)

                            ViewState("dtAccountAR") = dtSource

                            gvInvoice.DataSource = dtSource
                            gvInvoice.DataBind()
                            gvInvoice.Rows(0).Cells(4).Visible = False
                            gvInvoice.Rows(0).Cells(5).Visible = False
                            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                                dtSource.Rows.RemoveAt(0)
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


    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("ARVoucher_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtPlant.Text) Then
                strErrorMessage += "Plant Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            If hfBank.Value = "" Then
                hfBank.Value = 0
            End If

            If hfPlant.Value = "" Then
                hfPlant.Value = 0
            End If

            If hfPV.Value = "" Then
                hfPV.Value = 0
            End If
            If hfSI.Value = "" Then
                hfSI.Value = 0
            End If

            Dim cCounter As New ClsCounter

            Dim strCode As String
            cCounter.ModuleCounter = "Account Receivable Voucher"
            cCounter.FkPlant = hfPlant.Value
            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim cARVoucher As New clsFinCon
            cARVoucher.ARCode = strCode
            cARVoucher.ARDate = txtARDate.Text
            cARVoucher.ReceivableType = ddlReceivable.SelectedValue
            cARVoucher.PaymentTypeAR = ddlPaymentType.SelectedValue
            cARVoucher.FkBranchAR = hfPlant.Value
            cARVoucher.FkPaymentVoucher = hfPV.Value
            cARVoucher.FkBankAR = hfBank.Value
            cARVoucher.DocCodeAR = txtDocCode.Text
            cARVoucher.DueDateAR = txtDueDate.Text
            cARVoucher.TotalReceive = txtTotalReceive.Text
            cARVoucher.DescHeaderAR = txtDescription.Text
            cARVoucher.FkSalesInvoice = hfSI.Value

            cARVoucher.StampCharged = CbStamp.Checked
            cARVoucher.AdminCharged = CbAdmin.Checked

            cARVoucher.AdminBankAR = txtAdminBank.Text

            cARVoucher.PICPositionAR = Session("PkPosition")
            cARVoucher.PICByAR = Session("UserPK")
            cARVoucher.PICDateAR = Date.Now


            cARVoucher.AdjustCharged = CbAdjustment.Checked
            cARVoucher.SubtotalAR = txtSubtotalAR.Text
            cARVoucher.PPNAR = txtPPN.Text
            cARVoucher.PPNValueAR = txtPPNValue.Text
            cARVoucher.DownPaymentAR = txtDP.Text
            cARVoucher.GrandTotalAR = txtTotal.Text
            cARVoucher.AdjustValue = txtAdjust.Text
            cARVoucher.dtSalesInvoiceAR = ViewState("dtAccountAR")
            cARVoucher.AccNoAR = txtAccountNo.Text
            cARVoucher.EFakturAR = txtEFaktur.Text
            cARVoucher.FkCustomerAR = hfCustomer.Value
            cARVoucher.ReceiveDateAR = txtReceiveDate.Text
            cARVoucher.StampValueAR = txtStamp.Text


            If cARVoucher.CreateARVoucher(strErrorMessage) Then

                Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim con2 As New SqlConnection(constr2)
                Dim cmd2 As New SqlCommand
                con2.Open()
                cmd2.CommandType = CommandType.Text
                cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Account Receivable Voucher' and Fk_Plant = " + hfPlant.Value
                cmd2.Connection = con2
                cmd2.ExecuteNonQuery()

                con2.Close()

                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeAR = "Create New"
                cAuditTrail.PICByAR = Session("UserPK")
                cAuditTrail.PICDateAR = Date.Now
                cAuditTrail.PageAR = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionAR = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtARCode.Text
                If Not cAuditTrail.CreateActionTrailReceivableVoucher(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("ARVoucher_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub ddlReceivable_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlReceivable.SelectedIndexChanged
        If ddlReceivable.SelectedValue = 1 Then

            txtSubtotalAR.Enabled = True

            Td1.Visible = True
            hfCustomer.Visible = True
            txtCustomer.Visible = True
            btnCustomer.Visible = True
            cust.Visible = True

            hfPlant.Value = 0
            txtPlant.Text = ""
            hfPV.Value = 0
            txtPVCode.Text = ""
            hfBank.Value = 0
            txtBank.Text = ""
            txtDocCode.Text = ""
            txtDueDate.Text = ""
            txtTotalReceive.Text = 0
            txtDescription.Text = ""
            txtPPN.Text = 10
            txtPPNValue.Text = 0

            hfSI.Value = 0
            txtSI.Text = ""


            Session("PV") = ""

            btnPaymnetVoucher.Enabled = False

            PaymentType.Visible = True

            PaymentType2.Visible = True
            PaymentType3.Visible = True

            PV.Visible = False
            PV2.Visible = False


            With ddlPaymentType
                .Items.Clear()

                .Items.Add("Cash Advance")
                .Items.Add("Cash")
                .Items.Add("Transfer")
                .Items.Add("Giro")
            End With
        ElseIf ddlReceivable.SelectedValue = 2 Then

            CbAdjustment.Visible = False
            DetailSI.Visible = False
            txtSubtotalAR.Enabled = True

            Td1.Visible = False
            hfCustomer.Visible = False
            txtCustomer.Visible = False
            btnCustomer.Visible = False
            cust.Visible = False

            hfPlant.Value = 0
            txtPlant.Text = ""
            hfPV.Value = 0
            txtPVCode.Text = ""
            hfBank.Value = 0
            txtBank.Text = ""
            txtDocCode.Text = ""
            txtDueDate.Text = ""
            txtTotalReceive.Text = 0
            txtDescription.Text = ""

            txtPPN.Text = 0
            txtPPNValue.Text = 0

            hfSI.Value = 0
            txtSI.Text = ""


            Session("PV") = "Petty Cash"
            btnPaymnetVoucher.Enabled = True

            PaymentType.Visible = True

            PaymentType2.Visible = True
            PaymentType3.Visible = True

            PV.Visible = True
            PV2.Visible = True

            With ddlPaymentType
                .Items.Clear()


                .Items.Add("Petty Cash")
                .Items.Add("Cash Loan")
            End With
        ElseIf ddlReceivable.SelectedValue = 3 Then

            CbAdjustment.Visible = False
            DetailSI.Visible = False
            txtSubtotalAR.Enabled = True


            Td1.Visible = False
            hfCustomer.Visible = False
            txtCustomer.Visible = False
            btnCustomer.Visible = False
            cust.Visible = False

            hfPlant.Value = 0
            txtPlant.Text = ""
            hfPV.Value = 0
            txtPVCode.Text = ""
            hfBank.Value = 0
            txtBank.Text = ""
            txtDocCode.Text = ""
            txtDueDate.Text = ""
            txtTotalReceive.Text = 0
            txtDescription.Text = ""

            txtPPN.Text = 0
            txtPPNValue.Text = 0

            hfSI.Value = 0
            txtSI.Text = ""


            Session("PV") = ""
            btnPaymnetVoucher.Enabled = False

            PaymentType.Visible = True

            PaymentType2.Visible = True
            PaymentType3.Visible = True

            PV.Visible = False
            PV2.Visible = False

            With ddlPaymentType
                .Items.Clear()


                .Items.Add("Bunga Bank")
                '.Items.Add("Pajak Atas Bunga Bank")
                '.Items.Add("Biaya Admin Bank")
            End With
        ElseIf ddlReceivable.SelectedValue = 4 Then

            CbAdjustment.Visible = False
            DetailSI.Visible = False
            txtSubtotalAR.Enabled = True

            Td1.Visible = False
            hfCustomer.Visible = False
            txtCustomer.Visible = False
            btnCustomer.Visible = False
            cust.Visible = False

            hfPlant.Value = 0
            txtPlant.Text = ""
            hfPV.Value = 0
            txtPVCode.Text = ""
            hfBank.Value = 0
            txtBank.Text = ""
            txtDocCode.Text = ""
            txtDueDate.Text = ""
            txtTotalReceive.Text = 0
            txtDescription.Text = ""

            txtPPN.Text = 0
            txtPPNValue.Text = 0

            hfSI.Value = 0
            txtSI.Text = ""


            Session("PV") = ""
            btnPaymnetVoucher.Enabled = False

            PaymentType.Visible = False
            PaymentType2.Visible = False
            PaymentType3.Visible = False

            PV.Visible = False
            PV2.Visible = False
        End If


        CbAdmin.Checked = False
        CbStamp.Checked = False
        txtAdminBank.Text = 0
        txtSubtotalAR.Text = 0
        txtTotal.Text = 0
        txtDP.Text = 0
        txtAdjust.Text = 0

    End Sub

    Protected Sub ddlPaymentType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlPaymentType.SelectedIndexChanged
        If ddlPaymentType.SelectedValue = "Petty Cash" Then
            Session("PV") = "Petty Cash"
        ElseIf ddlPaymentType.SelectedValue = "Cash Loan" Then
            Session("PV") = "Cash Loan"
        End If

        btnPaymnetVoucher.Enabled = True

        If ddlReceivable.SelectedValue = 1 Then
            If ddlPaymentType.SelectedValue <> "Cash Advance" Then
                DetailSI.Visible = True
                txtSubtotalAR.Enabled = False

                CbAdjustment.Visible = True
            Else
                DetailSI.Visible = False
                txtSubtotalAR.Enabled = True

                CbAdjustment.Visible = False
            End If

            txtPPN.Text = 10

        Else

            DetailSI.Visible = False
            CbAdjustment.Visible = False
            txtPPN.Text = 0
        End If

        txtSubtotalAR.Text = FormatNumber(0, 2)
        txtStamp.Text = FormatNumber(0, 2)
        txtAdminBank.Text = FormatNumber(0, 2)
        txtPPNValue.Text = FormatNumber(0, 2)
        txtDP.Text = FormatNumber(0, 2)
        txtTotal.Text = FormatNumber(0, 2)
        txtAdjust.Text = FormatNumber(0, 2)
        txtTotalReceive.Text = FormatNumber(0, 2)

        Dim dtSource As DataTable = New DataTable()

        dtSource.Columns.Add("Fk_TrSalesInvoiceHeader")
        dtSource.Columns.Add("InvoiceCode")
        dtSource.Columns.Add("EFakturAR")
        dtSource.Columns.Add("SubtotalInvoice")
        dtSource.Columns.Add("DescriptionSI")

        Dim dr As DataRow
        dr = dtSource.NewRow()

        dr("Fk_TrSalesInvoiceHeader") = ""
        dr("InvoiceCode") = ""
        dr("EFakturAR") = ""
        dr("SubtotalInvoice") = ""
        dr("DescriptionSI") = ""

        dtSource.Rows.Add(dr)

        ViewState("dtAccountAR") = dtSource

        gvInvoice.DataSource = dtSource
        gvInvoice.DataBind()
        gvInvoice.Rows(0).Cells(4).Visible = False
        gvInvoice.Rows(0).Cells(5).Visible = False
        If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
            dtSource.Rows.RemoveAt(0)
        End If

    End Sub

    Protected Sub txtTotalReceive_TextChanged(sender As Object, e As EventArgs) Handles txtTotalReceive.TextChanged
        txtTotalReceive.Text = FormatNumber(txtTotalReceive.Text, 2)
    End Sub

    'Protected Sub txtPlant_TextChanged(sender As Object, e As EventArgs) Handles txtPlant.TextChanged
    '    Session("ARPlant") = hfPlant.Value
    '    btnSI.Enabled = True

    'End Sub







    Protected Sub btnAddDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAddDetail.Click
        Try
            strErrorMessage = ""
            'If String.IsNullOrEmpty(txtVAT.Text) Then
            '    strErrorMessage += "VAT Code Must Be Generated.<br />"
            'End If

            If String.IsNullOrEmpty(txtSI.Text) Then
                strErrorMessage += "SI Code Must Be Filled In.<br />"
            End If


            If hfSI.Value = "" Then
                hfSI.Value = 0
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtAccountAR")


            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If hfSI.Value = dtHeader.Rows(i).Item("Fk_TrSalesInvoiceHeader").ToString Then 'And hfPPName.Value = dtHeader.Rows(i).Item("FK_MsPurchasePart").ToString Then
                    Throw New Exception("Sales Invoice Code Already Selected.")
                End If
            Next







            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If dtHeader.Rows(i).Item("Fk_TrSalesInvoiceHeader").ToString = hfSI.Value Then
                    If dtHeader.Rows(i).Item("InvoiceCode").ToString = txtSI.Text Then
                        If dtHeader.Rows(i).Item("EFakturAR").ToString = txtEFaktur.Text Then
                            If dtHeader.Rows(i).Item("SubtotalInvoice").ToString = txtSubtotalInv.Text Then
                                If dtHeader.Rows(i).Item("DescriptionSI").ToString = txtDescSI.Text Then

                                    Throw New Exception(strErrorMessage)
                                End If
                            End If
                        End If
                    End If
                    End If

            Next



            Dim dr As DataRow
                dr = dtHeader.NewRow()
            dr("Fk_TrSalesInvoiceHeader") = hfSI.Value
            dr("InvoiceCode") = txtSI.Text
            dr("EFakturAR") = txtEFaktur.Text
            dr("SubtotalInvoice") = txtSubtotalInv.Text
            dr("DescriptionSI") = txtDescSI.Text

            dtHeader.Rows.Add(dr)


            hfSI.Value = 0
            txtSI.Text = ""
            txtEFaktur.Text = ""
            txtSubtotalInv.Text = ""
            txtDescSI.Text = ""


            If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
                    dtHeader.Rows.RemoveAt(0)
                End If

            ViewState("dtAccountAR") = dtHeader
            gvInvoice.DataSource = dtHeader
            gvInvoice.DataBind()


            Dim SubTotal As Decimal = 0
            For i As Integer = 0 To dtHeader.Rows.Count - 1
                SubTotal = SubTotal + dtHeader.Rows(i).Item("SubtotalInvoice")

            Next
            txtSubtotalAR.Text = FormatNumber(SubTotal, 2)


            Dim stamp As Decimal = 0
            Dim dp As Decimal = 0
            For i As Integer = 0 To dtHeader.Rows.Count - 1
                Dim cSalesInvoice As New clsFinCon
                cSalesInvoice.PkSalesInvoice = dtHeader.Rows(i).Item("Fk_TrSalesInvoiceHeader")

                If cSalesInvoice.RetrieveSalesInvoicebypk(strErrorMessage) Then
                    stamp = stamp + CDec(cSalesInvoice.StampDuty)
                    dp = dp + CDec(cSalesInvoice.DownPayment)
                End If

            Next
            txtStamp.Text = FormatNumber(stamp, 2)
            txtDP.Text = FormatNumber(dp, 2)

            CountTransaction()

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
            dtHeader = ViewState("dtAccountAR")
            Dim FkSI As String = dtHeader.Rows(e.RowIndex).Item("Fk_TrSalesInvoiceHeader")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("dtAccountAR") = dtHeader

                gvInvoice.DataSource = dtHeader
                gvInvoice.DataBind()
                gvInvoice.Rows(0).Cells(4).Visible = False
                gvInvoice.Rows(0).Cells(5).Visible = False
            Else

                ViewState("dtAccount") = dtHeader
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
            dtHeader = ViewState("dtAccountAR")
            gvInvoice.DataSource = dtHeader
            gvInvoice.DataBind()
            Dim RefNo1 As HiddenField = gvInvoice.Rows(gvInvoice.EditIndex).FindControl("hfSICode")


            If dtHeader.Rows.Count >= 1 Then
                    For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("Fk_TrSalesInvoiceHeader") = RefNo1.Value) Then
                        hfSI.Value = dtHeader.Rows(i).Item("Fk_TrSalesInvoiceHeader")
                        txtSI.Text = dtHeader.Rows(i).Item("InvoiceCode")
                        txtEFaktur.Text = dtHeader.Rows(i).Item("EFakturAR")
                        txtSubtotalInv.Text = dtHeader.Rows(i).Item("SubtotalInvoice")
                        txtDescSI.Text = dtHeader.Rows(i).Item("DescriptionSI")

                        dtHeader.Rows.Remove(dtHeader.Rows(i))
                        Exit For
                    End If
                Next
                End If


            gvInvoice.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtHeader.NewRow()

                dr("Fk_TrSalesInvoiceHeader") = ""
                dr("InvoiceCode") = ""
                dr("EFakturAR") = ""
                dr("SubtotalInvoice") = ""
                dr("DescriptionSI") = ""

                dtHeader.Rows.Add(dr)

                ViewState("dtAccountAR") = dtHeader

                gvInvoice.DataSource = dtHeader
                gvInvoice.DataBind()
                gvInvoice.Rows(0).Cells(4).Visible = False
                gvInvoice.Rows(0).Cells(5).Visible = False
            Else
                ViewState("dtAccountAR") = dtHeader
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

    Protected Sub txtCustomer_TextChanged(sender As Object, e As EventArgs) Handles txtCustomer.TextChanged
        Session("ARPlant") = hfCustomer.Value
        btnSI.Enabled = True
    End Sub

    Protected Sub CbAdjustment_CheckedChanged(sender As Object, e As EventArgs) Handles CbAdjustment.CheckedChanged
        If CbAdjustment.Checked = True Then
            txtAdjust.Enabled = True
        Else
            txtAdjust.Enabled = False
        End If
    End Sub

    Protected Sub txtAdjust_TextChanged(sender As Object, e As EventArgs) Handles txtAdjust.TextChanged
        txtAdjust.Text = FormatNumber(txtAdjust.Text, 2)
        txtTotalReceive.Text = FormatNumber(txtAdjust.Text, 2)
    End Sub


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

            Dim AdminBank As Decimal = 0

            If String.IsNullOrEmpty(txtPPN.Text) Then txtPPN.Text = "0"
            If String.IsNullOrEmpty(txtStamp.Text) Then txtStamp.Text = "0"
            If String.IsNullOrEmpty(txtDP.Text) Then txtDP.Text = "0"
            If String.IsNullOrEmpty(txtSubtotalAR.Text) Then txtSubtotalAR.Text = "0"
            If String.IsNullOrEmpty(txtAdminBank.Text) Then txtAdminBank.Text = "0"



            subtotal = txtSubtotalAR.Text
            PPN = txtPPN.Text
            StampDuty = txtStamp.Text
            DP = txtDP.Text
            AdminBank = txtAdminBank.Text

            PPNValue = (subtotal) * (PPN / 100)
            txtPPNValue.Text = FormatNumber(PPNValue, 2)
            txtStamp.Text = FormatNumber(StampDuty, 2)
            txtDP.Text = FormatNumber(DP, 2)
            txtAdminBank.Text = FormatNumber(AdminBank, 2)


            If CbStamp.Checked = True And CbAdmin.Checked = True Then
                txtTotal.Text = FormatNumber((subtotal) + PPNValue + StampDuty + AdminBank - DP, 2)
            ElseIf CbStamp.Checked = False And CbAdmin.Checked = True Then
                txtTotal.Text = FormatNumber((subtotal) + PPNValue + AdminBank - DP, 2)
            ElseIf CbStamp.Checked = True And CbAdmin.Checked = False Then
                txtTotal.Text = FormatNumber((subtotal) + PPNValue + StampDuty - DP, 2)
            ElseIf CbStamp.Checked = False And CbAdmin.Checked = False Then
                txtTotal.Text = FormatNumber((subtotal) + PPNValue - DP, 2)
            End If


            txtTotalReceive.Text = txtTotal.Text

            txtTotalReceive.Text = FormatNumber(txtTotalReceive.Text, 2)

        Catch ex As Exception
            Throw
        End Try
    End Sub

    Protected Sub CbStamp_CheckedChanged(sender As Object, e As EventArgs) Handles CbStamp.CheckedChanged
        If CbStamp.Checked = True Then
            stampvis.Visible = True
            stampvis2.Visible = True
        Else
            stampvis.Visible = False
            stampvis2.Visible = False

        End If
        CountTransaction()

    End Sub

    Protected Sub CbAdmin_CheckedChanged(sender As Object, e As EventArgs) Handles CbAdmin.CheckedChanged
        CountTransaction()
    End Sub

    Protected Sub txtStamp_TextChanged(sender As Object, e As EventArgs) Handles txtStamp.TextChanged
        CountTransaction()
        txtStamp.Text = FormatNumber(txtStamp.Text, 2)
    End Sub

    Protected Sub txtAdminBank_TextChanged(sender As Object, e As EventArgs) Handles txtAdminBank.TextChanged
        CountTransaction()
        txtAdminBank.Text = FormatNumber(txtAdminBank.Text, 2)
    End Sub

    Protected Sub txtSubtotalAR_TextChanged(sender As Object, e As EventArgs) Handles txtSubtotalAR.TextChanged
        CountTransaction()
        txtSubtotalAR.Text = FormatNumber(txtSubtotalAR.Text, 2)
    End Sub
End Class