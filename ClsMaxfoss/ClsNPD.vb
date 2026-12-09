Imports System.Data.SqlClient
Imports System.Configuration

Public Class ClsNPD
    Dim _IBSConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString()
    'Application'
    Dim _Pk_MsApplication As Int64
    Dim _ApplicationCode As String
    Dim _ApplicationName As String
    Dim _DescriptionApplication As String
    Dim _PICByApplication As Int64
    Dim _PICDateApplication As DateTime
    Dim _PageApplication As String
    Dim _TypeApplication As String
    Dim _SearchTermApplication As String
    Dim _CurrentPageApplication As Integer
    Dim _ResultApplication As Integer
    Dim _OrderTermApplication As String
    Dim _strSearch1Application As String
    Dim _strSearch2Application As String

    'PackagingType'
    Dim _Pk_MsPackagingType As Int64
    Dim _PackagingTypeCode As String
    Dim _PackagingTypeName As String
    Dim _DescriptionPackagingType As String
    Dim _PICByPackagingType As Int64
    Dim _PICDatePackagingType As DateTime
    Dim _PagePackagingType As String
    Dim _TypePackagingType As String
    Dim _SearchTermPackagingType As String
    Dim _CurrentPagePackagingType As Integer
    Dim _ResultPackagingType As Integer
    Dim _OrderTermPackagingType As String
    Dim _strSearch1PackagingType As String
    Dim _strSearch2PackagingType As String

    'Packaging'
    Dim _Pk_MsPackaging As Int64
    Dim _PackagingCode As String
    Dim _PackagingName As String
    Dim _Fk_MsPackagingType As Int64
    Dim _PackagingTypeNamePop As String
    Dim _MaterialConsumption As String
    Dim _MaterialLength As Decimal
    Dim _MaterialWidth As Decimal
    Dim _MaterialHeight As Decimal
    Dim _Fk_UomMaterialConsumption As Int64
    Dim _UomMaterialConsumption As String
    Dim _UoMName As String
    Dim _PackagingWeight As Integer
    Dim _Fk_UomPackagingWeight As Int64
    Dim _UomPackagingWeight As String
    Dim _Fk_MsColorPackaging As Int64
    Dim _PackagingColor As String
    Dim _Quantity As Integer
    Dim _Fk_UomQuantity As Int64
    Dim _UomQuantity As String
    Dim _ShippingDimension As String
    Dim _ShippingLength As Decimal
    Dim _ShippingWidth As Decimal
    Dim _ShippingHeight As Decimal
    Dim _Fk_UomshippingDimension As Int64
    Dim _UomShippingDimension As String
    Dim _TotalWeight As Integer
    Dim _Fk_UomTotalWeight As Int64
    Dim _UomTotalWeight As String
    Dim _PackagingDescription As String
    Dim _PICByPackaging As Int64
    Dim _PICDatePackaging As DateTime
    Dim _PagePackaging As String
    Dim _TypePackaging As String
    Dim _SearchTermPackaging As String
    Dim _CurrentPagePackaging As Integer
    Dim _ResultPackaging As Integer
    Dim _OrderTermPackaging As String
    Dim _strSearch1Packaging As String
    Dim _strSearch2Packaging As String
    Dim _strSearch3Packaging As String
    Dim _DescriptionPackaging As String

    'item' 
    Dim _Pk_MsItemParent As Int64
    Dim _ItemType As String
    Dim _ItemParentCode As String
    Dim _ItemParentName As String
    Dim _Fk_UomItemParent As Int64
    Dim _UomItemParent As String
    Dim _ItemCategoryName As String
    Dim _Fk_MsitemCategory As Int64
    Dim _PartNumber As String
    Dim _PartName As String
    Dim _Weight As Decimal
    Dim _Fk_UomWeight As Int64
    Dim _UomWeight As String
    Dim _SizeLength As Decimal
    Dim _SizeWidth As Decimal
    Dim _SizeHeight As Decimal
    Dim _Fk_UomSize As Int64
    Dim _UomSize As String
    Dim _Density As Integer
    Dim _Fk_UomDensity As Int64
    Dim _UomDensity As String
    Dim _Fk_MsColorItem As Int64
    Dim _ColorItem As String
    Dim _Volume As Decimal
    Dim _Fk_UomVolume As Int64
    Dim _UomVolume As String
    Dim _Fk_MsPackagingItem As Int64
    Dim _PackagingNameItem As String
    Dim _StatusProject As String
    Dim _FGChildPart As String
    Dim _dtItemChild As DataTable
    Dim _dtItemMaterial As DataTable
    Dim _dtItemPurchasePart As DataTable
    Dim _dtItemProcessCost As DataTable
    Dim _Pk_MsItemChild As Int64
    Dim _ItemChildCode As String
    Dim _ItemChildName As String
    Dim _FGChildWeight As Decimal
    Dim _UOMFGChildWeight As String
    Dim _FGChildDensity As Integer
    Dim _PICByItem As Int64
    Dim _PICDateItem As DateTime
    Dim _PageItem As String
    Dim _TypeItem As String
    Dim _SearchTermItem As String
    Dim _CurrentPageItem As Integer
    Dim _ResultItem As Integer
    Dim _OrderTermItem As String
    Dim _strSearch1Item As String
    Dim _strSearch2Item As String
    Dim _strSearch3Item As String
    Dim _DescriptionItem As String

    'ItemType'
    Dim _Pk_MsItemType As Int64
    Dim _ItemTypeCode As String
    Dim _ItemTypeName As String
    Dim _ItemTypeDescription As String
    Dim _DescriptionItemType As String
    Dim _PICByItemType As Int64
    Dim _PICDateItemType As DateTime
    Dim _PageItemType As String
    Dim _TypeItemType As String
    Dim _SearchTermItemType As String
    Dim _CurrentPageItemType As Integer
    Dim _ResultItemType As Integer
    Dim _OrderTermItemType As String
    Dim _strSearch1ItemType As String
    Dim _strSearch2ItemType As String

    'Bill of Material'
    Dim _Pk_TrBOMHeader As Int64
    Dim _BOMCode As String
    Dim _BOMName As String
    Dim _CycleTimeBOM As Integer
    Dim _BOMDescription As String
    Dim _Pk_TrBOMDetail As Int64
    Dim _Fk_TrBOMHeader As Int64
    Dim _Fk_MsFGCategoryBOM As Int64
    Dim _FGCategoryNameBOM As String
    Dim _PICByBOM As Int64
    Dim _PICDateBOM As DateTime
    Dim _PageBOM As String
    Dim _TypeBOM As String
    Dim _DescriptionBOM As String
    Dim _SearchTermBOM As String
    Dim _CurrentPageBOM As Integer
    Dim _ResultBOM As Integer
    Dim _OrderTermBOM As String
    Dim _strSearch1BOM As String
    Dim _strSearch2BOM As String
    Dim _dtBOMMaterial As DataTable
    Dim _dtBOMPurchasePart As DataTable
    Dim _dtBOMProcessCost As DataTable
    Dim _MaterialCodeBOM As String
    Dim _MaterialNameBOM As String
    Dim _ValueBOM As Decimal
    Dim _Fk_UomValueBOM As Int64
    Dim _UOMValueBOM As String

    'Material
    Dim _Pk_MsMaterial As Int64
    Dim _MaterialCode As String
    Dim _MaterialName As String
    Dim _MaterialGrade As Integer
    Dim _MaterialPrice As Decimal
    Dim _MaterialDescription As String
    Dim _PICByMaterial As Int64
    Dim _PICDateMaterial As DateTime
    Dim _PageMaterial As String
    Dim _TypeMaterial As String
    Dim _DescriptionMaterial As String
    Dim _SearchTermMaterial As String
    Dim _CurrentPageMaterial As Integer
    Dim _ResultMaterial As Integer
    Dim _OrderTermMaterial As String
    Dim _strSearch1Material As String
    Dim _strSearch2Material As String

    'Color
    Dim _Pk_MsColor As Int64
    Dim _ColorCode As String
    Dim _ColorName As String
    Dim _ColorDescription As String
    Dim _PICByColor As Int64
    Dim _PICDateColor As DateTime
    Dim _PageColor As String
    Dim _TypeColor As String
    Dim _DescriptionColor As String
    Dim _SearchTermColor As String
    Dim _CurrentPageColor As Integer
    Dim _ResultColor As Integer
    Dim _OrderTermColor As String
    Dim _strSearch1Color As String
    Dim _strSearch2Color As String

    Dim _MaterialCodePPIC As String
    Dim _MaterialNamePPIC As String
    Dim _DensityPPIC As Integer
    Dim _CycleTimePPIC As Integer


#Region "Property"
    'Application'
    Public Property Pk_MsApplication() As Int64
        Get
            Pk_MsApplication = _Pk_MsApplication
        End Get
        Set(ByVal value As Int64)
            _Pk_MsApplication = value
        End Set
    End Property

    Public Property PageApplication As String
        Get
            PageApplication = _PageApplication
        End Get
        Set(ByVal value As String)
            _PageApplication = value
        End Set
    End Property

    Public Property ApplicationCode() As String
        Get
            ApplicationCode = _ApplicationCode
        End Get
        Set(ByVal value As String)
            _ApplicationCode = value
        End Set
    End Property

    Public Property ApplicationName() As String
        Get
            ApplicationName = _ApplicationName
        End Get
        Set(ByVal value As String)
            _ApplicationName = value
        End Set
    End Property

    Public Property PICByApplication() As Int64
        Get
            PICByApplication = _PICByApplication
        End Get
        Set(ByVal value As Int64)
            _PICByApplication = value
        End Set
    End Property

    Public Property DescriptionApplication() As String
        Get
            DescriptionApplication = _DescriptionApplication
        End Get
        Set(ByVal value As String)
            _DescriptionApplication = value
        End Set
    End Property

    Public Property PICDateApplication() As DateTime
        Get
            PICDateApplication = _PICDateApplication
        End Get
        Set(ByVal value As DateTime)
            _PICDateApplication = value
        End Set
    End Property

    Public Property strSearch1Application() As String
        Get
            strSearch1Application = _strSearch1Application
        End Get
        Set(ByVal value As String)
            _strSearch1Application = value
        End Set
    End Property

    Public Property TypeApplication As String
        Get
            TypeApplication = _TypeApplication
        End Get
        Set(ByVal value As String)
            _TypeApplication = value
        End Set
    End Property

    Public Property strSearch2Application() As String
        Get
            strSearch2Application = _strSearch2Application
        End Get
        Set(ByVal value As String)
            _strSearch2Application = value
        End Set
    End Property

    Public Property SearchTermApplication() As String
        Get
            SearchTermApplication = _SearchTermApplication
        End Get
        Set(ByVal value As String)
            _SearchTermApplication = value
        End Set
    End Property

    Public Property CurrentPageApplication() As Integer
        Get
            CurrentPageApplication = _CurrentPageApplication
        End Get
        Set(ByVal value As Integer)
            _CurrentPageApplication = value
        End Set
    End Property

    Public ReadOnly Property ResultApplication() As Integer
        Get
            ResultApplication = _ResultApplication
        End Get
    End Property

    Public Property OrderTermApplication() As String
        Get
            OrderTermApplication = _OrderTermApplication
        End Get
        Set(ByVal value As String)
            _OrderTermApplication = value
        End Set
    End Property


    'PackagingType'
    Public Property Pk_MsPackagingType() As Int64
        Get
            Pk_MsPackagingType = _Pk_MsPackagingType
        End Get
        Set(ByVal value As Int64)
            _Pk_MsPackagingType = value
        End Set
    End Property

    Public Property PagePackagingType As String
        Get
            PagePackagingType = _PagePackagingType
        End Get
        Set(ByVal value As String)
            _PagePackagingType = value
        End Set
    End Property

    Public Property PackagingTypeCode() As String
        Get
            PackagingTypeCode = _PackagingTypeCode
        End Get
        Set(ByVal value As String)
            _PackagingTypeCode = value
        End Set
    End Property

    Public Property PackagingTypeName() As String
        Get
            PackagingTypeName = _PackagingTypeName
        End Get
        Set(ByVal value As String)
            _PackagingTypeName = value
        End Set
    End Property

    Public Property PICByPackagingType() As Int64
        Get
            PICByPackagingType = _PICByPackagingType
        End Get
        Set(ByVal value As Int64)
            _PICByPackagingType = value
        End Set
    End Property

    Public Property DescriptionPackagingType() As String
        Get
            DescriptionPackagingType = _DescriptionPackagingType
        End Get
        Set(ByVal value As String)
            _DescriptionPackagingType = value
        End Set
    End Property

    Public Property PICDatePackagingType() As DateTime
        Get
            PICDatePackagingType = _PICDatePackagingType
        End Get
        Set(ByVal value As DateTime)
            _PICDatePackagingType = value
        End Set
    End Property

    Public Property strSearch1PackagingType() As String
        Get
            strSearch1PackagingType = _strSearch1PackagingType
        End Get
        Set(ByVal value As String)
            _strSearch1PackagingType = value
        End Set
    End Property

    Public Property TypePackagingType As String
        Get
            TypePackagingType = _TypePackagingType
        End Get
        Set(ByVal value As String)
            _TypePackagingType = value
        End Set
    End Property

    Public Property strSearch2PackagingType() As String
        Get
            strSearch2PackagingType = _strSearch2PackagingType
        End Get
        Set(ByVal value As String)
            _strSearch2PackagingType = value
        End Set
    End Property

    Public Property SearchTermPackagingType() As String
        Get
            SearchTermPackagingType = _SearchTermPackagingType
        End Get
        Set(ByVal value As String)
            _SearchTermPackagingType = value
        End Set
    End Property

    Public Property CurrentPagePackagingType() As Integer
        Get
            CurrentPagePackagingType = _CurrentPagePackagingType
        End Get
        Set(ByVal value As Integer)
            _CurrentPagePackagingType = value
        End Set
    End Property

    Public ReadOnly Property ResultPackagingType() As Integer
        Get
            ResultPackagingType = _ResultPackagingType
        End Get
    End Property

    Public Property OrderTermPackagingType() As String
        Get
            OrderTermPackagingType = _OrderTermPackagingType
        End Get
        Set(ByVal value As String)
            _OrderTermPackagingType = value
        End Set
    End Property


    'Packaging'
    Public Property Pk_MsPackaging() As Int64
        Get
            Pk_MsPackaging = _Pk_MsPackaging
        End Get
        Set(ByVal value As Int64)
            _Pk_MsPackaging = value
        End Set
    End Property

    Public Property PagePackaging As String
        Get
            PagePackaging = _PagePackaging
        End Get
        Set(ByVal value As String)
            _PagePackaging = value
        End Set
    End Property

    Public Property PackagingCode() As String
        Get
            PackagingCode = _PackagingCode
        End Get
        Set(ByVal value As String)
            _PackagingCode = value
        End Set
    End Property

    Public Property PackagingName() As String
        Get
            PackagingName = _PackagingName
        End Get
        Set(ByVal value As String)
            _PackagingName = value
        End Set
    End Property

    Public Property Fk_MsPackagingType() As Int64
        Get
            Fk_MsPackagingType = _Fk_MsPackagingType
        End Get
        Set(ByVal value As Int64)
            _Fk_MsPackagingType = value
        End Set
    End Property

    Public Property PackagingTypeNamePop() As String
        Get
            PackagingTypeNamePop = _PackagingTypeNamePop
        End Get
        Set(ByVal value As String)
            _PackagingTypeNamePop = value
        End Set
    End Property

    Public Property MaterialConsumption() As String
        Get
            MaterialConsumption = _MaterialConsumption
        End Get
        Set(ByVal value As String)
            _MaterialConsumption = value
        End Set
    End Property
    Public Property MaterialLength() As Decimal
        Get
            MaterialLength = _MaterialLength
        End Get
        Set(ByVal value As Decimal)
            _MaterialLength = value
        End Set
    End Property
    Public Property MaterialWidth() As Decimal
        Get
            MaterialWidth = _MaterialWidth
        End Get
        Set(ByVal value As Decimal)
            _MaterialWidth = value
        End Set
    End Property
    Public Property MaterialHeight() As Decimal
        Get
            MaterialHeight = _MaterialHeight
        End Get
        Set(ByVal value As Decimal)
            _MaterialHeight = value
        End Set
    End Property

    Public Property Fk_UomMaterialConsumption() As Int64
        Get
            Fk_UomMaterialConsumption = _Fk_UomMaterialConsumption
        End Get
        Set(ByVal value As Int64)
            _Fk_UomMaterialConsumption = value
        End Set
    End Property
    Public Property UomMaterialConsumption() As String
        Get
            UomMaterialConsumption = _UomMaterialConsumption
        End Get
        Set(ByVal value As String)
            _UomMaterialConsumption = value
        End Set
    End Property

    Public Property UoMName() As String
        Get
            UoMName = _UoMName
        End Get
        Set(ByVal value As String)
            _UoMName = value
        End Set
    End Property

    Public Property PackagingWeight() As Integer
        Get
            PackagingWeight = _PackagingWeight
        End Get
        Set(ByVal value As Integer)
            _PackagingWeight = value
        End Set
    End Property

    Public Property Fk_UomPackagingWeight() As Int64
        Get
            Fk_UomPackagingWeight = _Fk_UomPackagingWeight
        End Get
        Set(ByVal value As Int64)
            _Fk_UomPackagingWeight = value
        End Set
    End Property
    Public Property UomPackagingWeight() As String
        Get
            UomPackagingWeight = _UomPackagingWeight
        End Get
        Set(ByVal value As String)
            _UomPackagingWeight = value
        End Set
    End Property
    Public Property Fk_MsColorPackaging As Int64
        Get
            Fk_MsColorPackaging = _Fk_MsColorPackaging
        End Get
        Set(ByVal value As Int64)
            _Fk_MsColorPackaging = value
        End Set
    End Property
    Public Property PackagingColor() As String
        Get
            PackagingColor = _PackagingColor
        End Get
        Set(ByVal value As String)
            _PackagingColor = value
        End Set
    End Property

    Public Property Quantity() As Integer
        Get
            Quantity = _Quantity
        End Get
        Set(ByVal value As Integer)
            _Quantity = value
        End Set
    End Property
    Public Property Fk_UomQuantity() As Int64
        Get
            Fk_UomQuantity = _Fk_UomQuantity
        End Get
        Set(ByVal value As Int64)
            _Fk_UomQuantity = value
        End Set
    End Property
    Public Property UomQuantity() As String
        Get
            UomQuantity = _UomQuantity
        End Get
        Set(ByVal value As String)
            _UomQuantity = value
        End Set
    End Property

    Public Property ShippingDimension() As String
        Get
            ShippingDimension = _ShippingDimension
        End Get
        Set(ByVal value As String)
            _ShippingDimension = value
        End Set
    End Property
    Public Property ShippingLength() As Decimal
        Get
            ShippingLength = _ShippingLength
        End Get
        Set(ByVal value As Decimal)
            _ShippingLength = value
        End Set
    End Property
    Public Property ShippingWidth() As Decimal
        Get
            ShippingWidth = _ShippingWidth
        End Get
        Set(ByVal value As Decimal)
            _ShippingWidth = value
        End Set
    End Property
    Public Property ShippingHeight() As Decimal
        Get
            ShippingHeight = _ShippingHeight
        End Get
        Set(ByVal value As Decimal)
            _ShippingHeight = value
        End Set
    End Property
    Public Property Fk_UomShippingDimension() As Int64
        Get
            Fk_UomShippingDimension = _Fk_UomshippingDimension
        End Get
        Set(ByVal value As Int64)
            _Fk_UomshippingDimension = value
        End Set
    End Property
    Public Property UomShippingDimension() As String
        Get
            UomShippingDimension = _UomShippingDimension
        End Get
        Set(ByVal value As String)
            _UomShippingDimension = value
        End Set
    End Property

    Public Property TotalWeight() As Integer
        Get
            TotalWeight = _TotalWeight
        End Get
        Set(ByVal value As Integer)
            _TotalWeight = value
        End Set
    End Property
    Public Property Fk_UomTotalWeight() As Int64
        Get
            Fk_UomTotalWeight = _Fk_UomTotalWeight
        End Get
        Set(ByVal value As Int64)
            _Fk_UomTotalWeight = value
        End Set
    End Property
    Public Property UomTotalWeight() As String
        Get
            UomTotalWeight = _UomTotalWeight
        End Get
        Set(ByVal value As String)
            _UomTotalWeight = value
        End Set
    End Property
    Public Property PackagingDescription() As String
        Get
            PackagingDescription = _PackagingDescription
        End Get
        Set(ByVal value As String)
            _PackagingDescription = value
        End Set
    End Property

    Public Property PICByPackaging() As Int64
        Get
            PICByPackaging = _PICByPackaging
        End Get
        Set(ByVal value As Int64)
            _PICByPackaging = value
        End Set
    End Property

    Public Property PICDatePackaging() As DateTime
        Get
            PICDatePackaging = _PICDatePackaging
        End Get
        Set(ByVal value As DateTime)
            _PICDatePackaging = value
        End Set
    End Property

    Public Property strSearch1Packaging() As String
        Get
            strSearch1Packaging = _strSearch1Packaging
        End Get
        Set(ByVal value As String)
            _strSearch1Packaging = value
        End Set
    End Property

    Public Property TypePackaging As String
        Get
            TypePackaging = _TypePackaging
        End Get
        Set(ByVal value As String)
            _TypePackaging = value
        End Set
    End Property

    Public Property strSearch2Packaging() As String
        Get
            strSearch2Packaging = _strSearch2Packaging
        End Get
        Set(ByVal value As String)
            _strSearch2Packaging = value
        End Set
    End Property
    Public Property strSearch3Packaging() As String
        Get
            strSearch3Packaging = _strSearch3Packaging
        End Get
        Set(ByVal value As String)
            _strSearch3Packaging = value
        End Set
    End Property

    Public Property SearchTermPackaging() As String
        Get
            SearchTermPackaging = _SearchTermPackaging
        End Get
        Set(ByVal value As String)
            _SearchTermPackaging = value
        End Set
    End Property

    Public Property CurrentPagePackaging() As Integer
        Get
            CurrentPagePackaging = _CurrentPagePackaging
        End Get
        Set(ByVal value As Integer)
            _CurrentPagePackaging = value
        End Set
    End Property
    Public ReadOnly Property ResultPackaging() As Integer
        Get
            ResultPackaging = _ResultPackaging
        End Get
    End Property

    Public Property OrderTermPackaging() As String
        Get
            OrderTermPackaging = _OrderTermPackaging
        End Get
        Set(ByVal value As String)
            _OrderTermPackaging = value
        End Set
    End Property
    Public Property DescriptionPackaging() As String
        Get
            DescriptionPackaging = _DescriptionPackaging
        End Get
        Set(ByVal value As String)
            _DescriptionPackaging = value
        End Set
    End Property

    'Item Type'
    Public Property Pk_MsItemType() As Int64
        Get
            Pk_MsItemType = _Pk_MsItemType
        End Get
        Set(ByVal value As Int64)
            _Pk_MsItemType = value
        End Set
    End Property

    Public Property PageItemType As String
        Get
            PageItemType = _PageItemType
        End Get
        Set(ByVal value As String)
            _PageItemType = value
        End Set
    End Property

    Public Property ItemTypeCode() As String
        Get
            ItemTypeCode = _ItemTypeCode
        End Get
        Set(ByVal value As String)
            _ItemTypeCode = value
        End Set
    End Property

    Public Property ItemTypeName() As String
        Get
            ItemTypeName = _ItemTypeName
        End Get
        Set(ByVal value As String)
            _ItemTypeName = value
        End Set
    End Property
    Public Property ItemTypeDescription() As String
        Get
            ItemTypeDescription = _ItemTypeDescription
        End Get
        Set(ByVal value As String)
            _ItemTypeDescription = value
        End Set
    End Property

    Public Property PICByItemType() As Int64
        Get
            PICByItemType = _PICByItemType
        End Get
        Set(ByVal value As Int64)
            _PICByItemType = value
        End Set
    End Property

    Public Property DescriptionItemType() As String
        Get
            DescriptionItemType = _DescriptionItemType
        End Get
        Set(ByVal value As String)
            _DescriptionItemType = value
        End Set
    End Property

    Public Property PICDateItemType() As DateTime
        Get
            PICDateItemType = _PICDateItemType
        End Get
        Set(ByVal value As DateTime)
            _PICDateItemType = value
        End Set
    End Property

    Public Property strSearch1ItemType() As String
        Get
            strSearch1ItemType = _strSearch1ItemType
        End Get
        Set(ByVal value As String)
            _strSearch1ItemType = value
        End Set
    End Property

    Public Property TypeItemType As String
        Get
            TypeItemType = _TypeItemType
        End Get
        Set(ByVal value As String)
            _TypeItemType = value
        End Set
    End Property

    Public Property strSearch2ItemType() As String
        Get
            strSearch2ItemType = _strSearch2ItemType
        End Get
        Set(ByVal value As String)
            _strSearch2ItemType = value
        End Set
    End Property

    Public Property SearchTermItemType() As String
        Get
            SearchTermItemType = _SearchTermItemType
        End Get
        Set(ByVal value As String)
            _SearchTermItemType = value
        End Set
    End Property

    Public Property CurrentPageItemType() As Integer
        Get
            CurrentPageItemType = _CurrentPageItemType
        End Get
        Set(ByVal value As Integer)
            _CurrentPageItemType = value
        End Set
    End Property

    Public ReadOnly Property ResultItemType() As Integer
        Get
            ResultItemType = _ResultItemType
        End Get
    End Property

    Public Property OrderTermItemType() As String
        Get
            OrderTermItemType = _OrderTermItemType
        End Get
        Set(ByVal value As String)
            _OrderTermItemType = value
        End Set
    End Property

    'Item'
    Public Property Pk_MsItemParent() As Int64
        Get
            Pk_MsItemParent = _Pk_MsItemParent
        End Get
        Set(ByVal value As Int64)
            _Pk_MsItemParent = value
        End Set
    End Property
    Public Property ItemType As String
        Get
            ItemType = _ItemType
        End Get
        Set(ByVal value As String)
            _ItemType = value
        End Set
    End Property
    Public Property Fk_UomItemParent As Int64
        Get
            Fk_UomItemParent = _Fk_UomItemParent
        End Get
        Set(ByVal value As Int64)
            _Fk_UomItemParent = value
        End Set
    End Property
    Public Property UomItemParent As String
        Get
            UomItemParent = _UomItemParent
        End Get
        Set(ByVal value As String)
            _UomItemParent = value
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
    Public Property Fk_MsItemCategory As Int64
        Get
            Fk_MsItemCategory = _Fk_MsitemCategory
        End Get
        Set(ByVal value As Int64)
            _Fk_MsitemCategory = value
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

    Public Property PartNumber As String
        Get
            PartNumber = _PartNumber
        End Get
        Set(ByVal value As String)
            _PartNumber = value
        End Set
    End Property

    Public Property PartName As String
        Get
            PartNumber = _PartName
        End Get
        Set(ByVal value As String)
            _PartName = value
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
    Public Property Weight As Decimal
        Get
            Weight = _Weight
        End Get
        Set(ByVal value As Decimal)
            _Weight = value
        End Set
    End Property
    Public Property Fk_UomWeight As Int64
        Get
            Fk_UomWeight = _Fk_UomWeight
        End Get
        Set(ByVal value As Int64)
            _Fk_UomWeight = value
        End Set
    End Property
    Public Property UomWeight As String
        Get
            UomWeight = _UomWeight
        End Get
        Set(ByVal value As String)
            _UomWeight = value
        End Set
    End Property
    Public Property SizeLength As Decimal
        Get
            SizeLength = _SizeLength
        End Get
        Set(ByVal value As Decimal)
            _SizeLength = value
        End Set
    End Property
    Public Property SizeWidth As Decimal
        Get
            SizeWidth = _SizeWidth
        End Get
        Set(ByVal value As Decimal)
            _SizeWidth = value
        End Set
    End Property
    Public Property SizeHeight As Decimal
        Get
            SizeHeight = _SizeHeight
        End Get
        Set(ByVal value As Decimal)
            _SizeHeight = value
        End Set
    End Property
    Public Property Fk_UomSize As Int64
        Get
            Fk_UomSize = _Fk_UomSize
        End Get
        Set(ByVal value As Int64)
            _Fk_UomSize = value
        End Set
    End Property
    Public Property UomSize As String
        Get
            UomSize = _UomSize
        End Get
        Set(ByVal value As String)
            _UomSize = value
        End Set
    End Property
    Public Property Density As Integer
        Get
            Density = _Density
        End Get
        Set(ByVal value As Integer)
            _Density = value
        End Set
    End Property
    Public Property Fk_UomDensity As Int64
        Get
            Fk_UomDensity = _Fk_UomDensity
        End Get
        Set(ByVal value As Int64)
            _Fk_UomDensity = value
        End Set
    End Property
    Public Property UomDensity As String
        Get
            UomDensity = _UomDensity
        End Get
        Set(ByVal value As String)
            _UomDensity = value
        End Set
    End Property
    Public Property Fk_MsColorItem As String
        Get
            Fk_MsColorItem = _Fk_MsColorItem
        End Get
        Set(ByVal value As String)
            _Fk_MsColorItem = value
        End Set
    End Property
    Public Property ColorItem As String
        Get
            ColorItem = _ColorItem
        End Get
        Set(ByVal value As String)
            _ColorItem = value
        End Set
    End Property
    Public Property Volume As Decimal
        Get
            Volume = _Volume
        End Get
        Set(ByVal value As Decimal)
            _Volume = value
        End Set
    End Property
    Public Property Fk_UomVolume As Int64
        Get
            Fk_UomVolume = _Fk_UomVolume
        End Get
        Set(ByVal value As Int64)
            _Fk_UomVolume = value
        End Set
    End Property
    Public Property UomVolume As String
        Get
            UomVolume = _UomVolume
        End Get
        Set(ByVal value As String)
            _UomVolume = value
        End Set
    End Property
    Public Property Fk_MsPackagingItem As Int64
        Get
            Fk_MsPackagingItem = _Fk_MsPackagingItem
        End Get
        Set(ByVal value As Int64)
            _Fk_MsPackagingItem = value
        End Set
    End Property
    Public Property PackagingNameItem() As String
        Get
            PackagingNameItem = _PackagingNameItem
        End Get
        Set(ByVal value As String)
            _PackagingNameItem = value
        End Set
    End Property
    Public Property StatusProject() As String
        Get
            StatusProject = _StatusProject
        End Get
        Set(ByVal value As String)
            _StatusProject = value
        End Set
    End Property
    Public Property FGChildPart() As String
        Get
            FGChildPart = _FGChildPart
        End Get
        Set(ByVal value As String)
            _FGChildPart = value
        End Set
    End Property
    Public Property dtItemChild As DataTable
        Get
            dtItemChild = _dtItemChild
        End Get
        Set(ByVal value As DataTable)
            _dtItemChild = value
        End Set
    End Property
    Public Property dtItemMaterial As DataTable
        Get
            dtItemMaterial = _dtItemMaterial
        End Get
        Set(ByVal value As DataTable)
            _dtItemMaterial = value
        End Set
    End Property
    Public Property dtItemPurchasePart As DataTable
        Get
            dtItemPurchasePart = _dtItemPurchasePart
        End Get
        Set(ByVal value As DataTable)
            _dtItemPurchasePart = value
        End Set
    End Property
    Public Property dtItemProcessCost As DataTable
        Get
            dtItemProcessCost = _dtItemProcessCost
        End Get
        Set(ByVal value As DataTable)
            _dtItemProcessCost = value
        End Set
    End Property

    Public Property PICByItem() As Int64
        Get
            PICByItem = _PICByItem
        End Get
        Set(ByVal value As Int64)
            _PICByItem = value
        End Set
    End Property
    Public Property PICDateItem() As DateTime
        Get
            PICDateItem = _PICDateItem
        End Get
        Set(ByVal value As DateTime)
            _PICDateItem = value
        End Set
    End Property
    Public Property PageItem As String
        Get
            PageItem = _PageItem
        End Get
        Set(ByVal value As String)
            _PageItem = value
        End Set
    End Property

    Public Property strSearch1Item() As String
        Get
            strSearch1Item = _strSearch1Item
        End Get
        Set(ByVal value As String)
            _strSearch1Item = value
        End Set
    End Property

    Public Property TypeItem As String
        Get
            TypeItem = _TypeItem
        End Get
        Set(ByVal value As String)
            _TypeItem = value
        End Set
    End Property

    Public Property strSearch2Item() As String
        Get
            strSearch2Item = _strSearch2Item
        End Get
        Set(ByVal value As String)
            _strSearch2Item = value
        End Set
    End Property
    Public Property strSearch3Item() As String
        Get
            strSearch3Item = _strSearch3Item
        End Get
        Set(ByVal value As String)
            _strSearch3Item = value
        End Set
    End Property
    Public Property SearchTermItem() As String
        Get
            SearchTermItem = _SearchTermItem
        End Get
        Set(ByVal value As String)
            _SearchTermItem = value
        End Set
    End Property

    Public Property CurrentPageItem() As Integer
        Get
            CurrentPageItem = _CurrentPageItem
        End Get
        Set(ByVal value As Integer)
            _CurrentPageItem = value
        End Set
    End Property

    Public ReadOnly Property ResultItem() As Integer
        Get
            ResultItem = _ResultItem
        End Get
    End Property

    Public Property OrderTermItem() As String
        Get
            OrderTermItem = _OrderTermItem
        End Get
        Set(ByVal value As String)
            _OrderTermItem = value
        End Set
    End Property
    Public Property DescriptionItem As String
        Get
            DescriptionItem = _DescriptionItem
        End Get
        Set(ByVal value As String)
            _DescriptionItem = value
        End Set
    End Property

    'Bill of Material'
    Public Property Pk_TrBOMHeader As Int64
        Get
            Pk_TrBOMHeader = _Pk_TrBOMHeader
        End Get
        Set(ByVal value As Int64)
            _Pk_TrBOMHeader = value
        End Set
    End Property
    Public Property BOMCode() As String
        Get
            BOMCode = _BOMCode
        End Get
        Set(ByVal value As String)
            _BOMCode = value
        End Set
    End Property
    Public Property BOMName() As String
        Get
            BOMName = _BOMName
        End Get
        Set(ByVal value As String)
            _BOMName = value
        End Set
    End Property
    Public Property CycleTimeBOM() As String
        Get
            CycleTimeBOM = _CycleTimeBOM
        End Get
        Set(ByVal value As String)
            _CycleTimeBOM = value
        End Set
    End Property
    Public Property BOMDescription() As String
        Get
            BOMDescription = _BOMDescription
        End Get
        Set(ByVal value As String)
            _BOMDescription = value
        End Set
    End Property
    Public Property DescriptionBOM() As String
        Get
            DescriptionBOM = _DescriptionBOM
        End Get
        Set(ByVal value As String)
            _DescriptionBOM = value
        End Set
    End Property
    Public Property Pk_TrBOMDetail As Int64
        Get
            Pk_TrBOMDetail = _Pk_TrBOMDetail
        End Get
        Set(ByVal value As Int64)
            _Pk_TrBOMDetail = value
        End Set
    End Property
    Public Property Fk_TrBOMHeader As Int64
        Get
            Fk_TrBOMHeader = _Fk_TrBOMHeader
        End Get
        Set(ByVal value As Int64)
            _Fk_TrBOMHeader = value
        End Set
    End Property
    Public Property Fk_MsFGCategoryBOM As Int64
        Get
            Fk_MsFGCategoryBOM = _Fk_MsFGCategoryBOM
        End Get
        Set(ByVal value As Int64)
            _Fk_MsFGCategoryBOM = value
        End Set
    End Property
    Public Property FGCategoryNameBOM() As String
        Get
            FGCategoryNameBOM = _FGCategoryNameBOM
        End Get
        Set(ByVal value As String)
            _FGCategoryNameBOM = value
        End Set
    End Property
    Public Property PICByBOM As Int64
        Get
            PICByBOM = _PICByBOM
        End Get
        Set(ByVal value As Int64)
            _PICByBOM = value
        End Set
    End Property
    Public Property PICDateBOM As DateTime
        Get
            PICDateBOM = _PICDateBOM
        End Get
        Set(ByVal value As DateTime)
            _PICDateBOM = value
        End Set
    End Property
    Public Property PageBOM As String
        Get
            PageBOM = _PageBOM
        End Get
        Set(ByVal value As String)
            _PageBOM = value
        End Set
    End Property
    Public Property TypeBOM As String
        Get
            TypeBOM = _TypeBOM
        End Get
        Set(ByVal value As String)
            _TypeBOM = value
        End Set
    End Property
    Public Property SearchTermBOM As String
        Get
            SearchTermBOM = _SearchTermBOM
        End Get
        Set(ByVal value As String)
            _SearchTermBOM = value
        End Set
    End Property
    Public Property CurrentPageBOM As Integer
        Get
            CurrentPageBOM = _CurrentPageBOM
        End Get
        Set(ByVal value As Integer)
            _CurrentPageBOM = value
        End Set
    End Property
    Public Property ResultBOM As Integer
        Get
            ResultBOM = _ResultBOM
        End Get
        Set(ByVal value As Integer)
            _ResultBOM = value
        End Set
    End Property
    Public Property OrderTermBOM As String
        Get
            OrderTermBOM = _OrderTermBOM
        End Get
        Set(ByVal value As String)
            _OrderTermBOM = value
        End Set
    End Property
    Public Property strSearch1BOM As String
        Get
            strSearch1BOM = _strSearch1BOM
        End Get
        Set(ByVal value As String)
            _strSearch1BOM = value
        End Set
    End Property
    Public Property strSearch2BOM As String
        Get
            strSearch2BOM = _strSearch2BOM
        End Get
        Set(ByVal value As String)
            _strSearch2BOM = value
        End Set
    End Property
    Public Property Pk_MsitemChild As Int64
        Get
            Pk_MsitemChild = _Pk_MsItemChild
        End Get
        Set(ByVal value As Int64)
            _Pk_MsItemChild = value
        End Set
    End Property
    Public Property ItemChildCode As String
        Get
            ItemChildCode = _ItemChildCode
        End Get
        Set(ByVal value As String)
            _ItemChildCode = value
        End Set
    End Property
    Public Property ItemChildName As String
        Get
            ItemChildName = _ItemChildName
        End Get
        Set(ByVal value As String)
            _ItemChildName = value
        End Set
    End Property
    Public Property FGChildWeight As Decimal
        Get
            FGChildWeight = _FGChildWeight
        End Get
        Set(ByVal value As Decimal)
            _FGChildWeight = value
        End Set
    End Property
    Public Property UOMFGChildWeight As String
        Get
            UOMFGChildWeight = _UOMFGChildWeight
        End Get
        Set(ByVal value As String)
            _UOMFGChildWeight = value
        End Set
    End Property
    Public Property FGChildDensity As Integer
        Get
            FGChildDensity = _FGChildDensity
        End Get
        Set(ByVal value As Integer)
            _FGChildDensity = value
        End Set
    End Property

    Public Property dtBOMMaterial As DataTable
        Get
            dtBOMMaterial = _dtBOMMaterial
        End Get
        Set(ByVal value As DataTable)
            _dtBOMMaterial = value
        End Set
    End Property
    Public Property dtBOMPurchasePart As DataTable
        Get
            dtBOMPurchasePart = _dtBOMPurchasePart
        End Get
        Set(ByVal value As DataTable)
            _dtBOMPurchasePart = value
        End Set
    End Property
    Public Property dtBOMProcessCost As DataTable
        Get
            dtBOMProcessCost = _dtBOMProcessCost
        End Get
        Set(ByVal value As DataTable)
            _dtBOMProcessCost = value
        End Set
    End Property
    Public Property MaterialCodeBOM As String
        Get
            MaterialCodeBOM = _MaterialCodeBOM
        End Get
        Set(ByVal value As String)
            _MaterialCodeBOM = value
        End Set
    End Property
    Public Property MaterialNameBOM As String
        Get
            MaterialNameBOM = _MaterialNameBOM
        End Get
        Set(ByVal value As String)
            _MaterialNameBOM = value
        End Set
    End Property
    Public Property ValueBOM As Decimal
        Get
            ValueBOM = _ValueBOM
        End Get
        Set(ByVal value As Decimal)
            _ValueBOM = value
        End Set
    End Property
    Public Property Fk_UomValueBOM As Int64
        Get
            Fk_UomValueBOM = _Fk_UomValueBOM
        End Get
        Set(ByVal value As Int64)
            _Fk_UomValueBOM = value
        End Set
    End Property
    Public Property UOMValueBOM As String
        Get
            UOMValueBOM = _UOMValueBOM
        End Get
        Set(ByVal value As String)
            _UOMValueBOM = value
        End Set
    End Property

    'Material
    Public Property Pk_MsMaterial As String
        Get
            Pk_MsMaterial = _Pk_MsMaterial
        End Get
        Set(ByVal value As String)
            _Pk_MsMaterial = value
        End Set
    End Property
    Public Property MaterialCode As String
        Get
            MaterialCode = _MaterialCode
        End Get
        Set(ByVal value As String)
            _MaterialCode = value
        End Set
    End Property
    Public Property MaterialName As String
        Get
            MaterialName = _MaterialName
        End Get
        Set(ByVal value As String)
            _MaterialName = value
        End Set
    End Property
    Public Property MaterialGrade As Integer
        Get
            MaterialGrade = _MaterialGrade
        End Get
        Set(ByVal value As Integer)
            _MaterialGrade = value
        End Set
    End Property
    Public Property MaterialPrice As Decimal
        Get
            MaterialPrice = _MaterialPrice
        End Get
        Set(ByVal value As Decimal)
            _MaterialPrice = value
        End Set
    End Property

    Public Property MaterialDescription As String
        Get
            MaterialDescription = _MaterialDescription
        End Get
        Set(ByVal value As String)
            _MaterialDescription = value
        End Set
    End Property
    Public Property PICByMaterial As Int64
        Get
            PICByMaterial = _PICByMaterial
        End Get
        Set(ByVal value As Int64)
            _PICByMaterial = value
        End Set
    End Property
    Public Property PICDateMaterial As DateTime
        Get
            PICDateMaterial = _PICDateMaterial
        End Get
        Set(ByVal value As DateTime)
            _PICDateMaterial = value
        End Set
    End Property
    Public Property PageMaterial As String
        Get
            PageMaterial = _PageMaterial
        End Get
        Set(ByVal value As String)
            _PageMaterial = value
        End Set
    End Property
    Public Property TypeMaterial As String
        Get
            TypeMaterial = _TypeMaterial
        End Get
        Set(ByVal value As String)
            _TypeMaterial = value
        End Set
    End Property
    Public Property SearchTermMaterial As String
        Get
            SearchTermMaterial = _SearchTermMaterial
        End Get
        Set(ByVal value As String)
            _SearchTermMaterial = value
        End Set
    End Property
    Public Property CurrentPageMaterial As Integer
        Get
            CurrentPageMaterial = _CurrentPageMaterial
        End Get
        Set(ByVal value As Integer)
            _CurrentPageMaterial = value
        End Set
    End Property
    Public Property DescriptionMaterial As String
        Get
            DescriptionMaterial = _DescriptionMaterial
        End Get
        Set(ByVal value As String)
            _DescriptionMaterial = value
        End Set
    End Property
    Public Property ResultMaterial As Integer
        Get
            ResultMaterial = _ResultMaterial
        End Get
        Set(ByVal value As Integer)
            _ResultMaterial = value
        End Set
    End Property
    Public Property OrderTermMaterial As String
        Get
            OrderTermMaterial = _OrderTermMaterial
        End Get
        Set(ByVal value As String)
            _OrderTermMaterial = value
        End Set
    End Property
    Public Property strSearch1Material As String
        Get
            strSearch1Material = _strSearch1Material
        End Get
        Set(ByVal value As String)
            _strSearch1Material = value
        End Set
    End Property
    Public Property strSearch2Material As String
        Get
            strSearch2Material = _strSearch2Material
        End Get
        Set(ByVal value As String)
            _strSearch2Material = value
        End Set
    End Property

    'Color
    Public Property Pk_MsColor As String
        Get
            Pk_MsColor = _Pk_MsColor
        End Get
        Set(ByVal value As String)
            _Pk_MsColor = value
        End Set
    End Property
    Public Property ColorCode As String
        Get
            ColorCode = _ColorCode
        End Get
        Set(ByVal value As String)
            _ColorCode = value
        End Set
    End Property
    Public Property ColorName As String
        Get
            ColorName = _ColorName
        End Get
        Set(ByVal value As String)
            _ColorName = value
        End Set
    End Property
    Public Property ColorDescription As String
        Get
            ColorDescription = _ColorDescription
        End Get
        Set(ByVal value As String)
            _ColorDescription = value
        End Set
    End Property
    Public Property PICByColor As Int64
        Get
            PICByColor = _PICByColor
        End Get
        Set(ByVal value As Int64)
            _PICByColor = value
        End Set
    End Property
    Public Property PICDateColor As DateTime
        Get
            PICDateColor = _PICDateColor
        End Get
        Set(ByVal value As DateTime)
            _PICDateColor = value
        End Set
    End Property
    Public Property PageColor As String
        Get
            PageColor = _PageColor
        End Get
        Set(ByVal value As String)
            _PageColor = value
        End Set
    End Property
    Public Property TypeColor As String
        Get
            TypeColor = _TypeColor
        End Get
        Set(ByVal value As String)
            _TypeColor = value
        End Set
    End Property
    Public Property SearchTermColor As String
        Get
            SearchTermColor = _SearchTermColor
        End Get
        Set(ByVal value As String)
            _SearchTermColor = value
        End Set
    End Property
    Public Property CurrentPageColor As Integer
        Get
            CurrentPageColor = _CurrentPageColor
        End Get
        Set(ByVal value As Integer)
            _CurrentPageColor = value
        End Set
    End Property
    Public Property DescriptionColor As String
        Get
            DescriptionColor = _DescriptionColor
        End Get
        Set(ByVal value As String)
            _DescriptionColor = value
        End Set
    End Property
    Public Property ResultColor As Integer
        Get
            ResultColor = _ResultColor
        End Get
        Set(ByVal value As Integer)
            _ResultColor = value
        End Set
    End Property
    Public Property OrderTermColor As String
        Get
            OrderTermColor = _OrderTermColor
        End Get
        Set(ByVal value As String)
            _OrderTermColor = value
        End Set
    End Property
    Public Property strSearch1Color As String
        Get
            strSearch1Color = _strSearch1Color
        End Get
        Set(ByVal value As String)
            _strSearch1Color = value
        End Set
    End Property
    Public Property strSearch2Color As String
        Get
            strSearch2Color = _strSearch2Color
        End Get
        Set(ByVal value As String)
            _strSearch2Color = value
        End Set
    End Property

    'Material PPIC

    Public Property MaterialCodePPIC As String
        Get
            MaterialCodePPIC = _MaterialCodePPIC
        End Get
        Set(ByVal value As String)
            _MaterialCodePPIC = value
        End Set
    End Property
    Public Property MaterialNamePPIC As String
        Get
            MaterialNamePPIC = _MaterialNamePPIC
        End Get
        Set(ByVal value As String)
            _MaterialNamePPIC = value
        End Set
    End Property
    Public Property DensityPPIC As Integer
        Get
            DensityPPIC = _DensityPPIC
        End Get
        Set(ByVal value As Integer)
            _DensityPPIC = value
        End Set
    End Property
    Public Property CycleTimePPIC As Integer
        Get
            CycleTimePPIC = _CycleTimePPIC
        End Get
        Set(ByVal value As Integer)
            _CycleTimePPIC = value
        End Set
    End Property

#End Region

#Region "Retrieve"
    'Application'
    Public Function RetrieveApplicationSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ApplicationCode", SqlDbType.VarChar, 50).Value = _strSearch1Application
            SqlCmd.Parameters.Add("@ApplicationName", SqlDbType.VarChar, 50).Value = _strSearch2Application
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermApplication
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageApplication
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermApplication
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Application_RetrieveBySearch @ApplicationCode,@ApplicationName, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveApplicationGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermApplication
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageApplication
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermApplication
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ApplicationPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveApplication(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermApplication
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageApplication
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermApplication
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Application_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function CheckApplication(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ApplicationCode", SqlDbType.VarChar, 50).Value = _ApplicationCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Application_Check @ApplicationCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultApplication = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveApplicationbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsApplication
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Application_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("ApplicationCode")) Then _ApplicationCode = SqlDr("ApplicationCode")
                If Not IsDBNull(SqlDr("ApplicationName")) Then _ApplicationName = SqlDr("ApplicationName")
                If Not IsDBNull(SqlDr("Description")) Then _DescriptionApplication = SqlDr("Description")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveApplicationXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermApplication
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageApplication
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermApplication
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Application_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveApplicationXLSSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ApplicationCode", SqlDbType.VarChar, 50).Value = _strSearch1Application
            SqlCmd.Parameters.Add("@ApplicationName", SqlDbType.VarChar, 50).Value = _strSearch2Application
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermApplication
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageApplication
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermApplication
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Application_RetrieveByXLSSearch @ApplicationCode,@ApplicationName, @SearchTerm, @CurrentPage, @OrderTerm"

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

    'PackagingType'
    Public Function RetrievePackagingTypeSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PackagingTypeCode", SqlDbType.VarChar, 50).Value = _strSearch1PackagingType
            SqlCmd.Parameters.Add("@PackagingTypeName", SqlDbType.VarChar, 50).Value = _strSearch2PackagingType
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPackagingType
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePackagingType
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPackagingType
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "PackagingType_RetrieveBySearch @PackagingTypeCode,@PackagingTypeName, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrievePackagingTypeGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPackagingType
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePackagingType
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPackagingType
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PackagingTypePopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrievePackagingType(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPackagingType
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePackagingType
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPackagingType
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PackagingType_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function CheckPackagingType(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PackagingTypeCode", SqlDbType.VarChar, 50).Value = _PackagingTypeCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PackagingType_Check @PackagingTypeCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_MsPackagingType")) Then _ResultPackagingType = SqlDr("Pk_MsPackagingType")
                _Pk_MsPackagingType = SqlDr("Pk_MsPackagingType")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrievePackagingTypebypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsPackagingType
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PackagingType_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("Pk_MsPackagingType")) Then _Pk_MsPackagingType = SqlDr("Pk_MsPackagingType")
                If Not IsDBNull(SqlDr("PackagingTypeCode")) Then _PackagingTypeCode = SqlDr("PackagingTypeCode")
                If Not IsDBNull(SqlDr("PackagingTypeName")) Then _PackagingTypeName = SqlDr("PackagingTypeName")
                If Not IsDBNull(SqlDr("Description")) Then _DescriptionPackagingType = SqlDr("Description")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrievePackagingTypeXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPackagingType
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePackagingType
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPackagingType
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PackagingType_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrievePackagingTypeXLSSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PackagingTypeCode", SqlDbType.VarChar, 50).Value = _strSearch1PackagingType
            SqlCmd.Parameters.Add("@PackagingTypeName", SqlDbType.VarChar, 50).Value = _strSearch2PackagingType
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPackagingType
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePackagingType
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPackagingType
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "PackagingType_RetrieveByXLSSearch @PackagingTypeCode,@PackagingTypeName, @SearchTerm, @CurrentPage, @OrderTerm"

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

    'Packaging'
    Public Function RetrievePackagingSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PackagingCode", SqlDbType.VarChar, 50).Value = _strSearch1Packaging
            SqlCmd.Parameters.Add("@PackagingName", SqlDbType.VarChar, 50).Value = _strSearch2Packaging
            SqlCmd.Parameters.Add("@PackagingType", SqlDbType.VarChar, 50).Value = _strSearch3Packaging
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPackaging
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePackaging
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPackaging
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Packaging_RetrieveBySearch @PackagingCode,@PackagingName,@PackagingType, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrievePackagingGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPackaging
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePackaging
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPackaging
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PackagingPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrievePackaging(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPackaging
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePackaging
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPackaging
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Packaging_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrievePackagingbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsPackaging
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Packaging_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("PackagingCode")) Then _PackagingCode = SqlDr("PackagingCode")
                If Not IsDBNull(SqlDr("PackagingName")) Then _PackagingName = SqlDr("PackagingName")
                If Not IsDBNull(SqlDr("Fk_MsPackagingType")) Then _Fk_MsPackagingType = SqlDr("Fk_MsPackagingType")
                If Not IsDBNull(SqlDr("PackagingTypeName")) Then _PackagingTypeNamePop = SqlDr("PackagingTypeName")
                If Not IsDBNull(SqlDr("MaterialLength")) Then _MaterialLength = SqlDr("MaterialLength")
                If Not IsDBNull(SqlDr("MaterialWidth")) Then _MaterialWidth = SqlDr("MaterialWidth")
                If Not IsDBNull(SqlDr("MaterialHeight")) Then _MaterialHeight = SqlDr("MaterialHeight")
                If Not IsDBNull(SqlDr("Fk_UomMaterialConsumption")) Then _Fk_UomMaterialConsumption = SqlDr("Fk_UomMaterialConsumption")
                If Not IsDBNull(SqlDr("UomMaterialConsumption")) Then _UomMaterialConsumption = SqlDr("UomMaterialConsumption")
                If Not IsDBNull(SqlDr("PackagingWeight")) Then _PackagingWeight = SqlDr("PackagingWeight")
                If Not IsDBNull(SqlDr("Fk_UomPackagingWeight")) Then _Fk_UomPackagingWeight = SqlDr("Fk_UomPackagingWeight")
                If Not IsDBNull(SqlDr("UomPackagingWeight")) Then _UomPackagingWeight = SqlDr("UomPackagingWeight")
                If Not IsDBNull(SqlDr("Fk_MsColor")) Then _Fk_MsColorPackaging = SqlDr("Fk_MsColor")
                If Not IsDBNull(SqlDr("ColorName")) Then _PackagingColor = SqlDr("ColorName")
                If Not IsDBNull(SqlDr("Quantity")) Then _Quantity = SqlDr("Quantity")
                If Not IsDBNull(SqlDr("Fk_UomQuantity")) Then _Fk_UomQuantity = SqlDr("Fk_UomQuantity")
                If Not IsDBNull(SqlDr("UomQuantity")) Then _UomQuantity = SqlDr("UomQuantity")
                If Not IsDBNull(SqlDr("ShippingLength")) Then _ShippingLength = SqlDr("ShippingLength")
                If Not IsDBNull(SqlDr("ShippingWidth")) Then _ShippingWidth = SqlDr("ShippingHeight")
                If Not IsDBNull(SqlDr("ShippingHeight")) Then _ShippingHeight = SqlDr("ShippingHeight")
                If Not IsDBNull(SqlDr("Fk_UomShippingDimension")) Then _Fk_UomshippingDimension = SqlDr("Fk_UomShippingDimension")
                If Not IsDBNull(SqlDr("UomShippingDimension")) Then _UomShippingDimension = SqlDr("UomShippingDimension")
                If Not IsDBNull(SqlDr("TotalWeight")) Then _TotalWeight = SqlDr("TotalWeight")
                If Not IsDBNull(SqlDr("Fk_UomTotalWeight")) Then _Fk_UomTotalWeight = SqlDr("Fk_UomTotalWeight")
                If Not IsDBNull(SqlDr("UomTotalWeight")) Then _UomTotalWeight = SqlDr("UomTotalWeight")
                If Not IsDBNull(SqlDr("Description")) Then _PackagingDescription = SqlDr("Description")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrievePackagingXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPackaging
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePackaging
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPackaging
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Packaging_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrievePackagingXLSSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PackagingCode", SqlDbType.VarChar, 50).Value = _strSearch1Packaging
            SqlCmd.Parameters.Add("@PackagingName", SqlDbType.VarChar, 50).Value = _strSearch2Packaging
            SqlCmd.Parameters.Add("@PackagingType", SqlDbType.VarChar, 50).Value = _strSearch3Packaging
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPackaging
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePackaging
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPackaging
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Packaging_RetrieveByXLSSearch @PackagingCode,@PackagingName,@PackagingType, @SearchTerm, @CurrentPage, @OrderTerm"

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

    Public Function RetrievePackagingGroupAllSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PackagingName", SqlDbType.VarChar, 50).Value = _strSearch1Packaging
            SqlCmd.Parameters.Add("@PackagingType", SqlDbType.VarChar, 50).Value = _strSearch2Packaging
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermPackaging
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPagePackaging
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermPackaging
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "PackagingPopUpAll_RetrieveBySearch @PackagingName,@PackagingType, @SearchTerm, @CurrentPage, @OrderTerm"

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

    'Item Type"
    Public Function RetrieveItemTypeSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ItemCategoryCode", SqlDbType.VarChar, 50).Value = _strSearch1ItemType
            SqlCmd.Parameters.Add("@ItemCategoryName", SqlDbType.VarChar, 50).Value = _strSearch2ItemType
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermItemType
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageItemType
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermItemType
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "ItemCategory_RetrieveBySearch @ItemCategoryCode,@ItemCategoryName, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveItemTypeGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermItemType
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageItemType
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermItemType
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemCategoryPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveItemType(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermItemType
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageItemType
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermItemType
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemCategory_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function CheckItemType(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ItemCategoryCode", SqlDbType.VarChar, 50).Value = _ItemTypeCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemCategory_Check @ItemCategoryCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_MsItemCategory")) Then _ResultItemType = SqlDr("Pk_MsItemCategory")
                _Pk_MsItemType = SqlDr("Pk_MsItemCategory")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveItemTypebypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsItemType
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemCategory_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("ItemCategoryCode")) Then _ItemTypeCode = SqlDr("ItemCategoryCode")
                If Not IsDBNull(SqlDr("ItemCategoryName")) Then _ItemTypeName = SqlDr("ItemCategoryName")
                If Not IsDBNull(SqlDr("Description")) Then _ItemTypeDescription = SqlDr("Description")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveItemCategoryXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermItemType
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageItemType
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermItemType
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemCategory_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveItemCategorySearchXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ItemCategoryCode", SqlDbType.VarChar, 50).Value = _strSearch1ItemType
            SqlCmd.Parameters.Add("@ItemCategoryName", SqlDbType.VarChar, 50).Value = _strSearch2ItemType
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermItemType
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageItemType
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermItemType
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "ItemCategory_RetrieveBySearchXLS @ItemCategoryCode,@ItemCategoryName, @SearchTerm, @CurrentPage, @OrderTerm"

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

    'Item'
    Public Function RetrieveItemSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ItemParentCode", SqlDbType.VarChar, 50).Value = _strSearch1Item
            SqlCmd.Parameters.Add("@ItemParentName", SqlDbType.VarChar, 50).Value = _strSearch2Item
            SqlCmd.Parameters.Add("@ItemCategoryName", SqlDbType.VarChar, 50).Value = _strSearch3Item
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermItem
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageItem
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermItem
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "ItemParent_RetrieveBySearch @ItemParentCode,@ItemParentName,@ItemCategoryName, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveItemGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermItem
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageItem
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermItem
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemParentPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveItem(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermItem
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageItem
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermItem
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemParent_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
            SqlCmd.Parameters.Add("@ItemParentCode", SqlDbType.VarChar, 50).Value = _strSearch1Item
            SqlCmd.Parameters.Add("@ItemParentName", SqlDbType.VarChar, 50).Value = _strSearch2Item
            SqlCmd.Parameters.Add("@ItemCategoryName", SqlDbType.VarChar, 50).Value = ""
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermItem
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageItem
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermItem
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "ItemParent_RetrieveBySearch @ItemParentCode,@ItemParentName,@ItemCategoryName, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveItemChildPopUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermItem
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageItem
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermItem
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemChildPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveItemChildSearchPopUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ItemParentCode", SqlDbType.VarChar, 50).Value = _strSearch1Item
            SqlCmd.Parameters.Add("@ItemParentName", SqlDbType.VarChar, 50).Value = _strSearch2Item
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermItem
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageItem
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermItem
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "ItemChildPopUpAll_RetrieveBySearch @ItemParentCode,@ItemParentName, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveItemQuotation(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermItem
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageItem
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermItem
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemParent_RetrieveAllQuotation @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveItembypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsItemParent
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemParent_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("ItemType")) Then _ItemType = SqlDr("ItemType")
                If Not IsDBNull(SqlDr("ItemParentCode")) Then _ItemParentCode = SqlDr("ItemParentCode")
                If Not IsDBNull(SqlDr("ItemParentName")) Then _ItemParentName = SqlDr("ItemParentName")
                If Not IsDBNull(SqlDr("Fk_UomItemParent")) Then _Fk_UomItemParent = SqlDr("Fk_UomItemParent")
                If Not IsDBNull(SqlDr("UomItemParent")) Then _UomItemParent = SqlDr("UomItemParent")
                If Not IsDBNull(SqlDr("ItemCategoryName")) Then _ItemCategoryName = SqlDr("ItemCategoryName")
                If Not IsDBNull(SqlDr("Fk_MsItemCategory")) Then _Fk_MsitemCategory = SqlDr("Fk_MsItemCategory")
                If Not IsDBNull(SqlDr("PartNumber")) Then _PartNumber = SqlDr("PartNumber")
                'If Not IsDBNull(SqlDr("PartName")) Then _PartName = SqlDr("PartName")
                If Not IsDBNull(SqlDr("Weight")) Then _Weight = SqlDr("Weight")
                If Not IsDBNull(SqlDr("Fk_UomWeight")) Then _Fk_UomWeight = SqlDr("Fk_UomWeight")
                If Not IsDBNull(SqlDr("UomWeight")) Then _UomWeight = SqlDr("UomWeight")
                If Not IsDBNull(SqlDr("SizeLength")) Then _SizeLength = SqlDr("SizeLength")
                If Not IsDBNull(SqlDr("SizeWidth")) Then _SizeWidth = SqlDr("SizeWidth")
                If Not IsDBNull(SqlDr("SizeHeight")) Then _SizeHeight = SqlDr("SizeHeight")
                If Not IsDBNull(SqlDr("Fk_UomSize")) Then _Fk_UomSize = SqlDr("Fk_UomSize")
                If Not IsDBNull(SqlDr("UomSize")) Then _UomSize = SqlDr("UomSize")
                If Not IsDBNull(SqlDr("Density")) Then _Density = SqlDr("Density")
                If Not IsDBNull(SqlDr("Fk_UomDensity")) Then _Fk_UomDensity = SqlDr("Fk_UomDensity")
                If Not IsDBNull(SqlDr("UomDensity")) Then _UomDensity = SqlDr("UomDensity")
                If Not IsDBNull(SqlDr("Fk_MsColor")) Then _Fk_MsColorItem = SqlDr("Fk_MsColor")
                If Not IsDBNull(SqlDr("ColorName")) Then _ColorItem = SqlDr("ColorName")
                If Not IsDBNull(SqlDr("Volume")) Then _Volume = SqlDr("Volume")
                If Not IsDBNull(SqlDr("Fk_UomVolume")) Then _Fk_UomVolume = SqlDr("Fk_UomVolume")
                If Not IsDBNull(SqlDr("UomVolume")) Then _UomVolume = SqlDr("UomVolume")
                If Not IsDBNull(SqlDr("Fk_MsPackaging")) Then _Fk_MsPackagingItem = SqlDr("Fk_MsPackaging")
                If Not IsDBNull(SqlDr("PackagingName")) Then _PackagingNameItem = SqlDr("PackagingName")
                If Not IsDBNull(SqlDr("StatusProject")) Then _StatusProject = SqlDr("StatusProject")
                If Not IsDBNull(SqlDr("FGChildPart")) Then _FGChildPart = SqlDr("FGChildPart")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveItemChildbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsItemChild
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemChild_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("ItemChildCode")) Then _ItemChildCode = SqlDr("ItemChildCode")
                If Not IsDBNull(SqlDr("ItemChildName")) Then _ItemChildName = SqlDr("ItemChildName")
                If Not IsDBNull(SqlDr("FGChildWeight")) Then _FGChildWeight = SqlDr("FGChildWeight")
                If Not IsDBNull(SqlDr("UOMFGChildWeight")) Then _UOMFGChildWeight = SqlDr("UOMFGChildWeight")
                If Not IsDBNull(SqlDr("FGChildDensity")) Then _FGChildDensity = SqlDr("FGChildDensity")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveItembypkQuotation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsItemParent
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemParentQuotation_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("ItemParentName")) Then _ItemParentName = SqlDr("ItemParentName")
                If Not IsDBNull(SqlDr("PartNumber")) Then _PartNumber = SqlDr("PartNumber")
                If Not IsDBNull(SqlDr("Weight")) Then _Weight = SqlDr("Weight")
                If Not IsDBNull(SqlDr("Density")) Then _Density = SqlDr("Density")
                If Not IsDBNull(SqlDr("Volume")) Then _Volume = SqlDr("Volume")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveItemDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkItemParent", SqlDbType.BigInt).Value = _Pk_MsItemParent
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemChild_Retrieve @FkItemParent"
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
    Public Function RetrieveItemParentMaterial(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk", SqlDbType.BigInt).Value = _Pk_MsItemParent
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemParentMaterial_Retrievebypk @Fk"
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
    Public Function RetrieveItemParentPurchasePart(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk", SqlDbType.BigInt).Value = _Pk_MsItemParent
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemParentPurchasePart_Retrievebypk @Fk"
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
    Public Function RetrieveItemParentProcessCost(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk", SqlDbType.BigInt).Value = _Pk_MsItemParent
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemParentProcessCost_Retrievebypk @Fk"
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
    Public Function RetrieveItemParentGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermItem
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageItem
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermItem
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemParentPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveItemQuotationSearchPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ItemCode", SqlDbType.VarChar, 50).Value = _strSearch1Item
            SqlCmd.Parameters.Add("@ItemName", SqlDbType.VarChar, 50).Value = _strSearch2Item
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermItem
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageItem
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermItem
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "ItemParentQuotation_RetrieveBySearchPop @ItemCode,@ItemName, @SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveitemXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermItem
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageItem
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermItem
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemParent_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveItemXLSSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ItemParentCode", SqlDbType.VarChar, 50).Value = _strSearch1Item
            SqlCmd.Parameters.Add("@ItemParentName", SqlDbType.VarChar, 50).Value = _strSearch2Item
            SqlCmd.Parameters.Add("@ItemCategoryName", SqlDbType.VarChar, 50).Value = _strSearch3Item
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermItem
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageItem
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermItem
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "ItemParent_RetrieveByXLSSearch @ItemParentCode,@ItemParentName,@ItemCategoryName, @SearchTerm, @CurrentPage, @OrderTerm"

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


    Public Function RetrieveItemParentPPICGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermItem
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageItem
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermItem
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemParentPPICPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveItemParentPPICGroupSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ItemCode", SqlDbType.VarChar, 50).Value = _strSearch1Item
            SqlCmd.Parameters.Add("@ItemName", SqlDbType.VarChar, 50).Value = _strSearch2Item
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermItem
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageItem
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermItem
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "ItemParentPPIC_RetrieveBySearchPop @ItemCode,@ItemName, @SearchTerm, @CurrentPage, @OrderTerm"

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

    'Bill of Material'
    Public Function RetrieveBOMSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@BOMCode", SqlDbType.VarChar, 50).Value = _strSearch1BOM
            SqlCmd.Parameters.Add("@BOMName", SqlDbType.VarChar, 50).Value = _strSearch2BOM
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermBOM
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageBOM
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermBOM
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "BOMHeader_RetrieveBySearch @BOMCode,@BOMName,@SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveBOMSearchXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@BOMCode", SqlDbType.VarChar, 50).Value = _strSearch1BOM
            SqlCmd.Parameters.Add("@BOMName", SqlDbType.VarChar, 50).Value = _strSearch2BOM
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermBOM
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageBOM
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermBOM
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "BOMHeader_RetrieveBySearchXLS @BOMCode,@BOMName,@SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function CheckBOM(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@BOMCode", SqlDbType.VarChar, 50).Value = _BOMCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BOMHeader_Check @BOMCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _ResultBOM = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveBOM(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermBOM
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageBOM
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermBOM
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BOMHeader_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveBOMXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermBOM
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageBOM
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermBOM
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BOMHeader_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveBOMbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrBOMHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BOMHeader_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("BOMCode")) Then _BOMCode = SqlDr("BOMCode")
                If Not IsDBNull(SqlDr("BOMName")) Then _BOMName = SqlDr("BOMName")
                If Not IsDBNull(SqlDr("Fk_MsItemCategory")) Then _Fk_MsFGCategoryBOM = SqlDr("Fk_MsItemCategory")
                If Not IsDBNull(SqlDr("ItemCategoryName")) Then _FGCategoryNameBOM = SqlDr("ItemCategoryName")
                If Not IsDBNull(SqlDr("Description")) Then _BOMDescription = SqlDr("Description")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveBOMMaterial(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkBOM", SqlDbType.BigInt).Value = _Pk_TrBOMHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BOMMaterial_RetrievebyPk @FkBOM"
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
    Public Function RetrieveBOMPurchasePart(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkBOM", SqlDbType.BigInt).Value = _Pk_TrBOMHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BOMPurchasePart_RetrievebyPk @FkBOM"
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
    Public Function RetrieveBOMProcessCost(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkBOM", SqlDbType.BigInt).Value = _Pk_TrBOMHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BOMProcessCost_RetrievebyPk @FkBOM"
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
    Public Function RetrieveBOMMaterialGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermBOM
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageBOM
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermBOM
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BOMMaterialPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveBOMMaterialSearchPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@MaterialName", SqlDbType.VarChar, 50).Value = _strSearch1BOM
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermBOM
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageBOM
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermBOM
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "BOMMaterial_RetrieveBySearchPop @MaterialName,@SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveBOMGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermBOM
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageBOM
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermBOM
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BOMHeaderPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveBOMMaterialbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrBOMHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BOMMaterialPPIC_Retrievebypk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("MaterialCode")) Then _MaterialCodeBOM = SqlDr("MaterialCode")
                If Not IsDBNull(SqlDr("MaterialName")) Then _MaterialNameBOM = SqlDr("MaterialName")
                If Not IsDBNull(SqlDr("Value")) Then _ValueBOM = SqlDr("Value")
                If Not IsDBNull(SqlDr("Fk_uomvalue")) Then _Fk_UomValueBOM = SqlDr("Fk_uomvalue")
                If Not IsDBNull(SqlDr("UomValue")) Then _UOMValueBOM = SqlDr("UomValue")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    'Material
    Public Function RetrieveMaterialSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@MaterialCode", SqlDbType.VarChar, 50).Value = _strSearch1Material
            SqlCmd.Parameters.Add("@MaterialName", SqlDbType.VarChar, 50).Value = _strSearch2Material
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermMaterial
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageMaterial
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermMaterial
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "MaterialHeader_RetrieveBySearch @MaterialCode,@MaterialName,@SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function CheckMaterial(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@MaterialCode", SqlDbType.VarChar, 50).Value = _MaterialCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Material_Check @MaterialCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_MsMaterial")) Then _ResultMaterial = SqlDr("Pk_MsMaterial")
                _Pk_MsMaterial = SqlDr("Pk_MsMaterial")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveMaterial(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermMaterial
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageMaterial
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermMaterial
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Material_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveMaterialbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsMaterial
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Material_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("MaterialCode")) Then _MaterialCode = SqlDr("MaterialCode")
                If Not IsDBNull(SqlDr("MaterialName")) Then _MaterialName = SqlDr("MaterialName")
                If Not IsDBNull(SqlDr("Grade")) Then _MaterialGrade = SqlDr("Grade")
                If Not IsDBNull(SqlDr("Price")) Then _MaterialPrice = SqlDr("Price")
                If Not IsDBNull(SqlDr("Description")) Then _MaterialDescription = SqlDr("Description")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveMaterialPPICbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsMaterial
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MaterialPPIC_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("PurchasePartCode")) Then _MaterialCodePPIC = SqlDr("PurchasePartCode")
                If Not IsDBNull(SqlDr("PurchasePartName")) Then _MaterialNamePPIC = SqlDr("PurchasePartName")
                If Not IsDBNull(SqlDr("Density")) Then _DensityPPIC = SqlDr("Density")
                If Not IsDBNull(SqlDr("CycleTime")) Then _CycleTimePPIC = SqlDr("CycleTime")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveMaterialGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermMaterial
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageMaterial
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermMaterial
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MaterialPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveMaterialPPICGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermMaterial
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageMaterial
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermMaterial
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MaterialPPICPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveMaterialGroupSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@MaterialCode", SqlDbType.VarChar, 50).Value = _strSearch1Material
            SqlCmd.Parameters.Add("@MaterialName", SqlDbType.VarChar, 50).Value = _strSearch2Material
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermMaterial
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageMaterial
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermMaterial
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Material_RetrieveBySearchPopUp @MaterialCode,@MaterialName,@SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveMaterialPPICGroupSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@MaterialCode", SqlDbType.VarChar, 50).Value = _strSearch1Material
            SqlCmd.Parameters.Add("@MaterialName", SqlDbType.VarChar, 50).Value = _strSearch2Material
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermMaterial
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageMaterial
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermMaterial
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "MaterialPPIC_RetrieveBySearchPopUp @MaterialCode,@MaterialName,@SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveMaterialXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermMaterial
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageMaterial
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermMaterial
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Material_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveMaterialXLSSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@MaterialCode", SqlDbType.VarChar, 50).Value = _strSearch1Material
            SqlCmd.Parameters.Add("@MaterialName", SqlDbType.VarChar, 50).Value = _strSearch2Material
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermMaterial
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageMaterial
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermMaterial
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Material_RetrieveByXLSSearch @MaterialCode,@MaterialName,@SearchTerm, @CurrentPage, @OrderTerm"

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

    'Color
    Public Function RetrieveColorSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ColorCode", SqlDbType.VarChar, 50).Value = _strSearch1Color
            SqlCmd.Parameters.Add("@ColorName", SqlDbType.VarChar, 50).Value = _strSearch2Color
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermColor
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageColor
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermColor
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Color_RetrieveBySearch @ColorCode,@ColorName,@SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function CheckColor(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ColorCode", SqlDbType.VarChar, 50).Value = _ColorCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Color_Check @ColorCode"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_MsColor")) Then _ResultColor = SqlDr("Pk_MsColor")
                _Pk_MsColor = SqlDr("Pk_MsColor")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveColor(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim dt As New DataTable
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermColor
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageColor
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermColor
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Color_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveColorbypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsColor
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Color_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("ColorCode")) Then _ColorCode = SqlDr("ColorCode")
                If Not IsDBNull(SqlDr("ColorName")) Then _ColorName = SqlDr("ColorName")
                If Not IsDBNull(SqlDr("Description")) Then _ColorDescription = SqlDr("Description")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveColorGroupAll(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermColor
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageColor
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermColor
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ColorPopUpAll_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveColorGroupSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ColorCode", SqlDbType.VarChar, 50).Value = _strSearch1Color
            SqlCmd.Parameters.Add("@ColorName", SqlDbType.VarChar, 50).Value = _strSearch2Color
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermColor
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageColor
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermColor
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Color_RetrieveBySearchPopUp @ColorCode,@ColorName,@SearchTerm, @CurrentPage, @OrderTerm"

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
    Public Function RetrieveColorXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermColor
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageColor
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermColor
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Color_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveColorXLSSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ColorCode", SqlDbType.VarChar, 50).Value = _strSearch1Color
            SqlCmd.Parameters.Add("@ColorName", SqlDbType.VarChar, 50).Value = _strSearch2Color
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTermColor
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPageColor
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTermColor
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Color_RetrieveByXLSSearch @ColorCode,@ColorName,@SearchTerm, @CurrentPage, @OrderTerm"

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

#Region "Audit Trail"
    'Application'
    Public Function CreateAccessTrailApplication(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByApplication
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateApplication
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageApplication
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionApplication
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

    Public Function CreateActionTrailApplication(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageApplication
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeApplication
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByApplication
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateApplication
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionApplication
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

    'PackagingType'
    Public Function CreateAccessTrailPackagingType(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByPackagingType
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDatePackagingType
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PagePackagingType
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionPackagingType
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

    Public Function CreateActionTrailPackagingType(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PagePackagingType
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypePackagingType
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByPackagingType
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDatePackagingType
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionPackagingType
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

    'Packaging'
    Public Function CreateAccessTrailPackaging(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByPackaging
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDatePackaging
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PagePackaging
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionPackaging
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailAccess_Insert @Page,@Type,@PIC,@PICDate,@Description"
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

    Public Function CreateActionTrailPackaging(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PagePackaging
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypePackaging
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByPackaging
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDatePackaging
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionPackaging
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailTransaction_Insert @Page, @Type, @PIC, @PICDate,@Description"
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

    'Item Type'
    Public Function CreateAccessTrailItemType(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByItemType
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateItemType
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageItemType
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionItemType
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

    Public Function CreateActionTrailItemType(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageItemType
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeItemType
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByItemType
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateItemType
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionItemType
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

    'item'

    Public Function CreateAccessTrailItem(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByItem
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateItem
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageItem
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionItem
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailAccess_Insert @Page,@Type,@PIC,@PICDate,@Description"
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

    Public Function CreateActionTrailItem(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageItem
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeItem
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByItem
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateItem
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionItem
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailTransaction_Insert @Page, @Type, @PIC, @PICDate,@Description"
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


    'Bill of Material
    Public Function CreateAccessTrailBOM(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByBOM
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateBOM
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageBOM
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionBOM
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailAccess_Insert @Page,@Type,@PIC,@PICDate,@Description"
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

    Public Function CreateActionTrailBOM(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageBOM
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeBOM
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByBOM
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateBOM
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionBOM
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailTransaction_Insert @Page, @Type, @PIC, @PICDate,@Description"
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

    'Material
    Public Function CreateAccessTrailMaterial(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByMaterial
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateMaterial
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageMaterial
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionMaterial
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailAccess_Insert @Page,@Type,@PIC,@PICDate,@Description"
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

    Public Function CreateActionTrailMaterial(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageMaterial
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeMaterial
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByMaterial
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateMaterial
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionMaterial
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailTransaction_Insert @Page, @Type, @PIC, @PICDate,@Description"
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
    'Color
    Public Function CreateAccessTrailColor(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByColor
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateColor
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageColor
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = "Accessing Page"
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionColor
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailAccess_Insert @Page,@Type,@PIC,@PICDate,@Description"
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
    Public Function CreateActionTrailColor(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Page", SqlDbType.VarChar, 50).Value = _PageColor
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _TypeColor
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByColor
            SqlCmd.Parameters.Add("@PICDate", SqlDbType.DateTime).Value = _PICDateColor
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionColor
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AuditTrailTransaction_Insert @Page, @Type, @PIC, @PICDate,@Description"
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

#Region "Insert"
    'Application'
    Public Function CreateApplication(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@ApplicationCode", SqlDbType.VarChar, 50).Value = _ApplicationCode
            SqlCmd.Parameters.Add("@ApplicationName", SqlDbType.VarChar, -1).Value = _ApplicationName
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByApplication
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 50).Value = _DescriptionApplication
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Application_Insert @ApplicationCode,@ApplicationName, @PIC,@Description" ', @PICBranch, @PICPosition"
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

    'PackagingType'
    Public Function CreatePackagingType(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PackagingTypeCode", SqlDbType.VarChar, 50).Value = _PackagingTypeCode
            SqlCmd.Parameters.Add("@PackagingTypeName", SqlDbType.VarChar, -1).Value = _PackagingTypeName
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByPackagingType
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 50).Value = _DescriptionPackagingType
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PackagingType_Insert @PackagingTypeCode,@PackagingTypeName, @PIC,@Description" ', @PICBranch, @PICPosition"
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

    'Packaging'
    Public Function CreatePackaging(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PackagingCode", SqlDbType.VarChar, 50).Value = _PackagingCode
            SqlCmd.Parameters.Add("@PackagingName", SqlDbType.VarChar, 50).Value = _PackagingName
            SqlCmd.Parameters.Add("@PackagingType", SqlDbType.BigInt).Value = _Fk_MsPackagingType
            SqlCmd.Parameters.Add("@MaterialLength", SqlDbType.Decimal).Value = _MaterialLength
            SqlCmd.Parameters.Add("@MaterialWidth", SqlDbType.Decimal).Value = _MaterialWidth
            SqlCmd.Parameters.Add("@MaterialHeight", SqlDbType.Decimal).Value = _MaterialHeight
            SqlCmd.Parameters.Add("@PackagingWeight", SqlDbType.Decimal).Value = _PackagingWeight
            SqlCmd.Parameters.Add("@Color", SqlDbType.BigInt).Value = _Fk_MsColorPackaging
            SqlCmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = _Quantity
            SqlCmd.Parameters.Add("@UomQuantity", SqlDbType.BigInt).Value = _Fk_UomQuantity
            SqlCmd.Parameters.Add("@ShippingLength", SqlDbType.Decimal).Value = _ShippingLength
            SqlCmd.Parameters.Add("@ShippingWidth", SqlDbType.Decimal).Value = _ShippingWidth
            SqlCmd.Parameters.Add("@ShippingHeight", SqlDbType.Decimal).Value = _ShippingHeight
            SqlCmd.Parameters.Add("@TotalWeight", SqlDbType.Decimal).Value = _TotalWeight
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _PackagingDescription
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByPackaging
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Packaging_Insert @PackagingCode,@PackagingName,@PackagingType,@MaterialLength,@MaterialWidth,@MaterialHeight,@PackagingWeight,@Color,@Quantity,@UomQuantity,@ShippingLength,@ShippingWidth,@ShippingHeight,@TotalWeight,@Description,@PIC"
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

    'Item Type'
    Public Function CreateItemType(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@ItemCategoryCode", SqlDbType.VarChar, 50).Value = _ItemTypeCode
            SqlCmd.Parameters.Add("@ItemCategoryName", SqlDbType.VarChar, 50).Value = _ItemTypeName
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _ItemTypeDescription
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByItemType
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemCategory_Insert @ItemCategoryCode, @ItemCategoryName, @Description, @PIC"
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
    'Item'
    Public Function CreateItem(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim Sqldr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@ItemType", SqlDbType.VarChar, 20).Value = _ItemType
            SqlCmd.Parameters.Add("@ItemParentCode", SqlDbType.VarChar, 20).Value = _ItemParentCode
            SqlCmd.Parameters.Add("@ItemParentName", SqlDbType.VarChar, 50).Value = _ItemParentName
            SqlCmd.Parameters.Add("@UomItemParent", SqlDbType.BigInt).Value = _Fk_UomItemParent
            SqlCmd.Parameters.Add("@ItemCategory", SqlDbType.BigInt).Value = _Fk_MsitemCategory
            SqlCmd.Parameters.Add("@PartNumber", SqlDbType.VarChar, 50).Value = _PartNumber
            SqlCmd.Parameters.Add("@Weight", SqlDbType.Decimal).Value = _Weight
            SqlCmd.Parameters.Add("@UomWeight", SqlDbType.BigInt).Value = Fk_UomWeight
            SqlCmd.Parameters.Add("@SizeLength", SqlDbType.Decimal).Value = _SizeLength
            SqlCmd.Parameters.Add("@SizeWidth", SqlDbType.Decimal).Value = _SizeWidth
            SqlCmd.Parameters.Add("@SizeHeight", SqlDbType.Decimal).Value = _SizeHeight
            SqlCmd.Parameters.Add("@UomSize", SqlDbType.BigInt).Value = _Fk_UomSize
            SqlCmd.Parameters.Add("@Density", SqlDbType.Int).Value = _Density
            SqlCmd.Parameters.Add("@Color", SqlDbType.BigInt).Value = _Fk_MsColorItem
            SqlCmd.Parameters.Add("@Volume", SqlDbType.Decimal).Value = _Volume
            SqlCmd.Parameters.Add("@UomVolume", SqlDbType.BigInt).Value = _Fk_UomVolume
            SqlCmd.Parameters.Add("@Packaging", SqlDbType.BigInt).Value = _Fk_MsPackagingItem
            SqlCmd.Parameters.Add("@StatusProject", SqlDbType.VarChar, 50).Value = _StatusProject
            SqlCmd.Parameters.Add("@FGChildPart", SqlDbType.VarChar, 50).Value = _FGChildPart
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByItem
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemParent_Insert @ItemType, @ItemParentCode,@ItemParentName,@UomItemParent,@ItemCategory,@PartNumber,@Weight,@UomWeight,@SizeLength,@SizeWidth,@SizeHeight,@UomSize,@Density,@Color,@Volume,@UomVolume,@Packaging,@StatusProject,@FGChildPart,@PIC"
            SqlCmd.Connection = SqlConn
            Sqldr = SqlCmd.ExecuteReader()

            Sqldr.Read()
            _Pk_MsItemParent = Sqldr("Result").ToString()
            Sqldr.Close()

            For i As Integer = 0 To _dtItemChild.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@ItemParent", SqlDbType.BigInt).Value = _Pk_MsItemParent
                SqlCmd.Parameters.Add("@FGChild", SqlDbType.BigInt).Value = _dtItemChild.Rows(i).Item("Fk_MsFGChild").ToString()
                SqlCmd.Parameters.Add("@FGChildQuantity", SqlDbType.Int).Value = _dtItemChild.Rows(i).Item("FGChildQuantity").ToString()
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "ItemChild_Insert @ItemParent,@FGChild,@FGChildQuantity"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            For i As Integer = 0 To _dtItemMaterial.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@ItemParent", SqlDbType.BigInt).Value = _Pk_MsItemParent
                SqlCmd.Parameters.Add("@Material", SqlDbType.BigInt).Value = _dtItemMaterial.Rows(i).Item("Fk_MsMaterial").ToString()
                SqlCmd.Parameters.Add("@Density", SqlDbType.Int).Value = _dtItemMaterial.Rows(i).Item("Density").ToString()
                SqlCmd.Parameters.Add("@CycleTime", SqlDbType.Int).Value = _dtItemMaterial.Rows(i).Item("CycleTime").ToString()
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "ItemParentMaterial_Insert @ItemParent,@Material,@Density,@CycleTime"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            For i As Integer = 0 To _dtItemPurchasePart.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@ItemParent", SqlDbType.BigInt).Value = _Pk_MsItemParent
                SqlCmd.Parameters.Add("@PurchasePart", SqlDbType.BigInt).Value = _dtItemPurchasePart.Rows(i).Item("Fk_MsPurchasePart").ToString()
                SqlCmd.Parameters.Add("@Value", SqlDbType.Int).Value = _dtItemPurchasePart.Rows(i).Item("Value").ToString()
                SqlCmd.Parameters.Add("@UomValue", SqlDbType.BigInt).Value = _dtItemPurchasePart.Rows(i).Item("Fk_UomValue").ToString()
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "ItemParentPurchasePart_Insert @ItemParent,@PurchasePart,@Value,@UomValue"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            For i As Integer = 0 To _dtItemProcessCost.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@ItemParent", SqlDbType.BigInt).Value = _Pk_MsItemParent
                SqlCmd.Parameters.Add("@ProcessCost", SqlDbType.Int).Value = _dtItemProcessCost.Rows(i).Item("Fk_MsProcessCost").ToString()
                SqlCmd.Parameters.Add("@CycleTime", SqlDbType.Int).Value = _dtItemProcessCost.Rows(i).Item("CycleTime").ToString()
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "ItemParentProcessCost_Insert @ItemParent,@ProcessCost,@CycleTime"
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

    'Bill of Material'

    Public Function CreateBOM(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim Sqldr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@BOMCode", SqlDbType.VarChar, 20).Value = _BOMCode
            SqlCmd.Parameters.Add("@BOMName", SqlDbType.VarChar, 50).Value = _BOMName
            SqlCmd.Parameters.Add("@Category", SqlDbType.BigInt).Value = _Fk_MsFGCategoryBOM
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _BOMDescription
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByBOM
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BOMHeader_Insert @BOMCode,@BOMName,@Category,@Description,@PIC"
            SqlCmd.Connection = SqlConn
            Sqldr = SqlCmd.ExecuteReader()

            Sqldr.Read()
            _Pk_TrBOMHeader = Sqldr("Result").ToString()
            Sqldr.Close()

            For i As Integer = 0 To _dtBOMMaterial.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@BOMHeader", SqlDbType.BigInt).Value = _Pk_TrBOMHeader
                SqlCmd.Parameters.Add("@Material", SqlDbType.BigInt).Value = _dtBOMMaterial.Rows(i).Item("Fk_MsMaterial").ToString()
                SqlCmd.Parameters.Add("@Density", SqlDbType.Decimal).Value = _dtBOMMaterial.Rows(i).Item("Density")
                SqlCmd.Parameters.Add("@Uom", SqlDbType.BigInt).Value = _dtBOMMaterial.Rows(i).Item("Fk_UomDensity")
                SqlCmd.Parameters.Add("@CycleTime", SqlDbType.BigInt).Value = _dtBOMMaterial.Rows(i).Item("CycleTime")
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "BOMMaterial_Insert @BOMHeader,@Material,@Density,@Uom,@CycleTime"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            For i As Integer = 0 To _dtBOMPurchasePart.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@BOMHeader", SqlDbType.BigInt).Value = _Pk_TrBOMHeader
                SqlCmd.Parameters.Add("@PurchasePart", SqlDbType.BigInt).Value = _dtBOMPurchasePart.Rows(i).Item("Fk_MsPurchasePart")
                SqlCmd.Parameters.Add("@Value", SqlDbType.Decimal).Value = _dtBOMPurchasePart.Rows(i).Item("Value")
                SqlCmd.Parameters.Add("@Uom", SqlDbType.BigInt).Value = _dtBOMPurchasePart.Rows(i).Item("Fk_UomValue")
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "BOMPurchasePart_Insert @BOMHeader,@PurchasePart,@Value,@Uom"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            For i As Integer = 0 To _dtBOMProcessCost.Rows.Count - 1
                SqlCmd.Parameters.Clear()
                SqlCmd.Parameters.Add("@BOMHeader", SqlDbType.BigInt).Value = _Pk_TrBOMHeader
                SqlCmd.Parameters.Add("@ProcessCost", SqlDbType.BigInt).Value = _dtBOMProcessCost.Rows(i).Item("Fk_MsProcessCost")
                'SqlCmd.Parameters.Add("@Value", SqlDbType.Decimal).Value = _dtBOMProcessCost.Rows(i).Item("Value")
                'SqlCmd.Parameters.Add("@Uom", SqlDbType.BigInt).Value = _dtBOMProcessCost.Rows(i).Item("Fk_UomValue")
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "BOMProcessCost_Insert @BOMHeader,@ProcessCost"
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

    'Material
    Public Function CreateMaterial(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@MaterialCode", SqlDbType.VarChar, 50).Value = _MaterialCode
            SqlCmd.Parameters.Add("@MaterialName", SqlDbType.VarChar, 50).Value = _MaterialName
            SqlCmd.Parameters.Add("@Grade", SqlDbType.Int).Value = _MaterialGrade
            SqlCmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = _MaterialPrice
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 225).Value = _MaterialDescription
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByMaterial
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Material_Insert @MaterialCode,@MaterialName,@Grade,@Price,@Description,@PIC"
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
    'Color'
    Public Function CreateColor(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@ColorCode", SqlDbType.VarChar, 50).Value = _ColorCode
            SqlCmd.Parameters.Add("@ColorName", SqlDbType.VarChar, 50).Value = _ColorName
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _ColorDescription
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByColor
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Color_Insert @ColorCode, @ColorName, @Description, @PIC"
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
    'Application'
    Public Function EditApplication(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.VarChar, 10).Value = _Pk_MsApplication
            SqlCmd.Parameters.Add("@ApplicationName", SqlDbType.VarChar, 50).Value = _ApplicationName
            SqlCmd.Parameters.Add("@DescriptionApplication", SqlDbType.VarChar, 255).Value = _DescriptionApplication
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByApplication
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Application_Edit @Pk,@ApplicationName,@DescriptionApplication,@PIC"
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

    'PackagingType'
    Public Function EditPackagingType(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.VarChar, 10).Value = _Pk_MsPackagingType
            SqlCmd.Parameters.Add("@PackagingTypeName", SqlDbType.VarChar, 50).Value = _PackagingTypeName
            SqlCmd.Parameters.Add("@DescriptionPackagingType", SqlDbType.VarChar, 255).Value = _DescriptionPackagingType
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByPackagingType

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PackagingType_Edit @Pk,@PackagingTypeName,@DescriptionPackagingType,@PIC"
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

    'Packaging'
    Public Function EditPackaging(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.VarChar, 10).Value = _Pk_MsPackaging
            SqlCmd.Parameters.Add("@PackagingName", SqlDbType.VarChar, 50).Value = _PackagingName
            SqlCmd.Parameters.Add("@PackagingType", SqlDbType.BigInt).Value = _Fk_MsPackagingType
            SqlCmd.Parameters.Add("@MaterialLength", SqlDbType.Decimal).Value = _MaterialLength
            SqlCmd.Parameters.Add("@MaterialWidth", SqlDbType.Decimal).Value = _MaterialWidth
            SqlCmd.Parameters.Add("@MaterialHeight", SqlDbType.Decimal).Value = _MaterialHeight
            SqlCmd.Parameters.Add("@PackagingWeight", SqlDbType.Decimal).Value = _PackagingWeight
            SqlCmd.Parameters.Add("@Color", SqlDbType.BigInt).Value = _Fk_MsColorPackaging
            SqlCmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = _Quantity
            SqlCmd.Parameters.Add("@UomQuantity", SqlDbType.BigInt).Value = _Fk_UomQuantity
            SqlCmd.Parameters.Add("@ShippingLength", SqlDbType.Decimal).Value = _ShippingLength
            SqlCmd.Parameters.Add("@ShippingWidth", SqlDbType.Decimal).Value = _ShippingWidth
            SqlCmd.Parameters.Add("@ShippingHeight", SqlDbType.Decimal).Value = _ShippingHeight
            SqlCmd.Parameters.Add("@TotalWeight", SqlDbType.Decimal).Value = _TotalWeight
            SqlCmd.Parameters.Add("@Remarks", SqlDbType.VarChar, 250).Value = _PackagingDescription
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByPackaging
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Packaging_Edit @Pk,@PackagingName,@PackagingType,@MaterialLength,@MaterialWidth,@MaterialHeight,@PackagingWeight,@Color,@Quantity,@UomQuantity,@ShippingLength,@ShippingWidth,@ShippingHeight,@TotalWeight,@Remarks,@PIC"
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


    'Item Type'
    Public Function EditItemType(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.VarChar, 10).Value = _Pk_MsItemType
            SqlCmd.Parameters.Add("@ItemCategoryName", SqlDbType.VarChar, 50).Value = _ItemTypeName
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _ItemTypeDescription
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByItemType
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemCategory_Edit @Pk,@ItemCategoryName,@Description,@PIC"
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
    'Item'
    Public Function EditItem(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsdata As New DataSet
        Dim Dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@pk", SqlDbType.BigInt).Value = _Pk_MsItemParent
            SqlCmd.Parameters.Add("@ItemType", SqlDbType.VarChar, 50).Value = _ItemType
            SqlCmd.Parameters.Add("@ItemParentName", SqlDbType.VarChar, 50).Value = _ItemParentName
            SqlCmd.Parameters.Add("@UomItemParent", SqlDbType.BigInt).Value = Fk_UomItemParent
            SqlCmd.Parameters.Add("@PartNumber", SqlDbType.VarChar, 50).Value = _PartNumber
            SqlCmd.Parameters.Add("@Weight", SqlDbType.Decimal).Value = _Weight
            SqlCmd.Parameters.Add("@UomWeight", SqlDbType.BigInt).Value = Fk_UomWeight
            SqlCmd.Parameters.Add("@SizeLength", SqlDbType.Decimal).Value = _SizeLength
            SqlCmd.Parameters.Add("@SizeWidth", SqlDbType.Decimal).Value = _SizeWidth
            SqlCmd.Parameters.Add("@SizeHeight", SqlDbType.Decimal).Value = _SizeHeight
            SqlCmd.Parameters.Add("@UomSize", SqlDbType.BigInt).Value = _Fk_UomSize
            SqlCmd.Parameters.Add("@Density", SqlDbType.Int).Value = _Density
            SqlCmd.Parameters.Add("@Color", SqlDbType.BigInt).Value = _Fk_MsColorItem
            SqlCmd.Parameters.Add("@Volume", SqlDbType.Decimal).Value = _Volume
            SqlCmd.Parameters.Add("@UomVolume", SqlDbType.BigInt).Value = _Fk_UomVolume
            SqlCmd.Parameters.Add("@Packaging", SqlDbType.BigInt).Value = _Fk_MsPackagingItem
            SqlCmd.Parameters.Add("@StatusProject", SqlDbType.VarChar, 50).Value = _StatusProject
            SqlCmd.Parameters.Add("@FGChildPart", SqlDbType.VarChar, 50).Value = _FGChildPart
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByItem
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemParent_Edit @pk,@ItemType, @ItemParentName,@UomItemParent,@PartNumber,@Weight,@UomWeight,@SizeLength,@SizeWidth,@SizeHeight,@UomSize,@Density,@Color,@Volume,@UomVolume,@Packaging,@StatusProject,@FGChildPart,@PIC"
            SqlCmd.Connection = SqlConn
            Dr = SqlCmd.ExecuteReader

            While Dr.Read
                If Not IsDBNull(Dr("Result")) Then _Pk_MsItemParent = Dr("Result")
            End While

            Dr.Close()

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@Fk", SqlDbType.BigInt).Value = _Pk_MsItemParent
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemChild_Delete @Fk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtItemChild.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtItemChild.Rows(i).Item("Fk_MsFGChild").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@ItemParent", SqlDbType.BigInt).Value = _Pk_MsItemParent
                    SqlCmd.Parameters.Add("@FGChild", SqlDbType.Int).Value = _dtItemChild.Rows(i).Item("Fk_MsFGChild").ToString()
                    SqlCmd.Parameters.Add("@FGChildQuantity", SqlDbType.Int).Value = _dtItemChild.Rows(i).Item("FGChildQuantity").ToString()
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "ItemChild_Insert @ItemParent,@FGChild,@FGChildQuantity"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@Fk", SqlDbType.BigInt).Value = _Pk_MsItemParent
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemParentMaterial_Delete @Fk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtItemMaterial.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtItemMaterial.Rows(i).Item("Fk_MsMaterial").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@ItemParent", SqlDbType.BigInt).Value = _Pk_MsItemParent
                    SqlCmd.Parameters.Add("@Material", SqlDbType.BigInt).Value = _dtItemMaterial.Rows(i).Item("Fk_MsMaterial").ToString()
                    SqlCmd.Parameters.Add("@Density", SqlDbType.Int).Value = _dtItemMaterial.Rows(i).Item("Density").ToString()
                    SqlCmd.Parameters.Add("@CycleTime", SqlDbType.Int).Value = _dtItemMaterial.Rows(i).Item("CycleTime").ToString()
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "ItemParentMaterial_Insert @ItemParent,@Material,@Density,@CycleTime"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@Fk", SqlDbType.BigInt).Value = _Pk_MsItemParent
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemParentPurchasePart_Delete @Fk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtItemPurchasePart.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtItemPurchasePart.Rows(i).Item("Fk_MsPurchasePart").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@ItemParent", SqlDbType.BigInt).Value = _Pk_MsItemParent
                    SqlCmd.Parameters.Add("@PurchasePart", SqlDbType.BigInt).Value = _dtItemPurchasePart.Rows(i).Item("Fk_MsPurchasePart").ToString()
                    SqlCmd.Parameters.Add("@Value", SqlDbType.Decimal).Value = _dtItemPurchasePart.Rows(i).Item("Value").ToString()
                    SqlCmd.Parameters.Add("@UomValue", SqlDbType.BigInt).Value = _dtItemPurchasePart.Rows(i).Item("Fk_UomValue").ToString()
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "ItemParentPurchasePart_Insert @ItemParent,@PurchasePart,@Value,@UomValue"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@Fk", SqlDbType.BigInt).Value = _Pk_MsItemParent
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemParentProcessCost_Delete @Fk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtItemProcessCost.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtItemProcessCost.Rows(i).Item("Fk_MsProcessCost").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@ItemParent", SqlDbType.BigInt).Value = _Pk_MsItemParent
                    SqlCmd.Parameters.Add("@ProcessCost", SqlDbType.Int).Value = _dtItemProcessCost.Rows(i).Item("Fk_MsProcessCost").ToString()
                    SqlCmd.Parameters.Add("@CycleTime", SqlDbType.Int).Value = _dtItemProcessCost.Rows(i).Item("CycleTime").ToString()
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "ItemParentProcessCost_Insert @ItemParent,@ProcessCost,@CycleTime"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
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


    'Bill of Material'
    Public Function EditBOM(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsdata As New DataSet
        Dim Dr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@pk", SqlDbType.BigInt).Value = _Pk_TrBOMHeader
            SqlCmd.Parameters.Add("@BOMName", SqlDbType.VarChar, 50).Value = _BOMName
            SqlCmd.Parameters.Add("@Category", SqlDbType.BigInt).Value = _Fk_MsFGCategoryBOM
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = _BOMDescription
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByBOM
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BOMHeader_Edit @pk,@BOMName,@Category,@Description,@PIC "
            SqlCmd.Connection = SqlConn
            Dr = SqlCmd.ExecuteReader

            While Dr.Read
                If Not IsDBNull(Dr("Result")) Then _Pk_TrBOMHeader = Dr("Result")
            End While

            Dr.Close()

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrBOMHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BOMMaterial_Delete @Pk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtBOMMaterial.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtBOMMaterial.Rows(i).Item("Fk_MsMaterial").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@BOMHeader", SqlDbType.BigInt).Value = _Pk_TrBOMHeader
                    SqlCmd.Parameters.Add("@Material", SqlDbType.BigInt).Value = _dtBOMMaterial.Rows(i).Item("Fk_MsMaterial").ToString()
                    SqlCmd.Parameters.Add("@Density", SqlDbType.Decimal).Value = _dtBOMMaterial.Rows(i).Item("Density")
                    SqlCmd.Parameters.Add("@Uom", SqlDbType.BigInt).Value = _dtBOMMaterial.Rows(i).Item("Fk_UomDensity")
                    SqlCmd.Parameters.Add("@CycleTime", SqlDbType.BigInt).Value = _dtBOMMaterial.Rows(i).Item("CycleTime")
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "BOMMaterial_Insert @BOMHeader,@Material,@Density,@Uom,@CycleTime"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrBOMHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BOMPurchasePart_Delete @Pk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtBOMPurchasePart.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtBOMPurchasePart.Rows(i).Item("Fk_MsPurchasePart").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@BOMHeader", SqlDbType.BigInt).Value = _Pk_TrBOMHeader
                    SqlCmd.Parameters.Add("@PurchasePart", SqlDbType.BigInt).Value = _dtBOMPurchasePart.Rows(i).Item("Fk_MsPurchasePart")
                    SqlCmd.Parameters.Add("@Value", SqlDbType.Decimal).Value = _dtBOMPurchasePart.Rows(i).Item("Value")
                    SqlCmd.Parameters.Add("@Uom", SqlDbType.BigInt).Value = _dtBOMPurchasePart.Rows(i).Item("Fk_UomValue")
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "BOMPurchasePart_Insert @BOMHeader,@PurchasePart,@Value,@Uom"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

            SqlCmd.Parameters.Clear()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrBOMHeader
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BOMProcessCost_Delete @Pk"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtBOMProcessCost.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtBOMProcessCost.Rows(i).Item("Fk_MsProcessCost").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@BOMHeader", SqlDbType.BigInt).Value = _Pk_TrBOMHeader
                    SqlCmd.Parameters.Add("@ProcessCost", SqlDbType.BigInt).Value = _dtBOMProcessCost.Rows(i).Item("Fk_MsProcessCost")
                    'SqlCmd.Parameters.Add("@Value", SqlDbType.Decimal).Value = _dtBOMProcessCost.Rows(i).Item("Value")
                    'SqlCmd.Parameters.Add("@Uom", SqlDbType.BigInt).Value = _dtBOMProcessCost.Rows(i).Item("Fk_UomValue")
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "BOMProcessCost_Insert @BOMHeader,@ProcessCost"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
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
    Public Function EditMaterial(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.VarChar, 10).Value = _Pk_MsMaterial
            'SqlCmd.Parameters.Add("@MaterialCode", SqlDbType.VarChar, 50).Value = _MaterialCode
            SqlCmd.Parameters.Add("@MaterialName", SqlDbType.VarChar, 50).Value = _MaterialName
            SqlCmd.Parameters.Add("@Grade", SqlDbType.Int).Value = _MaterialGrade
            SqlCmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = _MaterialPrice
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _MaterialDescription
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByMaterial

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Material_Edit @Pk,@MaterialName,@Grade,@Price,@Description,@PIC"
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

    'Color
    Public Function EditColor(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.VarChar, 10).Value = _Pk_MsColor
            SqlCmd.Parameters.Add("@ColorCode", SqlDbType.VarChar, 50).Value = _ColorCode
            SqlCmd.Parameters.Add("@ColorName", SqlDbType.VarChar, 50).Value = _ColorName
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _ColorDescription
            SqlCmd.Parameters.Add("@PIC", SqlDbType.BigInt).Value = _PICByColor

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Color_Edit @Pk,@ColorCode,@ColorName,@Description,@PIC"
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
    'Application'
    Public Function RemoveApplication(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsApplication
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByApplication

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Application_Delete @Pk, @PIC" ', @PICBranch, @PICPosition"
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

    'PackagingType'
    Public Function RemovePackagingType(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsPackagingType
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByPackagingType

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PackagingType_Delete @Pk, @PIC" ', @PICBranch, @PICPosition"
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

    'Packaging'
    Public Function RemovePackaging(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsPackaging
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByPackaging

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Packaging_Delete @Pk, @PIC" ', @PICBranch, @PICPosition"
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

    'Item Type'
    Public Function RemoveItemType(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim dsData As New DataSet
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsItemType
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByItemType

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemCategory_Delete @Pk, @PIC" ', @PICBranch, @PICPosition"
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

    'Item'
    Public Function RemoveItem(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsItemParent
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByItem
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemParent_Delete @Pk, @PIC"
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


    'Bill of Material'
    Public Function RemoveBOM(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_TrBOMHeader
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByBOM
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BOMHeader_Delete @Pk, @PIC"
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

    'Material
    Public Function RemoveMaterial(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsMaterial
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByMaterial
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Material_Delete @Pk, @PIC"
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

    'Color
    Public Function RemoveColor(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_IBSConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_MsColor
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICByColor
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Color_Delete @Pk, @PIC"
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
