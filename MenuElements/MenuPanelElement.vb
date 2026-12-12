Imports System.Drawing
Imports System.Windows.Forms

' ============================================================
' CLONE: MenuPanelTemplate (holds header/subcategory bar + MenuItemClones)
' ============================================================
Public Class MenuPanelClone
    Inherits FlowLayoutPanel

    Private ReadOnly itemTemplate As Panel

    Public Sub New(flowTemplate As FlowLayoutPanel, itemTemplate As Panel)
        CopyProperties(flowTemplate, Me)
        Me.itemTemplate = itemTemplate
    End Sub

    ' Used when the category has no subcategories
    Public Sub AddHeader(headerTemplate As Label, text As String)
        Dim lbl = DirectCast(CloneControl(headerTemplate), Label)
        lbl.Text = text
        Controls.Add(lbl)
        SetFlowBreak(lbl, True)          ' items start on the next row
    End Sub

    ' Used when the category has subcategories
    Public Sub AddSubCategoryBar(flowTemplate As FlowLayoutPanel,
                                 buttonTemplate As RoundedSubCategoryButton,
                                 subs As List(Of String))
        Dim bar As New SubCategoryFlowClone(flowTemplate, buttonTemplate)
        bar.AddSubCategory(AllSubCategory)          ' "All" is always the first button
        For Each s In subs
            bar.AddSubCategory(s)
        Next
        Controls.Add(bar)
        SetFlowBreak(bar, True)
    End Sub

    Public Function AddItem(itemName As String, data As MenuItem) As MenuItemClone
        Dim card As New MenuItemClone(itemTemplate)
        card.Bind(itemName, data)
        Controls.Add(card)
        Return card
    End Function

    Public Sub ClearItems()
        For Each card In Controls.OfType(Of MenuItemClone)().ToList()
            Controls.Remove(card)
            card.Dispose()
        Next
    End Sub

    ' Only touches MenuItemClones, so the header/subcategory bar always stays
    Public Sub FilterBySubCategory(subName As String)
        For Each c As Control In Controls
            Dim card = TryCast(c, MenuItemClone)
            If card Is Nothing Then Continue For

            Dim data = TryCast(card.Tag, MenuItem)
            card.Visible = String.IsNullOrEmpty(subName) OrElse
                           (data IsNot Nothing AndAlso
                            String.Equals(data.SubCategory, subName,
                                          StringComparison.OrdinalIgnoreCase))
        Next

        ' no subcategory chosen = the "All" button is the selected one
        Dim bar = Controls.OfType(Of SubCategoryFlowClone)().FirstOrDefault()
        If bar IsNot Nothing Then
            bar.SetSelected(If(String.IsNullOrEmpty(subName), AllSubCategory, subName))
        End If
    End Sub
End Class
