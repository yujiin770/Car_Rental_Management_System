<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class LoginForm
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(LoginForm))
        Me.lblTag = New System.Windows.Forms.Label()
        Me.PasswordTextBox = New Guna.UI.WinForms.GunaTextBox()
        Me.UserNameTextBox = New Guna.UI.WinForms.GunaTextBox()
        Me.lblLogin = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.panelMain = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.lblTerms = New System.Windows.Forms.Label()
        Me.checkTermsAndCondition = New Guna.UI2.WinForms.Guna2CustomCheckBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GunaLabel1 = New Guna.UI.WinForms.GunaLabel()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.SignInButton = New Guna.UI.WinForms.GunaButton()
        Me.passwordIcon = New Guna.UI.WinForms.GunaButton()
        Me.GunaButton2 = New Guna.UI.WinForms.GunaButton()
        Me.Guna2GradientPanel3 = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.loadingProgress = New Guna.UI2.WinForms.Guna2WinProgressIndicator()
        Me.lblWarning = New Guna.UI.WinForms.GunaLabel()
        Me.GunaLabel2 = New Guna.UI.WinForms.GunaLabel()
        Me.picPasswordToggle = New Guna.UI.WinForms.GunaPictureBox()
        Me.Guna2GradientPanel1 = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.Guna2GradientPanel2 = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.lblMode = New Guna.UI.WinForms.GunaLabel()
        Me.windowControl = New Guna.UI2.WinForms.Guna2Panel()
        Me.Guna2PictureBox1 = New Guna.UI2.WinForms.Guna2PictureBox()
        Me.lblTopBarIndicator = New Guna.UI.WinForms.GunaLabel()
        Me.Guna2ControlBox3 = New Guna.UI2.WinForms.Guna2ControlBox()
        Me.Guna2ControlBox2 = New Guna.UI2.WinForms.Guna2ControlBox()
        Me.Guna2ControlBox1 = New Guna.UI2.WinForms.Guna2ControlBox()
        Me.PicLogo = New System.Windows.Forms.PictureBox()
        Me.panelMain.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Guna2GradientPanel3.SuspendLayout()
        CType(Me.picPasswordToggle, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Guna2GradientPanel2.SuspendLayout()
        Me.windowControl.SuspendLayout()
        CType(Me.Guna2PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PicLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblTag
        '
        Me.lblTag.BackColor = System.Drawing.Color.Transparent
        Me.lblTag.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTag.ForeColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.lblTag.Location = New System.Drawing.Point(75, 591)
        Me.lblTag.Name = "lblTag"
        Me.lblTag.Size = New System.Drawing.Size(441, 112)
        Me.lblTag.TabIndex = 2
        Me.lblTag.Text = "Your trusted partner for premium vehicle rentals and exceptional service"
        Me.lblTag.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'PasswordTextBox
        '
        Me.PasswordTextBox.BackColor = System.Drawing.Color.Transparent
        Me.PasswordTextBox.BaseColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.PasswordTextBox.BorderColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.PasswordTextBox.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.PasswordTextBox.FocusedBaseColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.PasswordTextBox.FocusedBorderColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(5, Byte), Integer), CType(CType(5, Byte), Integer))
        Me.PasswordTextBox.FocusedForeColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.PasswordTextBox.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PasswordTextBox.ForeColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.PasswordTextBox.Location = New System.Drawing.Point(32, 229)
        Me.PasswordTextBox.Name = "PasswordTextBox"
        Me.PasswordTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.PasswordTextBox.Radius = 5
        Me.PasswordTextBox.SelectedText = ""
        Me.PasswordTextBox.Size = New System.Drawing.Size(470, 46)
        Me.PasswordTextBox.TabIndex = 11
        Me.PasswordTextBox.TextOffsetX = 75
        '
        'UserNameTextBox
        '
        Me.UserNameTextBox.BackColor = System.Drawing.Color.Transparent
        Me.UserNameTextBox.BaseColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.UserNameTextBox.BorderColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.UserNameTextBox.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.UserNameTextBox.FocusedBaseColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.UserNameTextBox.FocusedBorderColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(5, Byte), Integer), CType(CType(5, Byte), Integer))
        Me.UserNameTextBox.FocusedForeColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.UserNameTextBox.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UserNameTextBox.ForeColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.UserNameTextBox.Location = New System.Drawing.Point(32, 129)
        Me.UserNameTextBox.Name = "UserNameTextBox"
        Me.UserNameTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.UserNameTextBox.Radius = 5
        Me.UserNameTextBox.SelectedText = ""
        Me.UserNameTextBox.Size = New System.Drawing.Size(470, 46)
        Me.UserNameTextBox.TabIndex = 10
        Me.UserNameTextBox.TextOffsetX = 75
        '
        'lblLogin
        '
        Me.lblLogin.AutoSize = True
        Me.lblLogin.BackColor = System.Drawing.Color.Transparent
        Me.lblLogin.Font = New System.Drawing.Font("Arial Narrow", 12.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLogin.ForeColor = System.Drawing.Color.FromArgb(CType(CType(254, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(2, Byte), Integer))
        Me.lblLogin.Location = New System.Drawing.Point(364, 287)
        Me.lblLogin.Name = "lblLogin"
        Me.lblLogin.Size = New System.Drawing.Size(138, 22)
        Me.lblLogin.TabIndex = 9
        Me.lblLogin.Text = "Forgot Password?"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.White
        Me.Label6.Location = New System.Drawing.Point(28, 194)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(103, 22)
        Me.Label6.TabIndex = 8
        Me.Label6.Text = "Password"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.White
        Me.Label4.Location = New System.Drawing.Point(28, 94)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(143, 22)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Email Address"
        '
        'panelMain
        '
        Me.panelMain.BackColor = System.Drawing.Color.Transparent
        Me.panelMain.BorderColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.panelMain.BorderRadius = 50
        Me.panelMain.BorderThickness = 4
        Me.panelMain.Controls.Add(Me.lblTerms)
        Me.panelMain.Controls.Add(Me.checkTermsAndCondition)
        Me.panelMain.Controls.Add(Me.Label1)
        Me.panelMain.Controls.Add(Me.GunaLabel1)
        Me.panelMain.Controls.Add(Me.PictureBox2)
        Me.panelMain.Controls.Add(Me.SignInButton)
        Me.panelMain.Controls.Add(Me.passwordIcon)
        Me.panelMain.Controls.Add(Me.GunaButton2)
        Me.panelMain.Controls.Add(Me.Guna2GradientPanel3)
        Me.panelMain.Enabled = False
        Me.panelMain.FillColor = System.Drawing.Color.FromArgb(CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.panelMain.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.panelMain.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal
        Me.panelMain.Location = New System.Drawing.Point(589, 43)
        Me.panelMain.Name = "panelMain"
        Me.panelMain.ShadowDecoration.BorderRadius = 12
        Me.panelMain.ShadowDecoration.Parent = Me.panelMain
        Me.panelMain.Size = New System.Drawing.Size(675, 817)
        Me.panelMain.TabIndex = 19
        '
        'lblTerms
        '
        Me.lblTerms.AutoSize = True
        Me.lblTerms.BackColor = System.Drawing.Color.Transparent
        Me.lblTerms.Font = New System.Drawing.Font("Arial Narrow", 12.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTerms.ForeColor = System.Drawing.Color.Red
        Me.lblTerms.Location = New System.Drawing.Point(382, 746)
        Me.lblTerms.Name = "lblTerms"
        Me.lblTerms.Size = New System.Drawing.Size(167, 22)
        Me.lblTerms.TabIndex = 1012
        Me.lblTerms.Text = "Terms and Conditions."
        '
        'checkTermsAndCondition
        '
        Me.checkTermsAndCondition.Checked = True
        Me.checkTermsAndCondition.CheckedState.BorderColor = System.Drawing.Color.Maroon
        Me.checkTermsAndCondition.CheckedState.BorderRadius = 2
        Me.checkTermsAndCondition.CheckedState.BorderThickness = 0
        Me.checkTermsAndCondition.CheckedState.FillColor = System.Drawing.Color.Maroon
        Me.checkTermsAndCondition.CheckedState.Parent = Me.checkTermsAndCondition
        Me.checkTermsAndCondition.CheckState = System.Windows.Forms.CheckState.Checked
        Me.checkTermsAndCondition.Location = New System.Drawing.Point(134, 743)
        Me.checkTermsAndCondition.Name = "checkTermsAndCondition"
        Me.checkTermsAndCondition.ShadowDecoration.Parent = Me.checkTermsAndCondition
        Me.checkTermsAndCondition.Size = New System.Drawing.Size(25, 25)
        Me.checkTermsAndCondition.TabIndex = 1011
        Me.checkTermsAndCondition.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(137, Byte), Integer), CType(CType(149, Byte), Integer))
        Me.checkTermsAndCondition.UncheckedState.BorderRadius = 2
        Me.checkTermsAndCondition.UncheckedState.BorderThickness = 0
        Me.checkTermsAndCondition.UncheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(137, Byte), Integer), CType(CType(149, Byte), Integer))
        Me.checkTermsAndCondition.UncheckedState.Parent = Me.checkTermsAndCondition
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Arial Narrow", 12.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(163, 745)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(225, 22)
        Me.Label1.TabIndex = 26
        Me.Label1.Text = "By logging in, you agree to our"
        '
        'GunaLabel1
        '
        Me.GunaLabel1.AutoSize = True
        Me.GunaLabel1.Font = New System.Drawing.Font("Arial", 36.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle))
        Me.GunaLabel1.ForeColor = System.Drawing.Color.White
        Me.GunaLabel1.Location = New System.Drawing.Point(85, 227)
        Me.GunaLabel1.Name = "GunaLabel1"
        Me.GunaLabel1.Size = New System.Drawing.Size(499, 55)
        Me.GunaLabel1.TabIndex = 19
        Me.GunaLabel1.Text = "Bigbike && Car Rental"
        '
        'PictureBox2
        '
        Me.PictureBox2.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), System.Drawing.Image)
        Me.PictureBox2.Location = New System.Drawing.Point(222, 29)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(254, 195)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox2.TabIndex = 15
        Me.PictureBox2.TabStop = False
        '
        'SignInButton
        '
        Me.SignInButton.Animated = True
        Me.SignInButton.AnimationHoverSpeed = 1.0!
        Me.SignInButton.AnimationSpeed = 1.0!
        Me.SignInButton.BackColor = System.Drawing.Color.Transparent
        Me.SignInButton.BaseColor = System.Drawing.Color.FromArgb(CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.SignInButton.BorderColor = System.Drawing.Color.FromArgb(CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.SignInButton.BorderSize = 2
        Me.SignInButton.Cursor = System.Windows.Forms.Cursors.Hand
        Me.SignInButton.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.SignInButton.FocusedColor = System.Drawing.Color.Empty
        Me.SignInButton.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SignInButton.ForeColor = System.Drawing.Color.White
        Me.SignInButton.Image = CType(resources.GetObject("SignInButton.Image"), System.Drawing.Image)
        Me.SignInButton.ImageSize = New System.Drawing.Size(0, 0)
        Me.SignInButton.Location = New System.Drawing.Point(104, 683)
        Me.SignInButton.Name = "SignInButton"
        Me.SignInButton.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.SignInButton.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.SignInButton.OnHoverForeColor = System.Drawing.Color.WhiteSmoke
        Me.SignInButton.OnHoverImage = Nothing
        Me.SignInButton.OnPressedColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.SignInButton.OnPressedDepth = 50
        Me.SignInButton.Radius = 10
        Me.SignInButton.Size = New System.Drawing.Size(470, 46)
        Me.SignInButton.TabIndex = 7
        Me.SignInButton.Text = "Sign In"
        Me.SignInButton.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.SignInButton.UseTransfarantBackground = True
        '
        'passwordIcon
        '
        Me.passwordIcon.AnimationHoverSpeed = 0.07!
        Me.passwordIcon.AnimationSpeed = 0.03!
        Me.passwordIcon.BackColor = System.Drawing.SystemColors.WindowFrame
        Me.passwordIcon.BaseColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.passwordIcon.BorderColor = System.Drawing.Color.Black
        Me.passwordIcon.DialogResult = System.Windows.Forms.DialogResult.None
        Me.passwordIcon.FocusedColor = System.Drawing.Color.Empty
        Me.passwordIcon.Font = New System.Drawing.Font("Arial", 12.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.passwordIcon.ForeColor = System.Drawing.Color.White
        Me.passwordIcon.Image = CType(resources.GetObject("passwordIcon.Image"), System.Drawing.Image)
        Me.passwordIcon.ImageAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.passwordIcon.ImageSize = New System.Drawing.Size(30, 30)
        Me.passwordIcon.Location = New System.Drawing.Point(124, 560)
        Me.passwordIcon.Name = "passwordIcon"
        Me.passwordIcon.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.passwordIcon.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.passwordIcon.OnHoverForeColor = System.Drawing.Color.White
        Me.passwordIcon.OnHoverImage = Nothing
        Me.passwordIcon.OnPressedColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.passwordIcon.Size = New System.Drawing.Size(36, 28)
        Me.passwordIcon.TabIndex = 13
        Me.passwordIcon.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'GunaButton2
        '
        Me.GunaButton2.AnimationHoverSpeed = 0.07!
        Me.GunaButton2.AnimationSpeed = 0.03!
        Me.GunaButton2.BackColor = System.Drawing.Color.Transparent
        Me.GunaButton2.BaseColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.GunaButton2.BorderColor = System.Drawing.Color.Black
        Me.GunaButton2.DialogResult = System.Windows.Forms.DialogResult.None
        Me.GunaButton2.FocusedColor = System.Drawing.Color.Empty
        Me.GunaButton2.Font = New System.Drawing.Font("Arial", 12.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaButton2.ForeColor = System.Drawing.Color.White
        Me.GunaButton2.Image = CType(resources.GetObject("GunaButton2.Image"), System.Drawing.Image)
        Me.GunaButton2.ImageAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.GunaButton2.ImageSize = New System.Drawing.Size(30, 30)
        Me.GunaButton2.Location = New System.Drawing.Point(125, 458)
        Me.GunaButton2.Name = "GunaButton2"
        Me.GunaButton2.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.GunaButton2.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.GunaButton2.OnHoverForeColor = System.Drawing.Color.White
        Me.GunaButton2.OnHoverImage = Nothing
        Me.GunaButton2.OnPressedColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.GunaButton2.Size = New System.Drawing.Size(36, 31)
        Me.GunaButton2.TabIndex = 12
        Me.GunaButton2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Guna2GradientPanel3
        '
        Me.Guna2GradientPanel3.BackColor = System.Drawing.Color.Transparent
        Me.Guna2GradientPanel3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.Guna2GradientPanel3.BorderRadius = 25
        Me.Guna2GradientPanel3.BorderThickness = 2
        Me.Guna2GradientPanel3.Controls.Add(Me.loadingProgress)
        Me.Guna2GradientPanel3.Controls.Add(Me.lblWarning)
        Me.Guna2GradientPanel3.Controls.Add(Me.GunaLabel2)
        Me.Guna2GradientPanel3.Controls.Add(Me.UserNameTextBox)
        Me.Guna2GradientPanel3.Controls.Add(Me.picPasswordToggle)
        Me.Guna2GradientPanel3.Controls.Add(Me.PasswordTextBox)
        Me.Guna2GradientPanel3.Controls.Add(Me.lblLogin)
        Me.Guna2GradientPanel3.Controls.Add(Me.Label6)
        Me.Guna2GradientPanel3.Controls.Add(Me.Label4)
        Me.Guna2GradientPanel3.FillColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Guna2GradientPanel3.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.Guna2GradientPanel3.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Guna2GradientPanel3.Location = New System.Drawing.Point(70, 323)
        Me.Guna2GradientPanel3.Name = "Guna2GradientPanel3"
        Me.Guna2GradientPanel3.ShadowDecoration.BorderRadius = 12
        Me.Guna2GradientPanel3.ShadowDecoration.Parent = Me.Guna2GradientPanel3
        Me.Guna2GradientPanel3.Size = New System.Drawing.Size(527, 331)
        Me.Guna2GradientPanel3.TabIndex = 28
        '
        'loadingProgress
        '
        Me.loadingProgress.AnimationSpeed = 79
        Me.loadingProgress.AutoStart = True
        Me.loadingProgress.CircleSize = 2.0!
        Me.loadingProgress.Location = New System.Drawing.Point(207, 149)
        Me.loadingProgress.Name = "loadingProgress"
        Me.loadingProgress.NumberOfCircles = 9
        Me.loadingProgress.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(254, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(2, Byte), Integer))
        Me.loadingProgress.Size = New System.Drawing.Size(114, 114)
        Me.loadingProgress.TabIndex = 25
        Me.loadingProgress.UseTransparentBackground = True
        Me.loadingProgress.Visible = False
        '
        'lblWarning
        '
        Me.lblWarning.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblWarning.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblWarning.ForeColor = System.Drawing.Color.FromArgb(CType(CType(254, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(2, Byte), Integer))
        Me.lblWarning.Location = New System.Drawing.Point(3, 43)
        Me.lblWarning.Name = "lblWarning"
        Me.lblWarning.Size = New System.Drawing.Size(521, 51)
        Me.lblWarning.TabIndex = 20
        Me.lblWarning.Text = "(Warning Message)"
        Me.lblWarning.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblWarning.Visible = False
        '
        'GunaLabel2
        '
        Me.GunaLabel2.AutoSize = True
        Me.GunaLabel2.Font = New System.Drawing.Font("Arial", 18.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaLabel2.ForeColor = System.Drawing.Color.White
        Me.GunaLabel2.Location = New System.Drawing.Point(221, 15)
        Me.GunaLabel2.Name = "GunaLabel2"
        Me.GunaLabel2.Size = New System.Drawing.Size(88, 28)
        Me.GunaLabel2.TabIndex = 24
        Me.GunaLabel2.Text = "LOGIN"
        '
        'picPasswordToggle
        '
        Me.picPasswordToggle.BackColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.picPasswordToggle.BaseColor = System.Drawing.Color.Transparent
        Me.picPasswordToggle.Image = CType(resources.GetObject("picPasswordToggle.Image"), System.Drawing.Image)
        Me.picPasswordToggle.Location = New System.Drawing.Point(452, 234)
        Me.picPasswordToggle.Name = "picPasswordToggle"
        Me.picPasswordToggle.Size = New System.Drawing.Size(46, 37)
        Me.picPasswordToggle.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picPasswordToggle.TabIndex = 23
        Me.picPasswordToggle.TabStop = False
        '
        'Guna2GradientPanel1
        '
        Me.Guna2GradientPanel1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2GradientPanel1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.Guna2GradientPanel1.BorderRadius = 25
        Me.Guna2GradientPanel1.BorderThickness = 2
        Me.Guna2GradientPanel1.Enabled = False
        Me.Guna2GradientPanel1.FillColor = System.Drawing.Color.FromArgb(CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.Guna2GradientPanel1.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.Guna2GradientPanel1.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal
        Me.Guna2GradientPanel1.Location = New System.Drawing.Point(77, 11)
        Me.Guna2GradientPanel1.Name = "Guna2GradientPanel1"
        Me.Guna2GradientPanel1.ShadowDecoration.BorderRadius = 12
        Me.Guna2GradientPanel1.ShadowDecoration.Parent = Me.Guna2GradientPanel1
        Me.Guna2GradientPanel1.Size = New System.Drawing.Size(440, 79)
        Me.Guna2GradientPanel1.TabIndex = 26
        '
        'Guna2GradientPanel2
        '
        Me.Guna2GradientPanel2.BackColor = System.Drawing.Color.Transparent
        Me.Guna2GradientPanel2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.Guna2GradientPanel2.BorderRadius = 25
        Me.Guna2GradientPanel2.BorderThickness = 2
        Me.Guna2GradientPanel2.Controls.Add(Me.lblMode)
        Me.Guna2GradientPanel2.Enabled = False
        Me.Guna2GradientPanel2.FillColor = System.Drawing.Color.FromArgb(CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.Guna2GradientPanel2.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.Guna2GradientPanel2.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal
        Me.Guna2GradientPanel2.Location = New System.Drawing.Point(76, 811)
        Me.Guna2GradientPanel2.Name = "Guna2GradientPanel2"
        Me.Guna2GradientPanel2.ShadowDecoration.BorderRadius = 12
        Me.Guna2GradientPanel2.ShadowDecoration.Parent = Me.Guna2GradientPanel2
        Me.Guna2GradientPanel2.Size = New System.Drawing.Size(440, 79)
        Me.Guna2GradientPanel2.TabIndex = 27
        '
        'lblMode
        '
        Me.lblMode.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblMode.Font = New System.Drawing.Font("Arial", 20.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMode.ForeColor = System.Drawing.Color.Gray
        Me.lblMode.Location = New System.Drawing.Point(-1, 0)
        Me.lblMode.Name = "lblMode"
        Me.lblMode.Size = New System.Drawing.Size(441, 55)
        Me.lblMode.TabIndex = 29
        Me.lblMode.Text = "Online/Offline Mode"
        Me.lblMode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblMode.UseWaitCursor = True
        '
        'windowControl
        '
        Me.windowControl.BackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.windowControl.Controls.Add(Me.Guna2PictureBox1)
        Me.windowControl.Controls.Add(Me.lblTopBarIndicator)
        Me.windowControl.Controls.Add(Me.Guna2ControlBox3)
        Me.windowControl.Controls.Add(Me.Guna2ControlBox2)
        Me.windowControl.Controls.Add(Me.Guna2ControlBox1)
        Me.windowControl.Dock = System.Windows.Forms.DockStyle.Top
        Me.windowControl.Location = New System.Drawing.Point(0, 0)
        Me.windowControl.Name = "windowControl"
        Me.windowControl.ShadowDecoration.Parent = Me.windowControl
        Me.windowControl.Size = New System.Drawing.Size(1264, 43)
        Me.windowControl.TabIndex = 29
        '
        'Guna2PictureBox1
        '
        Me.Guna2PictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2PictureBox1.Image = Global.WindowsApplication1.My.Resources.Resources.CM_Transparent
        Me.Guna2PictureBox1.Location = New System.Drawing.Point(9, 4)
        Me.Guna2PictureBox1.Name = "Guna2PictureBox1"
        Me.Guna2PictureBox1.ShadowDecoration.Parent = Me.Guna2PictureBox1
        Me.Guna2PictureBox1.Size = New System.Drawing.Size(42, 36)
        Me.Guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.Guna2PictureBox1.TabIndex = 61
        Me.Guna2PictureBox1.TabStop = False
        '
        'lblTopBarIndicator
        '
        Me.lblTopBarIndicator.AutoSize = True
        Me.lblTopBarIndicator.BackColor = System.Drawing.Color.Transparent
        Me.lblTopBarIndicator.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTopBarIndicator.ForeColor = System.Drawing.Color.White
        Me.lblTopBarIndicator.Location = New System.Drawing.Point(55, 14)
        Me.lblTopBarIndicator.Name = "lblTopBarIndicator"
        Me.lblTopBarIndicator.Size = New System.Drawing.Size(176, 16)
        Me.lblTopBarIndicator.TabIndex = 62
        Me.lblTopBarIndicator.Text = "Bigbike && Car Rental > Login"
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
        Me.Guna2ControlBox3.Location = New System.Drawing.Point(1129, 7)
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
        Me.Guna2ControlBox2.Location = New System.Drawing.Point(1217, 7)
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
        Me.Guna2ControlBox1.Location = New System.Drawing.Point(1173, 7)
        Me.Guna2ControlBox1.Name = "Guna2ControlBox1"
        Me.Guna2ControlBox1.ShadowDecoration.Parent = Me.Guna2ControlBox1
        Me.Guna2ControlBox1.Size = New System.Drawing.Size(38, 29)
        Me.Guna2ControlBox1.TabIndex = 11
        '
        'PicLogo
        '
        Me.PicLogo.BackColor = System.Drawing.Color.Transparent
        Me.PicLogo.Image = CType(resources.GetObject("PicLogo.Image"), System.Drawing.Image)
        Me.PicLogo.Location = New System.Drawing.Point(122, 227)
        Me.PicLogo.Name = "PicLogo"
        Me.PicLogo.Size = New System.Drawing.Size(355, 307)
        Me.PicLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PicLogo.TabIndex = 28
        Me.PicLogo.TabStop = False
        '
        'LoginForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1264, 861)
        Me.Controls.Add(Me.windowControl)
        Me.Controls.Add(Me.PicLogo)
        Me.Controls.Add(Me.panelMain)
        Me.Controls.Add(Me.Guna2GradientPanel2)
        Me.Controls.Add(Me.Guna2GradientPanel1)
        Me.Controls.Add(Me.lblTag)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "LoginForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "LoginForm"
        Me.panelMain.ResumeLayout(False)
        Me.panelMain.PerformLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Guna2GradientPanel3.ResumeLayout(False)
        Me.Guna2GradientPanel3.PerformLayout()
        CType(Me.picPasswordToggle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Guna2GradientPanel2.ResumeLayout(False)
        Me.windowControl.ResumeLayout(False)
        Me.windowControl.PerformLayout()
        CType(Me.Guna2PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PicLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents lblTag As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents SignInButton As Guna.UI.WinForms.GunaButton
    Friend WithEvents lblLogin As System.Windows.Forms.Label
    Friend WithEvents PasswordTextBox As Guna.UI.WinForms.GunaTextBox
    Friend WithEvents UserNameTextBox As Guna.UI.WinForms.GunaTextBox
    Friend WithEvents passwordIcon As Guna.UI.WinForms.GunaButton
    Friend WithEvents GunaButton2 As Guna.UI.WinForms.GunaButton
    Friend WithEvents PictureBox2 As System.Windows.Forms.PictureBox
    Friend WithEvents panelMain As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents GunaLabel1 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents lblWarning As Guna.UI.WinForms.GunaLabel
    Friend WithEvents picPasswordToggle As Guna.UI.WinForms.GunaPictureBox
    Friend WithEvents GunaLabel2 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents loadingProgress As Guna.UI2.WinForms.Guna2WinProgressIndicator
    Friend WithEvents Guna2GradientPanel1 As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents Guna2GradientPanel2 As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents Guna2GradientPanel3 As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents PicLogo As System.Windows.Forms.PictureBox
    Friend WithEvents windowControl As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents Guna2ControlBox3 As Guna.UI2.WinForms.Guna2ControlBox
    Friend WithEvents Guna2ControlBox2 As Guna.UI2.WinForms.Guna2ControlBox
    Friend WithEvents Guna2ControlBox1 As Guna.UI2.WinForms.Guna2ControlBox
    Friend WithEvents Guna2PictureBox1 As Guna.UI2.WinForms.Guna2PictureBox
    Friend WithEvents lblTopBarIndicator As Guna.UI.WinForms.GunaLabel
    Friend WithEvents lblMode As Guna.UI.WinForms.GunaLabel
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents lblTerms As System.Windows.Forms.Label
    Friend WithEvents checkTermsAndCondition As Guna.UI2.WinForms.Guna2CustomCheckBox
End Class
