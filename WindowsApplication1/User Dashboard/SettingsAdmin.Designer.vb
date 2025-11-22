<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SettingsAdmin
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(SettingsAdmin))
        Me.windowControl = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblTopBarIndicator = New Guna.UI.WinForms.GunaLabel()
        Me.Guna2ControlBox3 = New Guna.UI2.WinForms.Guna2ControlBox()
        Me.Guna2ControlBox2 = New Guna.UI2.WinForms.Guna2ControlBox()
        Me.Guna2ControlBox1 = New Guna.UI2.WinForms.Guna2ControlBox()
        Me.GunaLabel1 = New Guna.UI.WinForms.GunaLabel()
        Me.GunaLabel2 = New Guna.UI.WinForms.GunaLabel()
        Me.btnActionLogs = New Guna.UI.WinForms.GunaButton()
        Me.btnLoginAttempt = New Guna.UI.WinForms.GunaButton()
        Me.btnManage = New Guna.UI.WinForms.GunaButton()
        Me.OnlineModePanel = New Guna.UI.WinForms.GunaPanel()
        Me.lblOnlineMode = New System.Windows.Forms.Label()
        Me.GunaWinSwitch1 = New Guna.UI.WinForms.GunaWinSwitch()
        Me.lblOnlineDesc = New System.Windows.Forms.Label()
        Me.GunaSeparator2 = New Guna.UI.WinForms.GunaSeparator()
        Me.GunaSeparator1 = New Guna.UI.WinForms.GunaSeparator()
        Me.panelAdmin = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblHide = New Guna.UI.WinForms.GunaLabel()
        Me.btnNormal = New Guna.UI.WinForms.GunaButton()
        Me.GunaSeparator3 = New Guna.UI.WinForms.GunaSeparator()
        Me.btnBackup = New Guna.UI.WinForms.GunaButton()
        Me.picSettings = New Guna.UI.WinForms.GunaPictureBox()
        Me.windowControl.SuspendLayout()
        Me.OnlineModePanel.SuspendLayout()
        Me.panelAdmin.SuspendLayout()
        CType(Me.picSettings, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'windowControl
        '
        Me.windowControl.BackColor = System.Drawing.Color.Black
        Me.windowControl.Controls.Add(Me.lblTopBarIndicator)
        Me.windowControl.Controls.Add(Me.picSettings)
        Me.windowControl.Controls.Add(Me.Guna2ControlBox3)
        Me.windowControl.Controls.Add(Me.Guna2ControlBox2)
        Me.windowControl.Controls.Add(Me.Guna2ControlBox1)
        Me.windowControl.Location = New System.Drawing.Point(0, 0)
        Me.windowControl.Name = "windowControl"
        Me.windowControl.ShadowDecoration.Parent = Me.windowControl
        Me.windowControl.Size = New System.Drawing.Size(997, 43)
        Me.windowControl.TabIndex = 44
        '
        'lblTopBarIndicator
        '
        Me.lblTopBarIndicator.AutoSize = True
        Me.lblTopBarIndicator.BackColor = System.Drawing.Color.Transparent
        Me.lblTopBarIndicator.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTopBarIndicator.ForeColor = System.Drawing.Color.White
        Me.lblTopBarIndicator.Location = New System.Drawing.Point(43, 14)
        Me.lblTopBarIndicator.Name = "lblTopBarIndicator"
        Me.lblTopBarIndicator.Size = New System.Drawing.Size(193, 16)
        Me.lblTopBarIndicator.TabIndex = 63
        Me.lblTopBarIndicator.Text = "Bigbike && Car Rental > Settings"
        '
        'Guna2ControlBox3
        '
        Me.Guna2ControlBox3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2ControlBox3.BorderRadius = 5
        Me.Guna2ControlBox3.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MinimizeBox
        Me.Guna2ControlBox3.CustomIconSize = 15.0!
        Me.Guna2ControlBox3.FillColor = System.Drawing.Color.FromArgb(CType(CType(74, Byte), Integer), CType(CType(81, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.Guna2ControlBox3.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(115, Byte), Integer), CType(CType(127, Byte), Integer))
        Me.Guna2ControlBox3.HoverState.Parent = Me.Guna2ControlBox3
        Me.Guna2ControlBox3.IconColor = System.Drawing.Color.White
        Me.Guna2ControlBox3.Location = New System.Drawing.Point(862, 7)
        Me.Guna2ControlBox3.Name = "Guna2ControlBox3"
        Me.Guna2ControlBox3.ShadowDecoration.Parent = Me.Guna2ControlBox3
        Me.Guna2ControlBox3.Size = New System.Drawing.Size(38, 29)
        Me.Guna2ControlBox3.TabIndex = 11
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
        Me.Guna2ControlBox2.Location = New System.Drawing.Point(950, 7)
        Me.Guna2ControlBox2.Name = "Guna2ControlBox2"
        Me.Guna2ControlBox2.ShadowDecoration.Parent = Me.Guna2ControlBox2
        Me.Guna2ControlBox2.Size = New System.Drawing.Size(38, 29)
        Me.Guna2ControlBox2.TabIndex = 10
        '
        'Guna2ControlBox1
        '
        Me.Guna2ControlBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2ControlBox1.BorderRadius = 5
        Me.Guna2ControlBox1.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MaximizeBox
        Me.Guna2ControlBox1.CustomIconSize = 15.0!
        Me.Guna2ControlBox1.Enabled = False
        Me.Guna2ControlBox1.FillColor = System.Drawing.Color.FromArgb(CType(CType(74, Byte), Integer), CType(CType(81, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.Guna2ControlBox1.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(115, Byte), Integer), CType(CType(127, Byte), Integer))
        Me.Guna2ControlBox1.HoverState.Parent = Me.Guna2ControlBox1
        Me.Guna2ControlBox1.IconColor = System.Drawing.Color.White
        Me.Guna2ControlBox1.Location = New System.Drawing.Point(906, 7)
        Me.Guna2ControlBox1.Name = "Guna2ControlBox1"
        Me.Guna2ControlBox1.ShadowDecoration.Parent = Me.Guna2ControlBox1
        Me.Guna2ControlBox1.Size = New System.Drawing.Size(38, 29)
        Me.Guna2ControlBox1.TabIndex = 11
        '
        'GunaLabel1
        '
        Me.GunaLabel1.AutoSize = True
        Me.GunaLabel1.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel1.Font = New System.Drawing.Font("Arial", 26.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaLabel1.ForeColor = System.Drawing.Color.Gold
        Me.GunaLabel1.Location = New System.Drawing.Point(12, 52)
        Me.GunaLabel1.Name = "GunaLabel1"
        Me.GunaLabel1.Size = New System.Drawing.Size(270, 40)
        Me.GunaLabel1.TabIndex = 53
        Me.GunaLabel1.Text = "Admin Settings"
        '
        'GunaLabel2
        '
        Me.GunaLabel2.AutoSize = True
        Me.GunaLabel2.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel2.Font = New System.Drawing.Font("Arial", 16.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle))
        Me.GunaLabel2.ForeColor = System.Drawing.Color.White
        Me.GunaLabel2.Location = New System.Drawing.Point(15, 303)
        Me.GunaLabel2.Name = "GunaLabel2"
        Me.GunaLabel2.Size = New System.Drawing.Size(145, 25)
        Me.GunaLabel2.TabIndex = 129
        Me.GunaLabel2.Text = "Control Tabs"
        '
        'btnActionLogs
        '
        Me.btnActionLogs.Animated = True
        Me.btnActionLogs.AnimationHoverSpeed = 1.0!
        Me.btnActionLogs.AnimationSpeed = 0.05!
        Me.btnActionLogs.BackColor = System.Drawing.Color.Transparent
        Me.btnActionLogs.BaseColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnActionLogs.BorderColor = System.Drawing.Color.Black
        Me.btnActionLogs.BorderSize = 2
        Me.btnActionLogs.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnActionLogs.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnActionLogs.FocusedColor = System.Drawing.Color.Empty
        Me.btnActionLogs.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnActionLogs.ForeColor = System.Drawing.SystemColors.Window
        Me.btnActionLogs.Image = Nothing
        Me.btnActionLogs.ImageOffsetX = 10
        Me.btnActionLogs.ImageSize = New System.Drawing.Size(40, 40)
        Me.btnActionLogs.Location = New System.Drawing.Point(17, 337)
        Me.btnActionLogs.Name = "btnActionLogs"
        Me.btnActionLogs.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnActionLogs.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnActionLogs.OnHoverForeColor = System.Drawing.Color.White
        Me.btnActionLogs.OnHoverImage = Nothing
        Me.btnActionLogs.OnPressedColor = System.Drawing.Color.Black
        Me.btnActionLogs.Radius = 8
        Me.btnActionLogs.Size = New System.Drawing.Size(179, 51)
        Me.btnActionLogs.TabIndex = 128
        Me.btnActionLogs.Text = "Action Logs"
        Me.btnActionLogs.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'btnLoginAttempt
        '
        Me.btnLoginAttempt.Animated = True
        Me.btnLoginAttempt.AnimationHoverSpeed = 1.0!
        Me.btnLoginAttempt.AnimationSpeed = 0.05!
        Me.btnLoginAttempt.BackColor = System.Drawing.Color.Transparent
        Me.btnLoginAttempt.BaseColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnLoginAttempt.BorderColor = System.Drawing.Color.Black
        Me.btnLoginAttempt.BorderSize = 2
        Me.btnLoginAttempt.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLoginAttempt.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnLoginAttempt.FocusedColor = System.Drawing.Color.Empty
        Me.btnLoginAttempt.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLoginAttempt.ForeColor = System.Drawing.SystemColors.Window
        Me.btnLoginAttempt.Image = Nothing
        Me.btnLoginAttempt.ImageOffsetX = 10
        Me.btnLoginAttempt.ImageSize = New System.Drawing.Size(40, 40)
        Me.btnLoginAttempt.Location = New System.Drawing.Point(17, 394)
        Me.btnLoginAttempt.Name = "btnLoginAttempt"
        Me.btnLoginAttempt.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnLoginAttempt.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnLoginAttempt.OnHoverForeColor = System.Drawing.Color.White
        Me.btnLoginAttempt.OnHoverImage = Nothing
        Me.btnLoginAttempt.OnPressedColor = System.Drawing.Color.Black
        Me.btnLoginAttempt.Radius = 8
        Me.btnLoginAttempt.Size = New System.Drawing.Size(179, 51)
        Me.btnLoginAttempt.TabIndex = 127
        Me.btnLoginAttempt.Text = "Login Attempts"
        Me.btnLoginAttempt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'btnManage
        '
        Me.btnManage.Animated = True
        Me.btnManage.AnimationHoverSpeed = 1.0!
        Me.btnManage.AnimationSpeed = 0.05!
        Me.btnManage.BackColor = System.Drawing.Color.Transparent
        Me.btnManage.BaseColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnManage.BorderColor = System.Drawing.Color.Black
        Me.btnManage.BorderSize = 2
        Me.btnManage.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnManage.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnManage.FocusedColor = System.Drawing.Color.Empty
        Me.btnManage.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnManage.ForeColor = System.Drawing.SystemColors.Window
        Me.btnManage.Image = Nothing
        Me.btnManage.ImageOffsetX = 10
        Me.btnManage.ImageSize = New System.Drawing.Size(40, 40)
        Me.btnManage.Location = New System.Drawing.Point(209, 337)
        Me.btnManage.Name = "btnManage"
        Me.btnManage.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnManage.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnManage.OnHoverForeColor = System.Drawing.Color.White
        Me.btnManage.OnHoverImage = Nothing
        Me.btnManage.OnPressedColor = System.Drawing.Color.Black
        Me.btnManage.Radius = 8
        Me.btnManage.Size = New System.Drawing.Size(179, 51)
        Me.btnManage.TabIndex = 126
        Me.btnManage.Text = "Manage Account"
        Me.btnManage.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'OnlineModePanel
        '
        Me.OnlineModePanel.Controls.Add(Me.lblOnlineMode)
        Me.OnlineModePanel.Controls.Add(Me.GunaWinSwitch1)
        Me.OnlineModePanel.Location = New System.Drawing.Point(29, 120)
        Me.OnlineModePanel.Name = "OnlineModePanel"
        Me.OnlineModePanel.Size = New System.Drawing.Size(170, 37)
        Me.OnlineModePanel.TabIndex = 131
        '
        'lblOnlineMode
        '
        Me.lblOnlineMode.AutoSize = True
        Me.lblOnlineMode.BackColor = System.Drawing.Color.Transparent
        Me.lblOnlineMode.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblOnlineMode.ForeColor = System.Drawing.Color.White
        Me.lblOnlineMode.Location = New System.Drawing.Point(59, 7)
        Me.lblOnlineMode.Name = "lblOnlineMode"
        Me.lblOnlineMode.Size = New System.Drawing.Size(109, 21)
        Me.lblOnlineMode.TabIndex = 29
        Me.lblOnlineMode.Text = "Online Mode"
        '
        'GunaWinSwitch1
        '
        Me.GunaWinSwitch1.BaseColor = System.Drawing.SystemColors.Control
        Me.GunaWinSwitch1.CheckedOffColor = System.Drawing.Color.DarkGray
        Me.GunaWinSwitch1.CheckedOnColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.GunaWinSwitch1.FillColor = System.Drawing.Color.White
        Me.GunaWinSwitch1.Location = New System.Drawing.Point(8, 7)
        Me.GunaWinSwitch1.Name = "GunaWinSwitch1"
        Me.GunaWinSwitch1.Size = New System.Drawing.Size(40, 22)
        Me.GunaWinSwitch1.TabIndex = 12
        '
        'lblOnlineDesc
        '
        Me.lblOnlineDesc.AutoSize = True
        Me.lblOnlineDesc.BackColor = System.Drawing.Color.Transparent
        Me.lblOnlineDesc.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblOnlineDesc.ForeColor = System.Drawing.Color.White
        Me.lblOnlineDesc.Location = New System.Drawing.Point(26, 160)
        Me.lblOnlineDesc.Name = "lblOnlineDesc"
        Me.lblOnlineDesc.Size = New System.Drawing.Size(256, 102)
        Me.lblOnlineDesc.TabIndex = 130
        Me.lblOnlineDesc.Text = resources.GetString("lblOnlineDesc.Text")
        '
        'GunaSeparator2
        '
        Me.GunaSeparator2.LineColor = System.Drawing.Color.Maroon
        Me.GunaSeparator2.Location = New System.Drawing.Point(19, 98)
        Me.GunaSeparator2.Name = "GunaSeparator2"
        Me.GunaSeparator2.Size = New System.Drawing.Size(371, 10)
        Me.GunaSeparator2.TabIndex = 150
        Me.GunaSeparator2.Thickness = 3
        '
        'GunaSeparator1
        '
        Me.GunaSeparator1.LineColor = System.Drawing.Color.Maroon
        Me.GunaSeparator1.Location = New System.Drawing.Point(20, 279)
        Me.GunaSeparator1.Name = "GunaSeparator1"
        Me.GunaSeparator1.Size = New System.Drawing.Size(371, 10)
        Me.GunaSeparator1.TabIndex = 151
        Me.GunaSeparator1.Thickness = 3
        '
        'panelAdmin
        '
        Me.panelAdmin.BorderColor = System.Drawing.Color.White
        Me.panelAdmin.BorderRadius = 20
        Me.panelAdmin.BorderThickness = 10
        Me.panelAdmin.Controls.Add(Me.lblHide)
        Me.panelAdmin.FillColor = System.Drawing.Color.DimGray
        Me.panelAdmin.Location = New System.Drawing.Point(406, 52)
        Me.panelAdmin.Name = "panelAdmin"
        Me.panelAdmin.ShadowDecoration.Parent = Me.panelAdmin
        Me.panelAdmin.Size = New System.Drawing.Size(582, 549)
        Me.panelAdmin.TabIndex = 152
        '
        'lblHide
        '
        Me.lblHide.AutoSize = True
        Me.lblHide.BackColor = System.Drawing.Color.Transparent
        Me.lblHide.Font = New System.Drawing.Font("Arial", 16.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle))
        Me.lblHide.ForeColor = System.Drawing.Color.White
        Me.lblHide.Location = New System.Drawing.Point(96, 256)
        Me.lblHide.Name = "lblHide"
        Me.lblHide.Size = New System.Drawing.Size(411, 25)
        Me.lblHide.TabIndex = 153
        Me.lblHide.Text = "Select your control tab to appear here."
        '
        'btnNormal
        '
        Me.btnNormal.Animated = True
        Me.btnNormal.AnimationHoverSpeed = 1.0!
        Me.btnNormal.AnimationSpeed = 0.05!
        Me.btnNormal.BackColor = System.Drawing.Color.Transparent
        Me.btnNormal.BaseColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnNormal.BorderColor = System.Drawing.Color.Black
        Me.btnNormal.BorderSize = 2
        Me.btnNormal.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNormal.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnNormal.FocusedColor = System.Drawing.Color.Empty
        Me.btnNormal.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNormal.ForeColor = System.Drawing.SystemColors.Window
        Me.btnNormal.Image = Nothing
        Me.btnNormal.ImageOffsetX = 10
        Me.btnNormal.ImageSize = New System.Drawing.Size(40, 40)
        Me.btnNormal.Location = New System.Drawing.Point(26, 550)
        Me.btnNormal.Name = "btnNormal"
        Me.btnNormal.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnNormal.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnNormal.OnHoverForeColor = System.Drawing.Color.White
        Me.btnNormal.OnHoverImage = Nothing
        Me.btnNormal.OnPressedColor = System.Drawing.Color.Black
        Me.btnNormal.Radius = 8
        Me.btnNormal.Size = New System.Drawing.Size(360, 51)
        Me.btnNormal.TabIndex = 153
        Me.btnNormal.Text = "Switch to Account Settings"
        Me.btnNormal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'GunaSeparator3
        '
        Me.GunaSeparator3.LineColor = System.Drawing.Color.Maroon
        Me.GunaSeparator3.Location = New System.Drawing.Point(20, 465)
        Me.GunaSeparator3.Name = "GunaSeparator3"
        Me.GunaSeparator3.Size = New System.Drawing.Size(371, 10)
        Me.GunaSeparator3.TabIndex = 154
        Me.GunaSeparator3.Thickness = 3
        '
        'btnBackup
        '
        Me.btnBackup.Animated = True
        Me.btnBackup.AnimationHoverSpeed = 1.0!
        Me.btnBackup.AnimationSpeed = 0.05!
        Me.btnBackup.BackColor = System.Drawing.Color.Transparent
        Me.btnBackup.BaseColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnBackup.BorderColor = System.Drawing.Color.Black
        Me.btnBackup.BorderSize = 2
        Me.btnBackup.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBackup.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnBackup.FocusedColor = System.Drawing.Color.Empty
        Me.btnBackup.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBackup.ForeColor = System.Drawing.SystemColors.Window
        Me.btnBackup.Image = Nothing
        Me.btnBackup.ImageOffsetX = 10
        Me.btnBackup.ImageSize = New System.Drawing.Size(40, 40)
        Me.btnBackup.Location = New System.Drawing.Point(209, 394)
        Me.btnBackup.Name = "btnBackup"
        Me.btnBackup.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnBackup.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnBackup.OnHoverForeColor = System.Drawing.Color.White
        Me.btnBackup.OnHoverImage = Nothing
        Me.btnBackup.OnPressedColor = System.Drawing.Color.Black
        Me.btnBackup.Radius = 8
        Me.btnBackup.Size = New System.Drawing.Size(179, 51)
        Me.btnBackup.TabIndex = 155
        Me.btnBackup.Text = "Backup Database"
        Me.btnBackup.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'picSettings
        '
        Me.picSettings.BackColor = System.Drawing.Color.Transparent
        Me.picSettings.BaseColor = System.Drawing.Color.White
        Me.picSettings.Image = Global.WindowsApplication1.My.Resources.Resources.settings_icon
        Me.picSettings.Location = New System.Drawing.Point(9, 5)
        Me.picSettings.Name = "picSettings"
        Me.picSettings.Size = New System.Drawing.Size(27, 33)
        Me.picSettings.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picSettings.TabIndex = 32
        Me.picSettings.TabStop = False
        Me.picSettings.UseTransfarantBackground = True
        '
        'SettingsAdmin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(996, 613)
        Me.Controls.Add(Me.btnBackup)
        Me.Controls.Add(Me.GunaSeparator3)
        Me.Controls.Add(Me.btnNormal)
        Me.Controls.Add(Me.panelAdmin)
        Me.Controls.Add(Me.GunaSeparator1)
        Me.Controls.Add(Me.GunaSeparator2)
        Me.Controls.Add(Me.OnlineModePanel)
        Me.Controls.Add(Me.lblOnlineDesc)
        Me.Controls.Add(Me.GunaLabel2)
        Me.Controls.Add(Me.btnActionLogs)
        Me.Controls.Add(Me.btnLoginAttempt)
        Me.Controls.Add(Me.btnManage)
        Me.Controls.Add(Me.GunaLabel1)
        Me.Controls.Add(Me.windowControl)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "SettingsAdmin"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SettingsAdmin"
        Me.windowControl.ResumeLayout(False)
        Me.windowControl.PerformLayout()
        Me.OnlineModePanel.ResumeLayout(False)
        Me.OnlineModePanel.PerformLayout()
        Me.panelAdmin.ResumeLayout(False)
        Me.panelAdmin.PerformLayout()
        CType(Me.picSettings, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents windowControl As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblTopBarIndicator As Guna.UI.WinForms.GunaLabel
    Friend WithEvents picSettings As Guna.UI.WinForms.GunaPictureBox
    Friend WithEvents Guna2ControlBox3 As Guna.UI2.WinForms.Guna2ControlBox
    Friend WithEvents Guna2ControlBox2 As Guna.UI2.WinForms.Guna2ControlBox
    Friend WithEvents Guna2ControlBox1 As Guna.UI2.WinForms.Guna2ControlBox
    Friend WithEvents GunaLabel1 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents GunaLabel2 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents btnActionLogs As Guna.UI.WinForms.GunaButton
    Friend WithEvents btnLoginAttempt As Guna.UI.WinForms.GunaButton
    Friend WithEvents btnManage As Guna.UI.WinForms.GunaButton
    Friend WithEvents OnlineModePanel As Guna.UI.WinForms.GunaPanel
    Friend WithEvents lblOnlineMode As System.Windows.Forms.Label
    Friend WithEvents GunaWinSwitch1 As Guna.UI.WinForms.GunaWinSwitch
    Friend WithEvents lblOnlineDesc As System.Windows.Forms.Label
    Friend WithEvents GunaSeparator2 As Guna.UI.WinForms.GunaSeparator
    Friend WithEvents GunaSeparator1 As Guna.UI.WinForms.GunaSeparator
    Friend WithEvents panelAdmin As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblHide As Guna.UI.WinForms.GunaLabel
    Friend WithEvents btnNormal As Guna.UI.WinForms.GunaButton
    Friend WithEvents GunaSeparator3 As Guna.UI.WinForms.GunaSeparator
    Friend WithEvents btnBackup As Guna.UI.WinForms.GunaButton
End Class
