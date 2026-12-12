Imports System.Drawing
Imports System.Windows.Forms

' ============================================================
' ActionButtonStyle: everything read from the old panel, kept so it can be
' re-applied later (e.g. to clones or after a rebuild)
' ============================================================
Public Class ActionButtonStyle
    Public Property Text As String = ""
    Public Property Font As Font
    Public Property TextColor As Color = Color.Black
    Public Property FillColor As Color = Color.Transparent
    Public Property BorderColor As Color = Color.Gray
    Public Property BorderThickness As Single = 0
    Public Property CornerRadius As Integer = 12
    Public Property Icon As Image

    Public Property Size As Size
    Public Property Margin As Padding
    Public Property Padding As Padding
    Public Property Anchor As AnchorStyles
    Public Property Dock As DockStyle
    Public Property Cursor As Cursor

    ' Reads size, colours, font, text (and icon) from the panel being replaced
    Public Shared Function Capture(source As Control, cornerRadius As Integer) As ActionButtonStyle
        Dim s As New ActionButtonStyle()
        s.Size = source.Size
        s.Margin = source.Margin
        s.Padding = source.Padding
        s.Anchor = source.Anchor
        s.Dock = source.Dock
        s.Cursor = source.Cursor
        s.CornerRadius = cornerRadius
        s.FillColor = source.BackColor

        ' text, font and text colour come from the first Label inside the panel
        Dim lbl As Label = FindFirst(Of Label)(source)
        If lbl IsNot Nothing Then
            s.Text = lbl.Text
            s.Font = CType(lbl.Font.Clone(), Font)
            s.TextColor = lbl.ForeColor
        Else
            s.Text = source.Text
            s.Font = CType(source.Font.Clone(), Font)
            s.TextColor = source.ForeColor
        End If

        ' icon comes from the first PictureBox inside the panel
        Dim pic As PictureBox = FindFirst(Of PictureBox)(source)
        If pic IsNot Nothing AndAlso pic.Image IsNot Nothing Then
            s.Icon = CType(pic.Image.Clone(), Image)
        End If

        ' a panel border becomes the button border
        Dim pnl = TryCast(source, Panel)
        If pnl IsNot Nothing AndAlso pnl.BorderStyle <> BorderStyle.None Then
            s.BorderThickness = 1.5F
            s.BorderColor = s.TextColor
        End If
        Return s
    End Function

    ' Overrides the captured values with whatever Data.json defines (fields left out are kept)
    Public Sub ApplyData(d As MenuDataManager.ActionButtonData)
        If d Is Nothing Then Return

        If d.Text IsNot Nothing Then Text = d.Text

        If Not String.IsNullOrWhiteSpace(d.FontName) OrElse d.FontSize.HasValue OrElse
           Not String.IsNullOrWhiteSpace(d.FontStyle) Then
            Dim baseFont As Font = If(Font, SystemFonts.DefaultFont)
            Dim fontName As String = If(String.IsNullOrWhiteSpace(d.FontName), baseFont.FontFamily.Name, d.FontName)
            Dim fontSize As Single = If(d.FontSize.HasValue, d.FontSize.Value, baseFont.SizeInPoints)
            Dim fontStyle As FontStyle = baseFont.Style
            Dim parsedStyle As FontStyle
            If Not String.IsNullOrWhiteSpace(d.FontStyle) AndAlso
               [Enum].TryParse(Of FontStyle)(d.FontStyle, True, parsedStyle) Then
                fontStyle = parsedStyle
            End If
            Font = New Font(fontName, fontSize, fontStyle)
        End If

        TextColor = ParseColor(d.TextColor, TextColor)
        FillColor = ParseColor(d.FillColor, FillColor)
        BorderColor = ParseColor(d.BorderColor, BorderColor)
        If d.BorderThickness.HasValue Then BorderThickness = d.BorderThickness.Value
        If d.CornerRadius.HasValue Then CornerRadius = d.CornerRadius.Value
    End Sub

    Private Shared Function ParseColor(hex As String, fallback As Color) As Color
        If String.IsNullOrWhiteSpace(hex) Then Return fallback
        Try
            Return ColorTranslator.FromHtml(hex)
        Catch
            AppLog.Write($"ActionButtonStyle: bad colour '{hex}' in Data.json - keeping the old one")
            Return fallback
        End Try
    End Function

    Public Sub ApplyTo(btn As RoundedActionButton)
        btn.Size = Size
        btn.Margin = Margin
        btn.Padding = Padding
        btn.Anchor = Anchor
        btn.Dock = Dock
        btn.Cursor = Cursor
        btn.Text = Text
        If Font IsNot Nothing Then btn.Font = Font
        btn.TextColor = TextColor
        btn.FillColor = FillColor
        btn.BorderColor = BorderColor
        btn.BorderThickness = BorderThickness
        btn.CornerRadius = CornerRadius
        If Icon IsNot Nothing Then btn.Image = Icon
    End Sub

    Private Shared Function FindFirst(Of T As Control)(parent As Control) As T
        For Each c As Control In parent.Controls
            If TypeOf c Is T Then Return DirectCast(c, T)
            Dim deeper As T = FindFirst(Of T)(c)
            If deeper IsNot Nothing Then Return deeper
        Next
        Return Nothing
    End Function
End Class

' ============================================================
' ActionButtonConverter: swaps a panel for a RoundedActionButton in the same spot
' ============================================================
Public Module ActionButtonConverter

    Public Function ReplaceWithRoundedButton(source As Control, key As String,
                                             Optional cornerRadius As Integer = 12) As RoundedActionButton
        Dim already = TryCast(source, RoundedActionButton)
        If already IsNot Nothing Then Return already

        Dim parent As Control = source.Parent
        If parent Is Nothing Then Return Nothing

        Dim style As ActionButtonStyle = ActionButtonStyle.Capture(source, cornerRadius)
        ' Data.json -> "ActionButtons" -> key overrides what was read from the panel
        Dim data As MenuDataManager.ActionButtonData = Nothing
        If MenuDataManager.ActionButtons.TryGetValue(key, data) Then
            style.ApplyData(data)
        Else
            AppLog.Write($"ReplaceWithRoundedButton: no ActionButtons.{key} in Data.json - using the panel's own look")
        End If

        Dim btn As New RoundedActionButton()
        btn.Name = source.Name
        btn.Tag = source.Tag
        btn.Location = source.Location
        btn.Visible = source.Visible
        btn.Enabled = source.Enabled
        style.ApplyTo(btn)

        Dim index As Integer = parent.Controls.GetChildIndex(source)
        parent.SuspendLayout()
        parent.Controls.Remove(source)
        parent.Controls.Add(btn)
        parent.Controls.SetChildIndex(btn, index)   ' same z-order / flow position
        parent.ResumeLayout(True)
        source.Dispose()

        AppLog.Write($"ReplaceWithRoundedButton: '{key}' -> RoundedActionButton '{btn.Name}' size={btn.Size}, " &
                     $"radius={style.CornerRadius}, text='{style.Text}'")
        Return btn
    End Function

End Module