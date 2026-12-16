Imports System.ComponentModel
Imports System.Drawing
Imports System.Reflection
Imports System.Windows.Forms

' ============================================================
' Helpers: shared functions used by every file in this folder
'   - finding controls (by type, Tag or name)
'   - cloning a template control and its children
'   - click forwarding, icons / images, the "selected" look settings
' ============================================================
Public Module Helpers

    ' ============================================================
    ' FINDING CONTROLS
    ' ============================================================
    Friend Function FindFirst(Of T As Control)(parent As Control) As T
        For Each c As Control In parent.Controls
            Dim hit = TryCast(c, T)
            If hit IsNot Nothing Then Return hit
            Dim deeper = FindFirst(Of T)(c)
            If deeper IsNot Nothing Then Return deeper
        Next
        Return Nothing
    End Function

    ' ============================================================
    ' ICONS: turns the Icon text from Data.json into an Image
    ' Accepts a resource name from Resources.resx, with or without the extension / full path:
    '   "Burger"   "Burger.png"   "ATMSS.My.Resources.Resources.Burger.png"
    ' Falls back to an image file path (absolute, or relative to the .exe).
    ' ============================================================
    Public Function LoadIcon(iconText As String) As Image
        If String.IsNullOrWhiteSpace(iconText) Then Return Nothing

        Dim key As String = iconText.Trim()

        ' drop the namespace prefix if it was pasted in
        Const prefix As String = "ATMSS.My.Resources.Resources."
        If key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) Then
            key = key.Substring(prefix.Length)
        End If

        ' 1) image file on disk
        Try
            Dim filePath As String = key
            If Not System.IO.Path.IsPathRooted(filePath) Then
                filePath = System.IO.Path.Combine(Application.StartupPath, filePath)
            End If
            If System.IO.File.Exists(filePath) Then
                Using src As New Bitmap(filePath)
                    Return New Bitmap(src)          ' copy so the file isn't locked
                End Using
            End If
        Catch ex As Exception
            AppLog.Write($"LoadIcon: could not read file '{key}': {ex.Message}")
        End Try

        ' 2) embedded resource: strip a trailing image extension
        For Each ext In {".png", ".jpg", ".jpeg", ".gif", ".bmp"}
            If key.EndsWith(ext, StringComparison.OrdinalIgnoreCase) Then
                key = key.Substring(0, key.Length - ext.Length)
                Exit For
            End If
        Next

        Dim rm = Global.ATMSS.My.Resources.Resources.ResourceManager
        Dim obj As Object = rm.GetObject(key)

        If obj Is Nothing Then   ' second try, ignoring upper/lower case
            Dim resSet = rm.GetResourceSet(System.Globalization.CultureInfo.InvariantCulture, True, True)
            If resSet IsNot Nothing Then obj = resSet.GetObject(key, True)
        End If

        Dim img = TryCast(obj, Image)
        If img Is Nothing Then
            AppLog.Write($"LoadIcon: no resource or file found for '{iconText}' (looked up '{key}')")
        End If
        Return img
    End Function

    ' ============================================================
    ' SELECTED-STATE LOOK
    ' ============================================================
    ' resource names (Resources tab, no extension) of the "selected" button images
    Public Const CategorySelectedImage As String = "Label_yellow"
    Public Const SubCategorySelectedImage As String = "YellowSubCategoryButton"
    Public ReadOnly SelectedTextColor As Color = Color.FromArgb(&HFC, &HDB, &H21)   ' #FCDB21

    Public ReadOnly CouponOkColor As Color = Color.FromArgb(0, 150, 60)       ' green
    Public ReadOnly CouponErrorColor As Color = Color.FromArgb(200, 30, 30)   ' red

    Private ReadOnly ImageCache As New Dictionary(Of String, Image)()

    Friend Function CachedImage(name As String) As Image
        Dim img As Image = Nothing
        If Not ImageCache.TryGetValue(name, img) Then
            img = LoadIcon(name)
            ImageCache(name) = img
        End If
        Return img
    End Function

    ' Moves a label onto the picture behind it with a transparent background, so a
    ' changed text colour is drawn over the image instead of over a solid label box
    Friend Sub PutLabelOnImage(lbl As Label, pic As PictureBox)
        ' if the picture is somewhere else (e.g. a small icon beside the text) leave the label alone,
        ' otherwise it would end up outside the picture and be cut off
        If Not pic.Bounds.Contains(lbl.Bounds) Then Return

        Dim offset As New Point(lbl.Left - pic.Left, lbl.Top - pic.Top)
        lbl.Parent.Controls.Remove(lbl)
        pic.Controls.Add(lbl)
        lbl.Location = offset
        lbl.BackColor = Color.Transparent
    End Sub

    ' ---- look of the toggle buttons ----
    ' resource name of the "toggled on" image. Add the image to Resources with this name later;
    ' until then the text colour (#FCDB21) shows that it is on.
    Public Const AdditionSelectedImage As String = "AdditionButtonOn"

    ' ============================================================
    ' TAG HELPERS (BuyPanel controls are found by their Tag)
    ' ============================================================
    Friend Function FindByTag(parent As Control, tag As String) As Control
        For Each c As Control In parent.Controls
            If String.Equals(TryCast(c.Tag, String), tag, StringComparison.OrdinalIgnoreCase) Then Return c
            Dim deeper As Control = FindByTag(c, tag)
            If deeper IsNot Nothing Then Return deeper
        Next
        Return Nothing
    End Function

    ' Tag first, then control name (so either one works in the designer)
    Friend Function FindByTagOrName(parent As Control, key As String) As Control
        Dim hit As Control = FindByTag(parent, key)
        If hit IsNot Nothing Then Return hit
        Dim found = parent.Controls.Find(key, True)
        If found.Length > 0 Then Return found(0)
        Return Nothing
    End Function

    Friend Function RequireByTag(Of T As Control)(parent As Control, tag As String) As T
        Dim hit As T = TryCast(FindByTag(parent, tag), T)
        If hit Is Nothing Then
            Throw New InvalidOperationException($"Rs.BuyPanel needs a {GetType(T).Name} with Tag '{tag}'.")
        End If
        Return hit
    End Function

    Friend Function FindUntaggedPicture(parent As Control) As PictureBox
        For Each c As Control In parent.Controls
            Dim pb = TryCast(c, PictureBox)
            If pb IsNot Nothing AndAlso String.IsNullOrEmpty(TryCast(pb.Tag, String)) Then Return pb
            Dim deeper = FindUntaggedPicture(c)
            If deeper IsNot Nothing Then Return deeper
        Next
        Return Nothing
    End Function

    Private ReadOnly SkipProps As New HashSet(Of String) From {
        "Parent", "TopLevelControl", "Site", "Handle", "Region", "Capture",
        "WindowTarget", "ContextMenuStrip", "Visible", "Bounds",
        "ClientSize", "DisplayRectangle"
    }

    Friend Function CloneControl(source As Control) As Control
        Dim copy As Control = DirectCast(Activator.CreateInstance(source.GetType()), Control)
        CopyProperties(source, copy)
        For Each child As Control In source.Controls
            copy.Controls.Add(CloneControl(child))
        Next
        Return copy
    End Function

    Friend Sub CopyProperties(source As Control, target As Control)
        For Each prop As PropertyInfo In source.GetType().GetProperties()
            If Not (prop.CanRead AndAlso prop.CanWrite) Then Continue For
            If prop.GetIndexParameters().Length > 0 Then Continue For
            If SkipProps.Contains(prop.Name) Then Continue For

            Dim vis = prop.GetCustomAttributes(GetType(DesignerSerializationVisibilityAttribute), True)
            If vis.Length > 0 AndAlso
               DirectCast(vis(0), DesignerSerializationVisibilityAttribute).Visibility <>
               DesignerSerializationVisibility.Visible Then Continue For

            Try
                prop.SetValue(target, prop.GetValue(source))
            Catch
                ' ignore properties that can't be copied
            End Try
        Next
        target.Name = source.Name
    End Sub

    Friend Function FindChild(Of T As Control)(parent As Control, name As String) As T
        Dim found = parent.Controls.Find(name, True)
        If found.Length = 0 Then
            Throw New InvalidOperationException($"Template is missing a child control named '{name}'.")
        End If
        Return DirectCast(found(0), T)
    End Function

    ' Makes a click on ANY descendant count as a click on the owner
    Friend Sub ForwardClicks(owner As Control, handler As EventHandler)
        AddHandler owner.ControlAdded, Sub(s, e) HookClick(e.Control, handler)
        For Each c As Control In owner.Controls
            HookClick(c, handler)
        Next
    End Sub

    Friend Sub HookClick(c As Control, handler As EventHandler)
        RemoveHandler c.Click, handler
        AddHandler c.Click, handler
        AddHandler c.ControlAdded, Sub(s, e) HookClick(e.Control, handler)
        For Each child As Control In c.Controls
            HookClick(child, handler)
        Next
    End Sub


End Module
