Imports Dapper

Public Class ItemRepository
    Inherits MaxfosContext

    Public Function GetItemParentList(searchCriteria As MsItemParentSearchCriteriaModel, ByRef errorMsg As String) As List(Of MsItemParent)
        Try
            Dim query As String = "ItemParent_RetrieveAll"
            Dim param As New DynamicParameters
            param.Add("@SearchTerm", searchCriteria.SearchTerm)
            'param.Add("@FkChamberId", searchCriteria.FkChamberId)
            'param.Add("@SortColumn", searchCriteria.SortColumn)
            param.Add("@OrderTerm", searchCriteria.SortColumn)
            param.Add("@CurrentPage", searchCriteria.CurrentPage)

            Using db As IDbConnection = Connection
                Return db.Query(Of MsItemParent)(query, param, commandType:=CommandType.StoredProcedure)
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("GetItemParentList", ex)
            Return New List(Of MsItemParent)
        End Try
    End Function
    Public Function GetItemParentListBySearch(searchCriteria As MsItemParentSearchCriteriaModel, ByRef errorMsg As String) As List(Of MsItemParent)
        Try
            Dim query As String = "ItemParent_GetDataBySearch"
            Dim param As New DynamicParameters

            param.Add("@CurrentPage", searchCriteria.CurrentPage)
            param.Add("@SortColumn", searchCriteria.SortColumn)
            param.Add("@SortOrder", searchCriteria.SortOrder)
            param.Add("@SearchValue", searchCriteria.SearchValue)

            Using db As IDbConnection = Connection
                Return db.Query(Of MsItemParent)(query, param, commandType:=CommandType.StoredProcedure)
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("GetItemParentListBySearch", ex)
            Return New List(Of MsItemParent)
        End Try
    End Function
    Public Function GetItemParentIdByItemCode(itemCode As String) As Long
        Try
            Dim query As String = "SELECT mip.Pk_MsItemParent FROM Ms_ItemParent mip WHERE mip.ItemParentCode = @ItemCode"

            Dim param As New DynamicParameters
            param.Add("@ItemCode", itemCode)

            Using db As IDbConnection = Connection
                Return db.Query(Of Long)(query, param, commandType:=CommandType.Text).FirstOrDefault()
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("GetItemParentIdByItemCode", ex)
            Return 0
        End Try
    End Function


    Public Shared Function GetItemParentByItemCode(itemCode As String) As MsItemParent
        Try
            Dim query As String = "SELECT *
                                    FROM Ms_ItemParent mip
                                    WHERE mip.ItemParentCode = @ItemParentCode"

            Dim param As New DynamicParameters
            param.Add("@ItemParentCode", itemCode)

            Using db As IDbConnection = Connection
                Return db.Query(Of MsItemParent)(query, param, commandType:=CommandType.Text).FirstOrDefault()
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("GetItemParentByItemCode", ex)
            Return Nothing
        End Try
    End Function
    Public Shared Function GetItemParentByItemName(itemName As String) As MsItemParent
        Try
            Dim query As String = "SELECT *
                                    FROM Ms_ItemParent mip
                                    WHERE mip.ItemParentName = @ItemParentName"

            Dim param As New DynamicParameters
            param.Add("@ItemParentName", itemName)

            Using db As IDbConnection = Connection
                Return db.Query(Of MsItemParent)(query, param, commandType:=CommandType.Text).FirstOrDefault()
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("GetItemParentByItemName", ex)
            Return Nothing
        End Try
    End Function
    Public Shared Function GetItemCategoryById(id As Long) As MsItemCategory
        Try
            Dim query As String = "SELECT *
                                    FROM Ms_ItemCategory mic
                                    WHERE mic.Pk_MsItemCategory = @ItemCategoryId"

            Dim param As New DynamicParameters
            param.Add("@ItemCategoryId", id)

            Using db As IDbConnection = Connection
                Return db.Query(Of MsItemCategory)(query, param, commandType:=CommandType.Text).FirstOrDefault()
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("GetItemCategoryById", ex)
            Return Nothing
        End Try
    End Function
End Class
