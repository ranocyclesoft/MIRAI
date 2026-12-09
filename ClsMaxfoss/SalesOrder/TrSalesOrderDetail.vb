Public Class TrSalesOrderDetail

    Property PK_TrSalesOrderDetail As Long
    Property FK_TrSalesOrderHeader As Long
    Property Fk_TrSalesQuotationHeader As Long
    Property FK_MsItem As Long
    Property Quantity As Integer
    Property Price As Decimal
    Property Discount As Decimal
    Property SubTotal As Decimal
    Property DeliveryDate As DateTime
    Property DeliverySalesOrder As String
    Property DescriptionDetailSO As String
    Property Fk_MsApplication As Long
    Property Fk_MsUOM As Long

End Class
