Imports System
Imports System.Data
Imports System.Linq
Imports System.Linq.Expressions
Imports System.Data.Common
Imports System.Collections.Generic
Imports Telerik.OpenAccess
Imports Telerik.OpenAccess.Metadata
Imports Telerik.OpenAccess.Data.Common
Imports Telerik.OpenAccess.Metadata.Fluent
Imports Telerik.OpenAccess.Metadata.Fluent.Advanced
Imports ClsMaxfoss


Public Class EntityDiagram
    Inherits OpenAccessContext
    Implements IIBSEntitiesUnitOfWork
    Private Shared connectionStringName As String = "IBSConnection"

    Private Shared backend As BackendConfiguration = GetBackendConfiguration()

    Private Shared metadataSource As MetadataSource = AttributesMetadataSource.FromContext(GetType(IBSEntities))
    Public Sub New()
        MyBase.New(connectionStringName, backend, metadataSource)
    End Sub

    Public Sub New(ByVal connection As String)
        MyBase.New(connection, backend, metadataSource)
    End Sub

    Public Sub New(ByVal backendConfiguration As BackendConfiguration)
        MyBase.New(connectionStringName, backendConfiguration, metadataSource)
    End Sub

    Public Sub New(ByVal connection As String, ByVal metadataSource As MetadataSource)
        MyBase.New(connection, backend, metadataSource)
    End Sub

    Public Sub New(ByVal connection As String, ByVal backendConfiguration As BackendConfiguration, ByVal metadataSource As MetadataSource)
        MyBase.New(connection, backendConfiguration, metadataSource)
    End Sub

    Public ReadOnly Property Ms_Branches() As IQueryable(Of Ms_Branch) Implements IIBSEntitiesUnitOfWork.Ms_Branches
        Get
            Return Me.GetAll(Of Ms_Branch)()
        End Get
    End Property

    Public ReadOnly Property Ms_ServiceCategories() As IQueryable(Of Ms_ServiceCategory) Implements IIBSEntitiesUnitOfWork.Ms_ServiceCategories
        Get
            Return Me.GetAll(Of Ms_ServiceCategory)()
        End Get
    End Property

    Public ReadOnly Property Ms_Items() As IQueryable(Of Ms_ItemParent) Implements IIBSEntitiesUnitOfWork.Ms_Items
        Get
            Return Me.GetAll(Of Ms_ItemParent)()
        End Get
    End Property

    Public ReadOnly Property Ms_BudgetHeaders() As IQueryable(Of Ms_BudgetHeader) Implements IIBSEntitiesUnitOfWork.Ms_BudgetHeaders
        Get
            Return Me.GetAll(Of Ms_BudgetHeader)()
        End Get
    End Property

    Public ReadOnly Property Ms_BudgetDetails() As IQueryable(Of Ms_BudgetDetail) Implements IIBSEntitiesUnitOfWork.Ms_BudgetDetails
        Get
            Return Me.GetAll(Of Ms_BudgetDetail)()
        End Get
    End Property

    Public ReadOnly Property Ms_FixedAssets() As IQueryable(Of Ms_FixedAsset) Implements IIBSEntitiesUnitOfWork.Ms_FixedAssets
        Get
            Return Me.GetAll(Of Ms_FixedAsset)()
        End Get
    End Property

    Public ReadOnly Property Ms_ApprovalSchemaHeaders() As IQueryable(Of Ms_ApprovalSchemaHeader) Implements IIBSEntitiesUnitOfWork.Ms_ApprovalSchemaHeaders
        Get
            Return Me.GetAll(Of Ms_ApprovalSchemaHeader)()
        End Get
    End Property

    Public ReadOnly Property Ms_ApprovalSchemaDetails() As IQueryable(Of Ms_ApprovalSchemaDetail) Implements IIBSEntitiesUnitOfWork.Ms_ApprovalSchemaDetails
        Get
            Return Me.GetAll(Of Ms_ApprovalSchemaDetail)()
        End Get
    End Property

    Public ReadOnly Property Ms_Sections() As IQueryable(Of Ms_Section) Implements IIBSEntitiesUnitOfWork.Ms_Sections
        Get
            Return Me.GetAll(Of Ms_Section)()
        End Get
    End Property

    Public ReadOnly Property Ms_Positions() As IQueryable(Of Ms_Position) Implements IIBSEntitiesUnitOfWork.Ms_Positions
        Get
            Return Me.GetAll(Of Ms_Position)()
        End Get
    End Property

    Public ReadOnly Property Ms_Locations() As IQueryable(Of Ms_Location) Implements IIBSEntitiesUnitOfWork.Ms_Locations
        Get
            Return Me.GetAll(Of Ms_Location)()
        End Get
    End Property

    Public ReadOnly Property Ms_ItemUnits() As IQueryable(Of Ms_ItemUnit) Implements IIBSEntitiesUnitOfWork.Ms_ItemUnits
        Get
            Return Me.GetAll(Of Ms_ItemUnit)()
        End Get
    End Property

    Public ReadOnly Property Ms_ItemGroups() As IQueryable(Of Ms_ItemGroup) Implements IIBSEntitiesUnitOfWork.Ms_ItemGroups
        Get
            Return Me.GetAll(Of Ms_ItemGroup)()
        End Get
    End Property

    Public ReadOnly Property Ms_ItemCategories() As IQueryable(Of Ms_ItemCategory) Implements IIBSEntitiesUnitOfWork.Ms_ItemCategories
        Get
            Return Me.GetAll(Of Ms_ItemCategory)()
        End Get
    End Property

    Public ReadOnly Property Tr_Revalues() As IQueryable(Of Tr_Revalue) Implements IIBSEntitiesUnitOfWork.Tr_Revalues
        Get
            Return Me.GetAll(Of Tr_Revalue)()
        End Get
    End Property

    Public ReadOnly Property Tr_WriteOffs() As IQueryable(Of Tr_WriteOff) Implements IIBSEntitiesUnitOfWork.Tr_WriteOffs
        Get
            Return Me.GetAll(Of Tr_WriteOff)()
        End Get
    End Property

    Public Sub Reroute_Add(entity As Object) Implements IUnitOfWork.Add
        Me.Add(entity)
    End Sub

    Public Sub Reroute_ClearChanges() Implements IUnitOfWork.ClearChanges
        Me.ClearChanges()
    End Sub

    Public Sub Reroute_Delete(entity As Object) Implements IUnitOfWork.Delete
        Me.Delete(entity)
    End Sub

    Public Function Reroute_GetAll(Of T)() As System.Linq.IQueryable(Of T) Implements IUnitOfWork.GetAll
        Return Me.GetAll(Of T)()
    End Function

    Public Function Reroute_GetObjectByKey(Of T)(key As Telerik.OpenAccess.ObjectKey) As T Implements IUnitOfWork.GetObjectByKey
        Return CType(Me.GetObjectByKey(key), T)
    End Function

    Public Sub Reroute_SaveChanges() Implements IUnitOfWork.SaveChanges
        Me.SaveChanges()
    End Sub
    Public Shared Function GetBackendConfiguration() As BackendConfiguration
        Dim backend As BackendConfiguration = New BackendConfiguration()
        backend.Backend = "MsSql"
        backend.ProviderName = "System.Data.SqlClient"
        Return backend
    End Function
End Class

Public Interface IIBSEntitiesUnitOfWork
    Inherits IUnitOfWork
    ReadOnly Property Ms_Branches() As IQueryable(Of Ms_Branch)

    ReadOnly Property Ms_ServiceCategories() As IQueryable(Of Ms_ServiceCategory)

    ReadOnly Property Ms_Items() As IQueryable(Of Ms_Item)

    ReadOnly Property Ms_BudgetHeaders() As IQueryable(Of Ms_BudgetHeader)

    ReadOnly Property Ms_BudgetDetails() As IQueryable(Of Ms_BudgetDetail)

    ReadOnly Property Ms_FixedAssets() As IQueryable(Of Ms_FixedAsset)

    ReadOnly Property Ms_ApprovalSchemaHeaders() As IQueryable(Of Ms_ApprovalSchemaHeader)

    ReadOnly Property Ms_ApprovalSchemaDetails() As IQueryable(Of Ms_ApprovalSchemaDetail)

    ReadOnly Property Ms_Sections() As IQueryable(Of Ms_Section)

    ReadOnly Property Ms_Positions() As IQueryable(Of Ms_Position)

    ReadOnly Property Ms_Locations() As IQueryable(Of Ms_Location)

    ReadOnly Property Ms_ItemUnits() As IQueryable(Of Ms_ItemUnit)

    ReadOnly Property Ms_ItemGroups() As IQueryable(Of Ms_ItemGroup)

    ReadOnly Property Ms_ItemCategories() As IQueryable(Of Ms_ItemCategory)

    ReadOnly Property Tr_Revalues() As IQueryable(Of Tr_Revalue)

    ReadOnly Property Tr_WriteOffs() As IQueryable(Of Tr_WriteOff)
    End Class
