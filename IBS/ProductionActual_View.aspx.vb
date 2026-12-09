Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports ClsMaxfoss.Helpers

Public Class ProductionActual_View
    Inherits System.Web.UI.Page

    Dim strErrorMessage As String
    Dim TotalPage As Integer
    Dim editRow As Integer
    Dim dtGridView As DataTable = New DataTable
    Sub GetDataSearch()
        Try
            Dim cProductionPlan As New ClsMasterProduction
            cProductionPlan.strSearch1Actual = ViewState("Search1")
            cProductionPlan.strSearch2Actual = ViewState("Search2")
            cProductionPlan.strSearch3Actual = ViewState("Search3")
            cProductionPlan.strSearch4Actual = ViewState("Search4")
            Dim dsData As New DataSet
            If cProductionPlan.RetrieveProductionActualSearch(dsData, strErrorMessage) Then
                Dim dtResult As DataTable = New DataTable
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                dtResult = dvData.ToTable()
                dtResult = dtResult.DefaultView.ToTable()

                ViewState("dt") = dtResult
                gvData.DataSource = dtResult
                gvData.DataBind()
                RefreshTemp()
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Public Sub RefreshTemp()
        For i = 0 To gvData.Rows.Count - 1

            Dim prodActualProcess As String = DirectCast(gvData.Rows(i).FindControl("lblProcess"), Label).Text
            Dim txtQtyAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtQtyAdd"), TextBox)
            Dim lblUnit As Label = DirectCast(gvData.Rows(i).FindControl("lblUnit"), Label)
            Dim lblMaterialName As Label = DirectCast(gvData.Rows(i).FindControl("lblMaterialName"), Label)
            Dim lblItemName As Label = DirectCast(gvData.Rows(i).FindControl("lblItemName"), Label)
            Dim lblMale As Label = DirectCast(gvData.Rows(i).FindControl("lblMale"), Label)
            Dim lblFemale As Label = DirectCast(gvData.Rows(i).FindControl("lblFemale"), Label)
            Dim lblSChamber As Label = DirectCast(gvData.Rows(i).FindControl("lblSChamber"), Label)
            Dim lblMC As Label = DirectCast(gvData.Rows(i).FindControl("lblMC"), Label)
            Dim lblCav As Label = DirectCast(gvData.Rows(i).FindControl("lblCav"), Label)
            Dim lblItemStockWH As Label = DirectCast(gvData.Rows(i).FindControl("lblItemStockWH"), Label)
            Dim lblItemStockWP As Label = DirectCast(gvData.Rows(i).FindControl("lblItemStockWP"), Label)
            Dim lblQuantity As Label = DirectCast(gvData.Rows(i).FindControl("lblQuantity"), Label)
            Dim txtStartDateAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtStartDateAdd"), TextBox)
            Dim txtStartTimeAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtStartTimeAdd"), TextBox)
            Dim txtFinishDateAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtFinishDateAdd"), TextBox)
            Dim txtFinishTimeAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtFinishTimeAdd"), TextBox)
            Dim txtTotalTimeAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtTotalTimeAdd"), TextBox)
            Dim lblWO As Label = DirectCast(gvData.Rows(i).FindControl("lblWO"), Label)

            lblWO.Visible = True
            lblMale.Visible = True
            lblFemale.Visible = True
            lblSChamber.Visible = True
            lblMC.Visible = True
            lblUnit.Visible = True
            lblCav.Visible = True
            lblMaterialName.Visible = False

            If (prodActualProcess = "P1") Then
                txtQtyAdd.Visible = False
                lblUnit.Visible = False
            End If
            If (prodActualProcess = "P2") Then
                txtQtyAdd.Visible = True
                lblUnit.Visible = True
                lblItemStockWH.Visible = True
                lblItemStockWP.Visible = True
                lblQuantity.Visible = True
                lblMaterialName.Visible = True
                lblCav.Visible = False
                txtStartDateAdd.ReadOnly = False
                txtStartTimeAdd.ReadOnly = False
                txtFinishDateAdd.ReadOnly = True
                txtFinishTimeAdd.ReadOnly = True
                txtTotalTimeAdd.ReadOnly = True
            End If

            If (prodActualProcess = "P4" Or prodActualProcess = "P5") Then
                lblUnit.Visible = False
                lblWO.Visible = False
                lblFemale.Visible = False
                lblSChamber.Visible = False
                lblMC.Visible = False
                lblCav.Visible = False
                lblMC.Visible = True
                If prodActualProcess = "P4" Then
                    lblItemName.Text = "STOP"
                Else
                    lblItemName.Text = "SERVICE"
                End If
            End If
        Next

    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Dim cProductionActual As New ClsMasterProduction
            Dim dsdata1 As New DataSet
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")

                For Each Row In _
                    dsData.Tables(0).Select(
                        "Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            cProductionActual.PICByActual = Session("UserPK")
                            cProductionActual.PICDateActual = Date.Now
                            cProductionActual.PageActual = Path.GetFileName(Request.PhysicalPath).Split("_")(0) &
                                                           "_View.aspx"
                            cProductionActual.DescriptionActual = "Accessing Page " &
                                                                  Path.GetFileName(Request.PhysicalPath)
                            If Not cProductionActual.CreateAccessTrailProductionActual(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            If Not Row.Item("isEdit_GroupAccess") Then gvData.Columns(10).Visible = False
                            If Not Row.Item("isDelete_GroupAccess") Then gvData.Columns(11).Visible = False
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
                txtStartDateSearch.Text = Date.Now.AddDays(-(Now.Day) + 1).ToString("dd-MMM-yyyy")

                Dim dtToday As Date = Date.Today
                Dim dtEndOfMonth As Date = DateSerial(dtToday.Year, dtToday.Month + 1, 0)

                txtEndDateSearch.Text = dtEndOfMonth.ToString("dd-MMM-yyyy")

                ViewState("Search1") = txtWorkOrderSearch.Text
                ViewState("Search2") = txtMachineCode.Text
                ViewState("Search3") = txtStartDateSearch.Text
                ViewState("Search4") = txtEndDateSearch.Text
                ViewState("CurrentPage") = 1
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            ViewState("Search1") = txtWorkOrderSearch.Text
            ViewState("Search2") = txtMachineCode.Text
            ViewState("Search3") = txtStartDateSearch.Text
            ViewState("Search4") = txtEndDateSearch.Text
            ViewState("CurrentPage") = 1
            gvData.PageIndex = 0
            GetDataSearch()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub btnAddRow_Click(sender As Object, e As EventArgs)
        AddNewData()
        If ViewState("dt") IsNot Nothing Then
            Dim dt As DataTable = CType(ViewState("dt"), DataTable)

            If (dt IsNot Nothing) AndAlso (dt.Rows.Count > 0) Then
                gvData.Visible = True
                gvData.DataSource = dt.Copy
                gvData.DataBind()
            End If
        End If
        'RefreshTemp()
    End Sub
    Public Sub AddNewData()

        Try
            InsertPPICActualTemp()
            Dim dt As DataTable = New DataTable()
            If ViewState("dt") IsNot Nothing Then
                dt = CType(ViewState("dt"), DataTable)

            Else
                dt.Columns.Add("RowNumber")
                dt.Columns.Add("Pk_TrProductionActual")
                dt.Columns.Add("ProductionActualCode")
                dt.Columns.Add("ProductionActualProcess")
                dt.Columns.Add("WorkOrderCode")
                dt.Columns.Add("Customer")
                dt.Columns.Add("ItemCode")
                dt.Columns.Add("ItemName")
                dt.Columns.Add("StockWH")
                dt.Columns.Add("StockWP")
                dt.Columns.Add("StockSO")
                dt.Columns.Add("MaterialCode")
                dt.Columns.Add("MaterialName")
                dt.Columns.Add("Grade")
                dt.Columns.Add("Quantity")
                dt.Columns.Add("Unit")
                dt.Columns.Add("ToolingMale")
                dt.Columns.Add("Fk_MsMaleTooling")
                dt.Columns.Add("ToolingFemale")
                dt.Columns.Add("Fk_MsFemaleTooling")
                dt.Columns.Add("ChamberCode")
                dt.Columns.Add("MC")
                dt.Columns.Add("Cavity")
                dt.Columns.Add("ProdActualStartDateTime")
                dt.Columns.Add("StartDate")
                dt.Columns.Add("StartTime")
                dt.Columns.Add("ProdActualFinishDateTime")
                dt.Columns.Add("FinishDate")
                dt.Columns.Add("FinishTime")
                dt.Columns.Add("TotalTime")
                dt.Columns.Add("DeliveryDate")
                dt.Columns.Add("Remarks")
                dt.Columns.Add("Action")
                dt.Columns.Add("Fk_MsSteamChamber")
            End If

            Dim drow As DataRow = dt.NewRow()
            drow("RowNumber") = gvData.Rows.Count + 1
            drow("Pk_TrProductionActual") = ""
            drow("ProductionActualCode") = ""
            drow("ProductionActualProcess") = ""
            drow("WorkOrderCode") = ""
            drow("Customer") = ""
            drow("ItemCode") = ""
            drow("ItemName") = ""
            drow("StockWH") = ""
            drow("StockWP") = ""
            drow("MaterialCode") = ""
            drow("MaterialName") = ""
            drow("Grade") = ""
            drow("Quantity") = ""
            drow("Unit") = ""
            drow("ToolingMale") = ""
            drow("Fk_MsMaleTooling") = ""
            drow("ToolingFemale") = ""
            drow("Fk_MsFemaleTooling") = ""
            drow("ChamberCode") = ""
            drow("MC") = ""
            drow("Cavity") = ""
            drow("ProdActualStartDateTime") = ""
            drow("StartDate") = ""
            drow("StartTime") = ""
            drow("ProdActualFinishDateTime") = ""
            drow("FinishDate") = ""
            drow("FinishTime") = ""
            drow("TotalTime") = ""
            drow("Remarks") = ""
            drow("Action") = ""
            drow("Fk_MsSteamChamber") = ""
            dt.Rows.Add(drow)
            ViewState("dt") = dt

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Public Sub InsertPPICActualTemp()

        Try
            Dim dt As DataTable = New DataTable

            dt.Columns.Add("RowNumber")
            dt.Columns.Add("Pk_TrProductionActual")
            dt.Columns.Add("ProductionActualCode")
            dt.Columns.Add("ProductionActualProcess")
            dt.Columns.Add("WorkOrderCode")

            dt.Columns.Add("Customer")
            dt.Columns.Add("ItemCode")
            dt.Columns.Add("ItemName")
            dt.Columns.Add("StockWH")
            dt.Columns.Add("StockWP")

            dt.Columns.Add("MaterialCode")
            dt.Columns.Add("MaterialName")
            dt.Columns.Add("Grade")
            dt.Columns.Add("Quantity")
            dt.Columns.Add("Unit")

            dt.Columns.Add("ToolingMale")
            dt.Columns.Add("Fk_MsMaleTooling")
            dt.Columns.Add("ToolingFemale")
            dt.Columns.Add("Fk_MsFemaleTooling")
            dt.Columns.Add("ChamberCode")

            dt.Columns.Add("MC")
            dt.Columns.Add("Cavity")
            dt.Columns.Add("StartDate")
            dt.Columns.Add("StartTime")
            dt.Columns.Add("FinishDate")

            dt.Columns.Add("FinishTime")
            dt.Columns.Add("TotalTime")
            dt.Columns.Add("Remarks")
            dt.Columns.Add("Action")
            dt.Columns.Add("ProdActualStartDateTime")

            dt.Columns.Add("ProdActualFinishDateTime")
            dt.Columns.Add("Fk_MsSteamChamber")

            For i = 0 To gvData.Rows.Count - 1
                dt.Rows.Add()

                Dim lblProcess As Label = DirectCast(gvData.Rows(i).FindControl("lblProcess"), Label)
                lblProcess.Visible = True

                dt.Rows(i)(0) = DirectCast(gvData.Rows(i).FindControl("lblNo"), Label).Text
                dt.Rows(i)(1) = DirectCast(gvData.Rows(i).FindControl("lblPkTrProductionActual"), Label).Text
                dt.Rows(i)(2) = DirectCast(gvData.Rows(i).FindControl("lblProductionActualCode"), Label).Text
                dt.Rows(i)(3) = DirectCast(gvData.Rows(i).FindControl("lblProcess"), Label).Text
                dt.Rows(i)(4) = DirectCast(gvData.Rows(i).FindControl("ddlWO"), DropDownList).SelectedValue

                dt.Rows(i)(5) = DirectCast(gvData.Rows(i).FindControl("lblCustomer"), Label).Text
                dt.Rows(i)(6) = DirectCast(gvData.Rows(i).FindControl("hfItemParentCode"), HiddenField).Value
                dt.Rows(i)(7) = DirectCast(gvData.Rows(i).FindControl("lblItemName"), Label).Text
                dt.Rows(i)(8) = DirectCast(gvData.Rows(i).FindControl("lblItemStockWH"), Label).Text
                dt.Rows(i)(9) = DirectCast(gvData.Rows(i).FindControl("lblItemStockWP"), Label).Text

                dt.Rows(i)(10) = DirectCast(gvData.Rows(i).FindControl("hfMaterialCode"), HiddenField).Value
                dt.Rows(i)(11) = DirectCast(gvData.Rows(i).FindControl("lblMaterialName"), Label).Text
                dt.Rows(i)(12) = DirectCast(gvData.Rows(i).FindControl("lblGrade"), Label).Text
                dt.Rows(i)(13) = DirectCast(gvData.Rows(i).FindControl("lblQuantity"), Label).Text
                dt.Rows(i)(14) = DirectCast(gvData.Rows(i).FindControl("lblUnit"), Label).Text

                dt.Rows(i)(15) = DirectCast(gvData.Rows(i).FindControl("lblToolingMale"), Label).Text
                dt.Rows(i)(16) = DirectCast(gvData.Rows(i).FindControl("hfToolingMale"), HiddenField).Value
                dt.Rows(i)(17) = DirectCast(gvData.Rows(i).FindControl("lblToolingFemale"), Label).Text
                dt.Rows(i)(18) = DirectCast(gvData.Rows(i).FindControl("hfToolingFemale"), HiddenField).Value
                dt.Rows(i)(19) = DirectCast(gvData.Rows(i).FindControl("lblSChamber"), Label).Text

                dt.Rows(i)(20) = DirectCast(gvData.Rows(i).FindControl("lblMC"), Label).Text
                dt.Rows(i)(21) = DirectCast(gvData.Rows(i).FindControl("txtCav"), TextBox).Text
                dt.Rows(i)(22) = DirectCast(gvData.Rows(i).FindControl("txtStartDateAdd"), TextBox).Text
                dt.Rows(i)(23) = DirectCast(gvData.Rows(i).FindControl("txtStartTimeAdd"), TextBox).Text
                dt.Rows(i)(24) = DirectCast(gvData.Rows(i).FindControl("txtFinishDateAdd"), TextBox).Text

                dt.Rows(i)(25) = DirectCast(gvData.Rows(i).FindControl("txtFinishTimeAdd"), TextBox).Text
                dt.Rows(i)(26) = DirectCast(gvData.Rows(i).FindControl("lblTotalTime"), Label).Text
                dt.Rows(i)(27) = DirectCast(gvData.Rows(i).FindControl("lblRemark"), Label).Text
                dt.Rows(i)(28) = "" 'untuk action
                dt.Rows(i)(29) = DirectCast(gvData.Rows(i).FindControl("hfProdActualStartDateTime"), HiddenField).Value

                dt.Rows(i)(30) = DirectCast(gvData.Rows(i).FindControl("hfProdActualFinishDateTime"), HiddenField).Value
                dt.Rows(i)(31) = DirectCast(gvData.Rows(i).FindControl("hfChamberId"), HiddenField).Value

            Next
            ViewState.Remove("dt")
            ViewState("dt") = dt
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub

    Protected Sub gvData_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) _
        Handles gvData.RowDataBound
        Try

            'If e.Row.RowType = DataControlRowType.DataRow Then
            '    Dim txtSalesOrderNoAdd As String = DirectCast(e.Row.FindControl("lblSalesOrderCode"), Label).Text
            '    Dim prodPlanRepository As New ProductionPlanRepository
            '    Dim salesOrderList As New List(Of SalesOrderPPICModelGV)
            '    Dim soProdPlanModel As New SoItemSearchCriteria
            '    With soProdPlanModel
            '        .SOCode = txtSalesOrderNoAdd
            '        .SortOrder = "ASC"
            '        .SortColumn = "ItemParentCode"
            '        .SearchValue = ""
            '    End With
            '    salesOrderList = prodPlanRepository.RetrieveItemBySO(soProdPlanModel, strErrorMessage)
            '    If e.Row.Cells(12).Text = "Done" Then
            '        e.Row.Cells(14).Enabled = False
            '    End If


            '    Dim item As String = e.Row.Cells(0).Text
            '    For Each button As Button In e.Row.Cells(2).Controls.OfType(Of Button)()
            '        If button.CommandName = "Delete" Then
            '            button.Attributes("onclick") = "if(!confirm('Do you want to delete row ?')){ return false; };"
            '        End If
            '    Next
            'End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnCheckConflicted_Click(sender As Object, e As EventArgs) Handles btnCheckConflicted.Click
        Try

        Catch ex As Exception
            ApplicationLogger.Error("btnCheckConflicted_Click", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try

        Catch ex As Exception
            ApplicationLogger.Error("btnSave_Click", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

#Region "TrWorkOrderdetail"

    Private Function BindWorkOrderDetailByProdActHeaderId(prodActHeaderId As Long) As List(of TrProductionActualDetail)
        return new ProductionActualRepository().GetProductionActualDetailByPkId(prodActHeaderId)
    End Function

    Protected Sub gvDataDetail_OnRowCreated(sender As Object, e As GridViewRowEventArgs)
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
                headerCell.Text = "Hasil Produksi"
                headerCell.ColumnSpan = 4
                headerGridRow.Cells.Add(headerCell)

                headerCell = New TableCell()
                headerCell.ColumnSpan = 1
                headerGridRow.Cells.Add(headerCell)

                dim gvDataDetail as GridView = sender
                gvDataDetail.Controls(0).Controls.AddAt(0, headerGridRow)

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvDataDetail_OnRowDataBound(sender As Object, e As GridViewRowEventArgs)
        Try
            if e.Row.RowType = DataControlRowType.DataRow
                dim currRowData as TrProductionActualDetail = e.Row.DataItem
                dim trProdActHeader as TrProductionActualHeader =
                        new ProductionActualRepository().GetProductionActualHeaderByPkId(
                            currRowData.Fk_TrProductionActualHeader)
                If (trProdActHeader.Status = "Done")
                    dim lnkBtnEdit as LinkButton = e.Row.Cells(12).FindControl("lnkBtnEdit")

                    lnkBtnEdit.Enabled = false
                End If
            End If
        Catch ex As Exception
            ApplicationLogger.Error("gvDataDetail_OnRowDataBound", ex)
        End Try
    End Sub

    Protected Sub gvDataDetail_OnRowCommand(sender As Object, e As GridViewCommandEventArgs)
        Try
            if e.CommandName = "CancelDetail" Then
                dim editRow as integer = cint(e.CommandArgument)

                Dim gvDetailData As GridViewRow = CType(sender, GridView).Rows(editRow)
                SwitchDetailRow(gvDetailData, false)
            else if e.CommandName = "EditDetail" Then
                dim editRow as integer = cint(e.CommandArgument)

                Dim gvDetailData As GridViewRow = CType(sender, GridView).Rows(editRow)
                SwitchDetailRow(gvDetailData, true)
            else if e.CommandName = "UpdateDetail" Then
                dim editRow as integer = cint(e.CommandArgument)

                Dim gvDetailData As GridViewRow = CType(sender, GridView).Rows(editRow)

                UpdateCurrentDetailRow(gvDetailData)
                SwitchDetailRow(gvDetailData, false)

                dim lblPkProductionActualDetailId as Label = gvDetailData.FindControl("lblPkProductionActualDetailId")
                dim prodActDetail as TrProductionActualDetail =
                        new ProductionActualRepository().GetProductionActualDetailById(
                            CLng(lblPkProductionActualDetailId.Text))

                dim gvRebind as GridView = sender
                gvRebind.DataSource =
                    new ProductionActualRepository().GetProductionActualDetailByPkId(
                        prodActDetail.Fk_TrProductionActualHeader)
                gvRebind.DataBind()
            End If
        Catch ex As Exception
            ApplicationLogger.Error("gvDataDetail_OnRowCommand", ex)
        End Try
    End Sub

    Private Sub UpdateCurrentDetailRow(gvDetailData As GridViewRow)
        'Id 
        dim lblPkProductionActualDetailId as Label = gvDetailData.FindControl("lblPkProductionActualDetailId")

        '----Start Date
        dim txtStartDateEdit as TextBox = gvDetailData.FindControl("txtStartDateEdit")

        '----Start Time
        dim txtStartTimeEdit as TextBox = gvDetailData.FindControl("txtStartTimeEdit")

        '----Finish Date
        dim txtFinishDateEdit as TextBox = gvDetailData.FindControl("txtFinishDateEdit")

        '----Finish Time
        dim txtFinishTimeEdit as TextBox = gvDetailData.FindControl("txtFinishTimeEdit")

        '----Total Time
        dim txtTotalTimeEdit as TextBox = gvDetailData.FindControl("txtTotalTimeEdit")

        '----Counter Start
        dim txtProdResultCounterStart as TextBox = gvDetailData.FindControl("txtProdResultCounterStart")

        '----Counter Finish
        dim txtProdResultCounterFinish as TextBox = gvDetailData.FindControl("txtProdResultCounterFinish")

        '----NG
        dim txtProdResultNG as TextBox = gvDetailData.FindControl("txtProdResultNG")

        '----FG
        dim txtProdResultFG as TextBox = gvDetailData.FindControl("txtProdResultFG")

        dim trProdActDetail as TrProductionActualDetail =
                new ProductionActualRepository().GetProductionActualDetailById(Clng(lblPkProductionActualDetailId.Text))
        with trProdActDetail
            .DurationStartDateTime = CommonHelper.BuildDateTimeFromSeparatedDate(txtStartDateEdit.Text,
                                                                                 txtStartTimeEdit.Text)
            .DurationFinishDateTime = CommonHelper.BuildDateTimeFromSeparatedDate(txtFinishDateEdit.Text,
                                                                                  txtFinishTimeEdit.Text)
            .TotalTime = txtTotalTimeEdit.Text
            .ProdResultCounterStart = txtProdResultCounterStart.Text
            .ProdResultCounterFinish = txtProdResultCounterFinish.Text
            .ProdResultNG = txtProdResultNG.Text
            .ProdResultFG = txtProdResultFG.Text
        End With

        dim prodActRepo as new ProductionActualRepository()
        prodActRepo.UpdateProdActualDetail(trProdActDetail, Session("UserPK"))
    End Sub

    Private Sub SwitchDetailRow(gvDetailData As GridViewRow, isEditMode As Boolean)
        '----Start Date
        dim lblStartDate as label = gvDetailData.FindControl("lblStartDate")
        dim txtStartDateEdit as TextBox = gvDetailData.FindControl("txtStartDateEdit")
        lblStartDate.Visible = not isEditMode
        txtStartDateEdit.Visible = isEditMode

        '----Start Time
        dim lblStartTime as label = gvDetailData.FindControl("lblStartTime")
        dim txtStartTimeEdit as TextBox = gvDetailData.FindControl("txtStartTimeEdit")
        lblStartTime.Visible = not isEditMode
        txtStartTimeEdit.Visible = isEditMode

        '----Finish Date
        dim lblFinishDate as label = gvDetailData.FindControl("lblFinishDate")
        dim txtFinishDateEdit as TextBox = gvDetailData.FindControl("txtFinishDateEdit")
        lblFinishDate.Visible = not isEditMode
        txtFinishDateEdit.Visible = isEditMode

        '----Finish Time
        dim lblFinishTime as label = gvDetailData.FindControl("lblFinishTime")
        dim txtFinishTimeEdit as TextBox = gvDetailData.FindControl("txtFinishTimeEdit")
        lblFinishTime.Visible = not isEditMode
        txtFinishTimeEdit.Visible = isEditMode

        '----Total Time
        dim lblTotalTime as label = gvDetailData.FindControl("lblTotalTime")
        dim txtTotalTimeEdit as TextBox = gvDetailData.FindControl("txtTotalTimeEdit")
        lblTotalTime.Visible = not isEditMode
        txtTotalTimeEdit.Visible = isEditMode

        '----Counter Start
        dim lblProdResultCounterStart as label = gvDetailData.FindControl("lblProdResultCounterStart")
        dim txtProdResultCounterStart as TextBox = gvDetailData.FindControl("txtProdResultCounterStart")
        lblProdResultCounterStart.Visible = not isEditMode
        txtProdResultCounterStart.Visible = isEditMode

        '----Counter Finish
        dim lblProdResultCounterFinish as label = gvDetailData.FindControl("lblProdResultCounterFinish")
        dim txtProdResultCounterFinish as TextBox = gvDetailData.FindControl("txtProdResultCounterFinish")
        lblProdResultCounterFinish.Visible = not isEditMode
        txtProdResultCounterFinish.Visible = isEditMode

        '----NG
        dim lblProdResultNG as label = gvDetailData.FindControl("lblProdResultNG")
        dim txtProdResultNG as TextBox = gvDetailData.FindControl("txtProdResultNG")
        lblProdResultNG.Visible = not isEditMode
        txtProdResultNG.Visible = isEditMode

        '----FG
        dim lblProdResultFG as label = gvDetailData.FindControl("lblProdResultFG")
        dim txtProdResultFG as TextBox = gvDetailData.FindControl("txtProdResultFG")
        lblProdResultFG.Visible = not isEditMode
        txtProdResultFG.Visible = isEditMode

        '----Button
        dim lnkBtnEdit as LinkButton = gvDetailData.FindControl("lnkBtnEdit")
        dim lnkBtnUpdate as LinkButton = gvDetailData.FindControl("lnkBtnUpdate")
        dim lnkBtnCancel as LinkButton = gvDetailData.FindControl("lnkBtnCancel")
        lnkBtnEdit.Visible = not isEditMode
        lnkBtnUpdate.Visible = isEditMode
        lnkBtnCancel.Visible = isEditMode
    End Sub

#end Region

#Region "Work Order Popup"

    Private Sub BindWorkOrderData(searchCriteria as WorkOrderPopUpSearchModel)

        Try
            dim woRepo as new WorkOrderRepository

            dim woList as new List(Of WorkOrderPopUpModel)
            woList = woRepo.RetrieveWorkOrderDatas(searchCriteria, strErrorMessage)

            if strErrorMessage <> "" Then
                Throw New Exception(strErrorMessage)
            Else
                grvWOData.DataSource = woList
                grvWOData.DataBind()

                grvWOData.AllowPaging = True
                grvWOData.PageSize = 10
            End If
        Catch ex As Exception
            ApplicationLogger.Error("BindWorkOrderData", ex)
            Throw
        End Try
    End Sub

    Protected Sub btnSearchWOCode_OnClick(sender As Object, e As EventArgs)
        Try
            dim searchCriteria as new WorkOrderPopUpSearchModel
            with searchCriteria
                .SearchValue = If(ddlSearchBy.SelectedIndex = 0, "", txtSearchBy.Text)
            End With

            BindWorkOrderData(searchCriteria)

            mpeWOCode.Show()
            updPnlWOCode.Update()
        Catch ex As Exception
            ApplicationLogger.Error("btnSearchWOCode_OnClick", ex)
            Throw
        End Try
    End Sub

    Protected Sub ddlSearchBy_OnSelectedIndexChanged(sender As Object, e As EventArgs)
        Try
            if (ddlSearchBy.SelectedIndex = 0) Then
                txtSearchBy.Text = ""

                BindWorkOrderData(new WorkOrderPopUpSearchModel())
            Else
                txtSearchBy.Text = ""
            End If

            mpeWOCode.Show()
            updPnlWOCode.Update()
        Catch ex As Exception
            ApplicationLogger.Error("ddlSearchBy_OnSelectedIndexChanged", ex)
            Throw
        End Try
    End Sub

    Protected Sub grvWOData_OnSelectedIndexChanged(sender As Object, e As EventArgs)
        Try
            dim trWoHeader as new TrWorkOrderHeader
            trWoHeader = new WorkOrderRepository().RetrieveWorkOrderHeaderById(CType(grvWOData.DataKeys(0).Value, long))

            dim prodActRepo as new ProductionActualRepository()
            prodActRepo.Save(trWoHeader, Session("UserPK"), strErrorMessage)

            mpeWOCode.Hide()

            If (strErrorMessage <> "") Then
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            ApplicationLogger.Error("grvWOData_OnSelectedIndexChanged", ex)
            Throw
        End Try
    End Sub

#End Region
End Class