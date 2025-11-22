Imports System.Drawing.Drawing2D
Imports System.Data.SqlClient
Imports System.Net
Imports System.IO
Imports Newtonsoft.Json.Linq
Imports System.Diagnostics
Imports System.Security.Cryptography
Imports System.Text

Public Class LoginForm

    ' ---------------- Config ---------------
    Friend maxAttempts As Integer = 5
    Private lockMinutes As Integer = 5
    Private decayMinutesPerAttempt As Integer = 5

    ' ---------------- Timers & Animation Vars ----------------
    Private WithEvents introTimer As New Timer With {.Interval = 1, .Enabled = True}
    Private WithEvents interactiveTimer As New Timer With {.Interval = 1, .Enabled = True}
    Public WithEvents ThreeSecondTimer As New Timer With {.Interval = 3000}
    Public WithEvents FailTimer As New Timer With {.Interval = 2000}
    Public WithEvents ShakeTimer As New Timer With {.Interval = 20}
    Private lastCheck As DateTime = DateTime.Now
    Private WithEvents ClockMonitorTimer As New Timer With {.Interval = 1000, .Enabled = True}
    Private WithEvents timeTimer As New Timer With {.Interval = 1000, .Enabled = True}

    Private phase1 As Double, phase2 As Double, phase3 As Double
    Private shakeCount As Integer = 0
    Private shakeAmplitude As Integer = 10
    Private originalXTextbox As Integer, originalXIcon As Integer, originalXTogglePassword As Integer

    Private originPanelLocation As Integer
    Private amplitude1 As Integer = 860, amplitude2 As Integer = 40, amplitude3 As Integer = 15
    Private dragStartPoint As Point

    ' ---------------- Time ----------------
    Public IsOnline As Boolean = True
    Public currentTime As DateTime

    ' ---------------- Utility: calculate decayed failed count ----------------
    Private Function CalculateDecayedCount(ByVal failedCount As Integer, ByVal lastFailedObj As Object) As Integer
        If lastFailedObj Is Nothing OrElse IsDBNull(lastFailedObj) Then Return failedCount
        Dim serverNow As DateTime = GetServerTime()
        Dim lastFailed As DateTime = CDate(lastFailedObj)
        Dim minutesPassed As Double = (serverNow - lastFailed).TotalMinutes
        Dim decay As Integer = CInt(Math.Floor(minutesPassed / decayMinutesPerAttempt))
        Return Math.Max(0, failedCount - decay)
    End Function



    ' ---------------- Form Load ----------------
    Private Sub LoginForm_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load

        AcceptButton = SignInButton
        ApplyRoundedCornersWithOutline(Me)
        phase1 = 0
        phase2 = 0
        panelMain.Left = Me.Width + panelMain.Width
        InsertSystemLog("Program started - waiting for login")

        ' ---------- Load IsOnline from DB ----------
        Try
            Using conn As New SqlConnection(Utilities.connString)
                conn.Open()
                Using cmd As New SqlCommand("SELECT TOP 1 IsOnline FROM Settings", conn)
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot Nothing Then
                        IsOnline = Convert.ToBoolean(result)
                    Else
                        IsOnline = False
                    End If
                End Using
                conn.Close()
            End Using
        Catch ex As Exception
            Debug.WriteLine("Error reading IsOnline from DB: " & ex.Message)
            IsOnline = False
        End Try

        ' ---------- Set time and label ----------
        If IsOnline Then
            UpdateManilaTime()
            lblMode.Text = "Online Mode"
            SettingsAdmin.GunaWinSwitch1.Checked = True
        Else
            currentTime = DateTime.Now
            'Main.lblDateAndTimeFull.Text = currentTime.ToString("MMMM dd, yyyy - hh:mm:ss tt")
            lblMode.Text = "Offline Mode"
            SettingsAdmin.GunaWinSwitch1.Checked = False
        End If
    End Sub


    Dim triggerOnce As Boolean = False
    Private Sub introTimer_Tick(ByVal sender As Object, ByVal e As EventArgs) Handles introTimer.Tick

        'Console.WriteLine(phase1)
        If Not phase1 >= 1.1 Then
            phase1 += 0.02
            panelMain.Left = Me.Width - Math.Sin(phase1) * amplitude1
            originPanelLocation = Me.Width
        ElseIf Not phase2 >= 0.2 Then
            phase2 += 0.01
            panelMain.Left += Math.Sin(phase2) * amplitude2
        Else
            'When intro animation is done
            If Not triggerOnce Then
                panelMain.Enabled = True
                triggerOnce = True
            End If

        End If

        If attemptLogin Then
            attemptLogin = False
            InsertSystemLog("User " & UserNameTextBox.Text & " logged in")
            MsgBox("Login Successfully!", MsgBoxStyle.Information)
            loadingProgress.Visible = False
            panelMain.Enabled = True
            ApplyRolePermissions(UserNameTextBox.Text)
            enterMainForm()
        End If

        phase3 += 0.025
        picLogo.Top = 125 + (Me.Height / 2 - picLogo.Height) - Math.Sin(phase3) * amplitude3
        lblTag.Top = 85 + (Me.Height - picLogo.Height) - Math.Sin(phase3 + 1) * amplitude3

    End Sub
    ' ---------------- Update Manila Time ----------------
    Public Sub UpdateManilaTime()
        Try
            ' Try fetching Manila time from API
            Dim url As String = "http://worldtimeapi.org/api/timezone/Asia/Manila"
            Dim request As WebRequest = WebRequest.Create(url)
            Using response As WebResponse = request.GetResponse()
                Using stream As Stream = response.GetResponseStream()
                    Using reader As New StreamReader(stream)
                        Dim json As String = reader.ReadToEnd()
                        Dim jObj As JObject = JObject.Parse(json)

                        ' Parse ISO 8601 string correctly
                        Dim datetimeStr As String = jObj("datetime").ToString()
                        Dim fetchedTime As DateTime = DateTime.Parse(datetimeStr, Nothing, Globalization.DateTimeStyles.RoundtripKind)

                        ' Only set currentTime if not already initialized
                        If currentTime = DateTime.MinValue Then
                            currentTime = fetchedTime
                        End If

                        IsOnline = True
                        Main.manilaTime = currentTime
                        Main.lblDateAndTimeFull.Text = currentTime.ToString("MMMM dd, yyyy - hh:mm:ss tt")

                        ' Optional: log success
                        InsertSystemLog("Manila time synchronized online.")
                    End Using
                End Using
            End Using
        Catch ex As Exception
            ' Fallback to local time if API fails or no internet
            If currentTime = DateTime.MinValue Then
                currentTime = DateTime.Now
            End If
            IsOnline = False
            Main.manilaTime = currentTime
            Main.lblDateAndTimeFull.Text = currentTime.ToString("MMMM dd, yyyy - hh:mm:ss tt")
            InsertSystemLog("Failed to synchronize time. Switched to offline mode.")
            Debug.WriteLine("Error fetching Manila time: " & ex.Message)
        End Try
    End Sub



    ' ---------------- Shake Animation ----------------
    Public Sub StartShake()
        originalXTextbox = PasswordTextBox.Left
        originalXIcon = passwordIcon.Left
        originalXTogglePassword = picPasswordToggle.Left
        shakeCount = 0
        ShakeTimer.Start()
    End Sub

    Private Sub ThreeSecondTimer_Tick(ByVal sender As Object, ByVal e As EventArgs) Handles ThreeSecondTimer.Tick
        lblWarning.Visible = False
        ThreeSecondTimer.Stop()
    End Sub

    Private Sub FailTimer_Tick(ByVal sender As Object, ByVal e As EventArgs) Handles FailTimer.Tick
        ThreeSecondTimer.Start()
        lblWarning.Visible = True
        loadingProgress.Visible = False
        panelMain.Enabled = True
        StartShake()
        FailTimer.Stop()
        PasswordTextBox.Text = ""
    End Sub
    Private Sub ShakeTimer_Tick(ByVal sender As Object, ByVal e As EventArgs) Handles ShakeTimer.Tick
        ' Total shakes: 3 full cycles (left-right-left-right-left-right)
        Dim totalShakes As Integer = 3
        Dim frequency As Double = 0.3 ' Controls speed of sine wave

        ' Calculate offset using sine wave
        Dim offset As Integer = CInt(Math.Sin(shakeCount * frequency * Math.PI) * shakeAmplitude)
        PasswordTextBox.Left = originalXTextbox + offset
        passwordIcon.Left = originalXIcon + offset
        picPasswordToggle.Left = originalXTogglePassword + offset
        shakeCount += 1

        ' Stop after full cycles (each cycle is ~6 ticks)
        If shakeCount >= totalShakes * 6 Then
            shakeCount = 0
            SignInButton.Enabled = True
            ShakeTimer.Stop()
            PasswordTextBox.Left = originalXTextbox ' Reset position
            passwordIcon.Left = originalXIcon
            picPasswordToggle.Left = originalXTogglePassword
        End If
    End Sub

    ' ---------------- Utility: Get server time ----------------
    Protected Friend Function GetServerTime() As DateTime
        Using conn As New SqlConnection(connString)
            conn.Open()
            Using cmd As New SqlCommand("SELECT GETDATE()", conn)
                Return CDate(cmd.ExecuteScalar())
            End Using
            conn.Close()
        End Using
    End Function

    Private Sub UserNameTextBox_GotFocus(ByVal sender As Object, ByVal e As EventArgs) Handles UserNameTextBox.GotFocus
        UserNameTextBox.SelectAll()
    End Sub

    ' Optional: if you want to also select all on mouse click
    Private Sub UserNameTextBox_MouseClick(ByVal sender As Object, ByVal e As MouseEventArgs) Handles UserNameTextBox.MouseClick
        UserNameTextBox.SelectAll()
    End Sub

    ' ---------------- LOGIN BUTTON ----------------
    Private Sub SignInButton_Click(ByVal sender As Object, ByVal e As EventArgs) Handles SignInButton.Click
        If Not checkTermsAndCondition.Checked Then
            lblWarning.Visible = True
            lblWarning.Text = "You did not agreed upon Terms and Condition. Therefore you cannot logged in!"
            Exit Sub
        End If

        panelMain.Enabled = False
        loadingProgress.Visible = True

        Try
            ' Disable button to prevent multiple clicks
            SignInButton.Enabled = False

            Dim email As String = UserNameTextBox.Text.Trim()
            Dim password As String = PasswordTextBox.Text.Trim()

            ' ---------------- Validation ----------------
            If String.IsNullOrEmpty(email) Or String.IsNullOrEmpty(password) Then
                FailTimer.Start()
                lblWarning.Text = "Please enter both email and password."
                Exit Sub
            End If

            ' ---------------- Database Connection ----------------
            Using conn As New SqlConnection(connString)
                conn.Open()

                ' ---------------- Check previous login attempts ----------------
                Dim failedCount As Integer = 0
                Dim lastFailed As Object = Nothing

                Using attemptCmd As New SqlCommand("SELECT FailedCount, LastFailed FROM LoginAttempts WHERE Email=@Email", conn)
                    attemptCmd.Parameters.AddWithValue("@Email", email)
                    Using reader As SqlDataReader = attemptCmd.ExecuteReader()
                        If reader.Read() Then
                            failedCount = Convert.ToInt32(reader("FailedCount"))
                            lastFailed = reader("LastFailed")
                        End If
                    End Using
                End Using

                ' Apply decay to failed count
                failedCount = CalculateDecayedCount(failedCount, lastFailed)
                If failedCount >= maxAttempts Then
                    FailTimer.Start()
                    lblWarning.Text = "Account temporarily locked. Please try again later."
                    Exit Sub
                End If

                ' ---------------- Verify credentials ----------------
                Dim loginSuccess As Boolean = False
                Using cmd As New SqlCommand("SELECT password_hash FROM Employees WHERE email=@Email", conn)
                    cmd.Parameters.AddWithValue("@Email", email)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Dim dbPassword As String = reader("password_hash").ToString()
                            ' 🔑 Hash entered password before comparing
                            Dim hashedInput As String = HashPassword(password)
                            If dbPassword = hashedInput Then
                                loginSuccess = True
                            End If
                        End If
                    End Using
                End Using

                ' ---------------- Handle login result ----------------
                If loginSuccess Then
                    attemptLogin = True
                    InsertSystemLog("User " & email & " logged in", "Login")

                    ' Reset login attempts
                    Using resetCmd As New SqlCommand("DELETE FROM LoginAttempts WHERE Email=@Email", conn)
                        resetCmd.Parameters.AddWithValue("@Email", email)
                        resetCmd.ExecuteNonQuery()
                    End Using
                Else
                    ' Increment login attempts
                    failedCount += 1
                    Using failCmd As New SqlCommand("IF EXISTS(SELECT 1 FROM LoginAttempts WHERE Email=@Email) UPDATE LoginAttempts SET FailedCount=@Failed, LastFailed=GETDATE() WHERE Email=@Email ELSE INSERT INTO LoginAttempts(Email, FailedCount, LastFailed) VALUES(@Email, @Failed, GETDATE())", conn)
                        failCmd.Parameters.AddWithValue("@Email", email)
                        failCmd.Parameters.AddWithValue("@Failed", failedCount)
                        failCmd.ExecuteNonQuery()
                    End Using

                    ' Log failed login attempt
                    InsertSystemLog("Failed login attempt for user " & email, "Login")

                    FailTimer.Start()
                    lblWarning.Text = "Invalid email or password."

                End If

                conn.Close()
            End Using

        Catch ex As Exception
            MsgBox("SignInButton_Click error: " & ex.Message)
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

    Dim showPassword As Boolean
    Private Sub picPasswordToggle_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles picPasswordToggle.Click
        showPassword = Not showPassword
        If showPassword Then
            PasswordTextBox.PasswordChar = ""
            picPasswordToggle.Image = My.Resources.password_show
        Else
            PasswordTextBox.PasswordChar = "*"
            picPasswordToggle.Image = My.Resources.password_hide
        End If
    End Sub

    Private Sub lblLogin_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblLogin.Click
        Me.Enabled = False
        ForgotPassword.txtEmail.Enabled = True
        ForgotPassword.btnEmailConfirm.Enabled = True
        ForgotPassword.Show()
        ForgotPassword.BringToFront()
    End Sub

    Private Sub lblTerms_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblTerms.Click
        Me.Enabled = False
        TermsAndConditions.Show()
        TermsAndConditions.BringToFront()
    End Sub

    Private Sub Guna2ControlBox2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Guna2ControlBox2.Click
        Application.Exit()
    End Sub
End Class

