Public Class MsUom

    Property pk_MsUoM As Long
    Property UoMCode As String
    Property UoMName As String
    Property UomConversionValue As Decimal
    Property UomConversion As Long
    Property Description As String
    Property Fk_CreatorUser As Long
    Property CreatorDate As DateTime
    Property Fk_EditorUser As Long
    Property LastEditorDate As DateTime
    Property isActive As Boolean

End Class
