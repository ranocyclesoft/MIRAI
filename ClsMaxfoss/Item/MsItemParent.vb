Imports ClsMaxfoss

Public Class MsItemParent
    Inherits MaxfosContext
    Property Pk_MsItemParent As Long '--
    Property ItemType As String
    Property ItemParentCode As String
    Property ItemParentName As String
    Property Fk_UomItemParent As Long
    Property Fk_MsItemCategory As Long
    Property PartNumber As String
    Property Weight As Decimal
    Property Fk_UomWeight As Long
    Property SizeLength As Decimal
    Property SizeWidth As Decimal
    Property SizeHeight As Decimal
    Property Fk_UomSize As Long
    Property Density As Integer
    Property Fk_UomDensity As Long
    Property Fk_MsColor As Long
    Property Volume As Decimal
    Property Fk_UomVolume As Long
    Property Fk_MsPackaging As Long
    Property StatusProject As String
    Property FGChildPart As String
    Property Fk_CreatorUser As Long
    Property CreatorDate As DateTime
    Property Fk_EditorUser As Long
    Property LastEditorDate As DateTime
    Property isActive As Boolean

    Property ItemCategoryName As String
End Class
Public Class MsItemParentSearchCriteriaModel
    Inherits MaxfosContext
    Property Pk_MsItemParent As Long
    Property strSearch1 As String
    Property strSearch2 As String

    Property SearchTerm As String
    Property SortColumn As String
    Property SortOrder As String
    Property CurrentPage As String

    Property SearchValue As String

End Class
