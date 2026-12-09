Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient
Partial Public Class ScheduleService_Add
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

                            btnBrowseAssetCode.Attributes.Add("onclick", "javascript:return OpenPopupFixedAssetCodeName('" & hfAssetCode.ClientID & "','" & txtAssetCode.ClientID & "','" & TxtNameAsset.ClientID & "')")
                            txtAssetCode.Attributes.Add("readonly", "readonly")
                            TxtNameAsset.Attributes.Add("readonly", "readonly")


                            btnBrowserAssetCode1.Attributes.Add("onclick", "javascript:return OpenPopupFixedAssetCodeName('" & hfAssetCode1.ClientID & "','" & txtAssetCode1.ClientID & "','" & txtnameasset2.ClientID & "')")
                            txtAssetCode1.Attributes.Add("readonly", "readonly")
                            txtnameasset2.Attributes.Add("readonly", "readonly")



                            btnBrowserAssetCode2.Attributes.Add("onclick", "javascript:return OpenPopupFixedAssetCodeName('" & hfAssetCode2.ClientID & "','" & txtAssetCode2.ClientID & "','" & txtNameAsset3.ClientID & "')")
                            txtAssetCode2.Attributes.Add("readonly", "readonly")
                            txtNameAsset3.Attributes.Add("readonly", "readonly")

                            SetDefaultGrid()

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
                Next
            Else
                Response.Redirect("default.aspx")
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Private Sub ResetGrid(ByVal tipe As String)
        Select Case tipe
            Case "1"
                Dim dtSource1 As DataTable = New DataTable()
                dtSource1.Columns.Add("AssetCode")
                dtSource1.Columns.Add("NameAsset")
                dtSource1.Columns.Add("DescService")
                dtSource1.Columns.Add("TimeService")
                dtSource1.Columns.Add("Time")
                dtSource1.Columns.Add("KM")
                dtSource1.Columns.Add("PlanService")
                dtSource1.Columns.Add("ActualService")

                Dim dr1 As DataRow
                dr1 = dtSource1.NewRow()
                dr1("AssetCode") = ""
                dr1("NameAsset") = ""
                dr1("DescService") = ""
                dr1("TimeService") = ""
                dr1("Time") = ""
                dr1("KM") = ""
                dr1("PlanService") = ""
                dr1("ActualService") = ""

                dtSource1.Rows.Add(dr1)

                ViewState("dtDay") = dtSource1

                gvDay.DataSource = dtSource1
                gvDay.DataBind()
                gvDay.Rows(0).Cells(9).Visible = False
                gvDay.Rows(0).Cells(10).Visible = False
                If String.IsNullOrEmpty(dtSource1.Rows(0).Item(0).ToString) Then
                    dtSource1.Rows.RemoveAt(0)
                End If
            Case "2"
                Dim dtSource2 As DataTable = New DataTable()
                dtSource2.Columns.Add("AssetCode1")
                dtSource2.Columns.Add("NameAsset1")
                dtSource2.Columns.Add("DescService1")
                dtSource2.Columns.Add("TimeService1")
                dtSource2.Columns.Add("Time1")
                dtSource2.Columns.Add("KM1")
                dtSource2.Columns.Add("PlanService1")
                dtSource2.Columns.Add("ActualService1")

                Dim dr2 As DataRow
                dr2 = dtSource2.NewRow()
                dr2("AssetCode1") = ""
                dr2("NameAsset1") = ""
                dr2("DescService1") = ""
                dr2("TimeService1") = ""
                dr2("Time1") = ""
                dr2("KM1") = ""
                dr2("PlanService1") = ""
                dr2("ActualService1") = ""
                dtSource2.Rows.Add(dr2)

                ViewState("dtHour") = dtSource2

                gvHour.DataSource = dtSource2
                gvHour.DataBind()
                gvHour.Rows(0).Cells(9).Visible = False
                gvHour.Rows(0).Cells(10).Visible = False
                If String.IsNullOrEmpty(dtSource2.Rows(0).Item(0).ToString) Then
                    dtSource2.Rows.RemoveAt(0)
                End If
            Case "3"
                Dim dtSource3 As DataTable = New DataTable()
                dtSource3.Columns.Add("AssetCode2")
                dtSource3.Columns.Add("NameAsset2")
                dtSource3.Columns.Add("DescService2")
                dtSource3.Columns.Add("TimeService2")
                dtSource3.Columns.Add("Time2")
                dtSource3.Columns.Add("KM2")
                dtSource3.Columns.Add("PlanService2")
                dtSource3.Columns.Add("ActualService2")

                Dim dr3 As DataRow
                dr3 = dtSource3.NewRow()
                dr3("AssetCode2") = ""
                dr3("NameAsset2") = ""
                dr3("DescService2") = ""
                dr3("TimeService2") = ""
                dr3("Time2") = ""
                dr3("KM2") = ""
                dr3("PlanService2") = ""
                dr3("ActualService2") = ""

                dtSource3.Rows.Add(dr3)

                ViewState("dtKM") = dtSource3

                GridView1.DataSource = dtSource3
                GridView1.DataBind()
                GridView1.Rows(0).Cells(9).Visible = False
                GridView1.Rows(0).Cells(10).Visible = False
                If String.IsNullOrEmpty(dtSource3.Rows(0).Item(0).ToString) Then
                    dtSource3.Rows.RemoveAt(0)
                End If
        End Select
    End Sub

    Private Sub SetDefaultGrid()

        Dim dtSource1 As DataTable = New DataTable()
        dtSource1.Columns.Add("AssetCode")
        dtSource1.Columns.Add("NameAsset")
        dtSource1.Columns.Add("DescService")
        dtSource1.Columns.Add("TimeService")
        dtSource1.Columns.Add("Time")
        dtSource1.Columns.Add("KM")
        dtSource1.Columns.Add("PlanService")
        dtSource1.Columns.Add("ActualService")

        Dim dr1 As DataRow
        dr1 = dtSource1.NewRow()
        dr1("AssetCode") = ""
        dr1("NameAsset") = ""
        dr1("DescService") = ""
        dr1("TimeService") = ""
        dr1("Time") = ""
        dr1("KM") = ""
        dr1("PlanService") = ""
        dr1("ActualService") = ""

        dtSource1.Rows.Add(dr1)

        ViewState("dtDay") = dtSource1

        gvDay.DataSource = dtSource1
        gvDay.DataBind()
        gvDay.Rows(0).Cells(9).Visible = False
        gvDay.Rows(0).Cells(10).Visible = False
        If String.IsNullOrEmpty(dtSource1.Rows(0).Item(0).ToString) Then
            dtSource1.Rows.RemoveAt(0)
        End If

        'Hour'
        Dim dtSource2 As DataTable = New DataTable()
        dtSource2.Columns.Add("AssetCode1")
        dtSource2.Columns.Add("NameAsset1")
        dtSource2.Columns.Add("DescService1")
        dtSource2.Columns.Add("TimeService1")
        dtSource2.Columns.Add("Time1")
        dtSource2.Columns.Add("KM1")
        dtSource2.Columns.Add("PlanService1")
        dtSource2.Columns.Add("ActualService1")

        Dim dr2 As DataRow
        dr2 = dtSource2.NewRow()
        dr2("AssetCode1") = ""
        dr2("NameAsset1") = ""
        dr2("DescService1") = ""
        dr2("TimeService1") = ""
        dr2("Time1") = ""
        dr2("KM1") = ""
        dr2("PlanService1") = ""
        dr2("ActualService1") = ""
        dtSource2.Rows.Add(dr2)

        ViewState("dtHour") = dtSource2

        gvHour.DataSource = dtSource2
        gvHour.DataBind()
        gvHour.Rows(0).Cells(9).Visible = False
        gvHour.Rows(0).Cells(10).Visible = False
        If String.IsNullOrEmpty(dtSource2.Rows(0).Item(0).ToString) Then
            dtSource2.Rows.RemoveAt(0)
        End If

        'KM'
        Dim dtSource3 As DataTable = New DataTable()
        dtSource3.Columns.Add("AssetCode2")
        dtSource3.Columns.Add("NameAsset2")
        dtSource3.Columns.Add("DescService2")
        dtSource3.Columns.Add("TimeService2")
        dtSource3.Columns.Add("Time2")
        dtSource3.Columns.Add("KM2")
        dtSource3.Columns.Add("PlanService2")
        dtSource3.Columns.Add("ActualService2")

        Dim dr3 As DataRow
        dr3 = dtSource3.NewRow()
        dr3("AssetCode2") = ""
        dr3("NameAsset2") = ""
        dr3("DescService2") = ""
        dr3("TimeService2") = ""
        dr3("Time2") = ""
        dr3("KM2") = ""
        dr3("PlanService2") = ""
        dr3("ActualService2") = ""

        dtSource3.Rows.Add(dr3)

        ViewState("dtKM") = dtSource3

        GridView1.DataSource = dtSource3
        GridView1.DataBind()
        GridView1.Rows(0).Cells(9).Visible = False
        GridView1.Rows(0).Cells(10).Visible = False
        If String.IsNullOrEmpty(dtSource3.Rows(0).Item(0).ToString) Then
            dtSource3.Rows.RemoveAt(0)
        End If

        If rbtype.SelectedValue = "Time / Day" Then
            txttype.Text = "1"

        ElseIf rbtype.SelectedValue = "Hour / Shot" Then
            txttype.Text = "2"
        Else
            txttype.Text = "3"
            rbtype.SelectedValue = "KM + Time"
        End If
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("ScheduleService_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            Dim cCounter As New ClsCounter
            strErrorMessage = ""
            'If String.IsNullOrEmpty(txtCode.Text) Then
            '    strErrorMessage += "Code Must Be Filled In.<br />"
            'End If
            If String.IsNullOrEmpty(txtservice.Text) Then
                strErrorMessage += "Service Name Must Be Filled In.<br />"
            End If
            'If String.IsNullOrEmpty(txtAssetCode.Text) Then
            '    strErrorMessage += "Asset Code Must Be Selected.<br />"
            'End If
            'If String.IsNullOrEmpty(txtDesc.Text) Then
            '    strErrorMessage += "Description Must Be Filled In.<br />"
            'End If
            'If String.IsNullOrEmpty(txtdateservice.Text) Then
            '    strErrorMessage += "Plan Date Must Be Filled In.<br />"
            'End If
            Dim cSchedule As New clsMaintenance
            Dim dtDetail As New DataTable
            dtDetail = ViewState("dtDay")

            For i As Integer = 0 To dtDetail.Rows.Count - 1
                Dim Transaction As String = String.Empty
                '    Dim Payment As String = String.Empty


                If Not DBNull.Value.Equals(dtDetail.Rows(i).Item("AssetCode").ToString) Then
                    Transaction = dtDetail.Rows(i).Item("AssetCode").ToString
                End If
                '    'If Not DBNull.Value.Equals(dtDetail.Rows(i).Item("PaymentType_StaffClaim").ToString) Then
                '    '    Transaction = dtDetail.Rows(i).Item("PaymentType_StaffClaim").ToString
                '    'End If
                If String.IsNullOrEmpty(Transaction) Then
                    strErrorMessage += "List Of Transaction Must Be Filled In. <br/>"
                End If

            Next

            Dim cSchedule1 As New clsMaintenance
            Dim dtDetail1 As New DataTable
            dtDetail1 = ViewState("dtHour")

            For i As Integer = 0 To dtDetail1.Rows.Count - 1
                Dim Transaction1 As String = String.Empty
                '    Dim Payment As String = String.Empty


                If Not DBNull.Value.Equals(dtDetail1.Rows(i).Item("AssetCode1").ToString) Then
                    Transaction1 = dtDetail1.Rows(i).Item("AssetCode1").ToString
                End If
                '    'If Not DBNull.Value.Equals(dtDetail.Rows(i).Item("PaymentType_StaffClaim").ToString) Then
                '    '    Transaction = dtDetail.Rows(i).Item("PaymentType_StaffClaim").ToString
                '    'End If
                If String.IsNullOrEmpty(Transaction1) Then
                    strErrorMessage += "List Of Transaction Must Be Filled In. <br/>"
                End If

            Next

            Dim cSchedule2 As New clsMaintenance
            Dim dtDetail2 As New DataTable
            dtDetail2 = ViewState("dtKM")

            For i As Integer = 0 To dtDetail2.Rows.Count - 1
                Dim Transaction2 As String = String.Empty
                '    Dim Payment As String = String.Empty


                If Not DBNull.Value.Equals(dtDetail2.Rows(i).Item("AssetCode2").ToString) Then
                    Transaction2 = dtDetail2.Rows(i).Item("AssetCode2").ToString
                End If
                '    'If Not DBNull.Value.Equals(dtDetail.Rows(i).Item("PaymentType_StaffClaim").ToString) Then
                '    '    Transaction = dtDetail.Rows(i).Item("PaymentType_StaffClaim").ToString
                '    'End If
                If String.IsNullOrEmpty(Transaction2) Then
                    strErrorMessage += "List Of Transaction Must Be Filled In. <br/>"
                End If

            Next

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If


            Dim strCode As String
            cCounter.ModuleCounter = "Schedule Service"
            cCounter.FkPlant = "0"

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim cScheduleService As New clsMaintenance
            cScheduleService.ScheduleCode = strCode
            cScheduleService.AssetService = txtservice.Text
            cScheduleService.TypeService = txttype.Text
            cScheduleService.PeriodSchedule = rbtype.SelectedValue
            'cVehicle.dtDay = ViewState("dtDay")
            'cVehicle.dtHour = ViewState("dtHour")
            'cVehicle.dtKM = ViewState("dtKM")
            If rbtype.SelectedValue = "Time / Day" Then
                cScheduleService.dtDay = ViewState("dtDay")
            End If

            If rbtype.SelectedValue = "Hour / Shot" Then
                cScheduleService.dtHour = ViewState("dtHour")
            End If

            If rbtype.SelectedValue = "KM + Time" Then
                cScheduleService.dtKM = ViewState("dtKM")
            End If

            cScheduleService.PICByScheduleService = Session("UserPK")
            cScheduleService.PICDateScheduleService = Date.Now
            If cScheduleService.CreateScheduleService(strErrorMessage) Then

                Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim con2 As New SqlConnection(constr2)
                Dim cmd2 As New SqlCommand
                con2.Open()
                cmd2.CommandType = CommandType.Text
                cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Schedule Service' and Fk_Plant = 0 "
                cmd2.Connection = con2
                cmd2.ExecuteNonQuery()

                con2.Close()

                Dim cAuditTrail As New clsMaintenance
                cAuditTrail.TypeScheduleService = "Create New"
                cAuditTrail.PICByScheduleService = Session("UserPK")
                cAuditTrail.PICDateScheduleService = Date.Now
                cAuditTrail.PageScheduleService = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionScheduleService = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtservicecode.Text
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
    Protected Sub gvDay_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvDay.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvDay_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvDay.RowDeleting
        Try
            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtDay")
            Dim RefNo As String = dtHeader.Rows(e.RowIndex).Item("AssetCode")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("dtDay") = dtHeader

                gvDay.DataSource = dtHeader
                gvDay.DataBind()
            Else
                ViewState("dtDay") = dtHeader
                gvDay.DataSource = dtHeader
                gvDay.DataBind()
                gvDay.Rows(0).Cells(10).Visible = False
                gvDay.Rows(0).Cells(9).Visible = False
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvDay_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs)
        Try
            gvDay.EditIndex = e.NewEditIndex
            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtDay")
            gvDay.DataSource = dtHeader
            gvDay.DataBind()
            Dim RefNo1 As Label = gvDay.Rows(gvDay.EditIndex).FindControl("lblCodeAsset")
            Dim RefNo2 As Label = gvDay.Rows(gvDay.EditIndex).FindControl("lblNameAsset")
            Dim RefNo3 As Label = gvDay.Rows(gvDay.EditIndex).FindControl("lblDesc")
            Dim RefNo4 As Label = gvDay.Rows(gvDay.EditIndex).FindControl("lblTimeService")
            Dim RefNo5 As Label = gvDay.Rows(gvDay.EditIndex).FindControl("lblTime")
            Dim RefNo6 As Label = gvDay.Rows(gvDay.EditIndex).FindControl("lblKM")
            Dim RefNo7 As Label = gvDay.Rows(gvDay.EditIndex).FindControl("lblDateService")
            Dim RefNo8 As Label = gvDay.Rows(gvDay.EditIndex).FindControl("lblActualService")
            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("AssetCode") = RefNo1.Text) And (dtHeader.Rows(i).Item("NameAsset") = RefNo2.Text) And (dtHeader.Rows(i).Item("DescService") = RefNo3.Text) And (dtHeader.Rows(i).Item("TimeService") = RefNo4.Text) And (dtHeader.Rows(i).Item("Time") = RefNo5.Text) And (dtHeader.Rows(i).Item("KM") = RefNo6.Text) And (dtHeader.Rows(i).Item("PlanService") = RefNo7.Text) And (dtHeader.Rows(i).Item("ActualService") = RefNo8.Text) Then
                        txtAssetCode.Text = dtHeader.Rows(i).Item("AssetCode")
                        TxtNameAsset.Text = dtHeader.Rows(i).Item("NameAsset")
                        txtDesc.Text = dtHeader.Rows(i).Item("DescService")
                        txttime.Text = dtHeader.Rows(i).Item("TimeService")
                        txthour.Text = dtHeader.Rows(i).Item("Time")
                        txtKM.Text = dtHeader.Rows(i).Item("KM")
                        txtdateservice.Text = dtHeader.Rows(i).Item("PlanService")
                        txtactual.Text = dtHeader.Rows(i).Item("ActualService")
                        dtHeader.Rows.Remove(dtHeader.Rows(i))
                        Exit For
                    End If
                Next
            End If
            gvDay.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtHeader.NewRow()

                dr("AssetCode") = ""
                dr("NameAsset") = ""
                dr("DescService") = ""
                dr("TimeService") = ""
                dr("Time") = ""
                dr("KM") = ""
                dr("PlanService") = ""
                dr("ActualService") = ""
                dtHeader.Rows.Add(dr)

                ViewState("dtDay") = dtHeader

                gvDay.DataSource = dtHeader
                gvDay.DataBind()
                gvDay.Rows(0).Cells(10).Visible = False
                gvDay.Rows(0).Cells(9).Visible = False
            Else
                ViewState("dtDay") = dtHeader
                gvDay.DataSource = dtHeader
                gvDay.DataBind()
            End If

        Catch ex As Exception
            gvDay.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub
    Protected Sub gvHour_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvHour.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvHour_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvHour.RowDeleting
        Try
            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtHour")
            Dim RefNo As String = dtHeader.Rows(e.RowIndex).Item("AssetCode1")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("dtHour") = dtHeader

                gvHour.DataSource = dtHeader
                gvHour.DataBind()
            Else
                ViewState("dtHour") = dtHeader
                gvHour.DataSource = dtHeader
                gvHour.DataBind()
                gvHour.Rows(0).Cells(10).Visible = False
                gvHour.Rows(0).Cells(9).Visible = False
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvHour_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs)
        Try
            gvHour.EditIndex = e.NewEditIndex
            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtHour")
            gvHour.DataSource = dtHeader
            gvHour.DataBind()
            Dim RefNo1 As Label = gvHour.Rows(gvHour.EditIndex).FindControl("lblCodeAsset1")
            Dim RefNo2 As Label = gvHour.Rows(gvHour.EditIndex).FindControl("lblNameAsset1")
            Dim RefNo3 As Label = gvHour.Rows(gvHour.EditIndex).FindControl("lblDesc1")
            Dim RefNo4 As Label = gvHour.Rows(gvHour.EditIndex).FindControl("lblTimeService1")
            Dim RefNo5 As Label = gvHour.Rows(gvHour.EditIndex).FindControl("lblTime1")
            Dim RefNo6 As Label = gvHour.Rows(gvHour.EditIndex).FindControl("lblKM1")
            Dim RefNo7 As Label = gvHour.Rows(gvHour.EditIndex).FindControl("lblDate1")
            Dim RefNo8 As Label = gvHour.Rows(gvHour.EditIndex).FindControl("lblActual1")
            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("AssetCode1") = RefNo1.Text) And (dtHeader.Rows(i).Item("NameAsset1") = RefNo2.Text) And (dtHeader.Rows(i).Item("DescService1") = RefNo3.Text) And (dtHeader.Rows(i).Item("TimeService1") = RefNo4.Text) And (dtHeader.Rows(i).Item("Time1") = RefNo5.Text) And (dtHeader.Rows(i).Item("KM1") = RefNo6.Text) And (dtHeader.Rows(i).Item("PlanService1") = RefNo7.Text) And (dtHeader.Rows(i).Item("ActualService1") = RefNo8.Text) Then
                        txtAssetCode1.Text = dtHeader.Rows(i).Item("AssetCode1")
                        txtnameasset2.Text = dtHeader.Rows(i).Item("NameAsset1")
                        txtDesc1.Text = dtHeader.Rows(i).Item("DescService1")
                        txttime1.Text = dtHeader.Rows(i).Item("TimeService1")
                        txthour1.Text = dtHeader.Rows(i).Item("Time1")
                        txtkm1.Text = dtHeader.Rows(i).Item("KM1")
                        txtplan1.Text = dtHeader.Rows(i).Item("PlanService1")
                        txtactual1.Text = dtHeader.Rows(i).Item("ActualService1")
                        dtHeader.Rows.Remove(dtHeader.Rows(i))
                        Exit For
                    End If
                Next
            End If
            gvHour.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtHeader.NewRow()

                dr("AssetCode1") = ""
                dr("NameAsset1") = ""
                dr("DescService1") = ""
                dr("TimeService1") = ""
                dr("Time1") = ""
                dr("KM1") = ""
                dr("PlanService1") = ""
                dr("ActualService1") = ""
                dtHeader.Rows.Add(dr)

                ViewState("dtHour") = dtHeader

                gvHour.DataSource = dtHeader
                gvHour.DataBind()
                gvHour.Rows(0).Cells(10).Visible = False
                gvHour.Rows(0).Cells(9).Visible = False
            Else
                ViewState("dtHour") = dtHeader
                gvHour.DataSource = dtHeader
                gvHour.DataBind()
            End If

        Catch ex As Exception
            gvHour.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub

    Protected Sub btnAddContSup_Click(sender As Object, e As EventArgs) Handles btnAddContSup.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtAssetCode.Text) Then
                strErrorMessage += "Asset Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(TxtNameAsset.Text) Then
                strErrorMessage += "Name Asset Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtDesc.Text) Then
                strErrorMessage += "Description Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtdateservice.Text) Then
                strErrorMessage += "Plan Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtactual.Text) Then
                strErrorMessage += "Actual Must Be Selected.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtDay")

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If dtHeader.Rows(i).Item("AssetCode").ToString = txtAssetCode.Text Then
                    If dtHeader.Rows(i).Item("NameAsset").ToString = TxtNameAsset.Text Then
                        If dtHeader.Rows(i).Item("DescService").ToString = txtDesc.Text Then
                            If dtHeader.Rows(i).Item("TimeService").ToString = txttime.Text Then
                                If dtHeader.Rows(i).Item("Time").ToString = txthour.Text Then
                                    If dtHeader.Rows(i).Item("KM").ToString = txtKM.Text Then
                                        If dtHeader.Rows(i).Item("PlanService").ToString = txtdateservice.Text Then
                                            If dtHeader.Rows(i).Item("ActualService").ToString = txtactual.Text Then
                                            End If
                                            Throw New Exception(strErrorMessage)
                                        End If
                                    End If
                                End If
                            End If
                        End If
                    End If
                End If
            Next

            Dim dr As DataRow
            dr = dtHeader.NewRow()
            dr("AssetCode") = txtAssetCode.Text
            dr("NameAsset") = TxtNameAsset.Text
            dr("DescService") = txtDesc.Text
            dr("TimeService") = txttime.Text
            dr("Time") = txthour.Text
            dr("KM") = txtKM.Text
            dr("PlanService") = txtdateservice.Text
            dr("ActualService") = txtactual.Text
            dtHeader.Rows.Add(dr)

            txtAssetCode.Text = ""
            TxtNameAsset.Text = ""
            txtDesc.Text = ""
            txttime.Text = ""
            txthour.Text = ""
            txtKM.Text = ""
            txtdateservice.Text = ""
            txtactual.Text = ""
            If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
                dtHeader.Rows.RemoveAt(0)
            End If
            ViewState("dtDay") = dtHeader
            gvDay.DataSource = dtHeader
            gvDay.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtAssetCode1.Text) Then
                strErrorMessage += "Asset Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtnameasset2.Text) Then
                strErrorMessage += "Name Asset Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtDesc1.Text) Then
                strErrorMessage += "Description Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtplan1.Text) Then
                strErrorMessage += "Plan Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtactual1.Text) Then
                strErrorMessage += "Actual Must Be Selected.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtHeader1 As New DataTable
            dtHeader1 = ViewState("dtHour")

            For i As Integer = 0 To dtHeader1.Rows.Count - 1
                If dtHeader1.Rows(i).Item("AssetCode1").ToString = txtAssetCode1.Text Then
                    If dtHeader1.Rows(i).Item("NameAsset1").ToString = txtnameasset2.Text Then
                        If dtHeader1.Rows(i).Item("DescService1").ToString = txtDesc1.Text Then
                            If dtHeader1.Rows(i).Item("TimeService1").ToString = txttime1.Text Then
                                If dtHeader1.Rows(i).Item("Time1").ToString = txthour1.Text Then
                                    If dtHeader1.Rows(i).Item("KM1").ToString = txtkm1.Text Then
                                        If dtHeader1.Rows(i).Item("PlanService1").ToString = txtplan1.Text Then
                                            If dtHeader1.Rows(i).Item("ActualService1").ToString = txtactual1.Text Then
                                            End If
                                            Throw New Exception(strErrorMessage)
                                        End If
                                    End If
                                End If
                            End If
                        End If
                    End If
                End If
            Next

            Dim dr1 As DataRow
            dr1 = dtHeader1.NewRow()
            dr1("AssetCode1") = txtAssetCode1.Text
            dr1("NameAsset1") = txtnameasset2.Text
            dr1("DescService1") = txtDesc1.Text
            dr1("TimeService1") = txttime1.Text
            dr1("Time1") = txthour1.Text
            dr1("KM1") = txtkm1.Text
            dr1("PlanService1") = txtplan1.Text
            dr1("ActualService1") = txtactual1.Text
            dtHeader1.Rows.Add(dr1)

            txtAssetCode1.Text = ""
            txtnameasset2.Text = ""
            txtDesc1.Text = ""
            txttime1.Text = ""
            txthour1.Text = ""
            txtkm1.Text = ""
            txtplan1.Text = ""
            txtactual1.Text = ""

            If String.IsNullOrEmpty(dtHeader1.Rows(0).Item(0).ToString) Then
                dtHeader1.Rows.RemoveAt(0)
            End If
            ViewState("dtHour") = dtHeader1
            gvHour.DataSource = dtHeader1
            gvHour.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub GridView1_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GridView1.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub GridView1_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles GridView1.RowDeleting
        Try
            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtKM")
            Dim RefNo As String = dtHeader.Rows(e.RowIndex).Item("AssetCode2")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("dtKM") = dtHeader

                GridView1.DataSource = dtHeader
                GridView1.DataBind()
            Else
                ViewState("dtKM") = dtHeader
                GridView1.DataSource = dtHeader
                GridView1.DataBind()
                GridView1.Rows(0).Cells(10).Visible = False
                GridView1.Rows(0).Cells(9).Visible = False
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub GridView1_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs)
        Try
            GridView1.EditIndex = e.NewEditIndex
            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtKM")
            GridView1.DataSource = dtHeader
            GridView1.DataBind()
            Dim RefNo1 As Label = GridView1.Rows(GridView1.EditIndex).FindControl("lblCodeAsset2")
            Dim RefNo2 As Label = GridView1.Rows(GridView1.EditIndex).FindControl("lblNameAsset2")
            Dim RefNo3 As Label = GridView1.Rows(GridView1.EditIndex).FindControl("lblDesc2")
            Dim RefNo4 As Label = GridView1.Rows(GridView1.EditIndex).FindControl("lblTimeService2")
            Dim RefNo5 As Label = GridView1.Rows(GridView1.EditIndex).FindControl("lblTime2")
            Dim RefNo6 As Label = GridView1.Rows(GridView1.EditIndex).FindControl("lblKM2")
            Dim RefNo7 As Label = GridView1.Rows(GridView1.EditIndex).FindControl("lblPlanService2")
            Dim RefNo8 As Label = GridView1.Rows(GridView1.EditIndex).FindControl("lblActualService2")
            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("AssetCode2") = RefNo1.Text) And (dtHeader.Rows(i).Item("NameAsset2") = RefNo2.Text) And (dtHeader.Rows(i).Item("DescService2") = RefNo3.Text) And (dtHeader.Rows(i).Item("TimeService2") = RefNo4.Text) And (dtHeader.Rows(i).Item("Time2") = RefNo5.Text) And (dtHeader.Rows(i).Item("KM2") = RefNo6.Text) And (dtHeader.Rows(i).Item("PlanService2") = RefNo7.Text) And (dtHeader.Rows(i).Item("ActualService2") = RefNo8.Text) Then
                        txtAssetCode2.Text = dtHeader.Rows(i).Item("AssetCode2")
                        txtNameAsset3.Text = dtHeader.Rows(i).Item("NameAsset2")
                        txtDesc2.Text = dtHeader.Rows(i).Item("DescService2")
                        txttime2.Text = dtHeader.Rows(i).Item("TimeService2")
                        txthour2.Text = dtHeader.Rows(i).Item("Time2")
                        txtkm2.Text = dtHeader.Rows(i).Item("KM2")
                        txtplan2.Text = dtHeader.Rows(i).Item("PlanService2")
                        txtactual2.Text = dtHeader.Rows(i).Item("ActualService2")
                        dtHeader.Rows.Remove(dtHeader.Rows(i))
                        Exit For
                    End If
                Next
            End If
            GridView1.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtHeader.NewRow()

                dr("AssetCode2") = ""
                dr("NameAsset2") = ""
                dr("DescService2") = ""
                dr("TimeService2") = ""
                dr("Time2") = ""
                dr("KM2") = ""
                dr("PlanService2") = ""
                dr("ActualService2") = ""
                dtHeader.Rows.Add(dr)

                ViewState("dtKM") = dtHeader

                GridView1.DataSource = dtHeader
                GridView1.DataBind()
                GridView1.Rows(0).Cells(10).Visible = False
                GridView1.Rows(0).Cells(9).Visible = False
            Else
                ViewState("dtKM") = dtHeader
                GridView1.DataSource = dtHeader
                GridView1.DataBind()
            End If

        Catch ex As Exception
            GridView1.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub

    Protected Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtAssetCode2.Text) Then
                strErrorMessage += "Asset Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtNameAsset3.Text) Then
                strErrorMessage += "Name Asset Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtDesc2.Text) Then
                strErrorMessage += "Description Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtplan2.Text) Then
                strErrorMessage += "Plan Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtactual2.Text) Then
                strErrorMessage += "Actual Must Be Selected.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtHeader1 As New DataTable
            dtHeader1 = ViewState("dtKM")

            For i As Integer = 0 To dtHeader1.Rows.Count - 1
                If dtHeader1.Rows(i).Item("AssetCode2").ToString = txtAssetCode2.Text Then
                    If dtHeader1.Rows(i).Item("NameAsset2").ToString = txtNameAsset3.Text Then
                        If dtHeader1.Rows(i).Item("DescService2").ToString = txtDesc2.Text Then
                            If dtHeader1.Rows(i).Item("TimeService2").ToString = txttime2.Text Then
                                If dtHeader1.Rows(i).Item("Time2").ToString = txttime2.Text Then
                                    If dtHeader1.Rows(i).Item("KM2").ToString = txtkm2.Text Then
                                        If dtHeader1.Rows(i).Item("PlanService2").ToString = txtplan2.Text Then
                                            If dtHeader1.Rows(i).Item("ActualService2").ToString = txtactual2.Text Then
                                            End If
                                            Throw New Exception(strErrorMessage)
                                        End If
                                    End If
                                End If
                            End If
                        End If
                    End If
                End If
            Next

            Dim dr1 As DataRow
            dr1 = dtHeader1.NewRow()
            dr1("AssetCode2") = txtAssetCode2.Text
            dr1("NameAsset2") = txtNameAsset3.Text
            dr1("DescService2") = txtDesc2.Text
            dr1("TimeService2") = txttime2.Text
            dr1("Time2") = txthour2.Text
            dr1("KM2") = txtkm2.Text
            dr1("PlanService2") = txtplan2.Text
            dr1("ActualService2") = txtactual2.Text
            dtHeader1.Rows.Add(dr1)

            txtAssetCode2.Text = ""
            txtNameAsset3.Text = ""
            txtDesc2.Text = ""
            txthour2.Text = ""
            txttime2.Text = ""
            txtkm2.Text = ""
            txtplan2.Text = ""
            txtactual2.Text = ""

            If String.IsNullOrEmpty(dtHeader1.Rows(0).Item(0).ToString) Then
                dtHeader1.Rows.RemoveAt(0)
            End If
            ViewState("dtKM") = dtHeader1
            GridView1.DataSource = dtHeader1
            GridView1.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Public Sub TypeHour()
        If rbtype.SelectedValue = "Time / Day" Then
            txttype.Text = "1"
            PanelKM.Visible = False
            PanelDay.Visible = True
            PanelHour.Visible = False
            Panel1.Visible = True
            Panel2.Visible = False
            Panel3.Visible = False

            ResetGrid("1")

        ElseIf rbtype.SelectedValue = "Hour / Shot" Then
            txttype.Text = "2"
            PanelHour.Visible = True
            Panel2.Visible = True
            PanelDay.Visible = False
            Panel1.Visible = False
            Panel3.Visible = False
            PanelKM.Visible = False

            ResetGrid("2")
        Else
            txttype.Text = "3"
            rbtype.SelectedValue = "KM + Time"
            PanelHour.Visible = False
            Panel2.Visible = False
            PanelDay.Visible = False
            Panel1.Visible = False
            Panel3.Visible = True
            PanelKM.Visible = True

            ResetGrid("3")
        End If
    End Sub

    Protected Sub rbtype_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbtype.SelectedIndexChanged
        TypeHour()
    End Sub

    Protected Sub txtAssetCode1_TextChanged(sender As Object, e As EventArgs) Handles txtAssetCode1.TextChanged
        Dim cAsset As New ClsAsset
        cAsset.Pk_TrAssetRegistration = hfAssetCode1.Value
        If cAsset.RetrieveAssetRegistrationbypk(strErrorMessage) Then
            txtnameasset2.Text = cAsset.AssetRegistrationName
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub
    Protected Sub txtAssetCode_TextChanged(sender As Object, e As EventArgs) Handles txtAssetCode.TextChanged
        Dim cAsset As New ClsAsset
        cAsset.Pk_TrAssetRegistration = hfAssetCode.Value
        If cAsset.RetrieveAssetRegistrationbypk(strErrorMessage) Then
            TxtNameAsset.Text = cAsset.AssetRegistrationName
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub
    Protected Sub txtAssetCode2_TextChanged(sender As Object, e As EventArgs) Handles txtAssetCode2.TextChanged
        Dim cAsset As New ClsAsset
        cAsset.Pk_TrAssetRegistration = hfAssetCode2.Value
        If cAsset.RetrieveAssetRegistrationbypk(strErrorMessage) Then
            txtNameAsset3.Text = cAsset.AssetRegistrationName
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub

End Class