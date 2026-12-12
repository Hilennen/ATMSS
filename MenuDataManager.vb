Imports System.Linq
Imports System.Collections
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Web.Script.Serialization

Public Module MenuDataManager
    Public Class AtmAccount
        Public Property Name As String
        Public Property PIN As String
        Public Property AccountNumber As String
        Public Property Balance As Decimal
        Public Property History As New Dictionary(Of String, AtmTransaction)(StringComparer.OrdinalIgnoreCase)
    End Class

    Public Class AtmTransaction
        Public Property Id As String
        Public Property Type As String
        Public Property Amount As Decimal
        Public Property DateTime As String
        Public Property AccountNumber As String
        Public Property Description As String
        Public Property BalanceAfter As Decimal
    End Class

    Private ReadOnly Json As New JavaScriptSerializer With {.MaxJsonLength = Integer.MaxValue}
    Public Accounts As New Dictionary(Of String, AtmAccount)(StringComparer.OrdinalIgnoreCase)
    Public LastDataError As String = ""
    Private IsLoaded As Boolean

    Private ReadOnly Property DataPath As String
        Get
            Dim currentDirectory As String = AppDomain.CurrentDomain.BaseDirectory
            Dim outputCopy As String = Path.Combine(currentDirectory, "Data.json")

            For i As Integer = 0 To 8
                Dim candidate As String = Path.Combine(currentDirectory, "Data.json")
                If File.Exists(candidate) Then
                    If Not IsBuildOutputDirectory(currentDirectory) Then Return candidate
                    outputCopy = candidate
                End If

                Dim parent As DirectoryInfo = System.IO.Directory.GetParent(currentDirectory)
                If parent Is Nothing Then Exit For
                currentDirectory = parent.FullName
            Next

            If File.Exists(outputCopy) Then Return outputCopy
            Return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data.json")
        End Get
    End Property

    Private Function IsBuildOutputDirectory(path As String) As Boolean
        Dim directory As New DirectoryInfo(path)
        If String.Equals(directory.Name, "bin", StringComparison.OrdinalIgnoreCase) OrElse
           String.Equals(directory.Name, "obj", StringComparison.OrdinalIgnoreCase) Then Return True

        If directory.Parent IsNot Nothing AndAlso
           (String.Equals(directory.Parent.Name, "bin", StringComparison.OrdinalIgnoreCase) OrElse
            String.Equals(directory.Parent.Name, "obj", StringComparison.OrdinalIgnoreCase)) Then Return True

        Return False
    End Function

    Public Function LoadAccounts(Optional forceReload As Boolean = False) As Boolean
        If IsLoaded AndAlso Not forceReload Then Return True
        LastDataError = ""
        Accounts = New Dictionary(Of String, AtmAccount)(StringComparer.OrdinalIgnoreCase)

        Try
            If Not File.Exists(DataPath) Then
                LastDataError = "Data.json was not found at " & DataPath
                Return False
            End If

            Dim root As Dictionary(Of String, Object) = Json.Deserialize(Of Dictionary(Of String, Object))(File.ReadAllText(DataPath))
            Dim rawAccounts As Dictionary(Of String, Object) = TryCast(GetValue(root, "Accounts"), Dictionary(Of String, Object))
            If rawAccounts Is Nothing Then Throw New InvalidDataException("Data.json must contain an Accounts object.")

            For Each entry As KeyValuePair(Of String, Object) In rawAccounts
                Dim fields As Dictionary(Of String, Object) = TryCast(entry.Value, Dictionary(Of String, Object))
                If fields Is Nothing Then Throw New InvalidDataException("Account '" & entry.Key & "' must be an object.")

                Dim account As New AtmAccount With {
                    .Name = entry.Key,
                    .PIN = ReadString(GetValue(fields, "PIN")),
                    .AccountNumber = ReadString(GetValue(fields, "AccountNumber")),
                    .Balance = ReadDecimal(GetValue(fields, "Balance"))
                }

                Dim rawHistory As Object = GetValue(fields, "History")
                Dim history As Dictionary(Of String, Object) = TryCast(rawHistory, Dictionary(Of String, Object))
                If history IsNot Nothing Then
                    For Each transactionEntry As KeyValuePair(Of String, Object) In history
                        Dim transactionFields As Dictionary(Of String, Object) = TryCast(transactionEntry.Value, Dictionary(Of String, Object))
                        If transactionFields IsNot Nothing Then
                            account.History(transactionEntry.Key) = New AtmTransaction With {
                                .Id = transactionEntry.Key,
                                .DateTime = transactionEntry.Key,
                                .Type = ReadString(GetValue(transactionFields, "Type")),
                                .Amount = ReadDecimal(GetValue(transactionFields, "Amount")),
                                .AccountNumber = ReadString(GetValue(transactionFields, "AccountNumber")),
                                .Description = ReadString(GetValue(transactionFields, "Description")),
                                .BalanceAfter = ReadDecimal(GetValue(transactionFields, "BalanceAfter"))
                            }
                        End If
                    Next
                End If

                If String.IsNullOrWhiteSpace(account.Name) OrElse
                   String.IsNullOrWhiteSpace(account.PIN) OrElse
                   String.IsNullOrWhiteSpace(account.AccountNumber) OrElse
                   account.Balance < 0D Then
                    Throw New InvalidDataException("Account '" & entry.Key & "' has missing or invalid fields.")
                End If
                If Accounts.Values.Any(Function(existing) String.Equals(existing.AccountNumber, account.AccountNumber, StringComparison.Ordinal)) Then
                    Throw New InvalidDataException("Duplicate account number: " & account.AccountNumber)
                End If
                Accounts.Add(account.Name, account)
            Next

            IsLoaded = True
            Return True
        Catch ex As Exception
            Accounts.Clear()
            LastDataError = ex.Message
            Return False
        End Try
    End Function

    Public Function FindAccountByNumber(accountNumber As String) As AtmAccount
        If Not LoadAccounts() Then Return Nothing
        Return Accounts.Values.FirstOrDefault(Function(account) String.Equals(account.AccountNumber, accountNumber, StringComparison.Ordinal))
    End Function

    Public Function SaveAccounts() As Boolean
        LastDataError = ""
        Try
            If Not IsLoaded AndAlso Not LoadAccounts() Then Return False

            Dim rawAccounts As New Dictionary(Of String, Object)(StringComparer.OrdinalIgnoreCase)
            For Each account As AtmAccount In Accounts.Values
                Dim rawHistory As New Dictionary(Of String, Object)(StringComparer.OrdinalIgnoreCase)
                For Each historyEntry As KeyValuePair(Of String, AtmTransaction) In account.History
                    Dim transaction As AtmTransaction = historyEntry.Value
                    Dim transactionInfo As New Dictionary(Of String, Object) From {
                        {"Type", transaction.Type},
                        {"Amount", transaction.Amount}
                    }
                    If Not String.IsNullOrEmpty(transaction.AccountNumber) Then
                        transactionInfo("AccountNumber") = transaction.AccountNumber
                    End If
                    rawHistory(historyEntry.Key) = transactionInfo
                Next

                rawAccounts(account.Name) = New Dictionary(Of String, Object) From {
                    {"PIN", account.PIN},
                    {"AccountNumber", account.AccountNumber},
                    {"Balance", account.Balance},
                    {"History", rawHistory}
                }
            Next

            Dim root As New Dictionary(Of String, Object) From {{"Accounts", rawAccounts}}
            File.WriteAllText(DataPath, Json.Serialize(root))
            Return True
        Catch ex As Exception
            LastDataError = ex.Message
            Return False
        End Try
    End Function

    Private Function GetValue(values As Dictionary(Of String, Object), key As String) As Object
        If values Is Nothing Then Return Nothing
        For Each pair As KeyValuePair(Of String, Object) In values
            If String.Equals(pair.Key, key, StringComparison.OrdinalIgnoreCase) Then Return pair.Value
        Next
        Return Nothing
    End Function

    Private Function ReadString(value As Object) As String
        If value Is Nothing Then Return ""
        Return Convert.ToString(value, CultureInfo.InvariantCulture)
    End Function

    Private Function ReadDecimal(value As Object) As Decimal
        If value Is Nothing Then Return 0D
        Return Convert.ToDecimal(value, CultureInfo.InvariantCulture)
    End Function
End Module