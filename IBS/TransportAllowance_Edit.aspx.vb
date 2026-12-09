Imports System.IO
Imports ClsMaxfoss

Public Class TransportAllowance_Edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String


    Sub getNumber()
        Try

            Dim bool_Allowance As Boolean

            Dim d_Allowance As Double = 0


            Double.TryParse(txtValue.Text, bool_Allowance)


            If bool_Allowance Then
                d_Allowance = Double.Parse(txtValue.Text)
                txtValue.Text = FormatNumber(txtValue.Text, 0)
            Else
                txtValue.Text = ""
            End If

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isEdit_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("TransportAllowanceEdit.Code").ToString) Then
                                Response.Redirect("TransportAllowance_View.aspx")
                            End If
                            Dim PkId As String = Session("TransportAllowanceEdit.Code")
                            Dim dsData1 As New DataSet

                            Dim cTransportAllowance As New clsHRD
                            cTransportAllowance.TransportAllowanceCode = PkId
                            If cTransportAllowance.RetrieveTransportAllowances(dsData1, strErrorMessage) Then
                                Session("TransportAllowanceEdit.Pk") = cTransportAllowance.PkTransportAllowance
                                txtCode.Text = cTransportAllowance.TransportAllowanceCode
                                txtName.Text = cTransportAllowance.TransportAllowanceName
                                txtValue.Text = FormatNumber(cTransportAllowance.ValueTransportAllowance, 0)
                                txtDescription.Text = cTransportAllowance.DescriptionTransportAllowance
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICByTransportAllowance = Session("UserPK")
                            cAuditTrail.PICDateTransportAllowance = Date.Now
                            cAuditTrail.PageTransportAllowance = Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx"
                            cAuditTrail.DescriptionTransportAllowance = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailTransportAllowance(strErrorMessage) Then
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

    Private Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("TransportAllowance_View.aspx")
    End Sub

    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtCode.Text) Then
                strErrorMessage += "Transport Allowance Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtName.Text) Then
                strErrorMessage += "Transport Allowance Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtValue.Text) Then
                strErrorMessage += "Value Must Be Filled In. <br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cAllowance As New clsHRD
            cAllowance.PkTransportAllowance = Session("TransportAllowanceEdit.Pk")
            cAllowance.TransportAllowanceCode = txtCode.Text
            cAllowance.TransportAllowanceName = txtName.Text
            cAllowance.ValueTransportAllowance = txtValue.Text
            cAllowance.DescriptionTransportAllowance = txtDescription.Text.Replace(Environment.NewLine, "[newline]")
            cAllowance.PICByTransportAllowance = Session("UserPK")
            cAllowance.PICDateTransportAllowance = Date.Now
            If cAllowance.EditTransportAllowance(strErrorMessage) Then
                Dim cAuditTrail As New clsHRD
                cAuditTrail.TypeTransportAllowance = "Edit"
                cAuditTrail.PICByTransportAllowance = Session("UserPK")
                cAuditTrail.PICDateTransportAllowance = Date.Now
                cAuditTrail.PageTransportAllowance = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionTransportAllowance = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCode.Text
                If Not cAuditTrail.CreateActionTrailTransportAllowance(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("TransportAllowance_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtValue_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValue.TextChanged
        Call getNumber()
    End Sub
End Class