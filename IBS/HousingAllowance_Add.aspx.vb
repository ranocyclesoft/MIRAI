Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class HousingAllowance_Add
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                '                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & ".aspx'")
                For Each Row In dsData.Tables(0).Select("Link_Menu = 'HousingAllowance_View.aspx'")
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
            If String.IsNullOrEmpty(txtHousingCode.Text) Then
                strErrorMessage += "Housing Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtHousingName.Text) Then
                strErrorMessage += "Housing Name Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtHousingAllowance.Text) Then
                strErrorMessage += "Housing Value Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cPayrollHousingAllowance As New clsHRD
            cPayrollHousingAllowance.HousingCode = txtHousingCode.Text
            cPayrollHousingAllowance.HousingDescription = txtHousingDescription.Text
            cPayrollHousingAllowance.HousingName = txtHousingName.Text
            cPayrollHousingAllowance.HousingAllowance = CDec(txtHousingAllowance.Text)
            cPayrollHousingAllowance.PICByHousing = Session("UserPk")
            cPayrollHousingAllowance.PICDateHousing = Date.Now
            If cPayrollHousingAllowance.CheckPayrollHousingAllowanceInsert(strErrorMessage) Then
                If cPayrollHousingAllowance.ResultHousing = 0 Then
                    If cPayrollHousingAllowance.CreatePayrollHousingAllowance(strErrorMessage) Then
                        Dim cAuditTrail As New clsHRD
                        cAuditTrail.TypeHousing = "Create New"
                        cAuditTrail.PICByHousing = Session("UserPK")
                        cAuditTrail.PICDateHousing = Date.Now
                        cAuditTrail.PageHousing = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                        cAuditTrail.HousingDescription = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtHousingCode.Text
                        If Not cAuditTrail.CreateActionTrailHousing(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("HousingAllowance_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Housing Allowance Already Exist.")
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
        Response.Redirect("HousingAllowance_View.aspx")
    End Sub

    Protected Sub txtHousingAllowance_TextChanged(ByVal sender As Object, ByVal e As EventArgs) Handles txtHousingAllowance.TextChanged
        Call getNumber()
    End Sub

    Sub getNumber()
        Try

            Dim bool_Allowance As Boolean

            Dim d_Allowance As Double = 0


            Double.TryParse(txtHousingAllowance.Text, bool_Allowance)


            If bool_Allowance Then
                d_Allowance = Double.Parse(txtHousingAllowance.Text)
                txtHousingAllowance.Text = FormatNumber(txtHousingAllowance.Text, 0)
            Else
                txtHousingAllowance.Text = ""
            End If

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

End Class