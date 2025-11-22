<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmCustomers2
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
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.windowControl = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblTopBarIndicator = New Guna.UI.WinForms.GunaLabel()
        Me.picSettings = New Guna.UI.WinForms.GunaPictureBox()
        Me.Guna2ControlBox3 = New Guna.UI2.WinForms.Guna2ControlBox()
        Me.Guna2ControlBox2 = New Guna.UI2.WinForms.Guna2ControlBox()
        Me.Guna2ControlBox1 = New Guna.UI2.WinForms.Guna2ControlBox()
        Me.MainPanel = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.picCustomerPicture = New Guna.UI2.WinForms.Guna2PictureBox()
        Me.btnShowID = New Guna.UI.WinForms.GunaButton()
        Me.Guna2PictureBox2 = New Guna.UI2.WinForms.Guna2PictureBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.btnShowRentedVehicle = New Guna.UI.WinForms.GunaButton()
        Me.GunaLinePanel2 = New Guna.UI.WinForms.GunaLinePanel()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.DashboardBtn = New Guna.UI.WinForms.GunaButton()
        Me.dgvCustomers = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.txtSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.GunaLinePanel1 = New Guna.UI.WinForms.GunaLinePanel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.windowControl.SuspendLayout()
        CType(Me.picSettings, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.MainPanel.SuspendLayout()
        CType(Me.picCustomerPicture, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Guna2PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvCustomers, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.windowControl.Dock = System.Windows.Forms.DockStyle.Top
        Me.windowControl.Location = New System.Drawing.Point(0, 0)
        Me.windowControl.Name = "windowControl"
        Me.windowControl.ShadowDecoration.Parent = Me.windowControl
        Me.windowControl.Size = New System.Drawing.Size(956, 43)
        Me.windowControl.TabIndex = 45
        '
        'lblTopBarIndicator
        '
        Me.lblTopBarIndicator.AutoSize = True
        Me.lblTopBarIndicator.BackColor = System.Drawing.Color.Transparent
        Me.lblTopBarIndicator.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTopBarIndicator.ForeColor = System.Drawing.Color.White
        Me.lblTopBarIndicator.Location = New System.Drawing.Point(43, 14)
        Me.lblTopBarIndicator.Name = "lblTopBarIndicator"
        Me.lblTopBarIndicator.Size = New System.Drawing.Size(290, 16)
        Me.lblTopBarIndicator.TabIndex = 63
        Me.lblTopBarIndicator.Text = "Bigbike && Car Rental > New Rental > Customers"
        '
        'picSettings
        '
        Me.picSettings.BackColor = System.Drawing.Color.Transparent
        Me.picSettings.BaseColor = System.Drawing.Color.White
        Me.picSettings.Image = Global.WindowsApplication1.My.Resources.Resources.customer2
        Me.picSettings.Location = New System.Drawing.Point(9, 5)
        Me.picSettings.Name = "picSettings"
        Me.picSettings.Size = New System.Drawing.Size(28, 33)
        Me.picSettings.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picSettings.TabIndex = 32
        Me.picSettings.TabStop = False
        Me.picSettings.UseTransfarantBackground = True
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
        Me.Guna2ControlBox3.Location = New System.Drawing.Point(821, 7)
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
        Me.Guna2ControlBox2.Location = New System.Drawing.Point(909, 7)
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
        Me.Guna2ControlBox1.Location = New System.Drawing.Point(865, 7)
        Me.Guna2ControlBox1.Name = "Guna2ControlBox1"
        Me.Guna2ControlBox1.ShadowDecoration.Parent = Me.Guna2ControlBox1
        Me.Guna2ControlBox1.Size = New System.Drawing.Size(38, 29)
        Me.Guna2ControlBox1.TabIndex = 11
        '
        'MainPanel
        '
        Me.MainPanel.BackColor = System.Drawing.Color.Transparent
        Me.MainPanel.BorderColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.MainPanel.Controls.Add(Me.picCustomerPicture)
        Me.MainPanel.Controls.Add(Me.btnShowID)
        Me.MainPanel.Controls.Add(Me.Guna2PictureBox2)
        Me.MainPanel.Controls.Add(Me.Label4)
        Me.MainPanel.Controls.Add(Me.btnShowRentedVehicle)
        Me.MainPanel.Controls.Add(Me.GunaLinePanel2)
        Me.MainPanel.Controls.Add(Me.Label2)
        Me.MainPanel.Controls.Add(Me.DashboardBtn)
        Me.MainPanel.Controls.Add(Me.dgvCustomers)
        Me.MainPanel.Controls.Add(Me.txtSearch)
        Me.MainPanel.Controls.Add(Me.GunaLinePanel1)
        Me.MainPanel.Controls.Add(Me.Label1)
        Me.MainPanel.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.MainPanel.FillColor = System.Drawing.Color.FromArgb(CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.MainPanel.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.MainPanel.Location = New System.Drawing.Point(0, 40)
        Me.MainPanel.Name = "MainPanel"
        Me.MainPanel.ShadowDecoration.Parent = Me.MainPanel
        Me.MainPanel.Size = New System.Drawing.Size(956, 562)
        Me.MainPanel.TabIndex = 46
        '
        'picCustomerPicture
        '
        Me.picCustomerPicture.Image = Global.WindowsApplication1.My.Resources.Resources.no_image
        Me.picCustomerPicture.Location = New System.Drawing.Point(816, 9)
        Me.picCustomerPicture.Name = "picCustomerPicture"
        Me.picCustomerPicture.ShadowDecoration.Parent = Me.picCustomerPicture
        Me.picCustomerPicture.Size = New System.Drawing.Size(125, 125)
        Me.picCustomerPicture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picCustomerPicture.TabIndex = 50
        Me.picCustomerPicture.TabStop = False
        '
        'btnShowID
        '
        Me.btnShowID.Animated = True
        Me.btnShowID.AnimationHoverSpeed = 1.0!
        Me.btnShowID.AnimationSpeed = 0.05!
        Me.btnShowID.BackColor = System.Drawing.Color.Transparent
        Me.btnShowID.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnShowID.BorderColor = System.Drawing.Color.Black
        Me.btnShowID.BorderSize = 2
        Me.btnShowID.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnShowID.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnShowID.FocusedColor = System.Drawing.Color.Empty
        Me.btnShowID.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnShowID.ForeColor = System.Drawing.Color.White
        Me.btnShowID.Image = Nothing
        Me.btnShowID.ImageOffsetX = 40
        Me.btnShowID.ImageSize = New System.Drawing.Size(25, 25)
        Me.btnShowID.Location = New System.Drawing.Point(596, 105)
        Me.btnShowID.Name = "btnShowID"
        Me.btnShowID.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnShowID.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnShowID.OnHoverForeColor = System.Drawing.Color.White
        Me.btnShowID.OnHoverImage = Nothing
        Me.btnShowID.OnPressedColor = System.Drawing.Color.Black
        Me.btnShowID.Radius = 8
        Me.btnShowID.Size = New System.Drawing.Size(162, 38)
        Me.btnShowID.TabIndex = 49
        Me.btnShowID.Text = "Show ID"
        Me.btnShowID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnShowID.TextOffsetX = 30
        '
        'Guna2PictureBox2
        '
        Me.Guna2PictureBox2.BackColor = System.Drawing.Color.Transparent
        Me.Guna2PictureBox2.Image = Global.WindowsApplication1.My.Resources.Resources.customer2
        Me.Guna2PictureBox2.Location = New System.Drawing.Point(32, 17)
        Me.Guna2PictureBox2.Name = "Guna2PictureBox2"
        Me.Guna2PictureBox2.ShadowDecoration.Parent = Me.Guna2PictureBox2
        Me.Guna2PictureBox2.Size = New System.Drawing.Size(63, 63)
        Me.Guna2PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.Guna2PictureBox2.TabIndex = 48
        Me.Guna2PictureBox2.TabStop = False
        '
        'Label4
        '
        Me.Label4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Arial", 16.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle))
        Me.Label4.ForeColor = System.Drawing.Color.Gold
        Me.Label4.Location = New System.Drawing.Point(612, 45)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(190, 25)
        Me.Label4.TabIndex = 47
        Me.Label4.Text = "Customer Photo:"
        '
        'btnShowRentedVehicle
        '
        Me.btnShowRentedVehicle.Animated = True
        Me.btnShowRentedVehicle.AnimationHoverSpeed = 1.0!
        Me.btnShowRentedVehicle.AnimationSpeed = 0.05!
        Me.btnShowRentedVehicle.BackColor = System.Drawing.Color.Transparent
        Me.btnShowRentedVehicle.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnShowRentedVehicle.BorderColor = System.Drawing.Color.Black
        Me.btnShowRentedVehicle.BorderSize = 2
        Me.btnShowRentedVehicle.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnShowRentedVehicle.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnShowRentedVehicle.FocusedColor = System.Drawing.Color.Empty
        Me.btnShowRentedVehicle.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnShowRentedVehicle.ForeColor = System.Drawing.Color.White
        Me.btnShowRentedVehicle.Image = Nothing
        Me.btnShowRentedVehicle.ImageOffsetX = 40
        Me.btnShowRentedVehicle.ImageSize = New System.Drawing.Size(25, 25)
        Me.btnShowRentedVehicle.Location = New System.Drawing.Point(596, 144)
        Me.btnShowRentedVehicle.Name = "btnShowRentedVehicle"
        Me.btnShowRentedVehicle.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnShowRentedVehicle.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnShowRentedVehicle.OnHoverForeColor = System.Drawing.Color.White
        Me.btnShowRentedVehicle.OnHoverImage = Nothing
        Me.btnShowRentedVehicle.OnPressedColor = System.Drawing.Color.Black
        Me.btnShowRentedVehicle.Radius = 8
        Me.btnShowRentedVehicle.Size = New System.Drawing.Size(162, 38)
        Me.btnShowRentedVehicle.TabIndex = 33
        Me.btnShowRentedVehicle.Text = "Show Rented Vehicle"
        Me.btnShowRentedVehicle.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnShowRentedVehicle.TextOffsetX = 30
        '
        'GunaLinePanel2
        '
        Me.GunaLinePanel2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GunaLinePanel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.GunaLinePanel2.LineColor = System.Drawing.Color.Black
        Me.GunaLinePanel2.LineStyle = System.Windows.Forms.BorderStyle.None
        Me.GunaLinePanel2.Location = New System.Drawing.Point(23, 541)
        Me.GunaLinePanel2.Name = "GunaLinePanel2"
        Me.GunaLinePanel2.Size = New System.Drawing.Size(918, 4)
        Me.GunaLinePanel2.TabIndex = 11
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Gold
        Me.Label2.Location = New System.Drawing.Point(29, 122)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(307, 16)
        Me.Label2.TabIndex = 32
        Me.Label2.Text = "Filtered By: Full Name, License No., or Contact No."
        '
        'DashboardBtn
        '
        Me.DashboardBtn.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DashboardBtn.Animated = True
        Me.DashboardBtn.AnimationHoverSpeed = 1.0!
        Me.DashboardBtn.AnimationSpeed = 0.05!
        Me.DashboardBtn.BackColor = System.Drawing.Color.Transparent
        Me.DashboardBtn.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.DashboardBtn.BorderColor = System.Drawing.Color.Black
        Me.DashboardBtn.BorderSize = 2
        Me.DashboardBtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.DashboardBtn.DialogResult = System.Windows.Forms.DialogResult.None
        Me.DashboardBtn.FocusedColor = System.Drawing.Color.Empty
        Me.DashboardBtn.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DashboardBtn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.DashboardBtn.Image = Nothing
        Me.DashboardBtn.ImageOffsetX = 40
        Me.DashboardBtn.ImageSize = New System.Drawing.Size(25, 25)
        Me.DashboardBtn.Location = New System.Drawing.Point(764, 144)
        Me.DashboardBtn.Name = "DashboardBtn"
        Me.DashboardBtn.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.DashboardBtn.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.DashboardBtn.OnHoverForeColor = System.Drawing.Color.White
        Me.DashboardBtn.OnHoverImage = Nothing
        Me.DashboardBtn.OnPressedColor = System.Drawing.Color.Black
        Me.DashboardBtn.Radius = 8
        Me.DashboardBtn.Size = New System.Drawing.Size(177, 39)
        Me.DashboardBtn.TabIndex = 31
        Me.DashboardBtn.Text = "+   Add Customer"
        Me.DashboardBtn.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.DashboardBtn.TextOffsetX = 30
        '
        'dgvCustomers
        '
        Me.dgvCustomers.AllowUserToAddRows = False
        Me.dgvCustomers.AllowUserToDeleteRows = False
        Me.dgvCustomers.AllowUserToResizeColumns = False
        Me.dgvCustomers.AllowUserToResizeRows = False
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.dgvCustomers.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle5
        Me.dgvCustomers.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvCustomers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvCustomers.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.dgvCustomers.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvCustomers.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvCustomers.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(16, Byte), Integer), CType(CType(18, Byte), Integer))
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvCustomers.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle6
        Me.dgvCustomers.ColumnHeadersHeight = 50
        Me.dgvCustomers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        DataGridViewCellStyle7.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(114, Byte), Integer), CType(CType(117, Byte), Integer), CType(CType(119, Byte), Integer))
        DataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.White
        DataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvCustomers.DefaultCellStyle = DataGridViewCellStyle7
        Me.dgvCustomers.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgvCustomers.EnableHeadersVisualStyles = False
        Me.dgvCustomers.GridColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(56, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.dgvCustomers.Location = New System.Drawing.Point(28, 188)
        Me.dgvCustomers.Name = "dgvCustomers"
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvCustomers.RowHeadersDefaultCellStyle = DataGridViewCellStyle8
        Me.dgvCustomers.RowHeadersVisible = False
        Me.dgvCustomers.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders
        Me.dgvCustomers.RowTemplate.Height = 50
        Me.dgvCustomers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvCustomers.Size = New System.Drawing.Size(913, 337)
        Me.dgvCustomers.TabIndex = 30
        Me.dgvCustomers.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Dark
        Me.dgvCustomers.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.dgvCustomers.ThemeStyle.AlternatingRowsStyle.Font = Nothing
        Me.dgvCustomers.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty
        Me.dgvCustomers.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty
        Me.dgvCustomers.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty
        Me.dgvCustomers.ThemeStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.dgvCustomers.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(56, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.dgvCustomers.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(16, Byte), Integer), CType(CType(18, Byte), Integer))
        Me.dgvCustomers.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        Me.dgvCustomers.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgvCustomers.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White
        Me.dgvCustomers.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvCustomers.ThemeStyle.HeaderStyle.Height = 50
        Me.dgvCustomers.ThemeStyle.ReadOnly = False
        Me.dgvCustomers.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.dgvCustomers.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvCustomers.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.dgvCustomers.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.White
        Me.dgvCustomers.ThemeStyle.RowsStyle.Height = 50
        Me.dgvCustomers.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(114, Byte), Integer), CType(CType(117, Byte), Integer), CType(CType(119, Byte), Integer))
        Me.dgvCustomers.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.White
        '
        'txtSearch
        '
        Me.txtSearch.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtSearch.BackColor = System.Drawing.Color.Transparent
        Me.txtSearch.BorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.txtSearch.BorderRadius = 8
        Me.txtSearch.BorderThickness = 3
        Me.txtSearch.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtSearch.DefaultText = ""
        Me.txtSearch.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtSearch.DisabledState.Parent = Me.txtSearch
        Me.txtSearch.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtSearch.FillColor = System.Drawing.Color.FromArgb(CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.txtSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtSearch.FocusedState.Parent = Me.txtSearch
        Me.txtSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtSearch.HoverState.Parent = Me.txtSearch
        Me.txtSearch.Location = New System.Drawing.Point(32, 144)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtSearch.PlaceholderText = "Search Customers"
        Me.txtSearch.SelectedText = ""
        Me.txtSearch.ShadowDecoration.Parent = Me.txtSearch
        Me.txtSearch.Size = New System.Drawing.Size(558, 39)
        Me.txtSearch.TabIndex = 29
        Me.txtSearch.TextOffset = New System.Drawing.Point(25, 0)
        '
        'GunaLinePanel1
        '
        Me.GunaLinePanel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GunaLinePanel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.GunaLinePanel1.LineColor = System.Drawing.Color.Black
        Me.GunaLinePanel1.LineStyle = System.Windows.Forms.BorderStyle.None
        Me.GunaLinePanel1.Location = New System.Drawing.Point(22, 95)
        Me.GunaLinePanel1.Name = "GunaLinePanel1"
        Me.GunaLinePanel1.Size = New System.Drawing.Size(780, 4)
        Me.GunaLinePanel1.TabIndex = 10
        '
        'Label1
        '
        Me.Label1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Arial", 28.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(101, 27)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(258, 43)
        Me.Label1.TabIndex = 9
        Me.Label1.Text = "CUSTOMERS"
        '
        'FrmCustomers2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(956, 602)
        Me.Controls.Add(Me.MainPanel)
        Me.Controls.Add(Me.windowControl)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FrmCustomers2"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmCustomers2"
        Me.windowControl.ResumeLayout(False)
        Me.windowControl.PerformLayout()
        CType(Me.picSettings, System.ComponentModel.ISupportInitialize).EndInit()
        Me.MainPanel.ResumeLayout(False)
        Me.MainPanel.PerformLayout()
        CType(Me.picCustomerPicture, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Guna2PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvCustomers, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents windowControl As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblTopBarIndicator As Guna.UI.WinForms.GunaLabel
    Friend WithEvents picSettings As Guna.UI.WinForms.GunaPictureBox
    Friend WithEvents Guna2ControlBox3 As Guna.UI2.WinForms.Guna2ControlBox
    Friend WithEvents Guna2ControlBox2 As Guna.UI2.WinForms.Guna2ControlBox
    Friend WithEvents Guna2ControlBox1 As Guna.UI2.WinForms.Guna2ControlBox
    Friend WithEvents MainPanel As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents Guna2PictureBox2 As Guna.UI2.WinForms.Guna2PictureBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents btnShowRentedVehicle As Guna.UI.WinForms.GunaButton
    Friend WithEvents GunaLinePanel2 As Guna.UI.WinForms.GunaLinePanel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents DashboardBtn As Guna.UI.WinForms.GunaButton
    Friend WithEvents dgvCustomers As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents txtSearch As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents GunaLinePanel1 As Guna.UI.WinForms.GunaLinePanel
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents btnShowID As Guna.UI.WinForms.GunaButton
    Friend WithEvents picCustomerPicture As Guna.UI2.WinForms.Guna2PictureBox
End Class
