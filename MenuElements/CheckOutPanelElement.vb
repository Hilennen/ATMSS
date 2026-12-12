Imports System.Drawing
Imports System.Windows.Forms

' ============================================================
' CLONE: CheckOutPanel (shown from the checkout button)
'   ItemList (FlowLayoutPanel)  -> one CheckOutItemClone per cart line
'   CostList (FlowLayoutPanel)  -> one CostLine per value (Subtotal, each coupon)
'   footer: total value label (tag TotalValue, or the right-aligned label tagged ItemName),
'           ConfirmButton + CancelButton (swapped for RoundedActionButtons)
' Cancel only closes the panel - the order stays in Cart. Confirm does nothing yet.
' ============================================================
Public Class CheckOutPanelClone
    Inherits Panel

    Private ReadOnly itemList As FlowLayoutPanel
    Private ReadOnly costList As FlowLayoutPanel
    Private ReadOnly totalLbl As Label
    Private ReadOnly foodTemplate As Control
    Private ReadOnly costTemplate As Control
    Private emptyLbl As Label

    Public Sub New(template As Control, foodTemplate As Control, costTemplate As Control)
        CopyProperties(template, Me)
        For Each child As Control In template.Controls
            Controls.Add(CloneControl(child))
        Next

        Me.foodTemplate = foodTemplate
        Me.costTemplate = costTemplate

        itemList = RequireByTag(Of FlowLayoutPanel)(Me, "ItemList")
        costList = RequireByTag(Of FlowLayoutPanel)(Me, "CostList")
        For Each lst In {itemList, costList}
            lst.FlowDirection = FlowDirection.TopDown
            lst.WrapContents = False
        Next

        Dim footer As Control = costList.Parent       ' the panel holding CostList, Total and the buttons

        ' total value label
        totalLbl = TryCast(FindByTag(footer, "TotalValue"), Label)
        If totalLbl Is Nothing Then
            For Each c As Control In footer.Controls
                If TypeOf c Is Label AndAlso
                   String.Equals(TryCast(c.Tag, String), "ItemName", StringComparison.OrdinalIgnoreCase) Then
                    totalLbl = DirectCast(c, Label)
                    Exit For
                End If
            Next
        End If
        If totalLbl Is Nothing Then
            Throw New InvalidOperationException("CheckOutPanel needs a Label tagged 'TotalValue' next to CostList.")
        End If

        ' title label of the header part (the panel that is neither the list nor the footer)
        For Each c As Control In Controls
            If c Is itemList OrElse c Is footer Then Continue For
            Dim title As Label = TryCast(FindByTag(c, "ItemName"), Label)
            If title IsNot Nothing Then
                title.Text = "Your Order"
                Exit For
            End If
        Next

        ' Confirm / Cancel become RoundedActionButtons (look comes from Data.json ActionButtons)
        Dim confirmBtn = ReplaceWithRoundedButton(RequireByTag(Of Control)(footer, "ConfirmButton"), "CheckOutConfirm")
        Dim cancelBtn = ReplaceWithRoundedButton(RequireByTag(Of Control)(footer, "CancelButton"), "CheckOutCancel")
        HookClick(confirmBtn, New EventHandler(Sub(s, e) BeginPayment()))
        HookClick(cancelBtn, New EventHandler(Sub(s, e) CloseAllPopups()))

        BuildItems()
        RebuildCosts()
    End Sub

    ' ---------------- food lines ----------------
    Private Sub BuildItems()
        itemList.SuspendLayout()
        For Each entry In Cart.Items
            Dim it As New CheckOutItemClone(foodTemplate, entry.Key, entry.Value)
            ' leave room for the scroll bar so no horizontal bar appears
            it.Width = Math.Min(foodTemplate.Width,
                                itemList.Width - SystemInformation.VerticalScrollBarWidth - it.Margin.Horizontal - 2)
            AddHandler it.QuantityChanged, Sub(x As CheckOutItemClone) CartEdited()
            AddHandler it.RemoveRequested, AddressOf OnRemoveRequested
            itemList.Controls.Add(it)
        Next
        itemList.ResumeLayout(True)
        UpdateEmptyState()
    End Sub

    Private Sub OnRemoveRequested(item As CheckOutItemClone)
        Cart.Items.Remove(item.CartKey)
        AppLog.Write($"CheckOut: '{item.CartKey}' reached 0 and was removed from the cart")
        itemList.Controls.Remove(item)
        ' dispose after the click that started this has finished
        If IsHandleCreated Then
            BeginInvoke(New MethodInvoker(Sub() item.Dispose()))
        Else
            item.Dispose()
        End If
        UpdateEmptyState()
        CartEdited()
    End Sub

    ' a count changed or a line was removed: refresh the cost lines and the CartPrice label
    Private Sub CartEdited()
        RebuildCosts()
        NotifyCartChanged()
    End Sub

    Private Sub UpdateEmptyState()
        If Cart.Items.Count = 0 AndAlso emptyLbl Is Nothing Then
            emptyLbl = New Label With {
                .AutoSize = True,
                .Font = New Font("Arial", 15.0F),
                .Text = "Your cart is empty.",
                .Margin = New Padding(20)
            }
            itemList.Controls.Add(emptyLbl)
        End If
    End Sub

    ' ---------------- cost lines ----------------
    Private Sub RebuildCosts()
        costList.SuspendLayout()
        For i As Integer = costList.Controls.Count - 1 To 0 Step -1
            Dim c = costList.Controls(i)
            costList.Controls.RemoveAt(i)
            c.Dispose()
        Next

        Dim running As Double = CalculateTotal()
        AddCostLine("Subtotal", $"₱{running:0.00}")

        ' same order as CalculateGrandTotal: multipliers first, then flat amounts
        For Each kv In Cart.Coupons
            If Not IsMultiplier(kv.Value) Then Continue For
            Dim after As Double = running * kv.Value.Price
            Dim off As Double = running - after
            running = after
            Dim label As String = If(kv.Value.Price >= 0 AndAlso kv.Value.Price < 1,
                                     $"Coupon {kv.Key} ({(1 - kv.Value.Price) * 100:0.##}% off)",
                                     $"Coupon {kv.Key} (×{kv.Value.Price:0.##})")
            AddCostLine(label, $"-₱{off:0.00}")
        Next
        For Each kv In Cart.Coupons
            If IsMultiplier(kv.Value) Then Continue For
            Dim off As Double = Math.Min(kv.Value.Price, running)
            running -= off
            AddCostLine($"Coupon {kv.Key}", $"-₱{off:0.00}")
        Next

        costList.ResumeLayout(True)
        totalLbl.Text = $"₱{CalculateGrandTotal():0.00}"
    End Sub

    Private Sub AddCostLine(name As String, value As String)
        Dim row As Control = CloneControl(costTemplate)
        Dim nameLbl = RequireByTag(Of Label)(row, "Name")
        Dim costLbl = RequireByTag(Of Label)(row, "Cost")
        nameLbl.Text = name
        costLbl.Text = value

        row.Width = Math.Min(costTemplate.Width,
                             costList.Width - SystemInformation.VerticalScrollBarWidth - row.Margin.Horizontal - 2)
        costLbl.Left = row.Width - costLbl.Width        ' keep the amount flush with the right edge
        costList.Controls.Add(row)
    End Sub
End Class