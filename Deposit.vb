Imports System.Globalization

Public Class Deposit
    Private _normalizingAmountText As Boolean

    Private Sub Deposit_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
           Not Decimal.TryParse(TransferBox.Text, NumberStyles.None,
                                CultureInfo.InvariantCulture, currentAmount) Then
            OutputLabel2.Text = "Enter a valid amount first."
            Return
        End If

        TransferBox.Text = Math.Max(0D, currentAmount + adjustment).ToString("0", CultureInfo.InvariantCulture)
        TransferBox.SelectionStart = TransferBox.TextLength
        OutputLabel2.Text = ""
    End Sub

    Private Sub TransferBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TransferBox.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso (e.KeyChar < "0"c OrElse e.KeyChar > "9"c) Then
            e.Handled = True
        End If
    End Sub

    Private Sub TransferBox_TextChanged(sender As Object, e As EventArgs) Handles TransferBox.TextChanged
        If _normalizingAmountText Then Return
        Dim digits As New System.Text.StringBuilder()
        For Each character As Char In TransferBox.Text
            If character >= "0"c AndAlso character <= "9"c Then digits.Append(character)
        Next
        Dim numericText As String = digits.ToString()
        If TransferBox.Text <> numericText Then
            Dim cursorPosition As Integer = TransferBox.SelectionStart
            _normalizingAmountText = True
            TransferBox.Text = numericText
            TransferBox.SelectionStart = Math.Min(cursorPosition, TransferBox.TextLength)
            _normalizingAmountText = False
        End If
    End Sub
    Private Sub ContinueButton_Click(sender As Object, e As EventArgs) Handles ContinueButton.Click
        Dim amount As Decimal
        If Not Decimal.TryParse(TransferBox.Text, NumberStyles.None,
                                CultureInfo.InvariantCulture, amount) Then
            OutputLabel2.Text = "Enter a valid deposit amount."
            Return
        End If

        Dim message As String = "Depositing: " & ChrW(&H20B1) & amount.ToString("#,##0.00", CultureInfo.InvariantCulture)
        If Not ShowWithorDepPopup(Me, message, Sub() CompleteDeposit(amount)) Then
            OutputLabel2.Text = "Could not open the confirmation popup."
        End If
    End Sub

    Private Sub CompleteDeposit(amount As Decimal)
        Dim result As AtmOperationResult = MenuStuff.Depositt(amount)
        OutputLabel2.Text = result.Message
        If Not result.Success Then
            OutputLabel2.ForeColor = Color.Red
            Return
        End If
        Dim completeForm As New depositcomplete()
        SwitchForm(Me, completeForm)
    End Sub

    Private Sub BackButton_Click(sender As Object, e As EventArgs) Handles BackButton.Click
        Dim Form As New Form2()
        SwitchForm(Me, Form)
    End Sub
End Class