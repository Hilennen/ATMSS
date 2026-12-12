Public Class Form2
    Private Sub BalanceButton_Click(sender As Object, e As EventArgs) Handles BalanceButton.Click
        Dim NewForm As New Form4()
        SwitchForm(Me, NewForm)
    End Sub

    Private Sub WithdrawButton_Click(sender As Object, e As EventArgs) Handles WithdrawButton.Click
        Dim NewForm As New Form5()
        SwitchForm(Me, NewForm)
    End Sub

    Private Sub DepositButton_Click(sender As Object, e As EventArgs) Handles DepositButton.Click
        Dim NewForm As New Deposit()
        SwitchForm(Me, NewForm)
    End Sub

    Private Sub RoundedActionButton5_Click(sender As Object, e As EventArgs) Handles RoundedActionButton5.Click
        Dim NewForm As New Form1()
        SwitchForm(Me, NewForm)
    End Sub



    Private Sub ChangePinButton_Click(sender As Object, e As EventArgs) Handles ChangePinButton.Click
        Dim changePinForm As New Changepin()
        SwitchForm(Me, changePinForm)
    End Sub
    Private Sub MinisecButton_Click(sender As Object, e As EventArgs) Handles MinisecButton.Click
        Dim historyForm As New minisec()
        SwitchForm(Me, historyForm)
    End Sub
    Private Sub FundButton_Click(sender As Object, e As EventArgs) Handles FundButton.Click
        Dim NewForm As New TransferForm()
        SwitchForm(Me, NewForm)
    End Sub
End Class