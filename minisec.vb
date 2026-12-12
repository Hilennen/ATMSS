Imports System.Drawing
Imports System.Globalization
Imports System.Windows.Forms

Public Class minisec
    Private Sub minisec_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        PopulateHistory()
    End Sub

    Private Sub PopulateHistory()
        History.Controls.Clear()
        History.FlowDirection = FlowDirection.TopDown
        History.WrapContents = False
        History.AutoScroll = True

        If CurrentAccount Is Nothing Then
            AddHistoryLine("Log in to view transaction history.")
            Return
        End If

        Dim transactions As List(Of AtmTransaction) = MiniStatement(Math.Max(1, CurrentAccount.History.Count))
        If transactions.Count = 0 Then
            AddHistoryLine("No transactions yet.")
            Return
        End If

        For Each transaction As AtmTransaction In transactions
            Dim transactionDate As DateTime
            Dim dateText As String = transaction.DateTime
            If DateTime.TryParse(transaction.DateTime, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, transactionDate) Then
                dateText = transactionDate.ToLocalTime().ToString("yyyy-MM-dd HH:mm", CultureInfo.CurrentCulture)
            End If

            Dim line As String = dateText & " | " & transaction.Type & " | " &
                                 ChrW(&H20B1) & transaction.Amount.ToString("#,##0.00", CultureInfo.InvariantCulture)
            If String.Equals(transaction.Type, "transfered", StringComparison.OrdinalIgnoreCase) OrElse
               String.Equals(transaction.Type, "recieved", StringComparison.OrdinalIgnoreCase) Then
                line &= " | acc no. " & transaction.AccountNumber
            End If
            AddHistoryLine(line)
        Next
    End Sub

    Private Sub AddHistoryLine(value As String)
        Dim line As New TextBox With {
            .Text = value,
            .ReadOnly = True,
            .Multiline = False,
            .WordWrap = False,
            .ScrollBars = ScrollBars.Horizontal,
            .BorderStyle = BorderStyle.FixedSingle,
            .Width = Math.Max(200, History.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 8),
            .Height = 24,
            .Font = New Font("Microsoft Sans Serif", 9.0F),
            .TabStop = False
        }
        History.Controls.Add(line)
    End Sub

    Private Sub BackButton_Click(sender As Object, e As EventArgs) Handles BackButton.Click
        Dim form As New Form2()
        SwitchForm(Me, form)
    End Sub
End Class