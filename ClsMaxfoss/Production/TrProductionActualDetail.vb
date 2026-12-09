Public Class TrProductionActualDetail
    Inherits MaxfosContext
    Public Property Pk_TrProductionActualDetail As Long
    Public Property Fk_TrProductionActualHeader As Long?
    Public Property ProductionActualProcess As String
    Public Property Cavity As Integer
    Public Property CycleTime As Integer
    Public Property DurationStartDateTime As DateTime
    Public Property DurationFinishDateTime As DateTime
    Public Property TotalTime As Decimal
    Public Property ProdResultCounterStart As Integer
    Public Property ProdResultCounterFinish As Integer
    Public Property ProdResultNG As Integer
    Public Property ProdResultFG As Integer
    Public Property Remarks As String
    Public Property Status As String
    Public Property Fk_CreatorUser As Long
    Public Property CreatorDate As DateTime
    Public Property Fk_EditorUser As Long
    Public Property LastEditorDate As DateTime
    Public Property isActive As Boolean
    Public Property isEdited As Integer
    Public Property isCreatedNextProcess As Boolean?
End Class