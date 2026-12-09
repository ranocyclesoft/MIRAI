#Region "Sales Order PPIC Popup Model"

Public Class SoPpicSearchCriteria
    Property SortColumn As String
    Property SortOrder As String
    Property SearchValue As String
End Class
Public Class SoItemSearchCriteria
    Property SOCode As String
    Property SortColumn As String
    Property SortOrder As String
    Property SearchValue As String
End Class


Public Class SalesOrderPPICModel

    Property PK_TrSalesOrderDetail As Long
    Property SalesOrderCode As String
    Property SalesOrderDate As DateTime
    Property CustCode As String
    Property CustName As String
    Property ItemParentCode As String
    Property ItemParentName As String
    Property StockP1 As Integer
    Property StockP2 As Integer
    Property Quantity As Integer
    Property Fk_MsUOM As Long
    Property UomQuantity As String
    Property Pk_MsToolingHeader As Long
    Property ToolingName As String
    Property Cavity As String
    Property DeliveryDate As String
    Property RowNum As Long

    Property CycleTime As Long

End Class

Public Class SalesOrderPPICModelGV

    Property PK_TrSalesOrderDetail As Long
    Property SalesOrderCode As String
    Property SalesOrderDate As DateTime
    Property CustCode As String
    Property CustName As String
    Property ItemParentCode As String
    Property ItemParentName As String
    Property StockP1 As Integer
    Property StockP2 As Integer
    Property Quantity As Integer
    Property Fk_MsUOM As Long
    Property UomQuantity As String
    'Property Pk_MsToolingHeader As Long
    'Property ToolingName As String
    'Property Cavity As String
    Property DeliveryDate As String
    'Property RowNum As Long

    Property CycleTime As Long

End Class


Public Class SalesOrderDetailGV

    Property PK_TrSalesOrderDetail As Long
    Property SalesOrderCode As String
    Property SalesOrderDate As DateTime
    Property CustCode As String
    Property CustName As String
    Property ItemParentCode As String
    Property ItemParentName As String
    Property Quantity As Integer
    Property Fk_MsUOM As Long
    Property UomQuantity As String
    Property Cavity As String
    Property DeliveryDate As String
    Property CycleTime As Long

End Class
#End Region