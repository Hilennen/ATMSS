Imports System.Drawing
Imports System.Windows.Forms

' ============================================================
' CLONE: HomeLayout (built from the Tag of each child)
' ============================================================
Public Class HomePanelClone
    Inherits FlowLayoutPanel

    ' homeTemplate (Rs.HomeLayout) is only a GUIDE. Nothing is copied from its children:
    ' each child's Tag says which control to build, and the order is kept.
    Public Sub New(homeTemplate As FlowLayoutPanel)
        CopyProperties(homeTemplate, Me)      ' the panel's own look only

        Dim headerIndex As Integer = 0
        Dim featuredIndex As Integer = 0
        For Each guide As Control In homeTemplate.Controls
            Dim kind As String = TryCast(guide.Tag, String)
            Dim built As Control = CreateByTag(kind, guide)

            If built Is Nothing Then
                AppLog.Write($"HomePanelClone: '{guide.Name}' has missing/unknown Tag '{kind}' - skipped")
                Continue For
            End If

            ApplyHomeData(built, kind, headerIndex, featuredIndex)      ' texts/icons from Data.json "Home"
            Controls.Add(built)
            SetFlowBreak(built, homeTemplate.GetFlowBreak(guide))
            AppLog.Write($"HomePanelClone: added {built.GetType().Name} for Tag '{kind}' (guide '{guide.Name}')")
        Next
    End Sub

    ' Builds a new control from the standalone template that matches the guide's Tag
    Private Shared Function CreateByTag(kind As String, guide As Control) As Control
        Select Case kind
            Case "HeaderText"

                Dim guideLabel = TryCast(guide, Label)

                If guideLabel Is Nothing Then Return Nothing

                Return New HeaderTextClone(guideLabel)
            Case "Banner", "HalfBanner"
                Dim banner As BannerClone
                If kind = "Banner" Then
                    banner = New BannerClone(Rs.Banner)
                Else
                    banner = New HalfBannerClone(Rs.HalfBanner)
                End If

                ' the category is the NAME of the label inside the guide panel
                ' (Chicken -> "Chicken", New_Offers -> "New Offers")
                Dim guideLabel = FindFirst(Of Label)(guide)
                If guideLabel IsNot Nothing Then
                    Dim cat As String = TryCast(guideLabel.Tag, String)
                    If String.IsNullOrWhiteSpace(cat) Then cat = guideLabel.Name
                    banner.TargetCategory = cat.Replace("_", " ")
                    banner.BannerText = banner.TargetCategory
                End If
                Return banner

            Case "MenuItem"
                Return New MenuItemClone(Rs.MenuItemCard)

            Case Else
                Return Nothing
        End Select
    End Function

    ' ============================================================
    ' HOME DATA (Data.json "Home" section)
    ' ============================================================
    ' HeaderText[n] fills the n-th HeaderText control; Banners[category] sets a banner's
    ' Icon and Text. A key that is left out keeps the layout default; "" clears it.

    Private Shared Sub ApplyHomeData(
        built As Control,
        kind As String,
        ByRef headerIndex As Integer,
        ByRef featuredIndex As Integer)

        Select Case kind

            Case "HeaderText"

                Dim header = TryCast(built, HeaderTextClone)

                If header Is Nothing Then Return

                ' Apply header text.
                If headerIndex < MenuDataManager.HomeInfo.HeaderText.Count Then

                    Dim text As String =
                        MenuDataManager.HomeInfo.HeaderText(headerIndex)

                    If text IsNot Nothing Then
                        header.Text = text
                    End If

                End If

                ' Apply optional JSON font styling.
                If headerIndex < MenuDataManager.HomeInfo.HeaderStyles.Count Then

                    Dim style =
                        MenuDataManager.HomeInfo.HeaderStyles(headerIndex)

                    header.ApplyStyle(style)

                End If

                AppLog.Write(
                    $"Home header {headerIndex}: '{header.Text}'")

                headerIndex += 1


            Case "Banner", "HalfBanner"

                Dim banner = TryCast(built, BannerClone)

                If banner Is Nothing Then Return

                Dim key As String = banner.TargetCategory

                Dim info As MenuDataManager.HomeBannerData = Nothing

                AppLog.Write($"{kind}: {key}")

                Dim found As Boolean

                If kind = "HalfBanner" Then

                    found = MenuDataManager.HomeInfo.HalfBanners.TryGetValue(
                        key, info)

                Else

                    found = MenuDataManager.HomeInfo.Banners.TryGetValue(
                        key, info)

                End If

                If Not found OrElse info Is Nothing Then

                    AppLog.Write($"No HomeInfo {kind} entry for: {key}")
                    Return

                End If

                If info.Text IsNot Nothing Then
                    banner.BannerText = info.Text
                End If

                If Not String.IsNullOrWhiteSpace(info.Icon) Then

                    Dim img As Image = LoadIcon(info.Icon)

                    If img IsNot Nothing Then
                        banner.BannerImage = img
                        AppLog.Write($"{kind} image assigned: True")
                    Else
                        AppLog.Write($"{kind} image failed: {info.Icon}")
                    End If

                End If


            Case "MenuItem"

                Dim card = TryCast(built, MenuItemClone)

                If card Is Nothing Then Return

                ' Stop if there are no more featured items.
                If featuredIndex >= MenuDataManager.HomeInfo.FeaturedItems.Count Then

                    AppLog.Write(
                        $"Home MenuItem: no FeaturedItems entry at index {featuredIndex}")

                    featuredIndex += 1
                    Return

                End If

                Dim featured =
                    MenuDataManager.HomeInfo.FeaturedItems(featuredIndex)

                featuredIndex += 1

                If featured Is Nothing Then Return

                ' Find the specified category.
                Dim category As MenuStuff.MenuCategory = Nothing

                If Not MenuDataManager.Menu.TryGetValue(
                    featured.Category, category) Then

                    AppLog.Write(
                        $"Home MenuItem: category not found '{featured.Category}'")

                    Return

                End If

                ' Find the specified menu item.
                Dim item As MenuStuff.MenuItem = Nothing

                If Not category.Items.TryGetValue(
                    featured.Item, item) Then

                    AppLog.Write(
                        $"Home MenuItem: item not found '{featured.Item}' " &
                        $"in category '{featured.Category}'")

                    Return

                End If

                ' Bind actual menu data to the card.
                card.Bind(featured.Item, item)

                AppLog.Write(
                    $"Home MenuItem: assigned '{featured.Item}' " &
                    $"from '{featured.Category}'")

        End Select

    End Sub

End Class
