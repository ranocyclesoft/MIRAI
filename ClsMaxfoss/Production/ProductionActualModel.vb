Imports System.Text

Public Class ProductionActualModel
    Inherits MaxfosContext
    Public Property RowNumber As Integer
    Public Property Pk_TrProductionActualHeader As Integer
    Public Property ProductionActualType As String
    Public Property ProductionActualCode As String
    Public Property ProductionActualProcess As String
    Public Property WorkOrderCode As String

    Public Property ItemName As String
    Public Property MaterialCode As String
    Public Property MaterialName As String
    Public Property Grade As String

    Public Property ToolingMale As String
    Public Property ToolingFemale As String

    Public Property ChamberCode As String
    Public Property MC As String
    
    Public Property StartDate As String
    Public Property StartTime As String

    public property Status as string
    public property Remarks as string
    
    Public Property TotalRows As Integer

End Class

Public Class ProductionActualSearchCriteria
    Inherits MaxfosContext
    Public Property ProductionActualCode As String
    Public Property ProdActualStartDateTime As DateTime?
    Public Property ProdActualFinishDateTime As DateTime?

    Public Property CurrentPage As Integer = 1
    Public Property SortColumn As String = "ProductionActualCode"
    Public Property SortOrder As String = "DESC"
    Public Property FkCreatorUserId As Long

    Public Function GetXmlFilter() As String
        Dim sb As New StringBuilder

        If Not ProductionActualCode Is Nothing Then
            sb.Append($"<{NameOf(ProductionActualCode)}>{ProductionActualCode}</{NameOf(ProductionActualCode)}>")
        End If

        If Not ProdActualStartDateTime Is Nothing Then
            sb.Append($"<{NameOf(ProdActualStartDateTime)}>{ProdActualStartDateTime}</{NameOf(ProdActualStartDateTime)}>")
        End If

        If Not ProdActualFinishDateTime Is Nothing Then
            sb.Append($"<{NameOf(ProdActualFinishDateTime)}>{ProdActualFinishDateTime}</{NameOf(ProdActualFinishDateTime)}>")
        End If

        Return sb.ToString()
    End Function
End Class
