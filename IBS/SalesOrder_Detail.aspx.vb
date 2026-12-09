Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Public Class SalesOrder_Detail
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            If String.IsNullOrEmpty(Session("SalesOrderDetail.Code")) Then
                                Response.Redirect("SalesOrder_View.aspx")
                            End If
                            Dim PkId As String = Session("SalesOrderDetail.Code")

                            Dim cSalesOrder As New clsSales
                            cSalesOrder.PkSalesOrder = PkId

                            If cSalesOrder.RetrieveSalesOrderbypk(strErrorMessage) Then
                                txtSONo.Text = cSalesOrder.SONo
                                txtSODate.Text = cSalesOrder.SODate.ToString("dd-MMM-yyyy")
                                txtPONo.Text = cSalesOrder.PONo
                                hfCurrency.Value = cSalesOrder.FkCurrency
                                txtCurrency.Text = cSalesOrder.CurrencySO
                                hfCustomer.Value = cSalesOrder.FkCustomer
                                txtCustomer.Text = cSalesOrder.CustomerSO
                                hfSalesman.Value = cSalesOrder.FkSalesman
                                txtSalesman.Text = cSalesOrder.SalesmanSO
                                ddlPaymentTerm.Text = cSalesOrder.PaymentTermSO
                                txtTerm.Text = cSalesOrder.TermDaysSO
                                txtDescription.Text = cSalesOrder.DescriptionSalesOrder.Replace("[newline]", Environment.NewLine)
                                txtTotalSO.Text = FormatNumber(cSalesOrder.TotalSO, 2)
                                txtPPNSO.Text = FormatNumber(cSalesOrder.PPNSO, 2)
                                txtPPNSOValue.Text = FormatNumber(cSalesOrder.PPNValueSO, 2)
                                txtGrandTotalSO.Text = FormatNumber(cSalesOrder.GrandTotalSO, 2)


                                If ddlPaymentTerm.Text = 1 Then
                                    ddlPaymentTerm.Text = "Cash Before Delivery"
                                ElseIf ddlPaymentTerm.Text = 2 Then
                                    ddlPaymentTerm.Text = "Cash On Delivery"
                                ElseIf ddlPaymentTerm.Text = 3 Then
                                    ddlPaymentTerm.Text = "Due Date After Invoice"
                                ElseIf ddlPaymentTerm.Text = 4 Then
                                    ddlPaymentTerm.Text = "Due Date On Delivery Note"
                                End If


                                lblCreatedBy.Text = cSalesOrder.CreatedBySO
                                lblLastApprovedBy.Text = cSalesOrder.LastApprovedBySO
                                lblLastApprovalDate.Text = cSalesOrder.LastEditorDateSO
                                lblApprovalRemarks.Text = cSalesOrder.ApprovalRemarksSO
                                lblApprovalStatus.Text = cSalesOrder.ApprovalStatusSO

                                If lblApprovalStatus.Text = "Full Approved" Then
                                    lblFinish.Text = "Yes"
                                Else
                                    lblFinish.Text = "No"
                                End If


                                Dim dsDataSO As New DataTable
                                If cSalesOrder.RetrieveSalesOrderDetail(dsDataSO, strErrorMessage) Then

                                    ViewState("Detail") = dsDataSO
                                    If dsDataSO.Rows.Count = 0 Then
                                        dsDataSO.Rows.Add()
                                        gvItem.DataSource = dsDataSO
                                        gvItem.DataBind()

                                    Else
                                        gvItem.DataSource = dsDataSO
                                        gvItem.DataBind()
                                    End If
                                End If


                            Else
                                Throw New Exception(strErrorMessage)
                            End If


                            Dim cAuditTrail As New clsSales
                            cAuditTrail.PICBySO = Session("UserPK")
                            cAuditTrail.PICDateSO = Date.Now
                            cAuditTrail.PageSO = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionSO = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailSalesOrder(strErrorMessage) Then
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

    Protected Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Response.Redirect("SalesOrder_View.aspx")
    End Sub

    Protected Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        'If lblLastApprovalStatus.Text = "Full Approved" Then
        '    Session("PurchaseOrder.Print") = Session("PurchaseOrder_Detail.Pk")
        '    Response.Write("<script>window.open('Print/PrintPurchaseOrder.aspx','_blank')</script>")
        'Else
        '    Response.Write("<script>alert('Purchase Order Must Be Completed Approval')</script>")
        'End If


        'If lblLastApprovalStatus.Text = "Full Approved" Then
        'If ddlPrint.Text = "Type 1" Then
        '    Session("QuotationDetailPrint.Code") = Session("QuotationDetail.Code")
        '    Response.Redirect("Report_PrintQuotationType1.aspx")
        'ElseIf ddlPrint.Text = "Type 2" Then
        '    Session("QuotationDetailPrint.Code") = Session("QuotationDetail.Code")
        '    Response.Redirect("Report_PrintQuotationType2.aspx")
        'ElseIf ddlPrint.Text = "Type 3" Then
        '    Session("QuotationDetailPrint.Code") = Session("QuotationDetail.Code")
        '    Response.Redirect("Report_PrintQuotationType3.aspx")
        'ElseIf ddlPrint.Text = "Type 4" Then
        Session("SalesOrderDetailPrint.Code") = Session("SalesOrderDetail.Code")
        Response.Redirect("Report_PrintSalesOrder.aspx")
        'End If


        'Else
        'Response.Write("<script>alert('Purchase Order Must Be Completed Approval')</script>")
        'End If

    End Sub
End Class