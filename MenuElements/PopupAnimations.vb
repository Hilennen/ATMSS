
Imports System.Drawing
Imports System.Windows.Forms

Public Module PopupAnimations

    Public Const PopupSlideDuration As Integer = 300

    Public Sub ShowAnimatedPopup(
        host As Control,
        popup As Control,
        Optional fromRight As Boolean = False
    )

        If host Is Nothing OrElse popup Is Nothing Then Return

        ' Destination: centered on the host
        Dim target As New Point(
            Math.Max(0, (host.ClientSize.Width - popup.Width) \ 2),
            Math.Max(0, (host.ClientSize.Height - popup.Height) \ 2)
        )

        ' Start outside the visible area
        Dim startPosition As Point

        If fromRight Then
            startPosition = New Point(host.ClientSize.Width, target.Y)
        Else
            startPosition = New Point(target.X, host.ClientSize.Height)
        End If

        ' Prevent docking or anchoring from overriding the tween
        popup.Dock = DockStyle.None
        popup.Anchor = AnchorStyles.Top Or AnchorStyles.Left

        popup.Location = startPosition

        host.Controls.Add(popup)
        popup.BringToFront()

        ' Animate to the final position
        Dim animationTask As System.Threading.Tasks.Task =
            TweenPosition(
                popup,
                target,
                PopupSlideDuration,
                EasingStyle.Cubic
            )

    End Sub

End Module
