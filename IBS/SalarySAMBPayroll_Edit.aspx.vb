Imports ClsMaxfoss
Imports System.IO
Imports System.Data
Public Class SalarySAMBPayroll_Edit
    Inherits System.Web.UI.Page
    'Private logger As NLog.Logger = NLog.LogManager.GetCurrentClassLogger()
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



                            If String.IsNullOrEmpty(Session("SalarySAMBPayrollEdit.Pk").ToString) Then
                                Response.Redirect("SalarySAMBPayroll_View.aspx")
                            End If

                            Dim PkId As String = Session("SalarySAMBPayrollEdit.Pk")

                            Dim cSAMBPayroll As New SAMBPayroll

                            cSAMBPayroll.Pk = PkId
                            If cSAMBPayroll.RetrieveSalarySAMBPayrollbypk(strErrorMessage) Then
                                txtNIK.Text = cSAMBPayroll.NIK
                                txtEmployeeName.Text = cSAMBPayroll.EmployeeName
                                hfPosition.Value = cSAMBPayroll.Fk_MsPosition
                                txtPosition.Text = cSAMBPayroll.PositionName
                                rdbTaxStatus.SelectedValue = cSAMBPayroll.TaxStatus
                                ddlBatch.SelectedValue = cSAMBPayroll.Grade
                                txtBasicSalary.Text = cSAMBPayroll.BasicSalary
                                txtContractAllowance.Text = cSAMBPayroll.ContractAllowance
                                txtMealAllowance.Text = cSAMBPayroll.MealAllowanceSalary
                                txtEmploymentAllowance.Text = cSAMBPayroll.EmploymentAllowance
                                txtPositionAllowance.Text = cSAMBPayroll.PositionAllowanceSalary
                                txtPremiAllowance.Text = cSAMBPayroll.PremiAllowance
                                txtOvertimeAllowance.Text = cSAMBPayroll.OvertimeAllowance
                                txtOthersAllowance.Text = cSAMBPayroll.OthersAllowance
                                txtJamsostekAllowance.Text = cSAMBPayroll.JamsostekAllowance
                                lblTotalSalary.Text = FormatNumber(cSAMBPayroll.TotalSalary, 2)
                                txtDescription.Text = cSAMBPayroll.DescriptionSalary.Replace("[newline]", Environment.NewLine)
                            End If

                            getTotalSalary()
                            getSalary()

                            Dim cAuditTrail As New SAMBPayroll
                            cAuditTrail.PICBy = Session("UserPK")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                            cAuditTrail.DescriptionSalary = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailSalarySAMBPayroll(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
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
        Response.Redirect("SalarySAMBPayroll_View.aspx")
    End Sub

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""

            If String.IsNullOrEmpty(txtBasicSalary.Text) Then
                strErrorMessage += "Basic Salary Must Be Filled In.<br />"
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
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cSAMBPayroll As New SAMBPayroll
            cSAMBPayroll.Pk = Session("SalarySAMBPayrollEdit.Pk")
            cSAMBPayroll.TaxStatus = rdbTaxStatus.SelectedValue
            cSAMBPayroll.Grade = ddlBatch.SelectedValue
            cSAMBPayroll.BasicSalary = FormatNumber(txtBasicSalary.Text, 0)
            cSAMBPayroll.ContractAllowance = FormatNumber(txtContractAllowance.Text, 0)
            cSAMBPayroll.MealAllowanceSalary = FormatNumber(txtMealAllowance.Text, 0)
            cSAMBPayroll.EmploymentAllowance = FormatNumber(txtEmploymentAllowance.Text, 0)
            cSAMBPayroll.PositionAllowanceSalary = FormatNumber(txtPositionAllowance.Text, 0)
            cSAMBPayroll.PremiAllowance = FormatNumber(txtPremiAllowance.Text, 0)
            cSAMBPayroll.OvertimeAllowance = FormatNumber(txtOvertimeAllowance.Text, 0)
            cSAMBPayroll.OthersAllowance = FormatNumber(txtOthersAllowance.Text, 0)
            cSAMBPayroll.JamsostekAllowance = FormatNumber(txtJamsostekAllowance.Text, 0)
            cSAMBPayroll.TotalSalary = FormatNumber(lblTotalSalary.Text, 0)
            cSAMBPayroll.DescriptionSalary = txtDescription.Text
            cSAMBPayroll.PICBy = Session("UserPK")
            cSAMBPayroll.PICDate = Date.Now
            If cSAMBPayroll.EditSalarySAMBPayroll(strErrorMessage) Then
                Dim cAuditTrail As New clsHRD
                cAuditTrail.TypeSalary = "Edit"
                cAuditTrail.PICBySalary = Session("UserPK")
                cAuditTrail.PicDateSalary = Date.Now
                cAuditTrail.PageSalary = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                cAuditTrail.DescriptionSalary = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtNIK.Text
                If Not cAuditTrail.CreateActionTrailSalary(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("SalarySAMBPayroll_View.aspx")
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
            Dim bool_Overtime As Boolean
            Dim bool_Other As Boolean
            Dim bool_Jamsostek As Boolean
            Dim bool_TotalSalary As Boolean


            Dim d_BasicSalary As Double = 0
            Dim d_Contract As Double = 0
            Dim d_Meal As Double = 0
            Dim d_Employment As Double = 0
            Dim d_Position As Double = 0
            Dim d_Premi As Double = 0
            Dim d_Overtime As Double = 0
            Dim d_Other As Double = 0
            Dim d_Jamsostek As Double = 0
            Dim d_TotalSalary As Double = 0


            Double.TryParse(txtBasicSalary.Text, bool_BasicSalary)
            Double.TryParse(txtContractAllowance.Text, bool_Contract)
            Double.TryParse(txtMealAllowance.Text, bool_Meal)
            Double.TryParse(txtEmploymentAllowance.Text, bool_Employment)
            Double.TryParse(txtPositionAllowance.Text, bool_Position)
            Double.TryParse(txtPremiAllowance.Text, bool_Premi)
            Double.TryParse(txtOvertimeAllowance.Text, bool_Overtime)
            Double.TryParse(txtOthersAllowance.Text, bool_Other)
            Double.TryParse(txtJamsostekAllowance.Text, bool_Jamsostek)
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

            If bool_Other Then
                d_Other = Double.Parse(txtOthersAllowance.Text)
                txtOthersAllowance.Text = FormatNumber(txtOthersAllowance.Text, 0)
            Else
                txtOthersAllowance.Text = FormatNumber(0, 0)
            End If

            If bool_Overtime Then
                d_Overtime = Double.Parse(txtOvertimeAllowance.Text)
                txtOvertimeAllowance.Text = FormatNumber(txtOvertimeAllowance.Text, 0)
            Else
                txtOvertimeAllowance.Text = FormatNumber(0, 0)
            End If

            If bool_Jamsostek Then
                d_Jamsostek = Double.Parse(txtJamsostekAllowance.Text)
                txtJamsostekAllowance.Text = FormatNumber(txtJamsostekAllowance.Text, 0)
            Else
                txtJamsostekAllowance.Text = FormatNumber(0, 0)
            End If

            If bool_TotalSalary Then
                d_TotalSalary = Double.Parse(lblTotalSalary.Text)
                lblTotalSalary.Text = FormatNumber(lblTotalSalary.Text, 0)
            Else
                lblTotalSalary.Text = FormatNumber(0, 0)
            End If


            lblTotalSalary.Text = CDec(txtBasicSalary.Text) + CDec(txtContractAllowance.Text) + CDec(txtMealAllowance.Text) + CDec(txtEmploymentAllowance.Text) + CDec(txtPositionAllowance.Text) + CDec(txtPremiAllowance.Text) + CDec(txtOvertimeAllowance.Text) + CDec(txtOthersAllowance.Text) - CDec(txtJamsostekAllowance.Text)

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
            Dim bool_Overtime As Boolean
            Dim bool_Other As Boolean
            Dim bool_Jamsostek As Boolean
            Dim bool_TotalSalary As Boolean


            Dim d_BasicSalary As Double = 0
            Dim d_Contract As Double = 0
            Dim d_Meal As Double = 0
            Dim d_Employment As Double = 0
            Dim d_Position As Double = 0
            Dim d_Premi As Double = 0
            Dim d_Overtime As Double = 0
            Dim d_Other As Double = 0
            Dim d_Jamsostek As Double = 0
            Dim d_TotalSalary As Double = 0


            Double.TryParse(txtBasicSalary.Text, bool_BasicSalary)
            Double.TryParse(txtContractAllowance.Text, bool_Contract)
            Double.TryParse(txtMealAllowance.Text, bool_Meal)
            Double.TryParse(txtEmploymentAllowance.Text, bool_Employment)
            Double.TryParse(txtPositionAllowance.Text, bool_Position)
            Double.TryParse(txtPremiAllowance.Text, bool_Premi)
            Double.TryParse(txtOvertimeAllowance.Text, bool_Overtime)
            Double.TryParse(txtOthersAllowance.Text, bool_Other)
            Double.TryParse(txtJamsostekAllowance.Text, bool_Jamsostek)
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

            If bool_Other Then
                d_Other = Double.Parse(txtOthersAllowance.Text)
                txtOthersAllowance.Text = FormatNumber(txtOthersAllowance.Text, 0)
            Else
                txtOthersAllowance.Text = FormatNumber(0, 0)
            End If

            If bool_Overtime Then
                d_Overtime = Double.Parse(txtOvertimeAllowance.Text)
                txtOvertimeAllowance.Text = FormatNumber(txtOvertimeAllowance.Text, 0)
            Else
                txtOvertimeAllowance.Text = FormatNumber(0, 0)
            End If

            If bool_Jamsostek Then
                d_Jamsostek = Double.Parse(txtJamsostekAllowance.Text)
                txtJamsostekAllowance.Text = FormatNumber(txtJamsostekAllowance.Text, 0)
            Else
                txtJamsostekAllowance.Text = FormatNumber(0, 0)
            End If

            If bool_TotalSalary Then
                d_TotalSalary = Double.Parse(lblTotalSalary.Text)
                lblTotalSalary.Text = FormatNumber(lblTotalSalary.Text, 0)
            Else
                lblTotalSalary.Text = FormatNumber(0, 0)
            End If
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
    Protected Sub txtOvertimeAllowance_TextChanged(sender As Object, e As EventArgs) Handles txtOvertimeAllowance.TextChanged
        Try

            Dim bool_Overtime As Boolean

            Dim d_Overtime As Double = 0


            Double.TryParse(txtOvertimeAllowance.Text, bool_Overtime)


            If bool_Overtime Then
                d_Overtime = Double.Parse(txtOvertimeAllowance.Text)
                txtOvertimeAllowance.Text = FormatNumber(txtOvertimeAllowance.Text, 0)
            Else
                txtOvertimeAllowance.Text = ""
            End If

            getTotalSalary()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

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
End Class