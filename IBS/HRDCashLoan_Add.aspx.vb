Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient
Public Class HRDCashLoan_Add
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
                            'btnBrowseCode.Attributes.Add("onclick", "javascript:return OpenPopupEmployeeNew('" & hfCode.ClientID & "','" & txtCode.ClientID & "','" & txtCreatorName.ClientID & "')")
                            'txtCode.Attributes.Add("readonly", "readonly")
                            'txtCreatorName.Attributes.Add("readonly", "readonly")

                            'BtnDept.Attributes.Add("onclick", "javascript:return OpenPopupDepartment('" & hfDept.ClientID & "','" & txtCreatorDept.ClientID & "')")
                            'txtCreatorDept.Attributes.Add("readonly", "readonly")

                            'btnPosition.Attributes.Add("onclick", "javascript:return OpenPopupPosition('" & hfPosition.ClientID & "','" & txtCreatorPosition.ClientID & "')")
                            'txtCreatorPosition.Attributes.Add("readonly", "readonly")

                            Dim cAuditTrail As New ClsCashBond
                            cAuditTrail.PICByCashBond = Session("UserPK")
                            cAuditTrail.PICDateCashBond = Date.Now
                            cAuditTrail.PageCashBond = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionCashBond = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailCashBond(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim Db As New Dba
                            Dim SecLoan As String
                            Dim SecLoanMonth As Date
                            Dim CheckUser As String

                            CheckUser = Db.SingleString("select Count(*) from Tr_HRDCashLoanHeader a inner join Tr_HRDCashLoanDetail b on a.PkCashBond = b.FkCashBond where a.isActive = 1 AND CreatorBy = " + "'" + Session("Username") + "'")
                            SecLoan = Db.SingleString("select count(*) from Tr_HRDCashLoanHeader a inner join Tr_HRDCashLoanDetail b on a.PkCashBond = b.FkCashBond where b.Paid = 0 and a.isActive = 1 and a.Creatorby =" + "'" + Session("Username") + "'")
                            If CheckUser <> 0 Then
                                SecLoanMonth = Db.SingleString("select dateadd(MONTH,2,PaymentDate) from Tr_HRDCashLoanDetail where PKCashBondDetail in (select top 1 PKCashBondDetail from Tr_HRDCashLoanDetail a inner join Tr_HRDCashLoanHeader b on a.FkCashBond = b.PkCashBond where b.isActive = 1 AND b.CreatorBy = " + "'" + Session("Username") + "'order by PaymentDate asc)")
                            Else
                                SecLoanMonth = Date.Now.ToString("dd-MMM-yyyy")
                            End If

                            Dim CEmployeeLoan As New clsHRD
                            CEmployeeLoan.PkEmployee = Session("FkEmp")

                            If CEmployeeLoan.RetrieveEmployeeByPK(strErrorMessage) Then
                                If CEmployeeLoan.EmpCashLoan < SecLoan And Date.Now.ToString("dd-MMM-yyyy") < SecLoanMonth Then
                                    ddPurposeLoan.Enabled = False
                                    txtLoanNeeded.Enabled = False
                                    cbDeductSalary.Enabled = False
                                    txtMonthRequested.Enabled = False
                                    btnSave.Visible = False
                                Else
                                    ddPurposeLoan.Enabled = True
                                    txtLoanNeeded.Enabled = True
                                    cbDeductSalary.Enabled = True
                                    txtMonthRequested.Enabled = True
                                    btnSave.Visible = True
                                End If
                            End If

                            'GetCreatorDetail()
                            'txtCreateDate.Text = Date.Now.ToString("dd-MMM-yyyy")
                            txtCode.Text = Session("EmpCode")
                            txtCreatorName.Text = Session("EmpName")
                            hfCode.Value = Session("FkEmp")
                            hfDept.Value = Session("PkDepartment")
                            txtCreatorDept.Text = Session("Department")
                            hfPosition.Value = Session("PkPosition")
                            txtCreatorPosition.Text = Session("Position")
                            'hfPlant.Value = Session("PkPlant")
                            'txtplant.Text = Session("Plant")

                            txtCreateDate.Text = DateTime.Now.ToString("dd-MMM-yyyy")
                            txtCreateDate.Attributes.Add("readonly", "readonly")
                            GetLoanPurpose()

                            GetPreviousLoan()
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
        Response.Redirect("HRDCashLoan_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            Dim cCounter As New ClsCounter
            'strErrorMessage = ""
            Dim Db As New Dba

            Dim CekLoan As String

            CekLoan = Db.SingleString("select isnull(sum(PayAmount),0) from Tr_CashLoanInstallment where Employee =" + "'" + Session("Username") + "'")

            CekLoan = FormatNumber(CekLoan, 0)

            'Dim CekLoanStr As String = txtLoanNeeded.Text
            'txtLoanNeeded.Text.Replace(",", String.Empty)

            If String.IsNullOrEmpty(txtLoanNeeded.Text) Then
                strErrorMessage += "Loan Needed Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtMonthRequested.Text) Then
                strErrorMessage += "Term of Payment Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCreatorPosition.Text) Then
                strErrorMessage += "Position Must Be Selected In.<br />"
            End If
            If String.IsNullOrEmpty(txtCreatorDept.Text) Then
                strErrorMessage += "Department Must Be Selected In.<br />"
            End If
            If String.IsNullOrEmpty(txtCode.Text) Then
                strErrorMessage += "Employee Must Be Selected In.<br />"
            End If
            If CekLoan <> txtLoanNeeded.Text Then
                strErrorMessage += "Installment Must Be Matching with Loan Needed .<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim strCode As String
            cCounter.ModuleCounter = "Cash Loan"
            cCounter.FkPlant = "0"

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim cTrHRDCashBond As New ClsCashBond

            '---------- HEADER ----------       
            cTrHRDCashBond.Code = strCode
            cTrHRDCashBond.DateCashLoan = txtCreateDate.Text
            cTrHRDCashBond.FkCreatorEmp = hfCode.Value
            cTrHRDCashBond.NikCashLoan = txtCode.Text
            cTrHRDCashBond.NameCashLoan = txtCreatorName.Text
            cTrHRDCashBond.FkCreatorDept = hfDept.Value
            cTrHRDCashBond.FkCreatorPosition = hfPosition.Value
            cTrHRDCashBond.PICByCashBond = Session("UserPK")
            'cTrHRDCashBond.FkPlant = Session("PkDepartment")
            cTrHRDCashBond.PICPosition = Session("PkPosition")
            'cTrHRDCashBond.PICDateCashBond = Date.Now
            cTrHRDCashBond.LoanPurpose = ddPurposeLoan.SelectedValue
            cTrHRDCashBond.LoanNeeded = txtLoanNeeded.Text
            cTrHRDCashBond.PreviousLoan = txtPrevLoan.Text
            cTrHRDCashBond.LoanMonth = txtMonthRequested.Text
            cTrHRDCashBond.DeductSalary = cbDeductSalary.Checked
            cTrHRDCashBond.IsFullPaid = False
            cTrHRDCashBond.dtCashBond = ViewState("PaymentDetail")

            ' ''---------- DETAIL ----------
            ''cTrHRDCashBond.PaymentDetail = ViewState("PaymentDetail")
            ''Dim PaymentDetail As New DataTable
            ' ''PaymentDetail.Columns.Add("FkEmpLoan", GetType(Double))
            ''PaymentDetail.Columns.Add("PaymentDate", GetType(String))
            ''PaymentDetail.Columns.Add("PayAmount", GetType(Integer))
            ''For Each row As GridViewRow In gvCashBond.Rows
            ''    ' Dim FkEmpLoan As Double = 0
            ''    Dim PaymentDate As String = DateTime.Now.ToString("dd-MMM-yyyy")
            ''    Dim PayAmount As Integer = FormatNumber(0, 2)
            ''    PaymentDetail.Rows.Add(PaymentDate, PayAmount)
            ''Next

            ''For i As Integer = 0 To cTrHRDCashBond.PaymentDetail.Rows.Count - 1

            ''    Dim PaymentDate As Date
            ''    Dim PayAmount As String = String.Empty

            ''    If Not DBNull.Value.Equals(cTrHRDCashBond.PaymentDetail.Rows(i).Item("PaymentDate")) Then
            ''        PaymentDate = cTrHRDCashBond.PaymentDetail.Rows(i).Item("PaymentDate")
            ''    End If

            ''    If Not DBNull.Value.Equals(cTrHRDCashBond.PaymentDetail.Rows(i).Item("PayAmount")) Then
            ''        PayAmount = cTrHRDCashBond.PaymentDetail.Rows(i).Item("PayAmount")
            ''    End If

            ''Next
            ' If cTrHRDCashBond.CheckCashLoan(strErrorMessage) > txtLoanNeeded.Text Then
            'If cTrHRDCashBond.CheckCashLoan(strErrorMessage) Then
            If cTrHRDCashBond.CheckCashLoan_LastCheck(strErrorMessage) Then
                If cTrHRDCashBond.ResultCashBond = 0 Then
                    If cTrHRDCashBond.CreateCashBond(strErrorMessage) Then

                        Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                        Dim con2 As New SqlConnection(constr2)
                        Dim cmd2 As New SqlCommand
                        con2.Open()
                        cmd2.CommandType = CommandType.Text
                        cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Cash Loan' and Fk_Plant = 0 "
                        cmd2.Connection = con2
                        cmd2.ExecuteNonQuery()
                        con2.Close()


                        'And cTrHRDCashBond.CreateCashBondDetail(strErrorMessage) Then
                        Dim cAuditTrail As New ClsCashBond
                        cAuditTrail.TypeCashBond = "Create New"
                        cAuditTrail.PICByCashBond = Session("UserPK")
                        cAuditTrail.PICDateCashBond = Date.Now
                        cAuditTrail.PageCashBond = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                        cAuditTrail.DescriptionCashBond = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtNo.Text
                        If Not cAuditTrail.CreateActionTrailCashBond(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("HRDCashLoan_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    'Throw New Exception("Borrowing Exceeds The Limit.")
                    Throw New Exception("Cannot Borrowing Before The Previous Cash Loan is Paid Off.")
                End If
            End If
            'End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    'Private Sub getDataDetailApproval()
    '    Try
    '        Dim cApprovalSchema As New ClsApprovalSchema
    '        cApprovalSchema.PkIdTransaksi = Convert.ToInt64(Session("PkCashBond"))
    '        cApprovalSchema.TransTableName = "Tr_CashBond"
    '        Dim dsDataDetail As New DataSet
    '        If cApprovalSchema.RetrieveApprovalStatusDetail(dsDataDetail, strErrorMessage) Then
    '            Dim dtApproval As DataTable = dsDataDetail.Tables(0)
    '            gvApproval.DataSource = dtApproval
    '            gvApproval.DataBind()
    '        Else
    '            Throw New Exception(strErrorMessage)
    '        End If
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try

    'End Sub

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

            'Dim strConnString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
            'If Session("HRDCashLoan") = "Edit" Then
            '    Using con As New SqlConnection(strConnString)
            '        Using cmd As New SqlCommand()
            '            cmd.CommandText = "exec HRD_CalculateCashBond " + "'" + DateTime.Now + "'" + ", " + txtLoanNeeded.Text + ", " + txtMonthRequested.Text
            '            cmd.Connection = con
            '            con.Open()
            '            GvCashBond.DataSource = Nothing
            '            GvCashBond.DataBind()
            '            GvCashBond.DataSource = cmd.ExecuteReader()
            '            GvCashBond.DataBind()

            '            Dim PaymentDetail As New DataTable
            '            PaymentDetail.Columns.Add("FkEmpLoan", GetType(Double))
            '            PaymentDetail.Columns.Add("PaymentDate", GetType(Date))
            '            PaymentDetail.Columns.Add("PayAmount", GetType(Decimal))
            '            For Each row As GridViewRow In GvCashBond.Rows
            '                Dim FkEmpLoan As Double = 0
            '                Dim PaymentDate As String = Date.Parse(row.Cells(1).Text)
            '                Dim PayAmount As Integer = Decimal.Parse(row.Cells(2).Text)
            '                PaymentDetail.Rows.Add(FkEmpLoan, PaymentDate, PayAmount)
            '            Next
            '            ViewState("PaymentDetail") = PaymentDetail

            '            con.Close()
            '        End Using
            '    End Using
            'Else
            '    Using con As New SqlConnection(strConnString)
            '        Using cmd As New SqlCommand()
            '            cmd.CommandText = "exec HRD_CalculateCashBond " + "'" + txtCreateDate.Text + "'" + ", " + txtLoanNeeded.Text + ", " + txtMonthRequested.Text
            '            cmd.Connection = con
            '            con.Open()
            '            GvCashBond.DataSource = Nothing
            '            GvCashBond.DataBind()
            '            GvCashBond.DataSource = cmd.ExecuteReader()
            '            GvCashBond.DataBind()

            '            Dim PaymentDetail As New DataTable
            '            PaymentDetail.Columns.Add("FkEmpLoan", GetType(Double))
            '            PaymentDetail.Columns.Add("PaymentDate", GetType(Date))
            '            PaymentDetail.Columns.Add("PayAmount", GetType(Decimal))
            '            For Each row As GridViewRow In GvCashBond.Rows
            '                Dim FkEmpLoan As Double = 0
            '                Dim PaymentDate As String = Date.Parse(row.Cells(1).Text)
            '                Dim PayAmount As Integer = Decimal.Parse(row.Cells(2).Text)
            '                PaymentDetail.Rows.Add(FkEmpLoan, PaymentDate, PayAmount)
            '            Next
            '            ViewState("PaymentDetail") = PaymentDetail

            '            con.Close()
            '        End Using
            '    End Using
            'End If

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
        'strErrorMessage = Nothing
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
            'If Not String.IsNullOrEmpty(strErrorMessage) Then
            '    Throw New Exception(strErrorMessage)
            'End If


            Dim strConnString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
            'If Session("CashBond") = "Edit" Then
            '    Using con As New SqlConnection(strConnString)
            '        Using cmd As New SqlCommand()
            '            cmd.CommandText = "exec HRD_CalculateCashBond " + "'" + DateTime.Now + "'" + ", " + txtLoanNeeded.Text + ", " + txtMonthRequested.Text
            '            cmd.Connection = con
            '            con.Open()
            '            GvCashBond.DataSource = Nothing
            '            GvCashBond.DataBind()
            '            GvCashBond.DataSource = cmd.ExecuteReader()
            '            GvCashBond.DataBind()

            '            Dim PaymentDetail As New DataTable
            '            PaymentDetail.Columns.Add("FkEmpLoan", GetType(Double))
            '            PaymentDetail.Columns.Add("PaymentDate", GetType(Date))
            '            PaymentDetail.Columns.Add("PayAmount", GetType(Decimal))
            '            For Each row As GridViewRow In GvCashBond.Rows
            '                Dim FkEmpLoan As Double = 0
            '                Dim PaymentDate As String = Date.Parse(row.Cells(1).Text)
            '                Dim PayAmount As Integer = Decimal.Parse(row.Cells(2).Text)
            '                PaymentDetail.Rows.Add(FkEmpLoan, PaymentDate, PayAmount)
            '            Next
            '            ViewState("PaymentDetail") = PaymentDetail

            '            con.Close()
            '        End Using
            '    End Using
            'Else
            Dim start As String
            Dim Start2 As String

            start = Val(txtLoanNeeded.Text.Replace(",", ""))

            Start2 = start.ToString

            Using con As New SqlConnection(strConnString)
                Using cmd As New SqlCommand()
                    cmd.CommandText = "exec HRD_CalculateCashBond " + "'" + txtCreateDate.Text + "'" + ", " + Start2 + ", " + txtMonthRequested.Text + ", " + "'" + Session("Username") + "'"
                    cmd.Connection = con
                    con.Open()
                    GvCashBond.DataSource = Nothing
                    GvCashBond.DataBind()
                    GvCashBond.DataSource = cmd.ExecuteReader()
                    GvCashBond.DataBind()


                    'Dim PaymentDetail As New DataTable
                    ''PaymentDetail.Columns.Add("FkEmpLoan", GetType(Double))
                    'PaymentDetail.Columns.Add("PaymentDate", GetType(String))
                    'PaymentDetail.Columns.Add("PayAmount", GetType(Integer))
                    'For Each row As GridViewRow In gvCashBond.Rows
                    '    ' Dim FkEmpLoan As Double = 0
                    '    Dim PaymentDate As String = DateTime.Now.ToString("dd-MMM-yyyy")
                    '    Dim PayAmount As Integer = FormatNumber(0, 2)
                    '    PaymentDetail.Rows.Add(PaymentDate, PayAmount)
                    'Next
                    'ViewState("PaymentDetail") = PaymentDetail

                    con.Close()
                End Using
            End Using
            Dim ctrcashbond As New ClsCashBond
            ctrcashbond.Employee = Session("Username")
            Dim o_dsInventoryDocumentDetail As New DataSet
            If ctrcashbond.RetrieveCashInstallmentDtlEmployee(o_dsInventoryDocumentDetail, strErrorMessage) Then

                ViewState("PaymentDetail") = ""
                Dim o_dtInventoryDocumentDetail As DataTable = o_dsInventoryDocumentDetail.Tables(0)

                ViewState("PaymentDetail") = o_dtInventoryDocumentDetail
                If o_dtInventoryDocumentDetail.Rows.Count = 0 Then
                    o_dtInventoryDocumentDetail.Rows.Add()
                    GvCashBond.DataSource = o_dtInventoryDocumentDetail
                    GvCashBond.DataBind()

                Else
                    GvCashBond.DataSource = o_dtInventoryDocumentDetail
                    GvCashBond.DataBind()
                End If
            Else
                Throw New Exception(strErrorMessage)
            End If
            'End If
            txtLoanNeeded.Text = FormatNumber(txtLoanNeeded.Text, 0)
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

        'Dim cTrHRDCashBond As New ClsCashBond
        'cTrHRDCashBond.FkCreatorDept = hfDept.Value
        'cTrHRDCashBond.FkCreatorPosition = hfPosition.Value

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
    Private Sub GetPreviousLoan()
        Try
            Dim conGetPos As New SqlConnection(ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString)
            Dim cmdGetPos As New SqlCommand
            'Dim Username As String = Session("Username")
            cmdGetPos.Parameters.Add("@FkEmp", SqlDbType.VarChar, 50).Value = hfCode.Value
            cmdGetPos.CommandType = CommandType.Text
            cmdGetPos.CommandText = "EXEC HRD_CashBond_GetPreviousLoan @FkEmp"
            cmdGetPos.Connection = conGetPos
            Dim sdaGetPos As New SqlDataAdapter(cmdGetPos)
            Dim dtGetPos As New DataTable()
            sdaGetPos.Fill(dtGetPos)
            txtPrevLoan.Text = dtGetPos.Rows(0)("LoanNeeded").ToString()
            txtPrevLoan.Text = FormatNumber(txtPrevLoan.Text, 0)
            conGetPos.Close()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub

    Protected Sub cbDeductSalary_CheckedChanged(sender As Object, e As EventArgs) Handles cbDeductSalary.CheckedChanged

    End Sub

    'Private Sub gvApproval_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvApproval.RowDataBound
    '    Try
    '        If e.Row.RowType = DataControlRowType.DataRow Then
    '            If e.Row.Cells(5).Text = "1" Then
    '                e.Row.Cells(5).Text = "In Approval"
    '            ElseIf e.Row.Cells(5).Text = "2" Then
    '                e.Row.Cells(5).Text = "Reject"
    '            ElseIf e.Row.Cells(5).Text = "3" Then
    '                e.Row.Cells(5).Text = "Approve"
    '            ElseIf e.Row.Cells(5).Text = "4" Then
    '                e.Row.Cells(5).Text = "Pending"
    '            Else
    '                e.Row.Cells(5).Text = "Full Approve"
    '            End If
    '        End If
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub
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
    '        hfCode.Value = dtGetPos.Rows(0)("FkEmp").ToString()
    '        txtCode.Text = dtGetPos.Rows(0)("EmployeeCode").ToString()
    '        txtCreatorName.Text = dtGetPos.Rows(0)("EmployeeName").ToString()
    '        txtCreatorDept.Text = dtGetPos.Rows(0)("DepartmentName").ToString()
    '        txtCreatorPosition.Text = dtGetPos.Rows(0)("PositionName").ToString()
    '        conGetPos.Close()

    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try

    'End Sub
End Class