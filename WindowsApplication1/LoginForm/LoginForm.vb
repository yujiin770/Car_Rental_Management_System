Imports System.Drawing.Drawing2D

Public Class LoginForm

    Private WithEvents introTimer As New Timer With {.Interval = 1, .Enabled = True}
    Private WithEvents interactiveTimer As New Timer With {.Interval = 1, .Enabled = True}
    Public WithEvents ThreeSecondTimer As New Timer With {.Interval = 3000}
    Private phase1 As Double, phase2 As Double, phase3 As Double

    Private shakeCount As Integer = 0
    Private shakeAmplitude As Integer = 10 ' pixels
    Private originalXTextbox As Integer, originalXIcon As Integer, originalXTogglePassword As Integer
    Public WithEvents ShakeTimer As New Timer With {.Interval = 20}


    Private originPanelLocation As Integer
    Private amplitude1 As Integer = 860, amplitude2 As Integer = 40, amplitude3 As Integer = 15
    Private dragStartPoint As Point

    Private Sub LoginForm_Paint(ByVal sender As Object, ByVal e As PaintEventArgs) Handles Me.Paint
        Dim radius As Integer = 50
        Dim bounds As New Rectangle(0, 0, Me.Width, Me.Height)
        Dim path As New Drawing2D.GraphicsPath()

        path.AddArc(bounds.X, bounds.Y, radius, radius, 180, 90)
        path.AddArc(bounds.Right - radius, bounds.Y, radius, radius, 270, 90)
        path.AddArc(bounds.Right - radius, bounds.Bottom - radius, radius, radius, 0, 90)
        path.AddArc(bounds.X, bounds.Bottom - radius, radius, radius, 90, 90)
        path.CloseAllFigures()

        ' Draw border
        Using pen As New Pen(Color.FromArgb(20, 20, 20), 12)
            e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
            e.Graphics.DrawPath(pen, path)
        End Using
    End Sub

    Private Sub LoginForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'To make form application has edge curves
        Dim radius As Integer = 50 ' Adjust for more or less curve
        Dim bounds As New Rectangle(0, 0, Me.Width, Me.Height)
        Dim path As New GraphicsPath()
        path.AddArc(bounds.X, bounds.Y, radius, radius, 180, 90)
        path.AddArc(bounds.Right - radius, bounds.Y, radius, radius, 270, 90)
        path.AddArc(bounds.Right - radius, bounds.Bottom - radius, radius, radius, 0, 90)
        path.AddArc(bounds.X, bounds.Bottom - radius, radius, radius, 90, 90)
        path.CloseAllFigures()
        Me.Region = New Region(path)

        'pressing enter lets you click sign in button
        AcceptButton = SignInButton

        'For Intro, Loop, and other Animation
        phase1 = 0
        phase2 = 0
        panelMain.Left = Me.Width + panelMain.Width

    End Sub

    Public Sub StartShake()
        originalXTextbox = PasswordTextBox.Left
        originalXIcon = passwordIcon.Left
        originalXTogglePassword = picPasswordToggle.Left
        shakeCount = 0
        ShakeTimer.Start()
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

    Dim triggerOnce As Boolean = False
    Private Sub introTimer_Tick(ByVal sender As Object, ByVal e As EventArgs) Handles introTimer.Tick

        Console.WriteLine(phase1)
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
            MsgBox("Login Successfully!", MsgBoxStyle.Information)
            enterMainForm()
        End If

        phase3 += 0.025
        picLogo.Top = 125 + (Me.Height / 2 - picLogo.Height) - Math.Sin(phase3) * amplitude3
        lblTag.Top = 85 + (Me.Height - picLogo.Height) - Math.Sin(phase3 + 1) * amplitude3

    End Sub

    Private Sub interactiveTimer_Tick(ByVal sender As Object, ByVal e As EventArgs) Handles interactiveTimer.Tick
        ' Slide right on hover
        If moveSignInButton = 2 And leftSignInButton < 20 Then
            leftSignInButton += 2
            SignInButton.Top -= 1

            ' Slide back on mouse leave
        ElseIf moveSignInButton = 1 And leftSignInButton > 0 Then
            leftSignInButton -= 2
            SignInButton.Top += 1

            ' Stop animation when fully moved
        ElseIf leftSignInButton = 0 Or leftSignInButton = 20 Then
            moveSignInButton = 0
        End If
    End Sub


    Private moveSignInButton As Byte = 0
    Private leftSignInButton As Byte = 0
    Private Sub SignInButton_MouseEnter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SignInButton.MouseEnter
        If Not moveSignInButton = 2 Then moveSignInButton = 2
    End Sub
    Private Sub SignInButton_MouseLeave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SignInButton.MouseLeave
        If Not moveSignInButton = 1 Then moveSignInButton = 1
    End Sub

    Private Sub ThreeSecondTimer_Tick(ByVal sender As Object, ByVal e As EventArgs) Handles ThreeSecondTimer.Tick
        lblWarning.Visible = False
        ThreeSecondTimer.Stop()
    End Sub


    Private Sub SignInButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SignInButton.Click
        If UserNameTextBox.Text.Trim() = "" Or PasswordTextBox.Text.Trim() = "" Then
            LoginCheck("Username and password cannot be empty or just spaces.")
            ThreeSecondTimer.Start()
        ElseIf UserNameTextBox.Text <> Username And PasswordTextBox.Text <> Password Then
            LoginCheck("Both username and password are incorrect!")
        ElseIf PasswordTextBox.Text <> Password Then
            LoginCheck("Password is incorrect!")
        Else
            loadingProgress.Visible = True
            LoginSuccessTimer.Start()
        End If
    End Sub

    Private toggle As Boolean
    Private Sub picPasswordToggle_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles picPasswordToggle.Click
        toggle = Not toggle
        If toggle Then
            picPasswordToggle.Image = My.Resources.password_show
            PasswordTextBox.PasswordChar = ""
        Else
            picPasswordToggle.Image = My.Resources.password_hide
            PasswordTextBox.PasswordChar = "*"
        End If
    End Sub

    Private isDragging As Boolean = False
    Private offset As Point
    Private Sub windowControl_MouseDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles windowControl.MouseDown
        If e.Button = MouseButtons.Left Then
            isDragging = True

            ' Determine offset relative to the form
            Dim control As Control = CType(sender, Control)
            Dim screenPos As Point = control.PointToScreen(e.Location)
            offset = New Point(screenPos.X - Me.Left, screenPos.Y - Me.Top)
        End If
    End Sub

    Private Sub windowControl_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles windowControl.MouseMove
        If isDragging Then
            ' Move the form so that the mouse stays at the same relative position
            Me.Left = Cursor.Position.X - offset.X
            Me.Top = Cursor.Position.Y - offset.Y
        End If
    End Sub

    Private Sub windowControl_MouseUp(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles windowControl.MouseUp
        If e.Button = MouseButtons.Left Then
            isDragging = False
        End If
    End Sub

End Class