Imports ClsMaxfoss
Imports System.Data
Imports System.IO


Public Class TenureAllowance_Add
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                '                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & ".aspx'")
                For Each Row In dsData.Tables(0).Select("Link_Menu = 'TenureAllowance_View.aspx'")
                    If Not Row.Item("isAdd_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            lblJudul.Text = "New"

                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICBy = Session("UserPK")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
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

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtTenureCode.Text) Then
                strErrorMessage += "Tenure Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtTenureAllowance.Text) Then
                strErrorMessage += "Value Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtTenureName.Text) Then
                strErrorMessage += "Tenure Name Allowance Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cPayrollTenureAllowance As New clsHRD
            cPayrollTenureAllowance.TenureCode = txtTenureCode.Text
            cPayrollTenureAllowance.TenureDescription = txtTenureDescription.Text
            cPayrollTenureAllowance.TenureName = txtTenureName.Text
            cPayrollTenureAllowance.TenureAllowance = CDec(txtTenureAllowance.Text)
            cPayrollTenureAllowance.PICByTenure = Session("UserPk")
            ' cPayrollTenureAllowance.PICName = Session("EmpName")
            If cPayrollTenureAllowance.CheckPayrollTenureAllowanceInsert(strErrorMessage) Then
                If cPayrollTenureAllowance.ResultTenure = 0 Then
                    If cPayrollTenureAllowance.CreatePayrollTenureAllowance(strErrorMessage) Then
                        Dim cAuditTrail As New clsHRD
                        cAuditTrail.Type = "Create New"
                        cAuditTrail.PICBy = Session("UserPK")
                        cAuditTrail.PICDate = Date.Now
                        cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                        cAuditTrail.Description = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtTenureCode.Text
                        If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("TenureAllowance_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Tenure Allowance Already Exist.")
                End If
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnCancel_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnCancel.Click
        Response.Redirect("TenureAllowance_View.aspx")
    End Sub

    Protected Sub txtTenureAllowance_TextChanged(ByVal sender As Object, ByVal e As EventArgs) Handles txtTenureAllowance.TextChanged
        Call getNumber()
    End Sub

    Sub getNumber()
        Try

            Dim bool_Allowance As Boolean

            Dim d_Allowance As Double = 0


            Double.TryParse(txtTenureAllowance.Text, bool_Allowance)


            If bool_Allowance Then
                d_Allowance = Double.Parse(txtTenureAllowance.Text)
                txtTenureAllowance.Text = FormatNumber(txtTenureAllowance.Text, 0)
            Else
                txtTenureAllowance.Text = ""
            End If

        Catch ex As Exception
            Throw ex
        End Try
    End Sub


End Class