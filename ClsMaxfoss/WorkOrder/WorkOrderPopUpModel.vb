Public Class WorkOrderPopUpModel
    Public Property Pk_TrWorkOrderHeader As Long
    Public Property WorkOrderCode As String
    Public Property WorkOrderDate As Datetime
    Public Property CustomerName As String
    Public Property ItemParentCode As String
    Public Property ItemParentName As String
    Public Property ToolingMale As String
    Public Property ToolingFemale As String
    Public Property ChamberName As String
    Public Property MachineCode As String
    Public Property Fk_TrSalesOrderHeader As Long
    Public Property DeliveryDate As Datetime
    Public Property CreatorUser As String
End Class

public class WorkOrderPopUpSearchModel
    public property SearchValue as string = ""
    public property SortColumn as string = "WorkOrderCode"
    public property SortOrder as string = "ASC"
End Class