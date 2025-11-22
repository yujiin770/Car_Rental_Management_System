Imports System.Data.SqlClient
Imports System.IO
Imports System.Drawing.Imaging

Public Class ShowID
    Public CustomerID As Integer ' Must be set before showing form

    ' ---------- Drag window ----------
    Private isDragging As Boolean = False
    Private offset As Point

    ' ---------- Flags for default images ----------
    Private frontIsDefault As Boolean = True
    Private backIsDefault As Boolean = True

    ' ---------- Drag Handlers ----------
    Private Sub windowControl_MouseDown(ByVal sender As Object, ByVal e As MouseEventArgs) Handles windowControl.MouseDown
        If e.Button = MouseButtons.Left Then
            isDragging = True
            Dim control As Control = CType(sender, Control)
            Dim screenPos As Point = control.PointToScreen(e.Location)
            offset = New Point(screenPos.X - Me.Left, screenPos.Y - Me.Top)
        End If
    End Sub

    Private Sub windowControl_MouseMove(ByVal sender As Object, ByVal e As MouseEventArgs) Handles windowControl.MouseMove
        If isDragging Then
            Me.Left = Cursor.Position.X - offset.X
            Me.Top = Cursor.Position.Y - offset.Y
        End If
    End Sub

    Private Sub windowControl_MouseUp(ByVal sender As Object, ByVal e As MouseEventArgs) Handles windowControl.MouseUp
        isDragging = False
    End Sub

    ' ---------- Form Close ----------
    Public isNewRental As Boolean
    Private Sub Guna2ControlBox2_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Guna2ControlBox2.Click
        If isNewRental Then
            Main.Enabled = True
            Main.BringToFront()
        Else
            FrmCustomers2.Enabled = True
            FrmCustomers2.BringToFront()
        End If
    End Sub

    Private Sub ShowID_FormClosed(ByVal sender As Object, ByVal e As FormClosedEventArgs) Handles MyBase.FormClosed
        If isNewRental Then
            Main.Enabled = True
            Main.BringToFront()
        Else
            FrmCustomers2.Enabled = True
            FrmCustomers2.BringToFront()
        End If
    End Sub

    ' ---------- Form Load ----------
    Private Sub ShowID_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        If CustomerID <> 0 Then LoadCustomerIDs()
    End Sub

    ' ---------- Load Existing IDs ----------
    Friend Sub LoadCustomerIDs()
        Try
            Dim sql As String = "SELECT Front_ID, Back_ID FROM Customers WHERE customer_id=@id"
            Using conn As New SqlConnection(connString), cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@id", CustomerID)
                conn.Open()
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        ' Front ID
                        If reader("Front_ID") IsNot DBNull.Value Then
                            Dim frontBytes() As Byte = DirectCast(reader("Front_ID"), Byte())
                            Using ms As New MemoryStream(frontBytes)
                                picFront.Image = Image.FromStream(ms)
                            End Using
                            frontIsDefault = False
                        Else
                            picFront.Image = My.Resources.no_image
                            frontIsDefault = True
                        End If

                        ' Back ID
                        If reader("Back_ID") IsNot DBNull.Value Then
                            Dim backBytes() As Byte = DirectCast(reader("Back_ID"), Byte())
                            Using ms As New MemoryStream(backBytes)
                                picBack.Image = Image.FromStream(ms)
                            End Using
                            backIsDefault = False
                        Else
                            picBack.Image = My.Resources.no_image
                            backIsDefault = True
                        End If
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading customer IDs: " & ex.Message)
        End Try
    End Sub

    ' ---------- FRONT IMAGE ----------
    Private Sub btnBrowseFrontImage_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBrowseFrontImage.Click
        Using ofd As New OpenFileDialog()
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"
            If ofd.ShowDialog() = DialogResult.OK Then
                picFront.Image = Image.FromFile(ofd.FileName)
                frontIsDefault = False
            End If
        End Using
    End Sub

    Private Sub btnRemoveFrontImage_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnRemoveFrontImage.Click
        picFront.Image = My.Resources.no_image
        frontIsDefault = True
    End Sub

    Private Sub btnUpdateFrontImage_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnUpdateFrontImage.Click
        SaveImageToDatabase("Front_ID", picFront.Image, frontIsDefault)
        MessageBox.Show("Front ID updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' ---------- BACK IMAGE ----------
    Private Sub btnBrowseBackImage_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBrowseBackImage.Click
        Using ofd As New OpenFileDialog()
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"
            If ofd.ShowDialog() = DialogResult.OK Then
                picBack.Image = Image.FromFile(ofd.FileName)
                backIsDefault = False
            End If
        End Using
    End Sub

    Private Sub btnRemoveBackImage_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnRemoveBackImage.Click
        picBack.Image = My.Resources.no_image
        backIsDefault = True
    End Sub

    Private Sub btnUpdateBackImage_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnUpdateBackImage.Click
        SaveImageToDatabase("Back_ID", picBack.Image, backIsDefault)
        MessageBox.Show("Back ID updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' ---------- SAVE IMAGE TO DATABASE ----------
    Private Sub SaveImageToDatabase(ByVal columnName As String, ByVal img As Image, ByVal isDefault As Boolean)
        Try
            Dim sql As String = "UPDATE Customers SET " & columnName & "=@img WHERE customer_id=@id"
            Using conn As New SqlConnection(connString), cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@id", CustomerID)

                ' Explicitly define parameter type
                Dim param As New SqlParameter("@img", SqlDbType.Image)
                If isDefault OrElse img Is Nothing Then
                    param.Value = DBNull.Value
                Else
                    Dim compressedImage As Image = CompressImage(img, 256)
                    Using ms As New MemoryStream()
                        compressedImage.Save(ms, Imaging.ImageFormat.Jpeg)
                        param.Value = ms.ToArray()
                    End Using
                End If

                cmd.Parameters.Add(param)

                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        Catch ex As Exception
            MessageBox.Show("Error saving " & columnName & ": " & ex.Message)
        End Try
    End Sub


    ' ---------- IMAGE COMPRESSION ----------
    Public Function CompressImage(ByVal original As Image, ByVal targetKB As Integer) As Image
        Try
            If original Is Nothing Then Return Nothing
            Dim clonedImage As New Bitmap(original)
            Dim quality As Long = 90
            Dim targetBytes As Long = targetKB * 1024
            Dim ms As New MemoryStream()

            Dim codec As Imaging.ImageCodecInfo = Imaging.ImageCodecInfo.GetImageEncoders().
                First(Function(c) c.FormatID = Imaging.ImageFormat.Jpeg.Guid)
            Dim encoderParams As New Imaging.EncoderParameters(1)

            Do
                ms.SetLength(0)
                encoderParams.Param(0) = New Imaging.EncoderParameter(Imaging.Encoder.Quality, quality)
                clonedImage.Save(ms, codec, encoderParams)
                quality -= 10
            Loop While ms.Length > targetBytes AndAlso quality > 10

            Dim compressed As Image = Image.FromStream(New MemoryStream(ms.ToArray()))
            clonedImage.Dispose()
            ms.Dispose()
            Return compressed
        Catch ex As Exception
            MessageBox.Show("Compression failed: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return original
        End Try
    End Function

End Class
