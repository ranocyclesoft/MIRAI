Public Class MsChamber
    Public Property Pk_MsChamber As Long
    Public Property ChamberCode As String
    Public Property ChamberName As String
    Public Property ChamberLength As Decimal
    Public Property ChamberWidth As Decimal
    Public Property ChamberHeight As Decimal
    Public Property Fk_UomDimension As Long
    Public Property Description As String
    Public Property Fk_CreatorUser As Long
    Public Property CreatorDate As DateTime
    Public Property Fk_EditorUser As Long
    Public Property LastEditorDate As DateTime
    Public Property isActive As Boolean
End Class