Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient
Public Class PettyCash_Add
    Inherits System.Web.UI.Page

    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            lblJudul.Text = "New"
                            'GetCreatorDetail()
                            txtCreateDate.Text = DateTime.Now.ToString("dd-MMM-yyyy")
                            GetLoanPurpose()
                            GetPreviousLoan()
                            ViewState("PaymentDetail") = ""
                            Dim cAuditTrail As New ClsCashBond
                            cAuditTrail.PICByCashBond = Session("UserPK")
                            cAuditTrail.PICDateCashBond = Date.Now
                            cAuditTrail.PageCashBond = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionCashBond = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailCashBond(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            btnUpdate.Visible = False
                            btnDelete.Visible = False
                            If Session("PettyCash").ToString() = "Edit" Then
                                getdata()
                                GetPreviousLoan()
                                Edit()
                            End If
                            If Session("PettyCash").ToString() = "Delete" Then
                                getdata()
                                GetPreviousLoan()
                                Delete()
                            End If
                            If Session("PettyCash").ToString() = "View" Then
                                getdata()
                                GetPreviousLoan()
                                View()
                                getDataDetailApproval()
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

    Protected Sub btnCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        Response.Redirect("PettyCash_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        'Try
        '    strErrorMessage = ""
        '    If String.IsNullOrEmpty(txtBranchCode.Text) Then
        '        strErrorMessage += "Branch Code Must Be Filled In.<br />"
        '    End If
        '    If String.IsNullOrEmpty(txtBranchName.Text) Then
        '        strErrorMessage += "Branch Name Must Be Filled In.<br />"
        '    End If
        '    If String.IsNullOrEmpty(txtAddress.Text) Then
        '        strErrorMessage += "Address Must Be Filled In. <br />"
        '    End If
        '    If String.IsNullOrEmpty(rbHeadOffice.SelectedItem.Value) Then
        '        strErrorMessage += "Head Office Selected In. <br />"
        '    End If
        '    If String.IsNullOrEmpty(RbPlant.SelectedItem.Value) Then
        '        strErrorMessage += "Plant Selected In. <br />"
        '    End If
        '    If Not String.IsNullOrEmpty(strErrorMessage) Then
        '        Throw New Exception(strErrorMessage)
        '    End If

        '    Dim cBranch As New clsBranch
        '    cBranch.BranchCode = txtBranchCode.Text
        '    cBranch.BranchName = txtBranchName.Text
        '    cBranch.Address = txtAddress.Text
        '    cBranch.Village = txtvillage.Text
        '    cBranch.SubDistrik = txtsubdistrict.Text
        '    cBranch.City = txtcity.Text
        '    cBranch.ZipCode = txtzipcode.Text
        '    cBranch.Description = txtDescription.Text.Replace(Environment.NewLine, "[newline]")
        '    cBranch.HeadOffice = rbHeadOffice.SelectedValue
        '    cBranch.Plant = RbPlant.SelectedValue
        '    cBranch.FkBank = hfBank.Value
        '    cBranch.FkEmployee = hfName.Value
        '    cBranch.PICBy = Session("UserPK")
        '    cBranch.PICDate = Date.Now
        '    cBranch.dtDetailbranch = ViewState("Header")
        '    cBranch.dtAccount = ViewState("Details")
        '    cBranch.dtContact = ViewState("Detail")
        '    If cBranch.CheckBranch(strErrorMessage) Then
        '        If cBranch.Result = 0 Then
        '            If cBranch.CreateBranch(strErrorMessage) Then
        '                Dim cAuditTrail As New clsBranch
        '                cAuditTrail.Type = "Create New"
        '                cAuditTrail.PICBy = Session("UserPK")
        '                cAuditTrail.PICDate = Date.Now
        '                cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
        '                cAuditTrail.Description = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtBranchCode.Text
        '                If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
        '                    Throw New Exception(strErrorMessage)
        '                End If

        '                Response.Redirect("Branch_View.aspx")
        '            Else
        '                Throw New Exception(strErrorMessage)
        '            End If
        '        Else
        '            Throw New Exception("Branch Code Already Exist. Please Insert Different Branch Code.")
        '        End If
        '    Else
        '        Throw New Exception(strErrorMessage)
        '    End If
        'Catch ex As Exception
        '    cvErrorMessage.IsValid = False
        '    cvErrorMessage.ErrorMessage = ex.Message
        'End Try
    End Sub
    Private Sub getDataDetailApproval()
        Try
            Dim cApprovalSchema As New ClsApprovalSchema
            cApprovalSchema.PkIdTransaksi = Convert.ToInt64(Session("PkCashBond"))
            cApprovalSchema.TransTableName = "Tr_PettyCash"
            Dim dsDataDetail As New DataSet
            If cApprovalSchema.RetrieveApprovalStatusDetail(dsDataDetail, strErrorMessage) Then
                Dim dtApproval As DataTable = dsDataDetail.Tables(0)
                gvApproval.DataSource = dtApproval
                gvApproval.DataBind()
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub

    Private Sub GetLoanPurpose()

        Try
            Dim conGetLoanPurpose As New SqlConnection(ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString)
            Dim cmdGetLoanPurpose As New SqlCommand("EXEC HRD_GetLoanPurpose", conGetLoanPurpose)
            Dim sdaGetLoanPurpose As New SqlDataAdapter(cmdGetLoanPurpose)
            Dim dtGetLoanPurpose As New DataTable()
            sdaGetLoanPurpose.Fill(dtGetLoanPurpose)
            ddPurposeLoan.DataSource = dtGetLoanPurpose
            ddPurposeLoan.DataTextField = "LoanPurpose"
            ddPurposeLoan.DataValueField = "LoanPurpose"
            ddPurposeLoan.DataBind()
            conGetLoanPurpose.Close()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub

    'Private Sub GetCreatorDetail()

    '    Try
    '        Dim conGetPos As New SqlConnection(ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString)
    '        Dim cmdGetPos As New SqlCommand
    '        Dim Username As String = Session("Username")
    '        cmdGetPos.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = Username
    '        cmdGetPos.CommandType = CommandType.Text
    '        cmdGetPos.CommandText = "EXEC HRD_CreatorDetailByUsername @Username"
    '        cmdGetPos.Connection = conGetPos
    '        Dim sdaGetPos As New SqlDataAdapter(cmdGetPos)
    '        Dim dtGetPos As New DataTable()
    '        sdaGetPos.Fill(dtGetPos)
    '        hfFkEmp.Value = dtGetPos.Rows(0)("FkEmp").ToString()
    '        txtCreatorNIK.Text = dtGetPos.Rows(0)("EmpCode").ToString()
    '        txtCreatorName.Text = dtGetPos.Rows(0)("EmpName").ToString()
    '        txtCreatorDept.Text = dtGetPos.Rows(0)("DepartmentName").ToString()
    '        txtCreatorPosition.Text = dtGetPos.Rows(0)("PositionName").ToString()
    '        conGetPos.Close()

    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try

    'End Sub

    Protected Sub txtLoanNeeded_TextChanged(sender As Object, e As EventArgs) Handles txtLoanNeeded.TextChanged
        Try
            'rfvLoanNeeded.Validate()
            'If rfvLoanNeeded.IsValid Then
            '    revLoanNeeded.Validate()
            '    If revLoanNeeded.IsValid Then
            '        rfvMonthRequested.Validate()
            '        If rfvMonthRequested.IsValid Then
            '            revMonthRequested.Validate()
            '            If revMonthRequested.IsValid Then
            '                rvMonthRequested.Validate()
            '                If rvMonthRequested.IsValid Then
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtLoanNeeded.Text) Then
                strErrorMessage += "Loan Needed Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtMonthRequested.Text) Then
                strErrorMessage += "Term of Payment Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            getloanneeded()

            Dim strConnString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
            If Session("CashLoan") = "Edit" Then
                Using con As New SqlConnection(strConnString)
                    Using cmd As New SqlCommand()
                        cmd.CommandText = "exec HRD_CalculateCashBond " + "'" + DateTime.Now + "'" + ", " + txtLoanNeeded.Text + ", " + txtMonthRequested.Text
                        cmd.Connection = con
                        con.Open()
                        GvCashBond.DataSource = Nothing
                        GvCashBond.DataBind()
                        GvCashBond.DataSource = cmd.ExecuteReader()
                        GvCashBond.DataBind()

                        Dim PaymentDetail As New DataTable
                        PaymentDetail.Columns.Add("FkEmpLoan", GetType(Double))
                        PaymentDetail.Columns.Add("PaymentDate", GetType(Date))
                        PaymentDetail.Columns.Add("PayAmount", GetType(Decimal))
                        For Each row As GridViewRow In GvCashBond.Rows
                            Dim FkEmpLoan As Double = 0
                            Dim PaymentDate As String = Date.Parse(row.Cells(1).Text)
                            Dim PayAmount As Integer = Decimal.Parse(row.Cells(2).Text)
                            PaymentDetail.Rows.Add(FkEmpLoan, PaymentDate, PayAmount)
                        Next
                        ViewState("PaymentDetail") = PaymentDetail

                        con.Close()
                    End Using
                End Using
            Else
                Using con As New SqlConnection(strConnString)
                    Using cmd As New SqlCommand()
                        cmd.CommandText = "exec HRD_CalculateCashBond " + "'" + txtCreateDate.Text + "'" + ", " + txtLoanNeeded.Text + ", " + txtMonthRequested.Text
                        cmd.Connection = con
                        con.Open()
                        GvCashBond.DataSource = Nothing
                        GvCashBond.DataBind()
                        GvCashBond.DataSource = cmd.ExecuteReader()
                        GvCashBond.DataBind()

                        Dim PaymentDetail As New DataTable
                        PaymentDetail.Columns.Add("FkEmpLoan", GetType(Double))
                        PaymentDetail.Columns.Add("PaymentDate", GetType(Date))
                        PaymentDetail.Columns.Add("PayAmount", GetType(Decimal))
                        For Each row As GridViewRow In GvCashBond.Rows
                            Dim FkEmpLoan As Double = 0
                            Dim PaymentDate As String = Date.Parse(row.Cells(1).Text)
                            Dim PayAmount As Integer = Decimal.Parse(row.Cells(2).Text)
                            PaymentDetail.Rows.Add(FkEmpLoan, PaymentDate, PayAmount)
                        Next
                        ViewState("PaymentDetail") = PaymentDetail

                        con.Close()
                    End Using
                End Using
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

        '                Else
        'GvCashBond.DataSource = Nothing
        'GvCashBond.DataBind()
        'rvMonthRequested.ErrorMessage = "Must be between 1 - 10 months"
        '                End If

        '            Else
        'GvCashBond.DataSource = Nothing
        'GvCashBond.DataBind()
        'revMonthRequested.ErrorMessage = "Requested Month(s) must be number"
        '            End If

        '        Else
        'GvCashBond.DataSource = Nothing
        'GvCashBond.DataBind()
        'rfvMonthRequested.ErrorMessage = "Requested Month(s) must be filled"
        '        End If

        '    Else
        'GvCashBond.DataSource = Nothing
        'GvCashBond.DataBind()
        'revLoanNeeded.ErrorMessage = "Loan Needed must be number"
        '    End If

        'Else
        'GvCashBond.DataSource = Nothing
        'GvCashBond.DataBind()
        'rfvLoanNeeded.ErrorMessage = "Loan Needed must be filled"
        'End If
    End Sub
    Private Sub getloanneeded()
        Try

            'Dim bool_value As Boolean

            'Dim d_value As Double = 0


            'Double.TryParse(txtLoanNeeded.Text, bool_value)

            'If bool_value Then
            '    d_value = Double.Parse(txtLoanNeeded.Text)
            '    txtLoanNeeded.Text = FormatNumber(txtLoanNeeded.Text, 0)
            'Else
            '    txtLoanNeeded.Text = "0"
            'End If

            'txtLoanNeeded.Text = FormatNumber(txtLoanNeeded.Text, 0)


        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub txtMonthRequested_TextChanged(sender As Object, e As EventArgs) Handles txtMonthRequested.TextChanged
        Try
            'rfvLoanNeeded.Validate()
            'If rfvLoanNeeded.IsValid Then
            '    revLoanNeeded.Validate()
            '    If revLoanNeeded.IsValid Then
            '        rfvMonthRequested.Validate()
            '        If rfvMonthRequested.IsValid Then
            '            revMonthRequested.Validate()
            '            If revMonthRequested.IsValid Then
            '                rvMonthRequested.Validate()
            '                If rvMonthRequested.IsValid Then

            strErrorMessage = ""
            If String.IsNullOrEmpty(txtLoanNeeded.Text) Then
                strErrorMessage += "Loan Needed Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtMonthRequested.Text) Then
                strErrorMessage += "Term of Payment Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If


            Dim strConnString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
            If Session("CashLoan") = "Edit" Then
                Using con As New SqlConnection(strConnString)
                    Using cmd As New SqlCommand()
                        cmd.CommandText = "exec HRD_CalculateCashBond " + "'" + DateTime.Now + "'" + ", " + txtLoanNeeded.Text + ", " + txtMonthRequested.Text
                        cmd.Connection = con
                        con.Open()
                        GvCashBond.DataSource = Nothing
                        GvCashBond.DataBind()
                        GvCashBond.DataSource = cmd.ExecuteReader()
                        GvCashBond.DataBind()

                        Dim PaymentDetail As New DataTable
                        PaymentDetail.Columns.Add("FkEmpLoan", GetType(Double))
                        PaymentDetail.Columns.Add("PaymentDate", GetType(Date))
                        PaymentDetail.Columns.Add("PayAmount", GetType(Decimal))
                        For Each row As GridViewRow In GvCashBond.Rows
                            Dim FkEmpLoan As Double = 0
                            Dim PaymentDate As String = Date.Parse(row.Cells(1).Text)
                            Dim PayAmount As Integer = Decimal.Parse(row.Cells(2).Text)
                            PaymentDetail.Rows.Add(FkEmpLoan, PaymentDate, PayAmount)
                        Next
                        ViewState("PaymentDetail") = PaymentDetail

                        con.Close()
                    End Using
                End Using
            Else
                Using con As New SqlConnection(strConnString)
                    Using cmd As New SqlCommand()
                        cmd.CommandText = "exec HRD_CalculateCashBond " + "'" + txtCreateDate.Text + "'" + ", " + txtLoanNeeded.Text + ", " + txtMonthRequested.Text
                        cmd.Connection = con
                        con.Open()
                        GvCashBond.DataSource = Nothing
                        GvCashBond.DataBind()
                        GvCashBond.DataSource = cmd.ExecuteReader()
                        GvCashBond.DataBind()

                        Dim PaymentDetail As New DataTable
                        PaymentDetail.Columns.Add("FkEmpLoan", GetType(Double))
                        PaymentDetail.Columns.Add("PaymentDate", GetType(Date))
                        PaymentDetail.Columns.Add("PayAmount", GetType(Decimal))
                        For Each row As GridViewRow In GvCashBond.Rows
                            Dim FkEmpLoan As Double = 0
                            Dim PaymentDate As String = Date.Parse(row.Cells(1).Text)
                            Dim PayAmount As Integer = Decimal.Parse(row.Cells(2).Text)
                            PaymentDetail.Rows.Add(FkEmpLoan, PaymentDate, PayAmount)
                        Next
                        ViewState("PaymentDetail") = PaymentDetail

                        con.Close()
                    End Using
                End Using
            End If
            txtLoanNeeded.Text = FormatNumber(txtLoanNeeded.Text, 0)
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

        '                Else
        'GvCashBond.DataSource = Nothing
        'GvCashBond.DataBind()
        'rvMonthRequested.ErrorMessage = "Must be between 1 - 10 months"
        '                End If

        '            Else
        'GvCashBond.DataSource = Nothing
        'GvCashBond.DataBind()
        'revMonthRequested.ErrorMessage = "Requested Month(s) must be number"
        '            End If

        '        Else
        'GvCashBond.DataSource = Nothing
        'GvCashBond.DataBind()
        'rfvMonthRequested.ErrorMessage = "Requested Month(s) must be filled"
        '        End If

        '    Else
        'GvCashBond.DataSource = Nothing
        'GvCashBond.DataBind()
        'revLoanNeeded.ErrorMessage = "Loan Needed must be number"
        '    End If

        'Else
        'GvCashBond.DataSource = Nothing
        'GvCashBond.DataBind()
        'rfvLoanNeeded.ErrorMessage = "Loan Needed must be filled"
        'End If
    End Sub
    Private Sub getdata()

        Try
            Dim cTrHRDCashBond As New ClsCashBond
            cTrHRDCashBond.PkCashBond = Session("PkCashBond").ToString
            Dim Pk As Int64 = Session("PkCashBond")

            '---------- HEADER ----------
            cTrHRDCashBond.RetrieveCashBonds(strErrorMessage)
            txtCashBondNo.Text = cTrHRDCashBond.Code
            txtCreateDate.Text = cTrHRDCashBond.CreatorDate.ToString("dd-MMM-yyyy")
            txtCreatorNIK.Text = cTrHRDCashBond.CreatorBy
            txtCreatorName.Text = cTrHRDCashBond.NameCashLoan
            txtCreatorDept.Text = cTrHRDCashBond.CreatorDept
            txtCreatorPosition.Text = cTrHRDCashBond.CreatorPosition
            ddPurposeLoan.SelectedValue = cTrHRDCashBond.LoanPurpose
            txtPrevLoan.Text = cTrHRDCashBond.PreviousLoan
            txtLoanNeeded.Text = cTrHRDCashBond.LoanNeeded
            txtMonthRequested.Text = cTrHRDCashBond.LoanMonth

            '---------- DETAIL ----------
            Try
                Dim strConnString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Using con As New SqlConnection(strConnString)
                    Using cmd As New SqlCommand()
                        cmd.Parameters.Add("@Pk", SqlDbType.VarChar, 50).Value = cTrHRDCashBond.PkCashBond
                        cmd.CommandType = CommandType.Text
                        cmd.CommandText = "exec HRD_CashBond_RetrieveByPk_Detail @Pk"
                        cmd.Connection = con
                        con.Open()
                        GvCashBond.DataSource = Nothing
                        GvCashBond.DataBind()
                        GvCashBond.DataSource = cmd.ExecuteReader()
                        GvCashBond.DataBind()
                        con.Close()
                    End Using
                End Using

            Catch ex As Exception
                cvErrorMessage.IsValid = False
                cvErrorMessage.ErrorMessage = ex.Message
            End Try

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub

    Private Sub Edit()
        ddPurposeLoan.Enabled = True
        txtLoanNeeded.Enabled = True
        txtMonthRequested.Enabled = True
        lblJudul.Text = "Edit"

        btnSave.Visible = False
        btnUpdate.Visible = True
        btnDelete.Visible = False
    End Sub

    Private Sub View()
        ddPurposeLoan.Enabled = False
        txtLoanNeeded.Enabled = False
        txtMonthRequested.Enabled = False
        lblJudul.Text = "View"

        UpdatePanelApprovalDetail.Visible = True

        btnSave.Visible = False
        btnUpdate.Visible = False
        btnDelete.Visible = False
    End Sub

    Private Sub Delete()
        ddPurposeLoan.Enabled = False
        txtLoanNeeded.Enabled = False
        txtMonthRequested.Enabled = False
        lblJudul.Text = "Delete"

        btnSave.Visible = False
        btnUpdate.Visible = False
        btnDelete.Visible = True
    End Sub
    Private Sub GetPreviousLoan()

        Try
            Dim conGetPos As New SqlConnection(ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString)
            Dim cmdGetPos As New SqlCommand
            Dim Username As String = Session("Username")
            cmdGetPos.Parameters.Add("@FkEmp", SqlDbType.VarChar, 50).Value = hfFkEmp.Value
            cmdGetPos.CommandType = CommandType.Text
            cmdGetPos.CommandText = "EXEC HRD_CashBond_GetPreviousLoan @FkEmp"
            cmdGetPos.Connection = conGetPos
            Dim sdaGetPos As New SqlDataAdapter(cmdGetPos)
            Dim dtGetPos As New DataTable()
            sdaGetPos.Fill(dtGetPos)
            txtPrevLoan.Text = dtGetPos.Rows(0)("LoanNeeded").ToString()
            conGetPos.Close()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub

    Private Sub gvApproval_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvApproval.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.DataRow Then
                If e.Row.Cells(5).Text = "1" Then
                    e.Row.Cells(5).Text = "In Approval"
                ElseIf e.Row.Cells(5).Text = "2" Then
                    e.Row.Cells(5).Text = "Reject"
                ElseIf e.Row.Cells(5).Text = "3" Then
                    e.Row.Cells(5).Text = "Approve"
                ElseIf e.Row.Cells(5).Text = "4" Then
                    e.Row.Cells(5).Text = "Pending"
                Else
                    e.Row.Cells(5).Text = "Full Approve"
                End If
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click

    End Sub

    Protected Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click

    End Sub
End Class