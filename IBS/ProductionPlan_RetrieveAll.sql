USE IBSMIRAI
GO

ALTER PROC dbo.ProductionPlan_RetrieveAll (@searchTerm VARCHAR(500) = '',
@currentPage INT = 1,
@sortColumn VARCHAR(255) = 'ProductionPlanProcess',
@sortOrder VARCHAR(10) = 'ASC',
@creatorUserId BIGINT = 1)
AS

  --set Default Rows per Page
  DECLARE @rowsPerPage INT = 50

  --Extract Search Term
  DECLARE @xml XML = @searchTerm;
  DECLARE @filter_prodplancode VARCHAR(255);
  DECLARE @filter_prodstartdate DATETIME;
  DECLARE @filter_prodenddate DATETIME;

  SELECT @filter_prodplancode = LTRIM(RTRIM(x.value('ProductionPlanCode[1]', 'VARCHAR(100)')))
        ,@filter_prodstartdate
         = CAST(CONVERT(
         VARCHAR(10),
         CONVERT(DATETIME, LTRIM(RTRIM(x.value('StartDate[1]', 'VARCHAR(255)'))), 103),
         23
         ) AS DATETIME)
        ,@filter_prodenddate
         = CAST(CONVERT(VARCHAR(10), CONVERT(DATETIME, LTRIM(RTRIM(x.value('EndDate[1]', 'VARCHAR(255)'))), 103), 23) AS DATETIME)
  FROM @xml.nodes('/') mx (x);
  --Extract Search Term

  SELECT ROW_NUMBER() OVER (ORDER BY @sortColumn) AS RowNumber
        ,T.*
        ,COUNT(*) OVER () AS TotalRows
  FROM (SELECT
      a.Pk_TrProductionPlan
     ,a.ProductionPlanCode
     ,a.ProductionPlanProcess
     ,d.SalesOrderCode
     ,e.CustName AS Customer
     ,f.ItemParentName AS ItemName
     ,i.MaterialCode
     ,i.MaterialName
     ,i.Grade
     ,a.Quantity
     ,g.MachineCode AS Unit
     ,j.ToolingCode AS ToolingMale
     ,l.ToolingCode AS ToolingFemale
     ,k.ChamberCode
     ,h.AssetRegistrationCode AS MC
     ,a.Cavity
     ,a.CycleTime
     ,a.ProdPlanStartDateTime
     ,FORMAT(a.ProdPlanStartDateTime, 'dd-MMM-yyyy') AS StartDate
     ,FORMAT(a.ProdPlanStartDateTime, 'HH:mm:ss') AS StartTime
     ,a.ProdPlanFinishDateTime
     ,FORMAT(a.ProdPlanFinishDateTime, 'dd-MMM-yyyy') AS FinishDate
     ,FORMAT(a.ProdPlanFinishDateTime, 'HH:mm:ss') AS FinishTime
     ,a.TotalTime
     ,a.DeliveryDate
     ,a.Remarks
    FROM Tr_ProductionPlan a
    INNER JOIN Ms_Branch b
      ON a.Fk_MsPlant = b.pk_MsBranch
    INNER JOIN Tr_SalesOrderDetail c
      ON a.Fk_TrSalesOrder = c.PK_TrSalesOrderDetail
    INNER JOIN Tr_SalesOrderHeader d
      ON c.FK_TrSalesOrderHeader = d.PK_TrSalesOrderHeader
    INNER JOIN Ms_Customer e
      ON a.Fk_MsCustomer = e.Pk_MsCustomer
    INNER JOIN Ms_ItemParent f
      ON a.Fk_MsItem = f.Pk_MsItemParent
    INNER JOIN Ms_Machine g
      ON a.Fk_MsMachine = g.Pk_MsMachine
    LEFT JOIN Tr_AssetRegistration h
      ON g.Fk_TrAssetRegistration = h.Pk_TrAssetRegistration
    LEFT JOIN dbo.Ms_Material i
      ON a.Fk_MsMaterial = i.Pk_MsMaterial
    LEFT JOIN dbo.Ms_ToolingHeader j
      ON a.Fk_MsMaleTooling = j.Pk_MsToolingHeader
    INNER JOIN dbo.Ms_Chamber k
      ON a.Fk_MsSteamChamber = k.Pk_MsChamber
    LEFT JOIN dbo.Ms_ToolingHeader l
      ON a.Fk_MsFemaleTooling = l.Pk_MsToolingHeader
    WHERE a.isActive = 1
    AND a.Fk_CreatorUser = @creatorUserId) T
  WHERE 1 = 1
  ----------------------------------------------
  AND ISNULL(T.ProductionPlanCode, '') LIKE CASE WHEN ISNULL(@filter_prodplancode, '') <> '' THEN '%' + @filter_prodplancode + '%' ELSE ISNULL(T.ProductionPlanCode, '')
  END
  AND T.ProdPlanStartDateTime = CASE WHEN ISNULL(@filter_prodstartdate, '1900-01-01') <> '1900-01-01' THEN FORMAT(@filter_prodstartdate, 'yyyy-MM-dd') ELSE T.ProdPlanStartDateTime
  END
  AND T.ProdPlanFinishDateTime = CASE WHEN ISNULL(@filter_prodenddate, '1900-01-01') <> '1900-01-01' THEN FORMAT(@filter_prodenddate, 'yyyy-MM-dd') ELSE T.ProdPlanFinishDateTime
  END
  ----------------------------------------------
  ORDER BY
  ----------------------------------------------
  CASE WHEN @sortOrder <> 'ASC' THEN '' WHEN @sortColumn = 'ProductionPlanProcess' THEN ProductionPlanProcess
  END ASC,
  CASE WHEN @sortOrder <> 'ASC' THEN '' WHEN @sortColumn = 'SalesOrderCode' THEN SalesOrderCode
  END ASC,
  CASE WHEN @sortOrder <> 'ASC' THEN '' WHEN @sortColumn = 'Customer' THEN Customer
  END ASC,
  CASE WHEN @sortOrder <> 'ASC' THEN '' WHEN @sortColumn = 'ItemName' THEN ItemName
  END ASC,
  CASE WHEN @sortOrder <> 'ASC' THEN '' WHEN @sortColumn = 'MaterialCode' THEN MaterialCode
  END ASC,
  CASE WHEN @sortOrder <> 'ASC' THEN '' WHEN @sortColumn = 'MaterialName' THEN MaterialName
  END ASC,
  CASE WHEN @sortOrder <> 'ASC' THEN '' WHEN @sortColumn = 'Grade' THEN Grade
  END ASC,
  CASE WHEN @sortOrder <> 'ASC' THEN 0 WHEN @sortColumn = 'Quantity' THEN Quantity
  END ASC,
  CASE WHEN @sortOrder <> 'ASC' THEN '' WHEN @sortColumn = 'Unit' THEN Unit
  END ASC,
  CASE WHEN @sortOrder <> 'ASC' THEN '' WHEN @sortColumn = 'ToolingMale' THEN ToolingMale
  END ASC,
  CASE WHEN @sortOrder <> 'ASC' THEN '' WHEN @sortColumn = 'ToolingFemale' THEN ToolingFemale
  END ASC,
  CASE WHEN @sortOrder <> 'ASC' THEN '' WHEN @sortColumn = 'ChamberCode' THEN ChamberCode
  END ASC,
  CASE WHEN @sortOrder <> 'ASC' THEN '' WHEN @sortColumn = 'MC' THEN MC
  END ASC,
  CASE WHEN @sortOrder <> 'ASC' THEN 0 WHEN @sortColumn = 'Cavity' THEN Cavity
  END ASC,
  CASE WHEN @sortOrder <> 'ASC' THEN 0 WHEN @sortColumn = 'CycleTime' THEN CycleTime
  END ASC,
  CASE WHEN @sortOrder <> 'ASC' THEN '' WHEN @sortColumn = 'StartDate' THEN StartDate
  END ASC,
  CASE WHEN @sortOrder <> 'ASC' THEN '' WHEN @sortColumn = 'StartTime' THEN StartTime
  END ASC,
  CASE WHEN @sortOrder <> 'ASC' THEN '' WHEN @sortColumn = 'FinishDate' THEN FinishDate
  END ASC,
  CASE WHEN @sortOrder <> 'ASC' THEN '' WHEN @sortColumn = 'FinishTime' THEN FinishTime
  END ASC,
  CASE WHEN @sortOrder <> 'ASC' THEN 0 WHEN @sortColumn = 'TotalTime' THEN TotalTime
  END ASC,
  CASE WHEN @sortOrder <> 'ASC' THEN '' WHEN @sortColumn = 'DeliveryDate' THEN DeliveryDate
  END ASC,
  ----------------------------------------------
  CASE WHEN @sortOrder <> 'DESC' THEN '' WHEN @sortColumn = 'ProductionPlanProcess' THEN ProductionPlanProcess
  END DESC,
  CASE WHEN @sortOrder <> 'DESC' THEN '' WHEN @sortColumn = 'SalesOrderCode' THEN SalesOrderCode
  END DESC,
  CASE WHEN @sortOrder <> 'DESC' THEN '' WHEN @sortColumn = 'Customer' THEN Customer
  END DESC,
  CASE WHEN @sortOrder <> 'DESC' THEN '' WHEN @sortColumn = 'ItemName' THEN ItemName
  END DESC,
  CASE WHEN @sortOrder <> 'DESC' THEN '' WHEN @sortColumn = 'MaterialCode' THEN MaterialCode
  END DESC,
  CASE WHEN @sortOrder <> 'DESC' THEN '' WHEN @sortColumn = 'MaterialName' THEN MaterialName
  END DESC,
  CASE WHEN @sortOrder <> 'DESC' THEN '' WHEN @sortColumn = 'Grade' THEN Grade
  END DESC,
  CASE WHEN @sortOrder <> 'DESC' THEN 0 WHEN @sortColumn = 'Quantity' THEN Quantity
  END DESC,
  CASE WHEN @sortOrder <> 'DESC' THEN '' WHEN @sortColumn = 'Unit' THEN Unit
  END DESC,
  CASE WHEN @sortOrder <> 'DESC' THEN '' WHEN @sortColumn = 'ToolingMale' THEN ToolingMale
  END DESC,
  CASE WHEN @sortOrder <> 'DESC' THEN '' WHEN @sortColumn = 'ToolingFemale' THEN ToolingFemale
  END DESC,
  CASE WHEN @sortOrder <> 'DESC' THEN '' WHEN @sortColumn = 'ChamberCode' THEN ChamberCode
  END DESC,
  CASE WHEN @sortOrder <> 'DESC' THEN '' WHEN @sortColumn = 'MC' THEN MC
  END DESC,
  CASE WHEN @sortOrder <> 'DESC' THEN 0 WHEN @sortColumn = 'Cavity' THEN Cavity
  END DESC,
  CASE WHEN @sortOrder <> 'DESC' THEN 0 WHEN @sortColumn = 'CycleTime' THEN CycleTime
  END DESC,
  CASE WHEN @sortOrder <> 'DESC' THEN '' WHEN @sortColumn = 'StartDate' THEN StartDate
  END DESC,
  CASE WHEN @sortOrder <> 'DESC' THEN '' WHEN @sortColumn = 'StartTime' THEN StartTime
  END DESC,
  CASE WHEN @sortOrder <> 'DESC' THEN '' WHEN @sortColumn = 'FinishDate' THEN FinishDate
  END DESC,
  CASE WHEN @sortOrder <> 'DESC' THEN '' WHEN @sortColumn = 'FinishTime' THEN FinishTime
  END DESC,
  CASE WHEN @sortOrder <> 'DESC' THEN 0 WHEN @sortColumn = 'TotalTime' THEN TotalTime
  END DESC,
  CASE WHEN @sortOrder <> 'DESC' THEN '' WHEN @sortColumn = 'DeliveryDate' THEN DeliveryDate
  END DESC OFFSET (@currentPage - 1) * @rowsPerPage ROWS FETCH NEXT @rowsPerPage ROWS ONLY;
GO
