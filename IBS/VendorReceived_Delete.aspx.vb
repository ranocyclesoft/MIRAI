Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Public Class VendorReceived_Delete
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
                            If String.IsNullOrEmpty(Session("VendorReceivedDelete.Pk").ToString) Then
                                Response.Redirect("VendorReceived_View.aspx")
                            End If
                            Dim PkId As String = Session("VendorReceivedDelete.Pk")

                            Dim ccvendorreceived As New clsFinCon
                            ccvendorreceived.Pk_TrVendorReceived = PkId
                            If ccvendorreceived.RetrieveVendorReceiveds(dsData, strErrorMessage) Then
                                txtvrcode.Text = ccvendorreceived.VendorReceivedCode
                                txtvrdate.Text = ccvendorreceived.VendorReceivedDate.ToString("dd-MMM-yyyy")
                                hfPlantWeight.Value = ccvendorreceived.FkPlantVendorReceived
                                txtplantweight.Text = ccvendorreceived.PlantVendorReceived
                                'hfCurrencyVR.Value = ccvendorreceived.FkCurrencyVendorReceived
                                txtCurrencyVR.Text = ccvendorreceived.CurrencyVendorReceived
                                txtcurrencyvalue.Text = FormatNumber(ccvendorreceived.ValueCurrencyVR, 2)
                                rbtype.SelectedValue = ccvendorreceived.TypeReceipt
                                hfrvsupplier.Value = ccvendorreceived.FkSupplierVendorReceived
                                txtvrsupplier.Text = ccvendorreceived.SupplierVendorReceived
                                txtduedate.Text = ccvendorreceived.DueDate.ToString("dd-MMM-yyyy")
                                txtPPN.Text = ccvendorreceived.PPNVR
                                txtPPNValue.Text = FormatNumber(ccvendorreceived.PPNValueVR, 2)
                                TextBox1.Text = ccvendorreceived.PPNVR
                                TextBox2.Text = FormatNumber(ccvendorreceived.PPNValueVR, 2)
                                txtSubtotalHeader.Text = FormatNumber(ccvendorreceived.SubTotalVR, 2)
                                txtGrandTotal.Text = FormatNumber(ccvendorreceived.GrandTotalVR, 2)
                                txttotalreceive.Text = FormatNumber(ccvendorreceived.TotalAmount, 2)
                                txtDescription.Text = ccvendorreceived.DescriptionInvoiceVendor
                                chkPO.Checked = ccvendorreceived.ChkPO
                                chkInvoice.Checked = ccvendorreceived.ChkInvoice
                                chkSJ.Checked = ccvendorreceived.ChkSjOrFp
                                chkFP.Checked = ccvendorreceived.ChkFP
                                chkGR.Checked = ccvendorreceived.ChkGR
                            End If

                            Dim dsDataDetail As New DataSet
                            If ccvendorreceived.RetrieveDetilVendorReceivedInvoice(dsDataDetail, strErrorMessage) Then
                                Dim dtDay As DataTable = dsDataDetail.Tables(0)
                                gvDay.DataSource = dtDay
                                gvDay.DataBind()
                                ViewState("VendorReceived_Detail.dtDay") = dtDay
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim dsDataDetail1 As New DataSet
                            If ccvendorreceived.RetrieveDetilVendorReceived(dsDataDetail1, strErrorMessage) Then
                                Dim dtDay1 As DataTable = dsDataDetail1.Tables(0)
                                gvGR.DataSource = dtDay1
                                gvGR.DataBind()
                                ViewState("VendorReceived_Detail.dtInvoice") = dtDay1
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim dsDataItem As New DataTable
                            If ccvendorreceived.RetrieveVendorReceivedItem(dsDataItem, strErrorMessage) Then

                                ViewState("VendorReceived_Add.dtItem") = dsDataItem
                                If dsDataItem.Rows.Count = 0 Then
                                    dsDataItem.Rows.Add()
                                    GridView1.DataSource = dsDataItem
                                    GridView1.DataBind()

                                Else
                                    GridView1.DataSource = dsDataItem
                                    GridView1.DataBind()
                                End If
                            End If

                            Dim cAuditTrail As New clsFinCon
                            cAuditTrail.PICByVendorReceived = Session("UserPK")
                            cAuditTrail.PICDateVendorReceived = Date.Now
                            cAuditTrail.PageVendorReceived = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionVendorReceived = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailReceivedVendor(strErrorMessage) Then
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
        Response.Redirect("VendorReceived_View.aspx")
    End Sub

    Protected Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            Dim cVendorReceived As New clsFinCon
            cVendorReceived.Pk_TrVendorReceived = Session("VendorReceivedDelete.Pk")
            cVendorReceived.PICByVendorReceived = Session("UserPK")
            cVendorReceived.PICDateVendorReceived = Date.Now
            cVendorReceived.VendorReceivedCode = txtvrcode.Text
            'cRejectAnalysis.DescriptionRejectAnalysis = txtDescription.Text
            If cVendorReceived.RemoveVendorReceived(strErrorMessage) Then

                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeVendorReceived = "Delete"
                cAuditTrail.PICByVendorReceived = Session("UserPK")
                cAuditTrail.PICDateVendorReceived = Date.Now
                cAuditTrail.PageVendorReceived = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionVendorReceived = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtvrcode.Text
                If Not cAuditTrail.CreateActionTrailReceivedVendor(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("VendorReceived_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Private Sub txtPPNValue_TextChanged(sender As Object, e As EventArgs) Handles txtPPNValue.TextChanged
        txtPPNValue.Text = FormatNumber(txtPPNValue.Text, 2)
    End Sub
End Class