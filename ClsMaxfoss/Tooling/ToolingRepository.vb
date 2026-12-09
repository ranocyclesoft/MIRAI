Imports Dapper

Public Class ToolingRepository
    Inherits MaxfosContext

    Public Shared Function GetToolingIdByToolingName(toolingMale As String) As Long
        Try
            Dim query As String = "Select mth.Pk_MsToolingHeader FROM Ms_ToolingHeader mth WHERE mth.ToolingName = @toolingName"

            Dim param As New DynamicParameters
            param.Add("@toolingName", toolingMale)

            Using db As IDbConnection = Connection
                Return db.Query(Of Long)(query, param, commandType:=CommandType.Text).FirstOrDefault()
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("GetToolingIdByToolingName", ex)
            Return 0
        End Try
    End Function

    Public Shared Function GetToolingHeaderById(id As Long) As MsToolingHeader
        Try
            Dim query As String = "Select mth.* FROM Ms_ToolingHeader mth WHERE mth.Pk_MsToolingHeader = @Id"

            Dim param As New DynamicParameters
            param.Add("@Id", id)

            Using db As IDbConnection = Connection
                Return db.Query(Of MsToolingHeader)(query, param, commandType:=CommandType.Text).FirstOrDefault()
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("GetToolingHeaderById", ex)
            Return Nothing
        End Try
    End Function

    Public Shared Function GetToolingHeaderByIdMale(id As String) As MsToolingHeader
        Try
            Dim query As String = "Select mth.* FROM Ms_ToolingFGDetail ntd
                                    inner join Ms_ToolingHeader mth  on ntd.Fk_MsToolingHeader = mth.Pk_MsToolingHeader
                                    inner join Ms_ItemParent tlo on ntd.ItemParentCode = tlo.ItemParentCode
                                    WHERE tlo.ItemParentCode = @Id and mth.ToolingGender='Male'"

            Dim param As New DynamicParameters
            param.Add("@Id", id)

            Using db As IDbConnection = Connection
                Return db.Query(Of MsToolingHeader)(query, param, commandType:=CommandType.Text).FirstOrDefault()
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("GetToolingHeaderById", ex)
            Return Nothing
        End Try
    End Function
    Public Shared Function GetToolingHeaderByIdFemale(id As String) As MsToolingHeader
        Try
            Dim query As String = "Select mth.* FROM Ms_ToolingFGDetail ntd
                                    inner join Ms_ToolingHeader mth  on ntd.Fk_MsToolingHeader = mth.Pk_MsToolingHeader
                                    inner join Ms_ItemParent tlo on ntd.ItemParentCode = tlo.ItemParentCode
                                    WHERE ntd.ItemParentCode  = @Id and mth.ToolingGender='Female'"

            Dim param As New DynamicParameters
            param.Add("@Id", id)

            Using db As IDbConnection = Connection
                Return db.Query(Of MsToolingHeader)(query, param, commandType:=CommandType.Text).FirstOrDefault()
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("GetToolingHeaderById", ex)
            Return Nothing
        End Try
    End Function

    Public Function GetToolingDataList(searchCriteria As MsToolingSearchCriteriaModel, ByRef errorMsg As String) As List(Of MsToolingHeader)
        Try
            Dim query As String = "ToolingPopUpAll_ByItem" '"ToolingPopUpAll_RetrieveAll"
            Dim param As New DynamicParameters
            param.Add("@SearchTerm", searchCriteria.SearchTerm)
            param.Add("@SortColumn", searchCriteria.SortColumn)
            param.Add("@SortOrder", searchCriteria.SortOrder)
            param.Add("@ToolingType", searchCriteria.ToolingType)
            param.Add("@ItemParent ", searchCriteria.Itemparent)

            Using db As IDbConnection = Connection
                Return db.Query(Of MsToolingHeader)(query, param, commandType:=CommandType.StoredProcedure)
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("GetToolingDataList", ex)
            Return New List(Of MsToolingHeader)
        End Try
    End Function

End Class
