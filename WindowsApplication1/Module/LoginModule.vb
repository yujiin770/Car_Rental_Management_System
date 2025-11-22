Module LoginModule
    Public isLoggedIn As Boolean = False
    Public attemptLogin As Boolean = False
    Public password As String

    Function enterMainForm()
        LoginForm.Hide()
        Main.lblEmail.Text = LoginForm.UserNameTextBox.Text
        Main.Show()
        Main.SwitchPanel(frmDashboard)

        Return 0
    End Function

    'Checks if Username and password matched together
    Function LoginCheck(ByVal textValue As String)
        LoginForm.lblWarning.Text = textValue
        LoginForm.loadingProgress.Visible = True
        LoginForm.panelMain.Enabled = False
        LoginFailTimer.Start()
        Return 0
    End Function
    Public WithEvents LoginFailTimer As New Timer With {.Interval = 2000}
    Public Sub LoginFailTimer_Tick(ByVal sender As Object, ByVal e As EventArgs) Handles LoginFailTimer.Tick
        LoginForm.loadingProgress.Visible = False
        LoginForm.lblWarning.Visible = False
        LoginForm.panelMain.Enabled = True
        LoginForm.lblWarning.Visible = True
        LoginForm.ThreeSecondTimer.Start()
        If LoginForm.PasswordTextBox.Text <> Password Then LoginForm.StartShake()
        LoginForm.PasswordTextBox.Clear()
        LoginFailTimer.Stop()
    End Sub
    Public WithEvents LoginSuccessTimer As New Timer With {.Interval = 2000}
    Public Sub LoginSuccessTimer_Tick(ByVal sender As Object, ByVal e As EventArgs) Handles LoginSuccessTimer.Tick
        LoginForm.loadingProgress.Visible = False
        LoginSuccessTimer.Stop()
        isLoggedIn = True
        attemptLogin = True
    End Sub

End Module
