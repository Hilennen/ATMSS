Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Public Class RoundedActionButton
    Inherits Button

    Private _borderColor As Color = Color.Gray
    Private _borderThickness As Single = 1.5F
    Private _cornerRadius As Integer = 12
    Private _textColor As Color = Color.White
    Private _fillColor As Color = Color.Transparent

    Public Sub New()
        SetStyle(
            ControlStyles.UserPaint Or
            ControlStyles.AllPaintingInWmPaint Or
            ControlStyles.OptimizedDoubleBuffer Or
            ControlStyles.ResizeRedraw Or
            ControlStyles.SupportsTransparentBackColor,
            True
        )

        FlatStyle = FlatStyle.Flat
        FlatAppearance.BorderSize = 0
        BackColor = Color.Transparent
        UseVisualStyleBackColor = False
        TextAlign = ContentAlignment.MiddleCenter
        ForeColor = _textColor
    End Sub

    Public Property BorderColor As Color
        Get
            Return _borderColor
        End Get
        Set(value As Color)
            _borderColor = value
            Invalidate()
        End Set
    End Property

    Public Property BorderThickness As Single
        Get
            Return _borderThickness
        End Get
        Set(value As Single)
            _borderThickness = Math.Max(0, value)
            Invalidate()
        End Set
    End Property

    Public Property CornerRadius As Integer
        Get
            Return _cornerRadius
        End Get
        Set(value As Integer)
            _cornerRadius = Math.Max(0, value)
            UpdateRegion()
            Invalidate()
        End Set
    End Property

    ' Background fill of the rounded shape (Transparent = no fill, border only)
    Public Property FillColor As Color
        Get
            Return _fillColor
        End Get
        Set(value As Color)
            _fillColor = value
            Invalidate()
        End Set
    End Property

    Public Property TextColor As Color
        Get
            Return _textColor
        End Get
        Set(value As Color)
            _textColor = value
            ForeColor = value
            Invalidate()
        End Set
    End Property

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        g.Clear(If(Parent IsNot Nothing, Parent.BackColor, Color.Transparent))

        Dim rect As New RectangleF(
            _borderThickness / 2,
            _borderThickness / 2,
            Width - _borderThickness - 1,
            Height - _borderThickness - 1
        )

        Using path As GraphicsPath = CreateRoundedPath(rect, _cornerRadius)
            If _fillColor.A > 0 Then
                Using fillBrush As New SolidBrush(_fillColor)
                    g.FillPath(fillBrush, path)
                End Using
            End If
            If _borderThickness > 0 Then
                Using pen As New Pen(_borderColor, _borderThickness)
                    pen.Alignment = PenAlignment.Center
                    g.DrawPath(pen, path)
                End Using
            End If
        End Using

        ' Optional icon (e.g. the accessibility symbol), drawn left of the text
        Dim textRect As Rectangle = ClientRectangle
        If Image IsNot Nothing Then
            Dim iconSize As Integer = Math.Min(Height - 12, 32)
            Dim textWidth As Integer = TextRenderer.MeasureText(Text, Font).Width
            Dim gap As Integer = If(String.IsNullOrEmpty(Text), 0, 8)
            Dim startX As Integer = Math.Max(6, (Width - (iconSize + gap + textWidth)) \ 2)
            g.DrawImage(Image, New Rectangle(startX, (Height - iconSize) \ 2, iconSize, iconSize))
            textRect = New Rectangle(startX + iconSize + gap, 0,
                                     Math.Max(0, Width - (startX + iconSize + gap) - 6), Height)
        End If

        TextRenderer.DrawText(
            g,
            Text,
            Font,
            textRect,
            _textColor,
            If(Image IsNot Nothing, TextFormatFlags.Left, TextFormatFlags.HorizontalCenter) Or
            TextFormatFlags.VerticalCenter Or
            TextFormatFlags.EndEllipsis
        )
    End Sub

    Private Shared Function CreateRoundedPath(
        rect As RectangleF,
        radius As Integer
    ) As GraphicsPath

        Dim path As New GraphicsPath()

        Dim diameter As Single =
            Math.Min(radius * 2, Math.Min(rect.Width, rect.Height))

        If diameter <= 0 Then
            path.AddRectangle(rect)
            Return path
        End If

        path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90)
        path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90)
        path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90)
        path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90)
        path.CloseFigure()

        Return path
    End Function

    Private Sub UpdateRegion()
        If Width <= 0 OrElse Height <= 0 Then Return

        Using path As GraphicsPath = CreateRoundedPath(
            New RectangleF(0, 0, Width, Height),
            _cornerRadius
        )
            Region = New Region(path)
        End Using
    End Sub

    Protected Overrides Sub OnSizeChanged(e As EventArgs)
        MyBase.OnSizeChanged(e)
        UpdateRegion()
    End Sub

End Class