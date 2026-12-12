
Imports System.Drawing
Imports System.Windows.Forms

Public Class AdditionButtonClone
    Inherits RoundedSubCategoryButton

    Public Event Toggled(button As AdditionButtonClone)

    Public ReadOnly Property AdditionName As String
    Public ReadOnly Property Price As Double

    Public Property IsOn As Boolean
        Get
            Return Selected
        End Get
        Set(value As Boolean)
            Selected = value
        End Set
    End Property

    Public Sub New(
        template As RoundedSubCategoryButton,
        additionName As String,
        price As Double,
        Optional initialState As Boolean = False
    )

        ' Copy standard Button properties
        Me.Name = additionName
        Me.Size = template.Size
        Me.MinimumSize = template.MinimumSize
        Me.MaximumSize = template.MaximumSize
        Me.Margin = template.Margin
        Me.Padding = template.Padding
        Me.Font = template.Font
        Me.TextAlign = template.TextAlign
        Me.AutoSize = template.AutoSize
        Me.Anchor = template.Anchor
        Me.Dock = template.Dock
        Me.Cursor = template.Cursor
        Me.Visible = True
        Me.Enabled = True

        ' Copy RoundedSubCategoryButton appearance
        Me.BorderColor = template.BorderColor
        Me.SelectedBorderColor = template.SelectedBorderColor
        Me.BorderThickness = template.BorderThickness
        Me.CornerRadius = template.CornerRadius
        Me.NormalTextColor = template.NormalTextColor
        Me.SelectedTextColor = template.SelectedTextColor

        ' Store addition information
        Me.AdditionName = additionName
        Me.Price = price

        ' ====================================================
        ' DISPLAY ADDITION NAME WITH PRICE
        ' ====================================================
        If price > 0 Then

            Me.Text = $"{additionName} (+₱{price:0.00})"

        ElseIf price < 0 Then

            Me.Text = $"{additionName} (-₱{Math.Abs(price):0.00})"

        Else

            Me.Text = additionName

        End If

        ' Set initial selection state
        Me.Selected = initialState

        ' Independent toggle
        AddHandler Me.Click, AddressOf ToggleButton

    End Sub

    ' ========================================================
    ' TOGGLE ADDITION
    ' ========================================================
    Private Sub ToggleButton(sender As Object, e As EventArgs)

        Selected = Not Selected

        ' Notify BuyPanel to recalculate total
        RaiseEvent Toggled(Me)

    End Sub

End Class
