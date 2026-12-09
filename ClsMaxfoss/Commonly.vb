Imports System.Globalization
Imports ClsMaxfoss.Encryption
Imports System.Configuration
Imports System.Data.SqlClient
Public Class Commonly
    Private Shared _ConnString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString()
    Shared ReadOnly Property GetConnectionString() As String
        Get
            Return _ConnString
        End Get
    End Property

    Public Shared Function Encrypt(ByVal cleanString As String, ByVal cleansalt As String) As String
        Dim h As New Hash(Hash.Provider.SHA1)
        Dim d As New Data(cleanString)
        Dim salt As New Data(cleansalt)
        h.Calculate(d, salt)
        Return h.Value.ToBase64
    End Function

    Public Shared Function ConvertToDate(ByVal strFormat As String, ByVal strDate As String) As DateTime
        Dim formats(0) As String
        formats(0) = strFormat
        Try
            Return DateTime.ParseExact(strDate, formats, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal)
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    Public Shared Function ExecuteDataSet(ByVal sqlCmd As String) As DataSet
        Dim ds As New DataSet
        Try
            Using SqlConn As New SqlConnection(GetConnectionString)
                If SqlConn.State = ConnectionState.Closed Then
                    SqlConn.Open()
                End If

                Dim da As New SqlDataAdapter(sqlCmd, SqlConn)
                da.Fill(ds)
            End Using
        Catch ex As Exception
            Throw
        End Try
        Return ds
    End Function
End Class
