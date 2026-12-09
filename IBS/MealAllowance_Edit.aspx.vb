Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class MealAllowance_Edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isEdit_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            lblJudul.Text = "Edit"


                            If String.IsNullOrEmpty(Session("MealEdit").ToString) Then
                                Response.Redirect("MealAllowance_View.aspx")
                            End If
                            Dim PkId As String = Session("MealEdit")


                            Dim cMealAllowance As New clsHRD
                            cMealAllowance.PkMeal = PkId
                            If cMealAllowance.RetrieveMealPK(strErrorMessage) Then
                                txtMealCode.Text = cMealAllowance.MealCode
                                txtMealName.Text = cMealAllowance.MealName
                                txtMealDescription.Text = cMealAllowance.MealDescription.Replace("[newline]", Environment.NewLine)
                                txtMealAllowance.Text = FormatNumber(cMealAllowance.MealAllowance, 0)

                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICBy = Session("UserPK")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx"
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

    Protected Sub btnCancel_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnCancel.Click
        Response.Redirect("MealAllowance_View.aspx")
    End Sub

    Protected Sub txtMealAllowance_TextChanged(ByVal sender As Object, ByVal e As EventArgs) Handles txtMealAllowance.TextChanged
        Call getNumber()
    End Sub

    Sub getNumber()
        Try

            Dim bool_Allowance As Boolean

            Dim d_Allowance As Double = 0


            Double.TryParse(txtMealAllowance.Text, bool_Allowance)


            If bool_Allowance Then
                d_Allowance = Double.Parse(txtMealAllowance.Text)
                txtMealAllowance.Text = FormatNumber(txtMealAllowance.Text, 0)
            Else
                txtMealAllowance.Text = ""
            End If

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtMealCode.Text) Then
                strErrorMessage += "Meal Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtMealName.Text) Then
                strErrorMessage += "Meal Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtMealAllowance.Text) Then
                strErrorMessage += "Meal Value Must Be Fill. <br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cMeal As New clsHRD
            cMeal.PkMeal = Session("MealEdit")
            cMeal.MealCode = txtMealCode.Text
            cMeal.MealName = txtMealName.Text
            cMeal.MealAllowance = txtMealAllowance.Text
            cMeal.MealDescription = txtMealDescription.Text
            cMeal.PICByMeal = Session("UserPK")

            If cMeal.CheckPayrollMealAllowanceUpdate(strErrorMessage) Then
                If cMeal.ResultMeal = 0 Then
                    If cMeal.EditPayrollMealAllowance(strErrorMessage) Then
                        Dim cAuditTrail As New clsHRD
                        cAuditTrail.Type = "Edit"
                        cAuditTrail.PICBy = Session("UserPK")
                        cAuditTrail.PICDate = Date.Now
                        cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx"
                        cAuditTrail.Description = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtMealCode.Text
                        If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("MealAllowance_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Meal Code Already Exist. Please Insert Different Meal Code.")
                End If
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

End Class