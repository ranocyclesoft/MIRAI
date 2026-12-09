Imports Dapper

Public Class MsMachineRepository
    Inherits MaxfosContext

    Public Function GetMachineList(searchCriteria As MsMachineSearchCriteriaModel, ByRef errorMsg As String) As List(Of MsMachine)
        Try
            Dim query As String = "MachinePopUpAll_RetrieveAll"
            Dim param As New DynamicParameters
            param.Add("@SearchTerm", searchCriteria.SearchTerm)
            'param.Add("@CurrentPage", searchCriteria.CurrentPage)
            'param.Add("@SortColumn", searchCriteria.SortColumn)
            param.Add("@OrderTerm", searchCriteria.SortColumn)
            param.Add("@CurrentPage", searchCriteria.CurrentPage)

            Using db As IDbConnection = Connection
                Return db.Query(Of MsMachine)(query, param, commandType:=CommandType.StoredProcedure)
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("GetMachineList", ex)
            Return New List(Of MsMachine)
        End Try
    End Function

    Public Function GetMachineChamberList(searchCriteria As MsMachineSearchCriteriaModel, ByRef errorMsg As String) As List(Of MsMachineChamber)
        Try
            Dim query As String = "MachinePopUpAll_RetrieveByChamber"
            Dim param As New DynamicParameters
            param.Add("@SearchTerm", searchCriteria.SearchTerm + " AND a.isActive = 1")
            param.Add("@FkChamberId", searchCriteria.FkChamberId)
            'param.Add("@SortColumn", searchCriteria.SortColumn)
            param.Add("@OrderTerm", searchCriteria.SortColumn)
            param.Add("@CurrentPage", searchCriteria.CurrentPage)

            Using db As IDbConnection = Connection
                Return db.Query(Of MsMachineChamber)(query, param, commandType:=CommandType.StoredProcedure)
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("GetMachineList", ex)
            Return New List(Of MsMachineChamber)
        End Try
    End Function
    Public Function GetMachineAllList(searchCriteria As MsMachineSearchCriteriaModel, ByRef errorMsg As String) As List(Of MsMachineChamber)
        Try
            Dim query As String = "MachinePopUpAll_Retrieve"
            Dim param As New DynamicParameters
            'param.Add("@SearchTerm", searchCriteria.SearchTerm)
            'param.Add("@FkChamberId", searchCriteria.FkChamberId)
            'param.Add("@SortColumn", searchCriteria.SortColumn)
            param.Add("@OrderTerm", searchCriteria.SortColumn)
            param.Add("@CurrentPage", searchCriteria.CurrentPage)

            Using db As IDbConnection = Connection
                Return db.Query(Of MsMachineChamber)(query, param, commandType:=CommandType.StoredProcedure)
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("GetMachineAllList", ex)
            Return New List(Of MsMachineChamber)
        End Try
    End Function
    Public Function GetMachineListBySearch(searchCriteria As MsMachineSearchCriteriaModel, ByRef errorMsg As String) As List(Of MsMachine)
        Try
            Dim query As String = "MachinePopUp_RetrieveBySearch"
            Dim param As New DynamicParameters

            param.Add("@CurrentPage", searchCriteria.CurrentPage)
            param.Add("@SortColumn", searchCriteria.SortColumn)
            param.Add("@SortOrder", searchCriteria.SortOrder)
            param.Add("@SearchValue", searchCriteria.SearchValue)

            Using db As IDbConnection = Connection
                Return db.Query(Of MsMachine)(query, param, commandType:=CommandType.StoredProcedure)
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("GetMachineListBySearch", ex)
            Return New List(Of MsMachine)
        End Try
    End Function
    Public Function GetMachineById(id As Long) As MsMachine
        Try
            Dim sql As String =
                    "SELECT * FROM Ms_ChamberMachineDetail mm WHERE mm.Pk_MsMachineChamber = @PkMachineId"
            Dim params As New DynamicParameters
            params.Add("@PkMachineId", id)

            Using db As IDbConnection = Connection
                Return db.Query(Of MsMachine)(sql, params).FirstOrDefault()
            End Using
        Catch ex As Exception
            ApplicationLogger.Error("GetMachineById", ex)
            Return New MsMachine()
        End Try
    End Function

    Public Shared Function GetMachineByCode(Code As String) As MsMachineChamber
        Try
            Dim sql As String =
                    "SELECT * FROM Ms_ChamberMachineDetail mm WHERE mm.MachineCode = @MachineCode"
            Dim params As New DynamicParameters
            params.Add("@MachineCode", Code)

            Using db As IDbConnection = Connection
                Return db.Query(Of MsMachineChamber)(sql, params).FirstOrDefault()
            End Using
        Catch ex As Exception
            ApplicationLogger.Error("GetMachineByCode", ex)
            Return New MsMachineChamber()
        End Try
    End Function
End Class
