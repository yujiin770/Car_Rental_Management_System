Imports System.Data.SqlClient
Imports Guna.UI2.WinForms

Public Class frmCustomers

    Dim btnList As New List(Of Guna2Button)  ' Keep track of dynamic buttons

    Sub viewData()
        Dim sql As String = "SELECT c.customer_id AS [ID], c.first_name + ' ' + c.last_name AS [Full Name], c.license_no AS [License No], c.phone AS [Contact No], c.join_date AS [Join Date], COUNT(r.rental_id) AS [Total Rentals] " &
                            "FROM Customers c LEFT JOIN Rentals r ON c.customer_id = r.customer_id " &
                            "GROUP BY c.customer_id, c.first_name, c.last_name, c.license_no, c.phone, c.join_date " &
                            "ORDER BY [Total Rentals] DESC"
        Dim adapter As New SqlDataAdapter(sql, connString)
        Dim data As New DataTable
        adapter.Fill(data)
        dgvCustomers.DataSource = data
    End Sub

    Private Sub frmCustomers_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        viewData()

        ' Add Actions column if it doesn't exist
        If dgvCustomers.Columns("Actions") Is Nothing Then
            Dim actionCol As New DataGridViewTextBoxColumn()
            actionCol.Name = "Actions"
            actionCol.HeaderText = "Actions"
            actionCol.ReadOnly = True
            dgvCustomers.Columns.Add(actionCol)
        End If

        ' Add Guna buttons
        AddGunaButtons()
    End Sub

    ' Add Guna2 buttons over the Actions column
    Private Sub AddGunaButtons()
        ' Remove old buttons
        For Each b In btnList
            dgvCustomers.Controls.Remove(b)
        Next
        btnList.Clear()

        ' Loop through each row
        For i As Integer = 0 To dgvCustomers.Rows.Count - 1
            Dim rowIndex As Integer = i  ' Capture current row index

            Dim cellRect As Rectangle = dgvCustomers.GetCellDisplayRectangle(dgvCustomers.Columns("Actions").Index, rowIndex, True)
            If cellRect.Width <= 0 Or cellRect.Height <= 0 Then Continue For

            ' ---- Edit Button ----
            Dim btnEdit As New Guna2Button()
            btnEdit.Text = "Edit"
            btnEdit.Size = New Size(cellRect.Width \ 2 - 2, cellRect.Height - 2)
            btnEdit.Location = New Point(cellRect.X, cellRect.Y)
            btnEdit.FillColor = Color.FromArgb(0, 120, 215)
            btnEdit.ForeColor = Color.White
            btnEdit.HoverState.FillColor = Color.FromArgb(0, 150, 245)
            btnEdit.Font = New Font("Segoe UI", 9, FontStyle.Bold)

            ' Use captured rowIndex instead of i
            AddHandler btnEdit.Click, Sub(s, ev)
                                          MessageBox.Show("Edit clicked for " & dgvCustomers.Rows(rowIndex).Cells("Full Name").Value)
                                      End Sub
            dgvCustomers.Controls.Add(btnEdit)
            btnList.Add(btnEdit)

            ' ---- QR Button ----
            Dim btnQR As New Guna2Button()
            btnQR.Text = "QR"
            btnQR.Size = New Size(cellRect.Width \ 2 - 2, cellRect.Height - 2)
            btnQR.Location = New Point(cellRect.X + cellRect.Width \ 2, cellRect.Y)
            btnQR.FillColor = Color.FromArgb(0, 120, 215)
            btnQR.ForeColor = Color.White
            btnQR.HoverState.FillColor = Color.FromArgb(0, 150, 245)
            btnQR.Font = New Font("Segoe UI", 9, FontStyle.Bold)
            AddHandler btnQR.Click, Sub(s, ev)
                                        MessageBox.Show("QR clicked for " & dgvCustomers.Rows(rowIndex).Cells("Full Name").Value)
                                    End Sub
            dgvCustomers.Controls.Add(btnQR)
            btnList.Add(btnQR)
        Next

    End Sub

    ' Reposition buttons when scrolling
    Private Sub dgvCustomers_Scroll(ByVal sender As Object, ByVal e As ScrollEventArgs) Handles dgvCustomers.Scroll
        AddGunaButtons()
    End Sub

    ' Reposition buttons when resizing
    Private Sub dgvCustomers_Resize(ByVal sender As Object, ByVal e As EventArgs) Handles dgvCustomers.Resize
        AddGunaButtons()
    End Sub

End Class
