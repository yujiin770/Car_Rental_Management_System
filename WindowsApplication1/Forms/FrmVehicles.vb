Imports System.Data.SqlClient
Imports Guna.UI2.WinForms
Public Class FrmVehicles

    Dim btnList As New List(Of Guna2Button)  ' Keep track of dynamic buttons

    Sub viewData()
        Dim sql As String = "SELECT car_id AS [ID], make AS [Make], model AS [Model], year AS [Year], plate_no AS [Plate No] " &
                            "FROM Cars " &
                            "ORDER BY car_id ASC"

        Dim adapter As New SqlDataAdapter(sql, connString)
        Dim data As New DataTable
        adapter.Fill(data)
        dgvVehicles.DataSource = data
    End Sub



    Private Sub frmVehicles_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        viewData()

        ' Add Actions column if it doesn't exist
        If dgvVehicles.Columns("Actions") Is Nothing Then
            Dim actionCol As New DataGridViewTextBoxColumn()
            actionCol.Name = "Actions"
            actionCol.HeaderText = "Actions"
            actionCol.ReadOnly = True
            dgvVehicles.Columns.Add(actionCol)
        End If

        ' Add Guna buttons
        AddGunaButtons()
    End Sub

    ' Add Guna2 buttons over the Actions column
    Private Sub AddGunaButtons()
        ' Remove old buttons
        For Each b In btnList
            dgvVehicles.Controls.Remove(b)
        Next
        btnList.Clear()

        ' Loop through each row
        For i As Integer = 0 To dgvVehicles.Rows.Count - 1
            Dim rowIndex As Integer = i  ' Capture current row index

            Dim cellRect As Rectangle = dgvVehicles.GetCellDisplayRectangle(dgvVehicles.Columns("Actions").Index, rowIndex, True)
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
                                          MessageBox.Show("Edit clicked for " & dgvVehicles.Rows(rowIndex).Cells("Plate No").Value)
                                      End Sub
            dgvVehicles.Controls.Add(btnEdit)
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
                                        MessageBox.Show("QR clicked for " & dgvVehicles.Rows(rowIndex).Cells("ID").Value)
                                    End Sub
            dgvVehicles.Controls.Add(btnQR)
            btnList.Add(btnQR)
        Next

    End Sub

    Private Sub lblBtn_minimize_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Main.WindowState = FormWindowState.Minimized
    End Sub
End Class