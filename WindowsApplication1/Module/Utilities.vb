Imports System.Drawing.Drawing2D
Imports System.Data.SqlClient
Imports System.IO
Imports System.Security.Cryptography
Imports System.Text

Module Utilities

    Public CustomerTable As String = "Customers"
    Public CarTable As String = "Cars"
    Public connString As String = "Server=.\SQLEXPRESS; Database=CarRental; Trusted_Connection=True;"

    ' ---------------- Rounded Corners on Form ----------------
    Public Sub ApplyRoundedCorners(ByVal targetForm As Form, Optional ByVal radius As Integer = 50)
        Dim bounds As New Rectangle(0, 0, targetForm.Width, targetForm.Height)
        Dim path As New GraphicsPath()

        path.AddArc(bounds.X, bounds.Y, radius, radius, 180, 90)
        path.AddArc(bounds.Right - radius, bounds.Y, radius, radius, 270, 90)
        path.AddArc(bounds.Right - radius, bounds.Bottom - radius, radius, radius, 0, 90)
        path.AddArc(bounds.X, bounds.Bottom - radius, radius, radius, 90, 90)
        path.CloseAllFigures()

        targetForm.Region = New Region(path)
    End Sub

    ' OR
    ' ---------------- Rounded Corners + White Outline on Form ----------------
    Public Sub ApplyRoundedCornersWithOutline(ByVal targetForm As Form, Optional ByVal radius As Integer = 50, Optional ByVal borderColor As Color = Nothing, Optional ByVal borderWidth As Integer = 2)
        If borderColor = Nothing Then borderColor = Color.White

        ' Create rounded region
        Dim bounds As New Rectangle(0, 0, targetForm.Width, targetForm.Height)
        Dim path As New GraphicsPath()
        path.AddArc(bounds.X, bounds.Y, radius, radius, 180, 90)
        path.AddArc(bounds.Right - radius, bounds.Y, radius, radius, 270, 90)
        path.AddArc(bounds.Right - radius, bounds.Bottom - radius, radius, radius, 0, 90)
        path.AddArc(bounds.X, bounds.Bottom - radius, radius, radius, 90, 90)
        path.CloseAllFigures()

        ' Apply rounded region to form
        targetForm.Region = New Region(path)

        ' Draw white outline
        AddHandler targetForm.Paint,
            Sub(s, e)
                Using pen As New Pen(borderColor, borderWidth)
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
                    e.Graphics.DrawPath(pen, path)
                End Using
            End Sub
    End Sub

    ' ---------------- Save QR Image ----------------
    Public Sub SaveQR(ByVal qrimage As Image)
        If qrimage Is Nothing Then Return
        Using saveDialog As New SaveFileDialog()
            saveDialog.Filter = "Bitmap (*.bmp)|*.bmp|JPEG (*.jpeg)|*.jpeg|PNG (*.png)|*.png|TIFF (*.tiff)|*.tiff"
            If saveDialog.ShowDialog() = DialogResult.OK Then
                qrimage.Save(saveDialog.FileName)
            End If
        End Using
    End Sub

    ' ---------------- Get DataTable ----------------
    Public Function GetDataTable(ByVal query As String, Optional ByVal parameters As List(Of SqlParameter) = Nothing) As DataTable
        Dim dt As New DataTable()
        Try
            Using con As New SqlConnection(connString)
                Using cmd As New SqlCommand(query, con)
                    If parameters IsNot Nothing Then cmd.Parameters.AddRange(parameters.ToArray())
                    Using adapter As New SqlDataAdapter(cmd)
                        adapter.Fill(dt)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MsgBox("Error retrieving data: " & ex.Message)
        End Try
        Return dt
    End Function

    ' ---------------- Check if Email Exists ----------------
    Public Function IsEmailExists(ByVal email As String) As Boolean
        Using con As New SqlConnection(connString)
            Using cmd As New SqlCommand("SELECT COUNT(*) FROM Customers WHERE email=@Email", con)
                cmd.Parameters.AddWithValue("@Email", email)
                con.Open()
                Return Convert.ToInt32(cmd.ExecuteScalar()) > 0
            End Using
        End Using
    End Function

    ' ---------------- Check if License Exists ----------------
    Public Function IsLicenseExists(ByVal license As String) As Boolean
        Using con As New SqlConnection(connString)
            Using cmd As New SqlCommand("SELECT COUNT(*) FROM Customers WHERE license_no=@license", con)
                cmd.Parameters.AddWithValue("@license", license)
                con.Open()
                Return Convert.ToInt32(cmd.ExecuteScalar()) > 0
            End Using
        End Using
    End Function

    ' ---------------- Check if Plate Exists ----------------
    Public Function DoesPlateExist(ByVal plateNo As String) As Boolean
        Using con As New SqlConnection(connString)
            Using cmd As New SqlCommand("SELECT COUNT(*) FROM Cars WHERE plate_no=@plate", con)
                cmd.Parameters.AddWithValue("@plate", plateNo)
                con.Open()
                Return Convert.ToInt32(cmd.ExecuteScalar()) > 0
            End Using
        End Using
    End Function

   ' ---------------- INSERT Customer ----------------
    Public Function InsertCustomer(ByVal firstName As String, ByVal lastName As String, ByVal email As String,
                                   ByVal phone As String, ByVal license As String, ByVal address As String,
                                   ByVal gender As String, ByVal nationality As String,
                                   ByVal dateOfBirth As DateTime, ByVal status As String,
                                   ByVal createdAt As String, ByVal customerImageBytes() As Byte) As Boolean
        Try
            Using conn As New SqlConnection(connString)
                conn.Open()
                Using cmd As New SqlCommand("INSERT INTO Customers " &
                                            "(first_name, last_name, email, phone, license_no, address, gender, nationality, date_of_birth, status, created_at, customer_image) " &
                                            "VALUES (@firstName, @lastName, @email, @phone, @license, @address, @gender, @nationality, @dob, @status, @createdAt, @customerImage)", conn)

                    cmd.Parameters.AddWithValue("@firstName", firstName)
                    cmd.Parameters.AddWithValue("@lastName", lastName)
                    cmd.Parameters.AddWithValue("@email", email)
                    cmd.Parameters.AddWithValue("@phone", phone)
                    cmd.Parameters.AddWithValue("@license", license)
                    cmd.Parameters.AddWithValue("@address", address)
                    cmd.Parameters.AddWithValue("@gender", gender)
                    cmd.Parameters.AddWithValue("@nationality", nationality)
                    cmd.Parameters.AddWithValue("@dob", dateOfBirth)
                    cmd.Parameters.AddWithValue("@status", status)
                    cmd.Parameters.AddWithValue("@createdAt", createdAt)
                    cmd.Parameters.Add("@customerImage", SqlDbType.VarBinary).Value =
                        If(customerImageBytes IsNot Nothing, CType(customerImageBytes, Object), DBNull.Value)

                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            MsgBox("Error inserting customer: " & ex.Message, MsgBoxStyle.Critical)
            Return False
        End Try
    End Function

    ' ---------------- UPDATE Customer ----------------
    Public Function UpdateCustomer(ByVal customerID As String, ByVal firstName As String, ByVal lastName As String, ByVal email As String, ByVal phone As String, ByVal license As String, ByVal address As String, ByVal gender As String, ByVal nationality As String, ByVal dateOfBirth As DateTime, ByVal status As String, ByVal updatedAt As String, ByVal customerImageBytes() As Byte) As Boolean
        Try
            Using conn As New SqlConnection(connString)
                conn.Open()
                Using cmd As New SqlCommand("UPDATE Customers SET first_name=@firstName, last_name=@lastName, email=@email, phone=@phone, license_no=@license, address=@address, gender=@gender, nationality=@nationality, date_of_birth=@dob, status=@status, updated_at=@updatedAt, customer_image=@customerImage WHERE customer_id=@customerID", conn)
                    cmd.Parameters.AddWithValue("@firstName", firstName)
                    cmd.Parameters.AddWithValue("@lastName", lastName)
                    cmd.Parameters.AddWithValue("@email", email)
                    cmd.Parameters.AddWithValue("@phone", phone)
                    cmd.Parameters.AddWithValue("@license", license)
                    cmd.Parameters.AddWithValue("@address", address)
                    cmd.Parameters.AddWithValue("@gender", gender)
                    cmd.Parameters.AddWithValue("@nationality", nationality)
                    cmd.Parameters.AddWithValue("@dob", dateOfBirth)
                    cmd.Parameters.AddWithValue("@status", status)
                    cmd.Parameters.AddWithValue("@updatedAt", updatedAt)
                    cmd.Parameters.Add("@customerImage", SqlDbType.VarBinary).Value = If(customerImageBytes IsNot Nothing, CType(customerImageBytes, Object), DBNull.Value)
                    cmd.Parameters.AddWithValue("@customerID", customerID)

                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
            MsgBox("Customer updated successfully.", MsgBoxStyle.Information)
            Return True
        Catch ex As Exception
            MsgBox("Error updating customer: " & ex.Message, MsgBoxStyle.Critical)
            Return False
        End Try
    End Function



    'INSERT VEHICLE
    Public Function InsertCar(ByVal plate As String, ByVal model As String, ByVal categoryId As Integer,
                          ByVal ratePerDay As Decimal, ByVal year As Integer, ByVal status As String,
                          ByVal vehicleType As String, ByVal transmission As String, ByVal fuelType As String,
                          ByVal vehicleImage As Byte(), ByVal createdAt As String) As Boolean
        Try
            If DoesPlateExist(plate) Then
                MsgBox("Plate number already exists.", MsgBoxStyle.Exclamation)
                Return False
            End If

            Dim query As String = "INSERT INTO Cars (plate_no, model, category_id, rate_per_day, year, status, vehicle_type, transmission, fuel_type, vehicle_image, created_at, updated_at) " &
                                  "VALUES (@plate, @model, @categoryId, @ratePerDay, @year, @status, @vehicleType, @transmission, @fuelType, @vehicleImage, @createdAt, @updatedAt)"

            Using con As New SqlConnection(connString)
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@plate", plate)
                    cmd.Parameters.AddWithValue("@model", model)
                    cmd.Parameters.AddWithValue("@categoryId", categoryId)
                    cmd.Parameters.AddWithValue("@ratePerDay", ratePerDay)
                    cmd.Parameters.AddWithValue("@year", year)
                    cmd.Parameters.AddWithValue("@status", status)
                    cmd.Parameters.AddWithValue("@vehicleType", vehicleType)
                    cmd.Parameters.AddWithValue("@transmission", transmission)
                    cmd.Parameters.AddWithValue("@fuelType", fuelType)
                    cmd.Parameters.Add("@vehicleImage", SqlDbType.VarBinary).Value = If(vehicleImage IsNot Nothing, CType(vehicleImage, Object), DBNull.Value)
                    cmd.Parameters.AddWithValue("@createdAt", createdAt)
                    cmd.Parameters.AddWithValue("@updatedAt", createdAt)
                    con.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MsgBox("Car added successfully.", MsgBoxStyle.Information)
            Return True

        Catch ex As Exception
            MsgBox("Error adding car: " & ex.Message, MsgBoxStyle.Critical)
            Return False
        End Try
    End Function


    'UPDATE VEHICLE
    Public Function UpdateCar(ByVal carId As Integer, ByVal plate As String, ByVal model As String, ByVal categoryId As Integer,
                          ByVal ratePerDay As Decimal, ByVal year As Integer, ByVal status As String,
                          ByVal vehicleType As String, ByVal transmission As String, ByVal fuelType As String,
                          ByVal vehicleImage As Byte(), ByVal updatedAt As String) As Boolean
        Try
            Dim query As String = "UPDATE Cars SET plate_no=@plate, model=@model, category_id=@categoryId, rate_per_day=@ratePerDay, year=@year, " &
                                  "status=@status, vehicle_type=@vehicleType, transmission=@transmission, fuel_type=@fuelType, " &
                                  "vehicle_image=@vehicleImage, updated_at=@updatedAt WHERE car_id=@carId"

            Using con As New SqlConnection(connString)
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@carId", carId)
                    cmd.Parameters.AddWithValue("@plate", plate)
                    cmd.Parameters.AddWithValue("@model", model)
                    cmd.Parameters.AddWithValue("@categoryId", categoryId)
                    cmd.Parameters.AddWithValue("@ratePerDay", ratePerDay)
                    cmd.Parameters.AddWithValue("@year", year)
                    cmd.Parameters.AddWithValue("@status", status)
                    cmd.Parameters.AddWithValue("@vehicleType", vehicleType)
                    cmd.Parameters.AddWithValue("@transmission", transmission)
                    cmd.Parameters.AddWithValue("@fuelType", fuelType)
                    cmd.Parameters.Add("@vehicleImage", SqlDbType.VarBinary).Value = If(vehicleImage IsNot Nothing, CType(vehicleImage, Object), DBNull.Value)
                    cmd.Parameters.AddWithValue("@updatedAt", updatedAt)
                    con.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MsgBox("Car updated successfully.", MsgBoxStyle.Information)
            Return True

        Catch ex As Exception
            MsgBox("Error updating car: " & ex.Message, MsgBoxStyle.Critical)
            Return False
        End Try
    End Function




    ' ---------------- DELETE Customer ----------------
    Public Function DeleteCustomer(ByVal customerId As String) As Boolean
        Try
            Dim query As String = "DELETE FROM Customers WHERE customer_id=@CustomerId"
            Using con As New SqlConnection(connString)
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@CustomerId", customerId)
                    con.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MsgBox("Customer deleted successfully.", MsgBoxStyle.Information)
            Return True
        Catch ex As Exception
            MsgBox("Error deleting customer: " & ex.Message, MsgBoxStyle.Critical)
            Return False
        End Try
    End Function


    ' ---------------- DELETE Car ----------------
    Public Function DeleteCar(ByVal carId As String) As Boolean
        Try
            Dim query As String = "DELETE FROM Cars WHERE car_id=@carId"
            Using con As New SqlConnection(connString)
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@carId", carId)
                    con.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MsgBox("Car deleted successfully.", MsgBoxStyle.Information)
            Return True
        Catch ex As Exception
            MsgBox("Error deleting car: " & ex.Message, MsgBoxStyle.Critical)
            Return False
        End Try
    End Function

    Public Function HashPassword(ByVal password As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = Encoding.UTF8.GetBytes(password)
            Dim hash As Byte() = sha256.ComputeHash(bytes)
            ' Convert hash bytes to a readable hex string
            Dim builder As New StringBuilder()
            For Each b As Byte In hash
                builder.Append(b.ToString("x2"))
            Next
            Return builder.ToString()
        End Using
    End Function

    Public Function EmailExists(ByVal email As String) As Boolean
        Dim exists As Boolean = False

        Try
            Using conn As New SqlConnection(connString)
                conn.Open()

                Dim query As String = "SELECT COUNT(*) FROM Employees WHERE Email = @Email"
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Email", email)

                    Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                    If count > 0 Then
                        exists = True
                    End If
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Database error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Return exists
    End Function

    'FUNCTIONS!

    ' 🔍 Get the Security Question from Employees table
    Friend Function GetSecurityQuestion(ByVal conn As SqlConnection, ByVal email As String) As String
        Using cmd As New SqlCommand("SELECT SecurityQuestion FROM Employees WHERE Email=@Email", conn)
            cmd.Parameters.AddWithValue("@Email", email)
            Dim result As Object = cmd.ExecuteScalar()
            If result IsNot Nothing Then
                Return result.ToString()
            End If
        End Using
        Return Nothing
    End Function

    ' ✅ Validate Security Answer
    Private Function ValidateSecurityAnswer(ByVal conn As SqlConnection, ByVal email As String, ByVal answer As String) As Boolean
        Dim hashedAnswer As String = HashPassword(answer)
        Using cmd As New SqlCommand("SELECT COUNT(*) FROM Employees WHERE Email=@Email AND SecurityAnswer=@Answer", conn)
            cmd.Parameters.AddWithValue("@Email", email)
            cmd.Parameters.AddWithValue("@Answer", hashedAnswer)
            Return Convert.ToInt32(cmd.ExecuteScalar()) > 0
        End Using
    End Function


    Private Function UpdatePassword(ByVal conn As SqlConnection, ByVal email As String, ByVal newPass As String) As Boolean
        Dim hashedPass As String = HashPassword(newPass)
        Using cmd As New SqlCommand("UPDATE Employees SET password_hash=@Pass WHERE Email=@Email", conn)
            cmd.Parameters.AddWithValue("@Pass", hashedPass)
            cmd.Parameters.AddWithValue("@Email", email)
            Return cmd.ExecuteNonQuery() > 0
        End Using
    End Function

    Friend Sub ApplyRolePermissions(ByVal email As String)
        Try
            Using conn As New SqlConnection(connString)
                conn.Open()

                Dim role As String = Nothing
                Using cmd As New SqlCommand("SELECT role FROM Employees WHERE email=@Email", conn)
                    cmd.Parameters.AddWithValue("@Email", email)
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                        role = result.ToString().ToLower()
                    End If
                End Using

                If String.IsNullOrEmpty(role) Then
                    MessageBox.Show("Unable to determine user role. Some features may be disabled.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                ' ---------- Role-Based Access ----------
                If role = "owner" Then
                    Main.ReportsBtn.Visible = True
                    Main.RecycleBin.Visible = True
                    Settings.btnAdminSettings.Visible = True
                    FrmCarsCRUD.btnDelete.Visible = True
                    FrmCustomerCRUD.btnDelete.Visible = True
                    Main.NewRentalBtn.Visible = False
                    Main.ReturnCarBtn.Visible = False
                    Main.ReportsBtn.Location = New Point(12, 439)
                    Main.RecycleBin.Location = New Point(12, 492)
                ElseIf role = "admin" Then
                    Main.RecycleBin.Visible = True
                    Main.ReportsBtn.Visible = True
                    Settings.btnAdminSettings.Visible = False
                    FrmCarsCRUD.btnDelete.Visible = False
                    FrmCustomerCRUD.btnDelete.Visible = False
                    Main.NewRentalBtn.Visible = True
                    Main.ReturnCarBtn.Visible = True
                    Main.ReportsBtn.Location = New Point(12, 544)
                    Main.RecycleBin.Location = New Point(12, 597)
                ElseIf role = "staff" Then
                    Main.RecycleBin.Visible = False
                    Main.ReportsBtn.Visible = False
                    Settings.btnAdminSettings.Visible = False
                    FrmCarsCRUD.btnDelete.Visible = False
                    FrmCustomerCRUD.btnDelete.Visible = False
                    Main.NewRentalBtn.Visible = True
                    Main.ReturnCarBtn.Visible = True
                End If

            End Using

        Catch ex As Exception
            MessageBox.Show("ApplyRolePermissions error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    'Used to compress image if exceed over 256 kb (E.g.: 10mb to 256kb lowering its pixel)
    Public Function CompressImage(ByVal original As Image, ByVal targetKB As Integer) As Image
        Try
            If original Is Nothing Then Return Nothing

            ' Clone the image to avoid locked file handles
            Dim clonedImage As New Bitmap(original)

            Dim quality As Long = 90
            Dim targetBytes As Long = targetKB * 1024
            Dim ms As New IO.MemoryStream()

            Dim codec As Imaging.ImageCodecInfo = Imaging.ImageCodecInfo.GetImageEncoders().
                First(Function(c) c.FormatID = Imaging.ImageFormat.Jpeg.Guid)
            Dim encoderParams As New Imaging.EncoderParameters(1)

            Do
                ms.SetLength(0)
                encoderParams.Param(0) = New Imaging.EncoderParameter(Imaging.Encoder.Quality, quality)
                clonedImage.Save(ms, codec, encoderParams)
                quality -= 10
            Loop While ms.Length > targetBytes AndAlso quality > 10

            Dim compressed As Image = Image.FromStream(New IO.MemoryStream(ms.ToArray()))

            clonedImage.Dispose()
            ms.Dispose()

            Return compressed

        Catch ex As Exception
            MessageBox.Show("Compression failed: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return original
        End Try
    End Function


    Private Sub LoadProfilePicture(ByVal email As String)
        Using conn As New SqlConnection(connString)
            conn.Open()
            Using cmd As New SqlCommand("SELECT ProfilePicture FROM Employees WHERE Email = @Email", conn)
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 256).Value = email
                Dim result As Object = cmd.ExecuteScalar()
                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                    Dim bytes() As Byte = DirectCast(result, Byte())
                    Using ms As New IO.MemoryStream(bytes)
                        Settings.picProfile.Image = Image.FromStream(ms)
                    End Using
                Else
                    Settings.picProfile.Image = Nothing
                End If
            End Using
        End Using
    End Sub

    Public Function IsSameImage(ByVal img1 As Image, ByVal img2 As Image) As Boolean
        Try
            Using ms1 As New MemoryStream(), ms2 As New MemoryStream()
                img1.Save(ms1, Imaging.ImageFormat.Png)
                img2.Save(ms2, Imaging.ImageFormat.Png)
                Return ms1.ToArray().SequenceEqual(ms2.ToArray())
            End Using
        Catch
            Return False
        End Try
    End Function

    ' ---------------- Logging Helper ----------------
    ' ---------- Insert system log with email and category ----------
    Public Sub InsertSystemLog(ByVal actionDesc As String, Optional ByVal category As String = "General")
        Try
            Using conn As New SqlConnection(connString)
                conn.Open()
                Dim query As String = "INSERT INTO SystemLogs (ActionDesc, ServerTime, Category, Email) " &
                                      "VALUES (@actionDesc, GETDATE(), @category, @Email)"
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@actionDesc", actionDesc)
                    cmd.Parameters.AddWithValue("@category", category)
                    cmd.Parameters.AddWithValue("@Email", Main.lblEmail.Text.Trim()) ' always take main email
                    cmd.ExecuteNonQuery()
                End Using
                conn.Close()
            End Using
        Catch ex As Exception
            Debug.WriteLine("InsertSystemLog error: " & ex.Message)
        End Try
    End Sub


    ' ---------- Update heartbeat ----------
    Public Sub UpdateSystemLog(ByVal actionDesc As String, Optional ByVal category As String = "General")
        Try
            Using conn As New SqlConnection(Utilities.connString)
                conn.Open()
                Dim query As String = "UPDATE SystemLogs SET ActionDesc=@actionDesc, ServerTime=GETDATE(), Category=@category, Email=@Email WHERE LogID=@id"
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@actionDesc", actionDesc)
                    cmd.Parameters.AddWithValue("@category", category)
                    cmd.Parameters.AddWithValue("@Email", Main.lblEmail.Text.Trim()) ' always take main email
                    cmd.Parameters.AddWithValue("@id", Main.currentLogId)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine("UpdateSystemLog error: " & ex.Message)
        End Try
    End Sub


    'IMPORT AND RESTORE BACKUP 

    Public Function BackupDatabase(ByVal destinationPath As String) As Boolean
        ' The database name must match your database exactly.
        Dim dbName As String = "CarRental"
        Dim query As String = "BACKUP DATABASE [" & dbName & "] TO DISK = @path WITH NOFORMAT, NOINIT, NAME = N'" & dbName & "-Full Database Backup', SKIP, NOREWIND, NOUNLOAD, STATS = 10"

        connection.Parameters.Clear()
        connection.AddParam("@path", destinationPath)

        Try
            ' For backup/restore, we need to use a different connection string
            ' that connects to the 'master' database, which manages all other databases.
            Dim masterConnString As String = "Server=.\SQLEXPRESS; Database=master; Trusted_Connection=True;"
            Using masterConnection As New SqlConnection(masterConnString)
                masterConnection.Open()
                Dim command As New SqlCommand(query, masterConnection)
                command.Parameters.AddWithValue("@path", destinationPath)
                command.ExecuteNonQuery()
                masterConnection.Close()
            End Using
            Return True ' Return true if successful
        Catch ex As Exception
            MsgBox("Backup failed. Error: " & ex.Message & vbCrLf & vbCrLf & "Please ensure the application has permission to write to the selected folder and that no other process is using the database.", MsgBoxStyle.Critical, "Backup Error")
            Return False
        End Try
    End Function

    ' --- ADD THIS NEW FUNCTION to your Utilities Module ---
    ' Restores the database from a specified backup file. THIS IS DESTRUCTIVE.
    Public Function RestoreDatabase(ByVal backupFilePath As String) As Boolean
        Dim dbName As String = "CarRental"

        ' This complex query is necessary to force the database offline, restore it, and bring it back online.
        Dim query As String = "ALTER DATABASE [" & dbName & "] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; " &
                              "RESTORE DATABASE [" & dbName & "] FROM DISK = @path WITH FILE = 1, NOUNLOAD, REPLACE, STATS = 5; " &
                              "ALTER DATABASE [" & dbName & "] SET MULTI_USER;"

        connection.Parameters.Clear()
        connection.AddParam("@path", backupFilePath)

        Try
            ' Just like backup, restore must be run from the 'master' database.
            Dim masterConnString As String = "Server=.\SQLEXPRESS; Database=master; Trusted_Connection=True;"
            Using masterConnection As New SqlConnection(masterConnString)
                masterConnection.Open()
                Dim command As New SqlCommand(query, masterConnection)
                command.Parameters.AddWithValue("@path", backupFilePath)
                command.ExecuteNonQuery()
                masterConnection.Close()
            End Using
            Return True
        Catch ex As Exception
            MsgBox("Restore failed. Error: " & ex.Message & vbCrLf & vbCrLf & "Please ensure the backup file is valid and that the application is not currently connected to the database.", MsgBoxStyle.Critical, "Restore Error")
            Return False
        End Try
    End Function
End Module
