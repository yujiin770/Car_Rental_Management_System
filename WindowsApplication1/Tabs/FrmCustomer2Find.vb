Imports System.Data.SqlClient
Imports Guna.UI2.WinForms
Imports System.IO

Public Class FrmCustomer2Find
    Private customersTable As DataTable
    Public frmEditCustomer As FrmCustomerCRUD = Nothing
    Public customerUUID As String

    ' ======================== VIEW DATA ========================
    Public Sub viewData()
        Try
            Dim sql As String =
                "SELECT " &
                "c.customer_id AS [ID], " &
                "c.uuid, " &
                "c.first_name + ' ' + c.last_name AS [Full Name], " &
                "c.license_no AS [License No], " &
                "c.phone AS [Contact No], " &
                "c.gender AS [Gender], " &
                "c.nationality AS [Nationality], " &
                "c.created_at AS [Join Date], " &
                "c.updated_at AS [Updated At], " &
                "COUNT(r.rental_id) AS [Total Rentals] " &
                "FROM Customers c " &
                "LEFT JOIN Rentals r ON c.customer_id = r.customer_id " &
                "GROUP BY c.customer_id, c.uuid, c.first_name, c.last_name, " &
                "c.license_no, c.phone, c.gender, c.nationality, c.created_at, c.updated_at " &
                "ORDER BY [Total Rentals] DESC"

            Using adapter As New SqlDataAdapter(sql, connString)
                customersTable = New DataTable()
                adapter.Fill(customersTable)
                dgvCustomers.DataSource = customersTable
            End Using

            ' --- Set visible columns and widths ---
            dgvCustomers.Columns("ID").Visible = True
            dgvCustomers.Columns("ID").Width = 50

            dgvCustomers.Columns("Full Name").Visible = True
            dgvCustomers.Columns("Full Name").Width = 140

            dgvCustomers.Columns("License No").Visible = True
            dgvCustomers.Columns("License No").Width = 110

            dgvCustomers.Columns("Contact No").Visible = True
            dgvCustomers.Columns("Contact No").Width = 110

            dgvCustomers.Columns("Gender").Visible = True
            dgvCustomers.Columns("Gender").Width = 50

            dgvCustomers.Columns("Nationality").Visible = True
            dgvCustomers.Columns("Nationality").Width = 90

            ' --- Hide all other columns ---
            For Each col As DataGridViewColumn In dgvCustomers.Columns
                If Not {"ID", "Full Name", "License No", "Contact No", "Gender", "Nationality"}.Contains(col.Name) Then
                    col.Visible = False
                End If
            Next

            ' --- Add QR button if missing ---
            If dgvCustomers.Columns("QR") Is Nothing Then
                Dim qrBtnCol As New DataGridViewButtonColumn()
                qrBtnCol.Name = "QR"
                qrBtnCol.HeaderText = "QR"
                qrBtnCol.Text = "QR"
                qrBtnCol.Width = 60
                qrBtnCol.UseColumnTextForButtonValue = True
                dgvCustomers.Columns.Add(qrBtnCol)
            End If
            dgvCustomers.Columns("QR").Visible = True

        Catch ex As Exception
            MessageBox.Show("Error loading customers: " & ex.Message)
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
    End Sub

    ' ======================== DATAGRID CELL CLICK ========================
    Private Sub dgvCustomers_CellClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs) Handles dgvCustomers.CellClick
        If e.RowIndex < 0 Then Exit Sub
        Dim row As DataGridViewRow = dgvCustomers.Rows(e.RowIndex)
        Dim uuidValue As String = row.Cells("uuid").Value.ToString()
        LoadCustomerPicture(uuidValue)
        Select Case dgvCustomers.Columns(e.ColumnIndex).Name
            Case "QR"
                FrmCustomers2.ShowQR(row)
        End Select
    End Sub

    Private Sub LoadCustomerPicture(ByVal customerId As String)
        Try
            Dim sql As String = "SELECT customer_image FROM Customers WHERE uuid=@id"
            Using conn As New SqlConnection(connString)
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", customerId)
                    conn.Open()
                    Dim imgObj As Object = cmd.ExecuteScalar()

                    txtUUID.Text = customerId

                    If imgObj Is Nothing OrElse imgObj Is DBNull.Value Then
                        picCustomerPicture.Image = My.Resources.no_image
                    Else
                        Dim imgBytes As Byte() = DirectCast(imgObj, Byte())
                        Using ms As New MemoryStream(imgBytes)
                            picCustomerPicture.Image = New Bitmap(ms)
                        End Using
                    End If
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading customer picture: " & ex.Message)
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


    ' ======================== SEARCH ========================
    Private Sub txtSearch_TextChanged(ByVal sender As Object, ByVal e As EventArgs) Handles txtSearch.TextChanged
        If customersTable Is Nothing Then Exit Sub
        Dim dv As New DataView(customersTable)
        dv.RowFilter = String.Format("[Full Name] LIKE '%{0}%' OR [License No] LIKE '%{0}%' OR [Contact No] LIKE '%{0}%'", txtSearch.Text.Replace("'", "''"))
        dgvCustomers.DataSource = dv
    End Sub

    ' ======================== NEW RENT ========================
    Private Sub btnNewRent_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnNewRent.Click
        Try
            ' --- Ensure a row is selected ---
            If dgvCustomers.CurrentRow Is Nothing Then
                MsgBox("Please select a customer first.", MsgBoxStyle.Exclamation, "No Selection")
                Exit Sub
            End If

            ' --- Get the UUID (customerID variable is already declared globally) ---
            Dim selectedRow As DataGridViewRow = dgvCustomers.CurrentRow
            customerUUID = selectedRow.Cells("uuid").Value.ToString()

            ' --- Assign to NewRentalCustomer form ---
            NewRentalCustomer.txtCustomerId.Text = customerUUID
            NewRentalCustomer.isFindCustomer = True
            NewRentalCustomer.QRFind_Process()

            ' --- Generate QR Code using customerID (UUID) ---
            Dim QR_Generator As New MessagingToolkit.QRCode.Codec.QRCodeEncoder With {
                .QRCodeVersion = 3,
                .QRCodeScale = 6,
                .QRCodeErrorCorrect = MessagingToolkit.QRCode.Codec.QRCodeEncoder.ERROR_CORRECTION.M
            }

            ' --- Encode the UUID ---
            Dim qrBmp As Bitmap = QR_Generator.Encode(customerUUID)

            ' --- Optional: Add white border for better readability ---
            Dim borderSize As Integer = 10
            Dim borderedBmp As New Bitmap(qrBmp.Width + borderSize * 2, qrBmp.Height + borderSize * 2)
            Using g As Graphics = Graphics.FromImage(borderedBmp)
                g.Clear(Color.White)
                g.DrawImage(qrBmp, New Rectangle(borderSize, borderSize, qrBmp.Width, qrBmp.Height))
            End Using

            ' --- Show QR code image on NewRentalCustomer form ---
            NewRentalCustomer.ImgQR.Image = borderedBmp

            ' --- Finalize navigation ---
            Me.Hide()
            Main.Enabled = True
            Main.BringToFront()

        Catch ex As Exception
            MsgBox("Error generating customer QR code: " & ex.Message, MsgBoxStyle.Critical, "QR Code Error")
        End Try
    End Sub


    ' ======================== FORM EVENTS ========================
    Private Sub FrmCustomers2_VisibleChanged(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.VisibleChanged
        viewData()
        If dgvCustomers.Columns("QR") IsNot Nothing Then
            dgvCustomers.Columns("QR").Visible = True
        End If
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

    Private Sub GunaButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GunaButton1.Click
        ShowRentedVehicle.isCustomer2Find = True
        Me.Enabled = False
        ShowRentedVehicle.Show()
        ShowRentedVehicle.BringToFront()
    End Sub
End Class
