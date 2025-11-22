<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ShowID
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
        Me.Guna2VSeparator1 = New Guna.UI2.WinForms.Guna2VSeparator()
        Me.panelControl = New Guna.UI2.WinForms.Guna2Panel()
        Me.btnRemoveFrontImage = New Guna.UI.WinForms.GunaButton()
        Me.btnUpdateBackImage = New Guna.UI.WinForms.GunaButton()
        Me.btnBrowseFrontImage = New Guna.UI.WinForms.GunaButton()
        Me.btnBrowseBackImage = New Guna.UI.WinForms.GunaButton()
        Me.btnUpdateFrontImage = New Guna.UI.WinForms.GunaButton()
        Me.btnRemoveBackImage = New Guna.UI.WinForms.GunaButton()
        Me.GunaSeparator3 = New Guna.UI.WinForms.GunaSeparator()
        Me.GunaLabel2 = New Guna.UI.WinForms.GunaLabel()
        Me.GunaLabel1 = New Guna.UI.WinForms.GunaLabel()
        Me.lblUUID = New Guna.UI.WinForms.GunaLabel()
        Me.Guna2GradientPanel2 = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.Guna2GradientPanel4 = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.picBack = New System.Windows.Forms.PictureBox()
        Me.Guna2GradientPanel3 = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.Guna2GradientPanel1 = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.picFront = New System.Windows.Forms.PictureBox()
        Me.Guna2ControlBox2 = New Guna.UI2.WinForms.Guna2ControlBox()
        Me.windowControl = New Guna.UI2.WinForms.Guna2Panel()
        Me.MainPanel.SuspendLayout()
        Me.panelControl.SuspendLayout()
        Me.Guna2GradientPanel2.SuspendLayout()
        Me.Guna2GradientPanel4.SuspendLayout()
        CType(Me.picBack, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Guna2GradientPanel3.SuspendLayout()
        Me.Guna2GradientPanel1.SuspendLayout()
        CType(Me.picFront, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.windowControl.SuspendLayout()
        Me.SuspendLayout()
        '
        'MainPanel
        '
        Me.MainPanel.BorderColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.MainPanel.Controls.Add(Me.Guna2VSeparator1)
        Me.MainPanel.Controls.Add(Me.panelControl)
        Me.MainPanel.Controls.Add(Me.GunaSeparator3)
        Me.MainPanel.Controls.Add(Me.GunaLabel2)
        Me.MainPanel.Controls.Add(Me.GunaLabel1)
        Me.MainPanel.Controls.Add(Me.lblUUID)
        Me.MainPanel.Controls.Add(Me.Guna2GradientPanel2)
        Me.MainPanel.Controls.Add(Me.Guna2GradientPanel3)
        Me.MainPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MainPanel.FillColor = System.Drawing.Color.FromArgb(CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.MainPanel.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer))
        Me.MainPanel.Location = New System.Drawing.Point(0, 35)
        Me.MainPanel.Name = "MainPanel"
        Me.MainPanel.ShadowDecoration.Parent = Me.MainPanel
        Me.MainPanel.Size = New System.Drawing.Size(892, 691)
        Me.MainPanel.TabIndex = 47
        '
        'Guna2VSeparator1
        '
        Me.Guna2VSeparator1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2VSeparator1.FillColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2VSeparator1.FillThickness = 3
        Me.Guna2VSeparator1.Location = New System.Drawing.Point(435, 69)
        Me.Guna2VSeparator1.Name = "Guna2VSeparator1"
        Me.Guna2VSeparator1.Size = New System.Drawing.Size(10, 616)
        Me.Guna2VSeparator1.TabIndex = 12
        Me.Guna2VSeparator1.UseTransparentBackground = True
        '
        'panelControl
        '
        Me.panelControl.BackColor = System.Drawing.Color.Transparent
        Me.panelControl.BorderRadius = 12
        Me.panelControl.Controls.Add(Me.btnRemoveFrontImage)
        Me.panelControl.Controls.Add(Me.btnUpdateBackImage)
        Me.panelControl.Controls.Add(Me.btnBrowseFrontImage)
        Me.panelControl.Controls.Add(Me.btnBrowseBackImage)
        Me.panelControl.Controls.Add(Me.btnUpdateFrontImage)
        Me.panelControl.Controls.Add(Me.btnRemoveBackImage)
        Me.panelControl.FillColor = System.Drawing.Color.Gray
        Me.panelControl.Location = New System.Drawing.Point(10, 634)
        Me.panelControl.Name = "panelControl"
        Me.panelControl.ShadowDecoration.Parent = Me.panelControl
        Me.panelControl.Size = New System.Drawing.Size(858, 54)
        Me.panelControl.TabIndex = 158
        Me.panelControl.UseTransparentBackground = True
        '
        'btnRemoveFrontImage
        '
        Me.btnRemoveFrontImage.Animated = True
        Me.btnRemoveFrontImage.AnimationHoverSpeed = 1.0!
        Me.btnRemoveFrontImage.AnimationSpeed = 0.05!
        Me.btnRemoveFrontImage.BackColor = System.Drawing.Color.Transparent
        Me.btnRemoveFrontImage.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnRemoveFrontImage.BorderColor = System.Drawing.Color.Black
        Me.btnRemoveFrontImage.BorderSize = 2
        Me.btnRemoveFrontImage.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRemoveFrontImage.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnRemoveFrontImage.FocusedColor = System.Drawing.Color.Empty
        Me.btnRemoveFrontImage.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRemoveFrontImage.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnRemoveFrontImage.Image = Nothing
        Me.btnRemoveFrontImage.ImageOffsetX = 40
        Me.btnRemoveFrontImage.ImageSize = New System.Drawing.Size(25, 25)
        Me.btnRemoveFrontImage.Location = New System.Drawing.Point(3, 3)
        Me.btnRemoveFrontImage.Name = "btnRemoveFrontImage"
        Me.btnRemoveFrontImage.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnRemoveFrontImage.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnRemoveFrontImage.OnHoverForeColor = System.Drawing.Color.White
        Me.btnRemoveFrontImage.OnHoverImage = Nothing
        Me.btnRemoveFrontImage.OnPressedColor = System.Drawing.Color.Black
        Me.btnRemoveFrontImage.Radius = 8
        Me.btnRemoveFrontImage.Size = New System.Drawing.Size(105, 46)
        Me.btnRemoveFrontImage.TabIndex = 18
        Me.btnRemoveFrontImage.Text = "Remove"
        Me.btnRemoveFrontImage.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnRemoveFrontImage.TextOffsetX = 30
        '
        'btnUpdateBackImage
        '
        Me.btnUpdateBackImage.Animated = True
        Me.btnUpdateBackImage.AnimationHoverSpeed = 1.0!
        Me.btnUpdateBackImage.AnimationSpeed = 0.05!
        Me.btnUpdateBackImage.BackColor = System.Drawing.Color.Transparent
        Me.btnUpdateBackImage.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnUpdateBackImage.BorderColor = System.Drawing.Color.Black
        Me.btnUpdateBackImage.BorderSize = 2
        Me.btnUpdateBackImage.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUpdateBackImage.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnUpdateBackImage.FocusedColor = System.Drawing.Color.Empty
        Me.btnUpdateBackImage.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpdateBackImage.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnUpdateBackImage.Image = Nothing
        Me.btnUpdateBackImage.ImageOffsetX = 40
        Me.btnUpdateBackImage.ImageSize = New System.Drawing.Size(25, 25)
        Me.btnUpdateBackImage.Location = New System.Drawing.Point(687, 3)
        Me.btnUpdateBackImage.Name = "btnUpdateBackImage"
        Me.btnUpdateBackImage.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnUpdateBackImage.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnUpdateBackImage.OnHoverForeColor = System.Drawing.Color.White
        Me.btnUpdateBackImage.OnHoverImage = Nothing
        Me.btnUpdateBackImage.OnPressedColor = System.Drawing.Color.Black
        Me.btnUpdateBackImage.Radius = 8
        Me.btnUpdateBackImage.Size = New System.Drawing.Size(169, 46)
        Me.btnUpdateBackImage.TabIndex = 157
        Me.btnUpdateBackImage.Text = "Update"
        Me.btnUpdateBackImage.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnUpdateBackImage.TextOffsetX = 30
        '
        'btnBrowseFrontImage
        '
        Me.btnBrowseFrontImage.Animated = True
        Me.btnBrowseFrontImage.AnimationHoverSpeed = 1.0!
        Me.btnBrowseFrontImage.AnimationSpeed = 0.05!
        Me.btnBrowseFrontImage.BackColor = System.Drawing.Color.Transparent
        Me.btnBrowseFrontImage.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnBrowseFrontImage.BorderColor = System.Drawing.Color.Black
        Me.btnBrowseFrontImage.BorderSize = 2
        Me.btnBrowseFrontImage.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBrowseFrontImage.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnBrowseFrontImage.FocusedColor = System.Drawing.Color.Empty
        Me.btnBrowseFrontImage.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBrowseFrontImage.ForeColor = System.Drawing.Color.White
        Me.btnBrowseFrontImage.Image = Nothing
        Me.btnBrowseFrontImage.ImageOffsetX = 40
        Me.btnBrowseFrontImage.ImageSize = New System.Drawing.Size(25, 25)
        Me.btnBrowseFrontImage.Location = New System.Drawing.Point(114, 3)
        Me.btnBrowseFrontImage.Name = "btnBrowseFrontImage"
        Me.btnBrowseFrontImage.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnBrowseFrontImage.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnBrowseFrontImage.OnHoverForeColor = System.Drawing.Color.White
        Me.btnBrowseFrontImage.OnHoverImage = Nothing
        Me.btnBrowseFrontImage.OnPressedColor = System.Drawing.Color.Black
        Me.btnBrowseFrontImage.Radius = 8
        Me.btnBrowseFrontImage.Size = New System.Drawing.Size(105, 46)
        Me.btnBrowseFrontImage.TabIndex = 18
        Me.btnBrowseFrontImage.Text = "Browse"
        Me.btnBrowseFrontImage.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnBrowseFrontImage.TextOffsetX = 30
        '
        'btnBrowseBackImage
        '
        Me.btnBrowseBackImage.Animated = True
        Me.btnBrowseBackImage.AnimationHoverSpeed = 1.0!
        Me.btnBrowseBackImage.AnimationSpeed = 0.05!
        Me.btnBrowseBackImage.BackColor = System.Drawing.Color.Transparent
        Me.btnBrowseBackImage.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnBrowseBackImage.BorderColor = System.Drawing.Color.Black
        Me.btnBrowseBackImage.BorderSize = 2
        Me.btnBrowseBackImage.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBrowseBackImage.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnBrowseBackImage.FocusedColor = System.Drawing.Color.Empty
        Me.btnBrowseBackImage.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBrowseBackImage.ForeColor = System.Drawing.Color.White
        Me.btnBrowseBackImage.Image = Nothing
        Me.btnBrowseBackImage.ImageOffsetX = 40
        Me.btnBrowseBackImage.ImageSize = New System.Drawing.Size(25, 25)
        Me.btnBrowseBackImage.Location = New System.Drawing.Point(576, 3)
        Me.btnBrowseBackImage.Name = "btnBrowseBackImage"
        Me.btnBrowseBackImage.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnBrowseBackImage.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnBrowseBackImage.OnHoverForeColor = System.Drawing.Color.White
        Me.btnBrowseBackImage.OnHoverImage = Nothing
        Me.btnBrowseBackImage.OnPressedColor = System.Drawing.Color.Black
        Me.btnBrowseBackImage.Radius = 8
        Me.btnBrowseBackImage.Size = New System.Drawing.Size(105, 46)
        Me.btnBrowseBackImage.TabIndex = 156
        Me.btnBrowseBackImage.Text = "Browse"
        Me.btnBrowseBackImage.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnBrowseBackImage.TextOffsetX = 30
        '
        'btnUpdateFrontImage
        '
        Me.btnUpdateFrontImage.Animated = True
        Me.btnUpdateFrontImage.AnimationHoverSpeed = 1.0!
        Me.btnUpdateFrontImage.AnimationSpeed = 0.05!
        Me.btnUpdateFrontImage.BackColor = System.Drawing.Color.Transparent
        Me.btnUpdateFrontImage.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnUpdateFrontImage.BorderColor = System.Drawing.Color.Black
        Me.btnUpdateFrontImage.BorderSize = 2
        Me.btnUpdateFrontImage.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUpdateFrontImage.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnUpdateFrontImage.FocusedColor = System.Drawing.Color.Empty
        Me.btnUpdateFrontImage.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpdateFrontImage.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnUpdateFrontImage.Image = Nothing
        Me.btnUpdateFrontImage.ImageOffsetX = 40
        Me.btnUpdateFrontImage.ImageSize = New System.Drawing.Size(25, 25)
        Me.btnUpdateFrontImage.Location = New System.Drawing.Point(225, 3)
        Me.btnUpdateFrontImage.Name = "btnUpdateFrontImage"
        Me.btnUpdateFrontImage.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnUpdateFrontImage.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnUpdateFrontImage.OnHoverForeColor = System.Drawing.Color.White
        Me.btnUpdateFrontImage.OnHoverImage = Nothing
        Me.btnUpdateFrontImage.OnPressedColor = System.Drawing.Color.Black
        Me.btnUpdateFrontImage.Radius = 8
        Me.btnUpdateFrontImage.Size = New System.Drawing.Size(169, 46)
        Me.btnUpdateFrontImage.TabIndex = 19
        Me.btnUpdateFrontImage.Text = "Update"
        Me.btnUpdateFrontImage.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnUpdateFrontImage.TextOffsetX = 30
        '
        'btnRemoveBackImage
        '
        Me.btnRemoveBackImage.Animated = True
        Me.btnRemoveBackImage.AnimationHoverSpeed = 1.0!
        Me.btnRemoveBackImage.AnimationSpeed = 0.05!
        Me.btnRemoveBackImage.BackColor = System.Drawing.Color.Transparent
        Me.btnRemoveBackImage.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnRemoveBackImage.BorderColor = System.Drawing.Color.Black
        Me.btnRemoveBackImage.BorderSize = 2
        Me.btnRemoveBackImage.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRemoveBackImage.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnRemoveBackImage.FocusedColor = System.Drawing.Color.Empty
        Me.btnRemoveBackImage.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRemoveBackImage.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnRemoveBackImage.Image = Nothing
        Me.btnRemoveBackImage.ImageOffsetX = 40
        Me.btnRemoveBackImage.ImageSize = New System.Drawing.Size(25, 25)
        Me.btnRemoveBackImage.Location = New System.Drawing.Point(465, 3)
        Me.btnRemoveBackImage.Name = "btnRemoveBackImage"
        Me.btnRemoveBackImage.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnRemoveBackImage.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnRemoveBackImage.OnHoverForeColor = System.Drawing.Color.White
        Me.btnRemoveBackImage.OnHoverImage = Nothing
        Me.btnRemoveBackImage.OnPressedColor = System.Drawing.Color.Black
        Me.btnRemoveBackImage.Radius = 8
        Me.btnRemoveBackImage.Size = New System.Drawing.Size(105, 46)
        Me.btnRemoveBackImage.TabIndex = 155
        Me.btnRemoveBackImage.Text = "Remove"
        Me.btnRemoveBackImage.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnRemoveBackImage.TextOffsetX = 30
        '
        'GunaSeparator3
        '
        Me.GunaSeparator3.BackColor = System.Drawing.Color.Transparent
        Me.GunaSeparator3.LineColor = System.Drawing.Color.Maroon
        Me.GunaSeparator3.Location = New System.Drawing.Point(12, 44)
        Me.GunaSeparator3.Name = "GunaSeparator3"
        Me.GunaSeparator3.Size = New System.Drawing.Size(853, 10)
        Me.GunaSeparator3.TabIndex = 154
        Me.GunaSeparator3.Thickness = 3
        '
        'GunaLabel2
        '
        Me.GunaLabel2.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel2.Font = New System.Drawing.Font("Arial", 20.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaLabel2.ForeColor = System.Drawing.Color.Gold
        Me.GunaLabel2.Location = New System.Drawing.Point(515, 57)
        Me.GunaLabel2.Name = "GunaLabel2"
        Me.GunaLabel2.Size = New System.Drawing.Size(304, 33)
        Me.GunaLabel2.TabIndex = 13
        Me.GunaLabel2.Text = "Back Card"
        Me.GunaLabel2.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'GunaLabel1
        '
        Me.GunaLabel1.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel1.Font = New System.Drawing.Font("Arial", 20.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaLabel1.ForeColor = System.Drawing.Color.Gold
        Me.GunaLabel1.Location = New System.Drawing.Point(57, 57)
        Me.GunaLabel1.Name = "GunaLabel1"
        Me.GunaLabel1.Size = New System.Drawing.Size(304, 33)
        Me.GunaLabel1.TabIndex = 13
        Me.GunaLabel1.Text = "Front Card"
        Me.GunaLabel1.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'lblUUID
        '
        Me.lblUUID.BackColor = System.Drawing.Color.Transparent
        Me.lblUUID.Font = New System.Drawing.Font("Arial", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUUID.ForeColor = System.Drawing.Color.White
        Me.lblUUID.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblUUID.Location = New System.Drawing.Point(8, 3)
        Me.lblUUID.Name = "lblUUID"
        Me.lblUUID.Size = New System.Drawing.Size(874, 33)
        Me.lblUUID.TabIndex = 11
        Me.lblUUID.Text = "Customer ID - UUID HERE"
        Me.lblUUID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Guna2GradientPanel2
        '
        Me.Guna2GradientPanel2.BorderRadius = 5
        Me.Guna2GradientPanel2.BorderThickness = 3
        Me.Guna2GradientPanel2.Controls.Add(Me.Guna2GradientPanel4)
        Me.Guna2GradientPanel2.FillColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2GradientPanel2.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2GradientPanel2.Location = New System.Drawing.Point(475, 93)
        Me.Guna2GradientPanel2.Name = "Guna2GradientPanel2"
        Me.Guna2GradientPanel2.ShadowDecoration.Parent = Me.Guna2GradientPanel2
        Me.Guna2GradientPanel2.Size = New System.Drawing.Size(390, 533)
        Me.Guna2GradientPanel2.TabIndex = 11
        '
        'Guna2GradientPanel4
        '
        Me.Guna2GradientPanel4.Controls.Add(Me.picBack)
        Me.Guna2GradientPanel4.FillColor = System.Drawing.Color.FromArgb(CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.Guna2GradientPanel4.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.Guna2GradientPanel4.Location = New System.Drawing.Point(3, 3)
        Me.Guna2GradientPanel4.Name = "Guna2GradientPanel4"
        Me.Guna2GradientPanel4.ShadowDecoration.Parent = Me.Guna2GradientPanel4
        Me.Guna2GradientPanel4.Size = New System.Drawing.Size(384, 527)
        Me.Guna2GradientPanel4.TabIndex = 9
        '
        'picBack
        '
        Me.picBack.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.picBack.BackColor = System.Drawing.Color.Transparent
        Me.picBack.Image = Global.WindowsApplication1.My.Resources.Resources.Back_Template
        Me.picBack.Location = New System.Drawing.Point(-3, 3)
        Me.picBack.Name = "picBack"
        Me.picBack.Size = New System.Drawing.Size(389, 524)
        Me.picBack.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picBack.TabIndex = 16
        Me.picBack.TabStop = False
        '
        'Guna2GradientPanel3
        '
        Me.Guna2GradientPanel3.BorderRadius = 5
        Me.Guna2GradientPanel3.BorderThickness = 3
        Me.Guna2GradientPanel3.Controls.Add(Me.Guna2GradientPanel1)
        Me.Guna2GradientPanel3.FillColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2GradientPanel3.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2GradientPanel3.Location = New System.Drawing.Point(13, 93)
        Me.Guna2GradientPanel3.Name = "Guna2GradientPanel3"
        Me.Guna2GradientPanel3.ShadowDecoration.Parent = Me.Guna2GradientPanel3
        Me.Guna2GradientPanel3.Size = New System.Drawing.Size(390, 533)
        Me.Guna2GradientPanel3.TabIndex = 10
        '
        'Guna2GradientPanel1
        '
        Me.Guna2GradientPanel1.Controls.Add(Me.picFront)
        Me.Guna2GradientPanel1.FillColor = System.Drawing.Color.FromArgb(CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.Guna2GradientPanel1.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.Guna2GradientPanel1.Location = New System.Drawing.Point(3, 3)
        Me.Guna2GradientPanel1.Name = "Guna2GradientPanel1"
        Me.Guna2GradientPanel1.ShadowDecoration.Parent = Me.Guna2GradientPanel1
        Me.Guna2GradientPanel1.Size = New System.Drawing.Size(384, 527)
        Me.Guna2GradientPanel1.TabIndex = 9
        '
        'picFront
        '
        Me.picFront.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.picFront.BackColor = System.Drawing.Color.Transparent
        Me.picFront.Image = Global.WindowsApplication1.My.Resources.Resources.Front_Template
        Me.picFront.Location = New System.Drawing.Point(-3, 3)
        Me.picFront.Name = "picFront"
        Me.picFront.Size = New System.Drawing.Size(389, 524)
        Me.picFront.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picFront.TabIndex = 16
        Me.picFront.TabStop = False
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
        Me.Guna2ControlBox2.Location = New System.Drawing.Point(841, 7)
        Me.Guna2ControlBox2.Name = "Guna2ControlBox2"
        Me.Guna2ControlBox2.ShadowDecoration.Parent = Me.Guna2ControlBox2
        Me.Guna2ControlBox2.Size = New System.Drawing.Size(40, 22)
        Me.Guna2ControlBox2.TabIndex = 10
        '
        'windowControl
        '
        Me.windowControl.BackColor = System.Drawing.Color.Black
        Me.windowControl.Controls.Add(Me.Guna2ControlBox2)
        Me.windowControl.Dock = System.Windows.Forms.DockStyle.Top
        Me.windowControl.Location = New System.Drawing.Point(0, 0)
        Me.windowControl.Name = "windowControl"
        Me.windowControl.ShadowDecoration.Parent = Me.windowControl
        Me.windowControl.Size = New System.Drawing.Size(892, 35)
        Me.windowControl.TabIndex = 48
        '
        'ShowID
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlText
        Me.ClientSize = New System.Drawing.Size(892, 726)
        Me.Controls.Add(Me.MainPanel)
        Me.Controls.Add(Me.windowControl)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "ShowID"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ShowID"
        Me.MainPanel.ResumeLayout(False)
        Me.panelControl.ResumeLayout(False)
        Me.Guna2GradientPanel2.ResumeLayout(False)
        Me.Guna2GradientPanel4.ResumeLayout(False)
        CType(Me.picBack, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Guna2GradientPanel3.ResumeLayout(False)
        Me.Guna2GradientPanel1.ResumeLayout(False)
        CType(Me.picFront, System.ComponentModel.ISupportInitialize).EndInit()
        Me.windowControl.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MainPanel As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents lblUUID As Guna.UI.WinForms.GunaLabel
    Friend WithEvents Guna2GradientPanel3 As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents Guna2GradientPanel1 As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents picFront As System.Windows.Forms.PictureBox
    Friend WithEvents Guna2ControlBox2 As Guna.UI2.WinForms.Guna2ControlBox
    Friend WithEvents windowControl As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents Guna2GradientPanel2 As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents Guna2GradientPanel4 As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents picBack As System.Windows.Forms.PictureBox
    Friend WithEvents GunaLabel2 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents GunaLabel1 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents Guna2VSeparator1 As Guna.UI2.WinForms.Guna2VSeparator
    Friend WithEvents btnUpdateFrontImage As Guna.UI.WinForms.GunaButton
    Friend WithEvents btnBrowseFrontImage As Guna.UI.WinForms.GunaButton
    Friend WithEvents btnRemoveFrontImage As Guna.UI.WinForms.GunaButton
    Friend WithEvents GunaSeparator3 As Guna.UI.WinForms.GunaSeparator
    Friend WithEvents btnUpdateBackImage As Guna.UI.WinForms.GunaButton
    Friend WithEvents btnBrowseBackImage As Guna.UI.WinForms.GunaButton
    Friend WithEvents btnRemoveBackImage As Guna.UI.WinForms.GunaButton
    Friend WithEvents panelControl As Guna.UI2.WinForms.Guna2Panel
End Class
