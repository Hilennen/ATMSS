Imports System.Drawing
Imports System.Windows.Forms

' ============================================================
' CLONE: SubCategory button
' ============================================================
Public Class SubCategoryClone
    Inherits RoundedSubCategoryButton

    Private _normalBorderColor As Color = Color.Gray

    Public Sub New(template As RoundedSubCategoryButton)
        If template Is Nothing Then
            Throw New ArgumentNullException(NameOf(template))
        End If

        CopyProperties(template, Me)

        _normalBorderColor = template.BorderColor
        NormalTextColor = template.NormalTextColor
        SelectedTextColor = template.SelectedTextColor
        SelectedBorderColor = template.SelectedBorderColor
        BorderThickness = template.BorderThickness
        CornerRadius = template.CornerRadius

        Text = template.Text
        Selected = False

        ForwardClicks(Me, New EventHandler(Sub(s, e) OnClick(e)))
    End Sub

    Protected Overrides Sub OnClick(e As EventArgs)
        MyBase.OnClick(e)
        PanelClicked("subcategoryselect", SubCategoryText)
    End Sub

    Public Property SubCategoryText As String
        Get
            Return Text
        End Get
        Set(value As String)
            Text = value
            Name = value
        End Set
    End Property

End Class

Public Class SubCategoryFlowClone
    Inherits FlowLayoutPanel

    Private ReadOnly buttonTemplate As RoundedSubCategoryButton

    Public Sub New(
        flowTemplate As FlowLayoutPanel,
        buttonTemplate As RoundedSubCategoryButton
    )
        If flowTemplate Is Nothing Then
            Throw New ArgumentNullException(NameOf(flowTemplate))
        End If

        If buttonTemplate Is Nothing Then
            Throw New ArgumentNullException(NameOf(buttonTemplate))
        End If

        CopyProperties(flowTemplate, Me)
        Me.buttonTemplate = buttonTemplate
    End Sub

    Public Function AddSubCategory(name As String) As SubCategoryClone
        Dim btn As New SubCategoryClone(buttonTemplate)
        btn.SubCategoryText = name

        Controls.Add(btn)
        Return btn
    End Function

    Public Sub SetSelected(name As String)
        For Each c As Control In Controls
            Dim b = TryCast(c, SubCategoryClone)

            If b IsNot Nothing Then
                b.Selected = String.Equals(
                    b.SubCategoryText,
                    name,
                    StringComparison.OrdinalIgnoreCase
                )
            End If
        Next
    End Sub

    Public Sub ClearSubCategories()
        For i As Integer = Controls.Count - 1 To 0 Step -1
            Dim c = Controls(i)
            Controls.RemoveAt(i)
            c.Dispose()
        Next
    End Sub
End Class


