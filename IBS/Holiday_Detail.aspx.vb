Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class Holiday_Detail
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

                            If String.IsNullOrEmpty(Session("Holiday_Detail.Pk")) Then
                                Response.Redirect("Holiday_View.aspx")
                            End If
                            Dim PkId As String = Session("Holiday_Detail.Pk")


                            txtHolidayCode.Enabled = False
                            txtHolidayName.Enabled = False
                            txtHolidayDate.Enabled = False
                            cbIsPublicHoliday.Enabled = False
                            txtDescription.Enabled = False


                            Dim cHoliday As New clsHRD
                            cHoliday.PkHoliday = PkId
                            If cHoliday.RetrieveHolidayPK(strErrorMessage) Then
                                txtHolidayCode.Text = cHoliday.HolidayCode
                                txtHolidayName.Text = cHoliday.HolidayName
                                txtHolidayDate.Text = cHoliday.HolidayDate.ToString("dd-MMM-yyyy")
                                cbIsPublicHoliday.Checked = cHoliday.IsPublicHoliday

                                txtDescription.Text = cHoliday.DescriptionHoliday.Replace("[newline]", Environment.NewLine)
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsAuditTrail
                            cAuditTrail.PICBy = Session("UserPK")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Detail.aspx"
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
        Response.Redirect("Holiday_View.aspx")
    End Sub
End Class