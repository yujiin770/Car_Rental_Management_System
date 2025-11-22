Imports System.Data.SqlClient
Imports System.IO
Public Class FrmCustomerCRUD
    Public QR_Generator As New MessagingToolkit.QRCode.Codec.QRCodeEncoder With {
        .QRCodeVersion = 3,
        .QRCodeScale = 6,
        .QRCodeErrorCorrect = MessagingToolkit.QRCode.Codec.QRCodeEncoder.ERROR_CORRECTION.M
    }
    'QRCodeVersion = size of the QR code grid which means the size is 57 × 57 and which is also equivalent to ~330 chars
    'QRCodeScale = Quality of the QR Code

    Public Sub SyncDateTime(ByVal currentTime As DateTime)
        dtpDateUpdatedAt.Value = currentTime.Date
        dtpTimeUpdatedAt.Value = currentTime
    End Sub


    Private Sub btnClear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Clear()
    End Sub

    ' --- Customer Generate QR Code by getting Customer ID --- 
    Function GenerateQRCode() As Boolean
        Try
            ' Validate that txtID has a value
            'If String.IsNullOrWhiteSpace(txtID.Text) Then
            '    ImgQR.Image = Nothing
            '    Return False
            'End If
            ' --- Defensive checks ---

            Dim customerUUID As String = Nothing

            ' --- Get UUID from database ---
            Using conn As New SqlConnection(connString)
                conn.Open()
                Dim sql As String = "SELECT uuid FROM customers WHERE customer_id = @CustomerID"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@CustomerID", txtID.Text.Trim())
                    Dim result As Object = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso Not Convert.IsDBNull(result) Then
                        customerUUID = result.ToString()
                    Else
                        'MsgBox("No UUID found for this customer.", MsgBoxStyle.Exclamation, "Cannot Generate QR")
                        ImgQR.Image = Nothing
                        'Return False
                    End If
                End Using
            End Using

            ' --- Generate QR code using UUID ---
            Dim qrBmp As Bitmap = QR_Generator.Encode(txtID.Text.Trim())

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

    ' --- Vehicle QR Code Generator (using vehicle_uuid) ---
    Public Sub GenerateVehicleQRCode(ByVal vehicleUUID As String)
        Try
            ' --- Generate QR Code ---
            Dim qrBmp As Bitmap = QR_Generator.Encode(vehicleUUID)

            ' --- Add white border for better readability ---
            Dim borderSize As Integer = 10
            Dim borderedBmp As New Bitmap(qrBmp.Width + borderSize * 2, qrBmp.Height + borderSize * 2)
            Using g As Graphics = Graphics.FromImage(borderedBmp)
                g.Clear(Color.White)
                g.DrawImage(qrBmp, New Rectangle(borderSize, borderSize, qrBmp.Width, qrBmp.Height))
            End Using

            ' --- Display QR in ImgQR ---
            ImgQR.Image = borderedBmp

        Catch ex As Exception
            MsgBox("Error generating vehicle QR code: " & ex.Message, MsgBoxStyle.Critical)
            ImgQR.Image = Nothing
        End Try
    End Sub



    Function OldGenerateQRCode() As Boolean
        Try
            ' --- Validate required fields ---
            Dim missingFields As New List(Of String)

            If String.IsNullOrWhiteSpace(txtFN.Text) Then missingFields.Add("First Name")
            If String.IsNullOrWhiteSpace(txtLN.Text) Then missingFields.Add("Last Name")
            If String.IsNullOrWhiteSpace(txtEmail.Text) Then missingFields.Add("Email")
            If String.IsNullOrWhiteSpace(txtPhone.Text) Then missingFields.Add("Phone Number")
            If String.IsNullOrWhiteSpace(txtAddress.Text) Then missingFields.Add("Address")
            If String.IsNullOrWhiteSpace(txtNationality.Text) Then missingFields.Add("Nationality")
            If cmbGender.SelectedIndex = -1 Then missingFields.Add("Gender")
            If String.IsNullOrWhiteSpace(cmbLicense.Text) Then missingFields.Add("License Number")
            If txtStatus.SelectedIndex = -1 Then missingFields.Add("Status")

            If missingFields.Count > 0 Then
                ImgQR.Image = Nothing
                'MsgBox("Please fill in the following required field(s):" & vbCrLf & _
                '      "- " & String.Join(vbCrLf & "- ", missingFields.ToArray()), _
                '      MsgBoxStyle.Exclamation, "Incomplete Information")
                Return False
            End If


            ' --- License and Status ---
            Dim licenseValue As String = cmbLicense.Text.Trim()
            Dim statusText As String = txtStatus.SelectedItem.ToString()

            ' --- Build QR content ---
            Dim qrContent As String = txtFN.Text.Trim() & " " & txtLN.Text.Trim() & ", " &
                                      txtEmail.Text.Trim() & ", " &
                                      txtPhone.Text.Trim() & ", " &
                                      licenseValue & ", " &
                                      dtpDateOfBirth.Value.ToString("yyyy-MM-dd") & ", " &
                                      txtAddress.Text.Trim() & ", " &
                                      cmbGender.SelectedItem.ToString() & ", " &
                                      txtNationality.Text.Trim() & ", " &
                                      statusText

            ' --- Generate QR ---
            ImgQR.Image = QR_Generator.Encode(qrContent)
            Return True

        Catch ex As Exception
            MsgBox("Error generating QR code: " & ex.Message, MsgBoxStyle.Critical)
            ImgQR.Image = Nothing
            Return False
        End Try
    End Function




    Public sqlDateTime As String

    Private Sub btnAdd_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAdd.Click
        ' --- Validate required fields ---
        Dim missingFields As New List(Of String)

        If String.IsNullOrWhiteSpace(txtFN.Text) Then missingFields.Add("First Name")
        If String.IsNullOrWhiteSpace(txtLN.Text) Then missingFields.Add("Last Name")
        If String.IsNullOrWhiteSpace(txtEmail.Text) Then missingFields.Add("Email")
        If String.IsNullOrWhiteSpace(txtPhone.Text) Then missingFields.Add("Phone Number")
        If String.IsNullOrWhiteSpace(txtAddress.Text) Then missingFields.Add("Address")
        If String.IsNullOrWhiteSpace(txtNationality.Text) Then missingFields.Add("Nationality")
        If cmbGender.SelectedIndex = -1 Then missingFields.Add("Gender")
        If String.IsNullOrWhiteSpace(cmbLicense.Text) Then missingFields.Add("License Number")
        If txtStatus.SelectedIndex = -1 Then missingFields.Add("Status")

        If missingFields.Count > 0 Then
            ImgQR.Image = Nothing
            MsgBox("Please fill in the following required field(s):" & vbCrLf & _
                  "- " & String.Join(vbCrLf & "- ", missingFields.ToArray()), _
                  MsgBoxStyle.Exclamation, "Incomplete Information")
            Exit Sub
        End If

        ' --- Validate Email ---
        If Not txtEmail.Text.Contains("@") OrElse Not txtEmail.Text.Contains(".") Then
            MsgBox("Please enter a valid email address.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        ' --- Validate Phone ---
        Dim phoneValue As String = txtPhone.Text.Trim()
        If Not phoneValue.All(AddressOf Char.IsDigit) OrElse phoneValue.Length <> 11 OrElse Not phoneValue.StartsWith("09") Then
            MsgBox("Please enter a valid 11-digit contact number (e.g., 09XXXXXXXXX).", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        ' --- Validate Date of Birth ---
        If dtpDateOfBirth.Value > Date.Now Then
            MsgBox("Date of Birth cannot be in the future.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        Try
            If ImgQR.Image Is Nothing Then
                MsgBox("No QR code image to save.")
                Exit Sub
            End If

            ' --- Customer image bytes ---
            Dim customerImageBytes() As Byte = Nothing
            If ImgVehicle.Image IsNot Nothing Then
                Using ms As New MemoryStream()
                    ImgVehicle.Image.Save(ms, Imaging.ImageFormat.Png)
                    customerImageBytes = ms.ToArray()
                End Using
            End If

            Dim SetSqlDateTime As String = Main.manilaTime.ToString("yyyy-MM-dd HH:mm:ss")
            sqlDateTime = SetSqlDateTime
            MsgBox("Customer inserted successfully.", MsgBoxStyle.Information)
            Dim statusText As String = If(txtStatus.SelectedItem IsNot Nothing, txtStatus.SelectedItem.ToString(), "")
            Utilities.InsertSystemLog("Added customer: " & txtFN.Text.Trim() & " " & txtLN.Text.Trim(), "Customers")

            ' --- Insert customer ---
            If Utilities.InsertCustomer(txtFN.Text.Trim(), txtLN.Text.Trim(), txtEmail.Text.Trim(),
                                        txtPhone.Text.Trim(), cmbLicense.Text.Trim(), txtAddress.Text.Trim(),
                                        cmbGender.SelectedItem.ToString(), txtNationality.Text.Trim(),
                                        dtpDateOfBirth.Value, statusText, sqlDateTime,
                                        customerImageBytes) Then
                Clear()
                FrmCustomers2.viewData()
            End If

            Me.Hide()
            FrmCustomers2.Enabled = True
            FrmCustomers2.BringToFront()
            FrmCustomers2.viewData()
        Catch ex As Exception
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical)
        End Try

    End Sub


    Private Sub btnUpdate_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnUpdate.Click
        ' --- Validate required fields ---
        Dim missingFields As New List(Of String)

        If String.IsNullOrWhiteSpace(txtFN.Text) Then missingFields.Add("First Name")
        If String.IsNullOrWhiteSpace(txtLN.Text) Then missingFields.Add("Last Name")
        If String.IsNullOrWhiteSpace(txtEmail.Text) Then missingFields.Add("Email")
        If String.IsNullOrWhiteSpace(txtPhone.Text) Then missingFields.Add("Phone Number")
        If String.IsNullOrWhiteSpace(txtAddress.Text) Then missingFields.Add("Address")
        If String.IsNullOrWhiteSpace(txtNationality.Text) Then missingFields.Add("Nationality")
        If cmbGender.SelectedIndex = -1 Then missingFields.Add("Gender")
        If String.IsNullOrWhiteSpace(cmbLicense.Text) Then missingFields.Add("License Number")
        If txtStatus.SelectedIndex = -1 Then missingFields.Add("Status")

        If missingFields.Count > 0 Then
            ImgQR.Image = Nothing
            MsgBox("Please fill in the following required field(s):" & vbCrLf & _
                  "- " & String.Join(vbCrLf & "- ", missingFields.ToArray()), _
                  MsgBoxStyle.Exclamation, "Incomplete Information")
            Exit Sub
        End If

        ' --- Validate Email ---
        If Not txtEmail.Text.Contains("@") OrElse Not txtEmail.Text.Contains(".") Then
            MsgBox("Please enter a valid email address.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        ' --- Validate Phone ---
        Dim phoneValue As String = txtPhone.Text.Trim()
        If Not phoneValue.All(AddressOf Char.IsDigit) OrElse phoneValue.Length <> 11 OrElse Not phoneValue.StartsWith("09") Then
            MsgBox("Please enter a valid 11-digit contact number (e.g., 09XXXXXXXXX).", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        ' --- Validate Date of Birth ---
        If dtpDateOfBirth.Value > Date.Now Then
            MsgBox("Date of Birth cannot be in the future.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        ' --- Generate QR Code ---
        If GenerateQRCode() Then
            Try
                If ImgQR.Image Is Nothing Then
                    MsgBox("No QR code image to update.")
                    Exit Sub
                End If

                ' --- Customer image bytes ---
                Dim customerImageBytes() As Byte = Nothing
                If ImgVehicle.Image IsNot Nothing Then
                    Using ms As New MemoryStream()
                        ImgVehicle.Image.Save(ms, Imaging.ImageFormat.Png)
                        customerImageBytes = ms.ToArray()
                    End Using
                End If

                Dim SetSqlDateTime As String = Main.manilaTime.ToString("yyyy-MM-dd HH:mm:ss")
                sqlDateTime = SetSqlDateTime

                Dim statusText As String = If(txtStatus.SelectedItem IsNot Nothing, txtStatus.SelectedItem.ToString(), "")

                ' --- Update customer ---
                Utilities.InsertSystemLog("Updated customer: " & txtID.Text.Trim(), "Customers")
                If Utilities.UpdateCustomer(txtID.Text.Trim(), txtFN.Text.Trim(), txtLN.Text.Trim(),
                                            txtEmail.Text.Trim(), txtPhone.Text.Trim(), cmbLicense.Text.Trim(),
                                            txtAddress.Text.Trim(), cmbGender.SelectedItem.ToString(),
                                            txtNationality.Text.Trim(), dtpDateOfBirth.Value,
                                            statusText, sqlDateTime, customerImageBytes) Then

                    'Utilities.SaveQR(ImgQR.Image)
                    Clear()
                    FrmCustomers2.viewData()
                End If

                Me.Hide()
                FrmCustomers2.Enabled = True
                FrmCustomers2.BringToFront()
                FrmCustomers2.viewData()
            Catch ex As Exception
                MsgBox("Error updating customer: " & ex.Message)
            End Try
        End If
    End Sub


    Private Sub btnDelete_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnDelete.Click
        Try
            If String.IsNullOrWhiteSpace(txtID.Text) Then
                MsgBox("Customer ID is missing.", MsgBoxStyle.Exclamation)
                Exit Sub
            End If

            Dim result As MsgBoxResult = MsgBox("Are you sure you want to delete this customer?", MsgBoxStyle.YesNo Or MsgBoxStyle.Question, "Confirm Delete")
            If result <> MsgBoxResult.Yes Then Exit Sub

            Dim customerId As Integer = Convert.ToInt32(txtID.Text.Trim())
            Dim deletedData As String = ""

            Using conn As New SqlConnection(Utilities.connString)
                conn.Open()

                ' --- 1. Fetch customer record ---
                Using cmd As New SqlCommand("SELECT * FROM Customers WHERE customer_id=@customer_id", conn)
                    cmd.Parameters.AddWithValue("@customer_id", customerId)
                    Using reader = cmd.ExecuteReader()
                        If reader.Read() Then
                            deletedData = "{"
                            For i As Integer = 0 To reader.FieldCount - 1
                                Dim colName As String = reader.GetName(i)
                                Dim value As String

                                ' --- Handle binary columns correctly ---
                                Select Case colName.ToLower()
                                    Case "customer_image", "front_id", "back_id"
                                        Dim bytes() As Byte = TryCast(reader(i), Byte())
                                        If bytes Is Nothing OrElse bytes.Length = 0 Then
                                            value = Nothing
                                        Else
                                            value = "0x" & BitConverter.ToString(bytes).Replace("-", "")
                                        End If
                                    Case "created_at", "updated_at", "date_of_birth", "join_date"
                                        Dim dt As DateTime
                                        If DateTime.TryParse(reader(i).ToString(), dt) Then
                                            value = dt.ToString("yyyy-MM-dd HH:mm:ss.fff")
                                        Else
                                            value = reader(i).ToString()
                                        End If
                                    Case Else
                                        value = reader(i).ToString().Replace("""", "'")
                                End Select

                                deletedData &= """" & colName & """: "
                                deletedData &= If(value Is Nothing, "null", """" & value & """")
                                If i < reader.FieldCount - 1 Then deletedData &= ", "
                            Next
                            deletedData &= "}"
                        End If
                    End Using
                End Using

                ' --- 2. Insert into RecycleBin ---
                Using cmd As New SqlCommand("INSERT INTO RecycleBin (TableName, RecordID, DeletedData, DeletedBy, DeletedOn) VALUES (@TableName, @RecordID, @DeletedData, @DeletedBy, @DeletedOn)", conn)
                    cmd.Parameters.AddWithValue("@TableName", "Customers")
                    cmd.Parameters.AddWithValue("@RecordID", customerId.ToString())
                    cmd.Parameters.AddWithValue("@DeletedData", deletedData)
                    cmd.Parameters.AddWithValue("@DeletedBy", Main.lblEmail.Text.Trim())
                    cmd.Parameters.AddWithValue("@DeletedOn", Main.manilaTime.ToString("yyyy-MM-dd HH:mm:ss"))
                    cmd.ExecuteNonQuery()
                End Using

                ' --- 3. Delete from Customers ---
                Using cmd As New SqlCommand("DELETE FROM Customers WHERE customer_id=@customer_id", conn)
                    cmd.Parameters.AddWithValue("@customer_id", customerId)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            Clear()
            FrmCustomers2.viewData()
            MsgBox("Customer moved to recycle bin successfully.", MsgBoxStyle.Information)
            Utilities.InsertSystemLog("Deleted customer: " & customerId.ToString(), "Customers")
            Me.Hide()
            FrmCustomers2.Enabled = True
            FrmCustomers2.BringToFront()
            FrmCustomers2.viewData()

        Catch ex As Exception
            MsgBox("Error deleting customer: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub



    Private Sub Clear()
        txtID.Text = ""
        txtFN.Text = ""
        txtLN.Text = ""
        txtEmail.Text = ""
        txtPhone.Text = ""
        txtAddress.Text = ""
        txtStatus.SelectedIndex = -1
        cmbLicense.SelectedIndex = -1
        cmbGender.SelectedIndex = -1
        txtNationality.Text = ""
        dtpDateOfBirth.Value = DateTime.Now
        dtpJoinDate.Value = DateTime.Now
        ImgQR.Image = Nothing
    End Sub

    Private Sub Guna2ControlBox2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Guna2ControlBox2.Click
        FrmCustomers2.Enabled = True
        FrmCustomers2.BringToFront()
    End Sub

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

    Private Sub FrmCustomerCRUD_FormClosed(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed
        FrmCustomers2.Enabled = True
        FrmCustomers2.BringToFront()
    End Sub

    Private Sub dtpDateUpdatedAt_VisibleChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        dtpJoinDate.Value = Main.manilaTime
        dtpJoinTime.Value = Main.manilaTime
        dtpDateUpdatedAt.Value = Main.manilaTime
        dtpTimeUpdatedAt.Value = Main.manilaTime
    End Sub

    Dim isLoaded As Boolean = False
    Private Sub FrmCustomerCRUD_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ApplyRoundedCornersWithOutline(Me)

        Try
            Dim displayDate As String = Main.lblDateAndTimeFull.Text.Trim()
            Dim parsedDate As DateTime = DateTime.ParseExact(displayDate, "MMMM dd, yyyy - hh:mm:ss tt", Globalization.CultureInfo.InvariantCulture)
            sqlDateTime = parsedDate.ToString("yyyy-MM-dd HH:mm:ss")
        Catch ex As Exception
            ' Fallback to current Manila time if label text is invalid
            sqlDateTime = Main.manilaTime.ToString("yyyy-MM-dd HH:mm:ss")
        End Try
        isLoaded = True
    End Sub

    Private Sub txtPhone_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPhone.TextChanged
        If Not isLoaded Then Exit Sub
        Dim txt As Guna.UI2.WinForms.Guna2TextBox = CType(sender, Guna.UI2.WinForms.Guna2TextBox)

        ' Keep digits only
        Dim cleaned As String = New String(txt.Text.Where(Function(c) Char.IsDigit(c)).ToArray())

        ' --- Validate Phone ---
        Dim phoneValue As String = txtPhone.Text.Trim()
        If Not phoneValue.All(AddressOf Char.IsDigit) OrElse phoneValue.Length <> 11 OrElse Not phoneValue.StartsWith("09") Then
            txtPhone.ForeColor = Color.Red
        Else
            txtPhone.ForeColor = Color.Black
        End If

        ' Limit to 11 digits (typical for PH mobile numbers)
        If cleaned.Length > 11 Then
            cleaned = cleaned.Substring(0, 11)
        End If

        ' Update only if changed
        If txt.Text <> cleaned Then
            Dim pos As Integer = txt.SelectionStart - 1
            txt.Text = cleaned
            txt.SelectionStart = Math.Max(0, pos + 1)
        End If
    End Sub


    'VALIDATION
Private Sub txtFN_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtFN.TextChanged
        If Not isLoaded Then Exit Sub
        Dim cursorPos As Integer = txtFN.SelectionStart
        txtFN.Text = System.Text.RegularExpressions.Regex.Replace(txtFN.Text, "[^a-zA-Z\s]", "")
        txtFN.SelectionStart = cursorPos
    End Sub
    Private Sub txtLN_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtLN.TextChanged
        If Not isLoaded Then Exit Sub
        Dim cursorPos As Integer = txtLN.SelectionStart
        txtLN.Text = System.Text.RegularExpressions.Regex.Replace(txtLN.Text, "[^a-zA-Z\s]", "")
        txtLN.SelectionStart = cursorPos
    End Sub
    Private Sub txtEmail_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtEmail.TextChanged
        If Not isLoaded Then Exit Sub
        If Not txtEmail.Text.Contains("@") OrElse Not txtEmail.Text.Contains(".") Then
            txtEmail.ForeColor = Color.Red
        Else
            txtEmail.ForeColor = Color.Black
        End If
    End Sub
    Private Sub txtNationality_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtNationality.TextChanged
        If Not isLoaded Then Exit Sub
        Dim cursorPos As Integer = txtNationality.SelectionStart
        txtNationality.Text = System.Text.RegularExpressions.Regex.Replace(txtNationality.Text, "[^a-zA-Z\s]", "")
        txtNationality.SelectionStart = cursorPos
    End Sub
    Private Sub txtAddress_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtAddress.TextChanged
        If Not isLoaded Then Exit Sub
        Dim cursorPos As Integer = txtAddress.SelectionStart
        txtAddress.Text = System.Text.RegularExpressions.Regex.Replace(txtAddress.Text, "[^a-zA-Z0-9\s,.-]", "")
        txtAddress.SelectionStart = cursorPos
    End Sub
    Private Sub txtStatus_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtStatus.SelectedIndexChanged
        If Not isLoaded Then Exit Sub
        If txtStatus.SelectedIndex = -1 Then
            txtStatus.BackColor = Color.LightPink
        Else
            txtStatus.BackColor = Color.White
        End If
    End Sub

    ' --- Upload Customer Image ---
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
