Imports System.IO
Imports ClsMaxfoss
Imports System.Data.SqlClient
Public Class ScheduleService_Edit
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
                            btnBrowseAssetCode.Attributes.Add("onclick", "javascript:return OpenPopupFixedAssetCodeName('" & hfAssetCode.ClientID & "','" & txtAssetCode.ClientID & "','" & TxtNameAsset.ClientID & "')")
                            txtAssetCode.Attributes.Add("readonly", "readonly")
                            TxtNameAsset.Attributes.Add("readonly", "readonly")

                            'btnBrowserAssetCode1.Attributes.Add("onclick", "javascript:return OpenPopupFixedAssetCodeName('" & hfAssetCode1.ClientID & "','" & txtAssetCode1.ClientID & "','" & txtnameasset2.ClientID & "')")
                            'txtAssetCode1.Attributes.Add("readonly", "readonly")
                            'txtnameasset2.Attributes.Add("readonly", "readonly")



                            'btnBrowserAssetCode2.Attributes.Add("onclick", "javascript:return OpenPopupFixedAssetCodeName('" & hfAssetCode2.ClientID & "','" & txtAssetCode2.ClientID & "','" & txtNameAsset3.ClientID & "')")
                            'txtAssetCode2.Attributes.Add("readonly", "readonly")
                            'txtNameAsset3.Attributes.Add("readonly", "readonly")

                            If String.IsNullOrEmpty(Session("ScheduleServiceEdit.Pk").ToString) Then
                                Response.Redirect("ScheduleService_View.aspx")
                            End If

                            Dim PkId As String = Session("ScheduleServiceEdit.Pk")

                            Dim cBranch As New clsMaintenance
                            cBranch.PkScheduleService = PkId
                            If cBranch.RetrieveScheduleServices(dsData, strErrorMessage) Then
                                txtservicecode.Text = cBranch.ScheduleCode
                                txtservice.Text = cBranch.AssetService
                                txtservicetipe.Text = cBranch.TypeService
                                rbtype.SelectedValue = cBranch.PeriodSchedule

                                Dim dsDataDetail As New DataSet
                                If rbtype.SelectedValue = "Time / Day" Then
                                    If cBranch.RetrieveDetilScheduleService1(dsDataDetail, strErrorMessage) Then
                                        Session("ScheduleService_Edit.dtDay") = ""
                                        Dim dtItem As DataTable = dsDataDetail.Tables(1)
                                        Session("ScheduleService_Edit.dtDay") = dtItem
                                        If dtItem.Rows.Count = 0 Then
                                            dtItem.Rows.Add()
                                            gvDay.DataSource = dtItem
                                            gvDay.DataBind()
                                            gvDay.Rows(0).Cells(9).Visible = False
                                            gvDay.Rows(0).Cells(10).Visible = False
                                        Else
                                            gvDay.DataSource = dtItem
                                            gvDay.DataBind()

                                        End If
                                    End If

                                ElseIf rbtype.SelectedValue = "Hour / Shot" Then
                                    'Dim dsDataDetail As New DataSet
                                    If cBranch.RetrieveDetilScheduleService2(dsDataDetail, strErrorMessage) Then
                                        'Session("ScheduleService_Edit.dtHour") = ""
                                        Session("ScheduleService_Edit.dtDay") = ""
                                        Dim dtHour As DataTable = dsDataDetail.Tables(1)
                                        'Session("ScheduleService_Edit.dtHour") = dtHour
                                        Session("ScheduleService_Edit.dtDay") = dtHour
                                        If dtHour.Rows.Count = 0 Then
                                            dtHour.Rows.Add()
                                            gvDay.DataSource = dtHour
                                            gvDay.DataBind()
                                            gvDay.Rows(0).Cells(9).Visible = False
                                            gvDay.Rows(0).Cells(10).Visible = False
                                        Else
                                            gvDay.DataSource = dtHour
                                            gvDay.DataBind()

                                        End If
                                    End If

                                ElseIf rbtype.SelectedValue = "KM + Time" Then

                                    'Dim dsDataDetail As New DataSet
                                    If cBranch.RetrieveDetilScheduleService3(dsDataDetail, strErrorMessage) Then
                                                'Session("ScheduleService_Edit.dtKM") = ""
                                                Session("ScheduleService_Edit.dtDay") = ""
                                                Dim dtKM As DataTable = dsDataDetail.Tables(1)
                                                'Session("ScheduleService_Edit.dtKM") = dtKM
                                                Session("ScheduleService_Edit.dtDay") = dtKM
                                                If dtKM.Rows.Count = 0 Then
                                                    dtKM.Rows.Add()
                                                    gvDay.DataSource = dtKM
                                                    gvDay.DataBind()
                                                    gvDay.Rows(0).Cells(10).Visible = False
                                                    gvDay.Rows(0).Cells(9).Visible = False
                                                Else
                                                    gvDay.DataSource = dtKM
                                                    gvDay.DataBind()

                                                End If
                                            Else
                                                Throw New Exception(strErrorMessage)
                                            End If
                                        End If
                                'End If

                                'Kartu()
                                'TypeHour()
                                'Dim dsDataDetail As New DataSet
                                'If cBranch.RetrieveDetilScheduleService1(dsDataDetail, strErrorMessage) Then
                                '    Dim dtDay As DataTable = dsDataDetail.Tables(1)
                                '    gvDay.DataSource = dtDay
                                '    gvDay.DataBind()
                                '    ViewState("ScheduleService_Detail.dtDay") = dtDay
                                'Else
                                '    Throw New Exception(strErrorMessage)
                                'End If

                                'Dim dsDataDetail1 As New DataSet
                                'If cBranch.RetrieveDetilScheduleService2(dsDataDetail1, strErrorMessage) Then
                                '    Dim dtHour As DataTable = dsDataDetail1.Tables(1)
                                '    gvDay.DataSource = dtHour
                                '    gvDay.DataBind()
                                '    ViewState("ScheduleService_Detail.dtDay") = dtHour
                                'Else
                                '    Throw New Exception(strErrorMessage)
                                'End If

                                'Dim dsDataDetail2 As New DataSet
                                'If cBranch.RetrieveDetilScheduleService3(dsDataDetail2, strErrorMessage) Then
                                '    Dim dtKM As DataTable = dsDataDetail2.Tables(1)
                                '    gvDay.DataSource = dtKM
                                '    gvDay.DataBind()
                                '    ViewState("ScheduleService_Detail.dtDay") = dtKM
                                'Else
                                '    Throw New Exception(strErrorMessage)
                                'End If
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
                    'End If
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
        Response.Redirect("ScheduleService_View.aspx")
    End Sub

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            'If String.IsNullOrEmpty(txtCode.Text) Then
            '    strErrorMessage += "Code Must Be Filled In.<br />"
            'End If
            If String.IsNullOrEmpty(txtservice.Text) Then
                strErrorMessage += "Asset Service Must Be Filled In.<br />"

            End If
            Dim cSchedule As New clsMaintenance
            Dim dtDetail As New DataTable
            dtDetail = Session("ScheduleService_Edit.dtDay")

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

            'Dim cSchedule1 As New clsMaintenance
            'Dim dtDetail1 As New DataTable
            'dtDetail1 = Session("ScheduleService_Edit.dtHour")

            'If Not dtDetail1 Is Nothing Then
            '    For i As Integer = 0 To dtDetail1.Rows.Count - 1
            '        Dim Transaction1 As String = String.Empty
            '        '    Dim Payment As String = String.Empty


            '        If Not DBNull.Value.Equals(dtDetail1.Rows(i).Item("AssetCode").ToString) Then
            '            Transaction1 = dtDetail1.Rows(i).Item("AssetCode").ToString
            '        End If
            '        '    'If Not DBNull.Value.Equals(dtDetail.Rows(i).Item("PaymentType_StaffClaim").ToString) Then
            '        '    '    Transaction = dtDetail.Rows(i).Item("PaymentType_StaffClaim").ToString
            '        '    'End If
            '        If String.IsNullOrEmpty(Transaction1) Then
            '            strErrorMessage += "List Of Transaction Must Be Filled In. <br/>"
            '        End If

            '    Next
            'End If


            'Dim cSchedule2 As New clsMaintenance
            'Dim dtDetail2 As New DataTable
            'dtDetail2 = Session("ScheduleService_Edit.dtKM")

            'If Not dtDetail2 Is Nothing Then
            '    For i As Integer = 0 To dtDetail2.Rows.Count - 1
            '        Dim Transaction2 As String = String.Empty
            '        '    Dim Payment As String = String.Empty


            '        If Not DBNull.Value.Equals(dtDetail2.Rows(i).Item("AssetCode2").ToString) Then
            '            Transaction2 = dtDetail2.Rows(i).Item("AssetCode2").ToString
            '        End If
            '        '    'If Not DBNull.Value.Equals(dtDetail.Rows(i).Item("PaymentType_StaffClaim").ToString) Then
            '        '    '    Transaction = dtDetail.Rows(i).Item("PaymentType_StaffClaim").ToString
            '        '    'End If
            '        If String.IsNullOrEmpty(Transaction2) Then
            '            strErrorMessage += "List Of Transaction Must Be Filled In. <br/>"
            '        End If

            '    Next
            'End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cScheduleService As New clsMaintenance
            cScheduleService.PkScheduleService = Session("ScheduleServiceEdit.Pk")
            cScheduleService.ScheduleCode = txtservicecode.Text
            cScheduleService.AssetService = txtservice.Text
            cScheduleService.TypeService = txtservicetipe.Text
            cScheduleService.PeriodSchedule = rbtype.SelectedValue
            If rbtype.SelectedValue = "Time / Day" Then
                cScheduleService.dtDay = Session("ScheduleService_Edit.dtDay")
            End If

            If rbtype.SelectedValue = "Hour / Shot" Then
                'cScheduleService.dtHour = Session("ScheduleService_Edit.dtHour")
                cScheduleService.dtDay = Session("ScheduleService_Edit.dtDay")
            End If

            If rbtype.SelectedValue = "KM + Time" Then
                'cScheduleService.dtKM = Session("ScheduleService_Edit.dtKM")
                cScheduleService.dtDay = Session("ScheduleService_Edit.dtDay")
            End If
            cScheduleService.PICByScheduleService = Session("UserPK")
            cScheduleService.PICDateScheduleService = Date.Now
            If cScheduleService.EditScheduleService(strErrorMessage) Then
                Dim cAuditTrail As New clsMaintenance
                cAuditTrail.TypeScheduleService = "Edit"
                cAuditTrail.PICByScheduleService = Session("UserPK")
                cAuditTrail.PICDateScheduleService = Date.Now
                cAuditTrail.PageScheduleService = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionScheduleService = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtservicecode.Text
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
    Protected Sub gvDay_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs)
        Try
            gvDay.EditIndex = -1
            Dim dtAccount As New DataTable
            dtAccount = Session("ScheduleService_Edit.dtDay")
            gvDay.DataSource = dtAccount
            gvDay.DataBind()

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvDay_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvDay.RowDeleting
        Try
            Dim dtHeader As New DataTable
            dtHeader = Session("ScheduleService_Edit.dtDay")
            Dim RefNo As String = dtHeader.Rows(e.RowIndex).Item("AssetCode")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                Session("ScheduleService_Edit.dtDay") = dtHeader

                gvDay.DataSource = dtHeader
                gvDay.DataBind()
            Else
                Session("ScheduleService_Edit.dtDay") = dtHeader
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
    Protected Sub gvDay_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs)
        Try
            If e.CommandName.Equals("AddNew") Then
                Dim txtAssetCode As TextBox = gvDay.FooterRow.FindControl("txtAssetCode")
                'Dim txtDesc As TextBox = gvDay.FooterRow.FindControl("txtDesc")
                'Dim txtTime As TextBox = gvDay.FooterRow.FindControl("txtTime")
                'Dim txtKM As TextBox = gvDay.FooterRow.FindControl("txtKM")
                'Dim txtDate As TextBox = gvDay.FooterRow.FindControl("txtDate")

                If String.IsNullOrEmpty(txtAssetCode.Text) Then
                    Throw New Exception("Invalid Data. Please Fill In All Columns.")
                End If

                Dim dtAccount As New DataTable
                dtAccount = Session("ScheduleService_Edit.dtDay")

                If Not String.IsNullOrEmpty(dtAccount.Rows(0).Item(0).ToString) Then
                    dtAccount.Rows.Add()
                Else
                    gvDay.Rows(0).Cells(8).Visible = True
                    gvDay.Rows(0).Cells(9).Visible = True
                End If
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("AssetCode") = txtAssetCode.Text
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("NameAsset") = TxtNameAsset.Text
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("DescService") = txtDesc.Text
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("TimeService") = txttime.Text
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Time") = txthour.Text
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("KM") = txtKM.Text
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("PlanService") = txtdateservice.Text
                dtAccount.Rows(dtAccount.Rows.Count - 1).Item("ActualService") = txtactual.Text

                Session("ScheduleService_Edit.dtDay") = dtAccount

                gvDay.DataSource = dtAccount
                gvDay.DataBind()
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvDay_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs)
        Try
            gvDay.EditIndex = e.NewEditIndex
            Dim dtScheduleService As New DataTable
            dtScheduleService = Session("ScheduleService_Edit.dtDay")
            gvDay.DataSource = dtScheduleService
            gvDay.DataBind()
            Dim RefNo1 As Label = gvDay.Rows(gvDay.EditIndex).FindControl("lblCodeAsset")
            Dim RefNo2 As Label = gvDay.Rows(gvDay.EditIndex).FindControl("lblNameAsset")
            Dim RefNo3 As Label = gvDay.Rows(gvDay.EditIndex).FindControl("lblDesc")
            Dim RefNo4 As Label = gvDay.Rows(gvDay.EditIndex).FindControl("lblTimeService")
            Dim RefNo5 As Label = gvDay.Rows(gvDay.EditIndex).FindControl("lblTime")
            Dim RefNo6 As Label = gvDay.Rows(gvDay.EditIndex).FindControl("lblKM")
            Dim RefNo7 As Label = gvDay.Rows(gvDay.EditIndex).FindControl("lblDateService")
            Dim RefNo8 As Label = gvDay.Rows(gvDay.EditIndex).FindControl("lblActualService")
            If dtScheduleService.Rows.Count >= 1 Then
                For i As Integer = 0 To dtScheduleService.Rows.Count - 1
                    If (dtScheduleService.Rows(i).Item("AssetCode") = RefNo1.Text) And (dtScheduleService.Rows(i).Item("NameAsset") = RefNo2.Text) And (dtScheduleService.Rows(i).Item("DescService") = RefNo3.Text) And (dtScheduleService.Rows(i).Item("TimeService") = RefNo4.Text) And (dtScheduleService.Rows(i).Item("Time") = RefNo5.Text) And (dtScheduleService.Rows(i).Item("KM") = RefNo6.Text) And (dtScheduleService.Rows(i).Item("PlanService") = RefNo7.Text) And (dtScheduleService.Rows(i).Item("ActualService") = RefNo8.Text) Then
                        txtAssetCode.Text = dtScheduleService.Rows(i).Item("AssetCode")
                        TxtNameAsset.Text = dtScheduleService.Rows(i).Item("NameAsset")
                        txtDesc.Text = dtScheduleService.Rows(i).Item("DescService")
                        txttime.Text = dtScheduleService.Rows(i).Item("TimeService")
                        txthour.Text = dtScheduleService.Rows(i).Item("Time")
                        txtKM.Text = dtScheduleService.Rows(i).Item("KM")
                        txtdateservice.Text = dtScheduleService.Rows(i).Item("PlanService")
                        txtactual.Text = dtScheduleService.Rows(i).Item("ActualService")
                        dtScheduleService.Rows.Remove(dtScheduleService.Rows(i))
                        Exit For
                    End If
                Next
            End If
            gvDay.EditIndex = -1
            If dtScheduleService.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtScheduleService.NewRow()

                dr("AssetCode") = ""
                dr("NameAsset") = ""
                dr("DescService") = ""
                dr("TimeService") = ""
                dr("Time") = ""
                dr("KM") = ""
                'dr("PlanService") = ""
                'dr("ActualService") = ""
                dtScheduleService.Rows.Add(dr)

                '    Session("ScheduleService_Edit.dtDay") = dtHeader

                gvDay.DataSource = dtScheduleService
                gvDay.DataBind()
                gvDay.Rows(0).Cells(10).Visible = False
                gvDay.Rows(0).Cells(9).Visible = False
            Else
                Session("ScheduleService_Edit.dtDay") = dtScheduleService
                gvDay.DataSource = dtScheduleService
                gvDay.DataBind()
            End If

        Catch ex As Exception
            gvDay.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub
    'Protected Sub gvHour_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvHour.RowDataBound
    '    Try
    '        If e.Row.RowType = DataControlRowType.Footer Then

    '        End If
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub
    'Protected Sub gvHour_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs)
    '    Try
    '        gvHour.EditIndex = -1
    '        Dim dtAccount As New DataTable
    '        dtAccount = Session("ScheduleService_Edit.dtHour")
    '        gvHour.DataSource = dtAccount
    '        gvHour.DataBind()

    '    Catch ex As Exception
    '        Me.cvErrorMessage.IsValid = False
    '        Me.cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub
    'Protected Sub gvHour_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs)
    '    Try
    '        If e.CommandName.Equals("AddNew") Then
    '            Dim txtAssetCode1 As TextBox = gvDay.FooterRow.FindControl("txtAssetCode1")
    '            '' 'Dim txtDesc1 As TextBox = gvDay.FooterRow.FindControl("txtDesc1")
    '            '' 'Dim txtTime1 As TextBox = gvDay.FooterRow.FindControl("txtTime1")
    '            '' 'Dim txtKM1 As TextBox = gvDay.FooterRow.FindControl("txtKM1")
    '            '' 'Dim txtDate1 As TextBox = gvDay.FooterRow.FindControl("txtDate1")

    '            If String.IsNullOrEmpty(txtAssetCode1.Text) Then
    '                Throw New Exception("Invalid Data. Please Fill In All Columns.")
    '            End If

    '            Dim dtAccount As New DataTable
    '            dtAccount = Session("ScheduleService_Edit.dtHour")


    '            If Not String.IsNullOrEmpty(dtAccount.Rows(0).Item(0).ToString) Then
    '                dtAccount.Rows.Add()
    '            Else
    '                gvHour.Rows(0).Cells(8).Visible = True
    '                gvHour.Rows(0).Cells(9).Visible = True
    '            End If
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("AssetCode") = txtAssetCode1.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("NameAsset") = txtnameasset2.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("DescService") = txtDesc1.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("TimeService") = txttime1.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Time") = txthour1.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("KM") = txtkm1.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("PlanService") = txtplan1.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("ActualService") = txtactual1.Text

    '            Session("ScheduleService_Edit.dtHour") = dtAccount

    '            gvHour.DataSource = dtAccount
    '            gvHour.DataBind()
    '        End If
    '    Catch ex As Exception
    '        Me.cvErrorMessage.IsValid = False
    '        Me.cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub
    'Protected Sub gvHour_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvHour.RowDeleting
    '    Try
    '        Dim dtHeader As New DataTable
    '        dtHeader = Session("ScheduleService_Edit.dtHour")
    '        Dim RefNo As String = dtHeader.Rows(e.RowIndex).Item("AssetCode")

    '        dtHeader.Rows.RemoveAt(e.RowIndex)

    '        If dtHeader.Rows.Count = 0 Then
    '            dtHeader.Rows.Add()

    '            Session("ScheduleService_Edit.dtHour") = dtHeader

    '            gvHour.DataSource = dtHeader
    '            gvHour.DataBind()
    '        Else
    '            Session("ScheduleService_Edit.dtHour") = dtHeader
    '            gvHour.DataSource = dtHeader
    '            gvHour.DataBind()
    '            gvHour.Rows(0).Cells(10).Visible = False
    '            gvHour.Rows(0).Cells(9).Visible = False
    '        End If

    '    Catch ex As Exception
    '        Me.cvErrorMessage.IsValid = False
    '        Me.cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub

    'Protected Sub gvHour_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs)
    '    Try
    '        gvHour.EditIndex = e.NewEditIndex
    '        Dim dtHeader As New DataTable
    '        dtHeader = Session("ScheduleService_Edit.dtHour")
    '        gvHour.DataSource = dtHeader
    '        gvHour.DataBind()
    '        Dim RefNo1 As Label = gvHour.Rows(gvHour.EditIndex).FindControl("lblCodeAsset1")
    '        Dim RefNo2 As Label = gvHour.Rows(gvHour.EditIndex).FindControl("lblNameAsset1")
    '        Dim RefNo3 As Label = gvHour.Rows(gvHour.EditIndex).FindControl("lblDesc1")
    '        Dim RefNo4 As Label = gvHour.Rows(gvHour.EditIndex).FindControl("lblTimeService1")
    '        Dim RefNo5 As Label = gvHour.Rows(gvHour.EditIndex).FindControl("lblTime1")
    '        Dim RefNo6 As Label = gvHour.Rows(gvHour.EditIndex).FindControl("lblKM1")
    '        Dim RefNo7 As Label = gvHour.Rows(gvHour.EditIndex).FindControl("lblDate1")
    '        Dim RefNo8 As Label = gvHour.Rows(gvHour.EditIndex).FindControl("lblActual1")
    '        If dtHeader.Rows.Count >= 1 Then
    '            For i As Integer = 0 To dtHeader.Rows.Count - 1
    '                If (dtHeader.Rows(i).Item("AssetCode") = RefNo1.Text) And (dtHeader.Rows(i).Item("NameAsset") = RefNo2.Text) And (dtHeader.Rows(i).Item("DescService") = RefNo3.Text) And (dtHeader.Rows(i).Item("TimeService") = RefNo4.Text) And (dtHeader.Rows(i).Item("Time") = RefNo5.Text) And (dtHeader.Rows(i).Item("KM") = RefNo6.Text) And (dtHeader.Rows(i).Item("PlanService") = RefNo7.Text) And (dtHeader.Rows(i).Item("ActualService") = RefNo8.Text) Then
    '                    txtAssetCode1.Text = dtHeader.Rows(i).Item("AssetCode")
    '                    txtnameasset2.Text = dtHeader.Rows(i).Item("NameAsset")
    '                    txtDesc1.Text = dtHeader.Rows(i).Item("DescService")
    '                    txttime1.Text = dtHeader.Rows(i).Item("TimeService")
    '                    txthour1.Text = dtHeader.Rows(i).Item("Time")
    '                    txtkm1.Text = dtHeader.Rows(i).Item("KM")
    '                    txtplan1.Text = dtHeader.Rows(i).Item("PlanService")
    '                    txtactual1.Text = dtHeader.Rows(i).Item("ActualService")
    '                    dtHeader.Rows.Remove(dtHeader.Rows(i))
    '                    Exit For
    '                End If
    '            Next
    '        End If
    '        gvHour.EditIndex = -1
    '        If dtHeader.Rows.Count = 0 Then
    '            Dim dr As DataRow
    '            dr = dtHeader.NewRow()

    '            dr("AssetCode") = ""
    '            dr("NameAsset") = ""
    '            dr("DescService") = ""
    '            dr("TimeService") = ""
    '            dr("Time") = ""
    '            dr("KM") = ""
    '            dr("PlanService") = ""
    '            dr("ActualService") = ""
    '            dtHeader.Rows.Add(dr)

    '            ''    'Session("ScheduleService_Edit.dtHour") = dtHeader

    '            gvHour.DataSource = dtHeader
    '            gvHour.DataBind()
    '            gvHour.Rows(0).Cells(10).Visible = False
    '            gvHour.Rows(0).Cells(9).Visible = False
    '        Else
    '            Session("ScheduleService_Edit.dtHour") = dtHeader
    '            gvHour.DataSource = dtHeader
    '            gvHour.DataBind()
    '        End If

    '    Catch ex As Exception
    '        gvHour.EditIndex = -1
    '        Me.cvErrorMessage.IsValid = False
    '        Me.cvErrorMessage.ErrorMessage = ex.Message

    '    End Try
    'End Sub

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
            dtHeader = Session("ScheduleService_Edit.dtDay")

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If dtHeader.Rows(i).Item("AssetCode").ToString = txtAssetCode.Text Then
                    If dtHeader.Rows(i).Item("NameAsset").ToString = TxtNameAsset.Text Then
                        If dtHeader.Rows(i).Item("DescService").ToString = txtDesc.Text Then
                            If dtHeader.Rows(i).Item("TimeService").ToString = txttime.Text Then
                                If dtHeader.Rows(i).Item("Time").ToString = txthour.Text Then
                                    If dtHeader.Rows(i).Item("KM").ToString = txtKM.Text Then
                                        If dtHeader.Rows(i).Item("PlanService").ToString = txtdateservice.Text Then
                                            If dtHeader.Rows(i).Item("ActualService").ToString = txtactual.Text Then
                                                Throw New Exception(strErrorMessage)
                                            End If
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
            Session("ScheduleService_Edit.dtDay") = dtHeader
            gvDay.DataSource = dtHeader
            gvDay.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    'Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
    '    Try
    '        strErrorMessage = ""
    '        If String.IsNullOrEmpty(txtAssetCode1.Text) Then
    '            strErrorMessage += "Asset Code Must Be Filled In.<br />"
    '        End If
    '        If String.IsNullOrEmpty(txtnameasset2.Text) Then
    '            strErrorMessage += "Name Asset Must Be Filled In.<br />"
    '        End If
    '        If String.IsNullOrEmpty(txtDesc1.Text) Then
    '            strErrorMessage += "Description Must Be Filled In.<br />"
    '        End If
    '        If String.IsNullOrEmpty(txtplan1.Text) Then
    '            strErrorMessage += "Plan Must Be Selected.<br />"
    '        End If
    '        If String.IsNullOrEmpty(txtactual1.Text) Then
    '            strErrorMessage += "Actual Must Be Selected.<br />"
    '        End If
    '        If Not String.IsNullOrEmpty(strErrorMessage) Then
    '            Throw New Exception(strErrorMessage)
    '        End If
    '        Dim dtSource2 As DataTable = New DataTable()
    '        dtSource2.Columns.Add("AssetCode")
    '        dtSource2.Columns.Add("NameAsset")
    '        dtSource2.Columns.Add("DescService")
    '        dtSource2.Columns.Add("TimeService")
    '        dtSource2.Columns.Add("Time")
    '        dtSource2.Columns.Add("KM")
    '        dtSource2.Columns.Add("PlanService")
    '        dtSource2.Columns.Add("ActualService")

    '        Dim dr2 As DataRow
    '        dr2 = dtSource2.NewRow()
    '        dr2("AssetCode") = ""
    '        dr2("NameAsset") = ""
    '        dr2("DescService") = ""
    '        dr2("TimeService") = ""
    '        dr2("Time") = ""
    '        dr2("KM") = ""
    '        dr2("PlanService") = ""
    '        dr2("ActualService") = ""
    '        dtSource2.Rows.Add(dr2)

    '        ViewState("dtHour") = dtSource2
    '        Dim dtHeader1 As New DataTable
    '        'dtHeader1 = Session("ScheduleService_Edit.dtHour")
    '        dtHeader1 = ViewState("dtHour")

    '        For i As Integer = 0 To dtHeader1.Rows.Count - 1
    '            If dtHeader1.Rows(i).Item("AssetCode").ToString = txtAssetCode1.Text Then
    '                If dtHeader1.Rows(i).Item("NameAsset").ToString = txtnameasset2.Text Then
    '                    If dtHeader1.Rows(i).Item("DescService").ToString = txtDesc1.Text Then
    '                        If dtHeader1.Rows(i).Item("TimeService").ToString = txttime1.Text Then
    '                            If dtHeader1.Rows(i).Item("Time").ToString = txthour1.Text Then
    '                                If dtHeader1.Rows(i).Item("KM").ToString = txtkm1.Text Then
    '                                    If dtHeader1.Rows(i).Item("PlanService").ToString = txtplan1.Text Then
    '                                        If dtHeader1.Rows(i).Item("ActualService").ToString = txtactual1.Text Then
    '                                        End If
    '                                        Throw New Exception(strErrorMessage)
    '                                    End If
    '                                End If
    '                            End If
    '                        End If
    '                    End If
    '                End If
    '            End If
    '        Next

    '        Dim dr1 As DataRow
    '        dr1 = dtHeader1.NewRow()
    '        dr1("AssetCode") = txtAssetCode1.Text
    '        dr1("NameAsset") = txtnameasset2.Text
    '        dr1("DescService") = txtDesc1.Text
    '        dr1("TimeService") = txthour1.Text
    '        dr1("Time") = txttime1.Text
    '        dr1("KM") = txtkm1.Text
    '        dr1("PlanService") = txtplan1.Text
    '        dr1("ActualService") = txtactual1.Text
    '        dtHeader1.Rows.Add(dr1)

    '        txtAssetCode1.Text = ""
    '        txtnameasset2.Text = ""
    '        txtDesc1.Text = ""
    '        txttime1.Text = ""
    '        txthour1.Text = ""
    '        txtkm1.Text = ""
    '        txtplan1.Text = ""
    '        txtactual1.Text = ""

    '        If String.IsNullOrEmpty(dtHeader1.Rows(0).Item(0).ToString) Then
    '            dtHeader1.Rows.RemoveAt(0)
    '        End If
    '        Session("ScheduleService_Edit.dtHour") = dtHeader1
    '        gvHour.DataSource = dtHeader1
    '        gvHour.DataBind()
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub
    'Protected Sub GridView1_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GridView1.RowDataBound
    '    Try
    '        If e.Row.RowType = DataControlRowType.Footer Then

    '        End If
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub
    'Protected Sub GridView1_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs)
    '    Try
    '        GridView1.EditIndex = -1
    '        Dim dtAccount As New DataTable
    '        dtAccount = Session("ScheduleService_Edit.dtKM")
    '        GridView1.DataSource = dtAccount
    '        GridView1.DataBind()

    '    Catch ex As Exception
    '        Me.cvErrorMessage.IsValid = False
    '        Me.cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub
    'Protected Sub GridView1_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs)
    '    Try
    '        If e.CommandName.Equals("AddNew") Then
    '            Dim txtAssetCode2 As TextBox = gvDay.FooterRow.FindControl("txtAssetCode2")
    '            '' 'Dim txtDesc2 As TextBox = gvDay.FooterRow.FindControl("txtDesc")
    '            '' 'Dim txtTime2 As TextBox = gvDay.FooterRow.FindControl("txtTime")
    '            '' 'Dim txtKM2 As TextBox = gvDay.FooterRow.FindControl("txtKM")
    '            '' 'Dim txtDate2 As TextBox = gvDay.FooterRow.FindControl("txtDate")

    '            If String.IsNullOrEmpty(txtAssetCode2.Text) Then
    '                Throw New Exception("Invalid Data. Please Fill In All Columns.")
    '            End If

    '            Dim dtAccount As New DataTable
    '            dtAccount = Session("ScheduleService_Edit.dtKM")


    '            If Not String.IsNullOrEmpty(dtAccount.Rows(0).Item(0).ToString) Then
    '                dtAccount.Rows.Add()
    '            Else
    '                GridView1.Rows(0).Cells(10).Visible = True
    '                GridView1.Rows(0).Cells(9).Visible = True
    '            End If
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("AssetCode") = txtAssetCode2.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("NameAsset") = txtNameAsset3.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("DescService") = txtDesc2.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("TimeService") = txttime2.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Time") = txthour2.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("KM") = txtkm2.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("PlanService") = txtplan2.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("ActualService") = txtactual2.Text

    '            Session("ScheduleService_Edit.dtKM") = dtAccount

    '            GridView1.DataSource = dtAccount
    '            GridView1.DataBind()
    '        End If
    '    Catch ex As Exception
    '        Me.cvErrorMessage.IsValid = False
    '        Me.cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub
    'Protected Sub GridView1_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles GridView1.RowDeleting
    '    Try
    '        Dim dtHeader As New DataTable
    '        dtHeader = Session("ScheduleService_Edit.dtKM")
    '        Dim RefNo As String = dtHeader.Rows(e.RowIndex).Item("NameAsset")

    '        dtHeader.Rows.RemoveAt(e.RowIndex)

    '        If dtHeader.Rows.Count = 0 Then
    '            dtHeader.Rows.Add()

    '            Session("ScheduleService_Edit.dtKM") = dtHeader

    '            GridView1.DataSource = dtHeader
    '            GridView1.DataBind()
    '        Else
    '            Session("ScheduleService_Edit.dtKM") = dtHeader
    '            GridView1.DataSource = dtHeader
    '            GridView1.DataBind()
    '            GridView1.Rows(0).Cells(10).Visible = False
    '            GridView1.Rows(0).Cells(9).Visible = False
    '        End If

    '    Catch ex As Exception
    '        Me.cvErrorMessage.IsValid = False
    '        Me.cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub

    'Protected Sub GridView1_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs)
    '    Try
    '        GridView1.EditIndex = e.NewEditIndex
    '        Dim dtHeader As New DataTable
    '        dtHeader = Session("ScheduleService_Edit.dtKM")
    '        GridView1.DataSource = dtHeader
    '        GridView1.DataBind()
    '        Dim RefNo1 As Label = GridView1.Rows(GridView1.EditIndex).FindControl("lblCodeAsset2")
    '        Dim RefNo2 As Label = GridView1.Rows(GridView1.EditIndex).FindControl("lblNameAsset2")
    '        Dim RefNo3 As Label = GridView1.Rows(GridView1.EditIndex).FindControl("lblDesc2")
    '        Dim RefNo4 As Label = GridView1.Rows(GridView1.EditIndex).FindControl("lblTimeService2")
    '        Dim RefNo5 As Label = GridView1.Rows(GridView1.EditIndex).FindControl("lblTime2")
    '        Dim RefNo6 As Label = GridView1.Rows(GridView1.EditIndex).FindControl("lblKM2")
    '        Dim RefNo7 As Label = GridView1.Rows(GridView1.EditIndex).FindControl("lblDate2")
    '        Dim RefNo8 As Label = GridView1.Rows(GridView1.EditIndex).FindControl("lblActual2")
    '        If dtHeader.Rows.Count >= 1 Then
    '            For i As Integer = 0 To dtHeader.Rows.Count - 1
    '                If (dtHeader.Rows(i).Item("AssetCode") = RefNo1.Text) And (dtHeader.Rows(i).Item("NameAsset") = RefNo2.Text) And (dtHeader.Rows(i).Item("DescService") = RefNo3.Text) And (dtHeader.Rows(i).Item("TimeService") = RefNo4.Text) And (dtHeader.Rows(i).Item("Time") = RefNo5.Text) And (dtHeader.Rows(i).Item("KM") = RefNo6.Text) And (dtHeader.Rows(i).Item("PlanService") = RefNo7.Text) And (dtHeader.Rows(i).Item("ActualService") = RefNo8.Text) Then
    '                    txtAssetCode2.Text = dtHeader.Rows(i).Item("AssetCode")
    '                    txtNameAsset3.Text = dtHeader.Rows(i).Item("NameAsset")
    '                    txtDesc2.Text = dtHeader.Rows(i).Item("DescService")
    '                    txttime2.Text = dtHeader.Rows(i).Item("TimeService")
    '                    txthour2.Text = dtHeader.Rows(i).Item("Time")
    '                    txtkm2.Text = dtHeader.Rows(i).Item("KM")
    '                    txtplan2.Text = dtHeader.Rows(i).Item("PlanService")
    '                    txtactual2.Text = dtHeader.Rows(i).Item("ActualService")
    '                    dtHeader.Rows.Remove(dtHeader.Rows(i))
    '                    Exit For
    '                End If
    '            Next
    '        End If
    '        GridView1.EditIndex = -1
    '        If dtHeader.Rows.Count = 0 Then
    '            Dim dr As DataRow
    '            dr = dtHeader.NewRow()

    '            dr("AssetCode") = ""
    '            dr("NameAsset") = ""
    '            dr("DescService") = ""
    '            dr("TimeService") = ""
    '            dr("Time") = ""
    '            dr("KM") = ""
    '            dr("PlanService") = ""
    '            dr("ActualService") = ""
    '            dtHeader.Rows.Add(dr)

    '            ''    'Session("ScheduleService_Edit.dtKM") = dtHeader

    '            GridView1.DataSource = dtHeader
    '            GridView1.DataBind()
    '            GridView1.Rows(0).Cells(10).Visible = False
    '            GridView1.Rows(0).Cells(9).Visible = False
    '        Else
    '            Session("ScheduleService_Edit.dtKM") = dtHeader
    '            GridView1.DataSource = dtHeader
    '            GridView1.DataBind()
    '        End If

    '    Catch ex As Exception
    '        GridView1.EditIndex = -1
    '        Me.cvErrorMessage.IsValid = False
    '        Me.cvErrorMessage.ErrorMessage = ex.Message

    '    End Try
    'End Sub

    'Protected Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
    '    Try
    '        strErrorMessage = ""
    '        If String.IsNullOrEmpty(txtAssetCode2.Text) Then
    '            strErrorMessage += "Asset Code Must Be Filled In.<br />"
    '        End If
    '        If String.IsNullOrEmpty(txtNameAsset3.Text) Then
    '            strErrorMessage += "Name Asset Must Be Filled In.<br />"
    '        End If
    '        If String.IsNullOrEmpty(txtDesc2.Text) Then
    '            strErrorMessage += "Description Must Be Filled In.<br />"
    '        End If
    '        If String.IsNullOrEmpty(txtplan2.Text) Then
    '            strErrorMessage += "Plan Must Be Selected.<br />"
    '        End If
    '        If String.IsNullOrEmpty(txtactual2.Text) Then
    '            strErrorMessage += "Actual Must Be Selected.<br />"
    '        End If
    '        If Not String.IsNullOrEmpty(strErrorMessage) Then
    '            Throw New Exception(strErrorMessage)
    '        End If

    '        Dim dtHeader1 As New DataTable
    '        dtHeader1 = Session("ScheduleService_Edit.dtKM")

    '        For i As Integer = 0 To dtHeader1.Rows.Count - 1
    '            If dtHeader1.Rows(i).Item("AssetCode").ToString = txtAssetCode2.Text Then
    '                If dtHeader1.Rows(i).Item("NameAsset").ToString = txtNameAsset3.Text Then
    '                    If dtHeader1.Rows(i).Item("DescService").ToString = txtDesc2.Text Then
    '                        If dtHeader1.Rows(i).Item("TimeService").ToString = txttime2.Text Then
    '                            If dtHeader1.Rows(i).Item("Time").ToString = txthour2.Text Then
    '                                If dtHeader1.Rows(i).Item("KM").ToString = txtkm2.Text Then
    '                                    If dtHeader1.Rows(i).Item("PlanService").ToString = txtplan2.Text Then
    '                                        If dtHeader1.Rows(i).Item("ActualService").ToString = txtactual2.Text Then
    '                                        End If
    '                                        Throw New Exception(strErrorMessage)
    '                                    End If
    '                                End If
    '                            End If
    '                        End If
    '                    End If
    '                End If
    '            End If
    '        Next

    '        Dim dr1 As DataRow
    '        dr1 = dtHeader1.NewRow()
    '        dr1("AssetCode") = txtAssetCode2.Text
    '        dr1("NameAsset") = txtNameAsset3.Text
    '        dr1("DescService") = txtDesc2.Text
    '        dr1("TimeService") = txttime2.Text
    '        dr1("Time") = txthour2.Text
    '        dr1("KM") = txtkm2.Text
    '        dr1("PlanService") = txtplan2.Text
    '        dr1("ActualService") = txtactual2.Text
    '        dtHeader1.Rows.Add(dr1)

    '        txtAssetCode2.Text = ""
    '        txtNameAsset3.Text = ""
    '        txtDesc2.Text = ""
    '        txttime2.Text = ""
    '        txthour2.Text = ""
    '        txtkm2.Text = ""
    '        txtplan2.Text = ""
    '        txtactual2.Text = ""
    '        If String.IsNullOrEmpty(dtHeader1.Rows(0).Item(0).ToString) Then
    '            dtHeader1.Rows.RemoveAt(0)
    '        End If
    '        Session("ScheduleService_Edit.dtKM") = dtHeader1
    '        GridView1.DataSource = dtHeader1
    '        GridView1.DataBind()
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub
    Public Sub TypeHour()
        If rbtype.SelectedValue = "Time / Day" Then
            txtservicetipe.Text = "1"
            'PanelKM.Visible = False
            'PanelDay.Visible = True
            'PanelHour.Visible = False
            'Panel1.Visible = True
            'Panel2.Visible = False
            'Panel3.Visible = False
            'ResetGrid("1")
        ElseIf rbtype.SelectedValue = "Hour / Shot" Then
            txtservicetipe.Text = "2"
            'PanelHour.Visible = True
            'Panel2.Visible = True
            'PanelDay.Visible = False
            'Panel1.Visible = False
            'Panel3.Visible = False
            'PanelKM.Visible = False
            'ResetGrid("1")

        Else
            rbtype.SelectedValue = "KM + Time"
            txtservicetipe.Text = "3"
            'PanelHour.Visible = False
            'Panel2.Visible = False
            'PanelDay.Visible = False
            'Panel1.Visible = False
            'Panel3.Visible = True
            'PanelKM.Visible = True
            'ResetGrid("1")

        End If
    End Sub

    Sub Kartu()
        Dim dtDay As New DataTable
        dtDay = Session("ScheduleService_Edit.dtDay")

        Dim dtHour As New DataTable
        dtHour = Session("ScheduleService_Edit.dtHour")

        Dim dtKM As New DataTable
        dtKM = Session("ScheduleService_Edit.dtKM")

        If rbtype.SelectedValue = "Time / Day" Then
            Session("ScheduleService_Edit.dtHour") = dtHour
            dtHour.Rows.Clear()

            Session("ScheduleService_Edit.dtKM") = dtKM
            dtKM.Rows.Clear()

        ElseIf rbtype.SelectedValue = "Hour / Shot" Then
            Session("ScheduleService_Edit.dtDay") = dtDay
            dtDay.Rows.Clear()

            Session("ScheduleService_Edit.dtKM") = dtKM
            If dtKM Is Nothing Then
                Session("ScheduleService_Edit.dtKM") = dtKM
            Else
                dtKM.Rows.Clear()
            End If

        Else
            Session("ScheduleService_Edit.dtDay") = dtDay
            dtDay.Rows.Clear()

            Session("ScheduleService_Edit.dtHour") = dtHour
            dtHour.Rows.Clear()
        End If
    End Sub

    Protected Sub rbtype_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbtype.SelectedIndexChanged
        TypeHour()
        'Kartu()
    End Sub
End Class