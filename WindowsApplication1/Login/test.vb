Imports System.Data.SqlClient
Imports System.IO

Public Class test

    ' Connection string will be set dynamically
    Private connString As String = ""

    Private Sub Form1_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
       
    End Sub

    Private Sub Guna2Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Guna2Button1.Click
        ' Open file dialog to pick .mdf file
        Using ofd As New OpenFileDialog()
            ofd.Filter = "SQL Server Database Files (*.mdf)|*.mdf"
            ofd.Title = "Select a CarRental Database"

            If ofd.ShowDialog() = DialogResult.OK Then
                Dim mdfPath As String = ofd.FileName

                ' Check if the file exists
                If Not File.Exists(mdfPath) Then
                    MessageBox.Show("File not found.")
                    Return
                End If

                ' Build connection string for selected .mdf file
                connString = "Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=" & mdfPath & ";Integrated Security=True;Connect Timeout=30"

                ' Load data
                LoadCustomers()
            End If
        End Using
    End Sub

    Private Sub LoadCustomers()
        If String.IsNullOrEmpty(connString) Then
            MessageBox.Show("No database selected.")
            Return
        End If

        Using conn As New SqlConnection(connString)
            Dim cmd As New SqlCommand("SELECT * FROM Customers", conn)
            Dim adapter As New SqlDataAdapter(cmd)
            Dim table As New DataTable()

            Try
                adapter.Fill(table)
                dgv.DataSource = table
            Catch ex As Exception
                MessageBox.Show("Error loading data: " & ex.Message)
            End Try
        End Using
    End Sub
End Class
