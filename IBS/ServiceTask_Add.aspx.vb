Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Partial Public Class ServiceTask_Add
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

                            BtnBrowseLokasi.Attributes.Add("onclick", "javascript:return OpenPopupArea('" & hfLokasi.ClientID & "','" & txtlokasi.ClientID & "')")
                            txtlokasi.Attributes.Add("readonly", "readonly")

                            BtnBrowseUnit.Attributes.Add("onclick", "javascript:return OpenPopupUOM('" & hfUnit.ClientID & "','" & txtunit.ClientID & "')")
                            txtunit.Attributes.Add("readonly", "readonly")

                            btnBrowseTipe.Attributes.Add("onclick", "javascript:return OpenPopupMachineTask('" & hfType.ClientID & "','" & txttipeMesin.ClientID & "','" & txtCodeMesin.ClientID & "','" & txtNameMesin.ClientID & "')")
                            txttipeMesin.Attributes.Add("readonly", "readonly")
                            txtCodeMesin.Attributes.Add("readonly", "readonly")
                            txtNameMesin.Attributes.Add("readonly", "readonly")

                            BtnBrowseUnit.Attributes.Add("onclick", "javascript:return OpenPopupUOM('" & hfUnit.ClientID & "','" & txtunit.ClientID & "')")
                            txtunit.Attributes.Add("readonly", "readonly")

                            BtnBrowseItemTask.Attributes.Add("onclick", "javascript:return OpenPopupPurchasePart('" & hfItemTask.ClientID & "','" & Txtitemcode.ClientID & "','" & txtitemname.ClientID & "')")
                            Txtitemcode.Attributes.Add("readonly", "readonly")
                            txtitemname.Attributes.Add("readonly", "readonly")

                            BtnBrowsePlantService.Attributes.Add("onclick", "javascript:return OpenPopupPlant('" & hfPlantService.ClientID & "','" & txtplantService.ClientID & "')")
                            txtplantService.Attributes.Add("readonly", "readonly")

                            Dim dtSource1 As DataTable = New DataTable()

                            dtSource1.Columns.Add("Fk_Item")
                            dtSource1.Columns.Add("ItemName")
                            dtSource1.Columns.Add("Quantity")
                            dtSource1.Columns.Add("Fk_UOM")
                            dtSource1.Columns.Add("TimeService")
                            dtSource1.Columns.Add("LastServiceDate")
                            dtSource1.Columns.Add("AgePart")
                            dtSource1.Columns.Add("Fk_Location")
                            dtSource1.Columns.Add("StatusPart")
                            dtSource1.Columns.Add("Description")

                            Dim dr1 As DataRow
                            dr1 = dtSource1.NewRow()
                            dr1("Fk_Item") = ""
                            dr1("ItemName") = ""
                            dr1("Quantity") = ""
                            dr1("Fk_UOM") = ""
                            dr1("TimeService") = ""
                            dr1("LastServiceDate") = ""
                            dr1("AgePart") = ""
                            dr1("Fk_Location") = ""
                            dr1("StatusPart") = ""
                            dr1("Description") = ""

                            dtSource1.Rows.Add(dr1)

                            ViewState("dtTask") = dtSource1

                            gvServiceTask.DataSource = dtSource1
                            gvServiceTask.DataBind()
                            'gvServiceTask.Rows(0).Cells(6).Visible = False
                            'gvServiceTask.Rows(0).Cells(7).Visible = False
                            If String.IsNullOrEmpty(dtSource1.Rows(0).Item(0).ToString) Then
                                dtSource1.Rows.RemoveAt(0)
                            End If

                            Dim cAuditTrail As New clsMaintenance
                            cAuditTrail.PICByServiceTask = Session("UserPK")
                            cAuditTrail.PICDateServiceTask = Date.Now
                            cAuditTrail.PageServiceTask = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionServiceTask = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailServiceTask(strErrorMessage) Then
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
        Response.Redirect("ServiceTask_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            Dim cCounter As New ClsCounter
            'Dim COATransaction As New ClsCoaTransaction
            'Dim Preposting As New ClsPreposting
            'strErrorMessage = ""
            'If String.IsNullOrEmpty(txtdatetask.Text) Then
            '    strErrorMessage += "Service Date Must Be Selected.<br />"
            'End If
            'If String.IsNullOrEmpty(txttipeMesin.Text) Then
            '    strErrorMessage += "Machine Type Must Be Selected.<br />"
            'End If
            'If String.IsNullOrEmpty(txtplantService.Text) Then
            '    strErrorMessage += "Plant Must Be Selected.<br />"
            'End If
            'If String.IsNullOrEmpty(Txtitemcode.Text) Then
            '    strErrorMessage += "Item Code Must Be Selected.<br />"
            'End If
            'If String.IsNullOrEmpty(txtquantity.Text) Then
            '    strErrorMessage += "Quantity Must Be Filled In.<br />"
            'End If
            'If String.IsNullOrEmpty(txttimeservice.Text) Then
            '    strErrorMessage += "Time Service Must Be Filled In.<br />"
            'End If
            'If String.IsNullOrEmpty(txtage.Text) Then
            '    strErrorMessage += "Part Age Must Be Filled In.<br />"
            'End If
            'If String.IsNullOrEmpty(txtstatpart.Text) Then
            '    strErrorMessage += "Part Status Must Be Filled In.<br />"
            'End If
            'If String.IsNullOrEmpty(txtunit.Text) Then
            '    strErrorMessage += "UOM Must Be Selected.<br />"
            'End If
            'If String.IsNullOrEmpty(txtservis.Text) Then
            '    strErrorMessage += "Last Service Date Must Be Filled In.<br />"
            'End If
            'If String.IsNullOrEmpty(txtlokasi.Text) Then
            '    strErrorMessage += "Location Must Be Selected.<br />"
            'End If
            'If String.IsNullOrEmpty(txtdescpart.Text) Then
            '    strErrorMessage += "Part Description Must Be Filled In.<br />"
            'End If

            Dim cTask As New clsMaintenance
            Dim dtDetail As New DataTable
            dtDetail = ViewState("dtTask")

            For i As Integer = 0 To dtDetail.Rows.Count - 1
                Dim Transaction As String = String.Empty
                '    Dim Payment As String = String.Empty


                If Not DBNull.Value.Equals(dtDetail.Rows(i).Item("ItemName").ToString) Then
                    Transaction = dtDetail.Rows(i).Item("ItemName").ToString
                End If
                '    'If Not DBNull.Value.Equals(dtDetail.Rows(i).Item("PaymentType_StaffClaim").ToString) Then
                '    '    Transaction = dtDetail.Rows(i).Item("PaymentType_StaffClaim").ToString
                '    'End If
                If String.IsNullOrEmpty(Transaction) Then
                    strErrorMessage += "List Of Transaction Must Be Filled In. <br/>"
                End If

            Next
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If


            Dim strCode As String
            If Session("Plant") = "Bitung" Then
                cCounter.ModuleCounter = "Service Task"
                cCounter.FkPlant = "1"
            End If
            If Session("Plant") = "Karawang" Then
                cCounter.ModuleCounter = "Service Task"
                cCounter.FkPlant = "2"
            End If

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim cServiceTask As New clsMaintenance
            cServiceTask.CodeServiceTask = strCode
            cServiceTask.DateServiceTask = txtdatetask.Text
            cServiceTask.FkMachineServiceTask = hfType.Value
            cServiceTask.FkPlanServiceTask = hfPlantService.Value
            cServiceTask.CodeMachineServiceTask = txtCodeMesin.Text
            cServiceTask.NameMachineServiceTask = txtNameMesin.Text
            cServiceTask.ServiceTaskType = rbtype.SelectedValue
            cServiceTask.FkUomServiceTask = hfUnit.Value
            cServiceTask.FkAreaServiceTask = hfLokasi.Value
            cServiceTask.ItemTask = hfItemTask.Value
            If rbtype.SelectedValue = "Hour" Then
                cServiceTask.dtTask = ViewState("dtTask")
            End If

            If rbtype.SelectedValue = "Shot" Then
                cServiceTask.dtTask = ViewState("dtTask")
            End If

            If rbtype.SelectedValue = "KM" Then
                cServiceTask.dtTask = ViewState("dtTask")
            End If
            cServiceTask.PICByServiceTask = Session("UserPK")
            cServiceTask.PICDateServiceTask = Date.Now
            'If cVehicle.CheckServiceTask(strErrorMessage) Then
            'If cServiceTask.ResultServiceTask = 0 Then
            If cServiceTask.CreateServiceTask(strErrorMessage) Then

                Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim con2 As New SqlConnection(constr2)
                Dim cmd2 As New SqlCommand
                con2.Open()
                cmd2.CommandType = CommandType.Text
                If Session("Plant") = "Bitung" Then
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Service Task' and Fk_Plant = 1 "
                ElseIf Session("Plant") = "Karawang" Then
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Service Task' and Fk_Plant = 2 "
                End If
                cmd2.Connection = con2
                cmd2.ExecuteNonQuery()

                con2.Close()

                '    '--Jurnal'

                '    Dim dtHeader As New DataTable
                '    dtHeader = ViewState("dtTask")


                '    Preposting.szPrePostCodeForm = "Service Task"
                '    Preposting.szPrePostTransactionNo = cServiceTask.CodeServiceTask
                '    Preposting.szPrePostCustomerCode = ""
                '    Preposting.szClientType = ""
                '    Preposting.dtPrePostTransactionDate = cServiceTask.DateServiceTask

                '    COATransaction.PkCOATransaction = 1
                'If COATransaction.GetCOATransactionParameter(strErrorMessage) Then
                '    Preposting.szPrePostCOACode = COATransaction.szCOACode
                '    Preposting.szPrePostDescription = COATransaction.szDescription + " " + cServiceTask.CodeServiceTask
                '    Preposting.szPrePostInputby = Session("UserPK")
                '    Preposting.FKCOATransaction = COATransaction.PkCOATransaction
                '    'If COATransaction.szType = "D" Then
                '    For i As Integer = 0 To dtHeader.Rows.Count - 1
                '            Preposting.decPrePostDebet = dtHeader.Rows(i).Item("Qty").ToString
                '            Preposting.decPrePostCredit = 0
                '        Next
                '    'Else
                '    'For i As Integer = 0 To dtHeader.Rows.Count - 1

                '    '        Preposting.decPrePostDebet = 0
                '    '        Preposting.decPrePostCredit = dtHeader.Rows(i).Item("Qty").ToString
                '    '    Next

                '    If Preposting.SavePrePosting(strErrorMessage) Then

                '        End If
                '    'End If
                'End If

                'COATransaction.PkCOATransaction = 2
                'If COATransaction.GetCOATransactionParameter(strErrorMessage) Then
                '    Preposting.szPrePostCOACode = COATransaction.szCOACode
                '    Preposting.szPrePostDescription = COATransaction.szDescription + " " + cServiceTask.CodeServiceTask
                '    Preposting.szPrePostInputby = Session("UserPK")
                '    Preposting.FKCOATransaction = COATransaction.PkCOATransaction
                '    'If COATransaction.szType = "C" Then
                '    'For i As Integer = 0 To dtHeader.Rows.Count - 1
                '    '        Preposting.decPrePostDebet = dtHeader.Rows(i).Item("Qty").ToString
                '    '        Preposting.decPrePostCredit = 0
                '    '    Next
                '    'Else
                '    For i As Integer = 0 To dtHeader.Rows.Count - 1

                '            Preposting.decPrePostDebet = 0
                '            Preposting.decPrePostCredit = dtHeader.Rows(i).Item("Qty").ToString
                '        Next
                '        If Preposting.SavePrePosting(strErrorMessage) Then
                '        End If
                '    ' End If
                'End If

                Dim cAuditTrail As New clsMaintenance
                cAuditTrail.TypeServiceTask = "Create New"
                cAuditTrail.PICByServiceTask = Session("UserPK")
                cAuditTrail.PICDateServiceTask = Date.Now
                cAuditTrail.PageServiceTask = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionServiceTask = "Create New Page" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtno.Text
                If Not cAuditTrail.CreateActionTrailServiceTask(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("ServiceTask_View.aspx")
                'Else
                'Throw New Exception(strErrorMessage)

                'Else
                '    Throw New Exception("Code Service Task Already Exist. Please Insert Different Code Service Task.")
                'End If

            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvServiceTask_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvServiceTask.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvServiceTask_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvServiceTask.RowDeleting
        Try
            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtTask")
            Dim RefNo As String = dtHeader.Rows(e.RowIndex).Item("Fk_Item")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("dtTask") = dtHeader

                gvServiceTask.DataSource = dtHeader
                gvServiceTask.DataBind()
            Else
                ViewState("dtTask") = dtHeader
                gvServiceTask.DataSource = dtHeader
                gvServiceTask.DataBind()
                gvServiceTask.Rows(0).Cells(6).Visible = False
                gvServiceTask.Rows(0).Cells(7).Visible = False
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvServiceTask_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs)
        Try
            gvServiceTask.EditIndex = e.NewEditIndex
            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtTask")
            gvServiceTask.DataSource = dtHeader
            gvServiceTask.DataBind()
            Dim RefNo1 As Label = gvServiceTask.Rows(gvServiceTask.EditIndex).FindControl("lblItemCode")
            Dim RefNo2 As Label = gvServiceTask.Rows(gvServiceTask.EditIndex).FindControl("lblItemName")
            Dim RefNo3 As Label = gvServiceTask.Rows(gvServiceTask.EditIndex).FindControl("lblquantity")
            Dim RefNo4 As Label = gvServiceTask.Rows(gvServiceTask.EditIndex).FindControl("lblUOM")
            Dim RefNo5 As Label = gvServiceTask.Rows(gvServiceTask.EditIndex).FindControl("lblTimeService")
            Dim RefNo6 As Label = gvServiceTask.Rows(gvServiceTask.EditIndex).FindControl("lblLastServiceDate")
            Dim RefNo7 As Label = gvServiceTask.Rows(gvServiceTask.EditIndex).FindControl("lblAgePart")
            Dim RefNo8 As Label = gvServiceTask.Rows(gvServiceTask.EditIndex).FindControl("lblLokasi")
            Dim RefNo9 As Label = gvServiceTask.Rows(gvServiceTask.EditIndex).FindControl("lblStatPart")
            Dim RefNo10 As Label = gvServiceTask.Rows(gvServiceTask.EditIndex).FindControl("lblDescPart")
            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("Fk_Item") = RefNo1.Text) And (dtHeader.Rows(i).Item("ItemName") = RefNo2.Text) And (dtHeader.Rows(i).Item("Quantity") = RefNo3.Text) And (dtHeader.Rows(i).Item("Fk_UOM") = RefNo4.Text) And (dtHeader.Rows(i).Item("TimeService") = RefNo5.Text) And (dtHeader.Rows(i).Item("LastServiceDate") = RefNo6.Text) And (dtHeader.Rows(i).Item("AgePart") = RefNo7.Text) And (dtHeader.Rows(i).Item("Fk_Location") = RefNo8.Text) And (dtHeader.Rows(i).Item("StatusPart") = RefNo9.Text) And (dtHeader.Rows(i).Item("Description") = RefNo10.Text) Then
                        Txtitemcode.Text = dtHeader.Rows(i).Item("Fk_Item")
                        txtitemname.Text = dtHeader.Rows(i).Item("ItemName")
                        txtquantity.Text = dtHeader.Rows(i).Item("Quantity")
                        txtunit.Text = dtHeader.Rows(i).Item("Fk_UOM")
                        txttimeservice.Text = dtHeader.Rows(i).Item("TimeService")
                        txtservis.Text = dtHeader.Rows(i).Item("LastServiceDate")
                        txtage.Text = dtHeader.Rows(i).Item("AgePart")
                        txtlokasi.Text = dtHeader.Rows(i).Item("Fk_Location")
                        txtstatpart.Text = dtHeader.Rows(i).Item("StatusPart")
                        txtdescpart.Text = dtHeader.Rows(i).Item("Description")
                        dtHeader.Rows.Remove(dtHeader.Rows(i))
                        Exit For
                    End If
                Next
            End If
            gvServiceTask.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtHeader.NewRow()

                dr("Fk_Item") = ""
                dr("ItemName") = ""
                dr("Quantity") = ""
                dr("Fk_UOM") = ""
                dr("TimeService") = ""
                dr("LastServiceDate") = ""
                dr("AgePart") = ""
                dr("Fk_Location") = ""
                dr("StatusPart") = ""
                dr("PartDescription") = ""
                dtHeader.Rows.Add(dr)

                ViewState("dtTask") = dtHeader

                gvServiceTask.DataSource = dtHeader
                gvServiceTask.DataBind()
                'gvServiceTask.Rows(0).Cells(6).Visible = False
                'gvServiceTask.Rows(0).Cells(7).Visible = False
            Else
                ViewState("dtTask") = dtHeader
                gvServiceTask.DataSource = dtHeader
                gvServiceTask.DataBind()
            End If

        Catch ex As Exception
            gvServiceTask.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub

    Protected Sub btnAddTask_Click(sender As Object, e As EventArgs) Handles btnAddTask.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(Txtitemcode.Text) Then
                strErrorMessage += "Item Code Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtitemname.Text) Then
                strErrorMessage += "Item Name Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtquantity.Text) Then
                strErrorMessage += "Quantity Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txttimeservice.Text) Then
                strErrorMessage += "Plant Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtage.Text) Then
                strErrorMessage += "Part Age Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtstatpart.Text) Then
                strErrorMessage += "Part Status Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtunit.Text) Then
                strErrorMessage += "Uom Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtservis.Text) Then
                strErrorMessage += "Last Service Date Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtage.Text) Then
                strErrorMessage += "Age Part Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtlokasi.Text) Then
                strErrorMessage += "Location Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtdescpart.Text) Then
                strErrorMessage += "Part Description Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtHeader1 As New DataTable
            dtHeader1 = ViewState("dtTask")

            For i As Integer = 0 To dtHeader1.Rows.Count - 1
                If dtHeader1.Rows(i).Item("Fk_Item").ToString = Txtitemcode.Text Then
                    If dtHeader1.Rows(i).Item("ItemName").ToString = txtitemname.Text Then
                        If dtHeader1.Rows(i).Item("Quantity").ToString = txtquantity.Text Then
                            If dtHeader1.Rows(i).Item("Fk_UOM").ToString = txtunit.Text Then
                                If dtHeader1.Rows(i).Item("TimeService").ToString = txttimeservice.Text Then
                                    If dtHeader1.Rows(i).Item("LastServiceDate").ToString = txtservis.Text Then
                                        If dtHeader1.Rows(i).Item("AgePart").ToString = txtage.Text Then
                                            If dtHeader1.Rows(i).Item("Fk_Location").ToString = txtlokasi.Text Then
                                                If dtHeader1.Rows(i).Item("StatusPart").ToString = txtstatpart.Text Then
                                                    If dtHeader1.Rows(i).Item("PartDescription").ToString = txtdescpart.Text Then
                                                    End If
                                                End If
                                            End If
                                        End If
                                    End If
                                End If
                            End If
                        End If
                    End If
                End If
                Throw New Exception(strErrorMessage)
            Next

            Dim dr1 As DataRow
            dr1 = dtHeader1.NewRow()
            dr1("Fk_Item") = Txtitemcode.Text
            dr1("ItemName") = txtitemname.Text
            dr1("Quantity") = txtquantity.Text
            dr1("Fk_UOM") = txtunit.Text
            dr1("TimeService") = txttimeservice.Text
            dr1("LastServiceDate") = txtservis.Text
            dr1("AgePart") = txtage.Text
            dr1("Fk_Location") = txtlokasi.Text
            dr1("StatusPart") = txtstatpart.Text
            dr1("Description") = txtdescpart.Text
            dtHeader1.Rows.Add(dr1)

            Txtitemcode.Text = ""
            txtitemname.Text = ""
            txtquantity.Text = ""
            txtunit.Text = ""
            txttimeservice.Text = ""
            txtservis.Text = ""
            txtage.Text = ""
            txtlokasi.Text = ""
            txtstatpart.Text = ""
            txtdescpart.Text = ""

            If String.IsNullOrEmpty(dtHeader1.Rows(0).Item(0).ToString) Then
                dtHeader1.Rows.RemoveAt(0)
            End If
            ViewState("dtTask") = dtHeader1
            gvServiceTask.DataSource = dtHeader1
            gvServiceTask.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtplantService_TextChanged(sender As Object, e As EventArgs) Handles txtplantService.TextChanged
        Dim cPlant As New clsBranch
        cPlant.PkBranch = hfPlantService.Value
        If cPlant.RetrieveBranchPK(strErrorMessage) Then
            txtplantService.Text = cPlant.BranchCode & "-" & cPlant.BranchName
        End If
    End Sub

    Protected Sub Txtitemcode_TextChanged(sender As Object, e As EventArgs) Handles Txtitemcode.TextChanged
        'Dim cName As New ClsNPD
        'cName.Pk_MsItemParent = hfItemTask.Value
        'If cName.RetrieveItembypk(strErrorMessage) Then
        '    txtitemname.Text = cName.ItemParentName
        'Else
        '    Throw New Exception(strErrorMessage)
        'End If
    End Sub
End Class