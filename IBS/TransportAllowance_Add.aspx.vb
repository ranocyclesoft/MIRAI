Imports ClsMaxfoss
Imports System.IO
Public Class TransportAllowance_Add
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
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isAdd_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICByTransportAllowance = Session("UserPK")
                            cAuditTrail.PICDateTransportAllowance = Date.Now
                            cAuditTrail.PageTransportAllowance = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("PremiAllowance_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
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
            cAllowance.TransportAllowanceCode = txtCode.Text
            cAllowance.TransportAllowanceName = txtName.Text
            cAllowance.ValueTransportAllowance = txtValue.Text
            cAllowance.DescriptionTransportAllowance = txtDescription.Text.Replace(Environment.NewLine, "[newline]")
            cAllowance.PICByTransportAllowance = Session("UserPK")
            cAllowance.PICDateTransportAllowance = Date.Now
            If cAllowance.CheckTransportAllowance(strErrorMessage) Then
                If cAllowance.ResultTransportAllowance = 0 Then
                    If cAllowance.CreateTransportAllowance(strErrorMessage) Then
                        Dim cAuditTrail As New clsHRD
                        cAuditTrail.TypeTransportAllowance = "Create New"
                        cAuditTrail.PICByTransportAllowance = Session("UserPK")
                        cAuditTrail.PICDateTransportAllowance = Date.Now
                        cAuditTrail.PageTransportAllowance = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                        cAuditTrail.DescriptionTransportAllowance = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCode.Text
                        If Not cAuditTrail.CreateActionTrailTransportAllowance(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("TransportAllowance_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Transport Allowance Code Already Exist. Please Insert Different Transport Allowance Code.")
                End If
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtValue_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValue.TextChanged
        Call getnumber()
    End Sub
End Class