Imports System.Data.SqlClient
Public Class FrmReturnCarSettings

    Sub LoadData()
        'For Settings Table
        Try
            Dim sql1 As String = "SELECT * FROM Settings"
            Using conn As New SqlConnection(connString)
                Using cmd As New SqlCommand(sql1, conn)
                    conn.Open()
                    Using reader = cmd.ExecuteReader()
                        If reader.Read() Then
                            txtFuelRefillFee.Text = Convert.ToDecimal(reader("fuel_fee")).ToString("N2")
                            txtLateFee.Text = Convert.ToDecimal(reader("late_fee")).ToString("N2")
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MsgBox("Error loading fees: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub btnChangeFee_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnChangeFee.Click
        Try
            ' Validate inputs
            Dim newFuelFee As Decimal
            Dim newLateFee As Decimal

            If Not Decimal.TryParse(txtFuelRefillFee.Text.Trim(), newFuelFee) Then
                MsgBox("Invalid fuel fee value.", MsgBoxStyle.Exclamation)
                Return
            End If

            If Not Decimal.TryParse(txtLateFee.Text.Trim(), newLateFee) Then
                MsgBox("Invalid late fee value.", MsgBoxStyle.Exclamation)
                Return
            End If

            ' Update the Settings table (assuming isOnline = 0)
            Dim sql As String = "UPDATE Settings SET fuel_fee = @FuelFee, late_fee = @LateFee WHERE isOnline = 0"
            Using conn As New SqlConnection(connString)
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@FuelFee", newFuelFee)
                    cmd.Parameters.AddWithValue("@LateFee", newLateFee)
                    conn.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MsgBox("Fees updated successfully!", MsgBoxStyle.Information)

        Catch ex As Exception
            MsgBox("Error updating fees: " & ex.Message, MsgBoxStyle.Critical)
        End Try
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

    Private Sub FrmReturnCarSettings_FormClosed(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed
        Main.Enabled = True
        Main.BringToFront()
    End Sub

    Private Sub FrmReturnCarSettings_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.VisibleChanged
        LoadData()
    End Sub

    Private Sub Guna2ControlBox2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Guna2ControlBox2.Click
        Main.Enabled = True
        Main.BringToFront()
    End Sub
End Class