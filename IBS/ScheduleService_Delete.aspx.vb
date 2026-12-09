Imports System.IO
Imports ClsMaxfoss
Public Class ScheduleService_Delete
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
                            If String.IsNullOrEmpty(Session("ScheduleServiceDelete.Pk").ToString) Then
                                Response.Redirect("ScheduleService_View.aspx")
                            End If
                            Dim PkId As String = Session("ScheduleServiceDelete.Pk")

                            Dim cBranch As New clsMaintenance
                            cBranch.PkScheduleService = PkId
                            If cBranch.RetrieveScheduleServices(dsData, strErrorMessage) Then
                                txtservicecode.Text = cBranch.ScheduleCode
                                txtservice.Text = cBranch.AssetService
                                txttipeservis.Text = cBranch.TypeService
                                rbtype.SelectedValue = cBranch.PeriodSchedule

                                If rbtype.SelectedValue = "Time / Day" Then
                                    PanelDay.Visible = True
                                    pnlday.Visible = True
                                    PanelHour.Visible = False
                                    pnlHour.Visible = False
                                    pnlKM.Visible = False
                                    PanelKM.Visible = False

                                ElseIf rbtype.SelectedValue = "Hour / Shot" Then
                                    PanelDay.Visible = False
                                    pnlday.Visible = False
                                    PanelHour.Visible = True
                                    pnlHour.Visible = True
                                    pnlKM.Visible = False
                                    PanelKM.Visible = False
                                Else
                                    rbtype.SelectedValue = "KM + Time"
                                    PanelDay.Visible = False
                                    pnlday.Visible = False
                                    PanelHour.Visible = False
                                    pnlHour.Visible = False
                                    PanelKM.Visible = True
                                    pnlKM.Visible = True
                                End If

                                Dim dsDataDetail As New DataSet
                                If cBranch.RetrieveDetilScheduleService1(dsDataDetail, strErrorMessage) Then
                                    Dim dtDay As DataTable = dsDataDetail.Tables(1)
                                    gvDay.DataSource = dtDay
                                    gvDay.DataBind()
                                    ViewState("ScheduleService_Detail.dtDay") = dtDay
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim dsDataDetail1 As New DataSet
                                If cBranch.RetrieveDetilScheduleService2(dsDataDetail1, strErrorMessage) Then
                                    Dim dtHour As DataTable = dsDataDetail1.Tables(1)
                                    GvHour.DataSource = dtHour
                                    GvHour.DataBind()
                                    ViewState("ScheduleService_Detail.dtHour") = dtHour
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim dsDataDetail2 As New DataSet
                                If cBranch.RetrieveDetilScheduleService3(dsDataDetail2, strErrorMessage) Then
                                    Dim dtKM As DataTable = dsDataDetail2.Tables(1)
                                    gvKM.DataSource = dtKM
                                    gvKM.DataBind()
                                    ViewState("ScheduleService_Detail.dtKM") = dtKM
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim cAuditTrail As New clsMaintenance
                                cAuditTrail.PICByScheduleService = Session("UserPK")
                                cAuditTrail.PICDateScheduleService = Date.Now
                                cAuditTrail.PageScheduleService = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                                cAuditTrail.DescriptionScheduleService = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                                If Not cAuditTrail.CreateAccessTrailScheduleService(strErrorMessage) Then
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

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try
            Dim cBranch As New clsMaintenance
            cBranch.PkScheduleService = Session("ScheduleServiceDelete.Pk")
            cBranch.PICByScheduleService = Session("UserPK")
            cBranch.PICDateScheduleService = Date.Now
            cBranch.ScheduleCode = txtservicecode.Text
            'cBranch.CodeAsset = txtCode.Text
            cBranch.AssetService = txtservice.Text
            'cBranch.MachineScheduleService = txtmachine.Text
            'cBranch.dtDetailbranch = ViewState("Detail")
            If cBranch.RemoveScheduleService(strErrorMessage) Then
                Dim cAuditTrail As New clsMaintenance
                cAuditTrail.TypeScheduleService = "Delete"
                cAuditTrail.PICByScheduleService = Session("UserPK")
                cAuditTrail.PICDateScheduleService = Date.Now
                cAuditTrail.PageScheduleService = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionScheduleService = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtservicecode.Text
                If Not cAuditTrail.CreateActionTrailScheduleService(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("ScheduleService_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("ScheduleService_View.aspx")
    End Sub
End Class