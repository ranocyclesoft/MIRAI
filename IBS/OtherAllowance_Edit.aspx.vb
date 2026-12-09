Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class OtherAllowance_Edit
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


                            If String.IsNullOrEmpty(Session("OtherEdit").ToString) Then
                                Response.Redirect("OtherAllowance_View.aspx")
                            End If
                            Dim PkId As String = Session("OtherEdit")


                            Dim cOtherAllowance As New clsHRD
                            cOtherAllowance.PkOther = PkId
                            If cOtherAllowance.RetrieveOtherPK(strErrorMessage) Then
                                txtOtherCode.Text = cOtherAllowance.OtherCode
                                txtOtherName.Text = cOtherAllowance.OtherName
                                txtOtherDescription.Text = cOtherAllowance.OtherDescription.Replace("[newline]", Environment.NewLine)
                                txtOtherAllowance.Text = FormatNumber(cOtherAllowance.OtherAllowance, 0)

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



    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtOtherCode.Text) Then
                strErrorMessage += "Other Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtOtherName.Text) Then
                strErrorMessage += "Other Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtOtherAllowance.Text) Then
                strErrorMessage += "Other Value Must Be Fill. <br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cOther As New clsHRD
            cOther.PkOther = Session("OtherEdit")
            cOther.OtherCode = txtOtherCode.Text
            cOther.OtherName = txtOtherName.Text
            cOther.OtherAllowance = txtOtherAllowance.Text
            cOther.OtherDescription = txtOtherDescription.Text
            cOther.PICByOther = Session("UserPK")

            If cOther.CheckPayrollOtherAllowanceUpdate(strErrorMessage) Then
                If cOther.ResultOther = 0 Then
                    If cOther.EditPayrollOtherAllowance(strErrorMessage) Then
                        Dim cAuditTrail As New clsHRD
                        cAuditTrail.Type = "Edit"
                        cAuditTrail.PICBy = Session("UserPK")
                        cAuditTrail.PICDate = Date.Now
                        cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx"
                        cAuditTrail.Description = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtOtherCode.Text
                        If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("OtherAllowance_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Other Code Already Exist. Please Insert Different Other Code.")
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