Imports ClsMaxfoss
Imports System.IO
Imports System.Data
Public Class CompanyInfo_Edit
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

                            If String.IsNullOrEmpty(Session("CompanyInfoEdit.Pk").ToString) Then
                                Response.Redirect("CompanyInfo_View.aspx")
                            End If

                            btnBrowseBank.Attributes.Add("onclick", "javascript:return OpenPopupBank('" & hfBank.ClientID & "','" & txtbank.ClientID & "')")
                            txtbank.Attributes.Add("readonly", "readonly")

                            BtnBrowseCoa.Attributes.Add("onclick", "javascript:return OpenPopupCOAPlant('" & hfCOA.ClientID & "','" & txtcoa.ClientID & "')")
                            txtcoa.Attributes.Add("readonly", "readonly")

                            Dim PkId As String = Session("CompanyInfoEdit.Pk")

                            Dim cBranch As New ClsCompro
                            cBranch.Pk = PkId
                            If cBranch.RetrieveCompros(strErrorMessage) Then
                                txtname.Text = cBranch.ComproName
                                txtaddress1.Text = cBranch.Address1
                                txtAddress2.Text = cBranch.Address2
                                txtrt.Text = cBranch.RT
                                txtrw.Text = cBranch.RW
                                txtzipcode.Text = cBranch.ZipCode
                                txtphone.Text = cBranch.Phone
                                txtfax.Text = cBranch.Fax
                                txtemail.Text = cBranch.Email
                                txtNoNPWP.Text = cBranch.NPWPNo.ToString.Substring(0, 2)
                                txtNoNPWP1.Text = cBranch.NPWPNo.ToString.Substring(3, 3)
                                txtNoNPWP2.Text = cBranch.NPWPNo.ToString.Substring(7, 3)
                                txtNoNPWP3.Text = cBranch.NPWPNo.ToString.Substring(11, 1)
                                txtNoNPWP4.Text = cBranch.NPWPNo.ToString.Substring(13, 3)
                                txtNoNPWP5.Text = cBranch.NPWPNo.ToString.Substring(17, 3)
                                txtnpwpdate.Text = cBranch.NPWPDate
                                txtvatsign.Text = cBranch.NPWPSigning
                                txttaxno.Text = cBranch.TaxNo

                                Dim dsDetil As New DataSet
                                If cBranch.RetrieveDetilCompro(dsDetil, strErrorMessage) Then
                                    ViewState("CompanyInfo_Edit.dtAccount") = ""
                                    Dim dtAccount As DataTable = dsDetil.Tables(0)
                                    gvAccNo.DataSource = dtAccount
                                    gvAccNo.DataBind()
                                    ViewState("CompanyInfo_Edit.dtAccount") = dtAccount
                                End If
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsCompro
                            cAuditTrail.PICBy = Session("UserPK")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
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
        Response.Redirect("CompanyInfo_View.aspx")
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
    Protected Sub gvAccNo_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs)
        Try
            If e.CommandName.Equals("AddNew") Then
                Dim txtcontact As TextBox = gvAccNo.FooterRow.FindControl("txtcontact")

                If String.IsNullOrEmpty(txtcontact.Text) Then
                    Throw New Exception("Invalid Data. Please Fill In All Columns.")
                End If

                Dim dtAccount As New DataTable
                dtAccount = ViewState("CompanyInfo_Edit.dtAccount")


                If Not String.IsNullOrEmpty(dtAccount.Rows(0).Item(0).ToString) Then
                    dtAccount.Rows.Add()
                Else
                    'GridView1.Rows(0).Cells(1).Visible = True
                    'GridView1.Rows(0).Cells(2).Visible = True
                End If
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("AccNo") = txtcontact.Text
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("AccName") = txtphone.Text
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Fk_MsBank") = hfBank.Value
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("BankName") = txtbank.Text
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Fk_COA") = hfCOA.Value
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("COACode") = txtcoa.Text

                ViewState("CompanyInfo_Edit.dtAccount") = dtAccount

                gvAccNo.DataSource = dtAccount
                gvAccNo.DataBind()
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvAccNo_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvAccNo.RowDeleting
        Try
            Dim dtHeader As New DataTable
            dtHeader = ViewState("CompanyInfo_Edit.dtAccount")
            Dim RefNo As String = dtHeader.Rows(e.RowIndex).Item("AccNo")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("CompanyInfo_Edit.dtAccount") = dtHeader

                gvAccNo.DataSource = dtHeader
                gvAccNo.DataBind()
                gvAccNo.Rows(0).Cells(5).Visible = False
                gvAccNo.Rows(0).Cells(6).Visible = False
            Else
                ViewState("CompanyInfo_Edit.dtAccount") = dtHeader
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
            dtHeader = ViewState("CompanyInfo_Edit.dtAccount")
            gvAccNo.DataSource = dtHeader
            gvAccNo.DataBind()
            Dim RefNo1 As Label = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("lblaccno")
            Dim RefNo2 As Label = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("lblaccname")
            Dim RefNo3 As Label = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("lblfkbank")
            Dim RefNo4 As Label = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("lblbank")
            Dim RefNo6 As Label = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("lblfkcoa")
            Dim RefNo7 As Label = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("lblcoano")
            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("AccNo") = RefNo1.Text) And (dtHeader.Rows(i).Item("AccName") = RefNo2.Text) And (dtHeader.Rows(i).Item("Fk_MsBank") = RefNo3.Text) And (dtHeader.Rows(i).Item("BankName") = RefNo4.Text) And (dtHeader.Rows(i).Item("Fk_COA") = RefNo6.Text) And (dtHeader.Rows(i).Item("COACode") = RefNo7.Text) Then
                        txtnoacc.Text = dtHeader.Rows(i).Item("AccNo")
                        TextBox1.Text = dtHeader.Rows(i).Item("AccName")
                        hfBank.Value = dtHeader.Rows(i).Item("Fk_MsBank")
                        txtbank.Text = dtHeader.Rows(i).Item("BankName")
                        hfCOA.Value = dtHeader.Rows(i).Item("Fk_COA")
                        txtcoa.Text = dtHeader.Rows(i).Item("COACode")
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
                dr("BankName") = ""
                dr("COACode") = ""
                dtHeader.Rows.Add(dr)

                ViewState("CompanyInfo_Edit.dtAccount") = dtHeader

                gvAccNo.DataSource = dtHeader
                gvAccNo.DataBind()
                'gvAccNo.Rows(0).Cells(3).Visible = False
                'gvAccNo.Rows(0).Cells(4).Visible = False
            Else
                ViewState("CompanyInfo_Edit.dtAccount") = dtHeader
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
            If String.IsNullOrEmpty(txtname.Text) Then
                strErrorMessage += "Company Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtnoacc.Text) Then
                strErrorMessage += "Account No Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(TextBox1.Text) Then
                strErrorMessage += "Account Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtcoa.Text) Then
                strErrorMessage += "COA No Must Be Filled In.<br />"
            End If


            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtHeader As New DataTable
            dtHeader = ViewState("CompanyInfo_Edit.dtAccount")

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If dtHeader.Rows(i).Item("AccNo").ToString = txtnoacc.Text Then
                    If dtHeader.Rows(i).Item("AccName").ToString = TextBox1.Text Then
                        If dtHeader.Rows(i).Item("BankName").ToString = txtbank.Text Then
                            If dtHeader.Rows(i).Item("COACode").ToString = txtcoa.Text Then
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
            dr("Fk_MsBank") = hfBank.Value
            dr("BankName") = txtbank.Text
            dr("Fk_COA") = hfCOA.Value
            dr("COACode") = txtcoa.Text
            dtHeader.Rows.Add(dr)

            txtnoacc.Text = ""
            TextBox1.Text = ""
            txtbank.Text = ""
            txtcoa.Text = ""
            If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
                dtHeader.Rows.RemoveAt(0)
            End If
            ViewState("CompanyInfo_Edit.dtAccount") = dtHeader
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

    Protected Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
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
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If
            If String.IsNullOrEmpty(txtrt.Text) Then
                strErrorMessage += "RT Must Be Filled In.<br />"
            Else
                If Not IsNumeric(txtrt.Text) Then
                    strErrorMessage += "RT Must Be Numeric Only.<br />"
                End If
            End If
            If String.IsNullOrEmpty(txtrw.Text) Then
                strErrorMessage += "RW Must Be Filled In.<br />"
            Else
                If Not IsNumeric(txtrw.Text) Then
                    strErrorMessage += "RW Must Be Numeric Only.<br />"
                End If
            End If


            Dim dtHeader As New DataTable

            dtHeader = ViewState("CompanyInfo_Edit.dtAccount")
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
            cBranch.Pk = Session("CompanyInfoEdit.Pk")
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
            cBranch.dtbank = ViewState("CompanyInfo_Edit.dtAccount")
            'If cBranch.CheckCompro(strErrorMessage) Then
            If cBranch.EditCompro(strErrorMessage) Then
                Dim cAuditTrail As New ClsCompro
                cAuditTrail.Type = "Edit"
                cAuditTrail.PICBy = Session("UserPK")
                cAuditTrail.PICDate = Date.Now
                cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.Description = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtname.Text
                If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("CompanyInfo_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtfax_TextChanged(sender As Object, e As EventArgs) Handles txtfax.TextChanged
        Try
            strErrorMessage = ""
            If Not IsNumeric(txtfax.Text) Then
                strErrorMessage += "Fax Must Be Numeric Only.<br />"
                txtfax.Text = ""
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtphone_TextChanged(sender As Object, e As EventArgs) Handles txtphone.TextChanged
        Try
            strErrorMessage = ""
            If Not IsNumeric(txtphone.Text) Then
                strErrorMessage += "Phone Must Be Numeric Only.<br />"
                txtphone.Text = ""
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtnoacc_TextChanged(sender As Object, e As EventArgs) Handles txtnoacc.TextChanged
        Try
            strErrorMessage = ""
            If Not IsNumeric(txtnoacc.Text) Then
                strErrorMessage += "Account No Bank Must Be Numeric Only.<br />"
                txtnoacc.Text = ""
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class