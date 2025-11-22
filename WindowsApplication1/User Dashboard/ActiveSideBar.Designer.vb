<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ActiveSideBar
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ActiveSideBar))
        Me.btnMainPanel = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.RecycleBin = New Guna.UI.WinForms.GunaButton()
        Me.Guna2GradientPanel4 = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.btnBurger = New Guna.UI.WinForms.GunaButton()
        Me.btnIcon = New Guna.UI.WinForms.GunaGradientButton()
        Me.LogoutBtn = New Guna.UI.WinForms.GunaButton()
        Me.ReportsBtn = New Guna.UI.WinForms.GunaButton()
        Me.ReturnCarBtn = New Guna.UI.WinForms.GunaButton()
        Me.NewRentalBtn = New Guna.UI.WinForms.GunaButton()
        Me.VehiclesBtn = New Guna.UI.WinForms.GunaButton()
        Me.DashboardBtn = New Guna.UI.WinForms.GunaButton()
        Me.btnMainPanel.SuspendLayout()
        Me.Guna2GradientPanel4.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnMainPanel
        '
        Me.btnMainPanel.BackColor = System.Drawing.Color.Transparent
        Me.btnMainPanel.BorderColor = System.Drawing.Color.Black
        Me.btnMainPanel.BorderRadius = 50
        Me.btnMainPanel.BorderThickness = 3
        Me.btnMainPanel.Controls.Add(Me.RecycleBin)
        Me.btnMainPanel.Controls.Add(Me.Guna2GradientPanel4)
        Me.btnMainPanel.Controls.Add(Me.btnIcon)
        Me.btnMainPanel.Controls.Add(Me.LogoutBtn)
        Me.btnMainPanel.Controls.Add(Me.ReportsBtn)
        Me.btnMainPanel.Controls.Add(Me.ReturnCarBtn)
        Me.btnMainPanel.Controls.Add(Me.NewRentalBtn)
        Me.btnMainPanel.Controls.Add(Me.VehiclesBtn)
        Me.btnMainPanel.Controls.Add(Me.DashboardBtn)
        Me.btnMainPanel.FillColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.btnMainPanel.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.btnMainPanel.Location = New System.Drawing.Point(0, -4)
        Me.btnMainPanel.Name = "btnMainPanel"
        Me.btnMainPanel.ShadowDecoration.Parent = Me.btnMainPanel
        Me.btnMainPanel.Size = New System.Drawing.Size(99, 840)
        Me.btnMainPanel.TabIndex = 2
        Me.btnMainPanel.UseTransparentBackground = True
        '
        'RecycleBin
        '
        Me.RecycleBin.Animated = True
        Me.RecycleBin.AnimationHoverSpeed = 1.0!
        Me.RecycleBin.AnimationSpeed = 0.05!
        Me.RecycleBin.BackColor = System.Drawing.Color.Transparent
        Me.RecycleBin.BaseColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.RecycleBin.BorderColor = System.Drawing.Color.Black
        Me.RecycleBin.BorderSize = 2
        Me.RecycleBin.Cursor = System.Windows.Forms.Cursors.Hand
        Me.RecycleBin.DialogResult = System.Windows.Forms.DialogResult.None
        Me.RecycleBin.FocusedColor = System.Drawing.Color.Empty
        Me.RecycleBin.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RecycleBin.ForeColor = System.Drawing.SystemColors.Window
        Me.RecycleBin.Image = Global.WindowsApplication1.My.Resources.Resources.recycle_bin
        Me.RecycleBin.ImageAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.RecycleBin.ImageSize = New System.Drawing.Size(30, 30)
        Me.RecycleBin.Location = New System.Drawing.Point(19, 605)
        Me.RecycleBin.Name = "RecycleBin"
        Me.RecycleBin.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.RecycleBin.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.RecycleBin.OnHoverForeColor = System.Drawing.Color.White
        Me.RecycleBin.OnHoverImage = Nothing
        Me.RecycleBin.OnPressedColor = System.Drawing.Color.Black
        Me.RecycleBin.Radius = 8
        Me.RecycleBin.Size = New System.Drawing.Size(67, 62)
        Me.RecycleBin.TabIndex = 34
        Me.RecycleBin.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Guna2GradientPanel4
        '
        Me.Guna2GradientPanel4.Controls.Add(Me.btnBurger)
        Me.Guna2GradientPanel4.FillColor = System.Drawing.Color.FromArgb(CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.Guna2GradientPanel4.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.Guna2GradientPanel4.Location = New System.Drawing.Point(-2, 0)
        Me.Guna2GradientPanel4.Name = "Guna2GradientPanel4"
        Me.Guna2GradientPanel4.ShadowDecoration.Parent = Me.Guna2GradientPanel4
        Me.Guna2GradientPanel4.Size = New System.Drawing.Size(101, 72)
        Me.Guna2GradientPanel4.TabIndex = 13
        '
        'btnBurger
        '
        Me.btnBurger.Animated = True
        Me.btnBurger.AnimationHoverSpeed = 1.0!
        Me.btnBurger.AnimationSpeed = 0.05!
        Me.btnBurger.BackColor = System.Drawing.Color.Transparent
        Me.btnBurger.BaseColor = System.Drawing.Color.Transparent
        Me.btnBurger.BorderColor = System.Drawing.Color.Black
        Me.btnBurger.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBurger.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnBurger.FocusedColor = System.Drawing.Color.Empty
        Me.btnBurger.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBurger.ForeColor = System.Drawing.Color.White
        Me.btnBurger.Image = Global.WindowsApplication1.My.Resources.Resources.burger_menu_icon_inverted
        Me.btnBurger.ImageAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnBurger.ImageSize = New System.Drawing.Size(40, 40)
        Me.btnBurger.Location = New System.Drawing.Point(18, 9)
        Me.btnBurger.Name = "btnBurger"
        Me.btnBurger.OnHoverBaseColor = System.Drawing.Color.White
        Me.btnBurger.OnHoverBorderColor = System.Drawing.Color.White
        Me.btnBurger.OnHoverForeColor = System.Drawing.Color.White
        Me.btnBurger.OnHoverImage = Global.WindowsApplication1.My.Resources.Resources.burger_menu_icon
        Me.btnBurger.OnPressedColor = System.Drawing.Color.Black
        Me.btnBurger.Radius = 8
        Me.btnBurger.Size = New System.Drawing.Size(64, 60)
        Me.btnBurger.TabIndex = 14
        Me.btnBurger.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnBurger.TextOffsetX = 30
        Me.btnBurger.UseTransfarantBackground = True
        '
        'btnIcon
        '
        Me.btnIcon.AnimationHoverSpeed = 0.07!
        Me.btnIcon.AnimationSpeed = 0.03!
        Me.btnIcon.BaseColor1 = System.Drawing.Color.Empty
        Me.btnIcon.BaseColor2 = System.Drawing.Color.Empty
        Me.btnIcon.BorderColor = System.Drawing.Color.Black
        Me.btnIcon.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnIcon.FocusedColor = System.Drawing.Color.Empty
        Me.btnIcon.Font = New System.Drawing.Font("Arial", 11.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnIcon.ForeColor = System.Drawing.Color.White
        Me.btnIcon.Image = CType(resources.GetObject("btnIcon.Image"), System.Drawing.Image)
        Me.btnIcon.ImageAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnIcon.ImageSize = New System.Drawing.Size(70, 70)
        Me.btnIcon.Location = New System.Drawing.Point(-2, 74)
        Me.btnIcon.Name = "btnIcon"
        Me.btnIcon.OnHoverBaseColor1 = System.Drawing.Color.FromArgb(CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btnIcon.OnHoverBaseColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.btnIcon.OnHoverBorderColor = System.Drawing.Color.Black
        Me.btnIcon.OnHoverForeColor = System.Drawing.Color.White
        Me.btnIcon.OnHoverImage = Nothing
        Me.btnIcon.OnPressedColor = System.Drawing.Color.Black
        Me.btnIcon.Size = New System.Drawing.Size(102, 190)
        Me.btnIcon.TabIndex = 0
        '
        'LogoutBtn
        '
        Me.LogoutBtn.Animated = True
        Me.LogoutBtn.AnimationHoverSpeed = 1.0!
        Me.LogoutBtn.AnimationSpeed = 0.05!
        Me.LogoutBtn.BackColor = System.Drawing.Color.Transparent
        Me.LogoutBtn.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.LogoutBtn.BorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.LogoutBtn.BorderSize = 2
        Me.LogoutBtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.LogoutBtn.DialogResult = System.Windows.Forms.DialogResult.None
        Me.LogoutBtn.FocusedColor = System.Drawing.Color.Empty
        Me.LogoutBtn.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LogoutBtn.ForeColor = System.Drawing.SystemColors.Window
        Me.LogoutBtn.Image = CType(resources.GetObject("LogoutBtn.Image"), System.Drawing.Image)
        Me.LogoutBtn.ImageAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.LogoutBtn.ImageOffsetX = 45
        Me.LogoutBtn.ImageSize = New System.Drawing.Size(40, 40)
        Me.LogoutBtn.Location = New System.Drawing.Point(17, 750)
        Me.LogoutBtn.Name = "LogoutBtn"
        Me.LogoutBtn.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.LogoutBtn.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.LogoutBtn.OnHoverForeColor = System.Drawing.Color.White
        Me.LogoutBtn.OnHoverImage = Nothing
        Me.LogoutBtn.OnPressedColor = System.Drawing.Color.Black
        Me.LogoutBtn.Radius = 8
        Me.LogoutBtn.Size = New System.Drawing.Size(65, 51)
        Me.LogoutBtn.TabIndex = 10
        Me.LogoutBtn.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'ReportsBtn
        '
        Me.ReportsBtn.Animated = True
        Me.ReportsBtn.AnimationHoverSpeed = 1.0!
        Me.ReportsBtn.AnimationSpeed = 0.05!
        Me.ReportsBtn.BackColor = System.Drawing.Color.Transparent
        Me.ReportsBtn.BaseColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.ReportsBtn.BorderColor = System.Drawing.Color.Black
        Me.ReportsBtn.BorderSize = 2
        Me.ReportsBtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.ReportsBtn.DialogResult = System.Windows.Forms.DialogResult.None
        Me.ReportsBtn.FocusedColor = System.Drawing.Color.Empty
        Me.ReportsBtn.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ReportsBtn.ForeColor = System.Drawing.SystemColors.Window
        Me.ReportsBtn.Image = CType(resources.GetObject("ReportsBtn.Image"), System.Drawing.Image)
        Me.ReportsBtn.ImageAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.ReportsBtn.ImageOffsetX = 45
        Me.ReportsBtn.ImageSize = New System.Drawing.Size(35, 35)
        Me.ReportsBtn.Location = New System.Drawing.Point(17, 537)
        Me.ReportsBtn.Name = "ReportsBtn"
        Me.ReportsBtn.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.ReportsBtn.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.ReportsBtn.OnHoverForeColor = System.Drawing.Color.White
        Me.ReportsBtn.OnHoverImage = Nothing
        Me.ReportsBtn.OnPressedColor = System.Drawing.Color.Black
        Me.ReportsBtn.Radius = 8
        Me.ReportsBtn.Size = New System.Drawing.Size(67, 62)
        Me.ReportsBtn.TabIndex = 7
        Me.ReportsBtn.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'ReturnCarBtn
        '
        Me.ReturnCarBtn.Animated = True
        Me.ReturnCarBtn.AnimationHoverSpeed = 1.0!
        Me.ReturnCarBtn.AnimationSpeed = 0.05!
        Me.ReturnCarBtn.BackColor = System.Drawing.Color.Transparent
        Me.ReturnCarBtn.BaseColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.ReturnCarBtn.BorderColor = System.Drawing.Color.Black
        Me.ReturnCarBtn.BorderSize = 2
        Me.ReturnCarBtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.ReturnCarBtn.DialogResult = System.Windows.Forms.DialogResult.None
        Me.ReturnCarBtn.FocusedColor = System.Drawing.Color.Empty
        Me.ReturnCarBtn.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ReturnCarBtn.ForeColor = System.Drawing.SystemColors.Window
        Me.ReturnCarBtn.Image = CType(resources.GetObject("ReturnCarBtn.Image"), System.Drawing.Image)
        Me.ReturnCarBtn.ImageAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.ReturnCarBtn.ImageOffsetX = 42
        Me.ReturnCarBtn.ImageSize = New System.Drawing.Size(35, 35)
        Me.ReturnCarBtn.Location = New System.Drawing.Point(17, 469)
        Me.ReturnCarBtn.Name = "ReturnCarBtn"
        Me.ReturnCarBtn.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.ReturnCarBtn.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.ReturnCarBtn.OnHoverForeColor = System.Drawing.Color.White
        Me.ReturnCarBtn.OnHoverImage = Nothing
        Me.ReturnCarBtn.OnPressedColor = System.Drawing.Color.Black
        Me.ReturnCarBtn.Radius = 8
        Me.ReturnCarBtn.Size = New System.Drawing.Size(67, 62)
        Me.ReturnCarBtn.TabIndex = 6
        Me.ReturnCarBtn.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'NewRentalBtn
        '
        Me.NewRentalBtn.Animated = True
        Me.NewRentalBtn.AnimationHoverSpeed = 1.0!
        Me.NewRentalBtn.AnimationSpeed = 0.05!
        Me.NewRentalBtn.BackColor = System.Drawing.Color.Transparent
        Me.NewRentalBtn.BaseColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.NewRentalBtn.BorderColor = System.Drawing.Color.Black
        Me.NewRentalBtn.BorderSize = 2
        Me.NewRentalBtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.NewRentalBtn.DialogResult = System.Windows.Forms.DialogResult.None
        Me.NewRentalBtn.FocusedColor = System.Drawing.Color.Empty
        Me.NewRentalBtn.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NewRentalBtn.ForeColor = System.Drawing.SystemColors.Window
        Me.NewRentalBtn.Image = CType(resources.GetObject("NewRentalBtn.Image"), System.Drawing.Image)
        Me.NewRentalBtn.ImageAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.NewRentalBtn.ImageOffsetX = 45
        Me.NewRentalBtn.ImageSize = New System.Drawing.Size(35, 35)
        Me.NewRentalBtn.Location = New System.Drawing.Point(17, 401)
        Me.NewRentalBtn.Name = "NewRentalBtn"
        Me.NewRentalBtn.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.NewRentalBtn.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.NewRentalBtn.OnHoverForeColor = System.Drawing.Color.White
        Me.NewRentalBtn.OnHoverImage = Nothing
        Me.NewRentalBtn.OnPressedColor = System.Drawing.Color.Black
        Me.NewRentalBtn.Radius = 8
        Me.NewRentalBtn.Size = New System.Drawing.Size(67, 62)
        Me.NewRentalBtn.TabIndex = 5
        Me.NewRentalBtn.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'VehiclesBtn
        '
        Me.VehiclesBtn.Animated = True
        Me.VehiclesBtn.AnimationHoverSpeed = 1.0!
        Me.VehiclesBtn.AnimationSpeed = 0.05!
        Me.VehiclesBtn.BackColor = System.Drawing.Color.Transparent
        Me.VehiclesBtn.BaseColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.VehiclesBtn.BorderColor = System.Drawing.Color.Black
        Me.VehiclesBtn.BorderSize = 2
        Me.VehiclesBtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.VehiclesBtn.DialogResult = System.Windows.Forms.DialogResult.None
        Me.VehiclesBtn.FocusedColor = System.Drawing.Color.Empty
        Me.VehiclesBtn.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.VehiclesBtn.ForeColor = System.Drawing.SystemColors.Window
        Me.VehiclesBtn.Image = CType(resources.GetObject("VehiclesBtn.Image"), System.Drawing.Image)
        Me.VehiclesBtn.ImageAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.VehiclesBtn.ImageOffsetX = 35
        Me.VehiclesBtn.ImageSize = New System.Drawing.Size(35, 35)
        Me.VehiclesBtn.Location = New System.Drawing.Point(17, 333)
        Me.VehiclesBtn.Name = "VehiclesBtn"
        Me.VehiclesBtn.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.VehiclesBtn.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.VehiclesBtn.OnHoverForeColor = System.Drawing.Color.White
        Me.VehiclesBtn.OnHoverImage = Nothing
        Me.VehiclesBtn.OnPressedColor = System.Drawing.Color.Black
        Me.VehiclesBtn.Radius = 8
        Me.VehiclesBtn.Size = New System.Drawing.Size(67, 62)
        Me.VehiclesBtn.TabIndex = 3
        Me.VehiclesBtn.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'DashboardBtn
        '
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
        Me.DashboardBtn.ForeColor = System.Drawing.Color.White
        Me.DashboardBtn.Image = CType(resources.GetObject("DashboardBtn.Image"), System.Drawing.Image)
        Me.DashboardBtn.ImageAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.DashboardBtn.ImageOffsetX = 40
        Me.DashboardBtn.ImageSize = New System.Drawing.Size(35, 35)
        Me.DashboardBtn.Location = New System.Drawing.Point(17, 265)
        Me.DashboardBtn.Name = "DashboardBtn"
        Me.DashboardBtn.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.DashboardBtn.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.DashboardBtn.OnHoverForeColor = System.Drawing.Color.White
        Me.DashboardBtn.OnHoverImage = Nothing
        Me.DashboardBtn.OnPressedColor = System.Drawing.Color.Black
        Me.DashboardBtn.Radius = 8
        Me.DashboardBtn.Size = New System.Drawing.Size(67, 62)
        Me.DashboardBtn.TabIndex = 2
        Me.DashboardBtn.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.DashboardBtn.TextOffsetX = 30
        '
        'ActiveSideBar
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Black
        Me.ClientSize = New System.Drawing.Size(98, 833)
        Me.Controls.Add(Me.btnMainPanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "ActiveSideBar"
        Me.Text = "ActiveSideBar"
        Me.TransparencyKey = System.Drawing.Color.Black
        Me.btnMainPanel.ResumeLayout(False)
        Me.Guna2GradientPanel4.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btnMainPanel As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents Guna2GradientPanel4 As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents btnIcon As Guna.UI.WinForms.GunaGradientButton
    Friend WithEvents LogoutBtn As Guna.UI.WinForms.GunaButton
    Friend WithEvents ReportsBtn As Guna.UI.WinForms.GunaButton
    Friend WithEvents ReturnCarBtn As Guna.UI.WinForms.GunaButton
    Friend WithEvents NewRentalBtn As Guna.UI.WinForms.GunaButton
    Friend WithEvents VehiclesBtn As Guna.UI.WinForms.GunaButton
    Friend WithEvents DashboardBtn As Guna.UI.WinForms.GunaButton
    Friend WithEvents btnBurger As Guna.UI.WinForms.GunaButton
    Friend WithEvents RecycleBin As Guna.UI.WinForms.GunaButton
End Class
