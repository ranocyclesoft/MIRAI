Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class Holiday_Edit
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

                            'btnDueDat.Attributes.Add("onclick", "javascript:popUpCalendar(this, document.getElementById('" & txtHolidayDate.ClientID & "'), 'dd-mmm-yyyy')")
                            'txtHolidayDate.Attributes.Add("readonly", "readonly")

                            If String.IsNullOrEmpty(Session("Holiday_Edit.Pk").ToString) Then
                                Response.Redirect("Holiday_View.aspx")
                            End If
                            Dim PkId As String = Session("Holiday_Edit.Pk")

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

                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICBy = Session("UserPK")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_Edit.aspx"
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

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtHolidayCode.Text) Then
                strErrorMessage += "Holiday Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtHolidayName.Text) Then
                strErrorMessage += "Holiday Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtHolidayDate.Text) Then
                strErrorMessage += "Holiday Date Must Be Fill. <br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cHoliday As New clsHRD
            cHoliday.Pk = Session("Holiday_Edit.Pk")
            cHoliday.HolidayCode = txtHolidayCode.Text
            cHoliday.HolidayName = txtHolidayName.Text
            cHoliday.HolidayDate = txtHolidayDate.Text

            cHoliday.IsPublicHoliday = cbIsPublicHoliday.Checked
            cHoliday.DescriptionHoliday = txtDescription.Text.Replace(Environment.NewLine, "[newline]")
            cHoliday.PICBy = Session("UserPK")

            If cHoliday.CheckHoliday(strErrorMessage) Then
                If cHoliday.Result = cHoliday.Pk Then
                    If cHoliday.EditHoliday(strErrorMessage) Then
                        Dim cAuditTrail As New clsHRD
                        cAuditTrail.Type = "Edit"
                        cAuditTrail.PICBy = Session("UserPK")
                        cAuditTrail.PICDate = Date.Now
                        cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_Edit.aspx"
                        cAuditTrail.Description = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtHolidayCode.Text
                        If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("Holiday_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Holiday Code Already Exist. Please Insert Different Holiday Code.")

                End If



                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class