Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Public Class TransportAllowance_Detail
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("TransportAllowanceDetail.Code")) Then
                                Response.Redirect("TransportAllowance_View.aspx")
                            End If
                            Dim PkId As String = Session("TransportAllowanceDetail.Code")

                            Dim cTransportAllowance As New clsHRD
                            cTransportAllowance.TransportAllowanceCode = PkId
                            If cTransportAllowance.RetrieveTransportAllowances(dsData, strErrorMessage) Then
                                Session("TransportAllowanceDetil.Pk") = cTransportAllowance.PkTransportAllowance
                                txtAllowanceCode.Text = cTransportAllowance.TransportAllowanceCode
                                txtAllowanceName.Text = cTransportAllowance.TransportAllowanceName
                                txtValue.Text = FormatNumber(cTransportAllowance.ValueTransportAllowance, 0)
                                txtDescription.Text = cTransportAllowance.DescriptionTransportAllowance
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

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
            'view()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBack.Click
        Response.Redirect("TransportAllowance_View.aspx")
    End Sub

    'Private Sub view()
    '    txtAllowanceCode.Enabled = False
    '    txtAllowanceName.Enabled = False
    '    txtValue.Enabled = False
    '    txtDescription.Enabled = False
    'End Sub
End Class