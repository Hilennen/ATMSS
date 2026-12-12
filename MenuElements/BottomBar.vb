
Imports System.Drawing
Imports System.Windows.Forms

' ============================================================
' BottomBar: wires the buttons of the bottom panel on Form2
' ============================================================
Public Module BottomBar

    ' Duration of the cart price animation (milliseconds)
    Private Const CartTweenDuration As Integer = 400

    ' ============================================================
    ' BOTTOM BAR BUTTONS
    ' ============================================================
    Public Sub WireBottomButtons(host As Control)

        WireButton(host, "StartOver",
                   {"StartOver", "StartOverButton", "StartOverBtn"},
                   Sub() ShowConfirmMenu())

        WireButton(host, "Accessibility",
                   {"Accessibility", "AccessibilityButton", "AccessibilityBtn"},
                   Sub()
                       MessageBox.Show(
                           "Accessibility options are currently unavailable.",
                           "Unavailable",
                           MessageBoxButtons.OK,
                           MessageBoxIcon.Information
                       )
                   End Sub)

        WireButton(host, "Coupon",
                   {"Coupon", "CouponButton", "CouponBtn"},
                   Sub() ShowCouponMenu())

        WireButton(host, "CheckoutButton",
                   {"CheckoutButton", "CheckOut", "CheckOutBtn"},
                   Sub() ShowCheckOutPanel())

        WireCartPrice(host)

    End Sub

    ' ============================================================
    ' WIRE BUTTON
    ' ============================================================
    Private Sub WireButton(
        host As Control,
        tag As String,
        names As String(),
        action As Action,
        Optional rounded As Boolean = True
    )

        Dim target As Control = FindByTag(host, tag)

        If target Is Nothing Then
            For Each n In names
                Dim found = host.Controls.Find(n, True)

                If found.Length > 0 Then
                    target = found(0)
                    Exit For
                End If
            Next
        End If

        If target Is Nothing Then
            AppLog.Write(
                $"WireButton: nothing tagged or named '{tag}' on '{host.Name}' - not wired"
            )
            Return
        End If

        ' Replace with a rounded button
        If rounded Then
            Dim btn As RoundedActionButton =
                ReplaceWithRoundedButton(target, tag)

            If btn IsNot Nothing Then
                target = btn
            End If
        End If

        HookClick(
            target,
            New EventHandler(Sub(s, e) action())
        )

        AppLog.Write(
            $"WireButton: '{tag}' wired to control '{target.Name}'"
        )

    End Sub

    ' ============================================================
    ' CART PRICE WITH TWEEN ANIMATION
    ' ============================================================
    Private Sub WireCartPrice(host As Control)

        Dim lbl As Label =
            TryCast(FindByTagOrName(host, "CartPrice"), Label)

        If lbl Is Nothing Then
            AppLog.Write(
                $"WireCartPrice: no label tagged or named 'CartPrice' on '{host.Name}'"
            )
            Return
        End If

        ' The currently displayed animated value
        Dim displayedPrice As Single =
            CSng(CalculateGrandTotal())

        ' Used to prevent older animations from changing the label
        Dim animationVersion As Integer = 0

        ' Display initial value without animation
        lbl.Text = $"₱{displayedPrice:0.00}"

        ' Update whenever cart contents or coupons change
        Dim refresh As Action =
            Sub()

                If lbl.IsDisposed Then Return

                Dim targetPrice As Single =
                    CSng(CalculateGrandTotal())

                ' Skip animation if there is no price change
                If Math.Abs(targetPrice - displayedPrice) < 0.001F Then
                    lbl.Text = $"₱{targetPrice:0.00}"
                    Return
                End If

                ' Invalidate any previous animation
                animationVersion += 1

                Dim thisVersion As Integer = animationVersion
                Dim startPrice As Single = displayedPrice

                ' Start the tween
                Dim animationTask = TweenValue(
                    startPrice,
                    targetPrice,
                    CartTweenDuration,
                    Sub(value)

                        If lbl.IsDisposed Then Return

                        ' Ignore an outdated tween
                        If thisVersion <> animationVersion Then Return

                        displayedPrice = value

                        lbl.Text = $"₱{value:0.00}"

                    End Sub,
                    EasingStyle.Sine
                )

            End Sub

        AddHandler CartChanged,
            Sub()
                If lbl.IsDisposed Then Return

                If lbl.InvokeRequired Then
                    lbl.BeginInvoke(
                        New MethodInvoker(Sub() refresh())
                    )
                Else
                    refresh()
                End If
            End Sub

        AppLog.Write(
            $"WireCartPrice: '{lbl.Name}' follows the cart total with tween animation"
        )

    End Sub

End Module
