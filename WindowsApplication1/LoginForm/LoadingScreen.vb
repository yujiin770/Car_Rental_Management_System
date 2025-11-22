Public Class LoadingScreen

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tmr_progbar.Tick
        If Guna2CircleProgressBar1.Value < Guna2CircleProgressBar1.Maximum Then
            Guna2CircleProgressBar1.Value += 3
            Guna2CircleProgressBar1.Text = Guna2CircleProgressBar1.Value.ToString() & "%"
        Else
            Me.Hide()
            tmr_progbar.Stop()
            LoginForm.Show()
        End If
    End Sub


    Private Sub LoadingScreen_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Guna2CircleProgressBar1.Value = 0
        Guna2CircleProgressBar1.Minimum = 0
        Guna2CircleProgressBar1.Maximum = 100
        tmr_progbar.Interval = 100
        tmr_progbar.Start()
    End Sub

    Private Sub tmr_progbar_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tmr_progbar.Tick

    End Sub
End Class