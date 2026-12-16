Imports System.Drawing
Imports System.Windows.Forms

' ============================================================
' CLONE: MenuItemCard -> "menuitem"
' ============================================================
Public Class MenuItemClone
    Inherits Panel

    Private ReadOnly TagLabel As Label
    Private ReadOnly TagPic As PictureBox
    Private ReadOnly lblName As Label
    Private ReadOnly lblPrice As Label
    Private ReadOnly pic As PictureBox
    Private TagPicEnd As PictureBox
    Private ReadOnly TagPicMiddle As New List(Of PictureBox)
    Private _price As Double

    Public Sub New(template As Panel)
        CopyProperties(template, Me)
        For Each child As Control In template.Controls
            Controls.Add(CloneControl(child))
        Next

        TagLabel = FindChild(Of Label)(Me, "TagLabel")
        TagPic = FindChild(Of PictureBox)(Me, "TagPic")
        lblName = FindChild(Of Label)(Me, "MenuItemName")
        lblPrice = FindChild(Of Label)(Me, "MenuItemPrice")
        pic = FindChild(Of PictureBox)(Me, "MenuItemImg")

        ForwardClicks(Me, New EventHandler(Sub(s, e) OnClick(e)))
    End Sub

    Protected Overrides Sub OnClick(e As EventArgs)
        MyBase.OnClick(e)
        PanelClicked("menuitem", ItemName)
    End Sub

    Public Property ItemName As String
        Get
            Return lblName.Text
        End Get
        Set(value As String)
            lblName.Text = value
            Name = value
        End Set
    End Property

    Public Property ItemPrice As Double
        Get
            Return _price
        End Get
        Set(value As Double)
            _price = value
            lblPrice.Text = "₱" & value.ToString("0.00")
        End Set
    End Property

    Public Property ItemImage As Image
        Get
            Return pic.Image
        End Get
        Set(value As Image)
            pic.Image = value
        End Set
    End Property
    Private Sub BuildTagBackground(tagText As String, tagImage As Image)

        ' Remove previous middle pieces
        For Each middle As PictureBox In TagPicMiddle
            Controls.Remove(middle)
            middle.Dispose()
        Next

        TagPicMiddle.Clear()

        ' Remove previous end piece
        If TagPicEnd IsNot Nothing Then
            Controls.Remove(TagPicEnd)
            TagPicEnd.Dispose()
            TagPicEnd = Nothing
        End If

        Const PIECE_WIDTH As Integer = 50
        Const MIN_TEXT_WIDTH As Integer = 70

        Dim tagColor As Color = ColorTranslator.FromHtml("#FCDB21")

        Dim textWidth As Integer =
    TextRenderer.MeasureText(tagText, TagLabel.Font).Width

        ' Short text: no duplication, transparent background
        If textWidth <= MIN_TEXT_WIDTH Then
            TagPic.BackColor = Color.Transparent
            TagPic.BringToFront()
            TagLabel.BringToFront()
            Return
        End If

        ' Long text: duplicated background uses yellow
        TagPic.BackColor = tagColor

        ' Calculate where the end piece should begin
        Dim endX As Integer = TagLabel.Left + textWidth - 45

        ' Create right-end picture
        TagPicEnd = New PictureBox With {
        .Image = tagImage,
        .SizeMode = PictureBoxSizeMode.StretchImage,
        .Size = New Size(PIECE_WIDTH, TagPic.Height),
        .Location = New Point(endX, TagPic.Top),
        .BackColor = Color.Transparent
    }

        Controls.Add(TagPicEnd)

        ' Fill the gap with middle pieces
        Dim currentX As Integer = TagPic.Right

        While currentX < endX

            Dim remainingWidth As Integer = endX - currentX
            Dim pieceWidth As Integer = Math.Min(PIECE_WIDTH, remainingWidth)

            Dim middle As New PictureBox With {
            .Image = tagImage,
            .SizeMode = PictureBoxSizeMode.StretchImage,
            .Size = New Size(pieceWidth, TagPic.Height),
            .Location = New Point(currentX, TagPic.Top),
            .BackColor = tagColor
        }

            Controls.Add(middle)
            TagPicMiddle.Add(middle)

            currentX += pieceWidth
        End While

        ' Keep pictures underneath the text
        TagPic.BringToFront()

        For Each middle As PictureBox In TagPicMiddle
            middle.BringToFront()
        Next

        TagPicEnd.BringToFront()
        TagLabel.BringToFront()

    End Sub

    Public Sub Bind(itemName As String, data As MenuItem)

        Me.ItemName = itemName
        ItemPrice = data.Price
        Tag = data

        Dim Tagimg As Image = LoadIcon("YellowTagLabel1")

        If Tagimg IsNot Nothing AndAlso data.Tag IsNot Nothing Then

            TagPic.SizeMode = PictureBoxSizeMode.StretchImage
            TagPic.Image = Tagimg
            TagPic.Visible = True

            TagLabel.Text = data.Tag
            TagLabel.Visible = True
            TagLabel.BackColor = ColorTranslator.FromHtml("#FCDB21")

            BuildTagBackground(data.Tag, Tagimg)

        Else
            TagPic.Visible = False
            TagLabel.Visible = False
        End If

        Dim img As Image = LoadIcon(data.Icon)

        If img IsNot Nothing Then
            pic.SizeMode = PictureBoxSizeMode.Zoom
            pic.Image = img
        End If

    End Sub

End Class
