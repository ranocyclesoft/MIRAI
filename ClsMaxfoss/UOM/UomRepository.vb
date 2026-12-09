Imports Dapper

Public Class UomRepository
    Inherits MaxfosContext

    Public Shared Function GetUomIdByUomName(uomQtyName As String) As Long
        Try
            Dim query As String = "SELECT mum.pk_MsUoM FROM Ms_UoM mum WHERE mum.UoMName = @uomQtyName "

            Dim param As New DynamicParameters
            param.Add("@uomQtyName", uomQtyName)

            Using db As IDbConnection = Connection
                Return db.Query(Of Long)(query, param, commandType:=CommandType.Text).FirstOrDefault()
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("GetUomIdByUomName", ex)
            Return 0
        End Try
    End Function

    Public Shared Function GetMsUomById(id As Long) As MsUom
        Try
            Dim query As String = "SELECT *
                                    FROM Ms_UoM mum
                                    WHERE mum.pk_MsUoM = @Id"

            Dim param As New DynamicParameters
            param.Add("@Id", id)

            Using db As IDbConnection = Connection
                Return db.Query(Of MsUom)(query, param, commandType:=CommandType.Text).FirstOrDefault()
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("GetMsUomById", ex)
            Return Nothing
        End Try
    End Function
End Class
