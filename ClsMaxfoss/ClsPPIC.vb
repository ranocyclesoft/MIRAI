Imports System.Data.SqlClient
Imports System.Configuration

Public Class ClsPPIC
    Dim _IBSConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString()
    'Tooling'
    Dim _Pk_MsToolingheader As Int64
    Dim _ToolingCode As String
    Dim _ToolingName As String
    Dim _ToolingMaleFemale As String
    Dim _ToolingType As String
    Dim _ToolingDate As Date
    Dim _ToolingStartDate As Date
    Dim _ToolingFinishDate As Date
    Dim _Fk_MsCustomerTooling As Int64
    Dim _CustomerCodeTooling As String

    Public ReadOnly Property RetrieveMoulding(dsData As DataSet, strErrorMessage As String) As Boolean
        Get
            Throw New NotImplementedException()
        End Get
    End Property

    Dim _CustomerNameTooling As String
    Dim _Fk_MsItemTooling As Int64
    Dim _ItemCodeTooling As String
    Dim _ItemNameTooling As String
    Dim _ItemCategoryTooling As String
    Dim _PartNumberTooling As String

    Public ReadOnly Property RetrieveMouldings(dsData As DataSet, strErrorMessage As String) As Boolean
        Get
            Throw New NotImplementedException()
        End Get
    End Property

    Dim _Fk_MsMachineTooling As Int64
    Dim _MachineTooling As String
    Dim _Cavity As Integer
    Dim _Category As String
    Dim _dtTooling As DataTable
    Dim _Pk_MsToolingDetail As Int64
    Dim _ToolingDetailName As String
    Dim _DimensionLengthTooling As Decimal
    Dim _DimensionWidthTooling As Decimal
    Dim _DimensionHeightTooling As Decimal
    Dim _Fk_UomDimensionTooling As Int64
    Dim _UomDimensionTooling As String
    Dim _Total As Integer
    Dim _Fk_UomTotal As Int64
    Dim _UomTotal As String
    Dim _ToolingDescription As String
    Dim _PICByTooling As Int64
    Dim _PICDateTooling As DateTime
    Dim _PageTooling As String
    Dim _TypeTooling As String
    Dim _DescriptionTooling As String
    Dim _SearchTermTooling As String
    Dim _CurrentPageTooling As Integer
    Dim _ResultTooling As Integer
    Dim _ResultToolingAuto As String
    Dim _OrderTermTooling As String
    Dim _strSearch1Tooling As String
    Dim _strSearch2Tooling As String
    Dim _strSearch3Tooling As String
    Dim _strSearch4Tooling As String
    Dim _Fk_CreatorUserTooling As Int64
    Dim _ToolingGender As String
    'Chamber'
    Dim _PkChamber As Int64
    Dim _SearchTermChamber As String
    Dim _CurrentPageChamber As Integer
    Dim _ChamberLength As Decimal
    Dim _ChamberWidth As Decimal
    Dim _ChamberHeight As Decimal
    Dim _Fk_UomDimensionChamber As Int64
    Dim _UomDimensionChamber As String
    Dim _ResultChamber As Integer
    Dim _OrderTermChamber As String
    Dim _strSearch1Chamber As String
    Dim _strSearch2Chamber As String
    Dim _Chambername As String
    Dim _ChamberCode As String
    Dim _PICChamber As Int64
    Dim _PICDateChamber As DateTime
    Dim _DescriptionChamber As String
    Dim _PageChamber As String
    Dim _PICByChamber As Int64
    Dim _TypeChamber As String

    'Rack'
    Dim _PkRack As Int64
    Dim _SearchTerm As String
    Dim _CurrentPageRack As Integer
    Dim _Fk_BranchArea As Int64

    Public ReadOnly Property RetrieveMouldingSearch(dsData As DataSet, strErrorMessage As String) As Boolean
        Get
            Throw New NotImplementedException()
        End Get
    End Property

    Dim _BranchNameArea As String
    Dim _Result As Integer
    Dim _OrderTerm As String
    Dim _strSearch1 As String
    Dim _strSearch2 As String
    Dim _Rackname As String
    Dim _RackCode As String
    Dim _PICBranch As Int64
    Dim _FkBranchArea As Int64
    Dim _PICDateRack As DateTime
    Dim _isActive As Boolean
    Dim _Description As String
    Dim _Fk_Area As Int64
    Dim _Fk_Branch As Int64
    Dim _TypeRack As String
    Dim _PageRack As String
    Dim _VolumeLengthRack As Decimal
    Dim _VolumeWidthRack As Decimal
    Dim _VolumeHeightRack As Decimal
    Dim _Fk_UomVolumeRack As Int64
    Dim _UomVolumeRack As String
    Dim _Remarks As String
    Dim _PICByRack As Int64
    'Area'
    Dim _PkArea As Int64
    Dim _SearchTermArea As String
    Dim _ResultArea As Integer
    Dim _OrderTermArea As String
    Dim _strSearch1Area As String
    Dim _strSearch2Area As String
    Dim _AreaName As String
    Dim _AreaCode As String
    Dim _PICByArea As Int64
    Dim _PICDateArea As DateTime
    Dim _Fk_MsWarehouseArea As Int64
    Dim _TypeArea As String
    Dim _PageArea As String
    Dim _VolumeArea As Integer
    Dim _DescriptionArea As String
    Dim _DescriptionArea1 As String
    Dim _DescriptionRack As String
    Dim _CurrentPageArea As Integer

    'Warehouse'
    Dim _PKGudang As Int64
    Dim _SearchTermGudang As String
    Dim _CurrentPageGudang As Integer
    Dim _ResultGudang As Integer
    Dim _OrderTermGudang As String
    Dim _strSearch1Gudang As String
    Dim _strSearch2Gudang As String
    Dim _strSearch3Gudang As String
    Dim _strSearch4Gudang As String
    Dim _Warehousename As String
    Dim _WarehouseCode As String
    Dim _PICDateGudang As DateTime
    Dim _WarehouseNameArea As String
    Dim _BranchNameGudang As String
    Dim _DescriptionGudang As String
    Dim _FK_BranchGudang As Int64
    Dim _TypeGudang As String
    Dim _PageGudang As String
    Dim _PICByGudang As Int64
    Dim _VolumeLengthGudang As Decimal
    Dim _VolumeWidthGudang As Decimal
    Dim _VolumeHeightGudang As Decimal
    Dim _Fk_UomVolumeGudang As Int64
    Dim _UomVolumeGudang As String
    Dim _FKCoaGudang As Int64
    Dim _CoaGudang As String
    Dim _WarehouseType As String

    'UOM'
    Dim _PkUOM As Int64
    Dim _UOMCode As String
    Dim _UOMName As String
    Dim _UOMConversion As Int64
    Dim _UOMNameConversion As String
    Dim _UOMConversionValue As Decimal
    Dim _DescriptionUOM As String
    Dim _SearchTermUOM As String
    Dim _ResultUOM As Integer
    Dim _OrderTermUOM As String
    Dim _strSearch1UOM As String
    Dim _strSearch2UOM As String
    Dim _PICByUOM As Int64
    Dim _PICDateUOM As DateTime
    Dim _dtUOM As DataTable
    Dim _TypeUOM As String
    Dim _PageUOM As String
    Dim _CurrentPageUOM As Integer

    'Finished Goods Category'
    Dim _PkFinishedGoodsCategory As Int64
    Dim _SearchTermFinishedGoodsCategory As String
    Dim _CurrentPageFinishedGoodsCategory As Integer
    Dim _ResultFinishedGoodsCategory As Integer
    Dim _OrderTermFinishedGoodsCategory As String
    Dim _strSearch1FinishedGoodsCategory As String
    Dim _strSearch2FinishedGoodsCategory As String

    Public ReadOnly Property CreateAccessTrailMoulding(strErrorMessage As String) As Boolean
        Get
            Throw New NotImplementedException()
        End Get
    End Property

    Dim _FinishedGoodsCategoryname As String
    Dim _FinishedGoodsCategoryCode As String
    Dim _PICFinishedGoodsCategory As Int64
    Dim _PICDateFinishedGoodsCategory As DateTime
    Dim _isActiveFinishedGoodsCategory As Boolean
    Dim _DescriptionFinishedGoodsCategory As String
    Dim _TypeFinishedGoodsCategory As String
    Dim _PageFinishedGoodsCategory As String
    Dim _RemarksFinishedGoodsCategory As String
    Dim _PICByFinishedGoodsCategory As Int64
    'Raw Material Category'
    Dim _PkRawMaterialCategory As Int64
    Dim _SearchTermRawMaterialCategory As String
    Dim _CurrentPageRawMaterialCategory As Integer
    Dim _ResultRawMaterialCategory As Integer
    Dim _OrderTermRawMaterialCategory As String
    Dim _strSearch1RawMaterialCategory As String
    Dim _strSearch2RawMaterialCategory As String
    Dim _RawMaterialCategoryname As String
    Dim _RawMaterialCategoryCode As String
    Dim _PICRawMaterialCategory As Int64
    Dim _PICDateRawMaterialCategory As DateTime
    Dim _isActiveRawMaterialCategory As Boolean
    Dim _DescriptionRawMaterialCategory As String
    Dim _TypeRawMaterialCategory As String
    Dim _PageRawMaterialCategory As String
    Dim _RemarksRawMaterialCategory As String
    Dim _PICByRawMaterialCategory As Int64
    'Supporting Material Category'
    Dim _PkSupportingMaterialCategory As Int64
    Dim _SearchTermSupportingMaterialCategory As String
    Dim _CurrentPageSupportingMaterialCategory As Integer
    Dim _ResultSupportingMaterialCategory As Integer
    Dim _OrderTermSupportingMaterialCategory As String
    Dim _strSearch1SupportingMaterialCategory As String
    Dim _strSearch2SupportingMaterialCategory As String
    Dim _SupportingMaterialCategoryname As String
    Dim _SupportingMaterialCategoryCode As String
    Dim _PICSupportingMaterialCategory As Int64
    Dim _PICDateSupportingMaterialCategory As DateTime
    Dim _isActiveSupportingMaterialCategory As Boolean
    Dim _DescriptionSupportingMaterialCategory As String
    Dim _TypeSupportingMaterialCategory As String
    Dim _PageSupportingMaterialCategory As String
    Dim _RemarksSupportingMaterialCategory As String
    Dim _PICBySupportingMaterialCategory As Int64
    'Supporting Material Sub Category'
    Dim _PkSupportingMaterialSubCategory As Int64
    Dim _SearchTermSupportingMaterialSubCategory As String
    Dim _CurrentPageSupportingMaterialSubCategory As Integer
    Dim _ResultSupportingMaterialSubCategory As Integer
    Dim _OrderTermSupportingMaterialSubCategory As String
    Dim _strSearch1SupportingMaterialSubCategory As String
    Dim _strSearch2SupportingMaterialSubCategory As String
    Dim _SupportingMaterialSubCategoryname As String
    Dim _SupportingMaterialSubCategoryCode As String
    Dim _PICSupportingMaterialSubCategory As Int64
    Dim _PICDateSupportingMaterialSubCategory As DateTime
    Dim _isActiveSupportingMaterialSubCategory As Boolean
    Dim _DescriptionSupportingMaterialSubCategory As String
    Dim _TypeSupportingMaterialSubCategory As String
    Dim _PageSupportingMaterialSubCategory As String
    Dim _RemarksSupportingMaterialSubCategory As String
    Dim _PICBySupportingMaterialSubCategory As Int64
    Dim _fksupportingmaterial As Int64
    Dim _fkSubSupportingMaterial As String
    'Finished Good Sub Category'
    Dim _PkFinishedGoodSubCategory As Int64
    Dim _SearchTermFinishedGoodSubCategory As String
    Dim _CurrentPageFinishedGoodSubCategory As Integer
    Dim _ResultFinishedGoodSubCategory As Integer
    Dim _OrderTermFinishedGoodSubCategory As String
    Dim _strSearch1FinishedGoodSubCategory As String
    Dim _strSearch2FinishedGoodSubCategory As String
    Dim _FinishedGoodSubCategoryname As String
    Dim _FinishedGoodSubCategoryCode As String
    Dim _PICFinishedGoodSubCategory As Int64
    Dim _PICDateFinishedGoodSubCategory As DateTime
    Dim _isActiveFinishedGoodSubCategory As Boolean
    Dim _DescriptionFinishedGoodSubCategory As String
    Dim _TypeFinishedGoodSubCategory As String
    Dim _PageFinishedGoodSubCategory As String
    Dim _RemarksFinishedGoodSubCategory As String
    Dim _PICByFinishedGoodSubCategory As Int64
    Dim _fkFinishedGood As Int64
    Dim _fkCatFinishedGood As String
    'Raw Material Sub Category'
    Dim _PkRawMaterialSubCategory As Int64
    Dim _SearchTermRawMaterialSubCategory As String
    Dim _CurrentPageRawMaterialSubCategory As Integer
    Dim _ResultRawMaterialSubCategory As Integer
    Dim _OrderTermRawMaterialSubCategory As String
    Dim _strSearch1RawMaterialSubCategory As String
    Dim _strSearch2RawMaterialSubCategory As String
    Dim _RawMaterialSubCategoryname As String
    Dim _RawMaterialSubCategoryCode As String
    Dim _PICRawMaterialSubCategory As Int64
    Dim _PICDateRawMaterialSubCategory As DateTime
    Dim _isActiveRawMaterialSubCategory As Boolean
    Dim _DescriptionRawMaterialSubCategory As String
    Dim _TypeRawMaterialSubCategory As String
    Dim _PageRawMaterialSubCategory As String
    Dim _RemarksRawMaterialSubCategory As String
    Dim _PICByRawMaterialSubCategory As Int64
    Dim _fkRawMaterial As Int64
    Dim _fkSubRawMaterial As String
    'Brand'
    Dim _PkBrand As Int64
    Dim _PICByBrand As Int64
    Dim _PageBrand As String
    Dim _TypeBrand As String
    Dim _SearchTermBrand As String
    Dim _CurrentPageBrand As Integer
    Dim _ResultBrand As Integer
    Dim _OrderTermBrand As String
    Dim _strSearch1Brand As String
    Dim _strSearch2Brand As String
    Dim _BrandName As String
    Dim _PICDateBrand As DateTime
    Dim _BrandCode As String
    Dim _DescriptionBrand As String
    Dim _Pk_MsBrand As Int64

    'Machine'

    Dim _Pk_MsMachine As Int64
    Dim _MachineCode As String
    Dim _Fk_TrAssetRegistrationMachine As Int64
    Dim _MachineName As String
    Dim _MachineType As String
    Dim _MachineStatus As String
    Dim _Fk_MsChamberMachine As Int64
    Dim _ChamberNameMachine As String
    Dim _MachineLength As Decimal
    Dim _MachineWidth As Decimal
    Dim _Fk_UoMMachineDimension As Int64
    Dim _UomMachineDimension As String
    Dim _YearPurchase As Integer
    Dim _MachineDescription As String
    Dim _Fk_MsPlantMachine As Int64
    Dim _PlantMachine As String
    Dim _Fk_MsAreaMachine As Int64
    Dim _AreaMachine As String
    Dim _Fk_MsDepartmentMachine As Int64
    Dim _DepartmentMachine As String
    Dim _PICByMachine As Int64
    Dim _PICDateMachine As DateTime
    Dim _PageMachine As String
    Dim _TypeMachine As String
    Dim _DescriptionMachine As String
    Dim _SearchTermMachine As String
    Dim _CurrentPageMachine As Integer
    Dim _ResultMachine As Integer
    Dim _OrderTermMachine As String
    Dim _strSearch1Machine As String
    Dim _strSearch2Machine As String
    Dim _strSearch3Machine As String
    Dim _strSearch4Machine As String
    Dim _strSearch5Machine As String
    Public SearchTermMoulding As String
    Public CurrentPageMoulding As Integer
    Public OrderTermMoulding As Object
    Public PageMoulding As String
    Public strSearch1Moulding As Object

    'Item Parent
    Dim _Pk_MsItemParent As Int64
    Dim _ItemParentCode As String
    Dim _ItemParentName As String
    Dim _ItemCategoryName As String
    Dim _strSearchItemParent1 As String
    Dim _strSearchItemParent2 As String
    Dim _SearchTermItemParent As String
    Dim _CurrentPageItemParent As Int64
    Dim _OrderTermItemParent As String
    Dim _dtFGTooling As DataTable

    'machine chamber detail
    Dim _dtMachine As DataTable





#Region "Property"
    'Item Parent'
    Public Property Pk_MsItemParent As Int64
        Get
            Pk_MsItemParent = _Pk_MsItemParent
        End Get
        Set(ByVal value As Int64)
            _Pk_MsItemParent = value
        End Set
    End Property
    Public Property ItemParentCode As String
        Get
            ItemParentCode = _ItemParentCode
        End Get
        Set(ByVal value As String)
            _ItemParentCode = value
        End Set
    End Property
    Public Property ItemParentName As String
        Get
            ItemParentName = _ItemParentName
        End Get
        Set(ByVal value As String)
            _ItemParentName = value
        End Set
    End Property
    Public Property ItemCategoryName As String
        Get
            ItemCategoryName = _ItemCategoryName
        End Get
        Set(ByVal value As String)
            _ItemCategoryName = value
        End Set
    End Property
    Public Property strSearchItemParent1 As String
        Get
            strSearchItemParent1 = _strSearchItemParent1
        End Get
        Set(ByVal value As String)
            _strSearchItemParent1 = value
        End Set
    End Property
    Public Property strSearchItemParent2 As String
        Get
            strSearchItemParent2 = _strSearchItemParent2
        End Get
        Set(ByVal value As String)
            _strSearchItemParent2 = value
        End Set
    End Property
    Public Property SearchTermItemParent As String
        Get
            SearchTermItemParent = _SearchTermItemParent
        End Get
        Set(ByVal value As String)
            _SearchTermItemParent = value
        End Set
    End Property
    Public Property CurrentPageItemParent As Int64
        Get
            CurrentPageItemParent = _CurrentPageItemParent
        End Get
        Set(ByVal value As Int64)
            _CurrentPageItemParent = value
        End Set
    End Property
    Public Property OrderTermItemParent As String
        Get
            OrderTermItemParent = _OrderTermItemParent
        End Get
        Set(ByVal value As String)
            _OrderTermItemParent = value
        End Set
    End Property
    Public Property dtFGTooling As DataTable
        Get
            dtFGTooling = _dtFGTooling
        End Get
        Set(ByVal value As DataTable)
            _dtFGTooling = value
        End Set
    End Property
    Public Property dtMachine As DataTable
        Get
            dtMachine = _dtMachine
        End Get
        Set(ByVal value As DataTable)
            _dtMachine = value
        End Set
    End Property
    'Moulding'
    Public Property Pk_MsToolingHeader As Int64
        Get
            Pk_MsToolingHeader = _Pk_MsToolingheader
        End Get
        Set(ByVal value As Int64)
            _Pk_MsToolingheader = value
        End Set
    End Property
    Public Property ToolingCode As String
        Get
            ToolingCode = _ToolingCode
        End Get
        Set(ByVal value As String)
            _ToolingCode = value
        End Set
    End Property
    Public Property ToolingName As String
        Get
            ToolingName = _ToolingName
        End Get
        Set(ByVal value As String)
            _ToolingName = value
        End Set
    End Property
    Public Property ToolingMaleFemale As String
        Get
            ToolingMaleFemale = _ToolingMaleFemale
        End Get
        Set(ByVal value As String)
            _ToolingMaleFemale = value
        End Set
    End Property
    Public Property ToolingType As String
        Get
            ToolingType = _ToolingType
        End Get
        Set(ByVal value As String)
            _ToolingType = value
        End Set
    End Property
    Public Property ToolingDate As Date
        Get
            ToolingDate = _ToolingDate
        End Get
        Set(ByVal value As Date)
            _ToolingDate = value
        End Set
    End Property
    Public Property ToolingStartDate As Date
        Get
            ToolingStartDate = _ToolingStartDate
        End Get
        Set(ByVal value As Date)
            _ToolingStartDate = value
        End Set
    End Property
    Public Property ToolingFinishDate As Date
        Get
            ToolingFinishDate = _ToolingFinishDate
        End Get
        Set(ByVal value As Date)
            _ToolingFinishDate = value
        End Set
    End Property
    Public Property Fk_MsCustomerTooling As Int64
        Get
            Fk_MsCustomerTooling = _Fk_MsCustomerTooling
        End Get
        Set(ByVal value As Int64)
            _Fk_MsCustomerTooling = value
        End Set
    End Property
    Public Property CustomerCodeTooling As String
        Get
            CustomerCodeTooling = _CustomerCodeTooling
        End Get
        Set(ByVal value As String)
            _CustomerCodeTooling = value
        End Set
    End Property
    Public Property CustomerNameTooling As String
        Get
            CustomerNameTooling = _CustomerNameTooling
        End Get
        Set(ByVal value As String)
            _CustomerNameTooling = value
        End Set
    End Property
    Public Property Fk_MsItemTooling As Int64
        Get
            Fk_MsItemTooling = _Fk_MsItemTooling
        End Get
        Set(ByVal value As Int64)
            _Fk_MsItemTooling = value
        End Set
    End Property
    Public Property ItemCodeTooling As String
        Get
            ItemCodeTooling = _ItemCodeTooling
        End Get
        Set(ByVal value As String)
            _ItemCodeTooling = value
        End Set
    End Property
    Public Property ItemNameTooling As String
        Get
            ItemNameTooling = _ItemNameTooling
        End Get
        Set(ByVal value As String)
            _ItemNameTooling = value
        End Set
    End Property
    Public Property ItemCategoryTooling As String
        Get
            ItemCategoryTooling = _ItemCategoryTooling
        End Get
        Set(ByVal value As String)
            _ItemCategoryTooling = value
        End Set
    End Property
    Public Property PartNumberTooling As String
        Get
            PartNumberTooling = _PartNumberTooling
        End Get
        Set(ByVal value As String)
            _PartNumberTooling = value
        End Set
    End Property
    Public Property Fk_MsMachineTooling As Int64
        Get
            Fk_MsMachineTooling = _Fk_MsMachineTooling
        End Get
        Set(ByVal value As Int64)
            _Fk_MsMachineTooling = value
        End Set
    End Property
    Public Property MachineTooling As String
        Get
            MachineTooling = _MachineTooling
        End Get
        Set(ByVal value As String)
            _MachineTooling = value
        End Set
    End Property
    Public Property Cavity As String
        Get
            Cavity = _Cavity
        End Get
        Set(ByVal value As String)
            _Cavity = value
        End Set
    End Property
    Public Property Category As String
        Get
            Category = _Category
        End Get
        Set(ByVal value As String)
            _Category = value
        End Set
    End Property
    Public Property dtTooling As DataTable
        Get
            dtTooling = _dtTooling
        End Get
        Set(ByVal value As DataTable)
            _dtTooling = value
        End Set
    End Property
    Public Property Pk_MsToolingDetail As Int64
        Get
            Pk_MsToolingDetail = _Pk_MsToolingDetail
        End Get
        Set(ByVal value As Int64)
            _Pk_MsToolingDetail = value
        End Set
    End Property
    Public Property ToolingDetailName As String
        Get
            ToolingDetailName = _ToolingDetailName
        End Get
        Set(ByVal value As String)
            _ToolingDetailName = value
        End Set
    End Property
    Public Property DimensionLengthTooling As Decimal
        Get
            DimensionLengthTooling = _DimensionLengthTooling
        End Get
        Set(ByVal value As Decimal)
            _DimensionLengthTooling = value
        End Set
    End Property
    Public Property DimensionWidthTooling As Decimal
        Get
            DimensionWidthTooling = _DimensionWidthTooling
        End Get
        Set(ByVal value As Decimal)
            _DimensionWidthTooling = value
        End Set
    End Property

    Public Property DimensionHeightTooling As Decimal
        Get
            DimensionHeightTooling = _DimensionHeightTooling
        End Get
        Set(ByVal value As Decimal)
            _DimensionHeightTooling = value
        End Set
    End Property
    Public Property Fk_UomDimensionTooling As Int64
        Get
            Fk_UomDimensionTooling = _Fk_UomDimensionTooling
        End Get
        Set(ByVal value As Int64)
            _Fk_UomDimensionTooling = value
        End Set
    End Property
    Public Property UomDimensionTooling As String
        Get
            UomDimensionTooling = _UomDimensionTooling
        End Get
        Set(ByVal value As String)
            _UomDimensionTooling = value
        End Set
    End Property
    Public Property Total As Integer
        Get
            Total = _Total
        End Get
        Set(ByVal value As Integer)
            _Total = value
        End Set
    End Property
    Public Property Fk_UomTotal As Int64
        Get
            Fk_UomTotal = _Fk_UomTotal
        End Get
        Set(ByVal value As Int64)
            _Fk_UomTotal = value
        End Set
    End Property
    Public Property UomTotal As String
        Get
            UomTotal = _UomTotal
        End Get
        Set(ByVal value As String)
            _UomTotal = value
        End Set
    End Property
    Public Property ToolingDescription As String
        Get
            ToolingDescription = _ToolingDescription
        End Get
        Set(ByVal value As String)
            _ToolingDescription = value
        End Set
    End Property
    Public Property PICByTooling As Int64
        Get
            PICByTooling = _PICByTooling
        End Get
        Set(ByVal value As Int64)
            _PICByTooling = value
        End Set
    End Property
    Public Property PICDateTooling As DateTime
        Get
            PICDateTooling = _PICDateTooling
        End Get
        Set(ByVal value As DateTime)
            _PICDateTooling = value
        End Set
    End Property
    Public Property PageTooling As String
        Get
            PageTooling = _PageTooling
        End Get
        Set(ByVal value As String)
            _PageTooling = value
        End Set
    End Property
    Public Property TypeTooling As String
        Get
            TypeTooling = _TypeTooling
        End Get
        Set(ByVal value As String)
            _TypeTooling = value
        End Set
    End Property
    Public Property DescriptionTooling As String
        Get
            DescriptionTooling = _DescriptionTooling
        End Get
        Set(ByVal value As String)
            _DescriptionTooling = value
        End Set
    End Property
    Public Property SearchTermTooling As String
        Get
            SearchTermTooling = _SearchTermTooling
        End Get
        Set(ByVal value As String)
            _SearchTermTooling = value
        End Set
    End Property
    Public Property CurrentPageTooling As Integer
        Get
            CurrentPageTooling = _CurrentPageTooling
        End Get
        Set(ByVal value As Integer)
            _CurrentPageTooling = value
        End Set
    End Property
    Public Property ResultTooling As Integer
        Get
            ResultTooling = _ResultTooling
        End Get
        Set(ByVal value As Integer)
            _ResultTooling = value
        End Set
    End Property
    Public Property ResultToolingAuto As String
        Get
            ResultToolingAuto = _ResultToolingAuto
        End Get
        Set(ByVal value As String)
            _ResultToolingAuto = value
        End Set
    End Property
    Public Property OrderTermTooling As String
        Get
            OrderTermTooling = _OrderTermTooling
        End Get
        Set(ByVal value As String)
            _OrderTermTooling = value
        End Set
    End Property
    Public Property strSearch1Tooling As String
        Get
            strSearch1Tooling = _strSearch1Tooling
        End Get
        Set(ByVal value As String)
            _strSearch1Tooling = value
        End Set
    End Property
    Public Property strSearch2Tooling As String
        Get
            strSearch2Tooling = _strSearch2Tooling
        End Get
        Set(ByVal value As String)
            _strSearch2Tooling = value
        End Set
    End Property
    Public Property strSearch3Tooling As String
        Get
            strSearch3Tooling = _strSearch3Tooling
        End Get
        Set(ByVal value As String)
            _strSearch3Tooling = value
        End Set
    End Property
    Public Property strSearch4Tooling As String
        Get
            strSearch4Tooling = _strSearch4Tooling
        End Get
        Set(ByVal value As String)
            _strSearch4Tooling = value
        End Set
    End Property

    Public Property Fk_CreatorUserTooling As Int64
        Get
            Fk_CreatorUserTooling = _Fk_CreatorUserTooling
        End Get
        Set(ByVal value As Int64)
            _Fk_CreatorUserTooling = value
        End Set
    End Property
    'Chamber'
    Public Property PkChamber As Int64
        Get
            PkChamber = _PkChamber
        End Get
        Set(ByVal value As Int64)
            _PkChamber = value
        End Set
    End Property

    Public Property SearchTermChamber() As String
        Get
            SearchTermChamber = _SearchTermChamber
        End Get
        Set(ByVal value As String)
            _SearchTermChamber = value
        End Set
    End Property

    Public Property CurrentPageChamber() As Integer
        Get
            CurrentPageChamber = _CurrentPageChamber
        End Get
        Set(ByVal value As Integer)
            _CurrentPageChamber = value
        End Set
    End Property

    Public ReadOnly Property ResultChamber() As Integer
        Get
            ResultChamber = _ResultChamber
        End Get
    End Property

    Public Property OrderTermChamber() As String
        Get
            OrderTermChamber = _OrderTermChamber
        End Get
        Set(ByVal value As String)
            _OrderTermChamber = value
        End Set
    End Property
    Public Property strSearch1Chamber() As String
        Get
            strSearch1Chamber = _strSearch1Chamber
        End Get
        Set(ByVal value As String)
            _strSearch1Chamber = value
        End Set
    End Property

    Public Property strSearch2Chamber() As String
        Get
            strSearch2Chamber = _strSearch2Chamber
        End Get
        Set(ByVal value As String)
            _strSearch2Chamber = value
        End Set
    End Property

    Public Property PICByChamber() As Int64
        Get
            PICByChamber = _PICByChamber
        End Get
        Set(ByVal value As Int64)
            _PICByChamber = value
        End Set
    End Property

    Public Property PICDateChamber() As DateTime
        Get
            PICDateChamber = _PICDateChamber
        End Get
        Set(ByVal value As DateTime)
            _PICDateChamber = value
        End Set
    End Property

    Public Property DescriptionChamber() As String
        Get
            DescriptionChamber = _DescriptionChamber
        End Get
        Set(ByVal value As String)
            _DescriptionChamber = value
        End Set
    End Property

    Public Property PageChamber() As String
        Get
            PageChamber = _PageChamber
        End Get
        Set(ByVal value As String)
            _PageChamber = value
        End Set
    End Property

    Public Property ChamberCode() As String
        Get
            ChamberCode = _ChamberCode
        End Get
        Set(ByVal value As String)
            _ChamberCode = value
        End Set
    End Property

    Public Property ChamberName() As String
        Get
            ChamberName = _Chambername
        End Get
        Set(ByVal value As String)
            _Chambername = value
        End Set
    End Property

    Public Property TypeChamber() As String
        Get
            TypeChamber = _TypeChamber
        End Get
        Set(ByVal value As String)
            _TypeChamber = value
        End Set
    End Property
    Public Property ChamberLength() As Decimal
        Get
            ChamberLength = _ChamberLength
        End Get
        Set(ByVal value As Decimal)
            _ChamberLength = value
        End Set
    End Property
    Public Property ChamberWidth() As Decimal
        Get
            ChamberWidth = _ChamberWidth
        End Get
        Set(ByVal value As Decimal)
            _ChamberWidth = value
        End Set
    End Property
    Public Property ChamberHeight() As Decimal
        Get
            ChamberHeight = _ChamberHeight
        End Get
        Set(ByVal value As Decimal)
            _ChamberHeight = value
        End Set
    End Property
    Public Property Fk_UomDimensionChamber() As Int64
        Get
            Fk_UomDimensionChamber = _Fk_UomDimensionChamber
        End Get
        Set(ByVal value As Int64)
            _Fk_UomDimensionChamber = value
        End Set
    End Property
    Public Property UomDimensionChamber() As String
        Get
            UomDimensionChamber = _UomDimensionChamber
        End Get
        Set(ByVal value As String)
            _UomDimensionChamber = value
        End Set
    End Property

    'Rack'
    Public Property PageRack As String
        Get
            PageRack = _PageRack
        End Get
        Set(ByVal value As String)
            _PageRack = value
        End Set
    End Property

    Public Property TypeRack As String
        Get
            TypeRack = _TypeRack
        End Get
        Set(ByVal value As String)
            _TypeRack = value
        End Set
    End Property

    Public Property DescriptionRack As String
        Get
            DescriptionRack = _DescriptionRack
        End Get
        Set(ByVal value As String)
            _DescriptionRack = value
        End Set
    End Property


    Public Property FkBranchArea As Int64
        Get
            FkBranchArea = _FkBranchArea
        End Get
        Set(ByVal value As Int64)
            _Fk_BranchArea = value
        End Set
    End Property

    'Uom
    Public Property PkUOM As Int64
        Get
            PkUOM = _PkUOM
        End Get
        Set(ByVal value As Int64)
            _PkUOM = value
        End Set
    End Property

    Public Property SearchTermUOM() As String
        Get
            SearchTermUOM = _SearchTermUOM
        End Get
        Set(ByVal value As String)
            _SearchTermUOM = value
        End Set
    End Property

    Public Property CurrentPageUOM() As Integer
        Get
            CurrentPageUOM = _CurrentPageUOM
        End Get
        Set(ByVal value As Integer)
            _CurrentPageUOM = value
        End Set
    End Property

    Public ReadOnly Property ResultUOM() As Integer
        Get
            ResultUOM = _ResultUOM
        End Get
    End Property

    Public Property OrderTermUOM() As String
        Get
            OrderTermUOM = _OrderTermUOM
        End Get
        Set(ByVal value As String)
            _OrderTermUOM = value
        End Set
    End Property
    Public Property strSearch1UOM() As String
        Get
            strSearch1UOM = _strSearch1UOM
        End Get
        Set(ByVal value As String)
            _strSearch1UOM = value
        End Set
    End Property

    Public Property strSearch2UOM() As String
        Get
            strSearch2UOM = _strSearch2UOM
        End Get
        Set(ByVal value As String)
            _strSearch2UOM = value
        End Set
    End Property

    Public Property PICByUOM() As Int64
        Get
            PICByUOM = _PICByUOM
        End Get
        Set(ByVal value As Int64)
            _PICByUOM = value
        End Set
    End Property

    Public Property PICDateUOM() As DateTime
        Get
            PICDateUOM = _PICDateUOM
        End Get
        Set(ByVal value As DateTime)
            _PICDateUOM = value
        End Set
    End Property

    Public Property DescriptionUOM() As String
        Get
            DescriptionUOM = _DescriptionUOM
        End Get
        Set(ByVal value As String)
            _DescriptionUOM = value
        End Set
    End Property

    Public Property PageUOM() As String
        Get
            PageUOM = _PageUOM
        End Get
        Set(ByVal value As String)
            _PageUOM = value
        End Set
    End Property

    Public Property UOMCode() As String
        Get
            UOMCode = _UOMCode
        End Get
        Set(ByVal value As String)
            _UOMCode = value
        End Set
    End Property

    Public Property UOMName() As String
        Get
            UOMName = _UOMName
        End Get
        Set(ByVal value As String)
            _UOMName = value
        End Set
    End Property

    Public Property TypeUOM() As String
        Get
            TypeUOM = _TypeUOM
        End Get
        Set(ByVal value As String)
            _TypeUOM = value
        End Set
    End Property
    Public Property UOMConversion() As Int64
        Get
            UOMConversion = _UOMConversion
        End Get
        Set(ByVal value As Int64)
            _UOMConversion = value
        End Set
    End Property
    Public Property UOMNameConversion() As String
        Get
            UOMNameConversion = _UOMNameConversion
        End Get
        Set(ByVal value As String)
            _UOMNameConversion = value
        End Set
    End Property
    Public Property UOMConversionValue() As Decimal
        Get
            UOMConversionValue = _UOMConversionValue
        End Get
        Set(ByVal value As Decimal)
            _UOMConversionValue = value
        End Set
    End Property
    Public Property dtUom() As DataTable
        Get
            dtUom = _dtUOM
        End Get
        Set(ByVal value As DataTable)
            _dtUOM = value
        End Set
    End Property

    'Warehouse'
    Public Property WarehouseNameArea As String
        Get
            WarehouseNameArea = _WarehouseNameArea
        End Get
        Set(ByVal value As String)
            _WarehouseNameArea = value
        End Set
    End Property
    Public Property SearchTermGudang() As String
        Get
            SearchTermGudang = _SearchTermGudang
        End Get
        Set(ByVal value As String)
            _SearchTermGudang = value
        End Set
    End Property

    Public Property CurrentPageGudang() As Integer
        Get
            CurrentPageGudang = _CurrentPageGudang
        End Get
        Set(ByVal value As Integer)
            _CurrentPageGudang = value
        End Set
    End Property

    Public ReadOnly Property ResultGudang() As Integer
        Get
            ResultGudang = _ResultGudang
        End Get
    End Property

    Public Property OrderTermGudang() As String
        Get
            OrderTermGudang = _OrderTermGudang
        End Get
        Set(ByVal value As String)
            _OrderTermGudang = value
        End Set
    End Property
    Public Property strSearch1Gudang() As String
        Get
            strSearch1Gudang = _strSearch1Gudang
        End Get
        Set(ByVal value As String)
            _strSearch1Gudang = value
        End Set
    End Property

    Public Property strSearch2Gudang() As String
        Get
            strSearch2Gudang = _strSearch2Gudang
        End Get
        Set(ByVal value As String)
            _strSearch2Gudang = value
        End Set
    End Property
    Public Property strSearch3Gudang() As String
        Get
            strSearch3Gudang = _strSearch3Gudang
        End Get
        Set(ByVal value As String)
            _strSearch3Gudang = value
        End Set
    End Property
    Public Property strSearch4Gudang() As String
        Get
            strSearch4Gudang = _strSearch4Gudang
        End Get
        Set(ByVal value As String)
            _strSearch4Gudang = value
        End Set
    End Property
    Public Property PICByGudang() As Int64
        Get
            PICByGudang = _PICByGudang
        End Get
        Set(ByVal value As Int64)
            _PICByGudang = value
        End Set
    End Property
    Public Property PICDateGudang() As DateTime
        Get
            PICDateGudang = _PICDateGudang
        End Get
        Set(ByVal value As DateTime)
            _PICDateGudang = value
        End Set
    End Property
    Public Property DescriptionGudang() As String
        Get
            DescriptionGudang = _DescriptionGudang
        End Get
        Set(ByVal value As String)
            _DescriptionGudang = value
        End Set
    End Property
    Public Property PageGudang() As String
        Get
            PageGudang = _PageGudang
        End Get
        Set(ByVal value As String)
            _PageGudang = value
        End Set
    End Property
    Public Property WarehouseCode() As String
        Get
            WarehouseCode = _WarehouseCode
        End Get
        Set(ByVal value As String)
            _WarehouseCode = value
        End Set
    End Property
    Public Property WarehouseName() As String
        Get
            WarehouseName = _Warehousename
        End Get
        Set(ByVal value As String)
            _Warehousename = value
        End Set
    End Property
    Public Property WarehouseType() As String
        Get
            WarehouseType = _WarehouseType
        End Get
        Set(ByVal value As String)
            _WarehouseType = value
        End Set
    End Property
    Public Property FK_BranchGudang() As Int64
        Get
            FK_BranchGudang = _FK_BranchGudang
        End Get
        Set(ByVal value As Int64)
            _FK_BranchGudang = value
        End Set
    End Property
    Public Property FKCoaGudang() As Int64
        Get
            FKCoaGudang = _FKCoaGudang
        End Get
        Set(ByVal value As Int64)
            _FKCoaGudang = value
        End Set
    End Property
    Public Property CoaGudang() As String
        Get
            CoaGudang = _CoaGudang
        End Get
        Set(ByVal value As String)
            _CoaGudang = value
        End Set
    End Property
    Public Property VolumeLengthGudang() As Decimal
        Get
            VolumeLengthGudang = _VolumeLengthGudang
        End Get
        Set(ByVal value As Decimal)
            _VolumeLengthGudang = value
        End Set
    End Property
    Public Property VolumeWidthGudang() As Decimal
        Get
            VolumeWidthGudang = _VolumeWidthGudang
        End Get
        Set(ByVal value As Decimal)
            _VolumeWidthGudang = value
        End Set
    End Property
    Public Property VolumeHeightGudang() As Decimal
        Get
            VolumeHeightGudang = _VolumeHeightGudang
        End Get
        Set(ByVal value As Decimal)
            _VolumeHeightGudang = value
        End Set
    End Property
    Public Property Fk_UomVolumeGudang() As Int64
        Get
            Fk_UomVolumeGudang = _Fk_UomVolumeGudang
        End Get
        Set(ByVal value As Int64)
            _Fk_UomVolumeGudang = value
        End Set
    End Property
    Public Property UomVolumeGudang() As String
        Get
            UomVolumeGudang = _UomVolumeGudang
        End Get
        Set(ByVal value As String)
            _UomVolumeGudang = value
        End Set
    End Property
    Public Property TypeGudang() As String
        Get
            TypeGudang = _TypeGudang
        End Get
        Set(ByVal value As String)
            _TypeGudang = value
        End Set
    End Property
    Public Property PkGudang() As Int64
        Get
            PkGudang = _PKGudang
        End Get
        Set(ByVal value As Int64)
            _PKGudang = value
        End Set
    End Property

    Public Property Fk_BranchArea As Int64
        Get
            Fk_BranchArea = _Fk_BranchArea
        End Get
        Set(ByVal value As Int64)
            _Fk_BranchArea = value
        End Set
    End Property

    Public Property BranchNameArea As String
        Get
            BranchNameArea = _BranchNameArea
        End Get
        Set(ByVal value As String)
            _BranchNameArea = value
        End Set
    End Property
    'Area'
    Public Property SearchTermArea() As String
        Get
            SearchTermArea = _SearchTermArea
        End Get
        Set(ByVal value As String)
            _SearchTermArea = value
        End Set
    End Property

    Public Property CurrentPageArea() As Integer
        Get
            CurrentPageArea = _CurrentPageArea
        End Get
        Set(ByVal value As Integer)
            _CurrentPageArea = value
        End Set
    End Property

    Public Property DescriptionArea As String
        Get
            DescriptionArea = _DescriptionArea
        End Get
        Set(ByVal value As String)
            _DescriptionArea = value
        End Set
    End Property
    Public Property DescriptionArea1 As String
        Get
            DescriptionArea1 = _DescriptionArea1
        End Get
        Set(ByVal value As String)
            _DescriptionArea1 = value
        End Set
    End Property

    Public ReadOnly Property ResultArea() As Integer
        Get
            ResultArea = _ResultArea
        End Get
    End Property

    Public Property OrderTermArea() As String
        Get
            OrderTermArea = _OrderTermArea
        End Get
        Set(ByVal value As String)
            _OrderTermArea = value
        End Set
    End Property
    Public Property strSearch1Area() As String
        Get
            strSearch1Area = _strSearch1Area
        End Get
        Set(ByVal value As String)
            _strSearch1Area = value
        End Set
    End Property

    Public Property strSearch2Area() As String
        Get
            strSearch2Area = _strSearch2Area
        End Get
        Set(ByVal value As String)
            _strSearch2Area = value
        End Set
    End Property
    Public Property PICByArea() As Int64
        Get
            PICByArea = _PICByArea
        End Get
        Set(ByVal value As Int64)
            _PICByArea = value
        End Set
    End Property
    Public Property PICDateArea() As DateTime
        Get
            PICDateArea = _PICDateArea
        End Get
        Set(ByVal value As DateTime)
            _PICDateArea = value
        End Set
    End Property

    Public Property PageArea() As String
        Get
            PageArea = _PageArea
        End Get
        Set(ByVal value As String)
            _PageArea = value
        End Set
    End Property
    Public Property AreaCode() As String
        Get
            AreaCode = _AreaCode
        End Get
        Set(ByVal value As String)
            _AreaCode = value
        End Set
    End Property
    Public Property AreaName() As String
        Get
            AreaName = _AreaName
        End Get
        Set(ByVal value As String)
            _AreaName = value
        End Set
    End Property
    Public Property BranchNameGudang() As String
        Get
            BranchNameGudang = _BranchNameGudang
        End Get
        Set(ByVal value As String)
            _BranchNameGudang = value
        End Set
    End Property
    Public Property Fk_MsWarehouseArea() As Int64
        Get
            Fk_MsWarehouseArea = _Fk_MsWarehouseArea
        End Get
        Set(ByVal value As Int64)
            _Fk_MsWarehouseArea = value
        End Set
    End Property
    Public Property TypeArea() As String
        Get
            TypeArea = _TypeArea
        End Get
        Set(ByVal value As String)
            _TypeArea = value
        End Set
    End Property
    Public Property PkArea() As Int64
        Get
            PkArea = _PkArea
        End Get
        Set(ByVal value As Int64)
            _PkArea = value
        End Set
    End Property

    Public Property SearchTerm() As String
        Get
            SearchTerm = _SearchTerm
        End Get
        Set(ByVal value As String)
            _SearchTerm = value
        End Set
    End Property

    Public Property CurrentPage() As Integer
        Get
            CurrentPage = _CurrentPageRack
        End Get
        Set(ByVal value As Integer)
            _CurrentPageRack = value
        End Set
    End Property

    Public ReadOnly Property Result() As Integer
        Get
            Result = _Result
        End Get
    End Property

    Public Property OrderTerm() As String
        Get
            OrderTerm = _OrderTerm
        End Get
        Set(ByVal value As String)
            _OrderTerm = value
        End Set
    End Property
    Public Property strSearch1() As String
        Get
            strSearch1 = _strSearch1
        End Get
        Set(ByVal value As String)
            _strSearch1 = value
        End Set
    End Property

    Public Property strSearch2() As String
        Get
            strSearch2 = _strSearch2
        End Get
        Set(ByVal value As String)
            _strSearch2 = value
        End Set
    End Property
    Public Property PICByRack() As Int64
        Get
            PICByRack = _PICByRack
        End Get
        Set(ByVal value As Int64)
            _PICByRack = value
        End Set
    End Property
    Public Property PICDateRack() As DateTime
        Get
            PICDateRack = _PICDateRack
        End Get
        Set(ByVal value As DateTime)
            _PICDateRack = value
        End Set
    End Property
    Public Property Description() As String
        Get
            Description = _Description
        End Get
        Set(ByVal value As String)
            _Description = value
        End Set
    End Property
    Public Property Page() As String
        Get
            Page = _PageRack
        End Get
        Set(ByVal value As String)
            _PageRack = value
        End Set
    End Property
    Public Property RackCode() As String
        Get
            RackCode = _RackCode
        End Get
        Set(ByVal value As String)
            _RackCode = value
        End Set
    End Property
    Public Property RackName() As String
        Get
            RackName = _Rackname
        End Get
        Set(ByVal value As String)
            _Rackname = value
        End Set
    End Property
    Public Property Fk_Area() As Int64
        Get
            Fk_Area = _Fk_Area
        End Get
        Set(ByVal value As Int64)
            _Fk_Area = value
        End Set
    End Property
    Public Property Type() As String
        Get
            Type = _TypeRack
        End Get
        Set(ByVal value As String)
            _TypeRack = value
        End Set
    End Property
    Public Property PkRack() As Int64
        Get
            PkRack = _PkRack
        End Get
        Set(ByVal value As Int64)
            _PkRack = value
        End Set
    End Property

    Public Property VolumeLengthRack() As Decimal
        Get
            VolumeLengthRack = _VolumeLengthRack
        End Get
        Set(ByVal value As Decimal)
            _VolumeLengthRack = value
        End Set
    End Property
    Public Property VolumeWidthRack() As Decimal
        Get
            VolumeWidthRack = _VolumeWidthRack
        End Get
        Set(ByVal value As Decimal)
            _VolumeWidthRack = value
        End Set
    End Property
    Public Property VolumeHeightRack() As Decimal
        Get
            VolumeHeightRack = _VolumeHeightRack
        End Get
        Set(ByVal value As Decimal)
            _VolumeHeightRack = value
        End Set
    End Property
    Public Property Fk_UomVolumeRack() As Int64
        Get
            Fk_UomVolumeRack = _Fk_UomVolumeRack
        End Get
        Set(ByVal value As Int64)
            _Fk_UomVolumeRack = value
        End Set
    End Property
    Public Property UomVolumeRack() As String
        Get
            UomVolumeRack = _UomVolumeRack
        End Get
        Set(ByVal value As String)
            _UomVolumeRack = value
        End Set
    End Property

    Public Property VolumeArea As Integer
        Get
            VolumeArea = _VolumeArea
        End Get
        Set(ByVal value As Integer)
            _VolumeArea = value
        End Set
    End Property
    'Finished Goods Category'
    Public Property PageFinishedGoodsCategory As String
        Get
            PageFinishedGoodsCategory = _PageFinishedGoodsCategory
        End Get
        Set(ByVal value As String)
            _PageFinishedGoodsCategory = value
        End Set
    End Property

    Public Property FinishedGoodsCategoryCode() As String
        Get
            FinishedGoodsCategoryCode = _FinishedGoodsCategoryCode
        End Get
        Set(ByVal value As String)
            _FinishedGoodsCategoryCode = value
        End Set
    End Property

    Public Property FinishedGoodsCategoryName() As String
        Get
            FinishedGoodsCategoryName = _FinishedGoodsCategoryname
        End Get
        Set(ByVal value As String)
            _FinishedGoodsCategoryname = value
        End Set
    End Property

    Public Property PICByFinishedGoodsCategory() As Int64
        Get
            PICByFinishedGoodsCategory = _PICByFinishedGoodsCategory
        End Get
        Set(ByVal value As Int64)
            _PICByFinishedGoodsCategory = value
        End Set
    End Property

    Public Property DescriptionFinishedGoodsCategory() As String
        Get
            DescriptionFinishedGoodsCategory = _DescriptionFinishedGoodsCategory
        End Get
        Set(ByVal value As String)
            _DescriptionFinishedGoodsCategory = value
        End Set
    End Property

    Public Property PICDateFinishedGoodsCategory() As DateTime
        Get
            PICDateFinishedGoodsCategory = _PICDateFinishedGoodsCategory
        End Get
        Set(ByVal value As DateTime)
            _PICDateFinishedGoodsCategory = value
        End Set
    End Property

    Public Property strSearch1FinishedGoodsCategory() As String
        Get
            strSearch1FinishedGoodsCategory = _strSearch1FinishedGoodsCategory
        End Get
        Set(ByVal value As String)
            _strSearch1FinishedGoodsCategory = value
        End Set
    End Property

    Public Property TypeFinishedGoodsCategory As String
        Get
            TypeFinishedGoodsCategory = _TypeFinishedGoodsCategory
        End Get
        Set(ByVal value As String)
            _TypeFinishedGoodsCategory = value
        End Set
    End Property

    Public Property strSearch2FinishedGoodsCategory() As String
        Get
            strSearch2FinishedGoodsCategory = _strSearch2FinishedGoodsCategory
        End Get
        Set(ByVal value As String)
            _strSearch2FinishedGoodsCategory = value
        End Set
    End Property

    Public Property SearchTermFinishedGoodsCategory() As String
        Get
            SearchTermFinishedGoodsCategory = _SearchTermFinishedGoodsCategory
        End Get
        Set(ByVal value As String)
            _SearchTermFinishedGoodsCategory = value
        End Set
    End Property

    Public Property CurrentPageFinishedGoodsCategory() As Integer
        Get
            CurrentPageFinishedGoodsCategory = _CurrentPageFinishedGoodsCategory
        End Get
        Set(ByVal value As Integer)
            _CurrentPageFinishedGoodsCategory = value
        End Set
    End Property

    Public ReadOnly Property ResultFinishedGoodsCategory() As Integer
        Get
            ResultFinishedGoodsCategory = _ResultFinishedGoodsCategory
        End Get
    End Property

    Public Property OrderTermFinishedGoodsCategory() As String
        Get
            OrderTermFinishedGoodsCategory = _OrderTermFinishedGoodsCategory
        End Get
        Set(ByVal value As String)
            _OrderTermFinishedGoodsCategory = value
        End Set
    End Property
    Public Property Pk_MsFinishedGoodCategory() As Int64
        Get
            Pk_MsFinishedGoodCategory = _PkFinishedGoodsCategory
        End Get
        Set(ByVal value As Int64)
            _PkFinishedGoodsCategory = value
        End Set
    End Property
    'Raw Material Category'
    Public Property PageRawMaterialCategory As String
        Get
            PageRawMaterialCategory = _PageRawMaterialCategory
        End Get
        Set(ByVal value As String)
            _PageRawMaterialCategory = value
        End Set
    End Property

    Public Property RawMaterialCategoryCode() As String
        Get
            RawMaterialCategoryCode = _RawMaterialCategoryCode
        End Get
        Set(ByVal value As String)
            _RawMaterialCategoryCode = value
        End Set
    End Property

    Public Property RawMaterialCategoryName() As String
        Get
            RawMaterialCategoryName = _RawMaterialCategoryname
        End Get
        Set(ByVal value As String)
            _RawMaterialCategoryname = value
        End Set
    End Property

    Public Property PICByRawMaterialCategory() As Int64
        Get
            PICByRawMaterialCategory = _PICByRawMaterialCategory
        End Get
        Set(ByVal value As Int64)
            _PICByRawMaterialCategory = value
        End Set
    End Property

    Public Property DescriptionRawMaterialCategory() As String
        Get
            DescriptionRawMaterialCategory = _DescriptionRawMaterialCategory
        End Get
        Set(ByVal value As String)
            _DescriptionRawMaterialCategory = value
        End Set
    End Property

    Public Property PICDateRawMaterialCategory() As DateTime
        Get
            PICDateRawMaterialCategory = _PICDateRawMaterialCategory
        End Get
        Set(ByVal value As DateTime)
            _PICDateRawMaterialCategory = value
        End Set
    End Property

    Public Property strSearch1RawMaterialCategory() As String
        Get
            strSearch1RawMaterialCategory = _strSearch1RawMaterialCategory
        End Get
        Set(ByVal value As String)
            _strSearch1RawMaterialCategory = value
        End Set
    End Property

    Public Property TypeRawMaterialCategory As String
        Get
            TypeRawMaterialCategory = _TypeRawMaterialCategory
        End Get
        Set(ByVal value As String)
            _TypeRawMaterialCategory = value
        End Set
    End Property

    Public Property strSearch2RawMaterialCategory() As String
        Get
            strSearch2RawMaterialCategory = _strSearch2RawMaterialCategory
        End Get
        Set(ByVal value As String)
            _strSearch2RawMaterialCategory = value
        End Set
    End Property

    Public Property SearchTermRawMaterialCategory() As String
        Get
            SearchTermRawMaterialCategory = _SearchTermRawMaterialCategory
        End Get
        Set(ByVal value As String)
            _SearchTermRawMaterialCategory = value
        End Set
    End Property

    Public Property CurrentPageRawMaterialCategory() As Integer
        Get
            CurrentPageRawMaterialCategory = _CurrentPageRawMaterialCategory
        End Get
        Set(ByVal value As Integer)
            _CurrentPageRawMaterialCategory = value
        End Set
    End Property

    Public ReadOnly Property ResultRawMaterialCategory() As Integer
        Get
            ResultRawMaterialCategory = _ResultRawMaterialCategory
        End Get
    End Property

    Public Property OrderTermRawMaterialCategory() As String
        Get
            OrderTermRawMaterialCategory = _OrderTermRawMaterialCategory
        End Get
        Set(ByVal value As String)
            _OrderTermRawMaterialCategory = value
        End Set
    End Property
    Public Property Pk_MsRawMaterialCategory() As Int64
        Get
            Pk_MsRawMaterialCategory = _PkRawMaterialCategory
        End Get
        Set(ByVal value As Int64)
            _PkRawMaterialCategory = value
        End Set
    End Property
    'Supporting Material Category'
    Public Property PageSupportingMaterialCategory As String
        Get
            PageSupportingMaterialCategory = _PageSupportingMaterialCategory
        End Get
        Set(ByVal value As String)
            _PageSupportingMaterialCategory = value
        End Set
    End Property

    Public Property SupportingMaterialCategoryCode() As String
        Get
            SupportingMaterialCategoryCode = _SupportingMaterialCategoryCode
        End Get
        Set(ByVal value As String)
            _SupportingMaterialCategoryCode = value
        End Set
    End Property

    Public Property SupportingMaterialCategoryName() As String
        Get
            SupportingMaterialCategoryName = _SupportingMaterialCategoryname
        End Get
        Set(ByVal value As String)
            _SupportingMaterialCategoryname = value
        End Set
    End Property

    Public Property PICBySupportingMaterialCategory() As Int64
        Get
            PICBySupportingMaterialCategory = _PICBySupportingMaterialCategory
        End Get
        Set(ByVal value As Int64)
            _PICBySupportingMaterialCategory = value
        End Set
    End Property

    Public Property DescriptionSupportingMaterialCategory() As String
        Get
            DescriptionSupportingMaterialCategory = _DescriptionSupportingMaterialCategory
        End Get
        Set(ByVal value As String)
            _DescriptionSupportingMaterialCategory = value
        End Set
    End Property

    Public Property PICDateSupportingMaterialCategory() As DateTime
        Get
            PICDateSupportingMaterialCategory = _PICDateSupportingMaterialCategory
        End Get
        Set(ByVal value As DateTime)
            _PICDateSupportingMaterialCategory = value
        End Set
    End Property

    Public Property strSearch1SupportingMaterialCategory() As String
        Get
            strSearch1SupportingMaterialCategory = _strSearch1SupportingMaterialCategory
        End Get
        Set(ByVal value As String)
            _strSearch1SupportingMaterialCategory = value
        End Set
    End Property

    Public Property TypeSupportingMaterialCategory As String
        Get
            TypeSupportingMaterialCategory = _TypeSupportingMaterialCategory
        End Get
        Set(ByVal value As String)
            _TypeSupportingMaterialCategory = value
        End Set
    End Property

    Public Property strSearch2SupportingMaterialCategory() As String
        Get
            strSearch2SupportingMaterialCategory = _strSearch2SupportingMaterialCategory
        End Get
        Set(ByVal value As String)
            _strSearch2SupportingMaterialCategory = value
        End Set
    End Property

    Public Property SearchTermSupportingMaterialCategory() As String
        Get
            SearchTermSupportingMaterialCategory = _SearchTermSupportingMaterialCategory
        End Get
        Set(ByVal value As String)
            _SearchTermSupportingMaterialCategory = value
        End Set
    End Property

    Public Property CurrentPageSupportingMaterialCategory() As Integer
        Get
            CurrentPageSupportingMaterialCategory = _CurrentPageSupportingMaterialCategory
        End Get
        Set(ByVal value As Integer)
            _CurrentPageSupportingMaterialCategory = value
        End Set
    End Property

    Public ReadOnly Property ResultSupportingMaterialCategory() As Integer
        Get
            ResultSupportingMaterialCategory = _ResultSupportingMaterialCategory
        End Get
    End Property

    Public Property OrderTermSupportingMaterialCategory() As String
        Get
            OrderTermSupportingMaterialCategory = _OrderTermSupportingMaterialCategory
        End Get
        Set(ByVal value As String)
            _OrderTermSupportingMaterialCategory = value
        End Set
    End Property
    Public Property Pk_MsSupportingMaterialCategory() As Int64
        Get
            Pk_MsSupportingMaterialCategory = _PkSupportingMaterialCategory
        End Get
        Set(ByVal value As Int64)
            _PkSupportingMaterialCategory = value
        End Set
    End Property
    'Supporting Material Sub Category'
    Public Property PageSupportingMaterialSubCategory As String
        Get
            PageSupportingMaterialSubCategory = _PageSupportingMaterialSubCategory
        End Get
        Set(ByVal value As String)
            _PageSupportingMaterialSubCategory = value
        End Set
    End Property

    Public Property SupportingMaterialSubCategoryCode() As String
        Get
            SupportingMaterialSubCategoryCode = _SupportingMaterialSubCategoryCode
        End Get
        Set(ByVal value As String)
            _SupportingMaterialSubCategoryCode = value
        End Set
    End Property

    Public Property SupportingMaterialSubCategoryName() As String
        Get
            SupportingMaterialSubCategoryName = _SupportingMaterialSubCategoryname
        End Get
        Set(ByVal value As String)
            _SupportingMaterialSubCategoryname = value
        End Set
    End Property

    Public Property PICBySupportingMaterialSubCategory() As Int64
        Get
            PICBySupportingMaterialSubCategory = _PICBySupportingMaterialSubCategory
        End Get
        Set(ByVal value As Int64)
            _PICBySupportingMaterialSubCategory = value
        End Set
    End Property

    Public Property DescriptionSupportingMaterialSubCategory() As String
        Get
            DescriptionSupportingMaterialSubCategory = _DescriptionSupportingMaterialSubCategory
        End Get
        Set(ByVal value As String)
            _DescriptionSupportingMaterialSubCategory = value
        End Set
    End Property

    Public Property PICDateSupportingMaterialSubCategory() As DateTime
        Get
            PICDateSupportingMaterialSubCategory = _PICDateSupportingMaterialSubCategory
        End Get
        Set(ByVal value As DateTime)
            _PICDateSupportingMaterialSubCategory = value
        End Set
    End Property

    Public Property strSearch1SupportingMaterialSubCategory() As String
        Get
            strSearch1SupportingMaterialSubCategory = _strSearch1SupportingMaterialSubCategory
        End Get
        Set(ByVal value As String)
            _strSearch1SupportingMaterialSubCategory = value
        End Set
    End Property

    Public Property TypeSupportingMaterialSubCategory As String
        Get
            TypeSupportingMaterialSubCategory = _TypeSupportingMaterialSubCategory
        End Get
        Set(ByVal value As String)
            _TypeSupportingMaterialSubCategory = value
        End Set
    End Property

    Public Property strSearch2SupportingMaterialSubCategory() As String
        Get
            strSearch2SupportingMaterialSubCategory = _strSearch2SupportingMaterialSubCategory
        End Get
        Set(ByVal value As String)
            _strSearch2SupportingMaterialSubCategory = value
        End Set
    End Property

    Public Property SearchTermSupportingMaterialSubCategory() As String
        Get
            SearchTermSupportingMaterialSubCategory = _SearchTermSupportingMaterialSubCategory
        End Get
        Set(ByVal value As String)
            _SearchTermSupportingMaterialSubCategory = value
        End Set
    End Property

    Public Property CurrentPageSupportingMaterialSubCategory() As Integer
        Get
            CurrentPageSupportingMaterialSubCategory = _CurrentPageSupportingMaterialSubCategory
        End Get
        Set(ByVal value As Integer)
            _CurrentPageSupportingMaterialSubCategory = value
        End Set
    End Property

    Public ReadOnly Property ResultSupportingMaterialSubCategory() As Integer
        Get
            ResultSupportingMaterialSubCategory = _ResultSupportingMaterialSubCategory
        End Get
    End Property

    Public Property OrderTermSupportingMaterialSubCategory() As String
        Get
            OrderTermSupportingMaterialSubCategory = _OrderTermSupportingMaterialSubCategory
        End Get
        Set(ByVal value As String)
            _OrderTermSupportingMaterialSubCategory = value
        End Set
    End Property
    Public Property Pk_MsSupportingMaterialSubCategory() As Int64
        Get
            Pk_MsSupportingMaterialSubCategory = _PkSupportingMaterialSubCategory
        End Get
        Set(ByVal value As Int64)
            _PkSupportingMaterialSubCategory = value
        End Set
    End Property
    Public Property FkSupportingMaterial() As Int64
        Get
            FkSupportingMaterial = _fksupportingmaterial
        End Get
        Set(ByVal value As Int64)
            _fksupportingmaterial = value
        End Set
    End Property
    Public Property FkSubSupportingMaterial() As String
        Get
            FkSubSupportingMaterial = _fkSubSupportingMaterial
        End Get
        Set(ByVal value As String)
            _fkSubSupportingMaterial = value
        End Set
    End Property
    'Finished Good Sub Category'
    Public Property PageFinishedGoodSubCategory As String
        Get
            PageFinishedGoodSubCategory = _PageFinishedGoodSubCategory
        End Get
        Set(ByVal value As String)
            _PageFinishedGoodSubCategory = value
        End Set
    End Property

    Public Property FinishedGoodSubCategoryCode() As String
        Get
            FinishedGoodSubCategoryCode = _FinishedGoodSubCategoryCode
        End Get
        Set(ByVal value As String)
            _FinishedGoodSubCategoryCode = value
        End Set
    End Property

    Public Property FinishedGoodSubCategoryName() As String
        Get
            FinishedGoodSubCategoryName = _FinishedGoodSubCategoryname
        End Get
        Set(ByVal value As String)
            _FinishedGoodSubCategoryname = value
        End Set
    End Property

    Public Property PICByFinishedGoodSubCategory() As Int64
        Get
            PICByFinishedGoodSubCategory = _PICByFinishedGoodSubCategory
        End Get
        Set(ByVal value As Int64)
            _PICByFinishedGoodSubCategory = value
        End Set
    End Property

    Public Property DescriptionFinishedGoodSubCategory() As String
        Get
            DescriptionFinishedGoodSubCategory = _DescriptionFinishedGoodSubCategory
        End Get
        Set(ByVal value As String)
            _DescriptionFinishedGoodSubCategory = value
        End Set
    End Property

    Public Property PICDateFinishedGoodSubCategory() As DateTime
        Get
            PICDateFinishedGoodSubCategory = _PICDateFinishedGoodSubCategory
        End Get
        Set(ByVal value As DateTime)
            _PICDateFinishedGoodSubCategory = value
        End Set
    End Property

    Public Property strSearch1FinishedGoodSubCategory() As String
        Get
            strSearch1FinishedGoodSubCategory = _strSearch1FinishedGoodSubCategory
        End Get
        Set(ByVal value As String)
            _strSearch1FinishedGoodSubCategory = value
        End Set
    End Property

    Public Property TypeFinishedGoodSubCategory As String
        Get
            TypeFinishedGoodSubCategory = _TypeFinishedGoodSubCategory
        End Get
        Set(ByVal value As String)
            _TypeFinishedGoodSubCategory = value
        End Set
    End Property

    Public Property strSearch2FinishedGoodSubCategory() As String
        Get
            strSearch2FinishedGoodSubCategory = _strSearch2FinishedGoodSubCategory
        End Get
        Set(ByVal value As String)
            _strSearch2FinishedGoodSubCategory = value
        End Set
    End Property

    Public Property SearchTermFinishedGoodSubCategory() As String
        Get
            SearchTermFinishedGoodSubCategory = _SearchTermFinishedGoodSubCategory
        End Get
        Set(ByVal value As String)
            _SearchTermFinishedGoodSubCategory = value
        End Set
    End Property

    Public Property CurrentPageFinishedGoodSubCategory() As Integer
        Get
            CurrentPageFinishedGoodSubCategory = _CurrentPageFinishedGoodSubCategory
        End Get
        Set(ByVal value As Integer)
            _CurrentPageFinishedGoodSubCategory = value
        End Set
    End Property

    Public ReadOnly Property ResultFinishedGoodSubCategory() As Integer
        Get
            ResultFinishedGoodSubCategory = _ResultFinishedGoodSubCategory
        End Get
    End Property

    Public Property OrderTermFinishedGoodSubCategory() As String
        Get
            OrderTermFinishedGoodSubCategory = _OrderTermFinishedGoodSubCategory
        End Get
        Set(ByVal value As String)
            _OrderTermFinishedGoodSubCategory = value
        End Set
    End Property
    Public Property Pk_MsFinishedGoodSubCategory() As Int64
        Get
            Pk_MsFinishedGoodSubCategory = _PkFinishedGoodSubCategory
        End Get
        Set(ByVal value As Int64)
            _PkFinishedGoodSubCategory = value
        End Set
    End Property
    Public Property FkFinishedGood() As Int64
        Get
            FkFinishedGood = _fkFinishedGood
        End Get
        Set(ByVal value As Int64)
            _fkFinishedGood = value
        End Set
    End Property
    Public Property FkCatFinishedGood() As String
        Get
            FkCatFinishedGood = _fkCatFinishedGood
        End Get
        Set(ByVal value As String)
            _fkCatFinishedGood = value
        End Set
    End Property
    'Raw Material Sub Category'
    Public Property PageRawMaterialSubCategory As String
        Get
            PageRawMaterialSubCategory = _PageRawMaterialSubCategory
        End Get
        Set(ByVal value As String)
            _PageRawMaterialSubCategory = value
        End Set
    End Property

    Public Property RawMaterialSubCategoryCode() As String
        Get
            RawMaterialSubCategoryCode = _RawMaterialSubCategoryCode
        End Get
        Set(ByVal value As String)
            _RawMaterialSubCategoryCode = value
        End Set
    End Property

    Public Property RawMaterialSubCategoryName() As String
        Get
            RawMaterialSubCategoryName = _RawMaterialSubCategoryname
        End Get
        Set(ByVal value As String)
            _RawMaterialSubCategoryname = value
        End Set
    End Property

    Public Property PICByRawMaterialSubCategory() As Int64
        Get
            PICByRawMaterialSubCategory = _PICByRawMaterialSubCategory
        End Get
        Set(ByVal value As Int64)
            _PICByRawMaterialSubCategory = value
        End Set
    End Property

    Public Property DescriptionRawMaterialSubCategory() As String
        Get
            DescriptionRawMaterialSubCategory = _DescriptionRawMaterialSubCategory
        End Get
        Set(ByVal value As String)
            _DescriptionRawMaterialSubCategory = value
        End Set
    End Property

    Public Property PICDateRawMaterialSubCategory() As DateTime
        Get
            PICDateRawMaterialSubCategory = _PICDateRawMaterialSubCategory
        End Get
        Set(ByVal value As DateTime)
            _PICDateRawMaterialSubCategory = value
        End Set
    End Property

    Public Property strSearch1RawMaterialSubCategory() As String
        Get
            strSearch1RawMaterialSubCategory = _strSearch1RawMaterialSubCategory
        End Get
        Set(ByVal value As String)
            _strSearch1RawMaterialSubCategory = value
        End Set
    End Property

    Public Property TypeRawMaterialSubCategory As String
        Get
            TypeRawMaterialSubCategory = _TypeRawMaterialSubCategory
        End Get
        Set(ByVal value As String)
            _TypeRawMaterialSubCategory = value
        End Set
    End Property

    Public Property strSearch2RawMaterialSubCategory() As String
        Get
            strSearch2RawMaterialSubCategory = _strSearch2RawMaterialSubCategory
        End Get
        Set(ByVal value As String)
            _strSearch2RawMaterialSubCategory = value
        End Set
    End Property

    Public Property SearchTermRawMaterialSubCategory() As String
        Get
            SearchTermRawMaterialSubCategory = _SearchTermRawMaterialSubCategory
        End Get
        Set(ByVal value As String)
            _SearchTermRawMaterialSubCategory = value
        End Set
    End Property

    Public Property CurrentPageRawMaterialSubCategory() As Integer
        Get
            CurrentPageRawMaterialSubCategory = _CurrentPageRawMaterialSubCategory
        End Get
        Set(ByVal value As Integer)
            _CurrentPageRawMaterialSubCategory = value
        End Set
    End Property

    Public ReadOnly Property ResultRawMaterialSubCategory() As Integer
        Get
            ResultRawMaterialSubCategory = _ResultRawMaterialSubCategory
        End Get
    End Property

    Public Property OrderTermRawMaterialSubCategory() As String
        Get
            OrderTermRawMaterialSubCategory = _OrderTermRawMaterialSubCategory
        End Get
        Set(ByVal value As String)
            _OrderTermRawMaterialSubCategory = value
        End Set
    End Property
    Public Property Pk_MsRawMaterialSubCategory() As Int64
        Get
            Pk_MsRawMaterialSubCategory = _PkRawMaterialSubCategory
        End Get
        Set(ByVal value As Int64)
            _PkRawMaterialSubCategory = value
        End Set
    End Property
    Public Property FkRawMaterial() As Int64
        Get
            FkRawMaterial = _fkRawMaterial
        End Get
        Set(ByVal value As Int64)
            _fkRawMaterial = value
        End Set
    End Property
    Public Property FkSubRawMaterial() As String
        Get
            FkSubRawMaterial = _fkSubRawMaterial
        End Get
        Set(ByVal value As String)
            _fkSubRawMaterial = value
        End Set
    End Property
    'Brand'
    Public Property PageBrand As String
        Get
            PageBrand = _PageBrand
        End Get
        Set(ByVal value As String)
            _PageBrand = value
        End Set
    End Property

    Public Property BrandCode() As String
        Get
            BrandCode = _BrandCode
        End Get
        Set(ByVal value As String)
            _BrandCode = value
        End Set
    End Property

    Public Property BrandName() As String
        Get
            BrandName = _BrandName
        End Get
        Set(ByVal value As String)
            _BrandName = value
        End Set
    End Property

    Public Property PICByBrand() As Int64
        Get
            PICByBrand = _PICByBrand
        End Get
        Set(ByVal value As Int64)
            _PICByBrand = value
        End Set
    End Property

    Public Property DescriptionBrand() As String
        Get
            DescriptionBrand = _DescriptionBrand
        End Get
        Set(ByVal value As String)
            _DescriptionBrand = value
        End Set
    End Property

    Public Property PICDateBrand() As DateTime
        Get
            PICDateBrand = _PICDateBrand
        End Get
        Set(ByVal value As DateTime)
            _PICDateBrand = value
        End Set
    End Property

    Public Property strSearch1Brand() As String
        Get
            strSearch1Brand = _strSearch1Brand
        End Get
        Set(ByVal value As String)
            _strSearch1Brand = value
        End Set
    End Property

    Public Property TypeBrand As String
        Get
            TypeBrand = _TypeBrand
        End Get
        Set(ByVal value As String)
            _TypeBrand = value
        End Set
    End Property

    Public Property strSearch2Brand() As String
        Get
            strSearch2Brand = _strSearch2Brand
        End Get
        Set(ByVal value As String)
            _strSearch2Brand = value
        End Set
    End Property

    Public Property SearchTermBrand() As String
        Get
            SearchTermBrand = _SearchTermBrand
        End Get
        Set(ByVal value As String)
            _SearchTermBrand = value
        End Set
    End Property

    Public Property CurrentPageBrand() As Integer
        Get
            CurrentPageBrand = _CurrentPageBrand
        End Get
        Set(ByVal value As Integer)
            _CurrentPageBrand = value
        End Set
    End Property

    Public ReadOnly Property ResultBrand() As Integer
        Get
            ResultBrand = _ResultBrand
        End Get
    End Property

    Public Property OrderTermBrand() As String
        Get
            OrderTermBrand = _OrderTermBrand
        End Get
        Set(ByVal value As String)
            _OrderTermBrand = value
        End Set
    End Property
    Public Property Pk_MsBrand() As Int64
        Get
            Pk_MsBrand = _Pk_MsBrand
        End Get
        Set(ByVal value As Int64)
            _Pk_MsBrand = value
        End Set
    End Property

    'Machine'
    Public Property Pk_MsMachine As Int64
        Get
            Pk_MsMachine = _Pk_MsMachine
        End Get
        Set(ByVal value As Int64)
            _Pk_MsMachine = value
        End Set
    End Property
    Public Property MachineCode As String
        Get
            MachineCode = _MachineCode
        End Get
        Set(ByVal value As String)
            _MachineCode = value
        End Set
    End Property
    Public Property Fk_TrAssetRegistrationMachine As Int64
        Get
            Fk_TrAssetRegistrationMachine = _Fk_TrAssetRegistrationMachine
        End Get
        Set(ByVal value As Int64)
            _Fk_TrAssetRegistrationMachine = value
        End Set
    End Property
    Public Property MachineName As String
        Get
            MachineName = _MachineName
        End Get
        Set(ByVal value As String)
            _MachineName = value
        End Set
    End Property
    Public Property MachineType As String
        Get
            MachineType = _MachineType
        End Get
        Set(ByVal value As String)
            _MachineType = value
        End Set
    End Property
    Public Property MachineStatus As String
        Get
            MachineStatus = _MachineStatus
        End Get
        Set(ByVal value As String)
            _MachineStatus = value
        End Set
    End Property
    Public Property Fk_MsChamberMachine As Int64
        Get
            Fk_MsChamberMachine = _Fk_MsChamberMachine
        End Get
        Set(ByVal value As Int64)
            _Fk_MsChamberMachine = value
        End Set
    End Property
    Public Property ChamberNameMachine As String
        Get
            ChamberNameMachine = _ChamberNameMachine
        End Get
        Set(ByVal value As String)
            _ChamberNameMachine = value
        End Set
    End Property
    Public Property MachineLength As Decimal
        Get
            MachineLength = _MachineLength
        End Get
        Set(ByVal value As Decimal)
            _MachineLength = value
        End Set
    End Property
    Public Property MachineWidth As Decimal
        Get
            MachineWidth = _MachineWidth
        End Get
        Set(ByVal value As Decimal)
            _MachineWidth = value
        End Set
    End Property

    Public Property fk_UomMachineDimension As Int64
        Get
            fk_UomMachineDimension = _Fk_UoMMachineDimension
        End Get
        Set(ByVal value As Int64)
            _Fk_UoMMachineDimension = value
        End Set
    End Property
    Public Property UomMachineDimension As String
        Get
            UomMachineDimension = _UomMachineDimension
        End Get
        Set(ByVal value As String)
            _UomMachineDimension = value
        End Set
    End Property
    Public Property YearPurchase As Integer
        Get
            YearPurchase = _YearPurchase
        End Get
        Set(ByVal value As Integer)
            _YearPurchase = value
        End Set
    End Property
    Public Property MachineDescription As String
        Get
            MachineDescription = _MachineDescription
        End Get
        Set(ByVal value As String)
            _MachineDescription = value
        End Set
    End Property
    Public Property Fk_MsPlantMachine As Int64
        Get
            Fk_MsPlantMachine = _Fk_MsPlantMachine
        End Get
        Set(ByVal value As Int64)
            _Fk_MsPlantMachine = value
        End Set
    End Property
    Public Property PlantMachine As String
        Get
            PlantMachine = _PlantMachine
        End Get
        Set(ByVal value As String)
            _PlantMachine = value
        End Set
    End Property
    Public Property Fk_MsAreaMachine As Int64
        Get
            Fk_MsAreaMachine = _Fk_MsAreaMachine
        End Get
        Set(ByVal value As Int64)
            _Fk_MsAreaMachine = value
        End Set
    End Property
    Public Property AreaMachine As String
        Get
            AreaMachine = _AreaMachine
        End Get
        Set(ByVal value As String)
            _AreaMachine = value
        End Set
    End Property
    Public Property Fk_MsDepartmentMachine As Int64
        Get
            Fk_MsDepartmentMachine = _Fk_MsDepartmentMachine
        End Get
        Set(ByVal value As Int64)
            _Fk_MsDepartmentMachine = value
        End Set
    End Property
    Public Property DepartmentMachine As String
        Get
            DepartmentMachine = _DepartmentMachine
        End Get
        Set(ByVal value As String)
            _DepartmentMachine = value
        End Set
    End Property
    Public Property PICByMachine As Int64
        Get
            PICByMachine = _PICByMachine
        End Get
        Set(ByVal value As Int64)
            _PICByMachine = value
        End Set
    End Property
    Public Property PICDateMachine As DateTime
        Get
            PICDateMachine = _PICDateMachine
        End Get
        Set(ByVal value As DateTime)
            _PICDateMachine = value
        End Set
    End Property
    Public Property PageMachine As String
        Get
            PageMachine = _PageMachine
        End Get
        Set(ByVal value As String)
            _PageMachine = value
        End Set
    End Property
    Public Property TypeMachine As String
        Get
            TypeMachine = _TypeMachine
        End Get
        Set(ByVal value As String)
            _TypeMachine = value
        End Set
    End Property
    Public Property DescriptionMachine As String
        Get
            DescriptionMachine = _DescriptionMachine
        End Get
        Set(ByVal value As String)
            _DescriptionMachine = value
        End Set
    End Property
    Public Property SearchTermMachine As String
        Get
            SearchTermMachine = _SearchTermMachine
        End Get
        Set(ByVal value As String)
            _SearchTermMachine = value
        End Set
    End Property
    Public Property CurrentPageMachine As Integer
        Get
            CurrentPageMachine = _CurrentPageMachine
        End Get
        Set(ByVal value As Integer)
            _CurrentPageMachine = value
        End Set
    End Property
    Public Property ResultMachine As Integer
        Get
            ResultMachine = _ResultMachine
        End Get
        Set(ByVal value As Integer)
            _ResultMachine = value
        End Set
    End Property
    Public Property OrderTermMachine As String
        Get
            OrderTermMachine = _OrderTermMachine
        End Get
        Set(ByVal value As String)
            _OrderTermMachine = value
        End Set
    End Property
    Public Property strSearch1Machine As String
        Get
            strSearch1Machine = _strSearch1Machine
        End Get
        Set(ByVal value As String)
            _strSearch1Machine = value
        End Set
    End Property
    Public Property strSearch2Machine As String
        Get
            strSearch2Machine = _strSearch2Machine
        End Get
        Set(ByVal value As String)
            _strSearch2Machine = value
        End Set
    End Property
    Public Property strSearch3Machine As String
        Get
            strSearch3Machine = _strSearch3Machine
        End Get
        Set(ByVal value As String)
            _strSearch3Machine = value
        End Set
    End Property
    Public Property strSearch4Machine As String
        Get
            strSearch4Machine = _strSearch4Machine
        End Get
        Set(ByVal value As String)
            _strSearch4Machine = value
        End Set
    End Property
    Public Property strSearch5Machine As String
        Get
            strSearch5Machine = _strSearch5Machine
        End Get
        Set(ByVal value As String)
            _strSearch5Machine = value
        End Set
    End Property

    Public Property PICByMoulding As Object
    Public Property PICDateMoulding As Date
    Public Property DescriptionMoulding As String
    Public Property strSearch2Moulding As Object
#End Region

#Region "Retrieve"
    'Moulding'
    Public Function RetrieveToolingSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ToolingCode", SqlDbType.VarChar, 20).Value = _strSearch1Tooling
            SqlCmd.Parameters.Add("@ToolingName", SqlDbType.VarChar, 50).Value = _strSearch2Tooling
            SqlCmd.Parameters.Add("@Customer", SqlDbType.VarChar, 50).Value = _strSearch3Tooling
            SqlCmd.Parameters.Add("@Item", SqlDbType.VarChar, 50).Value = If(IsNothing(_strSearch4Tooling), "", _strSearch4Tooling)
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermTooling
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageTooling
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermTooling
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "ToolingHeader_RetrieveBySearch @ToolingCode,@ToolingName,@Customer,@Item, @SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveToolingReportSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@StartDate", SqlDbType.VarChar, 20).Value = _strSearch1Tooling
            SqlCmd.Parameters.Add("@EndDate", SqlDbType.VarChar, 50).Value = _strSearch2Tooling
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageTooling
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermTooling
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "ToolingReport_RetrieveBySearch @StartDate,@EndDate,@CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveToolingPPICSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ToolingCode", SqlDbType.VarChar, 20).Value = _strSearch1Tooling
            SqlCmd.Parameters.Add("@ToolingName", SqlDbType.VarChar, 50).Value = _strSearch2Tooling
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermTooling
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageTooling
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermTooling
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "ToolingPPICPopUpAll_RetrieveBySearch @ToolingCode,@ToolingName, @SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveToolingSearchXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ToolingCode", SqlDbType.VarChar, 20).Value = _strSearch1Tooling
            SqlCmd.Parameters.Add("@ToolingName", SqlDbType.VarChar, 50).Value = _strSearch2Tooling
            SqlCmd.Parameters.Add("@Customer", SqlDbType.VarChar, 50).Value = _strSearch3Tooling
            SqlCmd.Parameters.Add("@Item", SqlDbType.VarChar, 50).Value = _strSearch4Tooling
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermTooling
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageTooling
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermTooling
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "ToolingHeader_RetrieveByXLSSearch @ToolingCode,@ToolingName,@Customer,@Item, @SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveToolingReportXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@StartDate", SqlDbType.VarChar, 500).Value = _strSearch1Tooling
            SqlCmd.Parameters.Add("@EndDate", SqlDbType.VarChar, 500).Value = _strSearch2Tooling
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageTooling
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermTooling
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ToolingHeaderReport_RetrieveAllXLS @StartDate, @EndDate, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveToolingXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermTooling
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageTooling
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermTooling
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ToolingHeader_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    'Public Function ReportTooling(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
    '    Dim SqlConn As New SqlConnection(_IBSConnectionString)
    '    Dim SqlCmd As New SqlCommand
    '    Try
    '        SqlConn.Open()
    '        SqlCmd.Parameters.Add("@CustomerCode", SqlDbType.VarChar, 20).Value = _C
    '        SqlCmd.Parameters.Add("@MouldingCode", SqlDbType.VarChar, 10).Value = _MouldingCode

    '        SqlCmd.CommandType = CommandType.Text

    '        SqlCmd.CommandText = "ReportMoulding @CustCode,@MouldingCode"

    '        SqlCmd.Connection = SqlConn
    '        Dim SqlDa As New SqlDataAdapter(SqlCmd)
    '        SqlDa.Fill(dsData)

    '        Return True
    '    Catch ex As Exception
    '        strErrorMessage = ex.Message
    '        Return False
    '    Finally
    '        SqlConn.Close()
    '    End Try
    'End Function
    Public Function RetrieveTooling(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermTooling
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageTooling
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermTooling
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ToolingHeader_RetrieveAll  @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveToolingByPk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsToolingheader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ToolingHeader_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("ToolingCode")) Then _ToolingCode = dr("ToolingCode")
                If Not IsDBNull(dr("ToolingName")) Then _ToolingName = dr("ToolingName")
                If Not IsDBNull(dr("ToolingDate")) Then _ToolingDate = dr("ToolingDate")
                If Not IsDBNull(dr("ToolingType")) Then _ToolingType = dr("ToolingType")
                If Not IsDBNull(dr("Cavity")) Then _Cavity = dr("Cavity")
                If Not IsDBNull(dr("Category")) Then _Category = dr("Category")
                'If Not IsDBNull(dr("Fk_MsItemParent")) Then _Fk_MsItemTooling = dr("Fk_MsItemParent")
                'If Not IsDBNull(dr("ItemParentCode")) Then _ItemCodeTooling = dr("ItemParentCode")
                'If Not IsDBNull(dr("ItemParentName")) Then _ItemNameTooling = dr("ItemParentName")
                'If Not IsDBNull(dr("ItemCategoryName")) Then _ItemCategoryTooling = dr("ItemCategoryName")
                'If Not IsDBNull(dr("PartNumber")) Then _PartNumberTooling = dr("PartNumber")
                If Not IsDBNull(dr("Fk_MsCustomer")) Then _Fk_MsCustomerTooling = dr("Fk_MsCustomer")
                If Not IsDBNull(dr("CustCode")) Then _CustomerCodeTooling = dr("CustCode")
                If Not IsDBNull(dr("CustName")) Then _CustomerNameTooling = dr("CustName")
                If Not IsDBNull(dr("StartDate")) Then _ToolingStartDate = dr("StartDate")
                If Not IsDBNull(dr("FinishDate")) Then _ToolingFinishDate = dr("FinishDate")
                If Not IsDBNull(dr("DimensionLength")) Then _DimensionLengthTooling = dr("DimensionLength")
                If Not IsDBNull(dr("DimensionWidth")) Then _DimensionWidthTooling = dr("DimensionWidth")
                If Not IsDBNull(dr("DimensionHeight")) Then _DimensionHeightTooling = dr("DimensionHeight")
                If Not IsDBNull(dr("Fk_UomDimension")) Then _Fk_UomDimensionTooling = dr("Fk_UomDimension")
                If Not IsDBNull(dr("UomDimension")) Then _UomDimensionTooling = dr("UomDimension")
                If Not IsDBNull(dr("ToolingGender")) Then _ToolingMaleFemale = dr("ToolingGender")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveToolingFGDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkToolingHeader", SqlDbType.BigInt).Value = _Pk_MsToolingheader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ToolingFGDetail_RetrievebyPk @FkToolingHeader"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveToolingDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkToolingHeader", SqlDbType.BigInt).Value = _Pk_MsToolingheader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ToolingDetail_RetrievebyPk @FkToolingHeader"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function Tooling_GetLastRunningNumber(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ToolingForm", SqlDbType.VarChar, 10).Value = _Fk_CreatorUserTooling
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Tooling_GetLastRunningNumber @ToolingForm"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultToolingAuto = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveToolingGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = ""
            SqlCmd.Parameters.Add("@SortColumn", SqlDbType.VarChar, 100).Value = "ToolingCode"
            SqlCmd.Parameters.Add("@SortOrder", SqlDbType.VarChar, 100).Value = "ASC"
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ToolingPopUpAll_RetrieveAll @SearchTerm, @SortColumn, @SortOrder"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveToolingPPICGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermTooling
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageTooling
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermTooling
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ToolingPPICPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveMachineGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermMachine
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageMachine
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermMachine
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MachinePopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    'Chamber'
    Public Function RetrieveChamberSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ChamberCode", SqlDbType.VarChar, 50).Value = _strSearch1Chamber
            SqlCmd.Parameters.Add("@ChamberName", SqlDbType.VarChar, 50).Value = _strSearch2Chamber
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermChamber
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageChamber
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermChamber
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Chamber_RetrieveBySearch @ChamberCode,@ChamberName, @SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveChamberSearchXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ChamberCode", SqlDbType.VarChar, 50).Value = _strSearch1Chamber
            SqlCmd.Parameters.Add("@ChamberName", SqlDbType.VarChar, 50).Value = _strSearch2Chamber
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermChamber
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageChamber
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermChamber
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Chamber_RetrieveBySearchXLS @ChamberCode,@ChamberName, @SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveChamber(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            If _ChamberCode <> "" Then
                SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 10).Value = _ChamberCode
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "Chamber_SearchByCode @Code"
            Else
                SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermChamber
                SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageChamber
                SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermChamber
                SqlCmd.CommandType = CommandType.Text

                SqlCmd.CommandText = "Chamber_RetrieveAll  @SearchTerm, @CurrentPage, @OrderTerm"
            End If
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveChamberXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermChamber
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageChamber
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermChamber
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Chamber_RetrieveAllXLS  @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CheckChamber(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ChamberCode", SqlDbType.VarChar, 50).Value = _ChamberCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Chamber_Check @ChamberCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("ChamberCode")) Then _ResultChamber = SqlDr("ChamberCode")
                _ChamberCode = ("ChamberCode")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveChambers(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkChamber
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Chamber_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("ChamberCode")) Then _ChamberCode = dr("ChamberCode")
                If Not IsDBNull(dr("ChamberName")) Then _Chambername = dr("ChamberName")
                If Not IsDBNull(dr("ChamberLength")) Then _ChamberLength = dr("ChamberLength")
                If Not IsDBNull(dr("ChamberWidth")) Then _ChamberWidth = dr("ChamberWidth")
                If Not IsDBNull(dr("ChamberHeight")) Then _ChamberHeight = dr("ChamberHeight")
                'If Not IsDBNull(dr("Fk_UomDimension")) Then _Fk_UomDimensionChamber = dr("Fk_UomDimension")
                'If Not IsDBNull(dr("UomDimension")) Then _UomDimensionChamber = dr("UomDimension")
                If Not IsDBNull(dr("Description")) Then _DescriptionChamber = dr("Description")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveMachineSteamChamberDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk_MsChamber", SqlDbType.BigInt).Value = _PkChamber
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MachineSteamChamberDetail_RetrievByPk @Fk_MsChamber"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveChamberGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermChamber
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageChamber
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermChamber
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ChamberPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveWarehouse(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTermGudang", SqlDbType.VarChar, 500).Value = _SearchTermGudang
            SqlCmd.Parameters.Add("@CurrentPageGudang", SqlDbType.Int).Value = _CurrentPageGudang
            SqlCmd.Parameters.Add("@OrderTermGudang", SqlDbType.VarChar, 100).Value = _OrderTermGudang
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Warehouse_RetrieveAll @SearchTermGudang, @CurrentPageGudang, @OrderTermGudang"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)
            If dsData.Tables(0).Rows.Count > 0 Then

            End If
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveWarehouseXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTermGudang", SqlDbType.VarChar, 500).Value = _SearchTermGudang
            SqlCmd.Parameters.Add("@CurrentPageGudang", SqlDbType.Int).Value = _CurrentPageGudang
            SqlCmd.Parameters.Add("@OrderTermGudang", SqlDbType.VarChar, 100).Value = _OrderTermGudang
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Warehouse_RetrieveAllXLS @SearchTermGudang, @CurrentPageGudang, @OrderTermGudang"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)
            If dsData.Tables(0).Rows.Count > 0 Then

            End If
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveUOMGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermUOM
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageUOM
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermUOM
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UOMPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveUOM(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermUOM
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageUOM
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermUOM
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "UOM_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)
            If dsData.Tables(0).Rows.Count > 0 Then

            End If
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveUOMXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermUOM
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageUOM
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermUOM
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "UOM_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)
            If dsData.Tables(0).Rows.Count > 0 Then

            End If
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveWarehouseByPk(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PKGudang
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Warehouse_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("WarehouseCode")) Then _WarehouseCode = dr("WarehouseCode")
                If Not IsDBNull(dr("WarehouseName")) Then _Warehousename = dr("WarehouseName")
                If Not IsDBNull(dr("Fk_MsBranch")) Then _FK_BranchGudang = dr("Fk_MsBranch")
                If Not IsDBNull(dr("BranchName")) Then _BranchNameGudang = dr("BranchName")
                If Not IsDBNull(dr("Fk_COA")) Then _FKCoaGudang = dr("Fk_COA")
                If Not IsDBNull(dr("COAName")) Then _CoaGudang = dr("COAName")
                If Not IsDBNull(dr("VolumeLength")) Then _VolumeLengthGudang = dr("VolumeLength")
                If Not IsDBNull(dr("VolumeWidth")) Then _VolumeWidthGudang = dr("VolumeWidth")
                If Not IsDBNull(dr("VolumeHeight")) Then _VolumeHeightGudang = dr("VolumeHeight")
                If Not IsDBNull(dr("Fk_UomVolume")) Then _Fk_UomVolumeGudang = dr("Fk_UomVolume")
                If Not IsDBNull(dr("UOMVolume")) Then _UomVolumeGudang = dr("UOMVolume")
                If Not IsDBNull(dr("Description")) Then _DescriptionGudang = dr("Description")
                'If Not IsDBNull(dr("WarehouseType")) Then _WarehouseType = dr("WarehouseType")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveUOMByPk(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkUOM
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UOM_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("UoMCode")) Then _UOMCode = dr("UoMCode")
                If Not IsDBNull(dr("UoMName")) Then _UOMName = dr("UoMName")
                'If Not IsDBNull(dr("UomConversionValue")) Then _UOMConversionValue = dr("UomConversionValue")
                'If Not IsDBNull(dr("UomConversion")) Then _UOMConversion = dr("UomConversion")
                'If Not IsDBNull(dr("UomNameConversion")) Then _UOMNameConversion = dr("UomNameConversion")
                If Not IsDBNull(dr("Description")) Then _DescriptionUOM = dr("Description")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveUOMConversion(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UOMConversion_Retrieve"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveWarehouseSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@WarehouseCode", SqlDbType.VarChar, 10).Value = _strSearch1Gudang
            SqlCmd.Parameters.Add("@WarehouseName", SqlDbType.VarChar, 50).Value = _strSearch2Gudang
            SqlCmd.Parameters.Add("@Plant", SqlDbType.VarChar, 50).Value = _strSearch3Gudang
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermGudang
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageGudang
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermGudang
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Warehouse_RetrieveBySearch @WarehouseCode,@WarehouseName, @Plant,@SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveWarehouseSearchXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@WarehouseCode", SqlDbType.VarChar, 10).Value = _strSearch1Gudang
            SqlCmd.Parameters.Add("@WarehouseName", SqlDbType.VarChar, 50).Value = _strSearch2Gudang
            SqlCmd.Parameters.Add("@Plant", SqlDbType.VarChar, 50).Value = _strSearch3Gudang
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermGudang
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageGudang
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermGudang
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Warehouse_RetrieveBySearchXLS @WarehouseCode,@WarehouseName, @Plant,@SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveUOMSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@WarehouseCode", SqlDbType.VarChar, 10).Value = _strSearch1UOM
            SqlCmd.Parameters.Add("@WarehouseName", SqlDbType.VarChar, 10).Value = _strSearch2UOM
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermUOM
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageUOM
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermUOM
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "UOM_RetrieveBySearch @WarehouseCode,@WarehouseName, @SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveUOMSearchXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@WarehouseCode", SqlDbType.VarChar, 10).Value = _strSearch1UOM
            SqlCmd.Parameters.Add("@WarehouseName", SqlDbType.VarChar, 10).Value = _strSearch2UOM
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermUOM
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageUOM
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermUOM
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "UOM_RetrieveBySearchXLS @WarehouseCode,@WarehouseName, @SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CheckWarehouse(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@WarehouseCode", SqlDbType.VarChar, 10).Value = _WarehouseCode
            'SqlCmd.Parameters.Add("@WareHouseName", SqlDbType.VarChar, 50).Value = _Warehousename
            'SqlCmd.Parameters.Add("@DescriptionGudang", SqlDbType.VarChar, 255).Value = _DescriptionGudang
            'SqlCmd.Parameters.Add("@FK_BranchGudang", SqlDbType.BigInt).Value = _FK_BranchGudang
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Warehouse_Check @WarehouseCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultGudang = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CheckPlantWarehouse(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 10).Value = _BranchNameGudang
            'SqlCmd.Parameters.Add("@WareHouseName", SqlDbType.VarChar, 50).Value = _Warehousename
            'SqlCmd.Parameters.Add("@DescriptionGudang", SqlDbType.VarChar, 255).Value = _DescriptionGudang
            'SqlCmd.Parameters.Add("@FK_BranchGudang", SqlDbType.BigInt).Value = _FK_BranchGudang
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Warehouse_CheckPlant @Code"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultGudang = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CheckUOM(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@UOMCode", SqlDbType.VarChar, 10).Value = _UOMCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UOM_Check @UomCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultUOM = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveWarehouseGroupSearchPopUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1Gudang
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _strSearch2Gudang
            SqlCmd.Parameters.Add("@SearchTermGudang", SqlDbType.VarChar, 500).Value = _SearchTermGudang
            SqlCmd.Parameters.Add("@CurrentPageGudang", SqlDbType.Int).Value = _CurrentPageGudang
            SqlCmd.Parameters.Add("@OrderTermGudang", SqlDbType.VarChar, 100).Value = _OrderTermGudang
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Warehouse_Search @Code, @Name, @SearchTermGudang, @CurrentPageGudang, @OrderTermGudang"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveWarehouseViewSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1Gudang
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _strSearch2Gudang
            SqlCmd.Parameters.Add("@SearchTermGudang", SqlDbType.VarChar, 500).Value = _SearchTermGudang
            SqlCmd.Parameters.Add("@CurrentPageGudang", SqlDbType.Int).Value = _CurrentPageGudang
            SqlCmd.Parameters.Add("@OrderTermGudang", SqlDbType.VarChar, 100).Value = _OrderTermGudang
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Warehouse_RetrieveBySearch @Code, @Name, @SearchTermGudang, @CurrentPageGudang, @OrderTermGudang"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveWarehouseStockViewSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PPCode", SqlDbType.VarChar, 50).Value = _strSearch1Gudang
            SqlCmd.Parameters.Add("@PPName", SqlDbType.VarChar, 100).Value = _strSearch2Gudang
            'SqlCmd.Parameters.Add("@FGCode", SqlDbType.VarChar, 100).Value = _strSearch3Gudang
            'SqlCmd.Parameters.Add("@FGName", SqlDbType.VarChar, 100).Value = _strSearch4Gudang


            SqlCmd.Parameters.Add("@SearchTermGudang", SqlDbType.VarChar, 500).Value = _SearchTermGudang
            SqlCmd.Parameters.Add("@CurrentPageGudang", SqlDbType.Int).Value = _CurrentPageGudang
            SqlCmd.Parameters.Add("@OrderTermGudang", SqlDbType.VarChar, 100).Value = _OrderTermGudang
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "WarehousePopUpStockPart_RetrieveBySearch @PPCode, @PPName, @SearchTermGudang, @CurrentPageGudang, @OrderTermGudang"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveWarehouseStockViewFGSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            'SqlCmd.Parameters.Add("@PPCode", SqlDbType.VarChar, 50).Value = _strSearch1Gudang
            'SqlCmd.Parameters.Add("@PPName", SqlDbType.VarChar, 100).Value = _strSearch2Gudang
            SqlCmd.Parameters.Add("@FGCode", SqlDbType.VarChar, 20).Value = _strSearch3Gudang
            SqlCmd.Parameters.Add("@FGName", SqlDbType.VarChar, 100).Value = _strSearch4Gudang


            SqlCmd.Parameters.Add("@SearchTermGudang", SqlDbType.VarChar, 500).Value = _SearchTermGudang
            SqlCmd.Parameters.Add("@CurrentPageGudang", SqlDbType.Int).Value = _CurrentPageGudang
            SqlCmd.Parameters.Add("@OrderTermGudang", SqlDbType.VarChar, 100).Value = _OrderTermGudang
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "WarehousePopUpStockAll_RetrieveBySearch @FGCode, @FGName, @SearchTermGudang, @CurrentPageGudang, @OrderTermGudang"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function



    Public Function RetrieveWarehouseGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTermGudang", SqlDbType.VarChar, 500).Value = _SearchTermGudang
            SqlCmd.Parameters.Add("@CurrentPageGudang", SqlDbType.Int).Value = _CurrentPageGudang
            SqlCmd.Parameters.Add("@OrderTermGudang", SqlDbType.VarChar, 100).Value = _OrderTermGudang
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "WarehousePopUpAll_RetrieveAll @SearchTermGudang, @CurrentPageGudang, @OrderTermGudang"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveWarehouseWIPSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FGCode", SqlDbType.VarChar, 20).Value = _strSearch3Gudang
            SqlCmd.Parameters.Add("@FGName", SqlDbType.VarChar, 100).Value = _strSearch4Gudang
            SqlCmd.Parameters.Add("@SearchTermGudang", SqlDbType.VarChar, 500).Value = _SearchTermGudang
            SqlCmd.Parameters.Add("@CurrentPageGudang", SqlDbType.Int).Value = _CurrentPageGudang
            SqlCmd.Parameters.Add("@OrderTermGudang", SqlDbType.VarChar, 100).Value = _OrderTermGudang
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "WarehousePopUpStockAll_RetrieveBySearch @FGCode, @FGName, @SearchTermGudang, @CurrentPageGudang, @OrderTermGudang"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveWarehouseWIPGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTermGudang", SqlDbType.VarChar, 500).Value = _SearchTermGudang
            SqlCmd.Parameters.Add("@CurrentPageGudang", SqlDbType.Int).Value = _CurrentPageGudang
            SqlCmd.Parameters.Add("@OrderTermGudang", SqlDbType.VarChar, 100).Value = _OrderTermGudang
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "WarehousePopUpStockAll_RetrieveAll @SearchTermGudang, @CurrentPageGudang, @OrderTermGudang"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveWarehouseStockAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTermGudang", SqlDbType.VarChar, 500).Value = _SearchTermGudang
            SqlCmd.Parameters.Add("@CurrentPageGudang", SqlDbType.Int).Value = _CurrentPageGudang
            SqlCmd.Parameters.Add("@OrderTermGudang", SqlDbType.VarChar, 100).Value = _OrderTermGudang
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "WarehousePopUpStockPart_RetrieveAll @SearchTermGudang, @CurrentPageGudang, @OrderTermGudang"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveWarehouseStockFGAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTermGudang", SqlDbType.VarChar, 500).Value = _SearchTermGudang
            SqlCmd.Parameters.Add("@CurrentPageGudang", SqlDbType.Int).Value = _CurrentPageGudang
            SqlCmd.Parameters.Add("@OrderTermGudang", SqlDbType.VarChar, 100).Value = _OrderTermGudang
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "WarehousePopUpStockAll_RetrieveAll @SearchTermGudang, @CurrentPageGudang, @OrderTermGudang"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveRack(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            If _RackCode <> "" Then
                SqlCmd.Parameters.Add("@RackCode", SqlDbType.VarChar, 10).Value = _RackCode
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "Rack_SearchByCode @RackCode"
            Else

                SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
                SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageRack
                SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
                SqlCmd.CommandType = CommandType.Text

                SqlCmd.CommandText = "Rack_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            End If
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveRackXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageRack
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Rack_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveRackGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageRack
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "RackPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveRackBypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkRack
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Rack_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("RackCode")) Then _RackCode = SqlDr("RackCode")
                If Not IsDBNull(SqlDr("RackName")) Then _Rackname = SqlDr("RackName")
                If Not IsDBNull(SqlDr("Fk_MsWarehouse")) Then _Fk_MsWarehouseArea = SqlDr("Fk_MsWarehouse")
                If Not IsDBNull(SqlDr("WarehouseName")) Then _Warehousename = SqlDr("WarehouseName")
                If Not IsDBNull(SqlDr("VolumeLength")) Then _VolumeLengthRack = SqlDr("VolumeLength")
                If Not IsDBNull(SqlDr("VolumeWidth")) Then _VolumeWidthRack = SqlDr("VolumeWidth")
                If Not IsDBNull(SqlDr("VolumeHeight")) Then _VolumeHeightRack = SqlDr("VolumeHeight")
                If Not IsDBNull(SqlDr("Fk_UomVolume")) Then _Fk_UomVolumeRack = SqlDr("Fk_UomVolume")
                If Not IsDBNull(SqlDr("UOMVolume")) Then _UomVolumeRack = SqlDr("UOMVolume")
                If Not IsDBNull(SqlDr("Description")) Then _DescriptionRack = SqlDr("Description")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CheckRack(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@RackCode", SqlDbType.VarChar, 10).Value = _RackCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Rack_Check @RackCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_MsRack")) Then _Result = SqlDr("Pk_MsRack")
                _PkRack = SqlDr("Pk_MsRack")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveRackViewSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@RackCode", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@RackName", SqlDbType.VarChar, 100).Value = _strSearch2
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageRack
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Rack_RetrieveBySearch @RackCode, @RackName, @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveRackGroupSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@RackCode", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@RackName", SqlDbType.VarChar, 100).Value = _strSearch2
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageRack
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "RackPopUpAll_RetrieveBySearch @RackCode, @RackName, @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveRackViewSearchXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@RackCode", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@RackName", SqlDbType.VarChar, 100).Value = _strSearch2
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageRack
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Rack_RetrieveBySearchXLS @RackCode, @RackName, @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CheckArea(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@AreaCode", SqlDbType.VarChar, 10).Value = _AreaCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Area_Check @AreaCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultArea = SqlDr("Result")
            End While


            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveAreaGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermArea
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageArea
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermArea
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AreaPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveAreaGroupSearchPopUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1Area
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _strSearch2Area
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermArea
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageArea
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermArea
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Area_Search @Code, @Name, @SearchTerm ,@CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveArea(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            'If _AreaCode <> "" Then
            '    SqlCmd.Parameters.Add("@AreaCode", SqlDbType.VarChar, 10).Value = _AreaCode
            '    SqlCmd.CommandType = CommandType.Text
            '    SqlCmd.CommandText = "Area_SearchByCode @AreaCode"
            'Else

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermArea
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageArea
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermArea
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Area_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            'End If
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveAreaViewXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermArea
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageArea
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermArea
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Area_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveAreaViewSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1Area
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _strSearch2Area
            SqlCmd.Parameters.Add("@SearchTermArea", SqlDbType.VarChar, 500).Value = _SearchTermArea
            SqlCmd.Parameters.Add("@CurrentPageAreaArea", SqlDbType.Int).Value = _CurrentPageArea
            SqlCmd.Parameters.Add("@OrderTermArea", SqlDbType.VarChar, 100).Value = _OrderTermArea
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Area_RetrieveBySearch @Code, @Name, @SearchTermArea, @CurrentPageAreaArea, @OrderTermArea"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveAreas(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkArea
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Area_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("AreaCode")) Then _AreaCode = dr("AreaCode")
                If Not IsDBNull(dr("AreaName")) Then _AreaName = dr("AreaName")
                If Not IsDBNull(dr("WarehouseName")) Then _WarehouseNameArea = dr("WarehouseName")
                If Not IsDBNull(dr("Volume")) Then _VolumeArea = dr("Volume")
                If Not IsDBNull(dr("Description")) Then _DescriptionArea1 = dr("Description")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveAreaSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@AreaCode", SqlDbType.VarChar, 10).Value = _AreaCode
            SqlCmd.Parameters.Add("@AreaName", SqlDbType.VarChar, 50).Value = _AreaName
            SqlCmd.Parameters.Add("@SearchTermArea", SqlDbType.VarChar, 500).Value = _SearchTermArea
            SqlCmd.Parameters.Add("@CurrentPageAreaArea", SqlDbType.Int).Value = _CurrentPageArea
            SqlCmd.Parameters.Add("@OrderTermArea", SqlDbType.VarChar, 100).Value = _OrderTermArea
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Area_RetrieveBySearch @AreaCode,@AreaName, @SearchTermArea, @CurrentPageAreaArea, @OrderTermArea"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveAreaSearchXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@AreaCode", SqlDbType.VarChar, 10).Value = _strSearch1Area
            SqlCmd.Parameters.Add("@AreaName", SqlDbType.VarChar, 50).Value = _strSearch2Area
            SqlCmd.Parameters.Add("@SearchTermArea", SqlDbType.VarChar, 500).Value = _SearchTermArea
            SqlCmd.Parameters.Add("@CurrentPageAreaArea", SqlDbType.Int).Value = _CurrentPageArea
            SqlCmd.Parameters.Add("@OrderTermArea", SqlDbType.VarChar, 100).Value = _OrderTermArea
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Area_RetrieveBySearchXLS @AreaCode,@AreaName, @SearchTermArea, @CurrentPageAreaArea, @OrderTermArea"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    'Raw Material Category'
    Public Function RetrieveRawMaterialCategorySearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@RawMaterialCategoryName", SqlDbType.VarChar, 50).Value = _strSearch1RawMaterialCategory
            SqlCmd.Parameters.Add("@RawMaterialCategoryCode", SqlDbType.VarChar, 50).Value = _strSearch2RawMaterialCategory
            'SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.VarChar, 50).Value = _strSearch2

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermRawMaterialCategory
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageRawMaterialCategory
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermRawMaterialCategory
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "CategoryRawMaterial_RetrieveBySearch @RawMaterialCategoryCode,@RawMaterialCategoryName, @SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveRawMaterialCategory(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            If _RawMaterialCategoryCode <> "" Then
                SqlCmd.Parameters.Add("@RawMaterialCategoryCode", SqlDbType.VarChar, 10).Value = _RawMaterialCategoryCode
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "CategoryRawMaterial_SearchByCode @RawMaterialCategoryCode"
            Else
                SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermRawMaterialCategory
                SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageRawMaterialCategory
                SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermRawMaterialCategory
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "CategoryRawMaterial_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            End If

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CheckRawMaterialCategory(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@RawMaterialCategoryCode", SqlDbType.VarChar, 50).Value = _RawMaterialCategoryCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CategoryRawMaterial_Check @RawMaterialCategoryCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_MsCategoryRawMaterial")) Then _Result = SqlDr("Pk_MsCategoryRawMaterial")
                _PkFinishedGoodsCategory = SqlDr("Pk_MsCategoryRawMaterial")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveRawMaterialCategorys(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkRawMaterialCategory
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CategoryRawMaterial_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("CategoryRawMaterialCode")) Then _RawMaterialCategoryCode = dr("CategoryRawMaterialCode")
                If Not IsDBNull(dr("CategoryRawMaterialName")) Then _RawMaterialCategoryname = dr("CategoryRawMaterialName")
                If Not IsDBNull(dr("Description")) Then _DescriptionRawMaterialCategory = dr("Description")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    'Finished Goods Category'
    Public Function RetrieveFinishedGoodsCategorySearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FinishedGoodsCategoryName", SqlDbType.VarChar, 50).Value = _strSearch1FinishedGoodsCategory
            SqlCmd.Parameters.Add("@FinishedGoodsCategoryCode", SqlDbType.VarChar, 50).Value = _strSearch2FinishedGoodsCategory
            'SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.VarChar, 50).Value = _strSearch2

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermFinishedGoodsCategory
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageFinishedGoodsCategory
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermFinishedGoodsCategory
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "CategoryFinishedGoods_RetrieveBySearch @FinishedGoodsCategoryCode,@FinishedGoodsCategoryName, @SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveFinishedGoodsCategory(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            If _FinishedGoodsCategoryCode <> "" Then
                SqlCmd.Parameters.Add("@FinishedGoodsCategoryCode", SqlDbType.VarChar, 10).Value = _FinishedGoodsCategoryCode
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "CategoryFinishedGoods_SearchByCode @FinishedGoodsCategoryCode"
            Else
                SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermFinishedGoodsCategory
                SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageFinishedGoodsCategory
                SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermFinishedGoodsCategory
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "CategoryFinishedGoods_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            End If

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CheckFinishedGoodsCategory(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FinishedGoodsCategoryCode", SqlDbType.VarChar, 50).Value = _FinishedGoodsCategoryCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CategoryFinishedGoods_Check @FinishedGoodsCategoryCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_MsCategoryFinishedGood")) Then _Result = SqlDr("Pk_MsCategoryFinishedGood")
                _PkFinishedGoodsCategory = SqlDr("Pk_MsCategoryFinishedGood")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveFinishedGoodsCategorys(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkFinishedGoodsCategory
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CategoryFinishedGoods_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("CategoryFinishedGoodCode")) Then _FinishedGoodsCategoryCode = dr("CategoryFinishedGoodCode")
                If Not IsDBNull(dr("CategoryFinishedGoodName")) Then _FinishedGoodsCategoryname = dr("CategoryFinishedGoodName")
                If Not IsDBNull(dr("Description")) Then _DescriptionFinishedGoodsCategory = dr("Description")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    'Supporting Material Sub Category'
    Public Function CheckSupportingMaterialSubCategory(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SupportingMaterialSubCategoryCode", SqlDbType.BigInt).Value = _PkSupportingMaterialSubCategory
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SubCategorySupportingMaterial_Check @SupportingMaterialSubCategoryCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_MsSubCategorySupportingMaterial")) Then _Result = SqlDr("Pk_MsSubCategorySupportingMaterial")
                _PkFinishedGoodsCategory = SqlDr("Pk_MsSubCategorySupportingMaterial")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveSupportingMaterialSubCategorys(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkSupportingMaterialSubCategory
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SubCategorySupportingMaterial_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("SubCategorySupportingMaterialCode")) Then _SupportingMaterialSubCategoryCode = dr("SubCategorySupportingMaterialCode")
                If Not IsDBNull(dr("SubCategorySupportingMaterialName")) Then _SupportingMaterialSubCategoryname = dr("SubCategorySupportingMaterialName")
                If Not IsDBNull(dr("CategorySupportingMaterialName")) Then _fkSubSupportingMaterial = dr("CategorySupportingMaterialName")
                If Not IsDBNull(dr("Description")) Then _DescriptionSupportingMaterialSubCategory = dr("Description")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveSupportingMaterialSubCategorySearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SupportingMaterialSubCategoryName", SqlDbType.VarChar, 50).Value = _strSearch1SupportingMaterialSubCategory
            SqlCmd.Parameters.Add("@SupportingMaterialSubCategoryCode", SqlDbType.VarChar, 50).Value = _strSearch2SupportingMaterialSubCategory
            'SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.VarChar, 50).Value = _strSearch2

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermSupportingMaterialSubCategory
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageSupportingMaterialSubCategory
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermSupportingMaterialSubCategory
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "SubCategorySupportingMaterial_RetrieveBySearch @SupportingMaterialSubCategoryCode,@SupportingMaterialSubCategoryName, @SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveSupportingMaterialSubCategory(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            If _SupportingMaterialSubCategoryCode <> "" Then
                SqlCmd.Parameters.Add("@SupportingMaterialSubCategoryCode", SqlDbType.VarChar, 10).Value = _SupportingMaterialSubCategoryCode
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "SubCategorySupportingMaterial_SearchByCode @SupportingMaterialSubCategoryCode"
            Else
                SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermSupportingMaterialSubCategory
                SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageSupportingMaterialSubCategory
                SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermSupportingMaterialSubCategory
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "SubCategorySupportingMaterial_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            End If

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    'Supporting Material Category'
    Public Function CheckSupportingMaterialCategory(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SupportingMaterialCategoryCode", SqlDbType.VarChar, 50).Value = _SupportingMaterialCategoryCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CategorySupportingMaterial_Check @SupportingMaterialCategoryCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_MsCategorySupportingMaterial")) Then _Result = SqlDr("Pk_MsCategorySupportingMaterial")
                _PkSupportingMaterialCategory = SqlDr("Pk_MsCategorySupportingMaterial")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveSupportingMaterialCategorys(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkSupportingMaterialCategory
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CategorySupportingMaterial_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("CategorySupportingMaterialCode")) Then _SupportingMaterialCategoryCode = dr("CategorySupportingMaterialCode")
                If Not IsDBNull(dr("CategorySupportingMaterialName")) Then _SupportingMaterialCategoryname = dr("CategorySupportingMaterialName")
                If Not IsDBNull(dr("Description")) Then _DescriptionSupportingMaterialCategory = dr("Description")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveSupportingMaterialCategorySearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SupportingMaterialCategoryName", SqlDbType.VarChar, 50).Value = _strSearch1SupportingMaterialCategory
            SqlCmd.Parameters.Add("@SupportingMaterialCategoryCode", SqlDbType.VarChar, 50).Value = _strSearch2SupportingMaterialCategory
            'SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.VarChar, 50).Value = _strSearch2

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermSupportingMaterialCategory
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageSupportingMaterialCategory
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermSupportingMaterialCategory
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "CategorySupportingMaterial_RetrieveBySearch @SupportingMaterialCategoryCode,@SupportingMaterialCategoryName, @SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveSupportingMaterialCategory(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            If _SupportingMaterialCategoryCode <> "" Then
                SqlCmd.Parameters.Add("@SupportingMaterialCategoryCode", SqlDbType.VarChar, 10).Value = _SupportingMaterialCategoryCode
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "CategorySupportingMaterial_SearchByCode @SupportingMaterialCategoryCode"
            Else
                SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermSupportingMaterialCategory
                SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageSupportingMaterialCategory
                SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermSupportingMaterialCategory
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "CategorySupportingMaterial_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            End If

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    'Finished Good Sub Category'
    Public Function CheckFinishedGoodSubCategory(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FinishedGoodSubCategoryCode", SqlDbType.BigInt).Value = _PkFinishedGoodSubCategory
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SubCategoryFinishedGood_Check @FinishedGoodSubCategoryCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_MsSubCategoryFinishedGood")) Then _Result = SqlDr("Pk_MsSubCategoryFinishedGood")
                _PkFinishedGoodsCategory = SqlDr("Pk_MsSubCategoryFinishedGood")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveFinishedGoodSubCategorys(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkFinishedGoodSubCategory
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SubCategoryFinishedGood_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("SubCategoryFinishedGoodCode")) Then _FinishedGoodSubCategoryCode = dr("SubCategoryFinishedGoodCode")
                If Not IsDBNull(dr("SubCategoryFinishedGoodName")) Then _FinishedGoodSubCategoryname = dr("SubCategoryFinishedGoodName")
                If Not IsDBNull(dr("CategoryFinishedGoodName")) Then _fkCatFinishedGood = dr("CategoryFinishedGoodName")
                If Not IsDBNull(dr("Description")) Then _DescriptionFinishedGoodSubCategory = dr("Description")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveFinishedGoodSubCategorySearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FinishedGoodSubCategoryName", SqlDbType.VarChar, 50).Value = _strSearch1FinishedGoodSubCategory
            SqlCmd.Parameters.Add("@FinishedGoodSubCategoryCode", SqlDbType.VarChar, 50).Value = _strSearch2FinishedGoodSubCategory
            'SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.VarChar, 50).Value = _strSearch2

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermFinishedGoodSubCategory
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageFinishedGoodSubCategory
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermFinishedGoodSubCategory
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "SubCategoryFinishedGood_RetrieveBySearch @FinishedGoodSubCategoryCode,@FinishedGoodSubCategoryName, @SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveFinishedGoodSubCategory(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            If _FinishedGoodSubCategoryCode <> "" Then
                SqlCmd.Parameters.Add("@FinishedGoodSubCategoryCode", SqlDbType.VarChar, 10).Value = _FinishedGoodSubCategoryCode
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "SubCategoryFinishedGood_SearchByCode @FinishedGoodSubCategoryCode"
            Else
                SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermFinishedGoodSubCategory
                SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageFinishedGoodSubCategory
                SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermFinishedGoodSubCategory
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "SubCategoryFinishedGood_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            End If

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    'Raw Material Sub Category'
    Public Function CheckRawMaterialSubCategory(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkRawMaterialSubCategory
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SubCategoryRawMaterial_Check @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_MsSubCategoryRawMaterial")) Then _Result = SqlDr("Pk_MsSubCategoryRawMaterial")
                _PkFinishedGoodsCategory = SqlDr("Pk_MsSubCategoryRawMaterial")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveRawMaterialSubCategorys(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.VarChar, 10).Value = _PkRawMaterialSubCategory
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SubCategoryRawMaterial_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("SubCategoryRawMaterialCode")) Then _RawMaterialSubCategoryCode = dr("SubCategoryRawMaterialCode")
                If Not IsDBNull(dr("SubCategoryRawMaterialName")) Then _RawMaterialSubCategoryname = dr("SubCategoryRawMaterialName")
                If Not IsDBNull(dr("CategoryRawMaterialName")) Then _fkSubRawMaterial = dr("CategoryRawMaterialName")
                If Not IsDBNull(dr("Description")) Then _DescriptionRawMaterialSubCategory = dr("Description")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveRawMaterialSubCategorySearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@RawMaterialSubCategoryName", SqlDbType.VarChar, 50).Value = _strSearch1RawMaterialSubCategory
            SqlCmd.Parameters.Add("@RawMaterialSubCategoryCode", SqlDbType.VarChar, 50).Value = _strSearch2RawMaterialSubCategory
            'SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.VarChar, 50).Value = _strSearch2

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermRawMaterialSubCategory
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageRawMaterialSubCategory
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermRawMaterialSubCategory
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "SubCategoryRawMaterial_RetrieveBySearch @RawMaterialSubCategoryCode,@FRawMaterialSubCategoryName, @SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveRawMaterialSubCategory(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            If _RawMaterialSubCategoryCode <> "" Then
                SqlCmd.Parameters.Add("@RawMaterialSubCategoryCode", SqlDbType.VarChar, 10).Value = _RawMaterialSubCategoryCode
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "SubCategoryRawMaterial_SearchByCode @RawMaterialSubCategoryCode"
            Else
                SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermRawMaterialSubCategory
                SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageRawMaterialSubCategory
                SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermRawMaterialSubCategory
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "SubCategoryRawMaterial_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            End If

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    'Brand'
    Public Function RetrieveBrandSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@BrandCode", SqlDbType.VarChar, 50).Value = _strSearch1Brand
            SqlCmd.Parameters.Add("@BrandName", SqlDbType.VarChar, 50).Value = _strSearch2Brand
            'SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.VarChar, 50).Value = _strSearch2

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermBrand
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageBrand
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermBrand
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Brand_RetrieveBySearch @BrandCode,@BrandName, @SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveBrandViewXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsBrand
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Brand_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            dr = SqlCmd.ExecuteReader

            While dr.Read
                If Not IsDBNull(dr("BrandCode")) Then _BrandCode = dr("BrandCode")
                If Not IsDBNull(dr("BrandName")) Then _BrandName = dr("BrandName")
                If Not IsDBNull(dr("Description")) Then _DescriptionBrand = dr("Description")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveBrand(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            If _BrandCode <> "" Then
                SqlCmd.Parameters.Add("@BrandCode", SqlDbType.VarChar, 10).Value = _BrandCode
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "Brand_SearchByCode @BrandCode"
            Else
                SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermBrand
                SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageBrand
                SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermBrand
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "Brand_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            End If

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CheckBrand(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@BrandCode", SqlDbType.VarChar, 50).Value = _BrandCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Brand_Check @BrandCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_MsBrand")) Then _Result = SqlDr("Pk_MsBrand")
                _PkBrand = SqlDr("Pk_MsBrand")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function BrandViewSearchXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()

            SqlCmd.Parameters.Add("@BranchCode", SqlDbType.VarChar, 10).Value = _strSearch1Brand
            SqlCmd.Parameters.Add("@BranchName", SqlDbType.VarChar, 50).Value = _strSearch2Brand
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermBrand
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageBrand
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermBrand
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Brand_RetrieveSearchXLS @BranchCode,@BranchName, @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function BrandViewXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermBrand
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageBrand
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermBrand
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Brand_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveBrandGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermBrand
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageBrand
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermBrand
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BrandPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    'Machine'
    Public Function RetrieveMachineSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@MachineCode", SqlDbType.VarChar, 50).Value = _strSearch1Machine
            SqlCmd.Parameters.Add("@MachineName", SqlDbType.VarChar, 50).Value = _strSearch2Machine
            SqlCmd.Parameters.Add("@MachineStatus", SqlDbType.VarChar, 50).Value = _strSearch3Machine
            SqlCmd.Parameters.Add("@Location", SqlDbType.VarChar, 50).Value = _strSearch4Machine
            SqlCmd.Parameters.Add("@Department", SqlDbType.VarChar, 50).Value = _strSearch5Machine
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermMachine
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageMachine
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermMachine
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Machine_RetrieveBySearch @MachineCode,@MachineName,@MachineStatus,@Location,@Department,@SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveMachineSearchPopUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@MachineCode", SqlDbType.VarChar, 50).Value = _strSearch1Machine
            SqlCmd.Parameters.Add("@MachineName", SqlDbType.VarChar, 50).Value = _strSearch2Machine
            SqlCmd.Parameters.Add("@MachineType", SqlDbType.VarChar, 50).Value = _strSearch3Machine
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermMachine
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageMachine
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermMachine
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Machine_RetrieveBySearch @MachineCode,@MachineName,@MachineType,@SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function



    Public Function CheckMachine(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@MachineCode", SqlDbType.VarChar, 50).Value = _MachineCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Machine_Check @MachineCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultMachine = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveMachine(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermMachine
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageMachine
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermMachine
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Machine_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveMachineBypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsMachine
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Machine_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("MachineCode")) Then _MachineCode = SqlDr("MachineCode")
                If Not IsDBNull(SqlDr("Fk_TrAssetRegistration")) Then _Fk_TrAssetRegistrationMachine = SqlDr("Fk_TrAssetRegistration")
                If Not IsDBNull(SqlDr("MachineName")) Then _MachineName = SqlDr("MachineName")
                If Not IsDBNull(SqlDr("YearPurchase")) Then _YearPurchase = SqlDr("YearPurchase")
                If Not IsDBNull(SqlDr("LocationPlant")) Then _PlantMachine = SqlDr("LocationPlant")
                If Not IsDBNull(SqlDr("MachineType")) Then _MachineType = SqlDr("MachineType")
                If Not IsDBNull(SqlDr("MachineStatus")) Then _MachineStatus = SqlDr("MachineStatus")
                If Not IsDBNull(SqlDr("Location")) Then _AreaMachine = SqlDr("Location")
                If Not IsDBNull(SqlDr("Fk_MsDepartment")) Then _Fk_MsDepartmentMachine = SqlDr("Fk_MsDepartment")
                If Not IsDBNull(SqlDr("DepartmentName")) Then _DepartmentMachine = SqlDr("DepartmentName")
                If Not IsDBNull(SqlDr("Fk_MsChamber")) Then _Fk_MsChamberMachine = SqlDr("Fk_MsChamber")
                'If Not IsDBNull(SqlDr("ChamberName")) Then _ChamberNameMachine = SqlDr("ChamberName")
                If Not IsDBNull(SqlDr("MachineLength")) Then _MachineLength = SqlDr("MachineLength")
                If Not IsDBNull(SqlDr("MachineWidth")) Then _MachineWidth = SqlDr("MachineWidth")
                If Not IsDBNull(SqlDr("Fk_UomDimension")) Then _Fk_UoMMachineDimension = SqlDr("Fk_UomDimension")
                If Not IsDBNull(SqlDr("UomDimension")) Then _UomMachineDimension = SqlDr("UomDimension")
                If Not IsDBNull(SqlDr("Description")) Then _MachineDescription = SqlDr("Description")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveMachineXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermMachine
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageMachine
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermMachine
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Machine_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveMachineXLSSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@MachineCode", SqlDbType.VarChar, 50).Value = _strSearch1Machine
            SqlCmd.Parameters.Add("@MachineName", SqlDbType.VarChar, 50).Value = _strSearch2Machine
            SqlCmd.Parameters.Add("@MachineStatus", SqlDbType.VarChar, 50).Value = _strSearch3Machine
            SqlCmd.Parameters.Add("@Department", SqlDbType.VarChar, 50).Value = _strSearch4Machine
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermMachine
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageMachine
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermMachine
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Machine_RetrieveByXLSSearch @MachineCode,@MachineName,@MachineStatus,@Department,@SearchTerm, @CurrentPage, @OrderTerm"

            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveItemParentSearchPopUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearchItemParent1
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _strSearchItemParent2
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermItemParent
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageItemParent
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermItemParent
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemParent_GetDataBySearch @Code, @Name, @SearchTerm ,@CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveItemParentFGAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTermItemParent", SqlDbType.VarChar, 500).Value = _SearchTermItemParent
            SqlCmd.Parameters.Add("@CurrentPageItemParent", SqlDbType.Int).Value = _CurrentPageItemParent
            SqlCmd.Parameters.Add("@OrderTermItemParent", SqlDbType.VarChar, 100).Value = _OrderTermItemParent
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemParentFGPopUpAll_RetrieveAll @SearchTermItemParent, @CurrentPageItemParent, @OrderTermItemParent"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

#End Region

#Region "Audit Trial"
    'Moulding'
    Public Function CreateAccessTrailTooling(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByTooling
            SqlCmd.Parameters.Add("@PICDate ", SqlDbType.DateTime).Value = _PICDateTooling
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageTooling
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionTooling
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailAccess_Insert @Page,@Type,@PIC,@PICDate, @Description"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CreateActionTrailTooling(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageTooling
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeTooling
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByTooling
            SqlCmd.Parameters.Add("@PICDate ", SqlDbType.DateTime).Value = _PICDateTooling
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionTooling
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailTransaction_Insert @Page, @Type, @PIC, @PICDate, @Description"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    'Chamber'
    Public Function CreateAccessTrailChamber(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByChamber
            SqlCmd.Parameters.Add("@PICDate ", SqlDbType.DateTime).Value = _PICDateChamber
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageChamber
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionChamber
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailAccess_Insert @Page,@Type,@PIC,@PICDate, @Description"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CreateActionTrailChamber(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageChamber
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeChamber
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByChamber
            SqlCmd.Parameters.Add("@PICDate ", SqlDbType.DateTime).Value = _PICDateChamber
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionChamber
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailTransaction_Insert @Page, @Type, @PIC, @PICDate, @Description"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CreateAccessTrailUOM(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByUOM
            SqlCmd.Parameters.Add("@PICDateUOM", SqlDbType.DateTime).Value = _PICDateUOM
            SqlCmd.Parameters.Add("@PageUOM", SqlDbType.VarChar, 50).Value = _PageUOM
            SqlCmd.Parameters.Add("@TypeUOM", SqlDbType.VarChar, 50).Value = "Accessing PageUOM"
            SqlCmd.Parameters.Add("@DescriptionUOM", SqlDbType.VarChar, -1).Value = _DescriptionUOM
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailAccess_Insert @PageUOM,@TypeUOM,@PIC,@PICDateUOM, @DescriptionUOM"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CreateActionTrailUOM(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pageuom", SqlDbType.VarChar, 50).Value = _PageUOM
            SqlCmd.Parameters.Add("@TypeUOM", SqlDbType.VarChar, 50).Value = _TypeUOM
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByUOM
            SqlCmd.Parameters.Add("@PICDateUOM", SqlDbType.DateTime).Value = _PICDateUOM
            SqlCmd.Parameters.Add("@DescriptionUOM", SqlDbType.VarChar, -1).Value = _DescriptionUOM
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailTransaction_Insert @PageUOM, @TypeUOM, @PIC, @PICDateUOM, @DescriptionUOM"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CreateAccessTrailCategoryFinishedGoods(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByFinishedGoodsCategory
            SqlCmd.Parameters.Add("@PICDateCategoryFinishedGoods", SqlDbType.DateTime).Value = _PICDateFinishedGoodsCategory
            SqlCmd.Parameters.Add("@PageCategoryFinishedGoods", SqlDbType.VarChar, 50).Value = _PageFinishedGoodsCategory
            SqlCmd.Parameters.Add("@TypeCategoryFinishedGoods", SqlDbType.VarChar, 50).Value = "Accessing PageCategoryFinishedGoods"
            SqlCmd.Parameters.Add("@DescriptionCategoryFinishedGoods", SqlDbType.VarChar, -1).Value = _DescriptionFinishedGoodsCategory
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailAccess_Insert @PageCategoryFinishedGoods,@TypeCategoryFinishedGoods,@PIC,@PICDateCategoryFinishedGoods, @DescriptionCategoryFinishedGoods"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CreateActionTrailCategoryFinishedGoods(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PageCategoryFinishedGoods", SqlDbType.VarChar, 50).Value = _PageFinishedGoodsCategory
            SqlCmd.Parameters.Add("@TypeCategoryFinishedGoods", SqlDbType.VarChar, 50).Value = _TypeFinishedGoodsCategory
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByFinishedGoodsCategory
            SqlCmd.Parameters.Add("@PICDateCategoryFinishedGoods", SqlDbType.DateTime).Value = _PICDateFinishedGoodsCategory
            SqlCmd.Parameters.Add("@DescriptionCategoryFinishedGoods", SqlDbType.VarChar, -1).Value = _DescriptionFinishedGoodsCategory
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailTransaction_Insert @PageCategoryFinishedGoods, @TypeCategoryFinishedGoods, @PIC, @PICDateCategoryFinishedGoods, @DescriptionCategoryFinishedGoods"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CreateAccessTrailCategoryRawMaterial(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByRawMaterialCategory
            SqlCmd.Parameters.Add("@PICDateCategoryRawMaterial", SqlDbType.DateTime).Value = _PICDateRawMaterialCategory
            SqlCmd.Parameters.Add("@PageCategoryRawMaterial", SqlDbType.VarChar, 50).Value = _PageRawMaterialCategory
            SqlCmd.Parameters.Add("@TypeCategoryRawMaterial", SqlDbType.VarChar, 50).Value = "Accessing PageCategoryRawMaterial"
            SqlCmd.Parameters.Add("@DescriptionCategoryRawMaterial", SqlDbType.VarChar, -1).Value = _DescriptionRawMaterialCategory
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailAccess_Insert @PageCategoryRawMaterial,@TypeCategoryRawMaterial,@PIC,@PICDateCategoryRawMaterial, @DescriptionCategoryRawMaterial"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CreateActionTrailCategoryRawMaterial(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PageCategoryRawMaterial", SqlDbType.VarChar, 50).Value = _PageRawMaterialCategory
            SqlCmd.Parameters.Add("@TypeCategoryRawMaterial", SqlDbType.VarChar, 50).Value = _TypeRawMaterialCategory
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByRawMaterialCategory
            SqlCmd.Parameters.Add("@PICDateCategoryRawMaterial", SqlDbType.DateTime).Value = _PICDateRawMaterialCategory
            SqlCmd.Parameters.Add("@DescriptionCategoryRawMaterial", SqlDbType.VarChar, -1).Value = _DescriptionRawMaterialCategory
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailTransaction_Insert @PageCategoryRawMaterial, @TypeCategoryRawMaterial, @PIC, @PICDateCategoryRawMaterial, @DescriptionCategoryRawMaterial"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CreateAccessTrailGudang(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByGudang
            SqlCmd.Parameters.Add("@PICDateGudang", SqlDbType.DateTime).Value = _PICDateGudang
            SqlCmd.Parameters.Add("@PageGudang", SqlDbType.VarChar, 50).Value = _PageGudang
            SqlCmd.Parameters.Add("@TypeGudang", SqlDbType.VarChar, 50).Value = "Accessing PageGudang"
            SqlCmd.Parameters.Add("@DescriptionGudang", SqlDbType.VarChar, -1).Value = _DescriptionGudang
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailAccess_Insert @PageGudang,@TypeGudang,@PIC,@PICDateGudang, @DescriptionGudang"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CreateActionTrailGudang(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PageGudang", SqlDbType.VarChar, 50).Value = _PageGudang
            SqlCmd.Parameters.Add("@TypeGudang", SqlDbType.VarChar, 50).Value = _TypeGudang
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByGudang
            SqlCmd.Parameters.Add("@PICDateGudang", SqlDbType.DateTime).Value = _PICDateGudang
            SqlCmd.Parameters.Add("@DescriptionGudang", SqlDbType.VarChar, -1).Value = _DescriptionGudang
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailTransaction_Insert @PageGudang, @TypeGudang, @PIC, @PICDateGudang, @DescriptionGudang"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CreateAccessTrailArea(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByArea
            SqlCmd.Parameters.Add("@PICDateArea", SqlDbType.DateTime).Value = _PICDateArea
            SqlCmd.Parameters.Add("@PageArea", SqlDbType.VarChar, 50).Value = _PageArea
            SqlCmd.Parameters.Add("@TypeArea", SqlDbType.VarChar, 50).Value = "Accessing PageArea"
            SqlCmd.Parameters.Add("@DescriptionArea", SqlDbType.VarChar, -1).Value = _DescriptionArea
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailAccess_Insert @PageArea,@TypeArea,@PIC,@PICDateArea, @DescriptionArea"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CreateActionTrailArea(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PageArea", SqlDbType.VarChar, 50).Value = _PageArea
            SqlCmd.Parameters.Add("@TypeArea", SqlDbType.VarChar, 50).Value = _TypeArea
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByArea
            SqlCmd.Parameters.Add("@PICDateArea", SqlDbType.DateTime).Value = _PICDateArea
            SqlCmd.Parameters.Add("@DescriptionArea", SqlDbType.VarChar, -1).Value = _DescriptionArea
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailTransaction_Insert @PageArea, @TypeArea, @PIC, @PICDateArea, @DescriptionArea"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CreateAccessTrailRack(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByRack
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateRack
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageRack
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailAccess_Insert @Page,@Type,@PIC,@PICDate, @Description"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CreateActionTrailRack(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageRack
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeRack
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByRack
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateRack
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailTransaction_Insert @Page, @Type, @PIC, @PICDate, @Description"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CreateAccessTrailCategorySupportingMaterial(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBySupportingMaterialCategory
            SqlCmd.Parameters.Add("@PICDateCategorySupportingMaterial", SqlDbType.DateTime).Value = _PICDateSupportingMaterialCategory
            SqlCmd.Parameters.Add("@PageCategorySupportingMaterial", SqlDbType.VarChar, 50).Value = _PageSupportingMaterialCategory
            SqlCmd.Parameters.Add("@TypeCategorySupportingMaterial", SqlDbType.VarChar, 50).Value = "Accessing PageCategorySupportingMaterial"
            SqlCmd.Parameters.Add("@DescriptionCategorySupportingMaterial", SqlDbType.VarChar, -1).Value = _DescriptionSupportingMaterialCategory
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailAccess_Insert @PageCategorySupportingMaterial,@TypeCategorySupportingMaterial,@PIC,@PICDateCategorySupportingMaterial, @DescriptionCategorySupportingMaterial"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CreateActionTrailCategorySupportingMaterial(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PageCategorySupportingMaterial", SqlDbType.VarChar, 50).Value = _PageSupportingMaterialCategory
            SqlCmd.Parameters.Add("@TypeCategorySupportingMaterial", SqlDbType.VarChar, 50).Value = _TypeSupportingMaterialCategory
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBySupportingMaterialCategory
            SqlCmd.Parameters.Add("@PICDateCategorySupportingMaterial", SqlDbType.DateTime).Value = _PICDateSupportingMaterialCategory
            SqlCmd.Parameters.Add("@DescriptionCategorySupportingMaterial", SqlDbType.VarChar, -1).Value = _DescriptionSupportingMaterialCategory
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailTransaction_Insert @PageCategorySupportingMaterial, @TypeCategorySupportingMaterial, @PIC, @PICDateCategorySupportingMaterial, @DescriptionCategorySupportingMaterial"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CreateAccessTrailSubCategorySupportingMaterial(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBySupportingMaterialSubCategory
            SqlCmd.Parameters.Add("@PICDateSubCategorySupportingMaterial", SqlDbType.DateTime).Value = _PICDateSupportingMaterialSubCategory
            SqlCmd.Parameters.Add("@PageSubCategorySupportingMaterial", SqlDbType.VarChar, 50).Value = _PageSupportingMaterialSubCategory
            SqlCmd.Parameters.Add("@TypeSubCategorySupportingMaterial", SqlDbType.VarChar, 50).Value = "Accessing PageSubCategorySupportingMaterial"
            SqlCmd.Parameters.Add("@DescriptionSubCategorySupportingMaterial", SqlDbType.VarChar, -1).Value = _DescriptionSupportingMaterialSubCategory
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailAccess_Insert @PageSubCategorySupportingMaterial,@TypeSubCategorySupportingMaterial,@PIC,@PICDateSubCategorySupportingMaterial, @DescriptionSubCategorySupportingMaterial"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CreateActionTrailSubCategorySupportingMaterial(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PageCategorySupportingMaterial", SqlDbType.VarChar, 50).Value = _PageSupportingMaterialSubCategory
            SqlCmd.Parameters.Add("@TypeCategorySupportingMaterial", SqlDbType.VarChar, 50).Value = _TypeSupportingMaterialSubCategory
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBySupportingMaterialSubCategory
            SqlCmd.Parameters.Add("@PICDateCategorySupportingMaterial", SqlDbType.DateTime).Value = _PICDateSupportingMaterialSubCategory
            SqlCmd.Parameters.Add("@DescriptionCategorySupportingMaterial", SqlDbType.VarChar, -1).Value = _DescriptionSupportingMaterialSubCategory
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailTransaction_Insert @PageCategorySupportingMaterial, @TypeCategorySupportingMaterial, @PIC, @PICDateCategorySupportingMaterial, @DescriptionCategorySupportingMaterial"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CreateAccessTrailSubCategoryRawMaterial(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByRawMaterialSubCategory
            SqlCmd.Parameters.Add("@PICDateSubCategoryRawMaterial", SqlDbType.DateTime).Value = _PICDateRawMaterialSubCategory
            SqlCmd.Parameters.Add("@PageSubCategoryRawMaterial", SqlDbType.VarChar, 50).Value = _PageRawMaterialSubCategory
            SqlCmd.Parameters.Add("@TypeSubCategoryRawMaterial", SqlDbType.VarChar, 50).Value = "Accessing PageSubCategoryRawMaterial"
            SqlCmd.Parameters.Add("@DescriptionSubCategoryRawMaterial", SqlDbType.VarChar, -1).Value = _DescriptionRawMaterialSubCategory
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailAccess_Insert @PageSubCategoryRawMaterial,@TypeSubCategoryRawMaterial,@PIC,@PICDateSubCategoryRawMaterial, @DescriptionSubCategoryRawMaterial"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CreateActionTrailSubCategoryFinishedGood(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PageCategoryFinishedGood", SqlDbType.VarChar, 50).Value = _PageFinishedGoodSubCategory
            SqlCmd.Parameters.Add("@TypeCategoryFinishedGood", SqlDbType.VarChar, 50).Value = _TypeFinishedGoodSubCategory
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByFinishedGoodSubCategory
            SqlCmd.Parameters.Add("@PICDateCategoryFinishedGood", SqlDbType.DateTime).Value = _PICDateFinishedGoodSubCategory
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionFinishedGoodSubCategory
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailTransaction_Insert @PageCategoryFinishedGood, @TypeCategoryFinishedGood, @PIC, @PICDateCategoryFinishedGood, @Description"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CreateActionTrailSubCategoryRawMaterial(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PageCategoryRawMaterial", SqlDbType.VarChar, 50).Value = _PageRawMaterialSubCategory
            SqlCmd.Parameters.Add("@TypeCategoryRawMaterial", SqlDbType.VarChar, 50).Value = _TypeRawMaterialSubCategory
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByRawMaterialSubCategory
            SqlCmd.Parameters.Add("@PICDateCategoryRawMaterial", SqlDbType.DateTime).Value = _PICDateRawMaterialSubCategory
            SqlCmd.Parameters.Add("@DescriptionCategoryRawMaterial", SqlDbType.VarChar, -1).Value = _DescriptionRawMaterialSubCategory
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailTransaction_Insert @PageCategoryRawMaterial, @TypeCategoryRawMaterial, @PIC, @PICDateCategoryRawMaterial, @DescriptionCategoryRawMaterial"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CreateAccessTrailSubCategoryFinishedGood(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByFinishedGoodSubCategory
            SqlCmd.Parameters.Add("@PICDateSubCategoryFinishedGood", SqlDbType.DateTime).Value = _PICDateFinishedGoodSubCategory
            SqlCmd.Parameters.Add("@PageSubCategoryFinishedGood", SqlDbType.VarChar, 50).Value = _PageFinishedGoodSubCategory
            SqlCmd.Parameters.Add("@TypeSubCategoryFinishedGood", SqlDbType.VarChar, 50).Value = "Accessing PageSubCategoryFinishedGood"
            SqlCmd.Parameters.Add("@DescriptionSubCategoryFinishedGood", SqlDbType.VarChar, -1).Value = _DescriptionFinishedGoodSubCategory
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailAccess_Insert @PageSubCategoryFinishedGood,@TypeSubCategoryFinishedGood,@PIC,@PICDateSubCategoryFinishedGood, @DescriptionSubCategoryFinishedGood"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CreateAccessTrailBrand(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByBrand
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateBrand
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageBrand
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionBrand
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailAccess_Insert @Page,@Type,@PIC,@PICDate, @Description"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CreateActionTrailBrand(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageBrand
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeBrand
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByBrand
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateBrand
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionBrand
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailTransaction_Insert @Page, @Type, @PIC, @PICDate, @Description"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    'Machine'
    Public Function CreateAccessTrailMachine(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByMachine
            SqlCmd.Parameters.Add("@PICDate ", SqlDbType.DateTime).Value = _PICDateMachine
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageMachine
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionMachine
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailAccess_Insert @Page,@Type,@PIC,@PICDate, @Description"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CreateActionTrailMachine(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageMachine
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeMachine
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByMachine
            SqlCmd.Parameters.Add("@PICDate ", SqlDbType.DateTime).Value = _PICDateMachine
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionMachine
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailTransaction_Insert @Page, @Type, @PIC, @PICDate, @Description"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
#End Region

#Region "insert"
    'Tooling'
    Public Function CreateTooling(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim Sqldr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@ToolingCode", SqlDbType.VarChar, 20).Value = _ToolingCode
            SqlCmd.Parameters.Add("@ToolingName", SqlDbType.VarChar, 50).Value = _ToolingName
            SqlCmd.Parameters.Add("@ToolingMaleFemale", SqlDbType.VarChar, 50).Value = _ToolingMaleFemale
            SqlCmd.Parameters.Add("@ToolingDate", SqlDbType.Date).Value = _ToolingDate
            SqlCmd.Parameters.Add("@ToolingType", SqlDbType.VarChar, 50).Value = _ToolingType
            SqlCmd.Parameters.Add("@Cavity", SqlDbType.Int).Value = _Cavity
            SqlCmd.Parameters.Add("@Category", SqlDbType.VarChar, 50).Value = _Category
            SqlCmd.Parameters.Add("@Item", SqlDbType.BigInt).Value = Fk_MsItemTooling
            SqlCmd.Parameters.Add("@Customer", SqlDbType.BigInt).Value = _Fk_MsCustomerTooling
            SqlCmd.Parameters.Add("@StartDate", SqlDbType.Date).Value = _ToolingStartDate
            SqlCmd.Parameters.Add("@FinishDate", SqlDbType.Date).Value = _ToolingFinishDate
            'SqlCmd.Parameters.Add("@Machine", SqlDbType.BigInt).Value = _Fk_MsMachineTooling
            SqlCmd.Parameters.Add("@DimensionLength", SqlDbType.Decimal).Value = _DimensionLengthTooling
            SqlCmd.Parameters.Add("@DimensionWidth", SqlDbType.Decimal).Value = _DimensionWidthTooling
            SqlCmd.Parameters.Add("@DimensionHeight", SqlDbType.Decimal).Value = _DimensionHeightTooling
            SqlCmd.Parameters.Add("@UomDimension", SqlDbType.BigInt).Value = _Fk_UomDimensionTooling
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByTooling
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ToolingHeader_Insert @ToolingCode,@ToolingName,@ToolingDate,@ToolingMaleFemale,@ToolingType,@Cavity,@Category,@Item,@Customer,@StartDate,@FinishDate,@DimensionLength,@DimensionWidth,@DimensionHeight,@UomDimension,@PIC"
            SqlCmd.Connection = SqlConn
            Sqldr = SqlCmd.ExecuteReader()

            Sqldr.Read()
            _Pk_MsToolingheader = Sqldr("Result").ToString()
            Sqldr.Close()

            For i As Integer = 0 To _dtTooling.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@ToolingHeader", SqlDbType.BigInt).Value = _Pk_MsToolingheader
                SqlCmd.Parameters.Add("@ToolingDetailName", SqlDbType.VarChar, 20).Value = _dtTooling.Rows(i).Item("ToolingDetailName").ToString()
                SqlCmd.Parameters.Add("@Total", SqlDbType.Int).Value = _dtTooling.Rows(i).Item("Total")
                SqlCmd.Parameters.Add("@UomTotal", SqlDbType.BigInt).Value = _dtTooling.Rows(i).Item("Fk_UomTotal")
                SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _dtTooling.Rows(i).Item("Description").ToString()
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "ToolingDetail_Insert @ToolingHeader,@ToolingDetailName,@Total,@UomTotal,@Description"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            'Detail ItemParentFGTooling'

            For i As Integer = 0 To _dtFGTooling.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@Fk_MsToolingHeader", SqlDbType.BigInt).Value = _Pk_MsToolingheader
                SqlCmd.Parameters.Add("@ItemParentCode", SqlDbType.VarChar, 255).Value = _dtFGTooling.Rows(i).Item("ItemParentCode").ToString()
                SqlCmd.Parameters.Add("@ItemParentName", SqlDbType.VarChar, 255).Value = _dtFGTooling.Rows(i).Item("ItemParentName")
                SqlCmd.Parameters.Add("@ItemCategoryName", SqlDbType.VarChar, 255).Value = _dtFGTooling.Rows(i).Item("ItemCategoryName")
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "ToolingFGDetail_Insert @Fk_MsToolingHeader,@ItemParentCode,@ItemParentName,@ItemCategoryName"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    'Chamber'
    Public Function CreateChamber(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim Sqldr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 30).Value = _ChamberCode
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _Chambername
            SqlCmd.Parameters.Add("@DimensionLength", SqlDbType.Decimal).Value = _ChamberLength
            SqlCmd.Parameters.Add("@DimensionWidth", SqlDbType.Decimal).Value = _ChamberWidth
            SqlCmd.Parameters.Add("@DimensionHeight", SqlDbType.Decimal).Value = _ChamberHeight
            SqlCmd.Parameters.Add("@UomDimension", SqlDbType.BigInt).Value = 0
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _DescriptionChamber
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByChamber
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Chamber_Insert @Code,@Name, @DimensionLength,@DimensionWidth,@DimensionHeight,@UomDimension,@Description,@PIC"
            SqlCmd.Connection = SqlConn
            Sqldr = SqlCmd.ExecuteReader()

            Sqldr.Read()
            _PkChamber = Sqldr("Result").ToString()
            Sqldr.Close()

            For i As Integer = 0 To _dtMachine.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@Fk_MsMachine", SqlDbType.BigInt).Value = _PkChamber
                SqlCmd.Parameters.Add("@MachineCode", SqlDbType.VarChar, 50).Value = _dtMachine.Rows(i).Item("MachineCode").ToString()
                SqlCmd.Parameters.Add("@MachineName", SqlDbType.VarChar, 255).Value = _dtMachine.Rows(i).Item("MachineName")
                SqlCmd.Parameters.Add("@MachineLength", SqlDbType.Decimal).Value = _dtMachine.Rows(i).Item("MachineLength")
                SqlCmd.Parameters.Add("@MachineWidth", SqlDbType.Decimal).Value = _dtMachine.Rows(i).Item("MachineWidth")

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "MachineSteamChamberDetail_Insert @Fk_MsMachine,@MachineCode,@MachineName,@MachineLength,@MachineWidth"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next


            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CreateUOM(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 20).Value = _UOMCode
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _UOMName
            'SqlCmd.Parameters.Add("@ConversionValue", SqlDbType.Decimal).Value = _UOMConversionValue
            'SqlCmd.Parameters.Add("@Conversion", SqlDbType.BigInt).Value = _UOMConversion
            SqlCmd.Parameters.Add("@ConversionValue", SqlDbType.Decimal).Value = Convert.ToDecimal("0")
            SqlCmd.Parameters.Add("@Conversion", SqlDbType.BigInt).Value = Convert.ToInt32("0")
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _DescriptionUOM
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByUOM
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UOM_Insert @Code, @Name, @ConversionValue, @Conversion, @Description, @PIC"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CreateUOMConversion(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc

            SqlCmd.Parameters.Clear()
            SqlCmd.Connection = SqlConn
            SqlCmd.CommandText = "Delete from Ms_UoMConversion"
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtUOM.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@UomStart", SqlDbType.VarChar, 20).Value = _dtUOM.Rows(i).Item("Fk_MsUomStart").ToString()
                SqlCmd.Parameters.Add("@Conversion", SqlDbType.Int).Value = _dtUOM.Rows(i).Item("Conversion")
                SqlCmd.Parameters.Add("@UomEnd", SqlDbType.BigInt).Value = _dtUOM.Rows(i).Item("Fk_MsUomEnd")
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "UOMConversion_Insert @UomStart,@Conversion,@UomEnd"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CreateWarehouse(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@WarehouseCode", SqlDbType.VarChar, 20).Value = _WarehouseCode
            SqlCmd.Parameters.Add("@WarehouseName", SqlDbType.VarChar, 50).Value = _Warehousename
            SqlCmd.Parameters.Add("@Plant", SqlDbType.BigInt).Value = _FK_BranchGudang
            SqlCmd.Parameters.Add("@Coa", SqlDbType.BigInt).Value = _FKCoaGudang
            SqlCmd.Parameters.Add("@VolumeLength", SqlDbType.Decimal).Value = _VolumeLengthGudang
            SqlCmd.Parameters.Add("@VolumeWidth", SqlDbType.Decimal).Value = _VolumeWidthGudang
            SqlCmd.Parameters.Add("@VolumeHeight", SqlDbType.Decimal).Value = _VolumeHeightGudang
            SqlCmd.Parameters.Add("@UOMVolume", SqlDbType.BigInt).Value = _Fk_UomVolumeGudang
            SqlCmd.Parameters.Add("@DescriptionGudang", SqlDbType.VarChar, 255).Value = _DescriptionGudang
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByGudang
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Warehouse_Insert @WarehouseCode, @WarehouseName, @Plant, @Coa, @VolumeLength,@VolumeWidth,@VolumeHeight,@UOMVolume, @DescriptionGudang, @PIC" ', @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CreateArea(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@AreaCode", SqlDbType.VarChar, 10).Value = _AreaCode
            SqlCmd.Parameters.Add("@AreaName", SqlDbType.VarChar, 50).Value = _AreaName
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByArea
            SqlCmd.Parameters.Add("@DescriptionArea", SqlDbType.VarChar, 255).Value = _DescriptionArea1
            SqlCmd.Parameters.Add("@Fk_MsWarehouseArea", SqlDbType.BigInt).Value = _Fk_MsWarehouseArea
            SqlCmd.Parameters.Add("@VolumeArea", SqlDbType.Int).Value = _VolumeArea
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Area_Insert @AreaCode, @AreaName,@PIC,@DescriptionArea,@Fk_MsWarehouseArea,@VolumeArea"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CreateRack(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@RackCode", SqlDbType.VarChar, 20).Value = _RackCode
            SqlCmd.Parameters.Add("@RackName", SqlDbType.VarChar, 50).Value = _Rackname
            SqlCmd.Parameters.Add("@Fk_MsWH", SqlDbType.BigInt).Value = _Fk_MsWarehouseArea
            SqlCmd.Parameters.Add("@VolumeLength", SqlDbType.Decimal).Value = _VolumeLengthRack
            SqlCmd.Parameters.Add("@VolumeWidth", SqlDbType.Decimal).Value = _VolumeWidthRack
            SqlCmd.Parameters.Add("@VolumeHeight", SqlDbType.Decimal).Value = _VolumeHeightRack
            SqlCmd.Parameters.Add("@UOMVolume", SqlDbType.BigInt).Value = _Fk_UomVolumeRack
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _DescriptionRack
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByRack
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Rack_Insert @RackCode, @RackName,@Fk_MsWH, @VolumeLength,@VolumeWidth,@VolumeHeight,@UOMVolume,@Description,@PIC"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CreateCategoryFinishedGoods(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FinishedGoodsCode", SqlDbType.VarChar, 10).Value = _FinishedGoodsCategoryCode
            SqlCmd.Parameters.Add("@FinishedGoodsName", SqlDbType.VarChar, -1).Value = _FinishedGoodsCategoryname
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByFinishedGoodsCategory
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 50).Value = _DescriptionFinishedGoodsCategory
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CategoryFinishedGoods_Insert @FinishedGoodsCode,@FinishedGoodsName, @PIC,@Description" ', @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CreateCategoryRawMaterial(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@RawMaterialCode", SqlDbType.VarChar, 10).Value = _RawMaterialCategoryCode
            SqlCmd.Parameters.Add("@RawMaterialName", SqlDbType.VarChar, -1).Value = _RawMaterialCategoryname
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByRawMaterialCategory
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 50).Value = _DescriptionRawMaterialCategory
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CategoryRawMaterial_Insert @RawMaterialCode,@RawMaterialName, @PIC,@Description" ', @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CreateCategorySupportingMaterial(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@SupportingMaterialCode", SqlDbType.VarChar, 10).Value = _SupportingMaterialCategoryCode
            SqlCmd.Parameters.Add("@SupportingMaterialName", SqlDbType.VarChar, -1).Value = _SupportingMaterialCategoryname
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBySupportingMaterialCategory
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 50).Value = _DescriptionSupportingMaterialCategory
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CategorySupportingMaterial_Insert @SupportingMaterialCode,@SupportingMaterialName, @PIC,@Description" ', @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CreateSubCategorySupportingMaterial(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@SupportingMaterialCode", SqlDbType.VarChar, 50).Value = _SupportingMaterialSubCategoryCode
            SqlCmd.Parameters.Add("@SupportingMaterialName", SqlDbType.VarChar, -1).Value = _SupportingMaterialSubCategoryname
            SqlCmd.Parameters.Add("@FkSupportingMaterial", SqlDbType.BigInt).Value = _fksupportingmaterial
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBySupportingMaterialSubCategory
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 50).Value = _DescriptionSupportingMaterialSubCategory
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SubCategorySupportingMaterial_Insert @SupportingMaterialCode,@SupportingMaterialName,@FkSupportingMaterial, @PIC,@Description" ', @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CreateSubCategoryRawMaterial(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@SupportingMaterialCode", SqlDbType.VarChar, 50).Value = _RawMaterialSubCategoryCode
            SqlCmd.Parameters.Add("@SupportingMaterialName", SqlDbType.VarChar, -1).Value = _RawMaterialSubCategoryname
            SqlCmd.Parameters.Add("@FkSupportingMaterial", SqlDbType.BigInt).Value = _fkRawMaterial
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByRawMaterialSubCategory
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 50).Value = _DescriptionRawMaterialSubCategory
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SubCategoryRawMaterial_Insert @SupportingMaterialCode,@SupportingMaterialName,@FkSupportingMaterial, @PIC,@Description" ', @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CreateSubCategoryFinishedGood(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        'Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@SubCategoryFinishedGoodCode", SqlDbType.VarChar, 10).Value = _FinishedGoodSubCategoryCode
            SqlCmd.Parameters.Add("@SubCategoryFinishedGoodName", SqlDbType.VarChar, 50).Value = _FinishedGoodSubCategoryname
            SqlCmd.Parameters.Add("@FkFinishedGood", SqlDbType.BigInt).Value = _fkFinishedGood
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByFinishedGoodSubCategory
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 50).Value = _DescriptionFinishedGoodSubCategory
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SubCategoryFinishedGood_Insert @SubCategoryFinishedGoodCode,@SubCategoryFinishedGoodName,@FkFinishedGood, @PIC,@Description" ', @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CreateBrand(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@BrandCode", SqlDbType.VarChar, 50).Value = _BrandCode
            SqlCmd.Parameters.Add("@BrandName", SqlDbType.VarChar, 50).Value = _BrandName
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _DescriptionBrand
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByBrand
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Brand_Insert @BrandCode,@BrandName,@Description, @PIC"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    'Machine'
    Public Function CreateMachine(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        'Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@MachineCode", SqlDbType.VarChar, 20).Value = _MachineCode
            SqlCmd.Parameters.Add("@Asset", SqlDbType.BigInt).Value = _Fk_TrAssetRegistrationMachine
            SqlCmd.Parameters.Add("@MachineType", SqlDbType.VarChar, 50).Value = _MachineType
            SqlCmd.Parameters.Add("@MachineStatus", SqlDbType.VarChar, 50).Value = _MachineStatus
            SqlCmd.Parameters.Add("@Location", SqlDbType.VarChar, 50).Value = _AreaMachine
            SqlCmd.Parameters.Add("@Department", SqlDbType.BigInt).Value = _Fk_MsDepartmentMachine
            SqlCmd.Parameters.Add("@Chamber", SqlDbType.BigInt).Value = _Fk_MsChamberMachine
            SqlCmd.Parameters.Add("@MachineLength", SqlDbType.Decimal).Value = _MachineLength
            SqlCmd.Parameters.Add("@MachineWidth", SqlDbType.Decimal).Value = _MachineWidth
            SqlCmd.Parameters.Add("@UomDimension", SqlDbType.BigInt).Value = _Fk_UoMMachineDimension
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _MachineDescription
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByMachine
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Machine_Insert @MachineCode,@Asset,@MachineType,@MachineStatus,@Location,@Department,@Chamber,@MachineLength,@MachineWidth,@UomDimension,@Description, @PIC"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
#End Region

#Region "Delete"
    'Moulding'
    Public Function RemoveTooling(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsToolingheader
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByTooling

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ToolingHeader_Delete @Pk, @PIC" ', @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    'Chamber'
    Public Function RemoveChamber(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkChamber
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByChamber

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Chamber_Delete @Pk, @PIC" ', @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RemoveUOM(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkUOM
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByUOM

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UOM_Delete @Pk, @PIC" ', @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RemoveWarehouse(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PKGudang
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByGudang

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Warehouse_Delete @Pk, @PIC" ', @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RemoveArea(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PkArea", SqlDbType.BigInt).Value = _PkArea
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByArea

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Area_Delete @PkArea, @PIC" ', @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RemoveRack(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PkRack", SqlDbType.BigInt).Value = _PkRack
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByRack

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Rack_Delete @PkRack, @PIC" ', @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RemoveCategoryFinishedGoods(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PkCategosyFinishedGoods", SqlDbType.BigInt).Value = _PkFinishedGoodsCategory
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByFinishedGoodsCategory

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CategoryFinishedGoods_Delete @PkCategosyFinishedGoods, @PIC" ', @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RemoveCategoryRawMaterial(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PkCategoryRawMaterial", SqlDbType.BigInt).Value = _PkRawMaterialCategory
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByRawMaterialCategory

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CategoryRawMaterial_Delete @PkCategoryRawMaterial, @PIC" ', @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RemoveCategorySupportingMaterial(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PkCategorySupportingMaterial", SqlDbType.BigInt).Value = _PkSupportingMaterialCategory
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBySupportingMaterialCategory

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CategorySupportingMaterial_Delete @PkCategorySupportingMaterial, @PIC" ', @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RemoveSubCategorySupportingMaterial(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PkCategorySupportingMaterial", SqlDbType.BigInt).Value = _PkSupportingMaterialSubCategory
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBySupportingMaterialSubCategory

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SubCategorySupportingMaterial_Delete @PkCategorySupportingMaterial, @PIC" ', @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RemoveSubCategoryRawMaterial(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PkCategoryRawMaterial", SqlDbType.BigInt).Value = _PkRawMaterialSubCategory
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByRawMaterialSubCategory

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SubCategoryRawMaterial_Delete @PkCategoryRawMaterial, @PIC" ', @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RemoveSubCategoryFinishedGood(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PkCategoryFinishedGood", SqlDbType.BigInt).Value = _PkFinishedGoodSubCategory
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByFinishedGoodSubCategory

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SubCategoryFinishedGood_Delete @PkCategoryFinishedGood, @PIC" ', @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RemoveBrand(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PkBrand", SqlDbType.BigInt).Value = _Pk_MsBrand
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByBrand

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Brand_Delete @PkBrand, @PIC" ', @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    'Machine'
    Public Function RemoveMachine(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsMachine
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByMachine

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Machine_Delete @Pk, @PIC" ', @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
#End Region

#Region "Update"
    'Moulding'
    Public Function EditTooling(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsdata As New DataSet
        Dim Dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@pk", SqlDbType.BigInt).Value = _Pk_MsToolingheader
            'SqlCmd.Parameters.Add("@ItemParentCode", SqlDbType.VarChar, 10).Value = _ItemParentCode
            'SqlCmd.Parameters.Add("@ToolingCode", SqlDbType.VarChar, 20).Value = _ToolingCode
            SqlCmd.Parameters.Add("@ToolingName", SqlDbType.VarChar, 50).Value = _ToolingName
            SqlCmd.Parameters.Add("@ToolingMaleFemale", SqlDbType.VarChar, 50).Value = _ToolingMaleFemale
            SqlCmd.Parameters.Add("@ToolingDate", SqlDbType.Date).Value = _ToolingDate
            SqlCmd.Parameters.Add("@ToolingType", SqlDbType.VarChar, 50).Value = _ToolingType
            SqlCmd.Parameters.Add("@Cavity", SqlDbType.Int).Value = _Cavity
            SqlCmd.Parameters.Add("@Category", SqlDbType.VarChar, 50).Value = _Category
            SqlCmd.Parameters.Add("@Item", SqlDbType.BigInt).Value = Fk_MsItemTooling
            SqlCmd.Parameters.Add("@Customer", SqlDbType.BigInt).Value = _Fk_MsCustomerTooling
            SqlCmd.Parameters.Add("@StartDate", SqlDbType.Date).Value = _ToolingStartDate
            SqlCmd.Parameters.Add("@FinishDate", SqlDbType.Date).Value = _ToolingFinishDate
            'SqlCmd.Parameters.Add("@Machine", SqlDbType.BigInt).Value = _Fk_MsMachineTooling
            SqlCmd.Parameters.Add("@DimensionLength", SqlDbType.Decimal).Value = _DimensionLengthTooling
            SqlCmd.Parameters.Add("@DimensionWidth", SqlDbType.Decimal).Value = _DimensionWidthTooling
            SqlCmd.Parameters.Add("@DimensionHeight", SqlDbType.Decimal).Value = _DimensionHeightTooling
            SqlCmd.Parameters.Add("@UomDimension", SqlDbType.BigInt).Value = _Fk_UomDimensionTooling
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByTooling

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ToolingHeader_Edit @pk,@ToolingName,@ToolingDate,@ToolingType,@Cavity,@Category,@Item,@Customer,@StartDate,@FinishDate,@DimensionLength,@DimensionWidth,@DimensionHeight,@UomDimension,@PIC,@ToolingMaleFemale "
            SqlCmd.Connection = SqlConn
            Dr = SqlCmd.ExecuteReader
            'SqlCmd.ExecuteNonQuery()
            'Dr = SqlCmd.ExecuteReader()

            While Dr.Read
                If Not IsDBNull(Dr("Result")) Then _Pk_MsToolingheader = Dr("Result")
            End While

            Dr.Close()

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsToolingheader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ToolingDetail_Delete @Pk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtTooling.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@ToolingHeader", SqlDbType.BigInt).Value = _Pk_MsToolingheader
                SqlCmd.Parameters.Add("@ToolingDetailName", SqlDbType.VarChar, 20).Value = _dtTooling.Rows(i).Item("ToolingDetailName").ToString()
                SqlCmd.Parameters.Add("@Total", SqlDbType.Int).Value = _dtTooling.Rows(i).Item("Total")
                SqlCmd.Parameters.Add("@UomTotal", SqlDbType.BigInt).Value = _dtTooling.Rows(i).Item("Fk_UomTotal")
                SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _dtTooling.Rows(i).Item("Description").ToString()
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "ToolingDetail_Insert @ToolingHeader,@ToolingDetailName,@Total,@UomTotal,@Description"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsToolingheader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ToolingFGDetail_Delete @Pk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtFGTooling.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@Fk_MsToolingHeader", SqlDbType.BigInt).Value = _Pk_MsToolingheader
                SqlCmd.Parameters.Add("@ItemParentCode", SqlDbType.VarChar, 255).Value = _dtFGTooling.Rows(i).Item("ItemParentCode").ToString()
                SqlCmd.Parameters.Add("@ItemParentName", SqlDbType.VarChar, 255).Value = _dtFGTooling.Rows(i).Item("ItemParentName")
                SqlCmd.Parameters.Add("@ItemCategoryName", SqlDbType.VarChar, 255).Value = _dtFGTooling.Rows(i).Item("ItemCategoryName")
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "ToolingFGDetail_Insert @Fk_MsToolingHeader,@ItemParentCode,@ItemParentName,@ItemCategoryName"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next
            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    'Chamber'
    Public Function EditChamber(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim Dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkChamber
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _Chambername
            SqlCmd.Parameters.Add("@DimensionLength", SqlDbType.Decimal).Value = _ChamberLength
            SqlCmd.Parameters.Add("@DimensionWidth", SqlDbType.Decimal).Value = _ChamberWidth
            SqlCmd.Parameters.Add("@DimensionHeight", SqlDbType.Decimal).Value = _ChamberHeight
            SqlCmd.Parameters.Add("@UomDimension", SqlDbType.BigInt).Value = 0
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByChamber
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _DescriptionChamber
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Chamber_Edit @Pk,@Name, @DimensionLength,@DimensionWidth,@DimensionHeight,@UomDimension,@PIC,@Description"
            SqlCmd.Connection = SqlConn
            Dr = SqlCmd.ExecuteReader

            While Dr.Read
                If Not IsDBNull(Dr("Result")) Then _PkChamber = Dr("Result")
            End While

            Dr.Close()

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkChamber
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MachineSteamChamberDetail_Delete @Pk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()


            For i As Integer = 0 To _dtMachine.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@Fk_MsMachine", SqlDbType.BigInt).Value = _PkChamber
                SqlCmd.Parameters.Add("@MachineCode", SqlDbType.VarChar, 50).Value = _dtMachine.Rows(i).Item("MachineCode").ToString()
                SqlCmd.Parameters.Add("@MachineName", SqlDbType.VarChar, 255).Value = _dtMachine.Rows(i).Item("MachineName")
                SqlCmd.Parameters.Add("@MachineLength", SqlDbType.Decimal).Value = _dtMachine.Rows(i).Item("MachineLength")
                SqlCmd.Parameters.Add("@MachineWidth", SqlDbType.Decimal).Value = _dtMachine.Rows(i).Item("MachineWidth")

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "MachineSteamChamberDetail_Insert @Fk_MsMachine,@MachineCode,@MachineName,@MachineLength,@MachineWidth"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next
            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function EditUOM(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkUOM
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _UOMName
            SqlCmd.Parameters.Add("@ConversionValue", SqlDbType.Decimal).Value = _UOMConversionValue
            SqlCmd.Parameters.Add("@Conversion", SqlDbType.BigInt).Value = _UOMConversion
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _DescriptionUOM
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByUOM
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UOM_Edit @Pk, @Name, @ConversionValue, @Conversion, @Description, @PIC"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function EditWarehouse(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.VarChar, 10).Value = _PKGudang
            SqlCmd.Parameters.Add("@WarehouseName", SqlDbType.VarChar, 50).Value = _Warehousename
            SqlCmd.Parameters.Add("@COA", SqlDbType.BigInt).Value = _FKCoaGudang
            SqlCmd.Parameters.Add("@VolumeLength", SqlDbType.Decimal).Value = _VolumeLengthGudang
            SqlCmd.Parameters.Add("@VolumeWidth", SqlDbType.Decimal).Value = _VolumeWidthGudang
            SqlCmd.Parameters.Add("@VolumeHeight", SqlDbType.Decimal).Value = _VolumeHeightGudang
            SqlCmd.Parameters.Add("@UOMVolume", SqlDbType.BigInt).Value = _Fk_UomVolumeGudang
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _DescriptionGudang
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByGudang
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Warehouse_Edit @Pk,@WarehouseName,@COA, @VolumeLength,@VolumeWidth,@VolumeHeight,@UOMVolume,@Description,@PIC"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function EditArea(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            ' RetrieveAreas(dsdata, strErrorMessage)
            '_PkArea = dsdata.Tables(0).Rows(0).Item("PkArea_MsArea")
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkArea
            SqlCmd.Parameters.Add("@AreaCode", SqlDbType.VarChar, 10).Value = _AreaCode
            SqlCmd.Parameters.Add("@AreaName", SqlDbType.VarChar, 50).Value = _AreaName
            SqlCmd.Parameters.Add("@Fk_MsWarehouseArea", SqlDbType.BigInt).Value = _Fk_MsWarehouseArea
            SqlCmd.Parameters.Add("@DescriptionArea", SqlDbType.VarChar, 255).Value = _DescriptionArea1
            SqlCmd.Parameters.Add("@Volume", SqlDbType.Int).Value = _VolumeArea
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByArea
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Area_Edit @Pk,@AreaCode,@AreaName,@Fk_MsWarehouseArea,@Volume,@DescriptionArea,@PIC"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function EditRack(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsdata As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkRack
            SqlCmd.Parameters.Add("@RackName", SqlDbType.VarChar, 50).Value = _Rackname
            SqlCmd.Parameters.Add("@Warehouse", SqlDbType.BigInt).Value = _Fk_MsWarehouseArea
            SqlCmd.Parameters.Add("@VolumeLength", SqlDbType.Decimal).Value = _VolumeLengthRack
            SqlCmd.Parameters.Add("@VolumeWidth", SqlDbType.Decimal).Value = _VolumeWidthRack
            SqlCmd.Parameters.Add("@VolumeHeight", SqlDbType.Decimal).Value = _VolumeHeightRack
            SqlCmd.Parameters.Add("@UOMVolume", SqlDbType.BigInt).Value = _Fk_UomVolumeRack
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _DescriptionRack
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByRack
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Rack_Edit @Pk,@RackName,@Warehouse, @VolumeLength,@VolumeWidth,@VolumeHeight,@UOMVolume,@Description,@PIC"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function EditCategoryFinishedGoods(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim Dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            ' RetrieveAreas(dsdata, strErrorMessage)
            '_PkArea = dsdata.Tables(0).Rows(0).Item("PkArea_MsArea")
            SqlCmd.Parameters.Add("@PkFinishedGoods", SqlDbType.VarChar, 10).Value = _PkFinishedGoodsCategory
            SqlCmd.Parameters.Add("@FinishedGoodsCode", SqlDbType.VarChar, 10).Value = _FinishedGoodsCategoryCode
            SqlCmd.Parameters.Add("@FinishedGoodsName", SqlDbType.VarChar, 50).Value = _FinishedGoodsCategoryname
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByFinishedGoodsCategory
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 50).Value = _DescriptionFinishedGoodsCategory
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CategoryFinishedGoods_Edit @PkFinishedGoods,@FinishedGoodsCode,@FinishedGoodsName,@PIC,@Description"
            SqlCmd.Connection = SqlConn
            Dr = SqlCmd.ExecuteReader()
            While Dr.Read
                If Not IsDBNull(Dr("Result")) Then _PkFinishedGoodsCategory = Dr("Result")
            End While
            Dr.Close()
            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function EditCategoryRawMaterial(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Dim Dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            ' RetrieveAreas(dsdata, strErrorMessage)
            '_PkArea = dsdata.Tables(0).Rows(0).Item("PkArea_MsArea")
            SqlCmd.Parameters.Add("@PkRawMaterial", SqlDbType.BigInt).Value = _PkRawMaterialCategory
            SqlCmd.Parameters.Add("@RawMaterialCode", SqlDbType.VarChar, 10).Value = _RawMaterialCategoryCode
            SqlCmd.Parameters.Add("@RawMaterialName", SqlDbType.VarChar, 50).Value = _RawMaterialCategoryname
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByRawMaterialCategory
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 50).Value = _DescriptionRawMaterialCategory
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CategoryRawMaterial_Edit @PkRawMaterial,@RawMaterialCode,@RawMaterialName,@PIC,@Description"
            SqlCmd.Connection = SqlConn
            Dr = SqlCmd.ExecuteReader()
            While Dr.Read
                If Not IsDBNull(Dr("Result")) Then _PkRawMaterialCategory = Dr("Result")
            End While
            Dr.Close()
            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function EditCategorySupportingMaterial(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim Dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            ' RetrieveAreas(dsdata, strErrorMessage)
            '_PkArea = dsdata.Tables(0).Rows(0).Item("PkArea_MsArea")
            SqlCmd.Parameters.Add("@PkSupportingMaterial", SqlDbType.BigInt).Value = _PkSupportingMaterialCategory
            SqlCmd.Parameters.Add("@SupportingMaterialCode", SqlDbType.VarChar, 10).Value = _SupportingMaterialCategoryCode
            SqlCmd.Parameters.Add("@SupportingMaterialName", SqlDbType.VarChar, 50).Value = _SupportingMaterialCategoryname
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBySupportingMaterialCategory
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 50).Value = _DescriptionSupportingMaterialCategory
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CategorySupportingMaterial_Edit @PkSupportingMaterial,@SupportingMaterialCode,@SupportingMaterialName,@PIC,@Description"
            SqlCmd.Connection = SqlConn
            Dr = SqlCmd.ExecuteReader()
            While Dr.Read
                If Not IsDBNull(Dr("Result")) Then _PkSupportingMaterialCategory = Dr("Result")
            End While
            Dr.Close()
            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function EditSubCategorySupportingMaterial(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Dim Dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PkSupportingMaterial", SqlDbType.BigInt).Value = _PkSupportingMaterialSubCategory
            SqlCmd.Parameters.Add("@SupportingMaterialCode", SqlDbType.VarChar, 10).Value = _SupportingMaterialSubCategoryCode
            SqlCmd.Parameters.Add("@SupportingMaterialName", SqlDbType.VarChar, 50).Value = _SupportingMaterialSubCategoryname
            SqlCmd.Parameters.Add("@FkSupportingMaterial", SqlDbType.BigInt).Value = _fksupportingmaterial
            SqlCmd.Parameters.Add("@DescriptionSupportingMaterial", SqlDbType.VarChar, 255).Value = _DescriptionSupportingMaterialSubCategory
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICBySupportingMaterialSubCategory
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SubCategorySupportingMaterial_Edit @PkSupportingMaterial,@SupportingMaterialCode,@SupportingMaterialName,@FkSupportingMaterial,@DescriptionSupportingMaterial,@PIC"
            SqlCmd.Connection = SqlConn
            Dr = SqlCmd.ExecuteReader()

            While Dr.Read
                If Not IsDBNull(Dr("Result")) Then _PkSupportingMaterialSubCategory = Dr("Result")
            End While
            Dr.Close()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function EditSubCategoryRawMaterial(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Dim Dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            ' RetrieveAreas(dsdata, strErrorMessage)
            '_PkArea = dsdata.Tables(0).Rows(0).Item("PkArea_MsArea")
            SqlCmd.Parameters.Add("@PkRawMaterial", SqlDbType.BigInt).Value = _PkRawMaterialSubCategory
            SqlCmd.Parameters.Add("@RawMaterialCode", SqlDbType.VarChar, 10).Value = _RawMaterialSubCategoryCode
            SqlCmd.Parameters.Add("@RawMaterialName", SqlDbType.VarChar, 50).Value = _RawMaterialSubCategoryname
            SqlCmd.Parameters.Add("@FkRawMaterial", SqlDbType.BigInt).Value = _fkRawMaterial
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByRawMaterialSubCategory
            SqlCmd.Parameters.Add("@DescriptionSupportingMaterial", SqlDbType.VarChar, 255).Value = _DescriptionRawMaterialSubCategory
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SubCategoryRawMaterial_Edit @PkRawMaterial,@RawMaterialCode,@RawMaterialName,@FkRawMaterial,@DescriptionSupportingMaterial,@PIC"
            SqlCmd.Connection = SqlConn
            Dr = SqlCmd.ExecuteReader()

            While Dr.Read
                If Not IsDBNull(Dr("Result")) Then _PkRawMaterialSubCategory = Dr("Result")
            End While
            Dr.Close()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function EditSubCategoryFinishedGood(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Dim Dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            ' RetrieveAreas(dsdata, strErrorMessage)
            '_PkArea = dsdata.Tables(0).Rows(0).Item("PkArea_MsArea")
            SqlCmd.Parameters.Add("@PkFinishedGood", SqlDbType.BigInt).Value = _PkFinishedGoodSubCategory
            SqlCmd.Parameters.Add("@FinishedGoodCode", SqlDbType.VarChar, 10).Value = _FinishedGoodSubCategoryCode
            SqlCmd.Parameters.Add("@FinishedGoodName", SqlDbType.VarChar, 50).Value = _FinishedGoodSubCategoryname
            SqlCmd.Parameters.Add("@FkFinishedGood", SqlDbType.BigInt).Value = _fkFinishedGood
            SqlCmd.Parameters.Add("@DescriptionSubCategoryFinishedGood", SqlDbType.VarChar, 100).Value = _DescriptionFinishedGoodSubCategory
            SqlCmd.Parameters.Add("@PICSubCategoryFinishedGood", SqlDbType.BigInt).Value = _PICByFinishedGoodSubCategory
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SubCategoryFinishedGood_Edit @PkFinishedGood,@FinishedGoodCode,@FinishedGoodName,@FkFinishedGood,@DescriptionSubCategoryFinishedGood,@PICSubCategoryFinishedGood"
            SqlCmd.Connection = SqlConn
            Dr = SqlCmd.ExecuteReader()

            While Dr.Read
                If Not IsDBNull(Dr("Result")) Then _PkFinishedGoodSubCategory = Dr("Result")
            End While
            Dr.Close()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function EditBrand(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PkBrand", SqlDbType.VarChar, 10).Value = _Pk_MsBrand
            SqlCmd.Parameters.Add("@BrandName", SqlDbType.VarChar, 50).Value = _BrandName
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _DescriptionBrand
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByBrand
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Brand_Edit @PkBrand,@BrandName,@Description,@PIC"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function EditMachine(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsMachine
            SqlCmd.Parameters.Add("@MachineType", SqlDbType.VarChar, 50).Value = _MachineType
            SqlCmd.Parameters.Add("@MachineStatus", SqlDbType.VarChar, 50).Value = _MachineStatus
            SqlCmd.Parameters.Add("@Location", SqlDbType.VarChar, 50).Value = _AreaMachine
            SqlCmd.Parameters.Add("@Department", SqlDbType.BigInt).Value = _Fk_MsDepartmentMachine
            SqlCmd.Parameters.Add("@Chamber", SqlDbType.BigInt).Value = _Fk_MsChamberMachine
            SqlCmd.Parameters.Add("@MachineLength", SqlDbType.Decimal).Value = _MachineLength
            SqlCmd.Parameters.Add("@MachineWidth", SqlDbType.Decimal).Value = _MachineWidth
            SqlCmd.Parameters.Add("@UomDimension", SqlDbType.BigInt).Value = _Fk_UoMMachineDimension
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _MachineDescription
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByMachine
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Machine_Edit @Pk,@MachineType,@MachineStatus,@Location,@Department,@Chamber,@MachineLength,@MachineWidth,@UomDimension,@Description,@PIC"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
#End Region

End Class
