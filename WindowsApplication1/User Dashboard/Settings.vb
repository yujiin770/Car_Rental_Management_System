Imports System.Data.SqlClient
Imports System.IO

Public Class Settings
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

    Private Sub Guna2ControlBox2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Guna2ControlBox2.Click
        Main.Enabled = True
        SettingsAdmin.Enabled = True
        Main.BringToFront()
    End Sub

    Private Sub Settings_FormClosed(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed
        Main.Enabled = True
        SettingsAdmin.Enabled = True
        Main.BringToFront()
    End Sub

    ' ---------------- Profile Picture Update ----------------
    Private Sub picProfile_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles picProfile.Click
        Try
            Dim ofd As New OpenFileDialog()
            ofd.Title = "Select Profile Picture"
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
            ofd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)

            If ofd.ShowDialog() = DialogResult.OK Then
                Dim filePath As String = ofd.FileName
                Dim fileInfo As New IO.FileInfo(filePath)

                ' Allow up to 100 MB
                If fileInfo.Length > 100 * 1024 * 1024 Then
                    MessageBox.Show("The selected image exceeds 100 MB. Please choose a smaller file.",
                                    "File Too Large", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                ' Load and compress image
                Dim originalImg As Image = Image.FromFile(filePath)
                Dim compressedImg As Image = CompressImage(originalImg, 256)

                ' Display and tag
                picProfile.Image = compressedImg
                picProfile.Tag = compressedImg
            End If

        Catch ex As Exception
            MessageBox.Show("Error loading image: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnUpdateProfile_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdateProfile.Click
        Try
            If picProfile.Image Is Nothing Then
                MessageBox.Show("Please select a profile picture first.", "No Image", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            ' Convert image to bytes
            Dim imgBytes() As Byte
            Using ms As New IO.MemoryStream()
                picProfile.Image.Save(ms, Imaging.ImageFormat.Jpeg)
                imgBytes = ms.ToArray()
            End Using

            Dim email As String = Main.lblEmail.Text.Trim()
            If String.IsNullOrEmpty(email) Then
                MessageBox.Show("No email specified.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            Using conn As New SqlConnection(connString)
                conn.Open()
                Dim sql As String = "UPDATE Employees SET ProfilePicture = @Profile WHERE Email = @Email"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.Add("@Profile", SqlDbType.VarBinary, -1).Value = imgBytes
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 256).Value = email

                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                    If rowsAffected > 0 Then
                        NotificationCardManager.ShowNotification(Me, "Profile Picture Changed", txtName.Text & " Profile Picture has been changed.", , , My.Resources.settings_icon, Main.manilaTime, "private", , )
                        MessageBox.Show("Profile picture successfully updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        InsertSystemLog("Profile picture updated for user " & email, "Settings")
                    Else
                        MessageBox.Show("No matching user found. Please check the email.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error updating profile picture: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ---------------- Name Change ----------------
    Private Sub btnChangeName_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnChangeName.Click
        If String.IsNullOrWhiteSpace(txtName.Text) Then
            MessageBox.Show("Please enter a name.", "Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim id As Integer
        If Not Integer.TryParse(lblID.Text, id) Then
            MessageBox.Show("Invalid employee ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Try
            Using conn As New SqlConnection(connString)
                Using cmd As New SqlCommand("UPDATE Employees SET name=@name WHERE employee_id=@id", conn)
                    cmd.Parameters.Add("@name", SqlDbType.NVarChar, 200).Value = txtName.Text.Trim()
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = id
                    conn.Open()
                    Dim rows As Integer = cmd.ExecuteNonQuery()
                    If rows > 0 Then
                        MessageBox.Show("Name updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        lblName.Text = txtName.Text.Trim()
                        InsertSystemLog("Name changed to '" & txtName.Text.Trim() & "' for employee ID " & id, "Settings")
                    Else
                        MessageBox.Show("No matching employee found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error updating name: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ---------------- Password Change ----------------
    Private Sub btnChangePassword_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnChangePassword.Click
        Dim currentPass As String = txtCurrentPassword.Text.Trim()
        Dim newPass As String = txtPassword.Text.Trim()
        Dim confirmPass As String = txtPasswordConfirm.Text.Trim()

        If String.IsNullOrEmpty(currentPass) OrElse String.IsNullOrEmpty(newPass) OrElse String.IsNullOrEmpty(confirmPass) Then
            MessageBox.Show("Please fill in all password fields.", "Missing Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If newPass <> confirmPass Then
            MessageBox.Show("New password and confirmation do not match.", "Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim id As Integer
        If Not Integer.TryParse(lblID.Text, id) Then
            MessageBox.Show("Invalid employee ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Try
            Using conn As New SqlConnection(connString)
                conn.Open()

                Dim storedHash As String = Nothing
                Using cmd As New SqlCommand("SELECT password_hash FROM Employees WHERE employee_id=@id", conn)
                    cmd.Parameters.AddWithValue("@id", id)
                    Dim result As Object = cmd.ExecuteScalar()
                    If result IsNot Nothing Then storedHash = result.ToString()
                End Using

                If storedHash Is Nothing Then
                    MessageBox.Show("Account not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If

                Dim currentHash As String = HashPassword(currentPass)
                If storedHash <> currentHash Then
                    MessageBox.Show("Current password is incorrect.", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If

                Dim newHash As String = HashPassword(newPass)
                If newHash = storedHash Then
                    MessageBox.Show("New password cannot be the same as your current password.", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                Using updateCmd As New SqlCommand("UPDATE Employees SET password_hash=@newPass WHERE employee_id=@id", conn)
                    updateCmd.Parameters.AddWithValue("@newPass", newHash)
                    updateCmd.Parameters.AddWithValue("@id", id)
                    Dim rows As Integer = updateCmd.ExecuteNonQuery()
                    If rows > 0 Then
                        NotificationCardManager.ShowNotification(Me, "Employee Name Updated", " Account name has been updated to '" & txtName.Text.Trim() & "'.", , , My.Resources.settings_animated_icon_fast, Main.manilaTime, "private", , )
                        MessageBox.Show("Password changed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        txtCurrentPassword.Clear()
                        txtPassword.Clear()
                        txtPasswordConfirm.Clear()
                        InsertSystemLog("Password changed for employee ID " & id, "Settings")
                    Else
                        MessageBox.Show("Failed to update password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error changing password: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ---------------- Security Update ----------------
    Private Sub btnUpdateSecurity_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdateSecurity.Click
        Dim question As String = cmbQuestion.SelectedItem.ToString
        Dim answer As String = txtAnswer.Text.Trim()
        Dim confirmAnswer As String = txtConfirmAnswer.Text.Trim()

        If String.IsNullOrEmpty(question) OrElse String.IsNullOrEmpty(answer) OrElse String.IsNullOrEmpty(confirmAnswer) Then
            MessageBox.Show("Please fill in all fields.", "Missing Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If answer <> confirmAnswer Then
            MessageBox.Show("Security answers do not match.", "Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim id As Integer
        If Not Integer.TryParse(lblID.Text, id) Then
            MessageBox.Show("Invalid employee ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Try
            Using conn As New SqlConnection(connString)
                conn.Open()

                Dim hashedAnswer As String = HashPassword(answer)

                Dim cmd As New SqlCommand("UPDATE Employees SET SecurityQuestion=@q, SecurityAnswer=@a WHERE employee_id=@id", conn)
                cmd.Parameters.AddWithValue("@q", question)
                cmd.Parameters.AddWithValue("@a", hashedAnswer)
                cmd.Parameters.AddWithValue("@id", id)

                Dim rows As Integer = cmd.ExecuteNonQuery()
                If rows > 0 Then
                    MessageBox.Show("Security question and answer updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    updateSettings()
                    txtAnswer.Clear()
                    txtConfirmAnswer.Clear()
                    InsertSystemLog("Security question/answer updated for employee ID " & id, "Settings")
                Else
                    MessageBox.Show("Failed to update security details.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error updating security question: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ---------------- Load & Update Settings ----------------
    Sub updateSettings()
        Try
            Using con As New SqlConnection(connString)
                con.Open()

                Dim query As String = "SELECT employee_id, name, email, role, SecurityQuestion, ProfilePicture FROM Employees WHERE email = @email"

                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@email", Main.lblEmail.Text.Trim())

                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            lblId.Text = reader("employee_id").ToString()
                            lblEmail.Text = reader("email").ToString()
                            lblName.Text = reader("name").ToString() : txtName.Text = reader("name").ToString()
                            lblRole.Text = reader("role").ToString()
                            cmbQuestion.SelectedItem = reader("SecurityQuestion").ToString()

                            ' Load Profile Picture
                            If Not IsDBNull(reader("ProfilePicture")) Then
                                Dim imgBytes As Byte() = DirectCast(reader("ProfilePicture"), Byte())
                                Using ms As New MemoryStream(imgBytes)
                                    picProfile.Image = Image.FromStream(ms)
                                End Using
                            Else
                                picProfile.Image = My.Resources.no_image
                            End If
                        Else
                            MessageBox.Show("Employee not found.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading settings: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Settings_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ApplyRoundedCornersWithOutline(Me)
        updateSettings()
    End Sub

    Private Sub Settings_VisibleChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.VisibleChanged
        updateSettings()
    End Sub

    Private Sub btnAdminSettings_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdminSettings.Click
        Me.Hide()
        SettingsAdmin.Show()
    End Sub

    Private Sub btnTerms_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnTerms.Click
        TermsAndConditions.Show()
    End Sub

End Class
