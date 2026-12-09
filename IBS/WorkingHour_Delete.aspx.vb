Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Public Class WorkingHour_Delete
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
                            If String.IsNullOrEmpty(Session("WorkingDelete.Pk").ToString) Then
                                Response.Redirect("WorkingHour_View.aspx")
                            End If
                            Dim PkId As String = Session("WorkingDelete.Pk")

                            Dim cWorkingHour As New clsHRD
                            cWorkingHour.PkWorking = PkId
                            If cWorkingHour.RetrieveWorkings(strErrorMessage) Then
                                txtDate.Text = cWorkingHour.WorkingDate
                                txtWorkingDepartment.Text = cWorkingHour.DepartmentWorking
                                rbtype.SelectedValue = cWorkingHour.PeriodWorking
                                txtDescription.Text = cWorkingHour.DescriptionWorking

                                If rbtype.SelectedValue = "1-15" Then
                                    Panel1_15.Visible = True
                                    pnl1_15.Visible = True
                                    Panel16_31.Visible = False
                                    pnl16_31.Visible = False

                                Else
                                    rbtype.SelectedValue = "16-31"
                                    Panel1_15.Visible = False
                                    pnl1_15.Visible = False
                                    Panel16_31.Visible = True
                                    pnl16_31.Visible = True
                                End If

                                Dim dsDataDetail As New DataSet
                                If cWorkingHour.RetrieveWorking1_15(dsDataDetail, strErrorMessage) Then
                                    Dim dtWorking As DataTable = dsDataDetail.Tables(0)
                                    gv1_15.DataSource = dtWorking
                                    gv1_15.DataBind()
                                    ViewState("WorkingHour_Delete.dtWorking") = dtWorking
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim dsDataDetail1 As New DataSet
                                If cWorkingHour.RetrieveWorking16_31(dsDataDetail1, strErrorMessage) Then
                                    Dim dtWorking1 As DataTable = dsDataDetail1.Tables(0)
                                    Gv16_31.DataSource = dtWorking1
                                    Gv16_31.DataBind()
                                    ViewState("WorkingHour_Delete.dtWorking1") = dtWorking1
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim cAuditTrail As New clsHRD
                                cAuditTrail.PICByWorking = Session("UserPK")
                                cAuditTrail.PICDateWorking = Date.Now
                                cAuditTrail.PageWorking = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                                cAuditTrail.DescriptionWorking = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                                If Not cAuditTrail.CreateAccessTrailWorking(strErrorMessage) Then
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBack.Click
        Response.Redirect("WorkingHour_View.aspx")
    End Sub

    Protected Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            Dim cWorkingHour As New clsHRD
            cWorkingHour.PkWorking = Session("WarkingDelete.Pk")
            cWorkingHour.PICByWorking = Session("UserPK")
            cWorkingHour.PICDateWorking = Date.Now
            cWorkingHour.WorkingDate = txtDate.Text
            cWorkingHour.DescriptionWorking = txtDescription.Text
            If cWorkingHour.CheckWorking(strErrorMessage) Then
                If cWorkingHour.RemoveWorkingHour(strErrorMessage) Then
                    Dim cAuditTrail As New clsHRD
                    cAuditTrail.TypeWorking = "Delete"
                    cAuditTrail.PICByWorking = Session("UserPK")
                    cAuditTrail.PICDateWorking = Date.Now
                    cAuditTrail.PageWorking = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                    cAuditTrail.DescriptionWorking = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Date " & txtDate.Text
                    If Not cAuditTrail.CreateActionTrailWorking(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If

                    Response.Redirect("WorkingHour_View.aspx")
                Else
                    Throw New Exception(strErrorMessage)
                End If
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class