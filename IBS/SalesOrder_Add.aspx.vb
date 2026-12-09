
Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Public Class SalesOrder_Add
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
                            Session("FkItemQuotation") = 0
                            Session("FkCustomer") = 0
                            txtDiscountDetail.Text = 0
                            txtDiscountValue.Text = 0
                            txtPriceDetail.Text = 0
                            txtQtyDetail.Text = 0
                            txtSubtotalDetail.Text = 0
                            txtTotal.Text = 0
                            txtPPN.Text = 10
                            txtPPNValue.Text = 0
                            txtGrandTotal.Text = 0
                            txtTerm.Text = 0

                            hfCurrency.Value = 1
                            txtCurrency.Text = "IDR"



                            btnBrowseItemDetail.Attributes.Add("onclick", "javascript:return OpenPopupItemQuotation('" & hfItemDetail.ClientID & "','" & txtItemNameDetail.ClientID & "','" & txtPriceDetail.ClientID & "')")
                            txtItemNameDetail.Attributes.Add("readonly", "readonly")

                            'btnBrowseCustomer.Attributes.Add("onclick", "javascript:return OpenPopupCustomer('" & hfCustomer.ClientID & "','" & txtCustomer.ClientID & "','" & txtDeliverySO.ClientID & "','" & hfDeliverySO.ClientID & "')")
                            btnBrowseCustomer.Attributes.Add("onclick", "javascript:return OpenPopupCustomer('" & hfCustomer.ClientID & "','" & txtCustomer.ClientID & "')")
                            txtCustomer.Attributes.Add("readonly", "readonly")


                            btnBrowseCurrency.Attributes.Add("onclick", "javascript:return OpenPopupCurrency('" & hfCurrency.ClientID & "','" & txtCurrency.ClientID & "')")
                            txtCurrency.Attributes.Add("readonly", "readonly")

                            btnSalesman.Attributes.Add("onclick", "javascript:return OpenPopupSalesman('" & hfSalesman.ClientID & "','" & txtSalesman.ClientID & "')")
                            txtSalesman.Attributes.Add("readonly", "readonly")

                            btnQuotation.Attributes.Add("onclick", "javascript:return OpenPopupSalesQuotation('" & hfQuotation.ClientID & "','" & txtQuotation.ClientID & "')")
                            txtQuotation.Attributes.Add("readonly", "readonly")

                            btnBrowseDeliverySO.Attributes.Add("onclick", "javascript:return OpenPopupCustomerDelivery('" & hfDeliverySO.ClientID & "','" & txtDeliverySO.ClientID & "')")
                            txtDeliverySO.Attributes.Add("readonly", "readonly")

                            btnUOM.Attributes.Add("onclick", "javascript:return OpenPopupUOM('" & hfUOM.ClientID & "','" & txtUOM.ClientID & "')")
                            txtUOM.Attributes.Add("readonly", "readonly")

                            btnApplication.Attributes.Add("onclick", "javascript:return OpenPopupApplication('" & hfApplication.ClientID & "','" & txtApplication.ClientID & "')")
                            txtApplication.Attributes.Add("readonly", "readonly")

                            Dim cAuditTrail As New clsSales
                            cAuditTrail.PICBySO = Session("UserPK")
                            cAuditTrail.PICDateSO = Date.Now
                            cAuditTrail.PageSO = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionSO = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailSalesOrder(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            txtSODate.Text = Date.Now.ToString("dd-MMM-yyyy")

                            Dim dtSO As DataTable = New DataTable()

                            dtSO.Columns.Add("Fk_TrSalesQuotationHeader")
                            dtSO.Columns.Add("SalesQuotationCode")

                            dtSO.Columns.Add("Fk_MsItem")
                            dtSO.Columns.Add("ItemName")

                            dtSO.Columns.Add("Quantity")

                            dtSO.Columns.Add("Fk_MsUOM")
                            dtSO.Columns.Add("UoMCode")

                            dtSO.Columns.Add("Price")
                            dtSO.Columns.Add("Discount")
                            dtSO.Columns.Add("SubTotal")
                            dtSO.Columns.Add("DeliverySalesOrder")
                            dtSO.Columns.Add("DeliveryDate")

                            dtSO.Columns.Add("Fk_MsApplication")
                            dtSO.Columns.Add("ApplicationName")


                            dtSO.Columns.Add("DescriptionDetailSO")

                            Dim dr As DataRow
                            dr = dtSO.NewRow()


                            dr("Fk_TrSalesQuotationHeader") = ""
                            dr("SalesQuotationCode") = ""

                            dr("Fk_MsItem") = ""
                            dr("ItemName") = ""

                            dr("Quantity") = ""

                            dr("Fk_MsUOM") = ""
                            dr("UoMCode") = ""

                            dr("Price") = ""
                            dr("Discount") = ""
                            dr("SubTotal") = ""
                            dr("DeliverySalesOrder") = ""
                            dr("DeliveryDate") = ""

                            dr("Fk_MsApplication") = ""
                            dr("ApplicationName") = ""

                            dr("DescriptionDetailSO") = ""


                            dtSO.Rows.Add(dr)

                            ViewState("Detail") = dtSO
                            gvItem.DataSource = dtSO
                            gvItem.DataBind()

                            gvItem.Rows(0).Cells(12).Visible = False
                            gvItem.Rows(0).Cells(13).Visible = False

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

    Protected Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Response.Redirect("SalesOrder_View.aspx")
    End Sub


    Protected Sub gvItem_RowCancelingEdit(ByVal sender As Object, ByVal e As GridViewCancelEditEventArgs)
        Try
            gvItem.EditIndex = -1
            Dim dtHeader As New DataTable
            dtHeader = ViewState("Detail")
            gvItem.DataSource = dtHeader
            gvItem.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvItem.RowCommand
        Try
            If e.CommandName.Equals("AddNew") Then

            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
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
            dtHeader = ViewState("Detail")
            Dim FkItem As String = dtHeader.Rows(e.RowIndex).Item("Fk_MsItem")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("Detail") = dtHeader

                gvItem.DataSource = dtHeader
                gvItem.DataBind()

                gvItem.Rows(0).Cells(12).Visible = False
                gvItem.Rows(0).Cells(13).Visible = False
            Else
                ViewState("Detail") = dtHeader

                gvItem.DataSource = dtHeader
                gvItem.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
            ''''''''''''''End Of Detail Zone''''''''''''''
        End Try
    End Sub

    Protected Sub gvItem_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvItem.RowEditing
        Try
            gvItem.EditIndex = e.NewEditIndex
            Dim dtHeader As New DataTable
            dtHeader = ViewState("Detail")
            gvItem.DataSource = dtHeader
            gvItem.DataBind()
            Dim hfItem As HiddenField = gvItem.Rows(gvItem.EditIndex).FindControl("hfItem")

            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("Fk_MsItem") = hfItem.Value) Then
                        hfQuotation.Value = dtHeader.Rows(i).Item("Fk_TrSalesQuotationHeader")
                        txtQuotation.Text = dtHeader.Rows(i).Item("SalesQuotationCode")

                        hfItemDetail.Value = dtHeader.Rows(i).Item("Fk_MsItem")
                        txtItemNameDetail.Text = dtHeader.Rows(i).Item("ItemName")
                        txtQtyDetail.Text = dtHeader.Rows(i).Item("Quantity")

                        hfUOM.Value = dtHeader.Rows(i).Item("Fk_MsUOM")
                        txtUOM.Text = dtHeader.Rows(i).Item("UoMCode")


                        txtPriceDetail.Text = dtHeader.Rows(i).Item("Price")
                        txtDiscountDetail.Text = dtHeader.Rows(i).Item("Discount")
                        txtSubtotalDetail.Text = dtHeader.Rows(i).Item("SubTotal")
                        txtDeliverySO.Text = dtHeader.Rows(i).Item("DeliverySalesOrder")

                        txtDeliveryDate.Text = dtHeader.Rows(i).Item("DeliveryDate")

                        hfApplication.Value = dtHeader.Rows(i).Item("Fk_MsApplication")
                        txtApplication.Text = dtHeader.Rows(i).Item("ApplicationName")

                        txtDescriptionDetail.Text = dtHeader.Rows(i).Item("DescriptionDetailSO")

                        Session("FkItemQuotation") = dtHeader.Rows(i).Item("Fk_TrSalesQuotationHeader")
                        Session("FkCustomer") = hfCustomer.Value

                        txtDiscountValue.Text = FormatNumber((txtPriceDetail.Text * (txtDiscountDetail.Text / 100)), 2)

                        dtHeader.Rows.Remove(dtHeader.Rows(i))

                        Exit For
                    End If
                Next
            End If
            gvItem.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtHeader.NewRow()

                dr("Fk_MsItem") = ""
                dr("ItemName") = ""
                dr("Quantity") = ""

                dr("Fk_MsUOM") = ""
                dr("UoMCode") = ""

                dr("Price") = ""
                dr("Discount") = ""
                dr("SubTotal") = ""
                dr("DeliverySalesOrder") = ""

                dr("DeliveryDate") = ""

                dr("Fk_MsApplication") = ""
                dr("ApplicationName") = ""

                dr("DescriptionDetailSO") = ""


                dtHeader.Rows.Add(dr)

                ViewState("Detail") = dtHeader

                gvItem.DataSource = dtHeader
                gvItem.DataBind()

                gvItem.Rows(0).Cells(12).Visible = False
                gvItem.Rows(0).Cells(13).Visible = False
            Else
                ViewState("Detail") = dtHeader

                gvItem.DataSource = dtHeader
                gvItem.DataBind()
            End If

        Catch ex As Exception
            gvItem.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub

    Private Sub btnAddDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAddDetail.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtQuotation.Text) Then
                strErrorMessage += "Quotation Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtItemNameDetail.Text) Then
                strErrorMessage += "FG Name Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtQtyDetail.Text) Then
                strErrorMessage += "Quantity Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtUOM.Text) Then
                strErrorMessage += "UOM Must Be Selected.<br />"
            End If

            If String.IsNullOrEmpty(txtPriceDetail.Text) Then
                strErrorMessage += "Price Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtDeliveryDate.Text) Then
                strErrorMessage += "Delivery Date Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtApplication.Text) Then
                strErrorMessage += "Application Must Be Selected.<br />"
            End If

            If String.IsNullOrEmpty(txtDeliverySO.Text) Then
                strErrorMessage += "Delivery Address Must Be Selected.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtHeader As New DataTable
            dtHeader = ViewState("Detail")

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If hfItemDetail.Value = dtHeader.Rows(i).Item("Fk_MsItem").ToString And hfQuotation.Value = dtHeader.Rows(i).Item("Fk_TrSalesQuotationHeader").ToString Then
                    Throw New Exception("Item And Quotation Already Selected.")
                End If
            Next

            Dim dr As DataRow
            dr = dtHeader.NewRow()

            dr("Fk_TrSalesQuotationHeader") = hfQuotation.Value
            dr("SalesQuotationCode") = txtQuotation.Text

            dr("Fk_MsItem") = hfItemDetail.Value
            dr("ItemName") = txtItemNameDetail.Text
            dr("Quantity") = txtQtyDetail.Text

            dr("Fk_MsUOM") = hfUOM.Value
            dr("UoMCode") = txtUOM.Text

            dr("Price") = txtPriceDetail.Text
            dr("Discount") = txtDiscountDetail.Text
            dr("SubTotal") = txtSubtotalDetail.Text

            dr("DeliverySalesOrder") = txtDeliverySO.Text
            dr("DeliveryDate") = txtDeliveryDate.Text

            dr("Fk_MsApplication") = hfApplication.Value
            dr("ApplicationName") = txtApplication.Text

            dr("DescriptionDetailSO") = txtDescriptionDetail.Text


            dtHeader.Rows.Add(dr)

            hfQuotation.Value = ""
            txtQuotation.Text = ""


            hfItemDetail.Value = ""
            txtItemNameDetail.Text = ""

            hfUOM.Value = ""
            txtUOM.Text = ""

            txtQtyDetail.Text = 0
            txtPriceDetail.Text = 0
            txtDiscountDetail.Text = 0
            txtDiscountValue.Text = 0
            txtSubtotalDetail.Text = 0
            txtDeliverySO.Text = ""
            txtDeliveryDate.Text = ""

            hfApplication.Value = ""
            txtApplication.Text = ""


            txtDescriptionDetail.Text = ""




            If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
                dtHeader.Rows.RemoveAt(0)
            End If


            ViewState("Detail") = dtHeader
            gvItem.DataSource = dtHeader
            gvItem.DataBind()


            Dim TotalSO As Decimal = 0
            For i As Integer = 0 To dtHeader.Rows.Count - 1
                TotalSO = TotalSO + dtHeader.Rows(i).Item("SubTotal")

            Next
            txtTotal.Text = FormatNumber(TotalSO, 2)

            txtPPNValue.Text = CDec(txtTotal.Text) * CDec((txtPPN.Text / 100))

            txtGrandTotal.Text = CDec(txtTotal.Text) + CDec(txtPPNValue.Text)

            txtGrandTotal.Text = FormatNumber(txtGrandTotal.Text, 2)

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            Dim cCounter As New ClsCounter
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtPONo.Text) Then
                strErrorMessage += "Purchase Order No Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtCurrency.Text) Then
                strErrorMessage += "Currency Must Be Selected.<br />"
            End If

            If String.IsNullOrEmpty(txtCustomer.Text) Then
                strErrorMessage += "Customer Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtSalesman.Text) Then
                strErrorMessage += "Salesman Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(ddlPaymentTerm.SelectedValue) Then
                strErrorMessage += "Payment Term Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtTerm.Text) Then
                strErrorMessage += "Term Days Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If


            Dim strCode As String

            If Session("Plant") = "Bitung" Then
                cCounter.ModuleCounter = "Sales Order"
                cCounter.FkPlant = "1"
            End If
            If Session("Plant") = "Karawang" Then
                cCounter.ModuleCounter = "Sales Order"
                cCounter.FkPlant = "2"
            End If

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim cSalesOrder As New clsSales

            cSalesOrder.SONo = strCode

            cSalesOrder.PONo = txtPONo.Text
            cSalesOrder.FkCurrency = hfCurrency.Value
            cSalesOrder.FkCustomer = hfCustomer.Value
            cSalesOrder.FkSalesman = hfSalesman.Value
            cSalesOrder.DescriptionSalesOrder = txtDescription.Text.Replace(Environment.NewLine, "[newline]")
            cSalesOrder.PaymentTermSO = ddlPaymentTerm.SelectedValue
            cSalesOrder.TermDaysSO = txtTerm.Text
            cSalesOrder.TotalSO = txtTotal.Text
            cSalesOrder.PPNSO = txtPPN.Text
            cSalesOrder.PPNValueSO = txtPPNValue.Text
            cSalesOrder.GrandTotalSO = txtGrandTotal.Text

            cSalesOrder.PICPositionSO = Session("PkPosition")
            cSalesOrder.PICBySO = Session("UserPK")
            cSalesOrder.PICDateSO = Date.Now

            cSalesOrder.DtDetail = ViewState("Detail")




            If cSalesOrder.CreateSalesOrder(strErrorMessage) Then

                If Session("Plant") = "Bitung" Then
                    Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                    Dim con2 As New SqlConnection(constr2)
                    Dim cmd2 As New SqlCommand
                    con2.Open()
                    cmd2.CommandType = CommandType.Text
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Sales Order' and Fk_Plant = 1 "
                    cmd2.Connection = con2
                    cmd2.ExecuteNonQuery()

                    con2.Close()
                End If
                If Session("Plant") = "Karawang" Then
                    Dim constr3 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                    Dim con3 As New SqlConnection(constr3)
                    Dim cmd3 As New SqlCommand
                    con3.Open()
                    cmd3.CommandType = CommandType.Text
                    cmd3.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Sales Order' and Fk_Plant = 2 "
                    cmd3.Connection = con3
                    cmd3.ExecuteNonQuery()

                    con3.Close()
                End If





                Dim cAuditTrail As New clsSales
                cAuditTrail.TypeSO = "Create New"
                cAuditTrail.PICBySO = Session("UserPK")
                cAuditTrail.PICDateSO = Date.Now
                cAuditTrail.PageSO = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionSO = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtSONo.Text
                If Not cAuditTrail.CreateActionTrailSalesOrder(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("SalesOrder_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtCustomer_TextChanged(sender As Object, e As EventArgs) Handles txtCustomer.TextChanged
        Session("FkCustomer") = hfCustomer.Value
        btnQuotation.Enabled = True
        btnBrowseDeliverySO.Enabled = True

        Dim cCustomer As New clsSales

        cCustomer.PKMsCustomer = hfCustomer.Value
        If cCustomer.RetrieveCustomerbypkQuotation(strErrorMessage) Then


            ddlPaymentTerm.SelectedValue = cCustomer.CustPaymentTerm


            'If ddlPaymentTerm.SelectedValue = 3 Then
            '    txtTerm.Enabled = True
            'ElseIf ddlPaymentTerm.SelectedValue = 4 Then
            '    txtTerm.Enabled = True
            'Else
            '    txtTerm.Enabled = False

            'End If


            txtTerm.Text = cCustomer.TermDaysSO

        End If

    End Sub

    Protected Sub txtQuotation_TextChanged(sender As Object, e As EventArgs) Handles txtQuotation.TextChanged
        Session("FkItemQuotation") = hfQuotation.Value
        btnBrowseItemDetail.Enabled = True

    End Sub

    Protected Sub txtPriceDetail_TextChanged(sender As Object, e As EventArgs) Handles txtPriceDetail.TextChanged


        txtSubtotalDetail.Text = ((txtPriceDetail.Text) - (txtPriceDetail.Text * (txtDiscountDetail.Text / 100))) * (txtQtyDetail.Text)

        txtSubtotalDetail.Text = FormatNumber(txtSubtotalDetail.Text, 2)

        txtPriceDetail.Text = FormatNumber(txtPriceDetail.Text, 2)
        txtDiscountValue.Text = FormatNumber((txtPriceDetail.Text * (txtDiscountDetail.Text / 100)), 2)
    End Sub

    Protected Sub txtDiscountDetail_TextChanged(sender As Object, e As EventArgs) Handles txtDiscountDetail.TextChanged


        txtSubtotalDetail.Text = ((txtPriceDetail.Text) - (txtPriceDetail.Text * (txtDiscountDetail.Text / 100))) * (txtQtyDetail.Text)

        txtSubtotalDetail.Text = FormatNumber(txtSubtotalDetail.Text, 2)

        txtDiscountDetail.Text = FormatNumber(txtDiscountDetail.Text, 2)
        txtDiscountValue.Text = FormatNumber((txtPriceDetail.Text * (txtDiscountDetail.Text / 100)), 2)
    End Sub

    Protected Sub txtQtyDetail_TextChanged(sender As Object, e As EventArgs) Handles txtQtyDetail.TextChanged


        txtSubtotalDetail.Text = ((txtPriceDetail.Text) - (txtPriceDetail.Text * (txtDiscountDetail.Text / 100))) * (txtQtyDetail.Text)

        txtSubtotalDetail.Text = FormatNumber(txtSubtotalDetail.Text, 2)

        txtQtyDetail.Text = FormatNumber(txtQtyDetail.Text, 0)
    End Sub

    Protected Sub txtPPN_TextChanged(sender As Object, e As EventArgs) Handles txtPPN.TextChanged
        txtPPNValue.Text = CDec(txtTotal.Text) * CDec((txtPPN.Text / 100))

        txtPPN.Text = FormatNumber(txtPPN.Text, 2)

        txtPPNValue.Text = FormatNumber(txtPPNValue.Text, 2)

        txtGrandTotal.Text = CDec(txtTotal.Text) + CDec(txtPPNValue.Text)

        txtGrandTotal.Text = FormatNumber(txtGrandTotal.Text, 2)
    End Sub

    Protected Sub ddlPaymentTerm_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlPaymentTerm.SelectedIndexChanged
        If ddlPaymentTerm.SelectedValue = 3 Then
            txtTerm.Enabled = True
        ElseIf ddlPaymentTerm.SelectedValue = 4 Then
            txtTerm.Enabled = True
        Else
            txtTerm.Enabled = False
            txtTerm.Text = 0
        End If
    End Sub
End Class