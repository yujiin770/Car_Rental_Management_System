Imports System.Data.SqlClient
Imports MessagingToolkit.QRCode.Codec
Imports MessagingToolkit.QRCode.Codec.Data
Imports System.IO
Public Class NewRentalVehicle
    Dim onetime As Boolean = True
    Public vehicleChosen As Boolean
    Private Sub btnToggle_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToggle.Click
        Me.MainPanel.SendToBack()
        Me.Hide()
        NewRentalCustomer.MainPanel.BringToFront()
        NewRentalCustomer.Show()

    End Sub

    ' Vehicle Find Button
    Dim isFindVehicle As Boolean
    Sub QRFind_Process()
        Try
            If String.IsNullOrWhiteSpace(FrmVehiclesFind.vehicleID) Then Exit Sub

            Dim uuidText As String = FrmVehiclesFind.vehicleID.Trim()

            Dim uuidValue As Guid
            If Not Guid.TryParse(uuidText, uuidValue) Then
                MsgBox("Invalid UUID format.", MsgBoxStyle.Exclamation)
                Exit Sub
            End If

            Dim query As String =
                "SELECT model, year, plate_no, transmission, fuel_type, vehicle_type, rate_per_day, status, updated_at " &
                "FROM Cars WHERE vehicle_uuid = @uuid"


            Dim parameters As New List(Of SqlParameter) From {
                New SqlParameter("@uuid", uuidValue)
            }

            Dim dt As DataTable = Utilities.GetDataTable(query, parameters)

            ' --- Helper functions ---
            Dim SafeStr As Func(Of Object, String) = Function(val As Object)
                                                         If val Is Nothing OrElse IsDBNull(val) Then Return ""
                                                         Return val.ToString()
                                                     End Function

            Dim SafeDate As Func(Of Object, String) = Function(val As Object)
                                                          If val Is Nothing OrElse IsDBNull(val) Then Return ""
                                                          Dim d As DateTime
                                                          If DateTime.TryParse(val.ToString(), d) Then
                                                              Return d.ToString("MMMM dd, yyyy")
                                                          End If
                                                          Return ""
                                                      End Function

            ' --- Fill labels if found ---
            If dt.Rows.Count > 0 Then
                If Not isFindVehicle Then
                    FrmNewRental.timerSuccess.Start()
                    ScanSuccess.Show()
                    ScanSuccess.lblUUID.Text = txtVehicleId.Text
                    ScanSuccess.BringToFront()
                    Main.Enabled = False
                End If
                isFindVehicle = False

                Dim row = dt.Rows(0)
                Dim carStatus As String = SafeStr(row("status"))

                Select Case carStatus
                    Case "Rented"
                        MsgBox("This vehicle is already rented.", MsgBoxStyle.Exclamation)
                        clearVehicleText()
                        vehicleChosen = False
                        btnView.Enabled = False
                        Return
                    Case "Maintenance"
                        MsgBox("This vehicle is under maintenance and cannot be rented.", MsgBoxStyle.Exclamation)
                        clearVehicleText()
                        vehicleChosen = False
                        btnView.Enabled = False
                        Return
                    Case "Available"
                        ' OK
                    Case Else
                        MsgBox("Unknown vehicle status: " & carStatus, MsgBoxStyle.Exclamation)
                        clearVehicleText()
                        vehicleChosen = False
                        btnView.Enabled = False
                        Return
                End Select

                ' --- Labels ---
                lblModel.Text = SafeStr(row("model"))
                lblYear.Text = SafeStr(row("year"))
                lblPlate.Text = SafeStr(row("plate_no"))
                lblTransmission.Text = SafeStr(row("transmission"))
                lblFuel.Text = SafeStr(row("fuel_type"))
                lblRate.Text = SafeStr(row("rate_per_day"))
                lblStatus.Text = carStatus
                lblVehicleType.Text = SafeStr(row("vehicle_type"))
                lblUpdated.Text = SafeDate(row("updated_at"))

                ' --- Client Side ---
                Client.txtModel.Text = lblModel.Text
                Client.txtYear.Text = lblYear.Text
                Client.txtPlate.Text = lblPlate.Text
                Client.txtTransmission.Text = lblTransmission.Text
                Client.txtFuel.Text = lblFuel.Text
                Client.txtRate.Text = lblRate.Text
                Client.txtStatus.Text = lblStatus.Text
                Client.txtVehicleType.Text = lblVehicleType.Text

            Else
                MsgBox("No vehicle found with that UUID.", MsgBoxStyle.Exclamation)
                txtVehicleId.Clear()
                clearVehicleText()
                vehicleChosen = False
                btnView.Enabled = False
                Return
            End If

            btnView.Enabled = True
            vehicleChosen = True

        Catch ex As Exception
            MsgBox("Error retrieving data: " & ex.Message, MsgBoxStyle.Critical)
            clearVehicleText()
            txtVehicleId.Clear()
        End Try
    End Sub



    Sub clearVehicleText()
        ' Clear Labels
        lblModel.Text = ""
        lblYear.Text = ""
        lblPlate.Text = ""
        lblTransmission.Text = ""
        lblFuel.Text = ""
        lblRate.Text = ""
        lblStatus.Text = ""
        lblUpdated.Text = ""
        lblVehicleType.Text = ""

        ' Clear Client Form
        Client.txtModel.Text = ""
        Client.txtYear.Text = ""
        Client.txtPlate.Text = ""
        Client.txtTransmission.Text = ""
        Client.txtFuel.Text = ""
        Client.txtRate.Text = ""
        Client.txtStatus.Text = ""
        Client.txtVehicleType.Text = ""

        isFindVehicle = False

        ' Clear QR Image
        ImgQR.Image = My.Resources.no_image
        Client.ImgQR2.Image = My.Resources.no_image
    End Sub

    Private Sub btnView_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnView.Click
        ' Show the form first
        ShowVehicle.Show()
        Main.Enabled = False
        ' Load image from Cars table
        Dim sql As String = "SELECT vehicle_image FROM Cars WHERE vehicle_uuid=@id"
        Using conn As New SqlConnection(connString)
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@id", txtVehicleId.Text)
                conn.Open()
                Dim imgObj = cmd.ExecuteScalar()

                If imgObj IsNot DBNull.Value Then
                    Dim imgBytes As Byte() = DirectCast(imgObj, Byte())
                    If imgBytes IsNot Nothing AndAlso imgBytes.Length > 0 Then
                        Using ms As New MemoryStream(imgBytes)
                            ShowVehicle.picImg.Image = New Bitmap(Image.FromStream(ms))
                        End Using
                    Else
                        ' Optional: clear image if byte array is empty
                        ShowVehicle.picImg.Image = My.Resources.no_image
                    End If
                Else
                    ' Optional: clear image if null in DB
                    ShowVehicle.picImg.Image = My.Resources.no_image
                End If
            End Using
        End Using
    End Sub

    Private Sub GunaButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton1.Click
        isFindVehicle = True
        Main.Enabled = False
        FrmVehiclesFind.Show()
        FrmVehiclesFind.BringToFront()
    End Sub

    Private Sub txtVehicleId_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtVehicleId.TextChanged
        If txtVehicleId.Text = "" Then Exit Sub

        ' ✅ Validate format before querying
        Dim uuidValue As Guid
        If Not Guid.TryParse(txtVehicleId.Text, uuidValue) Then
            txtVehicleId.ForeColor = Color.Red
            isFindVehicle = False
            Exit Sub
        End If

        Try
            Using conn As New SqlConnection(connString)
                conn.Open()

                Using cmd As New SqlCommand("SELECT COUNT(*) FROM Cars WHERE vehicle_uuid = @uuid", conn)
                    cmd.Parameters.AddWithValue("@uuid", uuidValue)

                    Dim exists As Integer = Convert.ToInt32(cmd.ExecuteScalar())

                    If exists > 0 Then
                        ' ✅ UUID exists in database
                        txtVehicleId.ForeColor = Color.Black
                        FrmVehiclesFind.vehicleID = txtVehicleId.Text
                        QRFind_Process()
                    Else
                        ' ❌ UUID not found
                        txtVehicleId.ForeColor = Color.Red
                        MsgBox("Invalid Vehicle UUID.", MsgBoxStyle.Exclamation)
                        isFindVehicle = False
                    End If
                End Using
            End Using
        Catch ex As Exception
            MsgBox("Error validating vehicle UUID: " & ex.Message, MsgBoxStyle.Critical)
            txtVehicleId.ForeColor = Color.Red
            isFindVehicle = False
        End Try
    End Sub


End Class