Imports System.IO
Imports ClsMaxfoss
Public Class TransportAllowance_Delete
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("TransportAllowanceDelete.Code").ToString) Then
                                Response.Redirect("TransportAllowance_View.aspx")
                            End If
                            Dim PkId As String = Session("TransportAllowanceDelete.Code")

                            Dim TAllowance As New clsHRD
                            TAllowance.TransportAllowanceCode = PkId
                            If TAllowance.RetrieveTransportAllowances(dsData, strErrorMessage) Then
                                txtAllowanceCode.Text = TAllowance.TransportAllowanceCode
                                txtAllowanceName.Text = TAllowance.TransportAllowanceName
                                txtValue.Text = FormatNumber(TAllowance.ValueTransportAllowance, 0)
                                If TAllowance.DescriptionTransportAllowance.ToString <> Nothing Then
                                    txtDescription.Text = TAllowance.DescriptionTransportAllowance.Replace("[newline]", Environment.NewLine)
                                End If

                                'hfPosition.Value = cDriver.FkPosition
                                'txtPosition.Text = cDriver.NamePosition
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICByTransportAllowance = Session("Allowancename")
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

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try
            Dim TAllowance As New clsHRD
            TAllowance.TransportAllowanceCode = Session("TransportAllowanceDelete.Code")
            TAllowance.PICByTransportAllowance = Session("UserPK")
            TAllowance.PICDateTransportAllowance = Date.Now
            TAllowance.TransportAllowanceName = txtAllowanceName.Text
            TAllowance.ValueTransportAllowance = txtValue.Text
            TAllowance.DescriptionTransportAllowance = txtDescription.Text
            If TAllowance.CheckTransportAllowance(strErrorMessage) Then
                If TAllowance.RemoveTransportAllowance(strErrorMessage) Then
                    Dim cAuditTrail As New clsHRD
                    cAuditTrail.TypeTransportAllowance = "Delete"
                    cAuditTrail.PICByTransportAllowance = Session("UserPK")
                    cAuditTrail.PICDateTransportAllowance = Date.Now
                    cAuditTrail.PageTransportAllowance = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                    cAuditTrail.DescriptionTransportAllowance = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtAllowanceCode.Text
                    If Not cAuditTrail.CreateActionTrailTransportAllowance(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If

                    Response.Redirect("TransportAllowance_View.aspx")
                Else
                    Throw New Exception(strErrorMessage)
                End If
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("TransportAllowance_View.aspx")
    End Sub
End Class