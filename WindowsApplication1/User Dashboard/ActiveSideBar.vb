Public Class ActiveSideBar

    Dim panelOffset = 200
    Private Sub btnBurger_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBurger.Click
        Main.SwitchToggle = True
        Main.GunaSlideLeft.ShowSync(btnMainPanel)
        Main.FixMainBodyPanel()
        Me.Hide()
        Main.btnMainPanel.Show()
        Main.btnMainPanel.BringToFront()
    End Sub

   Private Sub DashboardBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DashboardBtn.Click
        frmDashboard.LoadVehicleStats()
        Main.AnimationBeforePanel(frmDashboard)

        ' Call both so they stay in sync
        Main.BtnDashboard()
        Me.BtnDashboard()
    End Sub
    Private Sub VehiclesBtn_Click(ByVal sender As Object, ByVal e As EventArgs) Handles VehiclesBtn.Click
        Main.AnimationBeforePanel(FrmVehicles)

        Main.BtnVehicle()
        Me.BtnVehicle()
    End Sub

    Private Sub NewRentalBtn_Click(ByVal sender As Object, ByVal e As EventArgs) Handles NewRentalBtn.Click
        Main.AnimationBeforePanel(FrmNewRental)

        Main.BtnNewRental()
        Me.BtnNewRental()
    End Sub

    Private Sub ReturnCarBtn_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ReturnCarBtn.Click
        Main.AnimationBeforePanel(FrmReturnCar)

        Main.BtnCarReturn()
        Me.BtnCarReturn()
    End Sub

    Private Sub ReportsBtn_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ReportsBtn.Click
        Main.AnimationBeforePanel(FrmReports)

        Main.BtnReports()
        Me.BtnReports()
        Me.BtnReports()
    End Sub

    Private Sub RecycleBin_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RecycleBin.Click
        'RecycleBin.BaseColor = Color.FromArgb(150, 30, 30)
        Main.AnimationBeforePanel(FrmRecycleBin)
        Main.BtnRecycleBin()
        Me.BtnRecycleBin()
    End Sub

    Private Sub LogoutBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LogoutBtn.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to log out?", "Log Out Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            LoginForm.UserNameTextBox.Focus()
            LoginForm.UserNameTextBox.Text = Nothing
            LoginForm.PasswordTextBox.Text = Nothing
            LoginForm.Show()
            Main.BtnBackColor()
            LoginForm.UserNameTextBox.Focus()
            Me.Hide()
        End If
    End Sub


    ' Define your active/inactive colors
    Private ReadOnly ActiveColor As Color = Color.FromArgb(150, 30, 30)
    Private ReadOnly InactiveColor As Color = Color.FromArgb(60, 60, 60)

    ' List of buttons
    Private Buttons As List(Of Guna.UI.WinForms.GunaButton)


    ' Highlight helper
    Private Sub HighlightButton(ByVal selectedBtn As Guna.UI.WinForms.GunaButton)
        If Buttons Is Nothing Then Exit Sub ' safety check
        For Each btn As Guna.UI.WinForms.GunaButton In Buttons
            btn.BaseColor = If(btn Is selectedBtn, ActiveColor, InactiveColor)
        Next
    End Sub

' Only highlight this form’s buttons
    Public Sub BtnDashboard()
        HighlightButtons(DashboardBtn, Buttons)
    End Sub

    Public Sub BtnVehicle()
        HighlightButtons(VehiclesBtn, Buttons)
    End Sub

    Public Sub BtnNewRental()
        HighlightButtons(NewRentalBtn, Buttons)
    End Sub

    Public Sub BtnCarReturn()
        HighlightButtons(ReturnCarBtn, Buttons)
    End Sub

    Public Sub BtnReports()
        HighlightButtons(ReportsBtn, Buttons)
    End Sub

    Public Sub BtnBackColor()
        HighlightButtons(DashboardBtn, Buttons)
    End Sub

    Public Sub BtnRecycleBin()
        HighlightButtons(RecycleBin, Buttons)
    End Sub


    Private Sub ActiveSideBar_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Buttons = New List(Of Guna.UI.WinForms.GunaButton) From {
            DashboardBtn, VehiclesBtn, RecycleBin,
        NewRentalBtn, ReturnCarBtn, ReportsBtn
        }
        SidebarHelper.HighlightButtons(DashboardBtn, Buttons)
    End Sub
End Class