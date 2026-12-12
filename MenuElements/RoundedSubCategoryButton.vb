
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Public Class RoundedSubCategoryButton
    Inherits Button

    Private _borderColor As Color = Color.Gray
    Private _selectedBorderColor As Color = ColorTranslator.FromHtml("#FCDB21")
    Private _borderThickness As Single = 1.5F
    Private _cornerRadius As Integer = 12
    Private _selected As Boolean = False

    Private _normalTextColor As Color = Color.White
    Private _selectedTextColor As Color = ColorTranslator.FromHtml("#FCDB21")

    Private _normalFont As Font
    Private _selectedFont As Font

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

        _normalFont = New Font("Arial", 10.0F, FontStyle.Regular)
        _selectedFont = New Font("Arial", 10.0F, FontStyle.Bold)

        Font = _normalFont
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

    Public Property SelectedBorderColor As Color
        Get
            Return _selectedBorderColor
        End Get
        Set(value As Color)
            _selectedBorderColor = value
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

    Public Property NormalTextColor As Color
        Get
            Return _normalTextColor
        End Get
        Set(value As Color)
            _normalTextColor = value
            UpdateAppearance()
        End Set
    End Property

    Public Property SelectedTextColor As Color
        Get
            Return _selectedTextColor
        End Get
        Set(value As Color)
            _selectedTextColor = value
            UpdateAppearance()
        End Set
    End Property

    Public Property Selected As Boolean
        Get
            Return _selected
        End Get
        Set(value As Boolean)
            _selected = value
            UpdateAppearance()
        End Set
    End Property

    Private Sub UpdateAppearance()
        ForeColor = If(_selected, _selectedTextColor, _normalTextColor)

        If _normalFont IsNot Nothing AndAlso _selectedFont IsNot Nothing Then
            Font = If(_selected, _selectedFont, _normalFont)
        End If

        Invalidate()
    End Sub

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
            If _borderThickness > 0 Then
                Dim color As Color = If(_selected, _selectedBorderColor, _borderColor)

                Using pen As New Pen(color, _borderThickness)
                    pen.Alignment = PenAlignment.Center
                    g.DrawPath(pen, path)
                End Using
            End If
        End Using

        TextRenderer.DrawText(
            g,
            Text,
            Font,
            ClientRectangle,
            ForeColor,
            TextFormatFlags.HorizontalCenter Or
            TextFormatFlags.VerticalCenter Or
            TextFormatFlags.EndEllipsis
        )
    End Sub

    Private Shared Function CreateRoundedPath(rect As RectangleF, radius As Integer) As GraphicsPath
        Dim path As New GraphicsPath()

        Dim diameter As Single = Math.Min(radius * 2, Math.Min(rect.Width, rect.Height))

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

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            If _normalFont IsNot Nothing Then _normalFont.Dispose()
            If _selectedFont IsNot Nothing Then _selectedFont.Dispose()
        End If

        MyBase.Dispose(disposing)
    End Sub
End Class
