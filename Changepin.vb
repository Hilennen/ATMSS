Public Class Changepin
    Private _normalizingPinText As Boolean

    Private Sub Changepin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        OldPIN.MaxLength = 4
        NewPIN.MaxLength = 4
        ConfirmNewPIN.MaxLength = 4
        OldPIN.PasswordChar = "*"c
        NewPIN.PasswordChar = "*"c
        ConfirmNewPIN.PasswordChar = "*"c
    End Sub

    Private Sub PinTextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles OldPIN.KeyPress, NewPIN.KeyPress, ConfirmNewPIN.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso (e.KeyChar < "0"c OrElse e.KeyChar > "9"c) Then e.Handled = True
    End Sub

    Private Sub PinTextBox_TextChanged(sender As Object, e As EventArgs) Handles OldPIN.TextChanged, NewPIN.TextChanged, ConfirmNewPIN.TextChanged
        If _normalizingPinText Then Return
        Dim input As TextBox = DirectCast(sender, TextBox)
        Dim digits As New System.Text.StringBuilder()
        For Each character As Char In input.Text
            If character >= "0"c AndAlso character <= "9"c Then digits.Append(character)
        Next
        Dim numericText As String = digits.ToString()
        If input.Text <> numericText Then
            Dim cursorPosition As Integer = input.SelectionStart
            _normalizingPinText = True
            input.Text = numericText
            input.SelectionStart = Math.Min(cursorPosition, input.TextLength)
            _normalizingPinText = False
        End If
    End Sub

    Private Sub Change_Click(sender As Object, e As EventArgs) Handles Change.Click
        Dim result As AtmOperationResult = MenuStuff.ChangePin(OldPIN.Text, NewPIN.Text, ConfirmNewPIN.Text)
        OutputLabel2.Text = result.Message
        OutputLabel2.ForeColor = If(result.Success, Color.DarkGreen, Color.Red)

        If result.Success Then
            OldPIN.Clear()
            NewPIN.Clear()
            ConfirmNewPIN.Clear()
        End If
    End Sub

    Private Sub Back_Click(sender As Object, e As EventArgs) Handles Back.Click
        Dim form As New Form2()
        SwitchForm(Me, form)
    End Sub
End Class