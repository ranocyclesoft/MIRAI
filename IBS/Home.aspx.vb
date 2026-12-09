Imports ClsMaxfoss
Imports System.Data
Public Class Home
    Inherits System.Web.UI.Page

    Dim strErrorMessage As String

    Private Sub Logout()
        Try
            Dim cUser As New ClsSecurity
            cUser.Pk = Session("UserPk")
            If cUser.EditUserLogout(strErrorMessage) Then
                'Session("GroupId") = ""
                'Session("UserPk") = ""
                'Session("Username") = ""
                'Session("isSysAdmin") = ""
                Session.Contents.RemoveAll()
            Else
                'Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            'Throw New Exception(ex.Message)
        Finally
            Response.Redirect("Default.aspx")
        End Try
    End Sub

    'Protected Sub lnkReminders_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    '    Try
    '        Dim objgriviewrow As GridViewRow = CType(sender, LinkButton).NamingContainer
    '        Dim strHalaman As String = GridReminder.DataKeys(objgriviewrow.RowIndex).Value

    '        Session("Document_Detail.pk_inventoryDocument_id") = ""
    '        Session("Document_Detail.pk_inventoryDocument_id") = strHalaman
    '        Session("Document_Detail_Approval") = "View"
    '        Response.Redirect("Document_Detail.aspx")
    '    Catch ex As Exception
    '        Throw New Exception(ex.Message)
    '    End Try
    'End Sub

    'Protected Sub lnkDetailTask_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    '    Try
    '        Dim objgriviewrow As GridViewRow = CType(sender, LinkButton).NamingContainer
    '        Dim strHalaman As String = GrdTaskList.DataKeys(objgriviewrow.RowIndex).Value
    '        'If Right(strHalaman, 4) = "aspx" Then
    '        '    Response.Redirect(strHalaman, False)
    '        'Else
    '        '    objgriviewrow.Attributes.Add("onClick", "javascript:popWinDelagate('" & strHalaman & "');")
    '        'End If

    '        Response.Redirect("ApprovalView.aspx?PkTable=" & strHalaman, False)
    '    Catch ex As Exception
    '        Throw New Exception(ex.Message)
    '    End Try

    'End Sub

    'Private Sub getDataReminder()
    '    Try
    '        Dim cGlobalParam As New ClsSecurity
    '        cGlobalParam.FkEmp = Session("FkEmp")

    '        Dim dsDataDetail As New DataSet
    '        If cGlobalParam.RetrieveReminderListByEmpNo(dsDataDetail, strErrorMessage) Then
    '            Dim dtApproval As DataTable = dsDataDetail.Tables(0)
    '            If dtApproval.Rows.Count = 0 Then
    '                Me.lblMessageReminder.Visible = True
    '                Me.lblMessageReminder.Text = "<ul><li>No pending Reminder</li></ul>"
    '            Else
    '                GrdTaskList.DataSource = dtApproval
    '                GrdTaskList.DataBind()
    '                Me.LabelMessage.Visible = False
    '            End If

    '        Else
    '            Throw New Exception(strErrorMessage)
    '        End If
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try

    'End Sub

    'Private Sub getDataTaskList()
    '    Try
    '        Dim cGlobalParam As New ClsSecurity
    '        cGlobalParam.FkEmp = Session("FkEmp")

    '        Dim dsDataDetail As New DataSet
    '        If cGlobalParam.RetrieveTaskListByEmpNo(dsDataDetail, strErrorMessage) Then
    '            Dim dtApproval As DataTable = dsDataDetail.Tables(0)
    '            If dtApproval.Rows.Count = 0 Then
    '                Me.LabelMessage.Visible = True
    '                Me.LabelMessage.Text = "<ul><li>No pending task</li></ul>"
    '            Else
    '                GrdTaskList.DataSource = dtApproval
    '                GrdTaskList.DataBind()
    '                Me.LabelMessage.Visible = False
    '            End If

    '        Else
    '            Throw New Exception(strErrorMessage)
    '        End If
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try

    'End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")

                'For Each Row In dsData.Tables(0).Select("Link_Menu = 'AssetRegistrationApproval_View.aspx'")
                '    If Row.Item("isView_GroupAccess") Then hlAssetRegistrationApproval.Visible = True
                'Next

                For Each Row In dsData.Tables(0).Select("Link_Menu = 'AssetMutationApproval_View.aspx'")
                    If Row.Item("isView_GroupAccess") Then hlAssetMutationApproval.Visible = True
                Next

                For Each Row In dsData.Tables(0).Select("Link_Menu = 'AssetWriteOffApproval_View.aspx'")
                    If Row.Item("isView_GroupAccess") Then hlAssetWriteOffApproval.Visible = True
                Next

                For Each Row In dsData.Tables(0).Select("Link_Menu = 'PurchaseRequestApproval_View.aspx'")
                    If Row.Item("isView_GroupAccess") Then hlPurchaseRequestApproval.Visible = True
                Next

                For Each Row In dsData.Tables(0).Select("Link_Menu = 'HRDEmployeeMutasionApproval_View.aspx'")
                    If Row.Item("isView_GroupAccess") Then hlEmployeeMutasionApproval.Visible = True
                Next

                For Each Row In dsData.Tables(0).Select("Link_Menu = 'HRDCashLoanApproval_View.aspx'")
                    If Row.Item("isView_GroupAccess") Then hlCashLoanApproval.Visible = True
                Next

                For Each Row In dsData.Tables(0).Select("Link_Menu = 'HRDLeaveRequestApproval_View.aspx'")
                    If Row.Item("isView_GroupAccess") Then hlLeaveRequestApproval.Visible = True
                Next

                For Each Row In dsData.Tables(0).Select("Link_Menu = 'HRDOvertimeApproval_View.aspx'")
                    If Row.Item("isView_GroupAccess") Then hlOvertimeApproval.Visible = True
                Next

                For Each Row In dsData.Tables(0).Select("Link_Menu = 'RejectAnalysisApproval_View.aspx'")
                    If Row.Item("isView_GroupAccess") Then hlRejectAnalysisApproval.Visible = True
                Next
                For Each Row In dsData.Tables(0).Select("Link_Menu = 'WeightDataApproval_View.aspx'")
                    If Row.Item("isView_GroupAccess") Then hlWeightDataApproval.Visible = True
                Next
                For Each Row In dsData.Tables(0).Select("Link_Menu = 'PayrollProcessApproval_View.aspx'")
                    If Row.Item("isView_GroupAccess") Then hlPayrollProcess.Visible = True
                Next

                For Each Row In dsData.Tables(0).Select("Link_Menu = 'PurchaseOrderApproval_View.aspx'")
                    If Row.Item("isView_GroupAccess") Then hlPurchaseOrder.Visible = True
                Next


                For Each Row In dsData.Tables(0).Select("Link_Menu = 'GoodsReceiveApproval_View.aspx'")
                    If Row.Item("isView_GroupAccess") Then hlGoodsReceive.Visible = True
                Next

                For Each Row In dsData.Tables(0).Select("Link_Menu = 'QuotationApproval_View.aspx'")
                    If Row.Item("isView_GroupAccess") Then hlQuotation.Visible = True
                Next

                For Each Row In dsData.Tables(0).Select("Link_Menu = 'SalesOrderApproval_View.aspx'")
                    If Row.Item("isView_GroupAccess") Then hlSalesOrder.Visible = True
                Next

                For Each Row In dsData.Tables(0).Select("Link_Menu = 'MutationOutApproval_View.aspx'")
                    If Row.Item("isView_GroupAccess") Then hlMutationInOut.Visible = True
                Next

                For Each Row In dsData.Tables(0).Select("Link_Menu = 'StockOpnameApproval_View.aspx'")
                    If Row.Item("isView_GroupAccess") Then hlStockOpname.Visible = True
                Next

                For Each Row In dsData.Tables(0).Select("Link_Menu = 'VendorReceivedApproval_View.aspx'")
                    If Row.Item("isView_GroupAccess") Then hlInvoiceVendor.Visible = True
                Next

                For Each Row In dsData.Tables(0).Select("Link_Menu = 'SalesInvoice_ApprovalView.aspx'")
                    If Row.Item("isView_GroupAccess") Then hlSalesInvoice.Visible = True
                Next
                For Each Row In dsData.Tables(0).Select("Link_Menu = 'PaymentVoucherApproval_View.aspx'")
                    If Row.Item("isView_GroupAccess") Then hlPaymentVoucher.Visible = True
                Next
                For Each Row In dsData.Tables(0).Select("Link_Menu = 'ARVoucherApproval_View.aspx'")
                    If Row.Item("isView_GroupAccess") Then hlARVoucher.Visible = True
                Next
                For Each Row In dsData.Tables(0).Select("Link_Menu = 'BankReconciliationApproval_View.aspx'")
                    If Row.Item("isView_GroupAccess") Then hlBankRecon.Visible = True
                Next

                For Each Row In dsData.Tables(0).Select("Link_Menu = 'DeliveryNoteApproval_View.aspx'")
                    If Row.Item("isView_GroupAccess") Then hlDeliveryNote.Visible = True
                Next
                For Each Row In dsData.Tables(0).Select("Link_Menu = 'SalesReturnApproval_View.aspx'")
                    If Row.Item("isView_GroupAccess") Then hlDeliveryNote.Visible = True
                Next
            Else
                'Response.Redirect("default.aspx")
                Logout()
            End If


            If Not Session("Reminder") Is Nothing Then
                Dim dsDataEmp As DataSet = Session("Reminder")

                For Each Row In dsDataEmp.Tables(0).Select("EmpReminderDoneDetail = 'No'")
                    If Row.Item("EmpReminderDoneDetail") = "No" Then hlEmpReminder.Visible = True
                Next
                'For Each Row In dsDataEmp.Tables(0).Select("DocReminderDoneDetail = 'No'")
                '    If Row.Item("DocReminderDoneDetail") = "No" Then hlDocReminder.Visible = True
                'Next
            Else
                'Response.Redirect("default.aspx")
                Logout()
            End If


            'If Not Session("ReminderDeptEmp") Is Nothing Then
            '    Dim dsDept As DataSet = Session("ReminderDeptEmp")

            '    For Each Row In dsDept.Tables(0).Select("EmpReminderDoneDetail = 'No'")
            '        If Row.Item("EmpReminderDoneDetail") = "No" Then hlDeptReminder.Visible = True
            '    Next
            '    'For Each Row In dsDataEmp.Tables(0).Select("DocReminderDoneDetail = 'No'")
            '    '    If Row.Item("DocReminderDoneDetail") = "No" Then hlDocReminder.Visible = True
            '    'Next
            'Else
            '    'Response.Redirect("default.aspx")
            '    Logout()
            'End If


            If Not Session("ReminderDoc") Is Nothing Then
                Dim dsDataEmpDoc As DataSet = Session("ReminderDoc")


                For Each Row In dsDataEmpDoc.Tables(0).Select("DocReminderDoneDetail = 'No'")
                    If Row.Item("DocReminderDoneDetail") = "No" Then hlDocReminder.Visible = True
                Next
            Else
                'Response.Redirect("default.aspx")
                Logout()
            End If


            If Not Session("NCRReminder") Is Nothing Then
                Dim dsDataDept As DataSet = Session("NCRReminder")
                For Each Row In dsDataDept.Tables(0).Select("Status_NCRDetail = 'No'")
                    If Row.Item("Status_NCRDetail") = "No" Then hlNcrReminder.Visible = True
                Next
            Else
                'Response.Redirect("default.aspx")
                Logout()
            End If




            '    getDataTaskList()
            'GetDataReminder()
            'Else
            'Logout()
            'End If

            Dim mpLabel1 As Label
            Dim mpLabel2 As Label
            Dim mpLabel3 As Label
            mpLabel1 = CType(Master.FindControl("Label1"), Label)
            mpLabel2 = CType(Master.FindControl("Label2"), Label)
            mpLabel3 = CType(Master.FindControl("Label3"), Label)
            If Not mpLabel1 Is Nothing Then
                mpLabel1.Text = "Welcome " + Session("Username")
            End If

            If Not mpLabel1 Is Nothing Then
                mpLabel3.Text = "Last Login " + Session("LastLogin")
            End If

            If Not Page.IsPostBack Then
                If Session("Username") = "" Then
                    Logout()
                End If


                Dim PkId As String = Session("UserPK")

                Dim cUser As New ClsSecurity
                Dim dsData As New DataSet
                cUser.PICPosition = Session("PkPosition")
                If cUser.RetrieveTaskList(dsData, strErrorMessage) Then
                    'If dsData.Tables(0).Rows(0).Item("Result") > 0 Then
                    '    hlAssetRegistrationApproval.Text = "(" & dsData.Tables(0).Rows(0).Item("Result") & ") Asset Registration Waiting For Approval.<br/><br/>"
                    'Else
                    '    hlAssetRegistrationApproval.Visible = False
                    'End If

                    If dsData.Tables(0).Rows(0).Item("Result") > 0 Then
                        hlAssetMutationApproval.Text = "(" & dsData.Tables(0).Rows(0).Item("Result") & ") Asset Mutation Waiting For Approval.<br/><br/>"
                    Else
                        hlAssetMutationApproval.Visible = False
                    End If

                    If dsData.Tables(1).Rows(0).Item("Result") > 0 Then
                        hlAssetWriteOffApproval.Text = "(" & dsData.Tables(1).Rows(0).Item("Result") & ") Asset Write Off Waiting For Approval.<br/><br/>"
                    Else
                        hlAssetWriteOffApproval.Visible = False
                    End If


                    If dsData.Tables(2).Rows(0).Item("Result") > 0 Then
                        hlPurchaseRequestApproval.Text = "(" & dsData.Tables(2).Rows(0).Item("Result") & ") Purchase Request Waiting For Approval.<br/><br/>"
                    Else
                        hlPurchaseRequestApproval.Visible = False
                    End If


                    If dsData.Tables(3).Rows(0).Item("Result") > 0 Then
                        hlEmployeeMutasionApproval.Text = "(" & dsData.Tables(3).Rows(0).Item("Result") & ") Employee Mutation Waiting For Approval.<br/><br/>"
                    Else
                        hlEmployeeMutasionApproval.Visible = False
                    End If


                    If dsData.Tables(4).Rows(0).Item("Result") > 0 Then
                        hlCashLoanApproval.Text = "(" & dsData.Tables(4).Rows(0).Item("Result") & ") Cash Loan Waiting For Approval.<br/><br/>"
                    Else
                        hlCashLoanApproval.Visible = False
                    End If

                    If dsData.Tables(5).Rows(0).Item("Result") > 0 Then
                        hlLeaveRequestApproval.Text = "(" & dsData.Tables(5).Rows(0).Item("Result") & ") Leave Request Waiting For Approval.<br/><br/>"
                    Else
                        hlLeaveRequestApproval.Visible = False
                    End If

                    If dsData.Tables(6).Rows(0).Item("Result") > 0 Then
                        hlOvertimeApproval.Text = "(" & dsData.Tables(6).Rows(0).Item("Result") & ") Overtime Waiting For Approval.<br/><br/>"
                    Else
                        hlOvertimeApproval.Visible = False
                    End If

                    If dsData.Tables(7).Rows(0).Item("Result") > 0 Then
                        hlRejectAnalysisApproval.Text = "(" & dsData.Tables(7).Rows(0).Item("Result") & ") Reject Analysis Waiting For Approval.<br/><br/>"
                    Else
                        hlRejectAnalysisApproval.Visible = False
                    End If
                    If dsData.Tables(8).Rows(0).Item("Result") > 0 Then
                        hlWeightDataApproval.Text = "(" & dsData.Tables(8).Rows(0).Item("Result") & ") Weight Data Waiting For Approval.<br/><br/>"
                    Else
                        hlWeightDataApproval.Visible = False
                    End If
                    If dsData.Tables(9).Rows(0).Item("Result") > 0 Then
                        hlPayrollProcess.Text = "(" & dsData.Tables(9).Rows(0).Item("Result") & ") Payroll Process Waiting For Approval.<br/><br/>"
                    Else
                        hlPayrollProcess.Visible = False
                    End If

                    If dsData.Tables(10).Rows(0).Item("Result") > 0 Then
                        hlPurchaseOrder.Text = "(" & dsData.Tables(10).Rows(0).Item("Result") & ") Purchase Order Waiting For Approval.<br/><br/>"
                    Else
                        hlPurchaseOrder.Visible = False
                    End If

                    If dsData.Tables(11).Rows(0).Item("Result") > 0 Then
                        hlGoodsReceive.Text = "(" & dsData.Tables(11).Rows(0).Item("Result") & ") Goods Receive Waiting For Approval.<br/><br/>"
                    Else
                        hlGoodsReceive.Visible = False
                    End If

                    If dsData.Tables(12).Rows(0).Item("Result") > 0 Then
                        hlQuotation.Text = "(" & dsData.Tables(12).Rows(0).Item("Result") & ") Quotation Waiting For Approval.<br/><br/>"
                    Else
                        hlQuotation.Visible = False
                    End If

                    If dsData.Tables(13).Rows(0).Item("Result") > 0 Then
                        hlSalesOrder.Text = "(" & dsData.Tables(13).Rows(0).Item("Result") & ") Sales Order Waiting For Approval.<br/><br/>"
                    Else
                        hlSalesOrder.Visible = False
                    End If

                    If dsData.Tables(14).Rows(0).Item("Result") > 0 Then
                        hlMutationInOut.Text = "(" & dsData.Tables(14).Rows(0).Item("Result") & ") Mutation Out Waiting For Approval.<br/><br/>"
                    Else
                        hlMutationInOut.Visible = False
                    End If

                    If dsData.Tables(15).Rows(0).Item("Result") > 0 Then
                        hlStockOpname.Text = "(" & dsData.Tables(15).Rows(0).Item("Result") & ") Stock Opname Waiting For Approval.<br/><br/>"
                    Else
                        hlStockOpname.Visible = False
                    End If

                    If dsData.Tables(16).Rows(0).Item("Result") > 0 Then
                        hlInvoiceVendor.Text = "(" & dsData.Tables(16).Rows(0).Item("Result") & ") Invoice Vendor Received Waiting For Approval.<br/><br/>"
                    Else
                        hlInvoiceVendor.Visible = False
                    End If

                    If dsData.Tables(17).Rows(0).Item("Result") > 0 Then
                        hlSalesInvoice.Text = "(" & dsData.Tables(17).Rows(0).Item("Result") & ") Sales Invoice Waiting For Approval.<br/><br/>"
                    Else
                        hlSalesInvoice.Visible = False
                    End If

                    If dsData.Tables(18).Rows(0).Item("Result") > 0 Then
                        hlPaymentVoucher.Text = "(" & dsData.Tables(18).Rows(0).Item("Result") & ") Payment Voucher Waiting For Approval.<br/><br/>"
                    Else
                        hlPaymentVoucher.Visible = False
                    End If

                    If dsData.Tables(19).Rows(0).Item("Result") > 0 Then
                        hlARVoucher.Text = "(" & dsData.Tables(19).Rows(0).Item("Result") & ") Account Receivable Voucher Waiting For Approval.<br/><br/>"
                    Else
                        hlARVoucher.Visible = False
                    End If

                    If dsData.Tables(20).Rows(0).Item("Result") > 0 Then
                        hlBankRecon.Text = "(" & dsData.Tables(20).Rows(0).Item("Result") & ") Bank Reconciliation Waiting For Approval.<br/><br/>"
                    Else
                        hlBankRecon.Visible = False
                    End If

                    If dsData.Tables(21).Rows(0).Item("Result") > 0 Then
                        hlDeliveryNote.Text = "(" & dsData.Tables(21).Rows(0).Item("Result") & ") Delivery Note Waiting For Approval.<br/><br/>"
                    Else
                        hlDeliveryNote.Visible = False
                    End If

                    If dsData.Tables(22).Rows(0).Item("Result") > 0 Then
                        hlSalesReturn.Text = "(" & dsData.Tables(22).Rows(0).Item("Result") & ") Sales Return Waiting For Approval.<br/><br/>"
                    Else
                        hlSalesReturn.Visible = False
                    End If

                Else
                    Throw New Exception(strErrorMessage)
                End If


                Dim cReminder As New ClsSecurity
                Dim dsDataEmp As New DataSet
                cReminder.FkEmp = Session("FkEmp")
                cReminder.FkDepartment = Session("PkDepartment")

                If cReminder.RetrieveReminderList(dsDataEmp, strErrorMessage) Then
                    If dsDataEmp.Tables(0).Rows(0).Item("Result") > 0 Then
                        hlEmpReminder.Text = "(" & dsDataEmp.Tables(0).Rows(0).Item("Result") & ") Employee Reminder Pending.<br/><br/>"
                    Else
                        hlEmpReminder.Visible = False
                    End If

                    'If dsDataEmp.Tables(1).Rows(0).Item("Result") > 0 Then
                    '    hlDocReminder.Text = "(" & dsDataEmp.Tables(1).Rows(0).Item("Result") & ") Document Reminder Waiting For Done.<br/><br/>"
                    'Else
                    '    hlDocReminder.Visible = False
                    'End If
                Else
                    Throw New Exception(strErrorMessage)
                End If


                Dim cReminderDoc As New ClsSecurity
                Dim dsDataEmpDoc As New DataSet
                cReminderDoc.FkEmp = Session("FkEmp")
                cReminderDoc.FkDepartment = Session("PkDepartment")

                If cReminderDoc.RetrieveReminderDocList(dsDataEmpDoc, strErrorMessage) Then


                    If dsDataEmpDoc.Tables(0).Rows(0).Item("Result") > 0 Then
                        hlDocReminder.Text = "(" & dsDataEmpDoc.Tables(0).Rows(0).Item("Result") & ") Document Reminder Pending.<br/><br/>"
                    Else
                        hlDocReminder.Visible = False
                    End If
                Else
                    Throw New Exception(strErrorMessage)
                End If

                Dim cReminderNCR As New ClsSecurity
                Dim dsDataDept As New DataSet
                cReminderNCR.intPkDepartment = Session("PkDepartment")
                If cReminderNCR.RetrieveReminderListNCR(dsDataDept, strErrorMessage) Then
                    If dsDataDept.Tables(0).Rows(0).Item("Result") > 0 Then
                        hlNcrReminder.Text = "(" & dsDataDept.Tables(0).Rows(0).Item("Result") & ") NCR Reminder Pending.<br/><br/>"
                    Else
                        hlNcrReminder.Visible = False
                    End If

                Else
                    Throw New Exception(strErrorMessage)
                End If
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

End Class