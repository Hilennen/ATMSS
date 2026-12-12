Imports System.Drawing
Imports System.Globalization
Imports System.Windows.Forms

Public Class Transferform2
    Private Sub Transferform2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        PopulateReceipt()
    End Sub

    Private Sub PopulateReceipt()
        Dim receiptPanel As FlowLayoutPanel = TryCast(FindControlByTagOrName(Me, "RecieptBox"), FlowLayoutPanel)
        If receiptPanel Is Nothing Then receiptPanel = RecieptBox
        If receiptPanel Is Nothing Then Return

        receiptPanel.Controls.Clear()
        receiptPanel.FlowDirection = FlowDirection.TopDown
        receiptPanel.WrapContents = False
        receiptPanel.AutoScroll = True

        Dim receipt As AtmTransferReceipt = LastTransferReceipt
        If receipt Is Nothing Then
            AddReceiptLine(receiptPanel, "Transfer receipt information is unavailable.", False)
            Return
        End If

        Dim transactionDate As DateTime
        Dim dateText As String = receipt.DateTime
        If DateTime.TryParse(receipt.DateTime, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, transactionDate) Then
            dateText = transactionDate.ToLocalTime().ToString("yyyy-MM-dd HH:mm", CultureInfo.CurrentCulture)
        End If

        AddReceiptLine(receiptPanel, "Date and time: " & dateText, False)
        AddReceiptLine(receiptPanel, "Transaction type: Transfer", False)
        AddReceiptLine(receiptPanel, "Transfer amount and fee: " & Peso(receipt.Amount) & " | Fee: " & Peso(receipt.Fee), False)
        AddReceiptLine(receiptPanel, "Sender information: " & MaskName(receipt.SenderName) & " | " & MaskAccount(receipt.SenderAccountNumber), True)
        AddReceiptLine(receiptPanel, "Recipient information: " & MaskName(receipt.RecipientName) & " | " & MaskAccount(receipt.RecipientAccountNumber), True)
        AddReceiptLine(receiptPanel, "Remaining balance: " & Peso(receipt.RemainingBalance), False)
    End Sub

    Private Sub AddReceiptLine(parent As FlowLayoutPanel, value As String, emphasize As Boolean)
        Dim line As New TextBox With {
            .Text = value,
            .ReadOnly = True,
            .BorderStyle = BorderStyle.None,
            .BackColor = parent.BackColor,
            .ForeColor = Color.Black,
            .Font = New Font("Microsoft Sans Serif", If(emphasize, 9.0F, 9.0F), If(emphasize, FontStyle.Bold, FontStyle.Regular)),
            .Width = Math.Max(180, parent.ClientSize.Width - 28),
            .Height = 42,
            .Multiline = True,
            .WordWrap = True,
            .TabStop = False
        }
        parent.Controls.Add(line)
    End Sub

    Private Function MaskAccount(accountNumber As String) As String
        If String.IsNullOrEmpty(accountNumber) Then Return "Account: unavailable"
        Dim visibleDigits As Integer = Math.Min(4, accountNumber.Length)
        Return "Account: " & New String("*"c, accountNumber.Length - visibleDigits) & accountNumber.Substring(accountNumber.Length - visibleDigits)
    End Function

    Private Function MaskName(accountName As String) As String
        If String.IsNullOrWhiteSpace(accountName) Then Return "Account holder"
        Dim masked As New System.Text.StringBuilder()
        For Each character As Char In accountName
            If Char.IsWhiteSpace(character) Then
                masked.Append(character)
            ElseIf masked.Length = 0 OrElse Char.IsWhiteSpace(accountName(Math.Max(0, masked.Length - 1))) Then
                masked.Append(character)
            Else
                masked.Append("*"c)
            End If
        Next
        Return masked.ToString()
    End Function

    Private Function Peso(amount As Decimal) As String
        Return ChrW(&H20B1) & amount.ToString("#,##0.00", CultureInfo.InvariantCulture)
    End Function

    Private Function FindControlByTagOrName(parent As Control, key As String) As Control
        For Each child As Control In parent.Controls
            If String.Equals(Convert.ToString(child.Tag), key, StringComparison.OrdinalIgnoreCase) OrElse
               String.Equals(child.Name, key, StringComparison.OrdinalIgnoreCase) Then Return child
            Dim nested As Control = FindControlByTagOrName(child, key)
            If nested IsNot Nothing Then Return nested
        Next
        Return Nothing
    End Function

    Private Sub BackButton_Click(sender As Object, e As EventArgs) Handles BackButton.Click
        Dim form As New Form2()
        SwitchForm(Me, form)
    End Sub
End Class