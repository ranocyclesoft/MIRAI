Imports System.IO
Imports ClsMaxfoss
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.DynamicData

Public Class FundTransfer_Edit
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
                            If String.IsNullOrEmpty(Session("FundTransferEdit.Pk").ToString) Then
                                Response.Redirect("FundTransfer_View.aspx")
                            End If
                            Dim PkId As String = Session("FundTransferEdit.Pk")

                            BtnBankTransfer.Attributes.Add("onclick", "javascript:return OpenPopupCOAPlant('" & hfBankTransfer.ClientID & "','" & txtbanktransfer.ClientID & "')")
                            txtbanktransfer.Attributes.Add("readonly", "readonly")

                            BtnCurrencyTransfer.Attributes.Add("onclick", "javascript:return OpenPopupCurrency('" & hfCurrencyTransfer.ClientID & "','" & txtcurrencytransfer.ClientID & "')")
                            txtcurrencytransfer.Attributes.Add("readonly", "readonly")

                            BtnPlantTransfer.Attributes.Add("onclick", "javascript:return OpenPopupBranch('" & hfPlantTransfer.ClientID & "','" & txtplanttransfer.ClientID & "')")
                            txtplanttransfer.Attributes.Add("readonly", "readonly")

                            Dim cFundTransfer As New clsFinCon
                            cFundTransfer.Pk_TrFundTransfer = PkId
                            If cFundTransfer.RetrieveFundTransfers(dsData, strErrorMessage) Then
                                txtftcode.Text = cFundTransfer.FundTransferCode
                                txtFundDate.Text = cFundTransfer.FundTransferDate.ToString("dd-MMM-yyyy")
                                hfPlantTransfer.Value = cFundTransfer.FkPlantFundTransfer
                                txtplanttransfer.Text = cFundTransfer.PlantFundTransfer
                                rbtype.SelectedValue = cFundTransfer.PaymentTypeFundTransfer
                                txtdocumentno.Text = cFundTransfer.DocumentNoFundTransfer
                                txtDescription.Text = cFundTransfer.NoteFundTransfer

                            End If

                            Dim dsDataDetail As New DataSet
                            If cFundTransfer.RetrieveDetilFundTransfer(dsDataDetail, strErrorMessage) Then
                                Dim dtfund As DataTable = dsDataDetail.Tables(0)
                                gvFund.DataSource = dtfund
                                gvFund.DataBind()
                                'gvFund.Rows(0).Cells(7).Visible = False
                                'gvFund.Rows(0).Cells(8).Visible = False
                                Session("FundTransfer_Edit.dtDetail") = dtfund
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            txtAmount.Text = 0
                            txttotal.Text = 0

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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("FundTransfer_View.aspx")
    End Sub

    Protected Sub gvFund_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvFund.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then
                Dim strScript As String = ""
            End If

            If e.Row.RowType = DataControlRowType.DataRow Then
                Dim rowView As DataRowView = CType(e.Row.DataItem, DataRowView)
                Dim id = rowView("Type").ToString()
                Dim lblType As Label = CType(e.Row.FindControl("lblType"), Label)

                If id = "1" Then
                    lblType.Text = "Debit"
                Else
                    lblType.Text = "Credit"
                End If
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvFund_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvFund.RowDeleting
        Try
            Dim dtHeader As New DataTable
            dtHeader = Session("FundTransfer_Edit.dtDetail")
            Dim FkBank As String = dtHeader.Rows(e.RowIndex).Item("FkBank")
            Dim FkCurrency As String = dtHeader.Rows(e.RowIndex).Item("FkCurrency")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                Session("FundTransfer_Edit.dtDetail") = dtHeader

                gvFund.DataSource = dtHeader
                gvFund.DataBind()
                gvFund.Rows(0).Cells(7).Visible = False
                gvFund.Rows(0).Cells(8).Visible = False
            Else
                Session("FundTransfer_Edit.dtDetail") = dtHeader
                gvFund.DataSource = dtHeader
                gvFund.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvFund_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs)
        Try
            gvFund.EditIndex = e.NewEditIndex
            Dim dtHeader As New DataTable
            dtHeader = Session("FundTransfer_Edit.dtDetail")
            gvFund.DataSource = dtHeader
            gvFund.DataBind()

            Session("FundTransferDetail.Pk") = dtHeader.Rows(0)(0)

            Dim RefNo1 As HiddenField = gvFund.Rows(gvFund.EditIndex).FindControl("hfcoa")
            'Dim RefNo2 As Label = gvFund.Rows(gvFund.EditIndex).FindControl("lblPlant")
            'Dim RefNo3 As Label = gvFund.Rows(gvFund.EditIndex).FindControl("lblBank")
            'Dim RefNo4 As Label = gvFund.Rows(gvFund.EditIndex).FindControl("lblcurrency")
            'Dim RefNo5 As Label = gvFund.Rows(gvFund.EditIndex).FindControl("lblamount")
            'Dim RefNo6 As Label = gvFund.Rows(gvFund.EditIndex).FindControl("lblrate")
            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("FkBank") = RefNo1.Value) Then
                        cmbSourceDestination.SelectedValue = dtHeader.Rows(i).Item("Type")
                        hfBankTransfer.Value = dtHeader.Rows(i).Item("FkBank")
                        txtbanktransfer.Text = dtHeader.Rows(i).Item("COAName")
                        hfCurrencyTransfer.Value = dtHeader.Rows(i).Item("FkCurrency")
                        txtcurrencytransfer.Text = dtHeader.Rows(i).Item("CurrencyCode")
                        txtRate.Text = dtHeader.Rows(i).Item("Rate")
                        txtAmount.Text = dtHeader.Rows(i).Item("Amount")
                        txttotal.Text = dtHeader.Rows(i).Item("TotalAmount")
                        dtHeader.Rows.Remove(dtHeader.Rows(i))
                        Exit For
                    End If
                Next
            End If
            gvFund.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtHeader.NewRow()

                'dr("Type") = ""
                dr("COAName") = ""
                dr("CurrencyCode") = ""
                'dr("Rate") = ""
                'dr("Amount") = ""
                'dr("TotalAmount") = ""
                dtHeader.Rows.Add(dr)

                Session("FundTransfer_Edit.dtDetail") = dtHeader

                gvFund.DataSource = dtHeader
                gvFund.DataBind()
                gvFund.Rows(0).Cells(7).Visible = False
                gvFund.Rows(0).Cells(8).Visible = False
            Else
                Session("FundTransfer_Edit.dtDetail") = dtHeader
                gvFund.DataSource = dtHeader
                gvFund.DataBind()
                gvFund.Rows(0).Cells(7).Visible = False
                gvFund.Rows(0).Cells(8).Visible = False
            End If

        Catch ex As Exception
            gvFund.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub

    'Protected Sub gvFund_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs)
    '    Try
    '        If e.CommandName.Equals("AddNew") Then
    '            Dim TextBox4 As TextBox = gvFund.FooterRow.FindControl("TextBox4")

    '            If String.IsNullOrEmpty(TextBox4.Text) Then
    '                Throw New Exception("Invalid Data. Please Fill In All Columns.")
    '            End If

    '            Dim dtAccount As New DataTable
    '            dtAccount = Session("FundTransfer_Edit.dtDetail")


    '            If Not String.IsNullOrEmpty(dtAccount.Rows(0).Item(0).ToString) Then
    '                dtAccount.Rows.Add()
    '            Else
    '                'GridView1.Rows(0).Cells(1).Visible = True
    '                'GridView1.Rows(0).Cells(2).Visible = True
    '            End If
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Type") = cmbSourceDestination.SelectedValue
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Plant") = txtplanttransfer.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Bank") = txtbanktransfer.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Currency") = txtcurrencytransfer.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Amount") = txtAmount.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Rate") = txtRate.Text

    '            Session("FundTransfer_Edit.dtDetail") = dtAccount

    '            gvFund.DataSource = dtAccount
    '            gvFund.DataBind()
    '        End If
    '    Catch ex As Exception
    '        Me.cvErrorMessage.IsValid = False
    '        Me.cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub

    Protected Sub btnAddFund_Click(sender As Object, e As EventArgs) Handles btnAddFund.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtbanktransfer.Text) Then
                strErrorMessage += "COA Must Be Selected<br />"
            End If
            If String.IsNullOrEmpty(txtcurrencytransfer.Text) Then
                strErrorMessage += "Currency Must Be Selected<br />"
            End If

            If String.IsNullOrEmpty(txtRate.Text) Then
                strErrorMessage += "Rate Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtAmount.Text) Then
                strErrorMessage += "Amount Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txttotal.Text) Then
                strErrorMessage += "Total Amount Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtHeader As New DataTable
            dtHeader = Session("FundTransfer_Edit.dtDetail")

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If dtHeader.Rows(i).Item("Type").ToString = cmbSourceDestination.SelectedValue Then
                    If dtHeader.Rows(i).Item("FkBank").ToString = hfBankTransfer.Value Then
                        If dtHeader.Rows(i).Item("COAName").ToString = txtbanktransfer.Text Then
                            If dtHeader.Rows(i).Item("FkCurrency").ToString = hfCurrencyTransfer.Value Then
                                If dtHeader.Rows(i).Item("CurrencyCode").ToString = txtcurrencytransfer.Text Then
                                    If dtHeader.Rows(i).Item("Rate").ToString = txtRate.Text Then
                                        If dtHeader.Rows(i).Item("Amount").ToString = txtAmount.Text Then
                                            If dtHeader.Rows(i).Item("TotalAmount").ToString = txttotal.Text Then
                                                Throw New Exception(strErrorMessage)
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
            dr("Pk_TrFundTransferDetail") = CType(Session("FundTransferDetail.Pk"), Long)
            dr("Type") = cmbSourceDestination.SelectedValue
            dr("FkBank") = hfBankTransfer.Value
            dr("COAName") = txtbanktransfer.Text
            dr("FkCurrency") = hfCurrencyTransfer.Value
            dr("CurrencyCode") = txtcurrencytransfer.Text
            dr("Rate") = txtRate.Text
            dr("Amount") = txtAmount.Text
            dr("TotalAmount") = txttotal.Text
            dtHeader.Rows.Add(dr)

            cmbSourceDestination.SelectedValue = ""
            hfBankTransfer.Value = ""
            txtbanktransfer.Text = ""
            hfCurrencyTransfer.Value = ""
            txtcurrencytransfer.Text = ""
            txtAmount.Text = ""
            txtRate.Text = ""
            txttotal.Text = ""

            If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
                dtHeader.Rows.RemoveAt(0)
            End If
            Session("FundTransfer_Edit.dtDetail") = dtHeader
            gvFund.DataSource = dtHeader
            gvFund.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Sub getNumber()
        Try

            Dim bool_Allowance As Boolean

            Dim d_Allowance As Double = 0
            Dim c_Allowance As Double = 0
            Dim e_Allowance As Double = 0

            Double.TryParse(txtRate.Text, bool_Allowance)
            Double.TryParse(txtAmount.Text, bool_Allowance)
            Double.TryParse(txttotal.Text, bool_Allowance)


            If bool_Allowance Then
                d_Allowance = Double.Parse(txtRate.Text)
                txtRate.Text = FormatNumber(txtRate.Text, 2)
            Else
                'txtRate.Text = ""
            End If

            If bool_Allowance Then
                c_Allowance = Double.Parse(txtAmount.Text)
                txtAmount.Text = FormatNumber(txtAmount.Text, 2)
            Else
                'txtAmount.Text = ""
            End If

            If bool_Allowance Then
                e_Allowance = Double.Parse(txttotal.Text)
                txttotal.Text = FormatNumber(txttotal.Text, 2)
            Else
                'txtAmount.Text = ""
            End If

            txttotal.Text = txtRate.Text * txtAmount.Text



        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtAmount_TextChanged(sender As Object, e As EventArgs) Handles txtAmount.TextChanged
        Try
            getNumber()

            strErrorMessage = ""
            If String.IsNullOrEmpty(txtRate.Text) Then
                strErrorMessage += "Rate Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtRate_TextChanged(sender As Object, e As EventArgs) Handles txtRate.TextChanged
        Try
            getNumber()

            strErrorMessage = ""
            If String.IsNullOrEmpty(txtAmount.Text) Then
                strErrorMessage += "Amount Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtFundDate.Text) Then
                strErrorMessage += "Fund Transfer Date Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtdocumentno.Text) Then
                strErrorMessage += "Document Code Must Be Filled In.<br />"

            End If

            If String.IsNullOrEmpty(txtplanttransfer.Text) Then
                strErrorMessage += "Plant Must Be Selected.<br />"

            End If

            Dim cFT As New clsFinCon
            Dim dtDetail As New DataTable
            dtDetail = Session("FundTransfer_Edit.dtDetail")

            For i As Integer = 0 To dtDetail.Rows.Count - 1
                Dim Transaction As String = String.Empty
                '    Dim Payment As String = String.Empty


                'If Not DBNull.Value.Equals(dtDetail.Rows(i).Item("TimeWeight").ToString) Then
                '    Transaction = dtDetail.Rows(i).Item("TimeWeight").ToString
                'End If
                '    'If Not DBNull.Value.Equals(dtDetail.Rows(i).Item("PaymentType_StaffClaim").ToString) Then
                '    '    Transaction = dtDetail.Rows(i).Item("PaymentType_StaffClaim").ToString
                '    'End If
                If String.IsNullOrEmpty(dtDetail.Rows(0).Item(0)) Then
                    strErrorMessage += "Detail Must Be Add In. <br/>"
                End If

            Next


            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cFundTransfer As New clsFinCon
            cFundTransfer.Pk_TrFundTransfer = CType(Session("FundTransferEdit.Pk"), Long)
            cFundTransfer.FundTransferCode = txtftcode.Text
            cFundTransfer.FundTransferDate = CDate(txtFundDate.Text)
            cFundTransfer.FkPlantFundTransfer = hfPlantTransfer.Value
            cFundTransfer.PaymentTypeFundTransfer = rbtype.SelectedValue
            cFundTransfer.DocumentNoFundTransfer = txtdocumentno.Text
            cFundTransfer.NoteFundTransfer = txtDescription.Text
            cFundTransfer.PICByFundTransfer = Session("UserPK")
            cFundTransfer.PICDateFundTransfer = Date.Now
            cFundTransfer.dtFundTransfer = Session("FundTransfer_Edit.dtDetail")
            'If cFundTransfer.CheckFundTransfer(strErrorMessage) Then
            'If cFundTransfer.ResultFundTransfer = 0 Then
            If cFundTransfer.EditFundTransfer(strErrorMessage) Then

                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeFundTransfer = "Edit"
                cAuditTrail.PICByFundTransfer = Session("UserPK")
                cAuditTrail.PICDateFundTransfer = Date.Now
                cAuditTrail.PageFundTransfer = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionFundTransfer = "Editing Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtftcode.Text
                If Not cAuditTrail.CreateActionTrailFundTransfer(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("FundTransfer_View.aspx")
                'Else
                '    Throw New Exception(strErrorMessage)
                'End If
                'Else
                '    Throw New Exception("FundTransfer Code Already Exist. Please Insert Different FundTransfer Code.")
                'End If
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    'Protected Sub txttotal_TextChanged(sender As Object, e As EventArgs) Handles txttotal.TextChanged
    '    getNumber()
    'End Sub

End Class