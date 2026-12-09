Public Class E_ProductionPlan
    Partial Public Class Filter

        Public Property StartDate As DateTime?
        Public Property EndDate As DateTime?
        Public Property SOCode As String
        Public Property MachineCode As String
    End Class
    Partial Public Class Result
        'Public Property No As Long
        Public Property Process As String
        Public Property SalesOrder As String
        Public Property Customer As String
        Public Property Product As String
        Public Property StockWH As Long
        Public Property StockWP As Long
        Public Property QtySO As Long
        Public Property MaterialCode As String
        Public Property materialName As String
        Public Property MaterialGrade As String
        Public Property QTY As Long
        Public Property Unit As Long
        Public Property ToolingMale As String
        Public Property ToolingFemale As String
        Public Property Chamber As String
        Public Property MC As String
        Public Property CAV As String
        Public Property CT As String
        Public Property StartDate As Date
        Public Property StartTime As DateTime
        Public Property FinishTime As DateTime
        Public Property FinishDate As Date
        Public Property TotalTime As Long
        Public Property DeliveryDate As DateTime
        Public Property Remark As String
    End Class

End Class
