Imports System.Drawing
Imports System.IO
Imports System.Security.Policy
Imports System.Threading.Tasks
Imports System.Windows.Forms

' ============================================================
' Payment: checkout -> PaymentPanel -> (CreditPopup / QRPopup) -> DonePanel
'
'   BeginPayment()  call this when the checkout is confirmed
'
' Templates are found in Rs by their Tag:
'   PaymentPanel : CreditButton, GCashButton, MayaButton, CounterButton (every control with
'                  that Tag counts as the button), CancelButton (Back), TotalPrice (label)
'   CreditPopup  : optional Countdown (label), optional CancelButton
'   QRPopup      : a PictureBox for the QR code, optional Countdown, optional CancelButton
'   DonePanel    : Ordernumber (label), TotalPrice (label), ReceiptFlowPanel (FlowLayoutPanel),
'                  DoneButton
' ============================================================
Public Module Payment

    ' how long the pop-ups stay before the Done screen appears
    Public Const CreditPopupSeconds As Integer = 10
    Public Const QrPopupSeconds As Integer = 10

    ' QR pictures are looked up in Resources as "GCashQR" and "MayaQR" (method name + this suffix)
    Public Const QrImageSuffix As String = "QR"

    Private currentPayment As Control = Nothing      ' the PaymentPanel on screen
    Private currentPopup As Control = Nothing        ' CreditPopup / QRPopup on screen
    Private currentDone As Control = Nothing         ' the DonePanel on screen
    Private paymentVersion As Integer = 0            ' a newer value cancels a pop-up that is counting down
    Private paymentBusy As Boolean = False           ' a pop-up is showing, ignore other buttons

    Private ReadOnly ReceiptFont As New Font("Arial", 10.0F)
    Private ReadOnly ReceiptSubFont As New Font("Arial", 9.0F)

    ' ============================================================
    ' ENTRY POINT
    ' ============================================================
    Public Sub BeginPayment()
        If PanelHost Is Nothing Then
            AppLog.Write("BeginPayment: PanelHost is Nothing (InitPanelHost not called)")
            Return
        End If
        If Cart.Items.Count = 0 Then
            MessageBox.Show("Your order is empty.", "Payment")
            Return
        End If

        Try
            CloseAllPopups()
            ClosePaymentScreens()

            Dim panel As Control = CloneTemplate("PaymentPanel")

            Dim grand As Double = CalculateGrandTotal()
            Dim totalLbl = TryCast(FindByTag(panel, "TotalPrice"), Label)
            If totalLbl IsNot Nothing Then totalLbl.Text = Money(grand)

            WireAll(panel, "CreditButton", Sub() ChoosePayment("Credit"))
            WireAll(panel, "GCashButton", Sub() ChoosePayment("GCash"))
            WireAll(panel, "MayaButton", Sub() ChoosePayment("Maya"))
            WireAll(panel, "CounterButton", Sub() ChoosePayment("Counter"))
            WireAll(panel, "CancelButton", Sub() ClosePaymentScreens())      ' "Back"

            ' PaymentPanel slides upward from the bottom
            ShowOnHost(panel)
            currentPayment = panel
            AppLog.Write($"BeginPayment: payment panel shown, total {grand:0.00}")
        Catch ex As Exception
            AppLog.Write("BeginPayment ERROR: " & ex.ToString())
            MessageBox.Show(ex.Message, "Payment")
        End Try
    End Sub

    ' Removes every payment screen (also stops a pop-up that is counting down)
    Public Sub ClosePaymentScreens()
        paymentVersion += 1
        paymentBusy = False

        RemovePopup()
        If currentPayment IsNot Nothing Then
            RemoveLater(currentPayment)
            currentPayment = Nothing
        End If
        If currentDone IsNot Nothing Then
            RemoveLater(currentDone)
            currentDone = Nothing
        End If
    End Sub

    ' ============================================================
    ' CHOOSING A PAYMENT METHOD
    ' ============================================================
    Private Sub ChoosePayment(method As String)
        If paymentBusy Then Return
        AppLog.Write($"Payment: '{method}' chosen")

        Select Case method
            Case "Counter"
                ShowDone(method)                                  ' straight to the Done screen
            Case "Credit"
                RunPopup("CreditPopup", CreditPopupSeconds, method)
            Case Else                                             ' GCash, Maya
                RunPopup("QRPopup", QrPopupSeconds, method)
        End Select
    End Sub

    ' Shows a pop-up in the middle of the screen, waits, then goes to the Done screen
    Private Async Sub RunPopup(templateTag As String, seconds As Integer, method As String)
        paymentBusy = True
        paymentVersion += 1
        Dim myVersion As Integer = paymentVersion

        Try
            Dim popup As Control = CloneTemplate(templateTag)

            ' QR pop-up: put the method's QR picture in the PictureBox (if the resource exists)
            If Not String.Equals(method, "Credit", StringComparison.OrdinalIgnoreCase) Then
                Dim pic = FindFirst(Of PictureBox)(popup)
                Dim qr As Image = LoadIcon(method & QrImageSuffix)
                If pic IsNot Nothing AndAlso qr IsNot Nothing Then
                    pic.SizeMode = PictureBoxSizeMode.Zoom
                    pic.Image = qr
                End If
            End If

            ' optional: a control tagged CancelButton inside the pop-up closes it again
            Dim cancelBtn = FindByTag(popup, "CancelButton")
            If cancelBtn IsNot Nothing Then
                HookClick(cancelBtn, New EventHandler(Sub(s, e) CancelPopup()))
            End If
            Dim countLbl = TryCast(FindByTag(popup, "Countdown"), Label)

            If currentPayment IsNot Nothing Then currentPayment.Enabled = False   ' no clicks behind it
            ShowOnHost(popup)
            currentPopup = popup

            For remaining As Integer = seconds To 1 Step -1
                If countLbl IsNot Nothing Then countLbl.Text = remaining.ToString()
                Await Task.Delay(1000)
                If myVersion <> paymentVersion Then Return        ' cancelled or closed meanwhile
            Next

            RemovePopup()
            ShowDone(method)
        Catch ex As Exception
            AppLog.Write("RunPopup ERROR: " & ex.ToString())
            RemovePopup()
            If currentPayment IsNot Nothing Then currentPayment.Enabled = True
            paymentBusy = False
            MessageBox.Show(ex.Message, "Payment")
        End Try
    End Sub

    Private Sub CancelPopup()
        paymentVersion += 1                                       ' stops the countdown
        RemovePopup()
        If currentPayment IsNot Nothing Then currentPayment.Enabled = True
        paymentBusy = False
        AppLog.Write("Payment: pop-up cancelled")
    End Sub

    Private Sub RemovePopup()
        If currentPopup Is Nothing Then Return
        Dim p As Control = currentPopup
        currentPopup = Nothing
        RemoveLater(p)
    End Sub

    ' ============================================================
    ' DONE SCREEN
    ' ============================================================
    Private Sub ShowDone(method As String)
        paymentBusy = False

        Try
            Dim done As Control = CloneTemplate("DonePanel")

            Dim number As String = NextOrderNumber()
            Dim orderLbl = TryCast(FindByTag(done, "Ordernumber"), Label)
            If orderLbl IsNot Nothing Then orderLbl.Text = number

            Dim grand As Double = CalculateGrandTotal()
            Dim totalLbl = TryCast(FindByTag(done, "TotalPrice"), Label)
            If totalLbl IsNot Nothing Then totalLbl.Text = Money(grand)

            Dim flow = TryCast(FindByTag(done, "ReceiptFlowPanel"), FlowLayoutPanel)
            If flow IsNot Nothing Then
                FillReceipt(flow, totalLbl)
            Else
                AppLog.Write("ShowDone: no FlowLayoutPanel tagged 'ReceiptFlowPanel' - receipt lines skipped")
            End If

            WireAll(done, "DoneButton", Sub() FinishOrder())

            If currentPayment IsNot Nothing Then
                RemoveLater(currentPayment)
                currentPayment = Nothing
            End If
            ' Only DonePanel slides from the right
            ShowOnHost(done, fromRight:=True)
            currentDone = done

            AppLog.Write($"Payment: order {number} paid by {method}, total {grand:0.00}, {Cart.Items.Count} line(s)")
        Catch ex As Exception
            AppLog.Write("ShowDone ERROR: " & ex.ToString())
            MessageBox.Show(ex.Message, "Done screen")
        End Try
    End Sub

    ' "Done" pressed: clear the order and return to Form1
    Private Sub FinishOrder()
        AppLog.Write("Payment: Done pressed, starting a new order")
        ClosePaymentScreens()
        StartOver()
    End Sub

    ' ---------------- receipt ----------------
    ' one row per cart line (with its toggled additions underneath), then the coupons
    Private Sub FillReceipt(flow As FlowLayoutPanel, totalLbl As Label)
        flow.AutoSize = False
        flow.FlowDirection = FlowDirection.TopDown
        flow.WrapContents = False
        flow.AutoScroll = True                                    ' long orders scroll
        If totalLbl IsNot Nothing Then
            flow.Height = Math.Max(80, totalLbl.Top - flow.Top - 8)   ' stop above the Total label
        End If

        For Each kv In Cart.Items
            Dim cartLine As CartItem = kv.Value
            Dim itemName As String = If(String.IsNullOrEmpty(cartLine.Name), kv.Key, cartLine.Name)
            Dim lineTotal As Double = addprice(cartLine.Item) * cartLine.Quantity

            AddReceiptLine(flow, $"{cartLine.Quantity} x {itemName}", Money(lineTotal), False)
            For Each a In cartLine.Item.Additions
                If a.Value.ToAdd Then AddReceiptLine(flow, "   + " & a.Key, "", True)
            Next
        Next

        ' coupon lines, in the same order the total is worked out: multipliers first, then flat
        Dim running As Double = CalculateTotal()
        For Each c In Cart.Coupons
            If IsMultiplier(c.Value) Then
                Dim reduced As Double = running * c.Value.Price
                AddReceiptLine(flow, "Coupon " & c.Key, Money(reduced - running), False)
                running = reduced
            End If
        Next
        For Each c In Cart.Coupons
            If Not IsMultiplier(c.Value) Then
                Dim cut As Double = Math.Min(c.Value.Price, Math.Max(0, running))
                AddReceiptLine(flow, "Coupon " & c.Key, Money(-cut), False)
                running -= cut
            End If
        Next
    End Sub

    Private Sub AddReceiptLine(flow As FlowLayoutPanel, left As String, cost As String, isSub As Boolean)
        Dim textFont As Font = If(isSub, ReceiptSubFont, ReceiptFont)
        Dim textColor As Color = If(isSub, Color.DimGray, Color.Black)

        ' leave room for the scroll bar so a horizontal one never appears
        Dim rowWidth As Integer = Math.Max(120, flow.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 6)
        Dim costWidth As Integer = If(String.IsNullOrEmpty(cost), 0, TextRenderer.MeasureText(cost, textFont).Width + 8)

        ' long names wrap onto more lines
        Dim nameSize As Size = TextRenderer.MeasureText(left, textFont,
                                                       New Size(Math.Max(40, rowWidth - costWidth - 4), 0),
                                                       TextFormatFlags.WordBreak)
        Dim rowHeight As Integer = Math.Max(textFont.Height + 2, nameSize.Height + 2)

        Dim row As New Panel With {.Width = rowWidth, .Height = rowHeight, .Margin = New Padding(0, 0, 0, 1)}

        ' the name fills the row and the cost sits on the right (Fill is added first, so it docks last)
        Dim nameLbl As New Label With {
            .Text = left, .Font = textFont, .ForeColor = textColor,
            .AutoSize = False, .Dock = DockStyle.Fill, .UseMnemonic = False
        }
        Dim costLbl As New Label With {
            .Text = cost, .Font = textFont, .ForeColor = textColor,
            .AutoSize = False, .Dock = DockStyle.Right, .Width = costWidth,
            .TextAlign = ContentAlignment.TopRight, .UseMnemonic = False
        }
        row.Controls.Add(nameLbl)
        row.Controls.Add(costLbl)
        flow.Controls.Add(row)
    End Sub

    ' ---------------- order number (001-999, kept between runs) ----------------
    Private Function NextOrderNumber() As String
        Dim counterFile As String = System.IO.Path.Combine(Application.StartupPath, "order_number.txt")
        Dim n As Integer = 0

        Try
            If File.Exists(counterFile) Then Integer.TryParse(File.ReadAllText(counterFile).Trim(), n)
        Catch
            ' start again from 0
        End Try

        n = If(n < 0 OrElse n >= 999, 1, n + 1)

        Try
            File.WriteAllText(counterFile, n.ToString())
        Catch
            ' the number still shows, it just won't survive a restart
        End Try
        Return n.ToString("000")
    End Function

    ' ============================================================
    ' SMALL HELPERS
    ' ============================================================
    Private Function Money(amount As Double) As String
        If amount < 0 Then Return "-₱" & (-amount).ToString("0.00")
        Return "₱" & amount.ToString("0.00")
    End Function

    ' A copy of the Rs template that carries this Tag (the Rs field names don't matter)
    Private Function CloneTemplate(tag As String) As Control
        Dim template As Control = FindByTag(Rs, tag)
        If template Is Nothing Then
            Throw New InvalidOperationException($"Rs has no control tagged '{tag}'.")
        End If
        Return CloneControl(template)
    End Function

    ' Centered on the host, on top of everything else

    Private Sub ShowOnHost(
    c As Control,
    Optional fromRight As Boolean = False
)

        ShowAnimatedPopup(
        PanelHost,
        c,
        fromRight
    )

    End Sub


    ' Removes now, disposes after the click that triggered this has finished
    Private Sub RemoveLater(c As Control)
        Dim host As Control = c.Parent
        If host Is Nothing Then
            c.Dispose()
            Return
        End If
        host.Controls.Remove(c)
        If host.IsHandleCreated Then
            host.BeginInvoke(New MethodInvoker(Sub() c.Dispose()))
        Else
            c.Dispose()
        End If
    End Sub

    ' Every control inside parent that has this Tag (labels and pictures laid over a button
    ' are often tagged the same as the button, so all of them must react)
    Private Sub CollectByTag(parent As Control, tag As String, result As List(Of Control))
        For Each c As Control In parent.Controls
            If String.Equals(TryCast(c.Tag, String), tag, StringComparison.OrdinalIgnoreCase) Then result.Add(c)
            CollectByTag(c, tag, result)
        Next
    End Sub

    Private Sub WireAll(parent As Control, tag As String, action As Action)
        Dim found As New List(Of Control)()
        CollectByTag(parent, tag, found)

        If found.Count = 0 Then
            AppLog.Write($"Payment: nothing tagged '{tag}' inside '{parent.Name}' - not wired")
            Return
        End If

        For Each c In found
            HookClick(c, New EventHandler(Sub(s, e) action()))
        Next
    End Sub

End Module