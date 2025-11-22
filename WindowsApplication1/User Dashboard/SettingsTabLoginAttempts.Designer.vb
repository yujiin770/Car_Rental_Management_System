<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SettingsTabLoginAttempts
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.groupManageAcc = New Guna.UI2.WinForms.Guna2GroupBox()
        Me.Guna2GroupBox1 = New Guna.UI2.WinForms.Guna2GroupBox()
        Me.dgvUsers = New Guna.UI.WinForms.GunaDataGridView()
        Me.btnRemoveAll = New Guna.UI.WinForms.GunaButton()
        Me.btnRemoveOne = New Guna.UI.WinForms.GunaButton()
        Me.lblNote = New Guna.UI.WinForms.GunaLabel()
        Me.btnRefresh = New Guna.UI.WinForms.GunaButton()
        Me.groupManageAcc.SuspendLayout()
        Me.Guna2GroupBox1.SuspendLayout()
        CType(Me.dgvUsers, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'groupManageAcc
        '
        Me.groupManageAcc.BackColor = System.Drawing.Color.Transparent
        Me.groupManageAcc.BorderColor = System.Drawing.Color.Gainsboro
        Me.groupManageAcc.BorderRadius = 20
        Me.groupManageAcc.BorderThickness = 4
        Me.groupManageAcc.Controls.Add(Me.Guna2GroupBox1)
        Me.groupManageAcc.CustomBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.groupManageAcc.FillColor = System.Drawing.Color.DarkGray
        Me.groupManageAcc.Font = New System.Drawing.Font("Arial", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.groupManageAcc.ForeColor = System.Drawing.Color.White
        Me.groupManageAcc.Location = New System.Drawing.Point(2, 9)
        Me.groupManageAcc.Name = "groupManageAcc"
        Me.groupManageAcc.ShadowDecoration.Parent = Me.groupManageAcc
        Me.groupManageAcc.Size = New System.Drawing.Size(587, 508)
        Me.groupManageAcc.TabIndex = 47
        Me.groupManageAcc.Text = "Login Attempts"
        '
        'Guna2GroupBox1
        '
        Me.Guna2GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.Guna2GroupBox1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2GroupBox1.BorderColor = System.Drawing.Color.DarkGray
        Me.Guna2GroupBox1.BorderThickness = 0
        Me.Guna2GroupBox1.Controls.Add(Me.btnRefresh)
        Me.Guna2GroupBox1.Controls.Add(Me.lblNote)
        Me.Guna2GroupBox1.Controls.Add(Me.dgvUsers)
        Me.Guna2GroupBox1.Controls.Add(Me.btnRemoveAll)
        Me.Guna2GroupBox1.Controls.Add(Me.btnRemoveOne)
        Me.Guna2GroupBox1.CustomBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2GroupBox1.CustomBorderThickness = New System.Windows.Forms.Padding(0, 10, 0, 10)
        Me.Guna2GroupBox1.FillColor = System.Drawing.Color.Gray
        Me.Guna2GroupBox1.Font = New System.Drawing.Font("Arial", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2GroupBox1.ForeColor = System.Drawing.Color.White
        Me.Guna2GroupBox1.Location = New System.Drawing.Point(0, 33)
        Me.Guna2GroupBox1.Name = "Guna2GroupBox1"
        Me.Guna2GroupBox1.ShadowDecoration.Color = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2GroupBox1.ShadowDecoration.Parent = Me.Guna2GroupBox1
        Me.Guna2GroupBox1.Size = New System.Drawing.Size(587, 475)
        Me.Guna2GroupBox1.TabIndex = 50
        '
        'dgvUsers
        '
        Me.dgvUsers.AllowUserToAddRows = False
        Me.dgvUsers.AllowUserToDeleteRows = False
        Me.dgvUsers.AllowUserToResizeColumns = False
        Me.dgvUsers.AllowUserToResizeRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(195, Byte), Integer))
        Me.dgvUsers.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvUsers.BackgroundColor = System.Drawing.Color.White
        Me.dgvUsers.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvUsers.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvUsers.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(67, Byte), Integer), CType(CType(54, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvUsers.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.dgvUsers.ColumnHeadersHeight = 24
        Me.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(252, Byte), Integer), CType(CType(217, Byte), Integer), CType(CType(215, Byte), Integer))
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(129, Byte), Integer), CType(CType(121, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvUsers.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgvUsers.EnableHeadersVisualStyles = False
        Me.dgvUsers.GridColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.dgvUsers.Location = New System.Drawing.Point(23, 18)
        Me.dgvUsers.MultiSelect = False
        Me.dgvUsers.Name = "dgvUsers"
        Me.dgvUsers.ReadOnly = True
        Me.dgvUsers.RowHeadersVisible = False
        Me.dgvUsers.RowTemplate.Height = 35
        Me.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvUsers.Size = New System.Drawing.Size(544, 382)
        Me.dgvUsers.TabIndex = 43
        Me.dgvUsers.Theme = Guna.UI.WinForms.GunaDataGridViewPresetThemes.Red
        Me.dgvUsers.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(195, Byte), Integer))
        Me.dgvUsers.ThemeStyle.AlternatingRowsStyle.Font = Nothing
        Me.dgvUsers.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty
        Me.dgvUsers.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty
        Me.dgvUsers.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty
        Me.dgvUsers.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgvUsers.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.dgvUsers.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(67, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.dgvUsers.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgvUsers.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.dgvUsers.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.Black
        Me.dgvUsers.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvUsers.ThemeStyle.HeaderStyle.Height = 24
        Me.dgvUsers.ThemeStyle.ReadOnly = True
        Me.dgvUsers.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(252, Byte), Integer), CType(CType(217, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.dgvUsers.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvUsers.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.dgvUsers.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.Black
        Me.dgvUsers.ThemeStyle.RowsStyle.Height = 35
        Me.dgvUsers.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(129, Byte), Integer), CType(CType(121, Byte), Integer))
        Me.dgvUsers.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.Black
        '
        'btnRemoveAll
        '
        Me.btnRemoveAll.Animated = True
        Me.btnRemoveAll.AnimationHoverSpeed = 1.0!
        Me.btnRemoveAll.AnimationSpeed = 0.05!
        Me.btnRemoveAll.BackColor = System.Drawing.Color.Transparent
        Me.btnRemoveAll.BaseColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnRemoveAll.BorderColor = System.Drawing.Color.Black
        Me.btnRemoveAll.BorderSize = 2
        Me.btnRemoveAll.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRemoveAll.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnRemoveAll.FocusedColor = System.Drawing.Color.Empty
        Me.btnRemoveAll.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRemoveAll.ForeColor = System.Drawing.SystemColors.Window
        Me.btnRemoveAll.Image = Nothing
        Me.btnRemoveAll.ImageAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnRemoveAll.ImageOffsetX = 45
        Me.btnRemoveAll.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnRemoveAll.Location = New System.Drawing.Point(412, 416)
        Me.btnRemoveAll.Name = "btnRemoveAll"
        Me.btnRemoveAll.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnRemoveAll.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnRemoveAll.OnHoverForeColor = System.Drawing.Color.White
        Me.btnRemoveAll.OnHoverImage = Global.WindowsApplication1.My.Resources.Resources.right_arrow_animated
        Me.btnRemoveAll.OnPressedColor = System.Drawing.Color.Black
        Me.btnRemoveAll.Radius = 8
        Me.btnRemoveAll.Size = New System.Drawing.Size(153, 39)
        Me.btnRemoveAll.TabIndex = 44
        Me.btnRemoveAll.Text = "Remove All"
        Me.btnRemoveAll.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnRemoveAll.UseTransfarantBackground = True
        '
        'btnRemoveOne
        '
        Me.btnRemoveOne.Animated = True
        Me.btnRemoveOne.AnimationHoverSpeed = 1.0!
        Me.btnRemoveOne.AnimationSpeed = 0.05!
        Me.btnRemoveOne.BackColor = System.Drawing.Color.Transparent
        Me.btnRemoveOne.BaseColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnRemoveOne.BorderColor = System.Drawing.Color.Black
        Me.btnRemoveOne.BorderSize = 2
        Me.btnRemoveOne.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRemoveOne.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnRemoveOne.FocusedColor = System.Drawing.Color.Empty
        Me.btnRemoveOne.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRemoveOne.ForeColor = System.Drawing.SystemColors.Window
        Me.btnRemoveOne.Image = Nothing
        Me.btnRemoveOne.ImageAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnRemoveOne.ImageOffsetX = 45
        Me.btnRemoveOne.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnRemoveOne.Location = New System.Drawing.Point(21, 416)
        Me.btnRemoveOne.Name = "btnRemoveOne"
        Me.btnRemoveOne.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnRemoveOne.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnRemoveOne.OnHoverForeColor = System.Drawing.Color.White
        Me.btnRemoveOne.OnHoverImage = Global.WindowsApplication1.My.Resources.Resources.right_arrow_animated
        Me.btnRemoveOne.OnPressedColor = System.Drawing.Color.Black
        Me.btnRemoveOne.Radius = 8
        Me.btnRemoveOne.Size = New System.Drawing.Size(153, 39)
        Me.btnRemoveOne.TabIndex = 43
        Me.btnRemoveOne.Text = "Remove One"
        Me.btnRemoveOne.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnRemoveOne.UseTransfarantBackground = True
        '
        'lblNote
        '
        Me.lblNote.AutoSize = True
        Me.lblNote.BackColor = System.Drawing.Color.Transparent
        Me.lblNote.Font = New System.Drawing.Font("Segoe UI", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNote.ForeColor = System.Drawing.Color.White
        Me.lblNote.Location = New System.Drawing.Point(138, 187)
        Me.lblNote.Name = "lblNote"
        Me.lblNote.Size = New System.Drawing.Size(306, 40)
        Me.lblNote.TabIndex = 45
        Me.lblNote.Text = "Nothing to see here! "
        Me.lblNote.TextRenderingHint = Guna.UI.WinForms.DrawingTextRenderingHint.ClearTypeGridFit
        Me.lblNote.Visible = False
        '
        'btnRefresh
        '
        Me.btnRefresh.Animated = True
        Me.btnRefresh.AnimationHoverSpeed = 1.0!
        Me.btnRefresh.AnimationSpeed = 0.05!
        Me.btnRefresh.BackColor = System.Drawing.Color.Transparent
        Me.btnRefresh.BaseColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnRefresh.BorderColor = System.Drawing.Color.Black
        Me.btnRefresh.BorderSize = 2
        Me.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRefresh.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnRefresh.FocusedColor = System.Drawing.Color.Empty
        Me.btnRefresh.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefresh.ForeColor = System.Drawing.SystemColors.Window
        Me.btnRefresh.Image = Global.WindowsApplication1.My.Resources.Resources.Rotate_Icon_inverted
        Me.btnRefresh.ImageAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnRefresh.ImageOffsetX = 45
        Me.btnRefresh.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnRefresh.Location = New System.Drawing.Point(253, 416)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnRefresh.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnRefresh.OnHoverForeColor = System.Drawing.Color.White
        Me.btnRefresh.OnHoverImage = Global.WindowsApplication1.My.Resources.Resources.Rotate_Icon
        Me.btnRefresh.OnPressedColor = System.Drawing.Color.Black
        Me.btnRefresh.Radius = 8
        Me.btnRefresh.Size = New System.Drawing.Size(79, 39)
        Me.btnRefresh.TabIndex = 46
        Me.btnRefresh.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnRefresh.UseTransfarantBackground = True
        '
        'SettingsTabLoginAttempts
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(591, 526)
        Me.Controls.Add(Me.groupManageAcc)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "SettingsTabLoginAttempts"
        Me.Text = "SettingsTabLoginAttempts"
        Me.groupManageAcc.ResumeLayout(False)
        Me.Guna2GroupBox1.ResumeLayout(False)
        Me.Guna2GroupBox1.PerformLayout()
        CType(Me.dgvUsers, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents groupManageAcc As Guna.UI2.WinForms.Guna2GroupBox
    Friend WithEvents Guna2GroupBox1 As Guna.UI2.WinForms.Guna2GroupBox
    Friend WithEvents dgvUsers As Guna.UI.WinForms.GunaDataGridView
    Friend WithEvents btnRemoveAll As Guna.UI.WinForms.GunaButton
    Friend WithEvents btnRemoveOne As Guna.UI.WinForms.GunaButton
    Friend WithEvents lblNote As Guna.UI.WinForms.GunaLabel
    Friend WithEvents btnRefresh As Guna.UI.WinForms.GunaButton
End Class
