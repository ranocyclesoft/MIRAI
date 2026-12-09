Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Public Class PayrollProcess_View
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim TotalPage As Integer

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then


                            Dim cPayrollProcessDate As New clsHRD

                            cPayrollProcessDate.Process = ddlProcess.Text
                            cPayrollProcessDate.ProcessBatch = ddlBatch.Text
                            'Untuk Salary'
                            If cPayrollProcessDate.RetreiveDate(strErrorMessage) Then
                                hfPK.Value = cPayrollProcessDate.PkPayrollProcess
                                txtLastProcessDate.Text = Format(cPayrollProcessDate.ProcessLastDate, "dd-MMM-yyyy")
                                txtProcessDate.Text = DateTime.Now.ToString("dd-MMM-yyyy")

                            End If

                            'Untuk THR'
                            If cPayrollProcessDate.RetreiveDateTHR(strErrorMessage) Then
                                hfPK.Value = cPayrollProcessDate.PkPayrollProcess
                                txtLastProcessDate.Text = Format(cPayrollProcessDate.ProcessLastDate, "dd-MMM-yyyy")
                                txtProcessDate.Text = DateTime.Now.ToString("dd-MMM-yyyy")

                            End If

                            txtLastProcessDate.Text = Date.Now.ToString("dd-MMM-yyyy")
                            txtProcessDate.Text = Date.Now.ToString("dd-MMM-yyyy")

                            If cPayrollProcessDate.ApprovalStatus = "Full Approved" Then
                                btnNew.Enabled = False
                                btnNew.BackColor = Drawing.Color.Gray
                            ElseIf cPayrollProcessDate.ApprovalStatus = " " Or cPayrollProcessDate.ApprovalStatus = "Open Submit" Then
                                btnNew.Enabled = True
                            End If

                            Dim cPayrollProcessDetail As New clsHRD
                            cPayrollProcessDetail.PkPayrollProcess = hfPK.Value
                            Dim dsDataDetail As New DataTable

                            If hfPK.Value <> 0 Then
                                If cPayrollProcessDetail.RetrievePayrollDetailRetrieveAll(dsDataDetail, strErrorMessage) Then

                                    ViewState("PayrollProcess_New.dtItem") = dsDataDetail
                                    If dsDataDetail.Rows.Count = 0 Then
                                        dsDataDetail.Rows.Add()
                                        gvItem.DataSource = dsDataDetail
                                        gvItem.DataBind()

                                    Else
                                        gvItem.DataSource = dsDataDetail
                                        gvItem.DataBind()
                                        btnNew.Visible = True
                                    End If
                                End If
                            Else
                                ViewState("PayrollProcess_New.dtItem") = ""
                                Dim dtItem As New DataTable
                                dtItem.Columns.Add("FkMsPosition")
                                dtItem.Columns.Add("PositionCode")
                                dtItem.Columns.Add("PositionName")
                                dtItem.Columns.Add("ApprovalStatus")
                                ViewState("PayrollProcess_New.dtItem") = dtItem
                                dtItem.Rows.Add()
                                gvItem.DataSource = dtItem
                                gvItem.DataBind()
                                'gvItem.Rows(0).Cells(4).Visible = False
                                'gvItem.Rows(0).Cells(5).Visible = False
                                btnNew.Visible = True
                            End If

                            Dim cPayrollProcess As New clsAuditTrail
                            Dim dsdata1 As New DataSet

                            Dim cAuditTrail As New clsHRD
                            cPayrollProcess.PICBy = Session("UserPK")
                            cPayrollProcess.PICDate = Date.Now
                            cPayrollProcess.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cPayrollProcess.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cPayrollProcess.CreateAccessTrail(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If
                            'Else
                            '    ddlBatch.SelectedIndex = 0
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


    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Try
            strErrorMessage = ""
            'If String.IsNullOrEmpty(txtBranch.Text) Then
            '    strErrorMessage += "Branch Must Be Filled In.<br />"
            'End If
            'If String.IsNullOrEmpty(txtItemGroup.Text) Then
            '    strErrorMessage += "Item Group Must Be Filled In.<br />"
            'End If
            If String.IsNullOrEmpty(gvItem.Rows(0).Cells(1).ToString) Then
                strErrorMessage += "No Position Selected.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dsdata As New DataSet
            Dim cPayrollProcess As New clsHRD


            'cPayrollProcess.ProcessLastDate = txtLastProcessDate.Text
            cPayrollProcess.ProcessDate = CDate(txtProcessDate.Text)
            cPayrollProcess.Process = ddlProcess.SelectedValue
            cPayrollProcess.ProcessBatch = ddlBatch.SelectedValue
            cPayrollProcess.PICByProcess = Session("UserPK")
            cPayrollProcess.dtItem = ViewState("PayrollProcess_New.dtItem")
            cPayrollProcess.ProcessLastDate = CDate(txtLastProcessDate.Text)
            cPayrollProcess.PkPayrollProcess = hfPK.Value
            If cPayrollProcess.CheckPayrollProcessInsert(strErrorMessage) Then
                If cPayrollProcess.ResultPayrollProcess = 0 Then
                    If cPayrollProcess.CreatePayrollProcess(strErrorMessage) Then
                        'If cPayrollProcess.RetrieveGeneratePayroll(dsdata, strErrorMessage) Then
                        Dim cAuditTrail As New clsHRD
                        cAuditTrail.TypePayrollProcess = "Create New"
                        cAuditTrail.PICByPayrollProcess = Session("UserPK")
                        cAuditTrail.PICDatePayrollProcess = Date.Now
                        cAuditTrail.PagePayrollProcess = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                        cAuditTrail.DescriptionPayrollProcess = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtProcessDate.Text
                        If Not cAuditTrail.CreateActionTrailPayrollProcess(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("PayrollProcess_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                    'End If
                Else
                If cPayrollProcess.EditPayrollProcess(strErrorMessage) Then 'And cPurchaseRequest.CreatePaymentVoucherDetail(strErrorMessage) Then
                    'If cPayrollProcess.RetrieveGeneratePayroll(dsdata, strErrorMessage) Then
                    Dim cAuditTrail As New clsHRD
                            cAuditTrail.TypePayrollProcess = "Edit"
                            cAuditTrail.PICByPayrollProcess = Session("UserPK")
                            cAuditTrail.PICDatePayrollProcess = Date.Now
                            cAuditTrail.PagePayrollProcess = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionPayrollProcess = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtProcessDate.Text
                            If Not cAuditTrail.CreateActionTrailPayrollProcess(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            Response.Redirect("PayrollProcess_View.aspx")
                        Else
                            Throw New Exception(strErrorMessage)
                        End If
                    End If
                'End If
                Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Private Sub GenerateProcesSalary()

        Try
            Dim conGetLoanPurpose As New SqlConnection(ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString)
            Dim cmdGetLoanPurpose As New SqlCommand("EXEC PayrollProcessSalaryBatch1", conGetLoanPurpose)
            Dim sdaGetLoanPurpose As New SqlDataAdapter(cmdGetLoanPurpose)
            Dim dtGetLoanPurpose As New DataTable()
            sdaGetLoanPurpose.Fill(dtGetLoanPurpose)
            ddlBatch.DataSource = dtGetLoanPurpose
            ddlBatch.DataTextField = "ProcessBatch"
            ddlBatch.DataValueField = "ProcessBatch"
            ddlBatch.DataBind()
            conGetLoanPurpose.Close()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub
    Protected Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Response.Redirect("PayrollProcess_View.aspx")
    End Sub

    Protected Sub gvItem_RowCommand(ByVal sender As Object, ByVal e As GridViewCommandEventArgs)
        Try
            If e.CommandName.Equals("AddNew") Then
                Dim txtPosition As TextBox = gvItem.FooterRow.FindControl("txtPosition")
                Dim txtPositionName As TextBox = gvItem.FooterRow.FindControl("txtPositionName")
                Dim hfPosition As HiddenField = gvItem.FooterRow.FindControl("hfPosition")


                strErrorMessage = ""
                If String.IsNullOrEmpty(txtPosition.Text) Then
                    strErrorMessage += "No Position Selected.<br />"
                End If

                If Not String.IsNullOrEmpty(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                'Dim Price As String

                'Dim constr As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                'Using con As New SqlConnection(constr)
                '    Using cmd As New SqlCommand()
                '        cmd.CommandText = "select top 1 price from Ms_Price a inner join Ms_Item b on a.Fk_Item = b.Pk_Item where b.pk_item = " + hfItem.Value
                '        cmd.Connection = con
                '        con.Open()
                '        Using sdr As SqlDataReader = cmd.ExecuteReader()
                '            sdr.Read()
                '            Price = FormatNumber(sdr("Price").ToString(), 0)
                '        End Using
                '        con.Close()
                '    End Using
                'End Using



                'Dim cPosition As New clsHRD
                'cPosition.PkPPosition = hfPosition.Value
                'If cPosition.RetrievePPositionPK(strErrorMessage) Then

                '    txtPosition.Text = cPosition.PPositionCode
                '    txtPositionName.Text = cPosition.PPositionName

                'Else
                '    Throw New Exception(strErrorMessage)
                'End If

                Dim dtItem As New DataTable
                dtItem = ViewState("PayrollProcess_New.dtItem")

                For i As Integer = 0 To dtItem.Rows.Count - 1
                    If hfPosition.Value = dtItem.Rows(i).Item("FkMsPosition").ToString Then
                        Throw New Exception("Position Already Selected.")
                    End If
                Next

                If Not String.IsNullOrEmpty(dtItem.Rows(0).Item(0).ToString) Then
                    dtItem.Rows.Add()
                Else
                    'gvItem.Rows(0).Cells(4).Visible = True
                    'gvItem.Rows(0).Cells(5).Visible = True
                End If


                dtItem.Rows(dtItem.Rows.Count - 1).Item("FkMsPosition") = hfPosition.Value
                dtItem.Rows(dtItem.Rows.Count - 1).Item("PositionCode") = txtPosition.Text
                dtItem.Rows(dtItem.Rows.Count - 1).Item("PositionName") = txtPositionName.Text

                ViewState("PayrollProcess_New.dtItem") = dtItem

                gvItem.DataSource = dtItem
                gvItem.DataBind()

            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowDeleting(ByVal sender As Object, ByVal e As GridViewDeleteEventArgs)
        Try
            Dim dtItem As New DataTable
            dtItem = ViewState("PayrollProcess_New.dtItem")

            'Dim Price As String

            'Dim constr As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
            'Using con As New SqlConnection(constr)
            '    Using cmd As New SqlCommand()
            '        cmd.CommandText = "select top 1 price from Ms_Price a inner join Ms_Item b on a.Fk_Item = b.Pk_Item where b.pk_item = " + hfItem.Value
            '        cmd.Connection = con
            '        con.Open()
            '        Using sdr As SqlDataReader = cmd.ExecuteReader()
            '            sdr.Read()
            '            Price = FormatNumber(sdr("Price").ToString(), 0)
            '        End Using
            '        con.Close()
            '    End Using
            'End Using
            dtItem.Rows.RemoveAt(e.RowIndex)

            If dtItem.Rows.Count = 0 Then
                dtItem.Rows.Add()

                ViewState("PayrollProcess_New.dtItem") = dtItem

                gvItem.DataSource = dtItem
                gvItem.DataBind()

                'gvItem.Rows(0).Cells(4).Visible = False
                'gvItem.Rows(0).Cells(5).Visible = False
            Else
                ViewState("PayrollProcess_New.dtItem") = dtItem

                gvItem.DataSource = dtItem
                gvItem.DataBind()
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowEditing(ByVal sender As Object, ByVal e As GridViewEditEventArgs)
        Try
            gvItem.EditIndex = e.NewEditIndex
            Dim dtItem As New DataTable
            dtItem = ViewState("PayrollProcess_New.dtItem")
            gvItem.DataSource = dtItem
            gvItem.DataBind()

            Dim hfPositionEdit As HiddenField = gvItem.Rows(gvItem.EditIndex).FindControl("hfPositionEdit")
            Dim txtPositionEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtPositionEdit")
            Dim txtPositionNameEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtPositionNameEdit")
            Dim btnBrowsePositionEdit As Button = gvItem.Rows(gvItem.EditIndex).FindControl("btnBrowsePositionEdit")
            'If dtItem.Rows.Count >= 1 Then
            '    For i As Integer = 0 To dtItem.Rows.Count - 1
            '        If (dtItem.Rows(i).Item("FkMsPosition") = hfPositionEdit.Value) And (dtItem.Rows(i).Item("PositionCode") = txtPositionEdit.Text) And (dtItem.Rows(i).Item("PositionName") = txtPositionNameEdit.Text) Then
            '            hfPositionEdit.Value = dtItem.Rows(i).Item("FkMsPosition")
            '            txtPositionEdit.Text = dtItem.Rows(i).Item("PositionCode")
            '            txtPositionNameEdit.Text = dtItem.Rows(i).Item("PositionName")
            '            dtItem.Rows.Remove(dtItem.Rows(i))
            '            Exit For
            '        End If
            '    Next
            'End If
            'gvItem.EditIndex = -1
            'If dtItem.Rows.Count = 0 Then
            '    Dim dr As DataRow
            '    dr = dtItem.NewRow()

            '    dr("PositionCode") = ""
            '    dr("PositionName") = ""
            '    dtItem.Rows.Add(dr)

            '    ViewState("PayrollProcess_New.dtItem") = dtItem

            '    gvItem.DataSource = dtItem
            '    gvItem.DataBind()
            '    gvItem.Rows(0).Cells(3).Visible = False
            '    gvItem.Rows(0).Cells(4).Visible = False
            'Else
            '    ViewState("PayrollProcess_New.dtItem") = dtItem
            '    gvItem.DataSource = dtItem
            '    gvItem.DataBind()
            'End If

            btnBrowsePositionEdit.Attributes.Add("onclick", "javascript:OpenPopupPositionProcesSalary('" & hfPositionEdit.ClientID & "','" & txtPositionEdit.ClientID & "','" & txtPositionNameEdit.ClientID & "')")
            txtPositionEdit.Attributes.Add("readonly", "readonly")
            txtPositionNameEdit.Attributes.Add("readonly", "readonly")


        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    Protected Sub gvItem_RowUpdating(ByVal sender As Object, ByVal e As GridViewUpdateEventArgs)
        Try
            Dim dtItem As New DataTable
            dtItem = ViewState("PayrollProcess_New.dtItem")

            Dim txtPositionEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtPositionEdit")
            Dim txtPositionNameEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtPositionNameEdit")
            Dim hfPositionEdit As HiddenField = gvItem.Rows(gvItem.EditIndex).FindControl("hfPositionEdit")


            strErrorMessage = ""
            If String.IsNullOrEmpty(txtPositionEdit.Text) Then
                strErrorMessage += "No Position Selected.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If



            'Dim Price As String

            'Dim constr As String = ConfigurationManager.ConnectionStrings("QNBConnectionString").ConnectionString
            'Using con As New SqlConnection(constr)
            '    Using cmd As New SqlCommand()
            '        cmd.CommandText = "select top 1 price from Ms_Price a inner join Ms_Item b on a.Fk_Item = b.Pk_Item where b.pk_item = " + hfItemEdit.Value
            '        cmd.Connection = con
            '        con.Open()
            '        Using sdr As SqlDataReader = cmd.ExecuteReader()
            '            sdr.Read()
            '            Price = FormatNumber(sdr("Price").ToString(), 0)
            '        End Using
            '        con.Close()
            '    End Using
            'End Using

            For i As Integer = 0 To dtItem.Rows.Count - 1
                If i <> gvItem.EditIndex Then
                    If hfPositionEdit.Value = dtItem.Rows(i).Item("FkMsPosition").ToString Then
                        Throw New Exception("Position Already Selected.")
                    End If
                End If
            Next


            'Dim cPosition As New clsHRD
            'cPosition.PkPPosition = hfPositionEdit.Value
            'If cPosition.RetrievePPositionPK(strErrorMessage) Then

            '    txtPositionEdit.Text = cPosition.PPositionCode
            '    txtPositionNameEdit.Text = cPosition.PPositionName

            'Else
            '    Throw New Exception(strErrorMessage)
            'End If


            dtItem.Rows(gvItem.EditIndex).Item("FkMsPosition") = hfPositionEdit.Value
            dtItem.Rows(gvItem.EditIndex).Item("PositionCode") = txtPositionEdit.Text
            dtItem.Rows(gvItem.EditIndex).Item("PositionName") = txtPositionNameEdit.Text

            ViewState("PayrollProcess_New.dtItem") = dtItem

            gvItem.EditIndex = -1
            gvItem.DataSource = dtItem
            gvItem.DataBind()


            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If



        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    Protected Sub gvItem_RowCancelingEdit(ByVal sender As Object, ByVal e As GridViewCancelEditEventArgs)
        Try
            gvItem.EditIndex = -1
            Dim dtItem As New DataTable
            dtItem = ViewState("PayrollProcess_New.dtItem")
            gvItem.DataSource = dtItem
            gvItem.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvItem.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then
                Dim strScript As String = ""

                Dim hfPosition As HiddenField = e.Row.FindControl("hfPosition")
                Dim txtPosition As TextBox = e.Row.FindControl("txtPosition")
                Dim txtPositionName As TextBox = e.Row.FindControl("txtPositionName")
                Dim btnBrowsePosition As Button = e.Row.FindControl("btnBrowsePosition")

                btnBrowsePosition.Attributes.Add("onclick", "javascript:OpenPopupPositionProcesSalary('" & hfPosition.ClientID & "','" & txtPosition.ClientID & "','" & txtPositionName.ClientID & "')")
                txtPosition.Attributes.Add("readonly", "readonly")
                txtPositionName.Attributes.Add("readonly", "readonly")

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub ddlProcess_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlProcess.SelectedIndexChanged
        Try
            Dim cPayrollProcess As New clsHRD
            cPayrollProcess.Process = ddlProcess.SelectedValue
            cPayrollProcess.ProcessBatch = ddlBatch.SelectedValue
            If cPayrollProcess.RetrievePayrollProcessSalaryBatch(strErrorMessage) Then
                hfPK.Value = cPayrollProcess.PkPayrollProcess
                txtProcessDate.Text = cPayrollProcess.ProcessDate.ToString("dd-MMM-yyyy")
                txtLastProcessDate.Text = cPayrollProcess.ProcessLastDate.ToString("dd-MMM-yyyy")


            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim cPayrollProcessDetail As New clsHRD

            If hfPK.Value <> 0 Then

                cPayrollProcessDetail.PkPayrollProcess = hfPK.Value

                Dim dsDataDetail As New DataTable
                If cPayrollProcessDetail.RetrievePayrollDetailRetrieveAll(dsDataDetail, strErrorMessage) Then

                    ViewState("PayrollProcess_New.dtItem") = dsDataDetail
                    If dsDataDetail.Rows.Count = 0 Then
                        dsDataDetail.Rows.Add()
                        gvItem.DataSource = dsDataDetail
                        gvItem.DataBind()

                    Else
                        gvItem.DataSource = dsDataDetail
                        gvItem.DataBind()
                        btnNew.Visible = True
                    End If

                End If
            Else
                ViewState("PayrollProcess_New.dtItem") = ""
                Dim dtItem As New DataTable
                dtItem.Columns.Add("FkMsPosition")
                dtItem.Columns.Add("PositionCode")
                dtItem.Columns.Add("PositionName")

                ViewState("PayrollProcess_New.dtItem") = dtItem
                dtItem.Rows.Add()
                gvItem.DataSource = dtItem
                gvItem.DataBind()
                btnNew.Visible = True
            End If

            'Dim LastDate As Date
            'Dim NextDate As Date
            'Dim constr As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
            'Using con As New SqlConnection(constr)
            '    Using cmd As New SqlCommand()
            '        cmd.CommandText = "select ProcessLastDate,ProcessDate from tr_payrollprocess where ProcessSalaryorTHR = '" + ddlProcess.SelectedValue + "' and ProcessBatch = '" + ddlBatch.SelectedValue + "'"
            '        cmd.Connection = con
            '        con.Open()
            '        Using sdr As SqlDataReader = cmd.ExecuteReader()
            '            sdr.Read()
            '            LastDate = sdr("ProcessLastDate").ToString()
            '            NextDate = sdr("ProcessDate").ToString()
            '            txtLastProcessDate.Text = LastDate.ToString("dd-MMM-yyyy")
            '            'txtLastProcessDate.Text = txtLastProcessDate.ToString("dd-MMM-yyyy")
            '            txtProcessDate.Text = NextDate.ToString("dd-MMM-yyyy")
            '            'txtProcessDate.Text = txtProcessDate.ToString("dd-MMM-yyyy")
            '        End Using
            '        con.Close()
            '    End Using
            'End Using
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub ddlBatch_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlBatch.SelectedIndexChanged
        Try
            Dim cPayrollProcess As New clsHRD
            cPayrollProcess.Process = ddlProcess.SelectedValue
            cPayrollProcess.ProcessBatch = ddlBatch.SelectedValue
            If cPayrollProcess.RetrievePayrollProcessSalaryBatch(strErrorMessage) Then
                hfPK.Value = cPayrollProcess.PkPayrollProcess
                txtProcessDate.Text = DateTime.Now.ToString("dd-MMM-yyyy") 'cPayrollProcess.ProcessDate.ToString("dd-MMM-yyyy")
                txtLastProcessDate.Text = DateTime.Now.ToString("dd-MMM-yyyy") 'cPayrollProcess.ProcessLastDate.ToString("dd-MMM-yyyy")
            Else
                Throw New Exception(strErrorMessage)
            End If

            If cPayrollProcess.ApprovalStatus = "Full Approved" Then
                btnNew.Visible = False
                btnNew.BackColor = Drawing.Color.Gray
            End If

            If cPayrollProcess.ApprovalStatus = "Open Submit" Or cPayrollProcess.ApprovalStatus = " " Then
                btnNew.Enabled = True
                btnNew.Visible = True
                btnNew.BackColor = Drawing.Color.DimGray
            End If

            If cPayrollProcess.PkPayrollProcess = 0 Then
                btnNew.Enabled = True
                btnNew.Visible = True
                btnNew.BackColor = Drawing.Color.DimGray
            End If

            Dim cPayrollProcessDetail As New clsHRD

            If hfPK.Value <> 0 Then

                cPayrollProcessDetail.PkPayrollProcess = hfPK.Value

                Dim dsDataDetail As New DataTable
                If cPayrollProcessDetail.RetrievePayrollDetailRetrieveAll(dsDataDetail, strErrorMessage) Then

                    ViewState("PayrollProcess_New.dtItem") = dsDataDetail
                    If dsDataDetail.Rows.Count = 0 Then
                        dsDataDetail.Rows.Add()
                        gvItem.DataSource = dsDataDetail
                        gvItem.DataBind()

                    Else
                        gvItem.DataSource = dsDataDetail
                        gvItem.DataBind()
                        btnNew.Visible = True
                    End If
                End If
            Else
                ViewState("PayrollProcess_New.dtItem") = ""
                Dim dtItem As New DataTable
                dtItem.Columns.Add("FkMsPosition")
                dtItem.Columns.Add("PositionCode")
                dtItem.Columns.Add("PositionName")
                dtItem.Columns.Add("ApprovalStatus")
                ViewState("PayrollProcess_New.dtItem") = dtItem
                dtItem.Rows.Add()
                gvItem.DataSource = dtItem
                gvItem.DataBind()
                btnNew.Visible = True
            End If


            'Dim LastDate As Date
            'Dim NextDate As Date
            'Dim constr As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
            'Using con As New SqlConnection(constr)
            '    Using cmd As New SqlCommand()
            '        cmd.CommandText = "select ProcessLastDate,ProcessDate from tr_payrollprocess where ProcessSalaryorTHR = '" + ddlProcess.SelectedValue + "' and ProcessBatch = '" + ddlBatch.SelectedValue + "'"
            '        cmd.Connection = con
            '        con.Open()
            '        Using sdr As SqlDataReader = cmd.ExecuteReader()
            '            sdr.Read()
            '            LastDate = sdr("ProcessLastDate").ToString()
            '            NextDate = sdr("ProcessDate").ToString()
            '            txtLastProcessDate.Text = LastDate.ToString("dd-MMM-yyyy")
            '            'txtLastProcessDate.Text = txtLastProcessDate.ToString("dd-MMM-yyyy")
            '            txtProcessDate.Text = NextDate.ToString("dd-MMM-yyyy")
            '            'txtProcessDate.Text = txtProcessDate.ToString("dd-MMM-yyyy")
            '        End Using
            '        con.Close()
            '    End Using
            'End Using
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class