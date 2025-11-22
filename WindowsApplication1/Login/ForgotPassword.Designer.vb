<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ForgotPassword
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ForgotPassword))
        Me.windowControl = New Guna.UI2.WinForms.Guna2Panel()
        Me.Guna2PictureBox1 = New Guna.UI2.WinForms.Guna2PictureBox()
        Me.lblTopBarIndicator = New Guna.UI.WinForms.GunaLabel()
        Me.Guna2ControlBox3 = New Guna.UI2.WinForms.Guna2ControlBox()
        Me.Guna2ControlBox2 = New Guna.UI2.WinForms.Guna2ControlBox()
        Me.Guna2ControlBox1 = New Guna.UI2.WinForms.Guna2ControlBox()
        Me.panelMain = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.GunaSeparator3 = New Guna.UI.WinForms.GunaSeparator()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.panelPassword = New Guna.UI.WinForms.GunaPanel()
        Me.txtAnswer = New Guna.UI.WinForms.GunaTextBox()
        Me.lblSecurityQuestion = New System.Windows.Forms.Label()
        Me.Guna2Separator2 = New Guna.UI2.WinForms.Guna2Separator()
        Me.txtConfirmPassword = New Guna.UI.WinForms.GunaTextBox()
        Me.txtEmail = New Guna.UI.WinForms.GunaTextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.btnEmailConfirm = New Guna.UI.WinForms.GunaButton()
        Me.btnChangePassword = New Guna.UI.WinForms.GunaButton()
        Me.txtNewpassword = New Guna.UI.WinForms.GunaTextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GunaLabel1 = New Guna.UI.WinForms.GunaLabel()
        Me.HideTimer = New System.Windows.Forms.Timer(Me.components)
        Me.windowControl.SuspendLayout()
        CType(Me.Guna2PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.panelMain.SuspendLayout()
        Me.panelPassword.SuspendLayout()
        Me.SuspendLayout()
        '
        'windowControl
        '
        Me.windowControl.BackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.windowControl.Controls.Add(Me.Guna2PictureBox1)
        Me.windowControl.Controls.Add(Me.lblTopBarIndicator)
        Me.windowControl.Controls.Add(Me.Guna2ControlBox3)
        Me.windowControl.Controls.Add(Me.Guna2ControlBox2)
        Me.windowControl.Controls.Add(Me.Guna2ControlBox1)
        Me.windowControl.Location = New System.Drawing.Point(0, 0)
        Me.windowControl.Name = "windowControl"
        Me.windowControl.ShadowDecoration.Parent = Me.windowControl
        Me.windowControl.Size = New System.Drawing.Size(778, 43)
        Me.windowControl.TabIndex = 30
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
        Me.lblTopBarIndicator.Size = New System.Drawing.Size(243, 16)
        Me.lblTopBarIndicator.TabIndex = 62
        Me.lblTopBarIndicator.Text = "Bigbike && Car Rental > Forgot Password"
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
        Me.Guna2ControlBox3.Location = New System.Drawing.Point(643, 7)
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
        Me.Guna2ControlBox2.Location = New System.Drawing.Point(731, 7)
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
        Me.Guna2ControlBox1.Location = New System.Drawing.Point(687, 7)
        Me.Guna2ControlBox1.Name = "Guna2ControlBox1"
        Me.Guna2ControlBox1.ShadowDecoration.Parent = Me.Guna2ControlBox1
        Me.Guna2ControlBox1.Size = New System.Drawing.Size(38, 29)
        Me.Guna2ControlBox1.TabIndex = 11
        '
        'panelMain
        '
        Me.panelMain.BackColor = System.Drawing.Color.Transparent
        Me.panelMain.BorderColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.panelMain.BorderRadius = 50
        Me.panelMain.BorderThickness = 4
        Me.panelMain.Controls.Add(Me.GunaSeparator3)
        Me.panelMain.Controls.Add(Me.Label3)
        Me.panelMain.Controls.Add(Me.panelPassword)
        Me.panelMain.Controls.Add(Me.GunaLabel1)
        Me.panelMain.FillColor = System.Drawing.Color.FromArgb(CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.panelMain.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.panelMain.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal
        Me.panelMain.Location = New System.Drawing.Point(35, 66)
        Me.panelMain.Name = "panelMain"
        Me.panelMain.ShadowDecoration.BorderRadius = 12
        Me.panelMain.ShadowDecoration.Parent = Me.panelMain
        Me.panelMain.Size = New System.Drawing.Size(711, 584)
        Me.panelMain.TabIndex = 31
        '
        'GunaSeparator3
        '
        Me.GunaSeparator3.LineColor = System.Drawing.Color.Maroon
        Me.GunaSeparator3.Location = New System.Drawing.Point(23, 59)
        Me.GunaSeparator3.Name = "GunaSeparator3"
        Me.GunaSeparator3.Size = New System.Drawing.Size(667, 10)
        Me.GunaSeparator3.TabIndex = 154
        Me.GunaSeparator3.Thickness = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Silver
        Me.Label3.Location = New System.Drawing.Point(36, 72)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(264, 16)
        Me.Label3.TabIndex = 124
        Me.Label3.Text = "Note: Close this window to restart again."
        '
        'panelPassword
        '
        Me.panelPassword.Controls.Add(Me.txtAnswer)
        Me.panelPassword.Controls.Add(Me.lblSecurityQuestion)
        Me.panelPassword.Controls.Add(Me.Guna2Separator2)
        Me.panelPassword.Controls.Add(Me.txtConfirmPassword)
        Me.panelPassword.Controls.Add(Me.txtEmail)
        Me.panelPassword.Controls.Add(Me.Label2)
        Me.panelPassword.Controls.Add(Me.Label4)
        Me.panelPassword.Controls.Add(Me.btnEmailConfirm)
        Me.panelPassword.Controls.Add(Me.btnChangePassword)
        Me.panelPassword.Controls.Add(Me.txtNewpassword)
        Me.panelPassword.Controls.Add(Me.Label1)
        Me.panelPassword.Location = New System.Drawing.Point(23, 239)
        Me.panelPassword.Name = "panelPassword"
        Me.panelPassword.Size = New System.Drawing.Size(667, 163)
        Me.panelPassword.TabIndex = 122
        '
        'txtAnswer
        '
        Me.txtAnswer.BackColor = System.Drawing.Color.Transparent
        Me.txtAnswer.BaseColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.txtAnswer.BorderColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.txtAnswer.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtAnswer.FocusedBaseColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.txtAnswer.FocusedBorderColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(5, Byte), Integer), CType(CType(5, Byte), Integer))
        Me.txtAnswer.FocusedForeColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.txtAnswer.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAnswer.ForeColor = System.Drawing.Color.Silver
        Me.txtAnswer.Location = New System.Drawing.Point(148, 228)
        Me.txtAnswer.Name = "txtAnswer"
        Me.txtAnswer.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtAnswer.Radius = 5
        Me.txtAnswer.SelectedText = ""
        Me.txtAnswer.Size = New System.Drawing.Size(386, 46)
        Me.txtAnswer.TabIndex = 123
        Me.txtAnswer.TextOffsetX = 10
        '
        'lblSecurityQuestion
        '
        Me.lblSecurityQuestion.BackColor = System.Drawing.Color.Transparent
        Me.lblSecurityQuestion.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSecurityQuestion.ForeColor = System.Drawing.Color.Gold
        Me.lblSecurityQuestion.Location = New System.Drawing.Point(3, 175)
        Me.lblSecurityQuestion.Name = "lblSecurityQuestion"
        Me.lblSecurityQuestion.Size = New System.Drawing.Size(661, 50)
        Me.lblSecurityQuestion.TabIndex = 35
        Me.lblSecurityQuestion.Text = "<Security Question>"
        Me.lblSecurityQuestion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Guna2Separator2
        '
        Me.Guna2Separator2.FillColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2Separator2.FillThickness = 3
        Me.Guna2Separator2.Location = New System.Drawing.Point(3, 162)
        Me.Guna2Separator2.Name = "Guna2Separator2"
        Me.Guna2Separator2.Size = New System.Drawing.Size(661, 10)
        Me.Guna2Separator2.TabIndex = 121
        '
        'txtConfirmPassword
        '
        Me.txtConfirmPassword.BackColor = System.Drawing.Color.Transparent
        Me.txtConfirmPassword.BaseColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.txtConfirmPassword.BorderColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.txtConfirmPassword.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtConfirmPassword.FocusedBaseColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.txtConfirmPassword.FocusedBorderColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(5, Byte), Integer), CType(CType(5, Byte), Integer))
        Me.txtConfirmPassword.FocusedForeColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.txtConfirmPassword.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.txtConfirmPassword.Location = New System.Drawing.Point(377, 335)
        Me.txtConfirmPassword.Name = "txtConfirmPassword"
        Me.txtConfirmPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtConfirmPassword.Radius = 5
        Me.txtConfirmPassword.SelectedText = ""
        Me.txtConfirmPassword.Size = New System.Drawing.Size(201, 46)
        Me.txtConfirmPassword.TabIndex = 37
        Me.txtConfirmPassword.TextOffsetX = 10
        '
        'txtEmail
        '
        Me.txtEmail.BackColor = System.Drawing.Color.Transparent
        Me.txtEmail.BaseColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.txtEmail.BorderColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.txtEmail.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtEmail.FocusedBaseColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.txtEmail.FocusedBorderColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(5, Byte), Integer), CType(CType(5, Byte), Integer))
        Me.txtEmail.FocusedForeColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.txtEmail.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEmail.ForeColor = System.Drawing.Color.Silver
        Me.txtEmail.Location = New System.Drawing.Point(148, 49)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtEmail.Radius = 5
        Me.txtEmail.SelectedText = ""
        Me.txtEmail.Size = New System.Drawing.Size(386, 46)
        Me.txtEmail.TabIndex = 36
        Me.txtEmail.TextOffsetX = 10
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(373, 310)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(182, 22)
        Me.Label2.TabIndex = 41
        Me.Label2.Text = "Confirm Password"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.White
        Me.Label4.Location = New System.Drawing.Point(95, 14)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(246, 22)
        Me.Label4.TabIndex = 33
        Me.Label4.Text = "Enter your Email Address"
        '
        'btnEmailConfirm
        '
        Me.btnEmailConfirm.Animated = True
        Me.btnEmailConfirm.AnimationHoverSpeed = 1.0!
        Me.btnEmailConfirm.AnimationSpeed = 1.0!
        Me.btnEmailConfirm.BackColor = System.Drawing.Color.Transparent
        Me.btnEmailConfirm.BaseColor = System.Drawing.Color.FromArgb(CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btnEmailConfirm.BorderColor = System.Drawing.Color.FromArgb(CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btnEmailConfirm.BorderSize = 2
        Me.btnEmailConfirm.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnEmailConfirm.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.btnEmailConfirm.FocusedColor = System.Drawing.Color.Empty
        Me.btnEmailConfirm.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEmailConfirm.ForeColor = System.Drawing.Color.White
        Me.btnEmailConfirm.Image = CType(resources.GetObject("btnEmailConfirm.Image"), System.Drawing.Image)
        Me.btnEmailConfirm.ImageSize = New System.Drawing.Size(0, 0)
        Me.btnEmailConfirm.Location = New System.Drawing.Point(99, 110)
        Me.btnEmailConfirm.Name = "btnEmailConfirm"
        Me.btnEmailConfirm.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnEmailConfirm.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnEmailConfirm.OnHoverForeColor = System.Drawing.Color.WhiteSmoke
        Me.btnEmailConfirm.OnHoverImage = Nothing
        Me.btnEmailConfirm.OnPressedColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.btnEmailConfirm.OnPressedDepth = 50
        Me.btnEmailConfirm.Radius = 10
        Me.btnEmailConfirm.Size = New System.Drawing.Size(470, 46)
        Me.btnEmailConfirm.TabIndex = 34
        Me.btnEmailConfirm.Text = "Confirm"
        Me.btnEmailConfirm.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnEmailConfirm.UseTransfarantBackground = True
        '
        'btnChangePassword
        '
        Me.btnChangePassword.Animated = True
        Me.btnChangePassword.AnimationHoverSpeed = 1.0!
        Me.btnChangePassword.AnimationSpeed = 1.0!
        Me.btnChangePassword.BackColor = System.Drawing.Color.Transparent
        Me.btnChangePassword.BaseColor = System.Drawing.Color.FromArgb(CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btnChangePassword.BorderColor = System.Drawing.Color.FromArgb(CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btnChangePassword.BorderSize = 2
        Me.btnChangePassword.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnChangePassword.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.btnChangePassword.FocusedColor = System.Drawing.Color.Empty
        Me.btnChangePassword.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnChangePassword.ForeColor = System.Drawing.Color.White
        Me.btnChangePassword.Image = CType(resources.GetObject("btnChangePassword.Image"), System.Drawing.Image)
        Me.btnChangePassword.ImageSize = New System.Drawing.Size(0, 0)
        Me.btnChangePassword.Location = New System.Drawing.Point(108, 396)
        Me.btnChangePassword.Name = "btnChangePassword"
        Me.btnChangePassword.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnChangePassword.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnChangePassword.OnHoverForeColor = System.Drawing.Color.WhiteSmoke
        Me.btnChangePassword.OnHoverImage = Nothing
        Me.btnChangePassword.OnPressedColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.btnChangePassword.OnPressedDepth = 50
        Me.btnChangePassword.Radius = 10
        Me.btnChangePassword.Size = New System.Drawing.Size(470, 46)
        Me.btnChangePassword.TabIndex = 38
        Me.btnChangePassword.Text = "Change Password"
        Me.btnChangePassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnChangePassword.UseTransfarantBackground = True
        '
        'txtNewpassword
        '
        Me.txtNewpassword.BackColor = System.Drawing.Color.Transparent
        Me.txtNewpassword.BaseColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.txtNewpassword.BorderColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.txtNewpassword.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtNewpassword.FocusedBaseColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.txtNewpassword.FocusedBorderColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(5, Byte), Integer), CType(CType(5, Byte), Integer))
        Me.txtNewpassword.FocusedForeColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.txtNewpassword.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNewpassword.ForeColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.txtNewpassword.Location = New System.Drawing.Point(108, 335)
        Me.txtNewpassword.Name = "txtNewpassword"
        Me.txtNewpassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtNewpassword.Radius = 5
        Me.txtNewpassword.SelectedText = ""
        Me.txtNewpassword.Size = New System.Drawing.Size(201, 46)
        Me.txtNewpassword.TabIndex = 40
        Me.txtNewpassword.TextOffsetX = 10
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(102, 310)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(147, 22)
        Me.Label1.TabIndex = 39
        Me.Label1.Text = "New Password"
        '
        'GunaLabel1
        '
        Me.GunaLabel1.AutoSize = True
        Me.GunaLabel1.BackColor = System.Drawing.Color.Transparent
        Me.GunaLabel1.Font = New System.Drawing.Font("Arial", 28.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle))
        Me.GunaLabel1.ForeColor = System.Drawing.Color.White
        Me.GunaLabel1.Location = New System.Drawing.Point(31, 13)
        Me.GunaLabel1.Name = "GunaLabel1"
        Me.GunaLabel1.Size = New System.Drawing.Size(324, 43)
        Me.GunaLabel1.TabIndex = 32
        Me.GunaLabel1.Text = "Forgot Password"
        '
        'HideTimer
        '
        Me.HideTimer.Interval = 1
        '
        'ForgotPassword
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(777, 671)
        Me.Controls.Add(Me.panelMain)
        Me.Controls.Add(Me.windowControl)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "ForgotPassword"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ForgotPassword"
        Me.windowControl.ResumeLayout(False)
        Me.windowControl.PerformLayout()
        CType(Me.Guna2PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.panelMain.ResumeLayout(False)
        Me.panelMain.PerformLayout()
        Me.panelPassword.ResumeLayout(False)
        Me.panelPassword.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents windowControl As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents Guna2PictureBox1 As Guna.UI2.WinForms.Guna2PictureBox
    Friend WithEvents lblTopBarIndicator As Guna.UI.WinForms.GunaLabel
    Friend WithEvents Guna2ControlBox3 As Guna.UI2.WinForms.Guna2ControlBox
    Friend WithEvents Guna2ControlBox2 As Guna.UI2.WinForms.Guna2ControlBox
    Friend WithEvents Guna2ControlBox1 As Guna.UI2.WinForms.Guna2ControlBox
    Friend WithEvents panelMain As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents GunaLabel1 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents txtEmail As Guna.UI.WinForms.GunaTextBox
    Friend WithEvents txtConfirmPassword As Guna.UI.WinForms.GunaTextBox
    Friend WithEvents lblSecurityQuestion As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents btnEmailConfirm As Guna.UI.WinForms.GunaButton
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtNewpassword As Guna.UI.WinForms.GunaTextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents btnChangePassword As Guna.UI.WinForms.GunaButton
    Friend WithEvents Guna2Separator2 As Guna.UI2.WinForms.Guna2Separator
    Friend WithEvents panelPassword As Guna.UI.WinForms.GunaPanel
    Friend WithEvents HideTimer As System.Windows.Forms.Timer
    Friend WithEvents txtAnswer As Guna.UI.WinForms.GunaTextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents GunaSeparator3 As Guna.UI.WinForms.GunaSeparator
End Class
