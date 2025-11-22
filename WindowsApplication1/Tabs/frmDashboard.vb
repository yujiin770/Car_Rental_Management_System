Imports System.IO
Imports System.Data.SqlClient
Imports System.Windows.Forms.DataVisualization.Charting

Public Class frmDashboard

    Private Sub lblBtn_minimize_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Main.WindowState = FormWindowState.Minimized
    End Sub

    ' --- General method to load dashboard ---
    Private Sub LoadDashboard(ByVal startDate As DateTime, ByVal endDate As DateTime)
        Try
            Dim query As String =
                "SELECT TOP 1 c.model, c.year, c.vehicle_image, sub.totalRentals, sub.totalRevenue " &
                "FROM (" &
                "   SELECT r.car_id, COUNT(r.rental_uuid) AS totalRentals, SUM(r.total_cost) AS totalRevenue " &
                "   FROM RentalsUsed r " &
                "   WHERE r.updated_at BETWEEN @StartDate AND @EndDate " &
                "   GROUP BY r.car_id" &
                ") sub " &
                "INNER JOIN Cars c ON c.car_id = sub.car_id " &
                "ORDER BY sub.totalRentals DESC"

            Dim dt As New DataTable()
            Using conn As New SqlConnection(connString)
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@StartDate", startDate)
                    cmd.Parameters.AddWithValue("@EndDate", endDate)

                    Using adapter As New SqlDataAdapter(cmd)
                        adapter.Fill(dt)
                    End Using
                End Using
            End Using

            If dt.Rows.Count > 0 Then
                Dim row = dt.Rows(0)
                lblModel.Text = row("model").ToString() & " " & row("year").ToString()
                lblTotalRentals.Text = row("totalRentals").ToString()
                lblRevenue.Text = "₱ " & Convert.ToDecimal(row("totalRevenue")).ToString("N2")

                If row("vehicle_image") IsNot DBNull.Value Then
                    Dim imgBytes() As Byte = DirectCast(row("vehicle_image"), Byte())
                    Using ms As New MemoryStream(imgBytes)
                        ImgVehicle.Image = Image.FromStream(ms)
                    End Using
                Else
                    ImgVehicle.Image = My.Resources.no_image
                End If
            Else
                lblModel.Text = "-"
                lblTotalRentals.Text = "0"
                lblRevenue.Text = "₱ 0.00"
                ImgVehicle.Image = My.Resources.no_image
            End If

        Catch ex As Exception
            MsgBox("Error loading dashboard: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    ' ---------- Load System Logs into dgvLogs ----------
    ' ---------- Load Top 5 Rentals into dgvLogs ----------
    ' ---------- Load Top 5 Rentals into dgvLogs ----------
    Sub LoadTopRentals()
        Try
            Dim query As String = "SELECT TOP 5 c.last_name + ', ' + c.first_name AS [Customer], ca.model + ' (' + CAST(ca.year AS VARCHAR(4)) + ')' AS [Car], CASE WHEN GETDATE() <= r.rent_end THEN CAST(DATEDIFF(DAY, GETDATE(), r.rent_end) + 1 AS VARCHAR) + ' days left' ELSE '-' + CAST(DATEDIFF(DAY, r.rent_end, GETDATE()) AS VARCHAR) + ' days late' END AS [Status], N'₱ ' + CAST(ROUND(r.rate_per_day, 2) AS NVARCHAR(20)) AS [Base Rental], N'₱ ' + CAST(ROUND((DATEDIFF(DAY, r.rent_start, r.rent_end) + 1) * r.rate_per_day, 2) AS NVARCHAR(20)) AS [Total Base] FROM Rentals r INNER JOIN Customers c ON r.customer_id = c.customer_id INNER JOIN Cars ca ON r.car_id = ca.car_id ORDER BY r.rent_start DESC;"

                    Dim dt As New DataTable()

                    Using conn As New SqlConnection(connString)
                        Using cmd As New SqlCommand(query, conn)
                            Using adapter As New SqlDataAdapter(cmd)
                                adapter.Fill(dt)
                            End Using
                        End Using
                    End Using

            If dgvLogs IsNot Nothing Then
                dgvLogs.DataSource = dt

                ' Row settings
                dgvLogs.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
                dgvLogs.DefaultCellStyle.WrapMode = DataGridViewTriState.True

                ' Column settings
                dgvLogs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None ' prevents auto-resizing
                dgvLogs.ScrollBars = ScrollBars.Both ' allow horizontal + vertical scrolling

                ' Optional: set initial column widths
                If dgvLogs.Columns.Count >= 7 Then
                    dgvLogs.Columns("Customer").Width = 150
                    dgvLogs.Columns("Car").Width = 150
                    dgvLogs.Columns("Start Date").Width = 90
                    dgvLogs.Columns("End Date").Width = 90
                    dgvLogs.Columns("Status").Width = 80
                    dgvLogs.Columns("Base Rental").Width = 90
                    dgvLogs.Columns("Total Base").Width = 90
                End If
            End If




    Catch ex As Exception
            MsgBox("Error loading top rentals: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub



    ' ---------- Load Vehicle Stats ----------
    Sub LoadVehicleStats()
        Try
            Using conn As New SqlConnection(connString)
                conn.Open()

                lblTotalVehicles.Text = New SqlCommand("SELECT COUNT(*) FROM Cars", conn).ExecuteScalar().ToString()
                lblAvailableVehicles.Text = New SqlCommand("SELECT COUNT(*) FROM Cars WHERE status = 'Available'", conn).ExecuteScalar().ToString()
                lblRentedVehicles.Text = New SqlCommand("SELECT COUNT(*) FROM Cars WHERE status = 'Rented'", conn).ExecuteScalar().ToString()
                lblMaintenance.Text = New SqlCommand("SELECT COUNT(*) FROM Cars WHERE status = 'Maintenance'", conn).ExecuteScalar().ToString()
            End Using
        Catch ex As Exception
            MsgBox("Error loading vehicle stats: " & ex.Message)
        End Try
    End Sub

    ' ---------- Load Employee Revenue Chart ----------
    Sub LoadEmployeeRevenueChart()
        Try
            ' --- Query employee revenue from RentalsUsed ---
            Dim query As String = "SELECT e.employee_id, e.Name, SUM(r.total_cost) AS total_revenue " &
                                  "FROM RentalsUsed r INNER JOIN Employees e ON r.employee_id = e.employee_id " &
                                  "GROUP BY e.employee_id, e.Name " &
                                  "HAVING SUM(r.total_cost) > 0 " &
                                  "ORDER BY total_revenue DESC"

            Dim dt As New DataTable()
            Using conn As New SqlConnection(connString)
                Using cmd As New SqlCommand(query, conn)
                    Using adapter As New SqlDataAdapter(cmd)
                        adapter.Fill(dt)
                    End Using
                End Using
            End Using

            ' --- Clear previous chart ---
            chartEmployeeRevenueRankings.Series.Clear()
            chartEmployeeRevenueRankings.ChartAreas.Clear()
            chartEmployeeRevenueRankings.Legends.Clear()

            ' --- Add Chart Area ---
            Dim chartArea As New ChartArea("RevenueChartArea")
            chartEmployeeRevenueRankings.ChartAreas.Add(chartArea)

            ' --- Add Legend ---
            Dim legend As New Legend()
            legend.Docking = Docking.Right
            legend.Alignment = StringAlignment.Center
            legend.LegendStyle = LegendStyle.Column
            chartEmployeeRevenueRankings.Legends.Add(legend)

            ' --- Create Pie Series ---
            Dim series As New Series("Revenue")
            series.ChartType = SeriesChartType.Pie
            series.XValueMember = "Name"
            series.YValueMembers = "total_revenue"
            series.IsValueShownAsLabel = True
            series.LabelFormat = "₱ {0:N2}" ' show pesos with 2 decimals
            series.Font = New Font("Segoe UI", 9, FontStyle.Bold)
            series.SetCustomProperty("PieLabelStyle", "Outside")
            series.SetCustomProperty("PieDrawingStyle", "SoftEdge")
            series.BorderColor = Color.White
            series.BorderWidth = 2

            ' --- Assign colors (darkred primary, gray fallback) ---
            Dim colors As Color() = {Color.DarkRed, Color.Gray, Color.Orange, Color.MediumSeaGreen, Color.MediumBlue, Color.Purple}
            For i As Integer = 0 To dt.Rows.Count - 1
                series.Points.AddXY(dt.Rows(i)("Name").ToString(), dt.Rows(i)("total_revenue"))
                series.Points(i).Color = colors(i Mod colors.Length)
            Next

            chartEmployeeRevenueRankings.Series.Add(series)
            chartEmployeeRevenueRankings.DataBind()

        Catch ex As Exception
            MsgBox("Error loading employee revenue chart: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub



    ' ---------- Get Top Vehicle ----------
    Private Function GetTopVehicle(ByVal query As String, ByVal params As Dictionary(Of String, Object)) As DataTable
        Dim dt As New DataTable()
        Using conn As New SqlConnection(connString)
            Using cmd As New SqlCommand(query, conn)
                If params IsNot Nothing Then
                    For Each kvp In params
                        cmd.Parameters.AddWithValue(kvp.Key, kvp.Value)
                    Next
                End If
                Using adapter As New SqlDataAdapter(cmd)
                    adapter.Fill(dt)
                End Using
            End Using
        End Using
        Return dt
    End Function

    Private Sub DisplayVehicleData(ByVal dt As DataTable)
        If dt.Rows.Count > 0 Then
            Dim row = dt.Rows(0)
            lblModel.Text = row("model").ToString() & " " & row("year").ToString()
            lblTotalRentals.Text = row("totalRentals").ToString()
            lblRevenue.Text = "₱ " & Convert.ToDecimal(row("totalRevenue")).ToString("N2")

            If row("vehicle_image") IsNot DBNull.Value Then
                Dim imgBytes() As Byte = DirectCast(row("vehicle_image"), Byte())
                Using ms As New MemoryStream(imgBytes)
                    ImgVehicle.Image = Image.FromStream(ms)
                End Using
            Else
                ImgVehicle.Image = My.Resources.no_image
            End If
        Else
            lblModel.Text = "-"
            lblTotalRentals.Text = "0"
            lblRevenue.Text = "₱ 0.00"
            ImgVehicle.Image = My.Resources.no_image
        End If
    End Sub

  ' --- Daily ---
    Private Sub btnDaily_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnDaily.Click
        Dim today As DateTime = Main.manilaTime.Date
        LoadDashboard(today, today)
    End Sub

    ' --- Weekly ---
    Private Sub btnWeekly_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnWeekly.Click
        Dim today As DateTime = Main.manilaTime.Date
        ' DayOfWeek is an Enum, Sunday = 0, Monday = 1, ..., Saturday = 6
        Dim dayOfWeek As Integer = CInt(today.DayOfWeek)
        If dayOfWeek = 0 Then dayOfWeek = 7 ' treat Sunday as 7
        Dim weekStart As DateTime = today.AddDays(-dayOfWeek + 1)
        Dim weekEnd As DateTime = weekStart.AddDays(6)
        LoadDashboard(weekStart, weekEnd)
    End Sub


    ' --- Monthly ---
    Private Sub btnMonthly_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnMonthly.Click
        Dim today As DateTime = Main.manilaTime.Date
        Dim monthStart As DateTime = New DateTime(today.Year, today.Month, 1)
        Dim monthEnd As DateTime = monthStart.AddMonths(1).AddDays(-1)
        LoadDashboard(monthStart, monthEnd)
    End Sub

    ' --- Yearly ---
    Private Sub btnYearly_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnYearly.Click
        Dim today As DateTime = Main.manilaTime.Date
        Dim yearStart As DateTime = New DateTime(today.Year, 1, 1)
        Dim yearEnd As DateTime = New DateTime(today.Year, 12, 31)
        LoadDashboard(yearStart, yearEnd)
    End Sub
   


    ' ---------- Form Visible Changed ----------
    Private Sub frmDashboard_VisibleChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.VisibleChanged
        NotificationCardManager.LoadNotifications(Me, top:=75, left:=-1)
        LoadEmployeeRevenueChart()
        LoadVehicleStats()
        LoadTopRentals()
    End Sub
    Dim anyVisible As Boolean
    Private Sub btnNotification_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnNotification.Click
        ' Check if any notification is currently visible

        anyVisible = Not anyVisible
        If anyVisible Then
            ' Hide all notifications
            lblStatusNotification.Text = "Status:Hidden"
            lblStatusNotification.ForeColor = Color.LightCoral
            btnNotification.HoverState.Image = My.Resources.Notification
            btnNotification.HoverState.BorderColor = Color.LightCoral
            btnNotification.Image = My.Resources.Block_Notification
            NotificationCardManager.HideAllNotifications()
        Else
            ' Show all notifications
            lblStatusNotification.Text = "Status:Shown"
            lblStatusNotification.ForeColor = Color.Lime
            btnNotification.HoverState.BorderColor = Color.Lime
            btnNotification.HoverState.Image = My.Resources.Block_Notification
            btnNotification.Image = My.Resources.Notification
            NotificationCardManager.ShowAllNotifications()
        End If
    End Sub



    Private Sub Guna2CircleButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Guna2CircleButton1.Click
        NotificationCardManager.ShowNotification(Me, "Title Message", "This is a description message for testing", Color.LightCoral, Color.Gold, My.Resources.Notification, )
    End Sub

    Private Sub btnHideNotification_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHideNotification.Click
        ' Check if there are any notifications
        If NotificationCardManager.NotificationCount = 0 Then
            ' Do nothing if no notifications
            Return
        End If

        ' Ask for confirmation
        Dim result As DialogResult = MessageBox.Show(
            "Are you sure you want to mark all notifications as read?",
            "Confirm",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        ' If user clicks Yes, mark all as read
        If result = DialogResult.Yes Then
            NotificationCardManager.MarkAllAsRead()
        End If
    End Sub
End Class
