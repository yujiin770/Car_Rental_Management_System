<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmQR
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmQR))
        Me.MainPanel = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.btnSaveQR = New Guna.UI.WinForms.GunaButton()
        Me.label = New Guna.UI.WinForms.GunaLabel()
        Me.lblTitle = New Guna.UI.WinForms.GunaLabel()
        Me.Guna2GradientPanel3 = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.Guna2GradientPanel1 = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.windowControl = New Guna.UI2.WinForms.Guna2Panel()
        Me.Guna2ControlBox2 = New Guna.UI2.WinForms.Guna2ControlBox()
        Me.picQR = New System.Windows.Forms.PictureBox()
        Me.MainPanel.SuspendLayout()
        Me.Guna2GradientPanel3.SuspendLayout()
        Me.Guna2GradientPanel1.SuspendLayout()
        Me.windowControl.SuspendLayout()
        CType(Me.picQR, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'MainPanel
        '
        Me.MainPanel.BorderColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.MainPanel.Controls.Add(Me.btnSaveQR)
        Me.MainPanel.Controls.Add(Me.label)
        Me.MainPanel.Controls.Add(Me.lblTitle)
        Me.MainPanel.Controls.Add(Me.Guna2GradientPanel3)
        Me.MainPanel.FillColor = System.Drawing.Color.FromArgb(CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.MainPanel.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer), CType(CType(25, Byte), Integer))
        Me.MainPanel.Location = New System.Drawing.Point(-3, 34)
        Me.MainPanel.Name = "MainPanel"
        Me.MainPanel.ShadowDecoration.Parent = Me.MainPanel
        Me.MainPanel.Size = New System.Drawing.Size(310, 388)
        Me.MainPanel.TabIndex = 1
        '
        'btnSaveQR
        '
        Me.btnSaveQR.Animated = True
        Me.btnSaveQR.AnimationHoverSpeed = 1.0!
        Me.btnSaveQR.AnimationSpeed = 0.05!
        Me.btnSaveQR.BackColor = System.Drawing.Color.Transparent
        Me.btnSaveQR.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnSaveQR.BorderColor = System.Drawing.Color.Black
        Me.btnSaveQR.BorderSize = 2
        Me.btnSaveQR.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSaveQR.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnSaveQR.FocusedColor = System.Drawing.Color.Empty
        Me.btnSaveQR.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSaveQR.ForeColor = System.Drawing.Color.White
        Me.btnSaveQR.Image = Nothing
        Me.btnSaveQR.ImageOffsetX = 40
        Me.btnSaveQR.ImageSize = New System.Drawing.Size(25, 25)
        Me.btnSaveQR.Location = New System.Drawing.Point(66, 317)
        Me.btnSaveQR.Name = "btnSaveQR"
        Me.btnSaveQR.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnSaveQR.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnSaveQR.OnHoverForeColor = System.Drawing.Color.White
        Me.btnSaveQR.OnHoverImage = Nothing
        Me.btnSaveQR.OnPressedColor = System.Drawing.Color.Black
        Me.btnSaveQR.Radius = 8
        Me.btnSaveQR.Size = New System.Drawing.Size(181, 51)
        Me.btnSaveQR.TabIndex = 17
        Me.btnSaveQR.Text = "Save QR Code"
        Me.btnSaveQR.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnSaveQR.TextOffsetX = 30
        '
        'label
        '
        Me.label.BackColor = System.Drawing.Color.Transparent
        Me.label.Font = New System.Drawing.Font("Arial", 15.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label.ForeColor = System.Drawing.Color.White
        Me.label.Location = New System.Drawing.Point(3, 52)
        Me.label.Name = "label"
        Me.label.Size = New System.Drawing.Size(307, 24)
        Me.label.TabIndex = 11
        Me.label.Text = "QR Code"
        Me.label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblTitle
        '
        Me.lblTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblTitle.Font = New System.Drawing.Font("Arial", 15.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.Location = New System.Drawing.Point(3, 19)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(304, 24)
        Me.lblTitle.TabIndex = 11
        Me.lblTitle.Text = "Customer / Car"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Guna2GradientPanel3
        '
        Me.Guna2GradientPanel3.BorderRadius = 5
        Me.Guna2GradientPanel3.BorderThickness = 3
        Me.Guna2GradientPanel3.Controls.Add(Me.Guna2GradientPanel1)
        Me.Guna2GradientPanel3.FillColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2GradientPanel3.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2GradientPanel3.Location = New System.Drawing.Point(28, 79)
        Me.Guna2GradientPanel3.Name = "Guna2GradientPanel3"
        Me.Guna2GradientPanel3.ShadowDecoration.Parent = Me.Guna2GradientPanel3
        Me.Guna2GradientPanel3.Size = New System.Drawing.Size(242, 232)
        Me.Guna2GradientPanel3.TabIndex = 10
        '
        'Guna2GradientPanel1
        '
        Me.Guna2GradientPanel1.Controls.Add(Me.picQR)
        Me.Guna2GradientPanel1.FillColor = System.Drawing.Color.FromArgb(CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.Guna2GradientPanel1.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.Guna2GradientPanel1.Location = New System.Drawing.Point(3, 5)
        Me.Guna2GradientPanel1.Name = "Guna2GradientPanel1"
        Me.Guna2GradientPanel1.ShadowDecoration.Parent = Me.Guna2GradientPanel1
        Me.Guna2GradientPanel1.Size = New System.Drawing.Size(237, 217)
        Me.Guna2GradientPanel1.TabIndex = 9
        '
        'windowControl
        '
        Me.windowControl.BackColor = System.Drawing.Color.Black
        Me.windowControl.Controls.Add(Me.Guna2ControlBox2)
        Me.windowControl.Location = New System.Drawing.Point(0, 0)
        Me.windowControl.Name = "windowControl"
        Me.windowControl.ShadowDecoration.Parent = Me.windowControl
        Me.windowControl.Size = New System.Drawing.Size(304, 35)
        Me.windowControl.TabIndex = 44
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
        Me.Guna2ControlBox2.Location = New System.Drawing.Point(253, 7)
        Me.Guna2ControlBox2.Name = "Guna2ControlBox2"
        Me.Guna2ControlBox2.ShadowDecoration.Parent = Me.Guna2ControlBox2
        Me.Guna2ControlBox2.Size = New System.Drawing.Size(40, 22)
        Me.Guna2ControlBox2.TabIndex = 10
        '
        'picQR
        '
        Me.picQR.BackColor = System.Drawing.Color.Transparent
        Me.picQR.Image = CType(resources.GetObject("picQR.Image"), System.Drawing.Image)
        Me.picQR.Location = New System.Drawing.Point(-3, 3)
        Me.picQR.Name = "picQR"
        Me.picQR.Size = New System.Drawing.Size(242, 214)
        Me.picQR.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picQR.TabIndex = 16
        Me.picQR.TabStop = False
        '
        'frmQR
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(305, 424)
        Me.Controls.Add(Me.windowControl)
        Me.Controls.Add(Me.MainPanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmQR"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmQR"
        Me.MainPanel.ResumeLayout(False)
        Me.Guna2GradientPanel3.ResumeLayout(False)
        Me.Guna2GradientPanel1.ResumeLayout(False)
        Me.windowControl.ResumeLayout(False)
        CType(Me.picQR, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MainPanel As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents Guna2GradientPanel3 As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents Guna2GradientPanel1 As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents picQR As System.Windows.Forms.PictureBox
    Friend WithEvents lblTitle As Guna.UI.WinForms.GunaLabel
    Friend WithEvents btnSaveQR As Guna.UI.WinForms.GunaButton
    Friend WithEvents label As Guna.UI.WinForms.GunaLabel
    Friend WithEvents windowControl As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents Guna2ControlBox2 As Guna.UI2.WinForms.Guna2ControlBox
End Class
