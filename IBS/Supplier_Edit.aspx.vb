Imports System.IO
Imports ClsMaxfoss
Imports System.Data.SqlClient
Public Class Supplier_Edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isEdit_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            btnBrowseBank.Attributes.Add("onclick", "javascript:return OpenPopupBank('" & hfBank.ClientID & "','" & txtbank.ClientID & "')")
                            txtbank.Attributes.Add("readonly", "readonly")

                            btnBrowseCurrency.Attributes.Add("onclick", "javascript:return OpenPopupCurrency('" & hfCurrency.ClientID & "','" & txtcurrency.ClientID & "')")
                            txtcurrency.Attributes.Add("readonly", "readonly")

                            btnBrowseCoaSupplier.Attributes.Add("onclick", "javascript:return OpenPopupCOAPlant('" & hfCOASupplier.ClientID & "','" & txtCoaSupplier.ClientID & "')")
                            txtCoaSupplier.Attributes.Add("readonly", "readonly")

                            If String.IsNullOrEmpty(Session("SupplierEdit.Pk").ToString) Then
                                Response.Redirect("Supplier_View.aspx")
                            End If
                            Dim PkId As String = Session("SupplierEdit.Pk")

                            Dim cSuppplier As New clsPurchasing
                            cSuppplier.PkMsSupplier = PkId
                            If cSuppplier.RetrieveSuppliers(strErrorMessage) Then
                                txtSupplierCode.Text = cSuppplier.SupplierCode
                                txtSupplierName.Text = cSuppplier.SupplierName
                                txtaddress.Text = cSuppplier.SupplierAddress
                                txtrt.Text = cSuppplier.RT
                                txtrw.Text = cSuppplier.RW
                                txtphone.Text = cSuppplier.SupplierPhone
                                txtfax.Text = cSuppplier.SupplierFax
                                txtwebsite.Text = cSuppplier.SupplierWebsite
                                txtemail.Text = cSuppplier.Email
                                txtNoNPWP.Text = cSuppplier.NPWPNo.ToString.Substring(0, 2)
                                If (cSuppplier.NPWPNo.Length >= 6) Then
                                    txtNoNPWP1.Text = cSuppplier.NPWPNo.ToString.Substring(3, 3)
                                Else
                                    txtNoNPWP1.Text = ""
                                End If
                                If (cSuppplier.NPWPNo.Length >= 10) Then
                                    txtNoNPWP1.Text = cSuppplier.NPWPNo.ToString.Substring(7, 3)
                                Else
                                    txtNoNPWP1.Text = ""
                                End If
                                If (cSuppplier.NPWPNo.Length >= 12) Then
                                    txtNoNPWP1.Text = cSuppplier.NPWPNo.ToString.Substring(11, 1)
                                Else
                                    txtNoNPWP1.Text = ""
                                End If
                                If (cSuppplier.NPWPNo.Length >= 16) Then
                                    txtNoNPWP1.Text = cSuppplier.NPWPNo.ToString.Substring(13, 3)
                                Else
                                    txtNoNPWP1.Text = ""
                                End If
                                If (cSuppplier.NPWPNo.Length >= 20) Then
                                    txtNoNPWP1.Text = cSuppplier.NPWPNo.ToString.Substring(17, 3)
                                Else
                                    txtNoNPWP1.Text = ""
                                End If
                                txtnpwpname.Text = cSuppplier.NPWPName
                                txtnpwpaddress.Text = cSuppplier.NPWPAddress
                                txtDescription.Text = cSuppplier.DescriptionSupplier
                                hfBank.Value = cSuppplier.FkBank
                                hfCurrency.Value = cSuppplier.FkCurrency
                                If ddlPaymentTerm.SelectedValue = 1 Then
                                    trDay.Visible = False
                                Else
                                    trDay.Visible = True
                                End If
                                txtdays.Text = cSuppplier.Days
                                hfCOASupplier.Value = cSuppplier.FkCOASupplier
                                txtCoaSupplier.Text = cSuppplier.COASupplier

                                Dim dsDataDetail As New DataSet
                                If cSuppplier.RetrieveDetilSupplier(dsDataDetail, strErrorMessage) Then
                                    ViewState("Supplier_Edit.dtAccount") = ""
                                    Dim dtAccount As DataTable = dsDataDetail.Tables(1)
                                    ViewState("Supplier_Edit.dtAccount") = dtAccount
                                    If dtAccount.Rows.Count = 0 Then
                                        dtAccount.Rows.Add()
                                        gvSupAcc.DataSource = dtAccount
                                        gvSupAcc.DataBind()
                                        gvSupAcc.Rows(0).Cells(1).Visible = False
                                        gvSupAcc.Rows(0).Cells(2).Visible = False
                                    Else
                                        gvSupAcc.DataSource = dtAccount
                                        gvSupAcc.DataBind()
                                    End If

                                    ViewState("Supplier_Edit.dtContact") = ""
                                    Dim dtContact As DataTable = dsDataDetail.Tables(2)
                                    ViewState("Supplier_Edit.dtContact") = dtContact
                                    If dtContact.Rows.Count = 0 Then
                                        dtContact.Rows.Add()
                                        gvSuppCon.DataSource = dtContact
                                        gvSuppCon.DataBind()
                                        gvSuppCon.Rows(0).Cells(7).Visible = False
                                        gvSuppCon.Rows(0).Cells(8).Visible = False
                                    Else
                                        gvSuppCon.DataSource = dtContact
                                        gvSuppCon.DataBind()
                                    End If

                                    'ViewState("Supplier_Edit.dtDelivery") = ""
                                    'Dim dtDelivery As DataTable = dsDataDetail.Tables(2)
                                    'ViewState("Supplier_Edit.dtDelivery") = dtDelivery
                                    'If dtDelivery.Rows.Count = 0 Then
                                    '    dtDelivery.Rows.Add()
                                    '    gvdelivery.DataSource = dtDelivery
                                    '    gvdelivery.DataBind()
                                    '    gvdelivery.Rows(0).Cells(5).Visible = False
                                    '    gvdelivery.Rows(0).Cells(6).Visible = False
                                    'Else
                                    '    gvdelivery.DataSource = dtDelivery
                                    '    gvdelivery.DataBind()
                                    'End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If
                            Else
                                Throw New Exception(strErrorMessage)
                            End If
                        End If

                        Dim cAuditTrail As New clsPurchasing
                        cAuditTrail.PICBySupplier = Session("UserPK")
                        cAuditTrail.PICDateSupplier = Date.Now
                        cAuditTrail.PageSupplier = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                        cAuditTrail.DescriptionSupplier = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                        If Not cAuditTrail.CreateAccessTrailSupplier(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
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
        Response.Redirect("Supplier_View.aspx")
    End Sub

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtSupplierName.Text) Then
                strErrorMessage += "Supplier Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtaddress.Text) Then
                strErrorMessage += "Address Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtdays.Text) Then
                strErrorMessage += "Term Days Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCoaSupplier.Text) Then
                strErrorMessage += "COA Must Be Selected In.<br />"
            End If
            'If String.IsNullOrEmpty(txtemail.Text) Then
            '    strErrorMessage += "Email Must Be Filled In.<br />"
            'ElseIf Not EmailAddressCheck(txtemail.Text) Then
            '    strErrorMessage += " Email Not Valid.<br />"
            'End If

            Dim dtHeader As New DataTable

            dtHeader = ViewState("Supplier_Edit.dtAccount")
            gvSupAcc.DataSource = dtHeader

            If dtHeader.Rows.Count > 0 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    Dim Account As String = String.Empty
                    'Dim Contact As String = String.Empty


                    If Not DBNull.Value.Equals(dtHeader.Rows(i).Item("AccountNo").ToString) Then
                        Account = dtHeader.Rows(i).Item("AccountNo").ToString
                    End If
                    If String.IsNullOrEmpty(Account) Then
                        strErrorMessage += "List Of Transaction Must Be Filled In. <br/>"
                    End If

                Next
            Else
                strErrorMessage += "Detail Account Must Be Filled In. <br/>"
            End If

            Dim dtHeader1 As New DataTable

            dtHeader1 = ViewState("Supplier_Edit.dtContact")
            gvSuppCon.DataSource = dtHeader1

            If dtHeader1.Rows.Count > 0 Then
                For i As Integer = 0 To dtHeader1.Rows.Count - 1
                    'Dim Account As String = String.Empty
                    Dim Contact As String = String.Empty


                    If Not DBNull.Value.Equals(dtHeader1.Rows(i).Item("ContactName").ToString) Then
                        Contact = dtHeader1.Rows(i).Item("ContactName").ToString
                    End If
                    If String.IsNullOrEmpty(Contact) Then
                        strErrorMessage += "List Of Transaction Must Be Filled In. <br/>"
                    End If

                Next
            Else
                strErrorMessage += "Detail Contact Must Be Filled In. <br/>"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cSupplier As New clsPurchasing
            cSupplier.PkMsSupplier = Session("SupplierEdit.Pk")
            'cSupplier.SupplierCode = txtSupplierCode.Text
            cSupplier.SupplierName = txtSupplierName.Text
            'cSupplier.TypeSupplier = ddlSupType.SelectedValue
            cSupplier.COASupplier = txtCoaSupplier.Text
            cSupplier.SupplierAddress = txtaddress.Text
            cSupplier.RT = txtrt.Text
            cSupplier.RW = txtrw.Text
            cSupplier.SupplierPhone = txtphone.Text
            cSupplier.SupplierFax = txtfax.Text
            cSupplier.SupplierWebsite = txtwebsite.Text
            cSupplier.Email = txtemail.Text
            cSupplier.NPWPNo = txtNoNPWP.Text & lblNPWP.Text & txtNoNPWP1.Text & lblNPWP1.Text & txtNoNPWP2.Text & lblNPWP2.Text & txtNoNPWP3.Text & lblNPWP3.Text & txtNoNPWP4.Text & lblNPWP4.Text & txtNoNPWP5.Text
            cSupplier.NPWPName = txtnpwpname.Text
            cSupplier.NPWPAddress = txtnpwpaddress.Text
            cSupplier.NIK = txtNikSupplier.Text
            cSupplier.PaymentTerm = ddlPaymentTerm.SelectedValue
            cSupplier.Days = txtdays.Text
            cSupplier.DescriptionSupplier = txtDescription.Text
            cSupplier.FkCOASupplier = hfCOASupplier.Value
            cSupplier.PICBySupplier = Session("UserPK")
            cSupplier.PICDateSupplier = Date.Now
            cSupplier.dtDetailsupplier = ViewState("Header")
            cSupplier.dtAccount = ViewState("Supplier_Edit.dtAccount")
            cSupplier.dtContact = ViewState("Supplier_Edit.dtContact")
            cSupplier.FkCOASupplier = hfCOASupplier.Value
            'cSupplier.dtDelivery = ViewState("Supplier_Edit.dtDelivery")

            If cSupplier.EditSupplier(strErrorMessage) Then
                Dim cAuditTrail As New clsPurchasing
                cAuditTrail.TypeSupplier = "Edit"
                cAuditTrail.PICBySupplier = Session("UserPK")
                cAuditTrail.PICDateSupplier = Date.Now
                cAuditTrail.PageSupplier = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                cAuditTrail.DescriptionSupplier = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtSupplierCode.Text
                If Not cAuditTrail.CreateAccessTrailSupplier(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("Supplier_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            '    Else
            'Throw New Exception("Supplier Code Already Exist. Please Insert Different Supplier Code.")
            '    End If
            'Else
            'Throw New Exception(strErrorMessage)
            'End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvSupAcc_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs)
        Try
            If e.CommandName.Equals("AddNew") Then
                Dim txtAccountNo As TextBox = gvSupAcc.FooterRow.FindControl("txtAccountNo")

                If String.IsNullOrEmpty(txtAccountNo.Text) Then
                    Throw New Exception("Invalid Data. Please Fill In All Columns.")
                End If

                Dim dtAccount As New DataTable
                dtAccount = ViewState("Supplier_Edit.dtAccount")


                If Not String.IsNullOrEmpty(dtAccount.Rows(0).Item(0).ToString) Then
                    dtAccount.Rows.Add()
                Else
                    gvSupAcc.Rows(0).Cells(6).Visible = True
                    gvSupAcc.Rows(0).Cells(7).Visible = True
                End If
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("BankName") = txtbank.Text
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Fk_MsBank") = hfBank.Value
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("AccountNo") = txtAccountNo.Text
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("AccountName") = txtAccountName.Text
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Branch") = txtBranch.Text
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("CurrencyName") = txtcurrency.Text
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Fk_MsCurrency") = hfCurrency.Value

                ViewState("Supplier_Edit.dtAccount") = dtAccount

                gvSupAcc.DataSource = dtAccount
                gvSupAcc.DataBind()
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvSupAcc_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs)
        Try
            Dim dtAccount As New DataTable
            dtAccount = ViewState("Supplier_Edit.dtAccount")

            dtAccount.Rows.RemoveAt(e.RowIndex)

            If dtAccount.Rows.Count = 0 Then
                dtAccount.Rows.Add()

                ViewState("Supplier_Edit.dtAccount") = dtAccount

                gvSupAcc.DataSource = dtAccount
                gvSupAcc.DataBind()

                gvSupAcc.Rows(0).Cells(6).Visible = False
                gvSupAcc.Rows(0).Cells(7).Visible = False
            Else
                ViewState("Supplier_Edit.dtAccount") = dtAccount
                gvSupAcc.DataSource = dtAccount
                gvSupAcc.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvSupAcc_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs)
        Try
            gvSupAcc.EditIndex = e.NewEditIndex
            Dim dtAccount As New DataTable
            dtAccount = ViewState("Supplier_Edit.dtAccount")
            gvSupAcc.DataSource = dtAccount
            gvSupAcc.DataBind()
            Dim RefNo1 As Label = gvSupAcc.Rows(gvSupAcc.EditIndex).FindControl("lblBank")
            Dim RefNo2 As Label = gvSupAcc.Rows(gvSupAcc.EditIndex).FindControl("lblFkBank")
            Dim RefNo3 As Label = gvSupAcc.Rows(gvSupAcc.EditIndex).FindControl("lblAccountNo")
            Dim RefNo4 As Label = gvSupAcc.Rows(gvSupAcc.EditIndex).FindControl("lblAccountName")
            Dim RefNo5 As Label = gvSupAcc.Rows(gvSupAcc.EditIndex).FindControl("lblBranch")
            Dim RefNo6 As Label = gvSupAcc.Rows(gvSupAcc.EditIndex).FindControl("lblCurrency")
            Dim RefNo7 As Label = gvSupAcc.Rows(gvSupAcc.EditIndex).FindControl("lblFkCurrency")
            If dtAccount.Rows.Count >= 1 Then
                If (dtAccount.Rows(e.NewEditIndex).Item(1).ToString() <> "") Then
                    For i As Integer = 0 To dtAccount.Rows.Count - 1
                        If (dtAccount.Rows(i).Item("Fk_MsBank") = RefNo2.Text) And (dtAccount.Rows(i).Item("BankName") = RefNo1.Text) And (dtAccount.Rows(i).Item("AccountNo") = RefNo3.Text) And (dtAccount.Rows(i).Item("AccountName") = RefNo4.Text) And (dtAccount.Rows(i).Item("Branch") = RefNo5.Text) And (dtAccount.Rows(i).Item("CurrencyName") = RefNo6.Text) And (dtAccount.Rows(i).Item("Fk_MsCurrency") = RefNo7.Text) Then
                            txtbank.Text = dtAccount.Rows(i).Item("BankName")
                            hfBank.Value = dtAccount.Rows(i).Item("Fk_MsBank")
                            txtAccountNo.Text = dtAccount.Rows(i).Item("AccountNo")
                            txtAccountName.Text = dtAccount.Rows(i).Item("AccountName")
                            txtBranch.Text = dtAccount.Rows(i).Item("Branch")
                            txtcurrency.Text = dtAccount.Rows(i).Item("CurrencyName")
                            hfCurrency.Value = dtAccount.Rows(i).Item("Fk_MsCurrency")
                            dtAccount.Rows.Remove(dtAccount.Rows(i))
                            Exit For
                        End If
                    Next
                End If
            End If

            gvSupAcc.EditIndex = -1
            If dtAccount.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtAccount.NewRow()

                dr("BankName") = ""
                dr("AccountNo") = ""
                dr("AccountName") = ""
                dr("Branch") = ""
                dr("CurrencyName") = ""

                dtAccount.Rows.Add(dr)

                ViewState("Supplier_Edit.dtAccount") = dtAccount

                gvSupAcc.DataSource = dtAccount
                gvSupAcc.DataBind()
                gvSupAcc.Rows(0).Cells(6).Visible = False
                gvSupAcc.Rows(0).Cells(7).Visible = False
            Else
                ViewState("Supplier_Edit.dtAccount") = dtAccount
                gvSupAcc.DataSource = dtAccount
                gvSupAcc.DataBind()
            End If

        Catch ex As Exception
            gvSupAcc.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try

    End Sub
    Protected Sub gvSupAcc_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs)
        Try
            gvSupAcc.EditIndex = -1
            Dim dtAccount As New DataTable
            dtAccount = ViewState("Supplier_Edit.dtAccount")
            gvSupAcc.DataSource = dtAccount
            gvSupAcc.DataBind()

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvSupAcc_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvSupAcc.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then
                Dim strScript As String = ""
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvSuppCon_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs)
        Try
            gvSuppCon.EditIndex = -1
            Dim dtContact As New DataTable
            dtContact = ViewState("Supplier_Edit.dtContact")
            gvSuppCon.DataSource = dtContact
            gvSuppCon.DataBind()

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvSuppCon_RowEditing(ByVal sender As Object, ByVal e As GridViewEditEventArgs)
        Try
            gvSuppCon.EditIndex = e.NewEditIndex
            Dim dtContact As New DataTable
            dtContact = ViewState("Supplier_Edit.dtContact")
            gvSuppCon.DataSource = dtContact
            gvSuppCon.DataBind()
            Dim RefNo1 As Label = gvSuppCon.Rows(gvSuppCon.EditIndex).FindControl("lblContactName")
            Dim RefNo2 As Label = gvSuppCon.Rows(gvSuppCon.EditIndex).FindControl("lblPhone")
            Dim RefNo3 As Label = gvSuppCon.Rows(gvSuppCon.EditIndex).FindControl("lblFax")
            Dim RefNo4 As Label = gvSuppCon.Rows(gvSuppCon.EditIndex).FindControl("lblMobile")
            Dim RefNo5 As Label = gvSuppCon.Rows(gvSuppCon.EditIndex).FindControl("lblEmail")
            Dim RefNo6 As Label = gvSuppCon.Rows(gvSuppCon.EditIndex).FindControl("lblPosition")
            If dtContact.Rows.Count >= 1 Then
                For i As Integer = 0 To dtContact.Rows.Count - 1
                    If (dtContact.Rows(i).Item("ContactName") = RefNo1.Text) And (dtContact.Rows(i).Item("Phone") = RefNo2.Text) And (dtContact.Rows(i).Item("Fax") = RefNo3.Text) And (dtContact.Rows(i).Item("Mobile") = RefNo4.Text) And (dtContact.Rows(i).Item("Email") = RefNo5.Text) And (dtContact.Rows(i).Item("Position") = RefNo6.Text) Then
                        TxtContactName.Text = dtContact.Rows(i).Item("ContactName")
                        txtPhone1.Text = dtContact.Rows(i).Item("Phone")
                        txtFax1.Text = dtContact.Rows(i).Item("Fax")
                        txtMobile.Text = dtContact.Rows(i).Item("Mobile")
                        txtEmail1.Text = dtContact.Rows(i).Item("Email")
                        txtposition.Text = dtContact.Rows(i).Item("Position")
                        dtContact.Rows.Remove(dtContact.Rows(i))
                        Exit For
                    End If
                Next
            End If
            gvSuppCon.EditIndex = -1
            If dtContact.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtContact.NewRow()
                dr("ContactName") = ""
                dr("Phone") = ""
                dr("Fax") = ""
                dr("Mobile") = ""
                dr("Email") = ""
                dr("Position") = ""
                dtContact.Rows.Add(dr)

                ViewState("Supplier_Edit.dtContact") = dtContact

                gvSuppCon.DataSource = dtContact
                gvSuppCon.DataBind()
                gvSuppCon.Rows(0).Cells(7).Visible = False
                gvSuppCon.Rows(0).Cells(8).Visible = False
            Else
                ViewState("Supplier_Edit.dtContact") = dtContact
                gvSuppCon.DataSource = dtContact
                gvSuppCon.DataBind()
            End If

        Catch ex As Exception
            gvSuppCon.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub
    Protected Sub gvSuppCon_RowDeleting(ByVal sender As Object, ByVal e As GridViewDeleteEventArgs)
        Try
            Dim dtContact As New DataTable
            dtContact = ViewState("Supplier_Edit.dtContact")

            dtContact.Rows.RemoveAt(e.RowIndex)

            If dtContact.Rows.Count = 0 Then
                dtContact.Rows.Add()

                ViewState("Supplier_Edit.dtContact") = dtContact

                gvSuppCon.DataSource = dtContact
                gvSuppCon.DataBind()

                gvSuppCon.Rows(0).Cells(7).Visible = False
                gvSuppCon.Rows(0).Cells(8).Visible = False
            Else
                ViewState("Supplier_Edit.dtContact") = dtContact

                gvSuppCon.DataSource = dtContact
                gvSuppCon.DataBind()
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvSuppCon_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvSuppCon.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then
                Dim strScript As String = ""
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvSuppCon_RowCommand(ByVal sender As Object, ByVal e As GridViewCommandEventArgs)
        Try
            If e.CommandName.Equals("AddNew") Then
                Dim txtContactName As TextBox = gvSuppCon.FooterRow.FindControl("txtContactName")
                'Dim txtPhone As TextBox = gvSuppCon.FooterRow.FindControl("txtPhone1")
                'Dim txtFax As TextBox = gvSuppCon.FooterRow.FindControl("txtFax1")
                'Dim txtMobile As TextBox = gvSuppCon.FooterRow.FindControl("txtMobile")
                'Dim txtEmail As TextBox = gvSuppCon.FooterRow.FindControl("txtEmail1")
                'Dim txtposition As TextBox = gvSuppCon.FooterRow.FindControl("txtPosition")

                If String.IsNullOrEmpty(txtphone.Text) Or String.IsNullOrEmpty(txtphone.Text) Then
                    Throw New Exception("Invalid Data. Phone Must Be Filled In.")
                End If

                Dim dtContact As New DataTable
                dtContact = ViewState("Supplier_Edit.dtContact")


                If Not String.IsNullOrEmpty(dtContact.Rows(0).Item(0).ToString) Then
                    dtContact.Rows.Add()
                Else
                    gvSuppCon.Rows(0).Cells(7).Visible = True
                    gvSuppCon.Rows(0).Cells(8).Visible = True
                End If
                dtContact.Rows(dtContact.Rows.Count - 1).Item("ContactName") = txtContactName.Text
                dtContact.Rows(dtContact.Rows.Count - 1).Item("Phone") = txtPhone1.Text
                dtContact.Rows(dtContact.Rows.Count - 1).Item("Fax") = txtFax1.Text
                dtContact.Rows(dtContact.Rows.Count - 1).Item("Mobile") = txtMobile.Text
                dtContact.Rows(dtContact.Rows.Count - 1).Item("Email") = txtEmail1.Text
                dtContact.Rows(dtContact.Rows.Count - 1).Item("Position") = txtposition.Text
                ViewState("Supplier_Edit.dtContact") = dtContact

                gvSuppCon.DataSource = dtContact
                gvSuppCon.DataBind()
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnAddDetail_Click(sender As Object, e As EventArgs) Handles btnAddDetail.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtSupplierCode.Text) Then
                strErrorMessage += "Branch Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtAccountNo.Text) Then
                strErrorMessage += "Account No Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtAccountName.Text) Then
                strErrorMessage += "Account Name Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtAccount As New DataTable
            dtAccount = ViewState("Supplier_Edit.dtAccount")

            For i As Integer = 0 To dtAccount.Rows.Count - 1
                If dtAccount.Rows(i).Item("BankName").ToString = txtbank.Text Then
                    If dtAccount.Rows(i).Item("AccountNo").ToString = txtAccountNo.Text Then
                        If dtAccount.Rows(i).Item("AccountName").ToString = txtAccountName.Text Then
                            If dtAccount.Rows(i).Item("Branch").ToString = txtBranch.Text Then
                                If dtAccount.Rows(i).Item("CurrencyName").ToString = txtcurrency.Text Then
                                    'If dtAccount.Rows(i).Item("Fk_MsBank").ToString = hfBank.Value Then
                                    'If dtAccount.Rows(i).Item("Fk_MsCurrency").ToString = hfCurrency.Value Then
                                End If
                            End If
                        End If
                    End If
                End If
                'End If
                ''Throw New Exception(strErrorMessage)
                ' End If
            Next

            For i As Integer = 0 To dtAccount.Rows.Count - 1
                If txtAccountNo.Text = dtAccount.Rows(i).Item("AccountNo").ToString Then
                    Throw New Exception("Account No Already Exist.")
                End If
                'If txtnoacc.Text = dtHeader.Rows(i).Item("AccountNo").ToString Then
                '    Throw New Exception("Account No Already Exist.")
                'End If
            Next

            Dim dr As DataRow
            dr = dtAccount.NewRow()
            dr("BankName") = txtbank.Text
            dr("AccountNo") = txtAccountNo.Text
            dr("AccountName") = txtAccountName.Text
            dr("Branch") = txtBranch.Text
            dr("CurrencyName") = txtcurrency.Text
            dr("Fk_MsBank") = hfBank.Value
            dr("Fk_MsCurrency") = hfCurrency.Value
            dtAccount.Rows.Add(dr)

            txtbank.Text = ""
            txtAccountNo.Text = ""
            txtAccountName.Text = ""
            txtBranch.Text = ""
            txtcurrency.Text = ""


            If String.IsNullOrEmpty(dtAccount.Rows(0).Item(0).ToString) Then
                dtAccount.Rows.RemoveAt(0)
            End If
            ViewState("Supplier_Edit.dtAccount") = dtAccount
            gvSupAcc.DataSource = dtAccount
            gvSupAcc.DataBind()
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

    'Protected Sub rdbPaymentTerm_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rdbPaymentTerm.SelectedIndexChanged
    '    If rdbPaymentTerm.SelectedValue = "2" Then
    '        txtdays.Enabled = False
    '    Else
    '        txtdays.Enabled = True
    '    End If
    'End Sub

    Protected Sub btnAddContSup_Click(sender As Object, e As EventArgs) Handles btnAddContSup.Click
        Try
            strErrorMessage = ""
            'If String.IsNullOrEmpty(txtposition.Text) Then
            '    strErrorMessage += "Position Must Be Filled In.<br />"
            'End If
            If String.IsNullOrEmpty(TxtContactName.Text) Then
                strErrorMessage += "Contact Name Must Be Filled In.<br />"
            End If
            'If String.IsNullOrEmpty(txtEmail1.Text) Then
            '    strErrorMessage += "Email Must Be Filled In.<br />"
            'ElseIf Not EmailAddressCheck(txtEmail1.Text) Then
            '    strErrorMessage += " Email Not Valid.<br />"
            'End If


            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtContact As New DataTable
            dtContact = ViewState("Supplier_Edit.dtContact")

            For i As Integer = 0 To dtContact.Rows.Count - 1
                If dtContact.Rows(i).Item("ContactName").ToString = TxtContactName.Text Then
                    If dtContact.Rows(i).Item("Phone").ToString = txtPhone1.Text Then
                        If dtContact.Rows(i).Item("Fax").ToString = txtFax1.Text Then
                            If dtContact.Rows(i).Item("Mobile").ToString = txtMobile.Text Then
                                If dtContact.Rows(i).Item("Email").ToString = txtEmail1.Text Then
                                    If dtContact.Rows(i).Item("Position").ToString = txtposition.Text Then
                                    End If
                                    Throw New Exception(strErrorMessage)
                                End If
                            End If
                        End If
                    End If
                End If

            Next

            Dim dr As DataRow
            dr = dtContact.NewRow()
            dr("ContactName") = TxtContactName.Text
            dr("Phone") = txtPhone1.Text
            dr("Fax") = txtFax1.Text
            dr("Mobile") = txtMobile.Text
            dr("Email") = txtEmail1.Text
            dr("Position") = txtposition.Text

            dtContact.Rows.Add(dr)

            TxtContactName.Text = ""
            txtPhone1.Text = ""
            txtFax1.Text = ""
            txtMobile.Text = ""
            txtEmail1.Text = ""
            txtposition.Text = ""

            If String.IsNullOrEmpty(dtContact.Rows(0).Item(0).ToString) Then
                dtContact.Rows.RemoveAt(0)
            End If
            ViewState("Supplier_Edit.dtContact") = dtContact
            gvSuppCon.DataSource = dtContact
            gvSuppCon.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub ddlPaymentTerm_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlPaymentTerm.SelectedIndexChanged
        If ddlPaymentTerm.SelectedValue = 2 Or ddlPaymentTerm.SelectedValue = 3 Or ddlPaymentTerm.SelectedValue = 4 Then
            trDay.Visible = True
        Else
            trDay.Visible = False
        End If
    End Sub
End Class