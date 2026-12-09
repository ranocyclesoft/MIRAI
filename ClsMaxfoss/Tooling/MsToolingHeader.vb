Public Class MsToolingHeader

    Property Pk_MsToolingHeader As Long
    Property ToolingCode As String
    Property ToolingName As String
    Property ToolingDate As DateTime
    Property ToolingType As String
    Property Cavity As String
    Property Category As String
    Property Fk_MsItemParent As Long
    Property Fk_MsCustomer As Long
    Property StartDate As DateTime
    Property FinishDate As DateTime
    Property DimensionLength As Decimal
    Property DimensionWidth As Decimal
    Property DimensionHeight As Decimal
    Property Fk_UomDimension As Long
    Property Fk_CreatorUser As Long
    Property CreatorDate As DateTime
    Property Fk_EditorUser As Long
    Property LastEditorDate As DateTime
    Property isActive As Boolean
    Property ToolingGender As String
End Class
