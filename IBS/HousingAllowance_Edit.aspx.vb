Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class HousingAllowance_Edit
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

                            
                            If String.IsNullOrEmpty(Session("HousingEdit").ToString) Then
                                Response.Redirect("HousingAllowance_View.aspx")
                            End If
                            Dim PkId As String = Session("HousingEdit")


                            Dim cHousingAllowance As New clsHRD
                            cHousingAllowance.PkHousing = PkId
                            If cHousingAllowance.RetrieveHousingPK(strErrorMessage) Then
                                txtHousingCode.Text = cHousingAllowance.HousingCode
                                txtHousingName.Text = cHousingAllowance.HousingName
                                txtHousingDescription.Text = cHousingAllowance.HousingDescription.Replace("[newline]", Environment.NewLine)
                                txtHousingAllowance.Text = FormatNumber(cHousingAllowance.HousingAllowance, 0)

                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICByHousing = Session("UserPK")
                            cAuditTrail.PICDateHousing = Date.Now
                            cAuditTrail.PageHousing = Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx"
                            cAuditTrail.HousingDescription = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailHousing(strErrorMessage) Then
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

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtHousingCode.Text) Then
                strErrorMessage += "Housing Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtHousingName.Text) Then
                strErrorMessage += "Housing Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtHousingAllowance.Text) Then
                strErrorMessage += "Value Must Be Filled In. <br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cHousing As New clsHRD
            cHousing.PkHousing = Session("HousingEdit")
            cHousing.HousingCode = txtHousingCode.Text
            cHousing.HousingName = txtHousingName.Text
            cHousing.HousingAllowance = txtHousingAllowance.Text
            cHousing.HousingDescription = txtHousingDescription.Text
            cHousing.PICByHousing = Session("UserPK")
            cHousing.PICDateHousing = Date.Now
            If cHousing.CheckPayrollHousingAllowanceUpdate(strErrorMessage) Then
                If cHousing.ResultHousing = 0 Then
                    If cHousing.EditPayrollHousingAllowance(strErrorMessage) Then
                        Dim cAuditTrail As New clsHRD
                        cAuditTrail.TypeHousing = "Edit"
                        cAuditTrail.PICByHousing = Session("UserPK")
                        cAuditTrail.PICDateHousing = Date.Now
                        cAuditTrail.PageHousing = Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx"
                        cAuditTrail.HousingDescription = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtHousingCode.Text
                        If Not cAuditTrail.CreateActionTrailHousing(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("HousingAllowance_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Housing Code Already Exist. Please Insert Different Housing Code.")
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