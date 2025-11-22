Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports System.Data.SqlClient
Imports System.IO

' ---------------- Notification Panel ----------------
Public Class NotificationCardPanel
    Inherits Panel

    Private titleLabel As Label
    Private descriptionLabel As Label
    Private timeLabel As Label
    Private picIcon As PictureBox
    Private slideTimer As New Timer()
    Private slideStep As Integer = 20
    Private targetLeft As Integer
    Private isShowing As Boolean = True
    Private parentForm As Form

    ' Constructor
    Public Sub New(ByVal ownerForm As Form, ByVal title As String, ByVal description As String,
                   Optional ByVal foreColor As Color? = Nothing,
                   Optional ByVal titleColor As Color? = Nothing,
                   Optional ByVal icon As Image = Nothing,
                   Optional ByVal timestamp As Date? = Nothing,
                   Optional ByVal width As Integer = 350,
                   Optional ByVal height As Integer = 80,
                   Optional ByVal top As Integer = 20,
                   Optional ByVal left As Integer = -1)


        Me.parentForm = ownerForm
        Me.Width = width
        Me.Height = height
        Me.BackColor = Color.Gray
        Me.Padding = New Padding(0)
        Me.BorderStyle = BorderStyle.None

        ' Rounded corners
        Dim path As New GraphicsPath()
        path.AddArc(0, 0, 20, 20, 180, 90)
        path.AddArc(Me.Width - 20, 0, 20, 20, 270, 90)
        path.AddArc(Me.Width - 20, Me.Height - 20, 20, 20, 0, 90)
        path.AddArc(0, Me.Height - 20, 20, 20, 90, 90)
        path.CloseAllFigures()
        Me.Region = New Region(path)

        ' PictureBox
        picIcon = New PictureBox() With {
            .Size = New Size(60, 60),
            .Location = New Point(15, 10),
            .SizeMode = PictureBoxSizeMode.StretchImage,
            .Image = icon
        }
        Me.Controls.Add(picIcon)
        picIcon.BringToFront()

        ' Time label
        Dim ts As DateTime = If(timestamp.HasValue, timestamp.Value, DateTime.Now)
        timeLabel = New Label() With {
            .Text = ts.ToString("g"),
            .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 8, FontStyle.Italic),
            .AutoSize = True,
            .Location = New Point(picIcon.Right + 10, 10)
        }
        Me.Controls.Add(timeLabel)

        ' Title label
        titleLabel = New Label() With {
            .Text = title,
            .ForeColor = If(titleColor.HasValue, titleColor.Value, Color.White),
            .Font = New Font("Segoe UI", 10, FontStyle.Bold),
            .AutoSize = True,
            .Location = New Point(picIcon.Right + 10, 25)
        }
        Me.Controls.Add(titleLabel)

        ' Description label
        descriptionLabel = New Label() With {
            .Text = description,
            .ForeColor = If(foreColor.HasValue, foreColor.Value, Color.White),
            .Font = New Font("Segoe UI", 9, FontStyle.Regular),
            .AutoSize = False,
            .MaximumSize = New Size(Me.Width - picIcon.Right - 30, 0),
            .Location = New Point(picIcon.Right + 10, titleLabel.Bottom + 2)
        }


        ' Auto-size height
        Dim textSize As Size = TextRenderer.MeasureText(descriptionLabel.Text, descriptionLabel.Font, descriptionLabel.MaximumSize, TextFormatFlags.WordBreak)
        descriptionLabel.Size = New Size(textSize.Width, textSize.Height)
        Me.Controls.Add(descriptionLabel)

        ' Adjust panel height
        Dim neededHeight As Integer = Math.Max(picIcon.Bottom + 10, descriptionLabel.Bottom + 10)
        If neededHeight > Me.Height Then
            Me.Height = neededHeight
            Dim resizePath As New GraphicsPath()
            resizePath.AddArc(0, 0, 20, 20, 180, 90)
            resizePath.AddArc(Me.Width - 20, 0, 20, 20, 270, 90)
            resizePath.AddArc(Me.Width - 20, Me.Height - 20, 20, 20, 0, 90)
            resizePath.AddArc(0, Me.Height - 20, 20, 20, 90, 90)
            resizePath.CloseAllFigures()
            Me.Region = New Region(resizePath)
        End If

        ' Initial position
        Me.Left = If(left >= 0, left, ownerForm.ClientSize.Width)
        Me.Top = top
        targetLeft = If(left >= 0, left, ownerForm.ClientSize.Width - Me.Width - 20)

        ownerForm.Controls.Add(Me)
        Me.BringToFront()

        slideTimer.Interval = 15
        AddHandler slideTimer.Tick, AddressOf SlideTick

        ' Clickable panel to hide
        AddHandler Me.Click, AddressOf PanelClick
        For Each ctrl As Control In Me.Controls
            AddHandler ctrl.Click, AddressOf PanelClick
        Next
    End Sub

    ' Left border
    Protected Overrides Sub OnPaint(ByVal e As PaintEventArgs)
        MyBase.OnPaint(e)
        Using brush As New SolidBrush(Color.DarkRed)
            e.Graphics.FillRectangle(brush, 0, 0, 12, Me.Height)
        End Using
    End Sub

    Public Sub ShowNotification()
        Me.BringToFront()
        slideTimer.Start()
    End Sub

    Private Sub SlideTick(ByVal sender As Object, ByVal e As EventArgs)
        If isShowing Then
            If Me.Left > targetLeft Then
                Me.Left -= slideStep
            Else
                Me.Left = targetLeft
                slideTimer.Stop()
            End If
        Else
            If Me.Left < parentForm.ClientSize.Width Then
                Me.Left += slideStep
            Else
                slideTimer.Stop()
                Me.Visible = False
            End If
        End If
    End Sub

    Private Sub PanelClick(ByVal sender As Object, ByVal e As EventArgs)
        isShowing = False
        slideTimer.Start()
    End Sub

    Public Sub HideNotification()
        If isShowing Then
            isShowing = False
            slideTimer.Start()
        End If
    End Sub

    Public Sub ShowNotificationTemporarily()
        If Not Me.Visible Then
            Me.Visible = True
            isShowing = True
            slideTimer.Start()
        End If
    End Sub

    Public Sub HideNotificationTemporarily()
        If Me.Visible AndAlso isShowing Then
            isShowing = False
            slideTimer.Start()
        End If
    End Sub
End Class

' ---------------- Notification Manager ----------------
Public Class NotificationCardManager
    Private Shared notifications As New List(Of NotificationCardPanel)()
    Private Shared btnNotification As Guna.UI2.WinForms.Guna2CircleButton = Nothing

    Public Shared Sub Initialize(ByVal notificationButton As Guna.UI2.WinForms.Guna2CircleButton)
        If notificationButton Is Nothing Then Throw New ArgumentNullException("notificationButton")
        btnNotification = notificationButton
        btnNotification.Text = "0"

    End Sub

    Friend Shared ReadOnly Property NotificationCount As Integer
        Get
            Return notifications.Count
        End Get
    End Property

    Private Shared Sub UpdateButtonCounter()
        If btnNotification IsNot Nothing Then
            Dim count = NotificationCount
            btnNotification.Text = If(count > 8, "8+", count.ToString())
            btnNotification.Visible = (count > 0)
        End If
    End Sub

    ' ---------------- Show new notification ----------------
    ' -------------------- SHOW NEW NOTIFICATION --------------------
    Public Shared Sub ShowNotification(ByVal ownerForm As Form, ByVal title As String, ByVal description As String,
                                       Optional ByVal foreColor As Color? = Nothing,
                                       Optional ByVal titleColor As Color? = Nothing,
                                       Optional ByVal icon As Image = Nothing,
                                       Optional ByVal timestamp As DateTime? = Nothing,
                                       Optional ByVal accessLevel As String = "public",
                                       Optional ByVal top As Integer = 75,
                                       Optional ByVal left As Integer = -1)

        Dim textColor As Color = If(foreColor.HasValue, foreColor.Value, Color.White)
        If timestamp Is Nothing Then timestamp = Main.manilaTime
        ' Stacking offset
        Dim finalTop As Integer = top
        If top = 75 Then
            For Each notif In notifications
                finalTop += notif.Height + 10
            Next
        End If

        ' Create UI notification (temporary Tag will be updated after DB insert)
        Dim newNotif As New NotificationCardPanel(
            ownerForm,
            title,
            description,
            foreColor:=textColor,
            titleColor:=titleColor,
            icon:=icon,
            timestamp:=timestamp,
            width:=350,
            height:=80,
            top:=finalTop,
            left:=left
        )

        ' Save to DB
        Dim insertedNotificationID As Integer = -1
        Try
            Using conn As New SqlConnection(connString)
                conn.Open()
                Dim query As String =
                    "INSERT INTO Notifications (Title, Description, DateTimeCreated, Image, ForeColor, TitleColor, Access_Level) " &
                    "VALUES (@Title, @Description, @DateTimeCreated, @Image, @ForeColor, @TitleColor, @Access_Level); " &
                    "SELECT CAST(SCOPE_IDENTITY() AS INT);"

                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Title", title)
                    cmd.Parameters.AddWithValue("@Description", description)
                    cmd.Parameters.AddWithValue("@DateTimeCreated", If(timestamp.HasValue, timestamp.Value, DateTime.Now))
                    cmd.Parameters.AddWithValue("@Access_Level", accessLevel)

                    ' Image
                    If icon IsNot Nothing Then
                        Using ms As New MemoryStream()
                            icon.Save(ms, Imaging.ImageFormat.Png)
                            cmd.Parameters.Add("@Image", SqlDbType.Image).Value = ms.ToArray()
                        End Using
                    Else
                        cmd.Parameters.Add("@Image", SqlDbType.Image).Value = DBNull.Value
                    End If

                    ' Colors stored as HTML strings
                    cmd.Parameters.AddWithValue("@ForeColor", ColorTranslator.ToHtml(textColor))
                    cmd.Parameters.AddWithValue("@TitleColor", If(titleColor.HasValue, ColorTranslator.ToHtml(titleColor.Value), DBNull.Value))

                    Dim result = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso Not Convert.IsDBNull(result) Then
                        insertedNotificationID = Convert.ToInt32(result)
                        newNotif.Tag = insertedNotificationID
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Failed to save notification: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        notifications.Add(newNotif)
        newNotif.ShowNotification()

        ' Attach delete handler
        If insertedNotificationID > 0 Then AttachDeleteHandler(newNotif, insertedNotificationID)

        UpdateButtonCounter()
    End Sub

    ' ---------------- Load notifications based on role ----------------
    Public Shared Sub LoadNotifications(ByVal ownerForm As Form,
                                   Optional ByVal top As Integer = 75,
                                   Optional ByVal left As Integer = -1)

        Try
            ' Remove previous notifications
            For Each existing As NotificationCardPanel In notifications.ToList()
                Try
                    If existing.Parent IsNot Nothing Then existing.Parent.Controls.Remove(existing)
                Catch
                End Try
                Try
                    existing.Dispose()
                Catch
                End Try
            Next
            notifications.Clear()

            ' Get current user's email and role
            Dim userEmail As String = main.lblEmail.Text.Trim()
            Dim userRole As String = "staff" ' default

            Using conn As New SqlConnection(connString)
                conn.Open()
                Using cmd As New SqlCommand("SELECT Role FROM Employees WHERE Email = @Email", conn)
                    cmd.Parameters.AddWithValue("@Email", userEmail)
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot Nothing Then
                        userRole = result.ToString().ToLower()
                    End If
                End Using
            End Using

            ' Load notifications
            Using conn As New SqlConnection(connString)
                conn.Open()
                Dim query As String =
                    "SELECT NotificationID, Title, Description, DateTimeCreated, Image, ForeColor, TitleColor, Access_Level " &
                    "FROM Notifications " &
                    "ORDER BY DateTimeCreated DESC"

                Using cmd As New SqlCommand(query, conn)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        Dim offsetTop As Integer = top

                        While reader.Read()
                            Dim accessLevel As String = reader("Access_Level").ToString().ToLower()

                            ' Staff cannot see private notifications
                            If accessLevel = "private" AndAlso userRole = "staff" Then
                                Continue While
                            End If

                            ' Read values
                            Dim notifID As Integer = Convert.ToInt32(reader("NotificationID"))
                            Dim title As String = reader("Title").ToString()
                            Dim description As String = reader("Description").ToString()
                            Dim createdTime As DateTime = Convert.ToDateTime(reader("DateTimeCreated"))

                            ' Image
                            Dim icon As Image = Nothing
                            If Not IsDBNull(reader("Image")) Then
                                Dim imgBytes() As Byte = CType(reader("Image"), Byte())
                                Using ms As New MemoryStream(imgBytes)
                                    icon = Image.FromStream(ms)
                                End Using
                            End If

                            ' Colors
                            Dim foreCol As Color = Color.White
                            Dim titleCol As Color? = Nothing
                            If Not IsDBNull(reader("ForeColor")) Then foreCol = ColorTranslator.FromHtml(reader("ForeColor").ToString())
                            If Not IsDBNull(reader("TitleColor")) Then titleCol = ColorTranslator.FromHtml(reader("TitleColor").ToString())

                            ' Create notification
                            Dim newNotif As New NotificationCardPanel(
                                ownerForm,
                                title,
                                description,
                                foreColor:=foreCol,
                                titleColor:=titleCol,
                                icon:=icon,
                                timestamp:=createdTime,
                                width:=350,
                                height:=80,
                                top:=offsetTop,
                                left:=left
                            )

                            ' Store NotificationID in Tag
                            newNotif.Tag = notifID

                            notifications.Add(newNotif)
                            newNotif.ShowNotification()

                            ' Attach delete handler
                            AttachDeleteHandler(newNotif, notifID)

                            offsetTop += newNotif.Height + 10
                        End While
                    End Using
                End Using
            End Using

            UpdateButtonCounter()
        Catch ex As Exception
            MessageBox.Show("Failed to load notifications: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ---------------- Remove notification ----------------
    Private Shared Sub DeleteNotificationFromDatabase(ByVal notifID As Integer)
        Try
            Using conn As New SqlConnection(connString)
                conn.Open()
                Using cmd As New SqlCommand("DELETE FROM Notifications WHERE NotificationID=@ID", conn)
                    cmd.Parameters.AddWithValue("@ID", notifID)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Failed to delete notification: " & ex.Message)
        End Try
    End Sub

    Public Shared Sub RemoveNotification(ByVal toRemove As NotificationCardPanel)
        If notifications.Contains(toRemove) Then
            Dim removedHeight = toRemove.Height + 10
            Dim index = notifications.IndexOf(toRemove)
            notifications.Remove(toRemove)
            UpdateButtonCounter()

            ' Slide up
            For i = index To notifications.Count - 1
                Dim n = notifications(i)
                Dim targetTop = n.Top - removedHeight
                Dim t As New Timer() With {.Interval = 10}
                AddHandler t.Tick, Sub(s, e)
                                       If n.Top > targetTop Then
                                           n.Top -= 4
                                           If n.Top < targetTop Then n.Top = targetTop
                                       Else
                                           t.Stop()
                                           t.Dispose()
                                       End If
                                   End Sub
                t.Start()
            Next
        End If
    End Sub

    ' -------------------- ADD CLICK HANDLER (panel + children) --------------------
    Private Shared Sub AttachDeleteHandler(ByVal panel As NotificationCardPanel, ByVal notificationID As Integer)
        ' Handler closes over notificationID
        Dim deleteAction As EventHandler = Sub(sender As Object, e As EventArgs)
                                               ' Only delete from DB here — let the panel's own PanelClick handle the slide-out & final RemoveNotification call.
                                               DeleteNotificationFromDatabase(notificationID)
                                           End Sub

        ' Attach to the panel itself
        AddHandler panel.Click, deleteAction

        ' Attach to all child controls (so click on label/picture will also trigger DB delete)
        For Each ctrl As Control In panel.Controls
            AddHandler ctrl.Click, deleteAction
        Next
    End Sub


    ' ---------------- Mark as read ----------------
    Public Shared Sub MarkAsRead(ByVal notif As NotificationCardPanel)
        If notif IsNot Nothing AndAlso notif.Tag IsNot Nothing Then
            DeleteNotificationFromDatabase(CInt(notif.Tag))
            notif.HideNotification()
        End If
    End Sub


    Public Shared Sub MarkAllAsRead()
        For Each n In notifications.ToList()
            MarkAsRead(n)
        Next
    End Sub

    Public Shared Function GetAllNotifications() As List(Of NotificationCardPanel)
        Return notifications
    End Function

    Public Shared Sub HideAllNotifications()
        For Each n In notifications
            n.HideNotificationTemporarily()
        Next
    End Sub

    Public Shared Sub ShowAllNotifications()
        For Each n In notifications
            n.ShowNotificationTemporarily()
        Next
    End Sub

End Class
