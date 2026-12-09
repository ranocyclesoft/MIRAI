Public Enum EToolType
    Male = 1
    Female = 2
End Enum

Public Class MsToolingSearchCriteriaModel
    Public Property SearchTerm As String
    Public Property SortColumn As String
    Public Property SortOrder As String
    Public Property ToolingType As EToolType

    Public Property Itemparent As String

End Class
