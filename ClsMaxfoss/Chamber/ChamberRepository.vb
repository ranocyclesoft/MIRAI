Imports Dapper

Public Class ChamberRepository
    Inherits MaxfosContext

    Public Function GetChamberById(id As Integer) As MsChamber
        Try
            Dim sql As String = "SELECT * FROM Ms_Chamber WHERE Pk_MsChamber = @PkChamberId"
            Dim params As New DynamicParameters
            params.Add("@PkChamberId", id)

            Using db As IDbConnection = Connection
                Return db.Query(Of MsChamber)(sql, params, commandType:=CommandType.Text).FirstOrDefault()
            End Using
        Catch ex As Exception
            ApplicationLogger.Error("GetChamberById", ex)
            Return New MsChamber()
        End Try
    End Function

    Public Function GetChamberByCode(code As String) As MsChamber
        Try
            Dim sql As String = "SELECT * FROM Ms_Chamber WHERE ChamberCode =@ChamberCode"
            Dim params As New DynamicParameters
            params.Add("@ChamberCode", code)

            Using db As IDbConnection = Connection
                Return db.Query(Of MsChamber)(sql, params, commandType:=CommandType.Text).FirstOrDefault()
            End Using
        Catch ex As Exception
            ApplicationLogger.Error("GetChamberById", ex)
            Return New MsChamber()
        End Try
    End Function

    Public Function GetChamberByTooling(idTooling As Integer) As MsChamber
        Try
            Dim sql As String = "SELECT * FROM Ms_Chamber WHERE ChamberCode =@ChamberCode"
            Dim params As New DynamicParameters
            params.Add("@ChamberCode", idTooling)

            Using db As IDbConnection = Connection
                Return db.Query(Of MsChamber)(sql, params, commandType:=CommandType.Text).FirstOrDefault()
            End Using
        Catch ex As Exception
            ApplicationLogger.Error("GetChamberById", ex)
            Return New MsChamber()
        End Try
    End Function
End Class