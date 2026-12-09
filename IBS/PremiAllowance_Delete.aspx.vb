Imports System.IO
Imports ClsMaxfoss
Public Class PremiAllowance_Delete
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
                            If String.IsNullOrEmpty(Session("PremiAllowanceDelete.Code").ToString) Then
                                Response.Redirect("PremiAllowance_View.aspx")
                            End If
                            Dim PkId As String = Session("PremiAllowanceDelete.Code")

                            Dim cPAllowance As New clsHRD
                            cPAllowance.PremiAllowanceCode = PkId
                            If cPAllowance.RetrievePremiAllowances(dsData, strErrorMessage) Then
                                txtAllowanceCode.Text = cPAllowance.PremiAllowanceCode
                                txtAllowanceName.Text = cPAllowance.PremiAllowanceName
                                txtValue.Text = FormatNumber(cPAllowance.ValuePremiAllowance, 0)
                                If cPAllowance.DescriptionPremiAllowance.ToString <> Nothing Then
                                    txtDescription.Text = cPAllowance.DescriptionPremiAllowance.Replace("[newline]", Environment.NewLine)
                                End If

                                'hfPosition.Value = cDriver.FkPosition
                                'txtPosition.Text = cDriver.NamePosition
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICByPremiAllowance = Session("Allowancename")
                            cAuditTrail.PICDatePremiAllowance = Date.Now
                            cAuditTrail.PagePremiAllowance = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionPremiAllowance = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailPremiAllowance(strErrorMessage) Then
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
            Dim cPAllowance As New clsHRD
            cPAllowance.PremiAllowanceCode = Session("PremiAllowanceDelete.Code")
            cPAllowance.PICByPremiAllowance = Session("UserPK")
            cPAllowance.PICDatePremiAllowance = Date.Now
            If cPAllowance.CheckPremiAllowance(strErrorMessage) Then
                If cPAllowance.RemovePremiAllowance(strErrorMessage) Then
                    Dim cAuditTrail As New clsHRD
                    cAuditTrail.TypePremiAllowance = "Delete"
                    cAuditTrail.PICByPremiAllowance = Session("UserPK")
                    cAuditTrail.PICDatePremiAllowance = Date.Now
                    cAuditTrail.PagePremiAllowance = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                    cAuditTrail.DescriptionPremiAllowance = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtAllowanceCode.Text
                    If Not cAuditTrail.CreateActionTrailPremiAllowance(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If

                    Response.Redirect("PremiAllowance_View.aspx")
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
        Response.Redirect("PremiAllowance_View.aspx")
    End Sub
End Class