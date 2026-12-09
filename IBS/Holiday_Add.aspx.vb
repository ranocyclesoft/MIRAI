Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class Holiday_New
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = 'Holiday_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            lblJudul.Text = "New"


                            'btnDueDate.Attributes.Add("onclick", "javascript:popUpCalendar(this, document.getElementById('" & txtHolidayDate.ClientID & "'), 'dd-mmm-yyyy')")
                            'txtHolidayDate.Attributes.Add("readonly", "readonly")

                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICBy = Session("UserPK")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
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

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnSave.Click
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
            cHoliday.HolidayCode = txtHolidayCode.Text
            cHoliday.HolidayName = txtHolidayName.Text
            cHoliday.IsPublicHoliday = cbIsPublicHoliday.Checked
            cHoliday.HolidayDate = txtHolidayDate.Text
            cHoliday.DescriptionHoliday = txtDescription.Text.Replace(Environment.NewLine, "[newline]")
            cHoliday.PICBy = Session("UserPK")
            If cHoliday.CheckHoliday(strErrorMessage) Then
                If cHoliday.CheckHolidayDate(strErrorMessage) Then
                    If cHoliday.Result = 0 Then
                        If cHoliday.CreateHoliday(strErrorMessage) Then
                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.Type = "Create New"
                            cAuditTrail.PICBy = Session("UserPK")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                            cAuditTrail.Description = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtHolidayCode.Text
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

                Else
                    Throw New Exception("Holiday Date Already Exist. Please Insert Different Holiday Date.")
                End If
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class