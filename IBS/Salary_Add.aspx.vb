Imports ClsMaxfoss
Imports System.IO
Imports System.Data
Imports System.Data.SqlClient
Public Class Salary_Add
    Inherits System.Web.UI.Page
    Private logger As NLog.Logger = NLog.LogManager.GetCurrentClassLogger()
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

                            btnBrowseEmployeeCodeSalary.Attributes.Add("onclick", "javascript:return OpenPopupEmployeeNew('" & hfEmployee.ClientID & "','" & txtEmployeeCodeSalary.ClientID & "','" & txtEmployeeNameSalary.ClientID & "','" & hfPosition.ClientID & "','" & hfBranch.ClientID & "')")
                            txtEmployeeCodeSalary.Attributes.Add("readonly", "readonly")
                            txtEmployeeNameSalary.Attributes.Add("readonly", "readonly")

                            txtDateSalary.Text = Date.Now.ToString("dd-MMM-yyyy")

                            'btnBrowseOvertime.Attributes.Add("onclick", "javascript:return OpenPopupOvertimeSalary('" & hfOvertime.ClientID & "','" & txtOvertime.ClientID & "','" & txtOvertimeStart.ClientID & "','" & txtOvertimeEnd.ClientID & "','" & txtOvertimeTotalHour.ClientID & "')")
                            'txtOvertime.Attributes.Add("readonly", "readonly")
                            'txtOvertimeStart.Attributes.Add("readonly", "readonly")
                            'txtOvertimeEnd.Attributes.Add("readonly", "readonly")
                            'txtOvertimeTotalHour.Attributes.Add("readonly", "readonly")

                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICBySalary = Session("UserPK")
                            cAuditTrail.PicDateSalary = Date.Now
                            cAuditTrail.PageSalary = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                            cAuditTrail.DescriptionSalary = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)

                            If Not cAuditTrail.CreateAccessTrailSalary(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            'Dim dtSource As DataTable = New DataTable()

                            'dtSource.Columns.Add("Fk_TrHRDEmployeeOvertimeHeader")
                            'dtSource.Columns.Add("OvertimeNo")
                            'dtSource.Columns.Add("PlantoStartOvertime")
                            'dtSource.Columns.Add("PlantoEndOvertime")
                            'dtSource.Columns.Add("TotalPlanHourofOvertime")

                            'Dim dr As DataRow
                            'dr = dtSource.NewRow()
                            'dr("Fk_TrHRDEmployeeOvertimeHeader") = ""
                            'dr("OvertimeNo") = ""
                            'dr("PlantoStartOvertime") = ""
                            'dr("PlantoEndOvertime") = ""
                            'dr("TotalPlanHourofOvertime") = ""

                            'dtSource.Rows.Add(dr)

                            'ViewState("Overtime") = dtSource

                            'gvItem.DataSource = dtSource
                            'gvItem.DataBind()

                            'gvItem.Rows(0).Cells(4).Visible = False
                            'If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                            '    dtSource.Rows.RemoveAt(0)
                            'End If

                            'getTotalSalary()
                            getSalary()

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
        Response.Redirect("Salary_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            Dim cCounter As New ClsCounter
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtEmployeeCodeSalary.Text) Then
                strErrorMessage += "Employee Code Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtBasicSalary.Text) Then
                strErrorMessage += "Basic Salary Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtDateSalary.Text) Then
                strErrorMessage += "Date Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtContractAllowance.Text) Then
                strErrorMessage += "Contract Allowance Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtMealAllowance.Text) Then
                strErrorMessage += "Meal Allowance Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtEmploymentAllowance.Text) Then
                strErrorMessage += "Employment Allowance Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtBasicSalary.Text) Then
                strErrorMessage += "Position Allowance Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtPremiAllowance.Text) Then
                strErrorMessage += "Premi Allowance Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCOSAllowance.Text) Then
                strErrorMessage += "COS Allowance Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtJamsostekAllowance.Text) Then
                strErrorMessage += "Jamsostek Allowance Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCooperativeAllowance.Text) Then
                strErrorMessage += "Cooperative Allowance Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If


            Dim strCode As String
            cCounter.ModuleCounter = "Salary"
            cCounter.FkPlant = "0"

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim cSalary As New clsHRD
            cSalary.FkEmployee = hfEmployee.Value
            cSalary.EmployeeNameSalary = txtEmployeeNameSalary.Text
            cSalary.SalaryCode = strCode
            cSalary.DateSalary = CDate(txtDateSalary.Text)
            cSalary.THROnly = CbTHROnly.Checked
            If CbTHROnly.Checked = "True" Then
                cSalary.THRAllowance = GlobalClass.AES_Encrypt(FormatNumber(txtTHRAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass._PasswordString)
                cSalary.BasicSalary = IIf(txtBasicSalary.Text = "0", FormatNumber(txtBasicSalary.Text, 0).Replace(",", "").ToString(), GlobalClass.AES_Encrypt(FormatNumber(txtBasicSalary.Text, 0).Replace(",", "").ToString(), GlobalClass._PasswordString))
                cSalary.ContractAllowance = IIf(txtContractAllowance.Text = "0", FormatNumber(txtContractAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass.AES_Encrypt(FormatNumber(txtContractAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass._PasswordString))
                cSalary.MealAllowanceSalary = IIf(txtMealAllowance.Text = "0", FormatNumber(txtMealAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass.AES_Encrypt(FormatNumber(txtMealAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass._PasswordString))
                cSalary.EmploymentAllowance = IIf(txtEmploymentAllowance.Text = "0", FormatNumber(txtEmploymentAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass.AES_Encrypt(FormatNumber(txtEmploymentAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass._PasswordString))
                cSalary.PositionAllowanceSalary = IIf(txtPositionAllowance.Text = "0", FormatNumber(txtPositionAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass.AES_Encrypt(FormatNumber(txtPositionAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass._PasswordString))
                cSalary.PremiAllowance = IIf(txtPremiAllowance.Text = "0", FormatNumber(txtPremiAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass.AES_Encrypt(FormatNumber(txtPremiAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass._PasswordString))
                'cSalary.OvertimeHour1 = 0
                'cSalary.OvertimeHour2 = 0
                'cSalary.OvertimeHour3 = 0
                'cSalary.OvertimeAllowance1 = FormatNumber(0, 0)
                'cSalary.OvertimeAllowance2 = FormatNumber(0, 0)
                'cSalary.OvertimeAllowance3 = FormatNumber(0, 0)
                cSalary.OthersAllowance = IIf(txtOthersAllowance.Text = "0", FormatNumber(txtOthersAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass.AES_Encrypt(FormatNumber(txtOthersAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass._PasswordString))
                cSalary.COSAllowance = IIf(txtCOSAllowance.Text = "0", FormatNumber(txtCOSAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass.AES_Encrypt(FormatNumber(txtCOSAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass._PasswordString))
                cSalary.JamsostekAllowance = IIf(txtCOSAllowance.Text = "0", FormatNumber(txtJamsostekAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass.AES_Encrypt(FormatNumber(txtJamsostekAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass._PasswordString))
                cSalary.CooperativeAllowance = IIf(txtCooperativeAllowance.Text = "0", FormatNumber(txtCooperativeAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass.AES_Encrypt(FormatNumber(txtCooperativeAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass._PasswordString))
            Else
                cSalary.BasicSalary = IIf(txtBasicSalary.Text = "0", FormatNumber(txtBasicSalary.Text, 0).Replace(",", "").ToString(), GlobalClass.AES_Encrypt(FormatNumber(txtBasicSalary.Text, 0).Replace(",", "").ToString(), GlobalClass._PasswordString))
                cSalary.ContractAllowance = IIf(txtContractAllowance.Text = "0", FormatNumber(txtContractAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass.AES_Encrypt(FormatNumber(txtContractAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass._PasswordString))
                cSalary.MealAllowanceSalary = IIf(txtMealAllowance.Text = "0", FormatNumber(txtMealAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass.AES_Encrypt(FormatNumber(txtMealAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass._PasswordString))
                cSalary.EmploymentAllowance = IIf(txtEmploymentAllowance.Text = "0", FormatNumber(txtEmploymentAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass.AES_Encrypt(FormatNumber(txtEmploymentAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass._PasswordString))
                cSalary.PositionAllowanceSalary = IIf(txtPositionAllowance.Text = "0", FormatNumber(txtPositionAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass.AES_Encrypt(FormatNumber(txtPositionAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass._PasswordString))
                cSalary.PremiAllowance = IIf(txtPremiAllowance.Text = "0", FormatNumber(txtPremiAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass.AES_Encrypt(FormatNumber(txtPremiAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass._PasswordString))
                'cSalary.OvertimeHour1 = TxtOvertimeHour1.Text
                'cSalary.OvertimeHour2 = TxtOvertimeHour2.Text
                'cSalary.OvertimeHour3 = TxtOvertimeHour3.Text
                'cSalary.OvertimeAllowance1 = FormatNumber(txtOvertimeAllowance1.Text, 0)
                'cSalary.OvertimeAllowance2 = FormatNumber(txtOvertimeAllowance2.Text, 0)
                'cSalary.OvertimeAllowance3 = FormatNumber(txtOvertimeAllowance3.Text, 0)
                cSalary.OthersAllowance = IIf(txtOthersAllowance.Text = "0", FormatNumber(txtOthersAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass.AES_Encrypt(FormatNumber(txtOthersAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass._PasswordString))
                cSalary.COSAllowance = IIf(txtCOSAllowance.Text = "0", FormatNumber(txtCOSAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass.AES_Encrypt(FormatNumber(txtCOSAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass._PasswordString))
                cSalary.JamsostekAllowance = IIf(txtJamsostekAllowance.Text = "0", FormatNumber(txtJamsostekAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass.AES_Encrypt(FormatNumber(txtJamsostekAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass._PasswordString))
                cSalary.CooperativeAllowance = IIf(txtCooperativeAllowance.Text = "0", FormatNumber(txtCooperativeAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass.AES_Encrypt(FormatNumber(txtCooperativeAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass._PasswordString))
                cSalary.THRAllowance = IIf(txtTHRAllowance.Text = "0", FormatNumber(txtTHRAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass.AES_Encrypt(FormatNumber(txtTHRAllowance.Text, 0).Replace(",", "").ToString(), GlobalClass._PasswordString))
            End If
            cSalary.TotalSalary = GlobalClass.AES_Encrypt(FormatNumber(lblTotalSalary.Text, 0).Replace(",", "").ToString(), GlobalClass._PasswordString)
            cSalary.DescriptionSalary = txtDescription.Text
            cSalary.PICBySalary = Session("UserPK")
            cSalary.PicDateSalary = Date.Now
            If cSalary.CreateSalary(strErrorMessage) Then

                Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim con2 As New SqlConnection(constr2)
                Dim cmd2 As New SqlCommand
                con2.Open()
                cmd2.CommandType = CommandType.Text
                cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Salary' and Fk_Plant = 0 "
                cmd2.Connection = con2
                cmd2.ExecuteNonQuery()

                con2.Close()


                Dim cAuditTrail As New clsHRD
                cAuditTrail.TypeSalary = "Create New"
                cAuditTrail.PICBySalary = Session("UserPK")
                cAuditTrail.PicDateSalary = Date.Now
                cAuditTrail.PageSalary = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                cAuditTrail.DescriptionSalary = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cSalary.SalaryCode
                If Not cAuditTrail.CreateActionTrailSalary(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("Salary_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtBasicSalary_TextChanged(sender As Object, e As EventArgs) Handles txtBasicSalary.TextChanged
        Try

            Dim bool_BasicSalary As Boolean

            Dim d_BasicSalary As Double = 0


            Double.TryParse(txtBasicSalary.Text, bool_BasicSalary)


            If bool_BasicSalary Then
                d_BasicSalary = Double.Parse(txtBasicSalary.Text)
                txtBasicSalary.Text = FormatNumber(txtBasicSalary.Text, 0)
            Else
                txtBasicSalary.Text = ""
            End If

            getTotalSalary()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Sub getTotalSalary()

        Try

            Dim bool_BasicSalary As Boolean
            Dim bool_Contract As Boolean
            Dim bool_Meal As Boolean
            Dim bool_Employment As Boolean
            Dim bool_Position As Boolean
            Dim bool_Premi As Boolean
            'Dim bool_Overtime1 As Boolean
            'Dim bool_Overtime2 As Boolean
            'Dim bool_Overtime3 As Boolean
            Dim bool_THR As Boolean
            Dim bool_Other As Boolean
            Dim bool_COS As Boolean
            Dim bool_Jamsostek As Boolean
            Dim bool_Cooperative As Boolean
            Dim bool_TotalSalary As Boolean


            Dim d_BasicSalary As Double = 0
            Dim d_Contract As Double = 0
            Dim d_Meal As Double = 0
            Dim d_Employment As Double = 0
            Dim d_Position As Double = 0
            Dim d_Premi As Double = 0
            'Dim d_Overtime1 As Double = 0
            'Dim d_Overtime2 As Double = 0
            'Dim d_Overtime3 As Double = 0
            Dim d_THR As Double = 0
            Dim d_Other As Double = 0
            Dim d_COS As Double = 0
            Dim d_Jamsostek As Double = 0
            Dim d_Cooperative As Double = 0
            Dim d_TotalSalary As Double = 0


            Double.TryParse(txtBasicSalary.Text, bool_BasicSalary)
            Double.TryParse(txtContractAllowance.Text, bool_Contract)
            Double.TryParse(txtMealAllowance.Text, bool_Meal)
            Double.TryParse(txtEmploymentAllowance.Text, bool_Employment)
            Double.TryParse(txtPositionAllowance.Text, bool_Position)
            Double.TryParse(txtPremiAllowance.Text, bool_Premi)
            'Double.TryParse(txtOvertimeAllowance1.Text, bool_Overtime1)
            'Double.TryParse(txtOvertimeAllowance2.Text, bool_Overtime2)
            'Double.TryParse(txtOvertimeAllowance3.Text, bool_Overtime3)
            Double.TryParse(txtTHRAllowance.Text, bool_THR)
            Double.TryParse(txtOthersAllowance.Text, bool_Other)
            Double.TryParse(txtCOSAllowance.Text, bool_COS)
            Double.TryParse(txtJamsostekAllowance.Text, bool_Jamsostek)
            Double.TryParse(txtCooperativeAllowance.Text, bool_Cooperative)
            Double.TryParse(lblTotalSalary.Text, bool_TotalSalary)

            If bool_BasicSalary Then
                d_BasicSalary = Double.Parse(txtBasicSalary.Text)
                txtBasicSalary.Text = FormatNumber(txtBasicSalary.Text, 0)
            Else
                txtBasicSalary.Text = FormatNumber(0, 0)
            End If

            If bool_Contract Then
                d_Contract = Double.Parse(txtContractAllowance.Text)
                txtContractAllowance.Text = FormatNumber(txtContractAllowance.Text, 0)
            Else
                txtContractAllowance.Text = FormatNumber(0, 0)
            End If

            If bool_Meal Then
                d_Meal = Double.Parse(txtMealAllowance.Text)
                txtMealAllowance.Text = FormatNumber(txtMealAllowance.Text, 0)
            Else
                txtMealAllowance.Text = FormatNumber(0, 0)
            End If

            If bool_Employment Then
                d_Employment = Double.Parse(txtEmploymentAllowance.Text)
                txtEmploymentAllowance.Text = FormatNumber(txtEmploymentAllowance.Text, 0)
            Else
                txtEmploymentAllowance.Text = FormatNumber(0, 0)
            End If

            If bool_Position Then
                d_Position = Double.Parse(txtPositionAllowance.Text)
                txtPositionAllowance.Text = FormatNumber(txtPositionAllowance.Text, 0)
            Else
                txtPositionAllowance.Text = FormatNumber(0, 0)
            End If

            If bool_Premi Then
                d_Premi = Double.Parse(txtPremiAllowance.Text)
                txtPremiAllowance.Text = FormatNumber(txtPremiAllowance.Text, 0)
            Else
                txtPremiAllowance.Text = FormatNumber(0, 0)
            End If

            'If bool_Overtime1 Then
            '    d_Overtime1 = Double.Parse(txtOvertimeAllowance1.Text)
            '    txtOvertimeAllowance1.Text = FormatNumber(txtOvertimeAllowance1.Text, 0)
            'Else
            '    txtOvertimeAllowance1.Text = FormatNumber(0, 0)
            'End If

            'If bool_Overtime2 Then
            '    d_Overtime2 = Double.Parse(txtOvertimeAllowance2.Text)
            '    txtOvertimeAllowance2.Text = FormatNumber(txtOvertimeAllowance2.Text, 0)
            'Else
            '    txtOvertimeAllowance2.Text = FormatNumber(0, 0)
            'End If

            'If bool_Overtime3 Then
            '    d_Overtime3 = Double.Parse(txtOvertimeAllowance3.Text)
            '    txtOvertimeAllowance3.Text = FormatNumber(txtOvertimeAllowance3.Text, 0)
            'Else
            '    txtOvertimeAllowance3.Text = FormatNumber(0, 0)
            'End If

            If bool_Other Then
                d_Other = Double.Parse(txtOthersAllowance.Text)
                txtOthersAllowance.Text = FormatNumber(txtOthersAllowance.Text, 0)
            Else
                txtOthersAllowance.Text = FormatNumber(0, 0)
            End If

            If bool_COS Then
                d_COS = Double.Parse(txtCOSAllowance.Text)
                txtCOSAllowance.Text = FormatNumber(txtCOSAllowance.Text, 0)
            Else
                txtCOSAllowance.Text = FormatNumber(0, 0)
            End If

            If bool_Jamsostek Then
                d_Jamsostek = Double.Parse(txtJamsostekAllowance.Text)
                txtJamsostekAllowance.Text = FormatNumber(txtJamsostekAllowance.Text, 0)
            Else
                txtJamsostekAllowance.Text = FormatNumber(0, 0)
            End If

            If bool_Cooperative Then
                d_Cooperative = Double.Parse(txtCooperativeAllowance.Text)
                txtCooperativeAllowance.Text = FormatNumber(txtCooperativeAllowance.Text, 0)
            Else
                txtCooperativeAllowance.Text = FormatNumber(0, 0)
            End If
            If bool_THR Then
                d_THR = Double.Parse(txtTHRAllowance.Text)
                txtTHRAllowance.Text = FormatNumber(txtTHRAllowance.Text, 0)
            Else
                txtTHRAllowance.Text = FormatNumber(0, 0)
            End If
            If bool_TotalSalary Then
                d_TotalSalary = Double.Parse(lblTotalSalary.Text)
                lblTotalSalary.Text = FormatNumber(lblTotalSalary.Text, 0)
            Else
                lblTotalSalary.Text = FormatNumber(0, 0)
            End If

            If CbTHROnly.Checked = "True" Then
                lblTotalSalary.Text = CDec(txtTHRAllowance.Text)
            Else
                lblTotalSalary.Text = CDec(txtBasicSalary.Text) + CDec(txtContractAllowance.Text) + CDec(txtMealAllowance.Text) + CDec(txtEmploymentAllowance.Text) + CDec(txtPositionAllowance.Text) + CDec(txtPremiAllowance.Text) + CDec(txtOthersAllowance.Text) - CDec(txtCOSAllowance.Text) - CDec(txtJamsostekAllowance.Text) - CDec(txtCooperativeAllowance.Text)
            End If

            lblTotalSalary.Text = FormatNumber(lblTotalSalary.Text, 2)

        Catch ex As Exception
            Throw ex
        End Try

    End Sub
    Sub getSalary()

        Try

            Dim bool_BasicSalary As Boolean
            Dim bool_Contract As Boolean
            Dim bool_Meal As Boolean
            Dim bool_Employment As Boolean
            Dim bool_Position As Boolean
            Dim bool_Premi As Boolean
            'Dim bool_Overtime1 As Boolean
            'Dim bool_Overtime2 As Boolean
            'Dim bool_Overtime3 As Boolean
            Dim bool_THR As Boolean
            Dim bool_Other As Boolean
            Dim bool_COS As Boolean
            Dim bool_Jamsostek As Boolean
            Dim bool_Cooperative As Boolean
            Dim bool_TotalSalary As Boolean


            Dim d_BasicSalary As Double = 0
            Dim d_Contract As Double = 0
            Dim d_Meal As Double = 0
            Dim d_Employment As Double = 0
            Dim d_Position As Double = 0
            Dim d_Premi As Double = 0
            'Dim d_Overtime1 As Double = 0
            'Dim d_Overtime2 As Double = 0
            'Dim d_Overtime3 As Double = 0
            Dim d_THR As Double = 0
            Dim d_Other As Double = 0
            Dim d_COS As Double = 0
            Dim d_Jamsostek As Double = 0
            Dim d_Cooperative As Double = 0
            Dim d_TotalSalary As Double = 0


            Double.TryParse(txtBasicSalary.Text, bool_BasicSalary)
            Double.TryParse(txtContractAllowance.Text, bool_Contract)
            Double.TryParse(txtMealAllowance.Text, bool_Meal)
            Double.TryParse(txtEmploymentAllowance.Text, bool_Employment)
            Double.TryParse(txtPositionAllowance.Text, bool_Position)
            Double.TryParse(txtPremiAllowance.Text, bool_Premi)
            'Double.TryParse(txtOvertimeAllowance1.Text, bool_Overtime1)
            'Double.TryParse(txtOvertimeAllowance2.Text, bool_Overtime2)
            'Double.TryParse(txtOvertimeAllowance3.Text, bool_Overtime3)
            Double.TryParse(txtTHRAllowance.Text, bool_THR)
            Double.TryParse(txtOthersAllowance.Text, bool_Other)
            Double.TryParse(txtCOSAllowance.Text, bool_COS)
            Double.TryParse(txtJamsostekAllowance.Text, bool_Jamsostek)
            Double.TryParse(txtCooperativeAllowance.Text, bool_Cooperative)
            Double.TryParse(lblTotalSalary.Text, bool_TotalSalary)

            If bool_BasicSalary Then
                d_BasicSalary = Double.Parse(txtBasicSalary.Text)
                txtBasicSalary.Text = FormatNumber(txtBasicSalary.Text, 0)
            Else
                txtBasicSalary.Text = FormatNumber(0, 0)
            End If

            If bool_Contract Then
                d_Contract = Double.Parse(txtContractAllowance.Text)
                txtContractAllowance.Text = FormatNumber(txtContractAllowance.Text, 0)
            Else
                txtContractAllowance.Text = FormatNumber(0, 0)
            End If

            If bool_Meal Then
                d_Meal = Double.Parse(txtMealAllowance.Text)
                txtMealAllowance.Text = FormatNumber(txtMealAllowance.Text, 0)
            Else
                txtMealAllowance.Text = FormatNumber(0, 0)
            End If

            If bool_Employment Then
                d_Employment = Double.Parse(txtEmploymentAllowance.Text)
                txtEmploymentAllowance.Text = FormatNumber(txtEmploymentAllowance.Text, 0)
            Else
                txtEmploymentAllowance.Text = FormatNumber(0, 0)
            End If

            If bool_Position Then
                d_Position = Double.Parse(txtPositionAllowance.Text)
                txtPositionAllowance.Text = FormatNumber(txtPositionAllowance.Text, 0)
            Else
                txtPositionAllowance.Text = FormatNumber(0, 0)
            End If

            If bool_Premi Then
                d_Premi = Double.Parse(txtPremiAllowance.Text)
                txtPremiAllowance.Text = FormatNumber(txtPremiAllowance.Text, 0)
            Else
                txtPremiAllowance.Text = FormatNumber(0, 0)
            End If

            'If bool_Overtime1 Then
            '    d_Overtime1 = Double.Parse(txtOvertimeAllowance1.Text)
            '    txtOvertimeAllowance1.Text = FormatNumber(txtOvertimeAllowance1.Text, 0)
            'Else
            '    txtOvertimeAllowance1.Text = FormatNumber(0, 0)
            'End If

            'If bool_Overtime2 Then
            '    d_Overtime2 = Double.Parse(txtOvertimeAllowance2.Text)
            '    txtOvertimeAllowance2.Text = FormatNumber(txtOvertimeAllowance2.Text, 0)
            'Else
            '    txtOvertimeAllowance2.Text = FormatNumber(0, 0)
            'End If

            'If bool_Overtime3 Then
            '    d_Overtime3 = Double.Parse(txtOvertimeAllowance3.Text)
            '    txtOvertimeAllowance3.Text = FormatNumber(txtOvertimeAllowance3.Text, 0)
            'Else
            '    txtOvertimeAllowance3.Text = FormatNumber(0, 0)
            'End If

            If bool_Other Then
                d_Other = Double.Parse(txtOthersAllowance.Text)
                txtOthersAllowance.Text = FormatNumber(txtOthersAllowance.Text, 0)
            Else
                txtOthersAllowance.Text = FormatNumber(0, 0)
            End If

            If bool_COS Then
                d_COS = Double.Parse(txtCOSAllowance.Text)
                txtCOSAllowance.Text = FormatNumber(txtCOSAllowance.Text, 0)
            Else
                txtCOSAllowance.Text = FormatNumber(0, 0)
            End If

            If bool_Jamsostek Then
                d_Jamsostek = Double.Parse(txtJamsostekAllowance.Text)
                txtJamsostekAllowance.Text = FormatNumber(txtJamsostekAllowance.Text, 0)
            Else
                txtJamsostekAllowance.Text = FormatNumber(0, 0)
            End If

            If bool_Cooperative Then
                d_Cooperative = Double.Parse(txtCooperativeAllowance.Text)
                txtCooperativeAllowance.Text = FormatNumber(txtCooperativeAllowance.Text, 0)
            Else
                txtCooperativeAllowance.Text = FormatNumber(0, 0)
            End If
            If bool_THR Then
                d_THR = Double.Parse(txtTHRAllowance.Text)
                txtTHRAllowance.Text = FormatNumber(txtTHRAllowance.Text, 0)
            Else
                txtTHRAllowance.Text = FormatNumber(0, 0)
            End If
            If bool_TotalSalary Then
                d_TotalSalary = Double.Parse(lblTotalSalary.Text)
                lblTotalSalary.Text = FormatNumber(lblTotalSalary.Text, 0)
            Else
                lblTotalSalary.Text = FormatNumber(0, 0)
            End If
            'lblTotalSalary.Text = FormatNumber(txtBasicSalary.Text, 0) + FormatNumber(txtContractAllowance.Text, 0) + FormatNumber(txtMealAllowance.Text, 0) + FormatNumber(txtEmploymentAllowance.Text, 0) + FormatNumber(txtPositionAllowance.Text, 0) + FormatNumber(txtPremiAllowance.Text, 0) + FormatNumber(txtOvertimeAllowance.Text, 0) + FormatNumber(txtTHRAllowance.Text, 0) + FormatNumber(txtOthersAllowance.Text, 0) + FormatNumber(txtCOSAllowance.Text, 0) + FormatNumber(txtJamsostekAllowance.Text, 0) + FormatNumber(txtCooperativeAllowance.Text, 0)
        Catch ex As Exception
            Throw ex
        End Try

    End Sub


    Protected Sub txtContractAllowance_TextChanged(sender As Object, e As EventArgs) Handles txtContractAllowance.TextChanged
        Try

            Dim bool_Contract As Boolean

            Dim d_Contract As Double = 0


            Double.TryParse(txtContractAllowance.Text, bool_Contract)


            If bool_Contract Then
                d_Contract = Double.Parse(txtContractAllowance.Text)
                txtContractAllowance.Text = FormatNumber(txtContractAllowance.Text, 0)
            Else
                txtContractAllowance.Text = ""
            End If

            getTotalSalary()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub txtMealAllowance_TextChanged(sender As Object, e As EventArgs) Handles txtMealAllowance.TextChanged
        Try

            Dim bool_Meal As Boolean

            Dim d_Meal As Double = 0


            Double.TryParse(txtMealAllowance.Text, bool_Meal)


            If bool_Meal Then
                d_Meal = Double.Parse(txtMealAllowance.Text)
                txtMealAllowance.Text = FormatNumber(txtMealAllowance.Text, 0)
            Else
                txtMealAllowance.Text = ""
            End If

            getTotalSalary()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub txtEmploymentAllowance_TextChanged(sender As Object, e As EventArgs) Handles txtEmploymentAllowance.TextChanged
        Try

            Dim bool_Employment As Boolean

            Dim d_Employment As Double = 0


            Double.TryParse(txtEmploymentAllowance.Text, bool_Employment)


            If bool_Employment Then
                d_Employment = Double.Parse(txtEmploymentAllowance.Text)
                txtEmploymentAllowance.Text = FormatNumber(txtEmploymentAllowance.Text, 0)
            Else
                txtEmploymentAllowance.Text = ""
            End If

            getTotalSalary()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub txtPositionAllowance_TextChanged(sender As Object, e As EventArgs) Handles txtPositionAllowance.TextChanged
        Try

            Dim bool_Position As Boolean

            Dim d_Position As Double = 0


            Double.TryParse(txtPositionAllowance.Text, bool_Position)


            If bool_Position Then
                d_Position = Double.Parse(txtPositionAllowance.Text)
                txtPositionAllowance.Text = FormatNumber(txtPositionAllowance.Text, 0)
            Else
                txtPositionAllowance.Text = ""
            End If

            getTotalSalary()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub txtPremiAllowance_TextChanged(sender As Object, e As EventArgs) Handles txtPremiAllowance.TextChanged
        Try

            Dim bool_Premi As Boolean

            Dim d_Premi As Double = 0


            Double.TryParse(txtPremiAllowance.Text, bool_Premi)


            If bool_Premi Then
                d_Premi = Double.Parse(txtPremiAllowance.Text)
                txtPremiAllowance.Text = FormatNumber(txtPremiAllowance.Text, 0)
            Else
                txtPremiAllowance.Text = ""
            End If

            getTotalSalary()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    'Protected Sub txtOvertimeAllowance1_TextChanged(sender As Object, e As EventArgs) Handles txtOvertimeAllowance1.TextChanged
    '    Try

    '        Dim bool_Overtime As Boolean

    '        Dim d_Overtime As Double = 0


    '        Double.TryParse(txtOvertimeAllowance1.Text, bool_Overtime)


    '        If bool_Overtime Then
    '            d_Overtime = Double.Parse(txtOvertimeAllowance1.Text)
    '            txtOvertimeAllowance1.Text = FormatNumber(txtOvertimeAllowance1.Text, 0)
    '        Else
    '            txtOvertimeAllowance1.Text = ""
    '        End If

    '        getTotalSalary()

    '    Catch ex As Exception
    '        Throw ex
    '    End Try
    'End Sub
    'Protected Sub txtOvertimeAllowance2_TextChanged(sender As Object, e As EventArgs) Handles txtOvertimeAllowance2.TextChanged
    '    Try

    '        Dim bool_Overtime As Boolean

    '        Dim d_Overtime As Double = 0


    '        Double.TryParse(txtOvertimeAllowance2.Text, bool_Overtime)


    '        If bool_Overtime Then
    '            d_Overtime = Double.Parse(txtOvertimeAllowance2.Text)
    '            txtOvertimeAllowance2.Text = FormatNumber(txtOvertimeAllowance2.Text, 0)
    '        Else
    '            txtOvertimeAllowance2.Text = ""
    '        End If

    '        getTotalSalary()

    '    Catch ex As Exception
    '        Throw ex
    '    End Try
    'End Sub
    'Protected Sub txtOvertimeAllowance3_TextChanged(sender As Object, e As EventArgs) Handles txtOvertimeAllowance3.TextChanged
    '    Try

    '        Dim bool_Overtime As Boolean

    '        Dim d_Overtime As Double = 0


    '        Double.TryParse(txtOvertimeAllowance3.Text, bool_Overtime)


    '        If bool_Overtime Then
    '            d_Overtime = Double.Parse(txtOvertimeAllowance3.Text)
    '            txtOvertimeAllowance3.Text = FormatNumber(txtOvertimeAllowance3.Text, 0)
    '        Else
    '            txtOvertimeAllowance3.Text = ""
    '        End If

    '        getTotalSalary()

    '    Catch ex As Exception
    '        Throw ex
    '    End Try
    'End Sub
    Protected Sub txtOthersAllowance_TextChanged(sender As Object, e As EventArgs) Handles txtOthersAllowance.TextChanged
        Try

            Dim bool_Other As Boolean

            Dim d_Other As Double = 0


            Double.TryParse(txtOthersAllowance.Text, bool_Other)


            If bool_Other Then
                d_Other = Double.Parse(txtOthersAllowance.Text)
                txtOthersAllowance.Text = FormatNumber(txtOthersAllowance.Text, 0)
            Else
                txtOthersAllowance.Text = ""
            End If

            getTotalSalary()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub txtCOSAllowance_TextChanged(sender As Object, e As EventArgs) Handles txtCOSAllowance.TextChanged
        Try

            Dim bool_COS As Boolean

            Dim d_COS As Double = 0


            Double.TryParse(txtCOSAllowance.Text, bool_COS)


            If bool_Cos Then
                d_COS = Double.Parse(txtCOSAllowance.Text)
                txtCOSAllowance.Text = FormatNumber(txtCOSAllowance.Text, 0)
            Else
                txtCOSAllowance.Text = ""
            End If

            getTotalSalary()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub txtJamsostekAllowance_TextChanged(sender As Object, e As EventArgs) Handles txtJamsostekAllowance.TextChanged
        Try

            Dim bool_Jamsostek As Boolean

            Dim d_Jamsostek As Double = 0


            Double.TryParse(txtJamsostekAllowance.Text, bool_Jamsostek)


            If bool_Jamsostek Then
                d_Jamsostek = Double.Parse(txtJamsostekAllowance.Text)
                txtJamsostekAllowance.Text = FormatNumber(txtJamsostekAllowance.Text, 0)
            Else
                txtJamsostekAllowance.Text = ""
            End If

            getTotalSalary()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub txtCooperativeAllowance_TextChanged(sender As Object, e As EventArgs) Handles txtCooperativeAllowance.TextChanged
        Try

            Dim bool_Cooperative As Boolean

            Dim d_Cooperative As Double = 0


            Double.TryParse(txtCooperativeAllowance.Text, bool_Cooperative)


            If bool_Cooperative Then
                d_Cooperative = Double.Parse(txtCooperativeAllowance.Text)
                txtCooperativeAllowance.Text = FormatNumber(txtCooperativeAllowance.Text, 0)
            Else
                txtCooperativeAllowance.Text = ""
            End If

            getTotalSalary()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub txtTHRAllowance_TextChanged(sender As Object, e As EventArgs) Handles txtTHRAllowance.TextChanged
        Try

            Dim bool_THR As Boolean

            Dim d_THR As Double = 0


            Double.TryParse(txtTHRAllowance.Text, bool_THR)


            If bool_THR Then
                d_THR = Double.Parse(txtTHRAllowance.Text)
                txtTHRAllowance.Text = FormatNumber(txtTHRAllowance.Text, 0)
            Else
                txtTHRAllowance.Text = ""
            End If

            getTotalSalary()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub CbTHROnly_CheckedChanged(sender As Object, e As EventArgs) Handles CbTHROnly.CheckedChanged
        If CbTHROnly.Checked = False Then
            txtTHRAllowance.Enabled = False
            PnlSalary.Visible = True
            pnlDetail.Visible = True
            PnlTHR.Visible = False
            txtBasicSalary.Text = FormatNumber(0, 0)
            lblTotalSalary.Text = FormatNumber(0, 0)
        Else
            PnlSalary.Visible = False
            pnlDetail.Visible = False
            PnlTHR.Visible = True
            txtTHRAllowance.Text = FormatNumber(0, 0)
            lblTotalSalary.Text = FormatNumber(0, 0)
        End If
    End Sub

    'Protected Sub btnAddOvertime_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddOvertime.Click
    '    Try
    '        strErrorMessage = ""

    '        If String.IsNullOrEmpty(hfOvertime.Value) Then
    '            strErrorMessage += "Overtime Code Must Be Filled In.<br />"
    '        End If

    '        If Not String.IsNullOrEmpty(strErrorMessage) Then
    '            Throw New Exception(strErrorMessage)
    '        End If

    '        Dim dtHeader As New DataTable
    '        dtHeader = ViewState("Overtime")

    '        For i As Integer = 0 To dtHeader.Rows.Count - 1
    '            If dtHeader.Rows(i).Item("Fk_TrHRDEmployeeOvertimeHeader").ToString = hfOvertime.Value Then
    '                If dtHeader.Rows(i).Item("OvertimeNo").ToString = txtOvertime.Text Then
    '                    If dtHeader.Rows(i).Item("PlantoStartOvertime").ToString = txtOvertimeStart.Text Then
    '                        If dtHeader.Rows(i).Item("PlantoEndOvertime").ToString = txtOvertimeEnd.Text Then
    '                            If dtHeader.Rows(i).Item("TotalPlanHourofOvertime").ToString = txtOvertimeTotalHour.Text Then

    '                            End If
    '                            Throw New Exception(strErrorMessage)
    '                        End If
    '                    End If
    '                End If
    '            End If

    '        Next



    '        Dim dr As DataRow
    '        dr = dtHeader.NewRow()
    '        dr("Fk_TrHRDEmployeeOvertimeHeader") = hfOvertime.Value
    '        dr("OvertimeNo") = txtOvertime.Text
    '        dr("PlantoStartOvertime") = txtOvertimeStart.Text
    '        dr("PlantoEndOvertime") = txtOvertimeEnd.Text
    '        dr("TotalPlanHourofOvertime") = txtOvertimeTotalHour.Text
    '        dtHeader.Rows.Add(dr)

    '        hfOvertime.Value = ""
    '        txtOvertime.Text = ""
    '        txtOvertimeStart.Text = ""
    '        txtOvertimeEnd.Text = ""
    '        txtOvertimeTotalHour.Text = ""


    '        If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
    '            dtHeader.Rows.RemoveAt(0)
    '        End If

    '        ViewState("Overtime") = dtHeader
    '        gvItem.DataSource = dtHeader
    '        gvItem.DataBind()





    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub
    'Protected Sub gvItem_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvItem.RowDataBound
    '    Try
    '        If e.Row.RowType = DataControlRowType.Footer Then

    '        End If
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub
    'Protected Sub gvItem_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvItem.RowDeleting
    '    Try
    '        Dim dtHeader As New DataTable
    '        dtHeader = ViewState("Overtime")
    '        Dim FkOvertimeHeader As String = dtHeader.Rows(e.RowIndex).Item("Fk_TrHRDEmployeeOvertimeHeader")

    '        dtHeader.Rows.RemoveAt(e.RowIndex)

    '        If dtHeader.Rows.Count = 0 Then
    '            dtHeader.Rows.Add()

    '            ViewState("Overtime") = dtHeader

    '            gvItem.DataSource = dtHeader
    '            gvItem.DataBind()
    '            gvItem.Rows(0).Cells(4).Visible = False
    '        Else
    '            ViewState("Overtime") = dtHeader
    '            gvItem.DataSource = dtHeader
    '            gvItem.DataBind()
    '        End If

    '    Catch ex As Exception
    '        Me.cvErrorMessage.IsValid = False
    '        Me.cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub



End Class

