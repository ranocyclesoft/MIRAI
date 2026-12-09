Imports System.Configuration
Imports System.Data.SqlClient

Public MustInherit Class MaxfosContext

    Public Shared ReadOnly Property Connection As IDbConnection
        Get
            Return New SqlConnection(ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString)
        End Get
    End Property

End Class
