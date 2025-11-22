<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class NewRentalVehicle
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
        Me.MainPanel = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.gunagroupbox = New Guna.UI2.WinForms.Guna2GroupBox()
        Me.GunaButton1 = New Guna.UI.WinForms.GunaButton()
        Me.Guna2GroupBox2 = New Guna.UI2.WinForms.Guna2GroupBox()
        Me.Guna2Separator2 = New Guna.UI2.WinForms.Guna2Separator()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.btnView = New Guna.UI.WinForms.GunaButton()
        Me.lblUpdated = New System.Windows.Forms.Label()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.Guna2Separator1 = New Guna.UI2.WinForms.Guna2Separator()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Guna2GroupBox1 = New Guna.UI2.WinForms.Guna2GroupBox()
        Me.cmbDriverType = New Guna.UI.WinForms.GunaComboBox()
        Me.lblVehicleType = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.lblTransmission = New System.Windows.Forms.Label()
        Me.lblYear = New System.Windows.Forms.Label()
        Me.lblRate = New System.Windows.Forms.Label()
        Me.lblModel = New System.Windows.Forms.Label()
        Me.lblFuel = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.lblPlate = New System.Windows.Forms.Label()
        Me.Guna2Panel1 = New Guna.UI2.WinForms.Guna2Panel()
        Me.txtVehicleId = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnToggle = New Guna.UI.WinForms.GunaButton()
        Me.ImgQR = New Guna.UI2.WinForms.Guna2PictureBox()
        Me.MainPanel.SuspendLayout()
        Me.gunagroupbox.SuspendLayout()
        Me.Guna2GroupBox2.SuspendLayout()
        Me.Guna2GroupBox1.SuspendLayout()
        Me.Guna2Panel1.SuspendLayout()
        CType(Me.ImgQR, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'MainPanel
        '
        Me.MainPanel.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.MainPanel.BorderColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.MainPanel.Controls.Add(Me.gunagroupbox)
        Me.MainPanel.FillColor = System.Drawing.Color.FromArgb(CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.MainPanel.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.MainPanel.Location = New System.Drawing.Point(0, 0)
        Me.MainPanel.Name = "MainPanel"
        Me.MainPanel.ShadowDecoration.Parent = Me.MainPanel
        Me.MainPanel.Size = New System.Drawing.Size(1086, 854)
        Me.MainPanel.TabIndex = 4
        '
        'gunagroupbox
        '
        Me.gunagroupbox.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gunagroupbox.BackColor = System.Drawing.Color.Transparent
        Me.gunagroupbox.BorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.gunagroupbox.BorderRadius = 20
        Me.gunagroupbox.BorderThickness = 4
        Me.gunagroupbox.Controls.Add(Me.GunaButton1)
        Me.gunagroupbox.Controls.Add(Me.Guna2GroupBox2)
        Me.gunagroupbox.Controls.Add(Me.Guna2GroupBox1)
        Me.gunagroupbox.Controls.Add(Me.Guna2Panel1)
        Me.gunagroupbox.Controls.Add(Me.txtVehicleId)
        Me.gunagroupbox.Controls.Add(Me.btnToggle)
        Me.gunagroupbox.CustomBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.gunagroupbox.FillColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.gunagroupbox.Font = New System.Drawing.Font("Arial", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gunagroupbox.ForeColor = System.Drawing.Color.White
        Me.gunagroupbox.Location = New System.Drawing.Point(30, 10)
        Me.gunagroupbox.Name = "gunagroupbox"
        Me.gunagroupbox.ShadowDecoration.Parent = Me.gunagroupbox
        Me.gunagroupbox.Size = New System.Drawing.Size(1030, 365)
        Me.gunagroupbox.TabIndex = 35
        Me.gunagroupbox.Text = "Vehicle Information"
        '
        'GunaButton1
        '
        Me.GunaButton1.Animated = True
        Me.GunaButton1.AnimationHoverSpeed = 1.0!
        Me.GunaButton1.AnimationSpeed = 0.05!
        Me.GunaButton1.BackColor = System.Drawing.Color.Transparent
        Me.GunaButton1.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.GunaButton1.BorderColor = System.Drawing.Color.Black
        Me.GunaButton1.BorderSize = 2
        Me.GunaButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.GunaButton1.DialogResult = System.Windows.Forms.DialogResult.None
        Me.GunaButton1.FocusedColor = System.Drawing.Color.Empty
        Me.GunaButton1.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaButton1.ForeColor = System.Drawing.Color.White
        Me.GunaButton1.Image = Nothing
        Me.GunaButton1.ImageOffsetX = 40
        Me.GunaButton1.ImageSize = New System.Drawing.Size(25, 25)
        Me.GunaButton1.Location = New System.Drawing.Point(13, 285)
        Me.GunaButton1.Name = "GunaButton1"
        Me.GunaButton1.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.GunaButton1.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.GunaButton1.OnHoverForeColor = System.Drawing.Color.White
        Me.GunaButton1.OnHoverImage = Nothing
        Me.GunaButton1.OnPressedColor = System.Drawing.Color.Black
        Me.GunaButton1.Radius = 8
        Me.GunaButton1.Size = New System.Drawing.Size(227, 39)
        Me.GunaButton1.TabIndex = 117
        Me.GunaButton1.Text = "Find Vehicle"
        Me.GunaButton1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.GunaButton1.TextOffsetX = 30
        '
        'Guna2GroupBox2
        '
        Me.Guna2GroupBox2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2GroupBox2.BorderRadius = 20
        Me.Guna2GroupBox2.Controls.Add(Me.Guna2Separator2)
        Me.Guna2GroupBox2.Controls.Add(Me.Label20)
        Me.Guna2GroupBox2.Controls.Add(Me.btnView)
        Me.Guna2GroupBox2.Controls.Add(Me.lblUpdated)
        Me.Guna2GroupBox2.Controls.Add(Me.lblStatus)
        Me.Guna2GroupBox2.Controls.Add(Me.Guna2Separator1)
        Me.Guna2GroupBox2.Controls.Add(Me.Label4)
        Me.Guna2GroupBox2.Controls.Add(Me.Label3)
        Me.Guna2GroupBox2.Controls.Add(Me.Label2)
        Me.Guna2GroupBox2.CustomBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2GroupBox2.FillColor = System.Drawing.Color.FromArgb(CType(CType(228, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.Guna2GroupBox2.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2GroupBox2.ForeColor = System.Drawing.Color.White
        Me.Guna2GroupBox2.Location = New System.Drawing.Point(642, 51)
        Me.Guna2GroupBox2.Name = "Guna2GroupBox2"
        Me.Guna2GroupBox2.ShadowDecoration.Parent = Me.Guna2GroupBox2
        Me.Guna2GroupBox2.Size = New System.Drawing.Size(367, 298)
        Me.Guna2GroupBox2.TabIndex = 116
        Me.Guna2GroupBox2.Text = "NON-DISPLAYABLE"
        '
        'Guna2Separator2
        '
        Me.Guna2Separator2.FillColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2Separator2.FillThickness = 3
        Me.Guna2Separator2.Location = New System.Drawing.Point(18, 240)
        Me.Guna2Separator2.Name = "Guna2Separator2"
        Me.Guna2Separator2.Size = New System.Drawing.Size(334, 10)
        Me.Guna2Separator2.TabIndex = 119
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.BackColor = System.Drawing.Color.Transparent
        Me.Label20.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Label20.Location = New System.Drawing.Point(91, 219)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(206, 18)
        Me.Label20.TabIndex = 118
        Me.Label20.Text = "VERIFICATION CHECK"
        '
        'btnView
        '
        Me.btnView.Animated = True
        Me.btnView.AnimationHoverSpeed = 1.0!
        Me.btnView.AnimationSpeed = 0.05!
        Me.btnView.BackColor = System.Drawing.Color.Transparent
        Me.btnView.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnView.BorderColor = System.Drawing.Color.Black
        Me.btnView.BorderSize = 2
        Me.btnView.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnView.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnView.Enabled = False
        Me.btnView.FocusedColor = System.Drawing.Color.Empty
        Me.btnView.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnView.ForeColor = System.Drawing.Color.White
        Me.btnView.Image = Nothing
        Me.btnView.ImageOffsetX = 40
        Me.btnView.ImageSize = New System.Drawing.Size(25, 25)
        Me.btnView.Location = New System.Drawing.Point(131, 259)
        Me.btnView.Name = "btnView"
        Me.btnView.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnView.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnView.OnHoverForeColor = System.Drawing.Color.White
        Me.btnView.OnHoverImage = Nothing
        Me.btnView.OnPressedColor = System.Drawing.Color.Black
        Me.btnView.Radius = 8
        Me.btnView.Size = New System.Drawing.Size(129, 39)
        Me.btnView.TabIndex = 112
        Me.btnView.Text = "View Vehicle"
        Me.btnView.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnView.TextOffsetX = 30
        '
        'lblUpdated
        '
        Me.lblUpdated.AutoSize = True
        Me.lblUpdated.BackColor = System.Drawing.Color.Transparent
        Me.lblUpdated.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUpdated.ForeColor = System.Drawing.Color.FromArgb(CType(CType(78, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.lblUpdated.Location = New System.Drawing.Point(34, 176)
        Me.lblUpdated.Name = "lblUpdated"
        Me.lblUpdated.Size = New System.Drawing.Size(159, 18)
        Me.lblUpdated.TabIndex = 109
        Me.lblUpdated.Text = "<FULL NUMBER>"
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.BackColor = System.Drawing.Color.Transparent
        Me.lblStatus.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(78, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.lblStatus.Location = New System.Drawing.Point(79, 51)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(159, 18)
        Me.lblStatus.TabIndex = 109
        Me.lblStatus.Text = "<FULL NUMBER>"
        '
        'Guna2Separator1
        '
        Me.Guna2Separator1.FillColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2Separator1.FillThickness = 3
        Me.Guna2Separator1.Location = New System.Drawing.Point(18, 99)
        Me.Guna2Separator1.Name = "Guna2Separator1"
        Me.Guna2Separator1.Size = New System.Drawing.Size(334, 10)
        Me.Guna2Separator1.TabIndex = 115
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(110, 78)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(150, 18)
        Me.Label4.TabIndex = 112
        Me.Label4.Text = "ACCOUNT DATA"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(3, 149)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(136, 18)
        Me.Label3.TabIndex = 111
        Me.Label3.Text = "Date Updated:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(3, 51)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(70, 18)
        Me.Label2.TabIndex = 110
        Me.Label2.Text = "Status:"
        '
        'Guna2GroupBox1
        '
        Me.Guna2GroupBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2GroupBox1.BorderRadius = 20
        Me.Guna2GroupBox1.Controls.Add(Me.cmbDriverType)
        Me.Guna2GroupBox1.Controls.Add(Me.lblVehicleType)
        Me.Guna2GroupBox1.Controls.Add(Me.Label5)
        Me.Guna2GroupBox1.Controls.Add(Me.lblTransmission)
        Me.Guna2GroupBox1.Controls.Add(Me.lblYear)
        Me.Guna2GroupBox1.Controls.Add(Me.lblRate)
        Me.Guna2GroupBox1.Controls.Add(Me.lblModel)
        Me.Guna2GroupBox1.Controls.Add(Me.lblFuel)
        Me.Guna2GroupBox1.Controls.Add(Me.Label6)
        Me.Guna2GroupBox1.Controls.Add(Me.Label7)
        Me.Guna2GroupBox1.Controls.Add(Me.Label13)
        Me.Guna2GroupBox1.Controls.Add(Me.Label10)
        Me.Guna2GroupBox1.Controls.Add(Me.Label15)
        Me.Guna2GroupBox1.Controls.Add(Me.Label11)
        Me.Guna2GroupBox1.Controls.Add(Me.Label9)
        Me.Guna2GroupBox1.Controls.Add(Me.lblPlate)
        Me.Guna2GroupBox1.CustomBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2GroupBox1.FillColor = System.Drawing.Color.FromArgb(CType(CType(228, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.Guna2GroupBox1.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2GroupBox1.ForeColor = System.Drawing.Color.White
        Me.Guna2GroupBox1.Location = New System.Drawing.Point(259, 51)
        Me.Guna2GroupBox1.Name = "Guna2GroupBox1"
        Me.Guna2GroupBox1.ShadowDecoration.Parent = Me.Guna2GroupBox1
        Me.Guna2GroupBox1.Size = New System.Drawing.Size(367, 298)
        Me.Guna2GroupBox1.TabIndex = 115
        Me.Guna2GroupBox1.Text = "DISPLAYABLE"
        '
        'cmbDriverType
        '
        Me.cmbDriverType.BackColor = System.Drawing.Color.Transparent
        Me.cmbDriverType.BaseColor = System.Drawing.Color.White
        Me.cmbDriverType.BorderColor = System.Drawing.Color.Silver
        Me.cmbDriverType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cmbDriverType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbDriverType.FocusedColor = System.Drawing.Color.Empty
        Me.cmbDriverType.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbDriverType.ForeColor = System.Drawing.Color.Black
        Me.cmbDriverType.FormattingEnabled = True
        Me.cmbDriverType.Items.AddRange(New Object() {"Self-Drive", "With Driver / Chauffeur-Driven"})
        Me.cmbDriverType.Location = New System.Drawing.Point(131, 247)
        Me.cmbDriverType.Name = "cmbDriverType"
        Me.cmbDriverType.OnHoverItemBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.cmbDriverType.OnHoverItemForeColor = System.Drawing.Color.White
        Me.cmbDriverType.Size = New System.Drawing.Size(170, 26)
        Me.cmbDriverType.TabIndex = 119
        '
        'lblVehicleType
        '
        Me.lblVehicleType.AutoSize = True
        Me.lblVehicleType.BackColor = System.Drawing.Color.Transparent
        Me.lblVehicleType.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblVehicleType.ForeColor = System.Drawing.Color.FromArgb(CType(CType(78, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.lblVehicleType.Location = New System.Drawing.Point(128, 219)
        Me.lblVehicleType.Name = "lblVehicleType"
        Me.lblVehicleType.Size = New System.Drawing.Size(163, 18)
        Me.lblVehicleType.TabIndex = 118
        Me.lblVehicleType.Text = "<VEHICLE TYPE>"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Label5.Location = New System.Drawing.Point(5, 221)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(112, 17)
        Me.Label5.TabIndex = 117
        Me.Label5.Text = "Vehicle Type:"
        '
        'lblTransmission
        '
        Me.lblTransmission.AutoSize = True
        Me.lblTransmission.BackColor = System.Drawing.Color.Transparent
        Me.lblTransmission.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTransmission.ForeColor = System.Drawing.Color.FromArgb(CType(CType(78, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.lblTransmission.Location = New System.Drawing.Point(128, 159)
        Me.lblTransmission.Name = "lblTransmission"
        Me.lblTransmission.Size = New System.Drawing.Size(175, 18)
        Me.lblTransmission.TabIndex = 108
        Me.lblTransmission.Text = "<TRANSMISSION>"
        '
        'lblYear
        '
        Me.lblYear.AutoSize = True
        Me.lblYear.BackColor = System.Drawing.Color.Transparent
        Me.lblYear.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblYear.ForeColor = System.Drawing.Color.FromArgb(CType(CType(78, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.lblYear.Location = New System.Drawing.Point(128, 131)
        Me.lblYear.Name = "lblYear"
        Me.lblYear.Size = New System.Drawing.Size(82, 18)
        Me.lblYear.TabIndex = 107
        Me.lblYear.Text = "<YEAR>"
        '
        'lblRate
        '
        Me.lblRate.AutoSize = True
        Me.lblRate.BackColor = System.Drawing.Color.Transparent
        Me.lblRate.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(78, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.lblRate.Location = New System.Drawing.Point(128, 105)
        Me.lblRate.Name = "lblRate"
        Me.lblRate.Size = New System.Drawing.Size(165, 18)
        Me.lblRate.TabIndex = 106
        Me.lblRate.Text = "<RATE PER DAY>"
        '
        'lblModel
        '
        Me.lblModel.AutoSize = True
        Me.lblModel.BackColor = System.Drawing.Color.Transparent
        Me.lblModel.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblModel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(78, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.lblModel.Location = New System.Drawing.Point(128, 78)
        Me.lblModel.Name = "lblModel"
        Me.lblModel.Size = New System.Drawing.Size(97, 18)
        Me.lblModel.TabIndex = 105
        Me.lblModel.Text = "<MODEL>"
        '
        'lblFuel
        '
        Me.lblFuel.AutoSize = True
        Me.lblFuel.BackColor = System.Drawing.Color.Transparent
        Me.lblFuel.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFuel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(78, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.lblFuel.Location = New System.Drawing.Point(128, 189)
        Me.lblFuel.Name = "lblFuel"
        Me.lblFuel.Size = New System.Drawing.Size(130, 18)
        Me.lblFuel.TabIndex = 116
        Me.lblFuel.Text = "<FUEL TYPE>"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Label6.Location = New System.Drawing.Point(23, 51)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(94, 18)
        Me.Label6.TabIndex = 90
        Me.Label6.Text = "Plate No.:"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.Color.Transparent
        Me.Label7.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Label7.Location = New System.Drawing.Point(3, 103)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(114, 17)
        Me.Label7.TabIndex = 91
        Me.Label7.Text = "Rate per Day:"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.BackColor = System.Drawing.Color.Transparent
        Me.Label13.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Label13.Location = New System.Drawing.Point(61, 131)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(56, 18)
        Me.Label13.TabIndex = 94
        Me.Label13.Text = "Year:"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.BackColor = System.Drawing.Color.Transparent
        Me.Label10.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Label10.Location = New System.Drawing.Point(18, 189)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(99, 18)
        Me.Label10.TabIndex = 114
        Me.Label10.Text = "Fuel Type:"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.BackColor = System.Drawing.Color.Transparent
        Me.Label15.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Label15.Location = New System.Drawing.Point(51, 78)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(66, 18)
        Me.Label15.TabIndex = 93
        Me.Label15.Text = "Model:"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.BackColor = System.Drawing.Color.Transparent
        Me.Label11.Font = New System.Drawing.Font("Verdana", 10.5!, System.Drawing.FontStyle.Bold)
        Me.Label11.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Label11.Location = New System.Drawing.Point(1, 159)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(116, 17)
        Me.Label11.TabIndex = 95
        Me.Label11.Text = "Transmission:"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.Color.Transparent
        Me.Label9.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Label9.Location = New System.Drawing.Point(0, 249)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(117, 18)
        Me.Label9.TabIndex = 92
        Me.Label9.Text = "Driver Type:"
        '
        'lblPlate
        '
        Me.lblPlate.AutoSize = True
        Me.lblPlate.BackColor = System.Drawing.Color.Transparent
        Me.lblPlate.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPlate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(78, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.lblPlate.Location = New System.Drawing.Point(128, 51)
        Me.lblPlate.Name = "lblPlate"
        Me.lblPlate.Size = New System.Drawing.Size(173, 18)
        Me.lblPlate.TabIndex = 103
        Me.lblPlate.Text = "<PLATE NUMBER>"
        '
        'Guna2Panel1
        '
        Me.Guna2Panel1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2Panel1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2Panel1.BorderRadius = 20
        Me.Guna2Panel1.Controls.Add(Me.ImgQR)
        Me.Guna2Panel1.FillColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2Panel1.Location = New System.Drawing.Point(13, 51)
        Me.Guna2Panel1.Name = "Guna2Panel1"
        Me.Guna2Panel1.ShadowDecoration.Parent = Me.Guna2Panel1
        Me.Guna2Panel1.Size = New System.Drawing.Size(227, 227)
        Me.Guna2Panel1.TabIndex = 114
        Me.Guna2Panel1.UseTransparentBackground = True
        '
        'txtVehicleId
        '
        Me.txtVehicleId.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtVehicleId.DefaultText = ""
        Me.txtVehicleId.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtVehicleId.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtVehicleId.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtVehicleId.DisabledState.Parent = Me.txtVehicleId
        Me.txtVehicleId.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtVehicleId.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtVehicleId.FocusedState.Parent = Me.txtVehicleId
        Me.txtVehicleId.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtVehicleId.ForeColor = System.Drawing.Color.Black
        Me.txtVehicleId.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtVehicleId.HoverState.Parent = Me.txtVehicleId
        Me.txtVehicleId.Location = New System.Drawing.Point(13, 329)
        Me.txtVehicleId.Margin = New System.Windows.Forms.Padding(11849, 3786, 11849, 3786)
        Me.txtVehicleId.Name = "txtVehicleId"
        Me.txtVehicleId.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtVehicleId.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.txtVehicleId.PlaceholderText = "Click me then scan QR Code"
        Me.txtVehicleId.SelectedText = ""
        Me.txtVehicleId.ShadowDecoration.Parent = Me.txtVehicleId
        Me.txtVehicleId.Size = New System.Drawing.Size(227, 30)
        Me.txtVehicleId.TabIndex = 113
        '
        'btnToggle
        '
        Me.btnToggle.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnToggle.Animated = True
        Me.btnToggle.AnimationHoverSpeed = 1.0!
        Me.btnToggle.AnimationSpeed = 0.05!
        Me.btnToggle.BackColor = System.Drawing.Color.Transparent
        Me.btnToggle.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnToggle.BorderColor = System.Drawing.Color.Black
        Me.btnToggle.BorderSize = 2
        Me.btnToggle.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnToggle.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnToggle.FocusedColor = System.Drawing.Color.Empty
        Me.btnToggle.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnToggle.ForeColor = System.Drawing.Color.White
        Me.btnToggle.Image = Nothing
        Me.btnToggle.ImageOffsetX = 40
        Me.btnToggle.ImageSize = New System.Drawing.Size(25, 25)
        Me.btnToggle.Location = New System.Drawing.Point(820, 0)
        Me.btnToggle.Name = "btnToggle"
        Me.btnToggle.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnToggle.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnToggle.OnHoverForeColor = System.Drawing.Color.White
        Me.btnToggle.OnHoverImage = Nothing
        Me.btnToggle.OnPressedColor = System.Drawing.Color.Black
        Me.btnToggle.Radius = 8
        Me.btnToggle.Size = New System.Drawing.Size(210, 39)
        Me.btnToggle.TabIndex = 78
        Me.btnToggle.Text = "View Customer >>>"
        Me.btnToggle.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnToggle.TextOffsetX = 30
        '
        'ImgQR
        '
        Me.ImgQR.BorderRadius = 15
        Me.ImgQR.Image = Global.WindowsApplication1.My.Resources.Resources.no_image
        Me.ImgQR.Location = New System.Drawing.Point(12, 11)
        Me.ImgQR.Name = "ImgQR"
        Me.ImgQR.ShadowDecoration.Parent = Me.ImgQR
        Me.ImgQR.Size = New System.Drawing.Size(204, 204)
        Me.ImgQR.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.ImgQR.TabIndex = 101
        Me.ImgQR.TabStop = False
        '
        'NewRentalVehicle
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ClientSize = New System.Drawing.Size(1086, 854)
        Me.Controls.Add(Me.MainPanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "NewRentalVehicle"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "NewRentalVehicle"
        Me.MainPanel.ResumeLayout(False)
        Me.gunagroupbox.ResumeLayout(False)
        Me.Guna2GroupBox2.ResumeLayout(False)
        Me.Guna2GroupBox2.PerformLayout()
        Me.Guna2GroupBox1.ResumeLayout(False)
        Me.Guna2GroupBox1.PerformLayout()
        Me.Guna2Panel1.ResumeLayout(False)
        CType(Me.ImgQR, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MainPanel As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents btnToggle As Guna.UI.WinForms.GunaButton
    Friend WithEvents gunagroupbox As Guna.UI2.WinForms.Guna2GroupBox
    Friend WithEvents Guna2GroupBox2 As Guna.UI2.WinForms.Guna2GroupBox
    Friend WithEvents Guna2Separator2 As Guna.UI2.WinForms.Guna2Separator
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents btnView As Guna.UI.WinForms.GunaButton
    Friend WithEvents lblUpdated As System.Windows.Forms.Label
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents Guna2Separator1 As Guna.UI2.WinForms.Guna2Separator
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Guna2GroupBox1 As Guna.UI2.WinForms.Guna2GroupBox
    Friend WithEvents lblTransmission As System.Windows.Forms.Label
    Friend WithEvents lblYear As System.Windows.Forms.Label
    Friend WithEvents lblRate As System.Windows.Forms.Label
    Friend WithEvents lblModel As System.Windows.Forms.Label
    Friend WithEvents lblFuel As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents lblPlate As System.Windows.Forms.Label
    Friend WithEvents Guna2Panel1 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents ImgQR As Guna.UI2.WinForms.Guna2PictureBox
    Friend WithEvents txtVehicleId As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblVehicleType As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents cmbDriverType As Guna.UI.WinForms.GunaComboBox
    Friend WithEvents GunaButton1 As Guna.UI.WinForms.GunaButton
End Class
