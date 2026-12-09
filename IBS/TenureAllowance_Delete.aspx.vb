Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class TenureAllowance_Delete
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

                            If String.IsNullOrEmpty(Session("TenureDelete")) Then
                                Response.Redirect("TenureAllowance_View.aspx")
                            End If
                            Dim PkId As String = Session("TenureDelete")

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


                            txtTenureCode.Enabled = False
                            txtTenureName.Enabled = False
                            txtTenureDescription.Enabled = False
                            txtTenureAllowance.Enabled = False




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
        Response.Redirect("Tenureallowance_view.aspx")
    End Sub

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnDelete.Click
        Try
            Dim cTenure As New clsHRD
            cTenure.PkTenure = Session("TenureDelete")
            cTenure.PICByTenure = Session("UserPK")

            If cTenure.RemovePayrollTenureAllowance(strErrorMessage) Then
                Dim cAuditTrail As New clsHRD
                cAuditTrail.Type = "Delete"
                cAuditTrail.PICBy = Session("UserPK")
                cAuditTrail.PICDate = Date.Now
                cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx"
                cAuditTrail.Description = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtTenureCode.Text

                If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("TenureAllowance_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class