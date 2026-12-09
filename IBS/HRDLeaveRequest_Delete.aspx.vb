Imports System.IO
Imports ClsMaxfoss
Imports System.Data.SqlClient

Public Class HRDLeaveRequest_Delete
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
                            'GetAnnualLeaveRemaining(Session("Username"))
                            If String.IsNullOrEmpty(Session("HRDLeaveRequest_Delete.Pk")) Then
                                Response.Redirect("HRDLeaveRequest_View.aspx")
                            End If
                            Dim PkId As String = Session("HRDLeaveRequest_Delete.Pk")

                            Dim cLeaveRequest As New clsHRD
                            cLeaveRequest.PKLeaveRequest = PkId
                            If cLeaveRequest.RetrieveLeaveRequests(dsData, strErrorMessage) Then
                                txtNo.Text = cLeaveRequest.CodeLeaveRequest
                                txtdateleave.Text = cLeaveRequest.DateLeaveRequest.ToString("dd-MMM-yyyy")
                                txtCodeEmployee.Text = cLeaveRequest.CodeEmployeeLeaveRequest
                                hfName.Value = cLeaveRequest.FKNameLeaveRequest
                                txtname.Text = cLeaveRequest.NameEmployeeLeaveRequest
                                hfdepartment.Value = cLeaveRequest.FKDepartmentLeaveRequest
                                txtdepartment.Text = cLeaveRequest.DepartmentLeaveRequest
                                txtAnnualLeaveRemaining.Text = CDec(cLeaveRequest.AnnualLeaveRemaining).ToString("N1")
                                ddlLeaveType.SelectedValue = cLeaveRequest.LeaveType
                                If ddlLeaveType.SelectedValue = 1 Then
                                    TrSpecialLeaveType.Visible = True
                                    trLeaveEndDate.Visible = False
                                Else
                                    TrSpecialLeaveType.Visible = False
                                    trLeaveEndDate.Visible = True
                                End If
                                If cLeaveRequest.isHalfDay Then
                                    ChxHalfDay.Checked = True
                                Else
                                    ChxHalfDay.Checked = False
                                End If
                                ddlSpecialLeaveType.SelectedValue = cLeaveRequest.SpecialLeaveType
                                txtStartDate.Text = cLeaveRequest.LeaveStartDate.ToString("dd-MMM-yyyy")
                                txtEnddate.Text = cLeaveRequest.LeaveEndDate.ToString("dd-MMM-yyyy")
                                txtreason.Text = cLeaveRequest.LeaveReason
                                txtMobilePhone.Text = cLeaveRequest.MobilePhone
                                txtReplacementDuringLeave.Text = cLeaveRequest.ReplacementDuringLeave
                                txtdatechange.Text = cLeaveRequest.DateChange
                                txtreplacedate.Text = cLeaveRequest.DateReplace
                                If ddlSpecialLeaveType.SelectedValue = 5 Then
                                    'upDetailLeaveRequest.Visible = False
                                    trLeaveEndDate.Visible = False
                                    trStarttime.Visible = False
                                    ChxHalfDay.Visible = False
                                    ChxHalfDay.Checked = False
                                    trReason.Visible = False
                                    trPhone.Visible = False
                                    trReplace.Visible = False
                                    FlUtility.Visible = True
                                    tr2.Visible = True
                                    tr3.Visible = True
                                    trAnnual.Visible = False
                                Else
                                    trLeaveEndDate.Visible = True
                                    trStarttime.Visible = True
                                    ChxHalfDay.Visible = False
                                    ChxHalfDay.Checked = False
                                    txtreason.Visible = True
                                    txtMobilePhone.Visible = True
                                    txtReplacementDuringLeave.Visible = True
                                    FlUtility.Visible = False
                                    tr2.Visible = False
                                    tr3.Visible = False
                                    trAnnual.Visible = True
                                End If
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICByLeaveRequest = Session("UserPK")
                            cAuditTrail.PICDateLeaveRequest = Date.Now
                            cAuditTrail.PageLeaveRequest = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionLeaveRequest = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailLeaveRequest(strErrorMessage) Then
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
        Response.Redirect("HRDLeaveRequest_View.aspx")
    End Sub
    'Private Sub GetAnnualLeaveRemaining(ByVal strUserName As String)

    '    Try
    '        Dim conGetPos As New SqlConnection(ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString)
    '        Dim cmdGetPos As New SqlCommand

    '        cmdGetPos.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = strUserName
    '        cmdGetPos.CommandType = CommandType.Text
    '        cmdGetPos.CommandText = "GetAnnualLeaveRemaining @Username"
    '        cmdGetPos.Connection = conGetPos
    '        Dim sdaGetPos As New SqlDataAdapter(cmdGetPos)
    '        Dim dtGetPos As New DataTable()
    '        sdaGetPos.Fill(dtGetPos)
    '        txtAnnualLeaveRemaining.Text = dtGetPos.Rows(0)("AnnualLeaveRemaining").ToString()
    '        conGetPos.Close()

    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try

    'End Sub

    Protected Sub BtnDelete_Click(sender As Object, e As EventArgs) Handles BtnDelete.Click
        Try
            Dim cVehicle As New clsHRD
            cVehicle.PKLeaveRequest = Session("HRDLeaveRequest_Delete.Pk")
            cVehicle.PICByLeaveRequest = Session("UserPK")
            cVehicle.PICDateLeaveRequest = Date.Now
            cVehicle.CodeLeaveRequest = txtNo.Text
            'If cVehicle.CheckShift(strErrorMessage) Then
            If cVehicle.RemoveLeaveRequest(strErrorMessage) Then
                Dim cAuditTrail As New clsHRD
                cAuditTrail.TypeLeaveRequest = "Delete"
                cAuditTrail.PICByLeaveRequest = Session("UserPK")
                cAuditTrail.PICDateLeaveRequest = Date.Now
                cAuditTrail.PageLeaveRequest = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionLeaveRequest = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtNo.Text
                If Not cAuditTrail.CreateActionTrailLeaveRequest(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("HRDLeaveRequest_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            'End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class