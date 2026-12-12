Imports System.Drawing
Imports System.Globalization
Imports System.Windows.Forms

' Confirmation dialog cloned from Rs.WithorDepMenu. This popup is deliberately static (no animation).
Public Module Popups
    Private ConfirmationOverlay As Panel
    Private ConfirmationPopup As Control

    Public Function ShowWithorDepPopup(host As Form, message As String, onConfirmed As Action) As Boolean
        If host Is Nothing OrElse host.IsDisposed Then Return False

        Try
            CloseWithorDepPopup()

            Dim template As Control = FindByTagOrName(My.Forms.Rs, "WithorDepMenu")
            If template Is Nothing Then Throw New InvalidOperationException("Rs is missing the control tagged 'WithorDepMenu'.")

            Dim popup As Control = CloneControl(template)
            Dim messageLabel As Label = TryCast(FindByTagOrName(popup, "ConfirmationText"), Label)
            Dim confirmButton As Button = FindActionButton(popup, "ConfirmButton", "Confirm")
            Dim cancelButton As Button = FindActionButton(popup, "CancelButton", "Cancel")
            If messageLabel Is Nothing Then Throw New InvalidOperationException("WithorDepMenu needs a Label tagged 'ConfirmationText'.")
            If confirmButton Is Nothing OrElse cancelButton Is Nothing Then
                Throw New InvalidOperationException("WithorDepMenu needs Confirm and Cancel buttons.")
            End If

            messageLabel.Text = message
            popup.Visible = True
            popup.Dock = DockStyle.None
            popup.Anchor = AnchorStyles.Top Or AnchorStyles.Left

            ConfirmationOverlay = New Panel With {
                .Name = "WithorDepOverlay",
                .Dock = DockStyle.Fill,
                .BackColor = Color.FromArgb(90, Color.Black)
            }
            host.Controls.Add(ConfirmationOverlay)
            ConfirmationOverlay.BringToFront()

            popup.Location = New Point(
                Math.Max(0, (host.ClientSize.Width - popup.Width) \ 2),
                Math.Max(0, (host.ClientSize.Height - popup.Height) \ 2))
            ConfirmationOverlay.Controls.Add(popup)
            popup.BringToFront()
            ConfirmationPopup = popup

            AddHandler confirmButton.Click,
                Sub(sender As Object, e As EventArgs)
                    CloseWithorDepPopup()
                    If onConfirmed IsNot Nothing Then
                        If host.IsHandleCreated Then
                            host.BeginInvoke(New MethodInvoker(Sub() onConfirmed()))
                        Else
                            onConfirmed()
                        End If
                    End If
                End Sub
            AddHandler cancelButton.Click,
                Sub(sender As Object, e As EventArgs)
                    CloseWithorDepPopup()
                End Sub

            Return True
        Catch ex As Exception
            CloseWithorDepPopup()
            AppLog.Write("ShowWithorDepPopup ERROR: " & ex.ToString())
            MessageBox.Show(ex.Message, "Transaction confirmation")
            Return False
        End Try
    End Function

    Public Sub CloseWithorDepPopup()
        Dim overlay As Panel = ConfirmationOverlay
        ConfirmationOverlay = Nothing
        ConfirmationPopup = Nothing
        If overlay Is Nothing Then Return

        If overlay.Parent IsNot Nothing Then overlay.Parent.Controls.Remove(overlay)
        overlay.Dispose()
    End Sub

    Private Function FindActionButton(parent As Control, tag As String, caption As String) As Button
        Dim tagged As Button = TryCast(FindByTagOrName(parent, tag), Button)
        If tagged IsNot Nothing Then Return tagged
        For Each control As Control In parent.Controls
            Dim button As Button = TryCast(control, Button)
            If button IsNot Nothing AndAlso String.Equals(button.Text.Trim(), caption, StringComparison.OrdinalIgnoreCase) Then Return button
            If control.HasChildren Then
                button = FindActionButton(control, tag, caption)
                If button IsNot Nothing Then Return button
            End If
        Next
        Return Nothing
    End Function
End Module