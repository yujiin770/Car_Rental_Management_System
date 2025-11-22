Public Class ShowRentedVehicle

    ' ---------- Drag window ----------
    Private isDragging As Boolean = False
    Private offset As Point

    Private Sub windowControl_MouseDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles windowControl.MouseDown
        If e.Button = MouseButtons.Left Then
            isDragging = True
            Dim control As Control = CType(sender, Control)
            Dim screenPos As Point = control.PointToScreen(e.Location)
            offset = New Point(screenPos.X - Me.Left, screenPos.Y - Me.Top)
        End If
    End Sub

    Private Sub windowControl_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles windowControl.MouseMove
        If isDragging Then
            Me.Left = Cursor.Position.X - offset.X
            Me.Top = Cursor.Position.Y - offset.Y
        End If
    End Sub

    Private Sub windowControl_MouseUp(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles windowControl.MouseUp
        If e.Button = MouseButtons.Left Then
            isDragging = False
        End If
    End Sub

    Public isCustomer2Find As Boolean
    Private Sub Guna2ControlBox2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Guna2ControlBox2.Click
        If isCustomer2Find Then
            FrmCustomer2Find.Enabled = True
            FrmCustomer2Find.BringToFront()
        Else
            FrmCustomers2.Enabled = True
            FrmCustomers2.BringToFront()
        End If
    End Sub

    Private Sub FrmReturnCarCancelFind_FormClosed(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed
        If isCustomer2Find Then
            FrmCustomer2Find.Enabled = True
            FrmCustomer2Find.BringToFront()
        Else
            FrmCustomers2.Enabled = True
            FrmCustomers2.BringToFront()
        End If
    End Sub
End Class