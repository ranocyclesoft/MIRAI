Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Public Class PremiAllowance_Detail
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
                            If String.IsNullOrEmpty(Session("PremiAllowanceDetail.Code")) Then
                                Response.Redirect("PremiAllowance_View.aspx")
                            End If
                            Dim PkId As String = Session("PremiAllowanceDetail.Code")

                            Dim cPAllowance As New clsHRD
                            cPAllowance.PremiAllowanceCode = PkId
                            If cPAllowance.RetrievePremiAllowances(dsData, strErrorMessage) Then
                                txtAllowanceCode.Text = cPAllowance.PremiAllowanceCode
                                txtAllowanceName.Text = cPAllowance.PremiAllowanceName
                                txtValue.Text = FormatNumber(cPAllowance.ValuePremiAllowance, 0)
                                txtDescription.Text = cPAllowance.DescriptionPremiAllowance.Replace("[newline]", Environment.NewLine)
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICByPremiAllowance = Session("UserPK")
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
            'Call View()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBack.Click
        Response.Redirect("PremiAllowance_View.aspx")
    End Sub
    'Private Sub View()
    '    txtAllowanceCode.Enabled = False
    '    txtAllowanceName.Enabled = False
    '    txtValue.Enabled = False
    '    txtDescription.Enabled = False
    'End Sub
End Class