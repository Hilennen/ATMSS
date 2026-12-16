Imports System.Drawing
Imports System.Windows.Forms

' ============================================================
' PanelManager: builds every category panel and shows one at a time
'   BuildAllPanels / BuildCategoryButtons / BuildHomeButton / ShowCategoryPanel / NavigateTo
' ============================================================
Public Module PanelManager

    ' ============================================================
    ' PANEL STORAGE + BUILDING
    ' ============================================================
    Public Const HomeName As String = "Home"

    Public MenuPanels As New Dictionary(Of String, FlowLayoutPanel)(StringComparer.OrdinalIgnoreCase)
    Public CurrentPanel As FlowLayoutPanel = Nothing
    Public PanelHost As Control = Nothing          ' where panels get shown
    Public PanelAnchor As Control = Nothing

    ' every category/Home button that is on screen, and the panel currently shown
    Public CategoryButtonList As New List(Of CategoryClone)()
    Public CurrentPanelName As String = Nothing

    Public Sub UpdateCategorySelection()
        For Each b In CategoryButtonList
            If b.IsDisposed Then Continue For
            b.Selected = String.Equals(b.CategoryName, CurrentPanelName, StringComparison.OrdinalIgnoreCase)
        Next
    End Sub
    ' built panels take this control's position and size

    ' host = the form/container panels are added to, anchor = placeholder (e.g. Form2.MenuPanel)
    Public Sub InitPanelHost(host As Control, anchor As Control)
        PanelHost = host
        PanelAnchor = anchor
        If anchor IsNot Nothing Then anchor.Visible = False   ' placeholder only
    End Sub

    ' One CategoryClone button per category in the data
    Public Sub BuildCategoryButtons(target As FlowLayoutPanel)
        AppLog.Write($"BuildCategoryButtons: target='{target.Name}', Menu.Count={MenuDataManager.Menu.Count}")
        target.SuspendLayout()
        For i As Integer = target.Controls.Count - 1 To 0 Step -1
            Dim c = target.Controls(i)
            target.Controls.RemoveAt(i)
            c.Dispose()
        Next
        CategoryButtonList.RemoveAll(Function(b) b.IsDisposed)

        target.FlowDirection = FlowDirection.TopDown
        target.WrapContents = False

        For Each cat In MenuDataManager.Menu
            Dim btn As New CategoryClone(Rs.CategoryImg)
            btn.CategoryName = cat.Key

            ' small icon on the button comes from MenuCategory.Icon (Data.json)
            Dim catIcon As Image = LoadIcon(cat.Value.Icon)
            If catIcon IsNot Nothing Then btn.CategoryIconImage = catIcon

            target.Controls.Add(btn)
            CategoryButtonList.Add(btn)
            AppLog.Write($"   button added: '{cat.Key}' size={btn.Size}")
        Next
        target.ResumeLayout(True)
        UpdateCategorySelection()
        AppLog.Write($"BuildCategoryButtons: done, panel now has {target.Controls.Count} controls, " &
                     $"visible={target.Visible}, bounds={target.Bounds}")
    End Sub

    Public Sub BuildAllPanels()
        AppLog.Write($"BuildAllPanels: start, Menu.Count={MenuDataManager.Menu.Count}")
        CurrentPanel = Nothing
        For Each p In MenuPanels.Values
            p.Dispose()
        Next
        MenuPanels.Clear()

        ' --- Home (special, laid out in Rs.HomeLayout) ---
        Dim home As New HomePanelClone(Rs.HomeLayout)
        home.Name = HomeName
        MenuPanels.Add(HomeName, home)
        AppLog.Write($"BuildAllPanels: Home built with {home.Controls.Count} controls")

        ' --- Every category from the menu data ---
        For Each cat In MenuDataManager.Menu
            Dim panel As New MenuPanelClone(Rs.MenuPanelTemplate, Rs.MenuItemCard)
            panel.Name = cat.Key
            AppLog.Write($"BuildAllPanels: building '{cat.Key}' ({cat.Value.Items.Count} items)")

            ' unique, non-empty subcategories from the items (first-seen order)
            Dim subs As New List(Of String)()
            For Each item In cat.Value.Items.Values
                Dim s As String = item.SubCategory
                If Not String.IsNullOrWhiteSpace(s) AndAlso
                   Not subs.Contains(s, StringComparer.OrdinalIgnoreCase) Then
                    subs.Add(s)
                End If
            Next

            ' keep the category's list in sync so SetSubCategory validation works
            cat.Value.SubCategories.Clear()
            cat.Value.SubCategories.AddRange(subs)

            If subs.Count = 0 Then
                panel.AddHeader(Rs.HeaderLbl, cat.Key)
            Else
                panel.AddSubCategoryBar(Rs.SubCategoryFlowPanel, Rs.SubCategoryButton, subs)
            End If

            For Each entry In cat.Value.Items
                panel.AddItem(entry.Key, entry.Value)
            Next

            MenuPanels.Add(cat.Key, panel)
            AppLog.Write($"   '{cat.Key}': {subs.Count} subcategories, {panel.Controls.Count} controls in panel")
        Next
        AppLog.Write($"BuildAllPanels: done, {MenuPanels.Count} panels stored")
    End Sub

    ' Puts a "Home" button (same look as the category buttons) into the given panel
    Public Sub BuildHomeButton(target As FlowLayoutPanel)
        For i As Integer = target.Controls.Count - 1 To 0 Step -1
            Dim c = target.Controls(i)
            target.Controls.RemoveAt(i)
            c.Dispose()
        Next
        CategoryButtonList.RemoveAll(Function(b) b.IsDisposed)

        Dim btn As New CategoryClone(Rs.CategoryImg)
        btn.CategoryName = HomeName
        target.Controls.Add(btn)
        CategoryButtonList.Add(btn)
        UpdateCategorySelection()
        AppLog.Write($"BuildHomeButton: added to '{target.Name}', visible={target.Visible}, bounds={target.Bounds}")
    End Sub

    ' Moves a panel onto a form/container, replacing the one currently shown
    Public Const SlideDurationMs As Integer = 100        ' 0.1 s

    Public Function ShowCategoryPanel(host As Control, categoryName As String,
                                      Optional subCategory As String = Nothing,
                                      Optional animate As Boolean = True) As Boolean
        Dim panel As FlowLayoutPanel = Nothing
        AppLog.Write($"ShowCategoryPanel: '{categoryName}' on host '{host?.Name}'")
        If Not MenuPanels.TryGetValue(categoryName, panel) Then
            AppLog.Write($"ShowCategoryPanel: NO PANEL named '{categoryName}'. Stored: {String.Join(", ", MenuPanels.Keys)}")
            Return False
        End If

        CloseAllPopups()

        ' clicking the category that is already open doesn't replay the slide
        If panel Is CurrentPanel AndAlso panel.Parent IsNot Nothing Then animate = False

        If CurrentPanel IsNot Nothing AndAlso CurrentPanel.Parent IsNot Nothing Then
            CurrentPanel.Parent.Controls.Remove(CurrentPanel)   ' stays alive in MenuPanels
        End If

        If String.Equals(categoryName, HomeName, StringComparison.OrdinalIgnoreCase) Then
            CurrentCategory = Nothing          ' Home isn't in MenuDataManager.Menu
        Else
            SetCategory(categoryName)
        End If
        CurrentSubCategory = subCategory

        Dim menuPanel = TryCast(panel, MenuPanelClone)
        If menuPanel IsNot Nothing Then menuPanel.FilterBySubCategory(subCategory)

        PanelHost = host
        If PanelAnchor Is Nothing Then
            ' no anchor: keep the template's own position
        Else
            panel.Bounds = PanelAnchor.Bounds
        End If

        Dim targetTop As Integer = panel.Top
        If animate Then panel.Top = host.ClientSize.Height     ' start just below the visible area
        host.Controls.Add(panel)
        AppLog.Write($"ShowCategoryPanel: added '{panel.Name}' bounds={panel.Bounds}, " &
                     $"controls={panel.Controls.Count}, anchor={If(PanelAnchor Is Nothing, "none", PanelAnchor.Name)}")
        panel.BringToFront()
        If animate Then
            SlideIn(panel, host.ClientSize.Height, targetTop, SlideDurationMs)
        Else
            slideVersion += 1                                   ' cancels any slide still running
        End If
        CurrentPanel = panel
        CurrentPanelName = categoryName
        UpdateCategorySelection()
        Return True
    End Function

    ' Slides a panel straight up (only Top changes) using TweenModule
    Private slideVersion As Integer = 0

    Private Async Sub SlideIn(panel As Control, startTop As Integer, targetTop As Integer, durationMs As Integer)
        slideVersion += 1
        Dim myVersion As Integer = slideVersion      ' a newer slide makes this one stop updating

        Try
            Await TweenValue(startTop, targetTop, durationMs,
                             Sub(v As Single)
                                 If myVersion = slideVersion AndAlso Not panel.IsDisposed Then
                                     panel.Top = CInt(v)
                                 End If
                             End Sub,
                             EasingStyle.Quad)
        Catch ex As Exception
            AppLog.Write($"SlideIn error: {ex.Message}")
            If Not panel.IsDisposed Then panel.Top = targetTop
        End Try
    End Sub

    ' Used by clicks: switch category on whatever host is already showing panels
    Public Function NavigateTo(categoryName As String) As Boolean
        If PanelHost Is Nothing Then
            AppLog.Write($"NavigateTo('{categoryName}'): PanelHost is Nothing (InitPanelHost not called)")
            Return False
        End If
        Return ShowCategoryPanel(PanelHost, categoryName)
    End Function

    Public Sub RefreshSubCategoryFilter()
        Dim p = TryCast(CurrentPanel, MenuPanelClone)
        If p IsNot Nothing Then p.FilterBySubCategory(CurrentSubCategory)
    End Sub

End Module
