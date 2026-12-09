Imports System.Data.SqlClient
Imports System.Globalization
Imports System.Text
Imports Dapper

Public Class ProductionPlanRepository
    Inherits MaxfosContext

    Public Function GetProductionPlan(searchCriteria As ProductionPlanSearchCriteria, ByRef errorMsg As String) _
        As List(Of ProductionPlanModel)
        Try
            Dim filter As String = searchCriteria.GetXmlFilter()

            'Dim query As String = "ProductionPlan_RetrieveAll"
            Dim query As String = "ProductionPlan_RetrieveAll_WithTemp"
            Dim param As New DynamicParameters
            param.Add("@SearchTerm", filter)
            param.Add("@currentPage", searchCriteria.CurrentPage)
            param.Add("@sortColumn", searchCriteria.SortColumn)
            param.Add("@sortOrder", searchCriteria.SortOrder)
            param.Add("@creatorUserId", searchCriteria.FkCreatorUserId)

            Using db As IDbConnection = Connection
                Return db.Query(Of ProductionPlanModel)(query, param, commandType:=CommandType.StoredProcedure)
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("GetProductionPlan", ex)
            Return New List(Of ProductionPlanModel)
        End Try
    End Function
    Public Function GetProductionPlanToDays(searchCriteria As ProductionPlanSearchCriteria, ByRef errorMsg As String) _
        As List(Of ProductionPlanModel)
        Try
            Dim filter As String = searchCriteria.GetXmlFilter()

            'Dim query As String = "ProductionPlan_RetrieveAll"
            Dim query As String = "ProductionPlan_RetrieveAll_WithToDays"
            Dim param As New DynamicParameters
            param.Add("@SearchTerm", filter)
            param.Add("@currentPage", searchCriteria.CurrentPage)
            param.Add("@sortColumn", searchCriteria.SortColumn)
            param.Add("@sortOrder", searchCriteria.SortOrder)
            param.Add("@creatorUserId", searchCriteria.FkCreatorUserId)

            Using db As IDbConnection = Connection
                Return db.Query(Of ProductionPlanModel)(query, param, commandType:=CommandType.StoredProcedure)
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("GetProductionPlanToDays", ex)
            Return New List(Of ProductionPlanModel)
        End Try
    End Function

    Public Shared Sub UpdateProductionPlanCounter(plantName As String)
        Try
            Dim sqlQuery As String

            If plantName = "Bitung" Then
                sqlQuery =
                    "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Production Plan' and Fk_Plant = 1 "
            ElseIf plantName = "Karawang" Then
                sqlQuery =
                    "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Production Plan' and Fk_Plant = 2 "
            End If

            Using db As IDbConnection = Connection
                db.Execute(sqlQuery)
            End Using
        Catch ex As Exception
            ApplicationLogger.Error("UpdateProductionPlanCounter", ex)
        End Try
    End Sub

    Public Shared Sub UpdateWorkingOrderCounter(plantName As String)
        Try
            Dim sqlQuery As String

            If plantName = "Bitung" Then
                sqlQuery = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Work Order' and Fk_Plant = 1 "
            ElseIf plantName = "Karawang" Then
                sqlQuery = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Work Order' and Fk_Plant = 2 "
            End If

            Using db As IDbConnection = Connection
                db.Execute(sqlQuery)
            End Using
        Catch ex As Exception
            ApplicationLogger.Error("UpdateProductionPlanCounter", ex)
        End Try
    End Sub

    Public Function RetrieveSalesOrderAll(searchCriteria As SoPpicSearchCriteria, ByRef strErrorMessage As String) _
        As List(Of SalesOrderPPICModelGV)
        Try
            'Dim query As String = "SalesOrderPPICPopUpAll_RetrieveAll"
            Dim query As String = "SalesOrderPPICPopUpAll_RetrieveAll_V2"

            Dim param As New DynamicParameters

            param.Add("@sortColumn", searchCriteria.SortColumn)
            param.Add("@sortOrder", searchCriteria.SortOrder)
            param.Add("@SearchValue", searchCriteria.SearchValue)

            Using db As IDbConnection = Connection
                Return db.Query(Of SalesOrderPPICModelGV)(query, param, commandType:=CommandType.StoredProcedure)
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("RetrieveSalesOrderAll", ex)
            Return New List(Of SalesOrderPPICModelGV)
        End Try
    End Function

    Public Function RetrieveItemBySO(searchCriteria As SoItemSearchCriteria, ByRef strErrorMessage As String) _
        As List(Of SalesOrderPPICModelGV)
        Try
            Dim query As String = "SalesOrderByItem"

            Dim param As New DynamicParameters

            param.Add("@SOCode", searchCriteria.SOCode)
            param.Add("@sortColumn", searchCriteria.SortColumn)
            param.Add("@sortOrder", searchCriteria.SortOrder)
            param.Add("@SearchValue", searchCriteria.SearchValue)

            Using db As IDbConnection = Connection
                Return db.Query(Of SalesOrderPPICModelGV)(query, param, commandType:=CommandType.StoredProcedure)
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("RetrieveItemBySO", ex)
            Return New List(Of SalesOrderPPICModelGV)
        End Try
    End Function
    Public Function GetSODetail(SOCode As String, ByRef strErrorMessage As String) _
        As List(Of SalesOrderDetailGV)
        Try
            'Dim query As String = "SalesOrderPPICPopUpAll_RetrieveAll"
            Dim query As String = "GetDetailSO"

            Dim param As New DynamicParameters

            param.Add("@SalesOrderCode", SOCode)


            Using db As IDbConnection = Connection
                Return db.Query(Of SalesOrderDetailGV)(query, param, commandType:=CommandType.StoredProcedure)
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("RetrieveSalesOrderAll", ex)
            Return New List(Of SalesOrderDetailGV)
        End Try
    End Function
    Public Function RetrieveSalesOrderBySO(searchCriteria As SoPpicSearchCriteria, ByRef strErrorMessage As String) _
        As List(Of SalesOrderPPICModelGV)
        Try
            Dim query As String = "SalesOrderPPICPopUpAll_RetrieveAll"


            Dim param As New DynamicParameters

            param.Add("@sortColumn", searchCriteria.SortColumn)
            param.Add("@sortOrder", searchCriteria.SortOrder)
            param.Add("@SearchValue", searchCriteria.SearchValue)

            Using db As IDbConnection = Connection
                Return db.Query(Of SalesOrderPPICModelGV)(query, param, commandType:=CommandType.StoredProcedure)
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("RetrieveSalesOrderAll", ex)
            Return New List(Of SalesOrderPPICModelGV)
        End Try
    End Function

    Public Shared Function CheckConflicted(trProdPlan As TrProductionPlan, ByRef strErrorMessage As String) As Integer
        Try
            Dim query As String = "ProductionPlan_CheckConflicted"
            Dim param As New DynamicParameters

            param.Add("@ProdPlanStartDateTime", trProdPlan.ProdPlanStartDateTime)
            param.Add("@ProdPlanFinishDateTime", trProdPlan.ProdPlanFinishDateTime)
            param.Add("@Process", trProdPlan.ProductionPlanProcess)
            param.Add("@Machine", trProdPlan.Fk_MsMachine)
            param.Add("@PK", trProdPlan.Pk_TrProductionPlan)

            Using db As IDbConnection = Connection
                Return db.ExecuteScalar(query, param, commandType:=CommandType.StoredProcedure)
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("CheckConflicted", ex)
            Return -1
        End Try
    End Function
    Public Shared Function CheckProdPlan(trProdPlan As TrProductionPlan, ByRef strErrorMessage As String) As Integer
        Try
            Dim query As String = "CheckProdPlan"
            Dim param As New DynamicParameters

            param.Add("@ProductionPlanProcess", trProdPlan.ProductionPlanProcess)
            param.Add("@Fk_TrSalesOrder", trProdPlan.Fk_TrSalesOrder)
            param.Add("@Fk_MsItem", trProdPlan.Fk_MsItem)


            Using db As IDbConnection = Connection
                Return db.ExecuteScalar(query, param, commandType:=CommandType.StoredProcedure)
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("CheckConflicted", ex)
            Return -1
        End Try
    End Function

    Public Shared Function CreateProductionPlan(trProdPlan As TrProductionPlan, ByRef strErrorMessage As String) _
        As Boolean
        Try
            Dim query As String = "ProductionPlan_Insert"
            Dim param As New DynamicParameters

            param.Add("@Pk", trProdPlan.Pk_TrProductionPlan)
            param.Add("@ProductionPlanCode", trProdPlan.ProductionPlanCode)
            param.Add("@ProductionPlanDate", trProdPlan.ProductionPlanDate)
            param.Add("@Plant", trProdPlan.Fk_MsPlant)
            param.Add("@ProductionPlanType", trProdPlan.ProductionPlanType)
            param.Add("@ProductionPlanProcess", trProdPlan.ProductionPlanProcess)
            param.Add("@SalesOrder", trProdPlan.Fk_TrSalesOrder)
            param.Add("@WorkOrderCode", trProdPlan.WorkOrderCode)
            param.Add("@Customer", trProdPlan.Fk_MsCustomer)
            param.Add("@Item", trProdPlan.Fk_MsItem)
            param.Add("@Material", trProdPlan.Fk_MsMaterial)
            param.Add("@Stock", trProdPlan.Stock)
            param.Add("@Quantity", trProdPlan.Quantity)
            param.Add("@UomQuantity", trProdPlan.Fk_UomQuantity)
            param.Add("@MaleTooling", trProdPlan.Fk_MsMaleTooling)
            param.Add("@FemaleTooling", trProdPlan.Fk_MsFemaleTooling)
            param.Add("@SteamChamber", trProdPlan.Fk_MsSteamChamber)
            param.Add("@Machine", trProdPlan.Fk_MsMachine)
            param.Add("@Cavity", trProdPlan.Cavity)
            param.Add("@CycleTime", trProdPlan.CycleTime)
            param.Add("@ProdPlanStartDateTime", trProdPlan.ProdPlanStartDateTime)
            param.Add("@ProdPlanFinishDateTime", trProdPlan.ProdPlanFinishDateTime)
            param.Add("@TotalTime", trProdPlan.TotalTime)
            param.Add("@DeliveryDate", trProdPlan.DeliveryDate)
            param.Add("@Remarks", trProdPlan.Remarks)
            param.Add("@IsDeleted", trProdPlan.isDeleted)
            param.Add("@PIC", trProdPlan.Fk_CreatorUser)
            param.Add("@StockWH", trProdPlan.StockWH)
            param.Add("@StockWP", trProdPlan.StockWP)
            param.Add("@StockSO", trProdPlan.StockSO)


            Using db As IDbConnection = Connection
                Return db.ExecuteScalar(query, param, commandType:=CommandType.StoredProcedure)
            End Using

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message & "<br/>" & ex.StackTrace
            ApplicationLogger.Error("CreateProductionPlan", ex)
            Return False
        End Try
    End Function

    Public Shared Function CreateTrProductionPlan(ByRef strErrorMessage As String) _
        As Boolean
        Try
            Dim query As String = "Insert_ProductionPlan"
            Dim param As New DynamicParameters


            Using db As IDbConnection = Connection
                Return db.ExecuteScalar(query, param, commandType:=CommandType.StoredProcedure)
            End Using

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message & "<br/>" & ex.StackTrace
            ApplicationLogger.Error("CreateProductionPlan", ex)
            Return False
        End Try
    End Function

    Public Function GetProductionPlanModelById(pkId As Long) As ProductionPlanModel
        Try
            Dim query As String = "ProductionPlan_RetrieveByPk"
            Dim param As New DynamicParameters
            param.Add("@Pk", pkId)

            Using db As IDbConnection = Connection
                Return db.Query(Of ProductionPlanModel)(query, param, commandType:=CommandType.StoredProcedure)
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("GetProductionPlanById", ex)
            Return New ProductionPlanModel
        End Try
    End Function

    Public Function GetProductionPlanById(pkId As Long) As TrProductionPlan
        Try
            Dim query As String = "SELECT * FROM Tr_ProductionPlan WHERE Pk_TrProductionPlan = @PkId"

            Dim param As New DynamicParameters
            param.Add("@PkId", pkId, "@PlanCode")

            Using db As IDbConnection = Connection
                Return db.Query(Of TrProductionPlan)(query, param, commandType:=CommandType.Text)
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("GetProductionPlanById", ex)
            Return New TrProductionPlan()
        End Try
    End Function
    Public Function GetTempProductionPlanById(pkId As Long) As TrProductionPlan
        Try
            Dim query As String = "SELECT * FROM Temp_ProductionPlan WHERE Pk_TrProductionPlan = @PkId"

            Dim param As New DynamicParameters
            param.Add("@PkId", pkId, "@PlanCode")

            Using db As IDbConnection = Connection
                Return db.Query(Of TrProductionPlan)(query, param, commandType:=CommandType.Text)
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("GetProductionPlanById", ex)
            Return New TrProductionPlan()
        End Try
    End Function
    Public Function GetProductionCount(pkId As Long, PlanCode As String) As String
        Try

            'Dim query As String = "SELECT * FROM Tr_ProductionPlan WHERE Pk_TrProductionPlan = @PkId"
            Dim query As String = "CheckTR_Or_Temp"
            Dim param As New DynamicParameters
            param.Add("@PkId", pkId)
            param.Add("@PlanCode", PlanCode)

            Using db As IDbConnection = Connection
                Return db.ExecuteScalar(query, param, commandType:=CommandType.StoredProcedure)
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("GetProductionPlanById", ex)
            Return -1
        End Try
    End Function
    Public Function GetItemBySO(SoCode As String) As String
        Try
            Dim query As String = "GetItemBySOCode"
            Dim param As New DynamicParameters

            param.Add("@SoCode", SoCode)

            Using db As IDbConnection = Connection
                Return db.ExecuteScalar(query, param, commandType:=CommandType.StoredProcedure)
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("Get Stock SO", ex)
            Return -1
        End Try
    End Function
    Public Function GetQtySO(CodeItem As String, SoCode As String) As Long
        Try
            Dim query As String = "GetStockSO"
            Dim param As New DynamicParameters

            param.Add("@CodeItem", CodeItem)
            param.Add("@SOCode", SoCode)

            Using db As IDbConnection = Connection
                Return db.ExecuteScalar(query, param, commandType:=CommandType.StoredProcedure)
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("Get Stock SO", ex)
            Return -1
        End Try
    End Function
    Public Function GetQtyWP(CodeItem As String) As Long
        Try
            Dim query As String = "GetStockWP"
            Dim param As New DynamicParameters

            param.Add("@CodeItem", CodeItem)

            Using db As IDbConnection = Connection
                Return db.ExecuteScalar(query, param, commandType:=CommandType.StoredProcedure)
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("Get Stock WP", ex)
            Return -1
        End Try
    End Function

    Public Function GetQtyWH(CodeItem As String) As Long
        Try
            Dim query As String = "GetStockGudang"
            Dim param As New DynamicParameters

            param.Add("@CodeItem", CodeItem)

            Using db As IDbConnection = Connection
                Return db.ExecuteScalar(query, param, commandType:=CommandType.StoredProcedure)
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("Get Stock WH", ex)
            Return -1
        End Try
    End Function

    Public Shared Function UpdateProductionPlan(trProdPlan As TrProductionPlan, ByRef strErrorMessage As String) _
        As Boolean
        Try
            'Dim query As String = "ProductionPlan_Edit"
            Dim query As String = "ProductionPlan_Edit"
            Dim param As New DynamicParameters

            param.Add("@Pk", trProdPlan.Pk_TrProductionPlan)
            'param.Add("@ProductionPlanProcess", trProdPlan.ProductionPlanProcess)
            'param.Add("@SalesOrder", trProdPlan.Fk_TrSalesOrder)
            'param.Add("@Customer", trProdPlan.Fk_MsCustomer)
            'param.Add("@Item", trProdPlan.Fk_MsItem)
            'param.Add("@Material", trProdPlan.Fk_MsMaterial)
            'param.Add("@Stock", trProdPlan.Stock)
            param.Add("@Quantity", trProdPlan.Quantity)
            'param.Add("@UomQuantity", trProdPlan.Fk_UomQuantity)
            param.Add("@MaleTooling", trProdPlan.Fk_MsMaleTooling)
            param.Add("@FemaleTooling", trProdPlan.Fk_MsFemaleTooling)
            param.Add("@SteamChamber", trProdPlan.Fk_MsSteamChamber)
            'param.Add("@Machine", trProdPlan.Fk_MsMachine)
            'param.Add("@Cavity", trProdPlan.Cavity)
            param.Add("@CycleTime", trProdPlan.CycleTime)
            param.Add("@ProdPlanStartDateTime", trProdPlan.ProdPlanStartDateTime)
            param.Add("@ProdPlanFinishDateTime", trProdPlan.ProdPlanFinishDateTime)
            param.Add("@TotalTime", trProdPlan.TotalTime)
            param.Add("@DeliveryDate", trProdPlan.DeliveryDate)
            param.Add("@Remarks", trProdPlan.Remarks)
            param.Add("@PIC", trProdPlan.Fk_EditorUser)

            Using db As IDbConnection = Connection
                Return db.ExecuteScalar(query, param, commandType:=CommandType.StoredProcedure)
            End Using

            Return True
        Catch ex As Exception
            ApplicationLogger.Error("UpdateProductionPlan", ex)
            strErrorMessage = ex.Message
            Return False
        End Try
    End Function

    Public Shared Function UpdateProductionPlanV2(trProdPlan As TrProductionPlan, ByRef Flag As Integer, ByRef strErrorMessage As String) _
        As Boolean
        Try
            'Dim query As String = "ProductionPlan_Edit"
            Dim query As String

            If Flag = 1 Then
                query = "ProductionPlan_Edit_Tr"
            Else
                query = "ProductionPlan_Edit_Temp"
            End If

            Dim param As New DynamicParameters

            param.Add("@Pk", trProdPlan.Pk_TrProductionPlan)
            'param.Add("@ProductionPlanProcess", trProdPlan.ProductionPlanProcess)
            'param.Add("@SalesOrder", trProdPlan.Fk_TrSalesOrder)
            'param.Add("@Customer", trProdPlan.Fk_MsCustomer)
            'param.Add("@Item", trProdPlan.Fk_MsItem)
            'param.Add("@Material", trProdPlan.Fk_MsMaterial)
            'param.Add("@Stock", trProdPlan.Stock)
            param.Add("@Quantity", trProdPlan.Quantity)
            'param.Add("@UomQuantity", trProdPlan.Fk_UomQuantity)
            'param.Add("@MaleTooling", trProdPlan.Fk_MsMaleTooling)
            'param.Add("@FemaleTooling", trProdPlan.Fk_MsFemaleTooling)
            'param.Add("@SteamChamber", trProdPlan.Fk_MsSteamChamber)
            'param.Add("@Machine", trProdPlan.Fk_MsMachine)
            'param.Add("@Cavity", trProdPlan.Cavity)
            'param.Add("@CycleTime", trProdPlan.CycleTime)
            param.Add("@ProdPlanStartDateTime", trProdPlan.ProdPlanStartDateTime)
            param.Add("@ProdPlanFinishDateTime", trProdPlan.ProdPlanFinishDateTime)
            param.Add("@TotalTime", trProdPlan.TotalTime)
            param.Add("@DeliveryDate", trProdPlan.DeliveryDate)
            param.Add("@Remarks", trProdPlan.Remarks)
            param.Add("@PIC", trProdPlan.Fk_EditorUser)

            Using db As IDbConnection = Connection
                Return db.ExecuteScalar(query, param, commandType:=CommandType.StoredProcedure)
            End Using

            Return True
        Catch ex As Exception
            ApplicationLogger.Error("UpdateProductionPlan", ex)
            strErrorMessage = ex.Message
            Return False
        End Try
    End Function

    Public Function GetProductionPlanBySoCode(soCode As String) As Tr_ProductionPlan
        Try
            Dim sql As String =
                    "SELECT a.* 
                              FROM Tr_ProductionPlan a
                              JOIN Tr_SalesOrderHeader b ON a.Fk_TrSalesOrder = b.PK_TrSalesOrderHeader
                              WHERE b.SalesOrderCode = @SalesOrderCode"
            Dim params As New DynamicParameters
            params.Add("@SalesOrderCode", soCode)

            Using db As IDbConnection = Connection
                Return db.Query(sql, params).FirstOrDefault()
            End Using
        Catch ex As Exception
            ApplicationLogger.Error("GetProductionPlanBySoCode", ex)
            Return New Tr_ProductionPlan()
        End Try
    End Function
    'Public Shared Function GetProductionPlanBySo(Code As String) As Tr_ProductionPlan
    '    Try
    '        Dim sql As String =
    '                "SELECT Top 1 FROM Tr_productionPlan mm WHERE mm.MachineCode = @MachineCode"
    '        Dim params As New DynamicParameters
    '        params.Add("@MachineCode", Code)

    '        Using db As IDbConnection = Connection
    '            Return db.Query(Of Tr_ProductionPlan)(sql, params).FirstOrDefault()
    '        End Using
    '    Catch ex As Exception
    '        ApplicationLogger.Error("GetMachineByCode", ex)
    '        Return New Tr_ProductionPlan()
    '    End Try
    'End Function

    Public Function GetProductionPlanBySoCodeAndProdPlanProcess(soCode As String, prodPlanProcess As String) _
        As TrProductionPlan
        Try
            Dim sql As String =
                    "SELECT a.* 
                              FROM Tr_ProductionPlan a
                              JOIN Tr_SalesOrderHeader b ON a.Fk_TrSalesOrder = b.PK_TrSalesOrderHeader
                              WHERE b.SalesOrderCode = @SalesOrderCode
                              AND a.ProductionPlanProcess = @ProductionPlanProcess
                              UNION
                      SELECT a.* 
                              FROM Temp_ProductionPlan a
                              JOIN Tr_SalesOrderHeader b ON a.Fk_TrSalesOrder = b.PK_TrSalesOrderHeader
                              WHERE b.SalesOrderCode = @SalesOrderCode
                              AND a.ProductionPlanProcess = @ProductionPlanProcess
                                "
            Dim params As New DynamicParameters
            params.Add("@SalesOrderCode", soCode)
            params.Add("@ProductionPlanProcess", prodPlanProcess)

            Using db As IDbConnection = Connection
                Return db.Query(Of TrProductionPlan)(sql, params, commandType:=CommandType.Text).FirstOrDefault()
            End Using
        Catch ex As Exception
            ApplicationLogger.Error("GetProductionPlanBySoCodeAndProdPlanProcess", ex)
            Return New TrProductionPlan()
        End Try
    End Function

    Public Function GetConflictedProdPlanData() As List(Of ProductionPlanConflicted)
        Try
            Dim sql As String = "ProductionPlan_CheckConflicted"

            Using db As IDbConnection = Connection
                Return db.Query(Of ProductionPlanConflicted)(sql, Nothing, commandType:=CommandType.StoredProcedure).ToList()
            End Using
        Catch ex As Exception
            ApplicationLogger.Error("GetConflictedProdPlanData", ex)
            Return New List(Of ProductionPlanConflicted)
        End Try
    End Function
    Public Function CalculateTimePPIC(ByVal prodPlanProcess As String, ByVal Qty As Integer, ByVal Cav As Integer, ByVal Ct As Integer, ByVal StartDate As String,
                               ByVal StartTime As String, ByVal FinishDate As String, FinishTime As String, ByVal AmPm As String, ByVal isEdit As Boolean, ByVal TotalTime As String, ByVal eventobject As String) As String

        Dim TotalTimeAdd As String = ""
        Dim vAmPm As String = AmPm
        Dim vstartdatetime As DateTime = Date.Parse(StartDate + " " + StartTime)
        Dim vsfinishdatetime As DateTime = Date.Parse(If(FinishDate = "", StartDate, FinishDate) + " " + If(FinishTime = "", StartTime, FinishTime))

        If prodPlanProcess = "P1" And isEdit = False Then
            'Dim vstartdatetime As Date = Date.Parse(StartDate + " " + StartTime)
            FinishDate = StartDate

            Dim TS As New TimeSpan()

            TS = New TimeSpan(0, 1, 0, 0)

            Dim vFinishTime As String = vstartdatetime.Add(TS).ToString("HH:mm:ss")
            Dim FHours As Integer = Int16.Parse(vFinishTime.Substring(0, 2))
            Dim FMunite As Integer = Int16.Parse(vFinishTime.Substring(3, 2))
            Dim FSechond As Integer = Int16.Parse(vFinishTime.Substring(6, 2))

            Dim vFSechond As String
            vFSechond = IIf(FSechond.ToString.Length = 1, "0" + FSechond.ToString, FSechond)
            Dim vFMunite As String
            vFMunite = IIf(FMunite.ToString.Length = 1, "0" + FMunite.ToString, FMunite)
            Dim vHours As String
            vHours = IIf(FHours.ToString.Length = 1, "0" + FHours.ToString, FHours)

            TotalTimeAdd = "01:00:00"

            FinishTime = IIf(Len(FHours.ToString()) = 1, "0" & FHours.ToString(), FHours.ToString()) & ":" & vFMunite.ToString() & ":" & vFSechond.ToString()

        ElseIf prodPlanProcess = "P1" And isEdit = True Then

            'Dim vstartdatetime As Date = Date.Parse(StartDate + " " + StartTime)
            'Dim vsfinishdatetime = Date.Parse(FinishDate + " " + FinishTime)

            'FinishDate = StartDate

            Dim TS As New TimeSpan()

            Dim vFSechond As String = ""
            Dim vFMunite As String = ""
            Dim vHours As String = ""
            Dim FHours As Integer = 0
            Dim FMunite As Integer = 0
            Dim FSechond As Integer = 0

            If eventobject = "TotalTime" Then
                TotalTimeAdd = TotalTime
                Dim vTotalTime As Array = TotalTime.Split(":")
                Dim vshours As Integer = vTotalTime(0)
                Dim vsmunite As Integer = vTotalTime(1)
                Dim vsseconds As Integer = vTotalTime(2)

                TS = New TimeSpan(0, vshours, vsmunite, vsseconds)

                Dim vFinishTime As String = vstartdatetime.Add(TS).ToString("HH:mm:ss")
                FHours = Int16.Parse(vFinishTime.Substring(0, 2))
                FMunite = Int16.Parse(vFinishTime.Substring(3, 2))
                FSechond = Int16.Parse(vFinishTime.Substring(6, 2))

                vFSechond = IIf(FSechond.ToString.Length = 1, "0" + FSechond.ToString, FSechond)

                vFMunite = IIf(FMunite.ToString.Length = 1, "0" + FMunite.ToString, FMunite)

                vHours = IIf(FHours.ToString.Length = 1, "0" + FHours.ToString, FHours)

                FinishTime = vHours + ":" + vFMunite + ":" + vFSechond

            ElseIf eventobject = "FinishTime" Or eventobject = "StartTime" Then
                Dim sstartTime As New DateTime(vstartdatetime.Year, vstartdatetime.Month, vstartdatetime.Day, vstartdatetime.Hour, vstartdatetime.Minute, vstartdatetime.Second)
                Dim sendTime As New DateTime(vsfinishdatetime.Year, vsfinishdatetime.Month, vsfinishdatetime.Day, vsfinishdatetime.Hour, vsfinishdatetime.Minute, vsfinishdatetime.Second)
                Dim vTime As TimeSpan = sendTime - sstartTime
                TotalTimeAdd = vTime.ToString

                FHours = Int16.Parse(sendTime.ToString("HH:mm:ss").Substring(0, 2))
                FMunite = Int16.Parse(sendTime.ToString("HH:mm:ss").Substring(3, 2))
                FSechond = Int16.Parse(sendTime.ToString("HH:mm:ss").Substring(6, 2))
                vFSechond = IIf(FSechond.ToString.Length = 1, "0" + FSechond.ToString, FSechond)
                vFMunite = IIf(FMunite.ToString.Length = 1, "0" + FMunite.ToString, FMunite)
                vHours = IIf(FHours.ToString.Length = 1, "0" + FHours.ToString, FHours)
                FinishTime = vHours + ":" + vFMunite + ":" + vFSechond
            End If

            'FinishTime = IIf(Len(FHours.ToString()) = 1, "0" & FHours.ToString(), FHours.ToString()) & ":" & vFMunite.ToString() & ":" & vFSechond.ToString()

        ElseIf prodPlanProcess = "P1" And isEdit = False And FinishTime <> "" Then


            'Dim vstartdatetime As Date = Date.Parse(StartDate + " " + StartTime)
            'Dim vsfinishdatetime As Date = Date.Parse(FinishDate + " " + FinishTime)

            Dim secondsDiff = DateDiff(DateInterval.Second, vstartdatetime, vsfinishdatetime)
            Dim vTime As String
            Dim iSpan As TimeSpan = TimeSpan.FromSeconds(secondsDiff)
            vTime = iSpan.Hours.ToString.PadLeft(2, "0"c) & ":" &
                        iSpan.Minutes.ToString.PadLeft(2, "0"c) & ":" &
                        iSpan.Seconds.ToString.PadLeft(2, "0"c)


            TotalTimeAdd = vTime


            Dim FHours As Integer = Int16.Parse(StartTime.ToString().Substring(0, 2))
            Dim FMunite As Integer = Int16.Parse(StartTime.ToString().Substring(3, 2)) + Int16.Parse(iSpan.Minutes.ToString.PadLeft(2, "0"c))
            Dim FSechond As Integer = Int16.Parse(StartTime.ToString().Substring(6, 2)) + Int16.Parse(iSpan.Seconds.ToString.PadLeft(2, "0"c))

            Dim DailyTime As Integer


            If FSechond >= 60 Then
                FMunite = FMunite + Math.Round(FSechond / 60) - 1
                FSechond = FSechond - 60
            End If

            If FMunite >= 60 Then
                FMunite = FMunite - 60 + 1
                FHours = FHours + 1

            End If

            DailyTime = FHours
            Dim CountDays As Integer = 0
            For i As Integer = 1 To Int16.Parse(vTime.Substring(0, 2))

                If DailyTime = 24 Then
                    CountDays = CountDays + 1
                    DailyTime = 0
                End If

                If CountDays > 1 Then
                    FinishDate = DateAdd(DateInterval.Day, 1, CDate(FinishDate))
                    CountDays = 0
                End If

                DailyTime = DailyTime + 1

                FHours = DailyTime
            Next
            Dim vFSechond As String
            vFSechond = IIf(FSechond.ToString.Length = 1, "0" + FSechond.ToString, FSechond)
            Dim vFMunite As String
            vFMunite = IIf(FMunite.ToString.Length = 1, "0" + FMunite.ToString, FMunite)
            Dim vHours As String
            vHours = IIf(FHours.ToString.Length = 1, "0" + FHours.ToString, FHours)

            FinishTime = IIf(Len(FHours.ToString()) = 1, "0" & FHours.ToString(), FHours.ToString()) & ":" & vFMunite.ToString() & ":" & vFSechond.ToString()


        End If

        If prodPlanProcess = "P2" Then
            'Dim vstartdatetime As Date = Date.Parse(StartDate + " " + StartTime)
            'Dim vsfinishdatetime = Date.Parse(FinishDate + " " + FinishTime)

            FinishDate = StartDate

            Dim TS As New TimeSpan()

            Dim vFSechond As String = ""
            Dim vFMunite As String = ""
            Dim vHours As String = ""
            Dim FHours As Integer = 0
            Dim FMunite As Integer = 0
            Dim FSechond As Integer = 0
            Dim vDays As Integer = 0


            'If Int32.Parse(Qty) < Int32.Parse(Cav) Then
            '    Qty = Cav
            'End If

            Dim iSecond As Double = Int32.Parse(Qty) / Int32.Parse(Cav) * Int32.Parse(Ct)
            Dim iSpan As TimeSpan = TimeSpan.FromSeconds(iSecond)

            TotalTimeAdd = String.Format("{0:D2}:{1:D2}:{2:D2}",
               iSpan.Hours,
                iSpan.Minutes,
                If(iSpan.Seconds >= 60, 60, 0))
            Dim vTotalTime As Array = TotalTimeAdd.Split(":")
            If TotalTime.Contains(".") Then
                vTotalTime = TotalTimeAdd.Split(".")
                vDays = vTotalTime(0)
            End If
            Dim vshours As Integer = vTotalTime(0)
            Dim vsmunite As Integer = vTotalTime(1)
            Dim vsseconds As Integer = vTotalTime(2)

            TS = New TimeSpan(vDays, vshours, vsmunite, vsseconds)

            Dim vFinishTime As String = vstartdatetime.Add(TS).ToString("HH:mm:ss")
            FHours = Int16.Parse(vFinishTime.Substring(0, 2))
            FMunite = Int16.Parse(vFinishTime.Substring(3, 2))
            FSechond = Int16.Parse(vFinishTime.Substring(6, 2))

            vFSechond = IIf(FSechond.ToString.Length = 1, "0" + FSechond.ToString, FSechond)

            vFMunite = IIf(FMunite.ToString.Length = 1, "0" + FMunite.ToString, FMunite)

            vHours = IIf(FHours.ToString.Length = 1, "0" + FHours.ToString, FHours)



            FinishTime = IIf(Len(FHours.ToString()) = 1, "0" & FHours.ToString(), FHours.ToString()) & ":" & vFMunite.ToString() & ":" & vFSechond.ToString()
        End If



        If prodPlanProcess = "P3" And isEdit = True Then
            Dim TS As New TimeSpan()

            Dim vFSechond As String = ""
            Dim vFMunite As String = ""
            Dim vHours As String = ""
            Dim FHours As Integer = 0
            Dim FMunite As Integer = 0
            Dim FSechond As Integer = 0
            Dim vDays As Integer = 0
            If eventobject = "TotalTime" Then
                'Dim vstartdatetime As Date = Date.Parse(StartDate + " " + StartTime)
                FinishDate = StartDate
                TotalTimeAdd = TotalTime


                Dim vTotalTime As Array = TotalTime.Split(":")
                If TotalTime.Contains(".") Then
                    vTotalTime = TotalTimeAdd.Split(".")
                    vDays = vTotalTime(0)
                End If
                Dim vshours As Integer = vTotalTime(0)
                Dim vsmunite As Integer = vTotalTime(1)
                Dim vsseconds As Integer = vTotalTime(2)

                TS = New TimeSpan(vDays, vshours, vsmunite, vsseconds)
                Dim vFinishTime As String = vstartdatetime.Add(TS).ToString("HH:mm:ss")
                vFinishTime = vstartdatetime.Add(TS).ToString("HH:mm:ss")
                FHours = Int16.Parse(vFinishTime.Substring(0, 2))
                FMunite = Int16.Parse(vFinishTime.Substring(3, 2))
                FSechond = Int16.Parse(vFinishTime.Substring(6, 2))

                vFSechond = IIf(FSechond.ToString.Length = 1, "0" + FSechond.ToString, FSechond)
                vFMunite = IIf(FMunite.ToString.Length = 1, "0" + FMunite.ToString, FMunite)
                vHours = IIf(FHours.ToString.Length = 1, "0" + FHours.ToString, FHours)

                FinishTime = IIf(Len(FHours.ToString()) = 1, "0" & FHours.ToString(), FHours.ToString()) & ":" & vFMunite.ToString() & ":" & vFSechond.ToString()
            ElseIf eventobject = "FinishTime" Or eventobject = "StartTime" Then

                Dim sstartTime As New DateTime(vstartdatetime.Year, vstartdatetime.Month, vstartdatetime.Day, vstartdatetime.Hour, vstartdatetime.Minute, vstartdatetime.Second)
                Dim sendTime As New DateTime(vsfinishdatetime.Year, vsfinishdatetime.Month, vsfinishdatetime.Day, vsfinishdatetime.Hour, vsfinishdatetime.Minute, vsfinishdatetime.Second)
                Dim vTime As TimeSpan = sendTime - sstartTime
                TotalTimeAdd = vTime.ToString

                FHours = Int16.Parse(sendTime.ToString("HH:mm:ss").Substring(0, 2))
                FMunite = Int16.Parse(sendTime.ToString("HH:mm:ss").Substring(3, 2))
                FSechond = Int16.Parse(sendTime.ToString("HH:mm:ss").Substring(6, 2))
                vFSechond = IIf(FSechond.ToString.Length = 1, "0" + FSechond.ToString, FSechond)
                vFMunite = IIf(FMunite.ToString.Length = 1, "0" + FMunite.ToString, FMunite)
                vHours = IIf(FHours.ToString.Length = 1, "0" + FHours.ToString, FHours)
                FinishTime = vHours + ":" + vFMunite + ":" + vFSechond

            End If
        End If

        If prodPlanProcess = "P3" And isEdit = False Then

            'Dim vstartdatetime As Date = Date.Parse(StartDate + " " + StartTime)
            FinishDate = StartDate

            Dim TS As New TimeSpan()

            TS = New TimeSpan(0, 0, 30, 0)

            Dim vFinishTime As String = vstartdatetime.Add(TS).ToString("HH:mm:ss")
            Dim FHours As Integer = Int16.Parse(vFinishTime.Substring(0, 2))
            Dim FMunite As Integer = Int16.Parse(vFinishTime.Substring(3, 2))
            Dim FSechond As Integer = Int16.Parse(vFinishTime.Substring(6, 2))

            Dim vFSechond As String
            vFSechond = IIf(FSechond.ToString.Length = 1, "0" + FSechond.ToString, FSechond)
            Dim vFMunite As String
            vFMunite = IIf(FMunite.ToString.Length = 1, "0" + FMunite.ToString, FMunite)
            Dim vHours As String
            vHours = IIf(FHours.ToString.Length = 1, "0" + FHours.ToString, FHours)

            TotalTimeAdd = "00:30:00"

            FinishTime = IIf(Len(FHours.ToString()) = 1, "0" & FHours.ToString(), FHours.ToString()) & ":" & vFMunite.ToString() & ":" & vFSechond.ToString()

        End If

        vstartdatetime = Date.Parse(StartDate + " " + StartTime)
        vsfinishdatetime = Date.Parse(FinishDate + " " + FinishTime)

        FinishDate = GetCalculateDays(vstartdatetime, vsfinishdatetime).ToString("dd-MMM-yyyy")

        Return TotalTimeAdd + "|" + FinishDate + "|" + FinishTime '+ " " + vAmPm

    End Function
    Public Function GetCalculateDays(ByVal startdate As DateTime, ByVal finishdate As DateTime) As DateTime
        Dim vfinisdate As DateTime = Nothing

        Dim startTime As New DateTime(Year(startdate), Month(startdate), Day(startdate), Hour(startdate), Minute(startdate), Second(startdate))     ' 10:30 AM today
        Dim endTime As New DateTime(Year(finishdate), Month(finishdate), Day(finishdate), Hour(finishdate), Minute(finishdate), Second(finishdate))     ' 2:00 AM tomorrow

        If startTime > endTime Then
            vfinisdate = endTime.AddDays(1)
        Else
            vfinisdate = finishdate
        End If

        Return vfinisdate
    End Function
    Public Function GetCycleTime(ByVal Fk_ItemParent As Int16) As String
        Try

            Dim sql As String = "GetCycleTime"
            Dim params As New DynamicParameters
            params.Add("@Fk_MsItemParent", Fk_ItemParent)

            Using db As IDbConnection = Connection
                Return db.ExecuteScalar(sql, params, commandType:=CommandType.StoredProcedure)
            End Using
        Catch ex As Exception
            ApplicationLogger.Error("GetCycleTime", ex)
            Return -1
        End Try
    End Function
    Public Shared Function DeleteProcessPlanByPk(ByVal Pk_Plan As Integer) As Boolean
        Try

            Dim sql As String = "DELETE FROM Tr_ProductionPlan WHERE Pk_TRProductionPlan = @Pk_PlanProcess"
            Dim params As New DynamicParameters
            params.Add("@Pk_PlanProcess", Pk_Plan)

            Using db As IDbConnection = Connection
                Return db.Query(sql, params).FirstOrDefault()
            End Using
        Catch ex As Exception
            ApplicationLogger.Error("DeleteProcessPlan", ex)
            Return False
        End Try
    End Function

    Public Shared Function InsertBulkDT(ByVal DT As DataTable, ByVal TableName As String) As Boolean
        Try

            Dim ConnectionString As String = Configuration.ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString

            Using Conn As SqlConnection = New SqlConnection(ConnectionString)
                Conn.Open()

                Using s As SqlBulkCopy = New SqlBulkCopy(Conn)

                    s.DestinationTableName = TableName
                    s.WriteToServer(DT)
                    s.Close()

                End Using

                Conn.Close()

                Return True
            End Using
        Catch ex As Exception
            ApplicationLogger.Error("DeleteProcessPlan", ex)
            Return False
        End Try
    End Function

    Public Shared Function DeleteProcessPlanByDate(ByVal ProdPlanStartDateTime As DateTime, ByVal ProdPlanFinishDateTime As DateTime) As Boolean
        Try

            Dim sql As String = "Delete	Tr_ProductionPlan WHERE CAST(ProdPlanStartDateTime AS DATE) BETWEEN CAST(@ProdPlanStartDateTime AS DATE) AND CAST(@ProdPlanFinishDateTime AS DATE)OR CAST(ProdPlanFinishDateTime AS DATE) BETWEEN CAST(@ProdPlanStartDateTime AS DATE) AND CAST(@ProdPlanFinishDateTime AS DATE)"
            Dim params As New DynamicParameters
            params.Add("@ProdPlanStartDateTime", ProdPlanStartDateTime)
            params.Add("@ProdPlanFinishDateTime", ProdPlanFinishDateTime)

            Using db As IDbConnection = Connection
                db.Query(sql, params).FirstOrDefault()
                Return True
            End Using
        Catch ex As Exception
            ApplicationLogger.Error("DeleteProcessPlan", ex)
            Return False
        End Try
    End Function

    Public Shared Function GetProdPlanBySOAndProcess(ByVal Process As String, ByVal SOno As String) As Integer
        Try

            Dim sql As String =
                    "SELECT a.Pk_TrProductionPlan  
                              FROM Tr_ProductionPlan a
                              JOIN Tr_SalesOrderHeader b ON a.Fk_TrSalesOrder = b.PK_TrSalesOrderHeader
                              WHERE b.SalesOrderCode = @SalesOrderCode And a.ProductionPlanProcess=@ProductionPlanProcess"
            Dim params As New DynamicParameters
            params.Add("@SalesOrderCode", SOno)
            params.Add("@ProductionPlanProcess", Process)

            Using db As IDbConnection = Connection
                Return db.Query(Of Integer)(sql, params).FirstOrDefault()
            End Using
        Catch ex As Exception
            ApplicationLogger.Error("GetProdPlanBySOAndProcess", ex)
            Return False
        End Try
    End Function

    Public Shared Function GetCustomerBySO(ByVal SOno As String) As String
        Try

            Dim sql As String =
                    "SELECT b.CustName
                        FROM Tr_SalesOrderHeader a
                        JOIN Ms_Customer b ON a.Fk_MsCustomer = b.Pk_MsCustomer
                        WHERE a.SalesOrderCode = @SalesOrderCode "
            Dim params As New DynamicParameters
            params.Add("@SalesOrderCode", SOno)


            Using db As IDbConnection = Connection
                Return db.Query(Of String)(sql, params).FirstOrDefault()
            End Using
        Catch ex As Exception
            ApplicationLogger.Error("GetCustomerBySO", ex)
            Return False
        End Try
    End Function
    Public Shared Function GetDeliveryDate(ByVal SOno As String) As String
        Try

            Dim sql As String =
                    "SELECT DeliveryDate
                        FROM Tr_SalesOrderDetail a
                        inner join Tr_SalesOrderHeader b on a.FK_TrSalesOrderHeader=b.PK_TrSalesOrderHeader
                        where b.SalesOrderCode= @SalesOrderCode  "
            Dim params As New DynamicParameters
            params.Add("@SalesOrderCode", SOno)


            Using db As IDbConnection = Connection
                Return db.Query(Of String)(sql, params).FirstOrDefault()
            End Using
        Catch ex As Exception
            ApplicationLogger.Error("GetCustomerBySO", ex)
            Return False
        End Try
    End Function
    Public Shared Function GetProdPlanByProductionPlanCode(ByVal ProductionPlanCode As String) As Integer
        Try

            Dim sql As String =
                    "SELECT Pk_TrProductionPlan  
                              FROM Tr_ProductionPlan                               
                              WHERE ProductionPlanCode = @ProductionPlanCode"
            Dim params As New DynamicParameters
            params.Add("@ProductionPlanCode", ProductionPlanCode)

            Using db As IDbConnection = Connection
                Return db.Query(Of Integer)(sql, params).FirstOrDefault()
            End Using
        Catch ex As Exception
            ApplicationLogger.Error("GetProdPlanBySOAndProcess", ex)
            Return False
        End Try
    End Function

    Public Shared Function GetPlanCodeByFkSO(ByVal ProductionPlanCode As String) As Integer
        Try

            Dim sql As String =
                    "SELECT Pk_TrProductionPlan  
                              FROM Tr_ProductionPlan                               
                              WHERE ProductionPlanCode = @ProductionPlanCode"
            Dim params As New DynamicParameters
            params.Add("@ProductionPlanCode", ProductionPlanCode)

            Using db As IDbConnection = Connection
                Return db.Query(Of Integer)(sql, params).FirstOrDefault()
            End Using
        Catch ex As Exception
            ApplicationLogger.Error("GetProdPlanBySOAndProcess", ex)
            Return False
        End Try
    End Function
End Class

