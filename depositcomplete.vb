Public Class depositcomplete
    Private Sub depositcomplete_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim atmout As New AtmOperationResult
        atmout = BalanceInquiry()
        Me.Output.Text = ChrW(&H20B1) & atmout.Balance.ToString("#,##0.00", Globalization.CultureInfo.InvariantCulture)
    End Sub

    Private Sub BackButton_Click(sender As Object, e As EventArgs) Handles BackButton.Click
        Dim Form As New Form2()
        SwitchForm(Me, Form)
    End Sub
End Class