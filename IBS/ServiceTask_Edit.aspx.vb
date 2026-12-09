Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Partial Public Class ServiceTask_Edit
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

                            BtnBrowseItemTask.Attributes.Add("onclick", "javascript:return OpenPopupPurchasePart('" & hfItemTask.ClientID & "','" & Txtitemcode.ClientID & "','" & txtnameitem.ClientID & "')")
                            Txtitemcode.Attributes.Add("readonly", "readonly")
                            txtnameitem.Attributes.Add("readonly", "readonly")

                            If String.IsNullOrEmpty(Session("ServiceTaskEdit.Pk").ToString) Then
                                Response.Redirect("ServiceTask_View.aspx")
                            End If

                            Dim PkId As String = Session("ServiceTaskEdit.Pk")

                            Dim cServiceTask As New clsMaintenance
                            cServiceTask.PkServiceTask = PkId
                            If cServiceTask.RetrieveServicesTask(dsData, strErrorMessage) Then
                                txtno.Text = cServiceTask.CodeServiceTask
                                txtdatetask.Text = cServiceTask.DateServiceTask.ToString("dd-MMM-yyyy")
                                hfType.Value = cServiceTask.FkMachineServiceTask
                                txttipeMesin.Text = cServiceTask.MachineServiceTaskType
                                txtCodeMesin.Text = cServiceTask.CodeMachineServiceTask
                                txtNameMesin.Text = cServiceTask.NameMachineServiceTask
                                rbtype.SelectedValue = cServiceTask.ServiceTaskType
                                hfplanttask.Value = cServiceTask.FkPlanServiceTask
                                txtplanttask.Text = cServiceTask.PlantName
                                'hfUnit.Value = cServiceTask.FkUomServiceTask

                                Dim dsDataDetail As New DataTable
                                If cServiceTask.RetrieveDetilServiceTask(dsDataDetail, strErrorMessage) Then

                                    ViewState("ServiceTask_Edit.dtTask") = dsDataDetail
                                    If dsDataDetail.Rows.Count = 0 Then
                                        dsDataDetail.Rows.Add()
                                        gvServiceTask.DataSource = dsDataDetail
                                        gvServiceTask.DataBind()
                                        gvServiceTask.Rows(0).Cells(10).Visible = False
                                        gvServiceTask.Rows(0).Cells(11).Visible = False
                                    Else
                                        gvServiceTask.DataSource = dsDataDetail
                                        gvServiceTask.DataBind()
                                    End If
                                End If
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            TypeService()
                            'Dim cBranch As New clsBranch
                            'cBranch.PkBranch = Session("UserPK")

                            'If cBranch.RetrieveBranchViewXLS(dsData, strErrorMessage) Then
                            '    hfPlantTask.Value = cBranch.PkBranch
                            'End If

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

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtno.Text) Then
                strErrorMessage += "Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtNameMesin.Text) Then
                strErrorMessage += "Name Machine Must Be Filled In.<br />"
            End If

            Dim cTask As New clsMaintenance
            Dim dtDetail As New DataTable
            dtDetail = ViewState("ServiceTask_Edit.dtTask")

            For i As Integer = 0 To dtDetail.Rows.Count - 1
                Dim Transaction As String = String.Empty
                '    Dim Payment As String = String.Empty


                If Not DBNull.Value.Equals(dtDetail.Rows(i).Item("NameItem").ToString) Then
                    Transaction = dtDetail.Rows(i).Item("NameItem").ToString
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

            Dim cServiceTask As New clsMaintenance
            'Dim dsdata As DataSet
            'Dim cPlant As New clsBranch
            'Dim strPlantCodeTask As String
            'cPlant.PkBranch = hfPlantTask.Value
            'If cPlant.RetrieveBranchViewXLS(dsdata, strErrorMessage) Then
            '    strPlantCodeTask = cPlant.BranchCode
            'Else
            '    Throw New Exception(strErrorMessage)
            'End If


            'Dim strCode As String
            'cServiceTask.FkPlanServiceTask = hfPlantTask.Value
            'If cServiceTask.ServiceTask_GetLastRunningNumber(strErrorMessage) Then
            '    strCode = cServiceTask.ResultServiceTask1
            'Else
            '    Throw New Exception(strErrorMessage)
            'End If

            'If strCode = "1" Then
            '    strCode = "0000" & strCode
            'End If

            'cServiceTask.CodeServiceTask = "ST" & strPlantCodeTask & "YY" & Month(Date.Now).ToString("00") & Year(Date.Now).ToString("0000") & strCode
            cServiceTask.PkServiceTask = Session("ServiceTaskEdit.Pk")
            cServiceTask.StatusMachine = DropDownList1.SelectedValue
            cServiceTask.CodeServiceTask = txtno.Text
            cServiceTask.DateServiceTask = txtdatetask.Text
            cServiceTask.FkMachineServiceTask = hfType.Value
            cServiceTask.FkPlanServiceTask = hfplanttask.Value
            cServiceTask.CodeMachineServiceTask = txtCodeMesin.Text
            cServiceTask.NameMachineServiceTask = txtNameMesin.Text
            cServiceTask.ServiceTaskType = rbtype.SelectedValue
            If rbtype.SelectedValue = "Hour" Then
                cServiceTask.dtTaskReplace = ViewState("ServiceTask_Edit.dtTask")
            End If

            If rbtype.SelectedValue = "Shot" Then
                cServiceTask.dtTaskReplace = ViewState("ServiceTask_Edit.dtTask")
            End If

            If rbtype.SelectedValue = "KM" Then
                cServiceTask.dtTaskReplace = ViewState("ServiceTask_Edit.dtTask")
            End If
            'cServiceTask.FkUomServiceTask = hfUnit.Value
            'cServiceTask.FkAreaServiceTask = hfLokasi.Value
            'cServiceTask.ItemTask = hfItemTask.Value
            cServiceTask.PICByServiceTask = Session("UserPK")
            cServiceTask.PICDateServiceTask = Date.Now
            'If cVehicle.CheckServiceTask(strErrorMessage) Then
            'If cServiceTask.ResultServiceTask = 0 Then
            If cServiceTask.EditServiceTask(strErrorMessage) Then
                Dim cAuditTrail As New clsMaintenance
                cAuditTrail.TypeServiceTask = "Replace"
                cAuditTrail.PICByServiceTask = Session("UserPK")
                cAuditTrail.PICDateServiceTask = Date.Now
                cAuditTrail.PageServiceTask = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionServiceTask = "Replace Page" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtno.Text
                If Not cAuditTrail.CreateActionTrailServiceTask(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("ServiceTask_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            'Else
            '    Throw New Exception("Code Service Task Already Exist. Please Insert Different Code Service Task.")
            'End If
            'Else
            '    Throw New Exception(strErrorMessage)
            'End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    'Protected Sub gvServiceTask_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs)
    '    Try
    '        gvServiceTask.EditIndex = -1
    '        Dim dtAccount As New DataTable
    '        dtAccount = ViewState("ServiceTask_Edit.dtTask")
    '        gvServiceTask.DataSource = dtAccount
    '        gvServiceTask.DataBind()

    '    Catch ex As Exception
    '        Me.cvErrorMessage.IsValid = False
    '        Me.cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub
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
            dtHeader = ViewState("ServiceTask_Edit.dtTask")
            Dim RefNo As String = dtHeader.Rows(e.RowIndex).Item("Fk_Item")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("ServiceTask_Edit.dtTask") = dtHeader

                gvServiceTask.Rows(0).Cells(10).Visible = False
                gvServiceTask.Rows(0).Cells(11).Visible = False
                gvServiceTask.DataSource = dtHeader
                gvServiceTask.DataBind()
            Else
                ViewState("ServiceTask_Edit.dtTask") = dtHeader
                gvServiceTask.DataSource = dtHeader
                gvServiceTask.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    'Protected Sub gvServiceTask_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs)
    '    Try
    '        If e.CommandName.Equals("AddNew") Then
    '            Dim txtItemCode As TextBox = gvServiceTask.FooterRow.FindControl("txtItemCode")
    '            'Dim txtDesc As TextBox = gvDay.FooterRow.FindControl("txtDesc")
    '            'Dim txtTime As TextBox = gvDay.FooterRow.FindControl("txtTime")
    '            'Dim txtKM As TextBox = gvDay.FooterRow.FindControl("txtKM")
    '            'Dim txtDate As TextBox = gvDay.FooterRow.FindControl("txtDate")

    '            If String.IsNullOrEmpty(txtItemCode.Text) Then
    '                Throw New Exception("Invalid Data. Please Fill In All Columns.")
    '            End If

    '            Dim dtAccount As New DataTable
    '            dtAccount = ViewState("ServiceTask_Edit.dtTask")

    '            If Not String.IsNullOrEmpty(dtAccount.Rows(0).Item(0).ToString) Then
    '                dtAccount.Rows.Add()
    '            Else
    '                gvServiceTask.Rows(0).Cells(10).Visible = True
    '                gvServiceTask.Rows(0).Cells(11).Visible = True
    '            End If
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Fk_Item") = hfItemTask.Value
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("ItemParentCode") = txtItemCode.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("NameItem") = txtnameitem.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Qty") = txtqty.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Fk_UOM") = hfUnit.Value
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("UoMName") = txtunit.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("TimeService") = txttimeservice.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("ServiceLast") = txtservis.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("AgePart") = txtage.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Fk_Location") = hfLokasi.Value
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("AreaName") = txtlokasi.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("StatusPart") = txtstatpart.Text
    '            dtAccount.Rows(dtAccount.Rows.Count - 1).Item("Description") = txtdescpart.Text
    '            ViewState("ServiceTask_Edit.dtTask") = dtAccount

    '            gvServiceTask.DataSource = dtAccount
    '            gvServiceTask.DataBind()
    '        End If
    '    Catch ex As Exception
    '        Me.cvErrorMessage.IsValid = False
    '        Me.cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub
    Protected Sub gvServiceTask_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs)
        Try
            gvServiceTask.EditIndex = e.NewEditIndex
            Dim dtHeader As New DataTable
            dtHeader = ViewState("ServiceTask_Edit.dtTask")
            gvServiceTask.DataSource = dtHeader
            gvServiceTask.DataBind()
            Dim RefNo1 As HiddenField = gvServiceTask.Rows(gvServiceTask.EditIndex).FindControl("hfitemTask")
            'Dim RefNo2 As HiddenField = gvServiceTask.Rows(gvServiceTask.EditIndex).FindControl("hfunit")
            'Dim RefNo3 As HiddenField = gvServiceTask.Rows(gvServiceTask.EditIndex).FindControl("hfArea")
            'Dim RefNo4 As Label = gvServiceTask.Rows(gvServiceTask.EditIndex).FindControl("lblUomCode")
            'Dim RefNo5 As Label = gvServiceTask.Rows(gvServiceTask.EditIndex).FindControl("lblTimeService")
            'Dim RefNo6 As Label = gvServiceTask.Rows(gvServiceTask.EditIndex).FindControl("lblServiceLast")
            'Dim RefNo7 As Label = gvServiceTask.Rows(gvServiceTask.EditIndex).FindControl("lblAgePart")
            'Dim RefNo8 As Label = gvServiceTask.Rows(gvServiceTask.EditIndex).FindControl("lblLokasiCode")
            'Dim RefNo9 As Label = gvServiceTask.Rows(gvServiceTask.EditIndex).FindControl("lblStatPart")
            'Dim RefNo10 As Label = gvServiceTask.Rows(gvServiceTask.EditIndex).FindControl("lblDescPart")
            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("Fk_Item") = RefNo1.Value) Then 'And dtHeader.Rows(i).Item("Fk_UOM") = RefNo2.Value) And dtHeader.Rows(i).Item("Fk_Location") = RefNo3.Value Then
                        hfItemTask.Value = dtHeader.Rows(i).Item("Fk_Item")
                        Txtitemcode.Text = dtHeader.Rows(i).Item("PurchasePartCode")
                        txtnameitem.Text = dtHeader.Rows(i).Item("NameItem")
                        txtqty.Text = dtHeader.Rows(i).Item("Qty")
                        hfUnit.Value = dtHeader.Rows(i).Item("Fk_UOM")
                        txtunit.Text = dtHeader.Rows(i).Item("UomName")
                        txttimeservice.Text = dtHeader.Rows(i).Item("TimeService")
                        txtservis.Text = dtHeader.Rows(i).Item("ServiceLast")
                        txtage.Text = dtHeader.Rows(i).Item("AgePart")
                        hfLokasi.Value = dtHeader.Rows(i).Item("Fk_Location")
                        txtlokasi.Text = dtHeader.Rows(i).Item("AreaName")
                        DropDownList2.SelectedValue = dtHeader.Rows(i).Item("StatusPart")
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
                dr("PurchasePartCode") = ""
                dr("NameItem") = ""
                dr("Qty") = ""
                dr("Fk_UOM") = ""
                dr("UomName") = ""
                dr("TimeService") = ""
                dr("ServiceLast") = ""
                dr("AgePart") = ""
                dr("Fk_Location") = ""
                dr("AreaName") = ""
                dr("StatusPart") = ""
                dr("Description") = ""
                dtHeader.Rows.Add(dr)

                ViewState("ServiceTask_Edit.dtTask") = dtHeader

                gvServiceTask.DataSource = dtHeader
                gvServiceTask.DataBind()
                gvServiceTask.Rows(0).Cells(14).Visible = False
                gvServiceTask.Rows(0).Cells(15).Visible = False
            Else
                ViewState("ServiceTask_Edit.dtTask") = dtHeader
                gvServiceTask.DataSource = dtHeader
                gvServiceTask.DataBind()
                gvServiceTask.Rows(0).Cells(14).Visible = False
                gvServiceTask.Rows(0).Cells(15).Visible = False
            End If

        Catch ex As Exception
            gvServiceTask.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub

    Protected Sub btnAddTask_Click(sender As Object, ByVal e As System.EventArgs) Handles btnAddTask.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(Txtitemcode.Text) Then
                strErrorMessage += "Item Code Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtnameitem.Text) Then
                strErrorMessage += "Item Name Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtqty.Text) Then
                strErrorMessage += "Quantity Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtunit.Text) Then
                strErrorMessage += "Unit Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txttimeservice.Text) Then
                strErrorMessage += "Time Service Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtservis.Text) Then
                strErrorMessage += "Service Last Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtage.Text) Then
                strErrorMessage += "Age Part Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtlokasi.Text) Then
                strErrorMessage += "Location Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtdescpart.Text) Then
                strErrorMessage += "Description Part Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtHeader1 As New DataTable
            dtHeader1 = ViewState("ServiceTask_Edit.dtTask")

            For i As Integer = 0 To dtHeader1.Rows.Count - 1
                If hfItemTask.Value = dtHeader1.Rows(i).Item("Fk_Item").ToString Then
                    Throw New Exception("Item Part Already Selected.")
                End If
            Next

            For i As Integer = 0 To dtHeader1.Rows.Count - 1
                If dtHeader1.Rows(i).Item("Fk_Item").ToString = hfItemTask.Value Then
                    If dtHeader1.Rows(i).Item("PurchasePartCode").ToString = Txtitemcode.Text Then
                        If dtHeader1.Rows(i).Item("NameItem").ToString = txtnameitem.Text Then
                            If dtHeader1.Rows(i).Item("Qty") = txtqty.Text Then
                                If dtHeader1.Rows(i).Item("Fk_UOM").ToString = hfUnit.Value Then
                                    If dtHeader1.Rows(i).Item("UomName").ToString = txtunit.Text Then
                                        If dtHeader1.Rows(i).Item("TimeService").ToString = txttimeservice.Text Then
                                            If dtHeader1.Rows(i).Item("ServiceLast").ToString = txtservis.Text Then
                                                If dtHeader1.Rows(i).Item("AgePart").ToString = txtage.Text Then
                                                    If dtHeader1.Rows(i).Item("Fk_Location").ToString = hfLokasi.Value Then
                                                        If dtHeader1.Rows(i).Item("AreaName").ToString = txtlokasi.Text Then
                                                            If dtHeader1.Rows(i).Item("StatusPart").ToString = DropDownList2.SelectedItem.Text Then
                                                                If dtHeader1.Rows(i).Item("Description").ToString = txtdescpart.Text Then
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
                        End If
                    End If
                End If
            Next

            Dim dr1 As DataRow
            dr1 = dtHeader1.NewRow()
            dr1("Fk_Item") = hfItemTask.Value
            dr1("PurchasePartCode") = Txtitemcode.Text
            dr1("NameItem") = txtnameitem.Text
            dr1("Qty") = txtqty.Text
            dr1("Fk_UOM") = hfUnit.Value
            dr1("UomName") = txtunit.Text
            dr1("TimeService") = txttimeservice.Text
            dr1("ServiceLast") = txtservis.Text
            dr1("AgePart") = txtage.Text
            dr1("Fk_Location") = hfLokasi.Value
            dr1("AreaName") = txtlokasi.Text
            dr1("StatusPart") = DropDownList2.SelectedValue
            dr1("Description") = txtdescpart.Text
            dtHeader1.Rows.Add(dr1)

            hfItemTask.Value = ""
            Txtitemcode.Text = ""
            txtnameitem.Text = ""
            txtqty.Text = ""
            hfUnit.Value = ""
            txtunit.Text = ""
            txttimeservice.Text = ""
            txtservis.Text = ""
            txtage.Text = ""
            hfLokasi.Value = ""
            txtlokasi.Text = ""
            txtdescpart.Text = ""

            If String.IsNullOrEmpty(dtHeader1.Rows(0).Item(0).ToString) Then
                dtHeader1.Rows.RemoveAt(0)
            End If
            ViewState("ServiveTask_Edit.dtTask") = dtHeader1
            gvServiceTask.DataSource = dtHeader1
            gvServiceTask.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Public Sub TypeService()
        If rbtype.SelectedValue = "Hour" Then
            PanelDay.Visible = True
            Panel1.Visible = True

        ElseIf rbtype.SelectedValue = "Shot" Then
            PanelDay.Visible = True
            Panel1.Visible = True
        Else
            rbtype.SelectedValue = "KM"
            PanelDay.Visible = True
            Panel1.Visible = True
        End If
    End Sub
    Sub HapusGrid()
        Dim dtTask As New DataTable
        dtTask = ViewState("ServiceTask_Edit.dtTask")

        If rbtype.SelectedValue = "Hour" Then
            ViewState("ServiceTask_Edit.dtTask") = dtTask
            dtTask.Rows.Clear()
            ViewState("ServiceTask_Edit.dtTask") = dtTask
            dtTask.Rows.Clear()

        ElseIf rbtype.SelectedValue = "Shot" Then
            ViewState("ServiceTask_Edit.dtTask") = dtTask
            dtTask.Rows.Clear()
            ViewState("ServiceTask_Edit.dtTask") = dtTask
            dtTask.Rows.Clear()

        Else
            ViewState("ServiceTask_Edit.dtTask") = dtTask
            dtTask.Rows.Clear()
            ViewState("ServiceTask_Edit.dtTask") = dtTask
            dtTask.Rows.Clear()
        End If
    End Sub
    Protected Sub rbtype_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbtype.SelectedIndexChanged
        TypeService()
        HapusGrid()
    End Sub
End Class