Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient
Public Class HRDCashLoan_Edit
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

                            If String.IsNullOrEmpty(Session("HRDCashLoanEdit.Pk").ToString) Then
                                Response.Redirect("HRDCashLoan_View.aspx")
                            End If
                            Dim PkId As String = Session("HRDCashLoanEdit.Pk")


                            Dim cTrHRDCashBond As New ClsCashBond
                            cTrHRDCashBond.PkCashBond = PkId
                            If cTrHRDCashBond.RetrieveCashBonds(strErrorMessage) Then
                                txtNo.Text = cTrHRDCashBond.Code
                                hfCode.Value = cTrHRDCashBond.FkCreatorEmp
                                txtCreateDate.Text = cTrHRDCashBond.DateCashLoan.ToString("dd-MMM-yyyy")
                                txtCode.Text = cTrHRDCashBond.NikCashLoan
                                txtCreatorName.Text = cTrHRDCashBond.NameCashLoan
                                hfDept.Value = cTrHRDCashBond.FkCreatorDept
                                txtCreatorDept.Text = cTrHRDCashBond.DepartmentNameCashBond
                                hfPosition.Value = cTrHRDCashBond.FkCreatorPosition
                                txtCreatorPosition.Text = cTrHRDCashBond.PositionNameCashBond
                                ddPurposeLoan.SelectedValue = cTrHRDCashBond.LoanPurpose
                                txtPrevLoan.Text = FormatNumber(cTrHRDCashBond.PreviousLoan, 0)
                                txtLoanNeeded.Text = FormatNumber(cTrHRDCashBond.LoanNeeded, 0)
                                txtMonthRequested.Text = cTrHRDCashBond.LoanMonth
                                cbDeductSalary.Checked = cTrHRDCashBond.DeductSalary
                                cbFullPaid.Checked = cTrHRDCashBond.IsFullPaid
                                '---------- DETAIL ----------
                                Try
                                    Dim strConnString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                                    Using con As New SqlConnection(strConnString)
                                        Using cmd As New SqlCommand()
                                            cmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = cTrHRDCashBond.PkCashBond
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

                                CheckUser = Db.SingleString("select Count(*) from Tr_HRDCashLoanHeader a inner join Tr_HRDCashLoanDetail b on a.PkCashBond = b.FkCashBond where CreatorBy = " + "'" + Session("Username") + "'")
                                SecLoan = Db.SingleString("select count(*) from Tr_HRDCashLoanHeader a inner join Tr_HRDCashLoanDetail b on a.PkCashBond = b.FkCashBond where b.paid = 0 and a.Creatorby =" + "'" + Session("Username") + "'")
                                If CheckUser <> 0 Then
                                    SecLoanMonth = Db.SingleString("select dateadd(MONTH,2,PaymentDate) from Tr_HRDCashLoanDetail where PKCashBondDetail in (select top 1 PKCashBondDetail from Tr_HRDCashLoanDetail a inner join Tr_HRDCashLoanHeader b on a.FkCashBond = b.PkCashBond where b.CreatorBy = " + "'" + Session("Username") + "'order by PaymentDate asc)")
                                Else
                                    SecLoanMonth = Date.Now.ToString("dd-MMM-yyyy")
                                End If



                                If SecLoan <> 0 And Date.Now.ToString("dd-MMM-yyyy") < SecLoanMonth And cTrHRDCashBond.ApprovalStatus = "Full Approved" Then
                                    ddPurposeLoan.Enabled = False
                                    txtLoanNeeded.Enabled = False
                                    cbDeductSalary.Enabled = False
                                    txtMonthRequested.Enabled = False
                                    'btn.Visible = False
                                Else
                                    ddPurposeLoan.Enabled = True
                                    txtLoanNeeded.Enabled = True
                                    cbDeductSalary.Enabled = True
                                    txtMonthRequested.Enabled = True
                                    'btnSave.Visible = True
                                End If

                                'GetCreatorDetail()
                                txtCreateDate.Text = DateTime.Now.ToString("dd-MMM-yyyy")
                                txtCreateDate.Attributes.Add("readonly", "readonly")
                                If cAuditTrail.GetCheckbox_FullPaid(strErrorMessage) Then
                                    If cAuditTrail.ResultCashBond = 0 Then
                                        cbFullPaid.Visible = False
                                        labelFullPaid.Visible = False
                                    Else
                                        cbFullPaid.Visible = True
                                        labelFullPaid.Visible = True
                                    End If
                                End If
                                GetLoanPurpose()

                                'GetPreviousLoan()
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
        Response.Redirect("HRDCashLoan_View.aspx")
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
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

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
            cmdGetPos.Parameters.Add("@FkEmp", SqlDbType.BigInt).Value = hfCode.Value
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

    Protected Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        Try
            'strErrorMessage = ""
            Dim Db As New Dba

            'Dim CekLoan As String

            'CekLoan = Db.SingleString("select isnull(sum(PayAmount),0) from Tr_CashLoanInstallment where Employee =" + "'" + Session("Username") + "'")

            'CekLoan = FormatNumber(CekLoan, 0)

            'Dim CekLoanStr As String = txtLoanNeeded.Text
            'txtLoanNeeded.Text.Replace(",", String.Empty)

            If String.IsNullOrEmpty(txtLoanNeeded.Text) Then
                strErrorMessage += "Loan Needed Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtMonthRequested.Text) Then
                strErrorMessage += "Term of Payment Must Be Filled In.<br />"
            End If
            'If CekLoan <> txtLoanNeeded.Text Then
            '    strErrorMessage += "Installment Must Be Matching with Loan Needed .<br />"
            'End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cTrHRDCashBond As New ClsCashBond
            'Dim strCode As String
            'If cTrHRDCashBond.HRD_CashBond_GetLastRunningNumber(strErrorMessage) Then
            '    strCode = cTrHRDCashBond.ResultCashBond
            'Else
            '    Throw New Exception(strErrorMessage)
            'End If

            'strCode = Right("000" & cTrHRDCashBond.ResultCashBond, 4)

            '---------- HEADER ----------       
            'cTrHRDCashBond.Code = "EPSCL-" & Right(Year(Date.Now).ToString("0000"), 0) & Month(Date.Now).ToString("00") & Day(Date.Now).ToString("00") & "-" & strCode + 1
            cTrHRDCashBond.PkCashBond = Session("HRDCashLoanEdit.Pk")
            cTrHRDCashBond.Code = txtNo.Text
            cTrHRDCashBond.DateCashLoan = CDate(txtCreateDate.Text)
            cTrHRDCashBond.FkCreatorEmp = hfCode.Value
            cTrHRDCashBond.NikCashLoan = txtCode.Text
            cTrHRDCashBond.NameCashLoan = txtCreatorName.Text
            cTrHRDCashBond.FkCreatorDept = hfDept.Value
            cTrHRDCashBond.FkCreatorPosition = hfPosition.Value
            cTrHRDCashBond.PICByCashBond = Session("UserPK")
            cTrHRDCashBond.PICDateCashBond = Date.Now
            cTrHRDCashBond.PICPosition = Session("PkPosition")
            cTrHRDCashBond.LoanPurpose = ddPurposeLoan.SelectedValue
            cTrHRDCashBond.PreviousLoan = CDec(txtPrevLoan.Text)
            cTrHRDCashBond.LoanNeeded = CDec(txtLoanNeeded.Text)
            cTrHRDCashBond.LoanMonth = txtMonthRequested.Text
            cTrHRDCashBond.DeductSalary = cbDeductSalary.Checked
            cTrHRDCashBond.dtCashBond = ViewState("PaymentDetail")
            cTrHRDCashBond.IsFullPaid = cbFullPaid.Checked
            ''---------- DETAIL ----------
            'cTrHRDCashBond.PaymentDetail = ViewState("PaymentDetail")
            'Dim PaymentDetail As New DataTable
            ''PaymentDetail.Columns.Add("FkEmpLoan", GetType(Double))
            'PaymentDetail.Columns.Add("PaymentDate", GetType(String))
            'PaymentDetail.Columns.Add("PayAmount", GetType(Integer))
            'For Each row As GridViewRow In GvCashBond.Rows
            '    ' Dim FkEmpLoan As Double = 0
            '    Dim PaymentDate As String = DateTime.Now.ToString("dd-MMM-yyyy")
            '    Dim PayAmount As Integer = FormatNumber(0, 2)
            '    PaymentDetail.Rows.Add(PaymentDate, PayAmount)
            'Next

            'For i As Integer = 0 To cTrHRDCashBond.PaymentDetail.Rows.Count - 1

            '    Dim PaymentDate As Date
            '    Dim PayAmount As String = String.Empty

            '    If Not DBNull.Value.Equals(cTrHRDCashBond.PaymentDetail.Rows(i).Item("PaymentDate")) Then
            '        PaymentDate = cTrHRDCashBond.PaymentDetail.Rows(i).Item("PaymentDate")
            '    End If

            '    If Not DBNull.Value.Equals(cTrHRDCashBond.PaymentDetail.Rows(i).Item("PayAmount")) Then
            '        PayAmount = cTrHRDCashBond.PaymentDetail.Rows(i).Item("PayAmount")
            '    End If

            'Next

            If cTrHRDCashBond.GetCheckbox_FullPaid(strErrorMessage) Then
                If cTrHRDCashBond.ResultCashBond = 0 Then
                    If cTrHRDCashBond.EditCashBond(strErrorMessage) Then 'And cTrHRDCashBond.CreateCashBondDetail(strErrorMessage) Then
                        Dim cAuditTrail As New ClsCashBond
                        cAuditTrail.TypeCashBond = "Edit"
                        cAuditTrail.PICByCashBond = Session("UserPK")
                        cAuditTrail.PICDateCashBond = Date.Now
                        cAuditTrail.PageCashBond = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                        cAuditTrail.DescriptionCashBond = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtNo.Text
                        If Not cAuditTrail.CreateActionTrailCashBond(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("HRDCashLoan_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    If cTrHRDCashBond.EditCashBondByHRDAdmin(strErrorMessage) Then 'And cTrHRDCashBond.CreateCashBondDetail(strErrorMessage) Then
                        Dim cAuditTrail As New ClsCashBond
                        cAuditTrail.TypeCashBond = "Edit"
                        cAuditTrail.PICByCashBond = Session("UserPK")
                        cAuditTrail.PICDateCashBond = Date.Now
                        cAuditTrail.PageCashBond = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                        cAuditTrail.DescriptionCashBond = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtNo.Text
                        If Not cAuditTrail.CreateActionTrailCashBond(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("HRDCashLoan_View.aspx")
                    End If
                End If
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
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
End Class