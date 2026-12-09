Public Class Ms_Material
    Inherits MaxfosContext
    Property Pk_MsMaterial As Long
    Property MaterialCode As String
    Property MaterialName As String
    Property Grade As Integer
    Property Price As Decimal
    Property Description As String

    Property Fk_CreatorUser As Long
    Property CreatorDate As DateTime
    Property Fk_EditorUser As Long
    Property LastEditorDate As DateTime
    Property IsActive As Boolean
End Class
Public Class MsMaterialSearchCriteriaModel
    Inherits MaxfosContext
    Property Pk_MsMaterial As Long
    Property ItemParentCode As String
    Property SearchTerm As String
    Property SortColumn As String
    Property SortOrder As String
    Property SearchValue As String
    Property CurrentPage As String
End Class