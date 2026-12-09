Imports ClsMaxfoss
Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Web.DynamicData
Imports System.Web.Services.Description
Imports CrystalDecisions.Shared.Json
Imports System.Globalization

Public Class ProductionPlan_View
    Inherits System.Web.UI.Page

    Dim strErrorMessage As String
    Dim TotalPage As Integer
    Dim editRow As Integer


    Sub GetDataSearch()
        Try
            Dim cProductionPlan As New ClsMasterProduction
            cProductionPlan.SearchTermPlan = " AND a.isActive = 1" ' and a.Fk_CreatorUser = " & Session("UserPk")
            cProductionPlan.CurrentPagePlan = ViewState("CurrentPage")
            cProductionPlan.strSearch1Plan = ViewState("Search1")
            cProductionPlan.strSearch2Plan = ViewState("Search2")
            cProductionPlan.strSearch3Plan = ViewState("Search3")
            cProductionPlan.strSearch4Plan = ViewState("Search4")
            cProductionPlan.strSearch5Plan = ViewState("Search5")
            cProductionPlan.strSearch6Plan = ViewState("Search6")
            cProductionPlan.OrderTermPlan = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cProductionPlan.RetrieveProductionPlanSearch(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                gvData.DataSource = dvData
                gvData.DataBind()

                TotalPage = 1 ' Math.Ceiling(dsData.Tables(1).Rows(0).Item("TotalRows") / 10)
                ViewState("TotalPage") = TotalPage
                'lblTotalPage.Text = " of " & TotalPage
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            Throw
        End Try
    End Sub

    Sub GetData()
        Try
            Dim prodPlanSearch As New ProductionPlanSearchCriteria
            With prodPlanSearch
                .CurrentPage = ViewState("CurrentPage")
                .FkCreatorUserId = Session("UserPk")
                .SortColumn = ViewState("SortColumn")
                .SortOrder = ViewState("SortDirection")
            End With

            Dim prodPlanRepo As New ProductionPlanRepository
            Dim prodPlanList As List(Of ProductionPlanModel) = prodPlanRepo.GetProductionPlan(prodPlanSearch,
                                                                                              strErrorMessage)

            If prodPlanList.Count > 0 Then

                gvData.DataSource = prodPlanList
                gvData.DataBind()

                'TotalPage = Math.Ceiling(prodPlanList(0).TotalRows / 50)
                'ViewState("TotalPage") = TotalPage
                'lblTotalPage.Text = " of " & TotalPage

            Else
                Dim empProdPlanModel As New ProductionPlanModel
                prodPlanList.Add(empProdPlanModel)

                gvData.DataSource = prodPlanList
                gvData.DataBind()
                gvData.Rows(0).Visible = False
            End If

            'UpdatePanel3.Update()
        Catch ex As Exception
            ApplicationLogger.Error("ProductionPlan_View.GetData", ex)
            Throw
        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Dim cProductionPlan As New ClsMasterProduction
            Dim dsdata1 As New DataSet
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")

                For Each Row In
                    dsData.Tables(0).Select(
                        "Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            cProductionPlan.PICByPlan = Session("UserPK")
                            cProductionPlan.PICDatePlan = Date.Now
                            cProductionPlan.PagePlan = Path.GetFileName(Request.PhysicalPath).Split("_")(0) &
                                                       "_View.aspx"
                            cProductionPlan.DescriptionPlan = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cProductionPlan.CreateAccessTrailProductionPlan(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            'If Not Row.Item("isAdd_GroupAccess") Then btnNew.Visible = False
                            If Not Row.Item("isEdit_GroupAccess") Then gvData.Columns(13).Visible = False
                            If Not Row.Item("isDelete_GroupAccess") Then gvData.Columns(14).Visible = False
                        End If
                    End If
                Next
            Else
                Response.Redirect("default.aspx")
            End If
            If ViewState("AddRow") = "AddRow" Then
                gvData.ShowFooter = True
            Else
                gvData.ShowFooter = False
            End If

            If Not Page.IsPostBack Then
                ViewState("CurrentPage") = 1
                'txtCurrentPage.Text = "1"
                ViewState("SortColumn") = "ProductionPlanDate"
                ViewState("SortDirection") = "DESC"
                GetData()
                'gvData.ShowFooter = False
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    '#Region "Paging Grid"

    '    Protected Sub btnFirst_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnFirst.Click
    '        Try
    '            ViewState("CurrentPage") = 1
    '            txtCurrentPage.Text = ViewState("CurrentPage")
    '            If _
    '                ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And
    '                ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing _
    '                Then
    '                GetData()
    '            Else
    '                GetDataSearch()
    '            End If
    '        Catch ex As Exception
    '            cvErrorMessage.IsValid = False
    '            cvErrorMessage.ErrorMessage = ex.Message
    '        End Try
    '    End Sub

    '    Protected Sub btnPrevious_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPrevious.Click
    '        Try
    '            ViewState("CurrentPage") = ViewState("CurrentPage") - 1
    '            If ViewState("CurrentPage") < 1 Then ViewState("CurrentPage") = 1
    '            txtCurrentPage.Text = ViewState("CurrentPage")
    '            If _
    '                ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And
    '                ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing _
    '                Then
    '                GetData()
    '            Else
    '                GetDataSearch()
    '            End If
    '        Catch ex As Exception
    '            cvErrorMessage.IsValid = False
    '            cvErrorMessage.ErrorMessage = ex.Message
    '        End Try
    '    End Sub

    '    Protected Sub btnNext_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnNext.Click
    '        Try
    '            ViewState("CurrentPage") = ViewState("CurrentPage") + 1
    '            If ViewState("CurrentPage") > ViewState("TotalPage") Then ViewState("CurrentPage") = ViewState("TotalPage")
    '            txtCurrentPage.Text = ViewState("CurrentPage")
    '            If _
    '                ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And
    '                ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing _
    '                Then
    '                GetData()
    '            Else
    '                GetDataSearch()
    '            End If
    '        Catch ex As Exception
    '            cvErrorMessage.IsValid = False
    '            cvErrorMessage.ErrorMessage = ex.Message
    '        End Try
    '    End Sub

    '    Protected Sub btnLast_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLast.Click
    '        Try
    '            ViewState("CurrentPage") = ViewState("TotalPage")
    '            txtCurrentPage.Text = ViewState("CurrentPage")
    '            If _
    '                ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And
    '                ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing _
    '                Then
    '                GetData()
    '            Else
    '                GetDataSearch()
    '            End If
    '        Catch ex As Exception
    '            cvErrorMessage.IsValid = False
    '            cvErrorMessage.ErrorMessage = ex.Message
    '        End Try
    '    End Sub

    '    Protected Sub btnGo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGo.Click
    '        Try
    '            If Not IsNumeric(txtCurrentPage.Text) Then
    '                Throw New Exception("Page Number Must Be Numeric Only")
    '            End If

    '            ViewState("CurrentPage") = txtCurrentPage.Text
    '            If ViewState("CurrentPage") > ViewState("TotalPage") Then ViewState("CurrentPage") = ViewState("TotalPage")
    '            If ViewState("CurrentPage") < 1 Then ViewState("CurrentPage") = 1
    '            txtCurrentPage.Text = ViewState("CurrentPage")
    '            If _
    '                ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And
    '                ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing _
    '                Then
    '                GetData()
    '            Else
    '                GetDataSearch()
    '            End If
    '        Catch ex As Exception
    '            cvErrorMessage.IsValid = False
    '            cvErrorMessage.ErrorMessage = ex.Message
    '        End Try
    '    End Sub

    '#End Region

#Region "Search Action"

    'Protected Sub btnNew_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnNew.Click
    '    Response.Redirect("ProductionPlan_Add.aspx")
    'End Sub

    Protected Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtIDSearch.Text = ""
        'txtBranchSearch.Text = ""
        txtStartDateSearch.Text = ""
        txtEndDateSearch.Text = ""
        'hfWorkOrderCode.Value = ""
        'txtWorkOrderCode.Text = ""
        'txtitem.Text = ""
        ViewState("Search1") = ""
        ViewState("Search2") = ""
        ViewState("Search3") = ""
        ViewState("Search4") = ""
        ViewState("Search5") = ""
        ViewState("Search6") = ""
        GetData()
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            ViewState("Search1") = txtIDSearch.Text
            'ViewState("Search2") = txtBranchSearch.Text
            ViewState("Search3") = txtStartDateSearch.Text
            ViewState("Search4") = txtEndDateSearch.Text
            ViewState("Search5") = txtMachineCode.Text
            'ViewState("Search6") = txtitem.Text
            ViewState("CurrentPage") = 1
            'txtCurrentPage.Text = ViewState("CurrentPage")
            gvData.PageIndex = 0
            GetDataSearch()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

#End Region

#Region "Main Gridview Action"

    Protected Sub gvData_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) _
        Handles gvData.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.DataRow Then
                If e.Row.Cells(12).Text = "Done" Then
                    e.Row.Cells(14).Enabled = False
                End If
                'e.Row.Cells(20).Text = Convert.ToDateTime(e.Row.Cells(20).Text.ToString()).ToString("HH:mm:ss")

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        Finally

        End Try
    End Sub

    Protected Sub gvData_SelectedIndexChanging(ByVal sender As Object,
                                               ByVal e As System.Web.UI.WebControls.GridViewSelectEventArgs) _
        Handles gvData.SelectedIndexChanging
        Try
            gvData.SelectedIndex = e.NewSelectedIndex
            Session("ProductionPlanDetail.Pk") = ""
            Session("ProductionPlanDetail.Pk") = gvData.SelectedDataKey.Item(0)

            'Response.Redirect("ProductionPlan_Detail.aspx")
            Response.Redirect("underConstraction.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) _
        Handles gvData.Sorting
        Try
            If String.Compare(ViewState("SortColumn"), e.SortExpression) = 0 Then
                If ViewState("SortDirection") = "ASC" Then ViewState("SortDirection") = "DESC" Else _
                    ViewState("SortDirection") = "ASC"
            End If
            ViewState("SortColumn") = e.SortExpression
            If _
                ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And
                ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing _
                Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) _
        Handles gvData.RowEditing
        Try
            '            gvData.SelectedIndex = e.NewEditIndex
            '            GetData()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_PageIndexChanging(ByVal sender As Object,
                                           ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) _
        Handles gvData.PageIndexChanging
        Try
            gvData.PageIndex = e.NewPageIndex
            If _
                ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And
                ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing _
                Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowDeleting(ByVal sender As Object,
                                     ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) _
        Handles gvData.RowDeleting
        Try
            gvData.SelectedIndex = e.RowIndex
            Session("ProductionPlanDelete.Pk") = ""
            Session("ProductionPlanDelete.Pk") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("ProductionPlan_Delete.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Private Sub gvData_RowCreated(sender As Object, e As GridViewRowEventArgs) Handles gvData.RowCreated
        Try
            If (e.Row.RowType = DataControlRowType.Header) Then
                Dim headerGrid As GridView = CType(sender, GridView)
                Dim headerGridRow As GridViewRow = New GridViewRow(0, 0, DataControlRowType.Header,
                                                                   DataControlRowState.Insert)
                Dim headerCell As TableCell = New TableCell()

                headerCell = New TableCell()
                headerCell.ColumnSpan = 8
                headerGridRow.Cells.Add(headerCell)

                headerCell = New TableCell()
                headerCell.Text = "Material"
                headerCell.ColumnSpan = 3
                headerGridRow.Cells.Add(headerCell)

                headerCell = New TableCell()
                headerCell.ColumnSpan = 2
                headerGridRow.Cells.Add(headerCell)

                headerCell = New TableCell()
                headerCell.Text = "Tooling"
                headerCell.ColumnSpan = 2
                headerGridRow.Cells.Add(headerCell)

                headerCell = New TableCell()
                headerCell.ColumnSpan = 12
                headerGridRow.Cells.Add(headerCell)


                gvData.Controls(0).Controls.AddAt(0, headerGridRow)

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_OnRowCommand(sender As Object, e As GridViewCommandEventArgs)
        Try
            If e.CommandName = "SOCodeAdd" Then
                Session("PopSalesOrderPPIC.SortColumn") = "DeliveryDate"
                Session("PopSalesOrderPPIC.SortDirection") = "ASC"

                Dim ddlProcessAdd As DropDownList = gvData.FooterRow.FindControl("ddlProcessAdd")
                Session("gvData.ddlProcessAdd") = ddlProcessAdd.SelectedValue

                BindSOCodePPICData(Session("PopSalesOrderPPIC.SortColumn"), Session("PopSalesOrderPPIC.SortDirection"),
                                   "")

                updPnlSOCode.Update()
                mpeSOCode.Show()
                'Dim txtSOCodeInput As TextBox = gvData.FooterRow.FindControl(e.CommandArgument)
                'txtSOCodeInput.Text = "SOC0001"
            ElseIf e.CommandName = "ChamberAdd" Then
                Session("PopChamber.CurrentPage") = 1
                Session("PopChamber.SortColumn") = "ChamberCode"
                Session("PopChamber.SortDirection") = "ASC"

                Dim hfLengthTooling As HiddenField = gvData.FooterRow.FindControl("hfLengthTooling")
                Dim hfWidthTooling As HiddenField = gvData.FooterRow.FindControl("hfWidthTooling")
                Dim hfHeigthTooling As HiddenField = gvData.FooterRow.FindControl("hfHeigthTooling")



                GetChamberDataWithDimension(hfLengthTooling.Value, hfWidthTooling.Value, hfHeigthTooling.Value)

                updChamber.Update()
                mpeChamber.Show()
            ElseIf e.CommandName = "ChamberEdit" Then
                Session("PopChamber.CurrentPage") = 1
                Session("PopChamber.SortColumn") = "ChamberCode"
                Session("PopChamber.SortDirection") = "ASC"
                HfChamberSource.Value = "ChamberEdit|" & e.CommandArgument

                GetChamberData()

                updChamber.Update()
                mpeChamber.Show()
            ElseIf e.CommandName = "MCAdd" Then
                'Check Chamber pastikan terisi
                Dim hfChamberId As HiddenField = gvData.FooterRow.FindControl("hfChamberId")
                If (hfChamberId.Value = String.Empty) Then
                    Throw New Exception("Please select S. Chamber first")
                End If

                Dim machineSearchModel As New MsMachineSearchCriteriaModel
                With machineSearchModel
                    .FkChamberId = hfChamberId.Value
                    .SortOrder = "ASC"
                    .SortColumn = "MachineCode"
                    .SearchTerm = ""
                End With

                GetMachineData(machineSearchModel)

                updPanelMachineCode.Update()
                mpeMachineCode.Show()
            ElseIf e.CommandName = "MCEdit" Then
                'Check Chamber pastikan terisi
                Dim grvDataEdit As GridViewRow = gvData.Rows(Session("EditRow"))
                Dim prodPlanProcess As String = CType(grvDataEdit.FindControl("lblProcess"), Label).Text

                Dim lblSChamber As Label = grvDataEdit.FindControl("lblSChamber")
                Dim hfChamberIdEdit As HiddenField = grvDataEdit.FindControl("hfChamberIdEdit")
                hfChamberIdEdit.Value = New ChamberRepository().GetChamberByCode(lblSChamber.Text).Pk_MsChamber
                'If (hfChamberIdEdit.Value = String.Empty) Then
                '    Throw New Exception("Please select S. Chamber first")
                'End If

                Dim machineSearchModel As New MsMachineSearchCriteriaModel
                With machineSearchModel
                    .FkChamberId = hfChamberIdEdit.Value
                    .SortOrder = "ASC"
                    .SortColumn = "MachineCode"
                    .SearchTerm = ""
                End With

                GetMachineData(machineSearchModel)

                updPanelMachineCode.Update()
                mpeMachineCode.Show()
            ElseIf e.CommandName = "Male Tooling" Then
                Dim maleToolSearchModel As New MsToolingSearchCriteriaModel
                With maleToolSearchModel
                    .ToolingType = EToolType.Male
                    .SearchTerm = ""
                    .SortOrder = "ASC"
                    .SortColumn = "ToolingCode"
                End With

                GetToolingDataList(maleToolSearchModel)

                ltrlToolingMode.Text = e.CommandName
                updTooling.Update()
                mpeTooling.Show()

            ElseIf e.CommandName = "MaleToolingEdit" Then
                Dim maleToolSearchModel As New MsToolingSearchCriteriaModel
                With maleToolSearchModel
                    .ToolingType = EToolType.Male
                    .SearchTerm = ""
                    .SortOrder = "ASC"
                    .SortColumn = "ToolingCode"
                End With

                GetToolingDataList(maleToolSearchModel)

                ltrlToolingMode.Text = "Male Tooling"

                HfToolingMode.Value = e.CommandName & "|" & e.CommandArgument
                updTooling.Update()
                mpeTooling.Show()

            ElseIf e.CommandName = "Female Tooling" Then
                Dim femaleToolSearchModel As New MsToolingSearchCriteriaModel
                With femaleToolSearchModel
                    .ToolingType = EToolType.Female
                    .SearchTerm = ""
                    .SortOrder = "ASC"
                    .SortColumn = "ToolingCode"
                End With

                GetToolingDataList(femaleToolSearchModel)

                ltrlToolingMode.Text = e.CommandName
                updTooling.Update()
                mpeTooling.Show()

            ElseIf e.CommandName = "FemaleToolingEdit" Then
                Dim femaleToolSearchModel As New MsToolingSearchCriteriaModel
                With femaleToolSearchModel
                    .ToolingType = EToolType.Female
                    .SearchTerm = ""
                    .SortOrder = "ASC"
                    .SortColumn = "ToolingCode"
                End With

                GetToolingDataList(femaleToolSearchModel)

                ltrlToolingMode.Text = "Female Tooling"
                HfToolingMode.Value = e.CommandName & "|" & e.CommandArgument
                updTooling.Update()
                mpeTooling.Show()

            ElseIf e.CommandName = "AddProductionPlan" Then
                Dim grvData As GridViewRow = gvData.FooterRow
                AddNewProductionPlan(grvData)
            ElseIf e.CommandName = "Edit" Then
                editRow = CInt(e.CommandArgument)

                SwitchGvProdPlanMode(True)
                Session("EditRow") = editRow

            ElseIf e.CommandName = "CancelProductionPlan" Then
                editRow = CInt(e.CommandArgument)
                SwitchGvProdPlanMode(False)
            ElseIf e.CommandName = "UpdateProductionPlan" Then
                editRow = CInt(e.CommandArgument)

                UpdateProductionPlanData()
                SwitchGvProdPlanMode(False)
            End If
        Catch ex As Exception
            ApplicationLogger.Error("gvData_OnRowCommand", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Private Sub UpdateProductionPlanData()
        Dim grvDataEdit As GridViewRow = gvData.Rows(editRow)
        Dim pkId As Long = CType(CType(grvDataEdit.FindControl("lblPkTrProductionPlanId"), Label).Text, Long)

        Try
#Region "Get All Control(s)"

            'Production Process
            Dim lblProcess As Label = grvDataEdit.FindControl("lblProcess")

            Dim hfPlanCode As HiddenField = grvDataEdit.FindControl("hfPlanCode")


            'Material Code
            Dim txtCodeEdit As TextBox = grvDataEdit.FindControl("txtCodeEdit")

            'Tooling Male
            Dim hfToolingIdMaleEdit As HiddenField = grvDataEdit.FindControl("hfToolingIdMaleEdit")
            Dim m As String = hfToolingIdMaleEdit.Value
            'Tooling Female
            Dim hfToolingIdFemaleEdit As HiddenField = grvDataEdit.FindControl("hfToolingIdFemaleEdit")
            Dim f As String = hfToolingIdFemaleEdit.Value
            'S Chamber
            Dim hfChamberIdEdit As HiddenField = grvDataEdit.FindControl("hfChamberIdEdit")

            'Qty
            Dim lblQty As Label = grvDataEdit.FindControl("lblQty")
            Dim txtQtyEdit As TextBox = grvDataEdit.FindControl("txtQtyEdit")
            Dim a As String = txtQtyEdit.Text
            'M/C
            Dim txtMcEdit As TextBox = grvDataEdit.FindControl("txtMcEdit")
            Dim hfMCIdEdit As HiddenField = grvDataEdit.FindControl("hfMCIdEdit")

            'CAV
            Dim txtCavEdit As TextBox = grvDataEdit.FindControl("txtCavEdit")

            'CT
            Dim txtCtEdit As TextBox = grvDataEdit.FindControl("txtCtEdit")

            'Start Date
            Dim txtStartDateEdit As TextBox = grvDataEdit.FindControl("txtStartDateEdit")

            'Start Time
            Dim txtStartTimeEdit As TextBox = grvDataEdit.FindControl("txtStartTimeEdit")

            Dim startDate As DateTime = CType(txtStartDateEdit.Text, DateTime)
            Dim startTime As DateTime = CType(txtStartTimeEdit.Text, DateTime)
            Dim _
                prodPlanStartTime As _
                    New DateTime(startDate.Year, startDate.Month, startDate.Day, startTime.Hour, startTime.Minute,
                                 startTime.Second)

            'Finish Date
            Dim txtFinishDateEdit As TextBox = grvDataEdit.FindControl("txtFinishDateEdit")
            Dim x As String = txtFinishDateEdit.Text
            'Finish Time
            Dim txtFinishTimeEdit As TextBox = grvDataEdit.FindControl("txtFinishTimeEdit")

            Dim finishDate As DateTime = CType(txtFinishDateEdit.Text, DateTime)
            Dim finishTime As DateTime = CType(txtFinishTimeEdit.Text, DateTime)
            Dim _
                prodPlanFinishTime As _
                    New DateTime(finishDate.Year, finishDate.Month, finishDate.Day, finishTime.Hour, finishTime.Minute,
                                 finishTime.Second)

            'Total Time
            Dim txtTotalTimeEdit As TextBox = grvDataEdit.FindControl("txtTotalTimeEdit")
            Dim d As String = txtTotalTimeEdit.Text
            'Delivery Date
            Dim txtDeliveryDateEdit As TextBox = grvDataEdit.FindControl("txtDeliveryDateEdit")
            Dim ddeliveryDate As String = CType(grvDataEdit.FindControl("txtDeliveryDateEdit"), TextBox).Text

            If ddeliveryDate = "" Then
                ddeliveryDate = "1900-01-01"
                'Else
                '    ddeliveryDate = Format(ddeliveryDate.ToString, "yyyy-mm-dd")
            End If
            Dim deliveryDate As DateTime = DateTime.ParseExact(ddeliveryDate, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None)

            'Remark
            Dim txtRemarkEdit As TextBox = grvDataEdit.FindControl("txtRemarkEdit")

#End Region

#Region "Save Mechanism"

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            If Not lblProcess.Text = "P4" Then
                If hfToolingIdMaleEdit.Value = String.Empty Then
                    strErrorMessage += "Tooling Male Must Be Selected.<br />"
                End If
            End If

            'If Not lblProcess.Text = "P4" Then
            '    If hfChamberIdEdit.Value = 0 Then
            '        strErrorMessage += "Chamber Must Be Selected.<br />"
            '    End If
            'End If

            'If hfMachine.Value = 0 Then
            '    strErrorMessage += "Machine Must Be Selected.<br />"
            'End If


            If CDate(txtStartDateEdit.Text) > CDate(deliveryDate) Then
                strErrorMessage += "Production Plan Start Date Cannot be greater than Delivery Date.<br />"
            End If

            If CDate(txtFinishTimeEdit.Text) > CDate(deliveryDate) Then
                strErrorMessage += "Production Plan End Date Cannot be greater than Delivery Date.<br />"
            End If

            'Validasi Quantity P1
            'If prodPlanProcess = "P1" Then
            '    If CInt(lblQuantityMaxSO.Text) < CInt(txtQuantity.Text) Then
            '        strErrorMessage += "Quantity must not be greater than the Maximum SO Quantity.<br />"
            '    End If
            'End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            '            dim trProdPlanModel as ProductionPlanModel = new ProductionPlanRepository().GetProductionPlanModelById(pkId)
            'Dim trProdPlan As TrProductionPlan = New ProductionPlanRepository().GetProductionPlanById(pkId)

            Dim CountTrPlan As Integer = New ProductionPlanRepository().GetProductionCount(pkId, hfPlanCode.Value.ToString)
            Dim trProdPlan As TrProductionPlan
            Dim FlagUpdate As Integer

            If CountTrPlan > 0 Then
                trProdPlan = New ProductionPlanRepository().GetProductionPlanById(pkId)
                FlagUpdate = 1
            Else
                trProdPlan = New ProductionPlanRepository().GetTempProductionPlanById(pkId)
                FlagUpdate = 2
            End If


            With trProdPlan
                .Pk_TrProductionPlan = pkId
                'If txtCodeEdit.Text = "" Then
                '    .Fk_MsMaterial = 0
                'Else
                '    .Fk_MsMaterial = MaterialRepository.GetMaterialIdByMaterialCode(txtCodeEdit.Text)
                'End If
                '.Stock = 0

                '.Fk_MsMaleTooling = ToolingRepository.GetToolingIdByToolingName(hfToolingIdMaleEdit.Value)
                '.Fk_MsFemaleTooling = ToolingRepository.GetToolingIdByToolingName(hfToolingIdFemaleEdit.Value)

                '.Fk_MsSteamChamber = CType(hfChamberIdEdit.Value, Long)
                '.Fk_MsMachine = If(txtMcEdit.Text = "", 0, hfMCIdEdit.Value)
                '.Cavity = If(txtCavEdit.Text = "", 0, txtCavEdit.Text)
                '.CycleTime = If(txtCtEdit.Text = "", 0, txtCtEdit.Text)
                .Quantity = txtQtyEdit.Text
                .ProdPlanStartDateTime = prodPlanStartTime
                .ProdPlanFinishDateTime = prodPlanFinishTime
                .TotalTime = txtTotalTimeEdit.Text
                .DeliveryDate = deliveryDate
                .Remarks = txtRemarkEdit.Text

                .LastEditorDate = DateTime.Now
                .Fk_EditorUser = Session("UserPK")
            End With

            'ProductionPlanRepository.UpdateProductionPlan(trProdPlan, strErrorMessage)
            ProductionPlanRepository.UpdateProductionPlanV2(trProdPlan, FlagUpdate, strErrorMessage)

            Dim cAuditTrail As New ClsMasterProduction
            cAuditTrail.TypePlan = "Edit"
            cAuditTrail.PICByPlan = Session("UserPK")
            cAuditTrail.PICDatePlan = Date.Now
            cAuditTrail.PagePlan = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
            cAuditTrail.DescriptionPlan = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) &
                                          " With Reference Code " & trProdPlan.ProductionPlanCode
            If Not cAuditTrail.CreateActionTrailProductionPlan(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If
            Response.Redirect("ProductionPlan_View.aspx")

            'If ProductionPlanRepository.UpdateProductionPlan(trProdPlan, strErrorMessage) Then
            '    Dim cAuditTrail As New ClsMasterProduction
            '    cAuditTrail.TypePlan = "Edit"
            '    cAuditTrail.PICByPlan = Session("UserPK")
            '    cAuditTrail.PICDatePlan = Date.Now
            '    cAuditTrail.PagePlan = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
            '    cAuditTrail.DescriptionPlan = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) &
            '                                  " With Reference Code " & trProdPlan.ProductionPlanCode
            '    If Not cAuditTrail.CreateActionTrailProductionPlan(strErrorMessage) Then
            '        Throw New Exception(strErrorMessage)
            '    End If
            '    Response.Redirect("ProductionPlan_View.aspx")
            '    'Else
            '    '    Throw New Exception(strErrorMessage)
            'End If
#End Region

        Catch ex As Exception
            ApplicationLogger.Error("Update Production Plan", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Private Sub SwitchGvProdPlanMode(isEditMode As Boolean)

        Dim grvDataEdit As GridViewRow = gvData.Rows(editRow)

        'Production Process
        Dim lblProcess As Label = grvDataEdit.FindControl("lblProcess")
        Dim hfPlanCode As HiddenField = grvDataEdit.FindControl("hfPlanCode")
        'Command Button
        Dim lnkBtnEdit As LinkButton = grvDataEdit.FindControl("lnkBtnEdit")
        Dim lnkBtnUpdate As LinkButton = grvDataEdit.FindControl("lnkBtnUpdate")
        Dim lnkBtnCancel As LinkButton = grvDataEdit.FindControl("lnkBtnCancel")
        lnkBtnEdit.Visible = Not isEditMode
        lnkBtnUpdate.Visible = isEditMode
        lnkBtnCancel.Visible = isEditMode

        'Material Code
        Dim lblCode As Label = grvDataEdit.FindControl("lblCode")
        Dim tblEditCode As HtmlTable = grvDataEdit.FindControl("tblEditCode")
        Dim txtCodeEdit As TextBox = grvDataEdit.FindControl("txtCodeEdit")
        Dim btnCodeEdit As Button = grvDataEdit.FindControl("btnCodeEdit")

        lblCode.Visible = Not isEditMode
        tblEditCode.Visible = isEditMode

        'Material Name
        Dim lblName As Label = grvDataEdit.FindControl("lblName")
        Dim lblNameEdit As Label = grvDataEdit.FindControl("lblNameEdit")
        lblName.Visible = Not isEditMode
        lblNameEdit.Visible = isEditMode

        'Material Grade
        Dim lblGrade As Label = grvDataEdit.FindControl("lblGrade")
        Dim lblGradeEdit As Label = grvDataEdit.FindControl("lblGradeEdit")
        lblGrade.Visible = Not isEditMode
        lblGradeEdit.Visible = isEditMode

        'QTY
        Dim lblQty As Label = grvDataEdit.FindControl("lblQty")
        Dim txtQtyEdit As TextBox = grvDataEdit.FindControl("txtQtyEdit")
        lblQty.Visible = Not isEditMode
        txtQtyEdit.Visible = isEditMode

        'Unit
        Dim lblUnit As Label = grvDataEdit.FindControl("lblUnit")
        Dim tblUnit As HtmlTable = grvDataEdit.FindControl("tblUnit")
        Dim txtUnitEdit As TextBox = grvDataEdit.FindControl("txtUnitEdit")
        Dim btnUnitEdit As Button = grvDataEdit.FindControl("btnUnitEdit")
        lblUnit.Visible = Not isEditMode
        tblUnit.Visible = isEditMode

        'Tooling Male
        Dim hfToolingIdMaleEdit As HiddenField = grvDataEdit.FindControl("hfToolingIdMaleEdit")
        Dim m As String = hfToolingIdMaleEdit.Value
        'Tooling Female
        Dim hfToolingIdFemaleEdit As HiddenField = grvDataEdit.FindControl("hfToolingIdFemaleEdit")
        Dim f As String = hfToolingIdFemaleEdit.Value
        Dim lblMale As Label = grvDataEdit.FindControl("lblMale")
        Dim tblToolingMale As HtmlTable = grvDataEdit.FindControl("tblToolingMale")
        Dim txtMaleEdit As TextBox = grvDataEdit.FindControl("txtMaleEdit")

        'Tooling Female
        Dim lblFemale As Label = grvDataEdit.FindControl("lblFemale")
        Dim tblToolingFemale As HtmlTable = grvDataEdit.FindControl("tblToolingFemale")
        Dim txtFemaleEdit As TextBox = grvDataEdit.FindControl("txtFemaleEdit")

        'S Chamber
        Dim lblSChamber As Label = grvDataEdit.FindControl("lblSChamber")
        Dim tblSChamber As HtmlTable = grvDataEdit.FindControl("tblSChamber")
        Dim txtSChamberEdit As TextBox = grvDataEdit.FindControl("txtSChamberEdit")
        lblSChamber.Visible = Not isEditMode
        tblSChamber.Visible = isEditMode

        'M/C
        Dim lblMc As Label = grvDataEdit.FindControl("lblMc")
        Dim tblMC As HtmlTable = grvDataEdit.FindControl("tblMC")
        Dim txtMcEdit As TextBox = grvDataEdit.FindControl("txtMcEdit")
        lblMc.Visible = Not isEditMode
        tblMC.Visible = isEditMode

        'CAV
        Dim lblCav As Label = grvDataEdit.FindControl("lblCav")
        Dim txtCavEdit As TextBox = grvDataEdit.FindControl("txtCavEdit")
        lblCav.Visible = Not isEditMode
        txtCavEdit.Visible = isEditMode

        'CT
        Dim lblCt As Label = grvDataEdit.FindControl("lblCt")
        Dim txtCtEdit As TextBox = grvDataEdit.FindControl("txtCtEdit")
        lblCt.Visible = Not isEditMode
        txtCtEdit.Visible = isEditMode

        'Start Date
        Dim lblStartDate As Label = grvDataEdit.FindControl("lblStartDate")
        Dim txtStartDateEdit As TextBox = grvDataEdit.FindControl("txtStartDateEdit")
        lblStartDate.Visible = Not isEditMode
        txtStartDateEdit.Visible = isEditMode

        'Start Time
        Dim lblStartTime As Label = grvDataEdit.FindControl("lblStartTime")
        Dim txtStartTimeEdit As TextBox = grvDataEdit.FindControl("txtStartTimeEdit")
        'lblStartTime.Visible = Not isEditMode
        'txtStartTimeEdit.Visible = isEditMode

        'Finish Date
        Dim lblFinishDate As Label = grvDataEdit.FindControl("lblFinishDate")
        Dim txtFinishDateEdit As TextBox = grvDataEdit.FindControl("txtFinishDateEdit")
        lblFinishDate.Visible = Not isEditMode
        txtFinishDateEdit.Visible = isEditMode

        'Finish Time
        Dim lblFinishTime As Label = grvDataEdit.FindControl("lblFinishTime")
        Dim txtFinishTimeEdit As TextBox = grvDataEdit.FindControl("txtFinishTimeEdit")
        lblFinishTime.Visible = Not isEditMode
        txtFinishTimeEdit.Visible = isEditMode

        'Total Time
        Dim lblTotalTime As Label = grvDataEdit.FindControl("lblTotalTime")
        Dim txtTotalTimeEdit As TextBox = grvDataEdit.FindControl("txtTotalTimeEdit")
        lblTotalTime.Visible = Not isEditMode
        txtTotalTimeEdit.Visible = isEditMode

        'Delivery Date
        Dim lblDeliveryDate As Label = grvDataEdit.FindControl("lblDeliveryDate")
        Dim txtDeliveryDateEdit As TextBox = grvDataEdit.FindControl("txtDeliveryDateEdit")
        lblDeliveryDate.Visible = Not isEditMode
        txtDeliveryDateEdit.Visible = isEditMode

        'Remark
        Dim lblRemark As Label = grvDataEdit.FindControl("lblRemark")
        Dim txtRemarkEdit As TextBox = grvDataEdit.FindControl("txtRemarkEdit")
        lblRemark.Visible = Not isEditMode
        txtRemarkEdit.Visible = isEditMode

        Select Case lblProcess.Text.Trim()
            Case "P1"
                'Material
                tblEditCode.Visible = False
                lblNameEdit.Visible = False
                lblGradeEdit.Visible = False

                'QTY
                lblQty.Visible = isEditMode
                txtQtyEdit.Visible = Not isEditMode

                'Unit
                tblUnit.Visible = Not isEditMode
                lblUnit.Visible = isEditMode

                'Tooling
                txtMaleEdit.ReadOnly = True
                txtFemaleEdit.ReadOnly = True

                lblMale.Visible = Not isEditMode
                tblToolingMale.Visible = isEditMode

                lblFemale.Visible = Not isEditMode
                tblToolingFemale.Visible = isEditMode


                'Chamber
                txtSChamberEdit.ReadOnly = True
                tblSChamber.Visible = isEditMode
                lblSChamber.Visible = Not isEditMode

                'MC
                txtMcEdit.ReadOnly = True
                txtMcEdit.Visible = isEditMode
                lblMc.Visible = Not isEditMode

                'CAV
                txtCavEdit.ReadOnly = True
                txtCavEdit.Visible = Not isEditMode
                lblCav.Visible = isEditMode

                'CT
                txtCtEdit.Visible = Not isEditMode
                lblCt.Visible = isEditMode

            Case "P2"
                'QTY
                lblQty.Visible = Not isEditMode
                txtQtyEdit.Visible = isEditMode

                'Unit
                tblUnit.Visible = isEditMode
                lblUnit.Visible = Not isEditMode

                'Tooling
                txtMaleEdit.ReadOnly = True
                txtFemaleEdit.ReadOnly = True

                lblMale.Visible = Not isEditMode
                tblToolingMale.Visible = isEditMode

                lblFemale.Visible = Not isEditMode
                tblToolingFemale.Visible = isEditMode


                'Chamber
                txtSChamberEdit.ReadOnly = True
                tblSChamber.Visible = isEditMode
                lblSChamber.Visible = Not isEditMode

                'MC
                txtMcEdit.ReadOnly = True
                txtMcEdit.Visible = isEditMode
                lblMc.Visible = Not isEditMode

                'CAV
                txtCavEdit.ReadOnly = True
                txtCavEdit.Visible = Not isEditMode
                lblCav.Visible = isEditMode

                'CT
                txtCtEdit.Visible = Not isEditMode
                lblCt.Visible = isEditMode

            Case "P3"
                'Material
                tblEditCode.Visible = Not isEditMode
                lblNameEdit.Visible = isEditMode
                lblGradeEdit.Visible = isEditMode

                'QTY
                lblQty.Visible = isEditMode
                txtQtyEdit.Visible = Not isEditMode

                'Unit
                tblUnit.Visible = Not isEditMode
                lblUnit.Visible = isEditMode

                'Tooling
                txtMaleEdit.ReadOnly = True
                txtFemaleEdit.ReadOnly = True

                lblMale.Visible = isEditMode
                tblToolingMale.Visible = Not isEditMode

                lblFemale.Visible = isEditMode
                tblToolingFemale.Visible = Not isEditMode


                'Chamber
                txtSChamberEdit.ReadOnly = True
                tblSChamber.Visible = Not isEditMode
                lblSChamber.Visible = isEditMode

                'MC
                txtMcEdit.ReadOnly = True
                tblMC.Visible = Not isEditMode
                lblMc.Visible = isEditMode

                'CAV
                txtCavEdit.ReadOnly = True
                txtCavEdit.Visible = Not isEditMode
                lblCav.Visible = isEditMode

                'CT
                txtCtEdit.Visible = Not isEditMode
                lblCt.Visible = isEditMode

            Case "P4"
                'Material
                tblEditCode.Visible = False
                lblNameEdit.Visible = False
                lblGradeEdit.Visible = False

                'QTY
                txtQtyEdit.Visible = False

                'Unit
                tblUnit.Visible = False

                'Tooling Male
                tblToolingMale.Visible = False

                'Tooling Female
                tblToolingFemale.Visible = False

                'S Chamber
                tblSChamber.Visible = False

                'MC
                tblMC.Visible = False

                'CAV
                txtCavEdit.ReadOnly = True

                'CT
                txtCtEdit.ReadOnly = True

                'Total Time
                txtTotalTimeEdit.ReadOnly = True

            Case "P5"
                'Material
                tblEditCode.Visible = False
                lblNameEdit.Visible = False
                lblGradeEdit.Visible = False

                'QTY
                txtQtyEdit.Visible = False

                'Unit
                tblUnit.Visible = False

                'CT
                txtCtEdit.Visible = False
        End Select
    End Sub

#Region "Add Action (Footer Action)"

    Protected Sub AddNewProductionPlan(grvDataRow As GridViewRow)
        Try
            'Dim grvDataRow As GridViewRow = DirectCast(sender, Control).NamingContainer

            Dim cCounter As New ClsCounter

            strErrorMessage = ""

            'If (gvData.Rows.Count <= 0) Then
            '    strErrorMessage = "Please Input The Data First.<br />"
            'End If


#Region "Inisialisasi Control (ambil dari gridview)"

            Dim prodPlanProcess As String = CType(grvDataRow.FindControl("ddlProcessAdd"), DropDownList).SelectedValue

            Dim soNo As String = CType(grvDataRow.FindControl("txtSalesOrderNoAdd"), TextBox).Text
            Dim pkSoId As Integer =
                    If(soNo = "", 0, CType(CType(grvDataRow.FindControl("hfPkSOId"), HiddenField).Value, Integer))

            Dim custCode As String = CType(grvDataRow.FindControl("hfCustomerAddCode"), HiddenField).Value

            Dim itemCode As String = CType(grvDataRow.FindControl("hfItemParentCode"), HiddenField).Value
            Dim itemParent As MsItemParent = ItemRepository.GetItemParentByItemCode(itemCode)

            Dim itemCategory As New MsItemCategory
            If (Not itemParent Is Nothing) Then
                itemCategory = ItemRepository.GetItemCategoryById(itemParent.Fk_MsItemCategory)
            End If

            Dim StockSO As String = CType(grvDataRow.FindControl("lblStockSO"), Label).Text
            Dim StockWH As String = CType(grvDataRow.FindControl("lblStockWH"), Label).Text
            Dim StockWP As String = CType(grvDataRow.FindControl("lblStockWP"), Label).Text

            Dim materialCode As String = CType(grvDataRow.FindControl("txtMaterialCodeAdd"), TextBox).Text
            Dim materialName As String = CType(grvDataRow.FindControl("lblMaterialNameAdd"), Label).Text
            Dim materialGrade As String = CType(grvDataRow.FindControl("lblGradeAdd"), Label).Text

            Dim qtyadd As TextBox = CType(grvDataRow.FindControl("txtQtyAdd"), TextBox)
            Dim qty As Integer = If(qtyadd.Text = "", 0, CType(qtyadd.Text, Integer))

            Dim soDetail As TrSalesOrderDetail =
                    If(pkSoId = 0, Nothing, SalesOrderRepository.GetSalesOrderDetailById(pkSoId))
            Dim msUom As MsUom = If(soDetail Is Nothing, Nothing, UomRepository.GetMsUomById(soDetail.Fk_MsUOM))

            Dim hfToolingIdMale As HiddenField = CType(grvDataRow.FindControl("hfToolingIdMale"), HiddenField)
            Dim toolingMale As Long = If(hfToolingIdMale.Value = "", 0, hfToolingIdMale.Value)

            Dim hfToolingIdFemale As HiddenField = grvDataRow.FindControl("hfToolingIdFemale")
            Dim toolingFemale As Long = If(hfToolingIdFemale.Value = "", 0, hfToolingIdFemale.Value)

            Dim hfChamberId As HiddenField = CType(grvDataRow.FindControl("hfChamberId"), HiddenField)
            Dim sChamber As String = If(hfChamberId.Value = "", 0, hfChamberId.Value)

            Dim mc As String = CType(grvDataRow.FindControl("txtMcAdd"), TextBox).Text
            Dim hfMCId As HiddenField = CType(grvDataRow.FindControl("hfMCId"), HiddenField)
            Dim machineId As Integer = If(hfMCId.Value = "", 0, hfMCId.Value)

            Dim cav As String = CType(grvDataRow.FindControl("txtCavAdd"), TextBox).Text

            Dim ct As String = CType(grvDataRow.FindControl("txtCtAdd"), TextBox).Text

            Dim txtStartDateAdd As TextBox = CType(grvDataRow.FindControl("txtStartDateAdd"), TextBox)
            Dim txtStartTimeAdd As TextBox = CType(grvDataRow.FindControl("txtStartTimeAdd"), TextBox)

            If txtStartDateAdd.Text = "" Then
                txtStartDateAdd.Text = Date.Now
                txtStartTimeAdd.Text = Date.Now
            End If



            Dim startDate As DateTime = CType(txtStartDateAdd.Text, DateTime)
            Dim startTime As DateTime = CType(txtStartTimeAdd.Text, DateTime)
            Dim prodStartDate As DateTime = New DateTime(startDate.Year, startDate.Month, startDate.Day, startTime.Hour,
                                                         startTime.Minute, startTime.Second)

            Dim txtFinishDateAdd As TextBox = CType(grvDataRow.FindControl("txtFinishDateAdd"), TextBox)
            Dim txtFinishTimeAdd As TextBox = CType(grvDataRow.FindControl("txtFinishTimeAdd"), TextBox)

            If txtFinishDateAdd.Text = "" Then
                txtFinishDateAdd.Text = Date.Now
                txtFinishTimeAdd.Text = Date.Now
            End If

            Dim finishDate As DateTime = CType(txtFinishDateAdd.Text, DateTime)
            Dim finishTime As DateTime = CType(txtFinishTimeAdd.Text, DateTime)
            Dim prodFinishDate As DateTime = New DateTime(finishDate.Year, finishDate.Month, finishDate.Day,
                                                          finishTime.Hour, finishTime.Minute, finishTime.Second)
            Dim iTotalTime As String = CType(grvDataRow.FindControl("txtTotalTimeAdd"), TextBox).Text
            If iTotalTime = "" Then
                iTotalTime = "0"
            End If
            Dim totalTime As String = CType(iTotalTime, String)
            'Dim totalTime As Integer = CType(iTotalTime, Integer)
            'Dim totalTime As Integer = CType(CType(grvDataRow.FindControl("txtTotalTimeAdd"), TextBox).Text, Integer)

            Dim ddeliveryDate As String = CType(grvDataRow.FindControl("txtDeliveryDateAdd"), TextBox).Text

            If ddeliveryDate = "" Then
                ddeliveryDate = "1900-01-01"
                'Else
                '    ddeliveryDate = Format(ddeliveryDate.ToString, "yyyy-mm-dd")
            End If

            Dim deliveryDate As DateTime = CType(ddeliveryDate, DateTime)
            'Dim deliveryDate As DateTime = CType(CType(grvDataRow.FindControl("txtDeliveryDateAdd"), TextBox).Text,
            '                                     DateTime)

            Dim remarks As String = CType(grvDataRow.FindControl("txtRemarkAdd"), TextBox).Text

#End Region

#Region "Save mechanism"

            'If prodPlanProcess = "P1" Then
            '    If String.IsNullOrEmpty(soNo) Then
            '        strErrorMessage += "SO Code Must Be Selected.<br />"
            '    End If
            'ElseIf prodPlanProcess = "P2" And prodPlanType = "EPS" Then
            '    If String.IsNullOrEmpty(soNo) Then
            '        strErrorMessage += "SO Code Must Be Selected.<br />"
            '    End If
            'Else
            '    'If String.IsNullOrEmpty(txtWOCode.Text) Then
            '    '    strErrorMessage += "Work Order Code Must Be Selected.<br />"
            '    'End If
            'End If

            If Not prodPlanProcess = "P4" Then
                If (soNo = "") Then
                    strErrorMessage = "Please Input The Data First.<br />"
                End If
            End If


            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            If Not prodPlanProcess = "P4" Then
                If toolingMale = 0 Then
                    strErrorMessage += "Tooling Male Must Be Selected.<br />"
                End If
            End If

            If Not prodPlanProcess = "P4" Then
                If sChamber = 0 Then
                    strErrorMessage += "Chamber Must Be Selected.<br />"
                End If
            End If



            If Not prodPlanProcess = "P4" Then
                If sChamber = 0 Then
                    strErrorMessage += "Chamber Must Be Selected.<br />"
                End If
            End If



            'If hfMachine.Value = 0 Then
            '    strErrorMessage += "Machine Must Be Selected.<br />"
            'End If

            If CDate(startDate) > CDate(deliveryDate) Then
                strErrorMessage += "Production Plan Start Date Cannot be greater than Delivery Date.<br />"
            End If

            If CDate(finishTime) > CDate(deliveryDate) Then
                strErrorMessage += "Production Plan End Date Cannot be greater than Delivery Date.<br />"
            End If

            'Validasi Quantity P1
            'If prodPlanProcess = "P1" Then
            '    If CInt(lblQuantityMaxSO.Text) < CInt(txtQuantity.Text) Then
            '        strErrorMessage += "Quantity must not be greater than the Maximum SO Quantity.<br />"
            '    End If
            'End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim strCodePlanCode As String

            If Session("Plant") = "Bitung" Then
                cCounter.ModuleCounter = "Production Plan"
                cCounter.FkPlant = "1"
            ElseIf Session("Plant") = "Karawang" Then
                cCounter.ModuleCounter = "Production Plan"
                cCounter.FkPlant = "2"
            Else
                'Kasih default module = 1
                cCounter.ModuleCounter = "Production Plan"
                cCounter.FkPlant = "1"
            End If

            If cCounter.RunningNumber(strErrorMessage) Then
                strCodePlanCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If



            Dim repoItem = New ItemRepository

            Dim trProdPlan As New TrProductionPlan
            With trProdPlan
                .ProductionPlanCode = strCodePlanCode
                .ProductionPlanDate = DateTime.Now
                .Fk_MsPlant = If(Session("Plant") = "Bitung", 1, 2)
                .ProductionPlanType = If(itemCategory.ItemCategoryName = "", "", itemCategory.ItemCategoryName)
                .ProductionPlanProcess = prodPlanProcess
                .Fk_TrSalesOrder = pkSoId

                'Work Order
                'sesuai UI terakhir, WO akan dikosongkan terlebih dahulu
                .WorkOrderCode = ""

                .Fk_MsCustomer = If(custCode = "", 0, CustomerRepository.GetCustomerIdByCustomerCode(custCode))
                .Fk_MsItem = If(itemCode = "", 0, repoItem.GetItemParentIdByItemCode(itemCode))
                If materialCode = "" Then
                    .Fk_MsMaterial = 0
                Else
                    .Fk_MsMaterial = MaterialRepository.GetMaterialIdByMaterialCode(materialCode)
                End If
                .Stock = 0

                If prodPlanProcess = "P1" Then
                    .Quantity = qty       'TODO: sepertinya Qty + 10% Qty SO
                Else
                    .Quantity = qty
                End If

                If prodPlanProcess = "P2" Then
                    .StockSO = StockSO  'TODO: sepertinya Qty + 10% Qty SO
                    .StockWH = StockWH
                    .StockWP = StockWP
                Else
                    .StockSO = 0
                    .StockWH = 0
                    .StockWP = 0
                End If

                'UOM
                If (Not msUom Is Nothing) Then
                    .Fk_UomQuantity = msUom.pk_MsUoM
                Else
                    .Fk_UomQuantity = 0
                End If

                .Fk_MsMaleTooling = toolingMale         'ToolingRepository.GetToolingIdByToolingName(toolingMale)
                .Fk_MsFemaleTooling = toolingFemale     'ToolingRepository.GetToolingIdByToolingName(toolingFemale)

                .Fk_MsSteamChamber = CType(sChamber, Long)
                .Fk_MsMachine = Int32.Parse(If(machineId = 0, 0, machineId))
                .Cavity = If(cav = "", 0, cav)
                .CycleTime = If(ct = "", 0, ct)
                .ProdPlanStartDateTime = prodStartDate
                .ProdPlanFinishDateTime = prodFinishDate
                .TotalTime = totalTime
                .DeliveryDate = deliveryDate
                .Remarks = remarks

                .Fk_CreatorUser = Session("UserPK")
                .CreatorDate = Date.Now
            End With

            Dim resultPlan As Integer = ProductionPlanRepository.CheckConflicted(trProdPlan, strErrorMessage)

            If strErrorMessage = "" Then
                If resultPlan <= 0 Then
                    Dim resultPlanProcess As Integer = ProductionPlanRepository.CheckProdPlan(trProdPlan, strErrorMessage)
                    If resultPlanProcess <= 0 Then
                        If ProductionPlanRepository.CreateProductionPlan(trProdPlan, strErrorMessage) Then

                            'Running Number untuk Production Plan
                            ProductionPlanRepository.UpdateProductionPlanCounter(Session("Plant"))

                            ''Running Number untuk WO
                            'If prodPlanProcess = "P1" Then
                            '    ProductionPlanRepository.UpdateWorkingOrderCounter(Session("Plant"))
                            'End If

                            Dim cAuditTrail As New ClsMasterProduction
                            cAuditTrail.TypePlan = "Create New"
                            cAuditTrail.PICByPlan = Session("UserPK")
                            cAuditTrail.PICDatePlan = Date.Now
                            cAuditTrail.PagePlan = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                            cAuditTrail.DescriptionPlan = "Create New Page " &
                                                          Path.GetFileName(Request.PhysicalPath).Split("_")(0) &
                                                          " With Reference Code " & trProdPlan.ProductionPlanCode
                            If Not cAuditTrail.CreateActionTrailProductionPlan(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If
                            Response.Redirect("ProductionPlan_View.aspx")
                        Else
                            Throw New Exception(strErrorMessage)
                        End If

                    Else
                        Throw New Exception("Production Plan Conflicted.")

                    End If
                Else
                    Throw New Exception("Production Plan Start Date or Finish Date and Machine Conflicted.")

                End If
            Else
                Throw New Exception(strErrorMessage)
            End If
#End Region

        Catch ex As Exception
            ApplicationLogger.Error("Add new Production Plan", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Private Sub save_ProPlan()
        Try


            Dim repoTrProdPlan As New ProductionPlanRepository()
            repoTrProdPlan.CreateTrProductionPlan(strErrorMessage)

            If (strErrorMessage <> "") Then
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            ApplicationLogger.Error("Add TrProduction Plan", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub

    Private Sub save_WO()


        Dim cCounter As New ClsCounter
        'Add By Firman
        'Dim strWorkOrderCode As String
        Try
            If Session("Plant") = "Bitung" Then
                cCounter.ModuleCounter = "Work Order"
                cCounter.FkPlant = "1"
            ElseIf Session("Plant") = "Karawang" Then
                cCounter.ModuleCounter = "Work Order"
                cCounter.FkPlant = "2"
            Else
                'Kasih default module = 1
                cCounter.ModuleCounter = "Work Order"
                cCounter.FkPlant = "1"
            End If

            'If cCounter.RunningNumberWO(strErrorMessage) Then
            '    strWorkOrderCode = cCounter.Result
            'Else
            '    Throw New Exception(strErrorMessage)
            'End If


            Dim workOrderRepo As New WorkOrderRepository()
            workOrderRepo.Insert_WorkOrder(cCounter.FkPlant, strErrorMessage)


            If (strErrorMessage <> "") Then
                Throw New Exception(strErrorMessage)
            End If


        Catch ex As Exception
            ApplicationLogger.Error("Add new Work Order", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try







    End Sub
    'Reset all field di footer
    Protected Sub ddlProcessAdd_OnSelectedIndexChanged(sender As Object, e As EventArgs)
        Dim grvDataRow As GridViewRow = gvData.FooterRow

        Try

            'Sales Order
            Dim txtSalesOrder As TextBox = grvDataRow.FindControl("txtSalesOrderNoAdd")
            txtSalesOrder.Text = String.Empty
            CType(grvDataRow.FindControl("hfPkSOId"), HiddenField).Value = Nothing

            Dim btnSalesOrderNoAdd As Button = grvDataRow.FindControl("btnSalesOrderNoAdd")
            txtSalesOrder.Visible = True
            btnSalesOrderNoAdd.Visible = True

            'customer
            Dim txtCustomerAdd As TextBox = grvDataRow.FindControl("txtCustomerAdd")
            txtCustomerAdd.Text = String.Empty
            txtCustomerAdd.Visible = False
            CType(grvDataRow.FindControl("hfCustomerAddCode"), HiddenField).Value = Nothing

            'Item Name
            Dim txtItemParentNameAdd As TextBox = grvDataRow.FindControl("txtItemParentNameAdd")
            txtItemParentNameAdd.Text = String.Empty
            txtItemParentNameAdd.Visible = False
            CType(grvDataRow.FindControl("hfItemParentCode"), HiddenField).Value = Nothing

            'Material
            CType(grvDataRow.FindControl("txtMaterialCodeAdd"), TextBox).Text = String.Empty
            CType(grvDataRow.FindControl("lblMaterialNameAdd"), Label).Text = String.Empty
            CType(grvDataRow.FindControl("lblGradeAdd"), Label).Text = String.Empty

            'Quantity
            Dim txtQtyAdd As TextBox = grvDataRow.FindControl("txtQtyAdd")
            txtQtyAdd.Text = String.Empty
            txtQtyAdd.Visible = False

            'Tooling Male
            Dim txtMaleAdd As TextBox = grvDataRow.FindControl("txtMaleAdd")
            txtMaleAdd.Text = String.Empty
            txtMaleAdd.Visible = False

            CType(grvDataRow.FindControl("hfToolingIdMale"), HiddenField).Value = Nothing
            Dim btnMaleAdd As Button = grvDataRow.FindControl("btnMaleAdd")
            btnMaleAdd.Visible = False

            'Tooling Female
            Dim txtFemaleAdd As TextBox = grvDataRow.FindControl("txtFemaleAdd")
            txtFemaleAdd.Text = String.Empty
            txtFemaleAdd.Visible = False

            CType(grvDataRow.FindControl("hfToolingIdFemale"), HiddenField).Value = Nothing
            Dim btnFemaleAdd As Button = grvDataRow.FindControl("btnFemaleAdd")
            btnFemaleAdd.Visible = False

            'Chamber
            Dim txtSChamberAdd As TextBox = grvDataRow.FindControl("txtSChamberAdd")
            txtSChamberAdd.Text = String.Empty
            txtSChamberAdd.Visible = False

            CType(grvDataRow.FindControl("hfChamberId"), HiddenField).Value = Nothing
            Dim btnSChamberAdd As Button = grvDataRow.FindControl("btnSChamberAdd")
            btnSChamberAdd.Visible = False

            'M/C
            Dim txtMcAdd As TextBox = grvDataRow.FindControl("txtMcAdd")
            txtMcAdd.Text = String.Empty
            txtMcAdd.Visible = False

            CType(grvDataRow.FindControl("hfMCId"), HiddenField).Value = Nothing
            Dim btnMCAdd As Button = grvDataRow.FindControl("btnMCAdd")
            btnMCAdd.Visible = False

            'CAV
            Dim txtCavAdd As TextBox = grvDataRow.FindControl("txtCavAdd")
            txtCavAdd.Text = String.Empty
            txtCavAdd.Visible = False

            'C/T
            Dim txtCtAdd As TextBox = grvDataRow.FindControl("txtCtAdd")
            txtCtAdd.Text = String.Empty
            txtCtAdd.Visible = False

            'Start Date and Start Time
            Dim txtStartDateAdd As TextBox = CType(grvDataRow.FindControl("txtStartDateAdd"), TextBox)
            Dim txtStartTimeAdd As TextBox = CType(grvDataRow.FindControl("txtStartTimeAdd"), TextBox)

            txtStartDateAdd.Text = String.Empty
            txtStartDateAdd.Visible = False
            txtStartTimeAdd.Text = String.Empty
            txtStartTimeAdd.Visible = False

            'Finish Date and Time
            Dim txtFinishDateAdd As TextBox = CType(grvDataRow.FindControl("txtFinishDateAdd"), TextBox)
            Dim txtFinishTimeAdd As TextBox = CType(grvDataRow.FindControl("txtFinishTimeAdd"), TextBox)

            txtFinishDateAdd.Text = String.Empty
            txtFinishDateAdd.Visible = False
            txtFinishTimeAdd.Text = String.Empty
            txtFinishTimeAdd.Visible = False

            'Total Time
            Dim txtTotalTimeAdd As TextBox = grvDataRow.FindControl("txtTotalTimeAdd")
            txtTotalTimeAdd.Text = String.Empty
            txtTotalTimeAdd.Visible = False

            'Delivery Date
            Dim txtDeliveryDateAdd As TextBox = grvDataRow.FindControl("txtDeliveryDateAdd")
            txtDeliveryDateAdd.Text = String.Empty
            txtDeliveryDateAdd.Visible = False

            'Remarks
            Dim txtRemarkAdd As TextBox = grvDataRow.FindControl("txtRemarkAdd")
            txtRemarkAdd.Text = String.Empty
            txtRemarkAdd.Visible = False

            Dim ddlProcess As DropDownList = CType(sender, DropDownList)
            If ddlProcess.SelectedValue = "P4" Then
                txtSalesOrder.Visible = False
                btnSalesOrderNoAdd.Visible = False

                txtStartDateAdd.Text = String.Empty
                txtStartDateAdd.Visible = True
                txtStartTimeAdd.Text = String.Empty
                txtStartTimeAdd.Visible = True

                txtFinishDateAdd.Text = String.Empty
                txtFinishDateAdd.Visible = True
                txtFinishTimeAdd.Text = String.Empty
                txtFinishTimeAdd.Visible = True

                txtTotalTimeAdd.Text = String.Empty
                txtTotalTimeAdd.Visible = True

                txtDeliveryDateAdd.Text = String.Empty
                txtDeliveryDateAdd.Visible = True

                txtRemarkAdd.Text = String.Empty
                txtRemarkAdd.Visible = True
            End If

        Catch ex As Exception
            ApplicationLogger.Error("ddlProcessAdd_OnSelectedIndexChanged", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

#End Region

#End Region

#Region "Search SO Code PPIC Data Popup"

    Private Sub BindSOCodePPICData(sortColumn As String, sortOrder As String, searchValue As String)
        Try
            Dim soProdPlanModel As New SoPpicSearchCriteria
            With soProdPlanModel
                .SortOrder = sortOrder
                .SortColumn = sortColumn
                .SearchValue = searchValue
            End With

            Dim prodPlanRepository As New ProductionPlanRepository

            Dim salesOrderList As New List(Of SalesOrderPPICModelGV)
            salesOrderList = prodPlanRepository.RetrieveSalesOrderAll(soProdPlanModel, strErrorMessage)
            If salesOrderList.Count > 0 Then

                gvSOCodePPIC.DataSource = salesOrderList
                gvSOCodePPIC.PageSize = 10
                gvSOCodePPIC.DataBind()

                Session("PopSalesOrderPPIC.dtData") = salesOrderList
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            ApplicationLogger.Error("BindSOCodePPICData", ex)
            Throw
        End Try
    End Sub

    Private Sub btnSearchSOCode_Click(sender As Object, e As EventArgs) Handles btnSearchSOCode.Click
        Try

            Session("PopSalesOrderPPIC.SearchValue") = ddlSearchBy.SelectedValue & "|" & txtSearchBy.Text.Trim()

            BindSOCodePPICData(Session("PopSalesOrderPPIC.SortColumn"), Session("PopSalesOrderPPIC.SortDirection"),
                               Session("PopSalesOrderPPIC.SearchValue"))

            mpeSOCode.Show()
        Catch ex As Exception
            ApplicationLogger.Error("btnSearchSOCode_Click", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub ddlSearchBy_OnSelectedIndexChanged(sender As Object, e As EventArgs)
        Try
            mpeSOCode.Show()
            txtSearchBy.Text = ""
        Catch ex As Exception
            ApplicationLogger.Error("ddlSearchBy_OnSelectedIndexChanged", ex)
        End Try
    End Sub

    Private Sub gvSOCodePPIC_PageIndexChanging(ByVal sender As Object,
                                               ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) _
        Handles gvSOCodePPIC.PageIndexChanging

        gvSOCodePPIC.PageIndex = e.NewPageIndex
        gvSOCodePPIC.DataSource = Session("PopSalesOrderPPIC.dtData")
        gvSOCodePPIC.DataBind()

        mpeSOCode.Show()
    End Sub

    Protected Sub gvSOCodePPIC_Sorting(ByVal sender As Object,
                                       ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) _
        Handles gvSOCodePPIC.Sorting
        Try
            If String.Compare(Session("PopSalesOrderPPIC.SortColumn"), e.SortExpression) = 0 Then
                If Session("PopSalesOrderPPIC.SortDirection") = "ASC" Then _
                    Session("PopSalesOrderPPIC.SortDirection") = "DESC" Else _
                    Session("PopSalesOrderPPIC.SortDirection") = "ASC"
            End If
            Session("PopSalesOrderPPIC.SortColumn") = e.SortExpression

            BindSOCodePPICData(Session("PopSalesOrderPPIC.SortColumn"), Session("PopSalesOrderPPIC.SortDirection"),
                               Session("PopSalesOrderPPIC.SearchValue"))

            mpeSOCode.Show()
        Catch ex As Exception
            ApplicationLogger.Error("gvSOCodePPIC_Sorting", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Private Sub gvSOCodePPIC_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) _
        Handles gvSOCodePPIC.SelectedIndexChanged
        Try


            'Get Production Plan For next process (not for P1)
            Dim prodPlan As New TrProductionPlan
            Dim msToolingHeader As MsToolingHeader
            'Get Data from gvSOCodePPIC
            Dim salesCode As GridViewRow = gvSOCodePPIC.SelectedRow

            'Dim salesOrderList As New List(Of SalesOrderPPICModel)
            'salesOrderList = prodPlanRepository.RetrieveSalesOrderAll(soProdPlanModel, strErrorMessage)

            '----Sales Order Field----
            Dim txtSalesOrderNoAdd As TextBox = gvData.FooterRow.FindControl("txtSalesOrderNoAdd")
            txtSalesOrderNoAdd.Text = salesCode.Cells(0).Text

            Dim hfPkSOId As HiddenField = gvData.FooterRow.FindControl("hfPkSOId")
            hfPkSOId.Value = New SalesOrderRepository().GetSalesOrderHeaderBySOCode(salesCode.Cells(0).Text).PK_TrSalesOrderHeader
            '----Sales Order Field----


            '----Customer----
            Dim txtCustomerAdd As TextBox = gvData.FooterRow.FindControl("txtCustomerAdd")
            txtCustomerAdd.Visible = True
            txtCustomerAdd.Text = salesCode.Cells(2).Text

            Dim hfCustomerAddCode As HiddenField = gvData.FooterRow.FindControl("hfCustomerAddCode")
            hfCustomerAddCode.Value = salesCode.Cells(1).Text
            '----Customer----

            'Material
            Dim txtMaterialCodeAdd As TextBox = gvData.FooterRow.FindControl("txtMaterialCodeAdd")
            Dim lblMaterialCodeAdd As TextBox = gvData.FooterRow.FindControl("lblMaterialCodeAdd")
            Dim lblMaterialNameAdd As Label = gvData.FooterRow.FindControl("lblMaterialNameAdd")
            Dim lblGradeAdd As Label = gvData.FooterRow.FindControl("lblGradeAdd")

            Dim txtQtyAdd As TextBox = gvData.FooterRow.FindControl("txtQtyAdd")
            Dim txtUnitAdd As TextBox = gvData.FooterRow.FindControl("txtUnitAdd")
            Dim txtCtAdd As TextBox = gvData.FooterRow.FindControl("txtCtAdd")

            '----Item Parent----
            Dim txtItemParentNameAdd As TextBox = gvData.FooterRow.FindControl("txtItemParentNameAdd")
            txtItemParentNameAdd.Visible = True
            Dim hfItemParentCode As HiddenField = gvData.FooterRow.FindControl("hfItemParentCode")
            '----End Item Parent


            '----Stock 
            Dim prodPlanRepository As New ProductionPlanRepository
            Dim txtStockSO As Label = gvData.FooterRow.FindControl("lblStockSO")

            Dim txtStockWP As Label = gvData.FooterRow.FindControl("lblStockWP")

            Dim txtStockWH As Label = gvData.FooterRow.FindControl("lblStockWH")


            '----Tooling----
            Dim hfToolingIdMale As HiddenField = gvData.FooterRow.FindControl("hfToolingIdMale")
            Dim txtMaleAdd As TextBox = gvData.FooterRow.FindControl("txtMaleAdd")
            Dim btnMaleAdd As Button = gvData.FooterRow.FindControl("btnMaleAdd")

            Dim hfToolingIdFemale As HiddenField = gvData.FooterRow.FindControl("hfToolingIdFemale")
            Dim txtFemaleAdd As TextBox = gvData.FooterRow.FindControl("txtFemaleAdd")
            Dim btnFemaleAdd As Button = gvData.FooterRow.FindControl("btnFemaleAdd")

            Dim lblToolingHeaderId As Label = salesCode.Cells(11).FindControl("lblToolingHeaderId")

            Dim hfLengthTooling As HiddenField = gvData.FooterRow.FindControl("hfLengthTooling")
            Dim hfWidthTooling As HiddenField = gvData.FooterRow.FindControl("hfWidthTooling")
            Dim hfHeigthTooling As HiddenField = gvData.FooterRow.FindControl("hfHeigthTooling")
            '----End Tooling

            '----Chamber----
            Dim txtSChamberAdd As TextBox = gvData.FooterRow.FindControl("txtSChamberAdd")
            Dim btnSChamberAdd As Button = gvData.FooterRow.FindControl("btnSChamberAdd")
            Dim hfChamberId As HiddenField = gvData.FooterRow.FindControl("hfChamberId")
            '----End Chamber----

            '----Machine Code----
            Dim txtMcAdd As TextBox = gvData.FooterRow.FindControl("txtMcAdd")
            Dim btnMCAdd As Button = gvData.FooterRow.FindControl("btnMCAdd")
            Dim hfMCId As HiddenField = gvData.FooterRow.FindControl("hfMCId")
            '----End Machine Code----

            '----StartDate----
            Dim txtStartDateAdd As TextBox = gvData.FooterRow.FindControl("txtStartDateAdd")
            Dim txtStartTimeAdd As TextBox = gvData.FooterRow.FindControl("txtStartTimeAdd")
            '----End StartDate----

            '----FinishDate----
            Dim txtFinishDateAdd As TextBox = gvData.FooterRow.FindControl("txtFinishDateAdd")
            Dim txtFinishTimeAdd As TextBox = gvData.FooterRow.FindControl("txtFinishTimeAdd")
            '----End FinishDate----

            '----Total Time----
            Dim txtTotalTimeAdd As TextBox = gvData.FooterRow.FindControl("txtTotalTimeAdd")
            '----End Total Time----

            '----Cavity----
            Dim txtCavAdd As TextBox = gvData.FooterRow.FindControl("txtCavAdd")
            '----End Cavity----



            '----Delivery Date
            Dim txtDeliveryDateAdd As TextBox = gvData.FooterRow.FindControl("txtDeliveryDateAdd")
            txtDeliveryDateAdd.Text = salesCode.Cells(10).Text
            '----End Delivery Date

            '---Remarks
            Dim txtRemarkAdd As TextBox = gvData.FooterRow.FindControl("txtRemarkAdd")
            txtRemarkAdd.Visible = True
            '---Remarks

            Dim process As String = Session("gvData.ddlProcessAdd")


            Select Case process
                Case "P1"
                    hfItemParentCode.Value = salesCode.Cells(3).Text
                    txtItemParentNameAdd.Text = salesCode.Cells(4).Text

                    Dim codeItem As String = hfItemParentCode.Value.ToString

                    Dim toolingMale As MsToolingHeader = ToolingRepository.GetToolingHeaderByIdMale(codeItem)

                    hfToolingIdMale.Value = toolingMale.Pk_MsToolingHeader
                    txtMaleAdd.Text = toolingMale.ToolingName

                    Dim toolingHeader As MsToolingHeader = ToolingRepository.GetToolingHeaderById(CType(toolingMale.Pk_MsToolingHeader,
                                                                                                Long))

                    Dim toolingFemale As MsToolingHeader = ToolingRepository.GetToolingHeaderByIdFemale(codeItem)

                    hfToolingIdFemale.Value = toolingFemale.Pk_MsToolingHeader
                    txtFemaleAdd.Text = toolingFemale.ToolingName



                    'If (toolingHeader.ToolingGender = "Male") Then
                    '    hfToolingIdMale.Value = toolingHeader.Pk_MsToolingHeader
                    '    txtMaleAdd.Text = toolingHeader.ToolingName
                    'Else
                    '    hfToolingIdFemale.Value = toolingHeader.Pk_MsToolingHeader
                    '    txtFemaleAdd.Text = toolingHeader.ToolingName
                    'End If

                    hfLengthTooling.Value = toolingHeader.DimensionLength
                    hfWidthTooling.Value = toolingHeader.DimensionWidth
                    hfHeigthTooling.Value = toolingHeader.DimensionHeight

                    txtMaleAdd.Visible = True
                    txtFemaleAdd.Visible = True
                    btnMaleAdd.Visible = True
                    btnFemaleAdd.Visible = True
                    txtMaleAdd.ReadOnly = True
                    txtFemaleAdd.ReadOnly = True

                    '----Date handler----
                    Dim dtStart As DateTime = DateTime.Now

                    txtStartDateAdd.Visible = True
                    txtStartDateAdd.Text = dtStart.ToString("dd-MMM-yyyy")

                    txtStartTimeAdd.Visible = True
                    txtStartTimeAdd.Text = dtStart.ToString("HH:mm:ss")

                    Dim dtEnd As DateTime = DateAdd(DateInterval.Hour, 1, dtStart)

                    txtFinishDateAdd.Visible = True
                    txtFinishDateAdd.Text = dtEnd.ToString("dd-MMM-yyyy")

                    txtFinishTimeAdd.Visible = True
                    txtFinishTimeAdd.Text = ""


                    'Dim iTotalHours As Integer = CalculateDailyHours(dtStart, dtEnd)

                    txtTotalTimeAdd.Visible = True
                    'txtTotalTimeAdd.Text = iTotalHours
                    '----End Date handler----

                    '----Cavity----
                    txtCavAdd.Visible = True
                    txtCavAdd.Text = toolingHeader.Cavity
                    txtCavAdd.ReadOnly = True

                    '----Chamber----
                    txtSChamberAdd.Visible = True
                    txtSChamberAdd.ReadOnly = True
                    btnSChamberAdd.Visible = True

                    '----Machine Code
                    txtMcAdd.Visible = True
                    btnMCAdd.Visible = True
                    txtMcAdd.ReadOnly = True

                    '----Delivery Date
                    txtDeliveryDateAdd.Visible = True
                    txtDeliveryDateAdd.Text = salesCode.Cells(10).Text
                    txtDeliveryDateAdd.ReadOnly = True
                    '----Hide Control----
                    txtMaterialCodeAdd.Visible = False
                    txtQtyAdd.Visible = False
                    txtUnitAdd.Visible = False
                    txtCtAdd.Visible = False

                    Dim productionRepo As New ProductionPlanRepository
                    Dim prodPlanProcess As String = CType(gvData.FooterRow.FindControl("ddlProcessAdd"), DropDownList).SelectedValue

                    'Dim AmPm As String = DateTime.ParseExact(txtStartTimeAdd.Text, "hh:mm:ss tt", CultureInfo.InvariantCulture).ToString("hh:mm:ss tt").Substring(9, 2)

                    Dim ReturnCalcutale As String = productionRepo.CalculateTimePPIC(prodPlanProcess, 0, 0, 0, txtStartDateAdd.Text, txtStartTimeAdd.Text, "", "", "", False)

                    'AmPm = AmPm.Substring(9, 2)
                    txtFinishDateAdd.Text = txtStartDateAdd.Text

                    If (strErrorMessage <> "") Then
                        Throw New Exception(strErrorMessage)
                    End If

                    Dim arrCal As Array
                    Dim vTime As String
                    Dim vFinishTime As String
                    Dim vFinishDate As String

                    arrCal = ReturnCalcutale.Split("|")
                    vTime = arrCal(0).ToString()
                    vFinishDate = arrCal(1).ToString()
                    vFinishTime = arrCal(2).ToString()


                    txtTotalTimeAdd.Text = vTime

                    txtFinishDateAdd.Text = vFinishDate

                    txtFinishTimeAdd.Text = DateTime.ParseExact(vFinishTime, "HH:mm:ss", CultureInfo.InvariantCulture).ToString("HH:mm:ss")
                Case "P2"
                    'Get Prev Production Plan by SOCode
                    prodPlan =
                        New ProductionPlanRepository().GetProductionPlanBySoCodeAndProdPlanProcess(
                            salesCode.Cells(0).Text, "P1")


                    txtCustomerAdd.ReadOnly = True
                    txtSalesOrderNoAdd.ReadOnly = True
                    txtItemParentNameAdd.ReadOnly = True
                    txtMaterialCodeAdd.ReadOnly = True
                    hfItemParentCode.Value = salesCode.Cells(3).Text
                    txtItemParentNameAdd.Text = salesCode.Cells(4).Text
                    txtStockSO.Text = prodPlanRepository.GetQtySO(hfItemParentCode.Value)
                    txtStockWP.Text = prodPlanRepository.GetQtyWP(hfItemParentCode.Value)
                    txtStockWH.Text = prodPlanRepository.GetQtyWH(hfItemParentCode.Value)

                    Dim soCode As String = salesCode.Cells(0).Text
                    Dim msMaterial As Ms_Material =
                            MaterialRepository.GetMaterialBySalesOrderCode(soCode)
                    txtMaterialCodeAdd.Visible = True
                    txtMaterialCodeAdd.Text = msMaterial.MaterialCode
                    lblMaterialNameAdd.Text = msMaterial.MaterialName
                    lblGradeAdd.Text = msMaterial.Grade

                    txtMaleAdd.Text = New ToolingRepository().GetToolingHeaderByIdMale(hfItemParentCode.Value.ToString()).ToolingName
                    hfToolingIdMale.Value = New ToolingRepository().GetToolingHeaderByIdMale(hfItemParentCode.Value.ToString()).Pk_MsToolingHeader

                    txtFemaleAdd.Text = New ToolingRepository().GetToolingHeaderByIdFemale(hfItemParentCode.Value.ToString()).ToolingName

                    hfToolingIdFemale.Value = New ToolingRepository().GetToolingHeaderByIdFemale(hfItemParentCode.Value.ToString()).Pk_MsToolingHeader

                    txtMaleAdd.Visible = True
                    txtFemaleAdd.Visible = True
                    txtMaleAdd.ReadOnly = True
                    txtFemaleAdd.ReadOnly = True
                    btnMaleAdd.Visible = True
                    btnFemaleAdd.Visible = True

                    '----Date handler----
                    txtStartDateAdd.Visible = True
                    txtStartTimeAdd.Visible = True
                    txtFinishDateAdd.Visible = True
                    txtFinishTimeAdd.Visible = True
                    txtTotalTimeAdd.Visible = True
                    '----End Date handler----

                    '----Cavity----
                    txtCavAdd.Visible = True
                    txtCavAdd.Text = prodPlan.Cavity
                    txtCavAdd.ReadOnly = True




                    '----Chamber----
                    txtSChamberAdd.Visible = True
                    btnSChamberAdd.Visible = True

                    txtSChamberAdd.Text = New ChamberRepository().GetChamberById(prodPlan.Fk_MsSteamChamber).ChamberCode
                    hfChamberId.Value = prodPlan.Fk_MsSteamChamber
                    txtSChamberAdd.ReadOnly = True

                    '----Machine Code
                    txtMcAdd.Visible = True
                    btnMCAdd.Visible = True
                    txtMcAdd.ReadOnly = True

                    txtMcAdd.Text = New MsMachineRepository().GetMachineById(prodPlan.Fk_MsMachine).MachineCode
                    hfMCId.Value = prodPlan.Fk_MsMachine

                    '----Start Date
                    txtStartDateAdd.Text = prodPlan.ProdPlanFinishDateTime.ToString("dd MMM yyyy")
                    txtStartTimeAdd.Text = prodPlan.ProdPlanFinishDateTime.ToString("HH:mm:ss")

                    '----Delivery Date
                    txtDeliveryDateAdd.Visible = True
                    txtDeliveryDateAdd.Text = salesCode.Cells(10).Text
                    txtDeliveryDateAdd.Text = prodPlan.DeliveryDate
                    txtDeliveryDateAdd.ReadOnly = True
                    '----Hide Control----
                    txtMaterialCodeAdd.Visible = True
                    txtQtyAdd.Visible = True

                    'Unit
                    txtUnitAdd.Visible = True
                    Dim uomQty As String = salesCode.Cells(8).Text
                    txtUnitAdd.Text = uomQty
                    txtUnitAdd.ReadOnly = True

                    'Cycle Time
                    txtCtAdd.Text = IIf(salesCode.Cells(10).Text = "", 0, salesCode.Cells(9).Text)
                    txtCtAdd.Visible = True
                    txtCtAdd.ReadOnly = True
                Case "P3"
                    'Get Prev Production Plan by SOCode
                    prodPlan =
                        New ProductionPlanRepository().GetProductionPlanBySoCodeAndProdPlanProcess(
                            salesCode.Cells(0).Text, "P2")

                    txtCustomerAdd.ReadOnly = True
                    txtSalesOrderNoAdd.ReadOnly = True
                    txtItemParentNameAdd.ReadOnly = True
                    txtMaterialCodeAdd.ReadOnly = True

                    hfItemParentCode.Value = salesCode.Cells(3).Text
                    txtItemParentNameAdd.Text = salesCode.Cells(4).Text

                    '----Chamber----
                    txtSChamberAdd.Visible = True
                    btnSChamberAdd.Visible = True

                    txtSChamberAdd.Text = New ChamberRepository().GetChamberById(prodPlan.Fk_MsSteamChamber).ChamberCode
                    hfChamberId.Value = prodPlan.Fk_MsSteamChamber

                    '--Tooling
                    txtMaleAdd.Text = New ToolingRepository().GetToolingHeaderByIdMale(hfItemParentCode.Value.ToString()).ToolingName
                    hfToolingIdMale.Value = New ToolingRepository().GetToolingHeaderByIdMale(hfItemParentCode.Value.ToString()).Pk_MsToolingHeader
                    txtMaleAdd.ReadOnly = True

                    txtFemaleAdd.Text = New ToolingRepository().GetToolingHeaderByIdFemale(hfItemParentCode.Value.ToString()).ToolingName
                    hfToolingIdFemale.Value = New ToolingRepository().GetToolingHeaderByIdFemale(hfItemParentCode.Value.ToString()).Pk_MsToolingHeader
                    txtFemaleAdd.ReadOnly = True


                    txtMaleAdd.Visible = True
                    txtFemaleAdd.Visible = True
                    btnMaleAdd.Visible = False
                    btnFemaleAdd.Visible = False

                    '----Date handler----
                    txtStartDateAdd.Visible = True
                    txtStartTimeAdd.Visible = True
                    txtFinishDateAdd.Visible = True
                    txtFinishTimeAdd.Visible = True
                    txtTotalTimeAdd.Visible = True
                    '----End Date handler----

                    '----Cavity----
                    txtCavAdd.Visible = True
                    txtCavAdd.Text = prodPlan.Cavity
                    txtCavAdd.ReadOnly = True

                    '----Chamber----
                    txtSChamberAdd.Visible = True
                    btnSChamberAdd.Visible = False
                    txtSChamberAdd.ReadOnly = True

                    '----Machine Code
                    txtMcAdd.Visible = True
                    btnMCAdd.Visible = False
                    txtMcAdd.ReadOnly = True

                    txtMcAdd.Text = New MsMachineRepository().GetMachineById(prodPlan.Fk_MsMachine).MachineCode
                    hfMCId.Value = prodPlan.Fk_MsMachine

                    '----Start Date
                    txtStartDateAdd.Text = prodPlan.ProdPlanFinishDateTime.ToString("dd MMM yyyy")
                    txtStartTimeAdd.Text = prodPlan.ProdPlanFinishDateTime.ToString("HH:mm:ss")

                    '----Delivery Date
                    txtDeliveryDateAdd.Visible = True
                    txtDeliveryDateAdd.Text = salesCode.Cells(10).Text
                    txtDeliveryDateAdd.ReadOnly = True

                    txtCtAdd.Text = 0 'IIf(salesCode.Cells(10).Text = "", 0, salesCode.Cells(10).Text)
                    txtCtAdd.Visible = False

                    '----Hide Control----
                    txtMaterialCodeAdd.Visible = False
                    txtQtyAdd.Visible = False
                    txtUnitAdd.Visible = False
                    txtCtAdd.Visible = False
                Case "P4"
                    '----Delivery Date
                    txtDeliveryDateAdd.Visible = True
                Case "P5"
                    'Get Prev Production Plan by SOCode
                    prodPlan =
                        New ProductionPlanRepository().GetProductionPlanBySoCodeAndProdPlanProcess(
                            salesCode.Cells(0).Text, "P3")

                    hfItemParentCode.Value = salesCode.Cells(3).Text
                    txtItemParentNameAdd.Text = salesCode.Cells(4).Text

                    'If (toolingHeader.ToolingGender = "Male") Then
                    '    hfToolingIdMale.Value = toolingHeader.Pk_MsToolingHeader
                    '    If (toolingHeader.ToolingName = "") Then
                    '        hfToolingIdMale.Value = prodPlan.Fk_MsMaleTooling
                    '        txtMaleAdd.Text =
                    '            New ToolingRepository().GetToolingHeaderById(prodPlan.Fk_MsMaleTooling).ToolingName
                    '    Else
                    '        txtMaleAdd.Text = toolingHeader.ToolingName
                    '    End If
                    'Else
                    '    hfToolingIdFemale.Value = toolingHeader.Pk_MsToolingHeader
                    '    If (toolingHeader.ToolingName = "") Then
                    '        hfToolingIdFemale.Value = prodPlan.Fk_MsFemaleTooling
                    '        txtFemaleAdd.Text =
                    '            New ToolingRepository().GetToolingHeaderById(prodPlan.Fk_MsFemaleTooling).ToolingName
                    '    Else
                    '        txtFemaleAdd.Text = toolingHeader.ToolingName
                    '    End If
                    'End If

                    'Tooling
                    txtMaleAdd.Text = New ToolingRepository().GetToolingHeaderByIdMale(hfItemParentCode.Value.ToString()).ToolingName
                    hfToolingIdMale.Value = New ToolingRepository().GetToolingHeaderByIdMale(hfItemParentCode.Value.ToString()).Pk_MsToolingHeader


                    txtFemaleAdd.Text = New ToolingRepository().GetToolingHeaderByIdFemale(hfItemParentCode.Value.ToString()).ToolingName

                    hfToolingIdFemale.Value = New ToolingRepository().GetToolingHeaderByIdFemale(hfItemParentCode.Value.ToString()).Pk_MsToolingHeader

                    txtMaleAdd.Visible = True
                    txtFemaleAdd.Visible = True
                    btnMaleAdd.Visible = False
                    btnFemaleAdd.Visible = False
                    txtMaleAdd.ReadOnly = True
                    txtFemaleAdd.ReadOnly = True

                    '----Date handler----
                    txtStartDateAdd.Visible = True
                    txtStartTimeAdd.Visible = True
                    txtFinishDateAdd.Visible = True
                    txtFinishTimeAdd.Visible = True
                    txtTotalTimeAdd.Visible = True
                    '----End Date handler----

                    '----Cavity----
                    txtCavAdd.Visible = True
                    txtCavAdd.Text = salesCode.Cells(9).Text
                    txtCavAdd.ReadOnly = True


                    '----Chamber----
                    txtSChamberAdd.Visible = True
                    btnSChamberAdd.Visible = False
                    txtSChamberAdd.ReadOnly = True

                    '----Machine Code
                    txtMcAdd.Visible = True
                    btnMCAdd.Visible = False
                    txtMcAdd.ReadOnly = True


                    txtMcAdd.Text = New MsMachineRepository().GetMachineById(prodPlan.Fk_MsMachine).MachineCode
                    hfMCId.Value = prodPlan.Fk_MsMachine

                    '----Start Date
                    txtStartDateAdd.Text = prodPlan.ProdPlanFinishDateTime.ToString("dd MMM yyyy")
                    txtStartTimeAdd.Text = prodPlan.ProdPlanFinishDateTime.ToString("hh:mm:ss")

                    '----Delivery Date
                    txtDeliveryDateAdd.Visible = True

                    '----Hide Control----
                    txtMaterialCodeAdd.Visible = False
                    txtQtyAdd.Visible = False
                    txtUnitAdd.Visible = False
                    txtCtAdd.Visible = False
            End Select

            mpeSOCode.Hide()

            'UpdatePanel3.update()
        Catch ex As Exception
            ApplicationLogger.Error("gvSOCodePPIC_SelectedIndexChanged", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

#End Region
    Private Function CalculateDailyHours(StartValue As String, EndValue As String) As Double

        Dim StartTime As DateTime = BuildDateTime(StartValue)
        Dim EndTime As DateTime = BuildDateTime(EndValue)

        Dim Diff As TimeSpan = EndTime - StartTime

        Dim secondsDiff = DateDiff(DateInterval.Second, StartTime, EndTime)
        Console.WriteLine("{0} hours {1} minutes {2} seconds", Math.Abs(secondsDiff) / 3600, (Math.Abs(secondsDiff) Mod 3600) / 60, Math.Abs(secondsDiff) Mod 60)

        'Get The Hour Difference and The Minute Difference in intervals of 10%
        Return Diff.Hours & "." & CInt((10 / 60) * Diff.Minutes)

    End Function

    Private Function BuildDateTime(DTValue As String) As DateTime

        Dim vDate As Date = DTValue

        Return New DateTime(vDate.Year, vDate.Month, vDate.Day, vDate.Hour, vDate.Minute, 0)

    End Function

#Region "Chamber Select"

    Sub GetChamberData()
        Try
            Dim cChamber As New ClsPPIC
            cChamber.SearchTermChamber = " And isActive = 1"
            cChamber.CurrentPageChamber = 0
            cChamber.OrderTermChamber = Session("PopChamber.SortColumn") & " " & Session("PopChamber.SortDirection")
            Session("PopChamber.dtData") = ""
            Dim dsData As New DataSet
            If cChamber.RetrieveChamberGroupAll(dsData, strErrorMessage) Then

                Dim dvData As DataView = dsData.Tables(0).DefaultView
                grvChamber.DataSource = dvData
                grvChamber.DataBind()

                grvChamber.AllowPaging = True
                grvChamber.PageSize = 10
                Session("PopChamber.dtData") = dsData
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            Throw
        End Try
    End Sub

    Sub GetChamberDataWithDimension(Length As String, Width As String, Heigth As String)
        Try
            Dim cChamber As New ClsPPIC
            cChamber.SearchTermChamber = " And ChamberLength = " + Length + " And ChamberWidth = " + Width + " And ChamberHeight =" + Heigth + " And isActive = 1"
            cChamber.CurrentPageChamber = 0
            cChamber.OrderTermChamber = Session("PopChamber.SortColumn") & " " & Session("PopChamber.SortDirection")
            Session("PopChamber.dtData") = ""
            Dim dsData As New DataSet
            If cChamber.RetrieveChamberGroupAll(dsData, strErrorMessage) Then

                Dim dvData As DataView = dsData.Tables(0).DefaultView
                grvChamber.DataSource = dvData
                grvChamber.DataBind()

                grvChamber.AllowPaging = True
                grvChamber.PageSize = 10
                Session("PopChamber.dtData") = dsData
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            Throw
        End Try
    End Sub

    Sub GetChamberDataSearch()
        Try
            Dim cChamber As New ClsPPIC
            cChamber.SearchTermChamber = " And isActive = 1"
            cChamber.CurrentPageChamber = Session("PopChamber.CurrentPage")
            cChamber.strSearch1Chamber = Session("PopChamber.Search1")
            cChamber.strSearch2Chamber = Session("PopChamber.Search2")
            cChamber.OrderTermChamber = Session("PopChamber.SortColumn") & " " & Session("PopChamber.SortDirection")
            Session("PopChamber.dtData") = ""
            Dim dsData As New DataSet
            If cChamber.RetrieveChamberSearch(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                grvChamber.DataSource = dvData
                grvChamber.DataBind()

                grvChamber.AllowPaging = True
                grvChamber.PageSize = 10
                Session("PopChamber.dtData") = dsData

            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            Throw
        End Try
    End Sub

    Private Sub grvChamber_PageIndexChanging(ByVal sender As Object,
                                             ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) _
        Handles grvChamber.PageIndexChanging
        grvChamber.PageIndex = e.NewPageIndex
        grvChamber.DataSource = Session("PopChamber.dtData")
        grvChamber.DataBind()
    End Sub

    Private Sub grvChamber_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) _
        Handles grvChamber.SelectedIndexChanged
        'Get Data from grvChamber
        Dim chamberCode As GridViewRow = grvChamber.SelectedRow
        Dim chamberMode As String = HfChamberSource.Value
        Dim editIndex As Integer = If(chamberMode = "", 0, CInt(chamberMode.Split("|")(1)))
        Dim currChamberId As Integer = 0

        If Not (chamberMode = "") Then
            Dim txtSChamberEdit As TextBox = gvData.Rows(editIndex).FindControl("txtSChamberEdit")
            txtSChamberEdit.Text = chamberCode.Cells(0).Text

            Dim hfChamberIdEdit As HiddenField = gvData.Rows(editIndex).FindControl("hfChamberIdEdit")
            hfChamberIdEdit.Value = grvChamber.DataKeys(0).Value

            currChamberId = hfChamberIdEdit.Value
        Else
            Dim txtSChamberAdd As TextBox = gvData.FooterRow.FindControl("txtSChamberAdd")
            txtSChamberAdd.Text = chamberCode.Cells(0).Text

            Dim hfChamberId As HiddenField = gvData.FooterRow.FindControl("hfChamberId")
            hfChamberId.Value = grvChamber.DataKeys(0).Value

            currChamberId = hfChamberId.Value
        End If

        mpeChamber.Hide()

        'Get Machine Code
        Dim errMsg As String
        Dim machineSearchModel As New MsMachineSearchCriteriaModel
        With machineSearchModel
            .FkChamberId = currChamberId
            .CurrentPage = 0
            .SortColumn = " MachineCode ASC"
            .SearchTerm = " AND a.isActive = 1"
        End With

        Dim machineRepo As New MsMachineRepository
        Dim machineList As List(Of MsMachine) = machineRepo.GetMachineList(machineSearchModel, errMsg)
        If Not (machineList Is Nothing) Then
            If Not (chamberMode = "") Then
                Dim txtMcEdit As TextBox = gvData.Rows(editIndex).FindControl("txtMcEdit")
                txtMcEdit.Text = machineList(0).MachineCode

                Dim hfMCIdEdit As HiddenField = gvData.Rows(editIndex).FindControl("hfMCIdEdit")
                hfMCIdEdit.Value = machineList(0).Pk_MsMachine
            Else
                Dim txtMcAdd As TextBox = gvData.FooterRow.FindControl("txtMcAdd")
                txtMcAdd.Text = machineList(0).MachineCode

                Dim hfMCId As HiddenField = gvData.FooterRow.FindControl("hfMCId")
                hfMCId.Value = machineList(0).Pk_MsMachine
            End If
        End If

        Dim grvData As GridViewRow = gvData.FooterRow
        AddNewProductionPlan(grvData)

    End Sub

    Protected Sub grvChamber_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) _
        Handles grvChamber.Sorting
        Try
            If String.Compare(Session("PopChamber.SortColumn"), e.SortExpression) = 0 Then
                If Session("PopChamber.SortDirection") = "ASC" Then Session("PopChamber.SortDirection") = "DESC" Else _
                    Session("PopChamber.SortDirection") = "ASC"
            End If
            Session("PopChamber.SortColumn") = e.SortExpression
            If Session("PopChamber.Search1") Is Nothing And Session("PopChamber.Search2") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnSearchChamber_Click(ByVal sender As Object, ByVal e As System.EventArgs) _
        Handles btnSearchChamber.Click
        Try
            If ddlSearchChamberBy.SelectedValue = "0" Then
                txtSearchBy.Text = ""
                Session("PopChamber.Search1") = ""
                Session("PopChamber.Search2") = ""
                GetChamberData()
            ElseIf ddlSearchChamberBy.SelectedValue = "1" Then
                Session("PopChamber.Search1") = txtSearchBy.Text
                Session("PopChamber.Search2") = ""
                Session("PopChamber.dtData") = ""
                Session("PopChamber.CurrentPage") = 1

                grvChamber.PageIndex = 0
                GetChamberDataSearch()
            Else
                ddlSearchChamberBy.SelectedValue = "2"
                Session("PopChamber.Search1") = ""
                Session("PopChamber.Search2") = txtSearchBy.Text
                Session("PopChamber.dtData") = ""
                Session("PopChamber.CurrentPage") = 1

                grvChamber.PageIndex = 0
                GetChamberDataSearch()
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

#End Region

#Region "Started Date"

    Protected Sub txtStartDateEdit_OnTextChanged(sender As Object, e As EventArgs)
        Try
            Dim grvDataEdit As GridViewRow = (CType(sender, TextBox).Parent).NamingContainer

            Dim prodPlanProcess As String =
                    CType(grvDataEdit.FindControl("lblProcess"), TextBox).Text

            If prodPlanProcess = "P1" Then
                Dim prodTimeTotal As Integer = 2

                Dim txtStartTimeEdit As TextBox = grvDataEdit.FindControl("txtStartTimeEdit")
                Dim txtFinishDateEdit As TextBox = grvDataEdit.FindControl("txtFinishDateEdit")
                Dim txtFinishTimeEdit As TextBox = grvDataEdit.FindControl("txtFinishTimeEdit")

                Dim txtTotalTimeEdit As TextBox = grvDataEdit.FindControl("txtTotalTimeEdit")

                Dim currentTime As DateTime = DateTime.Now

                txtStartTimeEdit.Text = currentTime.ToString("HH:mm:ss")

                Dim finishTime As DateTime = currentTime.AddHours(prodTimeTotal)
                txtFinishDateEdit.Text = finishTime.ToString("d-MMM-yyyy")
                txtFinishTimeEdit.Text = finishTime.ToString("HH:mm:ss")

                txtFinishDateEdit.Enabled = False
                txtFinishTimeEdit.Enabled = False

                txtTotalTimeEdit.Text = prodTimeTotal
                txtTotalTimeEdit.Enabled = False
            Else
                Dim Startdate As DateTime
                Dim EndDate As DateTime

                'Startdate = CDate(txtProdPlanStartDateTime.Text)
                'EndDate = CDate(txtProdPlanEndDateTime.Text)
                ''EndDate = Startdate + TimeSpan.FromSeconds(CDec(lblTotalTimeProd.Text))

                'Dim intervalDayStartAndEnd As Decimal = DateDiff(DateInterval.Second, Startdate, EndDate)
                'lblTotalTime.Text = intervalDayStartAndEnd / 3600
                'lblTotalTime.Text = FormatNumber(lblTotalTime.Text, 2)
            End If
        Catch ex As Exception
            ApplicationLogger.Error("txtStartDateEdit_OnTextChanged", ex)
        End Try
    End Sub

    Protected Sub txtStartTimeAdd_OnTextChanged(sender As Object, e As EventArgs)
        'Try
        '    Dim prodPlanProcess As String =
        '            CType(gvData.FooterRow.FindControl("ddlProcessAdd"), DropDownList).SelectedValue
        '    If prodPlanProcess = "P1" Then
        '        'TODO: action perubahan jam
        '    End If

        '    If prodPlanProcess = "P2" Then
        '        Dim Qty As TextBox = gvData.FooterRow.FindControl("txtQtyAdd")
        '        Dim Cav As TextBox = gvData.FooterRow.FindControl("txtCavAdd")
        '        Dim Ct As TextBox = gvData.FooterRow.FindControl("txtCtAdd")
        '        Dim StartDate As TextBox = gvData.FooterRow.FindControl("txtStartDateAdd")
        '        Dim FinishDate As TextBox = gvData.FooterRow.FindControl("txtFinishDateAdd")
        '        Dim StartTime As TextBox = gvData.FooterRow.FindControl("txtStartTimeAdd")
        '        Dim FinishTime As TextBox = gvData.FooterRow.FindControl("txtFinishTimeAdd")
        '        Dim TotalTimeAdd As TextBox = gvData.FooterRow.FindControl("txtTotalTimeAdd")

        '        Dim productionRepo As New ProductionPlanRepository
        '        Dim ReturnCalcutale As String = productionRepo.CalculateTimePPIC(prodPlanProcess, Int16.Parse(Qty.Text), Int16.Parse(Cav.Text), Int16.Parse(Ct.Text), StartDate.Text, StartTime.Text)


        '        FinishDate.Text = StartDate.Text

        '        If (strErrorMessage <> "") Then
        '            Throw New Exception(strErrorMessage)
        '        End If

        '        Dim arrCal As Array
        '        Dim vTime As String
        '        Dim vFinishTime As String
        '        Dim vFinishDate As String

        '        arrCal = ReturnCalcutale.Split("|")
        '        vTime = arrCal(0).ToString()
        '        vFinishDate = arrCal(1).ToString()
        '        vFinishTime = arrCal(2).ToString()


        '        TotalTimeAdd.Text = vTime

        '        FinishDate.Text = vFinishDate

        '        FinishTime.Text = vFinishTime
        '    End If


        'Catch ex As Exception
        '    ApplicationLogger.Error("txtStartTimeAdd_OnTextChanged", ex)
        'End Try
    End Sub

#End Region

#Region "Machine Code"

    Private Sub GetMachineData(searchCriteria As MsMachineSearchCriteriaModel)

        Dim errMsg As String = ""
        Dim machineRepo As New MsMachineRepository
        Dim machineList As List(Of MsMachine) = machineRepo.GetMachineList(searchCriteria, errMsg)
        If (errMsg = String.Empty) Then
            grvMachine.DataSource = machineList
            grvMachine.AllowPaging = True
            grvMachine.PageSize = 10
            grvMachine.DataBind()
        Else
            Throw New Exception(errMsg)
        End If
    End Sub

    Private Sub grvMachine_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) _
        Handles grvMachine.SelectedIndexChanged
        Dim chamberMode As String = HfChamberSource.Value
        'Get Data from Machibe
        Dim machineRow As GridViewRow = grvMachine.SelectedRow
        If Not (editRow) Then
            Dim txtMcEdit As TextBox = gvData.FindControl("txtMcEdit")
            txtMcEdit.Text = machineRow.Cells(0).Text

            Dim hfMCIdEdit As HiddenField = gvData.FindControl("hfMCIdEdit")
            hfMCIdEdit.Value = grvChamber.DataKeys(0).Value
        Else

            Dim txtMcAdd As TextBox = gvData.FooterRow.FindControl("txtMcAdd")
            txtMcAdd.Text = machineRow.Cells(0).Text

            Dim hfMCId As HiddenField = gvData.FooterRow.FindControl("hfMCId")
            hfMCId.Value = grvChamber.DataKeys(0).Value
        End If
        mpeMachineCode.Hide()
    End Sub

#End Region

#Region "Tooling Code"

    Private Sub GetToolingDataList(searchCriteria As MsToolingSearchCriteriaModel)

        Dim errMsg As String = ""
        Dim toolingRepo As New ToolingRepository
        Dim toolingList As List(Of MsToolingHeader) = toolingRepo.GetToolingDataList(searchCriteria, errMsg)
        If (errMsg = String.Empty) Then
            grvTooling.DataSource = toolingList
            grvTooling.AllowPaging = True
            grvTooling.PageSize = 10
            grvTooling.DataBind()
        Else
            Throw New Exception(errMsg)
        End If
    End Sub

    Private Sub grvTooling_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) _
        Handles grvTooling.SelectedIndexChanged
        'Get Data from Tooling
        Dim toolingRow As GridViewRow = grvTooling.SelectedRow
        Dim toolingMode As String = HfToolingMode.Value
        Dim editIndex As Integer = If(toolingMode = "", 0, toolingMode.Split("|")(1))



        If ltrlToolingMode.Text = "Male Tooling" Then
            If Not toolingMode = "" Then
                Dim txtMaleEdit As TextBox = gvData.Rows(editIndex).FindControl("txtMaleEdit")
                txtMaleEdit.Text = toolingRow.Cells(1).Text

                Dim hfToolingIdMaleEdit As HiddenField = gvData.Rows(editIndex).FindControl("hfToolingIdMaleEdit")
                hfToolingIdMaleEdit.Value = grvTooling.DataKeys(0).Value


            Else
                Dim txtMaleAdd As TextBox = gvData.FooterRow.FindControl("txtMaleAdd")
                txtMaleAdd.Text = toolingRow.Cells(1).Text



                Dim hfToolingIdMale As HiddenField = gvData.FooterRow.FindControl("hfToolingIdMale")
                hfToolingIdMale.Value = grvTooling.DataKeys(0).Value


                Dim hfLengthTooling As HiddenField = gvData.FooterRow.FindControl("hfLengthTooling")
                hfLengthTooling.Value = toolingRow.Cells(2).Text
                Dim hfWidthTooling As HiddenField = gvData.FooterRow.FindControl("hfWidthTooling")
                hfWidthTooling.Value = toolingRow.Cells(3).Text
                Dim hfHeigthTooling As HiddenField = gvData.FooterRow.FindControl("hfHeigthTooling")
                hfHeigthTooling.Value = toolingRow.Cells(4).Text
            End If

        Else
            If toolingMode <> "" Then
                Dim txtFemaleEdit As TextBox = gvData.Rows(editIndex).FindControl("txtFemaleEdit")
                txtFemaleEdit.Text = toolingRow.Cells(1).Text

                Dim hfToolingIdFemaleEdit As HiddenField = gvData.Rows(editIndex).FindControl("hfToolingIdFemaleEdit")
                hfToolingIdFemaleEdit.Value = grvTooling.DataKeys(0).Value
            Else
                Dim txtFemaleAdd As TextBox = gvData.FooterRow.FindControl("txtFemaleAdd")
                txtFemaleAdd.Text = toolingRow.Cells(1).Text

                Dim hfToolingIdFemale As HiddenField = gvData.FooterRow.FindControl("hfToolingIdFemale")
                hfToolingIdFemale.Value = grvTooling.DataKeys(0).Value

                Dim hfLengthTooling As HiddenField = gvData.FooterRow.FindControl("hfLengthTooling")
                hfLengthTooling.Value = toolingRow.Cells(2).Text
                Dim hfWidthTooling As HiddenField = gvData.FooterRow.FindControl("hfWidthTooling")
                hfWidthTooling.Value = toolingRow.Cells(3).Text
                Dim hfHeigthTooling As HiddenField = gvData.FooterRow.FindControl("hfHeigthTooling")
                hfHeigthTooling.Value = toolingRow.Cells(4).Text
            End If

        End If

        mpeMachineCode.Hide()
    End Sub

#End Region

    Protected Sub btnOptimize_Click(sender As Object, e As EventArgs) Handles btnOptimize.Click
        Response.Redirect("ProductionPlan_Optimize.aspx")
    End Sub

    Protected Sub btnCheckConflicted_Click(sender As Object, e As EventArgs) Handles btnCheckConflicted.Click
        Try
            Dim trProdPlanConflicts As List(Of ProductionPlanConflicted) =
                    New ProductionPlanRepository().GetConflictedProdPlanData()
            If (trProdPlanConflicts.Count > 0) Then
                lblMessage.Text = trProdPlanConflicts.Count & " conflicted process found."

                Session("ProdPlanConflicted.SortColumn") = "ProductionPlanProcess"
                Session("ProdPlanConflicted.SortDirection") = "ASC"
                Session("ProdPlanConflicted.ConflicttedListData") = trProdPlanConflicts

                BindConflicted(trProdPlanConflicts)

                mpeConflicted.Show()
                updPnlConflicted.Update()
            End If

        Catch ex As Exception
            ApplicationLogger.Error("btnCheckConflicted_Click", ex)
            Throw
        End Try
    End Sub

#Region "Conflicted GridView"

    Private Sub BindConflicted(trProdPlanConflicts As List(Of ProductionPlanConflicted))
        grvConflicted.DataSource = trProdPlanConflicts
        grvConflicted.AllowPaging = True
        grvConflicted.PageSize = 10
        grvConflicted.DataBind()
    End Sub

    Protected Sub grvConflicted_OnSorting(sender As Object, e As GridViewSortEventArgs)
        Try
            If String.Compare(Session("ProdPlanConflicted.SortColumn"), e.SortExpression) = 0 Then
                If Session("ProdPlanConflicted.SortDirection") = "ASC" Then Session("ProdPlanConflicted.SortDirection") = "DESC" Else _
                    Session("ProdPlanConflicted.SortDirection") = "ASC"
            End If
            Session("ProdPlanConflicted.SortColumn") = e.SortExpression

            BindConflicted(Session("ProdPlanConflicted.ConflicttedListData"))
            mpeConflicted.Show()
            updPnlConflicted.Update()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub grvConflicted_OnPageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        Try
            grvConflicted.PageIndex = e.NewPageIndex
            BindConflicted(Session("ProdPlanConflicted.ConflicttedListData"))
            mpeConflicted.Show()
            updPnlConflicted.Update()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnClose_OnClick(sender As Object, e As EventArgs)
        Try
            mpeConflicted.Hide()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

#End Region
    Protected Sub txtFinishTimeAdd_TextChanged(sender As Object, e As EventArgs)
        Dim prodPlanProcess As String =
                    CType(gvData.FooterRow.FindControl("ddlProcessAdd"), DropDownList).SelectedValue
        Dim productionRepo As New ProductionPlanRepository


        Dim StartDate As TextBox = gvData.FooterRow.FindControl("txtStartDateAdd")
        Dim FinishDate As TextBox = gvData.FooterRow.FindControl("txtFinishDateAdd")
        Dim StartTime As TextBox = gvData.FooterRow.FindControl("txtStartTimeAdd")
        Dim FinishTime As TextBox = gvData.FooterRow.FindControl("txtFinishTimeAdd")
        Dim TotalTimeAdd As TextBox = gvData.FooterRow.FindControl("txtTotalTimeAdd")

        'Dim AmPm As String = DateTime.ParseExact(StartTime.Text, "HH:mm:ss", CultureInfo.InvariantCulture).ToString("HH:mm:ss tt").Substring(9, 2)

        If prodPlanProcess = "P1" Then
            Dim grvData As GridViewRow = gvData.FooterRow
            AddNewProductionPlan(grvData)
        End If

        If prodPlanProcess = "P3" Then



            Dim ReturnCalcutale As String = productionRepo.CalculateTimePPIC(prodPlanProcess, 0, 0, 0, StartDate.Text, StartTime.Text, FinishDate.Text, FinishTime.Text, "", False)

            'AmPm = AmPm.Substring(9, 2)
            FinishDate.Text = StartDate.Text

            If (strErrorMessage <> "") Then
                Throw New Exception(strErrorMessage)
            End If

            Dim arrCal As Array
            Dim vTime As String
            Dim vFinishTime As String
            Dim vFinishDate As String

            arrCal = ReturnCalcutale.Split("|")
            vTime = arrCal(0).ToString()
            vFinishDate = arrCal(1).ToString()
            vFinishTime = arrCal(2).ToString()


            TotalTimeAdd.Text = vTime

            FinishDate.Text = vFinishDate

            FinishTime.Text = DateTime.ParseExact(vFinishTime, "HH:mm:ss", CultureInfo.InvariantCulture).ToString("HH:mm:ss")

            Dim grvData As GridViewRow = gvData.FooterRow
            AddNewProductionPlan(grvData)

        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        save_ProPlan()
        save_WO()
        Response.Redirect("ProductionPlan_View.aspx")
    End Sub

    Protected Sub txtCtEdit_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Protected Sub txtStartTimeAdd_TextChanged(sender As Object, e As EventArgs)
        'Try
        '    Dim prodPlanProcess As String =
        '            CType(gvData.FooterRow.FindControl("ddlProcessAdd"), DropDownList).SelectedValue
        '    If prodPlanProcess = "P1" Then
        '        'TODO: action perubahan jam
        '    End If

        '    If prodPlanProcess = "P2" Then
        '        Dim Qty As TextBox = gvData.FooterRow.FindControl("txtQtyAdd")
        '        Dim Cav As TextBox = gvData.FooterRow.FindControl("txtCavAdd")
        '        Dim Ct As TextBox = gvData.FooterRow.FindControl("txtCtAdd")
        '        Dim StartDate As TextBox = gvData.FooterRow.FindControl("txtStartDateAdd")
        '        Dim FinishDate As TextBox = gvData.FooterRow.FindControl("txtFinishDateAdd")
        '        Dim StartTime As TextBox = gvData.FooterRow.FindControl("txtStartTimeAdd")
        '        Dim FinishTime As TextBox = gvData.FooterRow.FindControl("txtFinishTimeAdd")
        '        Dim TotalTimeAdd As TextBox = gvData.FooterRow.FindControl("txtTotalTimeAdd")

        '        Dim productionRepo As New ProductionPlanRepository
        '        Dim ReturnCalcutale As String = productionRepo.CalculateTimePPIC(prodPlanProcess, Int16.Parse(Qty.Text), Int16.Parse(Cav.Text), Int16.Parse(Ct.Text), StartDate.Text, StartTime.Text)


        '        FinishDate.Text = StartDate.Text

        '        If (strErrorMessage <> "") Then
        '            Throw New Exception(strErrorMessage)
        '        End If

        '        Dim arrCal As Array
        '        Dim vTime As String
        '        Dim vFinishTime As String
        '        Dim vFinishDate As String

        '        arrCal = ReturnCalcutale.Split("|")
        '        vTime = arrCal(0).ToString()
        '        vFinishDate = arrCal(1).ToString()
        '        vFinishTime = arrCal(2).ToString()


        '        TotalTimeAdd.Text = vTime

        '        FinishDate.Text = vFinishDate

        '        FinishTime.Text = vFinishTime
        '    End If


        'Catch ex As Exception
        '    ApplicationLogger.Error("txtStartTimeAdd_OnTextChanged", ex)
        'End Try
    End Sub

    Protected Sub txtQtyAdd_TextChanged(sender As Object, e As EventArgs)
        Dim prodPlanProcess As String = CType(gvData.FooterRow.FindControl("ddlProcessAdd"), DropDownList).SelectedValue

        Dim Qty As TextBox = gvData.FooterRow.FindControl("txtQtyAdd")
        Dim Cav As TextBox = gvData.FooterRow.FindControl("txtCavAdd")
        Dim Ct As TextBox = gvData.FooterRow.FindControl("txtCtAdd")
        Dim StartDate As TextBox = gvData.FooterRow.FindControl("txtStartDateAdd")
        Dim FinishDate As TextBox = gvData.FooterRow.FindControl("txtFinishDateAdd")
        Dim StartTime As TextBox = gvData.FooterRow.FindControl("txtStartTimeAdd")
        Dim FinishTime As TextBox = gvData.FooterRow.FindControl("txtFinishTimeAdd")
        Dim TotalTimeAdd As TextBox = gvData.FooterRow.FindControl("txtTotalTimeAdd")

        Dim productionRepo As New ProductionPlanRepository

        'Dim AmPm As String = DateTime.ParseExact(StartTime.Text, "hh:mm:ss tt", CultureInfo.InvariantCulture).ToString("hh:mm:ss tt").Substring(9, 2)

        Dim ReturnCalcutale As String = productionRepo.CalculateTimePPIC(prodPlanProcess, Int16.Parse(Qty.Text), Int16.Parse(Cav.Text), Int16.Parse(Ct.Text), StartDate.Text, StartTime.Text, "", "", "", False)

        'AmPm = AmPm.Substring(9, 2)
        FinishDate.Text = StartDate.Text

        If (strErrorMessage <> "") Then
            Throw New Exception(strErrorMessage)
        End If

        Dim arrCal As Array
        Dim vTime As String
        Dim vFinishTime As String
        Dim vFinishDate As String

        arrCal = ReturnCalcutale.Split("|")
        vTime = arrCal(0).ToString()
        vFinishDate = arrCal(1).ToString()
        vFinishTime = arrCal(2).ToString()


        TotalTimeAdd.Text = vTime

        FinishDate.Text = vFinishDate

        FinishTime.Text = DateTime.ParseExact(vFinishTime, "HH:mm:ss", CultureInfo.InvariantCulture).ToString("HH:mm:ss")

        Dim grvData As GridViewRow = gvData.FooterRow
        AddNewProductionPlan(grvData)
    End Sub

    Protected Sub txtQtyEdit_TextChanged(sender As Object, e As EventArgs)

        Dim grvDataEdit As GridViewRow = gvData.Rows(Session("EditRow"))
        Dim prodPlanProcess As String = CType(grvDataEdit.FindControl("lblProcess"), Label).Text

        Dim Qty As TextBox = grvDataEdit.FindControl("txtQtyEdit")
        Dim Cav As TextBox = grvDataEdit.FindControl("txtCavEdit")
        Dim Ct As TextBox = grvDataEdit.FindControl("txtCtEdit")
        Dim StartDate As TextBox = grvDataEdit.FindControl("txtStartDateEdit")
        Dim FinishDate As TextBox = grvDataEdit.FindControl("txtFinishDateEdit")
        Dim StartTime As TextBox = grvDataEdit.FindControl("txtStartTimeEdit")
        Dim FinishTime As TextBox = grvDataEdit.FindControl("txtFinishTimeEdit")
        Dim TotalTimeAdd As TextBox = grvDataEdit.FindControl("txtTotalTimeEdit")

        Dim x As String = Qty.Text

        Dim productionRepo As New ProductionPlanRepository




        'Dim AmPm As String = DateTime.ParseExact(StartTime.Text, "hh:mm:ss tt", CultureInfo.InvariantCulture).ToString("hh:mm:ss tt").Substring(9, 2)


        Dim ReturnCalcutale As String = productionRepo.CalculateTimePPIC(prodPlanProcess, Int16.Parse(Qty.Text), Int16.Parse(Cav.Text), Int16.Parse(Ct.Text), StartDate.Text, StartTime.Text, "", "", "", True)




        'AmPm = AmPm.Substring(9, 2)
        FinishDate.Text = StartDate.Text

        If (strErrorMessage <> "") Then
            Throw New Exception(strErrorMessage)
        End If

        Dim arrCal As Array
        Dim vTime As String
        Dim vFinishTime As String
        Dim vFinishDate As String

        arrCal = ReturnCalcutale.Split("|")
        vTime = arrCal(0).ToString()
        vFinishDate = arrCal(1).ToString()
        vFinishTime = arrCal(2).ToString()


        TotalTimeAdd.Text = vTime

        FinishDate.Text = vFinishDate

        FinishTime.Text = DateTime.ParseExact(vFinishTime, "HH:mm:ss", CultureInfo.InvariantCulture).ToString("HH:mm:ss")
    End Sub

    Protected Sub txtFinishTimeEdit_TextChanged(sender As Object, e As EventArgs)

        Dim grvDataEdit As GridViewRow = gvData.Rows(Session("EditRow"))
        Dim prodPlanProcess As String = CType(grvDataEdit.FindControl("lblProcess"), Label).Text

        Dim StartDate As TextBox = grvDataEdit.FindControl("txtStartDateEdit")
        Dim FinishDate As TextBox = grvDataEdit.FindControl("txtFinishDateEdit")
        Dim StartTime As TextBox = grvDataEdit.FindControl("txtStartTimeEdit")
        Dim FinishTime As TextBox = grvDataEdit.FindControl("txtFinishTimeEdit")
        Dim TotalTimeAdd As TextBox = grvDataEdit.FindControl("txtTotalTimeEdit")

        'Dim AmPm As String = DateTime.ParseExact(StartTime.Text, "hh:mm:ss tt", CultureInfo.InvariantCulture).ToString("hh:mm:ss tt").Substring(9, 2)

        Dim productionRepo As New ProductionPlanRepository


        If prodPlanProcess = "P1" Then



            Dim ReturnCalcutale As String = productionRepo.CalculateTimePPIC(prodPlanProcess, 0, 0, 0, StartDate.Text, StartTime.Text, FinishDate.Text, FinishTime.Text, "", True)

            'AmPm = AmPm.Substring(9, 2)
            FinishDate.Text = StartDate.Text

            If (strErrorMessage <> "") Then
                Throw New Exception(strErrorMessage)
            End If

            Dim arrCal As Array
            Dim vTime As String
            Dim vFinishTime As String
            Dim vFinishDate As String

            arrCal = ReturnCalcutale.Split("|")
            vTime = arrCal(0).ToString()
            vFinishDate = arrCal(1).ToString()
            vFinishTime = arrCal(2).ToString()


            TotalTimeAdd.Text = vTime

            FinishDate.Text = vFinishDate

            FinishTime.Text = DateTime.ParseExact(vFinishTime, "HH:mm:ss", CultureInfo.InvariantCulture).ToString("HH:mm:ss")
            'UpdateProductionPlanData()
        End If


        If prodPlanProcess = "P3" Then



            Dim ReturnCalcutale As String = productionRepo.CalculateTimePPIC(prodPlanProcess, 0, 0, 0, StartDate.Text, StartTime.Text, FinishDate.Text, FinishTime.Text, "", True)

            'AmPm = AmPm.Substring(9, 2)
            FinishDate.Text = StartDate.Text

            If (strErrorMessage <> "") Then
                Throw New Exception(strErrorMessage)
            End If

            Dim arrCal As Array
            Dim vTime As String
            Dim vFinishTime As String
            Dim vFinishDate As String

            arrCal = ReturnCalcutale.Split("|")
            vTime = arrCal(0).ToString()
            vFinishDate = arrCal(1).ToString()
            vFinishTime = arrCal(2).ToString()


            TotalTimeAdd.Text = vTime

            FinishDate.Text = vFinishDate

            FinishTime.Text = DateTime.ParseExact(vFinishTime, "HH:mm:ss", CultureInfo.InvariantCulture).ToString("HH:mm:ss")
            'UpdateProductionPlanData()

        End If
    End Sub

    Private Sub btnAddRow_Click(sender As Object, e As EventArgs) Handles btnAddRow.Click
        ViewState("AddRow") = "AddRow"
        gvData.ShowFooter = True
        GetData()
    End Sub


End Class