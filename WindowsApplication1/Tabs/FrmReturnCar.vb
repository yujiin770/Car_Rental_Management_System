Imports System.Drawing
Imports System.Data.SqlClient
Imports System.Drawing.Printing
Public Class FrmReturnCar
    Public currentDownPayment As Decimal = 0D
    Public currentCustomerID As String = ""
    Public currentCarID As Integer = 0
    Public currentEmployeeID As Integer = 0
    Public currentRentalUUID As String = ""
    Public currentRentStart As DateTime
    Public currentRentEnd As DateTime
    Public currentTotalDays As Integer
    Public currentRatePerDay As Decimal
    Public currentTotalCost As Decimal
    Public currentDriverType As String
    Public currentBaseRental As Decimal
    Public currentLateFee As Decimal
    Public currentFuelFee As Decimal
    Public currentDamageFee As Decimal
    Private Sub lblBtn_minimize_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Main.WindowState = FormWindowState.Minimized
    End Sub




    Private Sub ConfirmUUID()
        Try
            Dim rentalUUID As String = txtCustomerUUID.Text.Trim()
            If String.IsNullOrWhiteSpace(rentalUUID) Then
                MsgBox("Please enter a Rental UUID.", MsgBoxStyle.Exclamation)
                Return
            End If

            ' --- Query rental + customer + car info ---
            Dim query As String = "SELECT r.customer_id, c.first_name, c.last_name, c.email, c.license_no, c.date_of_birth, c.created_at, c.status, r.car_id, ca.plate_no, r.down_payment, r.rental_uuid, r.rent_start, r.rent_end, r.rate_per_day, r.driver_type, ca.model, ca.fuel_type, ca.vehicle_type FROM Rentals r INNER JOIN Customers c ON r.customer_id = c.customer_id INNER JOIN Cars ca ON r.car_id = ca.car_id WHERE r.rental_uuid = @rentalUUID AND r.status = 'Active'"



            Dim dt As New DataTable()
            Using conn As New SqlConnection(connString)
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@rentalUUID", rentalUUID)
                    Using adapter As New SqlDataAdapter(cmd)
                        adapter.Fill(dt)
                    End Using
                End Using
            End Using

            If dt.Rows.Count = 0 Then
                MsgBox("No active rental found for this Rental UUID: " & rentalUUID, MsgBoxStyle.Exclamation)
                ClearText()
                Return
            End If

            Dim row = dt.Rows(0)
            ' --- Save current values ---
            currentCustomerID = row("customer_id").ToString()
            currentCarID = Convert.ToInt32(row("car_id"))
            currentRentalUUID = row("rental_uuid").ToString()
            currentDownPayment = If(IsDBNull(row("down_payment")), 0D, Convert.ToDecimal(row("down_payment")))
            currentRentStart = Convert.ToDateTime(row("rent_start"))
            currentRentEnd = Convert.ToDateTime(row("rent_end"))
            currentRatePerDay = Convert.ToDecimal(row("rate_per_day"))
            currentDriverType = row("driver_type").ToString()
            ' --- Display customer info ---
            lblName.Text = row("first_name").ToString() & " " & row("last_name").ToString()
            lblEmail.Text = row("email").ToString()
            lblLicense.Text = row("license_no").ToString()
            lblDateOfBirth.Text = If(IsDBNull(row("date_of_birth")), "", Convert.ToDateTime(row("date_of_birth")).ToString("MMMM dd, yyyy"))
            lblJoined.Text = If(IsDBNull(row("created_at")), "", Convert.ToDateTime(row("created_at")).ToString("MMMM dd, yyyy"))
            lblStatus.Text = row("status").ToString()
            lblDownPaymentFee.Text = "₱ " & currentDownPayment.ToString("N2")

            ' --- Set vehicle plate ---
            txtSelectVehicle.Text = row("plate_no").ToString()

            ' --- Enable controls ---
            txtNotes.Enabled = True
            txtCustomerUUID.Enabled = False
            txtFuelLiter.Enabled = True
            txtDamageAmount.Enabled = True
            txtAmountPaid.Enabled = True
            lblHasRented.Text = "Customer has an active rented vehicle!"
            lblHasRented.ForeColor = Color.FromArgb(0, 250, 154)

            FillVehicleDetails()
            CalculateCharges()

        Catch ex As Exception
            MsgBox("Error checking Rental UUID: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    ' --- Reset only vehicle-related controls ---
    Private Sub ClearVehicleControls()
        txtSelectVehicle.Text = ""
        txtSelectVehicle.Enabled = False

        txtNotes.Enabled = False
        txtFuelLiter.Enabled = False
        txtDamageAmount.Enabled = False
        txtNotes.Text = ""

        lblStarted.Text = ""
        lblFuel.Text = ""
        txtFuelLiter.Clear()
        txtDamageAmount.Clear()
        txtAmountPaid.Clear()
    End Sub

    ' --- Reset full form ---
    Sub ClearText()
        ClearVehicleControls()
        lblBaseRPD.Text = "#Days × Rate Per Day"
        lblLateRPD.Text = "Rate Per Day × Late Fee"
        lblFuelAmount.Text = " × P 0.00 Per Liter"
        txtCustomerUUID.Enabled = True
        txtFuelLiter.Enabled = False
        txtDamageAmount.Enabled = False
        txtAmountPaid.Enabled = False
        btnShowTable.Enabled = True
        txtAmountPaid.Clear()
        txtCustomerUUID.Text = ""
        lblVehicleType.Text = ""
        lblStatus.Text = ""
        lblDuration.Text = ""
        lblDateOfBirth.Text = ""
        lblModel.Text = ""
        lblEmail.Text = ""
        lblHasRented.Text = ""
        lblJoined.Text = ""
        lblLicense.Text = ""
        lblName.Text = ""
        lblDriverType.Text = ""
        txtFuelLiter.Text = ""
        txtDamageAmount.Text = ""
        currentDownPayment = 0D
        lblDownPaymentFee.Text = "₱ 0.00"
        lblNotes.Text = ""
        lblNotes.ForeColor = Color.White
    End Sub


    Private Sub btnClear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClear.Click
        ClearText()
    End Sub

    Private Sub FrmReturnCar_VisibleChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.VisibleChanged
        ClearText()
    End Sub

    Private Sub cmbSelectVehicle_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs)
        FillVehicleDetails()
        CalculateCharges()
    End Sub

    Private Sub FillVehicleDetails()
        Try
            If String.IsNullOrWhiteSpace(currentRentalUUID) Then
                ClearVehicleControls()
                Return
            End If

            Dim query As String = "SELECT r.rent_start, r.rent_end, ca.model, ca.fuel_type, ca.vehicle_type, r.driver_type, r.down_payment " &
                                  "FROM Rentals r " &
                                  "INNER JOIN Cars ca ON r.car_id = ca.car_id " &
                                  "WHERE r.rental_uuid = @rentalUUID AND r.status = 'Active'"

            Dim dt As New DataTable()
            Using conn As New SqlConnection(connString)
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@rentalUUID", currentRentalUUID)
                    Using adapter As New SqlDataAdapter(cmd)
                        adapter.Fill(dt)
                    End Using
                End Using
            End Using

            If dt.Rows.Count > 0 Then
                Dim row = dt.Rows(0)
                lblStarted.Text = If(IsDBNull(row("rent_start")), "", Convert.ToDateTime(row("rent_start")).ToString("MMMM dd, yyyy"))
                lblDuration.Text = If(IsDBNull(row("rent_end")), "", Convert.ToDateTime(row("rent_end")).ToString("MMMM dd, yyyy"))
                lblModel.Text = If(IsDBNull(row("model")), "", row("model").ToString())
                lblFuel.Text = If(IsDBNull(row("fuel_type")), "", row("fuel_type").ToString())
                lblVehicleType.Text = If(IsDBNull(row("vehicle_type")), "", row("vehicle_type").ToString())
                lblDriverType.Text = If(IsDBNull(row("driver_type")), "", row("driver_type").ToString())
                lblDownPaymentFee.Text = "₱ " & If(IsDBNull(row("down_payment")), 0D, Convert.ToDecimal(row("down_payment"))).ToString("N2")
            Else
                ClearVehicleControls()
            End If

        Catch ex As Exception
            MsgBox("Error loading vehicle info: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub





    'Used for helping validation of textbox
    Private Function IsValidDecimalInput(ByVal text As String) As Boolean
        If String.IsNullOrWhiteSpace(text) Then Return True
        Dim val As Decimal
        Return Decimal.TryParse(text, val)
    End Function

    Private Sub txtFuelLiter_TextChanged(ByVal sender As Object, ByVal e As EventArgs) Handles txtFuelLiter.TextChanged
        If Not IsValidDecimalInput(txtFuelLiter.Text) Then
            txtFuelLiter.Text = "" ' or keep previous valid value
            txtFuelLiter.SelectionStart = txtFuelLiter.Text.Length
            Return
        End If
        CalculateCharges()
    End Sub

    Private Sub txtDamageAmount_TextChanged(ByVal sender As Object, ByVal e As EventArgs) Handles txtDamageAmount.TextChanged
        If Not IsValidDecimalInput(txtDamageAmount.Text) Then
            txtDamageAmount.Text = ""
            txtDamageAmount.SelectionStart = txtDamageAmount.Text.Length
            Return
        End If
        CalculateCharges()
    End Sub

    Private Sub txtAmountPaid_TextChanged(ByVal sender As Object, ByVal e As EventArgs) Handles txtAmountPaid.TextChanged
        If Not IsValidDecimalInput(txtAmountPaid.Text) Then
            txtAmountPaid.Text = ""
            txtAmountPaid.SelectionStart = txtAmountPaid.Text.Length
            Return
        End If
        CalculateCharges()
    End Sub


    Private Sub CalculateCharges()
        txtFuelLiter.Enabled = True
        txtDamageAmount.Enabled = True
        txtAmountPaid.Enabled = True

        Try
            ' --- Use actual rental dates ---
            Dim rentStart As DateTime = currentRentStart
            Dim rentEnd As DateTime = currentRentEnd
            Dim ratePerDay As Decimal = currentRatePerDay

            ' --- Base Rental ---
            Dim rentalDays As Integer = Math.Max(1, (rentEnd.Date - rentStart.Date).Days + 1)
            Dim baseRental As Decimal = rentalDays * ratePerDay
            lblBaseRPD.Text = rentalDays & " × ₱ " & ratePerDay.ToString("N2")
            lblBaseRental.Text = "₱ " & baseRental.ToString("N2")
            currentBaseRental = baseRental

            ' --- Late Fee ---
            Dim nowDate As DateTime = Main.manilaTime.Date
            Dim overdueDays As Integer = Math.Max(0, (nowDate - rentEnd.Date).Days)
            Dim lateFee As Decimal = overdueDays * ratePerDay
            lblLateFee.Text = "₱ " & lateFee.ToString("N2")
            lblLateRPD.Text = overdueDays & " × ₱ " & ratePerDay.ToString("N2")
            currentLateFee = lateFee

            ' --- Fuel Fee ---
            Dim fuelLiters As Decimal = 0
            Decimal.TryParse(txtFuelLiter.Text, fuelLiters)
            Dim fuelFeePerLiter As Decimal = 50
            Dim fuelCost As Decimal = fuelLiters * fuelFeePerLiter
            lblFuelRefill.Text = "₱ " & fuelCost.ToString("N2")
            lblFuelAmount.Text = fuelLiters & " × ₱ " & fuelFeePerLiter.ToString("N2")
            currentFuelFee = fuelCost

            ' --- Damage Fee ---
            Dim damageAmount As Decimal = 0
            Decimal.TryParse(txtDamageAmount.Text, damageAmount)
            lblDamageFee.Text = "₱ " & damageAmount.ToString("N2")
            currentDamageFee = damageAmount

            ' --- Down Payment ---
            lblDownPaymentFee.Text = "₱ " & currentDownPayment.ToString("N2")

            ' --- Total Amount ---
            Dim totalAmount As Decimal = (baseRental + lateFee + fuelCost + damageAmount) - currentDownPayment
            lblTotalAmount.Text = "₱ " & totalAmount.ToString("N2")
            currentTotalCost = totalAmount

            ' --- Remaining / Change ---
            Dim amountPaid As Decimal = 0
            Decimal.TryParse(txtAmountPaid.Text, amountPaid)
            Dim remaining As Decimal = totalAmount - amountPaid
            lblTotal.Text = "₱ " & remaining.ToString("N2")

            If remaining > 0 Then
                lblNotes.Text = "⚠️ Please pay this amount: ₱ " & remaining.ToString("N2")
                lblNotes.ForeColor = Color.Red
            ElseIf remaining < 0 Then
                lblNotes.Text = "💰 Change to return: ₱ " & Math.Abs(remaining).ToString("N2")
                lblNotes.ForeColor = Color.Green
            Else
                lblNotes.Text = "✅ Fully paid exact amount!"
                lblNotes.ForeColor = Color.White
            End If

        Catch ex As Exception
            MsgBox("Error calculating charges: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub












    Private Sub btnReturn_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnReturn.Click
        Try
            ' --- Vehicle selection validation ---
            If String.IsNullOrWhiteSpace(txtSelectVehicle.Text) OrElse currentCarID = 0 Then
                MsgBox("Please enter/select a vehicle to return.", MsgBoxStyle.Exclamation)
                Return
            End If

            ' --- Recalculate charges ---
            CalculateCharges() ' updates lblTotalAmount and currentTotalCost

            ' --- Amount Paid validation ---
            Dim amountPaidVal As Decimal = 0D
            If Not Decimal.TryParse(txtAmountPaid.Text, amountPaidVal) Then
                MsgBox("Invalid Amount Paid value.", MsgBoxStyle.Exclamation)
                txtAmountPaid.Focus()
                Return
            End If

            ' --- Ensure employee ID is set ---
            If currentEmployeeID = 0 Then
                Using conn As New SqlConnection(connString)
                    Using cmd As New SqlCommand("SELECT employee_id FROM Employees WHERE email=@Email", conn)
                        cmd.Parameters.AddWithValue("@Email", Main.lblEmail.Text.Trim())
                        conn.Open()
                        Dim result = cmd.ExecuteScalar()
                        If result IsNot Nothing Then
                            currentEmployeeID = Convert.ToInt32(result)
                        Else
                            MsgBox("Cannot find employee ID for current user!", MsgBoxStyle.Critical)
                            Return
                        End If
                    End Using
                    conn.Close()
                End Using
            End If

            ' --- Get total due from lblTotalAmount ---
            Dim totalAmountDue As Decimal = currentTotalCost
            If amountPaidVal < totalAmountDue Then
                MsgBox("Amount Paid is not enough to cover the total charges.", MsgBoxStyle.Exclamation)
                txtAmountPaid.Focus()
                Return
            End If

            ' --- Insert into RentalsUsed ---
            Dim insertUsed As String = "INSERT INTO RentalsUsed (customer_id, car_id, employee_id, rent_start, rent_end, total_days, rate_per_day, total_cost, status, created_at, updated_at, driver_type, rental_uuid, base_rental, late_fee, fuel_refill_fee, damage_fee, down_payment, amount_paid, notes) VALUES (@CustomerID, @CarID, @EmployeeID, @RentStart, @RentEnd, @TotalDays, @RatePerDay, @TotalCost, 'Returned', GETDATE(), GETDATE(), @DriverType,"


            Using conn As New SqlConnection(connString)
                Using cmd As New SqlCommand(insertUsed, conn)
                    cmd.Parameters.AddWithValue("@CustomerID", currentCustomerID)
                    cmd.Parameters.AddWithValue("@CarID", currentCarID)
                    cmd.Parameters.AddWithValue("@EmployeeID", currentEmployeeID)
                    cmd.Parameters.AddWithValue("@RentStart", currentRentStart)
                    cmd.Parameters.AddWithValue("@RentEnd", currentRentEnd)
                    cmd.Parameters.AddWithValue("@TotalDays", currentTotalDays)
                    cmd.Parameters.AddWithValue("@RatePerDay", currentRatePerDay)
                    cmd.Parameters.AddWithValue("@TotalCost", currentTotalCost)
                    cmd.Parameters.AddWithValue("@DriverType", currentDriverType)
                    cmd.Parameters.AddWithValue("@RentalUUID", currentRentalUUID)
                    cmd.Parameters.AddWithValue("@BaseRental", currentBaseRental)
                    cmd.Parameters.AddWithValue("@LateFee", currentLateFee)
                    cmd.Parameters.AddWithValue("@FuelRefillFee", currentFuelFee)
                    cmd.Parameters.AddWithValue("@DamageFee", currentDamageFee)
                    cmd.Parameters.AddWithValue("@DownPayment", currentDownPayment)
                    cmd.Parameters.AddWithValue("@AmountPaid", amountPaidVal)
                    cmd.Parameters.AddWithValue("@Notes", txtNotes.Text.Trim())

                    conn.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            ' --- Delete active rental ---
            Using conn As New SqlConnection(connString)
                conn.Open()
                Using cmd As New SqlCommand("DELETE FROM Rentals WHERE car_id=@CarID AND status='Active'", conn)
                    cmd.Parameters.AddWithValue("@CarID", currentCarID)
                    cmd.ExecuteNonQuery()
                End Using
                conn.Close()
            End Using

            ' --- Insert system log ---
            InsertSystemLog("Returned vehicle " & txtSelectVehicle.Text, "Rental Return")

            ' --- Ask if user wants receipt ---
            Dim printReceipt As DialogResult = MsgBox("Do you want to print a receipt?", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Print Receipt")
            If printReceipt = DialogResult.Yes Then
                PrintReceiptDocument.Print()
            End If
            NotificationCardManager.ShowNotification(Me, "Vehicle was Returned", "Customer, " & lblName.Text & " has returned a vehicle of " & lblModel.Text.Trim() & " and base amount worth of " & lblTotal.Text & ". Assisted By " & Main.lblEmail.Text.Trim(), , , My.Resources.return_icon, Main.manilaTime, "private", , )
            MsgBox("Vehicle returned successfully and has moved to Rentals Paid!", MsgBoxStyle.Information)
            ClearText()

        Catch ex As Exception
            MsgBox("Error returning vehicle: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub







    ' ADD THIS NEW FUNCTION to your FrmReturnCar class
    ' It creates a perfectly aligned receipt line with the price on the right
    Private Function FormatLine(ByVal description As String, ByVal amount As String, ByVal totalWidth As Integer) As String
        ' Truncate description if it's too long
        If description.Length > totalWidth - amount.Length - 1 Then
            description = description.Substring(0, totalWidth - amount.Length - 1)
        End If

        Dim paddingNeeded = totalWidth - description.Length - amount.Length
        Return description & New String(" "c, paddingNeeded) & amount
    End Function

    ' RETURNED RENTAL
    Private Sub PrintReceiptDocument_PrintPage(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs) Handles PrintReceiptDocument.PrintPage
        Using titleFont As New Font("Consolas", 10, FontStyle.Bold),
              headerFont As New Font("Consolas", 9, FontStyle.Bold),
              bodyFont As New Font("Consolas", 8, FontStyle.Regular),
              smallFont As New Font("Consolas", 7, FontStyle.Regular)

            Dim yPos As Single = 10.0F
            Dim leftMargin As Single = 10.0F
            Dim rightMargin As Single = e.PageBounds.Width - 10
            Dim lineSpacing As Single = bodyFont.GetHeight(e.Graphics) + 3
            Dim lineSeparator As String = New String("-"c, 34)
            Dim xPos As Single
            Dim textSize As SizeF

            ' --- HEADER ---
            textSize = e.Graphics.MeasureString("CM BIG BIKE and Car Rental", titleFont)
            xPos = (e.PageBounds.Width - textSize.Width) / 2
            e.Graphics.DrawString("CM BIG BIKE and Car Rental", titleFont, Brushes.Black, xPos, yPos)
            yPos += titleFont.GetHeight(e.Graphics)

            Dim headerAddress As String = "CM Car Rental, 456 Rizal Ave., Valenzuela City, 12345"
            Dim addressRect As New RectangleF(leftMargin, yPos, e.PageBounds.Width - 2 * leftMargin, bodyFont.GetHeight(e.Graphics) * 2)
            e.Graphics.DrawString(headerAddress, bodyFont, Brushes.Black, addressRect)
            yPos += addressRect.Height

            textSize = e.Graphics.MeasureString("Contact: (63+) 0976-260-7481", bodyFont)
            xPos = (e.PageBounds.Width - textSize.Width) / 2
            e.Graphics.DrawString("Contact: (63+) 0976-260-7481", bodyFont, Brushes.Black, xPos, yPos)
            yPos += bodyFont.GetHeight(e.Graphics) + 5

            ' --- DATE ---
            e.Graphics.DrawString("Date: " & DateTime.Now.ToString("MM/dd/yyyy hh:mm tt"), bodyFont, Brushes.Black, leftMargin, yPos)
            yPos += lineSpacing
            e.Graphics.DrawString(lineSeparator, bodyFont, Brushes.Black, leftMargin, yPos)
            yPos += lineSpacing

            ' --- CUSTOMER & VEHICLE ---
            e.Graphics.DrawString("Customer:", bodyFont, Brushes.Black, leftMargin, yPos)
            xPos = rightMargin - e.Graphics.MeasureString(lblName.Text, bodyFont).Width
            e.Graphics.DrawString(lblName.Text, bodyFont, Brushes.Black, xPos, yPos)
            yPos += lineSpacing

            ' --- VEHICLE INFO ---
            Dim vehicleModel As String = "N/A"
            Dim vehicleYear As String = "N/A"

            Try
                Using conn As New SqlConnection(connString)
                    conn.Open()

                    Dim carID As Object = Nothing

                    ' --- STEP 1: Get car_id from Rentals or RentalsUsed ---
        Using cmdCarID As New SqlCommand("SELECT car_id FROM Rentals WHERE rental_uuid = @uuid UNION SELECT car_id FROM RentalsUsed WHERE rental_uuid = @uuid", conn)

                        cmdCarID.Parameters.AddWithValue("@uuid", txtCustomerUUID.Text.Trim())
                        carID = cmdCarID.ExecuteScalar()
                    End Using

                    ' --- STEP 2: Get model and year from Cars ---
                    If carID IsNot Nothing AndAlso Not IsDBNull(carID) Then
                        Using cmdCar As New SqlCommand("SELECT model, year FROM Cars WHERE car_id = @carid", conn)
                            cmdCar.Parameters.AddWithValue("@carid", carID)
                            Using reader As SqlDataReader = cmdCar.ExecuteReader()
                                If reader.Read() Then
                                    vehicleModel = reader("model").ToString()
                                    vehicleYear = reader("year").ToString()
                                Else
                                    MsgBox("No car data found for car_id: " & carID.ToString(), MsgBoxStyle.Information)
                                End If
                            End Using
                        End Using
                    Else
                        MsgBox("No matching car_id found for rental_uuid: " & txtCustomerUUID.Text, MsgBoxStyle.Information)
                    End If

                End Using

            Catch ex As Exception
                MsgBox("Error loading vehicle info: " & ex.Message, MsgBoxStyle.Critical)
            End Try

            ' --- DRAW VEHICLE ON RECEIPT ---
            Dim vehicleDisplay As String = vehicleModel & " (" & vehicleYear & ")"
            e.Graphics.DrawString("Vehicle:", bodyFont, Brushes.Black, leftMargin, yPos)
            xPos = rightMargin - e.Graphics.MeasureString(vehicleDisplay, bodyFont).Width
            e.Graphics.DrawString(vehicleDisplay, bodyFont, Brushes.Black, xPos, yPos)
            yPos += lineSpacing


            e.Graphics.DrawString("Plate No.:", bodyFont, Brushes.Black, leftMargin, yPos)
            xPos = rightMargin - e.Graphics.MeasureString(txtSelectVehicle.Text, bodyFont).Width
            e.Graphics.DrawString(txtSelectVehicle.Text, bodyFont, Brushes.Black, xPos, yPos)
            yPos += lineSpacing
            e.Graphics.DrawString(lineSeparator, bodyFont, Brushes.Black, leftMargin, yPos)
            yPos += lineSpacing

            ' --- ITEMIZED CHARGES ---
            Dim items As New Dictionary(Of String, Decimal) From {
                {"Base Rental", Decimal.Parse(lblBaseRental.Text.Replace("₱", "").Trim())},
                {"Late Fee", Decimal.Parse(lblLateFee.Text.Replace("₱", "").Trim())},
                {"Fuel Refill Fee", Decimal.Parse(lblFuelRefill.Text.Replace("₱", "").Trim())},
                {"Damage Fee", Decimal.Parse(lblDamageFee.Text.Replace("₱", "").Trim())}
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
            Dim downPaymentVal As Decimal = Decimal.Parse(lblDownPaymentFee.Text.Replace("₱", "").Trim())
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
            If Not Decimal.TryParse(txtAmountPaid.Text.Trim(), amountPaidVal) Then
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
            Dim notesText As String = txtNotes.Text
            If notesText <> "" Then
                notesText &= ", change to return: ₱ " & Math.Abs(change).ToString("N2")
            Else
                notesText = "Change to return: ₱ " & Math.Abs(change).ToString("N2")
            End If

            e.Graphics.DrawString("Notes:", bodyFont, Brushes.Black, leftMargin, yPos)
            yPos += lineSpacing
            e.Graphics.DrawString(notesText, bodyFont, Brushes.Black, New RectangleF(leftMargin, yPos, e.PageBounds.Width - 2 * leftMargin, 50))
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
            textSize = e.Graphics.MeasureString("Thank you!", bodyFont)
            xPos = (e.PageBounds.Width - textSize.Width) / 2
            e.Graphics.DrawString("Thank you!", bodyFont, Brushes.Black, xPos, yPos)
            PrintReceiptDocument.DefaultPageSettings.PaperSize = New Printing.PaperSize("58mm Receipt", 228, 570)
            yPos += lineSpacing

            e.Graphics.DrawString(lineSeparator, bodyFont, Brushes.Black, leftMargin, yPos)
            yPos += lineSpacing
        End Using
    End Sub



















    Private Sub GunaButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton1.Click
        Main.Enabled = False
        FrmReturnCarSettings.Show()
        FrmReturnCarSettings.BringToFront()
    End Sub

    Private Sub txtDownpayment_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        CalculateCharges()
    End Sub

    Private Sub btnShowTable_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnShowTable.Click
        Main.Enabled = False
        FrmReturnCarCancel.Show()
        FrmReturnCarCancel.BringToFront()
    End Sub

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        If MessageBox.Show("Do you want to print a receipt for this transaction?", "Print Receipt", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

            ' The paper height is now shorter to cut the long blank space.
            PrintReceiptDocument.DefaultPageSettings.Margins = New Margins(0, 0, 0, 0)
            PrintReceiptDocument.DefaultPageSettings.PaperSize = New Printing.PaperSize("58mm Receipt", 228, 570)
            ' Show the print preview.
            PrintReceiptPreviewDialog.Document = PrintReceiptDocument
            PrintReceiptPreviewDialog.ShowDialog()

        End If
    End Sub

    Private Sub txtCustomerUUID_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCustomerUUID.TextChanged
        Dim input As String = txtCustomerUUID.Text.Trim()
        Dim validUUID As Boolean = Guid.TryParse(input, Nothing)

        If String.IsNullOrEmpty(input) Then
            txtCustomerUUID.Text = "" ' Clear status if empty
        ElseIf validUUID Then
            txtCustomerUUID.ForeColor = Color.Green
            ConfirmUUID()
        Else
            txtCustomerUUID.ForeColor = Color.Red
        End If
    End Sub

    Private Sub MainPanel_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MainPanel.Paint

    End Sub
End Class

Public Class VehicleItem

     Public Property Text As String
    Public Property Value As Integer
    Public Property RentalUUID As String
End Class
