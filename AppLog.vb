Imports System.IO

' Logs to: VS Output window (Debug.WriteLine), Console, and a text file next to the .exe
Public Module AppLog

    Public ReadOnly LogPath As String =
        Path.Combine(Application.StartupPath, "kiosk_log.txt")

    ' call once at startup to begin a fresh log
    Public Sub Reset()
        Try
            File.WriteAllText(LogPath, "")
        Catch
        End Try
        Write("=== log started === " & LogPath)
    End Sub

    Public Sub Write(message As String)
        Dim line As String = $"{DateTime.Now:HH:mm:ss.fff}  {message}"
        Debug.WriteLine(line)
        Try
            File.AppendAllText(LogPath, line & vbCrLf)
        Catch
            ' never let logging crash the app
        End Try
    End Sub

End Module