Imports ClsMaxfoss
Imports System.IO
Imports System.Data
Public Class Plant_Add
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

                            btnBrowseName.Attributes.Add("onclick", "javascript:return OpenPopupEmployeePlant('" & hfName.ClientID & "','" & txtnamecontact.ClientID & "','" & txtMobile.ClientID & "','" & txtEMail.ClientID & "')")
                            txtnamecontact.Attributes.Add("readonly", "readonly")
                            txtMobile.Attributes.Add("readonly", "readonly")
                            txtEMail.Attributes.Add("readonly", "readonly")

                            btnBrowseCOA.Attributes.Add("onclick", "javascript:return OpenPopupCOAPlant('" & hfCOA.ClientID & "','" & txtcoa.ClientID & "')")
                            txtcoa.Attributes.Add("readonly", "readonly")

                            Dim cAuditTrail As New clsBranch
                            cAuditTrail.PICBy = Session("UserPK")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                            cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            'Account'
                            Dim dtSource As DataTable = New DataTable()

                            dtSource.Columns.Add("Fk_MsBank")
                            dtSource.Columns.Add("AccountNo")
                            dtSource.Columns.Add("Fk_MsCOA")

                            Dim dr As DataRow
                            dr = dtSource.NewRow()

                            dr("Fk_MsBank") = ""
                            dr("AccountNo") = ""
                            dr("Fk_MsCOA") = ""

                            dtSource.Rows.Add(dr)

                            ViewState("dtAccount") = dtSource

                            gvAccNo.DataSource = dtSource
                            gvAccNo.DataBind()
                            gvAccNo.Rows(0).Cells(4).Visible = False
                            gvAccNo.Rows(0).Cells(5).Visible = False
                            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                                dtSource.Rows.RemoveAt(0)
                            End If

                            'Contact'
                            Dim dtSource1 As DataTable = New DataTable()
                            dtSource1.Columns.Add("Fk_MsEmployee")
                            'dtSource1.Columns.Add("Phone")
                            'dtSource1.Columns.Add("Fax")
                            dtSource1.Columns.Add("Mobile")
                            dtSource1.Columns.Add("Email")

                            Dim dr1 As DataRow
                            dr1 = dtSource1.NewRow()
                            dr1("Fk_MsEmployee") = ""
                            'dr1("Phone") = ""
                            'dr1("Fax") = ""
                            dr1("Mobile") = ""
                            dr1("Email") = ""

                            dtSource1.Rows.Add(dr1)

                            ViewState("dtContact") = dtSource1

                            GvContact.DataSource = dtSource1
                            gvContact.DataBind()
                            GvContact.Rows(0).Cells(4).Visible = False
                            GvContact.Rows(0).Cells(5).Visible = False
                            If String.IsNullOrEmpty(dtSource1.Rows(0).Item(0).ToString) Then
                                dtSource1.Rows.RemoveAt(0)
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
        Response.Redirect("Plant_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtBranchCode.Text) Then
                strErrorMessage += "Branch Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtBranchName.Text) Then
                strErrorMessage += "Branch Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtAddress.Text) Then
                strErrorMessage += "Address Must Be Filled In. <br />"
            End If

            Dim dtHeader As New DataTable

            dtHeader = ViewState("dtAccount")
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

            dtHeader1 = ViewState("dtContact")
            GvContact.DataSource = dtHeader1

            If dtHeader1.Rows.Count > 0 Then
                For i As Integer = 0 To dtHeader1.Rows.Count - 1
                    'Dim Account As String = String.Empty
                    Dim Contact As String = String.Empty


                    If Not DBNull.Value.Equals(dtHeader1.Rows(i).Item("Fk_MsEmployee").ToString) Then
                        Contact = dtHeader1.Rows(i).Item("Fk_MsEmployee").ToString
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
            cBranch.BranchCode = txtBranchCode.Text
            cBranch.BranchName = txtBranchName.Text
            cBranch.Address = txtAddress.Text
            cBranch.Village = txtvillage.Text
            cBranch.SubDistrik = txtsubdistrict.Text
            cBranch.City = txtcity.Text
            cBranch.ZipCode = txtzipcode.Text
            cBranch.Fax = txtfax.Text
            cBranch.Phone = txtphone.Text
            cBranch.Description = txtDescription.Text.Replace(Environment.NewLine, "[newline]")
            cBranch.HeadOffice = rbHeadOffice.SelectedValue
            cBranch.FkBank = hfBank.Value
            cBranch.FkEmployee = hfName.Value
            cBranch.FkCoa = hfCOA.Value
            cBranch.PICBy = Session("UserPK")
            cBranch.PICDate = Date.Now
            cBranch.dtDetailbranch = ViewState("Header")
            cBranch.dtAccount = ViewState("dtAccount")
            cBranch.dtContact = ViewState("dtContact")
            If cBranch.CheckBranch(strErrorMessage) Then
                If cBranch.Result = 0 Then
                    If cBranch.CreateBranch(strErrorMessage) Then
                        Dim cAuditTrail As New clsBranch
                        cAuditTrail.Type = "Create New"
                        cAuditTrail.PICBy = Session("UserPK")
                        cAuditTrail.PICDate = Date.Now
                        cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                        cAuditTrail.Description = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtBranchCode.Text
                        If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("Plant_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Plant Code Already Exist. Please Insert Different Plant Code.")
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
            Dim RefNo As String = dtHeader.Rows(e.RowIndex).Item("AccountNo")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("dtAccount") = dtHeader

                gvAccNo.DataSource = dtHeader
                gvAccNo.DataBind()
                gvAccNo.Rows(0).Cells(4).Visible = False
                gvAccNo.Rows(0).Cells(5).Visible = False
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
            Dim RefNo1 As Label = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("lblbbranch")
            Dim RefNo2 As Label = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("lblaccno")
            Dim RefNo3 As Label = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("lblcoa")
            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("Fk_MsBank") = RefNo1.Text) And (dtHeader.Rows(i).Item("AccountNo") = RefNo2.Text) And (dtHeader.Rows(i).Item("Fk_MsCOA") = RefNo3.Text) Then
                        txtbank.Text = dtHeader.Rows(i).Item("Fk_MsBank")
                        txtnoacc.Text = dtHeader.Rows(i).Item("AccountNo")
                        txtcoa.Text = dtHeader.Rows(i).Item("Fk_MsCOA")
                        dtHeader.Rows.Remove(dtHeader.Rows(i))
                        Exit For
                    End If
                Next
            End If
            gvAccNo.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtHeader.NewRow()

                dr("Fk_MsBank") = ""
                dr("AccountNo") = ""
                dr("Fk_MsCOA") = ""
                dtHeader.Rows.Add(dr)

                ViewState("dtAccount") = dtHeader

                gvAccNo.DataSource = dtHeader
                gvAccNo.DataBind()
                gvAccNo.Rows(0).Cells(4).Visible = False
                gvAccNo.Rows(0).Cells(5).Visible = False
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
    Protected Sub GvContact_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles GvContact.RowDeleting
        Try
            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtContact")
            Dim RefNo As String = dtHeader.Rows(e.RowIndex).Item("Mobile")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("dtContact") = dtHeader

                GvContact.DataSource = dtHeader
                GvContact.DataBind()
                GvContact.Rows(0).Cells(4).Visible = False
                GvContact.Rows(0).Cells(5).Visible = False
            Else
                ViewState("dtContact") = dtHeader
                GvContact.DataSource = dtHeader
                GvContact.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub GvContact_RowEditing(ByVal sender As Object, ByVal e As GridViewEditEventArgs)
        Try
            GvContact.EditIndex = e.NewEditIndex
            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtContact")
            GvContact.DataSource = dtHeader
            GvContact.DataBind()
            Dim RefNo1 As Label = GvContact.Rows(GvContact.EditIndex).FindControl("lblNameBranch")
            Dim RefNo2 As Label = GvContact.Rows(GvContact.EditIndex).FindControl("lblMobile")
            ' Dim RefNo3 As Label = GvContact.Rows(GvContact.EditIndex).FindControl("lblFax")
            Dim RefNo4 As Label = GvContact.Rows(GvContact.EditIndex).FindControl("lblEmail")
            ' Dim RefNo5 As Label = GvContact.Rows(GvContact.EditIndex).FindControl("lblEmail")
            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("Fk_MsEmployee") = RefNo1.Text) And (dtHeader.Rows(i).Item("Mobile") = RefNo2.Text) And (dtHeader.Rows(i).Item("Email") = RefNo4.Text) Then
                        txtnamecontact.Text = dtHeader.Rows(i).Item("Fk_MsEmployee")
                        txtMobile.Text = dtHeader.Rows(i).Item("Mobile")
                        'TextBox2.Text = dtHeader.Rows(i).Item("Fax")
                        txtEMail.Text = dtHeader.Rows(i).Item("Email")
                        ' TextBox4.Text = dtHeader.Rows(i).Item("Email")
                        dtHeader.Rows.Remove(dtHeader.Rows(i))
                        Exit For
                    End If
                Next
            End If
            GvContact.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtHeader.NewRow()
                dr("Fk_MsEmployee") = ""
                dr("Mobile") = ""
                'dr("Fax") = ""
                dr("Email") = ""
                'dr("Email") = ""
                dtHeader.Rows.Add(dr)

                ViewState("dtContact") = dtHeader

                GvContact.DataSource = dtHeader
                GvContact.DataBind()
                GvContact.Rows(0).Cells(4).Visible = False
                GvContact.Rows(0).Cells(5).Visible = False
            Else
                ViewState("dtContact") = dtHeader
                GvContact.DataSource = dtHeader
                GvContact.DataBind()
            End If

        Catch ex As Exception
            GvContact.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub

    Protected Sub GvContact_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GvContact.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnAddBranch_Click(sender As Object, e As EventArgs) Handles btnAddBranch.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtbank.Text) Then
                strErrorMessage += "Bank Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtnoacc.Text) Then
                strErrorMessage += "Account No Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtcoa.Text) Then
                strErrorMessage += "COA Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtAccount")

            'For i As Integer = 0 To dtHeader.Rows.Count - 1
            '    If i <> txtcoa.Text = dtHeader.Rows(i).Item("Fk_MsCOA").ToString Then
            '        If txtcoa.Text = dtHeader.Rows(i).Item("Fk_MsCOA").ToString Then
            '            Throw New Exception("COA Already Selected.")
            '        End If
            '    End If
            'Next

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If dtHeader.Rows(i).Item("Fk_MsBank").ToString = txtbank.Text Then
                    If dtHeader.Rows(i).Item("AccountNo").ToString = txtnoacc.Text Then
                        If dtHeader.Rows(i).Item("Fk_MsCOA").ToString = txtcoa.Text Then
                            Throw New Exception(strErrorMessage)
                        End If
                    End If
                End If
            Next



            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If txtcoa.Text = dtHeader.Rows(i).Item("Fk_MsCOA").ToString Then
                    Throw New Exception("COA Already Selected.")
                End If
                If txtnoacc.Text = dtHeader.Rows(i).Item("AccountNo").ToString Then
                    Throw New Exception("Account No Already Exist.")
                End If
            Next

            Dim dr As DataRow
            dr = dtHeader.NewRow()
            dr("Fk_MsBank") = txtbank.Text
            dr("AccountNo") = txtnoacc.Text
            dr("Fk_MsCOA") = txtcoa.Text
            dtHeader.Rows.Add(dr)

            txtbank.Text = ""
            txtnoacc.Text = ""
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
            ElseIf Not EmailAddressCheck(txtemail.Text) Then
                strErrorMessage += "Email Not Valid.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtContact")

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If dtHeader.Rows(i).Item("Fk_MsEmployee").ToString = txtnamecontact.Text Then
                    If dtHeader.Rows(i).Item("Mobile").ToString = txtMobile.Text Then
                        'If dtHeader.Rows(i).Item("Fax").ToString = TextBox2.Text Then
                        If dtHeader.Rows(i).Item("Email").ToString = txtEMail.Text Then
                            'If dtHeader.Rows(i).Item("Email").ToString = TextBox4.Text Then
                        End If
                        Throw New Exception(strErrorMessage)
                    End If
                End If
                'End If
                'End If
            Next

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If txtnamecontact.Text = dtHeader.Rows(i).Item("Fk_MsEmployee").ToString Then
                    Throw New Exception("Contact Name Already Selected.")
                End If
            Next

            Dim dr As DataRow
            dr = dtHeader.NewRow()
            dr("Fk_MsEmployee") = txtnamecontact.Text
            dr("Mobile") = txtMobile.Text
            'dr("Fax") = TextBox2.Text
            dr("Email") = txtEMail.Text
            'dr("Email") = TextBox4.Text
            dtHeader.Rows.Add(dr)

            txtnamecontact.Text = ""
            txtMobile.Text = ""
            'TextBox2.Text = ""
            txtEMail.Text = ""
            'TextBox4.Text = ""
            If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
                dtHeader.Rows.RemoveAt(0)
            End If
            ViewState("dtContact") = dtHeader
            GvContact.DataSource = dtHeader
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