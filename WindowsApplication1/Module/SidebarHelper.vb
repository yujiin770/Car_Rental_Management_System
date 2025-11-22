Module SidebarHelper
    Private ReadOnly ActiveColor As Color = Color.FromArgb(150, 30, 30)
    Private ReadOnly InactiveColor As Color = Color.FromArgb(60, 60, 60)

    Public Sub HighlightButtons(ByVal selectedBtn As Guna.UI.WinForms.GunaButton, ByVal buttons As List(Of Guna.UI.WinForms.GunaButton))
        If buttons Is Nothing OrElse buttons.Count = 0 Then Exit Sub ' Prevent null reference

        For Each btn In buttons
            btn.BaseColor = If(btn Is selectedBtn, ActiveColor, InactiveColor)
        Next
    End Sub
End Module
