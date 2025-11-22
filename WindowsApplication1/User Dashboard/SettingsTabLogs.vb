Imports System.Data.SqlClient
Public Class SettingsTabLogs

    Sub SettingsTabLogsLoad()
        Dim filter As String = txtSearch.Text.Trim()
        Dim categoryFilter As String = If(cmbStatus.SelectedIndex >= 0, cmbStatus.SelectedItem.ToString(), "")

        ' Base query
        Dim sql As String = "SELECT LogID, ActionDesc, ServerTime, Category FROM SystemLogs WHERE (ActionDesc LIKE '%' + @Filter + '%' OR Category LIKE '%' + @Filter + '%')"

        ' Apply category filter only if something is selected
        If Not String.IsNullOrEmpty(categoryFilter) Then
            sql &= " AND Category = @Category"
        End If

        ' Apply date range only if checkbox is checked
        If checkDateRange.Checked Then
            dtpEndDate.Enabled = True
            dtpStartDate.Enabled = True
            sql &= " AND ServerTime BETWEEN @StartDate AND @EndDate"
        Else
            dtpEndDate.Enabled = False
            dtpStartDate.Enabled = False
        End If

        sql &= " ORDER BY ServerTime DESC"

        Using conn As New SqlConnection(connString)
            Using adapter As New SqlDataAdapter(sql, conn)
                adapter.SelectCommand.Parameters.AddWithValue("@Filter", filter)
                If Not String.IsNullOrEmpty(categoryFilter) Then
                    adapter.SelectCommand.Parameters.AddWithValue("@Category", categoryFilter)
                End If

                If checkDateRange.Checked Then
                    Dim startDate As Date = dtpStartDate.Value.Date
                    Dim endDate As Date = dtpEndDate.Value.Date.AddDays(1).AddSeconds(-1) ' Include full day
                    adapter.SelectCommand.Parameters.AddWithValue("@StartDate", startDate)
                    adapter.SelectCommand.Parameters.AddWithValue("@EndDate", endDate)
                End If

                Dim data As New DataTable
                adapter.Fill(data)
                dgvLogs.DataSource = data

                ' Only set column widths if there are columns
                If dgvLogs.Columns.Count >= 4 Then
                    dgvLogs.Columns(0).Width = 70
                    dgvLogs.Columns(1).Width = 300
                    dgvLogs.Columns(2).Width = 150
                    dgvLogs.Columns(3).Width = 70
                End If

            End Using
        End Using
    End Sub

    ' Trigger reload on search, date or category change
    Private Sub txtSearch_TextChanged(ByVal sender As Object, ByVal e As EventArgs) Handles txtSearch.TextChanged
        SettingsTabLogsLoad()
    End Sub

    Private Sub dtpStartDate_ValueChanged(ByVal sender As Object, ByVal e As EventArgs) Handles dtpStartDate.ValueChanged
        SettingsTabLogsLoad()
    End Sub

    Private Sub dtpEndDate_ValueChanged(ByVal sender As Object, ByVal e As EventArgs) Handles dtpEndDate.ValueChanged
        SettingsTabLogsLoad()
    End Sub

    Private Sub checkDateRange_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles checkDateRange.CheckedChanged
        SettingsTabLogsLoad()
    End Sub

    Private Sub cmbStatus_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles cmbStatus.SelectedIndexChanged
        SettingsTabLogsLoad()
    End Sub

End Class
