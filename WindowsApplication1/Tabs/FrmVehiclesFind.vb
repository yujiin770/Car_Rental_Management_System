Imports System.Data.SqlClient
Imports Guna.UI2.WinForms
Imports System.IO

Public Class FrmVehiclesFind
    Private vehiclesTable As DataTable
    Public vehicleID As String

    ' ======================== VIEW DATA ========================
    Sub viewData()
        Try
            Dim sql As String =
                "SELECT c.car_id AS [ID], c.vehicle_uuid AS [UUID], c.model AS [Model], c.plate_no AS [Plate No], " &
                "c.transmission AS [Transmission], c.fuel_type AS [Fuel Type], c.status AS [Status], " &
                "c.rate_per_day AS [Rate Per Day], c.vehicle_type AS [Vehicle Type], " &
                "c.created_at AS [Added Date], c.updated_at AS [Updated At], " &
                "COUNT(r2.rental_id) AS [Total Rentals] " &
                "FROM Cars c " &
                "LEFT JOIN Rentals r2 ON c.car_id = r2.car_id " &
                "GROUP BY c.car_id, c.vehicle_uuid, c.model, c.plate_no, c.transmission, c.fuel_type, c.status, " &
                "c.rate_per_day, c.vehicle_type, c.created_at, c.updated_at " &
                "ORDER BY [Total Rentals] DESC"

            Using adapter As New SqlDataAdapter(sql, connString)
                vehiclesTable = New DataTable()
                adapter.Fill(vehiclesTable)
                dgvVehicles.DataSource = vehiclesTable

                ' --- Show only selected columns ---
                For Each col As DataGridViewColumn In dgvVehicles.Columns
                    col.Visible = False
                Next

                dgvVehicles.Columns("ID").Visible = True
                dgvVehicles.Columns("Model").Visible = True
                dgvVehicles.Columns("Plate No").Visible = True
                dgvVehicles.Columns("Transmission").Visible = True
                dgvVehicles.Columns("Status").Visible = True
                dgvVehicles.Columns("Rate Per Day").Visible = True

                ' --- Set column widths ---
                dgvVehicles.Columns("ID").Width = 45
                dgvVehicles.Columns("Model").Width = 160
                dgvVehicles.Columns("Plate No").Width = 93
                dgvVehicles.Columns("Transmission").Width = 120
                dgvVehicles.Columns("Status").Width = 120
                dgvVehicles.Columns("Rate Per Day").Width = 93
            End Using

            ' --- Auto-update statuses ---
            Using conn As New SqlConnection(connString)
                conn.Open()

                ' Mark rented
                Dim sqlRented As String =
                    "UPDATE Cars SET status = 'Rented' " &
                    "WHERE car_id IN (SELECT car_id FROM Rentals WHERE status='Active') " &
                    "AND status <> 'Maintenance'"
                Using cmd As New SqlCommand(sqlRented, conn)
                    cmd.ExecuteNonQuery()
                End Using

                ' Mark available
                Dim sqlAvailable As String =
                    "UPDATE Cars SET status = 'Available' " &
                    "WHERE car_id NOT IN (SELECT car_id FROM Rentals WHERE status='Active') " &
                    "AND status <> 'Maintenance'"
                Using cmd As New SqlCommand(sqlAvailable, conn)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading vehicles: " & ex.Message)
        End Try
    End Sub

    ' ======================== FORM LOAD ========================
    Private Sub FrmVehicles_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        viewData()

        ' Add QR button
        If dgvVehicles.Columns("QR") Is Nothing Then
            Dim btnQRCol As New DataGridViewButtonColumn()
            btnQRCol.Name = "QR"
            btnQRCol.HeaderText = "QR"
            btnQRCol.Text = "QR"
            btnQRCol.Width = 60
            btnQRCol.UseColumnTextForButtonValue = True
            dgvVehicles.Columns.Add(btnQRCol)
        End If
    End Sub

    ' ======================== CLICK EVENT ========================
    Private Sub dgvVehicles_CellClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs) Handles dgvVehicles.CellClick
        If e.RowIndex < 0 Then Exit Sub
        Dim row As DataGridViewRow = dgvVehicles.Rows(e.RowIndex)
        Dim uuidValue As String = row.Cells("uuid").Value.ToString()
        LoadVehicleImage(uuidValue)
        Select Case dgvVehicles.Columns(e.ColumnIndex).Name
            Case "QR"
                FrmVehicles.ShowVehicleQR(row)
        End Select
    End Sub

    ' ======================== LOAD IMAGE ========================
    Private Sub LoadVehicleImage(ByVal vehicleUUID As String)
        Try
            Dim sql As String = "SELECT vehicle_image FROM Cars WHERE vehicle_uuid=@uuid"
            Using conn As New SqlConnection(connString), cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@uuid", Guid.Parse(vehicleUUID))
                conn.Open()
                Dim imgObj = cmd.ExecuteScalar()
                txtUUID.Text = vehicleUUID
                If imgObj IsNot DBNull.Value Then
                    Dim imgBytes As Byte() = DirectCast(imgObj, Byte())
                    Using ms As New MemoryStream(imgBytes)
                        imgVehicle.Image = New Bitmap(ms)
                    End Using
                Else
                    imgVehicle.Image = My.Resources.no_image
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading vehicle image: " & ex.Message)
        End Try
    End Sub

    ' ======================== SEARCH ========================
    Private Sub txtSearch_TextChanged(ByVal sender As Object, ByVal e As EventArgs) Handles txtSearch.TextChanged
        If vehiclesTable Is Nothing Then Exit Sub
        Dim dv As New DataView(vehiclesTable)
        dv.RowFilter = String.Format("[Model] LIKE '%{0}%' OR [Plate No] LIKE '%{0}%' OR [Status] LIKE '%{0}%'",
                                     txtSearch.Text.Replace("'", "''"))
        dgvVehicles.DataSource = dv
    End Sub

    ' ======================== REFRESH ON SHOW ========================
    Private Sub FrmVehicles_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.VisibleChanged
        viewData()
        dgvVehicles.Columns("QR").Visible = True
    End Sub

    Private Sub btnNewRent_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNewRent.Click
        Try
            ' --- Validate that txtUUID exists and has a value ---
            If txtUUID Is Nothing OrElse String.IsNullOrWhiteSpace(txtUUID.Text) Then
                MsgBox("Vehicle UUID is missing.", MsgBoxStyle.Exclamation, "QR Code Error")
                Exit Sub
            End If

            ' --- Assign UUID to NewRentalVehicle form ---
            NewRentalVehicle.txtVehicleId.Text = txtUUID.Text

            ' --- Initialize QR Generator ---
            Dim QR_Generator As New MessagingToolkit.QRCode.Codec.QRCodeEncoder With {
                .QRCodeVersion = 3,
                .QRCodeScale = 6,
                .QRCodeErrorCorrect = MessagingToolkit.QRCode.Codec.QRCodeEncoder.ERROR_CORRECTION.M
            }

            ' --- Generate QR code using the Vehicle UUID ---
            Dim qrBmp As Bitmap = QR_Generator.Encode(txtUUID.Text.Trim())

            ' --- Optional: Add white border for better readability ---
            Dim borderSize As Integer = 10
            Dim borderedBmp As New Bitmap(qrBmp.Width + borderSize * 2, qrBmp.Height + borderSize * 2)
            Using g As Graphics = Graphics.FromImage(borderedBmp)
                g.Clear(Color.White)
                g.DrawImage(qrBmp, New Rectangle(borderSize, borderSize, qrBmp.Width, qrBmp.Height))
            End Using

            ' --- Display the QR code on the NewRentalVehicle form ---
            NewRentalVehicle.ImgQR.Image = borderedBmp

            ' --- Show next form ---
            Me.Hide()
            Main.Enabled = True
            Main.BringToFront()

        Catch ex As Exception
            MsgBox("Error generating vehicle QR code: " & ex.Message, MsgBoxStyle.Critical, "QR Code Error")
        End Try
    End Sub


    Private Sub Guna2ControlBox2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Guna2ControlBox2.Click
        Main.Enabled = True
        Main.BringToFront()
    End Sub

    Private Sub FrmVehiclesFind_FormClosed(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed
        Main.Enabled = True
        Main.BringToFront()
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
End Class
