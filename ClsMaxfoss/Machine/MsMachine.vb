Public Class MsMachine
    Inherits MaxfosContext
    Property Pk_MsMachine As Long
    Property MachineCode As String
    Property Fk_TrAssetRegistration As Long
    Property MachineType As String
    Property MachineStatus As String
    Property Location As String
    Property Fk_MsDepartment As Long
    Property Fk_MsChamber As Long
    Property MachineLength As Decimal
    Property MachineWidth As Decimal
    Property Fk_UomDimension As Long
    Property Description As String
    Property Fk_CreatorUser As Long
    Property CreatorDate As DateTime
    Property Fk_EditorUser As Long
    Property EditorDate As DateTime
    Property IsActive As Boolean
    Property MachineName As String
    Property RowNum As Long
End Class

Public Class MsMachineChamber
    Inherits MaxfosContext
    Property Pk_MsMachineChamber As Long
    Property Fk_MsChamber As Long
    Property MachineCode As String
    Property MachineName As String
    Property MachineLength As Long
    Property MachineWidth As Long
    Property CreatorDate As DateTime
    Property isActive As Boolean
    Property RowNum As Long
End Class


Public Class MsMachineSearchCriteriaModel
    Inherits MaxfosContext
    Property FkChamberId As Long
    Property SearchTerm As String
    Property SortColumn As String
    Property SortOrder As String
    Property SearchValue As String
    Property CurrentPage As String
End Class
