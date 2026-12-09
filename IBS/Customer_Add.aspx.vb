Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Partial Public Class Customer_New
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

                            btnBrowseCustCat.Attributes.Add("onclick", "javascript:return OpenPopupCustomerCategory('" & hfCustCat.ClientID & "','" & txtCustCat.ClientID & "')")
                            txtCustCat.Attributes.Add("readonly", "readonly")

                            'btnBrowseCoaCust.Attributes.Add("onclick", "javascript:return OpenPopupCOAPlant('" & hfCOACust.ClientID & "','" & txtCoaCust.ClientID & "')")
                            'txtCoaCust.Attributes.Add("readonly", "readonly")

                            Dim cAuditTrail As New ClsMaxfoss.clsSales
                            cAuditTrail.PICByCust = Session("UserPK")
                            cAuditTrail.PICDateCust = Date.Now
                            cAuditTrail.PageCust = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                            cAuditTrail.DescriptionCust = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailCustomer(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            'Contact'
                            Dim dtSource As DataTable = New DataTable()

                            dtSource.Columns.Add("ContactName")
                            dtSource.Columns.Add("Phone")
                            dtSource.Columns.Add("Fax")
                            dtSource.Columns.Add("Mobile")
                            dtSource.Columns.Add("Email")

                            Dim dr As DataRow
                            dr = dtSource.NewRow()

                            dr("ContactName") = ""
                            dr("Phone") = ""
                            dr("Fax") = ""
                            dr("Mobile") = ""
                            dr("Email") = ""

                            dtSource.Rows.Add(dr)

                            ViewState("dtContact") = dtSource

                            gvcontact.DataSource = dtSource
                            gvcontact.DataBind()
                            'GridView1.Rows(0).Cells(3).Visible = False
                            'GridView1.Rows(0).Cells(4).Visible = False
                            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                                dtSource.Rows.RemoveAt(0)
                            End If

                            'Address'
                            Dim dtSource1 As DataTable = New DataTable()
                            dtSource1.Columns.Add("Address")
                            dtSource1.Columns.Add("RT")
                            dtSource1.Columns.Add("RW")
                            dtSource1.Columns.Add("Phone")
                            dtSource1.Columns.Add("Fax")

                            Dim dr1 As DataRow
                            dr1 = dtSource1.NewRow()
                            dr1("Address") = ""
                            dr1("RT") = ""
                            dr1("RW") = ""
                            dr1("Phone") = ""
                            dr1("Fax") = ""

                            dtSource1.Rows.Add(dr1)

                            ViewState("dtdeliveryAddress") = dtSource1

                            GridView1.DataSource = dtSource1
                            GridView1.DataBind()
                            'GridView2.Rows(0).Cells(6).Visible = False
                            'GridView2.Rows(0).Cells(7).Visible = False
                            If String.IsNullOrEmpty(dtSource1.Rows(0).Item(0).ToString) Then
                                dtSource1.Rows.RemoveAt(0)
                            End If

                            'Office'
                            Dim dtSource2 As DataTable = New DataTable()
                            dtSource2.Columns.Add("Address")
                            dtSource2.Columns.Add("RT")
                            dtSource2.Columns.Add("RW")
                            dtSource2.Columns.Add("Phone")
                            dtSource2.Columns.Add("Fax")

                            Dim dr2 As DataRow
                            dr2 = dtSource2.NewRow()
                            dr2("Address") = ""
                            dr2("RT") = ""
                            dr2("RW") = ""
                            dr2("Phone") = ""
                            dr2("Fax") = ""

                            dtSource2.Rows.Add(dr2)

                            ViewState("dtOffice") = dtSource2

                            GridView2.DataSource = dtSource2
                            GridView2.DataBind()
                            'GridView2.Rows(0).Cells(6).Visible = False
                            'GridView2.Rows(0).Cells(7).Visible = False
                            If String.IsNullOrEmpty(dtSource2.Rows(0).Item(0).ToString) Then
                                dtSource2.Rows.RemoveAt(0)
                            End If

                            TxtScore.Text = 0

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
        Response.Redirect("Customer_View.aspx")
    End Sub
    Function IsValidEmailFormat(ByVal s As String) As Boolean
        Return Regex.IsMatch(s, "^([0-9a-zA-Z]([-\.\w]*[0-9a-zA-Z])*@([0-9a-zA-Z][-\w]*[0-9a-zA-Z]\.)+[a-zA-Z]{2,9})$")
    End Function
    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            Dim cCounter As New ClsCounter
            strErrorMessage = ""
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
            If String.IsNullOrEmpty(TxtReceivableLimit.Text) Then
                strErrorMessage += "Receivable Limit Must Be Filled In.<br />"

            End If
            If String.IsNullOrEmpty(txtterm.Text) Then
                strErrorMessage += "Term Days Must Be Filled In.<br />"

            End If
            'If String.IsNullOrEmpty(TxtEmail.Text) Then
            '    strErrorMessage += "Email Must Be Filled In.<br />"
            'ElseIf Not IsValidEmailFormat(TxtEmail.Text) Then
            '    strErrorMessage += "Email Not Valid.<br />"
            'End If

            If String.IsNullOrEmpty(TxtReceivableLimit.Text) Then
                TxtReceivableLimit.Text = "0"

            End If

            Dim dtHeader As New DataTable

            dtHeader = ViewState("dtContact")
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

            Dim dtHeader1 As New DataTable

            dtHeader1 = ViewState("dtdeliveryAddress")
            GridView1.DataSource = dtHeader1

            If dtHeader1.Rows.Count > 0 Then
                For i As Integer = 0 To dtHeader1.Rows.Count - 1
                    Dim Delivery As String = String.Empty
                    'Dim Contact As String = String.Empty


                    'If Not DBNull.Value.Equals(dtHeader1.Rows(i).Item("Address").ToString) Then
                    '    Delivery = dtHeader1.Rows(i).Item("Address").ToString
                    'End If
                    'If Not DBNull.Value.Equals(dtHeader1.Rows(i).Item("RT").ToString) Then
                    '    Delivery = dtHeader1.Rows(i).Item("RT").ToString
                    'End If
                    'If Not DBNull.Value.Equals(dtHeader1.Rows(i).Item("RW").ToString) Then
                    '    Delivery = dtHeader1.Rows(i).Item("RW").ToString
                    'End If
                    If Not DBNull.Value.Equals(dtHeader1.Rows(i).Item("Phone").ToString) Then
                        Delivery = dtHeader1.Rows(i).Item("Phone").ToString
                    End If
                    If String.IsNullOrEmpty(Delivery) Then
                        strErrorMessage += "List Of Transaction Must Be Filled In. <br/>"
                    End If

                Next
            Else
                strErrorMessage += "Detail Delivery Address Must Be Filled In. <br/>"
            End If

            Dim dtHeader2 As New DataTable

            dtHeader2 = ViewState("dtOffice")
            GridView2.DataSource = dtHeader2

            If dtHeader2.Rows.Count > 0 Then
                For i As Integer = 0 To dtHeader2.Rows.Count - 1
                    Dim Office As String = String.Empty
                    'Dim Contact As String = String.Empty


                    If Not DBNull.Value.Equals(dtHeader2.Rows(i).Item("Address").ToString) Then
                        Office = dtHeader2.Rows(i).Item("Address").ToString
                    End If
                    'If Not DBNull.Value.Equals(dtHeader1.Rows(i).Item("RT").ToString) Then
                    '    Office = dtHeader1.Rows(i).Item("RT").ToString
                    'End If
                    'If Not DBNull.Value.Equals(dtHeader1.Rows(i).Item("RW").ToString) Then
                    '    Office = dtHeader1.Rows(i).Item("RW").ToString
                    'End If
                    If Not DBNull.Value.Equals(dtHeader1.Rows(i).Item("Phone").ToString) Then
                        Office = dtHeader1.Rows(i).Item("Phone").ToString
                    End If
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

            Dim strSalt As String = Guid.NewGuid.ToString()



            Dim strCode As String

            cCounter.ModuleCounter = "Customer"
            cCounter.FkPlant = "0"

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim cCustomer As New ClsMaxfoss.clsSales
            cCustomer.CustType = RdbCustType.SelectedValue
            cCustomer.FkCategory = hfCustCat.Value
            'cCustomer.FkCoaCust = hfCOACust.Value
            cCustomer.CustCode = strCode
            cCustomer.CustName = txtCustomerName.Text
            cCustomer.DescriptionCust = txtDescription.Text.Replace(Environment.NewLine, "[newline]")
            cCustomer.CustNPWPNo = txtNoNPWP.Text & lblNPWP.Text & txtNoNPWP1.Text & lblNPWP1.Text & txtNoNPWP2.Text & lblNPWP2.Text & txtNoNPWP3.Text & lblNPWP3.Text & txtNoNPWP4.Text & lblNPWP4.Text & txtNoNPWP5.Text
            cCustomer.CustNPWPName = TxtNameNPWP.Text
            cCustomer.CustNPWPAddress = TxtAddressNPWP.Text
            cCustomer.NikCust = txtNikCust.Text
            cCustomer.CustScore = TxtScore.Text
            cCustomer.CustWebSite = TxtWebSite.Text
            cCustomer.CustEmail = TxtEmail.Text
            cCustomer.CustPaymentTerm = ddlPaymentTerm.SelectedValue
            cCustomer.TermDays = txtterm.Text
            cCustomer.PrintType = DropDownList1.SelectedValue
            'cCustomer.dtDetailCust = ViewState("Header")
            cCustomer.dtContact = ViewState("dtContact")
            cCustomer.dtAddress = ViewState("dtdeliveryAddress")
            cCustomer.dtOffice = ViewState("dtOffice")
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
            If cCustomer.CheckCustomer(strErrorMessage) Then
                If cCustomer.ResultCust = 0 Then
                    If cCustomer.CreateCustomer(strErrorMessage) Then

                        Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                        Dim con2 As New SqlConnection(constr2)
                        Dim cmd2 As New SqlCommand
                        con2.Open()
                        cmd2.CommandType = CommandType.Text
                        cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Customer' and Fk_Plant = 0 "
                        cmd2.Connection = con2
                        cmd2.ExecuteNonQuery()

                        con2.Close()

                        Dim cAuditTrail As New ClsMaxfoss.clsSales
                        cAuditTrail.PICByCust = Session("UserPK")
                        cAuditTrail.PICDateCust = Date.Now
                        cAuditTrail.PageCust = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                        cAuditTrail.TypeCust = "Create New"
                        cAuditTrail.DescriptionCust = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Name " & txtCustomerName.Text
                        If Not cAuditTrail.CreateActionTrailCustomer(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If
                        Response.Redirect("Customer_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Customer Name Already Exist. Please Insert Different Customer Name.")
                End If
            Else
            Throw New Exception(strErrorMessage)
            End If
            'End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    'Protected Sub gvcontact_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs)
    '    Try
    '        If e.CommandName.Equals("AddNew") Then
    '            Dim txtcontact As TextBox = gvcontact.FooterRow.FindControl("txtcontact")

    '            If String.IsNullOrEmpty(txtcontact.Text) Then
    '                Throw New Exception("Invalid Data. Please Fill In All Columns.")
    '            End If

    '            Dim dtAccount As New DataTable
    '            dtAccount = ViewState("Contact")


    '            If Not String.IsNullOrEmpty(dtAccount.Rows(0).Item(0).ToString) Then
    '                dtAccount.Rows.Add()
    '            Else
    '                'GridView1.Rows(0).Cells(1).Visible = True
    '                'GridView1.Rows(0).Cells(2).Visible = True
    '            End If
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("ContactName") = txtcontact.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Phone") = txtphone.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Fax") = txtfax.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Mobile") = txtmobile.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Email") = txtemal.Text

    '            ViewState("Contact") = dtAccount

    '            gvcontact.DataSource = dtAccount
    '            gvcontact.DataBind()
    '        End If
    '    Catch ex As Exception
    '        Me.cvErrorMessage.IsValid = False
    '        Me.cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub

    Protected Sub gvcontact_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvcontact.RowDeleting

        Try
            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtContact")
            Dim RefNo As String = dtHeader.Rows(e.RowIndex).Item("ContactName")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("dtContact") = dtHeader

                gvcontact.DataSource = dtHeader
                gvcontact.DataBind()
                'gvAccNo.Rows(0).Cells(3).Visible = False
                'gvAccNo.Rows(0).Cells(4).Visible = False
            Else
                ViewState("dtContact") = dtHeader
                gvcontact.DataSource = dtHeader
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
            dtAccount = ViewState("dtContact")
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
                dtAccount.Rows.Add(dr)

                ViewState("dtContact") = dtAccount

                gvcontact.DataSource = dtAccount
                gvcontact.DataBind()
                'gvcontact.Rows(0).Cells(3).Visible = False
                'gvcontact.Rows(0).Cells(4).Visible = False
            Else
                ViewState("dtContact") = dtAccount
                gvcontact.DataSource = dtAccount
                gvcontact.DataBind()
            End If

        Catch ex As Exception
            gvcontact.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub
    Protected Sub gvcontact_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvcontact.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    'Protected Sub GridView1_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs)
    '    Try
    '        If e.CommandName.Equals("AddNew") Then
    '            Dim TextBox7 As TextBox = GridView1.FooterRow.FindControl("TextBox7")

    '            If String.IsNullOrEmpty(TextBox7.Text) Then
    '                Throw New Exception("Invalid Data. Please Fill In All Columns.")
    '            End If

    '            Dim dtAccount As New DataTable
    '            dtAccount = ViewState("deliveryAddress")


    '            If Not String.IsNullOrEmpty(dtAccount.Rows(0).Item(0).ToString) Then
    '                dtAccount.Rows.Add()
    '            Else
    '                'GridView1.Rows(0).Cells(1).Visible = True
    '                'GridView1.Rows(0).Cells(2).Visible = True
    '            End If
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Address") = txtaddressdelivery.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("RT") = txtrtdelivery.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("RW") = txtrwdelivery.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Phone") = txtphonedelivery.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Fax") = txtfaxdelivery.Text

    '            ViewState("deliveryAddress") = dtAccount

    '            GridView1.DataSource = dtAccount
    '            GridView1.DataBind()
    '        End If
    '    Catch ex As Exception
    '        Me.cvErrorMessage.IsValid = False
    '        Me.cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub

    Protected Sub GridView1_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles GridView1.RowDeleting
        Try
            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtdeliveryAddress")
            Dim RefNo As String = dtHeader.Rows(e.RowIndex).Item("Address")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("dtdeliveryAddress") = dtHeader

                GridView1.DataSource = dtHeader
                GridView1.DataBind()
                'gvAccNo.Rows(0).Cells(3).Visible = False
                'gvAccNo.Rows(0).Cells(4).Visible = False
            Else
                ViewState("dtdeliveryAddress") = dtHeader
                GridView1.DataSource = dtHeader
                GridView1.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub GridView1_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles GridView1.RowEditing
        Try
            GridView1.EditIndex = e.NewEditIndex
            Dim dtAccount As New DataTable
            dtAccount = ViewState("dtdeliveryAddress")
            GridView1.DataSource = dtAccount
            GridView1.DataBind()
            Dim RefNo1 As Label = GridView1.Rows(GridView1.EditIndex).FindControl("lbladdress")
            Dim RefNo2 As Label = GridView1.Rows(GridView1.EditIndex).FindControl("lblrt1")
            Dim RefNo3 As Label = GridView1.Rows(GridView1.EditIndex).FindControl("lblrw1")
            Dim RefNo4 As Label = GridView1.Rows(GridView1.EditIndex).FindControl("lblphone1")
            Dim RefNo5 As Label = GridView1.Rows(GridView1.EditIndex).FindControl("lblfax1")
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
            GridView1.EditIndex = -1
            If dtAccount.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtAccount.NewRow()

                dr("Address") = ""
                dr("RT") = ""
                dr("RW") = ""
                dr("Phone") = ""
                dr("Fax") = ""
                'dr("Fk_MsBank") = ""
                dtAccount.Rows.Add(dr)

                ViewState("dtdeliveryAddress") = dtAccount

                GridView1.DataSource = dtAccount
                GridView1.DataBind()
                'gvcontact.Rows(0).Cells(3).Visible = False
                'gvcontact.Rows(0).Cells(4).Visible = False
            Else
                ViewState("dtdeliveryAddress") = dtAccount
                GridView1.DataSource = dtAccount
                GridView1.DataBind()
            End If

        Catch ex As Exception
            GridView1.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub
    Protected Sub GridView1_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GridView1.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then
                Dim strScript As String = ""
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    'Protected Sub GridView2_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs)
    '    Try
    '        If e.CommandName.Equals("AddNew") Then
    '            Dim TextBox4 As TextBox = GridView2.FooterRow.FindControl("TextBox4")

    '            If String.IsNullOrEmpty(TextBox4.Text) Then
    '                Throw New Exception("Invalid Data. Please Fill In All Columns.")
    '            End If

    '            Dim dtAccount As New DataTable
    '            dtAccount = ViewState("Office")


    '            If Not String.IsNullOrEmpty(dtAccount.Rows(0).Item(0).ToString) Then
    '                dtAccount.Rows.Add()
    '            Else
    '                'GridView1.Rows(0).Cells(1).Visible = True
    '                'GridView1.Rows(0).Cells(2).Visible = True
    '            End If
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Address") = txtaddressoffice.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("RT") = txtrt.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("RW") = txtrw.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Phone") = txtphoneoffice.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Fax") = txtfaxoffice.Text

    '            ViewState("Office") = dtAccount

    '            GridView2.DataSource = dtAccount
    '            GridView2.DataBind()
    '        End If
    '    Catch ex As Exception
    '        Me.cvErrorMessage.IsValid = False
    '        Me.cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub

    Protected Sub GridView2_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles GridView2.RowDeleting
        Try
            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtOffice")
            Dim RefNo As String = dtHeader.Rows(e.RowIndex).Item("Address")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("dtOffice") = dtHeader

                GridView2.DataSource = dtHeader
                GridView2.DataBind()
                'gvAccNo.Rows(0).Cells(3).Visible = False
                'gvAccNo.Rows(0).Cells(4).Visible = False
            Else
                ViewState("dtOffice") = dtHeader
                GridView2.DataSource = dtHeader
                GridView2.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub GridView2_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles GridView2.RowEditing
        Try
            GridView2.EditIndex = e.NewEditIndex
            Dim dtAccount As New DataTable
            dtAccount = ViewState("dtOffice")
            GridView2.DataSource = dtAccount
            GridView2.DataBind()
            Dim RefNo1 As Label = GridView2.Rows(GridView2.EditIndex).FindControl("lbladdress1")
            Dim RefNo2 As Label = GridView2.Rows(GridView2.EditIndex).FindControl("lblrt")
            Dim RefNo3 As Label = GridView2.Rows(GridView2.EditIndex).FindControl("lblrw")
            Dim RefNo4 As Label = GridView2.Rows(GridView2.EditIndex).FindControl("lblphone2")
            Dim RefNo5 As Label = GridView2.Rows(GridView2.EditIndex).FindControl("lblfax2")
            'Dim RefNo3 As Label = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("lblbbank")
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
            GridView2.EditIndex = -1
            If dtAccount.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtAccount.NewRow()

                dr("Address") = ""
                dr("RT") = ""
                dr("RW") = ""
                dr("Phone") = ""
                dr("Fax") = ""
                dtAccount.Rows.Add(dr)

                ViewState("dtOffice") = dtAccount

                GridView2.DataSource = dtAccount
                GridView2.DataBind()
                'gvcontact.Rows(0).Cells(3).Visible = False
                'gvcontact.Rows(0).Cells(4).Visible = False
            Else
                ViewState("dtOffice") = dtAccount
                GridView2.DataSource = dtAccount
                GridView2.DataBind()
            End If

        Catch ex As Exception
            GridView2.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub
    Protected Sub GridView2_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GridView2.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then
                Dim strScript As String = ""
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnContact_Click(sender As Object, e As EventArgs) Handles btnContact.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtcontact.Text) Then
                strErrorMessage += "Contact Name Must Be Filled In.<br />"
            End If
            'If String.IsNullOrEmpty(txtemal.Text) Then
            '    strErrorMessage += "Email Must Be Filled In.<br />"
            'End If
            'If String.IsNullOrEmpty(txtmobile.Text) Then
            '    strErrorMessage += "Mobile Must Be Filled In.<br />"
            'End If
            'If String.IsNullOrEmpty(txtemal.Text) Then
            '    strErrorMessage += "Email Must Be Filled In.<br />"
            'ElseIf Not EmailAddressCheck(txtemal.Text) Then
            '    strErrorMessage += "Email Not Valid.<br />"
            '    End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtContactCust As New DataTable
            dtContactCust = ViewState("dtContact")

            For i As Integer = 0 To dtContactCust.Rows.Count - 1
                If dtContactCust.Rows(i).Item("ContactName").ToString = txtcontact.Text Then
                    If dtContactCust.Rows(i).Item("Phone").ToString = txtphone.Text Then
                        If dtContactCust.Rows(i).Item("Fax").ToString = txtfax.Text Then
                            If dtContactCust.Rows(i).Item("Mobile").ToString = txtmobile.Text Then
                                If dtContactCust.Rows(i).Item("Email").ToString = txtemal.Text Then
                                    Throw New Exception(strErrorMessage)
                                End If
                            End If
                        End If
                    End If
                End If
            Next

            Dim dr As DataRow
            dr = dtContactCust.NewRow()
            dr("ContactName") = txtcontact.Text
            dr("Phone") = txtphone.Text
            dr("Fax") = txtfax.Text
            dr("Mobile") = txtmobile.Text
            dr("Email") = txtemal.Text

            dtContactCust.Rows.Add(dr)

            txtcontact.Text = ""
            txtphone.Text = ""
            txtfax.Text = ""
            txtmobile.Text = ""
            txtemal.Text = ""

            If String.IsNullOrEmpty(dtContactCust.Rows(0).Item(0).ToString) Then
                dtContactCust.Rows.RemoveAt(0)
            End If
            ViewState("dtContact") = dtContactCust
            gvcontact.DataSource = dtContactCust
            gvcontact.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnAddress_Click(sender As Object, e As EventArgs) Handles btnAddress.Click
        Try
            'strErrorMessage = ""
            'If String.IsNullOrEmpty(txtaddressdelivery.Text) Then
            '    strErrorMessage += "Address Delivery Must Be Filled In.<br />"
            'End If
            If String.IsNullOrEmpty(txtphonedelivery.Text) Then
                strErrorMessage += "Phone Delivery Must Be Filled In.<br />"
            End If
            ''If String.IsNullOrEmpty(txtrtdelivery.Text) Then
            ''    strErrorMessage += "RT Delivery Must Be Filled In.<br />"
            ''End If
            ''If String.IsNullOrEmpty(txtrwdelivery.Text) Then
            ''    strErrorMessage += "RW Delivery Must Be Filled In.<br />"
            ''End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtAddressCust As New DataTable
            dtAddressCust = ViewState("dtdeliveryAddress")

            For i As Integer = 0 To dtAddressCust.Rows.Count - 1
                If dtAddressCust.Rows(i).Item("Address").ToString = txtaddressdelivery.Text Then
                    If dtAddressCust.Rows(i).Item("RT").ToString = txtrtdelivery.Text Then
                        If dtAddressCust.Rows(i).Item("RW").ToString = txtrwdelivery.Text Then
                            If dtAddressCust.Rows(i).Item("Phone").ToString = txtphonedelivery.Text Then
                                If dtAddressCust.Rows(i).Item("Fax").ToString = txtfaxdelivery.Text Then
                                End If
                            End If
                        End If
                    End If
                    Throw New Exception(strErrorMessage)
                End If
            Next

            Dim dr As DataRow
            dr = dtAddressCust.NewRow()
            dr("Address") = txtaddressdelivery.Text
            dr("RT") = txtrtdelivery.Text
            dr("RW") = txtrwdelivery.Text
            dr("Phone") = txtphonedelivery.Text
            dr("Fax") = txtfaxdelivery.Text
            dtAddressCust.Rows.Add(dr)

            txtaddressdelivery.Text = ""
            txtrtdelivery.Text = ""
            txtrwdelivery.Text = ""
            txtphonedelivery.Text = ""
            txtfaxdelivery.Text = ""


            If String.IsNullOrEmpty(dtAddressCust.Rows(0).Item(0).ToString) Then
                dtAddressCust.Rows.RemoveAt(0)
            End If
            ViewState("dtdeliveryAddress") = dtAddressCust
            GridView1.DataSource = dtAddressCust
            GridView1.DataBind()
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
            'If String.IsNullOrEmpty(txtphoneoffice.Text) Then
            '    strErrorMessage += "Phone Office Must Be Filled In.<br />"
            'End If
            'If String.IsNullOrEmpty(txtrt.Text) Then
            '    strErrorMessage += "RT Office Must Be Filled In.<br />"
            'End If
            'If String.IsNullOrEmpty(txtrw.Text) Then
            '    strErrorMessage += "RW Office Must Be Filled In.<br />"
            'End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtOfficeCust As New DataTable
            dtOfficeCust = ViewState("dtOffice")

            For i As Integer = 0 To dtOfficeCust.Rows.Count - 1
                If dtOfficeCust.Rows(i).Item("Address").ToString = txtaddressoffice.Text Then
                    If dtOfficeCust.Rows(i).Item("RT").ToString = txtrt.Text Then
                        If dtOfficeCust.Rows(i).Item("RW").ToString = txtrt.Text Then
                            If dtOfficeCust.Rows(i).Item("Phone").ToString = txtphoneoffice.Text Then
                                If dtOfficeCust.Rows(i).Item("Fax").ToString = txtfaxoffice.Text Then
                                End If
                            End If
                        End If
                    End If
                    Throw New Exception(strErrorMessage)
                End If
            Next

            Dim dr As DataRow
            dr = dtOfficeCust.NewRow()
            dr("Address") = txtaddressoffice.Text
            dr("RT") = txtrt.Text
            dr("RW") = txtrw.Text
            dr("Phone") = txtphoneoffice.Text
            dr("Fax") = txtfaxoffice.Text
            dtOfficeCust.Rows.Add(dr)

            txtaddressoffice.Text = ""
            txtrt.Text = ""
            txtrw.Text = ""
            txtphoneoffice.Text = ""
            txtfaxoffice.Text = ""


            If String.IsNullOrEmpty(dtOfficeCust.Rows(0).Item(0).ToString) Then
                dtOfficeCust.Rows.RemoveAt(0)
            End If
            ViewState("dtOffice") = dtOfficeCust
            GridView2.DataSource = dtOfficeCust
            GridView2.DataBind()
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

    Protected Sub TxtReceivableLimit_TextChanged(sender As Object, e As EventArgs) Handles TxtReceivableLimit.TextChanged
        TxtReceivableLimit.Text = FormatNumber(TxtReceivableLimit.Text, 2)
    End Sub

    'Protected Sub txtterm_TextChanged(sender As Object, e As EventArgs) Handles txtterm.TextChanged
    '    Try
    '        strErrorMessage = ""
    '        If Not IsNumeric(txtterm.Text) Then
    '            strErrorMessage += "Term Days Must Be Numeric Only.<br />"
    '            txtterm.Text = ""
    '        End If
    '        If Not String.IsNullOrEmpty(strErrorMessage) Then
    '            Throw New Exception(strErrorMessage)
    '        End If
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub

    'Protected Sub TxtScore_TextChanged(sender As Object, e As EventArgs) Handles TxtScore.TextChanged
    '    Try
    '        strErrorMessage = ""
    '        If Not IsNumeric(TxtScore.Text) Then
    '            strErrorMessage += "Score Must Be Numeric Only.<br />"
    '            TxtScore.Text = ""
    '        End If
    '        If Not String.IsNullOrEmpty(strErrorMessage) Then
    '            Throw New Exception(strErrorMessage)
    '        End If
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub
    Protected Sub rdbblacklist_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rdbblacklist.SelectedIndexChanged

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