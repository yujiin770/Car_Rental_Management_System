' Add this import for printing functionality
Imports System.Drawing.Printing
Imports System.Data.SqlClient
Public Class FrmReports
    Private currentRow As Integer = 0
    ' List to hold fetched rentals
    Private rentalsList As New List(Of Rental)
    Private currentRentalForPrint As Rental
    ' UUID of the rental selected for printing
    Private selectedRentalUUID As String = ""
    ' Printing objects (separate for clarity)


    ' Track the current report type (Daily, Weekly, Monthly, Yearly)
    Private currentReportType As String = ""

    ' Track the current rental type for printing ("New" or "Returned")
    Private currentRentalType As String = ""


    ' Declare at the top of the form
    Private panelBitmap As Bitmap

    ' Track which mode we are printing
    Private printMode As String = "" ' "Rental" or "Report"

    ' For report printing
    Private printRowIndex As Integer = 0
    Private printPageNumber As Integer = 1
    Private printColumnWidths() As Integer

    Private WithEvents PrintNewRentalDocument As New Printing.PrintDocument
    Private WithEvents PrintReturnedRentalDocument As New Printing.PrintDocument
    ' Printing objects
    Private WithEvents PrintReceiptDocument As New Printing.PrintDocument
    Private PrintReceiptPreviewDialog As New PrintPreviewDialog

    Private controlToPrint As Bitmap
    Private WithEvents PrintPanelDocument As New Printing.PrintDocument

    Private Sub lblBtn_minimize_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Main.WindowState = FormWindowState.Minimized
    End Sub



    Private Sub PrintNewRentalDocument_PrintPage(ByVal sender As Object, ByVal e As Printing.PrintPageEventArgs) Handles PrintNewRentalDocument.PrintPage
        Dim rental As Rental = currentRentalForPrint
        If rental Is Nothing Then
            MsgBox("Rental data is missing.", MsgBoxStyle.Exclamation)
            Return
        End If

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
                        Dim customerGuid As Guid
                        If Guid.TryParse(customerUUID, customerGuid) Then
                            cmd.Parameters.Add("@uuid", SqlDbType.UniqueIdentifier).Value = customerGuid
                        Else
                            cmd.Parameters.Add("@uuid", SqlDbType.UniqueIdentifier).Value = Guid.Empty
                        End If

                        Dim result As Object = cmd.ExecuteScalar()
                        If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                            customerID = result.ToString()
                        Else
                            customerID = "N/A"
                        End If
                    End Using

                    ' --- Get Vehicle ID ---
                    Using cmd As New SqlCommand("SELECT car_id FROM cars WHERE vehicle_uuid = @uuid", conn)
                        Dim vehicleGuid As Guid
                        If Guid.TryParse(vehicleUUID, vehicleGuid) Then
                            cmd.Parameters.Add("@uuid", SqlDbType.UniqueIdentifier).Value = vehicleGuid
                        Else
                            cmd.Parameters.Add("@uuid", SqlDbType.UniqueIdentifier).Value = Guid.Empty
                        End If

                        Dim result As Object = cmd.ExecuteScalar()
                        If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                            vehicleID = result.ToString()
                        Else
                            vehicleID = "N/A"
                        End If
                    End Using
                End Using

            Catch ex As Exception
                MsgBox("Error fetching IDs: " & ex.Message, MsgBoxStyle.Critical)
            End Try

            ' --- FETCH CUSTOMER & VEHICLE UUIDS ---

            Try
                Using con As New SqlConnection(connString)
                    con.Open()

                    Dim query As String =
                        "SELECT c.uuid AS customer_uuid, v.vehicle_uuid AS vehicle_uuid " &
                        "FROM Rentals r " &
                        "INNER JOIN Customers c ON r.customer_id = c.customer_id " &
                        "INNER JOIN Cars v ON r.car_id = v.car_id " &
                        "WHERE r.rental_uuid = @uuid"

                    Using cmd As New SqlCommand(query, con)
                        cmd.Parameters.AddWithValue("@uuid", rental.RentalUUID)

                        Using rdr As SqlDataReader = cmd.ExecuteReader()
                            If rdr.Read() Then
                                customerUUID = If(IsDBNull(rdr("customer_uuid")), "N/A", rdr("customer_uuid").ToString())
                                vehicleUUID = If(IsDBNull(rdr("vehicle_uuid")), "N/A", rdr("vehicle_uuid").ToString())
                            End If
                        End Using
                    End Using
                End Using
            Catch ex As Exception
                MsgBox("Error loading UUIDs: " & ex.Message, MsgBoxStyle.Critical)
            End Try

            ' --- DRAW ON RECEIPT ---
            Dim customerText As String = "Customer UUID: " & customerUUID & " (" & rental.CustomerID & ")"
            Dim customerRect As New RectangleF(leftMargin, yPos, e.PageBounds.Width - 2 * leftMargin, bodyFont.GetHeight(e.Graphics) * 2)
            e.Graphics.DrawString(customerText, bodyFont, Brushes.Black, customerRect)
            yPos += customerRect.Height

            Dim vehicleText As String = "Vehicle UUID: " & vehicleUUID & " (" & rental.CarID & ")"
            Dim vehicleRect As New RectangleF(leftMargin, yPos, e.PageBounds.Width - 2 * leftMargin, bodyFont.GetHeight(e.Graphics) * 2)
            e.Graphics.DrawString(vehicleText, bodyFont, Brushes.Black, vehicleRect)
            yPos += vehicleRect.Height

            e.Graphics.DrawString(lineSeparator, bodyFont, Brushes.Black, leftMargin, yPos)
            yPos += lineSpacing


            ' --- CUSTOMER & VEHICLE INFO FROM DATABASE ---
            Dim customerName As String = "N/A"
            Dim licenseNo As String = "N/A"
            Dim vehicleModel As String = "N/A"
            Dim plateNo As String = "N/A"

            Try
                Using conn As New SqlConnection(connString)
                    conn.Open()

                    ' 🧩 Use RentalsUsed, Customers, and Cars (verify names in your DB)
                    Dim sql As String =
                        "SELECT c.first_name, c.last_name, c.license_no, v.model, v.plate_no " &
                        "FROM Rentals r " &
                        "INNER JOIN Customers c ON r.customer_id = c.customer_id " &
                        "INNER JOIN Cars v ON r.car_id = v.car_id " &
                        "WHERE r.rental_uuid = @uuid"

                    Using cmd As New SqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@uuid", currentRentalForPrint.RentalUUID)

                        Using reader As SqlDataReader = cmd.ExecuteReader()
                            If reader.Read() Then
                                customerName = reader("first_name").ToString() & " " & reader("last_name").ToString()
                                licenseNo = reader("license_no").ToString()
                                vehicleModel = reader("model").ToString()
                                plateNo = reader("plate_no").ToString()
                            Else
                                MsgBox("⚠️ No matching record found for UUID: " & currentRentalForPrint.RentalUUID)
                            End If
                        End Using
                    End Using
                End Using
            Catch ex As Exception
                MsgBox("Error loading customer/vehicle data: " & ex.Message, MsgBoxStyle.Critical)
            End Try

            ' --- DRAW CUSTOMER & VEHICLE DETAILS ON RECEIPT ---
            e.Graphics.DrawString("Customer:", bodyFont, Brushes.Black, leftMargin, yPos)
            xPos = rightMargin - e.Graphics.MeasureString(customerName, bodyFont).Width
            e.Graphics.DrawString(customerName, bodyFont, Brushes.Black, xPos, yPos)
            yPos += lineSpacing

            e.Graphics.DrawString("License No.:", bodyFont, Brushes.Black, leftMargin, yPos)
            xPos = rightMargin - e.Graphics.MeasureString(licenseNo, bodyFont).Width
            e.Graphics.DrawString(licenseNo, bodyFont, Brushes.Black, xPos, yPos)
            yPos += lineSpacing

            e.Graphics.DrawString("Vehicle:", bodyFont, Brushes.Black, leftMargin, yPos)
            xPos = rightMargin - e.Graphics.MeasureString(vehicleModel, bodyFont).Width
            e.Graphics.DrawString(vehicleModel, bodyFont, Brushes.Black, xPos, yPos)
            yPos += lineSpacing

            e.Graphics.DrawString("Plate No.:", bodyFont, Brushes.Black, leftMargin, yPos)
            xPos = rightMargin - e.Graphics.MeasureString(plateNo, bodyFont).Width
            e.Graphics.DrawString(plateNo, bodyFont, Brushes.Black, xPos, yPos)
            yPos += lineSpacing


            e.Graphics.DrawString(lineSeparator, bodyFont, Brushes.Black, leftMargin, yPos)
            yPos += lineSpacing

            ' --- CUSTOMER & VEHICLE ---
            Dim fuelType As String = "N/A"

            Try
                Using conn As New SqlConnection(connString)
                    conn.Open()
                    Using cmd As New SqlCommand("SELECT fuel_type FROM Cars WHERE car_id = @car_id", conn)
                        cmd.Parameters.AddWithValue("@car_id", rental.CarID)
                        Dim result As Object = cmd.ExecuteScalar()
                        If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                            fuelType = result.ToString()
                        End If
                    End Using
                End Using
            Catch ex As Exception
                MsgBox("Error fetching fuel type: " & ex.Message, MsgBoxStyle.Critical)
            End Try

            ' --- Draw fuel type on receipt ---
            e.Graphics.DrawString("Fuel Type: " & fuelType, bodyFont, Brushes.Black, leftMargin, yPos)
            yPos += lineSpacing

            e.Graphics.DrawString("Rate/Day: ₱ " & rental.RatePerDay.ToString("F2"), bodyFont, Brushes.Black, leftMargin, yPos)
            yPos += lineSpacing
            e.Graphics.DrawString("Rental Duration: " & rental.TotalDays & " day(s)", bodyFont, Brushes.Black, leftMargin, yPos)
            yPos += lineSpacing
            e.Graphics.DrawString("Driver Type: " & rental.DriverType, bodyFont, Brushes.Black, leftMargin, yPos)
            yPos += lineSpacing
            e.Graphics.DrawString("Down Payment: ₱ " & rental.DownPayment.ToString("F2"), bodyFont, Brushes.Black, leftMargin, yPos)
            yPos += lineSpacing
            e.Graphics.DrawString(lineSeparator, bodyFont, Brushes.Black, leftMargin, yPos)
            yPos += lineSpacing

            ' --- TOTAL ---
            e.Graphics.DrawString("Total: ₱ " & rental.DownPayment.ToString("F2"), titleFont, Brushes.Black, leftMargin, yPos)
            yPos += titleFont.GetHeight(e.Graphics)
            e.Graphics.DrawString(lineSeparator, bodyFont, Brushes.Black, leftMargin, yPos)
            yPos += lineSpacing

            ' --- QR CODE ---
            Dim qrSize As Single = 80
            xPos = (e.PageBounds.Width - qrSize) / 2
            Dim qrEncoder As New MessagingToolkit.QRCode.Codec.QRCodeEncoder()
            qrEncoder.QRCodeScale = 6
            qrEncoder.QRCodeErrorCorrect = MessagingToolkit.QRCode.Codec.QRCodeEncoder.ERROR_CORRECTION.M
            Dim qrImg As Bitmap = qrEncoder.Encode(rental.RentalUUID)
            e.Graphics.DrawImage(qrImg, xPos, yPos, qrSize, qrSize)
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
            Dim thankYou As String = "Thank you!"
            textSize = e.Graphics.MeasureString(thankYou, bodyFont)
            xPos = (e.PageBounds.Width - textSize.Width) / 2
            e.Graphics.DrawString(thankYou, bodyFont, Brushes.Black, xPos, yPos)
            yPos += lineSpacing

            e.Graphics.DrawString(lineSeparator, bodyFont, Brushes.Black, leftMargin, yPos)
            yPos += lineSpacing
        End Using
    End Sub

    Private Sub PrintReturnedRentalDocument_PrintPage(ByVal sender As Object, ByVal e As Printing.PrintPageEventArgs) Handles PrintReturnedRentalDocument.PrintPage
        Dim rental As Rental = currentRentalForPrint
        If rental Is Nothing Then
            MsgBox("Rental data is missing.", MsgBoxStyle.Exclamation)
            Return
        End If

        Using titleFont As New Font("Consolas", 10, FontStyle.Bold),
             headerFont As New Font("Consolas", 9, FontStyle.Bold),
              bodyFont As New Font("Consolas", 8, FontStyle.Regular),
              smallFont As New Font("Consolas", 7, FontStyle.Regular)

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
            Try
                Using conn As New SqlConnection(connString)
                    conn.Open()

                    ' --- Get Customer Info ---
                    Dim customerName As String = "N/A"
                    Using cmd As New SqlCommand("SELECT first_name + ' ' + last_name AS full_name FROM Customers WHERE customer_id = @cid", conn)
                        cmd.Parameters.AddWithValue("@cid", rental.CustomerID)
                        Dim result As Object = cmd.ExecuteScalar()
                        If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                            customerName = result.ToString()
                        End If
                    End Using

                    ' --- Get Vehicle Info ---
                    Dim vehicleModel As String = "N/A"
                    Dim vehiclePlate As String = "N/A"
                    Using cmd As New SqlCommand("SELECT model, year, plate_no FROM Cars WHERE car_id = @carid", conn)
                        cmd.Parameters.AddWithValue("@carid", rental.CarID)
                        Using reader As SqlDataReader = cmd.ExecuteReader()
                            If reader.Read() Then
                                vehicleModel = reader("model").ToString() & " (" & reader("year").ToString() & ")"
                                vehiclePlate = reader("plate_no").ToString()
                            End If
                        End Using
                    End Using

                    ' --- DRAW ON RECEIPT ---
                    e.Graphics.DrawString("Customer:", bodyFont, Brushes.Black, leftMargin, yPos)
                    xPos = rightMargin - e.Graphics.MeasureString(customerName, bodyFont).Width
                    e.Graphics.DrawString(customerName, bodyFont, Brushes.Black, xPos, yPos)
                    yPos += lineSpacing

                    e.Graphics.DrawString("Vehicle:", bodyFont, Brushes.Black, leftMargin, yPos)
                    xPos = rightMargin - e.Graphics.MeasureString(vehicleModel, bodyFont).Width
                    e.Graphics.DrawString(vehicleModel, bodyFont, Brushes.Black, xPos, yPos)
                    yPos += lineSpacing

                    e.Graphics.DrawString("Plate No:", bodyFont, Brushes.Black, leftMargin, yPos)
                    xPos = rightMargin - e.Graphics.MeasureString(vehiclePlate, bodyFont).Width
                    e.Graphics.DrawString(vehiclePlate, bodyFont, Brushes.Black, xPos, yPos)
                    yPos += lineSpacing

                    e.Graphics.DrawString(lineSeparator, bodyFont, Brushes.Black, leftMargin, yPos)
                    yPos += lineSpacing

                End Using
            Catch ex As Exception
                MsgBox("Error loading customer/vehicle data: " & ex.Message, MsgBoxStyle.Critical)
            End Try


            ' --- ITEMIZED CHARGES ---
            Dim items As New Dictionary(Of String, Decimal) From {
     {"Base Rental", rental.BaseRental},
     {"Late Fee", rental.LateFee},
     {"Fuel Refill Fee", rental.FuelRefillFee},
     {"Damage Fee", rental.DamageFee}
 }


                Dim baseTotal As Decimal = 0D
            For Each kvp In items
                e.Graphics.DrawString(kvp.Key & ":", bodyFont, Brushes.Black, leftMargin, yPos)
                xPos = rightMargin - e.Graphics.MeasureString("₱ " & kvp.Value.ToString("N2"), bodyFont).Width
                e.Graphics.DrawString("₱ " & kvp.Value.ToString("N2"), bodyFont, Brushes.Black, xPos, yPos)
                yPos += lineSpacing
                baseTotal += kvp.Value
            Next

                ' --- Down Payment ---
                Dim downPaymentVal As Decimal = Decimal.Parse(rental.DownPayment)
                e.Graphics.DrawString("Down Payment:", bodyFont, Brushes.Black, leftMargin, yPos)
                xPos = rightMargin - e.Graphics.MeasureString("- ₱ " & downPaymentVal.ToString("N2"), bodyFont).Width
                e.Graphics.DrawString("- ₱ " & downPaymentVal.ToString("N2"), bodyFont, Brushes.Black, xPos, yPos)
                yPos += lineSpacing
                Dim baseNet As Decimal = baseTotal - downPaymentVal
                e.Graphics.DrawString("Base Total:", headerFont, Brushes.Black, leftMargin, yPos)
                xPos = rightMargin - e.Graphics.MeasureString("₱ " & baseNet.ToString("N2"), headerFont).Width
                e.Graphics.DrawString("₱ " & baseNet.ToString("N2"), headerFont, Brushes.Black, xPos, yPos)
                yPos += lineSpacing
                e.Graphics.DrawString(lineSeparator, bodyFont, Brushes.Black, leftMargin, yPos)
                yPos += lineSpacing


                ' --- TAX & TOTAL ---
                Dim vat As Decimal = baseNet * 0.12D
                Dim subtotal As Decimal = baseNet
                Dim total As Decimal = baseNet - vat

                ' Subtotal
                e.Graphics.DrawString("Subtotal:", bodyFont, Brushes.Black, leftMargin, yPos)
                xPos = rightMargin - e.Graphics.MeasureString("₱ " & subtotal.ToString("N2"), bodyFont).Width
                e.Graphics.DrawString("₱ " & subtotal.ToString("N2"), bodyFont, Brushes.Black, xPos, yPos)
                yPos += lineSpacing

                ' VAT (negative)
                e.Graphics.DrawString("VAT 12%:", bodyFont, Brushes.Black, leftMargin, yPos)
                xPos = rightMargin - e.Graphics.MeasureString("- ₱ " & vat.ToString("N2"), bodyFont).Width
                e.Graphics.DrawString("- ₱ " & vat.ToString("N2"), bodyFont, Brushes.Black, xPos, yPos)
                yPos += lineSpacing

                ' Total
                e.Graphics.DrawString("Total:", headerFont, Brushes.Black, leftMargin, yPos)
                xPos = rightMargin - e.Graphics.MeasureString("₱ " & total.ToString("N2"), headerFont).Width
                e.Graphics.DrawString("₱ " & total.ToString("N2"), headerFont, Brushes.Black, xPos, yPos)
                yPos += lineSpacing

                e.Graphics.DrawString(lineSeparator, bodyFont, Brushes.Black, leftMargin, yPos)
                yPos += lineSpacing

                ' --- AMOUNT PAID & CHANGE ---
                Dim amountPaidVal As Decimal
            If Not Decimal.TryParse(rental.AmountPaid, amountPaidVal) Then
                amountPaidVal = 0D ' default if invalid input
            End If

                Dim change As Decimal = amountPaidVal - total

                e.Graphics.DrawString("Amount Paid:", bodyFont, Brushes.Black, leftMargin, yPos)
                xPos = rightMargin - e.Graphics.MeasureString("₱ " & amountPaidVal.ToString("N2"), bodyFont).Width
                e.Graphics.DrawString("₱ " & amountPaidVal.ToString("N2"), bodyFont, Brushes.Black, xPos, yPos)
                yPos += lineSpacing

                e.Graphics.DrawString("Change:", bodyFont, Brushes.Black, leftMargin, yPos)
                xPos = rightMargin - e.Graphics.MeasureString("₱ " & change.ToString("N2"), bodyFont).Width
                e.Graphics.DrawString("₱ " & change.ToString("N2"), bodyFont, Brushes.Black, xPos, yPos)
                yPos += lineSpacing

                e.Graphics.DrawString(lineSeparator, bodyFont, Brushes.Black, leftMargin, yPos)
                yPos += lineSpacing

                ' --- NOTES ---
            Dim notesText As String = rental.Notes
                If notesText <> "" Then
                    notesText &= ", change to return: ₱ " & Math.Abs(change).ToString("N2")
                Else
                    notesText = "Change to return: ₱ " & Math.Abs(change).ToString("N2")
            End If

            e.Graphics.DrawString("Notes:", bodyFont, Brushes.Black, leftMargin, yPos)
            yPos += lineSpacing
            e.Graphics.DrawString(rental.Notes, bodyFont, Brushes.Black, New RectangleF(leftMargin, yPos, e.PageBounds.Width - 2 * leftMargin, 50))
            yPos += e.Graphics.MeasureString(notesText, bodyFont, CInt(e.PageBounds.Width - 2 * leftMargin)).Height + lineSpacing

                ' --- PROCESSED BY ---
                Dim processedName As String = ""
                Using conn As New SqlConnection(connString)
                    Using cmd As New SqlCommand("SELECT name FROM Employees WHERE email=@Email", conn)
                        cmd.Parameters.AddWithValue("@Email", Main.lblEmail.Text.Trim())
                        conn.Open()
                        Using reader = cmd.ExecuteReader()
                            If reader.Read() Then processedName = reader("name").ToString()
                        End Using
                        conn.Close()
                    End Using
                End Using
                e.Graphics.DrawString("Processed By: " & vbCrLf & processedName & " (" & Main.lblEmail.Text & ")", smallFont, Brushes.Black, leftMargin, yPos)
                yPos += smallFont.GetHeight(e.Graphics) + lineSpacing

                ' --- THANK YOU ---
                Dim thankYou As String = "Thank you!"
                textSize = e.Graphics.MeasureString(thankYou, bodyFont)
                xPos = (e.PageBounds.Width - textSize.Width) / 2
                e.Graphics.DrawString(thankYou, bodyFont, Brushes.Black, xPos, yPos)
                yPos += lineSpacing

                e.Graphics.DrawString(lineSeparator, bodyFont, Brushes.Black, leftMargin, yPos)
                yPos += lineSpacing
        End Using
    End Sub

    Private Sub PrintControl(ByVal ctrl As Control)
        Try
            ' Create a bitmap of the control (gunaPanel)
            Dim bmp As New Bitmap(ctrl.Width, ctrl.Height)
            ctrl.DrawToBitmap(bmp, New Rectangle(0, 0, ctrl.Width, ctrl.Height))

            ' Assign the bitmap to be printed
            controlToPrint = bmp

            ' Show print preview
            Dim preview As New PrintPreviewDialog()
            preview.Document = PrintPanelDocument
            preview.PrintPreviewControl.Zoom = 1.0
            preview.ShowDialog()

        Catch ex As Exception
            MsgBox("Error printing panel: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    ' DAILY REPORT
    Private Sub btnDaily_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnDaily.Click
        Dim today As Date = DateTime.Now.Date
        currentReportType = "DailyReport"
        printMode = "Report"
        LoadReportByDateRange(today, today, "Daily")
        ShowReportPreviewInPanel(PrintDocument1)
        lblMessage.Visible = False
    End Sub

    ' WEEKLY REPORT
    Private Sub btnWeekly_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnWeekly.Click
        Dim today As Date = DateTime.Now.Date
        Dim offset As Integer = If(today.DayOfWeek = DayOfWeek.Sunday, -6, DayOfWeek.Monday - today.DayOfWeek)
        Dim startOfWeek As Date = today.AddDays(offset)
        Dim endOfWeek As Date = startOfWeek.AddDays(6)
        currentReportType = "WeeklyReport"
        printMode = "Report"
        LoadReportByDateRange(startOfWeek, endOfWeek, "Weekly")
        ShowReportPreviewInPanel(PrintDocument1)
        lblMessage.Visible = False
    End Sub

    ' MONTHLY REPORT
    Private Sub btnMonthly_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnMonthly.Click
        Dim today As Date = DateTime.Now.Date
        Dim startOfMonth As Date = New Date(today.Year, today.Month, 1)
        Dim endOfMonth As Date = startOfMonth.AddMonths(1).AddDays(-1)
        currentReportType = "MonthlyReport"
        printMode = "Report"
        LoadReportByDateRange(startOfMonth, endOfMonth, "Monthly")
        ShowReportPreviewInPanel(PrintDocument1)
        lblMessage.Visible = False
    End Sub

    ' YEARLY REPORT
    Private Sub btnYearly_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnYearly.Click
        Dim today As Date = DateTime.Now.Date
        Dim startOfYear As Date = New Date(today.Year, 1, 1)
        Dim endOfYear As Date = New Date(today.Year, 12, 31)
        currentReportType = "YearlyReport"
        printMode = "Report"
        LoadReportByDateRange(startOfYear, endOfYear, "Yearly")
        ShowReportPreviewInPanel(PrintDocument1)
        lblMessage.Visible = False
    End Sub


  



    Private Sub LoadReportByDateRange(ByVal startDate As Date, ByVal endDate As Date, ByVal reportType As String)
        Dim dt As New DataTable()

        Using conn As New SqlConnection(connString)
            conn.Open()

            ' Fetch rentals and total revenue
            Dim sql As String =
    "SELECT DISTINCT rental_id, rental_uuid, customer_id, car_id, total_cost AS total_revenue " &
    "FROM RentalsUsed " &
    "WHERE CAST(rent_end AS DATE) BETWEEN @startDate AND @endDate " &
    "ORDER BY rental_id ASC"


            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@startDate", startDate)
                cmd.Parameters.AddWithValue("@endDate", endDate)

                Using adapter As New SqlDataAdapter(cmd)
                    adapter.Fill(dt)
                End Using
            End Using
        End Using

        ' --- Calculate grand total ---
        Dim totalRevenue As Decimal = 0
        For Each row As DataRow In dt.Rows
            totalRevenue += If(IsDBNull(row("total_revenue")), 0D, Convert.ToDecimal(row("total_revenue")))
        Next

        ' --- Add a safe TOTAL row ---
        Dim totalRow As DataRow = dt.NewRow()
        totalRow("rental_id") = DBNull.Value                 ' Keep original int column empty
        totalRow("rental_uuid") = DBNull.Value              ' Keep UUID empty
        totalRow("customer_id") = DBNull.Value
        totalRow("car_id") = DBNull.Value
        totalRow("total_revenue") = totalRevenue
        dt.Rows.Add(totalRow)

        dgvReport.DataSource = dt

        ' Optional: create a display column for rental_id for TOTAL
        If Not dgvReport.Columns.Contains("rental_id_display") Then
            Dim col As New DataGridViewTextBoxColumn With {
                .Name = "rental_id_display",
                .HeaderText = "Rental ID",
                .ReadOnly = True
            }
            dgvReport.Columns.Insert(0, col)
        End If

        ' Populate rental_id_display
        For Each row As DataGridViewRow In dgvReport.Rows
            If row.Cells("rental_id").Value Is DBNull.Value Then
                row.Cells("rental_id_display").Value = "TOTAL"
            Else
                row.Cells("rental_id_display").Value = row.Cells("rental_id").Value
            End If
        Next

        ' Format total_revenue column
        If dgvReport.Columns.Contains("total_revenue") Then
            dgvReport.Columns("total_revenue").DefaultCellStyle.Format = "N2"
            dgvReport.Columns("total_revenue").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        End If
        dgvReport.Columns("rental_id_display").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
    End Sub





    ' ==== COMMON FUNCTION ====
    Private Sub LoadReport(ByVal query As String)
        Using conn As New SqlConnection(connString)
            Using cmd As New SqlCommand(query, conn)
                Using adapter As New SqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)

                    If dt.Rows.Count = 0 Then
                        ' Option 1: show placeholder label
                        lblMessage.Visible = True
                        dgvReport.DataSource = Nothing
                    Else
                        ' Option 2: hide label and show data
                        lblMessage.Visible = False
                        dgvReport.DataSource = dt
                    End If
                End Using
            End Using
        End Using
    End Sub


    ' ==== CUSTOM RANGE REPORT WITH VALIDATION ====
    Private Sub btnConfirm_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        ' Get values from DateTimePickers
        Dim startDate As DateTime = dtpStart.Value.Date
        Dim endDate As DateTime = dtpEnd.Value.Date

        ' ==== VALIDATIONS ====
        ' 1. Start date must not be after end date
        If endDate < startDate Then
            MessageBox.Show("End date cannot be earlier than Start date.", "Invalid Date Range", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' 2. Prevent future dates (optional, remove if not needed)
        If endDate > DateTime.Now.Date Then
            MessageBox.Show("End date cannot be in the future.", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' 3. Optional: prevent empty range (start = end)
        If startDate = endDate Then
            Dim result = MessageBox.Show("Start and End date are the same. Do you want to continue?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.No Then
                Exit Sub
            End If
        End If

        ' ==== SQL QUERY ====
        Dim query As String = "SELECT return_id AS [Return ID], CAST(return_date AS DATE) AS [Return Date], total_amount AS [Total Revenue] FROM ReturnedCars WHERE CAST(return_date AS DATE) BETWEEN @StartDate AND @EndDate ORDER BY [Return Date]"

        ' ==== EXECUTE QUERY ====
        Using conn As New SqlConnection(connString)
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@StartDate", startDate)
                cmd.Parameters.AddWithValue("@EndDate", endDate)

                Using adapter As New SqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)

                    ' Validation: No data found
                    If dt.Rows.Count = 0 Then
                        lblMessage.Visible = True
                    Else
                        lblMessage.Visible = False
                    End If

                    dgvReport.DataSource = dt
                End Using
            End Using
        End Using
        groupTableReport.Text = "Table Report > Customize Date Range"
    End Sub



    Private Sub btnPrint_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnPrint.Click
        If dgvReport.Rows.Count = 0 Then
            MsgBox("No data to print.", MsgBoxStyle.Information)
            Return
        End If

        Select Case printMode
            Case "Rental"
                ' --- Prepare rental object from current row ---
                Dim row As DataGridViewRow = dgvReport.CurrentRow
                If row Is Nothing Then
                    MsgBox("No rental selected.", MsgBoxStyle.Information)
                    Return
                End If

                Dim rental As New Rental
                If currentRentalType = "New" Then
                    rental.RentalUUID = row.Cells("RentalUUID").Value.ToString()
                    rental.CustomerID = row.Cells("CustomerID").Value.ToString()
                    rental.CarID = row.Cells("CarID").Value.ToString()
                    rental.TotalDays = Convert.ToInt32(row.Cells("TotalDays").Value)
                    rental.RatePerDay = Convert.ToDecimal(row.Cells("RatePerDay").Value)
                    rental.Status = row.Cells("Status").Value.ToString()
                    rental.DriverType = row.Cells("DriverType").Value.ToString()
                    rental.DownPayment = Convert.ToDecimal(row.Cells("DownPayment").Value)
                    rental.EmployeeID = Convert.ToInt32(row.Cells("EmployeeID").Value)
                    rental.TotalCost = Convert.ToDecimal(row.Cells("TotalCost").Value)

                    PrintPreviewDialog1.Document = PrintNewRentalDocument

                ElseIf currentRentalType = "Returned" Then
                    rental.RentalUUID = row.Cells("RentalUUID").Value.ToString()
                    rental.CustomerID = row.Cells("CustomerID").Value.ToString()
                    rental.CarID = row.Cells("CarID").Value.ToString()
                    rental.TotalDays = Convert.ToInt32(row.Cells("TotalDays").Value)
                    rental.RatePerDay = Convert.ToDecimal(row.Cells("RatePerDay").Value)
                    rental.Status = row.Cells("Status").Value.ToString()
                    rental.DriverType = row.Cells("DriverType").Value.ToString()
                    rental.DownPayment = Convert.ToDecimal(row.Cells("DownPayment").Value)
                    rental.EmployeeID = Convert.ToInt32(row.Cells("EmployeeID").Value)
                    rental.TotalCost = Convert.ToDecimal(row.Cells("TotalCost").Value)
                    rental.BaseRental = If(IsDBNull(row.Cells("BaseRental").Value), 0D, Convert.ToDecimal(row.Cells("BaseRental").Value))
                    rental.LateFee = If(IsDBNull(row.Cells("LateFee").Value), 0D, Convert.ToDecimal(row.Cells("LateFee").Value))
                    rental.FuelRefillFee = If(IsDBNull(row.Cells("FuelRefillFee").Value), 0D, Convert.ToDecimal(row.Cells("FuelRefillFee").Value))
                    rental.DamageFee = If(IsDBNull(row.Cells("DamageFee").Value), 0D, Convert.ToDecimal(row.Cells("DamageFee").Value))
                    rental.AmountPaid = If(IsDBNull(row.Cells("AmountPaid").Value), 0D, Convert.ToDecimal(row.Cells("AmountPaid").Value))
                    rental.Notes = If(dgvReport.Columns.Contains("Notes") AndAlso Not IsDBNull(row.Cells("Notes").Value), row.Cells("Notes").Value.ToString(), "")

                    PrintPreviewDialog1.Document = PrintReturnedRentalDocument
                End If

            Case "Report"
                ' --- Reset row index for report printing ---
                printRowIndex = 0
                PrintPreviewDialog1.Document = PrintDocument1
        End Select

        ' --- Show Print Preview ---
        PrintPreviewDialog1.ShowDialog()
    End Sub






    Private Sub PrintGunaPanelReport(ByVal panel As Guna.UI2.WinForms.Guna2Panel)
        Dim bmp As New Bitmap(panel.Width, panel.Height)
        panel.DrawToBitmap(bmp, New Rectangle(0, 0, panel.Width, panel.Height))
        PrintDocument1.Print() ' hook PrintDocument1_PrintPage to draw bmp
    End Sub


    ' This event is raised for each page that needs to be printed.
    Private Sub PrintPanelDocument_PrintPage(ByVal sender As Object, ByVal e As Printing.PrintPageEventArgs) Handles PrintPanelDocument.PrintPage
        If controlToPrint IsNot Nothing Then
            Dim scale As Single = Math.Min(e.PageBounds.Width / controlToPrint.Width, e.PageBounds.Height / controlToPrint.Height)
            Dim newWidth As Integer = CInt(controlToPrint.Width * scale)
            Dim newHeight As Integer = CInt(controlToPrint.Height * scale)
            e.Graphics.DrawImage(controlToPrint, 0, 0, newWidth, newHeight)
        End If
    End Sub
    '------------------------ New Rentals ------------------------
    Private Sub btnSelectNewRental_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnSelectNewRental.Click
        Try
            selectedRentalUUID = ""
            rentalsList.Clear()
            printMode = "Rental"
            currentRentalType = "New"
            currentReportType = "NewRental"
            lblMessage.Visible = False

            Dim dt As New DataTable()
            Using conn As New SqlConnection(connString)
                conn.Open()
                ' Clean column names using AS
                Dim sql As String = "SELECT r.rental_uuid AS RentalUUID, r.rental_id AS RentalID, " &
                                    "c.customer_id AS CustomerID, c.first_name + ' ' + c.last_name AS CustomerName, " &
                                    "r.car_id AS CarID, ca.model + ' (' + CAST(ca.year AS VARCHAR(4)) + ')' AS VehicleName, " &
                                    "CAST(r.total_days AS INT) AS TotalDays, r.rate_per_day AS RatePerDay, " &
                                    "r.status AS Status, r.driver_type AS DriverType, r.down_payment AS DownPayment, r.employee_id AS EmployeeID, r.total_cost AS TotalCost " &
                                    "FROM Rentals r " &
                                    "INNER JOIN customers c ON r.customer_id = c.customer_id " &
                                    "INNER JOIN cars ca ON r.car_id = ca.car_id " &
                                    "WHERE r.status='Active' " &
                                    "ORDER BY r.rental_id ASC"

                Using cmd As New SqlCommand(sql, conn)
                    Using adapter As New SqlDataAdapter(cmd)
                        adapter.Fill(dt)
                        If dt.Rows.Count = 0 Then
                            MsgBox("No new rentals found.", MsgBoxStyle.Information)
                            Return
                        End If
                    End Using
                End Using
                conn.Close()
            End Using

            dgvReport.DataSource = dt

            ' --- Display only selected columns ---
            Dim visibleColumns As String() = {"RentalID", "CustomerName", "VehicleName", "TotalDays", "RatePerDay", "TotalCost"}
            For Each col As DataGridViewColumn In dgvReport.Columns
                col.Visible = visibleColumns.Contains(col.Name)
                Select Case col.Name
                    Case "RentalID" : col.Width = 50
                    Case "CustomerName", "VehicleName" : col.Width = 150
                    Case "TotalCost", "RatePerDay" : col.Width = 80
                    Case "TotalDays" : col.Width = 50
                End Select
            Next

            ' --- Prepare first rental for receipt ---
            Dim firstRow As DataGridViewRow = dgvReport.Rows(0)
            Dim rental As New Rental With {
                .RentalUUID = firstRow.Cells("RentalUUID").Value.ToString(),
                .CustomerID = firstRow.Cells("CustomerID").Value.ToString(),
                .CarID = firstRow.Cells("CarID").Value.ToString(),
                .TotalDays = Convert.ToInt32(firstRow.Cells("TotalDays").Value),
                .RatePerDay = Convert.ToDecimal(firstRow.Cells("RatePerDay").Value),
                .Status = firstRow.Cells("Status").Value.ToString(),
                .DriverType = firstRow.Cells("DriverType").Value.ToString(),
                .DownPayment = Convert.ToDecimal(firstRow.Cells("DownPayment").Value),
                .EmployeeID = Convert.ToInt32(firstRow.Cells("EmployeeID").Value),
                .TotalCost = Convert.ToDecimal(firstRow.Cells("TotalCost").Value)
            }

            selectedRentalUUID = rental.RentalUUID
            currentRentalType = "New"
            PrepareNewRentalReceipt(rental)

        Catch ex As Exception
            MsgBox("Error fetching new rentals: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    '------------------------ Returned Rentals ------------------------
    Private Sub btnSelectReturnedRental_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnSelectReturnedRental.Click
        Try
            selectedRentalUUID = ""
            rentalsList.Clear()
            printMode = "Rental"
            currentRentalType = "Returned"
            currentReportType = "ReturnedRental"
            lblMessage.Visible = False

            Dim dt As New DataTable()
            Using conn As New SqlConnection(connString)
                conn.Open()
                ' Clean column names using AS
                Dim sql As String = "SELECT ru.rental_uuid AS RentalUUID, ru.rental_id AS RentalID, " &
                                    "c.customer_id AS CustomerID, c.first_name + ' ' + c.last_name AS CustomerName, " &
                                    "ru.car_id AS CarID, ca.model + ' (' + CAST(ca.year AS VARCHAR(4)) + ')' AS VehicleName, " &
                                    "CAST(ru.total_days AS INT) AS TotalDays, ru.rate_per_day AS RatePerDay, ru.total_cost AS TotalCost, " &
                                    "ru.status AS Status, ru.driver_type AS DriverType, ru.down_payment AS DownPayment, ru.employee_id AS EmployeeID, " &
                                    "ru.base_rental AS BaseRental, ru.late_fee AS LateFee, ru.fuel_refill_fee AS FuelRefillFee, ru.damage_fee AS DamageFee, ru.notes AS Notes, ru.amount_paid AS AmountPaid " &
                                    "FROM RentalsUsed ru " &
                                    "INNER JOIN customers c ON ru.customer_id = c.customer_id " &
                                    "INNER JOIN cars ca ON ru.car_id = ca.car_id " &
                                    "ORDER BY ru.rental_id DESC"

                Using cmd As New SqlCommand(sql, conn)
                    Using adapter As New SqlDataAdapter(cmd)
                        adapter.Fill(dt)
                        If dt.Rows.Count = 0 Then
                            MsgBox("No returned rentals found.", MsgBoxStyle.Information)
                            Return
                        End If
                    End Using
                End Using
                conn.Close()
            End Using

            dgvReport.DataSource = dt

            ' --- Display only selected columns ---
            Dim visibleColumns As String() = {"RentalID", "CustomerName", "VehicleName", "TotalDays", "RatePerDay", "TotalCost"}
            For Each col As DataGridViewColumn In dgvReport.Columns
                col.Visible = visibleColumns.Contains(col.Name)
                Select Case col.Name
                    Case "RentalID" : col.Width = 50
                    Case "CustomerName", "VehicleName" : col.Width = 150
                    Case "TotalCost", "RatePerDay" : col.Width = 80
                    Case "TotalDays" : col.Width = 50
                End Select
            Next

            ' --- Prepare first returned rental for receipt ---
            Dim firstRow As DataGridViewRow = dgvReport.Rows(0)
            Dim rental As New Rental With {
                .RentalUUID = firstRow.Cells("RentalUUID").Value.ToString(),
                .CustomerID = firstRow.Cells("CustomerID").Value.ToString(),
                .CarID = firstRow.Cells("CarID").Value.ToString(),
                .TotalDays = Convert.ToInt32(firstRow.Cells("TotalDays").Value),
                .RatePerDay = Convert.ToDecimal(firstRow.Cells("RatePerDay").Value),
                .Status = firstRow.Cells("Status").Value.ToString(),
                .DriverType = firstRow.Cells("DriverType").Value.ToString(),
                .DownPayment = Convert.ToDecimal(firstRow.Cells("DownPayment").Value),
                .EmployeeID = Convert.ToInt32(firstRow.Cells("EmployeeID").Value),
                .TotalCost = Convert.ToDecimal(firstRow.Cells("TotalCost").Value),
                .BaseRental = If(IsDBNull(firstRow.Cells("BaseRental").Value), 0D, Convert.ToDecimal(firstRow.Cells("BaseRental").Value)),
                .LateFee = If(IsDBNull(firstRow.Cells("LateFee").Value), 0D, Convert.ToDecimal(firstRow.Cells("LateFee").Value)),
                .FuelRefillFee = If(IsDBNull(firstRow.Cells("FuelRefillFee").Value), 0D, Convert.ToDecimal(firstRow.Cells("FuelRefillFee").Value)),
                .DamageFee = If(IsDBNull(firstRow.Cells("DamageFee").Value), 0D, Convert.ToDecimal(firstRow.Cells("DamageFee").Value)),
                .AmountPaid = If(IsDBNull(firstRow.Cells("AmountPaid").Value), 0D, Convert.ToDecimal(firstRow.Cells("AmountPaid").Value))
            }

            selectedRentalUUID = rental.RentalUUID
            currentRentalType = "Returned"
            PrepareReturnedRentalReceipt(rental)

        Catch ex As Exception
            MsgBox("Error fetching returned rentals: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub



    ' --- Validate date range on Start Date change ---
    Private Sub dtpStart2_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpStart.ValueChanged
        If dtpEnd.Value.Date < dtpStart.Value.Date Then
            MessageBox.Show("Start Date cannot be later than End Date.", "Invalid Date Range", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            dtpStart.Value = dtpEnd.Value.Date ' Reset start date to end date
        End If
    End Sub

    ' --- Validate date range on End Date change ---
    Private Sub dtpEnd2_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpEnd.ValueChanged
        If dtpEnd.Value.Date < dtpStart.Value.Date Then
            'MessageBox.Show("End Date cannot be earlier than Start Date.", "Invalid Date Range", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            dtpEnd.Value = dtpStart.Value.Date ' Reset end date to start date
        End If
    End Sub

    Private Sub dgvReport_CellClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs) Handles dgvReport.CellClick
        If e.RowIndex < 0 Then Return

        Dim row As DataGridViewRow = dgvReport.Rows(e.RowIndex)
        Dim rental As New Rental

        Try
            If currentReportType = "NewRental" OrElse String.IsNullOrEmpty(currentReportType) Then
                ' --- From Rentals table ---
                rental.RentalUUID = If(dgvReport.Columns.Contains("RentalUUID") AndAlso Not IsDBNull(row.Cells("RentalUUID").Value), row.Cells("RentalUUID").Value.ToString(), "")
                rental.CustomerID = If(dgvReport.Columns.Contains("CustomerID") AndAlso Not IsDBNull(row.Cells("CustomerID").Value), row.Cells("CustomerID").Value.ToString(), "")
                rental.CarID = If(dgvReport.Columns.Contains("CarID") AndAlso Not IsDBNull(row.Cells("CarID").Value), row.Cells("CarID").Value.ToString(), "")
                rental.RentStart = If(dgvReport.Columns.Contains("RentStart") AndAlso Not IsDBNull(row.Cells("RentStart").Value), Convert.ToDateTime(row.Cells("RentStart").Value), DateTime.MinValue)
                rental.RentEnd = If(dgvReport.Columns.Contains("RentEnd") AndAlso Not IsDBNull(row.Cells("RentEnd").Value), Convert.ToDateTime(row.Cells("RentEnd").Value), DateTime.MinValue)
                rental.RatePerDay = If(dgvReport.Columns.Contains("RatePerDay") AndAlso Not IsDBNull(row.Cells("RatePerDay").Value), Convert.ToDecimal(row.Cells("RatePerDay").Value), 0D)
                rental.Status = If(dgvReport.Columns.Contains("Status") AndAlso Not IsDBNull(row.Cells("Status").Value), row.Cells("Status").Value.ToString(), "")
                rental.DriverType = If(dgvReport.Columns.Contains("DriverType") AndAlso Not IsDBNull(row.Cells("DriverType").Value), row.Cells("DriverType").Value.ToString(), "")
                rental.DownPayment = If(dgvReport.Columns.Contains("DownPayment") AndAlso Not IsDBNull(row.Cells("DownPayment").Value), Convert.ToDecimal(row.Cells("DownPayment").Value), 0D)
                rental.EmployeeID = If(dgvReport.Columns.Contains("EmployeeID") AndAlso Not IsDBNull(row.Cells("EmployeeID").Value), Convert.ToInt32(row.Cells("EmployeeID").Value), 0)
                rental.TotalCost = If(dgvReport.Columns.Contains("TotalCost") AndAlso Not IsDBNull(row.Cells("TotalCost").Value), Convert.ToDecimal(row.Cells("TotalCost").Value), 0D)
                rental.TotalDays = If(dgvReport.Columns.Contains("TotalDays") AndAlso Not IsDBNull(row.Cells("TotalDays").Value), Convert.ToInt32(row.Cells("TotalDays").Value), 0)


                PrepareNewRentalReceipt(rental)

            ElseIf currentReportType = "ReturnedRental" Then
                ' --- From RentalsUsed table ---
                rental.RentalUUID = If(dgvReport.Columns.Contains("RentalUUID") AndAlso Not IsDBNull(row.Cells("RentalUUID").Value), row.Cells("RentalUUID").Value.ToString(), "")
                rental.CustomerID = If(dgvReport.Columns.Contains("CustomerID") AndAlso Not IsDBNull(row.Cells("CustomerID").Value), row.Cells("CustomerID").Value.ToString(), "")
                rental.CarID = If(dgvReport.Columns.Contains("CarID") AndAlso Not IsDBNull(row.Cells("CarID").Value), row.Cells("CarID").Value.ToString(), "")
                rental.RentStart = If(dgvReport.Columns.Contains("RentStart") AndAlso Not IsDBNull(row.Cells("RentStart").Value), Convert.ToDateTime(row.Cells("RentStart").Value), DateTime.MinValue)
                rental.RentEnd = If(dgvReport.Columns.Contains("RentEnd") AndAlso Not IsDBNull(row.Cells("RentEnd").Value), Convert.ToDateTime(row.Cells("RentEnd").Value), DateTime.MinValue)
                rental.TotalDays = If(dgvReport.Columns.Contains("TotalDays") AndAlso Not IsDBNull(row.Cells("TotalDays").Value), Convert.ToInt32(row.Cells("TotalDays").Value), 0)
                rental.BaseRental = If(dgvReport.Columns.Contains("BaseRental") AndAlso Not IsDBNull(row.Cells("BaseRental").Value), Convert.ToDecimal(row.Cells("BaseRental").Value), 0D)
                rental.LateFee = If(dgvReport.Columns.Contains("LateFee") AndAlso Not IsDBNull(row.Cells("LateFee").Value), Convert.ToDecimal(row.Cells("LateFee").Value), 0D)
                rental.FuelRefillFee = If(dgvReport.Columns.Contains("FuelRefillFee") AndAlso Not IsDBNull(row.Cells("FuelRefillFee").Value), Convert.ToDecimal(row.Cells("FuelRefillFee").Value), 0D)
                rental.DamageFee = If(dgvReport.Columns.Contains("DamageFee") AndAlso Not IsDBNull(row.Cells("DamageFee").Value), Convert.ToDecimal(row.Cells("DamageFee").Value), 0D)
                rental.AmountPaid = If(dgvReport.Columns.Contains("AmountPaid") AndAlso Not IsDBNull(row.Cells("AmountPaid").Value), Convert.ToDecimal(row.Cells("AmountPaid").Value), 0D)
                rental.RatePerDay = If(dgvReport.Columns.Contains("RatePerDay") AndAlso Not IsDBNull(row.Cells("RatePerDay").Value), Convert.ToDecimal(row.Cells("RatePerDay").Value), 0D)
                rental.Status = If(dgvReport.Columns.Contains("Status") AndAlso Not IsDBNull(row.Cells("Status").Value), row.Cells("Status").Value.ToString(), "")
                rental.DriverType = If(dgvReport.Columns.Contains("DriverType") AndAlso Not IsDBNull(row.Cells("DriverType").Value), row.Cells("DriverType").Value.ToString(), "")
                rental.DownPayment = If(dgvReport.Columns.Contains("DownPayment") AndAlso Not IsDBNull(row.Cells("DownPayment").Value), Convert.ToDecimal(row.Cells("DownPayment").Value), 0D)
                rental.EmployeeID = If(dgvReport.Columns.Contains("EmployeeID") AndAlso Not IsDBNull(row.Cells("EmployeeID").Value), Convert.ToInt32(row.Cells("EmployeeID").Value), 0)
                rental.TotalDays = If(dgvReport.Columns.Contains("TotalDays") AndAlso Not IsDBNull(row.Cells("TotalDays").Value), Convert.ToInt32(row.Cells("TotalDays").Value), 0)
                rental.Notes = If(dgvReport.Columns.Contains("Notes") AndAlso Not IsDBNull(row.Cells("Notes").Value), row.Cells("Notes").Value.ToString(), "")


                PrepareReturnedRentalReceipt(rental)
            End If

        Catch ex As Exception
            MsgBox("Error selecting rental: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub









    Private Sub ShowReceiptInPanel(ByVal printDoc As Printing.PrintDocument)
        Try
            ' Clear previous controls inside the panel
            gunaPanel.Controls.Clear()

            ' Create a new PrintPreviewControl
            Dim preview As New PrintPreviewControl()
            preview.Document = printDoc
            preview.Dock = DockStyle.Fill
            preview.Zoom = 1.0
            preview.BackColor = Color.White

            ' Add it to the panel
            gunaPanel.Controls.Add(preview)

        Catch ex As Exception
            MsgBox("Error displaying receipt: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub PrepareNewRentalReceipt(ByVal rental As Rental)
        If rental Is Nothing Then
            MsgBox("Rental not found.", MsgBoxStyle.Exclamation)
            Return
        End If
        currentRentalForPrint = rental

        ' --- CALCULATE APPROXIMATE RECEIPT HEIGHT ---
        Dim bodyFont As New Font("Consolas", 8, FontStyle.Regular)
        Dim titleFont As New Font("Consolas", 10, FontStyle.Bold)

        Dim lineCount As Integer = 12 + 7 + 3 ' header + customer info + total/QR
        Dim lineHeight As Integer = CInt(bodyFont.GetHeight() + 3)
        Dim qrHeight As Integer = 80 + 5
        Dim requiredHeight As Integer = lineCount * lineHeight + qrHeight + 50

        PrintNewRentalDocument.DefaultPageSettings.PaperSize = New Printing.PaperSize("58mm Receipt", 228, 600)

        ' --- Store rental for PrintPage event ---
        currentRentalForPrint = rental

        ' Show in panel
        ShowReceiptInPanel(PrintNewRentalDocument)
    End Sub

    Private Sub PrepareReturnedRentalReceipt(ByVal rental As Rental)
        If rental Is Nothing Then
            MsgBox("Rental not found.", MsgBoxStyle.Exclamation)
            Return
        End If
        currentRentalForPrint = rental

        PrintReturnedRentalDocument.DefaultPageSettings.PaperSize = New Printing.PaperSize("58mm Receipt", 228, 570)

        ' --- Assign directly ---
        currentRentalForPrint = rental

        ' --- Show receipt ---
        ShowReceiptInPanel(PrintReturnedRentalDocument)
    End Sub

    Private Sub FrmReports_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.VisibleChanged
        ' Only set values when the form becomes visible
        If Me.Visible Then
            ' First day of current month
            dtpStart.Value = New DateTime(Main.manilaTime.Year, Main.manilaTime.Month, 1)
            ' Today
            dtpEnd.Value = Main.manilaTime
        End If
    End Sub
    Private Sub PrintDocument1_PrintPage(ByVal sender As Object, ByVal e As Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage
        Using titleFont As New Font("Consolas", 10, FontStyle.Bold),
              bodyFont As New Font("Consolas", 8, FontStyle.Regular),
              boldFont As New Font("Consolas", 8, FontStyle.Bold)

            Dim yPos As Single = 10
            Dim leftMargin As Single = 10
            Dim rightMargin As Single = e.PageBounds.Width - 10
            Dim lineSpacing As Single = bodyFont.GetHeight(e.Graphics) + 5
            Dim pageWidth As Single = e.PageBounds.Width

            ' --- HEADER ---
            Dim headerText As String = "CM BIG BIKE and Car Rental"
            Dim textSize As SizeF = e.Graphics.MeasureString(headerText, titleFont)
            e.Graphics.DrawString(headerText, titleFont, Brushes.Black, (pageWidth - textSize.Width) / 2, yPos)
            yPos += titleFont.GetHeight(e.Graphics)

            Dim headerAddress As String = "CM Car Rental, 456 Rizal Ave., Valenzuela City, 12345"
            textSize = e.Graphics.MeasureString(headerAddress, bodyFont)
            e.Graphics.DrawString(headerAddress, bodyFont, Brushes.Black, (pageWidth - textSize.Width) / 2, yPos)
            yPos += bodyFont.GetHeight(e.Graphics)

            Dim headerContact As String = "Contact: (63+) 0976-260-7481"
            textSize = e.Graphics.MeasureString(headerContact, bodyFont)
            e.Graphics.DrawString(headerContact, bodyFont, Brushes.Black, (pageWidth - textSize.Width) / 2, yPos)
            yPos += bodyFont.GetHeight(e.Graphics) + 5

            ' --- DATE ---
            Dim dateText As String = "Date: " & DateTime.Now.ToString("MM/dd/yyyy hh:mm tt")
            textSize = e.Graphics.MeasureString(dateText, bodyFont)
            e.Graphics.DrawString(dateText, bodyFont, Brushes.Black, (pageWidth - textSize.Width) / 2, yPos)
            yPos += lineSpacing

            ' --- HORIZONTAL LINE ---
            e.Graphics.DrawLine(Pens.Black, leftMargin, yPos, rightMargin, yPos)
            yPos += 5

            ' --- TABLE HEADER ---
            Dim colCount As Integer = dgvReport.Columns.Count
            Dim colWidth As Single = (rightMargin - leftMargin) / colCount

            For r As Integer = 0 To dgvReport.Rows.Count - 1
                Dim row As DataGridViewRow = dgvReport.Rows(r)
                Dim isTotalRow As Boolean = False

                If dgvReport.Columns.Contains("rental_id") Then
                    isTotalRow = row.Cells("rental_id").Value Is DBNull.Value
                ElseIf dgvReport.Columns.Contains("rental_id_display") Then
                    Dim cellValue As Object = row.Cells("rental_id_display").Value
                    isTotalRow = (cellValue IsNot Nothing AndAlso cellValue.ToString().ToUpper() = "TOTAL")
                End If


                For c As Integer = 0 To dgvReport.Columns.Count - 1
                    Dim cellValue As String
                    If isTotalRow AndAlso dgvReport.Columns(c).Name = "rental_id_display" Then
                        cellValue = "TOTAL"
                    Else
                        cellValue = If(row.Cells(c).Value IsNot Nothing, row.Cells(c).Value.ToString(), "")
                    End If

                    ' Draw the cell
                    textSize = e.Graphics.MeasureString(cellValue, bodyFont)
                    colWidth = e.PageBounds.Width / dgvReport.Columns.Count
                    Dim cellX As Single = c * colWidth + (colWidth - textSize.Width) / 2
                    e.Graphics.DrawString(cellValue, bodyFont, Brushes.Black, cellX, yPos)
                Next
                yPos += lineSpacing
            Next
            ' --- HORIZONTAL LINE BELOW HEADER ---
            e.Graphics.DrawLine(Pens.Black, leftMargin, yPos, rightMargin, yPos)
            yPos += 2

            ' --- FOOTER ---
            yPos += lineSpacing
            Dim footerText As String = "Thank you for choosing CM Car Rental!"
            textSize = e.Graphics.MeasureString(footerText, bodyFont)
            e.Graphics.DrawString(footerText, bodyFont, Brushes.Black, (pageWidth - textSize.Width) / 2, yPos)

            ' --- OUTER BORDER ---
            e.Graphics.DrawRectangle(Pens.Black, leftMargin - 2, 5, rightMargin - leftMargin + 4, yPos - 5)
        End Using
    End Sub





    Private Sub ShowReportPreviewInPanel(ByVal doc As Printing.PrintDocument)
        Try
            ' Clear previous preview
            gunaPanel.Controls.Clear()

            ' Create a PrintPreviewControl
            Dim preview As New PrintPreviewControl()
            preview.Document = doc
            preview.Dock = DockStyle.Fill
            preview.Zoom = 1.0
            preview.BackColor = Color.White

            ' Add it to the GunaPanel
            gunaPanel.Controls.Add(preview)

        Catch ex As Exception
            MsgBox("Error displaying report preview: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub



End Class
