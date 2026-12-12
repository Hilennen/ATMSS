Imports System.Drawing
Imports System.Windows.Forms

' ============================================================
' CLONE: CategoryImg -> "categoryselect"
' ============================================================
Public Class CategoryClone
    Inherits Panel

    Private ReadOnly lbl As Label
    Private ReadOnly icon As PictureBox
    Private ReadOnly bg As PictureBox
    Private ReadOnly normalImage As Image
    Private _selected As Boolean

    Public Sub New(template As Panel)
        CopyProperties(template, Me)
        For Each child As Control In template.Controls
            Controls.Add(CloneControl(child))
        Next

        lbl = FindChild(Of Label)(Me, "CategoryLbl")
        icon = FindChild(Of PictureBox)(Me, "CategoryIcon")
        bg = FindChild(Of PictureBox)(Me, "PictureBox3")      ' the button image
        normalImage = bg.Image

        PutLabelOnImage(lbl, bg)

        ForwardClicks(Me, New EventHandler(Sub(s, e) OnClick(e)))
    End Sub

    Protected Overrides Sub OnClick(e As EventArgs)
        MyBase.OnClick(e)
        PanelClicked("categoryselect", CategoryName)
    End Sub

    ' Selected = yellow button image (the text colour does not change)
    Public Property Selected As Boolean
        Get
            Return _selected
        End Get
        Set(value As Boolean)
            _selected = value
            Dim img As Image = If(value, CachedImage(CategorySelectedImage), normalImage)
            If value Then
                icon.BackColor = ColorTranslator.FromHtml("#FCDB21")
            Else
                icon.BackColor = ColorTranslator.FromHtml("#FFFFFF")
            End If
            If img Is Nothing Then img = normalImage
            bg.Image = img
        End Set
    End Property

    Public Property CategoryName As String
        Get
            Return lbl.Text
        End Get
        Set(value As String)
            lbl.Text = value
            Name = value
        End Set
    End Property

    Public Property CategoryIconImage As Image
        Get
            Return icon.Image
        End Get
        Set(value As Image)
            If value IsNot Nothing Then icon.SizeMode = PictureBoxSizeMode.Zoom
            icon.Image = value
        End Set
    End Property
End Class
