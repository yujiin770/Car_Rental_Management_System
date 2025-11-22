Imports System.Data.SqlClient
Imports MessagingToolkit.QRCode.Codec
Imports System.Drawing.Printing
Public Class FrmNewRental
    Public Property RentalUUID As String



    Private Sub lblBtn_minimize_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Main.WindowState = FormWindowState.Minimized
    End Sub

    Dim toggle As Boolean
    Private Sub btnToggle_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        toggle = Not toggle

        If toggle Then

        End If
        Me.MainPanel.Controls.Clear()
        NewRentalCustomer.TopLevel = False
        NewRentalCustomer.Dock = DockStyle.Fill
        Me.MainPanel.Controls.Add(NewRentalCustomer)
        NewRentalCustomer.Show()
    End Sub

    Private Sub FrmNewRental_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load

        ' Initialize child forms only once
        InitializeChildForm(NewRentalCustomer)
        InitializeChildForm(NewRentalVehicle)

        ' Show customer form by default
        ShowChildForm(NewRentalCustomer)
    End Sub

    Private Sub InitializeChildForm(ByVal frm As Form)
        frm.TopLevel = False
        frm.Dock = DockStyle.Fill
        If Not Me.MainPanel.Controls.Contains(frm) Then
            Me.MainPanel.Controls.Add(frm)
        End If
        frm.Hide()
    End Sub

    Private Sub ShowChildForm(ByVal frm As Form)
        ' Hide all others
        For Each c As Control In Me.MainPanel.Controls
            If TypeOf c Is Form Then CType(c, Form).Hide()
        Next
        frm.Show()
        frm.BringToFront()
    End Sub

    Private Sub FrmNewRental_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.VisibleChanged
        ' Sync DateTimePickers with current time
        dtpStartDate.Value = Main.manilaTime
        dtpEndDate.Value = Main.manilaTime

        NewRentalCustomer.TopLevel = False
        NewRentalCustomer.Dock = DockStyle.Fill
        NewRentalVehicle.TopLevel = False
        NewRentalVehicle.Dock = DockStyle.Fill
        Me.MainPanel.Controls.Add(NewRentalCustomer)
        Me.MainPanel.Controls.Add(NewRentalVehicle)
        NewRentalCustomer.Show()
        NewRentalVehicle.Show()
        RestartCarRental()
    End Sub



    Private Sub CalculateRental()
        Try
            ' Ensure start date is not after end date
            If dtpEndDate.Value < dtpStartDate.Value Then
                dtpEndDate.Value = dtpStartDate.Value
            End If

            ' Calculate rental duration in days
            Dim duration As Integer = (dtpEndDate.Value.Date - dtpStartDate.Value.Date).Days + 1 ' Include start day
            lblRentalDuration.Text = duration.ToString()

            ' Get cost per day from NewRentalVehicle.lblRate
            Dim costPerDay As Decimal = 0D
            Decimal.TryParse(NewRentalVehicle.lblRate.Text, costPerDay)
            lblCost.Text = "₱ " & costPerDay.ToString("F2") ' show rate per day

            ' Get down payment
            Dim costDownPayment As Decimal = 0D
            If Not Decimal.TryParse(txtDownpayment.Text, costDownPayment) Then
                costDownPayment = 0D
            End If
            lblDownpayment.Text = "₱ " & costDownPayment.ToString("F2") ' show down payment

            ' Calculate total cost (include down payment)
            Dim totalCost As Decimal = costDownPayment ' you can add other fees if needed
            lblTotalCost.Text = "₱ " & totalCost.ToString("F2") ' show total cost with 2 decimals

        Catch ex As Exception
            MessageBox.Show("Error calculating rental: " & ex.Message)
        End Try
    End Sub



    Private Sub dtpStartDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpStartDate.ValueChanged
        CalculateRental()
    End Sub

    Private Sub dtpEndDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpEndDate.ValueChanged
        CalculateRental()
    End Sub

    Private Sub btnClear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClear.Click
        groupConfirm.Enabled = False
        RestartCarRental()
    End Sub

    Sub RestartCarRental()
        NewRentalCustomer.clearCustomerText()
        NewRentalVehicle.clearVehicleText()
        NewRentalCustomer.customerPicked = False
        NewRentalVehicle.vehicleChosen = False
        NewRentalCustomer.Enabled = True
        NewRentalCustomer.btnEditCustomers.Enabled = True
        NewRentalVehicle.Enabled = True
        NewRentalVehicle.btnView.Enabled = False

        NewRentalVehicle.cmbDriverType.SelectedIndex = -1
        NewRentalCustomer.txtCustomerId.Text = "" : NewRentalVehicle.txtVehicleId.Text = ""
        lblCost.Text = "₱ 0.00" : lblRentalDuration.Text = "0" : lblTotalCost.Text = "₱ 0.00" : lblDownpayment.Text = "₱ 0.00" : txtDownpayment.Clear()
        btnContinue.Enabled = True

        NewRentalCustomer.txtCustomerId.Enabled = True
        NewRentalCustomer.btnQRFind.Enabled = True
        NewRentalCustomer.btnShowFace.Enabled = False
        NewRentalCustomer.btnShowID.Enabled = False
        NewRentalVehicle.txtVehicleId.Enabled = True

        timerHide.Start()
    End Sub

    Private Sub btnContinue_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnContinue.Click
        If Not NewRentalCustomer.customerPicked Or Not NewRentalVehicle.vehicleChosen Then
            MsgBox("Please select a Customer and Vehicle before proceeding to payment.", MsgBoxStyle.Information, "Unable to continue")
            Exit Sub
        End If
        If NewRentalVehicle.cmbDriverType.SelectedIndex = -1 Then
            MessageBox.Show("Please select a Driver Type for Vehicle before you proceed.")
            Exit Sub
        End If
        groupConfirm.Visible = False
        groupConfirm.Enabled = False
        NewRentalCustomer.Enabled = False
        NewRentalVehicle.Enabled = False

        NewRentalCustomer.txtCustomerId.Enabled = False
        NewRentalCustomer.btnQRFind.Enabled = False
        NewRentalVehicle.txtVehicleId.Enabled = False

        btnContinue.Enabled = False
        groupConfirm.Enabled = True
        transitionSlide.ShowSync(groupConfirm)
        CalculateRental()
    End Sub

    Private Sub timerHide_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles timerHide.Tick
        transitionSlide.HideSync(groupConfirm)
        groupConfirm.Enabled = False
        NewRentalCustomer.txtCustomerId.Text = FrmCustomers2.customerID
        If Not FrmCustomers2.customerID = "" Then NewRentalCustomer.QRFind_Process()
        timerHide.Stop()
    End Sub

    Private Sub txtDownpayment_KeyPress(ByVal sender As Object, ByVal e As KeyPressEventArgs)
        Dim txt As Guna.UI2.WinForms.Guna2TextBox = CType(sender, Guna.UI2.WinForms.Guna2TextBox)

        ' Allow digits, one decimal point, and control keys (Backspace, etc.)
        If Not Char.IsControl(e.KeyChar) AndAlso
           Not Char.IsDigit(e.KeyChar) AndAlso
           (e.KeyChar <> "."c) Then
            e.Handled = True
            Return
        End If

        ' Allow only one decimal point
        If e.KeyChar = "."c AndAlso txt.Text.Contains(".") Then
            e.Handled = True
            Return
        End If

        ' Limit to two decimal places
        If txt.Text.Contains(".") Then
            Dim decimalIndex As Integer = txt.Text.IndexOf(".")
            Dim decimals As String = txt.Text.Substring(decimalIndex + 1)
            ' Block input if already 2 digits after decimal and cursor is at the end
            If txt.SelectionStart > decimalIndex AndAlso decimals.Length >= 2 AndAlso Not Char.IsControl(e.KeyChar) Then
                e.Handled = True
            End If
        End If
    End Sub


    Private Sub txtDownpayment_TextChanged(ByVal sender As Object, ByVal e As EventArgs) Handles txtDownpayment.TextChanged
        ' Remove any non-numeric characters (allowing decimal point)
        Dim tb As Guna.UI.WinForms.GunaTextBox = DirectCast(sender, Guna.UI.WinForms.GunaTextBox)
        Dim newText As String = ""

        For Each ch As Char In tb.Text
            If Char.IsDigit(ch) OrElse ch = "."c Then
                newText &= ch
            End If
        Next

        ' Prevent multiple decimal points
        Dim firstDecimal As Integer = newText.IndexOf("."c)
        If firstDecimal >= 0 Then
            Dim parts() As String = newText.Split("."c)
            newText = parts(0) & "." & String.Join("", parts.Skip(1))
        End If

        ' Only update text if it changed
        If tb.Text <> newText Then
            Dim selStart As Integer = tb.SelectionStart - (tb.Text.Length - newText.Length)
            tb.Text = newText
            tb.SelectionStart = Math.Max(0, selStart)
        End If

        CalculateRental()
    End Sub


    Public Sub timerSuccess_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles timerSuccess.Tick
        ScanSuccess.Hide()
        Main.Enabled = True
        Main.BringToFront()
        timerSuccess.Stop()
    End Sub

    Private Sub btnShowReceipt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnShowReceipt.Click
        ' Ask user if they want to preview/print the receipt
        If MessageBox.Show("Do you want to preview/print the receipt for this transaction?", "Receipt", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

            ' --- Optional: Set custom paper size for receipt ---
            PrintReceiptDocument.DefaultPageSettings.Margins = New Printing.Margins(0, 0, 0, 0)
            PrintReceiptDocument.DefaultPageSettings.PaperSize = New Printing.PaperSize("58mm Receipt", 228, 600)
            ' Show print preview
            PrintReceiptPreviewDialog.Document = PrintReceiptDocument
            PrintReceiptPreviewDialog.ShowDialog()
        End If
    End Sub

    Private Sub btnCheckout_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnCheckout.Click
        Try
            ' --- Validation ---
            If String.IsNullOrWhiteSpace(NewRentalCustomer.txtCustomerId.Text) Then
                MsgBox("Customer ID is missing.", MsgBoxStyle.Exclamation) : Exit Sub
            End If
            If String.IsNullOrWhiteSpace(NewRentalVehicle.txtVehicleId.Text) Then
                MsgBox("Vehicle ID is missing.", MsgBoxStyle.Exclamation) : Exit Sub
            End If
            If dtpStartDate.Value > dtpEndDate.Value Then
                MsgBox("Start Date cannot be after End Date.", MsgBoxStyle.Exclamation) : Exit Sub
            End If
            If lblTotalCost.Text = "" Then
                MsgBox("Please select Start and End Date for Rental.", MsgBoxStyle.Exclamation) : Exit Sub
            End If
            If cmbPayment.SelectedIndex = -1 Then
                MsgBox("Please select a payment method.", MsgBoxStyle.Exclamation) : Exit Sub
            End If

            Dim customerId As Integer, carId As Integer, employeeId As Integer

            Using conn As New SqlConnection(connString)
                conn.Open()

                ' --- Get customer_id ---
                Using cmdCust As New SqlCommand("SELECT customer_id FROM Customers WHERE uuid=@uuid", conn)
                    cmdCust.Parameters.AddWithValue("@uuid", NewRentalCustomer.txtCustomerId.Text.Trim())
                    Dim result = cmdCust.ExecuteScalar()
                    If result Is Nothing Then MsgBox("Customer not found.", MsgBoxStyle.Exclamation) : Exit Sub
                    customerId = Convert.ToInt32(result)
                End Using

                ' --- Get car_id and status ---
                Dim carStatus As String = ""
                Using cmdCar As New SqlCommand("SELECT car_id, status FROM Cars WHERE vehicle_uuid=@vehicle_uuid", conn)
                    cmdCar.Parameters.AddWithValue("@vehicle_uuid", NewRentalVehicle.txtVehicleId.Text.Trim())
                    Using reader = cmdCar.ExecuteReader()
                        If reader.Read() Then
                            carId = Convert.ToInt32(reader("car_id"))
                            carStatus = reader("status").ToString()
                        Else
                            MsgBox("Vehicle not found.", MsgBoxStyle.Exclamation) : Exit Sub
                        End If
                    End Using
                End Using

                Select Case carStatus
                    Case "Rented"
                        MsgBox("This vehicle is already rented.", MsgBoxStyle.Exclamation) : Exit Sub
                    Case "Maintenance"
                        MsgBox("This vehicle is under maintenance.", MsgBoxStyle.Exclamation) : Exit Sub
                End Select

                ' --- Get employee_id ---
                Using cmdEmp As New SqlCommand("SELECT employee_id FROM Employees WHERE email=@Email", conn)
                    cmdEmp.Parameters.AddWithValue("@Email", Main.lblEmail.Text.Trim())
                    Dim result = cmdEmp.ExecuteScalar()
                    If result Is Nothing Then MsgBox("Employee not found.", MsgBoxStyle.Exclamation) : Exit Sub
                    employeeId = Convert.ToInt32(result)
                End Using

                ' --- Rental calculation ---
                Dim rentStart As DateTime = dtpStartDate.Value
                Dim rentEnd As DateTime = dtpEndDate.Value
                Dim totalDays As Integer = (rentEnd.Date - rentStart.Date).Days + 1
                If totalDays <= 0 Then totalDays = 1

                Dim ratePerDay As Decimal = Decimal.Parse(NewRentalVehicle.lblRate.Text.Replace("₱", "").Trim())
                Dim downPayment As Decimal = 0D
                Decimal.TryParse(txtDownpayment.Text.Replace("₱", "").Trim(), downPayment)

                Dim rentalCost As Decimal = totalDays * ratePerDay
                If downPayment > rentalCost Then MsgBox("Down Payment cannot exceed total rental amount.", MsgBoxStyle.Exclamation) : Exit Sub

                Dim totalCost As Decimal = rentalCost + downPayment

                ' --- Insert Rental and get UUID ---
                Dim insertQuery As String =
                    "INSERT INTO Rentals (customer_id, car_id, employee_id, rent_start, rent_end, rate_per_day, total_cost, status, driver_type, down_payment, created_at, updated_at) " &
                    "OUTPUT INSERTED.rental_uuid " &
                    "VALUES (@customer_id, @car_id, @employee_id, @rent_start, @rent_end, @rate_per_day, @total_cost, @status, @driver_type, @down_payment, GETDATE(), GETDATE())"

                Using cmd As New SqlCommand(insertQuery, conn)
                    cmd.Parameters.AddWithValue("@customer_id", customerId)
                    cmd.Parameters.AddWithValue("@car_id", carId)
                    cmd.Parameters.AddWithValue("@employee_id", employeeId)
                    cmd.Parameters.AddWithValue("@rent_start", rentStart)
                    cmd.Parameters.AddWithValue("@rent_end", rentEnd)
                    cmd.Parameters.AddWithValue("@rate_per_day", ratePerDay)
                    cmd.Parameters.AddWithValue("@total_cost", totalCost)
                    cmd.Parameters.AddWithValue("@status", "Active")
                    cmd.Parameters.AddWithValue("@driver_type", NewRentalVehicle.cmbDriverType.Text)
                    cmd.Parameters.AddWithValue("@down_payment", downPayment)
                    RentalUUID = cmd.ExecuteScalar().ToString()
                End Using

                ' --- Update vehicle status ---
                Using cmdUpdate As New SqlCommand("UPDATE Cars SET status='Rented' WHERE car_id=@car_id", conn)
                    cmdUpdate.Parameters.AddWithValue("@car_id", carId)
                    cmdUpdate.ExecuteNonQuery()
                End Using

                conn.Close()
            End Using
            NotificationCardManager.ShowNotification(Me, "New Vehicle Rented", "Customer, " & NewRentalCustomer.lblFullName.Text & " , rented a vehicle of " & NewRentalVehicle.lblModel.Text.Trim() & " (" & NewRentalVehicle.lblYear.Text.Trim() & "), Proceesses By " & Main.lblEmail.Text.Trim(), , , My.Resources.car_rental, Main.manilaTime, "private", , )
            MsgBox("Rental added successfully and vehicle status updated.", MsgBoxStyle.Information)

            ' --- Ask to show receipt ---
            If MsgBox("Would you like to see the receipt?", MsgBoxStyle.Question + MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                ' Set RentalUUID for QR code
                Me.RentalUUID = RentalUUID

                ' Optional: set custom paper size
                PrintReceiptDocument.DefaultPageSettings.Margins = New Printing.Margins(0, 0, 0, 0)
                PrintReceiptDocument.DefaultPageSettings.PaperSize = New Printing.PaperSize("58mm Receipt", 228, 600)
                ' Show print preview
                PrintReceiptPreviewDialog.Document = PrintReceiptDocument
                PrintReceiptPreviewDialog.ShowDialog()
            End If


            RestartCarRental()

        Catch ex As Exception
            MsgBox("Error adding rental: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    ' --- New Rental - Receipt printing ---
    Private Sub PrintReceiptDocument_PrintPage(ByVal sender As Object, ByVal e As Printing.PrintPageEventArgs) Handles PrintReceiptDocument.PrintPage
        Using titleFont As New Font("Consolas", 10, FontStyle.Bold),
              bodyFont As New Font("Consolas", 8, FontStyle.Regular)

            Dim yPos As Single = 10
            Dim leftMargin As Single = 10
            Dim lineSpacing As Single = bodyFont.GetHeight(e.Graphics) + 3
            Dim lineSeparator As String = New String("-"c, 34)
            Dim rightMargin As Single = e.PageBounds.Width - 10
            ' --- HEADER ---
            Dim headerText As String = "CM BIG BIKE and Car Rental"
            Dim textSize As SizeF = e.Graphics.MeasureString(headerText, titleFont)
            Dim xPos As Single = (e.PageBounds.Width - textSize.Width) / 2
            e.Graphics.DrawString(headerText, titleFont, Brushes.Black, xPos, yPos)
            yPos += titleFont.GetHeight(e.Graphics)

            ' Address
            Dim headerAddress As String = "CM Car Rental, 456 Rizal Ave., Valenzuela City, 12345"
            Dim addressRect As New RectangleF(leftMargin, yPos, e.PageBounds.Width - 2 * leftMargin, bodyFont.GetHeight(e.Graphics) * 2)
            e.Graphics.DrawString(headerAddress, bodyFont, Brushes.Black, addressRect)
            yPos += addressRect.Height

            ' Contact
            Dim headerContact As String = "Contact: (63+) 0976-260-7481"
            textSize = e.Graphics.MeasureString(headerContact, bodyFont)
            xPos = (e.PageBounds.Width - textSize.Width) / 2
            e.Graphics.DrawString(headerContact, bodyFont, Brushes.Black, xPos, yPos)
            yPos += bodyFont.GetHeight(e.Graphics) + 5

            ' --- DATE ---
            e.Graphics.DrawString("Date: " & DateTime.Now.ToString("MM/dd/yyyy hh:mm tt"), bodyFont, Brushes.Black, leftMargin, yPos)
            yPos += lineSpacing
            e.Graphics.DrawString(lineSeparator, bodyFont, Brushes.Black, leftMargin, yPos)
            yPos += lineSpacing

            ' --- CUSTOMER & VEHICLE ---
            Dim customerUUID As String = NewRentalCustomer.txtCustomerId.Text
            Dim vehicleUUID As String = NewRentalVehicle.txtVehicleId.Text

            Dim customerID As String = "N/A"
            Dim vehicleID As String = "N/A"

            Try
                Using conn As New SqlConnection(connString)
                    conn.Open()

                    ' --- Get Customer ID ---
                    Using cmd As New SqlCommand("SELECT customer_id FROM customers WHERE uuid = @uuid", conn)
                        cmd.Parameters.AddWithValue("@uuid", customerUUID)
                        Dim result As Object = cmd.ExecuteScalar()
                        If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                            customerID = result.ToString()
                        End If
                    End Using

                    ' --- Get Vehicle ID ---
                    Using cmd As New SqlCommand("SELECT car_id FROM cars WHERE vehicle_uuid = @uuid", conn)
                        cmd.Parameters.AddWithValue("@uuid", vehicleUUID)
                        Dim result As Object = cmd.ExecuteScalar()
                        If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                            vehicleID = result.ToString()
                        End If
                    End Using
                End Using
            Catch ex As Exception
                MsgBox("Error fetching IDs: " & ex.Message, MsgBoxStyle.Critical)
            End Try

            ' --- DRAW ON RECEIPT ---
            Dim customerText As String = "Customer UUID: " & customerUUID & " (" & customerID & ")"
            Dim customerRect As New RectangleF(leftMargin, yPos, e.PageBounds.Width - 2 * leftMargin, bodyFont.GetHeight(e.Graphics) * 2)
            e.Graphics.DrawString(customerText, bodyFont, Brushes.Black, customerRect)
            yPos += customerRect.Height

            Dim vehicleText As String = "Vehicle UUID: " & vehicleUUID & " (" & vehicleID & ")"
            Dim vehicleRect As New RectangleF(leftMargin, yPos, e.PageBounds.Width - 2 * leftMargin, bodyFont.GetHeight(e.Graphics) * 2)
            e.Graphics.DrawString(vehicleText, bodyFont, Brushes.Black, vehicleRect)
            yPos += vehicleRect.Height

            e.Graphics.DrawString(lineSeparator, bodyFont, Brushes.Black, leftMargin, yPos)
            yPos += lineSpacing

            ' --- CUSTOMER & VEHICLE ---
            e.Graphics.DrawString("Customer:", bodyFont, Brushes.Black, leftMargin, yPos)
            xPos = rightMargin - e.Graphics.MeasureString(NewRentalCustomer.lblFullName.Text, bodyFont).Width
            e.Graphics.DrawString(NewRentalCustomer.lblFullName.Text, bodyFont, Brushes.Black, xPos, yPos)
            yPos += lineSpacing

            e.Graphics.DrawString("License No.:", bodyFont, Brushes.Black, leftMargin, yPos)
            xPos = rightMargin - e.Graphics.MeasureString(NewRentalCustomer.lblLicenseNo.Text, bodyFont).Width
            e.Graphics.DrawString(NewRentalCustomer.lblLicenseNo.Text, bodyFont, Brushes.Black, xPos, yPos)
            yPos += lineSpacing

            e.Graphics.DrawString("Vehicle:", bodyFont, Brushes.Black, leftMargin, yPos)
            xPos = rightMargin - e.Graphics.MeasureString(NewRentalVehicle.lblModel.Text, bodyFont).Width
            e.Graphics.DrawString(NewRentalVehicle.lblModel.Text, bodyFont, Brushes.Black, xPos, yPos)
            yPos += lineSpacing

            e.Graphics.DrawString("Plate No:", bodyFont, Brushes.Black, leftMargin, yPos)
            xPos = rightMargin - e.Graphics.MeasureString(NewRentalVehicle.lblPlate.Text, bodyFont).Width
            e.Graphics.DrawString(NewRentalVehicle.lblPlate.Text, bodyFont, Brushes.Black, xPos, yPos)
            yPos += lineSpacing

            e.Graphics.DrawString(lineSeparator, bodyFont, Brushes.Black, leftMargin, yPos)
            yPos += lineSpacing

            ' --- VEHICLE RENT ---
            e.Graphics.DrawString("Rate/Day: " & lblCost.Text, bodyFont, Brushes.Black, leftMargin, yPos)
            yPos += lineSpacing
            e.Graphics.DrawString("Fuel Type: " & NewRentalVehicle.lblFuel.Text, bodyFont, Brushes.Black, leftMargin, yPos)
            yPos += lineSpacing
            e.Graphics.DrawString("Rental Duration: " & lblRentalDuration.Text & " day(s)", bodyFont, Brushes.Black, leftMargin, yPos)
            yPos += lineSpacing
            e.Graphics.DrawString("Driver Type: " & NewRentalVehicle.cmbDriverType.Text, bodyFont, Brushes.Black, leftMargin, yPos)
            yPos += lineSpacing
            e.Graphics.DrawString("Down Payment: " & lblDownpayment.Text, bodyFont, Brushes.Black, leftMargin, yPos)
            yPos += lineSpacing
            e.Graphics.DrawString(lineSeparator, bodyFont, Brushes.Black, leftMargin, yPos)
            yPos += lineSpacing


            ' --- TOTAL ---
            e.Graphics.DrawString("Total: " & lblTotalCost.Text, titleFont, Brushes.Black, leftMargin, yPos)
            yPos += titleFont.GetHeight(e.Graphics)
            e.Graphics.DrawString(lineSeparator, bodyFont, Brushes.Black, leftMargin, yPos)
            yPos += lineSpacing

            ' --- QR CODE ---
            Dim qrSize As Single = 80
            xPos = (e.PageBounds.Width - qrSize) / 2

            ' Draw placeholder square
            e.Graphics.DrawRectangle(Pens.Black, xPos, yPos, qrSize, qrSize)

            ' Draw QR code if RentalUUID exists
            If Not String.IsNullOrEmpty(RentalUUID) Then
                Dim qrEncoder As New MessagingToolkit.QRCode.Codec.QRCodeEncoder()
                qrEncoder.QRCodeScale = 6
                qrEncoder.QRCodeErrorCorrect = MessagingToolkit.QRCode.Codec.QRCodeEncoder.ERROR_CORRECTION.M

                Dim qrImg As Bitmap = qrEncoder.Encode(RentalUUID)
                e.Graphics.DrawImage(qrImg, xPos, yPos, qrSize, qrSize)
            End If

            yPos += qrSize + 5

            ' --- QR Description ---
            Dim qrDescription As String =
                "Scan this QR code upon returning the vehicle. It contains rental details for quick check-in, " &
                "vehicle status update, and verification of customer and transaction information."

            ' Measure the text height dynamically
            Dim descSize As SizeF = e.Graphics.MeasureString(qrDescription, bodyFont, CInt(e.PageBounds.Width - 2 * leftMargin))
            Dim descRect As New RectangleF(leftMargin, yPos, e.PageBounds.Width - 2 * leftMargin, descSize.Height)

            e.Graphics.DrawString(qrDescription, bodyFont, Brushes.Black, descRect)
            yPos += descRect.Height + lineSpacing


            ' --- THANK YOU ---
            textSize = e.Graphics.MeasureString("Thank you!", bodyFont)
            xPos = (e.PageBounds.Width - textSize.Width) / 2
            e.Graphics.DrawString("Thank you!", bodyFont, Brushes.Black, xPos, yPos)
            yPos += lineSpacing

            e.Graphics.DrawString(lineSeparator, bodyFont, Brushes.Black, leftMargin, yPos)
            yPos += lineSpacing

            PrintReceiptDocument.DefaultPageSettings.PaperSize = New Printing.PaperSize("58mm Receipt", 228, 600)
        End Using
    End Sub





End Class
