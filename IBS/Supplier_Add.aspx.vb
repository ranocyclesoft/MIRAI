Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient
Partial Public Class Supplier_New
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

                            btnBrowseCurrency.Attributes.Add("onclick", "javascript:return OpenPopupCurrency('" & hfCurrency.ClientID & "','" & txtcurrency.ClientID & "')")
                            txtcurrency.Attributes.Add("readonly", "readonly")

                            btnBrowseCoaSupplier.Attributes.Add("onclick", "javascript:return OpenPopupCOAPlant('" & hfCOASupplier.ClientID & "','" & txtCoaSupplier.ClientID & "')")
                            txtCoaSupplier.Attributes.Add("readonly", "readonly")

                            Dim cAuditTrail As New clsPurchasing
                            cAuditTrail.PICBySupplier = Session("UserPK")
                            cAuditTrail.PICDateSupplier = Date.Now
                            cAuditTrail.PageSupplier = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                            cAuditTrail.DescriptionSupplier = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailSupplier(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If
                            'Account'
                            Dim dtSource As DataTable = New DataTable()

                            dtSource.Columns.Add("AccountNo")
                            dtSource.Columns.Add("AccountName")
                            dtSource.Columns.Add("Branch")
                            dtSource.Columns.Add("BankName")
                            dtSource.Columns.Add("Fk_MsCurrency")

                            Dim dr As DataRow
                            dr = dtSource.NewRow()

                            dr("BankName") = ""
                            dr("AccountNo") = ""
                            dr("AccountName") = ""
                            dr("Branch") = ""
                            dr("Fk_MsCurrency") = ""

                            dtSource.Rows.Add(dr)

                            ViewState("dtAccount") = dtSource

                            gvSupAcc.DataSource = dtSource
                            gvSupAcc.DataBind()
                            gvSupAcc.Rows(0).Cells(6).Visible = False
                            gvSupAcc.Rows(0).Cells(7).Visible = False
                            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                                dtSource.Rows.RemoveAt(0)
                            End If

                            'Contact'
                            Dim dtSource1 As DataTable = New DataTable()

                            dtSource1.Columns.Add("ContactName")
                            dtSource1.Columns.Add("Phone")
                            dtSource1.Columns.Add("Fax")
                            dtSource1.Columns.Add("Mobile")
                            dtSource1.Columns.Add("Email")
                            dtSource1.Columns.Add("Position")

                            Dim dr1 As DataRow
                            dr1 = dtSource1.NewRow()
                            dr1("ContactName") = ""
                            dr1("Phone") = ""
                            dr1("Fax") = ""
                            dr1("Mobile") = ""
                            dr1("Email") = ""
                            dr1("Position") = ""

                            dtSource1.Rows.Add(dr1)

                            ViewState("dtContact") = dtSource1

                            gvSuppCon.DataSource = dtSource1
                            gvSuppCon.DataBind()
                            gvSuppCon.Rows(0).Cells(7).Visible = False
                            gvSuppCon.Rows(0).Cells(8).Visible = False
                            If String.IsNullOrEmpty(dtSource1.Rows(0).Item(0).ToString) Then
                                dtSource1.Rows.RemoveAt(0)
                            End If

                            ''Address Delivery'
                            'Dim dtSource2 As DataTable = New DataTable()
                            'dtSource2.Columns.Add("Fk_Plant")
                            'dtSource2.Columns.Add("AddressDelivery")
                            'dtSource2.Columns.Add("Phone")
                            'dtSource2.Columns.Add("Description")

                            'Dim dr2 As DataRow
                            'dr2 = dtSource2.NewRow()
                            'dr2("Fk_Plant") = ""
                            'dr2("AddressDelivery") = ""
                            'dr2("Phone") = ""
                            'dr2("Description") = ""

                            'dtSource2.Rows.Add(dr2)

                            'ViewState("dtDelivery") = dtSource2

                            'gvdelivery.DataSource = dtSource2
                            'gvdelivery.DataBind()
                            'gvdelivery.Rows(0).Cells(5).Visible = False
                            'gvdelivery.Rows(0).Cells(6).Visible = False
                            'If String.IsNullOrEmpty(dtSource2.Rows(0).Item(0).ToString) Then
                            '    dtSource2.Rows.RemoveAt(0)
                            'End If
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

    Protected Sub btnAddSup_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAddSup.Click
        Try
            strErrorMessage = ""
            'If String.IsNullOrEmpty(txtSupplierCode.Text) Then
            '    strErrorMessage += "Supplier Code Must Be Filled In.<br />"
            'End If
            If String.IsNullOrEmpty(txtAccountNo.Text) Then
                strErrorMessage += "Account No Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtAccountName.Text) Then
                strErrorMessage += "Account Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtcurrency.Text) Then
                strErrorMessage += "Currency Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtbank.Text) Then
                strErrorMessage += "Bank Name Must Be Selected.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtAccount")

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If dtHeader.Rows(i).Item("BankName").ToString = txtbank.Text Then
                    If dtHeader.Rows(i).Item("AccountNo").ToString = txtAccountNo.Text Then
                        If dtHeader.Rows(i).Item("AccountName").ToString = txtAccountName.Text Then
                            If dtHeader.Rows(i).Item("Branch").ToString = txtBranch.Text Then
                                If dtHeader.Rows(i).Item("Fk_MsCurrency").ToString = txtcurrency.Text Then
                                    Throw New Exception(strErrorMessage)
                                End If
                            End If
                        End If
                    End If
                End If
            Next

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If txtAccountNo.Text = dtHeader.Rows(i).Item("AccountNo").ToString Then
                    Throw New Exception("Account No Already Exist.")
                End If
                'If txtnoacc.Text = dtHeader.Rows(i).Item("AccountNo").ToString Then
                '    Throw New Exception("Account No Already Exist.")
                'End If
            Next

            Dim dr As DataRow
            dr = dtHeader.NewRow()
            dr("BankName") = txtbank.Text
            dr("AccountNo") = txtAccountNo.Text
            dr("AccountName") = txtAccountName.Text
            dr("Branch") = txtBranch.Text
            dr("Fk_MsCurrency") = txtcurrency.Text
            dtHeader.Rows.Add(dr)

            txtbank.Text = ""
            txtAccountNo.Text = ""
            txtAccountName.Text = ""
            txtBranch.Text = ""
            txtcurrency.Text = ""
            If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
                dtHeader.Rows.RemoveAt(0)
            End If
            ViewState("dtAccount") = dtHeader
            gvSupAcc.DataSource = dtHeader
            gvSupAcc.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub
    Protected Sub gvSupAcc_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvSupAcc.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvSupAcc_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvSupAcc.RowDeleting
        Try
            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtAccount")
            Dim RefNo As String = dtHeader.Rows(e.RowIndex).Item("AccountNo")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("dtAccount") = dtHeader

                gvSupAcc.DataSource = dtHeader
                gvSupAcc.DataBind()
                gvSupAcc.Rows(0).Cells(6).Visible = False
                gvSupAcc.Rows(0).Cells(7).Visible = False
            Else
                ViewState("dtAccount") = dtHeader
                gvSupAcc.DataSource = dtHeader
                gvSupAcc.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvSupAcc_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvSupAcc.RowEditing
        Try
            gvSupAcc.EditIndex = e.NewEditIndex
            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtAccount")
            gvSupAcc.DataSource = dtHeader
            gvSupAcc.DataBind()
            Dim RefNo1 As Label = gvSupAcc.Rows(gvSupAcc.EditIndex).FindControl("lblBank")
            Dim RefNo2 As Label = gvSupAcc.Rows(gvSupAcc.EditIndex).FindControl("lblAccountNo")
            Dim RefNo3 As Label = gvSupAcc.Rows(gvSupAcc.EditIndex).FindControl("lblAccountName")
            Dim RefNo4 As Label = gvSupAcc.Rows(gvSupAcc.EditIndex).FindControl("lblBranch")
            Dim RefNo5 As Label = gvSupAcc.Rows(gvSupAcc.EditIndex).FindControl("lblCurrency")
            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("BankName") = RefNo1.Text) And (dtHeader.Rows(i).Item("AccountNo") = RefNo2.Text) And (dtHeader.Rows(i).Item("AccountName") = RefNo3.Text) And (dtHeader.Rows(i).Item("Branch") = RefNo4.Text) And (dtHeader.Rows(i).Item("Fk_MsCurrency") = RefNo5.Text) Then
                        txtbank.Text = dtHeader.Rows(i).Item("BankName")
                        txtAccountNo.Text = dtHeader.Rows(i).Item("AccountNo")
                        txtAccountName.Text = dtHeader.Rows(i).Item("AccountName")
                        txtBranch.Text = dtHeader.Rows(i).Item("Branch")
                        txtcurrency.Text = dtHeader.Rows(i).Item("Fk_MsCurrency")
                        dtHeader.Rows.Remove(dtHeader.Rows(i))
                        Exit For
                    End If
                Next
            End If
            gvSupAcc.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtHeader.NewRow()

                dr("BankName") = ""
                dr("AccountNo") = ""
                dr("AccountName") = ""
                dr("Branch") = ""
                dr("Fk_MsCurrency") = ""
                dtHeader.Rows.Add(dr)

                ViewState("dtAccount") = dtHeader

                gvSupAcc.DataSource = dtHeader
                gvSupAcc.DataBind()
            Else
                ViewState("dtAccount") = dtHeader
                gvSupAcc.DataSource = dtHeader
                gvSupAcc.DataBind()
                gvSupAcc.Rows(0).Cells(6).Visible = False
                gvSupAcc.Rows(0).Cells(7).Visible = False
            End If

        Catch ex As Exception
            gvSupAcc.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("Supplier_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            Dim cCounter As New ClsCounter
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtCoaSupplier.Text) Then
                strErrorMessage += "COA Must Be Selected In.<br />"
            End If
            If String.IsNullOrEmpty(txtSupplierName.Text) Then
                strErrorMessage += "Supplier Name Must Be Fill. <br />"
            End If
            If String.IsNullOrEmpty(txtaddress.Text) Then
                strErrorMessage += "Address Must Be Fill. <br />"
            End If
            'If String.IsNullOrEmpty(txtdays.Text) Then
            '    strErrorMessage += "Term Days Must Be Fill.<br />"
            'End If
            'If Not EmailAddressCheck(txtfax.Text) Then
            '    strErrorMessage += "Fax Must Be Fill.<br />"
            'End If
            'If String.IsNullOrEmpty(txtemail.Text) Then
            '    strErrorMessage += "Email Must Be Filled In.<br />"
            'ElseIf Not EmailAddressCheck(txtemail.Text) Then
            '    strErrorMessage += "Email Not Valid.<br />"
            'End If

            Dim dtHeader As New DataTable

            dtHeader = ViewState("dtAccount")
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

            dtHeader1 = ViewState("dtContact")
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

            Dim strCode As String

            cCounter.ModuleCounter = "Supplier"
            cCounter.FkPlant = "0"

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If


            Dim cSupplier As New clsPurchasing
            cSupplier.SupplierCode = strCode
            cSupplier.SupplierName = txtSupplierName.Text
            'cSupplier.TypeSupplier = ddlSupType.SelectedValue        
            cSupplier.SupplierAddress = txtaddress.Text
            cSupplier.RT = txtrt.Text
            cSupplier.RW = txtrw.Text
            cSupplier.SupplierPhone = txtphone.Text
            cSupplier.SupplierFax = txtfax.Text
            cSupplier.SupplierWebsite = txtwebsite.Text
            cSupplier.Email = txtemail.Text
            cSupplier.NPWPNo = txtNoNPWP.Text & lblNPWP.Text & txtNoNPWP1.Text & lblNPWP1.Text & txtNoNPWP2.Text & lblNPWP2.Text & txtNoNPWP3.Text & lblNPWP3.Text & txtNoNPWP4.Text & lblNPWP4.Text & txtNoNPWP5.Text
            cSupplier.NPWPName = TxtNPWPName.Text
            cSupplier.NPWPAddress = txtNPWPAddress.Text
            cSupplier.NIK = txtNikSupplier.Text
            cSupplier.PaymentTerm = ddlPaymentTerm.SelectedValue
            cSupplier.Days = 0
            cSupplier.DescriptionSupplier = txtDescription.Text
            cSupplier.PICBySupplier = Session("UserPK")
            cSupplier.PICDateSupplier = Date.Now
            cSupplier.dtDetailsupplier = ViewState("Header")
            cSupplier.dtAccount = ViewState("dtAccount")
            cSupplier.dtContact = ViewState("dtContact")
            cSupplier.dtDelivery = ViewState("dtDelivery")
            cSupplier.FkBank = hfBank.Value
            cSupplier.FkCurrency = hfCurrency.Value
            cSupplier.FkCOASupplier = hfCOASupplier.Value
            'If cSupplier.CheckSupplier(strErrorMessage) Then
            '    If cSupplier.Result = 0 Then
            If cSupplier.CreateSupplier(strErrorMessage) Then

                Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim con2 As New SqlConnection(constr2)
                Dim cmd2 As New SqlCommand
                con2.Open()
                cmd2.CommandType = CommandType.Text
                cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Supplier' and Fk_Plant = 0 "
                cmd2.Connection = con2
                cmd2.ExecuteNonQuery()

                con2.Close()
                Dim cAuditTrail As New clsPurchasing
                cAuditTrail.TypeSupplier = "Create New"
                cAuditTrail.PICBySupplier = Session("UserPK")
                cAuditTrail.PICDateSupplier = Date.Now
                cAuditTrail.PageSupplier = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                cAuditTrail.DescriptionSupplier = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtSupplierCode.Text
                If Not cAuditTrail.CreateActionTrailSupplier(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("Supplier_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
                    End If
            'Else
            '    Throw New Exception("Supplier Code Already Exist. Please Insert Different Supplier Code.")
            'End If
            '    Else
            '    Throw New Exception(strErrorMessage)
            'End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnAddContSup_Click(sender As Object, e As EventArgs) Handles btnAddContSup.Click
        Try
            strErrorMessage = ""
            'If String.IsNullOrEmpty(txtSupplierCode.Text) Then
            '    strErrorMessage += "Supplier Code Must Be Filled In.<br />"
            'End If
            If String.IsNullOrEmpty(TxtContactName.Text) Then
                strErrorMessage += "Contact Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtMobile.Text) Then
                strErrorMessage += "Mobile Phone Must Be Filled In.<br />"
            End If
            'If String.IsNullOrEmpty(txtposition.Text) Then
            '    strErrorMessage += "Position Must Be Selected.<br />"
            'End If
            'If String.IsNullOrEmpty(txtEmail1.Text) Then
            '    strErrorMessage += "Email Must Be Filled In.<br />"
            'ElseIf Not EmailAddressCheck(txtEmail1.Text) Then
            '    strErrorMessage += "Email Not Valid.<br />"
            'End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtContact")

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If dtHeader.Rows(i).Item("ContactName").ToString = TxtContactName.Text Then
                    If dtHeader.Rows(i).Item("Phone").ToString = txtPhone1.Text Then
                        If dtHeader.Rows(i).Item("Fax").ToString = txtFax1.Text Then
                            If dtHeader.Rows(i).Item("Mobile").ToString = txtMobile.Text Then
                                If dtHeader.Rows(i).Item("Email").ToString = txtEmail1.Text Then
                                    If dtHeader.Rows(i).Item("Position").ToString = txtposition.Text Then
                                    End If
                                    Throw New Exception(strErrorMessage)
                                End If
                            End If
                        End If
                    End If
                End If
            Next

            Dim dr As DataRow
            dr = dtHeader.NewRow()
            dr("ContactName") = TxtContactName.Text
            dr("Phone") = txtPhone1.Text
            dr("Fax") = txtFax1.Text
            dr("Mobile") = txtMobile.Text
            dr("Email") = txtEmail1.Text
            dr("Position") = txtposition.Text
            dtHeader.Rows.Add(dr)

            TxtContactName.Text = ""
            txtPhone1.Text = ""
            txtFax1.Text = ""
            txtMobile.Text = ""
            txtEmail1.Text = ""
            txtposition.Text = ""
            If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
                dtHeader.Rows.RemoveAt(0)
            End If
            ViewState("dtContact") = dtHeader
            gvSuppCon.DataSource = dtHeader
            gvSuppCon.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvSuppCon_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvSuppCon.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvSuppCon_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvSuppCon.RowDeleting
        Try
            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtContact")
            Dim RefNo As String = dtHeader.Rows(e.RowIndex).Item("ContactName")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("dtContact") = dtHeader

                gvSuppCon.DataSource = dtHeader
                gvSuppCon.DataBind()
            Else
                ViewState("dtContact") = dtHeader
                gvSuppCon.DataSource = dtHeader
                gvSuppCon.DataBind()
                gvSuppCon.Rows(0).Cells(7).Visible = False
                gvSuppCon.Rows(0).Cells(8).Visible = False
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvSuppCon_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs)
        Try
            gvSuppCon.EditIndex = e.NewEditIndex
            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtContact")
            gvSuppCon.DataSource = dtHeader
            gvSuppCon.DataBind()
            Dim RefNo1 As Label = gvSuppCon.Rows(gvSuppCon.EditIndex).FindControl("lblContactName")
            Dim RefNo2 As Label = gvSuppCon.Rows(gvSuppCon.EditIndex).FindControl("lblPhone")
            Dim RefNo3 As Label = gvSuppCon.Rows(gvSuppCon.EditIndex).FindControl("lblFax")
            Dim RefNo4 As Label = gvSuppCon.Rows(gvSuppCon.EditIndex).FindControl("lblMobile")
            Dim RefNo5 As Label = gvSuppCon.Rows(gvSuppCon.EditIndex).FindControl("lblEmail")
            Dim RefNo6 As Label = gvSuppCon.Rows(gvSuppCon.EditIndex).FindControl("lblPosition")
            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("ContactName") = RefNo1.Text) And (dtHeader.Rows(i).Item("Phone") = RefNo2.Text) And (dtHeader.Rows(i).Item("Fax") = RefNo3.Text) And (dtHeader.Rows(i).Item("Mobile") = RefNo4.Text) And (dtHeader.Rows(i).Item("Email") = RefNo5.Text) And (dtHeader.Rows(i).Item("Position") = RefNo6.Text) Then
                        TxtContactName.Text = dtHeader.Rows(i).Item("ContactName")
                        txtPhone1.Text = dtHeader.Rows(i).Item("Phone")
                        txtFax1.Text = dtHeader.Rows(i).Item("Fax")
                        txtMobile.Text = dtHeader.Rows(i).Item("Mobile")
                        txtEmail1.Text = dtHeader.Rows(i).Item("Email")
                        txtposition.Text = dtHeader.Rows(i).Item("Position")
                        dtHeader.Rows.Remove(dtHeader.Rows(i))
                        Exit For
                    End If
                Next
            End If
            gvSuppCon.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtHeader.NewRow()

                dr("ContactName") = ""
                dr("Phone") = ""
                dr("Fax") = ""
                dr("Mobile") = ""
                dr("Email") = ""
                dr("Position") = ""
                dtHeader.Rows.Add(dr)

                ViewState("dtContact") = dtHeader

                gvSuppCon.DataSource = dtHeader
                gvSuppCon.DataBind()
                gvSuppCon.Rows(0).Cells(7).Visible = False
                gvSuppCon.Rows(0).Cells(8).Visible = False
            Else
                ViewState("dtContact") = dtHeader
                gvSuppCon.DataSource = dtHeader
                gvSuppCon.DataBind()
            End If

        Catch ex As Exception
            gvSuppCon.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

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

    Protected Sub ddlPaymentTerm_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlPaymentTerm.SelectedIndexChanged
        If ddlPaymentTerm.SelectedValue = 2 Or ddlPaymentTerm.SelectedValue = 3 Or ddlPaymentTerm.SelectedValue = 4 Then
            trDay.Visible = True
        Else
            trDay.Visible = False
        End If
    End Sub
    'Public Sub CheckType1()
    '    If rdbPaymentTerm.SelectedValue = "2" Then
    '        trDay.Visible = True
    '    Else
    '        trDay.Visible = False
    '        txtdays.Text = ""
    '    End If
    'End Sub
    'Protected Sub rdbPaymentTerm_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rdbPaymentTerm.SelectedIndexChanged
    '    CheckType1()
    'End Sub
End Class