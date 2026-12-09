Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Public Class PaymentVoucher_Add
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

                            btnSupplier.Attributes.Add("onclick", "javascript:return OpenPopupSupplier('" & hfSupplier.ClientID & "','" & txtSupplier.ClientID & "')")
                            txtSupplier.Attributes.Add("readonly", "readonly")

                            btnBrowseVR.Attributes.Add("onclick", "javascript:return OpenPopupVRD('" & hfVR.ClientID & "','" & txtVRCode.ClientID & "','" & txtDueDate.ClientID & "')")
                            txtVRCode.Attributes.Add("readonly", "readonly")
                            txtDueDate.Attributes.Add("readonly", "readonly")

                            btnBank.Attributes.Add("onclick", "javascript:return OpenPopupSupplierBank('" & hfBank.ClientID & "','" & txtBank.ClientID & "','" & txtAccNo.ClientID & "','" & txtReceiptBy.ClientID & "')")
                            txtBank.Attributes.Add("readonly", "readonly")


                            btnNIK.Attributes.Add("onclick", "javascript:return OpenPopupEmployeeNew('" & hfNIk.ClientID & "','" & txtNIK.ClientID & "','" & txtEmp.ClientID & "')")
                            txtNIK.Attributes.Add("readonly", "readonly")
                            txtEmp.Attributes.Add("readonly", "readonly")

                            btnRequest.Attributes.Add("onclick", "javascript:return OpenPopupEmployeeNew('" & hfRequest.ClientID & "','" & txtRequest.ClientID & "')")
                            txtRequest.Attributes.Add("readonly", "readonly")
                            'txtAccNo.Attributes.Add("readonly", "readonly")

                            btnCOA.Attributes.Add("onclick", "javascript:return OpenPopupCOAPlant('" & hfCOA.ClientID & "','" & txtCOAName.ClientID & "')")
                            txtCOA.Attributes.Add("readonly", "readonly")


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



                            Dim cAuditTrail As New clsFinCon
                            cAuditTrail.PICByPV = Session("UserPK")
                            cAuditTrail.PICDatePV = Date.Now
                            cAuditTrail.PagePV = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionPV = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailPaymentVoucher(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            Session("FkSupplierPV") = hfSupplier.Value
                            Session("FkSupplierVRD") = hfSupplier.Value
                            'txtPVDate.Text = Date.Now.ToString("dd-MMM-yyyy")
                            txtAdminBank.Text = 0
                            txtTotalPayment.Text = 0
                            txtTotalCash.Text = 0
                            txtTotalCL.Text = 0
                            txtTotalSalary.Text = 0
                            txtGrandTotal.Text = 0
                            txtUSD.Text = 0


                            'VRD

                            Dim dtSource As DataTable = New DataTable()

                            dtSource.Columns.Add("pk_TrVendorReceived")
                            dtSource.Columns.Add("VendorReceivedCode")
                            dtSource.Columns.Add("DueDate")
                            dtSource.Columns.Add("DescriptionVendorInv")




                            Dim dr As DataRow
                            dr = dtSource.NewRow()

                            dr("pk_TrVendorReceived") = ""
                            dr("VendorReceivedCode") = ""
                            dr("DueDate") = ""
                            dr("DescriptionVendorInv") = ""


                            dtSource.Rows.Add(dr)

                            ViewState("dtAccount") = dtSource

                            gvInvoice.DataSource = dtSource
                            gvInvoice.DataBind()
                            gvInvoice.Rows(0).Cells(4).Visible = False
                            ''gvInvoice.Rows(0).Cells(5).Visible = False
                            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                                dtSource.Rows.RemoveAt(0)
                            End If


                            'Petty Cash

                            Dim dtPetty As DataTable = New DataTable()

                            dtPetty.Columns.Add("Fk_MsEmployee")
                            dtPetty.Columns.Add("EmployeeCode")
                            dtPetty.Columns.Add("EmployeeName")
                            dtPetty.Columns.Add("Fk_MsDepartment")
                            dtPetty.Columns.Add("DepartmentName")
                            dtPetty.Columns.Add("Fk_MsCOA")
                            dtPetty.Columns.Add("COACode")
                            dtPetty.Columns.Add("COAName")
                            dtPetty.Columns.Add("Debet")
                            dtPetty.Columns.Add("DescriptionPetty")

                            Dim drPetty As DataRow
                            drPetty = dtPetty.NewRow()

                            drPetty("Fk_MsEmployee") = ""
                            drPetty("EmployeeCode") = ""
                            drPetty("EmployeeName") = ""
                            drPetty("Fk_MsDepartment") = ""
                            drPetty("DepartmentName") = ""
                            drPetty("Fk_MsCOA") = ""
                            drPetty("COACode") = ""
                            drPetty("COAName") = ""
                            drPetty("Debet") = ""
                            drPetty("DescriptionPetty") = ""

                            dtPetty.Rows.Add(drPetty)

                            ViewState("dtPetty") = dtPetty

                            gvPetty.DataSource = dtPetty
                            gvPetty.DataBind()
                            gvPetty.Rows(0).Cells(8).Visible = False
                            gvPetty.Rows(0).Cells(9).Visible = False
                            If String.IsNullOrEmpty(dtPetty.Rows(0).Item(0).ToString) Then
                                dtPetty.Rows.RemoveAt(0)
                            End If






                            ViewState("VRGRInv_New.dtItem") = ""
                            Dim dtItem As New DataTable
                            dtItem.Columns.Add("Pk_TrVendorReceivedGR")
                            dtItem.Columns.Add("VendorReceivedGRCode")
                            dtItem.Columns.Add("Fk_TrVendorReceivedHeader")
                            dtItem.Columns.Add("Pk_TrVendorReceivedDetail")
                            dtItem.Columns.Add("VendorReceivedCode")

                            dtItem.Columns.Add("Fk_PurchaseOrder")
                            dtItem.Columns.Add("PurchaseOrderCode")

                            dtItem.Columns.Add("Fk_GoodReceipt")
                            dtItem.Columns.Add("GoodReceiveCode")
                            dtItem.Columns.Add("InvoiceGRCode")
                            dtItem.Columns.Add("InvoiceDate")
                            dtItem.Columns.Add("DueDate")
                            dtItem.Columns.Add("TotalAmount")
                            dtItem.Columns.Add("PPN")
                            dtItem.Columns.Add("GrandTotalDetail")


                            ViewState("VRGRInv_New.dtItem") = dtItem
                            dtItem.Rows.Add()
                            gvItem.DataSource = dtItem
                            gvItem.DataBind()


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
                If hfVR.Value = dtHeader.Rows(i).Item("pk_TrVendorReceived").ToString Then 'And hfVRDetail.Value = dtHeader.Rows(i).Item("Pk_TrPaymentVoucherDetail").ToString Then
                    Throw New Exception("Vendor Receive Code And Invoice Code Already Selected.")
                End If
            Next

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If dtHeader.Rows(i).Item("pk_TrVendorReceived").ToString = hfVR.Value Then
                    If dtHeader.Rows(i).Item("VendorReceivedCode").ToString = txtVRCode.Text Then
                        'If dtHeader.Rows(i).Item("Pk_TrPaymentVoucherDetail").ToString = hfVRDetail.Value Then
                        '    If dtHeader.Rows(i).Item("InvoiceCode").ToString = txtInvCode.Text Then
                        '        If dtHeader.Rows(i).Item("InvoiceDate").ToString = txtInvDate.Text Then
                        If dtHeader.Rows(i).Item("DueDate").ToString = txtDueDate.Text Then
                            If dtHeader.Rows(i).Item("DescriptionVendorInv").ToString = txtDescVendorInv.Text Then
                                Throw New Exception(strErrorMessage)
                            End If
                        End If
                    End If
                End If
                '        End If
                '    End If
                'End If

            Next

            Dim cVendorReceived As New clsFinCon
            cVendorReceived.Pk_TrVendorReceived = hfVR.Value


            ''''''''''''''Start Of Detail Zone''''''''''''''
            Dim dsDetail As New DataSet
            If cVendorReceived.RetrieveVendorReceivedDetailDataSet(dsDetail, strErrorMessage) Then
                Dim dtItem As New DataTable
                dtItem = ViewState("VRGRInv_New.dtItem")
                If dtItem.Rows.Count = 1 Then
                    If String.IsNullOrEmpty(dtItem.Rows(0).Item("Pk_TrVendorReceivedGR").ToString) Then
                        dtItem.Rows.RemoveAt(0)
                    End If
                End If
                For i As Integer = 0 To dsDetail.Tables(0).Rows.Count - 1
                    dtItem.Rows.Add()
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("Pk_TrVendorReceivedGR") = dsDetail.Tables(0).Rows(i).Item("Pk_TrVendorReceivedGR")
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("VendorReceivedGRCode") = dsDetail.Tables(0).Rows(i).Item("VendorReceivedGRCode")
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("Fk_TrVendorReceivedHeader") = dsDetail.Tables(0).Rows(i).Item("Fk_TrVendorReceivedHeader")
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("Pk_TrVendorReceivedDetail") = dsDetail.Tables(0).Rows(i).Item("Pk_TrVendorReceivedDetail")
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("VendorReceivedCode") = dsDetail.Tables(0).Rows(i).Item("VendorReceivedCode")

                    dtItem.Rows(dtItem.Rows.Count - 1).Item("Fk_PurchaseOrder") = dsDetail.Tables(0).Rows(i).Item("Fk_PurchaseOrder")
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("PurchaseOrderCode") = dsDetail.Tables(0).Rows(i).Item("PurchaseOrderCode")

                    dtItem.Rows(dtItem.Rows.Count - 1).Item("Fk_GoodReceipt") = dsDetail.Tables(0).Rows(i).Item("Fk_GoodReceipt")

                    dtItem.Rows(dtItem.Rows.Count - 1).Item("GoodReceiveCode") = dsDetail.Tables(0).Rows(i).Item("GoodReceiveCode")
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("InvoiceGRCode") = dsDetail.Tables(0).Rows(i).Item("InvoiceGRCode")
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("InvoiceDate") = dsDetail.Tables(0).Rows(i).Item("InvoiceDate")
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("DueDate") = dsDetail.Tables(0).Rows(i).Item("DueDate").ToString()
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("TotalAmount") = FormatNumber(dsDetail.Tables(0).Rows(i).Item("TotalAmount"), 2)
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("PPN") = FormatNumber(dsDetail.Tables(0).Rows(i).Item("PPN"), 2)
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("GrandTotalDetail") = FormatNumber(dsDetail.Tables(0).Rows(i).Item("GrandTotalDetail"), 2)
                Next

                ViewState("VRGRInv_New.dtItem") = dtItem
                gvItem.DataSource = dtItem
                gvItem.DataBind()

                Dim SubTotal As Decimal = 0
                For i As Integer = 0 To dtItem.Rows.Count - 1
                    SubTotal = SubTotal + dtItem.Rows(i).Item("GrandTotalDetail")

                Next

                If ddlPayment.SelectedValue = 1 Then
                    If ddlPaymentType.SelectedValue = 1 Then
                        txtTotalCash.Text = FormatNumber(SubTotal, 2)
                    Else
                        txtTotalPayment.Text = FormatNumber(SubTotal, 2)
                    End If
                End If

                Dim dr As DataRow
                dr = dtHeader.NewRow()
                dr("pk_TrVendorReceived") = hfVR.Value
                dr("VendorReceivedCode") = txtVRCode.Text
                'dr("Pk_TrPaymentVoucherDetail") = hfVRDetail.Value
                'dr("InvoiceCode") = txtInvCode.Text

                'dr("InvoiceDate") = txtInvDate.Text
                dr("DescriptionVendorInv") = txtDescVendorInv.Text
                dr("DueDate") = txtDueDate.Text
                'dr("TotalAmount") = txtTotalDetail.Text

                dtHeader.Rows.Add(dr)

                hfVR.Value = ""
                txtVRCode.Text = ""

                'hfVRDetail.Value = ""
                'txtInvCode.Text = ""
                'txtInvDate.Text = ""
                txtDueDate.Text = ""
                txtDescVendorInv.Text = ""

                If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
                    dtHeader.Rows.RemoveAt(0)
                End If

                ViewState("dtAccount") = dtHeader
                gvInvoice.DataSource = dtHeader
                gvInvoice.DataBind()


            Else
                Throw New Exception(strErrorMessage)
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

    Protected Sub gvPetty_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvPetty.RowDataBound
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
            Dim FkVendorReceivedDetail As String = dtHeader.Rows(e.RowIndex).Item("pk_TrVendorReceived")
            'Dim FkPurchasePart As String = dtHeader.Rows(e.RowIndex).Item("Pk_TrPaymentVoucherDetail")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("dtAccount") = dtHeader

                gvInvoice.DataSource = dtHeader
                gvInvoice.DataBind()
                gvInvoice.Rows(0).Cells(4).Visible = False
                ''gvInvoice.Rows(0).Cells(5).Visible = False
            Else
                ViewState("dtAccount") = dtHeader
                gvInvoice.DataSource = dtHeader
                gvInvoice.DataBind()
            End If




            Dim dtItem2 As New DataTable
            dtItem2 = ViewState("VRGRInv_New.dtItem")
            For i As Integer = dtItem2.Rows.Count - 1 To 0 Step -1
                If dtItem2.Rows(i).Item("pk_TrVendorReceived") = FkVendorReceivedDetail Then 'And dtItem2.Rows(i).Item("FK_MsPurchasePart") = FkPurchasePart Then
                    dtItem2.Rows.RemoveAt(i)
                End If
            Next

            ViewState("VRGRInv_New.dtItem") = dtItem2
            gvItem.DataSource = dtItem2
            gvItem.DataBind()
            'CountTransaction()


            Dim SubTotal As Decimal = 0
            Dim fee As Decimal = 0
            Dim Other As Decimal = 0
            For i As Integer = 0 To dtItem2.Rows.Count - 1
                SubTotal = SubTotal + dtItem2.Rows(i).Item("GrandTotalDetail")

            Next
            txtGrandTotal.Text = FormatNumber(SubTotal, 2)





        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvPetty_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvPetty.RowDeleting
        Try
            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtPetty")
            Dim FkEmployee As String = dtHeader.Rows(e.RowIndex).Item("Fk_MsEmployee")


            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("dtPetty") = dtHeader

                gvPetty.DataSource = dtHeader
                gvPetty.DataBind()
                gvPetty.Rows(0).Cells(8).Visible = False
                gvPetty.Rows(0).Cells(9).Visible = False
            Else
                ViewState("dtPetty") = dtHeader
                gvPetty.DataSource = dtHeader
                gvPetty.DataBind()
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
            Dim RefNo1 As HiddenField = gvInvoice.Rows(gvInvoice.EditIndex).FindControl("hfVRCode")
            'Dim RefNo2 As HiddenField = gvInvoice.Rows(gvInvoice.EditIndex).FindControl("hfVRCodeDetail")
            'Dim RefNo3 As Label = gvInvoice.Rows(gvInvoice.EditIndex).FindControl("lblQuantity")
            'Dim RefNo4 As Label = gvInvoice.Rows(gvInvoice.EditIndex).FindControl("lblNeededDate")
            'Dim RefNo5 As Label = gvInvoice.Rows(gvInvoice.EditIndex).FindControl("lblDescriptionDetail")
            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("pk_TrVendorReceived") = RefNo1.Value) Then 'And dtHeader.Rows(i).Item("Pk_TrPaymentVoucherDetail") = RefNo2.Value) Then
                        hfVR.Value = dtHeader.Rows(i).Item("pk_TrVendorReceived")
                        txtVRCode.Text = dtHeader.Rows(i).Item("VendorReceivedCode")
                        'hfVRDetail.Value = dtHeader.Rows(i).Item("Pk_TrPaymentVoucherDetail")
                        'txtInvCode.Text = dtHeader.Rows(i).Item("InvoiceCode")
                        'txtInvDate.Text = dtHeader.Rows(i).Item("InvoiceDate")
                        txtDueDate.Text = dtHeader.Rows(i).Item("DueDate")
                        txtDescVendorInv.Text = dtHeader.Rows(i).Item("DescriptionVendorInv")

                        dtHeader.Rows.Remove(dtHeader.Rows(i))
                        Exit For
                    End If
                Next
            End If


            gvInvoice.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtHeader.NewRow()

                dr("pk_TrVendorReceived") = ""
                dr("VendorReceivedCode") = ""
                'dr("Pk_TrPaymentVoucherDetail") = ""
                'dr("InvoiceCode") = ""

                'dr("InvoiceDate") = ""
                dr("DueDate") = ""
                dr("DescriptionVendorInv") = ""


                dtHeader.Rows.Add(dr)

                ViewState("dtAccount") = dtHeader

                gvInvoice.DataSource = dtHeader
                gvInvoice.DataBind()
                gvInvoice.Rows(0).Cells(4).Visible = False
                ''gvInvoice.Rows(0).Cells(5).Visible = False
            Else
                ViewState("dtAccount") = dtHeader
                gvInvoice.DataSource = dtHeader
                gvInvoice.DataBind()
                gvInvoice.Rows(0).Cells(4).Visible = False
                ''gvInvoice.Rows(0).Cells(5).Visible = False
            End If


        Catch ex As Exception
            gvInvoice.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub

    Protected Sub gvPetty_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvPetty.RowEditing
        Try
            gvPetty.EditIndex = e.NewEditIndex
            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtPetty")
            gvPetty.DataSource = dtHeader
            gvPetty.DataBind()
            Dim RefNo1 As HiddenField = gvPetty.Rows(gvPetty.EditIndex).FindControl("hfEmpDetail")
            'Dim RefNo2 As HiddenField = gvPetty.Rows(gvPetty.EditIndex).FindControl("hfVRCodeDetail")
            'Dim RefNo3 As Label = gvPetty.Rows(gvPetty.EditIndex).FindControl("lblQuantity")
            'Dim RefNo4 As Label = gvPetty.Rows(gvPetty.EditIndex).FindControl("lblNeededDate")
            'Dim RefNo5 As Label = gvPetty.Rows(gvPetty.EditIndex).FindControl("lblDescriptionDetail")
            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("Fk_MsEmployee") = RefNo1.Value) Then
                        hfNIk.Value = dtHeader.Rows(i).Item("Fk_MsEmployee")
                        txtNIK.Text = dtHeader.Rows(i).Item("EmployeeCode")
                        txtEmp.Text = dtHeader.Rows(i).Item("EmployeeName")
                        hfDept.Value = dtHeader.Rows(i).Item("Fk_MsDepartment")
                        txtDepartment.Text = dtHeader.Rows(i).Item("DepartmentName")
                        hfCOA.Value = dtHeader.Rows(i).Item("Fk_MsCOA")
                        txtCOA.Text = dtHeader.Rows(i).Item("COACode")
                        txtCOAName.Text = dtHeader.Rows(i).Item("COAName")
                        txtDebet.Text = dtHeader.Rows(i).Item("Debet")
                        txtDescPetty.Text = dtHeader.Rows(i).Item("DescriptionPetty")

                        dtHeader.Rows.Remove(dtHeader.Rows(i))
                        Exit For
                    End If
                Next
            End If


            gvPetty.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtHeader.NewRow()

                dr("Fk_MsEmployee") = ""
                dr("EmployeeCode") = ""
                dr("EmployeeName") = ""
                dr("Fk_MsDepartment") = ""

                dr("DepartmentName") = ""
                dr("Fk_MsCOA") = ""
                dr("COACode") = ""
                dr("COAName") = ""
                dr("Debet") = ""
                dr("DescriptionPetty") = ""


                dtHeader.Rows.Add(dr)

                ViewState("dtPetty") = dtHeader

                gvPetty.DataSource = dtHeader
                gvPetty.DataBind()
                gvPetty.Rows(0).Cells(8).Visible = False
                gvPetty.Rows(0).Cells(9).Visible = False
            Else
                ViewState("dtPetty") = dtHeader
                gvPetty.DataSource = dtHeader
                gvPetty.DataBind()
                gvPetty.Rows(0).Cells(8).Visible = False
                gvPetty.Rows(0).Cells(9).Visible = False
            End If


        Catch ex As Exception
            gvPetty.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("PaymentVoucher_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try

            strErrorMessage = ""

            If String.IsNullOrEmpty(txtPlant.Text) Then
                strErrorMessage += "Plant Must Be Fill In.<br />"
            End If
            If String.IsNullOrEmpty(txtPVDate.Text) Then
                strErrorMessage += "Payment Voucher Date Must Be Fill In.<br />"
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
            If hfCOA.Value = "" Then
                hfCOA.Value = 0
            End If
            If hfDept.Value = "" Then
                hfDept.Value = 0
            End If
            If hfNIk.Value = "" Then
                hfNIk.Value = 0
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
            'If hfVRDetail.Value = "" Then
            '    hfVRDetail.Value = 0
            'End If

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


            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cPaymentVoucher As New clsFinCon
            'Dim cBranch As New cl
            'Dim strBranchCode As String
            'cBranch.Pk = hfBranch.Value
            'If cBranch.RetrieveBranch(strErrorMessage) Then
            '    strBranchCode = cBranch.Code
            'Else
            '    Throw New Exception(strErrorMessage)
            'End If

            'Dim strCode As String
            'cPaymentVoucher.FkBranch = hfBranch.Value
            'If cPaymentVoucher.GetLastRunningNumber(strErrorMessage) Then
            '    strCode = cPaymentVoucher.Result
            'Else
            '    Throw New Exception(strErrorMessage)
            'End If

            'If strCode = "1" Then
            '    strCode = "0000" & strCode
            'End If

            Dim cCounter As New ClsCounter

            Dim strCode As String
            cCounter.ModuleCounter = "Payment Voucher"
            cCounter.FkPlant = hfPlant.Value
            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If



            cPaymentVoucher.PVCode = strCode
            cPaymentVoucher.PVDate = txtPVDate.Text
            cPaymentVoucher.Payment = ddlPayment.SelectedValue
            cPaymentVoucher.PaymentTypePV = ddlPaymentType.SelectedValue
            cPaymentVoucher.FkBranchPV = hfPlant.Value
            cPaymentVoucher.FkSupplierPV = hfSupplier.Value
            cPaymentVoucher.DescHeaderPV = txtDescription.Text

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
            cPaymentVoucher.TotalCash = txtTotalCL.Text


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
            cPaymentVoucher.dtHeaderPetty = ViewState("dtPetty")
            cPaymentVoucher.dtVR = ViewState("VRGRInv_New.dtItem")




            cPaymentVoucher.PICPositionPV = Session("PkPosition")
            cPaymentVoucher.PICByPV = Session("UserPK")
            cPaymentVoucher.PICDatePV = Date.Now


            If cPaymentVoucher.CreatePaymentVoucher(strErrorMessage) Then


                Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim con2 As New SqlConnection(constr2)
                Dim cmd2 As New SqlCommand
                con2.Open()
                cmd2.CommandType = CommandType.Text
                cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Payment Voucher' and Fk_Plant = " + hfPlant.Value
                cmd2.Connection = con2
                cmd2.ExecuteNonQuery()

                con2.Close()

                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypePV = "Create New"
                cAuditTrail.PICByPV = Session("UserPK")
                cAuditTrail.PICDatePV = Date.Now
                cAuditTrail.PagePV = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionPV = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtPVCode.Text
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

            txtMaterai.Text = 0
            hfSupplier.Value = 0
            txtSupplier.Text = ""
            txtDocCode.Text = ""
            hfRequest.Value = 0
            txtRequest.Text = ""
            hfBankAll.Value = 0
            txtBankAll.Text = ""
            hfBank.Value = 0
            txtBank.Text = ""
            txtAdminBank.Text = 0
            txtAccNo.Text = ""
            txtReceiptBy.Text = ""
            txtDocDate.Text = ""
            txtTotalPayment.Text = 0

            txtDocCodeCash.Text = ""
            txtNameCash.Text = ""
            txtDateCash.Text = ""
            txtTotalCash.Text = 0

            txtDocCLCode.Text = ""
            hfCashLoan.Value = 0
            txtCashLoan.Text = ""
            hfBankCL.Value = 0
            txtBankCL.Text = ""
            txtAccNoCL.Text = ""
            txtAccNameCL.Text = ""
            txtDocDateCL.Text = ""
            txtTotalCL.Text = 0

            txtDocCodeSalary.Text = ""
            hfSalary.Value = 0
            txtSalary.Text = ""
            hfBankSalary.Value = 0
            txtBankSalary.Text = ""
            txtAccNoSalary.Text = ""
            txtAccNameSalary.Text = ""
            txtDocDateSalary.Text = ""
            txtTotalSalary.Text = 0



            ViewState("dtAccount") = ""
            Dim dtSource As DataTable = New DataTable()

            dtSource.Columns.Add("pk_TrVendorReceived")

            'dtSource.Columns.Add("Pk_TrPaymentVoucherDetail")
            dtSource.Columns.Add("VendorReceivedCode")
            'dtSource.Columns.Add("InvoiceCode")
            'dtSource.Columns.Add("InvoiceDate")

            dtSource.Columns.Add("DueDate")

            dtSource.Columns.Add("DescriptionVendorInv")




            Dim dr As DataRow
            dr = dtSource.NewRow()

            dr("pk_TrVendorReceived") = ""
            'dr("Pk_TrPaymentVoucherDetail") = ""
            dr("VendorReceivedCode") = ""
            'dr("Pk_TrPaymentVoucherDetail") = ""
            'dr("InvoiceCode") = ""
            'dr("InvoiceDate") = ""
            dr("DueDate") = ""
            dr("DescriptionVendorInv") = ""


            dtSource.Rows.Add(dr)

            ViewState("dtAccount") = dtSource

            gvInvoice.DataSource = dtSource
            gvInvoice.DataBind()
            gvInvoice.Rows(0).Cells(4).Visible = False
            ''gvInvoice.Rows(0).Cells(5).Visible = False
            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                dtSource.Rows.RemoveAt(0)
            End If

        ElseIf ddlPayment.SelectedValue = 1 And ddlPaymentType.SelectedValue = 4 Then
            VendorPaymentCash.Visible = True
            VendorPaymentTransfer.Visible = False

            txtMaterai.Text = 0
            hfSupplier.Value = 0
            txtSupplier.Text = ""
            txtDocCode.Text = ""
            hfRequest.Value = 0
            txtRequest.Text = ""
            hfBankAll.Value = 0
            txtBankAll.Text = ""
            hfBank.Value = 0
            txtBank.Text = ""
            txtAdminBank.Text = 0
            txtAccNo.Text = ""
            txtReceiptBy.Text = ""
            txtDocDate.Text = ""
            txtTotalPayment.Text = 0

            txtDocCodeCash.Text = ""
            txtNameCash.Text = ""
            txtDateCash.Text = ""
            txtTotalCash.Text = 0

            txtDocCLCode.Text = ""
            hfCashLoan.Value = 0
            txtCashLoan.Text = ""
            hfBankCL.Value = 0
            txtBankCL.Text = ""
            txtAccNoCL.Text = ""
            txtAccNameCL.Text = ""
            txtDocDateCL.Text = ""
            txtTotalCL.Text = 0

            txtDocCodeSalary.Text = ""
            hfSalary.Value = 0
            txtSalary.Text = ""
            hfBankSalary.Value = 0
            txtBankSalary.Text = ""
            txtAccNoSalary.Text = ""
            txtAccNameSalary.Text = ""
            txtDocDateSalary.Text = ""
            txtTotalSalary.Text = 0


            ViewState("dtAccount") = ""
            Dim dtSource As DataTable = New DataTable()

            dtSource.Columns.Add("pk_TrVendorReceived")

            'dtSource.Columns.Add("Pk_TrPaymentVoucherDetail")
            dtSource.Columns.Add("VendorReceivedCode")
            'dtSource.Columns.Add("InvoiceCode")
            'dtSource.Columns.Add("InvoiceDate")

            dtSource.Columns.Add("DueDate")

            dtSource.Columns.Add("DescriptionVendorInv")




            Dim dr As DataRow
            dr = dtSource.NewRow()

            dr("pk_TrVendorReceived") = ""
            'dr("Pk_TrPaymentVoucherDetail") = ""
            dr("VendorReceivedCode") = ""
            'dr("Pk_TrPaymentVoucherDetail") = ""
            'dr("InvoiceCode") = ""
            'dr("InvoiceDate") = ""
            dr("DueDate") = ""
            dr("DescriptionVendorInv") = ""


            dtSource.Rows.Add(dr)

            ViewState("dtAccount") = dtSource

            gvInvoice.DataSource = dtSource
            gvInvoice.DataBind()
            gvInvoice.Rows(0).Cells(4).Visible = False
            ''gvInvoice.Rows(0).Cells(5).Visible = False
            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                dtSource.Rows.RemoveAt(0)
            End If

        ElseIf ddlPayment.SelectedValue = 1 And (ddlPaymentType.SelectedValue <> 4 Or ddlPaymentType.SelectedValue <> 1) Then
            VendorPaymentCash.Visible = False
            VendorPaymentTransfer.Visible = True

            txtMaterai.Text = FormatNumber(6000, 2)

            hfSupplier.Value = 0
            txtSupplier.Text = ""
            txtDocCode.Text = ""
            hfRequest.Value = 0
            txtRequest.Text = ""
            hfBankAll.Value = 0
            txtBankAll.Text = ""
            hfBank.Value = 0
            txtBank.Text = ""
            txtAdminBank.Text = 0
            txtAccNo.Text = ""
            txtReceiptBy.Text = ""
            txtDocDate.Text = ""
            txtTotalPayment.Text = 0

            txtDocCodeCash.Text = ""
            txtNameCash.Text = ""
            txtDateCash.Text = ""
            txtTotalCash.Text = 0

            txtDocCLCode.Text = ""
            hfCashLoan.Value = 0
            txtCashLoan.Text = ""
            hfBankCL.Value = 0
            txtBankCL.Text = ""
            txtAccNoCL.Text = ""
            txtAccNameCL.Text = ""
            txtDocDateCL.Text = ""
            txtTotalCL.Text = 0

            txtDocCodeSalary.Text = ""
            hfSalary.Value = 0
            txtSalary.Text = ""
            hfBankSalary.Value = 0
            txtBankSalary.Text = ""
            txtAccNoSalary.Text = ""
            txtAccNameSalary.Text = ""
            txtDocDateSalary.Text = ""
            txtTotalSalary.Text = 0


            ViewState("dtAccount") = ""
            Dim dtSource As DataTable = New DataTable()

            dtSource.Columns.Add("pk_TrVendorReceived")

            'dtSource.Columns.Add("Pk_TrPaymentVoucherDetail")
            dtSource.Columns.Add("VendorReceivedCode")
            'dtSource.Columns.Add("InvoiceCode")
            'dtSource.Columns.Add("InvoiceDate")

            dtSource.Columns.Add("DueDate")

            dtSource.Columns.Add("DescriptionVendorInv")




            Dim dr As DataRow
            dr = dtSource.NewRow()

            dr("pk_TrVendorReceived") = ""
            'dr("Pk_TrPaymentVoucherDetail") = ""
            dr("VendorReceivedCode") = ""
            'dr("Pk_TrPaymentVoucherDetail") = ""
            'dr("InvoiceCode") = ""
            'dr("InvoiceDate") = ""
            dr("DueDate") = ""
            dr("DescriptionVendorInv") = ""


            dtSource.Rows.Add(dr)

            ViewState("dtAccount") = dtSource

            gvInvoice.DataSource = dtSource
            gvInvoice.DataBind()
            gvInvoice.Rows(0).Cells(4).Visible = False
            ''gvInvoice.Rows(0).Cells(5).Visible = False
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

            hfSupplier.Value = 0
            txtSupplier.Text = ""
            txtDocCode.Text = ""
            hfRequest.Value = 0
            txtRequest.Text = ""
            hfBankAll.Value = 0
            txtBankAll.Text = ""
            hfBank.Value = 0
            txtBank.Text = ""
            txtAdminBank.Text = 0
            txtAccNo.Text = ""
            txtReceiptBy.Text = ""
            txtDocDate.Text = ""
            txtTotalPayment.Text = 0

            txtDocCodeCash.Text = ""
            txtNameCash.Text = ""
            txtDateCash.Text = ""
            txtTotalCash.Text = 0

            txtDocCLCode.Text = ""
            hfCashLoan.Value = 0
            txtCashLoan.Text = ""
            hfBankCL.Value = 0
            txtBankCL.Text = ""
            txtAccNoCL.Text = ""
            txtAccNameCL.Text = ""
            txtDocDateCL.Text = ""
            txtTotalCL.Text = 0

            txtDocCodeSalary.Text = ""
            hfSalary.Value = 0
            txtSalary.Text = ""
            hfBankSalary.Value = 0
            txtBankSalary.Text = ""
            txtAccNoSalary.Text = ""
            txtAccNameSalary.Text = ""
            txtDocDateSalary.Text = ""
            txtTotalSalary.Text = 0


            ViewState("dtAccount") = ""
            Dim dtSource As DataTable = New DataTable()

            dtSource.Columns.Add("pk_TrVendorReceived")

            'dtSource.Columns.Add("Pk_TrPaymentVoucherDetail")
            dtSource.Columns.Add("VendorReceivedCode")
            'dtSource.Columns.Add("InvoiceCode")
            'dtSource.Columns.Add("InvoiceDate")

            dtSource.Columns.Add("DueDate")

            dtSource.Columns.Add("DescriptionVendorInv")




            Dim dr As DataRow
            dr = dtSource.NewRow()

            dr("pk_TrVendorReceived") = ""
            'dr("Pk_TrPaymentVoucherDetail") = ""
            dr("VendorReceivedCode") = ""
            'dr("Pk_TrPaymentVoucherDetail") = ""
            'dr("InvoiceCode") = ""
            'dr("InvoiceDate") = ""
            dr("DueDate") = ""
            dr("DescriptionVendorInv") = ""


            dtSource.Rows.Add(dr)

            ViewState("dtAccount") = dtSource

            gvInvoice.DataSource = dtSource
            gvInvoice.DataBind()
            gvInvoice.Rows(0).Cells(4).Visible = False
            ''gvInvoice.Rows(0).Cells(5).Visible = False
            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                dtSource.Rows.RemoveAt(0)
            End If
        ElseIf ddlPayment.SelectedValue = 2 And ddlPaymentType.SelectedValue <> 2 Then
            VendorPaymentCash.Visible = False
            VendorPaymentTransfer.Visible = False
            CashLoanPayment.Visible = False
            SalaryPayment.Visible = False

            hfSupplier.Value = 0
            txtSupplier.Text = ""
            txtDocCode.Text = ""
            hfRequest.Value = 0
            txtRequest.Text = ""
            hfBankAll.Value = 0
            txtBankAll.Text = ""
            hfBank.Value = 0
            txtBank.Text = ""
            txtAdminBank.Text = 0
            txtAccNo.Text = ""
            txtReceiptBy.Text = ""
            txtDocDate.Text = ""
            txtTotalPayment.Text = 0

            txtDocCodeCash.Text = ""
            txtNameCash.Text = ""
            txtDateCash.Text = ""
            txtTotalCash.Text = 0

            txtDocCLCode.Text = ""
            hfCashLoan.Value = 0
            txtCashLoan.Text = ""
            hfBankCL.Value = 0
            txtBankCL.Text = ""
            txtAccNoCL.Text = ""
            txtAccNameCL.Text = ""
            txtDocDateCL.Text = ""
            txtTotalCL.Text = 0

            txtDocCodeSalary.Text = ""
            hfSalary.Value = 0
            txtSalary.Text = ""
            hfBankSalary.Value = 0
            txtBankSalary.Text = ""
            txtAccNoSalary.Text = ""
            txtAccNameSalary.Text = ""
            txtDocDateSalary.Text = ""
            txtTotalSalary.Text = 0


            ViewState("dtAccount") = ""
            Dim dtSource As DataTable = New DataTable()

            dtSource.Columns.Add("pk_TrVendorReceived")

            'dtSource.Columns.Add("Pk_TrPaymentVoucherDetail")
            dtSource.Columns.Add("VendorReceivedCode")
            'dtSource.Columns.Add("InvoiceCode")
            'dtSource.Columns.Add("InvoiceDate")

            dtSource.Columns.Add("DueDate")

            dtSource.Columns.Add("DescriptionVendorInv")




            Dim dr As DataRow
            dr = dtSource.NewRow()

            dr("pk_TrVendorReceived") = ""
            'dr("Pk_TrPaymentVoucherDetail") = ""
            dr("VendorReceivedCode") = ""
            'dr("Pk_TrPaymentVoucherDetail") = ""
            'dr("InvoiceCode") = ""
            'dr("InvoiceDate") = ""
            dr("DueDate") = ""
            dr("DescriptionVendorInv") = ""


            dtSource.Rows.Add(dr)

            ViewState("dtAccount") = dtSource

            gvInvoice.DataSource = dtSource
            gvInvoice.DataBind()
            gvInvoice.Rows(0).Cells(4).Visible = False
            ''gvInvoice.Rows(0).Cells(5).Visible = False
            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                dtSource.Rows.RemoveAt(0)
            End If

        End If



        If ddlPayment.SelectedValue = 3 And ddlPaymentType.SelectedValue = 2 Then
            SalaryPayment.Visible = True

            hfSupplier.Value = 0
            txtSupplier.Text = ""
            txtDocCode.Text = ""
            hfRequest.Value = 0
            txtRequest.Text = ""
            hfBankAll.Value = 0
            txtBankAll.Text = ""
            hfBank.Value = 0
            txtBank.Text = ""
            txtAdminBank.Text = 0
            txtAccNo.Text = ""
            txtReceiptBy.Text = ""
            txtDocDate.Text = ""
            txtTotalPayment.Text = 0

            txtDocCodeCash.Text = ""
            txtNameCash.Text = ""
            txtDateCash.Text = ""
            txtTotalCash.Text = 0

            txtDocCLCode.Text = ""
            hfCashLoan.Value = 0
            txtCashLoan.Text = ""
            hfBankCL.Value = 0
            txtBankCL.Text = ""
            txtAccNoCL.Text = ""
            txtAccNameCL.Text = ""
            txtDocDateCL.Text = ""
            txtTotalCL.Text = 0

            txtDocCodeSalary.Text = ""
            hfSalary.Value = 0
            txtSalary.Text = ""
            hfBankSalary.Value = 0
            txtBankSalary.Text = ""
            txtAccNoSalary.Text = ""
            txtAccNameSalary.Text = ""
            txtDocDateSalary.Text = ""
            txtTotalSalary.Text = 0


            ViewState("dtAccount") = ""
            Dim dtSource As DataTable = New DataTable()

            dtSource.Columns.Add("pk_TrVendorReceived")

            'dtSource.Columns.Add("Pk_TrPaymentVoucherDetail")
            dtSource.Columns.Add("VendorReceivedCode")
            'dtSource.Columns.Add("InvoiceCode")
            'dtSource.Columns.Add("InvoiceDate")

            dtSource.Columns.Add("DueDate")

            dtSource.Columns.Add("DescriptionVendorInv")




            Dim dr As DataRow
            dr = dtSource.NewRow()

            dr("pk_TrVendorReceived") = ""
            'dr("Pk_TrPaymentVoucherDetail") = ""
            dr("VendorReceivedCode") = ""
            'dr("Pk_TrPaymentVoucherDetail") = ""
            'dr("InvoiceCode") = ""
            'dr("InvoiceDate") = ""
            dr("DueDate") = ""
            dr("DescriptionVendorInv") = ""


            dtSource.Rows.Add(dr)

            ViewState("dtAccount") = dtSource

            gvInvoice.DataSource = dtSource
            gvInvoice.DataBind()
            gvInvoice.Rows(0).Cells(4).Visible = False
            ''gvInvoice.Rows(0).Cells(5).Visible = False
            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                dtSource.Rows.RemoveAt(0)
            End If
        ElseIf ddlPayment.SelectedValue = 3 And ddlPaymentType.SelectedValue <> 2 Then
            VendorPaymentCash.Visible = False
            VendorPaymentTransfer.Visible = False
            CashLoanPayment.Visible = False
            SalaryPayment.Visible = False

            hfSupplier.Value = 0
            txtSupplier.Text = ""
            txtDocCode.Text = ""
            hfRequest.Value = 0
            txtRequest.Text = ""
            hfBankAll.Value = 0
            txtBankAll.Text = ""
            hfBank.Value = 0
            txtBank.Text = ""
            txtAdminBank.Text = 0
            txtAccNo.Text = ""
            txtReceiptBy.Text = ""
            txtDocDate.Text = ""
            txtTotalPayment.Text = 0

            txtDocCodeCash.Text = ""
            txtNameCash.Text = ""
            txtDateCash.Text = ""
            txtTotalCash.Text = 0

            txtDocCLCode.Text = ""
            hfCashLoan.Value = 0
            txtCashLoan.Text = ""
            hfBankCL.Value = 0
            txtBankCL.Text = ""
            txtAccNoCL.Text = ""
            txtAccNameCL.Text = ""
            txtDocDateCL.Text = ""
            txtTotalCL.Text = 0

            txtDocCodeSalary.Text = ""
            hfSalary.Value = 0
            txtSalary.Text = ""
            hfBankSalary.Value = 0
            txtBankSalary.Text = ""
            txtAccNoSalary.Text = ""
            txtAccNameSalary.Text = ""
            txtDocDateSalary.Text = ""
            txtTotalSalary.Text = 0


            ViewState("dtAccount") = ""
            Dim dtSource As DataTable = New DataTable()

            dtSource.Columns.Add("pk_TrVendorReceived")

            'dtSource.Columns.Add("Pk_TrPaymentVoucherDetail")
            dtSource.Columns.Add("VendorReceivedCode")
            'dtSource.Columns.Add("InvoiceCode")
            'dtSource.Columns.Add("InvoiceDate")

            dtSource.Columns.Add("DueDate")

            dtSource.Columns.Add("DescriptionVendorInv")




            Dim dr As DataRow
            dr = dtSource.NewRow()

            dr("pk_TrVendorReceived") = ""
            'dr("Pk_TrPaymentVoucherDetail") = ""
            dr("VendorReceivedCode") = ""
            'dr("Pk_TrPaymentVoucherDetail") = ""
            'dr("InvoiceCode") = ""
            'dr("InvoiceDate") = ""
            dr("DueDate") = ""
            dr("DescriptionVendorInv") = ""


            dtSource.Rows.Add(dr)

            ViewState("dtAccount") = dtSource

            gvInvoice.DataSource = dtSource
            gvInvoice.DataBind()
            gvInvoice.Rows(0).Cells(4).Visible = False
            ''gvInvoice.Rows(0).Cells(5).Visible = False
            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                dtSource.Rows.RemoveAt(0)
            End If

        End If



    End Sub

    Protected Sub txtTotalPayment_TextChanged(sender As Object, e As EventArgs) Handles txtTotalPayment.TextChanged
        txtTotalPayment.Text = FormatNumber(txtTotalPayment.Text, 2)
    End Sub

    Protected Sub txtVRCode_TextChanged(sender As Object, e As EventArgs) Handles txtVRCode.TextChanged
        'txtInvDate.Text = CDate(txtInvDate.Text).ToString("dd-MMM-yyyy")
        txtDueDate.Text = CDate(txtDueDate.Text).ToString("dd-MMM-yyyy")
        'txtTotalDetail.Text = FormatNumber(txtTotalDetail.Text, 2)
    End Sub

    Protected Sub btnAddPetty_Click(sender As Object, e As EventArgs) Handles btnAddPetty.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtNIK.Text) Then
                strErrorMessage += "NIK Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtPetty")

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If hfVR.Value = dtHeader.Rows(i).Item("Fk_MsEmployee").ToString Then
                    Throw New Exception("NIK Already Selected.")
                End If
            Next

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If dtHeader.Rows(i).Item("Fk_MsEmployee").ToString = hfNIk.Value Then
                    If dtHeader.Rows(i).Item("EmployeeCode").ToString = txtNIK.Text Then
                        If dtHeader.Rows(i).Item("EmployeeName").ToString = txtEmp.Text Then
                            If dtHeader.Rows(i).Item("Fk_MsDepartment").ToString = hfDept.Value Then
                                If dtHeader.Rows(i).Item("DepartmentName").ToString = txtDepartment.Text Then
                                    If dtHeader.Rows(i).Item("Fk_MsCOA").ToString = hfCOA.Value Then
                                        If dtHeader.Rows(i).Item("COACode").ToString = txtCOA.Text Then
                                            If dtHeader.Rows(i).Item("COAName").ToString = txtCOAName.Text Then
                                                If dtHeader.Rows(i).Item("Debet").ToString = txtDebet.Text Then
                                                    If dtHeader.Rows(i).Item("DescriptionPetty").ToString = txtDescPetty.Text Then
                                                        Throw New Exception(strErrorMessage)
                                                    End If
                                                End If
                                            End If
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
            dr("Fk_MsEmployee") = hfNIk.Value
            dr("EmployeeCode") = txtNIK.Text
            dr("EmployeeName") = txtEmp.Text
            dr("Fk_MsDepartment") = hfDept.Value

            dr("DepartmentName") = txtDepartment.Text

            dr("Fk_MsCOA") = hfCOA.Value
            dr("COACode") = txtCOA.Text
            dr("COAName") = txtCOAName.Text
            dr("Debet") = txtDebet.Text
            dr("DescriptionPetty") = txtDescPetty.Text
            dtHeader.Rows.Add(dr)

            hfNIk.Value = ""
            txtNIK.Text = ""
            txtEmp.Text = ""
            hfDept.Value = ""
            txtDepartment.Text = ""
            hfCOA.Value = ""
            txtCOA.Text = ""
            txtCOAName.Text = ""
            txtDebet.Text = ""
            txtDescPetty.Text = ""

            If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
                dtHeader.Rows.RemoveAt(0)
            End If

            ViewState("dtPetty") = dtHeader
            gvPetty.DataSource = dtHeader
            gvPetty.DataBind()


        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub

    Protected Sub hfCOA_ValueChanged(sender As Object, e As EventArgs) Handles hfCOA.ValueChanged
        Dim dsData As DataSet
        Dim cCOA As New clsFinCon
        cCOA.Pk_MsCOA = hfCOA.Value
        If cCOA.RetrieveCOAViewXLS(dsData, strErrorMessage) Then

            txtCOA.Text = cCOA.COACode
            txtCOAName.Text = cCOA.COAName

        Else
            Throw New Exception(strErrorMessage)
        End If

    End Sub

    Protected Sub txtNIK_TextChanged(sender As Object, e As EventArgs) Handles txtNIK.TextChanged
        Dim cEmp As New clsHRD

        cEmp.PkEmployee = hfNIk.Value

        If cEmp.RetrieveEmployeeByPkPosition(strErrorMessage) Then
            hfDept.Value = cEmp.FKDepartment
            txtDepartment.Text = cEmp.DepartmentEmployee

        End If

    End Sub

    Protected Sub ddlPayment_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlPayment.SelectedIndexChanged
        If ddlPayment.SelectedValue = 1 Then
            hfSupplier.Value = 0
            txtSupplier.Text = ""
            txtDocCode.Text = ""
            hfRequest.Value = 0
            txtRequest.Text = ""
            hfBankAll.Value = 0
            txtBankAll.Text = ""
            hfBank.Value = 0
            txtBank.Text = ""
            txtAdminBank.Text = 0
            txtAccNo.Text = ""
            txtReceiptBy.Text = ""
            txtDocDate.Text = ""
            txtTotalPayment.Text = 0

            txtDocCodeCash.Text = ""
            txtNameCash.Text = ""
            txtDateCash.Text = ""
            txtTotalCash.Text = 0

            txtDocCLCode.Text = ""
            hfCashLoan.Value = 0
            txtCashLoan.Text = ""
            hfBankCL.Value = 0
            txtBankCL.Text = ""
            txtAccNoCL.Text = ""
            txtAccNameCL.Text = ""
            txtDocDateCL.Text = ""
            txtTotalCL.Text = 0

            txtDocCodeSalary.Text = ""
            hfSalary.Value = 0
            txtSalary.Text = ""
            hfBankSalary.Value = 0
            txtBankSalary.Text = ""
            txtAccNoSalary.Text = ""
            txtAccNameSalary.Text = ""
            txtDocDateSalary.Text = ""
            txtTotalSalary.Text = 0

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

            dtSource.Columns.Add("pk_TrVendorReceived")

            'dtSource.Columns.Add("Pk_TrPaymentVoucherDetail")
            dtSource.Columns.Add("VendorReceivedCode")
            'dtSource.Columns.Add("InvoiceCode")
            'dtSource.Columns.Add("InvoiceDate")

            dtSource.Columns.Add("DueDate")

            dtSource.Columns.Add("DescriptionVendorInv")




            Dim dr As DataRow
            dr = dtSource.NewRow()

            dr("pk_TrVendorReceived") = ""
            'dr("Pk_TrPaymentVoucherDetail") = ""
            dr("VendorReceivedCode") = ""
            'dr("Pk_TrPaymentVoucherDetail") = ""
            'dr("InvoiceCode") = ""
            'dr("InvoiceDate") = ""
            dr("DueDate") = ""
            dr("DescriptionVendorInv") = ""


            dtSource.Rows.Add(dr)

            ViewState("dtAccount") = dtSource

            gvInvoice.DataSource = dtSource
            gvInvoice.DataBind()
            gvInvoice.Rows(0).Cells(4).Visible = False
            'gvInvoice.Rows(0).Cells(5).Visible = False
            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                dtSource.Rows.RemoveAt(0)
            End If
        ElseIf ddlPayment.SelectedValue = 2 Then

            hfSupplier.Value = 0
            txtSupplier.Text = ""
            txtDocCode.Text = ""
            hfRequest.Value = 0
            txtRequest.Text = ""
            hfBankAll.Value = 0
            txtBankAll.Text = ""
            hfBank.Value = 0
            txtBank.Text = ""
            txtAdminBank.Text = 0
            txtAccNo.Text = ""
            txtReceiptBy.Text = ""
            txtDocDate.Text = ""
            txtTotalPayment.Text = 0

            txtDocCodeCash.Text = ""
            txtNameCash.Text = ""
            txtDateCash.Text = ""
            txtTotalCash.Text = 0

            txtDocCLCode.Text = ""
            hfCashLoan.Value = 0
            txtCashLoan.Text = ""
            hfBankCL.Value = 0
            txtBankCL.Text = ""
            txtAccNoCL.Text = ""
            txtAccNameCL.Text = ""
            txtDocDateCL.Text = ""
            txtTotalCL.Text = 0

            txtDocCodeSalary.Text = ""
            hfSalary.Value = 0
            txtSalary.Text = ""
            hfBankSalary.Value = 0
            txtBankSalary.Text = ""
            txtAccNoSalary.Text = ""
            txtAccNameSalary.Text = ""
            txtDocDateSalary.Text = ""
            txtTotalSalary.Text = 0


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

            dtSource.Columns.Add("pk_TrVendorReceived")

            'dtSource.Columns.Add("Pk_TrPaymentVoucherDetail")
            dtSource.Columns.Add("VendorReceivedCode")
            'dtSource.Columns.Add("InvoiceCode")
            'dtSource.Columns.Add("InvoiceDate")

            dtSource.Columns.Add("DueDate")

            dtSource.Columns.Add("DescriptionVendorInv")




            Dim dr As DataRow
            dr = dtSource.NewRow()

            dr("pk_TrVendorReceived") = ""
            'dr("Pk_TrPaymentVoucherDetail") = ""
            dr("VendorReceivedCode") = ""
            'dr("Pk_TrPaymentVoucherDetail") = ""
            'dr("InvoiceCode") = ""
            'dr("InvoiceDate") = ""
            dr("DueDate") = ""
            dr("DescriptionVendorInv") = ""


            dtSource.Rows.Add(dr)

            ViewState("dtAccount") = dtSource

            gvInvoice.DataSource = dtSource
            gvInvoice.DataBind()
            gvInvoice.Rows(0).Cells(4).Visible = False
            'gvInvoice.Rows(0).Cells(5).Visible = False
            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                dtSource.Rows.RemoveAt(0)
            End If
        ElseIf ddlPayment.SelectedValue = 3 Then

            hfSupplier.Value = 0
            txtSupplier.Text = ""
            txtDocCode.Text = ""
            hfRequest.Value = 0
            txtRequest.Text = ""
            hfBankAll.Value = 0
            txtBankAll.Text = ""
            hfBank.Value = 0
            txtBank.Text = ""
            txtAdminBank.Text = 0
            txtAccNo.Text = ""
            txtReceiptBy.Text = ""
            txtDocDate.Text = ""
            txtTotalPayment.Text = 0

            txtDocCodeCash.Text = ""
            txtNameCash.Text = ""
            txtDateCash.Text = ""
            txtTotalCash.Text = 0

            txtDocCLCode.Text = ""
            hfCashLoan.Value = 0
            txtCashLoan.Text = ""
            hfBankCL.Value = 0
            txtBankCL.Text = ""
            txtAccNoCL.Text = ""
            txtAccNameCL.Text = ""
            txtDocDateCL.Text = ""
            txtTotalCL.Text = 0

            txtDocCodeSalary.Text = ""
            hfSalary.Value = 0
            txtSalary.Text = ""
            hfBankSalary.Value = 0
            txtBankSalary.Text = ""
            txtAccNoSalary.Text = ""
            txtAccNameSalary.Text = ""
            txtDocDateSalary.Text = ""
            txtTotalSalary.Text = 0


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

            dtSource.Columns.Add("pk_TrVendorReceived")

            'dtSource.Columns.Add("Pk_TrPaymentVoucherDetail")
            dtSource.Columns.Add("VendorReceivedCode")
            'dtSource.Columns.Add("InvoiceCode")
            'dtSource.Columns.Add("InvoiceDate")

            dtSource.Columns.Add("DueDate")

            dtSource.Columns.Add("DescriptionVendorInv")




            Dim dr As DataRow
            dr = dtSource.NewRow()

            dr("pk_TrVendorReceived") = ""
            'dr("Pk_TrPaymentVoucherDetail") = ""
            dr("VendorReceivedCode") = ""
            'dr("Pk_TrPaymentVoucherDetail") = ""
            'dr("InvoiceCode") = ""
            'dr("InvoiceDate") = ""
            dr("DueDate") = ""
            dr("DescriptionVendorInv") = ""


            dtSource.Rows.Add(dr)

            ViewState("dtAccount") = dtSource

            gvInvoice.DataSource = dtSource
            gvInvoice.DataBind()
            gvInvoice.Rows(0).Cells(4).Visible = False
            'gvInvoice.Rows(0).Cells(5).Visible = False
            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                dtSource.Rows.RemoveAt(0)
            End If
        End If
    End Sub

    Protected Sub txtTotalCL_TextChanged(sender As Object, e As EventArgs) Handles txtTotalCL.TextChanged
        txtTotalCL.Text = FormatNumber(txtTotalCL.Text, 0)
    End Sub

    Protected Sub txtTotalSalary_TextChanged(sender As Object, e As EventArgs) Handles txtTotalSalary.TextChanged
        txtTotalSalary.Text = FormatNumber(txtTotalSalary.Text, 2)
    End Sub

    Protected Sub txtTotalCash_TextChanged(sender As Object, e As EventArgs) Handles txtTotalCash.TextChanged
        txtTotalCash.Text = FormatNumber(txtTotalCash.Text, 2)
    End Sub

    Protected Sub txtAdminBank_TextChanged(sender As Object, e As EventArgs) Handles txtAdminBank.TextChanged, txtUSD.TextChanged
        txtAdminBank.Text = FormatNumber(txtAdminBank.Text, 2)
    End Sub

    Protected Sub txtCashLoan_TextChanged(sender As Object, e As EventArgs) Handles txtCashLoan.TextChanged
        txtDocDateCL.Text = CDate(txtDocDateCL.Text).ToString("dd-MMM-yyyy")
        txtTotalCL.Text = FormatNumber(txtTotalCL.Text, 2)
    End Sub

    Protected Sub txtRequest_TextChanged(sender As Object, e As EventArgs) Handles txtRequest.TextChanged
        btnBrowseVR.Enabled = True
    End Sub

    Protected Sub txtMaterai_TextChanged(sender As Object, e As EventArgs) Handles txtMaterai.TextChanged
        txtMaterai.Text = FormatNumber(txtMaterai.Text, 2)
    End Sub

    Protected Sub txtUSD_TextChanged(sender As Object, e As EventArgs) Handles txtUSD.TextChanged, txtUSD.TextChanged, txtUSD.TextChanged
        txtTotalPayment.Text = FormatNumber(txtGrandTotal.Text * txtUSD.Text, 2)
    End Sub

    Protected Sub gvItem_RowEditing(ByVal sender As Object, ByVal e As GridViewEditEventArgs)
        Try
            gvItem.EditIndex = e.NewEditIndex
            Dim dtItem As New DataTable
            dtItem = ViewState("VRGRInv_New.dtItem")
            gvItem.DataSource = dtItem
            gvItem.DataBind()

            'Dim txtSubTotalEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtSubTotalEdit")

            'txtSubTotalEdit.Attributes.Add("readonly", "readonly")
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowUpdating(ByVal sender As Object, ByVal e As GridViewUpdateEventArgs)
        Try
            Dim dtItem As New DataTable
            dtItem = ViewState("VRGRInv_New.dtItem")

            Dim hfVRGRDetailEdit As HiddenField = gvItem.Rows(gvItem.EditIndex).FindControl("hfVRGRDetailEdit")
            Dim hfVRCodeDetailEdit As HiddenField = gvItem.Rows(gvItem.EditIndex).FindControl("hfVRCodeDetailEdit")
            Dim hfPOEdit As HiddenField = gvItem.Rows(gvItem.EditIndex).FindControl("hfPOEdit")
            Dim hfGREdit As HiddenField = gvItem.Rows(gvItem.EditIndex).FindControl("hfGREdit")

            Dim txtInvCodeEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtInvCodeEdit")
            Dim txtPriceEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtPriceEdit")
            Dim txtPPNEdit As Label = gvItem.Rows(gvItem.EditIndex).FindControl("txtPPNEdit")
            Dim txtGrandTotalEdit As Label = gvItem.Rows(gvItem.EditIndex).FindControl("txtGrandTotalEdit")

            strErrorMessage = ""
            If String.IsNullOrEmpty(txtPriceEdit.Text) Then
                strErrorMessage += "Price Must Be Filled In.<br />"
            Else
                If Not IsNumeric(txtPriceEdit.Text) Then
                    strErrorMessage += "Price Must Be Numeric Only.<br />"
                End If
            End If




            'Dim cVendorReceived As New clsFinCon
            'cVendorReceived.Pk_TrVendorReceived = hfVRCodeDetailEdit.Value
            ''cPurchaseRequest.FkPurchasePart = hfItemEdit.Value

            '''''''''''''''Start Of Detail Zone''''''''''''''
            'Dim dsDetail As New DataSet
            'If cVendorReceived.RetrieveVendorReceivedDetailDataSet(dsDetail, strErrorMessage) Then

            '    For i As Integer = 0 To dsDetail.Tables(0).Rows.Count - 1
            '        If dsDetail.Tables(0).Rows(i).Item("QuantityPRPO") < txtQuantityEdit.Text Then
            '            strErrorMessage += "Excess Order Quantity.<br />"
            '        End If

            '    Next
            'End If

            'If Not String.IsNullOrEmpty(strErrorMessage) Then
            '    Throw New Exception(strErrorMessage)
            'End If

            txtGrandTotalEdit.Text = (Convert.ToDecimal(txtPriceEdit.Text) + (Convert.ToDecimal(txtPriceEdit.Text) * (Convert.ToDecimal(txtPPNEdit.Text) / 100)))

            dtItem.Rows(gvItem.EditIndex).Item("Pk_TrVendorReceivedGR") = hfVRGRDetailEdit.Value
            dtItem.Rows(gvItem.EditIndex).Item("Fk_TrVendorReceivedHeader") = hfVRCodeDetailEdit.Value
            dtItem.Rows(gvItem.EditIndex).Item("Fk_PurchaseOrder") = hfPOEdit.Value
            dtItem.Rows(gvItem.EditIndex).Item("Fk_GoodReceipt") = hfGREdit.Value
            dtItem.Rows(gvItem.EditIndex).Item("InvoiceGRCode") = txtInvCodeEdit.Text
            dtItem.Rows(gvItem.EditIndex).Item("TotalAmount") = FormatNumber(txtPriceEdit.Text, 2)
            dtItem.Rows(gvItem.EditIndex).Item("PPN") = FormatNumber(txtPPNEdit.Text, 2)
            dtItem.Rows(gvItem.EditIndex).Item("GrandTotalDetail") = FormatNumber(txtGrandTotalEdit.Text, 2)


            Dim SubTotal As Decimal = 0
            For i As Integer = 0 To dtItem.Rows.Count - 1
                SubTotal = SubTotal + dtItem.Rows(i).Item("GrandTotalDetail")

            Next

            If ddlPayment.SelectedValue = 1 Then
                If ddlPaymentType.SelectedValue = 1 Then

                    txtTotalCash.Text = FormatNumber(SubTotal, 2)

                Else

                    txtTotalPayment.Text = FormatNumber(SubTotal, 2)

                End If


            End If





            'Dim PPN As Decimal = 0
            'Dim PPH As Decimal = 0
            'Dim PPNValue As Decimal = 0
            'Dim PPHValue As Decimal = 0


            'If String.IsNullOrEmpty(txtPPNEdit.Text) Then txtPPN.Text = "0"
            'If String.IsNullOrEmpty(txtPPH.Text) Then txtPPH.Text = "0"


            'PPN = txtPPN.Text
            'PPH = txtPPH.Text

            'PPNValue = (SubTotal) * (PPN / 100)
            'txtPPNValue.Text = FormatNumber(PPNValue, 2)
            'PPHValue = (SubTotal) * (PPH / 100)
            'txtPPHValue.Text = FormatNumber(PPHValue, 2)


            'txtGrandTotal.Text = FormatNumber((SubTotal) + PPNValue - PPHValue, 2)


            ViewState("VRGRInv_New.dtItem") = dtItem

            gvItem.EditIndex = -1
            gvItem.DataSource = dtItem
            gvItem.DataBind()
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowCancelingEdit(ByVal sender As Object, ByVal e As GridViewCancelEditEventArgs)
        Try
            gvItem.EditIndex = -1
            Dim dtItem As New DataTable
            dtItem = ViewState("VRGRInv_New.dtItem")
            gvItem.DataSource = dtItem
            gvItem.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtPriceEdit_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim dtItem As New DataTable
            dtItem = ViewState("VRGRInv_New.dtItem")


            Dim txtPriceEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtPriceEdit")

            Dim txtPPNEdit As Label = gvItem.Rows(gvItem.EditIndex).FindControl("txtPPNEdit")

            Dim txtGrandTotalEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtGrandTotalEdit")


            txtGrandTotalEdit.Text = (Convert.ToDecimal(txtPriceEdit.Text) + (Convert.ToDecimal(txtPriceEdit.Text) * (Convert.ToDecimal(txtPPNEdit.Text) / 100)))

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class