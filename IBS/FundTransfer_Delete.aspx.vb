Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Public Class FundTransfer_Delete
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("FundTransferDelete.Pk").ToString) Then
                                Response.Redirect("FundTransfer_View.aspx")
                            End If
                            Dim PkId As String = Session("FundTransferDelete.Pk")

                            Dim cFundTransfer As New clsFinCon
                            cFundTransfer.Pk_TrFundTransfer = PkId
                            If cFundTransfer.RetrieveFundTransfers(dsData, strErrorMessage) Then
                                txtftcode.Text = cFundTransfer.FundTransferCode
                                txtFundDate.Text = cFundTransfer.FundTransferDate.ToString("dd-MMM-yyyy")
                                txtplanttransfer.Text = cFundTransfer.PlantFundTransfer
                                rbtype.SelectedValue = cFundTransfer.PaymentTypeFundTransfer
                                txtdocumentno.Text = cFundTransfer.DocumentNoFundTransfer
                                txtDescription.Text = cFundTransfer.NoteFundTransfer

                            End If

                            Dim dsDataDetail As New DataSet
                            If cFundTransfer.RetrieveDetilFundTransfer(dsDataDetail, strErrorMessage) Then
                            
                                Dim dtFund As DataTable = dsDataDetail.Tables(0)

                                Dim dtNew As DataTable = New DataTable
                                dtNew.Columns.Add("Pk_TrFundTransferDetail")
                                dtNew.Columns.Add("FkFundTransferHeader")
                                dtNew.Columns.Add("Type")
                                dtNew.Columns.Add("FkCurrency")
                                dtNew.Columns.Add("FkBank")
                                dtNew.Columns.Add("Amount")
                                dtNew.Columns.Add("Rate")
                                dtNew.Columns.Add("TotalAmount")
                                dtNew.Columns.Add("COAName")
                                dtNew.Columns.Add("CurrencyCode")

                                Dim Rows As DataRow

                                If dtFund.Rows.Count > 0 Then
                                    For i As Integer = 0 To dtFund.Rows.Count - 1
                                        Row = dtNew.NewRow

                                        Row(0) = dtFund.Rows(i)(0)
                                        Row(1) = dtFund.Rows(i)(1)

                                        If dtFund.Rows(i)(2) = 1 Then
                                            Row(2) = "Debit"
                                        Else
                                            Row(2) = "Credit"
                                        End If

                                        Row(3) = dtFund.Rows(i)(3)
                                        Row(4) = dtFund.Rows(i)(4)
                                        Row(5) = FormatNumber(dtFund.Rows(i)(5), 2)
                                        Row(6) = dtFund.Rows(i)(6)
                                        Row(7) = FormatNumber(dtFund.Rows(i)(7), 2)
                                        Row(8) = dtFund.Rows(i)(8)
                                        Row(9) = dtFund.Rows(i)(9)

                                        dtNew.Rows.Add(Row)
                                    Next
                                End If

                                gvFund.DataSource = dtNew
                                gvFund.DataBind()
                                ViewState("FundTransfer_Delete.dtFund") = dtFund
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsFinCon
                            cAuditTrail.PICByFundTransfer = Session("UserPK")
                            cAuditTrail.PICDateFundTransfer = Date.Now
                            cAuditTrail.PageFundTransfer = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionFundTransfer = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailFundTransfer(strErrorMessage) Then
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBack.Click
        Response.Redirect("FundTransfer_View.aspx")
    End Sub

    Protected Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            Dim cFundTransfer As New clsFinCon
            cFundTransfer.Pk_TrFundTransfer = Session("FundTransferDelete.Pk")
            cFundTransfer.FundTransferCode = txtftcode.Text
            cFundTransfer.PICByFundTransfer = Session("UserPK")
            cFundTransfer.PICDateFundTransfer = Date.Now
            cFundTransfer.FundTransferDate = txtFundDate.Text
            cFundTransfer.NoteFundTransfer = txtDescription.Text
            If cFundTransfer.RemoveFundTransfer(strErrorMessage) Then
                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeFundTransfer = "Delete"
                cAuditTrail.PICByFundTransfer = Session("UserPK")
                cAuditTrail.PICDateFundTransfer = Date.Now
                cAuditTrail.PageFundTransfer = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionFundTransfer = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtftcode.Text
                If Not cAuditTrail.CreateActionTrailFundTransfer(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("FundTransfer_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class