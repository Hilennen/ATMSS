
Imports System.Drawing
Imports System.Windows.Forms

' ============================================================
' CLONE: BuyPanel (the pop-up shown when a menu item is clicked)
' Controls are found by Tag:
' ItemName, ItemImage, Count, MinusCount, AddCount,
' AddCartButton, CancelButton, TotalPrice,
' AdditionsPanel (or SubCategoryFlowPanel)
' ============================================================
Public Class BuyPanelClone
    Inherits FlowLayoutPanel

    Private ReadOnly itemName As String
    Private ReadOnly item As MenuItem
    Private ReadOnly selections As New Dictionary(Of String, Boolean)()
    Private ReadOnly lblCount As Label
    Private ReadOnly lblAddCart As Label
    Private ReadOnly lblTotalPrice As Label

    Private _count As Integer = 1

    Public Sub New(template As FlowLayoutPanel,
                   additionTemplate As RoundedSubCategoryButton,
                   itemName As String,
                   data As MenuItem)

        CopyProperties(template, Me)

        For Each child As Control In template.Controls
            Dim built As Control = CloneControl(child)
            Controls.Add(built)
            SetFlowBreak(built, template.GetFlowBreak(child))
        Next

        Me.itemName = itemName
        Me.item = data

        ' --- find everything by Tag ---
        Dim nameLbl = RequireByTag(Of Label)(Me, "ItemName")
        lblCount = RequireByTag(Of Label)(Me, "Count")
        lblTotalPrice = RequireByTag(Of Label)(Me, "TotalPrice")

        Dim minusBtn = RequireByTag(Of Control)(Me, "MinusCount")
        Dim plusBtn = RequireByTag(Of Control)(Me, "AddCount")
        Dim addCartBtn = RequireByTag(Of Control)(Me, "AddCartButton")
        Dim cancelBtn = RequireByTag(Of Control)(Me, "CancelButton")

        nameLbl.Text = itemName

        ' --- item picture ---
        Dim imgBox As PictureBox =
            TryCast(FindByTag(Me, "ItemImage"), PictureBox)

        If imgBox Is Nothing Then
            imgBox = FindUntaggedPicture(Me)
        End If

        If imgBox IsNot Nothing Then
            Dim icon As Image = LoadIcon(data.Icon)

            If icon IsNot Nothing Then
                imgBox.SizeMode = PictureBoxSizeMode.Zoom
                imgBox.Image = icon
            End If
        End If

        ' --- button texts ---
        lblAddCart = FindFirst(Of Label)(addCartBtn)

        Dim cancelLbl = FindFirst(Of Label)(cancelBtn)
        If cancelLbl IsNot Nothing Then
            cancelLbl.Text = "Cancel"
        End If

        ' --- additions ---
        Dim box As FlowLayoutPanel =
            TryCast(FindByTag(Me, "AdditionsPanel"), FlowLayoutPanel)

        If box Is Nothing Then
            box = TryCast(
                FindByTag(Me, "SubCategoryFlowPanel"),
                FlowLayoutPanel
            )
        End If

        AppLog.Write(
            "BuyPanel: additions count = " & data.Additions.Count
        )

        If data.Additions.Count = 0 Then

            If box IsNot Nothing Then
                box.Visible = False
            End If

        ElseIf box Is Nothing Then

            AppLog.Write(
                "BuyPanel ERROR: No AdditionsPanel or SubCategoryFlowPanel found"
            )

        Else

            AppLog.Write("BuyPanel: addition container found")
            AppLog.Write("  Container bounds: " & box.Bounds.ToString())
            AppLog.Write("  Container visible: " & box.Visible.ToString())
            AppLog.Write("  Template visible: " & additionTemplate.Visible.ToString())
            AppLog.Write("  Template size: " & additionTemplate.Size.ToString())

            box.Visible = True
            box.Enabled = True
            box.Controls.Clear()

            For Each a In data.Additions

                Dim btn As New AdditionButtonClone(
                    additionTemplate,
                    a.Key,
                    a.Value.Price,
                    a.Value.ToAdd
                )

                selections(a.Key) = a.Value.ToAdd

                AddHandler btn.Toggled,
                    Sub(b As AdditionButtonClone)

                        selections(b.AdditionName) = b.IsOn

                        ' Refresh total whenever an addition changes
                        UpdateTotal()

                    End Sub

                box.Controls.Add(btn)

                AppLog.Write(
                    $"  Added addition '{a.Key}': " &
                    $"Visible={btn.Visible}, " &
                    $"Size={btn.Size}, " &
                    $"Selected={btn.IsOn}"
                )

            Next

            box.PerformLayout()
            box.Refresh()

            AppLog.Write(
                "BuyPanel: addition buttons created = " &
                box.Controls.Count
            )

        End If

        ' --- clicks ---
        HookClick(
            minusBtn,
            New EventHandler(Sub(s, e) ChangeCount(-1))
        )

        HookClick(
            plusBtn,
            New EventHandler(Sub(s, e) ChangeCount(1))
        )

        HookClick(
            addCartBtn,
            New EventHandler(Sub(s, e) ConfirmPurchase())
        )

        HookClick(
            cancelBtn,
            New EventHandler(Sub(s, e) CloseMe())
        )

        ' Set initial price and quantity
        UpdateTotal()

    End Sub

    ' ============================================================
    ' QUANTITY
    ' ============================================================
    Private Sub ChangeCount(delta As Integer)

        _count = Math.Max(1, Math.Min(99, _count + delta))

        UpdateTotal()

    End Sub

    ' ============================================================
    ' PRICE CALCULATION
    ' Base price + selected additions, multiplied by quantity
    ' ============================================================
    Private Function CurrentTotal() As Double

        Dim unit As Double = item.Price

        For Each a In item.Additions

            Dim isOn As Boolean = False

            If selections.TryGetValue(a.Key, isOn) AndAlso isOn Then
                unit += a.Value.Price
            End If

        Next

        Return unit * _count

    End Function

    ' ============================================================
    ' UPDATE TOTAL
    ' Refreshes quantity, TotalPrice label, and Add to Cart text
    ' ============================================================
    Private Sub UpdateTotal()

        lblCount.Text = _count.ToString()

        Dim total As Double = CurrentTotal()

        ' Update the TotalPrice label
        lblTotalPrice.Text = $"₱{total:0.00}"

        ' Update the Add to Cart button label
        If lblAddCart IsNot Nothing Then
            lblAddCart.Text = $"Add to Cart  ₱{total:0.00}"
        End If

    End Sub

    ' ============================================================
    ' ADD TO CART
    ' ============================================================
    Private Sub ConfirmPurchase()

        AppLog.Write(
            $"BuyPanel: add to cart '{itemName}' x{_count}"
        )

        AddToCart(itemName, item, _count, selections)

        CloseMe()

    End Sub

    ' ============================================================
    ' CLOSE BUY PANEL
    ' ============================================================
    Public Sub CloseMe()

        If CurrentBuyPanel Is Me Then
            CurrentBuyPanel = Nothing
        End If

        Dim host As Control = Parent

        If host Is Nothing Then
            Dispose()
            Return
        End If

        host.Controls.Remove(Me)

        ' Dispose after the click has finished
        If host.IsHandleCreated Then
            host.BeginInvoke(
                New MethodInvoker(Sub() Dispose())
            )
        Else
            Dispose()
        End If

    End Sub

End Class
