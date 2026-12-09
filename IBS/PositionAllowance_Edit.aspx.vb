Imports ClsMaxfoss
Imports System.Data
Imports System.IO


Public Class PositionAllowance_Edit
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


                            If String.IsNullOrEmpty(Session("PositionEdit").ToString) Then
                                Response.Redirect("PositionAllowance_View.aspx")
                            End If
                            Dim PkId As String = Session("PositionEdit")


                            Dim cPositionAllowance As New clsHRD
                            cPositionAllowance.PkPosition = PkId
                            If cPositionAllowance.RetrievePositionPK(strErrorMessage) Then
                                txtPositionCode.Text = cPositionAllowance.PositionCode
                                txtPositionName.Text = cPositionAllowance.PositionName
                                txtPositionDescription.Text = cPositionAllowance.DescriptionPosition.Replace("[newline]", Environment.NewLine)
                                txtPositionAllowance.Text = FormatNumber(cPositionAllowance.PositionAllowance, 0)

                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICByPosition = Session("UserPK")
                            cAuditTrail.PICDatePosition = Date.Now
                            cAuditTrail.PagePosition = Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx"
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

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtPositionCode.Text) Then
                strErrorMessage += "Position Allowance Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtPositionName.Text) Then
                strErrorMessage += "Position Allowance Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtPositionAllowance.Text) Then
                strErrorMessage += "Position Value Allowance Must Be Fill. <br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cPosition As New clsHRD
            cPosition.PkPosition = Session("PositionEdit")
            cPosition.PositionCode = txtPositionCode.Text
            cPosition.PositionName = txtPositionName.Text
            cPosition.PositionAllowance = txtPositionAllowance.Text
            cPosition.DescriptionPosition = txtPositionDescription.Text
            cPosition.PICByPosition = Session("UserPK")

            If cPosition.CheckPayrollPositionAllowanceUpdate(strErrorMessage) Then
                If cPosition.ResultPosition = 0 Then
                    If cPosition.EditPayrollPositionAllowance(strErrorMessage) Then
                        Dim cAuditTrail As New clsHRD
                        cAuditTrail.TypePosition = "Edit"
                        cAuditTrail.PICByPosition = Session("UserPK")
                        cAuditTrail.PICDatePosition = Date.Now
                        cAuditTrail.PagePosition = Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx"
                        cAuditTrail.DescriptionPosition = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtPositionCode.Text
                        If Not cAuditTrail.CreateActionTrailPAllowance(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("PositionAllowance_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Position Code Already Exist. Please Insert Different Position Code.")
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