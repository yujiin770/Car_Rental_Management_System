Imports System.Data.SqlClient
Imports MessagingToolkit.QRCode.Codec
Imports MessagingToolkit.QRCode.Codec.Data
Imports System.IO
Imports System.Drawing

Public Class NewRentalCustomer
    Dim onetime As Boolean = True
    Public customerPicked As Boolean

    Private Sub btnToggle_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToggle.Click
        Me.MainPanel.SendToBack()
        Me.Hide()
        NewRentalVehicle.MainPanel.BringToFront()
        NewRentalVehicle.Show()
    End Sub

    ' ======================== OPEN CUSTOMER FIND FORM ========================
    Private Sub btnQRFind_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnQRFind.Click
        isFindCustomer = True
        Main.Enabled = False
        FrmCustomer2Find.Show()
        FrmCustomer2Find.BringToFront()
    End Sub

    ' ======================== FIND CUSTOMER BY UUID ========================
    Friend isFindCustomer As Boolean
    Sub QRFind_Process()
        Try
            If String.IsNullOrWhiteSpace(FrmCustomer2Find.customerUUID) Then Exit Sub


            ' Query database by UUID instead of customer_id
            Dim query As String = "SELECT first_name, last_name, email, phone, license_no, address, date_of_birth, created_at, updated_at, status FROM Customers WHERE uuid = @uuid"
            Dim parameters As New List(Of SqlParameter) From {
                New SqlParameter("@uuid", Guid.Parse(FrmCustomer2Find.customerUUID))
            }
            Dim dt As DataTable = Utilities.GetDataTable(query, parameters)

            ' Helper functions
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

            ' Fill labels if found
            If dt.Rows.Count > 0 Then
                If Not isFindCustomer Then
                    FrmNewRental.timerSuccess.Start()
                    ScanSuccess.Show()
                    ScanSuccess.lblUUID.Text = txtCustomerId.Text
                    ScanSuccess.BringToFront()
                    Main.Enabled = False
                End If
                isFindCustomer = False
                Dim row = dt.Rows(0)
                btnShowFace.Enabled = True
                btnShowID.Enabled = True
                btnEditCustomers.Enabled = False
                ' Labels
                lblFullName.Text = SafeStr(row("first_name")) & " " & SafeStr(row("last_name"))
                lblEmail.Text = SafeStr(row("email"))
                lblPhone.Text = SafeStr(row("phone"))
                lblLicenseNo.Text = SafeStr(row("license_no"))
                lblFullAddress.Text = SafeStr(row("address"))
                lblBirthDate.Text = SafeDate(row("date_of_birth"))
                lblDateCreated.Text = SafeDate(row("created_at"))
                lblUpdated.Text = SafeDate(row("updated_at"))
                lblStatus.Text = SafeStr(row("status"))

                ' Client Side (second form)
                Client.txtFN.Text = SafeStr(row("first_name"))
                Client.txtLN.Text = SafeStr(row("last_name"))
                Client.txtEmail.Text = SafeStr(row("email"))
                Client.txtPhone.Text = SafeStr(row("phone"))
                Client.txtLicense.Text = SafeStr(row("license_no"))
                Client.txtAddress.Text = SafeStr(row("address"))
                Client.txtDateOfBirth.Text = SafeDate(row("date_of_birth"))
                Client.txtJoinDate.Text = SafeDate(row("created_at"))

            Else
                MsgBox("No customer found with UUID: " & FrmCustomer2Find.customerUUID)
                txtCustomerId.Clear()
                clearCustomerText()
                isFindCustomer = False
                customerPicked = False
                Return
            End If

            customerPicked = True
        Catch ex As Exception
            'MsgBox("Error checking UUID: " & ex.Message, MsgBoxStyle.Critical)
            txtCustomerId.Clear()
            clearCustomerText()
        End Try
    End Sub

    ' ======================== CLEAR CUSTOMER TEXT ========================
    Sub clearCustomerText()
        ' Clear Labels
        lblFullName.Text = ""
        lblEmail.Text = ""
        lblPhone.Text = ""
        lblLicenseNo.Text = ""
        lblFullAddress.Text = ""
        lblBirthDate.Text = ""
        lblDateCreated.Text = ""
        lblUpdated.Text = ""
        lblStatus.Text = ""

        ' Clear Client Side Form
        Client.txtFN.Text = ""
        Client.txtLN.Text = ""
        Client.txtEmail.Text = ""
        Client.txtPhone.Text = ""
        Client.txtLicense.Text = ""
        Client.txtAddress.Text = ""
        Client.txtDateOfBirth.Text = ""
        Client.txtJoinDate.Text = ""
        isFindCustomer = False
        btnShowFace.Enabled = False
        btnShowID.Enabled = False
        btnEditCustomers.Enabled = True
        ' Clear QR Image
        ImgQR.Image = My.Resources.no_image
        Client.ImgQR.Image = My.Resources.no_image
    End Sub

    Private Sub txtCustomerId_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCustomerId.TextChanged
        If txtCustomerId.Text = "" Then Exit Sub

        ' ✅ Validate format before querying
        Dim uuidValue As Guid
        If Not Guid.TryParse(txtCustomerId.Text, uuidValue) Then
            txtCustomerId.ForeColor = Color.Red
            Exit Sub
            isFindCustomer = False
        End If

        Try
            Using conn As New SqlConnection(connString)
                conn.Open()

                Using cmd As New SqlCommand("SELECT COUNT(*) FROM Customers WHERE uuid = @uuid", conn)
                    cmd.Parameters.AddWithValue("@uuid", uuidValue)

                    Dim exists As Integer = Convert.ToInt32(cmd.ExecuteScalar())

                    If exists > 0 Then
                        ' ✅ UUID exists in database
                        txtCustomerId.ForeColor = Color.Black
                        FrmCustomer2Find.customerUUID = txtCustomerId.Text
                        QRFind_Process()
                    Else
                        ' ❌ UUID not found
                        txtCustomerId.ForeColor = Color.Red
                        isFindCustomer = False
                    End If
                End Using
            End Using
        Catch ex As Exception
            MsgBox("Error validating customer UUID: " & ex.Message, MsgBoxStyle.Critical)
            txtCustomerId.ForeColor = Color.Red
            isFindCustomer = False
        End Try
    End Sub



    Private Sub btnEditCustomers_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEditCustomers.Click
        Main.Enabled = False
        FrmCustomers2.Show()
        FrmCustomers2.BringToFront()
    End Sub

    Private Sub btnShowFace_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnShowFace.Click
        ' Disable main form and show ShowFace form
        Main.Enabled = False
        ShowFace.Show()
        ShowFace.BringToFront()

        ' UUID from txtCustomerId
        Dim customerUUID As String = txtCustomerId.Text.Trim()
        If String.IsNullOrEmpty(customerUUID) Then
            MessageBox.Show("Please enter a Customer UUID.")
            Return
        End If

        ' Connect to database
        Using conn As New SqlConnection(connString)
            Try
                conn.Open()
                Dim sql As String = "SELECT customer_image FROM customers WHERE uuid = @uuid"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@uuid", customerUUID)

                    Dim imageData As Object = cmd.ExecuteScalar()
                    If imageData IsNot Nothing AndAlso Not Convert.IsDBNull(imageData) Then
                        ' Convert VARBINARY to Image
                        Dim bytes() As Byte = CType(imageData, Byte())
                        Using ms As New MemoryStream(bytes)
                            ShowFace.picImg.Image = Image.FromStream(ms)
                        End Using
                    Else
                        ShowFace.picImg.Image = Nothing
                        MessageBox.Show("No image found for this UUID.")
                    End If
                End Using
            Catch ex As Exception
                MessageBox.Show("Error loading image: " & ex.Message)
            End Try
        End Using

    End Sub

    Private Sub btnShowID_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnShowID.Click
        ShowID.isNewRental = True
        Dim customerUUID As String = txtCustomerId.Text.Trim()
        If String.IsNullOrEmpty(customerUUID) Then
            MessageBox.Show("Please enter a Customer UUID.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As New SqlConnection(connString)
                conn.Open()
                Dim sql As String = "SELECT Front_ID, Back_ID FROM Customers WHERE uuid = @uuid"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@uuid", Guid.Parse(customerUUID))

                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            ' Load Front ID
                            If Not IsDBNull(reader("Front_ID")) Then
                                Dim frontBytes() As Byte = DirectCast(reader("Front_ID"), Byte())
                                Using ms As New MemoryStream(frontBytes)
                                    ShowID.picFront.Image = Image.FromStream(ms)
                                End Using
                            Else
                                ShowID.picFront.Image = My.Resources.no_image
                            End If
                            ShowID.lblUUID.Text = "Customer ID - " & customerUUID
                            ' Load Back ID
                            If Not IsDBNull(reader("Back_ID")) Then
                                Dim backBytes() As Byte = DirectCast(reader("Back_ID"), Byte())
                                Using ms As New MemoryStream(backBytes)
                                    ShowID.picBack.Image = Image.FromStream(ms)
                                End Using
                            Else
                                ShowID.picBack.Image = My.Resources.no_image
                            End If
                        Else
                            MessageBox.Show("No customer found with this UUID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            ShowID.picFront.Image = My.Resources.no_image
                            ShowID.picBack.Image = My.Resources.no_image
                        End If
                    End Using
                End Using
            End Using

            ' Show the form
            Main.Enabled = False
            ShowID.panelControl.Visible = False
            ShowID.Show()
            ShowID.BringToFront()
        Catch ex As Exception
            MessageBox.Show("Error loading customer ID images: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
