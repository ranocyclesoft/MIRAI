Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class SalesOrderApproval_Detail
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
                            If String.IsNullOrEmpty(Session("SalesOrderApproval.Code")) Then
                                Response.Redirect("SalesOrderApproval_View.aspx")
                            End If
                            Dim PkId As String = Session("SalesOrderApproval.Code")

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

    Protected Sub btnApprove_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnApprove.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtRemarks.Text) Then
                strErrorMessage += "Remarks Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cSalesOrder As New clsSales
            cSalesOrder.PkSalesOrder = Session("SalesOrderApproval.Code")
            cSalesOrder.ApprovalRemarksSO = "Approved By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cSalesOrder.FkPICByEditorSO = Session("UserPK")

            cSalesOrder.EditorPositionSO = Session("PkPosition")
            If cSalesOrder.ApproveSalesOrder(strErrorMessage) Then
                Dim cAuditTrail As New clsSales
                cAuditTrail.TypeSO = "Approval Approve"
                cAuditTrail.PICBySO = Session("UserPK")
                cAuditTrail.PICDateSO = Date.Now
                cAuditTrail.PageSO = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionSO = "Approve " & txtSONo.Text
                If Not cAuditTrail.CreateActionTrailSalesOrder(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("SalesOrderApproval_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    Protected Sub btnPending_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPending.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtRemarks.Text) Then
                strErrorMessage += "Remarks Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cSalesOrder As New clsSales
            cSalesOrder.PkSalesOrder = Session("SalesOrderApproval.Code")
            cSalesOrder.ApprovalRemarksSO = "Pending By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cSalesOrder.FkPICByEditorSO = Session("UserPK")

            cSalesOrder.EditorPositionSO = Session("PkPosition")
            If cSalesOrder.PendingSalesOrder(strErrorMessage) Then
                Dim cAuditTrail As New clsSales
                cAuditTrail.TypeSO = "Approval Pending"
                cAuditTrail.PICBySO = Session("UserPK")
                cAuditTrail.PICDateSO = Date.Now
                cAuditTrail.PageSO = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionSO = "Pending " & txtSONo.Text
                If Not cAuditTrail.CreateActionTrailSalesOrder(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("SalesOrderApproval_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btReject_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btReject.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtRemarks.Text) Then
                strErrorMessage += "Remarks Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cSalesOrder As New clsSales
            cSalesOrder.PkSalesOrder = Session("SalesOrderApproval.Code")
            cSalesOrder.ApprovalRemarksSO = "Rejected By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cSalesOrder.FkPICByEditorSO = Session("UserPK")

            cSalesOrder.EditorPositionSO = Session("PkPosition")
            If cSalesOrder.RejectSalesOrder(strErrorMessage) Then
                Dim cAuditTrail As New clsSales
                cAuditTrail.TypeSO = "Approval Reject"
                cAuditTrail.PICBySO = Session("UserPK")
                cAuditTrail.PICDateSO = Date.Now
                cAuditTrail.PageSO = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionSO = "Reject " & txtSONo.Text
                If Not cAuditTrail.CreateActionTrailSalesOrder(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("SalesOrderApproval_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class