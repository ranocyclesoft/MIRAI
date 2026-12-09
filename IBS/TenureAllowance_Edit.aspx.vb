Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class TenureAllowance_Edit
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


                            If String.IsNullOrEmpty(Session("TenureEdit").ToString) Then
                                Response.Redirect("TenureAllowance_View.aspx")
                            End If
                            Dim PkId As String = Session("TenureEdit")


                            Dim cTenureAllowance As New clsHRD
                            cTenureAllowance.PkTenure = PkId
                            If cTenureAllowance.RetrieveTenurePK(strErrorMessage) Then
                                txtTenureCode.Text = cTenureAllowance.TenureCode
                                txtTenureName.Text = cTenureAllowance.TenureName
                                txtTenureDescription.Text = cTenureAllowance.TenureDescription.Replace("[newline]", Environment.NewLine)
                                txtTenureAllowance.Text = FormatNumber(cTenureAllowance.TenureAllowance, 0)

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



    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtTenureCode.Text) Then
                strErrorMessage += "Tenure Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtTenureName.Text) Then
                strErrorMessage += "Tenure Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtTenureAllowance.Text) Then
                strErrorMessage += "Tenure Value Allowance Must Be Fill. <br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cTenure As New clsHRD
            cTenure.PkTenure = Session("TenureEdit")
            cTenure.TenureCode = txtTenureCode.Text
            cTenure.TenureName = txtTenureName.Text
            cTenure.TenureAllowance = txtTenureAllowance.Text
            cTenure.TenureDescription = txtTenureDescription.Text
            cTenure.PICByTenure = Session("UserPK")

            If cTenure.CheckPayrollTenureAllowanceUpdate(strErrorMessage) Then
                If cTenure.ResultTenure = 0 Then
                    If cTenure.EditPayrollTenureAllowance(strErrorMessage) Then
                        Dim cAuditTrail As New clsHRD
                        cAuditTrail.Type = "Edit"
                        cAuditTrail.PICBy = Session("UserPK")
                        cAuditTrail.PICDate = Date.Now
                        cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx"
                        cAuditTrail.Description = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtTenureCode.Text
                        If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("TenureAllowance_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Tenure Code Already Exist. Please Insert Different Tenure Code.")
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