Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class MealAllowance_Delete
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isDelete_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            lblJudul.Text = "Delete"

                            If String.IsNullOrEmpty(Session("MealDelete")) Then
                                Response.Redirect("MealAllowance_View.aspx")
                            End If
                            Dim PkId As String = Session("MealDelete")

                            Dim cMealAllowance As New clsHRD
                            cMealAllowance.PkMeal = PkId
                            If cMealAllowance.RetrieveMealPK(strErrorMessage) Then
                                txtMealCode.Text = cMealAllowance.MealCode
                                txtMealName.Text = cMealAllowance.MealName
                                txtMealAllowance.Text = FormatNumber(cMealAllowance.MealAllowance, 0)
                                txtMealDescription.Text = cMealAllowance.MealDescription.Replace("[newline]", Environment.NewLine)

                            Else
                                Throw New Exception(strErrorMessage)
                            End If


                            txtMealCode.Enabled = False
                            txtMealName.Enabled = False
                            txtMealDescription.Enabled = False
                            txtMealAllowance.Enabled = False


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
        Response.Redirect("Mealallowance_view.aspx")
    End Sub

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnDelete.Click
        Try
            Dim cMeal As New clsHRD
            cMeal.PkMeal = Session("MealDelete")
            cMeal.PICByMeal = Session("UserPK")

            If cMeal.RemovePayrollMealAllowance(strErrorMessage) Then
                Dim cAuditTrail As New clsHRD
                cAuditTrail.Type = "Delete"
                cAuditTrail.PICBy = Session("UserPK")
                cAuditTrail.PICDate = Date.Now
                cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx"
                cAuditTrail.Description = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtMealCode.Text

                If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("MealAllowance_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class