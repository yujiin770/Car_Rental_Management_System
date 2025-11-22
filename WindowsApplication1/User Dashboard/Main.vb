Imports System.Data.SqlClient
Imports System.Drawing.Drawing2D
Imports System.Diagnostics
Imports Newtonsoft.Json.Linq
Imports System.Net      ' <-- Required for WebRequest/WebResponse
Imports System.IO
Imports System.Threading.Tasks

Public Class Main


    ' ---------- Main Load ----------
    Friend manilaTime As DateTime = DateTime.Now
    Private Sub Main_Load_Complete(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' Make sure btnNotification exists
        NotificationCardManager.Initialize(BtnNotification)
        'loadtest()
        ' ---------- Rounded region ----------
        Dim radius As Integer = 50
        Dim bounds As New Rectangle(0, 0, Me.Width, Me.Height)
        Dim path As New GraphicsPath()
        path.AddArc(bounds.X, bounds.Y, radius, radius, 180, 90)
        path.AddArc(bounds.Right - radius, bounds.Y, radius, radius, 270, 90)
        path.AddArc(bounds.Right - radius, bounds.Bottom - radius, radius, radius, 0, 90)
        path.AddArc(bounds.X, bounds.Bottom - radius, radius, radius, 90, 90)
        path.CloseAllFigures()
        Me.Region = New Region(path)

        ' ---------- Initialize buttons ----------
        Buttons = New List(Of Guna.UI.WinForms.GunaButton) From {
            DashboardBtn, VehiclesBtn, RecycleBin,
        NewRentalBtn, ReturnCarBtn, ReportsBtn
        }
        SidebarHelper.HighlightButtons(DashboardBtn, Buttons)

        ' ---------- Runtime-only code ----------
        If Not Me.DesignMode Then
            ' Show client form
            Client.Show()

            ' Load dashboard stats
            frmDashboard.LoadVehicleStats()

            ' Preload other forms
            SwitchPanel(FrmNewRental)
            SwitchPanel(FrmReports)
            SwitchPanel(FrmReturnCar)
            SwitchPanel(FrmVehicles)
            SwitchPanel(frmDashboard)

            ' ActiveSideBar preload
            ActiveSideBar.TopLevel = False
            Me.Controls.Add(ActiveSideBar)
            ActiveSideBar.Show()
            ActiveSideBar.Visible = False

            ' ---------- Database logging ----------
            currentLogId = InsertSystemLog("Program Started")
            dbLogTimer.Interval = 1000
            dbLogTimer.Start()

            ' ---------- Load online/offline mode ----------
            LoadOnlineMode()
        End If
    End Sub

    ' ---------- Timer Tick ----------
    Dim tickCounter As Byte
    Dim counter As Integer
    Private Sub dbLogTimer_Tick(ByVal sender As Object, ByVal e As EventArgs) Handles dbLogTimer.Tick

        ' NotificationManager.ShowNotification(Me, "Car rented successfully (" & counter & ")", Color.Gold)
        'counter += 1
        DetectTimeJump()

 
        'Clean every 10 seconds
        System.GC.Collect()
        System.GC.WaitForPendingFinalizers()

        ' Increment Manila time by 1 sec (works for offline/online)
        manilaTime = manilaTime.AddSeconds(1)

        ' Display pretty format for UI
        Dim formatted = manilaTime.ToString("MMMM dd, yyyy - hh:mm:ss tt")
        lblDateAndTimeFull.Text = formatted

        ' Always keep SQL format ready
        Dim sqlDateTime As String = manilaTime.ToString("yyyy-MM-dd HH:mm:ss")
        FrmCustomerCRUD.sqlDateTime = sqlDateTime  ' (declare sqlDateTime as Public in Main)

        UpdateOpenForms(manilaTime)

        ' ---------- AUTO DELETE OLD RECORDS (OLDER THAN 30 DAYS) ----------
        Try
            Using conn As New SqlConnection(connString)
                conn.Open()
                Using cmd As New SqlCommand("DELETE FROM RecycleBin WHERE DeletedOn <= @ThresholdDate", conn)
                    Dim thresholdDate As String = manilaTime.AddDays(-30).ToString("yyyy-MM-dd HH:mm:ss")
                    cmd.Parameters.AddWithValue("@ThresholdDate", thresholdDate)
                    Dim rowsDeleted As Integer = cmd.ExecuteNonQuery()
                    If rowsDeleted > 0 Then
                        UpdateSystemLog(rowsDeleted & " old records deleted from RecycleBin automatically.")
                    End If
                End Using
            End Using

            tickCounter += 1
            If tickCounter >= 60 Then ' (10 sec interval * 300 = 3000 sec = 1 minute)
                System.GC.Collect()
                System.GC.WaitForPendingFinalizers()
                tickCounter = 0
                UpdateSystemLog("Memory cleanup triggered automatically.")
            End If
        Catch ex As Exception
            UpdateSystemLog("Error deleting old RecycleBin records: " & ex.Message)
        End Try

        'UPDATE LOG
        If SettingsTabLogs.checkAutoLogUpdate.Checked Then SettingsTabLogs.SettingsTabLogsLoad()
        Try
            Client.TimeandDateLbl.Text = formatted
        Catch
        End Try
    End Sub


    Private Sub UpdateOpenForms(ByVal currentTime As DateTime)
        ' Update FrmCustomerCRUD if open
        For Each f As Form In Application.OpenForms
            If TypeOf f Is FrmCustomerCRUD Then
                Dim frm As FrmCustomerCRUD = CType(f, FrmCustomerCRUD)
                frm.SyncDateTime(currentTime)
            ElseIf TypeOf f Is FrmCarsCRUD Then
                Dim frmCar As FrmCarsCRUD = CType(f, FrmCarsCRUD)
                frmCar.SyncDateTime(currentTime)
            End If
        Next
    End Sub



    Dim lblDateAndTime As Object

    ' ---------- Easing / Animation ----------
    Public Function easeInQuart(ByVal x As Double) As Double
        Return x * x * x * x
    End Function

    Public Function easeOutQuart(ByVal x As Double) As Double
        Return 1 - Math.Pow(1 - x, 4)
    End Function

    Dim count As Double = 0
    Dim windowChange As Boolean = False
    Dim windowPreviousName As Form = frmDashboard
    Dim windowName As Form = frmDashboard

    ' ---------- Database Logging ----------
    Private WithEvents dbLogTimer As New Timer()
    Public currentLogId As Integer = 0

    ' ---------- Insert system log ----------
    Private Function InsertSystemLog(ByVal actionDesc As String, Optional ByVal category As String = "General") As Integer
        Dim newId As Integer = 0
        Try
            Using conn As New SqlConnection(Utilities.connString)
                conn.Open()
                ' Delete old logs beyond 1000 rows and insert new log in one command
                Dim query As String = "WITH OldLogs AS (SELECT LogID, ROW_NUMBER() OVER (ORDER BY ServerTime DESC) AS rn FROM SystemLogs) DELETE FROM OldLogs WHERE rn > 999; INSERT INTO SystemLogs (ActionDesc, ServerTime, Category) OUTPUT INSERTED.LogID VALUES (@actionDesc, GETDATE(), @category);"
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@actionDesc", actionDesc)
                    cmd.Parameters.AddWithValue("@category", category)
                    newId = Convert.ToInt32(cmd.ExecuteScalar())
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine("InsertSystemLog error: " & ex.Message)
        End Try
        Return newId
    End Function

   



    Private Sub LoadOnlineMode()
        Try
            Using conn As New SqlConnection(Utilities.connString)
                conn.Open()
                Dim query As String = "SELECT TOP 1 IsOnline FROM Settings"
                Using cmd As New SqlCommand(query, conn)
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot Nothing Then
                        IsOnline = Convert.ToBoolean(result)
                    Else
                        ' Fallback if no setting exists
                        IsOnline = False
                    End If
                End Using
            End Using

            ' Initialize manilaTime
            manilaTime = If(IsOnline, FetchServerTime(), DateTime.Now)

        Catch ex As Exception
            Debug.WriteLine("LoadOnlineMode error: " & ex.Message)
            IsOnline = False
            manilaTime = DateTime.Now
        End Try
    End Sub


    ' ---------- Fetch server time ----------
    Private Function FetchServerTime() As DateTime
        Try
            Using conn As New SqlConnection(Utilities.connString)
                conn.Open()
                Using cmd As New SqlCommand("SELECT GETDATE()", conn)
                    Return Convert.ToDateTime(cmd.ExecuteScalar())
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine("FetchServerTime error: " & ex.Message)
            Return DateTime.Now
        End Try
    End Function

    ' ---------- Update online mode ----------
    Public Sub SetOnlineMode(ByVal value As Boolean)
        Try
            Using conn As New SqlConnection(Utilities.connString)
                conn.Open()
                Using cmd As New SqlCommand("UPDATE Settings SET IsOnline=@online", conn)
                    cmd.Parameters.AddWithValue("@online", value)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            IsOnline = value
            manilaTime = If(IsOnline, FetchServerTime(), DateTime.Now)
            SettingsAdmin.GunaWinSwitch1.Checked = isOnline
            InsertSystemLog("Switched to " & If(IsOnline, "Online", "Offline") & " Mode")
        Catch ex As Exception
            Debug.WriteLine("SetOnlineMode error: " & ex.Message)
        End Try
    End Sub



    ' ---------- Animation before panel ----------
    Public Sub AnimationBeforePanel(ByVal FormName As Form)
        windowName = FormName
        For Each ctrl As Control In Me.btnMainPanel.Controls
            If TypeOf ctrl Is Guna.UI.WinForms.GunaButton Then
                CType(ctrl, Guna.UI.WinForms.GunaButton).Enabled = False
            End If
        Next

        For Each ctrl As Control In windowPreviousName.Controls
            GunaTransparent.HideSync(ctrl)
        Next
        For Each ctrl As Control In windowName.Controls
            GunaTransparent.HideSync(ctrl)
        Next

        windowPreviousName = windowName
        MainPanel.Controls.Clear()
        frameTimer.Start()
        frmTransition.TopLevel = False
        frmTransition.Show()
        frmTransition.Dock = DockStyle.Fill
        MainPanel.Controls.Add(frmTransition)
    End Sub

    Private Sub frameTimer_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles frameTimer.Tick
        If Not count >= 1 Then
            count += 0.01
            frmTransition.panelAnim.LineLeft += easeInQuart(count) * 100
        ElseIf Not frmTransition.panelAnim.LineLeft <= 0 Then
            If Not windowChange Then
                windowChange = True
                SwitchPanel(windowName)
                MainPanel.BringToFront()
                For Each ctrl As Control In windowName.Controls
                    GunaTransparent.ShowSync(ctrl)
                Next
                For Each ctrl As Control In Me.btnMainPanel.Controls
                    If TypeOf ctrl Is Guna.UI.WinForms.GunaButton Then
                        CType(ctrl, Guna.UI.WinForms.GunaButton).Enabled = True
                    End If
                Next
            End If
            frmTransition.panelAnim.LineLeft = 0
            count = 0
            frameTimer.Stop()
            windowChange = False
            btnMainPanel.BringToFront()
            ActiveSideBar.BringToFront()
        End If
    End Sub

    ' ---------- Panel switching ----------
    Sub SwitchPanel(ByVal panel As Form, Optional ByVal visibility As Boolean = True)
        MainPanel.Controls.Clear()
        panel.TopLevel = False
        MainPanel.Controls.Add(panel)
        panel.Visible = visibility
    End Sub

    ' ---------- Button Handlers ----------
    Private Sub DashboardBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DashboardBtn.Click
        frmDashboard.LoadVehicleStats()
        AnimationBeforePanel(frmDashboard)
        Me.BtnDashboard()
        ActiveSideBar.BtnDashboard()
    End Sub

    Private Sub VehiclesBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles VehiclesBtn.Click
        AnimationBeforePanel(FrmVehicles)
        Me.BtnVehicle()
        ActiveSideBar.BtnVehicle()
    End Sub

    Private Sub NewRentalBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NewRentalBtn.Click
        AnimationBeforePanel(FrmNewRental)
        Me.BtnNewRental()
        ActiveSideBar.BtnNewRental()
    End Sub

    Private Sub ReturnCarBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReturnCarBtn.Click
        AnimationBeforePanel(FrmReturnCar)
        Me.BtnCarReturn()
        ActiveSideBar.BtnCarReturn()
    End Sub

    Private Sub ReportsBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReportsBtn.Click
        AnimationBeforePanel(FrmReports)
        Me.BtnReports()
        ActiveSideBar.BtnReports()
    End Sub

    Private Sub btnRecycle_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RecycleBin.Click
        AnimationBeforePanel(FrmRecycleBin)
        Me.BtnReports()
        BtnRecycleBin()
        ActiveSideBar.BtnRecycleBin()
    End Sub

    ' ---------- Button highlight ----------
    Private ReadOnly ActiveColor As Color = Color.FromArgb(150, 30, 30)
    Private ReadOnly InactiveColor As Color = Color.FromArgb(60, 60, 60)
    Private Buttons As List(Of Guna.UI.WinForms.GunaButton)

    Public Sub HighlightButton(ByVal selectedBtn As Guna.UI.WinForms.GunaButton)
        If Buttons Is Nothing Then Exit Sub
        For Each btn As Guna.UI.WinForms.GunaButton In Buttons
            btn.BaseColor = If(btn Is selectedBtn, ActiveColor, InactiveColor)
        Next
    End Sub

    Public Sub BtnDashboard()
        HighlightButton(DashboardBtn)
    End Sub
    Public Sub BtnVehicle()
        HighlightButton(VehiclesBtn)
    End Sub
    Public Sub BtnNewRental()
        HighlightButton(NewRentalBtn)
    End Sub
    Public Sub BtnCarReturn()
        HighlightButton(ReturnCarBtn)
    End Sub
    Public Sub BtnReports()
        HighlightButton(ReportsBtn)
    End Sub
    Public Sub BtnBackColor()
        HighlightButton(DashboardBtn)
    End Sub
    Public Sub BtnRecycleBin()
        HighlightButton(RecycleBin)
    End Sub

    ' ---------- Logout ----------
    Private Sub LogoutBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LogoutBtn.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to log out?", "Log Out Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            LoginForm.UserNameTextBox.Focus()
            LoginForm.UserNameTextBox.Text = Nothing
            LoginForm.PasswordTextBox.Text = Nothing
            LoginForm.Show()
            BtnBackColor()
            LoginForm.UserNameTextBox.Focus()
            Me.Hide()
            lblEmail.Text = "N/A"
            LoginForm.SignInButton.Enabled = True
            LoginForm.lblWarning.Visible = False
        End If
    End Sub

    ' ---------- Rounded Corners ----------
    Private Sub Main_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Me.Paint
        Dim radius As Integer = 50
        Dim bounds As New Rectangle(0, 0, Me.Width, Me.Height)
        Dim path As New GraphicsPath()
        path.AddArc(bounds.X, bounds.Y, radius, radius, 180, 90)
        path.AddArc(bounds.Right - radius, bounds.Y, radius, radius, 270, 90)
        path.AddArc(bounds.Right - radius, bounds.Bottom - radius, radius, radius, 0, 90)
        path.AddArc(bounds.X, bounds.Bottom - radius, radius, radius, 90, 90)
        path.CloseAllFigures()
        Using pen As New Pen(Color.FromArgb(20, 20, 20), 12)
            e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
            e.Graphics.DrawPath(pen, path)
        End Using
    End Sub

    ' ---------- Detect Hidden (Log Out) ----------
    Private Sub Main_VisibleChanged(ByVal sender As Object, ByVal e As EventArgs) Handles Me.VisibleChanged
        Try
            Dim email As String = lblEmail.Text.Trim()
            If String.IsNullOrEmpty(email) Then Exit Sub

            Using conn As New SqlConnection(connString)
                conn.Open()

                ' Check if account is inactive and get Name
                Dim name As String = Nothing
                Dim isActive As Object = Nothing
                Using cmd As New SqlCommand("SELECT isActive, name FROM Employees WHERE email=@Email", conn)
                    cmd.Parameters.AddWithValue("@Email", email)
                    Using reader = cmd.ExecuteReader()
                        If reader.Read() Then
                            isActive = reader("isActive")
                            name = reader("name").ToString()
                        End If
                    End Using
                End Using

                ' Set the lblName text
                If Not String.IsNullOrEmpty(name) Then
                    lblName.Text = "Hello " & name & "!"
                End If

                ' Force logout if inactive
                If isActive Is Nothing OrElse Convert.ToInt32(isActive) = 0 Then
                    MessageBox.Show("Your account is inactive. You will be logged out.", "Inactive Account", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    InsertSystemLog("User (" & email & ") attempted to access while inactive")
                    Me.Close() ' Force logout
                    Exit Sub
                End If
            End Using

        Catch ex As Exception
            MessageBox.Show("Error checking account status: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End Try

        ' Apply role permissions
        ApplyRolePermissions(lblEmail.Text)

        ' Normal logout logging
        If Me.Visible = False Then
            Try
                Using conn As New SqlConnection(connString)
                    conn.Open()

                    Dim role As String = Nothing
                    Using cmd As New SqlCommand("SELECT role FROM Employees WHERE email=@Email", conn)
                        cmd.Parameters.AddWithValue("@Email", lblEmail.Text)
                        Dim result = cmd.ExecuteScalar()
                        If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                            role = result.ToString().ToLower()
                        End If
                    End Using

                    If String.IsNullOrEmpty(role) Then
                        InsertSystemLog("User (" & lblEmail.Text & ") logged out (Unknown Role)")
                    ElseIf role = "admin" Then
                        InsertSystemLog("Administrator (" & lblEmail.Text & ") logged out")
                    Else
                        InsertSystemLog("Staff (" & lblEmail.Text & ") logged out")
                    End If
                End Using

            Catch ex As Exception
                MessageBox.Show("Main_VisibleChanged error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub




    ' ---------- App Exit ----------
    Private Sub Main_FormClosing(ByVal sender As Object, ByVal e As FormClosingEventArgs) Handles Me.FormClosing
        Try
            If dbLogTimer IsNot Nothing Then
                dbLogTimer.Stop()
            End If
            InsertSystemLog("Program Exited")
        Catch ex As Exception
            Debug.WriteLine("Main_FormClosing error: " & ex.Message)
        End Try
    End Sub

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

    ' ---------- Sidebar toggle ----------
    Dim panelOffset = 200
    Public SwitchToggle As Boolean

    Private Sub btnBurger_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBurger.Click
        SwitchToggle = False
        GunaSlideLeft.HideSync(btnMainPanel)
        FixMainBodyPanel()
        ActiveSideBar.TopLevel = False
        Me.Controls.Add(ActiveSideBar)
        ActiveSideBar.Show()
        ActiveSideBar.BringToFront()
    End Sub

    Sub FixMainBodyPanel()
        If SwitchToggle Then
            frmDashboard.MainPanel.Width -= panelOffset
            frmDashboard.MainPanel.Left += panelOffset
            FrmVehicles.MainPanel.Width -= panelOffset
            FrmVehicles.MainPanel.Left += panelOffset
            FrmNewRental.MainPanel.Width -= panelOffset
            FrmNewRental.MainPanel.Left += panelOffset
            FrmReturnCar.MainPanel.Width -= panelOffset
            FrmReturnCar.MainPanel.Left += panelOffset
            FrmReports.MainPanel.Width -= panelOffset
            FrmReports.MainPanel.Left += panelOffset
        Else
            frmDashboard.MainPanel.Width += panelOffset
            frmDashboard.MainPanel.Left -= panelOffset
            FrmVehicles.MainPanel.Width += panelOffset
            FrmVehicles.MainPanel.Left -= panelOffset
            FrmNewRental.MainPanel.Width += panelOffset
            FrmNewRental.MainPanel.Left -= panelOffset
            FrmReturnCar.MainPanel.Width += panelOffset
            FrmReturnCar.MainPanel.Left -= panelOffset
            FrmReports.MainPanel.Width += panelOffset
            FrmReports.MainPanel.Left -= panelOffset
        End If
    End Sub

    Private Sub Guna2ControlBox2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Guna2ControlBox2.Click
        InsertSystemLog("Heartbeat - System Stopped - Force Closed")
        Application.Exit()
    End Sub

    Private Sub btnSettings_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSettings.Click
        Me.Enabled = False

        Try
            Dim email As String = lblEmail.Text.Trim()
            If String.IsNullOrEmpty(email) Then
                MessageBox.Show("Email not found. Please log in first.", "Missing Email", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.Enabled = True
                Exit Sub
            End If

            Using conn As New SqlConnection(connString)
                conn.Open()

                Dim role As String = Nothing
                Using cmd As New SqlCommand("SELECT role FROM Employees WHERE email=@Email", conn)
                    cmd.Parameters.AddWithValue("@Email", email)
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                        role = result.ToString().ToLower()
                    End If
                End Using

                If role Is Nothing Then
                    MessageBox.Show("No role found for this account.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Me.Enabled = True
                    Exit Sub
                End If

                ' ✅ Determine which settings form to open
                If role = "admin" Or role = "owner" Then
                    SettingsAdmin.Show()
                Else
                    Settings.Show()
                End If
            End Using

        Catch ex As Exception
            MessageBox.Show("btnSettings_Click error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub lblDateAndTimeFull_Click(ByVal sender As Object, ByVal e As EventArgs) Handles lblDateAndTimeFull.Click
        ' --- Check internet connection first ---
        Dim canGoOnline As Boolean = False
        Try
            Using ping As New System.Net.NetworkInformation.Ping()
                Dim reply = ping.Send("8.8.8.8", 1000) ' 1-second timeout
                If reply.Status = Net.NetworkInformation.IPStatus.Success Then
                    canGoOnline = True
                End If
            End Using
        Catch
            canGoOnline = False
        End Try

        If Not canGoOnline Then
            MessageBox.Show("No internet connection detected! Unable to synchronize time.", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' --- Ask user to synchronize ---
        Dim result As DialogResult = MessageBox.Show("Internet detected. Would you like to synchronize time with the online server?", _
                                                     "Synchronize Time", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            Try
                LoginForm.UpdateManilaTime() ' Your existing method
                MessageBox.Show("Time synchronized successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Failed to synchronize time: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub


    ' ---------------- Fields ----------------
    Private lastCheckedTime As DateTime = DateTime.Now
    Private timeJumpThreshold As Double = 1 ' minutes
    Private timeJumpAlertShown As Boolean = False


    ' ---------------- Detect Time Jump ----------------
    Private Sub DetectTimeJump()
        Dim currentSystemTime As DateTime = DateTime.Now
        Dim diff As TimeSpan = currentSystemTime - lastCheckedTime

        ' Check for forward or backward jump beyond threshold
        If Math.Abs(diff.TotalMinutes) >= timeJumpThreshold Then
            If Not timeJumpAlertShown Then
                timeJumpAlertShown = True
                dbLogTimer.Stop()

                Dim jumpDirection As String = If(diff.TotalMinutes > 0, "backward", "forward")
                Dim diffMinutes As Double = Math.Abs(diff.TotalMinutes)

                InsertSystemLog("Time jump detected! System time changed " & jumpDirection & " by " & diffMinutes.ToString("F2") & " minutes.")
                MessageBox.Show("System time has jumped " & jumpDirection & " by " & diffMinutes.ToString("F2") & " minutes!", "Time Jump Detected", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                ' Optional: re-sync Manila time if online
                If IsOnline Then
                    LoginForm.UpdateManilaTime()
                End If

                dbLogTimer.Start()
            End If
        Else
            ' No significant jump — reset the alert flag
            timeJumpAlertShown = False
        End If

        lastCheckedTime = currentSystemTime
    End Sub

    Private Sub picLogo_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles picLogo.MouseMove
        Try
            Dim email As String = lblEmail.Text
            Using conn As New SqlConnection(connString)
                conn.Open()
                Using cmd As New SqlCommand("SELECT ProfilePicture FROM Employees WHERE email=@Email", conn)
                    cmd.Parameters.AddWithValue("@Email", email)
                    Dim imgBytes = TryCast(cmd.ExecuteScalar(), Byte())
                    If imgBytes IsNot Nothing AndAlso imgBytes.Length > 0 Then
                        Using ms As New IO.MemoryStream(imgBytes)
                            picLogo.Image = Image.FromStream(ms)
                        End Using
                    Else
                        picLogo.Image = Nothing ' default
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Failed to load profile picture: " & ex.Message)
        End Try
    End Sub

    Private Sub picLogo_MouseLeave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles picLogo.MouseLeave
        picLogo.Image = My.Resources.CM_Transparent
    End Sub

End Class
