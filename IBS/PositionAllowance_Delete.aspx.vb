Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class PositionAllowance_Delete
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

                            If String.IsNullOrEmpty(Session("PositionDelete")) Then
                                Response.Redirect("PositionAllowance_View.aspx")
                            End If
                            Dim PkId As String = Session("PositionDelete")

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
        Response.Redirect("Positionallowance_view.aspx")
    End Sub

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnDelete.Click
        Try
            Dim cPosition As New clsHRD
            cPosition.PkPosition = Session("PositionDelete")
            cPosition.PICByPosition = Session("UserPK")

            If cPosition.RemovePayrollPositionAllowance(strErrorMessage) Then
                Dim cAuditTrail As New clsHRD
                cAuditTrail.Type = "Delete"
                cAuditTrail.PICBy = Session("UserPK")
                cAuditTrail.PICDate = Date.Now
                cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx"
                cAuditTrail.Description = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtPositionCode.Text

                If Not cAuditTrail.CreateActionTrailPAllowance(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("PositionAllowance_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class