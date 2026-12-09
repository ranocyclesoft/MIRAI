Imports ClsMaxfoss
Imports System.IO
Imports System.Data
Public Class CompanyInfo_Add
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
                            btnBrowseBank.Attributes.Add("onclick", "javascript:return OpenPopupBank('" & hfBank.ClientID & "','" & txtbank.ClientID & "')")
                            txtbank.Attributes.Add("readonly", "readonly")

                            btnBrowseCoa.Attributes.Add("onclick", "javascript:return OpenPopupCOAPlant('" & hfCoa.ClientID & "','" & txtcoa.ClientID & "')")
                            txtcoa.Attributes.Add("readonly", "readonly")

                            Dim cAuditTrail As New ClsCompro
                            cAuditTrail.PICBy = Session("UserPK")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            'Bank Info'
                            Dim dtSource As DataTable = New DataTable()

                            dtSource.Columns.Add("AccNo")
                            dtSource.Columns.Add("AccName")
                            dtSource.Columns.Add("Fk_MsBank")
                            dtSource.Columns.Add("COANo")

                            Dim dr As DataRow
                            dr = dtSource.NewRow()

                            dr("AccNo") = ""
                            dr("AccName") = ""
                            dr("Fk_MsBank") = ""
                            dr("COANo") = ""

                            dtSource.Rows.Add(dr)

                            ViewState("dtAccount") = dtSource

                            gvAccNo.DataSource = dtSource
                            gvAccNo.DataBind()
                            'gvAccNo.Rows(0).Cells(5).Visible = False
                            'gvAccNo.Rows(0).Cells(6).Visible = False
                            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                                dtSource.Rows.RemoveAt(0)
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
        Response.Redirect("CompanyInfo_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtname.Text) Then
                strErrorMessage += "Company Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtaddress1.Text) Then
                strErrorMessage += "Address 1 Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtAddress2.Text) Then
                strErrorMessage += "Address 2 Must Be Filled In. <br />"
            End If
            If String.IsNullOrEmpty(txtzipcode.Text) Then
                strErrorMessage += "Zip Code Must Be Filled In. <br />"
            End If
            If String.IsNullOrEmpty(txtphone.Text) Then
                strErrorMessage += "Phone No Must Be Filled In. <br />"
            End If
            If String.IsNullOrEmpty(txtfax.Text) Then
                strErrorMessage += "Fax No Must Be Filled In. <br />"
            End If
            If String.IsNullOrEmpty(txtAddress2.Text) Then
                strErrorMessage += "Address 2 Must Be Filled In. <br />"
            End If


            If String.IsNullOrEmpty(txtemail.Text) Then
                strErrorMessage += "Email Must Be Filled In.<br />"
            ElseIf Not EmailAddressCheck(txtemail.Text) Then
                strErrorMessage += "Email Not Valid.<br />"
            End If
            If String.IsNullOrEmpty(txtNoNPWP.Text & txtNoNPWP1.Text & txtNoNPWP2.Text & txtNoNPWP3.Text & txtNoNPWP4.Text & txtNoNPWP5.Text) Then
                strErrorMessage += "NPWP No Must Be Filled In. <br />"
            End If
            If String.IsNullOrEmpty(txtnpwpdate.Text) Then
                strErrorMessage += "NPWP Date Must Be Filled In. <br />"
            End If
            If String.IsNullOrEmpty(txtvatsign.Text) Then
                strErrorMessage += "VAT Signing Must Be Filled In. <br />"
            End If

            Dim dtHeader As New DataTable

            dtHeader = ViewState("dtAccount")
            gvAccNo.DataSource = dtHeader

            If dtHeader.Rows.Count > 0 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    Dim Account As String = String.Empty
                    'Dim Contact As String = String.Empty


                    If Not DBNull.Value.Equals(dtHeader.Rows(i).Item("AccNo").ToString) Then
                        Account = dtHeader.Rows(i).Item("AccNo").ToString
                    End If
                    If String.IsNullOrEmpty(Account) Then
                        strErrorMessage += "List Of Transaction Must Be Filled In. <br/>"
                    End If

                Next
            Else
                strErrorMessage += "Detail Acount Bank Must Be Filled In. <br/>"
            End If


            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cBranch As New ClsCompro
            cBranch.ComproName = txtname.Text
            cBranch.Address1 = txtaddress1.Text
            cBranch.Address2 = txtAddress2.Text
            cBranch.RT = txtrt.Text
            cBranch.RW = txtrw.Text
            cBranch.ZipCode = txtzipcode.Text
            cBranch.Phone = txtphone.Text
            cBranch.Fax = txtfax.Text
            cBranch.Email = txtemail.Text
            cBranch.NPWPNo = txtNoNPWP.Text & lblNPWP.Text & txtNoNPWP1.Text & lblNPWP1.Text & txtNoNPWP2.Text & lblNPWP2.Text & txtNoNPWP3.Text & lblNPWP3.Text & txtNoNPWP4.Text & lblNPWP4.Text & txtNoNPWP5.Text
            cBranch.NPWPDate = txtnpwpdate.Text
            cBranch.NPWPSigning = txtvatsign.Text
            cBranch.TaxNo = txttaxno.Text
            cBranch.PICBy = Session("UserPK")
            cBranch.PICDate = Date.Now
            cBranch.dtDetail = ViewState("Header")
            cBranch.dtbank = ViewState("dtAccount")
            cBranch.Fk_Bank = hfBank.Value
            cBranch.FkCOA = hfCoa.Value
            If cBranch.CheckCompro(strErrorMessage) Then
                If cBranch.CreateCompro(strErrorMessage) Then
                    Dim cAuditTrail As New ClsCompro
                    cAuditTrail.Type = "Create New"
                    cAuditTrail.PICBy = Session("UserPK")
                    cAuditTrail.PICDate = Date.Now
                    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                    cAuditTrail.Description = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtname.Text
                    If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If

                    Response.Redirect("CompanyInfo_View.aspx")
                Else
                    Throw New Exception(strErrorMessage)
                End If
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvAccNo_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvAccNo.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvAccNo_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvAccNo.RowDeleting
        Try
            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtAccount")
            Dim RefNo As String = dtHeader.Rows(e.RowIndex).Item("AccNo")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("dtAccount") = dtHeader

                gvAccNo.DataSource = dtHeader
                gvAccNo.DataBind()
                gvAccNo.Rows(0).Cells(3).Visible = False
                gvAccNo.Rows(0).Cells(4).Visible = False
            Else
                ViewState("dtAccount") = dtHeader
                gvAccNo.DataSource = dtHeader
                gvAccNo.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvAccNo_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvAccNo.RowEditing
        Try
            gvAccNo.EditIndex = e.NewEditIndex
            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtAccount")
            gvAccNo.DataSource = dtHeader
            gvAccNo.DataBind()
            Dim RefNo1 As Label = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("lblaccno")
            Dim RefNo2 As Label = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("lblaccname")
            Dim RefNo3 As Label = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("lblbank")
            Dim RefNo4 As Label = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("lblcoano")
            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("AccNo") = RefNo1.Text) And (dtHeader.Rows(i).Item("AccName") = RefNo2.Text) And (dtHeader.Rows(i).Item("Fk_MsBank") = RefNo3.Text) And (dtHeader.Rows(i).Item("COANo") = RefNo4.Text) Then
                        txtnoacc.Text = dtHeader.Rows(i).Item("AccNo")
                        TextBox1.Text = dtHeader.Rows(i).Item("AccName")
                        txtbank.Text = dtHeader.Rows(i).Item("Fk_MsBank")
                        txtcoa.Text = dtHeader.Rows(i).Item("COANo")
                        dtHeader.Rows.Remove(dtHeader.Rows(i))
                        Exit For
                    End If
                Next
            End If
            gvAccNo.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtHeader.NewRow()

                dr("AccNo") = ""
                dr("AccName") = ""
                dr("Fk_MsBank") = ""
                dr("COANo") = ""
                dtHeader.Rows.Add(dr)

                ViewState("dtAccount") = dtHeader

                gvAccNo.DataSource = dtHeader
                gvAccNo.DataBind()
                'gvAccNo.Rows(0).Cells(3).Visible = False
                'gvAccNo.Rows(0).Cells(4).Visible = False
            Else
                ViewState("dtAccount") = dtHeader
                gvAccNo.DataSource = dtHeader
                gvAccNo.DataBind()
            End If

        Catch ex As Exception
            gvAccNo.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub

    Protected Sub btnAddBranch_Click(sender As Object, e As EventArgs) Handles btnAddBranch.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtnoacc.Text) Then
                strErrorMessage += "Account No Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(TextBox1.Text) Then
                strErrorMessage += "Account Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtbank.Text) Then
                strErrorMessage += "Bank Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtcoa.Text) Then
                strErrorMessage += "COA No Must Be Selected.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtAccount")

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If dtHeader.Rows(i).Item("AccNo").ToString = txtnoacc.Text Then
                    If dtHeader.Rows(i).Item("AccName").ToString = TextBox1.Text Then
                        If dtHeader.Rows(i).Item("Fk_MsBank").ToString = txtbank.Text Then
                            If dtHeader.Rows(i).Item("COANo").ToString = txtcoa.Text Then
                            End If
                        End If
                    End If
                    Throw New Exception(strErrorMessage)
                End If
            Next
            Dim dr As DataRow
            dr = dtHeader.NewRow()
            dr("AccNo") = txtnoacc.Text
            dr("AccName") = TextBox1.Text
            dr("Fk_MsBank") = txtbank.Text
            dr("COANo") = txtcoa.Text
            dtHeader.Rows.Add(dr)

            txtnoacc.Text = ""
            TextBox1.Text = ""
            txtbank.Text = ""
            txtcoa.Text = ""
            If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
                dtHeader.Rows.RemoveAt(0)
            End If
            ViewState("dtAccount") = dtHeader
            gvAccNo.DataSource = dtHeader
            gvAccNo.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Function EmailAddressCheck(ByVal emailAddress As String) As Boolean

        Dim pattern As String = "^[a-zA-Z][\w\.-]*[a-zA-Z0-9]@[a-zA-Z0-9][\w\.-]*[a-zA-Z0-9]\.[a-zA-Z][a-zA-Z\.]*[a-zA-Z]$"
        Dim emailAddressMatch As Match = Regex.Match(emailAddress, pattern)
        If emailAddressMatch.Success Then
            EmailAddressCheck = True
        Else
            EmailAddressCheck = False
        End If
    End Function

    'Protected Sub txtphone_TextChanged(sender As Object, e As EventArgs) Handles txtphone.TextChanged
    '    Try
    '        strErrorMessage = ""
    '        If Not IsNumeric(txtphone.Text) Then
    '            strErrorMessage += "Phone Must Be Numeric Only.<br />"
    '            txtphone.Text = ""
    '        End If

    '        If Not String.IsNullOrEmpty(strErrorMessage) Then
    '            Throw New Exception(strErrorMessage)
    '        End If
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub

    'Protected Sub txtfax_TextChanged(sender As Object, e As EventArgs) Handles txtfax.TextChanged
    '    Try
    '        strErrorMessage = ""
    '        If Not IsNumeric(txtfax.Text) Then
    '            strErrorMessage += "Fax Must Be Numeric Only.<br />"
    '            txtfax.Text = ""
    '        End If

    '        If Not String.IsNullOrEmpty(strErrorMessage) Then
    '            Throw New Exception(strErrorMessage)
    '        End If
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub

    'Protected Sub txtnoacc_TextChanged(sender As Object, e As EventArgs) Handles txtnoacc.TextChanged
    '    Try
    '        strErrorMessage = ""
    '        If Not IsNumeric(txtnoacc.Text) Then
    '            strErrorMessage += "Account No Bank Must Be Numeric Only.<br />"
    '            txtcoa.Text = ""
    '        End If

    '        If Not String.IsNullOrEmpty(strErrorMessage) Then
    '            Throw New Exception(strErrorMessage)
    '        End If
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub
End Class