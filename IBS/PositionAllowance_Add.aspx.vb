Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class PositionAllowance_Add
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                '                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & ".aspx'")
                For Each Row In dsData.Tables(0).Select("Link_Menu = 'PositionAllowance_View.aspx'")
                    If Not Row.Item("isAdd_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            lblJudul.Text = "New"

                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICByPosition = Session("UserPK")
                            cAuditTrail.PICDatePosition = Date.Now
                            cAuditTrail.PagePosition = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionPosition = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailPAllowance(strErrorMessage) Then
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
            If String.IsNullOrEmpty(txtPositionCode.Text) Then
                strErrorMessage += "Position Allowance Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtPositionName.Text) Then
                strErrorMessage += "Position Allowance Name Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtPositionAllowance.Text) Then
                strErrorMessage += "Position Value Allowance Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cPayrollPositionAllowance As New clsHRD
            cPayrollPositionAllowance.PositionCode = txtPositionCode.Text
            cPayrollPositionAllowance.DescriptionPosition = txtPositionDescription.Text
            cPayrollPositionAllowance.PositionName = txtPositionName.Text
            cPayrollPositionAllowance.PositionAllowance = CDec(txtPositionAllowance.Text)
            cPayrollPositionAllowance.PICByPosition = Session("UserPk")
            ' cPayrollPositionAllowance.PICName = Session("EmpName")
            If cPayrollPositionAllowance.CheckPayrollPositionAllowanceInsert(strErrorMessage) Then
                If cPayrollPositionAllowance.ResultPosition = 0 Then
                    If cPayrollPositionAllowance.CreatePayrollPositionAllowance(strErrorMessage) Then
                        Dim cAuditTrail As New clsHRD
                        cAuditTrail.TypePosition = "Create New"
                        cAuditTrail.PICByPosition = Session("UserPK")
                        cAuditTrail.PICDatePosition = Date.Now
                        cAuditTrail.PagePosition = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                        cAuditTrail.DescriptionPosition = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtPositionCode.Text
                        If Not cAuditTrail.CreateActionTrailPAllowance(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("PositionAllowance_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Position Allowance Already Exist.")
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
        Response.Redirect("PositionAllowance_View.aspx")
    End Sub

    Protected Sub txtPositionAllowance_TextChanged(ByVal sender As Object, ByVal e As EventArgs) Handles txtPositionAllowance.TextChanged
        Call getNumber()
    End Sub

    Sub getNumber()
        Try

            Dim bool_Allowance As Boolean

            Dim d_Allowance As Double = 0


            Double.TryParse(txtPositionAllowance.Text, bool_Allowance)


            If bool_Allowance Then
                d_Allowance = Double.Parse(txtPositionAllowance.Text)
                txtPositionAllowance.Text = FormatNumber(txtPositionAllowance.Text, 0)
            Else
                txtPositionAllowance.Text = ""
            End If

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

End Class