Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class OtherAllowance_Add
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                '                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & ".aspx'")
                For Each Row In dsData.Tables(0).Select("Link_Menu = 'OtherAllowance_View.aspx'")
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
            If String.IsNullOrEmpty(txtOtherCode.Text) Then
                strErrorMessage += "Other Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtOtherName.Text) Then
                strErrorMessage += "Other Name Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtOtherAllowance.Text) Then
                strErrorMessage += "Other Value Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cPayrollOtherAllowance As New clsHRD
            cPayrollOtherAllowance.OtherCode = txtOtherCode.Text
            cPayrollOtherAllowance.OtherDescription = txtOtherDescription.Text
            cPayrollOtherAllowance.OtherName = txtOtherName.Text
            cPayrollOtherAllowance.OtherAllowance = CDec(txtOtherAllowance.Text)
            cPayrollOtherAllowance.PICByOther = Session("UserPk")
            ' cPayrollOtherAllowance.PICName = Session("EmpName")
            If cPayrollOtherAllowance.CheckPayrollOtherAllowanceInsert(strErrorMessage) Then
                If cPayrollOtherAllowance.ResultOther = 0 Then
                    If cPayrollOtherAllowance.CreatePayrollOtherAllowance(strErrorMessage) Then
                        Dim cAuditTrail As New clsHRD
                        cAuditTrail.Type = "Create New"
                        cAuditTrail.PICBy = Session("UserPK")
                        cAuditTrail.PICDate = Date.Now
                        cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                        cAuditTrail.Description = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtOtherCode.Text
                        If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("OtherAllowance_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Other Allowance Already Exist.")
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
        Response.Redirect("OtherAllowance_View.aspx")
    End Sub

    Protected Sub txtOtherAllowance_TextChanged(ByVal sender As Object, ByVal e As EventArgs) Handles txtOtherAllowance.TextChanged
        Call getNumber()
    End Sub

    Sub getNumber()
        Try

            Dim bool_Allowance As Boolean

            Dim d_Allowance As Double = 0


            Double.TryParse(txtOtherAllowance.Text, bool_Allowance)


            If bool_Allowance Then
                d_Allowance = Double.Parse(txtOtherAllowance.Text)
                txtOtherAllowance.Text = FormatNumber(txtOtherAllowance.Text, 0)
            Else
                txtOtherAllowance.Text = ""
            End If

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

End Class