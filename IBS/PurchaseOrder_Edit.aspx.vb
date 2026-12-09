
Imports ClsMaxfoss
Imports System.Data
Imports System.IO


Public Class PurchaseOrder_Edit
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


            If String.IsNullOrEmpty(txtPPN.Text) Then txtPPN.Text = "0"
            If String.IsNullOrEmpty(txtPPH.Text) Then txtPPH.Text = "0"
            If String.IsNullOrEmpty(txtSubtotalPO.Text) Then txtSubtotalPO.Text = "0"



            Dim dtItem As New DataTable
            dtItem = ViewState("PurchaseOrder_New.dtItem")

            subtotal = txtSubtotalPO.Text
            'Discount = txtDiscount.Text
            PPN = txtPPN.Text
            PPH = txtPPH.Text


            PPNValue = (subtotal) * (PPN / 100)
            txtPPNValue.Text = FormatNumber(PPNValue, 2)



            PPHValue = (subtotal) * (PPH / 100)
            txtPPHValue.Text = FormatNumber(PPHValue, 2)




            txtGrandTotal.Text = FormatNumber((subtotal) + PPNValue - PPHValue, 2)


        Catch ex As Exception
            Throw
        End Try
    End Sub
    Private Sub InitializeDSTermIn()
        ' Create a DataTable object named dtTermIn.
        Dim dtTermIn As New DataTable()

        ' Add four columns to the DataTable.
        'dtTermIn.Columns.Add("DueDate_PurchaseOrderTerm")
        dtTermIn.Columns.Add("Level_PurchaseOrderTerm")
        dtTermIn.Columns.Add("Description_PurchaseOrderTerm")
        dtTermIn.Columns.Add("PaymentPercent_PurchaseOrderTerm")
        dtTermIn.Columns.Add("PaymentValue_PurchaseOrderTerm")

        ' Specify TermLevel column as an auto increment column
        ' and set the starting value and increment.
        dtTermIn.Columns("Level_PurchaseOrderTerm").AutoIncrement = True
        dtTermIn.Columns("Level_PurchaseOrderTerm").AutoIncrementSeed = 1
        dtTermIn.Columns("Level_PurchaseOrderTerm").AutoIncrementStep = 1

        ' Set TermLevel column as the primary key.
        Dim dcTermInKeys As DataColumn() = New DataColumn(0) {}
        dcTermInKeys(0) = dtTermIn.Columns("Level_PurchaseOrderTerm")
        dtTermIn.PrimaryKey = dcTermInKeys

        ' Add new rows into the DataTable.
        'dtTermIn.Rows.Add()

        ' Store the DataTable in ViewState. 
        ViewState("PurchaseOrder_Edit.dtTerm") = dtTermIn
    End Sub


    Private Sub BindTermIn()
        If ViewState("PurchaseOrder_Edit.dtTerm") IsNot Nothing Then
            ' Get the DataTable from ViewState.
            Dim dtTermIn As DataTable = DirectCast(ViewState("PurchaseOrder_Edit.dtTerm"), DataTable)
            ' Convert the DataTable to DataView.
            Dim dvTermIn As New DataView(dtTermIn)

            ' Set the sort column and sort order.
            dvTermIn.Sort = ViewState("SortExpression").ToString()

            ' Bind the GridView control.
            gvTermIn.DataSource = dvTermIn
            gvTermIn.DataBind()

        End If
    End Sub

    Private Sub CalcPercent()
        If ViewState("PurchaseOrder_Edit.dtTerm") IsNot Nothing Then
            Dim dtPercent As DataTable = ViewState("PurchaseOrder_Edit.dtTerm")
            Dim total As Double = 0
            For i As Integer = 0 To dtPercent.Rows.Count - 1
                total += dtPercent.Rows(i).Item(2)
            Next
            ViewState("TotalPercent") = total
            lblTotalPercentTerm.Text = ViewState("TotalPercent")
            If Convert.ToInt32(total) > 100 Then
                strErrorMessage += "Maximum Percent Value is 100%. <br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If
        End If
    End Sub

    Protected Sub btnAddTerm_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddTerm.Click
        btnAddTerm.Visible = False
        pnlAddTerm.Visible = True
        Dim dtTermIn As DataTable = DirectCast(ViewState("PurchaseOrder_Edit.dtTerm"), DataTable)
        If dtTermIn.Rows.Count < 1 Then
            lblLevelTerm.Text = 1
        Else
            lblLevelTerm.Text = dtTermIn.Rows.Count + 1
        End If

    End Sub

    Protected Sub btnSaveTerm_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnSaveTerm.Click
        Try
            strErrorMessage = ""
            'If String.IsNullOrEmpty(txtDueDate.Text) Then
            '    strErrorMessage += "Date Must Be Filled In.<br />"
            'Else
            '    'If DateDiff(DateInterval.Day, Convert.ToDateTime(txtDueDate.Text.Replace("-", "/")), Convert.ToDateTime(txtClaimDate.Text.Replace("-", "/"))) >= 0 Then
            '    '    strErrorMessage += "Date Not Valid.<br />"
            '    'End If
            'End If
            If String.IsNullOrEmpty(txtTermDescription.Text) Then
                strErrorMessage += "Description Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtPercentTerm.Text) Then
                strErrorMessage += "Percentage Must Be Filled In.<br />"
            ElseIf Not IsNumeric(txtPercentTerm.Text) Then
                strErrorMessage += "Percentage Must Be Numeric Only.<br />"
            ElseIf Convert.ToInt32(txtPercentTerm.Text) > 100 Then
                strErrorMessage += "Maximum Percent Value is 100%. <br />"
            End If
            If String.IsNullOrEmpty(txtGrandTotal.Text) Or txtGrandTotal.Text = 0 Then
                strErrorMessage += "Grand Total Must Be Filled In.<br />"
            End If

            Dim dtTerm As DataTable = ViewState("PurchaseOrder_Edit.dtTerm")

            'For i As Integer = 0 To dtTerm.Rows.Count - 1
            'If CDate(txtDueDate.Text) <= CDate(dtTerm.Rows(i).Item("DueDate_VendorClaimRequestTerm").ToString) Then
            'Throw New Exception("Date Should Not Be Less Than Or Same The Existing Date. <br />")
            'End If
            'Next 
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If
            If ViewState("PurchaseOrder_Edit.dtTerm") IsNot Nothing And (ViewState("TotalPercent") + Convert.ToInt32(txtPercentTerm.Text)) <= 100 Then
                ' Get the DataTable from ViewState and inserting new data to it.
                Dim dtTermIn As DataTable = DirectCast(ViewState("PurchaseOrder_Edit.dtTerm"), DataTable)
                Dim lblTotalPayment As Decimal = Convert.ToDecimal(txtGrandTotal.Text) * (Convert.ToInt32(txtPercentTerm.Text) / 100)
                ' Add the new row.
                dtTermIn.Rows.Add(lblLevelTerm.Text, txtTermDescription.Text, txtPercentTerm.Text, FormatNumber(lblTotalPayment.ToString, 2))
                ' Rebind the GridView control to show inserted data.
                BindTermIn()

            ElseIf (ViewState("TotalPercent") + Convert.ToInt32(txtPercentTerm.Text)) <> 100 Then
                strErrorMessage += "Termin Percent Value Must Be 100%. <br />"
                If Not String.IsNullOrEmpty(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
            End If

            CalcPercent()
            txtTermDescription.Text = ""
            txtPercentTerm.Text = ""
            txtDueDate.Text = ""
            pnlAddTerm.Visible = False
            btnAddTerm.Visible = True
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub


    Protected Sub btnCancelTerm_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnCancelTerm.Click
        txtTermDescription.Text = ""
        txtPercentTerm.Text = ""
        txtDueDate.Text = ""
        pnlAddTerm.Visible = False
        btnAddTerm.Visible = True
    End Sub


    Protected Sub gvTermIn_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvTermIn.RowDataBound
        Try
            ' Make sure the current GridViewRow is a data row.
            If e.Row.RowType = DataControlRowType.DataRow Then
                ' Make sure the current GridViewRow is either 
                'e.Row.Cells(4).Text = Convert.ToDecimal(e.Row.Cells(4).Text).ToString("#,##0")
                ' in the normal state or an alternate row.
                If e.Row.RowState = DataControlRowState.Normal OrElse e.Row.RowState = DataControlRowState.Alternate Then
                    ' Add client-side confirmation when deleting.
                    DirectCast(e.Row.Cells(4).Controls(0), LinkButton).Attributes("onclick") = "if(!confirm('Are you certain you want to delete this field ?')) return false;"
                End If
            End If

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub gvTermIn_RowDeleting(ByVal sender As Object, ByVal e As GridViewDeleteEventArgs) Handles gvTermIn.RowDeleting

        If ViewState("PurchaseOrder_Edit.dtTerm") IsNot Nothing Then
            ' Get the DataTable from ViewState.
            Dim dtTermIn As DataTable = DirectCast(ViewState("PurchaseOrder_Edit.dtTerm"), DataTable)

            ' Get the Date of the selected row.
            Dim strTermDate As String = gvTermIn.Rows(e.RowIndex).Cells(0).Text

            ' Find the row in DateTable.
            Dim drTermIn As DataRow = dtTermIn.Rows.Find(strTermDate)

            ' Remove the row from the DataTable.
            dtTermIn.Rows.Remove(dtTermIn.Rows(e.RowIndex))

            ' Rebind the GridView control to show data after deleting.
            BindTermIn()

            CalcPercent()
        End If

    End Sub

    Protected Sub gvTermIn_Sorting(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvTermIn.Sorting
        Dim strSortExpression As String() = ViewState("SortExpression").ToString().Split(" "c)

        ' If the sorting column is the same as the previous one, 
        ' then change the sort order.
        If strSortExpression(0) = e.SortExpression Then
            If strSortExpression(1) = "ASC" Then
                ViewState("SortExpression") = Convert.ToString(e.SortExpression) & " " & "DESC"
            Else
                ViewState("SortExpression") = Convert.ToString(e.SortExpression) & " " & "ASC"
            End If
        Else
            ' If sorting column is another column, 
            ' then specify the sort order to "Ascending".
            ViewState("SortExpression") = Convert.ToString(e.SortExpression) & " " & "ASC"
        End If

        ' Rebind the GridView control to show sorted data.
        BindTermIn()
    End Sub

    Protected Sub txtPercentTerm_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPercentTerm.TextChanged
        lblTotalPayment.Text = txtGrandTotal.Text * (txtPercentTerm.Text / 100)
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

                            btnBrowseSupplier.Attributes.Add("onclick", "javascript:return OpenPopupSupplier('" & hfSupplier.ClientID & "','" & txtSupplier.ClientID & "')")
                            txtSupplier.Attributes.Add("readonly", "readonly")

                            btnBrowseCurr.Attributes.Add("onclick", "javascript:return OpenPopupCurrency('" & hfCurrency.ClientID & "','" & txtCurrency.ClientID & "')")
                            txtCurrency.Attributes.Add("readonly", "readonly")

                            btnBrowseAtt.Attributes.Add("onclick", "javascript:return OpenPopupSupplierContact('" & hfAttention.ClientID & "','" & txtAttention.ClientID & "')")
                            txtAttention.Attributes.Add("readonly", "readonly")


                            btnBrowsePR.Attributes.Add("onclick", "javascript:return OpenPopupPurchaseRequestItem('" & hfPurchaseRequest.ClientID & "','" & txtPRCode.ClientID & "','" & txtPRDate.ClientID & "','" & txtPRDept.ClientID & "','" & hfPPName.ClientID & "','" & txtPPName.ClientID & "','" & txtTypeHeader.ClientID & "','" & txtBrandHeader.ClientID & "')")
                            txtPRCode.Attributes.Add("readonly", "readonly")
                            txtPRDate.Attributes.Add("readonly", "readonly")
                            txtPRDept.Attributes.Add("readonly", "readonly")
                            txtPPName.Attributes.Add("readonly", "readonly")
                            txtTypeHeader.Attributes.Add("readonly", "readonly")
                            txtBrandHeader.Attributes.Add("readonly", "readonly")

                            Session("TotalFileSize") = 0
                            pnlAddTerm.Visible = False



                            If String.IsNullOrEmpty(Session("PurchaseOrderEdit.Code")) Then
                                Response.Redirect("PurchaseOrder_View.aspx")
                            End If

                            Dim PkId As String = Session("PurchaseOrderEdit.Code")

                            Dim cPurchaseOrder As New clsPurchasing
                            cPurchaseOrder.Pk_MsPurchaseOrder = PkId
                            If cPurchaseOrder.RetrievePurchaseOrderbypk(strErrorMessage) Then
                                txtPOCode.Text = cPurchaseOrder.PurchaseOrderCode
                                txtPODate.Text = cPurchaseOrder.PurchaseOrderDate.ToString("dd-MMM-yyyy")
                                txtQuote.Text = cPurchaseOrder.QuotationPO
                                txtSupplier.Text = cPurchaseOrder.SupplierNamePO
                                hfSupplier.Value = cPurchaseOrder.FKSupplier
                                ddlPaymentTerm.SelectedValue = cPurchaseOrder.PaymentTermPO
                                txtPhone.Text = cPurchaseOrder.PhonePO
                                txtTerm.Text = cPurchaseOrder.TermDaysPO
                                txtFax.Text = cPurchaseOrder.FaxPO
                                txtDeliveryDate.Text = cPurchaseOrder.DeliveryDatePO.ToString("dd-MMM-yyyy")
                                txtEmail.Text = cPurchaseOrder.EmailPO
                                hfPlant.Value = cPurchaseOrder.FkPlant
                                txtPlant.Text = cPurchaseOrder.PlantCodePO
                                hfAttention.Value = cPurchaseOrder.FKAttentionPO
                                txtAttention.Text = cPurchaseOrder.AttentionName
                                txtSubtotalPO.Text = cPurchaseOrder.SubtotalPO
                                txtPPN.Text = cPurchaseOrder.PPNPO
                                txtPPNValue.Text = cPurchaseOrder.PPNPOValue
                                txtPPH.Text = cPurchaseOrder.PPHPO
                                txtPPHValue.Text = cPurchaseOrder.PPHPOValue

                                txtGrandTotal.Text = cPurchaseOrder.GrandTotalPO

                                txtDeliveryPO.Text = cPurchaseOrder.DeliveryAddressPO.Replace("[newline]", Environment.NewLine)
                                hfCurrency.Value = cPurchaseOrder.FKCurrencyPO
                                txtCurrency.Text = cPurchaseOrder.CurrencyName
                                txtDescription.Text = cPurchaseOrder.DescriptionPurchaseOrder.Replace("[newline]", Environment.NewLine)

                                lblApprovalStatus.Text = cPurchaseOrder.ApprovalStatusPO

                                'If ddlPaymentTerm.SelectedValue = 3 Then
                                '    txtTerm.Enabled = True
                                'ElseIf ddlPaymentTerm.SelectedValue = 4 Then
                                '    txtTerm.Enabled = True
                                'Else
                                '    txtTerm.Enabled = False
                                'End If

                                Dim dsDataDetail As New DataTable
                                If cPurchaseOrder.RetrievePurchaseOrderPR(dsDataDetail, strErrorMessage) Then

                                    ViewState("dtAccount") = dsDataDetail
                                    If dsDataDetail.Rows.Count = 0 Then
                                        dsDataDetail.Rows.Add()
                                        gvPR.DataSource = dsDataDetail
                                        gvPR.DataBind()

                                    Else
                                        gvPR.DataSource = dsDataDetail
                                        gvPR.DataBind()
                                    End If
                                End If

                                Dim dsDataItem As New DataTable
                                If cPurchaseOrder.RetrievePurchaseOrderItem(dsDataItem, strErrorMessage) Then

                                    ViewState("PurchaseOrder_New.dtItem") = dsDataItem
                                    If dsDataItem.Rows.Count = 0 Then
                                        dsDataItem.Rows.Add()
                                        gvItem.DataSource = dsDataItem
                                        gvItem.DataBind()

                                    Else
                                        gvItem.DataSource = dsDataItem
                                        gvItem.DataBind()
                                    End If
                                End If


                                Dim o_dsInventoryDocumentDetail As New DataSet
                                If cPurchaseOrder.PODocumentDetail_get_by_pk(o_dsInventoryDocumentDetail, strErrorMessage) Then

                                    ViewState("Document_Edit.o_dtInventoryDocumentDetail") = ""
                                    Dim o_dtInventoryDocumentDetail As DataTable = o_dsInventoryDocumentDetail.Tables(0)

                                    Dim TotalFileSize As Integer
                                    For Each drDocument As DataRow In o_dtInventoryDocumentDetail.Rows
                                        TotalFileSize += drDocument.Item("FileSize")
                                    Next
                                    Session("TotalFileSize") = TotalFileSize

                                    ViewState("Document_Edit.o_dtInventoryDocumentDetail") = o_dtInventoryDocumentDetail
                                    If o_dtInventoryDocumentDetail.Rows.Count = 0 Then
                                        o_dtInventoryDocumentDetail.Rows.Add()
                                        gvDocumentDetailNew.DataSource = o_dtInventoryDocumentDetail
                                        gvDocumentDetailNew.DataBind()
                                        gvDocumentDetailNew.Rows(0).Cells(4).Visible = False
                                        gvDocumentDetailNew.Rows(0).Cells(3).Visible = False
                                    Else
                                        gvDocumentDetailNew.DataSource = o_dtInventoryDocumentDetail
                                        gvDocumentDetailNew.DataBind()
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                InitializeDSTermIn()

                                ViewState("SortExpression") = "Level_PurchaseOrderTerm ASC"


                                Dim dsTerm As New DataSet
                                If cPurchaseOrder.RetreivePurchaseOrderTermin(dsTerm, strErrorMessage) Then
                                    Dim dtPurchaseOrder As DataTable = ViewState("PurchaseOrder_Edit.dtTerm")

                                    For Each row1 As DataRow In dsTerm.Tables(0).Rows
                                        dtPurchaseOrder.Rows.Add(row1.Item("Level_PurchaseOrderTerm"), row1.Item("Description_PurchaseOrderTerm"), row1.Item("PaymentPercent_PurchaseOrderTerm"), row1.Item("PaymentValue_PurchaseOrderTerm"))
                                        ViewState("TotalPercent") += row1.Item("PaymentPercent_PurchaseOrderTerm")
                                    Next

                                    ViewState("PurchaseOrder_Edit.dtTerm") = dtPurchaseOrder

                                    gvTermIn.DataSource = dsTerm.Tables(0)
                                    gvTermIn.DataBind()
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If


                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsPurchasing
                            cAuditTrail.PICByPurchaseOrder = Session("UserPK")
                            cAuditTrail.PICDatePurchaseOrder = Date.Now
                            cAuditTrail.PagePurchaseOrder = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionPO = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailPurchaseOrder(strErrorMessage) Then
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
            If String.IsNullOrEmpty(txtPRCode.Text) Then
                strErrorMessage += "Purchase Request Code Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtAccount")

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If hfPurchaseRequest.Value = dtHeader.Rows(i).Item("FK_TrPurchaseRequestHeader").ToString And hfPPName.Value = dtHeader.Rows(i).Item("FK_MsPurchasePart").ToString Then
                    Throw New Exception("Purchase Request And Purchase Part Already Selected.")
                End If
            Next


            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If dtHeader.Rows(i).Item("FK_TrPurchaseRequestHeader").ToString = hfPurchaseRequest.Value Then
                    If dtHeader.Rows(i).Item("PurchaseRequestCode").ToString = txtPRCode.Text Then
                        If dtHeader.Rows(i).Item("PurchaseRequestDate").ToString = txtPRDate.Text Then
                            If dtHeader.Rows(i).Item("DepartmentName").ToString = txtPRDept.Text Then
                                If dtHeader.Rows(i).Item("FK_MsPurchasePart").ToString = hfPPName.Value Then
                                    If dtHeader.Rows(i).Item("PurchasePartName").ToString = txtPPName.Text Then
                                        If dtHeader.Rows(i).Item("Type").ToString = txtTypeHeader.Text Then
                                            If dtHeader.Rows(i).Item("BrandName").ToString = txtBrandHeader.Text Then
                                                If dtHeader.Rows(i).Item("Description_PR").ToString = txtDescriptionPR.Text Then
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

            Next


            If ViewState("PurchaseOrder_Edit.dtTerm") IsNot Nothing Then

                Dim dtTermIn As DataTable = DirectCast(ViewState("PurchaseOrder_Edit.dtTerm"), DataTable)

                dtTermIn.Rows.Clear()
                BindTermIn()
                CalcPercent()

            End If


            Dim cPurchaseRequest As New clsPurchasing
            cPurchaseRequest.Pk_MsPurchaseRequest = hfPurchaseRequest.Value
            cPurchaseRequest.FkPurchasePart = hfPPName.Value

            ''''''''''''''Start Of Detail Zone''''''''''''''
            Dim dsDetail As New DataSet
            If cPurchaseRequest.RetrievePurchaseRequestDetailDataSet(dsDetail, strErrorMessage) Then
                Dim dtItem As New DataTable
                dtItem = ViewState("PurchaseOrder_New.dtItem")
                If dtItem.Rows.Count = 1 Then
                    If String.IsNullOrEmpty(dtItem.Rows(0).Item("FK_TrPurchaseRequestHeader").ToString) Then
                        dtItem.Rows.RemoveAt(0)
                    End If
                End If
                For i As Integer = 0 To dsDetail.Tables(0).Rows.Count - 1
                    dtItem.Rows.Add()
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("FK_TrPurchaseRequestHeader") = hfPurchaseRequest.Value
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("PurchaseRequestCode") = txtPRCode.Text
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("Fk_MsPurchasePart") = dsDetail.Tables(0).Rows(i).Item("Fk_MsPurchasePart")
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("PurchasePartName") = dsDetail.Tables(0).Rows(i).Item("PurchasePartName")

                    dtItem.Rows(dtItem.Rows.Count - 1).Item("Type") = dsDetail.Tables(0).Rows(i).Item("Type")
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("BrandName") = dsDetail.Tables(0).Rows(i).Item("BrandName")

                    dtItem.Rows(dtItem.Rows.Count - 1).Item("Quantity") = dsDetail.Tables(0).Rows(i).Item("QuantityPRPO")


                    dtItem.Rows(dtItem.Rows.Count - 1).Item("NeededDate") = Format(dsDetail.Tables(0).Rows(i).Item("NeededDate"), "dd MMM yyyy")
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("Price") = "0"
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("DiscountPercentageItem") = "0"
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("DiscountItem") = "0"
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("ServiceFee") = "0"
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("OtherExpense") = "0"
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("SubTotal") = "0"
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("Asset") = "Non Asset"

                    dtItem.Rows(dtItem.Rows.Count - 1).Item("DescriptionDetailPR") = dsDetail.Tables(0).Rows(i).Item("DescriptionDetailPR")




                Next

                ViewState("PurchaseOrder_New.dtItem") = dtItem
                gvItem.DataSource = dtItem
                gvItem.DataBind()


                Dim dr As DataRow
                dr = dtHeader.NewRow()
                dr("FK_TrPurchaseRequestHeader") = hfPurchaseRequest.Value
                dr("PurchaseRequestCode") = txtPRCode.Text
                dr("PurchaseRequestDate") = txtPRDate.Text
                dr("DepartmentName") = txtPRDept.Text

                dr("FK_MsPurchasePart") = hfPPName.Value

                dr("PurchasePartName") = txtPPName.Text
                dr("Type") = txtTypeHeader.Text
                dr("BrandName") = txtBrandHeader.Text
                dr("Description_PR") = txtDescriptionPR.Text


                dtHeader.Rows.Add(dr)

                hfPurchaseRequest.Value = ""
                txtPRCode.Text = ""
                txtPRDate.Text = ""
                txtPRDept.Text = ""
                hfPPName.Value = ""
                txtPPName.Text = ""
                txtTypeHeader.Text = ""
                txtBrandHeader.Text = ""
                txtDescriptionPR.Text = ""


                If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
                    dtHeader.Rows.RemoveAt(0)
                End If

                ViewState("dtAccount") = dtHeader
                gvPR.DataSource = dtHeader
                gvPR.DataBind()




            Else
                Throw New Exception(strErrorMessage)
            End If
            ''''''''''''''End Of Detail Zone''''''''''''''

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub



    Protected Sub gvPr_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvPR.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub



    Protected Sub gvPR_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvPR.RowDeleting
        Try
            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtAccount")
            Dim FkPurchaseRequest As String = dtHeader.Rows(e.RowIndex).Item("FK_TrPurchaseRequestHeader")
            Dim FkPurchasePart As String = dtHeader.Rows(e.RowIndex).Item("FK_MsPurchasePart")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("dtAccount") = dtHeader

                gvPR.DataSource = dtHeader
                gvPR.DataBind()
                gvPR.Rows(0).Cells(8).Visible = False
                gvPR.Rows(0).Cells(9).Visible = False
            Else
                ViewState("dtAccount") = dtHeader
                gvPR.DataSource = dtHeader
                gvPR.DataBind()
            End If


            If ViewState("PurchaseOrder_Edit.dtTerm") IsNot Nothing Then

                Dim dtTermIn As DataTable = DirectCast(ViewState("PurchaseOrder_Edit.dtTerm"), DataTable)

                dtTermIn.Rows.Clear()
                BindTermIn()
                CalcPercent()

                ''''''''''''''Start Of Detail Zone''''''''''''''
                Dim dtItem2 As New DataTable
                dtItem2 = ViewState("PurchaseOrder_New.dtItem")
                For i As Integer = dtItem2.Rows.Count - 1 To 0 Step -1
                    If dtItem2.Rows(i).Item("FK_TrPurchaseRequestHeader") = FkPurchaseRequest And dtItem2.Rows(i).Item("FK_MsPurchasePart") = FkPurchasePart Then
                        dtItem2.Rows.RemoveAt(i)
                    End If
                Next

                ViewState("PurchaseOrder_New.dtItem") = dtItem2
                gvItem.DataSource = dtItem2
                gvItem.DataBind()
                CountTransaction()


                Dim SubTotal As Decimal = 0
                Dim fee As Decimal = 0
                Dim Other As Decimal = 0
                For i As Integer = 0 To dtItem2.Rows.Count - 1
                    SubTotal = SubTotal + dtItem2.Rows(i).Item("SubTotal")

                Next
                txtSubtotalPO.Text = FormatNumber(SubTotal, 2)


                Dim Discount As Decimal = 0
                Dim PPN As Decimal = 0
                Dim PPH As Decimal = 0
                Dim DiscountValue As Decimal = 0
                Dim PPNValue As Decimal = 0
                Dim PPHValue As Decimal = 0
                Dim ServiceFee As Decimal = 0

                If String.IsNullOrEmpty(txtPPN.Text) Then txtPPN.Text = "0"
                If String.IsNullOrEmpty(txtPPH.Text) Then txtPPH.Text = "0"


                ServiceFee = fee

                PPN = txtPPN.Text
                PPH = txtPPH.Text


                PPNValue = (SubTotal) * (PPN / 100)
                txtPPNValue.Text = FormatNumber(PPNValue, 2)

                'PPHValue = ServiceFee * (PPH / 100)
                'txtPPHValue.Text = FormatNumber(PPHValue, 0)


                PPHValue = (SubTotal) * (PPH / 100)
                txtPPHValue.Text = FormatNumber(PPHValue, 2)



                txtGrandTotal.Text = FormatNumber((SubTotal) + PPNValue - PPHValue, 2)

            End If



        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub



    Protected Sub gvPR_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvPR.RowEditing
        Try
            gvPR.EditIndex = e.NewEditIndex
            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtAccount")
            gvPR.DataSource = dtHeader
            gvPR.DataBind()
            Dim RefNo1 As HiddenField = gvPR.Rows(gvPR.EditIndex).FindControl("hfPR")
            Dim RefNo2 As HiddenField = gvPR.Rows(gvPR.EditIndex).FindControl("hfPPNameDetail")
            'Dim RefNo2 As Label = gvPR.Rows(gvPR.EditIndex).FindControl("lblPurchaseRequestName")
            'Dim RefNo3 As Label = gvPR.Rows(gvPR.EditIndex).FindControl("lblQuantity")
            'Dim RefNo4 As Label = gvPR.Rows(gvPR.EditIndex).FindControl("lblNeededDate")
            'Dim RefNo5 As Label = gvPR.Rows(gvPR.EditIndex).FindControl("lblDescriptionDetail")
            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("FK_TrPurchaseRequestHeader") = RefNo1.Value And dtHeader.Rows(i).Item("FK_MsPurchasePart") = RefNo2.Value) Then
                        hfPurchaseRequest.Value = dtHeader.Rows(i).Item("FK_TrPurchaseRequestHeader")
                        txtPRCode.Text = dtHeader.Rows(i).Item("PurchaseRequestCode")
                        txtPRDate.Text = dtHeader.Rows(i).Item("PurchaseRequestDate")
                        txtPRDept.Text = dtHeader.Rows(i).Item("DepartmentName")
                        hfPPName.Value = dtHeader.Rows(i).Item("FK_MsPurchasePart")
                        txtPPName.Text = dtHeader.Rows(i).Item("PurchasePartName")
                        txtTypeHeader.Text = dtHeader.Rows(i).Item("Type")
                        txtBrandHeader.Text = dtHeader.Rows(i).Item("BrandName")

                        txtDescriptionPR.Text = dtHeader.Rows(i).Item("Description_PR")
                        dtHeader.Rows.Remove(dtHeader.Rows(i))
                        Exit For
                    End If
                Next
            End If


            If ViewState("PurchaseOrder_Edit.dtTerm") IsNot Nothing Then

                Dim dtTermIn As DataTable = DirectCast(ViewState("PurchaseOrder_Edit.dtTerm"), DataTable)

                dtTermIn.Rows.Clear()
                BindTermIn()
                CalcPercent()

                ''''''''''''''Start Of Detail Zone''''''''''''''
                Dim dtItem2 As New DataTable
                dtItem2 = ViewState("PurchaseOrder_New.dtItem")
                For i As Integer = dtItem2.Rows.Count - 1 To 0 Step -1
                    If dtItem2.Rows(i).Item("FK_TrPurchaseRequestHeader") = hfPurchaseRequest.Value And dtItem2.Rows(i).Item("FK_MsPurchasePart") = hfPPName.Value Then
                        dtItem2.Rows.RemoveAt(i)
                    End If
                Next

                ViewState("PurchaseOrder_New.dtItem") = dtItem2
                gvItem.DataSource = dtItem2
                gvItem.DataBind()
                CountTransaction()


                Dim SubTotal As Decimal = 0
                Dim fee As Decimal = 0
                Dim Other As Decimal = 0
                For i As Integer = 0 To dtItem2.Rows.Count - 1
                    SubTotal = SubTotal + dtItem2.Rows(i).Item("SubTotal")

                Next
                txtSubtotalPO.Text = FormatNumber(SubTotal, 2)


                Dim Discount As Decimal = 0
                Dim PPN As Decimal = 0
                Dim PPH As Decimal = 0
                Dim DiscountValue As Decimal = 0
                Dim PPNValue As Decimal = 0
                Dim PPHValue As Decimal = 0
                Dim ServiceFee As Decimal = 0

                If String.IsNullOrEmpty(txtPPN.Text) Then txtPPN.Text = "0"
                If String.IsNullOrEmpty(txtPPH.Text) Then txtPPH.Text = "0"


                ServiceFee = fee

                PPN = txtPPN.Text
                PPH = txtPPH.Text


                PPNValue = (SubTotal) * (PPN / 100)
                txtPPNValue.Text = FormatNumber(PPNValue, 2)

                'PPHValue = ServiceFee * (PPH / 100)
                'txtPPHValue.Text = FormatNumber(PPHValue, 0)


                PPHValue = (SubTotal) * (PPH / 100)
                txtPPHValue.Text = FormatNumber(PPHValue, 2)



                txtGrandTotal.Text = FormatNumber((SubTotal) + PPNValue - PPHValue, 2)

            End If


            gvPR.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtHeader.NewRow()

                dr("FK_TrPurchaseRequestHeader") = ""
                dr("PurchaseRequestCode") = ""
                dr("PurchaseRequestDate") = ""
                dr("DepartmentName") = ""

                dr("FK_MsPurchasePart") = ""
                dr("PurchasePartName") = ""
                dr("Type") = ""
                dr("BrandName") = ""

                dr("Description_PR") = ""

                dtHeader.Rows.Add(dr)

                ViewState("dtAccount") = dtHeader

                gvPR.DataSource = dtHeader
                gvPR.DataBind()
                gvPR.Rows(0).Cells(8).Visible = False
                gvPR.Rows(0).Cells(9).Visible = False
            Else
                ViewState("dtAccount") = dtHeader
                gvPR.DataSource = dtHeader
                gvPR.DataBind()
                gvPR.Rows(0).Cells(8).Visible = False
                gvPR.Rows(0).Cells(9).Visible = False
            End If


        Catch ex As Exception
            gvPR.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub

    Protected Sub gvDocumentDetailNew_RowCommand(ByVal sender As Object, ByVal e As GridViewCommandEventArgs) Handles gvDocumentDetailNew.RowCommand
        Try
            If e.CommandName.Equals("AddNew") Then
                Dim FUNewDocument As FileUpload = CType(gvDocumentDetailNew.FooterRow.FindControl("FUNewDocument"), FileUpload)
                Dim txtDocumentNo As TextBox = gvDocumentDetailNew.FooterRow.FindControl("txtDocumentNo")

                'If txtDocumentNo.Text = "" Then
                If FUNewDocument.HasFile Then

                    'Dim allowdFile As String() = {".PDF", ".JPG", ".JPEG", ".TIFF"}
                    Dim allowdFile As String() = {".PDF", ".TIFF"}
                    'Here we are allowing only excel file so verifying selected file pdf or not
                    Dim FileExt As String = System.IO.Path.GetExtension(FUNewDocument.PostedFile.FileName).ToUpper
                    'Check whether selected file is valid extension or not
                    Dim isValidFile As Boolean = allowdFile.Contains(FileExt)

                    If txtDocumentNo.Text <> "" Then

                        If Not isValidFile Then
                            strErrorMessage += "File Must be In PDF Or TIFF Format.<br />"
                        Else
                            Dim FileSize As Integer = FUNewDocument.PostedFile.ContentLength
                            Dim TotalFileSize As Integer = Session("TotalFileSize")
                            TotalFileSize += FileSize

                            If FileSize <= 10485760 And TotalFileSize <= 10485760 Then
                                Dim o_dtInventoryDocumentDetail As New DataTable
                                o_dtInventoryDocumentDetail = ViewState("Document_Edit.o_dtInventoryDocumentDetail")

                                If Not String.IsNullOrEmpty(o_dtInventoryDocumentDetail.Rows(0).Item(0).ToString) Then
                                    o_dtInventoryDocumentDetail.Rows.Add()
                                Else
                                    gvDocumentDetailNew.Rows(0).Cells(4).Visible = True
                                    gvDocumentDetailNew.Rows(0).Cells(3).Visible = True
                                End If

                                o_dtInventoryDocumentDetail.Rows(o_dtInventoryDocumentDetail.Rows.Count - 1).Item("documentNo") = txtDocumentNo.Text
                                o_dtInventoryDocumentDetail.Rows(o_dtInventoryDocumentDetail.Rows.Count - 1).Item("fileName") = FUNewDocument.FileName
                                o_dtInventoryDocumentDetail.Rows(o_dtInventoryDocumentDetail.Rows.Count - 1).Item("isiFile") = FUNewDocument.FileBytes
                                o_dtInventoryDocumentDetail.Rows(o_dtInventoryDocumentDetail.Rows.Count - 1).Item("FileSize") = FileSize

                                Session("TotalFileSize") = TotalFileSize
                                gvDocumentDetailNew.DataSource = o_dtInventoryDocumentDetail
                                gvDocumentDetailNew.DataBind()
                            Else
                                strErrorMessage += "Attachment file size should Not be greater Then 10 MB!. <br />"
                            End If
                        End If
                    Else
                        strErrorMessage += "Please Fill Document No"
                    End If
                Else
                    strErrorMessage += "Please Choose File To Upload"
                End If
                'Else
                '  strErrorMessage += "No Must Be Filled"
                'End If
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvDocumentDetailNew_RowDeleting(ByVal sender As Object, ByVal e As GridViewDeleteEventArgs) Handles gvDocumentDetailNew.RowDeleting
        Try
            Dim o_dtInventoryDocumentDetail As New DataTable
            o_dtInventoryDocumentDetail = ViewState("Document_Edit.o_dtInventoryDocumentDetail")
            Dim TotalFileSize As Integer = Session("TotalFileSize")
            Session("TotalFileSize") = TotalFileSize - o_dtInventoryDocumentDetail.Rows(e.RowIndex).Item("FileSize")
            o_dtInventoryDocumentDetail.Rows.RemoveAt(e.RowIndex)

            If o_dtInventoryDocumentDetail.Rows.Count = 0 Then
                o_dtInventoryDocumentDetail.Rows.Add()

                ViewState("Document_Edit.o_dtInventoryDocumentDetail") = o_dtInventoryDocumentDetail

                gvDocumentDetailNew.DataSource = o_dtInventoryDocumentDetail
                gvDocumentDetailNew.DataBind()

                gvDocumentDetailNew.Rows(0).Cells(4).Visible = False
                gvDocumentDetailNew.Rows(0).Cells(3).Visible = False
            Else
                ViewState("Document_Edit.o_dtInventoryDocumentDetail") = o_dtInventoryDocumentDetail

                gvDocumentDetailNew.DataSource = o_dtInventoryDocumentDetail
                gvDocumentDetailNew.DataBind()
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvDocumentDetailNew_RowEditing(ByVal sender As Object, ByVal e As GridViewEditEventArgs) Handles gvDocumentDetailNew.RowEditing
        Try

            gvDocumentDetailNew.EditIndex = e.NewEditIndex

            Dim o_dtInventoryDocumentDetail As New DataTable

            o_dtInventoryDocumentDetail = ViewState("Document_Edit.o_dtInventoryDocumentDetail")
            gvDocumentDetailNew.DataSource = o_dtInventoryDocumentDetail
            gvDocumentDetailNew.DataBind()

            Dim FUDocument As FileUpload = CType(gvDocumentDetailNew.Rows(gvDocumentDetailNew.EditIndex).FindControl("FUDocument"), FileUpload)
            Dim txtDocumentNoEdit As TextBox = gvDocumentDetailNew.Rows(gvDocumentDetailNew.EditIndex).FindControl("txtDocumentNoEdit")


        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvDocumentDetailNew_RowUpdating(ByVal sender As Object, ByVal e As GridViewUpdateEventArgs) Handles gvDocumentDetailNew.RowUpdating
        Try
            Dim o_dtInventoryDocumentDetail As New DataTable
            o_dtInventoryDocumentDetail = ViewState("Document_Edit.o_dtInventoryDocumentDetail")

            Dim FUDocument As FileUpload = CType(gvDocumentDetailNew.Rows(gvDocumentDetailNew.EditIndex).FindControl("FUDocument"), FileUpload)
            Dim txtDocumentNoEdit As TextBox = gvDocumentDetailNew.Rows(gvDocumentDetailNew.EditIndex).FindControl("txtDocumentNoEdit")

            strErrorMessage = ""
            If String.IsNullOrEmpty(txtDocumentNoEdit.Text) Then
                strErrorMessage += "Please Fill Document No.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim FileSize As Integer = FUDocument.PostedFile.ContentLength
            Dim TotalFileSize As Integer = Session("TotalFileSize")
            TotalFileSize -= o_dtInventoryDocumentDetail.Rows(gvDocumentDetailNew.EditIndex).Item("FileSize")
            TotalFileSize += FileSize

            If FileSize <= 10485760 And TotalFileSize <= 10485760 Then

                o_dtInventoryDocumentDetail.Rows(gvDocumentDetailNew.EditIndex).Item("documentNo") = txtDocumentNoEdit.Text
                o_dtInventoryDocumentDetail.Rows(o_dtInventoryDocumentDetail.Rows.Count - 1).Item("fileName") = FUDocument.FileName
                o_dtInventoryDocumentDetail.Rows(gvDocumentDetailNew.EditIndex).Item("isiFile") = FUDocument.FileBytes
                o_dtInventoryDocumentDetail.Rows(gvDocumentDetailNew.EditIndex).Item("FileSize") = FileSize


                ViewState("Document_Edit.o_dtInventoryDocumentDetail") = o_dtInventoryDocumentDetail

                gvDocumentDetailNew.EditIndex = -1
                gvDocumentDetailNew.DataSource = o_dtInventoryDocumentDetail
                gvDocumentDetailNew.DataBind()
                Session("TotalFileSize") = TotalFileSize

            Else
                strErrorMessage += "Attachment file size should Not be greater Then 10 MB!. <br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvDocumentDetailNew_RowCancelingEdit(ByVal sender As Object, ByVal e As GridViewCancelEditEventArgs) Handles gvDocumentDetailNew.RowCancelingEdit
        Try
            gvDocumentDetailNew.EditIndex = -1
            Dim dtItem As New DataTable
            dtItem = ViewState("Document_Edit.o_dtInventoryDocumentDetail")
            gvDocumentDetailNew.DataSource = dtItem
            gvDocumentDetailNew.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvDocumentDetailNew_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvDocumentDetailNew.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then
                Dim strScript As String = ""

                Dim txtDocumentNo As TextBox = e.Row.FindControl("txtDocumentNo")
                Dim txtFileName As TextBox = e.Row.FindControl("txtFileName")

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub LnkDocument_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim row As GridViewRow = DirectCast(DirectCast(sender, Control).Parent.Parent, GridViewRow)
            Dim rowIndex As Int16 = row.DataItemIndex
            Dim myByteList As Byte() = DirectCast(ViewState("Document_Edit.o_dtInventoryDocumentDetail").Rows(rowIndex).Item("isiFile"), Byte())

            Response.AddHeader("content-disposition", "attachment;filename=" &
                               ViewState("Document_Edit.o_dtInventoryDocumentDetail").Rows(rowIndex).Item("FileName"))
            Response.Charset = ""
            Me.EnableViewState = False
            Response.ContentType = ""
            Response.BinaryWrite(myByteList)
            Response.End()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub ddlPaymentTerm_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlPaymentTerm.SelectedIndexChanged
        'If ddlPaymentTerm.SelectedValue = 3 Then
        '    txtTerm.Enabled = True
        'ElseIf ddlPaymentTerm.SelectedValue = 4 Then
        '    txtTerm.Enabled = True
        'Else
        '    txtTerm.Enabled = False
        '    txtTerm.Text = 0
        'End If
    End Sub

    Protected Sub txtSupplier_TextChanged(sender As Object, e As EventArgs) Handles txtSupplier.TextChanged
        Session("FkSupplier") = hfSupplier.Value
        btnBrowseAtt.Enabled = True

        Dim cSuppplier As New clsPurchasing
        cSuppplier.PkMsSupplier = hfSupplier.Value
        If cSuppplier.RetrieveSuppliers(strErrorMessage) Then
            txtPhone.Text = cSuppplier.SupplierPhone
            txtFax.Text = cSuppplier.SupplierFax
            txtEmail.Text = cSuppplier.Email
            ddlPaymentTerm.SelectedValue = cSuppplier.PaymentTerm
            txtTerm.Text = cSuppplier.Days


            'If ddlPaymentTerm.SelectedValue = 3 Then
            '    txtTerm.Enabled = True
            'ElseIf ddlPaymentTerm.SelectedValue = 4 Then
            '    txtTerm.Enabled = True
            'Else
            '    txtTerm.Enabled = False
            '    txtTerm.Text = 0
            'End If
        End If
    End Sub

    Protected Sub txtPlant_TextChanged(sender As Object, e As EventArgs) Handles txtPlant.TextChanged
        Dim cPlant As New clsBranch
        cPlant.PkBranch = hfPlant.Value
        If cPlant.RetrieveBranchPK(strErrorMessage) Then
            txtDeliveryPO.Text = cPlant.Address
        End If

    End Sub



    Protected Sub gvItem_RowEditing(ByVal sender As Object, ByVal e As GridViewEditEventArgs)
        Try
            gvItem.EditIndex = e.NewEditIndex
            Dim dtItem As New DataTable
            dtItem = ViewState("PurchaseOrder_New.dtItem")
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
            dtItem = ViewState("PurchaseOrder_New.dtItem")

            Dim txtQuantityEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtQuantityEdit")

            Dim txtPriceEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtPriceEdit")

            Dim txtDiscountEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtDiscountEdit")

            Dim txtDiscountPercentEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtDiscountPercentEdit")

            Dim txtServiceFeeEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtServiceFeeEdit")

            Dim txtOtherExpenseEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtOtherExpenseEdit")

            Dim txtSubTotalEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtSubTotalEdit")

            Dim ddlAssetEdit As DropDownList = gvItem.Rows(gvItem.EditIndex).FindControl("ddlAssetEdit")

            Dim txtDescriptionDetailPREdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtDescriptionDetailPREdit")

            Dim hfPurchaseRequestEdit As HiddenField = gvItem.Rows(gvItem.EditIndex).FindControl("hfPurchaseRequestEdit")
            Dim hfItemEdit As HiddenField = gvItem.Rows(gvItem.EditIndex).FindControl("hfItemEdit")

            strErrorMessage = ""
            If String.IsNullOrEmpty(txtPriceEdit.Text) Then
                strErrorMessage += "Price Must Be Filled In.<br />"
            Else
                If Not IsNumeric(txtPriceEdit.Text) Then
                    strErrorMessage += "Price Must Be Numeric Only.<br />"
                End If
            End If
            If Not String.IsNullOrEmpty(txtOtherExpenseEdit.Text) Then
                If Not IsNumeric(txtOtherExpenseEdit.Text) Then
                    strErrorMessage += "Other Expense Must Be Numeric Only.<br />"
                End If
            Else
                txtOtherExpenseEdit.Text = "0"
            End If


            Dim cPurchaseRequest As New clsPurchasing
            cPurchaseRequest.Pk_MsPurchaseRequest = hfPurchaseRequestEdit.Value
            cPurchaseRequest.FkPurchasePart = hfItemEdit.Value
            cPurchaseRequest.Pk_MsPurchaseOrder = Session("PurchaseOrderEdit.Code")


            ''''''''''''''Start Of Detail Zone''''''''''''''
            Dim dsDetail2 As New DataSet
            If cPurchaseRequest.RetrievePurchaseRequestDetailDataSetPO(dsDetail2, strErrorMessage) Then

                ''''''''''''''Start Of Detail Zone''''''''''''''
                Dim dsDetail As New DataSet
                If cPurchaseRequest.RetrievePurchaseRequestDetailDataSet(dsDetail, strErrorMessage) Then

                    For i As Integer = 0 To dsDetail.Tables(0).Rows.Count - 1
                        If dsDetail.Tables(0).Rows(i).Item("QuantityPRPO") + dsDetail2.Tables(0).Rows(i).Item("QtyPO") < txtQuantityEdit.Text Then
                            strErrorMessage += "Excess Order Quantity.<br/>"
                        End If

                    Next
                End If

            End If





            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            txtSubTotalEdit.Text = (Convert.ToDecimal(txtQuantityEdit.Text) * (Convert.ToDecimal(txtPriceEdit.Text) - (Convert.ToDecimal(txtDiscountEdit.Text)))) + Convert.ToDecimal(txtOtherExpenseEdit.Text) + Convert.ToDecimal(txtServiceFeeEdit.Text)

            dtItem.Rows(gvItem.EditIndex).Item("Quantity") = txtQuantityEdit.Text
            dtItem.Rows(gvItem.EditIndex).Item("Price") = FormatNumber(txtPriceEdit.Text, 2)

            dtItem.Rows(gvItem.EditIndex).Item("DiscountPercentageItem") = FormatNumber(txtDiscountPercentEdit.Text, 2)

            dtItem.Rows(gvItem.EditIndex).Item("DiscountItem") = FormatNumber(txtDiscountEdit.Text, 2)

            dtItem.Rows(gvItem.EditIndex).Item("ServiceFee") = FormatNumber(txtServiceFeeEdit.Text, 2)
            dtItem.Rows(gvItem.EditIndex).Item("OtherExpense") = FormatNumber(txtOtherExpenseEdit.Text, 2)
            dtItem.Rows(gvItem.EditIndex).Item("SubTotal") = FormatNumber(txtSubTotalEdit.Text, 2)
            dtItem.Rows(gvItem.EditIndex).Item("Asset") = ddlAssetEdit.SelectedValue
            dtItem.Rows(gvItem.EditIndex).Item("DescriptionDetailPR") = txtDescriptionDetailPREdit.Text


            Dim SubTotal As Decimal = 0
            For i As Integer = 0 To dtItem.Rows.Count - 1
                SubTotal = SubTotal + dtItem.Rows(i).Item("SubTotal")

            Next
            txtSubtotalPO.Text = FormatNumber(SubTotal, 2)



            Dim PPN As Decimal = 0
            Dim PPH As Decimal = 0
            Dim PPNValue As Decimal = 0
            Dim PPHValue As Decimal = 0


            If String.IsNullOrEmpty(txtPPN.Text) Then txtPPN.Text = "0"
            If String.IsNullOrEmpty(txtPPH.Text) Then txtPPH.Text = "0"


            PPN = txtPPN.Text
            PPH = txtPPH.Text

            PPNValue = (SubTotal) * (PPN / 100)
            txtPPNValue.Text = FormatNumber(PPNValue, 2)
            PPHValue = (SubTotal) * (PPH / 100)
            txtPPHValue.Text = FormatNumber(PPHValue, 2)


            txtGrandTotal.Text = FormatNumber((SubTotal) + PPNValue - PPHValue, 2)


            ViewState("PurchaseOrder_New.dtItem") = dtItem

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
            dtItem = ViewState("PurchaseOrder_New.dtItem")
            gvItem.DataSource = dtItem
            gvItem.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub



    Protected Sub txtQuantityEdit_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim dtItem As New DataTable
            dtItem = ViewState("PurchaseOrder_New.dtItem")

            Dim txtQuantityEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtQuantityEdit")

            Dim txtPriceEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtPriceEdit")

            Dim txtDiscountEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtDiscountEdit")

            Dim txtDiscountPercentEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtDiscountPercentEdit")

            Dim txtServiceFeeEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtServiceFeeEdit")

            Dim txtOtherExpenseEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtOtherExpenseEdit")

            Dim txtSubTotalEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtSubTotalEdit")

            Dim ddlAssetEdit As DropDownList = gvItem.Rows(gvItem.EditIndex).FindControl("ddlAssetEdit")

            Dim txtDescriptionDetailPREdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtDescriptionDetailPREdit")


            txtSubTotalEdit.Text = (Convert.ToDecimal(txtQuantityEdit.Text) * (Convert.ToDecimal(txtPriceEdit.Text) - (Convert.ToDecimal(txtDiscountEdit.Text)))) + Convert.ToDecimal(txtOtherExpenseEdit.Text) + Convert.ToDecimal(txtServiceFeeEdit.Text)
            'txtSubTotalEdit.Text = (Convert.ToDecimal(txtQuantityEdit.Text) * (Convert.ToDecimal(txtPriceEdit.Text) - (Convert.ToDecimal(txtDiscountEdit.Text)))) + Convert.ToDecimal(txtOtherExpenseEdit.Text) + Convert.ToDecimal(txtServiceFeeEdit.Text)



            'Dim SubTotal As Decimal = 0
            'Dim fee As Decimal = 0
            ''asd()

            'For i As Integer = 0 To dtItem.Rows.Count - 1
            '    SubTotal = SubTotal + dtItem.Rows(i).Item("SubTotal_PurchaseOrderDetail")
            '    fee = fee + dtItem.Rows(i).Item("ServiceFee_PurchaseOrderDetail")
            'Next
            'txtSubTotal.Text = FormatNumber(SubTotal, 0)
            'txtFee.Text = FormatNumber(fee, 0)

            'Dim Discount As Decimal = 0
            'Dim PPN As Decimal = 0
            'Dim PPH As Decimal = 0
            'Dim DiscountValue As Decimal = 0
            'Dim PPNValue As Decimal = 0
            'Dim PPHValue As Decimal = 0
            'Dim ServiceFee As Decimal = 0
            'If String.IsNullOrEmpty(txtDiscount.Text) Then txtDiscount.Text = "0"
            'If String.IsNullOrEmpty(txtPPN.Text) Then txtPPN.Text = "0"
            'If String.IsNullOrEmpty(txtPPH.Text) Then txtPPH.Text = "0"
            'If String.IsNullOrEmpty(txtDiscountValue.Text) Then txtDiscountValue.Text = "0"


            'Discount = txtDiscount.Text
            'PPN = txtPPN.Text
            'PPH = txtPPH.Text
            'ServiceFee = fee
            'DiscountValue = txtDiscountValue.Text
            'txtDiscountValue.Text = FormatNumber(DiscountValue, 2)
            'PPNValue = (SubTotal - DiscountValue) * (PPN / 100)
            'txtPPNValue.Text = FormatNumber(PPNValue, 2)

            ''PPHValue = ServiceFee * (PPH / 100)
            ''txtPPHValue.Text = FormatNumber(PPHValue, 0)

            'Dim cVendor As New MsVendor
            'cVendor.Pk = Session("Vendor")

            'If cVendor.RetrieveVendor(strErrorMessage) Then
            '    If cVendor.VendorType = "1" Then
            '        PPHValue = ((ServiceFee * 0.975) * (50 / 100)) * (PPH / 100)
            '        txtPPHValue.Text = FormatNumber(PPHValue, 2)
            '    Else
            '        'PPHValue = ServiceFee * (PPH / 100)
            '        'txtPPHValue.Text = FormatNumber(PPHValue, 2)
            '        PPHValue = (SubTotal - DiscountValue) * (PPH / 100)
            '        txtPPHValue.Text = FormatNumber(PPHValue, 2)
            '    End If
            'Else
            '    Throw New Exception(strErrorMessage)
            'End If

            'txtGrandTotal.Text = FormatNumber((SubTotal - DiscountValue) + PPNValue - PPHValue, 0)

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub



    Protected Sub txtPriceEdit_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim dtItem As New DataTable
            dtItem = ViewState("PurchaseOrder_New.dtItem")

            Dim txtQuantityEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtQuantityEdit")

            Dim txtPriceEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtPriceEdit")

            Dim txtDiscountEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtDiscountEdit")

            Dim txtDiscountPercentEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtDiscountPercentEdit")

            Dim txtServiceFeeEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtServiceFeeEdit")

            Dim txtOtherExpenseEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtOtherExpenseEdit")

            Dim txtSubTotalEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtSubTotalEdit")

            Dim ddlAssetEdit As DropDownList = gvItem.Rows(gvItem.EditIndex).FindControl("ddlAssetEdit")

            Dim txtDescriptionDetailPREdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtDescriptionDetailPREdit")


            txtSubTotalEdit.Text = (Convert.ToDecimal(txtQuantityEdit.Text) * (Convert.ToDecimal(txtPriceEdit.Text) - (Convert.ToDecimal(txtDiscountEdit.Text)))) + Convert.ToDecimal(txtOtherExpenseEdit.Text) + Convert.ToDecimal(txtServiceFeeEdit.Text)
            'txtSubTotalEdit.Text = (Convert.ToDecimal(txtQuantityEdit.Text) * (Convert.ToDecimal(txtPriceEdit.Text) - (Convert.ToDecimal(txtDiscountEdit.Text)))) + Convert.ToDecimal(txtOtherExpenseEdit.Text) + Convert.ToDecimal(txtServiceFeeEdit.Text)



            'Dim SubTotal As Decimal = 0
            'Dim fee As Decimal = 0
            ''asd()

            'For i As Integer = 0 To dtItem.Rows.Count - 1
            '    SubTotal = SubTotal + dtItem.Rows(i).Item("SubTotal_PurchaseOrderDetail")
            '    fee = fee + dtItem.Rows(i).Item("ServiceFee_PurchaseOrderDetail")
            'Next
            'txtSubTotal.Text = FormatNumber(SubTotal, 0)
            'txtFee.Text = FormatNumber(fee, 0)

            'Dim Discount As Decimal = 0
            'Dim PPN As Decimal = 0
            'Dim PPH As Decimal = 0
            'Dim DiscountValue As Decimal = 0
            'Dim PPNValue As Decimal = 0
            'Dim PPHValue As Decimal = 0
            'Dim ServiceFee As Decimal = 0
            'If String.IsNullOrEmpty(txtDiscount.Text) Then txtDiscount.Text = "0"
            'If String.IsNullOrEmpty(txtPPN.Text) Then txtPPN.Text = "0"
            'If String.IsNullOrEmpty(txtPPH.Text) Then txtPPH.Text = "0"
            'If String.IsNullOrEmpty(txtDiscountValue.Text) Then txtDiscountValue.Text = "0"


            'Discount = txtDiscount.Text
            'PPN = txtPPN.Text
            'PPH = txtPPH.Text
            'ServiceFee = fee
            'DiscountValue = txtDiscountValue.Text
            'txtDiscountValue.Text = FormatNumber(DiscountValue, 2)
            'PPNValue = (SubTotal - DiscountValue) * (PPN / 100)
            'txtPPNValue.Text = FormatNumber(PPNValue, 2)

            ''PPHValue = ServiceFee * (PPH / 100)
            ''txtPPHValue.Text = FormatNumber(PPHValue, 0)

            'Dim cVendor As New MsVendor
            'cVendor.Pk = Session("Vendor")

            'If cVendor.RetrieveVendor(strErrorMessage) Then
            '    If cVendor.VendorType = "1" Then
            '        PPHValue = ((ServiceFee * 0.975) * (50 / 100)) * (PPH / 100)
            '        txtPPHValue.Text = FormatNumber(PPHValue, 2)
            '    Else
            '        'PPHValue = ServiceFee * (PPH / 100)
            '        'txtPPHValue.Text = FormatNumber(PPHValue, 2)
            '        PPHValue = (SubTotal - DiscountValue) * (PPH / 100)
            '        txtPPHValue.Text = FormatNumber(PPHValue, 2)
            '    End If
            'Else
            '    Throw New Exception(strErrorMessage)
            'End If

            'txtGrandTotal.Text = FormatNumber((SubTotal - DiscountValue) + PPNValue - PPHValue, 0)

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    Protected Sub txtDiscountEdit_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim dtItem As New DataTable
            dtItem = ViewState("PurchaseOrder_New.dtItem")

            Dim txtQuantityEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtQuantityEdit")

            Dim txtPriceEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtPriceEdit")

            Dim txtDiscountEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtDiscountEdit")

            Dim txtDiscountPercentEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtDiscountPercentEdit")

            Dim txtServiceFeeEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtServiceFeeEdit")

            Dim txtOtherExpenseEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtOtherExpenseEdit")

            Dim txtSubTotalEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtSubTotalEdit")

            Dim ddlAssetEdit As DropDownList = gvItem.Rows(gvItem.EditIndex).FindControl("ddlAssetEdit")

            Dim txtDescriptionDetailPREdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtDescriptionDetailPREdit")


            txtDiscountPercentEdit.Text = Convert.ToDecimal(txtDiscountEdit.Text) / Convert.ToDecimal(txtPriceEdit.Text) * Convert.ToDecimal(100)

            txtDiscountPercentEdit.Enabled = False

            txtSubTotalEdit.Text = (Convert.ToDecimal(txtQuantityEdit.Text) * (Convert.ToDecimal(txtPriceEdit.Text) - (Convert.ToDecimal(txtDiscountEdit.Text)))) + Convert.ToDecimal(txtOtherExpenseEdit.Text) + Convert.ToDecimal(txtServiceFeeEdit.Text)


            'txtSubTotalEdit.Text = (Convert.ToDecimal(txtQuantityEdit.Text) * (Convert.ToDecimal(txtPriceEdit.Text) - (Convert.ToDecimal(txtDiscountEdit.Text)))) + Convert.ToDecimal(txtOtherExpenseEdit.Text) + Convert.ToDecimal(txtServiceFeeEdit.Text)



            'Dim SubTotal As Decimal = 0
            'Dim fee As Decimal = 0
            ''asd()

            'For i As Integer = 0 To dtItem.Rows.Count - 1
            '    SubTotal = SubTotal + dtItem.Rows(i).Item("SubTotal_PurchaseOrderDetail")
            '    fee = fee + dtItem.Rows(i).Item("ServiceFee_PurchaseOrderDetail")
            'Next
            'txtSubTotal.Text = FormatNumber(SubTotal, 0)
            'txtFee.Text = FormatNumber(fee, 0)

            'Dim Discount As Decimal = 0
            'Dim PPN As Decimal = 0
            'Dim PPH As Decimal = 0
            'Dim DiscountValue As Decimal = 0
            'Dim PPNValue As Decimal = 0
            'Dim PPHValue As Decimal = 0
            'Dim ServiceFee As Decimal = 0
            'If String.IsNullOrEmpty(txtDiscount.Text) Then txtDiscount.Text = "0"
            'If String.IsNullOrEmpty(txtPPN.Text) Then txtPPN.Text = "0"
            'If String.IsNullOrEmpty(txtPPH.Text) Then txtPPH.Text = "0"
            'If String.IsNullOrEmpty(txtDiscountValue.Text) Then txtDiscountValue.Text = "0"


            'Discount = txtDiscount.Text
            'PPN = txtPPN.Text
            'PPH = txtPPH.Text
            'ServiceFee = fee
            'DiscountValue = txtDiscountValue.Text
            'txtDiscountValue.Text = FormatNumber(DiscountValue, 2)
            'PPNValue = (SubTotal - DiscountValue) * (PPN / 100)
            'txtPPNValue.Text = FormatNumber(PPNValue, 2)

            ''PPHValue = ServiceFee * (PPH / 100)
            ''txtPPHValue.Text = FormatNumber(PPHValue, 0)

            'Dim cVendor As New MsVendor
            'cVendor.Pk = Session("Vendor")

            'If cVendor.RetrieveVendor(strErrorMessage) Then
            '    If cVendor.VendorType = "1" Then
            '        PPHValue = ((ServiceFee * 0.975) * (50 / 100)) * (PPH / 100)
            '        txtPPHValue.Text = FormatNumber(PPHValue, 2)
            '    Else
            '        'PPHValue = ServiceFee * (PPH / 100)
            '        'txtPPHValue.Text = FormatNumber(PPHValue, 2)
            '        PPHValue = (SubTotal - DiscountValue) * (PPH / 100)
            '        txtPPHValue.Text = FormatNumber(PPHValue, 2)
            '    End If
            'Else
            '    Throw New Exception(strErrorMessage)
            'End If

            'txtGrandTotal.Text = FormatNumber((SubTotal - DiscountValue) + PPNValue - PPHValue, 0)

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    Protected Sub txtDiscountPercentEdit_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim dtItem As New DataTable
            dtItem = ViewState("PurchaseOrder_New.dtItem")

            Dim txtQuantityEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtQuantityEdit")

            Dim txtPriceEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtPriceEdit")

            Dim txtDiscountEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtDiscountEdit")

            Dim txtDiscountPercentEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtDiscountPercentEdit")

            Dim txtServiceFeeEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtServiceFeeEdit")

            Dim txtOtherExpenseEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtOtherExpenseEdit")

            Dim txtSubTotalEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtSubTotalEdit")

            Dim ddlAssetEdit As DropDownList = gvItem.Rows(gvItem.EditIndex).FindControl("ddlAssetEdit")

            Dim txtDescriptionDetailPREdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtDescriptionDetailPREdit")


            txtDiscountEdit.Text = Convert.ToDecimal(txtPriceEdit.Text) * (Convert.ToDecimal(txtDiscountPercentEdit.Text) / Convert.ToDecimal(100))

            txtDiscountEdit.Enabled = False

            txtSubTotalEdit.Text = (Convert.ToDecimal(txtQuantityEdit.Text) * (Convert.ToDecimal(txtPriceEdit.Text) - (Convert.ToDecimal(txtDiscountEdit.Text)))) + Convert.ToDecimal(txtOtherExpenseEdit.Text) + Convert.ToDecimal(txtServiceFeeEdit.Text)



            'Dim SubTotal As Decimal = 0
            'Dim fee As Decimal = 0
            ''asd()

            'For i As Integer = 0 To dtItem.Rows.Count - 1
            '    SubTotal = SubTotal + dtItem.Rows(i).Item("SubTotal_PurchaseOrderDetail")
            '    fee = fee + dtItem.Rows(i).Item("ServiceFee_PurchaseOrderDetail")
            'Next
            'txtSubTotal.Text = FormatNumber(SubTotal, 0)
            'txtFee.Text = FormatNumber(fee, 0)

            'Dim Discount As Decimal = 0
            'Dim PPN As Decimal = 0
            'Dim PPH As Decimal = 0
            'Dim DiscountValue As Decimal = 0
            'Dim PPNValue As Decimal = 0
            'Dim PPHValue As Decimal = 0
            'Dim ServiceFee As Decimal = 0
            'If String.IsNullOrEmpty(txtDiscount.Text) Then txtDiscount.Text = "0"
            'If String.IsNullOrEmpty(txtPPN.Text) Then txtPPN.Text = "0"
            'If String.IsNullOrEmpty(txtPPH.Text) Then txtPPH.Text = "0"
            'If String.IsNullOrEmpty(txtDiscountValue.Text) Then txtDiscountValue.Text = "0"


            'Discount = txtDiscount.Text
            'PPN = txtPPN.Text
            'PPH = txtPPH.Text
            'ServiceFee = fee
            'DiscountValue = txtDiscountValue.Text
            'txtDiscountValue.Text = FormatNumber(DiscountValue, 2)
            'PPNValue = (SubTotal - DiscountValue) * (PPN / 100)
            'txtPPNValue.Text = FormatNumber(PPNValue, 2)

            ''PPHValue = ServiceFee * (PPH / 100)
            ''txtPPHValue.Text = FormatNumber(PPHValue, 0)

            'Dim cVendor As New MsVendor
            'cVendor.Pk = Session("Vendor")

            'If cVendor.RetrieveVendor(strErrorMessage) Then
            '    If cVendor.VendorType = "1" Then
            '        PPHValue = ((ServiceFee * 0.975) * (50 / 100)) * (PPH / 100)
            '        txtPPHValue.Text = FormatNumber(PPHValue, 2)
            '    Else
            '        'PPHValue = ServiceFee * (PPH / 100)
            '        'txtPPHValue.Text = FormatNumber(PPHValue, 2)
            '        PPHValue = (SubTotal - DiscountValue) * (PPH / 100)
            '        txtPPHValue.Text = FormatNumber(PPHValue, 2)
            '    End If
            'Else
            '    Throw New Exception(strErrorMessage)
            'End If

            'txtGrandTotal.Text = FormatNumber((SubTotal - DiscountValue) + PPNValue - PPHValue, 0)

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    Protected Sub txtOtherExpenseEdit_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim dtItem As New DataTable
            dtItem = ViewState("PurchaseOrder_New.dtItem")

            Dim txtQuantityEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtQuantityEdit")

            Dim txtPriceEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtPriceEdit")

            Dim txtDiscountEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtDiscountEdit")

            Dim txtDiscountPercentEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtDiscountPercentEdit")

            Dim txtServiceFeeEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtServiceFeeEdit")

            Dim txtOtherExpenseEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtOtherExpenseEdit")

            Dim txtSubTotalEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtSubTotalEdit")

            Dim ddlAssetEdit As DropDownList = gvItem.Rows(gvItem.EditIndex).FindControl("ddlAssetEdit")

            Dim txtDescriptionDetailPREdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtDescriptionDetailPREdit")


            txtSubTotalEdit.Text = (Convert.ToDecimal(txtQuantityEdit.Text) * (Convert.ToDecimal(txtPriceEdit.Text) - (Convert.ToDecimal(txtDiscountEdit.Text)))) + Convert.ToDecimal(txtOtherExpenseEdit.Text) + Convert.ToDecimal(txtServiceFeeEdit.Text)
            'txtSubTotalEdit.Text = (Convert.ToDecimal(txtQuantityEdit.Text) * (Convert.ToDecimal(txtPriceEdit.Text) - (Convert.ToDecimal(txtDiscountEdit.Text)))) + Convert.ToDecimal(txtOtherExpenseEdit.Text) + Convert.ToDecimal(txtServiceFeeEdit.Text)



            'Dim SubTotal As Decimal = 0
            'Dim fee As Decimal = 0
            ''asd()

            'For i As Integer = 0 To dtItem.Rows.Count - 1
            '    SubTotal = SubTotal + dtItem.Rows(i).Item("SubTotal_PurchaseOrderDetail")
            '    fee = fee + dtItem.Rows(i).Item("ServiceFee_PurchaseOrderDetail")
            'Next
            'txtSubTotal.Text = FormatNumber(SubTotal, 0)
            'txtFee.Text = FormatNumber(fee, 0)

            'Dim Discount As Decimal = 0
            'Dim PPN As Decimal = 0
            'Dim PPH As Decimal = 0
            'Dim DiscountValue As Decimal = 0
            'Dim PPNValue As Decimal = 0
            'Dim PPHValue As Decimal = 0
            'Dim ServiceFee As Decimal = 0
            'If String.IsNullOrEmpty(txtDiscount.Text) Then txtDiscount.Text = "0"
            'If String.IsNullOrEmpty(txtPPN.Text) Then txtPPN.Text = "0"
            'If String.IsNullOrEmpty(txtPPH.Text) Then txtPPH.Text = "0"
            'If String.IsNullOrEmpty(txtDiscountValue.Text) Then txtDiscountValue.Text = "0"


            'Discount = txtDiscount.Text
            'PPN = txtPPN.Text
            'PPH = txtPPH.Text
            'ServiceFee = fee
            'DiscountValue = txtDiscountValue.Text
            'txtDiscountValue.Text = FormatNumber(DiscountValue, 2)
            'PPNValue = (SubTotal - DiscountValue) * (PPN / 100)
            'txtPPNValue.Text = FormatNumber(PPNValue, 2)

            ''PPHValue = ServiceFee * (PPH / 100)
            ''txtPPHValue.Text = FormatNumber(PPHValue, 0)

            'Dim cVendor As New MsVendor
            'cVendor.Pk = Session("Vendor")

            'If cVendor.RetrieveVendor(strErrorMessage) Then
            '    If cVendor.VendorType = "1" Then
            '        PPHValue = ((ServiceFee * 0.975) * (50 / 100)) * (PPH / 100)
            '        txtPPHValue.Text = FormatNumber(PPHValue, 2)
            '    Else
            '        'PPHValue = ServiceFee * (PPH / 100)
            '        'txtPPHValue.Text = FormatNumber(PPHValue, 2)
            '        PPHValue = (SubTotal - DiscountValue) * (PPH / 100)
            '        txtPPHValue.Text = FormatNumber(PPHValue, 2)
            '    End If
            'Else
            '    Throw New Exception(strErrorMessage)
            'End If

            'txtGrandTotal.Text = FormatNumber((SubTotal - DiscountValue) + PPNValue - PPHValue, 0)

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub




    Protected Sub txtServiceFeeEdit_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim dtItem As New DataTable
            dtItem = ViewState("PurchaseOrder_New.dtItem")

            Dim txtQuantityEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtQuantityEdit")

            Dim txtPriceEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtPriceEdit")

            Dim txtDiscountEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtDiscountEdit")

            Dim txtDiscountPercentEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtDiscountPercentEdit")

            Dim txtServiceFeeEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtServiceFeeEdit")

            Dim txtOtherExpenseEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtOtherExpenseEdit")

            Dim txtSubTotalEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtSubTotalEdit")

            Dim ddlAssetEdit As DropDownList = gvItem.Rows(gvItem.EditIndex).FindControl("ddlAssetEdit")

            Dim txtDescriptionDetailPREdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtDescriptionDetailPREdit")


            txtSubTotalEdit.Text = (Convert.ToDecimal(txtQuantityEdit.Text) * (Convert.ToDecimal(txtPriceEdit.Text) - (Convert.ToDecimal(txtDiscountEdit.Text)))) + Convert.ToDecimal(txtOtherExpenseEdit.Text) + Convert.ToDecimal(txtServiceFeeEdit.Text)
            'txtSubTotalEdit.Text = (Convert.ToDecimal(txtQuantityEdit.Text) * (Convert.ToDecimal(txtPriceEdit.Text) - (Convert.ToDecimal(txtDiscountEdit.Text)))) + Convert.ToDecimal(txtOtherExpenseEdit.Text) + Convert.ToDecimal(txtServiceFeeEdit.Text)



            'Dim SubTotal As Decimal = 0
            'Dim fee As Decimal = 0
            ''asd()

            'For i As Integer = 0 To dtItem.Rows.Count - 1
            '    SubTotal = SubTotal + dtItem.Rows(i).Item("SubTotal_PurchaseOrderDetail")
            '    fee = fee + dtItem.Rows(i).Item("ServiceFee_PurchaseOrderDetail")
            'Next
            'txtSubTotal.Text = FormatNumber(SubTotal, 0)
            'txtFee.Text = FormatNumber(fee, 0)

            'Dim Discount As Decimal = 0
            'Dim PPN As Decimal = 0
            'Dim PPH As Decimal = 0
            'Dim DiscountValue As Decimal = 0
            'Dim PPNValue As Decimal = 0
            'Dim PPHValue As Decimal = 0
            'Dim ServiceFee As Decimal = 0
            'If String.IsNullOrEmpty(txtDiscount.Text) Then txtDiscount.Text = "0"
            'If String.IsNullOrEmpty(txtPPN.Text) Then txtPPN.Text = "0"
            'If String.IsNullOrEmpty(txtPPH.Text) Then txtPPH.Text = "0"
            'If String.IsNullOrEmpty(txtDiscountValue.Text) Then txtDiscountValue.Text = "0"


            'Discount = txtDiscount.Text
            'PPN = txtPPN.Text
            'PPH = txtPPH.Text
            'ServiceFee = fee
            'DiscountValue = txtDiscountValue.Text
            'txtDiscountValue.Text = FormatNumber(DiscountValue, 2)
            'PPNValue = (SubTotal - DiscountValue) * (PPN / 100)
            'txtPPNValue.Text = FormatNumber(PPNValue, 2)

            ''PPHValue = ServiceFee * (PPH / 100)
            ''txtPPHValue.Text = FormatNumber(PPHValue, 0)

            'Dim cVendor As New MsVendor
            'cVendor.Pk = Session("Vendor")

            'If cVendor.RetrieveVendor(strErrorMessage) Then
            '    If cVendor.VendorType = "1" Then
            '        PPHValue = ((ServiceFee * 0.975) * (50 / 100)) * (PPH / 100)
            '        txtPPHValue.Text = FormatNumber(PPHValue, 2)
            '    Else
            '        'PPHValue = ServiceFee * (PPH / 100)
            '        'txtPPHValue.Text = FormatNumber(PPHValue, 2)
            '        PPHValue = (SubTotal - DiscountValue) * (PPH / 100)
            '        txtPPHValue.Text = FormatNumber(PPHValue, 2)
            '    End If
            'Else
            '    Throw New Exception(strErrorMessage)
            'End If

            'txtGrandTotal.Text = FormatNumber((SubTotal - DiscountValue) + PPNValue - PPHValue, 0)

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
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
    Protected Sub txtPPH_TextChanged(sender As Object, e As EventArgs) Handles txtPPH.TextChanged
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
            If String.IsNullOrEmpty(txtPOCode.Text) Then
                strErrorMessage += "Purchase Order Code Must Be Filled In.<br/>"
            End If

            If DateDiff(DateInterval.Day, Convert.ToDateTime(txtDeliveryDate.Text.Replace("-", "/")), Convert.ToDateTime(txtPODate.Text.Replace("-", "/"))) >= 0 Then
                strErrorMessage += "Delivery Date Must Be More Than Today.<br />"
            End If


            If ViewState("PurchaseOrder_Edit.dtTerm") Is Nothing Then
                strErrorMessage += "Term Must Be Filled In. <br />"
            End If

            If ViewState("TotalPercent") <> 100 Then
                strErrorMessage += "Percentage Term Must Be Completed 100%. <br />"
            End If

            If gvTermIn.Rows.Count <= 0 Then
                strErrorMessage += "Can't Save Without Term. <br />"
            End If


            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtAccount")
            gvPR.DataSource = dtHeader

            'If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0)) Then
            '    strErrorMessage += "Detail Must Be Add In.<br/>"
            'End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cPurchaseOrder As New clsPurchasing
            cPurchaseOrder.Pk_MsPurchaseOrder = Session("PurchaseOrderEdit.Code")

            'cPurchaseOrder.PurchaseOrderCode = txtPOCode.Text
            cPurchaseOrder.QuotationPO = txtQuote.Text
            cPurchaseOrder.PaymentTermPO = ddlPaymentTerm.SelectedValue
            cPurchaseOrder.TermDaysPO = txtTerm.Text
            cPurchaseOrder.DeliveryDatePO = txtDeliveryDate.Text
            cPurchaseOrder.FkPlant = hfPlant.Value
            cPurchaseOrder.DeliveryAddressPO = txtDeliveryPO.Text
            cPurchaseOrder.DescriptionPurchaseOrder = txtDescription.Text
            cPurchaseOrder.FKSupplier = hfSupplier.Value
            cPurchaseOrder.PhonePO = txtPhone.Text
            cPurchaseOrder.FaxPO = txtFax.Text
            cPurchaseOrder.EmailPO = txtEmail.Text
            cPurchaseOrder.FKAttentionPO = hfAttention.Value
            cPurchaseOrder.FKCurrencyPO = hfCurrency.Value
            cPurchaseOrder.PPNPO = txtPPN.Text
            cPurchaseOrder.PPNPOValue = txtPPNValue.Text
            cPurchaseOrder.PPHPO = txtPPH.Text
            cPurchaseOrder.PPHPOValue = txtPPHValue.Text
            cPurchaseOrder.SubtotalPO = txtSubtotalPO.Text
            cPurchaseOrder.GrandTotalPO = txtGrandTotal.Text

            cPurchaseOrder.dtInventoryDocumentDetail = ViewState("Document_Edit.o_dtInventoryDocumentDetail")

            cPurchaseOrder.dtItem = ViewState("PurchaseOrder_New.dtItem")

            cPurchaseOrder.dtHeaderPO = ViewState("dtAccount")
            cPurchaseOrder.dtTerm = ViewState("PurchaseOrder_Edit.dtTerm")

            If gvTermIn.Rows.Count > 1 Then
                cPurchaseOrder.isTermIn = 1
            Else
                cPurchaseOrder.isTermIn = 0
            End If

            cPurchaseOrder.PICPositionPO = Session("PkPosition")
            cPurchaseOrder.PICByPurchaseOrder = Session("UserPK")
            cPurchaseOrder.PICDatePurchaseOrder = Date.Now

            Dim neededDate As DateTime = Convert.ToDateTime(DirectCast(ViewState("PurchaseOrder_New.dtItem"), DataTable).Rows(0)("NeededDate"))
            Dim deliveryDate As DateTime = Convert.ToDateTime(txtDeliveryDate.Text)

            If (deliveryDate > neededDate) Then
                strErrorMessage += "Delivery Date must be less than Needed Date"
                Throw New Exception(strErrorMessage)
            End If


            If cPurchaseOrder.EditPurchaseOrder(strErrorMessage) Then 'And cPurchaseOrder.CreatePaymentVoucherDetail(strErrorMessage) Then

                If lblApprovalStatus.Text = "Full Approved" Then
                    cPurchaseOrder.EditPurchaseOrderIsFullApproved(strErrorMessage)
                End If

                Dim cAuditTrail As New clsPurchasing
                cAuditTrail.TypePurchaseOrder = "Edit"
                cAuditTrail.PICByPurchaseOrder = Session("UserPK")
                cAuditTrail.PICDatePurchaseOrder = Date.Now
                cAuditTrail.PagePurchaseOrder = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionPO = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtPRCode.Text
                If Not cAuditTrail.CreateActionTrailPurchaseOrder(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("PurchaseOrder_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Response.Redirect("PurchaseOrder_View.aspx")
    End Sub
End Class