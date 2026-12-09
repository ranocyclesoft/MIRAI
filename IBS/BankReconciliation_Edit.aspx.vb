Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient
Public Class BankReconciliation_Edit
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

                            btnARVoucher.Attributes.Add("onclick", "javascript:return OpenPopupARVoucher('" & hfAR.ClientID & "','" & txtARCode.ClientID & "','" & txtReceivableType.ClientID & "','" & txtPaymentType.ClientID & "','" & txtTotalReceive.ClientID & "')")
                            txtARCode.Attributes.Add("readonly", "readonly")
                            txtReceivableType.Attributes.Add("readonly", "readonly")
                            txtPaymentType.Attributes.Add("readonly", "readonly")
                            txtTotalReceive.Attributes.Add("readonly", "readonly")


                            If String.IsNullOrEmpty(Session("BankReconciliationEdit.Code")) Then
                                Response.Redirect("BankReconciliation_View.aspx")
                            End If

                            Dim PkId As String = Session("BankReconciliationEdit.Code")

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

    Protected Sub txtTotalReceive_TextChanged(sender As Object, e As EventArgs) Handles txtTotalReceive.TextChanged
        txtTotalReceive.Text = FormatNumber(txtTotalReceive.Text, 2)
    End Sub


    Protected Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try

            strErrorMessage = ""
            If String.IsNullOrEmpty(txtARCode.Text) Then
                strErrorMessage += "AR Voucher Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtPlant.Text) Then
                strErrorMessage += "Plant Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            If hfPlant.Value = "" Then
                hfPlant.Value = 0
            End If
            If hfAR.Value = "" Then
                hfAR.Value = 0
            End If





            Dim cBankRecon As New clsFinCon
            cBankRecon.PkBankReconciliation = Session("BankReconciliationEdit.Code")

            cBankRecon.FkBranchBR = hfPlant.Value
            cBankRecon.FkARVoucher = hfAR.Value
            cBankRecon.TotalReceiveBR = txtTotalReceive.Text
            cBankRecon.DescHeaderBR = txtDescription.Text

            cBankRecon.PICPositionBR = Session("PkPosition")
            cBankRecon.PICByBR = Session("UserPK")
            cBankRecon.PICDateBR = Date.Now





            If cBankRecon.EditBankReconciliation(strErrorMessage) Then
                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeBR = "Edit"
                cAuditTrail.PICByBR = Session("UserPK")
                cAuditTrail.PICDateBR = Date.Now
                cAuditTrail.PageBR = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                cAuditTrail.DescriptionBR = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtBRCode.Text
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