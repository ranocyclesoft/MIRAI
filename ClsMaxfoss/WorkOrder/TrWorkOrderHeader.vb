Public Class TrWorkOrderHeader
    Public Property Pk_TrWorkOrderHeader As Long
    Public Property WorkOrderCode As String
    Public Property WorkOrderDate As DateTime
    Public Property Fk_TrSalesOrderHeader As Long
    Public Property Fk_MsCustomer As Long
    Public Property Fk_MsMolding As Long?
    Public Property Fk_MsMasterCard As Long
    Public Property Fk_MsChamber As Long
    Public Property Fk_MsToolingMale As Long
    Public Property Fk_MsToolingFemale As Long
    Public Property Fk_MsItem As Long
    Public Property Fk_MsMaterial As Long
    Public Property Quantity As Long
    Public Property Fk_UOM As Long
    Public Property Fk_MsMachine As Long
    Public Property DeliveryDate As DateTime
    Public Property Fk_CreatorUser As Long
    Public Property CreatorDate As DateTime
    Public Property Fk_EditorUser As Long
    Public Property LastEditorDate As DateTime
    Public Property isActive As Boolean
End Class