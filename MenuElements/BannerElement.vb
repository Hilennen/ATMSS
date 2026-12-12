Imports System.Drawing
Imports System.Windows.Forms

' ============================================================
' CLONE: Banner -> click goes to the category named by the panel
' ============================================================
Public Class BannerClone
    Inherits Panel

    Private ReadOnly lbl As Label
    Private ReadOnly pic As PictureBox
    Private ReadOnly clickType As String
    Public Property TargetCategory As String

    Public Sub New(template As Panel, Optional clickType As String = "banner")
        CopyProperties(template, Me)      ' also copies Name
        For Each child As Control In template.Controls
            Controls.Add(CloneControl(child))
        Next

        Me.clickType = clickType
        ' designer names can't contain spaces, so "Happy_Meal" -> "Happy Meal"
        TargetCategory = template.Name.Replace("_", " ")

        lbl = FindFirst(Of Label)(Me)
        pic = FindFirst(Of PictureBox)(Me)

        ' draw the text over the banner picture instead of over a solid label box
        If lbl IsNot Nothing AndAlso pic IsNot Nothing AndAlso lbl.Parent Is pic.Parent Then
            PutLabelOnImage(lbl, pic)
        End If

        ForwardClicks(Me, New EventHandler(Sub(s, e) OnClick(e)))
    End Sub

    Protected Overrides Sub OnClick(e As EventArgs)
        MyBase.OnClick(e)
        PanelClicked(clickType, TargetCategory)
    End Sub

    Public Property BannerText As String
        Get
            Return If(lbl Is Nothing, "", lbl.Text)
        End Get
        Set(value As String)
            If lbl IsNot Nothing Then lbl.Text = value
        End Set
    End Property

    Public Property BannerImage As Image
        Get
            Return If(pic Is Nothing, Nothing, pic.Image)
        End Get
        Set(value As Image)
            If pic Is Nothing Then
                AppLog.Write("BannerImage: PictureBox was not found!")
                Return
            End If

            pic.SizeMode = PictureBoxSizeMode.Zoom
            pic.Image = value

            pic.Visible = True
            pic.BringToFront()

            AppLog.Write($"BannerImage assigned to {pic.Name}")
        End Set
    End Property
End Class

' ============================================================
' CLONE: HalfBanner (same as Banner, reports "halfbanner")
' ============================================================
Public Class HalfBannerClone
    Inherits BannerClone

    Public Sub New(template As Panel)
        MyBase.New(template, "halfbanner")
    End Sub
End Class
