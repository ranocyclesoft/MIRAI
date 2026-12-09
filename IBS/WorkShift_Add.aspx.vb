Imports System.IO
Imports ClsMaxfoss

Public Class WorkShift_Add
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isAdd_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICByShift = Session("UserPK")
                            cAuditTrail.PICDateShift = Date.Now
                            cAuditTrail.PageShift = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionShift = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailShift(strErrorMessage) Then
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("~/WorkShift_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtShiftCode.Text) Then
                strErrorMessage += "Premi Allowance Code Must Be Filled In.<br />"
            End If
            
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cShift As New clsHRD
            cShift.ShiftCode = txtShiftCode.Text
            cShift.ShiftType = RdbType.SelectedValue
            cShift.ShiftStartTime = tpStart.Hour & ":" & tpStart.Minute & ":00"
            cShift.ShiftEndTime = tpEnd.Hour & ":" & tpEnd.Minute & ":00"
            cShift.DescriptionShift = txtWarehouseDescription.Text.Replace(Environment.NewLine, "[newline]")
            cShift.PICByShift = Session("UserPK")
            cShift.PICDateShift = Date.Now
            If cShift.CheckShift(strErrorMessage) Then
                If cShift.ResultShift = 0 Then
                    If cShift.CreateShift(strErrorMessage) Then
                        Dim cAuditTrail As New clsHRD
                        cAuditTrail.TypeShift = "Create New"
                        cAuditTrail.PICByShift = Session("UserPK")
                        cAuditTrail.PICDateShift = Date.Now
                        cAuditTrail.PageShift = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                        cAuditTrail.DescriptionShift = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtShiftCode.Text
                        If Not cAuditTrail.CreateActionTrailShift(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("Shift_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Premi Allowance Code Already Exist. Please Insert Different Premi Allowance Code.")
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