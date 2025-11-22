<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class NewRentalCustomer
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
        Me.btnEditCustomers = New Guna.UI.WinForms.GunaButton()
        Me.Guna2GroupBox2 = New Guna.UI2.WinForms.Guna2GroupBox()
        Me.Guna2Separator2 = New Guna.UI2.WinForms.Guna2Separator()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.btnShowID = New Guna.UI.WinForms.GunaButton()
        Me.btnShowFace = New Guna.UI.WinForms.GunaButton()
        Me.lblUpdated = New System.Windows.Forms.Label()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.Guna2Separator1 = New Guna.UI2.WinForms.Guna2Separator()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Guna2GroupBox1 = New Guna.UI2.WinForms.Guna2GroupBox()
        Me.lblBirthDate = New System.Windows.Forms.Label()
        Me.lblFullAddress = New System.Windows.Forms.Label()
        Me.lblLicenseNo = New System.Windows.Forms.Label()
        Me.lblPhone = New System.Windows.Forms.Label()
        Me.lblEmail = New System.Windows.Forms.Label()
        Me.lblDateCreated = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.lblFullName = New System.Windows.Forms.Label()
        Me.Guna2Panel1 = New Guna.UI2.WinForms.Guna2Panel()
        Me.btnToggle = New Guna.UI.WinForms.GunaButton()
        Me.txtCustomerId = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnQRFind = New Guna.UI.WinForms.GunaButton()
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
        Me.MainPanel.TabIndex = 3
        '
        'gunagroupbox
        '
        Me.gunagroupbox.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gunagroupbox.BackColor = System.Drawing.Color.Transparent
        Me.gunagroupbox.BorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.gunagroupbox.BorderRadius = 20
        Me.gunagroupbox.BorderThickness = 4
        Me.gunagroupbox.Controls.Add(Me.btnEditCustomers)
        Me.gunagroupbox.Controls.Add(Me.Guna2GroupBox2)
        Me.gunagroupbox.Controls.Add(Me.Guna2GroupBox1)
        Me.gunagroupbox.Controls.Add(Me.Guna2Panel1)
        Me.gunagroupbox.Controls.Add(Me.btnToggle)
        Me.gunagroupbox.Controls.Add(Me.txtCustomerId)
        Me.gunagroupbox.Controls.Add(Me.btnQRFind)
        Me.gunagroupbox.CustomBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.gunagroupbox.FillColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.gunagroupbox.Font = New System.Drawing.Font("Arial", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gunagroupbox.ForeColor = System.Drawing.Color.White
        Me.gunagroupbox.Location = New System.Drawing.Point(30, 10)
        Me.gunagroupbox.Name = "gunagroupbox"
        Me.gunagroupbox.ShadowDecoration.Parent = Me.gunagroupbox
        Me.gunagroupbox.Size = New System.Drawing.Size(1030, 365)
        Me.gunagroupbox.TabIndex = 35
        Me.gunagroupbox.Text = "Customer Information"
        '
        'btnEditCustomers
        '
        Me.btnEditCustomers.Animated = True
        Me.btnEditCustomers.AnimationHoverSpeed = 1.0!
        Me.btnEditCustomers.AnimationSpeed = 0.05!
        Me.btnEditCustomers.BackColor = System.Drawing.Color.Transparent
        Me.btnEditCustomers.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnEditCustomers.BorderColor = System.Drawing.Color.Black
        Me.btnEditCustomers.BorderSize = 2
        Me.btnEditCustomers.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnEditCustomers.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnEditCustomers.FocusedColor = System.Drawing.Color.Empty
        Me.btnEditCustomers.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold)
        Me.btnEditCustomers.ForeColor = System.Drawing.Color.White
        Me.btnEditCustomers.Image = Nothing
        Me.btnEditCustomers.ImageOffsetX = 40
        Me.btnEditCustomers.ImageSize = New System.Drawing.Size(25, 25)
        Me.btnEditCustomers.Location = New System.Drawing.Point(679, 0)
        Me.btnEditCustomers.Name = "btnEditCustomers"
        Me.btnEditCustomers.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnEditCustomers.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnEditCustomers.OnHoverForeColor = System.Drawing.Color.White
        Me.btnEditCustomers.OnHoverImage = Nothing
        Me.btnEditCustomers.OnPressedColor = System.Drawing.Color.Black
        Me.btnEditCustomers.Radius = 8
        Me.btnEditCustomers.Size = New System.Drawing.Size(135, 39)
        Me.btnEditCustomers.TabIndex = 120
        Me.btnEditCustomers.Text = "Edit Customers"
        Me.btnEditCustomers.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnEditCustomers.TextOffsetX = 30
        '
        'Guna2GroupBox2
        '
        Me.Guna2GroupBox2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2GroupBox2.BorderRadius = 20
        Me.Guna2GroupBox2.Controls.Add(Me.Guna2Separator2)
        Me.Guna2GroupBox2.Controls.Add(Me.Label20)
        Me.Guna2GroupBox2.Controls.Add(Me.btnShowID)
        Me.Guna2GroupBox2.Controls.Add(Me.btnShowFace)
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
        Me.Guna2GroupBox2.TabIndex = 111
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
        Me.btnShowID.Enabled = False
        Me.btnShowID.FocusedColor = System.Drawing.Color.Empty
        Me.btnShowID.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnShowID.ForeColor = System.Drawing.Color.White
        Me.btnShowID.Image = Nothing
        Me.btnShowID.ImageOffsetX = 40
        Me.btnShowID.ImageSize = New System.Drawing.Size(25, 25)
        Me.btnShowID.Location = New System.Drawing.Point(217, 256)
        Me.btnShowID.Name = "btnShowID"
        Me.btnShowID.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnShowID.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnShowID.OnHoverForeColor = System.Drawing.Color.White
        Me.btnShowID.OnHoverImage = Nothing
        Me.btnShowID.OnPressedColor = System.Drawing.Color.Black
        Me.btnShowID.Radius = 8
        Me.btnShowID.Size = New System.Drawing.Size(135, 39)
        Me.btnShowID.TabIndex = 117
        Me.btnShowID.Text = "Show IDs"
        Me.btnShowID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnShowID.TextOffsetX = 30
        '
        'btnShowFace
        '
        Me.btnShowFace.Animated = True
        Me.btnShowFace.AnimationHoverSpeed = 1.0!
        Me.btnShowFace.AnimationSpeed = 0.05!
        Me.btnShowFace.BackColor = System.Drawing.Color.Transparent
        Me.btnShowFace.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnShowFace.BorderColor = System.Drawing.Color.Black
        Me.btnShowFace.BorderSize = 2
        Me.btnShowFace.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnShowFace.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnShowFace.Enabled = False
        Me.btnShowFace.FocusedColor = System.Drawing.Color.Empty
        Me.btnShowFace.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnShowFace.ForeColor = System.Drawing.Color.White
        Me.btnShowFace.Image = Nothing
        Me.btnShowFace.ImageOffsetX = 40
        Me.btnShowFace.ImageSize = New System.Drawing.Size(25, 25)
        Me.btnShowFace.Location = New System.Drawing.Point(6, 256)
        Me.btnShowFace.Name = "btnShowFace"
        Me.btnShowFace.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnShowFace.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnShowFace.OnHoverForeColor = System.Drawing.Color.White
        Me.btnShowFace.OnHoverImage = Nothing
        Me.btnShowFace.OnPressedColor = System.Drawing.Color.Black
        Me.btnShowFace.Radius = 8
        Me.btnShowFace.Size = New System.Drawing.Size(187, 39)
        Me.btnShowFace.TabIndex = 112
        Me.btnShowFace.Text = "Show Profile Picture"
        Me.btnShowFace.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnShowFace.TextOffsetX = 30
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
        Me.Guna2GroupBox1.Controls.Add(Me.lblBirthDate)
        Me.Guna2GroupBox1.Controls.Add(Me.lblFullAddress)
        Me.Guna2GroupBox1.Controls.Add(Me.lblLicenseNo)
        Me.Guna2GroupBox1.Controls.Add(Me.lblPhone)
        Me.Guna2GroupBox1.Controls.Add(Me.lblEmail)
        Me.Guna2GroupBox1.Controls.Add(Me.lblDateCreated)
        Me.Guna2GroupBox1.Controls.Add(Me.Label6)
        Me.Guna2GroupBox1.Controls.Add(Me.Label7)
        Me.Guna2GroupBox1.Controls.Add(Me.Label13)
        Me.Guna2GroupBox1.Controls.Add(Me.Label10)
        Me.Guna2GroupBox1.Controls.Add(Me.Label15)
        Me.Guna2GroupBox1.Controls.Add(Me.Label11)
        Me.Guna2GroupBox1.Controls.Add(Me.Label9)
        Me.Guna2GroupBox1.Controls.Add(Me.lblFullName)
        Me.Guna2GroupBox1.CustomBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2GroupBox1.FillColor = System.Drawing.Color.FromArgb(CType(CType(228, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.Guna2GroupBox1.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2GroupBox1.ForeColor = System.Drawing.Color.White
        Me.Guna2GroupBox1.Location = New System.Drawing.Point(259, 51)
        Me.Guna2GroupBox1.Name = "Guna2GroupBox1"
        Me.Guna2GroupBox1.ShadowDecoration.Parent = Me.Guna2GroupBox1
        Me.Guna2GroupBox1.Size = New System.Drawing.Size(367, 298)
        Me.Guna2GroupBox1.TabIndex = 110
        Me.Guna2GroupBox1.Text = "DISPLAYABLE"
        '
        'lblBirthDate
        '
        Me.lblBirthDate.AutoSize = True
        Me.lblBirthDate.BackColor = System.Drawing.Color.Transparent
        Me.lblBirthDate.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBirthDate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(78, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.lblBirthDate.Location = New System.Drawing.Point(128, 233)
        Me.lblBirthDate.Name = "lblBirthDate"
        Me.lblBirthDate.Size = New System.Drawing.Size(130, 18)
        Me.lblBirthDate.TabIndex = 108
        Me.lblBirthDate.Text = "<FULL DATE>"
        '
        'lblFullAddress
        '
        Me.lblFullAddress.AutoSize = True
        Me.lblFullAddress.BackColor = System.Drawing.Color.Transparent
        Me.lblFullAddress.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFullAddress.ForeColor = System.Drawing.Color.FromArgb(CType(CType(78, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.lblFullAddress.Location = New System.Drawing.Point(7, 209)
        Me.lblFullAddress.Name = "lblFullAddress"
        Me.lblFullAddress.Size = New System.Drawing.Size(135, 16)
        Me.lblFullAddress.TabIndex = 107
        Me.lblFullAddress.Text = "<FULL ADDRESS>"
        '
        'lblLicenseNo
        '
        Me.lblLicenseNo.AutoSize = True
        Me.lblLicenseNo.BackColor = System.Drawing.Color.Transparent
        Me.lblLicenseNo.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLicenseNo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(78, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.lblLicenseNo.Location = New System.Drawing.Point(128, 158)
        Me.lblLicenseNo.Name = "lblLicenseNo"
        Me.lblLicenseNo.Size = New System.Drawing.Size(158, 18)
        Me.lblLicenseNo.TabIndex = 106
        Me.lblLicenseNo.Text = "<FULL LICENSE>"
        '
        'lblPhone
        '
        Me.lblPhone.AutoSize = True
        Me.lblPhone.BackColor = System.Drawing.Color.Transparent
        Me.lblPhone.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPhone.ForeColor = System.Drawing.Color.FromArgb(CType(CType(78, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.lblPhone.Location = New System.Drawing.Point(128, 131)
        Me.lblPhone.Name = "lblPhone"
        Me.lblPhone.Size = New System.Drawing.Size(159, 18)
        Me.lblPhone.TabIndex = 105
        Me.lblPhone.Text = "<FULL NUMBER>"
        '
        'lblEmail
        '
        Me.lblEmail.AutoSize = True
        Me.lblEmail.BackColor = System.Drawing.Color.Transparent
        Me.lblEmail.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEmail.ForeColor = System.Drawing.Color.FromArgb(CType(CType(78, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.lblEmail.Location = New System.Drawing.Point(62, 102)
        Me.lblEmail.Name = "lblEmail"
        Me.lblEmail.Size = New System.Drawing.Size(138, 18)
        Me.lblEmail.TabIndex = 104
        Me.lblEmail.Text = "<FULL EMAIL>"
        '
        'lblDateCreated
        '
        Me.lblDateCreated.AutoSize = True
        Me.lblDateCreated.BackColor = System.Drawing.Color.Transparent
        Me.lblDateCreated.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDateCreated.ForeColor = System.Drawing.Color.FromArgb(CType(CType(78, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.lblDateCreated.Location = New System.Drawing.Point(128, 256)
        Me.lblDateCreated.Name = "lblDateCreated"
        Me.lblDateCreated.Size = New System.Drawing.Size(159, 18)
        Me.lblDateCreated.TabIndex = 116
        Me.lblDateCreated.Text = "<FULL NUMBER>"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Label6.Location = New System.Drawing.Point(23, 51)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(99, 18)
        Me.Label6.TabIndex = 90
        Me.Label6.Text = "Full Name:"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.Color.Transparent
        Me.Label7.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Label7.Location = New System.Drawing.Point(8, 158)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(114, 18)
        Me.Label7.TabIndex = 91
        Me.Label7.Text = "License No.:"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.BackColor = System.Drawing.Color.Transparent
        Me.Label13.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Label13.Location = New System.Drawing.Point(37, 183)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(85, 18)
        Me.Label13.TabIndex = 94
        Me.Label13.Text = "Address:"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.BackColor = System.Drawing.Color.Transparent
        Me.Label10.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Label10.Location = New System.Drawing.Point(4, 256)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(118, 18)
        Me.Label10.TabIndex = 114
        Me.Label10.Text = "Date Joined:"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.BackColor = System.Drawing.Color.Transparent
        Me.Label15.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Label15.Location = New System.Drawing.Point(52, 131)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(70, 18)
        Me.Label15.TabIndex = 93
        Me.Label15.Text = "Phone:"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.BackColor = System.Drawing.Color.Transparent
        Me.Label11.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Label11.Location = New System.Drawing.Point(-4, 233)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(126, 18)
        Me.Label11.TabIndex = 95
        Me.Label11.Text = "Date of Birth:"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.Color.Transparent
        Me.Label9.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Label9.Location = New System.Drawing.Point(62, 78)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(60, 18)
        Me.Label9.TabIndex = 92
        Me.Label9.Text = "Email:"
        '
        'lblFullName
        '
        Me.lblFullName.AutoSize = True
        Me.lblFullName.BackColor = System.Drawing.Color.Transparent
        Me.lblFullName.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFullName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(78, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.lblFullName.Location = New System.Drawing.Point(128, 51)
        Me.lblFullName.Name = "lblFullName"
        Me.lblFullName.Size = New System.Drawing.Size(133, 18)
        Me.lblFullName.TabIndex = 103
        Me.lblFullName.Text = "<FULL NAME>"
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
        Me.Guna2Panel1.TabIndex = 102
        Me.Guna2Panel1.UseTransparentBackground = True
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
        Me.btnToggle.Text = "View Vehicle >>>"
        Me.btnToggle.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnToggle.TextOffsetX = 30
        '
        'txtCustomerId
        '
        Me.txtCustomerId.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtCustomerId.DefaultText = ""
        Me.txtCustomerId.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtCustomerId.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtCustomerId.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtCustomerId.DisabledState.Parent = Me.txtCustomerId
        Me.txtCustomerId.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtCustomerId.Enabled = False
        Me.txtCustomerId.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtCustomerId.FocusedState.Parent = Me.txtCustomerId
        Me.txtCustomerId.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCustomerId.ForeColor = System.Drawing.Color.Black
        Me.txtCustomerId.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtCustomerId.HoverState.Parent = Me.txtCustomerId
        Me.txtCustomerId.Location = New System.Drawing.Point(13, 327)
        Me.txtCustomerId.Margin = New System.Windows.Forms.Padding(4182, 1538, 4182, 1538)
        Me.txtCustomerId.Name = "txtCustomerId"
        Me.txtCustomerId.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtCustomerId.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.txtCustomerId.PlaceholderText = "Click me then scan QR Code"
        Me.txtCustomerId.SelectedText = ""
        Me.txtCustomerId.ShadowDecoration.Parent = Me.txtCustomerId
        Me.txtCustomerId.Size = New System.Drawing.Size(227, 31)
        Me.txtCustomerId.TabIndex = 100
        '
        'btnQRFind
        '
        Me.btnQRFind.Animated = True
        Me.btnQRFind.AnimationHoverSpeed = 1.0!
        Me.btnQRFind.AnimationSpeed = 0.05!
        Me.btnQRFind.BackColor = System.Drawing.Color.Transparent
        Me.btnQRFind.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnQRFind.BorderColor = System.Drawing.Color.Black
        Me.btnQRFind.BorderSize = 2
        Me.btnQRFind.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnQRFind.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnQRFind.FocusedColor = System.Drawing.Color.Empty
        Me.btnQRFind.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnQRFind.ForeColor = System.Drawing.Color.White
        Me.btnQRFind.Image = Nothing
        Me.btnQRFind.ImageOffsetX = 40
        Me.btnQRFind.ImageSize = New System.Drawing.Size(25, 25)
        Me.btnQRFind.Location = New System.Drawing.Point(13, 284)
        Me.btnQRFind.Name = "btnQRFind"
        Me.btnQRFind.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnQRFind.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnQRFind.OnHoverForeColor = System.Drawing.Color.White
        Me.btnQRFind.OnHoverImage = Nothing
        Me.btnQRFind.OnPressedColor = System.Drawing.Color.Black
        Me.btnQRFind.Radius = 8
        Me.btnQRFind.Size = New System.Drawing.Size(227, 39)
        Me.btnQRFind.TabIndex = 97
        Me.btnQRFind.Text = "Find Customer"
        Me.btnQRFind.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnQRFind.TextOffsetX = 30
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
        'NewRentalCustomer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ClientSize = New System.Drawing.Size(1086, 854)
        Me.Controls.Add(Me.MainPanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "NewRentalCustomer"
        Me.Text = "NewRentalCustomer"
        Me.TransparencyKey = System.Drawing.SystemColors.ActiveCaption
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
    Friend WithEvents gunagroupbox As Guna.UI2.WinForms.Guna2GroupBox
    Friend WithEvents btnToggle As Guna.UI.WinForms.GunaButton
    Friend WithEvents txtCustomerId As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnQRFind As Guna.UI.WinForms.GunaButton
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents ImgQR As Guna.UI2.WinForms.Guna2PictureBox
    Friend WithEvents Guna2Panel1 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents Guna2GroupBox2 As Guna.UI2.WinForms.Guna2GroupBox
    Friend WithEvents Guna2Separator2 As Guna.UI2.WinForms.Guna2Separator
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents btnShowID As Guna.UI.WinForms.GunaButton
    Friend WithEvents btnShowFace As Guna.UI.WinForms.GunaButton
    Friend WithEvents lblUpdated As System.Windows.Forms.Label
    Friend WithEvents lblDateCreated As System.Windows.Forms.Label
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents Guna2Separator1 As Guna.UI2.WinForms.Guna2Separator
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Guna2GroupBox1 As Guna.UI2.WinForms.Guna2GroupBox
    Friend WithEvents lblBirthDate As System.Windows.Forms.Label
    Friend WithEvents lblFullAddress As System.Windows.Forms.Label
    Friend WithEvents lblLicenseNo As System.Windows.Forms.Label
    Friend WithEvents lblPhone As System.Windows.Forms.Label
    Friend WithEvents lblEmail As System.Windows.Forms.Label
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents lblFullName As System.Windows.Forms.Label
    Friend WithEvents btnEditCustomers As Guna.UI.WinForms.GunaButton
End Class
