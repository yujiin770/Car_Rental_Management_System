<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmCarsCRUD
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmCarsCRUD))
        Me.MainPanel = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.GunaLabel11 = New Guna.UI.WinForms.GunaLabel()
        Me.Guna2Panel2 = New Guna.UI2.WinForms.Guna2Panel()
        Me.GunaLabel10 = New Guna.UI.WinForms.GunaLabel()
        Me.Guna2Panel1 = New Guna.UI2.WinForms.Guna2Panel()
        Me.ImgQR = New Guna.UI2.WinForms.Guna2PictureBox()
        Me.Guna2Panel5 = New Guna.UI2.WinForms.Guna2Panel()
        Me.Guna2Button1 = New Guna.UI2.WinForms.Guna2Button()
        Me.ImgVehicle = New Guna.UI2.WinForms.Guna2PictureBox()
        Me.dtpTimeUpdatedAt = New Guna.UI.WinForms.GunaDateTimePicker()
        Me.dtpDateUpdatedAt = New Guna.UI.WinForms.GunaDateTimePicker()
        Me.dtpTimeCreatedAt = New Guna.UI.WinForms.GunaDateTimePicker()
        Me.dtpDateCreatedAt = New Guna.UI.WinForms.GunaDateTimePicker()
        Me.cmbTransmission = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.cmbVehicleType = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.GunaLabel3 = New Guna.UI.WinForms.GunaLabel()
        Me.windowControl = New Guna.UI2.WinForms.Guna2Panel()
        Me.Guna2PictureBox1 = New Guna.UI2.WinForms.Guna2PictureBox()
        Me.lblTopBarIndicator = New Guna.UI.WinForms.GunaLabel()
        Me.Guna2ControlBox2 = New Guna.UI2.WinForms.Guna2ControlBox()
        Me.Guna2Panel3 = New Guna.UI2.WinForms.Guna2Panel()
        Me.GunaLabel1 = New Guna.UI.WinForms.GunaLabel()
        Me.txtID = New Guna.UI2.WinForms.Guna2TextBox()
        Me.GunaLabel14 = New Guna.UI.WinForms.GunaLabel()
        Me.cmbStatus = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.GunaLabel13 = New Guna.UI.WinForms.GunaLabel()
        Me.GunaLabel12 = New Guna.UI.WinForms.GunaLabel()
        Me.txtFuelType = New Guna.UI2.WinForms.Guna2TextBox()
        Me.GunaLabel9 = New Guna.UI.WinForms.GunaLabel()
        Me.GunaLabel8 = New Guna.UI.WinForms.GunaLabel()
        Me.GunaLabel7 = New Guna.UI.WinForms.GunaLabel()
        Me.GunaLabel6 = New Guna.UI.WinForms.GunaLabel()
        Me.txtYear = New Guna.UI2.WinForms.Guna2TextBox()
        Me.GunaLabel5 = New Guna.UI.WinForms.GunaLabel()
        Me.txtRatePerDay = New Guna.UI2.WinForms.Guna2TextBox()
        Me.GunaLabel4 = New Guna.UI.WinForms.GunaLabel()
        Me.txtModel = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnClear = New Guna.UI2.WinForms.Guna2Button()
        Me.btnUpdate = New Guna.UI2.WinForms.Guna2Button()
        Me.btnDelete = New Guna.UI2.WinForms.Guna2Button()
        Me.btnAdd = New Guna.UI2.WinForms.Guna2Button()
        Me.GunaLabel2 = New Guna.UI.WinForms.GunaLabel()
        Me.txtPlate = New Guna.UI2.WinForms.Guna2TextBox()
        Me.MainPanel.SuspendLayout()
        Me.Guna2Panel2.SuspendLayout()
        Me.Guna2Panel1.SuspendLayout()
        CType(Me.ImgQR, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Guna2Panel5.SuspendLayout()
        CType(Me.ImgVehicle, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.windowControl.SuspendLayout()
        CType(Me.Guna2PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Guna2Panel3.SuspendLayout()
        Me.SuspendLayout()
        '
        'MainPanel
        '
        Me.MainPanel.BorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.MainPanel.BorderThickness = 5
        Me.MainPanel.Controls.Add(Me.GunaLabel11)
        Me.MainPanel.Controls.Add(Me.Guna2Panel2)
        Me.MainPanel.Controls.Add(Me.Guna2Panel1)
        Me.MainPanel.Controls.Add(Me.Guna2Panel5)
        Me.MainPanel.Controls.Add(Me.dtpTimeUpdatedAt)
        Me.MainPanel.Controls.Add(Me.dtpDateUpdatedAt)
        Me.MainPanel.Controls.Add(Me.dtpTimeCreatedAt)
        Me.MainPanel.Controls.Add(Me.dtpDateCreatedAt)
        Me.MainPanel.Controls.Add(Me.cmbTransmission)
        Me.MainPanel.Controls.Add(Me.cmbVehicleType)
        Me.MainPanel.Controls.Add(Me.GunaLabel3)
        Me.MainPanel.Controls.Add(Me.windowControl)
        Me.MainPanel.Controls.Add(Me.Guna2Panel3)
        Me.MainPanel.Controls.Add(Me.txtID)
        Me.MainPanel.Controls.Add(Me.GunaLabel14)
        Me.MainPanel.Controls.Add(Me.cmbStatus)
        Me.MainPanel.Controls.Add(Me.GunaLabel13)
        Me.MainPanel.Controls.Add(Me.GunaLabel12)
        Me.MainPanel.Controls.Add(Me.txtFuelType)
        Me.MainPanel.Controls.Add(Me.GunaLabel9)
        Me.MainPanel.Controls.Add(Me.GunaLabel8)
        Me.MainPanel.Controls.Add(Me.GunaLabel7)
        Me.MainPanel.Controls.Add(Me.GunaLabel6)
        Me.MainPanel.Controls.Add(Me.txtYear)
        Me.MainPanel.Controls.Add(Me.GunaLabel5)
        Me.MainPanel.Controls.Add(Me.txtRatePerDay)
        Me.MainPanel.Controls.Add(Me.GunaLabel4)
        Me.MainPanel.Controls.Add(Me.txtModel)
        Me.MainPanel.Controls.Add(Me.btnClear)
        Me.MainPanel.Controls.Add(Me.btnUpdate)
        Me.MainPanel.Controls.Add(Me.btnDelete)
        Me.MainPanel.Controls.Add(Me.btnAdd)
        Me.MainPanel.Controls.Add(Me.GunaLabel2)
        Me.MainPanel.Controls.Add(Me.txtPlate)
        Me.MainPanel.FillColor = System.Drawing.Color.FromArgb(CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.MainPanel.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer))
        Me.MainPanel.Location = New System.Drawing.Point(1, -2)
        Me.MainPanel.Name = "MainPanel"
        Me.MainPanel.ShadowDecoration.Parent = Me.MainPanel
        Me.MainPanel.Size = New System.Drawing.Size(1068, 594)
        Me.MainPanel.TabIndex = 2
        '
        'GunaLabel11
        '
        Me.GunaLabel11.AutoSize = True
        Me.GunaLabel11.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel11.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaLabel11.ForeColor = System.Drawing.Color.Gold
        Me.GunaLabel11.Location = New System.Drawing.Point(586, 55)
        Me.GunaLabel11.Name = "GunaLabel11"
        Me.GunaLabel11.Size = New System.Drawing.Size(266, 32)
        Me.GunaLabel11.TabIndex = 1005
        Me.GunaLabel11.Text = "Note: Single Click to upload a vehicle image " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "(Max 100 MB, auto-compressed)." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'Guna2Panel2
        '
        Me.Guna2Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2Panel2.Controls.Add(Me.GunaLabel10)
        Me.Guna2Panel2.Location = New System.Drawing.Point(858, 258)
        Me.Guna2Panel2.Name = "Guna2Panel2"
        Me.Guna2Panel2.ShadowDecoration.Parent = Me.Guna2Panel2
        Me.Guna2Panel2.Size = New System.Drawing.Size(186, 32)
        Me.Guna2Panel2.TabIndex = 58
        '
        'GunaLabel10
        '
        Me.GunaLabel10.AutoSize = True
        Me.GunaLabel10.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel10.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaLabel10.ForeColor = System.Drawing.Color.White
        Me.GunaLabel10.Location = New System.Drawing.Point(62, 8)
        Me.GunaLabel10.Name = "GunaLabel10"
        Me.GunaLabel10.Size = New System.Drawing.Size(73, 18)
        Me.GunaLabel10.TabIndex = 22
        Me.GunaLabel10.Text = "QR Code"
        '
        'Guna2Panel1
        '
        Me.Guna2Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2Panel1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2Panel1.BorderThickness = 7
        Me.Guna2Panel1.Controls.Add(Me.ImgQR)
        Me.Guna2Panel1.FillColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2Panel1.Location = New System.Drawing.Point(858, 290)
        Me.Guna2Panel1.Name = "Guna2Panel1"
        Me.Guna2Panel1.ShadowDecoration.Parent = Me.Guna2Panel1
        Me.Guna2Panel1.Size = New System.Drawing.Size(186, 188)
        Me.Guna2Panel1.TabIndex = 57
        '
        'ImgQR
        '
        Me.ImgQR.BackColor = System.Drawing.Color.Transparent
        Me.ImgQR.Image = CType(resources.GetObject("ImgQR.Image"), System.Drawing.Image)
        Me.ImgQR.Location = New System.Drawing.Point(2, 3)
        Me.ImgQR.Name = "ImgQR"
        Me.ImgQR.ShadowDecoration.Parent = Me.ImgQR
        Me.ImgQR.Size = New System.Drawing.Size(183, 182)
        Me.ImgQR.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.ImgQR.TabIndex = 27
        Me.ImgQR.TabStop = False
        '
        'Guna2Panel5
        '
        Me.Guna2Panel5.BackColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2Panel5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2Panel5.BorderThickness = 7
        Me.Guna2Panel5.Controls.Add(Me.Guna2Button1)
        Me.Guna2Panel5.Controls.Add(Me.ImgVehicle)
        Me.Guna2Panel5.FillColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2Panel5.Location = New System.Drawing.Point(858, 50)
        Me.Guna2Panel5.Name = "Guna2Panel5"
        Me.Guna2Panel5.ShadowDecoration.Parent = Me.Guna2Panel5
        Me.Guna2Panel5.Size = New System.Drawing.Size(186, 188)
        Me.Guna2Panel5.TabIndex = 59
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
        Me.dtpTimeUpdatedAt.Location = New System.Drawing.Point(580, 450)
        Me.dtpTimeUpdatedAt.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.dtpTimeUpdatedAt.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.dtpTimeUpdatedAt.Name = "dtpTimeUpdatedAt"
        Me.dtpTimeUpdatedAt.OnHoverBaseColor = System.Drawing.Color.White
        Me.dtpTimeUpdatedAt.OnHoverBorderColor = System.Drawing.Color.DarkRed
        Me.dtpTimeUpdatedAt.OnHoverForeColor = System.Drawing.Color.DarkRed
        Me.dtpTimeUpdatedAt.OnPressedColor = System.Drawing.Color.Black
        Me.dtpTimeUpdatedAt.Radius = 7
        Me.dtpTimeUpdatedAt.Size = New System.Drawing.Size(254, 34)
        Me.dtpTimeUpdatedAt.TabIndex = 1004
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
        Me.dtpDateUpdatedAt.Location = New System.Drawing.Point(580, 416)
        Me.dtpDateUpdatedAt.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.dtpDateUpdatedAt.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.dtpDateUpdatedAt.Name = "dtpDateUpdatedAt"
        Me.dtpDateUpdatedAt.OnHoverBaseColor = System.Drawing.Color.White
        Me.dtpDateUpdatedAt.OnHoverBorderColor = System.Drawing.Color.DarkRed
        Me.dtpDateUpdatedAt.OnHoverForeColor = System.Drawing.Color.DarkRed
        Me.dtpDateUpdatedAt.OnPressedColor = System.Drawing.Color.Black
        Me.dtpDateUpdatedAt.Radius = 7
        Me.dtpDateUpdatedAt.Size = New System.Drawing.Size(254, 34)
        Me.dtpDateUpdatedAt.TabIndex = 1003
        Me.dtpDateUpdatedAt.Text = "Wednesday, October 1, 2025"
        Me.dtpDateUpdatedAt.Value = New Date(2025, 10, 1, 1, 44, 5, 276)
        '
        'dtpTimeCreatedAt
        '
        Me.dtpTimeCreatedAt.BackColor = System.Drawing.Color.Transparent
        Me.dtpTimeCreatedAt.BaseColor = System.Drawing.Color.White
        Me.dtpTimeCreatedAt.BorderColor = System.Drawing.Color.Black
        Me.dtpTimeCreatedAt.CustomFormat = Nothing
        Me.dtpTimeCreatedAt.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right
        Me.dtpTimeCreatedAt.Enabled = False
        Me.dtpTimeCreatedAt.FocusedColor = System.Drawing.Color.DarkRed
        Me.dtpTimeCreatedAt.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dtpTimeCreatedAt.ForeColor = System.Drawing.Color.Black
        Me.dtpTimeCreatedAt.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.dtpTimeCreatedAt.Location = New System.Drawing.Point(580, 328)
        Me.dtpTimeCreatedAt.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.dtpTimeCreatedAt.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.dtpTimeCreatedAt.Name = "dtpTimeCreatedAt"
        Me.dtpTimeCreatedAt.OnHoverBaseColor = System.Drawing.Color.White
        Me.dtpTimeCreatedAt.OnHoverBorderColor = System.Drawing.Color.DarkRed
        Me.dtpTimeCreatedAt.OnHoverForeColor = System.Drawing.Color.DarkRed
        Me.dtpTimeCreatedAt.OnPressedColor = System.Drawing.Color.Black
        Me.dtpTimeCreatedAt.Radius = 7
        Me.dtpTimeCreatedAt.Size = New System.Drawing.Size(254, 34)
        Me.dtpTimeCreatedAt.TabIndex = 1002
        Me.dtpTimeCreatedAt.Text = "1:44:05 AM"
        Me.dtpTimeCreatedAt.Value = New Date(2025, 10, 1, 1, 44, 5, 276)
        '
        'dtpDateCreatedAt
        '
        Me.dtpDateCreatedAt.BackColor = System.Drawing.Color.Transparent
        Me.dtpDateCreatedAt.BaseColor = System.Drawing.Color.White
        Me.dtpDateCreatedAt.BorderColor = System.Drawing.Color.Black
        Me.dtpDateCreatedAt.CustomFormat = Nothing
        Me.dtpDateCreatedAt.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right
        Me.dtpDateCreatedAt.Enabled = False
        Me.dtpDateCreatedAt.FocusedColor = System.Drawing.Color.DarkRed
        Me.dtpDateCreatedAt.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dtpDateCreatedAt.ForeColor = System.Drawing.Color.Black
        Me.dtpDateCreatedAt.Location = New System.Drawing.Point(580, 294)
        Me.dtpDateCreatedAt.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.dtpDateCreatedAt.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.dtpDateCreatedAt.Name = "dtpDateCreatedAt"
        Me.dtpDateCreatedAt.OnHoverBaseColor = System.Drawing.Color.White
        Me.dtpDateCreatedAt.OnHoverBorderColor = System.Drawing.Color.DarkRed
        Me.dtpDateCreatedAt.OnHoverForeColor = System.Drawing.Color.DarkRed
        Me.dtpDateCreatedAt.OnPressedColor = System.Drawing.Color.Black
        Me.dtpDateCreatedAt.Radius = 7
        Me.dtpDateCreatedAt.Size = New System.Drawing.Size(254, 34)
        Me.dtpDateCreatedAt.TabIndex = 1002
        Me.dtpDateCreatedAt.Text = "Wednesday, October 1, 2025"
        Me.dtpDateCreatedAt.Value = New Date(2025, 10, 1, 1, 44, 5, 276)
        '
        'cmbTransmission
        '
        Me.cmbTransmission.BackColor = System.Drawing.Color.Transparent
        Me.cmbTransmission.BorderRadius = 7
        Me.cmbTransmission.BorderThickness = 2
        Me.cmbTransmission.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cmbTransmission.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbTransmission.FocusedColor = System.Drawing.Color.Empty
        Me.cmbTransmission.FocusedState.Parent = Me.cmbTransmission
        Me.cmbTransmission.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbTransmission.ForeColor = System.Drawing.Color.FromArgb(CType(CType(68, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.cmbTransmission.FormattingEnabled = True
        Me.cmbTransmission.HoverState.Parent = Me.cmbTransmission
        Me.cmbTransmission.ItemHeight = 30
        Me.cmbTransmission.Items.AddRange(New Object() {"Automatic", "Manual"})
        Me.cmbTransmission.ItemsAppearance.Parent = Me.cmbTransmission
        Me.cmbTransmission.Location = New System.Drawing.Point(27, 449)
        Me.cmbTransmission.Name = "cmbTransmission"
        Me.cmbTransmission.ShadowDecoration.Parent = Me.cmbTransmission
        Me.cmbTransmission.Size = New System.Drawing.Size(253, 36)
        Me.cmbTransmission.TabIndex = 1001
        '
        'cmbVehicleType
        '
        Me.cmbVehicleType.BackColor = System.Drawing.Color.Transparent
        Me.cmbVehicleType.BorderRadius = 7
        Me.cmbVehicleType.BorderThickness = 2
        Me.cmbVehicleType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cmbVehicleType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbVehicleType.FocusedColor = System.Drawing.Color.Empty
        Me.cmbVehicleType.FocusedState.Parent = Me.cmbVehicleType
        Me.cmbVehicleType.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbVehicleType.ForeColor = System.Drawing.Color.FromArgb(CType(CType(68, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.cmbVehicleType.FormattingEnabled = True
        Me.cmbVehicleType.HoverState.Parent = Me.cmbVehicleType
        Me.cmbVehicleType.ItemHeight = 30
        Me.cmbVehicleType.Items.AddRange(New Object() {"Two-wheeler", "Four-wheeler", "Multi-axle"})
        Me.cmbVehicleType.ItemsAppearance.Parent = Me.cmbVehicleType
        Me.cmbVehicleType.Location = New System.Drawing.Point(27, 173)
        Me.cmbVehicleType.Name = "cmbVehicleType"
        Me.cmbVehicleType.ShadowDecoration.Parent = Me.cmbVehicleType
        Me.cmbVehicleType.Size = New System.Drawing.Size(253, 36)
        Me.cmbVehicleType.TabIndex = 1000
        '
        'GunaLabel3
        '
        Me.GunaLabel3.AutoSize = True
        Me.GunaLabel3.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel3.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaLabel3.ForeColor = System.Drawing.Color.White
        Me.GunaLabel3.Location = New System.Drawing.Point(23, 143)
        Me.GunaLabel3.Name = "GunaLabel3"
        Me.GunaLabel3.Size = New System.Drawing.Size(133, 19)
        Me.GunaLabel3.TabIndex = 63
        Me.GunaLabel3.Text = "Types of Vehicle"
        '
        'windowControl
        '
        Me.windowControl.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.windowControl.Controls.Add(Me.Guna2PictureBox1)
        Me.windowControl.Controls.Add(Me.lblTopBarIndicator)
        Me.windowControl.Controls.Add(Me.Guna2ControlBox2)
        Me.windowControl.Location = New System.Drawing.Point(0, 1)
        Me.windowControl.Name = "windowControl"
        Me.windowControl.ShadowDecoration.Parent = Me.windowControl
        Me.windowControl.Size = New System.Drawing.Size(1075, 43)
        Me.windowControl.TabIndex = 56
        '
        'Guna2PictureBox1
        '
        Me.Guna2PictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2PictureBox1.Image = CType(resources.GetObject("Guna2PictureBox1.Image"), System.Drawing.Image)
        Me.Guna2PictureBox1.Location = New System.Drawing.Point(3, 4)
        Me.Guna2PictureBox1.Name = "Guna2PictureBox1"
        Me.Guna2PictureBox1.ShadowDecoration.Parent = Me.Guna2PictureBox1
        Me.Guna2PictureBox1.Size = New System.Drawing.Size(42, 36)
        Me.Guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.Guna2PictureBox1.TabIndex = 28
        Me.Guna2PictureBox1.TabStop = False
        '
        'lblTopBarIndicator
        '
        Me.lblTopBarIndicator.AutoSize = True
        Me.lblTopBarIndicator.BackColor = System.Drawing.Color.Transparent
        Me.lblTopBarIndicator.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTopBarIndicator.ForeColor = System.Drawing.Color.White
        Me.lblTopBarIndicator.Location = New System.Drawing.Point(52, 15)
        Me.lblTopBarIndicator.Name = "lblTopBarIndicator"
        Me.lblTopBarIndicator.Size = New System.Drawing.Size(185, 16)
        Me.lblTopBarIndicator.TabIndex = 60
        Me.lblTopBarIndicator.Text = "Vehicles Details > Add Vehicle"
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
        Me.Guna2ControlBox2.Location = New System.Drawing.Point(1028, 7)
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
        Me.Guna2Panel3.Location = New System.Drawing.Point(-11, 41)
        Me.Guna2Panel3.Name = "Guna2Panel3"
        Me.Guna2Panel3.ShadowDecoration.Parent = Me.Guna2Panel3
        Me.Guna2Panel3.Size = New System.Drawing.Size(379, 75)
        Me.Guna2Panel3.TabIndex = 59
        '
        'GunaLabel1
        '
        Me.GunaLabel1.AutoSize = True
        Me.GunaLabel1.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel1.Font = New System.Drawing.Font("Segoe UI", 36.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaLabel1.ForeColor = System.Drawing.Color.White
        Me.GunaLabel1.Location = New System.Drawing.Point(13, 6)
        Me.GunaLabel1.Name = "GunaLabel1"
        Me.GunaLabel1.Size = New System.Drawing.Size(357, 65)
        Me.GunaLabel1.TabIndex = 2
        Me.GunaLabel1.Text = "Vehicle Details"
        '
        'txtID
        '
        Me.txtID.BackColor = System.Drawing.Color.Transparent
        Me.txtID.BorderRadius = 7
        Me.txtID.BorderThickness = 2
        Me.txtID.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtID.DefaultText = ""
        Me.txtID.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtID.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtID.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtID.DisabledState.Parent = Me.txtID
        Me.txtID.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtID.Enabled = False
        Me.txtID.FocusedState.Parent = Me.txtID
        Me.txtID.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtID.HoverState.Parent = Me.txtID
        Me.txtID.Location = New System.Drawing.Point(582, 173)
        Me.txtID.Name = "txtID"
        Me.txtID.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtID.PlaceholderText = "ID"
        Me.txtID.SelectedText = ""
        Me.txtID.ShadowDecoration.Parent = Me.txtID
        Me.txtID.Size = New System.Drawing.Size(252, 36)
        Me.txtID.TabIndex = 999
        '
        'GunaLabel14
        '
        Me.GunaLabel14.AutoSize = True
        Me.GunaLabel14.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel14.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaLabel14.ForeColor = System.Drawing.Color.White
        Me.GunaLabel14.Location = New System.Drawing.Point(577, 143)
        Me.GunaLabel14.Name = "GunaLabel14"
        Me.GunaLabel14.Size = New System.Drawing.Size(25, 19)
        Me.GunaLabel14.TabIndex = 54
        Me.GunaLabel14.Text = "ID"
        '
        'cmbStatus
        '
        Me.cmbStatus.BackColor = System.Drawing.Color.Transparent
        Me.cmbStatus.BorderRadius = 7
        Me.cmbStatus.BorderThickness = 2
        Me.cmbStatus.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbStatus.FocusedColor = System.Drawing.Color.Empty
        Me.cmbStatus.FocusedState.Parent = Me.cmbStatus
        Me.cmbStatus.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(68, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.cmbStatus.FormattingEnabled = True
        Me.cmbStatus.HoverState.Parent = Me.cmbStatus
        Me.cmbStatus.ItemHeight = 30
        Me.cmbStatus.Items.AddRange(New Object() {"Available", "Rented", "Maintenance", "Unavailable"})
        Me.cmbStatus.ItemsAppearance.Parent = Me.cmbStatus
        Me.cmbStatus.Location = New System.Drawing.Point(302, 355)
        Me.cmbStatus.Name = "cmbStatus"
        Me.cmbStatus.ShadowDecoration.Parent = Me.cmbStatus
        Me.cmbStatus.Size = New System.Drawing.Size(253, 36)
        Me.cmbStatus.TabIndex = 6
        '
        'GunaLabel13
        '
        Me.GunaLabel13.AutoSize = True
        Me.GunaLabel13.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel13.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaLabel13.ForeColor = System.Drawing.Color.White
        Me.GunaLabel13.Location = New System.Drawing.Point(298, 416)
        Me.GunaLabel13.Name = "GunaLabel13"
        Me.GunaLabel13.Size = New System.Drawing.Size(83, 19)
        Me.GunaLabel13.TabIndex = 26
        Me.GunaLabel13.Text = "Fuel Type"
        '
        'GunaLabel12
        '
        Me.GunaLabel12.AutoSize = True
        Me.GunaLabel12.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel12.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaLabel12.ForeColor = System.Drawing.Color.White
        Me.GunaLabel12.Location = New System.Drawing.Point(23, 416)
        Me.GunaLabel12.Name = "GunaLabel12"
        Me.GunaLabel12.Size = New System.Drawing.Size(112, 19)
        Me.GunaLabel12.TabIndex = 26
        Me.GunaLabel12.Text = "Transmission"
        '
        'txtFuelType
        '
        Me.txtFuelType.BackColor = System.Drawing.Color.Transparent
        Me.txtFuelType.BorderRadius = 7
        Me.txtFuelType.BorderThickness = 2
        Me.txtFuelType.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtFuelType.DefaultText = ""
        Me.txtFuelType.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtFuelType.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtFuelType.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtFuelType.DisabledState.Parent = Me.txtFuelType
        Me.txtFuelType.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtFuelType.FocusedState.Parent = Me.txtFuelType
        Me.txtFuelType.ForeColor = System.Drawing.Color.Black
        Me.txtFuelType.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtFuelType.HoverState.Parent = Me.txtFuelType
        Me.txtFuelType.Location = New System.Drawing.Point(303, 449)
        Me.txtFuelType.Name = "txtFuelType"
        Me.txtFuelType.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtFuelType.PlaceholderText = "E.g., Petrol"
        Me.txtFuelType.SelectedText = ""
        Me.txtFuelType.ShadowDecoration.Parent = Me.txtFuelType
        Me.txtFuelType.Size = New System.Drawing.Size(253, 36)
        Me.txtFuelType.TabIndex = 7
        '
        'GunaLabel9
        '
        Me.GunaLabel9.AutoSize = True
        Me.GunaLabel9.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel9.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaLabel9.ForeColor = System.Drawing.Color.White
        Me.GunaLabel9.Location = New System.Drawing.Point(577, 259)
        Me.GunaLabel9.Name = "GunaLabel9"
        Me.GunaLabel9.Size = New System.Drawing.Size(88, 19)
        Me.GunaLabel9.TabIndex = 21
        Me.GunaLabel9.Text = "Created At"
        '
        'GunaLabel8
        '
        Me.GunaLabel8.AutoSize = True
        Me.GunaLabel8.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel8.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaLabel8.ForeColor = System.Drawing.Color.White
        Me.GunaLabel8.Location = New System.Drawing.Point(578, 386)
        Me.GunaLabel8.Name = "GunaLabel8"
        Me.GunaLabel8.Size = New System.Drawing.Size(93, 19)
        Me.GunaLabel8.TabIndex = 18
        Me.GunaLabel8.Text = "Updated At"
        '
        'GunaLabel7
        '
        Me.GunaLabel7.AutoSize = True
        Me.GunaLabel7.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel7.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaLabel7.ForeColor = System.Drawing.Color.White
        Me.GunaLabel7.Location = New System.Drawing.Point(298, 322)
        Me.GunaLabel7.Name = "GunaLabel7"
        Me.GunaLabel7.Size = New System.Drawing.Size(58, 19)
        Me.GunaLabel7.TabIndex = 16
        Me.GunaLabel7.Text = "Status"
        '
        'GunaLabel6
        '
        Me.GunaLabel6.AutoSize = True
        Me.GunaLabel6.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel6.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaLabel6.ForeColor = System.Drawing.Color.White
        Me.GunaLabel6.Location = New System.Drawing.Point(298, 233)
        Me.GunaLabel6.Name = "GunaLabel6"
        Me.GunaLabel6.Size = New System.Drawing.Size(42, 19)
        Me.GunaLabel6.TabIndex = 14
        Me.GunaLabel6.Text = "Year"
        '
        'txtYear
        '
        Me.txtYear.BackColor = System.Drawing.Color.Transparent
        Me.txtYear.BorderRadius = 7
        Me.txtYear.BorderThickness = 2
        Me.txtYear.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtYear.DefaultText = ""
        Me.txtYear.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtYear.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtYear.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtYear.DisabledState.Parent = Me.txtYear
        Me.txtYear.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtYear.FocusedState.Parent = Me.txtYear
        Me.txtYear.ForeColor = System.Drawing.Color.Black
        Me.txtYear.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtYear.HoverState.Parent = Me.txtYear
        Me.txtYear.Location = New System.Drawing.Point(302, 266)
        Me.txtYear.Name = "txtYear"
        Me.txtYear.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtYear.PlaceholderText = "E.g., 2020"
        Me.txtYear.SelectedText = ""
        Me.txtYear.ShadowDecoration.Parent = Me.txtYear
        Me.txtYear.Size = New System.Drawing.Size(253, 36)
        Me.txtYear.TabIndex = 5
        '
        'GunaLabel5
        '
        Me.GunaLabel5.AutoSize = True
        Me.GunaLabel5.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel5.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaLabel5.ForeColor = System.Drawing.Color.White
        Me.GunaLabel5.Location = New System.Drawing.Point(298, 143)
        Me.GunaLabel5.Name = "GunaLabel5"
        Me.GunaLabel5.Size = New System.Drawing.Size(156, 19)
        Me.GunaLabel5.TabIndex = 12
        Me.GunaLabel5.Text = "Rate Per Day (PHP)"
        '
        'txtRatePerDay
        '
        Me.txtRatePerDay.BackColor = System.Drawing.Color.Transparent
        Me.txtRatePerDay.BorderRadius = 7
        Me.txtRatePerDay.BorderThickness = 2
        Me.txtRatePerDay.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtRatePerDay.DefaultText = ""
        Me.txtRatePerDay.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtRatePerDay.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtRatePerDay.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtRatePerDay.DisabledState.Parent = Me.txtRatePerDay
        Me.txtRatePerDay.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtRatePerDay.FocusedState.Parent = Me.txtRatePerDay
        Me.txtRatePerDay.ForeColor = System.Drawing.Color.Black
        Me.txtRatePerDay.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtRatePerDay.HoverState.Parent = Me.txtRatePerDay
        Me.txtRatePerDay.Location = New System.Drawing.Point(302, 176)
        Me.txtRatePerDay.Name = "txtRatePerDay"
        Me.txtRatePerDay.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtRatePerDay.PlaceholderText = "E.g., 1500.00"
        Me.txtRatePerDay.SelectedText = ""
        Me.txtRatePerDay.ShadowDecoration.Parent = Me.txtRatePerDay
        Me.txtRatePerDay.Size = New System.Drawing.Size(253, 36)
        Me.txtRatePerDay.TabIndex = 4
        '
        'GunaLabel4
        '
        Me.GunaLabel4.AutoSize = True
        Me.GunaLabel4.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel4.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaLabel4.ForeColor = System.Drawing.Color.White
        Me.GunaLabel4.Location = New System.Drawing.Point(23, 233)
        Me.GunaLabel4.Name = "GunaLabel4"
        Me.GunaLabel4.Size = New System.Drawing.Size(55, 19)
        Me.GunaLabel4.TabIndex = 10
        Me.GunaLabel4.Text = "Model"
        '
        'txtModel
        '
        Me.txtModel.BackColor = System.Drawing.Color.Transparent
        Me.txtModel.BorderRadius = 7
        Me.txtModel.BorderThickness = 2
        Me.txtModel.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtModel.DefaultText = ""
        Me.txtModel.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtModel.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtModel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtModel.DisabledState.Parent = Me.txtModel
        Me.txtModel.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtModel.FocusedState.Parent = Me.txtModel
        Me.txtModel.ForeColor = System.Drawing.Color.Black
        Me.txtModel.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtModel.HoverState.Parent = Me.txtModel
        Me.txtModel.Location = New System.Drawing.Point(27, 266)
        Me.txtModel.Name = "txtModel"
        Me.txtModel.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtModel.PlaceholderText = "E.g., Ford Escape"
        Me.txtModel.SelectedText = ""
        Me.txtModel.ShadowDecoration.Parent = Me.txtModel
        Me.txtModel.Size = New System.Drawing.Size(253, 36)
        Me.txtModel.TabIndex = 1
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.Transparent
        Me.btnClear.BorderRadius = 7
        Me.btnClear.BorderThickness = 2
        Me.btnClear.CheckedState.Parent = Me.btnClear
        Me.btnClear.CustomImages.Parent = Me.btnClear
        Me.btnClear.FillColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnClear.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClear.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnClear.HoverState.Parent = Me.btnClear
        Me.btnClear.Location = New System.Drawing.Point(25, 533)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.ShadowDecoration.Parent = Me.btnClear
        Me.btnClear.Size = New System.Drawing.Size(180, 45)
        Me.btnClear.TabIndex = 6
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
        Me.btnUpdate.Location = New System.Drawing.Point(855, 532)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.ShadowDecoration.Parent = Me.btnUpdate
        Me.btnUpdate.Size = New System.Drawing.Size(189, 45)
        Me.btnUpdate.TabIndex = 9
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
        Me.btnDelete.Location = New System.Drawing.Point(375, 55)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.ShadowDecoration.Parent = Me.btnDelete
        Me.btnDelete.Size = New System.Drawing.Size(180, 45)
        Me.btnDelete.TabIndex = 4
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
        Me.btnAdd.Location = New System.Drawing.Point(855, 493)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.ShadowDecoration.Parent = Me.btnAdd
        Me.btnAdd.Size = New System.Drawing.Size(189, 45)
        Me.btnAdd.TabIndex = 8
        Me.btnAdd.Text = "Add"
        '
        'GunaLabel2
        '
        Me.GunaLabel2.AutoSize = True
        Me.GunaLabel2.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel2.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaLabel2.ForeColor = System.Drawing.Color.White
        Me.GunaLabel2.Location = New System.Drawing.Point(23, 322)
        Me.GunaLabel2.Name = "GunaLabel2"
        Me.GunaLabel2.Size = New System.Drawing.Size(112, 19)
        Me.GunaLabel2.TabIndex = 2
        Me.GunaLabel2.Text = "Plate Number"
        '
        'txtPlate
        '
        Me.txtPlate.BackColor = System.Drawing.Color.Transparent
        Me.txtPlate.BorderRadius = 7
        Me.txtPlate.BorderThickness = 2
        Me.txtPlate.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtPlate.DefaultText = ""
        Me.txtPlate.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtPlate.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtPlate.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtPlate.DisabledState.Parent = Me.txtPlate
        Me.txtPlate.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtPlate.FocusedState.Parent = Me.txtPlate
        Me.txtPlate.ForeColor = System.Drawing.Color.Black
        Me.txtPlate.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtPlate.HoverState.Parent = Me.txtPlate
        Me.txtPlate.Location = New System.Drawing.Point(27, 355)
        Me.txtPlate.Name = "txtPlate"
        Me.txtPlate.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtPlate.PlaceholderText = "E.g., ABC123"
        Me.txtPlate.SelectedText = ""
        Me.txtPlate.ShadowDecoration.Parent = Me.txtPlate
        Me.txtPlate.Size = New System.Drawing.Size(253, 36)
        Me.txtPlate.TabIndex = 2
        '
        'FrmCarsCRUD
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Black
        Me.ClientSize = New System.Drawing.Size(1070, 593)
        Me.Controls.Add(Me.MainPanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FrmCarsCRUD"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmCarsCRUD"
        Me.MainPanel.ResumeLayout(False)
        Me.MainPanel.PerformLayout()
        Me.Guna2Panel2.ResumeLayout(False)
        Me.Guna2Panel2.PerformLayout()
        Me.Guna2Panel1.ResumeLayout(False)
        CType(Me.ImgQR, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Guna2Panel5.ResumeLayout(False)
        CType(Me.ImgVehicle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.windowControl.ResumeLayout(False)
        Me.windowControl.PerformLayout()
        CType(Me.Guna2PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Guna2Panel3.ResumeLayout(False)
        Me.Guna2Panel3.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MainPanel As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents windowControl As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents Guna2ControlBox2 As Guna.UI2.WinForms.Guna2ControlBox
    Friend WithEvents txtID As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents GunaLabel14 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents cmbStatus As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents GunaLabel13 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents GunaLabel12 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents txtFuelType As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents GunaLabel9 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents GunaLabel8 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents GunaLabel7 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents GunaLabel6 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents txtYear As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents GunaLabel5 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents txtRatePerDay As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents GunaLabel4 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents txtModel As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnClear As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnUpdate As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnDelete As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnAdd As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents GunaLabel2 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents txtPlate As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Guna2Panel3 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents GunaLabel1 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents lblTopBarIndicator As Guna.UI.WinForms.GunaLabel
    Friend WithEvents Guna2PictureBox1 As Guna.UI2.WinForms.Guna2PictureBox
    Friend WithEvents cmbVehicleType As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents GunaLabel3 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents cmbTransmission As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents dtpTimeCreatedAt As Guna.UI.WinForms.GunaDateTimePicker
    Friend WithEvents dtpDateCreatedAt As Guna.UI.WinForms.GunaDateTimePicker
    Friend WithEvents dtpTimeUpdatedAt As Guna.UI.WinForms.GunaDateTimePicker
    Friend WithEvents dtpDateUpdatedAt As Guna.UI.WinForms.GunaDateTimePicker
    Friend WithEvents Guna2Panel5 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents ImgVehicle As Guna.UI2.WinForms.Guna2PictureBox
    Friend WithEvents GunaLabel11 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents Guna2Button1 As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Guna2Panel2 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents GunaLabel10 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents Guna2Panel1 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents ImgQR As Guna.UI2.WinForms.Guna2PictureBox
End Class
