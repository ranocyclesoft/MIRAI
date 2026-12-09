Imports ClsMaxfoss
Imports System.Data
Imports System.IO


Public Class HousingAllowance_Detail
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

                            If String.IsNullOrEmpty(Session("HousingDetail")) Then
                                Response.Redirect("HousingAllowance_View.aspx")
                            End If
                            Dim PkId As String = Session("HousingDetail")

                            Dim cHousingAllowance As New clsHRD
                            cHousingAllowance.PkHousing = PkId
                            If cHousingAllowance.RetrieveHousingPK(strErrorMessage) Then
                                txtHousingCode.Text = cHousingAllowance.HousingCode
                                txtHousingName.Text = cHousingAllowance.HousingName
                                txtHousingAllowance.Text = FormatNumber(cHousingAllowance.HousingAllowance, 0)
                                txtHousingDescription.Text = cHousingAllowance.HousingDescription.Replace("[newline]", Environment.NewLine)

                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            txtHousingCode.Enabled = False
                            txtHousingName.Enabled = False
                            txtHousingDescription.Enabled = False
                            txtHousingAllowance.Enabled = False


                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICByHousing = Session("UserPK")
                            cAuditTrail.PICDateHousing = Date.Now
                            cAuditTrail.PageHousing = Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx"
                            cAuditTrail.HousingDescription = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailHousing(strErrorMessage) Then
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
        Response.Redirect("housingallowance_view.aspx")
    End Sub
End Class