
Imports System.Drawing
Imports System.Diagnostics
Imports System.Threading.Tasks
Imports System.Windows.Forms

Public Enum EasingStyle
    Linear
    Quad
    Cubic
    Sine
    Back
End Enum

Public Module TweenModule

    Private Class TweenJob
        Public Watch As Stopwatch
        Public Duration As Integer
        Public Easing As EasingStyle
        Public Update As Action(Of Single)
        Public Completion As TaskCompletionSource(Of Boolean)
    End Class

    ' One shared timer for every animation
    Private WithEvents AnimationTimer As System.Windows.Forms.Timer

    Private ReadOnly ActiveTweens As New List(Of TweenJob)

    Private Sub InitializeTimer()

        If AnimationTimer IsNot Nothing Then Return

        AnimationTimer = New System.Windows.Forms.Timer With {
            .Interval = 15
        }

    End Sub

    ' ============================================================
    ' CORE TWEEN ENGINE
    ' ============================================================

    Private Function RunTween(
        duration As Integer,
        onUpdate As Action(Of Single),
        Optional easing As EasingStyle = EasingStyle.Quad
    ) As Task

        If onUpdate Is Nothing Then
            Throw New ArgumentNullException(NameOf(onUpdate))
        End If

        If duration <= 0 Then
            onUpdate(1.0F)
            Return Task.FromResult(True)
        End If

        InitializeTimer()

        Dim job As New TweenJob With {
            .Watch = Stopwatch.StartNew(),
            .Duration = duration,
            .Easing = easing,
            .Update = onUpdate,
            .Completion = New TaskCompletionSource(Of Boolean)()
        }

        ActiveTweens.Add(job)

        If Not AnimationTimer.Enabled Then
            AnimationTimer.Start()
        End If

        Return job.Completion.Task

    End Function

    ' ============================================================
    ' ANIMATION LOOP
    ' ============================================================

    Private Sub AnimationTimer_Tick(
        sender As Object,
        e As EventArgs
    ) Handles AnimationTimer.Tick

        ' Use a snapshot so callbacks can safely start new tweens
        For Each job As TweenJob In ActiveTweens.ToArray()

            If Not ActiveTweens.Contains(job) Then Continue For

            Dim elapsed As Double = job.Watch.Elapsed.TotalMilliseconds

            Dim t As Single = CSng(
                Math.Min(1.0, elapsed / job.Duration)
            )

            Dim alpha As Single = Ease(t, job.Easing)

            Try
                job.Update(alpha)

                If t >= 1.0F Then
                    ActiveTweens.Remove(job)
                    job.Watch.Stop()

                    job.Completion.TrySetResult(True)
                End If

            Catch ex As Exception

                ActiveTweens.Remove(job)
                job.Watch.Stop()

                job.Completion.TrySetException(ex)

            End Try

        Next

        ' Stop the timer when nothing is animating
        If ActiveTweens.Count = 0 Then
            AnimationTimer.Stop()
        End If

    End Sub

    ' ============================================================
    ' EASING
    ' ============================================================

    Private Function Ease(
        t As Single,
        style As EasingStyle
    ) As Single

        Select Case style

            Case EasingStyle.Quad
                Return t * t

            Case EasingStyle.Cubic
                Return t * t * t

            Case EasingStyle.Sine
                Return 1.0F - CSng(Math.Cos(t * Math.PI / 2))

            Case EasingStyle.Back

                Dim c1 As Single = 1.70158F
                Dim c3 As Single = c1 + 1

                Return 1 + c3 * CSng(Math.Pow(t - 1, 3)) +
                    c1 * CSng(Math.Pow(t - 1, 2))

            Case Else
                Return t

        End Select

    End Function

    ' ============================================================
    ' INTERPOLATION
    ' ============================================================

    Public Function Lerp(
        startValue As Single,
        endValue As Single,
        alpha As Single
    ) As Single

        Return startValue + (endValue - startValue) * alpha

    End Function

    Private Function LerpColor(
        startColor As Color,
        targetColor As Color,
        alpha As Single
    ) As Color

        Dim r As Integer = CInt(Lerp(startColor.R, targetColor.R, alpha))
        Dim g As Integer = CInt(Lerp(startColor.G, targetColor.G, alpha))
        Dim b As Integer = CInt(Lerp(startColor.B, targetColor.B, alpha))
        Dim a As Integer = CInt(Lerp(startColor.A, targetColor.A, alpha))

        ' Back easing can overshoot, so clamp color channels
        r = Math.Max(0, Math.Min(255, r))
        g = Math.Max(0, Math.Min(255, g))
        b = Math.Max(0, Math.Min(255, b))
        a = Math.Max(0, Math.Min(255, a))

        Return Color.FromArgb(a, r, g, b)

    End Function

    ' ============================================================
    ' POSITION TWEEN
    ' ============================================================

    Public Function TweenPosition(
        control As Control,
        target As Point,
        duration As Integer,
        Optional easing As EasingStyle = EasingStyle.Quad
    ) As Task

        If control Is Nothing Then
            Throw New ArgumentNullException(NameOf(control))
        End If

        Dim start As Point = control.Location

        Return RunTween(
            duration,
            Sub(alpha)

                If control.IsDisposed OrElse control.Disposing Then Return

                Dim x As Integer = CInt(Lerp(start.X, target.X, alpha))
                Dim y As Integer = CInt(Lerp(start.Y, target.Y, alpha))

                control.Location = New Point(x, y)

            End Sub,
            easing
        )

    End Function

    ' ============================================================
    ' VALUE TWEEN
    ' ============================================================

    Public Function TweenValue(
        startValue As Single,
        targetValue As Single,
        duration As Integer,
        onUpdate As Action(Of Single),
        Optional easing As EasingStyle = EasingStyle.Quad
    ) As Task

        Return RunTween(
            duration,
            Sub(alpha)

                Dim value As Single = Lerp(
                    startValue,
                    targetValue,
                    alpha
                )

                onUpdate(value)

            End Sub,
            easing
        )

    End Function

    ' ============================================================
    ' COLOR TWEEN
    ' ============================================================

    Public Function TweenColor(
        startColor As Color,
        targetColor As Color,
        duration As Integer,
        onUpdate As Action(Of Color),
        Optional easing As EasingStyle = EasingStyle.Quad
    ) As Task

        Return RunTween(
            duration,
            Sub(alpha)

                Dim color As Color = LerpColor(
                    startColor,
                    targetColor,
                    alpha
                )

                onUpdate(color)

            End Sub,
            easing
        )

    End Function

End Module
