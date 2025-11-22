Imports System.Data.SqlClient

Public Class FrmReturnCarCancel

    Sub viewdata()
        Try
            Dim query As String =
                "SELECT r.rental_id, r.rental_uuid, r.customer_id, r.car_id, r.rent_start, r.rent_end, r.driver_type, " &
                "CASE WHEN DATEDIFF(DAY, r.rent_start, r.rent_end) < 1 THEN 1 ELSE DATEDIFF(DAY, r.rent_start, r.rent_end) END AS total_days, " &
                "c.rate_per_day, " &
                "(CASE WHEN DATEDIFF(DAY, r.rent_start, r.rent_end) < 1 THEN 1 ELSE DATEDIFF(DAY, r.rent_start, r.rent_end) END * c.rate_per_day) AS total_cost, " &
                "c.plate_no, c.model, c.year, c.transmission, c.vehicle_type, c.created_at AS vehicle_date_added, c.vehicle_image, " &
                "cus.first_name + ' ' + cus.last_name AS full_name, cus.email, cus.phone, cus.license_no, cus.date_of_birth, cus.gender, cus.nationality, cus.created_at AS joined, cus.customer_image " &
                "FROM Rentals r " &
                "INNER JOIN Cars c ON r.car_id = c.car_id " &
                "INNER JOIN Customers cus ON r.customer_id = cus.customer_id"

            Dim dt As New DataTable()
            Using conn As New SqlConnection(connString)
                Using cmd As New SqlCommand(query, conn)
                    Using adapter As New SqlDataAdapter(cmd)
                        adapter.Fill(dt)
                    End Using
                End Using
            End Using

            dgvRentals.DataSource = dt

            ' Hide all columns first
            For Each col As DataGridViewColumn In dgvRentals.Columns
                col.Visible = False
            Next

            ' Show only relevant columns
            With dgvRentals
                .Columns("rental_id").Visible = True
                .Columns("rental_id").HeaderText = "Rental ID"

                .Columns("customer_id").Visible = True
                .Columns("customer_id").HeaderText = "Customer ID"

                .Columns("car_id").Visible = True
                .Columns("car_id").HeaderText = "Car ID"

                .Columns("rent_start").Visible = True
                .Columns("rent_start").HeaderText = "Start Date"

                .Columns("rent_end").Visible = True
                .Columns("rent_end").HeaderText = "End Date"

                .Columns("total_days").Visible = True
                .Columns("total_days").HeaderText = "Total Days"

                .Columns("rate_per_day").Visible = True
                .Columns("rate_per_day").HeaderText = "Rate/Day"

                .Columns("total_cost").Visible = True
                .Columns("total_cost").HeaderText = "Total Cost"
                .Columns("total_cost").DefaultCellStyle.Format = "N2"

                ' rental_uuid exists but hidden
                If .Columns.Contains("rental_uuid") Then
                    .Columns("rental_uuid").Visible = False
                End If
            End With

            dgvRentals.AutoResizeColumns()

        Catch ex As Exception
            MsgBox("Error loading rentals: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub





    Private Sub dgvRentals_CellClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvRentals.CellClick
        Try
            If e.RowIndex < 0 Then Return
            Dim row As DataGridViewRow = dgvRentals.Rows(e.RowIndex)

            ' --- IDs ---
            lblVehicleID.Text = "ID: " & row.Cells("car_id").Value.ToString()
            lblCustomerID.Text = "ID: " & row.Cells("customer_id").Value.ToString()

            ' --- Vehicle info ---
            lblPlate.Text = row.Cells("plate_no").Value.ToString()
            lblModel.Text = row.Cells("model").Value.ToString()
            lblYear.Text = row.Cells("year").Value.ToString()
            lblRate.Text = Convert.ToDecimal(row.Cells("rate_per_day").Value).ToString("N2")
            lblTransmission.Text = row.Cells("transmission").Value.ToString()
            lblVehicleType.Text = row.Cells("vehicle_type").Value.ToString()
            lblVehicleDateAdded.Text = Convert.ToDateTime(row.Cells("vehicle_date_added").Value).ToString("MMMM dd, yyyy")

            ' --- Customer info ---
            lblFullName.Text = row.Cells("full_name").Value.ToString()
            lblEmail.Text = row.Cells("email").Value.ToString()
            lblContact.Text = row.Cells("phone").Value.ToString()
            lblLicense.Text = row.Cells("license_no").Value.ToString()
            lblDate.Text = Convert.ToDateTime(row.Cells("date_of_birth").Value).ToString("MMMM dd, yyyy")
            lblGender.Text = row.Cells("gender").Value.ToString()
            lblNationality.Text = row.Cells("nationality").Value.ToString()
            lblDriver.Text = row.Cells("driver_type").Value.ToString()
            lblJoined.Text = Convert.ToDateTime(row.Cells("joined").Value).ToString("MMMM dd, yyyy")

            '' --- Vehicle image ---
            If row.Cells("vehicle_image").Value Is Nothing OrElse IsDBNull(row.Cells("vehicle_image").Value) Then
                ImgVehicle.Image = My.Resources.no_image
            Else
                Dim imgData() As Byte = CType(row.Cells("vehicle_image").Value, Byte())
                Using ms As New IO.MemoryStream(imgData)
                    ImgVehicle.Image = Image.FromStream(ms)
                End Using
            End If

            ' --- Customer image ---
            If row.Cells("customer_image").Value Is Nothing OrElse IsDBNull(row.Cells("customer_image").Value) Then
                ImgCustomer.Image = My.Resources.no_image
            Else
                Dim custImgData() As Byte = CType(row.Cells("customer_image").Value, Byte())
                Using ms As New IO.MemoryStream(custImgData)
                    ImgCustomer.Image = Image.FromStream(ms)
                End Using
            End If


        Catch ex As Exception
            MsgBox("Error selecting rental: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub



    ' --- Delete selected rental ---
    Private Sub btnDeleteRent_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDeleteRent.Click
        Try
            If dgvRentals.SelectedRows.Count = 0 Then
                MsgBox("Please select a rental to delete.", MsgBoxStyle.Exclamation)
                Return
            End If

            Dim row As DataGridViewRow = dgvRentals.SelectedRows(0)
            Dim rentalID As Integer = Convert.ToInt32(row.Cells("rental_id").Value)
            Dim carId As Integer = CInt(row.Cells("car_id").Value)

            ' Confirmation
            If MsgBox("Are you sure you want to delete this rental?", MsgBoxStyle.YesNo Or MsgBoxStyle.Question) = MsgBoxResult.No Then Return

            Dim deletedData As String = ""

            Using conn As New SqlConnection(connString)
                conn.Open()

                ' --- 1. Fetch rental record ---
                Using cmd As New SqlCommand("SELECT * FROM Rentals WHERE rental_id=@RentalID", conn)
                    cmd.Parameters.AddWithValue("@RentalID", rentalID)
                    Using reader = cmd.ExecuteReader()
                        If reader.Read() Then
                            deletedData = "{"
                            For i As Integer = 0 To reader.FieldCount - 1
                                Dim colName As String = reader.GetName(i)
                                Dim value As String = ""

                                Select Case colName.ToLower()
                                    Case "rent_start", "rent_end", "created_at", "updated_at"
                                        Dim dt As DateTime
                                        If DateTime.TryParse(reader(i).ToString(), dt) Then
                                            value = dt.ToString("yyyy-MM-dd HH:mm:ss.fff")
                                        Else
                                            value = reader(i).ToString()
                                        End If
                                    Case Else
                                        value = reader(i).ToString().Replace("""", "'")
                                End Select

                                deletedData &= """" & colName & """: """ & value & """"
                                If i < reader.FieldCount - 1 Then deletedData &= ", "
                            Next
                            deletedData &= "}"
                        End If
                    End Using
                End Using

                ' --- 2. Insert into RecycleBin ---
                Using cmd As New SqlCommand("INSERT INTO RecycleBin (TableName, RecordID, DeletedData, DeletedBy, DeletedOn) VALUES (@TableName, @RecordID, @DeletedData, @DeletedBy, @DeletedOn)", conn)
                    cmd.Parameters.AddWithValue("@TableName", "Rentals")
                    cmd.Parameters.AddWithValue("@RecordID", rentalID.ToString())
                    cmd.Parameters.AddWithValue("@DeletedData", deletedData)
                    cmd.Parameters.AddWithValue("@DeletedBy", Main.lblEmail.Text.Trim())
                    cmd.Parameters.AddWithValue("@DeletedOn", Main.manilaTime.ToString("yyyy-MM-dd HH:mm:ss"))
                    cmd.ExecuteNonQuery()
                End Using

                ' --- 3. Delete rental ---
                Using cmd As New SqlCommand("DELETE FROM Rentals WHERE rental_id=@RentalID", conn)
                    cmd.Parameters.AddWithValue("@RentalID", rentalID)
                    cmd.ExecuteNonQuery()
                End Using

                ' --- 3a. Update vehicle status ---
                Using cmd As New SqlCommand("UPDATE Cars SET status = CASE WHEN EXISTS (SELECT 1 FROM Rentals WHERE car_id=@carId) THEN 'Rented' ELSE 'Available' END WHERE car_id=@carId", conn)
                    cmd.Parameters.AddWithValue("@carId", carId)
                    cmd.ExecuteNonQuery()
                End Using

            End Using

            MsgBox("Rental deleted and vehicle status updated successfully.", MsgBoxStyle.Information)
            viewdata() ' Refresh rental table

        Catch ex As Exception
            MsgBox("Error deleting rental: " & ex.Message, MsgBoxStyle.Critical)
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

    Private Sub Guna2ControlBox2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Guna2ControlBox2.Click
        Main.Enabled = True
        Main.BringToFront()
    End Sub

    Private Sub FrmReturnCarCancel_FormClosed(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed
        Main.Enabled = True
        Main.BringToFront()
    End Sub

    Private Sub FrmReturnCarCancel_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        viewdata()
    End Sub

    Private Sub FrmReturnCarCancel_VisibleChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.VisibleChanged
        viewdata()
    End Sub

    Private Sub btnRefresh_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRefresh.Click
        ApplyRoundedCornersWithOutline(Me)
        viewdata()
    End Sub

    Private Sub btnSelect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSelect.Click
        If dgvRentals.CurrentRow IsNot Nothing Then
            ' Get rental_uuid from the selected row
            Dim rentalUUID As String = dgvRentals.CurrentRow.Cells("rental_uuid").Value.ToString()

            ' Pass it to FrmReturnCar
            FrmReturnCar.txtCustomerUUID.Text = rentalUUID

        End If

        Me.Hide()
        Main.Enabled = True
        Main.BringToFront()
        FrmReturnCar.btnShowTable.Enabled = False
    End Sub

End Class
