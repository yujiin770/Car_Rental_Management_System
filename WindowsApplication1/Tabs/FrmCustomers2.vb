Imports System.Data.SqlClient
Imports Guna.UI2.WinForms
Imports System.IO

Public Class FrmCustomers2
    Private customersTable As DataTable
    Public frmEditCustomer As FrmCustomerCRUD = Nothing
    Public customerID As String

    ' ======================== VIEW DATA ========================
    Public Sub viewData()
        Try
            Dim sql As String =
                "SELECT c.customer_id AS [ID], c.first_name + ' ' + c.last_name AS [Full Name], " &
                "c.license_no AS [License No], c.phone AS [Contact No], c.gender AS [Gender], c.nationality AS [Nationality], " &
                "c.created_at AS [Join Date], c.updated_at AS [Updated At], COUNT(r.rental_id) AS [Total Rentals] " &
                "FROM Customers c LEFT JOIN Rentals r ON c.customer_id = r.customer_id " &
                "GROUP BY c.customer_id, c.first_name, c.last_name, c.license_no, c.phone, c.gender, c.nationality, c.created_at, c.updated_at " &
                "ORDER BY [Total Rentals] DESC"

            Using adapter As New SqlDataAdapter(sql, connString)
                customersTable = New DataTable()
                adapter.Fill(customersTable)
                dgvCustomers.DataSource = customersTable
                FormatGrid()
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading customers: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadCustomerIDs(ByVal customerId As Integer)
        Try
            Dim sql As String = "SELECT Front_ID, Back_ID FROM Customers WHERE customer_id=@id"
            Using conn As New SqlConnection(connString), cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@id", customerId)
                conn.Open()
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        ' Front ID
                        If reader("Front_ID") IsNot DBNull.Value Then
                            Dim frontBytes() As Byte = DirectCast(reader("Front_ID"), Byte())
                            Using ms As New MemoryStream(frontBytes)
                                ShowID.picFront.Image = Image.FromStream(ms)
                            End Using
                        Else
                            ShowID.picFront.Image = My.Resources.no_image
                        End If

                        ' Back ID
                        If reader("Back_ID") IsNot DBNull.Value Then
                            Dim backBytes() As Byte = DirectCast(reader("Back_ID"), Byte())
                            Using ms As New MemoryStream(backBytes)
                                ShowID.picBack.Image = Image.FromStream(ms)
                            End Using
                        Else
                            ShowID.picBack.Image = My.Resources.no_image
                        End If
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading customer IDs: " & ex.Message)
        End Try
    End Sub


    Private Sub FormatGrid()
        dgvCustomers.Columns("ID").Width = 50
        dgvCustomers.Columns("Full Name").Width = 140
        dgvCustomers.Columns("License No").Width = 110
        dgvCustomers.Columns("Contact No").Width = 110
        dgvCustomers.Columns("Gender").Width = 50
        dgvCustomers.Columns("Nationality").Width = 90
        dgvCustomers.Columns("Updated At").Width = 140
        dgvCustomers.Columns("Total Rentals").Width = 50
        dgvCustomers.Columns("Join Date").Visible = False
    End Sub

    ' ======================== FORM LOAD ========================
    Private Sub FrmCustomers2_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        viewData()
        ApplyRoundedCornersWithOutline(Me)
        AddButtonColumns()
    End Sub

    Private Sub AddButtonColumns()
        If dgvCustomers.Columns("Edit") Is Nothing Then
            Dim btnEditCol As New DataGridViewButtonColumn With {
                .Name = "Edit",
                .HeaderText = "Edit",
                .Text = "Edit",
                .UseColumnTextForButtonValue = True
            }
            dgvCustomers.Columns.Add(btnEditCol)
        End If
        If dgvCustomers.Columns("QR") Is Nothing Then
            Dim btnQRCol As New DataGridViewButtonColumn With {
                .Name = "QR",
                .HeaderText = "QR",
                .Text = "QR",
                .UseColumnTextForButtonValue = True
            }
            dgvCustomers.Columns.Add(btnQRCol)
        End If
    End Sub

    ' ======================== DATAGRID CELL CLICK ========================
    Private Sub dgvCustomers_CellClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs) Handles dgvCustomers.CellClick
        If e.RowIndex < 0 Then Exit Sub
        Dim row As DataGridViewRow = dgvCustomers.Rows(e.RowIndex)

        Select Case dgvCustomers.Columns(e.ColumnIndex).Name
            Case "Edit" : Main.Enabled = False : OpenEditForm(row)
            Case "QR" : ShowQR(row)
            Case Else : LoadCustomerPicture(row.Cells("ID").Value)
        End Select
    End Sub

    Private Sub LoadCustomerPicture(ByVal customerId As Integer)

        Dim sql As String = "SELECT customer_image FROM Customers WHERE customer_id=@id"
        Using conn As New SqlConnection(connString), cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@id", customerId)
            conn.Open()
            Dim imgObj = cmd.ExecuteScalar()

            If imgObj IsNot DBNull.Value Then
                Dim imgBytes As Byte() = DirectCast(imgObj, Byte())
                Using ms As New MemoryStream(imgBytes)
                    picCustomerPicture.Image = New Bitmap(ms)
                End Using
            Else
                picCustomerPicture.Image = My.Resources.no_image
            End If
        End Using
        If frmEditCustomer IsNot Nothing Then
            If Not frmEditCustomer.GenerateQRCode() Then
                Exit Sub
            End If
        End If
    End Sub

    ' ======================== OPEN EDIT CUSTOMER ========================
    Private Sub OpenEditForm(ByVal row As DataGridViewRow)
        Try
            If frmEditCustomer Is Nothing OrElse frmEditCustomer.IsDisposed Then frmEditCustomer = New FrmCustomerCRUD()
            frmEditCustomer.txtID.Text = row.Cells("ID").Value.ToString()

            Dim names = row.Cells("Full Name").Value.ToString().Split(" "c)
            frmEditCustomer.txtFN.Text = names(0)
            frmEditCustomer.txtLN.Text = If(names.Length > 1, names(1), "")

            frmEditCustomer.cmbLicense.Text = row.Cells("License No").Value.ToString()
            frmEditCustomer.txtPhone.Text = row.Cells("Contact No").Value.ToString()
            frmEditCustomer.cmbGender.SelectedItem = row.Cells("Gender").Value.ToString()
            frmEditCustomer.txtNationality.Text = row.Cells("Nationality").Value.ToString()

            frmEditCustomer.dtpJoinDate.Value = SafeDate(row.Cells("Join Date").Value)
            frmEditCustomer.dtpJoinTime.Value = SafeDate(row.Cells("Join Date").Value)
            frmEditCustomer.dtpDateUpdatedAt.Value = SafeDate(row.Cells("Updated At").Value)
            frmEditCustomer.dtpTimeUpdatedAt.Value = SafeDate(row.Cells("Updated At").Value)

            ' Load full details from DB
            Using conn As New SqlConnection(connString)
                Dim sql As String = "SELECT email, address, date_of_birth, status, customer_image FROM Customers WHERE customer_id=@id"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", frmEditCustomer.txtID.Text)
                    conn.Open()
                    Using reader = cmd.ExecuteReader()
                        If reader.Read() Then
                            frmEditCustomer.txtEmail.Text = reader("email").ToString()
                            frmEditCustomer.txtAddress.Text = reader("address").ToString()
                            frmEditCustomer.dtpDateOfBirth.Value = SafeDate(reader("date_of_birth"))
                            frmEditCustomer.txtStatus.SelectedItem = If(frmEditCustomer.txtStatus.Items.Contains(reader("status").ToString()), reader("status").ToString(), Nothing)

                            ' Customer Image
                            frmEditCustomer.ImgVehicle.Image = LoadImageFromBytes(reader("customer_image"), True)
                        End If
                    End Using
                End Using
            End Using

            frmEditCustomer.lblTopBarIndicator.Text = "Customer Details > Edit Customer"
            frmEditCustomer.btnAdd.Visible = False
            frmEditCustomer.btnUpdate.Visible = True
            frmEditCustomer.Show()
            frmEditCustomer.BringToFront()
            frmEditCustomer.GenerateQRCode()
        Catch ex As Exception
            MessageBox.Show("Error opening customer: " & ex.Message)
        End Try
    End Sub

    Private Function LoadImageFromBytes(ByVal obj As Object, Optional ByVal isDefaultNoImage As Boolean = False) As Image
        If obj IsNot DBNull.Value Then
            Dim bytes() As Byte = DirectCast(obj, Byte())
            If bytes IsNot Nothing AndAlso bytes.Length > 0 Then
                Using ms As New MemoryStream(bytes)
                    Return Image.FromStream(ms)
                End Using
            End If
        End If
        Return If(isDefaultNoImage, My.Resources.no_image, Nothing)
    End Function

    ' ======================== SHOW QR ========================
    Friend Sub ShowQR(ByVal row As DataGridViewRow)
        Try
            ' --- Get customer_id from selected row ---
            Dim customerId As Integer = Convert.ToInt32(row.Cells("ID").Value)

            ' --- Get customer UUID and full name ---
            Dim dt As DataTable = Utilities.GetDataTable(
                "SELECT uuid, first_name + ' ' + last_name AS FullName FROM Customers WHERE customer_id=@id",
                New List(Of SqlParameter) From {New SqlParameter("@id", customerId)}
            )

            If dt.Rows.Count = 0 Then
                MsgBox("Customer not found in database.", MsgBoxStyle.Exclamation)
                Exit Sub
            End If

            ' --- Ensure UUID exists ---
            Dim customerUUID As String = dt.Rows(0)("uuid").ToString()
            If String.IsNullOrWhiteSpace(customerUUID) Then
                MsgBox("Customer UUID is missing.", MsgBoxStyle.Exclamation)
                Exit Sub
            End If

            ' --- Generate QR code using UUID ---
            Dim QR_Generator As New MessagingToolkit.QRCode.Codec.QRCodeEncoder With {
                .QRCodeVersion = 3,
                .QRCodeScale = 6,
                .QRCodeErrorCorrect = MessagingToolkit.QRCode.Codec.QRCodeEncoder.ERROR_CORRECTION.M
            }

            Dim qrBmp As Bitmap = QR_Generator.Encode(customerUUID)

            ' --- Add white border ---
            Dim borderSize As Integer = 10
            Dim borderedBmp As New Bitmap(qrBmp.Width + borderSize * 2, qrBmp.Height + borderSize * 2)
            Using g As Graphics = Graphics.FromImage(borderedBmp)
                g.Clear(Color.White)
                g.DrawImage(qrBmp, New Rectangle(borderSize, borderSize, qrBmp.Width, qrBmp.Height))
            End Using

            ' --- Display QR code in frmQR ---
            frmQR.label.Text = dt.Rows(0)("FullName").ToString()
            frmQR.picQR.Image = borderedBmp
            frmQR.Show()
            frmQR.BringToFront()

        Catch ex As Exception
            MessageBox.Show("Error generating QR: " & ex.Message, "QR Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub



    ' ======================== SAFE DATE ========================
    Private Function SafeDate(ByVal val As Object) As DateTime
        If IsDBNull(val) OrElse val Is Nothing Then Return DateTime.Now
        Return Convert.ToDateTime(val)
    End Function

    ' ======================== DASHBOARD / ADD CUSTOMER ========================
    Private Sub DashboardBtn_Click(ByVal sender As Object, ByVal e As EventArgs) Handles DashboardBtn.Click
        FrmCustomerCRUD.lblTopBarIndicator.Text = "Customer Details > Add Customer"
        FrmCustomerCRUD.btnAdd.Visible = True
        FrmCustomerCRUD.btnUpdate.Visible = False
        Me.Enabled = False
        FrmCustomerCRUD.Show()
        FrmCustomerCRUD.BringToFront()
    End Sub

    ' ======================== SEARCH ========================
    Private Sub txtSearch_TextChanged(ByVal sender As Object, ByVal e As EventArgs) Handles txtSearch.TextChanged
        If customersTable Is Nothing Then Exit Sub
        Dim dv As New DataView(customersTable)
        dv.RowFilter = String.Format("[Full Name] LIKE '%{0}%' OR [License No] LIKE '%{0}%' OR [Contact No] LIKE '%{0}%'", txtSearch.Text.Replace("'", "''"))
        dgvCustomers.DataSource = dv
    End Sub

    ' ======================== NEW RENT ========================
    Private Sub btnNewRent_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim selectedRow As DataGridViewRow = dgvCustomers.CurrentRow
        customerID = selectedRow.Cells("ID").Value.ToString()
        NewRentalCustomer.txtCustomerId.Text = customerID
        NewRentalCustomer.QRFind_Process()
        Me.Hide()
        Main.Enabled = True
        Main.BringToFront()
    End Sub

    ' ======================== FORM EVENTS ========================
    Private Sub FrmCustomers2_VisibleChanged(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.VisibleChanged
        viewData()
    End Sub

    Private Sub Guna2ControlBox2_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Guna2ControlBox2.Click
        Main.Enabled = True
        Main.BringToFront()
    End Sub

    Private Sub FrmCustomers2_FormClosed(ByVal sender As Object, ByVal e As FormClosedEventArgs) Handles MyBase.FormClosed
        Main.Enabled = True
        Main.BringToFront()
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

    Private Sub btnShowID_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnShowID.Click
        ShowID.isNewRental = False
        ShowID.panelControl.Visible = True
        If dgvCustomers.CurrentRow IsNot Nothing Then
            Dim customerId As Integer = Convert.ToInt32(dgvCustomers.CurrentRow.Cells("ID").Value)

            ' Create a new instance of ShowID
            Dim frmShowID As New ShowID()
            frmShowID.CustomerID = customerId

            ' Load the images for this customer
            ShowID.LoadCustomerIDs()

            ' Show the form
            frmShowID.Show()
            frmShowID.BringToFront()
            Me.Enabled = False
        End If
    End Sub

    Private Sub btnShowRentedVehicle_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnShowRentedVehicle.Click
        ShowRentedVehicle.isCustomer2Find = False
        Me.Enabled = False
        ShowRentedVehicle.Show()
        ShowRentedVehicle.BringToFront()
    End Sub
End Class
