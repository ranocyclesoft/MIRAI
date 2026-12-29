Imports ClsMaxfoss
Imports System.IO
Imports System.Globalization
Imports System.ComponentModel
Imports Newtonsoft.Json
Imports System.Web.Services
Public Class ProductionPlan_View
    Inherits System.Web.UI.Page

    Dim strErrorMessage As String
    Dim TotalPage As Integer
    Dim editRow As Integer
    Dim dtGridView As DataTable = New DataTable

    Sub GetDataSearch()
        Try
            Dim cProductionPlan As New ClsMasterProduction
            cProductionPlan.SearchTermPlan = " AND a.isActive = 1"
            cProductionPlan.CurrentPagePlan = ViewState("CurrentPage")
            cProductionPlan.strSearch1Plan = ViewState("Search1")
            cProductionPlan.strSearch2Plan = ViewState("Search2")
            cProductionPlan.strSearch3Plan = ViewState("Search3")
            cProductionPlan.strSearch4Plan = ViewState("Search4")
            cProductionPlan.strSearch5Plan = ViewState("Search5")
            cProductionPlan.strSearch6Plan = ViewState("Search6")
            cProductionPlan.OrderTermPlan = "MC ASC, StartDate ASC, WorkOrderCode DESC"
            Dim dsData As New DataSet
            If cProductionPlan.RetrieveProductionPlanSearch(dsData, strErrorMessage) Then
                Dim dtResult As DataTable = New DataTable
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                dtResult = dvData.ToTable()
                dtResult.DefaultView.Sort = "MC ASC, WorkOrderCode ASC"
                dtResult = dtResult.DefaultView.ToTable()

                ViewState("dtGrid") = dtResult
                ViewState("dt") = dtResult
                gvData.DataSource = dtResult
                gvData.DataBind()

                'SortOrderGrid()
                'Optimize()
                RefreshTemp()
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Private Sub SortOrderGrid()
        Dim errorMsg As String = ""
        Try

            ' optimasi : memajukan jadwal / push
            Dim Row As DataRow
            Dim dt As DataTable = New DataTable
            Dim dt2 As DataTable = New DataTable
            Dim dt3 As DataTable = New DataTable
            dt.Columns.Add("Pk_TrProductionPlan", GetType(Int64))
            dt.Columns.Add("ProductionPlanCode", GetType(String))
            dt.Columns.Add("ProductionPlanProcess", GetType(String))
            dt.Columns.Add("SalesOrderCode", GetType(String))
            dt.Columns.Add("Customer", GetType(String))

            dt.Columns.Add("ItemCode", GetType(String))
            dt.Columns.Add("ItemName", GetType(String))
            dt.Columns.Add("MaterialCode", GetType(String))
            dt.Columns.Add("MaterialName", GetType(String))
            dt.Columns.Add("Grade", GetType(String))
            dt.Columns.Add("Quantity", GetType(String))

            dt.Columns.Add("Unit", GetType(String))
            dt.Columns.Add("ToolingMale", GetType(String))
            dt.Columns.Add("ToolingFemale", GetType(String))
            dt.Columns.Add("ChamberCode", GetType(String))
            dt.Columns.Add("MC", GetType(String))

            dt.Columns.Add("Cavity", GetType(String))
            dt.Columns.Add("CycleTime", GetType(String))
            dt.Columns.Add("ProdPlanStartDateTime", GetType(DateTime))
            dt.Columns.Add("StartDate", GetType(String))
            dt.Columns.Add("StartTime", GetType(String))

            dt.Columns.Add("ProdPlanFinishDateTime", GetType(DateTime))
            dt.Columns.Add("FinishDate", GetType(String))
            dt.Columns.Add("FinishTime", GetType(String))
            dt.Columns.Add("TotalTime", GetType(String))
            dt.Columns.Add("DeliveryDate", GetType(String))


            dt.Columns.Add("Remarks", GetType(String))
            dt.Columns.Add("StockSO", GetType(String))
            dt.Columns.Add("StockWH", GetType(String))
            dt.Columns.Add("StockWP", GetType(String))
            dt.Columns.Add("RowNumber", GetType(Int64))
            dt.Columns.Add("WorkOrderCode", GetType(String))

            dt.Columns.Add("Fk_MsMaleTooling", GetType(String))
            dt.Columns.Add("Fk_MsFemaleTooling", GetType(String))
            dt.Columns.Add("Fk_MsSteamChamber", GetType(String))

            dt2.Columns.Add("Pk_TrProductionPlan", GetType(Int64))
            dt2.Columns.Add("ProductionPlanCode", GetType(String))
            dt2.Columns.Add("ProductionPlanProcess", GetType(String))
            dt2.Columns.Add("SalesOrderCode", GetType(String))
            dt2.Columns.Add("Customer", GetType(String))

            dt2.Columns.Add("ItemCode", GetType(String))
            dt2.Columns.Add("ItemName", GetType(String))
            dt2.Columns.Add("MaterialCode", GetType(String))
            dt2.Columns.Add("MaterialName", GetType(String))
            dt2.Columns.Add("Grade", GetType(String))
            dt2.Columns.Add("Quantity", GetType(String))

            dt2.Columns.Add("Unit", GetType(String))
            dt2.Columns.Add("ToolingMale", GetType(String))
            dt2.Columns.Add("ToolingFemale", GetType(String))
            dt2.Columns.Add("ChamberCode", GetType(String))
            dt2.Columns.Add("MC", GetType(String))

            dt2.Columns.Add("Cavity", GetType(String))
            dt2.Columns.Add("CycleTime", GetType(String))
            dt2.Columns.Add("ProdPlanStartDateTime", GetType(DateTime))
            dt2.Columns.Add("StartDate", GetType(String))
            dt2.Columns.Add("StartTime", GetType(String))

            dt2.Columns.Add("ProdPlanFinishDateTime", GetType(DateTime))
            dt2.Columns.Add("FinishDate", GetType(String))
            dt2.Columns.Add("FinishTime", GetType(String))
            dt2.Columns.Add("TotalTime", GetType(String))
            dt2.Columns.Add("DeliveryDate", GetType(String))

            dt2.Columns.Add("Remarks", GetType(String))
            dt2.Columns.Add("StockSO", GetType(String))
            dt2.Columns.Add("StockWH", GetType(String))
            dt2.Columns.Add("StockWP", GetType(String))
            dt2.Columns.Add("RowNumber", GetType(Int64))
            dt2.Columns.Add("WorkOrderCode", GetType(String))

            dt2.Columns.Add("Fk_MsMaleTooling", GetType(String))
            dt2.Columns.Add("Fk_MsFemaleTooling", GetType(String))
            dt2.Columns.Add("Fk_MsSteamChamber", GetType(String))

            '--
            dt3.Columns.Add("Pk_TrProductionPlan", GetType(Int64))
            dt3.Columns.Add("ProductionPlanCode", GetType(String))
            dt3.Columns.Add("ProductionPlanProcess", GetType(String))
            dt3.Columns.Add("SalesOrderCode", GetType(String))
            dt3.Columns.Add("Customer", GetType(String))

            dt3.Columns.Add("ItemCode", GetType(String))
            dt3.Columns.Add("ItemName", GetType(String))
            dt3.Columns.Add("MaterialCode", GetType(String))
            dt3.Columns.Add("MaterialName", GetType(String))
            dt3.Columns.Add("Grade", GetType(String))
            dt3.Columns.Add("Quantity", GetType(String))

            dt3.Columns.Add("Unit", GetType(String))
            dt3.Columns.Add("ToolingMale", GetType(String))
            dt3.Columns.Add("ToolingFemale", GetType(String))
            dt3.Columns.Add("ChamberCode", GetType(String))
            dt3.Columns.Add("MC", GetType(String))

            dt3.Columns.Add("Cavity", GetType(String))
            dt3.Columns.Add("CycleTime", GetType(String))
            dt3.Columns.Add("ProdPlanStartDateTime", GetType(DateTime))
            dt3.Columns.Add("StartDate", GetType(String))
            dt3.Columns.Add("StartTime", GetType(String))

            dt3.Columns.Add("ProdPlanFinishDateTime", GetType(DateTime))
            dt3.Columns.Add("FinishDate", GetType(String))
            dt3.Columns.Add("FinishTime", GetType(String))
            dt3.Columns.Add("TotalTime", GetType(String))
            dt3.Columns.Add("DeliveryDate", GetType(String))

            dt3.Columns.Add("Remarks", GetType(String))
            dt3.Columns.Add("StockSO", GetType(String))
            dt3.Columns.Add("StockWH", GetType(String))
            dt3.Columns.Add("StockWP", GetType(String))
            dt3.Columns.Add("RowNumber", GetType(Int64))
            dt3.Columns.Add("WorkOrderCode", GetType(String))

            dt3.Columns.Add("Fk_MsMaleTooling", GetType(String))
            dt3.Columns.Add("Fk_MsFemaleTooling", GetType(String))
            dt3.Columns.Add("Fk_MsSteamChamber", GetType(String))

            'tampung finish time  
            Dim txtStartDateAdd As String
            Dim txtStartTimeAdd As String
            Dim txtFinishDateAdd As String
            Dim txtFinishTimeAdd As String

            'tampung NoSO
            Dim NewStartDate As String = ""
            Dim NewStartTime As String = ""
            Dim NewFinishDate As String = ""
            Dim NewFinishTime As String = ""

            Dim TempStartDateP1 As String = ""
            Dim TempStartTimeP1 As String = ""
            Dim TempFinishDateP1 As String = ""
            Dim TempFinishTimeP1 As String = ""

            Dim TempStartDateP2 As String = ""
            Dim TempStartTimeP2 As String = ""
            Dim TempFinishDateP2 As String = ""
            Dim TempFinishTimeP2 As String = ""

            Dim TempStartDateP3 As String = ""
            Dim TempStartTimeP3 As String = ""
            Dim TempFinishDateP3 As String = ""
            Dim TempFinishTimeP3 As String = ""

            Dim TempStartDateP4 As String = ""
            Dim TempStartTimeP4 As String = ""
            Dim TempFinishDateP4 As String = ""
            Dim TempFinishTimeP4 As String = ""

            Dim updStartDateP4 As String = ""
            Dim updStartTimeP4 As String = ""
            Dim isP4 As Boolean = False
            Dim IdP4 As String = ""
            Dim MCP4 As String = ""

            Dim TS As New TimeSpan()
            Dim LastMC As String = ""
            Dim LastWO As String = ""
            Dim LastProc As String = ""
            Dim TempWO As String = ""
            Dim WOP2 As String
            Dim Sort As String = ""

            'ambil nomor WO dahulu yg start timenya lbh awal, lalu loop per nomor WO/grouping
            ' Grouping WO dahulu
            Dim DTWorkOrder As New DataTable
            Dim DTProc As New DataTable
            Dim DTMC As New DataTable
            Dim Row_ As DataRow
            Dim Rowx As DataRow
            Dim WOSplit As String = ""
            DTWorkOrder.Columns.Add("WorkOrderCode", GetType(String))
            DTWorkOrder.Columns.Add("MC", GetType(String))
            DTWorkOrder.Columns.Add("ProdPlanStartDateTime", GetType(DateTime))
            DTWorkOrder.Columns.Add("ProdPlanFinishDateTime", GetType(DateTime))

            DTMC.Columns.Add("MC", GetType(String))
            DTMC.Columns.Add("ProdPlanStartDateTime", GetType(DateTime))

            Dim DTSource As DataTable = ViewState("dtGrid")
            DTSource.DefaultView.Sort = "MC ASC"

            For a As Integer = 0 To gvData.Rows.Count - 1

                Dim WO_ As TextBox = DirectCast(gvData.Rows(a).FindControl("txtWO"), TextBox)
                Dim Proc_ As DropDownList = DirectCast(gvData.Rows(a).FindControl("ddlProcessAdd"), DropDownList)
                Dim MC_ As TextBox = DirectCast(gvData.Rows(a).FindControl("txtMcAdd"), TextBox)
                Dim ddate As TextBox = DirectCast(gvData.Rows(a).FindControl("txtStartDateAdd"), TextBox)
                Dim dtime As TextBox = DirectCast(gvData.Rows(a).FindControl("txtStartTimeAdd"), TextBox)
                Dim fdate As TextBox = DirectCast(gvData.Rows(a).FindControl("txtFinishDateAdd"), TextBox)
                Dim ftime As TextBox = DirectCast(gvData.Rows(a).FindControl("txtFinishTimeAdd"), TextBox)

                If LastWO <> WO_.Text Then

                    Row_ = DTWorkOrder.NewRow

                    Row_(0) = WO_.Text
                    Row_(1) = MC_.Text
                    Row_(2) = Convert.ToDateTime(ddate.Text + " " + dtime.Text)
                    Row_(3) = Convert.ToDateTime(fdate.Text + " " + ftime.Text)
                    LastWO = WO_.Text
                    LastProc = Proc_.Text
                    DTWorkOrder.Rows.Add(Row_)
                End If

                ' get insert to DTMC
            Next
            Dim sortedDT = (From rowww In DTWorkOrder.AsEnumerable()
                            Order By rowww.Field(Of DateTime)("ProdPlanStartDateTime") Ascending
                            Select rowww).CopyToDataTable()

            If DTSource.Rows.Count > 0 Then
                'kelompokan permesin
                For Each DtRow As DataRow In DTSource.Rows
                    If Not String.IsNullOrWhiteSpace(DtRow("MC").ToString) Then
                        Row_ = DTMC.NewRow
                        Row_(0) = DtRow("MC").ToString
                        Row_(1) = Convert.ToDateTime(DtRow("StartDate").ToString + " " + DtRow("StartTime").ToString)
                        LastMC = DtRow("MC").ToString
                        DTMC.DefaultView.Sort = "MC ASC"
                        If DTMC.DefaultView.Find(LastMC) = -1 Then
                            'The ID value does Not exist. 
                            DTMC.Rows.Add(Row_)
                        Else
                            'At least one row exists with that ID value.
                        End If

                    End If
                Next

                'looping sebanyak jumlah mesin
                For Each McRow As DataRow In DTMC.Rows
                    Dim mcx_ As String = McRow("MC").ToString
                    'sortir didalam looping per-mesin
                    For i As Integer = 0 To gvData.Rows.Count - 1
                        Dim NewTotalTime As String = DirectCast(gvData.Rows(i).FindControl("txtTotalTimeAdd"), TextBox).Text
                        Dim txtSalesOrderNoAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox)
                        Dim ddlProcessAdd As DropDownList = DirectCast(gvData.Rows(i).FindControl("ddlProcessAdd"), DropDownList)
                        Dim cav As String = DirectCast(gvData.Rows(i).FindControl("txtCavAdd"), TextBox).Text
                        Dim ct As String = DirectCast(gvData.Rows(i).FindControl("txtCtAdd"), TextBox).Text
                        Dim qtyadd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtQtyAdd"), TextBox)
                        Dim qty As Integer = If(qtyadd.Text = "", 0, CType(qtyadd.Text, Integer))
                        Dim QtySO As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockSO"), Label).Text
                        Dim QtyWO As String = DirectCast(gvData.Rows(i).FindControl("lblQty"), Label).Text
                        Dim ddeliveryDate As String = DirectCast(gvData.Rows(i).FindControl("txtDeliveryDateAdd"), TextBox).Text
                        Dim mcx As String = DirectCast(gvData.Rows(i).FindControl("txtMcAdd"), TextBox).Text
                        Dim txtWO As TextBox = DirectCast(gvData.Rows(i).FindControl("txtWO"), TextBox)
                        Dim hdnWO As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfWO"), HiddenField)

                        txtStartDateAdd = DirectCast(gvData.Rows(i).FindControl("txtStartDateAdd"), TextBox).Text
                        txtStartTimeAdd = DirectCast(gvData.Rows(i).FindControl("txtStartTimeAdd"), TextBox).Text
                        txtFinishDateAdd = DirectCast(gvData.Rows(i).FindControl("txtFinishDateAdd"), TextBox).Text
                        txtFinishTimeAdd = DirectCast(gvData.Rows(i).FindControl("txtFinishTimeAdd"), TextBox).Text

                        NewStartDate = txtStartDateAdd
                        NewStartTime = txtStartTimeAdd

                        NewFinishDate = txtFinishDateAdd
                        NewFinishTime = txtFinishTimeAdd

                        Row = dt.NewRow

                        Dim lblNo As Label = DirectCast(gvData.Rows(i).FindControl("lblNo"), Label)
                        Dim lblPkTrProductionPlanId As Label = DirectCast(gvData.Rows(i).FindControl("lblPkTrProductionPlanId"), Label)
                        Dim lblProductionPlanCode As Label = DirectCast(gvData.Rows(i).FindControl("lblProductionPlanCode"), Label)
                        Dim txtCustomerAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtCustomerAdd"), TextBox)
                        Dim itemName As String
                        Dim itemCode As String

                        Dim itemParent As MsItemParent = If(itemName = "", Nothing, ItemRepository.GetItemParentByItemCode(itemCode))
                        Dim itemCategory As New MsItemCategory
                        If (Not itemParent Is Nothing) Then
                            itemCategory = ItemRepository.GetItemCategoryById(itemParent.Fk_MsItemCategory)
                        End If

                        Dim StockSO As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockSO"), Label).Text
                        Dim StockWH As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockWH"), Label).Text
                        Dim StockWP As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockWP"), Label).Text

                        Dim materialCode As String = DirectCast(gvData.Rows(i).FindControl("ddlMaterial"), DropDownList).SelectedValue
                        Dim materialName As String = DirectCast(gvData.Rows(i).FindControl("ddlMaterial"), DropDownList).Text
                        Dim materialGrade As String = DirectCast(gvData.Rows(i).FindControl("lblGradeAdd"), Label).Text

                        Dim soNo As String = IIf(DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox).Text = "", Session("txtSalesOrderP4"), DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox).Text)
                        Dim pkSoId As Integer = If(soNo = "", 0, SalesOrderRepository.GetSalesOrderHeaderBySOCode(soNo).PK_TrSalesOrderHeader)

                        Dim soDetail As TrSalesOrderDetail = If(pkSoId = 0, Nothing, SalesOrderRepository.GetSalesOrderDetailById(pkSoId))
                        Dim msUom As MsUom = If(soDetail Is Nothing, Nothing, UomRepository.GetMsUomById(soDetail.Fk_MsUOM))

                        Dim hfToolingIdMale As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfToolingIdMale"), HiddenField)
                        Dim toolingMale As String = DirectCast(gvData.Rows(i).FindControl("txtMaleAdd"), TextBox).Text

                        Dim hfToolingIdFemale As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfToolingIdFemale"), HiddenField)
                        Dim toolingFemale As String = DirectCast(gvData.Rows(i).FindControl("txtFemaleAdd"), TextBox).Text


                        Dim mc As String = DirectCast(gvData.Rows(i).FindControl("txtMcAdd"), TextBox).Text
                        Dim hfMCId As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfMCId"), HiddenField)
                        Dim machine As MsMachineChamber = If(mc = "", New MsMachineChamber, MsMachineRepository.GetMachineByCode(mc))
                        Dim machineId As Long = If(mc = "", 0, machine.Pk_MsMachineChamber)

                        Dim hfChamberId As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfChamberId"), HiddenField)
                        Dim sChamber As String = machine.Fk_MsChamber.ToString
                        Dim txtSChamberAdd As String = DirectCast(gvData.Rows(i).FindControl("txtSChamberAdd"), TextBox).Text


                        Dim startDate As DateTime = CType(NewStartDate, DateTime)
                        Dim startTime As DateTime = CType(NewStartTime, DateTime)
                        Dim prodStartDate As DateTime = New DateTime(startDate.Year, startDate.Month, startDate.Day, startTime.Hour,
                                                                     startTime.Minute, startTime.Second)

                        Dim finishDate As DateTime = CType(NewFinishDate, DateTime)
                        Dim finishTime As DateTime = CType(NewFinishTime, DateTime)
                        Dim prodFinishDate As DateTime = New DateTime(finishDate.Year, finishDate.Month, finishDate.Day,
                                                                      finishTime.Hour, finishTime.Minute, finishTime.Second)

                        If ddeliveryDate = "" Then
                            ddeliveryDate = "1900-01-01"
                        End If

                        Dim deliveryDate As DateTime = CType(ddeliveryDate, DateTime)

                        Dim remarks As String = DirectCast(gvData.Rows(i).FindControl("txtRemarkAdd"), TextBox).Text

                        'samakan nomor WO dahulu

                        If mcx_ = mcx Then
                            If ddlProcessAdd.Text = "P2" Then
                                TempStartDateP2 = txtStartDateAdd
                                TempStartTimeP2 = txtStartTimeAdd
                                TempFinishDateP2 = txtFinishDateAdd
                                TempFinishTimeP2 = txtFinishTimeAdd
                                WOP2 = txtWO.Text
                            End If

                            If ddlProcessAdd.Text = "P4" Or ddlProcessAdd.Text = "P5" Then
                                isP4 = True
                                MCP4 = mcx
                                itemName = ""
                                itemCode = ""
                                IdP4 = lblPkTrProductionPlanId.Text
                            Else
                                itemName = SelectedPlanText(DirectCast(gvData.Rows(i).FindControl("ddlProduct"), DropDownList))
                                itemCode = If(itemName = "", "", ItemRepository.GetItemParentByItemName(itemName).ItemParentCode)
                            End If

                            If Not String.IsNullOrWhiteSpace(lblPkTrProductionPlanId.Text) Then
                                Row(0) = Convert.ToInt64(lblPkTrProductionPlanId.Text)
                            End If
                            Row(1) = lblProductionPlanCode.Text
                            Row(2) = ddlProcessAdd.Text
                            Row(3) = txtSalesOrderNoAdd.Text
                            Row(4) = txtCustomerAdd.Text

                            Row(5) = itemCode
                            Row(6) = itemName
                            Row(7) = materialCode
                            Row(8) = materialName
                            Row(9) = materialGrade

                            Row(10) = qty

                            If (Not msUom Is Nothing) Then
                                If msUom.pk_MsUoM > 0 Then
                                    Row(11) = msUom.UoMName
                                End If
                            Else
                                Row(11) = 0
                            End If

                            Row(12) = toolingMale 'toolingMale.ToolingName
                            Row(13) = toolingFemale ' toolingFemale.ToolingName
                            Row(14) = txtSChamberAdd
                            Row(15) = mc

                            Row(16) = cav
                            Row(17) = ct
                            Row(18) = prodStartDate
                            Row(19) = startDate.ToString("dd-MMM-yyyy")
                            Row(20) = startTime.ToString("HH:mm:ss")

                            Row(21) = prodFinishDate
                            Row(22) = finishDate.ToString("dd-MMM-yyyy")
                            Row(23) = finishTime.ToString("HH:mm:ss")
                            Row(24) = NewTotalTime
                            Row(25) = deliveryDate.ToString("dd-MMM-yyyy")

                            Row(26) = remarks

                            If ddlProcessAdd.Text = "P2" Then
                                Row(27) = If(StockSO = "", 0, StockSO)  'TODO: sepertinya Qty + 10% Qty SO
                                Row(28) = If(StockWH = "", 0, StockWH)
                                Row(29) = If(StockWP = "", 0, StockWP)
                            Else
                                Row(27) = 0
                                Row(28) = 0
                                Row(29) = 0
                            End If
                            Row(30) = Convert.ToInt64(lblNo.Text)
                            If ddlProcessAdd.Text = "P4" Or ddlProcessAdd.Text = "P5" Then
                                Row(31) = hdnWO.Value
                            Else
                                Row(31) = txtWO.Text
                            End If
                            Row(32) = hfToolingIdMale.Value
                            Row(33) = hfToolingIdFemale.Value
                            Row(34) = hfChamberId.Value

                            dt.Rows.Add(Row)
                        End If

                    Next
                    dt = (From rowww In dt.AsEnumerable()
                          Order By rowww.Field(Of DateTime)("ProdPlanStartDateTime") Ascending
                          Select rowww).CopyToDataTable()

                    If dt.Rows.Count > 0 Then
                        Dim isP2 As Boolean = False
                        Dim isP3 As Boolean = False
                        Dim isInsert As Boolean = False
                        ' Urutkan P4/p5/p1 berdasarkan waktu, untuk menentukan posisi P4/P5 dan P1 ada diposisi time yg mana
                        'Buat datatable temp DTProces yg berisi P4/P5 dan P1 berdasarkan waktu
                        Dim DTProces As New DataTable
                        Dim DTP4P5 As New DataTable
                        Dim nextRowP4_P5() As DataRow
                        Dim nextprocxP4_P5 As String

                        'filter by WO
                        dt.DefaultView.RowFilter = "ProductionPlanProcess = 'P1' OR ProductionPlanProcess = 'P4' OR ProductionPlanProcess = 'P5'"
                        DTProces = dt.DefaultView.ToTable()

                        'get time P4/p5
                        Dim filterExpression As String = "ProductionPlanProcess = 'P4' OR ProductionPlanProcess = 'P5'"
                        nextRowP4_P5 = dt.Select(filterExpression)

                        ' Lalu DTProces Loop
                        If DTProces.Rows.Count > 0 Then
                            Dim isFirstP4_5 As Boolean = True
                            Dim isP4_5 As Boolean = True
                            For i As Integer = 0 To DTProces.Rows.Count - 1
                                Dim rows_ As DataRow = DTProces.Rows(i)

                                Dim procx As String = rows_("ProductionPlanProcess").ToString
                                Dim startdatetime As DateTime = CDate(rows_("ProdPlanStartDateTime").ToString)
                                Dim wocode As String = rows_("WorkOrderCode").ToString

                                'filter P3 dan WO
                                Dim filterExpressionP3 As String = "ProductionPlanProcess = 'P3' AND WorkOrderCode = '" + wocode + "'"
                                Dim foundRowsP3() As DataRow = dt.Select(filterExpressionP3)

                                If isFirstP4_5 Then
                                    If procx = "P4" Or procx = "P5" Then
                                        If nextRowP4_P5.Length > 0 Then

#Region "insert P5"
                                            Rowx = dt2.NewRow
                                            ' Extract the cell value by column name or index
                                            If Not String.IsNullOrWhiteSpace(rows_("Pk_TrProductionPlan").ToString) Then
                                                Rowx(0) = Convert.ToInt64(rows_("Pk_TrProductionPlan").ToString)
                                            End If
                                            Rowx(1) = rows_("ProductionPlanCode").ToString
                                            Rowx(2) = rows_("ProductionPlanProcess").ToString
                                            Rowx(3) = rows_("SalesOrderCode").ToString
                                            Rowx(4) = rows_("Customer").ToString
                                            Rowx(5) = rows_("ItemCode").ToString
                                            Rowx(6) = rows_("ItemName").ToString
                                            Rowx(7) = rows_("MaterialCode").ToString
                                            Rowx(8) = rows_("MaterialName").ToString
                                            Rowx(9) = rows_("Grade").ToString
                                            Rowx(10) = rows_("Quantity").ToString
                                            Rowx(11) = rows_("Unit").ToString

                                            Rowx(12) = rows_("ToolingMale").ToString
                                            Rowx(13) = rows_("ToolingFemale").ToString
                                            Rowx(14) = rows_("ChamberCode").ToString
                                            Rowx(15) = rows_("MC").ToString

                                            Rowx(16) = rows_("Cavity").ToString
                                            Rowx(17) = rows_("CycleTime").ToString
                                            Rowx(18) = CDate(rows_("ProdPlanStartDateTime").ToString)
                                            Rowx(19) = rows_("StartDate").ToString
                                            Rowx(20) = rows_("StartTime").ToString

                                            Rowx(21) = CDate(rows_("ProdPlanFinishDateTime").ToString)
                                            Rowx(22) = rows_("FinishDate").ToString
                                            Rowx(23) = rows_("FinishTime").ToString
                                            Rowx(24) = rows_("TotalTime").ToString
                                            Rowx(25) = rows_("DeliveryDate").ToString

                                            Rowx(26) = rows_("Remarks").ToString

                                            Rowx(27) = rows_("StockSO").ToString
                                            Rowx(28) = rows_("StockWH").ToString
                                            Rowx(29) = rows_("StockWP").ToString

                                            Rowx(30) = Convert.ToInt64(rows_("RowNumber").ToString)
                                            Rowx(31) = rows_("WorkOrderCode").ToString
                                            Rowx(32) = rows_("Fk_MsMaleTooling").ToString
                                            Rowx(33) = rows_("Fk_MsFemaleTooling").ToString
                                            Rowx(34) = rows_("Fk_MsSteamChamber").ToString

                                            dt2.Rows.Add(Rowx)
                                            isFirstP4_5 = False

                                            nextRowP4_P5(0).Delete()
                                            nextRowP4_P5 = dt.Select("ProductionPlanProcess = 'P4' OR ProductionPlanProcess = 'P5'")
#End Region
                                        End If
                                    End If
                                Else
                                    isInsert = True
                                End If
                                If procx = "P1" Then
                                    If nextRowP4_P5.Length > 0 Then
                                        updStartDateP4 = nextRowP4_P5(0)("StartDate").ToString
                                        updStartTimeP4 = nextRowP4_P5(0)("StartTime").ToString
                                        nextprocxP4_P5 = nextRowP4_P5(0)("ProductionPlanProcess").ToString()
                                        If Not String.IsNullOrWhiteSpace(updStartDateP4) Then
                                            If Convert.ToDateTime(updStartDateP4 + " " + updStartTimeP4) > Convert.ToDateTime(rows_("StartDate").ToString + " " + rows_("StartTime").ToString) AndAlso Convert.ToDateTime(updStartDateP4 + " " + updStartTimeP4) < Convert.ToDateTime(rows_("FinishDate").ToString + " " + rows_("FinishTime").ToString) Then
                                                'cek Starttime P3, jika Starttime P3 lebih besar dari Starttime P4/P5 maka akan skip
                                                If Convert.ToDateTime(foundRowsP3(0)("StartDate").ToString + " " + foundRowsP3(0)("StartTime").ToString) < Convert.ToDateTime(updStartDateP4 + " " + updStartTimeP4) Then


#Region "insert P1"
                                                    Rowx = dt2.NewRow
                                                    ' Extract the cell value by column name or index
                                                    If Not String.IsNullOrWhiteSpace(rows_("Pk_TrProductionPlan").ToString) Then
                                                        Rowx(0) = Convert.ToInt64(rows_("Pk_TrProductionPlan").ToString)
                                                    End If
                                                    Rowx(1) = rows_("ProductionPlanCode").ToString
                                                    Rowx(2) = rows_("ProductionPlanProcess").ToString
                                                    Rowx(3) = rows_("SalesOrderCode").ToString
                                                    Rowx(4) = rows_("Customer").ToString
                                                    Rowx(5) = rows_("ItemCode").ToString
                                                    Rowx(6) = rows_("ItemName").ToString
                                                    Rowx(7) = rows_("MaterialCode").ToString
                                                    Rowx(8) = rows_("MaterialName").ToString
                                                    Rowx(9) = rows_("Grade").ToString
                                                    Rowx(10) = rows_("Quantity").ToString
                                                    Rowx(11) = rows_("Unit").ToString

                                                    Rowx(12) = rows_("ToolingMale").ToString
                                                    Rowx(13) = rows_("ToolingFemale").ToString
                                                    Rowx(14) = rows_("ChamberCode").ToString
                                                    Rowx(15) = rows_("MC").ToString

                                                    Rowx(16) = rows_("Cavity").ToString
                                                    Rowx(17) = rows_("CycleTime").ToString
                                                    Rowx(18) = CDate(rows_("ProdPlanStartDateTime").ToString)
                                                    Rowx(19) = rows_("StartDate").ToString
                                                    Rowx(20) = rows_("StartTime").ToString

                                                    Rowx(21) = CDate(rows_("ProdPlanFinishDateTime").ToString)
                                                    Rowx(22) = rows_("FinishDate").ToString
                                                    Rowx(23) = rows_("FinishTime").ToString
                                                    Rowx(24) = rows_("TotalTime").ToString
                                                    Rowx(25) = rows_("DeliveryDate").ToString

                                                    Rowx(26) = rows_("Remarks").ToString

                                                    Rowx(27) = rows_("StockSO").ToString
                                                    Rowx(28) = rows_("StockWH").ToString
                                                    Rowx(29) = rows_("StockWP").ToString

                                                    Rowx(30) = Convert.ToInt64(rows_("RowNumber").ToString)
                                                    Rowx(31) = rows_("WorkOrderCode").ToString
                                                    Rowx(32) = rows_("Fk_MsMaleTooling").ToString
                                                    Rowx(33) = rows_("Fk_MsFemaleTooling").ToString
                                                    Rowx(34) = rows_("Fk_MsSteamChamber").ToString

                                                    dt2.Rows.Add(Rowx)
                                                    isP2 = True
                                                    isInsert = False
#End Region

#Region "insert P5"
                                                    Rowx = dt2.NewRow
                                                    ' Extract the cell value by column name or index
                                                    If Not String.IsNullOrWhiteSpace(nextRowP4_P5(0)("Pk_TrProductionPlan").ToString) Then
                                                        Rowx(0) = Convert.ToInt64(nextRowP4_P5(0)("Pk_TrProductionPlan").ToString)
                                                    End If
                                                    Rowx(1) = nextRowP4_P5(0)("ProductionPlanCode").ToString
                                                    Rowx(2) = nextRowP4_P5(0)("ProductionPlanProcess").ToString
                                                    Rowx(3) = nextRowP4_P5(0)("SalesOrderCode").ToString
                                                    Rowx(4) = nextRowP4_P5(0)("Customer").ToString
                                                    Rowx(5) = nextRowP4_P5(0)("ItemCode").ToString
                                                    Rowx(6) = nextRowP4_P5(0)("ItemName").ToString
                                                    Rowx(7) = nextRowP4_P5(0)("MaterialCode").ToString
                                                    Rowx(8) = nextRowP4_P5(0)("MaterialName").ToString
                                                    Rowx(9) = nextRowP4_P5(0)("Grade").ToString
                                                    Rowx(10) = nextRowP4_P5(0)("Quantity").ToString
                                                    Rowx(11) = nextRowP4_P5(0)("Unit").ToString

                                                    Rowx(12) = nextRowP4_P5(0)("ToolingMale").ToString
                                                    Rowx(13) = nextRowP4_P5(0)("ToolingFemale").ToString
                                                    Rowx(14) = nextRowP4_P5(0)("ChamberCode").ToString
                                                    Rowx(15) = nextRowP4_P5(0)("MC").ToString

                                                    Rowx(16) = nextRowP4_P5(0)("Cavity").ToString
                                                    Rowx(17) = nextRowP4_P5(0)("CycleTime").ToString
                                                    Rowx(18) = CDate(nextRowP4_P5(0)("ProdPlanStartDateTime").ToString)
                                                    Rowx(19) = nextRowP4_P5(0)("StartDate").ToString
                                                    Rowx(20) = nextRowP4_P5(0)("StartTime").ToString

                                                    Rowx(21) = CDate(nextRowP4_P5(0)("ProdPlanFinishDateTime").ToString)
                                                    Rowx(22) = nextRowP4_P5(0)("FinishDate").ToString
                                                    Rowx(23) = nextRowP4_P5(0)("FinishTime").ToString
                                                    Rowx(24) = nextRowP4_P5(0)("TotalTime").ToString
                                                    Rowx(25) = nextRowP4_P5(0)("DeliveryDate").ToString

                                                    Rowx(26) = nextRowP4_P5(0)("Remarks").ToString

                                                    Rowx(27) = nextRowP4_P5(0)("StockSO").ToString
                                                    Rowx(28) = nextRowP4_P5(0)("StockWH").ToString
                                                    Rowx(29) = nextRowP4_P5(0)("StockWP").ToString

                                                    Rowx(30) = Convert.ToInt64(nextRowP4_P5(0)("RowNumber").ToString)
                                                    Rowx(31) = nextRowP4_P5(0)("WorkOrderCode").ToString
                                                    Rowx(32) = nextRowP4_P5(0)("Fk_MsMaleTooling").ToString
                                                    Rowx(33) = nextRowP4_P5(0)("Fk_MsFemaleTooling").ToString
                                                    Rowx(34) = nextRowP4_P5(0)("Fk_MsSteamChamber").ToString

                                                    dt2.Rows.Add(Rowx)
#End Region
                                                    nextRowP4_P5(0).Delete()
                                                    nextRowP4_P5 = dt.Select("ProductionPlanProcess = 'P4' OR ProductionPlanProcess = 'P5'")
                                                Else
                                                    isInsert = True
                                                End If
                                            Else
                                                isInsert = True
                                            End If
                                        Else
#Region "insert P5"
                                            Rowx = dt2.NewRow
                                            ' Extract the cell value by column name or index
                                            If Not String.IsNullOrWhiteSpace(nextRowP4_P5(0)("Pk_TrProductionPlan").ToString) Then
                                                Rowx(0) = Convert.ToInt64(nextRowP4_P5(0)("Pk_TrProductionPlan").ToString)
                                            End If
                                            Rowx(1) = nextRowP4_P5(0)("ProductionPlanCode").ToString
                                            Rowx(2) = nextRowP4_P5(0)("ProductionPlanProcess").ToString
                                            Rowx(3) = nextRowP4_P5(0)("SalesOrderCode").ToString
                                            Rowx(4) = nextRowP4_P5(0)("Customer").ToString
                                            Rowx(5) = nextRowP4_P5(0)("ItemCode").ToString
                                            Rowx(6) = nextRowP4_P5(0)("ItemName").ToString
                                            Rowx(7) = nextRowP4_P5(0)("MaterialCode").ToString
                                            Rowx(8) = nextRowP4_P5(0)("MaterialName").ToString
                                            Rowx(9) = nextRowP4_P5(0)("Grade").ToString
                                            Rowx(10) = nextRowP4_P5(0)("Quantity").ToString
                                            Rowx(11) = nextRowP4_P5(0)("Unit").ToString

                                            Rowx(12) = nextRowP4_P5(0)("ToolingMale").ToString
                                            Rowx(13) = nextRowP4_P5(0)("ToolingFemale").ToString
                                            Rowx(14) = nextRowP4_P5(0)("ChamberCode").ToString
                                            Rowx(15) = nextRowP4_P5(0)("MC").ToString

                                            Rowx(16) = nextRowP4_P5(0)("Cavity").ToString
                                            Rowx(17) = nextRowP4_P5(0)("CycleTime").ToString
                                            Rowx(18) = CDate(nextRowP4_P5(0)("ProdPlanStartDateTime").ToString)
                                            Rowx(19) = nextRowP4_P5(0)("StartDate").ToString
                                            Rowx(20) = nextRowP4_P5(0)("StartTime").ToString

                                            Rowx(21) = CDate(nextRowP4_P5(0)("ProdPlanFinishDateTime").ToString)
                                            Rowx(22) = nextRowP4_P5(0)("FinishDate").ToString
                                            Rowx(23) = nextRowP4_P5(0)("FinishTime").ToString
                                            Rowx(24) = nextRowP4_P5(0)("TotalTime").ToString
                                            Rowx(25) = nextRowP4_P5(0)("DeliveryDate").ToString

                                            Rowx(26) = nextRowP4_P5(0)("Remarks").ToString

                                            Rowx(27) = nextRowP4_P5(0)("StockSO").ToString
                                            Rowx(28) = nextRowP4_P5(0)("StockWH").ToString
                                            Rowx(29) = nextRowP4_P5(0)("StockWP").ToString

                                            Rowx(30) = Convert.ToInt64(nextRowP4_P5(0)("RowNumber").ToString)
                                            Rowx(31) = nextRowP4_P5(0)("WorkOrderCode").ToString
                                            Rowx(32) = nextRowP4_P5(0)("Fk_MsMaleTooling").ToString
                                            Rowx(33) = nextRowP4_P5(0)("Fk_MsFemaleTooling").ToString
                                            Rowx(34) = nextRowP4_P5(0)("Fk_MsSteamChamber").ToString

                                            dt2.Rows.Add(Rowx)
#End Region
                                            nextRowP4_P5(0).Delete()
                                            nextRowP4_P5 = dt.Select("ProductionPlanProcess = 'P4' OR ProductionPlanProcess = 'P5'")
#Region "insert P1"
                                            Rowx = dt2.NewRow
                                            ' Extract the cell value by column name or index
                                            If Not String.IsNullOrWhiteSpace(rows_("Pk_TrProductionPlan").ToString) Then
                                                Rowx(0) = Convert.ToInt64(rows_("Pk_TrProductionPlan").ToString)
                                            End If
                                            Rowx(1) = rows_("ProductionPlanCode").ToString
                                            Rowx(2) = rows_("ProductionPlanProcess").ToString
                                            Rowx(3) = rows_("SalesOrderCode").ToString
                                            Rowx(4) = rows_("Customer").ToString
                                            Rowx(5) = rows_("ItemCode").ToString
                                            Rowx(6) = rows_("ItemName").ToString
                                            Rowx(7) = rows_("MaterialCode").ToString
                                            Rowx(8) = rows_("MaterialName").ToString
                                            Rowx(9) = rows_("Grade").ToString
                                            Rowx(10) = rows_("Quantity").ToString
                                            Rowx(11) = rows_("Unit").ToString

                                            Rowx(12) = rows_("ToolingMale").ToString
                                            Rowx(13) = rows_("ToolingFemale").ToString
                                            Rowx(14) = rows_("ChamberCode").ToString
                                            Rowx(15) = rows_("MC").ToString

                                            Rowx(16) = rows_("Cavity").ToString
                                            Rowx(17) = rows_("CycleTime").ToString
                                            Rowx(18) = CDate(rows_("ProdPlanStartDateTime").ToString)
                                            Rowx(19) = rows_("StartDate").ToString
                                            Rowx(20) = rows_("StartTime").ToString

                                            Rowx(21) = CDate(rows_("ProdPlanFinishDateTime").ToString)
                                            Rowx(22) = rows_("FinishDate").ToString
                                            Rowx(23) = rows_("FinishTime").ToString
                                            Rowx(24) = rows_("TotalTime").ToString
                                            Rowx(25) = rows_("DeliveryDate").ToString

                                            Rowx(26) = rows_("Remarks").ToString

                                            Rowx(27) = rows_("StockSO").ToString
                                            Rowx(28) = rows_("StockWH").ToString
                                            Rowx(29) = rows_("StockWP").ToString

                                            Rowx(30) = Convert.ToInt64(rows_("RowNumber").ToString)
                                            Rowx(31) = rows_("WorkOrderCode").ToString
                                            Rowx(32) = rows_("Fk_MsMaleTooling").ToString
                                            Rowx(33) = rows_("Fk_MsFemaleTooling").ToString
                                            Rowx(34) = rows_("Fk_MsSteamChamber").ToString

                                            dt2.Rows.Add(Rowx)
                                            isP2 = True
                                            isInsert = False
#End Region

                                        End If
                                    Else
                                        isInsert = True
                                    End If

                                    If isInsert Then
#Region "insert P1"
                                        Rowx = dt2.NewRow
                                        ' Extract the cell value by column name or index
                                        If Not String.IsNullOrWhiteSpace(rows_("Pk_TrProductionPlan").ToString) Then
                                            Rowx(0) = Convert.ToInt64(rows_("Pk_TrProductionPlan").ToString)
                                        End If
                                        Rowx(1) = rows_("ProductionPlanCode").ToString
                                        Rowx(2) = rows_("ProductionPlanProcess").ToString
                                        Rowx(3) = rows_("SalesOrderCode").ToString
                                        Rowx(4) = rows_("Customer").ToString
                                        Rowx(5) = rows_("ItemCode").ToString
                                        Rowx(6) = rows_("ItemName").ToString
                                        Rowx(7) = rows_("MaterialCode").ToString
                                        Rowx(8) = rows_("MaterialName").ToString
                                        Rowx(9) = rows_("Grade").ToString
                                        Rowx(10) = rows_("Quantity").ToString
                                        Rowx(11) = rows_("Unit").ToString

                                        Rowx(12) = rows_("ToolingMale").ToString
                                        Rowx(13) = rows_("ToolingFemale").ToString
                                        Rowx(14) = rows_("ChamberCode").ToString
                                        Rowx(15) = rows_("MC").ToString

                                        Rowx(16) = rows_("Cavity").ToString
                                        Rowx(17) = rows_("CycleTime").ToString
                                        Rowx(18) = CDate(rows_("ProdPlanStartDateTime").ToString)
                                        Rowx(19) = rows_("StartDate").ToString
                                        Rowx(20) = rows_("StartTime").ToString

                                        Rowx(21) = CDate(rows_("ProdPlanFinishDateTime").ToString)
                                        Rowx(22) = rows_("FinishDate").ToString
                                        Rowx(23) = rows_("FinishTime").ToString
                                        Rowx(24) = rows_("TotalTime").ToString
                                        Rowx(25) = rows_("DeliveryDate").ToString

                                        Rowx(26) = rows_("Remarks").ToString

                                        Rowx(27) = rows_("StockSO").ToString
                                        Rowx(28) = rows_("StockWH").ToString
                                        Rowx(29) = rows_("StockWP").ToString

                                        Rowx(30) = Convert.ToInt64(rows_("RowNumber").ToString)
                                        Rowx(31) = rows_("WorkOrderCode").ToString
                                        Rowx(32) = rows_("Fk_MsMaleTooling").ToString
                                        Rowx(33) = rows_("Fk_MsFemaleTooling").ToString
                                        Rowx(34) = rows_("Fk_MsSteamChamber").ToString

                                        dt2.Rows.Add(Rowx)
                                        isP2 = True
#End Region
                                        isInsert = False
                                    End If
                                End If
                                'konsepnya adlh mencari/filter dg WO yang sama
                                If isP2 Then
                                    ' 1. Define your filter criteria
                                    'filter P2 dan WO
                                    Dim filterExpression2 As String = "ProductionPlanProcess = 'P2' AND WorkOrderCode = '" + wocode + "'"
                                    Dim foundRows() As DataRow = dt.Select(filterExpression2)

                                    If nextRowP4_P5.Length > 0 Then
                                        updStartDateP4 = nextRowP4_P5(0)("StartDate").ToString
                                        updStartTimeP4 = nextRowP4_P5(0)("StartTime").ToString
                                        nextprocxP4_P5 = nextRowP4_P5(0)("ProductionPlanProcess").ToString()
                                        Dim id As Object = nextRowP4_P5(0)("Pk_TrProductionPlan").ToString
                                        If Not String.IsNullOrWhiteSpace(updStartDateP4) Then
                                            If Convert.ToDateTime(updStartDateP4 + " " + updStartTimeP4) > Convert.ToDateTime(foundRows(0)("StartDate").ToString + " " + foundRows(0)("StartTime").ToString) AndAlso Convert.ToDateTime(updStartDateP4 + " " + updStartTimeP4) < Convert.ToDateTime(foundRows(0)("FinishDate").ToString + " " + foundRows(0)("FinishTime").ToString) Then
                                                'insert P2 lalu P4/5
#Region "insert P2"
                                                Rowx = dt2.NewRow
                                                ' Extract the cell value by column name or index
                                                If Not String.IsNullOrWhiteSpace(foundRows(0)("Pk_TrProductionPlan").ToString) Then
                                                    Rowx(0) = Convert.ToInt64(foundRows(0)("Pk_TrProductionPlan").ToString)
                                                End If
                                                Rowx(1) = foundRows(0)("ProductionPlanCode").ToString
                                                Rowx(2) = foundRows(0)("ProductionPlanProcess").ToString
                                                Rowx(3) = foundRows(0)("SalesOrderCode").ToString
                                                Rowx(4) = foundRows(0)("Customer").ToString
                                                Rowx(5) = foundRows(0)("ItemCode").ToString
                                                Rowx(6) = foundRows(0)("ItemName").ToString
                                                Rowx(7) = foundRows(0)("MaterialCode").ToString
                                                Rowx(8) = foundRows(0)("MaterialName").ToString
                                                Rowx(9) = foundRows(0)("Grade").ToString
                                                Rowx(10) = foundRows(0)("Quantity").ToString
                                                Rowx(11) = foundRows(0)("Unit").ToString

                                                Rowx(12) = foundRows(0)("ToolingMale").ToString
                                                Rowx(13) = foundRows(0)("ToolingFemale").ToString
                                                Rowx(14) = foundRows(0)("ChamberCode").ToString
                                                Rowx(15) = foundRows(0)("MC").ToString

                                                Rowx(16) = foundRows(0)("Cavity").ToString
                                                Rowx(17) = foundRows(0)("CycleTime").ToString
                                                Rowx(18) = CDate(foundRows(0)("ProdPlanStartDateTime").ToString)
                                                Rowx(19) = foundRows(0)("StartDate").ToString
                                                Rowx(20) = foundRows(0)("StartTime").ToString

                                                Rowx(21) = CDate(foundRows(0)("ProdPlanFinishDateTime").ToString)
                                                Rowx(22) = foundRows(0)("FinishDate").ToString
                                                Rowx(23) = foundRows(0)("FinishTime").ToString
                                                Rowx(24) = foundRows(0)("TotalTime").ToString
                                                Rowx(25) = foundRows(0)("DeliveryDate").ToString

                                                Rowx(26) = foundRows(0)("Remarks").ToString

                                                Rowx(27) = foundRows(0)("StockSO").ToString
                                                Rowx(28) = foundRows(0)("StockWH").ToString
                                                Rowx(29) = foundRows(0)("StockWP").ToString

                                                Rowx(30) = Convert.ToInt64(foundRows(0)("RowNumber").ToString)
                                                Rowx(31) = foundRows(0)("WorkOrderCode").ToString
                                                Rowx(32) = foundRows(0)("Fk_MsMaleTooling").ToString
                                                Rowx(33) = foundRows(0)("Fk_MsFemaleTooling").ToString
                                                Rowx(34) = foundRows(0)("Fk_MsSteamChamber").ToString

                                                dt2.Rows.Add(Rowx)
                                                isInsert = False
#End Region

#Region "insert P5"
                                                Rowx = dt2.NewRow
                                                ' Extract the cell value by column name or index
                                                If Not String.IsNullOrWhiteSpace(nextRowP4_P5(0)("Pk_TrProductionPlan").ToString) Then
                                                    Rowx(0) = Convert.ToInt64(nextRowP4_P5(0)("Pk_TrProductionPlan").ToString)
                                                End If
                                                Rowx(1) = nextRowP4_P5(0)("ProductionPlanCode").ToString
                                                Rowx(2) = nextRowP4_P5(0)("ProductionPlanProcess").ToString
                                                Rowx(3) = nextRowP4_P5(0)("SalesOrderCode").ToString
                                                Rowx(4) = nextRowP4_P5(0)("Customer").ToString
                                                Rowx(5) = nextRowP4_P5(0)("ItemCode").ToString
                                                Rowx(6) = nextRowP4_P5(0)("ItemName").ToString
                                                Rowx(7) = nextRowP4_P5(0)("MaterialCode").ToString
                                                Rowx(8) = nextRowP4_P5(0)("MaterialName").ToString
                                                Rowx(9) = nextRowP4_P5(0)("Grade").ToString
                                                Rowx(10) = nextRowP4_P5(0)("Quantity").ToString
                                                Rowx(11) = nextRowP4_P5(0)("Unit").ToString

                                                Rowx(12) = nextRowP4_P5(0)("ToolingMale").ToString
                                                Rowx(13) = nextRowP4_P5(0)("ToolingFemale").ToString
                                                Rowx(14) = nextRowP4_P5(0)("ChamberCode").ToString
                                                Rowx(15) = nextRowP4_P5(0)("MC").ToString

                                                Rowx(16) = nextRowP4_P5(0)("Cavity").ToString
                                                Rowx(17) = nextRowP4_P5(0)("CycleTime").ToString
                                                Rowx(18) = CDate(nextRowP4_P5(0)("ProdPlanStartDateTime").ToString)
                                                Rowx(19) = nextRowP4_P5(0)("StartDate").ToString
                                                Rowx(20) = nextRowP4_P5(0)("StartTime").ToString

                                                Rowx(21) = CDate(nextRowP4_P5(0)("ProdPlanFinishDateTime").ToString)
                                                Rowx(22) = nextRowP4_P5(0)("FinishDate").ToString
                                                Rowx(23) = nextRowP4_P5(0)("FinishTime").ToString
                                                Rowx(24) = nextRowP4_P5(0)("TotalTime").ToString
                                                Rowx(25) = nextRowP4_P5(0)("DeliveryDate").ToString

                                                Rowx(26) = nextRowP4_P5(0)("Remarks").ToString

                                                Rowx(27) = nextRowP4_P5(0)("StockSO").ToString
                                                Rowx(28) = nextRowP4_P5(0)("StockWH").ToString
                                                Rowx(29) = nextRowP4_P5(0)("StockWP").ToString

                                                Rowx(30) = Convert.ToInt64(nextRowP4_P5(0)("RowNumber").ToString)
                                                Rowx(31) = nextRowP4_P5(0)("WorkOrderCode").ToString
                                                Rowx(32) = nextRowP4_P5(0)("Fk_MsMaleTooling").ToString
                                                Rowx(33) = nextRowP4_P5(0)("Fk_MsFemaleTooling").ToString
                                                Rowx(34) = nextRowP4_P5(0)("Fk_MsSteamChamber").ToString

                                                dt2.Rows.Add(Rowx)
#End Region
                                                ' hapus P4/P5 yg sudah diinsert 
                                                nextRowP4_P5(0).Delete()
                                                nextRowP4_P5 = dt.Select("ProductionPlanProcess = 'P4' OR ProductionPlanProcess = 'P5'")
                                            Else
                                                'cek Starttime P3, jika Starttime P3 lebih besar dari Starttime P4/P5 maka akan skip
                                                If Convert.ToDateTime(updStartDateP4 + " " + updStartTimeP4) > Convert.ToDateTime(foundRowsP3(0)("StartDate").ToString + " " + foundRowsP3(0)("StartTime").ToString) Then
                                                    isInsert = True
                                                Else

#Region "insert P5"
                                                    Rowx = dt2.NewRow
                                                    ' Extract the cell value by column name or index
                                                    If Not String.IsNullOrWhiteSpace(nextRowP4_P5(0)("Pk_TrProductionPlan").ToString) Then
                                                        Rowx(0) = Convert.ToInt64(nextRowP4_P5(0)("Pk_TrProductionPlan").ToString)
                                                    End If
                                                    Rowx(1) = nextRowP4_P5(0)("ProductionPlanCode").ToString
                                                    Rowx(2) = nextRowP4_P5(0)("ProductionPlanProcess").ToString
                                                    Rowx(3) = nextRowP4_P5(0)("SalesOrderCode").ToString
                                                    Rowx(4) = nextRowP4_P5(0)("Customer").ToString
                                                    Rowx(5) = nextRowP4_P5(0)("ItemCode").ToString
                                                    Rowx(6) = nextRowP4_P5(0)("ItemName").ToString
                                                    Rowx(7) = nextRowP4_P5(0)("MaterialCode").ToString
                                                    Rowx(8) = nextRowP4_P5(0)("MaterialName").ToString
                                                    Rowx(9) = nextRowP4_P5(0)("Grade").ToString
                                                    Rowx(10) = nextRowP4_P5(0)("Quantity").ToString
                                                    Rowx(11) = nextRowP4_P5(0)("Unit").ToString

                                                    Rowx(12) = nextRowP4_P5(0)("ToolingMale").ToString
                                                    Rowx(13) = nextRowP4_P5(0)("ToolingFemale").ToString
                                                    Rowx(14) = nextRowP4_P5(0)("ChamberCode").ToString
                                                    Rowx(15) = nextRowP4_P5(0)("MC").ToString

                                                    Rowx(16) = nextRowP4_P5(0)("Cavity").ToString
                                                    Rowx(17) = nextRowP4_P5(0)("CycleTime").ToString
                                                    Rowx(18) = CDate(nextRowP4_P5(0)("ProdPlanStartDateTime").ToString)
                                                    Rowx(19) = nextRowP4_P5(0)("StartDate").ToString
                                                    Rowx(20) = nextRowP4_P5(0)("StartTime").ToString

                                                    Rowx(21) = CDate(nextRowP4_P5(0)("ProdPlanFinishDateTime").ToString)
                                                    Rowx(22) = nextRowP4_P5(0)("FinishDate").ToString
                                                    Rowx(23) = nextRowP4_P5(0)("FinishTime").ToString
                                                    Rowx(24) = nextRowP4_P5(0)("TotalTime").ToString
                                                    Rowx(25) = nextRowP4_P5(0)("DeliveryDate").ToString

                                                    Rowx(26) = nextRowP4_P5(0)("Remarks").ToString

                                                    Rowx(27) = nextRowP4_P5(0)("StockSO").ToString
                                                    Rowx(28) = nextRowP4_P5(0)("StockWH").ToString
                                                    Rowx(29) = nextRowP4_P5(0)("StockWP").ToString

                                                    Rowx(30) = Convert.ToInt64(nextRowP4_P5(0)("RowNumber").ToString)
                                                    Rowx(31) = nextRowP4_P5(0)("WorkOrderCode").ToString
                                                    Rowx(32) = nextRowP4_P5(0)("Fk_MsMaleTooling").ToString
                                                    Rowx(33) = nextRowP4_P5(0)("Fk_MsFemaleTooling").ToString
                                                    Rowx(34) = nextRowP4_P5(0)("Fk_MsSteamChamber").ToString

                                                    dt2.Rows.Add(Rowx)
#End Region
                                                    ' hapus P4/P5 yg sudah diinsert, buat kondisi untuk time proses selanjutnya
                                                    nextRowP4_P5(0).Delete()
                                                    nextRowP4_P5 = dt.Select("ProductionPlanProcess = 'P4' OR ProductionPlanProcess = 'P5'")
#Region "insert P2"
                                                    Rowx = dt2.NewRow
                                                    ' Extract the cell value by column name or index
                                                    If Not String.IsNullOrWhiteSpace(foundRows(0)("Pk_TrProductionPlan").ToString) Then
                                                        Rowx(0) = Convert.ToInt64(foundRows(0)("Pk_TrProductionPlan").ToString)
                                                    End If
                                                    Rowx(1) = foundRows(0)("ProductionPlanCode").ToString
                                                    Rowx(2) = foundRows(0)("ProductionPlanProcess").ToString
                                                    Rowx(3) = foundRows(0)("SalesOrderCode").ToString
                                                    Rowx(4) = foundRows(0)("Customer").ToString
                                                    Rowx(5) = foundRows(0)("ItemCode").ToString
                                                    Rowx(6) = foundRows(0)("ItemName").ToString
                                                    Rowx(7) = foundRows(0)("MaterialCode").ToString
                                                    Rowx(8) = foundRows(0)("MaterialName").ToString
                                                    Rowx(9) = foundRows(0)("Grade").ToString
                                                    Rowx(10) = foundRows(0)("Quantity").ToString
                                                    Rowx(11) = foundRows(0)("Unit").ToString

                                                    Rowx(12) = foundRows(0)("ToolingMale").ToString
                                                    Rowx(13) = foundRows(0)("ToolingFemale").ToString
                                                    Rowx(14) = foundRows(0)("ChamberCode").ToString
                                                    Rowx(15) = foundRows(0)("MC").ToString

                                                    Rowx(16) = foundRows(0)("Cavity").ToString
                                                    Rowx(17) = foundRows(0)("CycleTime").ToString
                                                    Rowx(18) = CDate(foundRows(0)("ProdPlanStartDateTime").ToString)
                                                    Rowx(19) = foundRows(0)("StartDate").ToString
                                                    Rowx(20) = foundRows(0)("StartTime").ToString

                                                    Rowx(21) = CDate(foundRows(0)("ProdPlanFinishDateTime").ToString)
                                                    Rowx(22) = foundRows(0)("FinishDate").ToString
                                                    Rowx(23) = foundRows(0)("FinishTime").ToString
                                                    Rowx(24) = foundRows(0)("TotalTime").ToString
                                                    Rowx(25) = foundRows(0)("DeliveryDate").ToString

                                                    Rowx(26) = foundRows(0)("Remarks").ToString

                                                    Rowx(27) = foundRows(0)("StockSO").ToString
                                                    Rowx(28) = foundRows(0)("StockWH").ToString
                                                    Rowx(29) = foundRows(0)("StockWP").ToString

                                                    Rowx(30) = Convert.ToInt64(foundRows(0)("RowNumber").ToString)
                                                    Rowx(31) = foundRows(0)("WorkOrderCode").ToString
                                                    Rowx(32) = foundRows(0)("Fk_MsMaleTooling").ToString
                                                    Rowx(33) = foundRows(0)("Fk_MsFemaleTooling").ToString
                                                    Rowx(34) = foundRows(0)("Fk_MsSteamChamber").ToString

                                                    dt2.Rows.Add(Rowx)
                                                    isInsert = False
#End Region
                                                End If

                                            End If
                                        Else
                                            isInsert = True
                                        End If
                                    Else
                                        isInsert = True
                                    End If

                                    If isInsert Then
#Region "insert P2"
                                        Rowx = dt2.NewRow
                                        ' Extract the cell value by column name or index
                                        If Not String.IsNullOrWhiteSpace(foundRows(0)("Pk_TrProductionPlan").ToString) Then
                                            Rowx(0) = Convert.ToInt64(foundRows(0)("Pk_TrProductionPlan").ToString)
                                        End If
                                        Rowx(1) = foundRows(0)("ProductionPlanCode").ToString
                                        Rowx(2) = foundRows(0)("ProductionPlanProcess").ToString
                                        Rowx(3) = foundRows(0)("SalesOrderCode").ToString
                                        Rowx(4) = foundRows(0)("Customer").ToString
                                        Rowx(5) = foundRows(0)("ItemCode").ToString
                                        Rowx(6) = foundRows(0)("ItemName").ToString
                                        Rowx(7) = foundRows(0)("MaterialCode").ToString
                                        Rowx(8) = foundRows(0)("MaterialName").ToString
                                        Rowx(9) = foundRows(0)("Grade").ToString
                                        Rowx(10) = foundRows(0)("Quantity").ToString
                                        Rowx(11) = foundRows(0)("Unit").ToString

                                        Rowx(12) = foundRows(0)("ToolingMale").ToString
                                        Rowx(13) = foundRows(0)("ToolingFemale").ToString
                                        Rowx(14) = foundRows(0)("ChamberCode").ToString
                                        Rowx(15) = foundRows(0)("MC").ToString

                                        Rowx(16) = foundRows(0)("Cavity").ToString
                                        Rowx(17) = foundRows(0)("CycleTime").ToString
                                        Rowx(18) = CDate(foundRows(0)("ProdPlanStartDateTime").ToString)
                                        Rowx(19) = foundRows(0)("StartDate").ToString
                                        Rowx(20) = foundRows(0)("StartTime").ToString

                                        Rowx(21) = CDate(foundRows(0)("ProdPlanFinishDateTime").ToString)
                                        Rowx(22) = foundRows(0)("FinishDate").ToString
                                        Rowx(23) = foundRows(0)("FinishTime").ToString
                                        Rowx(24) = foundRows(0)("TotalTime").ToString
                                        Rowx(25) = foundRows(0)("DeliveryDate").ToString

                                        Rowx(26) = foundRows(0)("Remarks").ToString

                                        Rowx(27) = foundRows(0)("StockSO").ToString
                                        Rowx(28) = foundRows(0)("StockWH").ToString
                                        Rowx(29) = foundRows(0)("StockWP").ToString

                                        Rowx(30) = Convert.ToInt64(foundRows(0)("RowNumber").ToString)
                                        Rowx(31) = foundRows(0)("WorkOrderCode").ToString
                                        Rowx(32) = foundRows(0)("Fk_MsMaleTooling").ToString
                                        Rowx(33) = foundRows(0)("Fk_MsFemaleTooling").ToString
                                        Rowx(34) = foundRows(0)("Fk_MsSteamChamber").ToString

                                        dt2.Rows.Add(Rowx)
#End Region
                                    End If
                                    isP3 = True
                                    isP2 = False
                                    isInsert = False
                                End If

                                If isP3 Then
                                    'filter P3 dan WO
                                    ' 1. Define your filter criteria
                                    'get data P3
                                    Dim filterExpression3 As String = "ProductionPlanProcess = 'P3' AND WorkOrderCode = '" + wocode + "'"
                                    Dim foundRows() As DataRow = dt.Select(filterExpression3)
                                    If nextRowP4_P5.Length > 0 Then
                                        updStartDateP4 = nextRowP4_P5(0)("StartDate").ToString
                                        updStartTimeP4 = nextRowP4_P5(0)("StartTime").ToString
                                        nextprocxP4_P5 = nextRowP4_P5(0)("ProductionPlanProcess").ToString()
                                        If Not String.IsNullOrWhiteSpace(updStartDateP4) Then
                                            If Convert.ToDateTime(updStartDateP4 + " " + updStartTimeP4) > Convert.ToDateTime(foundRows(0)("StartDate").ToString + " " + foundRows(0)("StartTime").ToString) Then 'AndAlso Convert.ToDateTime(updStartDateP4 + " " + updStartTimeP4) < Convert.ToDateTime(foundRows(0)("FinishDate").ToString + " " + foundRows(0)("FinishTime").ToString) Then
                                                'insert P3 lalu P4/5
#Region "insert P3"
                                                Rowx = dt2.NewRow
                                                ' Extract the cell value by column name or index
                                                If Not String.IsNullOrWhiteSpace(foundRows(0)("Pk_TrProductionPlan").ToString) Then
                                                    Rowx(0) = Convert.ToInt64(foundRows(0)("Pk_TrProductionPlan").ToString)
                                                End If
                                                Rowx(1) = foundRows(0)("ProductionPlanCode").ToString
                                                Rowx(2) = foundRows(0)("ProductionPlanProcess").ToString
                                                Rowx(3) = foundRows(0)("SalesOrderCode").ToString
                                                Rowx(4) = foundRows(0)("Customer").ToString
                                                Rowx(5) = foundRows(0)("ItemCode").ToString
                                                Rowx(6) = foundRows(0)("ItemName").ToString
                                                Rowx(7) = foundRows(0)("MaterialCode").ToString
                                                Rowx(8) = foundRows(0)("MaterialName").ToString
                                                Rowx(9) = foundRows(0)("Grade").ToString
                                                Rowx(10) = foundRows(0)("Quantity").ToString
                                                Rowx(11) = foundRows(0)("Unit").ToString

                                                Rowx(12) = foundRows(0)("ToolingMale").ToString
                                                Rowx(13) = foundRows(0)("ToolingFemale").ToString
                                                Rowx(14) = foundRows(0)("ChamberCode").ToString
                                                Rowx(15) = foundRows(0)("MC").ToString

                                                Rowx(16) = foundRows(0)("Cavity").ToString
                                                Rowx(17) = foundRows(0)("CycleTime").ToString
                                                Rowx(18) = CDate(foundRows(0)("ProdPlanStartDateTime").ToString)
                                                Rowx(19) = foundRows(0)("StartDate").ToString
                                                Rowx(20) = foundRows(0)("StartTime").ToString

                                                Rowx(21) = CDate(foundRows(0)("ProdPlanFinishDateTime").ToString)
                                                Rowx(22) = foundRows(0)("FinishDate").ToString
                                                Rowx(23) = foundRows(0)("FinishTime").ToString
                                                Rowx(24) = foundRows(0)("TotalTime").ToString
                                                Rowx(25) = foundRows(0)("DeliveryDate").ToString

                                                Rowx(26) = foundRows(0)("Remarks").ToString

                                                Rowx(27) = foundRows(0)("StockSO").ToString
                                                Rowx(28) = foundRows(0)("StockWH").ToString
                                                Rowx(29) = foundRows(0)("StockWP").ToString

                                                Rowx(30) = Convert.ToInt64(foundRows(0)("RowNumber").ToString)
                                                Rowx(31) = foundRows(0)("WorkOrderCode").ToString
                                                Rowx(32) = foundRows(0)("Fk_MsMaleTooling").ToString
                                                Rowx(33) = foundRows(0)("Fk_MsFemaleTooling").ToString
                                                Rowx(34) = foundRows(0)("Fk_MsSteamChamber").ToString

                                                dt2.Rows.Add(Rowx)
                                                isInsert = False
#End Region

#Region "insert P5"
                                                Rowx = dt2.NewRow
                                                ' Extract the cell value by column name or index
                                                If Not String.IsNullOrWhiteSpace(nextRowP4_P5(0)("Pk_TrProductionPlan").ToString) Then
                                                    Rowx(0) = Convert.ToInt64(nextRowP4_P5(0)("Pk_TrProductionPlan").ToString)
                                                End If
                                                Rowx(1) = nextRowP4_P5(0)("ProductionPlanCode").ToString
                                                Rowx(2) = nextRowP4_P5(0)("ProductionPlanProcess").ToString
                                                Rowx(3) = nextRowP4_P5(0)("SalesOrderCode").ToString
                                                Rowx(4) = nextRowP4_P5(0)("Customer").ToString
                                                Rowx(5) = nextRowP4_P5(0)("ItemCode").ToString
                                                Rowx(6) = nextRowP4_P5(0)("ItemName").ToString
                                                Rowx(7) = nextRowP4_P5(0)("MaterialCode").ToString
                                                Rowx(8) = nextRowP4_P5(0)("MaterialName").ToString
                                                Rowx(9) = nextRowP4_P5(0)("Grade").ToString
                                                Rowx(10) = nextRowP4_P5(0)("Quantity").ToString
                                                Rowx(11) = nextRowP4_P5(0)("Unit").ToString

                                                Rowx(12) = nextRowP4_P5(0)("ToolingMale").ToString
                                                Rowx(13) = nextRowP4_P5(0)("ToolingFemale").ToString
                                                Rowx(14) = nextRowP4_P5(0)("ChamberCode").ToString
                                                Rowx(15) = nextRowP4_P5(0)("MC").ToString

                                                Rowx(16) = nextRowP4_P5(0)("Cavity").ToString
                                                Rowx(17) = nextRowP4_P5(0)("CycleTime").ToString
                                                Rowx(18) = CDate(nextRowP4_P5(0)("ProdPlanStartDateTime").ToString)
                                                Rowx(19) = nextRowP4_P5(0)("StartDate").ToString
                                                Rowx(20) = nextRowP4_P5(0)("StartTime").ToString

                                                Rowx(21) = CDate(nextRowP4_P5(0)("ProdPlanFinishDateTime").ToString)
                                                Rowx(22) = nextRowP4_P5(0)("FinishDate").ToString
                                                Rowx(23) = nextRowP4_P5(0)("FinishTime").ToString
                                                Rowx(24) = nextRowP4_P5(0)("TotalTime").ToString
                                                Rowx(25) = nextRowP4_P5(0)("DeliveryDate").ToString

                                                Rowx(26) = nextRowP4_P5(0)("Remarks").ToString

                                                Rowx(27) = nextRowP4_P5(0)("StockSO").ToString
                                                Rowx(28) = nextRowP4_P5(0)("StockWH").ToString
                                                Rowx(29) = nextRowP4_P5(0)("StockWP").ToString

                                                Rowx(30) = Convert.ToInt64(nextRowP4_P5(0)("RowNumber").ToString)
                                                Rowx(31) = nextRowP4_P5(0)("WorkOrderCode").ToString
                                                Rowx(32) = nextRowP4_P5(0)("Fk_MsMaleTooling").ToString
                                                Rowx(33) = nextRowP4_P5(0)("Fk_MsFemaleTooling").ToString
                                                Rowx(34) = nextRowP4_P5(0)("Fk_MsSteamChamber").ToString

                                                dt2.Rows.Add(Rowx)
#End Region
                                                ' hapus P4/P5 yg sudah diinsert 
                                                nextRowP4_P5(0).Delete()
                                                nextRowP4_P5 = dt.Select("ProductionPlanProcess = 'P4' OR ProductionPlanProcess = 'P5'")
                                            Else
#Region "insert P5"
                                                Rowx = dt2.NewRow
                                                ' Extract the cell value by column name or index
                                                If Not String.IsNullOrWhiteSpace(nextRowP4_P5(0)("Pk_TrProductionPlan").ToString) Then
                                                    Rowx(0) = Convert.ToInt64(nextRowP4_P5(0)("Pk_TrProductionPlan").ToString)
                                                End If
                                                Rowx(1) = nextRowP4_P5(0)("ProductionPlanCode").ToString
                                                Rowx(2) = nextRowP4_P5(0)("ProductionPlanProcess").ToString
                                                Rowx(3) = nextRowP4_P5(0)("SalesOrderCode").ToString
                                                Rowx(4) = nextRowP4_P5(0)("Customer").ToString
                                                Rowx(5) = nextRowP4_P5(0)("ItemCode").ToString
                                                Rowx(6) = nextRowP4_P5(0)("ItemName").ToString
                                                Rowx(7) = nextRowP4_P5(0)("MaterialCode").ToString
                                                Rowx(8) = nextRowP4_P5(0)("MaterialName").ToString
                                                Rowx(9) = nextRowP4_P5(0)("Grade").ToString
                                                Rowx(10) = nextRowP4_P5(0)("Quantity").ToString
                                                Rowx(11) = nextRowP4_P5(0)("Unit").ToString

                                                Rowx(12) = nextRowP4_P5(0)("ToolingMale").ToString
                                                Rowx(13) = nextRowP4_P5(0)("ToolingFemale").ToString
                                                Rowx(14) = nextRowP4_P5(0)("ChamberCode").ToString
                                                Rowx(15) = nextRowP4_P5(0)("MC").ToString

                                                Rowx(16) = nextRowP4_P5(0)("Cavity").ToString
                                                Rowx(17) = nextRowP4_P5(0)("CycleTime").ToString
                                                Rowx(18) = CDate(nextRowP4_P5(0)("ProdPlanStartDateTime").ToString)
                                                Rowx(19) = nextRowP4_P5(0)("StartDate").ToString
                                                Rowx(20) = nextRowP4_P5(0)("StartTime").ToString

                                                Rowx(21) = CDate(nextRowP4_P5(0)("ProdPlanFinishDateTime").ToString)
                                                Rowx(22) = nextRowP4_P5(0)("FinishDate").ToString
                                                Rowx(23) = nextRowP4_P5(0)("FinishTime").ToString
                                                Rowx(24) = nextRowP4_P5(0)("TotalTime").ToString
                                                Rowx(25) = nextRowP4_P5(0)("DeliveryDate").ToString

                                                Rowx(26) = nextRowP4_P5(0)("Remarks").ToString

                                                Rowx(27) = nextRowP4_P5(0)("StockSO").ToString
                                                Rowx(28) = nextRowP4_P5(0)("StockWH").ToString
                                                Rowx(29) = nextRowP4_P5(0)("StockWP").ToString

                                                Rowx(30) = Convert.ToInt64(nextRowP4_P5(0)("RowNumber").ToString)
                                                Rowx(31) = nextRowP4_P5(0)("WorkOrderCode").ToString
                                                Rowx(32) = nextRowP4_P5(0)("Fk_MsMaleTooling").ToString
                                                Rowx(33) = nextRowP4_P5(0)("Fk_MsFemaleTooling").ToString
                                                Rowx(34) = nextRowP4_P5(0)("Fk_MsSteamChamber").ToString

                                                dt2.Rows.Add(Rowx)
#End Region
                                                ' hapus P4/P5 yg sudah diinsert 
                                                nextRowP4_P5(0).Delete()
                                                nextRowP4_P5 = dt.Select("ProductionPlanProcess = 'P4' OR ProductionPlanProcess = 'P5'")
#Region "insert P3"
                                                Rowx = dt2.NewRow
                                                ' Extract the cell value by column name or index
                                                If Not String.IsNullOrWhiteSpace(foundRows(0)("Pk_TrProductionPlan").ToString) Then
                                                    Rowx(0) = Convert.ToInt64(foundRows(0)("Pk_TrProductionPlan").ToString)
                                                End If
                                                Rowx(1) = foundRows(0)("ProductionPlanCode").ToString
                                                Rowx(2) = foundRows(0)("ProductionPlanProcess").ToString
                                                Rowx(3) = foundRows(0)("SalesOrderCode").ToString
                                                Rowx(4) = foundRows(0)("Customer").ToString
                                                Rowx(5) = foundRows(0)("ItemCode").ToString
                                                Rowx(6) = foundRows(0)("ItemName").ToString
                                                Rowx(7) = foundRows(0)("MaterialCode").ToString
                                                Rowx(8) = foundRows(0)("MaterialName").ToString
                                                Rowx(9) = foundRows(0)("Grade").ToString
                                                Rowx(10) = foundRows(0)("Quantity").ToString
                                                Rowx(11) = foundRows(0)("Unit").ToString

                                                Rowx(12) = foundRows(0)("ToolingMale").ToString
                                                Rowx(13) = foundRows(0)("ToolingFemale").ToString
                                                Rowx(14) = foundRows(0)("ChamberCode").ToString
                                                Rowx(15) = foundRows(0)("MC").ToString

                                                Rowx(16) = foundRows(0)("Cavity").ToString
                                                Rowx(17) = foundRows(0)("CycleTime").ToString
                                                Rowx(18) = CDate(foundRows(0)("ProdPlanStartDateTime").ToString)
                                                Rowx(19) = foundRows(0)("StartDate").ToString
                                                Rowx(20) = foundRows(0)("StartTime").ToString

                                                Rowx(21) = CDate(foundRows(0)("ProdPlanFinishDateTime").ToString)
                                                Rowx(22) = foundRows(0)("FinishDate").ToString
                                                Rowx(23) = foundRows(0)("FinishTime").ToString
                                                Rowx(24) = foundRows(0)("TotalTime").ToString
                                                Rowx(25) = foundRows(0)("DeliveryDate").ToString

                                                Rowx(26) = foundRows(0)("Remarks").ToString

                                                Rowx(27) = foundRows(0)("StockSO").ToString
                                                Rowx(28) = foundRows(0)("StockWH").ToString
                                                Rowx(29) = foundRows(0)("StockWP").ToString

                                                Rowx(30) = Convert.ToInt64(foundRows(0)("RowNumber").ToString)
                                                Rowx(31) = foundRows(0)("WorkOrderCode").ToString
                                                Rowx(32) = foundRows(0)("Fk_MsMaleTooling").ToString
                                                Rowx(33) = foundRows(0)("Fk_MsFemaleTooling").ToString
                                                Rowx(34) = foundRows(0)("Fk_MsSteamChamber").ToString

                                                dt2.Rows.Add(Rowx)
                                                isInsert = False
#End Region
                                            End If
                                        Else
                                            isInsert = True
                                        End If
                                    Else
                                        isInsert = True
                                    End If

                                    If isInsert Then
#Region "insert P3"
                                        Rowx = dt2.NewRow
                                        ' Extract the cell value by column name or index
                                        If Not String.IsNullOrWhiteSpace(foundRows(0)("Pk_TrProductionPlan").ToString) Then
                                            Rowx(0) = Convert.ToInt64(foundRows(0)("Pk_TrProductionPlan").ToString)
                                        End If
                                        Rowx(1) = foundRows(0)("ProductionPlanCode").ToString
                                        Rowx(2) = foundRows(0)("ProductionPlanProcess").ToString
                                        Rowx(3) = foundRows(0)("SalesOrderCode").ToString
                                        Rowx(4) = foundRows(0)("Customer").ToString
                                        Rowx(5) = foundRows(0)("ItemCode").ToString
                                        Rowx(6) = foundRows(0)("ItemName").ToString
                                        Rowx(7) = foundRows(0)("MaterialCode").ToString
                                        Rowx(8) = foundRows(0)("MaterialName").ToString
                                        Rowx(9) = foundRows(0)("Grade").ToString
                                        Rowx(10) = foundRows(0)("Quantity").ToString
                                        Rowx(11) = foundRows(0)("Unit").ToString

                                        Rowx(12) = foundRows(0)("ToolingMale").ToString
                                        Rowx(13) = foundRows(0)("ToolingFemale").ToString
                                        Rowx(14) = foundRows(0)("ChamberCode").ToString
                                        Rowx(15) = foundRows(0)("MC").ToString

                                        Rowx(16) = foundRows(0)("Cavity").ToString
                                        Rowx(17) = foundRows(0)("CycleTime").ToString
                                        Rowx(18) = CDate(foundRows(0)("ProdPlanStartDateTime").ToString)
                                        Rowx(19) = foundRows(0)("StartDate").ToString
                                        Rowx(20) = foundRows(0)("StartTime").ToString

                                        Rowx(21) = CDate(foundRows(0)("ProdPlanFinishDateTime").ToString)
                                        Rowx(22) = foundRows(0)("FinishDate").ToString
                                        Rowx(23) = foundRows(0)("FinishTime").ToString
                                        Rowx(24) = foundRows(0)("TotalTime").ToString
                                        Rowx(25) = foundRows(0)("DeliveryDate").ToString

                                        Rowx(26) = foundRows(0)("Remarks").ToString

                                        Rowx(27) = foundRows(0)("StockSO").ToString
                                        Rowx(28) = foundRows(0)("StockWH").ToString
                                        Rowx(29) = foundRows(0)("StockWP").ToString

                                        Rowx(30) = Convert.ToInt64(foundRows(0)("RowNumber").ToString)
                                        Rowx(31) = foundRows(0)("WorkOrderCode").ToString
                                        Rowx(32) = foundRows(0)("Fk_MsMaleTooling").ToString
                                        Rowx(33) = foundRows(0)("Fk_MsFemaleTooling").ToString
                                        Rowx(34) = foundRows(0)("Fk_MsSteamChamber").ToString

                                        dt2.Rows.Add(Rowx)
#End Region
                                    End If
                                    isP3 = False
                                    isInsert = False
                                End If
                            Next
                            updStartDateP4 = ""
                            updStartTimeP4 = ""
                        End If

                    End If
                    dt.Rows.Clear()
                Next
            End If

            ViewState("dt") = dt2
            ViewState("dtGrid") = dt2

            gvData.DataSource = dt2
            gvData.DataBind()

            RefreshTemp()
        Catch ex As Exception
            MessageError(Me, "Error", ex.Message)
            ApplicationLogger.Error("Sortir", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
            ErrMessagePlan(ex.Message)
        End Try
    End Sub
    Private Sub InsertPlan(ByVal dt2 As DataTable, ByVal Rowx As DataRow, ByVal rows_ As DataRow(), ByVal numrow As Int32)
        Try
            Rowx = dt2.NewRow
            ' Extract the cell value by column name or index
            'If Not String.IsNullOrWhiteSpace(rows_(0)("Pk_TrProductionPlan").ToString) Then
            Rowx(0) = rows_(numrow)("Pk_TrProductionPlan").ToString
            'End If
            Rowx(1) = rows_(numrow)("ProductionPlanCode").ToString
            Rowx(2) = rows_(numrow)("ProductionPlanProcess").ToString
            Rowx(3) = rows_(numrow)("SalesOrderCode").ToString
            Rowx(4) = rows_(numrow)("Customer").ToString
            Rowx(5) = rows_(numrow)("ItemCode").ToString
            Rowx(6) = rows_(numrow)("ItemName").ToString
            Rowx(7) = rows_(numrow)("MaterialCode").ToString
            Rowx(8) = rows_(numrow)("MaterialName").ToString
            Rowx(9) = rows_(numrow)("Grade").ToString
            Rowx(10) = rows_(numrow)("Quantity").ToString
            Rowx(11) = rows_(numrow)("Unit").ToString

            Rowx(12) = rows_(numrow)("ToolingMale").ToString
            Rowx(13) = rows_(numrow)("ToolingFemale").ToString
            Rowx(14) = rows_(numrow)("ChamberCode").ToString
            Rowx(15) = rows_(numrow)("MC").ToString

            Rowx(16) = rows_(numrow)("Cavity").ToString
            Rowx(17) = rows_(numrow)("CycleTime").ToString
            Rowx(18) = CDate(rows_(numrow)("ProdPlanStartDateTime").ToString)
            Rowx(19) = rows_(numrow)("StartDate").ToString
            Rowx(20) = rows_(numrow)("StartTime").ToString

            Rowx(21) = CDate(rows_(numrow)("ProdPlanFinishDateTime").ToString)
            Rowx(22) = rows_(numrow)("FinishDate").ToString
            Rowx(23) = rows_(numrow)("FinishTime").ToString
            Rowx(24) = rows_(numrow)("TotalTime").ToString
            Rowx(25) = rows_(numrow)("DeliveryDate").ToString

            Rowx(26) = rows_(numrow)("Remarks").ToString

            Rowx(27) = rows_(numrow)("StockSO").ToString
            Rowx(28) = rows_(numrow)("StockWH").ToString
            Rowx(29) = rows_(numrow)("StockWP").ToString

            Rowx(30) = Convert.ToInt64(rows_(numrow)("RowNumber").ToString)
            Rowx(31) = rows_(numrow)("WorkOrderCode").ToString
            Rowx(32) = rows_(numrow)("Fk_MsMaleTooling").ToString
            Rowx(33) = rows_(numrow)("Fk_MsFemaleTooling").ToString
            Rowx(34) = rows_(numrow)("Fk_MsSteamChamber").ToString

            dt2.Rows.Add(Rowx)
        Catch ex As Exception
            MessageError(Me, "Error Insert InsertPlan() :", ex.Message)
            ApplicationLogger.Error("Sortir", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
            ErrMessagePlan(ex.Message)
        End Try
    End Sub
    Private Sub InsertPlanP2(ByVal dt2 As DataTable, ByVal Rowx As DataRow, ByVal foundRowsP2 As DataRow(), ByVal xP2 As Int32, ByVal NewQty As Int64, ByVal NewStartDate As String, ByVal NewStartTime As String, ByVal NewFinishDate As String, ByVal NewFinishTime As String, ByVal NewTotalTime As String)
        Try
            Rowx = dt2.NewRow
            ' Extract the cell value by column name or index
            If Not String.IsNullOrWhiteSpace(foundRowsP2(xP2)("Pk_TrProductionPlan").ToString) Then
                Rowx(0) = Convert.ToInt64(foundRowsP2(xP2)("Pk_TrProductionPlan").ToString)
            End If
            Rowx(1) = foundRowsP2(xP2)("ProductionPlanCode").ToString
            Rowx(2) = foundRowsP2(xP2)("ProductionPlanProcess").ToString
            Rowx(3) = foundRowsP2(xP2)("SalesOrderCode").ToString
            Rowx(4) = foundRowsP2(xP2)("Customer").ToString
            Rowx(5) = foundRowsP2(xP2)("ItemCode").ToString
            Rowx(6) = foundRowsP2(xP2)("ItemName").ToString
            Rowx(7) = foundRowsP2(xP2)("MaterialCode").ToString
            Rowx(8) = foundRowsP2(xP2)("MaterialName").ToString
            Rowx(9) = foundRowsP2(xP2)("Grade").ToString
            Rowx(10) = Math.Floor(NewQty)
            Rowx(11) = foundRowsP2(xP2)("Unit").ToString

            Rowx(12) = foundRowsP2(xP2)("ToolingMale").ToString
            Rowx(13) = foundRowsP2(xP2)("ToolingFemale").ToString
            Rowx(14) = foundRowsP2(xP2)("ChamberCode").ToString
            Rowx(15) = foundRowsP2(xP2)("MC").ToString

            Rowx(16) = foundRowsP2(xP2)("Cavity").ToString
            Rowx(17) = foundRowsP2(xP2)("CycleTime").ToString
            Rowx(18) = CDate(NewStartDate + " " + NewStartTime)
            Rowx(19) = NewStartDate
            Rowx(20) = NewStartTime

            Rowx(21) = CDate(NewFinishDate + " " + NewFinishTime)
            Rowx(22) = NewFinishDate
            Rowx(23) = NewFinishTime
            Rowx(24) = NewTotalTime
            Rowx(25) = foundRowsP2(xP2)("DeliveryDate").ToString

            Rowx(26) = foundRowsP2(xP2)("Remarks").ToString

            Rowx(27) = foundRowsP2(xP2)("StockSO").ToString
            Rowx(28) = foundRowsP2(xP2)("StockWH").ToString
            Rowx(29) = foundRowsP2(xP2)("StockWP").ToString

            Rowx(30) = Convert.ToInt64(foundRowsP2(0)("RowNumber").ToString)
            Rowx(31) = foundRowsP2(xP2)("WorkOrderCode").ToString
            Rowx(32) = foundRowsP2(xP2)("Fk_MsMaleTooling").ToString
            Rowx(33) = foundRowsP2(xP2)("Fk_MsFemaleTooling").ToString
            Rowx(34) = foundRowsP2(xP2)("Fk_MsSteamChamber").ToString

            dt2.Rows.Add(Rowx)
        Catch ex As Exception
            MessageError(Me, "Error Insert InsertPlan() :", ex.Message)
            ApplicationLogger.Error("Sortir", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
            ErrMessagePlan(ex.Message)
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
            Dim prodPlanList As List(Of ProductionPlanModel) = prodPlanRepo.GetProductionPlan(prodPlanSearch, strErrorMessage)

            If prodPlanList.Count > 0 Then
                Dim dt As DataTable = New DataTable

                Dim json As String = JsonConvert.SerializeObject(prodPlanList)
                dt = Newtonsoft.Json.JsonConvert.DeserializeObject(Of DataTable)(json)
                dt.DefaultView.Sort = "MC ASC, ProdPlanStartDateTime ASC, ProdPlanFinishDateTime ASC"
                dt = dt.DefaultView.ToTable()
                ViewState("dt") = dt
                ViewState("dtGrid") = ViewState("dt")
                gvData.DataSource = Nothing
                gvData.DataBind()
                gvData.DataSource = dt
                gvData.DataBind()
            Else
                Dim dt As DataTable = New DataTable()
                dt.Columns.Add("No")
                dt.Columns.Add("Pk_TrProductionPlan")
                dt.Columns.Add("ProductionPlanCode")
                dt.Columns.Add("ProductionPlanProcess")
                dt.Columns.Add("SalesOrderCode")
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
                dt.Columns.Add("ToolingMale") 'ProdPlanStartDateTime
                dt.Columns.Add("ToolingFemale")
                dt.Columns.Add("ChamberCode")
                dt.Columns.Add("MC")
                dt.Columns.Add("Cavity")
                dt.Columns.Add("CycleTime")
                dt.Columns.Add("ProdPlanStartDateTime")
                dt.Columns.Add("StartDate")
                dt.Columns.Add("StartTime")
                dt.Columns.Add("ProdPlanFinishDateTime")
                dt.Columns.Add("FinishDate")
                dt.Columns.Add("FinishTime")
                dt.Columns.Add("TotalTime")
                dt.Columns.Add("DeliveryDate")
                dt.Columns.Add("Remarks")
                dt.Columns.Add("WorkOrderCode")
                dt.Columns.Add("Action")

                ViewState("dt") = dt
                BindOrders()
                Dim empProdPlanModel As New ProductionPlanModel
                prodPlanList.Add(empProdPlanModel)

                gvData.DataSource = prodPlanList
                gvData.DataBind()
                gvData.Rows(0).Visible = False
            End If

            UpdatePanel1.Update()

        Catch ex As Exception
            Throw
        End Try
    End Sub
    Public Function ConvertToDataTable(Of T)(ByVal list As IList(Of T)) As DataTable
        Dim properties As PropertyDescriptorCollection = TypeDescriptor.GetProperties(list)

        Dim dt As DataTable = New DataTable()

        For Each prop As PropertyDescriptor In properties
            dt.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType), "X")
        Next

        For Each item As T In list

            Dim Row As DataRow = dt.NewRow()
            For Each prop As PropertyDescriptor In properties
                Row(prop.Name) = prop.GetValue(item) ', DBNull.Value
                dt.Rows.Add(Row)
            Next
        Next
        Return dt

    End Function
    Sub BindingToGridView(ByVal IDSearch As String, ByVal StartDateSearch As String, ByVal EndDateSearch As String, ByVal MachineCode As String)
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
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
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
                        Else
                            'handle manual post back from javascript.
                            'Dim Parameter As String = Request("__EVENTARGUMENT")
                            'If Parameter = "DateParam" Then
                            '    txtStartDateAdd_OnTextChanged(sender, e)
                            'End If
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
            'btnSave.Enabled = False
            If Not Page.IsPostBack Then
                ViewState("CurrentPage") = 1
                'txtCurrentPage.Text = "1"
                ViewState("SortColumn") = "ProductionPlanDate"
                ViewState("SortDirection") = "DESC"
                ViewState("dt") = Nothing
                'SetInitialRow()
                'GetData()
                'RefreshTemp()
                'gvData.ShowFooter = False
                'Else
                '    GetData()
                'Else
                '    gvData.DataSource = ViewState("dtGrid")
                '    gvData.DataBind()

                txtStartDateSearch.Text = Date.Now.AddDays(-(Now.Day) + 1).ToString("yyyy-MM-dd")
                'txtLimit.Attributes.Add("Readonly", "Readonly")

                Dim dtToday As Date = Date.Today
                Dim dtEndOfMonth As Date = DateSerial(dtToday.Year, dtToday.Month + 1, 0)

                txtEndDateSearch.Text = dtEndOfMonth.ToString("yyyy-MM-dd")

                ViewState("Search1") = txtIDSearch.Text
                'ViewState("Search2") = txtBranchSearch.Text
                ViewState("Search3") = txtStartDateSearch.Text
                ViewState("Search4") = txtEndDateSearch.Text
                ViewState("Search5") = txtMachineCode.Text
                'ViewState("Search6") = txtitem.Text
                ViewState("CurrentPage") = 1
                'txtCurrentPage.Text = ViewState("CurrentPage")
                'gvData.PageIndex = 0
                GetDataSearch()
            Else
                Dim Parameter As String = Request("__EVENTARGUMENT")
                If Not String.IsNullOrEmpty(Parameter) Then
                    txtFinishTimeAdd_TextChanged(e, sender)
                End If
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

#Region "Search Action"

    'Protected Sub btnNew_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnNew.Click
    '    Response.Redirect("ProductionPlan_Add.aspx")
    'End Sub

    Protected Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtIDSearch.Text = ""
        txtMachineCode.Text = ""
        'txtBranchSearch.Text = ""
        'txtStartDateSearch.Text = ""
        'txtEndDateSearch.Text = ""
        'hfWorkOrderCode.Value = ""
        'txtWorkOrderCode.Text = ""
        'txtitem.Text = ""
        'txtStartDateSearch.Text = Date.Now.AddDays(-(Now.Day) + 1).ToString("dd-MMM-yyyy")
        'txtLimit.Attributes.Add("Readonly", "Readonly")

        Dim dtToday As Date = Date.Today
        Dim dtEndOfMonth As Date = DateSerial(dtToday.Year, dtToday.Month + 1, 0)

        'txtEndDateSearch.Text = dtEndOfMonth.ToString("dd-MMM-yyyy")

        ViewState("Search1") = ""
        ViewState("Search2") = ""
        ViewState("Search3") = Date.Now.AddDays(-(Now.Day) + 1).ToString("dd-MMM-yyyy")
        ViewState("Search4") = dtEndOfMonth.ToString("dd-MMM-yyyy")
        ViewState("Search5") = ""
        ViewState("Search6") = ""
        GetDataSearch()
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
                Dim txtSalesOrderNoAdd As String = DirectCast(e.Row.FindControl("txtSalesOrderNoAdd"), TextBox).Text
                Dim prodPlanRepository As New ProductionPlanRepository
                Dim salesOrderList As New List(Of SalesOrderPPICModelGV)
                Dim soProdPlanModel As New SoItemSearchCriteria
                With soProdPlanModel
                    .SOCode = txtSalesOrderNoAdd
                    .SortOrder = "ASC"
                    .SortColumn = "ItemParentCode"
                    .SearchValue = ""
                End With
                If Not String.IsNullOrWhiteSpace(txtSalesOrderNoAdd) Then
                    salesOrderList = prodPlanRepository.RetrieveItemBySO(soProdPlanModel, strErrorMessage)
                End If
                If e.Row.Cells(12).Text = "Done" Then
                    e.Row.Cells(14).Enabled = False
                End If
                If DirectCast(e.Row.FindControl("lblProcess"), Label).Text <> "" Then
                    'DirectCast(e.Row.FindControl("ddlProcessAdd"), DropDownList).Visible = True
                    DirectCast(e.Row.FindControl("ddlProcessAdd"), DropDownList).Text = DirectCast(e.Row.FindControl("lblProcess"), Label).Text
                    DirectCast(e.Row.FindControl("lblProcess"), Label).Visible = False

                Else
                    DirectCast(e.Row.FindControl("ddlProcessAdd"), DropDownList).Visible = True
                End If

                Dim item As String = e.Row.Cells(0).Text
                For Each button As Button In e.Row.Cells(2).Controls.OfType(Of Button)()
                    If button.CommandName = "Delete" Then
                        button.Attributes("onclick") = "if(!confirm('Do you want to delete row ?')){ return false; };"
                    End If
                Next

                Session("rowIndex") = e.Row.RowIndex


                Dim hfItemParentCode As HiddenField = DirectCast(e.Row.FindControl("hfItemParentCode"), HiddenField)

                Dim ddlProduct As DropDownList = DirectCast(e.Row.FindControl("ddlProduct"), DropDownList)
                ddlProduct.DataSource = salesOrderList
                ddlProduct.DataValueField = "ItemParentCode"
                ddlProduct.DataTextField = "ItemParentName"
                ddlProduct.DataBind()

                Dim data As DataRowView = TryCast(e.Row.DataItem, DataRowView)
                Dim isDraft As Boolean = data IsNot Nothing AndAlso data.Row.Table.Columns.Contains("DraftChecked")
                If isDraft Then
                    For Each id As String In DraftHiddenIds
                        DirectCast(e.Row.FindControl(id), HiddenField).Value = Convert.ToString(data(id))
                    Next
                    DirectCast(e.Row.FindControl("chkproses"), CheckBox).Checked = Not data.Row.IsNull("DraftChecked") AndAlso CBool(data("DraftChecked"))
                    ' The markup normally renders the database timestamp, not uncommitted date text.
                    DirectCast(e.Row.FindControl("txtStartDateAdd"), TextBox).Text = Convert.ToString(data("StartDate"))
                    DirectCast(e.Row.FindControl("txtFinishDateAdd"), TextBox).Text = Convert.ToString(data("FinishDate"))
                End If
                RestorePlanSelection(ddlProduct, hfItemParentCode.Value, If(isDraft, Convert.ToString(data("ItemName")), String.Empty), isDraft)


                Dim materialSearchModel As New MsMaterialSearchCriteriaModel
                With materialSearchModel
                    '.Pk_MsMaterial = 0
                    .ItemParentCode = ddlProduct.SelectedValue ' Session("Material.ItemParentCode").ToString()
                    .SearchTerm = ""
                    .SortOrder = "ASC"
                    .CurrentPage = 1
                    .SortColumn = "MaterialCode"
                End With

                Dim errMsg As String = ""
                Dim materialRepo As New MaterialRepository
                Dim materialList As List(Of Ms_Material) = Nothing
                If Not String.IsNullOrWhiteSpace(ddlProduct.SelectedValue) Then
                    materialList = materialRepo.GetMaterialPopUpList(materialSearchModel, errMsg)
                End If
                If (errMsg = String.Empty) Then
                    Dim ddlMaterial As DropDownList = DirectCast(e.Row.FindControl("ddlMaterial"), DropDownList)
                    ddlMaterial.DataSource = materialList
                    ddlMaterial.DataValueField = "MaterialCode"
                    ddlMaterial.DataTextField = "MaterialName"
                    ddlMaterial.DataBind()
                    If data IsNot Nothing AndAlso data.Row.Table.Columns.Contains("MaterialCode") Then
                        RestorePlanSelection(ddlMaterial, Convert.ToString(data("MaterialCode")), If(isDraft, Convert.ToString(data("MaterialName")), String.Empty), isDraft)
                    End If
                Else
                    Throw New Exception(errMsg)
                End If
            End If

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "callCSSCombobox();", True)
            updatePanelgv.Update()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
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

    Protected Sub gvData_RowEditing(ByVal sender As Object, ByVal e As GridViewEditEventArgs) _
        Handles gvData.RowEditing
        Try

            Me.gvData.EditIndex = e.NewEditIndex
            'Me.BindMyData()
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

    'Protected Sub gvData_RowDeleting(ByVal sender As Object,
    '                                 ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) _
    '    Handles gvData.RowDeleting
    '    Try
    '        gvData.SelectedIndex = e.RowIndex
    '        Session("ProductionPlanDelete.Pk") = ""
    '        Session("ProductionPlanDelete.Pk") = gvData.SelectedDataKey.Item(0)

    '        Response.Redirect("ProductionPlan_Delete.aspx")
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub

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
                headerCell.ColumnSpan = 13
                headerGridRow.Cells.Add(headerCell)


                gvData.Controls(0).Controls.AddAt(0, headerGridRow)

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Private Sub SwitchGvProdPlanMode(isEditMode As Boolean)

        Dim grvDataEdit As GridViewRow = gvData.Rows(editRow)

        'Production Process
        Dim lblProcess As Label = grvDataEdit.FindControl("lblProcess")
        Dim hfPlanCode As HiddenField = grvDataEdit.FindControl("lblProductionPlanCode")
        'Command Button
        Dim lnkBtnEdit As LinkButton = grvDataEdit.FindControl("lnkBtnEdit")
        Dim lnkBtnUpdate As LinkButton = grvDataEdit.FindControl("lnkBtnUpdate")
        Dim lnkBtnCancel As LinkButton = grvDataEdit.FindControl("lnkBtnCancel")
        lnkBtnEdit.Visible = Not isEditMode
        lnkBtnUpdate.Visible = isEditMode
        lnkBtnCancel.Visible = isEditMode

        'Material Code
        'Dim lblCode As Label = grvDataEdit.FindControl("lblCode")
        Dim tblEditCode As HtmlTable = grvDataEdit.FindControl("tblEditCode")
        Dim txtCodeEdit As TextBox = grvDataEdit.FindControl("txtCodeEdit")
        Dim btnCodeEdit As Button = grvDataEdit.FindControl("btnCodeEdit")

        'lblCode.Visible = Not isEditMode
        tblEditCode.Visible = isEditMode

        'Material Name
        'Dim lblName As Label = grvDataEdit.FindControl("lblName")
        'Dim lblNameEdit As Label = grvDataEdit.FindControl("lblNameEdit")
        'lblName.Visible = Not isEditMode
        'lblNameEdit.Visible = isEditMode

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
                'lblNameEdit.Visible = False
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
                'lblNameEdit.Visible = isEditMode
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
                'lblNameEdit.Visible = False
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
                'lblNameEdit.Visible = False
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

            Dim StockSO As String = CType(grvDataRow.FindControl("lblItemStockSO"), Label).Text
            Dim StockWH As String = CType(grvDataRow.FindControl("lblItemStockWH"), Label).Text
            Dim StockWP As String = CType(grvDataRow.FindControl("lblItemStockWP"), Label).Text

            Dim materialCode As String = CType(grvDataRow.FindControl("ddlMaterial"), DropDownList).SelectedValue
            Dim materialName As String = SelectedPlanText(CType(grvDataRow.FindControl("ddlMaterial"), DropDownList))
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
        Dim productionRepo As New ProductionPlanRepository
        'Dim grvDataRow As GridViewRow = gvData.FooterRow
        Dim gvRow As GridViewRow = CType(CType(sender, Control).Parent.Parent,
                                       GridViewRow)
        Session("rowIndex") = gvRow.RowIndex
        Try
            Dim rowIndex As Integer = Integer.Parse(Session("rowIndex"))
            'Sales Order
            Dim lblPkTrProductionPlanId As Label = DirectCast(gvData.Rows(rowIndex).FindControl("lblPkTrProductionPlanId"), Label)
            Dim ddlProcessAdd As DropDownList = DirectCast(gvData.Rows(rowIndex).FindControl("ddlProcessAdd"), DropDownList)
            Dim txtSalesOrder As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtSalesOrderNoAdd"), TextBox)
            Dim txtWorkOrder As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtWO"), TextBox)

            DirectCast(gvData.Rows(rowIndex).FindControl("hfPkSOId"), HiddenField).Value = Nothing 'CType(gvData.FindControl("hfPkSOId"), HiddenField).Value = Nothing

            Dim btnSalesOrderNoAdd As Button = DirectCast(gvData.Rows(rowIndex).FindControl("btnSalesOrderNoAdd"), Button) 'grvDataRow.FindControl("btnSalesOrderNoAdd")
            txtSalesOrder.Visible = True
            btnSalesOrderNoAdd.Visible = True

            'customer
            Dim txtCustomerAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtCustomerAdd"), TextBox)
            txtCustomerAdd.Text = String.Empty
            txtCustomerAdd.Visible = False
            DirectCast(gvData.Rows(rowIndex).FindControl("hfCustomerAddCode"), HiddenField).Value = Nothing

            '----Item Parent----
            Dim ddlProduct As DropDownList = DirectCast(gvData.Rows(rowIndex).FindControl("ddlProduct"), DropDownList)
            Dim hfItemParentCode As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfItemParentCode"), HiddenField)
            ddlProduct.SelectedValue = String.Empty
            ddlProduct.Visible = False
            DirectCast(gvData.Rows(rowIndex).FindControl("hfItemParentCode"), HiddenField).Value = Nothing ' CType(grvDataRow.FindControl("hfItemParentCode"), HiddenField).Value = Nothing
            Dim lblProduct As Label = DirectCast(gvData.Rows(rowIndex).FindControl("lblProduct"), Label)
            'Dim btnItemSo As Button = DirectCast(gvData.Rows(rowIndex).FindControl("btnItemSo"), Button)
            '----End Item Parent

            'Material
            'DirectCast(gvData.Rows(rowIndex).FindControl("ddlMaterial"), DropDownList).SelectedValue = "0" 'CType(grvDataRow.FindControl("txtMaterialCodeAdd"), TextBox).Text = String.Empty
            'DirectCast(gvData.Rows(rowIndex).FindControl("ddlMaterial"), DropDownList).SelectedItem.Text = "" 'CType(grvDataRow.FindControl("lblMaterialNameAdd"), Label).Text = String.Empty
            'DirectCast(gvData.Rows(rowIndex).FindControl("lblGradeAdd"), Label).Text = String.Empty 'CType(grvDataRow.FindControl("lblGradeAdd"), Label).Text = String.Empty

            'Material
            Dim ddlMaterial As DropDownList = DirectCast(gvData.Rows(rowIndex).FindControl("ddlMaterial"), DropDownList)
            'Dim lblMaterialCodeAdd As TextBox = gvData.FindControl("lblMaterialCodeAdd")
            'Dim lblMaterialNameAdd As Label = DirectCast(gvData.Rows(rowIndex).FindControl("lblMaterialNameAdd"), Label)
            Dim lblGradeAdd As Label = DirectCast(gvData.Rows(rowIndex).FindControl("lblGradeAdd"), Label)
            'Dim lblCode As Label = DirectCast(gvData.Rows(rowIndex).FindControl("lblCode"), Label)

            'Dim btnMaterialCodeAdd As Button = DirectCast(gvData.Rows(rowIndex).FindControl("btnMaterialCodeAdd"), Button)

            '----Stock 
            Dim prodPlanRepository As New ProductionPlanRepository
            Dim txtStockSO As Label = DirectCast(gvData.Rows(rowIndex).FindControl("lblItemStockSO"), Label)

            Dim txtStockWP As Label = DirectCast(gvData.Rows(rowIndex).FindControl("lblItemStockWP"), Label)

            Dim txtStockWH As Label = DirectCast(gvData.Rows(rowIndex).FindControl("lblItemStockWH"), Label)
            Dim txtQtyAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtQtyAdd"), TextBox) 'grvDataRow.FindControl("txtQtyAdd")
            'Quantity
            If ddlProcessAdd.Text <> "P2" Then
                txtQtyAdd.Text = String.Empty
                txtQtyAdd.Visible = False
            End If

            'Unit
            Dim txtUnitAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtUnitAdd"), TextBox) 'grvDataRow.FindControl("txtUnitAdd")


            '----Tooling----
            Dim hfToolingIdMale As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfToolingIdMale"), HiddenField)
            Dim txtMaleAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtMaleAdd"), TextBox)
            Dim btnMaleAdd As Button = DirectCast(gvData.Rows(rowIndex).FindControl("btnMaleAdd"), Button)

            Dim hfToolingIdFemale As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfToolingIdFemale"), HiddenField)
            Dim txtFemaleAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtFemaleAdd"), TextBox)
            Dim btnFemaleAdd As Button = DirectCast(gvData.Rows(rowIndex).FindControl("btnFemaleAdd"), Button)

            'Dim lblToolingHeaderId As Label = salesCode.Cells(11).FindControl("lblToolingHeaderId")

            Dim hfLengthTooling As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfLengthTooling"), HiddenField)
            Dim hfWidthTooling As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfWidthTooling"), HiddenField)
            Dim hfHeigthTooling As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfHeigthTooling"), HiddenField)
            '----End Tooling

            'Chamber
            Dim hfChamberId As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfChamberId"), HiddenField)
            Dim txtSChamberAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtSChamberAdd"), TextBox) 'grvDataRow.FindControl("txtSChamberAdd")
            txtSChamberAdd.Text = String.Empty
            txtSChamberAdd.Visible = False

            DirectCast(gvData.Rows(rowIndex).FindControl("hfChamberId"), HiddenField).Value = Nothing 'CType(grvDataRow.FindControl("hfChamberId"), HiddenField).Value = Nothing
            Dim btnSChamberAdd As Button = DirectCast(gvData.Rows(rowIndex).FindControl("btnSChamberAdd"), Button) 'grvDataRow.FindControl("btnSChamberAdd")
            btnSChamberAdd.Visible = False

            'M/C
            Dim txtMcAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtMcAdd"), TextBox) 'grvDataRow.FindControl("txtMcAdd")
            txtMcAdd.Text = String.Empty
            txtMcAdd.Visible = False

            Dim hfMCId As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfMCId"), HiddenField) 'CType(grvDataRow.FindControl("hfMCId"), HiddenField).Value = Nothing
            Dim btnMCAdd As Button = DirectCast(gvData.Rows(rowIndex).FindControl("btnMCAdd"), Button) 'grvDataRow.FindControl("btnMCAdd")
            btnMCAdd.Visible = False

            'CAV
            Dim txtCavAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtCavAdd"), TextBox) 'grvDataRow.FindControl("txtCavAdd")
            txtCavAdd.Text = String.Empty
            txtCavAdd.Visible = False

            'C/T
            Dim txtCtAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtCtAdd"), TextBox) 'grvDataRow.FindControl("txtCtAdd")
            txtCtAdd.Text = String.Empty
            txtCtAdd.Visible = False

            'Start Date and Start Time
            Dim txtStartDateAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtStartDateAdd"), TextBox) 'CType(grvDataRow.FindControl("txtStartDateAdd"), TextBox)
            Dim txtStartTimeAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtStartTimeAdd"), TextBox) 'CType(grvDataRow.FindControl("txtStartTimeAdd"), TextBox)

            txtStartDateAdd.Text = String.Empty
            txtStartDateAdd.Visible = False
            txtStartTimeAdd.Text = String.Empty
            txtStartTimeAdd.Visible = False

            'Finish Date and Time
            Dim txtFinishDateAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtFinishDateAdd"), TextBox) 'CType(grvDataRow.FindControl("txtFinishDateAdd"), TextBox)
            Dim txtFinishTimeAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtFinishTimeAdd"), TextBox) 'CType(grvDataRow.FindControl("txtFinishTimeAdd"), TextBox)

            txtFinishDateAdd.Text = String.Empty
            txtFinishDateAdd.Visible = False
            txtFinishTimeAdd.Text = String.Empty
            txtFinishTimeAdd.Visible = False

            'Total Time
            Dim txtTotalTimeAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtTotalTimeAdd"), TextBox) 'grvDataRow.FindControl("txtTotalTimeAdd")
            txtTotalTimeAdd.Text = String.Empty
            txtTotalTimeAdd.Visible = False

            'Delivery Date
            Dim txtDeliveryDateAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtDeliveryDateAdd"), TextBox) 'grvDataRow.FindControl("txtDeliveryDateAdd")
            txtDeliveryDateAdd.Text = String.Empty
            txtDeliveryDateAdd.Visible = False

            'Remarks
            Dim txtRemarkAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtRemarkAdd"), TextBox)  'grvDataRow.FindControl("txtRemarkAdd")
            txtRemarkAdd.Text = String.Empty
            txtRemarkAdd.Visible = False

            'get Pk Max
            Dim maxId As Integer
            Dim objValue As Object
            Dim dt As DataTable = New DataTable()
            dt = TryCast(ViewState("dtGrid"), DataTable)

            ' The first argument is the aggregate expression (Max(ColumnName)). 
            ' The second argument is a filter expression (use "" or Nothing for no filter).
            objValue = dt.Compute("Max(Pk_TrProductionPlan)", "")
            If objValue <> "" Then ' IsNot DBNull.Value AndAlso objValue IsNot Nothing Then
                maxId = Convert.ToInt64(objValue)
            Else
                maxId = 0
            End If

            Dim ddlProcess As DropDownList = CType(sender, DropDownList)
            If ddlProcess.SelectedValue = "P1" And txtSalesOrder.Text = "" Then

                txtQtyAdd.Visible = False
                txtUnitAdd.Visible = False
                txtStartDateAdd.Visible = True
                txtStartTimeAdd.Visible = True

                txtFinishDateAdd.Visible = True
                txtFinishTimeAdd.Visible = True

                txtTotalTimeAdd.Visible = True

                txtDeliveryDateAdd.Visible = True

            End If

            If ddlProcess.SelectedValue = "P3" Then

                txtQtyAdd.Visible = False
                txtUnitAdd.Visible = False
            End If

            Dim countrowgrid As Int16 = gvData.Rows.Count

            If ddlProcess.SelectedValue = "P4" Then
                lblPkTrProductionPlanId.Text = maxId + 1
                'Sales Order
                rowIndex = IIf(rowIndex - 1 < 0, 1, rowIndex)
                Session("txtSalesOrderP4") = IIf(countrowgrid > 1, DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtSalesOrderNoAdd"), TextBox).Text, "")
                txtSalesOrder.Text = String.Empty
                If rowIndex > 1 Then
                    DirectCast(gvData.Rows(rowIndex).FindControl("hfPkSOId"), HiddenField).Value = Nothing
                End If

                'btnItemSo.Visible = False
                txtQtyAdd.Visible = False
                txtSalesOrder.Visible = False
                btnSalesOrderNoAdd.Visible = False
                'btnMaterialCodeAdd.Visible = False
                txtCustomerAdd.Visible = False
                txtQtyAdd.Visible = False
                txtUnitAdd.Visible = False
                txtSChamberAdd.Visible = False
                btnSChamberAdd.Visible = False
                txtMcAdd.Visible = True
                btnMCAdd.Visible = True
                'lblCode.Visible = False
                txtMcAdd.Text = IIf(countrowgrid > 1, DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtMcAdd"), TextBox).Text, "")
                hfMCId.Value = IIf(countrowgrid > 1, DirectCast(gvData.Rows(rowIndex - 1).FindControl("hfMCId"), HiddenField).Value, "")
                'Session("Pk_Chamber")
                Dim txtStartDateAddP4 As TextBox = IIf(countrowgrid > 0, DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtFinishDateAdd"), TextBox), "")
                Dim txtStartTimeAddP4 As TextBox = IIf(countrowgrid > 0, DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtFinishTimeAdd"), TextBox), "")
                Dim txtDeliveryDateAddP4 As TextBox = IIf(countrowgrid > 0, DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtDeliveryDateAdd"), TextBox), "")


                txtStartDateAdd.Text = txtStartDateAddP4.Text
                txtStartDateAdd.Visible = True
                txtStartTimeAdd.Text = txtStartTimeAddP4.Text
                txtStartTimeAdd.Visible = True

                txtFinishDateAdd.Text = String.Empty 'txtStartDateAddP4.Text
                txtFinishDateAdd.Visible = True
                txtFinishTimeAdd.Text = String.Empty
                txtFinishTimeAdd.Visible = True

                txtTotalTimeAdd.Text = String.Empty
                txtTotalTimeAdd.Visible = True

                txtDeliveryDateAdd.Text = txtDeliveryDateAddP4.Text
                txtDeliveryDateAdd.Visible = False


                txtRemarkAdd.Text = String.Empty
                txtRemarkAdd.Visible = True

                txtMaleAdd.Visible = False
                txtFemaleAdd.Visible = False
                btnMaleAdd.Visible = False
                btnFemaleAdd.Visible = False
                txtMaleAdd.ReadOnly = False
                txtFemaleAdd.ReadOnly = False


                '----Cavity----
                txtCavAdd.Visible = False
                txtWorkOrder.Visible = False

                lblProduct.Visible = True
                lblProduct.Text = "STOP"
            End If

            If ddlProcess.SelectedValue = "P5" Then
                lblPkTrProductionPlanId.Text = maxId + 1

                rowIndex = IIf(rowIndex - 1 < 0, 1, rowIndex)

                'Sales Order
                Session("txtSalesOrderP4") = IIf(countrowgrid > 1, DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtSalesOrderNoAdd"), TextBox).Text, "")
                txtSalesOrder.Text = String.Empty
                DirectCast(gvData.Rows(rowIndex).FindControl("hfPkSOId"), HiddenField).Value = Nothing 'CType(gvData.FindControl("hfPkSOId"), HiddenField).Value = Nothing

                'btnItemSo.Visible = False
                txtQtyAdd.Visible = False
                txtSalesOrder.Visible = False
                btnSalesOrderNoAdd.Visible = False
                'btnMaterialCodeAdd.Visible = False
                txtCustomerAdd.Visible = False
                txtQtyAdd.Visible = False
                txtUnitAdd.Visible = False
                txtSChamberAdd.Visible = False
                btnSChamberAdd.Visible = False
                txtMcAdd.Visible = True
                btnMCAdd.Visible = True
                'lblCode.Visible = False
                txtMcAdd.Text = IIf(countrowgrid > 1, DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtMcAdd"), TextBox).Text, "")
                hfMCId.Value = IIf(countrowgrid > 1, DirectCast(gvData.Rows(rowIndex - 1).FindControl("hfMCId"), HiddenField).Value, "")
                'Session("Pk_Chamber")
                Dim txtStartDateAddP4 As TextBox = IIf(countrowgrid > 1, DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtFinishDateAdd"), TextBox), "")
                Dim txtStartTimeAddP4 As TextBox = IIf(countrowgrid > 1, DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtFinishTimeAdd"), TextBox), "")
                Dim txtDeliveryDateAddP4 As TextBox = IIf(countrowgrid > 1, DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtDeliveryDateAdd"), TextBox), "")

                txtStartDateAdd.Text = txtStartDateAddP4.Text
                txtStartDateAdd.Visible = True
                txtStartTimeAdd.Text = txtStartTimeAddP4.Text
                txtStartTimeAdd.Visible = True

                txtFinishDateAdd.Text = String.Empty 'txtStartDateAddP4.Text
                txtFinishDateAdd.Visible = True
                txtFinishTimeAdd.Text = String.Empty
                txtFinishTimeAdd.Visible = True

                txtTotalTimeAdd.Text = String.Empty
                txtTotalTimeAdd.Visible = True

                txtDeliveryDateAdd.Text = txtDeliveryDateAddP4.Text
                txtDeliveryDateAdd.Visible = False


                txtRemarkAdd.Text = String.Empty
                txtRemarkAdd.Visible = True

                txtMaleAdd.Visible = False
                txtFemaleAdd.Visible = False
                btnMaleAdd.Visible = False
                btnFemaleAdd.Visible = False
                txtMaleAdd.ReadOnly = False
                txtFemaleAdd.ReadOnly = False


                '----Cavity----
                txtCavAdd.Visible = False
                lblProduct.Visible = True
                lblProduct.Text = "SERVICE"
                txtWorkOrder.Visible = False
            End If

            '======If Edit Rows======================================================
            If ddlProcess.SelectedValue = "P1" And txtSalesOrder.Text <> "" Then

                Dim product As String = prodPlanRepository.GetItemBySO(txtSalesOrder.Text)
                Dim arrProduct As Array = product.Split("|")

                txtCustomerAdd.ReadOnly = True
                txtCustomerAdd.Visible = True
                txtCustomerAdd.Text = GetCustomerName(txtSalesOrder.Text)

                txtStockSO.Visible = False
                txtStockWP.Visible = False
                txtStockWH.Visible = False
                ddlProduct.Visible = True
                hfItemParentCode.Value = arrProduct(0).ToString
                ddlProduct.SelectedValue = arrProduct(0).ToString
                ddlProduct.Text = arrProduct(1).ToString

                Dim codeItem As String = If(hfItemParentCode.Value.ToString = "", GetItemCode(txtSalesOrder.Text), hfItemParentCode.Value.ToString)

                Dim toolingMale As MsToolingHeader = ToolingRepository.GetToolingHeaderByIdMale(codeItem)

                hfToolingIdMale.Value = toolingMale.Pk_MsToolingHeader
                txtMaleAdd.Text = toolingMale.ToolingName

                Dim toolingHeader As MsToolingHeader = ToolingRepository.GetToolingHeaderById(CType(toolingMale.Pk_MsToolingHeader,
                                                                                                Long))

                Dim toolingFemale As MsToolingHeader = ToolingRepository.GetToolingHeaderByIdFemale(codeItem)

                hfToolingIdFemale.Value = toolingFemale.Pk_MsToolingHeader
                txtFemaleAdd.Text = toolingFemale.ToolingName
                hfLengthTooling.Value = toolingHeader.DimensionLength
                hfWidthTooling.Value = toolingHeader.DimensionWidth
                hfHeigthTooling.Value = toolingHeader.DimensionHeight

                txtMaleAdd.Visible = True
                txtFemaleAdd.Visible = True
                btnMaleAdd.Visible = True
                btnFemaleAdd.Visible = True
                txtMaleAdd.ReadOnly = True
                txtFemaleAdd.ReadOnly = True

                '----Cavity----
                txtCavAdd.Visible = False
                txtCavAdd.Text = toolingHeader.Cavity
                txtCavAdd.ReadOnly = False

                '----Chamber----
                Dim arrChamber As ArrayList = GetChamber(txtSalesOrder.Text)
                txtSChamberAdd.Visible = True
                btnSChamberAdd.Visible = True
                txtSChamberAdd.Text = arrChamber(1).ToString
                hfChamberId.Value = arrChamber(0).ToString
                txtSChamberAdd.ReadOnly = True

                '----Machine Code
                txtMcAdd.Visible = True
                btnMCAdd.Visible = True
                txtMcAdd.ReadOnly = True

                Dim arrMachine As ArrayList = GetMachine(txtSalesOrder.Text)
                txtMcAdd.Text = arrMachine(1).ToString
                hfMCId.Value = arrMachine(0).ToString

                txtStartDateAdd.Visible = True
                txtStartTimeAdd.Visible = True
                txtFinishDateAdd.Visible = True
                txtFinishTimeAdd.Visible = True
                txtTotalTimeAdd.Visible = True

                Dim arrStartDate As ArrayList = GetStartDateTime(txtSalesOrder.Text)
                txtStartDateAdd.Visible = True
                txtStartTimeAdd.Visible = True
                txtStartDateAdd.Text = arrStartDate(0)
                txtStartTimeAdd.Text = arrStartDate(1)
                '----Delivery Date
                txtDeliveryDateAdd.Visible = True
                txtDeliveryDateAdd.Text = GetDelivery(txtSalesOrder.Text)
                Dim vDelivery As DateTime = txtDeliveryDateAdd.Text
                txtDeliveryDateAdd.Text = vDelivery.ToString("dd-MMM-yyyy")
                txtDeliveryDateAdd.ReadOnly = False

                '----Hide Control----
                ddlMaterial.Visible = False
                'lblCode.Visible = False
                'txtQtyAdd.Visible = False
                txtUnitAdd.Visible = False
                txtCtAdd.Visible = False

                Dim ReturnCalcutale As String = productionRepo.CalculateTimePPIC(ddlProcess.Text, 0, 0, 0, txtStartDateAdd.Text, txtStartTimeAdd.Text, "", "", "", False, "", "")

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


            End If

            If ddlProcess.SelectedValue = "P2" And txtSalesOrder.Text <> "" Then
                txtSalesOrder.ReadOnly = True
                ddlProduct.Visible = True

                txtCustomerAdd.ReadOnly = True
                txtCustomerAdd.Visible = True
                txtCustomerAdd.Text = GetCustomerName(txtSalesOrder.Text)

                Dim product As String = prodPlanRepository.GetItemBySO(txtSalesOrder.Text)
                Dim arrProduct As Array = product.Split("|")

                Dim codeItem As String = If(hfItemParentCode.Value.ToString = "", GetItemCode(txtSalesOrder.Text), hfItemParentCode.Value.ToString)

                Dim toolingMale As MsToolingHeader = ToolingRepository.GetToolingHeaderByIdMale(codeItem)

                hfToolingIdMale.Value = toolingMale.Pk_MsToolingHeader
                txtMaleAdd.Text = toolingMale.ToolingName

                Dim toolingHeader As MsToolingHeader = ToolingRepository.GetToolingHeaderById(CType(toolingMale.Pk_MsToolingHeader,
                                                                                                Long))

                Dim toolingFemale As MsToolingHeader = ToolingRepository.GetToolingHeaderByIdFemale(codeItem)

                hfToolingIdFemale.Value = toolingFemale.Pk_MsToolingHeader
                txtFemaleAdd.Text = toolingFemale.ToolingName
                hfLengthTooling.Value = toolingHeader.DimensionLength
                hfWidthTooling.Value = toolingHeader.DimensionWidth
                hfHeigthTooling.Value = toolingHeader.DimensionHeight

                txtStockSO.Visible = True
                txtStockWP.Visible = True
                txtStockWH.Visible = True
                hfItemParentCode.Value = arrProduct(0).ToString
                ddlProduct.Text = arrProduct(1).ToString
                txtStockSO.Text = prodPlanRepository.GetQtySO(hfItemParentCode.Value, txtSalesOrder.Text)
                txtStockWP.Text = prodPlanRepository.GetQtyWP(hfItemParentCode.Value)
                txtStockWH.Text = prodPlanRepository.GetQtyWH(hfItemParentCode.Value)

                'lblCode.Visible = True
                lblGradeAdd.Visible = True
                'btnMaterialCodeAdd.Visible = True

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
                txtStartDateAdd.ReadOnly = False
                txtStartTimeAdd.ReadOnly = False
                txtFinishDateAdd.ReadOnly = False
                txtFinishTimeAdd.ReadOnly = False
                txtTotalTimeAdd.ReadOnly = True
                '----End Date handler----

                '----CycleTime----
                txtCtAdd.Visible = True
                txtCtAdd.Text = arrProduct(3)
                txtCtAdd.ReadOnly = False


                '----Cavity----
                txtCavAdd.Visible = True
                txtCavAdd.Text = toolingHeader.Cavity
                txtCavAdd.ReadOnly = True

                Dim arrChamber As ArrayList = GetChamber(txtSalesOrder.Text)

                '----Chamber----
                txtSChamberAdd.Visible = True
                btnSChamberAdd.Visible = True

                txtSChamberAdd.Text = arrChamber(1).ToString
                hfChamberId.Value = arrChamber(0).ToString
                txtSChamberAdd.ReadOnly = True

                '----Machine Code
                txtMcAdd.Visible = True
                btnMCAdd.Visible = True
                txtMcAdd.ReadOnly = True

                Dim arrMachine As ArrayList = GetMachine(txtSalesOrder.Text)
                txtMcAdd.Text = arrMachine(1).ToString
                hfMCId.Value = arrMachine(0).ToString


                '----Delivery Date
                txtDeliveryDateAdd.Visible = True
                txtDeliveryDateAdd.Text = GetDelivery(txtSalesOrder.Text)
                Dim vDelivery As DateTime = txtDeliveryDateAdd.Text
                txtDeliveryDateAdd.Text = vDelivery.ToString("dd-MMM-yyyy")
                txtDeliveryDateAdd.ReadOnly = False
                '----Hide Control----
                'txtMaterialCodeAdd.Visible = True
                txtQtyAdd.Visible = True

                'Unit
                txtUnitAdd.Visible = True
                'Dim uomQty As String = salesCode.Cells(8).Text
                txtUnitAdd.Text = arrProduct(2)
                txtUnitAdd.ReadOnly = True

                txtRemarkAdd.ReadOnly = False
            End If

            If ddlProcess.SelectedValue = "P3" And txtSalesOrder.Text <> "" Then
                txtCustomerAdd.ReadOnly = True
                txtCustomerAdd.Visible = True
                txtCustomerAdd.Text = GetCustomerName(txtSalesOrder.Text)
                txtSalesOrder.ReadOnly = True
                ddlProduct.Visible = True
                ddlMaterial.Visible = True
                txtRemarkAdd.ReadOnly = False


                Dim codeItem As String = If(hfItemParentCode.Value.ToString = "", GetItemCode(txtSalesOrder.Text), hfItemParentCode.Value.ToString)

                Dim toolingMale As MsToolingHeader = ToolingRepository.GetToolingHeaderByIdMale(codeItem)

                hfToolingIdMale.Value = toolingMale.Pk_MsToolingHeader
                txtMaleAdd.Text = toolingMale.ToolingName

                Dim toolingHeader As MsToolingHeader = ToolingRepository.GetToolingHeaderById(CType(toolingMale.Pk_MsToolingHeader,
                                                                                                Long))

                Dim toolingFemale As MsToolingHeader = ToolingRepository.GetToolingHeaderByIdFemale(codeItem)

                Dim product As String = prodPlanRepository.GetItemBySO(txtSalesOrder.Text)
                Dim arrProduct As Array = product.Split("|")

                hfItemParentCode.Value = arrProduct(0).ToString
                ddlProduct.Text = arrProduct(1).ToString

                txtStockSO.Visible = False
                txtStockWP.Visible = False
                txtStockWH.Visible = False

                'txtQtyAdd.Visible = False

                txtUnitAdd.Visible = False

                ddlMaterial.Visible = False
                lblGradeAdd.Visible = False

                Dim arrChamber As ArrayList = GetChamber(txtSalesOrder.Text)

                '----Chamber----
                txtSChamberAdd.Visible = True
                btnSChamberAdd.Visible = True

                txtSChamberAdd.Text = arrChamber(1).ToString
                hfChamberId.Value = arrChamber(0).ToString
                txtSChamberAdd.ReadOnly = True

                '----Machine Code
                txtMcAdd.Visible = True
                btnMCAdd.Visible = True
                txtMcAdd.ReadOnly = True

                Dim arrMachine As ArrayList = GetMachine(txtSalesOrder.Text)
                txtMcAdd.Text = arrMachine(1).ToString
                hfMCId.Value = arrMachine(0).ToString

                '--Tooling
                txtMaleAdd.Text = New ToolingRepository().GetToolingHeaderByIdMale(hfItemParentCode.Value.ToString()).ToolingName
                hfToolingIdMale.Value = New ToolingRepository().GetToolingHeaderByIdMale(hfItemParentCode.Value.ToString()).Pk_MsToolingHeader
                txtMaleAdd.ReadOnly = True

                txtFemaleAdd.Text = New ToolingRepository().GetToolingHeaderByIdFemale(hfItemParentCode.Value.ToString()).ToolingName
                hfToolingIdFemale.Value = New ToolingRepository().GetToolingHeaderByIdFemale(hfItemParentCode.Value.ToString()).Pk_MsToolingHeader
                txtFemaleAdd.ReadOnly = True


                txtMaleAdd.Visible = True
                txtFemaleAdd.Visible = True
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
                txtCavAdd.Text = toolingHeader.Cavity 'GetCAV(txtSalesOrder.Text)
                txtCavAdd.ReadOnly = True

                '----Chamber----
                txtSChamberAdd.Visible = True
                btnSChamberAdd.Visible = True
                txtSChamberAdd.ReadOnly = True

                txtStartDateAdd.Text = DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtFinishDateAdd"), TextBox).Text 'prodPlan.Cavity'prodPlan.ProdPlanFinishDateTime.ToString("dd MMM yyyy")
                txtStartTimeAdd.Text = DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtFinishTimeAdd"), TextBox).Text 'prodPlan.ProdPlanFinishDateTime.ToString("HH:mm:ss")

                txtFinishDateAdd.Text = DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtFinishDateAdd"), TextBox).Text 'prodPlan.Cavity'prodPlan.ProdPlanFinishDateTime.ToString("dd MMM yyyy")


                '----Delivery Date
                txtDeliveryDateAdd.Visible = True
                txtDeliveryDateAdd.Text = GetDelivery(txtSalesOrder.Text)
                txtDeliveryDateAdd.Text = DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtDeliveryDateAdd"), TextBox).Text 'prodPlan.DeliveryDate
                txtDeliveryDateAdd.ReadOnly = False

                txtCtAdd.Text = 0 'IIf(salesCode.Cells(10).Text = "", 0, salesCode.Cells(10).Text)

                Dim ReturnCalcutale As String = ""

                If Not String.IsNullOrWhiteSpace(txtStartDateAdd.Text) And Not String.IsNullOrWhiteSpace(txtStartTimeAdd.Text) Then
                    productionRepo.CalculateTimePPIC(ddlProcess.Text, 0, 0, 0, txtStartDateAdd.Text, txtStartTimeAdd.Text, "", "", "", False, "", "")
                End If


                'AmPm = AmPm.Substring(9, 2)
                txtFinishDateAdd.Text = txtStartDateAdd.Text

                If (strErrorMessage <> "") Then
                    Throw New Exception(strErrorMessage)
                End If

                Dim arrCal As Array
                Dim vTime As String = ""
                Dim vFinishTime As String = ""
                Dim vFinishDate As String = ""

                If Not String.IsNullOrWhiteSpace(ReturnCalcutale) Then
                    arrCal = ReturnCalcutale.Split("|")
                    vTime = arrCal(0).ToString()
                    vFinishDate = arrCal(1).ToString()
                    vFinishTime = arrCal(2).ToString()


                    txtTotalTimeAdd.Text = vTime

                    txtFinishDateAdd.Text = vFinishDate

                    txtFinishTimeAdd.Text = DateTime.ParseExact(vFinishTime, "HH:mm:ss", CultureInfo.InvariantCulture).ToString("HH:mm:ss")
                End If
                '----Hide Control----
                ddlMaterial.Visible = False
                'lblCode.Visible = False
                'txtQtyAdd.Visible = False
                txtUnitAdd.Visible = False
                txtCtAdd.Visible = False
            End If


            If ddlProcess.SelectedValue = "P4" And txtSalesOrder.Text <> "" Then
                '----Tooling----
                txtMaleAdd.Visible = False
                txtFemaleAdd.Visible = False
                btnMaleAdd.Visible = False
                btnFemaleAdd.Visible = False
                txtMaleAdd.ReadOnly = False
                txtFemaleAdd.ReadOnly = False
                txtMcAdd.Visible = False
                btnMCAdd.Visible = False

                '----Cavity----
                txtCavAdd.Visible = False
                txtDeliveryDateAdd.Visible = False
            End If
            '=====End====================================================================================================================

            'For i As Integer = 0 To gvData.Rows.Count - 1
            RowColourGridNormal()
            'Next
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "callCSSCombobox();", True)
            updatePanelgv.Update()
        Catch ex As Exception
            ApplicationLogger.Error("ddlProcessAdd_OnSelectedIndexChanged", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Public Function GetProductName(soNo As String) As ArrayList
        Dim arrProduct As New ArrayList

        For Each dt As GridViewRow In gvData.Rows

            If soNo = TryCast(dt.FindControl("txtSalesOrderNoAdd"), TextBox).Text Then
                arrProduct.Add(TryCast(dt.FindControl("hfItemParentCode"), HiddenField).Value)
                arrProduct.Add(SelectedPlanText(TryCast(dt.FindControl("ddlProduct"), DropDownList)))
                GoTo outs
            End If
        Next
outs:
        Return arrProduct
    End Function
    Public Function GetChamber(soNo As String) As ArrayList
        Dim arrChamber As New ArrayList

        For Each dt As GridViewRow In gvData.Rows

            If soNo = TryCast(dt.FindControl("txtSalesOrderNoAdd"), TextBox).Text Then
                arrChamber.Add(TryCast(dt.FindControl("hfChamberId"), HiddenField).Value)
                arrChamber.Add(TryCast(dt.FindControl("txtSChamberAdd"), TextBox).Text)
                GoTo outs
            End If
        Next
outs:
        Return arrChamber
    End Function
    Public Function GetCT(soNo As String) As String

        Dim ct As String = ""
        For Each dt As GridViewRow In gvData.Rows

            If soNo = TryCast(dt.FindControl("txtSalesOrderNoAdd"), TextBox).Text Then
                ct = TryCast(dt.FindControl("txtCtAdd"), TextBox).Text
                GoTo outs
            End If
        Next
outs:
        Return ct
    End Function

    Public Function GetItemCode(soNo As String) As String
        Dim itemcode As String = ""
        Dim _repoppcplan As ProductionPlanRepository = New ProductionPlanRepository()
        Dim ListSO As List(Of SalesOrderDetailGV) = _repoppcplan.GetSODetail(soNo, "")
        For Each dt As GridViewRow In gvData.Rows

            If soNo = TryCast(dt.FindControl("txtSalesOrderNoAdd"), TextBox).Text Then
                itemcode = TryCast(dt.FindControl("hfItemParentCode"), HiddenField).Value
                If itemcode = "" Then
                    itemcode = ListSO(0).ItemParentCode
                End If
                GoTo outs
            End If
        Next
outs:
        Return itemcode
    End Function

    Public Function GetCAV(soNo As String) As String
        'Dim toolingHeader As MsToolingHeader = ToolingRepository.GetToolingHeaderById(CType(toolingMale.Pk_MsToolingHeader,        Long))
        Dim cav As String = ""
        For Each dt As GridViewRow In gvData.Rows

            If soNo = TryCast(dt.FindControl("txtSalesOrderNoAdd"), TextBox).Text Then
                cav = TryCast(dt.FindControl("txtCavAdd"), TextBox).Text
                'If cav = "" Then
                '    cav = toolingHeader.Cavity
                'End If
                GoTo outs
            End If
        Next
outs:
        Return cav
    End Function
    Public Function GetMachine(soNo As String) As ArrayList
        Dim arrMachine As New ArrayList

        For Each dt As GridViewRow In gvData.Rows

            If soNo = TryCast(dt.FindControl("txtSalesOrderNoAdd"), TextBox).Text Then
                arrMachine.Add(TryCast(dt.FindControl("hfMCId"), HiddenField).Value)
                arrMachine.Add(TryCast(dt.FindControl("txtMcAdd"), TextBox).Text)
                GoTo outs
            End If
        Next
outs:
        Return arrMachine
    End Function
    Public Function GetStartDateTime(soNo As String) As ArrayList
        Dim arrStartDate As New ArrayList

        For Each dt As GridViewRow In gvData.Rows

            If soNo = TryCast(dt.FindControl("txtSalesOrderNoAdd"), TextBox).Text Then
                Dim vstardt As String = TryCast(dt.FindControl("txtFinishDateAdd"), TextBox).Text
                Dim vstartm As String = TryCast(dt.FindControl("txtFinishTimeAdd"), TextBox).Text
                If vstardt = "" Then
                    vstardt = DateTime.Now.ToString("dd-MMM-yyyy")
                    vstartm = DateTime.Now.ToString("HH:mm:ss")
                End If

                arrStartDate.Add(vstardt)
                arrStartDate.Add(vstartm)
                GoTo outs
            End If
        Next
outs:
        Return arrStartDate
    End Function
    Public Function GetDelivery(soNo As String) As String
        Dim deliveryDt As String

        For Each dt As GridViewRow In gvData.Rows

            If soNo = TryCast(dt.FindControl("txtSalesOrderNoAdd"), TextBox).Text Then
                deliveryDt = (TryCast(dt.FindControl("txtDeliveryDateAdd"), TextBox).Text)
                If deliveryDt = "" Then
                    deliveryDt = ProductionPlanRepository.GetDeliveryDate(soNo)
                    deliveryDt = deliveryDt
                End If
                GoTo outs
            End If
        Next
outs:
        Return deliveryDt
    End Function

    Public Function GetCustomerName(soNo As String) As String
        Dim customerName As String = ""

        For Each dt As GridViewRow In gvData.Rows
            If soNo = TryCast(dt.FindControl("txtSalesOrderNoAdd"), TextBox).Text Then
                customerName = TryCast(dt.FindControl("txtCustomerAdd"), TextBox).Text

                If customerName = "" Then
                    customerName = ProductionPlanRepository.GetCustomerBySO(soNo)
                End If

                If customerName <> "" Then
                    GoTo outs
                End If

            End If
        Next
outs:
        Return customerName
    End Function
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
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "callCSSCombobox();", True)
            updatePanelgv.Update()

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
            RowColourGridNormal()
            'Get Production Plan For next process (not for P1)
            Dim prodPlan As New TrProductionPlan
            Dim msToolingHeader As MsToolingHeader

            'Get Data from gvSOCodePPIC
            Dim salesCode As GridViewRow = gvSOCodePPIC.SelectedRow

            Dim prodPlanRepository As New ProductionPlanRepository
            Dim salesOrderList As New List(Of SalesOrderPPICModelGV)
            Dim soProdPlanModel As New SoItemSearchCriteria
            With soProdPlanModel
                .SOCode = salesCode.Cells(0).Text
                .SortOrder = "ASC"
                .SortColumn = "ItemParentCode"
                .SearchValue = ""
            End With
            salesOrderList = prodPlanRepository.RetrieveItemBySO(soProdPlanModel, strErrorMessage)

            Dim rowIndex As Integer = If(Integer.Parse(Session("rowIndex")) = 0, 0, Integer.Parse(Session("rowIndex")))

            Dim txtSalesOrderNoBefore As TextBox = Nothing
            '----Sales Order Field----
            If rowIndex <= 0 Then
                txtSalesOrderNoBefore = DirectCast(gvData.Rows(rowIndex).FindControl("txtSalesOrderNoAdd"), TextBox)
            Else
                txtSalesOrderNoBefore = DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtSalesOrderNoAdd"), TextBox)
            End If

            Dim txtSalesOrderNoAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtSalesOrderNoAdd"), TextBox)
            txtSalesOrderNoAdd.Text = salesCode.Cells(0).Text

            Dim hfPkSOId As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfPkSOId"), HiddenField)
            hfPkSOId.Value = SalesOrderRepository.GetSalesOrderHeaderBySOCode(salesCode.Cells(0).Text).PK_TrSalesOrderHeader

            '----Customer----
            Dim txtCustomerAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtCustomerAdd"), TextBox)
            txtCustomerAdd.Visible = True
            txtCustomerAdd.Text = salesCode.Cells(2).Text

            Dim hfCustomerAddCode As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfCustomerAddCode"), HiddenField)
            hfCustomerAddCode.Value = salesCode.Cells(1).Text
            '----Customer----

            'Material
            Dim ddlMaterial As DropDownList = DirectCast(gvData.Rows(rowIndex).FindControl("ddlMaterial"), DropDownList)
            'Dim lblMaterialCodeAdd As TextBox = gvData.FindControl("lblMaterialCodeAdd")
            'Dim lblMaterialNameAdd As Label = DirectCast(gvData.Rows(rowIndex).FindControl("lblMaterialNameAdd"), Label)
            Dim lblGradeAdd As Label = DirectCast(gvData.Rows(rowIndex).FindControl("lblGradeAdd"), Label)
            'Dim lblCode As Label = DirectCast(gvData.Rows(rowIndex).FindControl("lblCode"), Label)

            Dim txtQtyAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtQtyAdd"), TextBox)
            Dim txtUnitAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtUnitAdd"), TextBox)
            Dim txtCtAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtCtAdd"), TextBox)

            '----Item Parent----
            Dim ddlProduct As DropDownList = DirectCast(gvData.Rows(rowIndex).FindControl("ddlProduct"), DropDownList)
            ddlProduct.DataSource = salesOrderList
            ddlProduct.DataValueField = "ItemParentCode"
            ddlProduct.DataTextField = "ItemParentName"
            ddlProduct.DataBind()
            ddlProduct.Visible = True
            Dim hfItemParentCode As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfItemParentCode"), HiddenField)
            'ddlProduct.SelectedValue = hfItemParentCode.Value
            '----End Item Parent

            '----Stock  
            Dim txtStockSO As Label = DirectCast(gvData.Rows(rowIndex).FindControl("lblItemStockSO"), Label)

            Dim txtStockWP As Label = DirectCast(gvData.Rows(rowIndex).FindControl("lblItemStockWP"), Label)

            Dim txtStockWH As Label = DirectCast(gvData.Rows(rowIndex).FindControl("lblItemStockWH"), Label)


            '----Tooling----
            Dim hfToolingIdMale As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfToolingIdMale"), HiddenField)
            Dim txtMaleAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtMaleAdd"), TextBox)
            Dim btnMaleAdd As Button = DirectCast(gvData.Rows(rowIndex).FindControl("btnMaleAdd"), Button)

            Dim hfToolingIdFemale As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfToolingIdFemale"), HiddenField)
            Dim txtFemaleAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtFemaleAdd"), TextBox)
            Dim btnFemaleAdd As Button = DirectCast(gvData.Rows(rowIndex).FindControl("btnFemaleAdd"), Button)

            'Dim lblToolingHeaderId As Label = salesCode.Cells(11).FindControl("lblToolingHeaderId")

            Dim hfLengthTooling As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfLengthTooling"), HiddenField)
            Dim hfWidthTooling As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfWidthTooling"), HiddenField)
            Dim hfHeigthTooling As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfHeigthTooling"), HiddenField)
            '----End Tooling

            '----Chamber----
            Dim txtSChamberAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtSChamberAdd"), TextBox)
            Dim btnSChamberAdd As Button = DirectCast(gvData.Rows(rowIndex).FindControl("btnSChamberAdd"), Button)
            Dim hfChamberId As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfChamberId"), HiddenField)
            '----End Chamber----

            '----Machine Code----
            Dim txtMcAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtMcAdd"), TextBox)
            Dim btnMCAdd As Button = DirectCast(gvData.Rows(rowIndex).FindControl("btnMCAdd"), Button)
            Dim hfMCId As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfMCId"), HiddenField)
            '----End Machine Code----

            '----StartDate----
            Dim txtStartDateAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtStartDateAdd"), TextBox)
            Dim txtStartTimeAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtStartTimeAdd"), TextBox)
            '----End StartDate----

            '----FinishDate----
            Dim txtFinishDateAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtFinishDateAdd"), TextBox)
            Dim txtFinishTimeAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtFinishTimeAdd"), TextBox)
            '----End FinishDate----

            '----Total Time----
            Dim txtTotalTimeAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtTotalTimeAdd"), TextBox)
            '----End Total Time----

            '----Cavity----
            Dim txtCavAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtCavAdd"), TextBox)
            '----End Cavity----

            '----Delivery Date
            Dim txtDeliveryDateAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtDeliveryDateAdd"), TextBox)
            'txtDeliveryDateAdd.Text = salesCode.Cells(10).Text
            '----End Delivery Date

            '---Remarks
            Dim txtRemarkAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtRemarkAdd"), TextBox)
            txtRemarkAdd.Visible = True
            '---Remarks
            'Dim btnMaterialCodeAdd As Button = DirectCast(gvData.Rows(rowIndex).FindControl("btnMaterialCodeAdd"), Button)

            Dim ddlProcessAdd As DropDownList = DirectCast(gvData.Rows(rowIndex).FindControl("ddlProcessAdd"), DropDownList) 'Session("gvData.ddlProcessAdd")

            Dim process As String = ddlProcessAdd.SelectedValue
            Dim productionRepo As New ProductionPlanRepository
            Dim prodPlanProcess As String = process

            Dim ChamberRepo As New ChamberRepository
            Dim SoDetailRepo As SalesOrderRepository = New SalesOrderRepository
            Dim listSoDetail As List(Of SalesOrderDetailGV) = New List(Of SalesOrderDetailGV)

            listSoDetail = productionRepo.GetSODetail(txtSalesOrderNoAdd.Text, strErrorMessage)
            hfItemParentCode.Value = listSoDetail(0).ItemParentCode
            ddlProduct.SelectedValue = listSoDetail(0).ItemParentCode

            Select Case process
                Case "P1"

                    Dim codeItem As String = hfItemParentCode.Value.ToString

                    Dim toolingMale As MsToolingHeader = ToolingRepository.GetToolingHeaderByIdMale(codeItem)

                    hfToolingIdMale.Value = toolingMale.Pk_MsToolingHeader
                    txtMaleAdd.Text = toolingMale.ToolingName

                    Dim toolingHeader As MsToolingHeader = ToolingRepository.GetToolingHeaderById(CType(toolingMale.Pk_MsToolingHeader,
                                                                                                Long))

                    Dim toolingFemale As MsToolingHeader = ToolingRepository.GetToolingHeaderByIdFemale(codeItem)

                    hfToolingIdFemale.Value = toolingFemale.Pk_MsToolingHeader
                    txtFemaleAdd.Text = toolingFemale.ToolingName

                    hfLengthTooling.Value = toolingHeader.DimensionLength
                    hfWidthTooling.Value = toolingHeader.DimensionWidth
                    hfHeigthTooling.Value = toolingHeader.DimensionHeight

                    txtMaleAdd.Visible = True
                    txtFemaleAdd.Visible = True
                    btnMaleAdd.Visible = True
                    btnFemaleAdd.Visible = True
                    txtMaleAdd.ReadOnly = True
                    txtFemaleAdd.ReadOnly = True

                    '----Cavity----
                    txtCavAdd.Visible = False
                    txtCavAdd.Text = toolingHeader.Cavity
                    txtCavAdd.ReadOnly = False
                    txtCavAdd.Visible = True

                    '----Chamber----
                    txtSChamberAdd.Visible = True
                    txtSChamberAdd.ReadOnly = True
                    btnSChamberAdd.Visible = True
                    'txtSChamberAdd.Text = GetChamber(salesCode.Cells(0).Text)

                    '----Machine Code
                    txtMcAdd.Visible = True
                    btnMCAdd.Visible = True
                    txtMcAdd.ReadOnly = True

                    '----Delivery Date
                    'txtDeliveryDateAdd.Visible = True
                    txtDeliveryDateAdd.Text = listSoDetail(0).DeliveryDate
                    txtDeliveryDateAdd.ReadOnly = False
                    '----Hide Control----
                    ddlMaterial.Visible = False
                    'txtQtyAdd.Visible = False
                    txtUnitAdd.Visible = False
                    txtCtAdd.Visible = False
                Case "P2"
                    'Get Prev Production Plan by SOCode
                    prodPlan =
                        New ProductionPlanRepository().GetProductionPlanBySoCodeAndProdPlanProcess(
                            salesCode.Cells(0).Text, "P1")


                    'Dim flagSO As Integer
                    Dim codeItem As String = hfItemParentCode.Value.ToString
                    Dim toolingMale As MsToolingHeader = ToolingRepository.GetToolingHeaderByIdMale(codeItem)

                    txtCustomerAdd.ReadOnly = True
                    txtSalesOrderNoAdd.ReadOnly = True
                    'txtItemParentNameAdd.ReadOnly = True
                    ddlMaterial.Visible = True

                    txtStockSO.Visible = True
                    txtStockWP.Visible = True
                    txtStockWH.Visible = True

                    'hfItemParentCode.Value = codeItem 'salesCode.Cells(3).Text
                    'txtItemParentNameAdd.Text = salesCode.Cells(4).Text
                    txtStockSO.Text = prodPlanRepository.GetQtySO(hfItemParentCode.Value, txtSalesOrderNoAdd.Text)
                    txtStockWP.Text = prodPlanRepository.GetQtyWP(hfItemParentCode.Value)
                    txtStockWH.Text = prodPlanRepository.GetQtyWH(hfItemParentCode.Value)

                    Dim soCode As String = salesCode.Cells(0).Text
                    Dim msMaterial As Ms_Material =
                            MaterialRepository.GetMaterialBySalesOrderCode(soCode)
                    ddlMaterial.Visible = True
                    ddlMaterial.SelectedValue = msMaterial.MaterialCode
                    'lblMaterialNameAdd.Text = msMaterial.MaterialName
                    'btnMaterialCodeAdd.Visible = True
                    lblGradeAdd.Text = msMaterial.Grade
                    'lblCode.Text = msMaterial.MaterialCode
                    'lblCode.Visible = True
                    lblGradeAdd.Visible = True

                    txtMaleAdd.Text = New ToolingRepository().GetToolingHeaderByIdMale(hfItemParentCode.Value.ToString()).ToolingName

                    hfToolingIdMale.Value = New ToolingRepository().GetToolingHeaderByIdMale(hfItemParentCode.Value.ToString()).Pk_MsToolingHeader

                    txtFemaleAdd.Text = New ToolingRepository().GetToolingHeaderByIdFemale(hfItemParentCode.Value.ToString()).ToolingName

                    hfToolingIdFemale.Value = New ToolingRepository().GetToolingHeaderByIdFemale(hfItemParentCode.Value.ToString()).Pk_MsToolingHeader

                    Dim toolingHeader As MsToolingHeader = ToolingRepository.GetToolingHeaderById(CType(hfToolingIdMale.Value,
                                                                                                Long))

                    hfLengthTooling.Value = toolingHeader.DimensionLength
                    hfWidthTooling.Value = toolingHeader.DimensionWidth
                    hfHeigthTooling.Value = toolingHeader.DimensionHeight

                    Dim vCavAdd As String = ""
                    Dim vhfChamberId As String = ""
                    Dim vhfMCId As Integer = 0
                    Dim vDeliveryDateAdd As String = ""


                    vhfChamberId = "" 'ChamberRepo.GetChamberByCode
                    vCavAdd = ""
                    vhfMCId = 0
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
                    txtStartDateAdd.ReadOnly = False
                    txtStartTimeAdd.ReadOnly = False
                    txtFinishDateAdd.ReadOnly = False
                    txtFinishTimeAdd.ReadOnly = False
                    txtTotalTimeAdd.ReadOnly = True
                    '----End Date handler----

                    '----Cavity----
                    txtCavAdd.Visible = True
                    txtCavAdd.Text = toolingHeader.Cavity 'prodPlan.Cavity
                    'txtCavAdd.ReadOnly = True


                    '----Chamber----
                    txtSChamberAdd.Visible = True
                    btnSChamberAdd.Visible = True

                    txtSChamberAdd.Text = If(txtSalesOrderNoBefore.Text = txtSalesOrderNoAdd.Text, DirectCast(gvData.Rows(If(rowIndex = 0, rowIndex, rowIndex - 1)).FindControl("txtSChamberAdd"), TextBox).Text, "")
                    hfChamberId.Value = If(txtSalesOrderNoBefore.Text = txtSalesOrderNoAdd.Text, DirectCast(gvData.Rows(If(rowIndex = 0, rowIndex, rowIndex - 1)).FindControl("hfChamberId"), HiddenField).Value, "")
                    txtSChamberAdd.ReadOnly = True

                    '----Machine Code
                    txtMcAdd.Visible = True
                    btnMCAdd.Visible = True
                    txtMcAdd.ReadOnly = True

                    txtMcAdd.Text = If(txtSalesOrderNoBefore.Text = txtSalesOrderNoAdd.Text, DirectCast(gvData.Rows(If(rowIndex = 0, rowIndex, rowIndex - 1)).FindControl("txtMcAdd"), TextBox).Text, "")
                    hfMCId.Value = If(txtSalesOrderNoBefore.Text = txtSalesOrderNoAdd.Text, DirectCast(gvData.Rows(If(rowIndex = 0, rowIndex, rowIndex - 1)).FindControl("hfMCId"), HiddenField).Value, "") 'vhfMCId 'prodPlan.Fk_MsMachine

                    '----Start Date
                    txtStartDateAdd.Text = DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtFinishDateAdd"), TextBox).Text 'prodPlan.Cavity'prodPlan.ProdPlanFinishDateTime.ToString("dd MMM yyyy")
                    txtStartTimeAdd.Text = DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtFinishTimeAdd"), TextBox).Text 'prodPlan.ProdPlanFinishDateTime.ToString("HH:mm:ss")

                    '----Delivery Date
                    Dim lDeliveryDate = From x In listSoDetail.AsEnumerable Where (x.ItemParentCode = codeItem)
                                        Select x.DeliveryDate
                    txtDeliveryDateAdd.Visible = True
                    txtDeliveryDateAdd.Text = lDeliveryDate(0).ToString
                    txtDeliveryDateAdd.ReadOnly = False
                    '----Hide Control----
                    ddlMaterial.Visible = True
                    txtQtyAdd.Visible = True

                    'Unit
                    txtUnitAdd.Visible = True
                    Dim uomQty As String = listSoDetail(0).UomQuantity
                    txtUnitAdd.Text = uomQty
                    txtUnitAdd.ReadOnly = True

                    'Cycle Time
                    txtCtAdd.Text = listSoDetail(0).CycleTime
                    txtCtAdd.Visible = True
                    'txtCtAdd.ReadOnly = True

                    txtRemarkAdd.ReadOnly = False
                Case "P3"
                    'Get Prev Production Plan by SOCode
                    prodPlan =
                        New ProductionPlanRepository().GetProductionPlanBySoCodeAndProdPlanProcess(
                            salesCode.Cells(0).Text, "P2")


                    If IsNothing(prodPlan) Then
                        prodPlan =
                        New ProductionPlanRepository().GetProductionPlanBySoCodeAndProdPlanProcess(
                            salesCode.Cells(0).Text, "P1")

                    End If

                    Dim vCavAdd As String = ""
                    Dim vhfChamberId As String = ""
                    Dim vhfMCId As Integer = 0
                    Dim vDeliveryDateAdd As String = ""


                    'txtMaleAdd.Text = New ToolingRepository().GetToolingHeaderByIdMale(hfItemParentCode.Value.ToString()).ToolingName

                    'hfToolingIdMale.Value = New ToolingRepository().GetToolingHeaderByIdMale(hfItemParentCode.Value.ToString()).Pk_MsToolingHeader

                    'txtFemaleAdd.Text = New ToolingRepository().GetToolingHeaderByIdFemale(hfItemParentCode.Value.ToString()).ToolingName

                    'hfToolingIdFemale.Value = New ToolingRepository().GetToolingHeaderByIdFemale(hfItemParentCode.Value.ToString()).Pk_MsToolingHeader



                    '--Tooling
                    txtMaleAdd.Text = New ToolingRepository().GetToolingHeaderByIdMale(hfItemParentCode.Value.ToString()).ToolingName
                    hfToolingIdMale.Value = New ToolingRepository().GetToolingHeaderByIdMale(hfItemParentCode.Value.ToString()).Pk_MsToolingHeader
                    txtMaleAdd.ReadOnly = True

                    txtFemaleAdd.Text = New ToolingRepository().GetToolingHeaderByIdFemale(hfItemParentCode.Value.ToString()).ToolingName
                    hfToolingIdFemale.Value = New ToolingRepository().GetToolingHeaderByIdFemale(hfItemParentCode.Value.ToString()).Pk_MsToolingHeader
                    txtFemaleAdd.ReadOnly = True

                    Dim toolingHeader As MsToolingHeader = ToolingRepository.GetToolingHeaderById(CType(hfToolingIdMale.Value,
                                                                                                Long))

                    hfLengthTooling.Value = toolingHeader.DimensionLength
                    hfWidthTooling.Value = toolingHeader.DimensionWidth
                    hfHeigthTooling.Value = toolingHeader.DimensionHeight

                    'For i = 0 To gvData.Rows.Count - 1

                    '    If DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox).Text = salesCode.Cells(0).Text Then
                    '        If vCavAdd = "" Then
                    '            vCavAdd = DirectCast(gvData.Rows(i).FindControl("txtCavAdd"), TextBox).Text
                    '        End If
                    '        If vhfChamberId = "" Then
                    '            vhfChamberId = If(Session("Pk_Chamber") = Nothing, prodPlan.Fk_MsSteamChamber, Session("Pk_Chamber")) 'DirectCast(gvData.Rows(i).FindControl("hfChamberId"), HiddenField).Value
                    '        End If
                    '        If vhfMCId = 0 Then
                    '            vhfMCId = Integer.Parse(If(Session("Pk_MsMachineChamber") = Nothing, prodPlan.Fk_MsMachine, Session("Pk_MsMachineChamber"))) 'DirectCast(gvData.Rows(i).FindControl("hfChamberId"), HiddenField).Value
                    '        End If
                    '        If vDeliveryDateAdd = "" Then
                    '            vDeliveryDateAdd = DirectCast(gvData.Rows(i).FindControl("txtDeliveryDateAdd"), TextBox).Text
                    '        End If

                    '    End If

                    'Next

                    txtCustomerAdd.ReadOnly = True
                    txtSalesOrderNoAdd.ReadOnly = True
                    'txtItemParentNameAdd.ReadOnly = True
                    ddlMaterial.Visible = True

                    'hfItemParentCode.Value = salesCode.Cells(3).Text
                    'txtItemParentNameAdd.Text = salesCode.Cells(4).Text


                    '----Cavity----
                    txtCavAdd.Visible = True
                    txtCavAdd.Text = toolingHeader.Cavity 'vCavAdd ' prodPlan.Cavity
                    txtCavAdd.ReadOnly = True

                    '----Chamber----
                    txtSChamberAdd.Visible = True
                    btnSChamberAdd.Visible = True

                    txtSChamberAdd.Text = If(txtSalesOrderNoBefore.Text = txtSalesOrderNoAdd.Text, DirectCast(gvData.Rows(If(rowIndex = 0, rowIndex, rowIndex - 1)).FindControl("txtSChamberAdd"), TextBox).Text, "")
                    hfChamberId.Value = If(txtSalesOrderNoBefore.Text = txtSalesOrderNoAdd.Text, DirectCast(gvData.Rows(If(rowIndex = 0, rowIndex, rowIndex - 1)).FindControl("hfChamberId"), HiddenField).Value, "")
                    txtSChamberAdd.ReadOnly = True

                    '----Machine Code
                    txtMcAdd.Visible = True
                    btnMCAdd.Visible = True
                    txtMcAdd.ReadOnly = True

                    txtMcAdd.Text = If(txtSalesOrderNoBefore.Text = txtSalesOrderNoAdd.Text, DirectCast(gvData.Rows(If(rowIndex = 0, rowIndex, rowIndex - 1)).FindControl("txtMcAdd"), TextBox).Text, "")
                    hfMCId.Value = If(txtSalesOrderNoBefore.Text = txtSalesOrderNoAdd.Text, DirectCast(gvData.Rows(If(rowIndex = 0, rowIndex, rowIndex - 1)).FindControl("hfMCId"), HiddenField).Value, "") 'vhfMCId 'prodPlan.Fk_MsMachine




                    txtMaleAdd.Visible = True
                    txtFemaleAdd.Visible = True
                    btnMaleAdd.Visible = True
                    btnFemaleAdd.Visible = True

                    '----Date handler----
                    txtStartDateAdd.Visible = True
                    txtStartTimeAdd.Visible = True
                    txtFinishDateAdd.Visible = True
                    txtFinishTimeAdd.Visible = True
                    txtTotalTimeAdd.Visible = True
                    '----End Date handler----

                    txtSChamberAdd.ReadOnly = True

                    '----Machine Code
                    txtMcAdd.Visible = True
                    btnMCAdd.Visible = True
                    txtMcAdd.ReadOnly = True

                    'txtMcAdd.Text = New MsMachineRepository().GetMachineById(Integer.Parse(vhfMCId)).MachineCode
                    'hfMCId.Value = Integer.Parse(vhfMCId)
                    '----Start Date
                    If rowIndex = 0 Then
                        txtStartDateAdd.Text = DirectCast(gvData.Rows(rowIndex).FindControl("txtFinishDateAdd"), TextBox).Text 'prodPlan.Cavity'prodPlan.ProdPlanFinishDateTime.ToString("dd MMM yyyy")
                        txtStartTimeAdd.Text = DirectCast(gvData.Rows(rowIndex).FindControl("txtFinishTimeAdd"), TextBox).Text 'prodPlan.ProdPlanFinishDateTime.ToString("HH:mm:ss")
                    Else
                        txtStartDateAdd.Text = DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtFinishDateAdd"), TextBox).Text 'prodPlan.Cavity'prodPlan.ProdPlanFinishDateTime.ToString("dd MMM yyyy")
                        txtStartTimeAdd.Text = DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtFinishTimeAdd"), TextBox).Text 'prodPlan.ProdPlanFinishDateTime.ToString("HH:mm:ss")
                    End If
                    'txtStartDateAdd.Text = DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtFinishDateAdd"), TextBox).Text 'prodPlan.Cavity'prodPlan.ProdPlanFinishDateTime.ToString("dd MMM yyyy")
                    'txtStartTimeAdd.Text = DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtFinishTimeAdd"), TextBox).Text 'prodPlan.ProdPlanFinishDateTime.ToString("HH:mm:ss")

                    'txtFinishDateAdd.Text = DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtFinishDateAdd"), TextBox).Text 'prodPlan.Cavity'prodPlan.ProdPlanFinishDateTime.ToString("dd MMM yyyy")


                    '----Delivery Date
                    Dim lDeliveryDate = From x In listSoDetail.AsEnumerable Where (x.ItemParentCode = hfItemParentCode.Value.ToString)
                                        Select x.DeliveryDate
                    txtDeliveryDateAdd.Visible = True
                    txtDeliveryDateAdd.ReadOnly = False
                    txtDeliveryDateAdd.Text = lDeliveryDate(0).ToString
                    txtCtAdd.Text = 0 'IIf(salesCode.Cells(10).Text = "", 0, salesCode.Cells(10).Text)
                    If txtStartDateAdd.Text <> "" Then
                        Dim ReturnCalcutale As String = productionRepo.CalculateTimePPIC(prodPlanProcess, 0, 0, 0, txtStartDateAdd.Text, txtStartTimeAdd.Text, "", "", "", False, "", "")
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
                    End If


                    '----Hide Control----
                    ddlMaterial.Visible = False
                    'txtQtyAdd.Visible = False
                    txtUnitAdd.Visible = False
                    txtCtAdd.Visible = False

                Case "P4"
                    prodPlan =
                        New ProductionPlanRepository().GetProductionPlanBySoCodeAndProdPlanProcess(
                            salesCode.Cells(0).Text, "P3")

                    If IsNothing(prodPlan) Then
                        prodPlan =
                        New ProductionPlanRepository().GetProductionPlanBySoCodeAndProdPlanProcess(
                            salesCode.Cells(0).Text, "P2")
                    End If

                    If IsNothing(prodPlan) Then
                        prodPlan =
                        New ProductionPlanRepository().GetProductionPlanBySoCodeAndProdPlanProcess(
                            salesCode.Cells(0).Text, "P1")
                    End If

                    '----Machine Code
                    txtMcAdd.Visible = False
                    btnMCAdd.Visible = False
                    txtMcAdd.ReadOnly = True

                    ''----Delivery Date
                    'txtDeliveryDateAdd.Visible = True
                Case "P5"
                    'Get Prev Production Plan by SOCode
                    prodPlan =
                        New ProductionPlanRepository().GetProductionPlanBySoCodeAndProdPlanProcess(
                            salesCode.Cells(0).Text, "P3")

                    If IsNothing(prodPlan) Then
                        prodPlan =
                        New ProductionPlanRepository().GetProductionPlanBySoCodeAndProdPlanProcess(
                            salesCode.Cells(0).Text, "P2")
                    End If

                    If IsNothing(prodPlan) Then
                        prodPlan =
                        New ProductionPlanRepository().GetProductionPlanBySoCodeAndProdPlanProcess(
                            salesCode.Cells(0).Text, "P1")
                    End If

                    Dim vCavAdd As String = ""
                    Dim vhfChamberId As String = ""
                    Dim vhfMCId As Integer = 0
                    Dim vDeliveryDateAdd As String = ""

                    For i = 0 To gvData.Rows.Count - 1

                        If DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox).Text = salesCode.Cells(0).Text Then
                            If vCavAdd = "" Then
                                vCavAdd = DirectCast(gvData.Rows(i).FindControl("txtCavAdd"), TextBox).Text
                            End If
                            If vhfChamberId = "" Then
                                vhfChamberId = If(Session("Pk_Chamber") = Nothing, prodPlan.Fk_MsSteamChamber, Session("Pk_Chamber")) 'DirectCast(gvData.Rows(i).FindControl("hfChamberId"), HiddenField).Value
                            End If
                            If vhfMCId = 0 Then
                                vhfMCId = Integer.Parse(If(Session("Pk_MsMachineChamber") = Nothing, prodPlan.Fk_MsMachine, Session("Pk_MsMachineChamber"))) 'DirectCast(gvData.Rows(i).FindControl("hfChamberId"), HiddenField).Value
                            End If
                            If vDeliveryDateAdd = "" Then
                                vDeliveryDateAdd = DirectCast(gvData.Rows(i).FindControl("txtDeliveryDateAdd"), TextBox).Text
                            End If

                        End If

                    Next

                    'hfItemParentCode.Value = salesCode.Cells(3).Text
                    'txtItemParentNameAdd.Text = salesCode.Cells(4).Text

                    '----Chamber----
                    txtSChamberAdd.Visible = True
                    btnSChamberAdd.Visible = True


                    txtSChamberAdd.Text = New ChamberRepository().GetChamberById(Integer.Parse(vhfChamberId)).ChamberCode
                    hfChamberId.Value = vhfChamberId 'prodPlan.Fk_MsSteamChamber

                    '--Tooling
                    txtMaleAdd.Text = New ToolingRepository().GetToolingHeaderByIdMale(hfItemParentCode.Value.ToString()).ToolingName
                    hfToolingIdMale.Value = New ToolingRepository().GetToolingHeaderByIdMale(hfItemParentCode.Value.ToString()).Pk_MsToolingHeader
                    txtMaleAdd.ReadOnly = True

                    txtFemaleAdd.Text = New ToolingRepository().GetToolingHeaderByIdFemale(hfItemParentCode.Value.ToString()).ToolingName
                    hfToolingIdFemale.Value = New ToolingRepository().GetToolingHeaderByIdFemale(hfItemParentCode.Value.ToString()).Pk_MsToolingHeader
                    txtFemaleAdd.ReadOnly = True


                    txtMaleAdd.Visible = True
                    txtFemaleAdd.Visible = True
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
                    txtCavAdd.Text = vCavAdd ' prodPlan.Cavity
                    txtCavAdd.ReadOnly = True

                    '----Chamber----
                    txtSChamberAdd.Visible = True
                    btnSChamberAdd.Visible = True
                    txtSChamberAdd.ReadOnly = True

                    '----Machine Code
                    txtMcAdd.Visible = True
                    btnMCAdd.Visible = True
                    txtMcAdd.ReadOnly = True

                    txtMcAdd.Text = New MsMachineRepository().GetMachineById(Integer.Parse(vhfMCId)).MachineCode
                    hfMCId.Value = Integer.Parse(vhfMCId)

                    If rowIndex > 0 Then
                        txtStartDateAdd.Text = DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtFinishDateAdd"), TextBox).Text 'prodPlan.Cavity'prodPlan.ProdPlanFinishDateTime.ToString("dd MMM yyyy")
                        txtStartTimeAdd.Text = DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtFinishTimeAdd"), TextBox).Text 'prodPlan.ProdPlanFinishDateTime.ToString("HH:mm:ss")

                        txtFinishDateAdd.Text = DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtFinishDateAdd"), TextBox).Text 'prodPlan.Cavity'prodPlan.ProdPlanFinishDateTime.ToString("dd MMM yyyy")

                    End If

                    '----Delivery Date
                    Dim lDeliveryDate = From x In listSoDetail.AsEnumerable Where (x.ItemParentCode = hfItemParentCode.Value.ToString)
                                        Select x.DeliveryDate
                    txtDeliveryDateAdd.Visible = True
                    txtDeliveryDateAdd.ReadOnly = False
                    txtDeliveryDateAdd.Text = lDeliveryDate(0).ToString
                    '--------------------

                    txtCtAdd.Text = 0 'IIf(salesCode.Cells(10).Text = "", 0, salesCode.Cells(10).Text)


                    '----Hide Control----
                    ddlMaterial.Visible = False
                    'txtQtyAdd.Visible = False
                    txtUnitAdd.Visible = False
                    txtCtAdd.Visible = False
            End Select
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "callCSSCombobox();", True)
            mpeSOCode.Hide()
            updatePanelgv.Update()
        Catch ex As Exception
            ApplicationLogger.Error("gvSOCodePPIC_SelectedIndexChanged", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

#End Region
#Region "Search Item SO Data Popup"
    Private Sub BindSOItemData(SOCode As String, sortColumn As String, sortOrder As String, searchValue As String)
        Try
            Dim soProdPlanModel As New SoItemSearchCriteria
            With soProdPlanModel
                .SOCode = SOCode
                .SortOrder = sortOrder
                .SortColumn = sortColumn
                .SearchValue = searchValue
            End With

            Dim prodPlanRepository As New ProductionPlanRepository

            Dim salesOrderList As New List(Of SalesOrderPPICModelGV)
            salesOrderList = prodPlanRepository.RetrieveItemBySO(soProdPlanModel, strErrorMessage)
            If salesOrderList.Count > 0 Then

                gvItem.DataSource = salesOrderList
                gvItem.PageSize = 10
                gvItem.DataBind()

                Session("PopSalesOrderItem.dtData") = salesOrderList
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            ApplicationLogger.Error("BindSOCodePPICData", ex)
            Throw
        End Try
    End Sub
    Private Sub btnSearchItem_Click(sender As Object, e As EventArgs) Handles btnSearchItem.Click
        Try
            Dim i As Integer = Session("rowIndex")
            Dim txtSalesOrderNoAdd As String = DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox).Text
            Session("PopSalesOrderItem.SearchValue") = ddlSearchBy.SelectedValue & "|" & txtSearchBy.Text.Trim()

            'BindSOItemData(txtSalesOrderNoAdd, Session("PopSalesOrderItem.SortColumn"), Session("PopSalesOrderItem.SortDirection"),
            '                   Session("PopSalesOrderItem.SearchValue"))
            BindSOItemData(txtSalesOrderNoAdd, "ItemParentCode", "ASC",
                               Session("PopSalesOrderItem.SearchValue"))

            mpeSOItem.Show()
        Catch ex As Exception
            ApplicationLogger.Error("btnSearchItem_Click", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Private Sub gvItem_PageIndexChanging(ByVal sender As Object,
                                               ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) _
        Handles gvItem.PageIndexChanging

        gvItem.PageIndex = e.NewPageIndex
        gvItem.DataSource = Session("PopSalesOrderItem.dtData")
        gvItem.DataBind()

        mpeSOItem.Show()
    End Sub
    Protected Sub gvItem_Sorting(ByVal sender As Object,
                                       ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) _
        Handles gvItem.Sorting
        Try
            Dim i As Integer = Session("rowIndex")
            Dim txtSalesOrderNoAdd As String = DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox).Text

            If String.Compare(Session("PopSalesOrderItem.SortColumn"), e.SortExpression) = 0 Then
                If Session("PopSalesOrderItem.SortDirection") = "ASC" Then _
                    Session("PopSalesOrderItem.SortDirection") = "DESC" Else _
                    Session("PopSalesOrderItem.SortDirection") = "ASC"
            End If
            Session("PopSalesOrderItem.SortColumn") = e.SortExpression

            BindSOItemData(txtSalesOrderNoAdd, Session("PopSalesOrderItem.SortColumn"), Session("PopSalesOrderItem.SortDirection"),
                               Session("PopSalesOrderItem.SearchValue"))

            mpeSOItem.Show()
        Catch ex As Exception
            ApplicationLogger.Error("gvSOCodePPIC_Sorting", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Private Sub gvItem_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) _
        Handles gvItem.SelectedIndexChanged
        Try


            Dim productionRepo As New ProductionPlanRepository
            Dim ItemCode As GridViewRow = gvItem.SelectedRow
            Dim rowIndex As Integer = Integer.Parse(Session("rowIndex"))
            Dim ddlProcessAdd As DropDownList = DirectCast(gvData.Rows(rowIndex).FindControl("ddlProcessAdd"), DropDownList) 'Session("gvData.ddlProcessAdd")
            Dim process As String = ddlProcessAdd.SelectedValue
            Dim txtSalesOrderNoAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtSalesOrderNoAdd"), TextBox)
            '----Tooling----
            Dim hfToolingIdMale As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfToolingIdMale"), HiddenField)
            Dim txtMaleAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtMaleAdd"), TextBox)
            Dim btnMaleAdd As Button = DirectCast(gvData.Rows(rowIndex).FindControl("btnMaleAdd"), Button)
            Dim hfToolingIdFemale As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfToolingIdFemale"), HiddenField)
            Dim txtFemaleAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtFemaleAdd"), TextBox)
            Dim btnFemaleAdd As Button = DirectCast(gvData.Rows(rowIndex).FindControl("btnFemaleAdd"), Button)

            'Dim lblToolingHeaderId As Label = salesCode.Cells(11).FindControl("lblToolingHeaderId")

            Dim hfLengthTooling As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfLengthTooling"), HiddenField)
            Dim hfWidthTooling As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfWidthTooling"), HiddenField)
            Dim hfHeigthTooling As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfHeigthTooling"), HiddenField)
            '----End Tooling

            ''----Chamber----
            'Dim txtSChamberAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtSChamberAdd"), TextBox)
            'Dim btnSChamberAdd As Button = DirectCast(gvData.Rows(rowIndex).FindControl("btnSChamberAdd"), Button)
            'Dim hfChamberId As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfChamberId"), HiddenField)
            ''----End Chamber----

            ''----Machine Code----
            'Dim txtMcAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtMcAdd"), TextBox)
            'Dim btnMCAdd As Button = DirectCast(gvData.Rows(rowIndex).FindControl("btnMCAdd"), Button)
            'Dim hfMCId As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfMCId"), HiddenField)
            ''----End Machine Code----

            '----Cavity----
            Dim txtCavAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtCavAdd"), TextBox)
            '----End Cavity----

            Dim txtCtAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtCtAdd"), TextBox)


            ''----Delivery Date
            Dim txtDeliveryDateAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtDeliveryDateAdd"), TextBox)
            'txtDeliveryDateAdd.Text = salesCode.Cells(10).Text
            ''----End Delivery Date

            Dim ddlProduct As DropDownList = DirectCast(gvData.Rows(rowIndex).FindControl("ddlProduct"), DropDownList)
            ddlProduct.Text = ItemCode.Cells(1).Text

            Dim hfItemParentCode As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfItemParentCode"), HiddenField)
            hfItemParentCode.Value = ItemCode.Cells(0).Text
            Session("Pk_Item") = ItemCode.Cells(0).Text

            Dim listSoDetail As List(Of SalesOrderDetailGV) = New List(Of SalesOrderDetailGV)
            listSoDetail = productionRepo.GetSODetail(txtSalesOrderNoAdd.Text, strErrorMessage)
            'hfItemParentCode.Value = salesCode.Cells(3).Text
            'txtItemParentNameAdd.Text = salesCode.Cells(4).Text

            Dim codeItem As String = hfItemParentCode.Value.ToString

            Dim toolingMale As MsToolingHeader = ToolingRepository.GetToolingHeaderByIdMale(codeItem)

            hfToolingIdMale.Value = toolingMale.Pk_MsToolingHeader
            txtMaleAdd.Text = toolingMale.ToolingName

            Dim toolingHeader As MsToolingHeader = ToolingRepository.GetToolingHeaderById(CType(toolingMale.Pk_MsToolingHeader,
                                                                                                Long))

            Dim toolingFemale As MsToolingHeader = ToolingRepository.GetToolingHeaderByIdFemale(codeItem)

            hfToolingIdFemale.Value = toolingFemale.Pk_MsToolingHeader
            txtFemaleAdd.Text = toolingFemale.ToolingName

            hfLengthTooling.Value = toolingHeader.DimensionLength
            hfWidthTooling.Value = toolingHeader.DimensionWidth
            hfHeigthTooling.Value = toolingHeader.DimensionHeight

            txtMaleAdd.Visible = True
            txtFemaleAdd.Visible = True
            btnMaleAdd.Visible = True
            btnFemaleAdd.Visible = True
            txtMaleAdd.ReadOnly = True
            txtFemaleAdd.ReadOnly = True

            '----Cavity----
            txtCavAdd.Visible = True
            txtCavAdd.Text = toolingHeader.Cavity
            txtCavAdd.ReadOnly = True

            If process <> "P1" Then
                '----CycleTime----
                Dim Ct = From x In listSoDetail.AsEnumerable Where (x.ItemParentCode = codeItem)
                         Select x.CycleTime
                txtCtAdd.Text = Ct(0).ToString
                'txtCtAdd.Visible = True
                '-----------------
            End If

            ''----Chamber----
            'txtSChamberAdd.Visible = True
            'txtSChamberAdd.ReadOnly = True
            'btnSChamberAdd.Visible = True
            ''txtSChamberAdd.Text = GetChamber(salesCode.Cells(0).Text)

            ''----Machine Code
            'txtMcAdd.Visible = True
            'btnMCAdd.Visible = True
            'txtMcAdd.ReadOnly = True

            '----Delivery Date
            Dim lDeliveryDate = From x In listSoDetail.AsEnumerable Where (x.ItemParentCode = codeItem)
                                Select x.DeliveryDate
            txtDeliveryDateAdd.Visible = True
            txtDeliveryDateAdd.Text = lDeliveryDate(0).ToString
            txtDeliveryDateAdd.ReadOnly = False
            ''----Hide Control----
            'txtMaterialCodeAdd.Visible = False
            'txtQtyAdd.Visible = False
            'txtUnitAdd.Visible = False
            'txtCtAdd.Visible = False

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "callCSSCombobox();", True)
            mpeSOItem.Hide()
            updatePanelgv.Update()
        Catch ex As Exception
            ApplicationLogger.Error("gvItem_SelectedIndexChanged", ex)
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
        Dim rowIndex As Integer = Integer.Parse(Session("rowIndex"))

        If Not (chamberMode = "") Then
            Dim txtSChamberEdit As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtSChamberEdit"), TextBox)
            txtSChamberEdit.Text = chamberCode.Cells(0).Text

            Dim hfChamberIdEdit As HiddenField = gvData.Rows(editIndex).FindControl("hfChamberIdEdit")
            hfChamberIdEdit.Value = grvChamber.DataKeys(0).Value

            currChamberId = hfChamberIdEdit.Value
        Else
            Dim txtSChamberAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtSChamberAdd"), TextBox)
            txtSChamberAdd.Text = chamberCode.Cells(1).Text

            Dim hfChamberId As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfChamberId"), HiddenField)
            hfChamberId.Value = chamberCode.Cells(0).Text
            Session("Pk_Chamber") = chamberCode.Cells(0).Text
            currChamberId = hfChamberId.Value
        End If

        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "callCSSCombobox();", True)
        mpeChamber.Hide()
        updatePanelgv.Update()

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
        Dim machineList As List(Of MsMachineChamber) = machineRepo.GetMachineChamberList(machineSearchModel, errMsg)
        If Not (machineList Is Nothing) Then
            If Not (chamberMode = "") Then
                'Dim txtMcEdit As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtMcEdit"), TextBox)
                'txtMcEdit.Text = machineList(0).MachineCode

                Dim hfMCIdEdit As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfMCIdEdit"), HiddenField)
                hfMCIdEdit.Value = machineList(0).Pk_MsMachineChamber
            Else
                'Dim txtMcAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtMcAdd"), TextBox)
                'txtMcAdd.Text = machineList(0).MachineCode

                Dim hfMCId As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfMCId"), HiddenField)
                hfMCId.Value = machineList(0).Pk_MsMachineChamber
                Session("Pk_MsMachineChamber") = hfMCId.Value
                Session("Pk_MsChamber") = machineSearchModel.FkChamberId
            End If
        End If

        'Dim grvData As GridViewRow = gvData.FooterRow
        'AddNewProductionPlan(grvData)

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

            updChamber.Update()
            mpeChamber.Show()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

#End Region

#Region "Started Date"

    Protected Sub txtStartDateEdit_OnTextChanged(sender As Object, e As EventArgs)
        Try
            'btnSave.Enabled = False
            Dim grvDataEdit As GridViewRow = TryCast((CType(sender, TextBox).Parent).NamingContainer, GridViewRow)
            Dim qty As TextBox = CType(grvDataEdit.FindControl("txtQtyAdd"), TextBox)
            Dim cav As TextBox = CType(grvDataEdit.FindControl("txtCavAdd"), TextBox)
            Dim ct As TextBox = CType(grvDataEdit.FindControl("txtCtAdd"), TextBox)
            Dim prodPlanProcess As DropDownList = CType(grvDataEdit.FindControl("ddlProcessAdd"), DropDownList)

            Dim txtStartDateAdd As TextBox = grvDataEdit.FindControl("txtStartDateAdd")
            Dim txtStartTimeAdd As TextBox = grvDataEdit.FindControl("txtStartTimeAdd")

            Dim txtFinishDateAdd As TextBox = grvDataEdit.FindControl("txtFinishDateAdd")
            Dim txtFinishTimeAdd As TextBox = grvDataEdit.FindControl("txtFinishTimeAdd")
            Dim NewTotalTime As String = DirectCast(grvDataEdit.FindControl("txtTotalTimeAdd"), TextBox).Text

            Dim ReturnCalcutale As String
            Dim productionRepo As New ProductionPlanRepository
            If prodPlanProcess.Text = "P1" Then

                ReturnCalcutale = productionRepo.CalculateTimePPIC(prodPlanProcess.Text, 0, 0, 0, txtStartDateAdd.Text, txtStartTimeAdd.Text, "", "", "", False, "", "")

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
                NewTotalTime = vTime
                txtFinishDateAdd.Text = vFinishDate
                txtFinishTimeAdd.Text = DateTime.ParseExact(vFinishTime, "HH:mm:ss", CultureInfo.InvariantCulture).ToString("HH:mm:ss")

            End If

            If prodPlanProcess.Text = "P2" Then
                'ubah finish date sesuai qty dan start date
                ' hitung ulang time berdasarkan qty 
                Dim iSecond As Double = Int32.Parse(qty.Text) / Int32.Parse(cav.Text) * Int32.Parse(ct.Text)
                Dim iSpan As TimeSpan = TimeSpan.FromSeconds(iSecond)
                Dim TS As New TimeSpan()
                Dim TotalTimeAdd As String = String.Format("{0:D2}:{1:D2}:{2:D2}", iSpan.Hours, iSpan.Minutes, iSpan.Seconds)
                Dim vTotalTime As Array = TotalTimeAdd.Split(":")
                Dim vshours As Integer = vTotalTime(0)
                Dim vsmunite As Integer = vTotalTime(1)
                Dim vsseconds As Integer = vTotalTime(2)

                Dim vstartdatetime As DateTime = Date.Parse(txtStartDateAdd.Text + " " + txtStartTimeAdd.Text)
                TS = New TimeSpan(0, vshours, vsmunite, vsseconds)

                'get new finish date  
                Dim vFSechond As String = ""
                Dim vFMunite As String = ""
                Dim vHours As String = ""
                Dim FHours As Integer = 0
                Dim FMunite As Integer = 0
                Dim FSechond As Integer = 0
                Dim vFinishTime As String = ""

                vFinishTime = vstartdatetime.Add(TS).ToString("HH:mm:ss")
                FHours = Int16.Parse(vFinishTime.Substring(0, 2))
                FMunite = Int16.Parse(vFinishTime.Substring(3, 2))
                FSechond = Int16.Parse(vFinishTime.Substring(6, 2))

                vFSechond = IIf(FSechond.ToString.Length = 1, "0" + FSechond.ToString, FSechond)

                vFMunite = IIf(FMunite.ToString.Length = 1, "0" + FMunite.ToString, FMunite)

                vHours = IIf(FHours.ToString.Length = 1, "0" + FHours.ToString, FHours)

                NewTotalTime = TotalTimeAdd
                txtFinishDateAdd.Text = vstartdatetime.Add(TS).ToString("dd-MMM-yyyy")
                txtFinishTimeAdd.Text = IIf(Len(FHours.ToString()) = 1, "0" & FHours.ToString(), FHours.ToString()) & ":" & vFMunite.ToString() & ":" & vFSechond.ToString()

            End If

        Catch ex As Exception
            ApplicationLogger.Error("txtStartDateEdit_OnTextChanged", ex)
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Private Shared Function GridDateText(value As String) As String
        If String.IsNullOrWhiteSpace(value) Then Return String.Empty
        Dim parsed As DateTime
        If DateTime.TryParseExact(value, "dd-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, parsed) OrElse
            DateTime.TryParse(value, CultureInfo.CurrentCulture, DateTimeStyles.AllowWhiteSpaces, parsed) OrElse
            DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, parsed) Then
            Return parsed.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
        End If
        Return value 'Leave invalid draft text available for correction.
    End Function

    Protected Sub FormatGridDates(sender As Object, e As EventArgs) Handles Me.PreRender
        'Calculations and rebinds can overwrite Text after the initial data binding.
        For Each row As GridViewRow In gvData.Rows
            For Each id As String In New String() {"txtStartDateAdd", "txtStartDateEdit", "lblStartDate", "txtFinishDateAdd", "txtFinishDateEdit", "lblFinishDate"}
                Dim field As ITextControl = TryCast(row.FindControl(id), ITextControl)
                If field IsNot Nothing Then field.Text = GridDateText(field.Text)
            Next
        Next
    End Sub

    <WebMethod()>
    Public Shared Function PlanServerFunction(ByVal process As String, ByVal qty As String, ByVal cav As String, ByVal ct As String, ByVal sDate As String, ByVal sTime As String, ByVal fDate As String, ByVal fTime As String, ByVal tTime As String) As String
        ' Process your logic here
        Try
            Dim productionRepo As New ProductionPlanRepository
            Dim ReturnCalcutale As String = ""

            Dim ft As String = fDate

            If process = "P1" Then
                Dim arrCal As Array
                If tTime = "" Then
                    ReturnCalcutale = productionRepo.CalculateTimePPIC(process, 0, 0, 0, sDate, sTime, fDate, fTime, "", False, "", "")
                Else
                    ReturnCalcutale = productionRepo.CalculateTimePPIC(process, 0, 0, 0, sDate, sTime, fDate, fTime, "", True, "", "FinishTime")
                End If
                arrCal = ReturnCalcutale.Split("|")
                If arrCal.Length > 0 Then
                    tTime = arrCal(0).ToString()
                    fDate = arrCal(1).ToString()
                    fTime = arrCal(2).ToString()
                End If
            ElseIf process = "P2" Then
                'ubah finish date sesuai qty dan start date
                ' hitung ulang time berdasarkan qty 
                Dim iSecond As Double = Int32.Parse(qty) / Int32.Parse(cav) * Int32.Parse(ct)
                Dim iSpan As TimeSpan = TimeSpan.FromSeconds(iSecond)
                Dim TS As New TimeSpan()
                Dim TotalTimeAdd As String = String.Format("{0:D2}:{1:D2}:{2:D2}", iSpan.Hours, iSpan.Minutes, iSpan.Seconds)
                Dim vTotalTime As Array = TotalTimeAdd.Split(":")
                Dim vshours As Integer = vTotalTime(0)
                Dim vsmunite As Integer = vTotalTime(1)
                Dim vsseconds As Integer = vTotalTime(2)

                Dim vstartdatetime As DateTime = Date.Parse(sDate + " " + sTime)
                TS = New TimeSpan(0, vshours, vsmunite, vsseconds)

                'get new finish date  
                Dim vFSechond As String = ""
                Dim vFMunite As String = ""
                Dim vHours As String = ""
                Dim FHours As Integer = 0
                Dim FMunite As Integer = 0
                Dim FSechond As Integer = 0
                Dim vFinishTime As String = ""

                vFinishTime = vstartdatetime.Add(TS).ToString("HH:mm:ss")
                FHours = Int16.Parse(vFinishTime.Substring(0, 2))
                FMunite = Int16.Parse(vFinishTime.Substring(3, 2))
                FSechond = Int16.Parse(vFinishTime.Substring(6, 2))

                vFSechond = IIf(FSechond.ToString.Length = 1, "0" + FSechond.ToString, FSechond)
                vFMunite = IIf(FMunite.ToString.Length = 1, "0" + FMunite.ToString, FMunite)
                vHours = IIf(FHours.ToString.Length = 1, "0" + FHours.ToString, FHours)
                tTime = TotalTimeAdd
                fDate = vstartdatetime.Add(TS).ToString("dd-MMM-yyyy")
                fTime = IIf(Len(FHours.ToString()) = 1, "0" & FHours.ToString(), FHours.ToString()) & ":" & vFMunite.ToString() & ":" & vFSechond.ToString()
            ElseIf process = "P3" Then
                If Not String.IsNullOrEmpty(tTime) Then
                    ReturnCalcutale = productionRepo.CalculateTimePPIC("P3", 0, 0, 0, sDate, sTime, fDate, fTime, "", True, tTime, "FinishTime")
                Else
                    ReturnCalcutale = productionRepo.CalculateTimePPIC("P3", 0, 0, 0, sDate, sTime, "", "", "", True, tTime, "TotalTime")
                End If
                Dim arrCal As Array

                arrCal = ReturnCalcutale.Split("|")
                tTime = arrCal(0).ToString()
                fDate = arrCal(1).ToString()
                fTime = arrCal(2).ToString()

            ElseIf process = "P4" Or process = "P5" Then
                If Not String.IsNullOrEmpty(fTime) Then
                    Dim sstartTime As DateTime = Convert.ToDateTime(sDate + " " + sTime)
                    Dim sendTime As DateTime = Convert.ToDateTime(fDate + " " + fTime)
                    Dim vTime As TimeSpan = sendTime - sstartTime
                    tTime = vTime.ToString
                End If
            End If

            Return sDate + "|" + sTime + "|" + GridDateText(fDate) + "|" + fTime + "|" + tTime
        Catch ex As Exception
            Return "There are error : " & ex.Message & ", PlanServerFunction()"
        End Try
    End Function
    Protected Sub txtStartDateAdd_OnTextChanged(sender As Object, e As EventArgs)
        Try

            Dim productionRepo As New ProductionPlanRepository
            Dim rows As GridViewRow = TryCast((TryCast(sender, TextBox)).NamingContainer, GridViewRow)
            Dim qty As TextBox = CType(rows.FindControl("txtQtyAdd"), TextBox)
            Dim cav As TextBox = CType(rows.FindControl("txtCavAdd"), TextBox)
            Dim ct As TextBox = CType(rows.FindControl("txtCtAdd"), TextBox)
            Dim startDate As TextBox = CType(rows.FindControl("txtStartDateAdd"), TextBox)
            Dim startTime As TextBox = CType(rows.FindControl("txtStartTimeAdd"), TextBox)
            Dim finishDate As TextBox = CType(rows.FindControl("txtFinishDateAdd"), TextBox)
            Dim finishTime As TextBox = CType(rows.FindControl("txtFinishTimeAdd"), TextBox)
            Dim totalTime As TextBox = CType(rows.FindControl("txtTotalTimeAdd"), TextBox)
            Dim updPnlStartTime As UpdatePanel = CType(rows.FindControl("updPnlStartTime"), UpdatePanel)

            Dim ft As String = finishDate.Text

            Dim Plan As DropDownList = CType(rows.FindControl("ddlProcessAdd"), DropDownList)

            If Plan.Text = "P1" Then
                'calculateformula(rows.RowIndex, True, "StartTime") 
                Dim arrCal As Array
                Dim ReturnCalcutale As String = productionRepo.CalculateTimePPIC(Plan.Text, 0, 0, 0, startDate.Text, startTime.Text, "", "", "", False, "", "")
                arrCal = ReturnCalcutale.Split("|")
                If arrCal.Length > 0 Then
                    totalTime.Text = arrCal(0).ToString()
                    finishDate.Text = arrCal(1).ToString()
                    finishTime.Text = arrCal(2).ToString()
                End If
            ElseIf Plan.Text = "P2" Then
                'ubah finish date sesuai qty dan start date
                ' hitung ulang time berdasarkan qty 
                Dim iSecond As Double = Int32.Parse(qty.Text) / Int32.Parse(cav.Text) * Int32.Parse(ct.Text)
                Dim iSpan As TimeSpan = TimeSpan.FromSeconds(iSecond)
                Dim TS As New TimeSpan()
                Dim TotalTimeAdd As String = String.Format("{0:D2}:{1:D2}:{2:D2}", iSpan.Hours, iSpan.Minutes, iSpan.Seconds)
                Dim vTotalTime As Array = TotalTimeAdd.Split(":")
                Dim vshours As Integer = vTotalTime(0)
                Dim vsmunite As Integer = vTotalTime(1)
                Dim vsseconds As Integer = vTotalTime(2)

                Dim vstartdatetime As DateTime = Date.Parse(startDate.Text + " " + startTime.Text)
                TS = New TimeSpan(0, vshours, vsmunite, vsseconds)

                'get new finish date  
                Dim vFSechond As String = ""
                Dim vFMunite As String = ""
                Dim vHours As String = ""
                Dim FHours As Integer = 0
                Dim FMunite As Integer = 0
                Dim FSechond As Integer = 0
                Dim vFinishTime As String = ""

                vFinishTime = vstartdatetime.Add(TS).ToString("HH:mm:ss")
                FHours = Int16.Parse(vFinishTime.Substring(0, 2))
                FMunite = Int16.Parse(vFinishTime.Substring(3, 2))
                FSechond = Int16.Parse(vFinishTime.Substring(6, 2))

                vFSechond = IIf(FSechond.ToString.Length = 1, "0" + FSechond.ToString, FSechond)
                vFMunite = IIf(FMunite.ToString.Length = 1, "0" + FMunite.ToString, FMunite)
                vHours = IIf(FHours.ToString.Length = 1, "0" + FHours.ToString, FHours)
                totalTime.Text = TotalTimeAdd
                finishDate.Text = vstartdatetime.Add(TS).ToString("dd-MMM-yyyy")
                finishTime.Text = IIf(Len(FHours.ToString()) = 1, "0" & FHours.ToString(), FHours.ToString()) & ":" & vFMunite.ToString() & ":" & vFSechond.ToString()
            ElseIf Plan.Text = "P3" Then
                Dim ReturnCalcutale As String = productionRepo.CalculateTimePPIC("P3", 0, 0, 0, startDate.Text, startTime.Text, "", "", "", True, totalTime.Text, "TotalTime")
                Dim arrCal As Array

                arrCal = ReturnCalcutale.Split("|")
                totalTime.Text = arrCal(0).ToString()
                finishDate.Text = arrCal(1).ToString()
                finishTime.Text = arrCal(2).ToString()

            ElseIf Plan.Text = "P4" Or Plan.Text = "P5" Then
                If Not String.IsNullOrEmpty(finishTime.Text) Then
                    Dim sstartTime As DateTime = Convert.ToDateTime(startDate.Text + " " + startTime.Text)
                    Dim sendTime As DateTime = Convert.ToDateTime(finishDate.Text + " " + finishTime.Text)
                    Dim vTime As TimeSpan = sendTime - sstartTime
                    totalTime.Text = vTime.ToString
                End If
            End If


            'Dim txtBox As TextBox = CType(rows.FindControl("txtFinishDateAdd"), TextBox)
            'If txtBox IsNot Nothing Then
            '    ' Register the textbox for async postback via ScriptManager
            '    ScriptManager.GetCurrent(Me).RegisterAsyncPostBackControl(txtBox)
            'End If


            'updatePanelgv.Update()
            'UpdatePanel1.Update()
        Catch ex As Exception
            MessageError(Me, "Error", ex.Message)
            ApplicationLogger.Error("txtStartDateAdd_OnTextChanged", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
#End Region

#Region "Machine Code"

    Private Sub GetMachineData(searchCriteria As MsMachineSearchCriteriaModel)

        Dim errMsg As String = ""
        Dim machineRepo As New MsMachineRepository
        Dim machineList As List(Of MsMachineChamber) = machineRepo.GetMachineChamberList(searchCriteria, errMsg)
        If (errMsg = String.Empty) Then
            grvMachine.DataSource = machineList
            grvMachine.AllowPaging = True
            grvMachine.PageSize = 10
            grvMachine.DataBind()
        Else
            Throw New Exception(errMsg)
        End If
    End Sub
    Private Sub GetMachineDataRowFirst(searchCriteria As MsMachineSearchCriteriaModel)

        Dim errMsg As String = ""
        Dim machineRepo As New MsMachineRepository
        'Dim machineList As List(Of MsMachineChamber) = machineRepo.GetMachineAllList(searchCriteria, errMsg)
        Dim machineList As List(Of MsMachineChamber) = machineRepo.GetMachineChamberList(searchCriteria, errMsg)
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
        Dim prodPlan As New TrProductionPlan
        Dim rowIndex As Integer = Integer.Parse(Session("rowIndex"))
        Dim txtMcAdd As TextBox
        Dim hfMCId As HiddenField
        'Get Data from Machibe
        Dim machineRow As GridViewRow = grvMachine.SelectedRow
        If (editRow) Then
            Dim txtMcEdit As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtMcEdit"), TextBox)            'gvData.FindControl("txtMcEdit")
            txtMcEdit.Text = machineRow.Cells(0).Text

            Dim hfMCIdEdit As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfMCIdEdit"), HiddenField) ' gvData.FindControl("hfMCIdEdit")
            hfMCIdEdit.Value = grvChamber.DataKeys(0).Value
        Else

            txtMcAdd = DirectCast(gvData.Rows(rowIndex).FindControl("txtMcAdd"), TextBox) ' gvData.FooterRow.FindControl("txtMcAdd")
            txtMcAdd.Text = machineRow.Cells(0).Text

            hfMCId = DirectCast(gvData.Rows(rowIndex).FindControl("hfMCId"), HiddenField) 'gvData.FooterRow.FindControl("hfMCId")
            hfMCId.Value = grvMachine.DataKeys(0).Value
        End If


        Dim txtSalesOrderNoAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtSalesOrderNoAdd"), TextBox)

        '----StartDate----
        Dim txtStartDateAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtStartDateAdd"), TextBox)
        Dim txtStartTimeAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtStartTimeAdd"), TextBox)
        '----End StartDate----

        '----FinishDate----
        Dim txtFinishDateAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtFinishDateAdd"), TextBox)
        Dim txtFinishTimeAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtFinishTimeAdd"), TextBox)
        '----End FinishDate----

        '----Total Time----
        Dim txtTotalTimeAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtTotalTimeAdd"), TextBox)
        '----End Total Time----

        '----Cavity----
        Dim txtCavAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtCavAdd"), TextBox)
        '----End Cavity----



        '----Delivery Date
        Dim txtDeliveryDateAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtDeliveryDateAdd"), TextBox)

        '----End Delivery Date

        '---Remarks
        Dim txtRemarkAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtRemarkAdd"), TextBox)
        txtRemarkAdd.Visible = True
        '---Remarks

        Dim ddlProcessAdd As DropDownList = DirectCast(gvData.Rows(rowIndex).FindControl("ddlProcessAdd"), DropDownList) 'Session("gvData.ddlProcessAdd")
        Dim process As String = ddlProcessAdd.SelectedValue

        Dim productionRepo As New ProductionPlanRepository
        Dim prodPlanProcess As String = process

        Select Case process
            Case "P1"

                '----Date handler----
                Dim dtStart As DateTime = DateTime.Now



                txtStartDateAdd.Visible = True

                Dim idxbf As Integer = IIf(rowIndex = 0, 1, rowIndex)
                Dim mcbefore As TextBox = DirectCast(gvData.Rows(idxbf - 1).FindControl("txtMcAdd"), TextBox)

                Dim CheckMcx As Boolean = CheckMC(mcbefore.Text, txtMcAdd.Text)
                txtStartTimeAdd.Visible = True
                If txtStartDateAdd.Text = "" Then
                    txtStartDateAdd.Text = dtStart.ToString("dd-MMM-yyyy")
                    txtStartTimeAdd.Text = dtStart.ToString("HH:mm:ss")
                End If

                Dim dtEnd As DateTime = DateAdd(DateInterval.Minute, 30, dtStart)

                txtFinishDateAdd.Visible = True
                txtFinishDateAdd.Text = dtEnd.ToString("dd-MMM-yyyy")

                txtFinishTimeAdd.Visible = True
                txtFinishTimeAdd.Text = ""



                '----Delivery Date
                txtDeliveryDateAdd.ReadOnly = False

                Dim ReturnCalcutale As String = productionRepo.CalculateTimePPIC(prodPlanProcess, 0, 0, 0, txtStartDateAdd.Text, txtStartTimeAdd.Text, "", "", "", False, "", "")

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
            Case "P3"
                'Get Prev Production Plan by SOCode
                prodPlan =
                        New ProductionPlanRepository().GetProductionPlanBySoCodeAndProdPlanProcess(
                           txtSalesOrderNoAdd.Text, "P2")

                '----Date handler----
                txtStartDateAdd.Visible = True
                txtStartTimeAdd.Visible = True
                txtFinishDateAdd.Visible = True
                txtFinishTimeAdd.Visible = True
                txtTotalTimeAdd.Visible = True
                '----End Date handler----

                '----Date handler----
                Dim dtStart As DateTime = DateTime.Now

                txtStartDateAdd.Visible = True

                txtStartTimeAdd.Visible = True
                If txtStartDateAdd.Text = "" Then txtStartDateAdd.Text = dtStart
                If gvData.Rows.Count > 1 Then
                    txtStartDateAdd.Text = DirectCast(gvData.Rows(If(rowIndex = 0, 0, rowIndex - 1)).FindControl("txtStartDateAdd"), TextBox).Text
                    'If DateTime.Parse(DirectCast(gvData.Rows(If(rowIndex = 0, 0, rowIndex - 1)).FindControl("txtStartDateAdd"), TextBox).Text) < dtStart Then
                    '    txtStartDateAdd.Text = dtStart.ToString("dd-MMM-yyyy")
                    'Else
                    '    txtStartDateAdd.Text = DateTime.Parse(DirectCast(gvData.Rows(If(rowIndex = 0, 0, rowIndex - 1)).FindControl("txtStartDateAdd"), TextBox).Text).ToString("dd-MMM-yyyy")
                    'End If
                Else
                    txtStartDateAdd.Text = dtStart.ToString("dd-MMM-yyyy")
                End If


                If gvData.Rows.Count > 1 Then
                    txtStartTimeAdd.Text = DirectCast(gvData.Rows(If(rowIndex = 0, 0, rowIndex - 1)).FindControl("txtFinishTimeAdd"), TextBox).Text
                Else
                    txtStartTimeAdd.Text = dtStart.ToString("HH:mm:ss")
                End If


                Dim dtEnd As DateTime = DateAdd(DateInterval.Minute, 30, dtStart)

                txtFinishDateAdd.Visible = True
                txtFinishDateAdd.Text = dtEnd.ToString("dd-MMM-yyyy")

                txtFinishTimeAdd.Visible = True
                txtFinishTimeAdd.Text = ""


                Dim ReturnCalcutale As String = productionRepo.CalculateTimePPIC(prodPlanProcess, 0, 0, 0, txtStartDateAdd.Text, txtStartTimeAdd.Text, "", "", "", False, "", "")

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



                'txtStartDateAdd.Text = DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtFinishDateAdd"), TextBox).Text 'prodPlan.Cavity'prodPlan.ProdPlanFinishDateTime.ToString("dd MMM yyyy")
                'txtStartTimeAdd.Text = DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtFinishTimeAdd"), TextBox).Text 'prodPlan.ProdPlanFinishDateTime.ToString("HH:mm:ss")

                'txtFinishDateAdd.Text = DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtFinishDateAdd"), TextBox).Text 'prodPlan.Cavity'prodPlan.ProdPlanFinishDateTime.ToString("dd MMM yyyy")


                ''----Delivery Date
                'txtDeliveryDateAdd.Visible = True
                'txtDeliveryDateAdd.Text = DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtDeliveryDateAdd"), TextBox).Text 'prodPlan.DeliveryDate
                'txtDeliveryDateAdd.ReadOnly = False


            Case "P4"
                'Get Prev Production Plan by SOCode
                prodPlan =
                        New ProductionPlanRepository().GetProductionPlanBySoCodeAndProdPlanProcess(
                           txtSalesOrderNoAdd.Text, "P3")

                '----Date handler----
                txtStartDateAdd.Visible = True
                txtStartTimeAdd.Visible = True
                txtFinishDateAdd.Visible = True
                txtFinishTimeAdd.Visible = True
                txtTotalTimeAdd.Visible = True
                '----End Date handler----


                If rowIndex <> 0 Then

                    'If String.IsNullOrEmpty(txtStartDateAdd.Text) Or String.IsNullOrEmpty(txtStartTimeAdd.Text) Then
                    '    txtStartDateAdd.Text = DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtFinishDateAdd"), TextBox).Text 'prodPlan.Cavity'prodPlan.ProdPlanFinishDateTime.ToString("dd MMM yyyy")
                    '    txtStartTimeAdd.Text = DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtFinishTimeAdd"), TextBox).Text 'prodPlan.ProdPlanFinishDateTime.ToString("HH:mm:ss")

                    '    txtFinishDateAdd.Text = DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtFinishDateAdd"), TextBox).Text 'prodPlan.Cavity'prodPlan.ProdPlanFinishDateTime.ToString("dd MMM yyyy")

                    'End If

                    '----Delivery Date
                    txtDeliveryDateAdd.Visible = False
                    'txtDeliveryDateAdd.Text = DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtDeliveryDateAdd"), TextBox).Text 'prodPlan.DeliveryDate
                    'txtDeliveryDateAdd.ReadOnly = False
                Else
                    txtStartDateAdd.Text = ""
                    txtStartTimeAdd.Text = ""
                    txtFinishDateAdd.Text = ""


                    '----Delivery Date
                    txtDeliveryDateAdd.Visible = True
                    txtDeliveryDateAdd.Text = ""
                    txtDeliveryDateAdd.ReadOnly = False

                End If

                Dim dt As DataTable = New DataTable
                dt = ViewState("dtGrid")
                ' 1. Filter and sort rows 
                Dim dv As DataView = dt.DefaultView
                dv.RowFilter = "MC='" + txtMcAdd.Text + "' AND ProductionPlanProcess='P2'"
                ' 2. Loop through the filtered results
                For Each row As DataRowView In dv
                    txtStartDateAdd.Text = CDate(row("ProdPlanFinishDateTime")).ToString("dd-MMM-yyyy")
                    txtStartTimeAdd.Text = CDate(row("ProdPlanFinishDateTime")).ToString("HH:mm:ss")
                Next
            Case "P5"
                'Get Prev Production Plan by SOCode
                prodPlan =
                        New ProductionPlanRepository().GetProductionPlanBySoCodeAndProdPlanProcess(
                           txtSalesOrderNoAdd.Text, "P3")



                '----Date handler----
                txtStartDateAdd.Visible = True
                txtStartTimeAdd.Visible = True
                txtFinishDateAdd.Visible = True
                txtFinishTimeAdd.Visible = True
                txtTotalTimeAdd.Visible = True
                '----End Date handler----


                If rowIndex <> 0 Then

                    'If String.IsNullOrEmpty(txtStartDateAdd.Text) Or String.IsNullOrEmpty(txtStartTimeAdd.Text) Then
                    '    txtStartDateAdd.Text = DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtFinishDateAdd"), TextBox).Text
                    '    txtStartTimeAdd.Text = DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtFinishTimeAdd"), TextBox).Text

                    '    txtFinishDateAdd.Text = DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtFinishDateAdd"), TextBox).Text
                    'End If

                    '----Delivery Date
                    txtDeliveryDateAdd.Visible = False
                    'txtDeliveryDateAdd.Text = DirectCast(gvData.Rows(rowIndex - 1).FindControl("txtDeliveryDateAdd"), TextBox).Text 'prodPlan.DeliveryDate
                    'txtDeliveryDateAdd.ReadOnly = False
                Else
                    txtStartDateAdd.Text = ""
                    txtStartTimeAdd.Text = ""
                    txtFinishDateAdd.Text = ""

                    '----Delivery Date
                    txtDeliveryDateAdd.Visible = True
                    txtDeliveryDateAdd.Text = ""
                    txtDeliveryDateAdd.ReadOnly = False
                End If

                Dim dt As DataTable = New DataTable
                dt = ViewState("dtGrid")
                ' 1. Filter and sort rows 
                Dim dv As DataView = dt.DefaultView
                dv.RowFilter = "MC='" + txtMcAdd.Text + "' AND ProductionPlanProcess='P2'"
                ' 2. Loop through the filtered results
                For Each row As DataRowView In dv
                    txtStartDateAdd.Text = CDate(row("ProdPlanFinishDateTime")).ToString("dd-MMM-yyyy")
                    txtStartTimeAdd.Text = CDate(row("ProdPlanFinishDateTime")).ToString("HH:mm:ss")
                Next
        End Select
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "callCSSCombobox();", True)
        mpeMachineCode.Hide()
        updatePanelgv.Update()
    End Sub
    Private Function CheckMC(mcbfr As String, mcnow As String) As Boolean
        If mcbfr = mcnow Then
            CheckMC = True
        Else
            CheckMC = False
        End If
    End Function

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
                txtMaleEdit.Text = toolingRow.Cells(2).Text

                Dim hfToolingIdMaleEdit As HiddenField = gvData.Rows(editIndex).FindControl("hfToolingIdMaleEdit")
                hfToolingIdMaleEdit.Value = toolingRow.Cells(0).Text ' grvTooling.DataKeys(0).Value


            Else
                Dim rowIndex As Integer = Session("rowIndex")
                Dim txtMaleAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtMaleAdd"), TextBox)
                txtMaleAdd.Text = toolingRow.Cells(2).Text



                Dim hfToolingIdMale As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfToolingIdMale"), HiddenField) 'gvData.FooterRow.FindControl("hfToolingIdMale")
                hfToolingIdMale.Value = toolingRow.Cells(0).Text ' grvTooling.DataKeys(0).Value


                Dim hfLengthTooling As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfLengthTooling"), HiddenField)
                hfLengthTooling.Value = toolingRow.Cells(3).Text
                Dim hfWidthTooling As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfWidthTooling"), HiddenField)
                hfWidthTooling.Value = toolingRow.Cells(4).Text
                Dim hfHeigthTooling As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfHeigthTooling"), HiddenField)
                hfHeigthTooling.Value = toolingRow.Cells(5).Text
            End If

        Else
            If toolingMode <> "" Then
                Dim txtFemaleEdit As TextBox = gvData.Rows(editIndex).FindControl("txtFemaleEdit")
                txtFemaleEdit.Text = toolingRow.Cells(2).Text

                Dim hfToolingIdFemale As HiddenField = gvData.Rows(editIndex).FindControl("hfToolingIdFemale")
                hfToolingIdFemale.Value = toolingRow.Cells(0).Text ' grvTooling.DataKeys(0).Value
            Else
                Dim rowIndex As Integer = Session("rowIndex")

                Dim txtFemaleAdd As TextBox = DirectCast(gvData.Rows(rowIndex).FindControl("txtFemaleAdd"), TextBox)
                txtFemaleAdd.Text = toolingRow.Cells(2).Text
                Dim hfToolingIdFemale As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfToolingIdFemale"), HiddenField) 'gvData.FooterRow.FindControl("hfToolingIdFemale")
                hfToolingIdFemale.Value = toolingRow.Cells(0).Text ' grvTooling.DataKeys(0).Value

                Dim hfLengthTooling As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfLengthTooling"), HiddenField)
                hfLengthTooling.Value = toolingRow.Cells(3).Text
                Dim hfWidthTooling As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfWidthTooling"), HiddenField)
                hfWidthTooling.Value = toolingRow.Cells(4).Text
                Dim hfHeigthTooling As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfHeigthTooling"), HiddenField)
                hfHeigthTooling.Value = toolingRow.Cells(5).Text
            End If

        End If

        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "callCSSCombobox();", True)
        mpeMachineCode.Hide()
        updatePanelgv.Update()
    End Sub
#End Region

#Region "Material"

    Private Sub getMaterialList(searchCriteria As MsMaterialSearchCriteriaModel)
        Dim errMsg As String = ""
        Dim materialRepo As New MaterialRepository
        Dim materialList As List(Of Ms_Material) = materialRepo.GetMaterialPopUpList(searchCriteria, errMsg)
        If (errMsg = String.Empty) Then
            grvMaterial.DataSource = materialList
            grvMaterial.AllowPaging = True
            grvMaterial.PageSize = 10
            grvMaterial.DataBind()
        Else
            Throw New Exception(errMsg)
        End If
    End Sub
    Private Sub GetMaterialData(searchCriteria As MsMaterialSearchCriteriaModel)

        Dim errMsg As String = ""
        Dim materialRepo As New MaterialRepository
        Dim materialList As List(Of Ms_Material) = materialRepo.GetMaterialPopUpList(searchCriteria, errMsg)
        If (errMsg = String.Empty) Then
            grvMaterial.DataSource = materialList
            grvMaterial.AllowPaging = True
            grvMaterial.PageSize = 10
            grvMaterial.DataBind()
        Else
            Throw New Exception(errMsg)
        End If
    End Sub

    Protected Sub btnSearchMaterial_Click(ByVal sender As Object, ByVal e As System.EventArgs) _
        Handles btnSearchMaterial.Click
        Try
            If ddlSearchMaterialBy.SelectedValue = "0" Then
                txtMaterialCriteria.Text = ""
                Session("Material.Search1") = ""
                Session("Material.Search2") = ""
                Dim materialSearchModel As New MsMaterialSearchCriteriaModel
                With materialSearchModel
                    '.Pk_MsMaterial = 0
                    .ItemParentCode = Session("Material.ItemParentCode").ToString()
                    .SearchTerm = ""
                    .SortOrder = "ASC"
                    .SortColumn = "MaterialCode"
                End With
                getMaterialList(materialSearchModel)
            ElseIf ddlSearchMaterialBy.SelectedValue = "1" Then
                Session("Material.Search1") = txtMaterialCriteria.Text
                Session("Material.Search2") = ""
                Session("Material.dtData") = ""
                Session("Material.CurrentPage") = "1"
                Session("Material.SortColumn") = "MaterialCode"
                Session("Material.SortDirection") = "ASC"
                GetMaterialDataSearch()
            ElseIf ddlSearchMaterialBy.SelectedValue = "2" Then
                Session("Material.Search1") = ""
                Session("Material.Search2") = txtMaterialCriteria.Text
                Session("Material.dtData") = ""
                Session("Material.CurrentPage") = "1"
                Session("Material.SortColumn") = "MaterialCode"
                Session("Material.SortDirection") = "ASC"
                GetMaterialDataSearch()
            End If

            UpdPanelMaterial.Update()
            mpeMaterial.Show()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Private Sub GetMaterialDataSearch()
        Try
            Dim cMaterial As New ClsNPD
            Dim dsData As New DataSet

            cMaterial.SearchTermMaterial = " AND isActive = 1"
            cMaterial.CurrentPageMaterial = Session("Material.CurrentPage")
            cMaterial.strSearch1Material = Session("Material.Search1")
            cMaterial.strSearch2Material = Session("Material.Search2")
            cMaterial.OrderTermMaterial = Session("Material.SortColumn") & " " & Session("Material.SortDirection")

            Session("Material.dtData") = ""

            If cMaterial.RetrieveMaterialGroupSearch(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                grvMaterial.DataSource = dvData
                grvMaterial.DataBind()
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            Throw
        End Try
    End Sub

    Private Sub grvMaterial_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) _
        Handles grvMaterial.SelectedIndexChanged
        'Get Data from grvMaterial

        Dim rowIndex As Integer = Integer.Parse(Session("rowIndex"))
        Dim materialCode As GridViewRow = grvMaterial.SelectedRow
        'Dim materialMode As String = HfChamberSource.Value

        Dim ddlMaterial As DropDownList = DirectCast(gvData.Rows(rowIndex).FindControl("ddlMaterial"), DropDownList)
        ddlMaterial.SelectedValue = materialCode.Cells(0).Text
        'Dim lblMaterialNameAdd As Label = DirectCast(gvData.Rows(rowIndex).FindControl("lblMaterialNameAdd"), Label)
        'lblMaterialNameAdd.Text = materialCode.Cells(1).Text

        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "callCSSCombobox();", True)
        mpeMaterial.Hide()
        updatePanelgv.Update()

    End Sub
#End Region
    'Protected Sub btnPush_Click(sender As Object, e As EventArgs) Handles btnPush.Click
    '    'sortGrid(True) '// sementara hide karena buat kacau sortir saat edit row starttime / finishtime 
    '    'RefreshTemp()
    '    PushProcess()
    'End Sub
    Private Sub PushProcess()
        Dim errorMsg As String = ""
        Try

            ' optimasi : memajukan jadwal / push
            Dim Row As DataRow
            Dim dt As DataTable = New DataTable
            dt.Columns.Add("Pk_TrProductionPlan", GetType(Int64))
            dt.Columns.Add("ProductionPlanCode", GetType(String))
            dt.Columns.Add("ProductionPlanProcess", GetType(String))
            dt.Columns.Add("SalesOrderCode", GetType(String))
            dt.Columns.Add("Customer", GetType(String))

            dt.Columns.Add("ItemCode", GetType(String))
            dt.Columns.Add("ItemName", GetType(String))
            dt.Columns.Add("MaterialCode", GetType(String))
            dt.Columns.Add("MaterialName", GetType(String))
            dt.Columns.Add("Grade", GetType(String))
            dt.Columns.Add("Quantity", GetType(String))

            dt.Columns.Add("Unit", GetType(String))
            dt.Columns.Add("ToolingMale", GetType(String))
            dt.Columns.Add("ToolingFemale", GetType(String))
            dt.Columns.Add("ChamberCode", GetType(String))
            dt.Columns.Add("MC", GetType(String))

            dt.Columns.Add("Cavity", GetType(String))
            dt.Columns.Add("CycleTime", GetType(String))
            dt.Columns.Add("ProdPlanStartDateTime", GetType(DateTime))
            dt.Columns.Add("StartDate", GetType(String))
            dt.Columns.Add("StartTime", GetType(String))

            dt.Columns.Add("ProdPlanFinishDateTime", GetType(DateTime))
            dt.Columns.Add("FinishDate", GetType(String))
            dt.Columns.Add("FinishTime", GetType(String))
            dt.Columns.Add("TotalTime", GetType(String))
            dt.Columns.Add("DeliveryDate", GetType(String))


            dt.Columns.Add("Remarks", GetType(String))
            dt.Columns.Add("StockSO", GetType(String))
            dt.Columns.Add("StockWH", GetType(String))
            dt.Columns.Add("StockWP", GetType(String))
            dt.Columns.Add("No", GetType(Int64))
            dt.Columns.Add("WorkOrderCode", GetType(String))

            dt.Columns.Add("Fk_MsMaleTooling", GetType(String))
            dt.Columns.Add("Fk_MsFemaleTooling", GetType(String))
            dt.Columns.Add("Fk_MsSteamChamber", GetType(String))

            'tampung finish time  
            Dim txtStartDateAdd As String
            Dim txtStartTimeAdd As String
            Dim txtFinishDateAdd As String
            Dim txtFinishTimeAdd As String

            'tampung NoSO
            Dim lastSONo As String
            Dim NewStartDate As String = ""
            Dim NewStartTime As String = ""
            Dim NewFinishDate As String = ""
            Dim NewFinishTime As String = ""

            Dim TempStartDateP1 As String = ""
            Dim TempStartTimeP1 As String = ""
            Dim TempFinishDateP1 As String = ""
            Dim TempFinishTimeP1 As String = ""

            Dim TempStartDateP2 As String = ""
            Dim TempStartTimeP2 As String = ""
            Dim TempFinishDateP2 As String = ""
            Dim TempFinishTimeP2 As String = ""

            Dim TempStartDateP3 As String = ""
            Dim TempStartTimeP3 As String = ""
            Dim TempFinishDateP3 As String = ""
            Dim TempFinishTimeP3 As String = ""

            Dim TempStartDateP4 As String = ""
            Dim TempStartTimeP4 As String = ""
            Dim UpdStartDateP4 As String = ""
            Dim UpdStartTimeP4 As String = ""
            Dim TempFinishDateP4 As String = ""
            Dim TempFinishTimeP4 As String = ""
            Dim isP3 As Boolean = False
            Dim isP4 As Boolean = False
            Dim MCP4 As String = ""

            Dim ArrayTotalTime As Array
            Dim vshours As Integer
            Dim vsmunite As Integer
            Dim vsseconds As Integer
            Dim TS As New TimeSpan()
            Dim todateTime As DateTime
            Dim LastMC As String = ""
            Dim LastWO As String = ""
            Dim TempWO As String = ""

            'ambil nomor WO dahulu yg start timenya lbh awal, lalu loop per nomor WO/grouping
            ' Grouping WO dahulu
            Dim DTWorkOrder As New DataTable
            Dim DTWorkOrder_ As New DataTable
            Dim Row2_ As DataRow
            Dim Row_ As DataRow
            ' Dim LastWO As String = ""
            Dim WOSplit As String = ""
            DTWorkOrder.Columns.Add("WorkOrderCode", GetType(String))
            DTWorkOrder.Columns.Add("MC", GetType(String))
            DTWorkOrder_.Columns.Add("WorkOrderCode", GetType(String))
            DTWorkOrder_.Columns.Add("ProductionPlanProcess", GetType(String))
            DTWorkOrder_.Columns.Add("StartDate", GetType(String))
            DTWorkOrder_.Columns.Add("StartTime", GetType(String))
            DTWorkOrder_.Columns.Add("FinishDate", GetType(String))
            DTWorkOrder_.Columns.Add("FinishTime", GetType(String))

            For a As Integer = 0 To gvData.Rows.Count - 1

                Dim WO_ As TextBox = DirectCast(gvData.Rows(a).FindControl("txtWO"), TextBox)
                Dim MC_ As TextBox = DirectCast(gvData.Rows(a).FindControl("txtMcAdd"), TextBox)

                If LastWO <> WO_.Text Then

                    Row_ = DTWorkOrder.NewRow

                    Row_(0) = WO_.Text
                    Row_(1) = MC_.Text
                    LastWO = WO_.Text
                    DTWorkOrder.DefaultView.Sort = "WorkOrderCode ASC"
                    If DTWorkOrder.DefaultView.Find(WO_.Text) = -1 Then
                        'The ID value does not exist.
                        DTWorkOrder.Rows.Add(Row_)
                    Else
                        'At least one row exists with that ID value.
                    End If
                End If

                Dim ddlProcessAdd_ As DropDownList = DirectCast(gvData.Rows(a).FindControl("ddlProcessAdd"), DropDownList)
                Dim txtStartDateAdd_ As String = DirectCast(gvData.Rows(a).FindControl("txtStartDateAdd"), TextBox).Text
                Dim txtStartTimeAdd_ As String = DirectCast(gvData.Rows(a).FindControl("txtStartTimeAdd"), TextBox).Text

                Dim txtFinishDateAdd_ As String = DirectCast(gvData.Rows(a).FindControl("txtFinishDateAdd"), TextBox).Text
                Dim txtFinishTimeAdd_ As String = DirectCast(gvData.Rows(a).FindControl("txtFinishTimeAdd"), TextBox).Text

                Row2_ = DTWorkOrder_.NewRow
                Row2_(0) = WO_.Text
                Row2_(1) = ddlProcessAdd_.Text
                Row2_(2) = txtStartDateAdd_
                Row2_(3) = txtStartTimeAdd_
                Row2_(4) = txtFinishDateAdd_
                Row2_(5) = txtFinishTimeAdd_
                DTWorkOrder_.DefaultView.Sort = "WorkOrderCode ASC"
                If DTWorkOrder_.DefaultView.Find(WO_.Text) = -1 Then
                    DTWorkOrder_.Rows.Add(Row2_)
                End If
            Next
            If DTWorkOrder.Rows.Count > 0 Then
                For Each DtRow As DataRow In DTWorkOrder.Rows
                    For i As Integer = 0 To gvData.Rows.Count - 1

                        Dim Wo__ As String = DtRow("WorkOrderCode").ToString
                        Dim mc_ As String = DtRow("MC").ToString

                        Dim NewTotalTime As String = DirectCast(gvData.Rows(i).FindControl("txtTotalTimeAdd"), TextBox).Text
                        Dim txtSalesOrderNoAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox)
                        Dim ddlProcessAdd As DropDownList = DirectCast(gvData.Rows(i).FindControl("ddlProcessAdd"), DropDownList)
                        Dim cav As String = DirectCast(gvData.Rows(i).FindControl("txtCavAdd"), TextBox).Text
                        Dim ct As String = DirectCast(gvData.Rows(i).FindControl("txtCtAdd"), TextBox).Text
                        Dim qtyadd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtQtyAdd"), TextBox)
                        Dim qty As Integer = If(qtyadd.Text = "", 0, CType(qtyadd.Text, Integer))
                        Dim QtySO As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockSO"), Label).Text
                        Dim QtyWO As String = DirectCast(gvData.Rows(i).FindControl("lblQty"), Label).Text
                        Dim ddeliveryDate As String = DirectCast(gvData.Rows(i).FindControl("txtDeliveryDateAdd"), TextBox).Text
                        Dim mcx As String = DirectCast(gvData.Rows(i).FindControl("txtMcAdd"), TextBox).Text
                        Dim txtWO As TextBox = DirectCast(gvData.Rows(i).FindControl("txtWO"), TextBox)

                        'samakan nomor WO dahulu
                        If Wo__ = txtWO.Text And mc_ = mcx Then
                            If i > 0 Then
                                ' Start time dan finish time untuk P4 dan P5 tidak bisa berubah
                                If ddlProcessAdd.Text = "P4" Or ddlProcessAdd.Text = "P5" Then
                                    txtStartDateAdd = DirectCast(gvData.Rows(i).FindControl("txtStartDateAdd"), TextBox).Text
                                    txtStartTimeAdd = DirectCast(gvData.Rows(i).FindControl("txtStartTimeAdd"), TextBox).Text
                                    txtFinishDateAdd = DirectCast(gvData.Rows(i).FindControl("txtFinishDateAdd"), TextBox).Text
                                    txtFinishTimeAdd = DirectCast(gvData.Rows(i).FindControl("txtFinishTimeAdd"), TextBox).Text
                                Else
                                    If LastMC <> mcx Then
                                        txtStartDateAdd = DirectCast(gvData.Rows(i).FindControl("txtStartDateAdd"), TextBox).Text
                                        txtStartTimeAdd = DirectCast(gvData.Rows(i).FindControl("txtStartTimeAdd"), TextBox).Text
                                        txtFinishDateAdd = DirectCast(gvData.Rows(i).FindControl("txtFinishDateAdd"), TextBox).Text
                                        txtFinishTimeAdd = DirectCast(gvData.Rows(i).FindControl("txtFinishTimeAdd"), TextBox).Text
                                    Else

                                        txtStartDateAdd = DirectCast(gvData.Rows(i - 1).FindControl("txtStartDateAdd"), TextBox).Text
                                        txtStartTimeAdd = DirectCast(gvData.Rows(i - 1).FindControl("txtStartTimeAdd"), TextBox).Text
                                        txtFinishDateAdd = DirectCast(gvData.Rows(i - 1).FindControl("txtFinishDateAdd"), TextBox).Text
                                        txtFinishTimeAdd = DirectCast(gvData.Rows(i - 1).FindControl("txtFinishTimeAdd"), TextBox).Text
                                    End If
                                End If
                            Else

                                txtStartDateAdd = DirectCast(gvData.Rows(i).FindControl("txtStartDateAdd"), TextBox).Text
                                txtStartTimeAdd = DirectCast(gvData.Rows(i).FindControl("txtStartTimeAdd"), TextBox).Text
                                txtFinishDateAdd = DirectCast(gvData.Rows(i).FindControl("txtFinishDateAdd"), TextBox).Text
                                txtFinishTimeAdd = DirectCast(gvData.Rows(i).FindControl("txtFinishTimeAdd"), TextBox).Text
                            End If

                            NewStartDate = txtStartDateAdd
                            NewStartTime = txtStartTimeAdd

                            Dim productionRepo As New ProductionPlanRepository

                            'Cari Time P4
                            'If LastMC = mcx Then
                            '    For x As Integer = 0 To gvData.Rows.Count - 1
                            '        Dim Process As DropDownList = DirectCast(gvData.Rows(x).FindControl("ddlProcessAdd"), DropDownList)

                            '        If Process.Text = "P4" Or Process.Text = "P5" Then

                            '            WO_ = DirectCast(gvData.Rows(x).FindControl("txtWO"), TextBox).Text
                            '            TempStartDateP4 = DirectCast(gvData.Rows(x).FindControl("txtStartDateAdd"), TextBox).Text
                            '            TempStartTimeP4 = DirectCast(gvData.Rows(x).FindControl("txtStartTimeAdd"), TextBox).Text
                            '            TempFinishDateP4 = DirectCast(gvData.Rows(x).FindControl("txtFinishDateAdd"), TextBox).Text
                            '            TempFinishTimeP4 = DirectCast(gvData.Rows(x).FindControl("txtFinishTimeAdd"), TextBox).Text
                            '        End If
                            '    Next
                            'End If

                            'Optimize P1
                            If ddlProcessAdd.Text = "P1" Then
                                TempWO = ""
                                If LastMC = mcx Then
                                    If Not String.IsNullOrWhiteSpace(TempStartDateP1) And Not String.IsNullOrWhiteSpace(TempStartTimeP1) Then
                                        NewStartDate = DirectCast(gvData.Rows(i).FindControl("txtStartDateAdd"), TextBox).Text
                                        NewStartTime = DirectCast(gvData.Rows(i).FindControl("txtStartTimeAdd"), TextBox).Text
                                        'kasih kondisi jika P1 startDate > dari TempStartDate P3 maka date P1 tidak berubah
                                        If Convert.ToDateTime(NewStartDate + " " + NewStartTime) > Convert.ToDateTime(TempStartDateP1 + " " + TempStartTimeP1) Then
                                        Else
                                            NewStartDate = TempStartDateP1
                                            NewStartTime = TempStartTimeP1
                                        End If
                                    End If
                                Else
                                    NewStartDate = DirectCast(gvData.Rows(i).FindControl("txtStartDateAdd"), TextBox).Text
                                    NewStartTime = DirectCast(gvData.Rows(i).FindControl("txtStartTimeAdd"), TextBox).Text
                                End If

                                btnCheckConflicted.Enabled = True

                                ArrayTotalTime = NewTotalTime.Split(":")
                                vshours = ArrayTotalTime(0)
                                vsmunite = ArrayTotalTime(1)
                                vsseconds = ArrayTotalTime(2)

                                TS = New TimeSpan(0, vshours, vsmunite, vsseconds)

                                todateTime = Convert.ToDateTime(NewStartDate + " " + NewStartTime)
                                NewFinishDate = todateTime.Add(TS).ToString("dd-MMM-yyyy")
                                NewFinishTime = todateTime.Add(TS).ToString("HH:mm:ss")

                                TempStartDateP2 = NewFinishDate
                                TempStartTimeP2 = NewFinishTime
                                TempWO = txtWO.Text

                                TempStartDateP3 = ""
                                TempStartTimeP3 = ""

                                TempStartDateP4 = ""
                                TempStartTimeP4 = ""
                                TempFinishDateP2 = ""
                                TempFinishTimeP2 = ""

                                TempStartDateP4 = ""
                                TempStartTimeP4 = ""

                                TempFinishDateP4 = ""
                                TempFinishTimeP4 = ""

                                'Dim DTWorkOrder As New DataTable
                                'Dim Row_ As DataRow
                                'DTWorkOrder.Columns.Add("ProdPlanStartTime", GetType(DateTime))
                                'DTWorkOrder.Columns.Add("MC", GetType(String))

                                'cari starttime paling kecil dari semua MC
                                'For z As Integer = 0 To gvData.Rows.Count - 1
                                '    Dim mc__ As String = DirectCast(gvData.Rows(z).FindControl("txtMcAdd"), TextBox).Text
                                '    If mcx = mc__ Then
                                '        Dim txtStartDateAdd_ As String = DirectCast(gvData.Rows(z).FindControl("txtStartDateAdd"), TextBox).Text
                                '        Dim txtStartTimeAdd_ As String = DirectCast(gvData.Rows(z).FindControl("txtStartTimeAdd"), TextBox).Text
                                '        Row_ = DTWorkOrder.NewRow
                                '        Row_(0) = CDate(txtStartDateAdd_ + " " + txtStartTimeAdd_)
                                '        Row_(1) = mc__

                                '        DTWorkOrder.Rows.Add(Row_)
                                '    End If
                                'Next

                                'Dim minStartTime As String = DTWorkOrder.Compute("MIN(ProdPlanStartDateTime)", "MC = '" + mcx + "'")
                                'Dim arrCal As Array
                                'arrCal = minStartTime.Split(" ")
                                'NewStartDate = arrCal(1).ToString()
                                'NewStartTime = arrCal(2).ToString()
                            End If

                            'Optimaze P2
                            If ddlProcessAdd.Text = "P2" Then

                                Dim vFinishDate As String = ""
                                Dim vFinishTime As String = ""
                                Dim myRowP2() As DataRow
                                Dim myRowP3() As DataRow
                                Dim FinishDate_ As String
                                Dim FinishTime_ As String
                                Dim FHours As Integer = 0
                                Dim FMunite As Integer = 0
                                Dim FSechond As Integer = 0
                                Dim vFSechond As String = ""
                                Dim vFMunite As String = ""
                                Dim vHours As String = ""

                                If Not String.IsNullOrEmpty(TempStartDateP2) And Not String.IsNullOrEmpty(TempStartTimeP2) Then
                                    NewStartDate = DirectCast(gvData.Rows(i).FindControl("txtStartDateAdd"), TextBox).Text
                                    NewStartTime = DirectCast(gvData.Rows(i).FindControl("txtStartTimeAdd"), TextBox).Text
                                    'kasih kondisi jika P1 startDate > dari TempStartDate P3 maka date P1 tidak berubah
                                    'If Convert.ToDateTime(NewStartDate + " " + NewStartTime) > Convert.ToDateTime(TempStartDateP2 + " " + TempStartTimeP2) Then
                                    'Else
                                    NewStartDate = TempStartDateP2
                                    NewStartTime = TempStartTimeP2
                                    'End If
                                End If

                                'Jika P4 Time lebih besar atau sama dengan P2, 
                                'maka P2 starttime = P4 FinishTime
                                'If WO_ = txtWO.Text Then
                                If Not String.IsNullOrEmpty(TempFinishDateP4) And Not String.IsNullOrEmpty(TempFinishTimeP4) And Not String.IsNullOrEmpty(TempFinishDateP2) And Not String.IsNullOrEmpty(TempFinishTimeP2) Then

                                    If Convert.ToDateTime(TempFinishDateP4 + " " + TempFinishTimeP4) >= Convert.ToDateTime(TempFinishDateP2 + " " + TempFinishTimeP2) Then
                                        NewStartDate = TempFinishDateP4
                                        NewStartTime = TempFinishTimeP4
                                    Else
                                        NewStartDate = TempFinishDateP2
                                        NewStartTime = TempFinishTimeP2
                                    End If
                                    TempStartDateP3 = ""
                                    TempStartTimeP3 = ""
                                End If
                                'End If

                                If Not String.IsNullOrWhiteSpace(TempStartDateP3) Or Not String.IsNullOrWhiteSpace(TempStartTimeP3) Then

                                    'jika StartDateTime last P2 ada yg lebih besar dari StartDateTime P3 maka StartDateTime P3 akan maju berdasarkan SO/WO
                                    'ambil FinishTime dari P2 yang SO sama dengan SO new add row

                                    myRowP2 = dt.Select("ProductionPlanProcess = 'P2' and SalesOrderCode = '" + txtSalesOrderNoAdd.Text + "'")
                                    If myRowP2.Length > 0 Then
                                        FinishDate_ = dt.Compute("MAX(FinishDate)", "ProductionPlanProcess = 'P2' AND SalesOrderCode = '" + txtSalesOrderNoAdd.Text + "'")
                                        FinishTime_ = dt.Compute("MAX(FinishTime)", "ProductionPlanProcess = 'P2' AND SalesOrderCode = '" + txtSalesOrderNoAdd.Text + "'")

                                        myRowP3 = dt.Select("ProductionPlanProcess = 'P3' and SalesOrderCode = '" + txtSalesOrderNoAdd.Text + "'")
                                        If myRowP3.Length > 0 Then
                                            TempStartDateP2 = dt.Compute("MAX(StartDate)", "ProductionPlanProcess = 'P3' AND SalesOrderCode = '" + txtSalesOrderNoAdd.Text + "'")
                                            TempStartTimeP2 = dt.Compute("MAX(StartTime)", "ProductionPlanProcess = 'P3' AND SalesOrderCode = '" + txtSalesOrderNoAdd.Text + "'")
                                        End If

                                        txtWO.Text = myRowP2(0)("WorkOrderCode")
                                    End If

                                    If Convert.ToDateTime(txtStartDateAdd + " " + txtStartTimeAdd) > Convert.ToDateTime(TempStartDateP2 + " " + TempStartTimeP2) Then

                                        isP3 = True
                                        NewStartDate = FinishDate_
                                        NewStartTime = FinishTime_

                                        ' hitung ulang time berdasarkan qty 
                                        Dim iSecond As Double = Int32.Parse(qty) / Int32.Parse(cav) * Int32.Parse(ct)
                                        Dim iSpan As TimeSpan = TimeSpan.FromSeconds(iSecond)
                                        Dim TotalTimeAdd As String = String.Format("{0:D2}:{1:D2}:{2:D2}", iSpan.Hours, iSpan.Minutes, iSpan.Seconds)
                                        Dim vTotalTime As Array = TotalTimeAdd.Split(":")
                                        vshours = vTotalTime(0)
                                        vsmunite = vTotalTime(1)
                                        vsseconds = vTotalTime(2)

                                        Dim vstartdatetime As DateTime = Date.Parse(NewStartDate + " " + NewStartTime)
                                        TS = New TimeSpan(0, vshours, vsmunite, vsseconds)

                                        vFinishTime = vstartdatetime.Add(TS).ToString("HH:mm:ss")
                                        FHours = Int16.Parse(vFinishTime.Substring(0, 2))
                                        FMunite = Int16.Parse(vFinishTime.Substring(3, 2))
                                        FSechond = Int16.Parse(vFinishTime.Substring(6, 2))

                                        vFSechond = IIf(FSechond.ToString.Length = 1, "0" + FSechond.ToString, FSechond)
                                        vFMunite = IIf(FMunite.ToString.Length = 1, "0" + FMunite.ToString, FMunite)
                                        vHours = IIf(FHours.ToString.Length = 1, "0" + FHours.ToString, FHours)

                                        NewTotalTime = TotalTimeAdd
                                        NewFinishDate = vstartdatetime.Add(TS).ToString("dd-MMM-yyyy")
                                        NewFinishTime = IIf(Len(FHours.ToString()) = 1, "0" & FHours.ToString(), FHours.ToString()) & ":" & vFMunite.ToString() & ":" & vFSechond.ToString()

                                    End If
                                    TempFinishDateP2 = NewFinishDate
                                    TempFinishTimeP2 = NewFinishTime
                                    TempStartDateP2 = NewFinishDate
                                    TempStartTimeP2 = NewFinishTime

                                    TempStartDateP3 = NewFinishDate
                                    TempStartTimeP3 = NewFinishTime
                                Else


                                    'ambil total time dari p2 lalu tambahkan ke startdatetime
                                    ' koreksi : hitung berdasarkan startdatetime dan qty
                                    ' hitung ulang time berdasarkan qty 
                                    Dim iSecond As Double = Double.Parse(qty) / Double.Parse(cav) * Double.Parse(ct)
                                    Dim iSpan As TimeSpan = TimeSpan.FromSeconds(iSecond)
                                    Dim TotalTimeAdd As String = String.Format("{0:D2}:{1:D2}:{2:D2}", iSpan.Hours, iSpan.Minutes, iSpan.Seconds)
                                    Dim vTotalTime As Array = TotalTimeAdd.Split(":")
                                    vshours = vTotalTime(0)
                                    vsmunite = vTotalTime(1)
                                    vsseconds = vTotalTime(2)

                                    Dim vstartdatetime As DateTime = Date.Parse(NewStartDate + " " + NewStartTime)
                                    TS = New TimeSpan(0, vshours, vsmunite, vsseconds)

                                    vFinishTime = vstartdatetime.Add(TS).ToString("HH:mm:ss")
                                    FHours = Int16.Parse(vFinishTime.Substring(0, 2))
                                    FMunite = Int16.Parse(vFinishTime.Substring(3, 2))
                                    FSechond = Int16.Parse(vFinishTime.Substring(6, 2))

                                    vFSechond = IIf(FSechond.ToString.Length = 1, "0" + FSechond.ToString, FSechond)
                                    vFMunite = IIf(FMunite.ToString.Length = 1, "0" + FMunite.ToString, FMunite)
                                    vHours = IIf(FHours.ToString.Length = 1, "0" + FHours.ToString, FHours)

                                    NewTotalTime = TotalTimeAdd
                                    NewFinishDate = vstartdatetime.Add(TS).ToString("dd-MMM-yyyy")
                                    NewFinishTime = IIf(Len(FHours.ToString()) = 1, "0" & FHours.ToString(), FHours.ToString()) & ":" & vFMunite.ToString() & ":" & vFSechond.ToString()

                                    TempFinishDateP2 = NewFinishDate
                                    TempFinishTimeP2 = NewFinishTime
                                    TempStartDateP3 = NewFinishDate
                                    TempStartTimeP3 = NewFinishTime
                                End If

                            End If

                            If ddlProcessAdd.Text = "P4" Or ddlProcessAdd.Text = "P5" Then
                                isP4 = True
                                MCP4 = mcx
                                UpdStartDateP4 = txtStartDateAdd
                                UpdStartTimeP4 = txtStartTimeAdd
                                '    TempStartDateP4 = txtStartDateAdd
                                '    TempStartTimeP4 = txtStartTimeAdd

                                TempFinishDateP4 = txtFinishDateAdd
                                TempFinishTimeP4 = txtFinishTimeAdd

                                '    'TempStartDateP2 = TempFinishDateP4
                                '    'TempStartTimeP2 = TempFinishTimeP4

                                NewFinishDate = txtFinishDateAdd
                                NewFinishTime = txtFinishTimeAdd

                                '    TempStartDateP3 = ""
                                '    TempStartTimeP3 = ""
                            End If

                            'Optimaze P3 --> ganti pakai update P3 diambil dari finishtime P2 jika tidak ada P4, kasih kondisi jika P2-nya lebih besar dari P4 dan WO beda
                            If ddlProcessAdd.Text = "P3" Then

                                'jika FinishTime P2 < StartTime P4 maka StartTime P3 = FinishTime P2
                                'If LastMC = mcx Then


                                '    If Not String.IsNullOrWhiteSpace(TempStartDateP4) And Not String.IsNullOrWhiteSpace(TempStartTimeP4) And Not String.IsNullOrWhiteSpace(TempStartDateP3) And Not String.IsNullOrWhiteSpace(TempStartTimeP3) Then

                                '        If Convert.ToDateTime(TempStartDateP4 + " " + TempStartTimeP4) > Convert.ToDateTime(TempStartDateP3 + " " + TempStartTimeP3) Then
                                '            NewStartDate = TempStartDateP4
                                '            NewStartTime = TempStartTimeP4

                                '        Else
                                '            NewStartDate = TempStartDateP3
                                '            NewStartTime = TempStartTimeP3
                                '        End If
                                '    Else
                                '        If Not String.IsNullOrWhiteSpace(TempStartDateP3) And Not String.IsNullOrWhiteSpace(TempStartTimeP3) Then
                                '            NewStartDate = TempStartDateP3
                                '            NewStartTime = TempStartTimeP3
                                '        End If
                                '    End If

                                '    If Not String.IsNullOrWhiteSpace(TempFinishDateP2) And Not String.IsNullOrWhiteSpace(TempFinishTimeP2) Then

                                '        If Not String.IsNullOrWhiteSpace(TempStartDateP4) And Not String.IsNullOrWhiteSpace(TempStartTimeP4) Then
                                '            'kondisi buat P4/P5
                                '            If Convert.ToDateTime(TempStartDateP4 + " " + TempStartTimeP4) > Convert.ToDateTime(TempStartDateP2 + " " + TempStartTimeP2) Then
                                '                NewStartDate = TempFinishDateP4
                                '                NewStartTime = TempFinishTimeP4
                                '            End If
                                '        Else
                                '            'NewStartDate = TempFinishDateP2
                                '            'NewStartTime = TempFinishTimeP2
                                '            NewStartDate = DirectCast(gvData.Rows(i).FindControl("txtStartDateAdd"), TextBox).Text
                                '            NewStartTime = DirectCast(gvData.Rows(i).FindControl("txtStartTimeAdd"), TextBox).Text
                                '            'kasih kondisi jika P1 startDate > dari TempStartDate P3 maka date P1 tidak berubah
                                '            If Convert.ToDateTime(NewStartDate + " " + NewStartTime) > Convert.ToDateTime(TempFinishDateP2 + " " + TempFinishTimeP2) Then
                                '            Else
                                '                NewStartDate = TempFinishDateP2
                                '                NewStartTime = TempFinishTimeP2
                                '            End If

                                '        End If
                                '    End If


                                '    TempStartDateP4 = ""
                                '    TempStartTimeP4 = ""
                                'End If

                                NewStartDate = TempStartDateP3
                                NewStartTime = TempStartTimeP3

                                'hitung 30 menit u/ p3
                                Dim ReturnCalcutale As String = productionRepo.CalculateTimePPIC(ddlProcessAdd.Text, 0, 0, 0, NewStartDate, NewStartTime, "", "", "", False, "", "")

                                Dim arrCal As Array
                                Dim vTime As String
                                Dim vFinishTime As String
                                Dim vFinishDate As String

                                arrCal = ReturnCalcutale.Split("|")
                                If arrCal.Length > 0 Then
                                    vTime = arrCal(0).ToString()
                                    vFinishDate = arrCal(1).ToString()
                                    vFinishTime = arrCal(2).ToString()


                                    NewTotalTime = vTime

                                    NewFinishDate = vFinishDate
                                    NewFinishTime = vFinishTime
                                End If

                                TempStartDateP1 = NewFinishDate
                                TempStartTimeP1 = NewFinishTime
                            End If


                            Row = dt.NewRow

                            If Not String.IsNullOrEmpty(ddlProcessAdd.Text) Then

                                Dim lblNo As Label = DirectCast(gvData.Rows(i).FindControl("lblNo"), Label)
                                Dim lblPkTrProductionPlanId As Label = DirectCast(gvData.Rows(i).FindControl("lblPkTrProductionPlanId"), Label)
                                Dim lblProductionPlanCode As Label = DirectCast(gvData.Rows(i).FindControl("lblProductionPlanCode"), Label)
                                Dim txtCustomerAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtCustomerAdd"), TextBox)
                                Dim itemName As String
                                Dim itemCode As String

                                If ddlProcessAdd.Text = "P4" Or ddlProcessAdd.Text = "P5" Then
                                    itemName = ""
                                Else
                                    itemName = SelectedPlanText(DirectCast(gvData.Rows(i).FindControl("ddlProduct"), DropDownList))
                                    itemCode = If(itemName = "", "", ItemRepository.GetItemParentByItemName(itemName).ItemParentCode)
                                End If

                                Dim itemParent As MsItemParent = If(itemName = "", Nothing, ItemRepository.GetItemParentByItemCode(itemCode))
                                Dim itemCategory As New MsItemCategory
                                If (Not itemParent Is Nothing) Then
                                    itemCategory = ItemRepository.GetItemCategoryById(itemParent.Fk_MsItemCategory)
                                End If

                                Dim StockSO As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockSO"), Label).Text
                                Dim StockWH As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockWH"), Label).Text
                                Dim StockWP As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockWP"), Label).Text

                                Dim materialCode As String = DirectCast(gvData.Rows(i).FindControl("ddlMaterial"), DropDownList).SelectedValue
                                Dim materialName As String = SelectedPlanText(DirectCast(gvData.Rows(i).FindControl("ddlMaterial"), DropDownList))
                                Dim materialGrade As String = DirectCast(gvData.Rows(i).FindControl("lblGradeAdd"), Label).Text

                                Dim soNo As String = IIf(DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox).Text = "", Session("txtSalesOrderP4"), DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox).Text)
                                Dim pkSoId As Integer = If(soNo = "", 0, SalesOrderRepository.GetSalesOrderHeaderBySOCode(soNo).PK_TrSalesOrderHeader)

                                Dim soDetail As TrSalesOrderDetail = If(pkSoId = 0, Nothing, SalesOrderRepository.GetSalesOrderDetailById(pkSoId))
                                Dim msUom As MsUom = If(soDetail Is Nothing, Nothing, UomRepository.GetMsUomById(soDetail.Fk_MsUOM))

                                Dim hfToolingIdMale As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfToolingIdMale"), HiddenField)
                                Dim toolingMale As String = DirectCast(gvData.Rows(i).FindControl("txtMaleAdd"), TextBox).Text

                                Dim hfToolingIdFemale As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfToolingIdFemale"), HiddenField)
                                Dim toolingFemale As String = DirectCast(gvData.Rows(i).FindControl("txtFemaleAdd"), TextBox).Text


                                Dim mc As String = DirectCast(gvData.Rows(i).FindControl("txtMcAdd"), TextBox).Text
                                Dim hfMCId As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfMCId"), HiddenField)
                                Dim machine As MsMachineChamber = If(mc = "", New MsMachineChamber, MsMachineRepository.GetMachineByCode(mc))
                                Dim machineId As Long = If(mc = "", 0, machine.Pk_MsMachineChamber)

                                Dim hfChamberId As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfChamberId"), HiddenField)
                                Dim sChamber As String = machine.Fk_MsChamber.ToString
                                Dim txtSChamberAdd As String = DirectCast(gvData.Rows(i).FindControl("txtSChamberAdd"), TextBox).Text


                                Dim startDate As DateTime = CType(NewStartDate, DateTime)
                                Dim startTime As DateTime = CType(NewStartTime, DateTime)
                                Dim prodStartDate As DateTime = New DateTime(startDate.Year, startDate.Month, startDate.Day, startTime.Hour,
                                                                             startTime.Minute, startTime.Second)

                                Dim finishDate As DateTime = CType(NewFinishDate, DateTime)
                                Dim finishTime As DateTime = CType(NewFinishTime, DateTime)
                                Dim prodFinishDate As DateTime = New DateTime(finishDate.Year, finishDate.Month, finishDate.Day,
                                                                              finishTime.Hour, finishTime.Minute, finishTime.Second)

                                If ddeliveryDate = "" Then
                                    ddeliveryDate = "1900-01-01"
                                End If

                                Dim deliveryDate As DateTime = CType(ddeliveryDate, DateTime)

                                Dim remarks As String = DirectCast(gvData.Rows(i).FindControl("txtRemarkAdd"), TextBox).Text

                                If Not String.IsNullOrWhiteSpace(lblPkTrProductionPlanId.Text) Then
                                    Row(0) = Convert.ToInt64(lblPkTrProductionPlanId.Text)
                                End If
                                Row(1) = lblProductionPlanCode.Text
                                Row(2) = ddlProcessAdd.Text
                                Row(3) = txtSalesOrderNoAdd.Text
                                Row(4) = txtCustomerAdd.Text

                                Row(5) = itemCode
                                Row(6) = itemName
                                Row(7) = materialCode
                                Row(8) = materialName
                                Row(9) = materialGrade

                                Row(10) = qty

                                If (Not msUom Is Nothing) Then
                                    If msUom.pk_MsUoM > 0 Then
                                        Row(11) = msUom.UoMName
                                    End If
                                Else
                                    Row(11) = 0
                                End If

                                Row(12) = toolingMale 'toolingMale.ToolingName
                                Row(13) = toolingFemale ' toolingFemale.ToolingName
                                Row(14) = txtSChamberAdd
                                Row(15) = mc

                                Row(16) = cav
                                Row(17) = ct
                                Row(18) = prodStartDate
                                Row(19) = startDate.ToString("dd-MMM-yyyy")
                                Row(20) = startTime.ToString("HH:mm:ss")

                                Row(21) = prodFinishDate
                                Row(22) = finishDate.ToString("dd-MMM-yyyy")
                                Row(23) = finishTime.ToString("HH:mm:ss")
                                Row(24) = NewTotalTime
                                Row(25) = deliveryDate.ToString("dd-MMM-yyyy")

                                Row(26) = remarks

                                If ddlProcessAdd.Text = "P2" Then
                                    Row(27) = If(StockSO = "", 0, StockSO)  'TODO: sepertinya Qty + 10% Qty SO
                                    Row(28) = If(StockWH = "", 0, StockWH)
                                    Row(29) = If(StockWP = "", 0, StockWP)
                                Else
                                    Row(27) = 0
                                    Row(28) = 0
                                    Row(29) = 0
                                End If
                                Row(30) = Convert.ToInt64(lblNo.Text)
                                Row(31) = txtWO.Text
                                Row(32) = hfToolingIdMale.Value
                                Row(33) = hfToolingIdFemale.Value
                                Row(34) = hfChamberId.Value

                                dt.Rows.Add(Row)

                                If isP3 Then
                                    isP3 = False
                                End If

                                If isP4 Then
                                    '1. Buat Flag P4
                                    '2. Tampung MC, Time P4
                                    '3. Cari WO berdasarkan Time P4, jika tidak ada maka WO = ''
                                    'Pada saat P4/P5 input finish date maka action textchange selipkan WO yang paling dekat dengan jam P4/P5.

                                    For Each rows In dt.Rows
                                        Dim process As String = rows("ProductionPlanProcess").ToString()

                                        Dim machineCode As String = rows("MC").ToString()
                                        If MCP4 = machineCode Then
                                            Dim StartDateAdd As String = rows("StartDate").ToString()
                                            Dim StartTimeAdd As String = rows("StartTime").ToString()
                                            Dim FinishDateAdd As String = rows("FinishDate").ToString()
                                            Dim FinishTimeAdd As String = rows("FinishTime").ToString()
                                            Dim WO_ As String = rows("WorkOrderCode").ToString()

                                            If Convert.ToDateTime(UpdStartDateP4 + " " + UpdStartTimeP4) > Convert.ToDateTime(StartDateAdd + " " + StartTimeAdd) AndAlso Convert.ToDateTime(UpdStartDateP4 + " " + UpdStartTimeP4) < Convert.ToDateTime(FinishDateAdd + " " + FinishTimeAdd) Then
                                                ' Update WO to P4
                                                Dim myRowP4() As DataRow
                                                myRowP4 = dt.Select("Pk_TrProductionPlan = '" + lblPkTrProductionPlanId.Text + "'")
                                                If myRowP4.Length > 0 Then
                                                    myRowP4(0)("WorkOrderCode") = WO_
                                                End If
                                            Else
                                                ' Update WO to P4
                                                Dim myRowP4() As DataRow
                                                myRowP4 = dt.Select("Pk_TrProductionPlan = '" + lblPkTrProductionPlanId.Text + "'")
                                                If myRowP4.Length > 0 Then
                                                    myRowP4(0)("WorkOrderCode") = ""
                                                End If
                                            End If

                                        End If
                                    Next

                                    isP4 = False
                                End If
                            End If

                            LastMC = mcx
                            LastWO = txtWO.Text
                            lastSONo = txtSalesOrderNoAdd.Text
                        End If
                    Next
                Next
            End If

            dt.DefaultView.Sort = "MC ASC, ProdPlanStartDateTime ASC, WorkOrderCode ASC"
            ViewState("dt") = dt
            ViewState("dtGrid") = dt
            gvData.DataSource = Nothing
            gvData.DataBind()
            gvData.DataSource = dt
            gvData.DataBind()

            RefreshTemp()
            ' btnSave.Enabled = True
        Catch ex As Exception
            MessageError(Me, "Error", ex.Message)
            ApplicationLogger.Error("btnPush_Click", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
            ErrMessagePlan(ex.Message)
        End Try
    End Sub

    Private Sub OrderForSplit()
        Dim errorMsg As String = ""
        Try

            ' optimasi : memajukan jadwal / pull
            Dim Row As DataRow
            Dim dt As DataTable = New DataTable
            dt.Columns.Add("Pk_TrProductionPlan", GetType(Int64))
            dt.Columns.Add("ProductionPlanCode", GetType(String))
            dt.Columns.Add("ProductionPlanProcess", GetType(String))
            dt.Columns.Add("SalesOrderCode", GetType(String))
            dt.Columns.Add("Customer", GetType(String))

            dt.Columns.Add("ItemCode", GetType(String))
            dt.Columns.Add("ItemName", GetType(String))
            dt.Columns.Add("MaterialCode", GetType(String))
            dt.Columns.Add("MaterialName", GetType(String))
            dt.Columns.Add("Grade", GetType(String))
            dt.Columns.Add("Quantity", GetType(String))

            dt.Columns.Add("Unit", GetType(String))
            dt.Columns.Add("ToolingMale", GetType(String))
            dt.Columns.Add("ToolingFemale", GetType(String))
            dt.Columns.Add("ChamberCode", GetType(String))
            dt.Columns.Add("MC", GetType(String))

            dt.Columns.Add("Cavity", GetType(String))
            dt.Columns.Add("CycleTime", GetType(String))
            dt.Columns.Add("ProdPlanStartDateTime", GetType(DateTime))
            dt.Columns.Add("StartDate", GetType(String))
            dt.Columns.Add("StartTime", GetType(String))

            dt.Columns.Add("ProdPlanFinishDateTime", GetType(DateTime))
            dt.Columns.Add("FinishDate", GetType(String))
            dt.Columns.Add("FinishTime", GetType(String))
            dt.Columns.Add("TotalTime", GetType(String))
            dt.Columns.Add("DeliveryDate", GetType(String))


            dt.Columns.Add("Remarks", GetType(String))
            dt.Columns.Add("StockSO", GetType(String))
            dt.Columns.Add("StockWH", GetType(String))
            dt.Columns.Add("StockWP", GetType(String))
            dt.Columns.Add("No", GetType(Int64))
            dt.Columns.Add("WorkOrderCode", GetType(String))

            dt.Columns.Add("Fk_MsMaleTooling", GetType(String))
            dt.Columns.Add("Fk_MsFemaleTooling", GetType(String))
            dt.Columns.Add("Fk_MsSteamChamber", GetType(String))

            'tampung finish time  
            Dim txtStartDateAdd As String
            Dim txtStartTimeAdd As String
            Dim txtFinishDateAdd As String
            Dim txtFinishTimeAdd As String

            'tampung NoSO
            Dim lastSONo As String
            Dim NewStartDate As String = ""
            Dim NewStartTime As String = ""
            Dim NewFinishDate As String = ""
            Dim NewFinishTime As String = ""

            Dim TempStartDateP1 As String = ""
            Dim TempStartTimeP1 As String = ""
            Dim TempFinishDateP1 As String = ""
            Dim TempFinishTimeP1 As String = ""

            Dim TempStartDateP2 As String = ""
            Dim TempStartTimeP2 As String = ""
            Dim TempFinishDateP2 As String = ""
            Dim TempFinishTimeP2 As String = ""

            Dim TempStartDateP3 As String = ""
            Dim TempStartTimeP3 As String = ""
            Dim TempFinishDateP3 As String = ""
            Dim TempFinishTimeP3 As String = ""

            Dim TempStartDateP4 As String = ""
            Dim TempStartTimeP4 As String = ""
            Dim TempFinishDateP4 As String = ""
            Dim TempFinishTimeP4 As String = ""
            Dim isP3 As Boolean = False
            Dim isWONull As Boolean = False
            Dim isSplit As Boolean = False

            Dim ArrayTotalTime As Array
            Dim vshours As Integer
            Dim vsmunite As Integer
            Dim vsseconds As Integer
            Dim TS As New TimeSpan()
            Dim todateTime As DateTime
            Dim LastWO As String = ""
            Dim TempWO As String = ""

            'ambil nomor WO dahulu yg start timenya lbh awal, lalu loop per nomor Mesin
            'Grouping WO dahulu by Mesin
            Dim Row_ As DataRow
            Dim DTMC As New DataTable
            DTMC.Columns.Add("WO", GetType(String))
            DTMC.Columns.Add("ProdPlanStartDateTime", GetType(DateTime))
            For a As Integer = 0 To gvData.Rows.Count - 1
                Dim WO_ As String = DirectCast(gvData.Rows(a).FindControl("txtWO"), TextBox).Text
                Dim Proses_ As DropDownList = DirectCast(gvData.Rows(a).FindControl("ddlProcessAdd"), DropDownList)
                Dim StartDate_ As String = DirectCast(gvData.Rows(a).FindControl("txtStartDateAdd"), TextBox).Text
                Dim StartTime_ As String = DirectCast(gvData.Rows(a).FindControl("txtStartTimeAdd"), TextBox).Text

                If Proses_.Text = "P1" Then
                    Row_ = DTMC.NewRow
                    Row_(0) = WO_
                    Row_(1) = Convert.ToDateTime(StartDate_ + " " + StartTime_)

                    Dim foundRow() As DataRow
                    foundRow = DTMC.Select("WO='" + WO_ + "'")

                    If foundRow.Length = 0 Then
                        DTMC.Rows.Add(Row_)
                    End If
                End If

                'masukan ke Datatable jika ada WO yg kosong, karena indikasi penambahan baru P2
                If String.IsNullOrWhiteSpace(WO_) Then
                    Row_ = DTMC.NewRow
                    Row_(0) = WO_
                    Row_(1) = Convert.ToDateTime(StartDate_ + " " + StartTime_)

                    Dim foundRow() As DataRow
                    foundRow = DTMC.Select("WO='" + WO_ + "'")

                    If foundRow.Length = 0 Then
                        DTMC.Rows.Add(Row_)
                    End If
                End If
            Next

            DTMC.DefaultView.Sort = "ProdPlanStartDateTime ASC"
            DTMC = DTMC.DefaultView.ToTable()

            For Each dr As DataRow In DTMC.Rows

                For i As Integer = 0 To gvData.Rows.Count - 1
                    Dim NewTotalTime As String = DirectCast(gvData.Rows(i).FindControl("txtTotalTimeAdd"), TextBox).Text
                    Dim txtSalesOrderNoAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox)
                    Dim ddlProcessAdd As DropDownList = DirectCast(gvData.Rows(i).FindControl("ddlProcessAdd"), DropDownList)
                    Dim cav As String = DirectCast(gvData.Rows(i).FindControl("txtCavAdd"), TextBox).Text
                    Dim ct As String = DirectCast(gvData.Rows(i).FindControl("txtCtAdd"), TextBox).Text
                    Dim qtyadd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtQtyAdd"), TextBox)
                    Dim qty As Integer = If(qtyadd.Text = "", 0, CType(qtyadd.Text, Integer))
                    Dim QtySO As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockSO"), Label).Text
                    Dim QtyWO As String = DirectCast(gvData.Rows(i).FindControl("lblQty"), Label).Text
                    Dim ddeliveryDate As String = DirectCast(gvData.Rows(i).FindControl("txtDeliveryDateAdd"), TextBox).Text
                    Dim mcx As String = DirectCast(gvData.Rows(i).FindControl("txtMcAdd"), TextBox).Text
                    Dim txtWO As TextBox = DirectCast(gvData.Rows(i).FindControl("txtWO"), TextBox)

                    Dim Wox As String = dr("WO").ToString

                    If Wox = txtWO.Text Then
                        If i > 0 Then
                            ' Start time dan finish time untuk P4 dan P5 tidak bisa berubah
                            If ddlProcessAdd.Text = "P4" Or ddlProcessAdd.Text = "P5" Then
                                txtStartDateAdd = DirectCast(gvData.Rows(i).FindControl("txtStartDateAdd"), TextBox).Text
                                txtStartTimeAdd = DirectCast(gvData.Rows(i).FindControl("txtStartTimeAdd"), TextBox).Text
                                txtFinishDateAdd = DirectCast(gvData.Rows(i).FindControl("txtFinishDateAdd"), TextBox).Text
                                txtFinishTimeAdd = DirectCast(gvData.Rows(i).FindControl("txtFinishTimeAdd"), TextBox).Text
                            Else
                                If LastWO <> txtWO.Text Then
                                    txtStartDateAdd = DirectCast(gvData.Rows(i).FindControl("txtStartDateAdd"), TextBox).Text
                                    txtStartTimeAdd = DirectCast(gvData.Rows(i).FindControl("txtStartTimeAdd"), TextBox).Text
                                    txtFinishDateAdd = DirectCast(gvData.Rows(i).FindControl("txtFinishDateAdd"), TextBox).Text
                                    txtFinishTimeAdd = DirectCast(gvData.Rows(i).FindControl("txtFinishTimeAdd"), TextBox).Text
                                Else

                                    txtStartDateAdd = DirectCast(gvData.Rows(i - 1).FindControl("txtStartDateAdd"), TextBox).Text
                                    txtStartTimeAdd = DirectCast(gvData.Rows(i - 1).FindControl("txtStartTimeAdd"), TextBox).Text
                                    txtFinishDateAdd = DirectCast(gvData.Rows(i - 1).FindControl("txtFinishDateAdd"), TextBox).Text
                                    txtFinishTimeAdd = DirectCast(gvData.Rows(i - 1).FindControl("txtFinishTimeAdd"), TextBox).Text
                                End If
                            End If
                        Else

                            txtStartDateAdd = DirectCast(gvData.Rows(i).FindControl("txtStartDateAdd"), TextBox).Text
                            txtStartTimeAdd = DirectCast(gvData.Rows(i).FindControl("txtStartTimeAdd"), TextBox).Text
                            txtFinishDateAdd = DirectCast(gvData.Rows(i).FindControl("txtFinishDateAdd"), TextBox).Text
                            txtFinishTimeAdd = DirectCast(gvData.Rows(i).FindControl("txtFinishTimeAdd"), TextBox).Text
                        End If

                        NewStartDate = txtStartDateAdd
                        NewStartTime = txtStartTimeAdd

                        Dim productionRepo As New ProductionPlanRepository

                        'Optimize P1
                        If ddlProcessAdd.Text = "P1" Then
                            TempWO = ""
                            If LastWO = txtWO.Text Then
                                If Not String.IsNullOrWhiteSpace(TempStartDateP1) And Not String.IsNullOrWhiteSpace(TempStartTimeP1) Then
                                    NewStartDate = TempStartDateP1
                                    NewStartTime = TempStartTimeP1
                                End If
                            End If

                            btnCheckConflicted.Enabled = True

                            ArrayTotalTime = NewTotalTime.Split(":")
                            vshours = ArrayTotalTime(0)
                            vsmunite = ArrayTotalTime(1)
                            vsseconds = ArrayTotalTime(2)

                            TS = New TimeSpan(0, vshours, vsmunite, vsseconds)

                            todateTime = Convert.ToDateTime(NewStartDate + " " + NewStartTime)
                            NewFinishDate = todateTime.Add(TS).ToString("dd-MMM-yyyy")
                            NewFinishTime = todateTime.Add(TS).ToString("HH:mm:ss")

                            TempStartDateP2 = NewFinishDate
                            TempStartTimeP2 = NewFinishTime
                            TempWO = txtWO.Text

                            TempStartDateP3 = ""
                            TempStartTimeP3 = ""
                        End If

                        'Optimaze P2
                        If ddlProcessAdd.Text = "P2" Then

                            Dim vFinishDate As String = ""
                            Dim vFinishTime As String = ""

                            Dim myRowP2() As DataRow
                            Dim myRowP3() As DataRow
                            Dim FinishDate_ As String = ""
                            Dim FinishTime_ As String = ""

                            Dim ArrOldTotalTimeP2 As Array
                            Dim vFSechond As String = ""
                            Dim vFMunite As String = ""
                            Dim vHours As String = ""
                            Dim FHours As Integer = 0
                            Dim FMunite As Integer = 0
                            Dim FSechond As Integer = 0
                            Dim TSP2 As New TimeSpan()

                            If Not String.IsNullOrEmpty(TempStartDateP2) And Not String.IsNullOrEmpty(TempStartTimeP2) Then
                                NewStartDate = TempStartDateP2
                                NewStartTime = TempStartTimeP2
                                If Convert.ToDateTime(TempStartDateP2 + " " + TempStartTimeP2) > Convert.ToDateTime(NewStartDate + " " + NewStartTime) Then
                                    NewStartDate = TempStartDateP2
                                    NewStartTime = TempStartTimeP2
                                End If

                            End If
                            If String.IsNullOrEmpty(txtWO.Text) Then
                                isWONull = True
                                Dim rowsWO As DataRow() = dt.Select("ProductionPlanProcess = 'P1' AND SalesOrderCode = '" + txtSalesOrderNoAdd.Text + "' AND MC = '" + mcx + "'") ' dt.Select("#" + txtStartDateAdd + " " + txtStartTimeAdd + "# >= ProdPlanStartDateTime AND ProdPlanFinishDateTime <= #" + txtFinishDateAdd + " " + txtFinishTimeAdd + "#")

                                If rowsWO.Count > 0 Then
                                    txtWO.Text = rowsWO(0)("WorkOrderCode")
                                    NewStartDate = rowsWO(0)("FinishDate")
                                    NewStartTime = rowsWO(0)("FinishTime")

                                    ArrOldTotalTimeP2 = NewTotalTime.Split(":")
                                    Dim pHours As Integer = ArrOldTotalTimeP2(0)
                                    Dim pMunite As Integer = ArrOldTotalTimeP2(1)
                                    Dim pSeconds As Integer = ArrOldTotalTimeP2(2)
                                    TSP2 = New TimeSpan(0, pHours, pMunite, pSeconds)


                                    Dim vstartdatetime As DateTime = Date.Parse(NewStartDate + " " + NewStartTime)

                                    vFinishTime = vstartdatetime.Add(TSP2).ToString("HH:mm:ss")
                                    FHours = Int16.Parse(vFinishTime.Substring(0, 2))
                                    FMunite = Int16.Parse(vFinishTime.Substring(3, 2))
                                    FSechond = Int16.Parse(vFinishTime.Substring(6, 2))

                                    vFSechond = IIf(FSechond.ToString.Length = 1, "0" + FSechond.ToString, FSechond)
                                    vFMunite = IIf(FMunite.ToString.Length = 1, "0" + FMunite.ToString, FMunite)
                                    vHours = IIf(FHours.ToString.Length = 1, "0" + FHours.ToString, FHours)

                                    NewFinishDate = vstartdatetime.Add(TSP2).ToString("dd-MMM-yyyy")
                                    NewFinishTime = IIf(Len(FHours.ToString()) = 1, "0" & FHours.ToString(), FHours.ToString()) & ":" & vFMunite.ToString() & ":" & vFSechond.ToString()

                                    isP3 = True
                                End If
                            End If

                            If Not String.IsNullOrWhiteSpace(TempStartDateP3) Or Not String.IsNullOrWhiteSpace(TempStartTimeP3) Then

                                'jika StartDateTime last P2 ada yg lebih besar dari StartDateTime P3 maka StartDateTime P3 akan maju berdasarkan SO/WO
                                'ambil FinishTime dari P2 yang SO sama dengan SO new add row

                                myRowP2 = dt.Select("ProductionPlanProcess = 'P2' and SalesOrderCode = '" + txtSalesOrderNoAdd.Text + "'")
                                If myRowP2.Length > 0 Then
                                    FinishDate_ = dt.Compute("MAX(FinishDate)", "ProductionPlanProcess = 'P2' AND SalesOrderCode = '" + txtSalesOrderNoAdd.Text + "'")
                                    FinishTime_ = dt.Compute("MAX(FinishTime)", "ProductionPlanProcess = 'P2' AND SalesOrderCode = '" + txtSalesOrderNoAdd.Text + "'")

                                    myRowP3 = dt.Select("ProductionPlanProcess = 'P3' and SalesOrderCode = '" + txtSalesOrderNoAdd.Text + "'")
                                    If myRowP3.Length > 0 Then
                                        TempStartDateP2 = dt.Compute("MAX(StartDate)", "ProductionPlanProcess = 'P3' AND SalesOrderCode = '" + txtSalesOrderNoAdd.Text + "'")
                                        TempStartTimeP2 = dt.Compute("MAX(StartTime)", "ProductionPlanProcess = 'P3' AND SalesOrderCode = '" + txtSalesOrderNoAdd.Text + "'")
                                    End If

                                    txtWO.Text = myRowP2(0)("WorkOrderCode")
                                End If

                                If Convert.ToDateTime(txtStartDateAdd + " " + txtStartTimeAdd) > Convert.ToDateTime(TempStartDateP2 + " " + TempStartTimeP2) Then

                                    isP3 = True
                                    NewStartDate = FinishDate_
                                    NewStartTime = FinishTime_

                                    'ambil total time dari p2 lalu tambahkan ke startdatetime

                                    ArrOldTotalTimeP2 = NewTotalTime.Split(":")
                                    Dim pHours As Integer = ArrOldTotalTimeP2(0)
                                    Dim pMunite As Integer = ArrOldTotalTimeP2(1)
                                    Dim pSeconds As Integer = ArrOldTotalTimeP2(2)
                                    TSP2 = New TimeSpan(0, pHours, pMunite, pSeconds)


                                    Dim vstartdatetime As DateTime = Date.Parse(NewStartDate + " " + NewStartTime)

                                    vFinishTime = vstartdatetime.Add(TSP2).ToString("HH:mm:ss")
                                    FHours = Int16.Parse(vFinishTime.Substring(0, 2))
                                    FMunite = Int16.Parse(vFinishTime.Substring(3, 2))
                                    FSechond = Int16.Parse(vFinishTime.Substring(6, 2))

                                    vFSechond = IIf(FSechond.ToString.Length = 1, "0" + FSechond.ToString, FSechond)
                                    vFMunite = IIf(FMunite.ToString.Length = 1, "0" + FMunite.ToString, FMunite)
                                    vHours = IIf(FHours.ToString.Length = 1, "0" + FHours.ToString, FHours)

                                    NewFinishDate = vstartdatetime.Add(TSP2).ToString("dd-MMM-yyyy")
                                    NewFinishTime = IIf(Len(FHours.ToString()) = 1, "0" & FHours.ToString(), FHours.ToString()) & ":" & vFMunite.ToString() & ":" & vFSechond.ToString()

                                End If
                                TempFinishDateP2 = NewFinishDate
                                TempFinishTimeP2 = NewFinishTime
                                TempStartDateP2 = NewFinishDate
                                TempStartTimeP2 = NewFinishTime

                                TempStartDateP3 = NewFinishDate
                                TempStartTimeP3 = NewFinishTime
                            Else

                                If Not String.IsNullOrWhiteSpace(TempStartDateP2) Or Not String.IsNullOrWhiteSpace(TempStartTimeP2) Then
                                    NewStartDate = TempStartDateP2
                                    NewStartTime = TempStartTimeP2

                                    'ambil total time dari p2 lalu tambahkan ke startdatetime
                                    ArrOldTotalTimeP2 = NewTotalTime.Split(":")
                                    Dim pHours As Integer = ArrOldTotalTimeP2(0)
                                    Dim pMunite As Integer = ArrOldTotalTimeP2(1)
                                    Dim pSeconds As Integer = ArrOldTotalTimeP2(2)
                                    TSP2 = New TimeSpan(0, pHours, pMunite, pSeconds)


                                    Dim vstartdatetime As DateTime = Date.Parse(NewStartDate + " " + NewStartTime)

                                    vFinishTime = vstartdatetime.Add(TSP2).ToString("HH:mm:ss")
                                    FHours = Int16.Parse(vFinishTime.Substring(0, 2))
                                    FMunite = Int16.Parse(vFinishTime.Substring(3, 2))
                                    FSechond = Int16.Parse(vFinishTime.Substring(6, 2))

                                    vFSechond = IIf(FSechond.ToString.Length = 1, "0" + FSechond.ToString, FSechond)
                                    vFMunite = IIf(FMunite.ToString.Length = 1, "0" + FMunite.ToString, FMunite)
                                    vHours = IIf(FHours.ToString.Length = 1, "0" + FHours.ToString, FHours)

                                    NewFinishDate = vstartdatetime.Add(TSP2).ToString("dd-MMM-yyyy")
                                    NewFinishTime = IIf(Len(FHours.ToString()) = 1, "0" & FHours.ToString(), FHours.ToString()) & ":" & vFMunite.ToString() & ":" & vFSechond.ToString()
                                    isP3 = True
                                End If

                                TempStartDateP3 = NewFinishDate
                                TempStartTimeP3 = NewFinishTime
                                TempStartDateP2 = TempStartDateP3
                                TempStartTimeP2 = TempStartTimeP3

                            End If

                        End If

                        If ddlProcessAdd.Text = "P4" Or ddlProcessAdd.Text = "P5" Then
                            TempStartDateP4 = txtStartDateAdd
                            TempStartTimeP4 = txtStartTimeAdd

                            TempFinishDateP4 = txtFinishDateAdd
                            TempFinishTimeP4 = txtFinishTimeAdd

                            TempStartDateP2 = TempFinishDateP4
                            TempStartTimeP2 = TempFinishTimeP4

                            NewFinishDate = txtFinishDateAdd
                            NewFinishTime = txtFinishTimeAdd

                            TempStartDateP3 = ""
                            TempStartTimeP3 = ""
                            isSplit = True
                        End If

                        'Optimaze P3
                        If ddlProcessAdd.Text = "P3" Then

                            'jika FinishTime P2 < StartTime P4 maka StartTime P3 = FinishTime P2
                            If LastWO = txtWO.Text Then

                                If Not String.IsNullOrWhiteSpace(TempStartDateP4) And Not String.IsNullOrWhiteSpace(TempStartTimeP4) Then

                                    If Convert.ToDateTime(TempStartDateP4 + " " + TempStartTimeP4) > Convert.ToDateTime(TempStartDateP3 + " " + TempStartTimeP3) Then
                                        NewStartDate = TempStartDateP3
                                        NewStartTime = TempStartTimeP3

                                    Else
                                        NewStartDate = TempStartDateP3
                                        NewStartTime = TempStartTimeP3
                                    End If
                                Else
                                    If Not String.IsNullOrWhiteSpace(TempStartDateP3) And Not String.IsNullOrWhiteSpace(TempStartTimeP3) Then
                                        NewStartDate = TempStartDateP3
                                        NewStartTime = TempStartTimeP3
                                    End If
                                End If

                            End If
                            'hitung 30 menit u/ p3
                            Dim ReturnCalcutale As String = productionRepo.CalculateTimePPIC(ddlProcessAdd.Text, 0, 0, 0, NewStartDate, NewStartTime, "", "", "", False, "", "")

                            Dim arrCal As Array
                            Dim vTime As String
                            Dim vFinishTime As String
                            Dim vFinishDate As String

                            arrCal = ReturnCalcutale.Split("|")
                            If arrCal.Length > 0 Then
                                vTime = arrCal(0).ToString()
                                vFinishDate = arrCal(1).ToString()
                                vFinishTime = arrCal(2).ToString()


                                NewTotalTime = vTime

                                NewFinishDate = vFinishDate
                                NewFinishTime = vFinishTime
                            End If

                            TempStartDateP1 = NewFinishDate
                            TempStartTimeP1 = NewFinishTime
                        End If


                        Row = dt.NewRow

                        If Not String.IsNullOrEmpty(ddlProcessAdd.Text) Then

                            Dim lblNo As Label = DirectCast(gvData.Rows(i).FindControl("lblNo"), Label)
                            Dim lblPkTrProductionPlanId As Label = DirectCast(gvData.Rows(i).FindControl("lblPkTrProductionPlanId"), Label)
                            Dim lblProductionPlanCode As Label = DirectCast(gvData.Rows(i).FindControl("lblProductionPlanCode"), Label)
                            Dim txtCustomerAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtCustomerAdd"), TextBox)
                            Dim itemName As String
                            Dim itemCode As String

                            If ddlProcessAdd.Text = "P4" Or ddlProcessAdd.Text = "P5" Then
                                itemName = ""
                            Else
                                itemName = SelectedPlanText(DirectCast(gvData.Rows(i).FindControl("ddlProduct"), DropDownList))
                                itemCode = If(itemName = "", "", ItemRepository.GetItemParentByItemName(itemName).ItemParentCode)
                            End If

                            Dim itemParent As MsItemParent = If(itemName = "", Nothing, ItemRepository.GetItemParentByItemCode(itemCode))
                            Dim itemCategory As New MsItemCategory
                            If (Not itemParent Is Nothing) Then
                                itemCategory = ItemRepository.GetItemCategoryById(itemParent.Fk_MsItemCategory)
                            End If

                            Dim StockSO As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockSO"), Label).Text
                            Dim StockWH As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockWH"), Label).Text
                            Dim StockWP As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockWP"), Label).Text

                            Dim materialCode As String = DirectCast(gvData.Rows(i).FindControl("ddlMaterial"), DropDownList).SelectedValue
                            Dim materialName As String = SelectedPlanText(DirectCast(gvData.Rows(i).FindControl("ddlMaterial"), DropDownList))
                            Dim materialGrade As String = DirectCast(gvData.Rows(i).FindControl("lblGradeAdd"), Label).Text

                            Dim soNo As String = IIf(DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox).Text = "", Session("txtSalesOrderP4"), DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox).Text)
                            Dim pkSoId As Integer = If(soNo = "", 0, SalesOrderRepository.GetSalesOrderHeaderBySOCode(soNo).PK_TrSalesOrderHeader)

                            Dim soDetail As TrSalesOrderDetail = If(pkSoId = 0, Nothing, SalesOrderRepository.GetSalesOrderDetailById(pkSoId))
                            Dim msUom As MsUom = If(soDetail Is Nothing, Nothing, UomRepository.GetMsUomById(soDetail.Fk_MsUOM))

                            Dim hfToolingIdMale As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfToolingIdMale"), HiddenField)
                            Dim toolingMale As String = DirectCast(gvData.Rows(i).FindControl("txtMaleAdd"), TextBox).Text

                            Dim hfToolingIdFemale As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfToolingIdFemale"), HiddenField)
                            Dim toolingFemale As String = DirectCast(gvData.Rows(i).FindControl("txtFemaleAdd"), TextBox).Text


                            Dim mc As String = DirectCast(gvData.Rows(i).FindControl("txtMcAdd"), TextBox).Text
                            Dim hfMCId As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfMCId"), HiddenField)
                            Dim machine As MsMachineChamber = If(mc = "", New MsMachineChamber, MsMachineRepository.GetMachineByCode(mc))
                            Dim machineId As Long = If(mc = "", 0, machine.Pk_MsMachineChamber)

                            Dim hfChamberId As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfChamberId"), HiddenField)
                            Dim sChamber As String = machine.Fk_MsChamber.ToString
                            Dim txtSChamberAdd As String = DirectCast(gvData.Rows(i).FindControl("txtSChamberAdd"), TextBox).Text


                            Dim startDate As DateTime = CType(NewStartDate, DateTime)
                            Dim startTime As DateTime = CType(NewStartTime, DateTime)
                            Dim prodStartDate As DateTime = New DateTime(startDate.Year, startDate.Month, startDate.Day, startTime.Hour,
                                                                         startTime.Minute, startTime.Second)

                            Dim finishDate As DateTime = CType(NewFinishDate, DateTime)
                            Dim finishTime As DateTime = CType(NewFinishTime, DateTime)
                            Dim prodFinishDate As DateTime = New DateTime(finishDate.Year, finishDate.Month, finishDate.Day,
                                                                          finishTime.Hour, finishTime.Minute, finishTime.Second)

                            If ddeliveryDate = "" Then
                                ddeliveryDate = "1900-01-01"
                            End If

                            Dim deliveryDate As DateTime = CType(ddeliveryDate, DateTime)

                            Dim remarks As String = DirectCast(gvData.Rows(i).FindControl("txtRemarkAdd"), TextBox).Text

                            If Not String.IsNullOrWhiteSpace(lblPkTrProductionPlanId.Text) Then
                                Row(0) = Convert.ToInt64(lblPkTrProductionPlanId.Text)
                            End If
                            Row(1) = lblProductionPlanCode.Text
                            Row(2) = ddlProcessAdd.Text
                            Row(3) = txtSalesOrderNoAdd.Text
                            Row(4) = txtCustomerAdd.Text

                            Row(5) = itemCode
                            Row(6) = itemName
                            Row(7) = materialCode
                            Row(8) = materialName
                            Row(9) = materialGrade

                            Row(10) = qty

                            If (Not msUom Is Nothing) Then
                                If msUom.pk_MsUoM > 0 Then
                                    Row(11) = msUom.UoMName
                                End If
                            Else
                                Row(11) = 0
                            End If

                            Row(12) = toolingMale 'toolingMale.ToolingName
                            Row(13) = toolingFemale ' toolingFemale.ToolingName
                            Row(14) = txtSChamberAdd
                            Row(15) = mc

                            Row(16) = cav
                            Row(17) = ct
                            Row(18) = prodStartDate
                            Row(19) = startDate.ToString("dd-MMM-yyyy")
                            Row(20) = startTime.ToString("HH:mm:ss")

                            Row(21) = prodFinishDate
                            Row(22) = finishDate.ToString("dd-MMM-yyyy")
                            Row(23) = finishTime.ToString("HH:mm:ss")
                            Row(24) = NewTotalTime
                            Row(25) = deliveryDate.ToString("dd-MMM-yyyy")

                            Row(26) = remarks

                            If ddlProcessAdd.Text = "P2" Then
                                Row(27) = If(StockSO = "", 0, StockSO)  'TODO: sepertinya Qty + 10% Qty SO
                                Row(28) = If(StockWH = "", 0, StockWH)
                                Row(29) = If(StockWP = "", 0, StockWP)
                            Else
                                Row(27) = 0
                                Row(28) = 0
                                Row(29) = 0
                            End If
                            Row(30) = Convert.ToInt64(lblNo.Text)
                            Row(31) = txtWO.Text
                            Row(32) = hfToolingIdMale.Value
                            Row(33) = hfToolingIdFemale.Value
                            Row(34) = hfChamberId.Value

                            dt.Rows.Add(Row)

                            If isP3 Then
                                'update P3    
                                Dim myRow_() As DataRow
                                myRow_ = dt.Select("ProductionPlanProcess = 'P2' and WorkOrderCode = '" + txtWO.Text + "' AND MC = '" + mcx + "'")
                                'myRow_ = dt.Select("ProductionPlanProcess = 'P2' and SalesOrderCode = '" + soNo + "' ")

                                If myRow_.Length > 0 Then
                                    'Dim a As DateTime = dt.Compute("MAX(ProdPlanFinishDateTime)", "SalesOrderCode = '" + soNo + "' AND ProductionPlanProcess = 'P2'")
                                    'Dim b As String = dt.Compute("MAX(FinishTime)", "ProdPlanFinishDateTime  = '" + a + "' AND ProductionPlanProcess = 'P2' AND SalesOrderCode = '" + soNo + "'")

                                    Dim a As DateTime = dt.Compute("MAX(ProdPlanFinishDateTime)", "WorkOrderCode = '" + txtWO.Text + "' AND ProductionPlanProcess = 'P2' AND MC = '" + mcx + "'")
                                    Dim b As String = dt.Compute("MAX(FinishTime)", "ProdPlanFinishDateTime  = '" + a + "' AND ProductionPlanProcess = 'P2' AND WorkOrderCode = '" + txtWO.Text + "' AND MC = '" + mcx + "'")

                                    'If Not String.IsNullOrWhiteSpace(TempStartDateP3) And Not String.IsNullOrWhiteSpace(TempStartTimeP3) Then
                                    '    NewStartDate = TempStartDateP3
                                    '    NewStartTime = TempStartTimeP3
                                    'End If

                                    If Not String.IsNullOrWhiteSpace(a) And Not String.IsNullOrWhiteSpace(b) Then

                                        'update P3    
                                        Dim myRow() As DataRow
                                        myRow = dt.Select("ProductionPlanProcess = 'P3' AND SalesOrderCode = '" + txtSalesOrderNoAdd.Text + "' AND WorkOrderCode = '" + txtWO.Text + "'")
                                        If myRow.Length > 0 Then
                                            myRow(0)("StartDate") = Convert.ToDateTime(a).ToString("dd-MMM-yyyy")
                                            myRow(0)("StartTime") = b

                                            'tambah 30 menit buat finsih datetime
                                            Dim arrCal As Array
                                            Dim vTime As String
                                            Dim vFinishDate, vFinishTime As String

                                            Dim ReturnCalcutale = productionRepo.CalculateTimePPIC("P3", 0, 0, 0, a.ToString("dd-MMM-yyyy"), b, "", "", "", False, "", "")
                                            arrCal = ReturnCalcutale.Split("|")
                                            If arrCal.Length > 0 Then
                                                vTime = arrCal(0).ToString()
                                                vFinishDate = arrCal(1).ToString()
                                                vFinishTime = arrCal(2).ToString()

                                                NewTotalTime = vTime
                                                NewFinishDate = vFinishDate
                                                NewFinishTime = vFinishTime
                                            End If

                                            myRow(0)("ProdPlanStartDateTime") = a
                                            myRow(0)("ProdPlanFinishDateTime") = Convert.ToDateTime(NewFinishDate + " " + NewFinishTime)

                                            myRow(0)("FinishDate") = NewFinishDate
                                            myRow(0)("FinishTime") = NewFinishTime

                                            TempStartDateP1 = NewFinishDate
                                            TempStartTimeP1 = NewFinishTime

                                        End If
                                    End If

                                End If

                                isP3 = False
                            End If

                        End If

                    End If
                Next

            Next

            If isWONull Then
                dt.DefaultView.Sort = "MC ASC, ProdPlanStartDateTime ASC, ProdPlanFinishDateTime ASC"
                dt = dt.DefaultView.ToTable()
            End If

            ViewState("dt") = dt
            ViewState("dtGrid") = dt
            gvData.DataSource = Nothing
            gvData.DataBind()
            gvData.DataSource = dt
            gvData.DataBind()

            RefreshTemp()
            ' btnSave.Enabled = True
        Catch ex As Exception
            MessageError(Me, "Error", ex.Message)
            ApplicationLogger.Error("OrderForSplit", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
            ErrMessagePlan(ex.Message)
        End Try
    End Sub

    Private Sub ShortByWO()
        Dim errorMsg As String = ""
        Try

            ' optimasi : memajukan jadwal / pull
            Dim Row As DataRow
            Dim dt As DataTable = New DataTable
            dt.Columns.Add("Pk_TrProductionPlan", GetType(Int64))
            dt.Columns.Add("ProductionPlanCode", GetType(String))
            dt.Columns.Add("ProductionPlanProcess", GetType(String))
            dt.Columns.Add("SalesOrderCode", GetType(String))
            dt.Columns.Add("Customer", GetType(String))

            dt.Columns.Add("ItemCode", GetType(String))
            dt.Columns.Add("ItemName", GetType(String))
            dt.Columns.Add("MaterialCode", GetType(String))
            dt.Columns.Add("MaterialName", GetType(String))
            dt.Columns.Add("Grade", GetType(String))
            dt.Columns.Add("Quantity", GetType(String))

            dt.Columns.Add("Unit", GetType(String))
            dt.Columns.Add("ToolingMale", GetType(String))
            dt.Columns.Add("ToolingFemale", GetType(String))
            dt.Columns.Add("ChamberCode", GetType(String))
            dt.Columns.Add("MC", GetType(String))

            dt.Columns.Add("Cavity", GetType(String))
            dt.Columns.Add("CycleTime", GetType(String))
            dt.Columns.Add("ProdPlanStartDateTime", GetType(DateTime))
            dt.Columns.Add("StartDate", GetType(String))
            dt.Columns.Add("StartTime", GetType(String))

            dt.Columns.Add("ProdPlanFinishDateTime", GetType(DateTime))
            dt.Columns.Add("FinishDate", GetType(String))
            dt.Columns.Add("FinishTime", GetType(String))
            dt.Columns.Add("TotalTime", GetType(String))
            dt.Columns.Add("DeliveryDate", GetType(String))


            dt.Columns.Add("Remarks", GetType(String))
            dt.Columns.Add("StockSO", GetType(String))
            dt.Columns.Add("StockWH", GetType(String))
            dt.Columns.Add("StockWP", GetType(String))
            dt.Columns.Add("No", GetType(Int64))
            dt.Columns.Add("WorkOrderCode", GetType(String))

            dt.Columns.Add("Fk_MsMaleTooling", GetType(String))
            dt.Columns.Add("Fk_MsFemaleTooling", GetType(String))
            dt.Columns.Add("Fk_MsSteamChamber", GetType(String))

            'tampung finish time  
            Dim txtStartDateAdd As String
            Dim txtStartTimeAdd As String
            Dim txtFinishDateAdd As String
            Dim txtFinishTimeAdd As String

            'tampung NoSO
            Dim lastSONo As String
            Dim NewStartDate As String = ""
            Dim NewStartTime As String = ""
            Dim NewFinishDate As String = ""
            Dim NewFinishTime As String = ""

            Dim TempStartDateP1 As String = ""
            Dim TempStartTimeP1 As String = ""
            Dim TempFinishDateP1 As String = ""
            Dim TempFinishTimeP1 As String = ""

            Dim TempStartDateP2 As String = ""
            Dim TempStartTimeP2 As String = ""
            Dim TempFinishDateP2 As String = ""
            Dim TempFinishTimeP2 As String = ""

            Dim TempStartDateP3 As String = ""
            Dim TempStartTimeP3 As String = ""
            Dim TempFinishDateP3 As String = ""
            Dim TempFinishTimeP3 As String = ""

            Dim TempStartDateP4 As String = ""
            Dim TempStartTimeP4 As String = ""
            Dim TempFinishDateP4 As String = ""
            Dim TempFinishTimeP4 As String = ""
            Dim isP3 As Boolean = False
            Dim isWONull As Boolean = False

            Dim ArrayTotalTime As Array
            Dim vshours As Integer
            Dim vsmunite As Integer
            Dim vsseconds As Integer
            Dim TS As New TimeSpan()
            Dim todateTime As DateTime
            Dim LastWO As String = ""
            Dim TempWO As String = ""

            'ambil nomor WO dahulu yg start timenya lbh awal, lalu loop per nomor Mesin
            'Grouping WO dahulu by Mesin
            Dim Row_ As DataRow
            Dim DTMC As New DataTable
            DTMC.Columns.Add("WO", GetType(String))
            DTMC.Columns.Add("ProdPlanStartDateTime", GetType(DateTime))
            For a As Integer = 0 To gvData.Rows.Count - 1
                Dim WO_ As String = DirectCast(gvData.Rows(a).FindControl("txtWO"), TextBox).Text
                Dim Proses_ As DropDownList = DirectCast(gvData.Rows(a).FindControl("ddlProcessAdd"), DropDownList)
                Dim StartDate_ As String = DirectCast(gvData.Rows(a).FindControl("txtStartDateAdd"), TextBox).Text
                Dim StartTime_ As String = DirectCast(gvData.Rows(a).FindControl("txtStartTimeAdd"), TextBox).Text

                If Proses_.Text = "P1" Then
                    Row_ = DTMC.NewRow
                    Row_(0) = WO_
                    Row_(1) = Convert.ToDateTime(StartDate_ + " " + StartTime_)

                    Dim foundRow() As DataRow
                    foundRow = DTMC.Select("WO='" + WO_ + "'")

                    If foundRow.Length = 0 Then
                        DTMC.Rows.Add(Row_)
                    End If
                End If

                'masukan ke Datatable jika ada WO yg kosong, karena indikasi penambahan baru P2
                If String.IsNullOrWhiteSpace(WO_) Then
                    Row_ = DTMC.NewRow
                    Row_(0) = WO_
                    Row_(1) = Convert.ToDateTime(StartDate_ + " " + StartTime_)

                    Dim foundRow() As DataRow
                    foundRow = DTMC.Select("WO='" + WO_ + "'")

                    If foundRow.Length = 0 Then
                        DTMC.Rows.Add(Row_)
                    End If
                End If
            Next

            DTMC.DefaultView.Sort = "ProdPlanStartDateTime ASC"
            DTMC = DTMC.DefaultView.ToTable()

            For Each dr As DataRow In DTMC.Rows

                For i As Integer = 0 To gvData.Rows.Count - 1
                    Dim NewTotalTime As String = DirectCast(gvData.Rows(i).FindControl("txtTotalTimeAdd"), TextBox).Text
                    Dim txtSalesOrderNoAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox)
                    Dim ddlProcessAdd As DropDownList = DirectCast(gvData.Rows(i).FindControl("ddlProcessAdd"), DropDownList)
                    Dim cav As String = DirectCast(gvData.Rows(i).FindControl("txtCavAdd"), TextBox).Text
                    Dim ct As String = DirectCast(gvData.Rows(i).FindControl("txtCtAdd"), TextBox).Text
                    Dim qtyadd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtQtyAdd"), TextBox)
                    Dim qty As Integer = If(qtyadd.Text = "", 0, CType(qtyadd.Text, Integer))
                    Dim QtySO As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockSO"), Label).Text
                    Dim QtyWO As String = DirectCast(gvData.Rows(i).FindControl("lblQty"), Label).Text
                    Dim ddeliveryDate As String = DirectCast(gvData.Rows(i).FindControl("txtDeliveryDateAdd"), TextBox).Text
                    Dim mcx As String = DirectCast(gvData.Rows(i).FindControl("txtMcAdd"), TextBox).Text
                    Dim txtWO As TextBox = DirectCast(gvData.Rows(i).FindControl("txtWO"), TextBox)

                    Dim Wox As String = dr("WO").ToString

                    If Wox = txtWO.Text Then
                        If i > 0 Then
                            ' Start time dan finish time untuk P4 dan P5 tidak bisa berubah
                            If ddlProcessAdd.Text = "P4" Or ddlProcessAdd.Text = "P5" Then
                                txtStartDateAdd = DirectCast(gvData.Rows(i).FindControl("txtStartDateAdd"), TextBox).Text
                                txtStartTimeAdd = DirectCast(gvData.Rows(i).FindControl("txtStartTimeAdd"), TextBox).Text
                                txtFinishDateAdd = DirectCast(gvData.Rows(i).FindControl("txtFinishDateAdd"), TextBox).Text
                                txtFinishTimeAdd = DirectCast(gvData.Rows(i).FindControl("txtFinishTimeAdd"), TextBox).Text
                            Else
                                If LastWO <> txtWO.Text Then
                                    txtStartDateAdd = DirectCast(gvData.Rows(i).FindControl("txtStartDateAdd"), TextBox).Text
                                    txtStartTimeAdd = DirectCast(gvData.Rows(i).FindControl("txtStartTimeAdd"), TextBox).Text
                                    txtFinishDateAdd = DirectCast(gvData.Rows(i).FindControl("txtFinishDateAdd"), TextBox).Text
                                    txtFinishTimeAdd = DirectCast(gvData.Rows(i).FindControl("txtFinishTimeAdd"), TextBox).Text
                                Else

                                    txtStartDateAdd = DirectCast(gvData.Rows(i - 1).FindControl("txtStartDateAdd"), TextBox).Text
                                    txtStartTimeAdd = DirectCast(gvData.Rows(i - 1).FindControl("txtStartTimeAdd"), TextBox).Text
                                    txtFinishDateAdd = DirectCast(gvData.Rows(i - 1).FindControl("txtFinishDateAdd"), TextBox).Text
                                    txtFinishTimeAdd = DirectCast(gvData.Rows(i - 1).FindControl("txtFinishTimeAdd"), TextBox).Text
                                End If
                            End If
                        Else

                            txtStartDateAdd = DirectCast(gvData.Rows(i).FindControl("txtStartDateAdd"), TextBox).Text
                            txtStartTimeAdd = DirectCast(gvData.Rows(i).FindControl("txtStartTimeAdd"), TextBox).Text
                            txtFinishDateAdd = DirectCast(gvData.Rows(i).FindControl("txtFinishDateAdd"), TextBox).Text
                            txtFinishTimeAdd = DirectCast(gvData.Rows(i).FindControl("txtFinishTimeAdd"), TextBox).Text
                        End If

                        NewStartDate = txtStartDateAdd
                        NewStartTime = txtStartTimeAdd

                        Dim productionRepo As New ProductionPlanRepository

                        'Optimize P1
                        If ddlProcessAdd.Text = "P1" Then
                            TempWO = ""
                            If LastWO = txtWO.Text Then
                                If Not String.IsNullOrWhiteSpace(TempStartDateP1) And Not String.IsNullOrWhiteSpace(TempStartTimeP1) Then
                                    NewStartDate = TempStartDateP1
                                    NewStartTime = TempStartTimeP1
                                End If
                            End If

                            btnCheckConflicted.Enabled = True

                            ArrayTotalTime = NewTotalTime.Split(":")
                            vshours = ArrayTotalTime(0)
                            vsmunite = ArrayTotalTime(1)
                            vsseconds = ArrayTotalTime(2)

                            TS = New TimeSpan(0, vshours, vsmunite, vsseconds)

                            todateTime = Convert.ToDateTime(NewStartDate + " " + NewStartTime)
                            NewFinishDate = todateTime.Add(TS).ToString("dd-MMM-yyyy")
                            NewFinishTime = todateTime.Add(TS).ToString("HH:mm:ss")

                            TempStartDateP2 = NewFinishDate
                            TempStartTimeP2 = NewFinishTime
                            TempWO = txtWO.Text

                            TempStartDateP3 = ""
                            TempStartTimeP3 = ""
                        End If

                        'Optimaze P2
                        If ddlProcessAdd.Text = "P2" Then

                            Dim vFinishDate As String = ""
                            Dim vFinishTime As String = ""

                            Dim myRowP2() As DataRow
                            Dim myRowP3() As DataRow
                            Dim FinishDate_ As String = ""
                            Dim FinishTime_ As String = ""

                            Dim ArrOldTotalTimeP2 As Array
                            Dim vFSechond As String = ""
                            Dim vFMunite As String = ""
                            Dim vHours As String = ""
                            Dim FHours As Integer = 0
                            Dim FMunite As Integer = 0
                            Dim FSechond As Integer = 0
                            Dim TSP2 As New TimeSpan()

                            If Not String.IsNullOrEmpty(TempStartDateP2) And Not String.IsNullOrEmpty(TempStartTimeP2) Then
                                NewStartDate = TempStartDateP2
                                NewStartTime = TempStartTimeP2
                                If Convert.ToDateTime(TempStartDateP2 + " " + TempStartTimeP2) > Convert.ToDateTime(NewStartDate + " " + NewStartTime) Then
                                    NewStartDate = TempStartDateP2
                                    NewStartTime = TempStartTimeP2
                                End If

                            End If
                            If String.IsNullOrEmpty(txtWO.Text) Then
                                isWONull = True
                                Dim rowsWO As DataRow() = dt.Select("ProductionPlanProcess = 'P1' AND SalesOrderCode = '" + txtSalesOrderNoAdd.Text + "' AND MC = '" + mcx + "'") ' dt.Select("#" + txtStartDateAdd + " " + txtStartTimeAdd + "# >= ProdPlanStartDateTime AND ProdPlanFinishDateTime <= #" + txtFinishDateAdd + " " + txtFinishTimeAdd + "#")

                                If rowsWO.Count > 0 Then
                                    txtWO.Text = rowsWO(0)("WorkOrderCode")
                                    NewStartDate = rowsWO(0)("FinishDate")
                                    NewStartTime = rowsWO(0)("FinishTime")

                                    ArrOldTotalTimeP2 = NewTotalTime.Split(":")
                                    Dim pHours As Integer = ArrOldTotalTimeP2(0)
                                    Dim pMunite As Integer = ArrOldTotalTimeP2(1)
                                    Dim pSeconds As Integer = ArrOldTotalTimeP2(2)
                                    TSP2 = New TimeSpan(0, pHours, pMunite, pSeconds)


                                    Dim vstartdatetime As DateTime = Date.Parse(NewStartDate + " " + NewStartTime)

                                    vFinishTime = vstartdatetime.Add(TSP2).ToString("HH:mm:ss")
                                    FHours = Int16.Parse(vFinishTime.Substring(0, 2))
                                    FMunite = Int16.Parse(vFinishTime.Substring(3, 2))
                                    FSechond = Int16.Parse(vFinishTime.Substring(6, 2))

                                    vFSechond = IIf(FSechond.ToString.Length = 1, "0" + FSechond.ToString, FSechond)
                                    vFMunite = IIf(FMunite.ToString.Length = 1, "0" + FMunite.ToString, FMunite)
                                    vHours = IIf(FHours.ToString.Length = 1, "0" + FHours.ToString, FHours)

                                    NewFinishDate = vstartdatetime.Add(TSP2).ToString("dd-MMM-yyyy")
                                    NewFinishTime = IIf(Len(FHours.ToString()) = 1, "0" & FHours.ToString(), FHours.ToString()) & ":" & vFMunite.ToString() & ":" & vFSechond.ToString()

                                    isP3 = True
                                End If
                            End If

                            If Not String.IsNullOrWhiteSpace(TempStartDateP3) Or Not String.IsNullOrWhiteSpace(TempStartTimeP3) Then

                                'jika StartDateTime last P2 ada yg lebih besar dari StartDateTime P3 maka StartDateTime P3 akan maju berdasarkan SO/WO
                                'ambil FinishTime dari P2 yang SO sama dengan SO new add row

                                myRowP2 = dt.Select("ProductionPlanProcess = 'P2' and SalesOrderCode = '" + txtSalesOrderNoAdd.Text + "'")
                                If myRowP2.Length > 0 Then
                                    FinishDate_ = dt.Compute("MAX(FinishDate)", "ProductionPlanProcess = 'P2' AND SalesOrderCode = '" + txtSalesOrderNoAdd.Text + "'")
                                    FinishTime_ = dt.Compute("MAX(FinishTime)", "ProductionPlanProcess = 'P2' AND SalesOrderCode = '" + txtSalesOrderNoAdd.Text + "'")

                                    myRowP3 = dt.Select("ProductionPlanProcess = 'P3' and SalesOrderCode = '" + txtSalesOrderNoAdd.Text + "'")
                                    If myRowP3.Length > 0 Then
                                        TempStartDateP2 = dt.Compute("MAX(StartDate)", "ProductionPlanProcess = 'P3' AND SalesOrderCode = '" + txtSalesOrderNoAdd.Text + "'")
                                        TempStartTimeP2 = dt.Compute("MAX(StartTime)", "ProductionPlanProcess = 'P3' AND SalesOrderCode = '" + txtSalesOrderNoAdd.Text + "'")
                                    End If

                                    txtWO.Text = myRowP2(0)("WorkOrderCode")
                                End If

                                If Convert.ToDateTime(txtStartDateAdd + " " + txtStartTimeAdd) > Convert.ToDateTime(TempStartDateP2 + " " + TempStartTimeP2) Then

                                    isP3 = True
                                    NewStartDate = FinishDate_
                                    NewStartTime = FinishTime_

                                    'ambil total time dari p2 lalu tambahkan ke startdatetime

                                    ArrOldTotalTimeP2 = NewTotalTime.Split(":")
                                    Dim pHours As Integer = ArrOldTotalTimeP2(0)
                                    Dim pMunite As Integer = ArrOldTotalTimeP2(1)
                                    Dim pSeconds As Integer = ArrOldTotalTimeP2(2)
                                    TSP2 = New TimeSpan(0, pHours, pMunite, pSeconds)


                                    Dim vstartdatetime As DateTime = Date.Parse(NewStartDate + " " + NewStartTime)

                                    vFinishTime = vstartdatetime.Add(TSP2).ToString("HH:mm:ss")
                                    FHours = Int16.Parse(vFinishTime.Substring(0, 2))
                                    FMunite = Int16.Parse(vFinishTime.Substring(3, 2))
                                    FSechond = Int16.Parse(vFinishTime.Substring(6, 2))

                                    vFSechond = IIf(FSechond.ToString.Length = 1, "0" + FSechond.ToString, FSechond)
                                    vFMunite = IIf(FMunite.ToString.Length = 1, "0" + FMunite.ToString, FMunite)
                                    vHours = IIf(FHours.ToString.Length = 1, "0" + FHours.ToString, FHours)

                                    NewFinishDate = vstartdatetime.Add(TSP2).ToString("dd-MMM-yyyy")
                                    NewFinishTime = IIf(Len(FHours.ToString()) = 1, "0" & FHours.ToString(), FHours.ToString()) & ":" & vFMunite.ToString() & ":" & vFSechond.ToString()

                                End If
                                TempFinishDateP2 = NewFinishDate
                                TempFinishTimeP2 = NewFinishTime
                                TempStartDateP2 = NewFinishDate
                                TempStartTimeP2 = NewFinishTime

                                TempStartDateP3 = NewFinishDate
                                TempStartTimeP3 = NewFinishTime
                            Else

                                If Not String.IsNullOrWhiteSpace(TempStartDateP2) Or Not String.IsNullOrWhiteSpace(TempStartTimeP2) Then
                                    NewStartDate = TempStartDateP2
                                    NewStartTime = TempStartTimeP2

                                    'ambil total time dari p2 lalu tambahkan ke startdatetime
                                    ArrOldTotalTimeP2 = NewTotalTime.Split(":")
                                    Dim pHours As Integer = ArrOldTotalTimeP2(0)
                                    Dim pMunite As Integer = ArrOldTotalTimeP2(1)
                                    Dim pSeconds As Integer = ArrOldTotalTimeP2(2)
                                    TSP2 = New TimeSpan(0, pHours, pMunite, pSeconds)


                                    Dim vstartdatetime As DateTime = Date.Parse(NewStartDate + " " + NewStartTime)

                                    vFinishTime = vstartdatetime.Add(TSP2).ToString("HH:mm:ss")
                                    FHours = Int16.Parse(vFinishTime.Substring(0, 2))
                                    FMunite = Int16.Parse(vFinishTime.Substring(3, 2))
                                    FSechond = Int16.Parse(vFinishTime.Substring(6, 2))

                                    vFSechond = IIf(FSechond.ToString.Length = 1, "0" + FSechond.ToString, FSechond)
                                    vFMunite = IIf(FMunite.ToString.Length = 1, "0" + FMunite.ToString, FMunite)
                                    vHours = IIf(FHours.ToString.Length = 1, "0" + FHours.ToString, FHours)

                                    NewFinishDate = vstartdatetime.Add(TSP2).ToString("dd-MMM-yyyy")
                                    NewFinishTime = IIf(Len(FHours.ToString()) = 1, "0" & FHours.ToString(), FHours.ToString()) & ":" & vFMunite.ToString() & ":" & vFSechond.ToString()
                                    isP3 = True
                                End If

                                TempStartDateP3 = NewFinishDate
                                TempStartTimeP3 = NewFinishTime
                                TempStartDateP2 = TempStartDateP3
                                TempStartTimeP2 = TempStartTimeP3

                            End If

                        End If

                        If ddlProcessAdd.Text = "P4" Or ddlProcessAdd.Text = "P5" Then
                            TempStartDateP4 = txtStartDateAdd
                            TempStartTimeP4 = txtStartTimeAdd

                            TempFinishDateP4 = txtFinishDateAdd
                            TempFinishTimeP4 = txtFinishTimeAdd

                            TempStartDateP2 = TempFinishDateP4
                            TempStartTimeP2 = TempFinishTimeP4

                            NewFinishDate = txtFinishDateAdd
                            NewFinishTime = txtFinishTimeAdd

                            TempStartDateP3 = ""
                            TempStartTimeP3 = ""
                        End If

                        'Optimaze P3
                        If ddlProcessAdd.Text = "P3" Then

                            'jika FinishTime P2 < StartTime P4 maka StartTime P3 = FinishTime P2
                            If LastWO = txtWO.Text Then

                                If Not String.IsNullOrWhiteSpace(TempStartDateP4) And Not String.IsNullOrWhiteSpace(TempStartTimeP4) Then

                                    If Convert.ToDateTime(TempStartDateP4 + " " + TempStartTimeP4) > Convert.ToDateTime(TempStartDateP3 + " " + TempStartTimeP3) Then
                                        NewStartDate = TempStartDateP3
                                        NewStartTime = TempStartTimeP3

                                    Else
                                        NewStartDate = TempStartDateP3
                                        NewStartTime = TempStartTimeP3
                                    End If
                                Else
                                    If Not String.IsNullOrWhiteSpace(TempStartDateP3) And Not String.IsNullOrWhiteSpace(TempStartTimeP3) Then
                                        NewStartDate = TempStartDateP3
                                        NewStartTime = TempStartTimeP3
                                    End If
                                End If

                            End If
                            'hitung 30 menit u/ p3
                            Dim ReturnCalcutale As String = productionRepo.CalculateTimePPIC(ddlProcessAdd.Text, 0, 0, 0, NewStartDate, NewStartTime, "", "", "", False, "", "")

                            Dim arrCal As Array
                            Dim vTime As String
                            Dim vFinishTime As String
                            Dim vFinishDate As String

                            arrCal = ReturnCalcutale.Split("|")
                            If arrCal.Length > 0 Then
                                vTime = arrCal(0).ToString()
                                vFinishDate = arrCal(1).ToString()
                                vFinishTime = arrCal(2).ToString()


                                NewTotalTime = vTime

                                NewFinishDate = vFinishDate
                                NewFinishTime = vFinishTime
                            End If

                            TempStartDateP1 = NewFinishDate
                            TempStartTimeP1 = NewFinishTime
                        End If


                        Row = dt.NewRow

                        If Not String.IsNullOrEmpty(ddlProcessAdd.Text) Then

                            Dim lblNo As Label = DirectCast(gvData.Rows(i).FindControl("lblNo"), Label)
                            Dim lblPkTrProductionPlanId As Label = DirectCast(gvData.Rows(i).FindControl("lblPkTrProductionPlanId"), Label)
                            Dim lblProductionPlanCode As Label = DirectCast(gvData.Rows(i).FindControl("lblProductionPlanCode"), Label)
                            Dim txtCustomerAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtCustomerAdd"), TextBox)
                            Dim itemName As String
                            Dim itemCode As String

                            If ddlProcessAdd.Text = "P4" Or ddlProcessAdd.Text = "P5" Then
                                itemName = ""
                            Else
                                itemName = SelectedPlanText(DirectCast(gvData.Rows(i).FindControl("ddlProduct"), DropDownList))
                                itemCode = If(itemName = "", "", ItemRepository.GetItemParentByItemName(itemName).ItemParentCode)
                            End If

                            Dim itemParent As MsItemParent = If(itemName = "", Nothing, ItemRepository.GetItemParentByItemCode(itemCode))
                            Dim itemCategory As New MsItemCategory
                            If (Not itemParent Is Nothing) Then
                                itemCategory = ItemRepository.GetItemCategoryById(itemParent.Fk_MsItemCategory)
                            End If

                            Dim StockSO As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockSO"), Label).Text
                            Dim StockWH As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockWH"), Label).Text
                            Dim StockWP As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockWP"), Label).Text

                            Dim materialCode As String = DirectCast(gvData.Rows(i).FindControl("ddlMaterial"), DropDownList).SelectedValue
                            Dim materialName As String = SelectedPlanText(DirectCast(gvData.Rows(i).FindControl("ddlMaterial"), DropDownList))
                            Dim materialGrade As String = DirectCast(gvData.Rows(i).FindControl("lblGradeAdd"), Label).Text

                            Dim soNo As String = IIf(DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox).Text = "", Session("txtSalesOrderP4"), DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox).Text)
                            Dim pkSoId As Integer = If(soNo = "", 0, SalesOrderRepository.GetSalesOrderHeaderBySOCode(soNo).PK_TrSalesOrderHeader)

                            Dim soDetail As TrSalesOrderDetail = If(pkSoId = 0, Nothing, SalesOrderRepository.GetSalesOrderDetailById(pkSoId))
                            Dim msUom As MsUom = If(soDetail Is Nothing, Nothing, UomRepository.GetMsUomById(soDetail.Fk_MsUOM))

                            Dim hfToolingIdMale As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfToolingIdMale"), HiddenField)
                            Dim toolingMale As String = DirectCast(gvData.Rows(i).FindControl("txtMaleAdd"), TextBox).Text

                            Dim hfToolingIdFemale As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfToolingIdFemale"), HiddenField)
                            Dim toolingFemale As String = DirectCast(gvData.Rows(i).FindControl("txtFemaleAdd"), TextBox).Text


                            Dim mc As String = DirectCast(gvData.Rows(i).FindControl("txtMcAdd"), TextBox).Text
                            Dim hfMCId As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfMCId"), HiddenField)
                            Dim machine As MsMachineChamber = If(mc = "", New MsMachineChamber, MsMachineRepository.GetMachineByCode(mc))
                            Dim machineId As Long = If(mc = "", 0, machine.Pk_MsMachineChamber)

                            Dim hfChamberId As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfChamberId"), HiddenField)
                            Dim sChamber As String = machine.Fk_MsChamber.ToString
                            Dim txtSChamberAdd As String = DirectCast(gvData.Rows(i).FindControl("txtSChamberAdd"), TextBox).Text


                            Dim startDate As DateTime = CType(NewStartDate, DateTime)
                            Dim startTime As DateTime = CType(NewStartTime, DateTime)
                            Dim prodStartDate As DateTime = New DateTime(startDate.Year, startDate.Month, startDate.Day, startTime.Hour,
                                                                         startTime.Minute, startTime.Second)

                            Dim finishDate As DateTime = CType(NewFinishDate, DateTime)
                            Dim finishTime As DateTime = CType(NewFinishTime, DateTime)
                            Dim prodFinishDate As DateTime = New DateTime(finishDate.Year, finishDate.Month, finishDate.Day,
                                                                          finishTime.Hour, finishTime.Minute, finishTime.Second)

                            If ddeliveryDate = "" Then
                                ddeliveryDate = "1900-01-01"
                            End If

                            Dim deliveryDate As DateTime = CType(ddeliveryDate, DateTime)

                            Dim remarks As String = DirectCast(gvData.Rows(i).FindControl("txtRemarkAdd"), TextBox).Text

                            If Not String.IsNullOrWhiteSpace(lblPkTrProductionPlanId.Text) Then
                                Row(0) = Convert.ToInt64(lblPkTrProductionPlanId.Text)
                            End If
                            Row(1) = lblProductionPlanCode.Text
                            Row(2) = ddlProcessAdd.Text
                            Row(3) = txtSalesOrderNoAdd.Text
                            Row(4) = txtCustomerAdd.Text

                            Row(5) = itemCode
                            Row(6) = itemName
                            Row(7) = materialCode
                            Row(8) = materialName
                            Row(9) = materialGrade

                            Row(10) = qty

                            If (Not msUom Is Nothing) Then
                                If msUom.pk_MsUoM > 0 Then
                                    Row(11) = msUom.UoMName
                                End If
                            Else
                                Row(11) = 0
                            End If

                            Row(12) = toolingMale 'toolingMale.ToolingName
                            Row(13) = toolingFemale ' toolingFemale.ToolingName
                            Row(14) = txtSChamberAdd
                            Row(15) = mc

                            Row(16) = cav
                            Row(17) = ct
                            Row(18) = prodStartDate
                            Row(19) = startDate.ToString("dd-MMM-yyyy")
                            Row(20) = startTime.ToString("HH:mm:ss")

                            Row(21) = prodFinishDate
                            Row(22) = finishDate.ToString("dd-MMM-yyyy")
                            Row(23) = finishTime.ToString("HH:mm:ss")
                            Row(24) = NewTotalTime
                            Row(25) = deliveryDate.ToString("dd-MMM-yyyy")

                            Row(26) = remarks

                            If ddlProcessAdd.Text = "P2" Then
                                Row(27) = If(StockSO = "", 0, StockSO)  'TODO: sepertinya Qty + 10% Qty SO
                                Row(28) = If(StockWH = "", 0, StockWH)
                                Row(29) = If(StockWP = "", 0, StockWP)
                            Else
                                Row(27) = 0
                                Row(28) = 0
                                Row(29) = 0
                            End If
                            Row(30) = Convert.ToInt64(lblNo.Text)
                            Row(31) = txtWO.Text
                            Row(32) = hfToolingIdMale.Value
                            Row(33) = hfToolingIdFemale.Value
                            Row(34) = hfChamberId.Value

                            dt.Rows.Add(Row)

                            If isP3 Then
                                'update P3    
                                Dim myRow_() As DataRow
                                myRow_ = dt.Select("ProductionPlanProcess = 'P2' and WorkOrderCode = '" + txtWO.Text + "' AND MC = '" + mcx + "'")
                                'myRow_ = dt.Select("ProductionPlanProcess = 'P2' and SalesOrderCode = '" + soNo + "' ")

                                If myRow_.Length > 0 Then
                                    'Dim a As DateTime = dt.Compute("MAX(ProdPlanFinishDateTime)", "SalesOrderCode = '" + soNo + "' AND ProductionPlanProcess = 'P2'")
                                    'Dim b As String = dt.Compute("MAX(FinishTime)", "ProdPlanFinishDateTime  = '" + a + "' AND ProductionPlanProcess = 'P2' AND SalesOrderCode = '" + soNo + "'")

                                    Dim a As DateTime = dt.Compute("MAX(ProdPlanFinishDateTime)", "WorkOrderCode = '" + txtWO.Text + "' AND ProductionPlanProcess = 'P2' AND MC = '" + mcx + "'")
                                    Dim b As String = dt.Compute("MAX(FinishTime)", "ProdPlanFinishDateTime  = '" + a + "' AND ProductionPlanProcess = 'P2' AND WorkOrderCode = '" + txtWO.Text + "' AND MC = '" + mcx + "'")

                                    'If Not String.IsNullOrWhiteSpace(TempStartDateP3) And Not String.IsNullOrWhiteSpace(TempStartTimeP3) Then
                                    '    NewStartDate = TempStartDateP3
                                    '    NewStartTime = TempStartTimeP3
                                    'End If

                                    If Not String.IsNullOrWhiteSpace(a) And Not String.IsNullOrWhiteSpace(b) Then

                                        'update P3    
                                        Dim myRow() As DataRow
                                        myRow = dt.Select("ProductionPlanProcess = 'P3' AND SalesOrderCode = '" + txtSalesOrderNoAdd.Text + "' AND WorkOrderCode = '" + txtWO.Text + "'")
                                        If myRow.Length > 0 Then
                                            myRow(0)("StartDate") = Convert.ToDateTime(a).ToString("dd-MMM-yyyy")
                                            myRow(0)("StartTime") = b

                                            'tambah 30 menit buat finsih datetime
                                            Dim arrCal As Array
                                            Dim vTime As String
                                            Dim vFinishDate, vFinishTime As String

                                            Dim ReturnCalcutale = productionRepo.CalculateTimePPIC("P3", 0, 0, 0, a.ToString("dd-MMM-yyyy"), b, "", "", "", False, "", "")
                                            arrCal = ReturnCalcutale.Split("|")
                                            If arrCal.Length > 0 Then
                                                vTime = arrCal(0).ToString()
                                                vFinishDate = arrCal(1).ToString()
                                                vFinishTime = arrCal(2).ToString()

                                                NewTotalTime = vTime
                                                NewFinishDate = vFinishDate
                                                NewFinishTime = vFinishTime
                                            End If

                                            myRow(0)("ProdPlanStartDateTime") = a
                                            myRow(0)("ProdPlanFinishDateTime") = Convert.ToDateTime(NewFinishDate + " " + NewFinishTime)

                                            myRow(0)("FinishDate") = NewFinishDate
                                            myRow(0)("FinishTime") = NewFinishTime

                                            TempStartDateP1 = NewFinishDate
                                            TempStartTimeP1 = NewFinishTime

                                        End If
                                    End If

                                End If

                                isP3 = False
                            End If

                        End If

                    End If
                Next

            Next

            If isWONull Then
                dt.DefaultView.Sort = "MC ASC, ProdPlanStartDateTime ASC, ProdPlanFinishDateTime ASC"
                dt = dt.DefaultView.ToTable()
            End If

            ViewState("dt") = dt
            ViewState("dtGrid") = dt
            gvData.DataSource = Nothing
            gvData.DataBind()
            gvData.DataSource = dt
            gvData.DataBind()

            RefreshTemp()
            ' btnSave.Enabled = True
        Catch ex As Exception
            MessageError(Me, "Error", ex.Message)
            ApplicationLogger.Error("ShortByWO", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
            ErrMessagePlan(ex.Message)
        End Try
    End Sub
    'Protected Sub btnPull_Click(sender As Object, e As EventArgs) Handles btnPull.Click
    '    'ShortByWO()
    '    'RefreshTemp()
    '    PullProcess()
    'End Sub

    Private Sub PullProcess()
        Dim errorMsg As String = ""
        Try

            ' optimasi : memajukan jadwal / pull
            Dim Row As DataRow
            Dim dt As DataTable = New DataTable
            dt.Columns.Add("Pk_TrProductionPlan", GetType(Int64))
            dt.Columns.Add("ProductionPlanCode", GetType(String))
            dt.Columns.Add("ProductionPlanProcess", GetType(String))
            dt.Columns.Add("SalesOrderCode", GetType(String))
            dt.Columns.Add("Customer", GetType(String))

            dt.Columns.Add("ItemCode", GetType(String))
            dt.Columns.Add("ItemName", GetType(String))
            dt.Columns.Add("MaterialCode", GetType(String))
            dt.Columns.Add("MaterialName", GetType(String))
            dt.Columns.Add("Grade", GetType(String))
            dt.Columns.Add("Quantity", GetType(String))

            dt.Columns.Add("Unit", GetType(String))
            dt.Columns.Add("ToolingMale", GetType(String))
            dt.Columns.Add("ToolingFemale", GetType(String))
            dt.Columns.Add("ChamberCode", GetType(String))
            dt.Columns.Add("MC", GetType(String))

            dt.Columns.Add("Cavity", GetType(String))
            dt.Columns.Add("CycleTime", GetType(String))
            dt.Columns.Add("ProdPlanStartDateTime", GetType(DateTime))
            dt.Columns.Add("StartDate", GetType(String))
            dt.Columns.Add("StartTime", GetType(String))

            dt.Columns.Add("ProdPlanFinishDateTime", GetType(DateTime))
            dt.Columns.Add("FinishDate", GetType(String))
            dt.Columns.Add("FinishTime", GetType(String))
            dt.Columns.Add("TotalTime", GetType(String))
            dt.Columns.Add("DeliveryDate", GetType(String))


            dt.Columns.Add("Remarks", GetType(String))
            dt.Columns.Add("StockSO", GetType(String))
            dt.Columns.Add("StockWH", GetType(String))
            dt.Columns.Add("StockWP", GetType(String))
            dt.Columns.Add("No", GetType(Int64))
            dt.Columns.Add("WorkOrderCode", GetType(String))

            dt.Columns.Add("Fk_MsMaleTooling", GetType(String))
            dt.Columns.Add("Fk_MsFemaleTooling", GetType(String))
            dt.Columns.Add("Fk_MsSteamChamber", GetType(String))

            'tampung finish time  
            Dim txtStartDateAdd As String
            Dim txtStartTimeAdd As String
            Dim txtFinishDateAdd As String
            Dim txtFinishTimeAdd As String

            'tampung NoSO
            Dim lastSONo As String
            Dim NewStartDate As String = ""
            Dim NewStartTime As String = ""
            Dim NewFinishDate As String = ""
            Dim NewFinishTime As String = ""

            Dim TempStartDateP1 As String = ""
            Dim TempStartTimeP1 As String = ""
            Dim TempFinishDateP1 As String = ""
            Dim TempFinishTimeP1 As String = ""

            Dim TempStartDateP2 As String = ""
            Dim TempStartTimeP2 As String = ""
            Dim TempFinishDateP2 As String = ""
            Dim TempFinishTimeP2 As String = ""

            Dim TempStartDateP3 As String = ""
            Dim TempStartTimeP3 As String = ""
            Dim TempFinishDateP3 As String = ""
            Dim TempFinishTimeP3 As String = ""

            Dim TempStartDateP4 As String = ""
            Dim TempStartTimeP4 As String = ""
            Dim TempFinishDateP4 As String = ""
            Dim TempFinishTimeP4 As String = ""
            Dim isP3 As Boolean = False
            Dim TempMachineP4 As String

            Dim ArrayTotalTime As Array
            Dim vshours As Integer
            Dim vsmunite As Integer
            Dim vsseconds As Integer
            Dim TS As New TimeSpan()
            Dim todateTime As DateTime
            Dim LastMC As String = ""
            Dim TempWO As String = ""

            'ambil nomor WO dahulu yg start timenya lbh awal, lalu loop per nomor WO/grouping
            ' Grouping WO dahulu
            Dim DTWorkOrder As New DataTable
            Dim DTWorkOrder_ As New DataTable
            Dim Row2_ As DataRow
            Dim Row_ As DataRow
            Dim LastWO As String = ""
            Dim WOSplit As String = ""
            DTWorkOrder.Columns.Add("WorkOrderCode", GetType(String))
            DTWorkOrder.Columns.Add("MC", GetType(String))
            DTWorkOrder_.Columns.Add("WorkOrderCode", GetType(String))
            DTWorkOrder_.Columns.Add("ProductionPlanProcess", GetType(String))
            DTWorkOrder_.Columns.Add("StartDate", GetType(String))
            DTWorkOrder_.Columns.Add("StartTime", GetType(String))
            DTWorkOrder_.Columns.Add("FinishDate", GetType(String))
            DTWorkOrder_.Columns.Add("FinishTime", GetType(String))

            For a As Integer = 0 To gvData.Rows.Count - 1

                Dim WO_ As TextBox = DirectCast(gvData.Rows(a).FindControl("txtWO"), TextBox)
                Dim MC_ As TextBox = DirectCast(gvData.Rows(a).FindControl("txtMcAdd"), TextBox)

                If LastWO <> WO_.Text Then

                    Row_ = DTWorkOrder.NewRow

                    Row_(0) = WO_.Text
                    Row_(1) = MC_.Text
                    LastWO = WO_.Text
                    DTWorkOrder.DefaultView.Sort = "WorkOrderCode ASC"
                    If DTWorkOrder.DefaultView.Find(WO_.Text) = -1 Then
                        'The ID value does not exist.
                        DTWorkOrder.Rows.Add(Row_)
                    Else
                        'At least one row exists with that ID value.
                    End If
                End If

                Dim ddlProcessAdd_ As DropDownList = DirectCast(gvData.Rows(a).FindControl("ddlProcessAdd"), DropDownList)
                Dim txtStartDateAdd_ As String = DirectCast(gvData.Rows(a).FindControl("txtStartDateAdd"), TextBox).Text
                Dim txtStartTimeAdd_ As String = DirectCast(gvData.Rows(a).FindControl("txtStartTimeAdd"), TextBox).Text

                Dim txtFinishDateAdd_ As String = DirectCast(gvData.Rows(a).FindControl("txtFinishDateAdd"), TextBox).Text
                Dim txtFinishTimeAdd_ As String = DirectCast(gvData.Rows(a).FindControl("txtFinishTimeAdd"), TextBox).Text

                Row2_ = DTWorkOrder_.NewRow
                Row2_(0) = WO_.Text
                Row2_(1) = ddlProcessAdd_.Text
                Row2_(2) = txtStartDateAdd_
                Row2_(3) = txtStartTimeAdd_
                Row2_(4) = txtFinishDateAdd_
                Row2_(5) = txtFinishTimeAdd_
                DTWorkOrder_.DefaultView.Sort = "WorkOrderCode ASC"
                If DTWorkOrder_.DefaultView.Find(WO_.Text) = -1 Then
                    DTWorkOrder_.Rows.Add(Row2_)
                End If
            Next

            If DTWorkOrder.Rows.Count > 0 Then

                For Each DtRow As DataRow In DTWorkOrder.Rows
                    For i As Integer = 0 To gvData.Rows.Count - 1

                        Dim Wo_ As String = DtRow("WorkOrderCode").ToString
                        Dim mc_ As String = DtRow("MC").ToString

                        Dim NewTotalTime As String = DirectCast(gvData.Rows(i).FindControl("txtTotalTimeAdd"), TextBox).Text
                        Dim txtSalesOrderNoAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox)
                        Dim ddlProcessAdd As DropDownList = DirectCast(gvData.Rows(i).FindControl("ddlProcessAdd"), DropDownList)
                        Dim cav As String = DirectCast(gvData.Rows(i).FindControl("txtCavAdd"), TextBox).Text
                        Dim ct As String = DirectCast(gvData.Rows(i).FindControl("txtCtAdd"), TextBox).Text
                        Dim qtyadd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtQtyAdd"), TextBox)
                        Dim qty As Integer = If(qtyadd.Text = "", 0, CType(qtyadd.Text, Integer))
                        Dim QtySO As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockSO"), Label).Text
                        Dim QtyWO As String = DirectCast(gvData.Rows(i).FindControl("lblQty"), Label).Text
                        Dim ddeliveryDate As String = DirectCast(gvData.Rows(i).FindControl("txtDeliveryDateAdd"), TextBox).Text
                        Dim mcx As String = DirectCast(gvData.Rows(i).FindControl("txtMcAdd"), TextBox).Text
                        Dim txtWO As TextBox = DirectCast(gvData.Rows(i).FindControl("txtWO"), TextBox)

                        'samakan nomor WO dahulu
                        If Wo_ = txtWO.Text And mc_ = mcx Then

                            If i > 0 Then
                                ' Start time dan finish time untuk P4 dan P5 tidak bisa berubah
                                If ddlProcessAdd.Text = "P4" Or ddlProcessAdd.Text = "P5" Then
                                    txtStartDateAdd = DirectCast(gvData.Rows(i).FindControl("txtStartDateAdd"), TextBox).Text
                                    txtStartTimeAdd = DirectCast(gvData.Rows(i).FindControl("txtStartTimeAdd"), TextBox).Text
                                    txtFinishDateAdd = DirectCast(gvData.Rows(i).FindControl("txtFinishDateAdd"), TextBox).Text
                                    txtFinishTimeAdd = DirectCast(gvData.Rows(i).FindControl("txtFinishTimeAdd"), TextBox).Text
                                Else
                                    If LastMC <> mcx Then
                                        txtStartDateAdd = DirectCast(gvData.Rows(i).FindControl("txtStartDateAdd"), TextBox).Text
                                        txtStartTimeAdd = DirectCast(gvData.Rows(i).FindControl("txtStartTimeAdd"), TextBox).Text
                                        txtFinishDateAdd = DirectCast(gvData.Rows(i).FindControl("txtFinishDateAdd"), TextBox).Text
                                        txtFinishTimeAdd = DirectCast(gvData.Rows(i).FindControl("txtFinishTimeAdd"), TextBox).Text
                                    Else

                                        txtStartDateAdd = DirectCast(gvData.Rows(i - 1).FindControl("txtStartDateAdd"), TextBox).Text
                                        txtStartTimeAdd = DirectCast(gvData.Rows(i - 1).FindControl("txtStartTimeAdd"), TextBox).Text
                                        txtFinishDateAdd = DirectCast(gvData.Rows(i - 1).FindControl("txtFinishDateAdd"), TextBox).Text
                                        txtFinishTimeAdd = DirectCast(gvData.Rows(i - 1).FindControl("txtFinishTimeAdd"), TextBox).Text
                                    End If
                                End If
                            Else

                                txtStartDateAdd = DirectCast(gvData.Rows(i).FindControl("txtStartDateAdd"), TextBox).Text
                                txtStartTimeAdd = DirectCast(gvData.Rows(i).FindControl("txtStartTimeAdd"), TextBox).Text
                                txtFinishDateAdd = DirectCast(gvData.Rows(i).FindControl("txtFinishDateAdd"), TextBox).Text
                                txtFinishTimeAdd = DirectCast(gvData.Rows(i).FindControl("txtFinishTimeAdd"), TextBox).Text
                            End If

                            'Cari Time P4
                            'If mc_ = mcx Then
                            '    For x As Integer = 0 To gvData.Rows.Count - 1
                            '        Dim Process As DropDownList = DirectCast(gvData.Rows(x).FindControl("ddlProcessAdd"), DropDownList)

                            '        If Process.Text = "P4" Or Process.Text = "P5" Then
                            '            TempStartDateP4 = DirectCast(gvData.Rows(x).FindControl("txtStartDateAdd"), TextBox).Text
                            '            TempStartTimeP4 = DirectCast(gvData.Rows(x).FindControl("txtStartTimeAdd"), TextBox).Text
                            '            TempFinishDateP4 = DirectCast(gvData.Rows(x).FindControl("txtFinishDateAdd"), TextBox).Text
                            '            TempFinishTimeP4 = DirectCast(gvData.Rows(x).FindControl("txtFinishTimeAdd"), TextBox).Text
                            '            TempMachineP4 = mc_
                            '        End If
                            '    Next
                            'End If

                            txtStartDateAdd = DirectCast(gvData.Rows(i).FindControl("txtStartDateAdd"), TextBox).Text
                            txtStartTimeAdd = DirectCast(gvData.Rows(i).FindControl("txtStartTimeAdd"), TextBox).Text
                            txtFinishDateAdd = DirectCast(gvData.Rows(i).FindControl("txtFinishDateAdd"), TextBox).Text
                            txtFinishTimeAdd = DirectCast(gvData.Rows(i).FindControl("txtFinishTimeAdd"), TextBox).Text

                            NewStartDate = txtStartDateAdd
                            NewStartTime = txtStartTimeAdd

                            Dim productionRepo As New ProductionPlanRepository

                            'Optimize P1
                            If ddlProcessAdd.Text = "P1" Then
                                TempWO = ""
                                If LastMC = mcx Then
                                    If Not String.IsNullOrWhiteSpace(TempStartDateP1) And Not String.IsNullOrWhiteSpace(TempStartTimeP1) Then
                                        NewStartDate = DirectCast(gvData.Rows(i).FindControl("txtStartDateAdd"), TextBox).Text
                                        NewStartTime = DirectCast(gvData.Rows(i).FindControl("txtStartTimeAdd"), TextBox).Text
                                        'kasih kondisi jika P1 startDate < dari TempStartDate P3 maka date P1 tidak berubah
                                        If Convert.ToDateTime(NewStartDate + " " + NewStartTime) < Convert.ToDateTime(TempStartDateP1 + " " + TempStartTimeP1) Then
                                        Else
                                            NewStartDate = TempStartDateP1
                                            NewStartTime = TempStartTimeP1
                                        End If
                                    End If
                                End If

                                btnCheckConflicted.Enabled = True

                                ArrayTotalTime = NewTotalTime.Split(":")
                                vshours = ArrayTotalTime(0)
                                vsmunite = ArrayTotalTime(1)
                                vsseconds = ArrayTotalTime(2)

                                TS = New TimeSpan(0, vshours, vsmunite, vsseconds)

                                todateTime = Convert.ToDateTime(NewStartDate + " " + NewStartTime)
                                NewFinishDate = todateTime.Add(TS).ToString("dd-MMM-yyyy")
                                NewFinishTime = todateTime.Add(TS).ToString("HH:mm:ss")

                                TempStartDateP2 = NewFinishDate
                                TempStartTimeP2 = NewFinishTime
                                TempWO = txtWO.Text

                                TempStartDateP3 = ""
                                TempStartTimeP3 = ""
                            End If

                            'Optimaze P2
                            If ddlProcessAdd.Text = "P2" Then

                                Dim vFinishDate As String = ""
                                Dim vFinishTime As String = ""

                                'jika ada P4/P5

                                'If (Not String.IsNullOrEmpty(TempStartDateP4) And Not String.IsNullOrEmpty(TempStartTimeP4) And Not String.IsNullOrEmpty(TempStartDateP2) And Not String.IsNullOrEmpty(TempStartTimeP2)) Then
                                '    If Convert.ToDateTime(TempStartDateP4 + " " + TempStartTimeP4) > Convert.ToDateTime(TempStartDateP2 + " " + TempStartTimeP2) AndAlso Convert.ToDateTime(TempStartDateP4 + " " + TempStartTimeP4) < Convert.ToDateTime(TempFinishDateP2 + " " + TempFinishTimeP2) And TempMachineP4 = mcx Then
                                '        NewFinishDate = TempStartDateP4
                                '        NewFinishTime = TempStartTimeP4
                                '    End If
                                'End If

                                'Jika StartDatetimeP1 > Lates FinishDatetimeP3, 
                                'Maka StartDateTime P2 tidak berubah
                                If Not String.IsNullOrEmpty(TempStartDateP2) And Not String.IsNullOrEmpty(TempStartTimeP2) Then
                                    NewStartDate = DirectCast(gvData.Rows(i).FindControl("txtStartDateAdd"), TextBox).Text
                                    NewStartTime = DirectCast(gvData.Rows(i).FindControl("txtStartTimeAdd"), TextBox).Text
                                    'kasih kondisi jika P1 startDate < dari TempStartDate P3 maka date P1 tidak berubah
                                    If Convert.ToDateTime(NewStartDate + " " + NewStartTime) < Convert.ToDateTime(TempStartDateP2 + " " + TempStartTimeP2) Then
                                    Else
                                        NewStartDate = TempStartDateP2
                                        NewStartTime = TempStartTimeP2
                                    End If
                                Else
                                    NewStartDate = TempStartDateP2
                                    NewStartTime = TempStartTimeP2
                                End If


                                'ambil total time dari p2 lalu tambahkan ke startdatetime
                                Dim ArrOldTotalTimeP2 As Array
                                Dim vFSechond As String = ""
                                Dim vFMunite As String = ""
                                Dim vHours As String = ""
                                Dim FHours As Integer = 0
                                Dim FMunite As Integer = 0
                                Dim FSechond As Integer = 0

                                Dim TSP2 As New TimeSpan()
                                ArrOldTotalTimeP2 = NewTotalTime.Split(":")
                                Dim pHours As Integer = ArrOldTotalTimeP2(0)
                                Dim pMunite As Integer = ArrOldTotalTimeP2(1)
                                Dim pSeconds As Integer = ArrOldTotalTimeP2(2)
                                TSP2 = New TimeSpan(0, pHours, pMunite, pSeconds)


                                Dim vstartdatetime As DateTime = Date.Parse(NewStartDate + " " + NewStartTime)

                                vFinishTime = vstartdatetime.Add(TSP2).ToString("HH:mm:ss")
                                FHours = Int16.Parse(vFinishTime.Substring(0, 2))
                                FMunite = Int16.Parse(vFinishTime.Substring(3, 2))
                                FSechond = Int16.Parse(vFinishTime.Substring(6, 2))

                                vFSechond = IIf(FSechond.ToString.Length = 1, "0" + FSechond.ToString, FSechond)
                                vFMunite = IIf(FMunite.ToString.Length = 1, "0" + FMunite.ToString, FMunite)
                                vHours = IIf(FHours.ToString.Length = 1, "0" + FHours.ToString, FHours)

                                NewFinishDate = vstartdatetime.Add(TSP2).ToString("dd-MMM-yyyy")
                                NewFinishTime = IIf(Len(FHours.ToString()) = 1, "0" & FHours.ToString(), FHours.ToString()) & ":" & vFMunite.ToString() & ":" & vFSechond.ToString()
                                isP3 = True

                                TempStartDateP3 = NewFinishDate
                                TempStartTimeP3 = NewFinishTime
                                TempStartDateP2 = TempStartDateP3
                                TempStartTimeP2 = TempStartTimeP3

                            End If

                            'Optimaze P3
                            If ddlProcessAdd.Text = "P3" Then

                                'jika FinishTime P2 < StartTime P4 maka StartTime P3 = FinishTime P2
                                If LastMC = mcx Then
                                    NewStartDate = TempStartDateP3
                                    NewStartTime = TempStartTimeP3
                                End If
                                'hitung 30 menit u/ p3
                                Dim ReturnCalcutale As String = productionRepo.CalculateTimePPIC(ddlProcessAdd.Text, 0, 0, 0, NewStartDate, NewStartTime, "", "", "", False, "", "")

                                Dim arrCal As Array
                                Dim vTime As String
                                Dim vFinishTime As String
                                Dim vFinishDate As String

                                arrCal = ReturnCalcutale.Split("|")
                                If arrCal.Length > 0 Then
                                    vTime = arrCal(0).ToString()
                                    vFinishDate = arrCal(1).ToString()
                                    vFinishTime = arrCal(2).ToString()


                                    NewTotalTime = vTime

                                    NewFinishDate = vFinishDate
                                    NewFinishTime = vFinishTime
                                End If

                                TempStartDateP1 = NewFinishDate
                                TempStartTimeP1 = NewFinishTime
                            End If

                            If ddlProcessAdd.Text = "P4" Or ddlProcessAdd.Text = "P5" Then
                                'TempStartDateP4 = txtStartDateAdd
                                'TempStartTimeP4 = txtStartTimeAdd

                                TempFinishDateP4 = txtFinishDateAdd
                                TempFinishTimeP4 = txtFinishTimeAdd

                                'TempStartDateP2 = TempFinishDateP4
                                'TempStartTimeP2 = TempFinishTimeP4

                                NewFinishDate = txtFinishDateAdd
                                NewFinishTime = txtFinishTimeAdd

                                'TempStartDateP3 = ""
                                'TempStartTimeP3 = ""
                            End If


                            Row = dt.NewRow

                            If Not String.IsNullOrEmpty(ddlProcessAdd.Text) Then

                                Dim lblNo As Label = DirectCast(gvData.Rows(i).FindControl("lblNo"), Label)
                                Dim lblPkTrProductionPlanId As Label = DirectCast(gvData.Rows(i).FindControl("lblPkTrProductionPlanId"), Label)
                                Dim lblProductionPlanCode As Label = DirectCast(gvData.Rows(i).FindControl("lblProductionPlanCode"), Label)
                                Dim txtCustomerAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtCustomerAdd"), TextBox)
                                Dim itemName As String
                                Dim itemCode As String

                                If ddlProcessAdd.Text = "P4" Or ddlProcessAdd.Text = "P5" Then
                                    itemName = ""
                                Else
                                    itemName = SelectedPlanText(DirectCast(gvData.Rows(i).FindControl("ddlProduct"), DropDownList))
                                    itemCode = If(itemName = "", "", ItemRepository.GetItemParentByItemName(itemName).ItemParentCode)
                                End If

                                Dim itemParent As MsItemParent = If(itemName = "", Nothing, ItemRepository.GetItemParentByItemCode(itemCode))
                                Dim itemCategory As New MsItemCategory
                                If (Not itemParent Is Nothing) Then
                                    itemCategory = ItemRepository.GetItemCategoryById(itemParent.Fk_MsItemCategory)
                                End If

                                Dim StockSO As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockSO"), Label).Text
                                Dim StockWH As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockWH"), Label).Text
                                Dim StockWP As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockWP"), Label).Text

                                Dim materialCode As String = DirectCast(gvData.Rows(i).FindControl("ddlMaterial"), DropDownList).SelectedValue
                                Dim materialName As String = SelectedPlanText(DirectCast(gvData.Rows(i).FindControl("ddlMaterial"), DropDownList))
                                Dim materialGrade As String = DirectCast(gvData.Rows(i).FindControl("lblGradeAdd"), Label).Text

                                Dim soNo As String = IIf(DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox).Text = "", Session("txtSalesOrderP4"), DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox).Text)
                                Dim pkSoId As Integer = If(soNo = "", 0, SalesOrderRepository.GetSalesOrderHeaderBySOCode(soNo).PK_TrSalesOrderHeader)

                                Dim soDetail As TrSalesOrderDetail = If(pkSoId = 0, Nothing, SalesOrderRepository.GetSalesOrderDetailById(pkSoId))
                                Dim msUom As MsUom = If(soDetail Is Nothing, Nothing, UomRepository.GetMsUomById(soDetail.Fk_MsUOM))

                                Dim hfToolingIdMale As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfToolingIdMale"), HiddenField)
                                Dim toolingMale As String = DirectCast(gvData.Rows(i).FindControl("txtMaleAdd"), TextBox).Text

                                Dim hfToolingIdFemale As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfToolingIdFemale"), HiddenField)
                                Dim toolingFemale As String = DirectCast(gvData.Rows(i).FindControl("txtFemaleAdd"), TextBox).Text


                                Dim mc As String = DirectCast(gvData.Rows(i).FindControl("txtMcAdd"), TextBox).Text
                                Dim hfMCId As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfMCId"), HiddenField)
                                Dim machine As MsMachineChamber = If(mc = "", New MsMachineChamber, MsMachineRepository.GetMachineByCode(mc))
                                Dim machineId As Long = If(mc = "", 0, machine.Pk_MsMachineChamber)

                                Dim hfChamberId As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfChamberId"), HiddenField)
                                Dim sChamber As String = machine.Fk_MsChamber.ToString
                                Dim txtSChamberAdd As String = DirectCast(gvData.Rows(i).FindControl("txtSChamberAdd"), TextBox).Text


                                Dim startDate As DateTime = CType(NewStartDate, DateTime)
                                Dim startTime As DateTime = CType(NewStartTime, DateTime)
                                Dim prodStartDate As DateTime = New DateTime(startDate.Year, startDate.Month, startDate.Day, startTime.Hour,
                                                                             startTime.Minute, startTime.Second)

                                Dim finishDate As DateTime = CType(NewFinishDate, DateTime)
                                Dim finishTime As DateTime = CType(NewFinishTime, DateTime)
                                Dim prodFinishDate As DateTime = New DateTime(finishDate.Year, finishDate.Month, finishDate.Day,
                                                                              finishTime.Hour, finishTime.Minute, finishTime.Second)

                                If ddeliveryDate = "" Then
                                    ddeliveryDate = "1900-01-01"
                                End If

                                Dim deliveryDate As DateTime = CType(ddeliveryDate, DateTime)

                                Dim remarks As String = DirectCast(gvData.Rows(i).FindControl("txtRemarkAdd"), TextBox).Text

                                If Not String.IsNullOrWhiteSpace(lblPkTrProductionPlanId.Text) Then
                                    Row(0) = Convert.ToInt64(lblPkTrProductionPlanId.Text)
                                End If
                                Row(1) = lblProductionPlanCode.Text
                                Row(2) = ddlProcessAdd.Text
                                Row(3) = txtSalesOrderNoAdd.Text
                                Row(4) = txtCustomerAdd.Text

                                Row(5) = itemCode
                                Row(6) = itemName
                                Row(7) = materialCode
                                Row(8) = materialName
                                Row(9) = materialGrade

                                Row(10) = qty

                                If (Not msUom Is Nothing) Then
                                    If msUom.pk_MsUoM > 0 Then
                                        Row(11) = msUom.UoMName
                                    End If
                                Else
                                    Row(11) = 0
                                End If

                                Row(12) = toolingMale 'toolingMale.ToolingName
                                Row(13) = toolingFemale ' toolingFemale.ToolingName
                                Row(14) = txtSChamberAdd
                                Row(15) = mc

                                Row(16) = cav
                                Row(17) = ct
                                Row(18) = prodStartDate
                                Row(19) = startDate.ToString("dd-MMM-yyyy")
                                Row(20) = startTime.ToString("HH:mm:ss")

                                Row(21) = prodFinishDate
                                Row(22) = finishDate.ToString("dd-MMM-yyyy")
                                Row(23) = finishTime.ToString("HH:mm:ss")
                                Row(24) = NewTotalTime
                                Row(25) = deliveryDate.ToString("dd-MMM-yyyy")

                                Row(26) = remarks

                                If ddlProcessAdd.Text = "P2" Then
                                    Row(27) = If(StockSO = "", 0, StockSO)  'TODO: sepertinya Qty + 10% Qty SO
                                    Row(28) = If(StockWH = "", 0, StockWH)
                                    Row(29) = If(StockWP = "", 0, StockWP)
                                Else
                                    Row(27) = 0
                                    Row(28) = 0
                                    Row(29) = 0
                                End If
                                Row(30) = Convert.ToInt64(lblNo.Text)
                                Row(31) = txtWO.Text
                                Row(32) = hfToolingIdMale.Value
                                Row(33) = hfToolingIdFemale.Value
                                Row(34) = hfChamberId.Value

                                dt.Rows.Add(Row)

                                If isP3 Then
                                    isP3 = False
                                End If
                            End If

                            LastMC = mcx

                            lastSONo = txtSalesOrderNoAdd.Text

                        End If

                    Next
                Next
            End If

            ViewState("dt") = dt
            ViewState("dtGrid") = dt
            gvData.DataSource = Nothing
            gvData.DataBind()
            gvData.DataSource = dt
            gvData.DataBind()

            RefreshTemp()
            ' btnSave.Enabled = True
        Catch ex As Exception
            MessageError(Me, "Error", ex.Message)
            ApplicationLogger.Error("btnPull_Click", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
            ErrMessagePlan(ex.Message)
        End Try
    End Sub

    Protected Sub btnCheckConflicted_Click(sender As Object, e As EventArgs) Handles btnCheckConflicted.Click
        Dim errorMsg As String = ""
        Try

            If gvData.Rows.Count > 0 Then
                ' Validate the package before CreateWO.  CreateWO mutates the grid and may
                ' otherwise move a standalone P4/P5 into the scheduling flow before the
                ' missing P1 is reported.
                errorMsg = CheckRequiredP1BeforeCreateWO()
                If errorMsg <> "" Then
                    MessageWarning(Me, errorMsg, "Warning!")
                    Exit Sub
                End If

                ' cetak WO
                CreateWO()

                RowColourGridNormal()
                'sortGrid(False) ' buat cek konflik waktu chamber & mesin, sort by MC
                'sortGrid(True) ' buat cek konflik chamber & mesin berbeda dalam 1 WO
                'RefreshTemp()

                ' add process function 
                errorMsg = CheckProcessSO()
                'ErrMessagePlan(errorMsg)

                errorMsg += CheckduplicateTooling()
                'ErrMessagePlan(errorMsg) 

                errorMsg += CheckP4P5()
                'ErrMessagePlan(errorMsg)

                errorMsg += CheckduplicateChamberAndMachine()
                'ErrMessagePlan(errorMsg)

                If errorMsg = "" Then
                    MessageSuccess(Me, "success", "Success!")
                    ' btnSave.Enabled = True
                Else
                    MessageWarning(Me, errorMsg, "Warning!")
                    Exit Sub
                    'btnSave.Enabled = False
                End If
            End If
            'SortOrderGrid()
        Catch ex As Exception
            'btnSave.Enabled = False
            MessageError(Me, "Error", ex.Message)
            ApplicationLogger.Error("btnCheckConflicted_Click", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Private Function CheckRequiredP1BeforeCreateWO() As String
        Dim hasP1ByPackage As New Dictionary(Of String, Boolean)(StringComparer.OrdinalIgnoreCase)
        Dim hasP4OrP5ByPackage As New Dictionary(Of String, Boolean)(StringComparer.OrdinalIgnoreCase)

        For i As Integer = 0 To gvData.Rows.Count - 1
            Dim so As String = DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox).Text.Trim()
            Dim machine As String = DirectCast(gvData.Rows(i).FindControl("txtMcAdd"), TextBox).Text.Trim()
            Dim process As String = DirectCast(gvData.Rows(i).FindControl("ddlProcessAdd"), DropDownList).Text.Trim().ToUpperInvariant()
            Dim packageKey As String = so & "|" & machine

            If Not hasP1ByPackage.ContainsKey(packageKey) Then
                hasP1ByPackage(packageKey) = False
                hasP4OrP5ByPackage(packageKey) = False
            End If

            If process = "P1" Then hasP1ByPackage(packageKey) = True
            If process = "P4" OrElse process = "P5" Then hasP4OrP5ByPackage(packageKey) = True
        Next

        For Each packageKey As String In hasP4OrP5ByPackage.Keys
            If hasP4OrP5ByPackage(packageKey) AndAlso Not hasP1ByPackage(packageKey) Then
                Return "Production process is incomplete: P1 is required before P4/P5 can be checked."
            End If
        Next

        Return ""
    End Function

    Private Sub CreateWO()
        Try
            Dim res As Boolean = False
            Dim strWOPlanCode As String
            Dim cCounter As New ClsCounter
            Dim strCodePlanCode As String
            Dim woByPackage As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)

            'datatable init
            Dim dt As DataTable = New DataTable
            Dim Row As DataRow
            dt.Columns.Add("Pk_TrProductionPlan", GetType(Int64))
            dt.Columns.Add("ProductionPlanCode", GetType(String))
            dt.Columns.Add("ProductionPlanProcess", GetType(String))
            dt.Columns.Add("SalesOrderCode", GetType(String))
            dt.Columns.Add("Customer", GetType(String))

            dt.Columns.Add("ItemCode", GetType(String))
            dt.Columns.Add("ItemName", GetType(String))
            dt.Columns.Add("MaterialCode", GetType(String))
            dt.Columns.Add("MaterialName", GetType(String))
            dt.Columns.Add("Grade", GetType(String))
            dt.Columns.Add("Quantity", GetType(String))

            dt.Columns.Add("Unit", GetType(String))
            dt.Columns.Add("ToolingMale", GetType(String))
            dt.Columns.Add("ToolingFemale", GetType(String))
            dt.Columns.Add("ChamberCode", GetType(String))
            dt.Columns.Add("MC", GetType(String))

            dt.Columns.Add("Cavity", GetType(String))
            dt.Columns.Add("CycleTime", GetType(String))
            dt.Columns.Add("ProdPlanStartDateTime", GetType(DateTime))
            dt.Columns.Add("StartDate", GetType(String))
            dt.Columns.Add("StartTime", GetType(String))

            dt.Columns.Add("ProdPlanFinishDateTime", GetType(DateTime))
            dt.Columns.Add("FinishDate", GetType(String))
            dt.Columns.Add("FinishTime", GetType(String))
            dt.Columns.Add("TotalTime", GetType(String))
            dt.Columns.Add("DeliveryDate", GetType(String))

            dt.Columns.Add("Remarks", GetType(String))
            dt.Columns.Add("StockSO", GetType(String))
            dt.Columns.Add("StockWH", GetType(String))
            dt.Columns.Add("StockWP", GetType(String))
            dt.Columns.Add("RowNumber", GetType(Int64))
            dt.Columns.Add("WorkOrderCode", GetType(String))

            dt.Columns.Add("Fk_MsMaleTooling", GetType(String))
            dt.Columns.Add("Fk_MsFemaleTooling", GetType(String))
            dt.Columns.Add("Fk_MsSteamChamber", GetType(String))

            For i = 0 To gvData.Rows.Count - 1
                Dim NewTotalTime As String = DirectCast(gvData.Rows(i).FindControl("txtTotalTimeAdd"), TextBox).Text
                Dim txtSalesOrderNoAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox)
                Dim ddlProcessAdd As DropDownList = DirectCast(gvData.Rows(i).FindControl("ddlProcessAdd"), DropDownList)
                Dim cav As String = DirectCast(gvData.Rows(i).FindControl("txtCavAdd"), TextBox).Text
                Dim ct As String = DirectCast(gvData.Rows(i).FindControl("txtCtAdd"), TextBox).Text
                Dim qtyadd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtQtyAdd"), TextBox)
                Dim qty As Integer = If(qtyadd.Text = "", 0, CType(qtyadd.Text, Integer))
                Dim QtySO As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockSO"), Label).Text
                Dim QtyWO As String = DirectCast(gvData.Rows(i).FindControl("lblQty"), Label).Text
                Dim ddeliveryDate As String = DirectCast(gvData.Rows(i).FindControl("txtDeliveryDateAdd"), TextBox).Text
                Dim mcx As String = DirectCast(gvData.Rows(i).FindControl("txtMcAdd"), TextBox).Text
                Dim txtWO As TextBox = DirectCast(gvData.Rows(i).FindControl("txtWO"), TextBox)
                Dim hdnWO As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfWO"), HiddenField)

                Dim NewStartDate As String = DirectCast(gvData.Rows(i).FindControl("txtStartDateAdd"), TextBox).Text
                Dim NewStartTime As String = DirectCast(gvData.Rows(i).FindControl("txtStartTimeAdd"), TextBox).Text
                Dim NewFinishDate As String = DirectCast(gvData.Rows(i).FindControl("txtFinishDateAdd"), TextBox).Text
                Dim NewFinishTime As String = DirectCast(gvData.Rows(i).FindControl("txtFinishTimeAdd"), TextBox).Text
                Dim lblNo As Label = DirectCast(gvData.Rows(i).FindControl("lblNo"), Label)
                Dim lblPkTrProductionPlanId As Label = DirectCast(gvData.Rows(i).FindControl("lblPkTrProductionPlanId"), Label)
                'Dim lblProductionPlanCode As Label = DirectCast(gvData.Rows(i).FindControl("lblProductionPlanCode"), Label)
                Dim txtCustomerAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtCustomerAdd"), TextBox)
                Dim itemName As String
                Dim itemCode As String

                Dim itemParent As MsItemParent = If(itemName = "", Nothing, ItemRepository.GetItemParentByItemCode(itemCode))
                Dim itemCategory As New MsItemCategory
                If (Not itemParent Is Nothing) Then
                    itemCategory = ItemRepository.GetItemCategoryById(itemParent.Fk_MsItemCategory)
                End If

                Dim StockSO As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockSO"), Label).Text
                Dim StockWH As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockWH"), Label).Text
                Dim StockWP As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockWP"), Label).Text

                Dim materialCode As String = DirectCast(gvData.Rows(i).FindControl("ddlMaterial"), DropDownList).SelectedValue
                Dim materialName As String = DirectCast(gvData.Rows(i).FindControl("ddlMaterial"), DropDownList).Text
                Dim materialGrade As String = DirectCast(gvData.Rows(i).FindControl("lblGradeAdd"), Label).Text

                Dim soNo As String = IIf(DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox).Text = "", Session("txtSalesOrderP4"), DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox).Text)
                Dim pkSoId As Integer = If(soNo = "", 0, SalesOrderRepository.GetSalesOrderHeaderBySOCode(soNo).PK_TrSalesOrderHeader)

                Dim soDetail As TrSalesOrderDetail = If(pkSoId = 0, Nothing, SalesOrderRepository.GetSalesOrderDetailById(pkSoId))
                Dim msUom As MsUom = If(soDetail Is Nothing, Nothing, UomRepository.GetMsUomById(soDetail.Fk_MsUOM))

                Dim hfToolingIdMale As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfToolingIdMale"), HiddenField)
                Dim toolingMale As String = DirectCast(gvData.Rows(i).FindControl("txtMaleAdd"), TextBox).Text

                Dim hfToolingIdFemale As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfToolingIdFemale"), HiddenField)
                Dim toolingFemale As String = DirectCast(gvData.Rows(i).FindControl("txtFemaleAdd"), TextBox).Text


                Dim mc As String = DirectCast(gvData.Rows(i).FindControl("txtMcAdd"), TextBox).Text
                Dim hfMCId As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfMCId"), HiddenField)
                Dim machine As MsMachineChamber = If(mc = "", New MsMachineChamber, MsMachineRepository.GetMachineByCode(mc))
                Dim machineId As Long = If(mc = "", 0, machine.Pk_MsMachineChamber)

                Dim hfChamberId As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfChamberId"), HiddenField)
                Dim sChamber As String = machine.Fk_MsChamber.ToString
                Dim txtSChamberAdd As String = DirectCast(gvData.Rows(i).FindControl("txtSChamberAdd"), TextBox).Text


                Dim startDate As DateTime = CType(NewStartDate, DateTime)
                Dim startTime As DateTime = CType(NewStartTime, DateTime)
                Dim prodStartDate As DateTime = New DateTime(startDate.Year, startDate.Month, startDate.Day, startTime.Hour,
                                                                     startTime.Minute, startTime.Second)

                Dim finishDate As DateTime = CType(NewFinishDate, DateTime)
                Dim finishTime As DateTime = CType(NewFinishTime, DateTime)
                Dim prodFinishDate As DateTime = New DateTime(finishDate.Year, finishDate.Month, finishDate.Day,
                                                                      finishTime.Hour, finishTime.Minute, finishTime.Second)

                If ddeliveryDate = "" Then
                    ddeliveryDate = "1900-01-01"
                End If

                Dim deliveryDate As DateTime = CType(ddeliveryDate, DateTime)

                Dim remarks As String = DirectCast(gvData.Rows(i).FindControl("txtRemarkAdd"), TextBox).Text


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
                Dim packageKey As String = txtSalesOrderNoAdd.Text.Trim() & "|" & mcx
                Dim existingWO As String = txtWO.Text.Trim()
                If existingWO <> "" Then
                    strWOPlanCode = existingWO
                    woByPackage(packageKey) = existingWO
                ElseIf woByPackage.ContainsKey(packageKey) Then
                    strWOPlanCode = woByPackage(packageKey)
                Else
                    If Not cCounter.RunningNumberWO(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If

                    strWOPlanCode = cCounter.Result
                    If Not cCounter.SetCounter(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If
                    woByPackage(packageKey) = strWOPlanCode
                End If

                Row = dt.NewRow
                Dim repoItem = New ItemRepository
                Dim trProdPlan As New TrProductionPlan

                If Not String.IsNullOrWhiteSpace(lblPkTrProductionPlanId.Text) Then
                    Row(0) = Convert.ToInt64(lblPkTrProductionPlanId.Text)
                End If
                Row(1) = strCodePlanCode
                Row(2) = ddlProcessAdd.Text
                Row(3) = txtSalesOrderNoAdd.Text
                Row(4) = txtCustomerAdd.Text

                Row(5) = itemCode
                Row(6) = itemName
                Row(7) = materialCode
                Row(8) = materialName
                Row(9) = materialGrade

                Row(10) = qty

                If (Not msUom Is Nothing) Then
                    If msUom.pk_MsUoM > 0 Then
                        Row(11) = msUom.UoMName
                    End If
                Else
                    Row(11) = 0
                End If

                Row(12) = toolingMale
                Row(13) = toolingFemale
                Row(14) = txtSChamberAdd
                Row(15) = mc

                Row(16) = cav
                Row(17) = ct
                Row(18) = prodStartDate
                Row(19) = startDate.ToString("dd-MMM-yyyy")
                Row(20) = startTime.ToString("HH:mm:ss")

                Row(21) = prodFinishDate
                Row(22) = finishDate.ToString("dd-MMM-yyyy")
                Row(23) = finishTime.ToString("HH:mm:ss")
                Row(24) = NewTotalTime
                Row(25) = deliveryDate.ToString("dd-MMM-yyyy")

                Row(26) = remarks

                If ddlProcessAdd.Text = "P2" Then
                    Row(27) = If(StockSO = "", 0, StockSO)  'TODO: sepertinya Qty + 10% Qty SO
                    Row(28) = If(StockWH = "", 0, StockWH)
                    Row(29) = If(StockWP = "", 0, StockWP)
                Else
                    Row(27) = 0
                    Row(28) = 0
                    Row(29) = 0
                End If
                Row(30) = Convert.ToInt64(lblNo.Text)
                Row(31) = strWOPlanCode
                Row(32) = hfToolingIdMale.Value
                Row(33) = hfToolingIdFemale.Value
                Row(34) = hfChamberId.Value

                dt.Rows.Add(Row)

            Next

            If dt.Rows.Count > 0 Then
                ViewState("dtGrid") = dt
                ViewState("dt") = dt
                gvData.DataSource = dt
                gvData.DataBind()
            End If
            RefreshTemp()
        Catch ex As Exception
            MessageError(Me, "Error", ex.Message)
            ApplicationLogger.Error("btnCheckConflicted_Click", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    'Protected Sub btnSplit_Click(sender As Object, e As EventArgs) Handles btnSplit.Click
    '    Split()
    '    RefreshTemp()
    'End Sub
    Private Sub Split()
        Try

            Dim Row As DataRow
            Dim dt As DataTable = New DataTable
            dt.Columns.Add("Pk_TrProductionPlan", GetType(Int64))
            dt.Columns.Add("ProductionPlanCode", GetType(String))
            dt.Columns.Add("ProductionPlanProcess", GetType(String))
            dt.Columns.Add("SalesOrderCode", GetType(String))
            dt.Columns.Add("Customer", GetType(String))

            dt.Columns.Add("ItemCode", GetType(String))
            dt.Columns.Add("ItemName", GetType(String))
            dt.Columns.Add("MaterialCode", GetType(String))
            dt.Columns.Add("MaterialName", GetType(String))
            dt.Columns.Add("Grade", GetType(String))
            dt.Columns.Add("Quantity", GetType(String))

            dt.Columns.Add("Unit", GetType(String))
            dt.Columns.Add("ToolingMale", GetType(String))
            dt.Columns.Add("ToolingFemale", GetType(String))
            dt.Columns.Add("ChamberCode", GetType(String))
            dt.Columns.Add("MC", GetType(String))

            dt.Columns.Add("Cavity", GetType(String))
            dt.Columns.Add("CycleTime", GetType(String))
            dt.Columns.Add("ProdPlanStartDateTime", GetType(DateTime))
            dt.Columns.Add("StartDate", GetType(String))
            dt.Columns.Add("StartTime", GetType(String))

            dt.Columns.Add("ProdPlanFinishDateTime", GetType(DateTime))
            dt.Columns.Add("FinishDate", GetType(String))
            dt.Columns.Add("FinishTime", GetType(String))
            dt.Columns.Add("TotalTime", GetType(String))
            dt.Columns.Add("DeliveryDate", GetType(String))


            dt.Columns.Add("Remarks", GetType(String))
            dt.Columns.Add("StockSO", GetType(String))
            dt.Columns.Add("StockWH", GetType(String))
            dt.Columns.Add("StockWP", GetType(String))
            dt.Columns.Add("No", GetType(Int64))
            dt.Columns.Add("WorkOrderCode", GetType(String))

            dt.Columns.Add("Fk_MsMaleTooling", GetType(String))
            dt.Columns.Add("Fk_MsFemaleTooling", GetType(String))
            dt.Columns.Add("Fk_MsSteamChamber", GetType(String))

            'Tampung Old Total Time P2
            Dim OldTotalTimeP2 As String = ""
            'tampung finish time  
            Dim txtFinishDateAdd As String
            Dim txtFinishTimeAdd As String
            Dim NewStartDate As String = ""
            Dim NewStartTime As String = ""
            Dim TempStartDateP1 As String
            Dim TempStartTimeP1 As String
            Dim TempStartDateP2 As String
            Dim TempStartTimeP2 As String
            Dim TempFinishDateP2 As String
            Dim TempFinishTimeP2 As String
            Dim TempStartDateP3 As String
            Dim TempStartTimeP3 As String
            Dim TempFinishDateP3 As String
            Dim TempFinishTimeP3 As String

            Dim TempStartDateP4 As String
            Dim TempStartTimeP4 As String
            Dim TempFinishDateP4 As String
            Dim TempFinishTimeP4 As String
            Dim TempMachineP4 As String
            Dim TempWOP4 As String

            Dim TempStartDateP4_ As String
            Dim TempStartTimeP4_ As String
            Dim TempFinishDateP4_ As String
            Dim TempFinishTimeP4_ As String

            Dim isSplit As Boolean = False
            Dim TotalTSP2 As New TimeSpan()

            'get new finish date  
            Dim vFSechond As String = ""
            Dim vFMunite As String = ""
            Dim vHours As String = ""
            Dim FHours As Integer = 0
            Dim FMunite As Integer = 0
            Dim FSechond As Integer = 0
            Dim vFinishTime As String = ""

            Dim NewQty, NewQty2 As Decimal

            'ambil nomor WO dahulu yg start timenya lbh awal, lalu loop per nomor WO/grouping
            ' Grouping WO dahulu
            Dim DTWorkOrder As New DataTable
            Dim DTWorkOrder_ As New DataTable
            Dim Row2_ As DataRow
            Dim Row_ As DataRow
            Dim LastWO As String = ""
            Dim WOSplit As String = ""
            DTWorkOrder.Columns.Add("WorkOrderCode", GetType(String))
            DTWorkOrder.Columns.Add("MC", GetType(String))
            DTWorkOrder_.Columns.Add("WorkOrderCode", GetType(String))
            DTWorkOrder_.Columns.Add("ProductionPlanProcess", GetType(String))
            DTWorkOrder_.Columns.Add("StartDate", GetType(String))
            DTWorkOrder_.Columns.Add("StartTime", GetType(String))
            DTWorkOrder_.Columns.Add("FinishDate", GetType(String))
            DTWorkOrder_.Columns.Add("FinishTime", GetType(String))

            For a As Integer = 0 To gvData.Rows.Count - 1

                Dim WO_ As TextBox = DirectCast(gvData.Rows(a).FindControl("txtWO"), TextBox)
                Dim MC_ As TextBox = DirectCast(gvData.Rows(a).FindControl("txtMcAdd"), TextBox)

                If LastWO <> WO_.Text Then

                    Row_ = DTWorkOrder.NewRow

                    Row_(0) = WO_.Text
                    Row_(1) = MC_.Text
                    LastWO = WO_.Text
                    DTWorkOrder.DefaultView.Sort = "WorkOrderCode ASC"
                    If DTWorkOrder.DefaultView.Find(WO_.Text) = -1 Then
                        'The ID value does not exist.
                        DTWorkOrder.Rows.Add(Row_)
                    Else
                        'At least one row exists with that ID value.
                    End If
                End If

                Dim ddlProcessAdd_ As DropDownList = DirectCast(gvData.Rows(a).FindControl("ddlProcessAdd"), DropDownList)
                Dim txtStartDateAdd_ As String = DirectCast(gvData.Rows(a).FindControl("txtStartDateAdd"), TextBox).Text
                Dim txtStartTimeAdd_ As String = DirectCast(gvData.Rows(a).FindControl("txtStartTimeAdd"), TextBox).Text

                Dim txtFinishDateAdd_ As String = DirectCast(gvData.Rows(a).FindControl("txtFinishDateAdd"), TextBox).Text
                Dim txtFinishTimeAdd_ As String = DirectCast(gvData.Rows(a).FindControl("txtFinishTimeAdd"), TextBox).Text

                Row2_ = DTWorkOrder_.NewRow
                Row2_(0) = WO_.Text
                Row2_(1) = ddlProcessAdd_.Text
                Row2_(2) = txtStartDateAdd_
                Row2_(3) = txtStartTimeAdd_
                Row2_(4) = txtFinishDateAdd_
                Row2_(5) = txtFinishTimeAdd_
                DTWorkOrder_.DefaultView.Sort = "WorkOrderCode ASC"
                If DTWorkOrder_.DefaultView.Find(WO_.Text) = -1 Then
                    DTWorkOrder_.Rows.Add(Row2_)
                End If
            Next

            For i As Integer = gvData.Rows.Count - 1 To 0 Step -1

                Dim mcx As String = DirectCast(gvData.Rows(i).FindControl("txtMcAdd"), TextBox).Text
                Dim txtWO As TextBox = DirectCast(gvData.Rows(i).FindControl("txtWO"), TextBox)

                Dim NewTotalTime As String = DirectCast(gvData.Rows(i).FindControl("txtTotalTimeAdd"), TextBox).Text
                Dim txtSalesOrderNoAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox)
                Dim ddlProcessAdd As DropDownList = DirectCast(gvData.Rows(i).FindControl("ddlProcessAdd"), DropDownList)
                Dim cav As String = DirectCast(gvData.Rows(i).FindControl("txtCavAdd"), TextBox).Text
                Dim ct As String = DirectCast(gvData.Rows(i).FindControl("txtCtAdd"), TextBox).Text
                Dim qtyadd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtQtyAdd"), TextBox)
                Dim qty As Integer = If(qtyadd.Text = "", 0, CType(qtyadd.Text, Integer))
                Dim QtySO As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockSO"), Label).Text
                Dim QtyWO As String = DirectCast(gvData.Rows(i).FindControl("lblQty"), Label).Text

                txtFinishDateAdd = DirectCast(gvData.Rows(i).FindControl("txtFinishDateAdd"), TextBox).Text
                txtFinishTimeAdd = DirectCast(gvData.Rows(i).FindControl("txtFinishTimeAdd"), TextBox).Text

                Dim txtStartDateAdd As String = DirectCast(gvData.Rows(i).FindControl("txtStartDateAdd"), TextBox).Text
                Dim txtStartTimeAdd As String = DirectCast(gvData.Rows(i).FindControl("txtStartTimeAdd"), TextBox).Text

                Dim NewFinishDate As String = DirectCast(gvData.Rows(i).FindControl("txtFinishDateAdd"), TextBox).Text
                Dim NewFinishTime As String = DirectCast(gvData.Rows(i).FindControl("txtFinishTimeAdd"), TextBox).Text

                NewStartDate = txtStartDateAdd
                NewStartTime = txtStartTimeAdd
                NewQty = qty


                If ddlProcessAdd.Text = "P1" Then
                    TempStartDateP1 = txtStartDateAdd
                    TempStartTimeP1 = txtStartTimeAdd

                    ' tampung last P3
                    TempStartDateP3 = ""
                    TempStartTimeP3 = ""

                    NewQty = 0
                    NewQty2 = 0
                    qty = 0
                End If

                'potong/split
                If ddlProcessAdd.Text = "P4" Or ddlProcessAdd.Text = "P5" Then
                    TempStartDateP4 = txtStartDateAdd
                    TempStartTimeP4 = txtStartTimeAdd
                    TempFinishDateP4 = txtFinishDateAdd
                    TempFinishTimeP4 = txtFinishTimeAdd
                    TempMachineP4 = mcx
                    TempWOP4 = DirectCast(gvData.Rows(i).FindControl("hfWO"), HiddenField).Value

                    TempStartDateP4_ = txtStartDateAdd
                    TempStartTimeP4_ = txtStartTimeAdd
                    TempFinishDateP4_ = txtFinishDateAdd
                    TempFinishTimeP4_ = txtFinishTimeAdd
                End If

                If ddlProcessAdd.Text = "P2" Then
                    TempStartDateP2 = DirectCast(gvData.Rows(i).FindControl("txtStartDateAdd"), TextBox).Text
                    TempStartTimeP2 = DirectCast(gvData.Rows(i).FindControl("txtStartTimeAdd"), TextBox).Text
                    TempFinishDateP2 = DirectCast(gvData.Rows(i).FindControl("txtFinishDateAdd"), TextBox).Text
                    TempFinishTimeP2 = DirectCast(gvData.Rows(i).FindControl("txtFinishTimeAdd"), TextBox).Text

                    If (Not String.IsNullOrEmpty(TempStartDateP4) And Not String.IsNullOrEmpty(TempStartTimeP4)) And (Not String.IsNullOrEmpty(TempStartDateP4_) And Not String.IsNullOrEmpty(TempStartTimeP4_)) Then

                        NewFinishDate = DirectCast(gvData.Rows(i).FindControl("txtFinishDateAdd"), TextBox).Text
                        NewFinishTime = DirectCast(gvData.Rows(i).FindControl("txtFinishTimeAdd"), TextBox).Text

                        'cari datetime P1 u/ split
                        Dim myRowsP1() As DataRow
                        Dim _startDateP1 As String
                        Dim _startTimeP1 As String

                        myRowsP1 = DTWorkOrder_.Select("ProductionPlanProcess = 'P1' AND WorkOrderCode = '" + txtWO.Text + "'")
                        If myRowsP1.Length > 0 Then
                            _startDateP1 = myRowsP1(0)("StartDate")
                            _startTimeP1 = myRowsP1(0)("startTime")
                        End If

                        'cari kondisi between startdate P1 and startdate P3, P2
                        'If Not String.IsNullOrEmpty(_startDateP1) And Not String.IsNullOrEmpty(_startTimeP1) And Not String.IsNullOrEmpty(TempStartDateP3) And Not String.IsNullOrEmpty(TempStartTimeP3) And Not String.IsNullOrEmpty(_startDateP1) And Not String.IsNullOrEmpty(_startTimeP1) Then
                        If Convert.ToDateTime(TempStartDateP4_ + " " + TempStartTimeP4_) > Convert.ToDateTime(TempStartDateP2 + " " + TempStartTimeP2) AndAlso Convert.ToDateTime(TempStartDateP4_ + " " + TempStartTimeP4_) < Convert.ToDateTime(TempFinishDateP2 + " " + TempFinishTimeP2) And TempMachineP4 = mcx And TempWOP4 = txtWO.Text Then

                            NewFinishDate = TempStartDateP4_
                            NewFinishTime = TempStartTimeP4_

                            WOSplit = TempWOP4
                            ' pengurangan time p2
                            OldTotalTimeP2 = NewTotalTime

                            'new total time P2 split
                            Dim todateTime As DateTime = Convert.ToDateTime(NewFinishDate + " " + NewFinishTime)
                            Dim fromdateTime As DateTime = Convert.ToDateTime(NewStartDate + " " + NewStartTime)

                            Dim totalTime As Double = (todateTime - fromdateTime).TotalSeconds

                            If totalTime > 0 Then
                                Dim hours As Integer = (todateTime - fromdateTime).Hours
                                Dim munite As Integer = (todateTime - fromdateTime).Minutes
                                Dim seconds As Integer = (todateTime - fromdateTime).Seconds
                                Dim totalhour As String = (IIf(Len(hours.ToString()) = 1, "0" & hours.ToString(), hours.ToString()) + ":" + IIf(Len(munite.ToString()) = 1, "0" & munite.ToString(), munite.ToString()) + ":" + IIf(Len(seconds.ToString()) = 1, "0" & seconds.ToString(), seconds.ToString()))

                                NewTotalTime = totalhour

                                Dim res As Decimal = Convert.ToDouble(totalTime) / Convert.ToInt64(ct)

                                NewQty = res * Convert.ToInt64(cav)

                                NewQty2 = qty - NewQty
                                'insert sisa QTY ke New row untuk menghitung time
                                If NewQty2 > 0 Then
                                    'isSplit condition
                                    isSplit = True
                                    Dim ArrOldTotalTimeP2 As Array
                                    Dim TSP2 As New TimeSpan()
                                    ArrOldTotalTimeP2 = OldTotalTimeP2.Split(":")
                                    Dim pHours As Integer = ArrOldTotalTimeP2(0)
                                    Dim pMunite As Integer = ArrOldTotalTimeP2(1)
                                    Dim pSeconds As Integer = ArrOldTotalTimeP2(2)
                                    TSP2 = New TimeSpan(0, pHours, pMunite, pSeconds)

                                    Dim TSP2_ As New TimeSpan()
                                    ArrOldTotalTimeP2 = totalhour.Split(":")
                                    Dim pHours_ As Integer = ArrOldTotalTimeP2(0)
                                    Dim pMunite_ As Integer = ArrOldTotalTimeP2(1)
                                    Dim pSeconds_ As Integer = ArrOldTotalTimeP2(2)
                                    TSP2_ = New TimeSpan(0, pHours_, pMunite_, pSeconds_)

                                    TotalTSP2 = TSP2 - TSP2_

                                    NewQty = qty - NewQty2
                                    ' hitung ulang time berdasarkan qty 
                                    Dim iSecond As Double = NewQty / Int32.Parse(cav) * Int32.Parse(ct)
                                    Dim iSpan As TimeSpan = TimeSpan.FromSeconds(iSecond)
                                    Dim TS As New TimeSpan()
                                    Dim TotalTimeAdd As String = String.Format("{0:D2}:{1:D2}:{2:D2}", iSpan.Hours, iSpan.Minutes, iSpan.Seconds)
                                    Dim vTotalTime As Array = TotalTimeAdd.Split(":")
                                    Dim vshours As Integer = vTotalTime(0)
                                    Dim vsmunite As Integer = vTotalTime(1)
                                    Dim vsseconds As Integer = vTotalTime(2)

                                    Dim vstartdatetime As DateTime = Date.Parse(NewStartDate + " " + NewStartTime)
                                    TS = New TimeSpan(0, vshours, vsmunite, vsseconds)

                                    vFinishTime = vstartdatetime.Add(TS).ToString("HH:mm:ss")
                                    FHours = Int16.Parse(vFinishTime.Substring(0, 2))
                                    FMunite = Int16.Parse(vFinishTime.Substring(3, 2))
                                    FSechond = Int16.Parse(vFinishTime.Substring(6, 2))

                                    vFSechond = IIf(FSechond.ToString.Length = 1, "0" + FSechond.ToString, FSechond)
                                    vFMunite = IIf(FMunite.ToString.Length = 1, "0" + FMunite.ToString, FMunite)
                                    vHours = IIf(FHours.ToString.Length = 1, "0" + FHours.ToString, FHours)

                                    NewTotalTime = TotalTimeAdd
                                    NewFinishDate = vstartdatetime.Add(TS).ToString("dd-MMM-yyyy")
                                    NewFinishTime = IIf(Len(FHours.ToString()) = 1, "0" & FHours.ToString(), FHours.ToString()) & ":" & vFMunite.ToString() & ":" & vFSechond.ToString()
                                    'TempStartDateP4 = NewFinishDate
                                    'TempStartTimeP4 = NewFinishTime
                                End If
                            Else
                                'Back to old date  
                                NewStartDate = TempFinishDateP4
                                NewStartTime = TempFinishTimeP4

                                ' hitung ulang time berdasarkan qty 
                                Dim iSecond As Double = Int32.Parse(QtyWO) / Int32.Parse(cav) * Int32.Parse(ct)
                                Dim iSpan As TimeSpan = TimeSpan.FromSeconds(iSecond)
                                Dim TS As New TimeSpan()
                                Dim TotalTimeAdd As String = String.Format("{0:D2}:{1:D2}:{2:D2}", iSpan.Hours, iSpan.Minutes, iSpan.Seconds)
                                Dim vTotalTime As Array = TotalTimeAdd.Split(":")
                                Dim vshours As Integer = vTotalTime(0)
                                Dim vsmunite As Integer = vTotalTime(1)
                                Dim vsseconds As Integer = vTotalTime(2)

                                Dim vstartdatetime As DateTime = Date.Parse(NewStartDate + " " + NewStartTime)
                                TS = New TimeSpan(0, vshours, vsmunite, vsseconds)

                                vFinishTime = vstartdatetime.Add(TS).ToString("HH:mm:ss")
                                FHours = Int16.Parse(vFinishTime.Substring(0, 2))
                                FMunite = Int16.Parse(vFinishTime.Substring(3, 2))
                                FSechond = Int16.Parse(vFinishTime.Substring(6, 2))

                                vFSechond = IIf(FSechond.ToString.Length = 1, "0" + FSechond.ToString, FSechond)
                                vFMunite = IIf(FMunite.ToString.Length = 1, "0" + FMunite.ToString, FMunite)
                                vHours = IIf(FHours.ToString.Length = 1, "0" + FHours.ToString, FHours)

                                NewTotalTime = TotalTimeAdd
                                NewFinishDate = vstartdatetime.Add(TS).ToString("dd MMMM yyyy")
                                NewFinishTime = IIf(Len(FHours.ToString()) = 1, "0" & FHours.ToString(), FHours.ToString()) & ":" & vFMunite.ToString() & ":" & vFSechond.ToString()
                                TempStartDateP4 = NewFinishDate
                                TempStartTimeP4 = NewFinishTime
                            End If
                        Else
                            'If Not String.IsNullOrEmpty(TempFinishDateP4_) And Not String.IsNullOrEmpty(TempFinishTimeP4_) Then
                            '    NewStartDate = TempFinishDateP4_
                            '    NewStartTime = TempFinishTimeP4_
                            'Else

                            NewStartDate = DirectCast(gvData.Rows(i - 1).FindControl("txtFinishDateAdd"), TextBox).Text
                            NewStartTime = DirectCast(gvData.Rows(i - 1).FindControl("txtFinishTimeAdd"), TextBox).Text
                            'End If

                            ' hitung ulang time berdasarkan qty 
                            Dim iSecond As Double = Int32.Parse(QtyWO) / Int32.Parse(cav) * Int32.Parse(ct)
                            Dim iSpan As TimeSpan = TimeSpan.FromSeconds(iSecond)
                            Dim TS As New TimeSpan()
                            Dim TotalTimeAdd As String = String.Format("{0:D2}:{1:D2}:{2:D2}", iSpan.Hours, iSpan.Minutes, iSpan.Seconds)
                            Dim vTotalTime As Array = TotalTimeAdd.Split(":")
                            Dim vshours As Integer = vTotalTime(0)
                            Dim vsmunite As Integer = vTotalTime(1)
                            Dim vsseconds As Integer = vTotalTime(2)

                            Dim vstartdatetime As DateTime = Date.Parse(NewStartDate + " " + NewStartTime)
                            TS = New TimeSpan(0, vshours, vsmunite, vsseconds)

                            vFinishTime = vstartdatetime.Add(TS).ToString("HH:mm:ss")
                            FHours = Int16.Parse(vFinishTime.Substring(0, 2))
                            FMunite = Int16.Parse(vFinishTime.Substring(3, 2))
                            FSechond = Int16.Parse(vFinishTime.Substring(6, 2))

                            vFSechond = IIf(FSechond.ToString.Length = 1, "0" + FSechond.ToString, FSechond)

                            vFMunite = IIf(FMunite.ToString.Length = 1, "0" + FMunite.ToString, FMunite)

                            vHours = IIf(FHours.ToString.Length = 1, "0" + FHours.ToString, FHours)

                            NewTotalTime = TotalTimeAdd
                            NewFinishDate = vstartdatetime.Add(TS).ToString("dd-MMM-yyyy")
                            NewFinishTime = IIf(Len(FHours.ToString()) = 1, "0" & FHours.ToString(), FHours.ToString()) & ":" & vFMunite.ToString() & ":" & vFSechond.ToString()
                            TempStartDateP4 = NewFinishDate
                            TempStartTimeP4 = NewFinishTime
                        End If
                        'End If
                    End If
                End If

                'normalisasi p3 ditambah 30 menit dari start date
                If ddlProcessAdd.Text = "P3" Then

                    TempStartDateP3 = txtStartDateAdd
                    TempStartTimeP3 = txtStartTimeAdd
                    TempFinishDateP3 = DirectCast(gvData.Rows(i).FindControl("txtFinishDateAdd"), TextBox).Text
                    TempFinishTimeP3 = DirectCast(gvData.Rows(i).FindControl("txtFinishTimeAdd"), TextBox).Text


                    Dim arrCal As Array
                    Dim vTime As String
                    Dim vFinishDate As String

                    If Not TempStartDateP2 = Nothing And Not TempStartTimeP2 = Nothing And Not TempStartDateP3 = Nothing And Not TempStartTimeP3 = Nothing Then
                        If Convert.ToDateTime(TempStartDateP2 + " " + TempStartTimeP2) > Convert.ToDateTime(TempStartDateP3 + " " + TempStartTimeP3) Then
                            Dim productionRepo As New ProductionPlanRepository
                            Dim ReturnCalcutale As String = productionRepo.CalculateTimePPIC(ddlProcessAdd.Text, 0, 0, 0, TempFinishDateP2, TempFinishTimeP2, "", "", "", False, "", "")
                            'Dim ReturnCalcutale As String = productionRepo.CalculateTimePPIC(ddlProcessAdd.Text, 0, 0, 0, txtStartDateAdd, txtStartTimeAdd, "", "", "", False, "", "")

                            arrCal = ReturnCalcutale.Split("|")
                            If arrCal.Length > 0 Then
                                vTime = arrCal(0).ToString()
                                vFinishDate = arrCal(1).ToString()
                                vFinishTime = arrCal(2).ToString()

                                NewTotalTime = vTime
                                NewStartDate = TempFinishDateP2 'txtStartDateAdd 
                                NewStartTime = TempFinishTimeP2 'txtStartTimeAdd 
                                NewFinishDate = vFinishDate
                                NewFinishTime = vFinishTime
                            End If
                        Else
                            Dim productionRepo As New ProductionPlanRepository
                            Dim ReturnCalcutale As String = productionRepo.CalculateTimePPIC(ddlProcessAdd.Text, 0, 0, 0, TempStartDateP3, TempStartTimeP3, "", "", "", False, "", "")
                            arrCal = ReturnCalcutale.Split("|")
                            If arrCal.Length > 0 Then
                                vTime = arrCal(0).ToString()
                                vFinishDate = arrCal(1).ToString()
                                vFinishTime = arrCal(2).ToString()

                                NewTotalTime = vTime
                                NewStartDate = TempStartDateP3
                                NewStartTime = TempStartTimeP3
                                NewFinishDate = vFinishDate
                                NewFinishTime = vFinishTime
                            End If
                        End If
                    Else
                        ' tambah kondisi u/ P3
                        For x As Integer = gvData.Rows.Count - 1 To 0 Step -1
                            Dim SONo As TextBox = DirectCast(gvData.Rows(x).FindControl("txtSalesOrderNoAdd"), TextBox)
                            If SONo.Text = txtSalesOrderNoAdd.Text Then
                                Dim process As DropDownList = DirectCast(gvData.Rows(x).FindControl("ddlProcessAdd"), DropDownList)
                                If process.Text = "P4" Then
                                    NewFinishDate = DirectCast(gvData.Rows(x - 1).FindControl("txtFinishDateAdd"), TextBox).Text
                                    NewFinishTime = DirectCast(gvData.Rows(x - 1).FindControl("txtFinishTimeAdd"), TextBox).Text
                                    TempStartDateP4 = DirectCast(gvData.Rows(x).FindControl("txtStartDateAdd"), TextBox).Text
                                    TempStartTimeP4 = DirectCast(gvData.Rows(x).FindControl("txtStartTimeAdd"), TextBox).Text
                                End If
                            End If
                        Next

                        If Not String.IsNullOrWhiteSpace(TempStartDateP4) And Not String.IsNullOrWhiteSpace(TempStartTimeP4) Then
                            If Convert.ToDateTime(NewFinishDate + " " + NewFinishTime) > Convert.ToDateTime(TempStartDateP4 + " " + TempStartTimeP4) Then
                                Dim productionRepo As New ProductionPlanRepository
                                Dim ReturnCalcutale As String = productionRepo.CalculateTimePPIC(ddlProcessAdd.Text, 0, 0, 0, NewStartDate, NewStartTime, "", "", "", False, "", "")
                                arrCal = ReturnCalcutale.Split("|")
                                If arrCal.Length > 0 Then
                                    vTime = arrCal(0).ToString()
                                    vFinishDate = arrCal(1).ToString()
                                    vFinishTime = arrCal(2).ToString()

                                    NewTotalTime = vTime
                                    NewFinishDate = vFinishDate
                                    NewFinishTime = vFinishTime
                                End If
                            Else
                                NewStartDate = DirectCast(gvData.Rows(i - 1).FindControl("txtFinishDateAdd"), TextBox).Text
                                NewStartTime = DirectCast(gvData.Rows(i - 1).FindControl("txtFinishTimeAdd"), TextBox).Text
                                Dim productionRepo As New ProductionPlanRepository
                                Dim ReturnCalcutale As String = productionRepo.CalculateTimePPIC(ddlProcessAdd.Text, 0, 0, 0, NewStartDate, NewStartTime, "", "", "", False, "", "")
                                arrCal = ReturnCalcutale.Split("|")
                                If arrCal.Length > 0 Then
                                    vTime = arrCal(0).ToString()
                                    vFinishDate = arrCal(1).ToString()
                                    vFinishTime = arrCal(2).ToString()

                                    NewTotalTime = vTime
                                    NewFinishDate = vFinishDate
                                    NewFinishTime = vFinishTime
                                End If

                            End If
                        End If


                    End If

                End If

                Row = dt.NewRow

                If Not String.IsNullOrEmpty(ddlProcessAdd.Text) Then
                    Dim lblNo As Label = DirectCast(gvData.Rows(i).FindControl("lblNo"), Label)
                    Dim lblPkTrProductionPlanId As Label = DirectCast(gvData.Rows(i).FindControl("lblPkTrProductionPlanId"), Label)
                    Dim lblProductionPlanCode As Label = DirectCast(gvData.Rows(i).FindControl("lblProductionPlanCode"), Label)
                    Dim txtCustomerAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtCustomerAdd"), TextBox)
                    Dim itemName As String
                    Dim itemCode As String

                    If ddlProcessAdd.Text = "P4" Or ddlProcessAdd.Text = "P5" Then
                        itemName = ""
                    Else
                        itemName = SelectedPlanText(DirectCast(gvData.Rows(i).FindControl("ddlProduct"), DropDownList))
                        itemCode = If(itemName = "", "", ItemRepository.GetItemParentByItemName(itemName).ItemParentCode)
                    End If

                    Dim itemParent As MsItemParent = If(itemName = "", Nothing, ItemRepository.GetItemParentByItemCode(itemCode))
                    Dim itemCategory As New MsItemCategory
                    If (Not itemParent Is Nothing) Then
                        itemCategory = ItemRepository.GetItemCategoryById(itemParent.Fk_MsItemCategory)
                    End If

                    Dim StockSO As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockSO"), Label).Text
                    Dim StockWH As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockWH"), Label).Text
                    Dim StockWP As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockWP"), Label).Text

                    Dim materialCode As String = DirectCast(gvData.Rows(i).FindControl("ddlMaterial"), DropDownList).SelectedValue
                    Dim materialName As String = SelectedPlanText(DirectCast(gvData.Rows(i).FindControl("ddlMaterial"), DropDownList))
                    Dim materialGrade As String = DirectCast(gvData.Rows(i).FindControl("lblGradeAdd"), Label).Text

                    Dim soNo As String = IIf(DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox).Text = "", Session("txtSalesOrderP4"), DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox).Text)
                    Dim pkSoId As Integer = If(soNo = "", 0, SalesOrderRepository.GetSalesOrderHeaderBySOCode(soNo).PK_TrSalesOrderHeader)

                    Dim soDetail As TrSalesOrderDetail = If(pkSoId = 0, Nothing, SalesOrderRepository.GetSalesOrderDetailById(pkSoId))
                    Dim msUom As MsUom = If(soDetail Is Nothing, Nothing, UomRepository.GetMsUomById(soDetail.Fk_MsUOM))

                    Dim hfToolingIdMale As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfToolingIdMale"), HiddenField)
                    Dim toolingMale As String = DirectCast(gvData.Rows(i).FindControl("txtMaleAdd"), TextBox).Text
                    Dim hfToolingIdFemale As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfToolingIdFemale"), HiddenField)
                    Dim toolingFemale As String = DirectCast(gvData.Rows(i).FindControl("txtFemaleAdd"), TextBox).Text

                    Dim mc As String = DirectCast(gvData.Rows(i).FindControl("txtMcAdd"), TextBox).Text
                    Dim hfMCId As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfMCId"), HiddenField)
                    Dim machine As MsMachineChamber = If(mc = "", New MsMachineChamber, MsMachineRepository.GetMachineByCode(mc))
                    Dim machineId As Long = If(mc = "", 0, machine.Pk_MsMachineChamber)

                    Dim hfChamberId As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfChamberId"), HiddenField)
                    Dim sChamber As String = machine.Fk_MsChamber.ToString
                    Dim txtSChamberAdd As String = DirectCast(gvData.Rows(i).FindControl("txtSChamberAdd"), TextBox).Text


                    Dim startDate As DateTime = CType(NewStartDate, DateTime)
                    Dim startTime As DateTime = CType(NewStartTime, DateTime)
                    Dim prodStartDate As DateTime = New DateTime(startDate.Year, startDate.Month, startDate.Day, startTime.Hour,
                                                                 startTime.Minute, startTime.Second)

                    Dim finishDate As DateTime = CType(NewFinishDate, DateTime)
                    Dim finishTime As DateTime = CType(NewFinishTime, DateTime)
                    Dim prodFinishDate As DateTime = New DateTime(finishDate.Year, finishDate.Month, finishDate.Day,
                                                                  finishTime.Hour, finishTime.Minute, finishTime.Second)

                    Dim ddeliveryDate As String = DirectCast(gvData.Rows(i).FindControl("txtDeliveryDateAdd"), TextBox).Text

                    If ddeliveryDate = "" Then
                        ddeliveryDate = "1900-01-01"
                    End If

                    Dim deliveryDate As DateTime = CType(ddeliveryDate, DateTime)

                    Dim remarks As String = DirectCast(gvData.Rows(i).FindControl("txtRemarkAdd"), TextBox).Text

                    If Not String.IsNullOrWhiteSpace(lblPkTrProductionPlanId.Text) Then
                        Row(0) = Convert.ToInt64(lblPkTrProductionPlanId.Text)
                    End If
                    Row(1) = lblProductionPlanCode.Text
                    Row(2) = ddlProcessAdd.Text
                    Row(3) = txtSalesOrderNoAdd.Text
                    Row(4) = txtCustomerAdd.Text

                    Row(5) = itemCode
                    Row(6) = itemName
                    Row(7) = materialCode
                    Row(8) = materialName
                    Row(9) = materialGrade

                    Row(10) = CInt(NewQty)

                    If (Not msUom Is Nothing) Then
                        If msUom.pk_MsUoM > 0 Then
                            Row(11) = msUom.UoMName
                        End If
                    Else
                        Row(11) = 0
                    End If

                    Row(12) = toolingMale
                    Row(13) = toolingFemale
                    Row(14) = txtSChamberAdd
                    Row(15) = mc

                    Row(16) = cav
                    Row(17) = ct
                    Row(18) = prodStartDate
                    Row(19) = startDate.ToString("dd-MMM-yyyy")
                    Row(20) = startTime.ToString("HH:mm:ss")

                    Row(21) = prodFinishDate
                    Row(22) = finishDate.ToString("dd-MMM-yyyy")
                    Row(23) = finishTime.ToString("HH:mm:ss")
                    Row(24) = NewTotalTime
                    Row(25) = deliveryDate.ToString("dd-MMM-yyyy")

                    Row(26) = remarks

                    If ddlProcessAdd.Text = "P2" Then
                        Row(27) = If(StockSO = "", 0, StockSO)
                        Row(28) = If(StockWH = "", 0, StockWH)
                        Row(29) = If(StockWP = "", 0, StockWP)
                    Else
                        Row(27) = 0
                        Row(28) = 0
                        Row(29) = 0
                    End If
                    Row(30) = Convert.ToInt64(lblNo.Text)
                    Row(31) = txtWO.Text
                    Row(32) = hfToolingIdMale.Value
                    Row(33) = hfToolingIdFemale.Value
                    Row(34) = hfChamberId.Value
                    dt.Rows.Add(Row)

                    ' insert lagi karena split p2
                    If isSplit Then

                        Dim _startDate As DateTime = CType(TempFinishDateP4, DateTime)
                        Dim _startTime As DateTime = CType(TempFinishTimeP4, DateTime)
                        Dim _prodStartDate As DateTime = New DateTime(_startDate.Year, _startDate.Month, _startDate.Day, _startTime.Hour,
                                                                 _startTime.Minute, _startTime.Second)
                        Row = dt.NewRow

                        Row(0) = 0
                        Row(1) = lblProductionPlanCode.Text
                        Row(2) = ddlProcessAdd.Text
                        Row(3) = txtSalesOrderNoAdd.Text
                        Row(4) = txtCustomerAdd.Text

                        Row(5) = itemCode
                        Row(6) = itemName
                        Row(7) = materialCode
                        Row(8) = materialName
                        Row(9) = materialGrade

                        Row(10) = CInt(NewQty2)

                        If (Not msUom Is Nothing) Then
                            If msUom.pk_MsUoM > 0 Then
                                Row(11) = msUom.UoMName
                            End If
                        Else
                            Row(11) = 0
                        End If

                        Row(12) = toolingMale '.ToolingName
                        Row(13) = toolingFemale '.ToolingName
                        Row(14) = txtSChamberAdd
                        Row(15) = mc

                        Row(16) = cav
                        Row(17) = ct
                        Row(18) = _prodStartDate

                        'Jika FInish Datettime P2 (setelah split) = Start dattime P4,
                        'maka P2 StartTime hasil pecahan split = Finish time P4
                        If Convert.ToDateTime(NewFinishDate + " " + NewFinishTime) <= Convert.ToDateTime(TempStartDateP4 + " " + TempStartTimeP4) Then
                            Row(19) = _startDate.ToString("dd-MMM-yyyy")
                            Row(20) = _startTime.ToString("HH:mm:ss")
                        Else
                            Row(19) = startDate.ToString("dd-MMM-yyyy")
                            Row(20) = startTime.ToString("HH:mm:ss")
                        End If

                        Dim vstartdatetime As DateTime = Date.Parse(TempFinishDateP4 + " " + TempFinishTimeP4)

                        ' hitung ulang time berdasarkan qty 
                        Dim iSecond As Double = NewQty2 / Int32.Parse(cav) * Int32.Parse(ct)
                        Dim iSpan As TimeSpan = TimeSpan.FromSeconds(iSecond)
                        Dim TS As New TimeSpan()

                        Dim TotalTimeAdd As String = String.Format("{0:D2}:{1:D2}:{2:D2}", iSpan.Hours, iSpan.Minutes, iSpan.Seconds)
                        Dim vTotalTime As Array = TotalTimeAdd.Split(":")
                        Dim vshours As Integer = vTotalTime(0)
                        Dim vsmunite As Integer = vTotalTime(1)
                        Dim vsseconds As Integer = vTotalTime(2)

                        vstartdatetime = Date.Parse(TempFinishDateP4 + " " + TempFinishTimeP4)
                        TS = New TimeSpan(0, vshours, vsmunite, vsseconds)

                        vFinishTime = vstartdatetime.Add(TS).ToString("HH:mm:ss")
                        FHours = Int16.Parse(vFinishTime.Substring(0, 2))
                        FMunite = Int16.Parse(vFinishTime.Substring(3, 2))
                        FSechond = Int16.Parse(vFinishTime.Substring(6, 2))

                        vFSechond = IIf(FSechond.ToString.Length = 1, "0" + FSechond.ToString, FSechond)

                        vFMunite = IIf(FMunite.ToString.Length = 1, "0" + FMunite.ToString, FMunite)

                        vHours = IIf(FHours.ToString.Length = 1, "0" + FHours.ToString, FHours)

                        NewTotalTime = TotalTimeAdd
                        NewFinishDate = vstartdatetime.Add(TS).ToString("dd-MMM-yyyy")
                        NewFinishTime = IIf(Len(FHours.ToString()) = 1, "0" & FHours.ToString(), FHours.ToString()) & ":" & vFMunite.ToString() & ":" & vFSechond.ToString()
                        Dim _finishDate As DateTime = CType(NewFinishDate, DateTime)
                        Dim _finishTime As DateTime = CType(NewFinishTime, DateTime)
                        Dim _prodFinishDate As DateTime = New DateTime(_finishDate.Year, _finishDate.Month, _finishDate.Day,
                                                                  _finishTime.Hour, _finishTime.Minute, _finishTime.Second)

                        Row(21) = _prodFinishDate
                        Row(22) = NewFinishDate
                        Row(23) = NewFinishTime
                        Row(25) = deliveryDate.ToString("dd-MMM-yyyy")

                        Row(26) = remarks

                        If ddlProcessAdd.Text = "P2" Then
                            Row(27) = If(StockSO = "", 0, StockSO)  'TODO: sepertinya Qty + 10% Qty SO
                            Row(28) = If(StockWH = "", 0, StockWH)
                            Row(29) = If(StockWP = "", 0, StockWP)
                        Else
                            Row(27) = 0
                            Row(28) = 0
                            Row(29) = 0
                        End If
                        Row(30) = Convert.ToInt64(lblNo.Text)
                        Row(31) = WOSplit
                        Row(24) = NewTotalTime
                        Row(32) = hfToolingIdMale.Value
                        Row(33) = hfToolingIdFemale.Value
                        Row(34) = hfChamberId.Value
                        dt.Rows.Add(Row)

                        TempStartDateP3 = NewFinishDate
                        TempStartTimeP3 = NewFinishTime


                        isSplit = False
                    End If

                    If Not String.IsNullOrEmpty(WOSplit) Then
                        'update Wo for p4
                        Dim myRowP4() As DataRow
                        myRowP4 = dt.Select("ProductionPlanProcess = 'P4' Or ProductionPlanProcess = 'P5' AND ProdPlanFinishDateTime = '" + TempFinishDateP4 + " " + TempFinishTimeP4 + "'")
                        If myRowP4.Length > 0 Then
                            myRowP4(0)("WorkOrderCode") = WOSplit
                        End If
                        WOSplit = ""
                    End If


                    'Cari max finish time semua P2, untuk di jadikan StartDatetime P3

                    Dim myRowP2() As DataRow
                    myRowP2 = dt.Select("ProductionPlanProcess = 'P2' AND WorkOrderCode = '" + txtWO.Text + "'")
                    If myRowP2.Length > 0 Then

                        Dim a As DateTime = dt.Compute("MAX(ProdPlanFinishDateTime)", "WorkOrderCode = '" + txtWO.Text + "' AND ProductionPlanProcess = 'P2'")
                        Dim b As String = dt.Compute("MAX(FinishTime)", "ProdPlanFinishDateTime  = '" + a + "' AND ProductionPlanProcess = 'P2' AND WorkOrderCode = '" + txtWO.Text + "'")

                        If Not String.IsNullOrWhiteSpace(a) And Not String.IsNullOrWhiteSpace(b) Then
                            'update P3
                            Dim myRow() As DataRow
                            myRow = dt.Select("ProductionPlanProcess = 'P3' AND WorkOrderCode = '" + txtWO.Text + "'")
                            myRow(0)("StartDate") = Convert.ToDateTime(a).ToString("dd-MMM-yyyy")
                            myRow(0)("StartTime") = b

                            'tambah 30 menit buat finsih datetime
                            Dim productionRepo As New ProductionPlanRepository
                            Dim arrCal As Array
                            Dim vFinishDate As String
                            Dim vTime As String

                            Dim ReturnCalcutale As String = productionRepo.CalculateTimePPIC("P3", 0, 0, 0, a.ToString("dd-MMM-yyyy"), b, "", "", "", False, "", "")
                            arrCal = ReturnCalcutale.Split("|")
                            If arrCal.Length > 0 Then
                                vTime = arrCal(0).ToString()
                                vFinishDate = arrCal(1).ToString()
                                vFinishTime = arrCal(2).ToString()

                                NewTotalTime = vTime
                                NewFinishDate = vFinishDate
                                NewFinishTime = vFinishTime
                            End If

                            myRow(0)("ProdPlanStartDateTime") = a
                            myRow(0)("ProdPlanFinishDateTime") = Convert.ToDateTime(NewFinishDate + " " + NewFinishTime)

                            myRow(0)("FinishDate") = NewFinishDate
                            myRow(0)("FinishTime") = NewFinishTime
                        End If
                    End If

                End If
            Next

            dt.DefaultView.Sort = "MC ASC, WorkOrderCode ASC, ProdPlanStartDateTime ASC "
            dt = dt.DefaultView.ToTable()
            ViewState("dt") = dt
            ViewState("dtGrid") = dt
            gvData.DataSource = Nothing
            gvData.DataBind()

            gvData.DataSource = dt
            gvData.DataBind()

            btnSave.Enabled = True
        Catch ex As Exception
            MessageError(Me, "Error", ex.Message)
            ApplicationLogger.Error("btnSplit_Click", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
            ErrMessagePlan(ex.Message)
        End Try
    End Sub
    Private Sub Merge()
        Try
            Dim Row As DataRow
            Dim dt As DataTable = New DataTable
            dt.Columns.Add("Pk_TrProductionPlan", GetType(Int64))
            dt.Columns.Add("ProductionPlanCode", GetType(String))
            dt.Columns.Add("ProductionPlanProcess", GetType(String))
            dt.Columns.Add("SalesOrderCode", GetType(String))
            dt.Columns.Add("Customer", GetType(String))

            dt.Columns.Add("ItemCode", GetType(String))
            dt.Columns.Add("ItemName", GetType(String))
            dt.Columns.Add("MaterialCode", GetType(String))
            dt.Columns.Add("MaterialName", GetType(String))
            dt.Columns.Add("Grade", GetType(String))

            dt.Columns.Add("Quantity", GetType(String))
            dt.Columns.Add("Unit", GetType(String))
            dt.Columns.Add("ToolingMale", GetType(String))
            dt.Columns.Add("ToolingFemale", GetType(String))
            dt.Columns.Add("ChamberCode", GetType(String))

            dt.Columns.Add("MC", GetType(String))
            dt.Columns.Add("Cavity", GetType(String))
            dt.Columns.Add("CycleTime", GetType(String))
            dt.Columns.Add("ProdPlanStartDateTime", GetType(DateTime))
            dt.Columns.Add("StartDate", GetType(String))

            dt.Columns.Add("StartTime", GetType(String))
            dt.Columns.Add("ProdPlanFinishDateTime", GetType(DateTime))
            dt.Columns.Add("FinishDate", GetType(String))
            dt.Columns.Add("FinishTime", GetType(String))
            dt.Columns.Add("TotalTime", GetType(String))

            dt.Columns.Add("DeliveryDate", GetType(String))
            dt.Columns.Add("Remarks", GetType(String))
            dt.Columns.Add("StockSO", GetType(String))
            dt.Columns.Add("StockWH", GetType(String))
            dt.Columns.Add("StockWP", GetType(String))

            dt.Columns.Add("No", GetType(Int64))
            dt.Columns.Add("WorkOrderCode", GetType(String))
            dt.Columns.Add("Fk_MsMaleTooling", GetType(String))
            dt.Columns.Add("Fk_MsFemaleTooling", GetType(String))
            dt.Columns.Add("Fk_MsSteamChamber", GetType(String))

            'tampung NoWO
            Dim lastWONo As String = ""
            Dim LastMC As String = ""
            Dim NewStartDate As String = ""
            Dim NewStartTime As String = ""
            Dim txtFinishDateAdd As String = ""
            Dim txtFinishTimeAdd As String = ""

            Dim TempStartDateP1 As String = ""
            Dim TempStartTimeP1 As String = ""
            Dim TempFinishDateP1 As String = ""
            Dim TempFinishTimeP1 As String = ""

            Dim TempStartDateP2 As String = ""
            Dim TempStartTimeP2 As String = ""
            Dim TempFinishDateP2 As String = ""
            Dim TempFinishTimeP2 As String = ""

            Dim IdP2_AfterP4 As String = ""
            Dim TempStartDateP2_AfterP4 As String = ""
            Dim TempStartTimeP2_AfterP4 As String = ""
            Dim TempFinishDateP2_AfterP4 As String = ""
            Dim TempFinishTimeP2_AfterP4 As String = ""

            Dim IdP2_BeforeP4 As String = ""
            Dim TempStartDateP2_BeforeP4 As String = ""
            Dim TempStartTimeP2_BeforeP4 As String = ""
            Dim TempFinishDateP2_BeforeP4 As String = ""
            Dim TempFinishTimeP2_BeforeP4 As String = ""

            Dim TempStartDateP3 As String = ""
            Dim TempStartTimeP3 As String = ""
            Dim TempFinishDateP3 As String = ""
            Dim TempFinishTimeP3 As String = ""

            Dim TempStartDateP4 As String = ""
            Dim TempStartTimeP4 As String = ""
            Dim TempFinishDateP4 As String = ""
            Dim TempFinishTimeP4 As String = ""

            Dim TempStartDateP5 As String = ""
            Dim TempStartTimeP5 As String = ""
            Dim TempFinishDateP5 As String = ""
            Dim TempFinishTimeP5 As String = ""

            Dim isP3 As Boolean = False
            Dim NewQty, NewQty2 As Decimal
            Dim vFinishDate As String = ""
            Dim vFinishTime As String = ""
            Dim machineId As Long
            Dim isMerge As Boolean = False
            Dim isUpdateP2 As Boolean = False
            Dim isSplit As Boolean = False
            Dim TotalTSP2 As New TimeSpan()
            Dim OldTotalTimeP2 As String = ""
            Dim DTdeleteID As New DataTable
            Dim DeleteRows As DataRow
            DTdeleteID.Columns.Add("deleteID", GetType(String))
            Dim lblPkTrProductionPlanId As Label
            Dim NewTotalTime As String
            Dim txtSalesOrderNoAdd As TextBox
            Dim ddlProcessAdd As DropDownList
            Dim cav As String
            Dim ct As String
            Dim qtyadd As TextBox
            Dim qty As Integer
            Dim QtySO As String
            Dim QtyWO As String
            Dim ddeliveryDate As String
            Dim txtStartDateAdd As String
            Dim txtStartTimeAdd As String
            Dim NewFinishDate As String
            Dim NewFinishTime As String
            Dim lblNo As Label
            Dim lblProductionPlanCode As Label
            Dim txtCustomerAdd As TextBox
            Dim itemName As String
            Dim itemCode As String
            Dim itemParent As MsItemParent
            Dim itemCategory As New MsItemCategory
            Dim StockSO As String
            Dim StockWH As String
            Dim StockWP As String
            Dim materialCode As String
            Dim materialName As String
            Dim materialGrade As String
            Dim soNo As String
            Dim pkSoId As Integer
            Dim soDetail As TrSalesOrderDetail
            Dim msUom As MsUom
            Dim hfToolingIdMale As HiddenField
            Dim hfToolingIdFemale As HiddenField
            Dim txtSChamberAdd As String
            Dim startDate As DateTime
            Dim startTime As DateTime
            Dim prodStartDate As DateTime
            Dim finishDate As DateTime
            Dim finishTime As DateTime
            Dim prodFinishDate As DateTime
            Dim deliveryDate As DateTime
            Dim remarks As String
            Dim TS As New TimeSpan()
            Dim TotalQty As Int16

            'get new finish date  
            Dim vFSechond As String = ""
            Dim vFMunite As String = ""
            Dim vHours As String = ""
            Dim FHours As Integer = 0
            Dim FMunite As Integer = 0
            Dim FSechond As Integer = 0

            For i As Integer = 0 To gvData.Rows.Count - 1

                DeleteRows = DTdeleteID.NewRow

                Dim txtWO As TextBox = DirectCast(gvData.Rows(i).FindControl("txtWO"), TextBox)
                Dim mc As String = DirectCast(gvData.Rows(i).FindControl("txtMcAdd"), TextBox).Text
                Dim hfMCId As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfMCId"), HiddenField)
                Dim machine As MsMachineChamber = If(mc = "", New MsMachineChamber, MsMachineRepository.GetMachineByCode(mc))
                machineId = If(mc = "", 0, machine.Pk_MsMachineChamber)

                Dim hfChamberId As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfChamberId"), HiddenField)
                Dim sChamber As String = machine.Fk_MsChamber.ToString

                hfToolingIdMale = DirectCast(gvData.Rows(i).FindControl("hfToolingIdMale"), HiddenField)
                Dim toolingMale_ As String = DirectCast(gvData.Rows(i).FindControl("txtMaleAdd"), TextBox).Text

                hfToolingIdFemale = DirectCast(gvData.Rows(i).FindControl("hfToolingIdFemale"), HiddenField)
                Dim toolingFemale_ As String = DirectCast(gvData.Rows(i).FindControl("txtFemaleAdd"), TextBox).Text

                lblNo = DirectCast(gvData.Rows(i).FindControl("lblNo"), Label)
                lblPkTrProductionPlanId = DirectCast(gvData.Rows(i).FindControl("lblPkTrProductionPlanId"), Label)
                NewTotalTime = DirectCast(gvData.Rows(i).FindControl("txtTotalTimeAdd"), TextBox).Text
                txtSalesOrderNoAdd = DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox)
                ddlProcessAdd = DirectCast(gvData.Rows(i).FindControl("ddlProcessAdd"), DropDownList)
                cav = DirectCast(gvData.Rows(i).FindControl("txtCavAdd"), TextBox).Text
                ct = DirectCast(gvData.Rows(i).FindControl("txtCtAdd"), TextBox).Text
                qtyadd = DirectCast(gvData.Rows(i).FindControl("txtQtyAdd"), TextBox)
                qty = If(qtyadd.Text = "", 0, CType(qtyadd.Text, Integer))
                QtySO = DirectCast(gvData.Rows(i).FindControl("lblItemStockSO"), Label).Text
                QtyWO = DirectCast(gvData.Rows(i).FindControl("lblQty"), Label).Text
                ddeliveryDate = DirectCast(gvData.Rows(i).FindControl("txtDeliveryDateAdd"), TextBox).Text

                txtStartDateAdd = DirectCast(gvData.Rows(i).FindControl("txtStartDateAdd"), TextBox).Text
                txtStartTimeAdd = DirectCast(gvData.Rows(i).FindControl("txtStartTimeAdd"), TextBox).Text

                NewFinishDate = DirectCast(gvData.Rows(i).FindControl("txtFinishDateAdd"), TextBox).Text
                NewFinishTime = DirectCast(gvData.Rows(i).FindControl("txtFinishTimeAdd"), TextBox).Text
                Dim mcx As String = DirectCast(gvData.Rows(i).FindControl("txtMcAdd"), TextBox).Text

                NewStartDate = txtStartDateAdd
                NewStartTime = txtStartTimeAdd

                'set qty default
                NewQty = qty

                Dim productionRepo As New ProductionPlanRepository

                If ddlProcessAdd.Text = "P1" Then
                    TempStartDateP1 = NewStartDate
                    TempStartTimeP1 = NewStartTime
                End If
                'samakan nomor WO dahulu
                If lastWONo = txtWO.Text And LastMC = mcx Then
                    If ddlProcessAdd.Text = "P2" Then
                        'split in merge
                        If (Not String.IsNullOrEmpty(TempStartDateP4) And Not String.IsNullOrEmpty(TempStartTimeP4)) And (Not String.IsNullOrEmpty(TempStartDateP4) And Not String.IsNullOrEmpty(TempStartTimeP4)) Then

                            If Convert.ToDateTime(TempStartDateP4 + " " + TempStartTimeP4) > Convert.ToDateTime(NewStartDate + " " + NewStartTime) AndAlso Convert.ToDateTime(TempStartDateP4 + " " + TempStartTimeP4) < Convert.ToDateTime(NewFinishDate + " " + NewFinishTime) Then
                                NewFinishDate = TempStartDateP4
                                NewFinishTime = TempStartTimeP4
                                OldTotalTimeP2 = NewTotalTime

                                'new total time P2 split
                                Dim todateTime As DateTime = Convert.ToDateTime(NewFinishDate + " " + NewFinishTime)
                                Dim fromdateTime As DateTime = Convert.ToDateTime(NewStartDate + " " + NewStartTime)
                                Dim totalTime As Double = (todateTime - fromdateTime).TotalSeconds
                                If totalTime > 0 Then
                                    Dim hours As Integer = (todateTime - fromdateTime).Hours
                                    Dim munite As Integer = (todateTime - fromdateTime).Minutes
                                    Dim seconds As Integer = (todateTime - fromdateTime).Seconds
                                    Dim totalhour As String = (IIf(Len(hours.ToString()) = 1, "0" & hours.ToString(), hours.ToString()) + ":" + IIf(Len(munite.ToString()) = 1, "0" & munite.ToString(), munite.ToString()) + ":" + IIf(Len(seconds.ToString()) = 1, "0" & seconds.ToString(), seconds.ToString()))
                                    NewTotalTime = totalhour
                                    Dim res As Decimal = Convert.ToDouble(totalTime) / Convert.ToInt64(ct)
                                    NewQty = res * Convert.ToInt64(cav)
                                    NewQty2 = qty - NewQty
                                    'insert sisa QTY ke New row untuk menghitung time
                                    If NewQty2 > 0 Then
                                        'isSplit condition
                                        isSplit = True
                                        Dim vDays As Integer
                                        Dim ArrOldTotalTimeP2 As Array

                                        Dim TSP2 As New TimeSpan()
                                        If OldTotalTimeP2.Contains(".") Then
                                            ArrOldTotalTimeP2 = OldTotalTimeP2.Split(".")
                                            vDays = ArrOldTotalTimeP2(0)
                                        End If
                                        ArrOldTotalTimeP2 = OldTotalTimeP2.Split(":")
                                        Dim pHours As Integer = ArrOldTotalTimeP2(0)
                                        Dim pMunite As Integer = ArrOldTotalTimeP2(1)
                                        Dim pSeconds As Integer = ArrOldTotalTimeP2(2)
                                        TSP2 = New TimeSpan(vDays, pHours, pMunite, pSeconds)

                                        Dim TSP2_ As New TimeSpan()
                                        If totalhour.Contains(".") Then
                                            ArrOldTotalTimeP2 = totalhour.Split(".")
                                            vDays = ArrOldTotalTimeP2(0)
                                        End If
                                        ArrOldTotalTimeP2 = totalhour.Split(":")
                                        Dim pHours_ As Integer = ArrOldTotalTimeP2(0)
                                        Dim pMunite_ As Integer = ArrOldTotalTimeP2(1)
                                        Dim pSeconds_ As Integer = ArrOldTotalTimeP2(2)
                                        TSP2_ = New TimeSpan(vDays, pHours_, pMunite_, pSeconds_)

                                        TotalTSP2 = TSP2 - TSP2_

                                        NewQty = qty - NewQty2
                                        ' hitung ulang time berdasarkan qty 
                                        Dim iSecond As Double = NewQty / Int32.Parse(cav) * Int32.Parse(ct)
                                        Dim iSpan As TimeSpan = TimeSpan.FromSeconds(iSecond)
                                        Dim TotalTimeAdd As String = String.Format("{0:D2}:{1:D2}:{2:D2}", iSpan.Hours, iSpan.Minutes, iSpan.Seconds)
                                        Dim vTotalTime As Array = TotalTimeAdd.Split(":")
                                        If TotalTimeAdd.Contains(".") Then
                                            vTotalTime = TotalTimeAdd.Split(".")
                                            vDays = vTotalTime(0)
                                        End If
                                        Dim vshours As Integer = vTotalTime(0)
                                        Dim vsmunite As Integer = vTotalTime(1)
                                        Dim vsseconds As Integer = vTotalTime(2)

                                        Dim vstartdatetime As DateTime = Date.Parse(NewStartDate + " " + NewStartTime)
                                        TS = New TimeSpan(vDays, vshours, vsmunite, vsseconds)

                                        vFinishTime = vstartdatetime.Add(TS).ToString("HH:mm:ss")
                                        FHours = Int16.Parse(vFinishTime.Substring(0, 2))
                                        FMunite = Int16.Parse(vFinishTime.Substring(3, 2))
                                        FSechond = Int16.Parse(vFinishTime.Substring(6, 2))

                                        vFSechond = IIf(FSechond.ToString.Length = 1, "0" + FSechond.ToString, FSechond)
                                        vFMunite = IIf(FMunite.ToString.Length = 1, "0" + FMunite.ToString, FMunite)
                                        vHours = IIf(FHours.ToString.Length = 1, "0" + FHours.ToString, FHours)

                                        NewTotalTime = TotalTimeAdd
                                        NewFinishDate = vstartdatetime.Add(TS).ToString("dd-MMM-yyyy")
                                        NewFinishTime = IIf(Len(FHours.ToString()) = 1, "0" & FHours.ToString(), FHours.ToString()) & ":" & vFMunite.ToString() & ":" & vFSechond.ToString()

                                    End If
                                End If
                            End If
                        Else
                            'calc total qty
                            TotalQty = TotalQty + qty
                            If NewQty < TotalQty Then
                                isMerge = True
                                'delete P2 pertama
                                DeleteRows(0) = lblNo.Text
                                DTdeleteID.Rows.Add(DeleteRows)
                            End If

                        End If
                    End If
                End If

                If ddlProcessAdd.Text = "P3" Then
                    TotalQty = 0
                End If

                If ddlProcessAdd.Text = "P4" Or ddlProcessAdd.Text = "P5" Then
                    TempStartDateP4 = NewStartDate
                    TempStartTimeP4 = NewStartTime
                    TempFinishDateP4 = NewFinishDate
                    TempFinishTimeP4 = NewFinishTime
                End If

                Row = dt.NewRow

                If Not String.IsNullOrEmpty(ddlProcessAdd.Text) Then
                    lblProductionPlanCode = DirectCast(gvData.Rows(i).FindControl("lblProductionPlanCode"), Label)
                    txtCustomerAdd = DirectCast(gvData.Rows(i).FindControl("txtCustomerAdd"), TextBox)


                    If ddlProcessAdd.Text = "P4" Or ddlProcessAdd.Text = "P5" Then
                        itemName = ""
                    Else
                        itemName = SelectedPlanText(DirectCast(gvData.Rows(i).FindControl("ddlProduct"), DropDownList))
                        itemCode = If(itemName = "", "", ItemRepository.GetItemParentByItemName(itemName).ItemParentCode)
                    End If

                    itemParent = If(itemName = "", Nothing, ItemRepository.GetItemParentByItemCode(itemCode))

                    If (Not itemParent Is Nothing) Then
                        itemCategory = ItemRepository.GetItemCategoryById(itemParent.Fk_MsItemCategory)
                    End If

                    StockSO = DirectCast(gvData.Rows(i).FindControl("lblItemStockSO"), Label).Text
                    StockWH = DirectCast(gvData.Rows(i).FindControl("lblItemStockWH"), Label).Text
                    StockWP = DirectCast(gvData.Rows(i).FindControl("lblItemStockWP"), Label).Text

                    materialCode = DirectCast(gvData.Rows(i).FindControl("ddlMaterial"), DropDownList).SelectedValue
                    materialName = SelectedPlanText(DirectCast(gvData.Rows(i).FindControl("ddlMaterial"), DropDownList))
                    materialGrade = DirectCast(gvData.Rows(i).FindControl("lblGradeAdd"), Label).Text

                    soNo = IIf(DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox).Text = "", Session("txtSalesOrderP4"), DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox).Text)
                    pkSoId = If(soNo = "", 0, SalesOrderRepository.GetSalesOrderHeaderBySOCode(soNo).PK_TrSalesOrderHeader)

                    soDetail = If(pkSoId = 0, Nothing, SalesOrderRepository.GetSalesOrderDetailById(pkSoId))
                    msUom = If(soDetail Is Nothing, Nothing, UomRepository.GetMsUomById(soDetail.Fk_MsUOM))

                    txtSChamberAdd = DirectCast(gvData.Rows(i).FindControl("txtSChamberAdd"), TextBox).Text


                    startDate = CType(NewStartDate, DateTime)
                    startTime = CType(NewStartTime, DateTime)
                    prodStartDate = New DateTime(startDate.Year, startDate.Month, startDate.Day, startTime.Hour,
                                                                 startTime.Minute, startTime.Second)

                    finishDate = CType(NewFinishDate, DateTime)
                    finishTime = CType(NewFinishTime, DateTime)
                    prodFinishDate = New DateTime(finishDate.Year, finishDate.Month, finishDate.Day,
                                                                  finishTime.Hour, finishTime.Minute, finishTime.Second)

                    If ddeliveryDate = "" Then
                        ddeliveryDate = "1900-01-01"
                    End If

                    deliveryDate = CType(ddeliveryDate, DateTime)

                    remarks = DirectCast(gvData.Rows(i).FindControl("txtRemarkAdd"), TextBox).Text

                    If Not String.IsNullOrWhiteSpace(lblPkTrProductionPlanId.Text) Then
                        Row(0) = Convert.ToInt64(lblPkTrProductionPlanId.Text)
                    End If
                    Row(1) = lblProductionPlanCode.Text
                    Row(2) = ddlProcessAdd.Text
                    Row(3) = txtSalesOrderNoAdd.Text
                    Row(4) = txtCustomerAdd.Text

                    Row(5) = itemCode
                    Row(6) = itemName
                    Row(7) = materialCode
                    Row(8) = materialName
                    Row(9) = materialGrade

                    Row(10) = NewQty

                    If (Not msUom Is Nothing) Then
                        If msUom.pk_MsUoM > 0 Then
                            Row(11) = msUom.UoMName
                        End If
                    Else
                        Row(11) = 0
                    End If

                    Row(12) = toolingMale_
                    Row(13) = toolingFemale_
                    Row(14) = txtSChamberAdd
                    Row(15) = mc

                    Row(16) = cav
                    Row(17) = ct
                    Row(18) = prodStartDate
                    Row(19) = startDate.ToString("dd-MMM-yyyy")
                    Row(20) = startTime.ToString("HH:mm:ss")

                    Row(21) = prodFinishDate
                    Row(22) = finishDate.ToString("dd-MMM-yyyy")
                    Row(23) = finishTime.ToString("HH:mm:ss")
                    Row(24) = NewTotalTime
                    Row(25) = deliveryDate.ToString("dd-MMM-yyyy")

                    Row(26) = remarks

                    If ddlProcessAdd.Text = "P2" Then
                        Row(27) = If(StockSO = "", 0, StockSO)
                        Row(28) = If(StockWH = "", 0, StockWH)
                        Row(29) = If(StockWP = "", 0, StockWP)
                    Else
                        Row(27) = 0
                        Row(28) = 0
                        Row(29) = 0
                    End If
                    Row(30) = Convert.ToInt64(lblNo.Text)
                    Row(31) = txtWO.Text
                    Row(32) = hfToolingIdMale.Value
                    Row(33) = hfToolingIdFemale.Value
                    Row(34) = hfChamberId.Value

                    dt.Rows.Add(Row)

                End If

                If DTdeleteID.Rows.Count > 0 Then
                    For Each rosss As DataRow In DTdeleteID.Rows
                        Dim txtNo As String = rosss("deleteID").ToString()
                        Dim foundRow As DataRow() = dt.Select("ProductionPlanProcess = 'P2' AND WorkOrderCode = '" + txtWO.Text + "' AND NO = " + txtNo + "")
                        If foundRow.Length > 0 Then
                            dt.Rows.Remove(foundRow(0))
                        End If
                    Next

                    DTdeleteID.Clear()
                End If

                'update if is Merge
                If isMerge Then
                    Dim myRowP2() As DataRow
                    myRowP2 = dt.Select("ProductionPlanProcess = 'P2' AND WorkOrderCode = '" + txtWO.Text + "'")
                    If myRowP2.Length > 0 Then

                        ' hitung ulang time berdasarkan qty 
                        Dim iSecond As Double = TotalQty / Int32.Parse(cav) * Int32.Parse(ct)
                        Dim iSpan As TimeSpan = TimeSpan.FromSeconds(iSecond)
                        Dim TotalTimeAdd As String = String.Format("{0:D2}:{1:D2}:{2:D2}", iSpan.Hours, iSpan.Minutes, iSpan.Seconds)
                        Dim vTotalTime As Array = TotalTimeAdd.Split(":")
                        Dim vshours As Integer = vTotalTime(0)
                        Dim vsmunite As Integer = vTotalTime(1)
                        Dim vsseconds As Integer = vTotalTime(2)

                        Dim vstartdatetime As DateTime = Date.Parse(NewStartDate + " " + NewStartTime)
                        TS = New TimeSpan(0, vshours, vsmunite, vsseconds)

                        vFinishTime = vstartdatetime.Add(TS).ToString("HH:mm:ss")
                        FHours = Int16.Parse(vFinishTime.Substring(0, 2))
                        FMunite = Int16.Parse(vFinishTime.Substring(3, 2))
                        FSechond = Int16.Parse(vFinishTime.Substring(6, 2))

                        vFSechond = IIf(FSechond.ToString.Length = 1, "0" + FSechond.ToString, FSechond)
                        vFMunite = IIf(FMunite.ToString.Length = 1, "0" + FMunite.ToString, FMunite)
                        vHours = IIf(FHours.ToString.Length = 1, "0" + FHours.ToString, FHours)

                        NewFinishDate = vstartdatetime.Add(TS).ToString("dd-MMM-yyyy")
                        NewFinishTime = IIf(Len(FHours.ToString()) = 1, "0" & FHours.ToString(), FHours.ToString()) & ":" & vFMunite.ToString() & ":" & vFSechond.ToString()

                        finishDate = CType(NewFinishDate, DateTime)
                        finishTime = CType(NewFinishTime, DateTime)
                        prodFinishDate = New DateTime(finishDate.Year, finishDate.Month, finishDate.Day,
                                                                  finishTime.Hour, finishTime.Minute, finishTime.Second)
                        myRowP2(0)("Quantity") = TotalQty
                        myRowP2(0)("FinishDate") = NewFinishDate
                        myRowP2(0)("FinishTime") = NewFinishTime
                        myRowP2(0)("ProdPlanFinishDateTime") = prodFinishDate
                        myRowP2(0)("TotalTime") = TotalTimeAdd
                    End If

                    isMerge = False
                End If


                lastWONo = txtWO.Text
                LastMC = mc
            Next

            dt = dt.DefaultView.ToTable()

            ViewState("dt") = dt
            ViewState("dtGrid") = dt
            gvData.DataSource = Nothing
            gvData.DataBind()
            gvData.DataSource = dt
            gvData.DataBind()
            RefreshTemp()
            btnSave.Enabled = True

        Catch ex As Exception
            MessageError(Me, "Error", ex.Message)
            ApplicationLogger.Error("Merge", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
            ErrMessagePlan(ex.Message)
        End Try
    End Sub
    Public Function Checkconflicmachine() As String
        Dim dt As DataTable = ViewState("dtGrid")
        Dim vError As String = ""
        Dim mcBefore As String = ""
        Dim processBefore As String = ""
        Dim soBefore As String = ""
        Dim P1 As String = ""
        Dim P2 As String = ""
        Dim P3 As String = ""
        Dim M1 As String = ""
        Dim M2 As String = ""
        Dim M3 As String = ""
        Dim C1 As String = ""
        Dim C2 As String = ""
        Dim C3 As String = ""
        Dim TM1 As String = ""
        Dim TM2 As String = ""
        Dim TM3 As String = ""
        Dim TF1 As String = ""
        Dim TF2 As String = ""
        Dim TF3 As String = ""
        Dim Prod1 As String = ""
        Dim Prod2 As String = ""
        Dim Prod3 As String = ""
        Dim vWO As String

        Dim txtSalesOrderNoAdd As String = ""
        Dim mc As String = ""

        For i As Integer = gvData.Rows.Count - 1 To 0 Step -1 '0 To gvData.Rows.Count - 1 
            Dim process As String = DirectCast(gvData.Rows(i).FindControl("lblProcess"), Label).Text
            mc = DirectCast(gvData.Rows(i).FindControl("txtMcAdd"), TextBox).Text
            txtSalesOrderNoAdd = DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox).Text
            Dim WO = DirectCast(gvData.Rows(i).FindControl("txtWO"), TextBox).Text
            Dim txtStartDateAdd As String = DirectCast(gvData.Rows(i).FindControl("txtStartDateAdd"), TextBox).Text
            Dim txtStartTimeAdd As String = DirectCast(gvData.Rows(i).FindControl("txtStartTimeAdd"), TextBox).Text
            Dim txtFinishDateAdd As String = DirectCast(gvData.Rows(i).FindControl("txtFinishDateAdd"), TextBox).Text
            Dim txtFinishTimeAdd As String = DirectCast(gvData.Rows(i).FindControl("txtFinishTimeAdd"), TextBox).Text
            Dim txtChamber As String = DirectCast(gvData.Rows(i).FindControl("txtSChamberAdd"), TextBox).Text
            Dim txtToolingM As String = DirectCast(gvData.Rows(i).FindControl("txtMaleAdd"), TextBox).Text
            Dim txtToolingF As String = DirectCast(gvData.Rows(i).FindControl("txtFemaleAdd"), TextBox).Text
            Dim hfItemParentCode As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfItemParentCode"), HiddenField)

            For Each ed In dt.Rows
                Console.WriteLine(ed)

                Dim vNo As String = ed(30).ToString()
                Dim vMc As String = ed(15).ToString()
                Dim vSoNo As String = ed(3).ToString()
                Dim vProcess As String = ed(2).ToString()
                Dim vDtStart As String = ed(19).ToString()
                Dim vTmstart As String = ed(20).ToString()
                Dim vDtFinish As String = ed(22).ToString()
                Dim vTmFinish As String = ed(23).ToString()
                vWO = ed(31).ToString()

                Dim vProdPlanStartDateTime As String = ed(18).ToString()
                Dim vProdPlanFinishDateTime As String = ed(21).ToString()

                'If Not String.IsNullOrEmpty(vWO) Then

                If vWO = WO And mc = vMc Then
                    If ((DateTime.Parse(vDtStart + " " + vTmstart) > DateTime.Parse(txtStartDateAdd + " " + txtStartTimeAdd)) And (DateTime.Parse(vDtStart + " " + vTmstart) < DateTime.Parse(txtFinishDateAdd + " " + txtFinishTimeAdd))) Then
                        RowColourGridError(Convert.ToInt32(vNo))
                        RowColourGridError(i)
                        vError = "WO No. " + vWO + " have the same machine and have the same time !"
                        GoTo returnnext
                    End If

                    If vWO = WO And mc <> vMc Then
                        RowColourGridError(Convert.ToInt32(vNo))
                        RowColourGridError(i)
                        vError = "WO No. " + vWO + " have the diferent machine !"
                        GoTo returnnext
                    End If

                    'If DateTime.Parse(vDtStart + " " + vTmstart) > DateTime.Parse(txtStartDateAdd + " " + txtStartTimeAdd) AndAlso DateTime.Parse(vDtStart + " " + vTmstart) < DateTime.Parse(txtFinishDateAdd + " " + txtFinishTimeAdd) Then
                    '    RowColourGridError(Convert.ToInt32(vNo) - 1)
                    '    RowColourGridError(i)
                    '    vError = "Process " + process + " SO No. " + txtSalesOrderNoAdd + " And Process " + vProcess + " SO No." + vSoNo + " have the same machine and have the same time !"
                    '    GoTo returnnext
                    'End If

                    'If DateTime.Parse(vDtStart + " " + vTmstart) > DateTime.Parse(txtStartDateAdd + " " + txtStartTimeAdd) AndAlso DateTime.Parse(vDtStart + " " + vTmstart) < DateTime.Parse(txtFinishDateAdd + " " + txtFinishTimeAdd) Then
                    '    If DateTime.Parse(txtStartDateAdd + " " + txtStartTimeAdd) > DateTime.Parse(vDtStart + " " + vTmstart) AndAlso DateTime.Parse(txtStartDateAdd + " " + txtStartTimeAdd) < DateTime.Parse(vDtFinish + " " + vTmFinish) Then
                    '        RowColourGridError(Convert.ToInt32(vNo) - 1)
                    '        RowColourGridError(i)
                    '        vError = "Process " + process + " SO No. " + txtSalesOrderNoAdd + " And Process " + vProcess + " SO No." + vSoNo + " have the same machine and have the same time !"
                    '        GoTo returnnext
                    '    End If
                    'End If
                    ' End If
                End If

            Next

            'tampung P1, P2, P3 and machine
            If process = "P1" Then
                P1 = process
                M1 = mc
                C1 = txtChamber
                TM1 = txtToolingM
                TF1 = txtToolingF
                Prod1 = hfItemParentCode.Value
            End If

            If process = "P2" Then
                P2 = process
                M2 = mc
                C2 = txtChamber
                TM2 = txtToolingM
                TF2 = txtToolingF
                Prod2 = hfItemParentCode.Value
            End If

            If process = "P3" Then
                P3 = process
                M3 = mc
                C3 = txtChamber
                TM3 = txtToolingM
                TF3 = txtToolingF
                Prod3 = hfItemParentCode.Value
            End If

            'Tambah kkondisi jika p1/p2/p3 so sama dan mesin berbeda maka ada warning 
            If Not String.IsNullOrWhiteSpace(mcBefore) And Not String.IsNullOrWhiteSpace(P1) And Not String.IsNullOrWhiteSpace(P2) And Not String.IsNullOrWhiteSpace(P3) And Not String.IsNullOrWhiteSpace(soBefore) Then

                If P1 = "P1" And P2 = "P2" And P3 = "P3" And soBefore = txtSalesOrderNoAdd Then

                    ' produk beda maka ada warning
                    If Not String.IsNullOrWhiteSpace(Prod1) And Not String.IsNullOrWhiteSpace(Prod2) And Not String.IsNullOrWhiteSpace(Prod3) Then
                        If Prod1 <> Prod2 Or Prod2 <> Prod3 Or Prod1 <> Prod3 Then
                            RowColourGridError(i + 1)
                            vError = "Conflict Found. WO NO " + vWO + " Product and Tooling Is Different !"
                            GoTo returnnext
                        End If
                    End If

                    'mesin beda maka ada warning 
                    If Not String.IsNullOrWhiteSpace(M1) And Not String.IsNullOrWhiteSpace(M2) And Not String.IsNullOrWhiteSpace(M3) Then
                        If M1 <> M2 Or M2 <> M3 Or M1 <> M3 Then
                            RowColourGridError(i + 1)
                            vError = "Conflict Found. WO NO " + vWO + " Machine Is Different !"
                            GoTo returnnext
                        End If
                    End If

                    'chamber beda maka ada warning 
                    If Not String.IsNullOrWhiteSpace(C1) And Not String.IsNullOrWhiteSpace(C2) And Not String.IsNullOrWhiteSpace(C3) Then
                        If C1 <> C2 Or C2 <> C3 Or C1 <> C3 Then
                            RowColourGridError(i + 1)
                            vError = "Conflict Found. WO NO " + vWO + " Chamber Is Different !"
                            GoTo returnnext
                        End If
                    End If

                    If Not String.IsNullOrWhiteSpace(TM1) And Not String.IsNullOrWhiteSpace(TM2) And Not String.IsNullOrWhiteSpace(TM3) Then
                        'Toolong Male beda maka ada warning 
                        If TM1 <> TM2 Or TM2 <> TM3 Or TM1 <> TM3 Then
                            RowColourGridError(i + 1)
                            vError = "Conflict Found. WO NO " + vWO + " Tooling Male Is Different !"
                            GoTo returnnext
                        End If
                    End If

                    'Toolong Female beda maka ada warning 
                    If Not String.IsNullOrWhiteSpace(TF1) And Not String.IsNullOrWhiteSpace(TF2) And Not String.IsNullOrWhiteSpace(TF3) Then
                        If TF1 <> TF2 Or TF2 <> TF3 Or TF1 <> TF3 Then
                            RowColourGridError(i + 1)
                            vError = "Conflict Found. WO NO " + vWO + " Tooling Female Is Different !"
                            GoTo returnnext
                        End If
                    End If
                End If

                soBefore = ""
                P1 = ""
                P2 = ""
                P3 = ""
                M1 = ""
                M2 = ""
                M3 = ""
                C1 = ""
                C2 = ""
                C3 = ""
                TM1 = ""
                TM2 = ""
                TM3 = ""
                TF1 = ""
                TF2 = ""
                TF3 = ""
                Prod1 = ""
                Prod2 = ""
                Prod3 = ""

            End If

            soBefore = txtSalesOrderNoAdd
            mcBefore = mc
        Next

        'Dim duplicatesPSO = dt.AsEnumerable().GroupBy(Function(r) New With {Key .d = r(3), Key .e = r(4), Key .f = r(18)}).Where(Function(gr) gr.Count() > 1)
        'For Each ed2 In duplicatesPSO
        '    Console.WriteLine(ed2)

        '    Dim vProcess As String = ed2.Key.d.ToString
        '    Dim vso As String = ed2.Key.e.ToString
        '    Dim vMc As String = ed2.Key.f.ToString
        '    For i As Integer = 0 To gvData.Rows.Count - 1
        '        Dim process As String = DirectCast(gvData.Rows(i).FindControl("lblProcess"), Label).Text
        '        Dim txtSalesOrderNoAdd As String = DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox).Text
        '        Dim mc As String = DirectCast(gvData.Rows(i).FindControl("txtMcAdd"), TextBox).Text

        '        If vProcess <> "" Then
        '            If vProcess = process And vso = txtSalesOrderNoAdd Then
        '                RowColourGridError(i)
        '                vError = vError + vbCrLf + "SO No. " + txtSalesOrderNoAdd + " duplicated !"
        '            End If
        '        End If
        '    Next

        'Next
returnnext:
        Return vError
        'If vError <> "" Then
        '    Return vError
        '    'Throw New Exception(vError)
        'Else
        '    Return vError
        'End If

    End Function
    Public Function CheckduplicateTooling() As String
        Dim dt As DataTable = ViewState("dtGrid")
        Dim vError As String = ""
        For x As Integer = 0 To gvData.Rows.Count - 1
            Dim ddlProcessAdd As String = DirectCast(gvData.Rows(x).FindControl("ddlProcessAdd"), DropDownList).Text
            Dim txtSalesOrderNoAdd As String = DirectCast(gvData.Rows(x).FindControl("txtSalesOrderNoAdd"), TextBox).Text
            Dim txtMaleAdd As String = DirectCast(gvData.Rows(x).FindControl("txtMaleAdd"), TextBox).Text
            Dim txtFemaleAdd As String = DirectCast(gvData.Rows(x).FindControl("txtFemaleAdd"), TextBox).Text
            Dim txtStartDateAdd As String = DirectCast(gvData.Rows(x).FindControl("txtStartDateAdd"), TextBox).Text
            Dim txtStartTimeAdd As String = DirectCast(gvData.Rows(x).FindControl("txtStartTimeAdd"), TextBox).Text
            Dim txtFinishDateAdd As String = DirectCast(gvData.Rows(x).FindControl("txtFinishDateAdd"), TextBox).Text
            Dim txtFinishTimeAdd As String = DirectCast(gvData.Rows(x).FindControl("txtFinishTimeAdd"), TextBox).Text

            Dim i As Integer = 0
            For Each ed In dt.Rows
                Console.WriteLine(i)

                Dim vToolmale As String = ed(12)
                Dim vToolfemale As String = ed(13)
                Dim vSoNo As String = ed(3)
                Dim vProcess As String = ed(2)
                Dim vDtStart As String = ed(19)
                Dim vTmstart As String = ed(20)
                Dim vDtFinish As String = ed(22)
                Dim vTmFinish As String = ed(23)


                If vProcess <> "" And vProcess <> "P4" And vProcess <> "P5" Then
                    If vToolmale = txtMaleAdd And DateTime.Parse(vDtStart + " " + vTmstart) > DateTime.Parse(txtStartDateAdd + " " + txtStartTimeAdd) AndAlso DateTime.Parse(vDtStart + " " + vTmstart) < DateTime.Parse(txtFinishDateAdd + " " + txtFinishTimeAdd) Then
                        RowColourGridError(x)
                        RowColourGridError(i)
                        vError = "Transaction have the same tooling and have same time !"
                        GoTo returnnext
                    End If

                    If vToolmale = txtMaleAdd And DateTime.Parse(txtStartDateAdd + " " + txtStartTimeAdd) > DateTime.Parse(vDtStart + " " + vTmstart) AndAlso DateTime.Parse(txtStartDateAdd + " " + txtStartTimeAdd) < DateTime.Parse(vDtFinish + " " + vTmFinish) Then
                        RowColourGridError(x)
                        RowColourGridError(i)
                        vError = "Transaction have the same tooling and have same time !"
                        GoTo returnnext
                    End If

                    If vToolfemale = txtFemaleAdd And DateTime.Parse(vDtStart + " " + vTmstart) > DateTime.Parse(txtStartDateAdd + " " + txtStartTimeAdd) AndAlso DateTime.Parse(vDtStart + " " + vTmstart) < DateTime.Parse(txtFinishDateAdd + " " + txtFinishTimeAdd) Then
                        RowColourGridError(x)
                        RowColourGridError(i)
                        vError = ""
                        vError = "Transaction have the same tooling and have the same time !"
                        GoTo returnnext
                    End If


                    If vToolfemale = txtFemaleAdd And DateTime.Parse(txtStartDateAdd + " " + txtStartTimeAdd) > DateTime.Parse(vDtStart + " " + vTmstart) AndAlso DateTime.Parse(txtStartDateAdd + " " + txtStartTimeAdd) < DateTime.Parse(vDtFinish + " " + vTmFinish) Then
                        RowColourGridError(x)
                        RowColourGridError(i)
                        vError = "Transaction have the same tooling and have the same time !"
                        GoTo returnnext

                    End If
                End If
                i = i + 1
            Next
        Next

returnnext:
        Return vError
        'If vError <> "" Then
        '    Return vError
        '    'Throw New Exception(vError)
        'Else
        '    Return vError
        'End If
    End Function

    Public Function CheckP4P5() As String
        Dim dt As DataTable = ViewState("dtGrid")
        Dim vError As String = ""
        Dim TempStartDateP4 As String
        Dim TempStartTimeP4 As String
        Dim TempFinishDateP4 As String
        Dim TempFinishTimeP4 As String
        Dim LastMC As String = ""

        For x As Integer = gvData.Rows.Count - 1 To 0 Step -1
            Dim ddlProcessAdd As String = DirectCast(gvData.Rows(x).FindControl("ddlProcessAdd"), DropDownList).Text
            Dim txtSalesOrderNoAdd As String = DirectCast(gvData.Rows(x).FindControl("txtSalesOrderNoAdd"), TextBox).Text
            Dim txtMaleAdd As String = DirectCast(gvData.Rows(x).FindControl("txtMaleAdd"), TextBox).Text
            Dim txtFemaleAdd As String = DirectCast(gvData.Rows(x).FindControl("txtFemaleAdd"), TextBox).Text
            Dim txtStartDateAdd As String = DirectCast(gvData.Rows(x).FindControl("txtStartDateAdd"), TextBox).Text
            Dim txtStartTimeAdd As String = DirectCast(gvData.Rows(x).FindControl("txtStartTimeAdd"), TextBox).Text
            Dim txtFinishDateAdd As String = DirectCast(gvData.Rows(x).FindControl("txtFinishDateAdd"), TextBox).Text
            Dim txtFinishTimeAdd As String = DirectCast(gvData.Rows(x).FindControl("txtFinishTimeAdd"), TextBox).Text
            Dim MC As String = DirectCast(gvData.Rows(x).FindControl("txtMcAdd"), TextBox).Text
            Dim WO As String = DirectCast(gvData.Rows(x).FindControl("txtWO"), TextBox).Text

            Dim i As Integer = 0
            For Each ed In dt.Rows
                Console.WriteLine(ed)

                Dim vSoNo As String = ed(3)
                Dim vProcess As String = ed(2)
                Dim vDtStart As String = ed(19)
                Dim vTmstart As String = ed(20)
                Dim vDtFinish As String = ed(22)
                Dim vTmFinish As String = ed(23)
                Dim vMC As String = ed(15)
                Dim vWO As String = ed(31)

                If MC = vMC Then
                    If vProcess = "P4" Or vProcess = "P4" Then
                        TempStartDateP4 = vDtStart
                        TempStartTimeP4 = vTmstart
                        TempFinishDateP4 = vDtFinish
                        TempFinishTimeP4 = vTmFinish
                    Else
                        TempStartDateP4 = ""
                        TempStartTimeP4 = ""
                        TempFinishDateP4 = ""
                        TempFinishTimeP4 = ""
                    End If
                End If


                If Not String.IsNullOrEmpty(ddlProcessAdd) And (Not String.IsNullOrEmpty(TempStartDateP4) And Not String.IsNullOrEmpty(TempStartTimeP4) And Not String.IsNullOrEmpty(TempFinishDateP4) And Not String.IsNullOrEmpty(TempFinishTimeP4)) Then
                    If MC = vMC And DateTime.Parse(vDtStart + " " + vTmstart) > DateTime.Parse(TempStartDateP4 + " " + TempStartTimeP4) AndAlso DateTime.Parse(vDtStart + " " + vTmstart) < DateTime.Parse(TempFinishDateP4 + " " + TempFinishTimeP4) Then
                        RowColourGridError(x)
                        RowColourGridError(i)
                        vError = ddlProcessAdd + " process has the same time or between the other process times." ' "Transaction " + vProcess + " have same time !"
                        GoTo returnnext
                    End If

                    If MC = vMC And DateTime.Parse(TempStartDateP4 + " " + TempStartTimeP4) > DateTime.Parse(vDtStart + " " + vTmstart) AndAlso DateTime.Parse(TempFinishDateP4 + " " + TempFinishTimeP4) < DateTime.Parse(vDtFinish + " " + vTmFinish) Then
                        RowColourGridError(x)
                        RowColourGridError(i)
                        vError = ddlProcessAdd + " process has the same time or between the other process times." '"Transaction " + vProcess + " have same time !"
                        GoTo returnnext
                    End If
                End If
                LastMC = MC
                i = i + 1
            Next
        Next

returnnext:
        Return vError
        'If vError <> "" Then
        '    Return vError
        '    'Throw New Exception(vError)
        'Else
        '    Return vError
        'End If
    End Function
    Public Function CheckduplicateChamberAndMachine() As String
        Dim dt As DataTable = ViewState("dtGrid")
        Dim vError As String = ""
        For x As Integer = 0 To gvData.Rows.Count - 1
            Dim ddlProcessAdd As String = DirectCast(gvData.Rows(x).FindControl("ddlProcessAdd"), DropDownList).Text
            Dim txtSalesOrderNoAdd As String = DirectCast(gvData.Rows(x).FindControl("txtSalesOrderNoAdd"), TextBox).Text
            Dim txtStartDateAdd As String = DirectCast(gvData.Rows(x).FindControl("txtStartDateAdd"), TextBox).Text
            Dim txtStartTimeAdd As String = DirectCast(gvData.Rows(x).FindControl("txtStartTimeAdd"), TextBox).Text
            Dim txtFinishDateAdd As String = DirectCast(gvData.Rows(x).FindControl("txtFinishDateAdd"), TextBox).Text
            Dim txtFinishTimeAdd As String = DirectCast(gvData.Rows(x).FindControl("txtFinishTimeAdd"), TextBox).Text
            Dim txtSChamberAdd As String = DirectCast(gvData.Rows(x).FindControl("txtSChamberAdd"), TextBox).Text
            Dim WO As String = DirectCast(gvData.Rows(x).FindControl("txtWO"), TextBox).Text
            Dim MC As String = DirectCast(gvData.Rows(x).FindControl("txtMcAdd"), TextBox).Text
            Dim ToolingM As String = DirectCast(gvData.Rows(x).FindControl("txtMaleAdd"), TextBox).Text
            Dim ToolingFM As String = DirectCast(gvData.Rows(x).FindControl("txtFemaleAdd"), TextBox).Text

            Dim i As Integer = 0
            For Each ed In dt.Rows
                Console.WriteLine(ed)

                Dim vChamber As String = ed(14)
                Dim vSoNo As String = ed(3)
                Dim vProcess As String = ed(2)
                Dim vDtStart As String = ed(19)
                Dim vTmstart As String = ed(20)
                Dim vDtFinish As String = ed(22)
                Dim vTmFinish As String = ed(23)
                Dim vMC As String = ed(15)
                Dim vWO As String = ed(31)
                Dim vToolM As String = ed(12)
                Dim vToolFM As String = ed(13)

                'Dim vChamber As String = ed(21)
                'Dim vSoNo As String = ed(4)
                'Dim vProcess As String = ed(3)
                'Dim vDtStart As String = ed(25)
                'Dim vTmstart As String = ed(26)
                'Dim vDtFinish As String = ed(27)
                'Dim vTmFinish As String = ed(28)
                'Dim vMC As String = ed(22)
                'Dim vWO As String = ed(5)
                'Dim vToolM As String = ed(17)
                'Dim vToolFM As String = ed(19)

                If vSoNo <> "" Then
                    If (ddlProcessAdd <> "P4" And ddlProcessAdd <> "P5") Then

                        If (vProcess <> "P4" And vProcess <> "P5") Then

                            'kondisi mesin jika waktu bersamaan dipakai
                            If vMC = MC And DateTime.Parse(vDtStart + " " + vTmstart) > DateTime.Parse(txtStartDateAdd + " " + txtStartTimeAdd) AndAlso DateTime.Parse(vDtStart + " " + vTmstart) < DateTime.Parse(txtFinishDateAdd + " " + txtFinishTimeAdd) Then
                                RowColourGridError(x)
                                RowColourGridError(i)
                                vError = "Conflict found in Work Order No. " + WO + ". Machine code " + vMC + " Has Same Time & Same Machine !"
                                GoTo returnnext
                            End If

                            If vMC = MC And DateTime.Parse(txtStartDateAdd + " " + txtStartTimeAdd) > DateTime.Parse(vDtStart + " " + vTmstart) AndAlso DateTime.Parse(txtStartDateAdd + " " + txtStartTimeAdd) < DateTime.Parse(vDtFinish + " " + vTmFinish) Then
                                RowColourGridError(x)
                                RowColourGridError(i)
                                vError = "Conflict found in Work Order No. " + WO + ". Machine code " + vMC + " Has Same Time & Same Machine !"
                                GoTo returnnext
                            End If

                            'kondisi chamber jika waktu bersamaan dipakai
                            If vMC = MC And vChamber = txtSChamberAdd And vWO <> WO And DateTime.Parse(vDtStart + " " + vTmstart) > DateTime.Parse(txtStartDateAdd + " " + txtStartTimeAdd) AndAlso DateTime.Parse(vDtStart + " " + vTmstart) < DateTime.Parse(txtFinishDateAdd + " " + txtFinishTimeAdd) Then
                                RowColourGridError(x)
                                RowColourGridError(i)
                                vError = "Conflict found in Work Order No. " + WO + ". Steam Chamber code " + vChamber + " Has Same Time & Same Steam Chamber !"
                                GoTo returnnext

                            End If

                            If vMC = MC And vChamber = txtSChamberAdd And vWO <> WO And DateTime.Parse(txtStartDateAdd + " " + txtStartTimeAdd) > DateTime.Parse(vDtStart + " " + vTmstart) AndAlso DateTime.Parse(txtStartDateAdd + " " + txtStartTimeAdd) < DateTime.Parse(vDtFinish + " " + vTmFinish) Then
                                RowColourGridError(x)
                                RowColourGridError(i)
                                vError = "Conflict found in Work Order No. " + WO + ". Steam Chamber code " + vChamber + " Has Same Time & Same Steam Chamber !"
                                GoTo returnnext
                            End If

                            'kondisi Tooling Male jika waktu bersamaan dipakai
                            If vMC = MC And vToolM = ToolingM And vWO <> WO And DateTime.Parse(vDtStart + " " + vTmstart) > DateTime.Parse(txtStartDateAdd + " " + txtStartTimeAdd) AndAlso DateTime.Parse(vDtStart + " " + vTmstart) < DateTime.Parse(txtFinishDateAdd + " " + txtFinishTimeAdd) Then
                                RowColourGridError(x)
                                RowColourGridError(i)
                                vError = "Conflict found in Work Order No. " + WO + ". Tooling Male code " + vToolM + " Has Same Time & Same Tooling Male !"
                                GoTo returnnext
                            End If

                            If vMC = MC And vToolM = ToolingM And vWO <> WO And DateTime.Parse(txtStartDateAdd + " " + txtStartTimeAdd) > DateTime.Parse(vDtStart + " " + vTmstart) AndAlso DateTime.Parse(txtStartDateAdd + " " + txtStartTimeAdd) < DateTime.Parse(vDtFinish + " " + vTmFinish) Then
                                RowColourGridError(x)
                                RowColourGridError(i)
                                vError = "Conflict found in Work Order No. " + WO + ". Tooling Male code " + vToolM + " Has Same Time & Same Tooling Male !"
                                GoTo returnnext
                            End If

                            'kondisi Tooling Female jika waktu bersamaan dipakai
                            If vMC = MC And vToolFM = ToolingFM And vWO <> WO And DateTime.Parse(vDtStart + " " + vTmstart) > DateTime.Parse(txtStartDateAdd + " " + txtStartTimeAdd) AndAlso DateTime.Parse(vDtStart + " " + vTmstart) < DateTime.Parse(txtFinishDateAdd + " " + txtFinishTimeAdd) Then
                                RowColourGridError(x)
                                RowColourGridError(i)
                                vError = "Conflict found in Work Order No. " + WO + ". Tooling Female code " + vToolFM + " Has Same Time & Same Tooling Female !"
                                GoTo returnnext
                            End If

                            If vMC = MC And vToolFM = ToolingFM And vWO <> WO And DateTime.Parse(txtStartDateAdd + " " + txtStartTimeAdd) > DateTime.Parse(vDtStart + " " + vTmstart) AndAlso DateTime.Parse(txtStartDateAdd + " " + txtStartTimeAdd) < DateTime.Parse(vDtFinish + " " + vTmFinish) Then
                                RowColourGridError(x)
                                RowColourGridError(i)
                                vError = "Conflict found in Work Order No. " + WO + ". Tooling Female code " + vToolFM + " Has Same Time & Same Tooling Female !"
                                GoTo returnnext
                            End If


                            'kondisi untuk deteksi jika mesin berbeda dalam satu WO
                            If txtSalesOrderNoAdd = vSoNo And vWO = WO Then
                                If vMC <> MC Then
                                    RowColourGridError(i)
                                    vError = "Conflict found in Work Order No. " + WO + ". Machine code " + MC + " Has different with Machine code " + vMC + " !"
                                    GoTo returnnext
                                End If
                            End If


                            'kondisi untuk deteksi jika chamber berbeda dalam satu WO
                            If txtSalesOrderNoAdd = vSoNo And vWO = WO Then
                                If vChamber <> txtSChamberAdd Then
                                    RowColourGridError(i)
                                    vError = "Conflict found in Work Order No. " + WO + ". Chamber code " + txtSChamberAdd + " Has different with Chamber code " + vChamber + " !"
                                    GoTo returnnext
                                End If
                            End If

                            'kondisi untuk deteksi jika Tooling Male berbeda dalam satu WO
                            If txtSalesOrderNoAdd = vSoNo And vWO = WO Then
                                If vToolM <> ToolingM Then
                                    RowColourGridError(i)
                                    vError = "Conflict found in Work Order No. " + WO + ". Tooling Male code " + vToolM + " Has different with Tooling Male code " + ToolingM + " !"
                                    GoTo returnnext
                                End If
                            End If

                            'kondisi untuk deteksi jika Tooling Female berbeda dalam satu WO
                            If txtSalesOrderNoAdd = vSoNo And vWO = WO Then
                                If vToolFM <> ToolingFM Then
                                    RowColourGridError(i)
                                    vError = "Conflict found in Work Order No. " + WO + ". Tooling Female code " + vToolFM + " Has different with Tooling Female code " + ToolingFM + " !"
                                    GoTo returnnext
                                End If
                            End If


                        End If
                    End If
                End If
                i = i + 1
            Next
        Next
returnnext:
        Return vError
        'If vError <> "" Then
        '    Return vError
        '    'Throw New Exception(vError)
        'Else
        '    Return vError
        'End If
    End Function
    Public Function CheckProcessSO() As String

        Dim vError As String = ""
        Dim dt As DataTable = ViewState("dtGrid")
        Dim ListWO = From x In dt.AsEnumerable().GroupBy(Function(r) New With {Key .a = r(31)})
        Dim ListSO = From x In dt.AsEnumerable().GroupBy(Function(r) New With {Key .a = r(3)})
        Dim P1 As String = ""
        Dim P2 As String = ""
        Dim P3 As String = ""
        Dim LastNo As String = ""
        Dim IdxP1 As Int32
        Dim IdxP2 As Int32
        Dim IdxP3 As Int32
        Try
            For Each ed In ListWO
                Dim vWoNo As String = ed.Key.a.ToString

                If vWoNo <> "" Then
                    For Each x In ListSO
                        Dim vSoNo As String = (From u In dt Where u.Item("WorkOrderCode") = vWoNo Select (u.Item("SalesOrderCode").ToString())).FirstOrDefault 'x.Key.a.ToString
                        Dim No As Int32 = (From u In dt Where u.Item("WorkOrderCode") = vWoNo Select (u.Item("RowNumber").ToString())).FirstOrDefault
                        Dim TotalTime As String = (From u In dt Where u.Item("WorkOrderCode") = vWoNo Select (u.Item("TotalTime").ToString())).FirstOrDefault
                        If Not String.IsNullOrEmpty(vSoNo) Then
                            P1 = (From u In dt Where u.Item("WorkOrderCode") = vWoNo And u.Item("ProductionPlanProcess") = "P1"
                                  Select (u.Item("ProductionPlanProcess").ToString())).FirstOrDefault
                            P2 = (From u In dt Where u.Item("WorkOrderCode") = vWoNo And u.Item("ProductionPlanProcess") = "P2"
                                  Select (u.Item("ProductionPlanProcess").ToString())).FirstOrDefault
                            P3 = (From u In dt Where u.Item("WorkOrderCode") = vWoNo And u.Item("ProductionPlanProcess") = "P3"
                                  Select (u.Item("ProductionPlanProcess").ToString())).FirstOrDefault

                            If P1 = Nothing Or P3 = Nothing Then
                                If String.IsNullOrEmpty(vError) Then
                                    vError = "SO No " + vSoNo + " process not complete can not process"
                                    RowColourGridError(No - 1)
                                    GoTo returnnext
                                End If
                            End If

                            If TotalTime.Contains("-") Then
                                vError = "SO No " + vSoNo + " process not complete can not process, because Total Time is minus."
                                RowColourGridError(No - 1)
                                GoTo returnnext
                            End If

                            'kondisi untuk P2 dihapus lalu ditambah lagi dengan SO yang sama.
                            If Not String.IsNullOrEmpty(P2) And vSoNo = LastNo Then
                                vError = ""
                                RowColourGridNormal()
                            End If
                        End If

                        LastNo = vSoNo
                    Next
                End If


                Dim P4 = (From u In dt Where u.Item("ProductionPlanProcess") = "P4"
                          Select (u.Item("ProductionPlanProcess").ToString())).FirstOrDefault
                Dim P5 = (From u In dt Where u.Item("ProductionPlanProcess") = "P5"
                          Select (u.Item("ProductionPlanProcess").ToString())).FirstOrDefault

                If P4 <> "" Or P5 <> "" Then
                    If vWoNo <> "" Then
                        P1 = (From u In dt Where u.Item("WorkOrderCode") = vWoNo And u.Item("ProductionPlanProcess") = "P1"
                              Select (u.Item("ProductionPlanProcess").ToString())).FirstOrDefault
                        P3 = (From u In dt Where u.Item("WorkOrderCode") = vWoNo And u.Item("ProductionPlanProcess") = "P3"
                              Select (u.Item("ProductionPlanProcess").ToString())).FirstOrDefault
                        IdxP1 = (From u In dt Where u.Item("WorkOrderCode") = vWoNo And u.Item("ProductionPlanProcess") = "P1"
                                 Select (u.Item("No").ToString())).FirstOrDefault
                        IdxP2 = (From u In dt Where u.Item("WorkOrderCode") = vWoNo And u.Item("ProductionPlanProcess") = "P2"
                                 Select (u.Item("No").ToString())).FirstOrDefault
                        IdxP3 = (From u In dt Where u.Item("WorkOrderCode") = vWoNo And u.Item("ProductionPlanProcess") = "P3"
                                 Select (u.Item("No").ToString())).FirstOrDefault

                        If P1 = Nothing Or P3 = Nothing Then
                            vError = "WO No " + vWoNo + " process  P3 can not process"
                        End If
                    End If
                End If


                If IdxP3 = "1" Then
                    vError = "WO No " + vWoNo + " process  P3 can't process"
                End If

                If IdxP2 = "1" Then
                    vError = "WO No " + vWoNo + " process  P2 can't process"
                End If

                If IdxP1 <> 0 And IdxP2 <> 0 And IdxP1 > IdxP2 Then
                    vError = "Process WO No " + vWoNo + " can't process because P2 comes first with P1"
                End If

                If IdxP2 <> 0 And IdxP3 <> 0 And IdxP2 > IdxP3 Then
                    vError = "Process WO No " + vWoNo + " can't process because because P3 comes first with P2"
                End If

                If IdxP1 <> 0 And IdxP3 <> 0 And IdxP1 > IdxP3 Then
                    vError = "Process WO No " + vWoNo + " can't process because P3 comes first with P1"
                End If

            Next
returnnext:
            Return vError

        Catch ex As Exception
            vError = "Check Process SO : " + ex.Message
        End Try
    End Function

    Public Function ErrMessagePlan(msg As String) As String
        If msg <> "" Then
            Throw New Exception(msg)
        End If
        Return msg
    End Function
    Public Function CheckDuplicateTimeSO() As String
        Dim dt As DataTable = ViewState("dtGrid")
        Dim ListSO = dt.AsEnumerable().GroupBy(Function(r) New With {Key .a = r(3), Key .b = r(4)}).Where(Function(g) g.Count() > 1)
        Dim vError As String = ""
        Dim vChamber As String = ""
        Dim vSoNo As String = ""
        Dim vProcess As String = ""
        Dim vDtStart As String = ""
        Dim vTmstart As String = ""
        Dim vDtFinish As String = ""
        Dim vTmFinish As String = ""

        For Each ed In ListSO
            Console.WriteLine(ed)


            vSoNo = ed.Key.b
            vProcess = ed.Key.a

            For x As Integer = 0 To gvData.Rows.Count - 1
                Dim ddlProcessAdd As String = DirectCast(gvData.Rows(x).FindControl("ddlProcessAdd"), DropDownList).Text
                Dim txtSalesOrderNoAdd As String = DirectCast(gvData.Rows(x).FindControl("txtSalesOrderNoAdd"), TextBox).Text
                Dim txtStartDateAdd As String = DirectCast(gvData.Rows(x).FindControl("txtStartDateAdd"), TextBox).Text
                Dim txtStartTimeAdd As String = DirectCast(gvData.Rows(x).FindControl("txtStartTimeAdd"), TextBox).Text
                Dim txtFinishDateAdd As String = DirectCast(gvData.Rows(x).FindControl("txtFinishDateAdd"), TextBox).Text
                Dim txtFinishTimeAdd As String = DirectCast(gvData.Rows(x).FindControl("txtFinishTimeAdd"), TextBox).Text

                If vProcess <> "" Then
                    'If vProcess = ddlProcessAdd And vSoNo = txtSalesOrderNoAdd Then
                    '    RowColourGridError(x)
                    '    vError = "SO No. " + vSoNo + " have double SO !"

                    'End If
                End If
            Next


        Next
        Return vError
        'If vError <> "" Then
        '    Throw New Exception(vError)
        'End If
    End Function

    Sub sortGridSecond()
        Try

            ' get data from gridview to datatable
            Dim Row As DataRow
            Dim dt As DataTable = New DataTable
            dt.Columns.Add("Pk_TrProductionPlan", GetType(Int64))
            dt.Columns.Add("ProductionPlanCode", GetType(String))
            dt.Columns.Add("ProductionPlanProcess", GetType(String))
            dt.Columns.Add("SalesOrderCode", GetType(String))
            dt.Columns.Add("Customer", GetType(String))

            dt.Columns.Add("ItemCode", GetType(String))
            dt.Columns.Add("ItemName", GetType(String))
            dt.Columns.Add("MaterialCode", GetType(String))
            dt.Columns.Add("MaterialName", GetType(String))
            dt.Columns.Add("Grade", GetType(String))
            dt.Columns.Add("Quantity", GetType(String))

            dt.Columns.Add("Unit", GetType(String))
            dt.Columns.Add("ToolingMale", GetType(String))
            dt.Columns.Add("ToolingFemale", GetType(String))
            dt.Columns.Add("ChamberCode", GetType(String))
            dt.Columns.Add("MC", GetType(String))

            dt.Columns.Add("Cavity", GetType(String))
            dt.Columns.Add("CycleTime", GetType(String))
            dt.Columns.Add("ProdPlanStartDateTime", GetType(DateTime))
            dt.Columns.Add("StartDate", GetType(String))
            dt.Columns.Add("StartTime", GetType(String))

            dt.Columns.Add("ProdPlanFinishDateTime", GetType(DateTime))
            dt.Columns.Add("FinishDate", GetType(String))
            dt.Columns.Add("FinishTime", GetType(String))
            dt.Columns.Add("TotalTime", GetType(String))
            dt.Columns.Add("DeliveryDate", GetType(String))


            dt.Columns.Add("Remarks", GetType(String))
            dt.Columns.Add("StockSO", GetType(String))
            dt.Columns.Add("StockWH", GetType(String))
            dt.Columns.Add("StockWP", GetType(String))
            dt.Columns.Add("No", GetType(Int64))
            dt.Columns.Add("WorkOrderCode", GetType(String))

            dt.Columns.Add("Fk_MsMaleTooling", GetType(String))
            dt.Columns.Add("Fk_MsFemaleTooling", GetType(String))
            dt.Columns.Add("Fk_MsSteamChamber", GetType(String))

            If gvData.Rows.Count > 0 Then

                dt.Columns.Add()
                For i As Integer = gvData.Rows.Count - 1 To 0 Step -1 'For i As Integer = 0 To gvData.Rows.Count - 1
                    Row = dt.NewRow

                    Dim ddlProcessAdd As DropDownList = DirectCast(gvData.Rows(i).FindControl("ddlProcessAdd"), DropDownList)
                    If Not String.IsNullOrEmpty(ddlProcessAdd.Text) Then

                        Dim txtWO As TextBox = DirectCast(gvData.Rows(i).FindControl("txtWO"), TextBox)
                        Dim lblNo As Label = DirectCast(gvData.Rows(i).FindControl("lblNo"), Label)
                        Dim lblPkTrProductionPlanId As Label = DirectCast(gvData.Rows(i).FindControl("lblPkTrProductionPlanId"), Label)
                        Dim ProductionPlanCode As Label = DirectCast(gvData.Rows(i).FindControl("lblProductionPlanCode"), Label)
                        Dim txtSalesOrderNoAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox)
                        Dim txtCustomerAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtCustomerAdd"), TextBox)
                        Dim itemName As String
                        Dim itemCode As String
                        If ddlProcessAdd.Text = "P4" Or ddlProcessAdd.Text = "P5" Then
                            itemName = ""
                        Else
                            itemName = SelectedPlanText(DirectCast(gvData.Rows(i).FindControl("ddlProduct"), DropDownList))
                            itemCode = If(itemName = "", "", ItemRepository.GetItemParentByItemName(itemName).ItemParentCode)
                        End If
                        Dim itemParent As MsItemParent = If(itemName = "", Nothing, ItemRepository.GetItemParentByItemCode(itemCode))
                        Dim itemCategory As New MsItemCategory
                        If (Not itemParent Is Nothing) Then
                            itemCategory = ItemRepository.GetItemCategoryById(itemParent.Fk_MsItemCategory)
                        End If

                        Dim StockSO As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockSO"), Label).Text
                        Dim StockWH As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockWH"), Label).Text
                        Dim StockWP As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockWP"), Label).Text

                        Dim materialCode As String = DirectCast(gvData.Rows(i).FindControl("ddlMaterial"), DropDownList).SelectedValue
                        Dim materialName As String = SelectedPlanText(DirectCast(gvData.Rows(i).FindControl("ddlMaterial"), DropDownList))
                        Dim materialGrade As String = DirectCast(gvData.Rows(i).FindControl("lblGradeAdd"), Label).Text

                        Dim qtyadd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtQtyAdd"), TextBox)
                        Dim qty As Integer = If(qtyadd.Text = "", 0, CType(qtyadd.Text, Integer))
                        Dim soNo As String = IIf(DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox).Text = "", Session("txtSalesOrderP4"), DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox).Text)
                        Dim pkSoId As Integer = If(soNo = "", 0, SalesOrderRepository.GetSalesOrderHeaderBySOCode(soNo).PK_TrSalesOrderHeader)

                        Dim soDetail As TrSalesOrderDetail = If(pkSoId = 0, Nothing, SalesOrderRepository.GetSalesOrderDetailById(pkSoId))
                        Dim msUom As MsUom = If(soDetail Is Nothing, Nothing, UomRepository.GetMsUomById(soDetail.Fk_MsUOM))

                        Dim hfToolingIdMale As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfToolingIdMale"), HiddenField)
                        Dim toolingMale As String = DirectCast(gvData.Rows(i).FindControl("txtMaleAdd"), TextBox).Text
                        Dim hfToolingIdFemale As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfToolingIdFemale"), HiddenField)
                        Dim toolingFemale As String = DirectCast(gvData.Rows(i).FindControl("txtFemaleAdd"), TextBox).Text


                        Dim mc As String = DirectCast(gvData.Rows(i).FindControl("txtMcAdd"), TextBox).Text
                        Dim hfMCId As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfMCId"), HiddenField)
                        Dim machine As MsMachineChamber = If(mc = "", New MsMachineChamber, MsMachineRepository.GetMachineByCode(mc))
                        Dim machineId As Long = If(mc = "", 0, machine.Pk_MsMachineChamber)

                        Dim hfChamberId As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfChamberId"), HiddenField)
                        Dim sChamber As String = machine.Fk_MsChamber.ToString
                        Dim txtSChamberAdd As String = DirectCast(gvData.Rows(i).FindControl("txtSChamberAdd"), TextBox).Text

                        Dim cav As String = DirectCast(gvData.Rows(i).FindControl("txtCavAdd"), TextBox).Text

                        Dim ct As String = DirectCast(gvData.Rows(i).FindControl("txtCtAdd"), TextBox).Text

                        Dim txtStartDateAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtStartDateAdd"), TextBox)
                        Dim txtStartTimeAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtStartTimeAdd"), TextBox)

                        If txtStartDateAdd.Text = "" Then
                            txtStartDateAdd.Text = Date.Now
                            txtStartTimeAdd.Text = Date.Now
                        End If

                        Dim startDate As DateTime = CType(txtStartDateAdd.Text, DateTime)
                        Dim startTime As DateTime = CType(txtStartTimeAdd.Text, DateTime)
                        Dim prodStartDate As DateTime = New DateTime(startDate.Year, startDate.Month, startDate.Day, startTime.Hour,
                                                                     startTime.Minute, startTime.Second)

                        Dim txtFinishDateAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtFinishDateAdd"), TextBox) 'CType(grvDataRow.FindControl("txtFinishDateAdd"), TextBox)
                        Dim txtFinishTimeAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtFinishTimeAdd"), TextBox) 'CType(grvDataRow.FindControl("txtFinishTimeAdd"), TextBox)

                        If txtFinishDateAdd.Text = "" Then
                            txtFinishDateAdd.Text = Date.Now
                            txtFinishTimeAdd.Text = Date.Now
                        End If

                        Dim finishDate As DateTime = CType(txtFinishDateAdd.Text, DateTime)
                        Dim finishTime As DateTime = CType(txtFinishTimeAdd.Text, DateTime)
                        Dim prodFinishDate As DateTime = New DateTime(finishDate.Year, finishDate.Month, finishDate.Day,
                                                                      finishTime.Hour, finishTime.Minute, finishTime.Second)
                        Dim iTotalTime As String = DirectCast(gvData.Rows(i).FindControl("txtTotalTimeAdd"), TextBox).Text
                        If iTotalTime = "" Then
                            iTotalTime = "0"
                        End If

                        Dim totalTime As String = CType(iTotalTime, String)
                        Dim ddeliveryDate As String = DirectCast(gvData.Rows(i).FindControl("txtDeliveryDateAdd"), TextBox).Text

                        If ddeliveryDate = "" Then
                            ddeliveryDate = "1900-01-01"
                        End If

                        Dim deliveryDate As DateTime = CType(ddeliveryDate, DateTime)

                        Dim remarks As String = DirectCast(gvData.Rows(i).FindControl("txtRemarkAdd"), TextBox).Text 'CType(grvDataRow.FindControl("txtRemarkAdd"), TextBox).Text

                        If Not String.IsNullOrWhiteSpace(lblPkTrProductionPlanId.Text) Then
                            Row(0) = Convert.ToInt64(lblPkTrProductionPlanId.Text)
                        End If
                        Row(1) = ProductionPlanCode.Text
                        Row(2) = ddlProcessAdd.Text
                        Row(3) = txtSalesOrderNoAdd.Text
                        Row(4) = txtCustomerAdd.Text

                        Row(5) = itemCode
                        Row(6) = itemName
                        Row(7) = materialCode
                        Row(8) = materialName
                        Row(9) = materialGrade
                        Row(10) = qty

                        If (Not msUom Is Nothing) Then
                            If msUom.pk_MsUoM > 0 Then
                                Row(11) = msUom.UoMName
                            End If
                        Else
                            Row(11) = 0
                        End If

                        Row(12) = toolingMale ' toolingMale.ToolingName
                        Row(13) = toolingFemale ' toolingFemale.ToolingName
                        Row(14) = txtSChamberAdd
                        Row(15) = mc

                        Row(16) = cav
                        Row(17) = ct
                        Row(18) = prodStartDate
                        Row(19) = startDate.ToString("dd-MMM-yyyy")
                        Row(20) = startTime.ToString("HH:mm:ss")

                        Row(21) = prodFinishDate
                        Row(22) = finishDate.ToString("dd-MMM-yyyy")
                        Row(23) = finishTime.ToString("HH:mm:ss")
                        Row(24) = totalTime
                        Row(25) = deliveryDate.ToString("dd-MMM-yyyy")

                        Row(26) = remarks

                        If ddlProcessAdd.Text = "P2" Then
                            Row(27) = If(StockSO = "", 0, StockSO)  'TODO: sepertinya Qty + 10% Qty SO
                            Row(28) = If(StockWH = "", 0, StockWH)
                            Row(29) = If(StockWP = "", 0, StockWP)
                        Else
                            Row(27) = 0
                            Row(28) = 0
                            Row(29) = 0
                        End If
                        Row(30) = Convert.ToInt64(lblNo.Text)
                        Row(31) = txtWO.Text
                        Row(32) = hfToolingIdMale.Value
                        Row(33) = hfToolingIdFemale.Value
                        Row(34) = hfChamberId.Value

                        dt.Rows.Add(Row)
                    End If
                Next

            End If

            'gvData.DataSource = Nothing
            'gvData.DataBind()

            'dt.DefaultView.Sort = "ProdPlanStartDateTime DESC"
            Dim LstData As List(Of String) = dt.AsEnumerable() _
                                       .Select(Function(r) r.Field(Of String)("WorkOrderCode")).Distinct().ToList()

            Dim dtDistinct As DataTable = New DataTable
            For Each WOitem As String In LstData

                Dim filterExpression As String = "WorkOrderCode = '" + WOitem + "'"
                Dim filteredRows() As DataRow = dt.Select(filterExpression)

                If filteredRows.Length > 0 Then
                    dtDistinct = filteredRows.CopyToDataTable()
                    'dtDistinct.DefaultView.Sort = "StartDate ASC, StartTime ASC" ' "WorkOrderCode ASC, ProdPlanStartDateTime ASC"  
                End If

                ViewState("dt") = dtDistinct
                ViewState("dtGrid") = dtDistinct
                'gvData.DataSource = dtDistinct
            Next

            ' gvData.DataBind()

            'RefreshTemp()

            'dt.DefaultView.Sort = "ProdPlanStartDateTime ASC"
            'dt = dt.DefaultView.ToTable()
            'ViewState("dt") = dt
            'ViewState("dtGrid") = dt
            'gvData.DataSource = Nothing
            'gvData.DataSource = dt
            'gvData.DataBind()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Sub sortGrid(ByVal isPush As Boolean)
        Try

            ' get data from gridview to datatable
            Dim Row As DataRow
            Dim dt As DataTable = New DataTable
            dt.Columns.Add("Pk_TrProductionPlan", GetType(Int64))
            dt.Columns.Add("ProductionPlanCode", GetType(String))
            dt.Columns.Add("ProductionPlanProcess", GetType(String))
            dt.Columns.Add("SalesOrderCode", GetType(String))
            dt.Columns.Add("Customer", GetType(String))

            dt.Columns.Add("ItemCode", GetType(String))
            dt.Columns.Add("ItemName", GetType(String))
            dt.Columns.Add("MaterialCode", GetType(String))
            dt.Columns.Add("MaterialName", GetType(String))
            dt.Columns.Add("Grade", GetType(String))
            dt.Columns.Add("Quantity", GetType(String))

            dt.Columns.Add("Unit", GetType(String))
            dt.Columns.Add("ToolingMale", GetType(String))
            dt.Columns.Add("ToolingFemale", GetType(String))
            dt.Columns.Add("ChamberCode", GetType(String))
            dt.Columns.Add("MC", GetType(String))

            dt.Columns.Add("Cavity", GetType(String))
            dt.Columns.Add("CycleTime", GetType(String))
            dt.Columns.Add("ProdPlanStartDateTime", GetType(DateTime))
            dt.Columns.Add("StartDate", GetType(String))
            dt.Columns.Add("StartTime", GetType(String))

            dt.Columns.Add("ProdPlanFinishDateTime", GetType(DateTime))
            dt.Columns.Add("FinishDate", GetType(String))
            dt.Columns.Add("FinishTime", GetType(String))
            dt.Columns.Add("TotalTime", GetType(String))
            dt.Columns.Add("DeliveryDate", GetType(String))


            dt.Columns.Add("Remarks", GetType(String))
            dt.Columns.Add("StockSO", GetType(String))
            dt.Columns.Add("StockWH", GetType(String))
            dt.Columns.Add("StockWP", GetType(String))
            dt.Columns.Add("No", GetType(Int64))
            dt.Columns.Add("WorkOrderCode", GetType(String))

            dt.Columns.Add("Fk_MsMaleTooling", GetType(String))
            dt.Columns.Add("Fk_MsFemaleTooling", GetType(String))
            dt.Columns.Add("Fk_MsSteamChamber", GetType(String))

            If gvData.Rows.Count > 0 Then

                dt.Columns.Add()
                For i As Integer = 0 To gvData.Rows.Count - 1
                    Row = dt.NewRow

                    Dim ddlProcessAdd As DropDownList = DirectCast(gvData.Rows(i).FindControl("ddlProcessAdd"), DropDownList)
                    If Not String.IsNullOrEmpty(ddlProcessAdd.Text) Then

                        Dim txtWO As TextBox = DirectCast(gvData.Rows(i).FindControl("txtWO"), TextBox)
                        Dim lblNo As Label = DirectCast(gvData.Rows(i).FindControl("lblNo"), Label)
                        Dim lblPkTrProductionPlanId As Label = DirectCast(gvData.Rows(i).FindControl("lblPkTrProductionPlanId"), Label)
                        Dim ProductionPlanCode As Label = DirectCast(gvData.Rows(i).FindControl("lblProductionPlanCode"), Label)
                        Dim txtSalesOrderNoAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox)
                        Dim txtCustomerAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtCustomerAdd"), TextBox)
                        Dim itemName As String
                        Dim itemCode As String
                        If ddlProcessAdd.Text = "P4" Or ddlProcessAdd.Text = "P5" Then
                            itemName = ""
                        Else
                            itemName = SelectedPlanText(DirectCast(gvData.Rows(i).FindControl("ddlProduct"), DropDownList))
                            itemCode = If(itemName = "", "", ItemRepository.GetItemParentByItemName(itemName).ItemParentCode)
                        End If
                        Dim itemParent As MsItemParent = If(itemName = "", Nothing, ItemRepository.GetItemParentByItemCode(itemCode))
                        Dim itemCategory As New MsItemCategory
                        If (Not itemParent Is Nothing) Then
                            itemCategory = ItemRepository.GetItemCategoryById(itemParent.Fk_MsItemCategory)
                        End If

                        Dim StockSO As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockSO"), Label).Text
                        Dim StockWH As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockWH"), Label).Text
                        Dim StockWP As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockWP"), Label).Text

                        Dim materialCode As String = DirectCast(gvData.Rows(i).FindControl("ddlMaterial"), DropDownList).SelectedValue
                        Dim materialName As String = SelectedPlanText(DirectCast(gvData.Rows(i).FindControl("ddlMaterial"), DropDownList))
                        Dim materialGrade As String = DirectCast(gvData.Rows(i).FindControl("lblGradeAdd"), Label).Text

                        Dim qtyadd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtQtyAdd"), TextBox)
                        Dim qty As Integer = If(qtyadd.Text = "", 0, CType(qtyadd.Text, Integer))
                        Dim soNo As String = IIf(DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox).Text = "", Session("txtSalesOrderP4"), DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox).Text)
                        Dim pkSoId As Integer = If(soNo = "", 0, SalesOrderRepository.GetSalesOrderHeaderBySOCode(soNo).PK_TrSalesOrderHeader)

                        Dim soDetail As TrSalesOrderDetail = If(pkSoId = 0, Nothing, SalesOrderRepository.GetSalesOrderDetailById(pkSoId))
                        Dim msUom As MsUom = If(soDetail Is Nothing, Nothing, UomRepository.GetMsUomById(soDetail.Fk_MsUOM))

                        Dim hfToolingIdMale As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfToolingIdMale"), HiddenField)
                        Dim toolingMale As String = DirectCast(gvData.Rows(i).FindControl("txtMaleAdd"), TextBox).Text
                        Dim hfToolingIdFemale As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfToolingIdFemale"), HiddenField)
                        Dim toolingFemale As String = DirectCast(gvData.Rows(i).FindControl("txtFemaleAdd"), TextBox).Text


                        Dim mc As String = DirectCast(gvData.Rows(i).FindControl("txtMcAdd"), TextBox).Text
                        Dim hfMCId As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfMCId"), HiddenField)
                        Dim machine As MsMachineChamber = If(mc = "", New MsMachineChamber, MsMachineRepository.GetMachineByCode(mc))
                        Dim machineId As Long = If(mc = "", 0, machine.Pk_MsMachineChamber)

                        Dim hfChamberId As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfChamberId"), HiddenField)
                        Dim sChamber As String = machine.Fk_MsChamber.ToString
                        Dim txtSChamberAdd As String = DirectCast(gvData.Rows(i).FindControl("txtSChamberAdd"), TextBox).Text

                        Dim cav As String = DirectCast(gvData.Rows(i).FindControl("txtCavAdd"), TextBox).Text

                        Dim ct As String = DirectCast(gvData.Rows(i).FindControl("txtCtAdd"), TextBox).Text

                        Dim txtStartDateAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtStartDateAdd"), TextBox)
                        Dim txtStartTimeAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtStartTimeAdd"), TextBox)

                        If txtStartDateAdd.Text = "" Then
                            txtStartDateAdd.Text = Date.Now
                            txtStartTimeAdd.Text = Date.Now
                        End If

                        Dim startDate As DateTime = CType(txtStartDateAdd.Text, DateTime)
                        Dim startTime As DateTime = CType(txtStartTimeAdd.Text, DateTime)
                        Dim prodStartDate As DateTime = New DateTime(startDate.Year, startDate.Month, startDate.Day, startTime.Hour,
                                                                     startTime.Minute, startTime.Second)

                        Dim txtFinishDateAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtFinishDateAdd"), TextBox) 'CType(grvDataRow.FindControl("txtFinishDateAdd"), TextBox)
                        Dim txtFinishTimeAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtFinishTimeAdd"), TextBox) 'CType(grvDataRow.FindControl("txtFinishTimeAdd"), TextBox)

                        If txtFinishDateAdd.Text = "" Then
                            txtFinishDateAdd.Text = Date.Now
                            txtFinishTimeAdd.Text = Date.Now
                        End If

                        Dim finishDate As DateTime = CType(txtFinishDateAdd.Text, DateTime)
                        Dim finishTime As DateTime = CType(txtFinishTimeAdd.Text, DateTime)
                        Dim prodFinishDate As DateTime = New DateTime(finishDate.Year, finishDate.Month, finishDate.Day,
                                                                      finishTime.Hour, finishTime.Minute, finishTime.Second)
                        Dim iTotalTime As String = DirectCast(gvData.Rows(i).FindControl("txtTotalTimeAdd"), TextBox).Text
                        If iTotalTime = "" Then
                            iTotalTime = "0"
                        End If

                        Dim totalTime As String = CType(iTotalTime, String)
                        Dim ddeliveryDate As String = DirectCast(gvData.Rows(i).FindControl("txtDeliveryDateAdd"), TextBox).Text

                        If ddeliveryDate = "" Then
                            ddeliveryDate = "1900-01-01"
                        End If

                        Dim deliveryDate As DateTime = CType(ddeliveryDate, DateTime)

                        Dim remarks As String = DirectCast(gvData.Rows(i).FindControl("txtRemarkAdd"), TextBox).Text 'CType(grvDataRow.FindControl("txtRemarkAdd"), TextBox).Text

                        If Not String.IsNullOrWhiteSpace(lblPkTrProductionPlanId.Text) Then
                            Row(0) = Convert.ToInt64(lblPkTrProductionPlanId.Text)
                        End If
                        Row(1) = ProductionPlanCode.Text
                        Row(2) = ddlProcessAdd.Text
                        Row(3) = txtSalesOrderNoAdd.Text
                        Row(4) = txtCustomerAdd.Text

                        Row(5) = itemCode
                        Row(6) = itemName
                        Row(7) = materialCode
                        Row(8) = materialName
                        Row(9) = materialGrade
                        Row(10) = qty

                        If (Not msUom Is Nothing) Then
                            If msUom.pk_MsUoM > 0 Then
                                Row(11) = msUom.UoMName
                            End If
                        Else
                            Row(11) = 0
                        End If

                        Row(12) = toolingMale ' toolingMale.ToolingName
                        Row(13) = toolingFemale ' toolingFemale.ToolingName
                        Row(14) = txtSChamberAdd
                        Row(15) = mc

                        Row(16) = cav
                        Row(17) = ct
                        Row(18) = prodStartDate
                        Row(19) = startDate.ToString("dd-MMM-yyyy")
                        Row(20) = startTime.ToString("HH:mm:ss")

                        Row(21) = prodFinishDate
                        Row(22) = finishDate.ToString("dd-MMM-yyyy")
                        Row(23) = finishTime.ToString("HH:mm:ss")
                        Row(24) = totalTime
                        Row(25) = deliveryDate.ToString("dd-MMM-yyyy")

                        Row(26) = remarks

                        If ddlProcessAdd.Text = "P2" Then
                            Row(27) = If(StockSO = "", 0, StockSO)  'TODO: sepertinya Qty + 10% Qty SO
                            Row(28) = If(StockWH = "", 0, StockWH)
                            Row(29) = If(StockWP = "", 0, StockWP)
                        Else
                            Row(27) = 0
                            Row(28) = 0
                            Row(29) = 0
                        End If
                        Row(30) = Convert.ToInt64(lblNo.Text)
                        Row(31) = txtWO.Text
                        Row(32) = hfToolingIdMale.Value
                        Row(33) = hfToolingIdFemale.Value
                        Row(34) = hfChamberId.Value

                        dt.Rows.Add(Row)
                    End If
                Next

            End If

            If isPush Then
                dt.DefaultView.Sort = "MC ASC"
                dt = dt.DefaultView.ToTable()
                ViewState("dt") = dt
                ViewState("dtGrid") = dt
                gvData.DataSource = Nothing
                gvData.DataSource = dt
                gvData.DataBind()
            Else
                dt.DefaultView.Sort = "MC ASC, ProdPlanStartDateTime ASC, ProdPlanFinishDateTime ASC, ItemName ASC"
                dt = dt.DefaultView.ToTable()
                ViewState("dt") = dt
                ViewState("dtGrid") = dt
                gvData.DataSource = Nothing
                gvData.DataSource = dt
                gvData.DataBind()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    'Protected Sub btnSample_Click(sender As Object, e As EventArgs) Handles btnSample.Click
    '    SortOrderGrid()
    '    'SortOrderGridBackup()
    'End Sub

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

    Protected Sub txtFinishDateAdd_TextChanged(sender As Object, e As EventArgs)
        Try
            Dim rows As GridViewRow = TryCast((TryCast(sender, TextBox)).NamingContainer, GridViewRow)
            Dim qty As TextBox = CType(rows.FindControl("txtQtyAdd"), TextBox)
            Dim cav As TextBox = CType(rows.FindControl("txtCavAdd"), TextBox)
            Dim ct As TextBox = CType(rows.FindControl("txtCtAdd"), TextBox)
            Dim startDate As TextBox = CType(rows.FindControl("txtStartDateAdd"), TextBox)
            Dim startTime As TextBox = CType(rows.FindControl("txtStartTimeAdd"), TextBox)
            Dim finishDate As TextBox = CType(rows.FindControl("txtFinishDateAdd"), TextBox)
            Dim finishTime As TextBox = CType(rows.FindControl("txtFinishTimeAdd"), TextBox)
            Dim totalTime As TextBox = CType(rows.FindControl("txtTotalTimeAdd"), TextBox)

            Dim Plan As DropDownList = CType(rows.FindControl("ddlProcessAdd"), DropDownList)
            Dim ArrayTotalTime As Array
            Dim vshours As Integer
            Dim vsmunite As Integer
            Dim vsseconds As Integer
            Dim TS As New TimeSpan()
            Dim todateTime As DateTime

            If Plan.Text = "P1" Then

                calculateformula(rows.RowIndex, True, "FinishTime")
                'ArrayTotalTime = totalTime.Text.Split(":")
                'vshours = ArrayTotalTime(0)
                'vsmunite = ArrayTotalTime(1)
                'vsseconds = ArrayTotalTime(2)

                'TS = New TimeSpan(0, vshours, vsmunite, vsseconds)

                'todateTime = Convert.ToDateTime(finishDate.Text + " " + finishTime.Text)
                'startDate.Text = todateTime.Add(-TS).ToString("dd-MMM-yyyy")
                'startTime.Text = todateTime.Add(-TS).ToString("HH:mm:ss")
            ElseIf Plan.Text = "P2" Then
                'ubah finish date sesuai qty dan start date
                ' hitung ulang time berdasarkan qty 
                Dim iSecond As Double = Int32.Parse(qty.Text) / Int32.Parse(cav.Text) * Int32.Parse(ct.Text)
                Dim iSpan As TimeSpan = TimeSpan.FromSeconds(iSecond)
                Dim TotalTimeAdd As String = String.Format("{0:D2}:{1:D2}:{2:D2}", iSpan.Hours, iSpan.Minutes, iSpan.Seconds)
                Dim vTotalTime As Array = TotalTimeAdd.Split(":")
                vshours = vTotalTime(0)
                vsmunite = vTotalTime(1)
                vsseconds = vTotalTime(2)

                Dim vstartdatetime As DateTime = Date.Parse(startDate.Text + " " + startTime.Text)
                TS = New TimeSpan(0, vshours, vsmunite, vsseconds)

                'get new finish date  
                Dim vFSechond As String = ""
                Dim vFMunite As String = ""
                Dim vHours As String = ""
                Dim FHours As Integer = 0
                Dim FMunite As Integer = 0
                Dim FSechond As Integer = 0
                Dim vFinishTime As String = ""

                vFinishTime = vstartdatetime.Add(TS).ToString("HH:mm:ss")
                FHours = Int16.Parse(vFinishTime.Substring(0, 2))
                FMunite = Int16.Parse(vFinishTime.Substring(3, 2))
                FSechond = Int16.Parse(vFinishTime.Substring(6, 2))

                vFSechond = IIf(FSechond.ToString.Length = 1, "0" + FSechond.ToString, FSechond)

                vFMunite = IIf(FMunite.ToString.Length = 1, "0" + FMunite.ToString, FMunite)

                vHours = IIf(FHours.ToString.Length = 1, "0" + FHours.ToString, FHours)

                totalTime.Text = TotalTimeAdd
                finishDate.Text = vstartdatetime.Add(TS).ToString("dd-MMM-yyyy")
                finishTime.Text = IIf(Len(FHours.ToString()) = 1, "0" & FHours.ToString(), FHours.ToString()) & ":" & vFMunite.ToString() & ":" & vFSechond.ToString()
            ElseIf Plan.Text = "P4" Or Plan.Text = "P5" Then
                If Not String.IsNullOrEmpty(finishTime.Text) Then
                    Dim sstartTime As DateTime = Convert.ToDateTime(startDate.Text + " " + startTime.Text)
                    Dim sendTime As DateTime = Convert.ToDateTime(finishDate.Text + " " + finishTime.Text)
                    Dim vTime As TimeSpan = sendTime - sstartTime
                    totalTime.Text = vTime.ToString
                End If
            End If
        Catch ex As Exception
            MessageError(Me, "Error", ex.Message)
            ApplicationLogger.Error("txtFinishDateAdd_TextChanged", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtFinishTimeAdd_TextChanged(sender As Object, e As EventArgs)
        Try

            'btnSave.Enabled = False
            btnCheckConflicted.Enabled = True
            Dim rowIndex As GridViewRow = TryCast((TryCast(sender, TextBox)).NamingContainer, GridViewRow)
            Dim vError As String = ""
            Dim prodPlanProcess As String = DirectCast(gvData.Rows(rowIndex.RowIndex).FindControl("ddlProcessAdd"), DropDownList).SelectedValue
            Dim vStartDate As TextBox = DirectCast(gvData.Rows(rowIndex.RowIndex).FindControl("txtStartDateAdd"), TextBox)
            Dim vFinishDate As TextBox = DirectCast(gvData.Rows(rowIndex.RowIndex).FindControl("txtFinishDateAdd"), TextBox)
            Dim vstarttime As TextBox = DirectCast(gvData.Rows(rowIndex.RowIndex).FindControl("txtStartTimeAdd"), TextBox)
            Dim vfinishtime As TextBox = DirectCast(gvData.Rows(rowIndex.RowIndex).FindControl("txtFinishTimeAdd"), TextBox)
            Dim vtotaltime As TextBox = DirectCast(gvData.Rows(rowIndex.RowIndex).FindControl("txtTotalTimeAdd"), TextBox)
            Dim txtRemarkAdd As TextBox = DirectCast(gvData.Rows(rowIndex.RowIndex).FindControl("txtRemarkAdd"), TextBox)
            Dim cav As String = DirectCast(gvData.Rows(rowIndex.RowIndex).FindControl("txtCavAdd"), TextBox).Text
            Dim ct As String = DirectCast(gvData.Rows(rowIndex.RowIndex).FindControl("txtCtAdd"), TextBox).Text
            Dim qtyadd As TextBox = DirectCast(gvData.Rows(rowIndex.RowIndex).FindControl("txtQtyAdd"), TextBox)
            Dim qty As Integer = If(qtyadd.Text = "", 0, CType(qtyadd.Text, Integer))
            Dim TotalTime As TextBox = DirectCast(gvData.Rows(rowIndex.RowIndex).FindControl("txtTotalTimeAdd"), TextBox)
            Dim lblQtySo As Label = DirectCast(gvData.Rows(rowIndex.RowIndex).FindControl("lblItemStockSO"), Label)
            Dim wo As TextBox = DirectCast(gvData.Rows(rowIndex.RowIndex).FindControl("txtWO"), TextBox)
            Dim mc As TextBox = DirectCast(gvData.Rows(rowIndex.RowIndex).FindControl("txtMcAdd"), TextBox)
            Dim hdnWO As HiddenField = DirectCast(gvData.Rows(rowIndex.RowIndex).FindControl("hfWO"), HiddenField)

            'convert to datetime
            Dim todate As DateTime = Convert.ToDateTime(vFinishDate.Text)
            Dim fromdate As DateTime = Convert.ToDateTime(vStartDate.Text)
            Dim todateTime As DateTime = Convert.ToDateTime(vFinishDate.Text + " " + vfinishtime.Text)
            Dim fromdateTime As DateTime = Convert.ToDateTime(vStartDate.Text + " " + vstarttime.Text)

            Dim ArrayTotalTime As Array
            Dim vshours As Integer
            Dim vsmunite As Integer
            Dim vsseconds As Integer
            Dim TS As New TimeSpan()

            If prodPlanProcess = "P1" Then
                calculateformula(rowIndex.RowIndex, True, "FinishTime")
                'updatePanelgv.Update()
            ElseIf prodPlanProcess = "P2" Then

                'total time P2
                Dim d1 As DateTime = Convert.ToDateTime(vStartDate.Text + " " + vstarttime.Text)
                Dim d2 As DateTime = Convert.ToDateTime(vFinishDate.Text + " " + vfinishtime.Text)


                Dim hours = (d2 - d1).Hours + ((d2 - d1).Days * 24)
                Dim munite As Integer = (d2 - d1).Minutes
                Dim seconds As Integer = (d2 - d1).Seconds
                Dim totalhour As String = (IIf(Len(hours.ToString()) = 1, "0" & hours.ToString(), hours.ToString()) + ":" + IIf(Len(munite.ToString()) = 1, "0" & munite.ToString(), munite.ToString()) + ":" + IIf(Len(seconds.ToString()) = 1, "0" & seconds.ToString(), seconds.ToString()))

                Dim TTF As New TimeSpan
                TTF = d2.Subtract(d1)

                Dim TotalDay As Double = TTF.TotalDays
                Dim TotalSecond As Double = TTF.TotalSeconds
                Dim _TotalTime As Double = TTF.TotalHours
                Dim NewTotalTime As String = _TotalTime.ToString()

                Dim iSpan As TimeSpan = TimeSpan.FromSeconds(TotalSecond)

                NewTotalTime = String.Format("{0:D2}:{1:D2}:{2:D2}", iSpan.Hours, iSpan.Minutes, iSpan.Seconds)
                ArrayTotalTime = NewTotalTime.Split(":")
                vshours = ArrayTotalTime(0)
                vsmunite = ArrayTotalTime(1)
                vsseconds = ArrayTotalTime(2)

                TS = New TimeSpan(0, vshours, vsmunite, vsseconds)
                Dim oldFinishDate As String = vFinishDate.Text
                Dim oldFinishTime As String = vfinishtime.Text
                Dim NewQty As Integer = _TotalTime * Convert.ToInt64(cav) * Convert.ToInt64(ct)
                If NewQty > Convert.ToInt64(lblQtySo.Text) Then
                    'RowColourGridError(i)
                    'vError = "The time you entered resulted in an insufficient qty. Please change finish date time."

                    'If Not String.IsNullOrEmpty(vError) Then
                    '    ErrMessagePlan(vError)
                    'End If

                    'Return
                Else
                    RowColourGridNormal()
                    qtyadd.Text = NewQty
                    TotalTime.Text = totalhour
                End If

            ElseIf prodPlanProcess = "P3" Then
                calculateformula(rowIndex.RowIndex, True, "FinishTime")

                'TS = New TimeSpan(0, 0, 30, 0)

                'Dim vstartdate_ As String = todateTime.Add(-TS).ToString("dd-MMM-yyyy")
                'Dim vstarttime_ As String = todateTime.Add(-TS).ToString("HH:mm:ss")

                'vStartDate.Text = vstartdate_
                'vstarttime.Text = vstarttime_
            ElseIf prodPlanProcess = "P4" Or prodPlanProcess = "P5" Then

                Dim hours = (todateTime - fromdateTime).Hours + ((todateTime - fromdateTime).Days * 24)
                Dim munite As Integer = (todateTime - fromdateTime).Minutes
                Dim seconds As Integer = (todateTime - fromdateTime).Seconds
                Dim totalhour As String = (IIf(Len(hours.ToString()) = 1, "0" & hours.ToString(), hours.ToString()) + ":" + IIf(Len(munite.ToString()) = 1, "0" & munite.ToString(), munite.ToString()) + ":" + IIf(Len(seconds.ToString()) = 1, "0" & seconds.ToString(), seconds.ToString()))

                If Not String.IsNullOrWhiteSpace(totalhour) Then
                    vtotaltime.Text = totalhour
                End If

                'Pada saat P4/P5 input finish date maka action textchange selipkan WO yang paling dekat dengan jam P4/P5.
                'Dim dt As New DataTable()
                'dt = TryCast(ViewState("dt"), DataTable)
                'For Each rows In dt.Rows
                '    Dim ddlProcessAdd As String = rows("ProductionPlanProcess").ToString()

                '    Dim mcx As String = rows("MC").ToString()
                '    If mcx = mc.Text Then
                '        Dim StartDateAdd As String = rows("StartDate").ToString()
                '        Dim StartTimeAdd As String = rows("StartTime").ToString()
                '        Dim FinishDateAdd As String = rows("FinishDate").ToString()
                '        Dim FinishTimeAdd As String = rows("FinishTime").ToString()
                '        Dim WO_ As String = rows("WorkOrderCode").ToString()

                '        If Convert.ToDateTime(vStartDate.Text + " " + vstarttime.Text) > Convert.ToDateTime(StartDateAdd + " " + StartTimeAdd) AndAlso Convert.ToDateTime(vStartDate.Text + " " + vstarttime.Text) < Convert.ToDateTime(FinishDateAdd + " " + FinishTimeAdd) Then
                '            ' insert WO to P4
                '            wo.Text = WO_
                '            hdnWO.Value = WO_
                '            RefreshTemp()
                '            Exit Sub
                '        End If

                '    End If
                'Next

            End If
            Me.Focus()
            RefreshTemp()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "callCSSCombobox();", True)
            updatePanelgv.Update()
        Catch ex As Exception
            MessageError(Me, "Error", ex.Message)
            ApplicationLogger.Error("txtFinishTimeAdd_TextChanged", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub txtQtyAdd_TextChanged(sender As Object, e As EventArgs)
        Try
            Dim row As GridViewRow = TryCast((TryCast(sender, TextBox)).NamingContainer, GridViewRow)
            Dim txtQtyAdd As TextBox = CType(row.FindControl("txtQtyAdd"), TextBox)
            Dim txtCavAdd As TextBox = CType(row.FindControl("txtCavAdd"), TextBox)
            'btnSave.Enabled = False
            btnCheckConflicted.Enabled = True
            Dim msg As String = ""
            If txtQtyAdd.Text < 1 Then
                'MessageSuccess(Me, "success", "Quantity can't be minus or zero!")
                'MessageWarning(Me, "Warning", "Quantity can't be minus or zero!")
            Else
                RoundUpQty(sender, e)
                calculateformula(row.RowIndex, False, "")
            End If
            RefreshTemp()
        Catch ex As Exception
            MessageError(Me, "Error", ex.Message)
            ApplicationLogger.Error("txtFinishTimeAdd_TextChanged", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub

    Sub RoundUpQty(sender As Object, e As EventArgs)
        Dim row As GridViewRow = TryCast((TryCast(sender, TextBox)).NamingContainer, GridViewRow)
        Dim txtQtyAdd As TextBox = CType(row.FindControl("txtQtyAdd"), TextBox)
        Dim txtCavAdd As TextBox = CType(row.FindControl("txtCavAdd"), TextBox)
        Dim result As Double = 0.0
        Dim theNumber As Double
        Dim vQty As Double = Int32.Parse(txtQtyAdd.Text) / Int32.Parse(txtCavAdd.Text)
        theNumber = vQty
        Dim theRounded = Math.Sign(theNumber) * Math.Floor(Math.Abs(theNumber) * 1) / 1.0
        txtQtyAdd.Text = theRounded * Int32.Parse(txtCavAdd.Text)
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

        Dim ReturnCalcutale As String = productionRepo.CalculateTimePPIC(prodPlanProcess, Int16.Parse(Qty.Text), Int16.Parse(Cav.Text), Int16.Parse(Ct.Text), StartDate.Text, StartTime.Text, "", "", "", True, "", "")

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

        'Dim row As GridViewRow = TryCast((TryCast(sender, TextBox)).NamingContainer, GridViewRow)
        'Dim txt As TextBox = CType(row.FindControl("txtTotalTimeAdd"), TextBox)
        'calculateformula(row.RowIndex, True, "TotalTime")

        If prodPlanProcess = "P1" Then



            Dim ReturnCalcutale As String = productionRepo.CalculateTimePPIC(prodPlanProcess, 0, 0, 0, StartDate.Text, StartTime.Text, FinishDate.Text, FinishTime.Text, "", True, "", "")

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

            Dim ReturnCalcutale As String = productionRepo.CalculateTimePPIC(prodPlanProcess, 0, 0, 0, StartDate.Text, StartTime.Text, FinishDate.Text, FinishTime.Text, "", True, "", "")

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
    ' Snapshot posted controls before DataBind discards the current row templates.
    Private Function CapturePlanDraft() As DataTable
        Dim dt As New DataTable()
        dt.Columns.Add("RowNumber")
        dt.Columns.Add("Pk_TrProductionPlan")
        dt.Columns.Add("ProductionPlanCode")
        dt.Columns.Add("ProductionPlanProcess")
        dt.Columns.Add("SalesOrderCode")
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
        dt.Columns.Add("CycleTime")
        dt.Columns.Add("StartDate")
        dt.Columns.Add("StartTime")
        dt.Columns.Add("FinishDate")
        dt.Columns.Add("FinishTime")
        dt.Columns.Add("TotalTime")
        dt.Columns.Add("DeliveryDate")
        dt.Columns.Add("Remarks")
        dt.Columns.Add("Action")
        dt.Columns.Add("ProdPlanStartDateTime")
        dt.Columns.Add("ProdPlanFinishDateTime")
        dt.Columns.Add("Fk_MsSteamChamber")
        For Each id As String In DraftHiddenIds
            dt.Columns.Add(id)
        Next
        dt.Columns.Add("DraftChecked", GetType(Boolean))
        For Each gridRow As GridViewRow In gvData.Rows
            Dim draft As DataRow = dt.NewRow()
            draft("RowNumber") = (gridRow.RowIndex + 1).ToString(CultureInfo.InvariantCulture)
            draft("Pk_TrProductionPlan") = DirectCast(gridRow.FindControl("lblPkTrProductionPlanId"), Label).Text
            draft("ProductionPlanCode") = DirectCast(gridRow.FindControl("lblProductionPlanCode"), Label).Text
            draft("ProductionPlanProcess") = DirectCast(gridRow.FindControl("ddlProcessAdd"), DropDownList).Text
            draft("SalesOrderCode") = DirectCast(gridRow.FindControl("txtSalesOrderNoAdd"), TextBox).Text
            draft("WorkOrderCode") = DirectCast(gridRow.FindControl("txtWO"), TextBox).Text
            draft("Customer") = DirectCast(gridRow.FindControl("txtCustomerAdd"), TextBox).Text
            draft("ItemCode") = DirectCast(gridRow.FindControl("ddlProduct"), DropDownList).SelectedValue
            draft("ItemName") = SelectedPlanText(DirectCast(gridRow.FindControl("ddlProduct"), DropDownList))
            draft("StockWH") = DirectCast(gridRow.FindControl("lblItemStockWH"), Label).Text
            draft("StockWP") = DirectCast(gridRow.FindControl("lblItemStockWP"), Label).Text
            draft("StockSO") = DirectCast(gridRow.FindControl("lblItemStockSO"), Label).Text
            draft("MaterialCode") = DirectCast(gridRow.FindControl("ddlMaterial"), DropDownList).SelectedValue
            draft("MaterialName") = SelectedPlanText(DirectCast(gridRow.FindControl("ddlMaterial"), DropDownList))
            draft("Grade") = DirectCast(gridRow.FindControl("lblGradeAdd"), Label).Text
            draft("Quantity") = DirectCast(gridRow.FindControl("txtQtyAdd"), TextBox).Text
            draft("Unit") = DirectCast(gridRow.FindControl("txtUnitAdd"), TextBox).Text
            draft("ToolingMale") = DirectCast(gridRow.FindControl("txtMaleAdd"), TextBox).Text
            draft("Fk_MsMaleTooling") = DirectCast(gridRow.FindControl("hfToolingIdMale"), HiddenField).Value
            draft("ToolingFemale") = DirectCast(gridRow.FindControl("txtFemaleAdd"), TextBox).Text
            draft("Fk_MsFemaleTooling") = DirectCast(gridRow.FindControl("hfToolingIdFemale"), HiddenField).Value
            draft("ChamberCode") = DirectCast(gridRow.FindControl("txtSChamberAdd"), TextBox).Text
            draft("MC") = DirectCast(gridRow.FindControl("txtMcAdd"), TextBox).Text
            draft("Cavity") = DirectCast(gridRow.FindControl("txtCavAdd"), TextBox).Text
            draft("CycleTime") = DirectCast(gridRow.FindControl("txtCtAdd"), TextBox).Text
            draft("StartDate") = DirectCast(gridRow.FindControl("txtStartDateAdd"), TextBox).Text
            draft("StartTime") = DirectCast(gridRow.FindControl("txtStartTimeAdd"), TextBox).Text
            draft("FinishDate") = DirectCast(gridRow.FindControl("txtFinishDateAdd"), TextBox).Text
            draft("FinishTime") = DirectCast(gridRow.FindControl("txtFinishTimeAdd"), TextBox).Text
            draft("TotalTime") = DirectCast(gridRow.FindControl("txtTotalTimeAdd"), TextBox).Text
            draft("DeliveryDate") = DirectCast(gridRow.FindControl("txtDeliveryDateAdd"), TextBox).Text
            draft("Remarks") = DirectCast(gridRow.FindControl("txtRemarkAdd"), TextBox).Text
            draft("ProdPlanStartDateTime") = DirectCast(gridRow.FindControl("lblProdPlanStartDateTime"), Label).Text
            draft("ProdPlanFinishDateTime") = DirectCast(gridRow.FindControl("lblProdPlanFinishDateTime"), Label).Text
            draft("Fk_MsSteamChamber") = DirectCast(gridRow.FindControl("hfChamberId"), HiddenField).Value
            For Each id As String In DraftHiddenIds
                draft(id) = DirectCast(gridRow.FindControl(id), HiddenField).Value
            Next
            draft("DraftChecked") = DirectCast(gridRow.FindControl("chkproses"), CheckBox).Checked
            dt.Rows.Add(draft)
        Next
        Return dt
    End Function

    Private Shared ReadOnly DraftHiddenIds As String() = {"hfPkSOId", "hfCustomerAddCode", "hfLengthTooling", "hfWidthTooling", "hfHeigthTooling", "hfMCId"}

    Private Shared Sub RestorePlanSelection(list As DropDownList, value As String, caption As String, isDraft As Boolean)
        Dim entry As ListItem = list.Items.FindByValue(value)
        If entry Is Nothing AndAlso isDraft AndAlso (value <> String.Empty OrElse list.Items.Count > 0) Then
            entry = New ListItem(If(String.IsNullOrEmpty(caption), value, caption), value)
            list.Items.Insert(0, entry)
        End If
        If entry IsNot Nothing Then
            list.ClearSelection()
            entry.Selected = True
        End If
    End Sub

    Private Shared Function SelectedPlanText(list As DropDownList) As String
        Return If(list Is Nothing OrElse list.SelectedItem Is Nothing, String.Empty, list.SelectedItem.Text)
    End Function

    Private Sub AppendPlanDrafts(ParamArray processes As String())
        Try
            Dim draft As DataTable = CapturePlanDraft()
            For Each processCode As String In processes
                Dim row As DataRow = draft.NewRow()
                row("RowNumber") = (draft.Rows.Count + 1).ToString(CultureInfo.InvariantCulture)
                row("ProductionPlanProcess") = processCode
                row("DraftChecked") = False
                draft.Rows.Add(row)
            Next
            gvData.Visible = True
            gvData.DataSource = draft
            gvData.DataBind()
            RefreshTemp()
            ViewState("dt") = draft
            ViewState("dtGrid") = draft
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnAddRow_Click(sender As Object, e As EventArgs)
        AppendPlanDrafts(String.Empty)
    End Sub

    Protected Sub btnAddRowGroup_Click(sender As Object, e As EventArgs)
        AppendPlanDrafts("P1", "P2", "P3")
    End Sub

    Protected Sub btnSalesOrderNoAdd_Click(sender As Object, e As EventArgs)
        Try
            Dim gvRow As GridViewRow = CType(CType(sender, Control).Parent.Parent,
                                       GridViewRow)
            Session("rowIndex") = gvRow.RowIndex
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub

    'Protected Sub btnMaterialCodeAdd_Click(sender As Object, e As EventArgs)
    '    Try
    '        Dim gvRow As GridViewRow = CType(CType(sender, Control).Parent.Parent,
    '                                   GridViewRow)
    '        Session("rowIndex") = gvRow.RowIndex
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try

    'End Sub
    Public Sub RefreshTemp()
        For i = 0 To gvData.Rows.Count - 1

            Dim prodPlanProcess As String = DirectCast(gvData.Rows(i).FindControl("ddlProcessAdd"), DropDownList).SelectedValue
            Dim txtQtyAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtQtyAdd"), TextBox)
            Dim txtUnitAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtUnitAdd"), TextBox)
            Dim txtCtAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtCtAdd"), TextBox)
            Dim txtSalesOrderNoAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox)
            Dim ddlMaterial As DropDownList = DirectCast(gvData.Rows(i).FindControl("ddlMaterial"), DropDownList)
            Dim txtCustomerAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtCustomerAdd"), TextBox)
            Dim ddlProduct As DropDownList = DirectCast(gvData.Rows(i).FindControl("ddlProduct"), DropDownList)
            Dim lblProduct As Label = DirectCast(gvData.Rows(i).FindControl("lblProduct"), Label)
            Dim txtMaleAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtMaleAdd"), TextBox)
            Dim txtFemaleAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtFemaleAdd"), TextBox)
            Dim txtSChamberAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtSChamberAdd"), TextBox)
            Dim txtMcAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtMcAdd"), TextBox)
            Dim txtCavAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtCavAdd"), TextBox)
            Dim lblItemStockWH As Label = DirectCast(gvData.Rows(i).FindControl("lblItemStockWH"), Label)
            Dim lblItemStockWP As Label = DirectCast(gvData.Rows(i).FindControl("lblItemStockWP"), Label)
            Dim lblItemStockSO As Label = DirectCast(gvData.Rows(i).FindControl("lblItemStockSO"), Label)
            Dim btnSalesOrderNoAdd As Button = DirectCast(gvData.Rows(i).FindControl("btnSalesOrderNoAdd"), Button)
            'Dim btnMaterialCodeAdd As Button = DirectCast(gvData.Rows(i).FindControl("btnMaterialCodeAdd"), Button)
            Dim btnMaleAdd As Button = DirectCast(gvData.Rows(i).FindControl("btnMaleAdd"), Button)
            Dim btnFemaleAdd As Button = DirectCast(gvData.Rows(i).FindControl("btnFemaleAdd"), Button)
            Dim btnSChamberAdd As Button = DirectCast(gvData.Rows(i).FindControl("btnSChamberAdd"), Button)
            Dim btnMCAdd As Button = DirectCast(gvData.Rows(i).FindControl("btnMCAdd"), Button)
            'Dim lblCode As Label = DirectCast(gvData.Rows(i).FindControl("lblCode"), Label)
            'Dim btnItemSo As Button = DirectCast(gvData.Rows(i).FindControl("btnItemSo"), Button)
            Dim txtStartDateAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtStartDateAdd"), TextBox)
            Dim txtStartTimeAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtStartTimeAdd"), TextBox)
            Dim txtFinishDateAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtFinishDateAdd"), TextBox)
            Dim txtFinishTimeAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtFinishTimeAdd"), TextBox)
            Dim txtTotalTimeAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtTotalTimeAdd"), TextBox)
            Dim txtDeliveryDateAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtDeliveryDateAdd"), TextBox)
            Dim txtWO As TextBox = DirectCast(gvData.Rows(i).FindControl("txtWO"), TextBox)

            txtWO.ReadOnly = True
            txtSalesOrderNoAdd.ReadOnly = True
            txtCustomerAdd.ReadOnly = True
            'txtItemParentNameAdd.ReadOnly = True
            txtMaleAdd.ReadOnly = True
            txtFemaleAdd.ReadOnly = True
            txtSChamberAdd.ReadOnly = True
            txtMcAdd.ReadOnly = True
            txtUnitAdd.ReadOnly = True
            txtCavAdd.ReadOnly = True
            txtCtAdd.ReadOnly = True
            txtDeliveryDateAdd.ReadOnly = True
            ddlMaterial.Visible = False

            If (prodPlanProcess = "P1") Then
                txtCustomerAdd.Visible = True
                txtQtyAdd.Visible = False
                txtUnitAdd.Visible = False
                lblProduct.Visible = False
            End If
            If (prodPlanProcess = "P2") Then
                txtCustomerAdd.Visible = True
                txtQtyAdd.Visible = True
                txtUnitAdd.Visible = True
                txtCtAdd.Visible = True
                lblItemStockWH.Visible = True
                lblItemStockWP.Visible = True
                lblItemStockSO.Visible = True
                'lblCode.Visible = True
                ddlMaterial.Visible = True
                'btnMaterialCodeAdd.Visible = True
                txtCavAdd.ReadOnly = False
                txtCtAdd.ReadOnly = False
                txtStartDateAdd.ReadOnly = False
                txtStartTimeAdd.ReadOnly = False
                txtFinishDateAdd.ReadOnly = True
                txtFinishTimeAdd.ReadOnly = True
                txtTotalTimeAdd.ReadOnly = True
                lblProduct.Visible = False
            End If

            If (prodPlanProcess = "P4" Or prodPlanProcess = "P5") Then

                'btnItemSo.Visible = False
                txtUnitAdd.Visible = False
                txtCtAdd.Visible = False
                txtSalesOrderNoAdd.Visible = False
                txtCustomerAdd.Visible = False
                txtWO.Visible = False
                'txtItemParentNameAdd.Visible = False
                txtMaleAdd.Visible = False
                txtFemaleAdd.Visible = False
                txtSChamberAdd.Visible = False
                txtCavAdd.Visible = False
                btnSalesOrderNoAdd.Visible = False
                'btnMaterialCodeAdd.Visible = False
                btnMaleAdd.Visible = False
                btnFemaleAdd.Visible = False
                btnSChamberAdd.Visible = False
                txtMcAdd.Visible = True
                btnMCAdd.Visible = True
                ddlProduct.Visible = False
                lblProduct.Visible = True
                If prodPlanProcess = "P4" Then
                    lblProduct.Text = "STOP"
                    txtDeliveryDateAdd.Visible = False
                Else
                    lblProduct.Text = "SERVICE"
                    txtDeliveryDateAdd.Visible = False
                End If

            End If

        Next
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "callCSSCombobox();", True)
        updatePanelgv.Update()
    End Sub
    Protected Sub AddNewPPICPlan()
        Try
            DeleteProsesDB()
            Dim res As Boolean = False
            Dim strWOPlanCode As String
            Dim tempWOPlanCode As String
            Dim cCounter As New ClsCounter
            Dim strCodePlanCode As String


            'datatable init
            Dim dt As DataTable = New DataTable
            Dim Row As DataRow
            dt.Columns.Add("Pk_TrProductionPlan", GetType(Int64))
            dt.Columns.Add("ProductionPlanCode", GetType(String))
            dt.Columns.Add("ProductionPlanDate", GetType(String))
            dt.Columns.Add("Fk_MsPlant", GetType(String))
            dt.Columns.Add("ProductionPlanType", GetType(String))
            dt.Columns.Add("ProductionPlanProcess", GetType(String))

            dt.Columns.Add("Fk_TrSalesOrder", GetType(Int64))
            dt.Columns.Add("WorkOrderCode", GetType(String))
            dt.Columns.Add("Fk_MsCustomer", GetType(Int64))
            dt.Columns.Add("Fk_MsItem", GetType(Int64))
            dt.Columns.Add("Fk_MsMaterial", GetType(Int64))
            dt.Columns.Add("Fk_MsMaleTooling", GetType(Int64))
            dt.Columns.Add("Fk_MsFemaleTooling", GetType(Int64))
            dt.Columns.Add("Stock", GetType(Int64))
            dt.Columns.Add("Quantity", GetType(Int64))

            dt.Columns.Add("Fk_UomQuantity", GetType(Int64))
            dt.Columns.Add("Fk_MsTooling", GetType(Int64))
            dt.Columns.Add("Fk_MsSteamChamber", GetType(Int64))
            dt.Columns.Add("Fk_MsMachine", GetType(Int64))
            dt.Columns.Add("Cavity", GetType(Int64))

            dt.Columns.Add("CycleTime", GetType(Int64))
            dt.Columns.Add("ProdPlanStartDateTime", GetType(DateTime))
            dt.Columns.Add("ProdPlanFinishDateTime", GetType(DateTime))
            dt.Columns.Add("TotalTime", GetType(String))
            dt.Columns.Add("DeliveryDate", GetType(DateTime))

            dt.Columns.Add("Remarks", GetType(String))
            dt.Columns.Add("Fk_CreatorUser", GetType(Int64))
            dt.Columns.Add("CreatorDate", GetType(DateTime))
            dt.Columns.Add("Fk_EditorUser", GetType(Int64))
            dt.Columns.Add("LastEditorDate", GetType(DateTime))

            dt.Columns.Add("isActive", GetType(Boolean))
            dt.Columns.Add("isEdited", GetType(Int64))
            dt.Columns.Add("Status", GetType(Boolean))
            dt.Columns.Add("StatusActual", GetType(Boolean))
            dt.Columns.Add("Optimize", GetType(Boolean))

            dt.Columns.Add("StockWH", GetType(Int64))
            dt.Columns.Add("StockWP", GetType(Int64))
            dt.Columns.Add("StockSO", GetType(Int64))

            'buat kondisi limit time 4 jam dari sekarang
            'ex. Kalau sekarang jam 12:00, berarti tidak bisa merubah plan dari jam 12:00-16:00.

            '1. Get time now
            Dim dtNow As DateTime
            dtNow = DateTime.Now

            '2. get lenght time from time now
            Dim addHoursLater As DateTime = dtNow.AddHours(CInt(txtLimitTime.Text))


            For i = 0 To gvData.Rows.Count - 1
                strErrorMessage = ""
                Row = dt.NewRow
                Dim prodPlanProcess As String = CType(gvData.Rows(i).FindControl("ddlProcessAdd"), DropDownList).Text
                Dim txtStartDateAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtStartDateAdd"), TextBox)
                Dim txtStartTimeAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtStartTimeAdd"), TextBox)

                If txtStartDateAdd.Text = "" Then
                    txtStartDateAdd.Text = Date.Now
                    txtStartTimeAdd.Text = Date.Now
                End If

                Dim startDate As DateTime = CType(txtStartDateAdd.Text, DateTime)
                Dim startTime As DateTime = CType(txtStartTimeAdd.Text, DateTime)

                Dim prodStartDate As DateTime = New DateTime(startDate.Year, startDate.Month, startDate.Day, startTime.Hour,
                                                                 startTime.Minute, startTime.Second)

                Dim txtFinishDateAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtFinishDateAdd"), TextBox)
                Dim txtFinishTimeAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtFinishTimeAdd"), TextBox)

                If txtFinishDateAdd.Text = "" Then
                    txtFinishDateAdd.Text = Date.Now
                    txtFinishTimeAdd.Text = Date.Now
                End If

                Dim finishDate As DateTime = CType(txtFinishDateAdd.Text, DateTime)
                Dim finishTime As DateTime = CType(txtFinishTimeAdd.Text, DateTime)
                Dim prodFinishDate As DateTime = New DateTime(finishDate.Year, finishDate.Month, finishDate.Day,
                                                                  finishTime.Hour, finishTime.Minute, finishTime.Second)
                Dim prodStartDateLater As DateTime = prodStartDate.AddHours(-CInt(txtLimitTime.Text))

                Dim date1 As Date = Date.Now
                Dim date2 As Date = date1.AddHours(CInt(txtLimitTime.Text))

                Dim span = date2 - date1

                Dim hours1 As Double = span.TotalHours '=4

                'datenow+4 - startDateTime
                Dim span2 = date1 - prodStartDate
                Dim hours As Double = span2.TotalHours

                '3 get startdatetime to compile addHoursLater with 
                If hours1 > hours Then
                    strErrorMessage = "Can not change schedule plan because out of limit time.<br />"
                End If

                If Not String.IsNullOrEmpty(prodPlanProcess) Then
#Region "Inisialisasi Control (ambil dari gridview)"
                    Dim lblPkTrProductionPlanId As Label = DirectCast(gvData.Rows(i).FindControl("lblPkTrProductionPlanId"), Label)
                    Dim lblProcess As String = DirectCast(gvData.Rows(i).FindControl("lblProcess"), Label).Text
                    Dim soNo As String = IIf(DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox).Text = "", Session("txtSalesOrderP4"), DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox).Text) 'CType(grvDataRow.FindControl("txtSalesOrderNoAdd"), TextBox).Text
                    Dim pkSoId As Integer = If(soNo = "", 0, SalesOrderRepository.GetSalesOrderHeaderBySOCode(soNo).PK_TrSalesOrderHeader)
                    Dim custName As String = DirectCast(gvData.Rows(i).FindControl("txtCustomerAdd"), TextBox).Text

                    Dim custCode As String = CustomerRepository.GetCustomerIdByCustomerName(custName)
                    Dim itemName As String
                    Dim itemCode As String

                    If lblProcess = "P4" Or lblProcess = "P5" Then
                        itemName = ""
                    Else
                        itemName = SelectedPlanText(DirectCast(gvData.Rows(i).FindControl("ddlProduct"), DropDownList))

                        If itemName = "SERVICE" Or itemName = "STOP" Then
                            itemCode = ""
                        Else
                            itemCode = If(itemName = "", "", ItemRepository.GetItemParentByItemName(itemName).ItemParentCode)
                        End If
                    End If

                    Dim itemParent As MsItemParent = If(itemName = "", Nothing, ItemRepository.GetItemParentByItemCode(itemCode))
                    Dim itemCategory As New MsItemCategory
                    If (Not itemParent Is Nothing) Then
                        itemCategory = ItemRepository.GetItemCategoryById(itemParent.Fk_MsItemCategory)
                    End If

                    Dim StockSO As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockSO"), Label).Text
                    Dim StockWH As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockWH"), Label).Text
                    Dim StockWP As String = DirectCast(gvData.Rows(i).FindControl("lblItemStockWP"), Label).Text

                    Dim materialCode As String = DirectCast(gvData.Rows(i).FindControl("ddlMaterial"), DropDownList).SelectedValue
                    Dim materialName As String = SelectedPlanText(DirectCast(gvData.Rows(i).FindControl("ddlMaterial"), DropDownList))
                    Dim materialGrade As String = DirectCast(gvData.Rows(i).FindControl("lblGradeAdd"), Label).Text

                    Dim qtyadd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtQtyAdd"), TextBox)
                    Dim qty As Integer = If(qtyadd.Text = "", 0, CType(qtyadd.Text, Integer))
                    Dim QtySO As String = DirectCast(gvData.Rows(i).FindControl("lblQty"), Label).Text
                    Dim soDetail As TrSalesOrderDetail = If(pkSoId = 0, Nothing, SalesOrderRepository.GetSalesOrderDetailById(pkSoId))
                    Dim msUom As MsUom = If(soDetail Is Nothing, Nothing, UomRepository.GetMsUomById(soDetail.Fk_MsUOM))

                    Dim hfToolingIdMale As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfToolingIdMale"), HiddenField)
                    Dim toolingMale As String = DirectCast(gvData.Rows(i).FindControl("txtMaleAdd"), TextBox).Text ' MsToolingHeader = If(itemCode = "", New MsToolingHeader, ToolingRepository.GetToolingHeaderByIdMale(itemCode))

                    Dim hfToolingIdFemale As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfToolingIdFemale"), HiddenField)
                    Dim toolingFemale As String = DirectCast(gvData.Rows(i).FindControl("txtFemaleAdd"), TextBox).Text ' MsToolingHeader = If(itemCode = "", New MsToolingHeader, ToolingRepository.GetToolingHeaderByIdFemale(itemCode))


                    Dim mc As String = DirectCast(gvData.Rows(i).FindControl("txtMcAdd"), TextBox).Text
                    Dim hfMCId As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfMCId"), HiddenField)
                    Dim machine As MsMachineChamber = If(mc = "", New MsMachineChamber, MsMachineRepository.GetMachineByCode(mc))
                    Dim machineId As Long = If(mc = "", 0, machine.Pk_MsMachineChamber)

                    Dim hfChamberId As HiddenField = DirectCast(gvData.Rows(i).FindControl("hfChamberId"), HiddenField)
                    Dim sChamber As String = machine.Fk_MsChamber.ToString
                    Dim txtSChamberAdd As String = DirectCast(gvData.Rows(i).FindControl("txtSChamberAdd"), TextBox).Text

                    Dim cav As String = DirectCast(gvData.Rows(i).FindControl("txtCavAdd"), TextBox).Text

                    Dim ct As String = DirectCast(gvData.Rows(i).FindControl("txtCtAdd"), TextBox).Text

                    Dim iTotalTime As String = DirectCast(gvData.Rows(i).FindControl("txtTotalTimeAdd"), TextBox).Text
                    If iTotalTime = "" Then
                        iTotalTime = "0"
                    End If

                    Dim totalTime As String = CType(iTotalTime, String)
                    Dim ddeliveryDate As String = DirectCast(gvData.Rows(i).FindControl("txtDeliveryDateAdd"), TextBox).Text

                    If ddeliveryDate = "" Then
                        ddeliveryDate = "1900-01-01"
                        'Else
                        '    ddeliveryDate = Format(ddeliveryDate.ToString, "yyyy-mm-dd")
                    End If

                    Dim deliveryDate As DateTime = CType(ddeliveryDate, DateTime)

                    Dim remarks As String = DirectCast(gvData.Rows(i).FindControl("txtRemarkAdd"), TextBox).Text
                    'Dim chkproses As CheckBox = DirectCast(gvData.Rows(i).FindControl("chkproses"), CheckBox)
#End Region

#Region "Save mechanism"

                    If String.IsNullOrWhiteSpace(prodPlanProcess) Then
                        strErrorMessage = "Please Input The Data Process First.<br />"
                    End If

                    If Not prodPlanProcess = "P4" Then
                        If (soNo = "") Then
                            strErrorMessage = "Please Input The Data Sales Order First.<br />"
                        End If
                    End If

                    Dim limitQtySO As Int32
                    If prodPlanProcess = "P2" Then
                        limitQtySO = (0.1 * Convert.ToDouble(StockSO)) + StockSO
                        If CDec(qty) > CDec(limitQtySO) Then
                            strErrorMessage += "Production Plan SO No. " + soNo + " and Process P2 Quantity WO Cannot be greater than limit Quantity.<br />"
                        End If
                    End If

                    'If Not String.IsNullOrEmpty(strErrorMessage) Then
                    '    Throw New Exception(strErrorMessage)
                    'End If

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

                    If String.IsNullOrEmpty(tempWOPlanCode) Then
                        strWOPlanCode = DirectCast(gvData.Rows(i).FindControl("txtWO"), TextBox).Text
                    End If

                    If String.IsNullOrEmpty(strWOPlanCode) Then
                        If prodPlanProcess = "P3" Then
                            strWOPlanCode = DirectCast(gvData.Rows(i - 1).FindControl("txtWO"), TextBox).Text
                        End If
                    End If

                    ' jika sudah ada P3 maka WO akan berbeda, 1 WO = bisa banyak SO.
                    If Not prodPlanProcess = "P4" Or Not prodPlanProcess = "P5" Then

                        If String.IsNullOrWhiteSpace(strWOPlanCode) Then
                            If cCounter.RunningNumberWO(strErrorMessage) Then
                                strWOPlanCode = cCounter.Result

                                'set counter 
                                If cCounter.SetCounter(strErrorMessage) Then

                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                tempWOPlanCode = strWOPlanCode
                            Else
                                Throw New Exception(strErrorMessage)
                            End If
                        End If

                    Else
                        strWOPlanCode = DirectCast(gvData.Rows(i).FindControl("txtWO"), TextBox).Text
                    End If


                    Dim repoItem = New ItemRepository
                    Dim trProdPlan As New TrProductionPlan

                    With trProdPlan
                        .Pk_TrProductionPlan = If(lblPkTrProductionPlanId.Text = "", 0, CType(lblPkTrProductionPlanId.Text, Integer))
                        .ProductionPlanDate = DateTime.Now
                        .Fk_MsPlant = If(Session("Plant") = "Bitung", 1, 2)
                        .ProductionPlanType = If(itemCategory.ItemCategoryName = "", "", itemCategory.ItemCategoryName)
                        .ProductionPlanProcess = prodPlanProcess
                        .Fk_TrSalesOrder = pkSoId
                        .WorkOrderCode = strWOPlanCode

                        .Fk_MsCustomer = If(custCode = "" Or custCode = Nothing, 0, CustomerRepository.GetCustomerIdByCustomerCode(custCode))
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
                            .StockSO = If(StockSO = "", 0, StockSO)  'TODO: sepertinya Qty + 10% Qty SO
                            .StockWH = If(StockWH = "", 0, StockWH)
                            .StockWP = If(StockWP = "", 0, StockWP)
                        Else
                            .StockSO = 0
                            .StockWH = 0
                            .StockWP = 0
                        End If

                        'UOM

                        If (Not msUom Is Nothing) Then
                            If msUom.pk_MsUoM > 0 Then
                                .Fk_UomQuantity = msUom.pk_MsUoM
                            End If
                        Else
                            .Fk_UomQuantity = 0

                        End If

                        .Fk_MsMaleTooling = If(hfToolingIdMale.Value = "", 0, hfToolingIdMale.Value) ' toolingMale.Pk_MsToolingHeader
                        .Fk_MsFemaleTooling = If(hfToolingIdFemale.Value = "", 0, hfToolingIdFemale.Value) 'toolingFemale.Pk_MsToolingHeader

                        .Fk_MsSteamChamber = CType(sChamber, Long)
                        .Fk_MsMachine = Int32.Parse(If(machineId = 0, 0, machineId))
                        .Cavity = If(cav = "", 0, cav)
                        .CycleTime = If(ct = "", 0, ct)
                        .ProdPlanStartDateTime = prodStartDate
                        .ProdPlanFinishDateTime = prodFinishDate
                        .TotalTime = totalTime
                        .DeliveryDate = deliveryDate
                        .Remarks = remarks
                        .isDeleted = 0 'chkproses.Checked
                        .Fk_CreatorUser = Session("UserPK")
                        .CreatorDate = Date.Now
                    End With

                    Dim resultPlan As Integer = 0 'ProductionPlanRepository.CheckConflicted(trProdPlan, strErrorMessage)

                    If strErrorMessage = "" Then
                        If resultPlan <= 0 Then
                            'trProdPlan.ProductionPlanCode = strCodePlanCode

                            'jadikan datatable
                            'Row(0) = If(lblPkTrProductionPlanId.Text = "", 0, CType(lblPkTrProductionPlanId.Text, Integer))
                            Row(1) = strCodePlanCode
                            Row(2) = DateTime.Now
                            Row(3) = If(Session("Plant") = "Bitung", 1, 2)
                            Row(4) = If(itemCategory.ItemCategoryName = "", "", itemCategory.ItemCategoryName)
                            Row(5) = prodPlanProcess

                            Row(6) = pkSoId
                            Row(7) = strWOPlanCode
                            Row(8) = If(custCode = "" Or custCode = Nothing, 0, CustomerRepository.GetCustomerIdByCustomerCode(custCode))
                            Row(9) = If(itemCode = "", 0, repoItem.GetItemParentIdByItemCode(itemCode))
                            Row(10) = If(materialCode = "", 0, MaterialRepository.GetMaterialIdByMaterialCode(materialCode))

                            Row(11) = If(hfToolingIdMale.Value = "", 0, hfToolingIdMale.Value)
                            Row(12) = If(hfToolingIdFemale.Value = "", 0, hfToolingIdFemale.Value)
                            Row(13) = 0
                            Row(14) = qty

                            Row(15) = If(prodPlanProcess = "P2", msUom.pk_MsUoM, 0)
                            Row(16) = 0
                            Row(17) = If(hfChamberId.Value = "", 0, hfChamberId.Value) ' CType(hfChamberId.Value, Long)
                            Row(18) = Int32.Parse(If(machineId = 0, 0, machineId))
                            Row(19) = If(cav = "", 0, cav)

                            Row(20) = If(ct = "", 0, ct)
                            Row(21) = prodStartDate
                            Row(22) = prodFinishDate
                            Row(23) = totalTime
                            Row(24) = deliveryDate

                            Row(25) = remarks
                            Row(26) = Session("UserPK")
                            Row(27) = Date.Now
                            Row(28) = Session("UserPK")
                            Row(29) = Date.Now

                            Row(30) = 1
                            Row(31) = 0
                            Row(32) = 0
                            Row(33) = 0
                            Row(34) = 0

                            If prodPlanProcess = "P2" Then
                                Row(35) = If(StockWH = "", 0, StockWH)
                                Row(36) = If(StockWP = "", 0, StockWP)
                                Row(37) = If(StockSO = "", 0, StockSO)
                            Else
                                Row(35) = 0
                                Row(36) = 0
                                Row(37) = 0
                            End If

                            dt.Rows.Add(Row)

                            'If ProductionPlanRepository.CreateProductionPlan(trProdPlan, strErrorMessage) Then
                            '    res = True

                            '    'Running Number untuk Production Plan
                            '    ProductionPlanRepository.UpdateProductionPlanCounter(Session("Plant"))

                            '    Dim cAuditTrail As New ClsMasterProduction
                            '    cAuditTrail.TypePlan = "Create New"
                            '    cAuditTrail.PICByPlan = Session("UserPK")
                            '    cAuditTrail.PICDatePlan = Date.Now
                            '    cAuditTrail.PagePlan = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                            '    cAuditTrail.DescriptionPlan = "Create New Page " &
                            '                                  Path.GetFileName(Request.PhysicalPath).Split("_")(0) &
                            '                                  " With Reference Code " & trProdPlan.ProductionPlanCode

                            '    If Not cAuditTrail.CreateActionTrailProductionPlan(strErrorMessage) Then
                            '        Throw New Exception(strErrorMessage)
                            '    End If
                            'End If

                        Else
                            Throw New Exception("Production Plan Start Date or Finish Date and Machine Conflicted.")

                        End If
                    Else
                        'ErrMessagePlan(strErrorMessage)

                        MessageWarning(Me, strErrorMessage, "Warning")
                        Exit Sub
                    End If

                    'Hapus Wo Code jika sudah P3
                    If prodPlanProcess = "P3" Then
                        strWOPlanCode = ""
                    End If

                Else

                    Throw New Exception("Please add new data to row")
#End Region
                End If
            Next

            If (dt.Rows.Count > 0) Then
                'delete first datagrid by date selected
                Dim result As Boolean = ProductionPlanRepository.DeleteProcessPlanByDate(Convert.ToDateTime(txtStartDateSearch.Text), Convert.ToDateTime(txtEndDateSearch.Text))

                'insert bulk database using datatable
                If result Then
                    res = ProductionPlanRepository.InsertBulkDT(dt, "Tr_ProductionPlan")
                End If
            End If

            If res Then
                'Response.Redirect("ProductionPlan_View.aspx")
                ViewState("CurrentPage") = 1
                'txtCurrentPage.Text = "1"
                ViewState("SortColumn") = "MC"
                ViewState("SortDirection") = "ASC"
                ViewState("dt") = Nothing
                'SetInitialRow()
                'GetData()
                GetDataSearch()
                RefreshTemp()
                MessageSuccess(Me, "success", "Success saved data!")
            End If

        Catch ex As Exception
            ApplicationLogger.Error("Add new Production Plan", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
            ErrMessagePlan(ex.Message)
        End Try

    End Sub
    Sub RowColourGridError(i As Integer)
        Dim lblProcess As Label = DirectCast(gvData.Rows(i).FindControl("lblProcess"), Label)
        Dim ddlProcessAdd As DropDownList = DirectCast(gvData.Rows(i).FindControl("ddlProcessAdd"), DropDownList)
        Dim txtQtyAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtQtyAdd"), TextBox)
        Dim txtUnitAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtUnitAdd"), TextBox)
        Dim txtCtAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtCtAdd"), TextBox)
        Dim txtSalesOrderNoAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox)
        Dim txtWO As TextBox = DirectCast(gvData.Rows(i).FindControl("txtWO"), TextBox)
        Dim txtCustomerAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtCustomerAdd"), TextBox)
        Dim ddlProduct As DropDownList = DirectCast(gvData.Rows(i).FindControl("ddlProduct"), DropDownList)
        Dim lblItemStockWH As Label = DirectCast(gvData.Rows(i).FindControl("lblItemStockWH"), Label)
        Dim txtMaleAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtMaleAdd"), TextBox)
        Dim txtFemaleAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtFemaleAdd"), TextBox)
        Dim txtSChamberAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtSChamberAdd"), TextBox)
        Dim txtMcAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtMcAdd"), TextBox)
        Dim txtCavAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtCavAdd"), TextBox)
        'Dim lblCode As Label = DirectCast(gvData.Rows(i).FindControl("lblCode"), Label)
        Dim ddlMaterial As DropDownList = DirectCast(gvData.Rows(i).FindControl("ddlMaterial"), DropDownList)
        'Dim lblMaterialNameAdd As Label = DirectCast(gvData.Rows(i).FindControl("lblMaterialNameAdd"), Label)
        Dim lblGradeAdd As Label = DirectCast(gvData.Rows(i).FindControl("lblGradeAdd"), Label)
        Dim lblItemStockWP As Label = DirectCast(gvData.Rows(i).FindControl("lblItemStockWP"), Label)
        Dim lblItemStockSO As Label = DirectCast(gvData.Rows(i).FindControl("lblItemStockSO"), Label)
        Dim txtStartDateAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtStartDateAdd"), TextBox)
        Dim txtStartTimeAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtStartTimeAdd"), TextBox)
        Dim txtFinishDateAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtFinishDateAdd"), TextBox)
        Dim txtFinishTimeAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtFinishTimeAdd"), TextBox)
        Dim txtTotalTimeAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtTotalTimeAdd"), TextBox)
        Dim txtDeliveryDateAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtDeliveryDateAdd"), TextBox)

        lblProcess.ForeColor = Drawing.Color.Red
        ddlProcessAdd.BorderColor = Drawing.Color.Red
        txtQtyAdd.ForeColor = Drawing.Color.Red
        txtUnitAdd.ForeColor = Drawing.Color.Red
        txtCtAdd.ForeColor = Drawing.Color.Red
        txtSalesOrderNoAdd.ForeColor = Drawing.Color.Red
        txtWO.ForeColor = Drawing.Color.Red
        txtCustomerAdd.ForeColor = Drawing.Color.Red
        ddlProduct.ForeColor = Drawing.Color.Red
        txtMaleAdd.ForeColor = Drawing.Color.Red
        txtFemaleAdd.ForeColor = Drawing.Color.Red
        txtSChamberAdd.ForeColor = Drawing.Color.Red
        txtMcAdd.ForeColor = Drawing.Color.Red
        txtCavAdd.ForeColor = Drawing.Color.Red
        'lblCode.ForeColor = Drawing.Color.Red
        'lblMaterialNameAdd.ForeColor = Drawing.Color.Red
        lblGradeAdd.ForeColor = Drawing.Color.Red
        lblItemStockWH.ForeColor = Drawing.Color.Red
        lblItemStockWP.ForeColor = Drawing.Color.Red
        lblItemStockSO.ForeColor = Drawing.Color.Red
        txtStartDateAdd.ForeColor = Drawing.Color.Red
        txtStartTimeAdd.ForeColor = Drawing.Color.Red
        txtFinishDateAdd.ForeColor = Drawing.Color.Red
        txtFinishTimeAdd.ForeColor = Drawing.Color.Red
        txtTotalTimeAdd.ForeColor = Drawing.Color.Red
        txtDeliveryDateAdd.ForeColor = Drawing.Color.Red

    End Sub
    Sub RowColourGridNormal()
        For i As Integer = 0 To gvData.Rows.Count - 1
            Dim lblProcess As Label = DirectCast(gvData.Rows(i).FindControl("lblProcess"), Label)
            Dim ddlProcessAdd As DropDownList = DirectCast(gvData.Rows(i).FindControl("ddlProcessAdd"), DropDownList)
            Dim txtQtyAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtQtyAdd"), TextBox)
            Dim txtUnitAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtUnitAdd"), TextBox)
            Dim txtCtAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtCtAdd"), TextBox)
            Dim txtSalesOrderNoAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtSalesOrderNoAdd"), TextBox)
            Dim txtWO As TextBox = DirectCast(gvData.Rows(i).FindControl("txtWO"), TextBox)
            Dim txtCustomerAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtCustomerAdd"), TextBox)
            Dim ddlProduct As DropDownList = DirectCast(gvData.Rows(i).FindControl("ddlProduct"), DropDownList)
            Dim lblItemStockWH As Label = DirectCast(gvData.Rows(i).FindControl("lblItemStockWH"), Label)
            Dim txtMaleAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtMaleAdd"), TextBox)
            Dim txtFemaleAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtFemaleAdd"), TextBox)
            Dim txtSChamberAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtSChamberAdd"), TextBox)
            Dim txtMcAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtMcAdd"), TextBox)
            Dim txtCavAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtCavAdd"), TextBox)
            Dim ddlMaterial As DropDownList = DirectCast(gvData.Rows(i).FindControl("ddlMaterial"), DropDownList)
            'Dim lblCode As Label = DirectCast(gvData.Rows(i).FindControl("lblCode"), Label)
            'Dim lblMaterialNameAdd As Label = DirectCast(gvData.Rows(i).FindControl("lblMaterialNameAdd"), Label)
            Dim lblGradeAdd As Label = DirectCast(gvData.Rows(i).FindControl("lblGradeAdd"), Label)
            Dim lblItemStockWP As Label = DirectCast(gvData.Rows(i).FindControl("lblItemStockWP"), Label)
            Dim lblItemStockSO As Label = DirectCast(gvData.Rows(i).FindControl("lblItemStockSO"), Label)
            Dim txtStartDateAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtStartDateAdd"), TextBox)
            Dim txtStartTimeAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtStartTimeAdd"), TextBox)
            Dim txtFinishDateAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtFinishDateAdd"), TextBox)
            Dim txtFinishTimeAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtFinishTimeAdd"), TextBox)
            Dim txtTotalTimeAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtTotalTimeAdd"), TextBox)
            Dim txtDeliveryDateAdd As TextBox = DirectCast(gvData.Rows(i).FindControl("txtDeliveryDateAdd"), TextBox)

            lblProcess.ForeColor = Drawing.Color.Black
            ddlProcessAdd.ForeColor = Drawing.Color.Black
            txtQtyAdd.ForeColor = Drawing.Color.Black
            txtUnitAdd.ForeColor = Drawing.Color.Black
            txtCtAdd.ForeColor = Drawing.Color.Black
            txtSalesOrderNoAdd.ForeColor = Drawing.Color.Black
            txtWO.ForeColor = Drawing.Color.Black
            txtCustomerAdd.ForeColor = Drawing.Color.Black
            ddlProduct.ForeColor = Drawing.Color.Black
            txtMaleAdd.ForeColor = Drawing.Color.Black
            txtFemaleAdd.ForeColor = Drawing.Color.Black
            txtSChamberAdd.ForeColor = Drawing.Color.Black
            txtMcAdd.ForeColor = Drawing.Color.Black
            txtCavAdd.ForeColor = Drawing.Color.Black
            ddlMaterial.ForeColor = Drawing.Color.Black
            'lblCode.ForeColor = Drawing.Color.Black
            'lblMaterialNameAdd.ForeColor = Drawing.Color.Black
            lblGradeAdd.ForeColor = Drawing.Color.Black
            lblItemStockWH.ForeColor = Drawing.Color.Black
            lblItemStockWP.ForeColor = Drawing.Color.Black
            lblItemStockSO.ForeColor = Drawing.Color.Black
            txtStartDateAdd.ForeColor = Drawing.Color.Black
            txtStartTimeAdd.ForeColor = Drawing.Color.Black
            txtFinishDateAdd.ForeColor = Drawing.Color.Black
            txtFinishTimeAdd.ForeColor = Drawing.Color.Black
            txtTotalTimeAdd.ForeColor = Drawing.Color.Black
            txtDeliveryDateAdd.ForeColor = Drawing.Color.Black
        Next
    End Sub
    Protected Sub btnSave_Click(sender As Object, e As EventArgs)
        AddNewPPICPlan()
        ViewState("dt") = Nothing
        ViewState("dtdeleterows") = Nothing
        'save_ProPlan()
        'save_WO()
        'Response.Redirect("ProductionPlan_View.aspx")
    End Sub
    Protected Sub OnDeleteRow(ByVal sender As Object, ByVal e As EventArgs)

        'Me.BindOrders()
    End Sub
    Public Sub DeleteProsesDB()
        Try
            If Not IsNothing(ViewState("dtdeleterows")) Then
                Dim dtrowdb As New DataTable
                dtrowdb = ViewState("dtdeleterows")
                If dtrowdb.Rows.Count > 0 Then
                    Dim process As String
                    Dim sono As String
                    For i As Integer = 0 To dtrowdb.Rows.Count - 1
                        process = dtrowdb.Rows(i).Item(0)
                        sono = dtrowdb.Rows(i).Item(1)

                        Dim pk_ppic As Integer = ProductionPlanRepository.GetProdPlanBySOAndProcess(process, sono)
                        If pk_ppic <> 0 Then
                            ProductionPlanRepository.DeleteProcessPlanByPk(pk_ppic)
                        End If

                    Next
                End If
            End If
        Catch ex As Exception
            ApplicationLogger.Error("Delete Production Plan", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub

    Public Sub DeleteProsesTemp()
        Try
            Dim dt As DataTable = New DataTable()
            dt = TryCast(ViewState("dt"), DataTable)
            Dim DTdeleteID As New DataTable
            Dim DeleteRows As DataRow
            DTdeleteID.Columns.Add("deleteID", GetType(String))
            DTdeleteID.Columns.Add("deleteProcess", GetType(String))
            DTdeleteID.Columns.Add("deleteRowIndex", GetType(Integer))

            For Each row As GridViewRow In gvData.Rows
                ' Ensure the row is a DataRow (not header/footer)
                If row.RowType = DataControlRowType.DataRow Then
                    ' Find the checkbox control in the row
                    Dim chkDelete As CheckBox = CType(row.FindControl("chkproses"), CheckBox)

                    ' Check if the checkbox is selected
                    If chkDelete IsNot Nothing AndAlso
                       (chkDelete.Checked OrElse Request.Form(chkDelete.UniqueID) IsNot Nothing) Then
                        DeleteRows = DTdeleteID.NewRow
                        ' Get the data key value (CustomerID in this example)
                        Dim lblNo As Label = CType(row.FindControl("lblNo"), Label)
                        DeleteRows(0) = lblNo.Text

                        'Read the process from the checked grid row itself. RowNumber is
                        'not a reliable process lookup after Optimize because split rows
                        'can retain/reuse the same number.
                        Dim selectedProcessControl As DropDownList = TryCast(row.FindControl("ddlProcessAdd"), DropDownList)
                        If selectedProcessControl IsNot Nothing Then
                            Dim selectedProcess As String = selectedProcessControl.SelectedValue
                            DeleteRows(1) = selectedProcess
                        End If
                        DeleteRows(2) = row.RowIndex
                        DTdeleteID.Rows.Add(DeleteRows)
                    End If
                End If
            Next

            'delete dt by id
            If DTdeleteID.Rows.Count > 0 Then
                DTdeleteID.DefaultView.Sort = "deleteRowIndex DESC"
                Dim deleteTargets As DataTable = DTdeleteID.DefaultView.ToTable()
                For Each rosss As DataRow In deleteTargets.Rows
                    Dim txtNo As String = rosss("deleteID").ToString()
                    Dim txtProcess As String = rosss("deleteProcess").ToString()
                    Dim deleteRowIndex As Integer = CInt(rosss("deleteRowIndex"))
                    Dim rowToDelete As DataRow = Nothing

                    'The grid is bound directly from dt, so its row index identifies the
                    'actual selected row even when RowNumber is duplicated after a split.
                    If deleteRowIndex >= 0 AndAlso deleteRowIndex < dt.Rows.Count AndAlso dt.Rows(deleteRowIndex)("ProductionPlanProcess").ToString() = txtProcess Then
                        rowToDelete = dt.Rows(deleteRowIndex)
                    Else
                        Dim foundRow As DataRow() = dt.Select("RowNumber = '" + txtNo.Replace("'", "''") + "' AND ProductionPlanProcess = '" + txtProcess.Replace("'", "''") + "'")
                        If foundRow.Length > 0 Then rowToDelete = foundRow(0)
                    End If

                    If rowToDelete IsNot Nothing Then
                        dt.Rows.Remove(rowToDelete)
                    End If
                Next
                DTdeleteID.Clear()
            End If

            'Delete only removes the selected rows. In particular, deleting P4/P5
            'must not rebuild or merge the P2 segments created by an earlier Optimize.
            'Those segments are deliberately recombined only on the next Optimize.

            dt = dt.DefaultView.ToTable()
            ViewState("dtGrid") = dt
            ViewState("dt") = dt
            gvData.DataSource = dt
            gvData.DataBind()
        Catch ex As Exception
            ApplicationLogger.Error("Delete Production Plan", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub

    Protected Sub btnDelete_Click(sender As Object, e As EventArgs)
        DeleteProsesTemp()
        'BindOrders()
        RefreshTemp()
        updatePanelgv.Update()
    End Sub
    Sub BindOrders()

        gvData.DataSource = TryCast(ViewState("dt"), DataTable)
        gvData.DataBind()
    End Sub
    Sub SortGridView()
        If Not ViewState("dt") Is Nothing Then
            Dim dt As DataTable = ViewState("dt")
            dt.DefaultView.Sort = "MC ASC, ProdPlanStartDateTime ASC, ProdPlanFinishDateTime ASC "
            dt = dt.DefaultView.ToTable()
            gvData.DataSource = Nothing
            gvData.DataBind()
            gvData.DataSource = dt
            gvData.DataBind()
        End If
    End Sub
    Protected Sub txtCtAdd_TextChanged(sender As Object, e As EventArgs)
        Try
            ' btnSave.Enabled = False
            Dim row As GridViewRow = TryCast((TryCast(sender, TextBox)).NamingContainer, GridViewRow)
            calculateformula(row.RowIndex, False, "")
        Catch ex As Exception
            MessageError(Me, "Error", ex.Message)
            ApplicationLogger.Error("txtCtAdd_TextChanged", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub
    Protected Sub txtCavAdd_TextChanged(sender As Object, e As EventArgs)
        Try
            'btnSave.Enabled = False
            Dim row As GridViewRow = TryCast((TryCast(sender, TextBox)).NamingContainer, GridViewRow)
            calculateformula(row.RowIndex, False, "")
        Catch ex As Exception
            MessageError(Me, "Error", ex.Message)
            ApplicationLogger.Error("txtCavAdd_TextChanged", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Sub calculateformula(ByVal index As Integer, ByVal isEdit As Boolean, ByVal eventObj As String)
        Try


            Dim prodPlanProcess As String = DirectCast(gvData.Rows(index).FindControl("ddlProcessAdd"), DropDownList).SelectedValue 'CType(gvData.FooterRow.FindControl("ddlProcessAdd"), DropDownList).SelectedValue
            Dim prodPlanProcessLb As String = DirectCast(gvData.Rows(index).FindControl("lblProcess"), Label).Text

            'If prodPlanProcessLb = "" Then
            '    prodPlanProcessLb = prodPlanProcess
            'End If

            'If prodPlanProcess <> prodPlanProcessLb Then
            '    prodPlanProcess = prodPlanProcessLb
            'End If
            Dim Qty As TextBox = DirectCast(gvData.Rows(index).FindControl("txtQtyAdd"), TextBox)
            Dim Cav As TextBox = DirectCast(gvData.Rows(index).FindControl("txtCavAdd"), TextBox)
            Dim Ct As TextBox = DirectCast(gvData.Rows(index).FindControl("txtCtAdd"), TextBox)
            Dim StartDate As TextBox = DirectCast(gvData.Rows(index).FindControl("txtStartDateAdd"), TextBox)
            Dim FinishDate As TextBox = DirectCast(gvData.Rows(index).FindControl("txtFinishDateAdd"), TextBox)
            Dim StartTime As TextBox = DirectCast(gvData.Rows(index).FindControl("txtStartTimeAdd"), TextBox)
            Dim FinishTime As TextBox = DirectCast(gvData.Rows(index).FindControl("txtFinishTimeAdd"), TextBox)
            Dim FinishTimeEdit As TextBox = DirectCast(gvData.Rows(index).FindControl("txtFinishTimeEdit"), TextBox)
            Dim TotalTimeAdd As TextBox = DirectCast(gvData.Rows(index).FindControl("txtTotalTimeAdd"), TextBox)
            Dim productionRepo As New ProductionPlanRepository
            Dim dt As DataTable = ViewState("dtGrid")

            Dim Ft As String = FinishTime.Text

            Dim Ft2 As String = FinishTimeEdit.Text

            If Cav.Text = "" Then
                Dim linqQuery = From x In dt.AsEnumerable Where (x.Field(Of String)("ProductionPlanProcess") = prodPlanProcess)
                                Select x.Field(Of String)("Cavity")
            End If

            If StartDate.Text = "" And index = 0 Then
                StartDate.Text = DateTime.Now.ToString("dd-MMM-yyyy")
            End If

            If StartDate.Text <> "" And index > 0 And prodPlanProcess <> "P1" Then
                StartDate.Text = DirectCast(gvData.Rows(index - 1).FindControl("txtFinishDateAdd"), TextBox).Text
            End If

            If StartDate.Text = "" And index > 0 Then
                StartDate.Text = DirectCast(gvData.Rows(index - 1).FindControl("txtFinishDateAdd"), TextBox).Text
            End If

            If StartTime.Text = "" And index = 0 Then
                StartTime.Text = DateTime.Now.ToString("HH:mm:ss")
            End If
            If StartTime.Text <> "" And index > 0 And isEdit = False Then
                StartTime.Text = DirectCast(gvData.Rows(index - 1).FindControl("txtFinishTimeAdd"), TextBox).Text
            End If
            If StartTime.Text <> "" And index > 0 And isEdit = True Then
                StartTime.Text = DirectCast(gvData.Rows(index).FindControl("txtStartTimeAdd"), TextBox).Text
            End If
            If StartTime.Text <> "" And index = 0 And isEdit = False Then
                StartTime.Text = DateTime.Now.ToString("HH:mm:ss")
            End If

            If StartTime.Text <> "" And index = 0 And isEdit = True Then
                StartTime.Text = DirectCast(gvData.Rows(index).FindControl("txtStartTimeAdd"), TextBox).Text
            End If

            If StartTime.Text = "" And index > 0 Then
                StartTime.Text = DirectCast(gvData.Rows(index - 1).FindControl("txtFinishTimeAdd"), TextBox).Text
            End If

            'If prodPlanProcess = "P2" Then
            '    Dim imultiples As Double = (Int16.Parse(If(Qty.Text = "", 0, Qty.Text)) / Int16.Parse(If(Cav.Text = "", 0, Cav.Text)))
            '    Dim iQty As Double = Math.Ceiling(imultiples) * Int16.Parse(If(Cav.Text = "", 0, Cav.Text))
            '    Qty.Text = iQty
            'Else
            '    Qty.Text = ""
            'End If


            Dim ReturnCalcutale As String = productionRepo.CalculateTimePPIC(prodPlanProcess, Int16.Parse(If(Qty.Text = "", 0, Qty.Text)), Int16.Parse(If(Cav.Text = "", 0, Cav.Text)), Int16.Parse(If(Ct.Text = "", 0, Ct.Text)), StartDate.Text, StartTime.Text, FinishDate.Text, If(FinishTime.Text = "", FinishTimeEdit.Text, FinishTime.Text), "", isEdit, TotalTimeAdd.Text, eventObj)

            'FinishDate.Text = StartDate.Text

            If (strErrorMessage <> "") Then
                Throw New Exception(strErrorMessage)
            End If

            Dim arrCal As Array
            Dim vTime As String
            Dim vFinishTime As String
            Dim vFinishDate As String

            arrCal = ReturnCalcutale.Split("|")

            If arrCal.Length > 0 Then
                vTime = arrCal(0).ToString()
                vFinishDate = arrCal(1).ToString()
                vFinishTime = arrCal(2).ToString()

                TotalTimeAdd.Text = vTime


                FinishDate.Text = vFinishDate
                vFinishTime = IIf(vFinishTime.Substring(0, 2) = 24, vFinishTime.Replace("24", "00"), vFinishTime)
                FinishTime.Text = vFinishTime ' DateTime.ParseExact(vFinishTime, "HH:mm:ss", CultureInfo.InvariantCulture).ToString("HH:mm:ss")
            End If
        Catch ex As Exception
            Console.WriteLine(ex.Message)
        End Try
    End Sub
    Public Sub MessageError(ByVal Control As UI.Control, ByVal Message As String, Optional ByVal Title As String = "Alert", Optional ByVal callback As String = "")
        Try
            'ScriptManager.RegisterStartupScript(Me, Control.GetType, "Popup", "erroralert(" + Message + ")", True)
            ScriptManager.RegisterStartupScript(Control, Control.GetType, "Popup", "swal.fire('" + Title + "','" + Message + "','error');", True)
        Catch ex As Exception
        End Try
    End Sub
    Public Sub MessageSuccess(ByVal Control As UI.Control, ByVal Message As String, Optional ByVal Title As String = "Alert", Optional ByVal callback As String = "")
        Try
            ScriptManager.RegisterStartupScript(Control, Control.GetType, "Popup", "swal.fire('" + Title + "','" + Message + "','success');", True)
            'ScriptManager.RegisterStartupScript(Me, Control.GetType, "Popup", "successalert()", True)
        Catch ex As Exception
        End Try
    End Sub
    Public Sub MessageWarning(ByVal Control As UI.Control, ByVal Message As String, Optional ByVal Title As String = "Alert", Optional ByVal callback As String = "")
        Try
            ScriptManager.RegisterStartupScript(Control, Control.GetType, "Popup", "swal.fire('" + Title + "','" + Message + "','warning');", True)
            'ScriptManager.RegisterStartupScript(Me, Control.GetType, "Popup", "warningalert();", True)
        Catch ex As Exception
        End Try
    End Sub
    Public Sub MessageWarningLimitTime(ByVal Control As UI.Control, ByVal Message As String, Optional ByVal Title As String = "Alert", Optional ByVal callback As String = "")
        Try
            'ScriptManager.RegisterStartupScript(Control, Control.GetType, "Popup", "swal.fire('" + Title + "','" + Message + "','warning');", True)
            ScriptManager.RegisterStartupScript(Me, Control.GetType, "Popup", "warningLimitTime();", True)
        Catch ex As Exception
        End Try
    End Sub

    <WebMethod()>
    Public Shared Function PlanServerTotalTime(ByVal sDate As String, ByVal sTime As String, ByVal fDate As String, ByVal fTime As String, ByVal tTime As String)
        Try
            Dim todateTime As DateTime = Convert.ToDateTime(sDate + " " + sTime)

            Dim ArrayTotalTime As Array
            Dim vshours As Integer
            Dim vsmunite As Integer
            Dim vsseconds As Integer
            Dim TS As New TimeSpan()

            ArrayTotalTime = tTime.Split(":")
            vshours = ArrayTotalTime(0)
            vsmunite = ArrayTotalTime(1)
            vsseconds = ArrayTotalTime(2)
            TS = New TimeSpan(0, vshours, vsmunite, vsseconds)

            fDate = todateTime.Add(TS).ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture)
            fTime = todateTime.Add(TS).ToString("HH:mm:ss")
            Return fDate + "|" + fTime
        Catch ex As Exception
            Return "There are error : " & ex.Message & ", PlanServerTotalTime()"
        End Try
    End Function
    Protected Sub txtTotalTimeAdd_TextChanged(sender As Object, e As EventArgs)
        Try
            'btnSave.Enabled = False
            Dim row As GridViewRow = TryCast((TryCast(sender, TextBox)).NamingContainer, GridViewRow)
            'calculateformula(row.RowIndex, True, "TotalTime")
            Dim vStartDate As TextBox = DirectCast(gvData.Rows(row.RowIndex).FindControl("txtStartDateAdd"), TextBox)
            Dim vstarttime As TextBox = DirectCast(gvData.Rows(row.RowIndex).FindControl("txtStartTimeAdd"), TextBox)
            Dim vFinishDate As TextBox = DirectCast(gvData.Rows(row.RowIndex).FindControl("txtFinishDateAdd"), TextBox)
            Dim vfinishtime As TextBox = DirectCast(gvData.Rows(row.RowIndex).FindControl("txtFinishTimeAdd"), TextBox)
            Dim TotalTime As TextBox = DirectCast(gvData.Rows(row.RowIndex).FindControl("txtTotalTimeAdd"), TextBox)
            Dim todateTime As DateTime = Convert.ToDateTime(vFinishDate.Text + " " + vfinishtime.Text)

            Dim ArrayTotalTime As Array
            Dim vshours As Integer
            Dim vsmunite As Integer
            Dim vsseconds As Integer
            Dim TS As New TimeSpan()

            ArrayTotalTime = TotalTime.Text.Split(":")
            vshours = ArrayTotalTime(0)
            vsmunite = ArrayTotalTime(1)
            vsseconds = ArrayTotalTime(2)

            TS = New TimeSpan(0, vshours, vsmunite, vsseconds)

            todateTime = Convert.ToDateTime(vStartDate.Text + " " + vstarttime.Text)
            vFinishDate.Text = todateTime.Add(TS).ToString("dd-MMM-yyyy")
            vfinishtime.Text = todateTime.Add(TS).ToString("HH:mm:ss")
            TotalTime.Focus()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "callCSSCombobox();", True)
            updatePanelgv.Update()
        Catch ex As Exception
            MessageError(Me, "Error", ex.Message)
            ApplicationLogger.Error("txtTotalTimeAdd_TextChanged", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub
    Protected Sub txtStartTimeAdd_TextChanged(sender As Object, e As EventArgs)
        Try
            Dim rowIndex As GridViewRow = TryCast((TryCast(sender, TextBox)).NamingContainer, GridViewRow)
            Dim prodPlanProcess As String = DirectCast(gvData.Rows(rowIndex.RowIndex).FindControl("ddlProcessAdd"), DropDownList).SelectedValue

            Dim txtStartDateAdd As TextBox = DirectCast(gvData.Rows(rowIndex.RowIndex).FindControl("txtStartDateAdd"), TextBox)
            Dim txtStartTimeAdd As TextBox = DirectCast(gvData.Rows(rowIndex.RowIndex).FindControl("txtStartTimeAdd"), TextBox)
            Dim txtFinishDate As TextBox = DirectCast(gvData.Rows(rowIndex.RowIndex).FindControl("txtFinishDateAdd"), TextBox)
            Dim txtFinishTime As TextBox = DirectCast(gvData.Rows(rowIndex.RowIndex).FindControl("txtFinishTimeAdd"), TextBox)
            Dim txtTotalTime As TextBox = DirectCast(gvData.Rows(rowIndex.RowIndex).FindControl("txtTotalTimeAdd"), TextBox)
            Dim txtDeliveryDate As TextBox = DirectCast(gvData.Rows(rowIndex.RowIndex).FindControl("txtDeliveryDateAdd"), TextBox)

            Dim dtStart As DateTime = Convert.ToDateTime(txtStartDateAdd.Text + " " + txtStartTimeAdd.Text)
            If prodPlanProcess = "P1" Then
                txtStartDateAdd.Visible = True
                btnCheckConflicted.Enabled = True

                txtStartTimeAdd.Visible = True

                Dim dtEnd As DateTime = DateAdd(DateInterval.Minute, 30, Convert.ToDateTime(txtStartDateAdd.Text))

                txtFinishDate.Visible = True
                txtFinishDate.Text = dtEnd.ToString("dd-MMM-yyyy")

                txtFinishTime.Visible = True
                txtFinishTime.Text = ""

                '----Delivery Date

                txtDeliveryDate.ReadOnly = False

                calculateformula(rowIndex.RowIndex, True, "StartTime")


                'Dim productionRepo As New ProductionPlanRepository
                'Dim ReturnCalcutale As String = productionRepo.CalculateTimePPIC(prodPlanProcess, 0, 0, 0, txtStartDateAdd.Text, txtStartTimeAdd.Text, "", "", "", False, "", "")

                'txtFinishDate.Text = txtStartDateAdd.Text

                'If (strErrorMessage <> "") Then
                '    Throw New Exception(strErrorMessage)
                'End If

                'Dim arrCal As Array
                'Dim vTime As String
                'Dim vFinishTime As String
                'Dim vFinishDate As String

                'arrCal = ReturnCalcutale.Split("|")
                'If arrCal.Length > 0 Then
                '    vTime = arrCal(0).ToString()
                '    vFinishDate = arrCal(1).ToString()
                '    vFinishTime = arrCal(2).ToString()

                '    txtTotalTime.Text = vTime
                '    txtFinishDate.Text = vFinishDate
                '    txtFinishTime.Text = vFinishTime
                'End If
            ElseIf prodPlanProcess = "P3" Then
                'Create  
                Dim TS As New TimeSpan()

                TS = New TimeSpan(0, 0, 30, 0)

                Dim vstartdate_ As String = dtStart.Add(TS).ToString("dd-MMM-yyyy")
                Dim vstarttime_ As String = dtStart.Add(TS).ToString("HH:mm:ss")

                txtFinishDate.Text = vstartdate_
                txtFinishTime.Text = vstarttime_
            ElseIf prodPlanProcess = "P4" Or prodPlanProcess = "P5" Then

                'If rowIndex.RowIndex > 0 Then
                '    If DateTime.Parse(DirectCast(gvData.Rows(rowIndex.RowIndex - 1).FindControl("txtStartDateAdd"), TextBox).Text) < dtStart Then
                '        txtStartDateAdd.Text = dtStart.ToString("dd-MMM-yyyy")
                '    Else
                '        txtStartDateAdd.Text = DateTime.Parse(DirectCast(gvData.Rows(If(rowIndex.RowIndex = 0, 0, rowIndex.RowIndex - 1)).FindControl("txtStartDateAdd"), TextBox).Text).ToString("dd-MMM-yyyy")
                '    End If
                'Else
                '    txtStartDateAdd.Text = DateTime.Parse(DirectCast(gvData.Rows(If(rowIndex.RowIndex = 0, 0, rowIndex.RowIndex - 1)).FindControl("txtStartDateAdd"), TextBox).Text).ToString("dd-MMM-yyyy")
                'End If

                'Dim row As GridViewRow = TryCast((TryCast(sender, TextBox)).NamingContainer, GridViewRow)
                'Dim txt As TextBox = CType(row.FindControl("txtQtyAdd"), TextBox)
                'calculateformula(row.RowIndex, True, "StartTime")
            Else
                Dim cav As String = DirectCast(gvData.Rows(rowIndex.RowIndex).FindControl("txtCavAdd"), TextBox).Text
                Dim ct As String = DirectCast(gvData.Rows(rowIndex.RowIndex).FindControl("txtCtAdd"), TextBox).Text
                Dim qtyadd As TextBox = DirectCast(gvData.Rows(rowIndex.RowIndex).FindControl("txtQtyAdd"), TextBox)
                Dim qty As Integer = If(qtyadd.Text = "", 0, CType(qtyadd.Text, Integer))
                ' hitung ulang time berdasarkan qty 
                Dim vFinishTime As String = ""
                Dim vFSechond As String = ""
                Dim vFMunite As String = ""
                Dim vHours As String = ""
                Dim FHours As Integer = 0
                Dim FMunite As Integer = 0
                Dim FSechond As Integer = 0
                Dim iSecond As Double = Int32.Parse(qty) / Int32.Parse(cav) * Int32.Parse(ct)
                Dim iSpan As TimeSpan = TimeSpan.FromSeconds(iSecond)
                Dim TS As New TimeSpan()
                Dim TotalTimeAdd As String = String.Format("{0:D2}:{1:D2}:{2:D2}", iSpan.Hours, iSpan.Minutes, iSpan.Seconds)
                Dim vTotalTime As Array = TotalTimeAdd.Split(":")
                Dim vshours As Integer = vTotalTime(0)
                Dim vsmunite As Integer = vTotalTime(1)
                Dim vsseconds As Integer = vTotalTime(2)

                Dim vstartdatetime As DateTime = Date.Parse(txtStartDateAdd.Text + " " + txtStartTimeAdd.Text)
                TS = New TimeSpan(0, vshours, vsmunite, vsseconds)

                vFinishTime = vstartdatetime.Add(TS).ToString("HH:mm:ss")
                FHours = Int16.Parse(vFinishTime.Substring(0, 2))
                FMunite = Int16.Parse(vFinishTime.Substring(3, 2))
                FSechond = Int16.Parse(vFinishTime.Substring(6, 2))

                vFSechond = IIf(FSechond.ToString.Length = 1, "0" + FSechond.ToString, FSechond)
                vFMunite = IIf(FMunite.ToString.Length = 1, "0" + FMunite.ToString, FMunite)
                vHours = IIf(FHours.ToString.Length = 1, "0" + FHours.ToString, FHours)

                txtTotalTime.Text = TotalTimeAdd
                txtFinishDate.Text = vstartdatetime.Add(TS).ToString("dd-MMM-yyyy")
                txtFinishTime.Text = IIf(Len(FHours.ToString()) = 1, "0" & FHours.ToString(), FHours.ToString()) & ":" & vFMunite.ToString() & ":" & vFSechond.ToString()

                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "callCSSCombobox();", True)
                updatePanelgv.Update()

            End If
        Catch ex As Exception
            MessageError(Me, "Error", ex.Message)
            ApplicationLogger.Error("txtStartTimeAdd_TextChanged", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvData_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        Try
            Dim ChamberRepo As ChamberRepository = New ChamberRepository
            'Dim rowIndex As Integer = Integer.Parse(Session("rowIndex"))


            If e.CommandName = "SOCodeAdd" Then
                'rowIndex = Integer.Parse(e.CommandArgument)
                Session("PopSalesOrderPPIC.SortColumn") = "SalesOrderCode"
                Session("PopSalesOrderPPIC.SortDirection") = "DESC"

                BindSOCodePPICData(Session("PopSalesOrderPPIC.SortColumn"), Session("PopSalesOrderPPIC.SortDirection"),
                                   "")

                updPnlSOCode.Update()
                mpeSOCode.Show()
                'Dim txtSOCodeInput As TextBox = gvData.FooterRow.FindControl(e.CommandArgument)
                'txtSOCodeInput.Text = "SOC0001"
            ElseIf e.CommandName = "SOItemAdd" Then
                Dim rowIndex As Integer = Integer.Parse(e.CommandArgument)
                Dim txtSalesOrderNoAdd As String = DirectCast(gvData.Rows(rowIndex).FindControl("txtSalesOrderNoAdd"), TextBox).Text
                Session("rowIndex") = rowIndex
                'BindSOItemData(txtSalesOrderNoAdd, Session("PopSalesOrderPPIC.SortColumn"), Session("PopSalesOrderPPIC.SortDirection"), "")
                BindSOItemData(txtSalesOrderNoAdd, "ItemParentCode", "ASC",
                               "")

                Dim ddlProduct As DropDownList = DirectCast(gvData.Rows(rowIndex).FindControl("ddlProduct"), DropDownList)
                ddlProduct.DataSource = Session("PopSalesOrderItem.dtData")
                ddlProduct.DataValueField = "ItemParentCode"
                ddlProduct.DataTextField = "ItemParentName"
                ddlProduct.DataBind()


                updPnlSOItem.Update()
                mpeSOItem.Show()
            ElseIf e.CommandName = "ChamberAdd" Then
                Dim rowIndex As Integer = Integer.Parse(e.CommandArgument)
                Session("rowIndex") = rowIndex
                Dim txtSalesOrderNoAdd As String = DirectCast(gvData.Rows(rowIndex).FindControl("txtSalesOrderNoAdd"), TextBox).Text
                Dim hfItemParentCode As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfItemParentCode"), HiddenField)
                Dim hfToolingIdMale As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfToolingIdMale"), HiddenField)
                Dim hfToolingIdFemale As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfToolingIdFemale"), HiddenField)
                Dim codeItem As String = If(hfItemParentCode.Value.ToString = "", GetItemCode(txtSalesOrderNoAdd), hfItemParentCode.Value.ToString)

                Dim toolingMale As MsToolingHeader = ToolingRepository.GetToolingHeaderByIdMale(codeItem)

                hfToolingIdMale.Value = toolingMale.Pk_MsToolingHeader


                Dim toolingHeader As MsToolingHeader = ToolingRepository.GetToolingHeaderById(CType(toolingMale.Pk_MsToolingHeader, Long))

                Session("PopChamber.CurrentPage") = 1
                Session("PopChamber.SortColumn") = "ChamberCode"
                Session("PopChamber.SortDirection") = "ASC"

                Dim hfLengthTooling As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfLengthTooling"), HiddenField)
                Dim hfWidthTooling As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfWidthTooling"), HiddenField)
                Dim hfHeigthTooling As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfHeigthTooling"), HiddenField)

                hfLengthTooling.Value = toolingHeader.DimensionLength
                hfWidthTooling.Value = toolingHeader.DimensionWidth
                hfHeigthTooling.Value = toolingHeader.DimensionHeight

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
                'Dim row As GridViewRow = TryCast((TryCast(sender, Button)).NamingContainer, GridViewRow)
                Dim rowIndex As Integer = Integer.Parse(e.CommandArgument)
                Session("rowIndex") = rowIndex
                Dim hfLengthTooling As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfLengthTooling"), HiddenField)
                'Check Chamber pastikan terisi
                Dim hfChamberId As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfChamberId"), HiddenField)
                Dim txtProcess As String = DirectCast(gvData.Rows(rowIndex).FindControl("ddlProcessAdd"), DropDownList).Text
                Dim txtSalesOrderNoAdd As String = DirectCast(gvData.Rows(rowIndex).FindControl("txtSalesOrderNoAdd"), TextBox).Text
                Dim ChamberId As String = IIf(hfChamberId.Value = String.Empty Or hfChamberId.Value = "", "", hfChamberId.Value)
                If (ChamberId = "") And txtSalesOrderNoAdd = "" And txtProcess = "P1" Or (ChamberId = "") And txtSalesOrderNoAdd = "" And txtProcess = "P2" Or (ChamberId = "") And txtSalesOrderNoAdd = "" And txtProcess = "P3" Then
                    Throw New Exception("Please select S. Chamber first")
                End If

                If ChamberId <> "" Then

                    Dim machineSearchModel As New MsMachineSearchCriteriaModel
                    With machineSearchModel
                        .FkChamberId = ChamberId
                        .SortOrder = "ASC"
                        .SortColumn = "MachineCode"
                        .SearchTerm = ""
                    End With

                    GetMachineData(machineSearchModel)

                    updPanelMachineCode.Update()
                    mpeMachineCode.Show()
                Else

                    Dim machineSearchModel As New MsMachineSearchCriteriaModel
                    With machineSearchModel
                        .SortOrder = "ASC"
                        .SortColumn = "MachineCode"
                        .SearchTerm = ""
                        .CurrentPage = 1
                    End With

                    GetMachineDataRowFirst(machineSearchModel)

                    updPanelMachineCode.Update()
                    mpeMachineCode.Show()
                End If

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
                Dim rowIndex As Integer = Integer.Parse(If(e.CommandArgument = "", "0", e.CommandArgument))
                Session("rowIndex") = rowIndex
                Dim txtSalesOrderNoAdd As String = DirectCast(gvData.Rows(rowIndex).FindControl("txtSalesOrderNoAdd"), TextBox).Text
                Dim hfItemParentCode As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfItemParentCode"), HiddenField)

                Dim codeItem As String = If(hfItemParentCode.Value.ToString = "", GetItemCode(txtSalesOrderNoAdd), hfItemParentCode.Value.ToString)

                Dim maleToolSearchModel As New MsToolingSearchCriteriaModel
                With maleToolSearchModel
                    .ToolingType = EToolType.Male
                    .SearchTerm = ""
                    .SortOrder = "ASC"
                    .SortColumn = "ToolingCode"
                    .Itemparent = codeItem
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
                Dim rowIndex As Integer = Integer.Parse(If(e.CommandArgument = "", "0", e.CommandArgument))
                Session("rowIndex") = rowIndex
                Dim txtSalesOrderNoAdd As String = DirectCast(gvData.Rows(rowIndex).FindControl("txtSalesOrderNoAdd"), TextBox).Text
                Dim hfItemParentCode As HiddenField = DirectCast(gvData.Rows(rowIndex).FindControl("hfItemParentCode"), HiddenField)

                Dim codeItem As String = If(hfItemParentCode.Value.ToString = "", GetItemCode(txtSalesOrderNoAdd), hfItemParentCode.Value.ToString)

                Dim femaleToolSearchModel As New MsToolingSearchCriteriaModel
                With femaleToolSearchModel
                    .ToolingType = EToolType.Female
                    .SearchTerm = ""
                    .SortOrder = "ASC"
                    .SortColumn = "ToolingCode"
                    .Itemparent = codeItem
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

                'UpdateProductionPlanData()
                SwitchGvProdPlanMode(False)
            ElseIf e.CommandName = "MaterialCodeAdd" Then
                Dim rowIndex As Integer = Integer.Parse(If(e.CommandArgument = "", "0", e.CommandArgument))
                Session("rowIndex") = rowIndex
                'Dim materialCode As String = DirectCast(gvData.Rows(Integer.Parse(e.CommandArgument)).FindControl("txtMaterialCodeAdd"), TextBox).Text
                'Dim PkMsMaterial As Int32 = MaterialRepository.GetMaterialIdByMaterialCode(materialCode)
                Dim hfItemParentCode As HiddenField = DirectCast(gvData.Rows(Integer.Parse(e.CommandArgument)).FindControl("hfItemParentCode"), HiddenField)
                Dim materialSearchModel As New MsMaterialSearchCriteriaModel
                With materialSearchModel
                    '.Pk_MsMaterial = 0
                    .ItemParentCode = hfItemParentCode.Value
                    .SearchTerm = ""
                    .SortOrder = "ASC"
                    .CurrentPage = 1
                    .SortColumn = "MaterialCode"
                End With

                getMaterialList(materialSearchModel)

                UpdPanelMaterial.Update()
                mpeMaterial.Show()
            End If
        Catch ex As Exception
            ApplicationLogger.Error("gvData_OnRowCommand", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub btnOptimize_Click(sender As Object, e As EventArgs) Handles btnOptimize.Click
        Try
            Optimize()
        Catch ex As Exception
            ErrMessagePlan(ex.Message)
            ApplicationLogger.Error("btnOptimize_Click", ex.Message)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Private Function MergeDowntimeWindows(ByVal rows As List(Of DataRow)) As List(Of DateTime())
        Dim merged As New List(Of DateTime())
        For Each item As DataRow In rows.OrderBy(Function(r) CDate(r("ProdPlanStartDateTime")))
            Dim starts As DateTime = CDate(item("ProdPlanStartDateTime"))
            Dim finishes As DateTime = CDate(item("ProdPlanFinishDateTime"))
            If finishes <= starts Then Throw New Exception("Finish P4/P5 harus lebih besar dari start.")
            If merged.Count = 0 OrElse starts > merged(merged.Count - 1)(1) Then
                merged.Add(New DateTime() {starts, finishes})
            ElseIf finishes > merged(merged.Count - 1)(1) Then
                merged(merged.Count - 1)(1) = finishes
            End If
        Next
        Return merged
    End Function

    Private Function MoveOutsideDowntime(ByVal value As DateTime, ByVal windows As List(Of DateTime())) As DateTime
        Dim result As DateTime = value
        For Each window As DateTime() In windows
            If result >= window(0) AndAlso result < window(1) Then result = window(1)
        Next
        Return result
    End Function

    Private Function MoveOperationPastDowntime(ByVal value As DateTime, ByVal duration As TimeSpan, ByVal windows As List(Of DateTime())) As DateTime
        Dim result As DateTime = MoveOutsideDowntime(value, windows)
        Dim moved As Boolean
        Do
            moved = False
            For Each window As DateTime() In windows
                If result < window(1) AndAlso result.Add(duration) > window(0) Then
                    result = window(1)
                    moved = True
                    Exit For
                End If
            Next
        Loop While moved
        Return result
    End Function

    Private Function ScheduledCopy(ByVal schema As DataTable, ByVal template As DataRow, ByVal starts As DateTime, ByVal finishes As DateTime, ByVal qty As Decimal) As DataRow
        Dim copy As DataRow = schema.NewRow()
        For Each column As DataColumn In schema.Columns
            copy(column.ColumnName) = template(column.ColumnName)
        Next
        copy("Quantity") = Math.Floor(qty).ToString()
        copy("ProdPlanStartDateTime") = starts
        copy("StartDate") = starts.ToString("dd-MMM-yyyy")
        copy("StartTime") = starts.ToString("HH:mm:ss")
        copy("ProdPlanFinishDateTime") = finishes
        copy("FinishDate") = finishes.ToString("dd-MMM-yyyy")
        copy("FinishTime") = finishes.ToString("HH:mm:ss")
        Dim duration As TimeSpan = finishes - starts
        copy("TotalTime") = String.Format("{0:D2}:{1:D2}:{2:D2}", CInt(Math.Floor(duration.TotalHours)), duration.Minutes, duration.Seconds)
        Return copy
    End Function

    Private Function GetOperationDuration(ByVal row As DataRow) As TimeSpan
        Dim totalTimeText As String = row("TotalTime").ToString().Trim()
        Dim parsedDuration As TimeSpan
        Dim starts As DateTime = CDate(row("ProdPlanStartDateTime"))
        Dim finishes As DateTime = CDate(row("ProdPlanFinishDateTime"))
        Dim sourceDuration As TimeSpan = finishes - starts
        If TimeSpan.TryParse(totalTimeText, CultureInfo.InvariantCulture, parsedDuration) AndAlso parsedDuration > TimeSpan.Zero Then
            Dim processCode As String = row("ProductionPlanProcess").ToString()
            If (processCode = "P1" OrElse processCode = "P3") AndAlso parsedDuration.TotalHours > 24 Then
                Throw New Exception("Durasi " & processCode & " melebihi 24 jam untuk WO " & row("WorkOrderCode").ToString() & ". Periksa Start, Finish, dan Total Time sebelum Optimize.")
            End If
            Return parsedDuration
        End If

        Dim fallbackDuration As TimeSpan = sourceDuration
        If fallbackDuration <= TimeSpan.Zero Then
            Throw New Exception("Durasi proses tidak valid untuk WO " & row("WorkOrderCode").ToString())
        End If
        Dim fallbackProcessCode As String = row("ProductionPlanProcess").ToString()
        If (fallbackProcessCode = "P1" OrElse fallbackProcessCode = "P3") AndAlso fallbackDuration.TotalHours > 24 Then
            Throw New Exception("Durasi " & fallbackProcessCode & " melebihi 24 jam untuk WO " & row("WorkOrderCode").ToString() & ". Periksa Start, Finish, dan Total Time sebelum Optimize.")
        End If
        Return fallbackDuration
    End Function

    Private Function GetP2MergeKey(ByVal row As DataRow) As String
        'Use IDs when available and retain the displayed values as a safe fallback for
        'draft rows. P2 may only merge when chamber and both tooling sides are equal.
        Return String.Join(ChrW(31), New String() {
            If(String.IsNullOrWhiteSpace(row("Fk_MsSteamChamber").ToString()), row("ChamberCode").ToString(), row("Fk_MsSteamChamber").ToString()),
            If(String.IsNullOrWhiteSpace(row("Fk_MsMaleTooling").ToString()), row("ToolingMale").ToString(), row("Fk_MsMaleTooling").ToString()),
            If(String.IsNullOrWhiteSpace(row("Fk_MsFemaleTooling").ToString()), row("ToolingFemale").ToString(), row("Fk_MsFemaleTooling").ToString())
        })
    End Function

    Private Function GetSchedulePackageKey(ByVal row As DataRow) As String
        Dim workOrder As String = row("WorkOrderCode").ToString().Trim()
        If Not String.IsNullOrWhiteSpace(workOrder) Then Return "WO:" & workOrder
        Return "SO:" & row("SalesOrderCode").ToString().Trim()
    End Function

    Private Function OptimizeScheduleDeterministic(ByVal source As DataTable) As DataTable
        Dim normalizedSource As DataTable = source.Copy()
        For Each salesOrderGroup In normalizedSource.AsEnumerable().GroupBy(Function(r) r("SalesOrderCode").ToString().Trim())
            If String.IsNullOrWhiteSpace(salesOrderGroup.Key) Then Continue For
            Dim knownMachine As String = salesOrderGroup.Select(Function(r) r("MC").ToString().Trim()).FirstOrDefault(Function(value) Not String.IsNullOrWhiteSpace(value))
            If Not String.IsNullOrWhiteSpace(knownMachine) Then
                For Each draftRow In salesOrderGroup.Where(Function(r) String.IsNullOrWhiteSpace(r("MC").ToString()))
                    draftRow("MC") = knownMachine
                Next
            End If
        Next

        Dim output As DataTable = normalizedSource.Clone()
        Dim expectedQty As New Dictionary(Of String, Decimal)(StringComparer.OrdinalIgnoreCase)

        For Each machine In normalizedSource.AsEnumerable().GroupBy(Function(r) r("MC").ToString())
            Dim allRows As List(Of DataRow) = machine.ToList()
            Dim downtimeRows As List(Of DataRow) = allRows.Where(Function(r) r("ProductionPlanProcess").ToString() = "P4" OrElse r("ProductionPlanProcess").ToString() = "P5").OrderBy(Function(r) CDate(r("ProdPlanStartDateTime"))).ToList()
            Dim windows As List(Of DateTime()) = MergeDowntimeWindows(downtimeRows)
            For Each downtime As DataRow In downtimeRows
                Dim downtimeStart As DateTime = CDate(downtime("ProdPlanStartDateTime"))
                Dim downtimeFinish As DateTime = CDate(downtime("ProdPlanFinishDateTime"))
                output.Rows.Add(ScheduledCopy(output, downtime, downtimeStart, downtimeFinish, CDec(Val(downtime("Quantity").ToString()))))
            Next

            Dim productionRows = allRows.Where(Function(r) r("ProductionPlanProcess").ToString() <> "P4" AndAlso r("ProductionPlanProcess").ToString() <> "P5").ToList()
            Dim packages = productionRows.GroupBy(Function(r) GetSchedulePackageKey(r)).OrderBy(Function(g) If(g.Any(Function(r) r("ProductionPlanProcess").ToString() = "P1"), 0, 1)).ThenBy(Function(g) If(g.Any(Function(r) r("ProductionPlanProcess").ToString() = "P1"), g.Where(Function(r) r("ProductionPlanProcess").ToString() = "P1").Min(Function(r) CDate(r("ProdPlanStartDateTime"))), g.Min(Function(r) CDate(r("ProdPlanStartDateTime")))))

            'P1 paling awal adalah anchor untuk mesin ini. Semua proses berikutnya
            'menggunakan satu cursor agar gap ditarik maju (pull) dan overlap
            'didorong mundur (push). P4/P5 tetap diperlakukan sebagai downtime tetap.
            Dim earliestP1 = productionRows.Where(Function(r) r("ProductionPlanProcess").ToString() = "P1").OrderBy(Function(r) CDate(r("ProdPlanStartDateTime"))).FirstOrDefault()
            Dim machineCursor As DateTime = If(earliestP1 IsNot Nothing, CDate(earliestP1("ProdPlanStartDateTime")), If(productionRows.Count > 0, productionRows.Min(Function(r) CDate(r("ProdPlanStartDateTime"))), DateTime.MinValue))

            For Each package In packages
                Dim packageRows = package.OrderBy(Function(r) CDate(r("ProdPlanStartDateTime"))).ToList()
                For Each p1 In packageRows.Where(Function(r) r("ProductionPlanProcess").ToString() = "P1")
                    Dim duration = GetOperationDuration(p1)
                    Dim starts = If(machineCursor = DateTime.MinValue, CDate(p1("ProdPlanStartDateTime")), machineCursor)
                    starts = MoveOperationPastDowntime(starts, duration, windows)
                    output.Rows.Add(ScheduledCopy(output, p1, starts, starts.Add(duration), CDec(Val(p1("Quantity").ToString()))))
                    machineCursor = starts.Add(duration)
                Next

                Dim p2Rows = packageRows.Where(Function(r) r("ProductionPlanProcess").ToString() = "P2").ToList()
                For Each p2Group In p2Rows.GroupBy(Function(r) GetP2MergeKey(r)).OrderBy(Function(g) g.Min(Function(r) CDate(r("ProdPlanStartDateTime"))))
                    Dim mergeRows = p2Group.OrderBy(Function(r) CDate(r("ProdPlanStartDateTime"))).ToList()
                    Dim totalQty As Decimal = mergeRows.Sum(Function(r) CDec(Val(r("Quantity").ToString())))
                    expectedQty(machine.Key & ChrW(30) & package.Key & ChrW(30) & p2Group.Key) = totalQty
                    Dim template = mergeRows(0)
                    Dim cavity As Decimal = CDec(Val(template("Cavity").ToString()))
                    Dim cycle As Decimal = CDec(Val(template("CycleTime").ToString()))
                    If cavity <= 0 OrElse cycle <= 0 Then Throw New Exception("Cavity/Cycle Time P2 tidak valid untuk WO " & package.Key)
                    Dim cursor = If(machineCursor = DateTime.MinValue, mergeRows.Min(Function(r) CDate(r("ProdPlanStartDateTime"))), machineCursor)
                    Dim remaining = totalQty
                    Dim segmentNumber As Integer = 0
                    While remaining > 0
                        cursor = MoveOutsideDowntime(cursor, windows)
                        Dim nextWindow = windows.FirstOrDefault(Function(w) w(0) > cursor)
                        Dim segmentQty As Decimal = remaining
                        If nextWindow IsNot Nothing Then
                            Dim cyclesAvailable As Decimal = Math.Floor(CDec((nextWindow(0) - cursor).TotalSeconds) / cycle)
                            segmentQty = Math.Min(remaining, cyclesAvailable * cavity)
                            If segmentQty <= 0 Then
                                cursor = nextWindow(1)
                                Continue While
                            End If
                        End If
                        Dim finishes = cursor.AddSeconds(CDbl(segmentQty / cavity * cycle))
                        Dim segment = ScheduledCopy(output, template, cursor, finishes, segmentQty)
                        If segmentNumber > 0 Then segment("Pk_TrProductionPlan") = DBNull.Value
                        output.Rows.Add(segment)
                        remaining -= segmentQty
                        cursor = finishes
                        segmentNumber += 1
                    End While
                    machineCursor = cursor
                Next

                For Each p3 In packageRows.Where(Function(r) r("ProductionPlanProcess").ToString() = "P3")
                    Dim duration = GetOperationDuration(p3)
                    Dim starts = If(machineCursor = DateTime.MinValue, CDate(p3("ProdPlanStartDateTime")), machineCursor)
                    starts = MoveOperationPastDowntime(starts, duration, windows)
                    output.Rows.Add(ScheduledCopy(output, p3, starts, starts.Add(duration), CDec(Val(p3("Quantity").ToString()))))
                    machineCursor = starts.Add(duration)
                Next
            Next
        Next

        For Each expected In expectedQty
            Dim keyParts = expected.Key.Split(ChrW(30))
            Dim actual = output.AsEnumerable().Where(Function(r) r("MC").ToString() = keyParts(0) AndAlso GetSchedulePackageKey(r) = keyParts(1) AndAlso r("ProductionPlanProcess").ToString() = "P2" AndAlso GetP2MergeKey(r) = keyParts(2)).Sum(Function(r) CDec(Val(r("Quantity").ToString())))
            If actual <> expected.Value Then Throw New Exception(String.Format("Total quantity P2 WO {0} berubah dari {1} menjadi {2}.", keyParts(1), expected.Value, actual))
        Next
        output.DefaultView.Sort = "MC ASC, ProdPlanStartDateTime ASC, ProductionPlanProcess ASC"
        Return output.DefaultView.ToTable()
    End Function

    Private Sub Optimize()
        Try
            Dim productionRepo As New ProductionPlanRepository
            Dim Row As DataRow
            Dim DTPerMC As DataTable = New DataTable
            Dim dt2 As DataTable = New DataTable
            Dim DTSource As DataTable = New DataTable
            DTSource.Columns.Add("Pk_TrProductionPlan", GetType(Int64))
            DTSource.Columns.Add("ProductionPlanCode", GetType(String))
            DTSource.Columns.Add("ProductionPlanProcess", GetType(String))
            DTSource.Columns.Add("SalesOrderCode", GetType(String))
            DTSource.Columns.Add("Customer", GetType(String))

            DTSource.Columns.Add("ItemCode", GetType(String))
            DTSource.Columns.Add("ItemName", GetType(String))
            DTSource.Columns.Add("MaterialCode", GetType(String))
            DTSource.Columns.Add("MaterialName", GetType(String))
            DTSource.Columns.Add("Grade", GetType(String))
            DTSource.Columns.Add("Quantity", GetType(String))

            DTSource.Columns.Add("Unit", GetType(String))
            DTSource.Columns.Add("ToolingMale", GetType(String))
            DTSource.Columns.Add("ToolingFemale", GetType(String))
            DTSource.Columns.Add("ChamberCode", GetType(String))
            DTSource.Columns.Add("MC", GetType(String))

            DTSource.Columns.Add("Cavity", GetType(String))
            DTSource.Columns.Add("CycleTime", GetType(String))
            DTSource.Columns.Add("ProdPlanStartDateTime", GetType(DateTime))
            DTSource.Columns.Add("StartDate", GetType(String))
            DTSource.Columns.Add("StartTime", GetType(String))

            DTSource.Columns.Add("ProdPlanFinishDateTime", GetType(DateTime))
            DTSource.Columns.Add("FinishDate", GetType(String))
            DTSource.Columns.Add("FinishTime", GetType(String))
            DTSource.Columns.Add("TotalTime", GetType(String))
            DTSource.Columns.Add("DeliveryDate", GetType(String))

            DTSource.Columns.Add("Remarks", GetType(String))
            DTSource.Columns.Add("StockSO", GetType(String))
            DTSource.Columns.Add("StockWH", GetType(String))
            DTSource.Columns.Add("StockWP", GetType(String))
            DTSource.Columns.Add("RowNumber", GetType(Int64))
            DTSource.Columns.Add("WorkOrderCode", GetType(String))

            DTSource.Columns.Add("Fk_MsMaleTooling", GetType(String))
            DTSource.Columns.Add("Fk_MsFemaleTooling", GetType(String))
            DTSource.Columns.Add("Fk_MsSteamChamber", GetType(String))

            dt2.Columns.Add("Pk_TrProductionPlan", GetType(Int64))
            dt2.Columns.Add("ProductionPlanCode", GetType(String))
            dt2.Columns.Add("ProductionPlanProcess", GetType(String))
            dt2.Columns.Add("SalesOrderCode", GetType(String))
            dt2.Columns.Add("Customer", GetType(String))

            dt2.Columns.Add("ItemCode", GetType(String))
            dt2.Columns.Add("ItemName", GetType(String))
            dt2.Columns.Add("MaterialCode", GetType(String))
            dt2.Columns.Add("MaterialName", GetType(String))
            dt2.Columns.Add("Grade", GetType(String))
            dt2.Columns.Add("Quantity", GetType(String))

            dt2.Columns.Add("Unit", GetType(String))
            dt2.Columns.Add("ToolingMale", GetType(String))
            dt2.Columns.Add("ToolingFemale", GetType(String))
            dt2.Columns.Add("ChamberCode", GetType(String))
            dt2.Columns.Add("MC", GetType(String))

            dt2.Columns.Add("Cavity", GetType(String))
            dt2.Columns.Add("CycleTime", GetType(String))
            dt2.Columns.Add("ProdPlanStartDateTime", GetType(DateTime))
            dt2.Columns.Add("StartDate", GetType(String))
            dt2.Columns.Add("StartTime", GetType(String))

            dt2.Columns.Add("ProdPlanFinishDateTime", GetType(DateTime))
            dt2.Columns.Add("FinishDate", GetType(String))
            dt2.Columns.Add("FinishTime", GetType(String))
            dt2.Columns.Add("TotalTime", GetType(String))
            dt2.Columns.Add("DeliveryDate", GetType(String))

            dt2.Columns.Add("Remarks", GetType(String))
            dt2.Columns.Add("StockSO", GetType(String))
            dt2.Columns.Add("StockWH", GetType(String))
            dt2.Columns.Add("StockWP", GetType(String))
            dt2.Columns.Add("RowNumber", GetType(Int64))
            dt2.Columns.Add("WorkOrderCode", GetType(String))

            dt2.Columns.Add("Fk_MsMaleTooling", GetType(String))
            dt2.Columns.Add("Fk_MsFemaleTooling", GetType(String))
            dt2.Columns.Add("Fk_MsSteamChamber", GetType(String))

            Dim LastWO As String = ""
            Dim LastProc As String = ""
            Dim NewStartDate As String
            Dim NewStartTime As String
            Dim NewFinishDate As String
            Dim NewFinishTime As String
            Dim NewTotalTime As String = ""
            Dim txtStartDateAdd As String
            Dim txtStartTimeAdd As String
            Dim txtFinishDateAdd As String
            Dim txtFinishTimeAdd As String
            Dim updStartDateP4 As String = ""
            Dim updStartTimeP4 As String = ""
            Dim TempStartDateP1 As String = ""
            Dim TempStartTimeP1 As String = ""
            Dim LastStartDateP2 As String = ""
            Dim LastStartTimeP2 As String = ""
            Dim TempStartDateP2 As String = ""
            Dim TempStartTimeP2 As String = ""
            Dim TempStartDateP3 As String = ""
            Dim TempStartTimeP3 As String = ""
            Dim TempFinishDateP4_P5 As String = ""
            Dim TempFinishTimeP4_P5 As String = ""
            Dim NewQty, NewQty2, qty, QtyMerge, QtyMergeMinus, QtyMergeAtas, QtyMergeBawah As Decimal
            Dim isMerge As Boolean = False
            Dim isSplit As Boolean = False
            Dim ReturnCalcutale2 As String = ""

            Dim ArrayTotalTime As Array
            Dim vDays As Integer
            Dim vshours As Integer
            Dim vsmunite As Integer
            Dim vsseconds As Integer
            Dim TS As New TimeSpan()
            Dim todateTime As DateTime

            ' Grouping WO dahulu
            Dim DTWorkOrder As New DataTable
            Dim DTProc As New DataTable
            Dim DTMC As New DataTable
            Dim Row_ As DataRow
            Dim Rowx As DataRow
            Dim WOSplit As String = ""
            DTWorkOrder.Columns.Add("WorkOrderCode", GetType(String))
            DTWorkOrder.Columns.Add("MC", GetType(String))
            DTWorkOrder.Columns.Add("ProdPlanStartDateTime", GetType(DateTime))
            DTWorkOrder.Columns.Add("ProdPlanFinishDateTime", GetType(DateTime))

            DTMC.Columns.Add("MC", GetType(String))
            DTMC.Columns.Add("ProdPlanStartDateTime", GetType(DateTime))

            For a As Integer = 0 To gvData.Rows.Count - 1
                Dim WO_ As TextBox = DirectCast(gvData.Rows(a).FindControl("txtWO"), TextBox)
                Dim Proc_ As DropDownList = DirectCast(gvData.Rows(a).FindControl("ddlProcessAdd"), DropDownList)
                Dim MC_ As TextBox = DirectCast(gvData.Rows(a).FindControl("txtMcAdd"), TextBox)
                Dim ddate As TextBox = DirectCast(gvData.Rows(a).FindControl("txtStartDateAdd"), TextBox)
                Dim dtime As TextBox = DirectCast(gvData.Rows(a).FindControl("txtStartTimeAdd"), TextBox)
                Dim fdate As TextBox = DirectCast(gvData.Rows(a).FindControl("txtFinishDateAdd"), TextBox)
                Dim ftime As TextBox = DirectCast(gvData.Rows(a).FindControl("txtFinishTimeAdd"), TextBox)

                If LastWO <> WO_.Text Then

                    Row_ = DTWorkOrder.NewRow

                    Row_(0) = WO_.Text
                    Row_(1) = MC_.Text
                    Row_(2) = Convert.ToDateTime(ddate.Text + " " + dtime.Text)
                    Row_(3) = Convert.ToDateTime(fdate.Text + " " + ftime.Text)
                    LastWO = WO_.Text
                    LastProc = Proc_.Text
                    DTWorkOrder.Rows.Add(Row_)
                End If

                Row = DTSource.NewRow

                NewTotalTime = DirectCast(gvData.Rows(a).FindControl("txtTotalTimeAdd"), TextBox).Text
                Dim txtSalesOrderNoAdd As TextBox = DirectCast(gvData.Rows(a).FindControl("txtSalesOrderNoAdd"), TextBox)
                Dim ddlProcessAdd As DropDownList = DirectCast(gvData.Rows(a).FindControl("ddlProcessAdd"), DropDownList)
                Dim cav As String = DirectCast(gvData.Rows(a).FindControl("txtCavAdd"), TextBox).Text
                Dim ct As String = DirectCast(gvData.Rows(a).FindControl("txtCtAdd"), TextBox).Text
                Dim qtyadd As TextBox = DirectCast(gvData.Rows(a).FindControl("txtQtyAdd"), TextBox)
                qty = If(qtyadd.Text = "", 0, CType(qtyadd.Text, Integer))
                Dim QtySO As String = DirectCast(gvData.Rows(a).FindControl("lblItemStockSO"), Label).Text
                Dim QtyWO As String = DirectCast(gvData.Rows(a).FindControl("lblQty"), Label).Text
                Dim ddeliveryDate As String = DirectCast(gvData.Rows(a).FindControl("txtDeliveryDateAdd"), TextBox).Text
                Dim mcx As String = DirectCast(gvData.Rows(a).FindControl("txtMcAdd"), TextBox).Text
                Dim txtWO As TextBox = DirectCast(gvData.Rows(a).FindControl("txtWO"), TextBox)
                Dim hdnWO As HiddenField = DirectCast(gvData.Rows(a).FindControl("hfWO"), HiddenField)
                Dim ddlProduct As DropDownList = DirectCast(gvData.Rows(a).FindControl("ddlProduct"), DropDownList)

                txtStartDateAdd = DirectCast(gvData.Rows(a).FindControl("txtStartDateAdd"), TextBox).Text
                txtStartTimeAdd = DirectCast(gvData.Rows(a).FindControl("txtStartTimeAdd"), TextBox).Text
                txtFinishDateAdd = DirectCast(gvData.Rows(a).FindControl("txtFinishDateAdd"), TextBox).Text
                txtFinishTimeAdd = DirectCast(gvData.Rows(a).FindControl("txtFinishTimeAdd"), TextBox).Text

                NewStartDate = txtStartDateAdd
                NewStartTime = txtStartTimeAdd

                NewFinishDate = txtFinishDateAdd
                NewFinishTime = txtFinishTimeAdd

                Dim lblNo As Label = DirectCast(gvData.Rows(a).FindControl("lblNo"), Label)
                Dim lblPkTrProductionPlanId As Label = DirectCast(gvData.Rows(a).FindControl("lblPkTrProductionPlanId"), Label)
                Dim lblProductionPlanCode As Label = DirectCast(gvData.Rows(a).FindControl("lblProductionPlanCode"), Label)
                Dim txtCustomerAdd As TextBox = DirectCast(gvData.Rows(a).FindControl("txtCustomerAdd"), TextBox)
                Dim itemName As String
                Dim itemCode As String

                If ddlProcessAdd.Text = "P4" Or ddlProcessAdd.Text = "P5" Then
                    itemName = ""
                Else
                    itemName = SelectedPlanText(ddlProduct)
                    itemCode = If(itemName = "", "", ItemRepository.GetItemParentByItemName(itemName).ItemParentCode)
                End If

                Dim itemParent As MsItemParent = If(itemName = "", Nothing, ItemRepository.GetItemParentByItemCode(itemCode))
                Dim itemCategory As New MsItemCategory
                If (Not itemParent Is Nothing) Then
                    itemCategory = ItemRepository.GetItemCategoryById(itemParent.Fk_MsItemCategory)
                End If

                Dim StockSO As String = DirectCast(gvData.Rows(a).FindControl("lblItemStockSO"), Label).Text
                Dim StockWH As String = DirectCast(gvData.Rows(a).FindControl("lblItemStockWH"), Label).Text
                Dim StockWP As String = DirectCast(gvData.Rows(a).FindControl("lblItemStockWP"), Label).Text

                Dim materialCode As String = DirectCast(gvData.Rows(a).FindControl("ddlMaterial"), DropDownList).SelectedValue
                Dim materialName As String = DirectCast(gvData.Rows(a).FindControl("ddlMaterial"), DropDownList).Text
                Dim materialGrade As String = DirectCast(gvData.Rows(a).FindControl("lblGradeAdd"), Label).Text

                Dim soNo As String = IIf(DirectCast(gvData.Rows(a).FindControl("txtSalesOrderNoAdd"), TextBox).Text = "", Session("txtSalesOrderP4"), DirectCast(gvData.Rows(a).FindControl("txtSalesOrderNoAdd"), TextBox).Text)
                Dim pkSoId As Integer = If(soNo = "", 0, SalesOrderRepository.GetSalesOrderHeaderBySOCode(soNo).PK_TrSalesOrderHeader)

                Dim soDetail As TrSalesOrderDetail = If(pkSoId = 0, Nothing, SalesOrderRepository.GetSalesOrderDetailById(pkSoId))
                Dim msUom As MsUom = If(soDetail Is Nothing, Nothing, UomRepository.GetMsUomById(soDetail.Fk_MsUOM))

                Dim hfToolingIdMale As HiddenField = DirectCast(gvData.Rows(a).FindControl("hfToolingIdMale"), HiddenField)
                Dim toolingMale As String = DirectCast(gvData.Rows(a).FindControl("txtMaleAdd"), TextBox).Text

                Dim hfToolingIdFemale As HiddenField = DirectCast(gvData.Rows(a).FindControl("hfToolingIdFemale"), HiddenField)
                Dim toolingFemale As String = DirectCast(gvData.Rows(a).FindControl("txtFemaleAdd"), TextBox).Text


                Dim mc As String = DirectCast(gvData.Rows(a).FindControl("txtMcAdd"), TextBox).Text
                Dim hfMCId As HiddenField = DirectCast(gvData.Rows(a).FindControl("hfMCId"), HiddenField)
                Dim machine As MsMachineChamber = If(mc = "", New MsMachineChamber, MsMachineRepository.GetMachineByCode(mc))
                Dim machineId As Long = If(mc = "", 0, machine.Pk_MsMachineChamber)

                Dim hfChamberId As HiddenField = DirectCast(gvData.Rows(a).FindControl("hfChamberId"), HiddenField)
                Dim sChamber As String = machine.Fk_MsChamber.ToString
                Dim txtSChamberAdd As String = DirectCast(gvData.Rows(a).FindControl("txtSChamberAdd"), TextBox).Text


                Dim startDate As DateTime = CType(NewStartDate, DateTime)
                Dim startTime As DateTime = CType(NewStartTime, DateTime)
                Dim prodStartDate As DateTime = New DateTime(startDate.Year, startDate.Month, startDate.Day, startTime.Hour,
                                                             startTime.Minute, startTime.Second)

                Dim finishDate As DateTime = CType(NewFinishDate, DateTime)
                Dim finishTime As DateTime = CType(NewFinishTime, DateTime)
                Dim prodFinishDate As DateTime = New DateTime(finishDate.Year, finishDate.Month, finishDate.Day,
                                                              finishTime.Hour, finishTime.Minute, finishTime.Second)

                If ddeliveryDate = "" Then
                    ddeliveryDate = "1900-01-01"
                End If

                Dim deliveryDate As DateTime = CType(ddeliveryDate, DateTime)

                Dim remarks As String = DirectCast(gvData.Rows(a).FindControl("txtRemarkAdd"), TextBox).Text
                If Not String.IsNullOrWhiteSpace(lblPkTrProductionPlanId.Text) Then
                    Row(0) = Convert.ToInt64(lblPkTrProductionPlanId.Text)
                End If
                Row(1) = lblProductionPlanCode.Text
                Row(2) = ddlProcessAdd.Text
                Row(3) = txtSalesOrderNoAdd.Text
                Row(4) = txtCustomerAdd.Text

                Row(5) = itemCode
                Row(6) = itemName
                Row(7) = materialCode
                Row(8) = materialName
                Row(9) = materialGrade

                Row(10) = qty

                If (Not msUom Is Nothing) Then
                    If msUom.pk_MsUoM > 0 Then
                        Row(11) = msUom.UoMName
                    End If
                Else
                    Row(11) = 0
                End If

                Row(12) = toolingMale
                Row(13) = toolingFemale
                Row(14) = txtSChamberAdd
                Row(15) = mc

                Row(16) = cav
                Row(17) = ct
                Row(18) = prodStartDate
                Row(19) = startDate.ToString("dd-MMM-yyyy")
                Row(20) = startTime.ToString("HH:mm:ss")

                Row(21) = prodFinishDate
                Row(22) = finishDate.ToString("dd-MMM-yyyy")
                Row(23) = finishTime.ToString("HH:mm:ss")
                Row(24) = NewTotalTime
                Row(25) = deliveryDate.ToString("dd-MMM-yyyy")

                Row(26) = remarks

                If ddlProcessAdd.Text = "P2" Then
                    Row(27) = If(StockSO = "", 0, StockSO)  'TODO: sepertinya Qty + 10% Qty SO
                    Row(28) = If(StockWH = "", 0, StockWH)
                    Row(29) = If(StockWP = "", 0, StockWP)
                Else
                    Row(27) = 0
                    Row(28) = 0
                    Row(29) = 0
                End If
                Row(30) = Convert.ToInt64(lblNo.Text)
                If ddlProcessAdd.Text = "P4" Or ddlProcessAdd.Text = "P5" Then
                    Row(31) = hdnWO.Value
                Else
                    Row(31) = txtWO.Text
                End If
                Row(32) = hfToolingIdMale.Value
                Row(33) = hfToolingIdFemale.Value
                Row(34) = hfChamberId.Value

                DTSource.Rows.Add(Row)

                'kelompokan permesin
                If Not String.IsNullOrWhiteSpace(mc) Then
                    Row_ = DTMC.NewRow
                    Row_(0) = mc
                    Row_(1) = Convert.ToDateTime(txtStartDateAdd + " " + txtStartTimeAdd)
                    DTMC.DefaultView.Sort = "MC ASC"

                    If DTMC.DefaultView.Find(mc) = -1 Then
                        'The ID value does Not exist. 
                        DTMC.Rows.Add(Row_)
                    Else
                        'At least one row exists with that ID value.
                    End If
                End If

            Next

            'Use a clean recalculation on every click. This makes Optimize idempotent:
            'split rows are first recombined by WO quantity, then scheduled again.
            If ViewState("dtBeforeDowntimeOptimize") Is Nothing Then
                Dim hasDowntime As Boolean = DTSource.AsEnumerable().Any(Function(r) r("ProductionPlanProcess").ToString() = "P4" OrElse r("ProductionPlanProcess").ToString() = "P5")
                If hasDowntime Then
                    Dim originalSchedule As DataTable = DTSource.Clone()
                    For Each sourceRow As DataRow In DTSource.Rows
                        Dim process As String = sourceRow("ProductionPlanProcess").ToString()
                        If process <> "P4" AndAlso process <> "P5" Then originalSchedule.ImportRow(sourceRow)
                    Next
                    ViewState("dtBeforeDowntimeOptimize") = originalSchedule
                End If
            End If
            If DTMC.Rows.Count > 0 Then
                'looping sebanyak jumlah mesin
                For Each McRow As DataRow In DTMC.Rows
                    Dim mcx_ As String = McRow("MC").ToString
                    'sortir didalam looping per-mesin 
                    'filter per MC
                    Dim filteredRows() As DataRow = DTSource.Select("MC = '" + mcx_ + "'")
                    DTPerMC = filteredRows.CopyToDataTable()

                    DTPerMC = (From rowww In DTPerMC.AsEnumerable()
                               Order By rowww.Field(Of DateTime)("ProdPlanStartDateTime") Ascending
                               Select rowww).CopyToDataTable()

                    If DTPerMC.Rows.Count > 0 Then
                        Dim isP2 As Boolean = False
                        Dim isP3 As Boolean = False
                        Dim isInsert As Boolean = False
                        ' Urutkan P4/p5/p1 berdasarkan waktu, untuk menentukan posisi P4/P5 dan P1 ada diposisi time yg mana
                        'Buat datatable temp DTProces yg berisi P4/P5 dan P1 berdasarkan waktu
                        Dim DTProcessP1 As New DataTable
                        Dim DTP4P5 As New DataTable
                        Dim RowProcessP4_P5() As DataRow

                        DTPerMC.DefaultView.RowFilter = "ProductionPlanProcess = 'P1'"
                        DTProcessP1 = DTPerMC.DefaultView.ToTable()

                        DTPerMC.DefaultView.RowFilter = "ProductionPlanProcess = 'P4' OR ProductionPlanProcess = 'P5' AND MC = '" + mcx_ + "'"
                        DTP4P5 = DTPerMC.DefaultView.ToTable()
                        DTP4P5.DefaultView.Sort = "ProdPlanStartDateTime ASC"

                        RowProcessP4_P5 = DTP4P5.AsEnumerable().ToArray()

                        ' Lalu DTProces Loop
                        If DTProcessP1.Rows.Count > 0 Then
                            Dim isFirstP4_5 As Boolean = True
                            Dim isP4_5 As Boolean = False
                            For i As Integer = 0 To DTProcessP1.Rows.Count - 1
                                Dim rows_P1 As DataRow = DTProcessP1.Rows(i)
                                Dim procx As String = rows_P1("ProductionPlanProcess").ToString
                                Dim startdatetime As DateTime = CDate(rows_P1("ProdPlanStartDateTime").ToString)
                                Dim wocode As String = rows_P1("WorkOrderCode").ToString
                                NewStartDate = rows_P1("StartDate").ToString
                                NewStartTime = rows_P1("StartTime").ToString
                                NewFinishDate = rows_P1("FinishDate").ToString
                                NewFinishTime = rows_P1("FinishTime").ToString
                                If Not String.IsNullOrWhiteSpace(TempStartDateP1) And Not String.IsNullOrWhiteSpace(TempStartTimeP1) Then
                                    NewStartDate = TempStartDateP1
                                    NewStartTime = TempStartTimeP1
                                End If

                                ' 1. Define your filter criteria
                                'filter P2 dan WO
                                Dim filterExpression2 As String = "ProductionPlanProcess = 'P2' AND WorkOrderCode = '" + wocode + "'"
                                Dim foundRowsP2() As DataRow = DTPerMC.Select(filterExpression2)

                                'kondisi P4/P5 dahulu sebelum P1, compire dengan masing2 Time
                                'Jika time dari P4/P5 lebih kecil dari P1 maka insert P4/P5 dahulu
                                If RowProcessP4_P5.Length > 0 Then
                                    'Loop for P4/P5 
                                    For x_ As Integer = 0 To RowProcessP4_P5.Length - 1
                                        If Convert.ToDateTime(RowProcessP4_P5(0)("StartDate").ToString + " " + RowProcessP4_P5(0)("StartTime").ToString) <= Convert.ToDateTime(NewStartDate + " " + NewStartTime) Then ' Or Convert.ToDateTime(RowProcessP4_P5(0)("StartDate").ToString + " " + RowProcessP4_P5(0)("StartTime").ToString) < Convert.ToDateTime(foundRows(0)("StartDate").ToString + " " + foundRows(0)("StartTime").ToString) Then
                                            InsertPlan(dt2, Rowx, RowProcessP4_P5, 0)
                                            'set start time for P1, dan insert P5 dulu sebelum P1
                                            NewStartDate = RowProcessP4_P5(0)("FinishDate").ToString
                                            NewStartTime = RowProcessP4_P5(0)("FinishTime").ToString

                                            RowProcessP4_P5(0).Delete()
                                            RowProcessP4_P5 = DTPerMC.Select("ProductionPlanProcess = 'P4' OR ProductionPlanProcess = 'P5' AND MC = '" + mcx_ + "'")
                                        End If
                                    Next
                                End If

                                If procx = "P1" Then
#Region "insert P1"
                                    If rows_P1("TotalTime").ToString.Contains(".") Then
                                        ArrayTotalTime = rows_P1("TotalTime").ToString.Split(".")
                                        vDays = ArrayTotalTime(0)

                                        ArrayTotalTime = ArrayTotalTime(1).ToString.Split(":")
                                        vshours = ArrayTotalTime(0)
                                        vsmunite = ArrayTotalTime(1)
                                        vsseconds = ArrayTotalTime(2)
                                    Else
                                        ArrayTotalTime = rows_P1("TotalTime").ToString.Split(":")
                                        vshours = ArrayTotalTime(0)
                                        vsmunite = ArrayTotalTime(1)
                                        vsseconds = ArrayTotalTime(2)
                                    End If

                                    TS = New TimeSpan(vDays, vshours, vsmunite, vsseconds)

                                    todateTime = Convert.ToDateTime(NewStartDate + " " + NewStartTime)
                                    NewFinishDate = todateTime.Add(TS).ToString("dd-MMM-yyyy")
                                    NewFinishTime = todateTime.Add(TS).ToString("HH:mm:ss")

                                    TempStartDateP2 = NewFinishDate
                                    TempStartTimeP2 = NewFinishTime

                                    Rowx = dt2.NewRow
                                    ' Extract the cell value by column name or index
                                    If Not String.IsNullOrWhiteSpace(rows_P1("Pk_TrProductionPlan").ToString) Then
                                        Rowx(0) = Convert.ToInt64(rows_P1("Pk_TrProductionPlan").ToString)
                                    End If
                                    Rowx(1) = rows_P1("ProductionPlanCode").ToString
                                    Rowx(2) = rows_P1("ProductionPlanProcess").ToString
                                    Rowx(3) = rows_P1("SalesOrderCode").ToString
                                    Rowx(4) = rows_P1("Customer").ToString
                                    Rowx(5) = rows_P1("ItemCode").ToString
                                    Rowx(6) = rows_P1("ItemName").ToString
                                    Rowx(7) = rows_P1("MaterialCode").ToString
                                    Rowx(8) = rows_P1("MaterialName").ToString
                                    Rowx(9) = rows_P1("Grade").ToString
                                    Rowx(10) = rows_P1("Quantity").ToString
                                    Rowx(11) = rows_P1("Unit").ToString

                                    Rowx(12) = rows_P1("ToolingMale").ToString
                                    Rowx(13) = rows_P1("ToolingFemale").ToString
                                    Rowx(14) = rows_P1("ChamberCode").ToString
                                    Rowx(15) = rows_P1("MC").ToString

                                    Rowx(16) = rows_P1("Cavity").ToString
                                    Rowx(17) = rows_P1("CycleTime").ToString
                                    Rowx(18) = CDate(NewStartDate + " " + NewStartTime)
                                    Rowx(19) = NewStartDate
                                    Rowx(20) = NewStartTime

                                    Rowx(21) = CDate(NewFinishDate + " " + NewFinishTime)
                                    Rowx(22) = NewFinishDate
                                    Rowx(23) = NewFinishTime
                                    Rowx(24) = rows_P1("TotalTime").ToString
                                    Rowx(25) = rows_P1("DeliveryDate").ToString

                                    Rowx(26) = rows_P1("Remarks").ToString

                                    Rowx(27) = rows_P1("StockSO").ToString
                                    Rowx(28) = rows_P1("StockWH").ToString
                                    Rowx(29) = rows_P1("StockWP").ToString

                                    Rowx(30) = Convert.ToInt64(rows_P1("RowNumber").ToString)
                                    Rowx(31) = rows_P1("WorkOrderCode").ToString
                                    Rowx(32) = rows_P1("Fk_MsMaleTooling").ToString
                                    Rowx(33) = rows_P1("Fk_MsFemaleTooling").ToString
                                    Rowx(34) = rows_P1("Fk_MsSteamChamber").ToString

                                    dt2.Rows.Add(Rowx)
                                    isP2 = True
#End Region

                                End If

                                Dim LastProces As String = ""
                                Dim id As String = ""
                                Dim LastId As String = ""
                                If isP2 Then
                                    If RowProcessP4_P5.Length > 0 Then
                                        For x_ As Integer = 0 To RowProcessP4_P5.Length - 1
                                            If foundRowsP2.Length > 0 Then
                                                'hitung waktu antara P4/P5 apakah ada jarak
                                                'jika ada jarak maka buat merge P2
                                                If Not String.IsNullOrWhiteSpace(TempFinishDateP4_P5) And Not String.IsNullOrWhiteSpace(LastStartDateP2) Then
                                                    If RowProcessP4_P5.Length > 0 Then

                                                        If Convert.ToDateTime(RowProcessP4_P5(0)("StartDate").ToString + " " + RowProcessP4_P5(0)("StartTime").ToString) > Convert.ToDateTime(LastStartDateP2 + " " + LastStartTimeP2) Then
                                                            'MsgBox("Masuk merge")

                                                            'insert P5 dahulu
                                                            InsertPlan(dt2, Rowx, RowProcessP4_P5, 0)
                                                            NewStartDate = RowProcessP4_P5(0)("FinishDate").ToString
                                                            NewStartTime = RowProcessP4_P5(0)("FinishTime").ToString
                                                            TempFinishDateP4_P5 = RowProcessP4_P5(0)("FinishDate").ToString
                                                            TempFinishTimeP4_P5 = RowProcessP4_P5(0)("FinishTime").ToString
                                                            RowProcessP4_P5(0).Delete()
                                                            RowProcessP4_P5 = DTP4P5.AsEnumerable().ToArray() 'DTPerMC.Select("ProductionPlanProcess = 'P4' OR ProductionPlanProcess = 'P5' AND MC = '" + mcx_ + "'")

                                                            'Merge P2
                                                            'cek starttime next P4/P5 
                                                            Dim to_dateTime As DateTime = Convert.ToDateTime(LastStartDateP2 + " " + LastStartTimeP2)
                                                            Dim from_dateTime As DateTime = Convert.ToDateTime(TempFinishDateP4_P5 + " " + TempFinishTimeP4_P5)
                                                            Dim total_Time As Double = (to_dateTime - from_dateTime).TotalSeconds
                                                            If total_Time >= CInt(foundRowsP2(0)("CycleTime").ToString) Then
                                                                'Jika waktu cukup maka merge ke P2
                                                                'new total time P2 
                                                                vshours = (to_dateTime - from_dateTime).Hours
                                                                vsmunite = (to_dateTime - from_dateTime).Minutes
                                                                vsseconds = If((to_dateTime - from_dateTime).Seconds >= 60, 60, 0) 'If(dt.Second >= 30, 30, 0)
                                                                Dim totalhour As String = (IIf(Len(vshours.ToString()) = 1, "0" & vshours.ToString(), vshours.ToString()) + ":" + IIf(Len(vsmunite.ToString()) = 1, "0" & vsmunite.ToString(), vsmunite.ToString()) + ":" + IIf(Len(vsseconds.ToString()) = 1, "0" & vsseconds.ToString(), vsseconds.ToString()))
                                                                NewTotalTime = totalhour
                                                                ' convert totalhour to second
                                                                Dim vTotalTime As Array = totalhour.Split(":")
                                                                vshours = vTotalTime(0)
                                                                vsmunite = vTotalTime(1)
                                                                vsseconds = vTotalTime(2)

                                                                TS = New TimeSpan(0, vshours, vsmunite, vsseconds)

                                                                Dim res As Decimal = Convert.ToDouble(TS.TotalSeconds) / Convert.ToInt64(foundRowsP2(0)("CycleTime").ToString)

                                                                NewQty = res * Convert.ToInt64(foundRowsP2(0)("Cavity").ToString)

                                                                ReturnCalcutale2 = productionRepo.CalculateTimePPIC("P2", NewQty, CInt(foundRowsP2(0)("Cavity").ToString), CInt(foundRowsP2(0)("CycleTime").ToString), TempFinishDateP4_P5, TempFinishTimeP4_P5, "", "", "", False, "", "")
                                                                ArrayTotalTime = ReturnCalcutale2.Split("|")
                                                                If ArrayTotalTime.Length > 0 Then
                                                                    NewTotalTime = ArrayTotalTime(0).ToString()
                                                                    NewFinishDate = ArrayTotalTime(1).ToString()
                                                                    NewFinishTime = ArrayTotalTime(2).ToString()
                                                                End If
#Region "insert P2 Merge"
                                                                InsertPlanP2(dt2, Rowx, foundRowsP2, 0, NewQty, TempFinishDateP4_P5, TempFinishTimeP4_P5, NewFinishDate, NewFinishTime, NewTotalTime)
#End Region
                                                            End If
                                                        End If
                                                    End If

                                                Else
                                                    For xP2 As Integer = 0 To foundRowsP2.Length - 1
                                                        id = foundRowsP2(0)("Pk_TrProductionPlan").ToString
                                                        NewStartDate = foundRowsP2(xP2)("StartDate").ToString
                                                        NewStartTime = foundRowsP2(xP2)("StartTime").ToString
                                                        NewFinishDate = foundRowsP2(xP2)("FinishDate").ToString
                                                        NewFinishTime = foundRowsP2(xP2)("FinishTime").ToString
                                                        NewQty2 = foundRowsP2(xP2)("Quantity").ToString
                                                        NewQty = foundRowsP2(xP2)("Quantity").ToString
                                                        If QtyMergeBawah > 0 Then
                                                            NewQty = NewQty + QtyMergeBawah
                                                            ' disini update qty merge
                                                            ' hitung ulang time berdasarkan qty 
                                                            ReturnCalcutale2 = productionRepo.CalculateTimePPIC("P2", NewQty, CInt(foundRowsP2(0)("Cavity").ToString), CInt(foundRowsP2(0)("CycleTime").ToString), LastStartDateP2, LastStartTimeP2, "", "", "", False, "", "")
                                                            ArrayTotalTime = ReturnCalcutale2.Split("|")
                                                            If ArrayTotalTime.Length > 0 Then
                                                                NewTotalTime = ArrayTotalTime(0).ToString()
                                                                NewFinishDate = ArrayTotalTime(1).ToString()
                                                                NewFinishTime = ArrayTotalTime(2).ToString()
                                                            End If

                                                            Dim myRowP2() As DataRow
                                                            myRowP2 = dt2.Select("ProductionPlanProcess = 'P2' AND WorkOrderCode = '" + wocode + "' AND ProdPlanStartDateTime = '" + LastStartDateP2 + " " + LastStartTimeP2 + "'")
                                                            If myRowP2.Length > 0 Then
                                                                myRowP2(0)("Quantity") = NewQty
                                                                myRowP2(0)("FinishDate") = NewFinishDate
                                                                myRowP2(0)("FinishTime") = NewFinishTime
                                                                myRowP2(0)("ProdPlanFinishDateTime") = CDate(NewFinishDate + " " + NewFinishTime)
                                                                myRowP2(0)("TotalTime") = NewTotalTime
                                                            End If
                                                        Else
                                                            If RowProcessP4_P5.Length > 0 Then
                                                                'looping lg untuk hasil split dilakukan split lg jika nabrak dg P4/p5
                                                                For xs_ As Integer = 0 To RowProcessP4_P5.Length - 1
                                                                    If Convert.ToDateTime(RowProcessP4_P5(0)("StartDate").ToString + " " + RowProcessP4_P5(0)("StartTime").ToString) > Convert.ToDateTime(NewStartDate + " " + NewStartTime) AndAlso Convert.ToDateTime(RowProcessP4_P5(0)("StartDate").ToString + " " + RowProcessP4_P5(0)("StartTime").ToString) < Convert.ToDateTime(NewFinishDate + " " + NewFinishTime) Then
                                                                        'MsgBox("Masuk Split")
                                                                        isSplit = True
                                                                        NewFinishDate = RowProcessP4_P5(0)("StartDate").ToString
                                                                        NewFinishTime = RowProcessP4_P5(0)("StartTime").ToString
                                                                        'new total time P2 split
                                                                        Dim to_dateTime As DateTime = Convert.ToDateTime(NewFinishDate + " " + NewFinishTime)
                                                                        Dim from_dateTime As DateTime = Convert.ToDateTime(NewStartDate + " " + NewStartTime)
                                                                        Dim total_Time As Double = (to_dateTime - from_dateTime).TotalSeconds
                                                                        If total_Time >= CInt(foundRowsP2(0)("CycleTime").ToString) Then
                                                                            vshours = (to_dateTime - from_dateTime).Hours
                                                                            vsmunite = (to_dateTime - from_dateTime).Minutes
                                                                            vsseconds = If((to_dateTime - from_dateTime).Seconds >= 60, 60, 0) 'If(dt.Second >= 30, 30, 0)
                                                                            Dim totalhour As String = (IIf(Len(vshours.ToString()) = 1, "0" & vshours.ToString(), vshours.ToString()) + ":" + IIf(Len(vsmunite.ToString()) = 1, "0" & vsmunite.ToString(), vsmunite.ToString()) + ":" + IIf(Len(vsseconds.ToString()) = 1, "0" & vsseconds.ToString(), vsseconds.ToString()))
                                                                            NewTotalTime = totalhour
                                                                            ' convert totalhour to second
                                                                            Dim vTotalTime As Array = totalhour.Split(":")
                                                                            vshours = vTotalTime(0)
                                                                            vsmunite = vTotalTime(1)
                                                                            vsseconds = vTotalTime(2)

                                                                            TS = New TimeSpan(0, vshours, vsmunite, vsseconds)

                                                                            Dim res As Decimal = Convert.ToDouble(TS.TotalSeconds) / Convert.ToInt64(foundRowsP2(xP2)("CycleTime").ToString)

                                                                            NewQty = res * Convert.ToInt64(foundRowsP2(xP2)("Cavity").ToString)

                                                                            'A repeated optimize can revisit an already split P2 row.
                                                                            'Never carry a negative remainder into the next segment.
                                                                            NewQty2 = Math.Max(0D, NewQty2 - NewQty)
                                                                            QtyMergeBawah = NewQty2
                                                                            ' hitung ulang time berdasarkan qty 
                                                                            Dim ReturnCalcutale As String = productionRepo.CalculateTimePPIC("P2", NewQty, CInt(foundRowsP2(xP2)("Cavity").ToString), CInt(foundRowsP2(xP2)("CycleTime").ToString), NewStartDate, NewStartTime, "", "", "", False, "", "")

                                                                            ArrayTotalTime = ReturnCalcutale.Split("|")
                                                                            If ArrayTotalTime.Length > 0 Then
                                                                                NewTotalTime = ArrayTotalTime(0).ToString()
                                                                                NewFinishDate = ArrayTotalTime(1).ToString()
                                                                                NewFinishTime = ArrayTotalTime(2).ToString()
                                                                            End If
                                                                            'insert P2 1 jika startdate sama maka update
                                                                            Dim exists As Boolean = dt2.Select($"ProductionPlanProcess = 'P2' AND WorkOrderCode = '{wocode}' AND ProdPlanStartDateTime ='{NewStartDate + " " + NewStartTime}'").Length > 0
                                                                            If exists Then
                                                                                'update
                                                                                ' hitung ulang time berdasarkan qty 
                                                                                ReturnCalcutale2 = productionRepo.CalculateTimePPIC("P2", NewQty, CInt(foundRowsP2(0)("Cavity").ToString), CInt(foundRowsP2(0)("CycleTime").ToString), NewStartDate, NewStartTime, "", "", "", False, "", "")
                                                                                ArrayTotalTime = ReturnCalcutale2.Split("|")
                                                                                If ArrayTotalTime.Length > 0 Then
                                                                                    NewTotalTime = ArrayTotalTime(0).ToString()
                                                                                    NewFinishDate = ArrayTotalTime(1).ToString()
                                                                                    NewFinishTime = ArrayTotalTime(2).ToString()
                                                                                End If

                                                                                Dim myRowP2() As DataRow
                                                                                myRowP2 = dt2.Select("ProductionPlanProcess = 'P2' AND WorkOrderCode = '" + wocode + "' AND ProdPlanStartDateTime = '" + NewStartDate + " " + NewStartTime + "'")
                                                                                If myRowP2.Length > 0 Then
                                                                                    myRowP2(0)("Quantity") = NewQty
                                                                                    myRowP2(0)("FinishDate") = NewFinishDate
                                                                                    myRowP2(0)("FinishTime") = NewFinishTime
                                                                                    myRowP2(0)("ProdPlanFinishDateTime") = CDate(NewFinishDate + " " + NewFinishTime)
                                                                                    myRowP2(0)("TotalTime") = NewTotalTime
                                                                                End If
                                                                            Else
#Region "insert P2 1"
                                                                                InsertPlanP2(dt2, Rowx, foundRowsP2, xP2, NewQty, NewStartDate, NewStartTime, NewFinishDate, NewFinishTime, NewTotalTime)
#End Region
                                                                            End If
                                                                            NewQty = NewQty2
                                                                            QtyMerge = NewQty
                                                                            LastProces = "P2"
                                                                            'lalu insert P5
                                                                            InsertPlan(dt2, Rowx, RowProcessP4_P5, 0)
                                                                            NewStartDate = RowProcessP4_P5(0)("FinishDate").ToString
                                                                            NewStartTime = RowProcessP4_P5(0)("FinishTime").ToString
                                                                            TempFinishDateP4_P5 = RowProcessP4_P5(0)("FinishDate").ToString
                                                                            TempFinishTimeP4_P5 = RowProcessP4_P5(0)("FinishTime").ToString
                                                                            RowProcessP4_P5(0).Delete()
                                                                            RowProcessP4_P5 = DTP4P5.AsEnumerable().ToArray() 'DTPerMC.Select("ProductionPlanProcess = 'P4' OR ProductionPlanProcess = 'P5' AND MC = '" + mcx_ + "'")

                                                                            ' hitung ulang time berdasarkan qty 
                                                                            ReturnCalcutale2 = productionRepo.CalculateTimePPIC("P2", NewQty2, CInt(foundRowsP2(0)("Cavity").ToString), CInt(foundRowsP2(0)("CycleTime").ToString), NewStartDate, NewStartTime, "", "", "", False, "", "")
                                                                            ArrayTotalTime = ReturnCalcutale2.Split("|")
                                                                            If ArrayTotalTime.Length > 0 Then
                                                                                NewTotalTime = ArrayTotalTime(0).ToString()
                                                                                NewFinishDate = ArrayTotalTime(1).ToString()
                                                                                NewFinishTime = ArrayTotalTime(2).ToString()
                                                                            End If

                                                                            TempStartDateP2 = TempFinishDateP4_P5
                                                                            TempStartTimeP2 = TempFinishTimeP4_P5
                                                                        End If
                                                                    Else

                                                                        'Setelah insert P1, cek dahulu jarak P2 dengan P4/P5
                                                                        If Convert.ToDateTime(RowProcessP4_P5(0)("StartDate").ToString + " " + RowProcessP4_P5(0)("StartTime").ToString) > Convert.ToDateTime(NewStartDate + " " + NewStartTime) Then

                                                                            'cari kondisi untuk merge ke atas, yaitu jika antara finishtime P2 dan starttime P4 ada waktu sisa
                                                                            Dim from_dateTime As DateTime = Convert.ToDateTime(NewFinishDate + " " + NewFinishTime)
                                                                            Dim to_dateTime As DateTime = Convert.ToDateTime(RowProcessP4_P5(0)("StartDate").ToString + " " + RowProcessP4_P5(0)("StartTime").ToString)
                                                                            Dim total_Time As Double = (to_dateTime - from_dateTime).TotalSeconds
                                                                            If total_Time >= CInt(foundRowsP2(0)("CycleTime").ToString) Then
                                                                                vshours = (to_dateTime - from_dateTime).Hours
                                                                                vsmunite = (to_dateTime - from_dateTime).Minutes
                                                                                vsseconds = If((to_dateTime - from_dateTime).Seconds >= 60, 60, 0) 'If(dt.Second >= 30, 30, 0)
                                                                                Dim totalhour As String = (IIf(Len(vshours.ToString()) = 1, "0" & vshours.ToString(), vshours.ToString()) + ":" + IIf(Len(vsmunite.ToString()) = 1, "0" & vsmunite.ToString(), vsmunite.ToString()) + ":" + IIf(Len(vsseconds.ToString()) = 1, "0" & vsseconds.ToString(), vsseconds.ToString()))
                                                                                NewTotalTime = totalhour
                                                                                ' convert totalhour to second
                                                                                Dim vTotalTime As Array = totalhour.Split(":")
                                                                                vshours = vTotalTime(0)
                                                                                vsmunite = vTotalTime(1)
                                                                                vsseconds = vTotalTime(2)

                                                                                TS = New TimeSpan(0, vshours, vsmunite, vsseconds)
                                                                                Dim res As Decimal = Convert.ToDouble(TS.TotalSeconds) / Convert.ToInt64(foundRowsP2(xP2)("CycleTime").ToString)

                                                                                QtyMergeAtas = res * Convert.ToInt64(foundRowsP2(xP2)("Cavity").ToString)
                                                                                ' hitung ulang time berdasarkan qty 
                                                                                ReturnCalcutale2 = productionRepo.CalculateTimePPIC("P2", NewQty2 + QtyMergeAtas, CInt(foundRowsP2(0)("Cavity").ToString), CInt(foundRowsP2(0)("CycleTime").ToString), NewStartDate, NewStartTime, "", "", "", False, "", "")
                                                                                ArrayTotalTime = ReturnCalcutale2.Split("|")
                                                                                If ArrayTotalTime.Length > 0 Then
                                                                                    NewTotalTime = ArrayTotalTime(0).ToString()
                                                                                    NewFinishDate = ArrayTotalTime(1).ToString()
                                                                                    NewFinishTime = ArrayTotalTime(2).ToString()
                                                                                End If
                                                                            End If
                                                                            'insert P2 normal
#Region "insert P2 1"
                                                                            InsertPlanP2(dt2, Rowx, foundRowsP2, xP2, NewQty + QtyMergeAtas, NewStartDate, NewStartTime, NewFinishDate, NewFinishTime, NewTotalTime)
#End Region
                                                                            LastStartDateP2 = NewStartDate
                                                                            LastStartTimeP2 = NewStartTime

                                                                            'insert P5 normal
                                                                            InsertPlan(dt2, Rowx, RowProcessP4_P5, 0)
                                                                            NewStartDate = RowProcessP4_P5(0)("FinishDate").ToString
                                                                            NewStartTime = RowProcessP4_P5(0)("FinishTime").ToString
                                                                            TempFinishDateP4_P5 = RowProcessP4_P5(0)("FinishDate").ToString
                                                                            TempFinishTimeP4_P5 = RowProcessP4_P5(0)("FinishTime").ToString
                                                                            RowProcessP4_P5(0).Delete()
                                                                            RowProcessP4_P5 = DTP4P5.AsEnumerable().ToArray() 'DTPerMC.Select("ProductionPlanProcess = 'P4' OR ProductionPlanProcess = 'P5' AND MC = '" + mcx_ + "'")
                                                                        Else
                                                                            'jika tidak ada yg nabrak maka insert dt normal
                                                                            'cari P4/P5, jika waktu lebih dahulu P4/P4 maka insert P4/P5 first
                                                                            InsertPlan(dt2, Rowx, RowProcessP4_P5, 0)
                                                                            NewStartDate = RowProcessP4_P5(0)("FinishDate").ToString
                                                                            NewStartTime = RowProcessP4_P5(0)("FinishTime").ToString
                                                                            TempFinishDateP4_P5 = RowProcessP4_P5(0)("FinishDate").ToString
                                                                            TempFinishTimeP4_P5 = RowProcessP4_P5(0)("FinishTime").ToString
                                                                            RowProcessP4_P5(0).Delete()
                                                                            RowProcessP4_P5 = DTP4P5.AsEnumerable().ToArray() 'DTPerMC.Select("ProductionPlanProcess = 'P4' OR ProductionPlanProcess = 'P5' AND MC = '" + mcx_ + "'")

#Region "insert P2"
                                                                            'insert P2 new
                                                                            Rowx = dt2.NewRow

                                                                            ' Extract the cell value by column name or index
                                                                            If Not String.IsNullOrWhiteSpace(foundRowsP2(xP2)("Pk_TrProductionPlan").ToString) Then
                                                                                Rowx(0) = Convert.ToInt64(foundRowsP2(xP2)("Pk_TrProductionPlan").ToString)
                                                                            End If
                                                                            Rowx(1) = foundRowsP2(xP2)("ProductionPlanCode").ToString
                                                                            Rowx(2) = foundRowsP2(xP2)("ProductionPlanProcess").ToString
                                                                            Rowx(3) = foundRowsP2(xP2)("SalesOrderCode").ToString
                                                                            Rowx(4) = foundRowsP2(xP2)("Customer").ToString
                                                                            Rowx(5) = foundRowsP2(xP2)("ItemCode").ToString
                                                                            Rowx(6) = foundRowsP2(xP2)("ItemName").ToString
                                                                            Rowx(7) = foundRowsP2(xP2)("MaterialCode").ToString
                                                                            Rowx(8) = foundRowsP2(xP2)("MaterialName").ToString
                                                                            Rowx(9) = foundRowsP2(xP2)("Grade").ToString
                                                                            Rowx(10) = Math.Floor(NewQty)
                                                                            Rowx(11) = foundRowsP2(xP2)("Unit").ToString

                                                                            Rowx(12) = foundRowsP2(xP2)("ToolingMale").ToString
                                                                            Rowx(13) = foundRowsP2(xP2)("ToolingFemale").ToString
                                                                            Rowx(14) = foundRowsP2(xP2)("ChamberCode").ToString
                                                                            Rowx(15) = foundRowsP2(xP2)("MC").ToString

                                                                            Rowx(16) = foundRowsP2(xP2)("Cavity").ToString
                                                                            Rowx(17) = foundRowsP2(xP2)("CycleTime").ToString
                                                                            Rowx(18) = CDate(NewStartDate + " " + NewStartTime)
                                                                            Rowx(19) = NewStartDate
                                                                            Rowx(20) = NewStartTime

                                                                            Rowx(21) = CDate(NewFinishDate + " " + NewFinishTime)
                                                                            Rowx(22) = NewFinishDate
                                                                            Rowx(23) = NewFinishTime
                                                                            Rowx(24) = NewTotalTime
                                                                            Rowx(25) = foundRowsP2(xP2)("DeliveryDate").ToString

                                                                            Rowx(26) = foundRowsP2(xP2)("Remarks").ToString

                                                                            Rowx(27) = foundRowsP2(xP2)("StockSO").ToString
                                                                            Rowx(28) = foundRowsP2(xP2)("StockWH").ToString
                                                                            Rowx(29) = foundRowsP2(xP2)("StockWP").ToString

                                                                            Rowx(30) = Convert.ToInt64(foundRowsP2(xP2)("RowNumber").ToString)
                                                                            Rowx(31) = foundRowsP2(xP2)("WorkOrderCode").ToString
                                                                            Rowx(32) = foundRowsP2(xP2)("Fk_MsMaleTooling").ToString
                                                                            Rowx(33) = foundRowsP2(xP2)("Fk_MsFemaleTooling").ToString
                                                                            Rowx(34) = foundRowsP2(xP2)("Fk_MsSteamChamber").ToString

                                                                            dt2.Rows.Add(Rowx)

                                                                            TempStartDateP2 = NewFinishDate
                                                                            TempStartTimeP2 = NewFinishTime
#End Region
                                                                        End If

                                                                    End If

                                                                    If isSplit Then
                                                                        'insert P2 new
                                                                        InsertPlanP2(dt2, Rowx, foundRowsP2, xP2, NewQty, TempStartDateP2, TempStartTimeP2, NewFinishDate, NewFinishTime, NewTotalTime)

                                                                        LastStartDateP2 = NewStartDate
                                                                        LastStartTimeP2 = NewStartTime
                                                                        TempStartDateP2 = NewFinishDate
                                                                        TempStartTimeP2 = NewFinishTime
                                                                        isSplit = False

                                                                    End If

                                                                Next
                                                            Else
                                                                'perlu kasih kondisi lg
                                                                If QtyMergeAtas > 0 Then
                                                                    'Minute changes can make the available slot smaller than the
                                                                    'quantity calculated by the previous optimize. Clamp the
                                                                    'remainder so a second optimize cannot produce minus quantity.
                                                                    NewQty = Math.Max(0D, NewQty - QtyMergeAtas)
                                                                    ' disini update qty merge
                                                                    ' hitung ulang time berdasarkan qty 
                                                                    ReturnCalcutale2 = productionRepo.CalculateTimePPIC("P2", NewQty, CInt(foundRowsP2(0)("Cavity").ToString), CInt(foundRowsP2(0)("CycleTime").ToString), LastStartDateP2, LastStartTimeP2, "", "", "", False, "", "")
                                                                    ArrayTotalTime = ReturnCalcutale2.Split("|")
                                                                    If ArrayTotalTime.Length > 0 Then
                                                                        NewTotalTime = ArrayTotalTime(0).ToString()
                                                                        NewFinishDate = ArrayTotalTime(1).ToString()
                                                                        NewFinishTime = ArrayTotalTime(2).ToString()
                                                                    End If

                                                                    Dim myRowP2() As DataRow
                                                                    myRowP2 = dt2.Select("ProductionPlanProcess = 'P2' AND WorkOrderCode = '" + wocode + "' AND ProdPlanStartDateTime = '" + NewStartDate + " " + NewStartTime + "'")
                                                                    If myRowP2.Length > 0 Then
                                                                        myRowP2(0)("Quantity") = NewQty
                                                                        myRowP2(0)("FinishDate") = NewFinishDate
                                                                        myRowP2(0)("FinishTime") = NewFinishTime
                                                                        myRowP2(0)("ProdPlanFinishDateTime") = CDate(NewFinishDate + " " + NewFinishTime)
                                                                        myRowP2(0)("TotalTime") = NewTotalTime
                                                                    End If
                                                                End If
#Region "insert P2"
                                                                InsertPlanP2(dt2, Rowx, foundRowsP2, xP2, NewQty, NewStartDate, NewStartTime, NewFinishDate, NewFinishTime, NewTotalTime)
#End Region

                                                                TempStartDateP2 = NewFinishDate
                                                                TempStartTimeP2 = NewFinishTime
                                                            End If
                                                        End If
                                                    Next
                                                End If

                                            End If
                                            NewQty = 0
                                        Next
                                    Else
                                        'jika tidak ada P4/P5 insert normal
                                        If foundRowsP2.Length > 0 Then
                                            Dim x As Int32 = 0
                                            For xP2 As Integer = 0 To foundRowsP2.Length - 1
                                                x = x + 1
                                                qty = CDec(foundRowsP2(xP2)("Quantity").ToString)
                                                NewQty = NewQty + qty

                                                ' hitung ulang time berdasarkan qty 
                                                ReturnCalcutale2 = productionRepo.CalculateTimePPIC("P2", NewQty, CInt(foundRowsP2(0)("Cavity").ToString), CInt(foundRowsP2(0)("CycleTime").ToString), TempStartDateP2, TempStartTimeP2, "", "", "", False, "", "")
                                                ArrayTotalTime = ReturnCalcutale2.Split("|")
                                                If ArrayTotalTime.Length > 0 Then
                                                    NewTotalTime = ArrayTotalTime(0).ToString()
                                                    NewFinishDate = ArrayTotalTime(1).ToString()
                                                    NewFinishTime = ArrayTotalTime(2).ToString()
                                                End If

                                                If x = foundRowsP2.Length Then

#Region "insert P2"
                                                    InsertPlanP2(dt2, Rowx, foundRowsP2, xP2, NewQty, TempStartDateP2, TempStartTimeP2, NewFinishDate, NewFinishTime, NewTotalTime)
#End Region
                                                End If

                                            Next
                                        End If
                                        NewQty = 0
                                    End If
                                    TempStartDateP3 = NewFinishDate
                                    TempStartTimeP3 = NewFinishTime
                                    isP3 = True
                                End If
                                If isP3 Then
                                    ' 1. Define your filter criteria
                                    'filter P3 dan WO
                                    Dim filterExpression3 As String = "ProductionPlanProcess = 'P3' AND WorkOrderCode = '" + wocode + "'"
                                    Dim foundRows3() As DataRow = DTPerMC.Select(filterExpression3)
                                    NewStartDate = TempStartDateP3
                                    NewStartTime = TempStartTimeP3
                                    NewTotalTime = foundRows3(0)("TotalTime").ToString
                                    'Jika time dari P4/P5 lebih kecil dari P3 maka insert P4/P5 dahulu
                                    If RowProcessP4_P5.Length > 0 Then
                                        For x_ As Integer = 0 To RowProcessP4_P5.Length - 1
                                            If Convert.ToDateTime(RowProcessP4_P5(0)("StartDate").ToString + " " + RowProcessP4_P5(0)("StartTime").ToString) <= Convert.ToDateTime(NewStartDate + " " + NewStartTime) Then
                                                InsertPlan(dt2, Rowx, RowProcessP4_P5, 0)
                                                'set start time for P1
                                                NewStartDate = RowProcessP4_P5(0)("FinishDate").ToString
                                                NewStartTime = RowProcessP4_P5(0)("FinishTime").ToString

                                                RowProcessP4_P5(x_).Delete()
                                                RowProcessP4_P5 = DTP4P5.AsEnumerable().ToArray() 'DTPerMC.Select("ProductionPlanProcess = 'P4' OR ProductionPlanProcess = 'P5' AND MC = '" + mcx_ + "'")

                                            End If
                                        Next
                                    End If

                                    'hitung 30 menit u/ p3, ambil total time yg sudah ada didata
                                    Dim ReturnCalcutale As String = productionRepo.CalculateTimePPIC("P3", 0, 0, 0, NewStartDate, NewStartTime, "", "", "", True, NewTotalTime, "TotalTime")

                                    ArrayTotalTime = ReturnCalcutale.Split("|")
                                    If ArrayTotalTime.Length > 0 Then
                                        NewFinishDate = ArrayTotalTime(1).ToString()
                                        NewFinishTime = ArrayTotalTime(2).ToString()
                                    End If

                                    TempStartDateP1 = NewFinishDate
                                    TempStartTimeP1 = NewFinishTime
#Region "insert P3"
                                    Rowx = dt2.NewRow
                                    ' Extract the cell value by column name or index
                                    If Not String.IsNullOrWhiteSpace(foundRows3(0)("Pk_TrProductionPlan").ToString) Then
                                        Rowx(0) = Convert.ToInt64(foundRows3(0)("Pk_TrProductionPlan").ToString)
                                    End If
                                    Rowx(1) = foundRows3(0)("ProductionPlanCode").ToString
                                    Rowx(2) = foundRows3(0)("ProductionPlanProcess").ToString
                                    Rowx(3) = foundRows3(0)("SalesOrderCode").ToString
                                    Rowx(4) = foundRows3(0)("Customer").ToString
                                    Rowx(5) = foundRows3(0)("ItemCode").ToString
                                    Rowx(6) = foundRows3(0)("ItemName").ToString
                                    Rowx(7) = foundRows3(0)("MaterialCode").ToString
                                    Rowx(8) = foundRows3(0)("MaterialName").ToString
                                    Rowx(9) = foundRows3(0)("Grade").ToString
                                    Rowx(10) = foundRows3(0)("Quantity").ToString
                                    Rowx(11) = foundRows3(0)("Unit").ToString

                                    Rowx(12) = foundRows3(0)("ToolingMale").ToString
                                    Rowx(13) = foundRows3(0)("ToolingFemale").ToString
                                    Rowx(14) = foundRows3(0)("ChamberCode").ToString
                                    Rowx(15) = foundRows3(0)("MC").ToString

                                    Rowx(16) = foundRows3(0)("Cavity").ToString
                                    Rowx(17) = foundRows3(0)("CycleTime").ToString
                                    Rowx(18) = CDate(NewStartDate + " " + NewStartTime)
                                    Rowx(19) = NewStartDate
                                    Rowx(20) = NewStartTime

                                    Rowx(21) = CDate(NewFinishDate + " " + NewFinishTime)
                                    Rowx(22) = NewFinishDate
                                    Rowx(23) = NewFinishTime
                                    Rowx(24) = NewTotalTime
                                    Rowx(25) = foundRows3(0)("DeliveryDate").ToString

                                    Rowx(26) = foundRows3(0)("Remarks").ToString

                                    Rowx(27) = foundRows3(0)("StockSO").ToString
                                    Rowx(28) = foundRows3(0)("StockWH").ToString
                                    Rowx(29) = foundRows3(0)("StockWP").ToString

                                    Rowx(30) = Convert.ToInt64(foundRows3(0)("RowNumber").ToString)
                                    Rowx(31) = foundRows3(0)("WorkOrderCode").ToString
                                    Rowx(32) = foundRows3(0)("Fk_MsMaleTooling").ToString
                                    Rowx(33) = foundRows3(0)("Fk_MsFemaleTooling").ToString
                                    Rowx(34) = foundRows3(0)("Fk_MsSteamChamber").ToString

                                    dt2.Rows.Add(Rowx)
#End Region

                                    isP3 = False
                                End If
                            Next
                            QtyMerge = 0
                            QtyMergeMinus = 0
                            QtyMergeAtas = 0
                            QtyMergeBawah = 0
                            NewQty2 = 0
                            qty = 0
                            updStartDateP4 = ""
                            updStartTimeP4 = ""
                            TempStartDateP1 = ""
                            TempStartTimeP1 = ""
                            isP4_5 = False
                        Else
                            'insert P4
                            If RowProcessP4_P5.Length > 0 Then
                                InsertPlan(dt2, Rowx, RowProcessP4_P5, 0)
                                RowProcessP4_P5(0).Delete()
                                RowProcessP4_P5 = DTP4P5.AsEnumerable().ToArray() 'DTPerMC.Select("ProductionPlanProcess = 'P4' OR ProductionPlanProcess = 'P5' AND MC = '" + mcx_ + "'")
                            End If
                        End If

                    End If

                    DTPerMC.Rows.Clear()
                Next
            End If

            ViewState("dt") = dt2
            ViewState("dtGrid") = dt2

            gvData.DataSource = dt2
            gvData.DataBind()

            RefreshTemp()

        Catch ex As Exception
            ApplicationLogger.Error("Optimize()", ex.Message)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub ddlProduct_OnSelectedIndexChanged(sender As Object, e As EventArgs)
        Try
            Dim gvRow As GridViewRow = CType(CType(sender, Control).Parent.Parent,
                                       GridViewRow)
            Session("rowIndex") = gvRow.RowIndex
            Dim rowIndex As Integer = Integer.Parse(Session("rowIndex"))
            Dim ddlProduct As DropDownList = DirectCast(gvData.Rows(rowIndex).FindControl("ddlProduct"), DropDownList)
            'if change then select material code
            Dim materialSearchModel As New MsMaterialSearchCriteriaModel
            With materialSearchModel
                '.Pk_MsMaterial = 0
                .ItemParentCode = ddlProduct.SelectedValue
                .SearchTerm = ""
                .SortOrder = "ASC"
                .CurrentPage = 1
                .SortColumn = "MaterialCode"
            End With

            Dim errMsg As String = ""
            Dim materialRepo As New MaterialRepository
            Dim materialList As List(Of Ms_Material) = materialRepo.GetMaterialPopUpList(materialSearchModel, errMsg)
            If (errMsg = String.Empty) Then
                Dim ddlMaterial As DropDownList = DirectCast(gvData.Rows(rowIndex).FindControl("ddlMaterial"), DropDownList)
                ddlMaterial.DataSource = materialList
                ddlMaterial.DataValueField = "MaterialCode"
                ddlMaterial.DataTextField = "MaterialName"
                ddlMaterial.DataBind()
            Else
                Throw New Exception(errMsg)
            End If
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "callCSSCombobox()", True)
            updatePanelgv.Update()
        Catch ex As Exception
            ApplicationLogger.Error("ddlProduct_OnSelectedIndexChanged", ex.Message)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

End Class
