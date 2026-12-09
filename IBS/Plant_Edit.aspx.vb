Imports System.IO
Imports ClsMaxfoss
Imports System.Data.SqlClient
Public Class Plant_Edit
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

                            btnBrowseName.Attributes.Add("onclick", "javascript:return OpenPopupEmployeePlant('" & hfName.ClientID & "','" & txtnamecontact.ClientID & "','" & txtmobile.ClientID & "','" & txtemail.ClientID & "')")
                            txtnamecontact.Attributes.Add("readonly", "readonly")
                            txtmobile.Attributes.Add("readonly", "readonly")
                            txtemail.Attributes.Add("readonly", "readonly")

                            BtnbrowseCoa.Attributes.Add("onclick", "javascript:return OpenPopupCOAPlant('" & hfCoa.ClientID & "','" & txtCoa.ClientID & "')")
                            txtCoa.Attributes.Add("readonly", "readonly")

                            If String.IsNullOrEmpty(Session("PlantEdit.Pk").ToString) Then
                                Response.Redirect("Plant_View.aspx")
                            End If

                            Dim PkId As String = Session("PlantEdit.Pk")

                            Dim cBranch As New clsBranch
                            cBranch.PkBranch = PkId
                            If cBranch.RetrieveBranchViewXLS(dsData, strErrorMessage) Then
                                txtBranchCode.Text = cBranch.BranchCode
                                txtBranchName.Text = cBranch.BranchName
                                txtaddress.Text = cBranch.Address
                                txtvillage.Text = cBranch.Village
                                txtsubdistrict.Text = cBranch.SubDistrik
                                txtcity.Text = cBranch.City
                                txtzipcode.Text = cBranch.ZipCode
                                txtphone.Text = cBranch.Phone
                                txtfax.Text = cBranch.Fax
                                If cBranch.HeadOffice Then
                                    rdbHeadOffice.SelectedValue = "1"
                                Else
                                    rdbHeadOffice.SelectedValue = "0"
                                End If
                                txtDescription.Text = cBranch.Description.Replace("[newline]", Environment.NewLine)

                                Dim dsDataDetail As New DataSet
                                If cBranch.RetrieveDetilBranch(dsDataDetail, strErrorMessage) Then
                                    ViewState("Branch_Edit.dtAccount") = ""
                                    Dim dtAccount As DataTable = dsDataDetail.Tables(0)
                                    ViewState("Branch_Edit.dtAccount") = dtAccount
                                    If dtAccount.Rows.Count = 0 Then
                                        dtAccount.Rows.Add()
                                        gvAccNo.DataSource = dtAccount
                                        gvAccNo.DataBind()
                                        gvAccNo.Rows(0).Cells(4).Visible = False
                                        gvAccNo.Rows(0).Cells(5).Visible = False
                                    Else
                                        gvAccNo.DataSource = dtAccount
                                        gvAccNo.DataBind()
                                    End If

                                    ViewState("Branch_Edit.dtContact") = ""
                                    Dim dtContact As DataTable = dsDataDetail.Tables(1)
                                    ViewState("Branch_Edit.dtContact") = dtContact
                                    If dtContact.Rows.Count = 0 Then
                                        dtContact.Rows.Add()
                                        GvContact.DataSource = dtContact
                                        GvContact.DataBind()
                                        GvContact.Rows(0).Cells(6).Visible = False
                                        GvContact.Rows(0).Cells(7).Visible = False
                                    Else
                                        GvContact.DataSource = dtContact
                                        GvContact.DataBind()
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If
                            Else
                                Throw New Exception(strErrorMessage)
                            End If
                        End If

                        Dim cAuditTrail As New clsBranch
                        cAuditTrail.PICBy = Session("BranchPK")
                        cAuditTrail.PICDate = Date.Now
                        cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                        cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                        If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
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
        Response.Redirect("Plant_View.aspx")
    End Sub

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtBranchCode.Text) Then
                strErrorMessage += "Branch Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtaddress.Text) Then
                strErrorMessage += "Address Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtBranchName.Text) Then
                strErrorMessage += "Branch Name Must Be Filled In.<br />"
            End If

            Dim dtHeader As New DataTable

            dtHeader = ViewState("Branch_Edit.dtAccount")
            gvAccNo.DataSource = dtHeader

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

            dtHeader1 = ViewState("Branch_Edit.dtContact")
            GvContact.DataSource = dtHeader1

            If dtHeader1.Rows.Count > 0 Then
                For i As Integer = 0 To dtHeader1.Rows.Count - 1
                    'Dim Account As String = String.Empty
                    Dim Contact As String = String.Empty


                    If Not DBNull.Value.Equals(dtHeader1.Rows(i).Item("EmployeeName").ToString) Then
                        Contact = dtHeader1.Rows(i).Item("EmployeeName").ToString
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

            Dim cBranch As New clsBranch
            cBranch.PkBranch = Session("PlantEdit.Pk")
            cBranch.BranchCode = txtBranchCode.Text
            cBranch.BranchName = txtBranchName.Text
            cBranch.Address = txtaddress.Text
            cBranch.Village = txtvillage.Text
            cBranch.SubDistrik = txtsubdistrict.Text
            cBranch.City = txtcity.Text
            cBranch.ZipCode = txtzipcode.Text
            cBranch.Phone = txtphone.Text
            cBranch.Fax = txtfax.Text
            cBranch.HeadOffice = rdbHeadOffice.SelectedValue
            cBranch.Description = txtDescription.Text.Replace(Environment.NewLine, "[newline]")
            cBranch.PICBy = Session("UserPK")
            cBranch.PICDate = Date.Now
            cBranch.dtDetailbranch = ViewState("Detail")
            cBranch.dtAccount = ViewState("Branch_Edit.dtAccount")
            cBranch.dtContact = ViewState("Branch_Edit.dtContact")
            If cBranch.EditBranch(strErrorMessage) Then
                Dim cAuditTrail As New clsBranch
                cAuditTrail.Type = "Edit"
                cAuditTrail.PICBy = Session("UserPK")
                cAuditTrail.PICDate = Date.Now
                cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                cAuditTrail.Description = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtBranchCode.Text
                If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("Plant_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            '    End If
            'End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvAccNo_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs)
        Try
            If e.CommandName.Equals("AddNew") Then
                Dim txtCOA As TextBox = gvAccNo.FooterRow.FindControl("txtCOA")

                If String.IsNullOrEmpty(txtCOA.Text) Then
                    Throw New Exception("Invalid Data. Please Fill In All Columns.")
                End If

                Dim dtAccount As New DataTable
                dtAccount = ViewState("Branch_Edit.dtAccount")


                If Not String.IsNullOrEmpty(dtAccount.Rows(0).Item(0).ToString) Then
                    dtAccount.Rows.Add()
                Else
                    gvAccNo.Rows(0).Cells(4).Visible = True
                    gvAccNo.Rows(0).Cells(5).Visible = True
                End If
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("AccountNo") = txtno.Text
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("BankName") = txtbank.Text
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Fk_MsBank") = hfBank.Value
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("COAName") = txtCOA.Text
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Fk_MsCOA") = hfCoa.Value

                ViewState("Branch_Edit.dtAccount") = dtAccount

                gvAccNo.DataSource = dtAccount
                gvAccNo.DataBind()
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvAccNo_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs)
        Try
            Dim dtAccount As New DataTable
            dtAccount = ViewState("Branch_Edit.dtAccount")

            dtAccount.Rows.RemoveAt(e.RowIndex)

            If dtAccount.Rows.Count = 0 Then
                dtAccount.Rows.Add()

                ViewState("Branch_Edit.dtAccount") = dtAccount

                gvAccNo.DataSource = dtAccount
                gvAccNo.DataBind()

                gvAccNo.Rows(0).Cells(4).Visible = False
                gvAccNo.Rows(0).Cells(5).Visible = False
            Else
                ViewState("Branch_Edit.dtAccount") = dtAccount
                gvAccNo.DataSource = dtAccount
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
            dtHeader = ViewState("Branch_Edit.dtAccount")
            gvAccNo.DataSource = dtHeader
            gvAccNo.DataBind()
            Dim RefNo1 As Label = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("lblaccno")
            Dim RefNo2 As Label = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("lblbbranch")
            Dim RefNo3 As Label = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("lblFk")
            Dim RefNo4 As Label = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("lblcoa")
            Dim RefNo5 As Label = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("lblFkcoa")
            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("AccountNo") = RefNo1.Text) And (dtHeader.Rows(i).Item("BankName") = RefNo2.Text) And (dtHeader.Rows(i).Item("Fk_MsBank") = RefNo3.Text) And (dtHeader.Rows(i).Item("COAName") = RefNo4.Text) And (dtHeader.Rows(i).Item("Fk_MsCOA") = RefNo5.Text) Then
                        txtno.Text = dtHeader.Rows(i).Item("AccountNo")
                        txtbank.Text = dtHeader.Rows(i).Item("BankName")
                        hfBank.Value = dtHeader.Rows(i).Item("Fk_MsBank")
                        txtCoa.Text = dtHeader.Rows(i).Item("COAName")
                        hfCoa.Value = dtHeader.Rows(i).Item("Fk_MsCOA")
                        dtHeader.Rows.Remove(dtHeader.Rows(i))
                        Exit For
                    End If
                Next
            End If
            gvAccNo.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtHeader.NewRow()

                dr("AccountNo") = ""
                dr("BankName") = ""
                dr("COAName") = ""
                dtHeader.Rows.Add(dr)

                ViewState("Branch_Edit.dtAccount") = dtHeader

                gvAccNo.DataSource = dtHeader
                gvAccNo.DataBind()
                gvAccNo.Rows(0).Cells(4).Visible = False
                gvAccNo.Rows(0).Cells(5).Visible = False
            Else
                ViewState("Branch_Edit.dtAccount") = dtHeader
                gvAccNo.DataSource = dtHeader
                gvAccNo.DataBind()
            End If

        Catch ex As Exception
            gvAccNo.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub
    Protected Sub gvAccNo_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs)
        Try
            gvAccNo.EditIndex = -1
            Dim dtAccount As New DataTable
            dtAccount = ViewState("Branch_Edit.dtAccount")
            gvAccNo.DataSource = dtAccount
            gvAccNo.DataBind()

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvAccNo_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvAccNo.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then
                Dim strScript As String = ""
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub GvContact_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs)
        Try
            GvContact.EditIndex = -1
            Dim dtContact As New DataTable
            dtContact = ViewState("Branch_Edit.dtContact")
            GvContact.DataSource = dtContact
            GvContact.DataBind()

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub GvContact_RowEditing(ByVal sender As Object, ByVal e As GridViewEditEventArgs) Handles GvContact.RowEditing
        Try
            GvContact.EditIndex = e.NewEditIndex
            Dim dtContact As New DataTable
            dtContact = ViewState("Branch_Edit.dtContact")
            GvContact.DataSource = dtContact
            GvContact.DataBind()
            Dim RefNo1 As Label = GvContact.Rows(GvContact.EditIndex).FindControl("lblFk1")
            Dim RefNo2 As Label = GvContact.Rows(GvContact.EditIndex).FindControl("lblNameBranch")
            'Dim RefNo3 As Label = GvContact.Rows(GvContact.EditIndex).FindControl("lblPhone")
            'Dim RefNo4 As Label = GvContact.Rows(GvContact.EditIndex).FindControl("lblFax")
            Dim RefNo5 As Label = GvContact.Rows(GvContact.EditIndex).FindControl("lblMobile")
            Dim RefNo6 As Label = GvContact.Rows(GvContact.EditIndex).FindControl("lblEmail")
            If dtContact.Rows.Count >= 1 Then
                For i As Integer = 0 To dtContact.Rows.Count - 1
                    If (dtContact.Rows(i).Item("Fk_MsEmployee") = RefNo1.Text) And (dtContact.Rows(i).Item("EmployeeName") = RefNo2.Text) And (dtContact.Rows(i).Item("Mobile") = RefNo5.Text) And (dtContact.Rows(i).Item("Email") = RefNo6.Text) Then
                        hfName.Value = dtContact.Rows(i).Item("Fk_MsEmployee")
                        txtnamecontact.Text = dtContact.Rows(i).Item("EmployeeName")
                        'txtphone.Text = dtContact.Rows(i).Item("Phone")
                        'txtfax.Text = dtContact.Rows(i).Item("Fax")
                        txtMobile.Text = dtContact.Rows(i).Item("Mobile")
                        txtEMail.Text = dtContact.Rows(i).Item("Email")
                        dtContact.Rows.Remove(dtContact.Rows(i))
                        Exit For
                    End If
                Next
            End If
            GvContact.EditIndex = -1
            If dtContact.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtContact.NewRow()
                dr("EmployeeName") = ""
                'dr("Phone") = ""
                'dr("Fax") = ""
                dr("Mobile") = ""
                dr("Email") = ""
                dtContact.Rows.Add(dr)

                ViewState("Branch_Edit.dtContact") = dtContact

                GvContact.DataSource = dtContact
                GvContact.DataBind()
                GvContact.Rows(0).Cells(6).Visible = False
                GvContact.Rows(0).Cells(7).Visible = False
            Else
                ViewState("Branch_Edit.dtContact") = dtContact
                GvContact.DataSource = dtContact
                GvContact.DataBind()
            End If

        Catch ex As Exception
            GvContact.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub
    Protected Sub gvContact_RowDeleting(ByVal sender As Object, ByVal e As GridViewDeleteEventArgs)
        Try
            Dim dtContact As New DataTable
            dtContact = ViewState("Branch_Edit.dtContact")

            dtContact.Rows.RemoveAt(e.RowIndex)

            If dtContact.Rows.Count = 0 Then
                dtContact.Rows.Add()

                ViewState("Branch_Edit.dtContact") = dtContact

                GvContact.DataSource = dtContact
                GvContact.DataBind()

                GvContact.Rows(0).Cells(6).Visible = False
                GvContact.Rows(0).Cells(7).Visible = False
            Else
                ViewState("Branch_Edit.dtContact") = dtContact

                GvContact.DataSource = dtContact
                GvContact.DataBind()
                GvContact.Rows(0).Cells(6).Visible = False
                GvContact.Rows(0).Cells(7).Visible = False
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub GvContact_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GvContact.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then
                Dim strScript As String = ""
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvContact_RowCommand(ByVal sender As Object, ByVal e As GridViewCommandEventArgs)
        Try
            If e.CommandName.Equals("AddNew") Then
                Dim txtName As TextBox = GvContact.FooterRow.FindControl("txtName")


                If String.IsNullOrEmpty(txtnamecontact.Text) Then
                    Throw New Exception("Invalid Data. Phone Must Be Filled In.")
                End If

                Dim dtContact As New DataTable
                dtContact = ViewState("Branch_Edit.dtContact")


                If Not String.IsNullOrEmpty(dtContact.Rows(0).Item(0).ToString) Then
                    dtContact.Rows.Add()
                Else
                    GvContact.Rows(0).Cells(6).Visible = True
                    GvContact.Rows(0).Cells(7).Visible = True
                End If
                dtContact.Rows(dtContact.Rows.Count - 1).Item("Fk_MsEmployee") = hfName.Value
                dtContact.Rows(dtContact.Rows.Count - 1).Item("EmployeeName") = txtnamecontact.Text
                'dtContact.Rows(dtContact.Rows.Count - 1).Item("Phone") = txtphone.Text
                'dtContact.Rows(dtContact.Rows.Count - 1).Item("Fax") = txtfax.Text
                dtContact.Rows(dtContact.Rows.Count - 1).Item("Mobile") = txtmobile.Text
                dtContact.Rows(dtContact.Rows.Count - 1).Item("Email") = txtemail.Text

                ViewState("Branch_Edit.dtContact") = dtContact

                GvContact.DataSource = dtContact
                GvContact.DataBind()
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnAddDetail_Click(sender As Object, e As EventArgs) Handles btnAddDetail.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtbank.Text) Then
                strErrorMessage += "Bank Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtno.Text) Then
                strErrorMessage += "Account No Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtCoa.Text) Then
                strErrorMessage += "COA Must Be Selected.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtAccount As New DataTable
            dtAccount = ViewState("Branch_Edit.dtAccount")

            For i As Integer = 0 To dtAccount.Rows.Count - 1
                If dtAccount.Rows(i).Item("AccountNo").ToString = txtno.Text Then
                    If dtAccount.Rows(i).Item("BankName").ToString = txtbank.Text Then
                        If dtAccount.Rows(i).Item("COAName").ToString = txtCoa.Text Then
                        End If
                    End If
                    Throw New Exception(strErrorMessage)
                End If
            Next


            For i As Integer = 0 To dtAccount.Rows.Count - 1
                If txtCoa.Text = dtAccount.Rows(i).Item("COAName").ToString Then
                    Throw New Exception("COA Already Selected.")
                End If
            Next

            Dim dr As DataRow
            dr = dtAccount.NewRow()
            dr("AccountNo") = txtno.Text
            dr("BankName") = txtbank.Text
            dr("Fk_MsBank") = hfBank.Value
            dr("COAName") = txtCoa.Text
            dr("Fk_MsCOA") = hfCoa.Value
            dtAccount.Rows.Add(dr)

            txtno.Text = ""
            txtbank.Text = ""
            txtCoa.Text = ""
            If String.IsNullOrEmpty(dtAccount.Rows(0).Item(0).ToString) Then
                dtAccount.Rows.RemoveAt(0)
            End If
            ViewState("Branch_Edit.dtAccount") = dtAccount
            gvAccNo.DataSource = dtAccount
            gvAccNo.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnAddBranch1_Click(sender As Object, e As EventArgs) Handles btnAddBranch1.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtnamecontact.Text) Then
                strErrorMessage += "Name Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtMobile.Text) Then
                strErrorMessage += "Mobile Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtEMail.Text) Then
                strErrorMessage += "Email Must Be Filled In.<br />"
            ElseIf Not EmailAddressCheck(txtEMail.Text) Then
                strErrorMessage += "Email Not Valid.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtContact As New DataTable
            dtContact = ViewState("Branch_Edit.dtContact")

            For i As Integer = 0 To dtContact.Rows.Count - 1
                If dtContact.Rows(i).Item("EmployeeName").ToString = txtnamecontact.Text Then
                    'If dtContact.Rows(i).Item("Fk_MsEmployee").ToString = hfName.Value Then
                    'If dtContact.Rows(i).Item("Phone").ToString = txtphone.Text Then
                    '    If dtContact.Rows(i).Item("Fax").ToString = txtfax.Text Then
                    If dtContact.Rows(i).Item("Mobile").ToString = txtMobile.Text Then
                                If dtContact.Rows(i).Item("Email").ToString = txtEMail.Text Then
                                End If
                                Throw New Exception(strErrorMessage)
                            End If
                        End If
                '    End If
                'End If
                'End If
            Next
            For i As Integer = 0 To dtContact.Rows.Count - 1
                If txtnamecontact.Text = dtContact.Rows(i).Item("EmployeeName").ToString Then
                    Throw New Exception("Contact Name Already Selected.")
                End If
            Next
            Dim dr As DataRow
            dr = dtContact.NewRow()
            dr("Fk_MsEmployee") = hfName.Value
            dr("EmployeeName") = txtnamecontact.Text
            'dr("Phone") = txtphone.Text
            'dr("Fax") = txtfax.Text
            dr("Mobile") = txtMobile.Text
            dr("Email") = txtEMail.Text
            dtContact.Rows.Add(dr)

            txtnamecontact.Text = ""
            'txtphone.Text = ""
            'txtfax.Text = ""
            txtMobile.Text = ""
            txtEMail.Text = ""
            If String.IsNullOrEmpty(dtContact.Rows(0).Item(0).ToString) Then
                dtContact.Rows.RemoveAt(0)
            End If
            ViewState("Branch_Edit.dtContact") = dtContact
            GvContact.DataSource = dtContact
            GvContact.DataBind()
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
End Class