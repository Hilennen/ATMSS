Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq

Public Module MenuStuff
    Public Class AtmOperationResult
        Public Property Success As Boolean
        Public Property Message As String
        Public Property AccountHolder As String
        Public Property AccountNumber As String
        Public Property Balance As Decimal
        Public Property Transaction As AtmTransaction
    End Class
    Public Class AtmTransferReceipt
        Public Property DateTime As String
        Public Property SenderName As String
        Public Property SenderAccountNumber As String
        Public Property RecipientName As String
        Public Property RecipientAccountNumber As String
        Public Property Amount As Decimal
        Public Property Fee As Decimal
        Public Property RemainingBalance As Decimal
    End Class
    Private Const MaximumLoginAttempts As Integer = 3
    Private Const LoginLockoutDurationSeconds As Integer = 30
    Private _failedLoginAttempts As Integer
    Private _loginLockedUntilUtc As DateTime = DateTime.MinValue
    Public LastTransferReceipt As AtmTransferReceipt
    Private _currentAccount As AtmAccount
    Public ReadOnly Property CurrentAccount As AtmAccount
        Get
            Return _currentAccount
        End Get
    End Property

    Public Function Login(accountNumber As String, pin As String) As AtmOperationResult
        Dim nowUtc As DateTime = DateTime.UtcNow
        If nowUtc < _loginLockedUntilUtc Then
            Dim remaining As Integer = CInt(Math.Ceiling((_loginLockedUntilUtc - nowUtc).TotalSeconds))
            Return Failure("Login is locked. Try again in " & remaining & " seconds.")
        End If
        If _loginLockedUntilUtc <> DateTime.MinValue Then
            _loginLockedUntilUtc = DateTime.MinValue
            _failedLoginAttempts = 0
        End If

        If Not MenuDataManager.LoadAccounts() Then Return Failure("Unable to load account data: " & MenuDataManager.LastDataError)
        Dim accountInput As String = If(accountNumber, "").Trim()
        Dim pinInput As String = If(pin, "").Trim()
        If Not ContainsOnlyDigits(accountInput) OrElse Not ContainsOnlyDigits(pinInput) Then
            Return RecordFailedLogin("Account number and PIN must contain digits only.")
        End If

        Dim account As AtmAccount = MenuDataManager.FindAccountByNumber(accountInput)
        If account Is Nothing OrElse Not String.Equals(account.PIN, pinInput, StringComparison.Ordinal) Then
            Return RecordFailedLogin("The account number or PIN is incorrect.")
        End If

        _failedLoginAttempts = 0
        _loginLockedUntilUtc = DateTime.MinValue
        _currentAccount = account
        Return Success("Login successful.")
    End Function

    Public Function BalanceInquiry() As AtmOperationResult
        If Not HasSession() Then Return Failure("Log in before requesting a balance.")
        Return Success("Balance inquiry complete. Current balance: " & FormatBalance(_currentAccount.Balance))
    End Function

    Public Function Withdraw(amount As Decimal) As AtmOperationResult
        If Not HasSession() Then Return Failure("Log in before making a withdrawal.")
        Dim validation As String = ValidateAmount(amount)
        If validation <> "" Then Return Failure(validation)
        If amount < 100D OrElse amount Mod 100D <> 0D Then Return Failure("Withdrawals must be at least " & ChrW(&H20B1) & "100 and in multiples of " & ChrW(&H20B1) & "100.")
        If amount > _currentAccount.Balance Then Return Failure("The withdrawal amount exceeds the available balance.")

        Dim oldBalance As Decimal = _currentAccount.Balance
        _currentAccount.Balance -= amount
        Dim transaction As AtmTransaction = AddTransaction(_currentAccount, "withdrawed", amount, "", "Cash withdrawal")
        If Not MenuDataManager.SaveAccounts() Then
            _currentAccount.Balance = oldBalance
            _currentAccount.History.Remove(transaction.Id)
            Return Failure("Withdrawal could not be saved: " & MenuDataManager.LastDataError)
        End If
        Return Success("Withdrawal approved. Updated balance: " & FormatBalance(_currentAccount.Balance), transaction)
    End Function

    Public Function Depositt(amount As Decimal) As AtmOperationResult
        If Not HasSession() Then Return Failure("Log in before making a deposit.")
        Dim validation As String = ValidateAmount(amount)
        If validation <> "" Then Return Failure(validation)

        Dim oldBalance As Decimal = _currentAccount.Balance
        _currentAccount.Balance += amount
        Dim transaction As AtmTransaction = AddTransaction(_currentAccount, "deposit", amount, "", "Cash deposit")
        If Not MenuDataManager.SaveAccounts() Then
            _currentAccount.Balance = oldBalance
            _currentAccount.History.Remove(transaction.Id)
            Return Failure("Deposit could not be saved: " & MenuDataManager.LastDataError)
        End If
        Return Success("Deposit complete. Updated balance: " & FormatBalance(_currentAccount.Balance), transaction)
    End Function

    Public Function Transfer(recipientAccountNumber As String, amount As Decimal) As AtmOperationResult
        LastTransferReceipt = Nothing
        If Not HasSession() Then Return Failure("Log in before transferring funds.")
        Dim validation As String = ValidateAmount(amount)
        If validation <> "" Then Return Failure(validation)
        If amount > _currentAccount.Balance Then Return Failure("The transfer amount exceeds the available balance.")

        Dim recipient As AtmAccount = MenuDataManager.FindAccountByNumber(If(recipientAccountNumber, "").Trim())
        If recipient Is Nothing Then Return Failure("The recipient account was not found.")
        If String.Equals(recipient.AccountNumber, _currentAccount.AccountNumber, StringComparison.Ordinal) Then
            Return Failure("Choose a different recipient account.")
        End If

        Dim senderOldBalance As Decimal = _currentAccount.Balance
        Dim recipientOldBalance As Decimal = recipient.Balance
        _currentAccount.Balance -= amount
        recipient.Balance += amount
        Dim sent As AtmTransaction = AddTransaction(_currentAccount, "transfered", amount, recipient.AccountNumber, "Funds transferred")
        Dim received As AtmTransaction = AddTransaction(recipient, "recieved", amount, _currentAccount.AccountNumber, "Funds received")

        If Not MenuDataManager.SaveAccounts() Then
            _currentAccount.Balance = senderOldBalance
            recipient.Balance = recipientOldBalance
            _currentAccount.History.Remove(sent.Id)
            recipient.History.Remove(received.Id)
            Return Failure("Transfer could not be saved: " & MenuDataManager.LastDataError)
        End If
        LastTransferReceipt = New AtmTransferReceipt With {
            .DateTime = sent.DateTime,
            .SenderName = _currentAccount.Name,
            .SenderAccountNumber = _currentAccount.AccountNumber,
            .RecipientName = recipient.Name,
            .RecipientAccountNumber = recipient.AccountNumber,
            .Amount = amount,
            .Fee = 0D,
            .RemainingBalance = _currentAccount.Balance
        }
        Return Success("Transfer complete to account " & recipient.AccountNumber & ". Updated balance: " & FormatBalance(_currentAccount.Balance), sent)
    End Function

    Public Function MiniStatement(Optional count As Integer = 10) As List(Of AtmTransaction)
        If Not HasSession() OrElse count <= 0 Then Return New List(Of AtmTransaction)()
        Return _currentAccount.History.Values _
            .OrderByDescending(Function(transaction) ParseTimestamp(transaction.DateTime)) _
            .Take(count) _
            .ToList()
    End Function

    Public Function ChangePin(currentPin As String, newPin As String, confirmNewPin As String) As AtmOperationResult
        If Not HasSession() Then Return Failure("Log in before changing your PIN.")
        If Not String.Equals(_currentAccount.PIN, If(currentPin, ""), StringComparison.Ordinal) Then
            Return Failure("The current PIN is incorrect.")
        End If
        If Not IsValidPin(newPin) Then Return Failure("The new PIN must be exactly 4 digits and cannot repeat the same digit four times.")
        If Not String.Equals(newPin, confirmNewPin, StringComparison.Ordinal) Then
            Return Failure("The new PIN and confirmation do not match.")
        End If

        Dim oldPin As String = _currentAccount.PIN
        _currentAccount.PIN = newPin
        If Not MenuDataManager.SaveAccounts() Then
            _currentAccount.PIN = oldPin
            Return Failure("PIN change could not be saved: " & MenuDataManager.LastDataError)
        End If
        Return Success("PIN changed successfully.")
    End Function

    Public Function Logout() As AtmOperationResult
        If _currentAccount Is Nothing Then Return Failure("No account is currently logged in.")
        Dim holder As String = _currentAccount.Name
        _currentAccount = Nothing
        Return New AtmOperationResult With {.Success = True, .Message = "Goodbye, " & holder & ". You have safely logged out."}
    End Function


    Private Function ContainsOnlyDigits(value As String) As Boolean
        If String.IsNullOrEmpty(value) Then Return False
        Return value.All(Function(character) character >= "0"c AndAlso character <= "9"c)
    End Function

    Private Function RecordFailedLogin(message As String) As AtmOperationResult
        _failedLoginAttempts += 1
        If _failedLoginAttempts >= MaximumLoginAttempts Then
            _failedLoginAttempts = 0
            _loginLockedUntilUtc = DateTime.UtcNow.AddSeconds(LoginLockoutDurationSeconds)
            Return Failure("Too many failed attempts. Login is locked for " & LoginLockoutDurationSeconds & " seconds.")
        End If
        Dim remaining As Integer = MaximumLoginAttempts - _failedLoginAttempts
        Return Failure(message & " " & remaining & " attempt(s) remaining.")
    End Function
    Private Function HasSession() As Boolean
        If _currentAccount Is Nothing Then Return False
        If Not MenuDataManager.LoadAccounts() Then Return False
        Return MenuDataManager.Accounts.ContainsKey(_currentAccount.Name)
    End Function

    Private Function ValidateAmount(amount As Decimal) As String
        If amount <= 0D Then Return "Enter an amount greater than zero."
        If Decimal.Round(amount, 2, MidpointRounding.AwayFromZero) <> amount Then Return "Amounts may have no more than two decimal places."
        Return ""
    End Function

    Private Function IsValidPin(pin As String) As Boolean
        If String.IsNullOrEmpty(pin) OrElse pin.Length <> 4 Then Return False
        If Not pin.All(Function(character) character >= "0"c AndAlso character <= "9"c) Then Return False
        Return Not pin.All(Function(character) character = pin(0))
    End Function

    Private Function AddTransaction(account As AtmAccount, transactionType As String, amount As Decimal,
                                    relatedAccount As String, description As String) As AtmTransaction
        Dim transactionDate As DateTime = DateTime.UtcNow
        Dim dateKey As String = transactionDate.ToString("yyyy-MM-ddTHH:mm:ss.fffffffZ", CultureInfo.InvariantCulture)
        While account.History.ContainsKey(dateKey)
            transactionDate = transactionDate.AddTicks(1)
            dateKey = transactionDate.ToString("yyyy-MM-ddTHH:mm:ss.fffffffZ", CultureInfo.InvariantCulture)
        End While

        Dim transaction As New AtmTransaction With {
            .Id = dateKey,
            .Type = transactionType,
            .Amount = amount,
            .DateTime = dateKey,
            .AccountNumber = relatedAccount,
            .Description = description,
            .BalanceAfter = account.Balance
        }
        account.History(dateKey) = transaction
        Return transaction
    End Function

    Private Function ParseTimestamp(value As String) As DateTime
        Dim parsed As DateTime
        If DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, parsed) Then Return parsed
        Return DateTime.MinValue
    End Function

    Private Function Success(message As String, Optional transaction As AtmTransaction = Nothing) As AtmOperationResult
        Return New AtmOperationResult With {
            .Success = True,
            .Message = message,
            .AccountHolder = _currentAccount.Name,
            .AccountNumber = _currentAccount.AccountNumber,
            .Balance = _currentAccount.Balance,
            .Transaction = transaction
        }
    End Function

    Private Function Failure(message As String) As AtmOperationResult
        Return New AtmOperationResult With {
            .Success = False,
            .Message = message,
            .AccountHolder = If(_currentAccount Is Nothing, "", _currentAccount.Name),
            .AccountNumber = If(_currentAccount Is Nothing, "", _currentAccount.AccountNumber),
            .Balance = If(_currentAccount Is Nothing, 0D, _currentAccount.Balance)
        }
    End Function

    Private Function FormatBalance(balance As Decimal) As String
        Return "₱" & balance.ToString("#,##0.00", CultureInfo.InvariantCulture)
    End Function

    Public Sub SwitchForm(currentForm As Form, newForm As Form)
        ' Transfer the current form's position
        newForm.StartPosition = FormStartPosition.Manual
        newForm.Location = currentForm.Location

        ' Optionally transfer the current form's size
        newForm.Size = currentForm.Size

        ' Hide the current form
        currentForm.Hide()

        ' Show the new form
        newForm.Show()
    End Sub
End Module