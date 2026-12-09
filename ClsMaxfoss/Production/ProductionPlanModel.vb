Imports System.Text

Public Class ProductionPlanModel
    Public Property RowNumber As Integer
    Public Property Pk_TrProductionPlan As Integer
    Public Property ProductionPlanType As String
    Public Property ProductionPlanCode As String
    Public Property ProductionPlanProcess As String
    Public Property SalesOrderCode As String
    Public Property Customer As String
    Public Property ItemCode As String
    Public Property ItemName As String
    Public Property MaterialCode As String
    Public Property MaterialName As String
    Public Property Grade As String
    Public Property Quantity As Integer
    Public Property Unit As String
    Public Property ToolingMale As String
    Public Property ToolingFemale As String
    Public Property ChamberCode As String
    Public Property MC As String
    Public Property Cavity As Integer
    Public Property CycleTime As Integer
    Public Property ProdPlanStartDateTime As DateTime
    Public Property StartDate As String
    Public Property StartTime As String
    Public Property ProdPlanFinishDateTime As DateTime
    Public Property FinishDate As String
    Public Property FinishTime As String
    Public Property TotalTime As String
    Public Property DeliveryDate As String
    Public Property Remarks As String
    Public Property TotalRows As Integer
    Public Property StockWH As Long
    Public Property StockWP As Long
    Public Property StockSO As Integer
    Public Property WorkOrderCode As String
    Public Property Fk_MsMaleTooling As String
    Public Property Fk_MsFemaleTooling As String

End Class

Public Class ProductionPlanSearchCriteria
    Public Property ProductionPlanCode As String
    Public Property ProdPlanStartDateTime As DateTime?
    Public Property ProdPlanFinishDateTime As DateTime?

    Public Property CurrentPage As Integer
    Public Property SortColumn As String
    Public Property SortOrder As String
    Public Property FkCreatorUserId As Long

    Public Function GetXmlFilter() As String
        Dim sb As New StringBuilder

        If Not ProductionPlanCode Is Nothing Then
            sb.Append($"<{NameOf(ProductionPlanCode)}>{ProductionPlanCode}</{NameOf(ProductionPlanCode)}>")
        End If

        If Not ProdPlanStartDateTime Is Nothing Then
            sb.Append($"<{NameOf(ProdPlanStartDateTime)}>{ProdPlanStartDateTime}</{NameOf(ProdPlanStartDateTime)}>")
        End If

        If Not ProdPlanFinishDateTime Is Nothing Then
            sb.Append($"<{NameOf(ProdPlanFinishDateTime)}>{ProdPlanFinishDateTime}</{NameOf(ProdPlanFinishDateTime)}>")
        End If

        Return sb.ToString()
    End Function
End Class

Public Class Tr_ProductionPlan
    Public Property Pk_TrProductionPlan As Long
    Public Property ProductionPlanCode As String
    Public Property ProductionPlanDate As DateTime
    Public Property Fk_MsPlant As Long
    Public Property ProductionPlanType As String
    Public Property ProductionPlanProcess As String
    Public Property Fk_TrSalesOrder As Long
    Public Property WorkOrderCode As String
    Public Property Fk_MsCustomer As Long
    Public Property Fk_MsItem As Long
    Public Property Fk_MsMaterial As Long
    Public Property Stock As Integer
    Public Property Quantity As Integer
    Public Property Fk_UomQuantity As Long
    Public Property Fk_MsTooling As Long
    Public Property Fk_MsSteamChamber As Long
    Public Property Fk_MsMachine As Long
    Public Property Cavity As Integer
    Public Property CycleTime As Integer
    Public Property ProdPlanStartDateTime As DateTime
    Public Property ProdPlanFinishDateTime As DateTime
    Public Property TotalTime As String
    Public Property DeliveryDate As DateTime
    Public Property Remarks As String
    Public Property Fk_CreatorUser As Long
    Public Property CreatorDate As DateTime
    Public Property Fk_EditorUser As Long
    Public Property LastEditorDate As DateTime
    Public Property isActive As Boolean
    Public Property isEdited As Integer
    Public Property Status As Boolean
    Public Property StatusActual As Boolean
    Public Property Optimized As Boolean
End Class

Public Class ProductionPlanConflicted
    Public Property Pk_TrProductionPlan As Long
    Public Property ProductionPlanProcess As String
    Public Property SalesOrderCode As String
    Public Property CustName As String
    Public Property MachineCode As String
    Public Property StartDate As String
    Public Property StartTime As String
    Public Property FinishDate As String
    Public Property FinishTime As String
End Class
Public Class ProductionProcessModel
    Public Property RowNumber As Integer
    Public Property ProductionPlanProcess As String
    Public Property SalesOrderCode As String
    Public Property StartDate As String
    Public Property StartTime As String
    Public Property FinishDate As String
    Public Property FinishTime As String

End Class