Imports System.IO
Imports ClsMaxfoss
Imports System.Data.OleDb
Imports System.Data.SqlClient

Partial Public Class Attendance_Delete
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
                            If String.IsNullOrEmpty(Session("AttendanceUpload_Delete.Pk")) Then
                                Response.Redirect("Attendance_View.aspx")
                            End If
                            Dim PkId As String = Session("AttendanceUpload_Delete.Pk")

                            Dim cDriver As New clsHRD
                            cDriver.PkAttedance = PkId
                            If cDriver.RetrieveAttendanceForm(strErrorMessage) Then

                                txtAttendanceDate.Text = cDriver.AttendanceDate.ToString("dd-MMM-yyyy")
                                '---------- DETAIL ----------
                                Try
                                    Dim strConnString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                                    Using con As New SqlConnection(strConnString)
                                        Using cmd As New SqlCommand()
                                            cmd.Parameters.Add("@Pk", SqlDbType.VarChar, 50).Value = cDriver.PkAttedance
                                            cmd.CommandType = CommandType.Text
                                            cmd.CommandText = "exec AttendanceForm_RetrieveByPkDetail @Pk"
                                            cmd.Connection = con
                                            con.Open()
                                            gvAttendance.DataSource = Nothing
                                            gvAttendance.DataBind()
                                            gvAttendance.DataSource = cmd.ExecuteReader()
                                            gvAttendance.DataBind()
                                            con.Close()
                                        End Using
                                    End Using
                                Catch ex As Exception
                                    cvErrorMessage.IsValid = False
                                    cvErrorMessage.ErrorMessage = ex.Message
                                End Try

                                Dim cAuditTrail As New clsHRD
                                cAuditTrail.PICByAttedance = Session("UserPK")
                                cAuditTrail.PICDateAttedance = Date.Now
                                cAuditTrail.PageAttedance = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                                cAuditTrail.DescriptionAttedance = "Accessing Page" & Path.GetFileName(Request.PhysicalPath)
                                If Not cAuditTrail.CreateAccessTrailAttedance(strErrorMessage) Then
                                    Throw New Exception(strErrorMessage)
                                End If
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

    Protected Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Response.Redirect("Attendance_View.aspx")
    End Sub

    Protected Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            Dim cVehicle As New clsHRD
            cVehicle.PkAttedance = Session("AttendanceUpload_Delete.Pk")
            cVehicle.PICByAttedance = Session("UserPK")
            cVehicle.PICDateAttedance = Date.Now
            cVehicle.AttendanceDate = txtAttendanceDate.Text
            'If cVehicle.CheckShift(strErrorMessage) Then
            If cVehicle.DeleteAttendance(strErrorMessage) Then
                Dim cAuditTrail As New clsHRD
                cAuditTrail.TypeAttedance = "Delete"
                cAuditTrail.PICByAttedance = Session("UserPK")
                cAuditTrail.PICDateAttedance = Date.Now
                cAuditTrail.PageAttedance = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionAttedance = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Date " & txtAttendanceDate.Text
                If Not cAuditTrail.CreateActionTrailAttedance(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("Attendance_View.aspx")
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