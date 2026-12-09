Imports System.Text
Public Class WorkOrderModel
    Public Class WorkOrderHeaderModel
        Public Property WorkOrderCode As String
        Public Property WorkOrderDate As Date
        Public Property Fk_TrSalesOrderHeader As Integer
        Public Property Fk_MsCustomer As Integer
        Public Property Fk_MsMolding As Integer
        Public Property Fk_MsMasterCard As Integer
        Public Property Fk_MsChamber As Integer
        Public Property Fk_MsToolingMale As Integer
        Public Property Fk_MsToolingFemale As Integer
        Public Property Fk_MsItem As Integer
        Public Property Fk_MsMaterial As Integer
        Public Property Quantity As Integer
        Public Property Fk_UOM As Integer
        Public Property Fk_MsMachine As Integer
        Public Property DeliveryDate As Integer
        Public Property Fk_CreatorUser As Integer
        Public Property CreatorDate As Integer
        Public Property Fk_EditorUser As Integer
        Public Property LastEditorDate As Integer
        Public Property isActive As Integer
    End Class

    Public Class WorkOrderDetailModel

        Public Property Pk_TrWorkOrderDetail As Integer
        Public Property Fk_TrWorkOrderHeader As Integer
        Public Property ProductionPlanProcess As String
        Public Property StartDate As Date
        Public Property StartTime As String
        Public Property Remarks As String
        Public Property Fk_CreatorUser As Integer
        Public Property CreatorDate As Date
        Public Property Fk_EditorUser As Integer
        Public Property LastEditorDate As Date
    End Class

End Class
