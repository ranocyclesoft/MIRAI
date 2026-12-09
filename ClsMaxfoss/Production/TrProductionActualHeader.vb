Public Class TrProductionActualHeader
    Public Property Pk_TrProductionActualHeader As Long
    Public Property ProductionActualCode As String
    Public Property ProductionActualDate As DateTime
    Public Property Fk_MsPlant As Long
    Public Property ProductionActualType As String
    Public Property WorkOrderCode As String

    Public Property Fk_MsItem As Long
    Public Property Fk_MsMaterial As Long
    Public Property Fk_MsToolingMale As Long
    Public Property Fk_MsToolingFemale As Long
    Public Property Fk_MsSteamChamber As Long
    Public Property Fk_MsMachine As Long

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