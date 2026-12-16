
Imports System.Drawing
Imports System.Windows.Forms

Public Class HeaderTextClone
    Inherits Label

    Public Sub New(template As Label)
        If template Is Nothing Then
            Throw New ArgumentNullException(NameOf(template))
        End If

        ' Copy all designer properties, including font and size.
        CopyProperties(template, Me)
    End Sub

    Public Sub ApplyStyle(style As MenuDataManager.HomeHeaderStyle)

        ' No style in JSON: retain designer appearance.
        If style Is Nothing Then Return

        Dim currentFont As Font = Me.Font

        Dim fontName As String = currentFont.FontFamily.Name
        Dim fontSize As Single = currentFont.SizeInPoints
        Dim fontStyle As FontStyle = currentFont.Style

        If Not String.IsNullOrWhiteSpace(style.FontName) Then
            fontName = style.FontName
        End If

        If style.FontSize.HasValue AndAlso style.FontSize.Value > 0 Then
            fontSize = style.FontSize.Value
        End If

        If Not String.IsNullOrWhiteSpace(style.FontStyle) Then

            Dim parsedStyle As FontStyle

            If [Enum].TryParse(Of FontStyle)(
                style.FontStyle, True, parsedStyle) Then

                fontStyle = parsedStyle
            End If

        End If

        ' Change the font while retaining unspecified properties.
        Me.Font = New Font(fontName, fontSize, fontStyle)

        ' Optional text color.
        If Not String.IsNullOrWhiteSpace(style.Color) Then

            Try
                Me.ForeColor = ColorTranslator.FromHtml(style.Color)
            Catch
                AppLog.Write($"HeaderTextClone: invalid color '{style.Color}'")
            End Try

        End If

    End Sub

End Class
