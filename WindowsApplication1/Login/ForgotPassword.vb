Imports System.Data.SqlClient
Imports System.Security.Cryptography
Imports System.Text

Public Class ForgotPassword

    ' 🔒 Maximum allowed failed attempts (you can sync this with LoginForm)
    Private Const maxAttempts As Integer = 3

    ' ---------------------------------
    ' UI Controls
    ' ---------------------------------
    Dim isExpanded As Boolean = False
    Private isDragging As Boolean = False
    Private offset As Point

    ' -------------------------------
    ' SHA256 Password Hasher
    ' -------------------------------
    Private Function HashPassword(ByVal password As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = Encoding.UTF8.GetBytes(password)
            Dim hash As Byte() = sha256.ComputeHash(bytes)
            Dim builder As New StringBuilder()
            For Each b As Byte In hash
                builder.Append(b.ToString("x2"))
            Next
            Return builder.ToString()
        End Using
    End Function

    ' -------------------------------
    ' Validate Security Answer
    ' -------------------------------
    Private Function ValidateSecurityAnswer(ByVal conn As SqlConnection, ByVal email As String, ByVal answer As String) As Boolean
        Dim hashedAnswer As String = HashPassword(answer)
        Using cmd As New SqlCommand("SELECT COUNT(*) FROM Employees WHERE Email=@Email AND SecurityAnswer=@Answer", conn)
            cmd.Parameters.AddWithValue("@Email", email)
            cmd.Parameters.AddWithValue("@Answer", hashedAnswer)
            Return Convert.ToInt32(cmd.ExecuteScalar()) > 0
        End Using
    End Function

    ' -------------------------------
    ' Update Password (with validation for reuse)
    ' -------------------------------
    Private Function UpdatePassword(ByVal conn As SqlConnection, ByVal email As String, ByVal newPass As String) As Boolean
        Dim newHash As String = HashPassword(newPass)

        ' Check if new password matches current one
        Using checkCmd As New SqlCommand("SELECT password_hash FROM Employees WHERE Email=@Email", conn)
            checkCmd.Parameters.AddWithValue("@Email", email)
            Dim currentHash As String = Convert.ToString(checkCmd.ExecuteScalar())

            If newHash = currentHash Then
                MessageBox.Show("New password cannot be the same as the current password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End If
        End Using

        ' Update password in database
        Using cmd As New SqlCommand("UPDATE Employees SET password_hash=@Pass WHERE Email=@Email", conn)
            cmd.Parameters.AddWithValue("@Pass", newHash)
            cmd.Parameters.AddWithValue("@Email", email)
            Return cmd.ExecuteNonQuery() > 0
        End Using
    End Function

    ' -------------------------------
    ' Update Login Attempts
    ' -------------------------------
    Private Sub UpdateLoginAttempts(ByVal conn As SqlConnection, ByVal email As String, ByVal failedCount As Integer)
        Using cmd As New SqlCommand("IF EXISTS(SELECT 1 FROM LoginAttempts WHERE Email=@Email) UPDATE LoginAttempts SET FailedCount=@Count, LastFailed=GETDATE() WHERE Email=@Email ELSE INSERT INTO LoginAttempts (Email, FailedCount, LastFailed) VALUES (@Email, @Count, GETDATE())", conn)
            cmd.Parameters.AddWithValue("@Email", email)
            cmd.Parameters.AddWithValue("@Count", failedCount)
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    ' -------------------------------
    ' Reset Login Attempts
    ' -------------------------------
    Private Sub ResetLoginAttempts(ByVal conn As SqlConnection, ByVal email As String)
        Using cmd As New SqlCommand("DELETE FROM LoginAttempts WHERE Email=@Email", conn)
            cmd.Parameters.AddWithValue("@Email", email)
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    ' -------------------------------
    ' Close Tab Helper
    ' -------------------------------
    Sub CloseTab()
        txtEmail.Clear()
        txtEmail.Enabled = True
        txtAnswer.Clear()
        txtConfirmPassword.Clear()
        txtNewpassword.Clear()
        lblSecurityQuestion.Text = "SECURITY QUESTION HERE"
        btnEmailConfirm.Enabled = True

        Me.Hide()
        LoginForm.Show()
        LoginForm.Enabled = True
        LoginForm.BringToFront()
    End Sub

    ' -------------------------------
    ' Window Drag Controls
    ' -------------------------------
    Private Sub windowControl_MouseDown(ByVal sender As Object, ByVal e As MouseEventArgs) Handles windowControl.MouseDown
        If e.Button = MouseButtons.Left Then
            isDragging = True
            Dim control As Control = CType(sender, Control)
            Dim screenPos As Point = control.PointToScreen(e.Location)
            offset = New Point(screenPos.X - Me.Left, screenPos.Y - Me.Top)
        End If
    End Sub

    Private Sub windowControl_MouseMove(ByVal sender As Object, ByVal e As MouseEventArgs) Handles windowControl.MouseMove
        If isDragging Then
            Me.Left = Cursor.Position.X - offset.X
            Me.Top = Cursor.Position.Y - offset.Y
        End If
    End Sub

    Private Sub windowControl_MouseUp(ByVal sender As Object, ByVal e As MouseEventArgs) Handles windowControl.MouseUp
        If e.Button = MouseButtons.Left Then
            isDragging = False
        End If
    End Sub

    Private Sub btnEmailConfirm_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEmailConfirm.Click
        Dim succeeded As Boolean = False
        panelMain.Enabled = False

        Try
            btnEmailConfirm.Enabled = False
            Dim email As String = txtEmail.Text.Trim()

            ' Validation
            If String.IsNullOrEmpty(email) Then
                MessageBox.Show("Please enter your email address.", "Missing Email", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            Using conn As New SqlConnection(connString)
                conn.Open()

                ' Check previous failed attempts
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

                If failedCount >= LoginForm.maxAttempts Then
                    MessageBox.Show("Account temporarily locked. Please try again later in 5 minutes!", "Locked", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    CloseTab()
                    Exit Sub
                End If

                ' Get security question
                Dim question As String = Nothing
                Using cmd As New SqlCommand("SELECT SecurityQuestion FROM Employees WHERE Email=@Email", conn)
                    cmd.Parameters.AddWithValue("@Email", email)
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso Not IsDBNull(result) Then question = result.ToString()
                End Using

                ' If no question found
                If question Is Nothing Then
                    Dim emailExists As Boolean = False
                    Using checkCmd As New SqlCommand("SELECT COUNT(*) FROM Employees WHERE Email=@Email", conn)
                        checkCmd.Parameters.AddWithValue("@Email", email)
                        emailExists = Convert.ToInt32(checkCmd.ExecuteScalar()) > 0
                    End Using

                    failedCount += 1
                    UpdateLoginAttempts(conn, email, failedCount)

                    ' Log the failed attempt
                    InsertSystemLog("ForgotPassword failed attempt: Email not found or no security question set", "Security")

                    If Not emailExists Then
                        txtEmail.Clear()
                        MessageBox.Show("Email not found in the Employees table.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Else
                        MessageBox.Show("This account has no security question set. Please contact support if needed.", "Missing Security Question", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If

                    If failedCount >= LoginForm.maxAttempts Then
                        InsertSystemLog("ForgotPassword account temporarily locked due to multiple failed attempts", "Security")
                        MessageBox.Show("Too many failed attempts. Please try again later in 5 minutes!", "Locked", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        CloseTab()
                    End If

                    Exit Sub
                End If

                ' Success: show question, reset attempts, start hide timer, disable email controls
                lblSecurityQuestion.Text = question
                MessageBox.Show("Security question loaded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ResetLoginAttempts(conn, email)

                txtEmail.Enabled = False
                btnEmailConfirm.Enabled = False
                HideTimer.Start()
                AcceptButton = btnChangePassword
                succeeded = True
            End Using

        Catch ex As Exception
            MsgBox("btnEmailConfirm_Click error: " & ex.Message)
        Finally
            panelMain.Enabled = True
            ' Only re-enable the button if the process did NOT succeed
            If Not succeeded Then btnEmailConfirm.Enabled = True
        End Try
    End Sub


    Private Sub HideTimer_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HideTimer.Tick
        ' original position/top/size notes:
        ' collapsed height ≈ 163, expanded height ≈ 464
        If isExpanded Then
            If panelPassword.Height > 163 Then
                panelPassword.Height -= 8
                panelPassword.Top += 4
            Else
                HideTimer.Stop()
                isExpanded = False
            End If
        Else
            If panelPassword.Height < 464 Then
                panelPassword.Height += 8
                panelPassword.Top -= 4
            Else
                HideTimer.Stop()
                isExpanded = True
            End If
        End If
    End Sub
    Private Sub btnChangePassword_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnChangePassword.Click
        panelMain.Enabled = False

        Try
            btnChangePassword.Enabled = False
            Dim email As String = txtEmail.Text.Trim()
            Dim answer As String = txtAnswer.Text.Trim()
            Dim newPass As String = txtNewpassword.Text.Trim()
            Dim confirmPass As String = txtConfirmPassword.Text.Trim()

            If String.IsNullOrEmpty(email) OrElse String.IsNullOrEmpty(answer) Then
                MessageBox.Show("Please fill in all required fields.", "Incomplete", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            Using conn As New SqlConnection(connString)
                conn.Open()

                ' ---------------- Check previous failed attempts ----------------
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

                If failedCount >= LoginForm.maxAttempts Then
                    MessageBox.Show("Account locked. Please try again later in 5 minutes!", "Locked", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    CloseTab()
                    Exit Sub
                End If

                ' ---------------- Validate Security Answer ----------------
                If Not ValidateSecurityAnswer(conn, email, answer) Then
                    failedCount += 1
                    UpdateLoginAttempts(conn, email, failedCount)

                    ' Log failed security answer
                    InsertSystemLog("ForgotPassword failed attempt: Incorrect security answer", "Security")

                    txtAnswer.Clear()
                    MessageBox.Show("Incorrect security answer.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

                    If failedCount >= LoginForm.maxAttempts Then
                        InsertSystemLog("ForgotPassword account temporarily locked due to multiple failed attempts", "Security")
                        MessageBox.Show("Too many failed attempts. Please try again later in 5 minutes!", "Locked", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        CloseTab()
                    End If
                    Exit Sub
                End If

                ' ---------------- Validate Password Confirmation ----------------
                If newPass <> confirmPass Then
                    MessageBox.Show("New password and confirmation do not match.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If

                ' ---------------- Update Password ----------------
                If UpdatePassword(conn, email, newPass) Then
                    MessageBox.Show("Password successfully changed! The form will now close.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    ResetLoginAttempts(conn, email)
                    HideTimer.Start()
                    CloseTab()
                Else
                    MessageBox.Show("Failed to update password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End Using

        Catch ex As Exception
            MsgBox("btnChangePassword_Click error: " & ex.Message)
        Finally
            btnChangePassword.Enabled = True
            panelMain.Enabled = True
        End Try
    End Sub

    Private Sub Guna2ControlBox2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Guna2ControlBox2.Click
        HideTimer.Start()
        CloseTab()
    End Sub

    Private Sub ForgotPassword_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        AcceptButton = btnEmailConfirm
        ApplyRoundedCornersWithOutline(Me)
    End Sub
End Class
