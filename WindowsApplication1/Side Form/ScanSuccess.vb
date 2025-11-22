Public Class ScanSuccess

    Private Sub Guna2ControlBox2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Main.Enabled = True
        Main.BringToFront()
    End Sub

    Private Sub ScanSuccess_FormClosed(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed
        Main.Enabled = True
        Main.BringToFront()
    End Sub
End Class