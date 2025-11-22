Imports System.Data.SqlClient
Public Class SettingsAdmin

    Private Sub Settings_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ApplyRoundedCornersWithOutline(Me)
    End Sub


    Dim loadFirstBeforeNotify As Boolean
    Private Sub GunaWinSwitch1_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles GunaWinSwitch1.CheckedChanged
        Dim canGoOnline As Boolean = False
        Try
            Dim ping As New System.Net.NetworkInformation.Ping()
            Dim reply = ping.Send("8.8.8.8", 1000) ' 1-second timeout
            If reply.Status = Net.NetworkInformation.IPStatus.Success Then
                canGoOnline = True
            End If
        Catch
            canGoOnline = False
        End Try

        ' Prevent turning online if no internet
        If GunaWinSwitch1.Checked AndAlso Not canGoOnline Then
            MessageBox.Show("No internet connection detected! Switching to Offline Mode.", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            GunaWinSwitch1.Checked = False
            isOnline = False
            Return
        Else
            isOnline = GunaWinSwitch1.Checked
        End If

        ' Update Settings table
        Try
            Using conn As New SqlConnection(Utilities.connString)
                conn.Open()
                Using cmd As New SqlCommand("UPDATE Settings SET IsOnline=@IsOnline", conn)
                    cmd.Parameters.AddWithValue("@IsOnline", If(isOnline, 1, 0))
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine("Error updating Settings table: " & ex.Message)
        End Try

        ' Initialize manilaTime
        If loadFirstBeforeNotify Then
            If isOnline Then
                MessageBox.Show("Switched to Online Mode", "Turned On", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("Switched to Offline Mode", "Turned Off", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End If

        If isOnline Then
            LoginForm.UpdateManilaTime()
            Utilities.InsertSystemLog("Switched to Online Mode")
            LoginForm.lblMode.Text = "Online Mode"
        Else
            If Main.manilaTime = DateTime.MinValue Then Main.manilaTime = DateTime.Now
            Utilities.InsertSystemLog("Switched to Offline Mode")
            LoginForm.lblMode.Text = "Offline Mode"
        End If
        loadFirstBeforeNotify = True
    End Sub

    Private Sub SettingsAdmin_VisibleChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.VisibleChanged

    End Sub

    Private Sub SettingsAdmin_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Guna2ControlBox2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Guna2ControlBox2.Click
        Me.Hide()
        Main.Enabled = True
        Main.BringToFront()
    End Sub

    Private Sub SettingsAdmin_FormClosed(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed
        Me.Hide()
        Main.Enabled = True
        Main.BringToFront()
    End Sub

    Private Sub btnManage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnManage.Click
        lblHide.Visible = False
        panelAdmin.Controls.Clear()
        SettingsTabAccount.TopLevel = False
        SettingsTabAccount.Dock = DockStyle.Fill
        panelAdmin.Controls.Add(SettingsTabAccount)
        SettingsTabAccount.Show()
    End Sub

    Private Sub btnActionLogs_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnActionLogs.Click
        lblHide.Visible = False
        panelAdmin.Controls.Clear()
        SettingsTabLogs.TopLevel = False
        SettingsTabLogs.Dock = DockStyle.Fill
        panelAdmin.Controls.Add(SettingsTabLogs)
        SettingsTabLogs.Show()
    End Sub

    Private Sub btnLoginAttempt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoginAttempt.Click
        lblHide.Visible = False
        panelAdmin.Controls.Clear()
        SettingsTabLoginAttempts.TopLevel = False
        SettingsTabLoginAttempts.Dock = DockStyle.Fill
        panelAdmin.Controls.Add(SettingsTabLoginAttempts)
        SettingsTabLoginAttempts.Show()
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

    Private Sub btnNormal_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNormal.Click
        Me.Hide()
        Settings.Show()
        Settings.BringToFront()
    End Sub

    Private Sub btnBackup_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBackup.Click
        lblHide.Visible = False
        panelAdmin.Controls.Clear()
        SettingsTabBackup.TopLevel = False
        'SettingsTabBackup.Dock = DockStyle.Fill
        panelAdmin.Controls.Add(SettingsTabBackup)
        SettingsTabBackup.Show()
    End Sub
End Class