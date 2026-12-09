'Imports ClsGKDI
Imports System.Data
Imports System.IO

Partial Public Class Customer_Edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isEdit_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    End If
                Next
                If Not Page.IsPostBack Then

                    btnBrowseCustCat.Attributes.Add("onclick", "javascript:return OpenPopupCustomerCategory('" & hfCustCat.ClientID & "','" & txtCustCat.ClientID & "')")
                    txtCustCat.Attributes.Add("readonly", "readonly")

                    'btnBrowseCoaCust.Attributes.Add("onclick", "javascript:return OpenPopupCOAPlant('" & hfCoaCust.ClientID & "','" & txtCoaCust.ClientID & "')")
                    'txtCoaCust.Attributes.Add("readonly", "readonly")

                    If String.IsNullOrEmpty(Session("CustomerEdit.Pk").ToString) Then
                        Response.Redirect("Customer_View.aspx")
                    End If
                    Dim PkId As String = Session("CustomerEdit.Pk")

                    Dim cCustomer As New ClsMaxfoss.clsSales

                    cCustomer.PKMsCustomer = PkId
                    Dim NONPWP As String = txtNoNPWP.Text & lblNPWP.Text & txtNoNPWP1.Text & lblNPWP1.Text & txtNoNPWP2.Text & lblNPWP2.Text & txtNoNPWP3.Text & lblNPWP3.Text & txtNoNPWP4.Text & lblNPWP4.Text & txtNoNPWP5.Text
                    If cCustomer.RetrieveCustomer(dsData, strErrorMessage) Then
                        txtCustomerCode.Text = cCustomer.CustCode
                        txtCustomerName.Text = cCustomer.CustName
                        txtNoNPWP.Text = cCustomer.CustNPWPNo.ToString.Substring(0, 2)
                        txtNoNPWP1.Text = cCustomer.CustNPWPNo.ToString.Substring(3, 3)
                        txtNoNPWP2.Text = cCustomer.CustNPWPNo.ToString.Substring(7, 3)
                        txtNoNPWP3.Text = cCustomer.CustNPWPNo.ToString.Substring(11, 1)
                        txtNoNPWP4.Text = cCustomer.CustNPWPNo.ToString.Substring(13, 3)
                        txtNoNPWP5.Text = cCustomer.CustNPWPNo.ToString.Substring(17, 3)
                        TxtNameNPWP.Text = cCustomer.CustNPWPName
                        TxtAddressNPWP.Text = cCustomer.CustNPWPAddress
                        txtNikCust.Text = cCustomer.NikCust
                        RdbCustType.SelectedValue = cCustomer.CustType
                        txtCustCat.Text = cCustomer.CategoryCust
                        'txtCoaCust.Text = cCustomer.CoaCust
                        'If cCustomer.TypeCust Then
                        '    RdbCustType.SelectedValue = "1"
                        'Else
                        '    RdbCustType.SelectedValue = "0"
                        'End If
                        hfCustCat.Value = cCustomer.FkCategory
                        'hfCoaCust.Value = cCustomer.FkCoaCust
                        If cCustomer.PPN Then
                            rdbPPN.SelectedValue = "1"
                        Else
                            rdbPPN.SelectedValue = "0"
                        End If
                        TxtScore.Text = cCustomer.CustScore
                        TxtWebSite.Text = cCustomer.CustWebSite
                        TxtEmail.Text = cCustomer.CustEmail
                        ddlPaymentTerm.SelectedValue = cCustomer.CustPaymentTerm
                        txtterm.Text = cCustomer.TermDays
                        TxtReceivableLimit.Text = FormatNumber(cCustomer.CustReceivableLimit, 2)
                        If cCustomer.BlackList Then
                            rdbblacklist.SelectedValue = "1"
                        Else
                            rdbblacklist.SelectedValue = "0"
                        End If
                        txtreason.Text = cCustomer.Reason
                        txtDescription.Text = cCustomer.DescriptionCust.Replace("[newline]", Environment.NewLine)

                        Dim dsDetil As New DataSet
                        If cCustomer.RetrieveDetilCustomer(dsDetil, strErrorMessage) Then
                            ViewState("Customer_Edit.dtContact") = ""
                            Dim dtContact As DataTable = dsDetil.Tables(1)
                            gvcontact.DataSource = dtContact
                            gvcontact.DataBind()
                            ViewState("Customer_Edit.dtContact") = dtContact

                            ViewState("Customer_Edit.dtAddress") = ""
                            Dim dtAddress As DataTable = dsDetil.Tables(2)
                            gvDelivery.DataSource = dtAddress
                            gvDelivery.DataBind()
                            ViewState("Customer_Edit.dtAddress") = dtAddress

                            ViewState("Customer_Edit.dtOffice") = ""
                            Dim dtOffice As DataTable = dsDetil.Tables(3)
                            gvOffice.DataSource = dtOffice
                            gvOffice.DataBind()
                            ViewState("Customer_Edit.dtOffice") = dtOffice
                        End If
                    Else
                        Throw New Exception(strErrorMessage)
                    End If

                    Dim cAuditTrail As New ClsMaxfoss.clsSales
                    cAuditTrail.PICByCust = Session("UserPK")
                    cAuditTrail.PICDateCust = Date.Now
                    cAuditTrail.TypeCust = "Edit File"
                    cAuditTrail.PageCust = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                    cAuditTrail.DescriptionCust = "Edit Page " & Path.GetFileName(Request.PhysicalPath)
                    If Not cAuditTrail.CreateAccessTrailCustomer(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If
                End If
            Else
                Response.Redirect("default.aspx")
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("Customer_View.aspx")
    End Sub
    Function IsValidEmailFormat(ByVal s As String) As Boolean
        Return Regex.IsMatch(s, "^([0-9a-zA-Z]([-\.\w]*[0-9a-zA-Z])*@([0-9a-zA-Z][-\w]*[0-9a-zA-Z]\.)+[a-zA-Z]{2,9})$")
    End Function
    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtCustCat.Text) Then
                strErrorMessage += "Customer Category Must Be Selected In.<br />"
            End If
            'If String.IsNullOrEmpty(txtCoaCust.Text) Then
            '    strErrorMessage += "COA Must Be Selected In.<br />"
            'End If
            If String.IsNullOrEmpty(txtCustomerCode.Text) Then
                strErrorMessage += "Customer Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCustomerName.Text) Then
                strErrorMessage += "Customer Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtNoNPWP.Text) Then
                strErrorMessage += "Tax ID Number Must Be Filled In.<br />"

            End If
            If String.IsNullOrEmpty(TxtNameNPWP.Text) Then
                strErrorMessage += "Tax ID Name Must Be Filled In.<br />"

            End If
            If String.IsNullOrEmpty(TxtAddressNPWP.Text) Then
                strErrorMessage += "Tax ID Address Must Be Filled In.<br />"

            End If
            If String.IsNullOrEmpty(TxtScore.Text) Then
                strErrorMessage += "Score Must Be Filled In.<br />"

            End If
            If String.IsNullOrEmpty(txtterm.Text) Then
                strErrorMessage += "Term Days Must Be Filled In.<br />"

            End If
            'If String.IsNullOrEmpty(TxtEmail.Text) Then
            '    strErrorMessage += "Customer Email Must Be Filled In.<br />"
            'ElseIf Not IsValidEmailFormat(TxtEmail.Text) Then
            '    strErrorMessage += "Customer Email Not Valid.<br />"
            'End If

            If String.IsNullOrEmpty(TxtReceivableLimit.Text) Then
                TxtReceivableLimit.Text = "0"

            End If


            'Account'
            Dim dtHeader As New DataTable

            dtHeader = ViewState("Customer_Edit.dtContact")
            gvcontact.DataSource = dtHeader

            If dtHeader.Rows.Count > 0 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    Dim Account As String = String.Empty
                    'Dim Contact As String = String.Empty


                    If Not DBNull.Value.Equals(dtHeader.Rows(i).Item("ContactName").ToString) Then
                        Account = dtHeader.Rows(i).Item("ContactName").ToString
                    End If
                    'If Not DBNull.Value.Equals(dtHeader.Rows(i).Item("Email").ToString) Then
                    '    Account = dtHeader.Rows(i).Item("Email").ToString
                    'End If
                    'If Not DBNull.Value.Equals(dtHeader.Rows(i).Item("Mobile").ToString) Then
                    '    Account = dtHeader.Rows(i).Item("Mobile").ToString
                    'End If
                    If String.IsNullOrEmpty(Account) Then
                        strErrorMessage += "List Of Transaction Must Be Filled In. <br/>"
                    End If

                Next
            Else
                strErrorMessage += "Detail Contact Must Be Filled In. <br/>"
            End If

            'Delivery Address'
            Dim dtHeader1 As New DataTable

            dtHeader1 = ViewState("Customer_Edit.dtAddress")
            gvDelivery.DataSource = dtHeader1

            If dtHeader1.Rows.Count > 0 Then
                For i As Integer = 0 To dtHeader1.Rows.Count - 1
                    Dim Delivery As String = String.Empty

                    If Not DBNull.Value.Equals(dtHeader1.Rows(i).Item("Address").ToString) Then
                        Delivery = dtHeader1.Rows(i).Item("Address").ToString
                    End If

                    'If Not DBNull.Value.Equals(dtHeader1.Rows(i).Item("Phone").ToString) Then
                    '    Delivery = dtHeader1.Rows(i).Item("Phone").ToString
                    'End If
                    If String.IsNullOrEmpty(Delivery) Then
                        strErrorMessage += "List Of Transaction Must Be Filled In. <br/>"
                    End If

                Next
            Else
                strErrorMessage += "Detail Delivery Address Must Be Filled In. <br/>"
            End If

            'Office Address'

            Dim dtHeader2 As New DataTable

            dtHeader2 = ViewState("Customer_Edit.dtOffice")
            gvOffice.DataSource = dtHeader2

            If dtHeader2.Rows.Count > 0 Then
                For i As Integer = 0 To dtHeader2.Rows.Count - 1
                    Dim Office As String = String.Empty

                    If Not DBNull.Value.Equals(dtHeader2.Rows(i).Item("Address").ToString) Then
                        Office = dtHeader2.Rows(i).Item("Address").ToString
                    End If

                    'If Not DBNull.Value.Equals(dtHeader2.Rows(i).Item("Phone").ToString) Then
                    '    Office = dtHeader2.Rows(i).Item("Phone").ToString
                    'End If
                    If String.IsNullOrEmpty(Office) Then
                        strErrorMessage += "List Of Transaction Must Be Filled In. <br/>"
                    End If

                Next
            Else
                strErrorMessage += "Detail Office Address Must Be Filled In. <br/>"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cCustomer As New ClsMaxfoss.clsSales
            cCustomer.PKMsCustomer = Session("CustomerEdit.Pk")
            'cCustomer.CustCode = txtCustomerCode.Text
            cCustomer.CustName = txtCustomerName.Text
            cCustomer.DescriptionCust = txtDescription.Text.Replace(Environment.NewLine, "[newline]")
            cCustomer.CustNPWPNo = txtNoNPWP.Text & lblNPWP.Text & txtNoNPWP1.Text & lblNPWP1.Text & txtNoNPWP2.Text & lblNPWP2.Text & txtNoNPWP3.Text & lblNPWP3.Text & txtNoNPWP4.Text & lblNPWP4.Text & txtNoNPWP5.Text
            cCustomer.CustNPWPName = TxtNameNPWP.Text
            cCustomer.CustNPWPAddress = TxtAddressNPWP.Text
            cCustomer.NikCust = txtNikCust.Text
            cCustomer.CustType = RdbCustType.SelectedValue
            cCustomer.FkCategory = hfCustCat.Value
            cCustomer.CustScore = TxtScore.Text
            cCustomer.CustWebSite = TxtWebSite.Text
            cCustomer.CustEmail = TxtEmail.Text
            cCustomer.CustPaymentTerm = ddlPaymentTerm.SelectedValue
            cCustomer.TermDays = txtterm.Text
            'cCustomer.FkCoaCust = hfCoaCust.Value
            ' cCustomer.dtDetailCust = ViewState("Header")
            cCustomer.dtContact = ViewState("Customer_Edit.dtContact")
            cCustomer.dtAddress = ViewState("Customer_Edit.dtAddress")
            cCustomer.dtOffice = ViewState("Customer_Edit.dtOffice")
            cCustomer.CustReceivableLimit = TxtReceivableLimit.Text
            If rdbPPN.SelectedValue = "0" Then
                cCustomer.PPN = False
            Else
                cCustomer.PPN = True
            End If
            If rdbblacklist.SelectedValue = "0" Then
                cCustomer.BlackList = False
            Else
                cCustomer.BlackList = True
            End If
            cCustomer.Reason = txtreason.Text
            cCustomer.PICByCust = Session("UserPK")
            cCustomer.PICDateCust = Date.Now

            'If cCustomer.CheckCustomer(strErrorMessage) Then
            '    If cCustomer.ResultCust = cCustomer.PKMsCustomer Or cCustomer.ResultCust = 0 Then
            If cCustomer.EditCustomer(strErrorMessage) Then
                        Dim cAuditTrail As New ClsMaxfoss.clsSales
                        cAuditTrail.TypeCust = "Edit"
                        cAuditTrail.PICByCust = Session("UserPK")
                        cAuditTrail.PICDateCust = Date.Now
                        cAuditTrail.PageCust = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                        cAuditTrail.DescriptionCust = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Name " & txtCustomerName.Text
                        If Not cAuditTrail.CreateActionTrailCustomer(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("Customer_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
            '    Else
            '        Throw New Exception("Customer Name Already Exist. Please Insert Different Customer Name.")
            '    End If
            'Else
            '    Throw New Exception(strErrorMessage)
            'End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvcontact_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs)
        Try
            If e.CommandName.Equals("AddNew") Then
                Dim txtcontact As TextBox = gvcontact.FooterRow.FindControl("txtcontact")

                If String.IsNullOrEmpty(txtcontact.Text) Then
                    Throw New Exception("Invalid Data. Please Fill In All Columns.")
                End If

                Dim dtAccount As New DataTable
                dtAccount = ViewState("Customer_Edit.dtContact")


                If Not String.IsNullOrEmpty(dtAccount.Rows(0).Item(0).ToString) Then
                    dtAccount.Rows.Add()
                Else
                    'gvDelivery.Rows(0).Cells(1).Visible = True
                    'gvDelivery.Rows(0).Cells(2).Visible = True
                End If
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("ContactName") = txtcontact.Text
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Phone") = txtphone.Text
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Fax") = txtfax.Text
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Mobile") = txtmobile.Text
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Email") = txtemal.Text

                ViewState("Customer_Edit.dtContact") = dtAccount

                gvcontact.DataSource = dtAccount
                gvcontact.DataBind()
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvcontact_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs)
        Try
            Dim dtAccount As New DataTable
            dtAccount = ViewState("Customer_Edit.dtContact")

            dtAccount.Rows.RemoveAt(e.RowIndex)

            If dtAccount.Rows.Count = 0 Then
                dtAccount.Rows.Add()

                ViewState("Customer_Edit.dtContact") = dtAccount

                gvcontact.DataSource = dtAccount
                gvcontact.DataBind()

                'gvcontact.Rows(0).Cells(3).Visible = False
                'gvcontact.Rows(0).Cells(4).Visible = False
            Else
                ViewState("Customer_Edit.dtContact") = dtAccount
                gvcontact.DataSource = dtAccount
                gvcontact.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvcontact_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvcontact.RowEditing
        Try
            gvcontact.EditIndex = e.NewEditIndex
            Dim dtAccount As New DataTable
            dtAccount = ViewState("Customer_Edit.dtContact")
            gvcontact.DataSource = dtAccount
            gvcontact.DataBind()
            Dim RefNo1 As Label = gvcontact.Rows(gvcontact.EditIndex).FindControl("lblcontact")
            Dim RefNo2 As Label = gvcontact.Rows(gvcontact.EditIndex).FindControl("lblphone")
            Dim RefNo3 As Label = gvcontact.Rows(gvcontact.EditIndex).FindControl("lblfax")
            Dim RefNo4 As Label = gvcontact.Rows(gvcontact.EditIndex).FindControl("lblmobile")
            Dim RefNo5 As Label = gvcontact.Rows(gvcontact.EditIndex).FindControl("lblemail")
            'Dim RefNo3 As Label = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("lblbbank")
            If dtAccount.Rows.Count >= 1 Then
                For i As Integer = 0 To dtAccount.Rows.Count - 1
                    If (dtAccount.Rows(i).Item("ContactName") = RefNo1.Text) And (dtAccount.Rows(i).Item("Phone") = RefNo2.Text) And (dtAccount.Rows(i).Item("Fax") = RefNo3.Text) And (dtAccount.Rows(i).Item("Mobile") = RefNo4.Text) And (dtAccount.Rows(i).Item("Email") = RefNo5.Text) Then
                        txtcontact.Text = dtAccount.Rows(i).Item("ContactName")
                        txtphone.Text = dtAccount.Rows(i).Item("Phone")
                        txtfax.Text = dtAccount.Rows(i).Item("Fax")
                        txtmobile.Text = dtAccount.Rows(i).Item("Mobile")
                        txtemal.Text = dtAccount.Rows(i).Item("Email")
                        dtAccount.Rows.Remove(dtAccount.Rows(i))
                        Exit For
                    End If
                Next
            End If
            gvcontact.EditIndex = -1
            If dtAccount.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtAccount.NewRow()

                dr("ContactName") = ""
                dr("Phone") = ""
                dr("Fax") = ""
                dr("Mobile") = ""
                dr("Email") = ""
                'dr("Fk_MsBank") = ""
                dtAccount.Rows.Add(dr)

                ViewState("Customer_Edit.dtContact") = dtAccount

                gvcontact.DataSource = dtAccount
                gvcontact.DataBind()
                'gvcontact.Rows(0).Cells(3).Visible = False
                'gvcontact.Rows(0).Cells(4).Visible = False
            Else
                ViewState("Customer_Edit.dtContact") = dtAccount
                gvcontact.DataSource = dtAccount
                gvcontact.DataBind()
            End If

        Catch ex As Exception
            gvcontact.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub
    Protected Sub gvcontact_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs)
        Try
            gvcontact.EditIndex = -1
            Dim dtAccount As New DataTable
            dtAccount = ViewState("Customer_Edit.dtContact")
            gvcontact.DataSource = dtAccount
            gvcontact.DataBind()

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvcontact_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvcontact.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then
                Dim strScript As String = ""
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvDelivery_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs)
        Try
            If e.CommandName.Equals("AddNew") Then
                Dim txtaddressdelivery As TextBox = gvDelivery.FooterRow.FindControl("txtaddressdelivery")

                If String.IsNullOrEmpty(txtaddressdelivery.Text) Then
                    Throw New Exception("Invalid Data. Please Fill In All Columns.")
                End If

                Dim dtAccount As New DataTable
                dtAccount = ViewState("Customer_Edit.dtAddress")


                If Not String.IsNullOrEmpty(dtAccount.Rows(0).Item(0).ToString) Then
                    dtAccount.Rows.Add()
                Else
                    'gvDelivery.Rows(0).Cells(1).Visible = True
                    'gvDelivery.Rows(0).Cells(2).Visible = True
                End If
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Address") = txtaddressdelivery.Text
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("RT") = txtrtdelivery.Text
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("RW") = txtrwdelivery.Text
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Phone") = txtphonedelivery.Text
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Fax") = txtfaxdelivery.Text

                ViewState("Customer_Edit.dtAddress") = dtAccount

                gvDelivery.DataSource = dtAccount
                gvDelivery.DataBind()
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvDelivery_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs)
        Try
            Dim dtAccount As New DataTable
            dtAccount = ViewState("Customer_Edit.dtAddress")

            dtAccount.Rows.RemoveAt(e.RowIndex)

            If dtAccount.Rows.Count = 0 Then
                dtAccount.Rows.Add()

                ViewState("Customer_Edit.dtAddress") = dtAccount

                gvDelivery.DataSource = dtAccount
                gvDelivery.DataBind()

                'gvcontact.Rows(0).Cells(3).Visible = False
                'gvcontact.Rows(0).Cells(4).Visible = False
            Else
                ViewState("Customer_Edit.dtAddress") = dtAccount
                gvDelivery.DataSource = dtAccount
                gvDelivery.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvDelivery_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvDelivery.RowEditing
        Try
            gvDelivery.EditIndex = e.NewEditIndex
            Dim dtAccount As New DataTable
            dtAccount = ViewState("Customer_Edit.dtAddress")
            gvDelivery.DataSource = dtAccount
            gvDelivery.DataBind()
            Dim RefNo1 As Label = gvDelivery.Rows(gvDelivery.EditIndex).FindControl("lbladdress1")
            Dim RefNo2 As Label = gvDelivery.Rows(gvDelivery.EditIndex).FindControl("lblrt1")
            Dim RefNo3 As Label = gvDelivery.Rows(gvDelivery.EditIndex).FindControl("lblrw1")
            Dim RefNo4 As Label = gvDelivery.Rows(gvDelivery.EditIndex).FindControl("lblphone1")
            Dim RefNo5 As Label = gvDelivery.Rows(gvDelivery.EditIndex).FindControl("lblfax1")
            'Dim RefNo3 As Label = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("lblbbank")
            If dtAccount.Rows.Count >= 1 Then
                For i As Integer = 0 To dtAccount.Rows.Count - 1
                    If (dtAccount.Rows(i).Item("Address") = RefNo1.Text) And (dtAccount.Rows(i).Item("RT") = RefNo2.Text) And (dtAccount.Rows(i).Item("RW") = RefNo3.Text) And (dtAccount.Rows(i).Item("Phone") = RefNo4.Text) And (dtAccount.Rows(i).Item("Fax") = RefNo5.Text) Then
                        txtaddressdelivery.Text = dtAccount.Rows(i).Item("Address")
                        txtrtdelivery.Text = dtAccount.Rows(i).Item("RT")
                        txtrwdelivery.Text = dtAccount.Rows(i).Item("RW")
                        txtphonedelivery.Text = dtAccount.Rows(i).Item("Phone")
                        txtfaxdelivery.Text = dtAccount.Rows(i).Item("Fax")
                        dtAccount.Rows.Remove(dtAccount.Rows(i))
                        Exit For
                    End If
                Next
            End If
            gvDelivery.EditIndex = -1
            If dtAccount.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtAccount.NewRow()

                dr("Address") = ""
                dr("RT") = ""
                dr("RW") = ""
                dr("Phone") = ""
                dr("Fax") = ""
                dtAccount.Rows.Add(dr)

                ViewState("Customer_Edit.dtAddress") = dtAccount

                gvDelivery.DataSource = dtAccount
                gvDelivery.DataBind()
                'gvcontact.Rows(0).Cells(3).Visible = False
                'gvcontact.Rows(0).Cells(4).Visible = False
            Else
                ViewState("Customer_Edit.dtAddress") = dtAccount
                gvDelivery.DataSource = dtAccount
                gvDelivery.DataBind()
            End If

        Catch ex As Exception
            gvDelivery.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub
    Protected Sub gvDelivery_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs)
        Try
            gvDelivery.EditIndex = -1
            Dim dtAccount As New DataTable
            dtAccount = ViewState("Customer_Edit.dtAddress")
            gvDelivery.DataSource = dtAccount
            gvDelivery.DataBind()

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvDelivery_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvDelivery.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then
                Dim strScript As String = ""
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvOffice_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs)
        Try
            If e.CommandName.Equals("AddNew") Then
                Dim txtaddressoffice As TextBox = gvOffice.FooterRow.FindControl("txtaddressoffice")

                If String.IsNullOrEmpty(txtaddressoffice.Text) Then
                    Throw New Exception("Invalid Data. Please Fill In All Columns.")
                End If

                Dim dtAccount As New DataTable
                dtAccount = ViewState("Customer_Edit.dtOffice")


                If Not String.IsNullOrEmpty(dtAccount.Rows(0).Item(0).ToString) Then
                    dtAccount.Rows.Add()
                Else
                    'gvDelivery.Rows(0).Cells(1).Visible = True
                    'gvDelivery.Rows(0).Cells(2).Visible = True
                End If
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Address") = txtaddressoffice.Text
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("RT") = txtrt.Text
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("RW") = txtrw.Text
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Phone") = txtphoneoffice.Text
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Fax") = txtfaxoffice.Text

                ViewState("Customer_Edit.dtOffice") = dtAccount

                gvOffice.DataSource = dtAccount
                gvOffice.DataBind()
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvOffice_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs)
        Try
            Dim dtAccount As New DataTable
            dtAccount = ViewState("Customer_Edit.dtOffice")

            dtAccount.Rows.RemoveAt(e.RowIndex)

            If dtAccount.Rows.Count = 0 Then
                dtAccount.Rows.Add()

                ViewState("Customer_Edit.dtOffice") = dtAccount

                gvOffice.DataSource = dtAccount
                gvOffice.DataBind()

                'gvcontact.Rows(0).Cells(3).Visible = False
                'gvcontact.Rows(0).Cells(4).Visible = False
            Else
                ViewState("Customer_Edit.dtOffice") = dtAccount
                gvOffice.DataSource = dtAccount
                gvOffice.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvOffice_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvOffice.RowEditing
        Try
            gvDelivery.EditIndex = e.NewEditIndex
            Dim dtAccount As New DataTable
            dtAccount = ViewState("Customer_Edit.dtOffice")
            gvOffice.DataSource = dtAccount
            gvOffice.DataBind()
            Dim RefNo1 As Label = gvOffice.Rows(gvOffice.EditIndex).FindControl("lbladdress2")
            Dim RefNo2 As Label = gvOffice.Rows(gvOffice.EditIndex).FindControl("lblrt2")
            Dim RefNo3 As Label = gvOffice.Rows(gvOffice.EditIndex).FindControl("lblrw2")
            Dim RefNo4 As Label = gvOffice.Rows(gvOffice.EditIndex).FindControl("lblphone2")
            Dim RefNo5 As Label = gvOffice.Rows(gvOffice.EditIndex).FindControl("lblfax2")
            If dtAccount.Rows.Count >= 1 Then
                For i As Integer = 0 To dtAccount.Rows.Count - 1
                    If (dtAccount.Rows(i).Item("Address") = RefNo1.Text) And (dtAccount.Rows(i).Item("RT") = RefNo2.Text) And (dtAccount.Rows(i).Item("RW") = RefNo3.Text) And (dtAccount.Rows(i).Item("Phone") = RefNo4.Text) And (dtAccount.Rows(i).Item("Fax") = RefNo5.Text) Then
                        txtaddressoffice.Text = dtAccount.Rows(i).Item("Address")
                        txtrt.Text = dtAccount.Rows(i).Item("RT")
                        txtrw.Text = dtAccount.Rows(i).Item("RW")
                        txtphoneoffice.Text = dtAccount.Rows(i).Item("Phone")
                        txtfaxoffice.Text = dtAccount.Rows(i).Item("Fax")
                        dtAccount.Rows.Remove(dtAccount.Rows(i))
                        Exit For
                    End If
                Next
            End If
            gvOffice.EditIndex = -1
            If dtAccount.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtAccount.NewRow()

                dr("Address") = ""
                dr("RT") = ""
                dr("RW") = ""
                dr("Phone") = ""
                dr("Fax") = ""
                dtAccount.Rows.Add(dr)

                ViewState("Customer_Edit.dtOffice") = dtAccount

                gvOffice.DataSource = dtAccount
                gvOffice.DataBind()
                'gvcontact.Rows(0).Cells(3).Visible = False
                'gvcontact.Rows(0).Cells(4).Visible = False
            Else
                ViewState("Customer_Edit.dtOffice") = dtAccount
                gvOffice.DataSource = dtAccount
                gvOffice.DataBind()
            End If

        Catch ex As Exception
            gvOffice.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub
    Protected Sub gvOffice_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs)
        Try
            gvOffice.EditIndex = -1
            Dim dtAccount As New DataTable
            dtAccount = ViewState("Customer_Edit.dtOffice")
            gvOffice.DataSource = dtAccount
            gvOffice.DataBind()

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvOffice_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvOffice.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then
                Dim strScript As String = ""
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnAddDetail_Click(sender As Object, e As EventArgs) Handles btnAddDetail.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtcontact.Text) Then
                strErrorMessage += "Contact Name Must Be Filled In.<br />"
            End If
            'If String.IsNullOrEmpty(txtemal.Text) Then
            '    strErrorMessage += "Email Must Be Filled In.<br />"
            'ElseIf Not IsValidEmailFormat(txtemal.Text) Then
            '    strErrorMessage += "Customer Email Not Valid.<br />"
            'End If
            'If String.IsNullOrEmpty(txtmobile.Text) Then
            '    strErrorMessage += "Mobile Must Be Filled In.<br />"
            'End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtSource As DataTable
            dtSource = ViewState("Customer_Edit.dtContact")

            'For i As Integer = 0 To dtSource.Rows.Count - 1
            '    If dtSource.Rows(i).Item("ContactName").ToString = txtcontact.Text Then
            '        If dtSource.Rows(i).Item("Phone").ToString = txtphone.Text Then
            '            If dtSource.Rows(i).Item("Fax").ToString = txtfax.Text Then
            '                If dtSource.Rows(i).Item("Mobile").ToString = txtmobile.Text Then
            '                    If dtSource.Rows(i).Item("Email").ToString = txtemal.Text Then
            '                        Throw New Exception(strErrorMessage)
            '                    End If
            '                End If
            '            End If
            '        End If
            '    End If
            'Next

            Dim dr As DataRow
            dr = dtSource.NewRow()
            dr("ContactName") = txtcontact.Text
            dr("Phone") = txtphone.Text
            dr("Fax") = txtfax.Text
            dr("Mobile") = txtmobile.Text
            dr("Email") = txtemal.Text

            dtSource.Rows.Add(dr)

            txtcontact.Text = ""
            txtphone.Text = ""
            txtfax.Text = ""
            txtmobile.Text = ""
            txtemal.Text = ""

            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                dtSource.Rows.RemoveAt(0)
            End If

            ViewState("Customer_Edit.dtContact") = dtSource
            gvcontact.DataSource = dtSource
            gvcontact.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnAddress_Click(sender As Object, e As EventArgs) Handles btnAddress.Click
        Try
            strErrorMessage = ""
            'If String.IsNullOrEmpty(txtaddressdelivery.Text) Then
            '    strErrorMessage += "Address Delivery Must Be Filled In.<br />"
            'End If
            'If String.IsNullOrEmpty(txtrtdelivery.Text) Then
            '    strErrorMessage += "RT Delivery Must Be Filled In.<br />"
            'End If
            'If String.IsNullOrEmpty(txtrwdelivery.Text) Then
            '    strErrorMessage += "RW Delivery Must Be Filled In.<br />"
            'End If
            If String.IsNullOrEmpty(txtphonedelivery.Text) Then
                strErrorMessage += "Phone Delivery Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If
            Dim dtSource As DataTable = New DataTable()
            dtSource = ViewState("Customer_Edit.dtAddress")

            Dim dr As DataRow
            dr = dtSource.NewRow()
            dr("Address") = txtaddressdelivery.Text
            dr("RT") = txtrtdelivery.Text
            dr("RW") = txtrwdelivery.Text
            dr("Phone") = txtphonedelivery.Text
            dr("Fax") = txtfaxdelivery.Text

            dtSource.Rows.Add(dr)

            txtaddressdelivery.Text = ""
            txtrtdelivery.Text = ""
            txtrwdelivery.Text = ""
            txtphonedelivery.Text = ""
            txtfaxdelivery.Text = ""

            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                dtSource.Rows.RemoveAt(0)
            End If

            ViewState("Customer_Edit.dtAddress") = dtSource
            gvDelivery.DataSource = dtSource
            gvDelivery.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnOffice_Click(sender As Object, e As EventArgs) Handles btnOffice.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtaddressoffice.Text) Then
                strErrorMessage += "Address Office Must Be Filled In.<br />"
            End If
            'If String.IsNullOrEmpty(txtrt.Text) Then
            '    strErrorMessage += "RT Office Must Be Filled In.<br />"
            'End If
            'If String.IsNullOrEmpty(txtrw.Text) Then
            '    strErrorMessage += "RW Office Must Be Filled In.<br />"
            'End If
            'If String.IsNullOrEmpty(txtphoneoffice.Text) Then
            '    strErrorMessage += "Phone Office Must Be Filled In.<br />"
            'End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtSource As DataTable
            dtSource = ViewState("Customer_Edit.dtOffice")

            Dim dr As DataRow
            dr = dtSource.NewRow()
            dr("Address") = txtaddressoffice.Text
            dr("RT") = txtrt.Text
            dr("RW") = txtrw.Text
            dr("Phone") = txtphoneoffice.Text
            dr("Fax") = txtfaxdelivery.Text

            dtSource.Rows.Add(dr)

            txtaddressoffice.Text = ""
            txtrt.Text = ""
            txtrw.Text = ""
            txtphoneoffice.Text = ""
            txtfaxoffice.Text = ""

            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                dtSource.Rows.RemoveAt(0)
            End If

            ViewState("Customer_Edit.dtOffice") = dtSource
            gvOffice.DataSource = dtSource
            gvOffice.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub TxtReceivableLimit_TextChanged(sender As Object, e As EventArgs) Handles TxtReceivableLimit.TextChanged
        TxtReceivableLimit.Text = FormatNumber(TxtReceivableLimit.Text, 2)
    End Sub
    Protected Sub TxtScore_TextChanged(sender As Object, e As EventArgs) Handles TxtScore.TextChanged
        Try
            strErrorMessage = ""
            If Not IsNumeric(TxtScore.Text) Then
                strErrorMessage += "Score Must Be Numeric Only.<br />"
                TxtScore.Text = ""
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtterm_TextChanged(sender As Object, e As EventArgs) Handles txtterm.TextChanged
        Try
            strErrorMessage = ""
            If Not IsNumeric(txtterm.Text) Then
                strErrorMessage += "Term Days Must Be Numeric Only.<br />"
                txtterm.Text = ""
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub ddlPaymentTerm_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlPaymentTerm.SelectedIndexChanged

    End Sub

    'Protected Sub txtfax_TextChanged(sender As Object, e As EventArgs) Handles txtfax.TextChanged
    '    Try
    '        strErrorMessage = ""
    '        If Not IsNumeric(txtfax.Text) Then
    '            strErrorMessage += "Fax Contact Must Be Numeric Only.<br />"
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

    'Protected Sub txtphone_TextChanged(sender As Object, e As EventArgs) Handles txtphone.TextChanged
    '    Try
    '        strErrorMessage = ""
    '        If Not IsNumeric(txtphone.Text) Then
    '            strErrorMessage += "Phone Contact Must Be Numeric Only.<br />"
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

    'Protected Sub txtmobile_TextChanged(sender As Object, e As EventArgs) Handles txtmobile.TextChanged
    '    Try
    '        strErrorMessage = ""
    '        If Not IsNumeric(txtmobile.Text) Then
    '            strErrorMessage += "Mobile Contact Must Be Numeric Only.<br />"
    '            txtmobile.Text = ""
    '        End If
    '        If Not String.IsNullOrEmpty(strErrorMessage) Then
    '            Throw New Exception(strErrorMessage)
    '        End If
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub

    'Protected Sub TxtReceivableLimit_TextChanged(sender As Object, e As EventArgs) Handles TxtReceivableLimit.TextChanged
    '    Try
    '        strErrorMessage = ""
    '        If Not IsNumeric(TxtReceivableLimit.Text) Then
    '            strErrorMessage += "Receivable Limit Must Be Numeric Only.<br />"
    '            TxtReceivableLimit.Text = ""
    '        End If
    '        If Not String.IsNullOrEmpty(strErrorMessage) Then
    '            Throw New Exception(strErrorMessage)
    '        End If
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub

    'Protected Sub txtfaxoffice_TextChanged(sender As Object, e As EventArgs) Handles txtfaxoffice.TextChanged
    '    Try
    '        strErrorMessage = ""
    '        If Not IsNumeric(txtfaxoffice.Text) Then
    '            strErrorMessage += "Fax Office Must Be Numeric Only.<br />"
    '            txtfaxoffice.Text = ""
    '        End If
    '        If Not String.IsNullOrEmpty(strErrorMessage) Then
    '            Throw New Exception(strErrorMessage)
    '        End If
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub

    'Protected Sub txtphoneoffice_TextChanged(sender As Object, e As EventArgs) Handles txtphoneoffice.TextChanged
    '    Try
    '        strErrorMessage = ""
    '        If Not IsNumeric(txtphoneoffice.Text) Then
    '            strErrorMessage += "Phone Office Must Be Numeric Only.<br />"
    '            txtphoneoffice.Text = ""
    '        End If
    '        If Not String.IsNullOrEmpty(strErrorMessage) Then
    '            Throw New Exception(strErrorMessage)
    '        End If
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub

    'Protected Sub txtfaxdelivery_TextChanged(sender As Object, e As EventArgs) Handles txtfaxdelivery.TextChanged
    '    Try
    '        strErrorMessage = ""
    '        If Not IsNumeric(txtfaxdelivery.Text) Then
    '            strErrorMessage += "Fax Delivery Must Be Numeric Only.<br />"
    '            txtfaxdelivery.Text = ""
    '        End If
    '        If Not String.IsNullOrEmpty(strErrorMessage) Then
    '            Throw New Exception(strErrorMessage)
    '        End If
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub

    'Protected Sub txtphonedelivery_TextChanged(sender As Object, e As EventArgs) Handles txtphonedelivery.TextChanged
    '    Try
    '        strErrorMessage = ""
    '        If Not IsNumeric(txtphonedelivery.Text) Then
    '            strErrorMessage += "Phone Delivery Must Be Numeric Only.<br />"
    '            txtphonedelivery.Text = ""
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