<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Main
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
        Me.components = New System.ComponentModel.Container()
        Dim Animation3 As Guna.UI.Animation.Animation = New Guna.UI.Animation.Animation()
        Dim Animation2 As Guna.UI.Animation.Animation = New Guna.UI.Animation.Animation()
        Dim Animation1 As Guna.UI.Animation.Animation = New Guna.UI.Animation.Animation()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Main))
        Me.MainPanel = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.frameTimer = New System.Windows.Forms.Timer(Me.components)
        Me.GunaSlideLeft = New Guna.UI.WinForms.GunaTransition(Me.components)
        Me.Guna2GradientPanel3 = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.Guna2GradientPanel1 = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.lblName = New System.Windows.Forms.Label()
        Me.picLogo = New System.Windows.Forms.PictureBox()
        Me.btnMainPanel = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.btnNotification = New Guna.UI2.WinForms.Guna2CircleButton()
        Me.RecycleBin = New Guna.UI.WinForms.GunaButton()
        Me.GunaLinePanel2 = New Guna.UI.WinForms.GunaLinePanel()
        Me.GunaLinePanel1 = New Guna.UI.WinForms.GunaLinePanel()
        Me.btnSettings = New Guna.UI.WinForms.GunaButton()
        Me.lblEmail = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Guna2GradientPanel4 = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.btnBurger = New Guna.UI.WinForms.GunaButton()
        Me.GunaGradientButton1 = New Guna.UI.WinForms.GunaGradientButton()
        Me.LogoutBtn = New Guna.UI.WinForms.GunaButton()
        Me.ReportsBtn = New Guna.UI.WinForms.GunaButton()
        Me.ReturnCarBtn = New Guna.UI.WinForms.GunaButton()
        Me.NewRentalBtn = New Guna.UI.WinForms.GunaButton()
        Me.VehiclesBtn = New Guna.UI.WinForms.GunaButton()
        Me.DashboardBtn = New Guna.UI.WinForms.GunaButton()
        Me.Guna2ControlBox2 = New Guna.UI2.WinForms.Guna2ControlBox()
        Me.Guna2ControlBox1 = New Guna.UI2.WinForms.Guna2ControlBox()
        Me.Guna2ControlBox3 = New Guna.UI2.WinForms.Guna2ControlBox()
        Me.windowControl = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblDateAndTimeFull = New System.Windows.Forms.Label()
        Me.GunaTransparent = New Guna.UI.WinForms.GunaTransition(Me.components)
        Me.GunaSlideRight = New Guna.UI.WinForms.GunaTransition(Me.components)
        Me.Guna2GradientPanel1.SuspendLayout()
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.btnMainPanel.SuspendLayout()
        Me.Guna2GradientPanel4.SuspendLayout()
        Me.windowControl.SuspendLayout()
        Me.SuspendLayout()
        '
        'MainPanel
        '
        Me.MainPanel.BorderColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.GunaSlideRight.SetDecoration(Me.MainPanel, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransparent.SetDecoration(Me.MainPanel, Guna.UI.Animation.DecorationType.None)
        Me.GunaSlideLeft.SetDecoration(Me.MainPanel, Guna.UI.Animation.DecorationType.None)
        Me.MainPanel.FillColor = System.Drawing.Color.FromArgb(CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.MainPanel.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer))
        Me.MainPanel.Location = New System.Drawing.Point(0, 42)
        Me.MainPanel.Name = "MainPanel"
        Me.MainPanel.ShadowDecoration.Parent = Me.MainPanel
        Me.MainPanel.Size = New System.Drawing.Size(1369, 789)
        Me.MainPanel.TabIndex = 0
        '
        'frameTimer
        '
        Me.frameTimer.Interval = 1
        '
        'GunaSlideLeft
        '
        Me.GunaSlideLeft.AnimationType = Guna.UI.Animation.AnimationType.HorizSlide
        Me.GunaSlideLeft.Cursor = Nothing
        Animation3.AnimateOnlyDifferences = True
        Animation3.BlindCoeff = CType(resources.GetObject("Animation3.BlindCoeff"), System.Drawing.PointF)
        Animation3.LeafCoeff = 0.0!
        Animation3.MaxTime = 1.0!
        Animation3.MinTime = 0.0!
        Animation3.MosaicCoeff = CType(resources.GetObject("Animation3.MosaicCoeff"), System.Drawing.PointF)
        Animation3.MosaicShift = CType(resources.GetObject("Animation3.MosaicShift"), System.Drawing.PointF)
        Animation3.MosaicSize = 0
        Animation3.Padding = New System.Windows.Forms.Padding(0)
        Animation3.RotateCoeff = 0.0!
        Animation3.RotateLimit = 0.0!
        Animation3.ScaleCoeff = CType(resources.GetObject("Animation3.ScaleCoeff"), System.Drawing.PointF)
        Animation3.SlideCoeff = CType(resources.GetObject("Animation3.SlideCoeff"), System.Drawing.PointF)
        Animation3.TimeCoeff = 0.0!
        Animation3.TransparencyCoeff = 0.0!
        Me.GunaSlideLeft.DefaultAnimation = Animation3
        Me.GunaSlideLeft.Interval = 1
        Me.GunaSlideLeft.MaxAnimationTime = 2000
        Me.GunaSlideLeft.TimeStep = 0.03!
        '
        'Guna2GradientPanel3
        '
        Me.Guna2GradientPanel3.BorderRadius = 5
        Me.Guna2GradientPanel3.BorderThickness = 3
        Me.GunaSlideRight.SetDecoration(Me.Guna2GradientPanel3, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransparent.SetDecoration(Me.Guna2GradientPanel3, Guna.UI.Animation.DecorationType.None)
        Me.GunaSlideLeft.SetDecoration(Me.Guna2GradientPanel3, Guna.UI.Animation.DecorationType.None)
        Me.Guna2GradientPanel3.FillColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2GradientPanel3.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2GradientPanel3.Location = New System.Drawing.Point(30, 89)
        Me.Guna2GradientPanel3.Name = "Guna2GradientPanel3"
        Me.Guna2GradientPanel3.ShadowDecoration.Parent = Me.Guna2GradientPanel3
        Me.Guna2GradientPanel3.Size = New System.Drawing.Size(242, 185)
        Me.Guna2GradientPanel3.TabIndex = 9
        '
        'Guna2GradientPanel1
        '
        Me.Guna2GradientPanel1.Controls.Add(Me.lblName)
        Me.Guna2GradientPanel1.Controls.Add(Me.picLogo)
        Me.GunaSlideRight.SetDecoration(Me.Guna2GradientPanel1, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransparent.SetDecoration(Me.Guna2GradientPanel1, Guna.UI.Animation.DecorationType.None)
        Me.GunaSlideLeft.SetDecoration(Me.Guna2GradientPanel1, Guna.UI.Animation.DecorationType.None)
        Me.Guna2GradientPanel1.FillColor = System.Drawing.Color.FromArgb(CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.Guna2GradientPanel1.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.Guna2GradientPanel1.Location = New System.Drawing.Point(22, 90)
        Me.Guna2GradientPanel1.Name = "Guna2GradientPanel1"
        Me.Guna2GradientPanel1.ShadowDecoration.Parent = Me.Guna2GradientPanel1
        Me.Guna2GradientPanel1.Size = New System.Drawing.Size(237, 174)
        Me.Guna2GradientPanel1.TabIndex = 8
        '
        'lblName
        '
        Me.lblName.BackColor = System.Drawing.Color.Transparent
        Me.GunaSlideRight.SetDecoration(Me.lblName, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransparent.SetDecoration(Me.lblName, Guna.UI.Animation.DecorationType.None)
        Me.GunaSlideLeft.SetDecoration(Me.lblName, Guna.UI.Animation.DecorationType.None)
        Me.lblName.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblName.ForeColor = System.Drawing.Color.White
        Me.lblName.Location = New System.Drawing.Point(0, 149)
        Me.lblName.Name = "lblName"
        Me.lblName.Size = New System.Drawing.Size(234, 25)
        Me.lblName.TabIndex = 33
        Me.lblName.Text = "Name Here"
        Me.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'picLogo
        '
        Me.picLogo.BackColor = System.Drawing.Color.Transparent
        Me.GunaSlideRight.SetDecoration(Me.picLogo, Guna.UI.Animation.DecorationType.None)
        Me.GunaSlideLeft.SetDecoration(Me.picLogo, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransparent.SetDecoration(Me.picLogo, Guna.UI.Animation.DecorationType.None)
        Me.picLogo.Image = Global.WindowsApplication1.My.Resources.Resources.CM_Transparent
        Me.picLogo.Location = New System.Drawing.Point(6, 3)
        Me.picLogo.Name = "picLogo"
        Me.picLogo.Size = New System.Drawing.Size(228, 143)
        Me.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picLogo.TabIndex = 16
        Me.picLogo.TabStop = False
        '
        'btnMainPanel
        '
        Me.btnMainPanel.BackColor = System.Drawing.Color.Transparent
        Me.btnMainPanel.BorderColor = System.Drawing.Color.Black
        Me.btnMainPanel.BorderRadius = 50
        Me.btnMainPanel.BorderThickness = 3
        Me.btnMainPanel.Controls.Add(Me.btnNotification)
        Me.btnMainPanel.Controls.Add(Me.RecycleBin)
        Me.btnMainPanel.Controls.Add(Me.GunaLinePanel2)
        Me.btnMainPanel.Controls.Add(Me.GunaLinePanel1)
        Me.btnMainPanel.Controls.Add(Me.btnSettings)
        Me.btnMainPanel.Controls.Add(Me.lblEmail)
        Me.btnMainPanel.Controls.Add(Me.Label2)
        Me.btnMainPanel.Controls.Add(Me.Guna2GradientPanel4)
        Me.btnMainPanel.Controls.Add(Me.LogoutBtn)
        Me.btnMainPanel.Controls.Add(Me.Guna2GradientPanel1)
        Me.btnMainPanel.Controls.Add(Me.ReportsBtn)
        Me.btnMainPanel.Controls.Add(Me.ReturnCarBtn)
        Me.btnMainPanel.Controls.Add(Me.NewRentalBtn)
        Me.btnMainPanel.Controls.Add(Me.VehiclesBtn)
        Me.btnMainPanel.Controls.Add(Me.DashboardBtn)
        Me.btnMainPanel.Controls.Add(Me.Guna2GradientPanel3)
        Me.GunaSlideRight.SetDecoration(Me.btnMainPanel, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransparent.SetDecoration(Me.btnMainPanel, Guna.UI.Animation.DecorationType.None)
        Me.GunaSlideLeft.SetDecoration(Me.btnMainPanel, Guna.UI.Animation.DecorationType.None)
        Me.btnMainPanel.FillColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.btnMainPanel.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.btnMainPanel.Location = New System.Drawing.Point(0, -1)
        Me.btnMainPanel.Name = "btnMainPanel"
        Me.btnMainPanel.ShadowDecoration.Parent = Me.btnMainPanel
        Me.btnMainPanel.Size = New System.Drawing.Size(299, 833)
        Me.btnMainPanel.TabIndex = 1
        '
        'btnNotification
        '
        Me.btnNotification.CheckedState.Parent = Me.btnNotification
        Me.btnNotification.CustomImages.Parent = Me.btnNotification
        Me.GunaSlideRight.SetDecoration(Me.btnNotification, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransparent.SetDecoration(Me.btnNotification, Guna.UI.Animation.DecorationType.None)
        Me.GunaSlideLeft.SetDecoration(Me.btnNotification, Guna.UI.Animation.DecorationType.None)
        Me.btnNotification.FillColor = System.Drawing.Color.Gray
        Me.btnNotification.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnNotification.ForeColor = System.Drawing.Color.White
        Me.btnNotification.HoverState.Parent = Me.btnNotification
        Me.btnNotification.Location = New System.Drawing.Point(266, 323)
        Me.btnNotification.Name = "btnNotification"
        Me.btnNotification.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle
        Me.btnNotification.ShadowDecoration.Parent = Me.btnNotification
        Me.btnNotification.Size = New System.Drawing.Size(26, 29)
        Me.btnNotification.TabIndex = 0
        Me.btnNotification.Text = "9+"
        Me.btnNotification.UseTransparentBackground = True
        Me.btnNotification.Visible = False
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
        Me.GunaSlideRight.SetDecoration(Me.RecycleBin, Guna.UI.Animation.DecorationType.None)
        Me.GunaSlideLeft.SetDecoration(Me.RecycleBin, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransparent.SetDecoration(Me.RecycleBin, Guna.UI.Animation.DecorationType.None)
        Me.RecycleBin.DialogResult = System.Windows.Forms.DialogResult.None
        Me.RecycleBin.FocusedColor = System.Drawing.Color.Empty
        Me.RecycleBin.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RecycleBin.ForeColor = System.Drawing.SystemColors.Window
        Me.RecycleBin.Image = Global.WindowsApplication1.My.Resources.Resources.recycle_bin
        Me.RecycleBin.ImageOffsetX = 15
        Me.RecycleBin.ImageSize = New System.Drawing.Size(30, 30)
        Me.RecycleBin.Location = New System.Drawing.Point(12, 597)
        Me.RecycleBin.Name = "RecycleBin"
        Me.RecycleBin.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.RecycleBin.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.RecycleBin.OnHoverForeColor = System.Drawing.Color.White
        Me.RecycleBin.OnHoverImage = Nothing
        Me.RecycleBin.OnPressedColor = System.Drawing.Color.Black
        Me.RecycleBin.Radius = 8
        Me.RecycleBin.Size = New System.Drawing.Size(272, 51)
        Me.RecycleBin.TabIndex = 33
        Me.RecycleBin.Text = "Recycle Bin"
        Me.RecycleBin.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.RecycleBin.TextOffsetX = 60
        '
        'GunaLinePanel2
        '
        Me.GunaLinePanel2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GunaLinePanel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.GunaSlideLeft.SetDecoration(Me.GunaLinePanel2, Guna.UI.Animation.DecorationType.None)
        Me.GunaSlideRight.SetDecoration(Me.GunaLinePanel2, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransparent.SetDecoration(Me.GunaLinePanel2, Guna.UI.Animation.DecorationType.None)
        Me.GunaLinePanel2.LineColor = System.Drawing.Color.Black
        Me.GunaLinePanel2.LineStyle = System.Windows.Forms.BorderStyle.None
        Me.GunaLinePanel2.Location = New System.Drawing.Point(6, 675)
        Me.GunaLinePanel2.Name = "GunaLinePanel2"
        Me.GunaLinePanel2.Size = New System.Drawing.Size(286, 4)
        Me.GunaLinePanel2.TabIndex = 32
        '
        'GunaLinePanel1
        '
        Me.GunaLinePanel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GunaLinePanel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.GunaSlideLeft.SetDecoration(Me.GunaLinePanel1, Guna.UI.Animation.DecorationType.None)
        Me.GunaSlideRight.SetDecoration(Me.GunaLinePanel1, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransparent.SetDecoration(Me.GunaLinePanel1, Guna.UI.Animation.DecorationType.None)
        Me.GunaLinePanel1.LineColor = System.Drawing.Color.Black
        Me.GunaLinePanel1.LineStyle = System.Windows.Forms.BorderStyle.None
        Me.GunaLinePanel1.Location = New System.Drawing.Point(6, 317)
        Me.GunaLinePanel1.Name = "GunaLinePanel1"
        Me.GunaLinePanel1.Size = New System.Drawing.Size(286, 4)
        Me.GunaLinePanel1.TabIndex = 31
        '
        'btnSettings
        '
        Me.btnSettings.Animated = True
        Me.btnSettings.AnimationHoverSpeed = 1.0!
        Me.btnSettings.AnimationSpeed = 0.05!
        Me.btnSettings.BackColor = System.Drawing.Color.Transparent
        Me.btnSettings.BaseColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnSettings.BorderColor = System.Drawing.Color.Black
        Me.btnSettings.BorderSize = 2
        Me.btnSettings.Cursor = System.Windows.Forms.Cursors.Hand
        Me.GunaSlideRight.SetDecoration(Me.btnSettings, Guna.UI.Animation.DecorationType.None)
        Me.GunaSlideLeft.SetDecoration(Me.btnSettings, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransparent.SetDecoration(Me.btnSettings, Guna.UI.Animation.DecorationType.None)
        Me.btnSettings.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnSettings.FocusedColor = System.Drawing.Color.Empty
        Me.btnSettings.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSettings.ForeColor = System.Drawing.SystemColors.Window
        Me.btnSettings.Image = Global.WindowsApplication1.My.Resources.Resources.settings_icon
        Me.btnSettings.ImageOffsetX = 15
        Me.btnSettings.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnSettings.Location = New System.Drawing.Point(12, 695)
        Me.btnSettings.Name = "btnSettings"
        Me.btnSettings.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnSettings.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnSettings.OnHoverForeColor = System.Drawing.Color.White
        Me.btnSettings.OnHoverImage = Global.WindowsApplication1.My.Resources.Resources.settings_animated_icon_fast
        Me.btnSettings.OnPressedColor = System.Drawing.Color.Black
        Me.btnSettings.Radius = 8
        Me.btnSettings.Size = New System.Drawing.Size(272, 51)
        Me.btnSettings.TabIndex = 30
        Me.btnSettings.Text = "Settings"
        Me.btnSettings.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.btnSettings.TextOffsetX = 90
        Me.btnSettings.UseTransfarantBackground = True
        '
        'lblEmail
        '
        Me.lblEmail.AutoSize = True
        Me.lblEmail.BackColor = System.Drawing.Color.Transparent
        Me.GunaSlideRight.SetDecoration(Me.lblEmail, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransparent.SetDecoration(Me.lblEmail, Guna.UI.Animation.DecorationType.None)
        Me.GunaSlideLeft.SetDecoration(Me.lblEmail, Guna.UI.Animation.DecorationType.None)
        Me.lblEmail.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEmail.ForeColor = System.Drawing.Color.White
        Me.lblEmail.Location = New System.Drawing.Point(84, 286)
        Me.lblEmail.Name = "lblEmail"
        Me.lblEmail.Size = New System.Drawing.Size(187, 17)
        Me.lblEmail.TabIndex = 29
        Me.lblEmail.Text = "eugenealmira1234@gmail.com"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.GunaSlideRight.SetDecoration(Me.Label2, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransparent.SetDecoration(Me.Label2, Guna.UI.Animation.DecorationType.None)
        Me.GunaSlideLeft.SetDecoration(Me.Label2, Guna.UI.Animation.DecorationType.None)
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(2, 283)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(83, 21)
        Me.Label2.TabIndex = 28
        Me.Label2.Text = "Login As :"
        '
        'Guna2GradientPanel4
        '
        Me.Guna2GradientPanel4.Controls.Add(Me.btnBurger)
        Me.Guna2GradientPanel4.Controls.Add(Me.GunaGradientButton1)
        Me.GunaSlideRight.SetDecoration(Me.Guna2GradientPanel4, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransparent.SetDecoration(Me.Guna2GradientPanel4, Guna.UI.Animation.DecorationType.None)
        Me.GunaSlideLeft.SetDecoration(Me.Guna2GradientPanel4, Guna.UI.Animation.DecorationType.None)
        Me.Guna2GradientPanel4.FillColor = System.Drawing.Color.FromArgb(CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.Guna2GradientPanel4.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.Guna2GradientPanel4.Location = New System.Drawing.Point(-2, 0)
        Me.Guna2GradientPanel4.Name = "Guna2GradientPanel4"
        Me.Guna2GradientPanel4.ShadowDecoration.Parent = Me.Guna2GradientPanel4
        Me.Guna2GradientPanel4.Size = New System.Drawing.Size(300, 72)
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
        Me.GunaSlideRight.SetDecoration(Me.btnBurger, Guna.UI.Animation.DecorationType.None)
        Me.GunaSlideLeft.SetDecoration(Me.btnBurger, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransparent.SetDecoration(Me.btnBurger, Guna.UI.Animation.DecorationType.None)
        Me.btnBurger.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnBurger.FocusedColor = System.Drawing.Color.Empty
        Me.btnBurger.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBurger.ForeColor = System.Drawing.Color.White
        Me.btnBurger.Image = Global.WindowsApplication1.My.Resources.Resources.burger_menu_icon_inverted
        Me.btnBurger.ImageAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnBurger.ImageSize = New System.Drawing.Size(40, 40)
        Me.btnBurger.Location = New System.Drawing.Point(233, 6)
        Me.btnBurger.Name = "btnBurger"
        Me.btnBurger.OnHoverBaseColor = System.Drawing.Color.White
        Me.btnBurger.OnHoverBorderColor = System.Drawing.Color.White
        Me.btnBurger.OnHoverForeColor = System.Drawing.Color.White
        Me.btnBurger.OnHoverImage = Global.WindowsApplication1.My.Resources.Resources.burger_menu_icon
        Me.btnBurger.OnPressedColor = System.Drawing.Color.Black
        Me.btnBurger.Radius = 8
        Me.btnBurger.Size = New System.Drawing.Size(64, 60)
        Me.btnBurger.TabIndex = 12
        Me.btnBurger.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnBurger.TextOffsetX = 30
        Me.btnBurger.UseTransfarantBackground = True
        '
        'GunaGradientButton1
        '
        Me.GunaGradientButton1.AnimationHoverSpeed = 0.07!
        Me.GunaGradientButton1.AnimationSpeed = 0.03!
        Me.GunaGradientButton1.BaseColor1 = System.Drawing.Color.FromArgb(CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.GunaGradientButton1.BaseColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.GunaGradientButton1.BorderColor = System.Drawing.Color.Black
        Me.GunaSlideRight.SetDecoration(Me.GunaGradientButton1, Guna.UI.Animation.DecorationType.None)
        Me.GunaSlideLeft.SetDecoration(Me.GunaGradientButton1, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransparent.SetDecoration(Me.GunaGradientButton1, Guna.UI.Animation.DecorationType.None)
        Me.GunaGradientButton1.DialogResult = System.Windows.Forms.DialogResult.None
        Me.GunaGradientButton1.FocusedColor = System.Drawing.Color.Empty
        Me.GunaGradientButton1.Font = New System.Drawing.Font("Arial", 11.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaGradientButton1.ForeColor = System.Drawing.Color.White
        Me.GunaGradientButton1.Image = CType(resources.GetObject("GunaGradientButton1.Image"), System.Drawing.Image)
        Me.GunaGradientButton1.ImageSize = New System.Drawing.Size(34, 35)
        Me.GunaGradientButton1.Location = New System.Drawing.Point(0, 6)
        Me.GunaGradientButton1.Name = "GunaGradientButton1"
        Me.GunaGradientButton1.OnHoverBaseColor1 = System.Drawing.Color.FromArgb(CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.GunaGradientButton1.OnHoverBaseColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.GunaGradientButton1.OnHoverBorderColor = System.Drawing.Color.Black
        Me.GunaGradientButton1.OnHoverForeColor = System.Drawing.Color.White
        Me.GunaGradientButton1.OnHoverImage = Nothing
        Me.GunaGradientButton1.OnPressedColor = System.Drawing.Color.Black
        Me.GunaGradientButton1.Size = New System.Drawing.Size(297, 60)
        Me.GunaGradientButton1.TabIndex = 0
        Me.GunaGradientButton1.Text = "BigBike And Car Rental"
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
        Me.GunaSlideRight.SetDecoration(Me.LogoutBtn, Guna.UI.Animation.DecorationType.None)
        Me.GunaSlideLeft.SetDecoration(Me.LogoutBtn, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransparent.SetDecoration(Me.LogoutBtn, Guna.UI.Animation.DecorationType.None)
        Me.LogoutBtn.DialogResult = System.Windows.Forms.DialogResult.None
        Me.LogoutBtn.FocusedColor = System.Drawing.Color.Empty
        Me.LogoutBtn.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LogoutBtn.ForeColor = System.Drawing.SystemColors.Window
        Me.LogoutBtn.Image = CType(resources.GetObject("LogoutBtn.Image"), System.Drawing.Image)
        Me.LogoutBtn.ImageOffsetX = 45
        Me.LogoutBtn.ImageSize = New System.Drawing.Size(30, 30)
        Me.LogoutBtn.Location = New System.Drawing.Point(12, 770)
        Me.LogoutBtn.Name = "LogoutBtn"
        Me.LogoutBtn.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.LogoutBtn.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.LogoutBtn.OnHoverForeColor = System.Drawing.Color.White
        Me.LogoutBtn.OnHoverImage = Nothing
        Me.LogoutBtn.OnPressedColor = System.Drawing.Color.Black
        Me.LogoutBtn.Radius = 8
        Me.LogoutBtn.Size = New System.Drawing.Size(274, 51)
        Me.LogoutBtn.TabIndex = 10
        Me.LogoutBtn.Text = "Logout"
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
        Me.GunaSlideRight.SetDecoration(Me.ReportsBtn, Guna.UI.Animation.DecorationType.None)
        Me.GunaSlideLeft.SetDecoration(Me.ReportsBtn, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransparent.SetDecoration(Me.ReportsBtn, Guna.UI.Animation.DecorationType.None)
        Me.ReportsBtn.DialogResult = System.Windows.Forms.DialogResult.None
        Me.ReportsBtn.FocusedColor = System.Drawing.Color.Empty
        Me.ReportsBtn.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ReportsBtn.ForeColor = System.Drawing.SystemColors.Window
        Me.ReportsBtn.Image = Global.WindowsApplication1.My.Resources.Resources.report
        Me.ReportsBtn.ImageOffsetX = 15
        Me.ReportsBtn.ImageSize = New System.Drawing.Size(30, 30)
        Me.ReportsBtn.Location = New System.Drawing.Point(12, 544)
        Me.ReportsBtn.Name = "ReportsBtn"
        Me.ReportsBtn.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.ReportsBtn.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.ReportsBtn.OnHoverForeColor = System.Drawing.Color.White
        Me.ReportsBtn.OnHoverImage = Nothing
        Me.ReportsBtn.OnPressedColor = System.Drawing.Color.Black
        Me.ReportsBtn.Radius = 8
        Me.ReportsBtn.Size = New System.Drawing.Size(272, 51)
        Me.ReportsBtn.TabIndex = 7
        Me.ReportsBtn.Text = "Reports"
        Me.ReportsBtn.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.ReportsBtn.TextOffsetX = 90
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
        Me.GunaSlideRight.SetDecoration(Me.ReturnCarBtn, Guna.UI.Animation.DecorationType.None)
        Me.GunaSlideLeft.SetDecoration(Me.ReturnCarBtn, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransparent.SetDecoration(Me.ReturnCarBtn, Guna.UI.Animation.DecorationType.None)
        Me.ReturnCarBtn.DialogResult = System.Windows.Forms.DialogResult.None
        Me.ReturnCarBtn.FocusedColor = System.Drawing.Color.Empty
        Me.ReturnCarBtn.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ReturnCarBtn.ForeColor = System.Drawing.SystemColors.Window
        Me.ReturnCarBtn.Image = Global.WindowsApplication1.My.Resources.Resources.return_icon
        Me.ReturnCarBtn.ImageOffsetX = 15
        Me.ReturnCarBtn.ImageSize = New System.Drawing.Size(30, 30)
        Me.ReturnCarBtn.Location = New System.Drawing.Point(12, 492)
        Me.ReturnCarBtn.Name = "ReturnCarBtn"
        Me.ReturnCarBtn.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.ReturnCarBtn.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.ReturnCarBtn.OnHoverForeColor = System.Drawing.Color.White
        Me.ReturnCarBtn.OnHoverImage = Nothing
        Me.ReturnCarBtn.OnPressedColor = System.Drawing.Color.Black
        Me.ReturnCarBtn.Radius = 8
        Me.ReturnCarBtn.Size = New System.Drawing.Size(272, 51)
        Me.ReturnCarBtn.TabIndex = 6
        Me.ReturnCarBtn.Text = "Return Vehicle"
        Me.ReturnCarBtn.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.ReturnCarBtn.TextOffsetX = 38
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
        Me.GunaSlideRight.SetDecoration(Me.NewRentalBtn, Guna.UI.Animation.DecorationType.None)
        Me.GunaSlideLeft.SetDecoration(Me.NewRentalBtn, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransparent.SetDecoration(Me.NewRentalBtn, Guna.UI.Animation.DecorationType.None)
        Me.NewRentalBtn.DialogResult = System.Windows.Forms.DialogResult.None
        Me.NewRentalBtn.FocusedColor = System.Drawing.Color.Empty
        Me.NewRentalBtn.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NewRentalBtn.ForeColor = System.Drawing.SystemColors.Window
        Me.NewRentalBtn.Image = Global.WindowsApplication1.My.Resources.Resources.car_rental
        Me.NewRentalBtn.ImageOffsetX = 15
        Me.NewRentalBtn.ImageSize = New System.Drawing.Size(30, 30)
        Me.NewRentalBtn.Location = New System.Drawing.Point(12, 439)
        Me.NewRentalBtn.Name = "NewRentalBtn"
        Me.NewRentalBtn.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.NewRentalBtn.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.NewRentalBtn.OnHoverForeColor = System.Drawing.Color.White
        Me.NewRentalBtn.OnHoverImage = Nothing
        Me.NewRentalBtn.OnPressedColor = System.Drawing.Color.Black
        Me.NewRentalBtn.Radius = 8
        Me.NewRentalBtn.Size = New System.Drawing.Size(272, 51)
        Me.NewRentalBtn.TabIndex = 5
        Me.NewRentalBtn.Text = "New Rental"
        Me.NewRentalBtn.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.NewRentalBtn.TextOffsetX = 64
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
        Me.GunaSlideRight.SetDecoration(Me.VehiclesBtn, Guna.UI.Animation.DecorationType.None)
        Me.GunaSlideLeft.SetDecoration(Me.VehiclesBtn, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransparent.SetDecoration(Me.VehiclesBtn, Guna.UI.Animation.DecorationType.None)
        Me.VehiclesBtn.DialogResult = System.Windows.Forms.DialogResult.None
        Me.VehiclesBtn.FocusedColor = System.Drawing.Color.Empty
        Me.VehiclesBtn.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.VehiclesBtn.ForeColor = System.Drawing.SystemColors.Window
        Me.VehiclesBtn.Image = Global.WindowsApplication1.My.Resources.Resources.car
        Me.VehiclesBtn.ImageOffsetX = 10
        Me.VehiclesBtn.ImageSize = New System.Drawing.Size(40, 40)
        Me.VehiclesBtn.Location = New System.Drawing.Point(12, 385)
        Me.VehiclesBtn.Name = "VehiclesBtn"
        Me.VehiclesBtn.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.VehiclesBtn.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.VehiclesBtn.OnHoverForeColor = System.Drawing.Color.White
        Me.VehiclesBtn.OnHoverImage = Nothing
        Me.VehiclesBtn.OnPressedColor = System.Drawing.Color.Black
        Me.VehiclesBtn.Radius = 8
        Me.VehiclesBtn.Size = New System.Drawing.Size(272, 51)
        Me.VehiclesBtn.TabIndex = 3
        Me.VehiclesBtn.Text = "Vehicles"
        Me.VehiclesBtn.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.VehiclesBtn.TextOffsetX = 85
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
        Me.GunaSlideRight.SetDecoration(Me.DashboardBtn, Guna.UI.Animation.DecorationType.None)
        Me.GunaSlideLeft.SetDecoration(Me.DashboardBtn, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransparent.SetDecoration(Me.DashboardBtn, Guna.UI.Animation.DecorationType.None)
        Me.DashboardBtn.DialogResult = System.Windows.Forms.DialogResult.None
        Me.DashboardBtn.FocusedColor = System.Drawing.Color.Empty
        Me.DashboardBtn.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DashboardBtn.ForeColor = System.Drawing.Color.White
        Me.DashboardBtn.Image = Global.WindowsApplication1.My.Resources.Resources.dashboard
        Me.DashboardBtn.ImageOffsetX = 15
        Me.DashboardBtn.ImageSize = New System.Drawing.Size(25, 25)
        Me.DashboardBtn.Location = New System.Drawing.Point(12, 332)
        Me.DashboardBtn.Name = "DashboardBtn"
        Me.DashboardBtn.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.DashboardBtn.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.DashboardBtn.OnHoverForeColor = System.Drawing.Color.White
        Me.DashboardBtn.OnHoverImage = Nothing
        Me.DashboardBtn.OnPressedColor = System.Drawing.Color.Black
        Me.DashboardBtn.Radius = 8
        Me.DashboardBtn.Size = New System.Drawing.Size(274, 51)
        Me.DashboardBtn.TabIndex = 2
        Me.DashboardBtn.Text = "Dashboard"
        Me.DashboardBtn.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.DashboardBtn.TextOffsetX = 68
        '
        'Guna2ControlBox2
        '
        Me.Guna2ControlBox2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2ControlBox2.BorderRadius = 5
        Me.Guna2ControlBox2.CustomIconSize = 15.0!
        Me.GunaSlideRight.SetDecoration(Me.Guna2ControlBox2, Guna.UI.Animation.DecorationType.None)
        Me.GunaSlideLeft.SetDecoration(Me.Guna2ControlBox2, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransparent.SetDecoration(Me.Guna2ControlBox2, Guna.UI.Animation.DecorationType.None)
        Me.Guna2ControlBox2.FillColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2ControlBox2.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(254, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(2, Byte), Integer))
        Me.Guna2ControlBox2.HoverState.Parent = Me.Guna2ControlBox2
        Me.Guna2ControlBox2.IconColor = System.Drawing.Color.White
        Me.Guna2ControlBox2.Location = New System.Drawing.Point(1324, 7)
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
        Me.GunaSlideRight.SetDecoration(Me.Guna2ControlBox1, Guna.UI.Animation.DecorationType.None)
        Me.GunaSlideLeft.SetDecoration(Me.Guna2ControlBox1, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransparent.SetDecoration(Me.Guna2ControlBox1, Guna.UI.Animation.DecorationType.None)
        Me.Guna2ControlBox1.Enabled = False
        Me.Guna2ControlBox1.FillColor = System.Drawing.Color.FromArgb(CType(CType(74, Byte), Integer), CType(CType(81, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.Guna2ControlBox1.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(115, Byte), Integer), CType(CType(127, Byte), Integer))
        Me.Guna2ControlBox1.HoverState.Parent = Me.Guna2ControlBox1
        Me.Guna2ControlBox1.IconColor = System.Drawing.Color.White
        Me.Guna2ControlBox1.Location = New System.Drawing.Point(1280, 7)
        Me.Guna2ControlBox1.Name = "Guna2ControlBox1"
        Me.Guna2ControlBox1.ShadowDecoration.Parent = Me.Guna2ControlBox1
        Me.Guna2ControlBox1.Size = New System.Drawing.Size(38, 29)
        Me.Guna2ControlBox1.TabIndex = 11
        '
        'Guna2ControlBox3
        '
        Me.Guna2ControlBox3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2ControlBox3.BorderRadius = 5
        Me.Guna2ControlBox3.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MinimizeBox
        Me.Guna2ControlBox3.CustomIconSize = 15.0!
        Me.GunaSlideRight.SetDecoration(Me.Guna2ControlBox3, Guna.UI.Animation.DecorationType.None)
        Me.GunaSlideLeft.SetDecoration(Me.Guna2ControlBox3, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransparent.SetDecoration(Me.Guna2ControlBox3, Guna.UI.Animation.DecorationType.None)
        Me.Guna2ControlBox3.FillColor = System.Drawing.Color.FromArgb(CType(CType(74, Byte), Integer), CType(CType(81, Byte), Integer), CType(CType(89, Byte), Integer))
        Me.Guna2ControlBox3.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(115, Byte), Integer), CType(CType(127, Byte), Integer))
        Me.Guna2ControlBox3.HoverState.Parent = Me.Guna2ControlBox3
        Me.Guna2ControlBox3.IconColor = System.Drawing.Color.White
        Me.Guna2ControlBox3.Location = New System.Drawing.Point(1236, 7)
        Me.Guna2ControlBox3.Name = "Guna2ControlBox3"
        Me.Guna2ControlBox3.ShadowDecoration.Parent = Me.Guna2ControlBox3
        Me.Guna2ControlBox3.Size = New System.Drawing.Size(38, 29)
        Me.Guna2ControlBox3.TabIndex = 11
        '
        'windowControl
        '
        Me.windowControl.Controls.Add(Me.lblDateAndTimeFull)
        Me.windowControl.Controls.Add(Me.Guna2ControlBox3)
        Me.windowControl.Controls.Add(Me.Guna2ControlBox2)
        Me.windowControl.Controls.Add(Me.Guna2ControlBox1)
        Me.GunaSlideRight.SetDecoration(Me.windowControl, Guna.UI.Animation.DecorationType.None)
        Me.GunaSlideLeft.SetDecoration(Me.windowControl, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransparent.SetDecoration(Me.windowControl, Guna.UI.Animation.DecorationType.None)
        Me.windowControl.Location = New System.Drawing.Point(-2, 2)
        Me.windowControl.Name = "windowControl"
        Me.windowControl.ShadowDecoration.Parent = Me.windowControl
        Me.windowControl.Size = New System.Drawing.Size(1371, 43)
        Me.windowControl.TabIndex = 12
        '
        'lblDateAndTimeFull
        '
        Me.lblDateAndTimeFull.AutoSize = True
        Me.lblDateAndTimeFull.BackColor = System.Drawing.Color.Transparent
        Me.GunaSlideRight.SetDecoration(Me.lblDateAndTimeFull, Guna.UI.Animation.DecorationType.None)
        Me.GunaTransparent.SetDecoration(Me.lblDateAndTimeFull, Guna.UI.Animation.DecorationType.None)
        Me.GunaSlideLeft.SetDecoration(Me.lblDateAndTimeFull, Guna.UI.Animation.DecorationType.None)
        Me.lblDateAndTimeFull.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDateAndTimeFull.ForeColor = System.Drawing.Color.White
        Me.lblDateAndTimeFull.Location = New System.Drawing.Point(550, 7)
        Me.lblDateAndTimeFull.Name = "lblDateAndTimeFull"
        Me.lblDateAndTimeFull.Size = New System.Drawing.Size(280, 25)
        Me.lblDateAndTimeFull.TabIndex = 31
        Me.lblDateAndTimeFull.Text = "MMMM dd, yyyy - hh:mm:ss tt"
        '
        'GunaTransparent
        '
        Me.GunaTransparent.AnimationType = Guna.UI.Animation.AnimationType.Transparent
        Me.GunaTransparent.Cursor = Nothing
        Animation2.AnimateOnlyDifferences = True
        Animation2.BlindCoeff = CType(resources.GetObject("Animation2.BlindCoeff"), System.Drawing.PointF)
        Animation2.LeafCoeff = 0.0!
        Animation2.MaxTime = 1.0!
        Animation2.MinTime = 0.0!
        Animation2.MosaicCoeff = CType(resources.GetObject("Animation2.MosaicCoeff"), System.Drawing.PointF)
        Animation2.MosaicShift = CType(resources.GetObject("Animation2.MosaicShift"), System.Drawing.PointF)
        Animation2.MosaicSize = 0
        Animation2.Padding = New System.Windows.Forms.Padding(0)
        Animation2.RotateCoeff = 0.0!
        Animation2.RotateLimit = 0.0!
        Animation2.ScaleCoeff = CType(resources.GetObject("Animation2.ScaleCoeff"), System.Drawing.PointF)
        Animation2.SlideCoeff = CType(resources.GetObject("Animation2.SlideCoeff"), System.Drawing.PointF)
        Animation2.TimeCoeff = 0.0!
        Animation2.TransparencyCoeff = 1.0!
        Me.GunaTransparent.DefaultAnimation = Animation2
        Me.GunaTransparent.Interval = 16
        Me.GunaTransparent.MaxAnimationTime = 500
        Me.GunaTransparent.TimeStep = 0.1!
        '
        'GunaSlideRight
        '
        Me.GunaSlideRight.AnimationType = Guna.UI.Animation.AnimationType.HorizSlide
        Me.GunaSlideRight.Cursor = Nothing
        Animation1.AnimateOnlyDifferences = True
        Animation1.BlindCoeff = CType(resources.GetObject("Animation1.BlindCoeff"), System.Drawing.PointF)
        Animation1.LeafCoeff = 0.0!
        Animation1.MaxTime = 1.0!
        Animation1.MinTime = 0.0!
        Animation1.MosaicCoeff = CType(resources.GetObject("Animation1.MosaicCoeff"), System.Drawing.PointF)
        Animation1.MosaicShift = CType(resources.GetObject("Animation1.MosaicShift"), System.Drawing.PointF)
        Animation1.MosaicSize = 0
        Animation1.Padding = New System.Windows.Forms.Padding(0)
        Animation1.RotateCoeff = 0.0!
        Animation1.RotateLimit = 0.0!
        Animation1.ScaleCoeff = CType(resources.GetObject("Animation1.ScaleCoeff"), System.Drawing.PointF)
        Animation1.SlideCoeff = CType(resources.GetObject("Animation1.SlideCoeff"), System.Drawing.PointF)
        Animation1.TimeCoeff = 0.0!
        Animation1.TransparencyCoeff = 0.0!
        Me.GunaSlideRight.DefaultAnimation = Animation1
        Me.GunaSlideRight.Interval = 32
        Me.GunaSlideRight.MaxAnimationTime = 500
        Me.GunaSlideRight.TimeStep = 0.1!
        '
        'Main
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Black
        Me.ClientSize = New System.Drawing.Size(1370, 832)
        Me.Controls.Add(Me.btnMainPanel)
        Me.Controls.Add(Me.MainPanel)
        Me.Controls.Add(Me.windowControl)
        Me.GunaTransparent.SetDecoration(Me, Guna.UI.Animation.DecorationType.None)
        Me.GunaSlideLeft.SetDecoration(Me, Guna.UI.Animation.DecorationType.None)
        Me.GunaSlideRight.SetDecoration(Me, Guna.UI.Animation.DecorationType.None)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Location = New System.Drawing.Point(720, 0)
        Me.Name = "Main"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Main"
        Me.Guna2GradientPanel1.ResumeLayout(False)
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.btnMainPanel.ResumeLayout(False)
        Me.btnMainPanel.PerformLayout()
        Me.Guna2GradientPanel4.ResumeLayout(False)
        Me.windowControl.ResumeLayout(False)
        Me.windowControl.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MainPanel As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents frameTimer As System.Windows.Forms.Timer
    Friend WithEvents GunaSlideLeft As Guna.UI.WinForms.GunaTransition
    Friend WithEvents Guna2GradientPanel3 As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents DashboardBtn As Guna.UI.WinForms.GunaButton
    Friend WithEvents VehiclesBtn As Guna.UI.WinForms.GunaButton
    Friend WithEvents NewRentalBtn As Guna.UI.WinForms.GunaButton
    Friend WithEvents ReturnCarBtn As Guna.UI.WinForms.GunaButton
    Friend WithEvents ReportsBtn As Guna.UI.WinForms.GunaButton
    Friend WithEvents Guna2GradientPanel1 As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents picLogo As System.Windows.Forms.PictureBox
    Friend WithEvents LogoutBtn As Guna.UI.WinForms.GunaButton
    Friend WithEvents btnMainPanel As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents Guna2ControlBox2 As Guna.UI2.WinForms.Guna2ControlBox
    Friend WithEvents Guna2ControlBox1 As Guna.UI2.WinForms.Guna2ControlBox
    Friend WithEvents Guna2ControlBox3 As Guna.UI2.WinForms.Guna2ControlBox
    Friend WithEvents windowControl As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents Guna2GradientPanel4 As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents btnBurger As Guna.UI.WinForms.GunaButton
    Friend WithEvents GunaGradientButton1 As Guna.UI.WinForms.GunaGradientButton
    Friend WithEvents GunaSlideRight As Guna.UI.WinForms.GunaTransition
    Friend WithEvents GunaTransparent As Guna.UI.WinForms.GunaTransition
    Friend WithEvents lblEmail As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents btnSettings As Guna.UI.WinForms.GunaButton
    Friend WithEvents lblDateAndTimeFull As System.Windows.Forms.Label
    Friend WithEvents GunaLinePanel1 As Guna.UI.WinForms.GunaLinePanel
    Friend WithEvents GunaLinePanel2 As Guna.UI.WinForms.GunaLinePanel
    Friend WithEvents lblName As System.Windows.Forms.Label
    Friend WithEvents RecycleBin As Guna.UI.WinForms.GunaButton
    Friend WithEvents btnNotification As Guna.UI2.WinForms.Guna2CircleButton
End Class
