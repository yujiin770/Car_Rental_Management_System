<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmCustomerCRUD
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmCustomerCRUD))
        Me.MainPanel = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.GunaLabel16 = New Guna.UI.WinForms.GunaLabel()
        Me.Guna2Panel5 = New Guna.UI2.WinForms.Guna2Panel()
        Me.Guna2Button1 = New Guna.UI2.WinForms.Guna2Button()
        Me.ImgVehicle = New Guna.UI2.WinForms.Guna2PictureBox()
        Me.cmbLicense = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.dtpDateOfBirth = New Guna.UI.WinForms.GunaDateTimePicker()
        Me.dtpTimeUpdatedAt = New Guna.UI.WinForms.GunaDateTimePicker()
        Me.dtpDateUpdatedAt = New Guna.UI.WinForms.GunaDateTimePicker()
        Me.dtpJoinTime = New Guna.UI.WinForms.GunaDateTimePicker()
        Me.dtpJoinDate = New Guna.UI.WinForms.GunaDateTimePicker()
        Me.txtStatus = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.txtNationality = New Guna.UI2.WinForms.Guna2TextBox()
        Me.cmbGender = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.GunaLabel15 = New Guna.UI.WinForms.GunaLabel()
        Me.GunaLabel11 = New Guna.UI.WinForms.GunaLabel()
        Me.windowControl = New Guna.UI2.WinForms.Guna2Panel()
        Me.Guna2PictureBox1 = New Guna.UI2.WinForms.Guna2PictureBox()
        Me.lblTopBarIndicator = New Guna.UI.WinForms.GunaLabel()
        Me.Guna2ControlBox2 = New Guna.UI2.WinForms.Guna2ControlBox()
        Me.Guna2Panel3 = New Guna.UI2.WinForms.Guna2Panel()
        Me.GunaLabel1 = New Guna.UI.WinForms.GunaLabel()
        Me.txtID = New Guna.UI2.WinForms.Guna2TextBox()
        Me.GunaLabel12 = New Guna.UI.WinForms.GunaLabel()
        Me.GunaLabel10 = New Guna.UI.WinForms.GunaLabel()
        Me.GunaLabel9 = New Guna.UI.WinForms.GunaLabel()
        Me.GunaLabel8 = New Guna.UI.WinForms.GunaLabel()
        Me.GunaLabel7 = New Guna.UI.WinForms.GunaLabel()
        Me.txtAddress = New Guna.UI2.WinForms.Guna2TextBox()
        Me.GunaLabel6 = New Guna.UI.WinForms.GunaLabel()
        Me.GunaLabel5 = New Guna.UI.WinForms.GunaLabel()
        Me.txtPhone = New Guna.UI2.WinForms.Guna2TextBox()
        Me.GunaLabel13 = New Guna.UI.WinForms.GunaLabel()
        Me.GunaLabel4 = New Guna.UI.WinForms.GunaLabel()
        Me.txtEmail = New Guna.UI2.WinForms.Guna2TextBox()
        Me.GunaLabel3 = New Guna.UI.WinForms.GunaLabel()
        Me.txtLN = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnClear = New Guna.UI2.WinForms.Guna2Button()
        Me.btnUpdate = New Guna.UI2.WinForms.Guna2Button()
        Me.btnDelete = New Guna.UI2.WinForms.Guna2Button()
        Me.btnAdd = New Guna.UI2.WinForms.Guna2Button()
        Me.GunaLabel2 = New Guna.UI.WinForms.GunaLabel()
        Me.txtFN = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Guna2Panel2 = New Guna.UI2.WinForms.Guna2Panel()
        Me.GunaLabel14 = New Guna.UI.WinForms.GunaLabel()
        Me.Guna2Panel1 = New Guna.UI2.WinForms.Guna2Panel()
        Me.ImgQR = New Guna.UI2.WinForms.Guna2PictureBox()
        Me.MainPanel.SuspendLayout()
        Me.Guna2Panel5.SuspendLayout()
        CType(Me.ImgVehicle, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.windowControl.SuspendLayout()
        CType(Me.Guna2PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Guna2Panel3.SuspendLayout()
        Me.Guna2Panel2.SuspendLayout()
        Me.Guna2Panel1.SuspendLayout()
        CType(Me.ImgQR, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'MainPanel
        '
        Me.MainPanel.BorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.MainPanel.BorderThickness = 5
        Me.MainPanel.Controls.Add(Me.GunaLabel16)
        Me.MainPanel.Controls.Add(Me.Guna2Panel5)
        Me.MainPanel.Controls.Add(Me.cmbLicense)
        Me.MainPanel.Controls.Add(Me.dtpDateOfBirth)
        Me.MainPanel.Controls.Add(Me.dtpTimeUpdatedAt)
        Me.MainPanel.Controls.Add(Me.dtpDateUpdatedAt)
        Me.MainPanel.Controls.Add(Me.dtpJoinTime)
        Me.MainPanel.Controls.Add(Me.dtpJoinDate)
        Me.MainPanel.Controls.Add(Me.txtStatus)
        Me.MainPanel.Controls.Add(Me.txtNationality)
        Me.MainPanel.Controls.Add(Me.cmbGender)
        Me.MainPanel.Controls.Add(Me.GunaLabel15)
        Me.MainPanel.Controls.Add(Me.GunaLabel11)
        Me.MainPanel.Controls.Add(Me.windowControl)
        Me.MainPanel.Controls.Add(Me.Guna2Panel3)
        Me.MainPanel.Controls.Add(Me.txtID)
        Me.MainPanel.Controls.Add(Me.GunaLabel12)
        Me.MainPanel.Controls.Add(Me.GunaLabel10)
        Me.MainPanel.Controls.Add(Me.GunaLabel9)
        Me.MainPanel.Controls.Add(Me.GunaLabel8)
        Me.MainPanel.Controls.Add(Me.GunaLabel7)
        Me.MainPanel.Controls.Add(Me.txtAddress)
        Me.MainPanel.Controls.Add(Me.GunaLabel6)
        Me.MainPanel.Controls.Add(Me.GunaLabel5)
        Me.MainPanel.Controls.Add(Me.txtPhone)
        Me.MainPanel.Controls.Add(Me.GunaLabel13)
        Me.MainPanel.Controls.Add(Me.GunaLabel4)
        Me.MainPanel.Controls.Add(Me.txtEmail)
        Me.MainPanel.Controls.Add(Me.GunaLabel3)
        Me.MainPanel.Controls.Add(Me.txtLN)
        Me.MainPanel.Controls.Add(Me.btnClear)
        Me.MainPanel.Controls.Add(Me.btnUpdate)
        Me.MainPanel.Controls.Add(Me.btnDelete)
        Me.MainPanel.Controls.Add(Me.btnAdd)
        Me.MainPanel.Controls.Add(Me.GunaLabel2)
        Me.MainPanel.Controls.Add(Me.txtFN)
        Me.MainPanel.Controls.Add(Me.Guna2Panel2)
        Me.MainPanel.Controls.Add(Me.Guna2Panel1)
        Me.MainPanel.FillColor = System.Drawing.Color.FromArgb(CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.MainPanel.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer))
        Me.MainPanel.Location = New System.Drawing.Point(1, -2)
        Me.MainPanel.Name = "MainPanel"
        Me.MainPanel.ShadowDecoration.Parent = Me.MainPanel
        Me.MainPanel.Size = New System.Drawing.Size(1069, 637)
        Me.MainPanel.TabIndex = 1
        '
        'GunaLabel16
        '
        Me.GunaLabel16.AutoSize = True
        Me.GunaLabel16.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel16.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaLabel16.ForeColor = System.Drawing.Color.Gold
        Me.GunaLabel16.Location = New System.Drawing.Point(582, 63)
        Me.GunaLabel16.Name = "GunaLabel16"
        Me.GunaLabel16.Size = New System.Drawing.Size(266, 32)
        Me.GunaLabel16.TabIndex = 1009
        Me.GunaLabel16.Text = "Note: Single Click to upload a vehicle image " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "(Max 100 MB, auto-compressed)." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'Guna2Panel5
        '
        Me.Guna2Panel5.BackColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2Panel5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2Panel5.BorderThickness = 7
        Me.Guna2Panel5.Controls.Add(Me.Guna2Button1)
        Me.Guna2Panel5.Controls.Add(Me.ImgVehicle)
        Me.Guna2Panel5.FillColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2Panel5.Location = New System.Drawing.Point(852, 63)
        Me.Guna2Panel5.Name = "Guna2Panel5"
        Me.Guna2Panel5.ShadowDecoration.Parent = Me.Guna2Panel5
        Me.Guna2Panel5.Size = New System.Drawing.Size(186, 188)
        Me.Guna2Panel5.TabIndex = 1008
        '
        'Guna2Button1
        '
        Me.Guna2Button1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2Button1.BorderRadius = 7
        Me.Guna2Button1.BorderThickness = 1
        Me.Guna2Button1.CheckedState.Parent = Me.Guna2Button1
        Me.Guna2Button1.CustomImages.Parent = Me.Guna2Button1
        Me.Guna2Button1.FillColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2Button1.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2Button1.ForeColor = System.Drawing.Color.White
        Me.Guna2Button1.HoverState.Parent = Me.Guna2Button1
        Me.Guna2Button1.Image = Global.WindowsApplication1.My.Resources.Resources.x_close
        Me.Guna2Button1.ImageSize = New System.Drawing.Size(15, 15)
        Me.Guna2Button1.Location = New System.Drawing.Point(156, -3)
        Me.Guna2Button1.Name = "Guna2Button1"
        Me.Guna2Button1.ShadowDecoration.Parent = Me.Guna2Button1
        Me.Guna2Button1.Size = New System.Drawing.Size(30, 29)
        Me.Guna2Button1.TabIndex = 1006
        Me.Guna2Button1.UseTransparentBackground = True
        '
        'ImgVehicle
        '
        Me.ImgVehicle.BackColor = System.Drawing.Color.Transparent
        Me.ImgVehicle.Image = CType(resources.GetObject("ImgVehicle.Image"), System.Drawing.Image)
        Me.ImgVehicle.Location = New System.Drawing.Point(2, 3)
        Me.ImgVehicle.Name = "ImgVehicle"
        Me.ImgVehicle.ShadowDecoration.Parent = Me.ImgVehicle
        Me.ImgVehicle.Size = New System.Drawing.Size(183, 182)
        Me.ImgVehicle.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.ImgVehicle.TabIndex = 27
        Me.ImgVehicle.TabStop = False
        Me.ImgVehicle.UseTransparentBackground = True
        '
        'cmbLicense
        '
        Me.cmbLicense.BackColor = System.Drawing.Color.Transparent
        Me.cmbLicense.BorderRadius = 7
        Me.cmbLicense.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cmbLicense.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbLicense.FocusedColor = System.Drawing.Color.Empty
        Me.cmbLicense.FocusedState.Parent = Me.cmbLicense
        Me.cmbLicense.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmbLicense.ForeColor = System.Drawing.Color.FromArgb(CType(CType(68, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.cmbLicense.FormattingEnabled = True
        Me.cmbLicense.HoverState.Parent = Me.cmbLicense
        Me.cmbLicense.ItemHeight = 30
        Me.cmbLicense.Items.AddRange(New Object() {"Student Licence", "Non-Professional", "Professional"})
        Me.cmbLicense.ItemsAppearance.Parent = Me.cmbLicense
        Me.cmbLicense.Location = New System.Drawing.Point(298, 257)
        Me.cmbLicense.Name = "cmbLicense"
        Me.cmbLicense.ShadowDecoration.Parent = Me.cmbLicense
        Me.cmbLicense.Size = New System.Drawing.Size(253, 36)
        Me.cmbLicense.TabIndex = 1007
        '
        'dtpDateOfBirth
        '
        Me.dtpDateOfBirth.BackColor = System.Drawing.Color.Transparent
        Me.dtpDateOfBirth.BaseColor = System.Drawing.Color.White
        Me.dtpDateOfBirth.BorderColor = System.Drawing.Color.Black
        Me.dtpDateOfBirth.CustomFormat = Nothing
        Me.dtpDateOfBirth.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right
        Me.dtpDateOfBirth.FocusedColor = System.Drawing.Color.DarkRed
        Me.dtpDateOfBirth.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dtpDateOfBirth.ForeColor = System.Drawing.Color.Black
        Me.dtpDateOfBirth.Location = New System.Drawing.Point(572, 166)
        Me.dtpDateOfBirth.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.dtpDateOfBirth.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.dtpDateOfBirth.Name = "dtpDateOfBirth"
        Me.dtpDateOfBirth.OnHoverBaseColor = System.Drawing.Color.White
        Me.dtpDateOfBirth.OnHoverBorderColor = System.Drawing.Color.DarkRed
        Me.dtpDateOfBirth.OnHoverForeColor = System.Drawing.Color.DarkRed
        Me.dtpDateOfBirth.OnPressedColor = System.Drawing.Color.Black
        Me.dtpDateOfBirth.Radius = 7
        Me.dtpDateOfBirth.Size = New System.Drawing.Size(257, 36)
        Me.dtpDateOfBirth.TabIndex = 7
        Me.dtpDateOfBirth.Text = "Wednesday, October 1, 2025"
        Me.dtpDateOfBirth.Value = New Date(2025, 10, 1, 1, 44, 5, 276)
        '
        'dtpTimeUpdatedAt
        '
        Me.dtpTimeUpdatedAt.BackColor = System.Drawing.Color.Transparent
        Me.dtpTimeUpdatedAt.BaseColor = System.Drawing.Color.White
        Me.dtpTimeUpdatedAt.BorderColor = System.Drawing.Color.Black
        Me.dtpTimeUpdatedAt.CustomFormat = Nothing
        Me.dtpTimeUpdatedAt.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right
        Me.dtpTimeUpdatedAt.Enabled = False
        Me.dtpTimeUpdatedAt.FocusedColor = System.Drawing.Color.DarkRed
        Me.dtpTimeUpdatedAt.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dtpTimeUpdatedAt.ForeColor = System.Drawing.Color.Black
        Me.dtpTimeUpdatedAt.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.dtpTimeUpdatedAt.Location = New System.Drawing.Point(572, 561)
        Me.dtpTimeUpdatedAt.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.dtpTimeUpdatedAt.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.dtpTimeUpdatedAt.Name = "dtpTimeUpdatedAt"
        Me.dtpTimeUpdatedAt.OnHoverBaseColor = System.Drawing.Color.White
        Me.dtpTimeUpdatedAt.OnHoverBorderColor = System.Drawing.Color.DarkRed
        Me.dtpTimeUpdatedAt.OnHoverForeColor = System.Drawing.Color.DarkRed
        Me.dtpTimeUpdatedAt.OnPressedColor = System.Drawing.Color.Black
        Me.dtpTimeUpdatedAt.Radius = 7
        Me.dtpTimeUpdatedAt.Size = New System.Drawing.Size(254, 34)
        Me.dtpTimeUpdatedAt.TabIndex = 1006
        Me.dtpTimeUpdatedAt.Text = "1:44:05 AM"
        Me.dtpTimeUpdatedAt.Value = New Date(2025, 10, 1, 1, 44, 5, 276)
        '
        'dtpDateUpdatedAt
        '
        Me.dtpDateUpdatedAt.BackColor = System.Drawing.Color.Transparent
        Me.dtpDateUpdatedAt.BaseColor = System.Drawing.Color.White
        Me.dtpDateUpdatedAt.BorderColor = System.Drawing.Color.Black
        Me.dtpDateUpdatedAt.CustomFormat = Nothing
        Me.dtpDateUpdatedAt.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right
        Me.dtpDateUpdatedAt.Enabled = False
        Me.dtpDateUpdatedAt.FocusedColor = System.Drawing.Color.DarkRed
        Me.dtpDateUpdatedAt.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dtpDateUpdatedAt.ForeColor = System.Drawing.Color.Black
        Me.dtpDateUpdatedAt.Location = New System.Drawing.Point(572, 521)
        Me.dtpDateUpdatedAt.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.dtpDateUpdatedAt.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.dtpDateUpdatedAt.Name = "dtpDateUpdatedAt"
        Me.dtpDateUpdatedAt.OnHoverBaseColor = System.Drawing.Color.White
        Me.dtpDateUpdatedAt.OnHoverBorderColor = System.Drawing.Color.DarkRed
        Me.dtpDateUpdatedAt.OnHoverForeColor = System.Drawing.Color.DarkRed
        Me.dtpDateUpdatedAt.OnPressedColor = System.Drawing.Color.Black
        Me.dtpDateUpdatedAt.Radius = 7
        Me.dtpDateUpdatedAt.Size = New System.Drawing.Size(254, 34)
        Me.dtpDateUpdatedAt.TabIndex = 1005
        Me.dtpDateUpdatedAt.Text = "Wednesday, October 1, 2025"
        Me.dtpDateUpdatedAt.Value = New Date(2025, 10, 1, 1, 44, 5, 276)
        '
        'dtpJoinTime
        '
        Me.dtpJoinTime.BackColor = System.Drawing.Color.Transparent
        Me.dtpJoinTime.BaseColor = System.Drawing.Color.White
        Me.dtpJoinTime.BorderColor = System.Drawing.Color.Black
        Me.dtpJoinTime.CustomFormat = Nothing
        Me.dtpJoinTime.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right
        Me.dtpJoinTime.Enabled = False
        Me.dtpJoinTime.FocusedColor = System.Drawing.Color.DarkRed
        Me.dtpJoinTime.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dtpJoinTime.ForeColor = System.Drawing.Color.Black
        Me.dtpJoinTime.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.dtpJoinTime.Location = New System.Drawing.Point(297, 563)
        Me.dtpJoinTime.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.dtpJoinTime.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.dtpJoinTime.Name = "dtpJoinTime"
        Me.dtpJoinTime.OnHoverBaseColor = System.Drawing.Color.White
        Me.dtpJoinTime.OnHoverBorderColor = System.Drawing.Color.DarkRed
        Me.dtpJoinTime.OnHoverForeColor = System.Drawing.Color.DarkRed
        Me.dtpJoinTime.OnPressedColor = System.Drawing.Color.Black
        Me.dtpJoinTime.Radius = 7
        Me.dtpJoinTime.Size = New System.Drawing.Size(254, 34)
        Me.dtpJoinTime.TabIndex = 1004
        Me.dtpJoinTime.Text = "1:44:05 AM"
        Me.dtpJoinTime.Value = New Date(2025, 10, 1, 1, 44, 5, 276)
        '
        'dtpJoinDate
        '
        Me.dtpJoinDate.BackColor = System.Drawing.Color.Transparent
        Me.dtpJoinDate.BaseColor = System.Drawing.Color.White
        Me.dtpJoinDate.BorderColor = System.Drawing.Color.Black
        Me.dtpJoinDate.CustomFormat = Nothing
        Me.dtpJoinDate.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right
        Me.dtpJoinDate.Enabled = False
        Me.dtpJoinDate.FocusedColor = System.Drawing.Color.DarkRed
        Me.dtpJoinDate.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dtpJoinDate.ForeColor = System.Drawing.Color.Black
        Me.dtpJoinDate.Location = New System.Drawing.Point(297, 523)
        Me.dtpJoinDate.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.dtpJoinDate.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.dtpJoinDate.Name = "dtpJoinDate"
        Me.dtpJoinDate.OnHoverBaseColor = System.Drawing.Color.White
        Me.dtpJoinDate.OnHoverBorderColor = System.Drawing.Color.DarkRed
        Me.dtpJoinDate.OnHoverForeColor = System.Drawing.Color.DarkRed
        Me.dtpJoinDate.OnPressedColor = System.Drawing.Color.Black
        Me.dtpJoinDate.Radius = 7
        Me.dtpJoinDate.Size = New System.Drawing.Size(254, 34)
        Me.dtpJoinDate.TabIndex = 1003
        Me.dtpJoinDate.Text = "Wednesday, October 1, 2025"
        Me.dtpJoinDate.Value = New Date(2025, 10, 1, 1, 44, 5, 276)
        '
        'txtStatus
        '
        Me.txtStatus.BackColor = System.Drawing.Color.Transparent
        Me.txtStatus.BorderRadius = 7
        Me.txtStatus.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.txtStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.txtStatus.FocusedColor = System.Drawing.Color.Empty
        Me.txtStatus.FocusedState.Parent = Me.txtStatus
        Me.txtStatus.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtStatus.ForeColor = System.Drawing.Color.Black
        Me.txtStatus.FormattingEnabled = True
        Me.txtStatus.HoverState.Parent = Me.txtStatus
        Me.txtStatus.ItemHeight = 30
        Me.txtStatus.Items.AddRange(New Object() {"active", "inactive"})
        Me.txtStatus.ItemsAppearance.Parent = Me.txtStatus
        Me.txtStatus.Location = New System.Drawing.Point(572, 257)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.ShadowDecoration.Parent = Me.txtStatus
        Me.txtStatus.Size = New System.Drawing.Size(257, 36)
        Me.txtStatus.TabIndex = 8
        '
        'txtNationality
        '
        Me.txtNationality.BackColor = System.Drawing.Color.Transparent
        Me.txtNationality.BorderRadius = 7
        Me.txtNationality.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtNationality.DefaultText = ""
        Me.txtNationality.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtNationality.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtNationality.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtNationality.DisabledState.Parent = Me.txtNationality
        Me.txtNationality.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtNationality.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtNationality.FocusedState.Parent = Me.txtNationality
        Me.txtNationality.ForeColor = System.Drawing.Color.Black
        Me.txtNationality.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtNationality.HoverState.Parent = Me.txtNationality
        Me.txtNationality.Location = New System.Drawing.Point(572, 346)
        Me.txtNationality.MaxLength = 50
        Me.txtNationality.Name = "txtNationality"
        Me.txtNationality.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtNationality.PlaceholderText = "E.g., Filipino, Cebuano, Ilocano"
        Me.txtNationality.SelectedText = ""
        Me.txtNationality.ShadowDecoration.Parent = Me.txtNationality
        Me.txtNationality.Size = New System.Drawing.Size(255, 36)
        Me.txtNationality.TabIndex = 9
        '
        'cmbGender
        '
        Me.cmbGender.BackColor = System.Drawing.Color.Transparent
        Me.cmbGender.BorderRadius = 7
        Me.cmbGender.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cmbGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbGender.FocusedColor = System.Drawing.Color.Empty
        Me.cmbGender.FocusedState.Parent = Me.cmbGender
        Me.cmbGender.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmbGender.ForeColor = System.Drawing.Color.FromArgb(CType(CType(68, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.cmbGender.FormattingEnabled = True
        Me.cmbGender.HoverState.Parent = Me.cmbGender
        Me.cmbGender.ItemHeight = 30
        Me.cmbGender.Items.AddRange(New Object() {"", "Male", "Female", "Others"})
        Me.cmbGender.ItemsAppearance.Parent = Me.cmbGender
        Me.cmbGender.Location = New System.Drawing.Point(298, 431)
        Me.cmbGender.Name = "cmbGender"
        Me.cmbGender.ShadowDecoration.Parent = Me.cmbGender
        Me.cmbGender.Size = New System.Drawing.Size(253, 36)
        Me.cmbGender.TabIndex = 6
        '
        'GunaLabel15
        '
        Me.GunaLabel15.AutoSize = True
        Me.GunaLabel15.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel15.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaLabel15.ForeColor = System.Drawing.Color.White
        Me.GunaLabel15.Location = New System.Drawing.Point(571, 313)
        Me.GunaLabel15.Name = "GunaLabel15"
        Me.GunaLabel15.Size = New System.Drawing.Size(82, 18)
        Me.GunaLabel15.TabIndex = 65
        Me.GunaLabel15.Text = "Nationality"
        '
        'GunaLabel11
        '
        Me.GunaLabel11.AutoSize = True
        Me.GunaLabel11.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel11.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaLabel11.ForeColor = System.Drawing.Color.White
        Me.GunaLabel11.Location = New System.Drawing.Point(295, 402)
        Me.GunaLabel11.Name = "GunaLabel11"
        Me.GunaLabel11.Size = New System.Drawing.Size(62, 18)
        Me.GunaLabel11.TabIndex = 63
        Me.GunaLabel11.Text = "Gender"
        '
        'windowControl
        '
        Me.windowControl.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.windowControl.Controls.Add(Me.Guna2PictureBox1)
        Me.windowControl.Controls.Add(Me.lblTopBarIndicator)
        Me.windowControl.Controls.Add(Me.Guna2ControlBox2)
        Me.windowControl.Location = New System.Drawing.Point(0, 3)
        Me.windowControl.Name = "windowControl"
        Me.windowControl.ShadowDecoration.Parent = Me.windowControl
        Me.windowControl.Size = New System.Drawing.Size(1072, 43)
        Me.windowControl.TabIndex = 54
        '
        'Guna2PictureBox1
        '
        Me.Guna2PictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2PictureBox1.Image = Global.WindowsApplication1.My.Resources.Resources.customer
        Me.Guna2PictureBox1.Location = New System.Drawing.Point(3, 4)
        Me.Guna2PictureBox1.Name = "Guna2PictureBox1"
        Me.Guna2PictureBox1.ShadowDecoration.Parent = Me.Guna2PictureBox1
        Me.Guna2PictureBox1.Size = New System.Drawing.Size(42, 36)
        Me.Guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.Guna2PictureBox1.TabIndex = 69
        Me.Guna2PictureBox1.TabStop = False
        '
        'lblTopBarIndicator
        '
        Me.lblTopBarIndicator.AutoSize = True
        Me.lblTopBarIndicator.BackColor = System.Drawing.Color.Transparent
        Me.lblTopBarIndicator.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTopBarIndicator.ForeColor = System.Drawing.Color.White
        Me.lblTopBarIndicator.Location = New System.Drawing.Point(51, 14)
        Me.lblTopBarIndicator.Name = "lblTopBarIndicator"
        Me.lblTopBarIndicator.Size = New System.Drawing.Size(206, 16)
        Me.lblTopBarIndicator.TabIndex = 68
        Me.lblTopBarIndicator.Text = "Customer Details > Add Customer"
        '
        'Guna2ControlBox2
        '
        Me.Guna2ControlBox2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2ControlBox2.BorderRadius = 5
        Me.Guna2ControlBox2.CustomIconSize = 15.0!
        Me.Guna2ControlBox2.FillColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2ControlBox2.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(254, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(2, Byte), Integer))
        Me.Guna2ControlBox2.HoverState.Parent = Me.Guna2ControlBox2
        Me.Guna2ControlBox2.IconColor = System.Drawing.Color.White
        Me.Guna2ControlBox2.Location = New System.Drawing.Point(1025, 7)
        Me.Guna2ControlBox2.Name = "Guna2ControlBox2"
        Me.Guna2ControlBox2.ShadowDecoration.Parent = Me.Guna2ControlBox2
        Me.Guna2ControlBox2.Size = New System.Drawing.Size(38, 29)
        Me.Guna2ControlBox2.TabIndex = 10
        '
        'Guna2Panel3
        '
        Me.Guna2Panel3.BackColor = System.Drawing.Color.Transparent
        Me.Guna2Panel3.BorderRadius = 20
        Me.Guna2Panel3.BorderThickness = 2
        Me.Guna2Panel3.Controls.Add(Me.GunaLabel1)
        Me.Guna2Panel3.FillColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2Panel3.Location = New System.Drawing.Point(-11, 36)
        Me.Guna2Panel3.Name = "Guna2Panel3"
        Me.Guna2Panel3.ShadowDecoration.Parent = Me.Guna2Panel3
        Me.Guna2Panel3.Size = New System.Drawing.Size(381, 75)
        Me.Guna2Panel3.TabIndex = 60
        '
        'GunaLabel1
        '
        Me.GunaLabel1.AutoSize = True
        Me.GunaLabel1.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel1.Font = New System.Drawing.Font("Segoe UI", 32.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaLabel1.ForeColor = System.Drawing.Color.White
        Me.GunaLabel1.Location = New System.Drawing.Point(12, 10)
        Me.GunaLabel1.Name = "GunaLabel1"
        Me.GunaLabel1.Size = New System.Drawing.Size(369, 59)
        Me.GunaLabel1.TabIndex = 2
        Me.GunaLabel1.Text = "Customer Details"
        '
        'txtID
        '
        Me.txtID.BackColor = System.Drawing.Color.Transparent
        Me.txtID.BorderRadius = 7
        Me.txtID.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtID.DefaultText = ""
        Me.txtID.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtID.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtID.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtID.DisabledState.Parent = Me.txtID
        Me.txtID.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtID.Enabled = False
        Me.txtID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtID.FocusedState.Parent = Me.txtID
        Me.txtID.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtID.HoverState.Parent = Me.txtID
        Me.txtID.Location = New System.Drawing.Point(23, 431)
        Me.txtID.Name = "txtID"
        Me.txtID.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtID.PlaceholderText = "ID"
        Me.txtID.SelectedText = ""
        Me.txtID.ShadowDecoration.Parent = Me.txtID
        Me.txtID.Size = New System.Drawing.Size(253, 36)
        Me.txtID.TabIndex = 3
        '
        'GunaLabel12
        '
        Me.GunaLabel12.AutoSize = True
        Me.GunaLabel12.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel12.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaLabel12.ForeColor = System.Drawing.Color.White
        Me.GunaLabel12.Location = New System.Drawing.Point(570, 500)
        Me.GunaLabel12.Name = "GunaLabel12"
        Me.GunaLabel12.Size = New System.Drawing.Size(85, 18)
        Me.GunaLabel12.TabIndex = 51
        Me.GunaLabel12.Text = "Updated At"
        '
        'GunaLabel10
        '
        Me.GunaLabel10.AutoSize = True
        Me.GunaLabel10.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel10.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaLabel10.ForeColor = System.Drawing.Color.White
        Me.GunaLabel10.Location = New System.Drawing.Point(571, 224)
        Me.GunaLabel10.Name = "GunaLabel10"
        Me.GunaLabel10.Size = New System.Drawing.Size(53, 18)
        Me.GunaLabel10.TabIndex = 45
        Me.GunaLabel10.Text = "Status"
        '
        'GunaLabel9
        '
        Me.GunaLabel9.AutoSize = True
        Me.GunaLabel9.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel9.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaLabel9.ForeColor = System.Drawing.Color.White
        Me.GunaLabel9.Location = New System.Drawing.Point(571, 134)
        Me.GunaLabel9.Name = "GunaLabel9"
        Me.GunaLabel9.Size = New System.Drawing.Size(98, 18)
        Me.GunaLabel9.TabIndex = 44
        Me.GunaLabel9.Text = "Date of Birth"
        '
        'GunaLabel8
        '
        Me.GunaLabel8.AutoSize = True
        Me.GunaLabel8.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel8.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaLabel8.ForeColor = System.Drawing.Color.White
        Me.GunaLabel8.Location = New System.Drawing.Point(295, 502)
        Me.GunaLabel8.Name = "GunaLabel8"
        Me.GunaLabel8.Size = New System.Drawing.Size(75, 18)
        Me.GunaLabel8.TabIndex = 42
        Me.GunaLabel8.Text = "Join Date"
        '
        'GunaLabel7
        '
        Me.GunaLabel7.AutoSize = True
        Me.GunaLabel7.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel7.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaLabel7.ForeColor = System.Drawing.Color.White
        Me.GunaLabel7.Location = New System.Drawing.Point(294, 313)
        Me.GunaLabel7.Name = "GunaLabel7"
        Me.GunaLabel7.Size = New System.Drawing.Size(66, 18)
        Me.GunaLabel7.TabIndex = 41
        Me.GunaLabel7.Text = "Address"
        '
        'txtAddress
        '
        Me.txtAddress.BackColor = System.Drawing.Color.Transparent
        Me.txtAddress.BorderRadius = 7
        Me.txtAddress.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtAddress.DefaultText = ""
        Me.txtAddress.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtAddress.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtAddress.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAddress.DisabledState.Parent = Me.txtAddress
        Me.txtAddress.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAddress.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAddress.FocusedState.Parent = Me.txtAddress
        Me.txtAddress.ForeColor = System.Drawing.Color.Black
        Me.txtAddress.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAddress.HoverState.Parent = Me.txtAddress
        Me.txtAddress.Location = New System.Drawing.Point(298, 346)
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtAddress.PlaceholderText = "E.g., 7th Avenue, Caloocan City"
        Me.txtAddress.SelectedText = ""
        Me.txtAddress.ShadowDecoration.Parent = Me.txtAddress
        Me.txtAddress.Size = New System.Drawing.Size(253, 36)
        Me.txtAddress.TabIndex = 5
        '
        'GunaLabel6
        '
        Me.GunaLabel6.AutoSize = True
        Me.GunaLabel6.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel6.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaLabel6.ForeColor = System.Drawing.Color.White
        Me.GunaLabel6.Location = New System.Drawing.Point(294, 224)
        Me.GunaLabel6.Name = "GunaLabel6"
        Me.GunaLabel6.Size = New System.Drawing.Size(68, 18)
        Me.GunaLabel6.TabIndex = 39
        Me.GunaLabel6.Text = "License "
        '
        'GunaLabel5
        '
        Me.GunaLabel5.AutoSize = True
        Me.GunaLabel5.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel5.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaLabel5.ForeColor = System.Drawing.Color.White
        Me.GunaLabel5.Location = New System.Drawing.Point(294, 134)
        Me.GunaLabel5.Name = "GunaLabel5"
        Me.GunaLabel5.Size = New System.Drawing.Size(114, 18)
        Me.GunaLabel5.TabIndex = 37
        Me.GunaLabel5.Text = "Phone Number"
        '
        'txtPhone
        '
        Me.txtPhone.BackColor = System.Drawing.Color.Transparent
        Me.txtPhone.BorderRadius = 7
        Me.txtPhone.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtPhone.DefaultText = ""
        Me.txtPhone.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtPhone.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtPhone.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtPhone.DisabledState.Parent = Me.txtPhone
        Me.txtPhone.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtPhone.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtPhone.FocusedState.Parent = Me.txtPhone
        Me.txtPhone.ForeColor = System.Drawing.Color.Black
        Me.txtPhone.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtPhone.HoverState.Parent = Me.txtPhone
        Me.txtPhone.Location = New System.Drawing.Point(298, 167)
        Me.txtPhone.Name = "txtPhone"
        Me.txtPhone.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtPhone.PlaceholderText = "E.g., 09123456789"
        Me.txtPhone.SelectedText = ""
        Me.txtPhone.ShadowDecoration.Parent = Me.txtPhone
        Me.txtPhone.Size = New System.Drawing.Size(253, 36)
        Me.txtPhone.TabIndex = 4
        '
        'GunaLabel13
        '
        Me.GunaLabel13.AutoSize = True
        Me.GunaLabel13.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel13.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaLabel13.ForeColor = System.Drawing.Color.White
        Me.GunaLabel13.Location = New System.Drawing.Point(21, 402)
        Me.GunaLabel13.Name = "GunaLabel13"
        Me.GunaLabel13.Size = New System.Drawing.Size(23, 18)
        Me.GunaLabel13.TabIndex = 35
        Me.GunaLabel13.Text = "ID"
        '
        'GunaLabel4
        '
        Me.GunaLabel4.AutoSize = True
        Me.GunaLabel4.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel4.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaLabel4.ForeColor = System.Drawing.Color.White
        Me.GunaLabel4.Location = New System.Drawing.Point(19, 313)
        Me.GunaLabel4.Name = "GunaLabel4"
        Me.GunaLabel4.Size = New System.Drawing.Size(46, 18)
        Me.GunaLabel4.TabIndex = 35
        Me.GunaLabel4.Text = "Email"
        '
        'txtEmail
        '
        Me.txtEmail.BackColor = System.Drawing.Color.Transparent
        Me.txtEmail.BorderRadius = 7
        Me.txtEmail.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtEmail.DefaultText = ""
        Me.txtEmail.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtEmail.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtEmail.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEmail.DisabledState.Parent = Me.txtEmail
        Me.txtEmail.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEmail.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEmail.FocusedState.Parent = Me.txtEmail
        Me.txtEmail.ForeColor = System.Drawing.Color.Black
        Me.txtEmail.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEmail.HoverState.Parent = Me.txtEmail
        Me.txtEmail.Location = New System.Drawing.Point(23, 346)
        Me.txtEmail.MaxLength = 50
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtEmail.PlaceholderText = "E.g., adrianangeles1234@example.com"
        Me.txtEmail.SelectedText = ""
        Me.txtEmail.ShadowDecoration.Parent = Me.txtEmail
        Me.txtEmail.Size = New System.Drawing.Size(253, 36)
        Me.txtEmail.TabIndex = 2
        '
        'GunaLabel3
        '
        Me.GunaLabel3.AutoSize = True
        Me.GunaLabel3.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel3.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaLabel3.ForeColor = System.Drawing.Color.White
        Me.GunaLabel3.Location = New System.Drawing.Point(19, 224)
        Me.GunaLabel3.Name = "GunaLabel3"
        Me.GunaLabel3.Size = New System.Drawing.Size(82, 18)
        Me.GunaLabel3.TabIndex = 33
        Me.GunaLabel3.Text = "Last Name"
        '
        'txtLN
        '
        Me.txtLN.BackColor = System.Drawing.Color.Transparent
        Me.txtLN.BorderRadius = 7
        Me.txtLN.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtLN.DefaultText = ""
        Me.txtLN.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtLN.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtLN.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtLN.DisabledState.Parent = Me.txtLN
        Me.txtLN.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtLN.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtLN.FocusedState.Parent = Me.txtLN
        Me.txtLN.ForeColor = System.Drawing.Color.Black
        Me.txtLN.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtLN.HoverState.Parent = Me.txtLN
        Me.txtLN.Location = New System.Drawing.Point(23, 257)
        Me.txtLN.MaxLength = 50
        Me.txtLN.Name = "txtLN"
        Me.txtLN.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtLN.PlaceholderText = "E.g., Angeles"
        Me.txtLN.SelectedText = ""
        Me.txtLN.ShadowDecoration.Parent = Me.txtLN
        Me.txtLN.Size = New System.Drawing.Size(253, 36)
        Me.txtLN.TabIndex = 1
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.Transparent
        Me.btnClear.BorderRadius = 7
        Me.btnClear.BorderThickness = 2
        Me.btnClear.CheckedState.Parent = Me.btnClear
        Me.btnClear.CustomImages.Parent = Me.btnClear
        Me.btnClear.FillColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnClear.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClear.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnClear.HoverState.Parent = Me.btnClear
        Me.btnClear.Location = New System.Drawing.Point(23, 573)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.ShadowDecoration.Parent = Me.btnClear
        Me.btnClear.Size = New System.Drawing.Size(180, 45)
        Me.btnClear.TabIndex = 13
        Me.btnClear.Text = "Clear"
        '
        'btnUpdate
        '
        Me.btnUpdate.BackColor = System.Drawing.Color.Transparent
        Me.btnUpdate.BorderRadius = 7
        Me.btnUpdate.BorderThickness = 2
        Me.btnUpdate.CheckedState.Parent = Me.btnUpdate
        Me.btnUpdate.CustomImages.Parent = Me.btnUpdate
        Me.btnUpdate.FillColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnUpdate.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnUpdate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnUpdate.HoverState.Parent = Me.btnUpdate
        Me.btnUpdate.Location = New System.Drawing.Point(852, 573)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.ShadowDecoration.Parent = Me.btnUpdate
        Me.btnUpdate.Size = New System.Drawing.Size(189, 45)
        Me.btnUpdate.TabIndex = 11
        Me.btnUpdate.Text = "Update"
        '
        'btnDelete
        '
        Me.btnDelete.BackColor = System.Drawing.Color.Transparent
        Me.btnDelete.BorderRadius = 7
        Me.btnDelete.BorderThickness = 2
        Me.btnDelete.CheckedState.Parent = Me.btnDelete
        Me.btnDelete.CustomImages.Parent = Me.btnDelete
        Me.btnDelete.FillColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnDelete.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnDelete.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnDelete.HoverState.Parent = Me.btnDelete
        Me.btnDelete.Image = Global.WindowsApplication1.My.Resources.Resources.recycle_bin
        Me.btnDelete.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnDelete.ImageOffset = New System.Drawing.Point(10, 0)
        Me.btnDelete.Location = New System.Drawing.Point(1082, 44)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.ShadowDecoration.Parent = Me.btnDelete
        Me.btnDelete.Size = New System.Drawing.Size(180, 45)
        Me.btnDelete.TabIndex = 14
        Me.btnDelete.Text = "Delete"
        '
        'btnAdd
        '
        Me.btnAdd.BackColor = System.Drawing.Color.Transparent
        Me.btnAdd.BorderRadius = 7
        Me.btnAdd.BorderThickness = 2
        Me.btnAdd.CheckedState.Parent = Me.btnAdd
        Me.btnAdd.CustomImages.Parent = Me.btnAdd
        Me.btnAdd.FillColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnAdd.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnAdd.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnAdd.HoverState.Parent = Me.btnAdd
        Me.btnAdd.Location = New System.Drawing.Point(852, 521)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.ShadowDecoration.Parent = Me.btnAdd
        Me.btnAdd.Size = New System.Drawing.Size(189, 45)
        Me.btnAdd.TabIndex = 10
        Me.btnAdd.Text = "Add"
        '
        'GunaLabel2
        '
        Me.GunaLabel2.AutoSize = True
        Me.GunaLabel2.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel2.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaLabel2.ForeColor = System.Drawing.Color.White
        Me.GunaLabel2.Location = New System.Drawing.Point(19, 134)
        Me.GunaLabel2.Name = "GunaLabel2"
        Me.GunaLabel2.Size = New System.Drawing.Size(84, 18)
        Me.GunaLabel2.TabIndex = 27
        Me.GunaLabel2.Text = "First Name"
        '
        'txtFN
        '
        Me.txtFN.BackColor = System.Drawing.Color.Transparent
        Me.txtFN.BorderRadius = 7
        Me.txtFN.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtFN.DefaultText = ""
        Me.txtFN.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtFN.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtFN.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtFN.DisabledState.Parent = Me.txtFN
        Me.txtFN.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtFN.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtFN.FocusedState.Parent = Me.txtFN
        Me.txtFN.ForeColor = System.Drawing.Color.Black
        Me.txtFN.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtFN.HoverState.Parent = Me.txtFN
        Me.txtFN.Location = New System.Drawing.Point(23, 167)
        Me.txtFN.MaxLength = 50
        Me.txtFN.Name = "txtFN"
        Me.txtFN.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtFN.PlaceholderText = "E.g., Adrian"
        Me.txtFN.SelectedText = ""
        Me.txtFN.ShadowDecoration.Parent = Me.txtFN
        Me.txtFN.Size = New System.Drawing.Size(253, 36)
        Me.txtFN.TabIndex = 0
        '
        'Guna2Panel2
        '
        Me.Guna2Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2Panel2.Controls.Add(Me.GunaLabel14)
        Me.Guna2Panel2.Location = New System.Drawing.Point(852, 270)
        Me.Guna2Panel2.Name = "Guna2Panel2"
        Me.Guna2Panel2.ShadowDecoration.Parent = Me.Guna2Panel2
        Me.Guna2Panel2.Size = New System.Drawing.Size(189, 32)
        Me.Guna2Panel2.TabIndex = 62
        Me.Guna2Panel2.Visible = False
        '
        'GunaLabel14
        '
        Me.GunaLabel14.AutoSize = True
        Me.GunaLabel14.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel14.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaLabel14.ForeColor = System.Drawing.Color.White
        Me.GunaLabel14.Location = New System.Drawing.Point(62, 8)
        Me.GunaLabel14.Name = "GunaLabel14"
        Me.GunaLabel14.Size = New System.Drawing.Size(73, 18)
        Me.GunaLabel14.TabIndex = 22
        Me.GunaLabel14.Text = "QR Code"
        '
        'Guna2Panel1
        '
        Me.Guna2Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2Panel1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2Panel1.BorderThickness = 7
        Me.Guna2Panel1.Controls.Add(Me.ImgQR)
        Me.Guna2Panel1.FillColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2Panel1.Location = New System.Drawing.Point(852, 302)
        Me.Guna2Panel1.Name = "Guna2Panel1"
        Me.Guna2Panel1.ShadowDecoration.Parent = Me.Guna2Panel1
        Me.Guna2Panel1.Size = New System.Drawing.Size(189, 188)
        Me.Guna2Panel1.TabIndex = 61
        Me.Guna2Panel1.Visible = False
        '
        'ImgQR
        '
        Me.ImgQR.BackColor = System.Drawing.Color.Transparent
        Me.ImgQR.Image = CType(resources.GetObject("ImgQR.Image"), System.Drawing.Image)
        Me.ImgQR.Location = New System.Drawing.Point(3, 0)
        Me.ImgQR.Name = "ImgQR"
        Me.ImgQR.ShadowDecoration.Parent = Me.ImgQR
        Me.ImgQR.Size = New System.Drawing.Size(180, 185)
        Me.ImgQR.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.ImgQR.TabIndex = 50
        Me.ImgQR.TabStop = False
        '
        'FrmCustomerCRUD
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Black
        Me.ClientSize = New System.Drawing.Size(1070, 635)
        Me.Controls.Add(Me.MainPanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FrmCustomerCRUD"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmCustomerCRUD"
        Me.MainPanel.ResumeLayout(False)
        Me.MainPanel.PerformLayout()
        Me.Guna2Panel5.ResumeLayout(False)
        CType(Me.ImgVehicle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.windowControl.ResumeLayout(False)
        Me.windowControl.PerformLayout()
        CType(Me.Guna2PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Guna2Panel3.ResumeLayout(False)
        Me.Guna2Panel3.PerformLayout()
        Me.Guna2Panel2.ResumeLayout(False)
        Me.Guna2Panel2.PerformLayout()
        Me.Guna2Panel1.ResumeLayout(False)
        CType(Me.ImgQR, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MainPanel As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents GunaLabel10 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents GunaLabel9 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents GunaLabel8 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents GunaLabel7 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents txtAddress As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents GunaLabel6 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents GunaLabel5 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents txtPhone As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents GunaLabel4 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents txtEmail As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents GunaLabel3 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents txtLN As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnClear As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnUpdate As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnDelete As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnAdd As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents GunaLabel2 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents txtFN As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents ImgQR As Guna.UI2.WinForms.Guna2PictureBox
    Friend WithEvents GunaLabel12 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents txtID As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents GunaLabel13 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents windowControl As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents Guna2ControlBox2 As Guna.UI2.WinForms.Guna2ControlBox
    Friend WithEvents Guna2Panel3 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents GunaLabel1 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents Guna2Panel2 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents GunaLabel14 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents Guna2Panel1 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents txtNationality As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents cmbGender As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents GunaLabel15 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents GunaLabel11 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents lblTopBarIndicator As Guna.UI.WinForms.GunaLabel
    Friend WithEvents Guna2PictureBox1 As Guna.UI2.WinForms.Guna2PictureBox
    Friend WithEvents txtStatus As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents dtpDateOfBirth As Guna.UI.WinForms.GunaDateTimePicker
    Friend WithEvents dtpTimeUpdatedAt As Guna.UI.WinForms.GunaDateTimePicker
    Friend WithEvents dtpDateUpdatedAt As Guna.UI.WinForms.GunaDateTimePicker
    Friend WithEvents dtpJoinTime As Guna.UI.WinForms.GunaDateTimePicker
    Friend WithEvents dtpJoinDate As Guna.UI.WinForms.GunaDateTimePicker
    Friend WithEvents cmbLicense As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents GunaLabel16 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents Guna2Panel5 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents Guna2Button1 As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents ImgVehicle As Guna.UI2.WinForms.Guna2PictureBox
End Class
