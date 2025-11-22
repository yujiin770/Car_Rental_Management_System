Imports System.Data.SqlClient
Imports Newtonsoft.Json
Imports System.Globalization
Imports System.Text.RegularExpressions
Public Class FrmRecycleBin

    ' --- Load Recycle Bin Data ---
    Private Sub LoadRecycleBin()
        Try
            Using conn As New SqlConnection(connString)
                Dim sql As String = "SELECT RecycleID AS [ID], TableName AS [Table Name], RecordID AS [Record ID], " &
                                    "DeletedData AS [Deleted Data], DeletedBy AS [Deleted By], DeletedOn AS [Deleted On] " &
                                    "FROM RecycleBin ORDER BY DeletedOn DESC"

                Using adapter As New SqlDataAdapter(sql, conn)
                    Dim data As New DataTable()
                    adapter.Fill(data)
                    dgvRecycle.DataSource = data
                End Using

                ' Optional: Set column widths
                If dgvRecycle.Columns.Count >= 5 Then
                    dgvRecycle.Columns("ID").Width = 50
                    dgvRecycle.Columns("Table Name").Width = 120
                    dgvRecycle.Columns("Record ID").Width = 60
                    dgvRecycle.Columns("Deleted By").Width = 150
                    dgvRecycle.Columns("Deleted On").Width = 150
                End If

                ' Hide Deleted Data column
                If dgvRecycle.Columns.Contains("Deleted Data") Then
                    dgvRecycle.Columns("Deleted Data").Visible = False
                End If

            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading Recycle Bin: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' --- Form Load & VisibleChanged ---
    Private Sub FrmRecycleBin_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        LoadRecycleBin()
    End Sub

    Private Sub FrmRecycleBin_VisibleChanged(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.VisibleChanged
        LoadRecycleBin()
    End Sub

    ' --- Refresh Button ---
    Private Sub btnRefresh_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnRefresh.Click
        LoadRecycleBin()
    End Sub

    ' --- Restore Record ---
    Private Sub btnRestore_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnRestore.Click

        Dim selectedRow As DataGridViewRow = dgvRecycle.CurrentRow
        If selectedRow Is Nothing Then
            MsgBox("Please select a row to restore.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        Dim recycleID As Integer = Convert.ToInt32(selectedRow.Cells("ID").Value)
        Dim tableName As String = selectedRow.Cells("Table Name").Value.ToString()
        Dim deletedData As String = selectedRow.Cells("Deleted Data").Value.ToString()
        Dim deletedText As String = txtDeletedData.Text

        ' Optional: split by comma and add line breaks for readability
        Dim formattedText As String = String.Join(vbCrLf, deletedText.Split(","c).Select(Function(s) s.Trim()))

        If MsgBox("Do you want to restore this '" & tableName & "' data?" & vbCrLf & vbCrLf & "<<<<<<<<<< metadata >>>>>>>>>>" & vbCrLf & formattedText, MsgBoxStyle.YesNo Or MsgBoxStyle.Question, "Confirm Restore") <> MsgBoxResult.Yes Then
            Exit Sub
        End If

        Dim dict As Dictionary(Of String, String) = Nothing
        Try
            dict = JsonConvert.DeserializeObject(Of Dictionary(Of String, String))(deletedData)
            If dict Is Nothing OrElse dict.Count = 0 Then
                MsgBox("Deleted data is empty or invalid. Cannot restore.", MsgBoxStyle.Critical)
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox("Error parsing deleted data: " & ex.Message, MsgBoxStyle.Critical)
            Exit Sub
        End Try

        Using conn As New SqlConnection(connString)
            conn.Open()
            Try
                ' --- Get identity and computed columns ---
                Dim identityCol As String = Nothing
                Dim computedCols As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
                Using cmd As New SqlCommand("SELECT COLUMN_NAME, COLUMNPROPERTY(object_id(TABLE_NAME), COLUMN_NAME, 'IsIdentity') AS IsIdentity, " &
                                            "COLUMNPROPERTY(object_id(TABLE_NAME), COLUMN_NAME, 'IsComputed') AS IsComputed " &
                                            "FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME=@table", conn)
                    cmd.Parameters.AddWithValue("@table", tableName)
                    Using rdr = cmd.ExecuteReader()
                        While rdr.Read()
                            Dim colName As String = rdr("COLUMN_NAME").ToString()
                            If CInt(rdr("IsIdentity")) = 1 Then identityCol = colName
                            If CInt(rdr("IsComputed")) = 1 Then computedCols.Add(colName)
                        End While
                    End Using
                End Using

                ' --- Enable IDENTITY_INSERT if needed ---
                If Not String.IsNullOrEmpty(identityCol) Then
                    Using cmd As New SqlCommand("SET IDENTITY_INSERT " & tableName & " ON", conn)
                        cmd.ExecuteNonQuery()
                    End Using
                End If

                ' --- Build insert columns and values ---
                Dim columns As New List(Of String)
                Dim values As New List(Of String)

                For Each kvp In dict
                    Dim colName As String = kvp.Key
                    If computedCols.Contains(colName) Then Continue For

                    columns.Add(colName)

                    Select Case colName.ToLower()
                        Case "vehicle_image", "customer_image", "front_id", "back_id"
                            If String.IsNullOrEmpty(kvp.Value) OrElse kvp.Value.ToLower() = "null" Then
                                values.Add("NULL")
                            Else
                                Dim hexValue As String = kvp.Value.Replace("0x", "")
                                values.Add("CONVERT(varbinary(max), '" & hexValue & "', 2)")
                            End If
                        Case "isactive"
                            values.Add(If(kvp.Value.ToLower() = "true", "1", "0"))
                        Case Else
                            values.Add("'" & kvp.Value.Replace("'", "''") & "'")
                    End Select
                Next

                ' --- Insert Record ---
                Dim sqlInsert As String = "INSERT INTO " & tableName & " (" & String.Join(",", columns) & ") VALUES (" & String.Join(",", values) & ")"
                Using cmd As New SqlCommand(sqlInsert, conn)
                    cmd.ExecuteNonQuery()
                End Using

                ' --- Disable IDENTITY_INSERT if needed ---
                If Not String.IsNullOrEmpty(identityCol) Then
                    Using cmd As New SqlCommand("SET IDENTITY_INSERT " & tableName & " OFF", conn)
                        cmd.ExecuteNonQuery()
                    End Using
                End If

                ' --- Remove from RecycleBin ---
                Using cmd As New SqlCommand("DELETE FROM RecycleBin WHERE RecycleID=@ID", conn)
                    cmd.Parameters.AddWithValue("@ID", recycleID)
                    cmd.ExecuteNonQuery()
                End Using

                Utilities.InsertSystemLog(String.Format("Restored record from {0} | RecycleID: {1}", tableName, recycleID), "RecycleBin")
                MsgBox("Record restored successfully.", MsgBoxStyle.Information)
                LoadRecycleBin()

            Catch ex As Exception
                MsgBox("Error restoring record: " & ex.Message, MsgBoxStyle.Critical)
            End Try
        End Using
    End Sub


    ' --- Permanent Delete Record ---
    Private Sub btnDelete_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnDelete.Click
        Dim selectedRow As DataGridViewRow = dgvRecycle.CurrentRow
        If selectedRow Is Nothing Then
            MsgBox("Please select a row to delete permanently.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        Dim result As MsgBoxResult = MsgBox("Are you sure you want to permanently delete this record? This cannot be undone.", MsgBoxStyle.YesNo Or MsgBoxStyle.Critical, "Confirm Permanent Delete")
        If result <> MsgBoxResult.Yes Then Exit Sub

        Try
            Dim recycleID As Integer = Convert.ToInt32(selectedRow.Cells("ID").Value)
            Using conn As New SqlConnection(connString)
                conn.Open()
                Using cmd As New SqlCommand("DELETE FROM RecycleBin WHERE RecycleID=@ID", conn)
                    cmd.Parameters.AddWithValue("@ID", recycleID)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MsgBox("Record permanently deleted.", MsgBoxStyle.Information)
            LoadRecycleBin()
        Catch ex As Exception
            MsgBox("Error deleting record: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    ' --- Display DeletedData JSON in one line, excluding 0x values ---
    Private Sub dgvRecycle_CellClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs) Handles dgvRecycle.CellClick
        If e.RowIndex < 0 Then Return

        Dim selectedRow As DataGridViewRow = dgvRecycle.Rows(e.RowIndex)
        Dim deletedDataObj As Object = selectedRow.Cells("Deleted Data").Value
        If deletedDataObj Is Nothing OrElse IsDBNull(deletedDataObj) Then
            txtDeletedData.Text = ""
            Return
        End If

        Dim deletedData As String = deletedDataObj.ToString()

        Try
            ' Deserialize safely
            Dim dict As Dictionary(Of String, String) = JsonConvert.DeserializeObject(Of Dictionary(Of String, String))(deletedData)
            If dict IsNot Nothing Then
                ' Convert to one-line text, ignore binary (starts with 0x)
                Dim oneLine As String = String.Join(", ", dict.Where(Function(kvp) Not kvp.Value.StartsWith("0x")).Select(Function(kvp) kvp.Key & ": " & kvp.Value))
                txtDeletedData.Text = oneLine
            Else
                txtDeletedData.Text = deletedData
            End If
        Catch ex As Exception
            ' Fallback: just show the raw JSON
            txtDeletedData.Text = deletedData
        End Try
    End Sub


End Class
