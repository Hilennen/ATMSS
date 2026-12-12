Imports System.Globalization

Public Class TransferForm
    Private _normalizingText As Boolean

    Private Sub TransferForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AttachAddButtonHandlers(Me)
    End Sub

    Private Sub AttachAddButtonHandlers(parent As Control)
        For Each child As Control In parent.Controls
            Dim button As Button = TryCast(child, Button)
            If button IsNot Nothing AndAlso String.Equals(Convert.ToString(button.Tag), "AddButton", StringComparison.OrdinalIgnoreCase) Then
                RemoveHandler button.Click, AddressOf AddButton_Click
                AddHandler button.Click, AddressOf AddButton_Click
            End If
            If child.HasChildren Then AttachAddButtonHandlers(child)
        Next
    End Sub

    Private Sub AddButton_Click(sender As Object, e As EventArgs)
        Dim button As Button = TryCast(sender, Button)
        If button Is Nothing Then Return

        Dim adjustment As Decimal
        If Not Decimal.TryParse(button.Text.Trim(), NumberStyles.Number Or NumberStyles.AllowLeadingSign,
                                CultureInfo.InvariantCulture, adjustment) Then
            OutputLabel2.Text = "The button value is not a valid amount."
            Return
        End If

        Dim currentAmount As Decimal = 0D
        If Not String.IsNullOrWhiteSpace(TransferBox.Text) AndAlso
           Not Decimal.TryParse(TransferBox.Text, NumberStyles.None, CultureInfo.InvariantCulture, currentAmount) Then
            OutputLabel2.Text = "Enter a valid amount first."
            Return
        End If

        TransferBox.Text = Math.Max(0D, currentAmount + adjustment).ToString("0", CultureInfo.InvariantCulture)
        TransferBox.SelectionStart = TransferBox.TextLength
        OutputLabel2.Text = ""
    End Sub

    Private Sub NumericTextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Accnumboxt.KeyPress, TransferBox.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso (e.KeyChar < "0"c OrElse e.KeyChar > "9"c) Then e.Handled = True
    End Sub

    Private Sub NumericTextBox_TextChanged(sender As Object, e As EventArgs) Handles Accnumboxt.TextChanged, TransferBox.TextChanged
        If _normalizingText Then Return
        Dim input As TextBox = DirectCast(sender, TextBox)
        Dim digits As New System.Text.StringBuilder()
        For Each character As Char In input.Text
            If character >= "0"c AndAlso character <= "9"c Then digits.Append(character)
        Next
        Dim numericText As String = digits.ToString()
        If input.Text <> numericText Then
            Dim cursorPosition As Integer = input.SelectionStart
            _normalizingText = True
            input.Text = numericText
            input.SelectionStart = Math.Min(cursorPosition, input.TextLength)
            _normalizingText = False
        End If
    End Sub

    Private Sub ContinueButton_Click(sender As Object, e As EventArgs) Handles ContinueButton.Click
        Dim amount As Decimal
        If Not Decimal.TryParse(TransferBox.Text, NumberStyles.None, CultureInfo.InvariantCulture, amount) OrElse amount <= 0D Then
            OutputLabel2.Text = "Enter a transfer amount greater than zero."
            Return
        End If
        If String.IsNullOrWhiteSpace(Accnumboxt.Text) Then
            OutputLabel2.Text = "Enter the recipient account number."
            Return
        End If

        Dim maskedRecipient As String = MaskAccount(Accnumboxt.Text)
        Dim confirmation As String = "Transferring: " & ChrW(&H20B1) & amount.ToString("#,##0.00", CultureInfo.InvariantCulture) &
                                      " to " & maskedRecipient
        If Not ShowWithorDepPopup(Me, confirmation, Sub() CompleteTransfer(Accnumboxt.Text.Trim(), amount)) Then
            OutputLabel2.Text = "Could not open the confirmation popup."
        End If
    End Sub

    Private Sub CompleteTransfer(recipientAccountNumber As String, amount As Decimal)
        Dim result As AtmOperationResult = MenuStuff.Transfer(recipientAccountNumber, amount)
        If Not result.Success Then
            OutputLabel2.Text = result.Message
            Return
        End If

        Dim receiptForm As New Transferform2()
        SwitchForm(Me, receiptForm)
    End Sub

    Private Function MaskAccount(accountNumber As String) As String
        Dim visibleDigits As Integer = Math.Min(4, accountNumber.Length)
        Return New String("*"c, accountNumber.Length - visibleDigits) & accountNumber.Substring(accountNumber.Length - visibleDigits)
    End Function

    Private Sub BackButton_Click(sender As Object, e As EventArgs) Handles BackButton.Click
        Dim form As New Form2()
        SwitchForm(Me, form)
    End Sub
End Class