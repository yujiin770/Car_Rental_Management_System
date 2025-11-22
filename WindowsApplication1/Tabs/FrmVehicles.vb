Imports System.Data.SqlClient
Imports Guna.UI2.WinForms
Imports System.IO

Public Class FrmVehicles
    Private vehiclesTable As DataTable
    Dim btnList As New List(Of Guna2Button)  ' Keep track of dynamic buttons


    Sub clear()
        imgVehicle.Image = My.Resources.no_image
        lblID.Text = "ID:"
        txtModel.Clear()
        txtPlate.Clear()
        txtRatePerDay.Clear()
    End Sub


    Sub viewData()
        ' --- Load vehicle data including current status ---
        Dim sql As String =
            "SELECT c.car_id AS [ID], c.model AS [Model], c.plate_no AS [Plate No], " &
            "c.transmission AS [Transmission], c.fuel_type AS [Fuel Type], c.status AS [Status], " &
            "c.rate_per_day AS [Rate Per Day], c.vehicle_type AS [Vehicle Type], " &
            "c.created_at AS [Added Date], c.updated_at AS [Updated At], " &
            "COUNT(r2.rental_id) AS [Total Rentals] " &
            "FROM Cars c " &
            "LEFT JOIN Rentals r2 ON c.car_id = r2.car_id " &
            "GROUP BY c.car_id, c.model, c.plate_no, c.transmission, c.fuel_type, c.status, c.rate_per_day, c.vehicle_type, c.created_at, c.updated_at " &
            "ORDER BY [Total Rentals] DESC"

        Using adapter As New SqlDataAdapter(sql, connString)
            vehiclesTable = New DataTable()
            adapter.Fill(vehiclesTable)
            dgvVehicles.DataSource = vehiclesTable

            ' --- Column formatting ---
            dgvVehicles.Columns("ID").Width = 45
            dgvVehicles.Columns("Model").Width = 160
            dgvVehicles.Columns("Plate No").Width = 93
            dgvVehicles.Columns("Transmission").Width = 120
            dgvVehicles.Columns("Status").Width = 120
            dgvVehicles.Columns("Rate Per Day").Width = 93
            dgvVehicles.Columns("Updated At").Width = 225
            dgvVehicles.Columns("Fuel Type").Visible = False
            dgvVehicles.Columns("Total Rentals").Visible = False
            dgvVehicles.Columns("Vehicle Type").Visible = False
            dgvVehicles.Columns("Added Date").Visible = False
        End Using

        ' --- Auto-update Rented status for vehicles with active rentals ---
        Using conn As New SqlConnection(connString)
            conn.Open()

            ' Mark vehicles with active rentals as "Rented" unless they're "Maintenance"
            Dim sqlRented As String =
                "UPDATE Cars SET status = 'Rented' " &
                "WHERE car_id IN (SELECT car_id FROM Rentals WHERE status='Active') " &
                "AND status <> 'Maintenance'"
            Using cmd As New SqlCommand(sqlRented, conn)
                cmd.ExecuteNonQuery()
            End Using

            ' Reset vehicles without active rentals to "Available" unless they're "Maintenance"
            Dim sqlAvailable As String =
                "UPDATE Cars SET status = 'Available' " &
                "WHERE car_id NOT IN (SELECT car_id FROM Rentals WHERE status='Active') " &
                "AND status <> 'Maintenance'"
            Using cmd As New SqlCommand(sqlAvailable, conn)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub



    Private Sub FrmVehicles_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        viewData()

        ' Add Edit button column
        If dgvVehicles.Columns("Edit") Is Nothing Then
            Dim btnEditCol As New DataGridViewButtonColumn()
            btnEditCol.Name = "Edit"
            btnEditCol.HeaderText = "Edit"
            btnEditCol.Text = "Edit"
            btnEditCol.Width = 60
            btnEditCol.UseColumnTextForButtonValue = True
            dgvVehicles.Columns.Add(btnEditCol)
        End If

        ' Add QR button column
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

    Public frmEditVehicle As FrmCarsCRUD = Nothing

    Private Sub dgvVehicles_CellClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs) Handles dgvVehicles.CellClick
        If e.RowIndex < 0 Then Exit Sub
        Dim row As DataGridViewRow = dgvVehicles.Rows(e.RowIndex)

        Select Case dgvVehicles.Columns(e.ColumnIndex).Name
            Case "Edit"
                Main.Enabled = False
                OpenEditVehicleForm(row)
            Case "QR"
                ShowVehicleQR(row)
            Case Else
                ' Load main form controls when any other cell is clicked
                LoadVehicleDetailsToMainForm(row)
        End Select
    End Sub

    Private Sub LoadVehicleDetailsToMainForm(ByVal row As DataGridViewRow)
        Dim carId As Integer = CInt(row.Cells("ID").Value)
        lblID.Text = "ID: " & carId.ToString()
        txtModel.Text = row.Cells("Model").Value.ToString()
        txtPlate.Text = row.Cells("Plate No").Value.ToString()
        txtRatePerDay.Text = row.Cells("Rate Per Day").Value.ToString()

        ' Check if vehicle is rented
        Dim isRented As Boolean
        Using conn As New SqlConnection(connString)
            Using cmd As New SqlCommand("SELECT COUNT(*) FROM Rentals WHERE car_id=@carId", conn)
                cmd.Parameters.AddWithValue("@carId", carId)
                conn.Open()
                isRented = CInt(cmd.ExecuteScalar()) > 0
            End Using
        End Using

        cmbStatus.SelectedItem = row.Cells("Status").Value.ToString()
        cmbStatus.Enabled = Not isRented

        ' Load image from DB
        Using conn As New SqlConnection(connString)
            Using cmd As New SqlCommand("SELECT vehicle_image FROM Cars WHERE car_id=@id", conn)
                cmd.Parameters.AddWithValue("@id", carId)
                conn.Open()
                Dim imgObj = cmd.ExecuteScalar()
                If imgObj IsNot DBNull.Value Then
                    Dim imgBytes As Byte() = DirectCast(imgObj, Byte())
                    If imgBytes IsNot Nothing AndAlso imgBytes.Length > 0 Then
                        Using ms As New MemoryStream(imgBytes)
                            imgVehicle.Image = New Bitmap(Image.FromStream(ms))
                        End Using
                    Else
                        imgVehicle.Image = My.Resources.no_image
                    End If
                Else
                    imgVehicle.Image = My.Resources.no_image
                End If
            End Using
        End Using
    End Sub

    Private Sub OpenEditVehicleForm(ByVal row As DataGridViewRow)
        Try
            Dim carId As Integer = CInt(row.Cells("ID").Value)
            If frmEditVehicle Is Nothing OrElse frmEditVehicle.IsDisposed Then frmEditVehicle = New FrmCarsCRUD()

            ' Load basic data
            frmEditVehicle.txtID.Text = carId.ToString()
            frmEditVehicle.txtModel.Text = row.Cells("Model").Value.ToString()
            frmEditVehicle.txtPlate.Text = row.Cells("Plate No").Value.ToString()
            frmEditVehicle.txtRatePerDay.Text = row.Cells("Rate Per Day").Value.ToString()
            frmEditVehicle.cmbVehicleType.SelectedItem = row.Cells("Vehicle Type").Value.ToString()

            ' Disable status if rented
            Dim isRented As Boolean
            Using conn As New SqlConnection(connString)
                Using cmd As New SqlCommand("SELECT COUNT(*) FROM Rentals WHERE car_id=@carId", conn)
                    cmd.Parameters.AddWithValue("@carId", carId)
                    conn.Open()
                    isRented = CInt(cmd.ExecuteScalar()) > 0
                End Using
            End Using
            frmEditVehicle.cmbStatus.SelectedItem = row.Cells("Status").Value.ToString()
            frmEditVehicle.cmbStatus.Enabled = Not isRented

            ' Load full vehicle record including image & QR
            Using conn As New SqlConnection(connString)
                Dim sql As String = "SELECT * FROM Cars WHERE car_id=@id"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", carId)
                    conn.Open()
                    Using reader = cmd.ExecuteReader()
                        If reader.Read() Then
                            frmEditVehicle.txtYear.Text = reader("year").ToString()
                            frmEditVehicle.cmbTransmission.Text = reader("transmission").ToString()
                            frmEditVehicle.txtFuelType.Text = reader("fuel_type").ToString()

                            ' Vehicle Image
                            If Not IsDBNull(reader("vehicle_image")) Then
                                Dim imgBytes As Byte() = DirectCast(reader("vehicle_image"), Byte())
                                If imgBytes IsNot Nothing AndAlso imgBytes.Length > 0 Then
                                    Using ms As New MemoryStream(imgBytes)
                                        frmEditVehicle.ImgVehicle.Image = New Bitmap(ms)
                                    End Using
                                Else
                                    frmEditVehicle.ImgVehicle.Image = My.Resources.no_image
                                End If
                            Else
                                frmEditVehicle.ImgVehicle.Image = My.Resources.no_image
                            End If

                        End If
                    End Using
                End Using
            End Using

            frmEditVehicle.lblTopBarIndicator.Text = "Vehicle Details > Edit Vehicle"
            frmEditVehicle.btnAdd.Visible = False
            frmEditVehicle.btnUpdate.Visible = True
            frmEditVehicle.Show()
            frmEditVehicle.BringToFront()
            frmEditVehicle.GenerateQRCode()
        Catch ex As Exception
            MessageBox.Show("Error opening vehicle: " & ex.Message)
        End Try
    End Sub

    Friend Sub ShowVehicleQR(ByVal row As DataGridViewRow)
        Try
            ' --- Get car_id from the selected DataGridView row ---
            Dim carId As Integer = CInt(row.Cells("ID").Value)

            ' --- Get vehicle UUID and other details ---
            Dim dt As DataTable = Utilities.GetDataTable(
                "SELECT vehicle_uuid, model FROM Cars WHERE car_id=@id",
                New List(Of SqlParameter) From {New SqlParameter("@id", carId)}
            )

            If dt.Rows.Count = 0 Then
                MsgBox("Vehicle not found in database.", MsgBoxStyle.Exclamation)
                Exit Sub
            End If

            ' --- Use vehicle_uuid for QR code ---
            Dim vehicleUUID As String = dt.Rows(0)("vehicle_uuid").ToString()
            If String.IsNullOrWhiteSpace(vehicleUUID) Then
                MsgBox("Vehicle UUID is missing.", MsgBoxStyle.Exclamation)
                Exit Sub
            End If

            ' --- Generate the QR Code ---
            Dim QR_Generator As New MessagingToolkit.QRCode.Codec.QRCodeEncoder With {
                .QRCodeVersion = 3,
                .QRCodeScale = 6,
                .QRCodeErrorCorrect = MessagingToolkit.QRCode.Codec.QRCodeEncoder.ERROR_CORRECTION.M
            }

            Dim qrBmp As Bitmap = QR_Generator.Encode(vehicleUUID)

            ' --- Add white border for better readability ---
            Dim borderSize As Integer = 10
            Dim borderedBmp As New Bitmap(qrBmp.Width + borderSize * 2, qrBmp.Height + borderSize * 2)
            Using g As Graphics = Graphics.FromImage(borderedBmp)
                g.Clear(Color.White)
                g.DrawImage(qrBmp, New Rectangle(borderSize, borderSize, qrBmp.Width, qrBmp.Height))
            End Using

            ' --- Show QR in frmQR ---
            frmQR.lblTitle.Text = dt.Rows(0)("model").ToString()
            frmQR.picQR.Image = borderedBmp
            frmQR.Show()
            frmQR.BringToFront()

        Catch ex As Exception
            MessageBox.Show("Error generating QR: " & ex.Message, "QR Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub






    Private Sub DashboardBtn_Click(ByVal sender As Object, ByVal e As EventArgs) Handles DashboardBtn.Click
        Main.Enabled = False
        FrmCarsCRUD.lblTopBarIndicator.Text = "Vehicle Details > Add Vehicle"
        FrmCarsCRUD.Show()
        FrmCarsCRUD.BringToFront()
        FrmCarsCRUD.btnAdd.Top = 532
        FrmCarsCRUD.btnAdd.Visible = True
        FrmCarsCRUD.btnUpdate.Visible = False
    End Sub

    Private Sub txtSearch_TextChanged(ByVal sender As Object, ByVal e As EventArgs) Handles txtSearch.TextChanged
        If vehiclesTable Is Nothing Then Exit Sub

        Dim dv As New DataView(vehiclesTable)
        dv.RowFilter = String.Format("[Model] LIKE '%{0}%' OR [Plate No] LIKE '%{0}%' OR [Status] LIKE '%{0}%' OR [Fuel Type] LIKE '%{0}%' OR [Vehicle Type] LIKE '%{0}%'", txtSearch.Text.Replace("'", "''"))
        dgvVehicles.DataSource = dv
    End Sub

    Private Sub btnUpdate_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnUpdate.Click
        Try
            If String.IsNullOrWhiteSpace(lblID.Text) Then
                MsgBox("Vehicle ID missing.", MsgBoxStyle.Exclamation)
                Exit Sub
            End If

            If String.IsNullOrWhiteSpace(txtModel.Text) OrElse
               String.IsNullOrWhiteSpace(txtPlate.Text) OrElse
               String.IsNullOrWhiteSpace(txtRatePerDay.Text) OrElse
               cmbStatus.SelectedItem Is Nothing Then
                MsgBox("Please fill all required fields.", MsgBoxStyle.Exclamation)
                Exit Sub
            End If

            Dim carId As Integer = CInt(lblID.Text.Replace("ID: ", "").Trim())
            Dim model As String = txtModel.Text
            Dim plate As String = txtPlate.Text
            Dim status As String = cmbStatus.SelectedItem.ToString()
            Dim ratePerDay As Decimal
            If Not Decimal.TryParse(txtRatePerDay.Text, ratePerDay) Then
                MsgBox("Invalid rate per day.", MsgBoxStyle.Exclamation)
                Exit Sub
            End If
            Dim updatedAt As String = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")

            Dim qrEncoder As New MessagingToolkit.QRCode.Codec.QRCodeEncoder With {
                .QRCodeVersion = 10,
                .QRCodeScale = 5,
                .QRCodeErrorCorrect = MessagingToolkit.QRCode.Codec.QRCodeEncoder.ERROR_CORRECTION.M
            }

            Dim qrContent As String = plate & ", " & model & ", " & ratePerDay & ", " & status
            Dim qrImage As Image = qrEncoder.Encode(qrContent)

            Dim qrBytes() As Byte
            Using ms As New MemoryStream()
                qrImage.Save(ms, Imaging.ImageFormat.Png)
                qrBytes = ms.ToArray()
            End Using

            Using con As New SqlConnection(connString)
                Dim sql As String = "UPDATE Cars SET model=@model, plate_no=@plate, status=@status, rate_per_day=@ratePerDay, updated_at=@updatedAt WHERE car_id=@carId"
                Using cmd As New SqlCommand(sql, con)
                    cmd.Parameters.AddWithValue("@model", model)
                    cmd.Parameters.AddWithValue("@plate", plate)
                    cmd.Parameters.AddWithValue("@status", status)
                    cmd.Parameters.AddWithValue("@ratePerDay", ratePerDay)
                    cmd.Parameters.AddWithValue("@qrCode", qrBytes)
                    cmd.Parameters.AddWithValue("@updatedAt", updatedAt)
                    cmd.Parameters.AddWithValue("@carId", carId)
                    con.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            ' --- Log the update ---
            InsertSystemLog(String.Format("Updated Vehicle: ID={0}, Model={1}, Plate={2}, Status={3}, Rate={4}", carId, model, plate, status, ratePerDay), "Vehicle Update")

            Utilities.SaveQR(qrImage)
            MsgBox("Vehicle updated successfully with QR code.", MsgBoxStyle.Information)
            viewData()

        Catch ex As Exception
            MsgBox("Error updating vehicle: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub FrmVehicles_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.VisibleChanged
        viewData()
    End Sub

End Class
