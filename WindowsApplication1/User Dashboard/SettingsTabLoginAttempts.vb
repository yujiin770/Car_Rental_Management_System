Imports System.Data.SqlClient
Public Class SettingsTabLoginAttempts

    ' ---------- Display LoginAttempts ----------
    Private Sub LoadLoginAttempts()

        Dim sql As String = "SELECT Email, FailedCount, LastFailed FROM LoginAttempts"
        Using adapter As New SqlDataAdapter(sql, connString)
            Dim data As New DataTable
            adapter.Fill(data)
            dgvUsers.DataSource = data
            dgvUsers.Columns(0).Width = 150
            dgvUsers.Columns(1).Width = 80
            dgvUsers.Columns(2).Width = 150

            ' Show or hide lblNote based on table content
            If data.Rows.Count = 0 Then
                lblNote.Visible = True
                dgvUsers.Visible = False
            Else
                lblNote.Visible = False
                dgvUsers.Visible = True
            End If
        End Using
    End Sub

    ' ---------- When a row is clicked ----------
    Private Sub dgvUsers_CellClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs) Handles dgvUsers.CellClick
        ' Optional: you can highlight the selected email or display it somewhere
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvUsers.Rows(e.RowIndex)
            ' Example: display selected email in a label
            'lblSelectedEmail.Text = row.Cells("Email").Value.ToString()
        End If
    End Sub

    ' ---------- Delete selected login attempt ----------
    Private Sub btnRemoveOne_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnRemoveOne.Click
        If dgvUsers.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a row to remove.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim emailToDelete As String = dgvUsers.SelectedRows(0).Cells("Email").Value.ToString()

        Try
            Using conn As New SqlConnection(connString)
                Using cmd As New SqlCommand("DELETE FROM LoginAttempts WHERE Email=@Email", conn)
                    cmd.Parameters.AddWithValue("@Email", emailToDelete)
                    conn.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            InsertSystemLog("Removed login attempt for: " & emailToDelete, "Settings")
            LoadLoginAttempts()

            MessageBox.Show("Selected login attempt removed.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Error removing login attempt: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ---------- Delete all login attempts ----------
    Private Sub btnRemoveAll_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnRemoveAll.Click
        If MessageBox.Show("Are you sure you want to delete all login attempts?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                Using conn As New SqlConnection(connString)
                    Using cmd As New SqlCommand("DELETE FROM LoginAttempts", conn)
                        conn.Open()
                        cmd.ExecuteNonQuery()
                    End Using
                End Using

                InsertSystemLog("Removed all login attempts", "Settings")
                LoadLoginAttempts()
                MessageBox.Show("All login attempts have been removed.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Error removing login attempts: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub


    ' ---------- On Form Load (or Tab Load) ----------
    Private Sub YourForm_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        LoadLoginAttempts()
    End Sub

    Private Sub btnRefresh_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRefresh.Click
        LoadLoginAttempts()
    End Sub
End Class