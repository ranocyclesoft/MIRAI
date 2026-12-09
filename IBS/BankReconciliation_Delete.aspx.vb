Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class BankReconciliation_Delete
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isDelete_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("BankReconciliationDelete.Code")) Then
                                Response.Redirect("BankReconciliation_View.aspx")
                            End If
                            Dim PkId As String = Session("BankReconciliationDelete.Code")

                            Dim cBankRecon As New clsFinCon
                            cBankRecon.PkBankReconciliation = PkId
                            If cBankRecon.RetrieveBankReconciliationbypk(strErrorMessage) Then
                                txtBRCode.Text = cBankRecon.BRCode
                                txtBRDate.Text = cBankRecon.BRDate.ToString("dd-MMM-yyyy")
                                hfPlant.Value = cBankRecon.FkBranchBR
                                txtPlant.Text = cBankRecon.BranchCodeBR
                                hfAR.Value = cBankRecon.FkARVoucher
                                txtARCode.Text = cBankRecon.ARVoucherCode

                                txtReceivableType.Text = cBankRecon.ReceivableTypeBR
                                txtPaymentType.Text = cBankRecon.PaymentTypeBR

                                txtTotalReceive.Text = FormatNumber(cBankRecon.TotalReceiveBR, 2)
                                txtDescription.Text = cBankRecon.DescHeaderBR.Replace("[newline]", Environment.NewLine)


                                lblCreatedBy.Text = cBankRecon.CreatedByBR
                                lblLastApprovedBy.Text = cBankRecon.LastApprovedByBR
                                lblLastApprovalDate.Text = cBankRecon.LastEditorDateBR
                                lblApprovalRemarks.Text = cBankRecon.ApprovalRemarksBR
                                lblApprovalStatus.Text = cBankRecon.ApprovalStatusBR

                                If lblApprovalStatus.Text = "Full Approved" Then
                                    lblFinish.Text = "Yes"
                                Else
                                    lblFinish.Text = "No"
                                End If

                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsFinCon
                            cAuditTrail.PICByBR = Session("UserPK")
                            cAuditTrail.PICDateBR = Date.Now
                            cAuditTrail.PageBR = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionBR = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailBankReconciliation(strErrorMessage) Then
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


    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("BankReconciliation_View.aspx")
    End Sub

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try
            Dim cBankReconciliation As New clsFinCon
            cBankReconciliation.PkBankReconciliation = Session("BankReconciliationDelete.Code")
            cBankReconciliation.PICByBR = Session("UserPK")
            cBankReconciliation.PICPositionBR = Session("PkPosition")


            If cBankReconciliation.RemoveBankReconciliation(strErrorMessage) Then
                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeBR = "Delete"
                cAuditTrail.PICByBR = Session("UserPK")
                cAuditTrail.PICDateBR = Date.Now
                cAuditTrail.PageBR = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionBR = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtBRCode.Text
                If Not cAuditTrail.CreateActionTrailBankReconciliation(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("BankReconciliation_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If


        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class