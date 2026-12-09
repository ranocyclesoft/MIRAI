Imports Dapper

Public Class MaterialRepository
    Inherits MaxfosContext

    Public Shared Function GetMaterialIdByMaterialCode(materialCode As String) As Long
        Try
            Dim query As String = "SELECT mm.Pk_MsMaterial FROM Ms_Material mm WHERE mm.MaterialCode = @materialCode"

            Dim param As New DynamicParameters
            param.Add("@materialCode", materialCode)

            Using db As IDbConnection = Connection
                Return db.Query (Of Long)(query, param, commandType := CommandType.Text).FirstOrDefault()
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("GetMaterialIdByMaterialCode", ex)
            Return 0
        End Try
    End Function

    public shared Function GetMaterialByMaterialId(materialId as integer) As Ms_Material
        Try
            Dim query As String = "SELECT * FROM Ms_Material mm WHERE mm.Pk_MsMaterial = @materialId"

            Dim param As New DynamicParameters
            param.Add("@materialId", materialId)

            Using db As IDbConnection = Connection
                Return db.Query (Of Ms_Material)(query, param, commandType := CommandType.Text).FirstOrDefault()
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("GetMaterialByMaterialId", ex)
            Return nothing
        End Try
    End Function

    Public Shared Function GetMaterialBySalesOrderCode(salesOrderCode As String) As Ms_Material
        Try
            Dim query As String = "SELECT g.Pk_MsMaterial
                                          ,g.MaterialCode
                                          ,g.MaterialName
                                          ,g.Grade
                                          ,g.Price
                                          ,g.Description
                                          ,g.Fk_CreatorUser
                                          ,g.CreatorDate
                                          ,g.Fk_EditorUser
                                          ,g.LastEditorDate
                                          ,g.isActive
                                FROM Tr_SalesOrderHeader a
                                JOIN Tr_SalesOrderDetail b ON b.FK_TrSalesOrderHeader = a.PK_TrSalesOrderHeader
                                JOIN Tr_SalesQuotationHeader c ON b.Fk_TrSalesQuotationHeader = c.Pk_TrSalesQuotationHeader
					            JOIN Ms_ItemParent d ON b.FK_MsItem = d.Pk_MsItemParent
					            JOIN Ms_ItemParentMaterial e ON e.Fk_MsItemParent = d.Pk_MsItemParent
                                JOIN Ms_Material g ON g.Pk_MsMaterial = e.Fk_MsMaterial
                                WHERE a.SalesOrderCode = @salesOrderCode"

            Dim param As New DynamicParameters
            param.Add("@salesOrderCode", salesOrderCode)

            Using db As IDbConnection = Connection
                Return db.Query(Of Ms_Material)(query, param, commandType:=CommandType.Text).FirstOrDefault()
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("GetMaterialByMaterialId", ex)
            Return Nothing
        End Try
    End Function

    Public Function GetMaterialPopUpList(searchCriteria As MsMaterialSearchCriteriaModel, ByRef errorMsg As String) As List(Of Ms_Material)
        Try
            Dim query As String = "MaterialPopUpAll_Retrieve"
            Dim param As New DynamicParameters
            param.Add("@ItemParentCode", searchCriteria.ItemParentCode)
            param.Add("@SearchTerm", searchCriteria.SearchTerm)
            'param.Add("@PkMaterialId", searchCriteria.Pk_MsMaterial)
            'param.Add("@SortColumn", searchCriteria.SortColumn)
            param.Add("@CurrentPage", searchCriteria.CurrentPage)
            param.Add("@OrderTerm", searchCriteria.SortColumn)

            Using db As IDbConnection = Connection
                Return db.Query(Of Ms_Material)(query, param, commandType:=CommandType.StoredProcedure)
            End Using

        Catch ex As Exception
            ApplicationLogger.Error("GetMaterialPopUpList", ex)
            Return New List(Of Ms_Material)
        End Try
    End Function
End Class
