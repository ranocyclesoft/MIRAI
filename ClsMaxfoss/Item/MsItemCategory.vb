Public Class MsItemCategory

    Property Pk_MsItemCategory As Long '-----
    Property ItemCategoryCode As String
    Property ItemCategoryName As String
    Property Description As String
    Property Fk_CreatorUser As Long
    Property CreatorDate As DateTime
    Property Fk_EditorUser As Long
    Property LastEditorDate As DateTime


    Property isActive As Boolean

End Class
