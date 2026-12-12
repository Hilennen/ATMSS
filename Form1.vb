Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If CurrentAccount IsNot Nothing Then Logout()
    End Sub
    Private Sub LOGIN_Click(sender As Object, e As EventArgs) Handles LOGINbutton.Click
        Dim access As New AtmOperationResult
        access = Login(accnumbox.Text, pinbox.Text)

        OutputLabel1.Text = access.Message


        If access.Success Then
            Dim Form2 As New Form2()
            SwitchForm(Me, Form2)
        Else
            OutputLabel1.ForeColor = Color.Red
        End If
    End Sub

    Private Sub Clear_Click(sender As Object, e As EventArgs) Handles ClearButton.Click
        accnumbox.Text = ""
        pinbox.Text = ""
    End Sub

    Private Sub LoginTextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles accnumbox.KeyPress, pinbox.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso (e.KeyChar < "0"c OrElse e.KeyChar > "9"c) Then
            e.Handled = True
        End If
    End Sub

    Private Sub LoginTextBox_TextChanged(sender As Object, e As EventArgs) Handles accnumbox.TextChanged, pinbox.TextChanged
        Dim inputBox As TextBox = DirectCast(sender, TextBox)
        Dim oldCursorPosition As Integer = inputBox.SelectionStart
        Dim digits As New System.Text.StringBuilder()
        For Each character As Char In inputBox.Text
            If character >= "0"c AndAlso character <= "9"c Then digits.Append(character)
        Next
        Dim numericText As String = digits.ToString()
        If inputBox.Text <> numericText Then
            inputBox.Text = numericText
            inputBox.SelectionStart = Math.Min(oldCursorPosition, inputBox.TextLength)
        End If
    End Sub
End Class
