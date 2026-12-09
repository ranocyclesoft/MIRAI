Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Partial Public Class ServiceTaskReplace_Add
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

                            BtnBrowseItemTask.Attributes.Add("onclick", "javascript:return OpenPopupItem('" & hfItemTask.ClientID & "','" & Txtitemcode.ClientID & "','" & txtnameitem.ClientID & "')")
                            Txtitemcode.Attributes.Add("readonly", "readonly")
                            txtnameitem.Attributes.Add("readonly", "readonly")

                            Dim dtSource1 As DataTable = New DataTable()

                            dtSource1.Columns.Add("Fk_Item")
                            dtSource1.Columns.Add("NameItem")
                            dtSource1.Columns.Add("Qty")
                            dtSource1.Columns.Add("Fk_UOM")
                            dtSource1.Columns.Add("TimeService")
                            dtSource1.Columns.Add("ServiceLast")
                            dtSource1.Columns.Add("AgePart")
                            dtSource1.Columns.Add("Fk_Location")
                            dtSource1.Columns.Add("StatusPart")
                            dtSource1.Columns.Add("Description")

                            Dim dr1 As DataRow
                            dr1 = dtSource1.NewRow()
                            dr1("Fk_Item") = ""
                            dr1("NameItem") = ""
                            dr1("Qty") = ""
                            dr1("Fk_UOM") = ""
                            dr1("TimeService") = ""
                            dr1("ServiceLast") = ""
                            dr1("AgePart") = ""
                            dr1("Fk_Location") = ""
                            dr1("StatusPart") = ""
                            dr1("Description") = ""

                            dtSource1.Rows.Add(dr1)

                            ViewState("dtReplace") = dtSource1

                            gvTaskReplace.DataSource = dtSource1
                            gvTaskReplace.DataBind()
                            'gvServiceTask.Rows(0).Cells(6).Visible = False
                            'gvServiceTask.Rows(0).Cells(7).Visible = False
                            If String.IsNullOrEmpty(dtSource1.Rows(0).Item(0).ToString) Then
                                dtSource1.Rows.RemoveAt(0)
                            End If

                            Dim cBranch As New clsBranch
                            cBranch.PkBranch = Session("UserPK")

                            If cBranch.RetrieveBranchViewXLS(dsData, strErrorMessage) Then
                                hfPlantTask.Value = cBranch.PkBranch
                            End If

                            Dim cAuditTrail As New clsMaintenance
                            cAuditTrail.PICByServiceTaskReplace = Session("UserPK")
                            cAuditTrail.PICDateServiceTaskReplace = Date.Now
                            cAuditTrail.PageServiceTaskReplace = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionServiceTaskReplace = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailServiceTaskReplace(strErrorMessage) Then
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
        Response.Redirect("ServiceTaskReplace_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtno.Text) Then
                strErrorMessage += "Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtNameMesin.Text) Then
                strErrorMessage += "Name Machine Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cTaskReplace As New clsMaintenance
            Dim dsdata As DataSet
            Dim cPlant As New clsBranch
            Dim strPlantCodeTask As String
            cPlant.PkBranch = hfPlantTask.Value
            If cPlant.RetrieveBranchViewXLS(dsdata, strErrorMessage) Then
                strPlantCodeTask = cPlant.BranchCode
            Else
                Throw New Exception(strErrorMessage)
            End If


            Dim strCode As String
            cTaskReplace.FkPlanServiceTaskReplace = hfPlantTask.Value
            If cTaskReplace.ServiceTaskReplace_GetLastRunningNumber(strErrorMessage) Then
                strCode = cTaskReplace.ResultServiceTask1Replace
            Else
                Throw New Exception(strErrorMessage)
            End If

            If strCode = "1" Then
                strCode = "0000" & strCode
            End If

            cTaskReplace.CodeServiceTaskReplace = "ST" & strPlantCodeTask & "YY" & Month(Date.Now).ToString("00") & Year(Date.Now).ToString("0000") & strCode
            cTaskReplace.DateServiceTaskReplace = txtdatetask.Text
            cTaskReplace.FkMachineServiceTaskReplace = hfType.Value
            cTaskReplace.CodeMachineServiceTaskReplace = txtCodeMesin.Text
            cTaskReplace.NameMachineServiceTaskReplace = txtNameMesin.Text
            cTaskReplace.ServiceTaskTypeReplace = rbtype.SelectedValue
            cTaskReplace.dtTaskReplace = ViewState("dtReplace")
            cTaskReplace.FkUomServiceTaskReplace = hfUnit.Value
            cTaskReplace.FkAreaServiceTaskReplace = hfLokasi.Value
            cTaskReplace.ItemTaskReplace = hfItemTask.Value
            cTaskReplace.PICByServiceTaskReplace = Session("UserPK")
            cTaskReplace.PICDateServiceTaskReplace = Date.Now
            'If cVehicle.CheckServiceTask(strErrorMessage) Then
            If cTaskReplace.ResultServiceTaskReplace = 0 Then
                If cTaskReplace.CreateServiceTaskReplace(strErrorMessage) Then
                    Dim cAuditTrail As New clsMaintenance
                    cAuditTrail.TypeServiceTaskReplace = "Create New"
                    cAuditTrail.PICByServiceTaskReplace = Session("UserPK")
                    cAuditTrail.PICDateServiceTaskReplace = Date.Now
                    cAuditTrail.PageServiceTaskReplace = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                    cAuditTrail.DescriptionServiceTaskReplace = "Create New Page" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtno.Text
                    If Not cAuditTrail.CreateActionTrailServiceTaskReplace(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If

                    Response.Redirect("ServiceTaskReplace_View.aspx")
                Else
                    Throw New Exception(strErrorMessage)
                End If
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
    Protected Sub gvTaskReplace_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvTaskReplace.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvTaskReplace_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvTaskReplace.RowDeleting
        Try
            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtReplace")
            Dim RefNo As String = dtHeader.Rows(e.RowIndex).Item("ItemCode")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("dtReplace") = dtHeader

                gvTaskReplace.DataSource = dtHeader
                gvTaskReplace.DataBind()
            Else
                ViewState("dtReplace") = dtHeader
                gvTaskReplace.DataSource = dtHeader
                gvTaskReplace.DataBind()
                'gvTaskReplace.Rows(0).Cells(6).Visible = False
                'gvTaskReplace.Rows(0).Cells(7).Visible = False
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvTaskReplace_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs)
        Try
            gvTaskReplace.EditIndex = e.NewEditIndex
            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtReplace")
            gvTaskReplace.DataSource = dtHeader
            gvTaskReplace.DataBind()
            Dim RefNo1 As Label = gvTaskReplace.Rows(gvTaskReplace.EditIndex).FindControl("lblCodeItem")
            Dim RefNo2 As Label = gvTaskReplace.Rows(gvTaskReplace.EditIndex).FindControl("lblNameItem")
            Dim RefNo3 As Label = gvTaskReplace.Rows(gvTaskReplace.EditIndex).FindControl("lblqty")
            Dim RefNo4 As Label = gvTaskReplace.Rows(gvTaskReplace.EditIndex).FindControl("lblUnit")
            Dim RefNo5 As Label = gvTaskReplace.Rows(gvTaskReplace.EditIndex).FindControl("lblTimeService")
            Dim RefNo6 As Label = gvTaskReplace.Rows(gvTaskReplace.EditIndex).FindControl("lblServiceLast")
            Dim RefNo7 As Label = gvTaskReplace.Rows(gvTaskReplace.EditIndex).FindControl("lblAgePart")
            Dim RefNo8 As Label = gvTaskReplace.Rows(gvTaskReplace.EditIndex).FindControl("lblLokasi")
            Dim RefNo9 As Label = gvTaskReplace.Rows(gvTaskReplace.EditIndex).FindControl("lblStatPart")
            Dim RefNo10 As Label = gvTaskReplace.Rows(gvTaskReplace.EditIndex).FindControl("lblDescPart")
            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("Fk_Item") = RefNo1.Text) And (dtHeader.Rows(i).Item("NameItem") = RefNo2.Text) And (dtHeader.Rows(i).Item("Qty") = RefNo3.Text) And (dtHeader.Rows(i).Item("Fk_UOM") = RefNo4.Text) And (dtHeader.Rows(i).Item("TimeService") = RefNo5.Text) And (dtHeader.Rows(i).Item("ServiceLast") = RefNo6.Text) And (dtHeader.Rows(i).Item("AgePart") = RefNo7.Text) And (dtHeader.Rows(i).Item("Fk_Location") = RefNo8.Text) And (dtHeader.Rows(i).Item("StatusPart") = RefNo9.Text) And (dtHeader.Rows(i).Item("Description") = RefNo10.Text) Then
                        Txtitemcode.Text = dtHeader.Rows(i).Item("Fk_Item")
                        txtnameitem.Text = dtHeader.Rows(i).Item("NameItem")
                        txtqty.Text = dtHeader.Rows(i).Item("Qty")
                        txtunit.Text = dtHeader.Rows(i).Item("Fk_UOM")
                        txttimeservice.Text = dtHeader.Rows(i).Item("TimeService")
                        txtservis.Text = dtHeader.Rows(i).Item("ServiceLast")
                        txtage.Text = dtHeader.Rows(i).Item("AgePart")
                        txtlokasi.Text = dtHeader.Rows(i).Item("Fk_Location")
                        txtstatpart.Text = dtHeader.Rows(i).Item("StatusPart")
                        txtdescpart.Text = dtHeader.Rows(i).Item("Description")
                        dtHeader.Rows.Remove(dtHeader.Rows(i))
                        Exit For
                    End If
                Next
            End If
            gvTaskReplace.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtHeader.NewRow()

                dr("Fk_Item") = ""
                dr("NameItem") = ""
                dr("Qty") = ""
                dr("Fk_UOM") = ""
                dr("TimeService") = ""
                dr("ServiceLast") = ""
                dr("AgePart") = ""
                dr("Fk_Location") = ""
                dr("StatusPart") = ""
                dr("Description") = ""
                dtHeader.Rows.Add(dr)

                ViewState("dtReplace") = dtHeader

                gvTaskReplace.DataSource = dtHeader
                gvTaskReplace.DataBind()
                'gvServiceTask.Rows(0).Cells(6).Visible = False
                'gvServiceTask.Rows(0).Cells(7).Visible = False
            Else
                ViewState("dtReplace") = dtHeader
                gvTaskReplace.DataSource = dtHeader
                gvTaskReplace.DataBind()
            End If

        Catch ex As Exception
            gvTaskReplace.EditIndex = -1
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
            'If String.IsNullOrEmpty(txtnameitem.Text) Then
            '    strErrorMessage += "Name Item Must Be Filled In.<br />"
            'End If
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
            If String.IsNullOrEmpty(txtstatpart.Text) Then
                strErrorMessage += "Status Part Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtdescpart.Text) Then
                strErrorMessage += "Description Part Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtHeader1 As New DataTable
            dtHeader1 = ViewState("dtReplace")

            'For i As Integer = 0 To dtHeader1.Rows.Count - 1
            '    If dtHeader1.Rows(i).Item("Fk_Item").ToString = Txtitemcode.Text Then
            '        If dtHeader1.Rows(i).Item("NameItem").ToString = txtnameitem.Text Then
            '            If dtHeader1.Rows(i).Item("Qty").ToString = txtqty.Text Then
            '                If dtHeader1.Rows(i).Item("Fk_UOM").ToString = txtunit.Text Then
            '                    If dtHeader1.Rows(i).Item("TimeService").ToString = txttimeservice.Text Then
            '                        If dtHeader1.Rows(i).Item("ServiceLast").ToString = txtservis.Text Then
            '                            If dtHeader1.Rows(i).Item("AgePart").ToString = txtage.Text Then
            '                                If dtHeader1.Rows(i).Item("Fk_Location").ToString = txtlokasi.Text Then
            '                                    If dtHeader1.Rows(i).Item("StatusPart").ToString = txtstatpart.Text Then
            '                                        If dtHeader1.Rows(i).Item("Description").ToString = txtdescpart.Text Then
            '                                        End If
            '                                    End If
            '                                End If
            '                            End If
            '                        End If
            '                    End If
            '                End If
            '            End If
            '        End If
            '    End If
            '    Throw New Exception(strErrorMessage)
            'Next

            Dim dr1 As DataRow
            dr1 = dtHeader1.NewRow()
            dr1("Fk_Item") = Txtitemcode.Text
            dr1("NameItem") = txtnameitem.Text
            dr1("Qty") = txtqty.Text
            dr1("Fk_UOM") = txtunit.Text
            dr1("TimeService") = txttimeservice.Text
            dr1("ServiceLast") = txtservis.Text
            dr1("AgePart") = txtage.Text
            dr1("Fk_Location") = txtlokasi.Text
            dr1("StatusPart") = txtstatpart.Text
            dr1("Description") = txtdescpart.Text
            dtHeader1.Rows.Add(dr1)

            Txtitemcode.Text = ""
            txtnameitem.Text = ""
            txtqty.Text = ""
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
            ViewState("dtReplace") = dtHeader1
            gvTaskReplace.DataSource = dtHeader1
            gvTaskReplace.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class