Imports System.IO
Imports System.Data.SqlClient
Imports Guna.UI2.WinForms

Public Class FrmCarsCRUD
    Public QR_Generator As New MessagingToolkit.QRCode.Codec.QRCodeEncoder With {
        .QRCodeVersion = 3,
        .QRCodeScale = 6,
        .QRCodeErrorCorrect = MessagingToolkit.QRCode.Codec.QRCodeEncoder.ERROR_CORRECTION.M
    }

    Public Sub SyncDateTime(ByVal currentTime As DateTime)
        dtpDateUpdatedAt.Value = currentTime.Date
        dtpTimeUpdatedAt.Value = currentTime
    End Sub

    Public sqlDateTime As String

    ' --- Cars Generate QR Code --- 
    Function GenerateQRCode() As Boolean
        Try
            ' Validate that txtID has a value
            If String.IsNullOrWhiteSpace(txtID.Text) Then
                ImgQR.Image = Nothing
                Return False
            End If

            Dim vehicleUUID As String = Nothing

            ' --- Get vehicle UUID from database ---
            Using conn As New SqlConnection(connString)
                conn.Open()
                Dim sql As String = "SELECT vehicle_uuid FROM Cars WHERE car_id = @CarID"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@CarID", txtID.Text.Trim())
                    Dim result As Object = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso Not Convert.IsDBNull(result) Then
                        vehicleUUID = result.ToString()
                    Else
                        MsgBox("No UUID found for this vehicle.", MsgBoxStyle.Exclamation, "Cannot Generate QR")
                        ImgQR.Image = Nothing
                        Return False
                    End If
                End Using
            End Using
            ' --- Generate QR code using vehicle UUID ---
            Dim qrBmp As Bitmap = QR_Generator.Encode(vehicleUUID)

            ' --- Add white border for better readability ---
            Dim borderSize As Integer = 10
            Dim borderedBmp As New Bitmap(qrBmp.Width + borderSize * 2, qrBmp.Height + borderSize * 2)
            Using g As Graphics = Graphics.FromImage(borderedBmp)
                g.Clear(Color.White)
                g.DrawImage(qrBmp, New Rectangle(borderSize, borderSize, qrBmp.Width, qrBmp.Height))
            End Using

            ImgQR.Image = borderedBmp
            Return True

        Catch ex As Exception
            MsgBox("Error generating QR code: " & ex.Message, MsgBoxStyle.Critical)
            ImgQR.Image = Nothing
            Return False
        End Try
    End Function


    Function OldGenerateQRCode() As Boolean
        Try
            ' --- Validate required fields ---
            Dim missingFields As New List(Of String)

            If String.IsNullOrWhiteSpace(txtPlate.Text) Then missingFields.Add("Plate Number")
            If String.IsNullOrWhiteSpace(txtModel.Text) Then missingFields.Add("Model")
            If String.IsNullOrWhiteSpace(txtYear.Text) Then missingFields.Add("Year")
            If cmbTransmission.SelectedIndex = -1 Then missingFields.Add("Transmission")
            If String.IsNullOrWhiteSpace(txtFuelType.Text) Then missingFields.Add("Fuel Type")
            If cmbVehicleType.SelectedIndex = -1 Then missingFields.Add("Vehicle Type")
            If String.IsNullOrWhiteSpace(txtRatePerDay.Text) Then missingFields.Add("Rate per Day")
            If cmbStatus.SelectedIndex = -1 Then missingFields.Add("Status")

            If missingFields.Count > 0 Then
                ImgQR.Image = Nothing
                'MsgBox("Please fill in the following required field(s):" & vbCrLf & _
                '       "- " & String.Join(vbCrLf & "- ", missingFields.ToArray()), _
                '       MsgBoxStyle.Exclamation, "Incomplete Vehicle Information")
                Return False
            End If


            Dim rateValue As Decimal
            If Not Decimal.TryParse(txtRatePerDay.Text, rateValue) OrElse rateValue < 0 Then
                MsgBox("Please enter a valid Rate per Day (numbers only, up to 2 decimals).", MsgBoxStyle.Exclamation)
                Return False
            End If

            ' QR content
            Dim qrContent As String = txtPlate.Text & ", " &
                                      txtModel.Text & ", " &
                                      txtYear.Text & ", " &
                                      cmbTransmission.SelectedItem.ToString() & ", " &
                                      txtFuelType.Text & ", " &
                                      cmbVehicleType.SelectedItem.ToString() & ", " &
                                      txtRatePerDay.Text & ", " &
                                      cmbStatus.SelectedItem.ToString()

            ' Generate QR
            ImgQR.Image = QR_Generator.Encode(qrContent)
            Return True

        Catch ex As Exception
            MsgBox("Error generating QR code: " & ex.Message, MsgBoxStyle.Critical)
            Return False
        End Try
    End Function


    ' --- Clear Form ---
    Private Sub btnClear_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnClear.Click
        txtID.Text = ""
        txtPlate.Text = ""
        txtModel.Text = ""
        txtYear.Text = ""
        cmbTransmission.SelectedIndex = -1
        txtFuelType.Text = ""
        cmbVehicleType.SelectedIndex = -1
        txtRatePerDay.Text = ""
        cmbStatus.SelectedIndex = -1
        ImgQR.Image = Nothing
    End Sub

    ' --- Add Car ---
    Private Sub btnAdd_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAdd.Click
        ' --- Validate required fields ---
        Dim missingFields As New List(Of String)

        If String.IsNullOrWhiteSpace(txtPlate.Text) Then missingFields.Add("Plate Number")
        If String.IsNullOrWhiteSpace(txtModel.Text) Then missingFields.Add("Model")
        If String.IsNullOrWhiteSpace(txtYear.Text) Then missingFields.Add("Year")
        If cmbTransmission.SelectedIndex = -1 Then missingFields.Add("Transmission")
        If String.IsNullOrWhiteSpace(txtFuelType.Text) Then missingFields.Add("Fuel Type")
        If cmbVehicleType.SelectedIndex = -1 Then missingFields.Add("Vehicle Type")
        If String.IsNullOrWhiteSpace(txtRatePerDay.Text) Then missingFields.Add("Rate per Day")
        If cmbStatus.SelectedIndex = -1 Then missingFields.Add("Status")

        If missingFields.Count > 0 Then
            ImgQR.Image = Nothing
            MsgBox("Please fill in the following required field(s):" & vbCrLf &
                   "- " & String.Join(vbCrLf & "- ", missingFields.ToArray()),
                   MsgBoxStyle.Exclamation, "Incomplete Vehicle Information")
            Exit Sub
        End If

        Try
            ' Validate numeric fields
            Dim ratePerDay As Decimal
            Dim year As Integer

            If Not Decimal.TryParse(txtRatePerDay.Text.Trim(), ratePerDay) Then
                MsgBox("Please enter a valid Rate Per Day.", MsgBoxStyle.Exclamation)
                txtRatePerDay.Focus()
                Exit Sub
            End If

            If Not Integer.TryParse(txtYear.Text.Trim(), year) Then
                MsgBox("Please enter a valid Year.", MsgBoxStyle.Exclamation)
                txtYear.Focus()
                Exit Sub
            End If

            ' --- Convert Vehicle Image to Bytes ---
            Dim imageBytes() As Byte = Nothing

            If ImgVehicle.Image IsNot Nothing Then
                ' If current image is NOT the default "no_image"
                If Not ImgVehicle.Image.Equals(My.Resources.no_image) Then
                    Dim compressedImg As Image = CompressImage(ImgVehicle.Image, 256)
                    Using ms As New MemoryStream()
                        compressedImg.Save(ms, Imaging.ImageFormat.Jpeg)
                        imageBytes = ms.ToArray()
                    End Using
                Else
                    ' Treat default placeholder as NULL
                    ImgVehicle.Image = Nothing
                    imageBytes = Nothing
                End If
            Else
                ImgVehicle.Image = Nothing
                imageBytes = Nothing
            End If

            ' --- Get other values ---
            Dim categoryId As Integer = 1
            sqlDateTime = Main.manilaTime.ToString("yyyy-MM-dd HH:mm:ss")

            ' --- Insert Car ---
            If Utilities.InsertCar(txtPlate.Text.Trim(), txtModel.Text.Trim(), categoryId,
                                   ratePerDay, year, cmbStatus.SelectedItem.ToString(),
                                   cmbVehicleType.SelectedItem.ToString(),
                                   cmbTransmission.SelectedItem.ToString(),
                                   txtFuelType.Text.Trim(), imageBytes, sqlDateTime) Then

                Utilities.SaveQR(ImgQR.Image)
                InsertSystemLog(String.Format("Added Vehicle: Plate={0}, Model={1}, Year={2}, Status={3}",
                    txtPlate.Text.Trim(), txtModel.Text.Trim(), txtYear.Text.Trim(), cmbStatus.SelectedItem.ToString()), "Vehicle")
                btnClear.PerformClick()
                FrmVehicles.viewData()
                Me.Hide()
                Main.Enabled = True
                Main.BringToFront()
            End If

        Catch ex As Exception
            MsgBox("Error adding car: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub


    ' --- Update Car ---
    Private Sub btnUpdate_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnUpdate.Click
        ' --- Validate required fields ---
        Dim missingFields As New List(Of String)

        If String.IsNullOrWhiteSpace(txtPlate.Text) Then missingFields.Add("Plate Number")
        If String.IsNullOrWhiteSpace(txtModel.Text) Then missingFields.Add("Model")
        If String.IsNullOrWhiteSpace(txtYear.Text) Then missingFields.Add("Year")
        If cmbTransmission.SelectedIndex = -1 Then missingFields.Add("Transmission")
        If String.IsNullOrWhiteSpace(txtFuelType.Text) Then missingFields.Add("Fuel Type")
        If cmbVehicleType.SelectedIndex = -1 Then missingFields.Add("Vehicle Type")
        If String.IsNullOrWhiteSpace(txtRatePerDay.Text) Then missingFields.Add("Rate per Day")
        If cmbStatus.SelectedIndex = -1 Then missingFields.Add("Status")

        If missingFields.Count > 0 Then
            ImgQR.Image = Nothing
            MsgBox("Please fill in the following required field(s):" & vbCrLf &
                   "- " & String.Join(vbCrLf & "- ", missingFields.ToArray()),
                   MsgBoxStyle.Exclamation, "Incomplete Vehicle Information")
            Exit Sub
        End If

        If Not GenerateQRCode() Then Exit Sub

        Try
            If String.IsNullOrWhiteSpace(txtID.Text) Then
                MsgBox("Car ID is missing.")
                Exit Sub
            End If

            Dim ratePerDay As Decimal
            Dim year As Integer

            If Not Decimal.TryParse(txtRatePerDay.Text.Trim(), ratePerDay) Then
                MsgBox("Please enter a valid Rate Per Day.", MsgBoxStyle.Exclamation)
                txtRatePerDay.Focus()
                Exit Sub
            End If

            If Not Integer.TryParse(txtYear.Text.Trim(), year) Then
                MsgBox("Please enter a valid Year.", MsgBoxStyle.Exclamation)
                txtYear.Focus()
                Exit Sub
            End If

           Dim imageBytes As Byte() = Nothing

            If ImgVehicle.Image IsNot Nothing AndAlso Not IsSameImage(ImgVehicle.Image, My.Resources.no_image) Then
                ' Compress and convert
                Dim compressedImg As Image = CompressImage(ImgVehicle.Image, 256)
                Using ms As New MemoryStream()
                    compressedImg.Save(ms, Imaging.ImageFormat.Jpeg)
                    imageBytes = ms.ToArray()
                End Using
            Else
                ' Treat default placeholder as NULL
                imageBytes = Nothing
            End If


            ' --- Get other values ---
            Dim carId As Integer = Convert.ToInt32(txtID.Text.Trim())
            Dim categoryId As Integer = 1
            sqlDateTime = Main.manilaTime.ToString("yyyy-MM-dd HH:mm:ss")

            ' --- Update Car ---
            If Utilities.UpdateCar(carId, txtPlate.Text.Trim(), txtModel.Text.Trim(), categoryId,
                                   ratePerDay, year, cmbStatus.SelectedItem.ToString(),
                                   cmbVehicleType.SelectedItem.ToString(),
                                   cmbTransmission.SelectedItem.ToString(),
                                   txtFuelType.Text.Trim(), imageBytes, sqlDateTime) Then

                'Utilities.SaveQR(ImgQR.Image)
                InsertSystemLog(String.Format("Updated Vehicle: ID={0}, Plate={1}, Model={2}, Year={3}, Status={4}",
                    txtID.Text.Trim(), txtPlate.Text.Trim(), txtModel.Text.Trim(), txtYear.Text.Trim(), cmbStatus.SelectedItem.ToString()), "Vehicle")
                btnClear.PerformClick()
                FrmVehicles.viewData()
                Me.Hide()
                Main.Enabled = True
                Main.BringToFront()
            End If

        Catch ex As Exception
            MsgBox("Error updating car: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub


    ' --- Delete Car ---
    Private Sub btnDelete_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnDelete.Click
        Try
            If String.IsNullOrWhiteSpace(txtID.Text) Then
                MsgBox("Car ID is missing.", MsgBoxStyle.Exclamation)
                Exit Sub
            End If

            Dim carId As Integer
            If Not Integer.TryParse(txtID.Text.Trim(), carId) Then
                MsgBox("Invalid Car ID.", MsgBoxStyle.Exclamation)
                Exit Sub
            End If

            ' --- Check car status ---
            Using conn As New SqlConnection(Utilities.connString)
                conn.Open()
                Using cmd As New SqlCommand("SELECT status FROM Cars WHERE car_id=@car_id", conn)
                    cmd.Parameters.Add("@car_id", SqlDbType.Int).Value = carId
                    Dim statusObj = cmd.ExecuteScalar()
                    If statusObj Is Nothing Then
                        MsgBox("Car not found.", MsgBoxStyle.Exclamation)
                        Exit Sub
                    End If
                    Dim status As String = statusObj.ToString().Trim().ToLower()
                    If status = "rented" Then
                        MsgBox("Cannot delete this vehicle because it is currently rented.", MsgBoxStyle.Exclamation)
                        Exit Sub
                    ElseIf status = "maintenance" Then
                        MsgBox("Cannot delete this vehicle because it is under maintenance.", MsgBoxStyle.Exclamation)
                        Exit Sub
                    End If
                End Using
            End Using

            ' --- Confirm deletion ---
            If MsgBox("Are you sure you want to delete this car?", MsgBoxStyle.YesNo Or MsgBoxStyle.Question, "Confirm Delete") <> MsgBoxResult.Yes Then Exit Sub

            Dim deletedData As String = ""

            Using conn As New SqlConnection(Utilities.connString)
                conn.Open()

                ' --- Fetch full car record ---
                Using cmd As New SqlCommand("SELECT * FROM Cars WHERE car_id=@car_id", conn)
                    cmd.Parameters.Add("@car_id", SqlDbType.Int).Value = carId
                    Using reader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Dim sb As New System.Text.StringBuilder()
                            sb.Append("{")
                            For i As Integer = 0 To reader.FieldCount - 1
                                Dim colName As String = reader.GetName(i)
                                Dim value As String

                                Select Case colName.ToLower()
                                    Case "vehicle_image", "customer_image", "front_id", "back_id"
                                        If reader.IsDBNull(i) Then
                                            value = "null"
                                        Else
                                            Dim bytes() As Byte = CType(reader(i), Byte())
                                            value = "0x" & BitConverter.ToString(bytes).Replace("-", "")
                                        End If
                                    Case "created_at", "updated_at"
                                        Dim dt As DateTime
                                        If DateTime.TryParse(reader(i).ToString(), dt) Then
                                            value = dt.ToString("yyyy-MM-dd HH:mm:ss.fff")
                                        Else
                                            value = reader(i).ToString()
                                        End If
                                    Case Else
                                        value = reader(i).ToString().Replace("""", "'")
                                End Select

                                sb.AppendFormat("""{0}"": {1}", colName, If(value Is Nothing, "null", If(value = "null", "null", """" & value & """")))
                                If i < reader.FieldCount - 1 Then sb.Append(", ")
                            Next
                            sb.Append("}")
                            deletedData = sb.ToString()
                        Else
                            MsgBox("Car not found.", MsgBoxStyle.Exclamation)
                            Exit Sub
                        End If
                    End Using
                End Using

                Utilities.InsertSystemLog(String.Format("Deleted Vehicle: ID={0}, Plate={1}, Model={2}, Year={3}", carId, txtPlate.Text.Trim(), txtModel.Text.Trim(), txtYear.Text.Trim()), "Vehicle")
                MsgBox("Car moved to recycle bin successfully.", MsgBoxStyle.Information)
                NotificationCardManager.ShowNotification(Me, "Vehicle Deleted!", "Deleted Vehicle: " & txtModel.Text.Trim() & " (" & txtYear.Text.Trim() & ") By " & Main.lblEmail.Text.Trim(), , , My.Resources.car, Main.manilaTime, "private", , )


                ' --- Insert into RecycleBin ---
                Using cmd As New SqlCommand("INSERT INTO RecycleBin (TableName, RecordID, DeletedData, DeletedBy, DeletedOn) VALUES (@TableName, @RecordID, @DeletedData, @DeletedBy, @DeletedOn)", conn)
                    cmd.Parameters.Add("@TableName", SqlDbType.NVarChar, 50).Value = "Cars"
                    cmd.Parameters.Add("@RecordID", SqlDbType.Int).Value = carId
                    cmd.Parameters.Add("@DeletedData", SqlDbType.NVarChar).Value = deletedData
                    cmd.Parameters.Add("@DeletedBy", SqlDbType.NVarChar, 100).Value = Main.lblEmail.Text.Trim()
                    cmd.Parameters.Add("@DeletedOn", SqlDbType.DateTime).Value = Main.manilaTime
                    cmd.ExecuteNonQuery()
                End Using

                ' --- Delete from Cars ---
                Using cmd As New SqlCommand("DELETE FROM Cars WHERE car_id=@car_id", conn)
                    cmd.Parameters.Add("@car_id", SqlDbType.Int).Value = carId
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            btnClear.PerformClick()
            FrmVehicles.viewData()
            Me.Hide()
            Main.Enabled = True
            Main.BringToFront()
            FrmVehicles.clear()
        Catch ex As Exception
            MsgBox("Error deleting car: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub








    ' --- Close / Drag ---
    Private Sub Guna2ControlBox2_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Guna2ControlBox2.Click
        Main.Enabled = True
        Main.BringToFront()
    End Sub

    Private isDragging As Boolean = False
    Private offset As Point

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

    Private Sub FrmCarsCRUD_FormClosed(ByVal sender As Object, ByVal e As FormClosedEventArgs) Handles MyBase.FormClosed
        Main.Enabled = True
        Main.BringToFront()
    End Sub

    Private Sub btnUpdate_VisibleChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.VisibleChanged
        dtpDateUpdatedAt.Value = Main.manilaTime
        dtpTimeUpdatedAt.Value = Main.manilaTime
    End Sub

    Private Sub FrmCarsCRUD_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ApplyRoundedCornersWithOutline(Me)

        Try
            Dim displayDate As String = Main.lblDateAndTimeFull.Text.Trim()
            Dim parsedDate As DateTime = DateTime.ParseExact(displayDate, "MMMM dd, yyyy - hh:mm:ss tt", Globalization.CultureInfo.InvariantCulture)
            sqlDateTime = parsedDate.ToString("yyyy-MM-dd HH:mm:ss")
        Catch ex As Exception
            ' Fallback to current Manila time if label text is invalid
            sqlDateTime = Main.manilaTime.ToString("yyyy-MM-dd HH:mm:ss")
        End Try
    End Sub

    Private Sub txtRatePerDay_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtRatePerDay.TextChanged
        Dim txt As Guna.UI2.WinForms.Guna2TextBox = CType(sender, Guna.UI2.WinForms.Guna2TextBox)
        Dim input As String = txt.Text
        Dim cleaned As String = ""
        Dim dotFound As Boolean = False
        Dim decimals As Integer = 0

        For Each ch As Char In input
            If Char.IsDigit(ch) Then
                If dotFound Then
                    decimals += 1
                    If decimals > 2 Then Exit For ' only 2 decimal digits allowed
                End If
                cleaned &= ch
            ElseIf ch = "."c AndAlso Not dotFound Then
                cleaned &= ch
                dotFound = True
            End If
        Next

        If input <> cleaned Then
            Dim pos As Integer = txt.SelectionStart - 1
            txt.Text = cleaned
            txt.SelectionStart = Math.Max(0, pos + 1)
        End If

    End Sub


    Private Sub txtYear_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtYear.TextChanged
        Dim txt As Guna.UI2.WinForms.Guna2TextBox = CType(sender, Guna.UI2.WinForms.Guna2TextBox)
        Dim cleaned As String = New String(txt.Text.Where(Function(c) Char.IsDigit(c)).ToArray())

        If txt.Text <> cleaned Then
            Dim pos As Integer = txt.SelectionStart - 1
            txt.Text = cleaned
            txt.SelectionStart = Math.Max(0, pos + 1)
        End If

    End Sub
    ' --- Upload Vehicle Image ---
    Private Sub ImgVehicle_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ImgVehicle.Click
        Try
            Using ofd As New OpenFileDialog()
                ofd.Title = "Select Vehicle Image"
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"
                ofd.Multiselect = False

                If ofd.ShowDialog() = DialogResult.OK Then
                    Dim filePath As String = ofd.FileName
                    Dim fileInfo As New IO.FileInfo(filePath)

                    ' Limit file size to 100 MB
                    If fileInfo.Length > 100 * 1024 * 1024 Then
                        MsgBox("File size must not exceed 100 MB.", MsgBoxStyle.Exclamation)
                        Exit Sub
                    End If

                    ' --- Load image safely without file lock ---
                    Dim originalImage As Image
                    Using fs As New FileStream(filePath, FileMode.Open, FileAccess.Read)
                        originalImage = Image.FromStream(fs)
                    End Using

                    ' --- Compress image to ~256 KB ---
                    Dim compressedImage As Image = CompressImage(originalImage, 256)
                    ImgVehicle.Image = compressedImage
                End If
            End Using

        Catch ex As Exception
            MsgBox("Error uploading image: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub


    Private Sub Guna2Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Guna2Button1.Click
        ' Confirm before removing image
        Dim result As DialogResult = MessageBox.Show("Remove the current vehicle image?", "Confirm Remove", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            ImgVehicle.Image = My.Resources.no_image
        End If
    End Sub
End Class
