Public Class TrWorkOrderDetail
    Public Property Pk_TrWorkOrderDetail As Long
    Public Property Fk_TrWorkOrderHeader As Long
    Public Property ProductionPlanProcess As String
    Public Property StartDate As DateTime
    Public Property StartTime As TimeSpan
    Public Property FinishDate As DateTime
    Public Property FinishTime As TimeSpan
    Public Property TotalTime As Decimal
    Public Property Remarks As String
    Public Property Fk_CreatorUser As Long
    Public Property CreatorDate As DateTime
    Public Property Fk_EditorUser As Long
    Public Property LastEditorDate As DateTime
    Public Property isActive As Boolean
End Class