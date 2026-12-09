Public Class ApplicationLogger

    Private Shared logger As NLog.Logger = NLog.LogManager.GetCurrentClassLogger()

    Public Shared Sub [Error](ByVal processName As String, ByVal message As String)
        logger.[Error]($"[{processName}] {message}")
    End Sub

    Public Shared Sub [Error](ByVal processName As String, ByVal ex As Exception)
        logger.[Error]($"[{processName}] {ex.Message}")
        logger.[Error]($"[{processName}] {ex.StackTrace}")
    End Sub

    Public Shared Sub Info(ByVal processName As String, ByVal message As String)
        logger.Info($"[{processName}] {message}")
    End Sub

End Class
