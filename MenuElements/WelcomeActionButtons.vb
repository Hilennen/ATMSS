
Imports System.Windows.Forms

Public Module WelcomeActionButtons

    Public Sub WireWelcomeActions(host As Form)

        WireTaggedControls(host)

    End Sub

    Private Sub WireTaggedControls(parent As Control)

        For Each ctrl As Control In parent.Controls

            Dim tagName As String =
                If(ctrl.Tag, "").ToString().Trim()

            Select Case tagName.ToLowerInvariant()

                Case "coupon"
                    AddHandler ctrl.Click,
                        Sub(sender, e)
                            OpenWelcomeCoupon(parent.FindForm())
                        End Sub

                Case "accessibility"
                    AddHandler ctrl.Click,
                        Sub(sender, e)
                            MessageBox.Show(
                                "Accessibility options are currently unavailable.",
                                "Accessibility",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            )
                        End Sub

                Case "unavailable"
                    AddHandler ctrl.Click,
                        Sub(sender, e)
                            MessageBox.Show(
                                "This language is not available yet.",
                                "Unavailable",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            )
                        End Sub

                Case "startover"
                    AddHandler ctrl.Click,
                        Sub(sender, e)
                            ConfirmWelcomeRestart(parent.FindForm())
                        End Sub

            End Select

            ' Include tagged controls inside nested panels
            If ctrl.HasChildren Then
                WireTaggedControls(ctrl)
            End If

        Next

    End Sub

    Private Sub OpenWelcomeCoupon(host As Form)

        If host Is Nothing Then Return

        ' Temporarily use the visible form for the popup
        Dim previousHost As Control = PanelHost

        Try
            PanelHost = host
            ShowCouponMenu()
        Finally
            PanelHost = previousHost
        End Try

    End Sub


    Private Sub ConfirmWelcomeRestart(host As Form)

        If host Is Nothing Then Return

        ' Temporarily host the confirmation popup on Form4
        Dim previousHost As Control = PanelHost

        Try
            PanelHost = host

            ShowConfirmMenu(
                Sub()
                    ' Clear the cart and reset the ordering system
                    StartOver()

                    ' Return to Form1
                    If Not Object.ReferenceEquals(host, Form1) Then
                        host.Hide()
                    End If

                    Form1.Show()
                    Form1.BringToFront()
                End Sub
            )

        Finally
            ' Restore the ordering interface as popup host
            PanelHost = previousHost
        End Try

    End Sub


End Module
