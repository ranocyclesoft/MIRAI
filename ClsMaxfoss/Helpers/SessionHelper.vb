Imports System.Diagnostics.Eventing.Reader

Public Class SessionHelper(Of T)

    Shared _tempDictSession As Dictionary(Of String, T)

    Public Shared Sub SetSession(key As String, data As T)
        If _tempDictSession Is Nothing Then
            _tempDictSession = New Dictionary(Of String, T)()
            _tempDictSession.Add(key, data)
        ElseIf Not _tempDictSession.ContainsKey(key) Then
            _tempDictSession.Add(key, data)
        End If
    End Sub

    Public Shared Function GetDataFromSession(key As String) As T
        If _tempDictSession Is Nothing Then
            Return Nothing
        ElseIf _tempDictSession.ContainsKey(key) Then
            Return DirectCast(_tempDictSession(key), T)
        End If
    End Function

    Public Shared Sub RemoveSession(key As String)
        If (Not _tempDictSession Is Nothing) And _tempDictSession.Count > 0 Then
            If _tempDictSession.ContainsKey(key) Then
                _tempDictSession.Remove(key)
            End If
        End If
    End Sub

    Public Shared Sub ClearAllSession()
        If (Not _tempDictSession Is Nothing) And _tempDictSession.Count > 0 Then
            _tempDictSession.Clear()
        End If
    End Sub
End Class
