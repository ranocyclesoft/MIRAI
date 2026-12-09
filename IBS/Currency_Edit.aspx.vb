Imports System.IO
Imports ClsMaxfoss
Imports System.Data.SqlClient

Public Class Currency_Edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Sub getNumber()
        Try

            Dim bool_Allowance As Boolean

            Dim d_Allowance As Double = 0


            Double.TryParse(txtRate.Text, bool_Allowance)


            If bool_Allowance Then
                d_Allowance = Double.Parse(txtRate.Text)
                txtRate.Text = FormatNumber(txtRate.Text, 2)
            Else
                txtRate.Text = ""
            End If

        Catch ex As Exception
            Throw ex
        End Try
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
                            If String.IsNullOrEmpty(Session("CurrencyEdit.Code").ToString) Then
                                Response.Redirect("Currency_View.aspx")
                            End If
                            Dim PkId As String = Session("CurrencyEdit.Code")

                            Dim cAuditTrail As New ClsMaxfoss.clsFinCon
                            cAuditTrail.PICByCurrency = Session("UserPK")
                            cAuditTrail.PICDateCurrency = Date.Now
                            cAuditTrail.PageCurrency = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                            cAuditTrail.DescriptionCurrency = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailCurrency(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            'Dim dtSource As DataTable = New DataTable()



                            'dtSource.Columns.Add("Type")
                            'dtSource.Columns.Add("StartDate")
                            'dtSource.Columns.Add("EndDate")
                            'dtSource.Columns.Add("ValueCurrency")


                            'Dim dr As DataRow
                            'dr = dtSource.NewRow()

                            'dr("Type") = ""
                            'dr("StartDate") = ""
                            'dr("EndDate") = ""
                            'dr("ValueCurrency") = ""
                            'dtSource.Rows.Add(dr)

                            'ViewState("Detail") = dtSource

                            'gvItem.DataSource = dtSource
                            'gvItem.DataBind()

                            'If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                            '    dtSource.Rows.RemoveAt(0)
                            'End If

                            Dim cCurrency As New clsFinCon
                            cCurrency.CurrencyCode = Session("CurrencyEdit.Code")
                            If cCurrency.RetrieveCurrencys(dsData, strErrorMessage) Then
                                Session("CurrencyEdit.Pk") = cCurrency.PkCurrency_MsCurrency
                                txtCurrencyCode.Text = cCurrency.CurrencyCode
                                txtCurrencyName.Text = cCurrency.CurrencyName
                                txtDescription.Text = cCurrency.DescriptionCurrency.Replace("[newline]", Environment.NewLine)

                                Dim dsDetil As New DataSet
                                If cCurrency.RetrieveDetilCurrency(dsDetil, strErrorMessage) Then
                                    ViewState("Detail") = ""
                                    Dim dtDetil As DataTable = dsDetil.Tables(0)
                                    ViewState("Detail") = dtDetil
                                    If dtDetil.Rows.Count = 0 Then
                                        dtDetil.Rows.Add()
                                        gvItem.DataSource = dtDetil
                                        gvItem.DataBind()
                                        gvItem.Rows(0).Cells(5).Visible = False
                                        gvItem.Rows(0).Cells(6).Visible = False
                                    Else
                                        gvItem.DataSource = dtDetil
                                        gvItem.DataBind()

                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If
                            Else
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

    Protected Sub txtRate_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtRate.TextChanged
        Call getNumber()
    End Sub

    Protected Sub btnAddDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAddDetail.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtCurrencyCode.Text) Then
                strErrorMessage += "Currency Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtStartDate.Text) Then
                strErrorMessage += "Start Date Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtEndDate.Text) Then
                strErrorMessage += "End Date Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtRate.Text) Then
                strErrorMessage += "Rate Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If


            Dim dtHeader As New DataTable
            dtHeader = ViewState("Detail")

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If dtHeader.Rows(i).Item("Type").ToString = rbtype.SelectedValue Then
                    If dtHeader.Rows(i).Item("StartDate").ToString = txtStartDate.Text Then
                        If dtHeader.Rows(i).Item("EndDate").ToString = txtEndDate.Text Then
                            Throw New Exception("Type Already Exist.")
                        End If
                    End If

                End If
            Next

            Dim dr As DataRow
            dr = dtHeader.NewRow()
            dr("Type") = rbtype.SelectedValue
            dr("StartDate") = txtStartDate.Text
            dr("EndDate") = txtEndDate.Text
            dr("ValueCurrency") = txtRate.Text
            dtHeader.Rows.Add(dr)

            txtStartDate.Text = ""
            txtEndDate.Text = ""
            txtRate.Text = ""
            rbtype.SelectedValue = ""
            If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
                dtHeader.Rows.RemoveAt(0)
            End If

            ViewState("Detail") = dtHeader
            gvItem.DataSource = dtHeader
            gvItem.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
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
            Dim RefNo As String = dtHeader.Rows(e.RowIndex).Item("StartDate")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("Detail") = dtHeader

                gvItem.DataSource = dtHeader
                gvItem.DataBind()
            Else
                ViewState("Detail") = dtHeader
                gvItem.DataSource = dtHeader
                gvItem.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvItem.RowEditing
        Try
            gvItem.EditIndex = e.NewEditIndex
            Dim dtHeader As New DataTable

            Dim SqlConn As New SqlConnection(ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString())
            Dim SqlCmd As New SqlCommand
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkPaymentVoucher", SqlDbType.BigInt).Value = Session("CurrencyEdit.Pk")
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Currency_RetrieveDetil @FkPaymentVoucher"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dtHeader)
            SqlConn.Close()
            gvItem.DataSource = dtHeader
            gvItem.DataBind()
            Dim RefNo1 As Label = gvItem.Rows(gvItem.EditIndex).FindControl("lblStartDate")
            Dim RefNo2 As Label = gvItem.Rows(gvItem.EditIndex).FindControl("lblEndDate")
            Dim RefNo3 As Label = gvItem.Rows(gvItem.EditIndex).FindControl("lblRefNo")

            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("StartDate") = RefNo1.Text) And (dtHeader.Rows(i).Item("EndDate") = RefNo2.Text) And (dtHeader.Rows(i).Item("Type") = RefNo3.Text) Then
                        rbtype.SelectedValue = dtHeader.Rows(i).Item("Type")
                        txtStartDate.Text = dtHeader.Rows(i).Item("StartDate")
                        txtEndDate.Text = dtHeader.Rows(i).Item("EndDate")
                        txtRate.Text = dtHeader.Rows(i).Item("ValueCurrency")
                        dtHeader.Rows.Remove(dtHeader.Rows(i))
                        Exit For
                    End If
                Next
            End If
            gvItem.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtHeader.NewRow()

                dr("Type") = ""
                dr("StartDate") = DBNull.Value
                dr("EndDate") = DBNull.Value
                dr("ValueCurrency") = DBNull.Value
                dtHeader.Rows.Add(dr)

                ViewState("Detail") = dtHeader

                gvItem.DataSource = dtHeader
                gvItem.DataBind()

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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("Currency_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtCurrencyCode.Text) Then
                strErrorMessage += "Currency Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCurrencyName.Text) Then
                strErrorMessage += "Currency Name Must Be Fill. <br />"
            End If
            Dim dtHeader As New DataTable

            dtHeader = ViewState("Detail")
            gvItem.DataSource = dtHeader
            If dtHeader.Rows.Count > 0 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    Dim Account As String = String.Empty
                    'Dim Contact As String = String.Empty


                    If Not DBNull.Value.Equals(dtHeader.Rows(i).Item("StartDate").ToString) Then
                        Account = dtHeader.Rows(i).Item("StartDate").ToString
                    End If
                    If Not DBNull.Value.Equals(dtHeader.Rows(i).Item("EndDate").ToString) Then
                        Account = dtHeader.Rows(i).Item("EndDate").ToString
                    End If
                    If Not DBNull.Value.Equals(dtHeader.Rows(i).Item("ValueCurrency").ToString) Then
                        Account = dtHeader.Rows(i).Item("ValueCurrency").ToString
                    End If
                    If String.IsNullOrEmpty(Account) Then
                        strErrorMessage += "List Of Transaction Must Be Filled In. <br/>"
                    End If

                Next
            Else
                strErrorMessage += "Detail Currency Must Be Filled In. <br/>"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cCurrency As New ClsMaxfoss.clsFinCon
            cCurrency.PkCurrency_MsCurrency = Session("CurrencyEdit.Pk")
            cCurrency.CurrencyCode = txtCurrencyCode.Text
            cCurrency.CurrencyName = txtCurrencyName.Text
            cCurrency.DescriptionCurrency = txtDescription.Text.Replace(Environment.NewLine, "[newline]")
            cCurrency.PICByCurrency = Session("UserPK")
            cCurrency.PICDateCurrency = Date.Now
            cCurrency.dtDetailCurrency = ViewState("Detail")

            If cCurrency.EditCurrency(strErrorMessage) Then 'And cCurrency.CreatePaymentVoucherDetail(strErrorMessage) Then
                Dim cAuditTrail As New ClsMaxfoss.clsFinCon
                cAuditTrail.TypeCurrency = "Create New"
                cAuditTrail.PICByCurrency = Session("UserPK")
                cAuditTrail.PICDateCurrency = Date.Now
                cAuditTrail.PageCurrency = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                cAuditTrail.DescriptionCurrency = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCurrencyCode.Text
                If Not cAuditTrail.CreateActionTrailCurrency(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("Currency_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtEndDate_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtEndDate.TextChanged
        If String.IsNullOrEmpty(txtStartDate.Text) = False Then
            If txtEndDate.Text < txtStartDate.Text Then
                txtEndDate.Text = txtStartDate.Text
            End If
        End If
    End Sub
End Class