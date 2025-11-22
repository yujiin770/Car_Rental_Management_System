Imports System.Data.SqlClient
Imports System.Text.RegularExpressions

Public Class SettingsTabAccount
    Dim conn As SqlConnection = New SqlConnection(connString)

    ' 🟦 LOAD EMPLOYEE DATA
    Sub LoadData()
        Dim sql As String = "SELECT employee_id AS ID, name AS Name, role AS Role, email AS Email, isActive AS Status FROM Employees"
        Using adapter As New SqlDataAdapter(sql, connString)
            Dim data As New DataTable
            adapter.Fill(data)
            dgvUsers.DataSource = data
            dgvUsers.Columns(0).Width = 30
            dgvUsers.Columns(1).Width = 100
            dgvUsers.Columns(2).Width = 60
            dgvUsers.Columns(4).Width = 70
        End Using
        cmbRole.Enabled = True
    End Sub

    ' 🟩 ADD EMPLOYEE
    Private Sub btnAdd_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAdd.Click
        If txtPassword.Text <> txtPasswordConfirm.Text Then
            MessageBox.Show("Passwords do not match!", "Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim emailPattern As String = "^[^@\s]+@[^@\s]+\.[^@\s]+$"
        If Not Regex.IsMatch(txtEmail.Text, emailPattern) Then
            MessageBox.Show("Please enter a valid email address.", "Invalid Email", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim checkQuery As String = "SELECT COUNT(*) FROM Employees WHERE email=@Email"
        Using checkCmd As New SqlCommand(checkQuery, conn)
            checkCmd.Parameters.AddWithValue("@Email", txtEmail.Text)
            conn.Open()
            Dim exists As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())
            conn.Close()
            If exists > 0 Then
                MessageBox.Show("Email already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
        End Using

        Dim isActive As Integer = If(cmbStatus.Text = "Active", 1, 0)
        Dim query As String = "INSERT INTO Employees (name, role, email, password_hash, isActive) VALUES (@name, @role, @email, @password, @isActive)"
        Using cmd As New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@name", txtName.Text)
            cmd.Parameters.AddWithValue("@role", cmbRole.Text)
            cmd.Parameters.AddWithValue("@email", txtEmail.Text)
            cmd.Parameters.AddWithValue("@password", HashPassword(txtPassword.Text))
            cmd.Parameters.AddWithValue("@isActive", isActive)
            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()
        End Using

        InsertSystemLog("Added new employee: " & txtEmail.Text.Trim(), "Settings")
        LoadData()
        MessageBox.Show("Employee added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' 🟨 WHEN ROW CLICKED
    Private Sub dgvUsers_CellClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs) Handles dgvUsers.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvUsers.Rows(e.RowIndex)
            txtID.Text = row.Cells("ID").Value.ToString()
            txtName.Text = row.Cells("Name").Value.ToString()
            txtEmail.Text = row.Cells("Email").Value.ToString()
            cmbRole.Text = row.Cells("Role").Value.ToString()
            cmbStatus.Text = If(Convert.ToBoolean(row.Cells("Status").Value), "Active", "Inactive")
            txtEmail.Enabled = False
            ManageStatusAccess()
        End If
    End Sub

    ' 🟦 UPDATE EMPLOYEE
    Private Sub btnUpdate_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnUpdate.Click
        If txtPassword.Text <> txtPasswordConfirm.Text Then
            MessageBox.Show("Passwords do not match!", "Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim isActive As Integer = If(cmbStatus.Text = "Active", 1, 0)
        Dim query As String = "UPDATE Employees SET name=@name, role=@role, password_hash=@password, isActive=@isActive WHERE employee_id=@id"
        Using cmd As New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@id", txtID.Text)
            cmd.Parameters.AddWithValue("@name", txtName.Text)
            cmd.Parameters.AddWithValue("@role", cmbRole.Text)
            cmd.Parameters.AddWithValue("@password", HashPassword(txtPassword.Text))
            cmd.Parameters.AddWithValue("@isActive", isActive)
            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()
        End Using

        InsertSystemLog("Updated employee: " & txtEmail.Text.Trim(), "Settings")
        LoadData()
        MessageBox.Show("Employee updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' 🟥 DELETE EMPLOYEE
    Private Sub btnDelete_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnDelete.Click
        Try
            If String.IsNullOrWhiteSpace(txtID.Text) Then
                MsgBox("Employee ID is missing.", MsgBoxStyle.Exclamation)
                Exit Sub
            End If

            Dim result As MsgBoxResult = MsgBox("Are you sure you want to delete this employee?", MsgBoxStyle.YesNo Or MsgBoxStyle.Question, "Confirm Delete")
            If result = MsgBoxResult.Yes Then
                Dim employeeId As Integer = Convert.ToInt32(txtID.Text.Trim())
                Dim deletedData As String = ""

                Using conn As New SqlConnection(connString)
                    conn.Open()

                    ' --- 1. Fetch employee record ---
                    Using cmd As New SqlCommand("SELECT * FROM Employees WHERE employee_id=@employee_id", conn)
                        cmd.Parameters.AddWithValue("@employee_id", employeeId)
                        Using reader = cmd.ExecuteReader()
                            If reader.Read() Then
                                deletedData = "{"
                                For i As Integer = 0 To reader.FieldCount - 1
                                    Dim colName As String = reader.GetName(i)
                                    Dim value As String = reader(i).ToString().Replace("""", "'")
                                    deletedData &= """" & colName & """: """ & value & """"
                                    If i < reader.FieldCount - 1 Then deletedData &= ", "
                                Next
                                deletedData &= "}"
                            End If
                        End Using
                    End Using

                    ' --- 2. Insert into RecycleBin ---
                    Using cmd As New SqlCommand("INSERT INTO RecycleBin (TableName, RecordID, DeletedData, DeletedBy, DeletedOn) VALUES (@TableName, @RecordID, @DeletedData, @DeletedBy, @DeletedOn)", conn)
                        cmd.Parameters.AddWithValue("@TableName", "Employees")
                        cmd.Parameters.AddWithValue("@RecordID", employeeId.ToString())
                        cmd.Parameters.AddWithValue("@DeletedData", deletedData)
                        cmd.Parameters.AddWithValue("@DeletedBy", Main.lblEmail.Text.Trim())
                        cmd.Parameters.AddWithValue("@DeletedOn", Main.manilaTime.ToString("yyyy-MM-dd HH:mm:ss"))
                        cmd.ExecuteNonQuery()
                    End Using

                    ' --- 3. Delete from Employees ---
                    Using cmd As New SqlCommand("DELETE FROM Employees WHERE employee_id=@employee_id", conn)
                        cmd.Parameters.AddWithValue("@employee_id", employeeId)
                        cmd.ExecuteNonQuery()
                    End Using
                End Using

                InsertSystemLog("Deleted employee: " & txtEmail.Text.Trim(), "Settings")

                ' Refresh UI
                txtID.Clear()
                txtName.Clear()
                txtEmail.Clear()
                txtPassword.Clear()
                txtPasswordConfirm.Clear()
                cmbRole.SelectedIndex = -1
                cmbStatus.SelectedIndex = -1
                txtEmail.Enabled = True

                LoadData()
                MsgBox("Employee moved to recycle bin successfully.", MsgBoxStyle.Information)
            End If

        Catch ex As Exception
            MsgBox("Error deleting employee: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    ' 🟨 REFRESH
    Private Sub btnRefresh_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnRefresh.Click
        txtID.Clear() : txtName.Clear() : txtEmail.Clear() : txtPassword.Clear() : txtPasswordConfirm.Clear()
        cmbRole.Enabled = True : cmbStatus.Enabled = True
        cmbRole.SelectedIndex = -1 : cmbStatus.SelectedIndex = -1 : txtEmail.Enabled = True
        ManageStatusAccess()
    End Sub

    ' 🟩 LOAD EVENTS
    Private Sub SettingsTabAccount_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        cmbStatus.Items.Clear()
        cmbStatus.Items.AddRange(New String() {"Active", "Inactive"})
        LoadData()
        ManageStatusAccess()
    End Sub

    Private Sub SettingsTabAccount_VisibleChanged(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.VisibleChanged
        LoadData()
    End Sub

    ' ---------------- ROLE BASED ACCESS ----------------
    Private Sub ManageStatusAccess()
        Dim currentUserRole As String = ""
        Dim currentUserID As Integer = -1
        Using cmd As New SqlCommand("SELECT employee_id, role FROM Employees WHERE email=@Email", conn)
            cmd.Parameters.AddWithValue("@Email", Main.lblEmail.Text)
            conn.Open()
            Using reader = cmd.ExecuteReader()
                If reader.Read() Then
                    currentUserID = Convert.ToInt32(reader("employee_id"))
                    currentUserRole = reader("role").ToString().ToLower()
                End If
            End Using
            conn.Close()
        End Using

        Dim targetID As Integer = If(String.IsNullOrEmpty(txtID.Text), -1, Convert.ToInt32(txtID.Text))
        Dim targetRole As String = cmbRole.Text.ToLower()

        ' Disable editing own account except name/password
        If targetID = currentUserID Then
            cmbRole.Items.Clear()
            cmbRole.Items.AddRange(New String() {"Owner", "Admin", "Staff"})
            cmbRole.SelectedItem = "Owner"
            cmbStatus.Enabled = False
            cmbRole.Enabled = False
            txtEmail.Enabled = False
            txtName.Enabled = True
            txtPassword.Enabled = True
            txtPasswordConfirm.Enabled = True
            Exit Sub
        End If

        Select Case currentUserRole
            Case "owner"
                cmbRole.Items.Clear()
                cmbRole.Items.AddRange(New String() {"Admin", "Staff"})
                If targetRole = "owner" Then
                    ' Admin cannot edit Owner
                    cmbRole.Items.Clear()
                    cmbRole.Visible = False
                    cmbRole.Enabled = False
                    cmbStatus.Enabled = False
                    txtEmail.Enabled = False
                    txtName.Enabled = False
                    txtPassword.Enabled = False
                    txtPasswordConfirm.Enabled = False
                ElseIf targetRole = "staff" Or targetRole = "admin" Then
                    cmbRole.Visible = True
                    cmbRole.Items.Clear()
                    cmbRole.Items.AddRange(New String() {"Admin", "Staff"})
                    cmbRole.Enabled = True
                    cmbStatus.Enabled = True
                    txtEmail.Enabled = False
                    txtName.Enabled = True
                    txtPassword.Enabled = True
                    txtPasswordConfirm.Enabled = True
                Else
                    cmbRole.Visible = True
                End If
            Case "admin"
                cmbRole.Items.Clear()
                cmbRole.Items.AddRange(New String() {"Owner", "Admin", "Staff"})
                If targetRole = "owner" Then
                    ' Admin cannot edit Owner
                    cmbRole.Items.Clear()
                    cmbRole.Items.AddRange(New String() {"Admin", "Staff"})
                    cmbRole.Enabled = False
                    cmbStatus.Enabled = False
                    txtEmail.Enabled = False
                    txtName.Enabled = False
                    txtPassword.Enabled = False
                    txtPasswordConfirm.Enabled = False
                ElseIf targetRole = "staff" Then
                    cmbRole.Items.Clear()
                    cmbRole.Items.AddRange(New String() {"Admin", "Staff"})
                    cmbRole.Enabled = True
                    cmbStatus.Enabled = True
                    txtEmail.Enabled = False
                    txtName.Enabled = True
                    txtPassword.Enabled = True
                    txtPasswordConfirm.Enabled = True
                Else
                    cmbRole.Enabled = False
                    cmbStatus.Enabled = False
                    txtEmail.Enabled = False
                    txtName.Enabled = False
                    txtPassword.Enabled = False
                    txtPasswordConfirm.Enabled = False
                End If
        End Select

        ' Capitalize first letter
        If Not String.IsNullOrEmpty(targetRole) Then
            cmbRole.Text = Char.ToUpper(targetRole(0)) & targetRole.Substring(1)
        Else
            cmbRole.Text = ""
        End If
    End Sub

End Class
