Imports ClsMaxfoss
Imports System.Data
Imports System.IO


Public Class OtherAllowance_Detail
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
                            lblJudul.Text = "Detail"

                            If String.IsNullOrEmpty(Session("OtherDetail")) Then
                                Response.Redirect("OtherAllowance_View.aspx")
                            End If
                            Dim PkId As String = Session("OtherDetail")

                            Dim cOtherAllowance As New clsHRD
                            cOtherAllowance.PkOther = PkId
                            If cOtherAllowance.RetrieveOtherPK(strErrorMessage) Then
                                txtOtherCode.Text = cOtherAllowance.OtherCode
                                txtOtherName.Text = cOtherAllowance.OtherName
                                txtOtherDescription.Text = cOtherAllowance.OtherDescription.Replace("[newline]", Environment.NewLine)
                                txtOtherAllowance.Text = FormatNumber(cOtherAllowance.OtherAllowance, 0)

                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            txtOtherCode.Enabled = False
                            txtOtherName.Enabled = False
                            txtOtherDescription.Enabled = False
                            txtOtherAllowance.Enabled = False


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
        Response.Redirect("Otherallowance_view.aspx")
    End Sub

End Class