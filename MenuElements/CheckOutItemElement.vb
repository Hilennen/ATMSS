Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

' ============================================================
' CLONE: CheckoutFooditem (one ordered food line inside the checkout panel)
' Controls are found by Tag: ItemName, Icon, AdditionList, Price, Count, MinusCount, AddCount
' Pressing minus at 1 asks the checkout panel to remove the line.
' ============================================================
Public Class CheckOutItemClone
    Inherits Panel

    Public Event QuantityChanged(sender As CheckOutItemClone)
    Public Event RemoveRequested(sender As CheckOutItemClone)

    Public ReadOnly Property CartKey As String

    Private ReadOnly cartLine As CartItem
    Private ReadOnly lblCount As Label
    Private ReadOnly lblPrice As Label

    Public Sub New(template As Control, cartKey As String, cartLine As CartItem)
        CopyProperties(template, Me)
        For Each child As Control In template.Controls
            Controls.Add(CloneControl(child))
        Next

        Me.CartKey = cartKey
        Me.cartLine = cartLine

        Dim nameLbl = RequireByTag(Of Label)(Me, "ItemName")
        lblCount = RequireByTag(Of Label)(Me, "Count")
        lblPrice = RequireByTag(Of Label)(Me, "Price")
        Dim minusBtn = RequireByTag(Of PictureBox)(Me, "MinusCount")
        Dim plusBtn = RequireByTag(Of PictureBox)(Me, "AddCount")

        nameLbl.Text = If(String.IsNullOrEmpty(cartLine.Name), cartKey, cartLine.Name)

        ' icon
        Dim pic As PictureBox = TryCast(FindByTag(Me, "Icon"), PictureBox)
        If pic IsNot Nothing Then
            Dim icon As Image = LoadIcon(cartLine.Item.Icon)
            If icon IsNot Nothing Then
                pic.SizeMode = PictureBoxSizeMode.Zoom
                pic.Image = icon
            End If
        End If

        ' additions that were switched on, with their price
        Dim additionLbl As Label = TryCast(FindByTag(Me, "AdditionList"), Label)
        If additionLbl IsNot Nothing Then
            Dim parts As New List(Of String)()
            For Each a In cartLine.Item.Additions
                If a.Value.ToAdd Then
                    parts.Add(If(a.Value.Price > 0, $"{a.Key} (+₱{a.Value.Price:0.00})", a.Key))
                End If
            Next
            additionLbl.AutoEllipsis = True
            additionLbl.Text = String.Join(", ", parts)
        End If

        StyleStepButton(minusBtn, "-")
        StyleStepButton(plusBtn, "+")
        HookClick(minusBtn, New EventHandler(Sub(s, e) ChangeCount(-1)))
        HookClick(plusBtn, New EventHandler(Sub(s, e) ChangeCount(1)))

        ShowValues()
    End Sub

    Private Sub ChangeCount(delta As Integer)
        Dim newQty As Integer = Math.Min(99, cartLine.Quantity + delta)
        If newQty <= 0 Then
            RaiseEvent RemoveRequested(Me)       ' reached 0 -> the panel removes this line
            Return
        End If
        cartLine.Quantity = newQty
        ShowValues()
        RaiseEvent QuantityChanged(Me)
    End Sub

    Private Sub ShowValues()
        lblCount.Text = cartLine.Quantity.ToString()
        lblPrice.Text = $"₱{addprice(cartLine.Item) * cartLine.Quantity:0.00}"
    End Sub

    ' Draws a circle with a + or - on the picture while the designer picture has no image
    Private Sub StyleStepButton(pic As PictureBox, symbol As String)
        pic.Cursor = Cursors.Hand
        AddHandler pic.Paint,
            Sub(s As Object, e As PaintEventArgs)
                If pic.Image IsNot Nothing Then Return
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
                Using pen As New Pen(Color.Gray, 2)
                    e.Graphics.DrawEllipse(pen, 1, 1, pic.Width - 3, pic.Height - 3)
                End Using
                Using f As New Font("Arial", 18.0F, FontStyle.Bold)
                    TextRenderer.DrawText(e.Graphics, symbol, f, pic.ClientRectangle, Color.Black,
                                          TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
                End Using
            End Sub
    End Sub
End Class