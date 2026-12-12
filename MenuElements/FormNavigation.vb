Imports System.Windows.Forms
Imports System.Drawing

Public Module FormNavigation

    Public Sub ShowForm(currentForm As Form, nextForm As Form)

        nextForm.StartPosition = FormStartPosition.Manual
        nextForm.Location = currentForm.Location

        nextForm.Show()

        currentForm.Hide()

    End Sub

End Module