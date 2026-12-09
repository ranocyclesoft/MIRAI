Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Public Class PaymentVoucher_Edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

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

                            btnSupplier.Attributes.Add("onclick", "javascript:return OpenPopupSupplier('" & hfSupplier.ClientID & "','" & txtSupplier.ClientID & "')")
                            txtSupplier.Attributes.Add("readonly", "readonly")

                            btnBrowseVR.Attributes.Add("onclick", "javascript:return OpenPopupVRD('" & hfVR.ClientID & "','" & txtVRCode.ClientID & "','" & txtInvCode.ClientID & "','" & txtInvDate.ClientID & "','" & txtDueDate.ClientID & "','" & txtTotalDetail.ClientID & "','" & hfVRDetail.ClientID & "')")
                            txtVRCode.Attributes.Add("readonly", "readonly")

                            btnBank.Attributes.Add("onclick", "javascript:return OpenPopupSupplierBank('" & hfBank.ClientID & "','" & txtBank.ClientID & "','" & txtAccNo.ClientID & "','" & txtReceiptBy.ClientID & "')")
                            txtBank.Attributes.Add("readonly", "readonly")


                            'btnNIK.Attributes.Add("onclick", "javascript:return OpenPopupEmployeeNew('" & hfNIk.ClientID & "','" & txtNIK.ClientID & "','" & txtEmp.ClientID & "')")
                            'txtNIK.Attributes.Add("readonly", "readonly")
                            'txtEmp.Attributes.Add("readonly", "readonly")

                            btnRequest.Attributes.Add("onclick", "javascript:return OpenPopupEmployeeNew('" & hfRequest.ClientID & "','" & txtRequest.ClientID & "')")
                            txtRequest.Attributes.Add("readonly", "readonly")
                            'txtAccNo.Attributes.Add("readonly", "readonly")

                            'btnCOA.Attributes.Add("onclick", "javascript:return OpenPopupCOAPlant('" & hfCOA.ClientID & "','" & txtCOAName.ClientID & "')")
                            'txtCOA.Attributes.Add("readonly", "readonly")


                            btnBankAll.Attributes.Add("onclick", "javascript:return OpenPopupBank('" & hfBankAll.ClientID & "','" & txtBankAll.ClientID & "')")
                            txtBankAll.Attributes.Add("readonly", "readonly")

                            btnBankCL.Attributes.Add("onclick", "javascript:return OpenPopupBank('" & hfBankCL.ClientID & "','" & txtBankCL.ClientID & "')")
                            txtBankCL.Attributes.Add("readonly", "readonly")

                            btnBankSalary.Attributes.Add("onclick", "javascript:return OpenPopupBank('" & hfBankSalary.ClientID & "','" & txtBankSalary.ClientID & "')")
                            txtBankSalary.Attributes.Add("readonly", "readonly")


                            btnCashLoan.Attributes.Add("onclick", "javascript:return OpenPopupCashLoan('" & hfCashLoan.ClientID & "','" & txtCashLoan.ClientID & "','" & txtDocDateCL.ClientID & "','" & txtTotalCL.ClientID & "')")
                            txtCashLoan.Attributes.Add("readonly", "readonly")
                            txtDocDateCL.Attributes.Add("readonly", "readonly")
                            txtTotalCL.Attributes.Add("readonly", "readonly")


                            btnSalary.Attributes.Add("onclick", "javascript:return OpenPopupSalaryPayment('" & hfSalary.ClientID & "','" & txtSalary.ClientID & "','" & txtDocDateSalary.ClientID & "','" & txtTotalSalary.ClientID & "')")
                            txtSalary.Attributes.Add("readonly", "readonly")
                            txtDocDateSalary.Attributes.Add("readonly", "readonly")
                            txtTotalSalary.Attributes.Add("readonly", "readonly")

                            Session("FkSupplierPV") = 0
                            Session("FkSupplierVRD") = 0

                            txtPlant.Enabled = False
                            ddlPayment.Enabled = False
                            ddlPaymentType.Enabled = False

                            If String.IsNullOrEmpty(Session("PaymentVoucherEdit.Code")) Then
                                Response.Redirect("PaymentVoucher_View.aspx")
                            End If

                            Dim PkId As String = Session("PaymentVoucherEdit.Code")

                            Dim cPaymentVoucher As New clsFinCon
                            cPaymentVoucher.PkPaymentVoucher = PkId
                            If cPaymentVoucher.RetrievePaymentVoucherbypk(strErrorMessage) Then
                                txtPVCode.Text = cPaymentVoucher.PVCode
                                txtPVDate.Text = cPaymentVoucher.PVDate.ToString("dd-MMM-yyyy")
                                ddlPayment.SelectedValue = cPaymentVoucher.Payment
                                ddlPaymentType.SelectedValue = cPaymentVoucher.PaymentTypePV
                                hfPlant.Value = cPaymentVoucher.FkBranchPV
                                txtPlant.Text = cPaymentVoucher.BranchCodePV
                                hfSupplier.Value = cPaymentVoucher.FkSupplierPV
                                txtSupplier.Text = cPaymentVoucher.SupplierNamePV
                                txtDescription.Text = cPaymentVoucher.DescHeaderPV.Replace("[newline]", Environment.NewLine)


                                Session("FkSupplierPV") = hfSupplier.Value
                                Session("FkSupplierVRD") = hfSupplier.Value

                                If ddlPayment.SelectedValue = 1 Then
                                    CashLoanPayment.Visible = False
                                    SalaryPayment.Visible = False
                                    VendorPaymentTransfer.Visible = False
                                    VendorPaymentCash.Visible = True
                                    DetailSI.Visible = True
                                    Supplier1.Visible = True
                                    Supplier2.Visible = True

                                    ddlPaymentType.Enabled = True

                                ElseIf ddlPayment.SelectedValue = 2 Then
                                    CashLoanPayment.Visible = True
                                    SalaryPayment.Visible = False
                                    VendorPaymentTransfer.Visible = False
                                    VendorPaymentCash.Visible = False

                                    ddlPaymentType.Enabled = False
                                    DetailSI.Visible = False
                                    Supplier1.Visible = False
                                    Supplier2.Visible = False


                                ElseIf ddlPayment.SelectedValue = 3 Then
                                    CashLoanPayment.Visible = False
                                    SalaryPayment.Visible = True
                                    VendorPaymentTransfer.Visible = False
                                    VendorPaymentCash.Visible = False

                                    ddlPaymentType.Enabled = False
                                    DetailSI.Visible = False
                                    Supplier1.Visible = False
                                    Supplier2.Visible = False


                                End If


                                If ddlPayment.SelectedValue = 1 And ddlPaymentType.SelectedValue = 1 Then
                                    VendorPaymentCash.Visible = True
                                    VendorPaymentTransfer.Visible = False

                                ElseIf ddlPayment.SelectedValue = 1 And ddlPaymentType.SelectedValue = 4 Then
                                    VendorPaymentCash.Visible = True
                                    VendorPaymentTransfer.Visible = False


                                ElseIf ddlPayment.SelectedValue = 1 And (ddlPaymentType.SelectedValue <> 4 Or ddlPaymentType.SelectedValue <> 1) Then
                                    VendorPaymentCash.Visible = False
                                    VendorPaymentTransfer.Visible = True


                                    If ddlPaymentType.SelectedValue = 2 Then
                                        BankSupplier.Visible = True

                                        ReqPettyCash.Visible = False
                                    ElseIf ddlPaymentType.SelectedValue = 5 Then

                                        ReqPettyCash.Visible = True
                                        BankSupplier.Visible = False
                                    End If

                                End If



                                If ddlPayment.SelectedValue = 2 And ddlPaymentType.SelectedValue = 2 Then
                                    CashLoanPayment.Visible = True

                                ElseIf ddlPayment.SelectedValue = 2 And ddlPaymentType.SelectedValue <> 2 Then
                                    VendorPaymentCash.Visible = False
                                    VendorPaymentTransfer.Visible = False
                                    CashLoanPayment.Visible = False
                                    SalaryPayment.Visible = False

                                End If



                                If ddlPayment.SelectedValue = 3 And ddlPaymentType.SelectedValue = 2 Then
                                    SalaryPayment.Visible = True

                                ElseIf ddlPayment.SelectedValue = 3 And ddlPaymentType.SelectedValue <> 2 Then
                                    VendorPaymentCash.Visible = False
                                    VendorPaymentTransfer.Visible = False
                                    CashLoanPayment.Visible = False
                                    SalaryPayment.Visible = False


                                End If



                                txtDocCode.Text = cPaymentVoucher.DocCode
                                hfRequest.Value = cPaymentVoucher.FkRequest
                                txtRequest.Text = cPaymentVoucher.EmpName
                                hfBankAll.Value = cPaymentVoucher.FkBankPVAll
                                txtBankAll.Text = cPaymentVoucher.BankNameAll
                                hfBank.Value = cPaymentVoucher.FkBankPV
                                txtBank.Text = cPaymentVoucher.BankNamePV
                                txtAdminBank.Text = cPaymentVoucher.AdminBank
                                txtAccNo.Text = cPaymentVoucher.AccNoPV
                                txtReceiptBy.Text = cPaymentVoucher.ReceiptBy
                                txtDocDate.Text = cPaymentVoucher.DocDate
                                txtTotalPayment.Text = cPaymentVoucher.TotalPayment


                                txtDocCodeCash.Text = cPaymentVoucher.DocCodeCash
                                txtNameCash.Text = cPaymentVoucher.NameCash
                                txtDateCash.Text = cPaymentVoucher.DateCash
                                txtTotalCash.Text = cPaymentVoucher.TotalCash

                                txtDocCLCode.Text = cPaymentVoucher.DocCodeCL
                                hfCashLoan.Value = cPaymentVoucher.FkCashLoanPayment
                                txtCashLoan.Text = cPaymentVoucher.CashBondNo
                                hfBankCL.Value = cPaymentVoucher.FkBankCL
                                txtBankCL.Text = cPaymentVoucher.BankNameCL
                                txtAccNoCL.Text = cPaymentVoucher.AccNoCL
                                txtAccNameCL.Text = cPaymentVoucher.AccNameCL
                                txtDocDateCL.Text = cPaymentVoucher.DocDateCL
                                txtTotalCL.Text = cPaymentVoucher.TotalCL

                                txtDocCodeSalary.Text = cPaymentVoucher.DocCodeSalary
                                hfSalary.Value = cPaymentVoucher.FkSalaryPayment
                                txtSalary.Text = cPaymentVoucher.SalaryCode
                                hfBankSalary.Value = cPaymentVoucher.FkBankSalary
                                txtBankSalary.Text = cPaymentVoucher.BankSalary
                                txtAccNoSalary.Text = cPaymentVoucher.AccNoSalary
                                txtAccNameSalary.Text = cPaymentVoucher.AccNameSalary
                                txtDocDateSalary.Text = cPaymentVoucher.DocDateSalary
                                txtTotalSalary.Text = cPaymentVoucher.TotalSalary


                                Dim dsDataDetail As New DataTable
                                If cPaymentVoucher.RetrievePaymentVoucherDetail(dsDataDetail, strErrorMessage) Then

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
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsFinCon
                            cAuditTrail.PICByPV = Session("UserPK")
                            cAuditTrail.PICDatePV = Date.Now
                            cAuditTrail.PagePV = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionPV = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailPaymentVoucher(strErrorMessage) Then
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
            If String.IsNullOrEmpty(txtVRCode.Text) Then
                strErrorMessage += "Invoice Vendor Receive Code Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtAccount")

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If hfVR.Value = dtHeader.Rows(i).Item("Fk_TrVendorReceivedHeader").ToString And hfVRDetail.Value = dtHeader.Rows(i).Item("Pk_TrPaymentVoucherDetail").ToString Then
                    Throw New Exception("Vendor Receive Code And Invoice Code Already Selected.")
                End If
            Next

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If dtHeader.Rows(i).Item("Fk_TrVendorReceivedHeader").ToString = hfVR.Value Then
                    If dtHeader.Rows(i).Item("VendorReceivedCode").ToString = txtVRCode.Text Then
                        If dtHeader.Rows(i).Item("Pk_TrPaymentVoucherDetail").ToString = hfVRDetail.Value Then
                            If dtHeader.Rows(i).Item("InvoiceCode").ToString = txtInvCode.Text Then
                                If dtHeader.Rows(i).Item("InvoiceDate").ToString = txtInvDate.Text Then
                                    If dtHeader.Rows(i).Item("DueDate").ToString = txtDueDate.Text Then
                                        If dtHeader.Rows(i).Item("TotalAmount").ToString = txtTotalDetail.Text Then
                                            Throw New Exception(strErrorMessage)
                                        End If
                                    End If
                                End If
                            End If
                        End If
                    End If
                End If

            Next

            Dim dr As DataRow
            dr = dtHeader.NewRow()
            dr("Fk_TrVendorReceivedHeader") = hfVR.Value
            dr("VendorReceivedCode") = txtVRCode.Text
            dr("Pk_TrPaymentVoucherDetail") = hfVRDetail.Value
            dr("InvoiceCode") = txtInvCode.Text

            dr("InvoiceDate") = txtInvDate.Text

            dr("DueDate") = txtDueDate.Text
            dr("TotalAmount") = txtTotalDetail.Text


            dtHeader.Rows.Add(dr)

            hfVR.Value = ""
            txtVRCode.Text = ""
            hfVRDetail.Value = ""
            txtInvCode.Text = ""
            txtInvDate.Text = ""
            txtDueDate.Text = ""
            txtTotalDetail.Text = ""



            If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
                dtHeader.Rows.RemoveAt(0)
            End If

            ViewState("dtAccount") = dtHeader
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
    'Protected Sub gvPetty_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvPetty.RowDataBound
    '    Try
    '        If e.Row.RowType = DataControlRowType.Footer Then

    '        End If
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub



    Protected Sub gvInvoice_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvInvoice.RowDeleting
        Try
            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtAccount")
            Dim FkPaymentVoucher As String = dtHeader.Rows(e.RowIndex).Item("Fk_TrVendorReceivedHeader")
            Dim FkPurchasePart As String = dtHeader.Rows(e.RowIndex).Item("Pk_TrPaymentVoucherDetail")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("dtAccount") = dtHeader

                gvInvoice.DataSource = dtHeader
                gvInvoice.DataBind()
                gvInvoice.Rows(0).Cells(6).Visible = False
                gvInvoice.Rows(0).Cells(7).Visible = False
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

    'Protected Sub gvPetty_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvPetty.RowDeleting
    '    Try
    '        Dim dtHeader As New DataTable
    '        dtHeader = ViewState("dtPetty")
    '        Dim FkEmployee As String = dtHeader.Rows(e.RowIndex).Item("Fk_MsEmployee")


    '        dtHeader.Rows.RemoveAt(e.RowIndex)

    '        If dtHeader.Rows.Count = 0 Then
    '            dtHeader.Rows.Add()

    '            ViewState("dtPetty") = dtHeader

    '            gvPetty.DataSource = dtHeader
    '            gvPetty.DataBind()
    '            gvPetty.Rows(0).Cells(8).Visible = False
    '            gvPetty.Rows(0).Cells(9).Visible = False
    '        Else
    '            ViewState("dtPetty") = dtHeader
    '            gvPetty.DataSource = dtHeader
    '            gvPetty.DataBind()
    '        End If



    '    Catch ex As Exception
    '        Me.cvErrorMessage.IsValid = False
    '        Me.cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub



    Protected Sub gvInvoice_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvInvoice.RowEditing
        Try
            gvInvoice.EditIndex = e.NewEditIndex
            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtAccount")
            gvInvoice.DataSource = dtHeader
            gvInvoice.DataBind()
            Dim RefNo1 As HiddenField = gvInvoice.Rows(gvInvoice.EditIndex).FindControl("hfVRCode")
            Dim RefNo2 As HiddenField = gvInvoice.Rows(gvInvoice.EditIndex).FindControl("hfVRCodeDetail")
            'Dim RefNo3 As Label = gvInvoice.Rows(gvInvoice.EditIndex).FindControl("lblQuantity")
            'Dim RefNo4 As Label = gvInvoice.Rows(gvInvoice.EditIndex).FindControl("lblNeededDate")
            'Dim RefNo5 As Label = gvInvoice.Rows(gvInvoice.EditIndex).FindControl("lblDescriptionDetail")
            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("Fk_TrVendorReceivedHeader") = RefNo1.Value And dtHeader.Rows(i).Item("Pk_TrPaymentVoucherDetail") = RefNo2.Value) Then
                        hfVR.Value = dtHeader.Rows(i).Item("Fk_TrVendorReceivedHeader")
                        txtVRCode.Text = dtHeader.Rows(i).Item("VendorReceivedCode")
                        hfVRDetail.Value = dtHeader.Rows(i).Item("Pk_TrPaymentVoucherDetail")
                        txtInvCode.Text = dtHeader.Rows(i).Item("InvoiceCode")
                        txtInvDate.Text = dtHeader.Rows(i).Item("InvoiceDate")
                        txtDueDate.Text = dtHeader.Rows(i).Item("DueDate")
                        txtTotalDetail.Text = dtHeader.Rows(i).Item("TotalAmount")

                        dtHeader.Rows.Remove(dtHeader.Rows(i))
                        Exit For
                    End If
                Next
            End If


            gvInvoice.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtHeader.NewRow()

                dr("Fk_TrVendorReceivedHeader") = ""
                dr("VendorReceivedCode") = ""
                dr("Pk_TrPaymentVoucherDetail") = ""
                dr("InvoiceCode") = ""

                dr("InvoiceDate") = ""
                dr("DueDate") = ""
                dr("TotalAmount") = ""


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

    'Protected Sub gvPetty_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvPetty.RowEditing
    '    Try
    '        gvPetty.EditIndex = e.NewEditIndex
    '        Dim dtHeader As New DataTable
    '        dtHeader = ViewState("dtPetty")
    '        gvPetty.DataSource = dtHeader
    '        gvPetty.DataBind()
    '        Dim RefNo1 As HiddenField = gvPetty.Rows(gvPetty.EditIndex).FindControl("hfEmpDetail")
    '        'Dim RefNo2 As HiddenField = gvPetty.Rows(gvPetty.EditIndex).FindControl("hfVRCodeDetail")
    '        'Dim RefNo3 As Label = gvPetty.Rows(gvPetty.EditIndex).FindControl("lblQuantity")
    '        'Dim RefNo4 As Label = gvPetty.Rows(gvPetty.EditIndex).FindControl("lblNeededDate")
    '        'Dim RefNo5 As Label = gvPetty.Rows(gvPetty.EditIndex).FindControl("lblDescriptionDetail")
    '        If dtHeader.Rows.Count >= 1 Then
    '            For i As Integer = 0 To dtHeader.Rows.Count - 1
    '                If (dtHeader.Rows(i).Item("Fk_MsEmployee") = RefNo1.Value) Then
    '                    hfNIk.Value = dtHeader.Rows(i).Item("Fk_MsEmployee")
    '                    txtNIK.Text = dtHeader.Rows(i).Item("EmployeeCode")
    '                    txtEmp.Text = dtHeader.Rows(i).Item("EmployeeName")
    '                    hfDept.Value = dtHeader.Rows(i).Item("Fk_MsDepartment")
    '                    txtDepartment.Text = dtHeader.Rows(i).Item("DepartmentName")
    '                    hfCOA.Value = dtHeader.Rows(i).Item("Fk_MsCOA")
    '                    txtCOA.Text = dtHeader.Rows(i).Item("COACode")
    '                    txtCOAName.Text = dtHeader.Rows(i).Item("COAName")
    '                    txtDebet.Text = dtHeader.Rows(i).Item("Debet")
    '                    txtDescPetty.Text = dtHeader.Rows(i).Item("DescriptionPetty")

    '                    dtHeader.Rows.Remove(dtHeader.Rows(i))
    '                    Exit For
    '                End If
    '            Next
    '        End If


    '        gvPetty.EditIndex = -1
    '        If dtHeader.Rows.Count = 0 Then
    '            Dim dr As DataRow
    '            dr = dtHeader.NewRow()

    '            dr("Fk_MsEmployee") = ""
    '            dr("EmployeeCode") = ""
    '            dr("EmployeeName") = ""
    '            dr("Fk_MsDepartment") = ""

    '            dr("DepartmentName") = ""
    '            dr("Fk_MsCOA") = ""
    '            dr("COACode") = ""
    '            dr("COAName") = ""
    '            dr("Debet") = ""
    '            dr("DescriptionPetty") = ""


    '            dtHeader.Rows.Add(dr)

    '            ViewState("dtPetty") = dtHeader

    '            gvPetty.DataSource = dtHeader
    '            gvPetty.DataBind()
    '            gvPetty.Rows(0).Cells(8).Visible = False
    '            gvPetty.Rows(0).Cells(9).Visible = False
    '        Else
    '            ViewState("dtPetty") = dtHeader
    '            gvPetty.DataSource = dtHeader
    '            gvPetty.DataBind()
    '            gvPetty.Rows(0).Cells(8).Visible = False
    '            gvPetty.Rows(0).Cells(9).Visible = False
    '        End If


    '    Catch ex As Exception
    '        gvPetty.EditIndex = -1
    '        Me.cvErrorMessage.IsValid = False
    '        Me.cvErrorMessage.ErrorMessage = ex.Message

    '    End Try
    'End Sub


    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("PaymentVoucher_View.aspx")
    End Sub

    Protected Sub txtSupplier_TextChanged(sender As Object, e As EventArgs) Handles txtSupplier.TextChanged
        Session("FkSupplierPV") = hfSupplier.Value
        Session("FkSupplierVRD") = hfSupplier.Value
        btnBank.Enabled = True
        btnBrowseVR.Enabled = True
    End Sub

    Protected Sub ddlPaymentType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlPaymentType.SelectedIndexChanged

        If ddlPayment.SelectedValue = 1 And ddlPaymentType.SelectedValue = 1 Then
            VendorPaymentCash.Visible = True
            VendorPaymentTransfer.Visible = False



            ViewState("dtAccount") = ""
            Dim dtSource As DataTable = New DataTable()

            dtSource.Columns.Add("Fk_TrVendorReceivedHeader")

            dtSource.Columns.Add("Pk_TrPaymentVoucherDetail")
            dtSource.Columns.Add("VendorReceivedCode")
            dtSource.Columns.Add("InvoiceCode")
            dtSource.Columns.Add("InvoiceDate")

            dtSource.Columns.Add("DueDate")

            dtSource.Columns.Add("TotalAmount")




            Dim dr As DataRow
            dr = dtSource.NewRow()

            dr("Fk_TrVendorReceivedHeader") = ""
            dr("Pk_TrPaymentVoucherDetail") = ""
            dr("VendorReceivedCode") = ""
            dr("Pk_TrPaymentVoucherDetail") = ""
            dr("InvoiceCode") = ""
            dr("InvoiceDate") = ""
            dr("DueDate") = ""
            dr("TotalAmount") = ""


            dtSource.Rows.Add(dr)

            ViewState("dtAccount") = dtSource

            gvInvoice.DataSource = dtSource
            gvInvoice.DataBind()
            gvInvoice.Rows(0).Cells(6).Visible = False
            gvInvoice.Rows(0).Cells(7).Visible = False
            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                dtSource.Rows.RemoveAt(0)
            End If

        ElseIf ddlPayment.SelectedValue = 1 And ddlPaymentType.SelectedValue = 4 Then
            VendorPaymentCash.Visible = True
            VendorPaymentTransfer.Visible = False

            ViewState("dtAccount") = ""
            Dim dtSource As DataTable = New DataTable()

            dtSource.Columns.Add("Fk_TrVendorReceivedHeader")

            dtSource.Columns.Add("Pk_TrPaymentVoucherDetail")
            dtSource.Columns.Add("VendorReceivedCode")
            dtSource.Columns.Add("InvoiceCode")
            dtSource.Columns.Add("InvoiceDate")

            dtSource.Columns.Add("DueDate")

            dtSource.Columns.Add("TotalAmount")




            Dim dr As DataRow
            dr = dtSource.NewRow()

            dr("Fk_TrVendorReceivedHeader") = ""
            dr("Pk_TrPaymentVoucherDetail") = ""
            dr("VendorReceivedCode") = ""
            dr("Pk_TrPaymentVoucherDetail") = ""
            dr("InvoiceCode") = ""
            dr("InvoiceDate") = ""
            dr("DueDate") = ""
            dr("TotalAmount") = ""


            dtSource.Rows.Add(dr)

            ViewState("dtAccount") = dtSource

            gvInvoice.DataSource = dtSource
            gvInvoice.DataBind()
            gvInvoice.Rows(0).Cells(6).Visible = False
            gvInvoice.Rows(0).Cells(7).Visible = False
            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                dtSource.Rows.RemoveAt(0)
            End If

        ElseIf ddlPayment.SelectedValue = 1 And (ddlPaymentType.SelectedValue <> 4 Or ddlPaymentType.SelectedValue <> 1) Then
            VendorPaymentCash.Visible = False
            VendorPaymentTransfer.Visible = True

            ViewState("dtAccount") = ""
            Dim dtSource As DataTable = New DataTable()

            dtSource.Columns.Add("Fk_TrVendorReceivedHeader")

            dtSource.Columns.Add("Pk_TrPaymentVoucherDetail")
            dtSource.Columns.Add("VendorReceivedCode")
            dtSource.Columns.Add("InvoiceCode")
            dtSource.Columns.Add("InvoiceDate")

            dtSource.Columns.Add("DueDate")

            dtSource.Columns.Add("TotalAmount")




            Dim dr As DataRow
            dr = dtSource.NewRow()

            dr("Fk_TrVendorReceivedHeader") = ""
            dr("Pk_TrPaymentVoucherDetail") = ""
            dr("VendorReceivedCode") = ""
            dr("Pk_TrPaymentVoucherDetail") = ""
            dr("InvoiceCode") = ""
            dr("InvoiceDate") = ""
            dr("DueDate") = ""
            dr("TotalAmount") = ""


            dtSource.Rows.Add(dr)

            ViewState("dtAccount") = dtSource

            gvInvoice.DataSource = dtSource
            gvInvoice.DataBind()
            gvInvoice.Rows(0).Cells(6).Visible = False
            gvInvoice.Rows(0).Cells(7).Visible = False
            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                dtSource.Rows.RemoveAt(0)
            End If

            If ddlPaymentType.SelectedValue = 2 Then
                BankSupplier.Visible = True

                ReqPettyCash.Visible = False
            ElseIf ddlPaymentType.SelectedValue = 5 Then

                ReqPettyCash.Visible = True
                BankSupplier.Visible = False
            End If

        End If



        If ddlPayment.SelectedValue = 2 And ddlPaymentType.SelectedValue = 2 Then
            CashLoanPayment.Visible = True
            ViewState("dtAccount") = ""
            Dim dtSource As DataTable = New DataTable()

            dtSource.Columns.Add("Fk_TrVendorReceivedHeader")

            dtSource.Columns.Add("Pk_TrPaymentVoucherDetail")
            dtSource.Columns.Add("VendorReceivedCode")
            dtSource.Columns.Add("InvoiceCode")
            dtSource.Columns.Add("InvoiceDate")

            dtSource.Columns.Add("DueDate")

            dtSource.Columns.Add("TotalAmount")




            Dim dr As DataRow
            dr = dtSource.NewRow()

            dr("Fk_TrVendorReceivedHeader") = ""
            dr("Pk_TrPaymentVoucherDetail") = ""
            dr("VendorReceivedCode") = ""
            dr("Pk_TrPaymentVoucherDetail") = ""
            dr("InvoiceCode") = ""
            dr("InvoiceDate") = ""
            dr("DueDate") = ""
            dr("TotalAmount") = ""


            dtSource.Rows.Add(dr)

            ViewState("dtAccount") = dtSource

            gvInvoice.DataSource = dtSource
            gvInvoice.DataBind()
            gvInvoice.Rows(0).Cells(6).Visible = False
            gvInvoice.Rows(0).Cells(7).Visible = False
            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                dtSource.Rows.RemoveAt(0)
            End If
        ElseIf ddlPayment.SelectedValue = 2 And ddlPaymentType.SelectedValue <> 2 Then
            VendorPaymentCash.Visible = False
            VendorPaymentTransfer.Visible = False
            CashLoanPayment.Visible = False
            SalaryPayment.Visible = False
            ViewState("dtAccount") = ""
            Dim dtSource As DataTable = New DataTable()

            dtSource.Columns.Add("Fk_TrVendorReceivedHeader")

            dtSource.Columns.Add("Pk_TrPaymentVoucherDetail")
            dtSource.Columns.Add("VendorReceivedCode")
            dtSource.Columns.Add("InvoiceCode")
            dtSource.Columns.Add("InvoiceDate")

            dtSource.Columns.Add("DueDate")

            dtSource.Columns.Add("TotalAmount")




            Dim dr As DataRow
            dr = dtSource.NewRow()

            dr("Fk_TrVendorReceivedHeader") = ""
            dr("Pk_TrPaymentVoucherDetail") = ""
            dr("VendorReceivedCode") = ""
            dr("Pk_TrPaymentVoucherDetail") = ""
            dr("InvoiceCode") = ""
            dr("InvoiceDate") = ""
            dr("DueDate") = ""
            dr("TotalAmount") = ""


            dtSource.Rows.Add(dr)

            ViewState("dtAccount") = dtSource

            gvInvoice.DataSource = dtSource
            gvInvoice.DataBind()
            gvInvoice.Rows(0).Cells(6).Visible = False
            gvInvoice.Rows(0).Cells(7).Visible = False
            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                dtSource.Rows.RemoveAt(0)
            End If

        End If



        If ddlPayment.SelectedValue = 3 And ddlPaymentType.SelectedValue = 2 Then
            SalaryPayment.Visible = True
            ViewState("dtAccount") = ""
            Dim dtSource As DataTable = New DataTable()

            dtSource.Columns.Add("Fk_TrVendorReceivedHeader")

            dtSource.Columns.Add("Pk_TrPaymentVoucherDetail")
            dtSource.Columns.Add("VendorReceivedCode")
            dtSource.Columns.Add("InvoiceCode")
            dtSource.Columns.Add("InvoiceDate")

            dtSource.Columns.Add("DueDate")

            dtSource.Columns.Add("TotalAmount")




            Dim dr As DataRow
            dr = dtSource.NewRow()

            dr("Fk_TrVendorReceivedHeader") = ""
            dr("Pk_TrPaymentVoucherDetail") = ""
            dr("VendorReceivedCode") = ""
            dr("Pk_TrPaymentVoucherDetail") = ""
            dr("InvoiceCode") = ""
            dr("InvoiceDate") = ""
            dr("DueDate") = ""
            dr("TotalAmount") = ""


            dtSource.Rows.Add(dr)

            ViewState("dtAccount") = dtSource

            gvInvoice.DataSource = dtSource
            gvInvoice.DataBind()
            gvInvoice.Rows(0).Cells(6).Visible = False
            gvInvoice.Rows(0).Cells(7).Visible = False
            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                dtSource.Rows.RemoveAt(0)
            End If
        ElseIf ddlPayment.SelectedValue = 3 And ddlPaymentType.SelectedValue <> 2 Then
            VendorPaymentCash.Visible = False
            VendorPaymentTransfer.Visible = False
            CashLoanPayment.Visible = False
            SalaryPayment.Visible = False
            ViewState("dtAccount") = ""
            Dim dtSource As DataTable = New DataTable()

            dtSource.Columns.Add("Fk_TrVendorReceivedHeader")

            dtSource.Columns.Add("Pk_TrPaymentVoucherDetail")
            dtSource.Columns.Add("VendorReceivedCode")
            dtSource.Columns.Add("InvoiceCode")
            dtSource.Columns.Add("InvoiceDate")

            dtSource.Columns.Add("DueDate")

            dtSource.Columns.Add("TotalAmount")




            Dim dr As DataRow
            dr = dtSource.NewRow()

            dr("Fk_TrVendorReceivedHeader") = ""
            dr("Pk_TrPaymentVoucherDetail") = ""
            dr("VendorReceivedCode") = ""
            dr("Pk_TrPaymentVoucherDetail") = ""
            dr("InvoiceCode") = ""
            dr("InvoiceDate") = ""
            dr("DueDate") = ""
            dr("TotalAmount") = ""


            dtSource.Rows.Add(dr)

            ViewState("dtAccount") = dtSource

            gvInvoice.DataSource = dtSource
            gvInvoice.DataBind()
            gvInvoice.Rows(0).Cells(6).Visible = False
            gvInvoice.Rows(0).Cells(7).Visible = False
            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                dtSource.Rows.RemoveAt(0)
            End If

        End If



    End Sub

    Protected Sub txtTotalPayment_TextChanged(sender As Object, e As EventArgs) Handles txtTotalPayment.TextChanged
        txtTotalPayment.Text = FormatNumber(txtTotalPayment.Text, 2)
    End Sub

    Protected Sub txtVRCode_TextChanged(sender As Object, e As EventArgs) Handles txtVRCode.TextChanged
        txtInvDate.Text = CDate(txtInvDate.Text).ToString("dd-MMM-yyyy")
        txtDueDate.Text = CDate(txtDueDate.Text).ToString("dd-MMM-yyyy")
        txtTotalDetail.Text = FormatNumber(txtTotalDetail.Text, 2)
    End Sub

    'Protected Sub btnAddPetty_Click(sender As Object, e As EventArgs) Handles btnAddPetty.Click
    '    Try
    '        strErrorMessage = ""
    '        If String.IsNullOrEmpty(txtNIK.Text) Then
    '            strErrorMessage += "NIK Must Be Filled In.<br />"
    '        End If

    '        If Not String.IsNullOrEmpty(strErrorMessage) Then
    '            Throw New Exception(strErrorMessage)
    '        End If

    '        Dim dtHeader As New DataTable
    '        dtHeader = ViewState("dtPetty")

    '        For i As Integer = 0 To dtHeader.Rows.Count - 1
    '            If hfVR.Value = dtHeader.Rows(i).Item("Fk_MsEmployee").ToString Then
    '                Throw New Exception("NIK Already Selected.")
    '            End If
    '        Next

    '        For i As Integer = 0 To dtHeader.Rows.Count - 1
    '            If dtHeader.Rows(i).Item("Fk_MsEmployee").ToString = hfNIk.Value Then
    '                If dtHeader.Rows(i).Item("EmployeeCode").ToString = txtNIK.Text Then
    '                    If dtHeader.Rows(i).Item("EmployeeName").ToString = txtEmp.Text Then
    '                        If dtHeader.Rows(i).Item("Fk_MsDepartment").ToString = hfDept.Value Then
    '                            If dtHeader.Rows(i).Item("DepartmentName").ToString = txtDepartment.Text Then
    '                                If dtHeader.Rows(i).Item("Fk_MsCOA").ToString = hfCOA.Value Then
    '                                    If dtHeader.Rows(i).Item("COACode").ToString = txtCOA.Text Then
    '                                        If dtHeader.Rows(i).Item("COAName").ToString = txtCOAName.Text Then
    '                                            If dtHeader.Rows(i).Item("Debet").ToString = txtDebet.Text Then
    '                                                If dtHeader.Rows(i).Item("DescriptionPetty").ToString = txtDescPetty.Text Then
    '                                                    Throw New Exception(strErrorMessage)
    '                                                End If
    '                                            End If
    '                                        End If
    '                                    End If
    '                                End If
    '                            End If
    '                        End If
    '                    End If
    '                End If
    '            End If

    '        Next

    '        Dim dr As DataRow
    '        dr = dtHeader.NewRow()
    '        dr("Fk_MsEmployee") = hfNIk.Value
    '        dr("EmployeeCode") = txtNIK.Text
    '        dr("EmployeeName") = txtEmp.Text
    '        dr("Fk_MsDepartment") = hfDept.Value

    '        dr("DepartmentName") = txtDepartment.Text

    '        dr("Fk_MsCOA") = hfCOA.Value
    '        dr("COACode") = txtCOA.Text
    '        dr("COAName") = txtCOAName.Text
    '        dr("Debet") = txtDebet.Text
    '        dr("DescriptionPetty") = txtDescPetty.Text
    '        dtHeader.Rows.Add(dr)

    '        hfNIk.Value = ""
    '        txtNIK.Text = ""
    '        txtEmp.Text = ""
    '        hfDept.Value = ""
    '        txtDepartment.Text = ""
    '        hfCOA.Value = ""
    '        txtCOA.Text = ""
    '        txtCOAName.Text = ""
    '        txtDebet.Text = ""
    '        txtDescPetty.Text = ""

    '        If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
    '            dtHeader.Rows.RemoveAt(0)
    '        End If

    '        ViewState("dtPetty") = dtHeader
    '        gvPetty.DataSource = dtHeader
    '        gvPetty.DataBind()


    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try

    'End Sub



    'Protected Sub hfCOA_ValueChanged(sender As Object, e As EventArgs) Handles hfCOA.ValueChanged
    '    Dim dsData As DataSet
    '    Dim cCOA As New clsFinCon
    '    cCOA.Pk_MsCOA = hfCOA.Value
    '    If cCOA.RetrieveCOAViewXLS(dsData, strErrorMessage) Then

    '        txtCOA.Text = cCOA.COACode
    '        txtCOAName.Text = cCOA.COAName

    '    Else
    '        Throw New Exception(strErrorMessage)
    '    End If

    'End Sub

    'Protected Sub txtNIK_TextChanged(sender As Object, e As EventArgs) Handles txtNIK.TextChanged
    '    Dim cEmp As New clsHRD

    '    cEmp.PkEmployee = hfNIk.Value

    '    If cEmp.RetrieveEmployeeByPkPosition(strErrorMessage) Then
    '        hfDept.Value = cEmp.FKDepartment
    '        txtDepartment.Text = cEmp.DepartmentEmployee

    '    End If

    'End Sub

    Protected Sub ddlPayment_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlPayment.SelectedIndexChanged
        If ddlPayment.SelectedValue = 1 Then
            CashLoanPayment.Visible = False
            SalaryPayment.Visible = False
            VendorPaymentTransfer.Visible = False
            VendorPaymentCash.Visible = True
            DetailSI.Visible = True
            Supplier1.Visible = True
            Supplier2.Visible = True
            ddlPaymentType.SelectedValue = 1
            ddlPaymentType.Enabled = True
            ViewState("dtAccount") = ""
            Dim dtSource As DataTable = New DataTable()

            dtSource.Columns.Add("Fk_TrVendorReceivedHeader")

            dtSource.Columns.Add("Pk_TrPaymentVoucherDetail")
            dtSource.Columns.Add("VendorReceivedCode")
            dtSource.Columns.Add("InvoiceCode")
            dtSource.Columns.Add("InvoiceDate")

            dtSource.Columns.Add("DueDate")

            dtSource.Columns.Add("TotalAmount")




            Dim dr As DataRow
            dr = dtSource.NewRow()

            dr("Fk_TrVendorReceivedHeader") = ""
            dr("Pk_TrPaymentVoucherDetail") = ""
            dr("VendorReceivedCode") = ""
            dr("Pk_TrPaymentVoucherDetail") = ""
            dr("InvoiceCode") = ""
            dr("InvoiceDate") = ""
            dr("DueDate") = ""
            dr("TotalAmount") = ""


            dtSource.Rows.Add(dr)

            ViewState("dtAccount") = dtSource

            gvInvoice.DataSource = dtSource
            gvInvoice.DataBind()
            gvInvoice.Rows(0).Cells(6).Visible = False
            gvInvoice.Rows(0).Cells(7).Visible = False
            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                dtSource.Rows.RemoveAt(0)
            End If
        ElseIf ddlPayment.SelectedValue = 2 Then
            CashLoanPayment.Visible = True
            SalaryPayment.Visible = False
            VendorPaymentTransfer.Visible = False
            VendorPaymentCash.Visible = False
            ddlPaymentType.SelectedValue = 2
            ddlPaymentType.Enabled = False
            DetailSI.Visible = False
            Supplier1.Visible = False
            Supplier2.Visible = False

            ViewState("dtAccount") = ""
            Dim dtSource As DataTable = New DataTable()

            dtSource.Columns.Add("Fk_TrVendorReceivedHeader")

            dtSource.Columns.Add("Pk_TrPaymentVoucherDetail")
            dtSource.Columns.Add("VendorReceivedCode")
            dtSource.Columns.Add("InvoiceCode")
            dtSource.Columns.Add("InvoiceDate")

            dtSource.Columns.Add("DueDate")

            dtSource.Columns.Add("TotalAmount")




            Dim dr As DataRow
            dr = dtSource.NewRow()

            dr("Fk_TrVendorReceivedHeader") = ""
            dr("Pk_TrPaymentVoucherDetail") = ""
            dr("VendorReceivedCode") = ""
            dr("Pk_TrPaymentVoucherDetail") = ""
            dr("InvoiceCode") = ""
            dr("InvoiceDate") = ""
            dr("DueDate") = ""
            dr("TotalAmount") = ""


            dtSource.Rows.Add(dr)

            ViewState("dtAccount") = dtSource

            gvInvoice.DataSource = dtSource
            gvInvoice.DataBind()
            gvInvoice.Rows(0).Cells(6).Visible = False
            gvInvoice.Rows(0).Cells(7).Visible = False
            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                dtSource.Rows.RemoveAt(0)
            End If
        ElseIf ddlPayment.SelectedValue = 3 Then
            CashLoanPayment.Visible = False
            SalaryPayment.Visible = True
            VendorPaymentTransfer.Visible = False
            VendorPaymentCash.Visible = False
            ddlPaymentType.SelectedValue = 2
            ddlPaymentType.Enabled = False
            DetailSI.Visible = False
            Supplier1.Visible = False
            Supplier2.Visible = False

            ViewState("dtAccount") = ""
            Dim dtSource As DataTable = New DataTable()

            dtSource.Columns.Add("Fk_TrVendorReceivedHeader")

            dtSource.Columns.Add("Pk_TrPaymentVoucherDetail")
            dtSource.Columns.Add("VendorReceivedCode")
            dtSource.Columns.Add("InvoiceCode")
            dtSource.Columns.Add("InvoiceDate")

            dtSource.Columns.Add("DueDate")

            dtSource.Columns.Add("TotalAmount")




            Dim dr As DataRow
            dr = dtSource.NewRow()

            dr("Fk_TrVendorReceivedHeader") = ""
            dr("Pk_TrPaymentVoucherDetail") = ""
            dr("VendorReceivedCode") = ""
            dr("Pk_TrPaymentVoucherDetail") = ""
            dr("InvoiceCode") = ""
            dr("InvoiceDate") = ""
            dr("DueDate") = ""
            dr("TotalAmount") = ""


            dtSource.Rows.Add(dr)

            ViewState("dtAccount") = dtSource

            gvInvoice.DataSource = dtSource
            gvInvoice.DataBind()
            gvInvoice.Rows(0).Cells(6).Visible = False
            gvInvoice.Rows(0).Cells(7).Visible = False
            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                dtSource.Rows.RemoveAt(0)
            End If
        End If
    End Sub

    Protected Sub txtTotalCL_TextChanged(sender As Object, e As EventArgs) Handles txtTotalCL.TextChanged
        txtTotalCL.Text = FormatNumber(txtTotalCL.Text, 2)
    End Sub

    Protected Sub txtTotalSalary_TextChanged(sender As Object, e As EventArgs) Handles txtTotalSalary.TextChanged
        txtTotalSalary.Text = FormatNumber(txtTotalSalary.Text, 2)
    End Sub

    Protected Sub txtTotalCash_TextChanged(sender As Object, e As EventArgs) Handles txtTotalCash.TextChanged
        txtTotalCash.Text = FormatNumber(txtTotalCash.Text, 2)
    End Sub

    Protected Sub txtAdminBank_TextChanged(sender As Object, e As EventArgs) Handles txtAdminBank.TextChanged
        txtAdminBank.Text = FormatNumber(txtAdminBank.Text, 2)
    End Sub

    Protected Sub txtCashLoan_TextChanged(sender As Object, e As EventArgs) Handles txtCashLoan.TextChanged
        txtDocDateCL.Text = CDate(txtDocDateCL.Text).ToString("dd-MMM-yyyy")
        txtTotalCL.Text = FormatNumber(txtTotalCL.Text, 2)
    End Sub

    Protected Sub txtRequest_TextChanged(sender As Object, e As EventArgs) Handles txtRequest.TextChanged
        btnBrowseVR.Enabled = True
    End Sub

    Protected Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try

            strErrorMessage = ""
            If String.IsNullOrEmpty(txtPlant.Text) Then
                strErrorMessage += "Plant Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtPVDate.Text) Then
                strErrorMessage += "Payment Voucher Date Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If
            If hfBank.Value = "" Then
                hfBank.Value = 0
            End If

            If hfBankAll.Value = "" Then
                hfBankAll.Value = 0
            End If

            If hfBankCL.Value = "" Then
                hfBankCL.Value = 0
            End If

            If hfBankSalary.Value = "" Then
                hfBankSalary.Value = 0
            End If

            If hfCashLoan.Value = "" Then
                hfCashLoan.Value = 0
            End If

            If hfPlant.Value = "" Then
                hfPlant.Value = 0
            End If
            If hfRequest.Value = "" Then
                hfRequest.Value = 0
            End If
            If hfSalary.Value = "" Then
                hfSalary.Value = 0
            End If
            If hfSupplier.Value = "" Then
                hfSupplier.Value = 0
            End If
            If hfVR.Value = "" Then
                hfVR.Value = 0
            End If
            If hfVRDetail.Value = "" Then
                hfVRDetail.Value = 0
            End If

            If txtDocDate.Text = "" Then
                txtDocDate.Text = "1900-01-01"
            End If

            If txtDateCash.Text = "" Then
                txtDateCash.Text = "1900-01-01"
            End If

            If txtDocDateCL.Text = "" Then
                txtDocDateCL.Text = "1900-01-01"
            End If

            If txtDocDateSalary.Text = "" Then
                txtDocDateSalary.Text = "1900-01-01"
            End If




            Dim cPaymentVoucher As New clsFinCon
            cPaymentVoucher.PkPaymentVoucher = Session("PaymentVoucherEdit.Code")
            cPaymentVoucher.PVCode = txtPVCode.Text
            cPaymentVoucher.PVDate = txtPVDate.Text
            cPaymentVoucher.Payment = ddlPayment.SelectedValue
            cPaymentVoucher.PaymentTypePV = ddlPaymentType.SelectedValue
            cPaymentVoucher.FkBranchPV = hfPlant.Value
            cPaymentVoucher.FkSupplierPV = hfSupplier.Value
            cPaymentVoucher.DescHeaderPV = txtDescription.Text.Replace(Environment.NewLine, "[newline]")

            cPaymentVoucher.DocCode = txtDocCode.Text
            cPaymentVoucher.FkRequest = hfRequest.Value
            cPaymentVoucher.FkBankPV = hfBank.Value
            cPaymentVoucher.FkBankPVAll = hfBankAll.Value
            cPaymentVoucher.AccNoPV = txtAccNo.Text
            cPaymentVoucher.ReceiptBy = txtReceiptBy.Text
            cPaymentVoucher.DocDate = txtDocDate.Text
            cPaymentVoucher.AdminBank = txtAdminBank.Text
            cPaymentVoucher.TotalPayment = txtTotalPayment.Text

            cPaymentVoucher.DocCodeCash = txtDocCodeCash.Text
            cPaymentVoucher.NameCash = txtNameCash.Text
            cPaymentVoucher.DateCash = txtDateCash.Text
            cPaymentVoucher.TotalCash = txtTotalCash.Text


            cPaymentVoucher.DocCodeCL = txtDocCLCode.Text
            cPaymentVoucher.FkCashLoanPayment = hfCashLoan.Value
            cPaymentVoucher.FkBankCL = hfBankCL.Value
            cPaymentVoucher.AccNoCL = txtAccNoCL.Text
            cPaymentVoucher.AccNameCL = txtAccNameCL.Text
            cPaymentVoucher.DocDateCL = txtDocDateCL.Text
            cPaymentVoucher.TotalCL = txtTotalCL.Text


            cPaymentVoucher.DocCodeSalary = txtDocCodeSalary.Text
            cPaymentVoucher.FkSalaryPayment = hfSalary.Value
            cPaymentVoucher.FkBankSalary = hfBankSalary.Value
            cPaymentVoucher.AccNoSalary = txtAccNoSalary.Text
            cPaymentVoucher.AccNameSalary = txtAccNameSalary.Text
            cPaymentVoucher.DocDateSalary = txtDocDateSalary.Text
            cPaymentVoucher.TotalSalary = txtTotalSalary.Text

            cPaymentVoucher.dtHeaderPV = ViewState("dtAccount")

            cPaymentVoucher.PICPositionPV = Session("PkPosition")
            cPaymentVoucher.PICByPV = Session("UserPK")
            cPaymentVoucher.PICDatePV = Date.Now





            If cPaymentVoucher.EditPaymentVoucher(strErrorMessage) Then
                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypePV = "Edit"
                cAuditTrail.PICByPV = Session("UserPK")
                cAuditTrail.PICDatePV = Date.Now
                cAuditTrail.PagePV = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                cAuditTrail.DescriptionPV = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtPVCode.Text
                If Not cAuditTrail.CreateActionTrailPaymentVoucher(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("PaymentVoucher_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

End Class