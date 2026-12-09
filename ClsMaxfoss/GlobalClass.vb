Imports ClsMaxfoss.Encryption

Imports System.Globalization
Imports System.Data.SqlClient
Imports System.Configuration
Imports System.Security.Cryptography


Public Class GlobalClass
    Private Shared _ConnString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString()
    Public Shared LastErr As String
    Public Shared _PasswordString As String = ConfigurationManager.AppSettings("PasswordString").ToString()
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

    Public Shared Function AES_Encrypt(ByVal input As String, ByVal pass As String) As String
        Dim AES As New System.Security.Cryptography.RijndaelManaged
        Dim Hash_AES As New System.Security.Cryptography.MD5CryptoServiceProvider
        Dim encrypted As String = ""
        Try
            Dim hash(31) As Byte
            Dim temp As Byte() = Hash_AES.ComputeHash(System.Text.ASCIIEncoding.ASCII.GetBytes(pass))
            Array.Copy(temp, 0, hash, 0, 16)
            Array.Copy(temp, 0, hash, 15, 16)
            AES.Key = hash
            AES.Mode = Security.Cryptography.CipherMode.ECB
            Dim DESEncrypter As System.Security.Cryptography.ICryptoTransform = AES.CreateEncryptor
            Dim Buffer As Byte() = System.Text.ASCIIEncoding.ASCII.GetBytes(input)
            encrypted = Convert.ToBase64String(DESEncrypter.TransformFinalBlock(Buffer, 0, Buffer.Length))
            Return encrypted
        Catch ex As Exception
            Return input 'If encryption fails, return the unaltered input.
        End Try
    End Function
    'Decrypt a string with AES
    Public Shared Function AES_Decrypt(ByVal input As String, ByVal pass As String) As String
        Dim AES As New System.Security.Cryptography.RijndaelManaged
        Dim Hash_AES As New System.Security.Cryptography.MD5CryptoServiceProvider
        Dim decrypted As String = ""
        Try
            Dim hash(31) As Byte
            Dim temp As Byte() = Hash_AES.ComputeHash(System.Text.ASCIIEncoding.ASCII.GetBytes(pass))
            Array.Copy(temp, 0, hash, 0, 16)
            Array.Copy(temp, 0, hash, 15, 16)
            AES.Key = hash
            AES.Mode = Security.Cryptography.CipherMode.ECB
            Dim DESDecrypter As System.Security.Cryptography.ICryptoTransform = AES.CreateDecryptor
            Dim Buffer As Byte() = Convert.FromBase64String(input)
            decrypted = System.Text.ASCIIEncoding.ASCII.GetString(DESDecrypter.TransformFinalBlock(Buffer, 0, Buffer.Length))
            Return decrypted
        Catch ex As Exception
            Return input 'If decryption fails, return the unaltered input.
        End Try
    End Function

    Public Shared Function tryEncryptBytes(ByRef B() As Byte, ByVal Pass As String) As Boolean
        Try
            Dim PassMD5Bytes() As Byte
            Dim MD5 As New MD5CryptoServiceProvider
            PassMD5Bytes = MD5.ComputeHash(System.Text.Encoding.ASCII.GetBytes(Pass))
            Dim Rij As New RijndaelManaged
            Rij.Mode = CipherMode.ECB
            Rij.Key = PassMD5Bytes
            Dim Encryptor As ICryptoTransform = Rij.CreateEncryptor
            B = Encryptor.TransformFinalBlock(B, 0, B.Length)
            Return True
        Catch ex As Exception
            LastErr = ex.ToString
            Return False
        End Try
    End Function

    Public Shared Function tryDecryptBytes(ByRef B() As Byte, ByVal Pass As String) As Boolean
        Try
            Dim PassMD5Bytes() As Byte
            Dim MD5 As New MD5CryptoServiceProvider
            PassMD5Bytes = MD5.ComputeHash(System.Text.Encoding.ASCII.GetBytes(Pass))
            Dim Rij As New RijndaelManaged
            Rij.Mode = CipherMode.ECB
            Rij.Key = PassMD5Bytes
            Dim Decryptor As ICryptoTransform = Rij.CreateDecryptor
            B = Decryptor.TransformFinalBlock(B, 0, B.Length)
            Return True
        Catch ex As Exception
            LastErr = ex.ToString
            Return False
        End Try
    End Function

End Class
